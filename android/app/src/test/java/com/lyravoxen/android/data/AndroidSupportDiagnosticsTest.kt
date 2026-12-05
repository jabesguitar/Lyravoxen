package com.lyravoxen.android.data

import org.json.JSONObject
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class AndroidSupportDiagnosticsTest {
    @Test
    fun exportsAllowListedTechnicalFieldsAndExcludesIdentifiersAndUserContent() {
        val rawDisplayReport = JSONObject()
            .put("device", JSONObject()
                .put("manufacturer", "Motorola")
                .put("brand", "motorola")
                .put("model", "Moto G32")
                .put("androidRelease", "13")
                .put("sdkInt", 33)
                .put("buildId", "PRIVATE_BUILD_ID")
                .put("device", "PRIVATE_DEVICE_CODE")
            )
            .put("usb", JSONObject()
                .put("hostFeature", true)
                .put("usbManagerAvailable", true)
                .put("attachedDevices", org.json.JSONArray().put(JSONObject()
                    .put("deviceName", "/dev/bus/usb/001/004")
                    .put("vendorId", 1234)
                    .put("productId", 5678)
                    .put("serialNumber", "PRIVATE_USB_SERIAL")
                ))
            )
            .put("displays", org.json.JSONArray().put(JSONObject()
                .put("displayId", 2)
                .put("name", "PRIVATE_TV_NAME")
                .put("state", "on")
                .put("valid", true)
                .put("category", "secondary")
                .put("presentationCategory", "presentation")
                .put("widthPixels", 1920)
                .put("heightPixels", 1080)
                .put("densityDpi", 240)
                .put("refreshRateHz", 60.0)
                .put("rotation", 0)
                .put("modeId", 1)
            ))
            .toString()

        val report = AndroidSupportDiagnostics.createReport(
            displayReportJson = rawDisplayReport,
            power = DevicePowerSnapshot(
                batteryPercent = 74,
                isCharging = true,
                systemBatterySaver = false,
                thermalStatus = 1,
                thermalPredictionStatus = 2,
                thermalGuardActive = true
            ),
            frameHealth = FrameHealthSnapshot(100, 4, 1, 800_000_000L),
            processExits = listOf(
                ProcessExitDiagnostic(1234, 6, "anr", 0, 1024, 2048, 100)
            )
        )

        listOf("Moto G32", "1920", "thermalStatus", "recentProcessExits", "containsCredentials")
            .forEach { assertTrue("expected $it", report.contains(it)) }
        assertTrue(JSONObject(report).getJSONArray("recentProcessExits")
            .getJSONObject(0).getString("reason") == "anr")
        assertTrue(JSONObject(report).getJSONObject("frameHealth").getBoolean("available"))
        assertTrue(JSONObject(report).getJSONObject("frameHealth").getString("source") == "main_activity_window")
        listOf(
            "PRIVATE_BUILD_ID",
            "PRIVATE_DEVICE_CODE",
            "PRIVATE_USB_SERIAL",
            "/dev/bus/usb",
            "PRIVATE_TV_NAME",
            "serialNumber",
            "token",
            "PIN",
            "lyrics",
            "audioUris",
            "requests",
            "http://",
            "https://"
        ).forEach { assertFalse("must not export $it", report.contains(it)) }
    }

    @Test
    fun untrustedDiagnosticLabelsAreReplacedByStableReasonCodesAndSanitized() {
        val source = JSONObject()
            .put("device", JSONObject()
                .put("manufacturer", "Motorola" + 0x202E.toChar() + "Labs 192.168.0.1 https://example.com")
                .put("brand", "motorola")
                .put("model", "Model".repeat(80))
                .put("androidRelease", "15")
            )
            .put("displays", org.json.JSONArray().put(JSONObject()
                .put("state", "on" + 0x202E.toChar() + "secondary")
                .put("category", "secondary")
                .put("presentationCategory", "presentation")
            ))
            .toString()
        val report = JSONObject(AndroidSupportDiagnostics.createReport(
            displayReportJson = source,
            power = DevicePowerSnapshot(),
            frameHealth = null,
            processExits = listOf(ProcessExitDiagnostic(
                1L, 4, "PRIVATE_TOKEN_AND_TRACE", 0, 0L, 0L, 100
            ))
        ))
        val serialized = report.toString()
        assertFalse(serialized.contains("PRIVATE_TOKEN"))
        assertFalse(serialized.contains("PRIVATE_IP"))
        assertFalse(serialized.contains(0x202E.toChar()))
        assertFalse(serialized.contains("192.168.0.1"))
        assertFalse(serialized.contains("https://"))
        assertFalse(serialized.contains("example.com"))
        assertTrue(report.getJSONObject("device").getString("manufacturer") == "MotorolaLabs")
        assertTrue(report.getJSONObject("device").getString("model").length <= 128)
        assertTrue(report.getJSONArray("displays").getJSONObject(0).getString("state") == "onsecondary")
        assertTrue(report.getJSONArray("displays").getJSONObject(0).getString("state").length <= 40)
        assertTrue(report.getJSONArray("recentProcessExits").getJSONObject(0).getString("reason") == "crash")
    }

    @Test
    fun removesIpv6AndMacAddressesFromEveryExportedTextLabel() {
        val privateIdentifiers = "Motorola 192.168.0.1 2001:db8::1 fe80::1 AA:BB:CC:DD:EE:FF AA-BB-CC-DD-EE-FF"
        val source = JSONObject()
            .put("device", JSONObject().put("manufacturer", privateIdentifiers))
            .put("usb", JSONObject())
            .put("displays", org.json.JSONArray())
            .toString()
        val report = AndroidSupportDiagnostics.createReport(
            displayReportJson = source,
            power = DevicePowerSnapshot(),
            frameHealth = null,
            processExits = emptyList()
        )
        val manufacturer = JSONObject(report).getJSONObject("device").getString("manufacturer")
        assertTrue(manufacturer.contains("Motorola"))
        listOf("192.168.0.1", "2001:db8", "fe80", "AABB", "AA-BB-CC-DD-EE-FF")
            .forEach { assertFalse("must not export $it", manufacturer.contains(it)) }
    }

    @Test
    fun reportBoundsExitHistoryAndHandlesMissingOptionalSnapshots() {
        val exits = (0 until 20).map {
            ProcessExitDiagnostic(it.toLong(), 3, "low-memory", 0, 10, 20, 100)
        }
        val report = AndroidSupportDiagnostics.createReport(
            displayReportJson = "{}",
            power = DevicePowerSnapshot(),
            frameHealth = null,
            processExits = exits
        )
        val root = JSONObject(report)
        assertTrue(root.getJSONArray("recentProcessExits").length() <= ProcessExitDiagnostics.MAX_ENTRIES)
        assertFalse(root.getJSONObject("frameHealth").optBoolean("available", true))
        assertTrue(root.getJSONObject("privacy").getBoolean("containsUserContent").not())
    }
}
