package com.lyravoxen.android.data

import android.app.Activity
import android.app.ActivityManager
import android.app.ActivityOptions
import android.content.ComponentName
import android.content.Intent
import android.content.pm.PackageManager
import android.os.Build

enum class ExternalDisplayLaunchResult {
    LAUNCHED,
    UNSUPPORTED,
    BLOCKED,
    APP_NOT_FOUND
}

/** Pure capability gate, independently testable without a device or Android framework. */
internal object ExternalDisplayLaunchPolicy {
    fun canLaunch(
        apiLevel: Int,
        hasSecondaryDisplayFeature: Boolean,
        platformAllows: Boolean?
    ): Boolean {
        if (apiLevel < Build.VERSION_CODES.O || !hasSecondaryDisplayFeature) return false
        return apiLevel < Build.VERSION_CODES.Q || platformAllows == true
    }
}

/**
 * Launches a real installed Android app on the active public display when Android permits it.
 * Windowing, minimizing, focus and task switching remain owned by Android WindowManager.
 */
object ExternalDisplayAppLauncher {
    fun launch(
        activity: Activity,
        app: DesktopLaunchableApp,
        displayId: Int
    ): ExternalDisplayLaunchResult {
        val intent = Intent(Intent.ACTION_MAIN)
            .addCategory(Intent.CATEGORY_LAUNCHER)
            .setComponent(ComponentName(app.packageName, app.activityName))

        val hasFeature = activity.packageManager.hasSystemFeature(
            PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS
        )
        val platformAllows = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            val manager = activity.getSystemService(Activity.ACTIVITY_SERVICE) as ActivityManager
            runCatching {
                manager.isActivityStartAllowedOnDisplay(activity, displayId, intent)
            }.getOrDefault(false)
        } else {
            null
        }

        if (!ExternalDisplayLaunchPolicy.canLaunch(
                Build.VERSION.SDK_INT,
                hasFeature,
                platformAllows
            )
        ) {
            return if (Build.VERSION.SDK_INT < Build.VERSION_CODES.O || !hasFeature) {
                ExternalDisplayLaunchResult.UNSUPPORTED
            } else {
                ExternalDisplayLaunchResult.BLOCKED
            }
        }

        return try {
            val options = ActivityOptions.makeBasic().setLaunchDisplayId(displayId)
            activity.startActivity(intent, options.toBundle())
            ExternalDisplayLaunchResult.LAUNCHED
        } catch (_: android.content.ActivityNotFoundException) {
            ExternalDisplayLaunchResult.APP_NOT_FOUND
        } catch (_: SecurityException) {
            ExternalDisplayLaunchResult.BLOCKED
        } catch (_: IllegalArgumentException) {
            ExternalDisplayLaunchResult.BLOCKED
        }
    }
}
