package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onAllNodesWithText
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextInput
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import com.lyravoxen.android.data.PhoneBoxAndroidKeyStoreIdentityProvider
import com.lyravoxen.android.data.PhoneBoxPeerIdentityBundleCodec
import com.lyravoxen.android.data.PhoneBoxPeerIdentityStore
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore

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
                    PhoneBoxPeerPairingPanel(
                        fg = Color.White,
                        surface = Color.DarkGray
                    )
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
            compose.waitUntil(5_000) { store.find(fingerprint) != null }
            assertNotNull(store.find(fingerprint))

            compose.onNodeWithTag("phonebox-request-remove-peer").performClick()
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
