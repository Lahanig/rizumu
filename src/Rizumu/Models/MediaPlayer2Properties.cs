using Tmds.DBus;

namespace Rizumu.Models;

[Dictionary]
public class MediaPlayer2Properties
{
    public bool CanQuit { get; set; } = true;
    public bool CanRaise { get; set; } = true;
    public bool HasTrackList { get; set; } = false;
    public string Identity { get; set; } = "Rizumu";
    public string DesktopEntry { get; set; } = "org.lahanig.rizumu";
    public string[] SupportedUriSchemes { get; set; } = ["file", "http", "https"];
    public string[] SupportedMineTypes { get; set; } = ["audio/mpeg", "audio/flac", "audio/ogg"];
}
