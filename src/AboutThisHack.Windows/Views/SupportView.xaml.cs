using System.Windows;
using System.Windows.Controls;

namespace AboutThisHack.Windows.Views;

public partial class SupportView : UserControl
{
    public SupportView()
    {
        InitializeComponent();
        ThemeMenuItem.IsChecked = ThemeController.IsDark;
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button) button.ContextMenu.IsOpen = true;
    }

    private void Theme_Click(object sender, RoutedEventArgs e)
    {
        ThemeController.Toggle();
        if (sender is MenuItem item) item.IsChecked = ThemeController.IsDark;
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.MainWindow.Close();
}
