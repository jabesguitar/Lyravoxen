package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class LibraryFolderPolicyTest {
    private fun song(id: String, folder: String = "") = SavedSong(
        id = id, title = id, artist = "", url = "", lyrics = "", updatedAt = 1L, folder = folder
    )

    @Test
    fun foldersAreDistinctSortedAndIgnoreBlankNames() {
        assertEquals(listOf("Culto", "Jovens"), LibraryFolderPolicy.folders(
            listOf(song("a", "Jovens"), song("b", "Culto"), song("c", "Jovens"), song("d", "  "))
        ))
    }

    @Test
    fun filtersAllUnfiledAndSelectedFolderWithoutLosingItems() {
        val songs = listOf(song("a"), song("b", "Culto"), song("c", "Jovens"))
        assertEquals(songs, LibraryFolderPolicy.filter(songs, null))
        assertEquals(listOf(songs[0]), LibraryFolderPolicy.filter(songs, ""))
        assertEquals(listOf(songs[1]), LibraryFolderPolicy.filter(songs, "Culto"))
    }
}
