package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test

class PhoneBoxPeerEndpointPolicyTest {
    @Test fun acceptsPrivateAndLinkLocalIpv4Literals() {
        for (host in listOf("10.0.0.8", "172.16.0.1", "172.31.255.254", "192.168.1.20", "169.254.10.2")) {
            assertNull(host, PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint(host, 45678)))
        }
    }

    @Test fun rejectsPublicLoopbackAndReservedAddresses() {
        for (host in listOf("8.8.8.8", "127.0.0.1", "0.0.0.0", "224.0.0.1", "255.255.255.255", "172.32.0.1")) {
            assertEquals(
                PhoneBoxEndpointRejection.PRIVATE_LAN_ADDRESS_REQUIRED,
                PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint(host, 45678))
            )
        }
    }

    @Test fun rejectsHostnamesIpv6AndMalformedIpv4() {
        for (host in listOf("phonebox.local", "localhost", "::1", "192.168.1", "192.168.001.1", "192.168.1.999")) {
            assertEquals(
                PhoneBoxEndpointRejection.IPV4_LITERAL_REQUIRED,
                PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint(host, 45678))
            )
        }
    }

    @Test fun rejectsPrivilegedAndOutOfRangePorts() {
        for (port in listOf(0, 80, 443, 1023, 65536, -1)) {
            assertEquals(
                PhoneBoxEndpointRejection.PORT_OUT_OF_RANGE,
                PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint("192.168.1.20", port))
            )
        }
    }

    @Test fun acceptsEphemeralHighPortUsedByUserSelectedPeerService() {
        assertNull(PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint("192.168.1.20", 65535)))
    }
}
