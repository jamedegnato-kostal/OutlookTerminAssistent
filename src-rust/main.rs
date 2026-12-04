#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

#[cfg(windows)]
fn main() -> eframe::Result<()> {
    use eframe::egui;

    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default()
            .with_title("Outlook Termin Assistent")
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
