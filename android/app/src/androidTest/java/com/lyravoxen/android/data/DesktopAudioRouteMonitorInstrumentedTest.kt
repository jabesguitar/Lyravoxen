package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopAudioRouteMonitorInstrumentedTest {
    @Test fun readsPublicOutputInventoryAndCanStopRepeatedly() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        var latest = emptyList<DesktopAudioRoute>()
        val monitor = DesktopAudioRouteMonitor(context) { latest = it }
        try {
            monitor.start()
            assertTrue(latest.all { it.transientId >= 0 && it.label.isNotBlank() })
            monitor.stop()
            monitor.stop()
            monitor.start()
            assertTrue(latest.all { it.label.isNotBlank() })
        } finally {
            monitor.close()
        }
    }
}
