package com.lyravoxen.android.data

import java.io.File

internal data class PhoneBoxInternalStoredFile(
    val name: String,
    val sizeBytes: Long,
    val lastModifiedMillis: Long
)

/**
 * Browser for files owned by PhoneBox Lite inside the app-private files directory.
 * It never enumerates SAF providers, external storage, cache files or user-selected originals.
 */
internal class PhoneBoxInternalStorageCatalog(
    rootDirectory: File
) {
    private val root = rootDirectory.canonicalFile

    init {
        if (!root.exists() && !root.mkdirs()) {
            throw IllegalStateException("PhoneBox internal storage directory could not be created")
        }
        require(root.isDirectory) { "PhoneBox internal storage path is not a directory" }
    }

    /**
     * Removes only PhoneBox's own hidden staging-name pattern in this private root.
     * Symlinks, directories, final files and unrelated hidden files are never touched.
     * Call only when no receive session is active.
     */
    fun cleanupAbandonedPartials(): Int = PhoneBoxInternalStagingLeaseRegistry.withLock {
        val stagingPattern = Regex("^\\..+\\.[A-Za-z0-9_-]{1,64}\\.partial$")
        var removed = 0
        root.listFiles().orEmpty().forEach { candidate ->
            val lexical = candidate.absoluteFile
            val canonical = runCatching { candidate.canonicalFile }.getOrNull() ?: return@forEach
            if (canonical != lexical || canonical.parentFile != root || !canonical.isFile) return@forEach
            if (!stagingPattern.matches(canonical.name)) return@forEach
            val uri = canonical.toURI().toString()
            if (PhoneBoxInternalStagingLeaseRegistry.isActiveLocked(uri)) return@forEach
            if (canonical.delete()) removed++
        }
        removed
    }

    fun list(): List<PhoneBoxInternalStoredFile> =
        root.listFiles().orEmpty()
            .mapNotNull { candidate ->
                val lexical = candidate.absoluteFile
                val file = runCatching { candidate.canonicalFile }.getOrNull() ?: return@mapNotNull null
                // Reject every symlink, including links that resolve to another file inside root.
                if (file != lexical || file.parentFile != root || !file.isFile || !isFinalManagedName(file.name)) return@mapNotNull null
                PhoneBoxInternalStoredFile(file.name, file.length(), file.lastModified())
            }
            .sortedWith(compareByDescending<PhoneBoxInternalStoredFile> { it.lastModifiedMillis }.thenBy { it.name })

    /** Resolves only a final managed direct-child file; hidden partials and symlink aliases are rejected. */
    fun resolveManagedFile(name: String): File? {
        if (!isFinalManagedName(name)) return null
        val file = safeChild(name) ?: return null
        return file.takeIf { it.isFile }
    }

    fun rename(currentName: String, newName: String): Boolean {
        if (!isFinalManagedName(currentName) || !isFinalManagedName(newName)) return false
        if (currentName == newName) return true
        val source = safeChild(currentName) ?: return false
        val target = safeChild(newName) ?: return false
        if (!source.isFile || target.exists()) return false
        return source.renameTo(target)
    }

    fun delete(name: String): Boolean {
        if (!isFinalManagedName(name)) return false
        val file = safeChild(name) ?: return false
        return file.isFile && file.delete()
    }

    private fun safeChild(name: String): File? {
        if (!isFinalManagedName(name)) return null
        val lexical = File(root, name).absoluteFile
        val file = runCatching { lexical.canonicalFile }.getOrNull() ?: return null
        return file.takeIf { it == lexical && it.parentFile == root }
    }

    private fun isFinalManagedName(name: String): Boolean =
        name.isNotBlank() &&
            name != "." &&
            name != ".." &&
            !name.startsWith(".") &&
            !name.endsWith(".partial", ignoreCase = true) &&
            name.toByteArray(Charsets.UTF_8).size <= 255 &&
            name.none { it.isISOControl() || it == '/' || it == '\\' }

    companion object {
        /** Canonical app-private directory shared by the PhoneBox Lite receiver and browser. */
        fun appPrivateRoot(filesDirectory: File): File = File(filesDirectory, "phonebox").canonicalFile
    }
}
