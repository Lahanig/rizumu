using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

public class SettingsListFieldRow
{
    private readonly Box _rootBox;

    private readonly SettingsViewModel _settingsViewModel;

    private readonly Label _settingsFieldTitle;
    private readonly Label _settingsFieldDescription;

    private readonly Widget _settingsTypeWidget;
    private readonly Switch _settingsFieldSwitch;

    public Widget Widget => _rootBox;

    public string? AppSettingsFieldName;
    public event System.Action? OnClicked;

    public SettingsListFieldRow(
        SettingsViewModel settingsViewModel,
        SettingsListType widgetType = SettingsListType.Undefined,
        string? appSettingsFieldName = null,
        string title = "Text",
        string? description = null
    )
    {
        _settingsViewModel = settingsViewModel;
        AppSettingsFieldName = appSettingsFieldName;
        _rootBox = Box.New(Orientation.Horizontal, 0);
        _rootBox.Halign = Align.Fill;

        var vBox = Box.New(Orientation.Vertical, 0);
        vBox.Halign = Align.Start;
        vBox.Valign = Align.Center;

        _settingsFieldTitle = Label.New(title);
        _settingsFieldTitle.Halign = Align.Start;
        _settingsFieldTitle.Valign = Align.Center;

        _settingsFieldDescription = Label.New(description ?? "Description");
        _settingsFieldDescription.AddCssClass("dim-label");
        _settingsFieldDescription.Halign = Align.Start;
        _settingsFieldDescription.Valign = Align.Center;

        vBox.Append(_settingsFieldTitle);
        if (description != null)
        {
            vBox.Append(_settingsFieldDescription);
        }

        _rootBox.Append(vBox);

        _settingsFieldSwitch = Switch.New();

        if (AppSettingsFieldName != null && widgetType == SettingsListType.Switch)
            _settingsFieldSwitch.Active = _settingsViewModel.GetSettingsPropertyByName<bool>(
                AppSettingsFieldName
            );

        _settingsFieldSwitch.OnNotify += (sender, args) =>
        {
            if (AppSettingsFieldName != null)
            {
                _settingsViewModel.SetSettingsPropertyByName(
                    AppSettingsFieldName,
                    _settingsFieldSwitch.Active
                );
            }
        };

        _settingsTypeWidget = SetSettingsTypeWidget(widgetType);
        _settingsTypeWidget.Halign = Align.End;
        _settingsTypeWidget.Hexpand = true;

        _rootBox.Append(_settingsTypeWidget);

        var clickController = GestureClick.New();
        clickController.PropagationPhase = PropagationPhase.Capture;

        _rootBox.AddController(clickController);

        clickController.OnReleased += (s, args) =>
        {
            Activate();
            OnClicked?.Invoke();
        };
    }

    public void Activate()
    {
        _settingsTypeWidget.Activate();
    }

    private Widget SetSettingsTypeWidget(SettingsListType windgetType) =>
        windgetType switch
        {
            SettingsListType.Switch => _settingsFieldSwitch,
            //SettingsListType.Order => _settingsFieldSwitch,
            _ => Label.New("type not set"),
        };
}
