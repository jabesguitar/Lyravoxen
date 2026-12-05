package com.lyravoxen.android.data

import org.json.JSONArray
import org.json.JSONObject

/**
 * Builds a shareable support report from explicitly allow-listed diagnostic fields.
 *
 * This is intentionally an allow-list, not a blacklist: raw device identifiers, USB names,
 * build IDs, display names, network details, credentials, user content and file/URI values
 * are never copied into the exported report.
 */
internal object AndroidSupportDiagnostics {
    const val SCHEMA_VERSION = 1

    private val urlPattern = Regex("""(?i)https?://\S+""")
    private val ipv4Pattern = Regex("""(?<!\d)(?:\d{1,3}\.){3}\d{1,3}(?!\d)""")
    private val ipv6Pattern = Regex("""(?i)(?<![0-9a-f:])(?:[0-9a-f]{0,4}:){2,7}[0-9a-f]{0,4}(?![0-9a-f:])""")
    private val macAddressPattern = Regex("""(?i)(?<![0-9a-f])(?:[0-9a-f]{2}[:-]){5}[0-9a-f]{2}(?![0-9a-f])""")

    private fun safeLabel(value: String, maxLength: Int): String {
        val withoutUrls = urlPattern.replace(value, "")
        val withoutIpv4 = ipv4Pattern.replace(withoutUrls, "")
        val withoutIpv6 = ipv6Pattern.replace(withoutIpv4, "")
        val withoutHardwareAddresses = macAddressPattern.replace(withoutIpv6, "")
        return withoutHardwareAddresses.filter { it.isLetterOrDigit() || it in " _+-()" }
            .trim()
            .take(maxLength)
    }

    fun createReport(
        displayReportJson: String,
        power: DevicePowerSnapshot,
        frameHealth: FrameHealthSnapshot?,
        processExits: List<ProcessExitDiagnostic>
    ): String {
        val source = JSONObject(displayReportJson)
        val sourceDevice = source.optJSONObject("device") ?: JSONObject()
        val sourceUsb = source.optJSONObject("usb") ?: JSONObject()
        val sourceDisplays = source.optJSONArray("displays") ?: JSONArray()
        val safeDisplays = JSONArray()
        for (index in 0 until sourceDisplays.length()) {
            val display = sourceDisplays.optJSONObject(index) ?: continue
            safeDisplays.put(
                JSONObject()
                    .put("displayId", display.optInt("displayId", -1))
                    .put("state", safeLabel(display.optString("state", "unknown"), 40))
                    .put("valid", display.optBoolean("valid", false))
                    .put("category", safeLabel(display.optString("category", "unknown"), 40))
                    .put("presentationCategory", safeLabel(display.optString("presentationCategory", "unknown"), 40))
                    .put("widthPixels", display.optInt("widthPixels", 0).coerceAtLeast(0))
                    .put("heightPixels", display.optInt("heightPixels", 0).coerceAtLeast(0))
                    .put("densityDpi", display.optInt("densityDpi", 0).coerceAtLeast(0))
                    .put("refreshRateHz", display.optDouble("refreshRateHz", 0.0).takeIf { it.isFinite() && it >= 0.0 } ?: 0.0)
                    .put("rotation", display.optInt("rotation", 0))
                    .put("modeId", display.optInt("modeId", -1))
            )
        }

        val safeExits = JSONArray()
        processExits.take(ProcessExitDiagnostics.MAX_ENTRIES).forEach { exit ->
            safeExits.put(
                JSONObject()
                    .put("timestampMs", exit.timestampMs.coerceAtLeast(0L))
                    .put("reason", ProcessExitDiagnostics.reasonLabel(exit.reasonCode))
                    .put("status", exit.status)
                    .put("pssKb", exit.pssKb.coerceAtLeast(0L))
                    .put("rssKb", exit.rssKb.coerceAtLeast(0L))
                    .put("importance", exit.importance)
            )
        }

        val frame = frameHealth?.let {
            JSONObject()
                .put("available", true)
                .put("source", "main_activity_window")
                .put("totalFrames", it.totalFrames.coerceAtLeast(0L))
                .put("jankFrames", it.jankFrames.coerceAtLeast(0L))
                .put("frozenFrames", it.frozenFrames.coerceAtLeast(0L))
                .put("maxFrameDurationMs", (it.maxFrameDurationNanos.coerceAtLeast(0L) / 1_000_000.0))
        } ?: JSONObject().put("available", false)

        return JSONObject()
            .put("schemaVersion", SCHEMA_VERSION)
            .put("capturedAtEpochMs", System.currentTimeMillis())
            .put(
                "device",
                JSONObject()
                    .put("manufacturer", safeLabel(sourceDevice.optString("manufacturer", ""), 64))
                    .put("brand", safeLabel(sourceDevice.optString("brand", ""), 64))
                    .put("model", safeLabel(sourceDevice.optString("model", ""), 128))
                    .put("androidRelease", safeLabel(sourceDevice.optString("androidRelease", ""), 32))
                    .put("sdkInt", sourceDevice.optInt("sdkInt", 0))
            )
            .put(
                "usb",
                JSONObject()
                    .put("hostFeature", sourceUsb.optBoolean("hostFeature", false))
                    .put("usbManagerAvailable", sourceUsb.optBoolean("usbManagerAvailable", false))
                    .put("attachedDeviceCount", (sourceUsb.optJSONArray("attachedDevices")?.length() ?: 0))
            )
            .put("displays", safeDisplays)
            .put(
                "power",
                JSONObject()
                    .put("batteryPercent", power.batteryPercent?.coerceIn(0, 100) ?: JSONObject.NULL)
                    .put("charging", power.isCharging)
                    .put("systemBatterySaver", power.systemBatterySaver)
                    .put("thermalStatus", power.thermalStatus)
                    .put("thermalPredictionStatus", power.thermalPredictionStatus ?: JSONObject.NULL)
                    .put("thermalGuardActive", power.thermalGuardActive ?: JSONObject.NULL)
                    .put("memoryPressure", power.memoryPressure)
            )
            .put("frameHealth", frame)
            .put("recentProcessExits", safeExits)
            .put(
                "privacy",
                JSONObject()
                    .put("containsUserContent", false)
                    .put("containsCredentials", false)
                    .put("containsNetworkAddresses", false)
                    .put("containsRawDeviceIdentifiers", false)
                    .put("containsAudioOrFileUris", false)
            )
            .toString(2)
    }
}
