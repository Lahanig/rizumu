using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class MainViewModel
{
    private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;
    private readonly SettingsService _settingsService;

    private readonly AppModel _appModel;
    private readonly AppSettings _appSettings;

    public PlaybackViewModel PlaybackViewModel { get; }

    public PlayerViewModel Player { get; }
    public SettingsViewModel Settings { get; }

    public MainViewModel()
    {
        _appModel = new AppModel();
        _appSettings = new AppSettings();

        _settingsService = new SettingsService(_appSettings);
        _playlistService = new PlaylistService(_settingsService.GetAllSettings().MusicPath);
        _audioService = new RaylibAudioService();

        PlaybackViewModel = new PlaybackViewModel(_audioService, _playlistService);

        Player = new PlayerViewModel(PlaybackViewModel, _playlistService);
        Settings = new SettingsViewModel(_appModel);
    }

    public void DisposeAudioService() => _audioService.Dispose();
}
