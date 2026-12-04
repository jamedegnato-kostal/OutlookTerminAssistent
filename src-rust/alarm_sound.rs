use std::{
    sync::mpsc::{self, Receiver, RecvTimeoutError, Sender},
    thread::{self, JoinHandle},
    time::Duration,
};

const REPEAT_INTERVAL: Duration = Duration::from_secs(5);
const IDLE_INTERVAL: Duration = Duration::from_secs(60);
const MB_ICONEXCLAMATION: u32 = 0x0000_0030;

#[link(name = "user32")]
unsafe extern "system" {
    fn MessageBeep(kind: u32) -> i32;
}

enum Command {
    SetActive(bool),
    Shutdown,
}

pub struct AlarmSound {
    command_sender: Sender<Command>,
    thread: Option<JoinHandle<()>>,
}

impl AlarmSound {
    pub fn spawn() -> Self {
        let (command_sender, command_receiver) = mpsc::channel();

        let worker = thread::Builder::new()
            .name("Outlook reminder sound".to_owned())
            .spawn(move || sound_loop(command_receiver))
            .expect("Reminder sound worker thread could not be created");

        Self {
            command_sender,
            thread: Some(worker),
        }
    }

    pub fn set_active(&self, active: bool) {
        let _ = self.command_sender.send(Command::SetActive(active));
    }
}

impl Drop for AlarmSound {
    fn drop(&mut self) {
        let _ = self.command_sender.send(Command::Shutdown);
        if let Some(worker) = self.thread.take() {
            let _ = worker.join();
        }
    }
}

fn sound_loop(commands: Receiver<Command>) {
    let mut active = false;

    loop {
        let timeout = if active {
            REPEAT_INTERVAL
        } else {
            IDLE_INTERVAL
        };

        match commands.recv_timeout(timeout) {
            Ok(Command::SetActive(enabled)) => {
                let started = enabled && !active;
                active = enabled;
                if started {
                    play_reminder_sound();
                }
            }
            Ok(Command::Shutdown) | Err(RecvTimeoutError::Disconnected) => break,
            Err(RecvTimeoutError::Timeout) if active => play_reminder_sound(),
            Err(RecvTimeoutError::Timeout) => {}
        }
    }
}

fn play_reminder_sound() {
    // Uses the user's configured Windows Exclamation sound, if one is assigned.
    unsafe {
        let _ = MessageBeep(MB_ICONEXCLAMATION);
    }
}
