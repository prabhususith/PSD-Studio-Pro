package com.psdtechnologies.studiopro

enum class MobileExperienceMode {
    Basic,
    Moderate,
    Recommended,
    Advanced
}

enum class MobileAspectMode(val label: String, val ratio: Double) {
    Imax143("IMAX 1.43:1", 1.43),
    Imax190("IMAX 1.90:1", 1.90),
    Scope239("Scope 2.39:1", 2.39),
    Landscape169("YouTube 16:9", 16.0 / 9.0),
    Vertical916("Reels/Shorts 9:16", 9.0 / 16.0),
    Portrait45("Social 4:5", 4.0 / 5.0),
    Square11("Square 1:1", 1.0)
}

class MobileStudioEngine {
    var currentMode: MobileExperienceMode = MobileExperienceMode.Recommended
        private set

    var currentAspect: MobileAspectMode = MobileAspectMode.Vertical916

    fun setExperienceMode(mode: MobileExperienceMode) {
        currentMode = mode
    }

    fun getEnabledModules(mode: MobileExperienceMode = currentMode): List<String> {
        val base = mutableListOf("Trim & Split", "Reels/Shorts 9:16", "Quick Downloader", "Hardware Player")
        if (mode.ordinal >= MobileExperienceMode.Moderate.ordinal) {
            base += listOf("Multi-Track Timeline", "Auto-Captions", "Audio EQ & Ducking", "Batch Converter")
        }
        if (mode.ordinal >= MobileExperienceMode.Recommended.ordinal) {
            base += listOf("2D Keyframe Animation", "Dubbing Recorder", "Image Studio", "1,000+ Themes")
        }
        if (mode == MobileExperienceMode.Advanced) {
            base += listOf("Spatial 3D Mixer", "31-Band EQ", "ACES Color LUTs", "AI Studio Bridge")
        }
        return base
    }

    fun resolveMobileExportSize(aspect: MobileAspectMode, longEdge: Int = 1920): Pair<Int, Int> {
        val safeEdge = ((longEdge.coerceAtLeast(128)) / 2) * 2
        return if (aspect.ratio >= 1.0) {
            val h = ((safeEdge / aspect.ratio) / 2.0).toInt().coerceAtLeast(64) * 2
            safeEdge to h
        } else {
            val w = ((safeEdge * aspect.ratio) / 2.0).toInt().coerceAtLeast(64) * 2
            w to safeEdge
        }
    }

    var abLoopStartMs: Long? = null
    var abLoopEndMs: Long? = null

    fun evaluateKeyframeEase(t: Double): Double {
        val x = t.coerceIn(0.0, 1.0)
        return if (x < 0.5) 2.0 * x * x else 1.0 - Math.pow(-2.0 * x + 2.0, 2.0) / 2.0
    }

    fun computeSha256Hex(bytes: ByteArray): String {
        val digest = java.security.MessageDigest.getInstance("SHA-256").digest(bytes)
        return digest.joinToString("") { "%02x".format(it) }
    }
}
