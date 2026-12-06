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

    fun createClientConnector(
        localIdentityAlias: String,
        pairedPeerFingerprint: String?,
        connectTimeoutMs: Int = 5_000,
        readTimeoutMs: Int = 10_000,
        diagnostics: ((String) -> Unit)? = null
    ): PhoneBoxMutualTlsConnector =
        PhoneBoxMutualTlsConnector(
            AndroidPhoneBoxTlsSocketFactory(
                createClientSocketFactory(localIdentityAlias, pairedPeerFingerprint)
            ),
            connectTimeoutMs = connectTimeoutMs,
            readTimeoutMs = readTimeoutMs,
            diagnostics = diagnostics
        )

    fun createOneShotServer(
        localIdentityAlias: String,
        pairedPeerFingerprint: String?,
        acceptTimeoutMs: Int = 15_000,
        handshakeTimeoutMs: Int = 10_000,
        transferReadTimeoutMs: Int = 30_000,
        diagnostics: ((String) -> Unit)? = null
    ): PhoneBoxMutualTlsServer =
        PhoneBoxMutualTlsServer(
            socketFactory = createServerSocketFactory(localIdentityAlias, pairedPeerFingerprint),
            acceptTimeoutMs = acceptTimeoutMs,
            handshakeTimeoutMs = handshakeTimeoutMs,
            transferReadTimeoutMs = transferReadTimeoutMs,
            diagnostics = diagnostics
        )

    private fun requirePairedPeer(fingerprint: String?): PhoneBoxPeerIdentityBundle {
        require(!fingerprint.isNullOrBlank()) {
            "A confirmed paired PhoneBox peer is required"
        }
        return peerStore.find(fingerprint)
            ?: throw IllegalArgumentException("PhoneBox peer is not present in the confirmed pairing store")
    }
}
