using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class DevicesPage : UserControl
{
    readonly MainWindow _main;
    readonly ObservableCollection<DeviceProfile> _items;
    readonly List<PhonePreset> _presets = ProfileService.LoadPresets();
    readonly List<int> _refreshValues = new();
    bool _loading;
    DeviceProfile? Cur => ProfileList.SelectedItem as DeviceProfile;

    public DevicesPage(MainWindow main)
    {
        _main = main;
        InitializeComponent();
        _items = new ObservableCollection<DeviceProfile>(App.Settings.Profiles);
        ProfileList.ItemsSource = _items;

        foreach (var p in _presets) PresetBox.Items.Add($"{p.Name}  ({p.Width}×{p.Height})");
        PresetBox.Items.Add(Loc.Get("Devices.Custom"));

        ProfileList.SelectedIndex = _items.Count > 0 ? 0 : -1;
        UpdateEmpty();
        Loaded += (_, _) => { if (Cur != null) { RebuildSuggestions(); UpdateBadge(); } };
    }

    void UpdateEmpty()
    {
        bool has = Cur != null;
        EditorBody.Visibility = has ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Visibility = has ? Visibility.Collapsed : Visibility.Visible;
        DelBtn.IsEnabled = has;
    }

    static int ParseInt(string s) => int.TryParse(s.Trim(), out var v) && v > 0 ? v : 0;

    void Profile_Selected(object sender, SelectionChangedEventArgs e)
    {
        UpdateEmpty();
        var p = Cur;
        if (p == null) return;
        _loading = true;
        NameBox.Text = p.Name;
        ScrW.Text = p.ScreenWidth.ToString();
        ScrH.Text = p.ScreenHeight.ToString();
        MatchBox.Text = p.DeviceMatch;
        TgtW.Text = p.TargetWidth.ToString();
        TgtH.Text = p.TargetHeight.ToString();
        SelectPresetFor(p);
        _loading = false;
        RebuildSuggestions();
        RebuildRefresh();
        UpdateBadge();
        TestStatus.Visibility = Visibility.Collapsed;
    }

    void SelectPresetFor(DeviceProfile p)
    {
        int idx = _presets.FindIndex(x => x.Width == p.ScreenWidth && x.Height == p.ScreenHeight && p.Name.StartsWith(x.Name));
        PresetBox.SelectedIndex = idx >= 0 ? idx : PresetBox.Items.Count - 1;
    }

    // ---- editing -------------------------------------------------------

    void Commit()
    {
        var p = Cur;
        if (p == null || _loading) return;
        p.Name = NameBox.Text;
        p.ScreenWidth = ParseInt(ScrW.Text);
        p.ScreenHeight = ParseInt(ScrH.Text);
        p.DeviceMatch = MatchBox.Text.Trim();
        p.TargetWidth = ParseInt(TgtW.Text);
        p.TargetHeight = ParseInt(TgtH.Text);
        p.RefreshRate = RefreshBox.SelectedIndex >= 0 && RefreshBox.SelectedIndex < _refreshValues.Count ? _refreshValues[RefreshBox.SelectedIndex] : 0;
        App.Settings.Profiles = _items.ToList();
        App.SaveSettings();
    }

    void Field_Changed(object sender, TextChangedEventArgs e) => Commit();

    void Screen_Changed(object sender, TextChangedEventArgs e)
    {
        if (_loading) return;
        _loading = true; PresetBox.SelectedIndex = PresetBox.Items.Count - 1; _loading = false;
        Commit();
        RebuildSuggestions();
    }

    void Preset_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || Cur == null) return;
        int i = PresetBox.SelectedIndex;
        if (i < 0 || i >= _presets.Count) return;
        var pr = _presets[i];
        _loading = true;
        ScrW.Text = pr.Width.ToString();
        ScrH.Text = pr.Height.ToString();
        if (string.IsNullOrWhiteSpace(NameBox.Text) || _presets.Any(x => NameBox.Text.StartsWith(x.Name)) || NameBox.Text == Loc.Get("Devices.NewProfile"))
            NameBox.Text = pr.Name;
        _loading = false;
        var sug = SuggestionsNow();
        if (sug.Count > 0)
        {
            _loading = true; TgtW.Text = sug[0].Width.ToString(); TgtH.Text = sug[0].Height.ToString(); _loading = false;
        }
        Commit();
        RebuildSuggestions();
        RebuildRefresh();
        UpdateBadge();
    }

    void Target_Changed(object sender, TextChangedEventArgs e)
    {
        if (_loading) return;
        Commit();
        SyncSuggestionSelection();
        RebuildRefresh();
        UpdateBadge();
    }

    void Refresh_Changed(object sender, SelectionChangedEventArgs e) { if (!_loading) Commit(); }

    void Add_Click(object sender, RoutedEventArgs e)
    {
        var native = DisplayModeService.Native();
        var sug = ResolutionCalculator.Suggest(3120, 1440, native?.Width ?? 1920, native?.Height ?? 1080);
        var p = new DeviceProfile
        {
            Name = Loc.Get("Devices.NewProfile"), ScreenWidth = 3120, ScreenHeight = 1440,
            TargetWidth = sug.Count > 0 ? sug[0].Width : 1920, TargetHeight = sug.Count > 0 ? sug[0].Height : 888,
            DeviceMatch = _items.Any(x => x.IsDefault) ? "" : ""
        };
        _items.Add(p);
        App.Settings.Profiles = _items.ToList();
        App.SaveSettings();
        ProfileList.SelectedItem = p;
        NameBox.Focus(); NameBox.SelectAll();
    }

    void Delete_Click(object sender, RoutedEventArgs e)
    {
        var p = Cur;
        if (p == null) return;
        int idx = ProfileList.SelectedIndex;
        _items.Remove(p);
        App.Settings.Profiles = _items.ToList();
        App.SaveSettings();
        ProfileList.SelectedIndex = _items.Count == 0 ? -1 : Math.Min(idx, _items.Count - 1);
        UpdateEmpty();
    }

    void Detect_Click(object sender, RoutedEventArgs e)
    {
        var dev = SteamLogWatcher.ReadLastDevice();
        MatchHint.Text = dev == null ? Loc.Get("Devices.DetectNone") : Loc.Format("Devices.DetectOk", dev);
        if (dev != null) MatchBox.Text = dev;
    }

    // ---- suggestions / badge -------------------------------------------

    IReadOnlyList<Suggestion> SuggestionsNow()
    {
        var n = DisplayModeService.Native();
        return ResolutionCalculator.Suggest(ParseInt(ScrW.Text), ParseInt(ScrH.Text), n?.Width ?? 1920, n?.Height ?? 1080);
    }

    void RebuildSuggestions()
    {
        var n = DisplayModeService.Native();
        SuggestTitle.Text = Loc.Format("Devices.Suggestions", n?.Width ?? 1920, n?.Height ?? 1080);
        SuggestPanel.Children.Clear();
        foreach (var s in SuggestionsNow())
        {
            var rb = new RadioButton
            {
                GroupName = "suggest", Style = (Style)FindResource("ChoiceRow"), Tag = s,
                Content = Loc.Format("Devices.SuggestionLine", s.Width, s.Height, s.Aspect, s.ErrorPercent)
            };
            rb.Checked += (_, _) =>
            {
                if (_loading) return;
                _loading = true; TgtW.Text = s.Width.ToString(); TgtH.Text = s.Height.ToString(); _loading = false;
                Commit(); RebuildRefresh(); UpdateBadge();
            };
            SuggestPanel.Children.Add(rb);
        }
        SyncSuggestionSelection();
    }

    void SyncSuggestionSelection()
    {
        int w = ParseInt(TgtW.Text), h = ParseInt(TgtH.Text);
        var was = _loading; _loading = true;
        foreach (RadioButton rb in SuggestPanel.Children.OfType<RadioButton>())
            rb.IsChecked = rb.Tag is Suggestion s && s.Width == w && s.Height == h;
        _loading = was;
    }

    void RebuildRefresh()
    {
        var p = Cur;
        var was = _loading; _loading = true;
        int w = ParseInt(TgtW.Text), h = ParseInt(TgtH.Text);
        var avail = DisplayModeService.RefreshRatesFor(w, h).ToList();
        if (avail.Count == 0) avail = new List<int> { 240, 165, 144, 120, 90, 60 };
        _refreshValues.Clear();
        RefreshBox.Items.Clear();
        _refreshValues.Add(0); RefreshBox.Items.Add(Loc.Get("Devices.Auto"));
        foreach (var r in avail) { _refreshValues.Add(r); RefreshBox.Items.Add($"{r} Hz"); }
        int idx = p != null ? _refreshValues.IndexOf(p.RefreshRate) : 0;
        RefreshBox.SelectedIndex = idx >= 0 ? idx : 0;
        _loading = was;
    }

    void UpdateBadge()
    {
        int w = ParseInt(TgtW.Text), h = ParseInt(TgtH.Text);
        bool ok = w > 0 && h > 0 && DisplayModeService.HasMode(w, h);
        BadgeText.Text = Loc.Get(ok ? "Devices.Available" : "Devices.NotAdded");
        Badge.Background = (Brush)FindResource(ok ? "SuccessSoftBrush" : "WarnSoftBrush");
        BadgeText.Foreground = (Brush)FindResource(ok ? "SuccessBrush" : "WarnBrush");
        HowBtn.Visibility = ok ? Visibility.Collapsed : Visibility.Visible;
    }

    void Recheck_Click(object sender, RoutedEventArgs e) { RebuildSuggestions(); RebuildRefresh(); UpdateBadge(); }

    void HowTo_Click(object sender, RoutedEventArgs e)
    {
        if (Cur == null) return;
        App.ShowGpuGuide(_main, Cur);
        RebuildRefresh(); UpdateBadge();
    }

    // ---- safe test -----------------------------------------------------

    DispatcherTimer? _timer;
    int _left;

    void Test_Click(object sender, RoutedEventArgs e)
    {
        var p = Cur;
        if (p == null) return;
        TestStatus.Visibility = Visibility.Visible;
        if (App.Controller.Active || App.Controller.TestRunning) { TestStatus.Text = Loc.Get("Devices.TestBusy"); return; }
        if (!DisplayModeService.HasMode(p.TargetWidth, p.TargetHeight) || !App.Controller.StartTest(p.TargetWidth, p.TargetHeight, p.RefreshRate))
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
}
