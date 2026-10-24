using Rizumu.Services;

namespace Rizumu.Models;

public class Track
{
    public string FilePath { get; set; } = "Unknown";
    public string Title { get; set; } = "Unknown";
    public string Artist { get; set; } = "Unknown";
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;

    public Track(AppSettings appSettings)
    {
        var settingsService = new SettingsService(appSettings);

        string unknownPlaceholder = settingsService.GetAllSettings().UnknownPlaceholder;

        Title = unknownPlaceholder;
        Artist = unknownPlaceholder;
    }
}
