use eframe::egui;
use std::time::Duration;
use crate::{branding, meeting::Meeting, outlook::{CalendarUpdate, CalendarWorker}, settings::{AppSettings, SettingsStore}};

pub struct AssistantApp {
    worker: CalendarWorker,settings: AppSettings,
    next: Option<Meeting>,
    status: String, detail: String,
}

impl AssistantApp {
    pub fn new(cc: &eframe::CreationContext<'_>) -> Self {
        let mut v=egui::Visuals::light();
        v.panel_fill=branding::GRAY_LIGHT;
        v.window_fill=branding::WHITE;
        v.override_text_color=Some(branding::BLACK);
        v.widgets.hovered.bg_fill=branding::KOSTAL_BLUE_LIGHT;
        v.widgets.active.bg_fill=branding::KOSTAL_BLUE;
        cc.egui_ctx.set_visuals(v);
        let settings=SettingsStore::load();
        let worker=CalendarWorker::spawn();
        worker.refresh(&settings.dismissed_meeting_ids);
        Self { worker,settings,next:None,status:"Warte auf Outlook".into(),detail:"Kalenderprüfung läuft.".into() }
    }
}

impl eframe::App for AssistantApp {
    fn ui(&mut self, root:&mut egui::Ui, _frame:&mut eframe::Frame) {
        let ctx=root.ctx().clone();
        while let Some(update)=self.worker.try_recv() {
            match update {
                CalendarUpdate::Connected{meetings,scanned_at}=>{
                    self.next=meetings.into_iter().next();
                    self.status="Verbunden".into();
                    self.detail=format!("Zuletzt geprüft: {}",scanned_at.format("%d.%m.%Y %H:%M:%S"));
                }
                CalendarUpdate::Failed{message}=>{
                    self.status="Outlook nicht erreichbar".into();
                    self.detail=message;
                    self.next=None;
                }
            }
        }
        egui::CentralPanel::default().frame(
            egui::Frame::new().fill(branding::GRAY_LIGHT).inner_margin(egui::Margin::same(24))
        ).show(&ctx,|ui|{
            ui.label(egui::RichText::new("OUTLOOK TERMIN ASSISTENT · RUST").strong().color(branding::KOSTAL_BLUE));
            ui.heading(egui::RichText::new("Besprechungen. Im Blick.").size(28.0).strong());
            ui.label(&self.status);
            ui.separator();
            ui.heading("Nächster Termin");
            if let Some(m)=self.next.as_ref() {
                ui.heading(&m.subject);
                ui.label(m.start_time.format("%A, %d.%m.%Y · %H:%M").to_string());
                if !m.location.is_empty(){ui.label(&m.location);}
            } else { ui.label("Kein bevorstehender Termin."); }
            if ui.button("Kalender aktualisieren").clicked(){
                self.worker.refresh(&self.settings.dismissed_meeting_ids);
            }
            ui.label(egui::RichText::new(&self.detail).size(12.0).color(branding::GRAY_DARK));
        });
        ctx.request_repaint_after(Duration::from_secs(2));
    }
}
