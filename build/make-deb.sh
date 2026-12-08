#!/bin/bash
cd "$(dirname "$0")/.."

cd ./src/Rizumu/

dotnet deb -c Release -r linux-x64 -o ../../packages
