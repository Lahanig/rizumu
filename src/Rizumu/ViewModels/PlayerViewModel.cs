using Rizumu.Services;

namespace Rizumu.ViewModels;

public class PlayerViewModel
{
    private readonly PlaylistService _playlistService;

    public PlaybackViewModel PlaybackViewModel;

    public bool isPlaying = false;

    public event Action? OnStateChanged;

    public PlayerViewModel(PlaybackViewModel playbackViewModel, PlaylistService playlistService)
    {
        _playlistService = playlistService;
        PlaybackViewModel = playbackViewModel;
    }

    public int GetCurrentTrackIndex() => _playlistService.GetCurrentTrackIndex();

    public void NextTrack()
    {
        PlaybackViewModel.NextTrack();
        OnStateChanged?.Invoke();
    }

    public void PrevTrack()
    {
        PlaybackViewModel.PrevTrack();
        OnStateChanged?.Invoke();
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
