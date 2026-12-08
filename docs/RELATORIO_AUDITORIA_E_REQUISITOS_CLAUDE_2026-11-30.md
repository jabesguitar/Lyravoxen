# Auditoria e solicitação de continuidade — Estúdio de Letras, Central Bíblica, Ao Vivo e Controle Remoto

**Data:** 30/11/2026  
**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch auditada:** `feature/lyrics-structure-fast-sync`  
**HEAD auditado:** `d1332ee8dc8daa282bbc239dab4ca06a5ecdb4f6`  
**Build:** [Windows build #1270 — SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46347295746)  
**Backups a preservar:** `backup/pre-live-bible-studio-2026-11-29-479d5b0`, `backup/portable-startup-failure-2026-11-30-444baad`, `backup/rebuild-studio-bible-2026-11-29`.

## 1. Objetivo solicitado pelo usuário (requisitos, não sugestões)

O usuário autoriza reconstruir do zero as interfaces da **Central Bíblica** e do **Estúdio de Letras**, sem ficar preso ao layout atual do Lyravoxen. A implementação deve ser funcional, clara, rápida de operar e visualmente próxima dos padrões de interação demonstrados nas imagens do Holyrics/Rolyrics e FreeShow, sem copiar código, marca ou conteúdo protegido.

Requisitos mandatórios:
1. **Central Bíblica:** campo de pesquisa por prefixo e referência; ao digitar as letras iniciais de um livro, localizar/destacar o livro correspondente. Ex.: `sa` → Salmos; também abreviações e nomes completos. Depois selecionar capítulo e versículo em placas/botões grandes e visíveis, como no Holyrics/Rolyrics. Navegação e seleção devem atualizar referência e texto de prévia corretamente. Deve ser possível selecionar capítulo e um ou vários versículos e projetar a seleção.
2. **Estúdio de Letras:** cartões maiores, mas com mais cartões simultaneamente visíveis — não apenas dois cartões gigantes. Grade responsiva com múltiplas colunas, aproveitando quase toda a janela. Reduzir rolagem da lateral; ferramentas secundárias minimalistas e agrupadas, sem esconder funções essenciais. Um clique seleciona/projeta; anterior/próximo, estado de projeção e sair/limpar telão claros. A interface pode ser refeita sem preservar o layout atual.
3. **Ao Vivo:** música com sincronização salva para o VideoId exato deve tocar com seus cues automaticamente. Não exibir pergunta/modal sobre rascunho do Estúdio durante troca/preparação/execução ao vivo. Rascunhos precisam permanecer isolados por VideoId, preservados sem salvar nem descartar silenciosamente. Não tocar, pausar, buscar ou reiniciar o player apenas por editar/projetar cartão.
4. **Pedidos:** quando o usuário preparar um pedido como próxima música, se houver sincronização salva para o mesmo VideoId, carregar e usar automaticamente a letra/cues; não exigir busca, conferência ou confirmação manual. Pedido continua sujeito ao fluxo normal de fila e não deve substituir uma próxima já preparada sem regra explícita.
5. **Controle remoto:** se a implementação alterar ou acrescentar as áreas Ao Vivo, Bíblia ou Letras no desktop, atualizar apenas os painéis/ações correspondentes no controle remoto. Não alterar áreas móveis não relacionadas.
6. **Ajuda:** atualizar o botão Ajuda e os textos por aba sempre que comportamento, comandos ou interface forem realmente alterados. A Ajuda deve refletir o produto entregue, não prometer recursos ainda pendentes.
7. **Proteção:** não mexer em áudio/player/transporte/roteamento, YouTube/WebView, Biblioteca Offline, histórico, modelo JSON/Worker/formulário de Pedidos, temas, integração compartilhada Holyrics ou abas fora do escopo, salvo evidência de bug diretamente ligado e teste que justifique. Não mesclar em main sem autorização.
8. **Continuidade:** antes de alterar código, ler AGENTS.md, .github/copilot-instructions.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md e este documento. Registrar plano/backup e depois atualizar memória, histórico, retomada e Ajuda. Não marcar proposta como aprovada sem confirmação do usuário; os requisitos acima, contudo, foram expressamente autorizados.

## 2. Estado de repositório e build verificado

- Branch: `feature/lyrics-structure-fast-sync`.
- HEAD: `d1332ee8dc8daa282bbc239dab4ca06a5ecdb4f6`.
- CI #1270: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46347295746), com jobs Linux e Windows concluídos com sucesso.
- Artefatos publicados no run #1270:
  - `Lyravoxen-Installer-Windows-x64` — ID `15344982645`.
  - `Lyravoxen-Windows-x64-portable` — ID `15344951611`.
  - `Lyravoxen-Windows-x64` — ID `15344906658`.
- #1270 documenta e incorpora a correção da exceção no portable: `AutoLyricsProjectionToggle` disparava `Checked` durante a construção do XAML, antes de `ManualLyricsBox` existir. O log apontou `TargetInvocationException` / `NullReferenceException` em `LyricsProjectionMode_Checked`. A correção introduziu guarda de inicialização e retirou `IsChecked="True"` do XAML.
- O log da máquina também mostra falha ao carregar o Whisper nativo por falta de AVX2 e, na captura, zero frases temporizadas para a faixa carregada. São fatos separados da correção do portable. O CI verde não prova execução física em todos os PCs.
- O build #1270 **não é prova** de que os requisitos de redesenho da Bíblia/Estúdio ou o fluxo de Pedidos foram concluídos no uso real.

## 3. Auditoria técnica — fatos encontrados no código do HEAD

### Central Bíblica
Arquivos:
- `src/Lyravoxen.Desktop/MainWindow.xaml`
- `src/Lyravoxen.Desktop/MainWindow.QuickBible.cs`
- `src/Lyravoxen.Desktop/MainWindow.xaml.cs`
- `src/Lyravoxen.Desktop/Services/BibleReaderService.cs`
- `src/Lyravoxen.Desktop/Models/BibleReferenceParser.cs`

Achados:
- A UI atual já possui quatro áreas em colunas: livros, capítulos, versículos e prévia; usa ListBox/WrapPanel com itens numerados e campo de busca.
- `BibleSearchBox_KeyDown` chama `ExpandTypedBookPrefix()` e `LocateBibleReferenceAsync(project: true)` ao pressionar Enter.
- `LocateBibleReferenceAsync` aceita referência de livro/capítulo/versículo via `BibleReferenceParser.TryParseReference`, atualiza as seleções de livro/capítulo e recarrega a prévia.
- Selecionar livro carrega capítulos e define capítulo 1; selecionar capítulo recarrega texto; selecionar versículos atualiza a prévia; duplo clique/Enter pode projetar.
- `ReloadBibleChapterTextAsync` usa tradução local gratuita para prévia inclusive quando fonte selecionada é Holyrics. A saída Holyrics permanece a versão instalada/selecionada no Holyrics; não rotular a prévia local como se fosse necessariamente a ARC do Holyrics.
- A tela da captura do usuário mostra uma UI funcional, mas ainda não corresponde ao comportamento visual/ergonômico desejado: as placas e áreas não têm a mesma distribuição/ênfase que o usuário pediu. Fazer novo design, mantendo parser, serviço de leitura, integração e projeção já funcionais.

Pendências a implementar/testar:
- Busca incremental real por prefixo: a digitação das primeiras letras deve filtrar/destacar e permitir escolher rapidamente o livro, sem exigir fluxo confuso. Garantir que digitar não dispare projeção acidental.
- Grade de livros com categorias/abreviações e seleção por teclado; grade de capítulos e versículos com placas consistentes, responsivas e sem rolagem desnecessária.
- Permitir seleção de faixa de versículos de forma previsível, refletindo intervalo na referência e na prévia.
- Melhorar prévia com referência, versão real da prévia, origem da saída e estado de conexão Holyrics bem separados.
- Revisar o comando de tecla inicial para prefixo de livro e as iniciais de referência; testar abreviações ambíguas, números de livros e nomes completos.
- Testes de parser e de UI/state; teste manual com `sa`, `Sl 23`, `Jo 3:16`, `1 Co 13:4-7`, seleção de capítulo e intervalo.

### Estúdio de Letras
Arquivos:
- `src/Lyravoxen.Desktop/MainWindow.xaml` (região `ManualSyncTab`)
- `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs`
- `src/Lyravoxen.Desktop/MainWindow.Help.cs`
- `src/Lyravoxen.Desktop/MainWindow.Remote.cs` / componentes de serviço remoto correspondentes.

Achados:
- A grade atual usa `UniformGrid Columns="2"`, com `MinHeight="196"` e margens grandes. Isso explica a crítica do usuário: dois cartões grandes ocupam o espaço e reduzem a quantidade visível.
- O layout atual ainda contém contêineres com rolagem, inclusive lista de cartões e painel lateral. O usuário explicitamente prefere mais cartões visíveis e menos rolagem lateral.
- `LyricsLineCardsList_SelectionChanged` atualiza prévia e tempo; seleção/projeção no primeiro clique já é comportamento pretendido/ligado por eventos, preservar se funcionar.
- `SaveLyricsEditor_Click` grava os metadados, texto, ordem e cues; chama `CommitTo(_currentVideo)`, substitui `_cues`, chama `PersistCurrentCues()`, limpa flags de rascunho e atualiza estado.
- O método de salvar tem uma proteção que bloqueia salvar quando `CurrentVideoHasSavedSynchronization()` é true. Isso pode proteger uma sincronização já existente, mas precisa ser verificado contra o relato de cadastro manual não persistido: distinguir corretamente novo cadastro sem cues, sincronização parcial, cues carregadas do arquivo permanente e rascunho manual. Não remover proteção sem teste; oferecer fluxo explícito de edição/versionamento se o usuário quiser alterar uma sincronização salva.
- A grade de duas colunas e os controles atuais não cumprem o novo pedido de “mais cartões ao mesmo tempo”. Recriar a composição visual com grade responsiva (por exemplo, 3 colunas em largura média, 4 em janela ampla, 2 em janela estreita; tamanho mínimo de cartão legível), cartões com hierarquia tipográfica, destaque de seção/ocorrência/tempo/estado e painel lateral compacto recolhível ou docked.
- Manter o texto original, parser/estrutura, ocorrências, ordem de execução, marcação de tempos, desfazer, ajustes finos, sincronização e persistência. Não simplificar removendo ferramentas úteis; agrupar as avançadas.

Pendências:
- Reproduzir a falha relatada: cadastro manual, marcar tempos, salvar, sair/trocar faixa, reabrir mesmo VideoId e confirmar se texto/cues/ordem permanecem e são usados no Ao Vivo.
- Criar testes de ida e volta de persistência e identidade de vídeo; cobrir cadastro sem cues, parcialmente marcado, totalmente marcado, rascunho e sincronização já salva.
- Implementar layout responsivo de múltiplos cartões visíveis e lateral minimalista sem ocultar ações essenciais.
- Atualizar controle remoto na área Letras apenas se os comandos/estado apresentados forem afetados pela nova grade; manter as ações de projeção e rascunho por VideoId.

### Ao Vivo e rascunhos
- Existe `CurrentVideoHasSavedSynchronization()`, que verifica cues no vídeo atual, na biblioteca pelo VideoId exato e no arquivo permanente pelo VideoId/URL.
- `UpdateLyricsEditorAvailability()` bloqueia campos de edição e pesquisa quando a gravação tem sincronização salva; comportamento de proteção existe.
- `StageLyricsCatalogResult(...)` ainda contém uma confirmação quando `_lyricsEditorHasUnsavedChanges` está ativo, com opções de salvar, descartar/cancelar ou manter editando. A ocorrência desse modal no fluxo de troca precisa ser rastreada e removida do caminho Ao Vivo; não remover confirmação de substituição dentro do próprio editor sem substituto seguro.
- O histórico do projeto já registrou a causa anteriormente: `LoadVideoAsync` consultava confirmação de descarte antes de recuperar cues; outra etapa afirma que a rotina não tinha chamador no HEAD #1255. A auditoria atual deve resolver essa contradição lendo todos os chamadores e testando, não confiar em texto antigo isolado.
- O pedido do usuário é inequívoco: nenhuma pergunta sobre rascunho quando a música já possui letra sincronizada; música sincronizada deve tocar imediatamente com seus cues. Rascunho de outra música não pode interromper ou ser aplicado à faixa atual.
- O log do PC mostrou uma faixa com zero frases temporizadas carregadas no momento da captura. Identificar se era a gravação certa, se o catálogo tinha somente texto, se a sincronização estava salva e se o ID era idêntico; não presumir que o build #1270 corrigiu isso.

### Pedidos — próxima música
- O arquivo `MainWindow.Requests.cs` implementa o painel “Buscar ou preparar letra” no cartão do pedido.
- O histórico registra que a implementação #1237 busca versões LRCLIB, grava letra sincronizada no arquivo permanente pelo ID exato e oferece sincronização por marcação de estrofe para texto-only.
- O código da preparação da próxima faixa deve ser rastreado até `PrepareNextForRemote`, `RefreshNextLyricsPreview`, `PrepareOldestRequestForRemote` e o caminho que define `_nextVideoUrl`. A execução precisa priorizar cues existentes por VideoId e não depender de botão “Verificar/Confirmar letra” quando a letra já existe.
- Não declarar pronto apenas porque há funções de busca/associação. Fazer teste de integração real: pedido recebido → preparar como próxima → tocar próxima → cues carregadas → avanço automático/projeção. Verificar sem rede e com rede se aplicável, sem alterar o player.

### Controle remoto
- O serviço remoto já expõe comandos para `lyricsstate`, `lyricsproject`, `lyricsclear`, `lyricsmark`, `lyricsstep`, `lyricsmode`, `lyricssave`, `lyricsdiscard`, `lyricsrepeat`, `lyricsmove`, `reqnext`, `reqreplace` e referências Bíblicas (`ref`, `next`, `prev`, `chnext`, `chprev`, `project`, `clear`).
- Não reescrever protocolo remoto. Atualizar apenas estado/ações que mudarem no desktop, preservando contratos existentes e testes Playwright/mobile. Adicionar testes de regressão para comandos usados no celular.
- Confirmar que área Letras no celular apresenta grade compatível, texto de cartão legível, estado de sincronização e projeção; Bíblia permite digitar prefixo/referência e navegar sem ação surpresa; Ao Vivo continua funcional.

## 4. Plano de execução recomendado (ordem obrigatória)

1. Criar/confirmar branch de backup a partir do HEAD #1270 e registrar escopo.
2. Fazer mapa de chamadores do modal de rascunho e fluxo de cues: `LoadVideoAsync`, `StageLyricsCatalogResult`, `PrepareNextForRemote`, `RefreshNextLyricsPreview`, `PlayNextButton_Click`, `PrepareOldestRequestForRemote`. Documentar quais caminhos chamam confirmação.
3. Criar testes focados de persistência e lookup por VideoId; corrigir primeiro a falha do cadastro manual não reaparecer. Não alterar o player.
4. Corrigir isolamento do rascunho para que a troca ao vivo não mostre modal e preserve o draft em sessão separada por VideoId.
5. Validar Pedidos: pedido com cues já salvas deve ficar pronto para tocar e usar sincronização sem confirmação manual; não substituir uma próxima existente indevidamente.
6. Reconstruir a Central Bíblica em commit isolado, preservando parser/serviços/projeção; testar prefixos e referências.
7. Reconstruir o Estúdio em commit isolado, com grade responsiva de 2–4 cartões por linha conforme largura, cartões legíveis, menos scroll, sidebar minimalista/recolhível e seleção em um clique.
8. Atualizar Controle remoto nas áreas afetadas, Ajuda e testes de cobertura.
9. Rodar CI completo, revisar diff e comparar com backups; confirmar que arquivos protegidos não mudaram.
10. Atualizar `MEMORIA_CONTINUA.md`, `docs/HISTORICO_CADASTRO_LETRAS.md`, `RETOMADA_ATUAL.md` e Ajuda com o que foi realmente implementado e os resultados do CI.
11. Não mesclar em `main` nem remover backups sem autorização.

## 5. Critérios de aceite — não encerrar etapa sem todos

- [ ] Cadastro manual persiste texto, metadados, ordem e cues e reaparece ao reabrir o mesmo vídeo.
- [ ] Faixa com sincronização salva não abre confirmação/modal ao entrar ou trocar no Ao Vivo.
- [ ] Rascunho de outra faixa permanece preservado e não contamina a faixa atual.
- [ ] Pedido com letra sincronizada pelo VideoId toca como próxima com cues automáticas; nenhum passo manual de verificar/confirmar.
- [ ] Central Bíblica: prefixo `sa` encontra Salmos; abreviações e referências completas funcionam; placas de livro/capítulo/versículo selecionam corretamente; intervalo de versículos e prévia estão corretos.
- [ ] Estúdio: 3–4 cartões legíveis visíveis em janela larga; menos rolagem; painel lateral compacto; seleção projeta com um clique; teclas e sair/limpar funcionam.
- [ ] Controle remoto das áreas alteradas continua funcional e reflete estados corretos.
- [ ] Ajuda por aba corresponde à implementação real.
- [ ] CI completo verde e teste manual no PC/Holyrics realizado ou explicitamente listado como pendente.
- [ ] Nenhuma regressão em player/áudio, biblioteca, histórico, pedidos/Worker, outras abas ou integração Holyrics.

## 6. Instrução para o agente de desenvolvimento

Não responder apenas com plano. Implementar em etapas pequenas com backup, testes e commits. Não refazer o que já funciona sem necessidade. Quando um comportamento estiver comprovado por teste, registrar evidência (arquivo, teste, resultado e commit). Se algo não puder ser validado, declarar pendente. Não inventar resultado de teste manual.

**Prioridade imediata:** resolver primeiro o relato de cadastro manual que não fica sincronizado e garantir que a faixa com letra sincronizada nunca abre modal na aba Ao Vivo. Em seguida, validar Pedidos como próxima; depois reconstruir as interfaces Bíblia e Estúdio e sincronizar o Controle remoto/Ajuda.


## 30/11/2026 — Execução funcional e validação CI #1292
- **Branch:** `feature/lyrics-structure-fast-sync`; backup anterior ao código: `backup/pre-execution-2026-11-30-15d2d6d`.
- **CI #1292:** [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46354921225), commit `6e3cc8233d15bff32949b859618f4506cd7785c5`. Jobs cloud-worker-tests e build Windows passaram. Testes: offline media, Help coverage, C# static, Worker, formulário público, mobile remote, WPF publish, native adblock engine e cue timeline. O teste mobile passou completo.
- **Estúdio:** MainWindow.xaml trocou a grade fixa de duas colunas por WrapPanel com itens 238×158, margem 5 e cartão com altura mínima 148; a coluna principal ganhou proporção maior (3.25*:0.82*) e a lateral ficou mais compacta. A grade quebra automaticamente conforme a largura. MainWindow.Help.cs descreve o layout atual. Build WPF passou; conferência visual na resolução do PC do usuário continua pendente.
- **Bíblia:** BibleReferenceParser agora oferece FindBookByPrefix, reutilizado pela tela QuickBible. Pesquisa por prefixos e abreviações preserva o restante da referência e não projeta automaticamente. Testes aprovados: sa→Salmos, Sl 23, 1 Co 13:4-7, Jo 3:16 e Jó 1:1; o primeiro ensaio revelou colisão Jo/Jó e a correção passou na rodada #1292. Layout da Bíblia foi reequilibrado para ampliar a prévia e dar mais área às placas. Controle remoto já passa pelo mesmo fluxo compartilhado de referência; nenhuma alteração desnecessária no protocolo remoto.
- **Persistência:** TimelineTests ganhou round-trip real de LyricsEditorDraft → LibraryVideo → PermanentLyricsArchive → Find por VideoId, validando título do YouTube preservado, metadados digitados, letra, cues manuais, seções, ordem e ajustes de tempo; também confirma que outro VideoId não herda a sincronização. Todos esses testes passaram em #1292.
- **Ao Vivo:** C# static check agora exige que LoadVideoAsync preserve o rascunho anterior, restaure o rascunho do VideoId atual, recupere cues salvas e não abra MessageBox de confirmação na troca. O caminho já fazia isso no HEAD auditado; a alteração foi proteger por teste de regressão, sem tocar player/áudio.
- **Pedidos:** a auditoria de código confirmou que PrepareNextForRemote consulta LibraryMatch e arquivo permanente por VideoId, e LoadVideoAsync recupera o arquivo permanente ao tocar. Ainda falta teste manual ponta a ponta com um pedido real, música e projeção; não alterar fila nem Worker sem falha reproduzida.
- **Artefatos #1292:** Windows x64 ID `15348445933`; portable ID `15347986813`; instalador ID `15347608037`. Disponíveis em Actions > Artifacts no run #1292. A CI confirma build/empacotamento, não execução física no PC do usuário.
- **Pendências físicas:** abrir o novo portable no computador afetado; conferir layout Bíblia/Estúdio em tela real; testar um pedido com sincronização salva e projetar no monitor/Holyrics; testar áudio/Whisper no hardware (o log anterior reportou falta de AVX2 para Whisper). Não declarar essas tarefas concluídas sem evidência.

## Situação após execução #1292
O relatório original era um handoff de pendências. A primeira rodada funcional já implementou a grade responsiva do Estúdio e o helper de busca incremental da Bíblia, adicionou testes de round-trip do cadastro/arquivo permanente e regressão de isolamento de rascunhos no Ao Vivo. CI #1292 SUCCESS. Ver `docs/PLANO_EXECUCAO_TESTES_2026-11-30.md` e a seção mais recente de `RETOMADA_ATUAL.md` para os artefatos e pendências físicas. A etapa de Pedidos ainda precisa de teste real ponta a ponta; não declarar concluída.
