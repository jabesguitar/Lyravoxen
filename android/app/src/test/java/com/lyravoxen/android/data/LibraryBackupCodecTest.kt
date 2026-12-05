package com.lyravoxen.android.data

import org.json.JSONArray
import org.json.JSONObject
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertThrows
import org.junit.Assert.assertTrue
import org.junit.Test

class LibraryBackupCodecTest {
    private fun song(
        id: String,
        updatedAt: Long = 10L,
        title: String = "Título manual",
        folder: String = "Culto",
        author: String = "Autor manual"
    ) = SavedSong(
        id = id,
        title = title,
        artist = "Intérprete manual",
        url = "https://youtu.be/abcdefghijk",
        lyrics = "Verso 1\nRefrão",
        updatedAt = updatedAt,
        audioUris = "content://media/external/audio/42",
        author = author,
        timingCuesMs = listOf(0L, 12_500L),
        leadOffsetMs = 750L,
        folder = folder
    )

    @Test
    fun roundTripPreservesManualMetadataTimingFolderAndAudioReferences() {
        val original = listOf(song("one"), song("two", updatedAt = 20L, folder = "Jovens"))
        val decoded = LibraryBackupCodec.decode(LibraryBackupCodec.encode(original, exportedAt = 100L))
        assertEquals(original, decoded)
    }

    @Test
    fun rejectsUnsupportedVersionBeforeReturningAnyRecords() {
        val backup = JSONObject(LibraryBackupCodec.encode(listOf(song("one")), 100L))
            .put("version", LibraryBackupCodec.CURRENT_VERSION + 1)
        assertThrows(IllegalArgumentException::class.java) {
            LibraryBackupCodec.decode(backup.toString())
        }
    }

    @Test
    fun rejectsDuplicateIdsAndInvalidTimingWithoutPartialDecode() {
        val duplicate = JSONObject(LibraryBackupCodec.encode(listOf(song("one")), 100L))
        val items = duplicate.getJSONArray("songs")
        items.put(items.getJSONObject(0).let { JSONObject(it.toString()) })
        assertThrows(IllegalArgumentException::class.java) {
            LibraryBackupCodec.decode(duplicate.toString())
        }

        val invalidTiming = JSONObject(LibraryBackupCodec.encode(listOf(song("two")), 100L))
        invalidTiming.getJSONArray("songs").getJSONObject(0).put("leadOffsetMs", 9_999L)
        assertThrows(IllegalArgumentException::class.java) {
            LibraryBackupCodec.decode(invalidTiming.toString())
        }
    }

    @Test
    fun mergeAddsNewSongsAndKeepsNewerLocalRecordOnConflict() {
        val local = listOf(song("same", updatedAt = 30L, title = "Local mais recente"))
        val incoming = listOf(song("same", updatedAt = 20L, title = "Backup antigo"), song("new", 15L))
        val merged = LibraryBackupCodec.merge(local, incoming)
        assertEquals(2, merged.size)
        assertEquals("Local mais recente", merged.first { it.id == "same" }.title)
        assertEquals("new", merged.first { it.id == "new" }.id)
        assertEquals("Local mais recente", local.single().title)
    }

    @Test
    fun newerImportedRecordReplacesOlderLocalRecord() {
        val merged = LibraryBackupCodec.merge(
            listOf(song("same", updatedAt = 10L, title = "Local antigo")),
            listOf(song("same", updatedAt = 20L, title = "Backup novo"))
        )
        assertEquals("Backup novo", merged.single().title)
    }

    @Test
    fun localRecordWinsWhenImportedTimestampIsEqual() {
        val merged = LibraryBackupCodec.merge(
            listOf(song("same", updatedAt = 20L, title = "Local")),
            listOf(song("same", updatedAt = 20L, title = "Backup"))
        )
        assertEquals("Local", merged.single().title)
    }


    @Test
    fun rejectsWrongFieldTypesAndMissingExportTimestampBeforeReturningSongs() {
        val valid = JSONObject(LibraryBackupCodec.encode(listOf(song("valid", updatedAt = 1L)), exportedAt = 10L))
        val wrongId = JSONObject(valid.toString()).apply {
            getJSONArray("songs").getJSONObject(0).put("id", 123)
        }
        assertTrue(runCatching { LibraryBackupCodec.decode(wrongId.toString()) }.isFailure)

        val wrongCue = JSONObject(valid.toString()).apply {
            getJSONArray("songs").getJSONObject(0).put("timingCuesMs", JSONArray().put("1500"))
        }
        assertTrue(runCatching { LibraryBackupCodec.decode(wrongCue.toString()) }.isFailure)

        val missingExportedAt = JSONObject(valid.toString()).apply { remove("exportedAt") }
        assertTrue(runCatching { LibraryBackupCodec.decode(missingExportedAt.toString()) }.isFailure)
    }

}
