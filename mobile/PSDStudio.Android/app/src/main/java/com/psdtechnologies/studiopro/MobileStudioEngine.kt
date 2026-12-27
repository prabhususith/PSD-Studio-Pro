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

    /**
     * Generates a C2PA-compatible provenance manifest JSON payload for the given media label and SHA-256 hash.
     */
    fun signC2paProvenanceJson(mediaLabel: String, sha256: String): String {
        val safeLabel = escapeJson(mediaLabel.ifBlank { "untitled_media" })
        val safeHash = escapeJson(sha256.trim())
        return """
            {
              "claim_generator": "PSD Studio Pro Mobile",
              "format": "c2pa.manifest.v1",
              "title": "$safeLabel",
              "assertions": [
                {
                  "label": "c2pa.hash.data",
                  "data": {
                    "alg": "sha256",
                    "hash": "$safeHash"
                  }
                }
              ]
            }
        """.trimIndent()
    }

    /**
     * Exports subtitle text as a standard .SRT cue block spanning 00:00:00,000 to [durationSec].
     */
    fun exportSrtSubtitle(text: String, durationSec: Double): String {
        val cleanText = text.trim().ifEmpty { "PSD Studio Pro Subtitle" }
        val totalMs = (durationSec.coerceAtLeast(0.1) * 1000.0).toLong()
        val endTimestamp = formatSrtTimestamp(totalMs)
        return "1\n00:00:00,000 --> $endTimestamp\n$cleanText\n"
    }

    /**
     * Maps input dialogue text to sequential lip-sync viseme tokens for avatar / ADR alignment.
     */
    fun mapLipSyncPhonemes(text: String): List<Pair<String, String>> {
        val result = mutableListOf<Pair<String, String>>()
        for (ch in text) {
            val viseme = when (ch.uppercaseChar()) {
                'M', 'B', 'P' -> "MBP"
                'F', 'V' -> "FV"
                'O' -> "O"
                'U', 'W', 'Q' -> "WQ"
                'A', 'I' -> "AI"
                'E' -> "E"
                'L' -> "L"
                in 'A'..'Z' -> "etc"
                else -> "REST"
            }
            result += ch.toString() to viseme
        }
        return result
    }

    /**
     * Parses a natural-language studio Copilot prompt into an (action, arg) pair.
     */
    fun parseCopilotCommand(prompt: String): Pair<String, String> {
        val trimmed = prompt.trim()
        if (trimmed.isEmpty()) return "NOOP" to ""
        val lower = trimmed.lowercase()

        return when {
            lower.startsWith("trim") -> "TRIM" to trimmed.substring(4).trim()
            lower.contains("blur") -> "APPLY_FX" to "BOX_BLUR"
            lower.contains("vignette") -> "APPLY_FX" to "VIGNETTE"
            lower.contains("emboss") -> "APPLY_FX" to "EMBOSS"
            lower.contains("grain") -> "APPLY_FX" to "FILM_GRAIN"
            lower.contains("grayscale") -> "APPLY_FX" to "GRAYSCALE"
            lower.contains("sepia") -> "APPLY_FX" to "SEPIA"
            lower.contains("invert") -> "APPLY_FX" to "INVERT"
            lower.contains("sharpen") -> "APPLY_FX" to "SHARPEN"
            lower.contains("srt") || lower.contains("subtitle") -> {
                val arg = trimmed.replace(Regex("(?i)^(export\\s+)?(srt|subtitle)\\s*"), "").trim()
                "EXPORT_SRT" to arg.ifEmpty { "PSD Studio Pro Subtitle" }
            }
            lower.contains("c2pa") || lower.contains("provenance") || lower.startsWith("sign") -> {
                val arg = trimmed.replace(Regex("(?i)^(sign\\s+)?(c2pa|provenance)?\\s*"), "").trim()
                "SIGN_C2PA" to arg.ifEmpty { "studio_export" }
            }
            lower.startsWith("download ") -> "DOWNLOAD" to trimmed.substring(9).trim()
            lower.startsWith("theme ") -> "SET_THEME" to trimmed.substring(6).trim()
            lower.startsWith("aspect ") -> "SET_ASPECT" to trimmed.substring(7).trim()
            else -> "UNKNOWN" to trimmed
        }
    }

    private fun formatSrtTimestamp(totalMs: Long): String {
        val ms = totalMs % 1000L
        val totalSec = totalMs / 1000L
        val sec = totalSec % 60L
        val totalMin = totalSec / 60L
        val min = totalMin % 60L
        val hrs = totalMin / 60L
        return "%02d:%02d:%02d,%03d".format(hrs, min, sec, ms)
    }

    private fun escapeJson(value: String): String {
        return value
            .replace("\\", "\\\\")
            .replace("\"", "\\\"")
            .replace("\n", "\\n")
            .replace("\r", "\\r")
            .replace("\t", "\\t")
    }
}
