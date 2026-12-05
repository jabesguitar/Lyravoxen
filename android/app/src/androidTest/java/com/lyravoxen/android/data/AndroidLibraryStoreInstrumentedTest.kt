package com.lyravoxen.android.data

import android.content.Context
import androidx.test.core.app.ApplicationProvider
import androidx.test.ext.junit.runners.AndroidJUnit4
import kotlinx.coroutines.runBlocking
import org.junit.After
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Assert.fail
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

    @Test
    fun loadingPreparedQueueSongAfterEditingDoesNotOverwritePreviousSong() = runBlocking {
        val store = AndroidLibraryStore(context)
        val original = SavedSong(
            id = "song-original",
            title = "Canção original",
            artist = "Intérprete A",
            url = "",
            lyrics = "Letra original",
            updatedAt = 1L
        )
        store.save(original)
        val loadedForEditing = store.all().single()

        val editingIdAfterQueueLoad = SavedSongIdentityPolicy.afterPreparedNextSongLoaded()
        val preparedId = SavedSongIdentityPolicy.resolve(editingIdAfterQueueLoad, "prepared-video-id", 200L)
        store.save(
            SavedSong(
                id = preparedId,
                title = "Canção da fila",
                artist = "Intérprete B",
                url = "https://www.youtube.com/watch?v=prepared-video-id",
                lyrics = "Nova letra",
                updatedAt = 200L
            )
        )

        val refreshed = store.all().associateBy { it.id }
        assertEquals(2, refreshed.size)
        assertEquals("Canção original", refreshed.getValue(loadedForEditing.id).title)
        assertEquals("Canção da fila", refreshed.getValue(preparedId).title)
    }

    @Test
    fun deletingCurrentlyEditedSongEndsEditBeforeNextSave() = runBlocking {
        val store = AndroidLibraryStore(context)
        val original = SavedSong(
            id = "song-to-delete",
            title = "Canção removida",
            artist = "Intérprete A",
            url = "",
            lyrics = "Letra antiga",
            updatedAt = 1L
        )
        store.save(original)
        val loadedForEditing = store.all().single()

        store.delete(loadedForEditing.id)
        val editingIdAfterDelete = SavedSongIdentityPolicy.afterSongDeleted(
            editingId = loadedForEditing.id,
            deletedSongId = loadedForEditing.id
        )
        val nextId = SavedSongIdentityPolicy.resolve(editingIdAfterDelete, "", 300L)
        store.save(
            SavedSong(
                id = nextId,
                title = "Nova música",
                artist = "Intérprete B",
                url = "",
                lyrics = "Nova letra",
                updatedAt = 300L
            )
        )

        val refreshed = store.all()
        assertEquals(1, refreshed.size)
        assertEquals("Nova música", refreshed.single().title)
        assertEquals("local-300", refreshed.single().id)
        assertTrue(refreshed.none { it.id == loadedForEditing.id })
    }


    @Test
    fun corruptLocalJsonBlocksReadsMutationsAndBackupWithoutChangingOriginalBytes() = runBlocking {
        val original = """[{"id":"kept","title":"Preservar","updatedAt":7},{"id":"broken"}]"""
        val prefs = context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
        assertTrue(prefs.edit().putString("songs", original).commit())
        val store = AndroidLibraryStore(context)

        assertTrue(runCatching { store.all() }.isFailure)
        assertTrue(runCatching { store.save(SavedSong("new", "Nova", "", "", "", 1L)) }.isFailure)
        assertTrue(runCatching { store.delete("kept") }.isFailure)
        assertTrue(runCatching { store.mergeBackup(LibraryBackupCodec.encode(emptyList(), 10L)) }.isFailure)
        assertTrue(runCatching { store.exportBackup() }.isFailure)
        assertEquals(original, prefs.getString("songs", null))
    }

    @Test
    fun backupExportAndMergeAreAtomicAndLocalWinsTimestampTie() = runBlocking {
        val store = AndroidLibraryStore(context)
        store.save(SavedSong(
            id = "same", title = "Local", artist = "Intérprete", url = "", lyrics = "Verso",
            updatedAt = 1L, author = "Autor", timingCuesMs = listOf(0L, 12_000L),
            leadOffsetMs = 500L, folder = "Culto"
        ))
        val exported = store.exportBackup()
        val decoded = LibraryBackupCodec.decode(exported)
        assertEquals(1, decoded.size)
        assertEquals("Autor", decoded.single().author)
        assertEquals(listOf(0L, 12_000L), decoded.single().timingCuesMs)
        assertEquals("Culto", decoded.single().folder)

        val imported = LibraryBackupCodec.encode(
            listOf(
                decoded.single().copy(title = "Backup empatado"),
                SavedSong("new", "Nova", "Intérprete B", "", "Letra", 50L, folder = "Jovens")
            ),
            exportedAt = 100L
        )
        val result = store.mergeBackup(imported)
        assertEquals(1, result.added)
        assertEquals(0, result.updated)
        assertEquals(1, result.unchanged)
        assertEquals("Local", result.songs.single { it.id == "same" }.title)
        assertEquals(2, store.all().size)
    }

    @Test
    fun invalidBackupDoesNotChangeLocalLibrary() = runBlocking {
        val store = AndroidLibraryStore(context)
        store.save(SavedSong("keep", "Local", "", "", "", 1L))
        val prefs = context.getSharedPreferences("lyravoxen_library", Context.MODE_PRIVATE)
        val before = prefs.getString("songs", null)
        assertTrue(runCatching { store.mergeBackup("{not-json") }.isFailure)
        assertEquals(before, prefs.getString("songs", null))
        assertEquals("Local", store.all().single().title)
    }


    @Test
    fun newerImportedBackupReplacesLocalRecordAndReportsUpdatedCount() = runBlocking {
        val store = AndroidLibraryStore(context)
        store.save(SavedSong(
            id = "same", title = "Local antigo", artist = "Intérprete A", url = "", lyrics = "Verso antigo",
            updatedAt = 1L, author = "Autor antigo", timingCuesMs = listOf(0L), folder = "Culto"
        ))
        val newer = SavedSong(
            id = "same", title = "Backup novo", artist = "Intérprete B", url = "https://youtu.be/abcdefghijk",
            lyrics = "Verso novo", updatedAt = Long.MAX_VALUE - 1L, author = "Autor novo",
            timingCuesMs = listOf(0L, 15_000L), leadOffsetMs = 1_000L, folder = "Jovens",
            audioUris = "content://media/external/audio/77"
        )
        val result = store.mergeBackup(LibraryBackupCodec.encode(listOf(newer), exportedAt = 100L))
        assertEquals(0, result.added)
        assertEquals(1, result.updated)
        assertEquals(0, result.unchanged)
        assertEquals(newer.copy(updatedAt = result.songs.single().updatedAt), result.songs.single())
        assertEquals(newer.title, store.all().single().title)
    }

}
