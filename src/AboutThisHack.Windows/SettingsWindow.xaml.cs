using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace AboutThisHack.Windows;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        LoadCurrent();
    }

    private void LoadCurrent()
    {
        var custom = CustomLogoStore.DisplayImage();
        LogoPreview.Source = custom ?? MainViewModel.ImageAsset(MacOSIdentity.Artwork);
        ResetButton.IsEnabled = CustomLogoStore.HasCustomLogo;
        SetStatus(custom is not null ? Loc.CustomActive : Loc.DefaultActive,
            custom is not null ? Brushes.SeaGreen : Brushes.Gray);
    }

    private void Choose_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "PNG image (*.png)|*.png",
            CheckFileExists = true,
        };
        if (dialog.ShowDialog() == true) Apply(dialog.FileName);
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            CustomLogoStore.Reset();
            LoadCurrent();
            SetStatus(Loc.ResetSuccess, Brushes.SeaGreen);
        }
        catch (Exception ex) { SetStatus(ex.Message, Brushes.IndianRed); }
    }

    private void Logo_Drop(object sender, System.Windows.DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop) && e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            Apply(files[0]);
    }

    private void Logo_DragOver(object sender, System.Windows.DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void Apply(string path)
    {
        try
        {
            CustomLogoStore.ValidateAndSave(path);
            LogoPreview.Source = CustomLogoStore.DisplayImage();
            ResetButton.IsEnabled = true;
            SetStatus(Loc.LogoSuccess, Brushes.SeaGreen);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, Brushes.IndianRed);
            System.Media.SystemSounds.Beep.Play();
        }
    }

    private void SetStatus(string text, System.Windows.Media.Brush color)
    {
        StatusText.Text = text;
        StatusText.Foreground = color;
    }
}
