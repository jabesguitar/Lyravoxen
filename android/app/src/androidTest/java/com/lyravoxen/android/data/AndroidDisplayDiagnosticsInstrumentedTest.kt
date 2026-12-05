package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.json.JSONObject
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidDisplayDiagnosticsInstrumentedTest {
    @Test
    fun reportIncludesObservedDesktopCapabilitiesAndKeepsSecondaryHomeUnknown() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val root = JSONObject(AndroidDisplayDiagnostics(context).createReport())
        val capabilities = root.getJSONObject("desktopCapabilities")

        assertTrue(root.has("displays"))
        assertTrue(root.has("usb"))
        assertTrue(capabilities.getInt("apiLevel") >= 23)
        assertTrue(capabilities.getInt("eligibleExternalDisplays") >= 0)
        assertTrue(capabilities.getInt("physicalKeyboardCount") >= 0)
        assertTrue(capabilities.getInt("physicalMouseCount") >= 0)
        assertTrue(capabilities.getInt("physicalTouchpadCount") >= 0)
        assertEquals("UNKNOWN", capabilities.getString("secondaryHomeResolution"))
        assertTrue(capabilities.has("secondaryActivityLaunch"))
        assertTrue(capabilities.has("selectedBackend"))
        val launchStatus = capabilities.getString("secondaryActivityLaunch")
        assertTrue(launchStatus in setOf("SUPPORTED", "UNSUPPORTED", "BLOCKED", "UNKNOWN"))
        if (capabilities.getInt("eligibleExternalDisplays") > 0 && capabilities.getInt("apiLevel") >= 29) {
            assertTrue(launchStatus == "SUPPORTED" || launchStatus == "BLOCKED")
        }
        assertTrue(capabilities.has("fallbackReason"))
    }
}
