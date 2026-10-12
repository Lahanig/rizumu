using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class MainViewModel
{
    private readonly RaylibAudioService _audioService;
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
        _audioService = new RaylibAudioService();

        PlaybackViewModel = new PlaybackViewModel(_audioService, _playlistService);

        Player = new PlayerViewModel(PlaybackViewModel, _playlistService);
        Settings = new SettingsViewModel(_appModel);
    }

    public void DisposeAudioService() => _audioService.Dispose();
}
