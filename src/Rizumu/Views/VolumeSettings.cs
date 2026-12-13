using Gtk;

namespace Rizumu.Views;

class VolumeSettingsWidget
{
    private readonly Box _rootBox;
    private readonly Scale _trackSlider;
    private readonly Adjustment _sliderAdjustment;
    private readonly Image? _volumeIcon;

    public Widget Widget => _rootBox;

    public event Action<float>? OnVolumeUpdated;
    public event Action? OnVolumeBtnClicked;

    public VolumeSettingsWidget()
    {
        _rootBox = Box.New(Orientation.Horizontal, 2);
        _rootBox.Valign = Align.Center;
        _rootBox.Halign = Align.End;

        var volumeBtn = Button.NewFromIconName("audio-volume-low-symbolic");
        volumeBtn.Valign = Align.Center;
        volumeBtn.AddCssClass("flat");
        volumeBtn.AddCssClass("volume-btn");

        _volumeIcon = (Image?)volumeBtn.Child;

        volumeBtn.OnClicked += (s, args) =>
        {
            OnVolumeBtnClicked?.Invoke();
        };

        _rootBox.Append(volumeBtn);

        _sliderAdjustment = Adjustment.New(0.0f, 0.0f, 100.0f, 1.0f, 1.0f, 0.0f);

        _trackSlider = Scale.New(Orientation.Horizontal, _sliderAdjustment);
        _trackSlider.DrawValue = false;
        _trackSlider.Valign = Align.Center;
        _trackSlider.Hexpand = false;
        _trackSlider.SetSizeRequest(95, -1); // Задаем ширину напрямую ползунку вместо костыля с Label
        _trackSlider.MarginStart = 0;
        _trackSlider.MarginEnd = 0;
        _trackSlider.SetValue(30);
        _trackSlider.AddCssClass("player-slider");

        _trackSlider.OnValueChanged += (s, args) =>
        {
            float volume = (float)_trackSlider.GetValue();
            OnVolumeUpdated?.Invoke(volume);
            UpdateGui(volume);
        };

        _rootBox.Append(_trackSlider);
    }

    public Scale GetScale() => _trackSlider;

    public void UpdateSlider(float currentVolume) => _trackSlider.SetValue(currentVolume);

    public void UpdateGui(float currentVolume)
    {
        if (currentVolume <= 0f)
            _volumeIcon?.IconName = "audio-volume-muted-symbolic";
        else if (currentVolume < 33f)
            _volumeIcon?.IconName = "audio-volume-low-symbolic";
        else if (currentVolume < 66f)
            _volumeIcon?.IconName = "audio-volume-medium-symbolic";
        else
            _volumeIcon?.IconName = "audio-volume-high-symbolic";
    }
}
