package com.lyravoxen.android.data

import java.security.MessageDigest

data class PhoneBoxPeerTrustInput(
    val observedSha256Fingerprint: String,
    val expectedSha256Fingerprint: String,
    val explicitUserConsent: Boolean,
    val fingerprintConfirmedByUser: Boolean,
    val mutualTlsEstablished: Boolean,
    val negotiatedTlsVersion: String,
    val oneTimeChallengeValid: Boolean,
    val oneTimeChallengeAlreadyConsumed: Boolean,
    val activePeerCount: Int
)

data class PhoneBoxPeerTrustDecision(
    val trusted: Boolean,
    val reason: String
)

/**
 * Fail-closed decision gate for a future authenticated PhoneBox peer session.
 *
 * This class does not perform TLS, certificate validation, pairing, or networking.
 * Its certificate/fingerprint inputs must come from a completed cryptographic
 * handshake performed by a separately audited transport implementation.
 */
object PhoneBoxPeerTrustPolicy {
    const val REQUIRED_TLS_VERSION = "TLSv1.3"
    const val SHA256_FINGERPRINT_HEX_LENGTH = 64
    const val MAX_ACTIVE_PEERS = 1

    fun authorize(input: PhoneBoxPeerTrustInput): PhoneBoxPeerTrustDecision {
        if (!input.explicitUserConsent) return denied("Consentimento explícito ausente.")
        if (!input.fingerprintConfirmedByUser) return denied("Fingerprint do peer não foi confirmado.")
        if (!isValidFingerprint(input.observedSha256Fingerprint) ||
            !isValidFingerprint(input.expectedSha256Fingerprint)
        ) return denied("Fingerprint SHA-256 inválido.")
        if (!fingerprintsMatch(input.observedSha256Fingerprint, input.expectedSha256Fingerprint)) {
            return denied("Fingerprint do peer não corresponde ao dispositivo pareado.")
        }
        if (!input.mutualTlsEstablished) return denied("Autenticação TLS mútua não foi estabelecida.")
        if (input.negotiatedTlsVersion != REQUIRED_TLS_VERSION) {
            return denied("A sessão exige TLS 1.3.")
        }
        if (!input.oneTimeChallengeValid || input.oneTimeChallengeAlreadyConsumed) {
            return denied("Desafio de pareamento inválido, expirado ou já utilizado.")
        }
        if (input.activePeerCount !in 0 until MAX_ACTIVE_PEERS) {
            return denied("PhoneBox permite somente um peer ativo por sessão.")
        }
        return PhoneBoxPeerTrustDecision(true, "Peer confirmado para sessão única.")
    }

    fun isValidFingerprint(value: String): Boolean =
        value.length == SHA256_FINGERPRINT_HEX_LENGTH &&
            value.all { it in '0'..'9' || it.lowercaseChar() in 'a'..'f' }

    private fun fingerprintsMatch(first: String, second: String): Boolean {
        if (!isValidFingerprint(first) || !isValidFingerprint(second)) return false
        return MessageDigest.isEqual(first.hexToBytes(), second.hexToBytes())
    }

    private fun String.hexToBytes(): ByteArray =
        chunked(2).map { it.toInt(16).toByte() }.toByteArray()

    private fun denied(reason: String) = PhoneBoxPeerTrustDecision(false, reason)
}
