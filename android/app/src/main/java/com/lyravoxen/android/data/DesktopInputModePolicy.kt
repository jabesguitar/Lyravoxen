package com.lyravoxen.android.data

import android.content.Context

enum class DesktopInputMode(val label: String) {
    AUTO("AUTO"),
    PHYSICAL("FÍSICO"),
    PHONE("CELULAR"),
    MIXED("MISTO")
}

data class DesktopInputResolution(
    val usePhysicalKeyboard: Boolean,
    val usePhoneKeyboard: Boolean,
    val usePhysicalPointer: Boolean,
    val usePhoneTouchpad: Boolean
)

/** Resolves source preference without claiming to inject input into other Android applications. */
object DesktopInputModePolicy {
    fun resolve(
        mode: DesktopInputMode,
        hasPhysicalKeyboard: Boolean,
        hasPhysicalPointer: Boolean,
        phoneControllerActive: Boolean
    ): DesktopInputResolution = when (mode) {
        DesktopInputMode.AUTO -> DesktopInputResolution(
            usePhysicalKeyboard = hasPhysicalKeyboard,
            usePhoneKeyboard = !hasPhysicalKeyboard && phoneControllerActive,
            usePhysicalPointer = hasPhysicalPointer,
            usePhoneTouchpad = !hasPhysicalPointer && phoneControllerActive
        )
        DesktopInputMode.PHYSICAL -> DesktopInputResolution(
            hasPhysicalKeyboard, false, hasPhysicalPointer, false
        )
        DesktopInputMode.PHONE -> DesktopInputResolution(
            false, phoneControllerActive, false, phoneControllerActive
        )
        DesktopInputMode.MIXED -> DesktopInputResolution(
            hasPhysicalKeyboard, phoneControllerActive, hasPhysicalPointer, phoneControllerActive
        )
    }

    fun parse(value: String?): DesktopInputMode =
        DesktopInputMode.values().firstOrNull { it.name == value } ?: DesktopInputMode.AUTO
}

object TouchpadGesturePolicy {
    enum class Action { NEXT_SECTION, PREVIOUS_SECTION, NEXT_BLOCK, PREVIOUS_BLOCK, NONE }
    const val DEFAULT_THRESHOLD_DP = 48f

    fun resolve(deltaX: Float, deltaY: Float, thresholdDp: Float = DEFAULT_THRESHOLD_DP): Action {
        require(thresholdDp > 0f)
        val x = kotlin.math.abs(deltaX)
        val y = kotlin.math.abs(deltaY)
        if (maxOf(x, y) < thresholdDp) return Action.NONE
        return if (x >= y) {
            if (deltaX < 0f) Action.NEXT_SECTION else Action.PREVIOUS_SECTION
        } else {
            if (deltaY < 0f) Action.NEXT_BLOCK else Action.PREVIOUS_BLOCK
        }
    }
}

class DesktopInputModeStore(context: Context) {
    private val preferences = context.applicationContext.getSharedPreferences(
        "desktop_input_mode", Context.MODE_PRIVATE
    )

    fun read(): DesktopInputMode = DesktopInputModePolicy.parse(preferences.getString(KEY_MODE, null))

    fun write(mode: DesktopInputMode) {
        preferences.edit().putString(KEY_MODE, mode.name).apply()
    }

    private companion object {
        const val KEY_MODE = "selected_mode"
    }
}
