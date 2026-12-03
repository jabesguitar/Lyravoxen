package com.lyravoxen.android.data

/**
 * The Windows /api endpoint returns HTTP 200 for handler-level refusals as well as success.
 * Only the exact positive setnext message emitted by PrepareNextForRemote is an ACK.
 */
object RequestCommandAckPolicy {
    fun isSetNextAccepted(status: String, expectedVideoId: String): Boolean {
        val id = expectedVideoId.trim()
        if (id.isBlank()) return false
        return status.trim() == "Próxima preparada: $id."
    }
}
