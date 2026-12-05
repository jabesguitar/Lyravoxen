package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopWorkspaceFieldInputPolicyTest {
    @Test fun acceptsTextOnlyForActiveFocusedWorkspaceField() {
        assertTrue(DesktopWorkspaceFieldInputPolicy.accepts(
            DesktopWorkspaceTextField.SONG_TITLE, true, true, "Título"
        ))
        assertFalse(DesktopWorkspaceFieldInputPolicy.accepts(
            DesktopWorkspaceTextField.SONG_TITLE, false, true, "Título"
        ))
        assertFalse(DesktopWorkspaceFieldInputPolicy.accepts(
            DesktopWorkspaceTextField.SONG_TITLE, true, false, "Título"
        ))
    }

    @Test fun enforcesPerFieldCharacterLimitsAtBoundary() {
        DesktopWorkspaceTextField.values().forEach { field ->
            assertTrue(field.name, DesktopWorkspaceFieldInputPolicy.accepts(
                field, true, true, "x".repeat(field.maxCharacters)
            ))
            assertFalse(field.name, DesktopWorkspaceFieldInputPolicy.accepts(
                field, true, true, "x".repeat(field.maxCharacters + 1)
            ))
        }
    }

    @Test fun preservesWhitespaceUnicodeAndMetadataExactly() {
        val original = "  Título com acentuação çãõ —  "
        assertEquals(
            original,
            DesktopWorkspaceFieldInputPolicy.acceptedText(
                DesktopWorkspaceTextField.SONG_TITLE, true, true, original
            )
        )
    }

    @Test fun compositionUsesSameFocusAndLengthGuard() {
        assertTrue(DesktopWorkspaceFieldInputPolicy.acceptsComposition(
            DesktopWorkspaceTextField.LYRIC_BODY, true, true, "compondo..."
        ))
        assertFalse(DesktopWorkspaceFieldInputPolicy.acceptsComposition(
            DesktopWorkspaceTextField.LYRIC_BODY, true, false, "compondo..."
        ))
    }

    @Test fun rejectsTextForEveryDestinationWhenWorkspaceIsInactive() {
        DesktopWorkspaceTextField.values().forEach { field ->
            assertFalse(DesktopWorkspaceFieldInputPolicy.accepts(field, false, true, "texto"))
        }
    }
}
