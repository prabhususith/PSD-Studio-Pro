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
}
