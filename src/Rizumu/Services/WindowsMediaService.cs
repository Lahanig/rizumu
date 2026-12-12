#if RIZUMU_WINDOWS_SMTC
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Rizumu.Interfaces;
using Windows.Media;
using Windows.Storage.Streams;

namespace Rizumu.Services;

/// <summary>
/// Windows counterpart of <see cref="MprisService"/>: System Media Transport Controls.
///
/// SMTC is what makes the media keys, the volume overlay, the mini-player in quick
/// settings and the media flyout work. A player that does not register there simply
/// does not exist for Windows: pressing play on the keyboard opens whatever other
/// player claimed the session.
///
/// Three things are easy to get wrong, all handled below:
/// <list type="bullet">
/// <item>SMTC needs a real <b>HWND</b>, not the process. GTK only creates its surface
/// (and the Win32 window behind it) on realize, so registration waits for that signal.</item>
/// <item>Callbacks arrive on a WinRT thread. Touching GTK widgets from there corrupts
/// the main loop, so every event is bounced through <c>IdleAdd</c>.</item>
/// <item>The cover has to stay alive as a stream. <c>RandomAccessStreamReference</c>
/// reads it lazily, so the file handle is kept open until the next track.</item>
/// </list>
/// </summary>
[SupportedOSPlatform("windows10.0.10240")]
public class WindowsMediaService : IMediaService
{
    /// <summary>How often the timeline is pushed to the OS while playing.</summary>
    private const double TimelinePushIntervalSeconds = 1.0;

    /// <summary>
    /// Where <c>gdk_win32_surface_get_impl_hwnd</c> may live. There is no single answer:
    /// MSYS2 (the build we ship) links GDK into <c>libgtk-4-1.dll</c> and has no
    /// <c>libgdk-4-0.dll</c> at all, while the official gtk.org binaries keep GDK in its
    /// own library. Both are probed at runtime, and so is the pre-4.10 export name.
    /// </summary>
    private static readonly (string Library, string Export)[] SurfaceHandleProbes =
    [
        ("libgdk-4-0.dll", "gdk_win32_surface_get_impl_hwnd"),
        ("libgtk-4-1.dll", "gdk_win32_surface_get_impl_hwnd"),
        ("libgdk-4-0.dll", "gdk_win32_window_get_impl_hwnd"),
        ("libgtk-4-1.dll", "gdk_win32_window_get_impl_hwnd"),
    ];

    private static bool _handleLookupFailed;

    private SystemMediaTransportControls? _controls;
    private Gtk.Window? _window;

    private double _durationSeconds;
    private double _positionSeconds;
    private double _lastPushedPosition = -1;

    private FileStream? _coverStream;

    // The interface is shared with MPRIS, which has a few things SMTC does not:
    //  - PlayPause: SMTC never sends a "toggle", it decides between Play and Pause itself;
    //  - Seek: it reports an absolute position, never an offset;
    //  - Volume: Windows has one system volume and does not hand it to apps.
    // The events stay so both backends implement the same contract, but this class
    // never raises them - hence the warning suppression.
#pragma warning disable CS0067
    public event Action? PlayPauseRequested;
#pragma warning restore CS0067
    public event Action? PlayRequested;
    public event Action? PauseRequested;
    public event Action? StopRequested;
    public event Action? NextRequested;
    public event Action? PreviousRequested;
#pragma warning disable CS0067
    public event Action<long>? SeekRequested;
#pragma warning restore CS0067
    public event Action<long>? SetPositionRequested;
#pragma warning disable CS0067
    public event Action<double>? VolumeChangeRequested;
#pragma warning restore CS0067
    public event Action<bool>? ShuffleChangeRequested;

    public void SetWindow(Gtk.Window window) => _window = window;

    // SMTC has no notion of a value being asked for: the player pushes state instead.
    public void SetVolumeProvider(Func<double> volumeProvider) { }

    public void SetShuffleProvider(Func<bool> shuffleProvider) { }

    public void SetPositionProvider(Func<double> positionProvider) { }

    public void Register()
    {
        if (_window is null)
        {
            Console.WriteLine("[SMTC] Нет окна — регистрация отложена.");
            return;
        }

        // Before realize there is no surface and therefore no HWND.
        if (_window.GetSurface() is null)
        {
            _window.OnRealize += (_, _) => Initialize();
            return;
        }

        Initialize();
    }

    private void Initialize()
    {
        try
        {
            IntPtr hwnd = GetWindowHandle();

            if (hwnd == IntPtr.Zero)
            {
                Console.WriteLine("[SMTC] Не удалось получить HWND окна.");
                return;
            }

            var controls = SystemMediaTransportControlsInterop.GetForWindow(hwnd);

            controls.IsEnabled = true;
            controls.IsPlayEnabled = true;
            controls.IsPauseEnabled = true;
            controls.IsStopEnabled = true;
            controls.IsNextEnabled = true;
            controls.IsPreviousEnabled = true;

            controls.ButtonPressed += OnButtonPressed;
            controls.PlaybackPositionChangeRequested += OnPositionChangeRequested;
            controls.ShuffleEnabledChangeRequested += OnShuffleChangeRequested;

            // Tells Windows this is music, not a video or a podcast: affects the layout
            // of the flyout and which fields it shows.
            controls.DisplayUpdater.Type = MediaPlaybackType.Music;
            controls.DisplayUpdater.Update();

            _controls = controls;

            Console.WriteLine("[SMTC] Зарегистрирован — медиа-клавиши и оверлей Windows активны.");
        }
        catch (Exception ex)
        {
            // A missing WinRT projection or an unsupported Windows build must not take
            // the player down: music keeps playing, only the OS integration is lost.
            Console.WriteLine($"[SMTC] Ошибка регистрации: {ex.Message}");
        }
    }

    private IntPtr GetWindowHandle()
    {
        var surface = _window?.GetSurface();

        if (surface is null)
            return IntPtr.Zero;

        IntPtr surfaceHandle = surface.Handle.DangerousGetHandle();

        return SurfaceToHwnd(surfaceHandle);
    }

    /// <summary>
    /// Resolves the Win32 handle behind a <c>GdkSurface</c>. The export is looked up
    /// once and remembered, so a miss costs nothing after the first attempt.
    /// </summary>
    private static IntPtr SurfaceToHwnd(IntPtr surfaceHandle)
    {
        if (_handleLookupFailed)
            return IntPtr.Zero;

        foreach ((string library, string export) in SurfaceHandleProbes)
        {
            try
            {
                if (!NativeLibrary.TryLoad(library, out IntPtr lib))
                    continue;

                if (
                    !NativeLibrary.TryGetExport(
                        lib,
                        export,
                        out IntPtr address
                    )
                )
                    continue;

                var resolve = Marshal.GetDelegateForFunctionPointer<SurfaceToHwndNative>(
                    address
                );

                IntPtr hwnd = resolve(surfaceHandle);

                if (hwnd != IntPtr.Zero)
                    return hwnd;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SMTC] {library}!{export}: {ex.Message}");
            }
        }

        _handleLookupFailed = true;

        Console.WriteLine(
            "[SMTC] Ни одна библиотека не отдала HWND — "
                + "медиа-интеграция Windows недоступна в этой сборке GTK."
        );

        return IntPtr.Zero;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr SurfaceToHwndNative(IntPtr surface);

    // ------------------------------------------------------------ from the OS

    private void OnButtonPressed(
        SystemMediaTransportControls sender,
        SystemMediaTransportControlsButtonPressedEventArgs args
    )
    {
        Console.WriteLine($"[SMTC] Нажата кнопка: {args.Button}");

        switch (args.Button)
        {
            case SystemMediaTransportControlsButton.Play:
                Dispatch(() => PlayRequested?.Invoke());
                break;

            case SystemMediaTransportControlsButton.Pause:
                Dispatch(() => PauseRequested?.Invoke());
                break;

            case SystemMediaTransportControlsButton.Stop:
                Dispatch(() => StopRequested?.Invoke());
                break;

            case SystemMediaTransportControlsButton.Next:
                Dispatch(() => NextRequested?.Invoke());
                break;

            case SystemMediaTransportControlsButton.Previous:
                Dispatch(() => PreviousRequested?.Invoke());
                break;
        }
    }

    private void OnPositionChangeRequested(
        SystemMediaTransportControls sender,
        PlaybackPositionChangeRequestedEventArgs args
    )
    {
        long microseconds = (long)(args.RequestedPlaybackPosition.TotalSeconds * 1_000_000);

        Dispatch(() => SetPositionRequested?.Invoke(microseconds));
    }

    private void OnShuffleChangeRequested(
        SystemMediaTransportControls sender,
        ShuffleEnabledChangeRequestedEventArgs args
    )
    {
        Dispatch(() => ShuffleChangeRequested?.Invoke(args.RequestedShuffleEnabled));
    }

    /// <summary>
    /// Hands work back to the GTK main loop. WinRT raises these callbacks on its own
    /// thread and GTK is not thread safe, so this is not optional.
    /// </summary>
    private static void Dispatch(Action action) =>
        GLib.Functions.IdleAdd(0, () =>
        {
            action();
            return false;
        });

    // ------------------------------------------------------------ to the OS

    public void UpdatePlaybackStatus(string status)
    {
        if (_controls is null)
            return;

        try
        {
            _controls.PlaybackStatus = status switch
            {
                "Playing" => MediaPlaybackStatus.Playing,
                "Paused" => MediaPlaybackStatus.Paused,
                _ => MediaPlaybackStatus.Stopped,
            };

            // A new track restarts the clock, so the next push must not be throttled.
            _lastPushedPosition = -1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SMTC] Статус не применён: {ex.Message}");
        }
    }

    public void UpdateMetadata(
        string title,
        string artist,
        double durationSeconds,
        string artUrl = ""
    )
    {
        _durationSeconds = durationSeconds;
        _positionSeconds = 0;
        _lastPushedPosition = -1;

        if (_controls is null)
            return;

        try
        {
            var updater = _controls.DisplayUpdater;

            updater.Type = MediaPlaybackType.Music;
            updater.MusicProperties.Title = title ?? string.Empty;
            updater.MusicProperties.Artist = artist ?? string.Empty;

            // Only assigned when there is something to show: handing WinRT a null
            // reference throws, and that would skip Update() and drop the title too.
            RandomAccessStreamReference? cover = LoadCover(artUrl);

            if (cover is not null)
                updater.Thumbnail = cover;

            updater.Update();

            PushTimeline();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SMTC] Метаданные не применены: {ex.Message}");
        }
    }

    public void UpdatePosition(double currentSeconds)
    {
        _positionSeconds = currentSeconds;

        // Windows extrapolates the position itself while the status is Playing, so a
        // push per second is enough; the progress timer ticks far more often than that.
        if (Math.Abs(currentSeconds - _lastPushedPosition) < TimelinePushIntervalSeconds)
            return;

        PushTimeline();
    }

    public void NotifySeeked(double newSeconds)
    {
        _positionSeconds = newSeconds;
        _lastPushedPosition = -1;

        PushTimeline();
    }

    // SMTC owns neither volume nor shuffle: Windows has a single system volume and the
    // shuffle button belongs to the player UI. Nothing to publish.
    public void NotifyVolumeChanged(double normalizedVolume) { }

    public void NotifyShuffleChanged(bool isShuffle) { }

    private void PushTimeline()
    {
        if (_controls is null || _durationSeconds <= 0)
            return;

        try
        {
            var timeline = new SystemMediaTransportControlsTimelineProperties
            {
                StartTime = TimeSpan.Zero,
                MinSeekTime = TimeSpan.Zero,
                Position = TimeSpan.FromSeconds(Math.Max(0, _positionSeconds)),
                EndTime = TimeSpan.FromSeconds(_durationSeconds),
                MaxSeekTime = TimeSpan.FromSeconds(_durationSeconds),
            };

            _controls.UpdateTimelineProperties(timeline);

            _lastPushedPosition = _positionSeconds;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SMTC] Таймлайн не применён: {ex.Message}");
        }
    }

    /// <summary>
    /// Builds the cover reference for the flyout. The stream must outlive this call —
    /// WinRT reads it lazily — so the previous file is closed only now.
    /// </summary>
    private RandomAccessStreamReference? LoadCover(string artUrl)
    {
        _coverStream?.Dispose();
        _coverStream = null;

        try
        {
            if (string.IsNullOrWhiteSpace(artUrl))
                return null;

            string path = artUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase)
                ? new Uri(artUrl).LocalPath
                : artUrl;

            if (!File.Exists(path))
                return null;

            _coverStream = File.OpenRead(path);

            return RandomAccessStreamReference.CreateFromStream(_coverStream.AsRandomAccessStream());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SMTC] Обложка не загружена: {ex.Message}");
            return null;
        }
    }
}
#endif
