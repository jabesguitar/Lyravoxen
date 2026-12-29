"""Verificador estático (sem compilador) dos erros de C# mais comuns: usings que faltam, campos '_x' sem declaração,
chamadas sem definição e membros estáticos de classes do projeto que não existem.  python3 tests/csharp_lint.py"""
import re,os,sys,glob
ROOT=os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))
D=os.path.join(ROOT,'src','Lyravoxen.Desktop')
files=[os.path.join(dp,f) for dp,_,fs in os.walk(D) for f in fs if f.endswith('.cs') and '/obj/' not in dp and '/bin/' not in dp]
def strip(t):
    t=re.sub(r'"{3,}.*?"{3,}','""',t,flags=re.S); t=re.sub(r'@"(?:[^"]|"")*"','""',t); t=re.sub(r'\$?"(?:\\.|[^"\\\n])*"','""',t); t=re.sub(r"'(?:\\.|[^'\\])'","''",t)
    t=re.sub(r'/\*.*?\*/','',t,flags=re.S); return re.sub(r'//[^\n]*','',t)
src={f:open(f,encoding='utf-8').read() for f in files}
clean={f:strip(t) for f,t in src.items()}
problems=[]

# Regression #4090 / CS1597: a bare semicolon after an auto-property is invalid.
# Run on sanitized source; valid property initializers start with "=" instead.
accessor_semicolon = re.compile(r'\{\s*(?:(?:(?:public|private|protected|internal)\s+)?(?:get|set|init)\s*;\s*)+\}\s*;')
accessor_cases = [
    ('public LyricsArchiveWriteIntent? PendingLyricsArchive { get; set; };', True),
    ('public string Value { get; private set; };', True),
    ('public string Value { get; init; };', True),
    ('public LyricsArchiveWriteIntent? PendingLyricsArchive { get; set; }', False),
    ('public string Value { get; set; } = "";', False),
    ('public string Value { get; } = "";', False),
    ('public string Value { get { return ""; } }', False),
    ('public string Value => "";', False),
]
for declaration, expected in accessor_cases:
    if bool(accessor_semicolon.search(strip(declaration))) != expected:
        problems.append('CS1597: regression detector self-check failed: ' + declaration)
for f, t in clean.items():
    if accessor_semicolon.search(t):
        problems.append(f'{os.path.relpath(f,ROOT)}: possible CS1597: semicolon after auto-property accessor block')

# 1) usings
TYPES={'Regex':'System.Text.RegularExpressions','JsonSerializer':'System.Text.Json','JsonDocument':'System.Text.Json','JsonElement':'System.Text.Json','JsonException':'System.Text.Json','JsonValueKind':'System.Text.Json','JsonSerializerOptions':'System.Text.Json','JsonNode':'System.Text.Json.Nodes','JsonObject':'System.Text.Json.Nodes','StringBuilder':'System.Text','Encoding':'System.Text','CultureInfo':'System.Globalization','NumberStyles':'System.Globalization','CharUnicodeInfo':'System.Globalization','UnicodeCategory':'System.Globalization','Channel':'System.Threading.Channels','BoundedChannelOptions':'System.Threading.Channels','DispatcherTimer':'System.Windows.Threading','RandomNumberGenerator':'System.Security.Cryptography','AuthenticationHeaderValue':'System.Net.Http.Headers','BitmapImage':'System.Windows.Media.Imaging','QRCodeGenerator':'QRCoder','PngByteQRCode':'QRCoder','WasapiLoopbackCapture':'NAudio.Wave','WaveInEventArgs':'NAudio.Wave','RoutedEventArgs':'System.Windows','MessageBoxResult':'System.Windows','Visibility':'System.Windows','Thickness':'System.Windows','LibraryFolder':'Lyravoxen.Models','LibraryVideo':'Lyravoxen.Models','LyricCue':'Lyravoxen.Models','CueTimeline':'Lyravoxen.Models','TapSyncPlanner':'Lyravoxen.Models','LyricsPreviewService':'Lyravoxen.Services','TrackTitleParser':'Lyravoxen.Services','LyricsTextCleaner':'Lyravoxen.Services','SongRequestStore':'Lyravoxen.Services','WhatsAppSettings':'Lyravoxen.Services','AudioMonitorService':'Lyravoxen.Services','VagalumeLyricsService':'Lyravoxen.Services','LyricsSourceSettings':'Lyravoxen.Services','CloudRequestClient':'Lyravoxen.Services','CloudWorker':'Lyravoxen.Services','OfflineRequestForm':'Lyravoxen.Services','AppLog':'Lyravoxen.Services','LyricsPreview':'Lyravoxen.Services','LyricsAvailability':'Lyravoxen.Services','ParsedTrack':'Lyravoxen.Services','SongRequest':'Lyravoxen.Services'}
for f,t in clean.items():
    if '/tests/' in f: continue
    usings=set(re.findall(r'^\s*using\s+([\w\.]+)\s*;',src[f],re.M))
    ns=re.search(r'^\s*namespace\s+([\w\.]+)',src[f],re.M); own=ns.group(1) if ns else ''
    for tname,namespace in TYPES.items():
        if not re.search(r'(?<![\w\.])'+tname+r'\b',t): continue
        if namespace in usings or namespace==own: continue
        if re.search(re.escape(namespace)+r'\.'+tname+r'\b',t): continue
        # classe definida neste arquivo?
        if re.search(r'\b(class|record|enum|struct)\s+'+tname+r'\b',t): continue
        problems.append(f'{os.path.relpath(f,ROOT)}: usa {tname} sem "using {namespace};"')
# 2) campos _x
decl=set()
for t in clean.values():
    decl|=set(re.findall(r'(?:private|public|internal|protected|readonly|static|const|volatile)\s+[^;=(){}]*?\b(_\w+)\s*(?:=|;|\{)',t))
    decl|=set(re.findall(r'\b(?:var|int|string|bool|double|long|object)\??\s+(_\w+)\s*(?:=|;)',t))
    decl|=set(re.findall(r'^\s*(?:private|public|internal|protected)\s[^;{}\n]*?\s(_\w+)\s*(?:=|;)',t,re.M))
    decl|=set(re.findall(r'\(\s*(?:[\w<>\[\]\?,\. ]+)\s+(_\w+)\s*[,)]',t))
    decl|=set(re.findall(r'(?:\(|,)\s*(?:[\w<>\[\]\?\. ]+)\s+(_\w+)\s*(?=[,)=])',t))
xaml_names=set(re.findall(r'x:Name="(\w+)"',open(os.path.join(D,'MainWindow.xaml'),encoding='utf-8').read()))
for f,t in clean.items():
    if '/tests/' in f: continue
    for m in sorted(set(re.findall(r'(?<![\w\.])(_[a-z]\w*)\b',t))):
        if m not in decl and m!='_': problems.append(f'{os.path.relpath(f,ROOT)}: campo/variável "{m}" sem declaração encontrada')
# 3) membros estáticos de classes do projeto
classes=['LyricsPreviewService','TrackTitleParser','LyricsTextCleaner','SongRequestStore','TapSyncPlanner','CueTimeline','VagalumeLyricsService','WhatsAppSettings','LyricsSourceSettings','CloudRequestClient','CloudWorker','OfflineRequestForm','AppLog','YouTubeLink']
allsrc='\n'.join(clean.values())
for cname in classes:
    m=re.search(r'\b(?:static\s+)?class\s+'+cname+r'\b[^{]*\{',allsrc)
    if not m: problems.append(f'classe {cname} não encontrada'); continue
    i=m.end(); depth=1
    while depth and i<len(allsrc):
        depth+= (allsrc[i]=='{')-(allsrc[i]=='}'); i+=1
    body=allsrc[m.end():i]
    members=set(re.findall(r'\b(\w+)\s*(?:\(|=>|\{|=|;)',body))
    for f,t in clean.items():
        if '/tests/' in f: continue
        for use in set(re.findall(r'(?<![\w\.])'+cname+r'\.(\w+)',t)):
            if use not in members and use not in ('Equals','ToString'):
                problems.append(f'{os.path.relpath(f,ROOT)}: {cname}.{use} não existe')
# 4) chamadas sem ponto que não são definidas em lugar nenhum
defined=set(re.findall(r'\b(\w+)\s*\(',' '.join(re.findall(r'(?:private|public|internal|protected|static|async|override|void|Task|bool|string|int|double|object|var)\s+[\w<>\[\]\?,\(\) ]*?\b(\w+)\s*\(',allsrc))))
defined=set(re.findall(r'(?:private|public|internal|protected|static|async|override)[^;{=]*?\b(\w+)\s*\(',allsrc))|set(re.findall(r'\b(?:void|Task(?:<[^>]+>)?|bool|string|int|double|object|byte\[\]\??|IEnumerable<\w+>|List<[^>]+>)\s+(\w+)\s*\(',allsrc))
declared_lines=set()
for _t in clean.values():
    for _line in re.findall(r'^\s*(?:public|private|internal|protected|static)[^\n;]*',_t,re.M):
        declared_lines|=set(re.findall(r'\b(\w+)\s*\(',_line))
        declared_lines|=set(re.findall(r'\b(\w+)\s*(?:\{\s*get|=>)',_line))
local=declared_lines|set(re.findall(r'\b(?:Task|void|bool|string|int|double|var|object|\w+\??)\s+(\w+)\s*\([^;{]*\)\s*(?:=>|\{)',allsrc))
known=set('ReferenceEquals InitializeComponent Activate Close Show DllImport MarshalAs StructLayout Handler RequestHandler AudioStreamer QrPng OnlineLink TryFindResource if for foreach while switch catch lock using fixed nameof typeof sizeof checked default new return await throw when and or not is as base this get set add remove value Check var yield'.split())
for f,t in clean.items():
    if '/tests/' in f: continue
    for name in sorted(set(re.findall(r'(?<![\w\.>\$@])([A-Z]\w+)\s*\(',t))):
        if name in defined or name in local or name in known: continue
        if re.search(r'\b(class|record|struct|enum)\s+'+name+r'\b',allsrc): continue   # construtor
        if re.search(r'new\s+'+name+r'\b',t): continue
        problems.append(f'{os.path.relpath(f,ROOT)}: chamada "{name}(" sem definição encontrada')

# 5) Regressão de inicialização do toggle de projeção: o XAML não pode disparar
# Checked antes de ManualLyricsBox/StatusText terem sido criados por InitializeComponent.
editor_path=os.path.join(D,'MainWindow.LyricsEditor.cs')
main_path=os.path.join(D,'MainWindow.xaml.cs')
link_path=os.path.join(D,'MainWindow.LinkLyrics.cs')
xaml_path=os.path.join(D,'MainWindow.xaml')
editor_text=open(editor_path,encoding='utf-8').read()
main_text=open(main_path,encoding='utf-8').read()
link_text=open(link_path,encoding='utf-8').read()
xaml_text=open(xaml_path,encoding='utf-8').read()
if 'private bool _lyricsProjectionUiReady;' not in editor_text:
    problems.append('LyricsProjectionMode: falta o guard _lyricsProjectionUiReady')
if '_lyricsProjectionUiReady = true;' not in editor_text:
    problems.append('LyricsProjectionMode: UI não é liberada após InitializeComponent')
if editor_text.count('if (!_lyricsProjectionUiReady || _updatingLyricsProjectionToggle) return;') < 2:
    problems.append('LyricsProjectionMode: Checked e Unchecked devem ignorar eventos durante a construção do XAML')
if re.search(r'<CheckBox[^>]*x:Name="AutoLyricsProjectionToggle"[^>]*IsChecked="True"',xaml_text):
    problems.append('MainWindow.xaml: AutoLyricsProjectionToggle define IsChecked antes de InitializeComponent terminar')
if not re.search(r'InitializeComponent\(\);\s*InitializeLyricsEditor\(\);',main_text):
    problems.append('MainWindow.xaml.cs: InitializeLyricsEditor deve ocorrer após InitializeComponent')
if problems:
    print('POSSÍVEIS PROBLEMAS:'); [print(' -',p) for p in sorted(set(problems))]; sys.exit(1)
print('csharp_lint: nada suspeito encontrado.')

# 6) Regressões de continuidade: rascunho isolado, prefixos bíblicos e densidade do Estúdio.
quick_bible_path=os.path.join(D,'MainWindow.QuickBible.cs')
parser_path=os.path.join(D,'Models','BibleReferenceParser.cs')
help_path=os.path.join(D,'MainWindow.Help.cs')
quick_bible=open(quick_bible_path,encoding='utf-8').read()
parser_text=open(parser_path,encoding='utf-8').read()
help_source=open(help_path,encoding='utf-8').read()
load_match=re.search(r'private async Task<bool> LoadVideoAsync\(.*?(?=\n    private static string NormalizeMusicText)',main_text,re.S)
if not load_match:
    problems.append('Ao Vivo: não foi possível localizar o corpo de LoadVideoAsync para validar isolamento do rascunho')
else:
    load_body=load_match.group(0)
    if 'StoreLyricsEditorSessionBeforeMediaTransition();' not in load_body:
        problems.append('Ao Vivo: troca de faixa não preserva o rascunho da faixa anterior')
    if 'RestoreLyricsEditorSessionForCurrentVideo()' not in load_body:
        problems.append('Ao Vivo: troca de faixa não restaura o rascunho correspondente ao VideoId')
    if 'Cadastro de Letras — substituir letra' in load_body or 'Descartar o rascunho e cancelar esta substituição' in load_body:
        problems.append('Ao Vivo: LoadVideoAsync não pode abrir confirmação para substituir o rascunho')
    if '_currentVideo = preparedVideo ?? archivedLyrics' not in load_body or 'CueTimeline.Normalize(_currentVideo.Cues)' not in load_body:
        problems.append('Ao Vivo: cues salvas devem ser recuperadas antes de inicializar o player')
    if 'UpdateLyricsEditorAvailability();' not in load_body:
        problems.append('Ao Vivo: campos de título/intérprete precisam ser bloqueados após carregar uma sincronização salva')
if 'BibleReferenceParser.FindBooksByPrefix' not in quick_bible or 'view.Filter' not in quick_bible:
    problems.append('Bíblia: a busca incremental deve filtrar múltiplos livros por prefixo')
if 'public static IReadOnlyList<BibleBookInfo> FindBooksByPrefix(string text)' not in parser_text:
    problems.append('Bíblia: falta função de múltiplos resultados no BibleReferenceParser')
if 'BibleReadingList' not in xaml_text or 'BibleReadingList_SelectionChanged' not in main_text:
    problems.append('Bíblia: painel de leitura e grade de versículos precisam compartilhar seleção')
if 'BibleFavoritesList' not in xaml_text or 'BibleHistoryList' not in xaml_text or 'BibleSubTabs' not in xaml_text:
    problems.append('Bíblia: as três sub-abas Bíblia/Favoritos/Histórico precisam existir')
if 'Header="Bíblia"' not in xaml_text or 'BibleReadingList' not in xaml_text:
    problems.append('Bíblia: os versículos precisam estar dentro da sub-aba Bíblia')
if 'Height="84"' in xaml_text or '<RowDefinition Height="86"/>' in xaml_text:
    problems.append('Bíblia: remover a faixa fixa vazia acima da leitura')
shortcut_lists=re.findall(r'<ListBox x:Name="Bible(?:Favorites|History)List".*?</ListBox>',xaml_text,re.S)
if len(shortcut_lists) != 2 or any('WrapPanel ItemWidth="88" ItemHeight="48"' not in item for item in shortcut_lists):
    problems.append('Bíblia: Favoritos/Histórico precisam usar cartões compactos em grade responsiva')
if any('ScrollViewer.HorizontalScrollBarVisibility="Auto"' in item or 'ScrollViewer.VerticalScrollBarVisibility="Auto"' in item for item in shortcut_lists):
    problems.append('Bíblia: cartões de Favoritos/Histórico não devem exigir rolagem interna')
if 'BibleSubTabs.SelectedIndex = 0;' not in main_text:
    problems.append('Bíblia: selecionar favorito/histórico deve retornar à sub-aba Bíblia')
subtab_style=re.search(r'<Style x:Key="SubTabItemStyle".*?</Style>',xaml_text,re.S)
if not subtab_style or 'ControlTemplate' not in subtab_style.group(0) or 'Value="#087F9E"' not in subtab_style.group(0) or 'Value="#FFFFFF"' not in subtab_style.group(0):
    problems.append('Abas internas: seleção deve usar botão azul e texto branco, sem superfície branca do tema Windows')
if 'LyricsTrackNameBox' not in xaml_text or 'LyricsArtistNameBox' not in xaml_text or 'LyricsMoreSourcesButton' not in xaml_text:
    problems.append('Cadastro: metadados e busca precisam permanecer no topo da coluna direita')
if 'Grid.Column="1"' not in xaml_text or 'LyricsLineCardsList' not in xaml_text or 'LyricsSaveButton' not in xaml_text or 'CancelLyricsEditButton' not in xaml_text:
    problems.append('Cadastro: grade de blocos e ações devem permanecer no layout em duas colunas')
if '<TextBlock Grid.Column="0" Text="CADASTRO DE LETRAS"' in xaml_text:
    problems.append('Cadastro: remover o rótulo redundante junto aos campos de título e intérprete')
if 'ManualSyncProgressText' not in xaml_text:
    problems.append('Cadastro: preservar o estado da sincronização manual no rodapé')
footer_start=xaml_text.rfind('<Border',0,xaml_text.find('x:Name="ManualSyncProgressText"'))
footer_end=xaml_text.find('</Border>',xaml_text.find('x:Name="ManualSyncProgressText"')) + len('</Border>')
lyrics_footer=xaml_text[footer_start:footer_end] if footer_start >= 0 and footer_end > footer_start else ''
if 'Grid.RowDefinitions' not in lyrics_footer or 'Grid.ColumnDefinitions' in lyrics_footer or 'Grid.Row="1"' not in lyrics_footer:
    problems.append('Cadastro: rodapé precisa separar texto e botões em linhas, sem comprimir a coluna de avisos')
if 'BibleSourceBox' not in xaml_text or 'VERSÃO BÍBLICA' not in xaml_text:
    problems.append('Bíblia: seletor de versão deve permanecer acima do painel de leitura')
if 'Visibility="Collapsed" Height="0" Width="0"' not in xaml_text or 'Segure para falar (F4)' in xaml_text:
    problems.append('Bíblia: controles visíveis de microfone/voz devem ser removidos sem quebrar referências internas')
if 'matches.Count == 0' not in quick_bible or 'BibleSearchBox.Clear()' not in quick_bible or '!numericBookPrefix' not in quick_bible:
    problems.append('Bíblia: prefixo inválido deve limpar a busca, preservando prefixos numéricos incompletos')
if 'private int ClampBibleQuickChapter(int chapter)' not in quick_bible or quick_bible.count('ClampBibleQuickChapter(') < 3:
    problems.append('Bíblia: capítulo digitado precisa ser limitado ao total do livro, tanto ao digitar quanto ao confirmar')
if 'File.Move(temporaryFile, _bibleShortcutsFile, overwrite: true)' not in main_text:
    problems.append('Bíblia: histórico/favoritos devem ser persistidos com gravação atômica')
if 'RememberBibleHistory();' not in main_text[main_text.find('private async Task ProjectBibleSelectionAsync'):]:
    problems.append('Bíblia: projeção bem-sucedida deve registrar a referência no histórico')
remote_source=open(os.path.join(D,'Services','RemoteControlServer.cs'),encoding='utf-8').read()
if 'bible-books' not in remote_source:
    problems.append('Bíblia: controle móvel deve oferecer sugestões dos livros bíblicos')
lyrics_list=re.search(r'<ListBox x:Name="LyricsLineCardsList".*?</ListBox>',xaml_text,re.S)
if not lyrics_list or not re.search(r'<WrapPanel\s+ItemWidth="272"\s+ItemHeight="170"',lyrics_list.group(0)):
    problems.append('Estúdio: a grade deve manter o WrapPanel responsivo atual (272x170), sem voltar a uma grade fixa')
if lyrics_list and 'UniformGrid Columns="2"' in lyrics_list.group(0):
    problems.append('Estúdio: grade fixa de duas colunas ainda está presente')
if 'várias colunas conforme a largura da janela' not in help_source:
    problems.append('Ajuda: descrever a grade responsiva atual do Estúdio')

# 7) Cartões do Estúdio: o conteúdo do bloco precisa caber inteiro na miniatura.
lyrics_card_template=re.search(r'<ListBox x:Name="LyricsLineCardsList".*?</ListBox>',xaml_text,re.S)
if not lyrics_card_template or not re.search(r'<Viewbox Grid.Row="1"[^>]*Stretch="Uniform"[^>]*StretchDirection="DownOnly"[^>]*>[\s\S]*?<TextBlock Text="\{Binding Text\}" Width="242"',lyrics_card_template.group(0)):
    print('ERRO: o texto integral do cartão precisa caber na miniatura sem corte.')
    sys.exit(1)


# 8) Regressões do pedido atual: rascunho isolado, índices de transcrição e sync salva por equivalência segura.
stage_match=re.search(r'private bool StageLyricsCatalogResult\(.*?(?=\n    private void UpdateLyricsSaveState)',editor_text,re.S)
if not stage_match:
    problems.append('Cadastro: não foi possível localizar StageLyricsCatalogResult')
else:
    stage_body=stage_match.group(0)
    if 'MessageBox.Show' in stage_body:
        problems.append('Cadastro: substituir um resultado não pode abrir modal nem interromper o Ao Vivo')
    if 'StoreLyricsEditorSessionBeforeMediaTransition();' not in stage_body:
        problems.append('Cadastro: rascunho pendente precisa continuar guardado por VideoId')

if 'if (_lyricsEditorHasUnsavedChanges)' not in editor_text or 'Há um rascunho não salvo no Cadastro' not in editor_text:
    problems.append('Ao Vivo: modo automático deve manter o rascunho não salvo fora da projeção')
if 'AutoSyncPlanner.FirstTimedSourceLineIndex' not in main_text:
    problems.append('Reconhecimento: origem dos tempos deve usar o mapeamento do planejador')
if 'matchedIndex >= _automaticCardLines.Count' not in main_text:
    problems.append('Reconhecimento: validar índice correspondente antes de acessar a linha do cartão')
if '_automaticCardLines.Count == 0 || _manualDraftLines.Count == 0' not in main_text:
    problems.append('Reconhecimento: impedir início com sequência vazia')
preview_path=os.path.join(D,'Services','LyricsPreviewService.cs')
preview_text=open(preview_path,encoding='utf-8').read()
next_path=os.path.join(D,'MainWindow.NextLyrics.cs')
next_text=open(next_path,encoding='utf-8').read()
requests_path=os.path.join(D,'MainWindow.Requests.cs')
requests_text=open(requests_path,encoding='utf-8').read()
if 'Width = 860' not in requests_text or 'Height = 680' not in requests_text or 'PreviewMouseWheel += RequestsScrollViewer_PreviewMouseWheel' not in requests_text or 'ScrollToVerticalOffset(scroll.VerticalOffset - e.Delta)' not in requests_text:
    problems.append('Pedidos: janela compacta deve manter rolagem vertical explícita e dimensões legíveis')

if 'await PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback)' not in main_text:
    problems.append('Ao Vivo: reprodução direta deve usar o mesmo resolvedor IA com prioridade CurrentPlayback')
cloud_body = requests_text.split('private async Task CloudTickAsync', 1)[1].split('private (int Added, string Message) ImportMessageText', 1)[0]
if 'deferUiRefresh: true' not in cloud_body or 'ScheduleRequestsRefreshAndPrecheck();' not in cloud_body:
    problems.append('Pedidos: importação simultânea da nuvem deve ser agrupada antes de atualizar a interface')
import_body = requests_text.split('private (int Added, string Message) ImportMessageText', 1)[1].split('private void UpdateRequestsButton', 1)[0]
if 'bool deferUiRefresh = false' not in import_body or 'if (total > 0 && !deferUiRefresh)' not in import_body:
    problems.append('Pedidos: importação precisa permitir pós-processamento diferido por lote')
if 'ScheduleRequestsRefreshAndPrecheck();' not in requests_text or '_requestsPostProcessingScheduled' not in requests_text:
    problems.append('Pedidos: atualização e pré-verificação precisam ser coalescidas no Dispatcher')
if 'ReferenceEquals(_requestsScrollViewer, scroll)' not in requests_text or 'ReferenceEquals(_requestsPanel, panel)' not in requests_text or '_requestsRefreshQueuedAgain = false;' not in requests_text:
    problems.append('Pedidos: callback de rolagem/foco deve ignorar janela antiga fechada ou reaberta')
store_path=os.path.join(D,'Services','SongRequestStore.cs')
store_text=open(store_path,encoding='utf-8').read()
archive_path=os.path.join(D,'Services','PermanentLyricsArchive.cs')
archive_text=open(archive_path,encoding='utf-8').read()
if 'FindEquivalentSavedVideo' not in preview_text or 'SourceVideoId = video.VideoId' not in preview_text:
    problems.append('Pedidos: prévia da Biblioteca deve identificar a ficha-fonte da letra salva')
if 'GetPreparedLyricsPreviewForPlaybackAsync(videoId)' not in main_text or 'RequiresSyncReviewForVideo(preparedLyricsPreview, videoId)' not in main_text or 'BuildSyncReviewMessage(preparedLyricsPreview!, videoId)' not in main_text:
    problems.append('Ao Vivo: candidatos de outra gravação precisam aparecer como NeedsReview; nunca copiar cues sem VideoId exato')
if 'Correspondência ambígua nunca projeta' in main_text or 'FindEquivalentSavedVideo' not in main_text:
    problems.append('Ao Vivo: manter descoberta de candidatas; exigir revisão para gravações diferentes')
if 'SyncReviewMessage' not in main_text or 'Candidata de sincronização de gravação diferente encontrada' not in main_text:
    problems.append('Ao Vivo: identificar explicitamente candidatas de sincronização que exigem NeedsReview')
next_lyrics_path=os.path.join(D,'MainWindow.NextLyrics.cs')
next_lyrics_text=open(next_lyrics_path,encoding='utf-8').read()

if '_requestMetadataGate = new(2, 2)' not in next_lyrics_text or 'await _requestMetadataGate.WaitAsync();' not in next_lyrics_text or '_requestMetadataGate.Release();' not in next_lyrics_text:
    problems.append('Pedidos: metadados devem limitar consultas simultâneas sem bloquear a interface')
remote_queue_path=os.path.join(D,'MainWindow.RemoteQueue.cs')
remote_queue_text=open(remote_queue_path,encoding='utf-8').read()
remote_server_path=os.path.join(D,'Services','RemoteControlServer.cs')
remote_server_text=open(remote_server_path,encoding='utf-8').read()
if 'ApplySavedRequestLyricsPreviewForRemote(request, videoId);' not in next_lyrics_text or 'ApplySavedRequestLyricsPreviewForRemote(request, videoId);' not in remote_queue_text:
    problems.append('Controle remoto: pedido preparado diretamente deve receber a sincronização salva inequívoca')
if 'autoSync = exactSourceTimeline' not in next_lyrics_text or 'HasExactSourceIdentityForVideo(preview, nextId)' not in next_lyrics_text or 'nx.autoSync' not in remote_server_text:
    problems.append('Controle remoto: autoSync só pode ser verdadeiro quando a origem declara exatamente o VideoId de destino')
if '!exactSourceTimeline' not in next_lyrics_text or 'canConfirm =' not in next_lyrics_text:
    problems.append('Controle remoto: não pedir confirmação novamente quando a identidade da timeline já é exata')
if 'SyncReviewMessage' not in editor_text:
    problems.append('Ao Vivo: exibir a mensagem NeedsReview no status do editor')
if 'VideoId de origem coincide exatamente' not in help_source or 'NeedsReview' not in help_source:
    problems.append('Ajuda: explicar identidade exata e revisão de gravações diferentes')
if 'r.synchronized?' not in remote_server_text:
    problems.append('Controle remoto: pedidos com sincronização salva devem ser identificados antes de preparar')
if 'LyricsPreviewService.LibraryMatch(id, _library)' not in next_lyrics_text or '_permanentLyrics?.Find(id, item.Url)' not in next_lyrics_text:
    problems.append('Controle remoto: cartão de pedido deve reconhecer sincronização salva na Biblioteca e no arquivo permanente')
if '_nextLyrics = requestSavedPreview;' not in requests_text or 'FindEquivalentSavedVideo(' not in requests_text:
    problems.append('Pedidos: preparar próxima deve entregar a sincronização salva inequívoca ao carregamento da faixa')
if 'Availability: LyricsAvailability.Library' not in main_text:
    problems.append('Pedidos: equivalência automática deve aceitar somente sincronização já salva na Biblioteca')
if 'GetPreparedLyricsPreviewForPlaybackAsync' not in next_text:
    problems.append('Próxima música: a verificação de letras preparada precisa ser reutilizada ao tocar')
if 'Rascunhos isolados por música' not in help_source or 'correspondência ambígua' not in help_source:
    problems.append('Ajuda: descrever isolamento de rascunho e limite da correspondência automática segura')
remote_help_path=os.path.join(D,'Services','RemoteControlServer.cs')
remote_help=open(remote_help_path,encoding='utf-8').read()
if 'id="t-help"' not in remote_help or 'id="p-help"' not in remote_help or "tab('help')" not in remote_help:
    problems.append('Controle remoto: deve ter uma aba Ajuda acessível no celular')
if 'O rascunho é isolado pelo vídeo' not in remote_help or 'correspondência ambígua' not in remote_help:
    problems.append('Controle remoto: Ajuda deve explicar isolamento de rascunho e sincronização automática segura')
remote_live_path=os.path.join(D,'MainWindow.RemoteLive.cs')
remote_live=open(remote_live_path,encoding='utf-8').read()
now_paste=re.search(r'private string LyricsTextForNowFromRemote\(.*?(?=\n    /// <summary>)',remote_live,re.S)
rebuild_remote=re.search(r'private string RebuildRemoteLyricsCards\(.*?(?=\n    private string BuildRemoteLyricsStateJson)',remote_live,re.S)
if not now_paste or 'if (_lyricsEditorHasUnsavedChanges)' not in now_paste.group(0):
    problems.append('Controle remoto: colar letra na faixa atual deve preservar um rascunho pendente')
if not rebuild_remote or 'if (_lyricsEditorHasUnsavedChanges)' not in rebuild_remote.group(0):
    problems.append('Controle remoto: gerar/reconstruir cartões não pode substituir um rascunho pendente')

# 9) Regressões desta etapa: carregamento direto, remetente/intérprete e contraste dos botões.
if 'ResolveVideoMetadataAsync(videoId, KnownArtists())' not in main_text:
    problems.append('Ao Vivo: carregamento direto precisa identificar o vídeo mesmo sem preparar pela aba Pedidos')
if 'FindEquivalentSavedVideo' not in archive_text:
    problems.append('Arquivo permanente: falta busca por correspondência inequívoca de sincronização salva')
if 'Candidata de sincronização de gravação diferente encontrada' not in main_text or 'FindEquivalentSavedVideo' not in main_text:
    problems.append('Ao Vivo: correspondência por metadados deve permanecer candidata NeedsReview, sem copiar cues de outro VideoId')
if 'public string Artist { get; set; }' not in store_text or 'public string SubmittedName { get; set; }' not in store_text:
    problems.append('Pedidos: intérprete e nome original enviado precisam ser campos independentes')
if 'QueueRequestMetadataResolution(request)' not in next_text or 'MetadataResolved' not in next_text:
    problems.append('Pedidos: identificação título/intérprete deve ocorrer também quando a letra já existe')
if 'Artist = request.Artist' not in requests_text or 'PEDIDO POR' not in requests_text:
    problems.append('Pedidos: intérprete não pode ser confundido com grupo/remetente')
if 'workspace.IsArtistManuallyEdited = true' not in requests_text or 'workspace.IsTrackManuallyEdited = true' not in requests_text:
    problems.append('Pedidos: identificação automática não pode sobrescrever campos editados manualmente')
if 'TextElement.Foreground="{TemplateBinding Foreground}"' not in xaml_text or 'Value="#00A7C4"' not in xaml_text or 'Value="0.82"' not in xaml_text:
    problems.append('Botões: estados pressionado/desabilitado precisam manter rótulos legíveis')
if 'ResolveVideoMetadataAsync' not in preview_text or 'VideoMetadataCache' not in preview_text:
    problems.append('Metadados: resolver e cachear título/intérprete do YouTube por VideoId')

if 'knownArtistSnapshot = (knownArtists ?? Enumerable.Empty<string>()).ToArray()' not in preview_text or 'TrackTitleParser.Parse(details.Title, details.AuthorName, knownArtistSnapshot)' not in preview_text:
    problems.append('Metadados: copiar a lista de intérpretes antes do await para não enumerar coleções WPF fora da thread da UI')
if 'TÍTULO INFORMADO: ' not in requests_text:
    problems.append('Pedidos: preservar o título originalmente enviado de forma visível quando for diferente do título identificado')

# 10) Holyrics: não acumular janelas popup da apresentação rápida ao navegar por versículos.
holyrics_client=open(os.path.join(D,'Integration','HolyricsClient.cs'),encoding='utf-8').read()
if 'QuickPresentationGate.WaitAsync()' not in holyrics_client or 'QuickPresentationGate.Release()' not in holyrics_client:
    problems.append('Holyrics: projeções bíblicas rápidas precisam ser serializadas')
if 'CloseAllQuickPresentationsAsync(settings)' not in holyrics_client or 'HasCurrentQuickPresentationAsync(settings)' not in holyrics_client:
    problems.append('Holyrics: fechar apresentações rápidas anteriores antes de abrir outro versículo')
if 'MaxQuickPresentationsToClose = 24' not in holyrics_client:
    problems.append('Holyrics: limpeza de popups precisa ter limite de segurança')
if '"GetCurrentQuickPresentation"' not in holyrics_client or '"CloseCurrentQuickPresentation"' not in holyrics_client:
    problems.append('Holyrics: usar ações oficiais de consulta e encerramento de apresentação rápida')
native_windows=open(os.path.join(D,'Services','NativeWindows.cs'),encoding='utf-8').read()
if 'CloseQuickPresentationWindows' not in native_windows or 'CountQuickPresentationWindows' not in native_windows or 'PostMessage' not in native_windows:
    problems.append('Holyrics: limpar e verificar todas as janelas rápidas pelo Windows')
if 'NativeWindows.CloseQuickPresentationWindows()' not in holyrics_client or 'NativeWindows.CountQuickPresentationWindows()' not in holyrics_client:
    problems.append('Holyrics: limpeza nativa deve ocorrer antes de abrir nova apresentação bíblica')

if 'GetCurrentQuickPresentation' not in help_source or 'CloseCurrentQuickPresentation' not in help_source:
    problems.append('Ajuda: explicar a prevenção de janelas rápidas acumuladas e permissões do token')

if 'QueueBibleSelectionProjection();' not in main_text or 'ProjectBibleSelectionAfterSelectionAsync' not in main_text:
    problems.append('Bíblia: um clique em um versículo deve projetar a seleção final')
if 'BibleOutputPreview' not in xaml_text or 'AutomationProperties.Name="Projetar versículo"' not in xaml_text:
    problems.append('Bíblia: miniatura e controles laterais acessíveis')
if 'VisualBrush((System.Windows.Media.Visual)window.Content)' not in main_text or 'Holyrics · retorno visual indisponível' not in main_text:
    problems.append('Bíblia: espelho deve usar saída própria real e não simular retorno externo')
if 'EnsureProjectionWindow(activate: false, initializeLyric: false)' not in main_text:
    problems.append('Bíblia: não reativar ou renderizar letra antiga a cada versículo local')
native_bible=open(os.path.join(D,'MainWindow.NativeBible.cs'),encoding='utf-8').read()
if 'await LoadNativeBibleChapterAsync(source, book, chapter, requestId' not in main_text or 'return; // no legacy/API fallback for a native edition' not in main_text:
    problems.append('Bíblia nativa: não consultar fallback para edição licenciada local')
if 'TryGetNativeBibleProjection(source, reference, selected' not in main_text or 'AuthorizationExpiresAtUtc <= DateTimeOffset.UtcNow' not in native_bible:
    problems.append('Bíblia nativa: conferir edição, validade e texto exato antes de projetar')
if 'ImportNativeBibleButton' not in xaml_text or 'ImportNativeBible_Click' not in native_bible:
    problems.append('Bíblia nativa: importação autorizada precisa de entrada explícita')
if 'MouseDoubleClick="BibleVersesList_MouseDoubleClick"' in xaml_text or 'BibleVersesList_MouseDoubleClick' in main_text:
    problems.append('Bíblia: projeção não pode depender de duplo clique')
if 'Um único clique' not in help_source or 'Não é necessário duplo clique' not in help_source:
    problems.append('Ajuda: documentar projeção imediata com um clique')

# 11) Central Bíblica: iniciais e entrada rápida em primeiro plano, sem redesenhar o layout base.
quick_bible=open(os.path.join(D,'MainWindow.QuickBible.cs'),encoding='utf-8').read()
parser_source=open(os.path.join(D,'Models','BibleReferenceParser.cs'),encoding='utf-8').read()
if 'SplitTypedBookPrefix' not in parser_source or 'withoutOrdinal' not in parser_source:
    problems.append('Bíblia: pesquisa precisa aceitar prefixos do nome sem ordinal e iniciais separadas')
if 'BibleQuickEntryOverlay' not in xaml_text or 'BibleQuickEntryBookText' not in xaml_text or 'BibleQuickEntryChapterText' not in xaml_text or 'BibleQuickEntryVerseText' not in xaml_text:
    problems.append('Bíblia: falta o painel de localização rápida Livro/Capítulo/Versículo')
if 'HandleBibleQuickEntryText(e)' not in quick_bible or 'HandleBibleQuickEntryKey(e)' not in main_text:
    problems.append('Bíblia: teclado global precisa alimentar e controlar a localização rápida')
if 'AdvanceBibleQuickEntryAsync' not in quick_bible or 'LocateBibleReferenceAsync(project: true)' not in quick_bible:
    problems.append('Bíblia: o fluxo rápido precisa projetar somente após confirmar o versículo')
if 'ScheduleBibleQuickEntryAutoAdvance' not in quick_bible or 'BibleQuickEntryAutoAdvanceDelayMs = 450' not in quick_bible:
    problems.append('Bíblia: livro único e capítulo devem avançar automaticamente após breve pausa de digitação')
if '_bibleLocalCatalogLoadTask = LoadBibleLocalCatalogAsync()' not in main_text or 'await _bibleLocalCatalogLoadTask' not in quick_bible:
    problems.append('Bíblia: a etapa local deve aguardar o catálogo assíncrono antes de validar o total de versículos')
if 'selectedSource is not { IsHolyrics: true }' not in quick_bible:
    problems.append('Bíblia: a saída Holyrics não pode ser bloqueada pela contagem da prévia local')
if 'Enter continua disponível para avançar imediatamente' not in help_source:
    problems.append('Bíblia: a Ajuda deve documentar avanço automático e Enter como confirmação opcional')
if 'SAM' not in help_source or 'S A M' not in help_source or 'LOCALIZAÇÃO RÁPIDA' not in help_source:
    problems.append('Ajuda: explicar pesquisa por iniciais e painel de localização rápida')
if 'BibleQuickEntryOverlay' not in quick_bible or 'BibleQuickEntryOverlay.Visibility = Visibility.Collapsed' not in quick_bible:
    problems.append('Bíblia: o painel rápido precisa abrir e fechar sem persistir sobre as outras abas')


if 'limpeza remove também a indicação tom alto' not in open(os.path.join(ROOT,'tests','Lyravoxen.TimelineTests','Program.cs'),encoding='utf-8').read():
    problems.append('Teste de regressão: cobrir títulos com indicação tom alto')

# A pessoa precisa suspender somente a sincronização em uso e pesquisar outra,
# sem apagar a ficha salva nem reoferecer imediatamente a mesma correspondência local.
if 'SavedLyricsEnabledBox' not in xaml_text or 'Checked="SavedLyricsEnabled_Changed"' not in xaml_text:
    problems.append('Ao Vivo: falta o controle marcado por padrão para desativar a sincronização salva')
if 'SavedLyricsReviewModeBox' not in xaml_text or 'Checked="SavedLyricsReviewMode_Changed"' not in xaml_text:
    problems.append('Ao Vivo: falta a opção explícita para conferir/editar sem suspender a sincronização ativa')
if 'SavedLyricsReviewModeActiveForCurrentVideo' not in link_text or 'SavedLyricsReviewMode_Changed' not in link_text:
    problems.append('Ao Vivo: modo de conferência precisa ser separado do opt-out da sincronização')
if 'SavedLyricsEnabledBox.IsEnabled = optedOut' not in link_text or 'reviewMode && !_lyricsEditorHasUnsavedChanges' not in link_text:
    problems.append('Ao Vivo: sincronização salva deve ficar marcada e desabilitada até o operador abrir a conferência')
if 'editorLocked = synchronized && !reviewMode' not in editor_text or 'CONFERÊNCIA ATIVA' not in editor_text:
    problems.append('Cadastro: conferir sincronização precisa liberar edição em rascunho sem desligar os cues do Ao Vivo')
if 'CurrentVideoHasSavedSynchronization() && !SavedLyricsReviewModeActiveForCurrentVideo' not in editor_text:
    problems.append('Cadastro: salvar/substituir sincronização exige conferência explícita')
if 'autoplay: autoplay' not in main_text or 'LoadVideoAsync(url, true, autoplay: true)' not in main_text:
    problems.append('Tocar a próxima: precisa iniciar o player YouTube com autoplay explícito')
if 'AppLog.Error("Erro ao carregar o player na etapa' not in main_text or 'A reprodução seguirá com os cues já carregados' not in main_text:
    problems.append('Player: registrar stack trace/etapa e não deixar falha visual do editor bloquear os cues do Ao Vivo')
if 'equivalentCandidates.Count == 1' not in requests_text:
    problems.append('Pedidos: combinar Biblioteca e arquivo permanente antes de decidir se a correspondência salva é única')
if 'TrackName = string.IsNullOrWhiteSpace(savedSource.TrackName) ? target.TrackName : savedSource.TrackName' not in main_text:
    problems.append('Pedidos: metadados da ficha salva devem prevalecer sobre o título bruto do vídeo ao reutilizar sincronização equivalente')
if 'Sugestão sincronizada do catálogo preparada' not in link_text:
    problems.append('Ao Vivo: diferenciar sugestão de catálogo ainda não salva de sincronização salva')
if 'SavedLyricsEnabled_Changed' not in link_text or '_savedLyricsBeforeOverride = savedCues.Select(CloneLyricCue).ToList()' not in link_text:
    problems.append('Ao Vivo: desmarcar precisa guardar os tempos para restaurá-los sem alterar a ficha original')
if 'SavedLyricsOptOutActiveForCurrentVideo' not in editor_text or 'SavedLyricsRestoredActiveForCurrentVideo' not in editor_text:
    problems.append('Cadastro: o opt-out deve liberar busca/edição somente para o VideoId atual e proteger a versão reativada')
if 'ignoreSavedLyricsForVideo' not in main_text or 'if (!ignoreSavedLyricsForVideo && !CurrentRecordingLyricsHeld)' not in main_text:
    problems.append('Ao Vivo: carregamento precisa respeitar o opt-out e suspensão persistente antes de reaplicar tempos')
hold_text=open(os.path.join(D,'MainWindow.RecordingLyricsHold.cs'),encoding='utf-8').read()
hold_store_text=open(os.path.join(D,'Services','RecordingLyricsHoldStore.cs'),encoding='utf-8').read()
if 'RecordingLyricsHoldStore.Shared.SetHeld(id, !held, target)' not in hold_text or 'MessageBoxResult.Yes' not in hold_text:
    problems.append('Letra suspensa: decisão persistente exige confirmação explícita')
if 'ApprovedFingerprint' not in hold_store_text or 'Fingerprint(video)' not in hold_store_text:
    problems.append('Letra suspensa: liberação precisa vincular conteúdo conferido e rejeitar cópias antigas')
if 'CurrentRecordingLyricsHeld ? "" : text ?? ""' not in main_text or 'if (CurrentRecordingLyricsHeld || !_holyricsEnabled) return;' not in main_text:
    problems.append('Letra suspensa: projetores local e Holyrics precisam respeitar suspensão')
remote_status_source=open(os.path.join(D,'MainWindow.Remote.cs'),encoding='utf-8').read()
# The allsrc aggregate deliberately strips string literals. Status-code checks
# must use the raw source and verify the fail-closed value, not just the label.
if ('LyricsAvailability.Suspended => "needsreview"' not in next_lyrics_text or
    'new RemoteAiSyncStatusSnapshot("", "", "needs_review", 0, 0, "recording_lyrics_suspended", false)' not in remote_status_source or
    'var effective = CurrentRecordingLyricsHeld' not in remote_status_source):
    problems.append('Letra suspensa: remoto não deve anunciar prontidão')
request_write_guard = requests_text.split('private bool CanStoreRequestLyrics(', 1)[1].split('private LibraryVideo CreateRequestLyricsArchiveVideo(', 1)[0]
request_candidate_save = requests_text.split('private void SaveRequestLyricsCandidate(', 1)[1].split('private void SaveRequestPlainLyrics(', 1)[0]
request_plain_save = requests_text.split('private void SaveRequestPlainLyrics(', 1)[1].split('private static LyricCue CloneRequestCue(', 1)[0]
request_manual_save = requests_text.split('private void CompleteRequestLyricsSync(', 1)[1]
next_confirm_save = next_lyrics_text.split('private string ConfirmNextLyrics()', 1)[1].split('private (bool Ok, string Message) PrepareNextForRemote(', 1)[0]
if ('RecordingLyricsHoldStore.Shared.WasHeld(videoId)' not in request_write_guard or
    request_candidate_save.count('CanStoreRequestLyrics(') < 2 or
    request_candidate_save.count('RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId)') < 2 or
    request_plain_save.count('CanStoreRequestLyrics(') < 2 or
    'CanStoreRequestLyrics(' not in request_manual_save or
    next_confirm_save.count('RecordingLyricsHoldStore.Shared.WasHeld(videoId)') < 2 or
    next_confirm_save.count('RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId)') < 2 or
    '!ReferenceEquals(_nextLyrics, preview)' not in next_confirm_save):
    problems.append('Letra suspensa: todas as gravações indiretas e confirmações após diálogo precisam preservar decisão e identidade')
saved_audit_source = open(os.path.join(D,'MainWindow.SavedTimelineAudit.cs'),encoding='utf-8').read()
coordinator_source = open(os.path.join(D,'Services','AiPreparationCoordinator.cs'),encoding='utf-8').read()
integration_source = open(os.path.join(D,'MainWindow.AiPreparationIntegration.cs'),encoding='utf-8').read()
if ('QueueSavedTimelineAudit(videoId, preview, priority);' not in integration_source or
    'QueueSavedTimelineAudit(videoId, immediate, AiPreparationPriority.NextTrack);' not in next_lyrics_text or
    'auditExistingOnly: true' not in saved_audit_source or
    'if (job.AuditExistingOnly)' not in coordinator_source or
    'PlanFromStoredProfile(record, localProfiles, out missingCards)' not in coordinator_source or
    'CountPreliminaryMissingCards(video, profile)' not in coordinator_source):
    problems.append('IA: conferência de tempos existentes deve começar em Pedidos e Próxima, usar fila única e não iniciar busca externa')
audit_branch = coordinator_source.split('if (job.AuditExistingOnly)', 1)[1].split('var localNeedsReview', 1)[0]
if ('missingCards > 0' not in audit_branch or
    'confirmar duração real e revisar' not in audit_branch or
    'await _lookup(' in audit_branch or 'await _onlineLookup(' in audit_branch or
    'TryPersistCurrentCues(' in audit_branch):
    problems.append('IA: cobertura preliminar deve permanecer local, somente diagnóstico e dependente da duração real')

if ('AiPreparationStage.Ready' in audit_branch or
    'Publish(CreateStatus(job, AiPreparationStage.NeedsReview, auditMessage));' not in audit_branch or
    '_savedTimelineAuditKeys.TryStart(auditKey, key)' not in saved_audit_source or
    '_savedTimelineAuditKeys.Forget(auditKey, key)' not in saved_audit_source):
    problems.append('IA: conferência antecipada não comprova duração real; deduplicação deve permitir novos registros e recuperar falhas')
cloud_sync_source = open(os.path.join(D,'MainWindow.LyricsCloudSync.cs'),encoding='utf-8').read()
cloud_service_source = open(os.path.join(D,'Services','LyricsCloudSyncService.cs'),encoding='utf-8').read()
if ('RecordingLyricsHoldStore.Shared.IsRecordBlocked(incomingRecord)' not in cloud_sync_source or
    'LyricsCloudSyncService.PreserveProtectedConflict(conflictDirectory, incoming, conflictReason)' not in cloud_sync_source or
    'ShouldPreserveLocalTiming' not in cloud_sync_source or
    '!RecordingLyricsHoldStore.Shared.IsRecordBlocked(video)' not in cloud_service_source):
    problems.append('Nuvem: revisões suspensas/provisórias não devem substituir fichas protegidas; conflito preservado antes do cursor')
if ('video.Cues = LyricsPreviewService.CopyCuesForSavedTarget(preview, videoId);' not in next_lyrics_text or
    'archived.Cues = LyricsPreviewService.CopyCuesForSavedTarget(candidate, videoId);' not in requests_text or
    'CueTimeline.BuildAutomaticProjectionBlock(_cues, activeCueIndex, _maxProjectionLines)' not in main_text):
    problems.append('Próxima/Pedidos: preservar origem, marcar candidatos provisórios e excluir da projeção automática')
if 'SavedLyricsOptOutActiveForCurrentVideo ? null : _library.SelectMany' not in main_text:
    problems.append('Buscar letra: não oferecer novamente a mesma ficha local que o operador acabou de rejeitar')
if 'if (!SavedLyricsOptOutActiveForCurrentVideo && !string.IsNullOrWhiteSpace(_currentVideo.FullLyrics))' not in link_text:
    problems.append('Buscar letra: ao desmarcar a sincronização, não interromper a busca por causa do texto antigo da ficha rejeitada')
if 'if (found && !SavedLyricsOptOutActiveForCurrentVideo &&' not in link_text:
    problems.append('Buscar letra: prévia alternativa não pode criar rascunho de metadados antes de o operador escolher o resultado')
if 'Usar sincronização salva' not in help_source or 'desmarque Usar sincronização salva' not in help_source:
    problems.append('Ajuda: explicar como suspender temporariamente uma sincronização salva')
if 'await PrepareAiLyricsAsync(videoId, AiPreparationPriority.CurrentPlayback)' not in main_text or '_lookup = lookup ?? ((videoId, library) => LyricsPreviewService.CheckAsync(videoId, library));' not in allsrc or '_onlineLookup = onlineLookup ?? ((videoId, library) => LyricsPreviewService.CheckOnlineAsync(videoId, library));' not in allsrc:
    problems.append('Ao Vivo: carregamento direto deve usar o coordenador IA sem perder as buscas local e online do serviço legado')
if 'TryApplyCatalogSynchronizedLyrics(videoId, preparedLyricsPreview)' not in main_text:
    problems.append('Ao Vivo: a prévia sincronizada da próxima precisa entrar no motor de cues antes de iniciar o player')
if 'TryApplyCatalogSynchronizedLyrics(videoId, preview)' not in link_text:
    problems.append('Ao Vivo: sincronização LRCLIB só pode ser aplicada automaticamente quando o VideoId de origem for idêntico')
if 'HasExactSourceIdentityForVideo(preview, videoId)' not in link_text or 'Revisar candidata (NeedsReview)' not in link_text:
    problems.append('Ao Vivo: catálogo sem VideoId exato deve exibir candidata NeedsReview, não aplicar automaticamente')
if 'candidateNeedsReview' not in requests_text or 'Revisar candidata e salvar neste pedido' not in requests_text or 'MessageBox.Show(_requestsWindow ?? this' not in requests_text:
    problems.append('Pedidos: candidata de outra gravação exige confirmação explícita e ficha independente')
if 'candidate.Cues.Count >= 2' not in requests_text or 'candidateNeedsReview ||' not in requests_text or 'candidate.Cues.Select(cue => cue.Text)' not in requests_text:
    problems.append('Pedidos: NeedsReview deve copiar cues para uma ficha independente somente após confirmação')
if 'preview.ArtistMatches' not in link_text or 'preview.Cues.Count < 2' not in link_text:
    problems.append('Ao Vivo: só aplicar automaticamente sincronização temporizada com intérprete/versão confirmados')
if '_catalogPlaybackVideoId = videoId' not in link_text or 'Usar sincronização do catálogo' not in link_text:
    problems.append('Ao Vivo: identificar sincronização do catálogo separadamente da ficha salva para permitir conferência')
if 'IsSafeAutomaticMatch(preview, videoId)' not in next_text or 'RequiresSyncReviewForVideo(preview, videoId)' not in next_text or 'BuildSyncReviewMessage(preview, videoId)' not in next_text:
    problems.append('Próxima música: catálogo sem identidade exata precisa de NeedsReview; somente VideoId exato pode autoaplicar cues')

# Assistente IA: the scope selector is a WPF control even though this project
# also references Windows Forms. Keep the type explicit to avoid CS0104.
ai_panel = __import__("pathlib").Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs"
if ai_panel.is_file():
    ai_source = ai_panel.read_text(encoding="utf-8")
    if "var searchScopeSelector = new System.Windows.Controls.ComboBox" not in ai_source:
        problems.append("Assistente IA: search scope selector must explicitly use the WPF ComboBox")
    if "var searchScopeSelector = new ComboBox" in ai_source:
        problems.append("Assistente IA: unqualified ComboBox reintroduces WPF/WinForms CS0104 ambiguity")
else:
    problems.append("Assistente IA: MainWindow.AiQuickPanel.cs is missing")


# AI sync profile metadata must match the pinned Whisper.NET package and the final cue source.
ai_sync_profiles = __import__("pathlib").Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop/MainWindow.AiSyncProfiles.cs"
if ai_sync_profiles.is_file():
    ai_sync_source = ai_sync_profiles.read_text(encoding="utf-8")
    if '"whisper.net-1.8.1-token-timestamps"' not in ai_sync_source:
        problems.append("Sincronismo IA: engine version must match the pinned Whisper.NET 1.8.1 package")
    if '"whisper.net-1.9.1-token-timestamps"' in ai_sync_source:
        problems.append("Sincronismo IA: stale Whisper.NET 1.9.1 engine identifier is not allowed")
    if "Confidence = profileLexicalCompatibility" not in ai_sync_source:
        problems.append("Sincronismo IA: persisted lexical compatibility must match the final cue source")
    if "profileLexicalCompatibility = forcedAlignmentUsed && forcedAlignmentResult is not null" not in ai_sync_source:
        problems.append("Sincronismo IA: accepted WhisperX cues must use their own lexical coverage metric")
    if "similaridade lexical {forcedAlignmentResult.LexicalCoverage:P0}" not in ai_sync_source or "cobertura de palavras" not in ai_sync_source:
        problems.append("Sincronismo IA: forced-alignment report must distinguish word coverage from lexical similarity")
else:
    problems.append("Sincronismo IA: MainWindow.AiSyncProfiles.cs is missing")


# Async lyrics candidate identity: protect against late profile/catalog responses
profile_apply_count = link_text.count("var profileApplied = await TryApplyValidatedYouTubeProfileAsync(videoId,")
if profile_apply_count != 2:
    problems.append("Ao Vivo: os dois caminhos de perfil YouTube precisam capturar o resultado e revalidar a identidade após o await")
if link_text.count("!ReferenceEquals(_currentVideo, targetVideo)") < 3:
    problems.append("Ao Vivo: respostas assíncronas e erros precisam rejeitar a ficha substituída, mesmo quando o VideoId coincide")
if "_currentCatalogLyricsVideoId = videoId;" not in link_text:
    problems.append("Ao Vivo: candidata de catálogo precisa registrar o VideoId de origem")
candidate_click = re.search(r"private void UseCatalogLyrics_Click\(.*?(?=\n    private |\Z)", link_text, re.S)
if not candidate_click or "_currentCatalogLyricsVideoId, _currentVideo.VideoId" not in candidate_click.group(0):
    problems.append("Ao Vivo: clique em candidata precisa validar o VideoId da música atual")
if "_currentCatalogLyricsVideoId = null;" not in link_text:
    problems.append("Ao Vivo: invalidar candidata também precisa limpar sua identidade de origem")
load_video = re.search(r"private async Task<bool> LoadVideoAsync\(.*?(?=\n    private )", main_text, re.S)
if not load_video or not re.search(r"preparando a transição de mídia.*?\+\+_linkCheckToken;.*?_currentCatalogLyrics = null;.*?_currentCatalogLyricsVideoId = null;", load_video.group(0), re.S):
    problems.append("Ao Vivo: transição efetiva de vídeo precisa invalidar consultas e candidatas anteriores")
play_local = re.search(r"private void PlayLocalAudio\(.*?(?=\n    private )", main_text, re.S)
if not play_local or not re.search(r"\+\+_linkCheckToken;.*?_currentCatalogLyrics = null;.*?_currentCatalogLyricsVideoId = null;.*?_currentVideo = video;", play_local.group(0), re.S):
    problems.append("Áudio local: troca de mídia precisa invalidar consultas e candidatas do vídeo anterior")

# Selective correction entry point is review-only, without player or persistence writes.
repair_ui = (__import__("pathlib").Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop/MainWindow.SavedTimelineAudit.cs").read_text(encoding="utf-8")
repair_handler = repair_ui.split("private void ReviewSavedTimelineRepair_Click(", 1)[-1]
if "ReviewSavedTimelineRepair_Click" not in repair_ui or repair_handler.count("SavedTimelineRepairJournal.BuildReviewDraft(") != 2 or "dialog.ShowDialog() != true" not in repair_handler or "_legacyCueDraftPendingSave = true;" not in repair_handler:
    problems.append("Sincronismo seletivo: revisão deve verificar evidência antes e depois da seleção explícita")
if any(forbidden in repair_handler for forbidden in ("_cues.Clear(", "_cues.AddRange(", "TryPersistCurrentCues(", "CommitTo(", "PublishCueBlock(")):
    problems.append("Sincronismo seletivo: o rascunho não pode alterar o Ao Vivo ou persistir automaticamente")

# Manual profile approval must recheck the exact source and durable library save.
approval_source = (__import__("pathlib").Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop/MainWindow.AiSyncProfiles.cs").read_text(encoding="utf-8")
approval = approval_source.split("private async void ValidateAiSyncProfile_Click(", 1)[-1]
if ("if (!ApprovalStillCurrent() || !IdentityStillCurrent()) return;" not in approval or
    "if (!TryPersistCurrentCues())" not in approval or
    "_cues.AddRange(previousLiveCues);" not in approval or
    "_activeWordCues = appliedWords;" not in approval or
    approval.index("if (!TryPersistCurrentCues())") > approval.index("_activeWordCues = appliedWords;")):
    problems.append("Perfil IA: aprovação precisa revalidar identidade e preservar cues se persistência falhar")

# A late word-slide preparation or error must not restore a discarded sequence.
word_slides = (__import__("pathlib").Path(__file__).resolve().parents[1] / "src/Lyravoxen.Desktop/MainWindow.HolyricsWordSlides.cs").read_text(encoding="utf-8")
for required in ("Interlocked.Increment(ref _holyricsWordGeneration)", "ReferenceEquals(_activeWordCues, words)",
                 "if (!StillCurrent() || !delivered)", "generation != Interlocked.Read(ref _holyricsWordGeneration)",
                 "private Task<bool> QueueHolyricsWordSequenceAsync"):
    if required not in word_slides:
        problems.append("Projeção por palavra: proteção de geração/entrega ausente: " + required)


# Next-track confirmation must not consume a newer prepared selection.
next_media_text = open(os.path.join(D, 'MainWindow.MediaFailover.cs'), encoding='utf-8').read()
next_ready = main_text.split('if (type.GetString() == "ready")', 1)[1].split('if (type.GetString() == "state")', 1)[0]
next_playing = main_text.split('if (type.GetString() == "state")', 1)[1].split('if (type.GetString() != "time")', 1)[0]
if ("var completedVideoId = _pendingQueueVideoId;" not in next_media_text or
    "string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), completedVideoId, StringComparison.Ordinal)" not in next_media_text or
    "if (!ReferenceEquals(_nextOfflineVideo, offline) || _isLoadingVideo) return;" not in main_text or
    "CompletePreparedOnlineNextAfterPlaying();" in next_ready or
    "CompletePreparedOnlineNextAfterPlaying();" not in next_playing or
    next_playing.index("CompletePreparedOnlineNextAfterPlaying();") < next_playing.index("if (playerState == 1)") or
    "nextOfflineSelection: failedQueueSelection, nextOnlineVideoId: failedQueueVideoId" not in main_text):
    problems.append("Próxima: confirmação do player precisa preservar uma nova seleção")
if ("rollback.Restore(_library);" not in next_confirm_save or
    next_confirm_save.index("rollback.Restore(_library);") < next_confirm_save.index("if (!SaveLibrary())")):
    problems.append("Próxima: falha de salvamento precisa restaurar ficha e pastas")

# Offline prepared track is consumed only after opening the selected audio.
local_next_media = open(os.path.join(D, 'MainWindow.MediaFailover.cs'), encoding='utf-8').read()
local_opened = local_next_media.split("private void LocalAudioPlayer_MediaOpened(", 1)[1].split("private void CompletePreparedLocalNextAfterOpen(", 1)[0]
local_complete = local_next_media.split("private void CompletePreparedLocalNextAfterOpen(", 1)[1].split("private void PersistCurrentPlaybackPosition(", 1)[0]
if ("PlayLocalAudio(offline, consumePreparedNext: true);" not in main_text or
    "CompletePreparedLocalNextAfterOpen();" not in local_opened or
    local_opened.find("LocalAudioPlayer.Play();") < 0 or
    local_opened.index("CompletePreparedLocalNextAfterOpen();") < local_opened.index("LocalAudioPlayer.Play();") or
    "!ReferenceEquals(_nextOfflineVideo, selectedOffline)" not in local_complete or
    "!ReferenceEquals(_currentVideo, prepared)" not in local_complete or
    "selectedOnlineId, StringComparison.Ordinal)" not in local_complete or
    "ConsumeConfirmedNext();" not in local_complete or
    "_nextOfflineVideo = null;" not in local_complete or
    "PromoteQueue();" not in local_complete):
    problems.append("Próxima offline: consumir somente após MediaOpened e identidade da seleção")

if problems:
    print('POSSÍVEIS PROBLEMAS:'); [print(' -',p) for p in sorted(set(problems))]; sys.exit(1)
print('csharp_lint: verificações estáticas, continuidade e regressões atuais passaram.')