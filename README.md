# About This Hack — Windows port

A Windows port of [About This Hack](https://github.com/0xCUB3/About-This-Hack) in C# / WPF on **.NET 8**.

The application works **perfectly in wacOS**. **MyDockFinder has not been checked.** It currently runs in **experimental mode**.

- wacOS: wacOS has been removed; **renzyxx removed their GitHub account. R.I.P.** wacOS download (Google Drive): https://drive.google.com/file/d/1WdWaP-vOEUANPBNgoTjJ4YtFoCg2ywUN/view?usp=sharing
- My GitHub / user projects: https://github.com/renelety3

## Screenshot

![About This Hack screenshot](docs/screenshot.png)

## Overview

Like the original, the app shows hardware information in an “About This Mac” style, but on Windows it intentionally presents the system as **macOS 27 Golden Gate** by default (matching name, version `27.0 (27A101)`, Darwin tooltip, Golden Gate artwork). You can switch the emulated macOS version from **Support → Install macOS…** between OS X El Capitan 10.11 and Golden Gate 27 (macOS 10.11-27).

All hardware values are read from the **real Windows machine** via WMI/CIM and the Win32 API. Only the OS identity (and optionally model/bootloader/serial/logo) is emulated.

## Features

- **Overview** — model, processor, memory, startup disk, display, GPU, serial number, bootloader; hide/show serial, copy values, copy full system summary, detailed tooltips.
- **Displays** — EDID names, native resolution, refresh rate, scaling, per-display artwork from the original repo.
- **Storage** — local drives, capacity bar, SSD/HDD medium, NVMe/SATA/USB connection, startup-disk details.
- **Support** — help links, GitHub repo/issues, **Install macOS…**, **Edit model & serial…**.
- **Settings** — custom logo: any valid PNG, drag & drop or file picker; immediate Overview update; stored in `%AppData%\AboutThisHack\custom-logo.png`.
- **macOS identity** — default `Mac Pro (2026) - MacPro8,1`, custom model identifier, custom serial; saved in `prefs.json`.
- **Bootloader** — latest **OpenCore** from GitHub Releases API (daily cache, fallback `1.0.8`), shown as `OpenCore X.Y.Z (Release)`.
- **Dark theme** — on by default; toggle in the ☰ menu. **Liquid Glass** buttons for macOS 26/27 (`Styles.Glass` / `Styles.Glass.Dark`), ordinary styled buttons for macOS 15 and below; no separate outline on segmented tabs; `FocusVisualStyle` disabled; native Windows window chrome with close / minimize / maximize.
- **English is the base language** (`en`); `-lang:ru`, `-lang:es`, `-lang:fr` are opt-in. UI includes EN/RU/ES/FR strings.
- GitHub update check.

## Build

Requires **.NET 8 SDK** for Windows.

```powershell
dotnet build "About This Hack Windows.sln" -c Release
```

Normal output:
`src\AboutThisHack.Windows\bin\Release\net8.0-windows\About This Hack.exe`

### Single self-contained .exe

```powershell
build-single-exe.cmd
```

or manually:

```powershell
dotnet publish src\AboutThisHack.Windows\AboutThisHack.Windows.csproj `
  -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:IncludeAllContentForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true `
  -p:PublishTrimmed=false `
  -p:DebugType=embedded -p:DebugSymbols=false `
  -o dist\single-exe
```

Output: `dist\single-exe\About This Hack.exe`. No external .NET runtime is required. Preferences/logs/custom logo remain in `%AppData%` / `%LocalAppData%`, not inside the exe.

Convenience launcher: `build-and-run.cmd`.

## Run-time parameters

| Parameter | Meaning |
| --- | --- |
| `-lang:en` / `-lang:ru` / `-lang:es` / `-lang:fr` | UI language; default `en` |
| `-tab:0` … `-tab:3` | open Overview / Displays / Storage / Support |
| `-dump:<file>` | write collected hardware summary to a file and exit (diagnostics) |
| `-apply-logo:<file.png>` | apply a custom PNG logo before the window is shown |

## How to change the macOS masking

In `src/AboutThisHack.Windows/Models.cs`:

- `MacOSIdentity.All` — macOS 10.11-27; current version is `macOSVersion` in `prefs.json` and editable in **Support → Install macOS…**;
- `MacOSIdentity.IsGlass` — Liquid Glass for emulated macOS 26/27 (`MajorVersion >= 26`);
- `MacOSIdentity.SpoofBootloader` — show OpenCore instead of Windows Boot Manager;
- `MacOSIdentity.SpoofModel`, `ModelName`, `ModelIdentifier` — “Hackintosh” model instead of the Windows PC model; editable in **Support → Edit model & serial…**;
- `MacOSIdentity.SerialOverride` / `SetSerial` / `SetIdentity` — custom serial instead of hardware serial.

To return to honest Windows values, set `Spoof*` flags to `false` and adjust `OsPrefix` / `OsName` in `HardwareSnapshot.ToOverview()`.

## Differences from the macOS original

- Uses WMI, the Windows registry, `System.Windows.Forms.Screen`, `GetDpiForMonitor`, and `HardwareInformation.qwMemorySize` instead of `system_profiler` / IOKit / sysctl.
- **System Report** opens `msinfo32`; **Software Update** opens `ms-settings:windowsupdate`.
- **Display Settings** opens `ms-settings:display`; **Storage Settings** opens `ms-settings:storagesense`.
- Update check opens the releases page; `.dmg` installation does not apply on Windows.
- Native Windows window frame is used instead of a custom macOS title bar.
- macOS artwork from the original repository is reused for OS, displays, and storage; missing storage art falls back to Golden Gate / generic art.

## Files

- Logs: `%LocalAppData%\AboutThisHack\about-this-hack.log`
- Preferences: `%AppData%\AboutThisHack\prefs.json`
- Custom logo: `%AppData%\AboutThisHack\custom-logo.png`
