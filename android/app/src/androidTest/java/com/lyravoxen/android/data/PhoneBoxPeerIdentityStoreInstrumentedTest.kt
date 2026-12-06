package com.lyravoxen.android.data

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performTextInput
import androidx.compose.ui.test.performTextClearance
import com.lyravoxen.android.PhoneBoxInternalFilesPanel
import org.junit.Rule

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.*
import org.junit.Test
import org.junit.runner.RunWith
import java.security.KeyStore
import java.io.File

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
class PhoneBoxInternalFilesPanelInstrumentedTest {
    @get:Rule
    val compose = createComposeRule()

    @Test
    fun internalFileCanBeRenamedAndDeletedOnlyAfterExplicitConfirmation() {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val root = PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
        assertTrue(root.exists() || root.mkdirs())
        val originalName = "phonebox-ui-regression.mp3"
        val renamedName = "phonebox-ui-regression-renamed.mp3"
        val original = File(root, originalName)
        val renamed = File(root, renamedName)
        original.delete()
        renamed.delete()
        original.writeBytes(byteArrayOf(1, 2, 3, 4))

        try {
            compose.setContent {
                MaterialTheme {
                    PhoneBoxInternalFilesPanel(fg = Color.White, surface = Color.DarkGray)
                }
            }
            compose.waitUntil(10_000) {
                runCatching {
                    compose.onNodeWithTag("phonebox-internal-file-" + originalName).assertIsDisplayed()
                    true
                }.getOrDefault(false)
            }

            compose.onNodeWithTag("phonebox-internal-rename-" + originalName).performClick()
            compose.onNodeWithText("Renomear arquivo").assertIsDisplayed()
            compose.onNodeWithTag("phonebox-internal-rename-input").performTextClearance()
            compose.onNodeWithTag("phonebox-internal-rename-input").performTextInput(renamedName)
            compose.onNodeWithTag("phonebox-internal-confirm-rename").performClick()
            compose.waitUntil(5_000) { renamed.isFile && !original.exists() }
            compose.onNodeWithTag("phonebox-internal-file-" + renamedName).assertIsDisplayed()

            compose.onNodeWithTag("phonebox-internal-delete-" + renamedName).performClick()
            compose.onNodeWithText("Excluir cópia do PhoneBox?").assertIsDisplayed()
            assertTrue("File must remain until delete confirmation", renamed.exists())
            compose.onNodeWithTag("phonebox-internal-confirm-delete").performClick()
            compose.waitUntil(5_000) { !renamed.exists() }
            assertFalse(renamed.exists())
        } finally {
            original.delete()
            renamed.delete()
        }
    }
}
