using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace StreamFit.Core;

public enum LogEventKind { Start, End }

public sealed record LogEvent(LogEventKind Kind, string? Device);

/// <summary>Parses lines of Steam's streaming_log.txt.</summary>
public static class LogParser
{
    static readonly Regex StartRx = new(@"Streaming started to (.+?) at \d", RegexOptions.Compiled);
    const string EndMarker = "Restoring default audio device";

    public static LogEvent? Parse(string? line)
    {
        if (string.IsNullOrEmpty(line)) return null;
        var m = StartRx.Match(line);
        if (m.Success) return new LogEvent(LogEventKind.Start, m.Groups[1].Value.Trim());
        if (line.Contains(EndMarker)) return new LogEvent(LogEventKind.End, null);
        return null;
    }

    /// <summary>Returns the client name of the last "Streaming started to" line, or null.</summary>
    public static string? FindLastDevice(IEnumerable<string> lines)
    {
        string? last = null;
        foreach (var l in lines)
        {
            var m = StartRx.Match(l);
            if (m.Success) last = m.Groups[1].Value.Trim();
        }
        return last;
    }
}
