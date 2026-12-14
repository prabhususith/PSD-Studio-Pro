# PSD Studio Pro: Global Top-50 R&D Architecture Synthesis

**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Support Email:** prabhukannanmail@gmail.com  
**Target Platforms:** Windows 10/11 (x64 primary `0x8664`, ARM64 `0xAA64` archive) & Android 6.0+ (`minSdk 23`, `arm64-v8a` + `armeabi-v7a` for Xiaomi Redmi Note 4)

---

## 1. Global Top-50 Reference Synthesis

PSD Studio Pro synthesizes proven architectural patterns from the world's top 50 media, animation, VFX, audio, and capture tools:

1. **NLE & Mastering (DaVinci Resolve, Premiere Pro, Final Cut Pro, Avid Media Composer):**
   - Lock-free timeline model with unlimited video, audio, adjustment, and subtitle tracks.
   - Proxy-assisted 4K/6K/8K/12K/16K playback with J/K/L shuttle, ripple/roll/slip/slide trim modes, and Bezier keyframe interpolation.
   - Dynamic IMAX aspect ratio switching (`1.43:1`, `1.90:1`, `2.39:1`) with keyframed matte transitions and Giant-Screen safe-area overlays.
   - Social Creator Studio (`16:9`, `9:16`, `4:5`, `1:1`) with smart subject auto-reframe, word-by-word captions, auto-silence jump-cut, and `-14 LUFS` normalization.
2. **VFX & Color Science (Nuke, Fusion, After Effects):**
   - Directed Acyclic Graph (DAG) node compositor with cycle prevention, 32-bit float linear/ACEScct pipeline, `.cube` 3D LUTs, ChromaKey, Rotoscope Bezier masks, Planar Tracker, and IMAX 70mm film grain/halation/gate-weave.
   - Real-time scopes: Waveform, RGB Parade, Vectorscope, Histogram.
3. **2D/3D Animation & MoCap (Blender, Maya, Cinema 4D, Houdini, Toon Boom Harmony, OpenToonz):**
   - 2D vector/raster cel animation, multi-frame onion skinning, 2D bone IK, automated phoneme lip-sync, and parallax camera layers.
   - 3D skeletal armature (IK/FK), OBJ/FBX/GLTF/USD import, PBR material/light rig, and physics simulation (cloth, rigid-body, particles).
   - Markerless ONNX pose/hand/face MoCap with BVH/FBX/JSON retargeting to 2D puppets and 3D rigs.
4. **Spatial Audio DAW & Dubbing (Pro Tools, Nuendo, Reaper, Ableton Live, iZotope RX):**
   - 64-bit summing mixer at 32-bit float / 192 kHz, supporting Stereo, 5.1, 7.1, 7.1.4, 9.1.6, and IMAX 12-Channel Cinema Bus + 128 dynamic 3D objects (`X/Y/Z`, `Azimuth`, `Elevation`, `Spread`).
   - ITU-R BS.2076 ADM BWF XML + RF64/WAV spatial master export, real-time HRTF binaural rendering, ITU-R BS.1770-4 / EBU R128 LUFS metering.
   - 31-band 1/3-octave EQ, Dynamic EQ, Multiband Compressor, Convolution Reverb, Spectral Repair, Sidechain Auto-Ducking, and ADR 3-2-1 punch-in with WSOLA/Phase-Vocoder voice changer.
5. **Image, Capture, Transcoding, Playback & Acquisition (Photoshop, Krita, FFmpeg, OBS Studio, VLC, mpv, HandBrake, yt-dlp):**
   - Layered image/matte studio, 60/120fps screen/webcam/audio capture, batch transcoder (DCP JPEG2000 MXF, ProRes 4444 XQ, DNxHR, NVENC/AMF/QSV), zero-copy Pro Player (`pt.X / ActualWidth` seekbar, auto-hide fullscreen HUD), and concurrent `yt-dlp` + `FFmpeg` media downloader.

---

## 2. Locked System Interfaces (15 Core Contracts)

All subsystems communicate strictly through these 15 interfaces in `PSDStudioPro.Core.Contracts`:

1. `IMediaEngine`
2. `IDownloaderService`
3. `ITimelineEngine`
4. `IAnimationEngine`
5. `IMoCapEngine`
6. `IAiMediaPipeline`
7. `INodeCompositor`
8. `IAudioDspGraph`
9. `ISpatialRenderer`
10. `IDubbingEngine`
11. `IImageCanvas`
12. `ICaptureService`
13. `IBatchTranscoder`
14. `IThemeRegistry`
15. `IExperienceModeService`

---

## 3. True Portable Mode & Memory Budgets

- **Windows Portable Mode:** Presence of `doLocalConf.xml` beside `PSDStudioPro.exe` or `--portable` CLI flag routes all settings, custom themes, caches, presets, and projects to `.\config\` instead of `%APPDATA%\PSDStudioPro`.
- **Android Redmi Note 4 Mode:** `minSdk 23`, `arm64-v8a` + `armeabi-v7a`, chunked 64KB-512KB streaming buffers and bounded LRU bitmap cache (`<= 1/8` heap) to prevent `OutOfMemoryError` on 2GB-4GB RAM Snapdragon 625 devices.
