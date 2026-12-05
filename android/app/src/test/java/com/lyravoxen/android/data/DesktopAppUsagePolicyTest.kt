package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopAppUsagePolicyTest {
    private fun app(pkg: String, label: String = pkg) = DesktopLaunchableApp(
        packageName = pkg,
        activityName = "$pkg.MainActivity",
        componentName = "$pkg/$pkg.MainActivity",
        label = label
    )

    @Test fun recordsMostRecentFirstAndDeduplicatesPackage() {
        assertEquals(
            listOf("com.b", "com.a", "com.c"),
            DesktopAppUsagePolicy.recordLaunch(listOf("com.a", "com.b", "com.c"), "com.b")
        )
    }

    @Test fun capsRecentHistoryAtTwelvePackages() {
        val old = (1..20).map { "com.app$it" }
        val result = DesktopAppUsagePolicy.recordLaunch(old, "com.new")
        assertEquals(12, result.size)
        assertEquals("com.new", result.first())
    }

    @Test fun blankPackageDoesNotCreateRecentEntry() {
        assertEquals(listOf("com.a"), DesktopAppUsagePolicy.recordLaunch(listOf("com.a"), " "))
    }

    @Test fun ordersFavoritesThenRecentsThenAlphabetically() {
        val apps = listOf(app("com.z", "Zulu"), app("com.a", "Alpha"), app("com.b", "Beta"))
        val ordered = DesktopAppUsagePolicy.orderByRecency(apps, listOf("com.z", "com.b"), listOf("com.a"))
        assertEquals(listOf("com.a", "com.z", "com.b"), ordered.map { it.packageName })
    }

    @Test fun favoriteToggleIsIdempotentAndRemovesExistingPackage() {
        assertEquals(listOf("com.a", "com.b"), DesktopAppUsagePolicy.toggleFavorite(listOf("com.b"), "com.a"))
        assertEquals(listOf("com.b"), DesktopAppUsagePolicy.toggleFavorite(listOf("com.a", "com.b"), "com.a"))
    }
}
