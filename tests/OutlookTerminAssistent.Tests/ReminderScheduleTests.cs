using OutlookTerminAssistent.Services;
using Xunit;

namespace OutlookTerminAssistent.Tests;

public sealed class ReminderScheduleTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 10, 0, 0, DateTimeKind.Unspecified);
    private static readonly DateTime MeetingStart = new(2026, 11, 30, 11, 0, 0, DateTimeKind.Unspecified);
    private static readonly TimeSpan LeadTime = TimeSpan.FromMinutes(5);

    [Fact]
    public void UsesConfiguredLeadTimeWhenNoSnoozeExists()
    {
        var result = ReminderSchedule.GetReminderAt(
            MeetingStart, LeadTime, "entry-1", null, null, Now);

        Assert.Equal(new DateTime(2026, 11, 30, 10, 55, 0), result);
    }

    [Fact]
    public void AppliesLaterSnoozeToMatchingMeeting()
    {
        var snoozedUntil = new DateTime(2026, 11, 30, 10, 58, 0);

        var result = ReminderSchedule.GetReminderAt(
            MeetingStart, LeadTime, "entry-1", "entry-1", snoozedUntil, Now);

        Assert.Equal(snoozedUntil, result);
    }

    [Fact]
    public void DoesNotMoveReminderEarlierThanConfiguredLeadTime()
    {
        var snoozedUntil = new DateTime(2026, 11, 30, 10, 50, 0);

        var result = ReminderSchedule.GetReminderAt(
            MeetingStart, LeadTime, "entry-1", "entry-1", snoozedUntil, Now);

        Assert.Equal(new DateTime(2026, 11, 30, 10, 55, 0), result);
    }

    [Fact]
    public void IgnoresExpiredSnooze()
    {
        var expiredSnooze = new DateTime(2026, 11, 30, 9, 59, 0);

        var result = ReminderSchedule.GetReminderAt(
            MeetingStart, LeadTime, "entry-1", "entry-1", expiredSnooze, Now);

        Assert.Equal(new DateTime(2026, 11, 30, 10, 55, 0), result);
    }

    [Fact]
    public void DoesNotApplySnoozeToDifferentMeeting()
    {
        var snoozedUntil = new DateTime(2026, 11, 30, 10, 58, 0);

        var result = ReminderSchedule.GetReminderAt(
            MeetingStart, LeadTime, "entry-2", "entry-1", snoozedUntil, Now);

        Assert.Equal(new DateTime(2026, 11, 30, 10, 55, 0), result);
    }
}
