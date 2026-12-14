using System;
using System.Linq;
using System.Threading;
using System.Windows;
using Microsoft.Win32;
using StreamFit.Core;
using StreamFit.UI;

namespace StreamFit;

public partial class App : Application
{
    const string MutexName = @"Local\StreamFit.SingleInstance";
    const string ShowEventName = @"Local\StreamFit.Show";

    Mutex? _mutex;
    EventWaitHandle? _showEvent;
    TrayService? _tray;
    MainWindow? _main;
    bool _exiting;

    public static AppSettings Settings { get; private set; } = new();
    public static SessionController Controller { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Hidden documentation mode: no mutex, watcher, tray, autostart or display change.
        int shot = Array.IndexOf(e.Args, "--screenshots");
        if (shot >= 0)
        {
            var outDir = shot + 1 < e.Args.Length ? e.Args[shot + 1] : "screenshots";
            _exiting = true;
            try { ScreenshotMode.Run(System.IO.Path.GetFullPath(outDir)); }
            catch (Exception ex) { Console.Error.WriteLine(ex); }
            Shutdown();
            return;
        }

        _mutex = new Mutex(true, MutexName, out bool first);
        if (!first)
        {
            try { EventWaitHandle.OpenExisting(ShowEventName).Set(); } catch { }
            Shutdown();
            return;
        }

        DispatcherUnhandledException += (_, ex) => { Logger.Error("Unhandled UI exception", ex.Exception); ex.Handled = true; };

        Settings = SettingsStore.Load();
        if (Settings.Profiles.Count == 0) Settings.Profiles.AddRange(DefaultProfiles());
        Settings.StartWithWindows = StartupService.IsEnabled();
        SettingsStore.Save(Settings);
        Loc.Initialize(Settings.Language);
        ThemeService.Apply();
        SystemEvents.UserPreferenceChanged += (_, _) => Dispatcher.BeginInvoke(new Action(ThemeService.Apply));
        SessionEnding += (_, _) => Controller.Shutdown();

        Controller = new SessionController(() => Settings);
        Controller.RestoreOnStartup();
        if (Settings.WatcherEnabled) Controller.StartWatching();

        _tray = new TrayService(ShowMain, TogglePause, () => Controller.Watching, () => Controller.RestoreNow(), ExitApp);

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        var t = new Thread(() =>
        {
            while (_showEvent.WaitOne()) Dispatcher.BeginInvoke(new Action(ShowMain));
        }) { IsBackground = true };
        t.Start();

        _main = new MainWindow();
        if (!e.Args.Contains("--minimized")) ShowMain();
        Logger.Info("StreamFit started");
    }

    static DeviceProfile[] DefaultProfiles()
    {
        var native = DisplayModeService.Native();
        int nw = native?.Width ?? 1920, nh = native?.Height ?? 1080;
        var s = ResolutionCalculator.Suggest(3120, 1440, nw, nh);
        var first = s.Count > 0 ? s[0] : new Suggestion(1920, 888, 2.1667, 0);
        return new[]
        {
            new DeviceProfile { Name = "Samsung Galaxy S25 Ultra", ScreenWidth = 3120, ScreenHeight = 1440, TargetWidth = first.Width, TargetHeight = first.Height }
        };
    }

    internal static void UseDemo(AppSettings settings, SessionController controller)
    {
        Settings = settings;
        Controller = controller;
    }

    public static void SaveSettings() => SettingsStore.Save(Settings);

    void ShowMain()
    {
        if (_main == null) return;
        _main.Show();
        if (_main.WindowState == WindowState.Minimized) _main.WindowState = WindowState.Normal;
        _main.Activate();
    }

    void TogglePause()
    {
        if (Controller.Watching) Controller.StopWatching(); else Controller.StartWatching();
        Settings.WatcherEnabled = Controller.Watching;
        SaveSettings();
        _main?.RefreshStatus();
    }

    public void ApplyLanguage()
    {
        Loc.Initialize(Settings.Language);
        _tray?.Rebuild();
        _main?.Rebuild();
    }

    public void RefreshTray() => _tray?.Rebuild();

    public bool Exiting => _exiting;

    public void ExitApp()
    {
        if (_exiting) return;
        _exiting = true;
        Controller.Shutdown();
        _tray?.Dispose();
        Logger.Info("StreamFit exited");
        _main?.Close();
        Shutdown();
    }

    public static void ShowGpuGuide(Window owner, DeviceProfile profile)
    {
        var w = new GpuGuideWindow(profile) { Owner = owner };
        w.ShowDialog();
    }
}
