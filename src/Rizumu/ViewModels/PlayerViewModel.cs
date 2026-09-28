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
        $"Track file path: {_playlistService.CurrentTrack?.FilePath}\n Track title: {_playlistService.CurrentTrack?.Title}";

    public event Action? OnStateChanged;

    public PlayerViewModel(PlaylistService playlistService, AppModel model, MusicPath musicPath)
    {
        _playlistService = playlistService;
        _model = model;
        _musicPath = musicPath;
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
