package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ActivityScenario
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.LyravoxenApplication
import com.lyravoxen.android.MainActivity
import kotlinx.coroutines.async
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertEquals
import org.junit.Assert.assertSame
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LyravoxenAppGraphInstrumentedTest {

    @Test
    fun graphAndStoreInstancesSurviveMainActivityRecreation() {
        ActivityScenario.launch(MainActivity::class.java).use { scenario ->
            lateinit var originalGraph: LyravoxenAppGraph
            lateinit var originalLibraryStore: AndroidLibraryStore
            scenario.onActivity { activity ->
                originalGraph = (activity.application as LyravoxenApplication).graph
                originalLibraryStore = originalGraph.libraryStore
            }

            scenario.recreate()

            scenario.onActivity { activity ->
                val recreatedGraph = (activity.application as LyravoxenApplication).graph
                assertSame(originalGraph, recreatedGraph)
                assertSame(originalLibraryStore, recreatedGraph.libraryStore)
            }
        }
    }

    @Test
    fun offlineRefreshServicePublishesVerifiedSnapshotAndSurvivesActivityRecreation() {
        runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val application = context.applicationContext as LyravoxenApplication
        val graph = application.graph
        val service = graph.offlineLibraryRefreshService

        val first = service.refresh()
        assertSame(first, service.snapshots.value)
        assertEquals(first.copies, service.snapshots.value.copies)
        assertNotNull(first.refreshedAtMillis)

        val concurrent = coroutineScope {
            val one = async { service.refresh() }
            val two = async { service.refresh() }
            one.await() to two.await()
        }
        assertEquals(concurrent.second.copies, service.snapshots.value.copies)
        assertNotNull(service.snapshots.value.refreshedAtMillis)

        ActivityScenario.launch(MainActivity::class.java).use { scenario ->
            scenario.recreate()
            scenario.onActivity { activity ->
                val recreatedGraph = (activity.application as LyravoxenApplication).graph
                assertSame(graph, recreatedGraph)
                assertSame(service, recreatedGraph.offlineLibraryRefreshService)
                assertSame(service.snapshots, recreatedGraph.offlineLibraryRefreshService.snapshots)
            }
        }
        }
    }

    @Test
    fun manifestCreatesOneApplicationOwnedGraphAndStableDependencies() {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val application = context.applicationContext as LyravoxenApplication
        val graph = application.graph

        assertNotNull(graph)
        assertSame(graph, application.graph)
        assertSame(graph.libraryStore, application.graph.libraryStore)
        assertSame(graph.requestTokenVault, application.graph.requestTokenVault)
        assertSame(graph.remotePinVault, application.graph.remotePinVault)
        assertSame(graph.cloudRequestStore, application.graph.cloudRequestStore)
        assertSame(graph.preparedNextSongStore, application.graph.preparedNextSongStore)
        assertSame(graph.offlineRequestStore, application.graph.offlineRequestStore)
        assertSame(graph.offlineLibraryRefreshService, application.graph.offlineLibraryRefreshService)
        assertSame(graph.offlineLibraryRefreshService.snapshots, application.graph.offlineLibraryRefreshService.snapshots)
        assertSame(graph.desktopCommandReadiness, application.graph.desktopCommandReadiness)
        assertSame(graph.desktopCommandCoordinator, application.graph.desktopCommandCoordinator)
        assertTrue(graph.desktopCommandCoordinator.isRunning)
        assertSame(graph.remoteControlCommandExecutor, application.graph.remoteControlCommandExecutor)
    }
}
