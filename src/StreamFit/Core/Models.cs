using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StreamFit.Core;

public readonly record struct DisplayMode(int Width, int Height, int Refresh)
{
    public override string ToString() => $"{Width}×{Height} @ {Refresh} Hz";
}

public sealed class DeviceProfile : System.ComponentModel.INotifyPropertyChanged
{
    string _name = "";
    int _sw = 3120, _sh = 1440, _tw, _th, _refresh;
    string _match = "";

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    void Raise()
    {
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(Name)));
        PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(Summary)));
    }

    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get => _name; set { _name = value; Raise(); } }
    /// <summary>Phone native screen size (any orientation).</summary>
    public int ScreenWidth { get => _sw; set { _sw = value; Raise(); } }
    public int ScreenHeight { get => _sh; set { _sh = value; Raise(); } }
    /// <summary>Substring of the Steam client device name. Empty = default profile.</summary>
    public string DeviceMatch { get => _match; set { _match = value ?? ""; Raise(); } }
    public int TargetWidth { get => _tw; set { _tw = value; Raise(); } }
    public int TargetHeight { get => _th; set { _th = value; Raise(); } }
    /// <summary>0 = Auto (highest available).</summary>
    public int RefreshRate { get => _refresh; set { _refresh = value; Raise(); } }

    [JsonIgnore] public bool IsDefault => string.IsNullOrWhiteSpace(DeviceMatch);
    [JsonIgnore]
    public string Summary =>
        $"{ScreenWidth}\u00D7{ScreenHeight} \u2192 {TargetWidth}\u00D7{TargetHeight}  \u00B7  " +
        (IsDefault ? Loc.Get("Devices.AnyDevice") : DeviceMatch);
}

public sealed class AppSettings
{
    public List<DeviceProfile> Profiles { get; set; } = new();
    public bool WatcherEnabled { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public bool CloseToTray { get; set; } = true;
    /// <summary>"auto", "en" or "tr".</summary>
    public string Language { get; set; } = "auto";
}

public sealed class SavedState
{
    public int Width { get; set; }
    public int Height { get; set; }
    public int Refresh { get; set; }
    public string Reason { get; set; } = "session";
    public DateTime SavedAt { get; set; } = DateTime.Now;
}

public sealed class PhonePreset
{
    public string Name { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
}
