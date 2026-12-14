using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using StreamFit.Core;

namespace StreamFit.UI;

/// <summary>
/// Hidden command-line mode: <c>StreamFit.exe --screenshots &lt;outdir&gt;</c> renders every page in
/// both themes and both languages from sample data, then exits. It never starts the watcher, tray,
/// single-instance mutex or autostart, and never changes the display.
/// </summary>
internal static class ScreenshotMode
{
    const int Width = 1100, Height = 720, Scale = 2;

    public static void Run(string outDir)
    {
        DemoData.Active = true;
        var tempDir = Path.Combine(Path.GetTempPath(), "StreamFit-demo-" + Guid.NewGuid().ToString("N"));
        AppPaths.Dir = tempDir;   // keep every file operation away from the real settings folder
        Directory.CreateDirectory(outDir);

        try
        {
            foreach (var lang in new[] { "en", "tr" })
            foreach (var dark in new[] { true, false })
                RenderSet(outDir, lang, dark);
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    static void RenderSet(string outDir, string lang, bool dark)
    {
        var culture = CultureInfo.GetCultureInfo(lang == "tr" ? "tr-TR" : "en-US");
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;

        Loc.Initialize(lang);
        ThemeService.ForceDark = dark;
        ThemeService.Apply();

        var settings = new AppSettings { CloseToTray = true, Language = lang, StartWithWindows = false };
        settings.Profiles.Add(new DeviceProfile { Name = "Samsung Galaxy S25 Ultra", ScreenWidth = 3120, ScreenHeight = 1440, DeviceMatch = "SM-S938B" });
        settings.Profiles.Add(new DeviceProfile { Name = "Samsung Galaxy Tab S10 Ultra", ScreenWidth = 2960, ScreenHeight = 1848, DeviceMatch = "SM-X926B" });
        settings.Profiles.Add(new DeviceProfile { Name = "Google Pixel 9 Pro", ScreenWidth = 2856, ScreenHeight = 1280, DeviceMatch = "Pixel 9" });

        var sug = ResolutionCalculator.Suggest(3120, 1440, DemoData.Native.Width, DemoData.Native.Height);
        var first = sug[0];
        settings.Profiles[0].TargetWidth = first.Width; settings.Profiles[0].TargetHeight = first.Height; settings.Profiles[0].RefreshRate = 165;
        foreach (var p in settings.Profiles.GetRange(1, 2))
        {
            var s = ResolutionCalculator.Suggest(p.ScreenWidth, p.ScreenHeight, DemoData.Native.Width, DemoData.Native.Height);
            p.TargetWidth = s[0].Width; p.TargetHeight = s[0].Height;
        }

        var target = new DisplayMode(first.Width, first.Height, 165);
        DemoData.Current = target;
        var controller = new SessionController(() => settings);
        controller.LoadDemo(target, DateTime.Today.AddHours(20).AddMinutes(42).AddSeconds(18));
        App.UseDemo(settings, controller);

        var main = new MainWindow();
        Prepare(main);
        main.Show();

        var tag = $"{(dark ? "dark" : "light")}-{lang}";
        var pages = new (string Name, System.Windows.Controls.RadioButton Nav)[]
        {
            ("status", main.NavStatus), ("devices", main.NavDevices), ("guide", main.NavGuide), ("settings", main.NavSettings),
        };
        foreach (var (name, nav) in pages)
        {
            nav.IsChecked = true;
            Save(main, Path.Combine(outDir, $"{name}-{tag}.png"));
        }

        var gpu = new GpuGuideWindow(settings.Profiles[0]) { Owner = main };
        Prepare(gpu, 640, 750);
        gpu.Show();
        Save(gpu, Path.Combine(outDir, $"gpu-guide-{tag}.png"));
        gpu.Close();
        main.Close();
    }

    static void Prepare(Window w, double width = Width, double height = Height)
    {
        w.WindowStyle = WindowStyle.None;
        w.ResizeMode = ResizeMode.NoResize;
        w.ShowInTaskbar = false;
        w.ShowActivated = false;
        w.WindowStartupLocation = WindowStartupLocation.Manual;
        w.Left = -32000; w.Top = -32000;
        w.MinWidth = 0; w.MinHeight = 0;
        w.Width = width; w.Height = height;
    }

    static void Pump()
    {
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
    }

    static void Save(Window w, string path)
    {
        Pump(); w.UpdateLayout(); Pump();
        int pw = (int)Math.Round(w.ActualWidth * Scale), ph = (int)Math.Round(w.ActualHeight * Scale);
        var rtb = new RenderTargetBitmap(pw, ph, 96.0 * Scale, 96.0 * Scale, PixelFormats.Pbgra32);
        rtb.Render(w);
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(rtb));
        using var fs = File.Create(path);
        enc.Save(fs);
    }
}
