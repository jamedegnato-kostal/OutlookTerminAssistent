using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace OutlookTerminAssistent.Services;

internal sealed class AppSettings
{
    public bool RunInBackground { get; set; }
    public bool StartWithWindows { get; set; }
    public int ReminderLeadTimeSeconds { get; set; } = 60;
}

internal static class AppSettingsStore
{
    private const string StartupRegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "OutlookTerminAssistent";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static string SettingsFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "OutlookTerminAssistent",
        "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return new AppSettings();
            }

            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsFilePath))
                           ?? new AppSettings();

            if (settings.ReminderLeadTimeSeconds is not (60 or 120 or 300 or 600 or 900 or 1800))
            {
                settings.ReminderLeadTimeSeconds = 60;
            }

            return settings;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.ReminderLeadTimeSeconds is not (60 or 120 or 300 or 600 or 900 or 1800))
        {
            settings.ReminderLeadTimeSeconds = 60;
        }

        var directory = Path.GetDirectoryName(SettingsFilePath)
                        ?? throw new InvalidOperationException("Der Einstellungen-Ordner konnte nicht bestimmt werden.");
        Directory.CreateDirectory(directory);
        File.WriteAllText(SettingsFilePath, JsonSerializer.Serialize(settings, JsonOptions));
    }

    public static void SetStartWithWindows(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(StartupRegistryPath, writable: true)
                        ?? throw new InvalidOperationException("Der Windows-Autostart konnte nicht geöffnet werden.");

        if (enabled)
        {
            var executable = Environment.ProcessPath
                             ?? throw new InvalidOperationException("Der EXE-Pfad konnte nicht bestimmt werden.");
            key.SetValue(StartupValueName, $"\"{executable}\"");
        }
        else
        {
            key.DeleteValue(StartupValueName, throwOnMissingValue: false);
        }
    }
}
