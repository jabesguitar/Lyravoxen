package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import com.lyravoxen.android.MainActivity
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class DesktopAppIconCacheInstrumentedTest {
    @Test
    fun trimAndRecoveryActuallyResizeLruCacheAndAllowReload() = runBlocking {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val activityName = MainActivity::class.java.name
        val app = DesktopLaunchableApp(
            packageName = context.packageName,
            activityName = activityName,
            componentName = "${context.packageName}/$activityName",
            label = "Lyravoxen"
        )
        val cache = DesktopAppIconCache(context, maxEntries = 4, maxConcurrentTasks = 1)

        try {
            assertNotNull("The app icon should load before pressure", cache.load(app))
            assertEquals(1, cache.entryCountForTest())
            assertEquals(4, cache.maxSizeForTest())

            cache.onTrimMemory(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN)
            assertEquals("UI_HIDDEN must release reconstructible icons", 0, cache.entryCountForTest())
            assertEquals(1, cache.maxSizeForTest())

            cache.onMemoryRecovered()
            assertEquals(4, cache.maxSizeForTest())
            assertNotNull("The icon must be reloadable after memory recovery", cache.load(app))
            assertEquals(1, cache.entryCountForTest())

            cache.updateBudget(baseMaxEntries = 8, effectiveMaxEntries = 2, constrained = true)
            assertEquals("The effective constrained budget must resize the real LruCache", 2, cache.maxSizeForTest())
            cache.onTrimMemory(MemoryPressurePolicy.TRIM_MEMORY_COMPLETE)
            assertEquals(0, cache.entryCountForTest())
            assertEquals(1, cache.maxSizeForTest())

            cache.onMemoryRecovered()
            assertEquals(8, cache.maxSizeForTest())
        } finally {
            cache.clear()
        }
    }
}
