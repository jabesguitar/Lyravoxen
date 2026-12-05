package com.lyravoxen.android.data

object LibraryFolderPolicy {
    fun folders(songs: List<SavedSong>): List<String> =
        songs.mapNotNull { it.folder.trim().takeIf(String::isNotBlank) }.distinct().sorted()

    /** null = all songs; empty string = unfiled; any other value = exact folder. */
    fun filter(songs: List<SavedSong>, selectedFolder: String?): List<SavedSong> = when (selectedFolder) {
        null -> songs
        "" -> songs.filter { it.folder.isBlank() }
        else -> songs.filter { it.folder.trim() == selectedFolder }
    }
}
