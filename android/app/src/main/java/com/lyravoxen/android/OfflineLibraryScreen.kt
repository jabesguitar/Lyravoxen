package com.lyravoxen.android

import android.content.Intent
import android.net.Uri
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.lyravoxen.android.data.OfflineRequestCopy
import java.io.File
import java.text.DateFormat
import java.util.Date
import java.util.Locale

/**
 * Standalone offline library UI, independent from the cloud inbox.
 * Removing a local copy never changes the original request.
 */
@Composable
internal fun OfflineLibraryScreen(
    copies: List<OfflineRequestCopy>,
    warning: String,
    playingPath: String?,
    onPlay: (OfflineRequestCopy) -> Unit,
    onRemove: (OfflineRequestCopy) -> Unit
) {
    val context = LocalContext.current
    Column(verticalArrangement = Arrangement.spacedBy(12.dp)) {
        Text(
            text = "BIBLIOTECA OFFLINE",
            style = MaterialTheme.typography.titleMedium,
            fontWeight = FontWeight.Bold,
            color = MaterialTheme.colorScheme.primary
        )
        Text(
            text = "Cópias de áudio armazenadas neste aparelho. A biblioteca é independente dos pedidos recebidos.",
            style = MaterialTheme.typography.bodySmall
        )
        if (warning.isNotBlank()) {
            Text(
                text = "Atenção: $warning. Os arquivos preservados não foram descartados.",
                color = MaterialTheme.colorScheme.error,
                style = MaterialTheme.typography.bodySmall
            )
        }
        if (copies.isEmpty()) {
            Card(
                modifier = Modifier.fillMaxWidth(),
                colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surfaceVariant)
            ) {
                Column(Modifier.padding(16.dp), verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("Nenhuma cópia offline disponível", fontWeight = FontWeight.SemiBold)
                    Text("Na aba Pedidos, use Baixar offline ou Importar MP3/WAV.")
                }
            }
        } else {
            LazyColumn(verticalArrangement = Arrangement.spacedBy(9.dp)) {
                items(copies, key = { it.localPath }) { entry ->
                    val localFile = File(entry.localPath)
                    val exists = localFile.isFile
                    val date = DateFormat.getDateTimeInstance(DateFormat.SHORT, DateFormat.SHORT)
                    val savedAt = date.format(Date(entry.savedAt))
                    val expiresAt = date.format(Date(entry.expiresAt))
                    val format = entry.mimeType.substringBefore(";").ifBlank { "Áudio" }
                    val sizeMb = entry.sizeBytes.toDouble() / (1024.0 * 1024.0)
                    Card(
                        modifier = Modifier.fillMaxWidth(),
                        colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surfaceVariant)
                    ) {
                        Column(Modifier.padding(14.dp), verticalArrangement = Arrangement.spacedBy(7.dp)) {
                            Text(entry.title.ifBlank { "Áudio sem título" }, fontWeight = FontWeight.Bold)
                            Text(
                                String.format(Locale.getDefault(), "%s • %.2f MB • %s", format, sizeMb,
                                    if (entry.imported) "Importado" else "Baixado"),
                                style = MaterialTheme.typography.bodySmall
                            )
                            Text("Salvo em $savedAt", style = MaterialTheme.typography.bodySmall)
                            Text("Válido até $expiresAt (${entry.ttlDays} dias)", style = MaterialTheme.typography.bodySmall)
                            Text(
                                if (exists) "Disponível neste aparelho" else "Arquivo ausente; atualize o catálogo",
                                color = if (exists) MaterialTheme.colorScheme.primary else MaterialTheme.colorScheme.error,
                                style = MaterialTheme.typography.bodySmall
                            )
                            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                                Button(onClick = { onPlay(entry) }, enabled = exists, modifier = Modifier.weight(1f)) {
                                    Text(if (playingPath == entry.localPath) "Tocando" else "Tocar")
                                }
                                OutlinedButton(
                                    onClick = {
                                        runCatching {
                                            val uri = Uri.fromFile(localFile)
                                            val viewIntent = Intent(Intent.ACTION_VIEW).apply {
                                                setDataAndType(uri, entry.mimeType.ifBlank { "audio/*" })
                                                addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
                                            }
                                            context.startActivity(Intent.createChooser(viewIntent, "Abrir áudio"))
                                        }
                                    },
                                    enabled = exists,
                                    modifier = Modifier.weight(1f)
                                ) { Text("Abrir com…") }
                                OutlinedButton(onClick = { onRemove(entry) }) { Text("Remover") }
                            }
                        }
                    }
                }
            }
        }
    }
}
