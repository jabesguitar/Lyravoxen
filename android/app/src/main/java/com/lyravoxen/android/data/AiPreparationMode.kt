package com.lyravoxen.android.data

enum class AiPreparationMode {
    Offline,
    Hybrid,
    Online;

    companion object {
        fun parseOrDefault(value: String?): AiPreparationMode =
            values().firstOrNull { it.name.equals(value?.trim(), ignoreCase = true) } ?: Hybrid
    }
}

data class AiPreparationLookupPlan(
    val allowLocalLyricsLookup: Boolean,
    val allowLocalProfileLookup: Boolean,
    val allowNetworkLookup: Boolean,
    val localFirst: Boolean
)

/** Explicit network policy: Offline can never fall through to an online lookup. */
object AiPreparationModePolicy {
    fun plan(mode: AiPreparationMode): AiPreparationLookupPlan = when (mode) {
        AiPreparationMode.Offline -> AiPreparationLookupPlan(
            allowLocalLyricsLookup = true,
            allowLocalProfileLookup = true,
            allowNetworkLookup = false,
            localFirst = true
        )
        AiPreparationMode.Hybrid -> AiPreparationLookupPlan(
            allowLocalLyricsLookup = true,
            allowLocalProfileLookup = true,
            allowNetworkLookup = true,
            localFirst = true
        )
        AiPreparationMode.Online -> AiPreparationLookupPlan(
            allowLocalLyricsLookup = false,
            allowLocalProfileLookup = true,
            allowNetworkLookup = true,
            localFirst = false
        )
    }
}
