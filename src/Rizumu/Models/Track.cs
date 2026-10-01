namespace Rizumu.Models;

public class Track
{
    public string FilePath { get; set; } = "";
    public string Title { get; set; } = "";
    public TimeSpan Duration { get; set; } = TimeSpan.Zero;
}
