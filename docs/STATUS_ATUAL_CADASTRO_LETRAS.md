> **Protocolo obrigatório:** antes de alterar qualquer arquivo, leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [HISTORICO_CADASTRO_LETRAS.md](HISTORICO_CADASTRO_LETRAS.md) e [ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre a intenção no GitHub antes de implementar.

# Estado atual — Cadastro de Letras

**Data:** 29/11/2026  
**Branch:** feature/lyrics-structure-fast-sync  
**Backup anterior:** backup/pre-cadastro-rebuild-2026-11-29 (SHA b0b1d25582753c13bac8ff884c1e50014fe6a7d0)

## Objetivo ativo
Substituir a interface de três etapas rejeitada por uma bancada única, mais direta, em que Título + Intérprete localizam a música, letra original e sequência ficam no mesmo contexto e seleção/prévia/projeção são imediatas. Preservar dados e serviços existentes; atualizar somente Remote Letras e RegisterHelp.

## Implementado nesta rodada (CI #1148 aprovado)
- ManualSyncTab convertida em uma página de trabalho. A letra original fica à esquerda; sequência, prévia e projeção ficam à direita; salvar/cancelar permanece sempre visível.
- Pesquisa principal conectada a Título + Intérprete, reutilizando o método LRCLIB e as escolhas existentes de importar texto ou letra com tempos. A pesquisa alternativa está recolhida em Mais opções.
- Ao Vivo e Cadastro exibem somente Título e Intérprete como campos de identificação. Autor/Compositor foi ocultado, mas MusicComposerBox e LyricsComposerNameBox continuam vinculados e ocultos para preservar dados existentes/importados.
- Ferramentas avançadas continuam disponíveis em expansores: fontes e arquivos, Whisper local, marcação, ajustes temporais, timeline e sincronização. Não foram removidas.
- RegisterHelp reescrita para a bancada única, pesquisa por dois campos, sequência, Auto/Manual, projeção, atalhos, rascunho/salvamento e operação móvel.
- Remote Letras mostra título/intérprete, permite selecionar/projetar, navegar, repetir/mover, salvar/descartar e marcar o início do bloco selecionado enquanto há música tocando.
- Teste Playwright do controle remoto atualizado para marcar o bloco selecionado e verificar disponibilidade do botão.

## Pesquisa comparativa concluída
- FreeShow Quick Lyrics: colagem em um campo, agrupamento por [Verse]/[Chorus], auto assignment e limite de linhas por slide.
- OpenLP: texto-fonte/seções separados da ordem de execução, repetição por referência.
- ProPresenter Reflow: texto e slides ajustados em contexto, dividir/combinar slides com atalhos.
- Quelea: ordem de seções separada, drag/drop, setas, Espaço para mover o item ao vivo; licença GPL-3.0 confirmada.
- EasyWorship, WorshipTools, SongSelect, Letras.mus.br e Holyrics mantêm análise/limitações registradas no relatório de pesquisa.
- Código GPL/proprietário de terceiros não foi copiado; foram adaptados princípios de fluxo.

## CI e validação
- CI-base #1118: SUCCESS nos dois jobs e três artefatos gerados antes desta remodelagem.
## CI #1148 — validação concluída
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46225101430
- Commit validado: 71c9add2e0b60a4ada9ced01d49d760e37332220.
- Jobs cloud-worker-tests e build: SUCCESS.
- Continuidade: SUCCESS; serviço de mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok, 0 falhas; formulário público: 25 ok, 0 falhas; Playwright mobile: 124 ok, 0 falhas.
- Windows: motor nativo Rust, Build WPF, Test cue timeline, ZIP portátil, upload Windows x64, upload portable, criação e upload do instalador: SUCCESS.
- Artefatos: Windows x64 15296001299 (86,692,378 bytes); portable 15296225365 (86,686,360 bytes); installer 15295762465 (61,828,824 bytes).
- O primeiro Playwright da rodada #1147 teve uma única falha por manter uma expectativa antiga de exibir Autor/Compositor no telefone. A asserção foi corrigida para exigir somente intérprete e a reexecução #1148 passou com 124/124.
- **Teste manual do usuário:** pendente para 30/11/2026. Testar com música real, projetor/Holyrics, teclado, marcação móvel, salvar/cancelar e ajuste temporal. O CI não substitui essa validação.

## Limites conhecidos que permanecem
- Whisper continua sendo reconhecimento incremental local durante playback, não forced alignment integral antecipado.
- Identificação automática de seções é heurística e exige revisão onde houver ambiguidade.
- Sync cloud ainda cobre cadastros associados a vídeos YouTube; fichas MP3/WAV puramente locais permanecem fora da sincronização.

## Próxima ação
O CI e os três pacotes estão aprovados. No próximo teste manual, conferir a usabilidade da bancada, busca por título/intérprete, teclas, projeção/Auto/Manual, marcação remota, salvamento/cancelamento e integração Holyrics. Registrar qualquer correção após o retorno do usuário.

## Nova etapa de usabilidade — 29/11/2026
- Captura do usuário identificou ausência visual da lista de blocos, navegação por setas sem foco previsível e prévia horizontal pequena.
- Backup criado: `backup/pre-block-navigation-preview-2026-11-29` (`cef9e90ab9739a465afbf421d334a28d599c02dc`).
- Em andamento: reservar altura para lista, mostrar cartões individualmente sem agrupamento colapsável, prévia 4:3/quase quadrada com anterior/próximo lateral, foco explícito no mouse e atalhos de navegação/salvamento.
- Código/CI desta etapa ainda pendentes; áreas protegidas permanecem fora do escopo.


## Complemento de escopo — Remote Letras
- Adicionar pesquisa LRCLIB online no telefone com Título + Intérprete, prévia dos resultados e importação de texto ou de letra temporizada para o rascunho.
- Fluxo remoto: selecionar cartão projeta; marcar início do cartão selecionado durante a reprodução; salvar/descartar permanece explícito.
- Implementação e testes remotos ainda pendentes.


## Terceira rodada — implementação e validação concluídas (CI #1183)
- Cartões sempre visíveis/selecionáveis, lista sem grupos colapsáveis e espaço reservado.
- Prévia quase quadrada com anterior/próximo lateral.
- Mouse, setas, Enter, Espaço e Ctrl+S conectados; teclas não interceptam os campos de texto nem a linha do tempo.
- Remote Letras inclui LRCLIB online, prévia e importação de texto/tempos; selecionar cartão projeta e marcar início registra o tempo no rascunho; Enter dispara pesquisa.
- Preserva título/intérprete digitados pelo operador e atualiza apenas o que faltava.
## CI #1183 — conclusão final da terceira rodada (29/11/2026)
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46266596045
- Commit validado: `949fd92d4882a90d45f34f8bb3e53e4865d93754` na branch `feature/lyrics-structure-fast-sync`.
- Ambos os jobs `cloud-worker-tests` e `build`: SUCCESS.
- Continuidade: SUCCESS; mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok/0 falhas; formulário: 25 ok/0 falhas; Playwright mobile: 132 ok/0 falhas.
- Windows: Restore, toolchain Rust, motor nativo, Build WPF, timeline, pacote portátil, Windows x64, instalador e uploads: SUCCESS.
- Artefatos: Windows x64 `15311903148` (86,701,857 bytes); portable `15312037926` (86,696,077 bytes); installer `15311883375` (61,834,501 bytes).
- CI intermediário #1178 encontrou ausência de `LyricsEditorStatus` no XAML novo e ambiguidade do tipo `ComboBox`; ambos foram corrigidos e a execução #1180 passou no build WPF/timeline/pacotes. Em #1183 a versão final com preservação de metadados e busca por Enter repetiu tudo com sucesso.
- Diff contra o backup `backup/pre-block-navigation-preview-2026-11-29` (`cef9e90ab9739a465afbf421d334a28d599c02dc`): 11 arquivos alterados, todos do Cadastro de Letras, Remote Letras, Ajuda, testes e continuidade; nenhum arquivo/área protegida foi alterado.
- A branch `feature/lyrics-structure-fast-sync` não foi mesclada em `main`.
- **Pendente exclusivamente teste manual do usuário:** abrir a versão no computador de uso, carregar uma faixa real, verificar cartões, mouse/setas, prévia, Ctrl+S, pesquisa remota, importação, marcação e projeção no telão/Holyrics. CI não substitui esse teste físico.
## Estado atual / pendência manual
- Código e artefatos aprovados no CI #1183. Teste físico com música, projetor e Holyrics ainda não foi executado nesta sessão e deve ser feito pelo usuário. Não modificar áreas protegidas.


## 29/11/2026 — Quarta rodada: cartões não aparecem após colar a letra
- **Novo pedido do usuário:** rejeitou de novo a tela porque, mesmo com a letra-fonte carregada, o painel central está completamente vazio; o cabeçalho da letra tem botão parcialmente espremido/oculto; o usuário quer solução funcional baseada nos aplicativos de referência, cópia de segurança no GitHub, Ajuda e controle atualizados, sem tocar no que funciona.
- **Captura real anexada:** `image(20261129-192446).png`. Mostra quatro blocos de texto separados por linhas em branco; painel '2. BLOCOS PARA SELECIONAR' vazio, prévia 'Aguardando uma frase sincronizada...' e ação 'Montar blocos' parcialmente comprimida no cabeçalho da primeira coluna.
- **Diagnóstico confirmado por leitura do código:** `ManualLyricsBox_TextChanged` apenas chama `SetLyricsEditorDirty`; não solicita a montagem da sequência. `BuildLyricsCards_Click` só é executado no clique de 'Montar blocos', no carregamento da música ou quando o Remote chama `EnsureRemoteLyricsCards`. Logo, colar/digitar na caixa pode deixar a lista vazia indefinidamente até o operador encontrar e conseguir acionar o botão.
- **Defeito visual confirmado no XAML:** o cabeçalho da letra usa `DockPanel` com `LastChildFill=True` (padrão); o último `StackPanel` com ações é preenchido pelo DockPanel em vez de manter largura natural. Na captura o botão de montagem está comprimido/encoberto. A ação manual não é clara nem confiável.
- **Parser atual conferido:** `LyricsStructureAnalyzer.Analyze` separa por linhas em branco e cabeçalhos [Verso]/[Refrão]/[Ponte], constrói Sections e ExecutionOrder. O exemplo da captura tem estrofes com linhas em branco; não exige uma nova sintaxe nem substituição do parser.
- **Backup antes da nova rodada:** branch `backup/cadastro-letras-empty-cards-2026-11-29`, criada do HEAD `f394996454a5ba7f37cb632e67a581e0fde22667`. Esta branch preserva exatamente a versão que gerou a captura.
- **Plano de correção:** (1) acrescentar um builder puro/testável de cartões a partir de LyricsStructureAnalysis, preservando ordem/ocorrências/linhas por slide e garantindo fallback para seções sem ordem salva/inválida; (2) gerar/atualizar cartões automaticamente após colar/digitar e pequena pausa (debounce), sem depender de encontrar botão; (3) manter botão manual 'Montar/atualizar blocos' sempre visível em Grid, não DockPanel LastChildFill; (4) exibir empty-state com instrução e botão de recuperação, nunca painel central sem explicação; (5) sincronizar contador/prévia/seleção; (6) atualizar Help e teste mobile para refletir geração automática e possibilidade de regenerar a partir do telefone.
- **Referências técnicas a aplicar:** FreeShow Quick Lyrics (colagem única, grupos e linhas em branco), Quelea (lista de seções e sequência separadas, setas/atalhos), OpenLP (blocos de verso/coro distintos de ordem) e EasyWorship/ProPresenter (edição e quebra manual de slides com ação explícita). Não copiar código de terceiros.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/MainWindow.xaml` (somente ManualSyncTab); `MainWindow.LyricsEditor.cs`; novo `Models/LyricsCardSequenceBuilder.cs`; `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`; `tests/Lyravoxen.TimelineTests/Program.cs`; `MainWindow.Remote.cs`/`MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente na área `p-lyrics` se precisar do comando de regenerar; `MainWindow.Help.cs` somente RegisterHelp; documentos de continuidade e novo relatório MD.
- **Proteção de escopo:** não alterar Próxima Música, player geral, biblioteca offline, Pedidos, Bíblia, temas, navegação global, projeção compartilhada ou integração Holyrics compartilhada. Não fazer merge em `main`.
- **Critério de aceite:** usando o texto exato da captura, pausar após colar deve gerar cartões visíveis sem clicar; cartões têm conteúdo/ocorrências corretas; o cabeçalho não corta os botões; o empty-state explica como recuperar; mouse/setas/Enter/Espaço continuam; celular consegue ver/gerar/selecionar/projetar/marcar/salvar; Ajuda cobre rótulos; build/tests/Help/Playwright e artefatos verdes.


## Estado concluído — CI #1206
## 29/11/2026 — Quarta rodada encerrada: cartões automáticos e CI #1206
- **Pedido preservado:** a captura do usuário mostrava letra-fonte completa, lista vazia e botão de montar comprimido. Solicitou reconstrução funcional, cópia de segurança, Ajuda e Remote atualizados, sem tocar nas áreas em funcionamento.
- **Cópia de segurança antes do código:** `backup/cadastro-letras-empty-cards-2026-11-29`, SHA `f394996454a5ba7f37cb632e67a581e0fde22667`.
- **Causa comprovada:** `ManualLyricsBox_TextChanged` só marcava o rascunho como alterado; não chamava a geração de cartões. O método `BuildLyricsCards_Click` só era chamado por botão, carregamento de cadastro ou solicitação lazy no Remote. O cabeçalho usava `DockPanel LastChildFill=True`, que comprimia as ações.
- **Implementação:** novo `LyricsCardSequenceBuilder` puro/testável converte análise em cartões, mantém ocorrência separada de texto-fonte e recupera seções ausentes em ordem salva parcial/desatualizada/índices inválidos.
- **Geração automática:** após colar/editar, DispatcherTimer com debounce de 650 ms constrói os cartões; ao limpar texto, reseta lista/preview/estado vazio.
- **Ação manual corrigida:** o cabeçalho passou de DockPanel para Grid + WrapPanel; botão visível `↻ Atualizar blocos` tem largura natural. Lista vazia mostra instrução e botão `Gerar cartões agora`, em vez de painel preto sem explicação.
- **Proteção ao salvar:** se o texto atual não for igual ao texto-fonte da última montagem, `Salvar cadastro` força a reconstrução antes de gravar. Não salva uma nova letra com os cartões antigos.
- **Remote Letras:** botão `↻ Gerar/atualizar cartões` envia `lyricsbuild` ao computador, com bloqueio quando não há texto-fonte. Seleção/projeção, marcação durante reprodução e salvar/descartar permanecem; Playwright cobre regeneração pelo telefone.
- **Ajuda:** novos rótulos dos botões locais e remotos adicionados em RegisterHelp; Help coverage passou.
- **Teste real da captura:** texto da captura foi convertido por teste em 4 blocos-fonte, 4 ocorrências e 5 cartões com no máximo 3 linhas; validou texto do primeiro cartão, inexistência de cartões vazios, recuperação de ordem salva parcial e índices inválidos.
- **CI:** #1206, run https://github.com/jabesguitar/Lyravoxen/actions/runs/46302040247; commit `5915d55a5ae769513df391da156611c8605ae8e3`; jobs `cloud-worker-tests` e `build`: SUCCESS.
- **Resultados auxiliares:** Help coverage OK; C# static OK; offline OK; Worker 54/54; formulário 25/25; Playwright mobile 134/134.
- **Windows:** Restore, motor nativo, Build WPF, timeline, ZIP portable, upload Windows x64, upload portable, geração e upload do instalador: SUCCESS.
- **Artefatos:** instalador `15326806218` (61,835,461 bytes); Windows x64 `15326795506` (86,706,684 bytes); portable `15325774464` (86,700,288 bytes).
- **Diff contra o backup:** 16 arquivos, todos em Cadastro de Letras, builder de cartões, área `p-lyrics`, Ajuda, testes e documentação. `MainWindow.Remote.cs` recebeu apenas a rota `lyricsbuild`; nenhum comando de outra aba foi alterado. Próxima Música, player geral, Offline, Pedidos, Bíblia, temas e projeção compartilhada não aparecem no diff.
- **Não foi feito merge em `main`.**
- **Limite honesto:** build, parser/builder e controles passaram nos testes automatizados; não houve execução visual do WPF no computador do usuário nem teste real de projetor/Holyrics nesta sessão. Essa conferência física permanece pendente.


## Atualização adicional — Controle remoto com pesquisa externa e colagem (29/11/2026)
- **Estado:** implementado e CI aprovado no commit [`9e6062b`](https://github.com/jabesguitar/Lyravoxen/commit/9e6062b4c0a76a45fb0c1836f12340cc45a893e1).
- A aba Letras do Controle permite pesquisar externamente por título/intérprete, copiar manualmente, colar em um campo dedicado e enviar para geração automática de cartões no Estúdio do computador.
- O comando `lyricspaste` reaproveita o builder atual, mantém o texto como rascunho, protege alterações pendentes e não salva automaticamente. LRCLIB e colagem legada Ao Vivo continuam disponíveis.
- Testes: móvel 140/140; Worker 54/54; pedidos 25/25; Help coverage, C# static, WPF, timeline e pacotes: SUCCESS. [CI #46307559756](https://github.com/jabesguitar/Lyravoxen/actions/runs/46307559756).
- **Artefatos publicados:** `Lyravoxen-Windows-x64` (ID `15329001716`, 86.7 MB); `Lyravoxen-Windows-x64-portable` (ID `15329085611`, 86.7 MB); `Lyravoxen-Installer-Windows-x64` (ID `15328602315`, 61.8 MB).
- **Pendente:** validar manualmente a operação no celular real e a saída do projetor/Holyrics. Não fazer merge em `main` sem autorização.


## 29/11/2026 — Nova reconstrução do Estúdio, integração automática de letras salvas e Central Bíblica (REGISTRO PRÉ-CÓDIGO)
- **Pedido explícito do usuário:** começar novamente a interface do Cadastro de Letras; cards grandes ocupando quase toda a tela; painel lateral para editar/pesquisar/transições; seleção projeta imediatamente em um clique; comando visível para sair/limpar projeção; teclas de atalho; espelho mobile no Controle Remoto. O layout anterior está rejeitado, mas os dados/modelos/importadores/serviços existentes devem ser preservados.
- **Operação ao vivo:** rascunho de editor não pode bloquear troca/tocar próxima música. Letra sincronizada salva deve ser usada automaticamente. O rascunho precisa ser guardado por VideoId, sem salvar nem descartar automaticamente.
- **Bíblia:** o usuário autorizou corrigir a prévia placeholder de Holyrics e redesenhar busca por prefixo/livro + placas de capítulo/versículo em painel moderno.
- **Pesquisa e referências:** FreeShow, ProPresenter, WorshipTools Presenter, OpenLP, EasyWorship, Holyrics, SongSelect e Letras.mus.br auditados. Report específico documenta os links, padrões e distinção de licença. Nenhum código/brand/conteúdo protegido será copiado.
- **Causas localizadas:** LoadVideoAsync pergunta sobre draft antes de recuperar cues; UpdateBiblePreview exibe placeholder e ReloadBibleChapterTextAsync não carrega texto quando selecionada fonte Holyrics; PrepareNextForRemote precisa priorizar match exato de letra sincronizada salva.
- **Backup anterior ao patch:** backup/rebuild-studio-bible-live-2026-11-29, base 161abad44a5aeb82a63d15f5bcd99f7b15ce0d78.
- **Área autorizada neste pedido:** ManualSyncTab; UI/preview e busca da Central Bíblica pedidas; cache/restauração do draft por vídeo; lookup de letra sincronizada ao preparar pedido; área Letras de Remote; Ajuda e testes. Player/áudio/roteamento, YouTube/WebView, outras abas/temas/serviços permanecem protegidos.
- **Status:** plano e backup registrados; código ainda não alterado. Próxima ação: implementar draft por vídeo e lookup de cue, redesenhar ManualSyncTab/Controles e Bíblia, atualizar Help/tests e executar CI.


## 30/11/2026 — Nova etapa: letras dentro de Pedidos (registro pré-código)
- **Pedido do usuário:** para pedidos sem letra sincronizada, criar prévia e busca de letra dentro da janela Pedidos; permitir escolher versão correta e vincular ao vídeo do pedido; se só houver texto, oferecer sincronização simples sem passar pelo cadastro complexo. Não sair de Pedidos, não alterar a lista de músicas, não sobrescrever sincronização existente, não interromper a música atual. Atualizar Ajuda; Controle móvel somente se necessário.
- **Auditoria:** os cartões já mostram estado resumido por RequestLyricsLine, mas não permitem procurar/selecionar candidatos. SearchByNamesAsync escolhe um único melhor resultado; PermanentLyricsArchive já guarda letra independente por youtube:videoId, e LoadVideoAsync recupera esse arquivo sem inserir a música na Biblioteca. TapSyncPlanner já distribui linhas entre marcações por estrofe.
- **Pesquisa externa:** LRCLIB API (busca pública sem chave; User-Agent/rate limit); LRCGET (cliente LRCLIB, MIT); LRC Editor (MIT, marcação por tecla); LRC Tap (MIT, marcação e desfazer); ELYSY (MIT, Demucs/WhisperX/modelos locais, não adequado como dependência leve nesta etapa). Links, achados e limites no relatório docs/PEDIDOS_LETRAS_PREVIA_E_SINCRONIZACAO_2026-11-30.md.
- **Arquitetura proposta:** múltiplos candidatos LRCLIB com escolha humana; associar ao arquivo permanente pelo ID exato, sem alterar _library, _history, pedidos JSON ou fila. Para resultados texto-only, uma marcação por estrofe com o vídeo exato carregado e usando apenas o tempo já observado pelo player; sem controlar áudio.
- **Backup:** backup/request-lyrics-workspace-2026-11-30, base 03c3eac551847f466fcaed6021dea03619dbcc11 (CI #1225 aprovado).
- **Arquivos planejados:** LyricsPreviewService.cs, MainWindow.Requests.cs, MainWindow.NextLyrics.cs (status/resumo), MainWindow.Help.cs, tests/Lyravoxen.TimelineTests/Program.cs e documentos.
- **Proteção:** player/áudio/volume/roteamento, NextMusicTab, Bíblia, Estúdio, Biblioteca/lista, histórico, Worker/formulário, modelo JSON de pedido, Remote mobile e integração compartilhada Holyrics permanecem fora do escopo. A ação Preparar próxima atual continua intacta.
- **Estado:** pesquisa, auditoria, backup e registro pré-código concluídos; código ainda não alterado. Próxima ação: implementar o painel independente no cartão Pedidos e os testes.


## Estado operacional — 30/11/2026
**Etapa Pedidos concluída:** busca/seleção de versões, prévia inline, associação por ID exato no arquivo permanente, texto-only com marcação por estrofe e restauração da etapa ao reabrir cartão. CI #1237 SUCCESS. Pendente teste manual LRCLIB, marcação real, áudio/projeção no PC.


## 30/11/2026 — Implementação concluída: prévia e sincronização de letras dentro de Pedidos
- **Estado:** implementado e validado por CI completo. Código final: [5ef1292](https://github.com/jabesguitar/Lyravoxen/commit/5ef1292436fe723408b5f3e50754f20610db851f). CI #1237: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46336568751), ambos os jobs verdes.
- **Painel por pedido:** cada cartão tem Expander “Buscar ou preparar letra”, título/intérprete editáveis, busca LRCLIB, lista de candidatos com prévia e identificação separada de SINCRONIZADA ou SOMENTE TEXTO, além de colagem manual.
- **Associação sincronizada:** salva letra e cues no arquivo permanente usando o ID exato do YouTube. Não insere faixa em _library, não grava _history, não altera SongRequestStore/pedidos.json/fila nem remove pedido. O resumo RequestLyricsLine/Precheck reconhece biblioteca e arquivo permanente.
- **Proteção de versão:** candidatos sem correspondência clara do intérprete pedem confirmação; uma sincronização já existente na Biblioteca ou no arquivo permanente não é substituída pelas ações novas. Texto existente só é substituído com confirmação.
- **Texto-only:** pode ser salvo sem tempos; o cartão restaura essa etapa ao reabrir. Preparar como próxima é ação independente que mantém o pedido e não troca uma próxima diferente já preparada. A marcação é habilitada somente quando o mesmo VideoId está tocando; marca início de cada estrofe, desfaz a última e conclui via TapSyncPlanner. Tempos intermediários são estimados e sinalizados para revisão. Ao concluir, cues são persistidas no arquivo permanente e copiadas para a timeline em memória da faixa atual; a projeção volta ao modo automático.
- **Catálogo responsável:** busca serializada com _lyricsGate, User-Agent do projeto, até 4 consultas/20 resultados, 750 ms entre consultas e uma tentativa limitada que respeita Retry-After para resposta 429. Nenhum scraping ou código externo foi copiado.
- **Ajuda:** LiveHelp/Pedidos explica o novo painel e os estados. Controle remoto/mobile permaneceu intocado porque este recurso pertence à janela desktop Pedidos.
- **Testes CI #1237:** offline media SUCCESS; Help coverage SUCCESS; C# static SUCCESS; Worker 54/54; formulário de pedidos SUCCESS; Playwright mobile 143/143; native engine SUCCESS; WPF Build SUCCESS; cue timeline SUCCESS; ZIP portátil, Windows x64 e instalador publicados. Nenhum job falhou.
- **Artefatos publicados:** Windows x64 (15341135100), ZIP portátil (15340756328), instalador (15340711334). Disponíveis em Actions > Artifacts no link do CI.
- **Diff revisado:** 11 arquivos, somente documentos, MainWindow.Requests.cs, MainWindow.NextLyrics.cs, LyricsPreviewService.cs, MainWindow.Help.cs e testes. MainWindow.xaml, Biblioteca/lista principal, histórico, modelo SongRequest/pedidos.json, Worker/formulário, player/serviço de áudio/roteamento, NextMusicTab, Bíblia, Estúdio, RemoteControlServer/mobile e integração compartilhada Holyrics ficaram fora do diff.
- **Limitações e pendências manuais:** o CI usa resultados sintéticos e não prova a disponibilidade real do LRCLIB na rede do operador. Confirmar no PC uma busca, uma associação LRC, um texto-only com marcações e a reprodução/projeção do vídeo correto; revisar os tempos aproximados. Links não-YouTube não têm ID exato para esta associação. Não foi realizado teste físico do projetor/Holyrics nesta sessão.
