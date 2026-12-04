use anyhow::{anyhow, Context, Result};
use chrono::{Datelike, Duration as ChronoDuration, Local, NaiveDate, NaiveDateTime, Timelike};
use std::{
    collections::HashSet,
    sync::mpsc::{self, Receiver, RecvTimeoutError, Sender},
    thread,
    time::Duration,
};
use windows::Win32::System::Com::{CoInitializeEx, CoUninitialize, COINIT_APARTMENTTHREADED};
use wincom::{ComObject, Variant};

use crate::{diagnostics::DiagnosticsLog, meeting::Meeting, meeting_link::extract_meeting_link};

const POLL_INTERVAL: Duration = Duration::from_secs(15);
const MAX_ITEMS_PER_SCAN: usize = 200;
const OL_FOLDER_CALENDAR: i64 = 9;
const IID_IDISPATCH: windows::core::GUID =
    windows::core::GUID::from_u128(0x0002_0400_0000_0000_C000_0000_0000_0046);

pub enum CalendarUpdate {
    Connected { meetings: Vec<Meeting>, scanned_at: NaiveDateTime },
    Failed { message: String },
}

enum CalendarCommand {
    Refresh(Vec<String>),
    Shutdown,
}

pub struct CalendarWorker {
    command_sender: Sender<CalendarCommand>,
    update_receiver: Receiver<CalendarUpdate>,
}

impl CalendarWorker {
    pub fn spawn() -> Self {
        let (command_sender, command_receiver) = mpsc::channel();
        let (update_sender, update_receiver) = mpsc::channel();
        thread::Builder::new()
            .name("Outlook COM STA".into())
            .spawn(move || worker_loop(command_receiver, update_sender))
            .expect("Outlook COM worker thread could not be created");
        Self { command_sender, update_receiver }
    }

    pub fn refresh(&self, dismissed_ids: &[String]) {
        let _ = self.command_sender.send(CalendarCommand::Refresh(dismissed_ids.to_vec()));
    }

    pub fn try_recv(&self) -> Option<CalendarUpdate> {
        self.update_receiver.try_recv().ok()
    }
}

impl Drop for CalendarWorker {
    fn drop(&mut self) {
        let _ = self.command_sender.send(CalendarCommand::Shutdown);
    }
}

struct ComApartment;

impl ComApartment {
    fn initialize() -> Result<Self> {
        unsafe {
            CoInitializeEx(None, COINIT_APARTMENTTHREADED)
                .ok()
                .context("COM could not be initialized on the Outlook worker thread")?;
        }
        Ok(Self)
    }
}

impl Drop for ComApartment {
    fn drop(&mut self) {
        unsafe { CoUninitialize() };
    }
}

fn worker_loop(commands: Receiver<CalendarCommand>, updates: Sender<CalendarUpdate>) {
    let _apartment = match ComApartment::initialize() {
        Ok(value) => value,
        Err(error) => {
            DiagnosticsLog::write("ComInitializationFailed", Some(&format!("{error:#}")));
            let _ = updates.send(CalendarUpdate::Failed {
                message: "Die Windows-COM-Schnittstelle konnte nicht initialisiert werden.".into(),
            });
            return;
        }
    };

    let mut dismissed = HashSet::<String>::new();

    loop {
        let update = match read_next_meeting(&dismissed) {
            Ok(meetings) => CalendarUpdate::Connected {
                meetings,
                scanned_at: Local::now().naive_local(),
            },
            Err(error) => {
                // COM error text is not logged because providers may include calendar data.
                DiagnosticsLog::write(
                    "CalendarPollFailed",
                    Some("Outlook COM calendar query failed."),
                );
                CalendarUpdate::Failed {
                    message: format!("{error:#}"),
                }
            }
        };
        let _ = updates.send(update);

        match commands.recv_timeout(POLL_INTERVAL) {
            Ok(CalendarCommand::Refresh(ids)) => {
                dismissed = ids.into_iter().collect();
            }
            Ok(CalendarCommand::Shutdown) | Err(RecvTimeoutError::Disconnected) => break,
            Err(RecvTimeoutError::Timeout) => {}
        }
    }
}

fn read_next_meeting(dismissed: &HashSet<String>) -> Result<Vec<Meeting>> {
    // Outlook can reject transient calls while the mailbox is synchronizing.
    // Install the filter for the full scan and restore the previous STA filter
    // when the scan completes or returns an error.
    let _message_filter = crate::outlook_com_filter::OutlookOleMessageFilterGuard::install()?;
    let now = Local::now().naive_local();
    let from = now - ChronoDuration::minutes(3);
    let until = now + ChronoDuration::hours(24);

    // Every COM object is created and consumed only on this STA thread.
    let outlook = connect_to_running_outlook()?;
    let namespace = ComObject::from_dispatch(
        outlook.invoke_method("GetNamespace", vec![Variant::from_str("MAPI")])?
            .to_idispatch()?,
        IID_IDISPATCH,
    );
    let calendar = ComObject::from_dispatch(
        namespace.invoke_method("GetDefaultFolder", vec![Variant::from_i64(OL_FOLDER_CALENDAR)])?
            .to_idispatch()?,
        IID_IDISPATCH,
    );
    let items = ComObject::from_dispatch(
        calendar.get_property("Items")?.to_idispatch()?,
        IID_IDISPATCH,
    );

    items.invoke_method("Sort", vec![
        Variant::from_str("[Start]"),
        Variant::from_bool(false),
    ]).context("The Outlook calendar could not be sorted by start time")?;
    items.set_property("IncludeRecurrences", vec![Variant::from_bool(true)])
        .context("Recurring Outlook appointments could not be enabled")?;

    // Use the active Windows user's short date/time formats. Outlook Restrict
    // interprets date literals using those same regional settings.
    let filter = format!(
        "[Start] >= '{}' AND [Start] <= '{}' AND [End] >= '{}' AND [AllDayEvent] = False",
        format_windows_datetime(from),
        format_windows_datetime(until),
        format_windows_datetime(now),
    );
    let filtered = ComObject::from_dispatch(
        items.invoke_method("Restrict", vec![Variant::from_str(filter)])?.to_idispatch()?,
        IID_IDISPATCH,
    );

    let mut next = filtered.invoke_method("GetFirst", vec![]).ok();
    for index in 0..MAX_ITEMS_PER_SCAN {
        let Some(appointment_variant) = next else { break };
        let appointment = ComObject::from_dispatch(appointment_variant.to_idispatch()?, IID_IDISPATCH);

        let start = ole_date_to_naive(appointment.get_property("Start")?.to_f64()?)?;
        let end = ole_date_to_naive(appointment.get_property("End")?.to_f64()?)?;
        let all_day = appointment.get_property("AllDayEvent")
            .and_then(|value| value.to_bool()).unwrap_or(false);

        if all_day || end < now || start < from || start > until {
            next = filtered.invoke_method("GetNext", vec![]).ok();
            continue;
        }

        let outlook_item_id = read_string(&appointment, "EntryID")
            .filter(|value| !value.trim().is_empty())
            .or_else(|| read_string(&appointment, "GlobalAppointmentID").filter(|value| !value.trim().is_empty()));

        let Some(outlook_item_id) = outlook_item_id else {
            DiagnosticsLog::write("CalendarItemIdentityMissing", Some(&format!("Index={}", index + 1)));
            next = filtered.invoke_method("GetNext", vec![]).ok();
            continue;
        };

        let entry_id = format!("{}|{}", outlook_item_id, dotnet_datetime_ticks(start));
        if dismissed.iter().any(|id| id.eq_ignore_ascii_case(&entry_id)) {
            next = filtered.invoke_method("GetNext", vec![]).ok();
            continue;
        }

        // Only materialize the candidate meeting. Do not copy entire calendar
        // collections or log its private content.
        let subject = read_string(&appointment, "Subject")
            .filter(|s| !s.trim().is_empty())
            .unwrap_or_else(|| "Besprechung ohne Betreff".into());
        let location = read_string(&appointment, "Location").unwrap_or_default();
        let body = read_string(&appointment, "Body").unwrap_or_default();
        return Ok(vec![Meeting {
            entry_id,
            outlook_item_id,
            subject,
            start_time: start,
            end_time: end,
            location,
            join_url: extract_meeting_link(&body),
        }]);
    }

    DiagnosticsLog::write("CalendarScanCompleted", Some(&format!("MaximumItems={MAX_ITEMS_PER_SCAN}")));
    Ok(Vec::new())
}


/// Match the C# DateTime.Ticks identifier format so dismissed appointments and
/// snoozes saved by the previous application version remain valid after migration.
fn dotnet_datetime_ticks(value: NaiveDateTime) -> i64 {
    const UNIX_EPOCH_DOTNET_TICKS: i64 = 621_355_968_000_000_000;
    let unix_nanos = value
        .and_utc()
        .timestamp_nanos_opt()
        .unwrap_or_else(|| value.and_utc().timestamp().saturating_mul(1_000_000_000));
    UNIX_EPOCH_DOTNET_TICKS.saturating_add(unix_nanos / 100)
}

fn connect_to_running_outlook() -> Result<ComObject> {
    let mut last_error = None;
    for _ in 0..32 {
        match ComObject::new_from_active("Outlook.Application") {
            Ok(application) => return Ok(application),
            Err(error) => {
                last_error = Some(error);
                thread::sleep(Duration::from_millis(250));
            }
        }
    }

    Err(anyhow!(
        "Klassisches Outlook ist nicht geöffnet oder stellt keine aktive COM-Instanz bereit. {}",
        last_error.map(|e| format!("COM error: {e}")).unwrap_or_default()
    ))
}

fn read_string(object: &ComObject, property: &str) -> Option<String> {
    object.get_property(property).ok()?.to_string().ok()
}

fn ole_date_to_naive(value: f64) -> Result<NaiveDateTime> {
    if !value.is_finite() || !(-657_434.0..=2_958_465.0).contains(&value) {
        return Err(anyhow!("Outlook returned an invalid OLE Automation date."));
    }
    let epoch = NaiveDate::from_ymd_opt(1899, 12, 30)
        .and_then(|date| date.and_hms_opt(0, 0, 0))
        .context("The OLE Automation date epoch could not be created")?;
    epoch.checked_add_signed(ChronoDuration::milliseconds((value * 86_400_000.0).round() as i64))
        .context("Outlook returned a date outside the supported range")
}

#[repr(C)]
struct SystemTime {
    year: u16,
    month: u16,
    day_of_week: u16,
    day: u16,
    hour: u16,
    minute: u16,
    second: u16,
    milliseconds: u16,
}

#[link(name = "kernel32")]
extern "system" {
    fn GetDateFormatEx(
        locale_name: *const u16, flags: u32, date: *const SystemTime,
        format: *const u16, output: *mut u16, output_chars: i32,
        calendar: *const u16,
    ) -> i32;
    fn GetTimeFormatEx(
        locale_name: *const u16, flags: u32, time: *const SystemTime,
        format: *const u16, output: *mut u16, output_chars: i32,
    ) -> i32;
}

fn format_windows_datetime(value: NaiveDateTime) -> String {
    let system_time = SystemTime {
        year: value.year() as u16,
        month: value.month() as u16,
        day_of_week: 0,
        day: value.day() as u16,
        hour: value.hour() as u16,
        minute: value.minute() as u16,
        second: 0,
        milliseconds: 0,
    };
    let mut date = [0u16; 64];
    let mut time = [0u16; 64];

    // NULL locale and format use the current user's Windows locale and short formats.
    let date_len = unsafe {
        GetDateFormatEx(std::ptr::null(), 0, &system_time, std::ptr::null(),
            date.as_mut_ptr(), date.len() as i32, std::ptr::null())
    };
    const TIME_NOSECONDS: u32 = 0x0000_0002;
    let time_len = unsafe {
        GetTimeFormatEx(std::ptr::null(), TIME_NOSECONDS, &system_time, std::ptr::null(),
            time.as_mut_ptr(), time.len() as i32)
    };

    if date_len <= 1 || time_len <= 1 {
        return value.format("%d.%m.%Y %H:%M").to_string();
    }
    let date_text = String::from_utf16_lossy(&date[..(date_len - 1) as usize]);
    let time_text = String::from_utf16_lossy(&time[..(time_len - 1) as usize]);
    format!("{date_text} {time_text}")
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn preserves_legacy_dotnet_datetime_ticks() {
        let start = NaiveDate::from_ymd_opt(2026, 12, 4)
            .unwrap()
            .and_hms_nano_opt(12, 34, 56, 789_000_000)
            .unwrap();
        assert_eq!(
            dotnet_datetime_ticks(start),
            639_319_844_967_890_000
        );
    }

    #[test]
    fn converts_ole_automation_dates() {
        let value = ole_date_to_naive(46_000.0).unwrap();
        assert_eq!(value, NaiveDate::from_ymd_opt(2025, 12, 9).unwrap().and_hms_opt(0, 0, 0).unwrap());
    }

    #[test]
    fn rejects_invalid_ole_dates() {
        assert!(ole_date_to_naive(f64::NAN).is_err());
        assert!(ole_date_to_naive(4_000_000.0).is_err());
    }
}
