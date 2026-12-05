package com.lyravoxen.android.data

import android.content.Context
import android.content.ContentValues
import android.os.Build
import android.provider.MediaStore
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import kotlinx.coroutines.runBlocking
import org.json.JSONObject
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidSupportDiagnosticsInstrumentedTest {
    @Test
    fun writerPersistsCompleteJsonThroughARealContentResolverUri() = runBlocking {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.Q) return@runBlocking
        val context = ApplicationProvider.getApplicationContext<Context>()
        val resolver = context.contentResolver
        val values = ContentValues().apply {
            put(MediaStore.MediaColumns.DISPLAY_NAME, "lyravoxen-support-test.json")
            put(MediaStore.MediaColumns.MIME_TYPE, "application/json")
            put(MediaStore.MediaColumns.IS_PENDING, 1)
        }
        val uri = resolver.insert(MediaStore.Downloads.EXTERNAL_CONTENT_URI, values)
            ?: throw AssertionError("MediaStore did not create a test document")
        val expected = """{"schemaVersion":1,"probe":"saf-content-resolver"}"""
        try {
            AndroidSupportDiagnosticsWriter.write(expected) {
                resolver.openOutputStream(uri, "w")
            }
            val actual = resolver.openInputStream(uri)?.bufferedReader(Charsets.UTF_8)?.use { it.readText() }
            assertEquals(expected, actual)
            resolver.update(uri, ContentValues().apply {
                put(MediaStore.MediaColumns.IS_PENDING, 0)
            }, null, null)
        } finally {
            resolver.delete(uri, null, null)
        }
    }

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
        assertTrue(report.getJSONObject("frameHealth").getBoolean("available"))
        assertTrue(report.getJSONObject("frameHealth").getString("source") == "main_activity_window")
    }
}
