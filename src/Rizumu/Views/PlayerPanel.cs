using System.Drawing;
using Gio;
using Gtk;
using Rizumu.Models;
using Rizumu.Utility;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class PlayerPanelWidget
{
    private readonly CenterBox _rootBox;

    private readonly PlaybackViewModel _viewModel;

    private readonly SelectedTrackWidget _selectedTrackWidget;
    private readonly VolumeSettingsWidget _volumeSettingsWidget;

    private readonly Track _currentTrack;

    private readonly Label _trackTimeTotalLabel;
    private readonly Label _trackCurrentTimelabel;

    private readonly Button _playBtn;

    private Scale _trackSlider;
    private Adjustment _sliderAdjustment;

    public Widget Widget => _rootBox;

    private bool _isUserDragging = false;

    private float _currentSeconds = 0.0f;

    private const float SeekStepSeconds = 5.0f;
    private const float SeekValumeStep = 1.0f;

    private uint _progressIntervalId = 0;

    private readonly Debouncer _seekDebouncer = new();
    private readonly Debouncer _volumeDebouncer = new();

    public event System.Action? PrevBtnClicked;
    public event System.Action? NextBtnClicked;

    public event System.Action<float>? OnSliderSeeked;

    public PlayerPanelWidget(Track track, PlaybackViewModel viewModel)
    {
        _viewModel = viewModel;
        _currentTrack = track;

        // _isPlaying = false;

        _rootBox = CenterBox.New();
        _rootBox.Hexpand = true;
        _rootBox.Valign = Align.Center;
        // Widget.HeightRequest = 150;
        // Widget.Halign = Gtk.Align.Fill;

        _rootBox.GetStyleContext().AddClass("player-panel");

        var hBoxLeft = Box.New(Orientation.Horizontal, 0);

        _selectedTrackWidget = new SelectedTrackWidget(_currentTrack);

        hBoxLeft.Append(_selectedTrackWidget.Widget);

        var separatorLeft = Box.New(Orientation.Horizontal, 0);
        separatorLeft.SetSizeRequest(28, 28);

        hBoxLeft.Append(separatorLeft);

        _rootBox.SetStartWidget(hBoxLeft);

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
        if (OperatingSystem.IsWindows())
            sizeLimiterLabel.Ellipsize = Pango.EllipsizeMode.None;
        sizeLimiterLabel.WidthChars = 30;
        sizeLimiterLabel.MaxWidthChars = 60;
        sizeLimiterLabel.Hexpand = true;
        sizeLimiterLabel.Halign = Gtk.Align.Fill;
        // sizeLimiterLabel.Visible = false;

        // sizeLimiterLabel.SetText();
        centerControlsBox.Append(sizeLimiterLabel);

        var controlsBoxTop = Box.New(Orientation.Horizontal, 6);
        controlsBoxTop.Halign = Align.Center;
        controlsBoxTop.Hexpand = true;
        // controlsBoxTop.Halign = Gtk.Align.Fill;

        // var prevButton = Button.NewWithLabel("⏮");
        var prevButton = Button.NewFromIconName("media-skip-backward-symbolic");
        prevButton.GetStyleContext().AddClass("rizumu-btn");
        _playBtn = Button.NewFromIconName("media-playback-start");
        // if (OperatingSystem.IsWindows())
        //     _playBtn = Button.NewWithLabel("▶");
        _playBtn.GetStyleContext().AddClass("rizumu-btn");
        _playBtn.GetStyleContext().AddClass("player-panel-play");
        _playBtn.Halign = Align.Center;
        _playBtn.Valign = Align.Center;
        var nextButton = Button.NewFromIconName("media-skip-forward-symbolic");
        // var nextButton = Button.NewWithLabel("⏭");
        nextButton.GetStyleContext().AddClass("rizumu-btn");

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
        // controlsBoxDown.MarginEnd = 36;
        // controlsBoxDown.MarginStart = Widget.MarginEnd = 12;
        // Widget.SetHalign(Align.Center);

        // Widget.Append(Label.New("WIP Player panel"));

        _trackCurrentTimelabel = Label.New("0:00");
        _trackCurrentTimelabel.AddCssClass("time-label");

        controlsBoxDown.Append(_trackCurrentTimelabel);
        _sliderAdjustment = Adjustment.New(0.0f, 0.0f, 180.0f, 1.0f, 1.0f, 0.0f);

        _trackSlider = Scale.New(Orientation.Horizontal, _sliderAdjustment);
        _trackSlider.DrawValue = false;

        _trackSlider.Hexpand = true;
        _trackSlider.Halign = Align.Fill;
        _trackSlider.WidthRequest = 150;
        _trackSlider.Valign = Align.Center;
        _trackSlider.MarginStart = 0;
        _trackSlider.MarginEnd = 0;

        _trackSlider.GetStyleContext().AddClass("player-slider");

        // _trackSlider.OnValueChanged += (s, args) =>
        // {
        //     if (_isUserDragging)
        //     {
        //         double targetSeconds = _trackSlider.GetValue();
        //
        //         Console.WriteLine($"INFO: Seek to: {targetSeconds} sec.");
        //     }
        // };

        controlsBoxDown.Append(_trackSlider);

        _trackTimeTotalLabel = Label.New("00:00");
        _trackTimeTotalLabel.AddCssClass("time-label");

        controlsBoxDown.Append(_trackTimeTotalLabel);

        centerControlsBox.Append(controlsBoxTop);
        centerControlsBox.Append(controlsBoxDown);

        _rootBox.SetCenterWidget(centerControlsBox);

        var hBox = Box.New(Orientation.Horizontal, 0);
        hBox.Valign = Align.Center;
        hBox.Halign = Align.End;
        hBox.Vexpand = false;
        // hBox.SetSizeRequest(100, -1);

        var separator = Box.New(Orientation.Horizontal, 0);
        separator.SetSizeRequest(36, 28);
        hBox.Append(separator);

        var shuffleBtnWrapper = Box.New(Orientation.Vertical, 0);
        shuffleBtnWrapper.Valign = Align.Center;
        shuffleBtnWrapper.Halign = Align.End;
        shuffleBtnWrapper.Hexpand = false;
        shuffleBtnWrapper.SetSizeRequest(30, 30);
        // shuffleBtnWrapper.MarginStart = 36;

        var shuffleBtn = Button.NewFromIconName("media-playlist-shuffle-symbolic");
        shuffleBtn.Vexpand = false;
        shuffleBtn.Valign = Align.Center;
        shuffleBtn.Hexpand = false;
        // shuffleBtn.MarginTop = 6;
        // shuffleBtn.Halign = Align.End;
        // shuffleBtn.MarginEnd = -60;
        // shuffleBtn.AddCssClass("rizumu-btn");
        // shuffleBtn.AddCssClass("volume-btn");
        shuffleBtn.AddCssClass("flat");

        shuffleBtnWrapper.Append(shuffleBtn);

        hBox.Append(shuffleBtnWrapper);

        _volumeSettingsWidget = new VolumeSettingsWidget();
        _volumeSettingsWidget.Widget.Halign = Align.End;
        _volumeSettingsWidget.Widget.Hexpand = false;

        hBox.Append(_volumeSettingsWidget.Widget);

        _rootBox.SetEndWidget(hBox);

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

        _viewModel.OnMuteVolumeToggled += () =>
        {
            _volumeSettingsWidget.UpdateSlider(_viewModel.CurrentVolume);
            _volumeSettingsWidget.UpdateGui(_viewModel.CurrentVolume);
        };

        _volumeSettingsWidget.OnVolumeBtnClicked += () =>
        {
            _viewModel.MuteVolumeToggle();
        };

        shuffleBtn.OnClicked += (s, args) =>
        {
            _viewModel.ShuffleCurrentPlaylist();
        };

        _volumeSettingsWidget.OnVolumeUpdated += (newVolume) =>
        {
            _volumeDebouncer.Run(
                200,
                () =>
                {
                    _viewModel.SetVolume(newVolume);

                    _volumeSettingsWidget.UpdateGui(newVolume);
                }
            );
        };

        _viewModel.OnVolumeChangeRequested += (newVolume) =>
        {
            _seekDebouncer.Run(
                200,
                () =>
                {
                    _volumeSettingsWidget.UpdateSlider(newVolume);
                    _volumeSettingsWidget.UpdateGui(newVolume);
                }
            );
        };

        var dragGesture = Gtk.GestureDrag.New();
        _trackSlider.AddController(dragGesture);

        _trackSlider.OnChangeValue += (s, e) =>
        {
            _seekDebouncer.Run(
                300,
                () =>
                {
                    float targetSeconds = (float)_trackSlider.GetValue();

                    _viewModel.Seek(targetSeconds);
                }
            );

            return false;
        };

        OnSliderSeeked += (value) =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    _viewModel.Seek(value);
                    return false;
                }
            );
        };

        _viewModel.OnTrackSelected += (track, trackId) =>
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
                    UpdateGui(
                        _viewModel.GetIsPlaying(),
                        _viewModel.CurrentSeconds,
                        _viewModel.CurrentVolume
                    );
                    StartPlaying();
                    return false;
                }
            );
        };

        _viewModel.OnTrackFinished += () =>
        {
            GLib.Functions.IdleAdd(
                0,
                () =>
                {
                    UpdateGui(
                        _viewModel.GetIsPlaying(),
                        _viewModel.CurrentSeconds,
                        _viewModel.CurrentVolume
                    );
                    _sliderAdjustment.Value = 0.0f;
                    return false;
                }
            );
        };

        GLib.Functions.TimeoutAdd(
            0,
            100,
            () =>
            {
                UpdateGui(
                    _viewModel.GetIsPlaying(),
                    _viewModel.CurrentSeconds,
                    _viewModel.CurrentVolume
                );
                return true;
            }
        );

        GLib.Functions.IdleAdd(
            0,
            () =>
            {
                _volumeSettingsWidget.UpdateGui(_viewModel.CurrentVolume);
                _volumeSettingsWidget.UpdateSlider(_viewModel.CurrentVolume);
                return false;
            }
        );
    }

    private void StartPlaying()
    {
        uint intervalMs = 1000;

        if (_progressIntervalId != 0)
        {
            GLib.Functions.SourceRemove(_progressIntervalId);

            _progressIntervalId = 0;
        }

        _progressIntervalId = GLib.Functions.TimeoutAdd(0, intervalMs, UpdatePlayerProgress);
    }

    private void StopPlaying()
    {
        if (_progressIntervalId == 0)
            return;

        GLib.Functions.SourceRemove(_progressIntervalId);

        _progressIntervalId = 0;
    }

    private bool UpdatePlayerProgress()
    {
        if (_isUserDragging == false)
        {
            _currentSeconds = (float)_sliderAdjustment.Value + 1;

            if (
                _viewModel.GetIsPlaying() == true
                && _currentSeconds <= _sliderAdjustment.GetUpper()
            )
            {
                _sliderAdjustment.SetValue(_currentSeconds);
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

        _trackCurrentTimelabel.SetText("00:00");
        _trackTimeTotalLabel.SetText($"{track.Duration:mm\\:ss}");
        _trackSlider.SetValue(0.0f);

        _sliderAdjustment.Upper = _viewModel.TotalSeconds;
        _sliderAdjustment.Value = 0.0f;

        StartPlaying();
    }

    public void UpdateGui(bool isPlaying, float CurrentSeconds, float CurrentVolume)
    {
        if (isPlaying == true)
        {
            // _playBtn.Label = "⏹";
            _playBtn.IconName = "media-playback-pause-symbolic";
            // _playBtn.GetStyleContext().RemoveClass("player-panel-play");
        }
        else
        {
            // _playBtn.Label = "▶";
            _playBtn.IconName = "media-playback-start-symbolic";
            // _playBtn.GetStyleContext().AddClass("player-panel-play");
        }

        _trackCurrentTimelabel.SetText(FormatTime(CurrentSeconds));

        // _volumeSettingsWidget.UpdateGui(CurrentVolume);
        // _volumeSettingsWidget.UpdateSlider(CurrentVolume);
    }

    public string FormatTime(float seconds)
    {
        if (float.IsNaN(seconds) || seconds < 0)
            return "00:00";

        TimeSpan time = TimeSpan.FromSeconds(seconds);

        return time.ToString(@"mm\:ss");
    }

    private void SeekSlider(float step, Scale slider, bool isSeekTrack = false)
    {
        Adjustment adjustment = slider.GetAdjustment();

        float currentValue = (float)adjustment.GetValue();
        float minValue = (float)adjustment.GetLower();
        float maxValue = (float)adjustment.GetUpper();

        float targetPosition = Math.Clamp(currentValue + step, minValue, maxValue - 1.0f);

        adjustment.SetValue(targetPosition);

        Console.WriteLine($"INFO: Seek slider to: {targetPosition}.");

        if (isSeekTrack)
            OnSliderSeeked?.Invoke(targetPosition);
    }

    public void AddSliderShortcuts(Window mainWindow)
    {
        var controller = ShortcutController.New();

        controller.SetPropagationPhase(PropagationPhase.Capture);

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Control>Up"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(SeekValumeStep, _volumeSettingsWidget.GetScale());
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Control>Down"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(-SeekValumeStep, _volumeSettingsWidget.GetScale());
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>Up"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(SeekValumeStep, _volumeSettingsWidget.GetScale());
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>Down"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(-SeekValumeStep, _volumeSettingsWidget.GetScale());
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("Right"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(SeekStepSeconds, _trackSlider, isSeekTrack: true);
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("Left"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        SeekSlider(-SeekStepSeconds, _trackSlider, isSeekTrack: true);
                        return true;
                    }
                )
            )
        );

        mainWindow.AddController(controller);
    }

    public void AddPlaybackShortcuts(Window mainWindow)
    {
        var controller = ShortcutController.New();

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>n"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        NextBtnClicked?.Invoke();
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("<Alt>b"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        PrevBtnClicked?.Invoke();
                        return true;
                    }
                )
            )
        );

        controller.AddShortcut(
            Shortcut.New(
                ShortcutTrigger.ParseString("space"),
                CallbackAction.New(
                    (windget, args) =>
                    {
                        _viewModel.TogglePlayCurrentTrack();
                        return true;
                    }
                )
            )
        );

        mainWindow.AddController(controller);
    }
}
