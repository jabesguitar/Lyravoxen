package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxPeerTrustPolicyTest {
    private val fingerprint = "0123456789abcdef".repeat(4)

    private fun input(
        observed: String = fingerprint,
        expected: String = fingerprint,
        consent: Boolean = true,
        confirmed: Boolean = true,
        mutualTls: Boolean = true,
        tls: String = PhoneBoxPeerTrustPolicy.REQUIRED_TLS_VERSION,
        challengeValid: Boolean = true,
        challengeConsumed: Boolean = false,
        peers: Int = 0
    ) = PhoneBoxPeerTrustInput(
        observed, expected, consent, confirmed, mutualTls, tls,
        challengeValid, challengeConsumed, peers
    )

    @Test fun allowsOnlyConfirmedMatchingFingerprintWithMutualTls13() {
        assertTrue(PhoneBoxPeerTrustPolicy.authorize(input()).trusted)
        assertTrue(PhoneBoxPeerTrustPolicy.authorize(
            input(observed = fingerprint.uppercase(), expected = fingerprint)
        ).trusted)
    }

    @Test fun rejectsMissingConsentOrFingerprintConfirmation() {
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(consent = false)).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(confirmed = false)).trusted)
    }

    @Test fun rejectsInvalidOrMismatchedFingerprints() {
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(observed = "not-a-fingerprint")).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(
            input(expected = "f".repeat(64))
        ).trusted)
    }

    @Test fun rejectsMissingMutualTlsOrOlderProtocol() {
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(mutualTls = false)).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(tls = "TLSv1.2")).trusted)
    }

    @Test fun rejectsExpiredOrReplayedOneTimeChallenge() {
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(challengeValid = false)).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(challengeConsumed = true)).trusted)
    }

    @Test fun allowsAtMostOneActivePeer() {
        assertTrue(PhoneBoxPeerTrustPolicy.authorize(input(peers = 0)).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(peers = 1)).trusted)
        assertFalse(PhoneBoxPeerTrustPolicy.authorize(input(peers = 2)).trusted)
    }
}
