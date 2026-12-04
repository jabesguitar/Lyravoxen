package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.content.Intent
import android.hardware.display.DisplayManager
import android.os.SystemClock
import androidx.test.core.app.ActivityScenario
import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class ExternalDesktopControllerInstrumentedTest {
    @Test
    fun presentationFollowsSecondaryDisplayAndHostLifecycle() {
        val instrumentation = InstrumentationRegistry.getInstrumentation()
        val context = instrumentation.targetContext
        val displayManager = context.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
        val previous = shellOutput(instrumentation, "settings get global overlay_display_devices")
            .trim().takeUnless { it.isBlank() || it == "null" }
        var scenario: ActivityScenario<DesktopTestHostActivity>? = null
        var controller: ExternalDesktopController? = null
        var hostTask: ActivityManager.AppTask? = null

        try {
            shell(instrumentation, "appops set " + context.packageName + " android:system_alert_window allow")
            shell(instrumentation, "settings put global overlay_display_devices 1280x720/160")
            assertTrue("Simulated presentation display was not created", awaitCondition {
                displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
                    .any { it.isValid && it.state == android.view.Display.STATE_ON }
            })

            scenario = ActivityScenario.launch(Intent(context, DesktopTestHostActivity::class.java))
            scenario.onActivity { activity ->
                val activityManager = activity.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
                hostTask = activityManager.appTasks.firstOrNull { it.taskInfo?.id == activity.taskId }
                controller = ExternalDesktopController(activity)
                controller?.start()
            }
            assertTrue("Could not resolve the host ActivityManager task", hostTask != null)
            assertTrue("Lyravoxen Presentation did not open", awaitController(controller, instrumentation) { it != null })
            assertTrue("External window frame monitoring did not start", controller?.isExternalFrameHealthTrackingForTest() == true)

            // Backgrounding the task exercises the real ON_STOP path without relying on
            // ActivityScenario's CREATED transition, which can destroy the host on API 35.
            scenario.onActivity { activity ->
                assertTrue("Host task could not be moved to the background", activity.moveTaskToBack(true))
            }
            assertTrue("Presentation did not close when the host task went to background",
                awaitController(controller, instrumentation) { it == null })
            assertTrue("External frame counters were not finalized on dismissal", controller?.lastFrameHealthSnapshotForTest() != null)
            assertTrue("External frame monitoring remained active after dismissal", controller?.isExternalFrameHealthTrackingForTest() == false)

            // Bring the same stopped task back to the foreground. ActivityScenario.moveToState
            // does not reliably foreground a task that was moved behind the launcher on API 35.
            hostTask?.moveToFront()
            assertTrue("Presentation did not recover when the host task resumed",
                awaitController(controller, instrumentation) { it != null })

            shell(instrumentation, "settings delete global overlay_display_devices")
            assertTrue("Presentation did not close after display removal",
                awaitController(controller, instrumentation) { it == null })
        } finally {
            scenario?.onActivity { controller?.close() }
            scenario?.close()
            if (previous == null) {
                shell(instrumentation, "settings delete global overlay_display_devices")
            } else {
                val escaped = previous.replace("\"", "\\\"")
                shell(instrumentation, "settings put global overlay_display_devices \"$escaped\"")
            }
        }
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
