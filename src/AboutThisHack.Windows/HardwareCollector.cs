using System.IO;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AboutThisHack.Windows;

/// <summary>
/// Reads the real Windows hardware. Replaces the macOS IOKit/sysctl collectors of the
/// original application while keeping the same display strings and structure.
/// </summary>
public static class HardwareCollector
{
    private static readonly object Gate = new();
    private static HardwareSnapshot? cached;

    public static HardwareSnapshot Load()
    {
        lock (Gate)
        {
            if (cached is not null) return cached;
            cached = Build();
            return cached;
        }
    }

    public static void Refresh() { lock (Gate) cached = null; }

    private static HardwareSnapshot Build()
    {
        var cpu = ReadCpu();
        var memory = ReadMemory();
        var gpu = ReadGpu();
        var serial = ReadSerial();
        if (!string.IsNullOrWhiteSpace(MacOSIdentity.SerialOverride))
            serial = serial with { Number = MacOSIdentity.SerialOverride };
        var storage = ReadStorage();
        var displays = ReadDisplays();
        var model = MacOSIdentity.SpoofModel ? MacOSIdentity.ModelName : Shell.NtModel();
        var modelLine = MacOSIdentity.SpoofModel
            ? $"{model} - {MacOSIdentity.ModelIdentifier}"
            : $"{model} - {Environment.OSVersion.Platform}";
        var bootloader = MacOSIdentity.SpoofBootloader
            ? $"OpenCore {OpenCoreController.Version()} (Release)"
            : ReadBootloader();

        var displaySummary = displays.Count > 0
            ? displays[0].Resolution
            : Loc.UnknownDisplay;
        var displayInfo = displays.Count > 0
            ? string.Join("\n\n", displays.Select(DisplayTooltip))
            : Loc.UnknownDisplay;

        var startup = storage.FirstOrDefault(v => v.IsStartupDisk);
        var startupName = startup?.Name ?? Loc.Unavailable;
        var startupInfo = startup is null
            ? Loc.Unavailable
            : $"{startup.Name} ({startup.LocationText} {startup.Protocol} {startup.MediumText})\n" +
              $"{startup.TotalText} ({startup.AvailableText} {Loc.Available} - " +
              $"{100 - startup.PercentUsed * 100:0.00}%)";

        var gpuInfo = "Graphics:\n" + string.Join("\n", gpu.Value.Select(g => g.Info)).TrimEnd();

        return new HardwareSnapshot(
            CpuName: string.IsNullOrWhiteSpace(MacOSIdentity.CpuOverride) ? cpu.Name : MacOSIdentity.CpuOverride,
            CpuInfo: cpu.Info,
            Memory: string.IsNullOrWhiteSpace(MacOSIdentity.MemoryOverride) ? memory.Summary : MacOSIdentity.MemoryOverride,
            MemoryInfo: memory.Info,
            MemoryInfoRedacted: memory.Redacted,
            GpuName: string.IsNullOrWhiteSpace(MacOSIdentity.GraphicsOverride) ? gpu.Summary : MacOSIdentity.GraphicsOverride,
            GpuInfo: gpuInfo,
            Serial: serial.Number,
            SerialInfo: serial.Info,
            SerialInfoRedacted: serial.Redacted,
            Bootloader: string.IsNullOrWhiteSpace(MacOSIdentity.BootloaderOverride) ? bootloader : MacOSIdentity.BootloaderOverride,
            ModelTitle: modelLine.Length > 60 ? model : modelLine,
            ModelTooltip: $"{modelLine}\n{gpuInfo}",
            StartupDisk: string.IsNullOrWhiteSpace(MacOSIdentity.StartupDiskOverride) ? startupName : MacOSIdentity.StartupDiskOverride,
            StartupDiskInfo: startupInfo,
            DisplaySummary: displaySummary,
            DisplayInfo: displayInfo,
            Displays: displays,
            Volumes: storage);
    }

    private static (string Name, string Info) ReadCpu()
    {
        var rows = Wmi.Query("Win32_Processor");
        if (rows.Count == 0) return ("Unknown CPU", "");

        var names = new List<string>();
        var infos = new List<string>();
        foreach (var row in rows)
        {
            var brand = row.Str("Name") ?? "Unknown CPU";
            brand = string.Join(" ", brand.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

            var ghz = row.Num("MaxClockSpeed") / 1000d;
            var cores = (int)row.Num("NumberOfCores");
            var logical = (int)row.Num("NumberOfLogicalProcessors");

            // Preserve CPU vendor decorations ((R), (TM)) and CPU/frequency text; append @ X.XXX GHz when absent.
            var parts = new List<string> { brand };
            if (ghz > 0 && !brand.Contains('@'))
                parts.Add($"@ {ghz.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)} GHz");
            names.Add(string.Join(" ", parts));

            var lines = new List<string>();
            if (cores > 0 || logical > 0) lines.Add($"{cores} physical, {logical} logical cores");
            if (!string.IsNullOrWhiteSpace(row.Str("SocketDesignation"))) lines.Add($"Socket: {row.Str("SocketDesignation")}");
            if (ghz > 0) lines.Add($"{ghz:0.#} GHz");
            if (row.Num("L2CacheSize") > 0) lines.Add($"L2 Cache: {Format.Cache((int)row.Num("L2CacheSize"))}");
            if (row.Num("L3CacheSize") > 0) lines.Add($"L3 Cache: {Format.Cache((int)row.Num("L3CacheSize"))}");
            infos.Add(string.Join("\n", lines));
        }

        var prefix = rows.Count > 1 ? $"{rows.Count} x " : "";
        return (prefix + string.Join(" / ", names), string.Join("\n", infos));
    }

    private static (string Summary, string Info, string Redacted) ReadMemory()
    {
        var system = Wmi.First("Win32_ComputerSystem");
        var total = system?.Num("TotalPhysicalMemory") ?? 0;
        if (total <= 0)
        {
            var os = Wmi.First("Win32_OperatingSystem");
            total = (os?.Num("TotalVisibleMemorySize") ?? 0) * 1024;
        }

        var dimms = Wmi.Query("Win32_PhysicalMemory")
            .Where(r => r.Num("Capacity") > 0)
            .ToList();

        var typeCodes = new Dictionary<long, string>
        {
            [20] = "DDR", [21] = "DDR2", [24] = "DDR3", [26] = "DDR4", [34] = "DDR5",
            [19] = "DDR", [22] = "DDR2", [23] = "DDR2", [25] = "DDR3", [27] = "DDR3",
            [28] = "LPDDR3", [29] = "LPDDR4", [30] = "LPDDR4", [31] = "LPDDR4X", [35] = "LPDDR5",
        };

        var type = "";
        var speed = "";
        foreach (var dimm in dimms)
        {
            var code = dimm.Num("SMBIOSMemoryType");
            if (code > 0 && typeCodes.TryGetValue(code, out var name)) type = name;
            var mhz = dimm.Num("ConfiguredClockSpeed");
            if (mhz <= 0) mhz = dimm.Num("Speed");
            if (mhz > 0) speed = $"{mhz} MHz";
            if (type.Length > 0 && speed.Length > 0) break;
        }
        if (type.Length == 0)
        {
            var fallback = dimms.FirstOrDefault()?.Str("SMBIOSMemoryType");
            if (!string.IsNullOrWhiteSpace(fallback)) type = fallback;
        }

        var summary = string.Join(" ", new[] { Format.Bytes(total), speed, type }.Where(s => s.Length > 0));
        var lines = new List<string> { $"{Loc.Memory}: {summary}" };
        var redactedLines = new List<string>(lines);
        for (var i = 0; i < dimms.Count; i++)
        {
            var dimm = dimms[i];
            var vendor = dimm.Str("Manufacturer") ?? "";
            if (Wmi.IsPlaceholder(vendor)) vendor = "";
            var mhz = dimm.Num("ConfiguredClockSpeed");
            if (mhz <= 0) mhz = dimm.Num("Speed");
            var detail = string.Join(" ", new[]
            {
                Format.Bytes(dimm.Num("Capacity")),
                mhz > 0 ? $"{mhz} MHz" : "",
                type,
            }.Where(s => s.Length > 0));
            var slot = dimm.Str("DeviceLocator") ?? $"Slot {i + 1}";
            lines.Add($"{slot}: {detail}{(vendor.Length > 0 ? $" ({vendor})" : "")}");
            redactedLines.Add($"{slot}: {detail}");
        }
        return (summary, string.Join("\n", lines), string.Join("\n", redactedLines));
    }

    private sealed record Gpu(string Name, string Vram, string Info);

    private static (string Summary, List<Gpu> Value) ReadGpu()
    {
        var rows = Wmi.Query("Win32_VideoController")
            .Where(r => !Wmi.IsPlaceholder(r.Str("Name")))
            .ToList();
        if (rows.Count == 0) return (Loc.UnknownGpu, new List<Gpu>());

        var registry = VramRegistry();
        var gpus = new List<Gpu>();
        foreach (var row in rows)
        {
            var rawName = row.Str("Name")!;
            var videoProcessor = row.Str("VideoProcessor") ?? "";
            var pnpDeviceId = row.Str("PNPDeviceID") ?? "";
            var name = GpuModelName(rawName, videoProcessor, pnpDeviceId);
            var vram = "";
            if (registry.TryGetValue(rawName, out var bytes) && bytes > 0)
                vram = Format.Bytes(bytes);
            else if (row.Num("AdapterRAM") > 0)
                vram = $"~{Format.Bytes(row.Num("AdapterRAM"))}";

            var details = new List<string> { name };
            if (vram.Length > 0) details.Add($"VRAM: {vram}");
            if (!Wmi.IsPlaceholder(videoProcessor)) details.Add($"Processor: {videoProcessor}");
            gpus.Add(new Gpu(name, vram, string.Join("\n", details)));
        }

        // No parentheses and no driver version. List every GPU with its own model + VRAM.
        var summary = string.Join("; ", gpus.Select(g => g.Vram.Length > 0 ? $"{g.Name} {g.Vram}" : g.Name));
        return (summary, gpus);
    }

    private static string CleanGpuName(string name)
    {
        var original = name;
        foreach (var noise in new[] { "(R)", "(TM)", "(tm)", "(r)", "®", "™", "Advanced Micro Devices", "NVIDIA", "nVidia", "Nvidia", "AMD", "ATI", "GeForce", "Corporation", "Ltd.", "Inc.", "Processor", "GPU" })
            name = name.Replace(noise, "", StringComparison.OrdinalIgnoreCase);
        name = name.Replace("Intel(R)", "", StringComparison.OrdinalIgnoreCase)
                   .Replace("Intel", "", StringComparison.OrdinalIgnoreCase);
        name = Regex.Replace(name, @"\(0x[0-9A-Fa-f]+\)", "");
        name = Regex.Replace(name, @"\bGraphics Processor\b", "Graphics", RegexOptions.IgnoreCase);
        name = name.Replace("SUPER", "Super", StringComparison.OrdinalIgnoreCase);
        var cleaned = string.Join(" ", name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        // Fall back to original name if cleaning removed everything.
        return cleaned.Length > 0 ? cleaned : string.Join(" ", original.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static string GpuModelName(string rawName, string videoProcessor, string pnpDeviceId)
    {
        var name = CleanGpuName(rawName);
        if (!IsGenericGpuName(name)) return name;

        var fromProcessor = CleanGpuName(videoProcessor);
        if (!IsGenericGpuName(fromProcessor)) return fromProcessor;

        var id = ExtractDeviceId(pnpDeviceId) ?? ExtractHexId(videoProcessor);
        if (id is not null && KnownGpuName(id) is { Length: > 0 } known) return known;

        return name;
    }

    private static bool IsGenericGpuName(string name) => name.Length == 0
        || name.Equals("Radeon Graphics", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Radeon Graphics Processor", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Graphics", StringComparison.OrdinalIgnoreCase)
        || name.Equals("UHD Graphics", StringComparison.OrdinalIgnoreCase)
        || name.Equals("HD Graphics", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Intel Graphics", StringComparison.OrdinalIgnoreCase)
        || name.Equals("VGA", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Unknown GPU", StringComparison.OrdinalIgnoreCase);

    private static string? ExtractDeviceId(string pnp)
    {
        var match = Regex.Match(pnp, @"DEV_([0-9A-Fa-f]{4})", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string? ExtractHexId(string value)
    {
        var match = Regex.Match(value, @"0x([0-9A-Fa-f]{4})", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string KnownGpuName(string deviceId) => deviceId.ToUpperInvariant() switch
    {
        "1506" => "Radeon 610M",
        _ => "",
    };

    /// <summary>REG_QWORD VRAM from the display adapter registry, more accurate than AdapterRAM's 32-bit limit.</summary>
    private static Dictionary<string, long> VramRegistry()
    {
        var result = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        const string key = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        try
        {
            using var root = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(key);
            if (root is null) return result;
            foreach (var sub in root.GetSubKeyNames().Where(n => n.StartsWith("0")))
            {
                using var adapter = root.OpenSubKey(sub);
                if (adapter is null) continue;
                var name = adapter.GetValue("DriverDesc")?.ToString();
                var vram = adapter.GetValue("HardwareInformation.qwMemorySize");
                if (!string.IsNullOrWhiteSpace(name) && vram is long bytes && bytes > 0)
                    result[name] = bytes;
            }
        }
        catch (Exception ex) { ATHLog.Warning($"VRAM registry read failed: {ex.Message}", "Hardware"); }
        return result;
    }

    private static (string Number, string Info, string Redacted) ReadSerial()
    {
        var bios = Wmi.First("Win32_BIOS");
        var product = Wmi.First("Win32_ComputerSystemProduct");
        var board = Wmi.First("Win32_BaseBoard");

        var number = bios?.Str("SerialNumber") ?? "";
        if (Wmi.IsPlaceholder(number)) number = product?.Str("IdentifyingNumber") ?? "";
        if (Wmi.IsPlaceholder(number)) number = board?.Str("SerialNumber") ?? "";
        if (Wmi.IsPlaceholder(number)) number = Loc.Unavailable;

        var lines = new List<string>();
        var firmware = bios?.Str("SMBIOSBIOSVersion");
        if (!Wmi.IsPlaceholder(firmware)) lines.Add($"System Firmware Version: {firmware}");
        var boardId = board?.Str("Product");
        if (!Wmi.IsPlaceholder(boardId)) lines.Add($"Board-ID: {boardId}");
        var uuid = product?.Str("UUID");
        var redacted = string.Join("\n", lines);
        if (!Wmi.IsPlaceholder(uuid)) lines.Add($"Hardware UUID: {uuid}");
        return (number, string.Join("\n", lines), redacted);
    }

    private static string ReadBootloader()
    {
        var firmware = Environment.GetEnvironmentVariable("firmwaretype");
        return string.Equals(firmware, "UEFI", StringComparison.OrdinalIgnoreCase)
            ? "Windows Boot Manager (UEFI)"
            : "Windows Boot Manager (Legacy BIOS)";
    }

    private static List<VolumeSnapshot> ReadStorage()
    {
        var drives = DriveInfo.GetDrives()
            .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
            .ToList();
        if (drives.Count == 0) return new List<VolumeSnapshot>();

        var systemRoot = Path.GetPathRoot(Environment.SystemDirectory) ?? @"C:\";
        var devices = DiskDevices();
        var volumes = new List<VolumeSnapshot>();
        foreach (var drive in drives)
        {
            var letter = drive.Name.TrimEnd('\\');
            devices.TryGetValue(letter, out var device);
            var medium = device?.Medium ?? StorageMedium.Unknown;
            var protocol = device?.Protocol ?? "";
            var isInternal = !protocol.Contains("USB", StringComparison.OrdinalIgnoreCase);

            var name = drive.VolumeLabel;
            if (string.IsNullOrWhiteSpace(name)) name = letter;

            var available = drive.AvailableFreeSpace;
            var total = drive.TotalSize;
            volumes.Add(new VolumeSnapshot(
                Id: drive.Name,
                Name: name,
                Path: drive.Name,
                TotalBytes: total,
                AvailableBytes: available,
                UsedBytes: Math.Max(0, total - available),
                Medium: medium,
                IsInternal: isInternal,
                Protocol: protocol,
                IsStartupDisk: string.Equals(drive.Name, systemRoot, StringComparison.OrdinalIgnoreCase)));
        }

        // Startup disk must be first, as in the original application.
        return volumes.OrderByDescending(v => v.IsStartupDisk).ToList();
    }

    private sealed record DiskDevice(StorageMedium Medium, string Protocol);

    private static Dictionary<string, DiskDevice> DiskDevices()
    {
        var result = new Dictionary<string, DiskDevice>(StringComparer.OrdinalIgnoreCase);
        var disks = Wmi.Query("Win32_DiskDrive").ToDictionary(
            r => r.Str("DeviceID") ?? "", r => r, StringComparer.OrdinalIgnoreCase);

        var physical = Wmi.Query("MSFT_PhysicalDisk", @"root\Microsoft\Windows\Storage")
            .ToDictionary(r => r.Num("DeviceId").ToString(), r => r);

        foreach (var link in Wmi.Query("Win32_LogicalDiskToPartition"))
        {
            var dependent = link.Str("Dependent") ?? "";
            var partition = link.Str("Antecedent") ?? "";
            var letter = Extract(dependent, "Win32_LogicalDisk.DeviceID=");
            var partitionId = Extract(partition, "Win32_DiskPartition.DeviceID=");
            if (letter.Length == 0 || partitionId.Length == 0) continue;

            var index = "";
            foreach (var join in Wmi.Query("Win32_DiskDriveToDiskPartition"))
            {
                var diskPath = join.Str("Antecedent") ?? "";
                var partPath = join.Str("Dependent") ?? "";
                if (Extract(partPath, "Win32_DiskPartition.DeviceID=") == partitionId)
                {
                    var diskId = Extract(diskPath, "Win32_DiskDrive.DeviceID=");
                    if (disks.TryGetValue(diskId, out var disk)) index = disk.Num("Index").ToString();
                    break;
                }
            }

            disks.TryGetValue(FindDiskId(partitionId), out var drive);
            if (drive is null) continue;

            var protocol = drive.Str("InterfaceType") ?? (drive.Str("MediaType") ?? "");
            var medium = StorageMedium.Unknown;
            if (physical.TryGetValue(index, out var phys))
            {
                medium = phys.Num("MediaType") switch { 4 => StorageMedium.Ssd, 3 => StorageMedium.Hdd, _ => StorageMedium.Unknown };
                protocol = phys.Num("BusType") switch
                {
                    2 => "ATA", 4 => "SATA", 5 => "SAS", 7 => "USB", 17 => "NVMe",
                    _ => protocol,
                };
            }
            if (medium == StorageMedium.Unknown)
            {
                var model = drive.Str("Model") ?? "";
                if (model.Contains("SSD", StringComparison.OrdinalIgnoreCase) || protocol.Equals("NVMe", StringComparison.OrdinalIgnoreCase)
                    || protocol.Equals("SATA", StringComparison.OrdinalIgnoreCase) && model.Length > 0)
                    medium = StorageMedium.Ssd;
                else if (drive.Str("MediaType")?.Contains("Removable", StringComparison.OrdinalIgnoreCase) == true)
                    medium = StorageMedium.Hdd;
            }
            result[letter.TrimEnd('\\')] = new DiskDevice(medium, protocol);
        }
        return result;
    }

    private static string FindDiskId(string partitionId)
    {
        foreach (var join in Wmi.Query("Win32_DiskDriveToDiskPartition"))
        {
            if (Extract(join.Str("Dependent") ?? "", "Win32_DiskPartition.DeviceID=") == partitionId)
                return Extract(join.Str("Antecedent") ?? "", "Win32_DiskDrive.DeviceID=");
        }
        return "";
    }

    private static string Extract(string path, string prefix)
    {
        var at = path.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        if (at < 0) return "";
        var value = path[(at + prefix.Length)..].Trim('"', ' ', '\n', '\r');
        // WMI association paths escape the backslashes of "\\.\PHYSICALDRIVE0" as "\\\\.\\...".
        return value.Replace(@"\\", @"\");
    }

    private static List<DisplaySnapshot> ReadDisplays()
    {
        var result = new List<DisplaySnapshot>();
        var monitors = Wmi.Query("WmiMonitorID", @"root\wmi");
        var geometry = Wmi.Query("WmiMonitorBasicDisplayParams", @"root\wmi");

        foreach (var screen in Screen.AllScreens)
        {
            var device = screen.DeviceName;
            var suffix = device.Split('\\').LastOrDefault() ?? device;
            var monitor = monitors.FirstOrDefault(m => (m.Str("InstanceName") ?? "").Contains(suffix, StringComparison.OrdinalIgnoreCase));
            var panel = geometry.FirstOrDefault(g => (g.Str("InstanceName") ?? "").Contains(suffix, StringComparison.OrdinalIgnoreCase));

            var name = monitor is not null ? WmiUtf16(monitor["UserFriendlyName"]) : "";
            if (string.IsNullOrWhiteSpace(name)) name = DisplayNative.MonitorName(device);
            if (string.IsNullOrWhiteSpace(name) || name.Contains("Generic PnP Monitor", StringComparison.OrdinalIgnoreCase))
                name = $"Display {result.Count + 1}";

            var current = DisplayNative.CurrentMode(device);
            var logical = (screen.Bounds.Width, screen.Bounds.Height);
            // Use the display's currently selected mode, not the maximum available/native resolution.
            var nativeWidth = current.Width > 0 ? current.Width : logical.Width;
            var nativeHeight = current.Height > 0 ? current.Height : logical.Height;
            var scale = DisplayNative.ScaleFactor(screen.Bounds);

            double? inches = null;
            if (panel is not null)
            {
                var w = panel.Num("MaxHorizontalImageSize");
                var h = panel.Num("MaxVerticalImageSize");
                if (w > 0 && h > 0) inches = Math.Sqrt(w * w + h * h) / 2.54;
            }
            // EnumDisplaySettings already reports the active orientation; no extra swap.

            var vendor = VendorNumber(monitor is not null ? WmiUtf16(monitor["ManufacturerName"]) : "");
            var modelNumber = 0;
            if (monitor is not null && monitor["ProductCodeID"] is ushort[] codes && codes.Length > 0) modelNumber = codes[0];
            var isBuiltIn = name.Contains("internal", StringComparison.OrdinalIgnoreCase)
                            || name.Contains("built-in", StringComparison.OrdinalIgnoreCase)
                            || name.Contains("integrated", StringComparison.OrdinalIgnoreCase);

            result.Add(new DisplaySnapshot(
                Id: device,
                Name: name,
                IsBuiltIn: isBuiltIn,
                VendorNumber: vendor,
                ModelNumber: modelNumber,
                NativeWidth: nativeWidth,
                NativeHeight: nativeHeight,
                LogicalWidth: logical.Width,
                LogicalHeight: logical.Height,
                DiagonalInches: inches,
                RefreshRate: current.Refresh > 0 ? current.Refresh : null,
                ScaleFactor: scale));
        }
        return result;
    }

    private static string WmiUtf16(object? value) => value switch
    {
        ushort[] array => new string(array.Select(c => (char)c).Where(c => c != '\0').ToArray()).Trim(),
        string text => text.Trim('\0', ' '),
        _ => "",
    };

    /// <summary>EDID PNP manufacturer code ("APP" -> 0x0610) from the 3-character WMI name.</summary>
    private static int VendorNumber(string manufacturer)
    {
        var s = manufacturer.Trim();
        if (s.Length < 3) return 0;
        return ((s[0] - '@') << 10) | ((s[1] - '@') << 5) | (s[2] - '@');
    }

    private static string DisplayTooltip(DisplaySnapshot d)
    {
        var lines = new List<string> { d.Name, $"{Loc.Resolution} {d.Resolution}" };
        if ((d.LogicalWidth, d.LogicalHeight) != (d.NativeWidth, d.NativeHeight))
            lines.Add($"{Loc.LooksLike} {d.LogicalResolution}");
        if (d.DiagonalInches is not null)
        {
            var inches = Math.Round(d.DiagonalInches.Value, 1).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            lines.Add($"Size: {inches}-inch");
        }
        if (d.RefreshRate is not null) lines.Add($"{Loc.RefreshRate} {d.RefreshRate:0.#} Hz");
        lines.Add($"{Loc.BuiltIn} {(d.IsBuiltIn ? Loc.Yes : Loc.No)}");
        if (d.ScaleFactor != 1) lines.Add($"{Loc.Scale} {d.ScaleFactor:0.##}x");
        return string.Join("\n", lines);
    }
}
