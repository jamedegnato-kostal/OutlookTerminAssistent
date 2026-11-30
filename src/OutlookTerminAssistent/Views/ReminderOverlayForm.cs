using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using OutlookTerminAssistent.Models;
using OutlookTerminAssistent.Services;

namespace OutlookTerminAssistent.Views;

/// <summary>
/// A solid, readable reminder card inside a rounded Liquid-Glass-inspired frame.
/// This is a normal desktop overlay, not a UAC or Secure Desktop surface.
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
    private readonly Label _countdownCaption;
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

        var width = Math.Min(700, Math.Max(540, screen.Bounds.Width - 64));
        var height = Math.Min(460, Math.Max(400, screen.Bounds.Height - 64));

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(width, height);
        MinimumSize = Size;
        MaximumSize = Size;
        Location = new Point(
            screen.Bounds.Left + (screen.Bounds.Width - width) / 2,
            screen.Bounds.Top + (screen.Bounds.Height - height) / 2);
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(237, 247, 240);
        DoubleBuffered = true;
        Region = CreateRoundedRegion(new Rectangle(0, 0, width, height), 32);
        AcceptButton = null;
        CancelButton = null;

        var contentWidth = width - 28;
        var contentHeight = height - 28;

        var glassSurface = new GlassSurfacePanel(30)
        {
            Location = Point.Empty,
            Size = ClientSize,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        Controls.Add(glassSurface);

        var contentPanel = new SolidCardPanel(24)
        {
            BackColor = Color.FromArgb(252, 254, 252),
            Location = new Point(14, 14),
            Size = new Size(contentWidth, contentHeight),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        glassSurface.Controls.Add(contentPanel);

        var badge = CreateLabel(
            "MEETING-ERINNERUNG", 9.5f, 30, 22, 176, 26,
            Color.FromArgb(42, 116, 69), true, ContentAlignment.MiddleCenter);
        badge.BackColor = Color.FromArgb(229, 244, 234);
        badge.Region = CreateRoundedRegion(new Rectangle(0, 0, badge.Width, badge.Height), 13);

        var displayIndex = Array.IndexOf(Screen.AllScreens, screen) + 1;
        var screenBadge = CreateLabel(
            $"MONITOR {displayIndex}", 8.5f, contentWidth - 132, 22, 102, 26,
            Color.FromArgb(111, 137, 119), true, ContentAlignment.MiddleCenter);
        screenBadge.BackColor = Color.FromArgb(242, 247, 243);
        screenBadge.Region = CreateRoundedRegion(
            new Rectangle(0, 0, screenBadge.Width, screenBadge.Height), 13);

        var title = CreateLabel(
            _meeting.Subject, 25f, 30, 66, contentWidth - 60, 58,
            Color.FromArgb(24, 48, 34), true, ContentAlignment.MiddleLeft);
        title.AutoEllipsis = true;
        title.AccessibleName = "Besprechungstitel";

        var startText = _meeting.StartTime.ToString("dddd, dd. MMMM · HH:mm");
        var details = string.IsNullOrWhiteSpace(_meeting.Location)
            ? startText
            : $"{startText}   ·   {_meeting.Location}";
        var detailsLabel = CreateLabel(
            details, 11.5f, 32, 127, contentWidth - 64, 34,
            Color.FromArgb(100, 123, 108), false, ContentAlignment.MiddleLeft);
        detailsLabel.AutoEllipsis = true;

        var countdownSurface = new RoundedGradientPanel(
            Color.FromArgb(248, 254, 249),
            Color.FromArgb(232, 245, 236),
            20)
        {
            Location = new Point(30, 177),
            Size = new Size(contentWidth - 60, 112)
        };

        var countdownEyebrow = CreateLabel(
            "BEGINNT IN", 9.5f, 22, 12, 190, 22,
            Color.FromArgb(83, 125, 96), true, ContentAlignment.MiddleLeft);

        _countdownLabel = CreateLabel(
            "00:00", 42f, 20, 33, 215, 58,
            Color.FromArgb(36, 111, 66), true, ContentAlignment.MiddleLeft);
        _countdownLabel.Font = new Font("Segoe UI", 40f, FontStyle.Bold, GraphicsUnit.Point);
        _countdownLabel.AccessibleName = "Countdown bis zum Meetingbeginn";

        _countdownCaption = CreateLabel(
            "Bitte jetzt zum Meeting wechseln.", 11f,
            Math.Max(250, countdownSurface.Width - 250), 30,
            Math.Min(205, countdownSurface.Width - 270), 52,
            Color.FromArgb(67, 94, 76), false, ContentAlignment.MiddleLeft);
        _countdownCaption.AutoEllipsis = true;

        countdownSurface.Controls.AddRange(new Control[]
        {
            countdownEyebrow, _countdownLabel, _countdownCaption
        });

        const int horizontalMargin = 30;
        const int gap = 8;
        const int buttonHeight = 48;
        var usableWidth = contentWidth - horizontalMargin * 2 - gap * 3;
        var joinWidth = (int)(usableWidth * 0.35);
        var snooze20Width = (int)(usableWidth * 0.20);
        var snooze60Width = (int)(usableWidth * 0.20);
        var dismissWidth = usableWidth - joinWidth - snooze20Width - snooze60Width;
        var buttonY = contentHeight - 106;

        var hasMeetingLink = !string.IsNullOrWhiteSpace(_meeting.JoinUrl);
        var joinButton = CreateButton(
            hasMeetingLink ? "Zum Meeting" : "Kein Meeting-Link",
            Color.FromArgb(45, 140, 87),
            Color.White,
            Color.FromArgb(34, 111, 67));
        joinButton.Enabled = hasMeetingLink;
        joinButton.AccessibleName = hasMeetingLink
            ? "Meeting-Link öffnen"
            : "Für diesen Termin wurde kein Meeting-Link gefunden";
        joinButton.SetBounds(horizontalMargin, buttonY, joinWidth, buttonHeight);
        joinButton.TabIndex = 0;
        joinButton.Click += (_, _) => _join();

        var snooze20Button = CreateButton(
            "20 Sek.", Color.FromArgb(239, 247, 241),
            Color.FromArgb(49, 91, 63), Color.FromArgb(225, 239, 229));
        snooze20Button.SetBounds(
            horizontalMargin + joinWidth + gap, buttonY, snooze20Width, buttonHeight);
        snooze20Button.AccessibleName = "Erinnerung um 20 Sekunden verschieben";
        snooze20Button.TabIndex = 1;
        snooze20Button.Click += (_, _) => _snooze20();

        var snooze60Button = CreateButton(
            "1 Min.", Color.FromArgb(239, 247, 241),
            Color.FromArgb(49, 91, 63), Color.FromArgb(225, 239, 229));
        snooze60Button.SetBounds(
            horizontalMargin + joinWidth + gap + snooze20Width + gap,
            buttonY, snooze60Width, buttonHeight);
        snooze60Button.AccessibleName = "Erinnerung um eine Minute verschieben";
        snooze60Button.TabIndex = 2;
        snooze60Button.Click += (_, _) => _snooze60();

        var dismissButton = CreateButton(
            "Erledigt", Color.FromArgb(250, 252, 250),
            Color.FromArgb(139, 73, 73), Color.FromArgb(247, 237, 237),
            Color.FromArgb(230, 205, 205));
        dismissButton.SetBounds(
            horizontalMargin + joinWidth + gap + snooze20Width + gap + snooze60Width + gap,
            buttonY, dismissWidth, buttonHeight);
        dismissButton.AccessibleName = "Erinnerung bestätigen und schließen";
        dismissButton.TabIndex = 3;
        dismissButton.Click += (_, _) => _dismiss();

        var emergencyButton = new LinkLabel
        {
            Text = "Notausstieg  ·  Strg + Shift + F12",
            LinkColor = Color.FromArgb(103, 128, 110),
            ActiveLinkColor = Color.FromArgb(42, 105, 65),
            VisitedLinkColor = Color.FromArgb(103, 128, 110),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleRight,
            Size = new Size(270, 22),
            Location = new Point(contentWidth - 302, contentHeight - 40),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            TabIndex = 4
        };
        emergencyButton.AccessibleName = "Notausstieg aktivieren";
        emergencyButton.LinkClicked += (_, _) => _emergencyExit();

        contentPanel.Controls.AddRange(new Control[]
        {
            badge, screenBadge, title, detailsLabel, countdownSurface,
            joinButton, snooze20Button, snooze60Button, dismissButton, emergencyButton
        });

        FormClosing += (_, e) =>
        {
            if (!_allowClose)
            {
                e.Cancel = true;
            }
        };

        Shown += (_, _) =>
        {
            ActiveControl = hasMeetingLink ? joinButton : snooze20Button;
            BeginInvoke(new Action(() => FocusManager.RequestForeground(this)));
        };

        UpdateCountdown(DateTime.Now);
    }

    public void UpdateCountdown(DateTime now)
    {
        var remaining = _meeting.StartTime - now;
        if (remaining.TotalSeconds >= 0)
        {
            _countdownCaption.Text = "Bitte jetzt zum Meeting wechseln.";
            _countdownLabel.Text = FormatDuration(remaining);
        }
        else
        {
            _countdownCaption.Text = "Der Termin hat bereits begonnen.";
            _countdownLabel.Text = FormatDuration(remaining.Duration());
        }
    }

    public void CloseSafely()
    {
        _allowClose = true;
        Close();
    }

    private static string FormatDuration(TimeSpan span)
    {
        var totalSeconds = Math.Max(0, (int)span.TotalSeconds);
        var hours = totalSeconds / 3600;
        var minutes = (totalSeconds % 3600) / 60;
        var seconds = totalSeconds % 60;

        return hours > 0
            ? $"{hours:00}:{minutes:00}:{seconds:00}"
            : $"{minutes:00}:{seconds:00}";
    }

    private static Label CreateLabel(
        string text,
        float fontSize,
        int x,
        int y,
        int width,
        int height,
        Color color,
        bool bold,
        ContentAlignment alignment)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", fontSize,
                bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = color,
            BackColor = Color.Transparent,
            TextAlign = alignment,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            UseMnemonic = false,
            AutoSize = false
        };
    }

    private static RoundedButton CreateButton(
        string text,
        Color background,
        Color foreground,
        Color hover,
        Color? border = null)
    {
        return new RoundedButton(text, background, foreground, hover, border ?? background)
        {
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            Cursor = Cursors.Hand,
            TabStop = true,
            AccessibleRole = AccessibleRole.PushButton
        };
    }

    private static Region CreateRoundedRegion(Rectangle bounds, int radius)
    {
        using var path = CreateRoundedRectangle(bounds, radius);
        return new Region(path);
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = Math.Max(2, radius * 2);
        var arc = new Rectangle(bounds.X, bounds.Y, diameter, diameter);

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.X;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    private sealed class GlassSurfacePanel : Panel
    {
        private readonly int _radius;

        public GlassSurfacePanel(int radius)
        {
            _radius = radius;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            UpdateStyles();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRoundedRegion();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectangle(
                new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), _radius);
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(250, 255, 251),
                Color.FromArgb(220, 239, 225),
                35f);
            e.Graphics.FillPath(brush, path);

            using var highlight = new Pen(Color.FromArgb(230, 255, 255, 255), 1.4f);
            e.Graphics.DrawPath(highlight, path);

            using var sheen = new SolidBrush(Color.FromArgb(42, 255, 255, 255));
            e.Graphics.FillEllipse(sheen, ClientSize.Width - 190, -105, 230, 190);
        }

        private void UpdateRoundedRegion()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }

            var previous = Region;
            Region = CreateRoundedRegion(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), _radius);
            previous?.Dispose();
        }
    }

    private sealed class SolidCardPanel : Panel
    {
        private readonly int _radius;

        public SolidCardPanel(int radius)
        {
            _radius = radius;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            UpdateStyles();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRoundedRegion();
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectangle(
                new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), _radius);
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillPath(brush, path);

            using var border = new Pen(Color.FromArgb(235, 255, 255, 255), 1.2f);
            e.Graphics.DrawPath(border, path);
        }

        private void UpdateRoundedRegion()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }

            var previous = Region;
            Region = CreateRoundedRegion(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), _radius);
            previous?.Dispose();
        }
    }

    private sealed class RoundedGradientPanel : Panel
    {
        private readonly int _radius;
        private readonly Color _topColor;
        private readonly Color _bottomColor;

        public RoundedGradientPanel(Color topColor, Color bottomColor, int radius)
        {
            _topColor = topColor;
            _bottomColor = bottomColor;
            _radius = radius;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            UpdateStyles();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                var previous = Region;
                Region = CreateRoundedRegion(
                    new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), _radius);
                previous?.Dispose();
            }
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectangle(
                new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), _radius);
            using var brush = new LinearGradientBrush(
                ClientRectangle, _topColor, _bottomColor, 90f);
            e.Graphics.FillPath(brush, path);

            using var outline = new Pen(Color.FromArgb(220, 255, 255, 255), 1f);
            e.Graphics.DrawPath(outline, path);
        }
    }

    private sealed class RoundedButton : Button
    {
        private readonly Color _normalColor;
        private readonly Color _hoverColor;
        private readonly Color _borderColor;
        private bool _hovered;
        private bool _pressed;

        public RoundedButton(
            string text,
            Color background,
            Color foreground,
            Color hover,
            Color border)
        {
            Text = text;
            _normalColor = background;
            BackColor = background;
            ForeColor = foreground;
            _hoverColor = hover;
            _borderColor = border;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
            UpdateStyles();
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

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent?.BackColor ?? Color.White);

            var fill = !Enabled
                ? Color.FromArgb(232, 237, 233)
                : _pressed ? ControlPaint.Dark(_normalColor, 0.08f)
                : _hovered ? _hoverColor
                : _normalColor;

            using var path = CreateRoundedRectangle(
                new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), 14);
            using var brush = new SolidBrush(fill);
            using var border = new Pen(_borderColor, 1f);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(border, path);

            var textColor = Enabled ? ForeColor : Color.FromArgb(139, 151, 142);
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding);

            if (Focused && ShowFocusCues)
            {
                var focusBounds = Rectangle.Inflate(ClientRectangle, -5, -5);
                using var focusPen = new Pen(Color.FromArgb(170, 45, 140, 87), 1f)
                {
                    DashStyle = DashStyle.Dot
                };
                using var focusPath = CreateRoundedRectangle(focusBounds, 9);
                e.Graphics.DrawPath(focusPen, focusPath);
            }
        }
    }
}
