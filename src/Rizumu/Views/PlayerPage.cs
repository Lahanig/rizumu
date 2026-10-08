using Gtk;
using Rizumu.Interfaces;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class PlayerPage : IUpdatablePage
{
    public Box Widget { get; }

    private readonly PlayerViewModel _viewModel;

    // private readonly Label _lblCurrentTrack;
    // private readonly Label _lblMusicPath;
    private readonly Label _lblText;
    private readonly TrackListWidget _trackListWidget;
    private readonly PlayerPanelWidget _playerPanelWidget;

    public PlayerPage(PlayerViewModel viewModel)
    {
        _viewModel = viewModel;

        Widget = Box.New(Orientation.Vertical, 0);
        Widget.MarginTop = 20;
        Widget.MarginBottom = 20;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;

        Widget.Hexpand = true;
        Widget.Halign = Align.Fill;

        var pageTitle = Label.New("Downloaded tracks");
        pageTitle.MarginBottom = 20;

        Widget.Append(pageTitle);

        _lblText = Label.New(_viewModel.LabelText);

        // var btnClick = Button.NewWithLabel("Increment");
        // btnClick.SetHalign(Align.Center);
        //
        // Widget.Append(_lblText);
        // Widget.Append(btnClick);
        //
        // Widget.Append(Label.New("This is player page"));
        //
        // _lblMusicPath = Label.New(_viewModel.MusicPathText);
        //
        // Widget.Append(_lblMusicPath);
        //
        // var currentTrackRenderer = new TrackRowRenderer();
        // var currentTrack = _viewModel.GetCurrentTrack();
        // if (currentTrack != null)
        //     currentTrackRenderer.Bind(currentTrack);
        //
        // // currentTrackRenderer.Root.SetVexpand(false);
        // Widget.Append(currentTrackRenderer.Root);
        //
        // _lblCurrentTrack = Label.New(_viewModel.CurrentTrackText);

        // Widget.Append(_lblCurrentTrack);

        var currentTrack = _viewModel.GetCurrentTrack();

        if (currentTrack == null)
            currentTrack = new Track();

        _playerPanelWidget = new PlayerPanelWidget(currentTrack);

        _trackListWidget = new TrackListWidget();

        _trackListWidget.Widget.SetVexpand(true);
        _trackListWidget.Widget.SetValign(Gtk.Align.Fill);

        _trackListWidget.TrackActivated += (track) =>
        {
            _viewModel.SelectTrack(track);
            _playerPanelWidget.UpdateSelectedTrack(track);
        };

        _trackListWidget.UpdateTracks(_viewModel.GetCurrentPlaylist());
        // _trackListWidget.Widget.MarginBottom = 20;

        Widget.Append(_trackListWidget.Widget);

        Widget.Append(_playerPanelWidget.Widget);

        // btnClick.OnClicked += (s, e) => _viewModel.IncrementCounter();

        _viewModel.OnStateChanged += UpdateGui;
    }

    public void UpdateGui()
    {
        _lblText.SetText(_viewModel.LabelText);
    }
}
