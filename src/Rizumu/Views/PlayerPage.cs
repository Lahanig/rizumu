using Gtk;
using Rizumu.Interfaces;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class PlayerPage : IUpdatablePage
{
    public Box Widget { get; }

    private readonly PlayerViewModel _viewModel;

    private readonly Label _lblCurrentTrack;
    private readonly Label _lblMusicPath;
    private readonly Label _lblText;

    public PlayerPage(PlayerViewModel viewModel)
    {
        _viewModel = viewModel;

        Widget = Box.New(Orientation.Vertical, 15);
        Widget.MarginTop = 20;
        Widget.MarginBottom = 20;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;

        _lblText = Label.New(_viewModel.LabelText);

        var btnClick = Button.NewWithLabel("Increment");
        btnClick.SetHalign(Align.Center);

        Widget.Append(_lblText);
        Widget.Append(btnClick);

        Widget.Append(Label.New("This is player page"));

        _lblMusicPath = Label.New(_viewModel.MusicPathText);

        Widget.Append(_lblMusicPath);

        var currentTrackRenderer = new TrackRowRenderer();
        var currentTrack = _viewModel.GetCurrentTrack();
        if (currentTrack != null)
            currentTrackRenderer.Bind(currentTrack);

        // currentTrackRenderer.Root.SetVexpand(false);
        Widget.Append(currentTrackRenderer.Root);

        _lblCurrentTrack = Label.New(_viewModel.CurrentTrackText);

        Widget.Append(_lblCurrentTrack);

        btnClick.OnClicked += (s, e) => _viewModel.IncrementCounter();

        _viewModel.OnStateChanged += UpdateGui;
    }

    public void UpdateGui()
    {
        _lblText.SetText(_viewModel.LabelText);
    }
}
