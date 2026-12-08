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
    /**
     * Mirrors the Windows coordinator: Online disables local lyric discovery, not local
     * validated-profile lookup. A profile may be reused only after exact fingerprint/revision checks.
     */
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
