using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using OutlookTerminAssistent.Branding;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// High-contrast reminder content inside a soft, rounded glass-tinted frame.
/// The desktop dimmer remains a separate translucent window on each monitor.
/// </summary>
internal sealed class ReminderOverlayForm : Form
{
    // Fonts are shared for the lifetime of the process. WinForms controls do not
    // own/dispose caller-assigned Font instances, so caching prevents per-monitor
    // alarm windows from repeatedly allocating native GDI font handles.
    private static readonly Font EyebrowFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private static readonly Font HeadingFont = new("Segoe UI", 20f, FontStyle.Bold);
    private static readonly Font SubjectFont = new("Segoe UI", 25f, FontStyle.Bold);
    private static readonly Font DetailsFont = new("Segoe UI", 11f, FontStyle.Regular);
    private static readonly Font CountdownTitleFont = new("Segoe UI", 9f, FontStyle.Bold);
    private static readonly Font CountdownFont = new("Segoe UI", 35f, FontStyle.Bold);
    private static readonly Font BodyFont = new("Segoe UI", 10f, FontStyle.Regular);
    private static readonly Font FooterFont = new("Segoe UI", 8.5f, FontStyle.Regular);
    private static readonly Font EmergencyFont = new("Segoe UI", 8f, FontStyle.Regular);
    private static readonly Font ButtonFont = new("Segoe UI", 8.7f, FontStyle.Bold);

    private readonly Meeting _meeting;
    private readonly Action _join;
    private readonly Action _snooze1;
    private readonly Action _snooze5;
    private readonly Action _dismiss;
    private readonly Action _emergencyExit;
    private readonly Label _countdownLabel;
    private readonly Label _statusLabel;
    private readonly Panel _contentPanel;
    private readonly Image? _kostalLogo;
    private bool? _lastOverdueState;
    private bool _allowClose;

    public ReminderOverlayForm(
        Screen screen,
        Meeting meeting,
        Action join,
        Action snooze1,
        Action snooze5,
        Action dismiss,
        Action emergencyExit,
        bool emergencyHotKeyAvailable)
    {
        _meeting = meeting;
        _join = join;
        _snooze1 = snooze1;
        _snooze5 = snooze5;
        _dismiss = dismiss;
        _emergencyExit = emergencyExit;
        _kostalLogo = LoadKostalLogo();

        var width = Math.Min(780, Math.Max(620, screen.Bounds.Width - 72));
        var height = Math.Min(540, Math.Max(500, screen.Bounds.Height - 112));

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(width, height);
        Location = new Point(
            screen.Bounds.Left + (screen.Bounds.Width - width) / 2,
            screen.Bounds.Top + (screen.Bounds.Height - height) / 2);
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        BackColor = BrandPalette.GrayLight;
        Opacity = 1.0;
        DoubleBuffered = true;
        Region = CreateRoundedRegion(ClientRectangle, 16);

        _contentPanel = new Panel
        {
            BackColor = BrandPalette.Surface,
            Location = new Point(12, 12),
            Size = new Size(width - 24, height - 24),
            Padding = new Padding(0)
        };
        _contentPanel.Region = CreateRoundedRegion(
            new Rectangle(0, 0, _contentPanel.Width, _contentPanel.Height), 12);
        Controls.Add(_contentPanel);

        var brandAccent = new Panel
        {
            BackColor = BrandPalette.BlueMedium,
            Location = new Point(0, 0),
            Size = new Size(_contentPanel.Width, 6),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _contentPanel.Controls.Add(brandAccent);

        var eyebrow = CreateLabel(
            "BESPRECHUNGSERINNERUNG · OUTLOOK TERMIN ASSISTENT",
            EyebrowFont,
            BrandPalette.Text,
            new Rectangle(34, 22, _contentPanel.Width - 218, 22));

        // Keep the official wordmark visible on every monitor without changing
        // the proven reminder-card hierarchy or competing with the meeting title.
        var logoPicture = new PictureBox
        {
            Image = _kostalLogo,
            BackColor = Color.Transparent,
            BorderStyle = BorderStyle.None,
            SizeMode = PictureBoxSizeMode.Zoom,
            Location = new Point(_contentPanel.Width - 34 - 140, 16),
            Size = new Size(140, 32),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            TabStop = false,
            AccessibleName = "KOSTAL-Wortmarke"
        };

        var heading = CreateLabel(
            "Zeit für dein Meeting",
            HeadingFont,
            BrandPalette.Text,
            new Rectangle(34, 54, _contentPanel.Width - 68, 34));

        var subject = CreateLabel(
            _meeting.Subject,
            SubjectFont,
            BrandPalette.Text,
            new Rectangle(34, 96, _contentPanel.Width - 68, 58));
        subject.AutoEllipsis = true;

        var startText = _meeting.StartTime.ToString("dddd, dd. MMMM · HH:mm");
        var details = string.IsNullOrWhiteSpace(_meeting.Location)
            ? startText
            : startText + "   ·   " + _meeting.Location;
        var detailsLabel = CreateLabel(
            details,
            DetailsFont,
            BrandPalette.MutedText,
            new Rectangle(36, 159, _contentPanel.Width - 72, 26));
        detailsLabel.AutoEllipsis = true;

        var buttonY = _contentPanel.Height - 91;
        var countdownY = Math.Max(196, buttonY - 164);
        var countdownSurface = new Panel
        {
            BackColor = BrandPalette.BlueDark,
            Location = new Point(30, countdownY),
            Size = new Size(_contentPanel.Width - 60, 106)
        };
        countdownSurface.Region = CreateRoundedRegion(
            new Rectangle(0, 0, countdownSurface.Width, countdownSurface.Height), 12);

        var countdownTitle = CreateLabel(
            "BEGINNT IN",
            CountdownTitleFont,
            Color.White,
            new Rectangle(22, 14, 180, 18));
        _countdownLabel = CreateLabel(
            "00:00",
            CountdownFont,
            Color.White,
            new Rectangle(22, 34, 218, 58));
        var countdownHintText = string.IsNullOrWhiteSpace(_meeting.JoinUrl)
            ? "In diesem Outlook-Termin ist kein Beitrittslink hinterlegt."
            : "Mit „Meeting beitreten“ öffnest du den hinterlegten Einwahllink.";
        var countdownHint = CreateLabel(
            countdownHintText,
            BodyFont,
            Color.White,
            new Rectangle(250, 22, countdownSurface.Width - 274, 62));
        countdownHint.TextAlign = ContentAlignment.MiddleLeft;

        countdownSurface.Controls.AddRange(new Control[]
        {
            countdownTitle, _countdownLabel, countdownHint
        });

        _statusLabel = CreateLabel(
            string.IsNullOrWhiteSpace(_meeting.JoinUrl)
                ? "Bitte wechsle jetzt zum Termin. Ein Beitrittslink wurde nicht gefunden."
                : "Du kannst jetzt direkt zum Meeting wechseln oder später erinnert werden.",
            BodyFont,
            BrandPalette.MutedText,
            new Rectangle(34, buttonY - 33, _contentPanel.Width - 68, 24));
        _statusLabel.AutoEllipsis = true;

        const int horizontalMargin = 24;
        const int gap = 10;
        const int buttonHeight = 46;
        var buttonWidth = (_contentPanel.Width - horizontalMargin * 2 - gap * 3) / 4;

        var joinButton = CreateButton(
            "Meeting beitreten",
            BrandPalette.BlueDark,
            Color.White,
            BrandPalette.BlueDarkHover,
            BrandPalette.BlueDarkPressed);
        joinButton.Enabled = !string.IsNullOrWhiteSpace(_meeting.JoinUrl);
        joinButton.AccessibleName = "Meeting beitreten";
        joinButton.SetBounds(horizontalMargin, buttonY, buttonWidth, buttonHeight);
        joinButton.Click += (_, _) => _join();

        var snooze1Button = CreateButton(
            "1 Min. später",
            BrandPalette.GrayLight,
            BrandPalette.Text,
            BrandPalette.BlueLightHover,
            BrandPalette.BlueLightPressed);
        snooze1Button.AccessibleName = "Erinnerung um eine Minute verschieben";
        snooze1Button.SetBounds(horizontalMargin + buttonWidth + gap, buttonY, buttonWidth, buttonHeight);
        snooze1Button.Click += (_, _) => _snooze1();

        var snooze5Button = CreateButton(
            "5 Min. später",
            BrandPalette.GrayLight,
            BrandPalette.Text,
            BrandPalette.BlueLightHover,
            BrandPalette.BlueLightPressed);
        snooze5Button.AccessibleName = "Erinnerung um fünf Minuten verschieben";
        snooze5Button.SetBounds(horizontalMargin + (buttonWidth + gap) * 2, buttonY, buttonWidth, buttonHeight);
        snooze5Button.Click += (_, _) => _snooze5();

        var dismissButton = CreateButton(
            "Erledigt",
            BrandPalette.GrayLight,
            BrandPalette.MutedText,
            BrandPalette.BlueLight,
            BrandPalette.BlueMedium);
        dismissButton.AccessibleName = "Termin-Erinnerung als erledigt markieren";
        dismissButton.SetBounds(horizontalMargin + (buttonWidth + gap) * 3, buttonY, buttonWidth, buttonHeight);
        dismissButton.Click += (_, _) => _dismiss();

        var footerText = CreateLabel(
            "Auf allen angeschlossenen Monitoren angezeigt.",
            FooterFont,
            BrandPalette.MutedText,
            new Rectangle(34, _contentPanel.Height - 36, _contentPanel.Width - 300, 18));

        var emergencyText = emergencyHotKeyAvailable
            ? "Notausstieg  ·  Strg + Shift + T"
            : "Notausstieg";
        var emergencyLink = new LinkLabel
        {
            Text = emergencyText,
            Font = EmergencyFont,
            ForeColor = BrandPalette.MutedText,
            LinkColor = BrandPalette.MutedText,
            ActiveLinkColor = BrandPalette.BlueDark,
            VisitedLinkColor = BrandPalette.MutedText,
            LinkBehavior = LinkBehavior.HoverUnderline,
            LinkArea = new LinkArea(0, "Notausstieg".Length),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleRight,
            AutoSize = false,
            Size = new Size(218, 22),
            Location = new Point(_contentPanel.Width - 248, _contentPanel.Height - 38),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            Cursor = Cursors.Hand,
            TabStop = true,
            TabIndex = 4,
            AccessibleName = "Notausstieg über Tastenkombination Strg plus Shift plus T"
        };
        emergencyLink.LinkClicked += (_, _) => _emergencyExit();

        _contentPanel.Controls.AddRange(new Control[]
        {
            eyebrow, logoPicture, heading, subject, detailsLabel, countdownSurface, _statusLabel,
            joinButton, snooze1Button, snooze5Button, dismissButton, footerText, emergencyLink
        });

        FormClosed += (_, _) =>
        {
            logoPicture.Image = null;
            _kostalLogo?.Dispose();
        };

        AcceptButton = null;
        CancelButton = null;
        ActiveControl = joinButton.Enabled ? joinButton : snooze1Button;

        FormClosing += (_, e) =>
        {
            if (!_allowClose)
            {
                e.Cancel = true;
            }
        };
        Shown += (_, _) => BeginInvoke(new Action(() => FocusManager.RequestForeground(this)));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var outerPath = CreateRoundedPath(ClientRectangle, 38);
        using var outerPen = new Pen(BrandPalette.GrayMedium, 1.2f);
        e.Graphics.DrawPath(outerPen, outerPath);

        var innerBounds = ClientRectangle;
        innerBounds.Inflate(-3, -3);
        using var innerPath = CreateRoundedPath(innerBounds, 34);
        using var innerPen = new Pen(Color.FromArgb(70, 75, 115, 165), 1);
        e.Graphics.DrawPath(innerPen, innerPath);
    }

    public void UpdateCountdown(DateTime now)
    {
        var remaining = _meeting.StartTime - now;
        _countdownLabel.Text = FormatDuration(remaining.Duration());

        // The status changes only when the meeting crosses its start time.
        // Avoid forcing an identical WinForms label/layout update every second.
        var isOverdue = remaining.TotalSeconds < 0;
        if (_lastOverdueState != isOverdue)
        {
            _statusLabel.Text = isOverdue
                ? "Der Termin hat bereits begonnen. Du kannst weiterhin direkt beitreten."
                : "Du kannst jetzt direkt zum Meeting wechseln oder später erinnert werden.";
            _lastOverdueState = isOverdue;
        }
    }

    public void CloseSafely()
    {
        _allowClose = true;
        Close();
    }

    private static Image? LoadKostalLogo()
    {
        const string resourceName = "OutlookTerminAssistent.Assets.kostal-logo.png";
        using var stream = typeof(ReminderOverlayForm).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            return null;
        }

        using var source = Image.FromStream(stream);
        return new Bitmap(source);
    }

    private static string FormatDuration(TimeSpan span)
    {
        var totalSeconds = Math.Max(0, (int)span.TotalSeconds);
        var hours = totalSeconds / 3600;
        var minutes = (totalSeconds % 3600) / 60;
        var seconds = totalSeconds % 60;
        return hours > 0
            ? string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds)
            : string.Format("{0:00}:{1:00}", totalSeconds / 60, seconds);
    }

    private static Label CreateLabel(
        string text,
        Font font,
        Color color,
        Rectangle bounds)
    {
        return new Label
        {
            Text = text,
            Font = font,
            ForeColor = color,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft,
            Location = bounds.Location,
            Size = bounds.Size,
            AutoSize = false,
            UseMnemonic = false,
            AccessibleName = text
        };
    }

    private static Button CreateButton(
        string text,
        Color background,
        Color foreground,
        Color hover,
        Color pressed)
    {
        return new RoundedActionButton(background, hover, pressed)
        {
            Text = text,
            Font = ButtonFont,
            ForeColor = foreground,
            Cursor = Cursors.Hand,
            Padding = new Padding(5, 0, 5, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            TabStop = true,
            AccessibleName = text
        };
    }

    private static Region CreateRoundedRegion(Rectangle bounds, int radius)
    {
        using var path = CreateRoundedPath(bounds, radius);
        return new Region(path);
    }

    private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var safeRadius = Math.Max(1, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2));
        var diameter = safeRadius * 2;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private sealed class RoundedActionButton : Button
    {
        private bool _hovered;
        private bool _pressed;
        private readonly Color _baseColor;
        private readonly Color _hoverColor;
        private readonly Color _pressedColor;

        public RoundedActionButton(Color baseColor, Color hoverColor, Color pressedColor)
        {
            _baseColor = baseColor;
            _hoverColor = hoverColor;
            _pressedColor = pressedColor;
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            FlatAppearance.BorderSize = 0;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // The rounded surface is fully painted in OnPaint.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);

            var bounds = ClientRectangle;
            bounds.Inflate(-1, -1);
            using var path = CreateRoundedPath(bounds, Math.Min(8, bounds.Height / 2));
            var fill = !Enabled
                ? BrandPalette.GrayLight
                : _pressed ? _pressedColor
                : _hovered ? _hoverColor
                : _baseColor;

            using (var brush = new SolidBrush(fill))
            {
                e.Graphics.FillPath(brush, path);
            }

            using (var pen = new Pen(BrandPalette.GrayMedium, 1))
            {
                e.Graphics.DrawPath(pen, path);
            }

            var textColor = Enabled ? ForeColor : BrandPalette.GrayDark;
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding);

            if (Focused && ShowFocusCues)
            {
                using var focusPen = new Pen(BrandPalette.Text, 2)
                {
                    DashStyle = DashStyle.Solid
                };
                var focusBounds = ClientRectangle;
                focusBounds.Inflate(-4, -4);
                using var focusPath = CreateRoundedPath(focusBounds, Math.Min(14, focusBounds.Height / 2));
                e.Graphics.DrawPath(focusPen, focusPath);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }
    }
}