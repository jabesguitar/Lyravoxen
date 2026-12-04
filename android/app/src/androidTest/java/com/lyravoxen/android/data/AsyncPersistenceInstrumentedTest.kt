package com.lyravoxen.android.data

import androidx.test.ext.junit.runners.AndroidJUnit4
import androidx.test.platform.app.InstrumentationRegistry
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.awaitAll
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AsyncPersistenceInstrumentedTest {
    private val context get() = InstrumentationRegistry.getInstrumentation().targetContext

    @Test
    fun libraryPreservesExistingSchemaAndSerializesConcurrentWrites() = runBlocking {
        val prefs = context.getSharedPreferences("lyravoxen_library", 0)
        prefs.edit().clear().commit()
        val store = AndroidLibraryStore(context)

        (0 until 24).map { index ->
            async(Dispatchers.Default) {
                store.save(
                    SavedSong(
                        id = "song-$index",
                        title = "Canção $index",
                        artist = "Ministério",
                        url = "https://example.org/$index",
                        lyrics = "Letra $index",
                        updatedAt = index.toLong(),
                        audioUris = ""
                    )
                )
            }
        }.awaitAll()

        val saved = store.all()
        assertEquals(24, saved.size)
        assertEquals(24, saved.map { it.id }.distinct().size)
        assertTrue(saved.all { it.title.startsWith("Canção ") })

        store.delete("song-7")
        assertEquals(23, store.all().size)
        assertTrue(store.all().none { it.id == "song-7" })
        assertTrue(prefs.getString("songs", "")!!.startsWith("["))
    }

    @Test
    fun cloudInboxKeepsDedupeAndVersionAcrossAsyncOperations() = runBlocking {
        val prefs = context.getSharedPreferences("lyravoxen_cloud_requests", 0)
        prefs.edit().clear().commit()
        val store = CloudRequestStore(context)
        val envelope = CloudRequestEnvelope(
            id = "cloud-message-1",
            text = "Pedido de músicas\n1. Graça - https://youtu.be/abcdefghijk",
            receivedAt = 1234L
        )
        val batch = CloudRequestBatch("version-1", listOf(envelope))

        assertEquals(1, store.merge(batch))
        assertEquals(0, store.merge(batch))
        store.setCloudVersion("version-1")
        assertEquals("version-1", store.cloudVersion())
        assertEquals(1, store.all().size)

        store.remove(store.all().single().id)
        assertTrue(store.all().isEmpty())
        assertEquals("version-1", store.cloudVersion())
    }
    @Test
    fun corruptPendingInboxFailsClosedAndPreservesOriginalBytes() = runBlocking {
        val prefs = context.getSharedPreferences("lyravoxen_cloud_requests", 0)
        prefs.edit().clear().putString("pending", "{corrupt-pending").putString("cloud_version", "version-before").commit()
        val store = CloudRequestStore(context)
        val original = prefs.getString("pending", null)

        assertTrue(runCatching { store.all() }.isFailure)
        assertTrue(runCatching {
            store.merge(CloudRequestBatch("version-after", listOf(
                CloudRequestEnvelope("cloud-message-2", "Canção - https://youtu.be/abcdefghijk", 2000L)
            )))
        }.isFailure)
        assertTrue(runCatching { store.remove("any-id") }.isFailure)
        assertEquals(original, prefs.getString("pending", null))
        assertEquals("version-before", store.cloudVersion())
    }

    @Test
    fun corruptSeenUrlIndexPreventsMergeAndPreservesInboxAndDeduplicationBytes() = runBlocking {
        val prefs = context.getSharedPreferences("lyravoxen_cloud_requests", 0)
        val existing = """[{"id":"existing","cloudId":"existing","group":"","name":"Existente","url":"https://youtu.be/abcdefghijk","receivedAt":1000,"rawText":""}]"""
        prefs.edit().clear().putString("pending", existing).putString("seen_urls", "[broken")
            .putString("cloud_version", "version-before").commit()
        val store = CloudRequestStore(context)
        val pendingBefore = prefs.getString("pending", null)
        val seenBefore = prefs.getString("seen_urls", null)

        assertTrue(runCatching {
            store.merge(CloudRequestBatch("version-after", listOf(
                CloudRequestEnvelope("cloud-message-3", "Outra - https://youtu.be/lmnopqrstuv", 2000L)
            )))
        }.isFailure)
        assertEquals(pendingBefore, prefs.getString("pending", null))
        assertEquals(seenBefore, prefs.getString("seen_urls", null))
        assertEquals("version-before", store.cloudVersion())
        assertEquals(1, runCatching { store.all().size }.getOrDefault(-1))
    }

}
