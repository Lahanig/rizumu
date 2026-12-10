using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Rizumu.Models;

[DynamicallyAccessedMembers(
    DynamicallyAccessedMemberTypes.PublicProperties
        | DynamicallyAccessedMemberTypes.NonPublicProperties
)]
public class AppSettings
{
    [JsonPropertyName("music_path")]
    public string MusicPath { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Music");

    // [JsonPropertyName("show_sidebar_on_startup")]
    // public bool ShowSidebarOnStartup { get; set; } = true;

    [JsonPropertyName("play_next_track_on_finish")]
    public bool PlayNextTrackOnFinish { get; set; } = false;

    [JsonPropertyName("loop_track_on_finish")]
    public bool LoopTrackOnFinish { get; set; } = false;

    [JsonPropertyName("unknown_placeholder")]
    public string UnknownPlaceholder { get; set; } = "Unknown";

    // [JsonIgnore]
    [JsonPropertyName("current_sort_criteria")]
    public string CurrentSortCriteria { get; set; } = "name";

    [JsonPropertyName("volume")]
    public int CurrentVolume { get; set; } = 33;
}
