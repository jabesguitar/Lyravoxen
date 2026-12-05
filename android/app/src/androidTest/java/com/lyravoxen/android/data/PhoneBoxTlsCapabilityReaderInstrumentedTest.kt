package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class PhoneBoxTlsCapabilityReaderInstrumentedTest {
    @Test fun readsPlatformTlsCapabilitiesWithoutOpeningNetworkConnection() {
        val snapshot = PhoneBoxTlsCapabilityReader.readDefault()
        assertFalse(snapshot.supportedProtocols.isEmpty())
        assertTrue(snapshot.supportedProtocols.all { it.startsWith("TLS") })
        if (snapshot.supportsTls13) {
            assertTrue(snapshot.supportedCipherSuites.any {
                it == "TLS_AES_128_GCM_SHA256" ||
                    it == "TLS_AES_256_GCM_SHA384" ||
                    it == "TLS_CHACHA20_POLY1305_SHA256"
            })
        }
    }
}
