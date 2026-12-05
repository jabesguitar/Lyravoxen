package com.lyravoxen.android.data

import android.app.Activity
import android.app.ActivityManager
import android.app.ActivityOptions
import android.content.ActivityNotFoundException
import android.content.ComponentName
import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import android.os.Build
import android.view.Display

enum class ExternalDisplayLaunchResult {
    LAUNCHED,
    UNSUPPORTED,
    BLOCKED,
    APP_NOT_FOUND
}

object ExternalDisplayFallbackPolicy {
    fun shouldOfferPhoneFallback(result: ExternalDisplayLaunchResult): Boolean =
        result == ExternalDisplayLaunchResult.UNSUPPORTED || result == ExternalDisplayLaunchResult.BLOCKED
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

        // Check the component at launch time: catalog results may become stale after uninstall/update.
        if (!isLaunchableNow(activity, app, intent)) {
            return ExternalDisplayLaunchResult.APP_NOT_FOUND
        }

        val hasFeature = activity.packageManager.hasSystemFeature(
            PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS
        )
        val platformAllows = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
            val manager = activity.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
            runCatching {
                manager.isActivityStartAllowedOnDisplay(activity, displayId, intent)
            }.getOrDefault(false)
        } else {
            null
        }

        val launchMode = ExternalDisplayLaunchPolicy.resolve(
            ExternalDisplayLaunchCapabilities(
                apiLevel = Build.VERSION.SDK_INT,
                supportsActivitiesOnSecondaryDisplays = hasFeature,
                activityLaunchAllowed = platformAllows
            )
        )
        if (launchMode != ExternalDisplayLaunchMode.SECONDARY_ACTIVITY) {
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
        } catch (_: ActivityNotFoundException) {
            ExternalDisplayLaunchResult.APP_NOT_FOUND
        } catch (_: SecurityException) {
            ExternalDisplayLaunchResult.BLOCKED
        } catch (_: IllegalArgumentException) {
            ExternalDisplayLaunchResult.BLOCKED
        }
    }


    /** Explicit fallback to Android's primary display after secondary launch is denied/unsupported. */
    fun launchOnDefaultDisplay(
        activity: Activity,
        app: DesktopLaunchableApp
    ): ExternalDisplayLaunchResult {
        val intent = Intent(Intent.ACTION_MAIN)
            .addCategory(Intent.CATEGORY_LAUNCHER)
            .setComponent(ComponentName(app.packageName, app.activityName))
        if (!isLaunchableNow(activity, app, intent)) return ExternalDisplayLaunchResult.APP_NOT_FOUND
        return try {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
                val options = ActivityOptions.makeBasic().setLaunchDisplayId(Display.DEFAULT_DISPLAY)
                activity.startActivity(intent, options.toBundle())
            } else {
                activity.startActivity(intent)
            }
            ExternalDisplayLaunchResult.LAUNCHED
        } catch (_: ActivityNotFoundException) {
            ExternalDisplayLaunchResult.APP_NOT_FOUND
        } catch (_: SecurityException) {
            ExternalDisplayLaunchResult.BLOCKED
        } catch (_: IllegalArgumentException) {
            ExternalDisplayLaunchResult.BLOCKED
        }
    }

    private fun isLaunchableNow(
        activity: Activity,
        app: DesktopLaunchableApp,
        launchIntent: Intent
    ): Boolean {
        return runCatching {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
                activity.packageManager.getActivityInfo(
                    ComponentName(app.packageName, app.activityName),
                    PackageManager.ComponentInfoFlags.of(0)
                )
            } else {
                @Suppress("DEPRECATION")
                activity.packageManager.getActivityInfo(
                    ComponentName(app.packageName, app.activityName),
                    0
                )
            }
            activity.packageManager.resolveActivity(launchIntent, 0) != null
        }.getOrDefault(false)
    }
}
