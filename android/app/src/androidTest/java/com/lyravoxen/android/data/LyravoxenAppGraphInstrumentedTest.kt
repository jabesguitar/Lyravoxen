package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ActivityScenario
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.LyravoxenApplication
import com.lyravoxen.android.MainActivity
import org.junit.Assert.assertNotNull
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
