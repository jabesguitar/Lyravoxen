package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class DesktopCapabilityReportInstrumentedTest {
    @Test
    fun readsLocalCapabilityReportWithoutExportingUniqueDeviceIdentifiers() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val reader = DesktopCapabilityReportReader(context)
        val report = reader.read(
            inputDevices = emptyList(),
            resolvedSecondaryHome = null
        )

        assertTrue(report.apiLevel >= 23)
        assertTrue(report.eligibleExternalDisplays >= 0)
        assertEquals(0, report.physicalKeyboardCount)
        assertEquals(0, report.physicalMouseCount)
        assertEquals(0, report.physicalTouchpadCount)
        assertEquals(0, report.physicalGamepadCount)
        assertEquals(0, report.physicalStylusCount)
        assertEquals(CapabilityStatus.UNKNOWN, report.secondaryHomeResolution)

        val summary = report.toSafeSummary()
        assertFalse(summary.keys.any { key ->
            key.contains("fingerprint", ignoreCase = true) ||
                key.contains("serial", ignoreCase = true) ||
                key.contains("mac", ignoreCase = true) ||
                key.contains("ip", ignoreCase = true) ||
                key.contains("advertising", ignoreCase = true)
        })
    }

    @Test
    fun manifestDeclarationDoesNotPretendTheSystemSelectedSecondaryHome() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val reader = DesktopCapabilityReportReader(context)
        val manifestDeclared = reader.isSecondaryHomeManifestEntryResolvable()
        assertTrue(manifestDeclared)
        val report = reader.read(
            inputDevices = emptyList(),
            resolvedSecondaryHome = null
        )
        assertEquals(CapabilityStatus.UNKNOWN, report.secondaryHomeResolution)
        assertEquals(
            if (manifestDeclared) CapabilityStatus.SUPPORTED else CapabilityStatus.UNSUPPORTED,
            report.secondaryHomeManifestEntry
        )
    }
}
