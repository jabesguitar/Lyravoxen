package com.lyravoxen.android.data

object PhoneBoxLocationPolicy {
    fun resolve(hasStoredUri: Boolean, hasReadGrant: Boolean, hasWriteGrant: Boolean): PhoneBoxLocationStatus =
        when {
            !hasStoredUri -> PhoneBoxLocationStatus.INTERNAL_ONLY
            !hasReadGrant -> PhoneBoxLocationStatus.PERMISSION_REVOKED
            hasWriteGrant -> PhoneBoxLocationStatus.PROVIDER_AVAILABLE
            else -> PhoneBoxLocationStatus.READ_ONLY
        }
}
