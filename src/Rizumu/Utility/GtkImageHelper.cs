namespace Rizumu.Utility;

public static class GtkImageHelper
{
    public static void DisplayImageFromBytes(Gtk.Image gtkImage, byte[] imageBytes)
    {
        if (imageBytes == null || imageBytes.Length == 0)
            return;

        var gBytes = GLib.Bytes.New(imageBytes);
        var texture = Gdk.Texture.NewFromBytes(gBytes);

        gtkImage.SetFromPaintable(texture);
    }

    public static void DisplayPictureFromBytes(Gtk.Picture gtkImage, byte[] imageBytes)
    {
        if (imageBytes == null || imageBytes.Length == 0)
            return;

        var gBytes = GLib.Bytes.New(imageBytes);
        var texture = Gdk.Texture.NewFromBytes(gBytes);

        gtkImage.SetPaintable(texture);
    }
}
