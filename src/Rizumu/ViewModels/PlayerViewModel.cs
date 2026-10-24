using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    public SettingsViewModel SettingsViewModel;
    public PlaybackViewModel PlaybackViewModel;

    public bool isPlaying = false;

    public event Action? OnStateChanged;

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
}
