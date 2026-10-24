using Gtk;

namespace Rizumu.Views;

public class PageHeader
{
    private readonly SearchEntry _searchEntry;
    private readonly Popover _searchPopover;

    public CenterBox Widget;

    public event Action? ToggleSidebarRequested;
    public event Action<string>? OnSearchChanged;

    public PageHeader(string pageTitle)
    {
        Widget = CenterBox.New();
        // pageTitleContainer.Halign = Align.Center;
        Widget.MarginBottom = 20;
        Widget.GetStyleContext().AddClass("player-page-title");

        // var toggleSidebarBtn = Button.NewWithLabel("☰");
        var toggleSidebarBtn = Button.NewFromIconName("open-menu-symbolic");
        toggleSidebarBtn.GetStyleContext().AddClass("rizumu-btn");
        Widget.SetStartWidget(toggleSidebarBtn);

        toggleSidebarBtn.OnClicked += (s, e) =>
        {
            ToggleSidebarRequested?.Invoke();
        };

        var pageTitleLabel = Label.New(pageTitle);
        pageTitleLabel.Halign = Align.End;
        // pageTitle.MarginStart = 15;
        Widget.SetCenterWidget(pageTitleLabel);

        // var searchTrack = Button.NewWithLabel("🔍");
        var searchTrackBtn = Button.NewFromIconName("edit-find-symbolic");
        searchTrackBtn.GetStyleContext().AddClass("rizumu-btn");
        Widget.SetEndWidget(searchTrackBtn);

        _searchPopover = Popover.New();
        _searchPopover.SetParent(searchTrackBtn);
        _searchPopover.SetPosition(PositionType.Bottom);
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

        _searchEntry.OnSearchChanged += (sender, args) =>
        {
            OnSearchChanged?.Invoke(_searchEntry.GetText());
        };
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
}
