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
        ActivityScenario.launch(ExternalDesktopActivity::class.java).use { scenario ->
            scenario.onActivity { activity ->
                val result = DesktopWindowingCapabilityReader.read(activity, activity.display?.displayId ?: 0)
                assertTrue(result.apiLevel >= 23)
                assertTrue(result.summary.isNotBlank())
                assertTrue(result.displayId >= 0)
            }
        }
    }
}
