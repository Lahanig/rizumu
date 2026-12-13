using Gtk;
using Rizumu.Interfaces;
using Rizumu.Utility;
using Rizumu.ViewModels;

namespace Rizumu.Views;

public class MainWindow
{
    private readonly Window _window;
    private readonly Stack _appPages;
    private readonly MainViewModel _viewModel;

    private readonly StackSidebar _sideBar;

    // private readonly Label _lblText;

    public Window GetWindow() => _window;

    public MainWindow(Application app, MainViewModel viewModel)
    {
        _viewModel = viewModel;

        _window = ApplicationWindow.New();
        _window.SetApplication(app);
        _window.SetTitle("Rizumu");
        // The window used to open at 400x400 and let GTK grow it to whatever the
        // content wanted, which on an empty playlist came out 927x429 - short
        // enough that the About and Settings cards were cut off at the bottom.
        // This is the size the player has on Linux.
        _window.SetDefaultSize(680, 613);

        var mainLayout = Box.New(Orientation.Horizontal, 0);
        // rootBox.SetMarginTop(30);
        // rootBox.SetMarginBottom(30);
        // rootBox.SetMarginStart(30);
        // rootBox.SetMarginEnd(30);

        _appPages = Stack.New();
        _appPages.SetTransitionType(StackTransitionType.SlideLeft);
        _appPages.SetTransitionDuration(500);

        _appPages.SetHexpand(true);
        _appPages.SetVexpand(true);

        var playerPage = new PlayerPage(_viewModel.PlayerPage);

        _appPages.AddTitled(playerPage.Widget, "player_screen", "Media library");

        var sideBarTitle = Label.New("Rizumu");
        sideBarTitle.AddCssClass("title-4");
        sideBarTitle.AddCssClass("sidebar");
        sideBarTitle.AddCssClass("unified-sidebar-title");
        sideBarTitle.AddCssClass("navigation-sidebar");

        _sideBar = StackSidebar.New();
        _sideBar.AddCssClass("navigation-sidebar");
        // _sideBar.AddCssClass("unified-sidebar-list");
        _sideBar.SetStack(_appPages);
        _sideBar.SetVexpand(true);
        // sideBar.AddCssClass("unified-sidebar");
        // sideBar.SetHexpand(true);

        _sideBar.SetSizeRequest(225, -1);

        var sideBarContainer = Box.New(Orientation.Vertical, 0);
        sideBarContainer.AddCssClass("unified-sidebar-container");

        // sideBarContainer.AddCssClass("unified-sidebar");
        sideBarContainer.Append(sideBarTitle);
        sideBarContainer.Append(_sideBar);

        // var sidebarRevealer = Revealer.New();
        // sidebarRevealer.TransitionType = RevealerTransitionType.SlideLeft;
        // sidebarRevealer.TransitionDuration = 250;

        // sidebarRevealer.RevealChild = _viewModel.SettingsViewModel.GetSettingsPropertyByName<bool>(
        //     "ShowSidebarOnStartup"
        // );

        // sidebarRevealer.SetChild(sideBarContainer);

        // mainLayout.Append(sidebarRevealer);
        mainLayout.Append(_appPages);

        // _window.SetChild(mainLayout);

        // playerPage.ToggleSidebarRequested += () =>
        // {
        //     sidebarRevealer.RevealChild = !sidebarRevealer.RevealChild;
        // };

        var overlay = Overlay.New();

        overlay.SetChild(mainLayout);
        // overlay.Visible = false;
        overlay.Hexpand = true;
        overlay.Vexpand = true;

        // mainLayout.Hexpand = true;
        // mainLayout.Vexpand = true;

        TracksLoadingPlaceholderWindow tracksLoadingPlaceholderWindow = new(overlay);

        var settingsPage = new SettingsPage(_viewModel.SettingsPage, overlay);

        _window.SetChild(overlay);

        // Dropping files from Explorer adds them to the playlist. That is the
        // gesture that means "keep this", which is why it is the only path into
        // the library - double clicking a file in Explorer just plays it.
        var fileDropTarget = Gtk.DropTarget.New(Gdk.FileList.GetGType(), Gdk.DragAction.Copy);

        fileDropTarget.OnEnter += (sender, args) =>
        {
            overlay.AddCssClass("file-drop-active");
            return Gdk.DragAction.Copy;
        };

        fileDropTarget.OnLeave += (sender, args) =>
            overlay.RemoveCssClass("file-drop-active");

        fileDropTarget.OnDrop += (sender, args) =>
        {
            overlay.RemoveCssClass("file-drop-active");

            List<string> paths = GdkFileDrop.ReadPaths(args.Value.GetBoxed());

            if (paths.Count == 0)
                return false;

            _viewModel.AddFilesToPlaylist(paths);

            return true;
        };

        _window.AddController(fileDropTarget);

        _viewModel.PlayerPage.OnMusicPathChanged += () =>
        {
            tracksLoadingPlaceholderWindow.Popup();

            GLib.Functions.TimeoutAdd(
                0,
                300,
                () =>
                {
                    tracksLoadingPlaceholderWindow.Close();
                    return false;
                }
            );
        };

        var aboutOverlay = new AboutOverlay(overlay);

        _viewModel.OnAboutOverlayToggled += () =>
        {
            aboutOverlay.Popup();
        };

        _viewModel.OnSettingsOverlayToggled += () =>
        {
            settingsPage.Popup();
        };

        var sortAction = Gio.SimpleAction.NewStateful(
            name: "sort",
            parameterType: GLib.VariantType.New("s"),
            state: GLib.Variant.NewString(
                _viewModel.SettingsViewModel.GetSettingsPropertyByName<string>(
                    "CurrentSortCriteria"
                ) ?? "name"
            ) //default variant
        );

        sortAction.OnActivate += (sender, e) =>
        {
            if (e.Parameter is not null)
            {
                string selectedTarget = e.Parameter.GetString(out nuint length);
                sortAction.SetState(e.Parameter);

                GLib.Functions.IdleAdd(
                    0,
                    () =>
                    {
                        _viewModel.PlayerPage.ExecutePlaylistSort(
                            selectedTarget,
                            _viewModel.PlaybackViewModel.GetCurrentTrack()
                        );
                        return false;
                    }
                );
            }
        };

        var burgermenuActionSettings = Gio.SimpleAction.New("burgermenu-settings", null);

        burgermenuActionSettings.OnActivate += (sender, e) =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    _viewModel.ExecuteBurgerMenu("settings");
                    return false;
                }
            );
        };

        var burgermenuActionAbout = Gio.SimpleAction.New("burgermenu-about", null);

        burgermenuActionAbout.OnActivate += (sender, e) =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    _viewModel.ExecuteBurgerMenu("about");
                    return false;
                }
            );
        };

        app.AddAction(sortAction);
        app.AddAction(burgermenuActionSettings);
        app.AddAction(burgermenuActionAbout);

        //OnLoadPage
        _appPages.OnNotify += (sender, e) =>
        {
            if (e.Pspec.GetName() == "visible-child")
            {
                Widget? currentWidget = _appPages.GetVisibleChild();
                if (currentWidget == playerPage.Widget)
                {
                    playerPage.UpdateGui();
                }

                if (currentWidget == settingsPage.Widget)
                {
                    settingsPage.UpdateGui();
                }
            }
        };

        mainLayout.OnNotify += (sender, args) =>
        {
            if (args.Pspec.GetName() == "allocated-width")
            {
                int currentWidth = _window.GetAllocatedWidth();

                // Если окно меньше 700px — прячем сайдбар, освобождая место для списка треков
                if (currentWidth < 700)
                {
                    if (sideBarContainer.Visible)
                        sideBarContainer.Visible = false;
                }
                else
                {
                    if (!sideBarContainer.Visible)
                        sideBarContainer.Visible = true;
                }
            }
        };

        _window.OnCloseRequest += (s, e) =>
        {
            _viewModel.DisposeAudioService();
            return false;
        };
    }

    public void Present() => _window.Present();
}
