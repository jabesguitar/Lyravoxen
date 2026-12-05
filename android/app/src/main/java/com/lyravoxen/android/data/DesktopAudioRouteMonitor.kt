package com.lyravoxen.android.data

import android.content.Context
import android.media.AudioDeviceCallback
import android.media.AudioDeviceInfo
import android.media.AudioManager
import android.os.Handler
import android.os.Looper
import java.io.Closeable

enum class DesktopAudioRouteCategory(val label: String) {
    BUILT_IN("Interno"),
    WIRED("Com fio"),
    BLUETOOTH("Bluetooth"),
    USB("USB"),
    HDMI("HDMI / monitor"),
    OTHER("Outra saída")
}

data class DesktopAudioRoute(
    val transientId: Int,
    val type: Int,
    val label: String,
    val category: DesktopAudioRouteCategory
)

/** Public Android output inventory. It intentionally exposes no hardware address or serial. */
object DesktopAudioRoutePolicy {
    fun category(type: Int): DesktopAudioRouteCategory = when (type) {
        AudioDeviceInfo.TYPE_BUILTIN_EARPIECE,
        AudioDeviceInfo.TYPE_BUILTIN_SPEAKER -> DesktopAudioRouteCategory.BUILT_IN
        AudioDeviceInfo.TYPE_WIRED_HEADSET,
        AudioDeviceInfo.TYPE_WIRED_HEADPHONES,
        AudioDeviceInfo.TYPE_LINE_ANALOG,
        AudioDeviceInfo.TYPE_LINE_DIGITAL,
        AudioDeviceInfo.TYPE_AUX_LINE -> DesktopAudioRouteCategory.WIRED
        AudioDeviceInfo.TYPE_BLUETOOTH_SCO,
        AudioDeviceInfo.TYPE_BLUETOOTH_A2DP,
        AudioDeviceInfo.TYPE_BLE_HEADSET,
        AudioDeviceInfo.TYPE_BLE_SPEAKER,
        AudioDeviceInfo.TYPE_BLE_BROADCAST -> DesktopAudioRouteCategory.BLUETOOTH
        AudioDeviceInfo.TYPE_USB_DEVICE,
        AudioDeviceInfo.TYPE_USB_ACCESSORY,
        AudioDeviceInfo.TYPE_USB_HEADSET -> DesktopAudioRouteCategory.USB
        AudioDeviceInfo.TYPE_HDMI,
        AudioDeviceInfo.TYPE_HDMI_ARC,
        AudioDeviceInfo.TYPE_HDMI_EARC,
        AudioDeviceInfo.TYPE_DISPLAY_PORT -> DesktopAudioRouteCategory.HDMI
        else -> DesktopAudioRouteCategory.OTHER
    }

    fun label(device: AudioDeviceInfo): String {
        val category = category(device.type)
        val product = device.productName?.toString()?.trim().orEmpty()
        return product.takeIf { it.isNotBlank() }?.take(48) ?: category.label
    }
}

/** Lifecycle-bound inventory; no polling and no audio player/session ownership. */
class DesktopAudioRouteMonitor(
    context: Context,
    private val onRoutesChanged: (List<DesktopAudioRoute>) -> Unit
) : Closeable {
    private val audioManager = context.applicationContext.getSystemService(Context.AUDIO_SERVICE) as AudioManager
    private val handler = Handler(Looper.getMainLooper())
    private var started = false

    private val callback = object : AudioDeviceCallback() {
        override fun onAudioDevicesAdded(addedDevices: Array<out AudioDeviceInfo>) = publishIfStarted()
        override fun onAudioDevicesRemoved(removedDevices: Array<out AudioDeviceInfo>) = publishIfStarted()
    }

    @Synchronized
    fun start() {
        if (started) return
        started = true
        audioManager.registerAudioDeviceCallback(callback, handler)
        publish()
    }

    @Synchronized
    fun stop() {
        if (!started) return
        audioManager.unregisterAudioDeviceCallback(callback)
        started = false
    }

    @Synchronized
    private fun publishIfStarted() {
        if (started) publish()
    }

    private fun publish() {
        val routes = audioManager.getDevices(AudioManager.GET_DEVICES_OUTPUTS)
            .asSequence()
            .filterNot { it.isSink.not() }
            .map { device ->
                DesktopAudioRoute(
                    transientId = device.id,
                    type = device.type,
                    label = DesktopAudioRoutePolicy.label(device),
                    category = DesktopAudioRoutePolicy.category(device.type)
                )
            }
            .distinctBy { it.transientId }
            .sortedWith(compareBy<DesktopAudioRoute> { it.category.ordinal }.thenBy { it.label.lowercase() })
            .toList()
        onRoutesChanged(routes)
    }

    override fun close() = stop()
}
