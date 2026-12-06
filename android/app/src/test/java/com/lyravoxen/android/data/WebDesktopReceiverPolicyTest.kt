package com.lyravoxen.android.data

import org.junit.Assert.*
import org.junit.Test
import java.net.InetAddress

class WebDesktopReceiverPolicyTest {
    @Test fun acceptsOnlyBoundedGetRequestLines() {
        assertEquals("GET", WebDesktopReceiverPolicy.parseRequestLine("GET /state HTTP/1.1")?.method)
        assertNull(WebDesktopReceiverPolicy.parseRequestLine("POST /state HTTP/1.1"))
        assertNull(WebDesktopReceiverPolicy.parseRequestLine("GET state HTTP/1.1"))
        assertNull(WebDesktopReceiverPolicy.parseRequestLine("GET /state HTTP/2"))
        assertNull(WebDesktopReceiverPolicy.parseRequestLine("GET /" + "x".repeat(2100) + " HTTP/1.1"))
    }

    @Test fun parsesAuthorizationHeaderCaseInsensitivelyAndRejectsMalformedHeaders() {
        assertEquals("bearer" to "abc", WebDesktopReceiverPolicy.parseHeader("Bearer: abc"))
        assertNull(WebDesktopReceiverPolicy.parseHeader("missing-colon"))
        assertNull(WebDesktopReceiverPolicy.parseHeader("Bad Header: value"))
    }

    @Test fun requiresExactBearerTokenMatch() {
        assertTrue(WebDesktopReceiverPolicy.isAuthorized("Bearer secret", "secret"))
        assertTrue(WebDesktopReceiverPolicy.isAuthorized("bearer secret", "secret"))
        assertFalse(WebDesktopReceiverPolicy.isAuthorized("Bearer wrong", "secret"))
        assertFalse(WebDesktopReceiverPolicy.isAuthorized("Bearer secret", ""))
        assertFalse(WebDesktopReceiverPolicy.isAuthorized(null, "secret"))
    }

    @Test fun onlySiteLocalNonLoopbackIpv4IsAcceptedForLanBinding() {
        val privateAddress = InetAddress.getByName("192.168.1.20") as java.net.Inet4Address
        val publicAddress = InetAddress.getByName("8.8.8.8") as java.net.Inet4Address
        val loopback = InetAddress.getByName("127.0.0.1") as java.net.Inet4Address
        val linkLocal = InetAddress.getByName("169.254.1.10") as java.net.Inet4Address
        assertTrue(WebDesktopReceiverPolicy.isPrivateLanAddress(privateAddress))
        assertFalse(WebDesktopReceiverPolicy.isPrivateLanAddress(publicAddress))
        assertFalse(WebDesktopReceiverPolicy.isPrivateLanAddress(loopback))
        assertFalse(WebDesktopReceiverPolicy.isPrivateLanAddress(linkLocal))
    }
}
