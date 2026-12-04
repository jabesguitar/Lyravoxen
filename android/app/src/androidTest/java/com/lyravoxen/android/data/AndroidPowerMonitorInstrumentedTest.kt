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
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import java.util.concurrent.atomic.AtomicInteger

@RunWith(AndroidJUnit4::class)
class AndroidPowerMonitorInstrumentedTest {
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
