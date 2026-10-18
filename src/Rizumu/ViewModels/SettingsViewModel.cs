using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class SettingsViewModel
{
    private readonly SettingsService _settingsService;

    public SettingsViewModel(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public AppSettings GetAllSettings() => _settingsService.GetAllSettings();
}
