package com.lyravoxen.android.data

/**
 * Chooses a compact desktop composition from logical display dimensions.
 * Values are dp, not physical pixels, so density changes are accounted for.
 */
object DesktopLayoutProfile {
    fun isCompact(widthDp: Float, heightDp: Float): Boolean =
        widthDp < 900f || heightDp < 540f
}
