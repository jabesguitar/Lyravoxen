package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.content.Intent
import android.content.pm.PackageManager
import android.hardware.display.DisplayManager
import android.os.SystemClock
import androidx.test.core.app.ActivityScenario
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.runBlocking
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class ExternalDesktopControllerInstrumentedTest {
    @Test
    fun iconCacheAppliesRealTrimBudgetAndRestoresCapacity() = runBlocking {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val cache = DesktopAppIconCache(context, maxEntries = 8, maxConcurrentTasks = 1)
        val activities = context.packageManager.getPackageInfo(context.packageName, PackageManager.GET_ACTIVITIES).activities
        val activityName = activities?.firstOrNull()?.name
        assertNotNull("The app must expose an Activity to load a real package icon", activityName)
        val app = DesktopLaunchableApp(
            packageName = context.packageName,
            activityName = activityName!!,
            componentName = "${context.packageName}/$activityName",
            label = "Lyravoxen test"
        )

        assertNotNull(cache.load(app))
        assertEquals(8, cache.maxSizeForTest())
        assertEquals(1, cache.entryCountForTest())

        cache.onTrimMemory(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_MODERATE)
        assertEquals(4, cache.maxSizeForTest())
        assertEquals(1, cache.entryCountForTest())

        cache.onTrimMemory(MemoryPressurePolicy.TRIM_MEMORY_UI_HIDDEN)
        assertEquals(1, cache.maxSizeForTest())
        assertEquals(0, cache.entryCountForTest())

        cache.updateBudget(baseMaxEntries = 8, effectiveMaxEntries = 8, constrained = true)
        assertEquals(1, cache.maxSizeForTest())
        cache.onMemoryRecovered()
        assertEquals(8, cache.maxSizeForTest())
        assertEquals(0, cache.entryCountForTest())

        assertNotNull(cache.load(app))
        assertEquals(1, cache.entryCountForTest())
        cache.clear()
    }

    @Test
    fun devicePowerRepositoryPublishesTrimAndLowMemorySignals() = runBlocking {
        val context = InstrumentationRegistry.getInstrumentation().targetContext
        val repository = DevicePowerRepository.get(context)

        repository.onTrimMemory(MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW)
        assertEquals(
            MemoryPressurePolicy.TRIM_MEMORY_RUNNING_LOW,
            repository.trimMemoryEvents.first()
        )
        assertTrue(repository.snapshot.value.memoryPressure)

        repository.onLowMemory()
        assertEquals(
            MemoryPressurePolicy.TRIM_MEMORY_COMPLETE,
            repository.trimMemoryEvents.first()
        )
        assertTrue(repository.snapshot.value.memoryPressure)
    }

    @Test
    fun presentationDisplayReaderReportsModesAndFiltersPrivateDisplays() {
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        val context = instrumentation.targetContext
        val manager = context.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
        val previous = shellOutput(instrumentation, "settings get global overlay_display_devices")
            .trim().takeUnless { it.isBlank() || it == "null" }

        try {
            shell(instrumentation, "settings put global overlay_display_devices 1280x720/160")
            assertTrue("Simulated presentation display was not created", awaitCondition {
                manager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
                    .any { it.isValid && it.state == android.view.Display.STATE_ON }
            })
            val display = manager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
                .first { it.isValid && it.state == android.view.Display.STATE_ON }
            val capabilities = ExternalDisplayCapabilitiesReader.read(display)
            assertTrue(capabilities.isValid)
            assertTrue(capabilities.isOn)
            assertTrue(capabilities.isPresentation)
            assertTrue(capabilities.widthPx > 0)
            assertTrue(capabilities.heightPx > 0)
            assertTrue(capabilities.supportedModeCount >= 1)
            assertTrue(ExternalDisplayCapabilityPolicy.isEligible(capabilities))
            assertTrue(
                "Private displays must never be selected by the public presentation policy",
                !ExternalDisplayCapabilityPolicy.isEligible(capabilities.copy(isPrivate = true))
            )
        } finally {
            if (previous == null) {
                shell(instrumentation, "settings delete global overlay_display_devices")
            } else {
                val escaped = previous.replace("\"", "\\\"")
                shell(instrumentation, "settings put global overlay_display_devices \"$escaped\"")
            }
        }
    }

    @Test
    fun externalDesktopFollowsSecondaryDisplayAndHostLifecycle() {
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        val context = instrumentation.targetContext
        val displayManager = context.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
        val previous = shellOutput(instrumentation, "settings get global overlay_display_devices")
            .trim().takeUnless { it.isBlank() || it == "null" }
        var scenario: ActivityScenario<DesktopTestHostActivity>? = null
        var controller: ExternalDesktopController? = null
        var hostTask: ActivityManager.AppTask? = null

        try {
            ExternalDesktopSessionStore.activeDisplayId?.let(ExternalDesktopSessionStore::markActivityClosed)
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.clearUserDismissed()
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            shell(instrumentation, "appops set " + context.packageName + " android:system_alert_window allow")
            shell(instrumentation, "settings put global overlay_display_devices 1280x720/160")
            assertTrue("Simulated secondary display was not created", awaitCondition {
                displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
                    .any { it.isValid && it.state == android.view.Display.STATE_ON }
            })
            val testDisplayId = displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
                .first { it.isValid && it.state == android.view.Display.STATE_ON }.displayId

            scenario = ActivityScenario.launch(Intent(context, DesktopTestHostActivity::class.java))
            scenario.onActivity { activity ->
                val activityManager = activity.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
                hostTask = activityManager.appTasks.firstOrNull { it.taskInfo?.id == activity.taskId }
                controller = ExternalDesktopController(activity)
                controller?.start()
            }
            assertTrue("Could not resolve the host ActivityManager task", hostTask != null)
            assertTrue(
                "No external surface opened (neither secondary Activity nor Presentation)",
                awaitExternalSurface(controller, instrumentation) { opened -> opened }
            )

            val activeExternalDisplayId = ExternalDesktopSessionStore.activeDisplayId
            val activityPath = activeExternalDisplayId != null
            // The controller may select a different presentation display than the first
            // display returned by DISPLAY_CATEGORY_PRESENTATION. Follow the Activity's
            // actual display ID, not an assumed first entry.
            val expectedExternalDisplayId = activeExternalDisplayId ?: testDisplayId
            if (activityPath) {
                assertTrue(
                    "External Activity did not start frame monitoring",
                    awaitCondition { ExternalDesktopSessionStore.frameMonitoringActive }
                )
            } else {
                assertTrue("Presentation frame monitoring did not start", controller?.isExternalFrameHealthTrackingForTest() == true)
            }

            // A secondary Activity must survive host backgrounding while its display remains valid.
            scenario.onActivity { activity ->
                assertTrue("Host task could not be moved to the background", activity.moveTaskToBack(true))
            }
            if (activityPath) {
                val lifecycleSettled = awaitCondition(timeoutMs = 3_000) {
                    val liveDisplay = displayManager.getDisplay(expectedExternalDisplayId)
                    val displayLost = liveDisplay == null || !liveDisplay.isValid ||
                        liveDisplay.state != android.view.Display.STATE_ON
                    ExternalDesktopSessionStore.activeDisplayId == expectedExternalDisplayId || displayLost
                }
                assertTrue("External Activity/display lifecycle did not settle after host backgrounding", lifecycleSettled)
                val liveDisplay = displayManager.getDisplay(expectedExternalDisplayId)
                val displayStillOn = liveDisplay?.isValid == true &&
                    liveDisplay.state == android.view.Display.STATE_ON
                if (displayStillOn) {
                    assertTrue(
                        "External Activity was destroyed while its secondary display remained available",
                        ExternalDesktopSessionStore.activeDisplayId == expectedExternalDisplayId
                    )
                } else {
                    assertTrue(
                        "External Activity session was not released after the simulated display disappeared " +
                            "(activeDisplay=${ExternalDesktopSessionStore.activeDisplayId}, " +
                            "frameMonitoring=${ExternalDesktopSessionStore.frameMonitoringActive}, expectedDisplay=$expectedExternalDisplayId)",
                        awaitCondition(timeoutMs = 3_000) {
                            sessionIsClosedOrMigrated(displayManager, expectedExternalDisplayId)
                        }
                    )
                }
            } else {
                assertTrue(
                    "Presentation did not close when the host task went to background",
                    awaitController(controller, instrumentation) { it == null }
                )
                assertTrue("External frame counters were not finalized on dismissal", controller?.lastFrameHealthSnapshotForTest() != null)
                assertTrue("External frame monitoring remained active after dismissal", controller?.isExternalFrameHealthTrackingForTest() == false)
            }

            hostTask?.moveToFront()
            if (activityPath) {
                val liveDisplay = displayManager.getDisplay(expectedExternalDisplayId)
                if (liveDisplay?.isValid == true && liveDisplay.state == android.view.Display.STATE_ON) {
                    assertTrue(
                        "External Activity did not remain attached after the host resumed",
                        awaitCondition { ExternalDesktopSessionStore.activeDisplayId == expectedExternalDisplayId }
                    )
                } else {
                    assertTrue(
                        "Removed simulated display unexpectedly retained an Activity",
                        awaitCondition(timeoutMs = 3_000) {
                            sessionIsClosedOrMigrated(displayManager, expectedExternalDisplayId)
                        }
                    )
                }
            } else {
                assertTrue(
                    "Presentation did not recover when the host task resumed",
                    awaitController(controller, instrumentation) { it != null }
                )
            }

            shell(instrumentation, "settings delete global overlay_display_devices")
            if (activityPath) {
                assertTrue(
                    "External Activity did not close after display removal",
                    awaitCondition { ExternalDesktopSessionStore.activeDisplayId == null }
                )
                assertTrue("External frame monitoring remained active after Activity removal", !ExternalDesktopSessionStore.frameMonitoringActive)
            } else {
                assertTrue(
                    "Presentation did not close after display removal",
                    awaitController(controller, instrumentation) { it == null }
                )
            }
        } finally {
            ExternalDesktopSessionStore.requestClose()
            scenario?.onActivity { controller?.close() }
            scenario?.close()
            ExternalDesktopSessionStore.activeDisplayId?.let(ExternalDesktopSessionStore::markActivityClosed)
            ExternalDesktopSessionStore.pendingDisplayId?.let(ExternalDesktopSessionStore::clearPendingLaunch)
            ExternalDesktopSessionStore.setFrameMonitoringActive(false)
            if (previous == null) {
                shell(instrumentation, "settings delete global overlay_display_devices")
            } else {
                val escaped = previous.replace("\"", "\\\"")
                shell(instrumentation, "settings put global overlay_display_devices \"$escaped\"")
            }
            ExternalDesktopSessionStore.clearUserDismissed()
        }
    }

    private fun sessionIsClosedOrMigrated(displayManager: DisplayManager, removedDisplayId: Int): Boolean {
        val activeId = ExternalDesktopSessionStore.activeDisplayId
        if (activeId == null) return !ExternalDesktopSessionStore.frameMonitoringActive
        if (activeId == removedDisplayId) return false
        val replacement = displayManager.getDisplay(activeId)
        return replacement?.isValid == true &&
            replacement.state == android.view.Display.STATE_ON &&
            ExternalDesktopSessionStore.frameMonitoringActive
    }

    private fun awaitExternalSurface(
        controller: ExternalDesktopController?,
        instrumentation: android.app.Instrumentation,
        expected: (Boolean) -> Boolean
    ): Boolean = awaitCondition {
        var presentationId: Int? = null
        instrumentation.runOnMainSync { presentationId = controller?.activePresentationDisplayIdForTest() }
        expected(presentationId != null || ExternalDesktopSessionStore.activeDisplayId != null)
    }

    private fun awaitController(
        controller: ExternalDesktopController?,
        instrumentation: android.app.Instrumentation,
        expected: (Int?) -> Boolean
    ): Boolean = awaitCondition {
        var id: Int? = null
        instrumentation.runOnMainSync { id = controller?.activePresentationDisplayIdForTest() }
        expected(id)
    }

    private fun awaitCondition(timeoutMs: Long = 15_000, condition: () -> Boolean): Boolean {
        val deadline = SystemClock.uptimeMillis() + timeoutMs
        while (SystemClock.uptimeMillis() < deadline) {
            if (condition()) return true
            SystemClock.sleep(100)
        }
        return condition()
    }

    private fun shell(instrumentation: android.app.Instrumentation, command: String) {
        val descriptor = instrumentation.uiAutomation.executeShellCommand(command)
        android.os.ParcelFileDescriptor.AutoCloseInputStream(descriptor)
            .bufferedReader().use { it.readText() }
    }

    private fun shellOutput(instrumentation: android.app.Instrumentation, command: String): String {
        val descriptor = instrumentation.uiAutomation.executeShellCommand(command)
        return android.os.ParcelFileDescriptor.AutoCloseInputStream(descriptor)
            .bufferedReader().use { it.readText() }
    }
}
