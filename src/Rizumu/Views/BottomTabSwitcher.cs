using Gtk;

namespace Rizumu.Views;

public class BottomTabSwitcher
{
    public Box Widget { get; }
    private readonly Stack _stack;
    private readonly Box _tabBar;
    private ToggleButton? _firstButton;

    public BottomTabSwitcher()
    {
        Widget = Box.New(Orientation.Vertical, 0);

        Widget.SetOrientation(Orientation.Vertical);
        Widget.SetSpacing(0);

        _stack = Stack.New();
        _stack.SetVexpand(true);
        _stack.SetTransitionType(StackTransitionType.SlideLeft);
        Widget.Append(_stack);

        _tabBar = Box.New(Orientation.Horizontal, 0);
        _tabBar.SetHalign(Align.Center);
        _tabBar.AddCssClass("bottom-tab-bar");

        var barWrapper = Box.New(Orientation.Horizontal, 0);
        barWrapper.SetHalign(Align.Fill);
        barWrapper.AddCssClass("bottom-bar-wrapper");
        _tabBar.SetHexpand(true);
        _tabBar.SetHalign(Align.Center);
        barWrapper.Append(_tabBar);

        Widget.Append(barWrapper);
    }

    public void AddTab(string id, string title, string iconName, Widget pageContent)
    {
        _stack.AddNamed(pageContent, id);

        var btnContent = Box.New(Orientation.Vertical, 4);
        btnContent.SetHalign(Align.Center);
        btnContent.SetValign(Align.Center);

        var icon = Image.NewFromIconName(iconName);
        icon.SetPixelSize(18);

        var label = Label.New(title);
        label.AddCssClass("tab-label");

        btnContent.Append(icon);
        btnContent.Append(label);

        var tabButton = ToggleButton.New();
        tabButton.SetChild(btnContent);
        tabButton.AddCssClass("bottom-tab-button");

        if (_firstButton == null)
        {
            _firstButton = tabButton;
            tabButton.SetActive(true);
        }
        else
        {
            tabButton.SetGroup(_firstButton);
        }

        tabButton.OnToggled += (sender, args) =>
        {
            if (tabButton.GetActive())
            {
                _stack.SetVisibleChildName(id);
            }
        };

        _tabBar.Append(tabButton);
    }
}
