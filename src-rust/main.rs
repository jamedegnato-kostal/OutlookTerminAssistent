#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

#[cfg(windows)]
use windows::{
    core::PCWSTR,
    Win32::{
        Foundation::{CloseHandle, GetLastError, HANDLE, ERROR_ALREADY_EXISTS},
        System::Threading::CreateMutexW,
    },
};

#[cfg(windows)]
struct SingleInstanceGuard(HANDLE);

#[cfg(windows)]
impl SingleInstanceGuard {
    fn acquire() -> Option<Self> {
        let name: Vec<u16> = "Local\\OutlookTerminAssistent"
            .encode_utf16()
            .chain(std::iter::once(0))
            .collect();

        let handle = unsafe { CreateMutexW(None, false, PCWSTR(name.as_ptr())) }.ok()?;
        if unsafe { GetLastError() } == ERROR_ALREADY_EXISTS {
            unsafe {
                let _ = CloseHandle(handle);
            }
            return None;
        }

        Some(Self(handle))
    }
}

#[cfg(windows)]
impl Drop for SingleInstanceGuard {
    fn drop(&mut self) {
        unsafe {
            let _ = CloseHandle(self.0);
        }
    }
}

#[cfg(windows)]
fn main() -> eframe::Result<()> {
    use eframe::egui;

    let Some(_instance_guard) = SingleInstanceGuard::acquire() else {
        return Ok(());
    };

    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default()
            .with_title("Outlook Termin Assistent")
            .with_app_id("KOSTAL.OutlookTerminAssistent")
            .with_inner_size([1080.0, 720.0])
            .with_min_inner_size([860.0, 600.0]),
        ..Default::default()
    };

    eframe::run_native(
        "Outlook Termin Assistent",
        options,
        Box::new(|creation_context| {
            Ok(Box::new(outlook_termin_assistent::app::AssistantApp::new(
                creation_context,
            )))
        }),
    )
}

#[cfg(not(windows))]
fn main() {
    eprintln!("Outlook Termin Assistent currently supports Windows 10/11 x64 only.");
}
