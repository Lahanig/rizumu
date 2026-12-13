#!/bin/bash
set -e

PKGNAME="rizumu"
PKGVER="0.1.3"
PKGREL="1"
ARCH="amd64"

cd "$(dirname "$0")/.."

./build/build-linux-native.sh

WORK_DIR="artifacts/deb-pkg"
rm -rf "$WORK_DIR"
mkdir -p "$WORK_DIR/DEBIAN"
mkdir -p "packages"

install -Dm755 "artifacts/linux-x64/native/publish/rizumu/release_linux-x64/rizumu" "$WORK_DIR/usr/lib/$PKGNAME/$PKGNAME"
install -Dm644 "artifacts/linux-x64/native/publish/rizumu/release_linux-x64/libSkiaSharp.so" "$WORK_DIR/usr/lib/$PKGNAME/libSkiaSharp.so"
install -Dm644 "artifacts/linux-x64/native/publish/rizumu/release_linux-x64/libraylib.so" "$WORK_DIR/usr/lib/$PKGNAME/libraylib.so"

install -dm755 "$WORK_DIR/usr/bin"
ln -s "/usr/lib/$PKGNAME/$PKGNAME" "$WORK_DIR/usr/bin/$PKGNAME"

install -Dm644 "src/Rizumu/Assets/icon.svg" "$WORK_DIR/usr/share/icons/hicolor/scalable/apps/org.lahanig.$PKGNAME.svg"
install -Dm644 "src/Rizumu/Assets/icon.png" "$WORK_DIR/usr/share/icons/hicolor/256x256/apps/org.lahanig.$PKGNAME.png"
install -Dm644 "src/Rizumu/Assets/org.lahanig.rizumu.desktop" "$WORK_DIR/usr/share/applications/org.lahanig.$PKGNAME.desktop"
install -Dm644 "LICENSE" "$WORK_DIR/usr/share/licenses/$PKGNAME/LICENSE"
install -Dm644 "README.md" "$WORK_DIR/usr/share/doc/$PKGNAME/README.md"

cat <<EOF >"$WORK_DIR/DEBIAN/control"
Package: $PKGNAME
Version: $PKGVER-$PKGREL
Section: sound
Priority: optional
Architecture: $ARCH
Maintainer: Kaibi <40522793+Lahanig@https://github.com>
Homepage: https://github.com/Lahanig/rizumu
Depends: libc6, libgtk-4-1, adwaita-icon-theme, fonts-cantarell, gnome-themes-extra
Description: A lightweight, modern audio player built with C# and MVVM, featuring customizable playback controls.
EOF

cat <<'EOF' >"$WORK_DIR/DEBIAN/postinst"
#!/bin/sh
set -e
if [ "$1" = "configure" ]; then
    command -v gtk-update-icon-cache >/dev/null 2>&1 && gtk-update-icon-cache -f -t /usr/share/icons/hicolor || true
    command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database /usr/share/applications || true
fi
EOF
chmod 755 "$WORK_DIR/DEBIAN/postinst"

DEB_FILE="packages/${PKGNAME}_${PKGVER}-${PKGREL}_${ARCH}.deb"
dpkg-deb --build --root-owner-group "$WORK_DIR" "$DEB_FILE"

echo "Done! Build complete: $DEB_FILE"
