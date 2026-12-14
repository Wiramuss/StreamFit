using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class StatusPage : UserControl
{
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };

    public StatusPage()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => Refresh();
        Loaded += (_, _) => { _timer.Start(); Refresh(); };
        Unloaded += (_, _) => _timer.Stop();
    }

    public void Refresh()
    {
        var c = App.Controller;
        WatchSwitch.IsChecked = c.Watching;

        bool found = DemoData.Active || c.Watcher.LogFound;
        LogDot.Fill = (Brush)FindResource(found ? "SuccessBrush" : "WarnBrush");
        LogText.Text = Loc.Get(found ? "Status.LogFound" : "Status.LogMissing");

        var cur = DisplayModeService.GetCurrent();
        var native = DisplayModeService.Native();
        CurrentText.Text = cur?.ToString() ?? "—";
        NativeText.Text = native?.ToString() ?? "—";

        if (c.TestRunning)
        {
            SessionTitle.Text = Loc.Get("Status.TestRunning");
            SessionDetail.Text = "";
        }
        else if (c.Active)
        {
            SessionTitle.Text = Loc.Format("Status.Active", c.Device ?? "?");
            var lines = new[]
            {
                c.Since is { } s ? Loc.Format("Status.Since", s.ToString("t")) : "",
                c.ProfileName != null ? Loc.Format("Status.ProfileUsed", c.ProfileName) : "",
                c.Switched && c.Target is { } t ? Loc.Format("Status.TargetUsed", t.ToString()) : Loc.Get("Status.NotSwitched"),
            };
            SessionDetail.Text = string.Join(Environment.NewLine, lines.Where(l => l.Length > 0));
        }
        else
        {
            SessionTitle.Text = Loc.Get("Status.Idle");
            SessionDetail.Text = "";
        }
        SessionDetail.Visibility = SessionDetail.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;

        var ev = c.Events.Take(12).Select(e => new { Time = e.Time.ToString("T"), e.Text }).ToList();
        EventList.ItemsSource = ev;
        NoEvents.Visibility = ev.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    void WatchSwitch_Click(object sender, RoutedEventArgs e)
    {
        if (WatchSwitch.IsChecked == true) App.Controller.StartWatching(); else App.Controller.StopWatching();
        App.Settings.WatcherEnabled = App.Controller.Watching;
        App.SaveSettings();
        ((App)Application.Current).RefreshTray();
        Refresh();
    }

    void Restore_Click(object sender, RoutedEventArgs e)
    {
        App.Controller.RestoreNow();
        Refresh();
    }
}
