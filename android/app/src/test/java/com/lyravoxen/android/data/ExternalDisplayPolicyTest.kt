package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDisplayPolicyTest {
    @Test
    fun selectsFirstUsableDisplayInAndroidPreferenceOrder() {
        val selected = PresentationDisplayPolicy.selectPreferred(
            listOf(
                PresentationDisplayCandidate(displayId = 4, isValid = false, isOn = true),
                PresentationDisplayCandidate(displayId = 7, isValid = true, isOn = false),
                PresentationDisplayCandidate(displayId = 9, isValid = true, isOn = true),
                PresentationDisplayCandidate(displayId = 2, isValid = true, isOn = true)
            )
        )
        assertEquals(9, selected)
    }

    @Test
    fun neverSelectsTheDisplayAlreadyHostingTheActivity() {
        val selected = PresentationDisplayPolicy.selectPreferred(
            listOf(
                PresentationDisplayCandidate(
                    displayId = 3,
                    isValid = true,
                    isOn = true,
                    isHostDisplay = true
                ),
                PresentationDisplayCandidate(displayId = 5, isValid = true, isOn = true)
            )
        )
        assertEquals(5, selected)
    }

    @Test
    fun returnsNullWhenNoPresentationDisplayIsUsable() {
        assertNull(
            PresentationDisplayPolicy.selectPreferred(
                listOf(
                    PresentationDisplayCandidate(displayId = 1, isValid = false, isOn = true),
                    PresentationDisplayCandidate(displayId = 2, isValid = true, isOn = false)
                )
            )
        )
        assertNull(PresentationDisplayPolicy.selectPreferred(emptyList()))
    }

    @Test
    fun recoversWhenPresentationStopsUnexpectedly() {
        assertTrue(PresentationRecoveryPolicy.shouldReopen(started = true, manuallyHidden = false))
    }

    @Test
    fun doesNotReopenWhenHostActivityIsStopped() {
        assertFalse(
            PresentationRecoveryPolicy.shouldReopen(
                started = true,
                manuallyHidden = false,
                hostIsActive = false
            )
        )
    }

    @Test
    fun doesNotReopenAfterManualCloseOrControllerStop() {
        assertFalse(PresentationRecoveryPolicy.shouldReopen(started = true, manuallyHidden = true))
        assertFalse(PresentationRecoveryPolicy.shouldReopen(started = false, manuallyHidden = false))
    }
}


class PresentationConnectionPolicyTest {
    @Test fun keepsPresentationWhenSamePreferredDisplayRemainsLive() {
        assertTrue(PresentationConnectionPolicy.shouldKeep(7, true, true, 7))
    }
    @Test fun replacesPresentationWhenAndroidPrefersAnotherDisplay() {
        assertFalse(PresentationConnectionPolicy.shouldKeep(7, true, true, 9))
    }
    @Test fun dismissesPresentationWhenDisplayIsInvalidOrPoweredOff() {
        assertFalse(PresentationConnectionPolicy.shouldKeep(7, false, true, 7))
        assertFalse(PresentationConnectionPolicy.shouldKeep(7, true, false, 7))
    }
    @Test fun doesNotKeepPresentationWhenCurrentOrPreferredDisplayIsMissing() {
        assertFalse(PresentationConnectionPolicy.shouldKeep(null, true, true, 7))
        assertFalse(PresentationConnectionPolicy.shouldKeep(7, true, true, null))
    }
}




class ExternalDisplaySessionPolicyTest {
    @Test fun requestLaunchIsIdempotentForSamePendingOrActiveDisplay() {
        val pending = ExternalDisplaySessionPolicy.requestLaunch(ExternalDisplaySessionState(), 7)
        assertEquals(pending, ExternalDisplaySessionPolicy.requestLaunch(pending, 7))
        val active = ExternalDisplaySessionPolicy.activityOpened(pending, 7)
        assertEquals(active, ExternalDisplaySessionPolicy.requestLaunch(active, 7))
    }

    @Test fun rejectsInvalidDisplayAndLaunchWhileUserDismissed() {
        assertEquals(ExternalDisplaySessionState(), ExternalDisplaySessionPolicy.requestLaunch(ExternalDisplaySessionState(), -1))
        val dismissed = ExternalDisplaySessionPolicy.userDismiss(ExternalDisplaySessionState())
        assertEquals(dismissed, ExternalDisplaySessionPolicy.requestLaunch(dismissed, 7))
    }

    @Test fun staleCloseForDifferentDisplayCannotClearCurrentSession() {
        val active = ExternalDisplaySessionPolicy.activityOpened(ExternalDisplaySessionState(), 9)
        val stale = ExternalDisplaySessionPolicy.activityClosed(active, 7)
        assertEquals(active, stale)
    }

    @Test fun closeClearsOnlyMatchingDisplayAndKeepsAnotherPendingLaunch() {
        val state = ExternalDisplaySessionState(pendingDisplayId = 11, activeDisplayId = 9, frameMonitoringActive = true)
        val closed = ExternalDisplaySessionPolicy.activityClosed(state, 9)
        assertNull(closed.activeDisplayId)
        assertEquals(11, closed.pendingDisplayId)
        assertFalse(closed.frameMonitoringActive)
    }

    @Test fun onlyActiveDisplayMayChangeFrameMonitoringFlag() {
        val active = ExternalDisplaySessionPolicy.activityOpened(ExternalDisplaySessionState(), 7)
        val enabled = ExternalDisplaySessionPolicy.setFrameMonitoring(active, 7, true)
        assertTrue(enabled.frameMonitoringActive)
        assertEquals(enabled, ExternalDisplaySessionPolicy.setFrameMonitoring(enabled, 8, false))
    }

    @Test fun dismissedStateIsStickyUntilExplicitClear() {
        val dismissed = ExternalDisplaySessionPolicy.userDismiss(ExternalDisplaySessionState(activeDisplayId = 7, frameMonitoringActive = true))
        assertTrue(dismissed.userDismissed)
        assertFalse(dismissed.frameMonitoringActive)
        assertFalse(ExternalDisplaySessionPolicy.requestLaunch(dismissed, 9).pendingDisplayId != null)
        assertFalse(ExternalDisplaySessionPolicy.clearDismissal(dismissed).userDismissed)
    }

    @Test fun aFailedStaleLaunchDoesNotClearANewerPendingDisplay() {
        val first = ExternalDisplaySessionPolicy.requestLaunch(ExternalDisplaySessionState(), 7)
        val second = first.copy(pendingDisplayId = 9)
        assertEquals(second, ExternalDisplaySessionPolicy.launchFailed(second, 7))
        assertNull(ExternalDisplaySessionPolicy.launchFailed(first, 7).pendingDisplayId)
    }

    @Test fun closeRequestDisablesFrameLeaseWithoutPrematurelyReleasingDisplayOwnership() {
        val active = ExternalDisplaySessionPolicy.setFrameMonitoring(
            ExternalDisplaySessionPolicy.activityOpened(ExternalDisplaySessionState(), 21),
            21,
            true
        )
        val requested = ExternalDisplaySessionPolicy.requestClose(active)
        assertEquals(21, requested.activeDisplayId)
        assertNull(requested.pendingDisplayId)
        assertFalse(requested.frameMonitoringActive)
        assertEquals(requested, ExternalDisplaySessionPolicy.requestClose(requested))
    }

    @Test fun staleLaunchFailureCannotClearDifferentPendingDisplay() {
        val state = ExternalDisplaySessionState(pendingDisplayId = 31)
        assertEquals(state, ExternalDisplaySessionPolicy.launchFailed(state, 32))
        assertNull(ExternalDisplaySessionPolicy.launchFailed(state, 31).pendingDisplayId)
    }

    @Test fun explicitDismissalClearAllowsAUserInitiatedLaunchAgain() {
        val dismissed = ExternalDisplaySessionPolicy.userDismiss(ExternalDisplaySessionState())
        assertNull(ExternalDisplaySessionPolicy.requestLaunch(dismissed, 41).pendingDisplayId)

        val cleared = ExternalDisplaySessionPolicy.clearDismissal(dismissed)
        val launched = ExternalDisplaySessionPolicy.requestLaunch(cleared, 41)
        assertEquals(41, launched.pendingDisplayId)
        assertFalse(launched.userDismissed)
    }

    @Test fun duplicateOpenCallbackForSameDisplayIsIdempotent() {
        val opened = ExternalDisplaySessionPolicy.activityOpened(ExternalDisplaySessionState(), 42)
        assertEquals(opened, ExternalDisplaySessionPolicy.activityOpened(opened, 42))
        assertEquals(42, opened.activeDisplayId)
        assertNull(opened.pendingDisplayId)
    }

    @Test fun staleActivityCallbacksCannotCloseOrClearFrameLeaseAfterDisplayIdReuse() {
        val first = ExternalDisplaySessionPolicy.activityOpened(
            ExternalDisplaySessionState(), 73, sessionToken = 1001L
        )
        val firstClosed = ExternalDisplaySessionPolicy.activityClosed(first, 73, sessionToken = 1001L)
        val second = ExternalDisplaySessionPolicy.activityOpened(firstClosed, 73, sessionToken = 1002L)
        val secondWithFrameLease = ExternalDisplaySessionPolicy.setFrameMonitoring(
            second, 73, true, sessionToken = 1002L
        )

        // Legacy tokenless callbacks are also prevented from mutating token-owned sessions.
        val afterTokenlessClose = ExternalDisplaySessionPolicy.activityClosed(secondWithFrameLease, 73)
        val afterTokenlessFrameStop = ExternalDisplaySessionPolicy.setFrameMonitoring(
            afterTokenlessClose, 73, false
        )
        val afterLateClose = ExternalDisplaySessionPolicy.activityClosed(
            afterTokenlessFrameStop, 73, sessionToken = 1001L
        )
        val afterLateFrameStop = ExternalDisplaySessionPolicy.setFrameMonitoring(
            afterLateClose, 73, false, sessionToken = 1001L
        )

        assertEquals(73, afterLateFrameStop.activeDisplayId)
        assertEquals(1002L, afterLateFrameStop.activeSessionToken)
        assertTrue(afterLateFrameStop.frameMonitoringActive)
        assertEquals(secondWithFrameLease, afterLateFrameStop)
    }

}
