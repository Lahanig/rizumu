using Gtk;
using Rizumu.Utility;

namespace Rizumu.Views;

class VolumeSettingsWidget
{
    private Scale _trackSlider;
    private Adjustment _sliderAdjustment;
    private bool _isUserDragging = false;

    public Box Widget { get; }

    public VolumeSettingsWidget()
    {
        Widget = Box.New(Orientation.Horizontal, 0);

        Widget.Halign = Align.End;
        Widget.Valign = Align.Center;

        Widget.SetSizeRequest(200, -1);

        var imageWrapper = Box.New(Orientation.Horizontal, 0);
        imageWrapper.SetSizeRequest(30, 30);
        imageWrapper.GetStyleContext().AddClass("volume-icon-wrapper");

        var coverImage = Gtk.Picture.New();

        coverImage.GetStyleContext().AddClass("track-cover");

        coverImage.SetSizeRequest(17, 14);
        coverImage.SetHexpand(false);
        coverImage.SetVexpand(false);
        coverImage.SetHalign(Align.Center);
        coverImage.SetValign(Align.Center);

        coverImage.SetKeepAspectRatio(true);

        byte[] coverBytes = AssetLoader.GetResizedBytes("Assets.volume-icon.png", 17, 14);
        if (coverBytes != null && coverBytes.Length > 0)
        {
            var gBytes = GLib.Bytes.New(coverBytes);
            var texture = Gdk.Texture.NewFromBytes(gBytes);

            coverImage.SetPaintable(texture);
        }

        imageWrapper.Append(coverImage);
        Widget.Append(imageWrapper);

        _sliderAdjustment = Adjustment.New(0.0, 0.0, 100.0, 1.0, 1.0, 0.0);

        _trackSlider = Scale.New(Orientation.Horizontal, _sliderAdjustment);
        _trackSlider.DrawValue = false;

        _trackSlider.Hexpand = true;
        _trackSlider.Valign = Align.Center;
        _trackSlider.MarginStart = 0;
        _trackSlider.MarginEnd = 0;
        _trackSlider.SetValue(30);

        _trackSlider.GetStyleContext().AddClass("player-slider");

        _trackSlider.OnValueChanged += (s, args) =>
        {
            if (_isUserDragging)
            {
                double targetSeconds = _trackSlider.GetValue();

                Console.WriteLine($"Перемотка на: {targetSeconds} сек.");
            }
        };

        Widget.Append(_trackSlider);
    }
}
