namespace Rizumu.Models;

public class SettingsListField
{
    public SettingsListFieldType Type = SettingsListFieldType.Undefined;
    public string? AppSettingsFieldName = null;
    public string Title = "Text";
    public string? Description = null;
    public bool IsUpdateTracks = false;
    public Action? CallBack = null;

    public SettingsListField(
        SettingsListFieldType type = SettingsListFieldType.Undefined,
        string? appSettingsFieldName = null,
        string title = "Text",
        string? description = null,
        bool isUpdateTracks = false,
        Action? callBack = null
    )
    {
        Type = type;
        AppSettingsFieldName = appSettingsFieldName;
        Title = title;
        Description = description;
        IsUpdateTracks = isUpdateTracks;
        CallBack = callBack;
    }
}
