package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import kotlinx.coroutines.runBlocking
import org.json.JSONObject
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidSupportDiagnosticsInstrumentedTest {
    @Test
    fun deviceReportCanBeReducedToPrivacySafeSupportDocument() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val displayReport = AndroidDisplayDiagnostics(context).createReport()
        val exits = ProcessExitDiagnostics.readLatest(context, maxEntries = 3)
        val report = JSONObject(
            AndroidSupportDiagnostics.createReport(
                displayReportJson = displayReport,
                power = DevicePowerSnapshot(batteryPercent = 50, thermalStatus = 0),
                frameHealth = FrameHealthSnapshot(10, 1, 0, 40_000_000L),
                processExits = exits
            )
        )

        assertTrue(report.getInt("schemaVersion") == AndroidSupportDiagnostics.SCHEMA_VERSION)
        assertTrue(report.getJSONObject("privacy").getBoolean("containsUserContent").not())
        assertTrue(report.getJSONObject("privacy").getBoolean("containsCredentials").not())
        assertTrue(report.getJSONObject("privacy").getBoolean("containsNetworkAddresses").not())
        assertTrue(report.getJSONObject("privacy").getBoolean("containsAudioOrFileUris").not())
        assertFalse(report.toString().contains("deviceName"))
        assertFalse(report.toString().contains("buildId"))
        assertTrue(report.has("power"))
        assertTrue(report.has("frameHealth"))
    }
}
