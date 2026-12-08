package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.compose.material3.MaterialTheme
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.assertExists
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextInput
import androidx.compose.ui.test.performScrollTo
import com.lyravoxen.android.PhoneBoxPeerPairingPanel
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.*
import org.junit.Test
import org.junit.Rule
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


@RunWith(AndroidJUnit4::class)
class PhoneBoxPeerPairingPanelInstrumentedTest {
    @get:Rule
    val compose = createComposeRule()

    @Test
    fun peerIsNotPersistedUntilFingerprintConfirmationAndRemovalAlsoRequiresConfirmation() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val alias = "test.phonebox.pairing.ui.peer"
        val store = PhoneBoxPeerIdentityStore(context)
        val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(alias)
        val fingerprint = identity.fingerprint
        val bundle = PhoneBoxPeerIdentityBundleCodec.encode(identity.certificate.encoded)

        try {
            store.remove(fingerprint, userConfirmed = true)
            compose.setContent {
                MaterialTheme {
                    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
                        PhoneBoxPeerPairingPanel(fg = Color.White, surface = Color.DarkGray)
                    }
                }
            }

            compose.waitUntil(10_000) {
                runCatching {
                    compose.onNodeWithTag("phonebox-copy-own-bundle").assertIsDisplayed()
                    true
                }.getOrDefault(false)
            }

            compose.onNodeWithTag("phonebox-peer-bundle-input").performTextInput(bundle)
            compose.onNodeWithTag("phonebox-validate-peer-bundle").performClick()
            compose.onNodeWithText("Confirmar dispositivo").assertIsDisplayed()
            assertNull("Peer must not persist before confirmation", store.find(fingerprint))

            compose.onNodeWithTag("phonebox-confirm-peer").performClick()
            compose.waitUntil(5_000) {
                store.find(fingerprint) != null &&
                    runCatching {
                        compose.onNodeWithTag("phonebox-request-remove-peer", useUnmergedTree = true).assertExists()
                        true
                    }.getOrDefault(false)
            }
            assertNotNull(store.find(fingerprint))

            compose.onNodeWithTag("phonebox-request-remove-peer", useUnmergedTree = true)
                .performScrollTo()
                .assertIsDisplayed()
                .performClick()
            compose.onNodeWithText("Remover dispositivo pareado?").assertIsDisplayed()
            assertNotNull("Peer must remain until removal is confirmed", store.find(fingerprint))

            compose.onNodeWithTag("phonebox-confirm-remove-peer").performClick()
            compose.waitUntil(5_000) { store.find(fingerprint) == null }
            assertNull(store.find(fingerprint))
        } finally {
            runCatching { store.remove(fingerprint, userConfirmed = true) }
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
    }
}
