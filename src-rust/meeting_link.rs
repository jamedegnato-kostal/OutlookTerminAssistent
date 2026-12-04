use regex::Regex;
use std::sync::OnceLock;
use url::Url;

static CANDIDATE_URLS: OnceLock<Regex> = OnceLock::new();

/// Return only validated Teams, Zoom or Webex URLs. Opening the returned URL
/// must remain an explicit user action.
pub fn extract_meeting_link(body: &str) -> Option<String> {
    if body.is_empty() || body.len() > 512 * 1024 {
        return None;
    }

    let regex = CANDIDATE_URLS.get_or_init(|| {
        Regex::new(r#"(?i)https://[^\s<>"']+"#).expect("constant URL regex")
    });

    for candidate in regex.find_iter(body).map(|matched| {
        matched.as_str().trim_end_matches(&['.', ',', ';', ')', ']'][..])
    }) {
        let Ok(url) = Url::parse(candidate) else { continue };
        if url.scheme() != "https"
            || url.port_or_known_default() != Some(443)
            || !url.username().is_empty()
            || url.password().is_some()
        {
            continue;
        }

        let host = url.host_str().unwrap_or_default().to_ascii_lowercase();
        let path = url.path().to_ascii_lowercase();
        let teams = host == "teams.microsoft.com"
            && (path.starts_with("/l/meetup-join/") || path.starts_with("/meet/"));
        let zoom = host_or_subdomain(&host, "zoom.us")
            && (path.starts_with("/j/") || path.starts_with("/wc/"));
        let webex = host_or_subdomain(&host, "webex.com") && path.starts_with("/meet/");

        if teams || zoom || webex {
            return Some(candidate.to_owned());
        }
    }

    None
}

fn host_or_subdomain(host: &str, domain: &str) -> bool {
    host == domain || host.ends_with(&format!(".{domain}"))
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn accepts_supported_hosts_and_paths() {
        assert_eq!(extract_meeting_link("https://teams.microsoft.com/l/meetup-join/a"), Some("https://teams.microsoft.com/l/meetup-join/a".into()));
        assert_eq!(extract_meeting_link("https://company.zoom.us/j/123"), Some("https://company.zoom.us/j/123".into()));
        assert_eq!(extract_meeting_link("https://example.webex.com/meet/alex"), Some("https://example.webex.com/meet/alex".into()));
    }

    #[test]
    fn rejects_lookalike_hosts_and_invalid_paths() {
        assert_eq!(extract_meeting_link("https://teams.microsoft.com.attacker.invalid/meet/1"), None);
        assert_eq!(extract_meeting_link("https://zoom.us.evil.invalid/j/1"), None);
        assert_eq!(extract_meeting_link("https://teams.microsoft.com/profile"), None);
        assert_eq!(extract_meeting_link("https://webex.com/webappng/sites/test"), None);
    }

    #[test]
    fn rejects_non_https_ports_and_credentials() {
        assert_eq!(extract_meeting_link("http://teams.microsoft.com/l/meetup-join/1"), None);
        assert_eq!(extract_meeting_link("https://teams.microsoft.com:444/l/meetup-join/1"), None);
        assert_eq!(extract_meeting_link("https://user:pass@teams.microsoft.com/l/meetup-join/1"), None);
    }

    #[test]
    fn strips_trailing_punctuation() {
        assert_eq!(extract_meeting_link("Link: https://teams.microsoft.com/l/meetup-join/1."), Some("https://teams.microsoft.com/l/meetup-join/1".into()));
    }
}
