package com.lyravoxen.android.data

import java.io.Closeable
import java.io.InputStream
import java.io.OutputStream

/** Authenticated, single-transfer peer session; implementations own and close their socket. */
internal interface PhoneBoxAuthenticatedPeerSession : Closeable {
    val input: InputStream
    val output: OutputStream
    val peerFingerprint: String
    val protocol: String
    fun authorizationEvidence(expectedFingerprint: String?): PhoneBoxTransferPeerEvidence
}
