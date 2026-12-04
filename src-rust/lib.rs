pub mod alarm_sound;
pub mod branding;
pub mod diagnostics;
pub mod meeting;
pub mod meeting_link;
pub mod reminder;
pub mod settings;

#[cfg(windows)]
pub mod outlook;

#[cfg(windows)]
pub mod outlook_com_filter;

#[cfg(windows)]
pub mod hotkey;

#[cfg(windows)]
pub mod app;
