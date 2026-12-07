package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.assertCountEquals
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.assertIsEnabled
import androidx.compose.ui.test.assertIsNotEnabled
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onAllNodesWithText
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextReplacement
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import com.lyravoxen.android.data.PhoneBoxAndroidKeyStoreIdentityProvider
import com.lyravoxen.android.data.PhoneBoxPeerIdentityBundle
import com.lyravoxen.android.data.PhoneBoxPeerIdentityStore
import com.lyravoxen.android.data.PhoneBoxInternalStorageCatalog
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore
import java.io.File

@RunWith(AndroidJUnit4::class)
class PhoneBoxTransferPanelInstrumentedTest {
    @get:Rule
    val compose = createComposeRule()

    @Test
    fun panelStartupCleansOnlyPhoneBoxPartialFilesAndPreservesFinalAndUnrelatedHiddenFiles() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val root = PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
        assertTrue(root.exists() || root.mkdirs())
        val abandoned = File(root, ".startup-song.mp3.tx_startup.partial").apply { writeBytes(byteArrayOf(1)) }
        val finalFile = File(root, "keep-final.bin").apply { writeBytes(byteArrayOf(2)) }
        val unrelatedHidden = File(root, ".keep-note").apply { writeBytes(byteArrayOf(3)) }
        try {
            compose.setContent {
                MaterialTheme {
                    PhoneBoxTransferPanel(
                        fg = Color.White,
                        surface = Color.DarkGray,
                        receiveQuotaOverrideBytes = 1024L * 1024L
                    )
                }
            }
            compose.waitUntil(10_000) {
                runCatching {
                    compose.onNodeWithTag("phonebox-transfer-panel").assertIsDisplayed()
                    true
                }.getOrDefault(false)
            }
            compose.waitUntil(10_000) { !abandoned.exists() }
            assertFalse(abandoned.exists())
            assertTrue(finalFile.exists())
            assertTrue(unrelatedHidden.exists())
        } finally {
            abandoned.delete()
            finalFile.delete()
            unrelatedHidden.delete()
        }
    }

    @Test
    fun sendAndReceiveStayDisabledWithoutAConfirmedPairedPeer() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val store = PhoneBoxPeerIdentityStore(context)
        store.list().forEach { store.remove(it.fingerprint, userConfirmed = true) }

        compose.setContent {
            MaterialTheme {
                PhoneBoxTransferPanel(
                    fg = Color.White,
                    surface = Color.DarkGray,
                    receiveQuotaOverrideBytes = 1024L * 1024L
                )
            }
        }

        compose.waitUntil(10_000) {
            runCatching {
                compose.onNodeWithTag("phonebox-transfer-panel").assertIsDisplayed()
                true
            }.getOrDefault(false)
        }
        compose.onNodeWithTag("phonebox-transfer-send").assertIsNotEnabled()
        compose.onNodeWithTag("phonebox-transfer-receive").assertIsNotEnabled()
        compose.onNodeWithText("Nenhum dispositivo confirmado").assertIsDisplayed()
    }

    @Test
    fun receiveListenerDoesNotStartUntilTheUserAcceptsTheConfirmationDialog() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val store = PhoneBoxPeerIdentityStore(context)
        val alias = "test.phonebox.transfer.ui.peer"
        val identity = PhoneBoxAndroidKeyStoreIdentityProvider().loadOrCreateIdentity(alias)
        val bundle = PhoneBoxPeerIdentityBundle(
            identity.fingerprint,
            identity.certificate.encoded,
            identity.certificate.subjectX500Principal.name
        )
        store.list().forEach { store.remove(it.fingerprint, userConfirmed = true) }
        assertTrue(store.save(bundle, userConfirmed = true))

        try {
            compose.setContent {
                MaterialTheme {
                    PhoneBoxTransferPanel(
                        fg = Color.White,
                        surface = Color.DarkGray,
                        receiveQuotaOverrideBytes = 1024L * 1024L
                    )
                }
            }

            compose.waitUntil(10_000) {
                runCatching {
                    compose.onNodeWithTag("phonebox-transfer-receive").assertIsEnabled()
                    true
                }.getOrDefault(false)
            }
            compose.onNodeWithTag("phonebox-transfer-local-ip")
                .performTextReplacement("192.168.1.20")
            compose.onNodeWithTag("phonebox-transfer-receive").performClick()
            compose.onNodeWithText("Confirmar recebimento").assertIsDisplayed()

            // The listener is created only by the dialog's confirm action, never by opening it.
            compose.onNodeWithTag("phonebox-transfer-cancel-receive-confirmation").performClick()
            compose.onAllNodesWithText("Confirmar recebimento").assertCountEquals(0)
            compose.onAllNodesWithText("Aguardando conexão do dispositivo pareado…").assertCountEquals(0)
        } finally {
            runCatching { store.remove(identity.fingerprint, userConfirmed = true) }
            KeyStore.getInstance("AndroidKeyStore").apply {
                load(null)
                if (containsAlias(alias)) deleteEntry(alias)
            }
        }
    }
}
