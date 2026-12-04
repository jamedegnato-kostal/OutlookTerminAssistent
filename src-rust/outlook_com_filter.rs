use std::{ffi::c_void, ptr::null_mut};

use anyhow::{anyhow, Result};
use windows::core::{implement, interface, IUnknown};

const SERVER_CALL_REJECTED: u32 = 1;
const SERVER_CALL_RETRY_LATER: u32 = 2;
const PENDING_MESSAGE_WAIT_DEFAULT_PROCESS: u32 = 2;
const MAXIMUM_RETRY_TIME_MS: u32 = 15_000;
const RETRY_DELAY_MS: u32 = 250;

#[interface("00000016-0000-0000-C000-000000000046")]
unsafe trait IOleMessageFilter: IUnknown {
    unsafe fn HandleInComingCall(
        &self,
        call_type: u32,
        caller_task: isize,
        elapsed_ticks: u32,
        interface_info: *const c_void,
    ) -> u32;

    unsafe fn RetryRejectedCall(
        &self,
        callee_task: isize,
        elapsed_ticks: u32,
        reject_type: u32,
    ) -> u32;

    unsafe fn MessagePending(
        &self,
        callee_task: isize,
        elapsed_ticks: u32,
        pending_type: u32,
    ) -> u32;
}

#[implement(IOleMessageFilter)]
struct OutlookOleMessageFilter;

impl IOleMessageFilter_Impl for OutlookOleMessageFilter_Impl {
    unsafe fn HandleInComingCall(
        &self,
        _call_type: u32,
        _caller_task: isize,
        _elapsed_ticks: u32,
        _interface_info: *const c_void,
    ) -> u32 {
        // SERVERCALL_ISHANDLED
        0
    }

    unsafe fn RetryRejectedCall(
        &self,
        _callee_task: isize,
        elapsed_ticks: u32,
        reject_type: u32,
    ) -> u32 {
        if matches!(reject_type, SERVER_CALL_REJECTED | SERVER_CALL_RETRY_LATER)
            && elapsed_ticks < MAXIMUM_RETRY_TIME_MS
        {
            RETRY_DELAY_MS
        } else {
            // OLE interprets 0xFFFFFFFF as cancel the pending call.
            u32::MAX
        }
    }

    unsafe fn MessagePending(
        &self,
        _callee_task: isize,
        _elapsed_ticks: u32,
        _pending_type: u32,
    ) -> u32 {
        PENDING_MESSAGE_WAIT_DEFAULT_PROCESS
    }
}

#[link(name = "ole32")]
unsafe extern "system" {
    fn CoRegisterMessageFilter(
        new_filter: *mut c_void,
        previous_filter: *mut *mut c_void,
    ) -> i32;
}

/// Installs the retry filter on the current Outlook STA thread and restores
/// whichever filter was registered before this call when dropped.
pub struct OutlookOleMessageFilterGuard {
    previous_filter: Option<IUnknown>,
    // Keep an owned reference while OLE is using this filter.
    _filter: IOleMessageFilter,
}

impl OutlookOleMessageFilterGuard {
    pub fn install() -> Result<Self> {
        let filter: IOleMessageFilter = OutlookOleMessageFilter.into();
        let mut previous_filter = null_mut();

        let result = unsafe {
            CoRegisterMessageFilter(filter.as_raw(), &mut previous_filter)
        };
        if result < 0 {
            return Err(anyhow!(
                "CoRegisterMessageFilter failed with HRESULT 0x{:08X}.",
                result as u32
            ));
        }

        let previous_filter = if previous_filter.is_null() {
            None
        } else {
            Some(unsafe { IUnknown::from_raw(previous_filter) })
        };

        Ok(Self {
            previous_filter,
            _filter: filter,
        })
    }
}

impl Drop for OutlookOleMessageFilterGuard {
    fn drop(&mut self) {
        let previous = self
            .previous_filter
            .as_ref()
            .map(IUnknown::as_raw)
            .unwrap_or(null_mut());
        let mut replaced_filter = null_mut();

        unsafe {
            let _ = CoRegisterMessageFilter(previous, &mut replaced_filter);
            if !replaced_filter.is_null() {
                // Release the owned reference returned by CoRegisterMessageFilter.
                drop(IUnknown::from_raw(replaced_filter));
            }
        }
    }
}
