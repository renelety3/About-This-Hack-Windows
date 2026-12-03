using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace AboutThisHack.Windows;

public sealed class TabVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var selected = value is int i ? i : -1;
        var expected = int.TryParse(parameter?.ToString(), out var n) ? n : -2;
        return selected == expected ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

public sealed class ArtworkConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var name = value?.ToString() ?? "";
        var image = MainViewModel.ImageAsset(name);

        // Storage art exists only for Golden Gate in the original asset set. For other
        // emulated releases, fall back to the Golden Gate artwork, then to plain medium art.
        if (image is null)
        {
            var cut = name.IndexOf(" Internal", StringComparison.Ordinal);
            if (cut < 0) cut = name.IndexOf(" External", StringComparison.Ordinal);
            if (cut > 0) image = MainViewModel.ImageAsset("Golden Gate" + name[cut..]);
        }
        if (image is null && name.EndsWith("SSD", StringComparison.Ordinal)) image = MainViewModel.ImageAsset("SSD");
        if (image is null && name.EndsWith("HDD", StringComparison.Ordinal)) image = MainViewModel.ImageAsset("HDD");
        return image ?? MainViewModel.ImageAsset("Unknown")!;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>Turns a 0..1 usage fraction into a two-column Grid length.</summary>
public sealed class CapacityColumnConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var percent = value is double d ? d : 0;
        var isUsed = parameter?.ToString() == "used";
        var share = isUsed ? Math.Max(percent, percent > 0 ? 0.005 : 0) : Math.Max(0, 1 - percent);
        return new GridLength(share, GridUnitType.Star);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

public sealed class PercentTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        $"{Math.Round((value is double d ? d : 0) * 100)}%";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var flag = value is bool b && b;
        if (parameter?.ToString() == "invert") flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
