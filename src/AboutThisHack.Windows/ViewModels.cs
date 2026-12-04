using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AboutThisHack.Windows;

public sealed class RelayCommand : ICommand
{
    private readonly Action<object?> execute;
    private readonly Func<object?, bool>? canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        this.execute = execute;
        this.canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => execute(parameter);
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

/// <summary>Tiny JSON preferences file replacing UserDefaults from the macOS version.</summary>
public static class Prefs
{
    private static readonly string Path = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AboutThisHack", "prefs.json");
    private static Dictionary<string, object>? data;

    private static Dictionary<string, object> Data
    {
        get
        {
            if (data is not null) return data;
            try
            {
                data = File.Exists(Path)
                    ? JsonSerializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path)) ?? new()
                    : new();
            }
            catch { data = new(); }
            return data;
        }
    }

    public static int GetInt(string key, int fallback)
    {
        if (!Data.TryGetValue(key, out var value)) return fallback;
        if (value is int n) return n;
        if (value is long l) return (int)l;
        if (value is JsonElement e && e.TryGetInt32(out var parsed)) return parsed;
        return fallback;
    }

    public static string GetString(string key, string fallback)
    {
        if (!Data.TryGetValue(key, out var value)) return fallback;
        if (value is string s) return s;
        if (value is JsonElement e && e.ValueKind == JsonValueKind.String) return e.GetString() ?? fallback;
        return fallback;
    }

    public static bool GetBool(string key, bool fallback)
    {
        if (!Data.TryGetValue(key, out var value)) return fallback;
        if (value is bool b) return b;
        if (value is JsonElement e && e.ValueKind is JsonValueKind.True or JsonValueKind.False)
            return e.ValueKind == JsonValueKind.True;
        return fallback;
    }

    public static void Set(string key, object value)
    {
        Data[key] = value;
        try
        {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
            File.WriteAllText(Path, JsonSerializer.Serialize(Data));
        }
        catch { /* Preferences are best effort. */ }
    }
}

public sealed class MainViewModel : INotifyPropertyChanged
{
    public const string RepoUrl = "https://github.com/0xCUB3/About-This-Hack";
    public const string WindowsPortRepoUrl = "https://github.com/renelety3/About-This-Hack-Windows";
    public const string IssuesUrl = RepoUrl + "/issues";
    public const string MacUserGuideUrl = "https://support.apple.com/guide/mac-help/welcome/mac";
    public const string WhatsNewUrl = "https://www.apple.com/macos/";
    public const string AppleSupportUrl = "https://support.apple.com";
    public const string HackintoshUrl = "https://dortania.github.io/OpenCore-Install-Guide/";
    public const string MacBasicsUrl = "https://support.apple.com/guide/mac-help/welcome/mac";
    public const string MacManualUrl = "https://support.apple.com/manuals";

    private int selectedTab;
    private OverviewSnapshot overview = new();
    private ImageSource logo = new BitmapImage();
    private bool isSerialHidden;
    private string statusText = "";
    private readonly System.Windows.Threading.DispatcherTimer statusTimer;

    public MainViewModel()
    {
        selectedTab = Math.Clamp(Prefs.GetInt("selectedTab", 0), 0, 3);
        isSerialHidden = Prefs.GetBool("hideSerial", false);

        Tabs = new[] { Loc.Overview, Loc.Displays, Loc.Storage, Loc.Support };
        Displays = new ObservableCollection<DisplaySnapshot>();
        Volumes = new ObservableCollection<VolumeSnapshot>();

        SelectTabCommand = new RelayCommand(p =>
        {
            if (p is int i) SelectedTab = i;
            else if (p is string s && int.TryParse(s, out var n)) SelectedTab = n;
        });
        ToggleSerialCommand = new RelayCommand(_ =>
        {
            IsSerialHidden = !IsSerialHidden;
            Prefs.Set("hideSerial", IsSerialHidden);
            OnPropertyChanged(nameof(SerialDisplay));
            OnPropertyChanged(nameof(SerialTooltipDisplay));
            OnPropertyChanged(nameof(SerialToggleLabel));
        });
        CopyValueCommand = new RelayCommand(p => Copy(p?.ToString() ?? ""));
        CopySystemInfoCommand = new RelayCommand(_ => CopySystemInfo());
        OpenLinkCommand = new RelayCommand(p => { if (p is string url) Shell.Open(url); });
        OpenSystemReportCommand = new RelayCommand(_ => Shell.Open("msinfo32.exe"));
        OpenSoftwareUpdateCommand = new RelayCommand(_ => Shell.Open("ms-settings:windowsupdate"));
        OpenDisplaySettingsCommand = new RelayCommand(_ => Shell.Open("ms-settings:display"));
        OpenStorageSettingsCommand = new RelayCommand(_ => Shell.Open("ms-settings:storagesense"));
        CheckUpdatesCommand = new RelayCommand(async _ => await CheckUpdates());
        OpenSettingsCommand = new RelayCommand(_ =>
        {
            var settings = new SettingsWindow { Owner = Application.Current.MainWindow };
            settings.ShowDialog();
            RefreshLogo();
        });
        OpenInstallCommand = new RelayCommand(_ =>
        {
            var installer = new InstallMacWindow { Owner = Application.Current.MainWindow };
            installer.ShowDialog();
        });
        OpenEditIdentityCommand = new RelayCommand(_ =>
        {
            var editor = new EditIdentityWindow { Owner = Application.Current.MainWindow };
            editor.ShowDialog();
        });
        OpenEditHardwareCommand = new RelayCommand(_ =>
        {
            var editor = new CustomHardwareWindow { Owner = Application.Current.MainWindow };
            editor.ShowDialog();
        });
        MacOSIdentity.Changed += OnMacVersionChanged;
        CustomLogoStore.Changed += () => Application.Current.Dispatcher.Invoke(RefreshLogo);

        statusTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        statusTimer.Tick += (_, _) => { StatusText = ""; statusTimer.Stop(); };

        RefreshLogo();
        _ = LoadHardwareAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string[] Tabs { get; }
    public ObservableCollection<DisplaySnapshot> Displays { get; }
    public ObservableCollection<VolumeSnapshot> Volumes { get; }

    public int SelectedTab
    {
        get => selectedTab;
        set
        {
            if (selectedTab == value) return;
            selectedTab = value;
            Prefs.Set("selectedTab", value);
            OnPropertyChanged();
        }
    }

    public OverviewSnapshot Overview
    {
        get => overview;
        private set
        {
            overview = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SerialDisplay));
            OnPropertyChanged(nameof(SerialTooltipDisplay));
        }
    }

    public ImageSource Logo
    {
        get => logo;
        private set { logo = value; OnPropertyChanged(); }
    }

    public bool IsSerialHidden
    {
        get => isSerialHidden;
        set { isSerialHidden = value; OnPropertyChanged(); }
    }

    public string SerialDisplay => IsSerialHidden ? "••••••••••••" : Overview.SerialNumber;
    public string SerialTooltipDisplay => IsSerialHidden ? Overview.SerialTooltipRedacted : Overview.SerialTooltip;
    public string SerialToggleLabel => IsSerialHidden ? Loc.ShowSerial : Loc.HideSerial;
    public string AppVersionText => $"v{App.AppVersionName}";
    public string AppNameText => Loc.AppName;

    public string StatusText
    {
        get => statusText;
        private set { statusText = value; OnPropertyChanged(); }
    }

    public ICommand SelectTabCommand { get; }
    public ICommand ToggleSerialCommand { get; }
    public ICommand CopyValueCommand { get; }
    public ICommand CopySystemInfoCommand { get; }
    public ICommand OpenLinkCommand { get; }
    public ICommand OpenSystemReportCommand { get; }
    public ICommand OpenSoftwareUpdateCommand { get; }
    public ICommand OpenDisplaySettingsCommand { get; }
    public ICommand OpenStorageSettingsCommand { get; }
    public ICommand CheckUpdatesCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand OpenInstallCommand { get; }
    public ICommand OpenEditIdentityCommand { get; }
    public ICommand OpenEditHardwareCommand { get; }

    private void OnMacVersionChanged()
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            HardwareCollector.Refresh();
            RefreshLogo();
        });
        _ = LoadHardwareAsync();
    }

    private async Task LoadHardwareAsync()
    {
        var snapshot = await Task.Run(HardwareCollector.Load);
        await Application.Current.Dispatcher.InvokeAsync(() =>
        {
            Overview = snapshot.ToOverview();
            Displays.Clear();
            foreach (var display in snapshot.Displays) Displays.Add(display);
            Volumes.Clear();
            foreach (var volume in snapshot.Volumes) Volumes.Add(volume);
        });
    }

    public void RefreshLogo()
    {
        var custom = CustomLogoStore.DisplayImage();
        Logo = custom ?? ImageAsset(Overview.OsImageName) ?? ImageAsset("Unknown")!;
    }

    internal static ImageSource? ImageAsset(string name)
    {
        try
        {
            var uri = new Uri($"pack://application:,,,/Resources/Images/{name}.png", UriKind.Absolute);
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = uri;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception ex)
        {
            ATHLog.Warning($"Missing image {name}: {ex.Message}", "UI");
            return null;
        }
    }

    private void Copy(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        try
        {
            Clipboard.SetText(text);
            Say(Loc.SystemInfoCopied);
        }
        catch (Exception ex) { ATHLog.Warning($"Clipboard failed: {ex.Message}", "UI"); }
    }

    private void Say(string message)
    {
        StatusText = message;
        statusTimer.Stop();
        statusTimer.Start();
    }

    private string FormattedSystemSummary()
    {
        var s = Overview;
        var lines = new List<string>
        {
            $"{s.OsPrefix} {s.OsName} {s.OsVersionString}",
            s.MacModelTitle,
            $"{Loc.Processor}: {s.Cpu}",
            $"{Loc.Memory}: {s.Memory}",
            $"{Loc.StartupDisk}: {s.StartupDisk}",
            $"{Loc.Display}: {s.DisplaySummary}",
            $"{Loc.Graphics}: {s.Graphics}",
        };
        if (!IsSerialHidden) lines.Add($"{Loc.SerialNumber}: {s.SerialNumber}");
        lines.Add($"{Loc.Bootloader}: {s.Bootloader}");
        return string.Join("\n", lines);
    }

    private void CopySystemInfo() => Copy(FormattedSystemSummary());

    private async Task CheckUpdates()
    {
        var result = await UpdateController.CheckAsync(App.AppVersion);
        if (result.Error is not null)
        {
            MessageBox.Show(result.Error, Loc.AppName, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (result.Latest is null)
        {
            MessageBox.Show(string.Format(Loc.UpToDateDetail, App.AppVersion), Loc.UpToDate,
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var answer = MessageBox.Show(
            string.Format(Loc.UpdateFoundDetail, result.Latest, App.AppVersion),
            Loc.UpdateFound, MessageBoxButton.YesNo, MessageBoxImage.Information);
        if (answer == MessageBoxResult.Yes) Shell.Open(UpdateController.ReleasesUrl);
    }
}
