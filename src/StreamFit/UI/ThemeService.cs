using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace StreamFit.UI;

/// <summary>Follows the Windows light/dark setting and the system accent colour.</summary>
public static class ThemeService
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    /// <summary>Overrides the system theme/accent (screenshot mode only).</summary>
    public static bool? ForceDark { get; set; }

    public static bool IsDark()
    {
        if (ForceDark is { } f) return f;
        try
        {
            using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return k?.GetValue("AppsUseLightTheme") is int v && v == 0;
        }
        catch { return false; }
    }

    static Color SystemAccent()
    {
        if (ForceDark != null) return Color.FromRgb(0x00, 0x78, 0xD4);
        try
        {
            using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
            if (k?.GetValue("AccentColor") is int abgr)
                return Color.FromRgb((byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
        }
        catch { }
        return SystemParameters.WindowGlassColor;
    }

    static double Luminance(Color c) => (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;

    public static void Apply()
    {
        var app = Application.Current;
        bool dark = IsDark();
        app.Resources.MergedDictionaries[0] = new ResourceDictionary
        {
            Source = new Uri(dark ? "Themes/Dark.xaml" : "Themes/Light.xaml", UriKind.Relative)
        };

        var accent = SystemAccent();
        if (dark && Luminance(accent) < 0.35) accent = Blend(accent, Colors.White, 0.35);
        if (!dark && Luminance(accent) > 0.6) accent = Blend(accent, Colors.Black, 0.35);
        var on = Luminance(accent) > 0.6 ? Colors.Black : Colors.White;
        app.Resources["AccentBrush"] = Freeze(new SolidColorBrush(accent));
        app.Resources["OnAccentBrush"] = Freeze(new SolidColorBrush(on));

        foreach (Window w in app.Windows) ApplyTitleBar(w);
    }

    static Color Blend(Color a, Color b, double t) => Color.FromRgb(
        (byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));

    static Brush Freeze(SolidColorBrush b) { b.Freeze(); return b; }

    public static void ApplyTitleBar(Window w)
    {
        var h = new WindowInteropHelper(w).Handle;
        if (h == IntPtr.Zero) return;
        int dark = IsDark() ? 1 : 0;
        DwmSetWindowAttribute(h, 20, ref dark, sizeof(int));
    }
}
