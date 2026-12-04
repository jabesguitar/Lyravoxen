package com.lyravoxen.android.data

import android.content.Context
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import java.io.Closeable

/**
 * One process-scoped observer shared by visible Activities and active audio playback.
 * It retains only application context and never stores an Activity, View or UI callback.
 */
class DevicePowerRepository private constructor(context: Context) {
    private val appContext = context.applicationContext
    private val monitor = AndroidPowerMonitor(appContext)
    private val mutableSnapshot = MutableStateFlow(DevicePowerSnapshot())
    val snapshot: StateFlow<DevicePowerSnapshot> = mutableSnapshot.asStateFlow()

    private val leases = PowerMonitorLeaseCounter(
        onFirstLease = {
            monitor.start { value -> mutableSnapshot.value = value }
        },
        onLastLeaseReleased = {
            monitor.stop()
        }
    )

    /** Acquire while a screen is visible or playback is active; close when that owner stops. */
    fun acquire(): Closeable = leases.acquire()

    companion object {
        @Volatile
        private var instance: DevicePowerRepository? = null

        fun get(context: Context): DevicePowerRepository {
            return instance ?: synchronized(this) {
                instance ?: DevicePowerRepository(context.applicationContext).also {
                    instance = it
                }
            }
        }
    }
}
