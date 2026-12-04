use chrono::{Duration as ChronoDuration, Local, NaiveDateTime};
use eframe::egui;
use std::{sync::{atomic::{AtomicBool, Ordering}, Arc, Mutex}, time::Duration};

use crate::{
    branding,
    diagnostics::DiagnosticsLog,
    meeting::Meeting,
    meeting_link::extract_meeting_link,
    hotkey::{EmergencyHotkey, HotkeyEvent},
    outlook::{CalendarUpdate, CalendarWorker},
    reminder::get_reminder_at,
    settings::{AppSettings, SettingsStore},
};

#[derive(Clone, Copy)]
enum OverlayAction {
    JoinMeeting,
    Snooze(i64),
    Dismiss,
    EmergencyExit,
}

pub struct AssistantApp {
    worker: CalendarWorker,
    settings: AppSettings,
    next_meeting: Option<Meeting>,
    alarm_meeting: Option<Meeting>,
    reminder_at: Option<NaiveDateTime>,
    alarm_active: bool,
    status: String,
    detail: String,
    last_save_error: bool,
    hotkey: EmergencyHotkey,
    hotkey_requested: bool,
    overlay_action: Arc<Mutex<Option<OverlayAction>>>,
    tray_icon: Option<tray_icon::TrayIcon>,
    tray_clicked: Arc<AtomicBool>,
    initial_hide_pending: bool,
    exit_requested: bool,
    overlay_viewports: Vec<egui::ViewportId>,
    alarm_sound: crate::alarm_sound::AlarmSound,
    last_focus_retry: Option<std::time::Instant>,
    kostal_logo: egui::TextureHandle,
}

impl AssistantApp {
    pub fn new(creation_context: &eframe::CreationContext<'_>) -> Self {
        apply_theme(&creation_context.egui_ctx);
        let logo_rgba = image::load_from_memory(include_bytes!("assets/kostal-logo.png"))
            .expect("Embedded KOSTAL logo must be a valid PNG")
            .to_rgba8();
        let logo_size = [logo_rgba.width() as usize, logo_rgba.height() as usize];
        let logo_image =
            egui::ColorImage::from_rgba_unmultiplied(logo_size, logo_rgba.as_raw());
        let kostal_logo = creation_context.egui_ctx.load_texture(
            "kostal-logo",
            logo_image,
            egui::TextureOptions::LINEAR,
        );

        let settings = SettingsStore::load();
        let worker = CalendarWorker::spawn();
        worker.refresh(&settings.dismissed_meeting_ids, None);
        let initial_hide_pending = settings.run_in_background;

        Self {
            worker,
            settings,
            next_meeting: None,
            alarm_meeting: None,
            reminder_at: None,
            alarm_active: false,
            status: "Warte auf Outlook-Verbindung".to_owned(),
            detail: "Der Standardkalender wird im Hintergrund geprüft.".to_owned(),
            last_save_error: false,
            hotkey: EmergencyHotkey::spawn(),
            hotkey_requested: false,
            overlay_action: Arc::new(Mutex::new(None)),
            tray_icon: None,
            tray_clicked: Arc::new(AtomicBool::new(false)),
            initial_hide_pending,
            exit_requested: false,
            overlay_viewports: Vec::new(),
            alarm_sound: crate::alarm_sound::AlarmSound::spawn(),
            last_focus_retry: None,
            kostal_logo,
        }
    }

    fn ensure_tray_icon(&mut self, context: &egui::Context) {
        if self.tray_icon.is_some() {
            return;
        }

        let icon = match tray_icon::Icon::from_rgba(create_tray_icon_rgba(), 32, 32) {
            Ok(icon) => icon,
            Err(error) => {
                DiagnosticsLog::write(
                    "TrayIconCreationFailed",
                    Some(&format!("Tray icon bitmap creation failed: {error}")),
                );
                return;
            }
        };

        let repaint_context = context.clone();
        let clicked = Arc::clone(&self.tray_clicked);
        tray_icon::TrayIconEvent::set_event_handler(Some(move |event| {
            use tray_icon::{MouseButton, MouseButtonState, TrayIconEvent};

            let open_window = matches!(
                event,
                TrayIconEvent::Click {
                    button: MouseButton::Left,
                    button_state: MouseButtonState::Up,
                    ..
                } | TrayIconEvent::DoubleClick {
                    button: MouseButton::Left,
                    ..
                }
            );

            if open_window {
                clicked.store(true, Ordering::Release);
                repaint_context.request_repaint();
            }
        }));

        use tray_icon::menu::{Menu, MenuItem, PredefinedMenuItem};
        let show_item = MenuItem::with_id("show-window", "Fenster anzeigen", true, None);
        let background_item = MenuItem::with_id(
            "toggle-background",
            "Hintergrundbetrieb umschalten",
            true,
            None,
        );
        let exit_item = MenuItem::with_id("exit-app", "Beenden", true, None);
        let separator = PredefinedMenuItem::separator();
        let menu = match Menu::with_items(&[
            &show_item,
            &background_item,
            &separator,
            &exit_item,
        ]) {
            Ok(menu) => menu,
            Err(error) => {
                DiagnosticsLog::write(
                    "TrayMenuCreationFailed",
                    Some(&format!("Notification-area menu could not be created: {error}")),
                );
                return;
            }
        };

        match tray_icon::TrayIconBuilder::new()
            .with_tooltip("Outlook Termin Assistent")
            .with_icon(icon)
            .with_menu(Box::new(menu))
            .with_menu_on_left_click(false)
            .build()
        {
            Ok(icon) => self.tray_icon = Some(icon),
            Err(error) => DiagnosticsLog::write(
                "TrayIconCreationFailed",
                Some(&format!("Windows notification-area icon could not be created: {error}")),
            ),
        }
    }

    fn process_tray_events(&mut self, context: &egui::Context) {
        let mut restore_window = self.tray_clicked.swap(false, Ordering::AcqRel);

        while let Ok(event) = tray_icon::menu::MenuEvent::receiver().try_recv() {
            match event.id.as_ref() {
                "show-window" => restore_window = true,
                "toggle-background" => {
                    self.settings.run_in_background = !self.settings.run_in_background;
                    self.save_settings();
                    if self.settings.run_in_background && !self.alarm_active {
                        self.hide_to_tray(context);
                    } else {
                        restore_window = true;
                    }
                }
                "exit-app" => self.request_exit(context),
                _ => {}
            }
        }

        if restore_window {
            context.send_viewport_cmd(egui::ViewportCommand::Visible(true));
            context.send_viewport_cmd(egui::ViewportCommand::Focus);
        }
    }

    fn hide_to_tray(&mut self, context: &egui::Context) {
        if self.alarm_active {
            return;
        }
        context.send_viewport_cmd(egui::ViewportCommand::Visible(false));
    }

    fn request_exit(&mut self, context: &egui::Context) {
        self.exit_requested = true;
        self.alarm_active = false;
        self.alarm_meeting = None;
        self.set_hotkey_active(false);
        self.hide_alarm_viewports(context);
        context.send_viewport_cmd(egui::ViewportCommand::Close);
    }

    fn save_settings(&mut self) {
        match SettingsStore::save(&self.settings) {
            Ok(()) => self.last_save_error = false,
            Err(error) => {
                self.last_save_error = true;
                DiagnosticsLog::write(
                    "SettingsSaveFailed",
                    Some(&format!("Settings write failed: {error:#}")),
                );
                self.detail =
                    "Einstellungen konnten nicht gespeichert werden. Diagnoseprotokoll prüfen."
                        .to_owned();
            }
        }
    }

    fn preferred_outlook_item_id(&self) -> Option<String> {
        let is_pending = |meeting: &&Meeting| {
            !meeting.is_test()
                && !self
                    .settings
                    .dismissed_meeting_ids
                    .iter()
                    .any(|id| id.eq_ignore_ascii_case(&meeting.entry_id))
        };

        self.alarm_meeting
            .iter()
            .chain(self.next_meeting.iter())
            .filter(is_pending)
            .map(|meeting| meeting.outlook_item_id.clone())
            .next()
    }

    fn refresh_calendar(&mut self) {
        let preferred = self.preferred_outlook_item_id();
        self.worker
            .refresh(&self.settings.dismissed_meeting_ids, preferred.as_deref());
        self.detail = "Kalenderaktualisierung wurde angefordert.".to_owned();
    }

    fn accept_calendar_update(&mut self, update: CalendarUpdate) {
        match update {
            CalendarUpdate::Connected {
                meetings,
                scanned_at,
            } => {
                self.status = "Verbunden · automatische Prüfung aktiv".to_owned();
                self.detail = format!(
                    "Kalender zuletzt geprüft: {}",
                    scanned_at.format("%d.%m.%Y · %H:%M:%S")
                );

                // Keep the active Outlook item refreshed even when an earlier
                // appointment becomes the next pending candidate.
                if let Some(active) = self
                    .alarm_meeting
                    .as_mut()
                    .filter(|meeting| !meeting.is_test())
                {
                    if let Some(updated) = meetings.iter().find(|meeting| {
                        meeting
                            .outlook_item_id
                            .eq_ignore_ascii_case(&active.outlook_item_id)
                    }) {
                        *active = updated.clone();
                    }
                }

                self.next_meeting = meetings.first().cloned();
                self.schedule_next_meeting(Local::now().naive_local());

                let preferred = self.preferred_outlook_item_id();
                self.worker.update_scan_state(
                    &self.settings.dismissed_meeting_ids,
                    preferred.as_deref(),
                );
            }
            CalendarUpdate::Failed { message } => {
                self.status = "Kalenderzugriff nicht möglich".to_owned();
                self.detail = message;
                self.next_meeting = None;
                self.reminder_at = None;
                DiagnosticsLog::write(
                    "CalendarUnavailable",
                    Some("The Outlook calendar query did not complete successfully."),
                );
            }
        }
    }

    fn schedule_next_meeting(&mut self, now: NaiveDateTime) {
        let Some(meeting) = self.next_meeting.as_ref() else {
            self.reminder_at = None;
            return;
        };

        let snoozed_until = self
            .settings
            .snoozed_until_local
            .as_deref()
            .and_then(parse_local_datetime);

        self.reminder_at = Some(get_reminder_at(
            meeting.start_time,
            ChronoDuration::seconds(self.settings.reminder_lead_time_seconds as i64),
            &meeting.entry_id,
            self.settings.snoozed_meeting_entry_id.as_deref(),
            snoozed_until,
            now,
        ));
    }

    fn hide_alarm_viewports(&mut self, context: &egui::Context) {
        for viewport_id in self.overlay_viewports.drain(..) {
            context.send_viewport_cmd_to(viewport_id, egui::ViewportCommand::Visible(false));
        }
    }

    fn set_hotkey_active(&mut self, active: bool) {
        if self.hotkey_requested != active {
            self.hotkey_requested = active;
            self.hotkey.set_active(active);
        }
        self.alarm_sound.set_active(active);
    }

    fn handle_pending_actions(&mut self) {
        while let Some(event) = self.hotkey.try_recv() {
            match event {
                HotkeyEvent::EmergencyExit => {
                    self.dismiss_alarm();
                    self.detail = "Notausstieg verwendet – der aktuelle Alarm wurde beendet.".to_owned();
                }
                HotkeyEvent::RegistrationChanged(registered) => {
                    if self.alarm_active && !registered {
                        self.detail =
                            "Ctrl + Shift + T ist belegt. Der Notausstieg im Alarmfenster bleibt verfügbar."
                                .to_owned();
                    }
                }
            }
        }

        let action = self
            .overlay_action
            .lock()
            .ok()
            .and_then(|mut pending| pending.take());

        match action {
            Some(OverlayAction::JoinMeeting) => self.join_meeting(),
            Some(OverlayAction::Snooze(minutes)) => self.snooze_alarm(minutes),
            Some(OverlayAction::Dismiss) => self.dismiss_alarm(),
            Some(OverlayAction::EmergencyExit) => {
                self.dismiss_alarm();
                self.detail = "Notausstieg verwendet – der aktuelle Alarm wurde beendet.".to_owned();
            }
            None => {}
        }
    }

    fn check_reminder(&mut self) {
        if self.alarm_active {
            return;
        }

        let now = Local::now().naive_local();
        if self.reminder_at.is_some_and(|reminder_at| reminder_at <= now) {
            if let Some(meeting) = self.next_meeting.clone() {
                self.alarm_meeting = Some(meeting);
                self.alarm_active = true;
                self.reminder_at = None;
                self.set_hotkey_active(true);
                self.detail = "Eine Besprechung benötigt jetzt Ihre Aufmerksamkeit.".to_owned();
            }
        }
    }

    fn start_test_alarm(&mut self) {
        let now = Local::now().naive_local();
        let test_id = format!("test-{}", now.and_utc().timestamp_nanos_opt().unwrap_or_default());

        self.alarm_meeting = Some(Meeting {
            entry_id: test_id.clone(),
            outlook_item_id: test_id,
            subject: "TEST – Aufmerksamkeit prüfen".to_owned(),
            start_time: now + ChronoDuration::seconds(35),
            end_time: now + ChronoDuration::minutes(15),
            location: "Mehrmonitor-Test".to_owned(),
            join_url: None,
        });
        self.alarm_active = true;
        self.set_hotkey_active(true);
        self.detail = "Testalarm gestartet.".to_owned();
    }

    fn dismiss_alarm(&mut self) {
        if let Some(meeting) = self.alarm_meeting.take() {
            if !meeting.is_test() {
                self.settings.dismissed_meeting_ids.push(meeting.entry_id.clone());
                SettingsStore::normalize(&mut self.settings);

                if self
                    .settings
                    .snoozed_meeting_entry_id
                    .as_deref()
                    .is_some_and(|id| id.eq_ignore_ascii_case(&meeting.entry_id))
                {
                    self.settings.snoozed_meeting_entry_id = None;
                    self.settings.snoozed_until_local = None;
                }

                self.save_settings();
                self.refresh_calendar();
            }
        }

        self.alarm_active = false;
        self.set_hotkey_active(false);
        self.detail = "Termin-Erinnerung bestätigt.".to_owned();
    }

    fn snooze_alarm(&mut self, minutes: i64) {
        let until = Local::now().naive_local() + ChronoDuration::minutes(minutes);

        if let Some(meeting) = self.alarm_meeting.take() {
            if !meeting.is_test() {
                self.settings.snoozed_meeting_entry_id = Some(meeting.entry_id);
                self.settings.snoozed_until_local =
                    Some(until.format("%Y-%m-%dT%H:%M:%S").to_string());
                self.save_settings();
                self.reminder_at = Some(until);
            }
        }

        self.alarm_active = false;
        self.set_hotkey_active(false);
        self.detail = format!("Erinnerung um {minutes} Minute(n) verschoben.");
    }

    fn join_meeting(&mut self) {
        let Some(url) = self
            .alarm_meeting
            .as_ref()
            .and_then(|meeting| meeting.join_url.clone())
        else {
            return;
        };

        if extract_meeting_link(&url).as_deref() != Some(url.as_str()) {
            self.detail = "Der Meeting-Link wurde aus Sicherheitsgründen abgelehnt.".to_owned();
            return;
        }

        match open::that(&url) {
            Ok(()) => self.dismiss_alarm(),
            Err(error) => {
                self.detail =
                    "Der Meeting-Link konnte nicht im Standardbrowser geöffnet werden.".to_owned();
                DiagnosticsLog::write(
                    "MeetingLinkOpenFailed",
                    Some(&format!("Default browser launch failed: {error}")),
                );
            }
        }
    }
}

impl eframe::App for AssistantApp {
    fn logic(&mut self, context: &egui::Context, _frame: &mut eframe::Frame) {
        let alarm_was_active = self.alarm_active;
        self.handle_pending_actions();
        while let Some(update) = self.worker.try_recv() {
            self.accept_calendar_update(update);
        }

        self.check_reminder();

        if self.alarm_active {
            let retry_focus = self
                .last_focus_retry
                .is_none_or(|last| last.elapsed() >= Duration::from_secs(2));
            if retry_focus {
                for viewport_id in &self.overlay_viewports {
                    context.send_viewport_cmd_to(*viewport_id, egui::ViewportCommand::Focus);
                }
                self.last_focus_retry = Some(std::time::Instant::now());
            }
        } else {
            self.last_focus_retry = None;
        }

        if !alarm_was_active && self.alarm_active {
            context.send_viewport_cmd(egui::ViewportCommand::Visible(true));
            context.send_viewport_cmd(egui::ViewportCommand::Focus);
        } else if alarm_was_active && !self.alarm_active {
            self.hide_alarm_viewports(context);
            if self.settings.run_in_background && !self.exit_requested {
                self.hide_to_tray(context);
            }
        }

        self.process_tray_events(context);
        context.request_repaint_after(Duration::from_secs(1));
    }

    fn ui(&mut self, root: &mut egui::Ui, frame: &mut eframe::Frame) {
        let context = root.ctx().clone();
        self.ensure_tray_icon(&context);

        if self.initial_hide_pending && self.tray_icon.is_some() {
            self.initial_hide_pending = false;
            self.hide_to_tray(&context);
            return;
        }

        let close_requested = root.input(|input| input.viewport().close_requested());
        if close_requested && self.alarm_active {
            context.send_viewport_cmd(egui::ViewportCommand::CancelClose);
        } else if close_requested && self.settings.run_in_background && !self.exit_requested {
            context.send_viewport_cmd(egui::ViewportCommand::CancelClose);
            self.hide_to_tray(&context);
            return;
        }

        egui::CentralPanel::default()
            .frame(
                egui::Frame::new()
                    .fill(branding::GRAY_LIGHT)
                    .inner_margin(egui::Margin::same(24)),
            )
            .show(root, |ui| {
                egui::Frame::new()
                    .fill(branding::WHITE)
                    .inner_margin(egui::Margin::same(18))
                    .corner_radius(egui::CornerRadius::same(8))
                    .show(ui, |ui| {
                        ui.horizontal(|ui| {
                            ui.add(
                                egui::Image::new(&self.kostal_logo)
                                    .fit_to_exact_size(egui::vec2(147.0, 32.0)),
                            );
                            ui.add_space(18.0);
                            ui.vertical(|ui| {
                                ui.label(
                                    egui::RichText::new("OUTLOOK TERMIN ASSISTENT")
                                        .size(11.0)
                                        .strong()
                                        .color(branding::KOSTAL_BLUE),
                                );
                                ui.heading(
                                    egui::RichText::new("Besprechungen. Im Blick.")
                                        .size(28.0)
                                        .strong()
                                        .color(branding::BLACK),
                                );
                                ui.label(
                                    egui::RichText::new(
                                        "Ein verlässlicher Hinweis vor dem nächsten Termin.",
                                    )
                                    .size(13.0)
                                    .color(branding::GRAY_DARK),
                                );
                            });

                            ui.with_layout(
                                egui::Layout::right_to_left(egui::Align::Center),
                                |ui| {
                                    if ui.button("Jetzt aktualisieren").clicked() {
                                        self.refresh_calendar();
                                    }
                                    ui.colored_label(branding::KOSTAL_BLUE, "RUST · BETA");
                                },
                            );
                        });
                    });

                ui.add_space(18.0);
                ui.horizontal(|ui| {
                    let connected = self.status.starts_with("Verbunden");
                    let dot = if connected {
                        egui::Color32::from_rgb(35, 130, 80)
                    } else {
                        branding::KOSTAL_BLUE
                    };
                    ui.colored_label(dot, "●");
                    ui.label(egui::RichText::new(&self.status).strong());
                });

                ui.add_space(18.0);
                ui.columns(2, |columns| {
                    columns[0].group(|ui| {
                        ui.set_min_height(240.0);
                        ui.label(
                            egui::RichText::new("NÄCHSTER TERMIN")
                                .size(11.0)
                                .strong()
                                .color(branding::GRAY_DARK),
                        );

                        if let Some(meeting) = self.next_meeting.as_ref() {
                            ui.add_space(12.0);
                            ui.heading(
                                egui::RichText::new(&meeting.subject)
                                    .size(22.0)
                                    .color(branding::BLACK),
                            );
                            ui.label(
                                meeting
                                    .start_time
                                    .format("%A, %d.%m.%Y · %H:%M")
                                    .to_string(),
                            );
                            if !meeting.location.is_empty() {
                                ui.label(&meeting.location);
                            }
                            ui.add_space(14.0);
                            let remaining = meeting.start_time - Local::now().naive_local();
                            ui.label(
                                egui::RichText::new("ZEIT BIS ZUM MEETING")
                                    .size(11.0)
                                    .strong()
                                    .color(branding::KOSTAL_BLUE),
                            );
                            ui.heading(
                                egui::RichText::new(format_duration(remaining))
                                    .size(34.0)
                                    .strong()
                                    .color(branding::KOSTAL_BLUE),
                            );
                            if let Some(reminder_at) = self.reminder_at {
                                ui.label(format!(
                                    "Erinnerung um {}",
                                    reminder_at.format("%H:%M")
                                ));
                            }
                        } else {
                            ui.add_space(20.0);
                            ui.heading("Kein bevorstehender Termin");
                            ui.label(
                                "Outlook ist verbunden. Der Assistent prüft die kommenden 24 Stunden.",
                            );
                        }
                    });

                    columns[1].group(|ui| {
                        ui.set_min_height(240.0);
                        ui.label(
                            egui::RichText::new("ERINNERUNG")
                                .size(11.0)
                                .strong()
                                .color(branding::GRAY_DARK),
                        );
                        ui.add_space(12.0);
                        ui.label("Vorlaufzeit");

                        let mut lead_time = self.settings.reminder_lead_time_seconds;
                        egui::ComboBox::from_id_salt("reminder-lead-time")
                            .selected_text(format!("{} Minute(n)", lead_time / 60))
                            .show_ui(ui, |ui| {
                                for seconds in [60_u32, 120, 300, 600, 900, 1800] {
                                    ui.selectable_value(
                                        &mut lead_time,
                                        seconds,
                                        format!("{} Minute(n)", seconds / 60),
                                    );
                                }
                            });

                        if lead_time != self.settings.reminder_lead_time_seconds {
                            self.settings.reminder_lead_time_seconds = lead_time;
                            self.save_settings();
                            self.schedule_next_meeting(Local::now().naive_local());
                        }

                        ui.add_space(18.0);
                        if ui.button("Testalarm auslösen").clicked() {
                            self.start_test_alarm();
                        }

                        let mut run_in_background = self.settings.run_in_background;
                        if ui.checkbox(
                            &mut run_in_background,
                            "Im Infobereich weiterlaufen",
                        ).changed() {
                            self.settings.run_in_background = run_in_background;
                            self.save_settings();
                        }

                        let mut start_with_windows = self.settings.start_with_windows;
                        if ui.checkbox(&mut start_with_windows, "Mit Windows starten").changed() {
                            match SettingsStore::set_start_with_windows(start_with_windows) {
                                Ok(()) => {
                                    self.settings.start_with_windows = start_with_windows;
                                    if start_with_windows {
                                        self.settings.run_in_background = true;
                                    }
                                    self.save_settings();
                                }
                                Err(error) => {
                                    self.detail = format!(
                                        "Windows-Autostart konnte nicht geändert werden: {error}"
                                    );
                                }
                            }
                        }

                        ui.horizontal_wrapped(|ui| {
                            if ui.button("In Infobereich minimieren").clicked() {
                                self.hide_to_tray(&context);
                            }
                            if ui.button("Beenden").clicked() {
                                self.request_exit(&context);
                            }
                        });

                        ui.add_space(12.0);
                        ui.label(
                            egui::RichText::new(
                                "Der Kalender wird alle 15 Sekunden über die Outlook-COM-Schnittstelle geprüft.",
                            )
                            .size(12.0)
                            .color(branding::GRAY_DARK),
                        );
                    });
                });

                if self.alarm_active {
                    if let Some(meeting) = self.alarm_meeting.clone() {
                        ui.add_space(18.0);
                        egui::Frame::new()
                            .fill(branding::WHITE)
                            .stroke(egui::Stroke::new(2.0, branding::KOSTAL_BLUE))
                            .corner_radius(egui::CornerRadius::same(10))
                            .inner_margin(egui::Margin::same(20))
                            .show(ui, |ui| {
                                ui.horizontal(|ui| {
                                    ui.label(
                                        egui::RichText::new("JETZT ERINNERN")
                                            .size(11.0)
                                            .strong()
                                            .color(branding::KOSTAL_BLUE),
                                    );
                                    ui.with_layout(
                                        egui::Layout::right_to_left(egui::Align::Center),
                                        |ui| {
                                            ui.colored_label(
                                                branding::KOSTAL_BLUE,
                                                egui::RichText::new("ALARM AKTIV").strong(),
                                            );
                                        },
                                    );
                                });
                                ui.add_space(8.0);
                                ui.heading(
                                    egui::RichText::new(&meeting.subject)
                                        .size(24.0)
                                        .color(branding::BLACK),
                                );
                                ui.label(
                                    meeting.start_time.format("%d.%m.%Y · %H:%M").to_string(),
                                );
                                if !meeting.location.is_empty() {
                                    ui.label(&meeting.location);
                                }
                                ui.add_space(14.0);
                                ui.horizontal_wrapped(|ui| {
                                    if meeting.join_url.is_some()
                                        && ui.button("Meeting beitreten").clicked()
                                    {
                                        self.join_meeting();
                                    }
                                    if ui.button("1 Minute später").clicked() {
                                        self.snooze_alarm(1);
                                    }
                                    if ui.button("5 Minuten später").clicked() {
                                        self.snooze_alarm(5);
                                    }
                                    if ui.button("Erledigt").clicked() {
                                        self.dismiss_alarm();
                                    }
                                });
                                ui.add_space(8.0);
                                ui.label(
                                    egui::RichText::new(
                                        "Der Alarm bleibt geöffnet, bis er bestätigt, verschoben oder über Ctrl + Shift + T beendet wird.",
                                    )
                                    .size(11.0)
                                    .color(branding::GRAY_DARK),
                                );
                            });
                    }
                }

                ui.add_space(18.0);
                ui.separator();
                ui.label(
                    egui::RichText::new(&self.detail)
                        .size(12.0)
                        .color(if self.last_save_error {
                            egui::Color32::DARK_RED
                        } else {
                            branding::GRAY_DARK
                        }),
                );
            });

        if self.alarm_active {
            if let Some(meeting) = self.alarm_meeting.clone() {
                let overlay_context = root.ctx().clone();
                let monitor_count = frame
                    .winit_window()
                    .map(|window| window.available_monitors().count())
                    .unwrap_or(1)
                    .max(1);
                let active_viewports: Vec<_> = (0..monitor_count)
                    .map(|monitor_index| {
                        egui::ViewportId::from_hash_of(("outlook-alarm-overlay", monitor_index))
                    })
                    .collect();

                for old_viewport in &self.overlay_viewports {
                    if !active_viewports.contains(old_viewport) {
                        overlay_context.send_viewport_cmd_to(
                            *old_viewport,
                            egui::ViewportCommand::Visible(false),
                        );
                    }
                }
                self.overlay_viewports = active_viewports.clone();

                let action_slot = Arc::clone(&self.overlay_action);
                let join_available = meeting.join_url.is_some();
                let start_text = meeting.start_time.format("%d.%m.%Y · %H:%M").to_string();
                let meeting_start = meeting.start_time;
                let subject = meeting.subject.clone();
                let location = meeting.location.clone();

                for (monitor_index, viewport_id) in active_viewports.into_iter().enumerate() {
                    let builder = egui::ViewportBuilder::default()
                        .with_title("Outlook Termin Assistent – Erinnerung")
                        .with_monitor(monitor_index)
                        .with_visible(true)
                        .with_fullscreen(true)
                        .with_decorations(false)
                        .with_resizable(false)
                        .with_always_on_top()
                        .with_transparent(true);

                    let action_slot = Arc::clone(&action_slot);
                    let subject = subject.clone();
                    let location = location.clone();
                    let start_text = start_text.clone();

                    overlay_context.show_viewport_deferred(
                        viewport_id,
                        builder,
                        move |overlay_ui, _class| {
                            let close_requested = overlay_ui.input(|input| {
                                input.viewport().close_requested()
                            });
                            if close_requested {
                                if let Ok(mut pending) = action_slot.lock() {
                                    *pending = Some(OverlayAction::EmergencyExit);
                                }
                                overlay_ui.ctx().send_viewport_cmd(
                                    egui::ViewportCommand::CancelClose,
                                );
                            }

                            let overlay_context = overlay_ui.ctx().clone();
                            egui::CentralPanel::default()
                                .frame(egui::Frame::new().fill(
                                    egui::Color32::from_rgba_unmultiplied(0, 0, 0, 190),
                                ))
                                .show(overlay_ui, |ui| {
                                    ui.vertical_centered(|ui| {
                                        ui.add_space(ui.available_height() * 0.22);
                                        egui::Frame::new()
                                            .fill(branding::WHITE)
                                            .stroke(egui::Stroke::new(
                                                3.0,
                                                branding::KOSTAL_BLUE,
                                            ))
                                            .corner_radius(egui::CornerRadius::same(18))
                                            .inner_margin(egui::Margin::same(32))
                                            .show(ui, |ui| {
                                                ui.set_max_width(720.0);
                                                ui.label(
                                                    egui::RichText::new("JETZT ERINNERN")
                                                        .size(13.0)
                                                        .strong()
                                                        .color(branding::KOSTAL_BLUE),
                                                );
                                                ui.add_space(12.0);
                                                ui.heading(
                                                    egui::RichText::new(&subject)
                                                        .size(32.0)
                                                        .strong()
                                                        .color(branding::BLACK),
                                                );
                                                ui.label(
                                                    egui::RichText::new(&start_text)
                                                        .size(17.0)
                                                        .color(branding::GRAY_DARK),
                                                );
                                                ui.add_space(18.0);
                                                ui.label(
                                                    egui::RichText::new("BEGINNT IN")
                                                        .size(12.0)
                                                        .strong()
                                                        .color(branding::KOSTAL_BLUE),
                                                );
                                                let remaining =
                                                    meeting_start - Local::now().naive_local();
                                                ui.heading(
                                                    egui::RichText::new(format_duration(remaining))
                                                        .size(42.0)
                                                        .strong()
                                                        .color(branding::KOSTAL_BLUE),
                                                );
                                                overlay_context.request_repaint_after(
                                                    Duration::from_secs(1),
                                                );
                                                if !location.is_empty() {
                                                    ui.label(&location);
                                                }
                                                ui.add_space(22.0);
                                                ui.horizontal_wrapped(|ui| {
                                                    if join_available
                                                        && ui.button("Meeting beitreten").clicked()
                                                    {
                                                        if let Ok(mut pending) = action_slot.lock() {
                                                            *pending = Some(OverlayAction::JoinMeeting);
                                                        }
                                                    }
                                                    if ui.button("1 Minute später").clicked() {
                                                        if let Ok(mut pending) = action_slot.lock() {
                                                            *pending = Some(OverlayAction::Snooze(1));
                                                        }
                                                    }
                                                    if ui.button("5 Minuten später").clicked() {
                                                        if let Ok(mut pending) = action_slot.lock() {
                                                            *pending = Some(OverlayAction::Snooze(5));
                                                        }
                                                    }
                                                    if ui.button("Erledigt").clicked() {
                                                        if let Ok(mut pending) = action_slot.lock() {
                                                            *pending = Some(OverlayAction::Dismiss);
                                                        }
                                                    }
                                                    if ui.button("Notausstieg").clicked() {
                                                        if let Ok(mut pending) = action_slot.lock() {
                                                            *pending = Some(OverlayAction::EmergencyExit);
                                                        }
                                                    }
                                                });
                                                ui.add_space(12.0);
                                                ui.label(
                                                    egui::RichText::new("Ctrl + Shift + T beendet den aktiven Alarm.")
                                                        .size(12.0)
                                                        .color(branding::GRAY_DARK),
                                                );
                                            });
                                    });
                                });
                        },
                    );
                }
            }
        } else if !self.overlay_viewports.is_empty() {
            self.hide_alarm_viewports(&context);
        }

    }
}

fn apply_theme(context: &egui::Context) {
    let mut visuals = egui::Visuals::light();
    visuals.panel_fill = branding::GRAY_LIGHT;
    visuals.window_fill = branding::WHITE;
    visuals.override_text_color = Some(branding::BLACK);
    visuals.widgets.inactive.bg_fill = branding::WHITE;
    visuals.widgets.inactive.fg_stroke = egui::Stroke::new(1.0, branding::BLACK);
    visuals.widgets.hovered.bg_fill = branding::KOSTAL_BLUE_LIGHT;
    visuals.widgets.hovered.fg_stroke = egui::Stroke::new(1.0, branding::KOSTAL_BLUE);
    visuals.widgets.active.bg_fill = branding::KOSTAL_BLUE;
    visuals.widgets.active.fg_stroke = egui::Stroke::new(1.0, branding::WHITE);
    visuals.selection.bg_fill = branding::KOSTAL_BLUE;
    visuals.selection.stroke = egui::Stroke::new(1.0, branding::WHITE);
    context.set_visuals(visuals);
}

fn format_duration(remaining: ChronoDuration) -> String {
    let total_seconds = remaining.num_seconds().unsigned_abs();
    let prefix = if remaining.num_seconds() < 0 {
        "Überfällig · "
    } else {
        ""
    };
    format!("{prefix}{:02}:{:02}", total_seconds / 60, total_seconds % 60)
}

fn parse_local_datetime(value: &str) -> Option<NaiveDateTime> {
    NaiveDateTime::parse_from_str(value, "%Y-%m-%dT%H:%M:%S%.f")
        .ok()
        .or_else(|| NaiveDateTime::parse_from_str(value, "%Y-%m-%dT%H:%M:%S").ok())
        .or_else(|| {
            chrono::DateTime::parse_from_rfc3339(value)
                .ok()
                .map(|date| date.naive_local())
        })
}

fn create_tray_icon_rgba() -> Vec<u8> {
    let mut pixels = vec![0_u8; 32 * 32 * 4];

    let mut set_pixel = |x: usize, y: usize, color: [u8; 4]| {
        let offset = (y * 32 + x) * 4;
        pixels[offset..offset + 4].copy_from_slice(&color);
    };

    // White calendar sheet with a KOSTAL-blue header and binding rings.
    for y in 7..29 {
        for x in 6..27 {
            set_pixel(x, y, [255, 255, 255, 255]);
        }
    }
    for y in 7..14 {
        for x in 6..27 {
            set_pixel(x, y, [75, 115, 165, 255]);
        }
    }
    for x in [11_usize, 21_usize] {
        for y in 4..11 {
            set_pixel(x, y, [130, 135, 135, 255]);
        }
    }
    for y in [18_usize, 23_usize] {
        for x in [11_usize, 17_usize, 23_usize] {
            set_pixel(x, y, [140, 175, 210, 255]);
        }
    }

    pixels
}
