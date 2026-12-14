using System;
using Microsoft.Win32;

namespace StreamFit.Core;

public static class StartupService
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string ValueName = "StreamFit";

    public static bool IsEnabled()
    {
        using var k = Registry.CurrentUser.OpenSubKey(RunKey);
        return k?.GetValue(ValueName) != null;
    }

    public static void Set(bool enabled)
    {
        try
        {
            using var k = Registry.CurrentUser.CreateSubKey(RunKey);
            if (enabled)
            {
                var exe = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exe)) k.SetValue(ValueName, $"\"{exe}\" --minimized");
            }
            else k.DeleteValue(ValueName, false);
        }
        catch (Exception ex) { Logger.Error("Updating autostart failed", ex); }
    }
}
