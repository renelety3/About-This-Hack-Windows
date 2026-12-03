using System.Windows;

namespace AboutThisHack.Windows;

public partial class CustomHardwareWindow : Window
{
    public CustomHardwareWindow()
    {
        InitializeComponent();
        CpuBox.Text = MacOSIdentity.CpuOverride;
        MemoryBox.Text = MacOSIdentity.MemoryOverride;
        StartupDiskBox.Text = MacOSIdentity.StartupDiskOverride;
        GraphicsBox.Text = MacOSIdentity.GraphicsOverride;
        BootloaderBox.Text = MacOSIdentity.BootloaderOverride;
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        MacOSIdentity.SetHardware(CpuBox.Text, MemoryBox.Text, StartupDiskBox.Text, GraphicsBox.Text, BootloaderBox.Text);
        Close();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        MacOSIdentity.ClearHardware();
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
