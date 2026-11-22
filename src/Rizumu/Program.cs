using System.Reflection;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;
using Rizumu.Views;

internal class Program
{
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

            var viewModel = new MainViewModel();

            if (
                !viewModel.SettingsViewModel.CheckPathIsValid(
                    viewModel.SettingsViewModel.GetSettingsPropertyByName<string>("MusicPath")
                        ?? "Music"
                )
            )
            {
                Directory.CreateDirectory(
                    viewModel.SettingsViewModel.GetSettingsPropertyByName<string>("MusicPath")
                        ?? "Music"
                );
            }

            var app = Application.New("org.lahanig.rizumu", Gio.ApplicationFlags.FlagsNone);

            app.OnActivate += (sender, e) =>
            {
                var mainWindow = new MainWindow(app, viewModel);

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

                    cssProvider.LoadFromData(cssContent, cssContent.Length);

                    Gtk.StyleContext.AddProviderForDisplay(
                        Gdk.Display.GetDefault()!,
                        cssProvider,
                        Gtk.Constants.STYLE_PROVIDER_PRIORITY_APPLICATION
                    );
                }

                mainWindow.Present();
            };

            app.Run(args);
        }
    }
}
