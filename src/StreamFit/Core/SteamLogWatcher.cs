using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace StreamFit.Core;

/// <summary>Tails Steam's streaming_log.txt and raises session start/end events.</summary>
public sealed class SteamLogWatcher : IDisposable
{
    CancellationTokenSource? _cts;
    Task? _task;

    public event Action<LogEvent>? EventRead;

    public bool Running => _cts != null;
    public bool LogFound { get; private set; }
    public string? LogPath { get; private set; }

    public static string? FindSteamPath()
    {
        try
        {
            using var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
            var p = k?.GetValue("SteamPath") as string;
            return string.IsNullOrWhiteSpace(p) ? null : p.Replace('/', '\\');
        }
        catch { return null; }
    }

    public static string? FindLogPath()
    {
        var steam = FindSteamPath();
        return steam == null ? null : Path.Combine(steam, "logs", "streaming_log.txt");
    }

    /// <summary>Last client device name found anywhere in the current log.</summary>
    public static string? ReadLastDevice(string? path = null)
    {
        path ??= FindLogPath();
        if (path == null || !File.Exists(path)) return null;
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var sr = new StreamReader(fs, Encoding.UTF8);
            return LogParser.FindLastDevice(ReadLines(sr));
        }
        catch (Exception ex) { Logger.Error("Reading last device failed", ex); return null; }
    }

    static System.Collections.Generic.IEnumerable<string> ReadLines(StreamReader sr)
    {
        string? l;
        while ((l = sr.ReadLine()) != null) yield return l;
    }

    public void Start()
    {
        if (_cts != null) return;
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        _task = Task.Run(() => Loop(token));
        Logger.Info("Watcher started");
    }

    public void Stop()
    {
        var cts = _cts;
        if (cts == null) return;
        _cts = null;
        cts.Cancel();
        try { _task?.Wait(2000); } catch { }
        cts.Dispose();
        Logger.Info("Watcher stopped");
    }

    void Loop(CancellationToken token)
    {
        long position = -1;           // -1 = not initialised: start at end of file
        string pending = "";
        var decoder = Encoding.UTF8.GetDecoder();
        string? lastPath = null;

        while (!token.IsCancellationRequested)
        {
            try
            {
                var path = FindLogPath();
                LogPath = path;
                if (path == null || !File.Exists(path))
                {
                    LogFound = false;
                    position = -1;
                }
                else
                {
                    LogFound = true;
                    if (path != lastPath) { position = -1; lastPath = path; }
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    if (position < 0) position = fs.Length;                       // start at the end on launch
                    else if (fs.Length < position) { position = 0; pending = ""; decoder.Reset(); } // Steam restarted

                    if (fs.Length > position)
                    {
                        fs.Seek(position, SeekOrigin.Begin);
                        var buf = new byte[Math.Min(fs.Length - position, 1 << 20)];
                        int n = fs.Read(buf, 0, buf.Length);
                        position += n;
                        var chars = new char[decoder.GetCharCount(buf, 0, n)];
                        int c = decoder.GetChars(buf, 0, n, chars, 0);
                        pending += new string(chars, 0, c);
                        int idx;
                        while ((idx = pending.IndexOf('\n')) >= 0)
                        {
                            var line = pending[..idx].TrimEnd('\r');
                            pending = pending[(idx + 1)..];
                            var ev = LogParser.Parse(line);
                            if (ev != null) Raise(ev);
                        }
                    }
                }
            }
            catch (Exception ex) { Logger.Error("Watcher loop error", ex); }

            if (token.WaitHandle.WaitOne(1000)) break;
        }
    }

    void Raise(LogEvent ev)
    {
        try { EventRead?.Invoke(ev); }
        catch (Exception ex) { Logger.Error("Event handler failed", ex); }
    }

    public void Dispose() => Stop();
}
