package com.lyravoxen.android.data

enum class PhoneBoxSourceKind {
    APP_MANAGED_COPY,
    USER_ORIGINAL,
    PROVIDER_REFERENCE
}

enum class PhoneBoxTransferOperation {
    COPY,
    MOVE,
    DELETE
}

data class PhoneBoxTransferRequest(
    val sourceKind: PhoneBoxSourceKind,
    val operation: PhoneBoxTransferOperation,
    val explicitUserConsent: Boolean,
    val authenticatedSession: Boolean,
    val destinationWriteGranted: Boolean,
    val sizeBytes: Long
)

data class PhoneBoxTransferAuthorization(
    val allowed: Boolean,
    val reason: String
)

/**
 * Fail-closed authorization for PhoneBox file operations.
 *
 * Only an explicitly approved COPY of an app-managed copy is eligible. This policy
 * never authorizes moving/deleting a user original or a provider-owned reference.
 * It does not perform I/O or replace peer authentication and SAF permission checks.
 */
object PhoneBoxTransferAuthorizationPolicy {
    fun authorize(request: PhoneBoxTransferRequest): PhoneBoxTransferAuthorization {
        if (!request.explicitUserConsent) return denied("Consentimento explícito ausente.")
        if (!request.authenticatedSession) return denied("Sessão PhoneBox não autenticada.")
        if (request.sourceKind != PhoneBoxSourceKind.APP_MANAGED_COPY) {
            return denied("Somente cópias gerenciadas pelo Lyravoxen podem ser transferidas.")
        }
        if (request.operation != PhoneBoxTransferOperation.COPY) {
            return denied("PhoneBox autoriza apenas copiar; mover e excluir não são permitidos.")
        }
        if (!request.destinationWriteGranted) return denied("Destino sem permissão de gravação concedida pelo usuário.")
        if (!PhoneBoxLocalTransportPolicy.isTransferSizeAllowed(request.sizeBytes)) {
            return denied("Arquivo excede o limite de transferência ou possui tamanho inválido.")
        }
        return PhoneBoxTransferAuthorization(true, "Cópia autorizada.")
    }

    private fun denied(reason: String) = PhoneBoxTransferAuthorization(false, reason)
}
