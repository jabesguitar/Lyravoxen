package com.lyravoxen.android.data

import android.media.AudioDeviceInfo
import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopAudioRoutePolicyTest {
    @Test fun classifiesBuiltInWiredBluetoothUsbAndHdmiOutputs() {
        assertEquals(DesktopAudioRouteCategory.BUILT_IN,
            DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_BUILTIN_SPEAKER))
        assertEquals(DesktopAudioRouteCategory.WIRED,
            DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_WIRED_HEADPHONES))
        assertEquals(DesktopAudioRouteCategory.BLUETOOTH,
            DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_BLUETOOTH_A2DP))
        assertEquals(DesktopAudioRouteCategory.USB,
            DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_USB_HEADSET))
        assertEquals(DesktopAudioRouteCategory.HDMI,
            DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_HDMI))
    }

    @Test fun builtInEarpieceIsClassifiedAsInternalOutput() {
        assertEquals(DesktopAudioRouteCategory.BUILT_IN, DesktopAudioRoutePolicy.category(AudioDeviceInfo.TYPE_BUILTIN_EARPIECE))
    }

    @Test fun unknownOutputTypesRemainOther() {
        assertEquals(DesktopAudioRouteCategory.OTHER, DesktopAudioRoutePolicy.category(-100))
    }
}
