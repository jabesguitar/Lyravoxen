package com.lyravoxen.android.data

import java.net.Inet4Address
import java.nio.charset.StandardCharsets
import java.security.MessageDigest

internal data class WebDesktopRequestLine(
    val method: String,
    val target: String,
    val version: String
)

/** Bounded parsing and private-interface policy for the opt-in LAN mirror. */
internal object WebDesktopReceiverPolicy {
    const val MAX_REQUEST_LINE_CHARS = 2048
    const val MAX_HEADER_LINE_CHARS = 2048
    const val MAX_HEADER_COUNT = 32
    const val MAX_TOTAL_HEADER_CHARS = 8192
    const val MAX_CLIENT_THREADS = 4
    const val MAX_QUEUED_CLIENTS = 16

    fun parseRequestLine(line: String?): WebDesktopRequestLine? {
        if (line.isNullOrBlank() || line.length > MAX_REQUEST_LINE_CHARS) return null
        if ('\r' in line || '\n' in line) return null
        val parts = line.trim().split(Regex("\\s+"))
        if (parts.size != 3) return null
        if (parts[0] != "GET") return null
        if (parts[1].length > MAX_REQUEST_LINE_CHARS || !parts[1].startsWith("/")) return null
        if (parts[2] !in setOf("HTTP/1.0", "HTTP/1.1")) return null
        return WebDesktopRequestLine(parts[0], parts[1].substringBefore('#'), parts[2])
    }

    fun parseHeader(line: String): Pair<String, String>? {
        if (line.isBlank() || line.length > MAX_HEADER_LINE_CHARS || '\r' in line || '\n' in line) return null
        val separator = line.indexOf(':')
        if (separator <= 0) return null
        val name = line.substring(0, separator).trim().lowercase()
        if (name.isBlank() || name.any { !it.isLetterOrDigit() && it != '-' }) return null
        return name to line.substring(separator + 1).trim()
    }

    fun isPrivateLanAddress(address: Inet4Address): Boolean =
        address.isSiteLocalAddress && !address.isLoopbackAddress &&
            !address.isLinkLocalAddress && !address.isMulticastAddress

    fun isAuthorized(authorization: String?, expectedToken: String): Boolean {
        if (expectedToken.isBlank() || authorization.isNullOrBlank()) return false
        val prefix = "Bearer "
        if (!authorization.startsWith(prefix, ignoreCase = true)) return false
        val supplied = authorization.substring(prefix.length).trim()
        if (supplied.isBlank()) return false
        return MessageDigest.isEqual(
            supplied.toByteArray(StandardCharsets.UTF_8),
            expectedToken.toByteArray(StandardCharsets.UTF_8)
        )
    }
}
