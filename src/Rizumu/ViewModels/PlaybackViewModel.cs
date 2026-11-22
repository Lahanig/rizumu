using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlaybackViewModel
{
    private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;
    private readonly SettingsService _settingsService;

    private Track? _currentTrack;
    private List<Track> _currentPlaylist;

    private bool? _isPlaying = null;

    public float CurrentSeconds => _audioService.GetCurrentSeconds();
    public float TotalSeconds => _audioService.GetTotalSeconds();
    public float CurrentVolume => _settingsService.GetSettingsPropertyByName<int>("CurrentVolume");

    // public event Action? OnStateChanged;

    public event Action? OnPlayToggled;
    public event Action<Track>? OnTrackSelected;
    public event Action? OnTrackChanged;
    public event Action? OnTrackFinished;

    public PlaybackViewModel(
        RaylibAudioService audioService,
        PlaylistService playlistService,
        SettingsService settingsService
    )
    {
        _audioService = audioService;
        _playlistService = playlistService;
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
        };
    }

    public void NextTrack()
    {
        var nextTrack = _playlistService.MoveNext();

        if (nextTrack != null)
        {
            SelectTrackAndPlay(nextTrack);
            OnTrackChanged?.Invoke();
        }
    }

    public void PrevTrack()
    {
        var prevTrack = _playlistService.MovePrevios();

        if (prevTrack != null)
        {
            SelectTrackAndPlay(prevTrack);
            OnTrackChanged?.Invoke();
        }
    }

    public void Seek(float currentSeconds)
    {
        _audioService.Seek(currentSeconds);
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

    public void SelectTrackAndPlay(Track track)
    {
        Console.WriteLine($"INFO: Selected track: {track.Title}");

        _playlistService.SetCurrentTrack(track);
        _audioService.LoadAndPlay(track.FilePath);

        OnTrackSelected?.Invoke(track);

        PlayCurrentTrack();
    }

    public void SelectTrack(Track track)
    {
        Console.WriteLine($"INFO: Selected track: {track.Title}");

        _playlistService.SetCurrentTrack(track);

        _audioService.Load(track.FilePath);

        OnTrackSelected?.Invoke(track);
    }

    public void PlayCurrentTrack()
    {
        if (_isPlaying == false)
            _audioService.PlayMusicStream();

        _isPlaying = true;

        Console.WriteLine($"INFO: Playing current track now: {GetCurrentTrack()?.Title}");

        OnPlayToggled?.Invoke();
    }

    public void PauseCurrentTrack()
    {
        _isPlaying = false;

        _audioService.PauseMusicStream();

        Console.WriteLine("Pause");

        OnPlayToggled?.Invoke();
    }

    public void PauseCurrentTrackMusicStream()
    {
        _audioService.PauseMusicStream();
    }

    public void PlayCurrentTrackMusicStream()
    {
        _audioService.PlayMusicStream();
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
        _settingsService.SetSettingsPropertyByName("CurrentVolume", (int)newVolume);

        _audioService.SetVolume(newVolume / 100f);
    }
}
