using System.Windows;
using System.Windows.Controls;

namespace AboutThisHack.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
        ThemeMenuItem.IsChecked = ThemeController.IsDark;
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button b) b.ContextMenu.IsOpen = true;
    }

    private void Theme_Click(object sender, RoutedEventArgs e)
    {
        ThemeController.Toggle();
        ThemeMenuItem.IsChecked = ThemeController.IsDark;
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
