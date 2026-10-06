using Gtk;

namespace Rizumu.Views;

class PlayerPanelWidget
{
    public Box Widget { get; }

    public PlayerPanelWidget()
    {
        Widget = Box.New(Orientation.Horizontal, 10);
        Widget.SetHalign(Align.Center);

        Widget.Append(Label.New("WIP Player panel"));
    }
}
