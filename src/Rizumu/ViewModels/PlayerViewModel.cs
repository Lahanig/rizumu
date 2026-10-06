using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    private readonly AppModel _model;
    private readonly MusicPath _musicPath;

    public string LabelText => $"Click count {_model.Counter}";
    public string MusicPathText => $"{_musicPath.Path}";
    public string CurrentTrackText =>
        $"Track file path: {_playlistService.GetCurrentTrack()?.FilePath}\n Track title: {_playlistService.GetCurrentTrack()?.Title}\n Track duration: {_playlistService.GetCurrentTrack()?.Duration:mm\\:ss}";

    public event Action? OnStateChanged;

    public PlayerViewModel(PlaylistService playlistService, AppModel model, MusicPath musicPath)
    {
        _playlistService = playlistService;
        _model = model;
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
        Console.WriteLine($"Playing current track now: {GetCurrentTrack()?.Title}");
    }

    public void IncrementCounter()
    {
        _model.Counter++;
        OnStateChanged?.Invoke();
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
