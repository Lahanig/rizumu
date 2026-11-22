namespace Rizumu.ViewModels;

public class SettingsPageViewModel
{
    public readonly SettingsViewModel SettingsViewModel;
    private readonly PlayerViewModel _playerViewModel;

    public event Action? OnStateChanged;

    public SettingsPageViewModel(
        SettingsViewModel settingsViewModel,
        PlayerViewModel playerViewModel
    )
    {
        SettingsViewModel = settingsViewModel;
        _playerViewModel = playerViewModel;
    }

    public void UpdateTracks()
    {
        _playerViewModel.UpdateTracks();
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
