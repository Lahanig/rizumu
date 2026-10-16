using System;
using Rizumu.Models;

namespace Rizumu.Services;

public class PlaylistService
{
    private readonly MusicPath _musicPath;

    private int _currentTrackIndex = -1;
    private List<Track> _currentPlaylist = [];

    public PlaylistService(MusicPath musicPath)
    {
        _musicPath = musicPath;
    }

    public int GetCurrentTrackIndex() => _currentTrackIndex;

    public void SetCurrentTrack(Track track)
    {
        _currentTrackIndex = _currentPlaylist.IndexOf(track);
    }

    public Track? GetCurrentTrack() =>
        (_currentTrackIndex >= 0 && _currentTrackIndex < _currentPlaylist.Count)
            ? _currentPlaylist[_currentTrackIndex]
            : null;

    public List<Track> GetCurrentPlaylist()
    {
        _currentPlaylist = GeneratePlaylist(_musicPath.Path);
        return _currentPlaylist;
    }

    public Track? MoveNext()
    {
        if (_currentPlaylist.Count == 0)
            return null;

        _currentTrackIndex = (_currentTrackIndex + 1) % _currentPlaylist.Count;

        return GetCurrentTrack();
    }

    public Track? MovePrevios()
    {
        if (_currentPlaylist.Count == 0)
            return null;

        _currentTrackIndex--;

        if (_currentTrackIndex < 0)
            _currentTrackIndex = _currentPlaylist.Count - 1;

        return GetCurrentTrack();
    }

    private List<Track> GeneratePlaylist(string musicPath)
    {
        List<Track> newPlaylist = new List<Track>();

        foreach (string trackFile in Directory.GetFiles(musicPath))
        {
            if (!Path.GetExtension(trackFile).Equals(".mp3", StringComparison.OrdinalIgnoreCase)) continue;
            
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
