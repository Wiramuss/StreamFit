using System;
using System.Collections.Generic;

namespace StreamFit.Core;

/// <summary>Reacts to Steam session events: switches the display on start, restores it on end.</summary>
public sealed class SessionController : IDisposable
{
    readonly Func<AppSettings> _settings;
    readonly object _gate = new();
    readonly List<(DateTime Time, string Text)> _events = new();

    public SteamLogWatcher Watcher { get; } = new();

    public bool Active { get; private set; }
    public string? Device { get; private set; }
    public string? ProfileName { get; private set; }
    public DateTime? Since { get; private set; }
    public DisplayMode? Target { get; private set; }
    public bool Switched { get; private set; }
    public bool TestRunning { get; private set; }
    public bool Watching => DemoData.Active || Watcher.Running;

    public event Action? Changed;

    public SessionController(Func<AppSettings> settings)
    {
        _settings = settings;
        Watcher.EventRead += HandleEvent;
    }

    public IReadOnlyList<(DateTime Time, string Text)> Events
    {
        get { lock (_gate) return _events.ToArray(); }
    }

    void AddEvent(string text)
    {
        Logger.Info(text);
        lock (_gate)
        {
            _events.Insert(0, (DateTime.Now, text));
            if (_events.Count > 50) _events.RemoveAt(_events.Count - 1);
        }
    }

    void RaiseChanged() => Changed?.Invoke();

    /// <summary>Fills in a sample "streaming" session for documentation screenshots (demo mode only).</summary>
    public void LoadDemo(DisplayMode target, DateTime since)
    {
        lock (_gate)
        {
            _events.Clear();
            void Add(int minutesAfter, string text) => _events.Insert(0, (since.AddMinutes(minutesAfter).AddSeconds(minutesAfter % 7), text));
            Add(-95, Loc.Format("Event.SessionStarted", DemoData.DeviceName));
            Add(-95, Loc.Format("Event.Switched", target.ToString()));
            Add(-41, Loc.Get("Event.SessionEnded"));
            Add(-41, Loc.Format("Event.Restored", DemoData.Native.ToString()));
            Add(0, Loc.Format("Event.SessionStarted", DemoData.DeviceName));
            Add(0, Loc.Format("Event.Switched", target.ToString()));
            Active = true; Switched = true; Device = DemoData.DeviceName; Since = since;
            ProfileName = "Samsung Galaxy S25 Ultra"; Target = target;
        }
    }

    public void StartWatching() { Watcher.Start(); RaiseChanged(); }

    public void StopWatching()
    {
        Watcher.Stop();
        lock (_gate) EndSession(Loc.Get("Event.WatchPaused"));
        RaiseChanged();
    }

    public void HandleEvent(LogEvent e)
    {
        lock (_gate)
        {
            if (e.Kind == LogEventKind.Start) BeginSession(e.Device);
            else EndSession(Loc.Get("Event.SessionEnded"));
        }
        RaiseChanged();
    }

    void BeginSession(string? device)
    {
        if (Active)
        {
            if (!string.IsNullOrEmpty(device)) Device = device;   // idempotent
            return;
        }
        var cur = DisplayModeService.GetCurrent();
        var profile = ProfileService.Match(_settings().Profiles, device);
        Device = device; Since = DateTime.Now; Active = true; Switched = false; Target = null;
        ProfileName = profile?.Name;
        AddEvent(Loc.Format("Event.SessionStarted", device ?? "?"));

        if (profile == null) { AddEvent(Loc.Get("Event.NoProfile")); return; }
        if (cur == null) { AddEvent(Loc.Get("Event.NoCurrentMode")); return; }

        var target = DisplayModeService.FindMode(profile.TargetWidth, profile.TargetHeight, profile.RefreshRate);
        if (target == null)
        {
            AddEvent(Loc.Format("Event.ModeMissing", $"{profile.TargetWidth}×{profile.TargetHeight}"));
            return;
        }
        Target = target;

        // Remember what to go back to. A leftover state file (crash) is the true original.
        var existing = StateStore.Load();
        if (existing == null)
        {
            var restore = (cur.Value.Width == target.Value.Width && cur.Value.Height == target.Value.Height)
                ? DisplayModeService.Native() ?? cur.Value
                : cur.Value;
            StateStore.Save(new SavedState { Width = restore.Width, Height = restore.Height, Refresh = restore.Refresh, Reason = "session" });
        }

        if (DisplayModeService.Apply(target.Value, out var msg))
        {
            Switched = true;
            AddEvent(Loc.Format("Event.Switched", target.Value.ToString()));
        }
        else
        {
            AddEvent(Loc.Format("Event.SwitchFailed", msg));
            if (existing == null) StateStore.Delete();
        }
    }

    void EndSession(string reason)
    {
        if (!Active) return;
        AddEvent(reason);
        RestoreFromState();
        Active = false; Switched = false; Device = null; Since = null; Target = null; ProfileName = null;
    }

    /// <summary>Applies the saved mode (if any) and deletes the state file on success.</summary>
    bool RestoreFromState()
    {
        var st = StateStore.Load();
        if (st == null) return true;
        var mode = DisplayModeService.FindMode(st.Width, st.Height, st.Refresh) ?? DisplayModeService.Native();
        if (mode != null && DisplayModeService.Apply(mode.Value, out var msg))
        {
            StateStore.Delete();
            AddEvent(Loc.Format("Event.Restored", mode.Value.ToString()));
            return true;
        }
        AddEvent(Loc.Format("Event.RestoreFailed", $"{st.Width}×{st.Height}"));
        return false;
    }

    /// <summary>On launch: if a previous run died mid-session, put the display back.</summary>
    public void RestoreOnStartup()
    {
        lock (_gate)
        {
            if (StateStore.Load() != null) { Logger.Info("Leftover state found at startup"); RestoreFromState(); }
        }
        RaiseChanged();
    }

    /// <summary>Tray / button: always leaves the display at a sane mode.</summary>
    public void RestoreNow()
    {
        lock (_gate)
        {
            if (StateStore.Load() != null) RestoreFromState();
            else
            {
                var native = DisplayModeService.Native();
                var cur = DisplayModeService.GetCurrent();
                if (native != null && cur != null && (native.Value.Width != cur.Value.Width || native.Value.Height != cur.Value.Height))
                {
                    if (DisplayModeService.Apply(native.Value, out _)) AddEvent(Loc.Format("Event.Restored", native.Value.ToString()));
                }
                else AddEvent(Loc.Get("Event.AlreadyNormal"));
            }
            Active = false; Switched = false; Device = null; Since = null; Target = null; ProfileName = null;
        }
        RaiseChanged();
    }

    /// <summary>Switches to the target for a safe test; the caller must call EndTest() (10 s later).</summary>
    public bool StartTest(int w, int h, int refresh)
    {
        lock (_gate)
        {
            if (Active || TestRunning) return false;
            var cur = DisplayModeService.GetCurrent();
            var target = DisplayModeService.FindMode(w, h, refresh);
            if (cur == null || target == null) return false;
            if (StateStore.Load() == null)
                StateStore.Save(new SavedState { Width = cur.Value.Width, Height = cur.Value.Height, Refresh = cur.Value.Refresh, Reason = "test" });
            if (!DisplayModeService.Apply(target.Value, out var msg))
            {
                AddEvent(Loc.Format("Event.SwitchFailed", msg));
                StateStore.Delete();
                return false;
            }
            TestRunning = true;
            AddEvent(Loc.Format("Event.TestStarted", target.Value.ToString()));
        }
        RaiseChanged();
        return true;
    }

    public void EndTest()
    {
        lock (_gate)
        {
            if (!TestRunning) return;
            TestRunning = false;
            RestoreFromState();
        }
        RaiseChanged();
    }

    /// <summary>Called on application exit.</summary>
    public void Shutdown()
    {
        Watcher.Stop();
        lock (_gate)
        {
            TestRunning = false;
            if (Active || StateStore.Load() != null) { RestoreFromState(); Active = false; }
        }
    }

    public void Dispose() => Watcher.Dispose();
}
