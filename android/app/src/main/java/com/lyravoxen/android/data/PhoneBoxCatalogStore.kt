package com.lyravoxen.android.data

import android.content.Context
import android.util.AtomicFile
import org.json.JSONArray
import org.json.JSONObject
import java.io.File
import java.io.IOException

data class PhoneBoxCatalogReadResult(
    val isValid: Boolean,
    val entries: List<PhoneBoxCatalogEntry>,
    val error: String? = null
)

/**
 * App-private metadata catalog. It never deletes or moves content; a corrupt catalog blocks
 * mutations so that a damaged index cannot authorize cleanup of user data.
 */
class PhoneBoxCatalogStore(
    context: Context,
    fileName: String = DEFAULT_FILE_NAME
) {
    private val directory = File(context.applicationContext.filesDir, "phonebox")
    private val atomicFile: AtomicFile

    init {
        require(fileName.endsWith(".json") && !fileName.contains("/") && !fileName.contains("\\"))
        if (!directory.exists() && !directory.mkdirs()) {
            throw IOException("Unable to create PhoneBox metadata directory")
        }
        atomicFile = AtomicFile(File(directory, fileName))
    }

    @Synchronized
    fun read(): PhoneBoxCatalogReadResult {
        val baseFile = atomicFile.baseFile
        val backupFile = File(baseFile.path + ".bak")
        if (!baseFile.exists() && !backupFile.exists()) {
            return PhoneBoxCatalogReadResult(isValid = true, entries = emptyList())
        }
        return try {
            val root = atomicFile.openRead().bufferedReader(Charsets.UTF_8).use { JSONObject(it.readText()) }
            require(root.getInt("schemaVersion") == SCHEMA_VERSION) { "Unsupported PhoneBox catalog schema" }
            val array = root.getJSONArray("entries")
            val entries = ArrayList<PhoneBoxCatalogEntry>(array.length())
            val ids = HashSet<String>()
            for (index in 0 until array.length()) {
                val item = array.getJSONObject(index)
                val entry = PhoneBoxCatalogEntry(
                    id = item.getString("id"),
                    sha256 = item.optString("sha256"),
                    sizeBytes = item.getLong("sizeBytes"),
                    expiresAtEpochMs = item.getLong("expiresAtEpochMs"),
                    pinned = item.getBoolean("pinned"),
                    ownership = PhoneBoxContentOwnership.valueOf(item.getString("ownership")),
                    contentUri = item.optString("contentUri"),
                    displayName = item.optString("displayName"),
                    mimeType = item.optString("mimeType")
                )
                validate(entry)
                require(ids.add(entry.id)) { "Duplicate PhoneBox catalog id" }
                entries += entry
            }
            PhoneBoxCatalogReadResult(isValid = true, entries = entries)
        } catch (failure: Exception) {
            PhoneBoxCatalogReadResult(
                isValid = false,
                entries = emptyList(),
                error = failure.message ?: "PhoneBox catalog is unreadable"
            )
        }
    }

    @Synchronized
    @Throws(IOException::class)
    fun upsert(entry: PhoneBoxCatalogEntry) {
        validate(entry)
        val current = read()
        if (!current.isValid) throw IOException("PhoneBox catalog is corrupt; mutation blocked")
        val updated = current.entries.filterNot { it.id == entry.id } + entry
        write(updated)
    }

    @Synchronized
    @Throws(IOException::class)
    fun removeMetadata(id: String) {
        val current = read()
        if (!current.isValid) throw IOException("PhoneBox catalog is corrupt; mutation blocked")
        write(current.entries.filterNot { it.id == id })
    }


    /**
     * Replaces only entries owned by one app-defined namespace in a single atomic catalog write.
     * Existing pin state is retained for matching IDs; unrelated PhoneBox entries are untouched.
     */
    @Synchronized
    @Throws(IOException::class)
    fun replaceEntriesByIdPrefix(prefix: String, replacements: List<PhoneBoxCatalogEntry>) {
        require(prefix.isNotBlank()) { "Catalog namespace prefix must not be blank" }
        require(replacements.all { it.id.startsWith(prefix) }) {
            "Every replacement must belong to the requested catalog namespace"
        }
        replacements.forEach(::validate)
        require(replacements.map { it.id }.distinct().size == replacements.size) {
            "Duplicate replacement catalog id"
        }
        val current = read()
        if (!current.isValid) throw IOException("PhoneBox catalog is corrupt; namespace replacement blocked")
        val existingById = current.entries.associateBy { it.id }
        val preserved = replacements.map { incoming ->
            incoming.copy(pinned = existingById[incoming.id]?.pinned ?: incoming.pinned)
        }
        val updated = current.entries.filterNot { it.id.startsWith(prefix) } + preserved
        write(updated)
    }

    @Synchronized
    fun expiredManagedCopies(nowEpochMs: Long): List<PhoneBoxCatalogEntry> {
        val current = read()
        if (!current.isValid) throw IOException("PhoneBox catalog is corrupt; expiry query blocked")
        return PhoneBoxCatalogPolicy.eligibleForExpiry(current.entries, nowEpochMs)
    }

    private fun write(entries: List<PhoneBoxCatalogEntry>) {
        val root = JSONObject()
            .put("schemaVersion", SCHEMA_VERSION)
            .put("entries", JSONArray().apply {
                entries.forEach { entry ->
                    put(
                        JSONObject()
                            .put("id", entry.id)
                            .put("sha256", entry.sha256)
                            .put("sizeBytes", entry.sizeBytes)
                            .put("expiresAtEpochMs", entry.expiresAtEpochMs)
                            .put("pinned", entry.pinned)
                            .put("ownership", entry.ownership.name)
                            .put("contentUri", entry.contentUri)
                            .put("displayName", entry.displayName)
                            .put("mimeType", entry.mimeType)
                    )
                }
            })
        var stream: java.io.FileOutputStream? = null
        try {
            stream = atomicFile.startWrite()
            stream.write(root.toString().toByteArray(Charsets.UTF_8))
            atomicFile.finishWrite(stream)
        } catch (failure: Exception) {
            stream?.let { atomicFile.failWrite(it) }
            throw IOException("Unable to commit PhoneBox catalog", failure)
        }
    }

    private fun validate(entry: PhoneBoxCatalogEntry) {
        require(entry.id.isNotBlank()) { "Catalog id must not be blank" }
        require(entry.sizeBytes >= 0L) { "Catalog size must not be negative" }
        require(entry.expiresAtEpochMs >= 0L) { "Catalog expiry must not be negative" }
        require(entry.sha256.isEmpty() || entry.sha256.matches(Regex("^[0-9a-fA-F]{64}$"))) {
            "Catalog SHA-256 must be empty or 64 hex characters"
        }
    }

    private companion object {
        const val DEFAULT_FILE_NAME = "catalog.json"
        const val SCHEMA_VERSION = 1
    }
}
