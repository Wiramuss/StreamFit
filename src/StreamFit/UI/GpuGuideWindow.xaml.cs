using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class GpuGuideWindow : Window
{
    readonly DeviceProfile _profile;
    readonly GpuVendor[] _vendors = { GpuVendor.Nvidia, GpuVendor.Amd, GpuVendor.Intel, GpuVendor.Unknown };
    bool _loading = true;
    DispatcherTimer? _timer;
    int _left;

    public GpuGuideWindow(DeviceProfile profile)
    {
        _profile = profile;
        InitializeComponent();
        SourceInitialized += (_, _) => ThemeService.ApplyTitleBar(this);

        Intro.Text = Loc.Format("Gpu.Intro", profile.TargetWidth, profile.TargetHeight);
        VendorBox.Items.Add(Loc.Get("Gpu.Nvidia"));
        VendorBox.Items.Add(Loc.Get("Gpu.Amd"));
        VendorBox.Items.Add(Loc.Get("Gpu.Intel"));
        VendorBox.Items.Add(Loc.Get("Gpu.Other"));

        var (vendor, name) = GpuInfo.Detect();
        Detected.Text = vendor == GpuVendor.Unknown ? Loc.Get("Gpu.Unknown") : Loc.Format("Gpu.Detected", name);
        VendorBox.SelectedIndex = Math.Max(0, Array.IndexOf(_vendors, vendor));
        _loading = false;
        RebuildSteps();
        UpdateBadge();
    }

    GpuVendor Vendor => _vendors[Math.Max(0, VendorBox.SelectedIndex)];

    int Hz()
    {
        if (_profile.RefreshRate > 0) return _profile.RefreshRate;
        var cur = DisplayModeService.GetCurrent();
        return cur is { Refresh: > 1 } ? cur.Value.Refresh : 60;
    }

    void Vendor_Changed(object sender, SelectionChangedEventArgs e) { if (!_loading) RebuildSteps(); }

    void RebuildSteps()
    {
        Steps.Children.Clear();
        var key = Vendor switch { GpuVendor.Nvidia => "Gpu.Nvidia.Steps", GpuVendor.Amd => "Gpu.Amd.Steps", GpuVendor.Intel => "Gpu.Intel.Steps", _ => "Gpu.Other.Steps" };
        var steps = Loc.Get(key).Split('|');
        for (int i = 0; i < steps.Length; i++)
        {
            var text = string.Format(steps[i], _profile.TargetWidth, _profile.TargetHeight, Hz());
            var row = new Grid { Margin = new Thickness(0, i == 0 ? 0 : 12, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var num = new Border
            {
                Width = 24, Height = 24, CornerRadius = new CornerRadius(12), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
                Background = (Brush)FindResource("SelectedBrush"),
                Child = new TextBlock { Text = (i + 1).ToString(), FontSize = 12, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
            };
            var tb = new TextBlock { Text = text, LineHeight = 21, Margin = new Thickness(0, 1, 0, 0) };
            Grid.SetColumn(tb, 1);
            row.Children.Add(num); row.Children.Add(tb);
            Steps.Children.Add(row);
        }
        StoreBtn.Visibility = Vendor is GpuVendor.Nvidia or GpuVendor.Intel ? Visibility.Visible : Visibility.Collapsed;
    }

    void UpdateBadge()
    {
        bool ok = DisplayModeService.HasMode(_profile.TargetWidth, _profile.TargetHeight);
        BadgeText.Text = Loc.Get(ok ? "Devices.Available" : "Devices.NotAdded");
        Badge.Background = (Brush)FindResource(ok ? "SuccessSoftBrush" : "WarnSoftBrush");
        BadgeText.Foreground = (Brush)FindResource(ok ? "SuccessBrush" : "WarnBrush");
    }

    void Store_Click(object sender, RoutedEventArgs e)
    {
        // NVIDIA Control Panel; the Intel app has a different id, so fall back to a store search for it.
        var uri = Vendor == GpuVendor.Nvidia
            ? "ms-windows-store://pdp/?ProductId=9NF8H0H7WMLT"
            : "ms-windows-store://search/?query=Intel%20Graphics%20Command%20Center";
        try { Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true }); }
        catch (Exception ex) { Logger.Error("Opening Microsoft Store failed", ex); }
    }

    void Recheck_Click(object sender, RoutedEventArgs e) => UpdateBadge();

    void Test_Click(object sender, RoutedEventArgs e)
    {
        TestStatus.Visibility = Visibility.Visible;
        if (App.Controller.Active || App.Controller.TestRunning) { TestStatus.Text = Loc.Get("Devices.TestBusy"); return; }
        if (!DisplayModeService.HasMode(_profile.TargetWidth, _profile.TargetHeight)
            || !App.Controller.StartTest(_profile.TargetWidth, _profile.TargetHeight, _profile.RefreshRate))
        {
            TestStatus.Text = Loc.Get("Devices.TestMissing");
            return;
        }
        TestBtn.IsEnabled = false;
        _left = 10;
        TestStatus.Text = Loc.Format("Devices.Reverting", _left);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) =>
        {
            _left--;
            if (_left > 0) { TestStatus.Text = Loc.Format("Devices.Reverting", _left); return; }
            _timer!.Stop();
            App.Controller.EndTest();
            TestBtn.IsEnabled = true;
            TestStatus.Text = Loc.Get("Devices.TestDone");
        };
        _timer.Start();
    }

    void Close_Click(object sender, RoutedEventArgs e) => Close();

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        if (_timer is { IsEnabled: true }) { _timer.Stop(); App.Controller.EndTest(); }
    }
}
