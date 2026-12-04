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
    private const long SlowCalendarScanThresholdMs = 750;

    private readonly OutlookStaDispatcher _dispatcher = new();

    // Outlook COM objects are apartment-bound. These references are created,
    // reused, invalidated and released only on the dispatcher's dedicated STA.
    // Keep the application/session/folder context, but obtain a fresh Items
    // collection per poll because Outlook can leave old collection references
    // stale after recurring-appointment exceptions are changed.
    private object? _cachedOutlook;
    private object? _cachedSession;
    private object? _cachedCalendarFolder;
    private bool _disposed;

    public Task<IReadOnlyList<Meeting>> GetUpcomingMeetingsAsync(
        DateTime now,
        TimeSpan lookAhead,
        IReadOnlySet<string> dismissedEntryIds,
        string? preferredOutlookItemId)
    {
        ArgumentNullException.ThrowIfNull(dismissedEntryIds);

        if (_disposed)
        {
            return Task.FromException<IReadOnlyList<Meeting>>(
                new ObjectDisposedException(nameof(OutlookCalendarService)));
        }

        // Snapshot caller-owned state before crossing to the Outlook STA thread.
        var dismissedSnapshot = new HashSet<string>(
            dismissedEntryIds,
            StringComparer.OrdinalIgnoreCase);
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
                return GetUpcomingMeetingsCore(
                    now,
                    lookAhead,
                    dismissedSnapshot,
                    preferredOutlookItemId);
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

        // Release cached COM references on their owning STA after any queued
        // calendar request has completed. Do not block the WPF UI during shutdown.
        var releaseTask = _dispatcher.InvokeAsync(() =>
        {
            ReleaseCachedCalendarObjects();
            return true;
        });

        _ = releaseTask.ContinueWith(
            _ => _dispatcher.Dispose(),
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    private IReadOnlyList<Meeting> GetUpcomingMeetingsCore(
        DateTime now,
        TimeSpan lookAhead,
        IReadOnlySet<string> dismissedEntryIds,
        string? preferredOutlookItemId)
    {
        object? items = null;
        object? restricted = null;
        var stage = "Outlook-Instanz verbinden";
        var scanStopwatch = Stopwatch.StartNew();
        var phaseStarted = Stopwatch.GetTimestamp();
        var contextMilliseconds = 0d;
        var collectionMilliseconds = 0d;
        var filterMilliseconds = 0d;
        var enumerationMilliseconds = 0d;
        var index = 0;

        try
        {
            var calendarFolderObject = GetOrCreateCalendarFolder(ref stage);
            contextMilliseconds = Stopwatch.GetElapsedTime(phaseStarted).TotalMilliseconds;
            phaseStarted = Stopwatch.GetTimestamp();
            dynamic calendarFolder = calendarFolderObject;

            stage = "Frische Kalender-Terminsammlung öffnen";
            items = RequireOutlookObject(
                calendarFolder.Items,
                "Kalender-Terminsammlung",
                stage);
            dynamic calendarItems = items;

            // Recreate and sort the Items collection for each poll so Outlook
            // changes (especially recurring-appointment exceptions) are visible.
            // The costly Outlook application/session/folder activation is reused.
            stage = "Kalender-Terminsammlung sortieren";
            calendarItems.Sort("[Start]", false);

            stage = "Terminserien aktivieren";
            calendarItems.IncludeRecurrences = true;
            collectionMilliseconds = Stopwatch.GetElapsedTime(phaseStarted).TotalMilliseconds;
            phaseStarted = Stopwatch.GetTimestamp();

            var from = now.AddMinutes(-3);
            var until = now.Add(lookAhead);

            // Outlook interprets Restrict date strings using the Windows regional settings.
            // "g" produces the local short-date + short-time format without seconds.
            var fromText = from.ToString("g", CultureInfo.CurrentCulture);
            var untilText = until.ToString("g", CultureInfo.CurrentCulture);
            var nowText = now.ToString("g", CultureInfo.CurrentCulture);
            // Exclude all-day banners in Outlook's native filter instead of
            // fetching every row and checking AllDayEvent through COM afterwards.
            var filter = $"[Start] >= '{fromText}' AND [Start] <= '{untilText}' AND [End] >= '{nowText}' AND [AllDayEvent] = False";

            stage = "Termine im Zeitfenster filtern";
            restricted = RequireOutlookObject(
                calendarItems.Restrict(filter), "gefilterte Kalender-Terminsammlung", stage);
            filterMilliseconds = Stopwatch.GetElapsedTime(phaseStarted).TotalMilliseconds;
            phaseStarted = Stopwatch.GetTimestamp();
            dynamic matchingItems = restricted;

            // The UI only needs the earliest non-dismissed meeting and, when one is
            // already selected, a refreshed copy of that same Outlook item. Avoid
            // materializing the full calendar result or reading every appointment body.
            Meeting? nextCandidate = null;
            Meeting? preferredMeeting = null;
            var needsPreferredMeeting = !string.IsNullOrWhiteSpace(preferredOutlookItemId);

            // Use Outlook's own collection cursor instead of Item(index). In a
            // calendar that is being synchronized, an indexed lookup can return
            // null for an individual position even though the collection is valid.
            // GetFirst must initialize the cursor before GetNext is called.
            stage = "Ersten gefilterten Kalendereintrag abrufen";
            object? appointment = matchingItems.GetFirst();
            while (appointment is not null && index < MaximumItemsToRead)
            {
                index++;
                stage = $"Gefilterten Kalendereintrag {index} lesen";

                try
                {
                    dynamic item = appointment;
                    var start = Convert.ToDateTime(item.Start, CultureInfo.CurrentCulture);
                    var entryIdFromStore = Convert.ToString(item.EntryID, CultureInfo.InvariantCulture);
                    var globalAppointmentId = string.IsNullOrWhiteSpace(entryIdFromStore)
                        ? Convert.ToString(item.GlobalAppointmentID, CultureInfo.InvariantCulture)
                        : null;
                    var outlookItemId = OutlookItemIdentity.Resolve(
                        entryIdFromStore,
                        globalAppointmentId,
                        start.Ticks);

                    if (outlookItemId is null)
                    {
                        // Never persist a subject or other calendar content as an ID.
                        // Both Outlook identifiers are missing, so skip this malformed item.
                        DiagnosticsLog.Write("CalendarItemIdentityMissing", detail: $"Index={index}");
                        stage = $"Nächsten gefilterten Kalendereintrag nach Eintrag {index} abrufen";
                        appointment = matchingItems.GetNext();
                        continue;
                    }

                    var entryId = $"{outlookItemId}|{start.Ticks}";
                    var isPreferred = needsPreferredMeeting &&
                                      string.Equals(
                                          outlookItemId,
                                          preferredOutlookItemId,
                                          StringComparison.OrdinalIgnoreCase);
                    var isNextCandidate = nextCandidate is null &&
                                          !dismissedEntryIds.Contains(entryId);

                    if (isPreferred || isNextCandidate)
                    {
                        // Body is the potentially large property. Read it only for
                        // the one or two records that the reminder scheduler needs.
                        var end = Convert.ToDateTime(item.End, CultureInfo.CurrentCulture);
                        var subject = Convert.ToString(
                            item.Subject,
                            CultureInfo.CurrentCulture) ?? "(Ohne Betreff)";
                        var location = Convert.ToString(
                            item.Location,
                            CultureInfo.CurrentCulture) ?? string.Empty;
                        var body = Convert.ToString(
                            item.Body,
                            CultureInfo.CurrentCulture) ?? string.Empty;

                        var meeting = new Meeting(
                            entryId,
                            outlookItemId,
                            subject,
                            start,
                            end,
                            location,
                            MeetingLinkExtractor.Extract(body));

                        if (isNextCandidate)
                        {
                            nextCandidate = meeting;
                        }

                        if (isPreferred)
                        {
                            preferredMeeting = meeting;
                        }
                    }
                }
                catch (COMException ex) when (!OutlookComMessageFilter.IsTransient(ex))
                {
                    // Outlook may remove or mutate an item during synchronization.
                    // Skip only that item, but retain a local diagnostic without logging
                    // subject, location, body, or meeting links.
                    DiagnosticsLog.Write("CalendarItemSkipped", ex, $"Index={index}");
                }
                catch (InvalidCastException ex)
                {
                    DiagnosticsLog.Write("CalendarNonAppointmentSkipped", ex, $"Index={index}");
                }
                finally
                {
                    ReleaseComObject(appointment);
                }

                // Items are sorted by Start ascending, so the first non-dismissed
                // record is the next alarm candidate. Continue only to refresh the
                // currently selected Outlook item, if it is a different record.
                if (nextCandidate is not null &&
                    (!needsPreferredMeeting || preferredMeeting is not null))
                {
                    break;
                }

                if (index >= MaximumItemsToRead)
                {
                    break;
                }

                stage = $"Nächsten gefilterten Kalendereintrag nach Eintrag {index} abrufen";
                appointment = matchingItems.GetNext();
            }

            if (index >= MaximumItemsToRead)
            {
                DiagnosticsLog.Write(
                    "CalendarScanLimitReached",
                    detail: $"MaximumItems={MaximumItemsToRead}; later matching entries may not be included.");
            }

            var result = new List<Meeting>(2);
            if (nextCandidate is not null)
            {
                result.Add(nextCandidate);
            }

            if (preferredMeeting is not null &&
                !string.Equals(
                    preferredMeeting.EntryId,
                    nextCandidate?.EntryId,
                    StringComparison.OrdinalIgnoreCase))
            {
                result.Add(preferredMeeting);
            }

            enumerationMilliseconds = Stopwatch.GetElapsedTime(phaseStarted).TotalMilliseconds;
            return result;
        }
        catch (RuntimeBinderException ex)
        {
            InvalidateCalendarCache();
            DiagnosticsLog.Write("OutlookDynamicCallFailed", ex, $"Stage={stage}");
            throw new InvalidOperationException(
                $"Ein dynamischer Outlook-Aufruf ist fehlgeschlagen. Betroffener Schritt: {stage}. Details: {ex.Message}",
                ex);
        }
        catch (COMException ex)
        {
            // A disconnected or stale Outlook RCW must not poison future polls.
            // The next poll will bind to the currently running Outlook instance.
            InvalidateCalendarCache();
            DiagnosticsLog.Write("OutlookComCallFailed", ex, $"Stage={stage}");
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

            scanStopwatch.Stop();
            if (scanStopwatch.ElapsedMilliseconds >= SlowCalendarScanThresholdMs)
            {
                // Keep diagnostics useful without recording appointment data.
                DiagnosticsLog.Write(
                    "CalendarScanSlow",
                    detail:
                        $"ElapsedMs={scanStopwatch.ElapsedMilliseconds}; " +
                        $"ContextMs={contextMilliseconds:0}; " +
                        $"CollectionAndSortMs={collectionMilliseconds:0}; " +
                        $"RestrictMs={filterMilliseconds:0}; " +
                        $"EnumerationMs={enumerationMilliseconds:0}; " +
                        $"ItemsVisited={index}; Stage={stage}");
            }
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

    private object GetOrCreateCalendarFolder(ref string stage)
    {
        if (_cachedCalendarFolder is not null)
        {
            return _cachedCalendarFolder;
        }

        object? outlook = null;
        object? session = null;
        object? calendar = null;

        try
        {
            stage = "Outlook-Instanz verbinden";
            outlook = RequireOutlookObject(
                GetRunningOutlook(),
                "laufende Outlook-Instanz",
                stage);
            dynamic outlookApp = outlook;

            stage = "MAPI-Namespace öffnen";
            session = RequireOutlookObject(
                outlookApp.GetNamespace("MAPI"),
                "MAPI-Namespace",
                stage);
            dynamic mapi = session;

            stage = "Standardkalender öffnen";
            calendar = RequireOutlookObject(
                mapi.GetDefaultFolder(OlFolderCalendar),
                "Standardkalender",
                stage);
            dynamic calendarFolder = calendar;

            _cachedOutlook = outlook;
            _cachedSession = session;
            _cachedCalendarFolder = calendar;

            // The cache now owns the COM references. Do not release the locals.
            outlook = null;
            session = null;
            calendar = null;

            return _cachedCalendarFolder;
        }
        catch
        {
            ReleaseComObject(calendar);
            ReleaseComObject(session);
            ReleaseComObject(outlook);
            throw;
        }
    }

    private void InvalidateCalendarCache()
    {
        ReleaseCachedCalendarObjects();
    }

    private void ReleaseCachedCalendarObjects()
    {
        // Release children before their parent objects. This method is always
        // invoked on the Outlook STA dispatcher. Per-poll Items/Restrict objects
        // are released in GetUpcomingMeetingsCore's finally block.
        ReleaseComObject(_cachedCalendarFolder);
        ReleaseComObject(_cachedSession);
        ReleaseComObject(_cachedOutlook);

        _cachedCalendarFolder = null;
        _cachedSession = null;
        _cachedOutlook = null;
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
            catch (Exception ex) when (ex is InvalidComObjectException or COMException)
            {
                // The RCW may already be disconnected when Outlook exits. Releasing
                // one stale reference must never prevent the rest of the cache cleanup.
                DiagnosticsLog.Write("OutlookComReleaseFailed", ex);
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
