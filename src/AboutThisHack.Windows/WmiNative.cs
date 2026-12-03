using System.Management;
using System.Runtime.InteropServices;
using System.Text;

namespace AboutThisHack.Windows;

/// <summary>Thin wrapper over WMI/CIM so the collectors stay readable.</summary>
public static class Wmi
{
    public static List<Dictionary<string, object?>> Query(string className, string scope = @"root\cimv2", string where = "")
    {
        var result = new List<Dictionary<string, object?>>();
        var query = $"SELECT * FROM {className}" + (string.IsNullOrWhiteSpace(where) ? "" : $" WHERE {where}");
        try
        {
            using var searcher = new ManagementObjectSearcher(scope, query);
            foreach (var item in searcher.Get())
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in item.Properties)
                    row[property.Name] = property.Value;
                result.Add(row);
                item.Dispose();
            }
        }
        catch (Exception ex) { ATHLog.Warning($"WMI query failed ({className}): {ex.Message}", "Hardware"); }
        return result;
    }

    public static Dictionary<string, object?>? First(string className, string scope = @"root\cimv2") =>
        Query(className, scope).FirstOrDefault();

    public static string? Str(this Dictionary<string, object?> row, string key)
    {
        if (!row.TryGetValue(key, out var value) || value is null) return null;
        var text = value.ToString()?.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    public static long Num(this Dictionary<string, object?> row, string key) =>
        row.TryGetValue(key, out var value) && value is not null && long.TryParse(value.ToString(), out var n) ? n : 0;

    public static bool IsPlaceholder(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return true;
        var v = value.Trim().ToLowerInvariant();
        return v is "unknown" or "n/a" or "na" or "none" or "other" or "not specified"
            || v.Contains("to be filled", StringComparison.OrdinalIgnoreCase)
            || v.Contains("system manufacturer", StringComparison.OrdinalIgnoreCase)
            || v.StartsWith("0x0000", StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Win32 display enumeration used by the Displays tab.</summary>
public static class DisplayNative
{
    public const int ENUM_CURRENT_SETTINGS = -1;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DISPLAY_DEVICE
    {
        public int cb;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DeviceName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceString;
        public int StateFlags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceID;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DeviceKey;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmDeviceName;
        public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
        public int dmFields;
        public int dmPositionX, dmPositionY, dmDisplayOrientation, dmDisplayFixedOutput;
        public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string dmFormName;
        public short dmLogPixels;
        public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags, dmDisplayFrequency;
        public int dmICMMethod, dmICMIntent, dmMediaType, dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplayDevices(string? device, int index, ref DISPLAY_DEVICE info, int flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string? device, int mode, ref DEVMODE info, int flags);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(POINT pt, uint flags);

    [DllImport("shcore.dll")]
    private static extern int GetDpiForMonitor(IntPtr monitor, int dpiType, out uint dpiX, out uint dpiY);

    public static string MonitorName(string deviceName)
    {
        var device = new DISPLAY_DEVICE { cb = Marshal.SizeOf<DISPLAY_DEVICE>() };
        return EnumDisplayDevices(deviceName, 0, ref device, 0) ? device.DeviceString : deviceName;
    }

    public static (int Width, int Height, double Refresh) CurrentMode(string deviceName)
    {
        var mode = new DEVMODE { dmSize = (short)Marshal.SizeOf<DEVMODE>() };
        if (!EnumDisplaySettings(deviceName, ENUM_CURRENT_SETTINGS, ref mode, 0))
            return (0, 0, 0);
        return (mode.dmPelsWidth, mode.dmPelsHeight, mode.dmDisplayFrequency);
    }

    /// <summary>Largest available mode approximates the panel's native resolution.</summary>
    public static (int Width, int Height) NativeMode(string deviceName)
    {
        var best = (0, 0);
        var mode = new DEVMODE { dmSize = (short)Marshal.SizeOf<DEVMODE>() };
        for (var i = 0; EnumDisplaySettings(deviceName, i, ref mode, 0); i++)
        {
            if ((long)mode.dmPelsWidth * mode.dmPelsHeight > (long)best.Item1 * best.Item2)
                best = (mode.dmPelsWidth, mode.dmPelsHeight);
        }
        return best;
    }

    public static double ScaleFactor(System.Drawing.Rectangle bounds)
    {
        try
        {
            var pt = new POINT { X = bounds.Left + bounds.Width / 2, Y = bounds.Top + bounds.Height / 2 };
            var monitor = MonitorFromPoint(pt, 2);
            if (monitor == IntPtr.Zero) return 1;
            var hr = GetDpiForMonitor(monitor, 0, out var dpiX, out _);
            return hr == 0 && dpiX > 0 ? dpiX / 96.0 : 1;
        }
        catch { return 1; }
    }
}

/// <summary>Small helpers used by update checks and the Support tab.</summary>
public static class Shell
{
    public static bool Open(string target)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo(target)
            {
                UseShellExecute = true,
            };
            System.Diagnostics.Process.Start(psi);
            return true;
        }
        catch (Exception ex)
        {
            ATHLog.Warning($"Failed to open {target}: {ex.Message}", "UI");
            return false;
        }
    }

    public static string NtModel()
    {
        try
        {
            var cs = Wmi.First("Win32_ComputerSystem");
            if (cs is null) return "Unknown";
            var maker = Wmi.IsPlaceholder(cs.Str("Manufacturer")) ? "" : cs.Str("Manufacturer")!.Trim();
            var model = Wmi.IsPlaceholder(cs.Str("Model")) ? "" : cs.Str("Model")!.Trim();
            return string.Join(" ", new[] { maker, model }.Where(s => s.Length > 0));
        }
        catch { return "Unknown"; }
    }
}
