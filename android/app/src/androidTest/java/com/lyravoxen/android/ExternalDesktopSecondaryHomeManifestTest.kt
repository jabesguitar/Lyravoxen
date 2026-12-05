package com.lyravoxen.android

import android.content.ComponentName
import android.content.Intent
import android.content.pm.ActivityInfo
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class ExternalDesktopSecondaryHomeManifestTest {
    private val context
        get() = InstrumentationRegistry.getInstrumentation().targetContext

    @Test
    fun secondaryHomeAliasIsDiscoverableAndTargetsExternalDesktopActivity() {
        val intent = Intent(Intent.ACTION_MAIN)
            .addCategory(Intent.CATEGORY_SECONDARY_HOME)
        val match = context.packageManager.queryIntentActivities(intent, 0)
            .firstOrNull { it.activityInfo?.name == "com.lyravoxen.android.ExternalDesktopSecondaryHome" }

        assertNotNull("Lyravoxen must publish a secondary-display HOME entry point", match)
        val info = match!!.activityInfo
        assertEquals("com.lyravoxen.android.ExternalDesktopActivity", info.targetActivity)
        assertTrue("Secondary HOME must be launchable by Android system", info.exported)
        assertFalse(
            "Secondary HOME target must allow independent instances",
            info.launchMode == ActivityInfo.LAUNCH_SINGLE_TASK ||
                info.launchMode == ActivityInfo.LAUNCH_SINGLE_INSTANCE
        )
    }

    @Test
    fun secondaryHomeAliasDoesNotReplacePrimaryPhoneLauncher() {
        val intent = Intent(Intent.ACTION_MAIN).addCategory(Intent.CATEGORY_HOME)
        val matches = context.packageManager.queryIntentActivities(intent, 0)
        assertTrue(
            "The secondary HOME alias must not register itself as the phone's primary HOME",
            matches.none { it.activityInfo?.name == "com.lyravoxen.android.ExternalDesktopSecondaryHome" }
        )
    }
}
