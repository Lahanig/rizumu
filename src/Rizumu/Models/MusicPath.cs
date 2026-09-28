namespace Rizumu.Models;

public class MusicPath
{
    public string Path { get; set; } =
        $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/Music";
}
