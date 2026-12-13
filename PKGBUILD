# Maintainer: Kaibi <40522793+Lahanig@users.noreply.github.com>
pkgname=rizumu
pkgver=0.1.3
pkgrel=1
pkgdesc="A lightweight, modern audio player built with C# and MVVM, featuring customizable playback controls."
arch=('x86_64')
url="https://github.com/Lahanig/rizumu"
license=('MIT')
depends=('glibc' 'gtk4' 'adwaita-icon-theme-legacy' 'adwaita-icon-theme' 'adwaita-fonts' 'gnome-themes-extra')
makedepends=('dotnet-sdk>=10.0.11')
options=(!strip !debug)

source=()
sha256sums=()

build() {
  cd "$startdir"

  ./build/build-linux-native.sh
}

package() {
  cd "$startdir"

  install -Dm755 "$startdir/artifacts/linux-x64/native/publish/rizumu/release_linux-x64/rizumu" "$pkgdir/usr/lib/$pkgname/$pkgname"
  install -Dm644 "$startdir/artifacts/linux-x64/native/publish/rizumu/release_linux-x64/libSkiaSharp.so" "$pkgdir/usr/lib/$pkgname/libSkiaSharp.so"
  install -Dm644 "$startdir/artifacts/linux-x64/native/publish/rizumu/release_linux-x64/libraylib.so" "$pkgdir/usr/lib/$pkgname/libraylib.so"

  install -dm755 "$pkgdir/usr/bin"
  ln -s "/usr/lib/$pkgname/$pkgname" "$pkgdir/usr/bin/$pkgname"

  install -Dm644 "$startdir/src/Rizumu/Assets/icon.svg" "$pkgdir/usr/share/icons/hicolor/scalable/apps/org.lahanig.$pkgname.svg"
  install -Dm644 "$startdir/src/Rizumu/Assets/icon.png" "$pkgdir/usr/share/icons/hicolor/256x256/apps/org.lahanig.$pkgname.png"
  install -Dm644 "$startdir/src/Rizumu/Assets/org.lahanig.rizumu.desktop" "$pkgdir/usr/share/applications/org.lahanig.$pkgname.desktop"

  install -Dm644 LICENSE "$pkgdir/usr/share/licenses/$pkgname/LICENSE"
  install -Dm644 README.md "$pkgdir/usr/share/doc/$pkgname/README.md"
}
