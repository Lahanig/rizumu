using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Rizumu.Models;

namespace Rizumu.Services;

public class PlaylistService
{
    private readonly SettingsService _settingsService;
    private String _musicPath;

    private string _lastPlaylistName = "default";
    private string _currentPlaylistName = "default";

    private List<Track> _defaultPlaylist = [];
    private List<Track> _shufflePlaylist = [];

    private int _currentTrackIndex = -1;
    private List<Track> _currentPlaylist = [];

    public PlaylistService(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _musicPath =
            _settingsService.GetSettingsPropertyByName<string>("MusicPath")
            ?? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);

        _defaultPlaylist = GeneratePlaylist(_musicPath);
        _shufflePlaylist = GeneratePlaylist(_musicPath);
        ShufflePlaylist();

        UpdateCurrentPlaylist();
    }

    public bool GetIsShaffle()
    {
        if (_currentPlaylistName == "shuffle")
            return true;
        else
            return false;
    }

    public List<Track> GetShufflePlaylist()
    {
        return _shufflePlaylist;
    }

    private List<Track> ShufflePlaylist()
    {
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(_shufflePlaylist));

        return _shufflePlaylist;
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
        _currentPlaylist = GetPlaylistByName(_lastPlaylistName, true);

        // foreach (var track in _currentPlaylist)
        // {
        //     Console.WriteLine(track.Title);
        // }

        if (_lastPlaylistName == "shuffle")
            return;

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

    private List<Track> UpdatePlaylist(List<Track> playlist, string musicPath)
    {
        return playlist = GeneratePlaylist(musicPath);
    }

    public List<Track> GetPlaylistByName(string name, bool isUpdatePlaylist = false)
    {
        switch (name)
        {
            case "default":
                if (isUpdatePlaylist)
                    _defaultPlaylist = UpdatePlaylist(_defaultPlaylist, _musicPath);
                return _defaultPlaylist;
            case "shuffle":
                if (isUpdatePlaylist)
                {
                    _shufflePlaylist = UpdatePlaylist(_shufflePlaylist, _musicPath);
                    ShufflePlaylist();
                }
                return _shufflePlaylist;
            default:
                if (isUpdatePlaylist)
                    _defaultPlaylist = UpdatePlaylist(_defaultPlaylist, _musicPath);
                return _defaultPlaylist;
        }
    }

    public void SetCurrentPlaylistFromLastName()
    {
        _currentPlaylist = GetPlaylistByName(_lastPlaylistName);
    }

    public void SetCurrentPlaylistName(string name, bool isSaveName)
    {
        _currentPlaylistName = name;

        if (!isSaveName)
        {
            _lastPlaylistName = _currentPlaylistName;
        }
    }

    public void SetCurrentPlaylistByName(
        string name,
        bool isSaveName = true,
        bool isUpdatePlaylist = false
    )
    {
        _currentPlaylistName = name;

        Track? currentTrack = GetCurrentTrack();

        if (isSaveName)
        {
            _lastPlaylistName = _currentPlaylistName;
        }

        _currentPlaylist = GetPlaylistByName(_currentPlaylistName, isUpdatePlaylist);

        // _currentPlaylist = UpdatePlaylistTrackId(_currentPlaylist);

        if (currentTrack != null)
            SetCurrentTrack(currentTrack);
    }

    public int GetCurrentTrackIndex() => _currentTrackIndex;

    public void SetCurrentTrack(Track track)
    {
        // _currentTrackIndex = _currentPlaylist.IndexOf(track);

        UpdatePlaylistTrackId(_currentPlaylist);

        _currentTrackIndex = track.Id;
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

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> SortCurrentPlaylistByNameReverse()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackB.Title, trackA.Title, StringComparison.OrdinalIgnoreCase)
        );

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> SortCurrentPlaylistByDuration()
    {
        _currentPlaylist.Sort((trackA, trackB) => trackA.Duration.CompareTo(trackB.Duration));

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> SortCurrentPlaylistByDurationReverse()
    {
        _currentPlaylist.Sort((trackA, trackB) => trackB.Duration.CompareTo(trackA.Duration));

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> SortCurrentPlaylistByArtist()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackA.Artist, trackB.Artist, StringComparison.OrdinalIgnoreCase)
        );

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> SortCurrentPlaylistByArtistReverse()
    {
        _currentPlaylist.Sort(
            (trackA, trackB) =>
                string.Compare(trackB.Artist, trackA.Artist, StringComparison.OrdinalIgnoreCase)
        );

        return UpdatePlaylistTrackId(_currentPlaylist);
    }

    public List<Track> GetCurrentPlaylist()
    {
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

    public List<Track> UpdatePlaylistTrackId(List<Track> playlist)
    {
        var i = 0;

        foreach (var track in playlist)
        {
            track.Id = i;
            i++;
        }

        return playlist;
    }

    private List<Track> GeneratePlaylist(string musicPath)
    {
        if (!Directory.Exists(musicPath))
            Directory.CreateDirectory(musicPath);

        List<Track> newPlaylist = new List<Track>();

        int i = 0;
        foreach (string trackFile in Directory.GetFiles(musicPath))
        {
            if (!Path.GetExtension(trackFile).Equals(".mp3", StringComparison.OrdinalIgnoreCase))
                continue;
            Track newTrack = new Track(_settingsService.GetAllSettings());
            newTrack.Id = i;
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
            i++;
        }

        return newPlaylist;
    }
}
