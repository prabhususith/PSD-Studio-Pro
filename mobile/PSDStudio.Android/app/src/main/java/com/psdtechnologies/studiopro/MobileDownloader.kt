package com.psdtechnologies.studiopro

import android.content.ContentValues
import android.content.Context
import android.net.Uri
import android.os.Build
import android.os.Environment
import android.provider.MediaStore
import java.io.BufferedInputStream
import java.io.ByteArrayOutputStream
import java.io.File
import java.io.FileOutputStream
import java.net.HttpURLConnection
import java.net.URI
import java.net.URL

data class DownloadResult(
    val success: Boolean,
    val outputPath: String,
    val bytesDownloaded: Long,
    val errorMessage: String? = null,
    val outputUri: Uri? = null,
    val mimeType: String? = null
)

/**
 * Chunked media downloader and HTML stream extractor for low-RAM Android devices (Redmi Note 4).
 * Uses ChunkedMediaBuffer + HttpURLConnection to stream media without buffering whole files in heap.
 */
class MobileDownloader(
    private val buffer: ChunkedMediaBuffer = ChunkedMediaBuffer()
) {

    fun downloadToDownloads(
        context: Context,
        mediaUrl: String,
        preferredFileName: String? = null,
        onProgress: ((downloadedBytes: Long, totalBytes: Long) -> Unit)? = null
    ): DownloadResult {
        var connection: HttpURLConnection? = null
        return try {
            val url = URL(mediaUrl.trim())
            connection = (url.openConnection() as HttpURLConnection).apply {
                instanceFollowRedirects = true
                connectTimeout = 15_000
                readTimeout = 30_000
                requestMethod = "GET"
                setRequestProperty("User-Agent", USER_AGENT)
            }
            val code = connection.responseCode
            if (code !in 200..299) {
                return DownloadResult(false, "", 0L, "HTTP $code: ${connection.responseMessage}")
            }

            val totalBytes = connection.contentLength.toLong()
            val contentType = connection.contentType.orEmpty().lowercase()
            val defaultExt = when {
                contentType.contains("audio/mpeg") || mediaUrl.contains(".mp3", ignoreCase = true) -> "mp3"
                contentType.contains("audio/mp4") || mediaUrl.contains(".m4a", ignoreCase = true) -> "m4a"
                contentType.contains("mpegurl") || mediaUrl.contains(".m3u8", ignoreCase = true) -> "m3u8"
                contentType.contains("webm") || mediaUrl.contains(".webm", ignoreCase = true) -> "webm"
                else -> "mp4"
            }
            val fileName = deriveFileName(mediaUrl, preferredFileName, defaultExt)
            val mimeType = resolveMimeType(fileName, contentType)

            var downloaded = 0L
            BufferedInputStream(connection.inputStream).use { input ->
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
                    val values = ContentValues().apply {
                        put(MediaStore.Downloads.DISPLAY_NAME, fileName)
                        put(MediaStore.Downloads.MIME_TYPE, mimeType)
                        put(MediaStore.Downloads.RELATIVE_PATH, "${Environment.DIRECTORY_DOWNLOADS}/PSDStudioPro")
                        put(MediaStore.Downloads.IS_PENDING, 1)
                    }
                    val resolver = context.contentResolver
                    val uri = resolver.insert(MediaStore.Downloads.EXTERNAL_CONTENT_URI, values)
                        ?: return DownloadResult(false, "", 0L, "Failed to create MediaStore download entry")
                    resolver.openOutputStream(uri)?.use { output ->
                        downloaded = buffer.copyChunked(input, output) { bytes ->
                            onProgress?.invoke(bytes, totalBytes)
                        }
                    } ?: return DownloadResult(false, "", 0L, "Failed to open MediaStore output stream")
                    values.clear()
                    values.put(MediaStore.Downloads.IS_PENDING, 0)
                    resolver.update(uri, values, null, null)
                    return DownloadResult(
                        success = true,
                        outputPath = "Downloads/PSDStudioPro/$fileName",
                        bytesDownloaded = downloaded,
                        outputUri = uri,
                        mimeType = mimeType
                    )
                } else {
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
                    FileOutputStream(outFile).use { output ->
                        downloaded = buffer.copyChunked(input, output) { bytes ->
                            onProgress?.invoke(bytes, totalBytes)
                        }
                    }
                    return DownloadResult(
                        success = true,
                        outputPath = outFile.absolutePath,
                        bytesDownloaded = downloaded,
                        mimeType = mimeType
                    )
                }
            }
        } catch (ex: Exception) {
            DownloadResult(false, "", 0L, ex.localizedMessage ?: ex.javaClass.simpleName)
        } finally {
            connection?.disconnect()
        }
    }

    fun sniffEmbeddedLinks(pageUrl: String): List<String> {
        var connection: HttpURLConnection? = null
        return try {
            val url = URL(pageUrl.trim())
            connection = (url.openConnection() as HttpURLConnection).apply {
                instanceFollowRedirects = true
                connectTimeout = 15_000
                readTimeout = 20_000
                requestMethod = "GET"
                setRequestProperty("User-Agent", USER_AGENT)
            }
            val code = connection.responseCode
            if (code !in 200..299) {
                return emptyList()
            }
            val htmlBytes = ByteArrayOutputStream()
            val chunk = ByteArray(16 * 1024)
            var total = 0
            connection.inputStream.use { input ->
                while (total < MAX_HTML_SNIFF_BYTES) {
                    val read = input.read(chunk)
                    if (read <= 0) break
                    val allowed = (MAX_HTML_SNIFF_BYTES - total).coerceAtMost(read)
                    htmlBytes.write(chunk, 0, allowed)
                    total += allowed
                }
            }
            val html = htmlBytes.toString(Charsets.UTF_8.name())
            extractEmbeddedMediaLinks(html, pageUrl)
        } catch (_: Exception) {
            emptyList()
        } finally {
            connection?.disconnect()
        }
    }

    companion object {
        private const val MAX_HTML_SNIFF_BYTES = 2 * 1024 * 1024
        private const val USER_AGENT = "PSDStudioPro-Android/1.0"

        private val ABSOLUTE_MEDIA_REGEX = Regex(
            """https?://[^\s"'<>\\]+?\.(?:m3u8|mp4)(?:\?[^\s"'<>\\]*)?""",
            RegexOption.IGNORE_CASE
        )
        private val PROTOCOL_REL_MEDIA_REGEX = Regex(
            """(?<![a-zA-Z0-9:])//[^\s"'<>\\]+?\.(?:m3u8|mp4)(?:\?[^\s"'<>\\]*)?""",
            RegexOption.IGNORE_CASE
        )
        private val QUOTED_RELATIVE_MEDIA_REGEX = Regex(
            """["']([^"'\s<>]+\.(?:m3u8|mp4)(?:\?[^"'\s<>]*)?)["']""",
            RegexOption.IGNORE_CASE
        )

        fun extractEmbeddedMediaLinks(html: String, baseUrl: String? = null): List<String> {
            if (html.isBlank()) return emptyList()
            val normalized = html
                .replace("\\/", "/")
                .replace("&amp;", "&")

            val results = LinkedHashSet<String>()

            ABSOLUTE_MEDIA_REGEX.findAll(normalized).forEach { match ->
                results.add(match.value)
            }

            PROTOCOL_REL_MEDIA_REGEX.findAll(normalized).forEach { match ->
                val resolved = resolveUrl(match.value, baseUrl)
                if (resolved != null) results.add(resolved)
            }

            QUOTED_RELATIVE_MEDIA_REGEX.findAll(normalized).forEach { match ->
                val candidate = match.groupValues[1]
                if (!candidate.startsWith("http://", ignoreCase = true) &&
                    !candidate.startsWith("https://", ignoreCase = true)
                ) {
                    val resolved = resolveUrl(candidate, baseUrl)
                    if (resolved != null) results.add(resolved)
                }
            }

            return results.toList()
        }

        private fun resolveUrl(candidate: String, baseUrl: String?): String? {
            if (candidate.startsWith("http://", ignoreCase = true) ||
                candidate.startsWith("https://", ignoreCase = true)
            ) {
                return candidate
            }
            if (baseUrl.isNullOrBlank()) return null
            return try {
                val baseUri = URI(baseUrl.trim())
                if (candidate.startsWith("//")) {
                    val scheme = baseUri.scheme ?: "https"
                    "$scheme:$candidate"
                } else {
                    baseUri.resolve(candidate).toString()
                }
            } catch (_: Exception) {
                null
            }
        }

        fun deriveFileName(
            mediaUrl: String,
            preferredFileName: String? = null,
            defaultExt: String = "mp4"
        ): String {
            val raw = if (!preferredFileName.isNullOrBlank()) {
                preferredFileName.trim()
            } else {
                val pathPart = mediaUrl.substringBefore('?').substringBefore('#')
                pathPart.substringAfterLast('/').ifBlank { "psd_media_${System.currentTimeMillis()}.$defaultExt" }
            }
            val sanitized = raw.replace(Regex("[^a-zA-Z0-9._-]"), "_")
            return if (sanitized.contains('.')) sanitized else "$sanitized.$defaultExt"
        }

        private fun resolveMimeType(fileName: String, contentType: String): String {
            val lower = fileName.lowercase()
            return when {
                lower.endsWith(".mp3") -> "audio/mpeg"
                lower.endsWith(".m4a") -> "audio/mp4"
                lower.endsWith(".m3u8") -> "application/vnd.apple.mpegurl"
                lower.endsWith(".webm") -> "video/webm"
                lower.endsWith(".mp4") -> "video/mp4"
                contentType.isNotBlank() -> contentType.substringBefore(';').trim()
                else -> "application/octet-stream"
            }
        }
    }
}
