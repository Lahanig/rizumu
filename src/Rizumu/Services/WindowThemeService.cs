using System.Reflection;
using Gtk;

namespace Rizumu.Services
{
    public static class WindowsThemeService
    {
        public static void ApplyWindowsFixes()
        {
            try
            {
                var cssProvider = CssProvider.New();
                var assembly = Assembly.GetExecutingAssembly();

                // Читаем зашитый в exe-файл CSS
                // ВНИМАНИЕ: Проверьте правильность вашего Namespace (вместо Rizumu)
                using Stream? stream = assembly.GetManifestResourceStream(
                    "Assets.gtk4.gtk-dark.css"
                );
                if (stream == null)
                {
                    Console.WriteLine(
                        "[WindowsFix] Error: resource file assets/gtk4/gtk-dark.css not found in build."
                    );
                    return;
                }

                using StreamReader reader = new StreamReader(stream);
                string cssContent = reader.ReadToEnd();

                cssProvider.LoadFromData(cssContent, cssContent.Length);

                var display = Gdk.Display.GetDefault();
                if (display != null)
                {
                    // Используем PRIORITY_APPLICATION, так как на Linux этот код гарантированно не попадет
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
