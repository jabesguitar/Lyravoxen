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
                    .put("state", display.optString("state", "unknown"))
                    .put("valid", display.optBoolean("valid", false))
                    .put("category", display.optString("category", "unknown"))
                    .put("presentationCategory", display.optString("presentationCategory", "unknown"))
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
                    .put("reason", exit.reasonLabel.take(48))
                    .put("status", exit.status)
                    .put("pssKb", exit.pssKb.coerceAtLeast(0L))
                    .put("rssKb", exit.rssKb.coerceAtLeast(0L))
                    .put("importance", exit.importance)
            )
        }

        val frame = frameHealth?.let {
            JSONObject()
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
                    .put("manufacturer", sourceDevice.optString("manufacturer", ""))
                    .put("brand", sourceDevice.optString("brand", ""))
                    .put("model", sourceDevice.optString("model", ""))
                    .put("androidRelease", sourceDevice.optString("androidRelease", ""))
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
