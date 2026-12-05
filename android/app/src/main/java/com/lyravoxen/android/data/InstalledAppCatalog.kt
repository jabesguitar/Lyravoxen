package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent

/** A launchable app discovered through the system launcher contract. */
data class DesktopLaunchableApp(
    val packageName: String,
    val activityName: String,
    val componentName: String,
    val label: String
)

/**
 * Discovers apps explicitly exposed by Android's MAIN/LAUNCHER intent contract.
 * This avoids QUERY_ALL_PACKAGES and keeps package visibility scoped to launcher apps.
 */
class InstalledAppCatalog(context: Context) {
    private val appContext = context.applicationContext
    private val packageManager = appContext.packageManager

    @Suppress("DEPRECATION")
    fun load(): List<DesktopLaunchableApp> {
        val launcherIntent = Intent(Intent.ACTION_MAIN).addCategory(Intent.CATEGORY_LAUNCHER)
        return packageManager.queryIntentActivities(launcherIntent, 0)
            .mapNotNull { resolveInfo ->
                val activityInfo = resolveInfo.activityInfo ?: return@mapNotNull null
                if (activityInfo.packageName == appContext.packageName) return@mapNotNull null
                if (!activityInfo.enabled || !activityInfo.applicationInfo.enabled || !activityInfo.exported) {
                    return@mapNotNull null
                }
                val component = "${activityInfo.packageName}/${activityInfo.name}"
                DesktopLaunchableApp(
                    packageName = activityInfo.packageName,
                    activityName = activityInfo.name,
                    componentName = component,
                    label = resolveInfo.loadLabel(packageManager).toString()
                        .ifBlank { activityInfo.packageName }
                )
            }
            .distinctBy { it.componentName }
            .sortedWith(compareBy(String.CASE_INSENSITIVE_ORDER) { it.label })
    }
}

/** Small pure policies shared by catalog search and package lifecycle refresh. */
object InstalledAppCatalogPolicy {
    fun shouldRefresh(action: String?): Boolean = when (action) {
        Intent.ACTION_PACKAGE_ADDED,
        Intent.ACTION_PACKAGE_REMOVED,
        Intent.ACTION_PACKAGE_CHANGED,
        Intent.ACTION_PACKAGE_REPLACED -> true
        else -> false
    }

    fun matchesQuery(app: DesktopLaunchableApp, query: String): Boolean {
        val normalized = query.trim()
        if (normalized.isEmpty()) return true
        return app.label.contains(normalized, ignoreCase = true) ||
            app.packageName.contains(normalized, ignoreCase = true)
    }
}
