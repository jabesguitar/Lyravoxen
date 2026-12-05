package com.lyravoxen.android.data

import android.content.Context
import android.hardware.input.InputManager
import android.os.Build
import android.os.Handler
import android.os.Looper
import android.view.InputDevice
import java.io.Closeable

/**
 * Lifecycle-bound hardware input inventory for the Android external desktop.
 *
 * This reports platform-observed device capabilities only. On API 23-28 externality is unknown;
 * callers must not infer USB/Bluetooth transport from the device name or source flags.
 */
data class ExternalInputDevice(
    val id: Int,
    val name: String,
    val hasKeyboard: Boolean,
    val hasMouse: Boolean,
    val hasTrackpad: Boolean,
    val isVirtual: Boolean,
    val isExternal: Boolean?,
    val hasGamepad: Boolean = false,
    val hasStylus: Boolean = false
) {
    val shortLabel: String
        get() = buildList {
            if (hasKeyboard) add("Teclado")
            if (hasTrackpad) add("Trackpad")
            else if (hasMouse) add("Mouse")
            if (hasGamepad) add("Controle")
            if (hasStylus) add("Caneta")
        }.joinToString(" + ").ifBlank { name }
}

internal object ExternalInputDevicePolicy {
    fun hasDesktopInput(device: ExternalInputDevice): Boolean =
        device.hasKeyboard || device.hasMouse || device.hasTrackpad ||
            device.hasGamepad || device.hasStylus

    fun describe(devices: List<ExternalInputDevice>): String =
        devices.filter(::hasDesktopInput)
            .distinctBy { it.id }
            .joinToString(" · ") { it.shortLabel }
            .ifBlank { "Sem periféricos detectados" }
}

/** Observes hot-plug without polling and unregisters its listener when the owner stops. */
class ExternalInputDeviceMonitor(
    context: Context,
    private val onDevicesChanged: (List<ExternalInputDevice>) -> Unit
) : InputManager.InputDeviceListener, Closeable {
    private val inputManager =
        context.applicationContext.getSystemService(Context.INPUT_SERVICE) as InputManager
    private val handler = Handler(Looper.getMainLooper())
    private var registered = false

    @Synchronized
    fun start() {
        if (registered) return
        inputManager.registerInputDeviceListener(this, handler)
        registered = true
        publishSnapshot()
    }

    @Synchronized
    fun stop() {
        if (!registered) return
        inputManager.unregisterInputDeviceListener(this)
        registered = false
    }

    // Serialize callbacks with start/stop: a callback already queued by Android must not
    // publish stale hardware state after the Activity has stopped observing peripherals.
    @Synchronized
    override fun onInputDeviceAdded(deviceId: Int) = publishIfRegistered()

    @Synchronized
    override fun onInputDeviceRemoved(deviceId: Int) = publishIfRegistered()

    @Synchronized
    override fun onInputDeviceChanged(deviceId: Int) = publishIfRegistered()

    private fun publishIfRegistered() {
        if (registered) publishSnapshot()
    }

    private fun publishSnapshot() {
        val devices = InputDevice.getDeviceIds()
            .asSequence()
            .mapNotNull { deviceId -> InputDevice.getDevice(deviceId) }
            .filterNot { it.isVirtual }
            .map(::readDevice)
            .filter { device -> !device.isVirtual && ExternalInputDevicePolicy.hasDesktopInput(device) }
            .sortedBy { it.name.lowercase() }
            .toList()
        onDevicesChanged(devices)
    }

    @Suppress("NewApi")
    private fun readDevice(device: InputDevice): ExternalInputDevice {
        // SOURCE_TOUCHPAD has existed since API 9, so this works on our minSdk 23 devices too.
        val trackpad = device.supportsSource(InputDevice.SOURCE_TOUCHPAD)
        val external = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            device.isExternal
        } else null
        return ExternalInputDevice(
            id = device.id,
            name = device.name,
            hasKeyboard = device.supportsSource(InputDevice.SOURCE_KEYBOARD),
            hasMouse = device.supportsSource(InputDevice.SOURCE_MOUSE),
            hasTrackpad = trackpad,
            isVirtual = device.isVirtual,
            isExternal = external,
            hasGamepad = device.supportsSource(InputDevice.SOURCE_GAMEPAD),
            hasStylus = device.supportsSource(InputDevice.SOURCE_STYLUS)
        )
    }

    override fun close() = stop()
}
