# PSD Studio Pro

**IMAX, Animation, AI and Hollywood Post-Production Suite**  
**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Support Email:** prabhukannanmail@gmail.com  
**License:** MIT (see [LICENSE](LICENSE))

---

## Overview

PSD Studio Pro is a dual-platform post-production suite delivering:

1. **Windows Desktop Suite (`PSDStudioPro.exe`, `net8.0-windows` x64 / ARM64):**
   - **4-Tier Adaptive Experience Mode Switcher:** `Basic`, `Moderate`, `Recommended` (Default), and `Advanced`.
   - **IMAX & Social Creator NLE:** Dynamic `1.43:1`, `1.90:1`, `2.39:1` IMAX mastering + `16:9`, `9:16`, `4:5`, `1:1` Social Auto-Reframe, animated word-by-word captions, auto-silence jump-cut, and YouTube chapter export.
   - **2D/3D Animation & MoCap:** 2D cel/bone-IK, phoneme lip-sync, 3D mesh/rig import (OBJ/FBX/glTF/USD), and BVH/ONNX motion capture retargeting.
   - **Node VFX & ACES HDR Color:** DAG node compositor with cycle prevention, `.cube` 3D LUTs, ACEScct/Rec.2020/DCI-P3/HDR PQ grading.
   - **Spatial Audio DAW & Dubbing:** 32-bit float / 192 kHz 64-bit summing, Stereo through 7.1.4 / 9.1.6 / IMAX 12-Ch + 128 3D objects, ITU-R BS.2076 ADM BWF WAV export, 31-band EQ, sidechain ducking, spectral repair, and 3-2-1 ADR punch-in.
   - **AI Studio & Online Downloader:** Local ONNX/DirectML + BYO-API pipeline, plus `yt-dlp` + `FFmpeg` concurrent downloader.
   - **1,050+ UI Themes & True Portable Mode:** Place `doLocalConf.xml` beside `PSDStudioPro.exe` or pass `--portable` to store all settings, themes, caches, presets, and projects in `.\config\`.

2. **Standalone Android Mobile Studio (`mobile/PSDStudio.Android`):**
   - Built for Xiaomi Redmi Note 4 (Snapdragon 625, 2GB-4GB RAM, `minSdk 23`, `arm64-v8a` + `armeabi-v7a`) using chunked low-memory streaming buffers (`ChunkedMediaBuffer`).

---

## Build & Verification

```powershell
dotnet test PSDStudioPro.sln
python scripts\verify_e2e_pipeline.py
Push-Location mobile\PSDStudio.Android; .\gradlew.bat testReleaseUnitTest assembleRelease; Pop-Location
```
