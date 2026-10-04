using Gtk;
using Rizumu.Interfaces;
using Rizumu.ViewModels;

namespace Rizumu.Views;

public class MainWindow
{
    private readonly Window _window;
    private readonly Stack _appPages;
    private readonly MainViewModel _viewModel;

    // private readonly Label _lblText;

    public MainWindow(Application app, MainViewModel viewModel)
    {
        _viewModel = viewModel;

        _window = ApplicationWindow.New();
        _window.SetApplication(app);
        _window.SetTitle("Rizumu");
        _window.SetDefaultSize(400, 250);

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

        var playerPage = new PlayerPage(_viewModel.Player);
        var settingsPage = new SettingsPage(_viewModel.Settings);

        _appPages.AddTitled(playerPage.Widget, "player_screen", "Player");
        _appPages.AddTitled(settingsPage.Widget, "settins_page", "Settings");

        var sideBarTitle = Label.New("Rizumu");
        sideBarTitle.AddCssClass("title-4");
        sideBarTitle.AddCssClass("sidebar");
        sideBarTitle.AddCssClass("unified-sidebar-title");

        var sideBar = StackSidebar.New();
        sideBar.SetStack(_appPages);
        sideBar.SetVexpand(true);
        // sideBar.AddCssClass("unified-sidebar");
        // sideBar.SetHexpand(true);

        sideBar.SetSizeRequest(225, -1);

        var sideBarContainer = Box.New(Orientation.Vertical, 0);
        // sideBarContainer.AddCssClass("unified-sidebar");
        sideBarContainer.Append(sideBarTitle);
        sideBarContainer.Append(sideBar);

        mainLayout.Append(sideBarContainer);
        mainLayout.Append(_appPages);

        _window.SetChild(mainLayout);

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
    }

    public void Present() => _window.Present();
}
