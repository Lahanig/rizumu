using System.Reflection;
using SkiaSharp;

namespace Rizumu.Utility;

public static class AssetLoader
{
    private static readonly Assembly MainAssembly =
        Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

    private static readonly string RootNamespace = MainAssembly.GetName().Name ?? string.Empty;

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
            // 1. Декодируем исходный большой прямоугольник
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

    public static byte[] GetTrackCoverBytes(string audioFilePath, int width, int height)
    {
        if (File.Exists(audioFilePath))
        {
            try
            {
                // Открываем аудиофайл через TagLib#
                using var tfile = TagLib.File.Create(audioFilePath);

                // Проверяем, вшита ли внутрь картинка
                if (tfile.Tag.Pictures != null && tfile.Tag.Pictures.Length > 0)
                {
                    // Берем самую первую обложку (обычно она фронтальная FrontCover)
                    TagLib.IPicture pic = tfile.Tag.Pictures[0];
                    byte[] rawImageBytes = pic.Data.Data;

                    // Декодируем и на лету пережимаем её с помощью SkiaSharp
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
}
