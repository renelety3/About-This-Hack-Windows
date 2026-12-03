using System.Windows;

namespace AboutThisHack.Windows;

/// <summary>
/// Lets the user switch the emulated macOS release. Real macOS installers cannot be
/// installed on Windows, so this changes the identity shown by the app and links to
/// Apple's download page for an actual installation on supported hardware.
/// </summary>
public partial class InstallMacWindow : Window
{
    public InstallMacWindow()
    {
        InitializeComponent();
        VersionList.ItemsSource = MacOSIdentity.All;
        VersionList.SelectedItem = MacOSIdentity.Current;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        var current = MacOSIdentity.Current;
        StatusText.Text = string.Format(Loc.CurrentVersion, $"{current.Name} {current.Version}");
    }

    private async void Install_Click(object sender, RoutedEventArgs e)
    {
        if (VersionList.SelectedItem is not MacVersion selected) return;

        InstallButton.IsEnabled = false;
        Progress.Value = 0;
        for (var percent = 0; percent <= 100; percent += 4)
        {
            Progress.Value = percent;
            StatusText.Text = string.Format(Loc.Installing, $"{selected.Name} {selected.Version}");
            await Task.Delay(24);
        }

        MacOSIdentity.SetCurrent(selected);
        StatusText.Text = string.Format(Loc.Installed, $"{selected.Name} {selected.Version}");
        InstallButton.IsEnabled = true;
        await Task.Delay(600);
        Close();
    }

    private void Downloads_Click(object sender, RoutedEventArgs e) => Shell.Open(MacOSIdentity.DownloadUrl);

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
