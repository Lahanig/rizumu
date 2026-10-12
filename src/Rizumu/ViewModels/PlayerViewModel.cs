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
        var nextTrack = _playlistService.MoveNext();

        if (nextTrack != null)
        {
            PlaybackViewModel.SelectTrackAndPlay(nextTrack);
            OnStateChanged?.Invoke();
        }
    }

    public void PrevTrack()
    {
        var prevTrack = _playlistService.MovePrevios();

        if (prevTrack != null)
        {
            PlaybackViewModel.SelectTrackAndPlay(prevTrack);
            OnStateChanged?.Invoke();
        }
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
