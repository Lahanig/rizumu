using Gio;
using Gtk;

namespace Rizumu.Views;

class PlayerPanelWidget
{
    private Scale _trackSlider;
    private Adjustment _sliderAdjustment;
    private bool _isUserDragging = false;

    public Box Widget { get; }

    public PlayerPanelWidget()
    {
        Widget = Box.New(Orientation.Vertical, 0);
        Widget.Hexpand = true;
        Widget.Valign = Align.Center;

        Widget.GetStyleContext().AddClass("player-panel");

        var controlsBoxTop = Box.New(Orientation.Horizontal, 6);
        controlsBoxTop.Halign = Align.Center;

        var prevButton = Button.NewWithLabel("⏮");
        var playButton = Button.NewWithLabel("▶");
        var nextButton = Button.NewWithLabel("⏭");

        controlsBoxTop.Append(prevButton);
        controlsBoxTop.Append(playButton);
        controlsBoxTop.Append(nextButton);

        var controlsBoxDown = Box.New(Orientation.Horizontal, 8);
        controlsBoxDown.Valign = Align.Center;
        controlsBoxDown.MarginStart = Widget.MarginEnd = 12;
        // Widget.SetHalign(Align.Center);

        // Widget.Append(Label.New("WIP Player panel"));

        var timeCurrentLabel = Label.New("0:11");
        timeCurrentLabel.AddCssClass("time-label");

        controlsBoxDown.Append(timeCurrentLabel);
        _sliderAdjustment = Adjustment.New(0.0, 0.0, 180.0, 1.0, 10.0, 0.0);

        _trackSlider = Scale.New(Orientation.Horizontal, _sliderAdjustment);
        _trackSlider.DrawValue = false;

        _trackSlider.Hexpand = true;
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

        var timeTotalLabel = Label.New("3:21");
        timeTotalLabel.AddCssClass("time-label");

        controlsBoxDown.Append(timeTotalLabel);

        Widget.Append(controlsBoxTop);
        Widget.Append(controlsBoxDown);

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
}
