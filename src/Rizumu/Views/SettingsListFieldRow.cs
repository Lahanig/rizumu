using Gio;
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
    private readonly Button _settingsFieldFileDialogBtn;

    public Widget Widget => _rootBox;

    public System.Action? CallBack { get; }

    public string? AppSettingsFieldName;
    public SettingsListFieldType Type;

    public event System.Action? OnClicked;
    public event System.Action? OnPathChanged;

    public SettingsListFieldRow(
        SettingsViewModel settingsViewModel,
        SettingsListFieldType widgetType = SettingsListFieldType.Undefined,
        string? appSettingsFieldName = null,
        string title = "Text",
        string? description = null,
        bool isUpdateTracks = false,
        System.Action? callBack = null
    )
    {
        _settingsViewModel = settingsViewModel;
        AppSettingsFieldName = appSettingsFieldName;
        Type = widgetType;
        CallBack = callBack;
        _rootBox = Box.New(Orientation.Horizontal, 0);
        _rootBox.Halign = Align.Fill;
        _rootBox.MarginTop = 2;
        _rootBox.MarginBottom = 2;
        _rootBox.MarginStart = 8;
        _rootBox.MarginEnd = 8;

        var vBox = Box.New(Orientation.Vertical, 2);
        vBox.Halign = Align.Start;
        vBox.Valign = Align.Center;

        _settingsFieldTitle = Label.New(title);
        _settingsFieldTitle.Halign = Align.Start;
        _settingsFieldTitle.Valign = Align.Center;

        _settingsFieldDescription = Label.New(description ?? "Description");
        _settingsFieldDescription.AddCssClass("dim-label");
        _settingsFieldDescription.AddCssClass("caption");
        _settingsFieldDescription.Halign = Align.Start;
        _settingsFieldDescription.Valign = Align.Center;

        vBox.Append(_settingsFieldTitle);
        if (description != null || widgetType == SettingsListFieldType.FileDialog)
        {
            vBox.Append(_settingsFieldDescription);
        }

        _rootBox.Append(vBox);

        _settingsFieldSwitch = Switch.New();
        _settingsFieldSwitch.Valign = Align.Center;
        _settingsFieldSwitch.Vexpand = false;

        // if (AppSettingsFieldName != null && widgetType == SettingsListFieldType.Switch)
        //     _settingsFieldSwitch.Active = _settingsViewModel.GetSettingsPropertyByName<bool>(
        //         AppSettingsFieldName
        //     );

        _settingsFieldSwitch.OnNotify += (sender, args) =>
        {
            if (AppSettingsFieldName != null && Type == SettingsListFieldType.Switch)
            {
                _settingsViewModel.SetSettingsPropertyByName(
                    AppSettingsFieldName,
                    _settingsFieldSwitch.Active
                );
            }
        };

        _settingsFieldFileDialogBtn = Button.NewFromIconName("document-edit-symbolic");
        _settingsFieldFileDialogBtn.AddCssClass("flat");

        // TracksLoadingPlaceholderWindow tracksLoadingPlaceholderWindow = new(
        //     _settingsFieldFileDialogBtn
        // );

        _settingsFieldFileDialogBtn.OnClicked += async (sender, args) =>
        {
            var parentWindow = _settingsFieldFileDialogBtn.GetRoot() as Gtk.Window;

            var dialog = FileDialog.New();
            dialog.Title = "Select music directory";
            dialog.Modal = true;

            var initialFolder = FileHelper.NewForPath(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            );
            dialog.InitialFolder = initialFolder;

            try
            {
                Gio.File? dir = await dialog.SelectFolderAsync(parentWindow);

                if (dir is not null)
                {
                    string? resultPath = dir.GetPath();
                    if (AppSettingsFieldName != null && resultPath != null)
                    {
                        _settingsViewModel.SetSettingsPropertyByName(
                            AppSettingsFieldName,
                            resultPath
                        );

                        // tracksLoadingPlaceholderWindow.Popup();

                        GLib.Functions.TimeoutAdd(
                            0,
                            100,
                            () =>
                            {
                                UpdateFields();

                                // tracksLoadingPlaceholderWindow.Close();
                                return false;
                            }
                        );
                        if (isUpdateTracks)
                        {
                            OnPathChanged?.Invoke();
                        }
                    }
                    Console.WriteLine($"Selected path: {resultPath}");
                }
            }
            catch (GLib.GException ex)
            {
                Console.WriteLine($"Selection cancelled or an error occurred: {ex.Message}");
            }
        };

        UpdateFields();

        _settingsTypeWidget = SetSettingsTypeWidget(widgetType);
        _settingsTypeWidget.Halign = Align.End;
        _settingsTypeWidget.Hexpand = true;

        _rootBox.Append(_settingsTypeWidget);

        var clickController = GestureClick.New();
        clickController.PropagationPhase = PropagationPhase.Capture;

        _rootBox.AddController(clickController);

        clickController.OnReleased += (s, args) =>
        {
            OnClicked?.Invoke();
        };

        _settingsViewModel.OnPropertyChanges += () =>
        {
            UpdateFields();
        };
    }

    public void Activate()
    {
        CallBack?.Invoke();

        _settingsTypeWidget.Activate();
    }

    private Widget SetSettingsTypeWidget(SettingsListFieldType windgetType) =>
        windgetType switch
        {
            SettingsListFieldType.Switch => _settingsFieldSwitch,
            SettingsListFieldType.FileDialog => _settingsFieldFileDialogBtn,
            //SettingsListType.Order => _settingsFieldSwitch,
            _ => Label.New("type not set"),
        };

    public void UpdateFields()
    {
        if (AppSettingsFieldName != null)
        {
            switch (Type)
            {
                case SettingsListFieldType.Switch:
                    _settingsFieldSwitch.Active =
                        _settingsViewModel.GetSettingsPropertyByName<bool>(AppSettingsFieldName);
                    break;
                case SettingsListFieldType.FileDialog:
                    _settingsFieldDescription.SetText(
                        _settingsViewModel.GetSettingsPropertyByName<string>(AppSettingsFieldName)
                            ?? "Not selected"
                    );
                    break;
            }
        }
    }
}
