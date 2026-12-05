package com.lyravoxen.android.data

import java.net.Inet4Address
import java.net.Inet6Address
import java.net.InetAddress

/**
 * Pure policy gate for the opt-in PhoneBox LAN transport.
 *
 * This class does not open sockets, discover peers, or establish trust. Callers must
 * independently validate the selected Network/NetworkInterface and authenticate peers.
 */
object PhoneBoxLocalTransportPolicy {
    const val DEFAULT_FRAME_BYTES = 64 * 1024
    const val MAX_FRAME_BYTES = 1024 * 1024
    const val MAX_TRANSFER_BYTES = 100L * 1024L * 1024L
    const val CONNECT_TIMEOUT_MILLIS = 10_000
    const val READ_TIMEOUT_MILLIS = 15_000
    const val SESSION_TIMEOUT_MILLIS = 5 * 60_000

    /**
     * Fail-closed eligibility check for a user-selected local bind address.
     * SSID/name is intentionally not accepted as an authentication factor.
     */
    fun mayBind(
        address: InetAddress,
        interfaceName: String?,
        explicitUserConsent: Boolean,
        isWifiTransport: Boolean,
        isVpnTransport: Boolean
    ): Boolean {
        if (!explicitUserConsent || !isWifiTransport || isVpnTransport) return false
        if (interfaceName.isNullOrBlank()) return false
        return isPrivateUnicastAddress(address)
    }

    fun isPrivateUnicastAddress(address: InetAddress): Boolean {
        if (address.isAnyLocalAddress || address.isLoopbackAddress ||
            address.isLinkLocalAddress || address.isMulticastAddress
        ) return false

        return when (address) {
            is Inet4Address -> {
                val b = address.address.map { it.toInt() and 0xff }
                b[0] == 10 ||
                    (b[0] == 172 && b[1] in 16..31) ||
                    (b[0] == 192 && b[1] == 168)
            }
            is Inet6Address -> {
                val first = address.address[0].toInt() and 0xff
                // IPv6 Unique Local Address (fc00::/7); global and link-local are rejected.
                first == 0xfc || first == 0xfd
            }
            else -> false
        }
    }

    fun isFrameSizeAllowed(frameBytes: Int): Boolean =
        frameBytes in 1..MAX_FRAME_BYTES

    fun isTransferSizeAllowed(transferBytes: Long): Boolean =
        transferBytes in 0L..MAX_TRANSFER_BYTES
}
