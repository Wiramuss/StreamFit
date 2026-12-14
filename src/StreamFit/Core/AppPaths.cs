using System;
using System.IO;

namespace StreamFit.Core;

public static class AppPaths
{
    /// <summary>Data folder. Settable so tests can redirect it.</summary>
    public static string Dir { get; set; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StreamFit");

    public static string Settings => Path.Combine(Dir, "settings.json");
    public static string State => Path.Combine(Dir, "state.json");
    public static string LogFile => Path.Combine(Dir, "streamfit.log");
    public static string UserPresets => Path.Combine(Dir, "presets.json");

    public static void Ensure() => Directory.CreateDirectory(Dir);
}
