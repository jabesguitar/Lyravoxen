package com.lyravoxen.android.data

internal data class PhoneBoxPeerEndpoint(val host: String, val port: Int)

internal enum class PhoneBoxEndpointRejection {
    IPV4_LITERAL_REQUIRED,
    PRIVATE_LAN_ADDRESS_REQUIRED,
    PORT_OUT_OF_RANGE
}

/** Allows only explicit private/link-local IPv4 literals; no DNS, public IP or loopback fallback. */
internal object PhoneBoxPeerEndpointPolicy {
    fun validate(endpoint: PhoneBoxPeerEndpoint): PhoneBoxEndpointRejection? {
        if (endpoint.port !in 1024..65535) return PhoneBoxEndpointRejection.PORT_OUT_OF_RANGE
        val octets = endpoint.host.split('.')
        if (octets.size != 4 || octets.any { it.isEmpty() || it.length > 3 || it.any { c -> !c.isDigit() } }) {
            return PhoneBoxEndpointRejection.IPV4_LITERAL_REQUIRED
        }
        val values = octets.map { it.toIntOrNull() ?: return PhoneBoxEndpointRejection.IPV4_LITERAL_REQUIRED }
        if (values.any { it !in 0..255 } || values.joinToString(".") != endpoint.host) {
            return PhoneBoxEndpointRejection.IPV4_LITERAL_REQUIRED
        }
        val (a, b) = values
        val privateLan = a == 10 ||
            (a == 172 && b in 16..31) ||
            (a == 192 && b == 168) ||
            (a == 169 && b == 254)
        if (!privateLan) return PhoneBoxEndpointRejection.PRIVATE_LAN_ADDRESS_REQUIRED
        return null
    }
}
