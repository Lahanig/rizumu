using Rizumu.Models;
using Rizumu.Services;
using Rizumu.Utility;

namespace Rizumu.ViewModels;

public class PlaybackViewModel
{
    private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;
    private readonly MprisService _mprisService;
    private readonly SettingsService _settingsService;

    private Track? _currentTrack;
    private List<Track> _currentPlaylist;

    private bool? _isPlaying = null;
    private bool _isMuted = false;

    private int _lastVolume = 0;

    public float CurrentSeconds => _audioService.GetCurrentSeconds();
    public float TotalSeconds => _audioService.GetTotalSeconds();
    public float CurrentVolume => _settingsService.GetSettingsPropertyByName<int>("CurrentVolume");

    public bool IsShuffleEnabled => _playlistService.GetIsShaffle();

    // public event Action? OnStateChanged;

    public event Action? OnPlayToggled;
    public event Action<Track, int>? OnTrackSelected;
    public event Action? OnTrackChanged;
    public event Action? OnTrackFinished;
    public event Action? OnMuteVolumeToggled;

    public event Action<int>? OnVolumeChangeRequested;
    public event Action? OnShuffleChangeRequested;

    public PlaybackViewModel(
        RaylibAudioService audioService,
        PlaylistService playlistService,
        MprisService mprisService,
        SettingsService settingsService
    )
    {
        _audioService = audioService;
        _playlistService = playlistService;
        _mprisService = mprisService;
        _settingsService = settingsService;

        _currentTrack = _playlistService.GetCurrentTrack();

        _currentPlaylist = _playlistService.GetCurrentPlaylist();

        _audioService.OnTrackFinished += () =>
        {
            _isPlaying = false;
            OnTrackFinished?.Invoke();

            if (_settingsService.GetSettingsPropertyByName<bool>("PlayNextTrackOnFinish"))
            {
                NextTrack();
            }

            if (_settingsService.GetSettingsPropertyByName<bool>("LoopTrackOnFinish"))
            {
                Track? currentTrack = _playlistService.GetCurrentTrack();

                if (currentTrack != null)
                    SelectTrackAndPlay(currentTrack, false);
            }
        };

        _mprisService.SetVolumeProvider(() => CurrentVolume / 100.0);

        _mprisService.VolumeChangeRequested += normalizedVolume =>
        {
            int volumePercent = (int)Math.Round(normalizedVolume * 100f);

            SetVolume(volumePercent);

            OnVolumeChangeRequested?.Invoke(volumePercent);
        };

        _mprisService.SetShuffleProvider(() => IsShuffleEnabled);

        _mprisService.ShuffleChangeRequested += isShuffle =>
        {
            if (IsShuffleEnabled != isShuffle)
            {
                ToggleShuffle();
            }
        };

        _mprisService.PlayPauseRequested += () => TogglePlayCurrentTrack();
        _mprisService.PlayRequested += () => PlayCurrentTrack();
        _mprisService.PauseRequested += () => PauseCurrentTrack();
        _mprisService.StopRequested += () => StopCurrentTrack();
        _mprisService.NextRequested += () => NextTrack();
        _mprisService.PreviousRequested += () => PrevTrack();

        _mprisService.SeekRequested += offsetMicroseconds =>
        {
            float offsetSeconds = offsetMicroseconds / 1_000_000.0f;
            Seek(CurrentSeconds + offsetSeconds);
        };

        _mprisService.SetPositionRequested += positionMicroseconds =>
        {
            float targetSeconds = positionMicroseconds / 1_000_000.0f;
            Seek(targetSeconds);
        };

        _mprisService.SetPositionProvider(() => CurrentSeconds);
    }

    private bool CheckIsVolumeMuted()
    {
        if (_settingsService.GetSettingsPropertyByName<int>("CurrentVolume") == 0)
        {
            return _isMuted = true;
        }
        else
        {
            return _isMuted = false;
        }
    }

    public void MuteVolumeToggle()
    {
        CheckIsVolumeMuted();

        if (_isMuted != true)
        {
            _lastVolume = _settingsService.GetSettingsPropertyByName<int>("CurrentVolume");
            _settingsService.SetSettingsPropertyByName("CurrentVolume", 0);
        }
        else
        {
            _settingsService.SetSettingsPropertyByName("CurrentVolume", _lastVolume);
        }

        OnMuteVolumeToggled?.Invoke();
    }

    public void NextTrack()
    {
        var nextTrack = _playlistService.MoveNext();

        if (nextTrack != null)
        {
            SelectTrackAndPlay(nextTrack, false);
            OnTrackChanged?.Invoke();
        }
    }

    public void PrevTrack()
    {
        var prevTrack = _playlistService.MovePrevios();

        if (prevTrack != null)
        {
            SelectTrackAndPlay(prevTrack, false);
            OnTrackChanged?.Invoke();
        }
    }

    public void Seek(float currentSeconds)
    {
        _audioService.Seek(currentSeconds);

        _mprisService.NotifySeeked(currentSeconds);
    }

    public Track? GetCurrentTrack()
    {
        _currentTrack = _playlistService.GetCurrentTrack();
        return _currentTrack;
    }

    public void SetCurrentTrackIndex(Track currentTrack) =>
        _playlistService.SetCurrentTrack(currentTrack);

    public List<Track> GetCurrentPlaylist(bool isUpdatePlaylist = false)
    {
        if (isUpdatePlaylist == true)
            _playlistService.UpdateCurrentPlaylist();
        _currentPlaylist = _playlistService.GetCurrentPlaylist();
        return _currentPlaylist;
    }

    public void ToggleShuffle()
    {
        if (!IsShuffleEnabled)
            ShuffleCurrentPlaylist();
        else
        {
            _playlistService.SetCurrentPlaylistByName("default", true);
            _mprisService.NotifyShuffleChanged(false);

            OnShuffleChangeRequested?.Invoke();
        }
    }

    public void ShuffleCurrentPlaylist()
    {
        _playlistService.SetCurrentPlaylistByName("shuffle", isUpdatePlaylist: true);
        _mprisService.NotifyShuffleChanged(true);

        OnShuffleChangeRequested?.Invoke();
    }

    public List<Track> GetShufflePlaylist()
    {
        return _playlistService.GetShufflePlaylist();
    }

    public bool GetIsPlaying()
    {
        if (_isPlaying == null)
        {
            _isPlaying = false;
            return (bool)_isPlaying;
        }
        else
        {
            return (bool)_isPlaying;
        }
    }

    public void SelectTrackAndPlay(Track track, bool isLoadFromLastPlaylistName = true)
    {
        Console.WriteLine($"INFO: Selected track: {track.Title}");

        if (isLoadFromLastPlaylistName)
            _playlistService.SetCurrentPlaylistByName("default", true);

        _playlistService.SetCurrentTrack(track);
        _audioService.LoadAndPlay(track.FilePath);

        _mprisService.UpdatePlaybackStatus("Playing");

        string artUrl = AssetLoader.SaveMprisCover(track.FilePath);

        _mprisService.UpdateMetadata(
            track.Title,
            track.Artist,
            durationSeconds: TotalSeconds,
            artUrl: artUrl
        );

        OnTrackSelected?.Invoke(track, track.Id);

        PlayCurrentTrack();
    }

    public void SelectTrack(Track track)
    {
        Console.WriteLine($"INFO: Selected track: {track.Title}");

        _playlistService.SetCurrentTrack(track);

        _audioService.Load(track.FilePath);

        OnTrackSelected?.Invoke(track, track.Id);
    }

    public void StopCurrentTrack()
    {
        _isPlaying = false;
        _audioService.PauseMusicStream();
        _audioService.Stop();
    }

    public void PlayCurrentTrack()
    {
        if (_isPlaying == false)
            _audioService.PlayMusicStream();

        _isPlaying = true;

        _mprisService.UpdatePlaybackStatus("Playing");

        Console.WriteLine($"INFO: Playing current track now: {GetCurrentTrack()?.Title}");

        OnPlayToggled?.Invoke();
    }

    public void PauseCurrentTrack()
    {
        _isPlaying = false;

        _audioService.PauseMusicStream();

        _mprisService.UpdatePlaybackStatus("Paused");

        Console.WriteLine("Pause");

        OnPlayToggled?.Invoke();
    }

    public void PauseCurrentTrackMusicStream()
    {
        _audioService.PauseMusicStream();

        _mprisService.UpdatePlaybackStatus("Paused");
    }

    public void PlayCurrentTrackMusicStream()
    {
        _audioService.PlayMusicStream();

        _mprisService.UpdatePlaybackStatus("Playing");
    }

    public void TogglePlayCurrentTrack()
    {
        if (GetIsPlaying() == false)
        {
            PlayCurrentTrack();
        }
        else
        {
            PauseCurrentTrack();
        }
    }

    public void SetVolume(float newVolume)
    {
        _mprisService.NotifyVolumeChanged(newVolume / 100.0);

        _settingsService.SetSettingsPropertyByName("CurrentVolume", (int)newVolume);

        _audioService.SetVolume(newVolume / 100f);
    }
}
