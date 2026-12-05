package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class PhoneBoxLocationProbePolicyTest {
    @Test fun distinguishesNoGrantFromTemporarilyUnavailableProvider() {
        assertEquals(PhoneBoxLocationStatus.INTERNAL_ONLY,
            PhoneBoxLocationPolicy.resolve(false, false, false, false))
        assertEquals(PhoneBoxLocationStatus.PERMISSION_REVOKED,
            PhoneBoxLocationPolicy.resolve(true, false, false, false))
        assertEquals(PhoneBoxLocationStatus.TEMPORARILY_UNAVAILABLE,
            PhoneBoxLocationPolicy.resolve(true, true, true, false))
        assertEquals(PhoneBoxLocationStatus.PROVIDER_AVAILABLE,
            PhoneBoxLocationPolicy.resolve(true, true, true, true))
        assertEquals(PhoneBoxLocationStatus.READ_ONLY,
            PhoneBoxLocationPolicy.resolve(true, true, false, true))
    }
}
