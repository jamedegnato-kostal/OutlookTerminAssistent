using System.IO;
using System.Text;

namespace OutlookTerminAssistent.Services;

internal static class DiagnosticsLog
{
    private const long MaximumLogBytes = 512 * 1024;
    private static readonly object SyncRoot = new();

    private static string LogFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "OutlookTerminAssistent",
        "logs",
        "application.log");

    public static void Write(string category, Exception? exception = null, string? detail = null)
    {
        try
        {
            var directory = Path.GetDirectoryName(LogFilePath);
            if (string.IsNullOrWhiteSpace(directory))
            {
                return;
            }

            var exceptionInfo = exception is null
                ? string.Empty
                : $" ExceptionType={exception.GetType().FullName}; HRESULT=0x{exception.HResult:X8}.";
            var safeDetail = string.IsNullOrWhiteSpace(detail) ? string.Empty : $" {detail}";
            var line = $"{DateTimeOffset.Now:O} [{category}]{safeDetail}{exceptionInfo}{Environment.NewLine}";

            lock (SyncRoot)
            {
                Directory.CreateDirectory(directory);

                var file = new FileInfo(LogFilePath);
                if (file.Exists && file.Length >= MaximumLogBytes)
                {
                    File.Move(LogFilePath, LogFilePath + ".1", overwrite: true);
                }

                File.AppendAllText(
                    LogFilePath,
                    line,
                    new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            }
        }
        catch
        {
            // Diagnostics must never prevent the application from starting or closing.
        }
    }
}
