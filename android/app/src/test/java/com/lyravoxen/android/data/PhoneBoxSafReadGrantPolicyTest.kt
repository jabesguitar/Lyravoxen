package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxSafReadGrantPolicyTest {
    @Test fun reportsPersistentGrantOnlyAfterProviderAcceptsIt() {
        var attempted = false
        val retained = PhoneBoxSafReadGrantPolicy.retainReadPermission {
            attempted = true
        }
        assertTrue(attempted)
        assertTrue(retained)
    }

    @Test fun reportsProviderSecurityRejectionWithoutFailingCurrentSelection() {
        assertFalse(
            PhoneBoxSafReadGrantPolicy.retainReadPermission {
                throw SecurityException("persistable grant not offered")
            }
        )
    }

    @Test fun reportsUnsupportedProviderWithoutClaimingPersistence() {
        assertFalse(
            PhoneBoxSafReadGrantPolicy.retainReadPermission {
                throw UnsupportedOperationException("provider does not persist grants")
            }
        )
    }
}
