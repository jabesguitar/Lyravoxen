package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import android.security.keystore.KeyInfo
import android.security.keystore.KeyProperties
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore
import java.security.KeyFactory
import java.security.Signature
import java.security.PrivateKey
import java.security.cert.CertificateException

@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreIdentityInstrumentedTest {
    private val alias = "test.phonebox.identity.v2"

    @Test fun identityIsGeneratedReusedAndPrivateKeyIsNotExportable() {
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider()
            val first = provider.loadOrCreateIdentity(alias)
            val second = provider.loadOrCreateIdentity(alias)

            assertEquals(alias, first.alias)
            assertEquals(first.fingerprint, second.fingerprint)
            assertEquals(first.certificate.encoded.toList(), second.certificate.encoded.toList())

            val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
            val privateKey = keyStore.getKey(alias, null) as? PrivateKey
                ?: error("AndroidKeyStore did not return a private key")
            assertNull("AndroidKeyStore private key must remain non-exportable", privateKey.encoded)

            val keyInfo = KeyFactory.getInstance(KeyProperties.KEY_ALGORITHM_EC, "AndroidKeyStore")
                .getKeySpec(privateKey, KeyInfo::class.java)
            assertTrue("TLS key must authorize raw ECDSA digest signing", KeyProperties.DIGEST_NONE in keyInfo.digests)
            assertTrue("TLS key must authorize SHA-256", KeyProperties.DIGEST_SHA256 in keyInfo.digests)

            val digest = ByteArray(32) { (it + 1).toByte() }
            val signer = Signature.getInstance("NONEwithECDSA").apply {
                initSign(privateKey)
                update(digest)
            }
            val signedDigest = signer.sign()
            val verifier = Signature.getInstance("NONEwithECDSA").apply {
                initVerify(first.certificate.publicKey)
                update(digest)
            }
            assertTrue("AndroidKeyStore must complete raw ECDSA signing used by TLS", verifier.verify(signedDigest))

            val factory = provider.createPinnedSocketFactory(alias, first.fingerprint)
            assertNotNull(factory)
        } finally {
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
    }

    @Test fun pinnedTrustManagerAcceptsExactCertificateAndRejectsWrongPin() {
        try {
            val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(alias)
            PhoneBoxPinnedTrustManager(identity.fingerprint)
                .checkServerTrusted(arrayOf(identity.certificate), "EC")

            val wrong = PhoneBoxPinnedTrustManager("0".repeat(64))
            try {
                wrong.checkServerTrusted(arrayOf(identity.certificate), "EC")
                fail("Expected peer pin rejection")
            } catch (_: CertificateException) {
                assertTrue(true)
            }
        } finally {
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
    }

    @Test fun rejectsMalformedAliasAndMissingPeerPinBeforeBuildingTlsFactory() {
        val provider = PhoneBoxAndroidKeyStoreIdentityProvider()
        try {
            provider.loadOrCreateIdentity("../bad")
            fail("Expected alias validation")
        } catch (_: IllegalArgumentException) {
            assertTrue(true)
        }

        val identity = provider.loadOrCreateIdentity(alias)
        try {
            provider.createPinnedSocketFactory(alias, null)
            fail("Expected missing pin rejection")
        } catch (_: IllegalArgumentException) {
            assertTrue(true)
        } finally {
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
        assertNotNull(identity.fingerprint)
    }

    @Test fun serverTrustManagerAdvertisesOnlyThePinnedClientCertificateIssuer() {
        val clientAlias = "test.phonebox.client.issuer"
        val otherAlias = "test.phonebox.client.other"
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider()
            val client = provider.loadOrCreateIdentity(clientAlias)
            val other = provider.loadOrCreateIdentity(otherAlias)
            val trust = PhoneBoxPinnedClientTrustManager(client.fingerprint, client.certificate)
            val issuers = trust.acceptedIssuers
            assertEquals(1, issuers.size)
            assertEquals(client.certificate.subjectX500Principal, issuers.single().subjectX500Principal)
            assertTrue(PhoneBoxTlsPolicy.matchesFingerprint(issuers.single().encoded, client.fingerprint))
            try {
                PhoneBoxPinnedClientTrustManager(other.fingerprint, client.certificate)
                fail("Expected a client certificate/pin mismatch to be rejected")
            } catch (_: IllegalArgumentException) {
                assertTrue(true)
            }
        } finally {
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(clientAlias)) deleteEntry(clientAlias)
                if (containsAlias(otherAlias)) deleteEntry(otherAlias)
            }
        }
    }

}
