package com.lyravoxen.android.data

import android.os.Build
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class ProcessExitDiagnosticsInstrumentedTest {
    @Test
    fun queryIsApiGatedBoundedAndSafeOnTheDevice() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<android.content.Context>()
        val diagnostics = ProcessExitDiagnostics.readLatest(context, maxEntries = 2)

        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.R) {
            assertTrue("API 23-29 must use the no-op fallback", diagnostics.isEmpty())
        } else {
            assertTrue("The platform query must respect its requested bound", diagnostics.size <= 2)
            diagnostics.forEach { entry ->
                assertTrue(entry.timestampMs >= 0L)
                assertTrue(entry.reasonLabel.isNotBlank())
                assertTrue(entry.pssKb >= 0L)
                assertTrue(entry.rssKb >= 0L)
                assertTrue(entry.toSafeLogLine().length < 256)
            }
        }
    }

    @Test
    fun nonPositiveRequestedLimitIsClampedToOne() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<android.content.Context>()
        val diagnostics = ProcessExitDiagnostics.readLatest(context, maxEntries = 0)
        assertTrue(diagnostics.size <= 1)
    }
}
