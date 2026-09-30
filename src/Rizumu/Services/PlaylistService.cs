using Rizumu.Models;

namespace Rizumu.Services;

public class PlaylistService
{
    private readonly MusicPath _musicPath;

    private readonly Track? CurrentTrack = null;
    private readonly List<Track> CurrentPlaylist;

    public PlaylistService(MusicPath musicPath)
    {
        _musicPath = musicPath;

        CurrentPlaylist = GeneratePlaylist(_musicPath.Path);

        if (CurrentPlaylist.Count != 0)
        {
            CurrentTrack = CurrentPlaylist[0];
        }
    }

    public Track? GetCurrentTrack()
    {
        return CurrentTrack;
    }

    public List<Track> GetCurrentPlaylist()
    {
        return CurrentPlaylist;
    }

    private List<Track> GeneratePlaylist(string musicPath)
    {
        List<Track> newPlaylist = new List<Track>();

        foreach (string trackFile in Directory.GetFiles(musicPath))
        {
            Track newTrack = new Track();
            newTrack.FilePath = trackFile;
            newTrack.Title = Path.GetFileNameWithoutExtension(trackFile);

            newPlaylist.Add(newTrack);
        }

        return newPlaylist;
    }
}
