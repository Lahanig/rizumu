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

    private void SetSettingsByName(string settingsName)
    {
        //todo: make this
    }

    public void SetCurrentSortCriteria(string sortCriteria)
    {
        _settingsService.GetAllSettings().CurrentSortCriteria = sortCriteria;
        _settingsService.Save();
    }
}
