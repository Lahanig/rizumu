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
    private readonly SearchEntry _searchEntry;
    private readonly Popover _searchPopover;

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

        _searchPopover = Popover.New();
        _searchPopover.SetParent(searchTrackBtn);
        _searchPopover.SetPosition(PositionType.Top);
        _searchPopover.SetAutohide(true);
        _searchPopover.SetHasArrow(false);

        _searchEntry = SearchEntry.New();
        _searchEntry.SetWidthChars(15);
        _searchEntry.SetPlaceholderText("Search track...");

        _searchPopover.SetChild(_searchEntry);

        // searchEntry.OnSearchChanged += HandleSearchChanged;

        searchTrackBtn.OnClicked += (s, e) =>
        {
            _searchPopover.Popup();
            _searchEntry.GrabFocus();
        };

        _searchEntry.OnActivate += (sender, args) =>
        {
            _searchPopover.Popdown();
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

        _searchEntry.OnSearchChanged += (sender, args) =>
        {
            _trackListWidget?.UpdateSearchQuery(_searchEntry.GetText().Trim().ToLower());

            _trackListWidget?.InvalidateFilter();

            //TODO: Make update current playlist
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
            AddSearchShortcut(mainWindow);
            _playerPanelWidget.AddPlaybackShortcuts(mainWindow);
            _playerPanelWidget.AddSliderShortcuts(mainWindow);
        }
    }

    public void AddSearchShortcut(Window mainWindow)
    {
        var controller = ShortcutController.New();

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Control>f"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _searchPopover.Popup();
                        _searchEntry.GrabFocus();
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>f"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _searchPopover.Popup();
                        _searchEntry.GrabFocus();
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("slash"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _searchPopover.Popup();
                        _searchEntry.GrabFocus();
                        return true;
                    }
                )
            )
        );

        mainWindow.AddController(controller);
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
