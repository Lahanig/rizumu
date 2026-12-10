using System.Reflection;
using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class MainViewModel
{
    private readonly Gtk.Application _app;

    private readonly RaylibAudioService _audioService;
    private readonly PlaylistService _playlistService;
    public readonly SettingsService _settingsService;
    public readonly MprisService _mprisService;

    private readonly AppSettings _appSettings;

    public PlaybackViewModel PlaybackViewModel { get; }
    public SettingsViewModel SettingsViewModel { get; }

    public PlayerViewModel PlayerPage { get; }
    public SettingsPageViewModel SettingsPage { get; }

    public event Action? OnSettingsOverlayToggled;
    public event Action? OnAboutOverlayToggled;

    public MainViewModel(Gtk.Application app)
    {
        _app = app;

        _appSettings = new AppSettings();

        _settingsService = new SettingsService(_appSettings);
        _playlistService = new PlaylistService(_settingsService);
        _audioService = new RaylibAudioService(_settingsService);

        _mprisService = new MprisService(_app);

        SettingsViewModel = new SettingsViewModel(_settingsService);

        PlaybackViewModel = new PlaybackViewModel(
            _audioService,
            _playlistService,
            _mprisService,
            _settingsService
        );

        PlayerPage = new PlayerViewModel(
            playbackViewModel: PlaybackViewModel,
            settingsViewModel: SettingsViewModel,
            playlistService: _playlistService
        );
        SettingsPage = new SettingsPageViewModel(SettingsViewModel, PlayerPage);
    }

    public void DisposeAudioService() => _audioService.Dispose();

    public void ExecuteBurgerMenu(string action)
    {
        switch (action)
        {
            case "settings":
                OnSettingsOverlayToggled?.Invoke();
                break;
            case "about":
                OnAboutOverlayToggled?.Invoke();
                break;
        }
    }
}
