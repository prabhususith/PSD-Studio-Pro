package com.psdtechnologies.studiopro

import android.Manifest
import android.content.ContentValues
import android.content.Intent
import android.content.pm.PackageManager
import android.graphics.Bitmap
import android.graphics.BitmapFactory
import android.graphics.Color
import android.media.MediaPlayer
import android.media.MediaRecorder
import android.media.audiofx.BassBoost
import android.media.audiofx.PresetReverb
import android.net.Uri
import android.os.Build
import android.os.Bundle
import android.os.CountDownTimer
import android.os.Environment
import android.provider.MediaStore
import android.view.View
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.Button
import android.widget.EditText
import android.widget.ImageView
import android.widget.LinearLayout
import android.widget.ProgressBar
import android.widget.ScrollView
import android.widget.Spinner
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.annotation.OptIn
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat
import androidx.core.content.FileProvider
import androidx.media3.common.MediaItem
import androidx.media3.common.PlaybackException
import androidx.media3.common.Player
import androidx.media3.common.util.UnstableApi
import androidx.media3.exoplayer.ExoPlayer
import androidx.media3.transformer.Composition
import androidx.media3.transformer.EditedMediaItem
import androidx.media3.transformer.ExportException
import androidx.media3.transformer.ExportResult
import androidx.media3.transformer.Transformer
import androidx.media3.ui.PlayerView
import com.google.android.material.tabs.TabLayout
import java.io.File
import java.io.FileInputStream
import java.io.FileOutputStream
import java.util.concurrent.Executors

enum class StudioTheme(
    val label: String,
    val bgHex: String,
    val surfaceHex: String,
    val accentHex: String,
    val textPrimaryHex: String,
    val textSecondaryHex: String
) {
    IMAX_OBSIDIAN_GOLD("IMAX Obsidian Gold", "#0B0D12", "#141821", "#E5A93C", "#F2F4F8", "#9AA4B5"),
    WINDOWS_LIGHT("Windows Light", "#F3F5F8", "#FFFFFF", "#0067C0", "#111827", "#4B5563"),
    CYBER_NEON("Cyber Neon", "#080914", "#12152B", "#00F5D4", "#E6F1FF", "#8892B0"),
    RESOLVE_GRAPHITE("Resolve Graphite", "#1B1D21", "#25282E", "#FF7A33", "#EAECEF", "#A0A6B2")
}

class MainActivity : AppCompatActivity() {
    private val engine = MobileStudioEngine()
    private val buffer = ChunkedMediaBuffer()
    private val downloader = MobileDownloader(buffer)
    private val bgExecutor = Executors.newSingleThreadExecutor()

    private var exoPlayer: ExoPlayer? = null
    private var currentMediaUri: Uri? = null
    private var activeTransformer: Transformer? = null
    private var lastExportedUri: Uri? = null
    private var lastExportedMimeType: String = "*/*"

    private var originalBitmap: Bitmap? = null
    private var workingBitmap: Bitmap? = null

    private var mediaRecorder: MediaRecorder? = null
    private var mediaPlayer: MediaPlayer? = null
    private var adrCountdownTimer: CountDownTimer? = null
    private var lastAdrFilePath: String? = null
    private var isRecordingAdr = false

    private var bassBoost: BassBoost? = null
    private var presetReverb: PresetReverb? = null
    private var isBassBoostEnabled = false
    private var isReverbEnabled = false

    private var currentTheme: StudioTheme = StudioTheme.IMAX_OBSIDIAN_GOLD
    private var currentTabIndex = 0
    private var playbackSpeed = 1.0f
    private val abLoopHandler = android.os.Handler(android.os.Looper.getMainLooper())
    private val abLoopRunnable = object : Runnable {
        override fun run() {
            val a = engine.abLoopStartMs
            val b = engine.abLoopEndMs
            val p = exoPlayer
            if (p != null && a != null && b != null && b > a && p.isPlaying && p.currentPosition >= b) {
                p.seekTo(a)
            }
            abLoopHandler.postDelayed(this, 200L)
        }
    }

    private val pickMediaLauncher = registerForActivityResult(ActivityResultContracts.OpenDocument()) { uri: Uri? ->
        if (uri != null) {
            currentMediaUri = uri
            exoPlayer?.setMediaItem(MediaItem.fromUri(uri))
            exoPlayer?.prepare()
            exoPlayer?.playWhenReady = true
        }
    }

    private val pickImageLauncher = registerForActivityResult(ActivityResultContracts.OpenDocument()) { uri: Uri? ->
        if (uri != null) {
            loadImageFromUri(uri)
        }
    }

    private val recordAudioPermissionLauncher = registerForActivityResult(
        ActivityResultContracts.RequestPermission()
    ) { granted: Boolean ->
        if (granted) {
            startAdrCountdown()
        } else {
            findViewById<TextView>(R.id.adrStatusText).text =
                "Microphone permission denied. Grant RECORD_AUDIO in Settings to record ADR."
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        setupTabs(savedInstanceState)
        setupPlayerNleModule(savedInstanceState)
        setupDownloaderModule()
        setupImageFxModule()
        setupAudioAdrModule()
        setupThemesModule(savedInstanceState)
        abLoopHandler.post(abLoopRunnable)
    }

    private fun setupTabs(savedInstanceState: Bundle?) {
        val tabLayout = findViewById<TabLayout>(R.id.workspaceTabs)
        val tabTitles = listOf(
            "Player & NLE",
            "Downloader",
            "Image FX",
            "Audio ADR",
            "Themes & Studio"
        )
        tabTitles.forEach { title ->
            tabLayout.addTab(tabLayout.newTab().setText(title))
        }

        val containers = listOf<ScrollView>(
            findViewById(R.id.tabPlayerNle),
            findViewById(R.id.tabDownloader),
            findViewById(R.id.tabImageFx),
            findViewById(R.id.tabAudioAdr),
            findViewById(R.id.tabThemesStudio)
        )

        fun showTab(index: Int) {
            currentTabIndex = index.coerceIn(0, containers.lastIndex)
            containers.forEachIndexed { idx, view ->
                view.visibility = if (idx == currentTabIndex) View.VISIBLE else View.GONE
            }
        }

        tabLayout.addOnTabSelectedListener(object : TabLayout.OnTabSelectedListener {
            override fun onTabSelected(tab: TabLayout.Tab) {
                showTab(tab.position)
            }
            override fun onTabUnselected(tab: TabLayout.Tab) {}
            override fun onTabReselected(tab: TabLayout.Tab) {}
        })

        val savedTab = savedInstanceState?.getInt("activeTab", 0) ?: 0
        tabLayout.getTabAt(savedTab)?.select()
        showTab(savedTab)
    }

    private fun setupPlayerNleModule(savedInstanceState: Bundle?) {
        val playerView = findViewById<PlayerView>(R.id.playerView)
        val statusText = findViewById<TextView>(R.id.statusText)

        exoPlayer = ExoPlayer.Builder(this).build().also { player ->
            player.addListener(object : Player.Listener {
                override fun onPlayerError(error: PlaybackException) {
                    statusText.append("\nPlayback error: ${error.localizedMessage}")
                }
            })
            playerView.player = player
        }

        findViewById<Button>(R.id.pickMediaBtn).setOnClickListener {
            pickMediaLauncher.launch(arrayOf("video/*", "audio/*"))
        }

        findViewById<Button>(R.id.abSetABtn).setOnClickListener {
            engine.abLoopStartMs = exoPlayer?.currentPosition ?: 0L
            statusText.append("\nA-B Loop A: ${engine.abLoopStartMs} ms")
        }
        findViewById<Button>(R.id.abSetBBtn).setOnClickListener {
            engine.abLoopEndMs = exoPlayer?.currentPosition ?: 0L
            statusText.append("\nA-B Loop B: ${engine.abLoopEndMs} ms")
        }
        findViewById<Button>(R.id.abClearBtn).setOnClickListener {
            engine.abLoopStartMs = null
            engine.abLoopEndMs = null
            statusText.append("\nA-B Loop cleared")
        }
        findViewById<Button>(R.id.sha256Btn).setOnClickListener {
            val uri = currentMediaUri
            if (uri == null) {
                statusText.append("\nOpen a file first to compute SHA-256.")
            } else {
                val bytes = contentResolver.openInputStream(uri)?.use { it.readBytes() } ?: ByteArray(0)
                statusText.append("\nSHA-256: ${engine.computeSha256Hex(bytes)}")
            }
        }
        val speedBtn = findViewById<Button>(R.id.speedToggleBtn)
        speedBtn.setOnClickListener {
            playbackSpeed = when (playbackSpeed) {
                1.0f -> 1.5f
                1.5f -> 2.0f
                2.0f -> 0.5f
                else -> 1.0f
            }
            exoPlayer?.setPlaybackSpeed(playbackSpeed)
            speedBtn.text = "${playbackSpeed}x"
        }

        val modeSpinner = findViewById<Spinner>(R.id.modeSpinner)
        val aspectSpinner = findViewById<Spinner>(R.id.aspectSpinner)

        if (savedInstanceState != null) {
            val modeIdx = savedInstanceState.getInt("mode", MobileExperienceMode.Recommended.ordinal)
            val aspectIdx = savedInstanceState.getInt("aspect", MobileAspectMode.Vertical916.ordinal)
            engine.setExperienceMode(MobileExperienceMode.values()[modeIdx.coerceIn(0, MobileExperienceMode.values().lastIndex)])
            engine.currentAspect = MobileAspectMode.values()[aspectIdx.coerceIn(0, MobileAspectMode.values().lastIndex)]
            savedInstanceState.getString("mediaUri")?.let { u ->
                currentMediaUri = Uri.parse(u)
                exoPlayer?.setMediaItem(MediaItem.fromUri(currentMediaUri!!))
                exoPlayer?.prepare()
            }
        }

        val modes = MobileExperienceMode.values().map { it.name }
        modeSpinner.adapter = ArrayAdapter(this, android.R.layout.simple_spinner_dropdown_item, modes)
        modeSpinner.setSelection(engine.currentMode.ordinal)

        val aspects = MobileAspectMode.values().map { it.label }
        aspectSpinner.adapter = ArrayAdapter(this, android.R.layout.simple_spinner_dropdown_item, aspects)
        aspectSpinner.setSelection(engine.currentAspect.ordinal)

        fun refreshStatus() {
            val (w, h) = engine.resolveMobileExportSize(engine.currentAspect, 1920)
            val cacheMb = ChunkedMediaBuffer.computeSafeBitmapCacheBytes(Runtime.getRuntime().maxMemory()) / (1024 * 1024)
            val modules = engine.getEnabledModules().joinToString("\n- ", prefix = "- ")
            statusText.text = buildString {
                appendLine("Experience Mode: ${engine.currentMode.name}")
                appendLine("Target Canvas: ${w}x${h} (${engine.currentAspect.label})")
                appendLine("Chunk Buffer: ${buffer.chunkSizeBytes / 1024} KB | Bitmap Cache Cap: ${cacheMb} MB")
                appendLine("Enabled Studio Modules:")
                append(modules)
            }
        }

        modeSpinner.onItemSelectedListener = object : AdapterView.OnItemSelectedListener {
            override fun onItemSelected(parent: AdapterView<*>?, view: View?, position: Int, id: Long) {
                engine.setExperienceMode(MobileExperienceMode.values()[position])
                refreshStatus()
            }
            override fun onNothingSelected(parent: AdapterView<*>?) {}
        }

        aspectSpinner.onItemSelectedListener = object : AdapterView.OnItemSelectedListener {
            override fun onItemSelected(parent: AdapterView<*>?, view: View?, position: Int, id: Long) {
                engine.currentAspect = MobileAspectMode.values()[position]
                refreshStatus()
            }
            override fun onNothingSelected(parent: AdapterView<*>?) {}
        }

        findViewById<Button>(R.id.trimExportBtn).setOnClickListener {
            startMedia3TrimExport()
        }

        findViewById<Button>(R.id.exportSrtBtn).setOnClickListener {
            val startSec = findViewById<EditText>(R.id.trimStartSecInput).text.toString().toDoubleOrNull() ?: 0.0
            val endSec = findViewById<EditText>(R.id.trimEndSecInput).text.toString().toDoubleOrNull() ?: 10.0
            val duration = (endSec - startSec).coerceAtLeast(1.0)
            val srtContent = engine.exportSrtSubtitle("PSD Studio Pro Mobile (${engine.currentAspect.label})", duration)
            bgExecutor.execute {
                val tempSrt = File(cacheDir, "psd_sub_${System.currentTimeMillis()}.srt")
                tempSrt.writeText(srtContent)
                val savedLocation = publishFileToDownloads(tempSrt, "psd_sub_${System.currentTimeMillis()}.srt", "application/x-subrip")
                tempSrt.delete()
                runOnUiThread {
                    statusText.append("\nSRT exported to: $savedLocation\n$srtContent")
                }
            }
        }

        findViewById<Button>(R.id.shareExportBtn).setOnClickListener {
            shareLastExportedFile()
        }

        refreshStatus()
    }

    private fun shareLastExportedFile() {
        val statusText = findViewById<TextView>(R.id.statusText)
        val uri = lastExportedUri
        if (uri == null) {
            statusText.append("\nNo exported or downloaded file to share yet.")
            return
        }
        val shareIntent = Intent(Intent.ACTION_SEND).apply {
            type = lastExportedMimeType
            putExtra(Intent.EXTRA_STREAM, uri)
            addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
        }
        try {
            startActivity(Intent.createChooser(shareIntent, "Share Media"))
        } catch (ex: Exception) {
            statusText.append("\nShare failed: ${ex.localizedMessage}")
        }
    }

    @OptIn(UnstableApi::class)
    private fun startMedia3TrimExport() {
        val statusText = findViewById<TextView>(R.id.statusText)
        val uri = currentMediaUri
        if (uri == null) {
            statusText.append("\nSelect a video or audio file first before trimming.")
            return
        }

        val startSec = findViewById<EditText>(R.id.trimStartSecInput).text.toString().toDoubleOrNull() ?: 0.0
        val endSec = findViewById<EditText>(R.id.trimEndSecInput).text.toString().toDoubleOrNull() ?: 10.0
        if (startSec < 0.0 || endSec <= startSec) {
            statusText.append("\nInvalid trim range: End seconds must be greater than Start seconds.")
            return
        }

        val startMs = (startSec * 1000.0).toLong()
        val endMs = (endSec * 1000.0).toLong()
        val tempOutFile = File(cacheDir, "psd_trim_${System.currentTimeMillis()}.mp4")
        if (tempOutFile.exists()) tempOutFile.delete()

        val clippedItem = MediaItem.Builder()
            .setUri(uri)
            .setClippingConfiguration(
                MediaItem.ClippingConfiguration.Builder()
                    .setStartPositionMs(startMs)
                    .setEndPositionMs(endMs)
                    .build()
            )
            .build()
        val editedItem = EditedMediaItem.Builder(clippedItem).build()

        statusText.append("\nExporting trim ${startSec}s - ${endSec}s via Media3 Transformer...")
        val transformer = Transformer.Builder(this)
            .addListener(object : Transformer.Listener {
                override fun onCompleted(composition: Composition, exportResult: ExportResult) {
                    bgExecutor.execute {
                        val savedLocation = publishFileToDownloads(tempOutFile, "psd_trim_${System.currentTimeMillis()}.mp4", "video/mp4")
                        tempOutFile.delete()
                        runOnUiThread {
                            statusText.append("\nTrim export complete: $savedLocation")
                        }
                    }
                }

                override fun onError(
                    composition: Composition,
                    exportResult: ExportResult,
                    exportException: ExportException
                ) {
                    tempOutFile.delete()
                    runOnUiThread {
                        statusText.append("\nTrim export failed: ${exportException.localizedMessage}")
                    }
                }
            })
            .build()
        activeTransformer = transformer
        transformer.start(editedItem, tempOutFile.absolutePath)
    }

    private fun setupDownloaderModule() {
        val urlInput = findViewById<EditText>(R.id.downloadUrlInput)
        val progressBar = findViewById<ProgressBar>(R.id.downloadProgressBar)
        val outputText = findViewById<TextView>(R.id.downloadOutputText)

        findViewById<Button>(R.id.downloadMediaBtn).setOnClickListener {
            val url = urlInput.text.toString().trim()
            if (url.isEmpty()) {
                outputText.text = "Enter a valid MP4, MP3, or M3U8 URL."
                return@setOnClickListener
            }
            progressBar.isIndeterminate = true
            outputText.text = "Downloading via ChunkedMediaBuffer: $url"

            bgExecutor.execute {
                val result = downloader.downloadToDownloads(this, url) { downloaded, total ->
                    runOnUiThread {
                        if (total > 0L) {
                            progressBar.isIndeterminate = false
                            val pct = ((downloaded * 100L) / total).toInt().coerceIn(0, 100)
                            progressBar.progress = pct
                            outputText.text = "Downloading: $pct% (${downloaded / 1024} KB / ${total / 1024} KB)"
                        } else {
                            progressBar.isIndeterminate = true
                            outputText.text = "Downloading: ${downloaded / 1024} KB"
                        }
                    }
                }
                runOnUiThread {
                    progressBar.isIndeterminate = false
                    if (result.success) {
                        progressBar.progress = 100
                        lastExportedMimeType = result.mimeType ?: "*/*"
                        lastExportedUri = result.outputUri ?: resolveShareableFileUri(File(result.outputPath))
                        outputText.text = "Saved (${result.bytesDownloaded / 1024} KB):\n${result.outputPath}"
                    } else {
                        progressBar.progress = 0
                        outputText.text = "Download failed: ${result.errorMessage}"
                    }
                }
            }
        }

        findViewById<Button>(R.id.sniffEmbeddedBtn).setOnClickListener {
            val pageUrl = urlInput.text.toString().trim()
            if (pageUrl.isEmpty()) {
                outputText.text = "Enter a webpage URL to sniff embedded .m3u8 / .mp4 streams."
                return@setOnClickListener
            }
            progressBar.isIndeterminate = true
            outputText.text = "Sniffing embedded media streams from: $pageUrl"

            bgExecutor.execute {
                val links = downloader.sniffEmbeddedLinks(pageUrl)
                runOnUiThread {
                    progressBar.isIndeterminate = false
                    if (links.isEmpty()) {
                        outputText.text = "No embedded .m3u8 or .mp4 links found in HTML."
                    } else {
                        urlInput.setText(links.first())
                        outputText.text = buildString {
                            appendLine("Found ${links.size} embedded stream(s). Loaded first into URL box:")
                            links.take(8).forEachIndexed { idx, link ->
                                appendLine("${idx + 1}. $link")
                            }
                        }
                    }
                }
            }
        }
    }

    private fun setupImageFxModule() {
        val preview = findViewById<ImageView>(R.id.imageFxPreview)
        val fxStatus = findViewById<TextView>(R.id.imageFxStatusText)

        findViewById<Button>(R.id.pickImageBtn).setOnClickListener {
            pickImageLauncher.launch(arrayOf("image/*"))
        }

        fun runBitmapTransform(label: String, transform: (Bitmap) -> Bitmap) {
            val src = workingBitmap
            if (src == null) {
                fxStatus.text = "Pick an image first."
                return
            }
            fxStatus.text = "Applying $label..."
            bgExecutor.execute {
                val result = transform(src)
                runOnUiThread {
                    workingBitmap = result
                    preview.setImageBitmap(result)
                    fxStatus.text = "Applied $label (${result.width}x${result.height})"
                }
            }
        }

        findViewById<Button>(R.id.fxGrayscaleBtn).setOnClickListener {
            runBitmapTransform("Grayscale") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.GRAYSCALE) }
        }
        findViewById<Button>(R.id.fxSepiaBtn).setOnClickListener {
            runBitmapTransform("Sepia") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.SEPIA) }
        }
        findViewById<Button>(R.id.fxInvertBtn).setOnClickListener {
            runBitmapTransform("Invert") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.INVERT) }
        }
        findViewById<Button>(R.id.fxWarmCinemaBtn).setOnClickListener {
            runBitmapTransform("WarmCinema") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.WARM_CINEMA) }
        }
        findViewById<Button>(R.id.fxCoolCyberBtn).setOnClickListener {
            runBitmapTransform("CoolCyber") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.COOL_CYBER) }
        }
        findViewById<Button>(R.id.fxSharpenBtn).setOnClickListener {
            runBitmapTransform("Sharpen") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.SHARPEN) }
        }
        findViewById<Button>(R.id.fxBlurBtn).setOnClickListener {
            runBitmapTransform("Blur") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.BOX_BLUR) }
        }
        findViewById<Button>(R.id.fxVignetteBtn).setOnClickListener {
            runBitmapTransform("Vignette") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.VIGNETTE) }
        }
        findViewById<Button>(R.id.fxEmbossBtn).setOnClickListener {
            runBitmapTransform("Emboss") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.EMBOSS) }
        }
        findViewById<Button>(R.id.fxFilmGrainBtn).setOnClickListener {
            runBitmapTransform("FilmGrain") { MobileImageFxProcessor.applyEffect(it, ImageFxEffect.FILM_GRAIN) }
        }
        findViewById<Button>(R.id.fxRotate90Btn).setOnClickListener {
            runBitmapTransform("Rotate 90") { MobileImageFxProcessor.rotate90(it) }
        }
        findViewById<Button>(R.id.fxFlipHBtn).setOnClickListener {
            runBitmapTransform("Flip H") { MobileImageFxProcessor.flipHorizontal(it) }
        }
        findViewById<Button>(R.id.fxFlipVBtn).setOnClickListener {
            runBitmapTransform("Flip V") { MobileImageFxProcessor.flipVertical(it) }
        }
        findViewById<Button>(R.id.fxUpscale2xBtn).setOnClickListener {
            runBitmapTransform("2x Upscale") { MobileImageFxProcessor.upscale2x(it) }
        }
        findViewById<Button>(R.id.fxResetBtn).setOnClickListener {
            val orig = originalBitmap
            if (orig != null) {
                workingBitmap = orig
                preview.setImageBitmap(orig)
                fxStatus.text = "Reset to original (${orig.width}x${orig.height})"
            }
        }

        fun saveCurrentBitmap(format: ImageExportFormat) {
            val bmp = workingBitmap
            if (bmp == null) {
                fxStatus.text = "Pick an image first."
                return
            }
            fxStatus.text = "Saving ${format.name}..."
            bgExecutor.execute {
                val msg = try {
                    val path = MobileImageFxProcessor.saveToDownloads(this, bmp, format, "psd_fx")
                    "Saved ${format.name} to:\n$path"
                } catch (ex: Exception) {
                    "Save failed: ${ex.localizedMessage}"
                }
                runOnUiThread {
                    fxStatus.text = msg
                }
            }
        }

        findViewById<Button>(R.id.fxSavePngBtn).setOnClickListener { saveCurrentBitmap(ImageExportFormat.PNG) }
        findViewById<Button>(R.id.fxSaveJpgBtn).setOnClickListener { saveCurrentBitmap(ImageExportFormat.JPEG) }
        findViewById<Button>(R.id.fxSaveWebpBtn).setOnClickListener { saveCurrentBitmap(ImageExportFormat.WEBP) }
        findViewById<Button>(R.id.fxWatermarkBtn).setOnClickListener {
            val bmp = workingBitmap
            if (bmp == null) {
                fxStatus.text = "Pick an image first."
            } else {
                val watermarked = MobileImageFxProcessor.addTextWatermark(bmp, "PSD Studio Pro")
                workingBitmap = watermarked
                preview.setImageBitmap(watermarked)
                fxStatus.text = "Applied PSD Studio Pro watermark"
            }
        }
        findViewById<Button>(R.id.fxCinemaFrameBtn).setOnClickListener {
            runBitmapTransform("Cinema Frame") { MobileImageFxProcessor.addCinemaLetterboxFrame(it) }
        }
    }

    private fun loadImageFromUri(uri: Uri) {
        val preview = findViewById<ImageView>(R.id.imageFxPreview)
        val fxStatus = findViewById<TextView>(R.id.imageFxStatusText)
        fxStatus.text = "Loading image..."

        bgExecutor.execute {
            val decoded = try {
                val boundsOpts = BitmapFactory.Options().apply { inJustDecodeBounds = true }
                contentResolver.openInputStream(uri)?.use { BitmapFactory.decodeStream(it, null, boundsOpts) }
                var sampleSize = 1
                val maxEdge = maxOf(boundsOpts.outWidth, boundsOpts.outHeight)
                while (maxEdge / sampleSize > 1600) {
                    sampleSize *= 2
                }
                val decodeOpts = BitmapFactory.Options().apply {
                    inSampleSize = sampleSize
                    inPreferredConfig = Bitmap.Config.ARGB_8888
                }
                contentResolver.openInputStream(uri)?.use { BitmapFactory.decodeStream(it, null, decodeOpts) }
            } catch (_: Exception) {
                null
            }

            runOnUiThread {
                if (decoded != null) {
                    originalBitmap = decoded
                    workingBitmap = decoded
                    preview.setImageBitmap(decoded)
                    fxStatus.text = "Loaded (${decoded.width}x${decoded.height})"
                } else {
                    fxStatus.text = "Failed to decode selected image."
                }
            }
        }
    }

    private fun setupAudioAdrModule() {
        val startBtn = findViewById<Button>(R.id.adrStartBtn)
        val stopBtn = findViewById<Button>(R.id.adrStopBtn)
        val playBtn = findViewById<Button>(R.id.adrPlayBtn)
        val statusText = findViewById<TextView>(R.id.adrStatusText)

        startBtn.setOnClickListener {
            if (isRecordingAdr) return@setOnClickListener
            val hasPermission = ContextCompat.checkSelfPermission(
                this,
                Manifest.permission.RECORD_AUDIO
            ) == PackageManager.PERMISSION_GRANTED
            if (hasPermission) {
                startAdrCountdown()
            } else {
                recordAudioPermissionLauncher.launch(Manifest.permission.RECORD_AUDIO)
            }
        }

        stopBtn.setOnClickListener {
            stopAdrRecording()
        }

        playBtn.setOnClickListener {
            val path = lastAdrFilePath
            if (path == null || !File(path).exists()) {
                statusText.text = "No recorded ADR file available yet."
                return@setOnClickListener
            }
            try {
                mediaPlayer?.release()
                mediaPlayer = MediaPlayer().apply {
                    setDataSource(path)
                    prepare()
                    start()
                    setOnCompletionListener {
                        statusText.text = "ADR playback finished: $path"
                    }
                }
                statusText.text = "Playing ADR take: $path"
            } catch (ex: Exception) {
                statusText.text = "ADR playback error: ${ex.localizedMessage}"
            }
        }

        val bassBoostBtn = findViewById<Button>(R.id.adrBassBoostBtn)
        val reverbBtn = findViewById<Button>(R.id.adrReverbBtn)

        bassBoostBtn.setOnClickListener {
            toggleBassBoost(bassBoostBtn, statusText)
        }

        reverbBtn.setOnClickListener {
            toggleReverb(reverbBtn, statusText)
        }
    }

    @OptIn(UnstableApi::class)
    private fun toggleBassBoost(button: Button, statusText: TextView) {
        val sessionId = exoPlayer?.audioSessionId ?: 0
        if (sessionId <= 0) {
            isBassBoostEnabled = false
            button.text = "Bass Boost: OFF"
            statusText.text = "Load and play media in Player & NLE first to attach Bass Boost."
            return
        }
        try {
            if (!isBassBoostEnabled) {
                bassBoost?.release()
                bassBoost = BassBoost(0, sessionId).apply {
                    if (strengthSupported) {
                        setStrength(700.toShort())
                    }
                    enabled = true
                }
                isBassBoostEnabled = true
                button.text = "Bass Boost: ON"
                statusText.text = "Bass Boost enabled on audio session $sessionId."
            } else {
                bassBoost?.enabled = false
                bassBoost?.release()
                bassBoost = null
                isBassBoostEnabled = false
                button.text = "Bass Boost: OFF"
                statusText.text = "Bass Boost disabled."
            }
        } catch (ex: Exception) {
            bassBoost?.release()
            bassBoost = null
            isBassBoostEnabled = false
            button.text = "Bass Boost: OFF"
            statusText.text = "Bass Boost unavailable on this device: ${ex.localizedMessage}"
        }
    }

    @OptIn(UnstableApi::class)
    private fun toggleReverb(button: Button, statusText: TextView) {
        val sessionId = exoPlayer?.audioSessionId ?: 0
        if (sessionId <= 0) {
            isReverbEnabled = false
            button.text = "Reverb: OFF"
            statusText.text = "Load and play media in Player & NLE first to attach Reverb."
            return
        }
        try {
            if (!isReverbEnabled) {
                presetReverb?.release()
                presetReverb = PresetReverb(0, sessionId).apply {
                    preset = PresetReverb.PRESET_LARGEHALL
                    enabled = true
                }
                isReverbEnabled = true
                button.text = "Reverb: ON"
                statusText.text = "Preset Reverb (Large Hall) enabled on audio session $sessionId."
            } else {
                presetReverb?.enabled = false
                presetReverb?.release()
                presetReverb = null
                isReverbEnabled = false
                button.text = "Reverb: OFF"
                statusText.text = "Reverb disabled."
            }
        } catch (ex: Exception) {
            presetReverb?.release()
            presetReverb = null
            isReverbEnabled = false
            button.text = "Reverb: OFF"
            statusText.text = "Reverb unavailable on this device: ${ex.localizedMessage}"
        }
    }

    private fun startAdrCountdown() {
        val countdownText = findViewById<TextView>(R.id.adrCountdownText)
        val startBtn = findViewById<Button>(R.id.adrStartBtn)
        val stopBtn = findViewById<Button>(R.id.adrStopBtn)
        val statusText = findViewById<TextView>(R.id.adrStatusText)

        startBtn.isEnabled = false
        stopBtn.isEnabled = false
        adrCountdownTimer?.cancel()
        statusText.text = "Preparing ADR mic take..."

        adrCountdownTimer = object : CountDownTimer(3000L, 1000L) {
            override fun onTick(millisUntilFinished: Long) {
                val sec = ((millisUntilFinished + 999L) / 1000L).toInt().coerceAtLeast(1)
                countdownText.text = sec.toString()
            }

            override fun onFinish() {
                countdownText.text = "RECORDING"
                beginAdrRecording()
            }
        }.start()
    }

    private fun beginAdrRecording() {
        val startBtn = findViewById<Button>(R.id.adrStartBtn)
        val stopBtn = findViewById<Button>(R.id.adrStopBtn)
        val statusText = findViewById<TextView>(R.id.adrStatusText)
        val countdownText = findViewById<TextView>(R.id.adrCountdownText)

        val dir = getExternalFilesDir(Environment.DIRECTORY_MUSIC) ?: cacheDir
        if (!dir.exists()) dir.mkdirs()
        val outFile = File(dir, "psd_adr_${System.currentTimeMillis()}.m4a")

        try {
            val recorder = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
                MediaRecorder(this)
            } else {
                @Suppress("DEPRECATION")
                MediaRecorder()
            }
            recorder.apply {
                setAudioSource(MediaRecorder.AudioSource.MIC)
                setOutputFormat(MediaRecorder.OutputFormat.MPEG_4)
                setAudioEncoder(MediaRecorder.AudioEncoder.AAC)
                setAudioSamplingRate(44100)
                setAudioEncodingBitRate(128000)
                setOutputFile(outFile.absolutePath)
                prepare()
                start()
            }
            mediaRecorder = recorder
            lastAdrFilePath = outFile.absolutePath
            isRecordingAdr = true
            stopBtn.isEnabled = true
            statusText.text = "Recording ADR to:\n${outFile.absolutePath}"
        } catch (ex: Exception) {
            isRecordingAdr = false
            startBtn.isEnabled = true
            stopBtn.isEnabled = false
            countdownText.text = "ADR Error"
            statusText.text = "Failed to start MediaRecorder: ${ex.localizedMessage}"
        }
    }

    private fun stopAdrRecording() {
        val startBtn = findViewById<Button>(R.id.adrStartBtn)
        val stopBtn = findViewById<Button>(R.id.adrStopBtn)
        val countdownText = findViewById<TextView>(R.id.adrCountdownText)
        val statusText = findViewById<TextView>(R.id.adrStatusText)

        try {
            mediaRecorder?.stop()
        } catch (_: Exception) {
        } finally {
            mediaRecorder?.release()
            mediaRecorder = null
        }
        isRecordingAdr = false
        startBtn.isEnabled = true
        stopBtn.isEnabled = false
        countdownText.text = "ADR Ready (3-2-1 Countdown)"
        statusText.text = "Saved ADR take:\n${lastAdrFilePath ?: "none"}"
    }

    private fun setupThemesModule(savedInstanceState: Bundle?) {
        val themeSpinner = findViewById<Spinner>(R.id.themeSpinner)
        val themes = StudioTheme.values().map { it.label }
        themeSpinner.adapter = ArrayAdapter(this, android.R.layout.simple_spinner_dropdown_item, themes)

        val savedThemeIdx = savedInstanceState?.getInt("theme", StudioTheme.IMAX_OBSIDIAN_GOLD.ordinal)
            ?: StudioTheme.IMAX_OBSIDIAN_GOLD.ordinal
        val initialTheme = StudioTheme.values()[savedThemeIdx.coerceIn(0, StudioTheme.values().lastIndex)]
        themeSpinner.setSelection(initialTheme.ordinal)
        applyStudioTheme(initialTheme)

        themeSpinner.onItemSelectedListener = object : AdapterView.OnItemSelectedListener {
            override fun onItemSelected(parent: AdapterView<*>?, view: View?, position: Int, id: Long) {
                applyStudioTheme(StudioTheme.values()[position])
            }
            override fun onNothingSelected(parent: AdapterView<*>?) {}
        }

        val studioInfoText = findViewById<TextView>(R.id.studioInfoText)
        findViewById<Button>(R.id.signC2paBtn).setOnClickListener {
            val bytes = currentMediaUri?.let { uri ->
                contentResolver.openInputStream(uri)?.use { it.readBytes() }
            } ?: "PSD Studio Pro Mobile".toByteArray()
            val sha256 = engine.computeSha256Hex(bytes)
            val label = currentMediaUri?.lastPathSegment ?: "studio_session"
            studioInfoText.text = engine.signC2paProvenanceJson(label, sha256)
        }

        val copilotInput = findViewById<EditText>(R.id.copilotPromptInput)
        findViewById<Button>(R.id.copilotRunBtn).setOnClickListener {
            val prompt = copilotInput.text.toString()
            val (action, arg) = engine.parseCopilotCommand(prompt)
            studioInfoText.text = "Copilot Action: $action\nArgument: $arg"
        }
    }

    private fun applyStudioTheme(theme: StudioTheme) {
        currentTheme = theme
        val bg = Color.parseColor(theme.bgHex)
        val surface = Color.parseColor(theme.surfaceHex)
        val accent = Color.parseColor(theme.accentHex)
        val primary = Color.parseColor(theme.textPrimaryHex)
        val secondary = Color.parseColor(theme.textSecondaryHex)

        findViewById<LinearLayout>(R.id.rootLayout).setBackgroundColor(bg)
        findViewById<TextView>(R.id.titleText).setTextColor(accent)
        findViewById<TextView>(R.id.deviceProfileText).setTextColor(secondary)
        findViewById<TextView>(R.id.aboutText).setTextColor(secondary)

        val tabLayout = findViewById<TabLayout>(R.id.workspaceTabs)
        tabLayout.setBackgroundColor(surface)
        tabLayout.setSelectedTabIndicatorColor(accent)
        tabLayout.setTabTextColors(secondary, accent)

        listOf(
            R.id.statusText,
            R.id.downloadOutputText,
            R.id.imageFxStatusText,
            R.id.adrStatusText,
            R.id.studioInfoText
        ).forEach { id ->
            findViewById<TextView>(id).apply {
                setBackgroundColor(surface)
                setTextColor(primary)
            }
        }

        findViewById<TextView>(R.id.adrCountdownText).apply {
            setBackgroundColor(surface)
            setTextColor(accent)
        }
    }

    private fun publishFileToDownloads(sourceFile: File, fileName: String, mimeType: String): String {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            val values = ContentValues().apply {
                put(MediaStore.Downloads.DISPLAY_NAME, fileName)
                put(MediaStore.Downloads.MIME_TYPE, mimeType)
                put(MediaStore.Downloads.RELATIVE_PATH, "${Environment.DIRECTORY_DOWNLOADS}/PSDStudioPro")
                put(MediaStore.Downloads.IS_PENDING, 1)
            }
            val uri = contentResolver.insert(MediaStore.Downloads.EXTERNAL_CONTENT_URI, values)
                ?: return sourceFile.absolutePath
            contentResolver.openOutputStream(uri)?.use { out ->
                FileInputStream(sourceFile).use { input ->
                    buffer.copyChunked(input, out)
                }
            }
            values.clear()
            values.put(MediaStore.Downloads.IS_PENDING, 0)
            contentResolver.update(uri, values, null, null)
            lastExportedUri = uri
            lastExportedMimeType = mimeType
            return "Downloads/PSDStudioPro/$fileName"
        }

        @Suppress("DEPRECATION")
        val publicDownloads = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DOWNLOADS)
        val targetDir = File(publicDownloads, "PSDStudioPro")
        val dirReady = targetDir.exists() || targetDir.mkdirs()
        val finalDir = if (dirReady && targetDir.canWrite()) {
            targetDir
        } else {
            File(getExternalFilesDir(Environment.DIRECTORY_DOWNLOADS), "PSDStudioPro").apply { mkdirs() }
        }
        val destFile = File(finalDir, fileName)
        FileInputStream(sourceFile).use { input ->
            FileOutputStream(destFile).use { out ->
                buffer.copyChunked(input, out)
            }
        }
        lastExportedUri = resolveShareableFileUri(destFile)
        lastExportedMimeType = mimeType
        return destFile.absolutePath
    }

    private fun resolveShareableFileUri(file: File): Uri? {
        return try {
            FileProvider.getUriForFile(this, "${packageName}.fileprovider", file)
        } catch (_: Exception) {
            Uri.fromFile(file)
        }
    }

    override fun onSaveInstanceState(outState: Bundle) {
        super.onSaveInstanceState(outState)
        outState.putInt("activeTab", currentTabIndex)
        outState.putInt("mode", engine.currentMode.ordinal)
        outState.putInt("aspect", engine.currentAspect.ordinal)
        outState.putInt("theme", currentTheme.ordinal)
        currentMediaUri?.let { outState.putString("mediaUri", it.toString()) }
    }

    override fun onStop() {
        super.onStop()
        exoPlayer?.pause()
    }

    override fun onDestroy() {
        abLoopHandler.removeCallbacks(abLoopRunnable)
        super.onDestroy()
        adrCountdownTimer?.cancel()
        if (isRecordingAdr) stopAdrRecording()
        mediaPlayer?.release()
        mediaPlayer = null
        bassBoost?.release()
        bassBoost = null
        presetReverb?.release()
        presetReverb = null
        activeTransformer?.cancel()
        activeTransformer = null
        exoPlayer?.release()
        exoPlayer = null
        bgExecutor.shutdownNow()
    }
}
