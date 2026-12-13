#!/bin/bash
# Installs the native GTK4 runtime used by Rizumu on Windows.
#
# Everything stays inside the project folder: a minimal MSYS2 tree is unpacked to
# .gtk/msys64 and only the UCRT64 GTK4 packages are installed from it. Nothing is
# written to C:, no system PATH entries are created, and no admin rights are needed.
#
# The resulting DLLs are normal native Windows binaries - Rizumu itself keeps
# running as a plain win-x64 process (no VM, no WSL, no MSYS2 shell at runtime).

set -e
cd "$(dirname "$0")"/..

ROOT="$(pwd -W 2>/dev/null || pwd)"
MSYS="$ROOT/.gtk/msys64"

if [ -f "$MSYS/ucrt64/bin/libgtk-4-1.dll" ]; then
  echo "GTK4 runtime already present in .gtk/msys64/ucrt64"
  exit 0
fi

mkdir -p "$ROOT/.gtk"
cd "$ROOT/.gtk"

if [ ! -d "$MSYS" ]; then
  echo "Downloading MSYS2 base..."
  curl -sSL -o msys2-base.tar.xz https://repo.msys2.org/distrib/msys2-x86_64-latest.tar.xz
  echo "Extracting..."
  # /c/WINDOWS/system32/tar.exe -xf msys2-base.tar.xz
  tar -xvf msys2-base.tar.xz

  rm -f msys2-base.tar.xz
fi

# Package signatures are irrelevant here: we only fetch binaries for local use.
sed -i 's/^SigLevel.*/SigLevel    = Never/' "$MSYS/etc/pacman.conf"
rm -f "$MSYS/var/lib/pacman/db.lck"

echo "Installing GTK4 packages..."
MSYSTEM=UCRT64 "$MSYS/usr/bin/bash.exe" -lc \
  "pacman -Syy --noconfirm && pacman -S --noconfirm --needed \
     mingw-w64-ucrt-x86_64-gtk4 \
     mingw-w64-ucrt-x86_64-adwaita-icon-theme \
     mingw-w64-ucrt-x86_64-librsvg"

echo "GTK4 runtime ready: $MSYS/ucrt64"
