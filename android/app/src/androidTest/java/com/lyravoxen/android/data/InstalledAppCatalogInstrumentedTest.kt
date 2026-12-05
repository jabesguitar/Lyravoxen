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
class InstalledAppCatalogInstrumentedTest {
    @Test
    fun catalogContainsUniqueSortedLaunchableActivitiesAndExcludesLyravoxen() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val apps = InstalledAppCatalog(context).load()

        assertFalse(apps.any { it.packageName == context.packageName })
        assertEquals(apps.size, apps.map { it.componentName }.distinct().size)
        val labels = apps.map { it.label.lowercase() }
        assertEquals(labels.sorted(), labels)
        apps.forEach { app ->
            assertTrue(app.packageName.isNotBlank())
            assertTrue(app.activityName.isNotBlank())
            assertTrue(app.componentName.contains("/"))
            assertTrue(app.label.isNotBlank())
        }
    }
}
