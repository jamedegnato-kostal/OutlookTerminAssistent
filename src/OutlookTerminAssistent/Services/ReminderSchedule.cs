namespace OutlookTerminAssistent.Services;

internal static class ReminderSchedule
{
    public static DateTime GetReminderAt(
        DateTime meetingStart,
        TimeSpan leadTime,
        string meetingEntryId,
        string? snoozedMeetingEntryId,
        DateTime? snoozedUntilLocal,
        DateTime now)
    {
        var standardReminderAt = meetingStart - leadTime;

        if (!string.Equals(
                meetingEntryId,
                snoozedMeetingEntryId,
                StringComparison.OrdinalIgnoreCase) ||
            snoozedUntilLocal is not DateTime snoozedUntil ||
            snoozedUntil <= now)
        {
            return standardReminderAt;
        }

        // A snooze may postpone the original reminder, but must never cause it
        // to fire earlier than the configured lead time.
        return snoozedUntil > standardReminderAt
            ? snoozedUntil
            : standardReminderAt;
    }
}
