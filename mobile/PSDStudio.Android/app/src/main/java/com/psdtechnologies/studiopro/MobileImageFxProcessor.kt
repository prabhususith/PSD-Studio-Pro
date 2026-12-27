package com.psdtechnologies.studiopro

import android.content.ContentValues
import android.content.Context
import android.graphics.Bitmap
import android.os.Build
import android.os.Environment
import android.provider.MediaStore
import java.io.File
import java.io.FileOutputStream
import java.io.OutputStream
import kotlin.math.floor

enum class ImageFxEffect(val label: String) {
    NONE("Original"),
    GRAYSCALE("Grayscale"),
    SEPIA("Sepia"),
    INVERT("Invert"),
    WARM_CINEMA("WarmCinema"),
    COOL_CYBER("CoolCyber"),
    SHARPEN("Sharpen"),
    BOX_BLUR("Blur"),
    VIGNETTE("Vignette"),
    EMBOSS("Emboss"),
    FILM_GRAIN("FilmGrain")
}

enum class ImageExportFormat(val extension: String, val mimeType: String) {
    PNG("png", "image/png"),
    JPEG("jpg", "image/jpeg"),
    WEBP("webp", "image/webp")
}

/**
 * Pure Android Bitmap / IntArray pixel processor for low-RAM devices (Redmi Note 4, minSdk 23).
 * Core pixel operations work directly on ARGB_8888 IntArrays for zero-overhead processing and JVM testing.
 */
object MobileImageFxProcessor {

    fun applyEffect(source: Bitmap, effect: ImageFxEffect): Bitmap {
        val width = source.width
        val height = source.height
        val pixels = IntArray(width * height)
        source.getPixels(pixels, 0, width, 0, 0, width, height)
        val processed = applyEffectToPixels(pixels, width, height, effect)
        return Bitmap.createBitmap(processed, width, height, Bitmap.Config.ARGB_8888)
    }

    fun rotate90(source: Bitmap): Bitmap {
        val width = source.width
        val height = source.height
        val pixels = IntArray(width * height)
        source.getPixels(pixels, 0, width, 0, 0, width, height)
        val rotated = rotate90Pixels(pixels, width, height)
        return Bitmap.createBitmap(rotated, height, width, Bitmap.Config.ARGB_8888)
    }

    fun flipHorizontal(source: Bitmap): Bitmap {
        val width = source.width
        val height = source.height
        val pixels = IntArray(width * height)
        source.getPixels(pixels, 0, width, 0, 0, width, height)
        val flipped = flipHorizontalPixels(pixels, width, height)
        return Bitmap.createBitmap(flipped, width, height, Bitmap.Config.ARGB_8888)
    }

    fun flipVertical(source: Bitmap): Bitmap {
        val width = source.width
        val height = source.height
        val pixels = IntArray(width * height)
        source.getPixels(pixels, 0, width, 0, 0, width, height)
        val flipped = flipVerticalPixels(pixels, width, height)
        return Bitmap.createBitmap(flipped, width, height, Bitmap.Config.ARGB_8888)
    }

    fun upscale2x(source: Bitmap): Bitmap {
        val width = source.width
        val height = source.height
        val pixels = IntArray(width * height)
        source.getPixels(pixels, 0, width, 0, 0, width, height)
        val upscaled = upscale2xBilinearPixels(pixels, width, height)
        return Bitmap.createBitmap(upscaled, width * 2, height * 2, Bitmap.Config.ARGB_8888)
    }

    fun applyEffectToPixels(
        pixels: IntArray,
        width: Int,
        height: Int,
        effect: ImageFxEffect
    ): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        if (effect == ImageFxEffect.NONE) {
            return pixels.copyOf()
        }
        when (effect) {
            ImageFxEffect.SHARPEN -> return sharpenPixels(pixels, width, height)
            ImageFxEffect.BOX_BLUR -> return boxBlurPixels(pixels, width, height)
            ImageFxEffect.VIGNETTE -> return vignettePixels(pixels, width, height)
            ImageFxEffect.EMBOSS -> return embossPixels(pixels, width, height)
            ImageFxEffect.FILM_GRAIN -> return filmGrainPixels(pixels, width, height)
            else -> Unit
        }

        val out = IntArray(width * height)
        for (i in 0 until width * height) {
            val c = pixels[i]
            val a = (c ushr 24) and 0xFF
            val r = (c ushr 16) and 0xFF
            val g = (c ushr 8) and 0xFF
            val b = c and 0xFF

            val nr: Int
            val ng: Int
            val nb: Int
            when (effect) {
                ImageFxEffect.GRAYSCALE -> {
                    val lum = (0.299 * r + 0.587 * g + 0.114 * b).toInt().coerceIn(0, 255)
                    nr = lum
                    ng = lum
                    nb = lum
                }
                ImageFxEffect.SEPIA -> {
                    nr = (0.393 * r + 0.769 * g + 0.189 * b).toInt().coerceIn(0, 255)
                    ng = (0.349 * r + 0.686 * g + 0.168 * b).toInt().coerceIn(0, 255)
                    nb = (0.272 * r + 0.534 * g + 0.131 * b).toInt().coerceIn(0, 255)
                }
                ImageFxEffect.INVERT -> {
                    nr = 255 - r
                    ng = 255 - g
                    nb = 255 - b
                }
                ImageFxEffect.WARM_CINEMA -> {
                    nr = (r * 1.12 + 12.0).toInt().coerceIn(0, 255)
                    ng = (g * 1.02 + 4.0).toInt().coerceIn(0, 255)
                    nb = (b * 0.86 - 6.0).toInt().coerceIn(0, 255)
                }
                ImageFxEffect.COOL_CYBER -> {
                    nr = (r * 0.85).toInt().coerceIn(0, 255)
                    ng = (g * 1.04 + 6.0).toInt().coerceIn(0, 255)
                    nb = (b * 1.18 + 14.0).toInt().coerceIn(0, 255)
                }
                ImageFxEffect.NONE,
                ImageFxEffect.SHARPEN,
                ImageFxEffect.BOX_BLUR,
                ImageFxEffect.VIGNETTE,
                ImageFxEffect.EMBOSS,
                ImageFxEffect.FILM_GRAIN -> {
                    nr = r
                    ng = g
                    nb = b
                }
            }
            out[i] = (a shl 24) or (nr shl 16) or (ng shl 8) or nb
        }
        return out
    }

    /**
     * Applies a 3x3 box blur to ARGB_8888 pixels while preserving alpha.
     */
    fun boxBlurPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        for (y in 0 until height) {
            for (x in 0 until width) {
                var sumR = 0
                var sumG = 0
                var sumB = 0
                for (dy in -1..1) {
                    val sy = (y + dy).coerceIn(0, height - 1)
                    for (dx in -1..1) {
                        val sx = (x + dx).coerceIn(0, width - 1)
                        val c = pixels[sy * width + sx]
                        sumR += (c ushr 16) and 0xFF
                        sumG += (c ushr 8) and 0xFF
                        sumB += c and 0xFF
                    }
                }
                val a = (pixels[y * width + x] ushr 24) and 0xFF
                out[y * width + x] = (a shl 24) or ((sumR / 9) shl 16) or ((sumG / 9) shl 8) or (sumB / 9)
            }
        }
        return out
    }

    /**
     * Applies a radial vignette darkening toward the frame corners while preserving alpha.
     */
    fun vignettePixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        val cx = (width - 1).coerceAtLeast(1) / 2.0
        val cy = (height - 1).coerceAtLeast(1) / 2.0
        for (y in 0 until height) {
            val dy = (y - cy) / cy
            for (x in 0 until width) {
                val dx = (x - cx) / cx
                val distSq = dx * dx + dy * dy
                val factor = (1.0 - 0.55 * distSq).coerceIn(0.25, 1.0)
                val c = pixels[y * width + x]
                val a = (c ushr 24) and 0xFF
                val r = (((c ushr 16) and 0xFF) * factor).toInt().coerceIn(0, 255)
                val g = (((c ushr 8) and 0xFF) * factor).toInt().coerceIn(0, 255)
                val b = ((c and 0xFF) * factor).toInt().coerceIn(0, 255)
                out[y * width + x] = (a shl 24) or (r shl 16) or (g shl 8) or b
            }
        }
        return out
    }

    /**
     * Applies a 3x3 directional emboss convolution with a 128 mid-gray offset.
     */
    fun embossPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        for (y in 0 until height) {
            val yUp = (y - 1).coerceAtLeast(0)
            val yDown = (y + 1).coerceAtMost(height - 1)
            for (x in 0 until width) {
                val xLeft = (x - 1).coerceAtLeast(0)
                val xRight = (x + 1).coerceAtMost(width - 1)

                val tl = pixels[yUp * width + xLeft]
                val top = pixels[yUp * width + x]
                val left = pixels[y * width + xLeft]
                val center = pixels[y * width + x]
                val right = pixels[y * width + xRight]
                val bottom = pixels[yDown * width + x]
                val br = pixels[yDown * width + xRight]

                val a = (center ushr 24) and 0xFF
                val r = (128 - 2 * ((tl ushr 16) and 0xFF) - ((top ushr 16) and 0xFF) -
                    ((left ushr 16) and 0xFF) + ((center ushr 16) and 0xFF) +
                    ((right ushr 16) and 0xFF) + ((bottom ushr 16) and 0xFF) +
                    2 * ((br ushr 16) and 0xFF)).coerceIn(0, 255)
                val g = (128 - 2 * ((tl ushr 8) and 0xFF) - ((top ushr 8) and 0xFF) -
                    ((left ushr 8) and 0xFF) + ((center ushr 8) and 0xFF) +
                    ((right ushr 8) and 0xFF) + ((bottom ushr 8) and 0xFF) +
                    2 * ((br ushr 8) and 0xFF)).coerceIn(0, 255)
                val b = (128 - 2 * (tl and 0xFF) - (top and 0xFF) -
                    (left and 0xFF) + (center and 0xFF) +
                    (right and 0xFF) + (bottom and 0xFF) +
                    2 * (br and 0xFF)).coerceIn(0, 255)

                out[y * width + x] = (a shl 24) or (r shl 16) or (g shl 8) or b
            }
        }
        return out
    }

    /**
     * Applies deterministic pseudo-random film grain noise while preserving alpha.
     */
    fun filmGrainPixels(pixels: IntArray, width: Int, height: Int, intensity: Int = 18): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val safeIntensity = intensity.coerceIn(0, 64)
        val out = IntArray(width * height)
        val span = safeIntensity * 2 + 1
        for (i in 0 until width * height) {
            val hash = ((i * 1103515245 + 12345) ushr 16) and 0x7FFF
            val delta = (hash % span) - safeIntensity
            val c = pixels[i]
            val a = (c ushr 24) and 0xFF
            val r = (((c ushr 16) and 0xFF) + delta).coerceIn(0, 255)
            val g = (((c ushr 8) and 0xFF) + delta).coerceIn(0, 255)
            val b = ((c and 0xFF) + delta).coerceIn(0, 255)
            out[i] = (a shl 24) or (r shl 16) or (g shl 8) or b
        }
        return out
    }

    /**
     * Adjusts brightness (-255..255) and contrast (e.g. 1.0f = neutral) on ARGB_8888 pixels.
     */
    fun adjustBrightnessContrast(
        pixels: IntArray,
        width: Int,
        height: Int,
        brightness: Int,
        contrast: Float
    ): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val cFactor = contrast.coerceAtLeast(0f)
        val out = IntArray(width * height)
        for (i in 0 until width * height) {
            val c = pixels[i]
            val a = (c ushr 24) and 0xFF
            val r = ((((c ushr 16) and 0xFF) - 128f) * cFactor + 128f + brightness).toInt().coerceIn(0, 255)
            val g = ((((c ushr 8) and 0xFF) - 128f) * cFactor + 128f + brightness).toInt().coerceIn(0, 255)
            val b = (((c and 0xFF) - 128f) * cFactor + 128f + brightness).toInt().coerceIn(0, 255)
            out[i] = (a shl 24) or (r shl 16) or (g shl 8) or b
        }
        return out
    }

    fun sharpenPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        for (y in 0 until height) {
            val yUp = (y - 1).coerceAtLeast(0)
            val yDown = (y + 1).coerceAtMost(height - 1)
            for (x in 0 until width) {
                val xLeft = (x - 1).coerceAtLeast(0)
                val xRight = (x + 1).coerceAtMost(width - 1)

                val center = pixels[y * width + x]
                val up = pixels[yUp * width + x]
                val down = pixels[yDown * width + x]
                val left = pixels[y * width + xLeft]
                val right = pixels[y * width + xRight]

                val a = (center ushr 24) and 0xFF
                val r = (5 * ((center ushr 16) and 0xFF) -
                    ((up ushr 16) and 0xFF) -
                    ((down ushr 16) and 0xFF) -
                    ((left ushr 16) and 0xFF) -
                    ((right ushr 16) and 0xFF)).coerceIn(0, 255)
                val g = (5 * ((center ushr 8) and 0xFF) -
                    ((up ushr 8) and 0xFF) -
                    ((down ushr 8) and 0xFF) -
                    ((left ushr 8) and 0xFF) -
                    ((right ushr 8) and 0xFF)).coerceIn(0, 255)
                val b = (5 * (center and 0xFF) -
                    (up and 0xFF) -
                    (down and 0xFF) -
                    (left and 0xFF) -
                    (right and 0xFF)).coerceIn(0, 255)

                out[y * width + x] = (a shl 24) or (r shl 16) or (g shl 8) or b
            }
        }
        return out
    }

    fun rotate90Pixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val newWidth = height
        val out = IntArray(width * height)
        for (y in 0 until height) {
            for (x in 0 until width) {
                val dstX = height - 1 - y
                val dstY = x
                out[dstY * newWidth + dstX] = pixels[y * width + x]
            }
        }
        return out
    }

    fun flipHorizontalPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        for (y in 0 until height) {
            val rowOffset = y * width
            for (x in 0 until width) {
                out[rowOffset + (width - 1 - x)] = pixels[rowOffset + x]
            }
        }
        return out
    }

    fun flipVerticalPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        val out = IntArray(width * height)
        for (y in 0 until height) {
            val srcOffset = y * width
            val dstOffset = (height - 1 - y) * width
            System.arraycopy(pixels, srcOffset, out, dstOffset, width)
        }
        return out
    }

    fun upscale2xBilinearPixels(pixels: IntArray, width: Int, height: Int): IntArray {
        require(pixels.size >= width * height) { "Pixel array smaller than width * height" }
        if (width <= 0 || height <= 0) return IntArray(0)
        val newW = width * 2
        val newH = height * 2
        val out = IntArray(newW * newH)

        for (ny in 0 until newH) {
            val sy = if (newH > 1) ny.toFloat() * (height - 1) / (newH - 1) else 0f
            val y0 = floor(sy).toInt().coerceIn(0, height - 1)
            val y1 = (y0 + 1).coerceAtMost(height - 1)
            val wy = sy - y0

            for (nx in 0 until newW) {
                val sx = if (newW > 1) nx.toFloat() * (width - 1) / (newW - 1) else 0f
                val x0 = floor(sx).toInt().coerceIn(0, width - 1)
                val x1 = (x0 + 1).coerceAtMost(width - 1)
                val wx = sx - x0

                val c00 = pixels[y0 * width + x0]
                val c10 = pixels[y0 * width + x1]
                val c01 = pixels[y1 * width + x0]
                val c11 = pixels[y1 * width + x1]

                val a = bilinearChannel(c00 ushr 24, c10 ushr 24, c01 ushr 24, c11 ushr 24, wx, wy)
                val r = bilinearChannel(c00 ushr 16, c10 ushr 16, c01 ushr 16, c11 ushr 16, wx, wy)
                val g = bilinearChannel(c00 ushr 8, c10 ushr 8, c01 ushr 8, c11 ushr 8, wx, wy)
                val b = bilinearChannel(c00, c10, c01, c11, wx, wy)

                out[ny * newW + nx] = (a shl 24) or (r shl 16) or (g shl 8) or b
            }
        }
        return out
    }

    private fun bilinearChannel(
        c00: Int,
        c10: Int,
        c01: Int,
        c11: Int,
        wx: Float,
        wy: Float
    ): Int {
        val v00 = (c00 and 0xFF).toFloat()
        val v10 = (c10 and 0xFF).toFloat()
        val v01 = (c01 and 0xFF).toFloat()
        val v11 = (c11 and 0xFF).toFloat()
        val top = v00 + (v10 - v00) * wx
        val bottom = v01 + (v11 - v01) * wx
        return (top + (bottom - top) * wy).toInt().coerceIn(0, 255)
    }

    fun saveToDownloads(
        context: Context,
        bitmap: Bitmap,
        format: ImageExportFormat,
        baseName: String = "psd_fx"
    ): String {
        val cleanBase = baseName.replace(Regex("[^a-zA-Z0-9._-]"), "_").ifBlank { "psd_fx" }
        val fileName = "${cleanBase}_${System.currentTimeMillis()}.${format.extension}"
        val quality = if (format == ImageExportFormat.PNG) 100 else 92
        val compressFormat = resolveCompressFormat(format)

        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            val values = ContentValues().apply {
                put(MediaStore.Downloads.DISPLAY_NAME, fileName)
                put(MediaStore.Downloads.MIME_TYPE, format.mimeType)
                put(MediaStore.Downloads.RELATIVE_PATH, "${Environment.DIRECTORY_DOWNLOADS}/PSDStudioPro")
                put(MediaStore.Downloads.IS_PENDING, 1)
            }
            val resolver = context.contentResolver
            val uri = resolver.insert(MediaStore.Downloads.EXTERNAL_CONTENT_URI, values)
                ?: throw IllegalStateException("Unable to create MediaStore download entry")
            resolver.openOutputStream(uri)?.use { out ->
                compressBitmap(bitmap, compressFormat, quality, out)
            } ?: throw IllegalStateException("Unable to open output stream for $uri")
            values.clear()
            values.put(MediaStore.Downloads.IS_PENDING, 0)
            resolver.update(uri, values, null, null)
            return "Downloads/PSDStudioPro/$fileName"
        }

        @Suppress("DEPRECATION")
        val publicDownloads = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DOWNLOADS)
        val targetDir = File(publicDownloads, "PSDStudioPro")
        val dirReady = targetDir.exists() || targetDir.mkdirs()
        val finalDir = if (dirReady && targetDir.canWrite()) {
            targetDir
        } else {
            File(context.getExternalFilesDir(Environment.DIRECTORY_DOWNLOADS), "PSDStudioPro").apply { mkdirs() }
        }
        val outFile = File(finalDir, fileName)
        FileOutputStream(outFile).use { out ->
            compressBitmap(bitmap, compressFormat, quality, out)
        }
        return outFile.absolutePath
    }

    private fun compressBitmap(
        bitmap: Bitmap,
        format: Bitmap.CompressFormat,
        quality: Int,
        out: OutputStream
    ) {
        if (!bitmap.compress(format, quality, out)) {
            throw IllegalStateException("Bitmap compression failed for format $format")
        }
        out.flush()
    }

    fun addTextWatermark(bitmap: Bitmap, text: String): Bitmap {
        val out = bitmap.copy(Bitmap.Config.ARGB_8888, true)
        val canvas = android.graphics.Canvas(out)
        val paint = android.graphics.Paint(android.graphics.Paint.ANTI_ALIAS_FLAG).apply {
            color = android.graphics.Color.argb(210, 229, 169, 60)
            textSize = (out.width * 0.05f).coerceIn(18f, 96f)
            isFakeBoldText = true
        }
        canvas.drawText(text, 24f, out.height - 28f, paint)
        return out
    }

    /**
     * Computes top/bottom matte bar height in pixels for a 2.39:1 cinema letterbox frame.
     * Returns 0 if the source is already at or wider than the target aspect ratio.
     */
    fun computeCinemaLetterboxBarHeight(
        width: Int,
        height: Int,
        targetAspect: Float = 2.39f
    ): Int {
        if (width <= 0 || height <= 0 || targetAspect <= 0f) return 0
        val aspect = targetAspect.toDouble()
        if (width.toDouble() / height.toDouble() >= aspect) return 0
        val activeHeight = width.toDouble() / aspect
        return ((height - activeHeight) / 2.0).toInt().coerceAtLeast(0)
    }

    fun addCinemaLetterboxFrame(
        bitmap: Bitmap,
        label: String = "PSD STUDIO PRO IMAX"
    ): Bitmap {
        val out = bitmap.copy(Bitmap.Config.ARGB_8888, true)
        val canvas = android.graphics.Canvas(out)
        val w = out.width.toFloat()
        val h = out.height.toFloat()
        val barHeight = computeCinemaLetterboxBarHeight(out.width, out.height)

        if (barHeight > 0) {
            val mattePaint = android.graphics.Paint().apply {
                color = android.graphics.Color.BLACK
                style = android.graphics.Paint.Style.FILL
            }
            canvas.drawRect(0f, 0f, w, barHeight.toFloat(), mattePaint)
            canvas.drawRect(0f, h - barHeight.toFloat(), w, h, mattePaint)
        }

        if (label.isNotBlank()) {
            val textPaint = android.graphics.Paint(android.graphics.Paint.ANTI_ALIAS_FLAG).apply {
                color = android.graphics.Color.argb(185, 229, 169, 60)
                textSize = (w * 0.022f).coerceIn(12f, 34f)
                letterSpacing = 0.08f
                isFakeBoldText = true
            }
            val margin = (w * 0.025f).coerceIn(14f, 40f)
            val textWidth = textPaint.measureText(label)
            val x = (w - textWidth - margin).coerceAtLeast(margin)
            val y = if (barHeight >= textPaint.textSize + 10f) {
                h - (barHeight - textPaint.textSize) / 2f - 2f
            } else {
                h - margin * 0.6f
            }
            canvas.drawText(label, x, y, textPaint)
        }
        return out
    }

    @Suppress("DEPRECATION")
    private fun resolveCompressFormat(format: ImageExportFormat): Bitmap.CompressFormat {
        return when (format) {
            ImageExportFormat.PNG -> Bitmap.CompressFormat.PNG
            ImageExportFormat.JPEG -> Bitmap.CompressFormat.JPEG
            ImageExportFormat.WEBP -> {
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
                    Bitmap.CompressFormat.WEBP_LOSSY
                } else {
                    Bitmap.CompressFormat.WEBP
                }
            }
        }
    }
}
