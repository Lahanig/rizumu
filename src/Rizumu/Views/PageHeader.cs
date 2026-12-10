using Gtk;

namespace Rizumu.Views;

public class PageHeaderWidget
{
    private readonly CenterBox _rootBox;
    private readonly SearchEntry _searchEntry;
    private readonly Popover _searchPopover;
    private readonly MenuButton _sortPlaylistBtn;

    // private readonly Popover _sortPopover;

    public Widget Widget => _rootBox;

    public event Action<string>? OnSearchChanged;
    public event Action? OnCloseBtnToggled;

    public PageHeaderWidget(
        string pageTitle,
        bool showBurgerBtn = true,
        bool showSortButton = true,
        bool showSearch = true,
        bool showCloseBtn = true
    )
    {
        _rootBox = CenterBox.New();
        // pageTitleContainer.Halign = Align.Center;
        _rootBox.MarginBottom = 20;
        _rootBox.GetStyleContext().AddClass("player-page-title");

        // var toggleSidebarBtn = Button.NewWithLabel("☰");
        var burgerMenuBtn = Gtk.MenuButton.New();
        burgerMenuBtn.SetIconName("open-menu-symbolic");
        burgerMenuBtn.GetStyleContext().AddClass("rizumu-btn");
        burgerMenuBtn.SetAlwaysShowArrow(false);

        if (showBurgerBtn)
            _rootBox.SetStartWidget(burgerMenuBtn);

        var burgerMenuModel = Gio.Menu.New();

        burgerMenuModel.Append("Settings", "app.burgermenu-settings");
        burgerMenuModel.Append("About", "app.burgermenu-about");

        burgerMenuBtn.SetMenuModel(burgerMenuModel);

        // burgerMenuBtn.OnClicked += (s, e) =>
        // {
        //     ToggleSidebarRequested?.Invoke();
        // };

        var pageTitleLabel = Label.New(pageTitle);
        pageTitleLabel.Halign = Align.End;
        // pageTitleLabel.MarginStart = 4;
        _rootBox.SetCenterWidget(pageTitleLabel);

        var horiznotalBox = Box.New(Orientation.Horizontal, 6);

        _rootBox.SetEndWidget(horiznotalBox);

        var menuModel = Gio.Menu.New();

        menuModel.Append("By name(A-Z)", "app.sort('name')");
        menuModel.Append("By name(Z-A)", "app.sort('name-reverse')");
        menuModel.Append("By artist", "app.sort('artist')");
        menuModel.Append("By artist(desc)", "app.sort('artist-reverse')");
        menuModel.Append("By duration", "app.sort('duration')");
        menuModel.Append("By duration(desc)", "app.sort('duration-reverse')");

        _sortPlaylistBtn = Gtk.MenuButton.New();

        // Button.NewFromIconName("view-list-ordered-symbolic");
        _sortPlaylistBtn.SetIconName("view-list-ordered-symbolic");
        _sortPlaylistBtn.AddCssClass("rizumu-btn");

        if (showSortButton)
            horiznotalBox.Append(_sortPlaylistBtn);

        _sortPlaylistBtn.SetMenuModel(menuModel);

        // _sortPopover = Popover.New();
        // _sortPopover.SetParent(sortPlaylistBtn);
        // _sortPopover.SetPosition(PositionType.Bottom);
        // _sortPopover.SetAutohide(true);
        // _sortPopover.SetHasArrow(false);

        // var searchTrack = Button.NewWithLabel("🔍");
        var searchTrackBtn = Button.NewFromIconName("edit-find-symbolic");
        searchTrackBtn.GetStyleContext().AddClass("rizumu-btn");

        if (showSearch)
            horiznotalBox.Append(searchTrackBtn);

        _searchPopover = Popover.New();
        _searchPopover.SetParent(searchTrackBtn);
        _searchPopover.SetPosition(PositionType.Bottom);
        _searchPopover.SetAutohide(true);
        _searchPopover.SetHasArrow(false);

        _searchEntry = SearchEntry.New();
        _searchEntry.SetWidthChars(15);
        _searchEntry.SetPlaceholderText("Search track...");

        _searchPopover.SetChild(_searchEntry);

        searchTrackBtn.OnClicked += (s, e) =>
        {
            _searchPopover.Popup();
            _searchEntry.GrabFocus();
        };

        _searchEntry.OnActivate += (sender, args) =>
        {
            _searchPopover.Popdown();
        };

        _searchEntry.OnSearchChanged += (sender, args) =>
        {
            OnSearchChanged?.Invoke(_searchEntry.GetText());
        };

        var closeButton = Button.NewFromIconName("window-close-symbolic");

        closeButton.AddCssClass("circular");
        closeButton.AddCssClass("flat");

        closeButton.SetValign(Align.Center);
        closeButton.SetHalign(Align.Center);

        closeButton.MarginEnd = 10;

        if (showCloseBtn)
            horiznotalBox.Append(closeButton);

        closeButton.OnClicked += (sender, args) =>
        {
            OnCloseBtnToggled?.Invoke();
        };
    }

    public void AddSearchShortcut(Window mainWindow)
    {
        var controller = ShortcutController.New();

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Control>s"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _sortPlaylistBtn.Activate();
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>s"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _sortPlaylistBtn.Activate();
                        return true;
                    }
                )
            )
        );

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
}
