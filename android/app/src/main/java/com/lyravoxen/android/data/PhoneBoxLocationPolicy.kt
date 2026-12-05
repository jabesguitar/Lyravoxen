package com.lyravoxen.android.data

object PhoneBoxLocationPolicy {
    fun resolve(hasStoredUri: Boolean, hasReadGrant: Boolean, hasWriteGrant: Boolean, providerAvailable: Boolean = true): PhoneBoxLocationStatus =
        when {
            !hasStoredUri -> PhoneBoxLocationStatus.INTERNAL_ONLY
            !hasReadGrant -> PhoneBoxLocationStatus.PERMISSION_REVOKED
            !providerAvailable -> PhoneBoxLocationStatus.TEMPORARILY_UNAVAILABLE
            hasWriteGrant -> PhoneBoxLocationStatus.PROVIDER_AVAILABLE
            else -> PhoneBoxLocationStatus.READ_ONLY
        }
}
