package com.lyravoxen.android.data

import androidx.test.core.app.ActivityScenario
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.MainActivity
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class DesktopWindowingCapabilityReaderInstrumentedTest {
    @Test fun readerReportsPublicActivityStateAndStableDisplayId() {
        var snapshot: DesktopWindowingCapabilitySnapshot? = null

        ActivityScenario.launch(MainActivity::class.java).use { scenario ->
            scenario.onActivity { activity ->
                snapshot = DesktopWindowingCapabilityReader.read(
                    activity,
                    activity.display?.displayId ?: 0
                )
            }
        }

        // Read only the immutable snapshot captured while Activity was alive.
        val observed = requireNotNull(snapshot) { "Windowing capability snapshot was not captured" }
        assertTrue(observed.apiLevel >= 23)
        assertTrue(observed.summary.isNotBlank())
        assertTrue(observed.displayId >= 0)
    }
}
