package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopLayoutProfileTest {
    @Test
    fun commonDesktopAspectRatiosUseExpandedLayout() {
        // Logical dp examples for 4:3, 16:9 720p and 16:9 1080p workspaces.
        assertFalse(DesktopLayoutProfile.isCompact(1024f, 768f))
        assertFalse(DesktopLayoutProfile.isCompact(1280f, 720f))
        assertFalse(DesktopLayoutProfile.isCompact(1920f, 1080f))
    }

    @Test
    fun constrainedLogicalDisplaysUseCompactLayout() {
        // High-density 720p displays can expose fewer than 900x540 logical dp.
        assertTrue(DesktopLayoutProfile.isCompact(853f, 480f))
        assertTrue(DesktopLayoutProfile.isCompact(800f, 600f))
        assertTrue(DesktopLayoutProfile.isCompact(1280f, 500f))
        assertTrue(DesktopLayoutProfile.isCompact(768f, 1024f))
    }

    @Test
    fun ultrawideDisplaysKeepExpandedLayout() {
        assertFalse(DesktopLayoutProfile.isCompact(2560f, 1080f))
        assertFalse(DesktopLayoutProfile.isCompact(3440f, 1440f))
    }

    @Test
    fun exactExpandedThresholdIsNotCompact() {
        assertFalse(DesktopLayoutProfile.isCompact(900f, 540f))
    }
}
