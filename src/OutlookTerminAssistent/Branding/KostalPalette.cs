using DrawingColor = System.Drawing.Color;
using MediaColor = System.Windows.Media.Color;

namespace OutlookTerminAssistent.Branding;

/// <summary>
/// Central color tokens for the dedicated KOSTAL visual edition.
/// The supplied KOSTAL HEX values remain unchanged; derived colors are only
/// used for interaction states and accessible text contrast.
/// </summary>
internal static class KostalPalette
{
    public static readonly DrawingColor BlueDark = DrawingColor.FromArgb(75, 115, 165);
    public static readonly DrawingColor BlueMedium = DrawingColor.FromArgb(140, 175, 210);
    public static readonly DrawingColor BlueLight = DrawingColor.FromArgb(210, 227, 235);

    public static readonly DrawingColor Black = DrawingColor.FromArgb(0, 0, 0);
    public static readonly DrawingColor Surface = DrawingColor.FromArgb(255, 255, 255);
    public static readonly DrawingColor GrayDark = DrawingColor.FromArgb(130, 135, 135);
    public static readonly DrawingColor GrayMedium = DrawingColor.FromArgb(200, 205, 205);
    public static readonly DrawingColor GrayLight = DrawingColor.FromArgb(235, 237, 237);

    // Dark neutral text is used on pale brand surfaces to preserve WCAG AA contrast.
    public static readonly DrawingColor Text = DrawingColor.FromArgb(31, 42, 52);
    public static readonly DrawingColor MutedText = DrawingColor.FromArgb(80, 92, 102);

    public static readonly DrawingColor BlueDarkHover = DrawingColor.FromArgb(63, 101, 147);
    public static readonly DrawingColor BlueDarkPressed = DrawingColor.FromArgb(53, 87, 128);
    public static readonly DrawingColor BlueLightHover = DrawingColor.FromArgb(192, 215, 232);
    public static readonly DrawingColor BlueLightPressed = DrawingColor.FromArgb(140, 175, 210);
    public static readonly DrawingColor Dimmer = DrawingColor.FromArgb(13, 30, 48);

    public static MediaColor BlueDarkMedia { get; } = MediaColor.FromRgb(75, 115, 165);
}
