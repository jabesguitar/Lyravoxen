package com.lyravoxen.android.data

import javax.net.ssl.SSLServerSocketFactory
import javax.net.ssl.SSLSocketFactory

/**
 * Resolves TLS pins only from explicitly paired public PBOX1 identities.
 * Callers cannot create a PhoneBox TLS factory from an arbitrary, unpaired fingerprint.
 */
internal class PhoneBoxPairedPeerTlsFactory(
    private val identityProvider: PhoneBoxAndroidKeyStoreIdentityProvider,
    private val peerStore: PhoneBoxPeerIdentityStore
) {
    fun createClientSocketFactory(
        localIdentityAlias: String,
        pairedPeerFingerprint: String?
    ): SSLSocketFactory {
        val peer = requirePairedPeer(pairedPeerFingerprint)
        return identityProvider.createPinnedSocketFactory(localIdentityAlias, peer.fingerprint)
    }

    fun createServerSocketFactory(
        localIdentityAlias: String,
        pairedPeerFingerprint: String?
    ): SSLServerSocketFactory {
        val peer = requirePairedPeer(pairedPeerFingerprint)
        return identityProvider.createPinnedServerSocketFactory(
            localIdentityAlias,
            peer.fingerprint,
            peer.certificateDer.copyOf()
        )
    }

    private fun requirePairedPeer(fingerprint: String?): PhoneBoxPeerIdentityBundle {
        require(!fingerprint.isNullOrBlank()) {
            "A confirmed paired PhoneBox peer is required"
        }
        return peerStore.find(fingerprint)
            ?: throw IllegalArgumentException("PhoneBox peer is not present in the confirmed pairing store")
    }
}
