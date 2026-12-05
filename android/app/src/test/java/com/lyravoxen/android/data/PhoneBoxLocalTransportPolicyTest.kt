package com.lyravoxen.android.data

import java.net.InetAddress
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class PhoneBoxLocalTransportPolicyTest {
    private fun address(value: String): InetAddress = InetAddress.getByName(value)

    @Test fun requiresExplicitConsentAndValidatedWifiContext() {
        val local = address("192.168.1.20")
        assertTrue(PhoneBoxLocalTransportPolicy.mayBind(local, "wlan0", true, true, false))
        assertFalse(PhoneBoxLocalTransportPolicy.mayBind(local, "wlan0", false, true, false))
        assertFalse(PhoneBoxLocalTransportPolicy.mayBind(local, "wlan0", true, false, false))
        assertFalse(PhoneBoxLocalTransportPolicy.mayBind(local, "wlan0", true, true, true))
        assertFalse(PhoneBoxLocalTransportPolicy.mayBind(local, null, true, true, false))
        assertFalse(PhoneBoxLocalTransportPolicy.mayBind(local, "", true, true, false))
    }

    @Test fun acceptsOnlyPrivateUnicastBindAddresses() {
        listOf("10.0.0.8", "172.16.0.8", "172.31.255.254", "192.168.1.20").forEach {
            assertTrue("$it should be private", PhoneBoxLocalTransportPolicy.isPrivateUnicastAddress(address(it)))
        }
        listOf(
            "8.8.8.8",
            "172.32.0.1",
            "192.169.1.1",
            "127.0.0.1",
            "0.0.0.0",
            "169.254.1.2",
            "224.0.0.1",
            "::",
            "::1",
            "fe80::1",
            "2001:4860:4860::8888"
        ).forEach {
            assertFalse("$it must be rejected", PhoneBoxLocalTransportPolicy.isPrivateUnicastAddress(address(it)))
        }
        assertTrue(PhoneBoxLocalTransportPolicy.isPrivateUnicastAddress(address("fd12:3456:789a::1")))
        assertTrue(PhoneBoxLocalTransportPolicy.isPrivateUnicastAddress(address("fc00::1")))
    }

    @Test fun enforcesFrameAndTransferBoundsAtEdges() {
        assertTrue(PhoneBoxLocalTransportPolicy.isFrameSizeAllowed(1))
        assertTrue(PhoneBoxLocalTransportPolicy.isFrameSizeAllowed(PhoneBoxLocalTransportPolicy.DEFAULT_FRAME_BYTES))
        assertTrue(PhoneBoxLocalTransportPolicy.isFrameSizeAllowed(PhoneBoxLocalTransportPolicy.MAX_FRAME_BYTES))
        assertFalse(PhoneBoxLocalTransportPolicy.isFrameSizeAllowed(0))
        assertFalse(PhoneBoxLocalTransportPolicy.isFrameSizeAllowed(PhoneBoxLocalTransportPolicy.MAX_FRAME_BYTES + 1))

        assertTrue(PhoneBoxLocalTransportPolicy.isTransferSizeAllowed(0L))
        assertTrue(PhoneBoxLocalTransportPolicy.isTransferSizeAllowed(PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES))
        assertFalse(PhoneBoxLocalTransportPolicy.isTransferSizeAllowed(-1L))
        assertFalse(PhoneBoxLocalTransportPolicy.isTransferSizeAllowed(PhoneBoxLocalTransportPolicy.MAX_TRANSFER_BYTES + 1L))
    }

    @Test fun timeoutBudgetsArePositiveAndBounded() {
        assertTrue(PhoneBoxLocalTransportPolicy.CONNECT_TIMEOUT_MILLIS in 1..30_000)
        assertTrue(PhoneBoxLocalTransportPolicy.READ_TIMEOUT_MILLIS in 1..60_000)
        assertTrue(PhoneBoxLocalTransportPolicy.SESSION_TIMEOUT_MILLIS in 1..600_000)
    }
}
