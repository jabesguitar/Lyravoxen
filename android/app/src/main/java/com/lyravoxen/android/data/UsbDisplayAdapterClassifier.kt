package com.lyravoxen.android.data

/**
 * USB identity hints only. A matching VID or product string does not prove that a
 * DisplayLink driver is active or that Android exposes a usable external display.
 */
internal object UsbDisplayAdapterClassifier {
    private const val DISPLAYLINK_VENDOR_ID = 0x17E9

    fun isPotentialDisplayLink(
        vendorId: Int,
        manufacturerName: String?,
        productName: String?
    ): Boolean =
        vendorId == DISPLAYLINK_VENDOR_ID ||
            manufacturerName?.contains("DisplayLink", ignoreCase = true) == true ||
            productName?.contains("DisplayLink", ignoreCase = true) == true
}
