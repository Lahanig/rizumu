using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

public class SettingsListWidget
{
    private readonly Box _rootBox;
    private readonly Label _titleLabel;
    private readonly Label _descriptionLabel;
    private readonly ListBox _listBox;

    private SettingsPageViewModel _viewModel;

    public Widget Widget => _rootBox;

    private readonly List<SettingsListField>? _fieldList;

    public event System.Action<SettingsListField>? SettingsFieldActivated;

    public SettingsListWidget(
        SettingsPageViewModel viewModel,
        string title,
        string? description = null,
        List<SettingsListField>? fieldList = null
    )
    {
        _viewModel = viewModel;
        _fieldList = fieldList;

        _rootBox = Box.New(Orientation.Vertical, 0);
        _rootBox.MarginTop = 10;

        _titleLabel = Label.New(title);
        _titleLabel.Halign = Align.Start;
        _titleLabel.MarginTop = 8;
        _titleLabel.MarginBottom = 8;
        _titleLabel.AddCssClass("title-5");

        _descriptionLabel = Label.New(description);
        _descriptionLabel.Halign = Align.Start;
        _descriptionLabel.MarginBottom = 8;
        _descriptionLabel.AddCssClass("dim-label");
        _descriptionLabel.AddCssClass("title-6");

        _rootBox.Append(_titleLabel);
        if (description != null)
        {
            _titleLabel.MarginBottom = 4;
            _rootBox.Append(_descriptionLabel);
        }

        var settingsListWrapper = Box.New(Orientation.Vertical, 0);
        // settingsListWrapper.AddCssClass("track-list-wrapper");
        settingsListWrapper.SetOverflow(Overflow.Hidden);

        _listBox = ListBox.New();
        _listBox.SelectionMode = SelectionMode.None;
        _listBox.AddCssClass("boxed-list");
        // _listBox.ShowSeparators = true;
        settingsListWrapper.Append(_listBox);

        if (_fieldList != null)
        {
            foreach (var field in _fieldList)
            {
                var row = new SettingsListFieldRow(
                    _viewModel.SettingsViewModel,
                    field.Type,
                    field.AppSettingsFieldName,
                    field.Title,
                    field.Description,
                    field.IsUpdateTracks,
                    field.CallBack
                );

                row.OnPathChanged += () =>
                {
                    _viewModel.UpdateTracks();
                };

                row.OnClicked += () =>
                {
                    row.Activate();
                };

                _listBox.Append(row.Widget);
            }
        }

        _rootBox.Append(settingsListWrapper);
    }

    private void SettingsList_OnRowActivated(ListBox sender, ListBox.RowActivatedSignalArgs e)
    {
        ListBoxRow clickedRow = e.Row;

        int index = clickedRow.GetIndex();

        if (_fieldList == null)
            return;

        if (index < 0 || index >= _fieldList.Count)
            return;

        SettingsListField? selectedField = _fieldList[index];

        if (selectedField != null)
        {
            OnSettingsFieldSelected(selectedField);
        }
    }

    private void OnSettingsFieldSelected(SettingsListField selectedField)
    {
        SettingsFieldActivated?.Invoke(selectedField);
    }
}
