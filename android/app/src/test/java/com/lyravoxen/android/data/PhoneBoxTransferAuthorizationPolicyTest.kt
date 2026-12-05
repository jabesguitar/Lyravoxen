package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxTransferAuthorizationPolicyTest {
    private fun request(
        source: PhoneBoxSourceKind = PhoneBoxSourceKind.APP_MANAGED_COPY,
        operation: PhoneBoxTransferOperation = PhoneBoxTransferOperation.COPY,
        consent: Boolean = true,
        authenticated: Boolean = true,
        destination: Boolean = true,
        size: Long = 1024L
    ) = PhoneBoxTransferRequest(source, operation, consent, authenticated, destination, size)

    @Test fun allowsOnlyExplicitAuthenticatedCopyOfManagedCopy() {
        val result = PhoneBoxTransferAuthorizationPolicy.authorize(request())
        assertTrue(result.allowed)
        assertEquals("Cópia autorizada.", result.reason)
    }

    @Test fun rejectsUserOriginalAndProviderReference() {
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(source = PhoneBoxSourceKind.USER_ORIGINAL)
        ).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(source = PhoneBoxSourceKind.PROVIDER_REFERENCE)
        ).allowed)
    }

    @Test fun rejectsMoveAndDeleteEvenWhenOtherGatesPass() {
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(operation = PhoneBoxTransferOperation.MOVE)
        ).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(operation = PhoneBoxTransferOperation.DELETE)
        ).allowed)
    }

    @Test fun requiresConsentAuthenticatedSessionAndDestinationGrant() {
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(request(consent = false)).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(request(authenticated = false)).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(request(destination = false)).allowed)
    }

    @Test fun enforcesTransferSizeBoundaries() {
        assertTrue(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(size = 0L)
        ).allowed)
        assertTrue(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(size = PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES)
        ).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(request(size = -1L)).allowed)
        assertFalse(PhoneBoxTransferAuthorizationPolicy.authorize(
            request(size = PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES + 1L)
        ).allowed)
    }
}
