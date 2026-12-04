use directories::BaseDirs;
use serde::{Deserialize, Serialize};
use std::{fs, io::Write, path::PathBuf};
use tempfile::NamedTempFile;

use crate::diagnostics::DiagnosticsLog;

const MAX_DISMISSED_IDS: usize = 256;
const VALID_LEAD_TIMES: [u32; 6] = [60, 120, 300, 600, 900, 1800];

#[derive(Clone, Debug, Serialize, Deserialize)]
#[serde(default)]
pub struct AppSettings {
    #[serde(rename = "RunInBackground")]
    pub run_in_background: bool,
    #[serde(rename = "StartWithWindows")]
    pub start_with_windows: bool,
    #[serde(rename = "ReminderLeadTimeSeconds")]
    pub reminder_lead_time_seconds: u32,
    #[serde(rename = "DismissedMeetingIds")]
    pub dismissed_meeting_ids: Vec<String>,
    #[serde(rename = "SnoozedMeetingEntryId")]
    pub snoozed_meeting_entry_id: Option<String>,
    #[serde(rename = "SnoozedUntilLocal")]
    pub snoozed_until_local: Option<String>,
}

impl Default for AppSettings {
    fn default() -> Self {
        Self {
            run_in_background: false,
            start_with_windows: false,
            reminder_lead_time_seconds: 60,
            dismissed_meeting_ids: Vec::new(),
            snoozed_meeting_entry_id: None,
            snoozed_until_local: None,
        }
    }
}

pub struct SettingsStore;

impl SettingsStore {
    pub fn path() -> PathBuf {
        let root = BaseDirs::new()
            .map(|dirs| dirs.data_local_dir().to_path_buf())
            .or_else(|| std::env::var_os("LOCALAPPDATA").map(PathBuf::from))
            .unwrap_or_else(std::env::temp_dir);

        root.join("OutlookTerminAssistent").join("settings.json")
    }

    pub fn load() -> AppSettings {
        let path = Self::path();
        if !path.exists() {
            return AppSettings::default();
        }

        let parsed = fs::read_to_string(&path)
            .map_err(anyhow::Error::from)
            .and_then(|content| {
                serde_json::from_str::<AppSettings>(&content).map_err(anyhow::Error::from)
            });

        match parsed {
            Ok(mut settings) => {
                Self::normalize(&mut settings);
                settings
            }
            Err(error) => {
                DiagnosticsLog::write("SettingsLoadFailed", Some(&format!("{error:#}")));
                let backup = path.with_file_name(format!(
                    "settings.invalid-{}.json",
                    chrono::Local::now().format("%Y%m%d-%H%M%S")
                ));
                let _ = fs::rename(&path, backup);
                AppSettings::default()
            }
        }
    }

    pub fn save(settings: &AppSettings) -> anyhow::Result<()> {
        let mut normalized = settings.clone();
        Self::normalize(&mut normalized);

        let path = Self::path();
        let directory = path
            .parent()
            .ok_or_else(|| anyhow::anyhow!("The settings directory could not be determined."))?;
        fs::create_dir_all(directory)?;

        let mut temporary = NamedTempFile::new_in(directory)?;
        serde_json::to_writer_pretty(temporary.as_file_mut(), &normalized)?;
        temporary.write_all(b"\n")?;
        temporary.as_file().sync_all()?;
        temporary
            .persist(&path)
            .map_err(|error| anyhow::Error::from(error.error))?;

        Ok(())
    }

    #[cfg(windows)]
    pub fn set_start_with_windows(enabled: bool) -> anyhow::Result<()> {
        use winreg::{enums::HKEY_CURRENT_USER, RegKey};

        const RUN_KEY: &str = r"Software\Microsoft\Windows\CurrentVersion\Run";
        const VALUE_NAME: &str = "OutlookTerminAssistent";

        let current_user = RegKey::predef(HKEY_CURRENT_USER);
        let (key, _) = current_user.create_subkey(RUN_KEY)?;

        if enabled {
            let executable = std::env::current_exe()?;
            let command = format!("\"{}\"", executable.display());
            key.set_value(VALUE_NAME, &command)?;
        } else {
            match key.delete_value(VALUE_NAME) {
                Ok(()) => {}
                Err(error) if error.kind() == std::io::ErrorKind::NotFound => {}
                Err(error) => return Err(error.into()),
            }
        }

        Ok(())
    }

    pub fn normalize(settings: &mut AppSettings) {
        if !VALID_LEAD_TIMES.contains(&settings.reminder_lead_time_seconds) {
            settings.reminder_lead_time_seconds = 60;
        }

        let mut unique = Vec::<String>::new();
        for id in settings.dismissed_meeting_ids.drain(..) {
            if id.trim().is_empty()
                || unique.iter().any(|existing| existing.eq_ignore_ascii_case(&id))
            {
                continue;
            }
            unique.push(id);
        }

        settings.dismissed_meeting_ids = unique
            .into_iter()
            .rev()
            .take(MAX_DISMISSED_IDS)
            .collect::<Vec<_>>()
            .into_iter()
            .rev()
            .collect();

        if settings
            .snoozed_meeting_entry_id
            .as_deref()
            .is_none_or(str::is_empty)
        {
            settings.snoozed_meeting_entry_id = None;
            settings.snoozed_until_local = None;
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn resets_invalid_lead_time() {
        let mut settings = AppSettings {
            reminder_lead_time_seconds: 17,
            ..AppSettings::default()
        };
        SettingsStore::normalize(&mut settings);
        assert_eq!(settings.reminder_lead_time_seconds, 60);
    }

    #[test]
    fn de_duplicates_and_caps_dismissed_ids() {
        let mut settings = AppSettings {
            dismissed_meeting_ids: (0..300)
                .map(|index| format!("id-{index}"))
                .chain(["ID-299".to_owned(), " ".to_owned()])
                .collect(),
            ..AppSettings::default()
        };
        SettingsStore::normalize(&mut settings);
        assert_eq!(settings.dismissed_meeting_ids.len(), MAX_DISMISSED_IDS);
        assert_eq!(settings.dismissed_meeting_ids.last().unwrap(), "id-299");
    }

    #[test]
    fn clears_incomplete_snooze_state() {
        let mut settings = AppSettings {
            snoozed_meeting_entry_id: None,
            snoozed_until_local: Some("2026-11-30T10:58:00".to_owned()),
            ..AppSettings::default()
        };
        SettingsStore::normalize(&mut settings);
        assert!(settings.snoozed_until_local.is_none());
    }
}
