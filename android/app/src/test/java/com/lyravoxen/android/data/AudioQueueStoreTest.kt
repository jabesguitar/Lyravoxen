package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class AudioQueueStoreTest {
    @Test
    fun encodeAndDecodePreserveQueueOrder() {
        val original = listOf("content://media/track-a", "content://media/track-b")
        assertEquals(original, AudioQueueStore.decode(AudioQueueStore.encode(original)))
    }

    @Test
    fun emptyAndWhitespaceEntriesAreIgnored() {
        assertEquals(emptyList<String>(), AudioQueueStore.decode(""))
        assertEquals(listOf("content://media/a"), AudioQueueStore.decode("\n content://media/a \n\n"))
    }

    @Test
    fun duplicateUrisAreRemovedWithoutReordering() {
        assertEquals(
            listOf("content://media/a", "content://media/b"),
            AudioQueueStore.decode(AudioQueueStore.encode(listOf("content://media/a", "content://media/a", "content://media/b")))
        )
    }

    @Test
    fun matchingRequiresSameItemsAndOrder() {
        val saved = listOf("content://media/a", "content://media/b")
        assertTrue(AudioQueueStore.matches(saved, saved))
        assertFalse(AudioQueueStore.matches(saved, listOf("content://media/b", "content://media/a")))
        assertFalse(AudioQueueStore.matches(saved, listOf("content://media/a")))
    }

    @Test
    fun appendDeduplicatesNewTracksAndPreservesExistingOrder() {
        assertEquals(listOf("a", "b", "c"), AudioQueueStore.append(listOf("a", "b"), listOf("b", "c", "a")))
    }

    @Test
    fun removeAtIgnoresInvalidIndicesAndRemovesOnlyRequestedTrack() {
        assertEquals(listOf("a", "c"), AudioQueueStore.removeAt(listOf("a", "b", "c"), 1))
        assertEquals(listOf("a", "b"), AudioQueueStore.removeAt(listOf("a", "b"), 8))
    }

    @Test
    fun moveReordersTracksWithoutLosingItems() {
        assertEquals(listOf("b", "c", "a"), AudioQueueStore.move(listOf("a", "b", "c"), 0, 2))
        assertEquals(listOf("a", "b", "c"), AudioQueueStore.move(listOf("a", "b", "c"), 8, 1))
    }

    @Test
    fun encodingIsStableAfterNormalization() {
        val raw = listOf(" content://media/a ", "", "content://media/b", "content://media/a")
        val normalized = AudioQueueStore.encode(raw)
        assertEquals("content://media/a\ncontent://media/b", normalized)
        assertEquals(normalized, AudioQueueStore.encode(AudioQueueStore.decode(normalized)))
    }
}
