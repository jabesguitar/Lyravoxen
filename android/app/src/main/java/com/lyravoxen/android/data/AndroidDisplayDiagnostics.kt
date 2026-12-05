package com.lyravoxen.android.data

import android.content.Context
import android.hardware.display.DisplayManager
import android.hardware.usb.UsbManager
import android.os.Build
import android.view.Display
import org.json.JSONArray
import org.json.JSONObject

/**
 * Device capability report for physical desktop troubleshooting.
 *
 * Deliberately reports only what Android can observe at runtime. USB-C presence does not prove
 * DisplayPort Alt Mode, and an attached USB graphics adapter is not proof that its driver is
 * exposing a usable independent display.
 */
class AndroidDisplayDiagnostics(context: Context) {
    private val appContext = context.applicationContext
    private val capabilityReader = DesktopCapabilityReportReader(appContext)

    fun createReport(): String {
        val displayManager = appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
        val usbManager = appContext.getSystemService(Context.USB_SERVICE) as UsbManager

        val displays = JSONArray()
        displayManager.displays
            .sortedBy { it.displayId }
            .forEach { display ->
                displays.put(displayReport(display))
            }

        val usbDevices = JSONArray()
        usbManager.deviceList.values
            .sortedBy { it.deviceId }
            .forEach { device ->
                usbDevices.put(
                    JSONObject()
                        .put("deviceId", device.deviceId)
                        .put("vendorId", device.vendorId)
                        .put("productId", device.productId)
                        .put("deviceName", device.deviceName)
                        .put("manufacturerName", if (Build.VERSION.SDK_INT >= 21) device.manufacturerName.orEmpty() else "")
                        .put("productName", if (Build.VERSION.SDK_INT >= 21) device.productName.orEmpty() else "")
                        .put("interfaceCount", device.interfaceCount)
                        .put(
                            "potentialDisplayLinkDevice",
                            UsbDisplayAdapterClassifier.isPotentialDisplayLink(
                                vendorId = device.vendorId,
                                manufacturerName = device.manufacturerName,
                                productName = device.productName
                            )
                        )
                        .put(
                            "displayLinkEvidenceNote",
                            "Identificação por VID/nome é indicativa; não comprova Presenter ativo, compatibilidade com Direct SDK, autorização USB, firmware nem saída de vídeo utilizável."
                        )
                )
            }

        val inputManager = appContext.getSystemService(Context.INPUT_SERVICE) as android.hardware.input.InputManager
        val physicalInputs = inputManager.inputDeviceIds.asSequence()
            .mapNotNull { deviceId -> inputManager.getInputDevice(deviceId) }
            .filterNot { device -> device.isVirtual }
            .map { device ->
                ExternalInputDevice(
                    id = device.id,
                    name = device.name.orEmpty(),
                    hasKeyboard = device.supportsSource(android.view.InputDevice.SOURCE_KEYBOARD),
                    hasMouse = device.supportsSource(android.view.InputDevice.SOURCE_MOUSE),
                    hasTrackpad = device.supportsSource(android.view.InputDevice.SOURCE_TOUCHPAD),
                    isVirtual = device.isVirtual,
                    isExternal = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) device.isExternal else null,
                    hasGamepad = device.supportsSource(android.view.InputDevice.SOURCE_GAMEPAD),
                    hasStylus = device.supportsSource(android.view.InputDevice.SOURCE_STYLUS)
                )
            }
        val launchPreflightByDisplay = displayManager.displays.mapNotNull { display ->
            val facts = runCatching { ExternalDisplayCapabilitiesReader.read(display) }.getOrNull()
            if (facts != null && ExternalDisplayCapabilityPolicy.isEligible(facts)) {
                display.displayId to capabilityReader.canLaunchActivityOnDisplay(display.displayId)
            } else {
                null
            }
        }.toMap()
        // A manifest alias is not proof that the OEM selected Secondary HOME. Keep that value UNKNOWN.
        val desktopCapabilities = capabilityReader.read(
            inputDevices = physicalInputs.toList(),
            resolvedSecondaryHome = null,
            launchPreflightByDisplay = launchPreflightByDisplay
        )
        val displayLaunchPreflight = JSONArray().apply {
            launchPreflightByDisplay.toSortedMap().forEach { (displayId, allowed) ->
                put(
                    JSONObject()
                        .put("displayId", displayId)
                        .put(
                            "status",
                            when {
                                Build.VERSION.SDK_INT < Build.VERSION_CODES.O -> CapabilityStatus.UNSUPPORTED.name
                                allowed == true -> CapabilityStatus.SUPPORTED.name
                                allowed == false -> CapabilityStatus.BLOCKED.name
                                else -> CapabilityStatus.UNKNOWN.name
                            }
                        )
                )
            }
        }
        val desktopCapabilityJson = JSONObject().apply {
            desktopCapabilities.toSafeSummary().forEach { (key, value) -> put(key, value) }
        }
        val usbHostAvailable = appContext.packageManager.hasSystemFeature("android.hardware.usb.host")
        val usbHostManagerPresent = appContext.getSystemService(Context.USB_SERVICE) != null

        return JSONObject()
            .put("schemaVersion", 1)
            .put("capturedAtEpochMs", System.currentTimeMillis())
            .put("device", JSONObject()
                .put("manufacturer", Build.MANUFACTURER.orEmpty())
                .put("brand", Build.BRAND.orEmpty())
                .put("model", Build.MODEL.orEmpty())
                .put("device", Build.DEVICE.orEmpty())
                .put("product", Build.PRODUCT.orEmpty())
                .put("androidRelease", Build.VERSION.RELEASE.orEmpty())
                .put("sdkInt", Build.VERSION.SDK_INT)
                .put("buildId", Build.ID.orEmpty())
            )
            .put("usb", JSONObject()
                .put("hostFeature", usbHostAvailable)
                .put("usbManagerAvailable", usbHostManagerPresent)
                .put("attachedDevices", usbDevices)
                .put("warning", "USB Host não comprova saída DP Alt Mode. Adaptador HDMI simples exige DP Alt Mode; adaptador DisplayLink Direct exige SDK compatível, autorização USB e hardware Synaptics suportado.")
                .put("displayLinkDirectSdk", JSONObject()
                    .put("version", "2.1.0")
                    .put("integrationStatus", "not_integrated")
                    .put("availableInThisBuild", false)
                    .put("requirements", JSONArray().put("adaptador com chip Synaptics DisplayLink compatível").put("USB Host/OTG e autorização USB").put("Android ARM64 / arm64-v8a").put("licença de produção/redistribuição confirmada"))
                    .put("licenseStatus", "production_rights_unconfirmed")
                    .put("note", "A documentação técnica 2.1.0 descreve modo Android sem root, mas a licença pública limita uso a configuração/teste; direito de runtime/redistribuição em produção e custo ainda não foram confirmados por escrito. SDK não integrado.")
                )
            )
            .put("displays", displays)
            .put("desktopCapabilities", desktopCapabilityJson)
            .put("displayLaunchPreflight", displayLaunchPreflight)
            .put("capabilityWarnings", JSONArray()
                .put("A presença de USB-C não comprova suporte a DisplayPort Alt Mode.")
                .put("DP Alt Mode precisa ser confirmado pela especificação oficial do modelo/variante e por teste físico.")
                .put("DisplayLink Presenter é uma rota de espelhamento e depende do app/driver compatível.")
                .put("DisplayLink Direct 2.1.0 documenta modo não-rooted em ARM64/USB Host, mas a licença pública limita uso a configuração/teste; direitos de runtime/redistribuição em produção e custo não foram confirmados. SDK não integrado.")
                .put("MHL, SlimPort e MyDP são recursos dependentes de hardware e não podem ser inferidos apenas por software.")
            )
            .toString(2)
    }

    private fun displayReport(display: Display): JSONObject {
        val mode = runCatching { display.mode }.getOrNull()
        val metrics = runCatching {
            android.util.DisplayMetrics().also { display.getMetrics(it) }
        }.getOrNull()

        return JSONObject()
            .put("displayId", display.displayId)
            .put("name", display.name.orEmpty())
            .put("state", displayState(display.state))
            .put("valid", display.isValid)
            .put("flags", display.flags)
            .put("category", if (display.displayId == Display.DEFAULT_DISPLAY) "default" else "secondary")
            .put("presentationCategory", displayManagerCategory(display))
            .put("widthPixels", mode?.physicalWidth ?: metrics?.widthPixels ?: 0)
            .put("heightPixels", mode?.physicalHeight ?: metrics?.heightPixels ?: 0)
            .put("densityDpi", metrics?.densityDpi ?: 0)
            .put("widthDp", metrics?.takeIf { it.density > 0f }?.let { (it.widthPixels / it.density).toInt() } ?: 0)
            .put("heightDp", metrics?.takeIf { it.density > 0f }?.let { (it.heightPixels / it.density).toInt() } ?: 0)
            .put("refreshRateHz", display.refreshRate.toDouble())
            .put("rotation", display.rotation)
            .put("modeId", mode?.modeId ?: -1)
    }

    private fun displayState(state: Int): String = when (state) {
        Display.STATE_OFF -> "off"
        Display.STATE_ON -> "on"
        Display.STATE_DOZE -> "doze"
        Display.STATE_DOZE_SUSPEND -> "doze_suspend"
        Display.STATE_VR -> "vr"
        else -> "unknown:$state"
    }

    private fun displayManagerCategory(display: Display): String {
        val presentationIds = runCatching {
            val manager = appContext.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
            manager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION).map { it.displayId }
        }.getOrDefault(emptyList())
        return if (display.displayId in presentationIds) "presentation" else "not_presentation"
    }
}
