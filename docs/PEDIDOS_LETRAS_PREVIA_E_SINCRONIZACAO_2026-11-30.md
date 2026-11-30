> **Protocolo obrigatório:** leia AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, HISTORICO_CADASTRO_LETRAS.md e ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md antes de agir. Registre a próxima etapa no GitHub antes de modificar código.

# Pedidos: prévia, busca e sincronização de letras — 30/11/2026

**Estado:** implementado; CI #1237 SUCCESS. O plano e a auditoria originais foram preservados abaixo.  
**Repositório:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**Base aprovada:** 03c3eac551847f466fcaed6021dea03619dbcc11 (CI #1225 SUCCESS).  
**Backup:** backup/request-lyrics-workspace-2026-11-30, criado a partir da base acima.

## 1. Pedido do usuário

- Para pedidos sem letra sincronizada, mostrar prévia e permitir encontrar/associar letra sem sair da janela Pedidos.
- Pesquisar versões e deixar o operador conferir título, intérprete e texto antes de salvar.
- Se o catálogo só oferecer texto sem tempos, oferecer uma sincronização de uso simples, sem exigir a bancada complexa de Cadastro de Letras.
- Não alterar a lista principal/Biblioteca, histórico, pedido ou fila ao pesquisar/associar.
- Não interromper, pausar, buscar, trocar, alterar volume ou saída da música que está tocando.
- Preservar as ações atuais de Pedidos e não alterar nada que já funciona.
- Atualizar a Ajuda; só alterar Controle Remoto se o fluxo realmente exigir.

## 2. Auditoria confirmada

- MainWindow.Requests.cs constrói os cartões de forma dinâmica em RefreshRequestsWindow. Cada cartão já mostra RequestLyricsLine e tem os botões Preparar próxima, Baixar offline, Abrir link e Descartar pedido.
- RequestLyricsLine mostra o estado resumido e algumas linhas de uma prévia em cache; não possui busca, lista de versões ou associação direta.
- PrecheckRequestLyrics usa _lyricsQueued e _lyricsGate para limitar consultas LRCLIB, evitando consultas concorrentes. O novo fluxo deve respeitar essa proteção.
- LyricsPreviewService.SearchByNamesAsync escolhe um único melhor resultado. Precisamos expor resultados múltiplos para o operador escolher, sem alterar o método existente usado por outras áreas.
- PermanentLyricsArchive.Save e Find já persistem/recuperam uma LibraryVideo pela chave youtube:<videoId>, sem exigir cadastro na Biblioteca.
- LoadVideoAsync procura _permanentLyrics pelo ID exato do YouTube e recupera texto/cues ao carregar o vídeo. Logo, vincular a letra ao arquivo permanente é suficiente para que uma reprodução futura recupere a sincronização.
- TapSyncPlanner.SplitStanzas e BuildCues já permitem marcar uma vez no início de cada estrofe e estimar os tempos intermediários das linhas.

## 3. Pesquisa independente de projetos e licenças

| Projeto | Verificação | Aplicação como referência |
|---|---|---|
| LRCLIB API — https://lrclib.net/docs | API pública sem chave; pesquisa devolve resultados com plainLyrics e/ou syncedLyrics; User-Agent identifica o cliente. O endpoint de correspondência exata recomenda duração próxima e admite diferença pequena. | Listar versões, mostrar a condição real de sincronização e exigir escolha humana. |
| LRCGET — https://github.com/tranxuanthang/lrcget | Cliente oficial do LRCLIB, voltado a localizar e baixar arquivos LRC; licença MIT. | Usar o padrão de cliente de catálogo e formato LRC, sem importar código. |
| LRC Editor — https://github.com/yaiol/lrc-editor | Editor aberto MIT: marcação de uma linha por tecla, compensação de latência humana e revisão. | Inspiração para marcação simples, sem copiar implementação. |
| LRC Tap — https://github.com/retrokidworks/lrc-tap | Editor aberto MIT: Enter marca a linha, Backspace desfaz a última marcação e há ajustes finos. | Inspiração para marcação e desfazer. |
| ELYSY — https://github.com/gabrielxcom/elysy | Projeto MIT que usa Demucs/WhisperX para alinhamento por palavra e oferece modo manual. | Não incluir como dependência nesta etapa: instala modelos e runtime local maiores do que o necessário para a proposta. |

Nenhum código será copiado. O fluxo mantém a consulta gratuita LRCLIB e usa o TapSyncPlanner que já pertence ao Lyravoxen. O catálogo pode retornar a gravação errada, playback, tom diferente, medley ou uma versão com letra diferente; a seleção humana e a prévia são obrigatórias. Um resultado plain text nunca será rotulado como sincronizado.

## 4. Fluxo proposto dentro do cartão Pedidos

### A. Buscar e conferir
- Adicionar um Expander independente dentro de cada cartão: Buscar ou preparar letra.
- Pré-preencher título usando o nome do pedido e intérprete usando conjunto/cantor; ambos editáveis.
- Mostrar vários candidatos LRCLIB com título, intérprete, status Sincronizada ou Somente texto, quantidade de tempos e primeiras linhas.
- Não selecionar nem salvar automaticamente um resultado. A escolha é explícita.
- Se não houver resultado, permitir colar texto manualmente no mesmo painel, sem scraping de sites.

### B. Letra que já contém tempos
- Botão Usar esta letra neste pedido salva título, intérprete, texto e cues no arquivo permanente vinculado ao ID exato do vídeo.
- Não adiciona o vídeo a _library, não altera _history, SongRequestStore/pedidos.json, fila nem a próxima música preparada.
- O pedido continua na lista.
- Se já existir sincronização permanente para esse vídeo, a substituição fica bloqueada por padrão; não sobrescrever uma sincronização existente sem confirmação explícita.

### C. Resultado somente em texto
- Gravar primeiro apenas o texto no arquivo permanente, ainda marcado como sem tempos.
- Oferecer uma ação separada para Preparar como próxima mantendo o pedido na lista. Não substituir uma próxima música existente e não tocar automaticamente.
- Quando o vídeo exato do pedido estiver carregado e tocando, permitir Marcar início da estrofe. O comando lê somente o segundo atual já observado pelo player e não envia comandos a ele.
- Uma marcação por estrofe; TapSyncPlanner distribui tempos aproximados entre as linhas. Exibir claramente que são tempos estimados.
- Oferecer desfazer a última marcação e concluir. Ao concluir, persistir cues no arquivo permanente e atualizar a timeline em memória apenas quando o vídeo atual corresponder ao ID exato.
- Se outra música estiver carregada, a marcação fica desabilitada com explicação. O vídeo não é pausado, buscado, reiniciado ou alterado.

## 5. Arquivos autorizados e áreas protegidas

**Arquivos planejados:**
- src/Lyravoxen.Desktop/Services/LyricsPreviewService.cs — busca de múltiplos candidatos e classificação sincronizada/texto-only.
- src/Lyravoxen.Desktop/MainWindow.Requests.cs — Expander por pedido, busca, seleção, colagem, marcação por estrofe, desfazer e concluir.
- src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs — mostrar o arquivo permanente na linha resumida e evitar precheck redundante.
- src/Lyravoxen.Desktop/MainWindow.Help.cs — explicar o novo fluxo de Pedidos.
- tests/Lyravoxen.TimelineTests/Program.cs — seleção de candidatos, associação por ID, arquivo permanente e TapSyncPlanner.
- Documentação de continuidade e este relatório.

**Proteção estrita:** não alterar MainWindow.xaml, NextMusicTab, UI geral do player, áudio/volume/roteamento, YouTube/WebView, Biblioteca/lista principal, histórico, modelo SongRequest, pedidos.json, Worker/formulário, Bíblia, Estúdio, Remote mobile, RemoteControlServer ou integração compartilhada Holyrics. A janela Pedidos recebe apenas controles dinâmicos nos cartões já existentes. A ação Preparar próxima atual continua intacta.

## 6. Critérios de aceite

1. Pedido sem letra apresenta busca e prévia dentro do próprio cartão.
2. Resultados múltiplos mostram título/intérprete e diferenciam cues sincronizadas de texto sem tempos.
3. Escolha sincronizada salva somente no arquivo permanente para o VideoId exato; lista/Biblioteca/histórico/pedidos JSON/fila permanecem inalterados.
4. Texto sem tempos continua assim até marcação e conclusão.
5. Marcação só habilita quando o VideoId daquele pedido é o vídeo atual; não controla o player.
6. Concluir salva cues permanentes; ao reabrir o mesmo vídeo, LoadVideoAsync recupera texto e tempos.
7. Pedido continua na lista após buscar, associar ou usar a nova preparação não destrutiva.
8. A ação antiga Preparar próxima e as demais ações continuam funcionando.
9. Ajuda, testes e CI completo passam; diff de áreas protegidas vazio.

## 7. Estado no registro

- Base: commit 03c3eac, CI #1225 SUCCESS, build e artefatos Windows publicados.
- Backup antes do código: backup/request-lyrics-workspace-2026-11-30.
- Pesquisa e auditoria concluídas. Implementação ainda não iniciada.
- Próxima ação: implementar o painel inline e os métodos de busca/associação, depois testes e Ajuda, CI completo e revisão do diff.


## 8. Resultado da implementação — 30/11/2026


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

### Checklist do aceite
- [x] Expander e pesquisa no próprio cartão Pedidos.
- [x] Candidatos múltiplos com título/intérprete, preview e status de sincronização/texto.
- [x] Escolha humana e aviso se intérprete divergir.
- [x] Arquivo permanente por VideoId, sem inserção na Biblioteca ou alteração do pedido/fila.
- [x] Proteção contra substituir cues sincronizadas já existentes.
- [x] Texto-only, marcação por estrofe, desfazer, concluir e retomar após reabrir.
- [x] Busca limitada e serializada, User-Agent e tratamento Retry-After.
- [x] Help atualizado; controle remoto não precisou ser alterado.
- [x] CI completo #1237 com os dois jobs SUCCESS e pacotes publicados.
- [ ] Teste manual real de LRCLIB, marcação no player e projeção no PC/Holyrics.
