package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDesktopSessionStoreTest {
    @Test
    fun closingMatchingActivityClearsActiveDisplayAndFrameLease() {
        val displayId = 41
        try {
            ExternalDesktopSessionStore.markLaunchRequested(displayId)
            ExternalDesktopSessionStore.markActivityOpened(displayId)
            ExternalDesktopSessionStore.setFrameMonitoringActive(true)

            ExternalDesktopSessionStore.markActivityClosed(displayId)

            assertNull(ExternalDesktopSessionStore.activeDisplayId)
            assertFalse(ExternalDesktopSessionStore.frameMonitoringActive)
            assertNull(ExternalDesktopSessionStore.pendingDisplayId)
            assertNull(ExternalDesktopSessionStore.closeRequests.value)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let(ExternalDesktopSessionStore::markActivityClosed)
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
        }
    }

    @Test
    fun closingStaleActivityDoesNotClearNewerDisplaySession() {
        try {
            ExternalDesktopSessionStore.markActivityOpened(41)
            ExternalDesktopSessionStore.setFrameMonitoringActive(true)
            ExternalDesktopSessionStore.markActivityOpened(42)

            ExternalDesktopSessionStore.markActivityClosed(41)

            assertEquals(42, ExternalDesktopSessionStore.activeDisplayId)
            assertTrue(ExternalDesktopSessionStore.frameMonitoringActive)
        } finally {
            ExternalDesktopSessionStore.activeDisplayId?.let(ExternalDesktopSessionStore::markActivityClosed)
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
        }
    }
}
