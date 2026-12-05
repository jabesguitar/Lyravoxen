package com.lyravoxen.android.data

import java.security.MessageDigest

data class PhoneBoxStagingPromotionInput(
    val expectedSizeBytes: Long,
    val receivedSizeBytes: Long,
    val expectedSha256: String,
    val computedSha256: String,
    val stagingFilePresent: Boolean,
    val fsyncCompleted: Boolean,
    val authenticatedSession: Boolean,
    val destinationWriteGranted: Boolean,
    val destinationAvailable: Boolean,
    val destinationAlreadyExists: Boolean,
    val overwriteExplicitlyConfirmed: Boolean,
    val atomicPromotionSupported: Boolean
)

data class PhoneBoxStagingPromotionDecision(
    val allowed: Boolean,
    val reason: String
)

/**
 * Fail-closed preflight for promoting a verified private staging copy.
 *
 * This policy does not read/write files, fsync, hash content, or call SAF. The
 * caller must provide evidence produced by the actual storage implementation.
 * It never authorizes deleting or moving the source/original file.
 */
object PhoneBoxStagingIntegrityPolicy {
    fun authorizePromotion(input: PhoneBoxStagingPromotionInput): PhoneBoxStagingPromotionDecision {
        if (!input.authenticatedSession) return denied("Sessão autenticada ausente.")
        if (!input.stagingFilePresent) return denied("Arquivo temporário de staging ausente.")
        if (input.expectedSizeBytes !in 0..PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES) {
            return denied("Tamanho esperado inválido ou acima do limite.")
        }
        if (input.receivedSizeBytes != input.expectedSizeBytes) {
            return denied("Transferência incompleta: tamanho recebido não corresponde ao esperado.")
        }
        if (!isValidSha256(input.expectedSha256) || !isValidSha256(input.computedSha256)) {
            return denied("Hash SHA-256 inválido.")
        }
        if (!hashesMatch(input.expectedSha256, input.computedSha256)) {
            return denied("Integridade SHA-256 não confere.")
        }
        if (!input.fsyncCompleted) return denied("Staging ainda não foi sincronizado em armazenamento.")
        if (!input.destinationWriteGranted || !input.destinationAvailable) {
            return denied("Destino indisponível ou sem permissão de escrita.")
        }
        if (input.destinationAlreadyExists && !input.overwriteExplicitlyConfirmed) {
            return denied("Sobrescrita exige confirmação explícita do usuário.")
        }
        if (!input.atomicPromotionSupported) {
            return denied("Provedor não oferece promoção atômica segura.")
        }
        return PhoneBoxStagingPromotionDecision(true, "Cópia íntegra pronta para promoção atômica.")
    }

    fun isValidSha256(value: String): Boolean =
        value.length == 64 && value.all { it in '0'..'9' || it.lowercaseChar() in 'a'..'f' }

    private fun hashesMatch(first: String, second: String): Boolean {
        if (!isValidSha256(first) || !isValidSha256(second)) return false
        return MessageDigest.isEqual(first.hexToBytes(), second.hexToBytes())
    }

    private fun String.hexToBytes(): ByteArray =
        chunked(2).map { it.toInt(16).toByte() }.toByteArray()

    private fun denied(reason: String) = PhoneBoxStagingPromotionDecision(false, reason)
}
