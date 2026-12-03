package com.lyravoxen.android.data

import android.app.Presentation
import android.content.Context
import android.hardware.display.DisplayManager
import android.view.Display
import android.view.Gravity
import android.view.ViewGroup
import android.widget.FrameLayout
import android.widget.TextView
import android.graphics.Color
import android.graphics.Typeface

/** Saída independente para monitores que o Android expõe como presentation displays (inclui muitos docks/DeX). */
class ExternalProjectionController(private val context: Context) {
    private val displayManager = context.getSystemService(Context.DISPLAY_SERVICE) as DisplayManager
    private var presentation: LyricsPresentation? = null
    private var currentText: String = ""

    fun update(text: String) {
        currentText = text
        presentation?.updateText(text)
    }

    fun open(): String {
        if (presentation != null) {
            close()
            return "Tela de projeção externa fechada."
        }
        val display = displayManager.getDisplays(DisplayManager.DISPLAY_CATEGORY_PRESENTATION)
            .firstOrNull { it.state == Display.STATE_ON }
            ?: return "O Android não disponibilizou uma tela externa independente. Confira se o monitor/dock está em modo de área de trabalho estendida."
        return runCatching {
            presentation?.dismiss()
            LyricsPresentation(context, display).also {
                presentation = it
                it.show()
                it.updateText(currentText)
            }
            "Tela de projeção aberta no monitor externo."
        }.getOrElse { "Não foi possível abrir a projeção externa: ${it.message}" }
    }

    fun close() {
        runCatching { presentation?.dismiss() }
        presentation = null
    }

    private class LyricsPresentation(context: Context, display: Display) : Presentation(context, display) {
        private val appContext = context
        private lateinit var textView: TextView
        override fun onCreate(savedInstanceState: android.os.Bundle?) {
            super.onCreate(savedInstanceState)
            window?.setBackgroundDrawableResource(android.R.color.black)
            textView = TextView(appContext).apply {
                setTextColor(Color.WHITE)
                textSize = 34f
                typeface = Typeface.create("sans-serif", Typeface.BOLD)
                gravity = Gravity.CENTER
                setPadding(56, 40, 56, 40)
                text = ""
            }
            setContentView(FrameLayout(appContext).apply {
                addView(textView, FrameLayout.LayoutParams(ViewGroup.LayoutParams.MATCH_PARENT, ViewGroup.LayoutParams.MATCH_PARENT))
                setBackgroundColor(Color.BLACK)
            })
        }
        fun updateText(value: String) {
            if (::textView.isInitialized) textView.post { textView.text = value }
        }
    }
}
