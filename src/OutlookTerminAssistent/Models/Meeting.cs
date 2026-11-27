namespace OutlookTerminAssistent.Models;

public sealed record Meeting(
    string EntryId,
    string OutlookItemId,
    string Subject,
    DateTime StartTime,
    DateTime EndTime,
    string Location,
    string? JoinUrl);
