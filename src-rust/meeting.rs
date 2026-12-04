use chrono::NaiveDateTime;

#[derive(Clone, Debug, PartialEq, Eq)]
pub struct Meeting {
    /// Identity of this occurrence, including its start time.
    pub entry_id: String,
    /// Outlook EntryID or GlobalAppointmentID used to match the Outlook item.
    pub outlook_item_id: String,
    pub subject: String,
    pub start_time: NaiveDateTime,
    pub end_time: NaiveDateTime,
    pub location: String,
    pub join_url: Option<String>,
}

impl Meeting {
    pub fn is_test(&self) -> bool {
        self.entry_id.starts_with("test-")
    }
}
