using Gtk;
using Rizumu.Models;
using Rizumu.Utility;

namespace Rizumu.Views;

class TrackRowRenderer
{
    private readonly Box _rootBox;
    private readonly Label _titleLabel;
    private readonly Label _artistLabel;
    private readonly Label _durationLabel;
    private readonly Picture _coverImage;

    public Widget Root => _rootBox;

    public TrackRowRenderer()
    {
        _rootBox = Box.New(Orientation.Horizontal, 12);
        _rootBox.SetMarginStart(12);
        _rootBox.SetMarginEnd(12);
        _rootBox.SetMarginTop(6);
        _rootBox.SetMarginBottom(6);

        _rootBox.SetValign(Align.Center);

        var vBox = Box.New(Orientation.Vertical, 2);
        vBox.Valign = Align.Center;
        vBox.Halign = Align.Start;

        _titleLabel = Label.New(String.Empty);
        _titleLabel.SetValign(Align.Center);
        _titleLabel.SetHalign(Align.Start);

        _artistLabel = Label.New(string.Empty);
        _artistLabel.Halign = Align.Start;
        _artistLabel.AddCssClass("dim-label");

        _durationLabel = Label.New(TimeSpan.Zero.ToString());
        _durationLabel.SetValign(Align.Center);
        _durationLabel.SetHalign(Align.End);
        _durationLabel.SetHexpand(true);

        _coverImage = Gtk.Picture.New();

        _coverImage.GetStyleContext().AddClass("track-cover");

        _coverImage.SetSizeRequest(50, 50);
        _coverImage.SetHexpand(false);
        _coverImage.SetVexpand(false);
        _coverImage.SetHalign(Align.Center);
        _coverImage.SetValign(Align.Center);

        _coverImage.SetContentFit(ContentFit.Cover);

        _coverImage.SetKeepAspectRatio(true);
        _coverImage.SetOverflow(Gtk.Overflow.Hidden);

        _titleLabel.Ellipsize = Pango.EllipsizeMode.End;
        _durationLabel.Ellipsize = Pango.EllipsizeMode.End;

        _rootBox.Append(_coverImage);
        vBox.Append(_titleLabel);
        vBox.Append(_artistLabel);
        _rootBox.Append(vBox);
        _rootBox.Append(_durationLabel);
    }

    public void Bind(Track track)
    {
        ArgumentNullException.ThrowIfNull(track);

        _titleLabel.SetText(track.Title);
        _artistLabel.SetText(track.Artist);
        _durationLabel.SetText($"{track.Duration:mm\\:ss}");

        byte[] coverBytes = AssetLoader.GetTrackCoverBytes(track.FilePath, 60, 60);
        if (coverBytes != null && coverBytes.Length > 0)
        {
            var gBytes = GLib.Bytes.New(coverBytes);
            var texture = Gdk.Texture.NewFromBytes(gBytes);

            _coverImage.SetPaintable(texture);
        }
    }

    // private static byte[]? GetEmbeddedProductResource(string resourceName)
    // {
    //     var assembly = System.Reflection.Assembly.GetExecutingAssembly();
    //     string fullResourceName = $"{assembly.GetName().Name}.{resourceName}";
    //     using var stream = assembly.GetManifestResourceStream(fullResourceName);
    //     if (stream == null)
    //         return null;
    //     using var ms = new System.IO.MemoryStream();
    //     stream.CopyTo(ms);
    //     return ms.ToArray();
    // }
}
