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
    private readonly PageHeader _pageHeader;

    public event Action? ToggleSidebarRequested;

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

        _pageHeader = new PageHeader("Downloaded tracks");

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

        _trackListWidget = new TrackListWidget();

        _trackListWidget.Widget.SetVexpand(true);
        _trackListWidget.Widget.SetValign(Gtk.Align.Fill);

        _trackListWidget.TrackActivated += (track) =>
        {
            _viewModel.PlaybackViewModel.SelectTrackAndPlay(track);
        };

        _trackListWidget.UpdateTracks(_viewModel.PlaybackViewModel.GetCurrentPlaylist());
        // _trackListWidget.Widget.MarginBottom = 20;

        Widget.Append(_trackListWidget.Widget);

        Widget.Append(_playerPanelWidget.Widget);

        // btnClick.OnClicked += (s, e) => _viewModel.IncrementCounter();

        _viewModel.OnCurrentPlayListSorted += (criteria) =>
        {
            switch (criteria)
            {
                case "name":
                    _trackListWidget.SortUIByName();
                    break;
                case "name-reverse":
                    _trackListWidget.SortUIByNameReverse();
                    break;
                case "artist":
                    _trackListWidget.SortUIByArtist();
                    break;
                case "duration":
                    _trackListWidget.SortUIByDuration();
                    break;
            }
        };

        _pageHeader.OnSearchChanged += (text) =>
        {
            _trackListWidget?.UpdateSearchQuery(text.Trim().ToLower());

            _trackListWidget?.InvalidateFilter();

            //TODO: Make update current playlist
        };

        _pageHeader.ToggleSidebarRequested += () =>
        {
            ToggleSidebarRequested?.Invoke();
        };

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

                _trackListWidget.SelectRowByIndex(_viewModel.GetCurrentTrackIndex());

                return false;
            }
        );
    }
}
