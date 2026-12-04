using Rizumu.Services;

namespace Rizumu.Models;

public class Track
{
    public int Id { get; set; } = 0;
    public string FilePath { get; set; } = "Unknown";
    public string Title { get; set; } = "Unknown";
    public string Artist { get; set; } = "Unknown";
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;

    public Track(AppSettings appSettings)
    {
        var settingsService = new SettingsService(appSettings);

        string? unknownPlaceholder = settingsService.GetSettingsPropertyByName<string>(
            "UnknownPlaceholder"
        );

        if (unknownPlaceholder != null)
        {
            Title = unknownPlaceholder;
            Artist = unknownPlaceholder;
        }
    }
}
