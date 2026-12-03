package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class UsbDisplayAdapterClassifierTest {
    @Test
    fun recognizesKnownDisplayLinkVendorAsPotentialOnly() {
        assertTrue(UsbDisplayAdapterClassifier.isPotentialDisplayLink(0x17E9, null, null))
    }

    @Test
    fun recognizesDisplayLinkNameWhenVendorMetadataIsIncomplete() {
        assertTrue(UsbDisplayAdapterClassifier.isPotentialDisplayLink(0x0000, "DisplayLink", null))
        assertTrue(UsbDisplayAdapterClassifier.isPotentialDisplayLink(0x0000, null, "DisplayLink USB Graphics"))
    }

    @Test
    fun doesNotClassifyUnrelatedUsbDevices() {
        assertFalse(UsbDisplayAdapterClassifier.isPotentialDisplayLink(0x1234, "Generic", "USB Hub"))
    }
}
