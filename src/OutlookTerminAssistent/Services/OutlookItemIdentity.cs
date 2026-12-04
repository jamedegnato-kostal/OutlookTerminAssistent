namespace OutlookTerminAssistent.Services;

internal static class OutlookItemIdentity
{
    public static string? Resolve(string? entryId, string? globalAppointmentId)
    {
        if (!string.IsNullOrWhiteSpace(entryId))
        {
            return entryId;
        }

        return string.IsNullOrWhiteSpace(globalAppointmentId)
            ? null
            : globalAppointmentId;
    }
}
