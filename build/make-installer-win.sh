#!/bin/bash
# Builds the two Windows installers:
#   artifacts/installer/Rizumu-<version>-win-x64-setup-themed.exe   the player's look
#   artifacts/installer/Rizumu-<version>-win-x64-setup-plain.exe    stock NSIS pages
#
# Steps: publish the player (self contained .NET + raylib + SkiaSharp), copy the
# GTK4 runtime next to it, then let NSIS pack the folder into a single setup
# executable. Both installers carry the same payload and differ only in the UI.
#
# Requirements:
#   - .NET 10 SDK (the repository's ./.dotnet is used when present)
#   - the GTK4 runtime installed by build/setup-gtk-win.sh
#   - NSIS 3.10, either on PATH or unpacked under ../artifacts/nsis
#
# Environment:
#   COMPRESS=zlib|lzma   default zlib. Measured on this machine, 4098 files:
#                          zlib  14.5 s install, 86 MB download
#                          lzma  24.4 s install, 59 MB download
#                        zlib is chosen because install time was the complaint;
#                        lzma is there for a smaller download.
#   DICT_SIZE=<MB>       lzma dictionary, default 32.

set -e
cd "$(dirname "$0")"/..

ROOT="$(pwd -W 2>/dev/null || pwd)"
VERSION="$(sed -n 's/^pkgver=//p' PKGBUILD | head -1)"
VERSION="${VERSION:-0.1.2}"

STAGE="$ROOT/artifacts/installer"
BUNDLE="$STAGE/rizumu-win-x64"

COMPRESS="${COMPRESS:-zlib}"
DICT_SIZE="${DICT_SIZE:-32}"

DOTNET="dotnet"
for candidate in "$ROOT/.dotnet/dotnet.exe" "../.dotnet/dotnet.exe"; do
  if [ -x "$candidate" ]; then
    DOTNET="$candidate"
    export DOTNET_ROOT="$(cd "$(dirname "$candidate")" && pwd -W 2>/dev/null || pwd)"
    break
  fi
done

MAKENSIS=""
for candidate in \
  "makensis" \
  "../artifacts/nsis/nsis-3.10/makensis.exe" \
  "/c/Program Files (x86)/NSIS/makensis.exe"; do
  if command -v "$candidate" >/dev/null 2>&1; then
    MAKENSIS="$candidate"
    break
  fi
  if [ -f "$candidate" ]; then
    MAKENSIS="$candidate"
    break
  fi
done

if [ -z "$MAKENSIS" ]; then
  echo "makensis not found. Unpack NSIS 3.10 into artifacts/nsis/nsis-3.10"
  echo "or install it:  winget install --id NSIS.NSIS"
  exit 1
fi

echo "== 1/4  Publishing Rizumu $VERSION (win-x64, self contained)"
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
echo "== 2/4  Bundling the GTK4 runtime"
./build/bundle-gtk-win.sh "$BUNDLE"

echo
echo "== 3/4  Measuring the payload"
# The Add/Remove entry wants a size, and walking four thousand files at install
# time costs seconds. Measured here, written into the registry as a constant.
#
# The same exclusions the File command in rizumu.nsi uses: symbols and import
# libraries are build leftovers that never reach the target folder, and counting
# them would overstate the installed size by about ninety megabytes.
APP_SIZE_KB="$(find "$BUNDLE" -type f \
  ! -name '*.pdb' ! -name '*.lib' ! -name '*.dll.a' ! -name '*.exp' ! -name '*.ilk' \
  -printf '%s\n' | awk '{s+=$1} END {print int(s/1024)}')"
echo "     $APP_SIZE_KB KB"

echo
echo "== 4/4  Compiling the installers ($COMPRESS)"
# NSIS takes defines as /Dname=value on the command line, which is also what
# keeps this script free of generated .nsi files.
#
# MSYS2_ARG_CONV_EXCL is required: Git-bash rewrites any argument starting with
# a slash into a Windows path, so /DVERSION=0.1.2 arrives as
# ".../PortableGit/DVERSION=0.1.2" and makensis reports it as a missing script.
build() {
  local themed="$1" suffix="$2"
  echo "  -> $suffix"
  MSYS2_ARG_CONV_EXCL='*' MSYS_NO_PATHCONV=1 "$MAKENSIS" \
    "/DVERSION=$VERSION" \
    "/DBUNDLE_DIR=$BUNDLE" \
    "/DOUT_DIR=$STAGE" \
    "/DTHEMED=$themed" \
    "/DCOMPRESS=$COMPRESS" \
    "/DDICT_SIZE=$DICT_SIZE" \
    "/DSUFFIX=$suffix" \
    "/DAPP_SIZE_KB=$APP_SIZE_KB" \
    installer/rizumu.nsi
}

build 1 "-themed"
build 0 "-plain"

echo
echo "Ready:"
ls -lh "$STAGE"/Rizumu-"$VERSION"-win-x64-setup-*.exe | awk '{print "  " $5 "  " $9}'
