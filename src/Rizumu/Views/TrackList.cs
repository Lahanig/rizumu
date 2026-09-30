using Gtk;
using Rizumu.Services;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class TrackListWidget
{
    private readonly PlaylistService _playlistService;

    public ScrolledWindow Widget { get; }

    public TrackListWidget(PlaylistService playlistService)
    {
        _playlistService = playlistService;

        Widget = ScrolledWindow.New();
    }
}
