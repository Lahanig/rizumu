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

        var pageTitleContainer = CenterBox.New();
        // pageTitleContainer.Halign = Align.Center;
        pageTitleContainer.MarginBottom = 20;
        pageTitleContainer.GetStyleContext().AddClass("player-page-title");

        // var toggleSidebarBtn = Button.NewWithLabel("☰");
        var toggleSidebarBtn = Button.NewFromIconName("open-menu-symbolic");
        toggleSidebarBtn.GetStyleContext().AddClass("rizumu-btn");
        pageTitleContainer.SetStartWidget(toggleSidebarBtn);

        toggleSidebarBtn.OnClicked += (s, e) =>
        {
            ToggleSidebarRequested?.Invoke();
        };

        var pageTitle = Label.New("Downloaded tracks");
        pageTitle.Halign = Align.End;
        // pageTitle.MarginStart = 15;
        pageTitleContainer.SetCenterWidget(pageTitle);

        // var searchTrack = Button.NewWithLabel("🔍");
        var searchTrackBtn = Button.NewFromIconName("edit-find-symbolic");
        searchTrackBtn.GetStyleContext().AddClass("rizumu-btn");
        pageTitleContainer.SetEndWidget(searchTrackBtn);

        var SearchPopover = Popover.New();
        SearchPopover.SetParent(searchTrackBtn);
        SearchPopover.SetPosition(PositionType.Top);
        SearchPopover.SetAutohide(true);
        SearchPopover.SetHasArrow(false);

        var searchEntry = SearchEntry.New();
        searchEntry.SetWidthChars(15);
        searchEntry.SetPlaceholderText("Search track...");

        SearchPopover.SetChild(searchEntry);

        // searchEntry.OnSearchChanged += HandleSearchChanged;

        searchTrackBtn.OnClicked += (s, e) =>
        {
            SearchPopover.Popup();
            searchEntry.GrabFocus();
        };

        searchEntry.OnActivate += (sender, args) =>
        {
            SearchPopover.Popdown();
        };

        Widget.Append(pageTitleContainer);

        var currentTrack = _viewModel.PlaybackViewModel.GetCurrentTrack();

        if (currentTrack == null)
            currentTrack = new Track();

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

        searchEntry.OnSearchChanged += (sender, args) =>
        {
            _trackListWidget?.UpdateSearchQuery(searchEntry.GetText().Trim().ToLower());

            _trackListWidget?.InvalidateFilter();

            //TODO: Make update current playlist
        };

        _viewModel.OnStateChanged += UpdateGui;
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
