using System.Reflection;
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
    public SettingsViewModel SettingsViewModel { get; }

    public PlayerViewModel PlayerPage { get; }
    public SettingsPageViewModel SettingsPage { get; }

    public MainViewModel()
    {
        _appModel = new AppModel();
        _appSettings = new AppSettings();

        _settingsService = new SettingsService(_appSettings);
        _playlistService = new PlaylistService(_settingsService.GetAllSettings());
        _audioService = new RaylibAudioService(
            _settingsService.GetSettingsPropertyByName<int>("CurrentVolume")
        );

        SettingsViewModel = new SettingsViewModel(_settingsService);

        PlaybackViewModel = new PlaybackViewModel(
            _audioService,
            _playlistService,
            _settingsService
        );

        PlayerPage = new PlayerViewModel(
            playbackViewModel: PlaybackViewModel,
            settingsViewModel: SettingsViewModel,
            playlistService: _playlistService
        );
        SettingsPage = new SettingsPageViewModel(SettingsViewModel);
    }

    public void DisposeAudioService() => _audioService.Dispose();
}
