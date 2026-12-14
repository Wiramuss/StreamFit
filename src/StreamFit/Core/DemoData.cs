using System.Collections.Generic;

namespace StreamFit.Core;

/// <summary>
/// Sample data used only by the hidden <c>--screenshots</c> mode so documentation images never
/// contain real machine data. Nothing here touches the display, the registry or the user's settings.
/// </summary>
public static class DemoData
{
    public static bool Active { get; set; }

    public static readonly DisplayMode Native = new(2560, 1440, 165);
    public static DisplayMode Current { get; set; } = Native;

    public const string DeviceName = "Samsung SM-S938B";
    public const string GpuName = "NVIDIA GeForce RTX 4070";

    public static IReadOnlyList<DisplayMode> Modes()
    {
        var list = new List<DisplayMode>();
        foreach (var hz in new[] { 165, 144, 120, 60 })
        {
            list.Add(new DisplayMode(2560, 1440, hz));
            list.Add(new DisplayMode(1920, 1080, hz));
        }
        foreach (var sug in ResolutionCalculator.Suggest(3120, 1440, Native.Width, Native.Height))
            foreach (var hz in new[] { 165, 120, 60 })
                list.Add(new DisplayMode(sug.Width, sug.Height, hz));
        return list;
    }
}
