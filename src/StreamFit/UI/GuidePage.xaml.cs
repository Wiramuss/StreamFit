using System.Windows;
using System.Windows.Controls;
using StreamFit.Core;

namespace StreamFit.UI;

public partial class GuidePage : UserControl
{
    readonly MainWindow _main;

    public GuidePage(MainWindow main)
    {
        _main = main;
        InitializeComponent();
        AddSection("Guide.Steam.Title", "Guide.Steam.Path", "Guide.Steam.Items");
        AddSection("Guide.Link.Title", "Guide.Link.Path", "Guide.Link.Items");
        AddSection("Guide.Phone.Title", null, "Guide.Phone.Items");
        AddSection("Guide.Net.Title", null, "Guide.Net.Items");
        AddGpuCard();
    }

    Border NewCard(string titleKey)
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = Loc.Get(titleKey), Style = (Style)FindResource("H2") });
        var card = new Border { Style = (Style)FindResource("Card"), Margin = new Thickness(0, 0, 0, 16), Child = panel };
        Sections.Children.Add(card);
        return card;
    }

    void AddSection(string titleKey, string? pathKey, string itemsKey)
    {
        var card = NewCard(titleKey);
        var panel = (StackPanel)card.Child;
        if (pathKey != null)
            panel.Children.Add(new TextBlock { Text = Loc.Get(pathKey), Style = (Style)FindResource("Subtle"), Margin = new Thickness(0, 4, 0, 0) });
        foreach (var item in Loc.Get(itemsKey).Split('|'))
        {
            var row = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var dot = new System.Windows.Shapes.Ellipse
            {
                Width = 6, Height = 6, Fill = (System.Windows.Media.Brush)FindResource("AccentBrush"),
                HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 8, 0, 0)
            };
            var text = new TextBlock { Text = item, FontSize = 14, LineHeight = 21 };
            Grid.SetColumn(text, 1);
            row.Children.Add(dot); row.Children.Add(text);
            panel.Children.Add(row);
        }
    }

    void AddGpuCard()
    {
        var card = NewCard("Guide.Gpu.Title");
        var panel = (StackPanel)card.Child;
        panel.Children.Add(new TextBlock { Text = Loc.Get("Guide.Gpu.Text"), Margin = new Thickness(0, 8, 0, 14) });
        var btn = new Button { Content = Loc.Get("Guide.Gpu.Button"), HorizontalAlignment = HorizontalAlignment.Left };
        btn.Click += (_, _) =>
        {
            var profile = App.Settings.Profiles.Count > 0 ? App.Settings.Profiles[0] : new DeviceProfile { TargetWidth = 1920, TargetHeight = 888 };
            App.ShowGpuGuide(_main, profile);
        };
        panel.Children.Add(btn);
    }
}
