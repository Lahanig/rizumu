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
        public static void Run(string[] args)
        {
            Console.WriteLine("[App] Starting...");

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

                .background {
                    background-color: @window_bg_color;
                }

                .sidebar {
                   background-color: @widow_bg_color; 
                }

                .track-cover {
                    border-radius: 8px;
                    padding: 0;
                }

                .track-list-wrapper {
                    border-radius: 16px;
        
                    /* background-color: #1e1e1e; */
        
                    border: 1px solid rgba(255, 255, 255, 0.08); 
                }
                
                .sidebar row { 
                    padding: 8px 6px; 
    
                    border-radius: 6px; 
    
                    margin-top: 2px;
                    margin-bottom: 2px;
                }

                .sidebar row label {
                    margin-left: 8px;
                }

                .player-panel {
                    border-top: 0px solid @borders;

                    padding-top: 20px; 
                }
    
                scale slider {
                    opacity: 1;

                    min-width: 10px;
                    min-height: 10px;
                }
                
                scale trough { 
                    border-radius: 4px;
                    min-height: 4px;
                    transition: min-height 0.15s ease; 
                }

                scale:hover trough {
                    min-height: 4px; 
                }

                .time-label {
                    font-size: 11px;
                    color: rgba(255, 255, 255, 0.5); 
                    font-family: monospace;
                }

                .volume-image-wrapper {
                    background-color: @window_bg_color;

                    border-radius: 50%;

                    border: 1px solid @borders;
                }

                .cl-background {
                    background-color: @window_bg_color;
                    opacity: 0;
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

            app.Run(args);
        }
    }
}
