using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Rizumu.Utility;

/// <summary>
/// Reads the file paths out of the payload a <see cref="Gtk.DropTarget"/> receives
/// when files are dragged onto the window.
/// </summary>
/// <remarks>
/// GTK hands the drop over as a GValue holding a GdkFileList. GirCore 0.8 wraps
/// that boxed type but does not expose gdk_file_list_get_files(), so the three
/// calls it takes to walk the list are declared here. DllImport needs a constant
/// library name and the names differ per platform, hence the compile time switch
/// - the same one the Windows media service uses.
///
/// Explorer and every GTK file manager put files on the clipboard as CF_HDROP /
/// text/uri-list, which the GDK backends convert into a GdkFileList, so this is
/// the type to ask a drop target for on both platforms.
/// </remarks>
internal static class GdkFileDrop
{
#if RIZUMU_WINDOWS_SMTC
    private const string GtkLibrary = "libgtk-4-1.dll";
    private const string GioLibrary = "libgio-2.0-0.dll";
    private const string GlibLibrary = "libglib-2.0-0.dll";
#else
    private const string GtkLibrary = "libgtk-4.so.1";
    private const string GioLibrary = "libgio-2.0.so.0";
    private const string GlibLibrary = "libglib-2.0.so.0";
#endif

    [DllImport(GtkLibrary, EntryPoint = "gdk_file_list_get_files")]
    private static extern IntPtr GdkFileListGetFiles(IntPtr fileList);

    [DllImport(GioLibrary, EntryPoint = "g_file_get_path")]
    private static extern IntPtr GFileGetPath(IntPtr file);

    [DllImport(GlibLibrary, EntryPoint = "g_free")]
    private static extern void GFree(IntPtr memory);

    [StructLayout(LayoutKind.Sequential)]
    private struct GSList
    {
        public IntPtr Data;
        public IntPtr Next;
    }

    /// <summary>
    /// Walks a boxed GdkFileList and returns the local paths it holds. Files
    /// without a local path (anything not on a mounted drive) are skipped.
    /// </summary>
    public static List<string> ReadPaths(IntPtr boxedFileList)
    {
        var paths = new List<string>();

        if (boxedFileList == IntPtr.Zero)
            return paths;

        // transfer none: the list belongs to the file list, only the strings we
        // ask for have to be released.
        IntPtr node = GdkFileListGetFiles(boxedFileList);

        while (node != IntPtr.Zero)
        {
            var item = Marshal.PtrToStructure<GSList>(node);

            if (item.Data != IntPtr.Zero)
            {
                IntPtr rawPath = GFileGetPath(item.Data);

                if (rawPath != IntPtr.Zero)
                {
                    string? path = Marshal.PtrToStringUTF8(rawPath);
                    GFree(rawPath);

                    if (!string.IsNullOrEmpty(path))
                        paths.Add(path!);
                }
            }

            node = item.Next;
        }

        return paths;
    }
}
