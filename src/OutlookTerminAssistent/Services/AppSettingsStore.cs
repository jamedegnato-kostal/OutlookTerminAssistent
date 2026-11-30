using System.IO;
using System.Text;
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

        // Write beside the target and rename only after the complete JSON payload
        // is on disk. A process interruption can no longer leave a half-written
        // settings.json that resets the user's preferences on the next launch.
        var temporaryPath = Path.Combine(
            directory,
            $".{Path.GetFileName(SettingsFilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            var json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(temporaryPath, SettingsFilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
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
