@echo off

cd /d "%~dp0.."

echo Building Rizumu for Windows...

dotnet publish src/Rizumu/rizumu.csproj ^
  -c Release ^
  -r win-x64 ^
  --self-contained true ^
  --artifacts-path "./artifacts/win-x64/default"
