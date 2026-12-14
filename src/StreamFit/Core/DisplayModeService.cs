using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace StreamFit.Core;

/// <summary>Reads and changes the primary display mode through Win32 (works with any GPU vendor).</summary>
public static class DisplayModeService
{
    const int ENUM_CURRENT_SETTINGS = -1;
    const uint DM_BITSPERPEL = 0x00040000, DM_PELSWIDTH = 0x00080000, DM_PELSHEIGHT = 0x00100000, DM_DISPLAYFREQUENCY = 0x00400000;
    const uint CDS_UPDATEREGISTRY = 0x1, CDS_TEST = 0x2;
    const uint DISPLAY_DEVICE_PRIMARY_DEVICE = 0x4;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
        public ushort dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
        public uint dmFields;
        public int dmPositionX, dmPositionY;
        public uint dmDisplayOrientation, dmDisplayFixedOutput;
        public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
        public ushort dmLogPixels;
        public uint dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
        public uint dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct DISPLAY_DEVICE
    {
        public uint cb;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public uint StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool EnumDisplaySettings(string? deviceName, int modeNum, ref DEVMODE devMode);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int ChangeDisplaySettingsEx(string? deviceName, ref DEVMODE devMode, IntPtr hwnd, uint flags, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern bool EnumDisplayDevices(string? device, uint devNum, ref DISPLAY_DEVICE dd, uint flags);

    static DEVMODE NewDevMode()
    {
        var dm = new DEVMODE { dmDeviceName = "", dmFormName = "" };
        dm.dmSize = (ushort)Marshal.SizeOf<DEVMODE>();
        return dm;
    }

    /// <summary>Device name of the primary display, e.g. \\.\DISPLAY1 (null falls back to the default display).</summary>
    public static string? PrimaryDeviceName()
    {
        var dd = new DISPLAY_DEVICE { DeviceName = "", DeviceString = "", DeviceID = "", DeviceKey = "" };
        dd.cb = (uint)Marshal.SizeOf<DISPLAY_DEVICE>();
        for (uint i = 0; EnumDisplayDevices(null, i, ref dd, 0); i++)
            if ((dd.StateFlags & DISPLAY_DEVICE_PRIMARY_DEVICE) != 0) return dd.DeviceName;
        return null;
    }

    public static DisplayMode? GetCurrent()
    {
        if (DemoData.Active) return DemoData.Current;
        var dm = NewDevMode();
        if (!EnumDisplaySettings(PrimaryDeviceName(), ENUM_CURRENT_SETTINGS, ref dm)) return null;
        return new DisplayMode((int)dm.dmPelsWidth, (int)dm.dmPelsHeight, (int)dm.dmDisplayFrequency);
    }

    static List<DEVMODE> EnumAll()
    {
        var dev = PrimaryDeviceName();
        var list = new List<DEVMODE>();
        var dm = NewDevMode();
        for (int i = 0; EnumDisplaySettings(dev, i, ref dm); i++)
        {
            if (dm.dmBitsPerPel == 32) list.Add(dm);
            dm = NewDevMode();
        }
        return list;
    }

    public static IReadOnlyList<DisplayMode> GetModes() =>
        DemoData.Active ? DemoData.Modes() : EnumAll().Select(d => new DisplayMode((int)d.dmPelsWidth, (int)d.dmPelsHeight, (int)d.dmDisplayFrequency))
                 .Distinct().ToList();

    public static bool HasMode(int w, int h) => GetModes().Any(m => m.Width == w && m.Height == h);

    public static IReadOnlyList<int> RefreshRatesFor(int w, int h) =>
        GetModes().Where(m => m.Width == w && m.Height == h).Select(m => m.Refresh).Distinct().OrderByDescending(r => r).ToList();

    /// <summary>Finds the mode with the given size; refresh 0 or unavailable = highest available.</summary>
    public static DisplayMode? FindMode(int w, int h, int refresh)
    {
        var modes = GetModes().Where(m => m.Width == w && m.Height == h).ToList();
        if (modes.Count == 0) return null;
        if (refresh > 0 && modes.Any(m => m.Refresh == refresh)) return modes.First(m => m.Refresh == refresh);
        return modes.OrderByDescending(m => m.Refresh).First();
    }

    /// <summary>Largest resolution, then highest refresh.</summary>
    public static DisplayMode? Native() =>
        GetModes().OrderByDescending(m => (long)m.Width * m.Height).ThenByDescending(m => m.Refresh).Cast<DisplayMode?>().FirstOrDefault();

    public static bool Apply(DisplayMode mode, out string message)
    {
        if (DemoData.Active) { message = "demo mode"; return false; }
        var dev = PrimaryDeviceName();
        var dm = EnumAll().Where(d => d.dmPelsWidth == mode.Width && d.dmPelsHeight == mode.Height)
                          .OrderBy(d => Math.Abs((int)d.dmDisplayFrequency - mode.Refresh)).Cast<DEVMODE?>().FirstOrDefault();
        if (dm == null) { message = "mode not listed by the display driver"; return false; }
        var m = dm.Value;
        m.dmFields |= DM_PELSWIDTH | DM_PELSHEIGHT | DM_DISPLAYFREQUENCY | DM_BITSPERPEL;
        int test = ChangeDisplaySettingsEx(dev, ref m, IntPtr.Zero, CDS_TEST, IntPtr.Zero);
        if (test != 0) { message = $"driver rejected the mode (code {test})"; return false; }
        int r = ChangeDisplaySettingsEx(dev, ref m, IntPtr.Zero, CDS_UPDATEREGISTRY, IntPtr.Zero);
        message = r == 0 ? "ok" : $"ChangeDisplaySettingsEx returned {r}";
        return r == 0;
    }
}
