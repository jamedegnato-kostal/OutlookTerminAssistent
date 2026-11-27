using System.Globalization;
using System.Runtime.InteropServices;
using OutlookTerminAssistent.Models;

namespace OutlookTerminAssistent.Services;

/// <summary>
/// Reads appointments from the currently running classic Outlook profile.
/// All calls must run on an STA thread. The WPF UI thread is STA by default.
/// </summary>
internal sealed class OutlookCalendarService
{
    private const int OlFolderCalendar = 9;
    private const int MaximumItemsToRead = 200;

    public IReadOnlyList<Meeting> GetUpcomingMeetings(DateTime now, TimeSpan lookAhead)
    {
        object? outlook = null;
        object? session = null;
        object? calendar = null;
        object? items = null;
        object? restricted = null;

        try
        {
            outlook = GetRunningOutlook();
            dynamic outlookApp = outlook;
            session = outlookApp.GetNamespace("MAPI");
            dynamic mapi = session;
            calendar = mapi.GetDefaultFolder(OlFolderCalendar);
            dynamic calendarFolder = calendar;
            items = calendarFolder.Items;
            dynamic calendarItems = items;

            calendarItems.Sort("[Start]", false);
            calendarItems.IncludeRecurrences = true;

            var from = now.AddMinutes(-3);
            var until = now.Add(lookAhead);
            var filter = $"[Start] >= '{from.ToString("g", CultureInfo.CurrentCulture)}' " +
                         $"AND [Start] <= '{until.ToString("g", CultureInfo.CurrentCulture)}' " +
                         $"AND [End] >= '{now.ToString("g", CultureInfo.CurrentCulture)}'";

            restricted = calendarItems.Restrict(filter);
            dynamic matchingItems = restricted;
            var count = Math.Min((int)matchingItems.Count, MaximumItemsToRead);
            var meetings = new List<Meeting>(Math.Min(count, 20));

            for (var index = 1; index <= count; index++)
            {
                object? appointment = null;
                try
                {
                    appointment = matchingItems.Item(index);
                    dynamic item = appointment;

                    if ((bool)item.AllDayEvent)
                    {
                        continue;
                    }

                    var start = Convert.ToDateTime(item.Start, CultureInfo.CurrentCulture);
                    var end = Convert.ToDateTime(item.End, CultureInfo.CurrentCulture);
                    var subject = Convert.ToString(item.Subject, CultureInfo.CurrentCulture) ?? "(Ohne Betreff)";
                    var location = Convert.ToString(item.Location, CultureInfo.CurrentCulture) ?? string.Empty;
                    var body = Convert.ToString(item.Body, CultureInfo.CurrentCulture) ?? string.Empty;
                    var outlookItemId = Convert.ToString(item.EntryID, CultureInfo.InvariantCulture)
                                        ?? $"{subject}|{start:O}";
                    // Outlook can expose multiple occurrences of one recurring series with
                    // the same master EntryID. Add the occurrence start to get a stable alarm key.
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
                catch (COMException)
                {
                    // Ignore a single item that changes while Outlook synchronizes.
                }
                catch (InvalidCastException)
                {
                    // Ignore non-appointment items in the calendar collection.
                }
                finally
                {
                    ReleaseComObject(appointment);
                }
            }

            return meetings.OrderBy(meeting => meeting.StartTime).ToArray();
        }
        catch (COMException ex)
        {
            throw new InvalidOperationException(
                "Das klassische Outlook ist nicht geöffnet oder der Kalender ist gerade nicht verfügbar. " +
                "Bitte starte Outlook und versuche es erneut.",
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

    private static object GetRunningOutlook()
    {
        var result = CLSIDFromProgID("Outlook.Application", out var classId);
        if (result != 0)
        {
            Marshal.ThrowExceptionForHR(result);
        }

        result = GetActiveObject(ref classId, IntPtr.Zero, out var activeObject);
        if (result != 0)
        {
            Marshal.ThrowExceptionForHR(result);
        }

        return activeObject;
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
