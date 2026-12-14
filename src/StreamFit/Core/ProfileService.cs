using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;

namespace StreamFit.Core;

public static class ProfileService
{
    /// <summary>Longest matching non-empty DeviceMatch wins; otherwise the first default (empty-match) profile.</summary>
    public static DeviceProfile? Match(IEnumerable<DeviceProfile> profiles, string? clientName)
    {
        var list = profiles.ToList();
        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var hit = list
                .Where(p => !p.IsDefault && clientName.Contains(p.DeviceMatch.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(p => p.DeviceMatch.Trim().Length)
                .FirstOrDefault();
            if (hit != null) return hit;
        }
        return list.FirstOrDefault(p => p.IsDefault);
    }

    static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Built-in presets plus optional user presets from %APPDATA%\StreamFit\presets.json.</summary>
    public static List<PhonePreset> LoadPresets()
    {
        var all = new List<PhonePreset>();
        try
        {
            using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("StreamFit.presets.json");
            if (s != null)
                all.AddRange(JsonSerializer.Deserialize<List<PhonePreset>>(s, Json) ?? new());
        }
        catch (Exception ex) { Logger.Error("Loading built-in presets failed", ex); }
        try
        {
            if (File.Exists(AppPaths.UserPresets))
                all.AddRange(JsonSerializer.Deserialize<List<PhonePreset>>(File.ReadAllText(AppPaths.UserPresets), Json) ?? new());
        }
        catch (Exception ex) { Logger.Error("Loading user presets failed", ex); }
        return all;
    }
}
