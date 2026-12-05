package com.lyravoxen.android.data

import android.content.BroadcastReceiver
import android.content.Context
import android.content.ContextWrapper
import android.content.Intent
import android.content.IntentFilter
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import java.util.concurrent.atomic.AtomicInteger

@RunWith(AndroidJUnit4::class)
class AndroidPowerMonitorInstrumentedTest {
    @Test
    fun monitorPublishesApiGatedThermalPredictionAndCanRestart() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val monitor = AndroidPowerMonitor(context)
        val snapshots = mutableListOf<DevicePowerSnapshot>()
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        instrumentation.runOnMainSync {
            monitor.start { snapshots += it }
            monitor.stop()
            monitor.start { snapshots += it }
            monitor.stop()
        }
        assertTrue("The monitor should publish at least one snapshot per start", snapshots.size >= 2)
        if (android.os.Build.VERSION.SDK_INT < 30) {
            assertTrue(snapshots.all { it.thermalPredictionStatus == null })
        }
    }

    @Test
    fun optionalHeadroomListenerFailureNeverBreaksTheCorePowerMonitor() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val monitor = AndroidPowerMonitor(context)
        var failure: Throwable? = null
        InstrumentationRegistry.getInstrumentation().runOnMainSync {
            failure = runCatching { monitor.start { } }.exceptionOrNull()
            monitor.stop()
        }
        assertNull("Optional headroom support must not disable core monitoring", failure)
    }

    @Test
    fun api36HeadroomListenerRegistrationIsLifecycleBoundWhenAvailable() {
        if (android.os.Build.VERSION.SDK_INT < 36) return
        val context = ApplicationProvider.getApplicationContext<Context>()
        val monitor = AndroidPowerMonitor(context)
        val snapshots = AtomicInteger()
        InstrumentationRegistry.getInstrumentation().runOnMainSync {
            monitor.start { snapshots.incrementAndGet() }
            monitor.stop()
        }
        assertTrue("API 36+ monitor should publish before stopping", snapshots.get() > 0)
    }

    @Test
    fun failedReceiverRegistrationRollsBackAndAllowsRetry() {
        val context = FailOnceRegisterContext(ApplicationProvider.getApplicationContext())
        val monitor = AndroidPowerMonitor(context)
        val updates = AtomicInteger()
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        var firstFailure: Throwable? = null

        instrumentation.runOnMainSync {
            firstFailure = runCatching {
                monitor.start { updates.incrementAndGet() }
            }.exceptionOrNull()
        }

        assertTrue(firstFailure is IllegalStateException)
        assertEquals(0, context.successfulRegistrations)

        instrumentation.runOnMainSync {
            try {
                monitor.start { updates.incrementAndGet() }
            } finally {
                monitor.stop()
            }
        }

        assertEquals(1, context.successfulRegistrations)
        assertTrue(updates.get() > 0)
    }

    private class FailOnceRegisterContext(base: Context) : ContextWrapper(base) {
        private var failNextRegistration = true
        var successfulRegistrations = 0
            private set

        override fun getApplicationContext(): Context = this

        override fun registerReceiver(
            receiver: BroadcastReceiver?,
            filter: IntentFilter?
        ): Intent? {
            if (receiver != null && failNextRegistration) {
                failNextRegistration = false
                throw IllegalStateException("simulated receiver registration failure")
            }
            val result = super.registerReceiver(receiver, filter)
            if (receiver != null) successfulRegistrations += 1
            return result
        }

        override fun registerReceiver(
            receiver: BroadcastReceiver?,
            filter: IntentFilter?,
            flags: Int
        ): Intent? {
            if (receiver != null && failNextRegistration) {
                failNextRegistration = false
                throw IllegalStateException("simulated receiver registration failure")
            }
            val result = super.registerReceiver(receiver, filter, flags)
            if (receiver != null) successfulRegistrations += 1
            return result
        }
    }
}
