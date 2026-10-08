using Gtk;
using Rizumu.Models;
using Rizumu.Utility;

namespace Rizumu.Views;

class SelectedTrackWidget
{
    private readonly Track _currentTrack;
    private readonly Label _trackTitle;
    private readonly Label _artistTitle;

    public Box Widget { get; }

    public SelectedTrackWidget(Track track)
    {
        _currentTrack = track;

        Widget = Box.New(Orientation.Horizontal, 0);
        Widget.Halign = Align.Start;
        // Widget.Valign = Align.Center;
        Widget.Hexpand = false;
        Widget.WidthRequest = 100;

        Widget.Visible = true;

        var coverImage = Gtk.Picture.New();

        coverImage.GetStyleContext().AddClass("track-cover");

        coverImage.SetSizeRequest(50, 50);
        coverImage.SetHexpand(false);
        coverImage.SetVexpand(false);
        coverImage.SetHalign(Align.End);
        coverImage.SetValign(Align.Center);
        coverImage.MarginEnd = 10;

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

        vertBox.SetSizeRequest(100, -1);
        vertBox.Hexpand = true;
        vertBox.Halign = Align.Start;

        _trackTitle = Label.New(_currentTrack.Title);
        _trackTitle.MaxWidthChars = 46;
        _trackTitle.Xalign = 0.0f;
        // _trackTitle.MarginStart = 2;

        _artistTitle = Label.New("Unknown");
        _artistTitle.Halign = Align.Start;
        _artistTitle.Xalign = 0.0f;
        _artistTitle.MarginTop = 2;
        _artistTitle.Valign = Align.End;
        // _artistTitle.MarginStart = 2;

        _trackTitle.Ellipsize = Pango.EllipsizeMode.End;
        _artistTitle.Ellipsize = Pango.EllipsizeMode.End;

        vertBox.Append(_trackTitle);
        vertBox.Append(_artistTitle);

        Widget.Append(vertBox);
    }

    public void UpdateSelectedTrack(Track track)
    {
        _trackTitle.SetText(track.Title);
    }
}
