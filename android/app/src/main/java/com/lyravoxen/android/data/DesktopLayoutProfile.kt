package com.lyravoxen.android.data

/**
 * Logical display profile. All values are dp, so the policy is density-aware.
 * It intentionally uses only pure Kotlin and remains compatible with minSdk 23.
 */
enum class DesktopLayoutTier {
    COMPACT,
    EXPANDED,
    LARGE
}

/** Shared responsive policy for the phone window and Lyravoxen external Presentation. */
object DesktopLayoutProfile {
    fun tier(widthDp: Float, heightDp: Float): DesktopLayoutTier {
        if (!widthDp.isFinite() || !heightDp.isFinite() || widthDp <= 0f || heightDp <= 0f) {
            return DesktopLayoutTier.COMPACT
        }
        if (widthDp < 900f || heightDp < 540f) return DesktopLayoutTier.COMPACT
        return if (widthDp >= 1200f) DesktopLayoutTier.LARGE else DesktopLayoutTier.EXPANDED
    }

    fun isCompact(widthDp: Float, heightDp: Float): Boolean =
        tier(widthDp, heightDp) == DesktopLayoutTier.COMPACT

    fun navigationRailWidthDp(widthDp: Float, heightDp: Float): Float = when (tier(widthDp, heightDp)) {
        DesktopLayoutTier.COMPACT -> 0f
        DesktopLayoutTier.EXPANDED -> 208f
        DesktopLayoutTier.LARGE -> 232f
    }

    fun contentGutterDp(widthDp: Float, heightDp: Float): Float = when (tier(widthDp, heightDp)) {
        DesktopLayoutTier.COMPACT -> 8f
        DesktopLayoutTier.EXPANDED -> 12f
        DesktopLayoutTier.LARGE -> 20f
    }

    fun maxContentWidthDp(widthDp: Float): Float =
        if (!widthDp.isFinite() || widthDp <= 0f) 0f else widthDp.coerceAtMost(1800f)
}
