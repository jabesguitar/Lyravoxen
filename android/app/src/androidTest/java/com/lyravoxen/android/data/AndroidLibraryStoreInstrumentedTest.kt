package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.junit.runner.RunWith

@RunWith(AndroidJUnit4::class)
class AndroidLibraryStoreInstrumentedTest {
    private lateinit var context: Context

    @Before
    fun setUp() {
        context = ApplicationProvider.getApplicationContext()
        assertTrue(context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
            .edit().clear().commit())
    }

    @After
    fun tearDown() {
        context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
            .edit().clear().commit()
    }

    @Test
    fun saveAndReloadPreservesManualTitleAuthorInterpreterAndYoutubeUrlExactly() = runBlocking {
        val original = SavedSong(
            id = "manual-metadata",
            title = "  Título escolhido manualmente  ",
            artist = "Intérprete original",
            url = "https://www.youtube.com/watch?v=AbCdEf12345",
            lyrics = "Primeira estrofe",
            updatedAt = 1L,
            author = "Autor e compositor original",
            timingCuesMs = listOf(0L, 12_500L, -1L, 48_000L),
            leadOffsetMs = 1_500L,
            folder = "Culto de domingo"
        )

        val store = AndroidLibraryStore(context)
        store.save(original)
        val restored = store.all().single()

        assertEquals(original.title, restored.title)
        assertEquals(original.artist, restored.artist)
        assertEquals(original.author, restored.author)
        assertEquals(original.url, restored.url)
        assertEquals(original.lyrics, restored.lyrics)
        assertEquals(original.timingCuesMs, restored.timingCuesMs)
        assertEquals(original.leadOffsetMs, restored.leadOffsetMs)
        assertEquals(original.folder, restored.folder)
    }

    @Test
    fun readsLegacyLibraryRecordsWithoutAuthorAsEmpty() = runBlocking {
        val legacyJson = """[{"id":"legacy","title":"Canção antiga","artist":"Intérprete","url":"https://example.com","lyrics":"Letra","updatedAt":1}]"""
        assertTrue(context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
            .edit().putString("songs", legacyJson).commit())

        val restored = AndroidLibraryStore(context).all().single()

        assertEquals("Canção antiga", restored.title)
        assertEquals("Intérprete", restored.artist)
        assertEquals("", restored.author)
        assertEquals(emptyList<Long>(), restored.timingCuesMs)
        assertEquals(0L, restored.leadOffsetMs)
        assertEquals("", restored.folder)
    }
    @Test
    fun editingLoadedLocalSongKeepsItsIdAndDoesNotDuplicateWhenFolderChanges() = runBlocking {
        val store = AndroidLibraryStore(context)
        val original = SavedSong(
            id = "local-existing",
            title = "Canção local",
            artist = "Intérprete",
            url = "",
            lyrics = "Verso",
            updatedAt = 1L,
            folder = "Culto"
        )
        store.save(original)
        val loaded = store.all().single()

        store.save(loaded.copy(folder = "Jovens"))

        val refreshed = store.all()
        assertEquals(1, refreshed.size)
        assertEquals(loaded.id, refreshed.single().id)
        assertEquals("Jovens", refreshed.single().folder)
    }

}
