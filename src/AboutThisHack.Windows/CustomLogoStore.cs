using System.IO;
using System.Windows.Media.Imaging;

namespace AboutThisHack.Windows;

/// <summary>Keeps a private copy of a user-selected PNG logo for the Overview tab.</summary>
public static class CustomLogoStore
{
    public const int RequiredSize = 1024; // original size recommendation; any PNG is accepted
    private const int MaxBytes = 20 * 1024 * 1024;

    public static string DirectoryPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AboutThisHack");

    public static string StoredPath => Path.Combine(DirectoryPath, "custom-logo.png");

    public static bool HasCustomLogo => File.Exists(StoredPath);

    /// <summary>Raised after a logo is saved or removed so the Overview updates immediately.</summary>
    public static event Action? Changed;

    public static BitmapImage? DisplayImage()
    {
        if (!HasCustomLogo) return null;
        try
        {
            var bytes = File.ReadAllBytes(StoredPath);
            using var stream = new MemoryStream(bytes);
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = stream;
            image.DecodePixelWidth = 320;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception ex)
        {
            ATHLog.Warning($"Custom logo could not be loaded: {ex.Message}", "UI");
            return null;
        }
    }

    public static void ValidateAndSave(string source)
    {
        if (!File.Exists(source)) throw new InvalidOperationException(Loc.LogoError);

        var bytes = File.ReadAllBytes(source);
        if (bytes.Length == 0 || bytes.Length > MaxBytes) throw new InvalidOperationException(Loc.LogoError);

        // PNG signature: 89 50 4E 47 0D 0A 1A 0A
        if (bytes.Length < 8 || bytes[0] != 0x89 || bytes[1] != 0x50 || bytes[2] != 0x4E || bytes[3] != 0x47
            || bytes[4] != 0x0D || bytes[5] != 0x0A || bytes[6] != 0x1A || bytes[7] != 0x0A)
            throw new InvalidOperationException(Loc.LogoError);

        // Confirm the file actually decodes as an image.
        using (var probe = new MemoryStream(bytes))
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = probe;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            if (image.PixelWidth <= 0 || image.PixelHeight <= 0)
                throw new InvalidOperationException(Loc.LogoError);
        }

        Directory.CreateDirectory(DirectoryPath);
        File.WriteAllBytes(StoredPath, bytes);
        Changed?.Invoke();
    }

    public static void Reset()
    {
        if (File.Exists(StoredPath)) File.Delete(StoredPath);
        Changed?.Invoke();
    }
}
