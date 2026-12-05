package com.lyravoxen.android.data

import androidx.test.core.app.ActivityScenario
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.ExternalDesktopActivity
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class DesktopWindowingCapabilityReaderInstrumentedTest {
    @Test fun readerReportsPublicActivityStateAndStableDisplayId() {
        var observedDisplayId = -1
        var observedApiLevel = 0
        var observedSummary = ""

        ActivityScenario.launch(ExternalDesktopActivity::class.java).use { scenario ->
            scenario.onActivity { activity ->
                val result = DesktopWindowingCapabilityReader.read(activity, activity.display?.displayId ?: 0)
                observedDisplayId = result.displayId
                observedApiLevel = result.apiLevel
                observedSummary = result.summary
            }
        }

        // Assert on captured immutable values after the ActivityScenario has closed.
        assertTrue(observedApiLevel >= 23)
        assertTrue(observedSummary.isNotBlank())
        assertTrue(observedDisplayId >= 0)
    }
}
