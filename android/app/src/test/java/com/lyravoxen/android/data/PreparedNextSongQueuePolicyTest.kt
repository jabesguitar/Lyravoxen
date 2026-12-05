package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class PreparedNextSongQueuePolicyTest {
    private fun song(id: String, title: String = id) = PreparedNextSong(
        id = id, title = title, artist = "Intérprete $id",
        url = "https://www.youtube.com/watch?v=$id", createdAt = 1L
    )

    @Test
    fun enqueueAppendsWithoutReplacingExistingEntries() {
        assertEquals(listOf(song("a"), song("b")), PreparedNextSongQueuePolicy.enqueue(listOf(song("a")), song("b")))
    }

    @Test
    fun enqueueUpdatesExistingEntryInPlaceWithoutDuplicatingIt() {
        val updated = song("a", "Título corrigido")
        assertEquals(listOf(updated, song("b")), PreparedNextSongQueuePolicy.enqueue(listOf(song("a"), song("b")), updated))
    }

    @Test
    fun removeDeletesOnlyTheRequestedEntry() {
        assertEquals(listOf(song("a"), song("c")), PreparedNextSongQueuePolicy.remove(listOf(song("a"), song("b"), song("c")), "b"))
    }

    @Test
    fun moveReordersEntriesAndPreservesEveryItem() {
        assertEquals(listOf(song("b"), song("c"), song("a")), PreparedNextSongQueuePolicy.move(listOf(song("a"), song("b"), song("c")), 0, 2))
    }

    @Test
    fun invalidMoveLeavesQueueUnchanged() {
        val original = listOf(song("a"), song("b"))
        assertEquals(original, PreparedNextSongQueuePolicy.move(original, -1, 1))
        assertEquals(original, PreparedNextSongQueuePolicy.move(original, 0, 5))
    }
}
