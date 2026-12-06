package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class PhoneBoxLocationPolicyTest {
    @Test fun noSelectedTreeKeepsInternalOnlyMode() {
        assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY, PhoneBoxLocationPolicy.resolve(false, false, false))
    }

    @Test fun persistedReadWriteGrantMakesProviderAvailable() {
        assertEquals(PhoneBoxLocationStatus.PROVIDER_AVAILABLE, PhoneBoxLocationPolicy.resolve(true, true, true))
    }

    @Test fun readOnlyGrantRemainsUsableButClearlyReadOnly() {
        assertEquals(PhoneBoxLocationStatus.READ_ONLY, PhoneBoxLocationPolicy.resolve(true, true, false))
    }

    @Test fun missingReadGrantIsPermissionRevoked() {
        assertEquals(PhoneBoxLocationStatus.PERMISSION_REVOKED, PhoneBoxLocationPolicy.resolve(true, false, false))
    }
}
