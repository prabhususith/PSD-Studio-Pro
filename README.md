# PSD Studio Pro

**IMAX, Animation, AI, Audio DAW, Image Studio and Hollywood Post-Production Suite**

**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Support Email:** prabhukannanmail@gmail.com  
**License:** [MIT License](LICENSE)

---

## Overview

PSD Studio Pro is a cross-platform post-production and media engineering suite unifying NLE video editing, IMAX & social mastering, 2D/3D animation & MoCap, node-based VFX & ACES HDR color grading, spatial 3D audio DAW & ADR dubbing, universal image conversion/upscaling/FX, online video/audio downloading, screen capture, and a standalone Android Mobile Studio for Xiaomi Redmi Note 4.

---

## Downloads

### Windows Desktop (Windows 10 / 11)
| Package | Architecture | Format | Notes | Download |
| :--- | :--- | :--- | :--- | :--- |
| **PSDStudioPro.exe** | `win-x64` (`0x8664`) | Single-File Executable | Self-contained .NET 8 desktop suite | [Download v1.0.0](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro.exe) |
| **PSDStudioPro-Portable-win-x64.zip** | `win-x64` (`0x8664`) | Portable ZIP | Includes `doLocalConf.xml`, `shared/`, `tools/` (`ffmpeg`, `ffprobe`, `yt-dlp`) | [Download v1.0.0](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro-Portable-win-x64.zip) |
| **PSDStudioPro-Portable-win-arm64.zip** | `win-arm64` (`0xAA64`) | Portable ZIP | Native Windows ARM64 portable build | [Download v1.0.0](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro-Portable-win-arm64.zip) |
| **Windows Installer** | `win-x64` | PowerShell / Inno Setup | Installer script and `.iss` definition | [dist/installer/Install-PSDStudioPro.ps1](dist/installer/Install-PSDStudioPro.ps1) |

### Android Mobile Studio (Xiaomi Redmi Note 4 / Android 6.0+)
| Package | Min SDK | Target SDK | Notes | Download |
| :--- | :--- | :--- | :--- | :--- |
| **PSDStudioPro-RedmiNote4.apk** | `23` (Android 6.0) | `34` | Signed Release APK with `Media3` player & low-RAM `ChunkedMediaBuffer` | [Download v1.0.0 APK](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro-RedmiNote4.apk) |

### Cross-Platform CLI (Ubuntu / Linux & macOS)
| Package | Platform | Notes | Download |
| :--- | :--- | :--- | :--- |
| **PSDStudioPro-CLI-linux-x64.zip** | `linux-x64` | Cross-platform .NET 8 CLI | [Download v1.0.0](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro-CLI-linux-x64.zip) |
| **PSDStudioPro-CLI-osx-x64.zip** | `osx-x64` | Cross-platform .NET 8 CLI | [Download v1.0.0](https://github.com/prabhususith/PSD-Studio-Pro/releases/download/v1.0.0/PSDStudioPro-CLI-osx-x64.zip) |

All release binaries are also published on [GitHub Releases](https://github.com/prabhususith/PSD-Studio-Pro/releases/tag/v1.0.0).

### Documentation & Reports
- [Engineering Handbook (PDF)](dist/PSD_Studio_Pro_Engineering_Handbook.pdf)
- [Verification Report (PDF)](dist/PSD_Studio_Pro_Verification_Report.pdf)
- [Architecture R&D](docs/ARCHITECTURE_RND.md)
- [Top-200 Software R&D](docs/TOP_200_RND.md)
- [Future-2050 Media R&D](docs/FUTURE_2050_MEDIA_RND.md)

---

## Key Features

1. **4-Tier Adaptive Experience Mode Switcher:**
   - `Basic`, `Moderate`, `Recommended` (Default), and `Advanced` runtime workspace switching.
2. **IMAX, Hollywood NLE & Social Creator Studio:**
   - Dynamic aspect ratio switching (`1.43:1`, `1.90:1`, `2.39:1`, `16:9`, `9:16`, `4:5`, `1:1`) with safe-area guides, multi-track timeline, J/K/L shuttle, ripple delete, razor cut, animated word-by-word captions, `.srt`/`.ass` subtitle export, auto-silence jump-cut detection, and YouTube chapter export.
3. **Inbuilt Pro Video & Audio Player:**
   - Multi-file playlist (`MP4`, `MKV`, `MOV`, `AVI`, `WEBM`, `MP3`, `WAV`, `FLAC`, `M4A`), `pt.X / ActualWidth` precision seekbar, `0.5x`–`2.0x` playback speed, `ffprobe` stream inspection, and Fullscreen Auto-Hide HUD.
4. **Online Video & Embedded Stream Downloader (`yt-dlp` + `FFmpeg`):**
   - Output folder picker, automatic URL inspection (thumbnail, playable preview, `240p`–`16K` resolutions, `24`–`120` FPS, `32`–`320 kbps` audio), Quick Preset Tiers (`SD` to `16K`, `FLAC`/`WAV`/`MP3`), Universal H.264+AAC playback compatibility, separate **Download Video** / **Download Audio** buttons, per-item & global **Start / Pause / Stop** batch queue, browser cookies, SponsorBlock, `aria2c`, and `.m3u8`/`.mpd`/`.mp4` sniffer.
5. **Universal Image Converter, Upscaler & Matte Studio:**
   - Supports `.png`, `.jpg`, `.jpeg`, `.bmp`, `.gif`, `.tiff`, `.webp`, `.ico`, `.svg`, `.tga`, `.exr`; `2x`/`4x`/`8x` upscaling; 11 predefined effects (`Grayscale`, `Sepia`, `Invert`, `WarmCinema`, `CoolCyber`, `Sharpen`, `BoxBlur`, `Vignette`, `Emboss`, `HighContrast`, `FilmGrain`); layered RGBA compositing & freehand brush.
6. **Spatial Audio DAW & Dubbing/ADR:**
   - 32-bit float / 192 kHz DSP graph, 31-band constant-Q Biquad EQ (`20 Hz`–`20 kHz`), Radix-2 FFT spectrum analyzer, live `NAudio` WASAPI playback & microphone ADR recording, 3D Spatial Room Panner (up to 128 objects), and **ITU-R BS.2076 ADM BWF `.wav`** export.
7. **2D/3D Animation, MoCap, Node VFX & Future-2050 Lab:**
   - 2D cel/onion-skin canvas, 2-bone IK solver, phoneme lip-sync, 3D wireframe viewport, BVH MoCap parser, DAG node compositor with `.cube` 3D LUTs & RGB Parade scopes, C2PA `SHA-256` provenance signing, AV1/VVC HLS-DASH adaptive ladders, XR180 MV-HEVC, 3DGS `.ply` metadata, and Natural-Language Studio Copilot.
8. **1,170+ UI Themes & True Portable Mode:**
   - `Windows System Default` theme + `120` built-in + `1,050` indexed themes + Custom Theme & Font Studio. Place `doLocalConf.xml` beside `PSDStudioPro.exe` or pass `--portable` to store all settings in `.\config\`.

---

## Build & Verification

```powershell
# Run all 5,015 xUnit tests
dotnet test PSDStudioPro.sln

# Run E2E verification (zero-emoji, themes, ffprobe media checks)
python scripts\verify_e2e_pipeline.py

# Build Windows x64/ARM64 single-file, portable ZIPs, and PDFs
powershell -ExecutionPolicy Bypass -File scripts\build_release_artifacts.ps1

# Build Android Redmi Note 4 Release APK & run unit tests
Push-Location mobile\PSDStudio.Android
.\gradlew.bat testReleaseUnitTest assembleRelease
Pop-Location
```

---

## License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.  
Copyright (c) 2026 Prabhu Kannan (PSD Technologies)
