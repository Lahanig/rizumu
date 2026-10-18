using System.Text.Json.Serialization;

namespace Rizumu.Models;

public class AppSettings
{
    [JsonPropertyName("music_path")]
    public string MusicPath { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Music");

    [JsonPropertyName("show_sidebar_on_startup")]
    public bool ShowSidebarOnStartup { get; set; } = true;

    // [JsonIgnore]
    [JsonPropertyName("volume")]
    public int CurrentVolume { get; set; } = 33;
}
