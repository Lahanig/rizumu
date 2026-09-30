using Gtk;
using Rizumu.Models;

namespace Rizumu.Views;

class TrackRowRenderer
{
    private readonly Box _rootBox;
    private readonly Label _titleLabel;

    public Widget Root => _rootBox;

    public TrackRowRenderer()
    {
        _rootBox = Box.New(Orientation.Horizontal, 12);
        _rootBox.SetMarginStart(12);
        _rootBox.SetMarginEnd(12);
        _rootBox.SetMarginTop(6);
        _rootBox.SetMarginBottom(6);

        _titleLabel = Label.New(String.Empty);
        // _artistLabel = Label.New(string.Empty);
        // _durationLabel = Label.New(String.Empty);
        //
        // _artistLabel.AddCssClass("dim-label");
        // _durationLabel.SetHalign(Align.End);
        // _durationLabel.SetHexpand(true);

        _rootBox.Append(_titleLabel);
    }

    public void Bind(Track track)
    {
        ArgumentNullException.ThrowIfNull(track);

        _titleLabel.SetText(track.Title);
    }
}
