package com.lyravoxen.android.data

import android.content.ComponentName
import android.content.Context
import android.graphics.drawable.Drawable
import android.util.LruCache
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.sync.Semaphore
import kotlinx.coroutines.sync.withPermit
import kotlinx.coroutines.withContext

/**
 * Bounded icon cache. App metadata is discovered separately; icons load only for visible grid
 * items, with concurrency and retained entries limited by the detected hardware profile.
 */
class DesktopAppIconCache(
    context: Context,
    maxEntries: Int,
    maxConcurrentTasks: Int
) {
    private val packageManager = context.applicationContext.packageManager
    private var configuredMaxEntries = maxEntries.coerceAtLeast(1)
    private var lastTrimLevel: Int? = null
    private val cache = LruCache<String, Drawable>(configuredMaxEntries)
    private val semaphore = Semaphore(maxConcurrentTasks.coerceAtLeast(1))
    // Hardware tier is stable for this cache instance. Pressure disables optional icon work.

    suspend fun load(app: DesktopLaunchableApp): Drawable? = withContext(Dispatchers.IO) {
        cache.get(app.componentName) ?: semaphore.withPermit {
            cache.get(app.componentName) ?: runCatching {
                packageManager.getActivityIcon(ComponentName(app.packageName, app.activityName))
            }.getOrNull()?.also { drawable ->
                cache.put(app.componentName, drawable)
            }
        }
    }

    suspend fun preload(apps: List<DesktopLaunchableApp>) {
        apps.forEach { load(it) }
    }

    /** Restore the tier capacity after pressure; resize() changes the actual LruCache ceiling. */
    @Synchronized
    fun updateBudget(baseMaxEntries: Int, effectiveMaxEntries: Int, constrained: Boolean) {
        configuredMaxEntries = baseMaxEntries.coerceAtLeast(1)
        if (!constrained) lastTrimLevel = null
        val trimTarget = lastTrimLevel?.let {
            MemoryPressurePolicy.targetIconCacheEntries(it, configuredMaxEntries)
        } ?: configuredMaxEntries
        val target = if (constrained) {
            minOf(trimTarget, effectiveMaxEntries.coerceAtLeast(0))
        } else {
            trimTarget
        }
        resizeTo(target)
    }

    @Synchronized
    fun onTrimMemory(level: Int) {
        if (!MemoryPressurePolicy.shouldReduceOptionalWork(level) &&
            !MemoryPressurePolicy.shouldReleaseUiCaches(level)
        ) return
        lastTrimLevel = level
        resizeTo(MemoryPressurePolicy.targetIconCacheEntries(level, configuredMaxEntries))
    }

    @Synchronized
    fun onMemoryRecovered() {
        lastTrimLevel = null
        resizeTo(configuredMaxEntries)
    }

    private fun resizeTo(entries: Int) {
        if (entries <= 0) {
            cache.evictAll()
            // LruCache requires a positive maxSize; 1 is the smallest enforceable ceiling.
            cache.resize(1)
        } else {
            cache.resize(entries)
        }
    }

    internal fun maxSizeForTest(): Int = cache.maxSize()
    internal fun entryCountForTest(): Int = cache.size()

    fun clear() {
        cache.evictAll()
    }
}
