#!/bin/bash
# Builds the Windows installer:
#   artifacts/installer/Rizumu-<version>-win-x64-setup.exe
#
# Steps: publish the player (self contained .NET + raylib + SkiaSharp), copy the
# GTK4 runtime next to it, then let Inno Setup pack the whole folder into a
# single setup executable.
#
# Requirements:
#   - .NET 10 SDK (the repository's ./.dotnet is used when present)
#   - the GTK4 runtime installed by build/setup-gtk-win.sh
#   - Inno Setup 6      (winget install --id JRSoftware.InnoSetup)

set -e
cd "$(dirname "$0")"/..

ROOT="$(pwd -W 2>/dev/null || pwd)"
VERSION="$(sed -n 's/^pkgver=//p' PKGBUILD | head -1)"
VERSION="${VERSION:-0.1.1}"

STAGE="$(cd .. && pwd -W 2>/dev/null || pwd)/artifacts/installer"
BUNDLE="$STAGE/rizumu-win-x64"

DOTNET="dotnet"
for candidate in "$ROOT/.dotnet/dotnet.exe" "../.dotnet/dotnet.exe"; do
  if [ -x "$candidate" ]; then
    DOTNET="$candidate"
    export DOTNET_ROOT="$(cd "$(dirname "$candidate")" && pwd -W 2>/dev/null || pwd)"
    break
  fi
done

ISCC=""
for candidate in \
  "/c/Program Files (x86)/Inno Setup 6/ISCC.exe" \
  "$LOCALAPPDATA/Programs/Inno Setup 6/ISCC.exe" \
  "/c/Users/$USERNAME/AppData/Local/Programs/Inno Setup 6/ISCC.exe"; do
  if [ -f "$candidate" ]; then
    ISCC="$candidate"
    break
  fi
done

if [ -z "$ISCC" ]; then
  echo "ISCC.exe not found - install Inno Setup 6:"
  echo "  winget install --id JRSoftware.InnoSetup"
  exit 1
fi

echo "== 1/3  Publishing Rizumu $VERSION (win-x64, self contained)"
# Publish over the previous staging folder instead of wiping it: dotnet rewrites
# every file it produces, and deleting a few thousand files is slow and needs a
# permission dance on some machines.
mkdir -p "$BUNDLE"
"$DOTNET" publish src/Rizumu/rizumu.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=false \
  -o "$BUNDLE"

echo
echo "== 2/3  Bundling the GTK4 runtime"
./build/bundle-gtk-win.sh "$BUNDLE"

echo
echo "== 3/3  Compiling the installer"
# ISCC takes its defines as /Dname=value. Git-bash rewrites any argument that
# starts with a slash into a Windows path, which turns /DBundleDir into a second
# "script filename", so the conversion has to be switched off for this call.
MSYS2_ARG_CONV_EXCL='*' MSYS_NO_PATHCONV=1 "$ISCC" \
  "/DBundleDir=$BUNDLE" \
  "/DOutputDir=$STAGE" \
  "/DAppVersion=$VERSION" \
  installer/rizumu.iss

echo
echo "Ready: $STAGE/Rizumu-$VERSION-win-x64-setup.exe"
