package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.ComponentCallbacks2
import android.content.Context
import android.content.res.Configuration
import kotlinx.coroutines.flow.MutableSharedFlow
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.SharedFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asSharedFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update
import java.io.Closeable

/**
 * One process-scoped observer shared by visible Activities and active audio playback.
 * It retains only application context and never stores an Activity, View or UI callback.
 */
class DevicePowerRepository private constructor(context: Context) : ComponentCallbacks2 {
    private val appContext = context.applicationContext
    private val monitor = AndroidPowerMonitor(appContext)
    private val activityManager = appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
    private val mutableSnapshot = MutableStateFlow(DevicePowerSnapshot())
    val snapshot: StateFlow<DevicePowerSnapshot> = mutableSnapshot.asStateFlow()
    private val mutableTrimMemoryEvents = MutableSharedFlow<Int>(replay = 1, extraBufferCapacity = 8)
    val trimMemoryEvents: SharedFlow<Int> = mutableTrimMemoryEvents.asSharedFlow()

    init {
        // One process-scoped callback registration; no polling loop and no Activity reference.
        appContext.registerComponentCallbacks(this)
    }

    private val leases = PowerMonitorLeaseCounter(
        onFirstLease = {
            monitor.start { value ->
                // Reuse the existing low-frequency power sample to detect memory recovery.
                // No second polling loop is introduced, and the pressure signal is preserved.
                refreshMemoryPressure()
                mutableSnapshot.update { current -> value.copy(memoryPressure = current.memoryPressure) }
            }
        },
        onLastLeaseReleased = {
            monitor.stop()
        }
    )

    /** Acquire while a screen is visible or playback is active; close when that owner stops. */
    fun acquire(): Closeable {
        // A lifecycle transition is a safe, low-frequency point to verify memory recovery.
        refreshMemoryPressure()
        return leases.acquire()
    }

    override fun onTrimMemory(level: Int) {
        mutableTrimMemoryEvents.tryEmit(level)
        if (MemoryPressurePolicy.shouldReduceOptionalWork(level)) {
            mutableSnapshot.update { it.copy(memoryPressure = true) }
        }
    }

    override fun onLowMemory() {
        mutableTrimMemoryEvents.tryEmit(MemoryPressurePolicy.TRIM_MEMORY_COMPLETE)
        mutableSnapshot.update { it.copy(memoryPressure = true) }
    }

    override fun onConfigurationChanged(newConfig: Configuration) = Unit

    private fun refreshMemoryPressure() {
        runCatching {
            ActivityManager.MemoryInfo().also(activityManager::getMemoryInfo)
        }.onSuccess { info ->
            val availableMb = (info.availMem / (1024L * 1024L))
                .coerceAtMost(Int.MAX_VALUE.toLong()).toInt()
            when {
                MemoryPressurePolicy.hasRecovered(info.lowMemory, availableMb) ->
                    mutableSnapshot.update { it.copy(memoryPressure = false) }
                info.lowMemory || availableMb < MemoryPressurePolicy.RECOVERY_THRESHOLD_MB ->
                    mutableSnapshot.update { it.copy(memoryPressure = true) }
            }
        }
    }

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
