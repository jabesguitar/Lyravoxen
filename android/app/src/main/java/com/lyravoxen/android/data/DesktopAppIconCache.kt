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
    private val cache = LruCache<String, Drawable>(maxEntries.coerceAtLeast(1))
    private val semaphore = Semaphore(maxConcurrentTasks.coerceAtLeast(1))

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

    fun onTrimMemory(level: Int) {
        cache.trimToSize(MemoryPressurePolicy.targetIconCacheEntries(level, cache.maxSize()))
    }

    fun clear() {
        cache.evictAll()
    }
}
