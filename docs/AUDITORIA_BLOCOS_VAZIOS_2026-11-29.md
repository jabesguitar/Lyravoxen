> **Protocolo obrigatório:** leia [`AGENTS.md`](../AGENTS.md), [`MEMORIA_CONTINUA.md`](../MEMORIA_CONTINUA.md), [`RETOMADA_ATUAL.md`](../RETOMADA_ATUAL.md), [`HISTORICO_CADASTRO_LETRAS.md`](HISTORICO_CADASTRO_LETRAS.md) e [`ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de qualquer novo passo.

# Auditoria — cartões vazios no Cadastro de Letras

**Data:** 29/11/2026  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`  
**Backup do estado anterior:** `backup/cadastro-letras-empty-cards-2026-11-29`  
**SHA preservado:** `f394996454a5ba7f37cb632e67a581e0fde22667`

## 1. Evidência do usuário
A imagem `image(20261129-192446).png` mostra letra completa colada, com estrofes separadas por linhas em branco. Apesar disso, a coluna 'BLOCOS PARA SELECIONAR' está vazia e a prévia informa que aguarda uma frase sincronizada. O botão 'Montar blocos' está comprimido junto ao cabeçalho da coluna de texto.

## 2. Causa identificada no código
- `ManualLyricsBox_TextChanged` apenas marca o rascunho como não salvo; não chama nem agenda o builder.
- `BuildLyricsCards_Click` é o único ponto do editor que analisa a letra e preenche `_lyricsEditorCards`; portanto, a colagem sozinha não gera cartões.
- `ReloadLyricsCardsFromCurrentVideo` constrói cartões quando carrega um cadastro salvo, e o Remote usa `EnsureRemoteLyricsCards`; porém o caminho de colar/editar dentro do Estúdio não faz isso.
- O cabeçalho de ações usa `DockPanel` com último filho `StackPanel` e `LastChildFill=True`; o último painel pode receber toda a área residual, comprimindo os botões.
- `LyricsStructureAnalyzer` já reconhece parágrafos separados por linhas vazias e cabeçalhos de seção; não é necessário trocar a sintaxe da letra nem copiar código de outra aplicação.

## 3. Nova solução aprovada pelo pedido
- Gerar os cartões automaticamente com debounce depois que a pessoa colar/digitar e parar de editar.
- Manter ação explícita 'Montar/atualizar blocos' em layout Grid com largura natural e sem corte.
- Substituir a lista preta vazia por um estado vazio explicativo com ação de recuperação.
- Extrair a composição da sequência para um builder puro, testável sem WPF, que nunca perca seções por ordem salva ausente/desatualizada/inválida.
- Atualizar o Remote Letras para explicar a geração automática e permitir regenerar manualmente, além de selecionar/projetar/marcar/salvar.
- Atualizar RegisterHelp para refletir os controles exatos.

## 4. Referências comparadas
- FreeShow Quick Lyrics: colagem única, grupos com `[Verse]`/`[Chorus]`, quebra por linhas vazias e limite de linhas por slide. <https://freeshow.app/docs/show>
- FreeShow Editing: texto colado atualiza os slides ao perder foco; slides separados por linhas vazias; editor permite dividir/juntar. <https://freeshow.app/docs/editing>
- Quelea: separa letras-fonte da sequência; arrastar/duplo clique/setas e Espaço envia o item ao vivo. <https://quelea-projection.github.io/docs/Song_sequences.html> e <https://quelea-projection.github.io/docs/Shortcuts_and_other_things_that_are_good_to_know.html>
- OpenLP: blocos V1/C1 etc. e ordem de versos separada; alerta para seções que não entram na sequência. <https://manual.openlp.org/songs.html>
- EasyWorship: edição nas abas Words/Slides, rótulo e texto por slide, Ctrl+Enter divide slide. <https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs>
- ProPresenter Reflow: dividir, combinar e revisar quebras com prévia. <https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter>
- As referências são usadas como padrão de comportamento. Nenhum código, ícone ou texto protegido será copiado.

## 5. Escopo protegido
Somente ManualSyncTab, lógica de cartões, área `p-lyrics` no controle, RegisterHelp, testes diretamente ligados e documentação. Próxima Música, player, Offline, Pedidos, Bíblia, temas, navegação e integração Holyrics compartilhada permanecem fora do diff.

## 6. Status da implementação
**Implementada e aprovada no CI #1206.** O builder, a geração automática, a recuperação vazia, a atualização no Remote, Help coverage, Playwright 134/134, Build WPF, timeline e os três artefatos passaram. O teste visual no computador do usuário e a projeção física/Holyrics continuam pendentes.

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
