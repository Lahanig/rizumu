#!/bin/bash
cd "$(dirname "$0")"/..

echo "Building Rizumu for Windows..."

dotnet publish src/Rizumu/rizumu.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  --artifacts-path "./artifacts/win-x64/default" # -p:IncludeNativeLibrariesForSelfExtract=true \
