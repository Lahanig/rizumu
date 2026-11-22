using Rizumu.Models;
using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    public SettingsViewModel SettingsViewModel;
    public PlaybackViewModel PlaybackViewModel;

    public bool isPlaying = false;

    public event Action? OnStateChanged;
    public event Action<string>? OnCurrentPlayListSorted;
    public event Action? OnMusicPathChanged;

    public PlayerViewModel(
        PlaybackViewModel playbackViewModel,
        SettingsViewModel settingsViewModel,
        PlaylistService playlistService
    )
    {
        _playlistService = playlistService;
        PlaybackViewModel = playbackViewModel;
        SettingsViewModel = settingsViewModel;

        PlaybackViewModel.OnTrackChanged += () => OnStateChanged?.Invoke();
    }

    public int GetCurrentTrackIndex() => _playlistService.GetCurrentTrackIndex();

    public void UpdateTracks()
    {
        OnMusicPathChanged?.Invoke();
    }

    public void NextTrack()
    {
        PlaybackViewModel.NextTrack();
    }

    public void PrevTrack()
    {
        PlaybackViewModel.PrevTrack();
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }

    public void SetCurrentSortCriteria(string criteria)
    {
        SettingsViewModel.SetSettingsPropertyByName("CurrentSortCriteria", criteria);
    }

    public void ExecutePlaylistSort(string criteria, Track? currentTrack)
    {
        switch (criteria)
        {
            case "name":
                Console.WriteLine("Sort by name(A-Z)");
                _playlistService.SortCurrentPlaylistByName();
                break;
            case "name-reverse":
                Console.WriteLine("Sort by name(Z-A)");
                _playlistService.SortCurrentPlaylistByNameReverse();
                break;
            case "artist":
                Console.WriteLine("Sort by artist");
                _playlistService.SortCurrentPlaylistByArtist();
                break;
            case "artist-reverse":
                Console.WriteLine("Sort by artist desc");
                _playlistService.SortCurrentPlaylistByArtistReverse();
                break;
            case "duration":
                Console.WriteLine("Sort by duration");
                _playlistService.SortCurrentPlaylistByDuration();
                break;
            case "duration-reverse":
                Console.WriteLine("Sort by duration desc");
                _playlistService.SortCurrentPlaylistByDurationReverse();
                break;
        }

        if (currentTrack != null)
            PlaybackViewModel.SetCurrentTrackIndex(currentTrack);
        SetCurrentSortCriteria(criteria);
        OnCurrentPlayListSorted?.Invoke(criteria);
    }
}
