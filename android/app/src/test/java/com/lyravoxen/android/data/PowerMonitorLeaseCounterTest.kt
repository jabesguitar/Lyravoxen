package com.lyravoxen.android.data

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.awaitAll
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.launch
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import java.util.concurrent.atomic.AtomicInteger

class PowerMonitorLeaseCounterTest {
    @Test
    fun startsOnceForFirstLeaseAndStopsAfterLastLease() {
        var starts = 0
        var stops = 0
        val counter = PowerMonitorLeaseCounter(
            onFirstLease = { starts += 1 },
            onLastLeaseReleased = { stops += 1 }
        )

        val first = counter.acquire()
        val second = counter.acquire()
        assertEquals(1, starts)
        assertEquals(0, stops)
        assertEquals(2, counter.activeLeaseCountForTest())

        first.close()
        assertEquals(0, stops)
        second.close()
        assertEquals(1, stops)
        assertEquals(0, counter.activeLeaseCountForTest())
    }

    @Test
    fun closingSameLeaseTwiceDoesNotUnderflowOrStopTwice() {
        var starts = 0
        var stops = 0
        val counter = PowerMonitorLeaseCounter(
            onFirstLease = { starts += 1 },
            onLastLeaseReleased = { stops += 1 }
        )

        val lease = counter.acquire()
        lease.close()
        lease.close()

        assertEquals(1, starts)
        assertEquals(1, stops)
        assertEquals(0, counter.activeLeaseCountForTest())
    }

    @Test
    fun concurrentConsumersShareOneUnderlyingMonitor() = runBlocking {
        val starts = AtomicInteger()
        val stops = AtomicInteger()
        val counter = PowerMonitorLeaseCounter(
            onFirstLease = { starts.incrementAndGet() },
            onLastLeaseReleased = { stops.incrementAndGet() }
        )

        val leases = coroutineScope {
            (0 until 40).map {
                async(Dispatchers.Default) { counter.acquire() }
            }.awaitAll()
        }
        assertEquals(1, starts.get())
        assertEquals(40, counter.activeLeaseCountForTest())

        coroutineScope {
            leases.map { lease -> launch(Dispatchers.Default) { lease.close() } }
        }
        assertEquals(1, stops.get())
        assertEquals(0, counter.activeLeaseCountForTest())
    }

    @Test
    fun failedMonitorStartDoesNotLeakLeaseCount() {
        val counter = PowerMonitorLeaseCounter(
            onFirstLease = { error("simulated monitor start failure") },
            onLastLeaseReleased = {}
        )

        val failure = runCatching { counter.acquire() }.exceptionOrNull()
        assertTrue(failure is IllegalStateException)
        assertEquals(0, counter.activeLeaseCountForTest())
    }

    @Test
    fun failedStartCanBeRetriedAndOnlySuccessfulLeaseIsReleased() {
        var attempts = 0
        var stops = 0
        val counter = PowerMonitorLeaseCounter(
            onFirstLease = {
                attempts += 1
                if (attempts == 1) error("first registration attempt fails")
            },
            onLastLeaseReleased = { stops += 1 }
        )

        assertTrue(runCatching { counter.acquire() }.exceptionOrNull() is IllegalStateException)
        assertEquals(0, counter.activeLeaseCountForTest())

        val lease = counter.acquire()
        assertEquals(2, attempts)
        assertEquals(1, counter.activeLeaseCountForTest())
        lease.close()
        assertEquals(1, stops)
        assertEquals(0, counter.activeLeaseCountForTest())
    }
}
