using System;
using System.Collections.Generic;
using System.Linq;

namespace StreamFit.Core;

public sealed record Suggestion(int Width, int Height, double Aspect, double ErrorPercent)
{
    public override string ToString() => $"{Width}×{Height}";
}

public static class ResolutionCalculator
{
    /// <summary>Long side / short side.</summary>
    public static double Aspect(int w, int h)
    {
        if (w <= 0 || h <= 0) return 0;
        return (double)Math.Max(w, h) / Math.Min(w, h);
    }

    public static int RoundToMultiple(double value, int multiple = 8) =>
        (int)(Math.Round(value / multiple, MidpointRounding.AwayFromZero) * multiple);

    public static double ErrorPercent(int w, int h, double phoneAspect) =>
        phoneAspect <= 0 || h <= 0 ? 0 : Math.Abs((double)w / h - phoneAspect) / phoneAspect * 100.0;

    /// <summary>Proposes 2-3 stream resolutions matching the phone aspect that fit the monitor's native mode.</summary>
    public static IReadOnlyList<Suggestion> Suggest(int phoneW, int phoneH, int nativeW, int nativeH)
    {
        var aspect = Aspect(phoneW, phoneH);
        if (aspect <= 0 || nativeW <= 0 || nativeH <= 0) return Array.Empty<Suggestion>();

        var widths = new List<int>();
        if (nativeW < 1920)
        {
            widths.Add(nativeW / 8 * 8);
            if (nativeW > 1280) widths.Add(1280);
        }
        else
        {
            widths.Add(1920);
            if (nativeW >= 2560) widths.Add(2560);
            if (nativeW >= 3840) widths.Add(3840);
            else widths.Add(1600);
        }

        var result = new List<Suggestion>();
        foreach (var w0 in widths.Distinct())
        {
            int w = w0;
            int h = RoundToMultiple(w / aspect);
            if (h > nativeH)
            {
                h = nativeH / 8 * 8;
                w = Math.Min(RoundToMultiple(h * aspect), nativeW);
            }
            if (w < 640 || h < 360) continue;
            if (result.Any(s => s.Width == w && s.Height == h)) continue;
            result.Add(new Suggestion(w, h, aspect, ErrorPercent(w, h, aspect)));
        }
        return result;
    }
}
