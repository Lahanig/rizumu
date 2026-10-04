using Rizumu.Models;

namespace Rizumu.Views;

[GObject.Subclass<GObject.Object>]
public partial class TrackGObject
{
    public Track Model { get; set; } = null!;

    // protected TrackGObject() { }

    partial void Initialize()
    {
        // throw new NotImplementedException();
    }

    public static TrackGObject Create(Track model)
    {
        var obj = NewWithProperties([]);
        obj.Model = model;
        return obj;
    }
}
