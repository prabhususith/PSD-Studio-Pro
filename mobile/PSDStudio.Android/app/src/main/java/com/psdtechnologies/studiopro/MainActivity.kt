package com.psdtechnologies.studiopro

import android.net.Uri
import android.os.Bundle
import android.view.View
import android.widget.AdapterView
import android.widget.ArrayAdapter
import android.widget.Button
import android.widget.Spinner
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.media3.common.MediaItem
import androidx.media3.common.PlaybackException
import androidx.media3.common.Player
import androidx.media3.exoplayer.ExoPlayer
import androidx.media3.ui.PlayerView

class MainActivity : AppCompatActivity() {
    private val engine = MobileStudioEngine()
    private val buffer = ChunkedMediaBuffer()
    private var exoPlayer: ExoPlayer? = null
    private var currentMediaUri: Uri? = null

    private val pickMediaLauncher = registerForActivityResult(ActivityResultContracts.OpenDocument()) { uri: Uri? ->
        if (uri != null) {
            currentMediaUri = uri
            exoPlayer?.setMediaItem(MediaItem.fromUri(uri))
            exoPlayer?.prepare()
            exoPlayer?.playWhenReady = true
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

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

        val modeSpinner = findViewById<Spinner>(R.id.modeSpinner)
        val aspectSpinner = findViewById<Spinner>(R.id.aspectSpinner)

        if (savedInstanceState != null) {
            engine.setExperienceMode(MobileExperienceMode.values()[savedInstanceState.getInt("mode", MobileExperienceMode.Recommended.ordinal)])
            engine.currentAspect = MobileAspectMode.values()[savedInstanceState.getInt("aspect", MobileAspectMode.Vertical916.ordinal)]
            savedInstanceState.getString("mediaUri")?.let { u ->
                currentMediaUri = Uri.parse(u)
                exoPlayer?.setMediaItem(MediaItem.fromUri(currentMediaUri!!))
                exoPlayer?.prepare()
            }
        }

        val modes = MobileExperienceMode.values().map { it.name }
        modeSpinner.adapter = ArrayAdapter(this, android.R.layout.simple_spinner_dropdown_item, modes)
        modeSpinner.setSelection(MobileExperienceMode.Recommended.ordinal)

        val aspects = MobileAspectMode.values().map { it.label }
        aspectSpinner.adapter = ArrayAdapter(this, android.R.layout.simple_spinner_dropdown_item, aspects)
        aspectSpinner.setSelection(MobileAspectMode.Vertical916.ordinal)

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

        refreshStatus()
    }

    override fun onSaveInstanceState(outState: Bundle) {
        super.onSaveInstanceState(outState)
        outState.putInt("mode", engine.currentMode.ordinal)
        outState.putInt("aspect", engine.currentAspect.ordinal)
        currentMediaUri?.let { outState.putString("mediaUri", it.toString()) }
    }

    override fun onStop() {
        super.onStop()
        exoPlayer?.pause()
    }

    override fun onDestroy() {
        super.onDestroy()
        exoPlayer?.release()
        exoPlayer = null
    }
}
