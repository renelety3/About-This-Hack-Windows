@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

echo === About This Hack (Windows port): build ===
dotnet build "About This Hack Windows.sln" -c Release
if errorlevel 1 (
  echo.
  echo BUILD FAILED. Make sure .NET 8 SDK is installed: dotnet --list-sdks
  pause
  exit /b 1
)

echo.
echo === Launching ===
start "" "src\AboutThisHack.Windows\bin\Release\net8.0-windows\About This Hack.exe"
exit /b 0
