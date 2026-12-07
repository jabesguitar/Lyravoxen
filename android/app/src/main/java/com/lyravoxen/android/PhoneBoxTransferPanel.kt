package com.lyravoxen.android

import android.content.ClipData
import android.content.ClipboardManager
import android.content.Context
import android.content.Intent
import android.net.Uri
import android.provider.OpenableColumns
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.DropdownMenu
import androidx.compose.material3.DropdownMenuItem
import androidx.compose.material3.LinearProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.DisposableEffect
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.lyravoxen.android.data.PhoneBoxAndroidKeyStoreIdentityProvider
import com.lyravoxen.android.data.PhoneBoxDeviceIdentity
import com.lyravoxen.android.data.PhoneBoxInternalStagingExporter
import com.lyravoxen.android.data.PhoneBoxInternalStorageCatalog
import com.lyravoxen.android.data.PhoneBoxInternalStorageQuotaPolicy
import com.lyravoxen.android.data.PhoneBoxMutualTlsServer
import com.lyravoxen.android.data.PhoneBoxPairedPeerTlsFactory
import com.lyravoxen.android.data.PhoneBoxPeerEndpoint
import com.lyravoxen.android.data.PhoneBoxPeerEndpointPolicy
import com.lyravoxen.android.data.PhoneBoxPeerIdentityBundle
import com.lyravoxen.android.data.PhoneBoxPeerIdentityStore
import com.lyravoxen.android.data.PhoneBoxSafReadGrantPolicy
import com.lyravoxen.android.data.PhoneBoxStagingOutcome
import com.lyravoxen.android.data.PhoneBoxTransferDestination
import com.lyravoxen.android.data.PhoneBoxTransferReceiver
import com.lyravoxen.android.data.PhoneBoxTransferSendCoordinator
import com.lyravoxen.android.data.PhoneBoxTransferSendOutcome
import com.lyravoxen.android.data.PhoneBoxTransferSendPhase
import com.lyravoxen.android.data.PhoneBoxTransferSendProgress
import com.lyravoxen.android.data.PhoneBoxTransferSender
import com.lyravoxen.android.data.PhoneBoxTransferSourceStager
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.IOException
import java.net.Inet4Address
import java.net.NetworkInterface
import java.util.Collections
import java.util.concurrent.atomic.AtomicBoolean
import java.util.concurrent.atomic.AtomicInteger

private data class PhoneBoxTransferUiProgress(
    val label: String,
    val completedBytes: Long,
    val totalBytes: Long?
)

private data class PhoneBoxTransferPanelSnapshot(
    val identity: PhoneBoxDeviceIdentity,
    val peers: List<PhoneBoxPeerIdentityBundle>,
    val privateIpv4: List<String>,
    val receiveQuotaBytes: Long,
    val sendLimitBytes: Long
)

/**
 * User-facing, one-shot PhoneBox transfer panel.
 *
 * A transfer is possible only to/from a previously confirmed PBOX1 peer. The user explicitly
 * confirms each send/listener operation. Receive binds to one private IPv4 literal and one port,
 * writes into PhoneBox Lite app-private storage, verifies size/SHA-256, and requires a matching
 * receiver receipt before the sender reports Delivered.
 */
@Composable
internal fun PhoneBoxTransferPanel(
    fg: Color,
    surface: Color,
    receiveQuotaOverrideBytes: Long? = null
) {
    val context = LocalContext.current
    val scope = rememberCoroutineScope()
    val peerStore = remember(context) { PhoneBoxPeerIdentityStore(context) }
    val identityProvider = remember { PhoneBoxAndroidKeyStoreIdentityProvider() }

    var identity by remember { mutableStateOf<PhoneBoxDeviceIdentity?>(null) }
    var peers by remember { mutableStateOf<List<PhoneBoxPeerIdentityBundle>>(emptyList()) }
    var selectedPeerFingerprint by rememberSaveable { mutableStateOf("") }
    var localIpv4 by rememberSaveable { mutableStateOf("") }
    var localPort by rememberSaveable { mutableStateOf("45820") }
    var remoteIpv4 by rememberSaveable { mutableStateOf("") }
    var remotePort by rememberSaveable { mutableStateOf("45820") }
    var detectedIpv4 by remember { mutableStateOf<List<String>>(emptyList()) }
    var receiveQuotaBytes by remember { mutableStateOf(0L) }
    var sendLimitBytes by remember { mutableStateOf(0L) }
    var selectedUri by remember { mutableStateOf<Uri?>(null) }
    var selectedFileName by remember { mutableStateOf("") }
    var selectedMimeType by remember { mutableStateOf("application/octet-stream") }
    var resolvingSelectedFile by remember { mutableStateOf(false) }
    var loading by remember { mutableStateOf(false) }
    var busy by remember { mutableStateOf(false) }
    var status by remember { mutableStateOf("") }
    var progress by remember { mutableStateOf<PhoneBoxTransferUiProgress?>(null) }
    var peerMenuOpen by remember { mutableStateOf(false) }
    var localAddressMenuOpen by remember { mutableStateOf(false) }
    var confirmSend by remember { mutableStateOf(false) }
    var confirmReceive by remember { mutableStateOf(false) }
    var activeCancel by remember { mutableStateOf<AtomicBoolean?>(null) }
    var activeServer by remember { mutableStateOf<PhoneBoxMutualTlsServer?>(null) }

    val selectedPeer = peers.firstOrNull { it.fingerprint == selectedPeerFingerprint }
    val localEndpoint = parsePhoneBoxPrivateEndpoint(localIpv4, localPort)
    val remoteEndpoint = parsePhoneBoxPrivateEndpoint(remoteIpv4, remotePort)
    val sendEnabled = !loading && !busy && identity != null && selectedPeer != null &&
        selectedUri != null && !resolvingSelectedFile && remoteEndpoint != null && sendLimitBytes > 0L
    val receiveEnabled = !loading && !busy && identity != null && selectedPeer != null &&
        localEndpoint != null && receiveQuotaBytes > 0L

    val filePicker = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.OpenDocument()
    ) { uri ->
        if (uri != null) {
            selectedUri = uri
            resolvingSelectedFile = true
            val persistedGrant = PhoneBoxSafReadGrantPolicy.retainReadPermission {
                context.contentResolver.takePersistableUriPermission(
                    uri,
                    Intent.FLAG_GRANT_READ_URI_PERMISSION
                )
            }
            scope.launch {
                val metadata = withContext(Dispatchers.IO) {
                    phoneBoxDisplayName(context, uri) to (
                        runCatching { context.contentResolver.getType(uri) }
                            .getOrNull()
                            ?.takeIf { it.isNotBlank() }
                            ?: "application/octet-stream"
                    )
                }
                if (selectedUri == uri) {
                    selectedFileName = metadata.first
                    selectedMimeType = metadata.second
                    resolvingSelectedFile = false
                    status = if (persistedGrant) {
                        "Arquivo selecionado com permissão de leitura persistente. Revise o dispositivo e confirme o envio."
                    } else {
                        "Arquivo selecionado. Este provedor não confirmou permissão persistente; mantenha o documento acessível até concluir o envio."
                    }
                }
            }
        }
    }

    fun refreshPanel() {
        scope.launch {
            loading = true
            try {
                val snapshot = withContext(Dispatchers.IO) {
                    val localIdentity = identityProvider.loadOrCreateIdentity()
                    val paired = peerStore.list()
                    val addresses = discoverPhoneBoxPrivateIpv4Addresses()
                    val root = PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
                    PhoneBoxInternalStorageCatalog(root).cleanupAbandonedPartials()
                    val receiveLimit = PhoneBoxInternalStorageQuotaPolicy.recommendedBytes(
                        root.totalSpace,
                        root.usableSpace
                    )
                    val cacheReserve = 64L * 1024L * 1024L
                    val cacheAvailable = (context.cacheDir.usableSpace - cacheReserve).coerceAtLeast(0L)
                    val sendLimit = minOf(
                        PhoneBoxInternalStorageQuotaPolicy.MAX_LITE_IMPORT_BYTES,
                        cacheAvailable
                    )
                    PhoneBoxTransferPanelSnapshot(
                        localIdentity,
                        paired,
                        addresses,
                        receiveLimit,
                        sendLimit
                    )
                }
                identity = snapshot.identity
                peers = snapshot.peers
                if (snapshot.peers.none { it.fingerprint == selectedPeerFingerprint }) {
                    selectedPeerFingerprint = snapshot.peers.firstOrNull()?.fingerprint.orEmpty()
                }
                detectedIpv4 = snapshot.privateIpv4
                if (localIpv4.isBlank() || snapshot.privateIpv4.none { it == localIpv4 }) {
                    localIpv4 = snapshot.privateIpv4.firstOrNull().orEmpty()
                }
                receiveQuotaBytes = receiveQuotaOverrideBytes ?: snapshot.receiveQuotaBytes
                sendLimitBytes = snapshot.sendLimitBytes
                if (snapshot.privateIpv4.isEmpty()) {
                    status = "Nenhum IPv4 privado detectado. Conecte os aparelhos à mesma rede Wi-Fi/Ethernet ou informe um endereço privado válido."
                } else if (snapshot.peers.isEmpty()) {
                    status = "Pareie primeiro o outro aparelho e confirme o fingerprint SHA-256."
                } else {
                    status = ""
                }
            } catch (failure: Exception) {
                status = "Não foi possível preparar o PhoneBox: " +
                    (failure.message?.take(160) ?: failure.javaClass.simpleName)
            } finally {
                loading = false
            }
        }
    }

    fun updateProgress(label: String, completed: Long, total: Long?) {
        progress = PhoneBoxTransferUiProgress(label, completed, total)
    }

    fun sendOutcomeMessage(outcome: PhoneBoxTransferSendOutcome): String =
        when (outcome) {
            is PhoneBoxTransferSendOutcome.Delivered ->
                "Entrega confirmada pelo aparelho receptor: ${outcome.bytesSent} bytes via ${outcome.protocol}. O arquivo original foi preservado."
            is PhoneBoxTransferSendOutcome.Rejected ->
                "O aparelho receptor recusou a transferência: ${outcome.reason}."
            is PhoneBoxTransferSendOutcome.SourceIncomplete ->
                "A origem terminou antes do tamanho declarado (${outcome.bytesSent} bytes enviados)."
            is PhoneBoxTransferSendOutcome.SourceLengthMismatch ->
                "O arquivo mudou antes do envio (${outcome.actualBytes}/${outcome.expectedBytes} bytes)."
            is PhoneBoxTransferSendOutcome.IntegrityMismatch ->
                "A verificação SHA-256 da origem falhou. A transferência não foi marcada como entregue."
            is PhoneBoxTransferSendOutcome.Cancelled ->
                "Envio cancelado após ${outcome.bytesSent} bytes."
            is PhoneBoxTransferSendOutcome.Failed ->
                "Falha no envio: ${outcome.reason}."
        }

    fun receiveOutcomeMessage(outcome: PhoneBoxStagingOutcome): String =
        when (outcome) {
            is PhoneBoxStagingOutcome.Promoted ->
                "Arquivo recebido, verificado por tamanho/SHA-256 e salvo no PhoneBox Lite."
            is PhoneBoxStagingOutcome.IntegrityRejected ->
                "Arquivo recusado: tamanho ou SHA-256 não conferem. O staging não foi promovido."
            is PhoneBoxStagingOutcome.RenameUnavailable ->
                "Arquivo verificado, mas o armazenamento não conseguiu promover o staging."
            is PhoneBoxStagingOutcome.WriteFailed ->
                "Falha ao gravar o arquivo recebido."
            is PhoneBoxStagingOutcome.Incomplete ->
                "Transferência incompleta. O arquivo não foi promovido."
            is PhoneBoxStagingOutcome.ProtocolRejected ->
                "Transferência recusada por metadados/protocolo inválidos."
            is PhoneBoxStagingOutcome.Cancelled ->
                "Recebimento cancelado."
            is PhoneBoxStagingOutcome.PeerRejected ->
                "Dispositivo ou autorização recusados: ${outcome.reason}."
            PhoneBoxStagingOutcome.PreflightCancelled ->
                "Recebimento cancelado antes da criação do arquivo temporário."
        }

    fun startSend() {
        val peer = selectedPeer ?: return
        val localIdentity = identity ?: return
        val uri = selectedUri ?: return
        val endpoint = remoteEndpoint ?: return
        val limit = sendLimitBytes
        if (limit <= 0L) {
            status = "Espaço temporário insuficiente no cache privado para preparar o envio."
            return
        }

        val cancellation = AtomicBoolean(false)
        activeCancel = cancellation
        busy = true
        progress = PhoneBoxTransferUiProgress("Preparando cópia privada do arquivo…", 0L, null)
        status = "Preparando o envio seguro…"

        scope.launch {
            try {
                val outcome = withContext(Dispatchers.IO) {
                    val pairedFactory = PhoneBoxPairedPeerTlsFactory(identityProvider, peerStore)
                    val connector = pairedFactory.createClientConnector(
                        localIdentity.alias,
                        peer.fingerprint,
                        connectTimeoutMs = 8_000,
                        readTimeoutMs = 30_000
                    )
                    val source = context.contentResolver.openInputStream(uri)
                        ?: throw IOException("O provedor não abriu o arquivo selecionado")
                    val coordinator = PhoneBoxTransferSendCoordinator(
                        PhoneBoxTransferSourceStager(context.cacheDir),
                        PhoneBoxTransferSender(connector)
                    )
                    val lastMarker = AtomicInteger(-1)
                    coordinator.sendFromSaf(
                        source = source,
                        endpoint = endpoint,
                        expectedPeerFingerprint = peer.fingerprint,
                        userConsented = true,
                        displayName = selectedFileName,
                        mimeType = selectedMimeType,
                        maxBytes = limit,
                        isCancelled = { cancellation.get() },
                        onProgress = { value: PhoneBoxTransferSendProgress ->
                            val marker = value.totalBytes?.takeIf { it > 0L }
                                ?.let { (value.completedBytes * 100L / it).toInt() }
                                ?: (value.completedBytes / (4L * 1024L * 1024L)).toInt()
                            if (lastMarker.getAndSet(marker) != marker) {
                                val label = when (value.phase) {
                                    PhoneBoxTransferSendPhase.STAGING -> "Preparando cópia privada"
                                    PhoneBoxTransferSendPhase.SENDING -> "Enviando por mTLS"
                                }
                                scope.launch { updateProgress(label, value.completedBytes, value.totalBytes) }
                            }
                        }
                    )
                }
                status = sendOutcomeMessage(outcome)
            } catch (failure: Exception) {
                status = if (cancellation.get()) {
                    "Cancelamento do envio solicitado."
                } else {
                    "Falha no envio: " + (failure.message?.take(160) ?: failure.javaClass.simpleName)
                }
            } finally {
                busy = false
                activeCancel = null
                activeServer = null
                progress = null
            }
        }
    }

    fun startReceive() {
        val peer = selectedPeer ?: return
        val localIdentity = identity ?: return
        val endpoint = localEndpoint ?: return
        val quota = receiveQuotaBytes
        if (quota <= 0L) {
            status = "A cota interna disponível não permite iniciar outro recebimento agora."
            return
        }

        val cancellation = AtomicBoolean(false)
        activeCancel = cancellation
        busy = true
        progress = PhoneBoxTransferUiProgress("Aguardando conexão do dispositivo pareado…", 0L, null)
        status = "O listener será aberto somente nesta sessão e neste IPv4 privado."

        scope.launch {
            var server: PhoneBoxMutualTlsServer? = null
            try {
                val outcome = withContext(Dispatchers.IO) {
                    val pairedFactory = PhoneBoxPairedPeerTlsFactory(identityProvider, peerStore)
                    server = pairedFactory.createOneShotServer(
                        localIdentity.alias,
                        peer.fingerprint,
                        acceptTimeoutMs = 60_000,
                        handshakeTimeoutMs = 15_000,
                        transferReadTimeoutMs = 120_000
                    )
                    val active = server ?: throw IllegalStateException("Listener TLS indisponível")
                    withContext(Dispatchers.Main.immediate) { activeServer = active }
                    if (cancellation.get()) {
                        active.stop()
                        throw kotlinx.coroutines.CancellationException("PhoneBox receive cancelled")
                    }
                    val session = active.acceptOne(endpoint, peer.fingerprint, userConsented = true)
                    val root = PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir)
                    val receiver = PhoneBoxTransferReceiver(PhoneBoxInternalStagingExporter(root))
                    val lastPercent = AtomicInteger(-1)
                    receiver.receiveFromPeer(
                        connection = session,
                        destinationTreeUri = PhoneBoxTransferDestination.INTERNAL_URI,
                        maxBytes = quota,
                        expectedPeerFingerprint = peer.fingerprint,
                        userConsented = true,
                        isCancelled = { cancellation.get() },
                        onProgress = { received, expected ->
                            val percent = if (expected > 0L) (received * 100L / expected).toInt() else 0
                            if (lastPercent.getAndSet(percent) != percent) {
                                scope.launch {
                                    updateProgress("Recebendo e verificando arquivo", received, expected)
                                }
                            }
                        }
                    )
                }
                status = receiveOutcomeMessage(outcome)
            } catch (failure: Exception) {
                status = if (cancellation.get()) {
                    "Recebimento cancelado."
                } else if (failure is java.net.SocketTimeoutException) {
                    "Tempo esgotado aguardando o dispositivo pareado."
                } else {
                    "Falha no recebimento: " + (failure.message?.take(160) ?: failure.javaClass.simpleName)
                }
            } finally {
                runCatching { server?.stop() }
                activeServer = null
                activeCancel = null
                busy = false
                progress = null
            }
        }
    }

    LaunchedEffect(Unit) {
        refreshPanel()
    }

    DisposableEffect(activeCancel, activeServer) {
        onDispose {
            activeCancel?.set(true)
            activeServer?.stop()
        }
    }

    Card(
        modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-panel"),
        shape = RoundedCornerShape(18.dp),
        colors = CardDefaults.cardColors(containerColor = surface)
    ) {
        Column(
            modifier = Modifier.fillMaxWidth().padding(16.dp),
            verticalArrangement = Arrangement.spacedBy(9.dp)
        ) {
            Text("PHONEBOX • TRANSFERÊNCIA LOCAL", color = Color(0xFF20D5E8), fontWeight = FontWeight.Bold)
            Text(
                "Envie e receba arquivos entre aparelhos pareados na mesma rede privada. Cada operação exige confirmação; o transporte usa mTLS com certificado fixado. O receptor verifica tamanho e SHA-256 antes de promover o arquivo.",
                color = fg,
                fontSize = 11.sp
            )

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(8.dp),
                verticalAlignment = Alignment.CenterVertically
            ) {
                Column(Modifier.weight(1f)) {
                    Text("Dispositivo pareado", color = fg, fontWeight = FontWeight.SemiBold, fontSize = 11.sp)
                    Text(
                        selectedPeer?.subject ?: if (peers.isEmpty()) "Nenhum dispositivo confirmado" else "Selecione um dispositivo",
                        color = Color(0xFF20D5E8),
                        fontSize = 10.sp,
                        maxLines = 1,
                        overflow = TextOverflow.Ellipsis
                    )
                }
                TextButton(
                    onClick = { peerMenuOpen = true },
                    enabled = !busy && peers.isNotEmpty(),
                    modifier = Modifier.testTag("phonebox-transfer-select-peer")
                ) { Text("Selecionar") }
                DropdownMenu(expanded = peerMenuOpen, onDismissRequest = { peerMenuOpen = false }) {
                    peers.forEach { peer ->
                        DropdownMenuItem(
                            text = { Text(peer.subject, maxLines = 1, overflow = TextOverflow.Ellipsis) },
                            onClick = {
                                selectedPeerFingerprint = peer.fingerprint
                                peerMenuOpen = false
                            }
                        )
                    }
                }
                TextButton(
                    onClick = { refreshPanel() },
                    enabled = !busy && !loading,
                    modifier = Modifier.testTag("phonebox-transfer-refresh-peers")
                ) { Text("Atualizar") }
            }

            if (selectedPeer != null) {
                Text(
                    "Fingerprint SHA-256: ${selectedPeer.fingerprint.chunked(4).joinToString(":")}",
                    color = fg,
                    fontSize = 9.sp
                )
            } else {
                Text(
                    "Pareie o outro aparelho no painel acima e confirme o fingerprint antes de transferir.",
                    color = MaterialTheme.colorScheme.error,
                    fontSize = 10.sp
                )
            }

            Text("RECEBER NO PHONEBOX LITE", color = Color(0xFF20D5E8), fontWeight = FontWeight.Bold, fontSize = 10.sp)
            OutlinedTextField(
                value = localIpv4,
                onValueChange = { localIpv4 = it.trim() },
                modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-local-ip"),
                label = { Text("IPv4 privado deste aparelho") },
                placeholder = { Text("192.168.1.20") },
                singleLine = true
            )
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalAlignment = Alignment.CenterVertically) {
                OutlinedTextField(
                    value = localPort,
                    onValueChange = { localPort = it.filter(Char::isDigit).take(5) },
                    modifier = Modifier.weight(1f).testTag("phonebox-transfer-local-port"),
                    label = { Text("Porta") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number),
                    singleLine = true
                )
                TextButton(
                    onClick = { localAddressMenuOpen = true },
                    enabled = detectedIpv4.isNotEmpty() && !busy,
                    modifier = Modifier.testTag("phonebox-transfer-detected-addresses")
                ) { Text("IPs detectados") }
                DropdownMenu(expanded = localAddressMenuOpen, onDismissRequest = { localAddressMenuOpen = false }) {
                    detectedIpv4.forEach { address ->
                        DropdownMenuItem(
                            text = { Text(address) },
                            onClick = {
                                localIpv4 = address
                                localAddressMenuOpen = false
                            }
                        )
                    }
                }
            }
            Row(verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                Text(
                    "Cota interna disponível: ${receiveQuotaBytes / (1024L * 1024L)} MB",
                    color = fg,
                    fontSize = 10.sp,
                    modifier = Modifier.weight(1f)
                )
                TextButton(
                    onClick = {
                        val clipboard = context.getSystemService(ClipboardManager::class.java)
                        clipboard?.setPrimaryClip(
                            ClipData.newPlainText("PhoneBox endpoint", "$localIpv4:$localPort")
                        )
                        status = if (clipboard != null) "Endereço de recebimento copiado." else "Não foi possível copiar o endereço."
                    },
                    enabled = localEndpoint != null,
                    modifier = Modifier.testTag("phonebox-transfer-copy-local-endpoint")
                ) { Text("Copiar endereço") }
            }
            Button(
                onClick = { confirmReceive = true },
                enabled = receiveEnabled,
                modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-receive")
            ) { Text("Iniciar recebimento seguro") }

            Text("ENVIAR PARA OUTRO APARELHO", color = Color(0xFF20D5E8), fontWeight = FontWeight.Bold, fontSize = 10.sp)
            OutlinedTextField(
                value = remoteIpv4,
                onValueChange = { remoteIpv4 = it.trim() },
                modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-remote-ip"),
                label = { Text("IPv4 privado do aparelho receptor") },
                placeholder = { Text("192.168.1.30") },
                singleLine = true
            )
            OutlinedTextField(
                value = remotePort,
                onValueChange = { remotePort = it.filter(Char::isDigit).take(5) },
                modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-remote-port"),
                label = { Text("Porta do receptor") },
                keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number),
                singleLine = true
            )
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalAlignment = Alignment.CenterVertically) {
                Button(
                    onClick = { filePicker.launch(arrayOf("*/*")) },
                    enabled = !busy && selectedPeer != null,
                    modifier = Modifier.testTag("phonebox-transfer-select-file")
                ) { Text("Selecionar arquivo") }
                Column(Modifier.weight(1f)) {
                    Text(
                        selectedFileName.ifBlank { "Nenhum arquivo selecionado" },
                        color = fg,
                        fontSize = 10.sp,
                        maxLines = 2,
                        overflow = TextOverflow.Ellipsis
                    )
                    if (selectedFileName.isNotBlank()) {
                        Text(selectedMimeType, color = fg.copy(alpha = 0.7f), fontSize = 9.sp)
                    }
                }
            }
            Text(
                "Limite de preparação neste aparelho: ${sendLimitBytes / (1024L * 1024L)} MB. A cópia temporária privada é removida após o envio; o arquivo original não é alterado.",
                color = fg,
                fontSize = 10.sp
            )
            Button(
                onClick = { confirmSend = true },
                enabled = sendEnabled,
                modifier = Modifier.fillMaxWidth().testTag("phonebox-transfer-send")
            ) { Text("Revisar e enviar com mTLS") }

            if (busy) {
                progress?.let { value ->
                    Text(value.label, color = fg, fontSize = 10.sp)
                    val fraction = value.totalBytes?.takeIf { it > 0L }
                        ?.let { (value.completedBytes.toFloat() / it.toFloat()).coerceIn(0f, 1f) }
                    if (fraction == null) {
                        LinearProgressIndicator(modifier = Modifier.fillMaxWidth())
                    } else {
                        LinearProgressIndicator(progress = { fraction }, modifier = Modifier.fillMaxWidth())
                        Text(
                            "${(fraction * 100).toInt()}% • ${value.completedBytes} / ${value.totalBytes} bytes",
                            color = fg,
                            fontSize = 9.sp
                        )
                    }
                }
                TextButton(
                    onClick = {
                        activeCancel?.set(true)
                        activeServer?.stop()
                        status = "Cancelamento solicitado. A conexão será fechada com segurança."
                    },
                    modifier = Modifier.testTag("phonebox-transfer-cancel")
                ) { Text("Cancelar operação") }
            }

            if (loading) {
                Text("Preparando identidade, pares e interfaces privadas…", color = fg, fontSize = 10.sp)
            }
            if (status.isNotBlank()) {
                Text(
                    status,
                    color = if (status.startsWith("Falha") || status.startsWith("Dispositivo ou autorização recusados") ||
                        status.startsWith("O aparelho receptor recusou") || status.startsWith("Arquivo recusado")
                    ) MaterialTheme.colorScheme.error else fg,
                    fontSize = 10.sp
                )
            }
        }
    }

    if (confirmSend && selectedPeer != null && remoteEndpoint != null) {
        AlertDialog(
            onDismissRequest = { confirmSend = false },
            title = { Text("Confirmar envio") },
            text = {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("Arquivo: $selectedFileName")
                    Text("Destino: ${remoteEndpoint.host}:${remoteEndpoint.port}")
                    Text("Dispositivo: ${selectedPeer.subject}")
                    Text("Fingerprint SHA-256: ${selectedPeer.fingerprint.chunked(4).joinToString(":")}")
                    Text("A origem será lida, copiada para cache privado, enviada por mTLS e a cópia temporária será removida. O original não será movido nem apagado.")
                    Text("O envio só será marcado como entregue após um recibo positivo do receptor.")
                }
            },
            confirmButton = {
                TextButton(
                    onClick = {
                        confirmSend = false
                        startSend()
                    },
                    modifier = Modifier.testTag("phonebox-transfer-confirm-send")
                ) { Text("Confirmar e enviar") }
            },
            dismissButton = {
                TextButton(
                    onClick = { confirmSend = false },
                    modifier = Modifier.testTag("phonebox-transfer-cancel-send-confirmation")
                ) { Text("Voltar") }
            }
        )
    }

    if (confirmReceive && selectedPeer != null && localEndpoint != null) {
        AlertDialog(
            onDismissRequest = { confirmReceive = false },
            title = { Text("Confirmar recebimento") },
            text = {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("Este aparelho abrirá um listener de uso único em ${localEndpoint.host}:${localEndpoint.port}.")
                    Text("Somente o dispositivo pareado abaixo será aceito:")
                    Text(selectedPeer.subject, fontWeight = FontWeight.Bold)
                    Text("Fingerprint SHA-256: ${selectedPeer.fingerprint.chunked(4).joinToString(":")}")
                    Text("O arquivo será gravado no armazenamento interno PhoneBox Lite e só aparecerá no navegador depois da verificação de tamanho e SHA-256.")
                    Text("O listener será fechado após uma transferência ou cancelamento.")
                }
            },
            confirmButton = {
                TextButton(
                    onClick = {
                        confirmReceive = false
                        startReceive()
                    },
                    modifier = Modifier.testTag("phonebox-transfer-confirm-receive")
                ) { Text("Confirmar e aguardar") }
            },
            dismissButton = {
                TextButton(
                    onClick = { confirmReceive = false },
                    modifier = Modifier.testTag("phonebox-transfer-cancel-receive-confirmation")
                ) { Text("Cancelar") }
            }
        )
    }
}

private fun parsePhoneBoxPrivateEndpoint(host: String, port: String): PhoneBoxPeerEndpoint? {
    val parsedPort = port.toIntOrNull() ?: return null
    val endpoint = PhoneBoxPeerEndpoint(host.trim(), parsedPort)
    return endpoint.takeIf { PhoneBoxPeerEndpointPolicy.validate(it) == null }
}

private fun discoverPhoneBoxPrivateIpv4Addresses(): List<String> {
    return try {
        val interfaces = NetworkInterface.getNetworkInterfaces() ?: return emptyList()
        Collections.list(interfaces)
            .filter { network -> runCatching { network.isUp && !network.isLoopback && !network.isVirtual }.getOrDefault(false) }
            .flatMap { network -> Collections.list(network.inetAddresses) }
            .filterIsInstance<Inet4Address>()
            .mapNotNull { it.hostAddress }
            .filter { host ->
                PhoneBoxPeerEndpointPolicy.validate(PhoneBoxPeerEndpoint(host, 45820)) == null
            }
            .distinct()
            .sorted()
    } catch (_: Exception) {
        emptyList()
    }
}

private fun phoneBoxDisplayName(context: Context, uri: Uri): String {
    val fallback = uri.lastPathSegment?.substringAfterLast('/')?.takeIf { it.isNotBlank() }
        ?: "phonebox-transfer.bin"
    return runCatching {
        context.contentResolver.query(
            uri,
            arrayOf(OpenableColumns.DISPLAY_NAME),
            null,
            null,
            null
        )?.use { cursor ->
            val index = cursor.getColumnIndex(OpenableColumns.DISPLAY_NAME)
            if (cursor.moveToFirst() && index >= 0) cursor.getString(index) ?: fallback else fallback
        } ?: fallback
    }.getOrDefault(fallback)
}
