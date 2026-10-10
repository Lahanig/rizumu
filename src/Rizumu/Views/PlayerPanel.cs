using Gio;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class PlayerPanelWidget
{
    private Scale _trackSlider;
    private Adjustment _sliderAdjustment;
    private bool _isUserDragging = false;

    private readonly PlaybackViewModel _viewModel;

    private readonly SelectedTrackWidget _selectedTrackWidget;

    private readonly Track _currentTrack;

    private readonly Label _trackTimeTotalLabel;
    private readonly Label _trackCurrentTimelabel;

    private readonly Button _playBtn;

    public CenterBox Widget { get; }

    public event System.Action? PrevBtnClicked;
    public event System.Action? NextBtnClicked;

    public PlayerPanelWidget(Track track, PlaybackViewModel viewModel)
    {
        _viewModel = viewModel;
        _currentTrack = track;

        Widget = CenterBox.New();
        Widget.Hexpand = true;
        Widget.Valign = Align.Center;
        // Widget.HeightRequest = 150;
        // Widget.Halign = Gtk.Align.Fill;

        Widget.GetStyleContext().AddClass("player-panel");

        _selectedTrackWidget = new SelectedTrackWidget(_currentTrack);

        Widget.SetStartWidget(_selectedTrackWidget.Widget);

        var centerControlsBox = Box.New(Orientation.Vertical, 0);
        centerControlsBox.Hexpand = true;
        centerControlsBox.Valign = Align.Center;
        centerControlsBox.Halign = Gtk.Align.Center;
        // centerControlsBox.MarginStart = 80;
        // centerControlsBox.MarginEnd = 80;

        var sizeLimiterLabel = Label.New(
            "                                                                                                                                                         "
        );

        sizeLimiterLabel.GetStyleContext().AddClass("cl-background");
        sizeLimiterLabel.Ellipsize = Pango.EllipsizeMode.End;
        sizeLimiterLabel.WidthChars = 30;
        sizeLimiterLabel.MaxWidthChars = 60;
        sizeLimiterLabel.Hexpand = true;
        sizeLimiterLabel.Halign = Gtk.Align.Fill;

        // sizeLimiterLabel.SetText();
        centerControlsBox.Append(sizeLimiterLabel);

        var controlsBoxTop = Box.New(Orientation.Horizontal, 6);
        controlsBoxTop.Halign = Align.Center;
        controlsBoxTop.Hexpand = true;
        // controlsBoxTop.Halign = Gtk.Align.Fill;

        var prevButton = Button.NewWithLabel("⏮");
        _playBtn = Button.NewWithLabel("▶");
        var nextButton = Button.NewWithLabel("⏭");

        prevButton.OnClicked += (s, e) =>
        {
            PrevBtnClicked?.Invoke();
        };

        _playBtn.OnClicked += (s, e) =>
        {
            _viewModel.TogglePlayCurrentTrack();
        };

        nextButton.OnClicked += (s, e) =>
        {
            NextBtnClicked?.Invoke();
        };

        controlsBoxTop.Append(prevButton);
        controlsBoxTop.Append(_playBtn);
        controlsBoxTop.Append(nextButton);

        var controlsBoxDown = Box.New(Orientation.Horizontal, 8);
        controlsBoxDown.Valign = Align.Center;
        controlsBoxDown.Halign = Align.Fill;
        // controlsBoxDown.MarginStart = Widget.MarginEnd = 12;
        // Widget.SetHalign(Align.Center);

        // Widget.Append(Label.New("WIP Player panel"));

        _trackCurrentTimelabel = Label.New("0:00");
        _trackCurrentTimelabel.AddCssClass("time-label");

        controlsBoxDown.Append(_trackCurrentTimelabel);
        _sliderAdjustment = Adjustment.New(0.0, 0.0, 180.0, 1.0, 1.0, 0.0);

        _trackSlider = Scale.New(Orientation.Horizontal, _sliderAdjustment);
        _trackSlider.DrawValue = false;

        _trackSlider.Hexpand = true;
        _trackSlider.Halign = Align.Fill;
        _trackSlider.WidthRequest = 150;
        _trackSlider.Valign = Align.Center;
        _trackSlider.MarginStart = 0;
        _trackSlider.MarginEnd = 0;

        _trackSlider.GetStyleContext().AddClass("player-slider");

        _trackSlider.OnValueChanged += (s, args) =>
        {
            if (_isUserDragging)
            {
                double targetSeconds = _trackSlider.GetValue();

                Console.WriteLine($"Перемотка на: {targetSeconds} сек.");
            }
        };

        controlsBoxDown.Append(_trackSlider);

        _trackTimeTotalLabel = Label.New("0:00");
        _trackTimeTotalLabel.AddCssClass("time-label");

        controlsBoxDown.Append(_trackTimeTotalLabel);

        centerControlsBox.Append(controlsBoxTop);
        centerControlsBox.Append(controlsBoxDown);

        Widget.SetCenterWidget(centerControlsBox);

        var VolumeSettings = new VolumeSettingsWidget().Widget;
        VolumeSettings.Halign = Align.End;

        Widget.SetEndWidget(VolumeSettings);

        // Widget.OnNotify += (sender, args) =>
        // {
        //     // Проверяем, что изменилось именно свойство ширины
        //     if (args.Pspec.GetName() == "allocated-width")
        //     {
        //         // Получаем актуальную ширину нашего контейнера
        //         int currentWidth = Widget.GetAllocatedWidth();
        //
        //         if (currentWidth < 550)
        //         {
        //             if (controlsBoxTop.Visible)
        //                 controlsBoxTop.Visible = false;
        //         }
        //         else
        //         {
        //             if (!controlsBoxTop.Visible)
        //                 controlsBoxTop.Visible = true;
        //         }
        //     }
        // };

        _viewModel.OnTrackSelected += (track) =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    UpdateSelectedTrack(track);
                    return false;
                }
            );
        };

        _viewModel.OnPlayToggled += () =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    UpdateGui(_viewModel.GetIsPlaying());
                    return false;
                }
            );
        };

        uint intervalMs = 1000;
        GLib.Functions.TimeoutAdd(0, intervalMs, UpdatePlayerProgress);
    }

    private bool UpdatePlayerProgress()
    {
        if (!_isUserDragging)
        {
            double currentSeconds = _sliderAdjustment.GetValue() + 1;

            if (currentSeconds <= _sliderAdjustment.GetUpper())
            {
                _sliderAdjustment.SetValue(currentSeconds);
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    public void UpdateSelectedTrack(Track track)
    {
        _selectedTrackWidget.UpdateSelectedTrack(track);

        _trackCurrentTimelabel.SetText("0:00");
        _trackTimeTotalLabel.SetText($"{track.Duration:mm\\:ss}");
        _trackSlider.SetValue(0.0);

        _sliderAdjustment.Upper = track.Duration.TotalSeconds;
        _sliderAdjustment.Value = 0;
    }

    public void UpdateGui(bool isPlaying)
    {
        if (isPlaying == true)
        {
            _playBtn.Label = "⏸";
        }
        else
        {
            _playBtn.Label = "▶";
        }
    }
}
