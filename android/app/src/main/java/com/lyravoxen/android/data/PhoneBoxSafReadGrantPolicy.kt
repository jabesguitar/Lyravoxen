package com.lyravoxen.android.data

/**
 * Optional SAF read-grant persistence. A provider may decline a persistable grant; callers must
 * keep the current URI usable for this session and must not report persistence in that case.
 */
internal object PhoneBoxSafReadGrantPolicy {
    fun retainReadPermission(attempt: () -> Unit): Boolean {
        return try {
            attempt()
            true
        } catch (_: SecurityException) {
            false
        } catch (_: UnsupportedOperationException) {
            false
        }
    }
}
