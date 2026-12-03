using System.Windows;

namespace AboutThisHack.Windows;

/// <summary>Applies Liquid Glass styling for macOS 26 Tahoe / macOS 27 Golden Gate.</summary>
public static class GlassController
{
    public static void Update()
    {
        var resources = Application.Current.Resources;
        var existing = resources.MergedDictionaries.FirstOrDefault(d =>
            d.Source?.OriginalString.Contains("Styles.Glass", StringComparison.OrdinalIgnoreCase) == true);

        if (existing is not null)
            resources.MergedDictionaries.Remove(existing);

        if (!MacOSIdentity.IsGlass)
            return;

        var source = ThemeController.IsDark
            ? "Resources/Styles.Glass.Dark.xaml"
            : "Resources/Styles.Glass.xaml";

        resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri(source, UriKind.Relative),
        });
    }
}
