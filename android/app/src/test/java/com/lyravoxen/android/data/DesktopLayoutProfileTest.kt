package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopLayoutProfileTest {
    @Test
    fun commonDesktopAspectRatiosUseExpectedTier() {
        assertEquals(DesktopLayoutTier.EXPANDED, DesktopLayoutProfile.tier(1024f, 768f))
        assertEquals(DesktopLayoutTier.LARGE, DesktopLayoutProfile.tier(1280f, 720f))
        assertEquals(DesktopLayoutTier.LARGE, DesktopLayoutProfile.tier(1920f, 1080f))
    }

    @Test
    fun constrainedLogicalDisplaysUseCompactLayout() {
        assertTrue(DesktopLayoutProfile.isCompact(853f, 480f))
        assertTrue(DesktopLayoutProfile.isCompact(800f, 600f))
        assertTrue(DesktopLayoutProfile.isCompact(1280f, 500f))
        assertTrue(DesktopLayoutProfile.isCompact(768f, 1024f))
    }

    @Test
    fun ultrawideDisplaysUseLargeTierAndBoundContent() {
        assertEquals(DesktopLayoutTier.LARGE, DesktopLayoutProfile.tier(2560f, 1080f))
        assertEquals(DesktopLayoutTier.LARGE, DesktopLayoutProfile.tier(3440f, 1440f))
        assertEquals(1800f, DesktopLayoutProfile.maxContentWidthDp(2560f), 0f)
    }

    @Test
    fun exactExpandedThresholdIsNotCompact() {
        assertEquals(DesktopLayoutTier.EXPANDED, DesktopLayoutProfile.tier(900f, 540f))
        assertFalse(DesktopLayoutProfile.isCompact(900f, 540f))
    }

    @Test
    fun invalidMetricsFallBackToCompact() {
        assertEquals(DesktopLayoutTier.COMPACT, DesktopLayoutProfile.tier(0f, 720f))
        assertEquals(DesktopLayoutTier.COMPACT, DesktopLayoutProfile.tier(Float.NaN, 720f))
        assertEquals(DesktopLayoutTier.COMPACT, DesktopLayoutProfile.tier(1200f, Float.POSITIVE_INFINITY))
    }

    @Test
    fun railAndGutterRecommendationsMatchEachTier() {
        assertEquals(0f, DesktopLayoutProfile.navigationRailWidthDp(853f, 480f), 0f)
        assertEquals(208f, DesktopLayoutProfile.navigationRailWidthDp(1024f, 768f), 0f)
        assertEquals(232f, DesktopLayoutProfile.navigationRailWidthDp(1280f, 720f), 0f)
        assertEquals(8f, DesktopLayoutProfile.contentGutterDp(853f, 480f), 0f)
        assertEquals(12f, DesktopLayoutProfile.contentGutterDp(1024f, 768f), 0f)
        assertEquals(20f, DesktopLayoutProfile.contentGutterDp(1280f, 720f), 0f)
    }
}
