namespace OutlookTerminAssistent.Services;

internal static class OutlookItemIdentity
{
    public static string? Resolve(
        string? entryId,
        string? globalAppointmentId,
        long startTicks)
    {
        if (!string.IsNullOrWhiteSpace(entryId))
        {
            return entryId;
        }

        if (!string.IsNullOrWhiteSpace(globalAppointmentId))
        {
            // A recurring series can share its global appointment ID across
            // occurrences. Include the occurrence start to keep them distinct.
            return $"{globalAppointmentId}|{startTicks}";
        }

        return null;
    }
}
