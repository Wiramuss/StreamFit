using System;
using System.Globalization;

namespace StreamFit.Core;

/// <summary>Minimal localisation: English and Turkish dictionaries, chosen at startup or from settings.</summary>
public static class Loc
{
    public static string Language { get; private set; } = "en";

    /// <param name="setting">"auto", "en" or "tr".</param>
    public static void Initialize(string? setting)
    {
        if (setting == "en" || setting == "tr") Language = setting;
        else Language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr" ? "tr" : "en";
    }

    public static string Get(string key)
    {
        var dict = Language == "tr" ? Strings.Tr : Strings.En;
        if (dict.TryGetValue(key, out var v)) return v;
        if (Strings.En.TryGetValue(key, out v)) return v;
        return "[" + key + "]";
    }

    public static string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), args);
}
