package com.lyravoxen.android.data

import android.content.Context
import org.json.JSONArray

object DesktopAppUsagePolicy {
    const val MAX_RECENT_PACKAGES = 12

    fun recordLaunch(recentPackages: List<String>, packageName: String): List<String> {
        val normalized = packageName.trim()
        if (normalized.isEmpty()) return recentPackages.distinct().take(MAX_RECENT_PACKAGES)
        return (listOf(normalized) + recentPackages.filterNot { it == normalized })
            .distinct()
            .take(MAX_RECENT_PACKAGES)
    }

    fun orderByRecency(
        apps: List<DesktopLaunchableApp>,
        recentPackages: List<String>
    ): List<DesktopLaunchableApp> {
        val recentRank = recentPackages.withIndex().associate { it.value to it.index }
        return apps.sortedWith(
            compareBy<DesktopLaunchableApp> { recentRank[it.packageName] ?: Int.MAX_VALUE }
                .thenBy { it.label.lowercase() }
                .thenBy { it.componentName }
        )
    }
}

/** Local-only recent-launch history; stores package names, never account or device identifiers. */
class DesktopAppUsageStore(context: Context) {
    private val preferences = context.applicationContext.getSharedPreferences(
        "desktop_app_usage",
        Context.MODE_PRIVATE
    )

    fun recentPackages(): List<String> {
        val raw = preferences.getString(KEY_RECENTS, null) ?: return emptyList()
        return runCatching {
            val json = JSONArray(raw)
            (0 until json.length()).mapNotNull { index ->
                json.optString(index).takeIf { it.isNotBlank() }
            }.distinct().take(DesktopAppUsagePolicy.MAX_RECENT_PACKAGES)
        }.getOrDefault(emptyList())
    }

    fun recordLaunch(packageName: String) {
        val updated = DesktopAppUsagePolicy.recordLaunch(recentPackages(), packageName)
        val json = JSONArray().apply { updated.forEach(::put) }
        preferences.edit().putString(KEY_RECENTS, json.toString()).apply()
    }

    fun orderByRecency(apps: List<DesktopLaunchableApp>): List<DesktopLaunchableApp> =
        DesktopAppUsagePolicy.orderByRecency(apps, recentPackages())

    private companion object {
        const val KEY_RECENTS = "recent_packages"
    }
}
