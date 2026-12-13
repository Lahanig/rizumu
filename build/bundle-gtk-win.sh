#!/bin/bash
# Copies the native GTK4 runtime (MSYS2 UCRT64 build) next to a Rizumu build so the
# player runs as a plain native Windows executable - no MSYS2 shell, no PATH juggling.
#
# Usage: ./build/bundle-gtk-win.sh <target-dir-with-rizumu.exe>
#
# GTK is looked up in ./.gtk/msys64/ucrt64 and, when this checkout is nested inside a
# bigger one, in ../.gtk/msys64/ucrt64 as well.

set -e
cd "$(dirname "$0")"/..

DEST="${1:?usage: bundle-gtk-win.sh <target-dir>}"

SRC=""
for candidate in ".gtk/msys64/ucrt64" "../.gtk/msys64/ucrt64"; do
  if [ -f "$candidate/bin/libgtk-4-1.dll" ]; then
    SRC="$candidate"
    break
  fi
done

if [ -z "$SRC" ]; then
  echo "GTK4 runtime not found in .gtk/msys64/ucrt64 - run ./build/setup-gtk-win.sh first"
  exit 1
fi

# Absolute path: the loader cache step below changes into the target directory and
# the runtime has to stay reachable from there.
SRC="$(cd "$SRC" && pwd -W 2>/dev/null || pwd)"

mkdir -p "$DEST"

echo "Copying GTK4 DLLs..."
cp -f "$SRC"/bin/*.dll "$DEST"/

echo "Copying icon themes..."
mkdir -p "$DEST/share/icons"
cp -rf "$SRC"/share/icons/Adwaita "$SRC"/share/icons/AdwaitaLegacy "$SRC"/share/icons/hicolor "$DEST/share/icons/" 2>/dev/null || true

echo "Copying GLib schemas and mime data..."
mkdir -p "$DEST/share/glib-2.0"
cp -rf "$SRC"/share/glib-2.0/schemas "$DEST/share/glib-2.0/" 2>/dev/null || true
mkdir -p "$DEST/share/mime"
cp -rf "$SRC"/share/mime/* "$DEST/share/mime/" 2>/dev/null || true

echo "Copying gdk-pixbuf loaders..."
mkdir -p "$DEST/lib"
cp -rf "$SRC"/lib/gdk-pixbuf-2.0 "$DEST/lib/" 2>/dev/null || true
# Import libraries and debug symbols are build leftovers, not runtime files.
find "$DEST/lib" -name "*.dll.a" -delete 2>/dev/null || true

# gdk-pixbuf refuses to load a module it has no cache entry for, and the package
# does not ship one: without this file every SVG icon silently disappears, because
# only the SVG loader is a module while the raster ones are built into the library.
#
# Two details matter and both are easy to get wrong:
#   - the cache lives next to the loaders directory, not inside it
#     (lib/gdk-pixbuf-2.0/2.10.0/loaders.cache);
#   - the entries have to stay relative to the installation prefix, because the
#     query tool writes absolute paths of whatever machine generated it. gdk-pixbuf
#     resolves the relative ones against the prefix it derives from its own DLL,
#     so the result survives being installed to a different folder.
echo "Generating gdk-pixbuf loaders cache..."
LOADERS_DIR="lib/gdk-pixbuf-2.0/2.10.0"
QUERY_LOADERS="$SRC/bin/gdk-pixbuf-query-loaders.exe"

if [ -d "$DEST/$LOADERS_DIR/loaders" ] && [ -x "$QUERY_LOADERS" ]; then
  (
    cd "$DEST/$LOADERS_DIR/loaders"
    PATH="$SRC/bin:$PATH" "$QUERY_LOADERS" *.dll > ../loaders.cache
  )

  # Absolute -> prefix relative ("D:/.../Rizumu/lib/gdk-pixbuf-2.0/..." -> "lib/...").
  sed -i -e 's|\\\\|/|g' -e 's|^"[^"]*/lib/gdk-pixbuf-2.0/|"lib/gdk-pixbuf-2.0/|' \
    "$DEST/$LOADERS_DIR/loaders.cache"

  if grep -q '^"[A-Za-z]:' "$DEST/$LOADERS_DIR/loaders.cache"; then
    echo "  warning: absolute paths survived, icons may break after installation"
  fi

  echo "  $(grep -c '^"' "$DEST/$LOADERS_DIR/loaders.cache") entries, relative to the app folder"
else
  echo "  skipped: no loader directory or no gdk-pixbuf-query-loaders.exe"
fi

echo "Done: $DEST"
