using Tmds.DBus;

namespace Rizumu.Models;

[Dictionary]
public class PlayerProperties
{
    public string PlaybackStatus { get; set; } = "Stopped"; // "Playing", "Paused", "Stopped"
    public string LoopStatus { get; set; } = "None";
    public double Rate { get; set; } = 1.0;
    public bool Shuffle { get; set; } = false;
    public IDictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    public float Volume { get; set; } = 1.0f;
    public long Position { get; set; } = 0; // In microseconds
    public double MinimumRate { get; set; } = 1.0;
    public double MaximumRate { get; set; } = 1.0;
    public bool CanGoNext { get; set; } = true;
    public bool CanGoPrevious { get; set; } = true;
    public bool CanPlay { get; set; } = true;
    public bool CanPause { get; set; } = true;
    public bool CanSeek { get; set; } = true;
    public bool CanControl { get; set; } = true;
}
