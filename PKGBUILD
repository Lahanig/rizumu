pkgname=rizumu
pkgver=0.1.0
pkgrel=1
pkgdesc="Simple music player"
arch=('x86_64')
url="https://github.com/Lahanig/rizumu"
license=('MIT')
depends=('glibc' 'raylib' 'gtk4' 'adwaita-icon-theme-legacy' 'adwaita-icon-theme' 'adwaita-fonts' 'gnome-themes-extra')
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

  sudo mkdir -p /usr/bin/rizumu_bin/

  # sudo echo "#!/bin/bash" >/usr/bin/rizumu
  # sudo echo "exec /usr/bin/rizumu_bin/rizumu" >>/usr/bin/rizumu

  install -Dm755 "$startdir/artifacts/linux-x64/native/publish/rizumu/release_linux-x64/rizumu" "$pkgdir/usr/bin/rizumu_bin/$pkgname"
  install -Dm755 "$startdir/artifacts/linux-x64/native/publish/rizumu/release_linux-x64/libSkiaSharp.so" "$pkgdir/usr/bin/rizumu_bin/libSkiaSharp.so"

  install -Dm755 "$startdir/build/rizumu" "$pkgdir/usr/bin/rizumu"

  ./build/install-desktop.sh

  install -Dm644 LICENSE "$pkgdir/usr/share/licenses/$pkgname/LICENSE"
  install -Dm644 README.md "$pkgdir/usr/share/doc/$pkgname/README.md"
}
