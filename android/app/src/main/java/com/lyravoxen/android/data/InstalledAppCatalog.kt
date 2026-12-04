package com.lyravoxen.android.data

import android.content.Context
import android.content.Intent
import android.graphics.drawable.Drawable

/** A launchable app discovered through the system launcher contract. */
data class DesktopLaunchableApp(
    val packageName: String,
    val activityName: String,
    val componentName: String,
    val label: String,
    val icon: Drawable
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
                val component = "${activityInfo.packageName}/${activityInfo.name}"
                DesktopLaunchableApp(
                    packageName = activityInfo.packageName,
                    activityName = activityInfo.name,
                    componentName = component,
                    label = resolveInfo.loadLabel(packageManager).toString()
                        .ifBlank { activityInfo.packageName },
                    icon = resolveInfo.loadIcon(packageManager)
                )
            }
            .distinctBy { it.componentName }
            .sortedWith(compareBy(String.CASE_INSENSITIVE_ORDER) { it.label })
    }
}
