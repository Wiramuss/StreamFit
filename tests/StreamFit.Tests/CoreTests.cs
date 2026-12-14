using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using StreamFit.Core;
using Xunit;

namespace StreamFit.Tests;

public class LogParserTests
{
    const string Start = "[2026-12-15 02:09:35][1819.674520] Streaming started to Samsung SM-S938B Android 17 at 192.168.1.20:45315, audio channels = 2, MTU = 1468";

    [Fact]
    public void Start_line_gives_device_name()
    {
        var e = LogParser.Parse(Start);
        Assert.NotNull(e);
        Assert.Equal(LogEventKind.Start, e!.Kind);
        Assert.Equal("Samsung SM-S938B Android 17", e.Device);
    }

    [Fact]
    public void End_line_is_recognised()
    {
        var e = LogParser.Parse("[2026-12-15 02:19:35][2419.1] Restoring default audio device");
        Assert.Equal(LogEventKind.End, e!.Kind);
        Assert.Null(e.Device);
    }

    [Theory]
    [InlineData("")]
    [InlineData("[2026-12-15 02:09:35] Some unrelated line")]
    [InlineData("Streaming started to without address")]
    public void Other_lines_are_ignored(string line) => Assert.Null(LogParser.Parse(line));

    [Fact]
    public void Last_device_wins()
    {
        var lines = new[]
        {
            "Streaming started to Old Phone at 192.168.1.5:1, audio channels = 2",
            "Restoring default audio device",
            Start,
        };
        Assert.Equal("Samsung SM-S938B Android 17", LogParser.FindLastDevice(lines));
        Assert.Null(LogParser.FindLastDevice(new[] { "nothing" }));
    }
}

public class ResolutionCalculatorTests
{
    [Fact]
    public void Aspect_ignores_orientation() =>
        Assert.Equal(ResolutionCalculator.Aspect(3120, 1440), ResolutionCalculator.Aspect(1440, 3120), 6);

    [Fact]
    public void Full_hd_monitor_gets_1920_first()
    {
        var s = ResolutionCalculator.Suggest(3120, 1440, 1920, 1080);
        Assert.Equal(1920, s[0].Width);
        Assert.Equal(888, s[0].Height);
        Assert.All(s, x => Assert.True(x.Width <= 1920));
        Assert.All(s, x => Assert.True(x.ErrorPercent < 1.0));
    }

    [Fact]
    public void Qhd_monitor_also_offers_2560()
    {
        var s = ResolutionCalculator.Suggest(3120, 1440, 2560, 1440);
        Assert.Contains(s, x => x.Width == 2560 && x.Height == 1184);
        Assert.Contains(s, x => x.Width == 1920 && x.Height == 888);
    }

    [Fact]
    public void Heights_are_multiples_of_eight_and_even()
    {
        foreach (var (w, h) in new[] { (2340, 1080), (2868, 1320), (2560, 1600), (2360, 1640) })
            foreach (var s in ResolutionCalculator.Suggest(w, h, 2560, 1440))
                Assert.Equal(0, s.Height % 8);
    }

    [Fact]
    public void Tall_tablet_never_exceeds_monitor_height()
    {
        foreach (var s in ResolutionCalculator.Suggest(2360, 1640, 1920, 1080))
            Assert.True(s.Height <= 1080 && s.Width <= 1920);
    }

    [Fact]
    public void Invalid_input_gives_nothing()
    {
        Assert.Empty(ResolutionCalculator.Suggest(0, 0, 1920, 1080));
        Assert.Empty(ResolutionCalculator.Suggest(3120, 1440, 0, 0));
    }
}

public class ProfileMatchingTests
{
    static DeviceProfile P(string name, string match) => new() { Name = name, DeviceMatch = match };

    [Fact]
    public void Specific_match_beats_default()
    {
        var list = new[] { P("default", ""), P("s25", "SM-S938B") };
        Assert.Equal("s25", ProfileService.Match(list, "Samsung SM-S938B Android 17")!.Name);
    }

    [Fact]
    public void Falls_back_to_default()
    {
        var list = new[] { P("s25", "SM-S938B"), P("default", "") };
        Assert.Equal("default", ProfileService.Match(list, "Pixel 9")!.Name);
        Assert.Equal("default", ProfileService.Match(list, null)!.Name);
    }

    [Fact]
    public void Match_is_case_insensitive_and_longest_wins()
    {
        var list = new[] { P("short", "SM-S9"), P("long", "sm-s938b") };
        Assert.Equal("long", ProfileService.Match(list, "Samsung SM-S938B")!.Name);
    }

    [Fact]
    public void No_default_and_no_match_gives_null() =>
        Assert.Null(ProfileService.Match(new[] { P("s25", "SM-S938B") }, "iPhone"));

    [Fact]
    public void Built_in_presets_load()
    {
        var presets = ProfileService.LoadPresets();
        Assert.Contains(presets, p => p.Name.Contains("S25 Ultra") && p.Width == 3120 && p.Height == 1440);
        Assert.True(presets.Count >= 15);
    }
}

public class MiscTests
{
    [Theory]
    [InlineData("NVIDIA GeForce RTX 4070", GpuVendor.Nvidia)]
    [InlineData("AMD Radeon RX 7800 XT", GpuVendor.Amd)]
    [InlineData("Intel(R) UHD Graphics 770", GpuVendor.Intel)]
    [InlineData("Microsoft Basic Display Adapter", GpuVendor.Unknown)]
    public void Vendor_detection(string name, GpuVendor v) => Assert.Equal(v, GpuInfo.FromName(name));

    [Fact]
    public void Localisation_dictionaries_have_identical_keys()
    {
        Assert.Empty(Strings.En.Keys.Except(Strings.Tr.Keys));
        Assert.Empty(Strings.Tr.Keys.Except(Strings.En.Keys));
    }

    [Fact]
    public void Placeholders_match_between_languages()
    {
        foreach (var (k, en) in Strings.En)
        {
            var tr = Strings.Tr[k];
            Assert.Equal(Placeholders(en), Placeholders(tr));
            Assert.Equal(en.Count(c => c == '|'), tr.Count(c => c == '|'));
        }
    }

    static string Placeholders(string s) =>
        string.Join(",", Regex.Matches(s, @"\{\d+").Select(m => m.Value).OrderBy(x => x));

    [Fact]
    public void Every_key_used_in_source_exists()
    {
        var root = FindRoot();
        var used = new HashSet<string>();
        foreach (var f in Directory.EnumerateFiles(Path.Combine(root, "src", "StreamFit"), "*.*", SearchOption.AllDirectories)
                     .Where(f => (f.EndsWith(".xaml") || f.EndsWith(".cs")) && !f.Contains("\\obj\\") && !f.Contains("\\bin\\") && !f.EndsWith("Strings.cs")))
        {
            var text = File.ReadAllText(f);
            foreach (Match m in Regex.Matches(text, @"\{ui:T ([A-Za-z0-9.]+)\}")) used.Add(m.Groups[1].Value);
            foreach (Match m in Regex.Matches(text, @"Loc\.(?:Get|Format)\(""([A-Za-z0-9.]+)""")) used.Add(m.Groups[1].Value);
            foreach (Match m in Regex.Matches(text, @"""((?:Status|Devices|Gpu|Guide|Settings|Tray|Event|Nav|App)\.[A-Za-z0-9.]+)""")) used.Add(m.Groups[1].Value);
        }
        Assert.NotEmpty(used);
        var missing = used.Where(k => !Strings.En.ContainsKey(k)).ToList();
        Assert.True(missing.Count == 0, "Missing keys: " + string.Join(", ", missing));
    }

    static string FindRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "StreamFit.sln"))) d = d.Parent;
        return d!.FullName;
    }
}
