using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class MainViewModel
{
    // private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;

    private readonly MusicPath _musicPath;
    private readonly AppModel _appModel;

    public PlaybackViewModel PlaybackViewModel { get; }

    public PlayerViewModel Player { get; }
    public SettingsViewModel Settings { get; }

    public MainViewModel()
    {
        _appModel = new AppModel();
        _musicPath = new MusicPath();

        _playlistService = new PlaylistService(_musicPath);
        // _audioService = new RayLibAudioService();

        PlaybackViewModel = new PlaybackViewModel(_playlistService);

        Player = new PlayerViewModel(_playlistService, _musicPath, PlaybackViewModel);
        Settings = new SettingsViewModel(_appModel);
    }
}
