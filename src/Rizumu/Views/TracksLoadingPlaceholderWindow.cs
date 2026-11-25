using Gtk;

namespace Rizumu.Views;

public class TracksLoadingPlaceholderWindow
{
    private readonly Box _backdrop;

    public TracksLoadingPlaceholderWindow(Overlay rootOverlay)
    {
        _backdrop = Box.New(Orientation.Vertical, 0);
        _backdrop.AddCssClass("modal-backdrop");
        _backdrop.Visible = false;

        var card = Box.New(Orientation.Vertical, 12);
        card.AddCssClass("modal-card");

        card.Halign = Align.Center;
        card.Valign = Align.Center;
        card.Vexpand = true;
        card.Hexpand = true;

        var spinner = Spinner.New();
        spinner.Start();

        var lbl = Label.New("Loading tracks...");

        card.Append(spinner);
        card.Append(lbl);
        _backdrop.Append(card);

        rootOverlay.AddOverlay(_backdrop);
    }

    public void Popup()
    {
        _backdrop.Visible = true;
    }

    public void Close()
    {
        _backdrop.Visible = false;
    }
}
