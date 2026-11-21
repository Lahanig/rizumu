namespace Rizumu.ViewModels;

public class SettingsPageViewModel
{
    public readonly SettingsViewModel SettingsViewModel;

    public event Action? OnStateChanged;

    public SettingsPageViewModel(SettingsViewModel settingsViewModel)
    {
        SettingsViewModel = settingsViewModel;
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
