namespace Rizumu.Models;

public class SettingsListField
{
    SettingsListFieldType Type = SettingsListFieldType.Undefined;
    string? appSettingsFieldName = null;
    string title = "Text";
    string? description = null;
    bool isUpdateTracks = false;
}
