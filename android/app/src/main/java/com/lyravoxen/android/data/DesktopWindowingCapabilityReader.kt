package com.lyravoxen.android.data

import android.app.Activity
import android.content.pm.ActivityInfo
import android.content.pm.PackageManager
import android.os.Build
import android.view.Display

data class DesktopWindowingCapabilitySnapshot(
    val apiLevel: Int,
    val displayId: Int,
    val isExternalDisplay: Boolean,
    val multiWindowAvailable: Boolean,
    val isInMultiWindowMode: Boolean,
    val isInPictureInPictureMode: Boolean,
    val activityResizable: Boolean,
    val pictureInPictureFeatureAvailable: Boolean,
    val summary: String
)

object DesktopWindowingCapabilityPolicy {
    fun summary(
        apiLevel: Int,
        isExternalDisplay: Boolean,
        multiWindowAvailable: Boolean,
        isInMultiWindowMode: Boolean,
        isInPictureInPictureMode: Boolean,
        activityResizable: Boolean,
        pictureInPictureFeatureAvailable: Boolean
    ): String = when {
        apiLevel < Build.VERSION_CODES.N -> "Janela: Android sem multi-janela pública"
        isInPictureInPictureMode -> "Janela: Picture-in-Picture ativo (controle do Android)"
        isInMultiWindowMode -> "Janela: multi-janela ativa (controle do Android)"
        isExternalDisplay && !activityResizable -> "Tela externa: Activity não redimensionável; sem janela livre garantida"
        isExternalDisplay -> "Tela externa: Activity em tela própria; janela livre depende do OEM"
        !activityResizable -> "Janela: Activity não redimensionável"
        pictureInPictureFeatureAvailable -> "Janela: multi-janela do sistema disponível; PiP depende de suporte/configuração"
        else -> "Janela: gerenciamento de tamanho e foco pertence ao Android"
    }
}

/** Reads public Activity/PackageManager state; never claims freeform windowing is supported. */
object DesktopWindowingCapabilityReader {
    fun read(activity: Activity, displayId: Int): DesktopWindowingCapabilitySnapshot {
        val api = Build.VERSION.SDK_INT
        val info = runCatching {
            if (api >= Build.VERSION_CODES.TIRAMISU) {
                activity.packageManager.getActivityInfo(
                    activity.componentName,
                    PackageManager.ComponentInfoFlags.of(0)
                )
            } else {
                @Suppress("DEPRECATION")
                activity.packageManager.getActivityInfo(activity.componentName, 0)
            }
        }.getOrNull()
        val resizable = info?.resizeMode?.let {
            it == ActivityInfo.RESIZE_MODE_RESIZEABLE ||
                (Build.VERSION.SDK_INT >= Build.VERSION_CODES.N &&
                    it == ActivityInfo.RESIZE_MODE_RESIZEABLE_VIA_SDK_VERSION)
        } ?: false
        val multiWindow = api >= Build.VERSION_CODES.N
        val inMultiWindow = multiWindow && activity.isInMultiWindowMode
        val inPip = multiWindow && activity.isInPictureInPictureMode
        val pipFeature = activity.packageManager.hasSystemFeature(PackageManager.FEATURE_PICTURE_IN_PICTURE)
        val external = displayId != Display.DEFAULT_DISPLAY && displayId != Display.INVALID_DISPLAY
        val summary = DesktopWindowingCapabilityPolicy.summary(
            api, external, multiWindow, inMultiWindow, inPip, resizable, pipFeature
        )
        return DesktopWindowingCapabilitySnapshot(
            api, displayId, external, multiWindow, inMultiWindow, inPip,
            resizable, pipFeature, summary
        )
    }
}
