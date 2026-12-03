using System.Windows;

namespace AboutThisHack.Windows;

/// <summary>Swaps a resource dictionary at runtime; every themed XAML value is a DynamicResource.</summary>
public static class ThemeController
{
    private const string DarkSource = "Resources/Styles.Dark.xaml";
    public static bool IsDark { get; private set; }

    public static void Apply(bool dark)
    {
        var resources = Application.Current.Resources;
        var existing = resources.MergedDictionaries.FirstOrDefault(d =>
            d.Source?.OriginalString.Contains("Styles.Dark", StringComparison.OrdinalIgnoreCase) == true);

        if (dark && existing is null)
        {
            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri(DarkSource, UriKind.Relative),
            });
        }
        else if (!dark && existing is not null)
        {
            resources.MergedDictionaries.Remove(existing);
        }

        IsDark = dark;

        // Guarantee dark buttons are not left with the light-theme white background,
        // especially on non-glass macOS versions (macOS 15 and below).
        var appResources = Application.Current.Resources;
        appResources.Remove("ButtonBackground");
        appResources["ButtonBackground"] = new System.Windows.Media.SolidColorBrush(
            dark ? System.Windows.Media.Color.FromRgb(58, 58, 63) : System.Windows.Media.Colors.White);
        appResources.Remove("ButtonBorderBrush");
        appResources["ButtonBorderBrush"] = new System.Windows.Media.SolidColorBrush(
            dark ? System.Windows.Media.Color.FromRgb(84, 84, 88) : System.Windows.Media.Color.FromRgb(200, 200, 205));

        GlassController.Update();
    }

    public static void Toggle()
    {
        Apply(!IsDark);
        Prefs.Set("darkTheme", IsDark);
    }
}
