using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    private readonly MusicPath _musicPath;

    public string MusicPathText => $"{_musicPath.Path}";
    public string CurrentTrackText =>
        $"Track file path: {_playlistService.GetCurrentTrack()?.FilePath}\n Track title: {_playlistService.GetCurrentTrack()?.Title}\n Track duration: {_playlistService.GetCurrentTrack()?.Duration:mm\\:ss}";

    public bool isPlaying = false;

    public event Action? OnStateChanged;

    public PlayerViewModel(PlaylistService playlistService, MusicPath musicPath)
    {
        _playlistService = playlistService;
        _musicPath = musicPath;
    }

    public Track? GetCurrentTrack()
    {
        return _playlistService.GetCurrentTrack();
    }

    public List<Track> GetCurrentPlaylist()
    {
        return _playlistService.GetCurrentPlaylist();
    }

    public bool GetIsPlaying()
    {
        return isPlaying;
    }

    // public Widget GetCurrentTrackWidget()
    // {
    //     var currentTrack = _playlistService.GetCurrentTrack();
    //     var trackRenderer = new TrackRowRenderer();
    //
    //     if (currentTrack != null)
    //     {
    //         trackRenderer.Bind(currentTrack);
    //     }
    //
    //     return trackRenderer.Root;
    // }

    public void SelectTrack(Track track)
    {
        Console.WriteLine($"Selected track: {track.Title}");

        _playlistService.SetCurrentTrack(track);

        PlayCurrentTrack();
    }

    public void PlayCurrentTrack()
    {
        isPlaying = true;

        Console.WriteLine($"Playing current track now: {GetCurrentTrack()?.Title}");

        OnStateChanged?.Invoke();
    }

    public void PauseCurrentTrack()
    {
        isPlaying = false;

        Console.WriteLine("Pause");

        OnStateChanged?.Invoke();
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

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
