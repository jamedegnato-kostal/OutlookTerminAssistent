using System.IO;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;

namespace OutlookTerminAssistent.Services;

internal sealed class AppSettings
{
    public bool RunInBackground { get; set; }
    public bool StartWithWindows { get; set; }
    public bool PresentationProtectionEnabled { get; set; } = true;
    public int ReminderLeadTimeSeconds { get; set; } = 60;
    public List<string> DismissedMeetingIds { get; set; } = [];
    public string? SnoozedMeetingEntryId { get; set; }
    public DateTime? SnoozedUntilLocal { get; set; }
}

internal static class AppSettingsStore
{
    private const string StartupRegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "OutlookTerminAssistent";
    private const int MaximumDismissedMeetingIds = 256;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static string SettingsFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "OutlookTerminAssistent",
        "settings.json");

    public static AppSettings Load()
    {
        if (!File.Exists(SettingsFilePath))
        {
            return new AppSettings();
        }

        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsFilePath))
                           ?? new AppSettings();

            Normalize(settings);
            return settings;
        }
        catch (JsonException ex)
        {
            DiagnosticsLog.Write("SettingsJsonInvalid", ex);
            PreserveInvalidSettingsFile();
            return new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DiagnosticsLog.Write("SettingsLoadFailed", ex);
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        Normalize(settings);

        var directory = Path.GetDirectoryName(SettingsFilePath)
                        ?? throw new InvalidOperationException("Der Einstellungen-Ordner konnte nicht bestimmt werden.");
        Directory.CreateDirectory(directory);

        // Write and flush the complete payload before replacing the active file.
        var temporaryPath = Path.Combine(
            directory,
            $".{Path.GetFileName(SettingsFilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            using (var stream = new FileStream(
                       temporaryPath,
                       FileMode.CreateNew,
                       FileAccess.Write,
                       FileShare.None))
            {
                JsonSerializer.Serialize(stream, settings, JsonOptions);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, SettingsFilePath, overwrite: true);
        }
        finally
        {
            try
            {
                if (File.Exists(temporaryPath))
                {
                    File.Delete(temporaryPath);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                DiagnosticsLog.Write("SettingsTemporaryFileCleanupFailed", ex);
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

    private static void Normalize(AppSettings settings)
    {
        if (settings.ReminderLeadTimeSeconds is not (60 or 120 or 300 or 600 or 900 or 1800))
        {
            settings.ReminderLeadTimeSeconds = 60;
        }

        settings.DismissedMeetingIds = (settings.DismissedMeetingIds ?? [])
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .TakeLast(MaximumDismissedMeetingIds)
            .ToList();

        if (string.IsNullOrWhiteSpace(settings.SnoozedMeetingEntryId))
        {
            settings.SnoozedMeetingEntryId = null;
            settings.SnoozedUntilLocal = null;
        }
    }

    private static void PreserveInvalidSettingsFile()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return;
            }

            var backupPath = $"{SettingsFilePath}.invalid-{DateTime.Now:yyyyMMdd-HHmmssfff}";
            File.Move(SettingsFilePath, backupPath);
            DiagnosticsLog.Write("SettingsBackupCreated", detail: Path.GetFileName(backupPath));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DiagnosticsLog.Write("SettingsBackupFailed", ex);
        }
    }
}
