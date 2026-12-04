package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class ExternalInputDeviceMonitorInstrumentedTest {
    @Test
    fun startPublishesSnapshotAndListenerCallbacksRefreshItWithoutDuplicateRegistration() {
        val snapshots = mutableListOf<List<ExternalInputDevice>>()
        val context = ApplicationProvider.getApplicationContext<Context>()
        val monitor = ExternalInputDeviceMonitor(context) { snapshots.add(it) }

        monitor.start()
        assertEquals(1, snapshots.size)
        monitor.start()
        assertEquals(1, snapshots.size)

        monitor.onInputDeviceAdded(-1)
        monitor.onInputDeviceChanged(-1)
        monitor.onInputDeviceRemoved(-1)
        assertEquals(4, snapshots.size)

        monitor.stop()
        monitor.stop()
        // A callback queued before unregister may still be delivered by the platform.
        // It must not publish after stop, and close must remain idempotent.
        monitor.onInputDeviceAdded(-1)
        monitor.onInputDeviceChanged(-1)
        monitor.onInputDeviceRemoved(-1)
        monitor.close()
        assertEquals(4, snapshots.size)
    }
}
