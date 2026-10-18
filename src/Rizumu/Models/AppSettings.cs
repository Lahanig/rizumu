using System.Text.Json.Serialization;

namespace Rizumu.Models;

public class AppSettings
{
    [JsonPropertyName("music_path")]
    public string MusicPath { get; set; } =
        $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/Music";

    // [JsonIgnore]
    [JsonPropertyName("volume")]
    public int CurrentVolume { get; set; } = 33;
}
