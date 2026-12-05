package com.lyravoxen.android.data

import android.content.Intent
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class InstalledAppCatalogPolicyTest {
    private val app = DesktopLaunchableApp(
        packageName = "com.google.android.youtube",
        activityName = "com.google.android.youtube.HomeActivity",
        componentName = "com.google.android.youtube/com.google.android.youtube.HomeActivity",
        label = "YouTube"
    )

    @Test fun packageInstallRemoveChangeAndReplaceRefreshCatalog() {
        assertTrue(InstalledAppCatalogPolicy.shouldRefresh(Intent.ACTION_PACKAGE_ADDED))
        assertTrue(InstalledAppCatalogPolicy.shouldRefresh(Intent.ACTION_PACKAGE_REMOVED))
        assertTrue(InstalledAppCatalogPolicy.shouldRefresh(Intent.ACTION_PACKAGE_CHANGED))
        assertTrue(InstalledAppCatalogPolicy.shouldRefresh(Intent.ACTION_PACKAGE_REPLACED))
    }

    @Test fun unrelatedBroadcastsDoNotRefreshCatalog() {
        assertFalse(InstalledAppCatalogPolicy.shouldRefresh(Intent.ACTION_BATTERY_CHANGED))
        assertFalse(InstalledAppCatalogPolicy.shouldRefresh(null))
    }

    @Test fun searchMatchesVisibleLabelAndPackageName() {
        assertTrue(InstalledAppCatalogPolicy.matchesQuery(app, "you"))
        assertTrue(InstalledAppCatalogPolicy.matchesQuery(app, "ANDROID.YOUTUBE"))
        assertFalse(InstalledAppCatalogPolicy.matchesQuery(app, "whatsapp"))
    }

    @Test fun blankSearchKeepsAllCatalogEntries() {
        assertTrue(InstalledAppCatalogPolicy.matchesQuery(app, "  "))
    }
}
