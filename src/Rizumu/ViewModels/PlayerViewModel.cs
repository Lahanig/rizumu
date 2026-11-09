using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    public SettingsViewModel SettingsViewModel;
    public PlaybackViewModel PlaybackViewModel;

    public bool isPlaying = false;

    public event Action? OnStateChanged;
    public event Action? OnCurrentPlayListSorted;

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

    public void ExecutePlaylistSort(string criteria)
    {
        switch (criteria)
        {
            case "name":
                Console.WriteLine("Sort by name(A-Z)");
                _playlistService.SortCurrentPlaylistByName();
                OnCurrentPlayListSorted?.Invoke();
                break;
            case "name-reverse":
                Console.WriteLine("Sort by name(Z-A)");
                _playlistService.ReverseSortCurrentPlaylistByName();
                OnCurrentPlayListSorted?.Invoke();
                break;
            case "artist":
                Console.WriteLine("Sort by artist");
                _playlistService.SortCurrentPlaylistByArtist();
                OnCurrentPlayListSorted?.Invoke();
                break;
            case "duration":
                Console.WriteLine("Sort by duration");
                _playlistService.SortCurrentPlaylistByDuration();
                OnCurrentPlayListSorted?.Invoke();
                break;
        }
    }
}
