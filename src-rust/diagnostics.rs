use chrono::Local;
use std::{
    fs::{self, OpenOptions},
    io::Write,
    path::PathBuf,
    sync::Mutex,
};

const MAX_LOG_BYTES: u64 = 512 * 1024;
static LOG_LOCK: Mutex<()> = Mutex::new(());

pub struct DiagnosticsLog;

impl DiagnosticsLog {
    pub fn path() -> PathBuf {
        std::env::var_os("LOCALAPPDATA")
            .map(PathBuf::from)
            .unwrap_or_else(std::env::temp_dir)
            .join("OutlookTerminAssistent")
            .join("logs")
            .join("application.log")
    }

    /// Keep diagnostic detail technical. Never pass meeting content or URLs.
    pub fn write(category: &str, detail: Option<&str>) {
        let Ok(_guard) = LOG_LOCK.lock() else { return };
        let path = Self::path();
        let Some(directory) = path.parent() else { return };
        if fs::create_dir_all(directory).is_err() { return; }

        if fs::metadata(&path).is_ok_and(|metadata| metadata.len() >= MAX_LOG_BYTES) {
            let backup = path.with_extension("log.1");
            let _ = fs::remove_file(&backup);
            let _ = fs::rename(&path, backup);
        }

        let suffix = detail.filter(|s| !s.trim().is_empty())
            .map(|s| format!(" {s}"))
            .unwrap_or_default();
        let line = format!("{} [{category}]{suffix}\n", Local::now().to_rfc3339());
        if let Ok(mut file) = OpenOptions::new().create(true).append(true).open(path) {
            let _ = file.write_all(line.as_bytes());
        }
    }
}
