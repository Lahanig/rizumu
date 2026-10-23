namespace Rizumu.Models;

public class Track
{
    public string FilePath { get; set; } = "Unknown";
    public string Title { get; set; } = "Unknown";
    public string Artist { get; set; } = "Unknown";
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;
}
