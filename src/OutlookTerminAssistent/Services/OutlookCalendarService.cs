using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.CSharp.RuntimeBinder;
using OutlookTerminAssistent.Models;

namespace OutlookTerminAssistent.Services;

/// <summary>
/// Reads appointments from the currently running classic Outlook profile.
/// All Outlook Object Model calls are serialized on one long-lived STA dispatcher.
/// </summary>
internal sealed class OutlookCalendarService : IDisposable
{
    private const int OlFolderCalendar = 9;
    private const int MaximumItemsToRead = 200;

    private readonly OutlookStaDispatcher _dispatcher = new();
    private bool _disposed;

    public Task<IReadOnlyList<Meeting>> GetUpcomingMeetingsAsync(DateTime now, TimeSpan lookAhead)
    {
        if (_disposed)
        {
            return Task.FromException<IReadOnlyList<Meeting>>(
                new ObjectDisposedException(nameof(OutlookCalendarService)));
        }

        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;

        return _dispatcher.InvokeAsync(() =>
        {
            var previousCulture = CultureInfo.CurrentCulture;
            var previousUiCulture = CultureInfo.CurrentUICulture;

            try
            {
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = uiCulture;

                using var messageFilter = OutlookComMessageFilter.Install();
                return GetUpcomingMeetingsCore(now, lookAhead);
            }
            finally
            {
                CultureInfo.CurrentCulture = previousCulture;
                CultureInfo.CurrentUICulture = previousUiCulture;
            }
        });
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _dispatcher.Dispose();
    }

    private static IReadOnlyList<Meeting> GetUpcomingMeetingsCore(DateTime now, TimeSpan lookAhead)
    {
        object? outlook = null;
        object? session = null;
        object? calendar = null;
        object? items = null;
        object? restricted = null;
        var stage = "Outlook-Instanz verbinden";

        try
        {
            outlook = RequireOutlookObject(GetRunningOutlook(), "laufende Outlook-Instanz", stage);
            dynamic outlookApp = outlook;

            stage = "MAPI-Namespace öffnen";
            session = RequireOutlookObject(outlookApp.GetNamespace("MAPI"), "MAPI-Namespace", stage);
            dynamic mapi = session;

            stage = "Standardkalender öffnen";
            calendar = RequireOutlookObject(
                mapi.GetDefaultFolder(OlFolderCalendar), "Standardkalender", stage);
            dynamic calendarFolder = calendar;

            stage = "Kalender-Terminsammlung öffnen";
            items = RequireOutlookObject(calendarFolder.Items, "Kalender-Terminsammlung", stage);
            dynamic calendarItems = items;

            stage = "Kalender-Terminsammlung vorbereiten";
            calendarItems.Sort("[Start]", false);
            calendarItems.IncludeRecurrences = true;

            var from = now.AddMinutes(-3);
            var until = now.Add(lookAhead);

            // Outlook interprets Restrict date strings using the Windows regional settings.
            // "g" produces the local short-date + short-time format without seconds.
            var fromText = from.ToString("g", CultureInfo.CurrentCulture);
            var untilText = until.ToString("g", CultureInfo.CurrentCulture);
            var nowText = now.ToString("g", CultureInfo.CurrentCulture);
            var filter = $"[Start] >= '{fromText}' AND [Start] <= '{untilText}' AND [End] >= '{nowText}'";

            stage = "Termine im Zeitfenster filtern";
            restricted = RequireOutlookObject(
                calendarItems.Restrict(filter), "gefilterte Kalender-Terminsammlung", stage);
            dynamic matchingItems = restricted;
            var meetings = new List<Meeting>(20);

            // Use Outlook's own collection cursor instead of Item(index). In a
            // calendar that is being synchronized, an indexed lookup can return
            // null for an individual position even though the collection is valid.
            // GetFirst must initialize the cursor before GetNext is called.
            stage = "Ersten gefilterten Kalendereintrag abrufen";
            object? appointment = matchingItems.GetFirst();
            var index = 0;

            while (appointment is not null && index < MaximumItemsToRead)
            {
                index++;
                stage = $"Gefilterten Kalendereintrag {index} lesen";

                try
                {
                    dynamic item = appointment;

                    if (!(bool)item.AllDayEvent)
                    {
                        var start = Convert.ToDateTime(item.Start, CultureInfo.CurrentCulture);
                        var end = Convert.ToDateTime(item.End, CultureInfo.CurrentCulture);
                        var subject = Convert.ToString(item.Subject, CultureInfo.CurrentCulture) ?? "(Ohne Betreff)";
                        var location = Convert.ToString(item.Location, CultureInfo.CurrentCulture) ?? string.Empty;
                        var body = Convert.ToString(item.Body, CultureInfo.CurrentCulture) ?? string.Empty;
                        var outlookItemId = Convert.ToString(item.EntryID, CultureInfo.InvariantCulture)
                                            ?? $"{subject}|{start:O}";
                        var entryId = $"{outlookItemId}|{start.Ticks}";

                        meetings.Add(new Meeting(
                            entryId,
                            outlookItemId,
                            subject,
                            start,
                            end,
                            location,
                            MeetingLinkExtractor.Extract(body)));
                    }
                }
                catch (COMException ex) when (!OutlookComMessageFilter.IsTransient(ex))
                {
                    // Ignore a single non-transient item error, for example an item
                    // that changed or disappeared while Outlook synchronized.
                }
                catch (InvalidCastException)
                {
                    // Ignore non-appointment items in the calendar collection.
                }
                finally
                {
                    ReleaseComObject(appointment);
                }

                if (index >= MaximumItemsToRead)
                {
                    break;
                }

                stage = $"Nächsten gefilterten Kalendereintrag nach Eintrag {index} abrufen";
                appointment = matchingItems.GetNext();
            }

            return meetings.OrderBy(meeting => meeting.StartTime).ToArray();
        }
        catch (RuntimeBinderException ex)
        {
            throw new InvalidOperationException(
                $"Ein dynamischer Outlook-Aufruf ist fehlgeschlagen. Betroffener Schritt: {stage}. Details: {ex.Message}",
                ex);
        }
        catch (COMException ex)
        {
            var code = $"0x{ex.HResult:X8}";
            var outlookRunning = IsOutlookProcessRunning();
            var message = ex.HResult switch
            {
                unchecked((int)0x800401E3) when outlookRunning =>
                    "OUTLOOK.EXE läuft, aber Outlook hat seine COM-Schnittstelle noch nicht in der Windows-Objekttabelle registriert. Outlook vollständig laden lassen, einmal in das Outlook-Hauptfenster wechseln und danach erneut aktualisieren.",
                unchecked((int)0x800401E3) =>
                    "Klassisches Outlook wurde nicht gefunden. Bitte das klassische Outlook öffnen und warten, bis das Postfach vollständig geladen ist. Das neue Outlook unterstützt diesen COM-Zugriff nicht.",
                unchecked((int)0x80040154) =>
                    "Die Outlook-COM-Komponente ist nicht registriert. Prüfe, ob das klassische Outlook auf diesem PC installiert ist.",
                unchecked((int)0x80080005) =>
                    "Outlook konnte den COM-Server nicht starten. Warte, bis Outlook vollständig geöffnet ist, und versuche es erneut.",
                unchecked((int)0x80070005) =>
                    "Outlook verweigert den Zugriff. Outlook und der Assistent müssen unter demselben Windows-Benutzer und mit derselben Berechtigungsstufe laufen.",
                unchecked((int)0x80010001) or
                unchecked((int)0x8001010A) or
                unchecked((int)0x8001010B) =>
                    "Outlook ist beschäftigt und hat den Kalenderzugriff wiederholt abgelehnt. Schließe offene Outlook-Dialoge und versuche es erneut.",
                _ =>
                    "Outlook hat den Kalenderzugriff mit einem nicht zugeordneten COM-Fehler abgelehnt."
            };

            throw new InvalidOperationException(
                $"{message}\nBetroffener Schritt: {stage}\nHRESULT: {code}",
                ex);
        }
        finally
        {
            ReleaseComObject(restricted);
            ReleaseComObject(items);
            ReleaseComObject(calendar);
            ReleaseComObject(session);
            ReleaseComObject(outlook);
        }
    }

    private static object RequireOutlookObject(object? value, string objectName, string stage)
    {
        if (value is not null)
        {
            return value;
        }

        throw new InvalidOperationException(
            $"Outlook hat für '{objectName}' kein Objekt zurückgegeben. Betroffener Schritt: {stage}.");
    }

    private const int MonikerUnavailable = unchecked((int)0x800401E3);
    private static readonly TimeSpan OutlookRegistrationWait = TimeSpan.FromSeconds(8);
    private static readonly TimeSpan OutlookRegistrationRetry = TimeSpan.FromMilliseconds(250);

    private static object GetRunningOutlook()
    {
        var result = CLSIDFromProgID("Outlook.Application", out var classId);
        if (result != 0)
        {
            Marshal.ThrowExceptionForHR(result);
        }

        if (!IsOutlookProcessRunning())
        {
            Marshal.ThrowExceptionForHR(MonikerUnavailable);
        }

        // Office can register its running object in the ROT only after its startup
        // sequence has progressed and the Outlook window has yielded focus.
        // Retry MK_E_UNAVAILABLE briefly instead of reporting a false "not running".
        var deadline = DateTime.UtcNow + OutlookRegistrationWait;
        do
        {
            result = GetActiveObject(ref classId, IntPtr.Zero, out var activeObject);
            if (result == 0)
            {
                return activeObject;
            }

            if (result != MonikerUnavailable)
            {
                Marshal.ThrowExceptionForHR(result);
            }

            if (!IsOutlookProcessRunning())
            {
                break;
            }

            Thread.Sleep(OutlookRegistrationRetry);
        }
        while (DateTime.UtcNow < deadline);

        Marshal.ThrowExceptionForHR(result);
        throw new COMException("Die laufende Outlook-Instanz konnte nicht verbunden werden.", result);
    }

    private static bool IsOutlookProcessRunning()
    {
        var processes = Process.GetProcessesByName("OUTLOOK");
        try
        {
            return processes.Length > 0;
        }
        finally
        {
            foreach (var process in processes)
            {
                process.Dispose();
            }
        }
    }

    private static void ReleaseComObject(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            try
            {
                Marshal.ReleaseComObject(value);
            }
            catch (InvalidComObjectException)
            {
                // Already released.
            }
        }
    }

    [DllImport("ole32.dll", CharSet = CharSet.Unicode, PreserveSig = true)]
    private static extern int CLSIDFromProgID(string programId, out Guid classId);

    [DllImport("oleaut32.dll", PreserveSig = true)]
    private static extern int GetActiveObject(
        ref Guid classId,
        IntPtr reserved,
        [MarshalAs(UnmanagedType.IUnknown)] out object activeObject);
}

/// <summary>
/// Retries temporary "server busy" responses from Outlook instead of failing
/// the entire calendar scan immediately.
/// </summary>
[ComVisible(true)]
[Guid("00000016-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IOleMessageFilter
{
    [PreserveSig]
    int HandleInComingCall(int callType, IntPtr callerTask, int elapsedTicks, IntPtr interfaceInfo);

    [PreserveSig]
    int RetryRejectedCall(IntPtr calleeTask, int elapsedTicks, int rejectType);

    [PreserveSig]
    int MessagePending(IntPtr calleeTask, int elapsedTicks, int pendingType);
}

[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
internal sealed class OutlookComMessageFilter : IOleMessageFilter, IDisposable
{
    private const int ServerCallRejected = 1;
    private const int ServerCallRetryLater = 2;
    private const int PendingMessageWaitDefaultProcess = 2;
    private const int MaximumRetryTimeMilliseconds = 15_000;
    private readonly IOleMessageFilter? _previousFilter;

    private OutlookComMessageFilter()
    {
        var result = CoRegisterMessageFilter(this, out _previousFilter);
        Marshal.ThrowExceptionForHR(result);
    }

    public static OutlookComMessageFilter Install() => new();

    public static bool IsTransient(COMException exception) =>
        exception.HResult == unchecked((int)0x80010001) ||
        exception.HResult == unchecked((int)0x8001010A) ||
        exception.HResult == unchecked((int)0x8001010B);

    public int HandleInComingCall(int callType, IntPtr callerTask, int elapsedTicks, IntPtr interfaceInfo) => 0;

    public int RetryRejectedCall(IntPtr calleeTask, int elapsedTicks, int rejectType)
    {
        if ((rejectType == ServerCallRejected || rejectType == ServerCallRetryLater) &&
            elapsedTicks < MaximumRetryTimeMilliseconds)
        {
            return 250;
        }

        return -1;
    }

    public int MessagePending(IntPtr calleeTask, int elapsedTicks, int pendingType) =>
        PendingMessageWaitDefaultProcess;

    public void Dispose()
    {
        CoRegisterMessageFilter(_previousFilter, out _);
        GC.SuppressFinalize(this);
    }

    [DllImport("ole32.dll", PreserveSig = true)]
    private static extern int CoRegisterMessageFilter(
        [MarshalAs(UnmanagedType.Interface)] IOleMessageFilter? newFilter,
        [MarshalAs(UnmanagedType.Interface)] out IOleMessageFilter? oldFilter);
}
