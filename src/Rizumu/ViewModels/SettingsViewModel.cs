using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class SettingsViewModel
{
    private readonly SettingsService _settingsService;

    public event Action? OnPropertyChanges;

    public SettingsViewModel(SettingsService settingsService)
    {
        _settingsService = settingsService;

        _settingsService.OnPropertyChanges += () =>
        {
            OnPropertyChanges?.Invoke();
        };
    }

    public bool CheckPathIsValid(string path) => _settingsService.CheckPathIsValid(path);

    public AppSettings GetAllSettings() => _settingsService.GetAllSettings();

    public T? GetSettingsPropertyByName<T>(string propertyName) =>
        _settingsService.GetSettingsPropertyByName<T>(propertyName);

    public void SetSettingsPropertyByName(string propertyName, object value) =>
        _settingsService.SetSettingsPropertyByName(propertyName, value);
}
