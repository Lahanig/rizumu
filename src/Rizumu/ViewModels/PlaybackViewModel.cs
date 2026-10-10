using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlaybackViewModel
{
    private readonly PlaylistService _playlistService;

    private Track? CurrentTrack;
    private List<Track> CurrentPlaylist;

    private bool isPlaying = false;

    private double CurrentProgress = 0.0;

    // public event Action? OnStateChanged;

    public event Action? OnPlayToggled;
    public event Action<Track>? OnTrackSelected;

    public PlaybackViewModel(PlaylistService playlistService)
    {
        _playlistService = playlistService;

        CurrentTrack = _playlistService.GetCurrentTrack();

        CurrentPlaylist = _playlistService.GetCurrentPlaylist();
    }

    public double GetCurrentProgress()
    {
        return CurrentProgress;
    }

    public Track? GetCurrentTrack()
    {
        CurrentTrack = _playlistService.GetCurrentTrack();
        return CurrentTrack;
    }

    public List<Track> GetCurrentPlaylist()
    {
        CurrentPlaylist = _playlistService.GetCurrentPlaylist();
        return CurrentPlaylist;
    }

    public bool GetIsPlaying()
    {
        return isPlaying;
    }

    public void SelectTrack(Track track)
    {
        Console.WriteLine($"Selected track: {track.Title}");

        _playlistService.SetCurrentTrack(track);

        OnTrackSelected?.Invoke(track);

        PlayCurrentTrack();
    }

    public void PlayCurrentTrack()
    {
        isPlaying = true;

        Console.WriteLine($"Playing current track now: {GetCurrentTrack()?.Title}");

        OnPlayToggled?.Invoke();
    }

    public void PauseCurrentTrack()
    {
        isPlaying = false;

        Console.WriteLine("Pause");

        OnPlayToggled?.Invoke();
    }

    public void TogglePlayCurrentTrack()
    {
        if (isPlaying == false)
        {
            PlayCurrentTrack();
        }
        else
        {
            PauseCurrentTrack();
        }
    }
}
