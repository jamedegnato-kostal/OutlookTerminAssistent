use chrono::{Duration, NaiveDateTime};

/// Computes the reminder time; a snooze must never fire before the configured
/// lead-time boundary.
pub fn get_reminder_at(
    meeting_start: NaiveDateTime,
    lead_time: Duration,
    meeting_entry_id: &str,
    snoozed_meeting_entry_id: Option<&str>,
    snoozed_until_local: Option<NaiveDateTime>,
    now: NaiveDateTime,
) -> NaiveDateTime {
    let standard = meeting_start - lead_time;
    let snooze_matches = snoozed_meeting_entry_id
        .is_some_and(|id| id.eq_ignore_ascii_case(meeting_entry_id));

    if !snooze_matches {
        return standard;
    }

    match snoozed_until_local {
        Some(until) if until > now => until.max(standard),
        _ => standard,
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use chrono::NaiveDate;

    fn at(hour: u32, minute: u32) -> NaiveDateTime {
        NaiveDate::from_ymd_opt(2026, 11, 30)
            .unwrap()
            .and_hms_opt(hour, minute, 0)
            .unwrap()
    }

    #[test]
    fn uses_lead_time_without_snooze() {
        assert_eq!(get_reminder_at(at(11, 0), Duration::minutes(5), "entry-1", None, None, at(10, 0)), at(10, 55));
    }

    #[test]
    fn applies_matching_snooze_case_insensitively() {
        assert_eq!(get_reminder_at(at(11, 0), Duration::minutes(5), "ENTRY-1", Some("entry-1"), Some(at(10, 58)), at(10, 0)), at(10, 58));
    }

    #[test]
    fn snooze_cannot_move_reminder_earlier() {
        assert_eq!(get_reminder_at(at(11, 0), Duration::minutes(5), "entry-1", Some("entry-1"), Some(at(10, 50)), at(10, 0)), at(10, 55));
    }

    #[test]
    fn ignores_expired_snooze() {
        assert_eq!(get_reminder_at(at(11, 0), Duration::minutes(5), "entry-1", Some("entry-1"), Some(at(9, 59)), at(10, 0)), at(10, 55));
    }

    #[test]
    fn does_not_apply_snooze_to_another_meeting() {
        assert_eq!(get_reminder_at(at(11, 0), Duration::minutes(5), "entry-2", Some("entry-1"), Some(at(10, 58)), at(10, 0)), at(10, 55));
    }
}
