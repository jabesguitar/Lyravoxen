package com.lyravoxen.android.data

import java.net.URI
import java.net.URLDecoder
import java.nio.charset.StandardCharsets

data class AiPreparationProfileMatch(
    val profileKey: String,
    val recordingFingerprint: String,
    val lyricsRevision: String,
    val wordCues: List<WordCue>,
    val validated: Boolean,
    val candidateCount: Int = 1
)

/** Resolves only unambiguous exact YouTube IDs from saved library entries. */
object SavedSongLookupPolicy {
    fun findByVideoId(songs: List<SavedSong>, videoId: String): SavedSong? {
        if (videoId.isBlank()) return null
        val matches = songs.filter { song ->
            song.id == videoId || extractVideoId(song.url) == videoId
        }
        return matches.singleOrNull()
    }

    fun extractVideoId(rawUrl: String): String? {
        val uri = runCatching { URI(rawUrl.trim()) }.getOrNull() ?: return null
        val host = uri.host?.lowercase() ?: return null
        val allowedHosts = setOf(
            "youtu.be", "youtube.com", "www.youtube.com",
            "m.youtube.com", "music.youtube.com", "youtube-nocookie.com",
            "www.youtube-nocookie.com"
        )
        if (host !in allowedHosts) return null

        if (host == "youtu.be") {
            return uri.path.trim('/').substringBefore('/').takeIf(::isVideoId)
        }

        val queryId = uri.rawQuery.orEmpty().split('&').firstNotNullOfOrNull { pair ->
            val key = pair.substringBefore('=')
            if (key != "v") null
            else URLDecoder.decode(pair.substringAfter('=', ""), StandardCharsets.UTF_8.name())
        }
        if (queryId != null && isVideoId(queryId)) return queryId

        val segments = uri.path.split('/').filter(String::isNotBlank)
        val marker = segments.indexOfFirst { it in setOf("embed", "shorts", "live") }
        return segments.getOrNull(marker + 1)?.takeIf { marker >= 0 && isVideoId(it) }
    }

    private fun isVideoId(value: String): Boolean =
        value.length == 11 && value.all { it.isLetterOrDigit() || it == '_' || it == '-' }
}

/** Uses the prepared-next queue for metadata only; queue entries do not imply lyrics are available. */
object PreparedNextSongLookupPolicy {
    fun findByVideoId(items: List<PreparedNextSong>, videoId: String): PreparedNextSong? {
        if (videoId.isBlank()) return null
        val matches = items.filter { item ->
            item.id == videoId || SavedSongLookupPolicy.extractVideoId(item.url) == videoId
        }
        return matches.singleOrNull()
    }
}

/**
 * Bridges the Windows preparation contract to Android's real local library and prepared-next queue.
 * Online and profile providers are injected separately; absent providers fail closed and never
 * pretend that a queued URL or an unvalidated profile is a lyric match.
 */
class AndroidLibraryAiPreparationPipeline(
    private val loadLibrary: suspend () -> List<SavedSong>,
    private val loadPreparedQueue: suspend () -> List<PreparedNextSong>,
    private val findLocalProfile: suspend (AiPreparationRequest) -> AiPreparationProfileMatch?,
    private val findOnlineLyrics: suspend (AiPreparationRequest) -> AiPreparationOutcome?
) : AiPreparationPipeline {
    override suspend fun execute(
        request: AiPreparationRequest,
        lookupPlan: AiPreparationLookupPlan,
        publishStage: (AiPreparationStage, String?) -> Unit
    ): AiPreparationOutcome {
        var savedSong: SavedSong? = null
        var queuedSong: PreparedNextSong? = null

        if (lookupPlan.allowLocalLyricsLookup) {
            publishStage(AiPreparationStage.FindingLyrics, "Consultando a biblioteca local do Lyravoxen.")
            savedSong = SavedSongLookupPolicy.findByVideoId(loadLibrary(), request.videoId)
            if (savedSong != null && savedSong.lyrics.isNotBlank()) {
                publishStage(AiPreparationStage.LookingUpProfile, "Verificando perfil de sincronização local validado.")
                val profile = findLocalProfile(request)
                if (isExactValidatedProfile(profile, request)) {
                    return AiPreparationOutcome(
                        stage = AiPreparationStage.Ready,
                        wordCues = profile!!.wordCues,
                        profileKey = profile.profileKey,
                        message = "Letra e perfil Validated exatos encontrados na biblioteca local.",
                        lyricsText = savedSong.lyrics,
                        title = savedSong.title,
                        artist = savedSong.artist,
                        source = "local-library"
                    )
                }
                return AiPreparationOutcome(
                    stage = AiPreparationStage.NeedsReview,
                    wordCues = emptyList(),
                    profileKey = profile?.profileKey,
                    message = if (profile == null)
                        "Letra local encontrada; sincronização ainda precisa de revisão."
                    else "Letra local encontrada; perfil semelhante não corresponde exatamente ao áudio e à revisão.",
                    lyricsText = savedSong.lyrics,
                    title = savedSong.title,
                    artist = savedSong.artist,
                    source = "local-library"
                )
            }
        }

        publishStage(AiPreparationStage.LookingUpProfile,
            "Consultando perfis locais validados, independentemente do modo.")
        val exactProfile = findLocalProfile(request)
        if (isExactValidatedProfile(exactProfile, request)) {
            return AiPreparationOutcome(
                stage = AiPreparationStage.Ready,
                wordCues = exactProfile!!.wordCues,
                profileKey = exactProfile.profileKey,
                message = "Perfil Validated exato recuperado da gravação local.",
                title = savedSong?.title.orEmpty(),
                artist = savedSong?.artist.orEmpty(),
                source = "local-profile"
            )
        }

        queuedSong = PreparedNextSongLookupPolicy.findByVideoId(
            loadPreparedQueue(), request.videoId
        )

        if (lookupPlan.allowNetworkLookup) {
            publishStage(AiPreparationStage.FindingLyrics,
                if (lookupPlan.localFirst) "Nenhuma letra local exata; consultando provedor online."
                else "Modo online; consultando provedor online e preservando perfis locais.")
            val online = findOnlineLyrics(request)
            if (online != null) {
                return online.copy(
                    title = online.title.ifBlank { queuedSong?.title.orEmpty() },
                    artist = online.artist.ifBlank { queuedSong?.artist.orEmpty() },
                    source = online.source.ifBlank { "online-catalog" }
                )
            }
        }

        return AiPreparationOutcome(
            stage = AiPreparationStage.NeedsReview,
            profileKey = exactProfile?.profileKey,
            message = if (lookupPlan.allowNetworkLookup)
                "Nenhuma fonte autorizada retornou letra; revisão manual necessária."
            else "Modo offline: nenhuma letra local correspondente foi encontrada.",
            title = queuedSong?.title.orEmpty(),
            artist = queuedSong?.artist.orEmpty(),
            source = if (lookupPlan.allowNetworkLookup) "online-miss" else "offline-miss"
        )
    }

    private fun isExactValidatedProfile(
        profile: AiPreparationProfileMatch?,
        request: AiPreparationRequest
    ): Boolean = profile != null &&
        profile.validated &&
        profile.recordingFingerprint.isNotBlank() &&
        profile.lyricsRevision.isNotBlank() &&
        request.recordingFingerprint.isNullOrBlank().not() &&
        request.lyricsRevision.isNullOrBlank().not() &&
        profile.recordingFingerprint == request.recordingFingerprint &&
        profile.lyricsRevision == request.lyricsRevision &&
        profile.wordCues.isNotEmpty() &&
        WordCueTimelineValidator.isValid(profile.wordCues)
}
