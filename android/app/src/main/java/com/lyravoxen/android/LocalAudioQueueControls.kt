package com.lyravoxen.android

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.itemsIndexed
import androidx.compose.material3.Button
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.media3.common.Player

@Composable
internal fun LocalAudioQueueControls(
    fg: Color,
    accent: Color,
    queueItems: List<String>,
    audioQueueCount: Int,
    audioPlaying: Boolean,
    audioRepeatMode: Int,
    audioAutoAdvance: Boolean,
    audioPlaybackStatus: String,
    onPickAudio: () -> Unit,
    onAddAudio: () -> Unit,
    onPreviousAudio: () -> Unit,
    onToggleAudio: () -> Unit,
    onNextAudio: () -> Unit,
    onCycleRepeatMode: () -> Unit,
    onToggleAudioAutoAdvance: () -> Unit,
    onRemoveAudio: (Int) -> Unit,
    onMoveAudio: (Int, Int) -> Unit
) {
    var queueExpanded by rememberSaveable { mutableStateOf(false) }
    Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            Button(onClick = onPickAudio, modifier = Modifier.weight(1f).testTag("audio-queue-select")) { Text("Selecionar") }
            OutlinedButton(onClick = onAddAudio, modifier = Modifier.weight(1f).testTag("audio-queue-add")) { Text("Adicionar") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            OutlinedButton(onClick = onPreviousAudio, enabled = audioQueueCount > 1, modifier = Modifier.weight(1f).testTag("audio-previous")) { Text("Anterior") }
            OutlinedButton(onClick = onToggleAudio, enabled = audioQueueCount > 0, modifier = Modifier.weight(1f).testTag("audio-play-pause")) {
                Text(if (audioPlaying) "Pausar" else "Tocar")
            }
            OutlinedButton(onClick = onNextAudio, enabled = audioQueueCount > 1, modifier = Modifier.weight(1f).testTag("audio-next")) { Text("Próxima") }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedButton(onClick = onCycleRepeatMode, modifier = Modifier.weight(1f).testTag("audio-repeat-mode")) {
                Text("Repetir: " + when (audioRepeatMode) {
                    Player.REPEAT_MODE_ONE -> "uma"
                    Player.REPEAT_MODE_ALL -> "fila"
                    else -> "não"
                })
            }
            OutlinedButton(onClick = onToggleAudioAutoAdvance, modifier = Modifier.weight(1f).testTag("audio-auto-advance")) {
                Text("Avanço automático: " + if (audioAutoAdvance) "ligado" else "desligado")
            }
        }
        if (audioPlaybackStatus.isNotBlank()) {
            Text(audioPlaybackStatus, color = Color(0xFFB3261E), fontSize = 10.sp)
        }
        if (queueItems.isNotEmpty()) {
            TextButton(
                onClick = { queueExpanded = !queueExpanded },
                modifier = Modifier.testTag("audio-queue-toggle")
            ) {
                Text(if (queueExpanded) "Ocultar fila ($audioQueueCount)" else "Gerenciar fila ($audioQueueCount)")
            }
            if (queueExpanded) {
                Text("GERENCIAR FILA", color = accent, fontWeight = FontWeight.Bold, fontSize = 10.sp)
                LazyColumn(Modifier.fillMaxWidth().heightIn(max = 118.dp)) {
                    itemsIndexed(queueItems) { index, item ->
                        Row(Modifier.fillMaxWidth().padding(vertical = 2.dp), verticalAlignment = Alignment.CenterVertically) {
                            Text("${index + 1}. $item", color = fg, fontSize = 10.sp, maxLines = 1,
                                overflow = TextOverflow.Ellipsis, modifier = Modifier.weight(1f))
                            TextButton(onClick = { onMoveAudio(index, index - 1) }, enabled = index > 0,
                                modifier = Modifier.testTag("audio-queue-up-$index")) { Text("↑") }
                            TextButton(onClick = { onMoveAudio(index, index + 1) }, enabled = index < queueItems.lastIndex,
                                modifier = Modifier.testTag("audio-queue-down-$index")) { Text("↓") }
                            TextButton(onClick = { onRemoveAudio(index) },
                                modifier = Modifier.testTag("audio-queue-remove-$index")) { Text("Remover") }
                        }
                        HorizontalDivider()
                    }
                }
            }
        }
        Text(
            "Fila local: $audioQueueCount faixa(s). A fila, a faixa atual, a posição e as opções de reprodução são restauradas.",
            color = fg.copy(alpha = .7f), fontSize = 10.sp
        )
    }
}
