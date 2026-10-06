using Gtk;
using Rizumu.Utility;

namespace Rizumu.Views;

class SelectedTrackWidget
{
    public Box Widget { get; }

    public SelectedTrackWidget()
    {
        Widget = Box.New(Orientation.Horizontal, 0);
        Widget.Halign = Align.Start;
        // Widget.Valign = Align.Center;
        Widget.Hexpand = true;

        Widget.Visible = true;

        var coverImage = Gtk.Picture.New();

        coverImage.GetStyleContext().AddClass("track-cover");

        coverImage.SetSizeRequest(50, 50);
        coverImage.SetHexpand(false);
        coverImage.SetVexpand(false);
        coverImage.SetHalign(Align.Center);
        coverImage.SetValign(Align.Center);

        coverImage.SetKeepAspectRatio(true);

        byte[] coverBytes = AssetLoader.GetResizedBytes("Assets.track-icon-2.png", 50, 50);
        if (coverBytes != null && coverBytes.Length > 0)
        {
            var gBytes = GLib.Bytes.New(coverBytes);
            var texture = Gdk.Texture.NewFromBytes(gBytes);

            coverImage.SetPaintable(texture);
        }

        Widget.Append(coverImage);

        var vertBox = Box.New(Orientation.Vertical, 0);
        vertBox.Valign = Align.Center;

        // vertBox.SetSizeRequest(100, -1);
        // vertBox.Hexpand = true;
        vertBox.Halign = Align.Start;

        var trackTitle = Label.New("Nightcore - Lalala");
        var artistTitle = Label.New("Unknown");
        artistTitle.Halign = Align.Start;

        vertBox.Append(trackTitle);
        vertBox.Append(artistTitle);

        Widget.Append(vertBox);
    }
}
