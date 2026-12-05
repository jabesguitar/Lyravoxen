package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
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

    @Test
    fun corruptQueueBlocksReadAndEveryMutationWithoutChangingOriginalBytes() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val prefs = context.getSharedPreferences("lyravoxen_prepared_next_queue", Context.MODE_PRIVATE)
        val original = """[{"id":"good","title":"Boa","artist":"","url":"https://youtu.be/abcdefghijk","createdAt":1},{"id":"broken"}]"""
        prefs.edit().putString("songs", original).commit()
        val store = PreparedNextSongStore(context)

        assertTrue(runCatching { store.all() }.isFailure)
        assertTrue(runCatching {
            store.enqueue(PreparedNextSong("new", "Nova", "", "https://youtu.be/lmnopqrstuv", 2L))
        }.isFailure)
        assertTrue(runCatching { store.remove("good") }.isFailure)
        assertTrue(runCatching { store.move(0, 1) }.isFailure)
        assertEquals(original, prefs.getString("songs", null))
        prefs.edit().clear().commit()
        Unit
    }

    @Test
    fun duplicateIdsAndMalformedRootAreRejectedWithoutRepairingQueue() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val prefs = context.getSharedPreferences("lyravoxen_prepared_next_queue", Context.MODE_PRIVATE)
        val duplicate = """[{"id":"same","title":"A","artist":"","url":"https://youtu.be/abcdefghijk","createdAt":1},{"id":"same","title":"B","artist":"","url":"https://youtu.be/lmnopqrstuv","createdAt":2}]"""
        prefs.edit().putString("songs", duplicate).commit()
        val store = PreparedNextSongStore(context)
        assertTrue(runCatching { store.all() }.isFailure)
        assertEquals(duplicate, prefs.getString("songs", null))
        val malformed = "{invalid"
        prefs.edit().putString("songs", malformed).commit()
        assertTrue(runCatching { store.enqueue(PreparedNextSong("new", "Nova", "", "https://youtu.be/lmnopqrstuv", 3L)) }.isFailure)
        assertEquals(malformed, prefs.getString("songs", null))
        prefs.edit().clear().commit()
        Unit
    }

    @Test
    fun legacyQueueWithoutCreatedAtRemainsReadableAndCanBeMutated() = runBlocking {
        val context = ApplicationProvider.getApplicationContext<Context>()
        val prefs = context.getSharedPreferences("lyravoxen_prepared_next_queue", Context.MODE_PRIVATE)
        val legacy = """[{"id":"legacy","title":"Antiga","artist":"","url":"https://youtu.be/abcdefghijk"}]"""
        prefs.edit().putString("songs", legacy).commit()
        val store = PreparedNextSongStore(context)

        assertEquals(0L, store.all().single().createdAt)
        val updated = store.enqueue(PreparedNextSong("new", "Nova", "", "https://youtu.be/lmnopqrstuv", 2L))
        assertEquals(listOf("legacy", "new"), updated.map { it.id })
        assertEquals(0L, updated.first().createdAt)
        prefs.edit().clear().commit()
        Unit
    }

}
