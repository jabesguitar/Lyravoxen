package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Test

class PreparedNextSongStoreInstrumentedTest {
    @Test
    fun queuePersistsManualMetadataAndOrderAcrossStoreInstances() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        context.getSharedPreferences("lyravoxen_prepared_next_queue", Context.MODE_PRIVATE)
            .edit().clear().commit()
        val first = PreparedNextSong(
            id = "video-a", title = "Título manual exato", artist = "Intérprete manual",
            url = "https://youtu.be/abcdefghijk", createdAt = 10L
        )
        val second = PreparedNextSong(
            id = "video-b", title = "Outra música", artist = "",
            url = "https://www.youtube.com/watch?v=lmnopqrstuv", createdAt = 20L
        )

        val store = PreparedNextSongStore(context)
        store.enqueue(first)
        store.enqueue(second)
        store.move(1, 0)

        val reopened = PreparedNextSongStore(context)
        assertEquals(listOf(second, first), reopened.all())
        reopened.remove(second.id)
        assertEquals(listOf(first), PreparedNextSongStore(context).all())
    }
}
