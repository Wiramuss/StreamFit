using System;
using System.IO;

namespace StreamFit.Core;

/// <summary>Tiny rolling file logger (256 KB, one backup).</summary>
public static class Logger
{
    const long MaxBytes = 256 * 1024;
    static readonly object Gate = new();

    public static void Info(string message)
    {
        if (DemoData.Active) return;
        try
        {
            lock (Gate)
            {
                AppPaths.Ensure();
                var path = AppPaths.LogFile;
                var fi = new FileInfo(path);
                if (fi.Exists && fi.Length > MaxBytes)
                {
                    var old = path + ".old";
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(path, old);
                }
                File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            }
        }
        catch { /* logging must never break the app */ }
    }

    public static void Error(string message, Exception ex) => Info($"{message}: {ex.GetType().Name}: {ex.Message}");
}
