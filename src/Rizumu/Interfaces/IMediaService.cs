namespace Rizumu.Interfaces;

/// <summary>
/// Desktop media integration: what every OS expects a music player to expose.
///
/// Linux answers over D-Bus (<c>org.mpris.MediaPlayer2</c>, see <see cref="Services.MprisService"/>),
/// Windows over SMTC (<see cref="Services.WindowsMediaService"/>): media keys, the
/// volume overlay, the mini-player in quick settings and the media flyout.
///
/// The player talks only to this interface, so <c>PlaybackViewModel</c> does not care
/// which one it got. Direction of the arrows matters:
/// <list type="bullet">
/// <item><c>*Requested</c> events come *from* the OS (user pressed a key or a button);</item>
/// <item><c>Notify*</c> / <c>Update*</c> methods go *to* the OS (the player changed state);</item>
/// <item><c>Set*Provider</c> lets the OS ask for a value on demand (MPRIS properties).</item>
/// </list>
/// </summary>
public interface IMediaService
{
    // ---------------------------------------------------------------- from the OS

    event Action? PlayPauseRequested;
    event Action? PlayRequested;
    event Action? PauseRequested;
    event Action? StopRequested;
    event Action? NextRequested;
    event Action? PreviousRequested;

    /// <summary>Relative seek, in microseconds (MPRIS <c>Seek</c>).</summary>
    event Action<long>? SeekRequested;

    /// <summary>Absolute seek, in microseconds (MPRIS <c>SetPosition</c>, SMTC slider).</summary>
    event Action<long>? SetPositionRequested;

    /// <summary>Volume in 0.0 … 1.0.</summary>
    event Action<double>? VolumeChangeRequested;

    event Action<bool>? ShuffleChangeRequested;

    // ---------------------------------------------------------------- setup

    void SetWindow(Gtk.Window window);

    /// <summary>Starts publishing. Safe to call before the window is on screen.</summary>
    void Register();

    void SetVolumeProvider(Func<double> volumeProvider);

    void SetShuffleProvider(Func<bool> shuffleProvider);

    void SetPositionProvider(Func<double> positionProvider);

    // ---------------------------------------------------------------- to the OS

    /// <summary>"Playing", "Paused" or "Stopped".</summary>
    void UpdatePlaybackStatus(string status);

    void UpdateMetadata(string title, string artist, double durationSeconds, string artUrl = "");

    void UpdatePosition(double currentSeconds);

    void NotifySeeked(double newSeconds);

    void NotifyVolumeChanged(double normalizedVolume);

    void NotifyShuffleChanged(bool isShuffle);
}
