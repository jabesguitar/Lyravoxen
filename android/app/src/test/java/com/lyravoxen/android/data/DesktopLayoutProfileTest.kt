package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopLayoutProfileTest {
    @Test
    fun compactForFourByThreePhoneOrMonitorLogicalBounds() {
        assertTrue(DesktopLayoutProfile.isCompact(512f, 384f))
    }

    @Test
    fun compactFor720pAtHigherDisplayDensity() {
        assertTrue(DesktopLayoutProfile.isCompact(853f, 480f))
    }

    @Test
    fun standardForLarge1080pLogicalBounds() {
        assertFalse(DesktopLayoutProfile.isCompact(1920f, 1080f))
    }

    @Test
    fun boundaryUsesStrictLessThan() {
        assertFalse(DesktopLayoutProfile.isCompact(900f, 540f))
        assertTrue(DesktopLayoutProfile.isCompact(899f, 540f))
        assertTrue(DesktopLayoutProfile.isCompact(900f, 539f))
    }
}
