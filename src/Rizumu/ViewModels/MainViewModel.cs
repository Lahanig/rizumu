using System.Reflection;
using Rizumu.Interfaces;
using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class MainViewModel
{
    private readonly Gtk.Application _app;

    private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;
    public readonly SettingsService _settingsService;
    public readonly IMediaService _mediaService;

    private readonly AppSettings _appSettings;

    public PlaybackViewModel PlaybackViewModel { get; }
    public SettingsViewModel SettingsViewModel { get; }

    public PlayerViewModel PlayerPage { get; }
    public SettingsPageViewModel SettingsPage { get; }

    public event Action? OnSettingsOverlayToggled;
    public event Action? OnAboutOverlayToggled;

    public MainViewModel(Gtk.Application app)
    {
        _app = app;

        _appSettings = new AppSettings();

        _settingsService = new SettingsService(_appSettings);
        _playlistService = new PlaylistService(_settingsService);
        _audioService = new RaylibAudioService(_settingsService);

        // MPRIS is D-Bus, which Windows does not have; there the same job is done by
        // SMTC. Everything above this line is platform neutral. The Windows backend
        // only exists in a Windows build, so the choice itself has to be compiled
        // out on Linux - otherwise the type is missing and the build fails.
#if RIZUMU_WINDOWS_SMTC
        _mediaService = OperatingSystem.IsWindows()
            ? new WindowsMediaService()
            : new MprisService(_app);
#else
        _mediaService = new MprisService(_app);
#endif

        SettingsViewModel = new SettingsViewModel(_settingsService);

        PlaybackViewModel = new PlaybackViewModel(
            _audioService,
            _playlistService,
            _mediaService,
            _settingsService
        );

        PlayerPage = new PlayerViewModel(
            playbackViewModel: PlaybackViewModel,
            settingsViewModel: SettingsViewModel,
            playlistService: _playlistService
        );
        SettingsPage = new SettingsPageViewModel(SettingsViewModel, PlayerPage);
    }

    public void DisposeAudioService() => _audioService.Dispose();

    /// <summary>
    /// Plays a file handed to the process on the command line - what happens when
    /// Rizumu is the handler for .mp3 and the user double clicks one in Explorer.
    /// </summary>
    public bool PlayExternalFile(string filePath)
    {
        Track? track = _playlistService.AddExternalTrack(filePath);

        if (track is null)
        {
            Console.WriteLine($"[Open] Cannot play this file: {filePath}");
            return false;
        }

        PlaybackViewModel.SelectTrackAndPlay(track, isLoadFromLastPlaylistName: false);
        PlayerPage.NotifyPlaylistChanged();

        return true;
    }

    public void ExecuteBurgerMenu(string action)
    {
        switch (action)
        {
            case "settings":
                OnSettingsOverlayToggled?.Invoke();
                break;
            case "about":
                OnAboutOverlayToggled?.Invoke();
                break;
        }
    }
}
