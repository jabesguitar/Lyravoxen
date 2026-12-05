package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.rule.ActivityTestRule
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.LyravoxenApplication
import com.lyravoxen.android.MainActivity
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertSame
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LyravoxenAppGraphInstrumentedTest {

    @get:Rule
    val activityRule = ActivityTestRule(MainActivity::class.java)

    @Test
    fun graphAndStoreInstancesSurviveMainActivityRecreation() {
        lateinit var originalGraph: LyravoxenAppGraph
        lateinit var originalLibraryStore: AndroidLibraryStore
        activityRule.runOnUiThread {
            originalGraph = (activityRule.activity.application as LyravoxenApplication).graph
            originalLibraryStore = originalGraph.libraryStore
        }

        activityRule.activity.recreate()

        activityRule.runOnUiThread {
            val recreatedGraph = (activityRule.activity.application as LyravoxenApplication).graph
            assertSame(originalGraph, recreatedGraph)
            assertSame(originalLibraryStore, recreatedGraph.libraryStore)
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
        assertSame(graph.desktopCommandReadiness, application.graph.desktopCommandReadiness)
        assertSame(graph.desktopCommandConsumer, application.graph.desktopCommandConsumer)
        assertSame(graph.remoteControlCommandExecutor, application.graph.remoteControlCommandExecutor)
    }
}
