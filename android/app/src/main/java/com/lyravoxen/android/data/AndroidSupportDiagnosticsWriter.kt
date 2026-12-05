package com.lyravoxen.android.data

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import java.io.IOException
import java.io.OutputStream

/**
 * Writes the user-selected support document off the main thread.
 * The opener is invoked on Dispatchers.IO so ContentResolver providers cannot block UI.
 */
internal object AndroidSupportDiagnosticsWriter {
    suspend fun write(
        report: String,
        openOutputStream: () -> OutputStream?
    ) {
        withContext(Dispatchers.IO) {
            val output = openOutputStream()
                ?: throw IOException("Não foi possível abrir o destino selecionado.")
            output.use { stream ->
                stream.write(report.toByteArray(Charsets.UTF_8))
                stream.flush()
            }
        }
    }
}
