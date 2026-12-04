package com.lyravoxen.android.data

import kotlinx.coroutines.async
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.delay
import kotlinx.coroutines.runBlocking
import java.util.concurrent.atomic.AtomicInteger
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class RemoteControlPolicyTest {
    @Test
    fun mapsExplicitRemoteControlAllowlist() {
        assertEquals(RemoteControlPayload("livejson"), RemoteControlPolicy.resolve(RemoteControlAction.RefreshState).getOrThrow())
        assertEquals(RemoteControlPayload("toggle"), RemoteControlPolicy.resolve(RemoteControlAction.ToggleLive).getOrThrow())
        assertEquals(RemoteControlPayload("cueprev"), RemoteControlPolicy.resolve(RemoteControlAction.PreviousLivePhrase).getOrThrow())
        assertEquals(RemoteControlPayload("cuenext"), RemoteControlPolicy.resolve(RemoteControlAction.NextLivePhrase).getOrThrow())
        assertEquals(RemoteControlPayload("clearlive"), RemoteControlPolicy.resolve(RemoteControlAction.ClearLiveProjection).getOrThrow())
        assertEquals(RemoteControlPayload("endlive"), RemoteControlPolicy.resolve(RemoteControlAction.EndLive).getOrThrow())
        assertEquals(RemoteControlPayload("auto"), RemoteControlPolicy.resolve(RemoteControlAction.ResumeAutomaticLive).getOrThrow())
        assertEquals(RemoteControlPayload("setnext", "0|https://youtu.be/abc"), RemoteControlPolicy.resolve(RemoteControlAction.PrepareNext(" https://youtu.be/abc ")).getOrThrow())
        assertEquals(RemoteControlPayload("setnext", "1|https://youtu.be/abc"), RemoteControlPolicy.resolve(RemoteControlAction.ReplacePreparedNext("https://youtu.be/abc")).getOrThrow())
        assertEquals(RemoteControlPayload("playnext"), RemoteControlPolicy.resolve(RemoteControlAction.PlayNext).getOrThrow())
        assertEquals(RemoteControlPayload("autoadvance"), RemoteControlPolicy.resolve(RemoteControlAction.ToggleAutomaticAdvance).getOrThrow())
        assertEquals(RemoteControlPayload("qadd", "url|https://youtu.be/abc"), RemoteControlPolicy.resolve(RemoteControlAction.AddNextToQueue("https://youtu.be/abc")).getOrThrow())
        assertEquals(RemoteControlPayload("seek", "-10"), RemoteControlPolicy.resolve(RemoteControlAction.SeekBackward).getOrThrow())
        assertEquals(RemoteControlPayload("seek", "10"), RemoteControlPolicy.resolve(RemoteControlAction.SeekForward).getOrThrow())
        assertEquals(RemoteControlPayload("vol", "-10"), RemoteControlPolicy.resolve(RemoteControlAction.VolumeDown).getOrThrow())
        assertEquals(RemoteControlPayload("vol", "+10"), RemoteControlPolicy.resolve(RemoteControlAction.VolumeUp).getOrThrow())
        assertEquals(RemoteControlPayload("vol", "mute"), RemoteControlPolicy.resolve(RemoteControlAction.ToggleMute).getOrThrow())
        assertEquals(RemoteControlPayload("ref", "João 3:16"), RemoteControlPolicy.resolve(RemoteControlAction.ProjectBibleReference(" João 3:16 ")).getOrThrow())
        assertEquals(RemoteControlPayload("clear"), RemoteControlPolicy.resolve(RemoteControlAction.ClearBibleProjection).getOrThrow())
    }

    @Test
    fun rejectsBlankOversizedAndDelimiterInjectedArguments() {
        assertFalse(RemoteControlPolicy.resolve(RemoteControlAction.PrepareNext(" ")).isSuccess)
        assertFalse(RemoteControlPolicy.resolve(RemoteControlAction.ReplacePreparedNext("bad|command")).isSuccess)
        assertFalse(RemoteControlPolicy.resolve(RemoteControlAction.AddNextToQueue("x".repeat(2049))).isSuccess)
        assertFalse(RemoteControlPolicy.resolve(RemoteControlAction.ProjectBibleReference("\n")).isSuccess)
    }

    @Test
    fun executorSerializesRequestsAndReturnsTheServerResponse() = runBlocking {
        val executor = RemoteControlCommandExecutor()
        val active = AtomicInteger(0)
        val maximum = AtomicInteger(0)
        val busyTransitions = mutableListOf<Boolean>()
        val responses = coroutineScope {
            listOf(
                async {
                    executor.execute(RemoteControlAction.ToggleLive, { command, _ ->
                        val count = active.incrementAndGet()
                        maximum.updateAndGet { old -> maxOf(old, count) }
                        delay(30)
                        active.decrementAndGet()
                        Result.success("$command-ok")
                    }, busyTransitions::add)
                },
                async {
                    executor.execute(RemoteControlAction.NextLivePhrase, { command, _ ->
                        val count = active.incrementAndGet()
                        maximum.updateAndGet { old -> maxOf(old, count) }
                        delay(30)
                        active.decrementAndGet()
                        Result.success("$command-ok")
                    }, busyTransitions::add)
                }
            ).map { it.await() }
        }
        assertEquals(1, maximum.get())
        assertTrue(responses.all { it.isSuccess })
        assertEquals(listOf(true, false, true, false), busyTransitions)
    }

    @Test
    fun executorAlwaysClearsBusyWhenRemoteCallFails() = runBlocking {
        val executor = RemoteControlCommandExecutor()
        val busyTransitions = mutableListOf<Boolean>()
        val result = executor.execute(
            RemoteControlAction.ToggleLive,
            { _, _ -> Result.failure(IllegalStateException("server offline")) },
            busyTransitions::add
        )
        assertFalse(result.isSuccess)
        assertEquals(listOf(true, false), busyTransitions)
        assertEquals("server offline", result.exceptionOrNull()?.message)
    }
}
