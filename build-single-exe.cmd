@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

taskkill /IM "About This Hack.exe" /F >nul 2>&1
set OUT=dist\single-exe
if exist "%OUT%" rmdir /s /q "%OUT%"

dotnet publish src\AboutThisHack.Windows\AboutThisHack.Windows.csproj ^
  -c Release ^
  -r win-x64 ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:IncludeAllContentForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true ^
  -p:PublishTrimmed=false ^
  -p:DebugType=embedded ^
  -p:DebugSymbols=false ^
  -o "%OUT%"

if errorlevel 1 (
  echo PUBLISH FAILED
  pause
  exit /b 1
)

echo.
echo Single-file output: "%~dp0%OUT%\About This Hack.exe"
exit /b 0
