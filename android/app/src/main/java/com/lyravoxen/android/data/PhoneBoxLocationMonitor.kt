package com.lyravoxen.android.data

import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.content.IntentFilter
import android.database.ContentObserver
import android.net.Uri
import android.os.Build
import android.os.Handler
import android.os.Looper
import android.os.storage.StorageManager
import android.os.storage.StorageVolume
import androidx.core.content.ContextCompat
import java.io.Closeable

/**
 * Foreground-only storage health observer. It listens for SAF provider notifications and public
 * media-volume changes; it never polls, scans directories, or changes persisted grants.
 */
class PhoneBoxLocationMonitor(
    context: Context,
    private val onChanged: (PhoneBoxLocationSnapshot) -> Unit
) : ContentObserver(Handler(Looper.getMainLooper())), Closeable {
    private val appContext = context.applicationContext
    private val store = PhoneBoxLocationStore(appContext)
    private val resolver = appContext.contentResolver
    private val storageManager = appContext.getSystemService(Context.STORAGE_SERVICE) as StorageManager
    private var started = false
    private var observedUri: Uri? = null

    private val mediaReceiver = object : BroadcastReceiver() {
        override fun onReceive(context: Context?, intent: Intent?) = publish()
    }

    private val volumeCallback = object : StorageManager.StorageVolumeCallback() {
        override fun onStateChanged(volume: StorageVolume) = publish()
    }

    @Synchronized
    fun start() {
        if (started) return
        started = true
        observeSelectedTree()
        val filter = IntentFilter().apply {
            addAction(Intent.ACTION_MEDIA_MOUNTED)
            addAction(Intent.ACTION_MEDIA_UNMOUNTED)
            addAction(Intent.ACTION_MEDIA_EJECT)
            addAction(Intent.ACTION_MEDIA_REMOVED)
            addAction(Intent.ACTION_MEDIA_BAD_REMOVAL)
            addDataScheme("file")
        }
        ContextCompat.registerReceiver(
            appContext,
            mediaReceiver,
            filter,
            ContextCompat.RECEIVER_NOT_EXPORTED
        )
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            storageManager.registerStorageVolumeCallback(ContextCompat.getMainExecutor(appContext), volumeCallback)
        }
        publish()
    }

    @Synchronized
    fun stop() {
        if (!started) return
        started = false
        observedUri?.let { runCatching { resolver.unregisterContentObserver(this) } }
        observedUri = null
        runCatching { appContext.unregisterReceiver(mediaReceiver) }
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.R) {
            runCatching { storageManager.unregisterStorageVolumeCallback(volumeCallback) }
        }
    }

    private fun observeSelectedTree() {
        val raw = appContext.getSharedPreferences("phonebox_locations", Context.MODE_PRIVATE)
            .getString("selected_tree_uri", null) ?: return
        val uri = runCatching { Uri.parse(raw) }.getOrNull() ?: return
        observedUri = uri
        runCatching { resolver.registerContentObserver(uri, true, this) }
    }

    override fun onChange(selfChange: Boolean, uri: Uri?) {
        if (started) publish()
    }

    @Synchronized
    private fun publish() {
        if (started) onChanged(store.probe())
    }

    override fun close() = stop()
}
