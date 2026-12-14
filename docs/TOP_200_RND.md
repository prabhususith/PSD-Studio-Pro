# PSD Studio Pro: Global Top-200 Software Benchmark & Missed-Module R&D Synthesis

**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Target Platforms:** Windows 10/11 (x64, ARM64), Ubuntu/Linux, macOS, and Android (including `minSdk 23` constrained devices)  
**Companion Document:** [ARCHITECTURE_RND.md](file:///p:/prabhu/projects/git/PSD%20studio%20pro/docs/ARCHITECTURE_RND.md)

---

## 1. Scope & Methodology

This document expands the initial Top-50 reference baseline into a 200-tool cross-platform benchmark spanning nine media domains across commercial and open-source ecosystems on **Windows**, **Ubuntu/Linux**, **macOS**, and **Android**. It also synthesizes five critical architectural modules identified as missing or under-specified in the initial architecture pass.

| # | Domain Category | Count | Range |
| :--- | :--- | :---: | :--- |
| 1 | Video NLE (Non-Linear Editors) | 22 | #1 - #22 |
| 2 | VFX, Compositing & Color Grading | 22 | #23 - #44 |
| 3 | 2D/3D Animation & Motion Capture (MoCap) | 24 | #45 - #68 |
| 4 | Spatial Audio, DAW & DSP Mastering | 24 | #69 - #92 |
| 5 | Image Editors, RAW Processors & Converters | 24 | #93 - #116 |
| 6 | Media Players & Frame Analyzers | 20 | #117 - #136 |
| 7 | Online Media Downloaders & Stream Rippers | 20 | #137 - #156 |
| 8 | Screen Recorders & Live Capture | 20 | #157 - #176 |
| 9 | AI Media Generation, Restoration & Upscaling | 24 | #177 - #200 |
| | **Total** | **200** | **#1 - #200** |

---

## 2. Global Top-200 Benchmark Matrix

### 2.1 Video NLE (Non-Linear Editors) (#1 - #22)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 1 | DaVinci Resolve Studio | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Cut/Edit/Fusion/Fairlight unified DB, GPU 32-bit float pipeline |
| 2 | Adobe Premiere Pro | Commercial | Windows, macOS | Lumetri integration, Essential Sound auto-ducking, Team Projects |
| 3 | Apple Final Cut Pro | Commercial | macOS | Magnetic timeline, ProRes Metal acceleration, compound clip nesting |
| 4 | Avid Media Composer | Commercial | Windows, macOS | Bin locking, ScriptSync, enterprise MXF OP-Atom media management |
| 5 | VEGAS Pro | Commercial | Windows | Nested timelines, ultra-fast track compositing, direct hardware encode |
| 6 | Lightworks | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Console-inspired edit trim ergonomics, background proxy rendering |
| 7 | Grass Valley EDIUS Pro | Commercial | Windows | Real-time mixed-codec playback without transcode, QuickSync tuning |
| 8 | Shotcut | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | MLT framework, native FFmpeg timeline, portable INI/XML config |
| 9 | Kdenlive | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Proxy clips, nested sequences, Frei0r/MLT effect stack |
| 10 | OpenShot Video Editor | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | libopenshot curve keyframes, cross-platform Python/Qt timeline |
| 11 | Olive Video Editor | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Node-based timeline compositing, EXR disk cache, OCIO color |
| 12 | Pitivi | Open Source (LGPL) | Ubuntu/Linux | GStreamer Editing Services (GES) pipeline, clean minimal timeline |
| 13 | Flowblade | Open Source (GPLv3) | Ubuntu/Linux | Insert/overwrite roll-trim precision, G'MIC/MLT filter integration |
| 14 | Cinelerra-GG Infinity | Open Source (GPLv2) | Ubuntu/Linux | 8K HDR software pipeline, multi-cam track routing, render farm |
| 15 | CyberLink PowerDirector | Commercial | Windows, macOS, Android | Consumer-friendly storyboard/timeline hybrid, mobile parity |
| 16 | Wondershare Filmora | Commercial | Windows, macOS, Android | Preset-driven motion graphics, beat-sync auto-cuts |
| 17 | CapCut | Freemium / Commercial | Windows, macOS, Android | Vertical 9:16 social templates, auto-captions, cloud sync |
| 18 | LumaFusion | Commercial | macOS, Android | Touch-first multi-track NLE, low-memory mobile scrub engine |
| 19 | KineMaster | Freemium / Commercial | Android | Mobile asset store, frame-accurate touch keyframing |
| 20 | VSDC Free Video Editor | Freemium / Commercial | Windows | Non-linear blend modes, sub-pixel transform on modest CPUs |
| 21 | HitFilm | Freemium / Commercial | Windows, macOS | Unified NLE + 3D particle/compositing layer workspace |
| 22 | LosslessCut | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Keyframe-aligned zero-reencode FFmpeg stream remuxing |

### 2.2 VFX, Compositing & Color Grading (#23 - #44)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 23 | Foundry Nuke | Commercial | Windows, Ubuntu/Linux, macOS | Deep compositing DAG, multi-channel EXR, Python gizmo scripting |
| 24 | Blackmagic Fusion Studio | Commercial | Windows, Ubuntu/Linux, macOS | GPU-accelerated node graph, 3D camera projection, optical flow |
| 25 | Adobe After Effects | Commercial | Windows, macOS | Layer-based motion graphics, expressions engine, Roto Brush |
| 26 | Natron | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | OpenFX (OFX) host architecture, multi-plane rotoscoping |
| 27 | Autodesk Flame | Commercial | Ubuntu/Linux, macOS | Real-time finishing, Batch node tree, machine-learning matchbox |
| 28 | Boris FX Silhouette | Commercial | Windows, Ubuntu/Linux, macOS | Production rotoscoping, vector paint, matte edge refinement |
| 29 | Boris FX Mocha Pro | Commercial | Windows, Ubuntu/Linux, macOS | Planar tracking, mesh warp stabilization, object removal |
| 30 | FilmLight Baselight | Commercial | Ubuntu/Linux, macOS | Truelight color spaces, Base Grade perceptual grading operators |
| 31 | Assimilate Scratch | Commercial | Windows, macOS | Dailies review, SDI dual-link 12-bit grading, VR360 stitching |
| 32 | SGO Mistika Boutique | Commercial | Windows, macOS | Stereoscopic 3D / VR180 optical flow, finishing conform |
| 33 | Pomfort Livegrade | Commercial | macOS | On-set CDL/3D LUT box control, live SDI look management |
| 34 | ColorFinale | Commercial | macOS | Vector color wheels, ACES/LUT layering for Apple Silicon |
| 35 | Dehancer Pro | Commercial | Windows, Ubuntu/Linux, macOS | Physical film emulsion, halation, gate weave, grain modeling |
| 36 | Maxon Red Giant | Commercial | Windows, macOS | Particular GPU particle physics, optical glow/lens flare kernels |
| 37 | Boris FX Sapphire | Commercial | Windows, Ubuntu/Linux, macOS | High-precision blur/glow/defocus optical shaders, OFX host parity |
| 38 | Gaffer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Node-based lookdev, USD scene inspection, procedural shading |
| 39 | Left Angle Autograph | Commercial | Windows, Ubuntu/Linux, macOS | Responsive motion design instancing, unified 2D/3D composition |
| 40 | Cavalry | Freemium / Commercial | Windows, macOS | Procedural 2D motion graphics, data-driven duplicators |
| 41 | Friction | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | SVG/vector procedural animation, raster shader effects |
| 42 | Alight Motion | Freemium / Commercial | Android | Mobile vector + bitmap keyframes, custom easing curves |
| 43 | Node Video | Freemium / Commercial | Android | Mobile node-style compositing, 3D camera & saber glow FX |
| 44 | 3DLUT Creator | Commercial | Windows, macOS | A/B grid color warping, volume-preserving skin-tone masks |

### 2.3 2D/3D Animation & Motion Capture (MoCap) (#45 - #68)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 45 | Blender | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Grease Pencil 2D-in-3D, Cycles/EEVEE, Geometry Nodes, Rigify |
| 46 | Autodesk Maya | Commercial | Windows, Ubuntu/Linux, macOS | Parallel rig evaluation, Bifrost procedural FX, USD stage |
| 47 | Autodesk 3ds Max | Commercial | Windows | Modifier stack architecture, Biped/CAT character animation |
| 48 | Maxon Cinema 4D | Commercial | Windows, Ubuntu/Linux, macOS | MoGraph effector pipeline, XPresso rigging, Redshift integration |
| 49 | SideFX Houdini | Commercial | Windows, Ubuntu/Linux, macOS | Procedural SOP/DOP/LOP/COP architecture, KineFX rigging |
| 50 | Maxon ZBrush | Commercial | Windows, macOS | 2.5D pixol high-poly sculpting, ZRemesher, DynaMesh |
| 51 | Foundry Modo | Commercial | Windows, Ubuntu/Linux, macOS | Direct/procedural mesh-ops, falloff-driven deformation |
| 52 | Unreal Engine (Sequencer) | Commercial / Source-Available | Windows, Ubuntu/Linux, macOS | Real-time Lumen/Nanite viewport, Control Rig, LiveLink MoCap |
| 53 | Unity (Cinemachine) | Commercial | Windows, Ubuntu/Linux, macOS | Virtual camera blending, Timeline track binding, Mecanim IK |
| 54 | Toon Boom Harmony | Commercial | Windows, macOS | Hybrid vector/bitmap cel pipeline, node-based deformer rigs |
| 55 | Moho Pro | Commercial | Windows, macOS | Smart Bones 2D rigging, Vitruvian Bones, pin-point mesh warp |
| 56 | TVPaint Animation | Commercial | Windows, Ubuntu/Linux, macOS, Android | Paperless bitmap cel animation, exposure sheet (X-sheet) |
| 57 | OpenToonz | Open Source (Modified BSD) | Windows, Ubuntu/Linux, macOS | Studio Ghibli scan-and-paint pipeline, plastic mesh rigging |
| 58 | Tahoma2D | Open Source (Modified BSD) | Windows, Ubuntu/Linux, macOS | Streamlined stop-motion + 2D cel animation UI over OpenToonz |
| 59 | Synfig Studio | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Vector tweening, skeleton distortion, parameter converters |
| 60 | Pencil2D | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Lightweight raster/vector onion-skin flipping, minimal RAM |
| 61 | Spine | Commercial | Windows, Ubuntu/Linux, macOS | Skeletal 2D mesh skinning, runtime JSON/binary atlas export |
| 62 | Live2D Cubism | Freemium / Commercial | Windows, macOS | Parameterized 2.5D facial/physics deformation for VTubing |
| 63 | Rive | Freemium / Commercial | Windows, Ubuntu/Linux, macOS, Android | State-machine interactive vector animation, compact runtime |
| 64 | Reallusion iClone | Commercial | Windows | Real-time puppeteering, AccuLips phoneme sync, Motion LIVE |
| 65 | Marvelous Designer | Commercial | Windows, macOS | Physically based cloth pattern simulation, XPBD solver |
| 66 | Rokoko Studio | Freemium / Commercial | Windows, macOS | IMU suit + video MoCap cleanup, foot-lock filtering, FBX/BVH |
| 67 | Xsens MVN Analyze | Commercial | Windows | Magnetic-immune inertial MoCap reconstruction, biomechanical solve |
| 68 | OptiTrack Motive | Commercial | Windows | Sub-millimeter optical rigid-body and skeleton marker solving |

### 2.4 Spatial Audio, DAW & DSP Mastering (#69 - #92)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 69 | Avid Pro Tools | Commercial | Windows, macOS | Industry ADR punch-in, HDX low-latency DSP, Dolby Atmos bus |
| 70 | Steinberg Nuendo | Commercial | Windows, macOS | ADM BWF native authoring, Game Audio Connect, ADR Taker |
| 71 | Steinberg Cubase | Commercial | Windows, macOS | VariAudio pitch editing, Control Room cue mix, Chord Track |
| 72 | Cockos REAPER | Commercial | Windows, Ubuntu/Linux, macOS | 64-bit internal summing, JSFX scripting, <100MB portable install |
| 73 | Ableton Live | Commercial | Windows, macOS | Session clip launching, elastique warp engine, Max for Live |
| 74 | Apple Logic Pro | Commercial | macOS | Native spatial Atmos panner, Stem Splitter, Flex Time/Pitch |
| 75 | Image-Line FL Studio | Commercial | Windows, macOS | Pattern/playlist decoupling, Patcher modular DSP routing |
| 76 | FL Studio Mobile | Commercial | Windows, Android | Low-overhead mobile synth/mixer engine, project sync |
| 77 | PreSonus Studio One | Commercial | Windows, Ubuntu/Linux, macOS | Integrated Project mastering page, DDP/LUFS target export |
| 78 | Bitwig Studio | Commercial | Windows, Ubuntu/Linux, macOS | Sandbox plugin hosting, The Grid modular DSP, Linux native |
| 79 | Ardour | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | JACK/PipeWire routing, non-destructive multi-track recording |
| 80 | Audacity | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Spectral selection edit, Nyquist macros, fast destructive/non-destructive |
| 81 | LMMS | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Beat+Bassline sequencer, built-in ZynAddSubFX synthesis |
| 82 | Adobe Audition | Commercial | Windows, macOS | Spectral Frequency Display healing brush, loudness radar |
| 83 | MAGIX Sound Forge Pro | Commercial | Windows | 64-bit/768kHz wave editor, batch normalization, ASIO precision |
| 84 | Steinberg WaveLab Pro | Commercial | Windows, macOS | Audio Montage mastering, error correction, multi-format batch |
| 85 | iZotope RX | Commercial | Windows, macOS | Spectral De-noise, Dialogue Isolate, Music Rebalance AI DSP |
| 86 | iZotope Ozone | Commercial | Windows, macOS | Master Assistant, IRC IV true-peak limiter, tonal balance target |
| 87 | Dolby Atmos Renderer | Commercial | Windows, macOS | 128-channel 7.1.4/9.1.6 bed+object spatial rendering & ADM export |
| 88 | DearVR PRO | Commercial | Windows, macOS | 3D binaural HRTF room acoustics, early reflections modeling |
| 89 | IEM Plugin Suite | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Higher-Order Ambisonics (HOA) up to 7th order, binaural decoder |
| 90 | FabFilter Pro-Q | Commercial | Windows, macOS | Zero-latency/linear-phase dynamic EQ, spectrum collision analyzer |
| 91 | Equalizer APO | Open Source (GPLv2) | Windows | System-wide APO low-latency parametric/convolution DSP |
| 92 | JamesDSP | Open Source (GPLv3) | Ubuntu/Linux, Android | Real-time PipeWire/Android convolver, dynamic bass, crossfeed |

### 2.5 Image Editors, RAW Processors & Converters (#93 - #116)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 93 | Adobe Photoshop | Commercial | Windows, macOS | Non-destructive adjustment layers, Smart Objects, Camera Raw |
| 94 | Adobe Lightroom Classic | Commercial | Windows, macOS | Catalog SQLite preview cache, parametric RAW develop history |
| 95 | Affinity Photo | Commercial | Windows, macOS | Live filter layers, 32-bit EXR compositing, zero-lag pan/zoom |
| 96 | GIMP | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | GEGL 32-bit float graph backend, Script-Fu/Python-Fu automation |
| 97 | Krita | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS, Android | Tile-based canvas cache, wrap-around mode, OpenColorIO painting |
| 98 | Darktable | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Scene-referred OpenCL RAW pipeline, filmic RGB tone mapping |
| 99 | RawTherapee | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | AMaZE/RCD demosaicing, Lab/CIECAM02 precision color tools |
| 100 | Capture One Pro | Commercial | Windows, macOS | Tethered shooting, custom camera ICC profiles, speed-edit keys |
| 101 | DxO PhotoLab | Commercial | Windows, macOS | Optical lens module corrections, DeepPRIME RAW denoising |
| 102 | Pixelmator Pro | Commercial | macOS | CoreML auto-enhance, Metal-accelerated vector + raster layers |
| 103 | Corel PHOTO-PAINT | Commercial | Windows, macOS | Color-managed print/CMYK workflows, object cutout lab |
| 104 | Paint.NET | Freemium / Commercial | Windows | Low-footprint Direct2D raster layers, C# plugin ecosystem |
| 105 | Clip Studio Paint | Commercial | Windows, macOS, Android | Vector line stabilization, multi-page comic layout, 3D pose refs |
| 106 | Inkscape | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | W3C SVG DOM editor, path boolean/offset engine, CLI batch export |
| 107 | ImageMagick | Open Source (ImageMagick) | Windows, Ubuntu/Linux, macOS, Android | Universal 200+ format CLI pipeline, ICC/EXIF/morphology ops |
| 108 | GraphicsMagick | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | OpenMP multi-threaded batch image scaling and conversion |
| 109 | IrfanView | Freeware / Commercial | Windows | Sub-second thumbnail/image decode, lossless JPEG crop, batch rename |
| 110 | XnConvert | Freeware / Commercial | Windows, Ubuntu/Linux, macOS | Action-chain batch image converter (500+ formats), metadata rules |
| 111 | FastStone Image Viewer | Freeware / Commercial | Windows | Side-by-side 4-up image comparison, fast Lanczos batch resize |
| 112 | libvips | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS, Android | Demand-driven streaming pipeline (minimal RAM on 100MP+ images) |
| 113 | Caesium Image Compressor | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Visual side-by-side JPEG/PNG/WebP compression ratio preview |
| 114 | Squoosh | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS, Android | WebAssembly AVIF/WebP/MozJPEG/OxiPNG dual-slider diff viewer |
| 115 | Snapseed | Freeware | Android | Selective control points (U-Point), non-destructive mobile RAW stack |
| 116 | digiKam | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Large-library DAM, similarity search, DNG/XMP sidecar writer |

### 2.6 Media Players & Frame Analyzers (#117 - #136)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 117 | VLC Media Player | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS, Android | Modular demux/codec plugins, network stream fallback, A/V sync |
| 118 | mpv | Open Source (GPLv2/LGPL) | Windows, Ubuntu/Linux, macOS, Android | libplacebo Vulkan/D3D11 tone-mapping, custom GLSL upscalers |
| 119 | MPC-HC | Open Source (GPLv3) | Windows | Lightweight DirectShow/LAV Filters, frame-step, subtitle sync |
| 120 | MPC-BE | Open Source (GPLv3) | Windows | Seekbar thumbnail preview, WASAPI exclusive audio, shader chain |
| 121 | PotPlayer | Freeware | Windows | Seamless playlist pre-buffering, 3D/VR playback, D3D11 DXVA |
| 122 | IINA | Open Source (GPLv3) | macOS | Native Cocoa/Metal UI wrapping mpv core, Picture-in-Picture |
| 123 | Infuse | Freemium / Commercial | macOS | Dolby Vision / HDR hardware decode, SMB/WebDAV streaming cache |
| 124 | Kodi | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS, Android | 10-foot UI skinning engine, refresh-rate switching, JSON-RPC |
| 125 | Plex HTPC | Freemium / Commercial | Windows, Ubuntu/Linux, macOS, Android | Adaptive bitrate fallback, intro/credits skip markers, direct play |
| 126 | Jellyfin Media Player | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS, Android | Embedded mpv client with server-side transcode negotiation |
| 127 | MX Player | Freemium / Commercial | Android | Hardware/SW+ multi-core mobile decoder, gesture brightness/seek |
| 128 | Nova Video Player | Open Source (Apache-2.0) | Android | Android Leanback/mobile MediaCodec + FFmpeg fallback, SMB index |
| 129 | OpenRV | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | High-bit-depth EXR/DPX sequence cache, A/B wipe & OCIO LUTs |
| 130 | DJV Imaging | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Frame-accurate VFX sequence playback, memory ring buffer |
| 131 | mrViewer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Multi-layer EXR inspection, scopes, EDL playback |
| 132 | Telestream Switch | Commercial | Windows, macOS | Broadcast QC inspection, loudness/caption/timecode verification |
| 133 | SMPlayer | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Per-file resume bookmark DB, MPlayer/mpv dual-backend wrapper |
| 134 | Celluloid | Open Source (GPLv3) | Ubuntu/Linux | GTK4/libadwaita responsive mpv wrapper, MPRIS2 integration |
| 135 | Elmedia Player | Freemium / Commercial | macOS | AirPlay/DLNA casting, frame-by-frame scrub, audio delay slider |
| 136 | foobar2000 | Freeware | Windows, macOS, Android | Gapless bit-perfect WASAPI/ASIO audio, ReplayGain, DSP chain |

### 2.7 Online Media Downloaders & Stream Rippers (#137 - #156)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 137 | yt-dlp | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS, Android | 1000+ extractors, SponsorBlock, format selector DSL, JSON telemetry |
| 138 | youtube-dl | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS | Declarative InfoExtractor plugin registry, cookie-jar sessioning |
| 139 | JDownloader 2 | Open Source / Freeware | Windows, Ubuntu/Linux, macOS | LinkGrabber crawler, per-host concurrency rules, archive auto-extract |
| 140 | Internet Download Manager | Commercial | Windows | Dynamic multi-segment HTTP range splitting, browser hook capture |
| 141 | Free Download Manager | Freeware | Windows, Ubuntu/Linux, macOS, Android | Per-item bandwidth throttling, BitTorrent + HTTP unified queue |
| 142 | 4K Video Downloader+ | Freemium / Commercial | Windows, Ubuntu/Linux, macOS, Android | Smart Mode default preset queue, playlist/channel subscription sync |
| 143 | Stacher | Freeware | Windows, Ubuntu/Linux, macOS | Clean GUI over yt-dlp, visual format picker, custom post-args |
| 144 | Tartube | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Channel archive database, scheduled queue, duplicate skip |
| 145 | Parabolic | Open Source (MIT) | Windows, Ubuntu/Linux | Per-item download card progress, embedded metadata + chapter mux |
| 146 | Cobalt | Open Source (AGPLv3) | Web / Self-Hosted | Ad-free clean API stream remuxing, zero-bloat container output |
| 147 | Downie | Commercial | macOS | Custom site extraction fallback, automatic MP4/audio post-process |
| 148 | Seal | Open Source (GPLv3) | Android | Material You yt-dlp Android wrapper, background foreground-service |
| 149 | YTDLnis | Open Source (GPLv3) | Android | Granular per-item audio/video format matrix, template filenames |
| 150 | NewPipe | Open Source (GPLv3) | Android | Lightweight Android extractor without proprietary GMS dependencies |
| 151 | gallery-dl | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS, Android | Bulk image/gallery metadata-preserving crawler, archive SQLite |
| 152 | streamlink | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Live HLS/DASH pipe-to-player or pipe-to-disk resilient reader |
| 153 | aria2 | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS, Android | Multi-connection RPC daemon, Metalink/segmented resume files |
| 154 | Motrix | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Modern Electron UI over aria2 JSON-RPC, active/waiting/stopped tabs |
| 155 | Persepolis Download Manager | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Scheduled queue windows, per-category download routing |
| 156 | N_m3u8DL-RE | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | High-speed C# .NET HLS/DASH/MSS segmented downloader + FFmpeg mux |

### 2.8 Screen Recorders & Live Capture (#157 - #176)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 157 | OBS Studio | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Zero-copy DXGI/PipeWire/ScreenCaptureKit capture, scene graph |
| 158 | Streamlabs Desktop | Freemium / Commercial | Windows, macOS | Selective recording (separate stream vs. local recording tracks) |
| 159 | TechSmith Camtasia | Commercial | Windows, macOS | Separate cursor-vector/clickstream metadata track for post-edit |
| 160 | TechSmith Snagit | Commercial | Windows, macOS | Scrolling window capture, instant region/GIF/MP4 trim bar |
| 161 | Telestream ScreenFlow | Commercial | macOS | Retina canvas + mouse/keystroke telemetry post-zoom smoothing |
| 162 | Bandicam | Commercial | Windows | DirectX/OpenGL/Vulkan hook overlay, hardware NVENC/QSV/AMF |
| 163 | Mirillis Action! | Commercial | Windows | Low-overhead FIC/MP4 GPU capture, remote mobile preview |
| 164 | ShareX | Open Source (GPLv3) | Windows | Workflow post-capture pipeline (annotate -> compress -> upload) |
| 165 | Captura | Open Source (MIT) | Windows | Clean .NET Desktop Duplication API + NAudio + FFmpeg CLI pipe |
| 166 | SimpleScreenRecorder | Open Source (GPLv3) | Ubuntu/Linux | Lock-free ring buffer X11/OpenGL capture, adaptive frame drop |
| 167 | Kazam | Open Source (GPLv3) | Ubuntu/Linux | Minimal GTK indicator capture with countdown and mic toggle |
| 168 | Kooha | Open Source (GPLv3) | Ubuntu/Linux | Wayland xdg-desktop-portal PipeWire capture, responsive GTK4 UI |
| 169 | Flameshot | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Instant on-screen vector annotation overlay before save/copy |
| 170 | Screen Studio | Commercial | macOS | Automatic spring-physics cursor zoom and motion blur playback |
| 171 | Loom | Freemium / Commercial | Windows, macOS, Android | Instant chunked upload while recording, PiP webcam bubble |
| 172 | NVIDIA ShadowPlay | Freeware | Windows | Ring-buffer instant replay in GPU VRAM with near-zero CPU hit |
| 173 | AMD ReLive | Freeware | Windows, Ubuntu/Linux | Low-latency AMF hardware encoder instant replay and GIF capture |
| 174 | vMix | Commercial | Windows | Multi-camera NDI/SDI live switching, instant sports replay bus |
| 175 | AZ Screen Recorder | Freemium / Commercial | Android | MediaProjection API + internal audio capture, floating pill HUD |
| 176 | XRecorder | Freemium / Commercial | Android | Low-RAM mobile screen capture, bitrate/FPS quick-tile toggles |

### 2.9 AI Media Generation, Restoration & Upscaling (#177 - #200)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 177 | Topaz Video AI | Commercial | Windows, macOS | Proteus/Artemis temporal video upscaling, Apollo frame interp |
| 178 | Topaz Photo AI | Commercial | Windows, macOS | Autopilot subject-aware denoise, sharpen, face recovery pipeline |
| 179 | Topaz Gigapixel AI | Commercial | Windows, macOS | Tiled 2x-6x super-resolution with edge-preserving texture synthesis |
| 180 | Upscayl | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Vulkan NCNN Real-ESRGAN batch GUI, zero-CUDA cross-GPU support |
| 181 | Real-ESRGAN | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Tiled residual-in-residual dense blocks for clean 4x upscaling |
| 182 | Waifu2x-Extension-GUI | Open Source (AGPLv3) | Windows | Multi-engine (NCNN/CUDA/OpenCL) image/GIF/video super-res |
| 183 | chaiNNer | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Visual node-based image processing + ONNX/PyTorch upscaler graph |
| 184 | ComfyUI | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Lazy-evaluated DAG execution, VRAM model offloading, ControlNet |
| 185 | Stable Diffusion WebUI (A1111) | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Modular extension hooks, img2img inpainting, tiled VAE decode |
| 186 | InvokeAI | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Unified canvas outpainting, non-destructive layer-to-diffusion |
| 187 | Fooocus | Open Source (GPLv3) | Windows, Ubuntu/Linux | Simplified prompt-expansion presets, clean high-aesthetic defaults |
| 188 | Krea AI | Freemium / Commercial | Web (Cross-Platform) | Real-time latent canvas-to-image loop, interactive upscale slider |
| 189 | Runway Gen-3 | Commercial | Web (Cross-Platform) | Temporal-consistent text/image-to-video, motion brush masks |
| 190 | Midjourney | Commercial | Web (Cross-Platform) | Style reference (`--sref`), character consistency, high-res pan |
| 191 | OpenAI Sora | Commercial | Web (Cross-Platform) | Storyboard keyframe timeline blending for generative video clips |
| 192 | Luma Dream Machine | Commercial | Web (Cross-Platform) | Start/end keyframe interpolation, camera-motion prompt controls |
| 193 | ElevenLabs | Commercial | Web / API (Cross-Platform) | Zero-shot voice cloning, multilingual dubbing, emotional prosody |
| 194 | faster-whisper | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | CTranslate2 INT8/FP16 batched ASR with word-level timestamps |
| 195 | Ultimate Vocal Remover (UVR5) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | MDX-Net / Demucs stem separation (vocals, drums, bass, reverb) |
| 196 | Flowframes (RIFE) | Open Source (MIT) | Windows, Ubuntu/Linux | Real-time intermediate flow estimation for 24fps-to-60/120fps |
| 197 | Descript | Commercial | Windows, macOS | Transcript-driven video editing, Studio Sound AI voice clean |
| 198 | Remini | Freemium / Commercial | Android | Mobile cloud/edge face-restoration & A/B swipe-line comparison |
| 199 | Adobe Firefly | Freemium / Commercial | Web / Integrated (Win, macOS, Android) | Generative Fill context-aware seam blending inside layer stack |
| 200 | FFmpeg (`dnn` / `libvmaf` / `zimg`) | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS, Android | Universal transcoding core + zimg colorspace + DNN filter graphs |

---

## 3. R&D Synthesis of Missed Modules

While `ARCHITECTURE_RND.md` establishes strong NLE, VFX, MoCap, and Spatial Audio contracts, benchmarking against the Top 200 reveals **five high-impact modules** that were missing or underspecified. The synthesis below defines their production architecture for PSD Studio Pro.

### 3.1 Universal Image Converter / Upscaler / FX

* **Benchmark Sources:** ImageMagick (#107), libvips (#112), XnConvert (#110), Squoosh (#114), Topaz Gigapixel AI (#179), Upscayl (#180), chaiNNer (#183).
* **Identified Gap:** `IImageCanvas` and `IBatchTranscoder` covered layered painting and video transcoding, but lacked a dedicated high-throughput still-image pipeline for universal format conversion, tiled AI super-resolution, and non-destructive batch FX.
* **Target Architecture:**
  * **Streaming Format Matrix:** Support lossless and lossy decode/encode across AVIF, WebP, JPEG XL (`.jxl`), HEIC, PNG, JPEG (MozJPEG), TIFF (8/16/32-bit), OpenEXR, SVG, PSD, and camera RAW via `libvips`/SkiaSharp/ImageMagick bindings with explicit ICC color-profile conversion (sRGB, Display P3, AdobeRGB, ACEScg) and granular EXIF/XMP/IPTC preserve-or-strip policies.
  * **Tile-Streamed Upscaler:** Partition large images into overlapping tiles (e.g., `256x256` or `512x512` with `16px` overlap) before running ONNX/Vulkan NCNN super-resolution (Real-ESRGAN, SwinIR) or deterministic resampling (Lanczos3, Mitchell, Nearest-Neighbor for pixel art). On Android (`minSdk 23`, 2-4 GB RAM), enforce a single-tile streaming cap so 4x upscaling never spikes heap past the `<= 1/8` heap budget.
  * **Composable FX & Diff Preview:** Chain non-destructive shader/CPU operators (Unsharp Mask, Film Grain, Halation, Vignette, LUTs, Auto-Crop, Watermark) with a Squoosh/Remini-style split-slider A/B visual comparison and estimated output byte-size readout prior to batch execution.

### 3.2 Inbuilt Pro Video / Audio Player

* **Benchmark Sources:** mpv (#118), MPC-BE (#120), PotPlayer (#121), OpenRV (#129), foobar2000 (#136), IINA (#122).
* **Identified Gap:** The workspace needed a dedicated, zero-copy standalone and embedded inspection player rather than routing every quick preview through the heavy full-timeline compositor.
* **Target Architecture:**
  * **Zero-Copy Decode & Render:** Hardware-accelerated decode (D3D11VA on Windows, MediaCodec on Android) feeding GPU textures directly into the viewport, with `libplacebo`-style HDR-to-SDR tone-mapping and ICC display calibration.
  * **Pro Transport & Scrubbing:** Frame-accurate J/K/L shuttle, single-frame step (`<` / `>`), exact normalized pointer scrubbing (`pt.X / ActualWidth` with hover thumbnail preview strip), A/B loop markers, and auto-hide fullscreen HUD overlay.
  * **Analyzer & Audio Fidelity:** Toggleable inline scopes (Waveform, RGB Parade, Vectorscope, EBU R128 LUFS meter), A/B split-screen LUT/upscale comparison, multi-track audio/subtitle stream switcher with per-track delay offset (`ms`), and WASAPI/ASIO bit-perfect stereo or real-time HRTF spatial fold-down.

### 3.3 Per-Item Download Queue Manager

* **Benchmark Sources:** yt-dlp (#137), N_m3u8DL-RE (#156), Parabolic (#145), YTDLnis (#149), Motrix (#154), JDownloader 2 (#139), Seal (#148).
* **Identified Gap:** `IDownloaderService` lacked granular per-item lifecycle management, isolated concurrency, and resilient state persistence for playlists, multi-part streams, and unreliable networks.
* **Target Architecture:**
  * **Persistent Queue State Machine:** Back every queued entry in an atomic local store (SQLite/JSON in `.\config\` for Portable Mode) with explicit states: `Probing -> Queued -> Downloading -> Muxing -> PostProcessing -> Completed / Paused / Failed / Cancelled`.
  * **Per-Item Isolation & Controls:** Each queue card independently exposes pause, resume, cancel, retry, priority bump, target folder override, and per-item stream selection (exact video codec/resolution + audio track + subtitle embed + SponsorBlock/chapter flags) without blocking sibling items.
  * **Worker Pool & Post-Hooks:** Bounded semaphore worker pool (configurable 1-8 active transfers) streaming structured progress (`bytesDownloaded`, `totalBytes`, `speedBps`, `etaSeconds`, `fragmentIndex`), optional per-item bandwidth ceiling, and chained post-download hooks (auto-mux via FFmpeg, `-14 LUFS` normalize, or one-click "Send to Timeline / Converter").

### 3.4 Windows System Theme

* **Benchmark Sources:** Celluloid (#134), Paint.NET (#104), ShareX (#164), Windows Fluent / WinUI 3 shell conventions.
* **Identified Gap:** `IThemeRegistry` defined custom static themes, but lacked live OS synchronization and native Windows desktop chrome integration.
* **Target Architecture:**
  * **Live OS Theme Tracking:** Listen to `SystemEvents.UserPreferenceChanged`, `WM_SETTINGCHANGE` (`ImmersiveColorSet`), and Windows Registry `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` (`AppsUseLightTheme` and `ColorPrevalence`), plus High-Contrast detection (`SystemParameters.HighContrast`).
  * **Native Window Chrome & Backdrop:** Synchronize Win32 DWM attributes dynamically (`DWMWA_USE_IMMERSIVE_DARK_MODE`, `DWMWA_SYSTEMBACKDROP_TYPE` for Mica/Tabbed/Acrylic on Windows 11 with clean solid-surface fallback on Windows 10) and optionally map Windows Accent Color onto subtle focus rings while keeping grading viewports neutral mid-gray (`#1E1E1E` / `#282828`) so color perception is never skewed.
  * **Zero-Restart Hot-Swap:** Broadcast token updates through `IThemeRegistry` using semantic brush keys (`Surface.Primary`, `Surface.Elevated`, `Text.Primary`, `Accent.Focus`, `Border.Subtle`) so all docked panels, waveforms, and dialogs re-skin instantaneously while guaranteeing WCAG AA contrast (`>= 4.5:1` for text).

### 3.5 Responsive Layout

* **Benchmark Sources:** DaVinci Resolve (#1) adaptive workspace pages, Krita (#97) dockers, Kooha (#168) / Celluloid (#134) libadwaita breakpoints, LumaFusion (#18) mobile layout.
* **Identified Gap:** A fixed multi-pane desktop NLE layout breaks on 1366x768 laptops, 2-in-1 tablets, and Android phones (`minSdk 23` 1080p/720p screens), causing clipped transport bars and unreachable inspector fields.
* **Target Architecture:**
  * **Multi-Breakpoint Adaptive Shell:** Drive layout transitions from viewport width and input modality via `IExperienceModeService`:
    * **Expanded Desktop (`>= 1440px`):** Multi-column docked workspace (Media Bin + Dual Viewer + Timeline/Node Graph + Inspector).
    * **Compact Laptop / Split-Screen (`900px - 1439px`):** Auto-collapse secondary sidebars into icon-rail drawers; prioritize Center Viewport + Timeline/Queue with proportional `GridSplitter` constraints and min-width guards.
    * **Tablet / Mobile (`< 900px`):** Switch to a single-active-pane bottom-navigation or tab-strip shell (Viewer / Timeline / Tools / Queue / Settings), stacked vertical inspectors, and bottom-sheet modal dialogs.
  * **Input-Aware Ergonomics:** Enforce minimum `44x44` DIP (`48dp` on Android) touch targets when pointer type is Touch/Pen, vector-crisp DPI scaling (`100% - 250%`), and persisted per-breakpoint layout profiles so resizing or rotating never corrupts the user's primary desktop arrangement.
