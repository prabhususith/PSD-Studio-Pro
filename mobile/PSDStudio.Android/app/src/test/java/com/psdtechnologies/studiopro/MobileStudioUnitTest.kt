package com.psdtechnologies.studiopro

import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.ByteArrayInputStream
import java.io.ByteArrayOutputStream

class MobileStudioUnitTest {
    @Test
    fun chunkedBuffer_streamsWithoutLoadingWholePayload() {
        val payload = ByteArray(1024 * 1024) { (it % 127).toByte() }
        val buffer = ChunkedMediaBuffer(64 * 1024)
        val out = ByteArrayOutputStream()
        var callbacks = 0

        val total = buffer.copyChunked(ByteArrayInputStream(payload), out) {
            callbacks++
        }

        assertEquals(payload.size.toLong(), total)
        assertTrue(callbacks >= 16)
        assertEquals(payload.size, out.toByteArray().size)
    }

    @Test
    fun mobileEngine_switchesModesAndResolvesAspects() {
        val engine = MobileStudioEngine()
        assertEquals(12, engine.getEnabledModules(MobileExperienceMode.Recommended).size)
        assertEquals(16, engine.getEnabledModules(MobileExperienceMode.Advanced).size)
        assertEquals(4, engine.getEnabledModules(MobileExperienceMode.Basic).size)

        val (w, h) = engine.resolveMobileExportSize(MobileAspectMode.Vertical916, 1920)
        assertEquals(1080, w)
        assertEquals(1920, h)
    }

    @Test
    fun safeBitmapCache_staysBoundedForLowRamDevices() {
        val cap = ChunkedMediaBuffer.computeSafeBitmapCacheBytes(128L * 1024L * 1024L)
        assertEquals(16 * 1024 * 1024, cap)
    }

    @Test
    fun mobileEngine_computesSha256AndAbLoopState() {
        val engine = MobileStudioEngine()
        val hash = engine.computeSha256Hex("PSD Studio Pro".toByteArray())
        assertEquals(64, hash.length)
        engine.abLoopStartMs = 1000L
        engine.abLoopEndMs = 5000L
        assertEquals(1000L, engine.abLoopStartMs)
        assertEquals(5000L, engine.abLoopEndMs)
    }

    @Test
    fun imageFxProcessor_appliesColorAndSharpenEffects() {
        val src = intArrayOf(
            (0xFF shl 24) or (200 shl 16) or (100 shl 8) or 50,
            (0xFF shl 24) or (40 shl 16) or (80 shl 8) or 160,
            (0xFF shl 24) or (10 shl 16) or (20 shl 8) or 30,
            (0xFF shl 24) or (250 shl 16) or (240 shl 8) or 230
        )

        val gray = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.GRAYSCALE)
        val g0 = gray[0]
        assertEquals((g0 ushr 16) and 0xFF, (g0 ushr 8) and 0xFF)
        assertEquals((g0 ushr 8) and 0xFF, g0 and 0xFF)

        val inverted = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.INVERT)
        assertEquals(55, (inverted[0] ushr 16) and 0xFF)
        assertEquals(155, (inverted[0] ushr 8) and 0xFF)
        assertEquals(205, inverted[0] and 0xFF)

        val sepia = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.SEPIA)
        assertTrue(((sepia[0] ushr 16) and 0xFF) >= (sepia[0] and 0xFF))

        val warm = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.WARM_CINEMA)
        assertTrue(((warm[0] ushr 16) and 0xFF) > 200)

        val cool = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.COOL_CYBER)
        assertTrue((cool[1] and 0xFF) > 160)

        val sharp = MobileImageFxProcessor.applyEffectToPixels(src, 2, 2, ImageFxEffect.SHARPEN)
        assertEquals(4, sharp.size)
    }

    @Test
    fun imageFxProcessor_rotatesFlipsAndUpscales2x() {
        // 2x3 image:
        // [1, 2]
        // [3, 4]
        // [5, 6]
        val src = intArrayOf(1, 2, 3, 4, 5, 6)

        val rotated = MobileImageFxProcessor.rotate90Pixels(src, 2, 3)
        // Expected 3x2:
        // [5, 3, 1]
        // [6, 4, 2]
        assertEquals(listOf(5, 3, 1, 6, 4, 2), rotated.toList())

        val flipH = MobileImageFxProcessor.flipHorizontalPixels(src, 2, 3)
        assertEquals(listOf(2, 1, 4, 3, 6, 5), flipH.toList())

        val flipV = MobileImageFxProcessor.flipVerticalPixels(src, 2, 3)
        assertEquals(listOf(5, 6, 3, 4, 1, 2), flipV.toList())

        val whiteBlack = intArrayOf(
            (0xFF shl 24) or 0x000000,
            (0xFF shl 24) or 0xFFFFFF,
            (0xFF shl 24) or 0x000000,
            (0xFF shl 24) or 0xFFFFFF
        )
        val upscaled = MobileImageFxProcessor.upscale2xBilinearPixels(whiteBlack, 2, 2)
        assertEquals(16, upscaled.size)
        assertEquals(0xFF000000.toInt(), upscaled[0])
        assertEquals(0xFFFFFFFF.toInt(), upscaled[3])
    }

    @Test
    fun mobileDownloader_extractsEmbeddedM3u8AndMp4Links() {
        val html = """
            <html>
              <body>
                <script>
                  var hls = "https:\/\/cdn.example.com\/live\/master.m3u8?token=abc&amp;v=1";
                  var fallback = "//media.example.com/clips/intro.mp4";
                </script>
                <video src="/streams/trailer.mp4"></video>
                <source src="https://cdn.example.com/live/master.m3u8?token=abc&amp;v=1" />
              </body>
            </html>
        """.trimIndent()

        val links = MobileDownloader.extractEmbeddedMediaLinks(html, "https://www.example.com/watch/123")
        assertEquals(3, links.size)
        assertEquals("https://cdn.example.com/live/master.m3u8?token=abc&v=1", links[0])
        assertEquals("https://media.example.com/clips/intro.mp4", links[1])
        assertEquals("https://www.example.com/streams/trailer.mp4", links[2])

        assertEquals(
            "sample_clip.mp4",
            MobileDownloader.deriveFileName("https://example.com/videos/sample_clip.mp4?dl=1")
        )
    }

    @Test
    fun imageFxProcessor_computesCinemaLetterboxMatteBars() {
        // 1920x1080 (16:9) -> active 2.39:1 height is ~803 px -> barHeight = (1080 - 803.35) / 2 = 138 px
        val bar1080p = MobileImageFxProcessor.computeCinemaLetterboxBarHeight(1920, 1080)
        assertEquals(138, bar1080p)

        // 1200x900 (4:3) -> active 2.39:1 height is ~502 px -> barHeight = (900 - 502.09) / 2 = 198 px
        val bar43 = MobileImageFxProcessor.computeCinemaLetterboxBarHeight(1200, 900)
        assertEquals(198, bar43)

        // Already 2.39:1 or wider -> 0 px matte bars
        assertEquals(0, MobileImageFxProcessor.computeCinemaLetterboxBarHeight(2390, 1000))
        assertEquals(0, MobileImageFxProcessor.computeCinemaLetterboxBarHeight(2560, 1000))

        // Invalid dimensions -> 0
        assertEquals(0, MobileImageFxProcessor.computeCinemaLetterboxBarHeight(0, 1080))
    }

    @Test
    fun imageFxProcessor_appliesBlurVignetteEmbossGrainAndBrightnessContrast() {
        val src = intArrayOf(
            (0xFF shl 24) or (120 shl 16) or (120 shl 8) or 120,
            (0xFF shl 24) or (200 shl 16) or (100 shl 8) or 50,
            (0xFF shl 24) or (40 shl 16) or (80 shl 8) or 160,
            (0xFF shl 24) or (250 shl 16) or (240 shl 8) or 230,
            (0xFF shl 24) or (180 shl 16) or (180 shl 8) or 180,
            (0xFF shl 24) or (60 shl 16) or (90 shl 8) or 120,
            (0xFF shl 24) or (20 shl 16) or (40 shl 8) or 60,
            (0xFF shl 24) or (210 shl 16) or (190 shl 8) or 170,
            (0xFF shl 24) or (100 shl 16) or (150 shl 8) or 200
        )

        val blurred = MobileImageFxProcessor.applyEffectToPixels(src, 3, 3, ImageFxEffect.BOX_BLUR)
        assertEquals(9, blurred.size)
        assertEquals(0xFF, (blurred[4] ushr 24) and 0xFF)

        val vignette = MobileImageFxProcessor.applyEffectToPixels(src, 3, 3, ImageFxEffect.VIGNETTE)
        assertEquals(9, vignette.size)
        // Corner pixel (0,0) should be darkened relative to original
        assertTrue(((vignette[0] ushr 16) and 0xFF) < 120)

        val emboss = MobileImageFxProcessor.applyEffectToPixels(src, 3, 3, ImageFxEffect.EMBOSS)
        assertEquals(9, emboss.size)

        val grain = MobileImageFxProcessor.applyEffectToPixels(src, 3, 3, ImageFxEffect.FILM_GRAIN)
        assertEquals(9, grain.size)
        assertEquals(0xFF, (grain[0] ushr 24) and 0xFF)

        val adjusted = MobileImageFxProcessor.adjustBrightnessContrast(src, 3, 3, 20, 1.2f)
        assertEquals(9, adjusted.size)
        assertTrue(((adjusted[0] ushr 16) and 0xFF) > 120)
    }

    @Test
    fun mobileEngine_exportsSrtC2paPhonemesAndCopilotCommands() {
        val engine = MobileStudioEngine()

        val srt = engine.exportSrtSubtitle("Hello Studio", 12.5)
        assertTrue(srt.startsWith("1\n00:00:00,000 --> 00:00:12,500\nHello Studio"))

        val c2pa = engine.signC2paProvenanceJson("clip_01.mp4", "abcdef123456")
        assertTrue(c2pa.contains("\"claim_generator\": \"PSD Studio Pro Mobile\""))
        assertTrue(c2pa.contains("\"title\": \"clip_01.mp4\""))
        assertTrue(c2pa.contains("\"hash\": \"abcdef123456\""))

        val phonemes = engine.mapLipSyncPhonemes("Map")
        assertEquals(listOf("M" to "MBP", "a" to "AI", "p" to "MBP"), phonemes)

        assertEquals("APPLY_FX" to "BOX_BLUR", engine.parseCopilotCommand("apply box blur"))
        assertEquals("TRIM" to "0 10", engine.parseCopilotCommand("Trim 0 10"))
        assertEquals("SIGN_C2PA" to "reel.mp4", engine.parseCopilotCommand("sign c2pa reel.mp4"))
        assertEquals("EXPORT_SRT" to "Intro", engine.parseCopilotCommand("export srt Intro"))
    }
}
