using System.IO;

namespace AboutThisHack.Windows;

/// <summary>
/// The Windows port deliberately presents itself as macOS 27 "Golden Gate", matching the
/// original application's newest supported release. Only the OS identity is emulated — all
/// hardware values come from the real Windows machine.
/// </summary>
public sealed record MacVersion(string Key, string Name, string Version, string Build, string Artwork, int DarwinMajor, string? Prefix = null)
{
    public string Kernel =>
        $"Darwin Kernel Version {DarwinMajor}.0.0: Mon Aug 24 20:12:00 PDT 2026; " +
        $"root:xnu-{DarwinMajor}345.101.2~1/RELEASE_X86_64\n" +
        "System Integrity Protection: Enabled";

    public int MajorVersion => int.TryParse(Version.Split('.')[0], out var n) ? n : 0;
    public string OsPrefix => Prefix ?? MacOSIdentity.Prefix;
}

/// <summary>
/// The Windows port deliberately presents itself as macOS. The selected release can be
/// changed from Support → Install macOS…; hardware values still come from the real PC.
/// </summary>
public static class MacOSIdentity
{
    public const string Prefix = "macOS";
    public const bool SpoofModel = true;
    public const bool SpoofBootloader = true;
    public const string DownloadUrl = "https://support.apple.com/en-us/102655";

    /// <summary>Hackintosh model shown on Overview; editable from Support.</summary>
    public static string ModelName { get; private set; } = "Mac Pro (2026)";
    public static string ModelIdentifier { get; private set; } = "MacPro8,1";
    public static string SerialOverride { get; private set; } = "";

    /// <summary>User-overridable hardware rows shown on Overview.</summary>
    public static string CpuOverride { get; private set; } = "";
    public static string MemoryOverride { get; private set; } = "";
    public static string StartupDiskOverride { get; private set; } = "";
    public static string GraphicsOverride { get; private set; } = "";
    public static string BootloaderOverride { get; private set; } = "";

    /// <summary>macOS 26 Tahoe and macOS 27 Golden Gate use Liquid Glass styling.</summary>
    public static bool IsGlass => Current.MajorVersion >= 26;

    public static readonly MacVersion ElCapitan = new("elCapitan", "El Capitan", "10.11.6", "15G31", "ElCapitan", 15, Prefix: "OS X");
    public static readonly MacVersion Sierra = new("sierra", "Sierra", "10.12.6", "16G29", "Sierra", 16);
    public static readonly MacVersion HighSierra = new("highSierra", "High Sierra", "10.13.6", "17G14042", "HighSierra", 17);
    public static readonly MacVersion Mojave = new("mojave", "Mojave", "10.14.6", "18G103", "Mojave", 18);
    public static readonly MacVersion Catalina = new("catalina", "Catalina", "10.15.7", "19H15", "Catalina", 19);
    public static readonly MacVersion BigSur = new("bigSur", "Big Sur", "11.7.10", "20G1427", "BigSur", 20);
    public static readonly MacVersion Monterey = new("monterey", "Monterey", "12.7.6", "21G1326", "Monterey", 21);
    public static readonly MacVersion Ventura = new("ventura", "Ventura", "13.6.9", "22G740", "Ventura", 22);
    public static readonly MacVersion Sonoma = new("sonoma", "Sonoma", "14.7.8", "23J1234", "Sonoma", 23);
    public static readonly MacVersion Sequoia = new("sequoia", "Sequoia", "15.7.1", "24G222", "Sequoia", 24);
    public static readonly MacVersion Tahoe = new("tahoe", "Tahoe", "26.0.1", "25A100", "Tahoe", 25);
    public static readonly MacVersion GoldenGate = new("goldenGate", "Golden Gate", "27.0", "27A101", "Golden Gate", 27);

    public static readonly IReadOnlyList<MacVersion> All =
        new[] { ElCapitan, Sierra, HighSierra, Mojave, Catalina, BigSur, Monterey, Ventura, Sonoma, Sequoia, Tahoe, GoldenGate };

    public static MacVersion Current { get; private set; } = GoldenGate;
    public static event Action? Changed;

    public static string Name => Current.Name;
    public static string Version => Current.Version;
    public static string Build => Current.Build;
    public static string Artwork => Current.Artwork;
    public static string Kernel => Current.Kernel;

    public static void Initialize()
    {
        var key = Prefs.GetString("macOSVersion", GoldenGate.Key);
        Current = All.FirstOrDefault(v => v.Key == key) ?? GoldenGate;
        ModelName = Prefs.GetString("macModelName", "Mac Pro (2026)");
        ModelIdentifier = Prefs.GetString("macModelIdentifier", "MacPro8,1");
        SerialOverride = Prefs.GetString("customSerial", "");
        CpuOverride = Prefs.GetString("customCpu", "");
        MemoryOverride = Prefs.GetString("customMemory", "");
        StartupDiskOverride = Prefs.GetString("customStartupDisk", "");
        GraphicsOverride = Prefs.GetString("customGraphics", "");
        BootloaderOverride = Prefs.GetString("customBootloader", "");
    }

    public static void SetCurrent(MacVersion version)
    {
        Current = version;
        Prefs.Set("macOSVersion", version.Key);
        Changed?.Invoke();
    }

    public static void SetModel(string name, string identifier)
    {
        ModelName = name.Trim().Length > 0 ? name.Trim() : "Mac Pro (2026)";
        ModelIdentifier = identifier.Trim().Length > 0 ? identifier.Trim() : "MacPro8,1";
        Prefs.Set("macModelName", ModelName);
        Prefs.Set("macModelIdentifier", ModelIdentifier);
        Changed?.Invoke();
    }

    public static void SetSerial(string serial)
    {
        SerialOverride = serial.Trim();
        Prefs.Set("customSerial", SerialOverride);
        Changed?.Invoke();
    }

    public static void SetIdentity(string name, string identifier, string serial)
    {
        ModelName = name.Trim().Length > 0 ? name.Trim() : "Mac Pro (2026)";
        ModelIdentifier = identifier.Trim().Length > 0 ? identifier.Trim() : "MacPro8,1";
        SerialOverride = serial.Trim();
        Prefs.Set("macModelName", ModelName);
        Prefs.Set("macModelIdentifier", ModelIdentifier);
        Prefs.Set("customSerial", SerialOverride);
        Changed?.Invoke();
    }

    public static void SetHardware(string cpu, string memory, string startupDisk, string graphics, string bootloader)
    {
        CpuOverride = cpu.Trim();
        MemoryOverride = memory.Trim();
        StartupDiskOverride = startupDisk.Trim();
        GraphicsOverride = graphics.Trim();
        BootloaderOverride = bootloader.Trim();
        Prefs.Set("customCpu", CpuOverride);
        Prefs.Set("customMemory", MemoryOverride);
        Prefs.Set("customStartupDisk", StartupDiskOverride);
        Prefs.Set("customGraphics", GraphicsOverride);
        Prefs.Set("customBootloader", BootloaderOverride);
        Changed?.Invoke();
    }

    public static void ClearHardware()
    {
        SetHardware("", "", "", "", "");
    }
}

/// <summary>Latest OpenCore release from GitHub, cached for a day; used for the Bootloader row.</summary>
public static class OpenCoreController
{
    private const string ApiUrl = "https://api.github.com/repos/acidanthera/OpenCorePkg/releases/latest";
    private const string Fallback = "1.0.8";
    private static string? cached;

    public static string Version()
    {
        if (cached is not null) return cached;
        var stored = Prefs.GetString("openCoreVersion", "");
        var checkedAt = Prefs.GetString("openCoreChecked", "");
        if (stored.Length > 0 && DateTime.TryParse(checkedAt, out var when) && DateTime.Now - when < TimeSpan.FromDays(1))
            return cached = stored;

        try
        {
            using var client = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(6) };
            client.DefaultRequestHeaders.UserAgent.Add(
                new System.Net.Http.Headers.ProductInfoHeaderValue("About-This-Hack", "1.0"));
            var json = client.GetStringAsync(ApiUrl).GetAwaiter().GetResult();
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
            var parsed = tag.TrimStart('v', 'V');
            if (System.Version.TryParse(parsed.Split('-')[0], out var version))
            {
                cached = version.ToString();
                Prefs.Set("openCoreVersion", cached);
                Prefs.Set("openCoreChecked", DateTime.Now.ToString("O"));
                return cached;
            }
        }
        catch (Exception ex) { ATHLog.Warning($"OpenCore version check failed: {ex.Message}", "Hardware"); }

        return cached = stored.Length > 0 ? stored : Fallback;
    }
}

public sealed class OverviewSnapshot
{
    public string OsPrefix { get; init; } = MacOSIdentity.Prefix;
    public string OsName { get; init; } = MacOSIdentity.Name;
    public string OsVersionString { get; init; } = "";
    public string OsBuildTooltip { get; init; } = MacOSIdentity.Kernel;
    public string OsImageName { get; init; } = MacOSIdentity.Artwork;
    public string MacModelTitle { get; init; } = "";
    public string MacModelTooltip { get; init; } = "";
    public string Cpu { get; init; } = "";
    public string CpuTooltip { get; init; } = "";
    public string Memory { get; init; } = "";
    public string MemoryTooltip { get; init; } = "";
    public string MemoryTooltipRedacted { get; init; } = "";
    public string StartupDisk { get; init; } = "";
    public string StartupDiskTooltip { get; init; } = "";
    public string DisplaySummary { get; init; } = "";
    public string DisplayTooltip { get; init; } = "";
    public string Graphics { get; init; } = "";
    public string GraphicsTooltip { get; init; } = "";
    public string SerialNumber { get; init; } = "";
    public string SerialTooltip { get; init; } = "";
    public string SerialTooltipRedacted { get; init; } = "";
    public string Bootloader { get; init; } = "";
    public string BootloaderTooltip { get; init; } = "";
    public bool IsIMac { get; init; }
}

public sealed record DisplaySnapshot(
    string Id,
    string Name,
    bool IsBuiltIn,
    int VendorNumber,
    int ModelNumber,
    int NativeWidth,
    int NativeHeight,
    int LogicalWidth,
    int LogicalHeight,
    double? DiagonalInches,
    double? RefreshRate,
    double ScaleFactor)
{
    public string Resolution => $"{NativeWidth} × {NativeHeight}";
    public string LogicalResolution => $"{LogicalWidth} × {LogicalHeight}";

    public string ResolutionSummary
    {
        get
        {
            if (DiagonalInches is null) return Resolution;
            var inches = Math.Round(DiagonalInches.Value, 1).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            return $"{inches}-inch {Resolution}";
        }
    }

    public string RefreshLine
    {
        get
        {
            var parts = new List<string>();
            if (RefreshRate is > 0) parts.Add($"{RefreshRate.Value:0.#} Hz");
            if (ScaleFactor > 1) parts.Add($"HiDPI ({ScaleFactor:0.##}x)");
            return parts.Count == 0 ? "" : string.Join(" · ", parts);
        }
    }

    /// <summary>Asset names from the original About This Hack artwork set.</summary>
    public string ArtworkName
    {
        get
        {
            if (IsBuiltIn) return "macbook";
            if (Name.Contains("iPad", StringComparison.OrdinalIgnoreCase)) return "ipad";
            if (VendorNumber == 0x0610) return "appledisp";
            if (Name.Contains("LG", StringComparison.OrdinalIgnoreCase) && (Name.Contains("4K") || Name.Contains("5K"))) return "LG4K";
            return "genericLCD";
        }
    }
}

public enum StorageMedium { Ssd, Hdd, Unknown }

public sealed record VolumeSnapshot(
    string Id,
    string Name,
    string Path,
    long TotalBytes,
    long AvailableBytes,
    long UsedBytes,
    StorageMedium Medium,
    bool IsInternal,
    string Protocol,
    bool IsStartupDisk)
{
    public string LocationKey => IsInternal ? "Internal" : "External";
    public string MediumText => Medium switch
    {
        StorageMedium.Ssd => "SSD",
        StorageMedium.Hdd => "HDD",
        _ => Loc.UnknownMedium,
    };
    public string LocationText => IsInternal ? Loc.Internal : Loc.External;
    public string TotalText => TotalBytes > 0 ? Format.Bytes(TotalBytes) : "—";
    public string AvailableText => TotalBytes > 0 ? Format.Bytes(AvailableBytes) : "—";
    public string UsedText => TotalBytes > 0 ? $"{Format.Bytes(UsedBytes)} {Loc.Used}" : "—";
    public double PercentUsed => TotalBytes > 0 ? Math.Clamp((double)UsedBytes / TotalBytes, 0, 1) : 0;
    public string CapacityHeadline => TotalBytes > 0
        ? string.Format(Loc.Capacity + ": {0} ({1} " + Loc.Available + ")", TotalText, AvailableText)
        : "—";
    public string CapacityTooltip => TotalBytes > 0
        ? $"{TotalText} ({AvailableText} {Loc.Available})\n{Protocol}"
        : Protocol;
    public string ArtworkName => Medium == StorageMedium.Unknown
        ? "Unknown"
        : $"{MacOSIdentity.Artwork} {LocationKey} {MediumText}";
}

public sealed record HardwareSnapshot(
    string CpuName,
    string CpuInfo,
    string Memory,
    string MemoryInfo,
    string MemoryInfoRedacted,
    string GpuName,
    string GpuInfo,
    string Serial,
    string SerialInfo,
    string SerialInfoRedacted,
    string Bootloader,
    string ModelTitle,
    string ModelTooltip,
    string StartupDisk,
    string StartupDiskInfo,
    string DisplaySummary,
    string DisplayInfo,
    IReadOnlyList<DisplaySnapshot> Displays,
    IReadOnlyList<VolumeSnapshot> Volumes)
{
    public OverviewSnapshot ToOverview() => new()
    {
        OsPrefix = MacOSIdentity.Current.OsPrefix,
        OsName = MacOSIdentity.Name,
        OsVersionString = string.Format(Loc.VersionFormat, MacOSIdentity.Version, MacOSIdentity.Build),
        OsBuildTooltip = MacOSIdentity.Kernel,
        OsImageName = MacOSIdentity.Artwork,
        MacModelTitle = ModelTitle,
        MacModelTooltip = ModelTooltip,
        Cpu = CpuName,
        CpuTooltip = Trim($"{CpuName}\n{CpuInfo}"),
        Memory = Memory,
        MemoryTooltip = Trim(MemoryInfo),
        MemoryTooltipRedacted = Trim(MemoryInfoRedacted),
        StartupDisk = StartupDisk,
        StartupDiskTooltip = Trim(StartupDiskInfo),
        DisplaySummary = DisplaySummary,
        DisplayTooltip = Trim(DisplayInfo),
        Graphics = GpuName,
        GraphicsTooltip = Trim(GpuInfo),
        SerialNumber = Serial,
        SerialTooltip = Trim(SerialInfo),
        SerialTooltipRedacted = Trim(SerialInfoRedacted),
        Bootloader = Bootloader,
        BootloaderTooltip = Bootloader,
        IsIMac = ModelTitle.StartsWith("iMac", StringComparison.OrdinalIgnoreCase),
    };

    private static string Trim(string text) => string.Join("\n",
        text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0));
}

public static class Format
{
    /// <summary>Byte count in the decimal style used by the original macOS application.</summary>
    public static string Bytes(double bytes)
    {
        string[] units = { "bytes", "KB", "MB", "GB", "TB", "PB" };
        var value = Math.Abs(bytes);
        var index = 0;
        while (value >= 1000 && index < units.Length - 1) { value /= 1000; index++; }
        var digits = index <= 1 || value >= 100 ? "0" : value >= 10 ? "0" : "0.#";
        return $"{value.ToString(digits, System.Globalization.CultureInfo.InvariantCulture)} {units[index]}";
    }

    public static string Mhz(long mhz) => mhz > 0 ? $"{mhz} MHz" : "";

    public static string Cache(int kb) => kb >= 1024
        ? $"{kb / 1024d:0.#} MB"
        : $"{kb} KB";
}

/// <summary>Minimal unified-style logger, kept for parity with the original app.</summary>
public static class ATHLog
{
    private static readonly object Gate = new();
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AboutThisHack", "about-this-hack.log");

    public static void Info(string message, string category) => Write("INFO", message, category);
    public static void Warning(string message, string category) => Write("WARN", message, category);
    public static void Error(string message, string category) => Write("ERROR", message, category);

    private static void Write(string level, string message, string category)
    {
        try
        {
            lock (Gate)
            {
                var dir = Path.GetDirectoryName(LogPath)!;
                Directory.CreateDirectory(dir);
                File.AppendAllText(LogPath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] [{category}] {message}{Environment.NewLine}");
            }
        }
        catch { /* Logging must never break the UI. */ }
    }
}
