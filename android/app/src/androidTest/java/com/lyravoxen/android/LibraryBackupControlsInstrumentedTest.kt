package com.lyravoxen.android

import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.test.assertIsDisplayed
import androidx.compose.ui.test.junit4.createComposeRule
import androidx.compose.ui.test.onNodeWithTag
import androidx.compose.ui.test.performClick
import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertEquals
import org.junit.Rule
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LibraryBackupControlsInstrumentedTest {
    @get:Rule
    val composeRule = createComposeRule()

    @Test
    fun exportAndImportButtonsDispatchTheirActions() {
        var exports = 0
        var imports = 0
        composeRule.setContent {
            MaterialTheme {
                LibraryBackupControls(
                    fg = Color.Black,
                    surface = Color.White,
                    accent = Color.Blue,
                    backupStatus = "Backup pronto",
                    onExportBackup = { exports++ },
                    onImportBackup = { imports++ }
                )
            }
        }

        composeRule.onNodeWithTag("library-backup-export").assertIsDisplayed().performClick()
        composeRule.onNodeWithTag("library-backup-import").assertIsDisplayed().performClick()
        composeRule.runOnIdle {
            assertEquals(1, exports)
            assertEquals(1, imports)
        }
    }
}
