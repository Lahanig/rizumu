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

        PageHeaderWidget pageHeader = new("Settings", showSortButton: false, showSearch: false);
        pageHeader.Widget.MarginBottom = 0;
        Widget.Append(pageHeader.Widget);

        pageHeader.ToggleSidebarRequested += () =>
        {
            ToggleSidebarRequested?.Invoke();
        };

        List<SettingsListField> pathSectionSheme = new();
        pathSectionSheme.AddRange<SettingsListField>(
            new SettingsListField(
                SettingsListFieldType.FileDialog,
                "MusicPath",
                title: "Music path",
                isUpdateTracks: true
            )
        );

        SettingsListWidget pathSection = new(
            _viewModel,
            "Paths",
            "Specify paths for app directories",
            pathSectionSheme
        );

        // SettingsListField.Widget.AddCssClass("frame");
        Widget.Append(pathSection.Widget);

        List<SettingsListField> behaviorSectionSheme = new();
        behaviorSectionSheme.AddRange<SettingsListField>(
            new SettingsListField(
                SettingsListFieldType.Switch,
                "ShowSidebarOnStartup",
                title: "Show sidebar on startup"
            ),
            new SettingsListField(
                SettingsListFieldType.Switch,
                "LoopTrackOnFinish",
                title: "Loop track on finish",
                callBack: () =>
                {
                    _viewModel.SettingsViewModel.SetSettingsPropertyByName(
                        "PlayNextTrackOnFinish",
                        false
                    );
                }
            ),
            new SettingsListField(
                SettingsListFieldType.Switch,
                "PlayNextTrackOnFinish",
                title: "Play next track on finish",
                description: "Play the next track after the current one ends",
                callBack: () =>
                {
                    _viewModel.SettingsViewModel.SetSettingsPropertyByName(
                        "LoopTrackOnFinish",
                        false
                    );
                }
            )
        );

        SettingsListWidget behaviorSection = new(
            _viewModel,
            "Behavior",
            fieldList: behaviorSectionSheme
        );

        Widget.Append(behaviorSection.Widget);

        _viewModel.OnStateChanged += UpdateGui;
    }

    public void UpdateGui()
    {
        //some
    }
}
