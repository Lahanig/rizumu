using System;
using Rizumu.Models;

namespace Rizumu.Services;

public class PlaylistService
{
    private readonly SettingsService _settingsService;
    private String _musicPath;

    private int _currentTrackIndex = -1;
    private List<Track> _currentPlaylist = [];

    public PlaylistService(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _musicPath =
            _settingsService.GetSettingsPropertyByName<string>("MusicPath")
            ?? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);

        UpdateCurrentPlaylist();
    }

    private void UpdateMusicPath()
    {
        _musicPath =
            _settingsService.GetSettingsPropertyByName<string>("MusicPath")
            ?? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
    }

    public void UpdateCurrentPlaylist()
    {
        UpdateMusicPath();
        _currentPlaylist = GeneratePlaylist(_musicPath);
        switch (_settingsService.GetSettingsPropertyByName<string>("CurrentSortCriteria"))
        {
            case "name":
                SortCurrentPlaylistByName();
                break;
            case "name-reverse":
                SortCurrentPlaylistByNameReverse();
                break;
            case "artist":
                SortCurrentPlaylistByArtist();
                break;
            case "artist-reverse":
                SortCurrentPlaylistByArtistReverse();
                break;
            case "duration":
                SortCurrentPlaylistByDuration();
                break;
            case "duration-reverse":
                SortCurrentPlaylistByDurationReverse();
                break;
        }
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

    public List<Track> SortCurrentPlaylistByName()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackA.Title, trackB.Title, StringComparison.OrdinalIgnoreCase)
        );

        return _currentPlaylist;
    }

    public List<Track> SortCurrentPlaylistByNameReverse()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackB.Title, trackA.Title, StringComparison.OrdinalIgnoreCase)
        );

        return _currentPlaylist;
    }

    public List<Track> SortCurrentPlaylistByDuration()
    {
        _currentPlaylist.Sort((trackA, trackB) => trackA.Duration.CompareTo(trackB.Duration));

        return _currentPlaylist;
    }

    public List<Track> SortCurrentPlaylistByDurationReverse()
    {
        _currentPlaylist.Sort((trackA, trackB) => trackB.Duration.CompareTo(trackA.Duration));

        return _currentPlaylist;
    }

    public List<Track> SortCurrentPlaylistByArtist()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackA.Artist, trackB.Artist, StringComparison.OrdinalIgnoreCase)
        );

        return _currentPlaylist;
    }

    public List<Track> SortCurrentPlaylistByArtistReverse()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackB.Artist, trackA.Artist, StringComparison.OrdinalIgnoreCase)
        );

        return _currentPlaylist;
    }

    public List<Track> GetCurrentPlaylist()
    {
        // _currentPlaylist = GeneratePlaylist(_musicPath);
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
        if (!Directory.Exists(musicPath))
            Directory.CreateDirectory(musicPath);

        List<Track> newPlaylist = new List<Track>();

        foreach (string trackFile in Directory.GetFiles(musicPath))
        {
            if (!Path.GetExtension(trackFile).Equals(".mp3", StringComparison.OrdinalIgnoreCase))
                continue;

            Track newTrack = new Track(_settingsService.GetAllSettings());
            newTrack.FilePath = trackFile;
            newTrack.Title = Path.GetFileNameWithoutExtension(trackFile);
            newTrack.Artist =
                _settingsService.GetSettingsPropertyByName<string>("UnknownPlaceholder")
                ?? "Unknown";

            try
            {
                using (var tfile = TagLib.File.Create(trackFile))
                {
                    TimeSpan duration = tfile.Properties.Duration;

                    newTrack.Duration = duration;

                    if (!string.IsNullOrWhiteSpace(tfile.Tag.Title))
                    {
                        newTrack.Title = tfile.Tag.Title;
                    }

                    if (!string.IsNullOrWhiteSpace(tfile.Tag.FirstPerformer))
                    {
                        newTrack.Artist = tfile.Tag.FirstPerformer;
                    }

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
