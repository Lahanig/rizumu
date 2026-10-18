using Gtk;
using Rizumu.Interfaces;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class SettingsPage : IUpdatablePage
{
    public Box Widget { get; }

    private readonly SettingsPageViewModel _viewModel;
    private readonly Label _lblText;

    public SettingsPage(SettingsPageViewModel viewModel)
    {
        _viewModel = viewModel;

        Widget = Box.New(Orientation.Vertical, 10);
        Widget.MarginTop = 20;
        Widget.MarginBottom = 20;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;

        _lblText = Label.New(_viewModel.LabelText);

        Widget.Append(_lblText);

        var btnIncrement = Button.NewWithLabel("Increment");
        btnIncrement.SetHalign(Align.Center);

        Widget.Append(btnIncrement);

        Widget.Append(Label.New("This is settings page"));

        btnIncrement.OnClicked += (s, e) => _viewModel.IncrementCounter();

        _viewModel.OnStateChanged += UpdateGui;
    }

    public void UpdateGui()
    {
        _lblText.SetText(_viewModel.LabelText);
    }
}
