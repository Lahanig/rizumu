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

            // 2. Настраиваем параметры нового квадратного размера
            var imageInfo = new SKImageInfo(
                width,
                height,
                SKColorType.Rgba8888,
                SKAlphaType.Premul
            );
            using var resizedBitmap = new SKBitmap(imageInfo);

            // 3. Выполняем высококачественное масштабирование (Bicubic фильтрация)
            // Картинка пропорционально ужмется прямо в пиксельный буфер

            // High соответствует кубической фильтрации (Bicubic)
            originalBitmap.ScalePixels(
                resizedBitmap,
                new SKSamplingOptions(SKCubicResampler.CatmullRom)
            );

            // 4. Кодируем полученный квадрат обратно в массив байт PNG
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
}
