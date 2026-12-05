package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import com.lyravoxen.android.LyravoxenApplication
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertSame
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class LyravoxenAppGraphInstrumentedTest {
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
