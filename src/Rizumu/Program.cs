using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Gtk;
using Rizumu.Models;
using Rizumu.Services;
using Rizumu.ViewModels;
using Rizumu.Views;
using Rizumu.Utility;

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

        // Assets/style.css begins with @import url('libadwaita.css'). The file is
        // handed to GTK as a string, not as a path, so the import has nothing to
        // resolve against and is dropped without a word. On Linux that does not
        // matter - the system Adwaita theme already carries the libadwaita palette
        // - but the theme bundled with the Windows build does not, so
        // @window_bg_color and the other names fell through to the plain GTK
        // colours: a #353535 window, a #282828 slider trough and dark slider knobs.
        // Assets/gtk/dark-palette.css restates that palette; it is applied just
        // above the GTK theme, so the application stylesheet still wins where it
        // defines something itself. Windows only: on Linux the desktop theme
        // already provides these names, and redefining them here would override
        // the user's accent colour.
        if (OperatingSystem.IsWindows())
        {
            string paletteCss = AssetLoader.GetText("Assets.gtk.dark-palette.css");

            if (!string.IsNullOrWhiteSpace(paletteCss))
            {
                var paletteProvider = CssProvider.New();
                paletteProvider.LoadFromData(paletteCss, -1);

                StyleContext.AddProviderForDisplay(
                    display!,
                    paletteProvider,
                    Gtk.Constants.STYLE_PROVIDER_PRIORITY_THEME + 1
                );
            }
        }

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
        // One shot helper used by the installer: register Rizumu as the default
        // player, then exit. Handled before GTK starts so the process stays a
        // plain console call and the installer does not have to wait for a window.
        if (args.Any(argument => string.Equals(argument, "--set-default", StringComparison.OrdinalIgnoreCase)))
        {
            return OperatingSystem.IsWindows() ? DefaultAppService.TryRequestDefaultApp() : 0;
        }

        using SingleInstance instance = SingleInstance.Acquire();

        if (!instance.IsFirstInstance)
        {
            // Somebody double clicked a file while the player was open: hand the
            // path over instead of starting a second window.
            string[] files = args.Where(IsFileArgument).ToArray();

            if (instance.Forward(files))
            {
                Console.WriteLine("[SingleInstance] Handed the file to the running player.");
                return 0;
            }

            Console.WriteLine("[SingleInstance] Running player unreachable, starting anyway.");
        }

        App.Run(args, instance);

        return 0;
    }

    private static bool IsFileArgument(string argument) =>
        !argument.StartsWith('-') && File.Exists(argument);

    public static class App
    {
        private static readonly Assembly MainAssembly =
            Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

        private static readonly string RootNamespace = MainAssembly.GetName().Name ?? string.Empty;

        public static void Run(string[] args, SingleInstance instance)
        {
            Console.WriteLine("[App] Starting...");

            // The pipe server has to be up before the window is, otherwise a second
            // launch during startup gives up and starts its own player.
            instance.StartListening();

            // HandlesOpen makes GIO accept file arguments: instead of refusing them
            // with "this application can not open files" it reports them through the
            // open signal, and a second launch forwards its file to the instance
            // that is already running. That is what a .mp3 double click in Explorer
            // needs once Rizumu is the handler for the type.
            var app = Application.New("org.lahanig.rizumu", Gio.ApplicationFlags.HandlesOpen);

            var viewModel = new MainViewModel(app);

            MainWindow? mainWindow = null;

            void ShowMainWindow()
            {
                // Already built: a second launch only has to bring it back.
                if (mainWindow is not null)
                {
                    mainWindow.Present();
                    return;
                }

                GLib.Functions.SetPrgname("rizumu");
                GLib.Functions.SetApplicationName("Rizumu");

                var settings = Settings.GetDefault();

                if (settings is not null)
                {
                    settings.GtkIconThemeName = "Adwaita";

                    // The app is designed dark: its stylesheet starts from the dark
                    // Adwaita palette (Assets/gtk/libadwaita.css declares it under
                    // @media (prefers-color-scheme: dark)). On Linux the desktop already
                    // reports the scheme, on Windows nobody does, so the theme falls back
                    // to light and the window frame, titlebar and empty areas turn white.
                    // GTK maps this setting onto prefers-color-scheme, which is exactly
                    // the switch that palette is waiting for.
                    if (OperatingSystem.IsWindows())
                    {
                        settings.GtkThemeName = "Adwaita";
                        settings.GtkApplicationPreferDarkTheme = true;

                        // GTK 4.20 replaced that property with an explicit colour
                        // scheme, and the old one only switches the GTK theme now:
                        // prefers-color-scheme stayed light, so every libadwaita
                        // colour in Assets/style.css kept its light value and the
                        // window came out #353535 instead of the #222226 the Linux
                        // build shows. The new property drives the media query, and
                        // with it the whole dark palette.
                        try
                        {
                            settings.GtkInterfaceColorScheme = Gtk.InterfaceColorScheme.Dark;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[Styles] Could not force dark scheme: {ex.Message}");
                        }
                    }
                }

                var display = Gdk.Display.GetDefault();

                if (display is not null)
                {
                    var iconTheme = IconTheme.GetForDisplay(display);
                    iconTheme.ThemeName = "Adwaita";
                }

                var window = new MainWindow(app, viewModel);

                mainWindow = window;

                try
                {
                    viewModel._mediaService.SetWindow(window.GetWindow());

                    viewModel._mediaService.Register();

                    Console.WriteLine("[MPRIS] Registered successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MPRIS] Error: {ex}");
                }

                // The application stylesheet is the same on every platform, which is
                // the point: the design in Assets/style.css is the Linux design, and
                // the window, the cards, the popovers and the sliders all come from
                // it. Nothing platform specific is layered on top any more.
                {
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
                }

                window.Present();

                // Paths from later launches arrive on the pipe thread; the timer
                // picks them up on the UI thread, which is where playing has to
                // happen. It runs for the lifetime of the window.
                GLib.Functions.TimeoutAdd(
                    0,
                    200,
                    () =>
                    {
                        while (instance.Incoming.TryDequeue(out string? path))
                            viewModel.PlayExternalFile(path);

                        return true;
                    }
                );
            }

            // A double click on an .mp3 arrives here - either on the first launch or
            // forwarded from a second process into the one already running.
            void OpenFiles(Gio.File[]? files)
            {
                Console.WriteLine($"[Open] {files?.Length ?? -1} file(s) on the command line");

                ShowMainWindow();

                if (files is null)
                    return;

                foreach (Gio.File file in files)
                {
                    string? path = file.GetPath();

                    if (string.IsNullOrEmpty(path))
                        continue;

                    viewModel.PlayExternalFile(path);

                    // One path is what a double click produces; more would need a
                    // queue the player does not have.
                    break;
                }
            }

            app.OnActivate += (sender, e) => ShowMainWindow();

            app.OnOpen += (sender, e) => OpenFiles(e.Files);

            app.OnShutdown += (sender, e) =>
            {
                Rizumu.Utility.AssetLoader.CleanupMprisCover();
            };

            AppDomain.CurrentDomain.ProcessExit += (_, _) =>
                Rizumu.Utility.AssetLoader.CleanupMprisCover();

            // The managed argument array is handed to g_application_run as is, and
            // GIO reads its first element as the program name. Without this the
            // first real argument - the file Explorer passes when Rizumu is the
            // handler for .mp3 - would be swallowed as argv[0] and the application
            // would just open an empty window.
            string[] applicationArgs =
                args.Length == 0 ? args : [Environment.ProcessPath ?? "rizumu", .. args];

            app.RunWithSynchronizationContext(applicationArgs);
        }

    }
}
