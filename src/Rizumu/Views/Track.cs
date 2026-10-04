using Gtk;
using Rizumu.Models;
using Rizumu.Utility;

namespace Rizumu.Views;

class TrackRowRenderer
{
    private readonly Box _rootBox;
    private readonly Label _titleLabel;
    private readonly Label _durationLabel;

    public Widget Root => _rootBox;

    public TrackRowRenderer()
    {
        _rootBox = Box.New(Orientation.Horizontal, 12);
        _rootBox.SetMarginStart(12);
        _rootBox.SetMarginEnd(12);
        _rootBox.SetMarginTop(6);
        _rootBox.SetMarginBottom(6);

        _rootBox.SetValign(Align.Center);

        _titleLabel = Label.New(String.Empty);
        _titleLabel.SetValign(Align.Center);
        _titleLabel.SetHalign(Align.Start);

        // _artistLabel = Label.New(string.Empty);
        // _artistLabel.AddCssClass("dim-label");

        _durationLabel = Label.New(TimeSpan.Zero.ToString());
        _durationLabel.SetValign(Align.Center);
        _durationLabel.SetHalign(Align.End);
        _durationLabel.SetHexpand(true);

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

        _titleLabel.Ellipsize = Pango.EllipsizeMode.End;
        _durationLabel.Ellipsize = Pango.EllipsizeMode.End;

        _rootBox.Append(coverImage);
        _rootBox.Append(_titleLabel);
        _rootBox.Append(_durationLabel);
    }

    public void Bind(Track track)
    {
        ArgumentNullException.ThrowIfNull(track);

        _titleLabel.SetText(track.Title);
        _durationLabel.SetText($"{track.Duration:mm\\:ss}");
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
