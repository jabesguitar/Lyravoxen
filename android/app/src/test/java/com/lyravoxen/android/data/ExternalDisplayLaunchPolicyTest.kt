package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDisplayLaunchPolicyTest {
    @Test
    fun api25UsesPresentationOnlyAndCannotLaunchAppsToSecondaryDisplay() {
        assertFalse(ExternalDisplayLaunchPolicy.canLaunch(25, true, null))
    }

    @Test
    fun missingSecondaryDisplayFeatureDisablesExternalAppLaunch() {
        assertFalse(ExternalDisplayLaunchPolicy.canLaunch(35, false, true))
    }

    @Test
    fun api26To28CanAttemptLaunchWhenFeatureIsPresent() {
        assertTrue(ExternalDisplayLaunchPolicy.canLaunch(26, true, null))
        assertTrue(ExternalDisplayLaunchPolicy.canLaunch(28, true, null))
    }

    @Test
    fun api29AndNewerRequirePlatformApprovalForTheTargetDisplay() {
        assertFalse(ExternalDisplayLaunchPolicy.canLaunch(29, true, false))
        assertFalse(ExternalDisplayLaunchPolicy.canLaunch(35, true, null))
        assertTrue(ExternalDisplayLaunchPolicy.canLaunch(29, true, true))
    }
}
