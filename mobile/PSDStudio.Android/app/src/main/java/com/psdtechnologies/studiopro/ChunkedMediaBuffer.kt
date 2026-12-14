package com.psdtechnologies.studiopro

import java.io.InputStream
import java.io.OutputStream

/**
 * Chunked low-memory streaming buffer for Xiaomi Redmi Note 4 (Snapdragon 625, 2GB-4GB RAM).
 * Processes media streams in bounded chunks without loading entire files into heap.
 */
class ChunkedMediaBuffer(val chunkSizeBytes: Int = DEFAULT_CHUNK_BYTES) {
    init {
        require(chunkSizeBytes in MIN_CHUNK_BYTES..MAX_CHUNK_BYTES) {
            "Chunk size must be between $MIN_CHUNK_BYTES and $MAX_CHUNK_BYTES bytes."
        }
    }

    fun copyChunked(input: InputStream, output: OutputStream, onChunkProcessed: ((Long) -> Unit)? = null): Long {
        val buffer = ByteArray(chunkSizeBytes)
        var totalBytes = 0L
        while (true) {
            val read = input.read(buffer)
            if (read <= 0) break
            output.write(buffer, 0, read)
            totalBytes += read
            onChunkProcessed?.invoke(totalBytes)
        }
        output.flush()
        return totalBytes
    }

    companion object {
        const val MIN_CHUNK_BYTES = 16 * 1024
        const val DEFAULT_CHUNK_BYTES = 128 * 1024
        const val MAX_CHUNK_BYTES = 512 * 1024

        fun computeSafeBitmapCacheBytes(maxHeapBytes: Long): Int {
            val eighth = (maxHeapBytes / 8L).coerceAtLeast(4L * 1024L * 1024L)
            return eighth.coerceAtMost(32L * 1024L * 1024L).toInt()
        }
    }
}
