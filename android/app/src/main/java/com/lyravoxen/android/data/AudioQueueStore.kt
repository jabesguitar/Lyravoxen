package com.lyravoxen.android.data

/**
 * Pure persistence and comparison rules for the SAF-backed local audio queue.
 * Keeping this independent of Android lets CI verify queue recovery without a device.
 */
object AudioQueueStore {
    private const val SEPARATOR = "\n"

    fun encode(uris: List<String>): String =
        uris.asSequence().map(String::trim).filter(String::isNotEmpty).distinct().joinToString(SEPARATOR)

    fun decode(value: String): List<String> =
        value.lineSequence().map(String::trim).filter(String::isNotEmpty).distinct().toList()

    fun matches(savedUris: List<String>, activeUris: List<String>): Boolean =
        savedUris == activeUris

    fun append(currentUris: List<String>, additions: List<String>): List<String> =
        decode(encode(currentUris + additions))

    fun removeAt(uris: List<String>, index: Int): List<String> =
        if (index !in uris.indices) uris else uris.filterIndexed { itemIndex, _ -> itemIndex != index }

    fun move(uris: List<String>, fromIndex: Int, toIndex: Int): List<String> {
        if (fromIndex !in uris.indices || toIndex !in uris.indices || fromIndex == toIndex) return uris
        return uris.toMutableList().apply {
            val item = removeAt(fromIndex)
            add(toIndex, item)
        }
    }
}
