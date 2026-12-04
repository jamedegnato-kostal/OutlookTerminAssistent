use std::{
    ffi::c_void,
    ptr::null_mut,
    sync::mpsc::{self, Receiver, RecvTimeoutError, Sender},
    thread::{self, JoinHandle},
    time::Duration,
};

const HOTKEY_ID: i32 = 0x5101;
const MOD_CONTROL: u32 = 0x0002;
const MOD_SHIFT: u32 = 0x0004;
const MOD_NOREPEAT: u32 = 0x4000;
const VK_T: u32 = 0x54;
const WM_HOTKEY: u32 = 0x0312;
const PM_REMOVE: u32 = 0x0001;

#[repr(C)]
struct Point {
    x: i32,
    y: i32,
}

#[repr(C)]
struct NativeMessage {
    hwnd: *mut c_void,
    message: u32,
    w_param: usize,
    l_param: isize,
    time: u32,
    point: Point,
    private: u32,
}

#[link(name = "user32")]
unsafe extern "system" {
    fn RegisterHotKey(
        hwnd: *mut c_void,
        id: i32,
        modifiers: u32,
        virtual_key: u32,
    ) -> i32;
    fn UnregisterHotKey(hwnd: *mut c_void, id: i32) -> i32;
    fn PeekMessageW(
        message: *mut NativeMessage,
        hwnd: *mut c_void,
        min: u32,
        max: u32,
        remove: u32,
    ) -> i32;
}

enum Command {
    SetActive(bool),
    Shutdown,
}

#[derive(Clone, Copy, Debug)]
pub enum HotkeyEvent {
    EmergencyExit,
    RegistrationChanged(bool),
}

pub struct EmergencyHotkey {
    command_sender: Sender<Command>,
    event_receiver: Receiver<HotkeyEvent>,
    thread: Option<JoinHandle<()>>,
}

impl EmergencyHotkey {
    pub fn spawn() -> Self {
        let (command_sender, command_receiver) = mpsc::channel();
        let (event_sender, event_receiver) = mpsc::channel();

        let worker = thread::Builder::new()
            .name("Outlook emergency hotkey".to_owned())
            .spawn(move || {
                let mut registered = false;

                loop {
                    match command_receiver.recv_timeout(Duration::from_millis(20)) {
                        Ok(Command::SetActive(true)) if !registered => {
                            let success = unsafe {
                                RegisterHotKey(
                                    null_mut(),
                                    HOTKEY_ID,
                                    MOD_CONTROL | MOD_SHIFT | MOD_NOREPEAT,
                                    VK_T,
                                ) != 0
                            };
                            registered = success;
                            let _ = event_sender
                                .send(HotkeyEvent::RegistrationChanged(success));
                        }
                        Ok(Command::SetActive(false)) if registered => {
                            unsafe {
                                UnregisterHotKey(null_mut(), HOTKEY_ID);
                            }
                            registered = false;
                            let _ = event_sender
                                .send(HotkeyEvent::RegistrationChanged(false));
                        }
                        Ok(Command::SetActive(_)) => {}
                        Ok(Command::Shutdown)
                        | Err(RecvTimeoutError::Disconnected) => break,
                        Err(RecvTimeoutError::Timeout) => {}
                    }

                    let mut message = NativeMessage {
                        hwnd: null_mut(),
                        message: 0,
                        w_param: 0,
                        l_param: 0,
                        time: 0,
                        point: Point { x: 0, y: 0 },
                        private: 0,
                    };

                    while unsafe {
                        PeekMessageW(&mut message, null_mut(), 0, 0, PM_REMOVE)
                    } != 0
                    {
                        if message.message == WM_HOTKEY
                            && message.w_param == HOTKEY_ID as usize
                        {
                            let _ = event_sender.send(HotkeyEvent::EmergencyExit);
                        }
                    }
                }

                if registered {
                    unsafe {
                        UnregisterHotKey(null_mut(), HOTKEY_ID);
                    }
                }
            })
            .expect("Emergency hotkey worker thread could not be created");

        Self {
            command_sender,
            event_receiver,
            thread: Some(worker),
        }
    }

    pub fn set_active(&self, active: bool) {
        let _ = self.command_sender.send(Command::SetActive(active));
    }

    pub fn try_recv(&self) -> Option<HotkeyEvent> {
        self.event_receiver.try_recv().ok()
    }
}

impl Drop for EmergencyHotkey {
    fn drop(&mut self) {
        let _ = self.command_sender.send(Command::Shutdown);
        if let Some(worker) = self.thread.take() {
            let _ = worker.join();
        }
    }
}
