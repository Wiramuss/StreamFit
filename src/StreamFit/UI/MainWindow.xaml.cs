using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class MainWindow : Window
{
    UserControl? _status, _devices, _guide, _settings;

    public MainWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => ThemeService.ApplyTitleBar(this);
        Rebuild();
        App.Controller.Changed += () => Dispatcher.BeginInvoke(new Action(RefreshStatus));
    }

    public void Rebuild()
    {
        Tagline.Text = Loc.Get("App.Tagline");
        NavStatus.Content = Loc.Get("Nav.Status");
        NavDevices.Content = Loc.Get("Nav.Devices");
        NavGuide.Content = Loc.Get("Nav.Guide");
        NavSettings.Content = Loc.Get("Nav.Settings");
        _status = new StatusPage();
        _devices = new DevicesPage(this);
        _guide = new GuidePage(this);
        _settings = new SettingsPage();
        ShowCurrent();
        RefreshStatus();
    }

    public void GoToDevices() => NavDevices.IsChecked = true;

    void Nav_Checked(object sender, RoutedEventArgs e) => ShowCurrent();

    void ShowCurrent()
    {
        if (Host == null || _status == null) return;
        Host.Content = NavDevices.IsChecked == true ? _devices
                     : NavGuide.IsChecked == true ? _guide
                     : NavSettings.IsChecked == true ? _settings : _status;
    }

    public void RefreshStatus()
    {
        var watching = App.Controller.Watching;
        Dot.Fill = watching ? (Brush)FindResource("SuccessBrush") : (Brush)FindResource("SubtleBrush");
        WatchText.Text = watching
            ? (App.Controller.Active ? Loc.Format("Status.Active", App.Controller.Device ?? "?") : Loc.Get("Status.Watching"))
            : Loc.Get("Status.Paused");
        (_status as StatusPage)?.Refresh();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        var app = (App)Application.Current;
        if (!app.Exiting && App.Settings.CloseToTray)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnClosing(e);
        if (!app.Exiting) app.ExitApp();
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState == WindowState.Minimized && App.Settings.CloseToTray) Hide();
    }
}
