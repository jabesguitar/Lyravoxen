package com.lyravoxen.android.data

import android.content.Context
import android.util.AtomicFile
import java.io.File
import java.io.IOException
import java.security.MessageDigest
import org.json.JSONArray
import org.json.JSONException
import org.json.JSONObject
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext

interface AiPreparationOutcomeCache {
    suspend fun read(request: AiPreparationRequest): AiPreparationOutcome?
    suspend fun write(request: AiPreparationRequest, outcome: AiPreparationOutcome, source: String)
}

/**
 * App-private, mode/version/revision-isolated cache for positive AI preparation outcomes.
 * AtomicFile protects against process death during writes; corrupt, stale or mismatched entries
 * are treated as cache misses and never applied to a different recording or lyric revision.
 */
class AndroidAiPreparationDiskCache(
    context: Context,
    private val engineVersion: String,
    private val ttlMillis: Long = DEFAULT_TTL_MILLIS,
    private val clock: () -> Long = System::currentTimeMillis
) : AiPreparationOutcomeCache {
    private val directory = File(context.applicationContext.filesDir, "ai-preparation-cache")
    private val gate = Mutex()

    init {
        require(engineVersion.isNotBlank())
        require(ttlMillis > 0)
    }

    override suspend fun read(request: AiPreparationRequest): AiPreparationOutcome? =
        gate.withLock {
            withContext(Dispatchers.IO) {
                val file = entryFile(request)
                if (!file.isFile) return@withContext null
                try {
                    val root = AtomicFile(file).openRead().bufferedReader(Charsets.UTF_8).use {
                        JSONObject(it.readText())
                    }
                    val now = clock()
                    if (root.optInt("schemaVersion", -1) != SCHEMA_VERSION ||
                        root.optString("cacheKey") != cacheKey(request) ||
                        root.optString("videoId") != request.videoId.trim() ||
                        root.optString("mode") != request.mode.name ||
                        root.optString("engineVersion") != engineVersion ||
                        root.optString("recordingFingerprint") != request.recordingFingerprint.orEmpty().trim() ||
                        root.optString("lyricsRevision") != request.lyricsRevision.orEmpty().trim() ||
                        root.optLong("expiresAtUtcEpochMillis", 0L) <= now
                    ) return@withContext null

                    val stage = runCatching {
                        AiPreparationStage.valueOf(root.optString("stage"))
                    }.getOrNull() ?: return@withContext null
                    if (stage != AiPreparationStage.Ready && stage != AiPreparationStage.NeedsReview)
                        return@withContext null

                    val cuesJson = root.optJSONArray("wordCues") ?: JSONArray()
                    val cues = ArrayList<WordCue>(cuesJson.length())
                    for (index in 0 until cuesJson.length()) {
                        val cue = cuesJson.optJSONObject(index) ?: return@withContext null
                        val wordCue = WordCue(
                            startSeconds = cue.optDouble("startSeconds", Double.NaN),
                            endSeconds = cue.optDouble("endSeconds", Double.NaN),
                            text = cue.optString("text"),
                            confidence = cue.optDouble("confidence", Double.NaN),
                            alignmentScore = if (cue.isNull("alignmentScore")) null
                                else cue.optDouble("alignmentScore", Double.NaN),
                            sectionId = cue.optString("sectionId"),
                            occurrenceId = cue.optString("occurrenceId"),
                            layer = cue.optString("layer")
                        )
                        if (!wordCue.isValid) return@withContext null
                        cues += wordCue
                    }
                    if (cues.isNotEmpty() && !WordCueTimelineValidator.isValid(cues)) return@withContext null

                    AiPreparationOutcome(
                        stage = stage,
                        wordCues = cues,
                        profileKey = root.optString("profileKey").takeIf { it.isNotBlank() },
                        message = root.optString("message").takeIf { it.isNotBlank() },
                        lyricsText = root.optString("lyricsText"),
                        title = root.optString("title"),
                        artist = root.optString("artist"),
                        source = root.optString("source")
                    )
                } catch (_: IOException) {
                    null
                } catch (_: JSONException) {
                    null
                } catch (_: SecurityException) {
                    null
                }
            }
        }

    override suspend fun write(
        request: AiPreparationRequest,
        outcome: AiPreparationOutcome,
        source: String
    ) {
        if (outcome.stage != AiPreparationStage.Ready &&
            outcome.stage != AiPreparationStage.NeedsReview
        ) return
        require(source.isNotBlank())
        require(outcome.wordCues.all { it.isValid })
        require(outcome.wordCues.isEmpty() || WordCueTimelineValidator.isValid(outcome.wordCues))

        gate.withLock {
            withContext(Dispatchers.IO) {
                if (!directory.exists() && !directory.mkdirs()) {
                    throw IOException("Could not create private AI cache directory.")
                }
                val now = clock()
                val root = JSONObject()
                    .put("schemaVersion", SCHEMA_VERSION)
                    .put("cacheKey", cacheKey(request))
                    .put("videoId", request.videoId.trim())
                    .put("mode", request.mode.name)
                    .put("source", source.trim())
                    .put("engineVersion", engineVersion)
                    .put("recordingFingerprint", request.recordingFingerprint.orEmpty().trim())
                    .put("lyricsRevision", request.lyricsRevision.orEmpty().trim())
                    .put("createdAtUtcEpochMillis", now)
                    .put("expiresAtUtcEpochMillis", now + ttlMillis)
                    .put("stage", outcome.stage.name)
                    .put("profileKey", outcome.profileKey.orEmpty())
                    .put("message", outcome.message.orEmpty())
                    .put("lyricsText", outcome.lyricsText)
                    .put("title", outcome.title)
                    .put("artist", outcome.artist)
                    .put("source", outcome.source)
                val cues = JSONArray()
                outcome.wordCues.forEach { cue ->
                    cues.put(
                        JSONObject()
                            .put("startSeconds", cue.startSeconds)
                            .put("endSeconds", cue.endSeconds)
                            .put("text", cue.text)
                            .put("confidence", cue.confidence)
                            .put("alignmentScore", cue.alignmentScore ?: JSONObject.NULL)
                            .put("sectionId", cue.sectionId)
                            .put("occurrenceId", cue.occurrenceId)
                            .put("layer", cue.layer)
                    )
                }
                root.put("wordCues", cues)

                val atomic = AtomicFile(entryFile(request))
                var stream: java.io.FileOutputStream? = null
                try {
                    stream = atomic.startWrite()
                    stream.write(root.toString().toByteArray(Charsets.UTF_8))
                    stream.flush()
                    stream.fd.sync()
                    atomic.finishWrite(stream)
                    stream = null
                } catch (error: Exception) {
                    stream?.let(atomic::failWrite)
                    throw error
                }
            }
        }
    }

    private fun entryFile(request: AiPreparationRequest): File =
        File(directory, cacheKey(request) + ".json")

    private fun cacheKey(request: AiPreparationRequest): String {
        val raw = request.deduplicationKey + "|" + engineVersion
        return MessageDigest.getInstance("SHA-256")
            .digest(raw.toByteArray(Charsets.UTF_8))
            .joinToString("") { byte -> (byte.toInt() and 0xff).toString(16).padStart(2, '0') }
    }

    companion object {
        const val SCHEMA_VERSION = 2
        const val DEFAULT_TTL_MILLIS = 30L * 24L * 60L * 60L * 1000L
    }
}
