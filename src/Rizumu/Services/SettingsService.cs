using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Rizumu.Models;

namespace Rizumu.Services;

public class SettingsService
{
    private static readonly string _configDirPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "rizumu"
    );

    private static readonly string _configFilePath = Path.Combine(_configDirPath, "settings.json");

    // private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    // {
    //     WriteIndented = true,
    //     PropertyNameCaseInsensitive = true,
    //     AllowTrailingCommas = true,
    // };

    private AppSettings _appSettings;

    public SettingsService(AppSettings appSettings)
    {
        _appSettings = appSettings;

        Load();

        // Console.WriteLine(_configFilePath);

        // Console.WriteLine(GetAllSettings().CurrentVolume, GetAllSettings().MusicPath);
        // Console.WriteLine($"{_appSettings.CurrentVolume} {_appSettings.MusicPath}");
    }

    public void UpdateFrom(AppSettings freshData)
    {
        if (freshData == null)
            return;

        PropertyInfo[] properties = typeof(AppSettings).GetProperties(
            BindingFlags.Public | BindingFlags.Instance
        );

        foreach (PropertyInfo property in properties)
        {
            if (property.CanRead && property.CanWrite)
            {
                object? newValue = property.GetValue(freshData);

                property.SetValue(_appSettings, newValue);
            }
        }
    }

    public AppSettings GetAllSettings()
    {
        Load();

        return _appSettings;
    }

    public void Load()
    {
        if (File.Exists(_configFilePath))
        {
            string jsonString = File.ReadAllText(_configFilePath);

            AppSettings restoredConfig = JsonSerializer.Deserialize<AppSettings>(
                jsonString,
                AppSettingsJsonContext.Default.AppSettings
            )!;

            UpdateFrom(restoredConfig);
        }
        else
        {
            Save();
        }

        // Console.WriteLine("[INFO] Config loaded");
    }

    public void Save()
    {
        string jsonString = JsonSerializer.Serialize(
            _appSettings,
            AppSettingsJsonContext.Default.AppSettings
        );

        if (!File.Exists(_configDirPath))
        {
            Directory.CreateDirectory(_configDirPath);
        }

        File.WriteAllText(_configFilePath, jsonString);

        Console.WriteLine("[INFO] Config saved");
    }
}

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AppSettings))]
internal partial class AppSettingsJsonContext : JsonSerializerContext { }
