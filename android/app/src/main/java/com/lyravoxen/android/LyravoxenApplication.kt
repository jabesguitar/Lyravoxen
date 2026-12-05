package com.lyravoxen.android

import android.app.Application
import com.lyravoxen.android.data.LyravoxenAppGraph

/**
 * Owns process-lifetime Android dependencies shared by the phone and external desktop Activities.
 * It deliberately does not retain an Activity, View, Compose state, or UI callback.
 */
class LyravoxenApplication : Application() {
    lateinit var graph: LyravoxenAppGraph
        private set

    override fun onCreate() {
        super.onCreate()
        graph = LyravoxenAppGraph(applicationContext)
        graph.desktopCommandCoordinator.start()
    }
}
