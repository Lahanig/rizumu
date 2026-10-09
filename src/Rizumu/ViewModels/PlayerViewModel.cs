using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    private readonly MusicPath _musicPath;

    public PlaybackViewModel PlaybackViewModel;

    public string MusicPathText => $"{_musicPath.Path}";
    public string CurrentTrackText =>
        $"Track file path: {_playlistService.GetCurrentTrack()?.FilePath}\n Track title: {_playlistService.GetCurrentTrack()?.Title}\n Track duration: {_playlistService.GetCurrentTrack()?.Duration:mm\\:ss}";

    public bool isPlaying = false;

    public event Action? OnStateChanged;

    public PlayerViewModel(
        PlaylistService playlistService,
        MusicPath musicPath,
        PlaybackViewModel playbackViewModel
    )
    {
        _playlistService = playlistService;
        _musicPath = musicPath;
        PlaybackViewModel = playbackViewModel;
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

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
