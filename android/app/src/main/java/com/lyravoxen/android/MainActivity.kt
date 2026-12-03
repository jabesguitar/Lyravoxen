package com.lyravoxen.android

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

private enum class Workspace(val label: String, val symbol: String) {
    LIVE("Ao vivo", "▶"), LYRICS("Letras", "♫"), NEXT("Próxima Música", "＋"),
    BIBLE("Bíblia", "✦"), HELP("Ajuda", "?")
}

private val Navy = Color(0xFF07172E)
private val Panel = Color(0xFF102744)
private val Cyan = Color(0xFF20D5E8)
private val Muted = Color(0xFF9CB2C9)

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent { LyravoxenWorkspace() }
    }
}

@Composable
private fun LyravoxenWorkspace() {
    var selected by rememberSaveable { mutableStateOf(Workspace.LIVE.name) }
    var light by rememberSaveable { mutableStateOf(false) }
    var title by rememberSaveable { mutableStateOf("") }
    var artist by rememberSaveable { mutableStateOf("") }
    var search by rememberSaveable { mutableStateOf("") }
    var bibleRef by rememberSaveable { mutableStateOf("") }
    var currentBlock by rememberSaveable { mutableIntStateOf(0) }
    var projectedText by rememberSaveable { mutableStateOf("A prévia da projeção aparecerá aqui") }
    var lyricsText by rememberSaveable { mutableStateOf("Digite ou cole a letra. Separe os versos em linhas para formar os blocos.") }
    val bg = if (light) Color(0xFFF1F5FA) else Navy
    val surface = if (light) Color.White else Panel
    val foreground = if (light) Color(0xFF14243A) else Color(0xFFEAF4FF)
    val accent = if (light) Color(0xFF087F9D) else Cyan

    MaterialTheme(
        colorScheme = if (light) lightColorScheme(primary = accent, background = bg, surface = surface, onSurface = foreground, onBackground = foreground)
        else darkColorScheme(primary = accent, background = bg, surface = surface, onSurface = foreground, onBackground = foreground)
    ) {
        BoxWithConstraints(Modifier.fillMaxSize().background(bg)) {
            val desktop = maxWidth >= 850.dp
            if (desktop) {
                Row(Modifier.fillMaxSize().padding(12.dp), horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                    NavigationPanel(selected, { selected = it }, light, { light = it }, foreground, surface, Modifier.width(210.dp).fillMaxHeight())
                    Column(Modifier.weight(1f).fillMaxHeight()) {
                        WorkspaceHeader(foreground, accent, desktop = true)
                        Spacer(Modifier.height(10.dp))
                        WorkspaceContent(selected, title, { title = it }, artist, { artist = it }, search, { search = it },
                            bibleRef, { bibleRef = it }, lyricsText, { lyricsText = it }, currentBlock,
                            { index, text -> currentBlock = index; projectedText = text }, projectedText,
                            foreground, surface, accent, desktop)
                    }
                }
            } else {
                Column(Modifier.fillMaxSize().padding(10.dp)) {
                    WorkspaceHeader(foreground, accent, desktop = false)
                    Spacer(Modifier.height(8.dp))
                    Row(Modifier.fillMaxWidth().horizontalScroll(rememberScrollState()), horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        Workspace.values().forEach { tab ->
                            FilterChip(selected == tab.name, onClick = { selected = tab.name }, label = { Text(tab.label, maxLines = 1) })
                        }
                        TextButton(onClick = { light = !light }) { Text(if (light) "Escuro" else "Claro") }
                    }
                    Spacer(Modifier.height(8.dp))
                    WorkspaceContent(selected, title, { title = it }, artist, { artist = it }, search, { search = it },
                        bibleRef, { bibleRef = it }, lyricsText, { lyricsText = it }, currentBlock,
                        { index, text -> currentBlock = index; projectedText = text }, projectedText,
                        foreground, surface, accent, false)
                }
            }
        }
    }
}

@Composable
private fun NavigationPanel(selected: String, onSelect: (String) -> Unit, light: Boolean, onLight: (Boolean) -> Unit,
    foreground: Color, surface: Color, modifier: Modifier) {
    Column(modifier.background(surface, RoundedCornerShape(18.dp)).padding(12.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Text("LYRAVOXEN", color = foreground, fontWeight = FontWeight.Black, fontSize = 20.sp)
        Text("MOBILE • DESKTOP", color = Cyan, fontSize = 10.sp, fontWeight = FontWeight.Bold)
        HorizontalDivider(color = Muted.copy(alpha = .25f))
        Workspace.values().forEach { tab ->
            NavigationDrawerItem(label = { Text(tab.label, maxLines = 1) }, selected = selected == tab.name,
                onClick = { onSelect(tab.name) }, modifier = Modifier.height(48.dp),
                colors = NavigationDrawerItemDefaults.colors(selectedContainerColor = Cyan.copy(alpha = .18f),
                    selectedTextColor = foreground, unselectedTextColor = foreground))
        }
        Spacer(Modifier.weight(1f))
        Row(verticalAlignment = Alignment.CenterVertically) {
            Text("Modo claro", color = foreground, modifier = Modifier.weight(1f), fontSize = 12.sp)
            Switch(checked = light, onCheckedChange = onLight)
        }
        Text("Lyravoxen Android/DeX", color = Muted, fontSize = 10.sp)
    }
}

@Composable
private fun WorkspaceHeader(foreground: Color, accent: Color, desktop: Boolean) {
    Row(Modifier.fillMaxWidth(), verticalAlignment = Alignment.CenterVertically) {
        Column(Modifier.weight(1f)) {
            Text("Lyravoxen", color = foreground, fontSize = if (desktop) 24.sp else 21.sp, fontWeight = FontWeight.ExtraBold)
            Text(if (desktop) "Central de operação • modo Desktop" else "Central de operação", color = accent, fontSize = 11.sp)
        }
        Surface(color = accent.copy(alpha = .13f), shape = RoundedCornerShape(20.dp)) {
            Text("INDEPENDENTE", color = accent, modifier = Modifier.padding(horizontal = 12.dp, vertical = 7.dp), fontSize = 10.sp, fontWeight = FontWeight.Bold)
        }
    }
}

@Composable
private fun WorkspaceContent(selected: String, title: String, onTitle: (String) -> Unit, artist: String, onArtist: (String) -> Unit,
    search: String, onSearch: (String) -> Unit, bibleRef: String, onBibleRef: (String) -> Unit, lyricsText: String,
    onLyricsText: (String) -> Unit, currentBlock: Int, onProjectBlock: (Int, String) -> Unit, projectedText: String,
    foreground: Color, surface: Color, accent: Color, desktop: Boolean) {
    when (Workspace.valueOf(selected)) {
        Workspace.LIVE -> LiveScreen(foreground, surface, accent, projectedText, desktop)
        Workspace.LYRICS -> LyricsScreen(title, onTitle, artist, onArtist, lyricsText, onLyricsText, currentBlock, onProjectBlock, foreground, surface, accent, desktop)
        Workspace.NEXT -> NextScreen(search, onSearch, foreground, surface, accent, desktop)
        Workspace.BIBLE -> BibleScreen(bibleRef, onBibleRef, foreground, surface, accent, desktop)
        Workspace.HELP -> HelpScreen(foreground, surface)
    }
}

@Composable
private fun LiveScreen(fg: Color, surface: Color, accent: Color, projected: String, desktop: Boolean) {
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("AO VIVO", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        Row(horizontalArrangement = Arrangement.spacedBy(10.dp)) {
            WorkspaceCard(Modifier.weight(1.6f), surface) {
                Text("PRÉVIA DO TELÃO", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
                Box(Modifier.fillMaxWidth().height(if (desktop) 300.dp else 190.dp).background(Color(0xFF030A14), RoundedCornerShape(12.dp)).padding(18.dp), contentAlignment = Alignment.Center) {
                    Text(projected, color = Color.White, fontSize = if (desktop) 26.sp else 19.sp, fontWeight = FontWeight.Bold)
                }
                Text("Prévia ajustável • proporções 16:9 e 4:3", color = Muted, fontSize = 11.sp)
            }
            if (desktop) WorkspaceCard(Modifier.weight(1f), surface) {
                Text("CONTROLES AO VIVO", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
                listOf("Anterior", "Pausar / Continuar", "Próxima", "Tela preta", "Encerrar projeção").forEach {
                    OutlinedButton(onClick = {}, modifier = Modifier.fillMaxWidth()) { Text(it) }
                }
            }
        }
        if (!desktop) Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            listOf("Anterior", "Pausar", "Próxima").forEach { OutlinedButton(onClick = {}, modifier = Modifier.weight(1f)) { Text(it) } }
        }
    }
}

@Composable
private fun LyricsScreen(title: String, onTitle: (String) -> Unit, artist: String, onArtist: (String) -> Unit,
    lyrics: String, onLyrics: (String) -> Unit, currentBlock: Int, onProjectBlock: (Int, String) -> Unit,
    fg: Color, surface: Color, accent: Color, desktop: Boolean) {
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Text("LETRAS  /  BLOCOS", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(title, onTitle, modifier = Modifier.weight(1f), label = { Text("Título") }, singleLine = true)
            OutlinedTextField(artist, onArtist, modifier = Modifier.weight(1f), label = { Text("Intérprete") }, singleLine = true)
        }
        OutlinedTextField(lyrics, onLyrics, modifier = Modifier.fillMaxWidth().height(if (desktop) 90.dp else 115.dp), label = { Text("Letra para formar os blocos") })
        val blocks = remember(lyrics) { lyrics.split(Regex("\\n\\s*\\n")).filter { it.isNotBlank() }.ifEmpty { listOf(lyrics) } }
        Text("BLOCOS PARA PROJEÇÃO MANUAL  •  ${blocks.size} blocos", color = accent, fontWeight = FontWeight.Bold, fontSize = 12.sp)
        if (desktop) {
            Row(Modifier.weight(1f).fillMaxWidth(), horizontalArrangement = Arrangement.spacedBy(9.dp)) {
                blocks.forEachIndexed { index, block ->
                    BlockCard(index, block, index == currentBlock, fg, surface, accent, Modifier.weight(1f).fillMaxHeight()) { onProjectBlock(index, block) }
                }
                if (blocks.size < 3) repeat(3 - blocks.size) {
                    Box(Modifier.weight(1f).fillMaxHeight().border(1.dp, Muted.copy(alpha = .3f), RoundedCornerShape(14.dp)))
                }
            }
        } else {
            Column(Modifier.weight(1f).verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(8.dp)) {
                blocks.forEachIndexed { index, block ->
                    BlockCard(index, block, index == currentBlock, fg, surface, accent, Modifier.fillMaxWidth().heightIn(min = 125.dp)) { onProjectBlock(index, block) }
                }
            }
        }
        Text("Toque/clique em um bloco para selecioná-lo na prévia de projeção.", color = Muted, fontSize = 11.sp)
    }
}

@Composable
private fun BlockCard(index: Int, text: String, active: Boolean, fg: Color, surface: Color, accent: Color, modifier: Modifier, onClick: () -> Unit) {
    Column(modifier.background(surface, RoundedCornerShape(14.dp))
        .border(if (active) 2.dp else 1.dp, if (active) accent else Muted.copy(alpha = .25f), RoundedCornerShape(14.dp))
        .clickable(onClick = onClick).padding(12.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Text("BLOCO ${index + 1}", color = accent, fontSize = 11.sp, fontWeight = FontWeight.Bold)
            Spacer(Modifier.weight(1f))
            if (active) Text("SELECIONADO", color = accent, fontSize = 9.sp, fontWeight = FontWeight.Bold)
        }
        Text(text.ifBlank { "Bloco vazio" }, color = fg, fontSize = 14.sp, lineHeight = 20.sp, maxLines = 16, overflow = TextOverflow.Ellipsis)
        Text("Selecionar para projetar", color = accent, fontSize = 10.sp, fontWeight = FontWeight.SemiBold)
    }
}

@Composable
private fun NextScreen(search: String, onSearch: (String) -> Unit, fg: Color, surface: Color, accent: Color, desktop: Boolean) {
    Row(Modifier.fillMaxSize(), horizontalArrangement = Arrangement.spacedBy(10.dp)) {
        Column(Modifier.weight(if (desktop) 3.2f else 1f).fillMaxHeight(), verticalArrangement = Arrangement.spacedBy(10.dp)) {
            Text("PRÓXIMA MÚSICA  /  NAVEGAÇÃO", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
            OutlinedTextField(search, onSearch, modifier = Modifier.fillMaxWidth(), label = { Text("Pesquisar música ou colar link") }, singleLine = true)
            WorkspaceCard(Modifier.weight(1f).fillMaxWidth(), surface) {
                Text("ÁREA DE NAVEGAÇÃO E RESULTADOS", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
                Text(if (search.isBlank()) "Pesquise pelo título, intérprete ou cole um link do YouTube. Os resultados e as letras encontradas aparecerão aqui." else "Pesquisa pronta para: $search", color = fg)
                Spacer(Modifier.weight(1f))
                Text("A pesquisa integrada será conectada às fontes independentes de sincronização.", color = Muted, fontSize = 11.sp)
            }
        }
        if (desktop) WorkspaceCard(Modifier.weight(1f).fillMaxHeight(), surface) {
            Text("FILA / AÇÕES", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
            OutlinedButton(onClick = {}, modifier = Modifier.fillMaxWidth()) { Text("Preparar próxima") }
            Button(onClick = {}, modifier = Modifier.fillMaxWidth()) { Text("Tocar próxima") }
            Text("A fila permanece compacta para preservar a área de navegação.", color = Muted, fontSize = 11.sp)
        }
    }
}

@Composable
private fun BibleScreen(reference: String, onReference: (String) -> Unit, fg: Color, surface: Color, accent: Color, desktop: Boolean) {
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("CENTRAL BÍBLICA", color = accent, fontWeight = FontWeight.Bold, fontSize = 13.sp)
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(reference, onReference, modifier = Modifier.weight(1f), label = { Text("Livro, capítulo e versículo") }, placeholder = { Text("João 3:16") })
            if (desktop) Button(onClick = {}, modifier = Modifier.align(Alignment.CenterVertically)) { Text("Localizar") }
        }
        WorkspaceCard(Modifier.fillMaxSize(), surface) {
            Text("TRADUÇÃO", color = accent, fontWeight = FontWeight.Bold, fontSize = 11.sp)
            Text("Seleção de versão • ARC • NVI • NVT • KJA • ACF • ARA", color = fg, fontSize = 12.sp)
            Text("O texto da tradução selecionada será exibido aqui após conectar uma fonte licenciada ou importar um pacote autorizado.", color = Muted)
            Spacer(Modifier.weight(1f))
            Text("Leitura offline disponível para traduções e pacotes com licença compatível.", color = Muted, fontSize = 11.sp)
        }
    }
}

@Composable
private fun HelpScreen(fg: Color, surface: Color) {
    Column(Modifier.fillMaxSize(), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("AJUDA E DISPOSITIVOS", color = Cyan, fontWeight = FontWeight.Bold)
        WorkspaceCard(Modifier.fillMaxWidth(), surface) {
            Text("Modo celular e Desktop adaptável", color = fg, fontWeight = FontWeight.Bold)
            Text("Monitor externo, teclado e mouse dependem do suporte do aparelho e do adaptador. A projeção própria e os terminais de rede serão integrados nesta edição.")
            Text("Perfil Lite: mesma funcionalidade, menos efeitos e carregamento visual sob demanda.", color = Muted)
        }
    }
}

@Composable
private fun WorkspaceCard(modifier: Modifier = Modifier, surface: Color, content: @Composable ColumnScope.() -> Unit) {
    Surface(modifier = modifier, color = surface, shape = RoundedCornerShape(16.dp), tonalElevation = 1.dp) {
        Column(Modifier.padding(12.dp), verticalArrangement = Arrangement.spacedBy(9.dp), content = content)
    }
}
