package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxShareSessionVaultInstrumentedTest {
    @Test fun pairingTokenExpiresAndNonceCannotBeReplayed() {
        val vault = PhoneBoxShareSessionVault()
        val pairing = vault.issue(nowEpochMs = 1_000L, ttlMillis = 30_000L)
        assertTrue(vault.authorize(pairing.token, "nonce-abcdefghijkl", 1_001L))
        assertFalse(vault.authorize(pairing.token, "nonce-abcdefghijkl", 1_002L))
        assertTrue(vault.authorize(pairing.token, "nonce-abcdefghijkl-2", 1_003L))
        assertFalse(vault.authorize(pairing.token, "nonce-abcdefghijkl-3", pairing.expiresAtEpochMs))
        assertFalse(vault.authorize(pairing.token, "nonce-abcdefghijkl-4", pairing.expiresAtEpochMs + 1L))
    }

    @Test fun revokeInvalidatesTokenAndInvalidNonceIsRejected() {
        val vault = PhoneBoxShareSessionVault()
        val pairing = vault.issue(nowEpochMs = 10L)
        assertFalse(vault.authorize(pairing.token, "short", 11L))
        vault.revoke()
        assertFalse(vault.authorize(pairing.token, "nonce-abcdefghijkl", 12L))
    }
}
