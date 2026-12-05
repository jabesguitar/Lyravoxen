package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import android.hardware.display.DisplayManager
import android.os.Build
import android.view.Display
import com.lyravoxen.android.ExternalDesktopActivity

/**
 * Reads only facts exposed by public Android APIs. A successful manifest query does not prove
 * that an OEM configured a physical external display with system decorations.
 */
class DesktopCapabilityReportReader(private val context: Context) {
    private val appContext = context.applicationContext

    fun read(
        inputDevices: List<ExternalInputDevice>,
        resolvedSecondaryHome: Boolean? = null,
        launchPreflightByDisplay: Map<Int, Boolean?> = emptyMap()
    ): DesktopCapabilityReport {
        val displayManager =
            appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
        val displays = displayManager.displays
            .mapNotNull { display ->
                runCatching { ExternalDisplayCapabilitiesReader.read(display) }.getOrNull()
            }
        val eligible = displays.filter(ExternalDisplayCapabilityPolicy::isEligible)
        val supportsActivities = appContext.packageManager.hasSystemFeature(
            PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS
        )
        val launchAllowed = eligible.firstOrNull()?.let { display ->
            launchPreflightByDisplay[display.displayId]
        }
        val inputs = DesktopCapabilityInputs(
            apiLevel = Build.VERSION.SDK_INT,
            supportsSecondaryActivities = supportsActivities,
            launchAllowed = launchAllowed,
            hasResolvedSecondaryHome = resolvedSecondaryHome == true,
            hasEligibleExternalDisplay = eligible.isNotEmpty(),
            canShowPresentation = eligible.isNotEmpty()
        )
        val (backend, reason) = DesktopCapabilityPolicy.selectBackend(inputs)
        val secondaryHomeStatus = DesktopCapabilityPolicy.statusForSecondaryHome(
            resolvedSecondaryHome
        )
        val activityStatus = DesktopCapabilityPolicy.statusForLaunch(
            Build.VERSION.SDK_INT,
            supportsActivities,
            launchAllowed
        )
        val counts = inputDevices
            .filterNot { it.isVirtual }
            .distinctBy { it.id }
        return DesktopCapabilityReport(
            apiLevel = Build.VERSION.SDK_INT,
            manufacturer = Build.MANUFACTURER.orEmpty(),
            model = Build.MODEL.orEmpty(),
            secondaryActivities = if (supportsActivities) CapabilityStatus.SUPPORTED
                else CapabilityStatus.UNSUPPORTED,
            secondaryActivityLaunch = activityStatus,
            secondaryHomeManifestEntry = statusForSecondaryHomeManifest(),
            secondaryHomeResolution = secondaryHomeStatus,
            eligibleExternalDisplays = eligible.size,
            physicalKeyboardCount = counts.count { it.hasKeyboard },
            physicalMouseCount = counts.count { it.hasMouse },
            physicalTouchpadCount = counts.count { it.hasTrackpad },
            physicalGamepadCount = counts.count {
                it.hasGamepad
            },
            physicalStylusCount = counts.count {
                it.hasStylus
            },
            externalityUnknownDeviceCount = counts.count { it.isExternal == null },
            selectedBackend = backend,
            fallbackReason = reason
        )
    }

    /** This reports app manifest visibility only; it does not claim OEM system selection. */
    fun isSecondaryHomeManifestEntryResolvable(): Boolean {
        val intent = Intent(Intent.ACTION_MAIN)
            .addCategory(Intent.CATEGORY_SECONDARY_HOME)
            .setPackage(appContext.packageName)
        return appContext.packageManager.queryIntentActivities(intent, 0)
            .any { it.activityInfo?.name?.endsWith("ExternalDesktopSecondaryHome") == true }
    }

    private fun statusForSecondaryHomeManifest(): CapabilityStatus =
        if (isSecondaryHomeManifestEntryResolvable()) CapabilityStatus.SUPPORTED
        else CapabilityStatus.UNSUPPORTED

    /**
     * Caller supplies the target display and ActivityManager because launch preflight can only
     * be performed with a concrete display ID. API 26–28 has no public preflight.
     */
    fun canLaunchActivityOnDisplay(displayId: Int): Boolean? {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.O) return false
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.Q) return null
        val activityManager =
            appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
        return activityManager.isActivityStartAllowedOnDisplay(
            appContext,
            displayId,
            Intent(appContext, ExternalDesktopActivity::class.java)
        )
    }
}
