using Gtk;
using Rizumu.Interfaces;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class SettingsPage : IUpdatablePage
{
    private readonly Box _backdrop;
    private readonly Revealer _revealer;
    public Box Widget { get; }

    private readonly SettingsPageViewModel _viewModel;

    public SettingsPage(SettingsPageViewModel viewModel, Overlay rootOverlay)
    {
        _viewModel = viewModel;

        _backdrop = Box.New(Orientation.Vertical, 0);
        _backdrop.AddCssClass("modal-backdrop");
        _backdrop.Visible = false;

        // An overlay child is allocated its natural size unless it expands,
        // so the backdrop used to be shorter than the window and the card
        // inherited that height - which is why the last row of the About
        // and Settings cards was cut off. Filling the overlay gives the
        // card the whole window to lay itself out in.
        _backdrop.Hexpand = true;
        _backdrop.Vexpand = true;

        Widget = Box.New(Orientation.Vertical, 0);
        Widget.MarginTop = 40;
        Widget.MarginBottom = 40;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;
        Widget.AddCssClass("modal-card-alt");

        Widget.SetHalign(Align.Center);
        Widget.SetValign(Align.Fill);

        // 356 px is the width the Settings card has on Linux. Fixing it here keeps
        // the card from growing with the platform font - it came out 410 px on
        // Windows when the width was left to the text of the limiter label.
        Widget.SetSizeRequest(356, -1);
        // Widget.Vexpand = true;

        // Widget.SetSizeRequest(100, 880);

        var sizeLimiterLabel = Label.New(
            "                                                                                                                                                                                             "
        );

        // sizeLimiterLabel.GetStyleContext().AddClass("cl-background");
        sizeLimiterLabel.AddCssClass("header-wrapper-background");
        // This label is only here to hold the card at a sensible width. With
        // ellipsizing switched off on Windows it reported the width of its whole
        // 70 character text, and the Settings card grew to 555 px wide instead of
        // the ~356 px it has on Linux.
        sizeLimiterLabel.Ellipsize = Pango.EllipsizeMode.End;
        sizeLimiterLabel.WidthChars = 30;
        sizeLimiterLabel.MaxWidthChars = 34;
        sizeLimiterLabel.Hexpand = true;
        sizeLimiterLabel.Halign = Gtk.Align.Fill;

        // sizeLimiterLabel.SetSizeRequest(-1, 0);
        // sizeLimiterLabel.Visible = false;

        // sizeLimiterLabel.SetText();

        var scrolledWindow = ScrolledWindow.New();
        scrolledWindow.SetPolicy(PolicyType.Never, PolicyType.Automatic);
        scrolledWindow.PropagateNaturalHeight = false;

        scrolledWindow.Hexpand = true;
        scrolledWindow.Vexpand = true;

        scrolledWindow.SetHalign(Align.Fill);
        scrolledWindow.SetValign(Align.Fill);

        // scrolledWindow.MarginTop = -30;

        var containerBox = Box.New(Orientation.Vertical, 0);
        // containerBox.MarginTop = 10;
        containerBox.MarginBottom = 20;
        containerBox.MarginStart = 20;
        containerBox.MarginEnd = 20;
        // containerBox.Hexpand = true;
        // containerBox.Halign = Align.Fill;

        scrolledWindow.SetChild(containerBox);

        PageHeaderWidget pageHeader = new(
            "Settings",
            showBurgerBtn: false,
            showSortButton: false,
            showSearch: false
        );
        // pageHeader.Widget.MarginBottom = 20;
        pageHeader.Widget.AddCssClass("header-wrapper");
        pageHeader.Widget.MarginBottom = 0;
        // pageHeader.Widget.MarginTop = -20;

        Widget.Append(pageHeader.Widget);
        Widget.Append(sizeLimiterLabel);
        // Widget.Append(scrolledWindow);

        pageHeader.OnCloseBtnToggled += () =>
        {
            Close();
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
        containerBox.Append(pathSection.Widget);

        List<SettingsListField> behaviorSectionSheme = new();
        behaviorSectionSheme.AddRange<SettingsListField>(
            // new SettingsListField(
            //     SettingsListFieldType.Switch,
            //     "ShowSidebarOnStartup",
            //     title: "Show sidebar on startup"
            // ),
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

        containerBox.Append(behaviorSection.Widget);

        var generalPage = Box.New(Orientation.Vertical, 0);

        var switcher = new BottomTabSwitcher();
        switcher.AddTab("general", "General", "emblem-system-symbolic", scrolledWindow);
        // switcher.AddTab("tools", "Инструменты", "applications-utilities-symbolic", generalPage);
        // switcher.AddTab("system", "Система", "computer-symbolic", systemPage);

        // Widget.Append(switcher.Widget);
        Widget.Append(switcher.Widget);

        _viewModel.OnStateChanged += UpdateGui;

        _revealer = Revealer.New();
        _revealer.SetTransitionType(RevealerTransitionType.Crossfade);
        _revealer.SetTransitionDuration(200);
        _revealer.SetHalign(Align.Center);
        _revealer.SetValign(Align.Fill);
        _revealer.SetChild(Widget);

        _revealer.OnNotify += (sender, args) =>
        {
            if (args.Pspec.GetName() == "child-revealed" && !_revealer.GetChildRevealed())
            {
                _backdrop.Visible = false;
            }
        };

        _backdrop.Append(_revealer);

        rootOverlay.AddOverlay(_backdrop);
    }

    public void UpdateGui()
    {
        //some
    }

    public void Popup()
    {
        _backdrop.Visible = true;
        _backdrop.SetCanTarget(true);
        _backdrop.AddCssClass("visible");
        _revealer.SetRevealChild(true);
    }

    public void Close()
    {
        _backdrop.SetCanTarget(false);
        _backdrop.RemoveCssClass("visible");
        _revealer.SetRevealChild(false);
    }
}
