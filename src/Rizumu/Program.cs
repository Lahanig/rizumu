using System;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;
using Rizumu.Views;

internal class Program
{
    static int Main(string[] args)
    {
        // var model = new AppModel();

        var viewModel = new MainViewModel();

        var app = Application.New("org.lahanig.rizumu", Gio.ApplicationFlags.FlagsNone);

        app.OnActivate += (sender, e) =>
        {
            var mainWindow = new MainWindow(app, viewModel);

            var cssProvider = Gtk.CssProvider.New();

            var cssData =
                @"
                .unified-sidebar-title {
                    border-right: 1px solid @borders;

                    padding: 10px 60px;
                } 
            ";

            cssProvider.LoadFromData(cssData, cssData.Length);

            Gtk.StyleContext.AddProviderForDisplay(
                Gdk.Display.GetDefault()!,
                cssProvider,
                Gtk.Constants.STYLE_PROVIDER_PRIORITY_APPLICATION
            );

            mainWindow.Present();
        };

        return app.Run(args);
    }
}
