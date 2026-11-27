using System.Drawing;
using System.Windows.Forms;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// Compact reminder dialog. A separate translucent dimmer covers its monitor.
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

        var width = Math.Min(640, Math.Max(500, screen.Bounds.Width - 48));
        var height = Math.Min(390, Math.Max(340, screen.Bounds.Height - 48));

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(width, height);
        Location = new Point(
            screen.Bounds.Left + (screen.Bounds.Width - width) / 2,
            screen.Bounds.Top + (screen.Bounds.Height - height) / 2);
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(12, 31, 20);
        Opacity = 0.98;
        DoubleBuffered = true;

        _contentPanel = new Panel
        {
            BackColor = Color.FromArgb(24, 55, 36),
            Size = new Size(width - 16, height - 16),
            Location = new Point(8, 8),
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(_contentPanel);

        var eyebrow = CreateLabel("MEETING IN KÜRZE", 10, 18, Color.FromArgb(164, 230, 178), true);
        var title = CreateLabel(_meeting.Subject, 25, 48, Color.White, true);
        title.Height = 62;
        title.AutoEllipsis = true;

        var startText = _meeting.StartTime.ToString("dddd, dd. MMMM · HH:mm");
        var details = string.IsNullOrWhiteSpace(_meeting.Location)
            ? startText
            : $"{startText}   ·   {_meeting.Location}";
        var detailsLabel = CreateLabel(details, 13, 113, Color.FromArgb(202, 224, 207), false);
        detailsLabel.Height = 30;

        _countdownLabel = CreateLabel("00:00", 48, 150, Color.FromArgb(226, 250, 231), true);
        _countdownLabel.Height = 76;
        _countdownLabel.TextAlign = ContentAlignment.MiddleCenter;

        var status = CreateLabel("Bitte jetzt zum Meeting wechseln.", 12, 228,
            Color.FromArgb(210, 230, 215), false);
        status.Height = 28;
        status.TextAlign = ContentAlignment.MiddleCenter;

        const int horizontalMargin = 18;
        const int gap = 9;
        const int buttonHeight = 46;
        var buttonY = _contentPanel.Height - 91;
        var buttonWidth = (_contentPanel.Width - horizontalMargin * 2 - gap * 3) / 4;

        var joinButton = CreateButton("TEILNEHMEN", Color.FromArgb(47, 145, 78));
        joinButton.Enabled = !string.IsNullOrWhiteSpace(_meeting.JoinUrl);
        joinButton.SetBounds(horizontalMargin, buttonY, buttonWidth, buttonHeight);
        joinButton.Click += (_, _) => _join();

        var snooze20Button = CreateButton("20 SEK.", Color.FromArgb(57, 91, 66));
        snooze20Button.SetBounds(horizontalMargin + buttonWidth + gap, buttonY, buttonWidth, buttonHeight);
        snooze20Button.Click += (_, _) => _snooze20();

        var snooze60Button = CreateButton("1 MIN.", Color.FromArgb(57, 91, 66));
        snooze60Button.SetBounds(horizontalMargin + (buttonWidth + gap) * 2, buttonY, buttonWidth, buttonHeight);
        snooze60Button.Click += (_, _) => _snooze60();

        var dismissButton = CreateButton("ERLEDIGT", Color.FromArgb(129, 63, 66));
        dismissButton.SetBounds(horizontalMargin + (buttonWidth + gap) * 3, buttonY, buttonWidth, buttonHeight);
        dismissButton.Click += (_, _) => _dismiss();

        var emergencyButton = new Button
        {
            Text = "NOTAUSSTIEG  ·  STRG + SHIFT + F12",
            FlatStyle = FlatStyle.Flat,
            BackColor = _contentPanel.BackColor,
            ForeColor = Color.FromArgb(179, 207, 185),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            Size = new Size(230, 22),
            Location = new Point(_contentPanel.Width - 246, _contentPanel.Height - 31),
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

        FormClosing += (_, e) =>
        {
            if (!_allowClose)
            {
                e.Cancel = true;
            }
        };
        Shown += (_, _) => BeginInvoke(new Action(() => FocusManager.RequestForeground(this)));
    }

    public void UpdateCountdown(DateTime now)
    {
        var remaining = _meeting.StartTime - now;
        _countdownLabel.Text = remaining.TotalSeconds >= 0
            ? $"START IN  {FormatDuration(remaining)}"
            : $"ÜBERFÄLLIG  {FormatDuration(remaining.Duration())}";
    }

    public void CloseSafely()
    {
        _allowClose = true;
        Close();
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
            Location = new Point(20, y),
            Size = new Size(_contentPanel.Width - 40, 36),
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
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
