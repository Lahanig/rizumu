using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;
using Rizumu.Views;

internal class Program
{
    static void InitSkiaSharpResolver(string pkgName)
    {
        Assembly skiaAssembly = typeof(SkiaSharp.SKImageInfo).Assembly;

        NativeLibrary.SetDllImportResolver(
            skiaAssembly,
            (libraryName, assembly, searchPath) =>
            {
                if (libraryName.Contains("SkiaSharp", StringComparison.OrdinalIgnoreCase))
                {
                    string customPath = Path.Combine(
                        AppContext.BaseDirectory,
                        "lib",
                        pkgName,
                        "libSkiaSharp.so"
                    );

                    if (
                        File.Exists(customPath)
                        && NativeLibrary.TryLoad(customPath, out IntPtr handle)
                    )
                    {
                        return handle;
                    }
                }

                return IntPtr.Zero;
            }
        );
    }

    public static void LoadAppStyles(string mainAppCss)
    {
        var display = Gdk.Display.GetDefault();

        var fallbackProvider = CssProvider.New();
        fallbackProvider.LoadFromData(
            @"
        @define-color window_bg_color @theme_bg_color;
        @define-color window_fg_color @theme_fg_color;
        @define-color view_bg_color @theme_base_color;
        @define-color view_fg_color @theme_text_color;

        @define-color card_bg_color @theme_base_color;
        @define-color card_fg_color @theme_text_color;
        @define-color popover_bg_color @theme_base_color;
        @define-color popover_fg_color @theme_text_color;

        @define-color headerbar_bg_color @theme_bg_color;
        @define-color headerbar_fg_color @theme_fg_color;
        @define-color sidebar_bg_color @theme_bg_color;
        @define-color sidebar_fg_color @theme_fg_color;

        @define-color accent_bg_color @theme_selected_bg_color;
        @define-color accent_fg_color @theme_selected_fg_color;
        @define-color accent_color @theme_selected_bg_color;

        @define-color success_color @success_color;
        @define-color warning_color @warning_color;
        @define-color error_color @error_color;
    ",
            -1
        );

        StyleContext.AddProviderForDisplay(
            display!,
            fallbackProvider,
            Gtk.Constants.STYLE_PROVIDER_PRIORITY_FALLBACK
        );

        var appProvider = CssProvider.New();
        appProvider.LoadFromData(mainAppCss, -1);

        StyleContext.AddProviderForDisplay(
            display!,
            appProvider,
            Gtk.Constants.STYLE_PROVIDER_PRIORITY_USER + 2
        // Gtk.Constants.STYLE_PROVIDER_PRIORITY_APPLICATION
        );
    }

    static int Main(string[] args)
    {
        App.Run(args);

        return 0;
    }

    public static class App
    {
        private static readonly Assembly MainAssembly =
            Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

        private static readonly string RootNamespace = MainAssembly.GetName().Name ?? string.Empty;

        public static void Run(string[] args)
        {
            Console.WriteLine("[App] Starting...");

            var app = Application.New("org.lahanig.rizumu", Gio.ApplicationFlags.FlagsNone);

            var viewModel = new MainViewModel(app);

            app.OnActivate += (sender, e) =>
            {
                GLib.Functions.SetPrgname("rizumu");
                GLib.Functions.SetApplicationName("Rizumu");

                var settings = Settings.GetDefault();

                if (settings is not null)
                {
                    settings.GtkIconThemeName = "Adwaita";
                }

                var display = Gdk.Display.GetDefault();

                if (display is not null)
                {
                    var iconTheme = IconTheme.GetForDisplay(display);
                    iconTheme.ThemeName = "Adwaita";
                }

                var mainWindow = new MainWindow(app, viewModel);

                try
                {
                    viewModel._mprisService.SetWindow(mainWindow.GetWindow());

                    viewModel._mprisService.Register();

                    Console.WriteLine("[MPRIS] Registered successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MPRIS] Error: {ex}");
                }

                if (OperatingSystem.IsWindows() == false)
                {
                    var cssProvider = CssProvider.New();
                    var assembly = Assembly.GetExecutingAssembly();

                    var relativePath = "Assets.style.css";
                    // var relativePath = "Assets.gtk-4.gtk-dark.css";
                    string fullResourceName = $"{RootNamespace}.{relativePath}";

                    using Stream? stream = assembly.GetManifestResourceStream(fullResourceName);
                    if (stream == null)
                    {
                        Console.WriteLine(
                            "[Styles] Error: resource file Assets/style.css not found in build."
                        );
                        return;
                    }

                    using StreamReader reader = new StreamReader(stream);
                    string cssContent = reader.ReadToEnd();

                    LoadAppStyles(cssContent);

                    cssProvider.LoadFromData(cssContent, -1);
                }

                mainWindow.Present();
            };

            app.OnShutdown += (sender, e) =>
            {
                Rizumu.Utility.AssetLoader.CleanupMprisCover();
            };

            AppDomain.CurrentDomain.ProcessExit += (_, _) =>
                Rizumu.Utility.AssetLoader.CleanupMprisCover();

            app.RunWithSynchronizationContext(args);
        }
    }
}
