using System;
using Rizumu.Models;

namespace Rizumu.Services;

public class PlaylistService
{
    private readonly MusicPath _musicPath;

    private Track CurrentTrack;
    private readonly List<Track> CurrentPlaylist;

    public PlaylistService(MusicPath musicPath)
    {
        _musicPath = musicPath;

        CurrentPlaylist = GeneratePlaylist(_musicPath.Path);

        if (CurrentPlaylist.Count != 0)
        {
            CurrentTrack = CurrentPlaylist[0];
        }
        else
        {
            CurrentTrack = new Track();
        }
    }

    public void SetCurrentTrack(Track track)
    {
        CurrentTrack = track;
    }

    public Track GetCurrentTrack()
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

            try
            {
                using (var tfile = TagLib.File.Create(trackFile))
                {
                    TimeSpan duration = tfile.Properties.Duration;

                    newTrack.Duration = duration;

                    // Console.WriteLine($"Длительность: {duration:mm\\:ss}");
                }
            }
            catch (TagLib.UnsupportedFormatException)
            {
                Console.WriteLine("Error: File format not supported");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error will file read {ex.Message}");
            }

            newPlaylist.Add(newTrack);
        }

        return newPlaylist;
    }
}
