package com.lyravoxen.android.data

import android.security.keystore.KeyStoreException
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore
import java.security.cert.CertificateException

@RunWith(AndroidJUnit4::class)
class PhoneBoxAndroidKeyStoreIdentityInstrumentedTest {
    private val alias = "test.phonebox.identity.v1"

    @Test fun identityIsGeneratedReusedAndPrivateKeyIsNotExportable() {
        try {
            val provider = PhoneBoxAndroidKeyStoreIdentityProvider()
            val first = provider.loadOrCreateIdentity(alias)
            val second = provider.loadOrCreateIdentity(alias)

            assertEquals(alias, first.alias)
            assertEquals(first.fingerprint, second.fingerprint)
            assertEquals(first.certificate.encoded.toList(), second.certificate.encoded.toList())

            val keyStore = KeyStore.getInstance("AndroidKeyStore").apply { load(null) }
            val privateKey = keyStore.getKey(alias, null)
            assertNotNull(privateKey)
            assertNull("AndroidKeyStore private key must remain non-exportable", privateKey.encoded)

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
}
