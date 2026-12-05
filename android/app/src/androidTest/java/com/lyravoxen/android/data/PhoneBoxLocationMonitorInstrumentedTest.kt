package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxLocationMonitorInstrumentedTest {
    @Test fun monitorPublishesInitialStateAndStopsIdempotently() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        PhoneBoxLocationStore(context).clear()
        val observed = mutableListOf<PhoneBoxLocationSnapshot>()
        val monitor = PhoneBoxLocationMonitor(context) { observed += it }
        try {
            monitor.start()
            assertTrue(observed.isNotEmpty())
            assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, observed.last().status)
            monitor.stop()
            monitor.stop()
            monitor.start()
            assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, observed.last().status)
        } finally {
            monitor.close()
            PhoneBoxLocationStore(context).clear()
        }
    }
}
