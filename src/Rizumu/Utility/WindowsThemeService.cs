using System.Reflection;
using System.Runtime.InteropServices;
using Gtk;

namespace Rizumu.Utility
{
    public static class WindowsThemeService
    {
        private static readonly Assembly MainAssembly =
            Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

        private static readonly string RootNamespace = MainAssembly.GetName().Name ?? string.Empty;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attr,
            ref int attrValue,
            int attrSize
        );

        // Константы из Windows SDK
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        // public static void ApplyDarkTitlebar(Gtk.Window gtkWindow)
        // {
        //     try
        //     {
        //         // 1. Получаем низкоуровневый системный дескриптор окна (HWND) в GTK4
        //         // В Gir.Core для этого используется нативный указатель поверхности
        //         IntPtr gdkSurfaceHandle = gtkWindow.GetSurface().Handle.DangerousGetHandle();
        //         IntPtr hwnd = gdk_win32_window_get_impl_hwnd(gdkSurfaceHandle);
        //
        //         // 2. Скармливаем этот указатель в функцию GDK, которая вытащит из него реальный HWND для Windows
        //         // IntPtr hwnd = gdk_win32_window_get_impl_hwnd(gdkSurfaceHandle);
        //
        //         if (hwnd != IntPtr.Zero)
        //         {
        //             int useDarkMode = 1;
        //             // Теперь дескриптор HWND настоящий, и Windows послушно перекрасит заголовок!
        //             DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
        //             Console.WriteLine("[WindowsFix] Заголовок окна успешно перекрашен в тёмный цвет.");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"[WindowsFix] Не удалось покрасить заголовок: {ex.Message}");
        //     }
        // }

        // Вспомогательный импорт из нативной библиотеки GDK для Windows, чтобы вытащить HWND
        [DllImport("libgdk-4-0.dll", EntryPoint = "gdk_win32_surface_get_impl_hwnd")]
        private static extern IntPtr gdk_win32_window_get_impl_hwnd(IntPtr surfaceHandle);

        public static void ApplyWindowsFixes()
        {
            try
            {
                var cssProvider = CssProvider.New();
                var assembly = Assembly.GetExecutingAssembly();

                var relativePath = "Assets.gtk.style.css";
                // var relativePath = "Assets.gtk.gtk-dark.css";
                string fullResourceName = $"{RootNamespace}.{relativePath}";

                Console.WriteLine(fullResourceName);

                using Stream? stream = assembly.GetManifestResourceStream(fullResourceName);
                if (stream == null)
                {
                    Console.WriteLine(
                        "[WindowsFix] Error: resource file Assets/style.css not found in build."
                    );
                    return;
                }

                using StreamReader reader = new StreamReader(stream);
                string cssContent = reader.ReadToEnd();

                // var cssProvider = Gtk.CssProvider.New();

                var cssData = cssContent;
                // var cssData = WindowsFixCssData.Value;
                cssProvider.LoadFromData(cssData, cssData.Length);

                var display = Gdk.Display.GetDefault();
                if (display != null)
                {
                    StyleContext.AddProviderForDisplay(
                        display,
                        cssProvider,
                        Gtk.Constants.STYLE_PROVIDER_PRIORITY_APPLICATION
                    );
                    Console.WriteLine(
                        "[WindowsFix] Эксклюзивные стили оформления для Windows успешно применены!"
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[WindowsFix] Критическая ошибка применения стилей: {ex.Message}"
                );
            }
        }
    }
}