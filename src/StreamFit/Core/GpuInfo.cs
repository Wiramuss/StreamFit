using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;

namespace StreamFit.Core;

public enum GpuVendor { Unknown, Nvidia, Amd, Intel }

public static class GpuInfo
{
    public static GpuVendor FromName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return GpuVendor.Unknown;
        var n = name.ToUpperInvariant();
        if (n.Contains("NVIDIA") || n.Contains("GEFORCE") || n.Contains("QUADRO")) return GpuVendor.Nvidia;
        if (n.Contains("AMD") || n.Contains("RADEON") || n.Contains("ATI ")) return GpuVendor.Amd;
        if (n.Contains("INTEL")) return GpuVendor.Intel;
        return GpuVendor.Unknown;
    }

    /// <summary>Prefers a discrete NVIDIA/AMD adapter over Intel integrated graphics.</summary>
    public static (GpuVendor Vendor, string Name) Detect()
    {
        if (DemoData.Active) return (GpuVendor.Nvidia, DemoData.GpuName);
        var names = new List<string>();
        try
        {
            using var s = new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController");
            foreach (ManagementBaseObject o in s.Get())
                if (o["Name"] is string n) names.Add(n);
        }
        catch (Exception ex) { Logger.Error("GPU detection failed", ex); }

        foreach (var v in new[] { GpuVendor.Nvidia, GpuVendor.Amd, GpuVendor.Intel })
        {
            var hit = names.FirstOrDefault(n => FromName(n) == v);
            if (hit != null) return (v, hit);
        }
        return (GpuVendor.Unknown, names.FirstOrDefault() ?? "");
    }
}
