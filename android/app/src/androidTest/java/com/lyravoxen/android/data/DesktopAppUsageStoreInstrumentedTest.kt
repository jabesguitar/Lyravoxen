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
class DesktopAppUsageStoreInstrumentedTest {
    @Test
    fun recentLaunchesPersistAcrossStoreInstancesAndCanBeCleared() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        context.getSharedPreferences(DesktopAppUsageStore.PREFERENCES_NAME, Context.MODE_PRIVATE).edit().clear().commit()
        val first = DesktopAppUsageStore(context)
        first.recordLaunch("com.example.alpha")
        first.recordLaunch("com.example.beta")
        val second = DesktopAppUsageStore(context)
        assertEquals(listOf("com.example.beta", "com.example.alpha"), second.recentPackages())
        context.getSharedPreferences("desktop_app_usage", Context.MODE_PRIVATE).edit().clear().commit()
        assertEquals(emptyList<String>(), DesktopAppUsageStore(context).recentPackages())
    }
}
