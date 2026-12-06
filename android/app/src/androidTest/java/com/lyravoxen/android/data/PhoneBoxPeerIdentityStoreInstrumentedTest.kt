package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore

@RunWith(AndroidJUnit4::class)
class PhoneBoxPeerIdentityStoreInstrumentedTest {
    @Test fun savesLoadsListsAndRemovesOnlyAfterExplicitConfirmation() {
        val alias = "test.phonebox.peer.store.v1"
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val store = PhoneBoxPeerIdentityStore(context)
        val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(alias)
        val bundle = PhoneBoxPeerIdentityBundle(
            identity.fingerprint,
            identity.certificate.encoded,
            identity.certificate.subjectX500Principal.name
        )
        try {
            assertTrue(store.save(bundle, userConfirmed = true))
            val loaded = store.find(identity.fingerprint)
            assertNotNull(loaded)
            assertEquals(identity.fingerprint, loaded!!.fingerprint)
            assertArrayEquals(identity.certificate.encoded, loaded.certificateDer)
            assertTrue(store.list().any { it.fingerprint == identity.fingerprint })

            assertThrows(IllegalArgumentException::class.java) {
                store.save(bundle, userConfirmed = false)
            }
            assertThrows(IllegalArgumentException::class.java) {
                store.remove(identity.fingerprint, userConfirmed = false)
            }
            assertTrue(store.remove(identity.fingerprint, userConfirmed = true))
            assertNull(store.find(identity.fingerprint))
        } finally {
            runCatching { store.remove(identity.fingerprint, userConfirmed = true) }
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
    }

    @Test fun rejectsMalformedFingerprintBeforePreferenceLookup() {
        val store = PhoneBoxPeerIdentityStore(
            InstrumentationRegistry.getInstrumentation().targetContext
        )
        assertNull(store.find("not-a-fingerprint"))
        assertThrows(IllegalArgumentException::class.java) {
            store.remove("not-a-fingerprint", userConfirmed = true)
        }
    }
}
