# PSD Studio Pro: Global Top-1000 Software Benchmark & Cross-Platform R&D Synthesis

**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Target Platforms:** Windows 10/11 (x64, ARM64), Ubuntu/Linux, macOS, Android (`minSdk 23+`), and iOS/iPadOS  
**Companion Documents:** [ARCHITECTURE_RND.md](file:///p:/prabhu/projects/git/PSD%20studio%20pro/docs/ARCHITECTURE_RND.md) | [TOP_200_RND.md](file:///p:/prabhu/projects/git/PSD%20studio%20pro/docs/TOP_200_RND.md) | [FUTURE_2050_MEDIA_RND.md](file:///p:/prabhu/projects/git/PSD%20studio%20pro/docs/FUTURE_2050_MEDIA_RND.md)

---

## 1. Scope & Methodology

This document scales the PSD Studio Pro R&D benchmark from the Top-200 baseline to a **1,000-tool cross-platform catalog (#1 - #1000)** spanning both open-source and commercial ecosystems across **Windows**, **Ubuntu/Linux**, **macOS**, **Android**, and **iOS/iPadOS**. It organizes 100 distinct software systems, plugins, engines, and mobile studios in each of 10 domains, provides a full feature-gap comparison matrix, and documents the five implemented cross-platform studio capabilities.

| # | Domain Category | Count | Range | Primary Platform Coverage |
| :--- | :--- | :---: | :--- | :--- |
| 1 | Video NLE (Non-Linear Editors) | 100 | #1 - #100 | Windows, Ubuntu/Linux, macOS, Web |
| 2 | VFX, Compositing & Color Grading | 100 | #101 - #200 | Windows, Ubuntu/Linux, macOS, Web |
| 3 | 2D/3D Animation & Motion Capture (MoCap) | 100 | #201 - #300 | Windows, Ubuntu/Linux, macOS, Web |
| 4 | Spatial Audio, DAW & DSP Mastering | 100 | #301 - #400 | Windows, Ubuntu/Linux, macOS, Mobile SDKs |
| 5 | Image Editors, Vector & RAW Processors | 100 | #401 - #500 | Windows, Ubuntu/Linux, macOS, Web |
| 6 | Media Players & Frame Analyzers | 100 | #501 - #600 | Windows, Ubuntu/Linux, macOS, Embedded |
| 7 | Online Media Downloaders & Stream Rippers | 100 | #601 - #700 | Windows, Ubuntu/Linux, macOS, Self-Hosted |
| 8 | Screen Recorders & Live Capture | 100 | #701 - #800 | Windows, Ubuntu/Linux, macOS, Web |
| 9 | AI Media Generation, Restoration & Upscaling | 100 | #801 - #900 | Windows, Ubuntu/Linux, macOS, Edge/Cloud |
| 10 | Android & iOS Mobile Studios | 100 | #901 - #1000 | Android, iOS / iPadOS |
| | **Total** | **1,000** | **#1 - #1000** | **Windows, Ubuntu/Linux, macOS, Android, iOS** |

---

## 2. Global Top-1000 Benchmark Matrix

### 2.1 Video NLE (Non-Linear Editors) (#1 - #100)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 1 | DaVinci Resolve Studio | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Unified Cut/Edit/Fusion/Fairlight DB, 32-bit float GPU pipeline |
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
| 15 | CyberLink PowerDirector | Commercial | Windows, macOS | Consumer storyboard/timeline hybrid, hardware SVRT smart rendering |
| 16 | Wondershare Filmora | Commercial | Windows, macOS | Preset-driven motion graphics, beat-sync auto-cuts, proxy workflow |
| 17 | CapCut Desktop | Freemium / Commercial | Windows, macOS | Vertical 9:16 social templates, auto-captions, cloud project sync |
| 18 | LumaFusion Desktop | Commercial | macOS | Touch-first multi-track NLE ported to Apple Silicon desktop |
| 19 | VSDC Free Video Editor | Freemium / Commercial | Windows | Non-linear blend modes, sub-pixel transform on modest CPUs |
| 20 | HitFilm | Freemium / Commercial | Windows, macOS | Unified NLE and 3D particle/compositing layer workspace |
| 21 | LosslessCut | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Keyframe-aligned zero-reencode FFmpeg stream remuxing |
| 22 | Avidemux | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Linear cut/filter/encode pipeline for fast stream copy and trim |
| 23 | VirtualDub2 | Open Source (GPLv2) | Windows | Frame-accurate AVI/MKV/MP4 linear filtering, Avisynth host |
| 24 | MAGIX Movie Studio | Commercial | Windows | Storyboard-to-timeline dual mode, INFUSION Engine GPU decode |
| 25 | Corel VideoStudio Pro | Commercial | Windows | Multi-cam editor, motion tracking, instant template overlays |
| 26 | Pinnacle Studio | Commercial | Windows | Track transparency keyframes, 360 video editing, DVD authoring |
| 27 | Apple iMovie | Freeware | macOS | Zero-friction trailer templates, automatic ProRes/H.264 conform |
| 28 | Microsoft Clipchamp | Freemium / Commercial | Windows, Web | WebAssembly/Chromium timeline, stock media bin, TTS voiceover |
| 29 | Movavi Video Editor | Commercial | Windows, macOS | Guided timeline UI, fast stabilization, chroma key presets |
| 30 | Adobe Premiere Elements | Commercial | Windows, macOS | Guided edit workflows, automated smart trim and motion titles |
| 31 | Apple Compressor | Commercial | macOS | Distributed batch transcoding clusters, ProRes/HEVC/IMF droplets |
| 32 | Adobe Media Encoder | Commercial | Windows, macOS | Watch-folder headless queue, LUT burn-in, proxy ingest presets |
| 33 | HandBrake | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | libhb queue manager, NVENC/QSV/VCE presets, chapter/subtitle mux |
| 34 | Shutter Encoder | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Broadcast Java/FFmpeg frontend for ProRes, DNxHR, OP-Atom, trim |
| 35 | VidCoder | Open Source (GPLv2) | Windows | WPF/C# HandBrake engine wrapper with granular queue picker rules |
| 36 | StaxRip | Open Source (GPLv2) | Windows | AviSynth+/VapourSynth GUI frontend for high-efficiency x265/AV1 |
| 37 | Hybrid (Selur) | Freeware | Windows, Ubuntu/Linux, macOS | Deep FFmpeg/VapourSynth/Avisynth parameter matrix for power users |
| 38 | FFmpeg CLI | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS, Android | Universal libavcodec/libavfilter/libavformat transcode engine |
| 39 | LiVES Video Editor | Open Source (GPLv3) | Ubuntu/Linux | Real-time VJ clip mixing plus multitrack non-linear timeline |
| 40 | VidCutter | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Qt/libmpv smart-cut frame-accurate stream splitter and joiner |
| 41 | SolveigMM Video Splitter | Commercial | Windows | Frame-accurate smart rendering only at GOP cut boundaries |
| 42 | Bandicut | Freemium / Commercial | Windows | High-speed lossless cut/join with hardware-accelerated re-encode |
| 43 | Boilsoft Video Splitter | Commercial | Windows, macOS | Direct stream copy segment splitting without transcoding |
| 44 | TMPGEnc Video Mastering Works | Commercial | Windows | Precision MPEG/HEVC mastering, smart cut, timeline filter chain |
| 45 | TMPGEnc Authoring Works | Commercial | Windows | Menu-driven Blu-ray/DVD/AVCHD authoring with chapter editor |
| 46 | Nero Video | Commercial | Windows | 4K consumer timeline editing, disc authoring, theme packs |
| 47 | Roxio Creator NXT | Commercial | Windows | Multi-camera capture, disc burn suite, timeline transitions |
| 48 | VideoPad Video Editor | Freemium / Commercial | Windows, macOS | Lightweight NLE with 50+ built-in transitions and audio mix |
| 49 | Icecream Video Editor | Freemium / Commercial | Windows | Minimalist storyboard sequencer with quick trim, crop, and speed |
| 50 | MiniTool MovieMaker | Freemium / Commercial | Windows | Template-first social video assembly with multi-element titles |
| 51 | EaseUS Video Editor | Commercial | Windows | Beginner multi-track timeline with mosaic, text, and LUT presets |
| 52 | Gilisoft Video Editor | Commercial | Windows | Modular utility hub for split, join, watermark, and crop |
| 53 | BeeCut | Commercial | Windows, macOS | Aspect-preset social editor with speech-to-text subtitles |
| 54 | WeVideo | Commercial | Web (Win/macOS/Linux) | Cloud-rendered collaborative multi-track NLE in browser |
| 55 | Kapwing | Freemium / Commercial | Web (Win/macOS/Linux) | Browser collaborative canvas, smart cut silence, auto-subtitle |
| 56 | VEED.io | Freemium / Commercial | Web (Win/macOS/Linux) | Cloud timeline with eye-contact correction and branded templates |
| 57 | Clipify | Freemium / Commercial | Windows | Low-spec PC video cutter with chroma key and stabilization |
| 58 | Vrew | Freemium / Commercial | Windows, macOS | Text-transcript-driven NLE for silence removal and captions |
| 59 | OpenCut | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Web/desktop open-source timeline inspired by modern social NLEs |
| 60 | ActivePresenter | Freemium / Commercial | Windows, macOS | E-learning timeline NLE with interactive quizzes and SCORM export |
| 61 | Wondershare DemoCreator | Commercial | Windows, macOS | Tutorial-focused NLE with cursor highlights and avatar tracks |
| 62 | Quantel Rio | Commercial | Windows, Ubuntu/Linux | Turnkey 8K HDR finishing, conforming, and DI grading workstation |
| 63 | Blackmagic Media Express | Freeware | Windows, macOS, Ubuntu/Linux | Uncompressed/ProRes SDI/HDMI capture and tape deck batch ingest |
| 64 | Telestream Vantage | Commercial | Windows | Enterprise automated transcode, QC, and IMF packaging workflow |
| 65 | Telestream Episode | Commercial | Windows, macOS | Clustered broadcast encoding with split-and-stitch distribution |
| 66 | Sorenson Squeeze | Commercial | Windows, macOS | Legacy multi-format web/broadcast batch compression workbench |
| 67 | EditShare Flow | Commercial | Windows, Ubuntu/Linux, macOS | Shared-storage PAM with proxy browser editing and rough cuts |
| 68 | EVS IPDirector | Commercial | Windows | Live sports ingest, instant highlight playlisting, and rough-cut NLE |
| 69 | Dalet Galaxy five | Commercial | Windows, Ubuntu/Linux | Newsroom unified MAM and fast-turnaround craft/web editing |
| 70 | Vizrt Viz Story | Commercial | Web / Windows | Browser news NLE with real-time Viz graphics templates |
| 71 | Avid MediaCentral Cloud UX | Commercial | Web (Win/macOS) | Cloud-connected proxy timeline editing synced to Media Composer |
| 72 | Adobe Premiere Rush | Freemium / Commercial | Windows, macOS | Simplified 4-track social NLE with Creative Cloud project sync |
| 73 | Blackmagic Proxy Generator | Freeware | Windows, macOS, Ubuntu/Linux | Watch-folder automatic H.264/H.265/ProRes proxy sidecar builder |
| 74 | AJA Control Room | Freeware | Windows, macOS, Ubuntu/Linux | Cross-platform SDI/HDMI ingest, playback, and HDR metadata monitor |
| 75 | ShotPut Pro | Commercial | Windows, macOS | Checksum-verified multi-destination camera card offload utility |
| 76 | Pomfort Silverstack | Commercial | macOS | On-set checksum offload, metadata QC, CDL grading, and dailies |
| 77 | Hedge OffShoot | Commercial | Windows, macOS | High-speed parallel drive-to-drive camera offload with xxHash |
| 78 | Signiant Kyno | Commercial | Windows, macOS | Zero-import media browser, subclipping, LUT preview, batch rename |
| 79 | Frame.io Camera to Cloud | Commercial | Web / Integrated | Direct camera-to-NLE proxy streaming and frame-accurate review |
| 80 | Sony Catalyst Browse | Freeware | Windows, macOS | XAVC/RAW clip inspection, gyro stabilization, color space preview |
| 81 | Sony Catalyst Prepare | Commercial | Windows, macOS | Storyboard rough-cut prep, S-Log grading, and NLE XML export |
| 82 | RED Cine-X Pro | Freeware | Windows, macOS | R3D REDCODE RAW debayer, IPP2 grading, and trim transcode |
| 83 | ARRI Reference Tool | Freeware | Windows, macOS, Ubuntu/Linux | ARRIRAW/MXF inspection, REVEAL Color Science rendering, frame export |
| 84 | Blackmagic RAW Player | Freeware | Windows, macOS, Ubuntu/Linux | Hardware-accelerated .braw sidecar decode and metadata viewer |
| 85 | Canon XF Utility | Freeware | Windows, macOS | Canon XF-AVC/MXF card backup, clip merge, and metadata editor |
| 86 | Panasonic P2 Viewer Plus | Freeware | Windows, macOS | AVC-Intra/P2 MXF card ingest, metadata logging, and rough cut |
| 87 | XMedia Recode | Freeware | Windows | FFmpeg-based multi-profile remuxer, cropper, and subtitle burner |
| 88 | MKVToolNix | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Matroska muxing, track header editing, chapter/attachment tooling |
| 89 | MP4Box (GPAC) | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS | ISO BMFF muxer, DASH/HLS segmenter, and stream inspector |
| 90 | Bento4 | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | C++ MP4/CMAF/DASH/HLS packager and encryption inspection toolkit |
| 91 | MEncoder | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Classic MPlayer-coupled command-line video transcoder and filter |
| 92 | AviSynth+ | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Frameserver scripting language for lossless frame-accurate processing |
| 93 | VapourSynth | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS | Python-driven multithreaded frameserver with 64-bit/HDR plugins |
| 94 | FastFlix | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | GUI video encoder focused on AV1, HEVC, VP9, and HDR10+ metadata |
| 95 | NotEnoughAV1Encodes | Open Source (MIT) | Windows | Chunked parallel AV1 encoding orchestrator for multi-core CPUs |
| 96 | Av1an | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Scene-split parallel video encoding with target VMAF quality mode |
| 97 | Subtitle Edit | Open Source (GPLv3) | Windows, Ubuntu/Linux | Waveform-synced SRT/ASS/TTML authoring, Whisper ASR, OCR |
| 98 | Aegisub | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Advanced Substation Alpha (ASS) karaoke and vector typesetting |
| 99 | Jubler | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Java cross-platform subtitle editor with MPlayer/FFmpeg preview |
| 100 | MLT Framework (melt) | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS | Open multimedia timeline engine powering Shotcut and Kdenlive |

### 2.2 VFX, Compositing & Color Grading (#101 - #200)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 101 | Foundry Nuke | Commercial | Windows, Ubuntu/Linux, macOS | Deep compositing DAG, multi-channel EXR, Python gizmo scripting |
| 102 | Blackmagic Fusion Studio | Commercial | Windows, Ubuntu/Linux, macOS | GPU-accelerated node graph, 3D camera projection, optical flow |
| 103 | Adobe After Effects | Commercial | Windows, macOS | Layer-based motion graphics, expressions engine, Roto Brush |
| 104 | Natron | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | OpenFX (OFX) host architecture, multi-plane rotoscoping |
| 105 | Autodesk Flame | Commercial | Ubuntu/Linux, macOS | Real-time finishing, Batch node tree, machine-learning matchbox |
| 106 | Boris FX Silhouette | Commercial | Windows, Ubuntu/Linux, macOS | Production rotoscoping, vector paint, matte edge refinement |
| 107 | Boris FX Mocha Pro | Commercial | Windows, Ubuntu/Linux, macOS | Planar tracking, mesh warp stabilization, object removal |
| 108 | FilmLight Baselight | Commercial | Ubuntu/Linux, macOS | Truelight color spaces, Base Grade perceptual grading operators |
| 109 | Assimilate Scratch | Commercial | Windows, macOS | Dailies review, SDI dual-link 12-bit grading, VR360 stitching |
| 110 | SGO Mistika Boutique | Commercial | Windows, macOS | Stereoscopic 3D / VR180 optical flow, finishing conform |
| 111 | Pomfort Livegrade | Commercial | macOS | On-set CDL/3D LUT box control, live SDI look management |
| 112 | ColorFinale | Commercial | macOS | Vector color wheels, ACES/LUT layering for Apple Silicon |
| 113 | Dehancer Pro | Commercial | Windows, Ubuntu/Linux, macOS | Physical film emulsion, halation, gate weave, grain modeling |
| 114 | Maxon Red Giant | Commercial | Windows, macOS | Particular GPU particle physics, optical glow/lens flare kernels |
| 115 | Boris FX Sapphire | Commercial | Windows, Ubuntu/Linux, macOS | High-precision blur/glow/defocus optical shaders, OFX host parity |
| 116 | Gaffer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Node-based lookdev, USD scene inspection, procedural shading |
| 117 | Left Angle Autograph | Commercial | Windows, Ubuntu/Linux, macOS | Responsive motion design instancing, unified 2D/3D composition |
| 118 | Cavalry | Freemium / Commercial | Windows, macOS | Procedural 2D motion graphics, data-driven duplicators |
| 119 | Friction | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | SVG/vector procedural animation, raster shader effects |
| 120 | 3DLUT Creator | Commercial | Windows, macOS | A/B grid color warping, volume-preserving skin-tone masks |
| 121 | Foundry NukeX | Commercial | Windows, Ubuntu/Linux, macOS | 3D camera tracker, CopyCat ML node, Cara VR spherical comp |
| 122 | Foundry Nuke Studio | Commercial | Windows, Ubuntu/Linux, macOS | Multi-track conform timeline coupled to NukeX node compositing |
| 123 | Foundry Katana | Commercial | Windows, Ubuntu/Linux | Rule-based USD look development and multi-renderer lighting |
| 124 | SideFX Copernicus | Commercial | Windows, Ubuntu/Linux, macOS | GPU 2D/3D image processing COPs inside Houdini node graphs |
| 125 | SynthEyes | Commercial | Windows, Ubuntu/Linux, macOS | High-speed 3D camera matchmoving, LiDAR alignment, lens undistort |
| 126 | 3DEqualizer | Commercial | Windows, Ubuntu/Linux, macOS | Feature-film photogrammetry, anamorphic lens distortion solver |
| 127 | PFTrack | Commercial | Windows, Ubuntu/Linux, macOS | Node-based matchmoving, optical motion tracking, geometry build |
| 128 | Boris FX Continuum | Commercial | Windows, macOS | 300+ broadcast transitions, title studio, and image restoration FX |
| 129 | Boris FX Optics | Commercial | Windows, macOS | Photographic optical filters, lens flares, and film stock emulation |
| 130 | Boris FX Particle Illusion | Freemium / Commercial | Windows, macOS | Real-time 3D particle emitter library with force fields |
| 131 | Video Copilot Element 3D | Commercial | Windows, macOS | Real-time OpenGL 3D object/OBJ/C4D renderer inside After Effects |
| 132 | Video Copilot Optical Flares | Commercial | Windows, macOS | Procedural 3D-tracked anamorphic lens flare designer |
| 133 | RE:Vision Effects Twixtor | Commercial | Windows, Ubuntu/Linux, macOS | Optical-flow motion-vector retiming and frame interpolation |
| 134 | RE:Vision Effects RSMB | Commercial | Windows, Ubuntu/Linux, macOS | RealSmart Motion Blur synthesized from per-pixel motion vectors |
| 135 | Neat Video | Commercial | Windows, Ubuntu/Linux, macOS | Temporal-spatial noise profiling and film grain reduction OFX |
| 136 | Red Giant Trapcode Suite | Commercial | Windows, macOS | Particular, Form, Mir, and Tao GPU particle/mesh generators |
| 137 | Red Giant Magic Bullet Looks | Commercial | Windows, macOS | Optical color tool chain with scopes, halation, and skin smooth |
| 138 | Red Giant Universe | Commercial | Windows, macOS | GPU-accelerated VHS, glitch, HUD, and motion graphics presets |
| 139 | Red Giant VFX Suite | Commercial | Windows, macOS | Supercomp light-wrap compositing, Primatte keyer, King Pin tracker |
| 140 | FilmConvert Nitrate | Commercial | Windows, macOS | Camera-profiled film stock emulation with Halation and grain curves |
| 141 | CineMatch | Commercial | Windows, macOS | Sensor-to-sensor camera color matching across LOG profiles |
| 142 | Video Village Lattice | Commercial | macOS | 3D LUT inspection, mathematical transform, and gamut visualizer |
| 143 | Colourlab Ai | Commercial | Windows, macOS | AI-assisted shot matching and film-look color pipeline |
| 144 | Light Illusion ColourSpace | Commercial | Windows | Probes-driven 3D LUT calibration and volumetric gamut profiling |
| 145 | Portrait Displays Calman | Commercial | Windows | Reference monitor hardware 1D/3D LUT calibration automation |
| 146 | DisplayCAL | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | ArgyllCMS-powered ICC/3D LUT display characterization frontend |
| 147 | ArgyllCMS | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Open ICC-compatible color management and spectrophotometer drivers |
| 148 | HCFR Colorimeter | Open Source (GPLv2) | Windows | Open display grayscale, gamma, and CIE gamut calibration analyzer |
| 149 | FilmLight Daylight | Commercial | Ubuntu/Linux, macOS | On-set dailies grading, metadata sync, and Baselight BLG export |
| 150 | Assimilate Live Looks | Commercial | Windows, macOS | Multi-camera live SDI grading with StreamDeck and tangent control |
| 151 | Digital Vision Nucoda | Commercial | Windows, Ubuntu/Linux | Feature DI color grading and DVO film restoration host |
| 152 | Digital Vision DVO Tools | Commercial | Windows, Ubuntu/Linux, macOS | Hardware-accelerated dust, scratch, gate-weave, and grain repair |
| 153 | MTI Film Cortex | Commercial | Windows | Dailies, IMF mastering, dead-pixel fix, and film restoration |
| 154 | Colorfront Transkoder | Commercial | Windows, Ubuntu/Linux | 8K HDR IMF/DCP mastering with Dolby Vision/HDR10+ analysis |
| 155 | Colorfront On-Set Dailies | Commercial | Windows, macOS | Camera raw dailies color grading and encrypted QC deliverables |
| 156 | YoYotta | Commercial | macOS | LTO archiving, checksum verify, and automated dailies transcoding |
| 157 | QTAKE | Commercial | macOS | Multi-camera video assist, live chroma key, and overlay compositing |
| 158 | ACES Central CTL | Open Source (AMPAS) | Windows, Ubuntu/Linux, macOS | Color Transformation Language reference engine for ACES pipelines |
| 159 | OpenColorIO (ocioconvert) | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Standard VFX LUT/colorspace pipeline used across Nuke and Blender |
| 160 | OpenEXR (exrdisplay) | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | High-dynamic-range 16/32-bit float multi-layer image inspection |
| 161 | OpenTimelineIO | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Editorial cut-list interchange format bridging NLE and VFX tools |
| 162 | HitFilm Ignite Pro | Commercial | Windows, macOS | 180+ OFX/Adobe compositing shaders, flares, and keying effects |
| 163 | NewBlueFX TotalFX | Commercial | Windows, macOS | Titler Pro 3D graphics, stabilizer, and broadcast lower-thirds |
| 164 | proDAD Mercalli | Commercial | Windows | 3-axis CMOS rolling-shutter and optical stabilization plugin |
| 165 | proDAD Vitascene | Commercial | Windows | GPU ray/glow transitions and selective tilt-shift optical filters |
| 166 | JangaFX EmberGen | Commercial | Windows, Ubuntu/Linux | Real-time GPU volumetric fire, smoke, and explosion VDB simulation |
| 167 | JangaFX LiquiGen | Commercial | Windows, Ubuntu/Linux | Real-time sparse flip/mesh GPU fluid simulation and meshing |
| 168 | JangaFX GeoGen | Commercial | Windows, Ubuntu/Linux | Node-based GPU terrain and planet generator exporting heightmaps |
| 169 | Axiom Solver | Commercial | Windows, Ubuntu/Linux, macOS | GPU-accelerated sparse pyro/smoke solver native to SideFX Houdini |
| 170 | Thinkbox Krakatoa | Commercial | Windows, Ubuntu/Linux | Volumetric multi-million particle renderer for Maya and 3ds Max |
| 171 | Sitni Sati FumeFX | Commercial | Windows, Ubuntu/Linux | Production gaseous fluid dynamics and GPU viewport voxel shader |
| 172 | Chaos Phoenix | Commercial | Windows, Ubuntu/Linux | Grid-based fire, smoke, ocean foam, and splash simulator |
| 173 | Next Limit RealFlow | Commercial | Windows, Ubuntu/Linux, macOS | Dyverso GPU particle-based liquid and granular material solver |
| 174 | Thinkbox Frost | Commercial | Windows, Ubuntu/Linux | Fast particle-to-mesh surfacing for fluids, snow, and blobs |
| 175 | tyFlow | Commercial | Windows | Multithreaded CUDA particle, cloth, fracture, and crowd simulator |
| 176 | Cebas thinkingParticles | Commercial | Windows | Rule-based procedural physics and destruction particle engine |
| 177 | KeenTools GeoTracker | Commercial | Windows, Ubuntu/Linux, macOS | Model-based 3D object and camera tracking in Nuke and Blender |
| 178 | KeenTools FaceTracker | Commercial | Windows, Ubuntu/Linux, macOS | Automated 3D facial topology tracking and FACS blendshape export |
| 179 | Lockdown (aescripts) | Commercial | Windows, macOS | Warping mesh tracker for painting/attaching VFX onto deforming skin |
| 180 | Superluminal Stardust | Commercial | Windows, macOS | Modular 3D particle and procedural OBJ system for After Effects |
| 181 | Rowbyte Plexus | Commercial | Windows, macOS | Generative geometric node-mesh and triangulation particle engine |
| 182 | Plugin Everything Deep Glow | Commercial | Windows, macOS | Physically accurate inverse-square falloff linear-space glow shader |
| 183 | Battle Axe Rubberhose | Commercial | Windows, macOS | Procedural bendy-limb 2D character rigging inside After Effects |
| 184 | Battle Axe Overlord | Commercial | Windows, macOS | Live bi-directional vector shape bridge from Illustrator to AE |
| 185 | Duik Angela | Open Source (GPLv3) | Windows, macOS | Comprehensive IK/FK rigging, autorig, and spring physics for AE |
| 186 | Motion Boutique Newton | Commercial | Windows, macOS | 2D rigid-body physics engine driving After Effects layer keyframes |
| 187 | Lottie / Bodymovin | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android, iOS | JSON vector animation export and cross-platform hardware playback |
| 188 | Shadertoy | Freemium / Web | Web (Win/macOS/Linux) | Live GLSL fragment shader authoring and procedural VFX playground |
| 189 | TouchDesigner | Freemium / Commercial | Windows, macOS | Node-based real-time GLSL, OSC, DMX, and interactive projection VFX |
| 190 | Notch Builder | Commercial | Windows | Real-time GPU volumetric VFX, raytracing, and live concert visuals |
| 191 | Disguise Designer | Commercial | Windows | LED volume virtual production media server and pre-vis workflow |
| 192 | Resolume Arena | Commercial | Windows, macOS | Multi-projector projection mapping, SMPTE sync, and live shader FX |
| 193 | MadMapper | Commercial | Windows, macOS | Spatial video mapping, LED pixel control, and laser projection |
| 194 | HeavyM | Commercial | Windows, macOS | Interactive geometric projection mapping with audio reactivity |
| 195 | Vuo | Commercial | macOS | Visual node programming for Metal shaders, Syphon, and DMX visuals |
| 196 | Cables.gl | Open Source / Web | Web (Win/macOS/Linux) | Visual WebGL/WebGPU node environment for generative shaders |
| 197 | GLSL Hacker / GeeXLab | Freeware | Windows, Ubuntu/Linux, macOS | Cross-platform OpenGL/Vulkan live shader prototyping sandbox |
| 198 | Natron OpenFX Plugins (Arena) | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | OpenFX community color, blur, keyer, and distort shader suite |
| 199 | Resolve Studio Neural Magic Mask | Commercial | Windows, Ubuntu/Linux, macOS | Object/person neural matte tracking integrated in Color/Fusion |
| 200 | OpenFX SDK (openeffects.org) | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Cross-host C API standardizing VFX plugins across NLEs and nodes |

### 2.3 2D/3D Animation & Motion Capture (MoCap) (#201 - #300)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 201 | Blender | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Grease Pencil 2D-in-3D, Cycles/EEVEE, Geometry Nodes, Rigify |
| 202 | Autodesk Maya | Commercial | Windows, Ubuntu/Linux, macOS | Parallel rig evaluation, Bifrost procedural FX, USD stage |
| 203 | Autodesk 3ds Max | Commercial | Windows | Modifier stack architecture, Biped/CAT character animation |
| 204 | Maxon Cinema 4D | Commercial | Windows, Ubuntu/Linux, macOS | MoGraph effector pipeline, XPresso rigging, Redshift integration |
| 205 | SideFX Houdini | Commercial | Windows, Ubuntu/Linux, macOS | Procedural SOP/DOP/LOP/COP architecture, KineFX rigging |
| 206 | Maxon ZBrush | Commercial | Windows, macOS | 2.5D pixol high-poly sculpting, ZRemesher, DynaMesh |
| 207 | Foundry Modo | Commercial | Windows, Ubuntu/Linux, macOS | Direct/procedural mesh-ops, falloff-driven deformation |
| 208 | Unreal Engine (Sequencer) | Commercial / Source-Available | Windows, Ubuntu/Linux, macOS | Real-time Lumen/Nanite viewport, Control Rig, LiveLink MoCap |
| 209 | Unity (Cinemachine) | Commercial | Windows, Ubuntu/Linux, macOS | Virtual camera blending, Timeline track binding, Mecanim IK |
| 210 | Toon Boom Harmony | Commercial | Windows, macOS | Hybrid vector/bitmap cel pipeline, node-based deformer rigs |
| 211 | Moho Pro | Commercial | Windows, macOS | Smart Bones 2D rigging, Vitruvian Bones, pin-point mesh warp |
| 212 | TVPaint Animation | Commercial | Windows, Ubuntu/Linux, macOS | Paperless bitmap cel animation, traditional exposure sheet (X-sheet) |
| 213 | OpenToonz | Open Source (Modified BSD) | Windows, Ubuntu/Linux, macOS | Studio Ghibli scan-and-paint pipeline, plastic mesh rigging |
| 214 | Tahoma2D | Open Source (Modified BSD) | Windows, Ubuntu/Linux, macOS | Streamlined stop-motion and 2D cel animation UI over OpenToonz |
| 215 | Synfig Studio | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Vector tweening, skeleton distortion, parameter converters |
| 216 | Pencil2D | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Lightweight raster/vector onion-skin flipping, minimal RAM |
| 217 | Spine | Commercial | Windows, Ubuntu/Linux, macOS | Skeletal 2D mesh skinning, runtime JSON/binary atlas export |
| 218 | Live2D Cubism | Freemium / Commercial | Windows, macOS | Parameterized 2.5D facial/physics deformation for VTubing |
| 219 | Rive | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | State-machine interactive vector animation, compact runtime |
| 220 | Reallusion iClone | Commercial | Windows | Real-time puppeteering, AccuLips phoneme sync, Motion LIVE |
| 221 | Marvelous Designer | Commercial | Windows, macOS | Physically based cloth pattern simulation, XPBD solver |
| 222 | Rokoko Studio | Freemium / Commercial | Windows, macOS | IMU suit and video MoCap cleanup, foot-lock filtering, FBX/BVH |
| 223 | Xsens MVN Analyze | Commercial | Windows | Magnetic-immune inertial MoCap reconstruction, biomechanical solve |
| 224 | OptiTrack Motive | Commercial | Windows | Sub-millimeter optical rigid-body and skeleton marker solving |
| 225 | Autodesk MotionBuilder | Commercial | Windows, Ubuntu/Linux | Real-time character retargeting, story mode, optical MoCap edit |
| 226 | Vicon Shogun | Commercial | Windows, Ubuntu/Linux | Real-time optical performance capture, auto-skeleton calibration |
| 227 | Vicon Nexus | Commercial | Windows | Biomechanical optical capture, EMG/force-plate sync, C3D export |
| 228 | Qualisys Track Manager (QTM) | Commercial | Windows | 2D/3D/6DOF marker tracking, underwater and aerial MoCap |
| 229 | PhaseSpace Recap2 | Commercial | Windows, Ubuntu/Linux | Active LED modulated optical MoCap with 960Hz sub-ms latency |
| 230 | Captury Live | Commercial | Ubuntu/Linux, Windows | Markerless multi-camera visual hull skeleton and finger tracking |
| 231 | DeepMotion Animate 3D | Freemium / Commercial | Web (Cross-Platform) | Single-camera AI video-to-FBX/BVH skeletal MoCap extraction |
| 232 | Move.ai | Commercial | Web / iOS / Studio | Markerless multi-view AI human motion extraction for Unreal/Maya |
| 233 | Plask | Freemium / Commercial | Web (Cross-Platform) | Browser AI MoCap extraction paired with web keyframe pose editor |
| 234 | Radical Motion | Freemium / Commercial | Web (Cross-Platform) | Cloud monocular 3D full-body pose inference streaming to Blender |
| 235 | Cascadeur | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Physics-assisted character posing, center-of-mass ballistic arcs |
| 236 | Dragonframe | Commercial | Windows, Ubuntu/Linux, macOS | Feature stop-motion DSLR live-view, DMX lighting, motion-control |
| 237 | Stop Motion Studio Pro | Commercial | Windows, macOS | Frame grabber with onion skinning, rotoscoping, and green screen |
| 238 | Krita Animation | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Integrated raster frame timeline, onion skin, and transform curves |
| 239 | Wick Editor | Open Source (GPLv3) | Web / Windows / macOS | Open-source interactive 2D Flash-inspired frame and code animator |
| 240 | TupiTube Desk | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Educational 2D vector tweening and lip-sync animation workspace |
| 241 | CACANi | Commercial | Windows | Automated 2D in-betweening and auto-painting for cel workflows |
| 242 | Clip Studio Paint EX | Commercial | Windows, macOS | Multi-frame cel animation folders, camera paths, audio scrub |
| 243 | Toon Boom Storyboard Pro | Commercial | Windows, macOS | 2D/3D animatic boarding with camera pans and NLE XML export |
| 244 | Wonder Unit Storyboarder | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Shot-generator 3D mannequin staging and quick board sketching |
| 245 | Quill by Smoothstep | Commercial | Windows (VR) | VR 6DOF volumetric hand-painted animation exported via Alembic/USD |
| 246 | Adobe Character Animator | Commercial | Windows, macOS | Webcam-driven live 2D puppet lip-sync, eye gaze, and physics |
| 247 | Adobe Animate | Commercial | Windows, macOS | Vector symbol timeline, HTML5 Canvas/WebGL, SWF, and video export |
| 248 | Reallusion Cartoon Animator | Commercial | Windows, macOS | 2D bone rigging, PSD layer import, and 3D-to-2D motion apply |
| 249 | Reallusion Character Creator | Commercial | Windows | Parametric 3D digital human authoring, SkinGen, and GoZ bridge |
| 250 | DAZ Studio | Freeware | Windows, macOS | Genesis figure morphing, Iray PBR rendering, and FBX/USD bridges |
| 251 | Poser | Commercial | Windows, macOS | Classic 3D figure posing, SuperFly path-tracing, and walk designer |
| 252 | MakeHuman | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Parametric open-source 3D humanoid mesh and skeleton generator |
| 253 | MPFB2 | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | MakeHuman Plugin for Blender 2 integrating procedural anatomy |
| 254 | Mixamo | Freeware (Web) | Web (Cross-Platform) | Automated humanoid auto-rigger and retargetable MoCap library |
| 255 | AccuRIG | Freeware | Windows | Automatic 3D character bipedal skeleton placement and finger rig |
| 256 | Akeytsu | Commercial | Windows | Animator-centric spinner rigging and non-intrusive pose controls |
| 257 | mGear Framework | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Modular open-source rigging and facial FACS framework for Maya |
| 258 | Faceware Studio | Commercial | Windows, macOS | Real-time head-mounted camera facial motion tracking and retarget |
| 259 | Dynamixyz Performer | Commercial | Windows, Ubuntu/Linux | High-precision markerless HMC facial capture and solver |
| 260 | Cubic Motion Persona | Commercial | Windows | Real-time studio-grade facial animation solver for Unreal Engine |
| 261 | VSeeFace | Freeware | Windows | Low-CPU VRM avatar facial/hand tracking using OpenSeeFace |
| 262 | Warudo | Freemium / Commercial | Windows | Node-based 3D VTubing studio with VMC, iPhone ARKit, and props |
| 263 | VTube Studio | Freemium / Commercial | Windows, macOS | Live2D VTuber controller with webcam/iOS ARKit face tracking |
| 264 | Animaze | Freemium / Commercial | Windows | Real-time 2D/3D avatar puppeteering for OBS and streaming |
| 265 | LightWave 3D | Commercial | Windows, macOS | Separate Modeler/Layout architecture, VPR, and fiber/volumetrics |
| 266 | Strata Design 3D | Commercial | Windows, macOS | Hybrid CAD/spline/polygon modeling and packaging render studio |
| 267 | Cheetah3D | Commercial | macOS | Native lightweight macOS 3D modeling, UV, rigging, and Falcon render |
| 268 | Wings 3D | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Pure subdivision polygon modeler with context-sensitive menuing |
| 269 | Dust3D | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Node-sphere rapid 3D character modeling with auto-rig and UV |
| 270 | Blockbench | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Low-poly box modeling, pixel-art UV painting, and keyframe anim |
| 271 | MagicaVoxel | Freeware | Windows, macOS | GPU path-traced voxel editor with sparse volumetric rendering |
| 272 | ArmorPaint | Open Source (zlib) | Windows, Ubuntu/Linux, macOS | Node-based GPU 3D PBR texture painting with low VRAM footprint |
| 273 | Adobe Substance 3D Painter | Commercial | Windows, macOS, Ubuntu/Linux | UDIM 3D PBR brushwork, smart materials, and bakers |
| 274 | Adobe Substance 3D Designer | Commercial | Windows, macOS, Ubuntu/Linux | Procedural node-graph material authoring exporting SBSAR |
| 275 | Adobe Substance 3D Modeler | Commercial | Windows | Desktop + VR signed-distance-field (SDF) clay sculpting |
| 276 | Adobe Substance 3D Sampler | Commercial | Windows, macOS | Photo-to-PBR material photogrammetry and image-to-3D AI |
| 277 | Foundry Mari | Commercial | Windows, Ubuntu/Linux, macOS | Feature-film multi-hundred UDIM 32-bit texture painting |
| 278 | Marmoset Toolbag | Commercial | Windows, macOS | Real-time raytraced lookdev, fast GPU texture baking, turntable |
| 279 | Quixel Mixer | Freeware | Windows, macOS | Height-blended Megascans PBR surface authoring |
| 280 | Instant Meshes | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Field-aligned interactive quad-dominant auto-retopology |
| 281 | Quad Remesher | Commercial | Windows, Ubuntu/Linux, macOS | Automated clean edge-loop quad retopology plugin across DCCs |
| 282 | MeshLab | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | 3D triangular mesh processing, Poisson surface recon, decimation |
| 283 | CloudCompare | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | 3D point-cloud and LiDAR registration, ICP alignment, scalar fields |
| 284 | Plasticity | Commercial | Windows, Ubuntu/Linux, macOS | Artist-friendly NURBS/Parasolid hard-surface concept modeling |
| 285 | Moment of Inspiration (MoI3D) | Commercial | Windows, macOS | Clean NURBS-to-n-gon mesh export favored for sub-d/hard surface |
| 286 | McNeel Rhino 3D | Commercial | Windows, macOS | Precision NURBS modeling, SubD, and Grasshopper visual scripting |
| 287 | Trimble SketchUp Pro | Commercial | Windows, macOS | Push/pull architectural pre-vis modeling and LayOut drafting |
| 288 | Godot Engine (AnimationTree) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | State-machine blend spaces, 2D/3D IK, and glTF2 scene playback |
| 289 | Open 3D Engine (O3DE) | Open Source (Apache-2.0) | Windows, Ubuntu/Linux | EMotion FX node animation, Atom PBR renderer, Gem modularity |
| 290 | Peregrine Labs Yeti | Commercial | Windows, Ubuntu/Linux | Procedural node-based fur, hair, and feather grooming for Maya |
| 291 | Ephere Ornatrix | Commercial | Windows, Ubuntu/Linux, macOS | Operator-stack hair/fur grooming and dynamics for Maya/Max/C4D |
| 292 | Golaem Crowd | Commercial | Windows, Ubuntu/Linux | Behavior-tree crowd simulation and layout caching in USD/Maya |
| 293 | Massive Software | Commercial | Windows, Ubuntu/Linux | Fuzzy-logic AI autonomous agents for stadium and battle crowds |
| 294 | World Machine | Commercial | Windows | Procedural node-graph terrain erosion and tiled heightfield export |
| 295 | QuadSpinner Gaea | Freemium / Commercial | Windows | Physically simulated geological terrain authoring and color maps |
| 296 | SpeedTree | Commercial | Windows, Ubuntu/Linux, macOS | Procedural botanical modeling, wind vertex animation, and LODs |
| 297 | CLO 3D | Commercial | Windows, macOS | Apparel pattern CAD and real-time garment draping simulation |
| 298 | Kinetix | Freemium / Commercial | Web (Cross-Platform) | No-code AI video-to-3D emote extraction for game engines |
| 299 | OpenPose | Open Source (Academic/Commercial) | Windows, Ubuntu/Linux | Real-time multi-person 2D body/hand/face keypoint estimation |
| 300 | MediaPipe Pose | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS, Android, iOS | Lightweight on-device 33-landmark 3D pose and hand tracking |

### 2.4 Spatial Audio, DAW & DSP Mastering (#301 - #400)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 301 | Avid Pro Tools | Commercial | Windows, macOS | Industry ADR punch-in, HDX low-latency DSP, Dolby Atmos bus |
| 302 | Steinberg Nuendo | Commercial | Windows, macOS | ADM BWF native authoring, Game Audio Connect, ADR Taker |
| 303 | Steinberg Cubase | Commercial | Windows, macOS | VariAudio pitch editing, Control Room cue mix, Chord Track |
| 304 | Cockos REAPER | Commercial | Windows, Ubuntu/Linux, macOS | 64-bit internal summing, JSFX scripting, <100MB portable install |
| 305 | Ableton Live | Commercial | Windows, macOS | Session clip launching, elastique warp engine, Max for Live |
| 306 | Apple Logic Pro | Commercial | macOS | Native spatial Atmos panner, Stem Splitter, Flex Time/Pitch |
| 307 | Image-Line FL Studio | Commercial | Windows, macOS | Pattern/playlist decoupling, Patcher modular DSP routing |
| 308 | PreSonus Studio One | Commercial | Windows, Ubuntu/Linux, macOS | Integrated Project mastering page, DDP/LUFS target export |
| 309 | Bitwig Studio | Commercial | Windows, Ubuntu/Linux, macOS | Sandbox plugin hosting, The Grid modular DSP, Linux native |
| 310 | Ardour | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | JACK/PipeWire routing, non-destructive multi-track recording |
| 311 | Audacity | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Spectral selection edit, Nyquist macros, fast waveform editor |
| 312 | LMMS | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Beat+Bassline sequencer, built-in ZynAddSubFX synthesis |
| 313 | Adobe Audition | Commercial | Windows, macOS | Spectral Frequency Display healing brush, loudness radar |
| 314 | MAGIX Sound Forge Pro | Commercial | Windows | 64-bit/768kHz wave editor, batch normalization, ASIO precision |
| 315 | Steinberg WaveLab Pro | Commercial | Windows, macOS | Audio Montage mastering, error correction, multi-format batch |
| 316 | iZotope RX | Commercial | Windows, macOS | Spectral De-noise, Dialogue Isolate, Music Rebalance AI DSP |
| 317 | iZotope Ozone | Commercial | Windows, macOS | Master Assistant, IRC IV true-peak limiter, tonal balance target |
| 318 | Dolby Atmos Renderer | Commercial | Windows, macOS | 128-channel 7.1.4/9.1.6 bed+object spatial rendering and ADM |
| 319 | DearVR PRO | Commercial | Windows, macOS | 3D binaural HRTF room acoustics, early reflections modeling |
| 320 | IEM Plugin Suite | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Higher-Order Ambisonics (HOA) up to 7th order, binaural decoder |
| 321 | FabFilter Pro-Q 3 | Commercial | Windows, macOS | Zero-latency/linear-phase dynamic EQ, spectrum collision analyzer |
| 322 | Equalizer APO | Open Source (GPLv2) | Windows | System-wide APO low-latency parametric/convolution DSP |
| 323 | JamesDSP | Open Source (GPLv3) | Ubuntu/Linux, Android | Real-time PipeWire/Android convolver, dynamic bass, crossfeed |
| 324 | Reason Studios Reason | Commercial | Windows, macOS | Virtual rack CV/gate patch cabling and SSL-modeled mixer |
| 325 | Cakewalk by BandLab | Freeware | Windows | 64-bit mix engine, ProChannel strip, ARA2 integration |
| 326 | Harrison Mixbus | Commercial | Windows, Ubuntu/Linux, macOS | Analog-modeled console summing built atop Ardour core |
| 327 | Tracktion Waveform | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Single-screen dynamic UI, macro parameter automation, Racks |
| 328 | Renoise | Commercial | Windows, Ubuntu/Linux, macOS | Sample-accurate hex tracker sequencer with Redux sampler |
| 329 | SunVox | Freeware / Commercial | Windows, Ubuntu/Linux, macOS, Android, iOS | Lightweight modular tracker running identically on desktop and mobile |
| 330 | Zrythm | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Modern chord-track and LV2/VST3 automation-lane Linux DAW |
| 331 | Rosegarden | Open Source (GPLv2) | Ubuntu/Linux | MIDI notation score editor paired with ALSA/JACK audio tracks |
| 332 | MusE | Open Source (GPLv2) | Ubuntu/Linux | MIDI/Audio sequencer supporting DSSI, LV2, and LinuxVST plugins |
| 333 | Qtractor | Open Source (GPLv2) | Ubuntu/Linux | Qt-based lightweight ALSA/JACK non-destructive audio/MIDI DAW |
| 334 | Tenacity | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Community fork of Audacity focused on zero-telemetry DSP edit |
| 335 | Ocenaudio | Freeware | Windows, Ubuntu/Linux, macOS | Real-time VST preview with low-RAM virtual memory large-file edit |
| 336 | GoldWave | Commercial | Windows | Expression evaluator waveform synthesis and batch macro processing |
| 337 | Acon Digital Acoustica | Commercial | Windows, macOS | Spectral remix stem editing, dialogue de-reverb, and CD/DDP |
| 338 | Wavosaur | Freeware | Windows | Portable single-EXE wave editor with ASIO and VST rack chaining |
| 339 | FabFilter Pro-L 2 | Commercial | Windows, macOS | True-peak ITU-R BS.1770 mastering limiter with 8 algorithms |
| 340 | FabFilter Pro-C 2 | Commercial | Windows, macOS | Program-dependent lookahead mastering compressor with sidechain EQ |
| 341 | FabFilter Pro-R 2 | Commercial | Windows, macOS | Atmos/surround-capable algorithmic space reverb with decay EQ |
| 342 | FabFilter Saturn 2 | Commercial | Windows, macOS | Multiband saturation/distortion with per-band envelope followers |
| 343 | FabFilter Timeless 3 | Commercial | Windows, macOS | Dual tape-delay with modulation matrix and diffusion feedback |
| 344 | Waves Clarity Vx | Commercial | Windows, macOS | Neural-network real-time vocal noise separation plugin |
| 345 | Waves L2 Ultramaximizer | Commercial | Windows, macOS | Classic brickwall lookahead limiter with IDR dithering |
| 346 | Waves SSL E-Channel | Commercial | Windows, macOS | Emulated 4000-series console dynamics and 4-band EQ |
| 347 | Universal Audio LUNA | Freeware / Commercial | Windows, macOS | Tape/console summing DAW with native UAD/ARM/x64 recording |
| 348 | Native Instruments Kontakt | Freemium / Commercial | Windows, macOS | Industry-standard scripted sample engine and KSP library host |
| 349 | Native Instruments Reaktor | Commercial | Windows, macOS | Modular DSP playground for custom synths, ensembles, and FX |
| 350 | Native Instruments Massive X | Commercial | Windows, macOS | Dual-wavetable oscillator synthesizer with modular routing |
| 351 | Xfer Serum | Commercial | Windows, macOS | High-precision wavetable synth with custom harmonic FFT editor |
| 352 | Vital Synth | Freemium / Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Spectral warping wavetable synthesizer with 60fps GPU UI |
| 353 | Surge XT | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Hybrid subtractive/FM/wavetable open synth with MPE support |
| 354 | Dexed | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Cross-platform DX7 6-operator FM synthesizer and SysEx librarian |
| 355 | Odin 2 | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | 24-voice polyphonic analog/wavetable/chiptune hybrid synth |
| 356 | Carla Plugin Host | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Universal JACK/LV2/VST2/VST3/AU/SF2/SFZ rack host and bridge |
| 357 | Bespoke Synth | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Live-patching modular canvas DAW with Python scripting node |
| 358 | VCV Rack | Freemium / Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Eurorack modular synthesizer simulator with 3,000+ community modules |
| 359 | Cardinal | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Self-contained open-source VCV Rack audio plugin (VST3/LV2/CLAP) |
| 360 | Pure Data (Pd) | Open Source (BSD) | Windows, Ubuntu/Linux, macOS, Android, iOS | Visual dataflow audio programming language embeddable via libpd |
| 361 | SuperCollider | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Real-time audio synthesis server (scsynth) + sclang live coding |
| 362 | Cycling '74 Max/MSP | Commercial | Windows, macOS | Visual audio/MIDI/video patching environment powering Max for Live |
| 363 | Csound | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS, Android, iOS | 600+ unit-generator audio DSP compiler and runtime library |
| 364 | Faust | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS | Functional DSP language compiling to C++, Rust, WASM, VST3, Android |
| 365 | JUCE Framework | Dual (GPLv3 / Commercial) | Windows, Ubuntu/Linux, macOS, Android, iOS | De-facto C++ cross-platform audio plugin and DAW UI framework |
| 366 | Cycling '74 RNBO | Commercial | Windows, macOS | Compiles Max patches directly into standalone C++, VST3, and WASM |
| 367 | iZotope Neutron | Commercial | Windows, macOS | Unmasking dynamic EQ and multi-module AI mixing assistant |
| 368 | iZotope Nectar | Commercial | Windows, macOS | Vocal chain assistant with pitch, harmony, and breath control |
| 369 | Sonarworks SoundID Reference | Commercial | Windows, macOS | Headphone/speaker room acoustic calibration DSP and APO bridge |
| 370 | Dirac Live | Commercial | Windows, macOS | Mixed-phase impulse-response room correction across stereo/Atmos |
| 371 | Waves Nx | Commercial | Windows, macOS | Head-tracked binaural studio control room emulation on headphones |
| 372 | SPARTA Ambisonics | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Spatial Audio Real-Time Applications suite built on SAF C library |
| 373 | Ambix | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Higher-order Ambisonic rotator, converter, and binaural decoder |
| 374 | Flux SPAT Revolution | Commercial | Windows, macOS | IRCAM-derived object-based 3D immersive audio spatializer |
| 375 | Sonnox Oxford Inflator | Commercial | Windows, macOS | Perceptual loudness enhancer adding harmonic density without clipping |
| 376 | Softube Weiss DS1-MK3 | Commercial | Windows, macOS | Code-ported digital mastering compressor/limiter/de-esser |
| 377 | Tokyo Dawn TDR Nova | Freemium / Commercial | Windows, macOS | Parallel dynamic equalizer combining parametric EQ with multiband comp |
| 378 | Tokyo Dawn TDR Kotelnikov | Freemium / Commercial | Windows, macOS | Wideband mastering dynamics processor with delta-preview |
| 379 | Youlean Loudness Meter | Freemium / Commercial | Windows, macOS | ITU-R BS.1770-4 / EBU R128 integrated LUFS and true-peak analyzer |
| 380 | Voxengo SPAN | Freeware | Windows, macOS | Real-time FFT spectrum analyzer with K-system metering and correlation |
| 381 | MeldaProduction MAnalyzer | Freemium / Commercial | Windows, macOS | Sonogram, super-resolution FFT, and loudness meter |
| 382 | Valhalla VintageVerb | Commercial | Windows, macOS | Low-CPU algorithmic concert/plate/hall reverb inspired by 1970s-80s |
| 383 | Valhalla Supermassive | Freeware | Windows, macOS | Feedback delay network creating massive modulated ambient spaces |
| 384 | Soundtoys Decapitator | Commercial | Windows, macOS | 5-model analog saturation hardware emulator with punish/tone |
| 385 | Soundtoys EchoBoy | Commercial | Windows, macOS | 30-style analog/tape/BBD echo processor with groove swing |
| 386 | Eventide Blackhole | Commercial | Windows, macOS | Surreal gravity-reversing modulated ambient reverb |
| 387 | Eventide SplitEQ | Commercial | Windows, macOS | Structural split separating transient and tonal audio into 8 bands |
| 388 | Celemony Melodyne | Commercial | Windows, macOS | DNA polyphonic pitch, timing, formant, and vibrato surgical editing |
| 389 | Antares Auto-Tune Pro | Commercial | Windows, macOS | Zero-latency pitch correction with throat modeling and graph mode |
| 390 | Synchro Arts VocAlign | Commercial | Windows, macOS | Automated ADR and vocal double timing/pitch alignment via ARA2 |
| 391 | LiquidSonics Seventh Heaven | Commercial | Windows, macOS | Fusion-IR multi-sampled Bricasti M7 acoustic space reverb |
| 392 | Exponential Audio Stratus 3D | Commercial | Windows, macOS | Up to 24-channel surround/Atmos algorithmic reverb engine |
| 393 | Nugen Audio Halo Upmix | Commercial | Windows, macOS | Phase-coherent stereo-to-7.1.2/Atmos neural upmixing |
| 394 | Nugen Audio VisLM | Commercial | Windows, macOS | Broadcast EBU R128 / ATSC A/85 loudness logger with ReGain |
| 395 | Dolby Media Meter | Commercial | Windows, macOS | Reference speech-gated Dialogue Intelligence loudness verification |
| 396 | JACK Audio Connection Kit | Open Source (GPL/LGPL) | Windows, Ubuntu/Linux, macOS | Deterministic low-latency inter-application audio/MIDI routing |
| 397 | PipeWire (qpwgraph) | Open Source (MIT) | Ubuntu/Linux | Modern Linux unified audio/video graph replacing JACK and PulseAudio |
| 398 | Voicemeeter Potato | Donationware | Windows | Virtual ASIO/WDM/KS audio mixer routing desktop apps and mics |
| 399 | CLAP Audio Plugin Standard | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Modern thread-safe polyphonic modulation audio plugin ABI |
| 400 | NAudio | Open Source (MIT) | Windows | .NET audio playback, WASAPI/ASIO capture, and WAV/MP3 DSP library |

### 2.5 Image Editors, Vector & RAW Processors (#401 - #500)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 401 | Adobe Photoshop | Commercial | Windows, macOS | Non-destructive adjustment layers, Smart Objects, Camera Raw |
| 402 | Adobe Lightroom Classic | Commercial | Windows, macOS | Catalog SQLite preview cache, parametric RAW develop history |
| 403 | Affinity Photo | Commercial | Windows, macOS | Live filter layers, 32-bit EXR compositing, zero-lag pan/zoom |
| 404 | GIMP | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | GEGL 32-bit float graph backend, Script-Fu/Python-Fu automation |
| 405 | Krita | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS, Android | Tile-based canvas cache, wrap-around mode, OpenColorIO painting |
| 406 | Darktable | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Scene-referred OpenCL RAW pipeline, filmic RGB tone mapping |
| 407 | RawTherapee | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | AMaZE/RCD demosaicing, Lab/CIECAM02 precision color tools |
| 408 | Capture One Pro | Commercial | Windows, macOS | Tethered shooting, custom camera ICC profiles, speed-edit keys |
| 409 | DxO PhotoLab | Commercial | Windows, macOS | Optical lens module corrections, DeepPRIME RAW denoising |
| 410 | Pixelmator Pro | Commercial | macOS | CoreML auto-enhance, Metal-accelerated vector and raster layers |
| 411 | Corel PHOTO-PAINT | Commercial | Windows, macOS | Color-managed print/CMYK workflows, object cutout lab |
| 412 | Paint.NET | Freemium / Commercial | Windows | Low-footprint Direct2D raster layers, C# plugin ecosystem |
| 413 | Clip Studio Paint | Commercial | Windows, macOS | Vector line stabilization, multi-page comic layout, 3D pose refs |
| 414 | Inkscape | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | W3C SVG DOM editor, path boolean/offset engine, CLI batch export |
| 415 | ImageMagick | Open Source (ImageMagick) | Windows, Ubuntu/Linux, macOS, Android | Universal 200+ format CLI pipeline, ICC/EXIF/morphology ops |
| 416 | GraphicsMagick | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | OpenMP multi-threaded batch image scaling and conversion |
| 417 | IrfanView | Freeware / Commercial | Windows | Sub-second thumbnail/image decode, lossless JPEG crop, batch rename |
| 418 | XnConvert | Freeware / Commercial | Windows, Ubuntu/Linux, macOS | Action-chain batch image converter (500+ formats), metadata rules |
| 419 | FastStone Image Viewer | Freeware / Commercial | Windows | Side-by-side 4-up image comparison, fast Lanczos batch resize |
| 420 | libvips | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS, Android | Demand-driven streaming pipeline (minimal RAM on 100MP+ images) |
| 421 | Caesium Image Compressor | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Visual side-by-side JPEG/PNG/WebP compression ratio preview |
| 422 | Squoosh | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS, Android | WebAssembly AVIF/WebP/MozJPEG/OxiPNG dual-slider diff viewer |
| 423 | digiKam | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Large-library DAM, similarity search, DNG/XMP sidecar writer |
| 424 | Adobe Illustrator | Commercial | Windows, macOS | Precision Bezier vector illustration, live gradients, SVG/PDF export |
| 425 | Affinity Designer | Commercial | Windows, macOS | Instant vector/pixel persona switch with 1,000,000% zoom smoothness |
| 426 | CorelDRAW | Commercial | Windows, macOS | Technical illustration, multi-page vector layout, sign/print RIP |
| 427 | Linearity Curve | Freemium / Commercial | macOS | Auto-trace bitmap-to-vector engine with responsive UI grids |
| 428 | Affinity Publisher | Commercial | Windows, macOS | StudioLink live switching between Designer and Photo personas |
| 429 | Adobe InDesign | Commercial | Windows, macOS | Multi-page master typography, Preflight checks, CMYK/EPUB export |
| 430 | Scribus | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Open desktop publishing with ICC CMYK PDF/X-4 press output |
| 431 | Photopea | Freemium / Web | Web (Cross-Platform) | Zero-install browser PSD/XCF/Sketch/RAW layer compositor |
| 432 | Pixlr Editor | Freemium / Web | Web (Cross-Platform) | Cloud-hosted layered photo editor with AI cutout and templates |
| 433 | Pinta | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | .NET/GTK cross-platform layered raster paint with unlimited undo |
| 434 | MyPaint | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Infinite canvas natural-media brush engine (libmypaint) |
| 435 | Escape Motions Rebelle | Commercial | Windows, macOS | Fluid-simulation watercolor, impasto oil, and pigment mixing |
| 436 | Corel Painter | Commercial | Windows, macOS | Thick paint, dab physics, and hardware-accelerated brush cloning |
| 437 | ArtRage Vitae | Commercial | Windows, macOS | Tactile canvas wetness, palette knife mixing, and metallic ink |
| 438 | Autodesk SketchBook Pro | Commercial | Windows, macOS | Distraction-free radial UI sketching with French curves and symmetry |
| 439 | MediBang Paint Pro | Freemium / Commercial | Windows, macOS | Lightweight comic panel layout, halftone tones, cloud brush sync |
| 440 | FireAlpaca | Freeware / Commercial | Windows, macOS | Low-RAM comic illustration tool with perspective snap grids |
| 441 | PaintTool SAI | Commercial | Windows | Ultra-responsive minimal-latency stabilizer and blend-water brushes |
| 442 | Aseprite | Commercial / Source-Available | Windows, Ubuntu/Linux, macOS | Pixel-art sprite sheet animator, indexed palettes, tilemap layers |
| 443 | LibreSprite | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Open-source fork of Aseprite for pixel art and frame animation |
| 444 | GrafX2 | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | 256-color indexed bitmap pixel editor honoring Amiga Deluxe Paint |
| 445 | Pixelorama | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Godot-built open pixel art suite with tile mode and layer fx |
| 446 | Pyxel Edit | Commercial | Windows, macOS | Tileset-linked pixel art canvas updating shared tiles live |
| 447 | ART (AnotherRawTherapee) | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Streamlined RawTherapee fork adding local area masks and LUTs |
| 448 | Skylum Luminar Neo | Commercial | Windows, macOS | AI sky replacement, relighting, and non-destructive RAW layers |
| 449 | ON1 Photo RAW | Commercial | Windows, macOS | Keyword AI catalog, RAW develop, and built-in resize/denoise |
| 450 | ACDSee Photo Studio | Commercial | Windows, macOS | Direct-folder DAM without forced catalog import plus layered edit |
| 451 | Exposure X7 | Commercial | Windows, macOS | Non-destructive RAW processor focused on film-emulation presets |
| 452 | Silkypix Developer Studio | Commercial | Windows, macOS | Precision Japanese RAW demosaicing with fine highlight recovery |
| 453 | CyberLink PhotoDirector | Commercial | Windows, macOS | Guided portrait retouch, dispersion FX, and layered RAW edit |
| 454 | Zoner Photo Studio X | Commercial | Windows | All-in-one photo manager, RAW module, and print/gallery creator |
| 455 | Helicon Focus | Commercial | Windows, macOS | Macro depth-map and pyramid focus stacking across 100+ RAW frames |
| 456 | Zerene Stacker | Commercial | Windows, Ubuntu/Linux, macOS | PMax/DMap computational focus stacking with retouch brush |
| 457 | Hugin | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Control-point panorama stitcher with HDR exposure fusion |
| 458 | PTGui | Commercial | Windows, Ubuntu/Linux, macOS | GPU-accelerated gigapixel 360 spherical HDR panorama stitching |
| 459 | Adobe Bridge | Freeware | Windows, macOS | Zero-catalog visual asset browser, batch rename, Camera Raw host |
| 460 | Eagle App | Commercial | Windows, macOS | Design reference DAM with color-swatch search and auto-tagging |
| 461 | XnView MP | Freeware / Commercial | Windows, Ubuntu/Linux, macOS | Multi-format viewer (500+ types) with ICC profile support and batch |
| 462 | Nomacs | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Synchronized multi-instance image viewer with pseudo-color diff |
| 463 | Imagine Image Viewer | Freeware | Windows | Ultra-lightweight native viewer with sprite sheet and animation edit |
| 464 | FastPictureViewer | Commercial | Windows | DirectX-accelerated instant RAW culling with tethered preview |
| 465 | JPEGView | Open Source (GPLv2) | Windows | SIMD-accelerated instant viewer with live local contrast/tilt adjust |
| 466 | Honeyview | Freeware | Windows | High-speed comic archive (CBZ/CBR) and EXIF-aware image viewer |
| 467 | BandiView | Freemium / Commercial | Windows | HDR 10-bit image viewer supporting AVIF, HEIC, JXL, and WebP |
| 468 | qView | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Minimalist chrome-free Qt viewer focused strictly on image pixels |
| 469 | ImageGlass | Open Source (GPLv3) | Windows | Modern WPF/WebView2 image viewer supporting SVG, HEIC, RAW, EXR |
| 470 | gThumb | Open Source (GPLv2) | Ubuntu/Linux | GNOME image organizer with lossless JPEG rotate and metadata tools |
| 471 | Geeqie | Open Source (GPLv2) | Ubuntu/Linux | Ultra-fast side-by-side RAW+JPEG culling viewer with split pan |
| 472 | Gwenview | Open Source (GPLv2) | Ubuntu/Linux | KDE Plasma image viewer with KIPI export plugins and SVG support |
| 473 | Shotwell | Open Source (LGPL) | Ubuntu/Linux | Lightweight GNOME photo library organizer with non-destructive crop |
| 474 | RAW Power | Commercial | macOS | Direct Apple Photos library extension exposing RAW LUT and curves |
| 475 | Flying Meat Acorn | Commercial | macOS | Lightweight macOS raster/vector editor with non-destructive filter chains |
| 476 | Lemke GraphicConverter | Commercial | macOS | Swiss-army macOS converter supporting 200+ legacy/modern formats |
| 477 | Flying Meat Retrobatch | Commercial | macOS | Node-graph visual batch image processor with AppleScript/JS nodes |
| 478 | Realmac Squash | Commercial | macOS | Drag-and-drop macOS batch resize, watermark, and web optimizer |
| 479 | ImageOptim | Open Source (GPLv2) | macOS | Lossless multi-pass PNG/JPEG/GIF metadata stripper and cruncher |
| 480 | FileOptimizer | Open Source (GPLv3) | Windows | Multi-engine lossless recompression across images, PDF, and ZIP |
| 481 | Pinga | Freeware | Windows | Multi-threaded web-grade PNG/JPEG quantization and lossless shrink |
| 482 | pngquant | Open Source (GPLv3 / Commercial) | Windows, Ubuntu/Linux, macOS | 24-bit-to-8-bit perceptual median-cut PNG palette compression |
| 483 | OxiPNG | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Multithreaded Rust lossless PNG deflate/filter optimizer |
| 484 | MozJPEG | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Trellis-quantized progressive JPEG encoder saving 10-15% bitrate |
| 485 | libwebp (cwebp) | Open Source (BSD) | Windows, Ubuntu/Linux, macOS, Android, iOS | Reference WebP lossy/lossless/animated image codec |
| 486 | libavif (avifenc) | Open Source (BSD) | Windows, Ubuntu/Linux, macOS, Android, iOS | 10/12-bit HDR AV1-based still and animated image reference encoder |
| 487 | libjxl (cjxl) | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | JPEG XL encoder with lossless JPEG transcode and progressive decode |
| 488 | ExifTool | Open Source (Artistic/GPL) | Windows, Ubuntu/Linux, macOS | Authoritative EXIF, XMP, IPTC, MakerNotes, and ICC read/write CLI |
| 489 | Converseen | Open Source (GPLv3) | Windows, Ubuntu/Linux | Qt ImageMagick batch format converter and PDF-to-image splitter |
| 490 | Bulk Rename Utility | Freeware / Commercial | Windows | EXIF/regex/numbering batch file renaming for large asset pools |
| 491 | PhotoScape X | Freemium / Commercial | Windows, macOS | All-in-one viewer, collage, batch watermark, and GIF creator |
| 492 | HDRsoft Photomatix Pro | Commercial | Windows, macOS | Exposure-bracketed HDR tone mapping and ghost removal |
| 493 | Skylum Aurora HDR | Commercial | Windows, macOS | Quantum HDR engine tone-mapping bracketed RAW exposures |
| 494 | DxO PureRAW | Commercial | Windows, macOS | Pre-Lightroom DeepPRIME XD optical/noise DNG preprocessing |
| 495 | SkiaSharp | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android, iOS | Cross-platform .NET bindings to Google Skia 2D GPU/CPU canvas |
| 496 | ImageSharp (SixLabors) | Split-License (Apache-2.0 / Commercial) | Windows, Ubuntu/Linux, macOS | Pure managed C# cross-platform image decode, resize, and draw API |
| 497 | Figma | Freemium / Commercial | Windows, macOS, Web | Multiplayer WebGPU/WASM vector UI design and auto-layout tokens |
| 498 | Penpot | Open Source (MPL-2.0) | Web / Self-Hosted | Open-source SVG-native design and prototyping system with CSS Grid |
| 499 | Lunacy | Freeware | Windows, Ubuntu/Linux, macOS | Native C#/Skia offline Sketch-compatible vector UI editor |
| 500 | Boxy SVG | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Clean SVG DOM inspector editor generating minimal production markup |

### 2.6 Media Players & Frame Analyzers (#501 - #600)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 501 | VLC Media Player | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Modular demux/codec plugins, network stream fallback, A/V sync |
| 502 | mpv | Open Source (GPLv2/LGPL) | Windows, Ubuntu/Linux, macOS | libplacebo Vulkan/D3D11 tone-mapping, custom GLSL upscalers |
| 503 | MPC-HC | Open Source (GPLv3) | Windows | Lightweight DirectShow/LAV Filters, frame-step, subtitle sync |
| 504 | MPC-BE | Open Source (GPLv3) | Windows | Seekbar thumbnail preview, WASAPI exclusive audio, shader chain |
| 505 | PotPlayer | Freeware | Windows | Seamless playlist pre-buffering, 3D/VR playback, D3D11 DXVA |
| 506 | IINA | Open Source (GPLv3) | macOS | Native Cocoa/Metal UI wrapping mpv core, Picture-in-Picture |
| 507 | Infuse | Freemium / Commercial | macOS | Dolby Vision / HDR hardware decode, SMB/WebDAV streaming cache |
| 508 | Kodi | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | 10-foot UI skinning engine, refresh-rate switching, JSON-RPC |
| 509 | Plex HTPC | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Adaptive bitrate fallback, intro/credits skip markers, direct play |
| 510 | Jellyfin Media Player | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Embedded mpv client with server-side transcode negotiation |
| 511 | OpenRV | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | High-bit-depth EXR/DPX sequence cache, A/B wipe and OCIO LUTs |
| 512 | DJV Imaging | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Frame-accurate VFX sequence playback, memory ring buffer |
| 513 | mrViewer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Multi-layer EXR inspection, scopes, EDL playback |
| 514 | Telestream Switch | Commercial | Windows, macOS | Broadcast QC inspection, loudness/caption/timecode verification |
| 515 | SMPlayer | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Per-file resume bookmark DB, MPlayer/mpv dual-backend wrapper |
| 516 | Celluloid | Open Source (GPLv3) | Ubuntu/Linux | GTK4/libadwaita responsive mpv wrapper, MPRIS2 integration |
| 517 | Elmedia Player | Freemium / Commercial | macOS | AirPlay/DLNA casting, frame-by-frame scrub, audio delay slider |
| 518 | foobar2000 | Freeware | Windows, macOS | Gapless bit-perfect WASAPI/ASIO audio, ReplayGain, DSP chain |
| 519 | MediaInfo | Open Source (BSD-2) | Windows, Ubuntu/Linux, macOS, Android, iOS | Deep container, codec, bitrate, HDR, and color metadata inspector |
| 520 | FFprobe | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS, Android | JSON/CSV frame-level packet, PTS/DTS, and stream telemetry probe |
| 521 | GSpot | Freeware | Windows | Classic AVI/MPEG codec FOURCC and DirectShow filter-graph checker |
| 522 | Elecard StreamEye | Commercial | Windows, Ubuntu/Linux | Macroblock, CTU, QP, and motion-vector bitstream frame analyzer |
| 523 | Elecard Video Checker | Commercial | Windows, Ubuntu/Linux | Automated MPEG/HEVC/AV1 compliance and transport stream validator |
| 524 | Telestream Aurora | Commercial | Windows | Automated file-based QC checking PSE/flash, loudness, and HDR |
| 525 | Interra Systems Baton | Commercial | Windows, Ubuntu/Linux | Enterprise ML-assisted broadcast QC, IMF/Dolby Vision validation |
| 526 | Rohde & Schwarz VidChecker | Commercial | Windows | Automated ITU-R BT.1702 PSE photosensitive epilepsy and QC |
| 527 | CineCert IMF Player | Commercial | Windows, macOS, Ubuntu/Linux | SMPTE ST 2067 IMF CPL playback and supplemental package validation |
| 528 | Marquise MIST | Commercial | Windows, Ubuntu/Linux | DCP/IMF mastering and frame-accurate color-managed QC player |
| 529 | Colorfront Express Dailies | Commercial | Windows, macOS | Streamlined dailies QC playback with CDL and camera metadata |
| 530 | Autodesk ShotGrid Create | Commercial | Windows, macOS | Artist review player with synced frame annotations and playlists |
| 531 | ftrack Review | Commercial | Web (Cross-Platform) | Browser frame-accurate review player with collaborative markups |
| 532 | SyncSketch | Freemium / Commercial | Web (Cross-Platform) | Synced multi-user grease-pencil frame annotation for animators |
| 533 | Video Village Screen | Commercial | macOS | Lightweight ProRes/H.264/HEVC Mac review player with LUT and HUD |
| 534 | Apple QuickTime Player | Freeware | macOS | Native macOS AVFoundation trim, ProRes playback, and timecode view |
| 535 | Microsoft Media Player | Freeware | Windows | Modern WinUI 3 Windows 11 audio/video library player |
| 536 | Haruna | Open Source (GPLv3) | Ubuntu/Linux | KDE Kirigami/QML mpv frontend with chapter markers and A-B loop |
| 537 | Dragon Player | Open Source (GPLv2) | Ubuntu/Linux | Minimalist KDE Phonon video player for instant single-clip playback |
| 538 | GNOME Videos (Totem) | Open Source (GPLv2) | Ubuntu/Linux | GStreamer-backed desktop player with thumbnailer integration |
| 539 | Clapper | Open Source (GPLv3) | Ubuntu/Linux | GTK4 GStreamer hardware-accelerated OpenGL player with MPRIS |
| 540 | Amberol | Open Source (GPLv3) | Ubuntu/Linux | Album-art gradient-themed minimal GNOME GStreamer music player |
| 541 | Strawberry Music Player | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Audiophile music organizer supporting FLAC/DSD and bit-perfect output |
| 542 | Clementine | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Cross-platform large-collection music player with smart playlists |
| 543 | Amarok | Open Source (GPLv2) | Ubuntu/Linux | Context-rich KDE music manager with dynamic collection scripting |
| 544 | DeaDBeeF | Open Source (GPLv2) | Ubuntu/Linux, macOS | Ultra-low-CPU C/GTK modular music player with cue-sheet support |
| 545 | Audacious | Open Source (BSD-2) | Windows, Ubuntu/Linux | Lightweight Winamp-skin-compatible open music player with LADSPA |
| 546 | MusicBee | Freeware | Windows | Customizable large-library Windows audio player with WASAPI/ASIO |
| 547 | Winamp | Freeware | Windows | Classic modular skinnable media player with MilkDrop visualizer |
| 548 | WACUP | Freeware | Windows | Modernized Winamp Community Update Project with updated decoders |
| 549 | AIMP | Freeware | Windows, Android | 32-bit float audio engine, 18-band EQ, and tag/converter toolkit |
| 550 | JRiver Media Center | Commercial | Windows, Ubuntu/Linux, macOS | 64-bit internal DSP audio/video HTPC with madVR/Red October |
| 551 | Roon | Commercial | Windows, Ubuntu/Linux, macOS | Multi-room RAAT lossless audio server with rich liner-note graph |
| 552 | Audirvana | Commercial | Windows, macOS | Kernel-streaming/ASIO audiophile player with VST/AU upsampling |
| 553 | HQPlayer | Commercial | Windows, Ubuntu/Linux, macOS | High-precision SDM/DSD upsampling and poly-sinc FIR filter player |
| 554 | Cantata | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Feature-complete Qt graphical client for Music Player Daemon |
| 555 | MPD (Music Player Daemon) | Open Source (GPLv2) | Ubuntu/Linux, macOS, Windows | Headless client-server gapless audio daemon for network audio |
| 556 | Navidrome | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Lightweight Go Subsonic-compatible music streaming server |
| 557 | Emby Theater | Freemium / Commercial | Windows, Ubuntu/Linux | HTPC client supporting madVR external render and direct play |
| 558 | Stremio | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS, Android | Addon-extensible media aggregator with libmpv/VLC playback core |
| 559 | Moonlight Game Streaming | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS, Android, iOS | Low-latency HEVC/AV1 120fps desktop/game viewport stream client |
| 560 | Parsec | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | 4:4:4 sub-frame remote post-production workstation streaming |
| 561 | KMPlayer | Freeware | Windows | DirectShow/LAV configurable player supporting 8K/60fps/3D |
| 562 | GOM Player | Freemium / Commercial | Windows, macOS | Built-in codec finder and 360-degree VR video playback |
| 563 | BS.Player | Freemium / Commercial | Windows | Low-CPU subtitle-searching Windows video player |
| 564 | CyberLink PowerDVD | Commercial | Windows | TrueTheater HDR enhancement, 8K, and Ultra HD Blu-ray playback |
| 565 | Leawo Blu-ray Player | Freeware / Commercial | Windows, macOS | Region-free DVD/Blu-ray ISO and 4K UHD hardware player |
| 566 | Movist Pro | Commercial | macOS | Dual-engine FFmpeg/QuickTime macOS player with HDR tone mapping |
| 567 | OmniPlayer | Freemium / Commercial | macOS | macOS hardware-decoded MKV/FLV player with playlist memory |
| 568 | DVDFab PlayerFab | Commercial | Windows, macOS | Menu-navigable UHD Blu-ray ISO player with HDR10 output |
| 569 | MakeMKV | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Lossless Blu-ray/DVD-to-MKV remuxer preserving chapters and tracks |
| 570 | LAV Filters | Open Source (GPLv2) | Windows | DirectShow FFmpeg splitter and DXVA2/D3D11/CUVID decoder suite |
| 571 | madVR | Freeware | Windows | Reference GPU Direct3D video renderer with NGU scaling and HDR |
| 572 | libass | Open Source (ISC) | Windows, Ubuntu/Linux, macOS, Android, iOS | Portable ASS/SSA vector subtitle rasterizer used by VLC and mpv |
| 573 | XySubFilter / xy-VSFilter | Open Source (GPLv2) | Windows | High-resolution DirectShow subtitle consumer for madVR/MPC |
| 574 | SmoothVideo Project (SVP) | Commercial | Windows, Ubuntu/Linux, macOS | Real-time optical-flow frame interpolation inside mpv/VLC/MPC |
| 575 | Lossless Scaling (Frame Gen) | Commercial | Windows | Real-time LSFG spatial/temporal video and viewport frame multiplier |
| 576 | Netflix VMAF | Open Source (BSD-2) | Windows, Ubuntu/Linux, macOS | Perceptual video quality metric combining VIF, DLM, and motion |
| 577 | ffmpeg-quality-metrics | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Automated CLI computing VMAF, SSIM, and PSNR frame curves |
| 578 | MSU Video Quality Tool | Freemium / Commercial | Windows, Ubuntu/Linux | Frame-by-frame codec rate-distortion and VMAF/PSNR/SSIM plotter |
| 579 | SSIMULACRA2 | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Perceptual image quality metric tuned for compression artifacts |
| 580 | Butteraugli | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Psychovisual difference heatmap metric from libjxl |
| 581 | Bitrate Viewer | Freeware | Windows | GOP-by-GOP peak and average video bitrate graphing utility |
| 582 | MediaArea QCTools | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Archival FFmpeg filtergraphs visualizing YUV scopes, clipping, black |
| 583 | Dolby Vision Inspector | Commercial | Windows, macOS | RPU dynamic metadata verification and L1/L2 trim pass analyzer |
| 584 | MP4Box Inspect / gpactrace | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS | Atom/box-tree structural dump and DTS/CTS timeline validator |
| 585 | AtomicParsley | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Command-line MPEG-4/M4A/MOV metadata atom inspector and tagger |
| 586 | MediaConch | Open Source (MPL-2.0) | Windows, Ubuntu/Linux, macOS | Archival policy checker verifying MKV/FFV1/PCM preservation specs |
| 587 | DV Analyzer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Tape-capture DV error concealment and timecode discontinuity scanner |
| 588 | BWF MetaEdit | Open Source (CC0) | Windows, Ubuntu/Linux, macOS | Broadcast Wave Format bext/MD5 chunk validator and batch embedder |
| 589 | ExifTool Media Probe | Open Source (GPL) | Windows, Ubuntu/Linux, macOS | QuickTime/MP4 track/matrix/camera metadata inspection CLI |
| 590 | YUVviewer / YUView | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Raw YUV/RGB planar buffer analyzer with side-by-side diff |
| 591 | 7yuv | Freeware | Windows, Ubuntu/Linux | Hex and raw planar/packed YUV frame buffer inspection tool |
| 592 | FFplay | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS | Minimalist SDL2/FFmpeg diagnostic player for filtergraph testing |
| 593 | GStreamer gst-play | Open Source (LGPL) | Windows, Ubuntu/Linux, macOS, Android | Pipeline-graph inspectable media playback and sink probe tool |
| 594 | Bento4 mp4dump | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Hierarchical ISO BMFF moov/mdat/traf/trun atom parser |
| 595 | ShotGrid RV | Commercial | Windows, Ubuntu/Linux, macOS | Production-licensed Autodesk RV with ShotGrid screening room sync |
| 596 | AJA MiniConfig / SDI Scope | Freeware | Windows, macOS | Live hardware SDI signal format, gamut, and HDR metadata readout |
| 597 | Blackmagic UltraScope | Freeware | Windows, macOS | 6-up software waveform, parade, vectorscope, and audio phase meters |
| 598 | Nobe OmniScope | Commercial | Windows, macOS | GPU-accelerated external 12-bit waveform, CIE, and false-color scope |
| 599 | ScopeBox | Commercial | macOS | Broadcast SDI/NDI/Syphon software scope rack with loudness logging |
| 600 | Divergent Media EditReady | Commercial | macOS | Fast camera card previewer, LUT preview, and ProRes rewrapper |

### 2.7 Online Media Downloaders & Stream Rippers (#601 - #700)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 601 | yt-dlp | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS | 1000+ extractors, SponsorBlock, format selector DSL, JSON telemetry |
| 602 | youtube-dl | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS | Declarative InfoExtractor plugin registry, cookie-jar sessioning |
| 603 | JDownloader 2 | Open Source / Freeware | Windows, Ubuntu/Linux, macOS | LinkGrabber crawler, per-host concurrency rules, archive auto-extract |
| 604 | Internet Download Manager | Commercial | Windows | Dynamic multi-segment HTTP range splitting, browser hook capture |
| 605 | Free Download Manager | Freeware | Windows, Ubuntu/Linux, macOS | Per-item bandwidth throttling, BitTorrent and HTTP unified queue |
| 606 | 4K Video Downloader+ | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Smart Mode default preset queue, playlist/channel subscription sync |
| 607 | Stacher | Freeware | Windows, Ubuntu/Linux, macOS | Clean GUI over yt-dlp, visual format picker, custom post-args |
| 608 | Tartube | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Channel archive database, scheduled queue, duplicate skip |
| 609 | Parabolic | Open Source (MIT) | Windows, Ubuntu/Linux | Per-item download card progress, embedded metadata and chapter mux |
| 610 | Cobalt | Open Source (AGPLv3) | Web / Self-Hosted | Ad-free clean API stream remuxing, zero-bloat container output |
| 611 | Downie | Commercial | macOS | Custom site extraction fallback, automatic MP4/audio post-process |
| 612 | gallery-dl | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Bulk image/gallery metadata-preserving crawler, archive SQLite |
| 613 | streamlink | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Live HLS/DASH pipe-to-player or pipe-to-disk resilient reader |
| 614 | aria2 | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Multi-connection RPC daemon, Metalink/segmented resume files |
| 615 | Motrix | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Modern Electron UI over aria2 JSON-RPC, active/waiting/stopped tabs |
| 616 | Persepolis Download Manager | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Scheduled queue windows, per-category download routing |
| 617 | N_m3u8DL-RE | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | High-speed C# .NET HLS/DASH/MSS segmented downloader + FFmpeg mux |
| 618 | youtube-dlc | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS | Predecessor community fork introducing multi-threaded aria2 hooks |
| 619 | Open Video Downloader | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Electron GUI frontend for yt-dlp with parallel playlist queue |
| 620 | ClipGrab | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Simple clipboard-watching URL grabber and MP4/MP3 converter |
| 621 | MediaHuman YouTube Downloader | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Channel monitor auto-download with iTunes/Music tag sync |
| 622 | MediaHuman YouTube to MP3 | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Batch audio-only extraction preserving cover art and playlists |
| 623 | Hitomi Downloader | Freeware | Windows | Multi-site Python/Qt downloader supporting M3U8, torrents, images |
| 624 | Lux (Annie) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Fast Go-written multi-threaded streaming video CLI downloader |
| 625 | you-get | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Lightweight Python CLI stream scraper with wide Asian portal support |
| 626 | yt-dlg (youtube-dl-gui) | Open Source (Unlicense) | Windows, Ubuntu/Linux | wxPython cross-platform GUI wrapper for yt-dlp/youtube-dl queues |
| 627 | ytDownloader | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Electron GUI supporting format presets, ranges, and audio trim |
| 628 | Vividl | Open Source (MIT) | Windows | WPF/C# Material UI wrapper around yt-dlp and FFmpeg muxing |
| 629 | ByClick Downloader | Freemium / Commercial | Windows | One-click browser popup detector for playlists and private feeds |
| 630 | SnapDownloader | Commercial | Windows, macOS | 8K/4K batch queue with built-in video trimmer and proxy setup |
| 631 | Any Video Converter | Freemium / Commercial | Windows, macOS | Unified URL downloader, DVD ripper, and batch transcoder |
| 632 | WinX YouTube Downloader | Freeware | Windows | Multi-threaded URL fetcher targeting 4K MP4 offline playback |
| 633 | YTD Video Downloader | Freemium / Commercial | Windows, macOS | Classic single-queue video grabber and container converter |
| 634 | VidJuice UniTube | Commercial | Windows, macOS | Multi-site downloader with built-in browser and private mode |
| 635 | Cisdem Video Converter | Commercial | Windows, macOS | macOS/Windows downloader, disc ripper, and HEVC converter |
| 636 | iTubeGo | Commercial | Windows, macOS | Playlist/channel ripper with built-in MP4-to-MP3 cut engine |
| 637 | KeepStreams | Commercial | Windows, macOS | Subscription streaming download manager with EAC3/AAC audio pick |
| 638 | StreamFab | Commercial | Windows, macOS | Scheduled episode auto-downloader with metadata/NFO generation |
| 639 | AnyStream | Commercial | Windows, Ubuntu/Linux, macOS | Fast direct stream downloader supporting MP4 with SRT subtitles |
| 640 | Audials One | Commercial | Windows | High-speed stream recorder, radio capture, and tag normalizer |
| 641 | PlayOn Cloud / Home | Commercial | Windows, Web | DVR-style scheduled cloud/PC stream capture with ad-skip chapters |
| 642 | Sidify Music Converter | Commercial | Windows, macOS | Audio stream recorder preserving ID3 tags and FLAC/MP3 profiles |
| 643 | NoteBurner | Commercial | Windows, macOS | Batch audio/video capture converter with lyrics LRC export |
| 644 | TuneFab | Commercial | Windows, macOS | Multi-platform streaming audio capture with adjustable sample rates |
| 645 | ViWizard | Commercial | Windows, macOS | 5x speed audio stream capture supporting WAV, FLAC, M4A, MP3 |
| 646 | Allavsoft | Commercial | Windows, macOS | 1000+ site video/music downloader with batch URL text import |
| 647 | Jaksta Media Recorder | Commercial | Windows, macOS | Network-adapter packet sniffer capturing HLS/RTMP streams automatically |
| 648 | Replay Media Catcher | Commercial | Windows | Protocol-level stream sniffer and scheduled DVR stream capture |
| 649 | Video DownloadHelper | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Browser extension + CoApp muxer sniffing segmented HLS/DASH |
| 650 | CocoCut | Freemium / Web | Windows, Ubuntu/Linux, macOS | Browser extension aggregating M3U8 transport segments in-memory |
| 651 | FetchV | Freemium / Web | Windows, Ubuntu/Linux, macOS | Chrome/Edge extension recording live blob/MSE streams to MP4 |
| 652 | DownThemAll! | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Browser batch download manager with wildcard/regex link filtering |
| 653 | uGet | Open Source (LGPL) | Windows, Ubuntu/Linux | GTK multi-connection download manager with aria2/curl backends |
| 654 | Xtreme Download Manager | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Java/C# segmented accelerator with browser video sniffer |
| 655 | Neat Download Manager | Freeware | Windows, macOS | Lightweight C++ dynamic-segmentation browser download accelerator |
| 656 | EagleGet | Freeware | Windows | Multi-threaded HTTP accelerator with malware/SHA checksum verifier |
| 657 | Ant Download Manager | Commercial | Windows | Browser-integrated video grabber with multi-stream acceleration |
| 658 | Folx | Freemium / Commercial | macOS | Native macOS download manager with Spotlight tagging and torrent |
| 659 | Progressive Downloader | Freeware | macOS | Native Cocoa multi-thread downloader with mirror search |
| 660 | FlareGet | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Dynamic file-segmentation download manager with YouTube grabber |
| 661 | KGet | Open Source (GPLv2) | Ubuntu/Linux | KDE download manager integrating Metalink and BitTorrent transfers |
| 662 | Axel | Open Source (GPLv2) | Ubuntu/Linux, macOS | Minimalist terminal multi-connection HTTP/FTP accelerator |
| 663 | GNU Wget | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Recursive web/FTP mirroring CLI with resume and WARC output |
| 664 | GNU Wget2 | Open Source (GPLv3/LGPLv3) | Windows, Ubuntu/Linux, macOS | Multithreaded HTTP/2 successor to Wget with Zstd/Brotli support |
| 665 | cURL | Open Source (MIT/curl) | Windows, Ubuntu/Linux, macOS, Android, iOS | Ubiquitous libcurl multi-protocol transfer engine with range resume |
| 666 | HTTrack | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Offline website and embedded media asset mirror crawler |
| 667 | ArchiveBox | Open Source (MIT) | Ubuntu/Linux, macOS, Windows | Self-hosted web archiver invoking yt-dlp, wget, and headless PDF |
| 668 | SingleFile | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Archives complete web page + inline media into one self-contained HTML |
| 669 | RipMe | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Java bulk album downloader for image boards and social galleries |
| 670 | Cyberdrop-DL | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Async Python bulk file-host crawler with SQLite deduplication |
| 671 | Instaloader | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Python CLI archiving Instagram posts, reels, stories, and JSON meta |
| 672 | spotDL | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Playlist metadata matcher pairing yt-dlp audio with ID3/cover tags |
| 673 | Freyr-js | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Node.js CLI matching catalog metadata to clean AAC/M4A muxes |
| 674 | deemix | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Python/WebUI lossless FLAC/MP3 archival downloader with cue/tags |
| 675 | Tidal-DL | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | CLI/GUI archival downloader supporting Hi-Res FLAC and MQA tags |
| 676 | Qobuz-DL | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Hi-Res 24-bit/192kHz lossless metadata-preserving music archiver |
| 677 | Bandcamp-dl | Open Source (Unlicense) | Windows, Ubuntu/Linux, macOS | Scrapes Bandcamp album/track streams with full tracklist tagging |
| 678 | scdl | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | SoundCloud CLI downloader syncing likes, reposts, and playlists |
| 679 | Podcast-dl | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | RSS podcast episode bulk archiver embedding show notes and art |
| 680 | Podgrab | Open Source (GPLv3) | Ubuntu/Linux, Windows, macOS | Self-hosted podcast archive manager with RSS polling |
| 681 | Castget | Open Source (GPLv2) | Ubuntu/Linux, macOS | Cron-friendly C podcast enclosure downloader with ID3 tagging |
| 682 | ytarchive | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Resilient live-stream DASH fragment archiver from stream start |
| 683 | TwitchDownloader | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | .NET VOD/clip downloader with synchronized chat JSON and renderer |
| 684 | chat-downloader | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Cross-platform live/VOD chat replay extractor for YouTube/Twitch |
| 685 | Livestreamer | Open Source (BSD) | Windows, Ubuntu/Linux, macOS | Foundational CLI pipe extracting live RTMP/HLS to local players |
| 686 | m3u8-dl | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Node/Go concurrent AES-128 HLS playlist fetcher and TS joiner |
| 687 | vsd (video stream downloader) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Rust-written multi-threaded HLS/DASH stream downloader and muxer |
| 688 | dash-mpd-cli | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Rust MPEG-DASH MPD segment fetcher supporting live and static manifests |
| 689 | Shaka Packager | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Google C++ DASH/HLS packager, demuxer, and CMAF segment tool |
| 690 | N_m3u8DL-CLI | Open Source (MIT) | Windows | Legacy .NET Framework HLS segmented downloader with live merge |
| 691 | yt-dlp-gui (kannagi0303) | Open Source (GPLv3) | Windows | WPF/C# Material Design yt-dlp queue manager with live log |
| 692 | Metube | Open Source (MIT) | Ubuntu/Linux, macOS, Windows | Self-hosted Docker WebUI for yt-dlp with dark mode and queue |
| 693 | Pinchflat | Open Source (AGPLv3) | Ubuntu/Linux, macOS, Windows | Automated YouTube channel DVR syncing into Plex/Jellyfin libraries |
| 694 | Tube Archivist | Open Source (GPLv3) | Ubuntu/Linux, macOS, Windows | Self-hosted Elasticsearch-indexed YouTube media server and archiver |
| 695 | qBittorrent | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Clean C++/Qt BitTorrent client with sequential streaming preview |
| 696 | Transmission | Open Source (GPLv2/MIT) | Windows, Ubuntu/Linux, macOS | Ultra-lightweight daemon/GUI torrent client with JSON-RPC API |
| 697 | Deluge | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Plugin-extensible Python/libtorrent client with thin-client daemon |
| 698 | Tixati | Freeware | Windows, Ubuntu/Linux | Zero-ad native C++ BitTorrent client with granular bandwidth charts |
| 699 | Rclone | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Multi-cloud S3/Drive/OneDrive sync CLI with SHA-256 verification |
| 700 | Cyberduck | Open Source (GPLv3) | Windows, macOS | GUI S3/SFTP/WebDAV/Backblaze media asset transfer client |

### 2.8 Screen Recorders & Live Capture (#701 - #800)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 701 | OBS Studio | Open Source (GPLv2) | Windows, Ubuntu/Linux, macOS | Zero-copy DXGI/PipeWire/ScreenCaptureKit capture, scene graph |
| 702 | Streamlabs Desktop | Freemium / Commercial | Windows, macOS | Selective recording (separate stream vs. local recording tracks) |
| 703 | TechSmith Camtasia | Commercial | Windows, macOS | Separate cursor-vector/clickstream metadata track for post-edit |
| 704 | TechSmith Snagit | Commercial | Windows, macOS | Scrolling window capture, instant region/GIF/MP4 trim bar |
| 705 | Telestream ScreenFlow | Commercial | macOS | Retina canvas and mouse/keystroke telemetry post-zoom smoothing |
| 706 | Bandicam | Commercial | Windows | DirectX/OpenGL/Vulkan hook overlay, hardware NVENC/QSV/AMF |
| 707 | Mirillis Action! | Commercial | Windows | Low-overhead FIC/MP4 GPU capture, remote mobile preview |
| 708 | ShareX | Open Source (GPLv3) | Windows | Workflow post-capture pipeline (annotate -> compress -> upload) |
| 709 | Captura | Open Source (MIT) | Windows | Clean .NET Desktop Duplication API + NAudio + FFmpeg CLI pipe |
| 710 | SimpleScreenRecorder | Open Source (GPLv3) | Ubuntu/Linux | Lock-free ring buffer X11/OpenGL capture, adaptive frame drop |
| 711 | Kazam | Open Source (GPLv3) | Ubuntu/Linux | Minimal GTK indicator capture with countdown and mic toggle |
| 712 | Kooha | Open Source (GPLv3) | Ubuntu/Linux | Wayland xdg-desktop-portal PipeWire capture, responsive GTK4 UI |
| 713 | Flameshot | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Instant on-screen vector annotation overlay before save/copy |
| 714 | Screen Studio | Commercial | macOS | Automatic spring-physics cursor zoom and motion blur playback |
| 715 | Loom | Freemium / Commercial | Windows, macOS | Instant chunked upload while recording, PiP webcam bubble |
| 716 | NVIDIA ShadowPlay | Freeware | Windows | Ring-buffer instant replay in GPU VRAM with near-zero CPU hit |
| 717 | AMD ReLive | Freeware | Windows, Ubuntu/Linux | Low-latency AMF hardware encoder instant replay and GIF capture |
| 718 | vMix | Commercial | Windows | Multi-camera NDI/SDI live switching, instant sports replay bus |
| 719 | Telestream Wirecast | Commercial | Windows, macOS | Multi-source NDI/SDI live production with ISO track recording |
| 720 | XSplit Broadcaster | Freemium / Commercial | Windows | Scene-based live mixing with per-scene audio and projector output |
| 721 | XSplit VCam | Freemium / Commercial | Windows, macOS | AI webcam background removal and depth-of-field blur virtual cam |
| 722 | PRISM Live Studio | Freeware | Windows, macOS | Multi-platform simulcast desktop studio with beauty and 3D masks |
| 723 | Meld Studio | Freeware | Windows, macOS | Modern zero-overhead layer compositor with built-in audio effects |
| 724 | StreamElements OBS.Live | Freeware | Windows | OBS Studio distribution integrated with cloud alerts and activity |
| 725 | Restream Studio | Freemium / Commercial | Web (Cross-Platform) | Browser multi-guest live studio simulcasting to 30+ endpoints |
| 726 | StreamYard | Freemium / Commercial | Web (Cross-Platform) | Cloud broadcast studio with local isolated multi-track recording |
| 727 | Riverside.fm | Freemium / Commercial | Web / macOS / Windows | Local uncompressed 4K video + 48kHz WAV recording with cloud sync |
| 728 | Ecamm Live | Commercial | macOS | Native Apple Silicon interview/presentation live switching studio |
| 729 | Boinx mimoLive | Commercial | macOS | Layer-stack macOS broadcast switcher with SDI, NDI, and PTZ |
| 730 | ManyCam | Freemium / Commercial | Windows, macOS | Virtual webcam switcher supporting chroma key and Picture-in-Picture |
| 731 | SplitCam | Freeware | Windows, macOS | Webcam splitter feeding multiple concurrent conferencing apps |
| 732 | Webcamoid | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Modular virtual camera and desktop capture suite with 60+ filters |
| 733 | DroidCam | Freemium / Commercial | Windows, Ubuntu/Linux | Turns phone cameras into low-latency USB/Wi-Fi desktop webcams |
| 734 | Iriun Webcam | Freemium / Commercial | Windows, Ubuntu/Linux, macOS | Wireless 4K virtual webcam bridge from mobile devices |
| 735 | EpocCam | Freemium / Commercial | Windows, macOS | Elgato USB/Wi-Fi iOS-to-desktop virtual camera bridge |
| 736 | Reincubate Camo Studio | Freemium / Commercial | Windows, macOS | Pro virtual webcam exposing LUTs, lens selection, and manual focus |
| 737 | NDI Studio Monitor | Freeware | Windows, macOS | Zero-latency IP video monitoring, PTZ control, and NDI recording |
| 738 | NDI Screen Capture HX | Freeware | Windows | GPU-encoded low-bandwidth NDI-HX network display transmitter |
| 739 | Syphon Recorder | Freeware | macOS | Zero-copy OpenGL/Metal frame-buffer capture between macOS apps |
| 740 | Spout2 | Open Source (BSD-2) | Windows | GPU DirectX/OpenGL texture sharing framework across Windows media apps |
| 741 | Blackmagic Desktop Video | Freeware | Windows, Ubuntu/Linux, macOS | DeckLink/UltraStudio SDI/HDMI driver and frame-sync capture |
| 742 | Elgato 4K Capture Utility | Freeware | Windows | 4K60 HDR10 hardware capture with Flashback instant rewind |
| 743 | Elgato Camera Hub | Freeware | Windows, macOS | Facecam exposure/ISO control and NVIDIA Broadcast eye contact |
| 744 | AVerMedia RECentral | Freeware | Windows, macOS | Multi-mode hardware capture card utility with dual-codec encode |
| 745 | Magewell Capture Express | Freeware | Windows, Ubuntu/Linux, macOS | Uncompressed SDI/HDMI dongle capture and frame-rate telemetry |
| 746 | Epiphan Capture Tool | Freeware | Windows, Ubuntu/Linux, macOS | Medical/broadcast USB3 SDI/DVI grabber utility |
| 747 | Xbox Game Bar | Freeware | Windows | Built-in Windows 10/11 DXGI instant background DVR and clips |
| 748 | Movavi Screen Recorder | Commercial | Windows, macOS | Scheduled timer capture, keystroke overlay, and draw-on-screen |
| 749 | Icecream Screen Recorder | Freemium / Commercial | Windows, macOS | Region capture with annotation panel and task scheduler |
| 750 | Apowersoft Screen Recorder | Commercial | Windows, macOS | Lightweight desktop recorder with scheduled stop and task auto |
| 751 | EaseUS RecExperts | Commercial | Windows, macOS | Encrypted screen recording, auto-split, and GPU hardware encode |
| 752 | ScreenRec | Freeware | Windows, Ubuntu/Linux, macOS | Zero-watermark lightweight recorder with instant private link |
| 753 | NCH Debut Video Capture | Freemium / Commercial | Windows, macOS | Screen, webcam, IP camera, and VHS capture with time-lapse |
| 754 | FlashBack Express | Freemium / Commercial | Windows | Low-footprint GDI/DirectX screen capture with lossless FBR project |
| 755 | ScreenPal | Freemium / Commercial | Windows, macOS | Quick narrated screen+webcam capture with scripted captions |
| 756 | Greenshot | Open Source (GPLv3) | Windows | Instant hotkey region screenshot with clean vector obfuscation |
| 757 | Lightshot | Freeware | Windows, macOS | Minimalist region selection with instant clipboard and quick markup |
| 758 | PicPick | Freemium / Commercial | Windows | Scrolling capture, pixel ruler, color picker, and whiteboard |
| 759 | FastStone Capture | Commercial | Windows | Tiny portable screenshot + scrolling window + screen video tool |
| 760 | Monosnap | Freemium / Commercial | Windows, macOS | Quick blur/arrow screenshot and 60fps region recorder |
| 761 | CleanShot X | Commercial | macOS | Scrolling capture, background wallpaper padding, and keystroke HUD |
| 762 | Shottr | Freemium / Commercial | macOS | Native Apple Silicon screenshot tool with OCR and pixel ruler |
| 763 | Kap | Open Source (MIT) | macOS | Extensible Electron/Swift screen recorder exporting GIF, MP4, WebM |
| 764 | Peek | Open Source (GPLv3) | Ubuntu/Linux | Minimalist animated GIF/WebM region frame recorder for X11 |
| 765 | VokoscreenNG | Open Source (GPLv2) | Windows, Ubuntu/Linux | Qt/GStreamer/FFmpeg desktop recorder with magnifier and countdown |
| 766 | GPU Screen Recorder | Open Source (GPLv3) | Ubuntu/Linux | ShadowPlay-equivalent zero-copy KMS/NVFBC/VAAPI Linux replay |
| 767 | Blue Recorder | Open Source (GPLv3) | Ubuntu/Linux | Rust/GTK Wayland+X11 screen recorder supporting GIF and MKV |
| 768 | wf-recorder | Open Source (MIT) | Ubuntu/Linux | Headless wlroots Wayland screen recorder using VAAPI/FFmpeg |
| 769 | wl-screenrec | Open Source (Apache-2.0) | Ubuntu/Linux | High-efficiency Rust Wayland screen recorder via DMA-BUF VAAPI |
| 770 | grim + slurp | Open Source (MIT) | Ubuntu/Linux | Composable Wayland region selector and PNG screenshot pipeline |
| 771 | FFmpeg ddagrab / x11grab | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS | Direct Desktop Duplication API and X11/AVFoundation CLI capture |
| 772 | ScreenToGif | Open Source (Ms-PL) | Windows | WPF screen/webcam/sketchboard recorder with frame-by-frame GIF edit |
| 773 | LICEcap | Open Source (GPLv2) | Windows, macOS | Tiny window-frame overlay capturing ultra-compact animated GIF/LCF |
| 774 | Gifox | Freemium / Commercial | macOS | Menu-bar window-tracking GIF/MP4 recorder with palette optimizer |
| 775 | Gifski | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Cross-frame palette PNG-to-GIF encoder for near-video GIF fidelity |
| 776 | Tella | Commercial | macOS, Web | Automatic layout switching and spring zoom for product demos |
| 777 | Berrycast | Commercial | Windows, macOS | Async work screen-and-webcam thread messaging with transcripts |
| 778 | Zight (CloudApp) | Freemium / Commercial | Windows, macOS | Instant GIF, screenshot, and HD video capture with link expiry |
| 779 | Droplr | Commercial | Windows, macOS | Enterprise screenshot and screen capture with team boards |
| 780 | Jumpshare | Freemium / Commercial | Windows, macOS | Quick screen recorder combined with 200-format file viewer |
| 781 | Vidyard | Freemium / Commercial | Windows, macOS, Web | Sales/support screen recording with viewer engagement analytics |
| 782 | Panopto Recorder | Commercial | Windows, macOS | Multi-stream lecture capture syncing slides, dual cams, and audio |
| 783 | Kaltura Capture | Commercial | Windows, macOS | Dual-screen + webcam classroom recorder with chapter indexing |
| 784 | Echo360 Universal Capture | Commercial | Windows, macOS | Automated scheduled lecture capture with LMS sync |
| 785 | QuickTime Screen Recording | Freeware | macOS | Native macOS AVFoundation screen + iOS tethered USB capture |
| 786 | macOS Screenshot Toolbar | Freeware | macOS | System-integrated Cmd+Shift+5 region/window screenshot & video |
| 787 | Windows Snipping Tool | Freeware | Windows | Win11 native region screenshot, OCR text extraction, & MP4 capture |
| 788 | Asciinema | Open Source (GPLv3) | Ubuntu/Linux, macOS, Windows | Lightweight vector terminal session recorder exporting asciicast JSON |
| 789 | Terminalizer | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Records terminal sessions and renders animated GIFs with window chrome |
| 790 | Charmbracelet VHS | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Scriptable declarative `.tape` terminal-to-GIF/MP4/WebM generator |
| 791 | KDE Spectacle | Open Source (GPLv2) | Ubuntu/Linux | Wayland/X11 Plasma screenshot & PipeWire video region recorder |
| 792 | Shutter | Open Source (GPLv3) | Ubuntu/Linux | Classic X11 screenshot utility with built-in vector markup editor |
| 793 | Scrot | Open Source (MIT) | Ubuntu/Linux | Minimalist scriptable X11 CLI screenshot grabber via imlib2 |
| 794 | CamStudio | Open Source (GPLv2) | Windows | Legacy lightweight GDI AVI/SWF screen recorder with custom cursor |
| 795 | oCam | Freeware / Commercial | Windows | Compact one-click region video and GIF recorder with codec presets |
| 796 | TinyTake | Freemium / Commercial | Windows, macOS | Quick annotated screen capture with instant cloud gallery sharing |
| 797 | Vimeo Record | Freemium / Commercial | Web (Cross-Platform) | Browser extension recording screen+cam directly to Vimeo chapters |
| 798 | Screencastify | Freemium / Commercial | Web (ChromeOS/Win/macOS) | Education browser recorder saving directly to Google Drive |
| 799 | OpenBroadcast / Owncast | Open Source (MIT) | Ubuntu/Linux, macOS, Windows | Self-hosted RTMP ingest + HLS live streaming server with web chat |
| 800 | Restreamer (datarhei) | Open Source (Apache-2.0) | Ubuntu/Linux, macOS, Windows | Dockerized FFmpeg web GUI for 24/7 RTMP/SRT/HLS camera restream |

### 2.9 AI Media Generation, Restoration & Upscaling (#801 - #900)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 801 | Topaz Video AI | Commercial | Windows, macOS | Proteus/Artemis temporal video upscaling, Apollo frame interp |
| 802 | Topaz Photo AI | Commercial | Windows, macOS | Autopilot subject-aware denoise, sharpen, face recovery pipeline |
| 803 | Topaz Gigapixel AI | Commercial | Windows, macOS | Tiled 2x-6x super-resolution with edge-preserving texture synthesis |
| 804 | Upscayl | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Vulkan NCNN Real-ESRGAN batch GUI, zero-CUDA cross-GPU support |
| 805 | Real-ESRGAN | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Tiled residual-in-residual dense blocks for clean 4x upscaling |
| 806 | Waifu2x-Extension-GUI | Open Source (AGPLv3) | Windows | Multi-engine (NCNN/CUDA/OpenCL) image/GIF/video super-res |
| 807 | chaiNNer | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Visual node-based image processing + ONNX/PyTorch upscaler graph |
| 808 | ComfyUI | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Lazy-evaluated DAG execution, VRAM model offloading, ControlNet |
| 809 | Stable Diffusion WebUI (A1111) | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Modular extension hooks, img2img inpainting, tiled VAE decode |
| 810 | InvokeAI | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Unified canvas outpainting, non-destructive layer-to-diffusion |
| 811 | Fooocus | Open Source (GPLv3) | Windows, Ubuntu/Linux | Simplified prompt-expansion presets, clean high-aesthetic defaults |
| 812 | Krea AI | Freemium / Commercial | Web (Cross-Platform) | Real-time latent canvas-to-image loop, interactive upscale slider |
| 813 | Runway Gen-3 | Commercial | Web (Cross-Platform) | Temporal-consistent text/image-to-video, motion brush masks |
| 814 | Midjourney | Commercial | Web (Cross-Platform) | Style reference (--sref), character consistency, high-res pan |
| 815 | OpenAI Sora | Commercial | Web (Cross-Platform) | Storyboard keyframe timeline blending for generative video clips |
| 816 | Luma Dream Machine | Commercial | Web (Cross-Platform) | Start/end keyframe interpolation, camera-motion prompt controls |
| 817 | ElevenLabs | Commercial | Web / API (Cross-Platform) | Zero-shot voice cloning, multilingual dubbing, emotional prosody |
| 818 | faster-whisper | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | CTranslate2 INT8/FP16 batched ASR with word-level timestamps |
| 819 | Ultimate Vocal Remover (UVR5) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | MDX-Net / Demucs stem separation (vocals, drums, bass, reverb) |
| 820 | Flowframes (RIFE) | Open Source (MIT) | Windows, Ubuntu/Linux | Real-time intermediate flow estimation for 24fps-to-60/120fps |
| 821 | Descript | Commercial | Windows, macOS | Transcript-driven video editing, Studio Sound AI voice clean |
| 822 | Adobe Firefly | Freemium / Commercial | Web / Integrated | Generative Fill context-aware seam blending inside layer stack |
| 823 | FFmpeg (dnn / libvmaf) | Open Source (LGPL/GPL) | Windows, Ubuntu/Linux, macOS, Android | Universal transcoding core + zimg colorspace + DNN filter graphs |
| 824 | Stable Diffusion WebUI Forge | Open Source (AGPLv3) | Windows, Ubuntu/Linux | Memory-optimized diffusion runtime reducing VRAM overhead by 30-75% |
| 825 | SwarmUI | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Multi-GPU cluster-ready ComfyUI frontend with clean tab UI |
| 826 | Draw Things | Freeware | macOS, iOS | Metal/CoreML quantized local diffusion studio for Apple Silicon |
| 827 | DiffusionBee | Open Source (GPLv3) | macOS | One-click local Apple Silicon GUI for Stable Diffusion and SDXL |
| 828 | Easy Diffusion | Open Source (AGPLv3) | Windows, Ubuntu/Linux, macOS | Zero-config local diffusion installer with live browser gallery |
| 829 | Pinokio | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Local AI app launcher managing isolated conda/venv runtimes |
| 830 | Kling AI | Freemium / Commercial | Web (Cross-Platform) | 1080p generative video synthesis with 3D spatiotemporal attention |
| 831 | MiniMax Hailuo AI | Freemium / Commercial | Web (Cross-Platform) | High-dynamic-motion text/image-to-video director model |
| 832 | Pika Labs | Freemium / Commercial | Web (Cross-Platform) | Modify Region, lip-sync, and Pikaffects object deformation video AI |
| 833 | Google DeepMind Veo | Commercial | Web / Cloud API | 1080p+ cinematic text/image-to-video with native audio synthesis |
| 834 | Google Imagen | Commercial | Web / Cloud API | High-fidelity photorealistic text-to-image with typography accuracy |
| 835 | OpenAI DALL-E 3 | Commercial | Web / Cloud API | Prompt-adherent diffusion synthesis integrated with conversational edit |
| 836 | Ideogram | Freemium / Commercial | Web (Cross-Platform) | Graphic design image generator excelling at exact embedded lettering |
| 837 | Black Forest Labs FLUX.1 | Open Source / Commercial | Windows, Ubuntu/Linux, macOS | Rectified flow transformer (12B) setting open weights image quality |
| 838 | Recraft V3 | Freemium / Commercial | Web / API | Design-centric AI generating true editable SVG vectors and sets |
| 839 | Leonardo AI | Freemium / Commercial | Web (Cross-Platform) | Fine-tuned LoRA game-asset and live canvas diffusion suite |
| 840 | Magnific AI | Commercial | Web (Cross-Platform) | Creativity-guided detail-hallucinating generative image upscaler |
| 841 | Claid.ai | Commercial | Web / API | Automated e-commerce product lighting, background, and upscaling API |
| 842 | Let's Enhance | Commercial | Web / API | Cloud batch super-resolution and tone enhancement for print assets |
| 843 | HitPaw VikPea (Video Enhancer) | Commercial | Windows, macOS | Dedicated anime, face, and colorize video restoration models |
| 844 | HitPaw FotorPea (Photo AI) | Commercial | Windows, macOS | Batch portrait sharpening, scratch repair, and object eraser |
| 845 | AVCLabs Video Enhancer AI | Commercial | Windows, macOS | Multi-frame video denoise, face refinement, and 4K/8K upscale |
| 846 | Digiarty VideoProc Converter AI | Commercial | Windows, macOS | GPU transcoding paired with AI super-resolution and stabilization |
| 847 | UniFab AI | Commercial | Windows, macOS | SDR-to-HDR10/Dolby Vision AI up-conversion and vocal remover |
| 848 | Nero AI Image Upscaler | Freemium / Commercial | Windows, Web | Fast local ONNX/DirectML portrait, anime, and photo upscaling |
| 849 | VanceAI | Commercial | Windows, Web | Cloud/desktop workflow for sharpening, denoising, and JPEG repair |
| 850 | CodeFormer | Open Source (NTU S-Lab) | Windows, Ubuntu/Linux, macOS | Codebook lookup transformer for blind severely degraded face restore |
| 851 | GFPGAN | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Generative facial prior face restoration blended onto upscaled frames |
| 852 | SwinIR | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Swin Transformer image restoration for super-res and JPEG denoise |
| 853 | HAT (Hybrid Attention Transformer) | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Channel + window self-attention super-resolution network |
| 854 | ESRGAN | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Foundational RRDB perceptual super-resolution architecture |
| 855 | BSRGAN | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Blind super-resolution trained on synthetic camera degradation |
| 856 | waifu2x-ncnn-vulkan | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Zero-Python Vulkan C++ super-resolution CLI binary |
| 857 | Real-CUGAN | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Lightweight anime line-art preserving 2x/3x/4x upscaler |
| 858 | Anime4K | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Real-time GLSL/HLSL shader upscaling running inside mpv and MPC |
| 859 | AMD FidelityFX Super Resolution | Open Source (MIT) | Windows, Ubuntu/Linux | Spatial/temporal edge-adaptive upscaling shader (FSR 1/2/3) |
| 860 | NVIDIA RTX Video Super Resolution | Freeware | Windows | Tensor-core driver-level streaming video de-artifacting & upscale |
| 861 | NVIDIA RTX Video HDR | Freeware | Windows | Real-time AI SDR-to-HDR10 tone expansion in browsers and players |
| 862 | DAIN-App | Open Source / Donationware | Windows, Ubuntu/Linux | Depth-aware optical flow video frame interpolation GUI |
| 863 | rife-ncnn-vulkan | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Portable Vulkan C++ RIFE frame interpolation binary |
| 864 | OpenAI Whisper | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Multilingual 99-language robust ASR transformer reference |
| 865 | whisper.cpp | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android, iOS | Pure C/C++ zero-dependency quantized GGML Whisper inference |
| 866 | WhisperX | Open Source (BSD-4) | Windows, Ubuntu/Linux, macOS | Forced phoneme alignment + pyannote speaker diarization for ASR |
| 867 | Insanely Fast Whisper | Open Source (MIT) | Ubuntu/Linux, Windows | FlashAttention-2 batched Whisper pipeline transcribing hours in secs |
| 868 | Meta Demucs | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Hybrid Transformer waveform+spectrogram 4/6-stem music separator |
| 869 | Deezer Spleeter | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Fast TensorFlow 2/4/5-stem source separation library |
| 870 | AudioSep | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Text-prompted open-domain audio source extraction model |
| 871 | Lalal.ai | Commercial | Web / Desktop | Orion/Phoenix neural audio stem splitter and voice cleaner |
| 872 | Moises AI | Freemium / Commercial | Web / Desktop | AI stem separation, chord detection, and smart metronome |
| 873 | Suno | Freemium / Commercial | Web (Cross-Platform) | Full-song vocal + instrumental neural audio generation |
| 874 | Udio | Freemium / Commercial | Web (Cross-Platform) | High-fidelity multi-genre neural music generation and stem extend |
| 875 | Stability Stable Audio | Open Source / Commercial | Windows, Ubuntu/Linux, macOS | Diffusion transformer generating 44.1kHz stereo variable-length audio |
| 876 | Suno Bark | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Transformer text-to-audio generating speech, laughs, and SFX |
| 877 | Coqui XTTS-v2 | Open Source (CPML) | Windows, Ubuntu/Linux, macOS | 3-second reference clip multilingual zero-shot voice cloning |
| 878 | Fish Speech | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS | Dual-AR multilingual TTS with fast zero-shot voice cloning |
| 879 | F5-TTS | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Flow-matching non-autoregressive natural prosody voice synthesis |
| 880 | RVC (Retrieval Voice Conversion) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Real-time timbre-transfer singing/dialogue voice conversion |
| 881 | Kokoro TTS | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | 82M-parameter ultra-fast natural TTS running on CPU or edge |
| 882 | Piper TTS | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android | ONNX VITS offline local neural TTS running faster than real time |
| 883 | StyleTTS2 | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Style-diffusion expressive human-level speech synthesis |
| 884 | HeyGen | Commercial | Web (Cross-Platform) | Lip-synced photorealistic AI avatar presenter and video translator |
| 885 | Synthesia | Commercial | Web (Cross-Platform) | Enterprise script-to-presenter studio with 140+ voice languages |
| 886 | D-ID | Commercial | Web / API | Real-time streaming talking-head animation from single still portrait |
| 887 | LivePortrait | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | Stitching/retargeting portrait expression transfer at high FPS |
| 888 | SadTalker | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Audio-driven 3D motion coefficients animating single face images |
| 889 | Wav2Lip | Open Source (Academic) | Windows, Ubuntu/Linux, macOS | Lip-sync discriminator video dubbing model matching target phonemes |
| 890 | MuseTalk | Open Source (MIT) | Windows, Ubuntu/Linux | Real-time latent-space high-res audio-driven lip-sync synthesis |
| 891 | Meta SAM 2 | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Promptable video segmentation and zero-shot object tracking |
| 892 | MatAnyone | Open Source (NTU S-Lab) | Windows, Ubuntu/Linux, macOS | Consistent memory-propagated human video alpha matting |
| 893 | Robust Video Matting (RVM) | Open Source (GPLv3) | Windows, Ubuntu/Linux, macOS | Recurrent ConvGRU green-screenless video alpha matting at 4K |
| 894 | rembg | Open Source (MIT) | Windows, Ubuntu/Linux, macOS | U2-Net / BiRefNet / ISNet CLI and Python background removal |
| 895 | IOPaint (Lama Cleaner) | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Local LaMa/SDXL image inpainting and watermark/object eraser UI |
| 896 | ONNX Runtime | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android, iOS | Cross-platform DirectML/CoreML/NNAPI/CUDA inference engine |
| 897 | ncnn | Open Source (BSD-3) | Windows, Ubuntu/Linux, macOS, Android, iOS | Tencent high-performance Vulkan neural inference library for mobile/PC |
| 898 | C2PA Content Credentials (c2patool) | Open Source (Apache-2.0/MIT) | Windows, Ubuntu/Linux, macOS | Cryptographic JUMBF provenance manifest signing and verification |
| 899 | OpenVINO | Open Source (Apache-2.0) | Windows, Ubuntu/Linux, macOS | Intel CPU/iGPU/NPU quantized inference toolkit for local media AI |
| 900 | llama.cpp (Multimodal) | Open Source (MIT) | Windows, Ubuntu/Linux, macOS, Android, iOS | Quantized GGUF local edge orchestration and vision-prompt copilot |

### 2.10 Android & iOS Mobile Studios (#901 - #1000)

| # | Software | License | Platforms | Key R&D Benchmark & Pattern |
| :--- | :--- | :--- | :--- | :--- |
| 901 | CapCut Mobile | Freemium / Commercial | Android, iOS | Mobile-first multi-track NLE, auto-captions, optical flow slow-mo |
| 902 | LumaFusion Mobile | Commercial | Android, iOS | 6-video/6-audio track mobile pro NLE, ProRes/XML, LUT grading |
| 903 | KineMaster | Freemium / Commercial | Android, iOS | Frame-accurate touch keyframing, chroma key, mobile asset store |
| 904 | Alight Motion | Freemium / Commercial | Android, iOS | Mobile vector + bitmap keyframes, custom bezier easing curves |
| 905 | Node Video | Freemium / Commercial | Android, iOS | Mobile node-style compositing, 3D camera and saber glow FX |
| 906 | VN Video Editor (VlogNow) | Freemium / Commercial | Android, iOS | Zero-watermark mobile NLE supporting custom .cube LUT import |
| 907 | InShot | Freemium / Commercial | Android, iOS | Fast aspect-ratio canvas formatting, speed ramps, sticker timeline |
| 908 | VivaVideo | Freemium / Commercial | Android, iOS | Consumer mobile slideshow/vlog editor with template transitions |
| 909 | Filmora Mobile | Freemium / Commercial | Android, iOS | Mobile beat-sync auto-cut and AI dynamic caption templates |
| 910 | PowerDirector Mobile | Freemium / Commercial | Android, iOS | 4K hardware export, stabilizer, and multi-track blend modes |
| 911 | YouCut | Freemium / Commercial | Android, iOS | Lightweight no-watermark social cutter with fast transcoding |
| 912 | VideoShow | Freemium / Commercial | Android, iOS | Touch dubbing, doodle-on-video, and compressed social export |
| 913 | GoPro Quik | Freemium / Commercial | Android, iOS | Action-cam Horizon Leveling, telemetry overlays, beat auto-edits |
| 914 | Splice | Freemium / Commercial | Android, iOS | Clean vertical timeline with precision speed curves and chroma key |
| 915 | Mojo | Freemium / Commercial | Android, iOS | Animated kinetic typography templates for Reels and Stories |
| 916 | Lightricks Videoleap | Freemium / Commercial | Android, iOS | Layer blending, keyframe masks, and generative AI video filters |
| 917 | Lightricks Photoleap | Freemium / Commercial | Android, iOS | Mobile double-exposure compositor with AI outpainting |
| 918 | Lightricks Motionleap | Freemium / Commercial | Android, iOS | Path-driven still-photo cinemagraph loop animator |
| 919 | Lightricks Beatleap | Freemium / Commercial | iOS | Audio-transient-synced automatic clip cutting for iOS |
| 920 | Adobe Premiere Rush Mobile | Freemium / Commercial | Android, iOS | Cross-device Creative Cloud 4-track rough-cut mobile NLE |
| 921 | DaVinci Resolve for iPad | Freemium / Commercial | iOS (iPadOS) | Metal-accelerated Cut and Color pages with iCloud/Blackmagic Cloud |
| 922 | Final Cut Pro for iPad | Commercial | iOS (iPadOS) | Apple Pencil Live Drawing, jog wheel, and ProRes multi-cam sync |
| 923 | iMovie for iOS | Freeware | iOS | Magic Movie auto-assembly and Storyboards on iPhone/iPad |
| 924 | Apple Clips | Freeware | iOS | Live Titles voice-to-caption and TrueDepth AR scene recording |
| 925 | VITA | Freeware | Android, iOS | Trend-driven mobile vlog templates, LUTs, and speed ramping |
| 926 | Tempo | Freemium / Commercial | Android, iOS | Beat-matched face-swap and short-form music video editor |
| 927 | Funimate | Freemium / Commercial | Android, iOS | Keyframed transition FX community editor for short clips |
| 928 | WeVideo Mobile | Freemium / Commercial | Android, iOS | Cloud-synced school and mobile storyboarding video editor |
| 929 | Filmr | Freemium / Commercial | Android, iOS | Minimalist swipe-based vertical mobile trimmer and AR camera |
| 930 | Prequel | Freemium / Commercial | Android, iOS | Retro VHS, film grain, and prism aesthetic mobile color grading |
| 931 | VSCO | Freemium / Commercial | Android, iOS | Film-emulation RAW photo and video color presets with split-tone |
| 932 | Snapseed | Freeware | Android, iOS | Selective control points (U-Point), non-destructive mobile RAW stack |
| 933 | Adobe Lightroom Mobile | Freemium / Commercial | Android, iOS | Mobile DNG HDR capture, masking, and cloud catalog sync |
| 934 | Adobe Photoshop Express | Freemium / Commercial | Android, iOS | Quick mobile retouching, blemish healing, and collage layouts |
| 935 | Picsart | Freemium / Commercial | Android, iOS | Layer sticker/cutout editor with batch social remix templates |
| 936 | Polarr Mobile | Freemium / Commercial | Android, iOS | QR-code shareable custom color grading LUT filters and curves |
| 937 | Darkroom | Freemium / Commercial | iOS | Zero-import Apple Photos RAW/ProRAW curves, color, and 4K video |
| 938 | Halide Mark II | Commercial | iOS | Manual RAW/ProRAW camera with focus peaking, waveforms, Process Zero |
| 939 | Spectre Camera | Commercial | iOS | Computational AI long-exposure stabilizer for iPhone light trails |
| 940 | ProCam | Commercial | iOS | Manual shutter, ISO, TIFF/RAW, and 4K60 high-bitrate mobile capture |
| 941 | Open Camera | Open Source (GPLv3) | Android | Manual Camera2 API exposure/ISO/RAW DNG and external mic control |
| 942 | FiLMiC Pro | Commercial | Android, iOS | Log gamma profiles, false color, zebras, and anamorphic desqueeze |
| 943 | Blackmagic Camera | Freeware | Android, iOS | Free cinema UI with ProRes/H.265, timecode, and Cloud sync |
| 944 | Lux Kino | Commercial | iOS | Instant Apple Log LUT bake-in and AutoMotion 180-degree shutter |
| 945 | Protake | Freemium / Commercial | Android, iOS | Mobile cinema camera with ALEXA-style look presets and waveform |
| 946 | mcpro24fps | Commercial | Android | Deep Camera2 API cinema app exposing 10-bit HLG, Log, and LUTs |
| 947 | MotionCam Pro | Commercial | Android | Direct CinemaDNG RAW video burst capture from Android sensor |
| 948 | Procreate | Commercial | iOS (iPadOS) | 120Hz Valkyrie GPU brush engine with time-lapse and CMYK |
| 949 | Procreate Dreams | Commercial | iOS (iPadOS) | Performing real-time touch keyframe animation and cel flipbook |
| 950 | ToonSquid | Commercial | iOS (iPadOS) | Vector + raster 2D rigging, bone deformers, and frame animation |
| 951 | RoughAnimator | Commercial | Android, iOS | Lightweight hand-drawn frame-by-frame cel animation with lip-sync |
| 952 | FlipaClip | Freemium / Commercial | Android, iOS | Accessible onion-skin flipbook animation with multi-layer audio |
| 953 | ibis Paint X | Freemium / Commercial | Android, iOS | 15,000+ brushes, vector rulers, and automatic stroke recording |
| 954 | MediBang Paint Mobile | Freemium / Commercial | Android, iOS | Touch comic panel creation synced to desktop cloud projects |
| 955 | Infinite Painter | Freemium / Commercial | Android, iOS | Low-latency mobile brush physics, perspective guides, PSD export |
| 956 | Infinite Design | Freemium / Commercial | Android | Infinite-canvas mobile vector Bezier path and symmetry studio |
| 957 | Sketchbook Mobile | Freeware | Android, iOS | Full-screen mobile Copic-palette sketching with layer blend modes |
| 958 | Tayasui Sketches | Freemium / Commercial | Android, iOS | Realistic watercolor wet-on-wet mobile illustration engine |
| 959 | Nomad Sculpt | Commercial | Android, iOS | Full PBR 3D sculpting, voxel remesher, and vertex painting on tablets |
| 960 | Forger | Commercial | iOS (iPadOS) | Maxon tablet 3D sculpting and polygon modeling synced to ZBrush |
| 961 | Shapr3D | Freemium / Commercial | iOS (iPadOS) | Parasolid CAD modeling designed natively for Apple Pencil |
| 962 | Prisma3D | Freemium / Commercial | Android | Mobile 3D modeling, rigging, and keyframe rendering on Android |
| 963 | BandLab Mobile | Freeware | Android, iOS | Free 16-track mobile DAW with cloud collab, mastering, and Looper |
| 964 | Apple GarageBand (iOS) | Freeware | iOS | Touch Instruments, Live Loops, and 32-track mobile AUv3 DAW |
| 965 | FL Studio Mobile | Commercial | Android, iOS | Low-overhead mobile synth, step sequencer, and mixer engine |
| 966 | Steinberg Cubasis 3 | Commercial | Android, iOS | Unlimited audio/MIDI tracks, AUv3/IAA hosting, and Cubase export |
| 967 | Logic Pro for iPad | Commercial | iOS (iPadOS) | Play Surfaces, Beat Breaker, Stem Splitter, and Sample Alchemy |
| 968 | n-Track Studio Mobile | Freemium / Commercial | Android, iOS | Multitrack mobile DAW with step sequencer and VocalTune |
| 969 | Audio Evolution Mobile Studio | Commercial | Android, iOS | USB-audio multi-channel OTG recording and Toneboosters DSP |
| 970 | Koala Sampler | Commercial | Android, iOS | Zero-friction MPC-style mobile beat sampler with stem separation |
| 971 | BeatMaker 3 | Commercial | iOS (iPadOS) | Hardware-style mobile sampler workstation with AUv3 routing |
| 972 | AUM - Audio Mixer | Commercial | iOS | Modular AUv3 audio/MIDI routing matrix and multi-bus recorder |
| 973 | Loopy Pro | Commercial | iOS | Customizable touch performance looper and AUv3 audio host |
| 974 | Drambo | Commercial | iOS | Modular Elektron-style groovebox and synth rack on iOS |
| 975 | KORG Gadget | Commercial | iOS | 40+ compact mobile synth/drum gadgets in unified sequencer |
| 976 | Caustic 3 | Freeware / Commercial | Android, iOS | Lightweight rack-based mobile synthesizer running on low-RAM Android |
| 977 | WaveEditor | Freemium / Commercial | Android | Mobile waveform editing, spectral view, and LADSPA/FFmpeg tools |
| 978 | Lexis Audio Editor | Freemium / Commercial | Android, iOS | Quick mobile trim, normalize, noise-reduction, and 10-band EQ |
| 979 | Dolby On | Freeware | Android, iOS | Automatic spatial EQ, de-noise, and dynamic compression voice/music |
| 980 | Moises Mobile | Freemium / Commercial | Android, iOS | Mobile AI stem isolation, pitch shift, and tempo change |
| 981 | MX Player | Freemium / Commercial | Android, iOS | HW/HW+/SW multi-core mobile decoder with swipe gestures |
| 982 | Nova Video Player | Open Source (Apache-2.0) | Android | MediaCodec + FFmpeg fallback player with SMB/SFTP network scraper |
| 983 | VLC for Mobile | Open Source (GPLv2/MPL) | Android, iOS | Cross-mobile demuxer supporting PiP, equalizer, and SMB streams |
| 984 | mpv-android | Open Source (MIT/GPL) | Android | libmpv + GPU Vulkan/OpenGL ES hardware video player for Android |
| 985 | Infuse for iOS | Freemium / Commercial | iOS | iPhone/iPad Dolby Vision player with Trakt sync and Plex/NAS mount |
| 986 | nPlayer | Commercial | Android, iOS | DTS/Dolby hardware-accelerated player with WebDAV/SMB casting |
| 987 | Outplayer | Freemium / Commercial | iOS | Clean native iOS mpv-powered player with HDR and PiP |
| 988 | Seal | Open Source (GPLv3) | Android | Material You yt-dlp Android wrapper with foreground service queue |
| 989 | YTDLnis | Open Source (GPLv3) | Android | Granular per-item audio/video format matrix and filename templates |
| 990 | NewPipe | Open Source (GPLv3) | Android | Lightweight Android extractor and background player without GMS |
| 991 | LibreTube | Open Source (GPLv3) | Android | Piped-API privacy-focused Android streamer and offline downloader |
| 992 | Grayjay | Source-Available | Android | Plugin-driven unified creator streamer with local offline cache |
| 993 | AZ Screen Recorder | Freemium / Commercial | Android | MediaProjection API + internal audio capture with floating pill HUD |
| 994 | XRecorder | Freemium / Commercial | Android | Low-RAM Android screen recorder with bitrate/FPS quick-tile toggles |
| 995 | Mobizen | Freemium / Commercial | Android, iOS | Clean mobile game capture with facecam and instant clip trim |
| 996 | ADV Screen Recorder | Freeware | Android | Lightweight draw-on-screen Android MediaProjection capture tool |
| 997 | Streamlabs Mobile | Freemium / Commercial | Android, iOS | Mobile IRL RTMP/SRT streamer with disconnect protection |
| 998 | PRISM Live Studio Mobile | Freeware | Android, iOS | Dual-cam mobile broadcasting with AR overlays and chat widget |
| 999 | Remini Mobile | Freemium / Commercial | Android, iOS | Cloud/edge mobile face-restoration with A/B swipe-line diff |
| 1000 | Lensa AI | Freemium / Commercial | Android, iOS | Mobile portrait retouching, magic avatars, and depth blur |

---

## 3. Feature Gap Comparison Table (Industry Baseline vs. PSD Studio Pro)

Cross-referencing all 1,000 cataloged tools exposes fragmentation: pro desktop suites lack built-in downloaders, GIF/MP3 micro-utilities, and SHA-256 verification; open-source tools are split across separate binaries; and mobile apps rarely share deterministic project schemas or hash verification with desktop workstations.

| Capability / Module | Commercial Desktop NLEs (e.g., Resolve, Premiere) | Open-Source Desktop Stack (e.g., Kdenlive, mpv, yt-dlp, OBS) | Mobile Studios (e.g., CapCut, LumaFusion, KineMaster) | PSD Studio Pro (Desktop + Mobile) | Gap Closure Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Multi-Aspect Video NLE (IMAX 1.43/1.90, 2.39, 16:9, 9:16) | Full timeline; cloud/project locks | Strong via MLT/FFmpeg; uneven UI | Strong 9:16; weak cinema ratios | Unified `ITimelineEngine` + `MobileAspectMode` across desktop & mobile | **Closed** |
| Node VFX, LUTs & Color Grading | Deep DAG / Lumetri; heavy VRAM | Split across Natron / Blender / OCIO | Preset filters; rare OCIO/node graphs | `INodeCompositor` + `.cube` LUT registry + GPU shader bridge | **Closed** |
| 2D/3D Animation & MoCap Rigging | External apps (Maya/AE/MotionBuilder) | Blender Grease Pencil + Rigify | Separate 2D/3D apps (Procreate/Nomad) | `IAnimationEngine` + `IMoCapEngine` + unified ease curves | **Closed** |
| Spatial Audio, DAW & Parametric EQ | Separate DAW (Pro Tools / Fairlight) | Ardour / Audacity / JACK / PipeWire | GarageBand / FL Studio Mobile only | `IAudioDspGraph` + `ISpatialRenderer` + mobile EQ bridge | **Closed** |
| Universal Image Converter & FX | Separate Photoshop / Lightroom | GIMP + ImageMagick + libvips CLI | Separate Snapseed / Picsart | `ImageConverterAndEffectsService` + `MobileImageFxProcessor` | **Closed** |
| Pro Player & A-B Loop Repeat | Basic timeline loop only | mpv / MPC-BE / Haruna (per-app) | Rare loop-segment markers in players | Dedicated Pro Player with exact A-B Loop Repeat (Desktop + Mobile) | **Implemented** |
| Video-to-GIF & MP3 Audio Extractor | Multi-step render queue export | Separate FFmpeg / Shutter Encoder | Online converters or paywalled export | One-click `palettegen` GIF & 320kbps MP3 extractor in studio | **Implemented** |
| Text Watermark Burn-In | Manual title overlay layer setup | FFmpeg `drawtext` / ImageMagick CLI | Branded app watermark by default | User-controlled non-destructive & export-time Text Watermark Burn-In | **Implemented** |
| MediaInfo & SHA-256 Integrity Inspector | Separate checksum/probe tools (ShotPut) | Separate MediaInfo + sha256sum CLI | Virtually absent on consumer mobile apps | Built-in FFprobe stream probe + SHA-256 hash verification | **Implemented** |
| Recent Projects History & Portable Mode | Registry/user-dir locked catalogs | Per-app XDG/INI MRU lists | Cloud account lock-in | `RecentProjectsService` + Portable `.\config\` + mobile MRU store | **Implemented** |
| Per-Item Online Download Queue | Absent (manual browser tools) | yt-dlp / Parabolic / N_m3u8DL-RE | Seal / YTDLnis (Android only) | `IDownloaderService` + `MobileDownloader` chunked Android stream | **Closed** |
| Screen Recorder & Live Capture | Absent or basic webcam capture | OBS Studio / ShareX / Kooha | AZ Screen Recorder / iOS ReplayKit | `ICaptureService` + FFmpeg/DXGI/MediaProjection pipeline | **Closed** |
| AI Media & C2PA Provenance | Cloud credits / locked ecosystems | ComfyUI / Whisper / c2patool CLI | Cloud-only subscription filters | `IAiMediaPipeline` + `FutureMedia2050Service` C2PA signing | **Closed** |
| Low-RAM Constraint Support (2-4 GB) | 16-32 GB RAM recommended | Varies; Blender/Kdenlive heavy | Optimized per app; no desktop parity | `ChunkedMediaBuffer` (`minSdk 23`) + `<= 1/8` heap tile caps | **Closed** |
| Live OS Theme & Responsive Breakpoints | Fixed dark grading chrome | Qt/GTK themes; weak small-screen fit | Fixed mobile portrait/landscape | `IThemeRegistry` (1,000+ themes) + `IExperienceModeService` | **Closed** |

---

## 4. Highlight of the 5 Implemented Cross-Platform Features

To eliminate switching between standalone utilities during production, review, and archival delivery, PSD Studio Pro implements five cross-platform capabilities engineered consistently across Desktop (**Windows**, **Ubuntu/Linux**, **macOS** target architecture) and Mobile (**Android `minSdk 23+`**, **iOS/iPadOS** target architecture).

### 4.1 A-B Loop Repeat
- **Problem Solved:** Editors, colorists, musicians, and QA reviewers repeatedly scrub back over transition seams, lip-sync offsets, and audio breaths.
- **Desktop Implementation:** Wired inside [MainWindow.xaml.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Desktop/MainWindow.xaml.cs#L1480-L1509) via `_abLoopA`, `_abLoopB`, `ProPlayerSetA_Click`, `ProPlayerSetB_Click`, and `ProPlayerClearAB_Click`, with real-time position clamping in `UpdateProPlayerSeek()` so playback seeks back to `A` as soon as `Position >= B`.
- **Cross-Platform Parity:** Defined on Android in [MobileStudioEngine.kt](file:///p:/prabhu/projects/git/PSD%20studio%20pro/mobile/PSDStudio.Android/app/src/main/java/com/psdtechnologies/studiopro/MobileStudioEngine.kt#L55-L56) via `abLoopStartMs` and `abLoopEndMs` driving ExoPlayer/Media3 seek boundaries, with equivalent `AVPlayer` periodic boundary observer semantics on iOS and `libmpv` `ab-loop-a`/`ab-loop-b` parity on Linux/macOS.

### 4.2 Video-to-GIF / Audio Extractor
- **Problem Solved:** Creators frequently need shareable palette-optimized GIF previews or clean 320 kbps MP3 audio stems without launching a full NLE render queue.
- **Desktop Implementation:** Implemented in [MediaEngine.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Media/MediaEngine.cs#L149-L175) and wired in [MainWindow.xaml.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Desktop/MainWindow.xaml.cs#L1511-L1529):
  - `ConvertVideoToGifAsync(...)`: Invokes FFmpeg with `lanczos` scaling, clamped FPS (`5-30`), and two-stage `split[s0][s1];[s0]palettegen[p];[s1][p]paletteuse` dithering for crisp, artifact-free animated GIFs.
  - `ExtractAudioMp3Async(...)`: Strips video (`-vn`) and encodes audio via `libmp3lame` with clamped bitrate (`32-320 kbps`).
- **Cross-Platform Parity:** Shares identical parameter bounds (`fps`, `width`, `bitrateKbps`) across Windows/Linux/macOS FFmpeg pipelines, Android MediaExtractor/MediaCodec & FFmpegKit workers, and iOS `AVAssetExportSession` / `ImageIO` (`CGImageDestination`) exporters.

### 4.3 Text Watermark Burn-In
- **Problem Solved:** Client review cuts, dailies, and social drafts require customizable ownership or timecode text watermarks burned directly into frames without permanent alteration of source masters.
- **Cross-Platform Pipeline:**
  - **Desktop (Windows / Linux / macOS):** Non-destructive live preview overlay paired with deterministic FFmpeg `drawtext` filtergraph burn-in (font family, size, opacity, drop-shadow, and safe-zone corner anchoring) during master or proxy export.
  - **Mobile (Android / iOS):** Hardware-composited overlay burn-in using Android `Canvas` / Media3 Transformer `OverlayEffect` on `minSdk 23+` and CoreAnimation `AVVideoCompositionCoreAnimationTool` on iOS, preserving identical anchor coordinates and opacity tokens.

### 4.4 MediaInfo / SHA-256 Integrity Inspector
- **Problem Solved:** Post-production offloads, archival ingest, and download verification require both deep stream telemetry and cryptographic tamper/corruption checks.
- **Desktop Implementation:** `MediaEngine.ComputeFileSha256(string filePath)` in [MediaEngine.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Media/MediaEngine.cs#L177-L182) streams file bytes through `SHA256.HashData` for lowercase hex digests, paired with `App.MediaEngine.ProbeAsync(input)` in `InspectSha256_Click` ([MainWindow.xaml.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Desktop/MainWindow.xaml.cs#L1531-L1542)) reporting video codec, dimensions, FPS, audio codec, channels, and sample rate.
- **Cross-Platform Parity:** Android implements `MobileStudioEngine.computeSha256Hex` in [MobileStudioEngine.kt](file:///p:/prabhu/projects/git/PSD%20studio%20pro/mobile/PSDStudio.Android/app/src/main/java/com/psdtechnologies/studiopro/MobileStudioEngine.kt#L63-L66) alongside `MediaMetadataRetriever` / `MediaExtractor` track inspection; iOS maps directly to `CryptoKit.SHA256` and `AVURLAsset` track inspection.

### 4.5 Recent Projects History
- **Problem Solved:** Multi-project editors lose time locating recent `.psdproj` timelines across local SSDs, portable USB drives, and mobile storage.
- **Desktop Implementation:** Managed by `RecentProjectsService` initialized in [App.xaml.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Desktop/App.xaml.cs#L22-L53) using `PathResolver.SettingsDirectory` so Portable Mode keeps MRU history self-contained inside `.\config\`, and consumed in [MainWindow.xaml.cs](file:///p:/prabhu/projects/git/PSD%20studio%20pro/src/PSDStudioPro.Desktop/MainWindow.xaml.cs#L330-L345) with instant re-open and missing-path resilience.
- **Cross-Platform Parity:** Mirrors identical JSON MRU schema (`projectName`, `path`, `lastOpenedUtc`, `aspectMode`) across Windows, Linux XDG config, macOS Application Support, Android `SharedPreferences`/app-private JSON, and iOS `UserDefaults`/App Group containers.

