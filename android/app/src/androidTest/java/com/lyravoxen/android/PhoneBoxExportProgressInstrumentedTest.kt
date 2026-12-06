package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.onNodeWithText
import androidx.compose.ui.test.performClick
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test

class PhoneBoxExportProgressInstrumentedTest {
    @get:Rule
    val compose = createComposeRule()

    @Test
    fun exportProgressShowsFilenameBytesAndCancellationAction() {
        var cancelCalls = 0
        compose.setContent {
            MaterialTheme {
                PhoneBoxExportProgressPanel(
                    fileName = "louvor.mp3",
                    copiedBytes = 50L,
                    totalBytes = 100L,
                    isCopying = true,
                    onCancel = { cancelCalls++ }
                )
            }
        }

        compose.onNodeWithText("Exportando: louvor.mp3").assertIsDisplayed()
        compose.onNodeWithText("50% • 50 / 100 bytes").assertIsDisplayed()
        compose.onNodeWithTag("phonebox-export-progress-bar").assertIsDisplayed()
        compose.onNodeWithTag("phonebox-export-cancel").performClick()
        compose.runOnIdle { assertEquals(1, cancelCalls) }
    }

    @Test
    fun exportProgressClampsInvalidByteCountsToSafeRange() {
        compose.setContent {
            MaterialTheme {
                PhoneBoxExportProgressPanel(
                    fileName = "arquivo.bin",
                    copiedBytes = 150L,
                    totalBytes = 100L,
                    isCopying = false,
                    onCancel = {}
                )
            }
        }
        compose.onNodeWithText("100% • 100 / 100 bytes").assertIsDisplayed()
    }
    @Test
    fun exportProgressIdentifiesIntegrityPreflightBeforeCopyStarts() {
        compose.setContent {
            MaterialTheme {
                PhoneBoxExportProgressPanel(
                    fileName = "grande.mp3",
                    copiedBytes = 0L,
                    totalBytes = 8_000_000L,
                    isCopying = false,
                    onCancel = {}
                )
            }
        }
        compose.onNodeWithText("Verificando integridade: grande.mp3").assertIsDisplayed()
        compose.onNodeWithText("0% • 0 / 8000000 bytes").assertIsDisplayed()
    }

}
