package com.lyravoxen.android.data

import android.content.Context

/** Persists the user's AI preparation mode in app-private SharedPreferences. */
class AiPreparationModeStore(context: Context) {
    private val preferences = context.applicationContext.getSharedPreferences(
        PREFERENCES_NAME,
        Context.MODE_PRIVATE
    )

    fun load(): AiPreparationMode =
        AiPreparationMode.parseOrDefault(preferences.getString(KEY_MODE, null))

    fun save(mode: AiPreparationMode): Boolean =
        preferences.edit().putString(KEY_MODE, mode.name).commit()

    private companion object {
        const val PREFERENCES_NAME = "ai_preparation"
        const val KEY_MODE = "mode"
    }
}
