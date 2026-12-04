using System.Globalization;
using System.IO;
using System.Windows;

namespace AboutThisHack.Windows;

/// <summary>
/// Entry point. Hardware probes start on a background thread before the first window is created.
/// </summary>
public partial class App : System.Windows.Application
{
    public static readonly Version AppVersion = new(2, 1, 0, 1);
    public const string AppVersionName = "2.1.0.1 Hot Fix";

    public App()
    {
        DispatcherUnhandledException += (_, args) =>
        {
            ATHLog.Error(args.Exception.ToString(), "Crash");
            try
            {
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "about-this-hack-crash.txt"),
                    args.Exception.ToString());
            }
            catch { }
            args.Handled = true;
            Shutdown();
        };
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // English is the base language; other languages are opt-in via -lang:.
        var language = e.Args.FirstOrDefault(a => a.StartsWith("-lang:", StringComparison.OrdinalIgnoreCase))?[6..]
                       ?? "en";
        Loc.Language = language.ToLowerInvariant() switch
        {
            "ru" => AppLanguage.Russian,
            "es" => AppLanguage.Spanish,
            "fr" => AppLanguage.French,
            _ => AppLanguage.English,
        };

        MacOSIdentity.Initialize();
        ThemeController.Apply(Prefs.GetBool("darkTheme", true));
        GlassController.Update();
        MacOSIdentity.Changed += () => Dispatcher.Invoke(GlassController.Update);

        // The emulated macOS build is a deliberate part of this port (see MacOSIdentity).
        ATHLog.Info("Application starting", "System");

        var dumpArg = Environment.GetCommandLineArgs()
            .FirstOrDefault(a => a.StartsWith("-dump:", StringComparison.OrdinalIgnoreCase));
        if (dumpArg is not null)
        {
            var hw = HardwareCollector.Load();
            var s = hw.ToOverview();
            var lines = new[]
            {
                $"OS: {s.OsPrefix} {s.OsName} {s.OsVersionString} ({s.OsBuildTooltip})",
                $"Model: {s.MacModelTitle}",
                $"CPU: {s.Cpu}\nCPU details: {s.CpuTooltip}",
                $"Memory: {s.Memory}\nMemory details: {s.MemoryTooltip}",
                $"GPU: {s.Graphics}\nGPU details: {s.GraphicsTooltip}",
                $"Display: {s.DisplaySummary}\nDisplay details: {s.DisplayTooltip}",
                $"Startup disk: {s.StartupDisk}\nDetails: {s.StartupDiskTooltip}",
                $"Serial: {s.SerialNumber}\nBootloader: {s.Bootloader}",
                "Volumes:\n" + string.Join("\n", hw.Volumes.Select(v => $"  {v.Name}: {v.TotalText}, {v.MediumText}, {v.LocationText}, '{v.Protocol}'")),
            };
            File.WriteAllText(dumpArg[6..], string.Join("\n", lines));
            Shutdown();
            return;
        }

        // Optional convenience: apply a custom logo before the window is shown.
        var logoArg = Environment.GetCommandLineArgs()
            .FirstOrDefault(a => a.StartsWith("-apply-logo:", StringComparison.OrdinalIgnoreCase));
        if (logoArg is not null)
        {
            try { CustomLogoStore.ValidateAndSave(logoArg[11..]); }
            catch (Exception ex) { ATHLog.Warning($"Could not apply logo: {ex.Message}", "UI"); }
        }

        var tabArg = Environment.GetCommandLineArgs()
            .FirstOrDefault(a => a.StartsWith("-tab:", StringComparison.OrdinalIgnoreCase));
        if (tabArg is not null && int.TryParse(tabArg[5..], out var tab))
            Prefs.Set("selectedTab", Math.Clamp(tab, 0, 3));

        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        ATHLog.Info("Application terminating", "System");
        base.OnExit(e);
    }
}
