using System.Drawing;
using System.Windows.Forms;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// A normal, topmost WinForms overlay for one monitor. It is intentionally not a secure desktop.
/// </summary>
internal sealed class ReminderOverlayForm : Form
{
    private readonly Meeting _meeting;
    private readonly Action _join;
    private readonly Action _snooze20;
    private readonly Action _snooze60;
    private readonly Action _dismiss;
    private readonly Action _emergencyExit;
    private readonly Label _countdownLabel;
    private readonly Panel _contentPanel;
    private bool _allowClose;

    public ReminderOverlayForm(
        Screen screen,
        Meeting meeting,
        Action join,
        Action snooze20,
        Action snooze60,
        Action dismiss,
        Action emergencyExit)
    {
        _meeting = meeting;
        _join = join;
        _snooze20 = snooze20;
        _snooze60 = snooze60;
        _dismiss = dismiss;
        _emergencyExit = emergencyExit;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen.Bounds;
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(7, 12, 24);
        Opacity = 0.97;
        DoubleBuffered = true;

        _contentPanel = new Panel
        {
            BackColor = Color.FromArgb(22, 32, 52),
            Size = new Size(Math.Min(860, Math.Max(560, screen.Bounds.Width - 48)),
                            Math.Min(540, Math.Max(440, screen.Bounds.Height - 48))),
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(_contentPanel);

        var eyebrow = CreateLabel("OUTLOOK TERMIN-ALARM", 26, 22, Color.FromArgb(147, 197, 253), true);
        var title = CreateLabel(_meeting.Subject, 30, 66, Color.White, true);
        title.Height = 88;
        title.AutoEllipsis = true;

        var startText = _meeting.StartTime.ToString("dddd, dd. MMMM yyyy · HH:mm");
        var details = string.IsNullOrWhiteSpace(_meeting.Location)
            ? startText
            : $"{startText}   ·   {_meeting.Location}";
        var detailsLabel = CreateLabel(details, 17, 166, Color.FromArgb(203, 213, 225), false);
        detailsLabel.Height = 38;

        _countdownLabel = CreateLabel("00:00", 62, 218, Color.FromArgb(248, 250, 252), true);
        _countdownLabel.Height = 92;
        _countdownLabel.TextAlign = ContentAlignment.MiddleCenter;

        var status = CreateLabel("Bitte unterbrich deine aktuelle Arbeit und nimm am Termin teil.", 16, 316,
            Color.FromArgb(226, 232, 240), false);
        status.Height = 40;
        status.TextAlign = ContentAlignment.MiddleCenter;

        var buttonY = _contentPanel.Height - 104;
        const int gap = 12;
        var buttonWidth = (_contentPanel.Width - 48 - gap * 3) / 4;

        var joinButton = CreateButton("JETZT TEILNEHMEN", Color.FromArgb(37, 99, 235));
        joinButton.Enabled = !string.IsNullOrWhiteSpace(_meeting.JoinUrl);
        joinButton.SetBounds(24, buttonY, buttonWidth, 56);
        joinButton.Click += (_, _) => _join();

        var snooze20Button = CreateButton("20 SEK. SNOOZE", Color.FromArgb(71, 85, 105));
        snooze20Button.SetBounds(24 + buttonWidth + gap, buttonY, buttonWidth, 56);
        snooze20Button.Click += (_, _) => _snooze20();

        var snooze60Button = CreateButton("1 MIN. SNOOZE", Color.FromArgb(71, 85, 105));
        snooze60Button.SetBounds(24 + (buttonWidth + gap) * 2, buttonY, buttonWidth, 56);
        snooze60Button.Click += (_, _) => _snooze60();

        var dismissButton = CreateButton("ERLEDIGT", Color.FromArgb(153, 27, 27));
        dismissButton.SetBounds(24 + (buttonWidth + gap) * 3, buttonY, buttonWidth, 56);
        dismissButton.Click += (_, _) => _dismiss();

        var emergencyButton = new Button
        {
            Text = "NOTAUSSTIEG  ·  Strg + Shift + F12",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(22, 32, 52),
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 9, FontStyle.Regular),
            Size = new Size(260, 28),
            Location = new Point(_contentPanel.Width - 284, _contentPanel.Height - 42),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Cursor = Cursors.Hand
        };
        emergencyButton.FlatAppearance.BorderSize = 0;
        emergencyButton.Click += (_, _) => _emergencyExit();

        _contentPanel.Controls.AddRange(new Control[]
        {
            eyebrow, title, detailsLabel, _countdownLabel, status,
            joinButton, snooze20Button, snooze60Button, dismissButton, emergencyButton
        });

        Resize += (_, _) => CenterContent();
        FormClosing += (_, e) =>
        {
            if (!_allowClose)
            {
                e.Cancel = true;
            }
        };
        Shown += (_, _) =>
        {
            CenterContent();
            BeginInvoke(new Action(() => FocusManager.RequestForeground(this)));
        };
    }

    public void UpdateCountdown(DateTime now)
    {
        var remaining = _meeting.StartTime - now;
        _countdownLabel.Text = remaining.TotalSeconds >= 0
            ? $"BEGINN IN  {FormatDuration(remaining)}"
            : $"ÜBERFÄLLIG  {FormatDuration(remaining.Duration())}";
    }

    public void CloseSafely()
    {
        _allowClose = true;
        Close();
    }

    private void CenterContent()
    {
        _contentPanel.Left = Math.Max(0, (ClientSize.Width - _contentPanel.Width) / 2);
        _contentPanel.Top = Math.Max(0, (ClientSize.Height - _contentPanel.Height) / 2);
    }

    private static string FormatDuration(TimeSpan span)
    {
        var totalSeconds = Math.Max(0, (int)span.TotalSeconds);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private Label CreateLabel(string text, float fontSize, int y, Color color, bool bold)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = color,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, y),
            Size = new Size(_contentPanel.Width - 48, 42),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
    }

    private Button CreateButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = color,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
