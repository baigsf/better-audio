<p align="center">
  <img src="Resources/BetterAudio-Logo.png" alt="Better Audio Logo" width="128" height="128" />
</p>

<h1 align="center">Better Audio</h1>

<p align="center">
  <strong>Modern per-app volume control and playback device switcher for Windows 10 &amp; 11.</strong>
</p>

<p align="center">
  <a href="https://github.com/baigsf/better-audio/actions/workflows/build.yml">
    <img src="https://github.com/baigsf/better-audio/actions/workflows/build.yml/badge.svg" alt="Build Better Audio (.exe)" />
  </a>
  <a href="https://github.com/baigsf/better-audio/releases/latest">
    <img src="https://img.shields.io/github/v/release/baigsf/better-audio?label=Download%20.exe&color=2563EB" alt="Latest Release" />
  </a>
</p>

---

## Features

- **Per-app volume control** right from the Windows system tray flyout
- **Instant playback device switching** with a single click or right-click
- **Move apps between audio devices** on the fly
- **Scroll-wheel volume control** when hovering over the tray icon or flyout
- **Full Volume Mixer window** showing all playback devices and active app sessions side by side
- **Global hotkeys** for opening the flyout, mixer, settings, or adjusting volume across all devices
- **Native Windows Light, Dark, High-Contrast, and Acrylic theme integration**
- **Proper Windows installer (`BetterAudio-Setup.exe`)** — installs into Applications (`%LOCALAPPDATA%\Programs\Better Audio`), adds Start Menu & optional Startup shortcuts, registers in Windows Installed Apps for clean uninstall, and has zero telemetry

## Download

Grab **`BetterAudio-Setup.exe`** from the [Releases](https://github.com/baigsf/better-audio/releases/latest) page (or from the latest [GitHub Actions](https://github.com/baigsf/better-audio/actions/workflows/build.yml) build artifacts).

1. Download and run **`BetterAudio-Setup.exe`**.
2. Follow the short install wizard (no admin rights required by default).
3. Better Audio installs into your Applications folder, adds a Start Menu shortcut, and launches automatically — you can safely delete `BetterAudio-Setup.exe` from your Downloads folder afterward.

A portable zip (`BetterAudio-portable.zip`) is also included on every release.

## Building from Source

See [COMPILING.md](COMPILING.md) for local Visual Studio / MSBuild instructions. Every push to `main` and every `v*` tag automatically compiles a fresh `BetterAudio.exe` via GitHub Actions.

## Attribution & License

Better Audio is derived from the open-source [EarTrumpet](https://github.com/File-New-Project/EarTrumpet) project and is distributed under the terms of the [LICENSE](LICENSE) file.
