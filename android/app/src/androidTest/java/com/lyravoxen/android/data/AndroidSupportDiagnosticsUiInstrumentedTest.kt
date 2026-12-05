package com.lyravoxen.android.data

import android.content.ClipboardManager
import android.content.Context
import androidx.compose.ui.test.assertIsEnabled
import androidx.compose.ui.test.junit4.createAndroidComposeRule
import androidx.compose.ui.test.onAllNodesWithText
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import androidx.compose.ui.test.performScrollTo
import androidx.compose.ui.test.waitUntil
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.MainActivity
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidSupportDiagnosticsUiInstrumentedTest {
    @get:Rule
    val composeRule = createAndroidComposeRule<MainActivity>()

    @Test
    fun helpClipboardActionCopiesOnlyThePrivacySafeReport() {
        composeRule.onNodeWithText("Ajuda").performScrollTo().performClick()
        composeRule.waitUntil(timeoutMillis = 10_000) {
            runCatching {
                composeRule.onNodeWithText("Copiar diagnóstico seguro").assertIsEnabled()
                true
            }.getOrDefault(false)
        }
        composeRule.onNodeWithText("Copiar diagnóstico seguro").performClick()
        composeRule.waitUntil(timeoutMillis = 10_000) {
            val clipboard = composeRule.activity.getSystemService(Context.CLIPBOARD_SERVICE) as ClipboardManager
            val copied = clipboard.primaryClip?.takeIf { it.itemCount > 0 }
                ?.getItemAt(0)?.coerceToText(composeRule.activity)?.toString().orEmpty()
            copied.contains("schemaVersion") && copied.contains("privacy")
        }
        val clipboard = composeRule.activity.getSystemService(Context.CLIPBOARD_SERVICE) as ClipboardManager
        val copied = clipboard.primaryClip?.takeIf { it.itemCount > 0 }
            ?.getItemAt(0)?.coerceToText(composeRule.activity)?.toString().orEmpty()

        assertTrue(copied.contains("schemaVersion"))
        assertFalse(copied.contains("buildId"))
        assertFalse(copied.contains("deviceName"))
        assertFalse(copied.contains("serialNumber"))
        assertFalse(copied.contains("PRIVATE"))
        assertFalse(copied.contains("https://"))
    }
}
