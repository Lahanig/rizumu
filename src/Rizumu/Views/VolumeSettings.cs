using Gtk;
using Rizumu.Utility;

namespace Rizumu.Views;

class VolumeSettingsWidget
{
    private readonly Box _rootBox;
    private readonly Scale _trackSlider;
    private readonly Adjustment _sliderAdjustment;

    // private bool _isUserDragging = false;
    private readonly Image? _volumeIcon;

    public Widget Widget => _rootBox;

    public event Action<float>? OnVolumeUpdated;
    public event Action? OnVolumeBtnClicked;

    public VolumeSettingsWidget()
    {
        _rootBox = Box.New(Orientation.Vertical, 0);

        _rootBox.Halign = Align.End;
        _rootBox.Valign = Align.Center;

        // Widget.SetSizeRequest(150, -1);

        var vertBox = Box.New(Orientation.Horizontal, 0);
        vertBox.Halign = Align.End;
        vertBox.Valign = Align.Center;
        vertBox.SetSizeRequest(130, -1);
        vertBox.MarginTop = 24;

        var imageWrapper = Box.New(Orientation.Horizontal, 0);
        imageWrapper.SetSizeRequest(30, 30);
        imageWrapper.GetStyleContext().AddClass("volume-icon-wrapper");

        var volumeBtn = Button.NewFromIconName("audio-volume-low-symbolic");
        volumeBtn.AddCssClass("flat");
        volumeBtn.AddCssClass("volume-btn");

        _volumeIcon = (Image?)volumeBtn?.Child;

        // var coverImage = Gtk.Picture.New();
        //
        // coverImage.GetStyleContext().AddClass("track-cover");
        //
        // coverImage.SetSizeRequest(17, 14);
        // coverImage.SetHexpand(false);
        // coverImage.SetVexpand(false);
        // coverImage.SetHalign(Align.End);
        // coverImage.SetValign(Align.Center);
        //
        // coverImage.SetKeepAspectRatio(true);

        // byte[] coverBytes = AssetLoader.GetResizedBytes("Assets.volume-icon.png", 17, 14);
        // if (coverBytes != null && coverBytes.Length > 0)
        // {
        //     var gBytes = GLib.Bytes.New(coverBytes);
        //     var texture = Gdk.Texture.NewFromBytes(gBytes);
        //
        //     coverImage.SetPaintable(texture);
        // }
        //
        if (volumeBtn != null)
        {
            imageWrapper.Append(volumeBtn);

            volumeBtn.OnClicked += (s, args) =>
            {
                OnVolumeBtnClicked?.Invoke();
            };
        }

        vertBox.Append(imageWrapper);

        _sliderAdjustment = Adjustment.New(0.0f, 0.0f, 100.0f, 1.0f, 1.0f, 0.0f);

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
            float volume = (float)_trackSlider.GetValue();

            OnVolumeUpdated?.Invoke(volume);

            UpdateGui(volume);

            Console.WriteLine($"INFO: Volume updated on {volume}");
        };

        vertBox.Append(_trackSlider);

        var sizeLimiterLabel = Label.New("                                        ");

        sizeLimiterLabel.GetStyleContext().AddClass("cl-background");
        sizeLimiterLabel.Ellipsize = Pango.EllipsizeMode.End;
        if (OperatingSystem.IsWindows())
            sizeLimiterLabel.Ellipsize = Pango.EllipsizeMode.None;
        sizeLimiterLabel.WidthChars = 5;
        sizeLimiterLabel.MaxWidthChars = 10;
        sizeLimiterLabel.Hexpand = true;
        sizeLimiterLabel.Halign = Gtk.Align.Fill;

        // sizeLimiterLabel.SetText();

        _rootBox.Append(vertBox);

        _rootBox.Append(sizeLimiterLabel);
    }

    public Scale GetScale()
    {
        return _trackSlider;
    }

    public void UpdateSlider(float currentVolume)
    {
        _trackSlider.SetValue(currentVolume);
    }

    public void UpdateGui(float currentVolume)
    {
        if (currentVolume <= 0f)
        {
            _volumeIcon?.IconName = "audio-volume-muted-symbolic";
        }
        else if (currentVolume < 33f)
        {
            _volumeIcon?.IconName = "audio-volume-low-symbolic";
        }
        else if (currentVolume < 66f)
        {
            _volumeIcon?.IconName = "audio-volume-medium-symbolic";
        }
        else
        {
            _volumeIcon?.IconName = "audio-volume-high-symbolic";
        }
    }
}
