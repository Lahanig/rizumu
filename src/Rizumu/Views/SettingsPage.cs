using Gtk;
using Rizumu.Interfaces;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class SettingsPage : IUpdatablePage
{
    public Box Widget { get; }

    private readonly SettingsPageViewModel _viewModel;

    public event System.Action? ToggleSidebarRequested;

    public SettingsPage(SettingsPageViewModel viewModel)
    {
        _viewModel = viewModel;

        Widget = Box.New(Orientation.Vertical, 10);
        Widget.MarginTop = 20;
        Widget.MarginBottom = 20;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;

        PageHeader pageHeader = new("Settings", showSortButton: false, showSearch: false);
        Widget.Append(pageHeader.Widget);

        pageHeader.ToggleSidebarRequested += () =>
        {
            ToggleSidebarRequested?.Invoke();
        };

        SettingsListFieldRow SettingsListField3 = new(
            _viewModel.SettingsViewModel,
            SettingsListFieldType.FileDialog,
            "MusicPath",
            title: "Music path",
            isUpdateTracks: true
        );
        // SettingsListField2.Widget.AddCssClass("frame");
        Widget.Append(SettingsListField3.Widget);

        SettingsListFieldRow SettingsListField2 = new(
            _viewModel.SettingsViewModel,
            SettingsListFieldType.Switch,
            "ShowSidebarOnStartup",
            title: "Show sidebar on startup"
        );
        // SettingsListField.Widget.AddCssClass("frame");
        Widget.Append(SettingsListField2.Widget);

        SettingsListFieldRow SettingsListField = new(
            _viewModel.SettingsViewModel,
            SettingsListFieldType.Switch,
            "PlayNextTrackOnFinish",
            title: "Play next track on finish",
            description: "Play the next track after the current one ends"
        );
        // SettingsListField.Widget.AddCssClass("frame");
        Widget.Append(SettingsListField.Widget);

        SettingsListField3.OnPathChanged += () =>
        {
            _viewModel.UpdateTracks();
        };

        _viewModel.OnStateChanged += UpdateGui;
    }

    public void UpdateGui()
    {
        //some
    }
}
