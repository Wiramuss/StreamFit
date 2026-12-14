using System;
using System.IO;
using System.Text.Json;

namespace StreamFit.Core;

public static class SettingsStore
{
    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(AppPaths.Settings))
            {
                var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(AppPaths.Settings), Opts);
                if (s != null) return s;
            }
        }
        catch (Exception ex) { Logger.Error("Loading settings failed", ex); }
        return new AppSettings();
    }

    public static void Save(AppSettings s)
    {
        if (DemoData.Active) return;
        try
        {
            AppPaths.Ensure();
            File.WriteAllText(AppPaths.Settings, JsonSerializer.Serialize(s, Opts));
        }
        catch (Exception ex) { Logger.Error("Saving settings failed", ex); }
    }
}

public static class StateStore
{
    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

    public static SavedState? Load()
    {
        try
        {
            if (File.Exists(AppPaths.State))
                return JsonSerializer.Deserialize<SavedState>(File.ReadAllText(AppPaths.State));
        }
        catch (Exception ex) { Logger.Error("Reading state failed", ex); }
        return null;
    }

    public static void Save(SavedState s)
    {
        AppPaths.Ensure();
        File.WriteAllText(AppPaths.State, JsonSerializer.Serialize(s, Opts));
    }

    public static void Delete()
    {
        try { if (File.Exists(AppPaths.State)) File.Delete(AppPaths.State); }
        catch (Exception ex) { Logger.Error("Deleting state failed", ex); }
    }
}
