package com.lyravoxen.android.data

/** App-owned text destinations supported by the phone companion input bridge. */
enum class DesktopWorkspaceTextField(val maxCharacters: Int) {
    SONG_TITLE(200),
    ARTIST(200),
    AUTHOR(200),
    SOURCE_URL(2_048),
    LYRIC_BODY(100_000),
    NEXT_SONG_QUERY(256),
    REQUEST_NAME(120),
    REQUEST_MESSAGE(2_000),
    BIBLE_REFERENCE(128),
    BIBLE_SEARCH(256),
    LIBRARY_SEARCH(256),
    LIBRARY_FOLDER(120)
}

/**
 * Fail-closed validation for typed text routed into Lyravoxen-owned workspace fields.
 * It deliberately does not trim, normalize, persist, or dispatch the supplied text.
 */
object DesktopWorkspaceFieldInputPolicy {
    fun accepts(
        field: DesktopWorkspaceTextField,
        workspaceActive: Boolean,
        fieldFocused: Boolean,
        text: CharSequence
    ): Boolean {
        if (!workspaceActive || !fieldFocused) return false
        return text.length <= field.maxCharacters
    }

    /** Returns the exact supplied value when accepted; no trimming or metadata rewriting. */
    fun acceptedText(
        field: DesktopWorkspaceTextField,
        workspaceActive: Boolean,
        fieldFocused: Boolean,
        text: CharSequence
    ): String? = if (accepts(field, workspaceActive, fieldFocused, text)) text.toString() else null

    /** Composition is allowed only while the exact destination remains focused and active. */
    fun acceptsComposition(
        field: DesktopWorkspaceTextField,
        workspaceActive: Boolean,
        fieldFocused: Boolean,
        composingText: CharSequence
    ): Boolean = accepts(field, workspaceActive, fieldFocused, composingText)
}
