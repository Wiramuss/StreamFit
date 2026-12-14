using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class SettingsPage : UserControl
{
    readonly string[] _langCodes = { "auto", "en", "tr" };
    bool _loading = true;

    public SettingsPage()
    {
        InitializeComponent();
        LangBox.Items.Add(Loc.Get("Settings.Language.Auto"));
        LangBox.Items.Add("English");
        LangBox.Items.Add("Türkçe");
        LangBox.SelectedIndex = System.Array.IndexOf(_langCodes, App.Settings.Language) is var i and >= 0 ? i : 0;
        StartupSwitch.IsChecked = !DemoData.Active && StartupService.IsEnabled();
        TraySwitch.IsChecked = App.Settings.CloseToTray;
        DataPath.Text = DemoData.Active ? @"%APPDATA%\StreamFit" : AppPaths.Dir;
        var v = Assembly.GetExecutingAssembly().GetName().Version;
        AboutText.Text = Loc.Format("Settings.AboutText", v == null ? "1.0.0" : $"{v.Major}.{v.Minor}.{v.Build}");
        _loading = false;
    }

    void Lang_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || LangBox.SelectedIndex < 0) return;
        App.Settings.Language = _langCodes[LangBox.SelectedIndex];
        App.SaveSettings();
        ((App)Application.Current).ApplyLanguage();
    }

    void Startup_Click(object sender, RoutedEventArgs e)
    {
        bool on = StartupSwitch.IsChecked == true;
        StartupService.Set(on);
        App.Settings.StartWithWindows = on;
        App.SaveSettings();
    }

    void Tray_Click(object sender, RoutedEventArgs e)
    {
        App.Settings.CloseToTray = TraySwitch.IsChecked == true;
        App.SaveSettings();
    }

    void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        AppPaths.Ensure();
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{AppPaths.Dir}\"") { UseShellExecute = true });
    }
}
