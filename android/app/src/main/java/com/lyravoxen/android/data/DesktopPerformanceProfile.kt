package com.lyravoxen.android.data

import android.app.ActivityManager
import android.content.Context
import android.os.Build
import android.os.PowerManager

/**
 * Runtime-selected UI/performance tier. The app remains one APK: display geometry and
 * hardware resource budget are independent decisions.
 */
enum class DesktopPerformanceTier {
    LITE,
    BALANCED,
    PREMIUM
}

data class DesktopPerformanceProfile(
    val tier: DesktopPerformanceTier,
    val lowRamDevice: Boolean,
    val totalRamMb: Int,
    val availableRamMb: Int,
    val lowMemory: Boolean,
    val memoryClassMb: Int,
    val largeMemoryClassMb: Int,
    val apiLevel: Int,
    val supportsWideGamut: Boolean,
    val reduceVisualEffects: Boolean,
    val preloadAppIcons: Boolean,
    val maxVisibleAppIcons:Int,
    val iconCacheEntries: Int,
    val maxConcurrentVisualTasks: Int,
    val deferNonEssentialWork: Boolean,
    val thermalPressure: Boolean
) {
    companion object {
        fun detect(context: Context): DesktopPerformanceProfile {
            val appContext = context.applicationContext
            val manager = appContext.getSystemService(Context.ACTIVITY_SERVICE) as ActivityManager
            val memoryInfo = ActivityManager.MemoryInfo().also(manager::`zÓšŠò"wè)
            val lowRam = manager.isLowRamDevice
            val memoryClass = manager.memoryClass
            val largeMemoryClass = manager.largeMemoryClass
            val apiLevel = Build.VERSION.SDK_INTˆ˜[ÚYÛ˜[ÈH\ÚİÜ\™Ø\™TÚYÛ˜[Êˆİ[˜[SXˆHY[[ÜR[™›Ëİ[Y[KÓYXšX]\Ê
KˆİÔ˜[Q]šXÙHHİÔ˜[KˆY[[ÜPÛ\ÜÓXˆHY[[ÜPÛ\ÜËˆ]˜Z[X›T˜[SXˆHY[[ÜR[™›Ë˜]˜Z[Y[KÓYXšX]\Ê
KˆİÓY[[ÜHHY[[ÜR[™›Ë›İÓY[[ÜKˆ\S]™[H\S]™[ˆ\›X[İ]\ÈH™XY\›X[İ]\Ê\ÛÛ^\S]™[
Kˆ\›X[XY›ÛÛHH™XY\›X[XY›ÛÛJ\ÛÛ^\S]™[
Bˆ
Bˆ˜[XÚ\Ú[ÛˆH\ÚİÜ\™›Ü›X[˜ÙTÛXŞKœ™\ÛÛ™JÚYÛ˜[ÊBˆ™]\›ˆ\ÚİÜ\™›Ü›X[˜ÙT›Ùš[JˆY\ˆHXÚ\Ú[Û‹Y\‹ˆİÔ˜[Q]šXÙHHİÔ˜[Kˆİ[˜[SXˆHÚYÛ˜[Ëİ[˜[SX‹ˆ]˜Z[X›T˜[SXˆHÚYÛ˜[Ë˜]˜Z[X›T˜[SX‹ˆİÓY[[ÜHHY[[ÜR[™›Ë›İÓY[[ÜKˆY[[ÜPÛ\ÜÓXˆHY[[ÜPÛ\ÜËˆ\™ÙSY[[ÜPÛ\ÜÓXˆH\™ÙSY[[ÜPÛ\ÜËˆ\S]™[H\S]™[ˆİ\ÜÕÚYQØ[]]H\S]™[HZ[•‘T”ÒSÓ—ĞÓÑTË“È	‰‚ˆ\ÛÛ^œ™\Ûİ\˜Ù\Ë˜ÛÛ™šYİ\˜][Û‹š\ÔØÜ™Y[•ÚYPÛÛÜ‘Ø[]]ˆ™YXÙUš\İX[Y™™XİÈHXÚ\Ú[Û‹˜YÙ]œ™YXÙUš\İX[Y™™XİËˆ™[ØY\XÛÛœÈHXÚ\Ú[Û‹˜YÙ]œ™[ØY\XÛÛœËˆX^š\ÚX›P\XÛÛœÈHXÚ\Ú[Û‹˜YÙ]›X^š\ÚX›P\XÛÛœËˆXÛÛØXÚQ[šY\ÈHXÚ\Ú[Û‹˜YÙ]šXÛÛØXÚQ[šY\ËˆX^ÛÛ˜İ\œ™[š\İX[\ÚÜÈHXÚ\Ú[Û‹˜YÙ]›X^ÛÛ˜İ\œ™[š\İX[\ÚÜËˆY™\“›Û‘\ÜÙ[X[ÛÜšÈHXÚ\Ú[Û‹˜YÙ]™Y™\“›Û‘\ÜÙ[X[ÛÜšËˆ\›X[™\Üİ\™HHXÚ\Ú[Û‹\›X[™\Üİ\™Bˆ
BˆB‚ˆš]˜]H[ˆÛ™ËÓYXšX]\Ê
Nˆ[Bˆ
\Ë˜ÛÙ\˜ÙP]X\İ

HÈQP’P–UJK˜ÛÙ\˜ÙP][Üİ
[“PVÕSQKÓÛ™Ê
JKÒ[

B‚ˆš]˜]H[ˆ™XY\›X[İ]\ÊÛÛ^ˆÛÛ^\S]™[ˆ[
Nˆ[ÈÂˆYˆ
\S]™[Z[•‘T”ÒSÓ—ĞÓÑTË”JH™]\›ˆ[ˆ™]\›ˆ[Ø]Ú[™ÈÂˆ
ÛÛ^™Ù]