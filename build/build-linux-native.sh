#!/bin/bash

cd "$(dirname "$0")/.."

echo "Building Rizumu with GCC for Linux..."

dotnet publish src/Rizumu/rizumu.csproj \
  -c Release -r linux-x64 \
  -p:PublishAot=true \
  --artifacts-path "./artifacts/linux-x64/native"
