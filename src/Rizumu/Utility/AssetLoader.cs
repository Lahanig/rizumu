using System.Reflection;
using SkiaSharp;

namespace Rizumu.Utility;

public static class AssetLoader
{
    private static readonly Assembly MainAssembly =
        Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

    private static readonly string RootNamespace = MainAssembly.GetName().Name ?? string.Empty;

    private static string? _lastMprisCoverPath;

    public static byte[] GetResizedBytes(string relativePath, int width, int height)
    {
        string fullResourceName = $"{RootNamespace}.{relativePath}";

        using Stream? stream = MainAssembly.GetManifestResourceStream(fullResourceName);
        if (stream == null)
        {
            Console.WriteLine($"[AssetLoader] Error: Resource '{fullResourceName}' not found!");
            return Array.Empty<byte>();
        }

        try
        {
            using var originalBitmap = SKBitmap.Decode(stream);
            if (originalBitmap == null)
                return Array.Empty<byte>();

            var imageInfo = new SKImageInfo(
                width,
                height,
                SKColorType.Rgba8888,
                SKAlphaType.Premul
            );
            using var resizedBitmap = new SKBitmap(imageInfo);

            originalBitmap.ScalePixels(
                resizedBitmap,
                new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)
            );

            using var image = SKImage.FromBitmap(resizedBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            return data.ToArray();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AssetLoader] Error processing SkiaSharp: {ex.Message}");
            return Array.Empty<byte>();
        }
    }

    /// <summary>
    /// Raw bytes of an embedded asset, untouched. Use this instead of a file path
    /// when the picture has to exist on every platform - the icon used to be read
    /// from /usr/share/icons, which simply does not exist on Windows.
    /// </summary>
    public static byte[] GetBytes(string relativePath)
    {
        string fullResourceName = $"{RootNamespace}.{relativePath}";

        using Stream? stream = MainAssembly.GetManifestResourceStream(fullResourceName);
        if (stream == null)
        {
            Console.WriteLine($"[AssetLoader] Error: Resource '{fullResourceName}' not found!");
            return Array.Empty<byte>();
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);

        return memory.ToArray();
    }

    public static string GetText(string relativePath)
    {
        byte[] bytes = GetBytes(relativePath);

        return bytes.Length == 0 ? string.Empty : System.Text.Encoding.UTF8.GetString(bytes);
    }

    public static byte[] GetTrackCoverBytes(string audioFilePath, int width, int height)
    {
        if (File.Exists(audioFilePath))
        {
            try
            {
                using var tfile = TagLib.File.Create(audioFilePath);

                if (tfile.Tag.Pictures != null && tfile.Tag.Pictures.Length > 0)
                {
                    TagLib.IPicture pic = tfile.Tag.Pictures[0];
                    byte[] rawImageBytes = pic.Data.Data;

                    using var originalBitmap = SKBitmap.Decode(rawImageBytes);
                    if (originalBitmap != null)
                    {
                        var imageInfo = new SKImageInfo(
                            width,
                            height,
                            SKColorType.Rgba8888,
                            SKAlphaType.Premul
                        );
                        using var resizedBitmap = new SKBitmap(imageInfo);

                        originalBitmap.ScalePixels(
                            resizedBitmap,
                            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)
                        );

                        using var image = SKImage.FromBitmap(resizedBitmap);
                        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

                        return data.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AssetLoader] Error with reading tags TagLib#: {ex.Message}");
            }
        }

        return GetResizedBytes("Assets.track-icon-2.png", width, height);
    }

    public static string SaveMprisCover(string audioFilePath)
    {
        // MPRIS reads this as a file:// URI; SMTC opens the same file as a stream for
        // the flyout thumbnail. Both need the PNG on disk, so both platforms get it.
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsWindows())
            return string.Empty;

        if (_lastMprisCoverPath is not null && File.Exists(_lastMprisCoverPath))
        {
            try
            {
                File.Delete(_lastMprisCoverPath);
            }
            catch { }
            _lastMprisCoverPath = null;
        }

        byte[]? pngBytes = GetTrackCoverBytes(audioFilePath, 300, 300);
        if (pngBytes is null || pngBytes.Length == 0)
            return string.Empty;

        string tempPath = Path.Combine(Path.GetTempPath(), $"rizumu_cover_{Guid.NewGuid():N}.png");
        File.WriteAllBytes(tempPath, pngBytes);
        _lastMprisCoverPath = tempPath;

        return new Uri(tempPath).AbsoluteUri;
    }

    public static void CleanupMprisCover()
    {
        if (_lastMprisCoverPath is not null && File.Exists(_lastMprisCoverPath))
        {
            try
            {
                File.Delete(_lastMprisCoverPath);
            }
            catch { }
            finally
            {
                _lastMprisCoverPath = null;
            }
        }
    }
}
