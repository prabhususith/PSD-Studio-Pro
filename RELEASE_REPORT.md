# PSD Studio Pro - Release & Verification Report

**Author & Organization:** Prabhu Kannan (PSD Technologies)  
**Support Email:** prabhukannanmail@gmail.com  
**Version:** 1.0.0

---

## Deliverables Summary

- **Windows Single-File x64:** `dist/PSDStudioPro.exe` (PE Machine `0x8664`)
- **Windows Portable x64:** `dist/PSDStudioPro-Portable-win-x64.zip` (includes `doLocalConf.xml`, `shared/`, `tools/`)
- **Windows Portable ARM64:** `dist/PSDStudioPro-Portable-win-arm64.zip` (PE Machine `0xAA64`)
- **Windows Installer:** `dist/installer/Install-PSDStudioPro.ps1` and `dist/installer/PSDStudioPro.iss`
- **Android Mobile Studio (Redmi Note 4):** `dist/apk/PSDStudioPro-RedmiNote4.apk` (`minSdk 23`, signed Release APK)
- **Engineering Handbook PDF:** `dist/PSD_Studio_Pro_Engineering_Handbook.pdf`
- **Verification Report PDF:** `dist/PSD_Studio_Pro_Verification_Report.pdf`

## Asset & Test Coverage

- **Themes:** 1,050 curated UI themes in `shared/themes/themes.index.json`
- **Cinema LUTs & VFX:** 520 presets + `.cube` LUTs in `shared/presets/luts/`
- **Delivery Profiles:** 520 IMAX/DCP/Social profiles in `shared/presets/delivery/`
- **Audio DSP & Dubbing:** 520 presets in `shared/presets/audio/`
- **Animation & Rigs:** 520 templates in `shared/presets/animation/`
- **Localization & Shortcuts:** 2,170 entries in `shared/localization/`
- **Automated Tests:** 5,009+ xUnit test cases + Android JUnit release unit tests
