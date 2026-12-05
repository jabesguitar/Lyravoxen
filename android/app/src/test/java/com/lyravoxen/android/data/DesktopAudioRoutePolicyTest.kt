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
    @Test fun classifiesAllPublicWiredOutputVariants() {
        listOf(
            AudioDeviceInfo.TYPE_WIRED_HEADSET,
            AudioDeviceInfo.TYPE_WIRED_HEADPHONES,
            AudioDeviceInfo.TYPE_LINE_ANALOG,
            AudioDeviceInfo.TYPE_LINE_DIGITAL,
            AudioDeviceInfo.TYPE_AUX_LINE
        ).forEach { type ->
            assertEquals(DesktopAudioRouteCategory.WIRED, DesktopAudioRoutePolicy.category(type))
        }
    }

    @Test fun classifiesBluetoothUsbAndHdmiVariants() {
        listOf(AudioDeviceInfo.TYPE_BLUETOOTH_SCO, AudioDeviceInfo.TYPE_BLUETOOTH_A2DP).forEach {
            assertEquals(DesktopAudioRouteCategory.BLUETOOTH, DesktopAudioRoutePolicy.category(it))
        }
        listOf(
            AudioDeviceInfo.TYPE_USB_DEVICE,
            AudioDeviceInfo.TYPE_USB_ACCESSORY,
            AudioDeviceInfo.TYPE_USB_HEADSET
        ).forEach {
            assertEquals(DesktopAudioRouteCategory.USB, DesktopAudioRoutePolicy.category(it))
        }
        listOf(AudioDeviceInfo.TYPE_HDMI, AudioDeviceInfo.TYPE_HDMI_ARC).forEach {
            assertEquals(DesktopAudioRouteCategory.HDMI, DesktopAudioRoutePolicy.category(it))
        }
    }

    @Test fun builtInSpeakerAndEarpieceAreBothInternal() {
        listOf(AudioDeviceInfo.TYPE_BUILTIN_SPEAKER, AudioDeviceInfo.TYPE_BUILTIN_EARPIECE).forEach {
            assertEquals(DesktopAudioRouteCategory.BUILT_IN, DesktopAudioRoutePolicy.category(it))
        }
    }

}
