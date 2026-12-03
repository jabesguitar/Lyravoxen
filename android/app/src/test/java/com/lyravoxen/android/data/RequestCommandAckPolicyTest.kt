package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class RequestCommandAckPolicyTest {
    @Test
    fun acceptsOnlyExactPositiveSetNextAcknowledgement() {
        assertTrue(RequestCommandAckPolicy.isSetNextAccepted(
            "Próxima preparada: abc123XYZ09.", "abc123XYZ09"
        ))
    }

    @Test
    fun refusesToTreatExistingNextAsAcknowledgement() {
        assertFalse(RequestCommandAckPolicy.isSetNextAccepted(
            "Já existe uma próxima preparada. Escolha \"Trocar\" para substituí-la.",
            "abc123XYZ09"
        ))
    }

    @Test
    fun refusesInvalidLinkAndUnrecognizedResponses() {
        assertFalse(RequestCommandAckPolicy.isSetNextAccepted(
            "Esse link não é de um vídeo do YouTube.", "abc123XYZ09"
        ))
        assertFalse(RequestCommandAckPolicy.isSetNextAccepted("OK", "abc123XYZ09"))
        assertFalse(RequestCommandAckPolicy.isSetNextAccepted(
            "Próxima preparada: otherVideoId.", "abc123XYZ09"
        ))
        assertFalse(RequestCommandAckPolicy.isSetNextAccepted(
            "Próxima preparada: abc123XYZ09.", ""
        ))
    }
}
