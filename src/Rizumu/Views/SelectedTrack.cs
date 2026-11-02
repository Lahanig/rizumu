using Gtk;
using Rizumu.Models;
using Rizumu.Utility;

namespace Rizumu.Views;

class SelectedTrackWidget
{
    private readonly Box _rootBox;
    private readonly Track _currentTrack;
    private readonly Label _trackTitle;
    private readonly Label _artistTitle;
    private readonly Picture _coverImage;

    public Widget Widget => _rootBox;

    public SelectedTrackWidget(Track track)
    {
        _currentTrack = track;

        _rootBox = Box.New(Orientation.Horizontal, 0);
        _rootBox.MarginStart = 8;
        _rootBox.Halign = Align.Start;
        // Widget.Valign = Align.Center;
        _rootBox.Hexpand = false;
        // Widget.WidthRequest = 150;
        _rootBox.SetSizeRequest(150, -1);

        _rootBox.Visible = true;

        _coverImage = Gtk.Picture.New();

        _coverImage.GetStyleContext().AddClass("track-cover");

        _coverImage.SetSizeRequest(60, 60);
        _coverImage.SetHexpand(false);
        _coverImage.SetVexpand(false);
        _coverImage.SetHalign(Align.Center);
        _coverImage.SetValign(Align.Center);
        _coverImage.MarginEnd = 10;

        _coverImage.SetContentFit(ContentFit.Cover);

        _coverImage.SetKeepAspectRatio(true);

        _coverImage.SetOverflow(Gtk.Overflow.Hidden);

        byte[] coverBytes = AssetLoader.GetTrackCoverBytes(track.FilePath, 60, 60);
        if (coverBytes != null && coverBytes.Length > 0)
        {
            var gBytes = GLib.Bytes.New(coverBytes);
            var texture = Gdk.Texture.NewFromBytes(gBytes);

            _coverImage.SetPaintable(texture);
        }

        _rootBox.Append(_coverImage);

        var vertBox = Box.New(Orientation.Vertical, 0);
        vertBox.Valign = Align.Center;

        vertBox.SetSizeRequest(100, -1);
        // vertBox.Hexpand = true;
        vertBox.Halign = Align.Start;

        _trackTitle = Label.New(_currentTrack.Title);
        _trackTitle.Halign = Align.Start;
        _trackTitle.MaxWidthChars = 24;
        // _trackTitle.Xalign = 0.0f;
        // _trackTitle.MarginStart = -10;
        _trackTitle.MarginEnd = 50;

        _artistTitle = Label.New(_currentTrack.Artist);
        _artistTitle.AddCssClass("dim-label");
        _artistTitle.Halign = Align.Start;
        // _artistTitle.Xalign = 0.0f;
        _artistTitle.MarginTop = 2;
        _artistTitle.Valign = Align.End;
        // _artistTitle.MarginStart = -10;
        _artistTitle.MarginEnd = 50;

        _trackTitle.Ellipsize = Pango.EllipsizeMode.End;
        _artistTitle.Ellipsize = Pango.EllipsizeMode.End;

        vertBox.Append(_trackTitle);
        vertBox.Append(_artistTitle);

        _rootBox.Append(vertBox);
    }

    public void UpdateSelectedTrack(Track track)
    {
        _trackTitle.SetText(track.Title);
        _artistTitle.SetText(track.Artist);

        byte[] coverBytes = AssetLoader.GetTrackCoverBytes(track.FilePath, 60, 60);
        if (coverBytes != null && coverBytes.Length > 0)
        {
            var gBytes = GLib.Bytes.New(coverBytes);
            var texture = Gdk.Texture.NewFromBytes(gBytes);

            _coverImage.SetPaintable(texture);
        }
    }
}
