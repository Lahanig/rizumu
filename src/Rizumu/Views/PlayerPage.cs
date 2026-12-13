using Gtk;
using Rizumu.Interfaces;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class PlayerPage : IUpdatablePage
{
    public Box Widget { get; }

    private readonly PlayerViewModel _viewModel;

    // private readonly Label _lblCurrentTrack;
    // private readonly Label _lblMusicPath;

    private readonly TrackListWidget _trackListWidget;
    private readonly PlayerPanelWidget _playerPanelWidget;
    private readonly PageHeaderWidget _pageHeader;

    public PlayerPage(PlayerViewModel viewModel)
    {
        _viewModel = viewModel;

        Widget = Box.New(Orientation.Vertical, 0);
        Widget.MarginTop = 20;
        Widget.MarginBottom = 20;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;

        Widget.Hexpand = true;
        Widget.Halign = Align.Fill;

        _pageHeader = new PageHeaderWidget("Downloaded tracks", showCloseBtn: false);

        Widget.Append(_pageHeader.Widget);

        var currentTrack = _viewModel.PlaybackViewModel.GetCurrentTrack();

        if (currentTrack == null)
            currentTrack = new Track(_viewModel.SettingsViewModel.GetAllSettings());

        _playerPanelWidget = new PlayerPanelWidget(currentTrack, _viewModel.PlaybackViewModel);

        _playerPanelWidget.NextBtnClicked += () =>
        {
            _viewModel.NextTrack();
        };

        _playerPanelWidget.PrevBtnClicked += () =>
        {
            _viewModel.PrevTrack();
        };

        string? sortCriteria = _viewModel.SettingsViewModel.GetSettingsPropertyByName<string>(
            "CurrentSortCriteria"
        );

        _trackListWidget = new TrackListWidget(sortCriteria ?? "name");

        _trackListWidget.Widget.SetVexpand(true);
        _trackListWidget.Widget.SetValign(Gtk.Align.Fill);

        _trackListWidget.TrackActivated += (track) =>
        {
            _viewModel.PlaybackViewModel.SelectTrackAndPlay(track);
        };

        _trackListWidget.UpdateTracks(_viewModel.PlaybackViewModel.GetCurrentPlaylist());

        _viewModel.OnMusicPathChanged += () =>
        {
            _trackListWidget.UpdateTracks(_viewModel.PlaybackViewModel.GetCurrentPlaylist(true));
        };

        _viewModel.OnPlaylistChanged += () =>
        {
            _trackListWidget.UpdateTracks(_viewModel.PlaybackViewModel.GetCurrentPlaylist());
        };

        // _viewModel.PlaybackViewModel.OnTrackSelected += (Track track, int trackId) =>
        // {
        //     _trackListWidget.SelectRowByIndex(trackId);
        // };

        // _viewModel.PlaybackViewModel.OnShuffleChangeRequested += () =>
        // {
        //     _trackListWidget.UpdateTracks(_viewModel.PlaybackViewModel.GetShufflePlaylist());
        // };

        // _trackListWidget.Widget.MarginBottom = 20;

        Widget.Append(_trackListWidget.Widget);

        Widget.Append(_playerPanelWidget.Widget);

        // btnClick.OnClicked += (s, e) => _viewModel.IncrementCounter();

        _viewModel.OnCurrentPlayListSorted += (criteria) =>
        {
            _trackListWidget.SortUIByCriteria(criteria);
        };

        _pageHeader.OnSearchChanged += (text) =>
        {
            _trackListWidget?.UpdateSearchQuery(text.Trim().ToLower());

            _trackListWidget?.InvalidateFilter();
        };

        // _pageHeader.ToggleSidebarRequested += () =>
        // {
        //     ToggleSidebarRequested?.Invoke();
        // };

        _viewModel.OnStateChanged += UpdateGui;

        this.Widget.OnRealize += HandleRealize;
    }

    public void HandleRealize(Widget sender, EventArgs args)
    {
        Root? root = this.Widget.GetRoot();

        if (root is Window mainWindow)
        {
            // _searchEntry.SetKeyCaptureWidget(mainWindow);

            _pageHeader.AddSearchShortcut(mainWindow);
            _playerPanelWidget.AddPlaybackShortcuts(mainWindow);
            _playerPanelWidget.AddSliderShortcuts(mainWindow);
        }
    }

    public void UpdateGui()
    {
        GLib.Functions.IdleAdd(
            0,
            () =>
            {
                _playerPanelWidget.UpdateGui(
                    _viewModel.PlaybackViewModel.GetIsPlaying(),
                    _viewModel.PlaybackViewModel.CurrentSeconds,
                    _viewModel.PlaybackViewModel.CurrentVolume
                );

                Track? currentTrack = _viewModel.PlaybackViewModel.GetCurrentTrack();

                if (currentTrack != null)
                {
                    _trackListWidget.SelectRowByIndex(
                        _trackListWidget.GetTrackIndexByTitleAndArtist(
                            currentTrack.Title,
                            currentTrack.Artist
                        )
                    );
                }

                return false;
            }
        );
    }
}
