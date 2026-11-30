# ADENDO — ajuste visual único dos cartões (30/11/2026)

- Backup preservado em `backup/pre-block-text-fit-2026-11-30-0641f3e`.
- Uma única alteração funcional: o texto no cartão do Estúdio reduz proporcionalmente para caber inteiro, sem cortar o começo/fim. Número de linhas configurado, conteúdo enviado à projeção, sincronização e demais áreas permanecem sem mudança.
- Registro: `docs/HISTORICO_AJUSTE_BLOCOS_PROJECAO_2026-11-30.md`.
- Controle remoto e Ajuda não alterados: nenhuma nova ação/comando ou instrução de uso foi adicionada.
- Aguardando CI da alteração para registrar resultado.

---

# RETOMADA — Cadastro de Letras v1.1 (30/11/2026)
> Protocolo: ver `AGENTS.md`. Objetivo ativo: validar no CI e no PC a nova aba. Próxima ação: rodar o CI; se o build falhar, ler o log e corrigir só a causa. Detalhes em `docs/HISTORICO_CADASTRO_LETRAS.md`.

---



## 30/11/2026 — Confirmação final da branch/documentação no CI #1294
- Commit de documentação final: b820d48f7871dc3262d023927cd1e01a4f45c307.
- CI #1294: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46355620052). A rodada validou continuidade, offline media, Help coverage, C# static, Worker, formulário, Playwright mobile, WPF build, native engine, cue timeline, ZIP portátil, Windows x64 e instalador.
- Os arquivos de código funcional permanecem exatamente os do commit #1292 6e3cc8233d15bff32949b859618f4506cd7785c5; #1294 revalidou a branch após os registros documentais.
- Artefatos #1294: Windows x64 15348547155; portable 15347778955; instalador 15348043290. Disponíveis em Actions > Artifacts.
# RETOMADA ATUAL — RESULTADOS DA EXECUÇÃO FUNCIONAL #1292 (30/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Código testado:** [6e3cc82](https://github.com/jabesguitar/Lyravoxen/commit/6e3cc8233d15bff32949b859618f4506cd7785c5)  
**CI:** [#1292 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46354921225)  
**Backup:** `backup/pre-execution-2026-11-30-15d2d6d`  
**Relatório técnico:** [Relatório de auditoria e handoff](docs/RELATORIO_AUDITORIA_E_REQUISITOS_CLAUDE_2026-11-30.md).

## Entregue e validado automaticamente
- [x] Backup criado antes de qualquer alteração funcional.
- [x] Estúdio: grade responsiva WrapPanel (238×158), mais cartões por tela, lateral proporcionalmente menor e Help atualizado.
- [x] Bíblia: função compartilhada FindBookByPrefix; prefixos/abreviações e sufixos de referência cobertos por testes; ambiguidade Jo/Jó corrigida.
- [x] Layout bíblico: prévia ampliada e colunas de seleção reequilibradas.
- [x] Persistência: round-trip de cadastro, metadados, cues, seções, ordem e ajustes no arquivo permanente por VideoId; outro ID não herda a sincronização.
- [x] Ao Vivo: teste estático protege restauração de rascunho por VideoId e ausência de modal em LoadVideoAsync; player/áudio não foram modificados.
- [x] Ajuda: textos refletem o layout atual e o comportamento da busca bíblica.
- [x] Testes offline, Help coverage, C# static, Worker, formulário, Playwright mobile, WPF build e timeline passaram.
- [x] Portable ZIP, pacote Windows x64 e instalador foram gerados.

## Artefatos #1292
- Windows x64: ID `15348445933`.
- ZIP portátil: ID `15347986813`.
- Instalador: ID `15347608037`.
- Link: [Actions #1292 — Artifacts](https://github.com/jabesguitar/Lyravoxen/actions/runs/46354921225).

## Pendências que exigem PC real
- [ ] Executar o novo portable no computador que apresentou o erro anterior.
- [ ] Conferir a grade de Letras e a Central Bíblica na resolução usada pelo operador.
- [ ] Testar um pedido real com VideoId sincronizado → preparar próxima → tocar → conferir cues e projeção.
- [ ] Testar projeção real no monitor/Holyrics.
- [ ] Testar voz/Whisper no hardware; log anterior apontou ausência de AVX2, limitação distinta do build.

## Próxima etapa
1. Teste físico do portable #1292 e da interface no PC do usuário.
2. Teste ponta a ponta de Pedidos como próxima com uma gravação que já tenha cues salvas.
3. Corrigir somente regressões reproduzidas; manter player, biblioteca, fila, Worker, histórico, temas e integração Holyrics protegidos.
4. Depois do teste físico, decidir próximos ajustes de densidade/legibilidade e sincronização do controle remoto.

**Não mesclar em main. Não apagar os backups. Não declarar os testes físicos como concluídos por causa do CI.**

Registro de continuidade atualizado após o CI #1292 no commit `4a67f7798b020eeaace27973bc6a5995536d8c9d`.

---



# RETOMADA ATUAL — AUDITORIA #1270 E PRÓXIMA IMPLEMENTAÇÃO (30/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**HEAD auditado:** [d1332ee](https://github.com/jabesguitar/Lyravoxen/commit/d1332ee8dc8daa282bbc239dab4ca06a5ecdb4f6)  
**CI #1270:** [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46347295746)  
**Artefatos #1270:** Installer `15344982645`, portable `15344951611`, Windows x64 `15344906658`.  
**Relatório de handoff:** [Auditoria e requisitos para Claude](docs/RELATORIO_AUDITORIA_E_REQUISITOS_CLAUDE_2026-11-30.md).

## O que foi confirmado
- Correção do erro de inicialização do portable incorporada ao HEAD #1270; CI verde e artefatos disponíveis. Ainda requer execução física no PC.
- Bíblia já tem parser/referências, busca e placas; redesenho solicitado ainda não corresponde ao que o usuário espera.
- Estúdio ainda usa grade de 2 colunas, cartões altos e sidebar rolável; não cumpre o pedido de mais cartões visíveis e menos rolagem.
- SaveLyricsEditor_Click persiste metadados/texto/ordem/cues no objeto e no armazenamento, mas bloqueia salvamento se CurrentVideoHasSavedSynchronization() for true. Reproduzir o relato de cadastro manual não sincronizado antes de remover proteções.
- Ao Vivo reconhece cues salvas por VideoId; StageLyricsCatalogResult contém modal quando há rascunho sujo. Mapear chamadores e garantir que troca/execução ao vivo não pergunte, sem perder o rascunho.
- Pedidos tem busca/associação de letra pelo ID exato desde #1237; ainda falta teste ponta a ponta de pedido como próxima com sincronização automática sem conferência manual.
- Controle remoto já contém comandos de letras e Bíblia; preservar contrato e atualizar somente áreas afetadas.
- Ajuda deve descrever apenas o comportamento efetivamente entregue.

## Próximas tarefas — nesta ordem
1. Reproduzir e corrigir persistência do cadastro manual (texto, metadados, ordem e cues) com testes de ida e volta pelo mesmo VideoId.
2. Mapear chamadores de confirmação/rascunho em LoadVideoAsync, StageLyricsCatalogResult e preparação de próxima; separar cache de rascunho por VideoId da reprodução ao vivo e remover modal do caminho Ao Vivo.
3. Testar pedido recebido → preparar como próxima → tocar → recuperar cues salvas e avançar automaticamente. Corrigir somente se teste falhar.
4. Reconstruir Central Bíblica: prefixos/abreviações, seleção de livro/capítulo/versículos em placas grandes, intervalo e prévia/versão claramente identificada.
5. Reconstruir Estúdio: grade responsiva com 3–4 cartões em tela larga, cartões legíveis, sidebar minimalista/recolhível, menos rolagem, um clique projeta e atalhos mantidos.
6. Atualizar apenas Letras/Bíblia/Ao Vivo no Controle remoto quando houver mudança funcional; manter comandos existentes e testes mobile.
7. Atualizar Ajuda, memória, histórico e retomada; rodar CI completo; revisar diff e backups.

## Limites e proteções
Não alterar player/áudio/transporte/roteamento, YouTube/WebView, Biblioteca Offline, histórico de músicas, JSON/fila/Worker/formulário de Pedidos, integração compartilhada Holyrics, temas ou outras abas sem causa reproduzida e teste. Não mesclar em main sem autorização. Backups preservados: `backup/pre-live-bible-studio-2026-11-29-479d5b0`, `backup/portable-startup-failure-2026-11-30-444baad`, `backup/rebuild-studio-bible-2026-11-29`.

## Atualização documental posterior
- Ajuda atualizada no commit [b3d7c21](https://github.com/jabesguitar/Lyravoxen/commit/b3d7c214b6524933f2fdaf2ca33f45d670f87e5f): esclarece que redesenho do Estúdio/Bíblia e validação automática de pedidos ainda são pendências, evitando prometer função não entregue.
- Commits de documentação/ajuda nesta sequência: relatório c0460a1, memória 1d320ff, histórico b461f43, retomada 3470da1, Ajuda b3d7c21.

## Estado deste registro
- [x] Inspecionar HEAD #1270 e workflow/artefatos.
- [x] Auditar código atual da Bíblia, Estúdio, Ao Vivo, Pedidos e controle remoto.
- [x] Criar relatório de handoff para Claude.
- [x] Atualizar MEMORIA_CONTINUA.md e histórico.
- [x] Registrar esta retomada.
- [x] Atualizar Ajuda (Ao Vivo, Bíblia e Estúdio) com ressalva de status/pendências sem afirmar implementação inexistente — commit b3d7c21.
- [ ] Implementar correções funcionais na ordem acima. (Não executadas nesta etapa documental.)
- [ ] Executar CI e validar no PC/Holyrics.

**Protocolo obrigatório:** antes de qualquer ação futura, ler AGENTS.md, .github/copilot-instructions.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md e o relatório de handoff.
# RETOMADA ATUAL — CORREÇÃO DO ERRO DO PORTABLE EM VALIDAÇÃO (30/11/2026)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Código corrigido (último commit de código/teste):** `cb8c923019ceb23598ca342697b698d5f0c57036`  
**Build anterior com falha de execução:** #1255, commit `444baad`, NÃO reutilizar.  
**Backup do incidente:** `backup/portable-startup-failure-2026-11-30-444baad`.  
**CI da correção:** [run #1266](https://github.com/jabesguitar/Lyravoxen/actions/runs/46346820364), job de testes terminou SUCCESS; job Windows estava em `Build native adblock engine` na última leitura.  
**Status:** correção aplicada, validação estática aprovada, novo portátil ainda NÃO gerado/validado. Não mesclar em `main`.

## Causa confirmada pelo log enviado
`System.Reflection.TargetInvocationException` contendo `System.NullReferenceException` dentro de `LyricsProjectionMode_Checked`, em `MainWindow.LyricsEditor.cs:578`. O handler acessava `ManualLyricsBox.Text` quando o WPF ainda estava carregando `MainWindow.xaml`. O motivo era `IsChecked="True"` declarado no próprio `AutoLyricsProjectionToggle`, que disparava `Checked` antes de controles mais abaixo serem criados.

## Correção aplicada
- `MainWindow.LyricsEditor.cs`: o campo `_lyricsProjectionUiReady` só fica verdadeiro após a árvore XAML existir e os itens básicos do editor estarem configurados. Os handlers Checked e Unchecked ignoram eventos prematuros.
- `MainWindow.xaml`: removido o `IsChecked="True"` prematuro. O método `SyncLyricsProjectionModeControl()` define o modo automático depois de `InitializeComponent`, protegendo o evento com `_updatingLyricsProjectionToggle`.
- `tests/csharp_lint.py`: adicionada verificação de regressão para a ordem de inicialização e ausência da propriedade prematura.
- Commits de alteração: `78320b7`, `082122c`, `cb8c923`.
- Verificações Linux do run #1266 já aprovadas: continuidade, mídia offline, Help coverage, C# static checks, Worker, formulário e controle remoto.

## Próxima ação exata
Aguardar/conferir o job Windows do run #1266. Exigir sucesso de `dotnet publish`, timeline e empacotamento ZIP/instalador. Não oferecer o pacote #1255. Quando o novo artefato existir, baixar e confirmar o ZIP e enviar o link ao usuário; depois pedir teste real do portable.

## Backups preservados
- `backup/portable-startup-failure-2026-11-30-444baad`
- `backup/pre-live-bible-studio-2026-11-29-479d5b0`

## Pendências após o pacote
- Teste real no Windows afetado: splash fecha e janela principal abre sem aviso.
- Confirmar que o toggle começa em avanço automático sem disparar sincronização antes da música tocar.
- Validar o Estúdio de Letras, Bíblia e restante das abas no app instalado.
- Só depois considerar esta etapa concluída e discutir merge em `main`.

---

# RETOMADA ATUAL — ERRO NA INICIALIZAÇÃO DO PORTÁTIL WINDOWS (30/11/2026)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`  
**Build testado pelo usuário:** Windows build #1255, código `444baad`  
**CI #1255:** [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456)  
**Backup específico do incidente:** `backup/portable-startup-failure-2026-11-30-444baad` (aponta para o código #1255).  
**Backup anterior:** `backup/pre-live-bible-studio-2026-11-29-479d5b0` (preservado).

## Incidente
Ao executar o pacote portátil, o usuário vê:
`Exception has been thrown by the target of an invocation.`
O aplicativo mostra a janela de aviso e fica com a tela de inicialização/splash atrás. A mensagem externa não informa a causa; a InnerException e o stack trace estão no log criado pelo AppLog.

## Próximo passo exato
Obter o arquivo:
`%LOCALAPPDATA%\Lyravoxen\logs\lyravoxen-20261130.log`

No Windows:
1. Pressionar `Win + R`.
2. Colar `%LOCALAPPDATA%\Lyravoxen\logs` e pressionar Enter.
3. Abrir o log mais recente no Bloco de Notas; na captura, procurar `lyravoxen-20261130.log`.
4. Enviar o arquivo aqui (ou colar as últimas linhas que incluem `Erro inesperado`).

Se a interface principal abrir após clicar OK, também pode clicar em 📋 Relatório e colar o relatório com Ctrl+V. Se só restar o splash e o aviso, usar o arquivo de log pelo Explorador.

## O que já foi verificado
- O handler global está em `App.xaml.cs`; escreve `args.Exception` completo no log, incluindo InnerException/stack trace, mas exibe somente a mensagem externa no diálogo.
- O artifact #1255 foi baixado e inspecionado. O portátil contém EXE, DLL principal, deps/runtimeconfig .NET, assemblies WPF, assemblies WebView2, `WebView2Loader.dll` e motor nativo `lyravoxen_adblock.dll`.
- A presença desses arquivos não comprova que todas as dependências compartilhadas do PC estão disponíveis. WebView2 Runtime é uma possibilidade a conferir, não uma causa diagnosticada.
- Não foi encontrada evidência suficiente para culpar uma mudança específica. Não foram feitas alterações no código do aplicativo durante esta investigação.
- A CI #1255 aprovou compilação e testes, mas não substitui a execução na máquina do usuário.

## Checklist
- [x] Ler o histórico/retomada da etapa #1255.
- [x] Examinar a captura.
- [x] Inspecionar o código de tratamento global/log.
- [x] Inspecionar o pacote portátil real.
- [x] Criar backup do código #1255.
- [ ] Receber o log do computador afetado.
- [ ] Identificar a causa interna e aplicar correção mínima.
- [ ] Rodar CI, publicar pacote corrigido e pedir novo teste.

**Não avançar para alterações aleatórias nem sobrescrever os backups.**

---

# RETOMADA ATUAL — ETAPA CONCLUÍDA EM CI / TESTE MANUAL PENDENTE (29/11/2026)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**HEAD:** [`444baad`](https://github.com/jabesguitar/Lyravoxen/commit/444baad3c1bea6d884239fc42705b0efb01174ad)  
**Base/backup:** `479d5b0`; `backup/pre-live-bible-studio-2026-11-29-479d5b0`  
**CI:** [Windows build #1255 — SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456)  
**Situação:** <b>build e testes automatizados concluídos</b>; testes manuais com PC/projetor/Holyrics e pedido real ainda pendentes. Não mesclar em `main`.

## Estado atual
- [x] Branch de backup preservada desde o último commit funcional `479d5b0`.
- [x] Memória, histórico, escopo e retomada atualizados.
- [x] Isolamento de rascunhos pela chave exata (VideoId/arquivo), sem herdar draft de gravação parecida.
- [x] Bloqueio de edição/busca/substituição quando existe sincronização salva para o vídeo exato.
- [x] Estúdio ampliado para duas colunas de cartões maiores, com sidebar mantida e clique simples para projetar.
- [x] Bíblia com placas de livro, capítulo e versículo e prévia ampliada; busca por prefixo preservada.
- [x] Controle remoto em modo somente projeção para faixa sincronizada; limpar telão e projetar cartões continuam ativos.
- [x] Ajuda atualizada.
- [x] Testes de formulário, controle remoto, cobertura da Ajuda, C# estático, Worker, offline media, compilação WPF e timeline passaram no CI #1255.
- [x] ZIP portátil, build Windows e instalador foram gerados e enviados como artefatos.
- [ ] Instalar no PC e validar com projetor/Holyrics reais.
- [ ] Testar pedido real com letra já sincronizada e a próxima música.
- [ ] Conferir prévia bíblica no PC com pesquisa `sa` → Salmos e seleção de capítulo/versículo.
- [ ] Confirmar dimensão visual do Estúdio e controle remoto no dispositivo usado na igreja.

## Artefatos de Windows do CI #1255
- Instalador: `Lyravoxen-Installer-Windows-x64`, artifact ID `15342595709`.
- ZIP portátil: `Lyravoxen-Windows-x64-portable`, artifact ID `15341912223`.
- Pacote build: `Lyravoxen-Windows-x64`, artifact ID `15341418107`.
- Todos disponíveis em [Actions run #1255](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456).

## Diagnóstico preservado
- O caminho padrão de Pedidos já procura cues pela identidade exata de vídeo e volta a carregá-las ao iniciar a faixa. Não alterar a lista, fila nem JSON sem reproduzir uma falha real.
- A rotina do modal de “alterações pendentes” da captura estava sem chamador no código da branch auditada. Foi removida como método legado, mas a confirmação final deve ser feita no aplicativo instalado.
- A Bíblia já possuía pesquisa de prefixo e carregamento de prévia local. O ajuste atual reorganiza a UI; o texto da prévia local não representa necessariamente a versão de saída instalada no Holyrics.
- O primeiro teste mobile do run #1253 teve uma asserção incorreta do mock (comando registrado duas vezes); foi corrigida e #1255 passou.

## Próxima ação exata
Instalar o artefato de teste, validar os seis pontos manuais listados em `MEMORIA_CONTINUA.md`/histórico e relatar os resultados antes de alterar qualquer outra área. Preservar o backup. Não fazer merge em `main` sem autorização.

---

# RETOMADA ATUAL — AO VIVO, ESTÚDIO DE LETRAS E CENTRAL BÍBLICA (29/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**Base de código:** [479d5b0](https://github.com/jabesguitar/Lyravoxen/commit/479d5b023282e14eb82824e73d11a09cc7d458a4)  
**CI base:** [Windows build #1239 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46337310236)  
**Backup:** `backup/pre-live-bible-studio-2026-11-29-479d5b0` (mesmo SHA 479d5b0).

## Objetivo da etapa
Isolar completamente rascunhos do Cadastro de Letras do fluxo Ao Vivo; tocar diretamente a letra sincronizada já salva por VideoId; não exibir alerta de rascunho na troca/uso ao vivo; editar somente quando não existir sincronização salva. Garantir que Pedidos preparados como próxima recuperem automaticamente as cues já existentes. Reconstruir a experiência do Estúdio com cartões grandes e sidebar, seleção que projeta no primeiro clique, limpar projeção e atalhos. Corrigir a prévia da Bíblia e organizar a busca rápida de livro/capítulo/versículo em uma tela moderna. Atualizar Letras remotas e Ajuda.

## Diagnóstico de código confirmado
- `LoadVideoAsync` carrega Biblioteca/arquivo permanente/cópia offline por VideoId antes de preparar o player, normaliza cues e restaura a sessão de rascunho separadamente.
- `StageLyricsCatalogResult` ainda exibe modal quando `_lyricsEditorHasUnsavedChanges` está ativo. Este caminho foi identificado na captura; precisa ser isolado para nunca bloquear Ao Vivo nem substituir uma sincronização já salva.
- `PrepareNextForRemote` procura primeiro `LyricsPreviewService.LibraryMatch`, depois `_permanentLyrics.Find(videoId, url)`. O carregamento da faixa volta a consultar esses mesmos dados; manter esta implementação se os testes passarem.
- A busca de Bíblia por prefixo parcial existe. O leitor local tenta preencher o texto para conferência mesmo com saída Holyrics; a prévia precisa de teste de carregamento e de rótulo inequívoco da tradução local.
- As imagens mostram como referência visual: cartões amplos em grade + lateral (FreeShow), mosaico de livros e placas de capítulo/versículo (Holyrics), modal de rascunho que não deve interferir no ao vivo, e prévia bíblica que deve mostrar o texto disponível em vez de uma mensagem genérica.

## Estado
- [x] Consultados AGENTS.md, instruções Copilot, memória, retomada, histórico e escopo.
- [x] Verificado HEAD/branch e CI #1239 SUCCESS.
- [x] Criado backup na branch de backup.
- [x] Inspecionadas as cinco imagens e trechos de código relacionados.
- [x] Confirmado que Pedidos já procura cues salvas por VideoId no caminho padrão; manter salvo e testar.
- [ ] Corrigir separação entre edição/rascunho e reprodução ao vivo, sem salvar ou descartar silenciosamente.
- [ ] Redesenhar somente ManualSyncTab para cartões grandes + sidebar, seleção/projeção em um clique, atalhos e limpar projeção.
- [ ] Corrigir/modernizar a prévia e a pesquisa rápida da Bíblia, mostrando texto local e versão com clareza.
- [ ] Validar a preparação de Pedido como próxima com arquivo sincronizado; modificar Pedidos só se teste provar falha.
- [ ] Atualizar somente Letras do controle remoto e Ajuda nas funções alteradas.
- [ ] Rodar CI completo, revisar diff contra backup e registrar artefatos/pendências de teste físico.

## Arquivos autorizados para esta etapa
MainWindow.xaml (regiões ManualSyncTab/BibleWorkspaceTab), MainWindow.LyricsEditor.cs, MainWindow.QuickBible.cs, MainWindow.xaml.cs (somente prévia bíblica, se necessário), MainWindow.NextLyrics.cs/MainWindow.Requests.cs apenas se necessário para provar o fluxo por ID, MainWindow.RemoteLive.cs/Services/RemoteControlServer.cs apenas área Letras, MainWindow.Help.cs (Cadastro/Bíblia), testes focados e continuidade.

## Não alterar
Áudio/player/transporte/roteamento; WebView geral; Biblioteca Offline/lista principal; histórico; JSON/modelo/fila de Pedidos; abas não mencionadas; integração Holyrics compartilhada; temas; main. Não mesclar em main sem autorização.

## Próxima ação
Finalizar inspeção das rotinas de seleção/projeção e do carregamento da Bíblia; depois implementar em commits pequenos, rodando os testes relevantes e mantendo o backup intocado.

---

> **Protocolo obrigatório:** antes de qualquer ação, leia AGENTS.md, .github/copilot-instructions.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md e docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md. Registre a próxima etapa antes de alterar código.

# RETOMADA ATUAL — PEDIDOS: BUSCA E SINCRONIZAÇÃO SIMPLIFICADA DE LETRAS (30/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**Código aprovado:** [5ef1292](https://github.com/jabesguitar/Lyravoxen/commit/5ef1292436fe723408b5f3e50754f20610db851f)  
**CI:** [#1237 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46336568751)  
**Backup pré-código:** `backup/request-lyrics-workspace-2026-11-30`.

## Objetivo concluído
Os cartões da janela Pedidos agora permitem buscar várias versões de letra, conferir título/intérprete/prévia, salvar letra sincronizada por ID exato ou salvar texto-only e sincronizar por uma marcação no início de cada estrofe. Não é preciso abrir o Cadastro de Letras complexo para a primeira obtenção; o pedido permanece na lista.

## Fluxo disponível
1. Expandir **Buscar ou preparar letra** no cartão.
2. Conferir título/intérprete e clicar **Buscar versões**; LRCLIB retorna candidatos com estado sincronizada ou somente texto. Também é possível colar letra autorizada.
3. Usar uma candidata sincronizada salva no arquivo permanente, ou salvar texto-only e preparar como próxima sem remover pedido/substituir outra próxima.
4. Quando o mesmo VideoId estiver tocando, marcar cada início de estrofe; desfazer a última se necessário; concluir. Os intervalos das linhas são estimados e devem ser revisados.
5. Ao reabrir o pedido, um texto-only já salvo restaura a etapa de marcação; após conclusão, o resumo passa a indicar sincronização.

## Garantias de isolamento verificadas no diff
- Nenhuma escrita em _library, _history, SongRequestStore/pedidos.json ou fila durante busca/associação.
- Sincronização já existente na Biblioteca ou arquivo permanente não é sobrescrita por este fluxo.
- A marcação lê o segundo atual do player; não chama pause, seek, stop, play, volume nem troca de saída.
- Pedido não é removido pela nova ação. Preparar próxima antigo permaneceu intacto.
- MainWindow.xaml, áudio/player geral, NextMusicTab, Bíblia, Estúdio, Worker, Remote mobile e integração compartilhada Holyrics não foram modificados.

## Validação automatizada concluída
- CI #1237 SUCCESS, run 46336568751.
- Auxiliar: offline media, Help coverage, C# static, Worker 54/54, formulário e Playwright mobile 143/143 aprovados.
- Windows: Restore, toolchain e native engine, WPF Build, timeline, ZIP, Windows x64 e instalador concluídos com sucesso; os três artefatos aparecem em Actions > Artifacts.

## Pendências de teste manual
- Fazer busca real LRCLIB no computador do operador e conferir se a versão é a gravação do pedido.
- Associar uma letra LRC e depois carregar esse YouTube para confirmar recuperação dos tempos.
- Usar uma letra somente texto, preparar como próxima, tocar a faixa e marcar o início de cada estrofe; revisar o resultado estimado.
- Verificar a projeção real no monitor/Holyrics. Isso não foi executado nesta sessão.
- Para links sem ID de YouTube, a associação automática não é suportada nesta etapa; usar o fluxo offline existente.

## Artefatos de build
- `Lyravoxen-Windows-x64` — ID 15341135100
- `Lyravoxen-Windows-x64-portable` — ID 15340756328
- `Lyravoxen-Installer-Windows-x64` — ID 15340711334

## Próxima ação
Teste manual no PC com um pedido sem letra e um pedido com letra texto-only, depois conferir projeção real. Não mesclar em main sem ordem.

---

## Retomada anterior preservada

> **Protocolo obrigatório:** leia [AGENTS.md](AGENTS.md), [.github/copilot-instructions.md](.github/copilot-instructions.md), [MEMORIA_CONTINUA.md](MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](RETOMADA_ATUAL.md), [histórico](docs/HISTORICO_CADASTRO_LETRAS.md) e o [escopo](docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de agir. Registre a próxima etapa no GitHub antes de modificar código.

# RETOMADA ATUAL — NOVO ESTÚDIO DE LETRAS, OPERAÇÃO AO VIVO E CENTRAL BÍBLICA (29/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**Base:** 161abad44a5aeb82a63d15f5bcd99f7b15ce0d78  
**Backup pré-código:** backup/rebuild-studio-bible-live-2026-11-29.

## Objetivo
Reconstruir somente a experiência de Cadastro de Letras com cards grandes e painel lateral, enquanto o fluxo ao vivo usa letras sincronizadas já salvas sem interrupções ou modais de rascunho. Corrigir a prévia da Bíblia e modernizar busca rápida/livro/capítulo/versículo. Remote Letras, Ajuda e testes acompanham o novo fluxo.

## Diagnóstico confirmado
- A troca de música chama ConfirmDiscardLyricsEditorChanges("trocar de música") em LoadVideoAsync antes de recuperar a letra salva; por isso o rascunho bloqueia a música seguinte.
- A ficha atual recupera cues da biblioteca, arquivo permanente e cópia offline válida. O draft isolado LyricsEditorDraft é snapshot mutável e só comita ao salvar; pode ser guardado em cache separado por VideoId, sem persistir nem descartar.
- PrepareNextForRemote define _nextVideoUrl e chama RefreshNextLyricsPreview; a nova etapa deve priorizar dados sincronizados exatos da biblioteca/permanent lyrics para que pedido chegue ao play com cues.
- A Bíblia escreve uma frase placeholder para a fonte Holyrics e não carrega texto local nesse modo; texto de prévia local deve ser nomeado/identificado como tradução de prévia e não apresentado como ARC Holyrics.
- A busca por prefixo parcial já existe, mas falta UI de chips moderna, estado de projeção visível e edição prática.

## Planejamento pré-código (concluído)
- [x] Ler protocolo de continuidade, memória, retomada, histórico, escopo e estado.
- [x] Inspecionar cinco imagens fornecidas.
- [x] Pesquisar referências e licenças/planos.
- [x] Criar backup do HEAD atual.
- [x] Registrar escopo autorizado antes do patch.
- [ ] Implementar preservação de draft por música e troca de faixa sem modal.
- [ ] Corrigir preparação de pedido com cue sincronizada e auto-sync no play.
- [ ] Reconstruir ManualSyncTab como grid grande + sidebar.
- [ ] Seleção projeta imediatamente; atalhos e sair/limpar projeção.
- [ ] Modernizar Central Bíblica e prévia.
- [ ] Atualizar somente Remote Letras, Help e testes.
- [ ] CI completo, diff protegido, artefatos Windows e roteiro físico.

## Arquivos planejados
MainWindow.xaml, MainWindow.xaml.cs, MainWindow.LyricsEditor.cs, MainWindow.QuickBible.cs, MainWindow.NextLyrics.cs/MainWindow.RemoteQueue.cs, MainWindow.RemoteLive.cs, Services/RemoteControlServer.cs, MainWindow.Help.cs, testes C#/mobile e documentos. Serviço de áudio/player e integração compartilhada protegidos.

## Próxima ação
Implementar o patch de isolamento de rascunho e match sincronizado, depois reconstruir o layout/gestos e testar as áreas autorizadas. Teste manual final precisa verificar celular real, áudio sem regressão e projetor/Holyrics físico. Não mesclar em main.

---

## Retomada anterior preservada

# RETOMADA ATUAL — PESQUISA EXTERNA E GERAÇÃO DE BLOCOS NO CONTROLE (29/11/2026)

> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](AGENTS.md), [MEMORIA_CONTINUA.md](MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](RETOMADA_ATUAL.md), [histórico](docs/HISTORICO_CADASTRO_LETRAS.md) e [escopo](docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch ativa:** `feature/lyrics-structure-fast-sync`  
**Commit de código:** [`9e6062b4c0a76a45fb0c1836f12340cc45a893e1`](https://github.com/jabesguitar/Lyravoxen/commit/9e6062b4c0a76a45fb0c1836f12340cc45a893e1)  
**CI completo:** [Windows build #1213 / run 46307559756](https://github.com/jabesguitar/Lyravoxen/actions/runs/46307559756) — `cloud-worker-tests`: SUCCESS; `build`: SUCCESS.  
**Backup pré-código:** `backup/remote-lyrics-paste-2026-11-29` (base `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`).

## Estado atual
A implementação está concluída e compilada. Na aba Letras do Controle existe pesquisa externa por título/intérprete, campo de colagem e botão para enviar a letra ao computador e gerar cartões com o builder estrutural atual. A letra é criada como rascunho; o operador confere e aciona **Salvar cadastro**.

## Etapas concluídas
- [x] Ler documentação e regras de continuidade antes de modificar código.
- [x] Criar backup da base antes da implementação.
- [x] Registrar pedido/escopo antes do código.
- [x] Adicionar busca externa no navegador móvel (cópia manual; sem scraping).
- [x] Adicionar textarea dedicada na aba Letras e comando remoto `lyricspaste`.
- [x] Reaproveitar `StageLyricsCatalogResult` e `BuildLyricsCards_Click` para gerar os cartões existentes.
- [x] Proteger rascunhos pendentes e impedir salvamento automático na biblioteca.
- [x] Atualizar Ajuda e testes Playwright.
- [x] Revisar diff: apenas cinco arquivos de código/teste previstos foram alterados.
- [x] CI completo verde; artefatos Windows enviados.
- [ ] Teste físico do celular com o computador na mesma rede e da projeção real no telão/Holyrics.

## Resultado dos testes
| Teste | Resultado |
|---|---:|
| Controle móvel / Playwright | 140 ok, 0 falhas |
| Cloudflare Worker | 54 ok, 0 falhas |
| Formulário de pedidos | 25 ok, 0 falhas |
| Serviço offline, Help coverage, C# static | SUCCESS |
| WPF build, motor Rust, timeline e pacotes Windows | SUCCESS |

- **Artefatos publicados:** `Lyravoxen-Windows-x64` (ID `15329001716`, 86.7 MB); `Lyravoxen-Windows-x64-portable` (ID `15329085611`, 86.7 MB); `Lyravoxen-Installer-Windows-x64` (ID `15328602315`, 61.8 MB).
## Próxima ação
Testar o Controle no telefone real: abrir a aba Letras, pesquisar externamente, copiar uma letra, colar no campo novo, tocar em Gerar blocos no editor, revisar cartões e então salvar. Repetir com o projetor/Holyrics para confirmar visualmente a saída. Não mesclar em `main` sem ordem expressa.

---

## Registro anterior — plano pré-implementação (preservado para cronologia)

> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](AGENTS.md), [MEMORIA_CONTINUA.md](MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](RETOMADA_ATUAL.md), [histórico](docs/HISTORICO_CADASTRO_LETRAS.md) e [escopo](docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch ativa:** `feature/lyrics-structure-fast-sync`  
**HEAD-base:** `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`  
**CI-base:** [Windows build #1213](https://github.com/jabesguitar/Lyravoxen/actions/runs/46302747231) — jobs `cloud-worker-tests` e `build`: SUCCESS.  
**Backup pré-código:** `backup/remote-lyrics-paste-2026-11-29` (base `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`).

## Objetivo imediato
No Controle, o operador deve conseguir pesquisar em sites externos, copiar uma letra, colar em um campo da aba Letras e enviar o texto ao editor do computador para gerar os cartões automaticamente. A busca LRCLIB existente permanece disponível.

## Diagnóstico confirmado
- O painel `p-lyrics` possui pesquisa LRCLIB e importação de texto/tempos.
- O botão antigo de colagem remota usa o painel genérico e o comando `lyricsnow`, não um comando específico para importar o texto no rascunho estrutural do Estúdio.
- O desktop tem `StageLyricsCatalogResult` + `BuildLyricsCards_Click`; reutilizar esse fluxo para evitar segundo parser.

## Etapa registrada — ainda não implementada
- [x] Ler protocolo, memória, retomada, histórico, escopo e pesquisa de referências.
- [x] Conferir HEAD e CI #1213.
- [x] Criar backup antes do código.
- [x] Registrar pedido, diagnóstico e arquivos planejados.
- [ ] Adicionar pesquisa externa no navegador e campo de colagem dedicado em `p-lyrics`.
- [ ] Adicionar comando `lyricspaste` para importar no rascunho e gerar cartões.
- [ ] Atualizar Ajuda e testes Playwright móveis.
- [ ] Executar CI completo, revisar diffs e registrar resultados.

## Arquivos previstos
`src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs`, `tests/js/phone.test.mjs`, `docs/CONTROLE_LETRAS_PESQUISA_EXTERNA_COLAGEM_2026-11-29.md` e estes documentos de continuidade.

## Critérios de segurança e aceite
- Preservar Título/Intérprete e texto com suas quebras de linha.
- Não sobrescrever rascunho pendente silenciosamente; orientar salvar/descartar antes de substituir.
- Gerar cartões no computador, mas não salvar automaticamente na biblioteca.
- Manter seleção/projeção, marcação, salvar/descartar e LRCLIB.
- Não fazer scraping ou extração automática de sites externos.
- Não alterar Próxima Música, player, Offline, Pedidos, Bíblia, temas, projeção compartilhada ou outras abas.
- Não fazer merge em `main`.

---

## Retomadas anteriores preservadas integralmente

# RETOMADA PRIORITÁRIA — CARTÕES GERADOS AUTOMATICAMENTE (29/11/2026)

## Objetivo
Corrigir a tela comprovadamente vazia: colar/digitar a letra gera cartões automaticamente após pausa, botão manual de atualização fica visível, estado vazio explica o que fazer, salvar nunca usa cartões de texto anterior e o Remote permite regenerar cartões.

## Backup
- `backup/cadastro-letras-empty-cards-2026-11-29` — SHA `f394996454a5ba7f37cb632e67a581e0fde22667`.

## Implementado e validado
- `LyricsCardSequenceBuilder` puro converte análise+ordem em cartões e recupera blocos ausentes.
- DispatcherTimer debounce 650 ms gera/atualiza após colagem/edição. Empty-state reseta ao limpar letra.
- Cabeçalho usa Grid/WrapPanel; `↻ Atualizar blocos` sempre visível. Lista vazia tem orientação e `Gerar cartões agora`.
- Salvar força rebuild quando o texto-fonte atual diverge da última montagem.
- Remote Letras: `↻ Gerar/atualizar cartões`, comando `lyricsbuild`, seleção/projeção, marcação e save/discard preservados.
- Ajuda atualizada com os novos rótulos.
- Teste com letra exata da captura: 4 blocos-fonte → 5 cartões (máximo 3 linhas); ordem salva parcial e índices inválidos são recuperados.

## CI #1206 — aprovado
- https://github.com/jabesguitar/Lyravoxen/actions/runs/46302040247
- Commit `5915d55a5ae769513df391da156611c8605ae8e3`.
- Dois jobs SUCCESS; Help coverage, C# static, offline, Worker 54/54, formulário 25/25, Playwright 134/134, Build WPF, timeline e três artefatos Windows passaram.
- Artefatos: Installer `15326806218`; x64 `15326795506`; portable `15325774464`.

## Próxima ação
Usuário instalar o pacote novo, reabrir a mesma música, colar/editar e confirmar se os cartões surgem sem clicar. Conferir se o botão `↻ Atualizar blocos` está inteiro e se o empty-state desaparece. Testar Remote e projeção real/Holyrics. Registrar somente bugs reproduzidos.

## Limites
CI e testes automatizados passaram, mas esta sessão não executou visualmente o WPF no computador do usuário nem conectou um projetor/Holyrics real. Não fazer merge em `main` sem ordem.

> **Protocolo obrigatório:** leia [AGENTS.md](AGENTS.md), [MEMORIA_CONTINUA.md](MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](RETOMADA_ATUAL.md), [histórico](docs/HISTORICO_CADASTRO_LETRAS.md) e [escopo](docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de trabalhar. Registre o próximo passo no GitHub antes de implementar.

# RETOMADA ATUAL — após CI #1103 aprovado

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**Código com testes verdes:** b614ad860e0c5c94036ffdf9149e31970f7aa707  
**CI:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46218829199  
**Main:** sem merge.

## Resultado confirmado
- Ambos os jobs SUCCESS; WPF publish, Test cue timeline, Help coverage, C# static, Worker, offline e mobile Playwright passaram.
- Windows x64 artifact 15293192480.
- Portable ZIP artifact 15293162504.
- Installer artifact 15293450018.

## Etapa atual
Pesquisa concluída. Arquitetura técnica em docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md.
A nova interface ainda não foi implementada; a interface anterior foi rejeitada.
Auditoria: o mover atual move cartão individual, não ocorrência inteira; Remote Letras ainda não salva/descarta o rascunho no telefone.

## Próxima ação exata
1. Implementar nova UX somente no Cadastro: Encontrar/Importar, Organizar, Sincronizar/Projetar.
2. Fazer a ocorrência inteira (todos os seus slides) ser a unidade de reordenação.
3. Atualizar apenas p-lyrics no Remote; adicionar save/discard e ações pertinentes.
4. Reescrever somente RegisterHelp.
5. Adicionar testes de parser, sequência, draft/save/cancel e Playwright mobile.
6. Rever diff para provar que NextMusicTab e áreas protegidas não foram tocadas.

## Registros
AGENTS.md; docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md; docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md; docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md; MEMORIA_CONTINUA.md; docs/HISTORICO_CADASTRO_LETRAS.md.

---

## Retomada anterior preservada
> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](AGENTS.md), [MEMORIA_CONTINUA.md](MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](RETOMADA_ATUAL.md), [histórico](docs/HISTORICO_CADASTRO_LETRAS.md) e [escopo](docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

# RETOMADA ATUAL — 28/11/2026, 23:59 (America/Maceio)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** feature/lyrics-structure-fast-sync  
**HEAD antes deste registro:** 2f61d716c7771d1799e33fc0e3b52c5d17e5e5d9  
**Main:** não mesclada e protegida.

## Objetivo ativo
Reconstruir do zero somente a aba Cadastro de Letras. O usuário rejeitou a experiência atual. Próxima Música e todas as áreas não autorizadas permanecem intocadas.

## Pesquisa
Concluída e registrada em docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md. Referências: FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics. Usar os produtos proprietários apenas como referência de fluxo. Não copiar código GPL sem resolver compatibilidade.

## CI e correção imediata
- #1099 e #1100: job auxiliar SUCCESS; Windows dotnet publish passou; timeline falhou apenas no teste OpenSong em Program.cs:656.
- Causa: OpenSong [V1] vira [v1] em vez de [Verso 1]. [C] já funciona.
- Próximo patch restrito: LyricsInterchangeService.cs + tests/Lyravoxen.TimelineTests/Program.cs; reconhecer prefixo/seção + número e testar os códigos.
- A reconstrução de interface ainda não começou.

## Próximas ações
1. Corrigir OpenSong e rodar o CI completo.
2. Auditar handlers e estado do editor, área Letras remota e Help.
3. Registrar arquitetura/arquivos antes de implementar o novo editor.
4. Recriar apenas Cadastro de Letras; atualizar ao mesmo tempo a área Letras remota e a Ajuda.
5. Revisar diff para provar que Próxima Música e outras abas não foram alteradas.
6. Validar build Windows, testes, ZIP portátil e instalador.

## Documentos
- AGENTS.md
- .github/copilot-instructions.md
- docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md
- docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md
- MEMORIA_CONTINUA.md
- docs/HISTORICO_CADASTRO_LETRAS.md

---

## Retomada anterior integral preservada
# RETOMADA ATUAL — 28/11/2026, 23:57 (America/Maceio)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**HEAD conferido:** `5cd57c511f5540a46ec75ac912eb7653967b2a31`  
**Main:** sem merge e protegida.

## Objetivo ativo (ordem mais recente do usuário)
Reconstruir do zero somente a aba Cadastro de Letras. A interface atual foi rejeitada por ser complexa/disfuncional. Pesquisar e comparar FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics. A pesquisa deve separar código open source/licenças de produtos proprietários. A aba Próxima Música e demais áreas não autorizadas ficam intocadas.

## Protocolo obrigatório
Antes de qualquer pesquisa, resposta técnica, mudança ou teste, o agente deve ler `AGENTS.md`, `.github/copilot-instructions.md`, `MEMORIA_CONTINUA.md`, este arquivo, `docs/HISTORICO_CADASTRO_LETRAS.md` e `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`. Antes de cada fase de implementação, registrar intenção/arquivos/risco no GitHub. Atualizar histórico, memória e retomada em cada marco.

## Estado confirmado do código/CI
- Correções de `System.Net.Http`, `System.IO` e aliases de diálogos WPF foram aplicadas.
- Execução #1099: job auxiliar SUCCESS, `dotnet publish` SUCCESS, mas falhou no teste OpenSong de importação de títulos/autoria/seções (`Program.cs:656`).
- OpenLyrics, LRC, TXT, testes de draft e navegação passaram antes da falha.
- Portable ZIP e instalador não foram gerados nessa execução. Não entregar build como pronta.
- O layout XAML alterado anteriormente não atende ao pedido atual e não deve ser considerado design aprovado.

## Área autorizada
1. Aba Cadastro de Letras no desktop.
2. Código/serviços dedicados a essa aba, se necessário.
3. Área Letras do controle remoto móvel.
4. Ajuda correspondente.
5. Testes exclusivos da experiência/serviços de Letras.
6. Documentação e mecanismo de continuidade.

## Áreas protegidas
Próxima Música, player geral, Biblioteca Offline, Pedidos, Bíblia, temas, navegação global, projeção compartilhada e integração Holyrics compartilhada. Não editar sem autorização específica.

## Próxima ação
1. Auditar e corrigir a causa do teste OpenSong que falhou no #1099, após registrar esse passo.
2. Pesquisar fontes oficiais/repositórios e licenças das oito referências.
3. Auditar fluxo desktop/remote/Help atual.
4. Propor arquitetura e fluxo simples da nova aba; distinguir sugestões de decisões do usuário.
5. Registrar plano de implementação antes do código.
6. Reconstruir e testar; refletir recursos pertinentes no controle e na Ajuda.
7. Confirmar CI Windows completo e revisar diff de áreas protegidas.

## Documentos de continuidade
- `AGENTS.md`
- `.github/copilot-instructions.md`
- `MEMORIA_CONTINUA.md`
- `docs/HISTORICO_CADASTRO_LETRAS.md`
- `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`
- `docs/GUIA_USO_ESTUDIO_DE_LETRAS.md`
- `docs/RECONSTRUCAO_VISUAL_CADASTRO_LETRAS_2026-11-28.md`

---

## Registro de retomada anterior (preservado integralmente)
# RETOMADA ATUAL — 28/11/2026 (após falha Windows #1097)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Último commit visto:** `210d8cd961a5fe2dfb0f126833df973366d80839`  
**Main:** sem merge.

## Estado
- Erros originais CS0246 (HttpClient) e CS0105 (using Controls duplicado) foram corrigidos.
- XAML completo da aba Cadastro de Letras foi reorganizado; todos os controles/eventos antigos foram preservados na auditoria.
- CI #1097: job auxiliar passou; build Windows falhou em `dotnet publish` por ausência de `System.IO` em dois serviços e diálogos WPF/WinForms ambíguos.
- Patch corrente adiciona `System.IO` a `LyricsInterchangeService.cs` e `LyricsCloudSyncService.cs`, e aliases `Microsoft.Win32.OpenFileDialog/SaveFileDialog` em `MainWindow.LyricsInterchange.cs`.
- Aguardar novo CI; não entregar instalador até WPF e cue timeline passarem.

## Limite de sincronização
Sincroniza cadastros de vídeos do YouTube. Música MP3/WAV exclusivamente local ainda não está incluída. Não envia áudio, caminhos nem rascunhos.

## Próxima ação
1. Verificar Actions do commit seguinte e a nova execução.
2. Se falhar, usar o log do job Windows e corrigir o erro exato.
3. Confirmar WPF, cue timeline, pacote Windows, ZIP portátil e instalador.
4. Depois realizar teste manual de projeção Holyrics e sincronização em dois computadores.
5. Não mesclar na main.

## Registros
- `docs/GUIA_USO_ESTUDIO_DE_LETRAS.md`
- `docs/RECONSTRUCAO_VISUAL_CADASTRO_LETRAS_2026-11-28.md`
- `docs/HISTORICO_CADASTRO_LETRAS.md`
- `MEMORIA_CONTINUA.md`

---

# RETOMADA ATUAL — 28/11/2026, 23:45 (America/Maceio)

**Repo:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Código:** `dd8e53e7d72a4a6b7dd28c8a818c69aa20f7e444`  
**Main:** sem merge.

## Últimas alterações
- Corrigido CS0246 com `using System.Net.Http;`.
- Removido o using duplicado de `System.Windows.Controls`.
- Refeita toda a composição XAML de Cadastro de Letras em quatro zonas: cabeçalho/sync, metadados, faixa de ferramentas e área principal com roteiro/controle/prévia/timeline.
- Comparação automatizada confirmou que todos os `x:Name` e eventos anteriores permanecem e que não há nomes duplicados.
- Ajuda contextual atualizada.

## CI
- #1093 falhou por CS0246 e CS0105.
- #1097: job `cloud-worker-tests` SUCCESS, incluindo mobile Playwright. No último estado observado, job Windows estava no `Build native adblock engine`; WPF ainda não iniciado.
- Commit documental pode cancelar #1097 e criar nova execução. Confirmar novo CI antes de liberar pacote.

## Escopo atual da sync
Sincroniza cadastros associados a vídeos do YouTube. MP3/WAV exclusivamente locais ainda não sincronizam. Não envia áudio, caminhos locais nem rascunhos. Polling de 5 min.

## Próximas ações
1. Aguardar CI completo: WPF, cue timeline, Windows package, portable e installer.
2. Corrigir somente erros comprovados.
3. Fazer teste físico com Holyrics/projetor e duas instalações.
4. Planejar suporte a músicas MP3/WAV locais separadamente.
5. Não mesclar na main.

## Documentos
- `docs/GUIA_USO_ESTUDIO_DE_LETRAS.md`
- `docs/RECONSTRUCAO_VISUAL_CADASTRO_LETRAS_2026-11-28.md`
- `docs/HISTORICO_CADASTRO_LETRAS.md`
- `MEMORIA_CONTINUA.md`

---

# RETOMADA ATUAL — LYRAVOXEN (29/11/2026, build #1014 aprovado)

Repositório: jabesguitar/Lyravoxen
Branch: feature/lyrics-structure-fast-sync
Último código aprovado: dfb008b03aba57fd46ae7947cbfcfd676a2aba0e
Workflow: https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793
Resultado: cloud-worker-tests SUCCESS; build SUCCESS.
Artefatos: instalador 15288415291; portátil 15288380272; pacote Windows 15288320460.
Main: sem merge.

## Implementado e compilado
- Diálogo de substituição: Sim salva e aplica; Não descarta e cancela substituição mantendo tela; Cancelar mantém draft.
- Botão Cancelar edição restaura última versão salva, sem gravar e sem reiniciar a música.
- Editor simplificado, source recolhido, cartões verticais full-width, modos Auto/Manual explícitos.
- Auto usa cues salvos; se texto existe e faltam tempos, inicia Whisper incremental ao ativar ou ao começar playback.
- Manual projeta cartão selecionado.
- Navegação circular no desktop e remote, com testes.
- Controle remoto tem aba Letras (estado, cartões, projeção, Auto/Manual, anterior/próximo).
- Pedidos mobile têm botão Offline que reutiliza o importador desktop e sua validade.
- Failover: timer 1s, buffering 3s, sem progresso 5s; retorno YouTube só após state=1 e posição dentro de 1,5s, retry 2/4/8/12s.

## Pendências de teste real no Windows/telefone
1. Sim/Não/Cancelar; confirmar que Não não abre a aba Letras.
2. Cancelar edição e restaurar texto, metadados, cartões e cues.
3. Projetar blocos no Holyrics no modo Manual e navegar circularmente.
4. Automático com texto mas sem tempos; sem texto, procurar/colar primeiro.
5. Nova aba Letras no telefone real.
6. Botão Offline do pedido, confirmação no PC, validade e arquivo.
7. Queda real de internet, troca rápida e retorno YouTube com posição correta.
8. Diagnóstico e Relatório depois de falhas.

## Limites
- Whisper é incremental, não forced alignment prévio.
- Pesquisa de catálogo completa no telefone é futura; o remote atual projeta blocos atuais e mantém colar letra.
- CI não comprova rede real, WebView2 ou Holyrics.
- WPF build mantém warnings não bloqueantes: using duplicado, nullable, async calls não aguardadas.

## Próxima ação
Instalar #1014 e seguir docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1014.md. Não reiniciar Etapa 1 e não mesclar main.

---

## Snapshot integral anterior (#1012)

# RETOMADA ATUAL — LYRAVOXEN (28/11/2026, build #1012 aprovado)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Último código aprovado:** `c4524bb8ee1e3ee7ca754c135b25b5b1693f8fec`  
**Build:** [Windows build #1012](https://github.com/jabesguitar/Lyravoxen/actions/runs/46200679524) — ambos os jobs passaram.  
**Artefatos:** instalador `15285765963`; pacote Windows `15285732252`; portátil `15285339480`.  
**Main:** sem merge; manter branch de trabalho.

## Implementações concluídas e compiladas
- Etapa 1 permanece: modo automático/manual, cartões projetáveis, teclas de navegação e pesquisa preservada.
- Etapa 2: rascunho e salvamento explícito no editor; operações legadas e ações remotas da música atual agora também preparam draft, sem autosave.
- A única chamada a `PersistCurrentCues()` no fluxo do editor ficou dentro do Save explícito.
- Snapshot de metadados, texto, cues, seções e ordem é capturado antes das trocas de fonte; mesma gravação mantém o draft em YouTube → offline → YouTube.
- Novo `YouTubePlaybackHealthMonitor`: buffering >=7 s ou ausência de progresso >=12 s tentam failover offline. Pausado/encerrado/erro são ignorados.
- CI #1012 passou em testes offline, static C#, Worker, formulário/página mobile, WPF build, Test cue timeline, Rust/native adblock, uBlock Origin Lite, portable, Windows package e installer.

## Ainda depende de teste real no computador
1. Pesquisa de letra durante música tocando, sem parar o áudio.
2. Cartões, teclas e projeção Holyrics.
3. Linha do tempo mouse/teclado, Cancelar, Aplicar, Desfazer e Salvar.
4. Editar pelo caminho legado/controle remoto e confirmar que só Save cadastra definitivamente.
5. Criar um rascunho, provocar YouTube → offline → YouTube e conferir que ele não é perdido.
6. Desconectar internet e testar buffering/posição parada; verificar a troca automática e o retorno ao online.
7. Retomar uma faixa offline do último segundo salvo.

## Próxima ação exata
Instalar um dos artefatos #1012 e seguir `docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md`. Antes de failover, Diagnóstico deve indicar **Cópia offline correspondente: SIM**. Depois de qualquer falha, executar Diagnóstico e Relatório e enviar o texto copiado. Não reiniciar Etapa 1 nem mesclar na main.

## Registros
- [Execução das correções P0 e CI #1012](docs/EXECUCAO_CORRECOES_P0_2026-11-28.md)
- [Roteiro atual de testes #1012](docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md)
- [Auditoria completa](docs/AUDITORIA_STATUS_LYRAVOXEN_2026-11-28.md)
- [Memória contínua](MEMORIA_CONTINUA.md)
- [Histórico do Cadastro](docs/HISTORICO_CADASTRO_LETRAS.md)
- [Transcrição do áudio](docs/TRANSCRICAO_AUDIO_2026-11-28.md)

---

## Retomada anterior preservada
# RETOMADA PRIORITÁRIA — LYRAVOXEN (28/11/2026, auditoria pós-build #1010)

**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Último commit de código validado:** `3193571507f252787ab6ca722bb1933af00cc8d6` — Windows build #1010 passou nos dois jobs.  
**Artefatos #1010:** Windows x64 `15281958960`; portátil `15282103706`; instalador `15282153776`.  
**HEAD documental:** os commits posteriores ao #1010 alteram somente documentação; não confundir HEAD documental com código compilado.  
**Main:** não mesclada; não fazer merge sem autorização.

## Implementado no código
- Etapa 1: toggle automático/manual, clique no cartão no modo manual projeta, navegação pelo teclado, pesquisa preservada.
- Etapa 2 principal: `LyricsEditorDraft`, cópia isolada de metadados/texto/cues/seções/ordem/ajustes, testes de isolamento e CommitTo, pesquisa e correção de nomes no draft, timeline/rate/Undo no draft, botão Salvar cadastro.
- Continue daqui marca o cartão selecionado no segundo atual e prepara a sequência seguinte.
- Linha do tempo abaixo da prévia, mouse e teclado, com prévia/cancel/apply.
- Pesquisa não pausa a música, embora a janela de resultado seja modal; ranking PT-BR é heurístico.
- Failover/retomada, Diagnóstico e Relatório presentes no código.

## Pendências P0 encontradas na auditoria
1. Unificar `AddCue_Click`, `ImportLyrics_Click` e outros handlers legados com regra de salvamento explícito.
2. Preservar draft/cues temporários quando a mesma gravação troca YouTube ↔ offline; hoje a troca pode recarregar cues salvos e reinicializar o editor.
3. Acrescentar detecção de buffering/stream parado mesmo quando a sonda `youtube.com/generate_204` ainda responde.

## Limites / não constatado
- PT-BR é heurístico, não filtro regional exato.
- Rate 1% só atua em tempos posteriores já marcados.
- Não houve validação manual de projeção Holyrics, busca em apresentação, failover e retomada.
- Terceira aba remota de Cadastro de Letras não implementada/identificada.
- Forced alignment prévio da música inteira não implementado; Whisper é incremental.

## Próxima ação exata
Corrigir os três itens P0, criar testes de integração para descarte/troca de fonte/salvar durante playback, rodar CI completo verde e então entregar um único pacote final com roteiro de teste. Não reiniciar Etapa 1 nem mesclar na `main`.

## Documentos
- [Auditoria completa](docs/AUDITORIA_STATUS_LYRAVOXEN_2026-11-28.md)
- [Roteiro atualizado de testes](docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1010.md)
- [Memória contínua](MEMORIA_CONTINUA.md)
- [Histórico do Cadastro](docs/HISTORICO_CADASTRO_LETRAS.md)
- [Transcrição do áudio](docs/TRANSCRICAO_AUDIO_2026-11-28.md)
- [Roteiro failover](docs/ROTEIRO_TESTES_FAILOVER_OFFLINE.md)

---

## Histórico anterior preservado
## Limitações conhecidas
- Sem uma cópia offline válida e identificável, não há áudio local para assumir.
- Se houver mais de uma cópia do mesmo título e nenhum intérprete identificável, o app não escolhe arbitrariamente.
- O CI não substitui o teste real de perda/retorno da internet no WebView2.
- O erro nativo Whisper do relatório enviado é separado da projeção por cues; o novo Diagnóstico verifica a carga da biblioteca.
- O relatório indicava AVX2 não disponível, mas isso isoladamente não prova a causa do erro Whisper.

## Arquivos de continuidade
- [MEMORIA_CONTINUA.md](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/MEMORIA_CONTINUA.md)
- [Roteiro failover offline](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/ROTEIRO_TESTES_FAILOVER_OFFLINE.md)
- [Implementação](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/CADASTRO_LETRAS_IMPLEMENTACAO.md)
- [Histórico](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/HISTORICO_CADASTRO_LETRAS.md)

---

## Registro anterior preservado

## Implementações atuais do Cadastro de Letras

- **Ajuste em segundos:** −0,5 s, −0,1 s, +0,1 s e +0,5 s deslocam a frase selecionada e todas as frases posteriores. Tempos futuros ainda sem marcação recebem offset pendente; alteração é salva e pode ser desfeita.
- **Ajuste acumulado de ritmo:** “Acelerar 1%” aproxima progressivamente os tempos posteriores; “Desacelerar 1%” aumenta os intervalos. Não altera a faixa de áudio.
- **Linha do tempo visual abaixo da prévia:** marcador absoluto na duração da faixa, arrastável pelo mouse. ← / → move 0,1 s; Shift + seta move 0,5 s; Page Up/Page Down move 1 s.
- **Prévia antes de fixar:** a leitura mostra o tempo original, o tempo simulado e o efeito na próxima frase. Mover a linha não grava. “Aplicar ajuste” confirma; “Cancelar prévia” descarta. Aplicar salva e pode ser desfeito.
- **Continuar daqui:** selecionar a frase que está sendo cantada e marcar sua posição atual, seguindo pelas próximas.
- **Busca enquanto toca:** o catálogo permanece independente do player e a importação de letra não deve reiniciar a música.
- **Brasil primeiro:** ordenação heurística por sinais de PT-BR; o selo é “PT-BR provável”, não um país verificado.
- **Bug dos botões de pesquisa:** estado do primeiro resultado é atualizado ao abrir o diálogo.

## CI e artefatos

- #984 aprovado: controles de ritmo 1%.
- #985 falhou por ambiguidade de `KeyEventArgs`; corrigido com qualificação WPF.
- **#986 aprovado integralmente:** [workflow](https://github.com/jabesguitar/Lyravoxen/actions/runs/46169606748). Compilação Windows e testes de timeline aprovados.
- Artefatos #986: Windows x64 `15273631141`; ZIP portátil `15273516795`; instalador `15273197863`.
- Para baixar: abra o workflow #986 no GitHub e selecione o artefato desejado na seção Artifacts.

## Próxima ação do projeto

Executar o roteiro manual em `docs/ROTEIRO_TESTES_CADASTRO_LETRAS.md`. Não declarar a troca online/offline ou a sincronia em palco como testadas até realizar os testes no Windows com áudio real e cópia offline válida.

## Roteiro manual resumido

1. Abra a versão do build #986, carregue uma música e importe uma letra com tempos (LRC) ou use uma música já sincronizada.
2. Selecione uma frase marcada na lista de cartões. A linha do tempo deverá posicionar o marcador no segundo salvo.
3. Arraste o marcador para a esquerda/direita; confira o texto de prévia e o horário da próxima frase. O tempo do cartão não deve mudar ainda.
4. Clique em Cancelar prévia e confirme que o segundo original continua salvo.
5. Repita e clique Aplicar ajuste; confira a frase selecionada e as posteriores, salve, reabra e confirme persistência. Use Desfazer para testar reversão.
6. Teste setas, Shift + setas, Page Up/Page Down; depois teste “Acelerar 1%” e “Desacelerar 1%”.
7. Durante uma música em execução, abra a pesquisa de letras, importe a letra e use “Continuar daqui” para a frase atual.
8. Só depois teste queda/retorno de internet, com uma cópia offline válida do mesmo vídeo.

## Limitações conhecidas

- Se o cartão não tem tempo, a linha do tempo fica desabilitada até ele ser marcado.
- O ajuste atua sobre o relógio da letra, não sobre a velocidade do áudio.
- PT-BR é uma estimativa linguística.
- O fallback só funciona se existir cópia local válida do mesmo ID de vídeo.
- CI não substitui teste manual do WebView2 durante interrupção real de internet.

## Arquivos de continuidade

- [MEMORIA_CONTINUA.md](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/MEMORIA_CONTINUA.md)
- [Roteiro de testes](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/ROTEIRO_TESTES_CADASTRO_LETRAS.md)
- [Implementação](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/CADASTRO_LETRAS_IMPLEMENTACAO.md)
- [Histórico](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/HISTORICO_CADASTRO_LETRAS.md)

---

# Snapshot anterior preservado
# RETOMADA PRIORITÁRIA — LYRAVOXEN (28/11/2026, após ajuste de sincronização e failover)

**Repositório:** jabesguitar/Lyravoxen  
**Branch ativa:** feature/lyrics-structure-fast-sync  
**Último commit de código:** 075d77490459de68f57901716ec88f41f8c28fae  
**Último build completo aprovado:** [Windows build #982](https://github.com/jabesguitar/Lyravoxen/actions/runs/46167026801), commit e0b25b3; os dois jobs passaram.  
**Validação da proteção de buffering:** [build #983](https://github.com/jabesguitar/Lyravoxen/actions/runs/46167514287), commit 075d774, em execução na última consulta.  
**Main:** intocada; não fazer merge sem autorização.

## Mudanças já implementadas

- Ajuste fino de sincronização em −0,5 s, −0,1 s, +0,1 s, +0,5 s. A alteração começa no cartão selecionado e alcança as frases seguintes. Tempos já marcados são deslocados; cartões futuros recebem um offset pendente. O ajuste é salvo por música e pode ser desfeito.
- Botão “↪ Continuar daqui”: selecione a frase que está sendo cantada; o app grava o tempo de reprodução nesse cartão e prepara a continuação dali.
- A pesquisa/importação de letras é independente do player. A música pode continuar tocando enquanto o catálogo está aberto; importar a letra não deve recarregar o YouTube nem levar ao começo.
- Catálogo prioriza resultados com sinais linguísticos de PT-BR; “PT-BR provável” é estimativa, pois LRCLIB não oferece filtro oficial de país/locale.
- Corrigido o refresh dos botões no primeiro resultado; a importação temporizada está habilitada com pelo menos um cue.
- Failover online/offline implementado: duas falhas consecutivas de rede tentam trocar YouTube pela cópia offline válida do mesmo vídeo no tempo atual; quando a rede volta, o áudio local continua até o YouTube confirmar que retomou no mesmo segundo.
- O monitor foi ajustado para continuar detectando a rede quando o player entra em buffering, não somente quando o estado é exatamente “playing”.

## CI e artefatos

- #980 falhou na cobertura da Ajuda porque os novos botões ainda não estavam documentados; correção realizada.
- #981 falhou no dotnet publish por namespaces ausentes no novo arquivo partial; namespaces corrigidos.
- **#982 aprovado integralmente:** jobs cloud-worker-tests e build concluídos com sucesso; teste de timeline, pacote portátil e instalador gerados.
- Artefatos #982: Windows x64 15272102711; ZIP portátil 15272262281; instalador 15271444107.
- #983 valida a proteção de buffering (resultado pendente no último registro). Não substituir os artefatos #982 por um pacote não compilado.

## Próxima ação obrigatória

1. Confirmar o resultado do #983. Se falhar, ler os logs e corrigir antes de fechar o marco.
2. Fazer uma rodada manual única no Windows: iniciar YouTube com cópia offline válida; interromper internet durante a música; verificar troca mantendo segundo e letra; restaurar internet; verificar retorno ao YouTube sem salto. Testar também busca de letra durante reprodução, selecionar cartão atual, Continuar daqui, os quatro ajustes e persistência após fechar/reabrir.
3. Registrar resultados reais antes de declarar failover/sincronização plenamente validados.
4. Depois, avançar para a terceira aba remota completa de Cadastro de Letras e avaliação de forced alignment completo em português.

## Limitações conhecidas

- Sem cópia offline válida do mesmo vídeo, não há arquivo local para continuar a reprodução.
- O ajuste atual desloca tempos em segundos na sequência posterior; não muda a velocidade de reprodução do áudio.
- PT-BR é uma heurística e pode classificar incorretamente letras curtas ou multilíngues.
- CI não comprova, sozinho, o comportamento real do WebView2 quando a internet cai e retorna.
- A terceira aba remota completa e o alinhamento prévio integral da música ainda não estão implementados.

## Links permanentes de continuidade

- [Memória cronológica](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/MEMORIA_CONTINUA.md)
- [Implementação do Cadastro de Letras](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/CADASTRO_LETRAS_IMPLEMENTACAO.md)
- [Histórico do Cadastro de Letras](https://github.com/jabesguitar/Lyravoxen/blob/feature/lyrics-structure-fast-sync/docs/HISTORICO_CADASTRO_LETRAS.md)

---

# Snapshot anterior preservado
# RETOMADA PRIORITÁRIA — LYRAVOXEN (28/11/2026, após build #977)

**Ponto de retomada confirmado diretamente no GitHub.**

| Campo | Estado |
|---|---|
| Repositório | `jabesguitar/Lyravoxen` |
| Branch ativa | `feature/lyrics-structure-fast-sync` |
| Código funcional validado | `b2a0dfabdad6e470e0ec50d0cccdadd2844aafe8` |
| Último workflow | [Windows build #977](https://github.com/jabesguitar/Lyravoxen/actions/runs/46106917809) |
| Resultado | `cloud-worker-tests` e `build` concluídos com sucesso |
| Main | Não houve merge; permanece intocada |

## O que o #977 realmente representa

O commit `5598481` atualizou quatro arquivos de documentação e não mudou o código funcional. O build #977 recompilou e empacotou o mesmo código funcional aprovado em `b2a0dfa`. Assim, #977 é a execução mais recente e os pacotes mais recentes, mas não representa uma nova implementação da aplicação.

Artefatos do #977: Windows x64 `15247723159`; portátil ZIP `15247643490`; instalador `15248535524`. Todos constavam como não expirados na última consulta.

## Estado funcional conhecido

- **Cadastro de Letras / Estúdio de Letras:** parser de estrutura, texto-fonte separado das ocorrências, cartões por slide, marcação manual sequencial, prévia, desfazer, repetição, reordenação e persistência implementados.
- **Automático:** Whisper local incremental durante a reprodução, comparando transcrição com a sequência de cartões. Ainda não é alinhamento prévio completo (forced alignment) e falta validação com gravação cantada real.
- **Biblioteca Offline:** tenta primeiro o vídeo original quando há internet; se ocorrer erro do player e a cópia local for válida, usa fallback local. Sem internet, usa cópia local válida. MP3/WAV importado sem vínculo com YouTube permanece áudio local.
- **Controle remoto:** comandos atuais compatíveis com marcação sequencial, mas a terceira aba remota completa de Cadastro de Letras ainda não existe.
- **Limite conhecido:** player travado sem emitir `ready` ou `playerError` pode exigir timeout de inicialização.

## Próxima etapa — não reiniciar o planejamento

A validação manual do pacote consolidado #977 continua pendente. Testar os quatro cenários online/offline da Biblioteca e o fluxo de criação, marcação, salvamento e recuperação do Cadastro de Letras. Registrar os resultados reais. Depois avançar para a aba remota de Cadastro de Letras e o protótipo/benchmark de alinhamento completo de áudio em português.

## Restrições permanentes

- Não fazer merge na `main` sem autorização explícita.
- Não alterar telas não relacionadas nem restaurar layout antigo.
- Preservar recursos válidos, dados e metadados.
- Manter a solução gratuita e leve sempre que viável.
- Não declarar alinhamento automático completo ou terceira aba remota pronta sem implementação e testes.
- Manter o histórico cronológico em `MEMORIA_CONTINUA.md`; este arquivo é o resumo operacional mais recente.

---

# LYRAVOXEN — ESTADO ATUAL E RETOMADA (28/11/2026)

**Branch ativa:** `feature/lyrics-structure-fast-sync`  
**HEAD de código validado:** `b2a0dfabdad6e470e0ec50d0cccdadd2844aafe8`  
**Build mais recente:** Windows build #976 — [run 46106316394](https://github.com/jabesguitar/Lyravoxen/actions/runs/46106316394), concluído com sucesso nos dois jobs.  
**Main:** não houve merge nem alteração na `main`.

## Resultados CI confirmados

- **#974 — commit `91a7bc1`:** compilação Windows, testes de timeline e suíte auxiliar concluídos com sucesso; gerados Windows x64, ZIP portátil e instalador.
- **#975 — commit `26c70d1`:** mesmos dois jobs aprovados; validou a preferência pelo vídeo original do YouTube e fallback para a cópia local quando o player falha.
- **#976 — commit `b2a0dfa`:** ambos os jobs concluídos com sucesso. A suíte auxiliar passou 17/17 etapas; o job Windows passou por Rust, build C#, bundle, `Test cue timeline`, ZIP portátil e instalador.
- **Artefatos do #976:** Windows x64 (`15247444367`), portátil (`15248120574`) e instalador (`15248205075`).
- **Integridade conferida nesta sessão:** ZIP externo do portátil e ZIP externo do instalador passaram em `zipfile.testzip()`; o ZIP portátil interno também passou, contém 1.438 entradas e inclui `Lyravoxen.exe`; o instalador extraído tem cabeçalho `MZ`.
- Os testes CI provam compilação e os testes automatizados configurados; não substituem teste manual real de sincronização com uma música cantada.

## Cadastro de Letras — o que está no código

- A antiga aba de marcação por estrofe foi substituída por **Cadastro de letras / Estúdio de Letras**.
- Texto-fonte completo permanece separado das ocorrências de execução.
- Parser textual reconhece cabeçalhos de estrofe/verso, coro/refrão, ponte, intro/final e marcadores de repetição `2x`/`x2`; blocos repetidos apontam para o mesmo texto-fonte.
- A grade cria cartões por **slide/bloco de projeção** (respeitando `_maxProjectionLines`), e não apenas um botão por linha. Cada cartão mostra o conteúdo do slide, seção/ocorrência, tempo e estado de revisão.
- Marcação manual sequencial: iniciar, marcar o próximo slide com clique/Espaço, desfazer, concluir/salvar ou cancelar. Também existem repetição de bloco, reordenação e prévia.
- Busca integrada gratuita via LRCLIB para título/intérprete/álbum; botão separado abre pesquisa web para outras fontes. A pesquisa LRCLIB não é busca no corpo integral da letra.
- Tempos guardam seção, ocorrência, linha-fonte, confiança, necessidade de revisão e flag manual; normalização e arquivo permanente preservam esses dados.
- A projeção isola seção/ocorrência para impedir vazamento de linhas entre blocos; ordem personalizada dos slides é persistida.
- Reconhecimento automático atual continua sendo **Whisper local incremental durante a reprodução**, comparando linhas reconhecidas com a sequência de cartões e marcando o slide correspondente. Não é ainda forced alignment prévio da música inteira nem foi validado manualmente em uma gravação real.
- Controles de marcação antigos foram removidos/adaptados; os comandos remotos existentes e o atalho por voz mantêm compatibilidade com a marcação sequencial. **A terceira aba remota completa de Cadastro de Letras ainda não foi implementada.**

## Biblioteca Offline — comportamento implementado

- Quando um item offline contém um ID/URL original do YouTube e há internet, a fila e a seleção direta na Biblioteca tentam primeiro o vídeo original, para preservar a imagem/vídeo.
- A referência da cópia local permanece reservada até o player informar estado de reprodução (`state == 1`). Se o player envia `playerError` e a cópia local ainda existe e não expirou, ela é usada como fallback.
- A validade de retenção afeta somente a cópia local: mesmo que o arquivo tenha expirado ou sido removido, o aplicativo ainda tenta reproduzir o vídeo original online.
- Sem internet, o fallback local só ocorre se o arquivo existir e estiver dentro da validade. Caso contrário, a aplicação informa que não existe cópia offline utilizável.
- Arquivos MP3/WAV importados sem vídeo original vinculado não têm como abrir um vídeo do YouTube; permanecem reprodução local.
- Limite conhecido: o fallback após falha online depende do evento de erro do player. Um player travado sem emitir `ready`/`playerError` ainda pode exigir melhoria futura com timeout de inicialização.

## Próximo passo prático

1. O pacote #976 está aprovado para **uma rodada de teste manual controlada**. Use o portátil ou instalador do #976, não os pacotes dos runs anteriores.
2. Testar um item offline com internet (deve abrir YouTube e mostrar o vídeo), o mesmo item sem internet (deve usar o arquivo local), um item com cópia local expirada mas link original válido (deve tentar YouTube), e um vídeo privado/sem incorporação com cópia local válida (deve cair para áudio local).
3. Na aba Cadastro de Letras, testar colar uma letra completa, criar cartões/slides, marcar em reprodução, desfazer/repetir, salvar, fechar/reabrir e conferir que os tempos e a ordem persistem.
4. Registrar resultados reais antes de declarar a remodelagem concluída. Depois avançar para: aba remota dedicada ao cadastro e protótipo/benchmark de alinhamento completo de áudio cantado em português.

## Regras permanentes

- Não fazer merge na `main` sem autorização explícita.
- Não chamar o usuário para testar builds intermediários.
- Não afirmar que o alinhamento automático completo ou a terceira aba remota está pronta.
- Preservar dados e recursos válidos fora do escopo.
- Manter solução gratuita e leve sempre que viável.
- Atualizar este estado e o histórico após novos resultados; snapshots antigos abaixo permanecem como histórico, não como status atual.

---


# HISTÓRICO DE RETOMADAS ANTERIORES (PRESERVADO)

---
---

# Lyravoxen — Registro de retomada
**Atualizado em:** 26/11/2026  
**Branch:** `feature/offline-library-on-redesign`  
**Commit de referência:** `0f5b591aa417c408cc7ca55df43096ae26043130`

## Objetivo imediato
Consolidar as correções da aba **Próxima música**, o fluxo real de mídia offline e a documentação, antes de pedir uma única rodada de testes manuais ao usuário.

## Evidências recebidas do usuário
Foram recebidas duas capturas de tela em 26/11/2026.

### 1. Aba Próxima música
- O painel lateral esquerdo ainda apresenta barra de rolagem vertical.
- Os controles de preparar, confirmar/verificar, proteção, permitir, voltar/avançar, atualizar/copiar link e fontes continuam ocupando espaço vertical e parte das opções fica abaixo da área visível.
- Pedido do usuário: reorganizar os controles em layout compacto/minimalista, mantendo as ações necessárias visíveis sem rolar.
- Restrição: não reduzir a área útil do navegador/WebView2 nem prejudicar pesquisa, abas e reprodução.

### 2. Botão “Baixar offline” nos Pedidos
- A ação atual abre uma caixa de diálogo para escolher um arquivo MP3/WAV já existente.
- O usuário esperava que o botão baixasse a mídia da fonte autorizada e a salvasse automaticamente na Biblioteca Offline, sem abrir um seletor de arquivo para localizar algo.
- Correção de produto necessária: distinguir claramente **Baixar de URL direta autorizada** de **Importar arquivo MP3/WAV local**. A importação local deve continuar disponível como alternativa.
- Ao baixar de uma URL direta autorizada, salvar em armazenamento do Lyravoxen, validar tipo MIME/extensão/tamanho/timeout, calcular hash, evitar duplicatas e associar a cópia à identidade exata do pedido/gravação.
- Se o pedido contiver somente URL do YouTube, preservar URL/ID e explicar que o link por si só não fornece um arquivo offline autorizado. Não implementar extração de áudio, DRM bypass ou contorno de restrições da plataforma.
- Ao preparar/tocar novamente, priorizar a cópia local vinculada à versão exata e não procurar correspondência apenas pelo título.

## CI concluído — execução 45874275889
**Status:** sucesso em 26/11/2026.  
**Branch:** `feature/offline-library-on-redesign`  
**SHA:** `0f5b591aa417c408cc7ca55df43096ae26043130`

Jobs aprovados:
- `cloud-worker-tests`: sucesso.
  - Check Help coverage
  - Extract and test Cloudflare Worker
  - Install Playwright Chromium
  - Test mobile remote page
- `build`: sucesso.
  - Restore e Build .NET
  - Test cue timeline
  - Pacote portátil ZIP
  - Instalador Inno Setup
  - Upload dos artefatos

Artefatos gerados:
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15144741646`
- `Lyravoxen-Windows-x64-portable` — artifact ID `15144651792`
- `Lyravoxen-Windows-x64` — artifact ID `15143443015`

A execução comprova build e testes automatizados indicados acima. **Não comprova** inspeção visual em diferentes resoluções, reprodução real offline, nem download de áudio por URL.

## Decisões e restrições preservadas
- Não fazer merge na `main` sem aprovação explícita.
- Não pedir ao usuário para instalar builds intermediários.
- O usuário só fará uma rodada manual quando o conjunto estiver consolidado.
- Manter o app leve e preservar o redesign aprovado.
- Preservar histórico, letras, metadados, URLs e identidade exata das gravações.
- Manter importação manual MP3/WAV.
- Não prometer remoção de anúncios first-party/in-stream do YouTube.

## Checklist de trabalho
### A fazer
- [ ] Inspecionar e reorganizar o painel esquerdo de Próxima música para remover a necessidade de rolagem, sem clipping.
- [ ] Manter editor/prévia/navegador com áreas úteis preservadas.
- [ ] Implementar download de URL direta de áudio autorizada, separado da importação local.
- [ ] Validar MIME, extensão, tamanho, timeout, hash, deduplicação e mensagens de erro.
- [ ] Garantir que o arquivo baixado seja reproduzido offline pelo fluxo de preparar/tocar a próxima música.
- [ ] Implementar/validar expiração automática enquanto o app estiver aberto, apagando somente o arquivo e preservando ficha/letra/metadados.
- [ ] Revisar proteção do navegador e exceção “Permitir neste site”.
- [ ] Atualizar Ajuda e “Novidades desta versão”.
- [ ] Executar build, testes automatizados e verificações estáticas/visuais possíveis.
- [ ] Gerar uma única compilação consolidada para a rodada manual do usuário.

### Feito e confirmado
- [x] Capturas de tela analisadas e problemas reproduzidos visualmente no relato.
- [x] Run `45874275889` terminou com sucesso.
- [x] Artefatos Windows x64, portátil e instalador foram gerados.
- [x] Testes do Worker, página remota mobile e cobertura da Ajuda passaram no run citado.

### Testes manuais — somente após consolidação
- [ ] Próxima música: verificar que todos os controles necessários ficam visíveis sem rolagem.
- [ ] Próxima música: verificar pesquisa, abas e reprodução no navegador.
- [ ] Pedidos: testar URL direta autorizada e confirmar download/salvamento automático.
- [ ] Pedidos: testar URL apenas do YouTube e confirmar mensagem transparente sem falsa indicação de download.
- [ ] Pedidos: importar arquivo MP3/WAV local como alternativa.
- [ ] Preparar/tocar: desligar internet e confirmar reprodução da cópia local exata.
- [ ] Biblioteca Offline: conferir validade e preservação de letras/metadados após expiração.
- [ ] Proteção: alternar proteção e exceção de domínio sem quebrar sites necessários.

## Próxima ação
Continuar diretamente na branch `feature/offline-library-on-redesign`, inspecionando os XAML e serviços existentes antes de alterar. Não pedir nenhuma ação ao usuário agora. Atualizar este registro e `MEMORIA_CONTINUA.md` após mudanças significativas.


## Atualização após as capturas — 26/11/2026
- Alterado o painel esquerdo da aba Próxima música no commit 7580049ac07b6096e1b86fd602bb8716541df236.
- Removido o ScrollViewer que permitia rolagem vertical; os controles foram reorganizados em grade compacta, com botões de menor altura/padding e fontes menores. As ações de proteção, navegação, atualização, copiar link, fontes e abas foram mantidas.
- A coluna direita que contém o navegador/WebView2 foi preservada sem alteração intencional de largura/estrutura.
- Workflow acionado automaticamente pelo push: 45875746475 (status queued no último acompanhamento). Não instalar/testar até o CI terminar e até a rodada consolidada.
- A alteração visual ainda precisa passar por build e inspeção real; não declarar como validada visualmente antes disso.

## Registro documental
- Arquivo completo de retomada: este arquivo, mantido no repositório.
- Histórico cronológico: MEMORIA_CONTINUA.md atualizado no commit 8a115be77d78aab91945537d425a7b8c6bc65134.
- Cópia local para o usuário: RETOMADA_ATUAL_LYRAVOXEN.md.


## Pacote único de correções solicitado — 26/11/2026

O usuário pediu que as correções abaixo sejam tratadas como um único bloco integrado, sem entregas ou testes fragmentados. Nenhuma dessas tarefas deve ser considerada concluída apenas por estar planejada.

### A. Navegador com proteção contra anúncios e rastreadores
- O usuário já havia solicitado que o navegador interno se comporte de forma semelhante a um navegador com proteção, reduzindo anúncios intrusivos, pop-ups e rastreadores.
- A proteção atual baseada em listas/domínios e a exceção Permitir neste site foram relatadas como não funcionando corretamente; precisam ser investigadas, corrigidas e testadas.
- Melhorar bloqueio de anúncios e rastreadores de terceiros, pop-ups e redirecionamentos indesejados, mantendo exceções por site e controles claros de ligar/desligar proteção.
- Preservar compatibilidade com YouTube, pesquisa, login, abas, sites de letras, downloads autorizados e reprodução WebView2.
- Limite técnico a comunicar: não prometer bloqueio de anúncios first-party/in-stream servidos pelo próprio YouTube ou pela mesma origem do conteúdo. Não quebrar player ou APIs essenciais para tentar removê-los.
- Incluir explicação honesta na Ajuda sobre o que a proteção bloqueia, o que pode permanecer e como permitir um site.

### B. Painel da aba Próxima música
- Corrigir a rolagem vertical do painel lateral esquerdo, deixando os comandos principais acessíveis sem rolar.
- Usar botões minimalistas/compactos e reorganização em grade, sem cortar comandos.
- Preservar integralmente a área útil do navegador/WebView2, pesquisa, abas e reprodução.
- A primeira alteração visual foi enviada no commit 7580049ac07b6096e1b86fd602bb8716541df236; ainda depende do CI e inspeção visual real.

### C. Sistema único de Biblioteca Offline — Pedidos e Biblioteca
O usuário confirmou que o mesmo problema do botão Baixar offline dos Pedidos também ocorre na aba Biblioteca Offline: a ação abre seletor/pesquisador de arquivos ou pastas e não salva a mídia na Biblioteca como esperado. Corrigir ambos os pontos com um único serviço central.

**Pedidos**
- Baixar URL direta de arquivo de áudio autorizada e salvar automaticamente no armazenamento interno do Lyravoxen, sem pedir pasta de destino nem abrir seletor de arquivo de origem.
- Associar o arquivo ao pedido e à identidade exata da gravação/versão.
- Se a URL for apenas do YouTube, preservar URL/ID e informar que não há arquivo offline autorizado disponível; não extrair áudio nem contornar restrições da plataforma.

**Biblioteca Offline**
- A ação para adicionar/preparar mídia offline deve salvar a cópia no armazenamento interno do Lyravoxen e registrar o item na coleção/pasta selecionada.
- Não abrir seletor de pasta de destino no fluxo normal de download/salvamento.
- Manter ação separada Importar MP3/WAV para selecionar um arquivo já existente no computador; após selecionar, copiar para o armazenamento interno e criar/atualizar o registro da Biblioteca.

**Serviço comum e critérios técnicos**
- Um diretório interno padrão, criação automática de pastas, registro persistente, progresso/estado e mensagens claras.
- Validar protocolo, MIME, extensão, tamanho máximo e timeout para URL direta autorizada.
- Calcular hash e deduplicar sem confundir gravações ou tons diferentes; nunca casar somente pelo título.
- Unificar metadados e prazo de expiração (5, 7, 14 ou 30 dias), limpeza automática enquanto o app estiver aberto e após reinicialização.
- Expiração remove somente o arquivo local; preservar ficha, letra, histórico, metadados e link.
- Garantir que preparar/tocar use a cópia local exata, inclusive após reiniciar o app e sem internet.

### D. Documentação, testes e entrega
- Atualizar Ajuda e Novidades da versão para navegador/proteção, Pedidos, Biblioteca, importação, download e limites.
- Atualizar MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md cronologicamente.
- Rodar build e testes automatizados; fazer inspeção estática e visual possível; não afirmar teste manual que não ocorreu.
- Só depois entregar uma única compilação consolidada e um checklist de testes para o usuário.
- Não solicitar instalação de builds intermediários e não fazer merge na main sem aprovação explícita.

### Checklist integrado de aceitação
- [ ] Próxima música: comandos principais visíveis sem rolagem e sem clipping; navegador mantém tamanho útil.
- [ ] Navegador: proteção liga/desliga; bloqueio de terceiros/pop-ups funciona; Permitir neste site cria exceção efetiva; YouTube/pesquisa/login/abas/letras/reprodução continuam funcionais.
- [ ] Navegador: Ajuda explica limites de anúncios first-party/in-stream do YouTube.
- [ ] Pedidos: URL direta autorizada baixa e salva automaticamente na pasta interna.
- [ ] Pedidos: URL somente YouTube não é falsamente apresentada como arquivo baixado; URL/ID permanecem vinculados.
- [ ] Biblioteca: adicionar mídia registra e salva automaticamente na coleção selecionada, sem pedir pasta de destino.
- [ ] Biblioteca: importar MP3/WAV seleciona origem, copia para armazenamento interno e cadastra o item.
- [ ] Pedidos e Biblioteca usam o mesmo serviço, hash/deduplicação, metadados e validade.
- [ ] Reprodução da cópia correta funciona offline e após reiniciar o app.
- [ ] Expiração remove apenas mídia e preserva registros/letras/metadados.
- [ ] Ajuda, Novidades, testes CI e build consolidado aprovados.


## 26/11/2026 — Correção do erro de cobertura da Ajuda
- Erro reportado pelo usuário: `tests/help_coverage.py` falhou porque o botão `Permitir site` não era citado literalmente na Ajuda.
- Atualizado `MainWindow.Help.cs` para documentar o rótulo exato `Permitir site`, seu alias `Permitir neste site` e os passos para criar exceção persistente e recarregar a página.
- A validação local do conteúdo atual encontrou zero rótulos ausentes na comparação textual executada nesta sessão. O resultado oficial será o workflow do GitHub após o commit.
- Commit da correção: `4e70f3846631deac46ba686082e4f183516ccbbb`.
- O build completo ainda não foi declarado pronto. O próximo passo é conferir o workflow acionado por esse commit e corrigir qualquer falha antes de solicitar teste manual.

## Observação funcional importante sobre Biblioteca Offline
- Inspeção do código confirmou que `ImportAudio_Click` abre `OpenFileDialog` para escolher um arquivo-fonte MP3/WAV e depois copia o arquivo para `%LOCALAPPDATA%/Lyravoxen/Media`, cria `LibraryVideo` offline e chama `SaveLibrary`. Esse seletor é de origem do arquivo, não de destino. O fluxo de URL direta ainda não existe na Biblioteca; `AddCurrentVideoToFolder_Click` guarda apenas link/ID e letra, sem baixar mídia.
- Em Pedidos, `ImportOfflineForRequest` também abre seletor de arquivo-fonte, copia para a pasta interna e associa ao pedido; não é download da URL do pedido.
- Para atender ao pedido do usuário, o pacote deve tornar explícito o fluxo: URL direta autorizada = download automático; arquivo local = selecionar origem e copiar automaticamente para a biblioteca interna; link YouTube isolado = não oferecer falso download nem extrair áudio.


## Continuação executada — 26/11/2026

### Estado atual da implementação
- Branch preservada: `feature/offline-library-on-redesign`. A `main` não foi alterada.
- Criado o projeto compartilhado `src/Lyravoxen.Offline`, sem dependência de WPF, para permitir testes funcionais multiplataforma.
- Implementado `OfflineMediaService` para download de URLs diretas autorizadas e importação local MP3/WAV:
  - limite padrão de 50 MB, timeout de 45 segundos, cancelamento e remoção de arquivos temporários após falha;
  - validação HTTP/HTTPS, MIME quando informado, extensão e assinatura MP3/WAV;
  - validação DNS/IP público, bloqueio de redes privadas e redirecionamentos limitados; conexão usa o IP público validado para reduzir risco de DNS rebinding;
  - hash SHA-256 e deduplicação por conteúdo;
  - links do YouTube são recusados como fonte de arquivo de áudio.
- Aba Pedidos: URLs diretas de áudio são baixadas; links somente do YouTube explicam a limitação e oferecem seleção de arquivo autorizado local. A cópia é associada ao pedido e à Biblioteca.
- Biblioteca: aceita URL direta ou importação local. Adicionado editor de título, intérprete e letra na própria aba Biblioteca, sem depender da aba Cadastrar letras. A sincronização existente é preservada.
- Pastas distintas podem referenciar a mesma mídia deduplicada sem duplicar os bytes.
- Expiração: limpeza a cada minuto e na inicialização. O arquivo só é excluído quando não há outra referência ativa na Biblioteca ou em Pedidos; fichas, letras e metadados permanecem.
- Aba Próxima música: painel de comandos reorganizado em layout compacto, mantendo a coluna do navegador/WebView2.
- Proteção: política de bloqueio extraída para componente puro e testável. Os domínios protegidos do YouTube/Googlevideo permanecem permitidos; domínios de anúncios podem ser bloqueados e exceções do usuário são respeitadas.

### Testes automatizados adicionados
Projeto: `tests/Lyravoxen.OfflineTests`.
- Importação local WAV e MP3.
- Download direto WAV e MP3 com respostas HTTP controladas.
- Hash/deduplicação e preservação dos bytes.
- Recusa de YouTube como fonte de áudio.
- Bloqueio de DNS privado e redirecionamento para rede privada.
- Redirecionamento HTTPS permitido, limite de tamanho e recusa de HTML.
- Política do navegador: preservar YouTube/googlevideo, bloquear domínio de anúncio, respeitar exceções e evitar correspondência parcial.
- Expiração: preservar arquivo ainda referenciado por outra pasta ou pedido e permitir excluir quando não houver referências.

### Evidência de CI
- Run `45888141360`, commit `1c888e98`: job `cloud-worker-tests` concluído com sucesso. Serviço offline, cobertura da Ajuda, C# static checks, testes do Worker e página remota mobile aprovados. O teste offline nessa revisão cobria os fluxos de WAV, URL direta, redirecionamento, limite de tamanho e política do navegador; ainda não incluía os testes de expiração e MP3 acrescentados depois.
- Run `45887612874`, commit `5003f831`: jobs `cloud-worker-tests` e `build` concluídos com sucesso. A compilação Windows confirmou a integração inicial do serviço com Pedidos/Biblioteca e o timer de expiração, mas ocorreu antes do editor da Biblioteca e da compactação final da aba Próxima música. Não é a compilação final desta rodada.
- Run `45888415155`, commit `2b9f8418`: no último acompanhamento, o teste offline, cobertura da Ajuda, C# static checks e testes do Worker estavam aprovados; Playwright / teste mobile ainda estava em execução. Esse run contém os testes adicionais de MP3 e política de expiração. Aguardar conclusão antes de liberar build.

### Limitações que ainda impedem declarar pronto
- Os testes de mídia usam arquivos sintéticos e handlers HTTP controlados; ainda não comprovam reprodução real de MP3/WAV pelo MediaElement do Windows nem download contra diferentes servidores externos.
- A política do bloqueador está testada, mas ainda falta teste de integração com WebView2 real confirmando que a pesquisa, login e reprodução do YouTube permanecem funcionais e que a exceção “Permitir site” funciona em navegação real.
- A nova disposição da aba Próxima música foi validada por XAML/build, mas ainda requer inspeção visual em uma janela real e em diferentes resoluções.
- A execução Windows `45887612874` é evidência de build intermediário, não da versão final com o editor e o layout compactado.
- O workflow contém cron diário `17 10 * * *`, mas GitHub Actions executa `schedule` somente a partir da branch padrão. Como não foi autorizado merge na `main`, a rotina diária ainda não está ativa para esta branch. Os testes continuam sendo executados a cada push e podem ser acionados manualmente pela interface do GitHub.

### Próximas ações
1. Aguardar o término do run `45888415155` e conferir os logs completos dos 21 testes funcionais.
2. Fazer uma compilação Windows consolidada com todas as alterações atuais; corrigir qualquer falha de build e repetir.
3. Atualizar este registro com o SHA final, os jobs e os artefatos reais.
4. Só então preparar a única compilação para a rodada de testes do usuário, com checklist específico de navegação real, reprodução offline, expiração e editor da Biblioteca.
5. Não fazer merge na `main` sem aprovação explícita.


## Resultado da compilação consolidada — 26/11/2026

<badge color="success">CI e build Windows aprovados</badge>

- Workflow: [45889091270](https://github.com/jabesguitar/Lyravoxen/actions/runs/45889091270)
- SHA validado: `76e1f018a9e84c65505de05064eb50534ae0cd86`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - 21 verificações do serviço offline e políticas de navegador/expiração.
  - Cobertura da Ajuda: sucesso.
  - C# static checks: sucesso.
  - Cloudflare Worker tests: sucesso.
  - Playwright Chromium / mobile remote page: sucesso.
- Job `build`: sucesso.
  - Geração de ícone e splash compacta: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.

### Artefatos desta compilação
- `Lyravoxen-Windows-x64` — artifact ID `15150797165` — 76,260,202 bytes.
- `Lyravoxen-Windows-x64-portable` — artifact ID `15150578815` — 76,294,856 bytes.
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15150673234` — 53,834,443 bytes.
- Os três artefatos constavam como disponíveis e não expirados no momento da consulta.

### Correção realizada durante a compilação
- A primeira tentativa completa falhou por uma referência ambígua a `HorizontalAlignment.Right` no editor da Biblioteca.
- Corrigido para `System.Windows.HorizontalAlignment.Right`.
- A compilação seguinte no SHA acima passou por completo.

### Situação para a rodada única do usuário
- A compilação Windows consolidada foi gerada e está disponível nos artefatos do workflow.
- Ainda não há comprovação manual em um PC com WebView2 real de anúncios, pesquisa/login/reprodução do YouTube; a política de bloqueio foi testada isoladamente.
- A reprodução real de MP3/WAV offline e o comportamento visual do editor/layout em diferentes resoluções também dependem da validação manual no computador anfitrião.
- Não fazer merge na `main` sem aprovação explícita.
- Rotina diária: cron está no workflow da branch, mas GitHub Actions só dispara `schedule` na branch padrão. Como a `main` permanece intacta, os testes diários ainda não estão ativos; o CI roda a cada push e pode ser iniciado manualmente pela interface do GitHub.

### Próxima ação
Entregar ao usuário esta única compilação consolidada e o checklist manual final. Se os testes manuais forem aprovados, registrar a aprovação antes de considerar merge na `main`.


## Revisão corretiva — Pedidos, Biblioteca Offline e anúncios — 26/11/2026

### Solicitações do usuário
- A aba Próxima música ainda mostra anúncios no início do vídeo.
- Pedidos e Biblioteca Offline não estavam concluindo o fluxo esperado para links do YouTube; o usuário relatou dificuldade em baixar, salvar em pasta e renomear/organizar músicas.
- Exibir IP/endereço de origem de quem usa o formulário público, com bloqueio e desbloqueio para reduzir spam/sabotagem.
- Fazer uma única revisão ampla e uma única rodada manual, sem builds vazios intermediários.

### Limites técnicos e de plataforma
- Não implementar extração de áudio do YouTube nem contorno de anúncios/restrições. O player incorporado pode exibir anúncios servidos pela própria origem do YouTube; o bloqueador de domínios de terceiros não garante removê-los.
- Para offline, são suportados: arquivo MP3/WAV local autorizado ou URL HTTPS direta que entregue o arquivo de áudio. URL de página do YouTube não é URL direta de áudio.
- MAC não é disponibilizado ao servidor quando alguém acessa um site pela internet; o Worker pode registrar o IP público fornecido pelo Cloudflare. Não exibir campo MAC fictício.
- O código do Worker foi atualizado na branch, mas o serviço em produção `lyravoxen-pedidos.ferkt319.workers.dev` não foi implantado por esta sessão: não há conexão autorizada com a conta Cloudflare. Para ativar IP/rate-limit na URL pública, é necessária uma implantação única do novo código pelo painel Cloudflare. Pedidos antigos, criados antes do Worker novo, podem não ter IP.

### Implementações desta rodada
- Worker Cloudflare:
  - captura e armazena IP público `CF-Connecting-IP` junto com texto e horário do pedido;
  - bloqueio/desbloqueio autenticado por IP via `/bloqueios`;
  - limite básico de 5 envios por IP por janela de 10 minutos, além da fila global de até 150 pedidos;
  - aviso no formulário sobre registro do IP público e horário para prevenção de abuso, esclarecendo que MAC não é coletado;
  - documentação orienta a atualizar o Worker existente sem recriar KV ou trocar `ADMIN_TOKEN`.
  - KV é eventualmente consistente; o rate-limit no Worker é proteção básica. Para ataques concorrentes/coordenados, complementar com regra Rate Limiting no Cloudflare.
- App Pedidos:
  - sincroniza a lista de bloqueios remotos quando abre a janela;
  - exibe IP público por pedido quando o Worker atualizado o fornece;
  - oferece Bloquear este IP / Desbloquear este IP e Atualizar bloqueios da internet;
  - se IP vier vazio, avisa que o Worker público pode estar desatualizado;
  - normaliza e valida endereços IP ao cadastrar bloqueios.
- Biblioteca:
  - importar URL direta que falhe agora oferece selecionar arquivo MP3/WAV local;
  - colar URL do YouTube apresenta explicação e abre diretamente o seletor de arquivo autorizado;
  - botão de importação continua aceitando múltiplos MP3/WAV;
  - seleção de destino ao salvar pedido offline; não fixa tudo numa pasta genérica;
  - novos comandos Mover para outra pasta e Remover desta pasta (o segundo preserva o arquivo de áudio);
  - seletor permite criar nova pasta;
  - busca inclui título, intérprete e compositor;
  - renomear pasta valida nomes duplicados;
  - adicionar vídeo atual à pasta usa identidade exata (ID do vídeo ou caminho da mídia offline), preservando metadados;
  - SaveLibrary agora retorna sucesso/falha; operações críticas não exibem sucesso falso quando a persistência falha.
- Ajuda atualizada para os novos botões e comportamento.

### Validação final
- Workflow: [45894030900](https://github.com/jabesguitar/Lyravoxen/actions/runs/45894030900)
- SHA: `4f39f92562b6eb470b16be1d3513e9d1ecbe8543`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - Serviço offline: 21 verificações aprovadas (MP3/WAV, URL direta, deduplicação, SSRF, redirecionamentos, limite de tamanho, política de anúncios e expiração compartilhada).
  - Worker: 44 testes aprovados, incluindo bloqueio/desbloqueio por IP e rate-limit.
  - Ajuda: cobertura aprovada.
  - C# static checks: aprovados.
  - Formulário público em Chromium: 25 testes aprovados.
  - Página mobile em Chromium: 112 testes aprovados.
- Job `build`: sucesso.
  - Ícone e splash: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.
- Artefatos gerados:
  - `Lyravoxen-Windows-x64`: ID `15153435863`, 76,266,769 bytes.
  - `Lyravoxen-Windows-x64-portable`: ID `15153276186`, 76,302,238 bytes.
  - `Lyravoxen-Installer-Windows-x64`: ID `15153231348`, 53,845,674 bytes.
  - Expiração prevista dos artefatos: 24/02/2027.
- `main` continua no SHA `2051135a6e4915c13dda5730fa0248ed7dbcfe2f`; não foi alterada nem recebeu merge.

### Limitações ainda abertas
- Anúncios in-stream/first-party do YouTube continuam fora do alcance garantido do bloqueador; não prometer reprodução YouTube sem anúncios.
- O Worker em produção precisa ser atualizado manualmente uma única vez para IP e bloqueios remotos aparecerem nos pedidos futuros.
- Testes automatizados de mídia usam fixtures sintéticas e servidor HTTP controlado; reprodução real via WebView2/MediaElement e navegação real no PC anfitrião ainda exigem validação do usuário.
- O pacote está pronto para uma única rodada manual no PC anfitrião; não pedir testes de builds intermediários.

### Próxima ação
1. Usuário instala a versão consolidada.
2. Uma única implantação do Worker atualizado no Cloudflare, mantendo namespace KV e segredo existentes.
3. Uma única rodada manual com MP3/WAV real, salvar/mover/renomear, pedido público com IP e navegação YouTube.
4. Registrar os resultados antes de qualquer merge na `main`.

## 27/11/2026 — Esclarecimento do requisito de mídia offline do YouTube

### Solicitação e justificativa do usuário
- O usuário esclareceu que insiste no YouTube porque muitas gravações necessárias não existem em outras fontes, especialmente versões específicas de playback.
- Exemplos citados: mesma música em meio tom abaixo, dois tons abaixo e outras tonalidades/arranjos preparados por terceiros.
- Para o evento, não basta encontrar outra gravação com o mesmo título: precisa ser exatamente a versão selecionada, preservando tom, arranjo e identidade do vídeo.
- Objetivo operacional: ter previamente uma cópia local utilizável quando faltar energia ou internet, sem comprometer a continuidade do evento.
- Restrição de custo reafirmada: solução gratuita, sem APIs ou assinaturas pagas adicionais.

### Decisão de produto / interpretação
- Preservar o vínculo exato entre item de repertório e gravação: YouTube videoId + URL original + metadados/descrição da versão (ex.: -1 semitom, -2 tons, playback).
- Não substituir automaticamente uma gravação por outra que tenha o mesmo título.
- A interface deve distinguir claramente: disponível online, arquivo offline pronto, fonte não baixável diretamente e requer arquivo autorizado.
- O requisito do usuário é continuidade offline da versão exata, não apenas cache de letras ou link.

### Limite e alternativas técnicas
- Sites de terceiros que aceitam URL do YouTube normalmente extraem ou convertem o fluxo de mídia; o fato de existirem não significa que o Lyravoxen possa reproduzir essa técnica ou que ela seja estável/segura/permitida.
- Não implementar extração de streams protegidos, DRM bypass, nem contorno de anúncios/restrições do YouTube.
- YouTube Premium/offline mantém a mídia no ambiente oficial do YouTube e não disponibiliza um MP3/WAV comum para o Lyravoxen acessar como arquivo local.
- Caminhos gratuitos viáveis para manter a gravação exata: arquivo fornecido pelo próprio criador/intérprete/autor do playback; link direto de download disponibilizado oficialmente; arquivo MP3/WAV que o usuário já possua e tenha direito de usar; ou gravação/produção própria autorizada.
- O fluxo do Lyravoxen deve permitir anexar/importar essa cópia ao item já cadastrado no YouTube, preservando o videoId como referência da versão e o hash do arquivo como identidade da cópia local.
- Se não houver arquivo autorizado, manter o link exato para reprodução online pelo player oficial e informar que ainda não há cópia offline; não declarar “Baixado” quando só foi salvo o link.

### Pendência
- Avaliar UX para associar um arquivo offline ao item do YouTube sem perder título, intérprete, autor, tom e videoId; permitir que o operador escolha explicitamente qual gravação/arquivo corresponde à versão selecionada.
- Testar reprodução offline real dessa cópia local, com internet desligada, antes de declarar o fluxo aprovado.

## 27/11/2026 — Confirmação do fluxo desejado para “Baixar offline” e retenção

### Requisito confirmado pelo usuário
- Na janela **Pedidos**, ao receber um pedido com link do YouTube, deve existir a ação **Baixar offline** no próprio pedido, sem exigir que o operador procure manualmente um arquivo no computador.
- O usuário espera que o download seja iniciado a partir do link recebido e que o arquivo fique guardado localmente para uso no evento, evitando depender de internet/energia.
- O mesmo princípio de armazenamento temporário deve atender à Biblioteca Offline.
- O usuário quer escolher o prazo de retenção dentre as opções já planejadas: **5, 7, 14 ou 30 dias**.
- Ao vencer o prazo, apagar somente o arquivo de mídia local para evitar acúmulo e peso excessivo no computador; preservar pedido, título, link, letra, metadados e histórico.
- A seleção do prazo deve ser clara no fluxo de download/armazenamento; o vencimento precisa ser visível e a limpeza automática deve ser confiável.
- O usuário reforçou que a experiência desejada é pelo link do pedido, sem seletor de arquivos como caminho principal.

### Limite técnico e comportamento honesto
- Um link de página/vídeo do YouTube não é uma URL direta de arquivo MP3/WAV. O serviço de mídia atual rejeita explicitamente hosts YouTube.
- Não implementar extração do fluxo de áudio protegido do YouTube, contorno de DRM ou mecanismos de proteção/anúncios.
- Portanto, não apresentar a ação como se qualquer URL YouTube fosse baixável pelo Lyravoxen. A ação deve verificar a origem e explicar claramente quando o link não fornece um arquivo direto.
- Caminhos compatíveis para obter a cópia exata: URL direta de arquivo publicada para download pelo criador/fornecedor; arquivo fornecido pelo criador; ou arquivo MP3/WAV local que o usuário possua e esteja autorizado a usar. Associar essa cópia ao pedido original, preservando o YouTube videoId e os metadados da versão.
- Não substituir uma versão específica (ex.: meio tom abaixo ou dois tons abaixo) por outra gravação de mesmo título.

### Implementação necessária
- Rever a experiência do botão **Baixar offline**: iniciar tentativa de download direto apenas para fontes que realmente entreguem arquivo de áudio permitido; se a URL for página YouTube, não abrir imediatamente seletor como se o download estivesse acontecendo. Exibir estado/motivo e oferecer associação de cópia autorizada como alternativa explícita.
- Unificar o serviço de armazenamento entre Pedidos e Biblioteca Offline.
- Registrar por item: caminho local, hash, formato, tamanho, data de armazenamento e data de expiração.
- Aplicar retenção configurável 5/7/14/30 dias; executar limpeza automática na inicialização e periodicamente enquanto o app estiver aberto.
- A limpeza deve remover somente mídia expirada, não registros, letras, metadados, links, histórico ou pastas do usuário.
- Garantir atomicidade do download (arquivo temporário e promoção após validação), validação real MP3/WAV, deduplicação por hash e associação à gravação exata.
- Permitir que o usuário identifique claramente se a música está apenas online ou se a cópia offline está pronta.

### Estado
- [x] Usuário confirmou o fluxo pretendido e as opções de retenção 5, 7, 14 e 30 dias.
- [ ] Ajustar UI e lógica de Baixar offline nos Pedidos para distinguir link YouTube de URL direta de arquivo.
- [ ] Unificar cache temporário de Pedidos e Biblioteca Offline.
- [ ] Implementar/testar retenção e limpeza automática, preservando metadados.
- [ ] Validar reprodução offline da cópia exata com internet desligada.

## 27/11/2026 — Auditoria de continuidade antes da finalização consolidada

### Verificações já existentes no código
- A limpeza de cópias offline expiradas já está implementada em `MainWindow.xaml.cs`:
  - é executada durante `LoadLibrary()`;
  - timer de limpeza dispara a cada minuto enquanto o app está aberto;
  - remove referências expiradas da Biblioteca e dos Pedidos, preservando título, URL, letra e metadados;
  - só apaga os bytes quando nenhum item restante referencia o mesmo caminho;
  - persiste alterações em biblioteca e pedidos.
- `OfflineExpiryPolicy.CanDelete` e testes existentes cobrem preservação de arquivos ainda referenciados e remoção de arquivos sem referências.
- Portanto, retenção/limpeza não deve ser reescrita sem necessidade. A tarefa é validar cenários reais de prazo 5/7/14/30, reinício do app, arquivo compartilhado e falha de exclusão.
- O serviço central `OfflineMediaService` já aceita download HTTP(S) de MP3/WAV direto, com limite, validação de conteúdo, redirects limitados, proteção contra destinos privados, hash e deduplicação.
- A UI dos Pedidos ainda direciona links YouTube para seletor de arquivo local e apresenta a mensagem de que não extrai áudio. Essa é a razão concreta da experiência não corresponder ao pedido do usuário de baixar a partir do link YouTube.
- Os testes offline atuais verificam download direto MP3/WAV, importação local, recusa explícita de YouTube, SSRF, redirects, tamanho, HTML, deduplicação, política do navegador e expiração por referência.
- O teste de Worker já verifica envio com cabeçalho `CF-Connecting-IP`, persistência do IP, criação/listagem de bloqueio, bloqueio de novo pedido e desbloqueio.

### Limites operacionais
- O Worker gerado no código atual implementa `GET /bloqueios`, `POST /bloqueios` e registro `CF-Connecting-IP`; a tela do usuário recebeu 404 e IP ausente, evidência de Worker publicado antigo.
- Não há integração Cloudflare conectada para publicar diretamente o Worker nesta sessão. A atualização do Worker existente permanece dependente de ação no painel Cloudflare; preservar namespace KV `PEDIDOS` e secret `ADMIN_TOKEN`.
- Não implementar extração de áudio/streams protegidos do YouTube nem contorno de anúncios. A ação não pode declarar sucesso quando o link é somente uma página/vídeo.
- O navegador atual usa bloqueio por host e explicitamente não garante remover anúncios in-stream/first-party do YouTube. A auditoria de proteção deve manter compatibilidade do player e não prometer equivalência total ao Brave.

### Próxima execução consolidada
1. Priorizar a correção operacional do Worker e preparar instrução única de atualização, sem recriar recursos Cloudflare.
2. Revisar a UI de “Baixar offline” para não abrir seletor como se estivesse baixando do YouTube; manter tentativa de URL direta de áudio e alternativa explícita de associar arquivo autorizado à gravação exata.
3. Revisar o cache automático na Biblioteca e o vínculo com as faixas preparadas/projetadas; não baixar mídia de páginas YouTube por extração protegida.
4. Adicionar testes adicionais de retenção (5/7/14/30), limpeza após reinício, arquivo compartilhado entre pedido e biblioteca e ausência de perda de metadados.
5. Auditar proteção WebView2 e testes de regressão para navegação, pesquisa e reprodução.
6. Rodar workflow completo e gerar uma única compilação consolidada; pedir uma única rodada de testes manuais do usuário.

### Estado desta auditoria
- [x] Confirmada existência de limpeza automática a cada minuto e na carga da biblioteca.
- [x] Confirmada política de não excluir arquivos ainda referenciados.
- [x] Confirmados testes automatizados do Worker para IP/bloqueio/desbloqueio.
- [x] Confirmado que a UI atual não faz download de link YouTube; oferece importação local.
- [ ] Ampliar testes de retenção e integração de mídia.
- [ ] Atualizar Worker em produção no Cloudflare.
- [ ] Consolidar correções restantes e gerar build único.

## 27/11/2026 — Verificação do build #810 e testes automatizados

### Execução confirmada
- Workflow: [Windows build #810](https://github.com/jabesguitar/Lyravoxen/actions/runs/45931354035)
- Resultado geral: `completed successfully`.
- Branch: `feature/offline-library-on-redesign`.
- Commit compilado: `9531d4a6c65b89e5fdb3ddef4d9e50d665cf1ea7`.
- Job `cloud-worker-tests`: sucesso.
  - Teste do serviço de mídia offline: sucesso.
  - Cobertura da ajuda: sucesso.
  - Verificações estáticas C#: sucesso.
  - Testes do Cloudflare Worker: sucesso.
  - Testes Playwright do formulário público: sucesso.
  - Testes Playwright da página remota móvel: sucesso.
- Job `build`: sucesso.
  - Restore e publish Windows: sucesso.
  - Teste da linha do tempo: sucesso.
  - ZIP portátil, pasta Windows e instalador: publicados.

### Artefatos disponíveis do #810
- Instalador: `Lyravoxen-Installer-Windows-x64`, artifact ID `15168917805`, SHA-256 `2dd1fa63fa62cc8d9bafe8b4c061adf0a00ecac9d10bab50c72e37819554cc38`.
- Pasta Windows: `Lyravoxen-Windows-x64`, artifact ID `15168088378`, SHA-256 `19a63f08f8c40bd6a7a0c7613e77994e9ffffa012bc6c65ae051432a19132e5b`.
- ZIP portátil: `Lyravoxen-Windows-x64-portable`, artifact ID `15167933847`, SHA-256 `57949e6a49cad49bf204841daff8a9ebaecf695de71615b23ede8f7c38989773`.
- Artefatos expiram em 25/02/2027.

### Conclusão e limite da validação
- Os testes automatizados do código presente no commit #810 passaram.
- Isso não valida ainda o Worker que está efetivamente publicado no endereço Cloudflare do usuário. O endpoint fornecido não pôde ser inspecionado pelo navegador de pesquisa nesta sessão.
- A auditoria do código confirma que o Worker gerado contém rotas autenticadas `GET/POST /bloqueios` e coleta `CF-Connecting-IP`. A versão atualmente publicada pelo usuário já havia apresentado IP ausente/404, logo precisa de atualização manual.
- O próximo bloqueio operacional é publicar o Worker atualizado no Cloudflare existente, mantendo o KV `PEDIDOS` e o secret `ADMIN_TOKEN`. Não criar outro Worker nem apagar o KV.
- Após publicação, testar o formulário de pedido, recebimento do IP, bloqueio e desbloqueio com dois IPs de teste distintos; só então marcar esse fluxo como validado em produção.

### Próxima ação manual
- No Lyravoxen, abrir Pedidos → Pedidos pela internet → Gerar código do serviço (worker.js).
- No Cloudflare, abrir o Worker que atende `lyravoxen-pedidos.ferkt319.workers.dev`, editar o código, substituir pelo worker.js gerado no app e clicar Deploy.
- Preservar bindings e secrets existentes: `PEDIDOS` e `ADMIN_TOKEN`.



## 27/11/2026 — Retomada estrita e ajuste do fluxo YouTube em Pedidos

### Regra vigente
Trabalhar somente em IP/bloqueios, download/Biblioteca Offline e proteção de anúncios na aba Próxima Música. Não alterar o que já funciona, não fazer redesign e não tocar na branch `main`. Esta regra mais recente prevalece sobre pendências antigas de redesign registradas acima.

### Alteração aplicada
- Commit `78e88d6942a578ac4491b94b577fe9185c2b3211`, arquivo `src/Lyravoxen.Desktop/MainWindow.Requests.cs`.
- Para pedidos com URL do YouTube, o botão **Baixar offline** agora explica que o link não é arquivo MP3/WAV baixável diretamente e pergunta se o operador deseja associar um arquivo autorizado que já possua.
- Se responder Não, não abre seletor. Se responder Sim, mantém o fluxo existente de importação/associação ao pedido e Biblioteca.
- URLs não-YouTube continuam tentando download direto. Não houve extração de áudio nem alteração do player.

### Verificações
- Branch confirmada: `feature/offline-library-on-redesign`; comparação com `main`: 222 commits à frente, 0 atrás. Nenhum merge foi feito.
- Build #810 passou antes desta alteração; não conta como validação do commit novo.
- Push nesta branch executa `cloud-worker-tests`; o job Windows `build` só executa em `workflow_dispatch` ou na `main`. Workflow não foi alterado.

### Pendências / próxima ação
- [ ] Conferir CI acionado pelo commit `78e88d6`.
- [ ] Após CI verde, executar build Windows consolidado via workflow manual.
- [ ] Atualizar Worker existente no Cloudflare mantendo KV `PEDIDOS` e secret `ADMIN_TOKEN`; testar IP/bloqueio/desbloqueio em produção.
- [ ] Testar reprodução offline real da cópia autorizada exata.
- [ ] Manter explícito que anúncios first-party/in-stream do YouTube não podem ser garantidamente removidos sem comprometer o player.
- Continuar auditoria da Biblioteca e retenção sem reescrever a limpeza já existente.


## 27/11/2026 — Build consolidado #822 concluído; iniciar rodada única de testes

### Build e CI
- Workflow [Windows build #822](https://github.com/jabesguitar/Lyravoxen/actions/runs/45942283747) concluído com sucesso no commit `eeb1f78d433fe09d46a7448b91023ef3ef256c04`.
- `cloud-worker-tests`: todos os passos passaram, incluindo mídia offline, cobertura da Ajuda, C# estático, Worker, formulário público e página remota móvel.
- `build`: Restore, publish Windows x64, teste da linha do tempo, ZIP portátil, instalador Inno Setup e uploads passaram.
- Correção aplicada após log do usuário: `using System.IO;` nos arquivos `YoutubeAudioDownloadService.cs`, `PermanentLyricsArchive.cs` e `MainWindow.OfflineStorage.cs`.

### Artefatos disponíveis (expiração 25/02/2027)
- Instalador Windows x64 — artifact ID `15173087837`; SHA-256 `98203e478aed295ab6d7b5ed61da3b6462a0d2e20a7486536cde002a2ff03bad`.
- Pasta Windows x64 — artifact ID `15172753278`; SHA-256 `f1dbf9e007935adcdedfb3be252766572f865de75e4e07e57045afba59cd3c12`.
- ZIP portátil — artifact ID `15172354465`; SHA-256 `680ce96f6fd6322f62a574fb9fc832e81fd5946367f7b7291360d84a2e0a838e`.

### Instrução para a rodada manual consolidada
1. Abrir a execução #822 e, na seção Artifacts, baixar `Lyravoxen-Installer-Windows-x64`.
2. Extrair o ZIP baixado e executar `Lyravoxen-Setup-Windows-x64.exe`. Fechar o Lyravoxen antes de instalar. Não precisa baixar os três pacotes; o instalador é o recomendado.
3. Executar a lista abaixo sem apagar a biblioteca atual nem dados anteriores.

### Checklist de testes do usuário
- [ ] Abrir o aplicativo e confirmar que inicia normalmente, sem erro ou tela vazia.
- [ ] Configuração de armazenamento: abrir a opção de pasta da Biblioteca Offline; escolher/criar uma pasta dedicada; confirmar que o app cria `Musicas`, `Letras`, `Dados` e `Temporarios` dentro dela.
- [ ] Cadastro de letra: abrir uma música com letra e cues, salvar, fechar e reabrir; confirmar que letra e sincronização continuam registradas.
- [ ] Arquivo de áudio: associar/importar um MP3 ou WAV autorizado; confirmar que aparece na Biblioteca Offline e reproduz.
- [ ] Persistência: remover somente a cópia de áudio (não apagar a ficha/letra pelo app, se houver essa opção); baixar/importar novamente a mesma gravação; confirmar que a letra continua vinculada.
- [ ] Pedidos recebidos: abrir um pedido e clicar em **Baixar offline**; confirmar a resposta apresentada e que o arquivo fica na pasta configurada. Para link YouTube, anotar a mensagem/resultado exato; não considerar download concluído se não houver arquivo reproduzível.
- [ ] Preparar próxima música: selecionar a cópia offline vinculada ao pedido; desligar a internet; tocar a próxima e confirmar reprodução local da gravação exata.
- [ ] Retenção: conferir a validade selecionada e que a limpeza não apaga letras/metadados; não alterar a data do sistema para simular expiração.
- [ ] Próxima Música: navegar, pesquisar e reproduzir; confirmar que o player continua funcionando com proteção ligada.
- [ ] Proteção de anúncios: registrar se anúncios/trackers são bloqueados; anúncios in-stream do próprio YouTube podem continuar aparecendo e não devem ser considerados falha se o player permanecer funcional.
- [ ] Pedidos pela internet: verificar recebimento dos pedidos e se o IP aparece; conferir bloqueio/desbloqueio somente após atualização do Worker em produção.

### Limites e pendências
- O build #822 prova compilação e testes automatizados, não prova download real do YouTube, reprodução offline no PC nem publicação do Worker Cloudflare em produção.
- O Worker existente ainda precisa receber o código atualizado pelo usuário no painel Cloudflare, preservando binding KV `PEDIDOS` e secret `ADMIN_TOKEN`; não criar outro Worker nem apagar recursos.
- Não fazer merge na `main`. Branch de teste permanece `feature/offline-library-on-redesign`.
- Após o usuário executar os testes, registrar cada resultado (aprovado/falhou/não testado) e corrigir somente o que falhar, sem repetir o checklist inteiro desnecessariamente.


## 27/11/2026 — Melhorias de Biblioteca Offline e reprodução persistente

### Solicitações do usuário
- Destacar visualmente a opção selecionada nas listas de músicas utilizadas (Histórico de vídeos), pastas e músicas da Biblioteca.
- Fazer a reprodução offline continuar ao navegar entre abas, com controles de pausar/retomar, parar, volume e posição.
- Adicionar à Biblioteca Offline um campo para colar link, escolher pasta física de destino e baixar uma faixa individualmente.
- Usuário autorizou colocar as mudanças em prática e concluir a etapa para liberar tempo para outros projetos.

### Implementações enviadas à branch
- MainWindow.xaml: estilo global de ListBoxItem reforça seleção com fundo ciano/azul, borda e brilho; hover distinto. A alteração alcança listas do histórico e biblioteca.
- MainWindow.xaml.cs: handlers de Histórico e Biblioteca deixam de limpar SelectedItem imediatamente, mantendo a seleção visível após carregar/reproduzir.
- LocalAudioPlayer passou de UnloadedBehavior=Stop para Manual, evitando que a navegação de abas ordene explicitamente a parada do áudio.
- Barra global OfflinePlaybackBar adicionada no nível raiz da janela, com identificação da faixa, pausar/retomar, parar, volume e posição.
- PlayLocalAudio atualiza a barra, volume e posição; handlers controlam o MediaElement; timer atualiza o slider; encerramento oculta a barra.
- Biblioteca Offline recebeu campo de URL direta MP3/WAV, seletor de pasta física de destino e botão de download para a coleção selecionada.
- Download manual usa OfflineMediaService existente, que valida mídia direta e grava no destino; o item é registrado na coleção selecionada com retenção 5/7/14/30 dias e persistência na biblioteca.
- Links de página YouTube não são aceitos neste novo campo de download direto; mensagem orienta a importar uma cópia autorizada. Não há bypass de DRM, paywall ou anúncios.

### Commits
- 19536c982776a7c12fab7db6501ecfa8cd6ffd3c — destaque de seleção e barra global de controles no XAML.
- 5075494d10cc20cf2b80824e07aef783091419a6 — handlers de reprodução, pausa, parada, volume e posição.
- b87d62addaa7746017e74dcb6c99e44266d5cf21 — UI de download manual.
- 1e9e37813364f8750dc02d0b55533464b865cdb6 — lógica de download manual e escolha do destino.
- fd6c16f1215dfc49b05175a1c56cc0106e7d64f2 — manter item de histórico/biblioteca selecionado após ação.

### Estado de validação
- Alterações enviadas à branch feature/offline-library-on-redesign; nenhuma alteração na main.
- Ainda não há build Windows posterior a esses commits nem teste real de reprodução ao alternar abas, controles ou download manual.
- Precisa validar XML/XAML, compilação, referências dos handlers e os cenários de reprodução e download. Não declarar concluído até build verde.
- A barra de posição deve ser conferida em uso (sincronização do slider e seek); o destino físico externo à pasta padrão deve ser validado com retenção/limpeza.

### Próxima ação
- Rodar validações estáticas e workflow Windows build na branch. Corrigir qualquer falha de compilação. Depois entregar um único instalador atualizado e checklist curto focado apenas nas três mudanças desta etapa.


## Situação atual — 27/11/2026 (Build #855)

- Build #855 concluído com sucesso: https://github.com/jabesguitar/Lyravoxen/actions/runs/46018345034
- Instalador Windows x64 disponível no artefato `Lyravoxen-Installer-Windows-x64` (ID 15207121706). ZIP portátil: `Lyravoxen-Windows-x64-portable` (ID 15207491300). Artefatos expiram em 25/02/2027.
- Branch: `feature/offline-library-on-redesign`; `main` não foi alterada.
- Próxima etapa: instalar o artefato do build #855 e validar em execução real: (1) música offline continua ao trocar de abas; (2) pausar/retomar/parar/volume/posição; (3) seleção destacada no histórico e na Biblioteca; (4) link direto MP3/WAV, escolha de destino e registro na coleção; (5) retenção e preservação da letra/dados.
- Ainda pendente: publicação/validação do Worker Cloudflare em produção. Os testes automatizados do código passaram, mas produção não foi atualizada por esta execução.
- Não fazer merge em `main` sem autorização expressa.


## Atualização — 27/11/2026: lista da Biblioteca e janela de pedidos

- Corrigida a troca de pastas para limpar o filtro antigo antes de carregar as músicas da coleção selecionada.
- Comandos inferiores da coluna Músicas da coleção limitados em altura com rolagem própria para não ocultar a lista de músicas.
- Janela Pedidos recebidos redesenhada: janela maior, cabeçalho/contador, configurações recolhidas, cards por pedido com conjunto/cantor, título, link e botões de ação legíveis. Botão Copiar link removido dos cards; bloqueio de IP permanece secundário.
- Build #862: https://github.com/jabesguitar/Lyravoxen/actions/runs/46025648719 (em andamento no momento deste registro).
- Próxima etapa: aguardar #862. Se verde, baixar instalador e validar: trocar entre pastas com e sem filtro; conferir lista visível; abrir Pedidos recebidos e conferir cards, texto e botões. Não mexer na main.


## Atualização — 27/11/2026: redesign Controle pelo celular

- Janela Controle pelo celular redesenhada para combinar com Pedidos recebidos: fundo azul-escuro, cartões, QR destacado, endereço legível/copiar, PIN em destaque e botão Gerar novo PIN. Mantidos QR, endereços, PIN e instruções existentes.
- Commit: c4b7796e38dd502c4a276a603987dc0c331be18a.
- Build #866: https://github.com/jabesguitar/Lyravoxen/actions/runs/46029745807 (em andamento).
- Próxima ação: aguardar build. Se verde, baixar instalador único e validar visualmente as telas Biblioteca Offline, Pedidos recebidos e Controle pelo celular. Branch feature/offline-library-on-redesign; não alterar main.

- Observação operacional: o push de documentação cancelou a execução concorrente #866; acompanhar a execução mais recente disparada pelo commit final de documentação antes de liberar o instalador.


## Atualização — 27/11/2026: filtro conservador de endpoints de anúncios YouTube

- Implementada política de requisições que bloqueia caminhos conhecidos `/pagead/` e `/api/stats/ads` em `youtube.com` e subdomínios, além da lista de hosts já existente.
- Preservados API IFrame, páginas normais do YouTube, `googlevideo.com` e exceções de domínio permitidas pelo usuário.
- Testes adicionados para confirmar bloqueio desses endpoints e preservação dos recursos de reprodução.
- Commits: `c026684` (política), `b27d130` (integração WebView2), `c554d1c` (testes).
- Build #870 passou antes dessas alterações, mas não valida os commits novos. Acompanhar a execução disparada pelo commit mais recente.
- Próxima ação: confirmar workflow verde; instalar/abrir o app e testar vários vídeos na aba Próxima música, incluindo início, reprodução contínua, troca de vídeo e carregamento de letras. Registrar se anúncios pré-roll ainda aparecem ou se algum vídeo/player falha.
- Limite conhecido: não é bloqueio garantido de anúncios in-stream/servidos dinamicamente; nenhuma alteração no player principal foi feita.
- Branch `feature/offline-library-on-redesign`; `main` permanece intocada.


## Atualização — 27/11/2026: correção CS0103 BrowserAdBlocker

- Log recebido mostrou nove erros CS0103: `BrowserAdBlocker` não existia no contexto de `MainWindow.xaml.cs`.
- Causa: `BrowserAdBlocker.cs` estava com namespace/classe errados (conteúdo de `BrowserRequestPolicy`), removendo o serviço esperado.
- Serviço restaurado em `Lyravoxen.Services`, com integração ao novo filtro de endpoints YouTube preservada.
- Commit: `bfebc4b14ebba8deea3801cf63e7295d447b53d9`.
- Build #876: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034132906 (em andamento ao registrar).
- Próxima ação: aguardar #876 e, se falhar, abrir logs do job build e corrigir a próxima falha. Avisos CS8602/CS4014 permanecem não fatais e fora do escopo desta correção.
- Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: teste real confirmou anúncios ainda presentes

- Usuário testou a compilação e relatou dois anúncios já na primeira música reproduzida na aba Próxima música.
- Conclusão: filtro pontual por caminhos de anúncio não resolveu pré-roll/in-stream; funcionalidade ainda não atende ao objetivo.
- Build #878 passou: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034192649. Build verde não comprova bloqueio de anúncios.
- Pesquisa de alternativa: estudar integração do motor upstream `brave/adblock-rust` (MPL-2.0), que oferece filtro ABP, bloqueio de rede, cosmético e scriptlets. Não copiar o wrapper ZWebWrap (GPL-3.0-or-later) como um todo.
- Próxima ação: fazer protótipo isolado da integração Rust/C ABI + C# P/Invoke/WebView2; medir compatibilidade, build e impacto em CPUs antigas antes de conectar ao player. Criar testes com URLs/tipos de recurso e testes manuais com YouTube.
- Limite: nem motor ABP/uBO garante identificar anúncios inseridos no mesmo fluxo de mídia do vídeo.
- Nenhuma alteração adicional no código após o teste do usuário. Não mexer na main.


## Atualização — 27/11/2026: correção CS0117 WebSocket

- Build #886 falhou porque o enum WebView2 1.0.2903.40 não define `CoreWebView2WebResourceContext.WebSocket`.
- Removido esse case; os demais tipos de requisição permanecem e recursos sem mapeamento usam `other`.
- Commit: `db889fbb79c6e292a21b9505259e4f22f8256e76`.
- Acompanhar novo workflow. Próximo objetivo: validar compilação do Rust e .NET, DLL nativa incluída na publicação e testes; não considerar anúncios resolvidos antes de teste real.


## Atualização — 27/11/2026: teste visual falhou

- Duas capturas enviadas pelo usuário mostram anúncios em vídeo Pantene e Mercado Livre, além de anúncios patrocinados laterais na aba Próxima música.
- Conclusão: proteção ainda não atende ao requisito. Não solicitar novas provas.
- O motor ABP em implementação não basta por si só: falta validar carregamento nativo em runtime e avaliar filtros cosméticos/scriptlets para interface; anúncios in-stream são um problema separado e não há garantia de bloqueio por URL.
- Próxima ação: conferir build mais recente e a inicialização efetiva da DLL/listas; depois desenhar uma abordagem separada para elementos patrocinados da página e anúncios dentro do player. Testar antes de pedir novo teste ao usuário.
- Não apresentar a proteção como concluída nem entregar versão como solução. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: protótipo com extensão open source no WebView2

- Mudança de abordagem após evidência visual de anúncios: integrar extensão pronta, em vez de insistir apenas no motor próprio.
- Extensão escolhida: uBlock Origin Lite (Edge), release 2026.1124.1811, GPL-3.0, distribuída sem modificações.
- Workflow baixa a versão oficial, extrai a pasta com manifest.json, inclui no pacote Windows e obtém o LICENSE.
- Inicialização WebView2 corrigida para criar CoreWebView2Environment com AreBrowserExtensionsEnabled=true, perfil persistente LocalAppData/Lyravoxen/WebView2 e AddBrowserExtensionAsync.
- A revisão com essa integração ainda precisa de build; build #891 verde refere-se ao protótipo Rust anterior e não valida extensão.
- Próximo passo: validar compilação e bundle; depois confirmar em runtime que a extensão aparece em GetBrowserExtensionsAsync/IsEnabled e testar filtros de página. Atenção: API de extensão existe no WebView2, mas não há ainda confirmação de compatibilidade integral das APIs usadas pelo uBOL.
- Branch feature/offline-library-on-redesign; main intocada. Não solicitar ao usuário que prove novamente presença de anúncios.


## Atualização — 27/11/2026: teste real do uBlock Origin Lite não funcionou

- Usuário testou build #897 e a captura mostra anúncio em vídeo "Aproxime-se de Deus" (1 de 2), anúncio lateral e anúncio patrocinado; portanto resultado negativo.
- Build #897 compilou e empacotou, mas não comprova que a extensão foi ativada nem que suas regras foram aplicadas.
- Código atual chama AddBrowserExtensionAsync mas não confirma com GetBrowserExtensionsAsync, IsEnabled ou diagnóstico de regras. Status da extensão é sobrescrito depois pela mensagem "Player pronto". Painel "81.671 regras / 0 solicitações bloqueadas" mede apenas o bloqueador legado, não uBOL.
- Próxima ação: melhorar diagnóstico e instalação idempotente: consultar extensão já instalada, confirmar ID/nome/IsEnabled, evitar reinstalar, guardar versão/erros/WebView2 Runtime em log local e mostrar estado real no painel. Validar DNR separadamente antes de nova compilação para o usuário.
- Não pedir novas provas; usuário já mostrou anúncios em três capturas e quer avançar. Não declarar bloqueio resolvido.
- Manter este arquivo e MEMORIA_CONTINUA.md sempre atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: nova captura confirma anúncios ainda presentes

- Nova captura do usuário na aba Próxima música, busca "harpa crista 15": anúncio em vídeo Amazon Prime/Blade Runner 2099, marcado "Patrocinado · 2 de 2", duração 0:06 e reprodução em 0:03/0:06; anúncio patrocinado lateral também visível.
- Conclusão: uBlock Origin Lite integrado não resolveu o problema. Não solicitar novas provas.
- Próxima etapa antes de nova compilação: instrumentar GetBrowserExtensionsAsync, confirmar ID/nome/versão/IsEnabled; instalar apenas quando ausente; registrar versão WebView2, caminho e HRESULTs; separar estado real da extensão do contador legado; validar DNR com fixture controlada. Se DNR funcionar e anúncios continuarem, estudar outra solução open source compatível em vez de repetir a mesma abordagem.
- Não declarar proteção eficaz nem pedir novo teste até termos diagnóstico técnico. Build #897 verde apenas para compilação/empacotamento; teste real falhou.
- Manter este arquivo e MEMORIA_CONTINUA.md atualizados. Branch feature/offline-library-on-redesign; main intocada.
# ESTADO ATUAL — RETOMADA PRIORITÁRIA (27/11/2026)

> Leia esta seção antes de continuar. Resumo do estado real; histórico abaixo preservado.

## Decisão atual do usuário
A frente de bloqueio de anúncios do YouTube está **PAUSADA**. O usuário precisa avançar para outras funcionalidades e não quer mais consumir tempo com compilações sem evidência de eficácia. Não prometer remoção de anúncios do YouTube.

## Repositório
- https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/offline-library-on-redesign`
- `main` intacta.
- Build #901 passou, mas não valida eficácia de anúncios.

## Frente de anúncios — estado
- Tentativas feitas: bloqueador por domínios/listas, filtros de endpoints, protótipo Brave adblock-rust e extensão uBlock Origin Lite no WebView2.
- Testes do usuário confirmaram anúncios patrocinados em vídeo e na lateral; objetivo não alcançado.
- Não há garantia técnica de que uBlock Lite ou botão de controle remova anúncios in-stream/first-party do YouTube.
- Ideia sugerida pelo usuário: botão redondo uBlock abaixo do controle de tema na aba Próxima música.
- Um botão pode controlar habilitar/desabilitar uma extensão que esteja instalada no WebView2, mas isso não equivale a bloquear anúncios. **Não implementar como indicador de proteção eficaz.**
- Nenhum botão foi implementado nesta decisão.
- Preservar código experimental; não apagar ou reverter sem necessidade.
- Estado: PAUSADO até existir solução com evidência técnica suficiente.

## Outras implementações existentes
- Biblioteca Offline com pasta configurável e subpastas Musicas/Letras/Dados/Temporarios.
- Arquivo independente de letras/sincronizações e recuperação por ID/URL.
- Integração de armazenamento com Pedidos; importação MP3/WAV e fluxo para URL direta autorizada.
- Retenção configurável 5/7/14/30 dias.
- Barra global de reprodução offline e seleção visual em listas.
- Redesign de Pedidos recebidos e Controle pelo celular.
- Ajustes no painel Próxima música e lista da Biblioteca; alguns cenários ainda dependem de validação manual consolidada.

## Próxima ação
Perguntar/seguir a próxima funcionalidade do Lyravoxen que o usuário deseja priorizar. Não voltar à frente de anúncios por iniciativa própria. Manter `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` atualizados após mudanças significativas.

## Regras
- Não pedir provas já fornecidas.
- Distinguir implementado, compilado, testado e aprovado.
- Não entregar builds intermediários como se fossem finais.
- Não alterar `main` sem autorização.
- Preservar o histórico abaixo desta seção.

---
---

# Lyravoxen — Registro de retomada
**Atualizado em:** 26/11/2026  
**Branch:** `feature/offline-library-on-redesign`  
**Commit de referência:** `0f5b591aa417c408cc7ca55df43096ae26043130`

## Objetivo imediato
Consolidar as correções da aba **Próxima música**, o fluxo real de mídia offline e a documentação, antes de pedir uma única rodada de testes manuais ao usuário.

## Evidências recebidas do usuário
Foram recebidas duas capturas de tela em 26/11/2026.

### 1. Aba Próxima música
- O painel lateral esquerdo ainda apresenta barra de rolagem vertical.
- Os controles de preparar, confirmar/verificar, proteção, permitir, voltar/avançar, atualizar/copiar link e fontes continuam ocupando espaço vertical e parte das opções fica abaixo da área visível.
- Pedido do usuário: reorganizar os controles em layout compacto/minimalista, mantendo as ações necessárias visíveis sem rolar.
- Restrição: não reduzir a área útil do navegador/WebView2 nem prejudicar pesquisa, abas e reprodução.

### 2. Botão “Baixar offline” nos Pedidos
- A ação atual abre uma caixa de diálogo para escolher um arquivo MP3/WAV já existente.
- O usuário esperava que o botão baixasse a mídia da fonte autorizada e a salvasse automaticamente na Biblioteca Offline, sem abrir um seletor de arquivo para localizar algo.
- Correção de produto necessária: distinguir claramente **Baixar de URL direta autorizada** de **Importar arquivo MP3/WAV local**. A importação local deve continuar disponível como alternativa.
- Ao baixar de uma URL direta autorizada, salvar em armazenamento do Lyravoxen, validar tipo MIME/extensão/tamanho/timeout, calcular hash, evitar duplicatas e associar a cópia à identidade exata do pedido/gravação.
- Se o pedido contiver somente URL do YouTube, preservar URL/ID e explicar que o link por si só não fornece um arquivo offline autorizado. Não implementar extração de áudio, DRM bypass ou contorno de restrições da plataforma.
- Ao preparar/tocar novamente, priorizar a cópia local vinculada à versão exata e não procurar correspondência apenas pelo título.

## CI concluído — execução 45874275889
**Status:** sucesso em 26/11/2026.  
**Branch:** `feature/offline-library-on-redesign`  
**SHA:** `0f5b591aa417c408cc7ca55df43096ae26043130`

Jobs aprovados:
- `cloud-worker-tests`: sucesso.
  - Check Help coverage
  - Extract and test Cloudflare Worker
  - Install Playwright Chromium
  - Test mobile remote page
- `build`: sucesso.
  - Restore e Build .NET
  - Test cue timeline
  - Pacote portátil ZIP
  - Instalador Inno Setup
  - Upload dos artefatos

Artefatos gerados:
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15144741646`
- `Lyravoxen-Windows-x64-portable` — artifact ID `15144651792`
- `Lyravoxen-Windows-x64` — artifact ID `15143443015`

A execução comprova build e testes automatizados indicados acima. **Não comprova** inspeção visual em diferentes resoluções, reprodução real offline, nem download de áudio por URL.

## Decisões e restrições preservadas
- Não fazer merge na `main` sem aprovação explícita.
- Não pedir ao usuário para instalar builds intermediários.
- O usuário só fará uma rodada manual quando o conjunto estiver consolidado.
- Manter o app leve e preservar o redesign aprovado.
- Preservar histórico, letras, metadados, URLs e identidade exata das gravações.
- Manter importação manual MP3/WAV.
- Não prometer remoção de anúncios first-party/in-stream do YouTube.

## Checklist de trabalho
### A fazer
- [ ] Inspecionar e reorganizar o painel esquerdo de Próxima música para remover a necessidade de rolagem, sem clipping.
- [ ] Manter editor/prévia/navegador com áreas úteis preservadas.
- [ ] Implementar download de URL direta de áudio autorizada, separado da importação local.
- [ ] Validar MIME, extensão, tamanho, timeout, hash, deduplicação e mensagens de erro.
- [ ] Garantir que o arquivo baixado seja reproduzido offline pelo fluxo de preparar/tocar a próxima música.
- [ ] Implementar/validar expiração automática enquanto o app estiver aberto, apagando somente o arquivo e preservando ficha/letra/metadados.
- [ ] Revisar proteção do navegador e exceção “Permitir neste site”.
- [ ] Atualizar Ajuda e “Novidades desta versão”.
- [ ] Executar build, testes automatizados e verificações estáticas/visuais possíveis.
- [ ] Gerar uma única compilação consolidada para a rodada manual do usuário.

### Feito e confirmado
- [x] Capturas de tela analisadas e problemas reproduzidos visualmente no relato.
- [x] Run `45874275889` terminou com sucesso.
- [x] Artefatos Windows x64, portátil e instalador foram gerados.
- [x] Testes do Worker, página remota mobile e cobertura da Ajuda passaram no run citado.

### Testes manuais — somente após consolidação
- [ ] Próxima música: verificar que todos os controles necessários ficam visíveis sem rolagem.
- [ ] Próxima música: verificar pesquisa, abas e reprodução no navegador.
- [ ] Pedidos: testar URL direta autorizada e confirmar download/salvamento automático.
- [ ] Pedidos: testar URL apenas do YouTube e confirmar mensagem transparente sem falsa indicação de download.
- [ ] Pedidos: importar arquivo MP3/WAV local como alternativa.
- [ ] Preparar/tocar: desligar internet e confirmar reprodução da cópia local exata.
- [ ] Biblioteca Offline: conferir validade e preservação de letras/metadados após expiração.
- [ ] Proteção: alternar proteção e exceção de domínio sem quebrar sites necessários.

## Próxima ação
Continuar diretamente na branch `feature/offline-library-on-redesign`, inspecionando os XAML e serviços existentes antes de alterar. Não pedir nenhuma ação ao usuário agora. Atualizar este registro e `MEMORIA_CONTINUA.md` após mudanças significativas.


## Atualização após as capturas — 26/11/2026
- Alterado o painel esquerdo da aba Próxima música no commit 7580049ac07b6096e1b86fd602bb8716541df236.
- Removido o ScrollViewer que permitia rolagem vertical; os controles foram reorganizados em grade compacta, com botões de menor altura/padding e fontes menores. As ações de proteção, navegação, atualização, copiar link, fontes e abas foram mantidas.
- A coluna direita que contém o navegador/WebView2 foi preservada sem alteração intencional de largura/estrutura.
- Workflow acionado automaticamente pelo push: 45875746475 (status queued no último acompanhamento). Não instalar/testar até o CI terminar e até a rodada consolidada.
- A alteração visual ainda precisa passar por build e inspeção real; não declarar como validada visualmente antes disso.

## Registro documental
- Arquivo completo de retomada: este arquivo, mantido no repositório.
- Histórico cronológico: MEMORIA_CONTINUA.md atualizado no commit 8a115be77d78aab91945537d425a7b8c6bc65134.
- Cópia local para o usuário: RETOMADA_ATUAL_LYRAVOXEN.md.


## Pacote único de correções solicitado — 26/11/2026

O usuário pediu que as correções abaixo sejam tratadas como um único bloco integrado, sem entregas ou testes fragmentados. Nenhuma dessas tarefas deve ser considerada concluída apenas por estar planejada.

### A. Navegador com proteção contra anúncios e rastreadores
- O usuário já havia solicitado que o navegador interno se comporte de forma semelhante a um navegador com proteção, reduzindo anúncios intrusivos, pop-ups e rastreadores.
- A proteção atual baseada em listas/domínios e a exceção Permitir neste site foram relatadas como não funcionando corretamente; precisam ser investigadas, corrigidas e testadas.
- Melhorar bloqueio de anúncios e rastreadores de terceiros, pop-ups e redirecionamentos indesejados, mantendo exceções por site e controles claros de ligar/desligar proteção.
- Preservar compatibilidade com YouTube, pesquisa, login, abas, sites de letras, downloads autorizados e reprodução WebView2.
- Limite técnico a comunicar: não prometer bloqueio de anúncios first-party/in-stream servidos pelo próprio YouTube ou pela mesma origem do conteúdo. Não quebrar player ou APIs essenciais para tentar removê-los.
- Incluir explicação honesta na Ajuda sobre o que a proteção bloqueia, o que pode permanecer e como permitir um site.

### B. Painel da aba Próxima música
- Corrigir a rolagem vertical do painel lateral esquerdo, deixando os comandos principais acessíveis sem rolar.
- Usar botões minimalistas/compactos e reorganização em grade, sem cortar comandos.
- Preservar integralmente a área útil do navegador/WebView2, pesquisa, abas e reprodução.
- A primeira alteração visual foi enviada no commit 7580049ac07b6096e1b86fd602bb8716541df236; ainda depende do CI e inspeção visual real.

### C. Sistema único de Biblioteca Offline — Pedidos e Biblioteca
O usuário confirmou que o mesmo problema do botão Baixar offline dos Pedidos também ocorre na aba Biblioteca Offline: a ação abre seletor/pesquisador de arquivos ou pastas e não salva a mídia na Biblioteca como esperado. Corrigir ambos os pontos com um único serviço central.

**Pedidos**
- Baixar URL direta de arquivo de áudio autorizada e salvar automaticamente no armazenamento interno do Lyravoxen, sem pedir pasta de destino nem abrir seletor de arquivo de origem.
- Associar o arquivo ao pedido e à identidade exata da gravação/versão.
- Se a URL for apenas do YouTube, preservar URL/ID e informar que não há arquivo offline autorizado disponível; não extrair áudio nem contornar restrições da plataforma.

**Biblioteca Offline**
- A ação para adicionar/preparar mídia offline deve salvar a cópia no armazenamento interno do Lyravoxen e registrar o item na coleção/pasta selecionada.
- Não abrir seletor de pasta de destino no fluxo normal de download/salvamento.
- Manter ação separada Importar MP3/WAV para selecionar um arquivo já existente no computador; após selecionar, copiar para o armazenamento interno e criar/atualizar o registro da Biblioteca.

**Serviço comum e critérios técnicos**
- Um diretório interno padrão, criação automática de pastas, registro persistente, progresso/estado e mensagens claras.
- Validar protocolo, MIME, extensão, tamanho máximo e timeout para URL direta autorizada.
- Calcular hash e deduplicar sem confundir gravações ou tons diferentes; nunca casar somente pelo título.
- Unificar metadados e prazo de expiração (5, 7, 14 ou 30 dias), limpeza automática enquanto o app estiver aberto e após reinicialização.
- Expiração remove somente o arquivo local; preservar ficha, letra, histórico, metadados e link.
- Garantir que preparar/tocar use a cópia local exata, inclusive após reiniciar o app e sem internet.

### D. Documentação, testes e entrega
- Atualizar Ajuda e Novidades da versão para navegador/proteção, Pedidos, Biblioteca, importação, download e limites.
- Atualizar MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md cronologicamente.
- Rodar build e testes automatizados; fazer inspeção estática e visual possível; não afirmar teste manual que não ocorreu.
- Só depois entregar uma única compilação consolidada e um checklist de testes para o usuário.
- Não solicitar instalação de builds intermediários e não fazer merge na main sem aprovação explícita.

### Checklist integrado de aceitação
- [ ] Próxima música: comandos principais visíveis sem rolagem e sem clipping; navegador mantém tamanho útil.
- [ ] Navegador: proteção liga/desliga; bloqueio de terceiros/pop-ups funciona; Permitir neste site cria exceção efetiva; YouTube/pesquisa/login/abas/letras/reprodução continuam funcionais.
- [ ] Navegador: Ajuda explica limites de anúncios first-party/in-stream do YouTube.
- [ ] Pedidos: URL direta autorizada baixa e salva automaticamente na pasta interna.
- [ ] Pedidos: URL somente YouTube não é falsamente apresentada como arquivo baixado; URL/ID permanecem vinculados.
- [ ] Biblioteca: adicionar mídia registra e salva automaticamente na coleção selecionada, sem pedir pasta de destino.
- [ ] Biblioteca: importar MP3/WAV seleciona origem, copia para armazenamento interno e cadastra o item.
- [ ] Pedidos e Biblioteca usam o mesmo serviço, hash/deduplicação, metadados e validade.
- [ ] Reprodução da cópia correta funciona offline e após reiniciar o app.
- [ ] Expiração remove apenas mídia e preserva registros/letras/metadados.
- [ ] Ajuda, Novidades, testes CI e build consolidado aprovados.


## 26/11/2026 — Correção do erro de cobertura da Ajuda
- Erro reportado pelo usuário: `tests/help_coverage.py` falhou porque o botão `Permitir site` não era citado literalmente na Ajuda.
- Atualizado `MainWindow.Help.cs` para documentar o rótulo exato `Permitir site`, seu alias `Permitir neste site` e os passos para criar exceção persistente e recarregar a página.
- A validação local do conteúdo atual encontrou zero rótulos ausentes na comparação textual executada nesta sessão. O resultado oficial será o workflow do GitHub após o commit.
- Commit da correção: `4e70f3846631deac46ba686082e4f183516ccbbb`.
- O build completo ainda não foi declarado pronto. O próximo passo é conferir o workflow acionado por esse commit e corrigir qualquer falha antes de solicitar teste manual.

## Observação funcional importante sobre Biblioteca Offline
- Inspeção do código confirmou que `ImportAudio_Click` abre `OpenFileDialog` para escolher um arquivo-fonte MP3/WAV e depois copia o arquivo para `%LOCALAPPDATA%/Lyravoxen/Media`, cria `LibraryVideo` offline e chama `SaveLibrary`. Esse seletor é de origem do arquivo, não de destino. O fluxo de URL direta ainda não existe na Biblioteca; `AddCurrentVideoToFolder_Click` guarda apenas link/ID e letra, sem baixar mídia.
- Em Pedidos, `ImportOfflineForRequest` também abre seletor de arquivo-fonte, copia para a pasta interna e associa ao pedido; não é download da URL do pedido.
- Para atender ao pedido do usuário, o pacote deve tornar explícito o fluxo: URL direta autorizada = download automático; arquivo local = selecionar origem e copiar automaticamente para a biblioteca interna; link YouTube isolado = não oferecer falso download nem extrair áudio.


## Continuação executada — 26/11/2026

### Estado atual da implementação
- Branch preservada: `feature/offline-library-on-redesign`. A `main` não foi alterada.
- Criado o projeto compartilhado `src/Lyravoxen.Offline`, sem dependência de WPF, para permitir testes funcionais multiplataforma.
- Implementado `OfflineMediaService` para download de URLs diretas autorizadas e importação local MP3/WAV:
  - limite padrão de 50 MB, timeout de 45 segundos, cancelamento e remoção de arquivos temporários após falha;
  - validação HTTP/HTTPS, MIME quando informado, extensão e assinatura MP3/WAV;
  - validação DNS/IP público, bloqueio de redes privadas e redirecionamentos limitados; conexão usa o IP público validado para reduzir risco de DNS rebinding;
  - hash SHA-256 e deduplicação por conteúdo;
  - links do YouTube são recusados como fonte de arquivo de áudio.
- Aba Pedidos: URLs diretas de áudio são baixadas; links somente do YouTube explicam a limitação e oferecem seleção de arquivo autorizado local. A cópia é associada ao pedido e à Biblioteca.
- Biblioteca: aceita URL direta ou importação local. Adicionado editor de título, intérprete e letra na própria aba Biblioteca, sem depender da aba Cadastrar letras. A sincronização existente é preservada.
- Pastas distintas podem referenciar a mesma mídia deduplicada sem duplicar os bytes.
- Expiração: limpeza a cada minuto e na inicialização. O arquivo só é excluído quando não há outra referência ativa na Biblioteca ou em Pedidos; fichas, letras e metadados permanecem.
- Aba Próxima música: painel de comandos reorganizado em layout compacto, mantendo a coluna do navegador/WebView2.
- Proteção: política de bloqueio extraída para componente puro e testável. Os domínios protegidos do YouTube/Googlevideo permanecem permitidos; domínios de anúncios podem ser bloqueados e exceções do usuário são respeitadas.

### Testes automatizados adicionados
Projeto: `tests/Lyravoxen.OfflineTests`.
- Importação local WAV e MP3.
- Download direto WAV e MP3 com respostas HTTP controladas.
- Hash/deduplicação e preservação dos bytes.
- Recusa de YouTube como fonte de áudio.
- Bloqueio de DNS privado e redirecionamento para rede privada.
- Redirecionamento HTTPS permitido, limite de tamanho e recusa de HTML.
- Política do navegador: preservar YouTube/googlevideo, bloquear domínio de anúncio, respeitar exceções e evitar correspondência parcial.
- Expiração: preservar arquivo ainda referenciado por outra pasta ou pedido e permitir excluir quando não houver referências.

### Evidência de CI
- Run `45888141360`, commit `1c888e98`: job `cloud-worker-tests` concluído com sucesso. Serviço offline, cobertura da Ajuda, C# static checks, testes do Worker e página remota mobile aprovados. O teste offline nessa revisão cobria os fluxos de WAV, URL direta, redirecionamento, limite de tamanho e política do navegador; ainda não incluía os testes de expiração e MP3 acrescentados depois.
- Run `45887612874`, commit `5003f831`: jobs `cloud-worker-tests` e `build` concluídos com sucesso. A compilação Windows confirmou a integração inicial do serviço com Pedidos/Biblioteca e o timer de expiração, mas ocorreu antes do editor da Biblioteca e da compactação final da aba Próxima música. Não é a compilação final desta rodada.
- Run `45888415155`, commit `2b9f8418`: no último acompanhamento, o teste offline, cobertura da Ajuda, C# static checks e testes do Worker estavam aprovados; Playwright / teste mobile ainda estava em execução. Esse run contém os testes adicionais de MP3 e política de expiração. Aguardar conclusão antes de liberar build.

### Limitações que ainda impedem declarar pronto
- Os testes de mídia usam arquivos sintéticos e handlers HTTP controlados; ainda não comprovam reprodução real de MP3/WAV pelo MediaElement do Windows nem download contra diferentes servidores externos.
- A política do bloqueador está testada, mas ainda falta teste de integração com WebView2 real confirmando que a pesquisa, login e reprodução do YouTube permanecem funcionais e que a exceção “Permitir site” funciona em navegação real.
- A nova disposição da aba Próxima música foi validada por XAML/build, mas ainda requer inspeção visual em uma janela real e em diferentes resoluções.
- A execução Windows `45887612874` é evidência de build intermediário, não da versão final com o editor e o layout compactado.
- O workflow contém cron diário `17 10 * * *`, mas GitHub Actions executa `schedule` somente a partir da branch padrão. Como não foi autorizado merge na `main`, a rotina diária ainda não está ativa para esta branch. Os testes continuam sendo executados a cada push e podem ser acionados manualmente pela interface do GitHub.

### Próximas ações
1. Aguardar o término do run `45888415155` e conferir os logs completos dos 21 testes funcionais.
2. Fazer uma compilação Windows consolidada com todas as alterações atuais; corrigir qualquer falha de build e repetir.
3. Atualizar este registro com o SHA final, os jobs e os artefatos reais.
4. Só então preparar a única compilação para a rodada de testes do usuário, com checklist específico de navegação real, reprodução offline, expiração e editor da Biblioteca.
5. Não fazer merge na `main` sem aprovação explícita.


## Resultado da compilação consolidada — 26/11/2026

<badge color="success">CI e build Windows aprovados</badge>

- Workflow: [45889091270](https://github.com/jabesguitar/Lyravoxen/actions/runs/45889091270)
- SHA validado: `76e1f018a9e84c65505de05064eb50534ae0cd86`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - 21 verificações do serviço offline e políticas de navegador/expiração.
  - Cobertura da Ajuda: sucesso.
  - C# static checks: sucesso.
  - Cloudflare Worker tests: sucesso.
  - Playwright Chromium / mobile remote page: sucesso.
- Job `build`: sucesso.
  - Geração de ícone e splash compacta: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.

### Artefatos desta compilação
- `Lyravoxen-Windows-x64` — artifact ID `15150797165` — 76,260,202 bytes.
- `Lyravoxen-Windows-x64-portable` — artifact ID `15150578815` — 76,294,856 bytes.
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15150673234` — 53,834,443 bytes.
- Os três artefatos constavam como disponíveis e não expirados no momento da consulta.

### Correção realizada durante a compilação
- A primeira tentativa completa falhou por uma referência ambígua a `HorizontalAlignment.Right` no editor da Biblioteca.
- Corrigido para `System.Windows.HorizontalAlignment.Right`.
- A compilação seguinte no SHA acima passou por completo.

### Situação para a rodada única do usuário
- A compilação Windows consolidada foi gerada e está disponível nos artefatos do workflow.
- Ainda não há comprovação manual em um PC com WebView2 real de anúncios, pesquisa/login/reprodução do YouTube; a política de bloqueio foi testada isoladamente.
- A reprodução real de MP3/WAV offline e o comportamento visual do editor/layout em diferentes resoluções também dependem da validação manual no computador anfitrião.
- Não fazer merge na `main` sem aprovação explícita.
- Rotina diária: cron está no workflow da branch, mas GitHub Actions só dispara `schedule` na branch padrão. Como a `main` permanece intacta, os testes diários ainda não estão ativos; o CI roda a cada push e pode ser iniciado manualmente pela interface do GitHub.

### Próxima ação
Entregar ao usuário esta única compilação consolidada e o checklist manual final. Se os testes manuais forem aprovados, registrar a aprovação antes de considerar merge na `main`.


## Revisão corretiva — Pedidos, Biblioteca Offline e anúncios — 26/11/2026

### Solicitações do usuário
- A aba Próxima música ainda mostra anúncios no início do vídeo.
- Pedidos e Biblioteca Offline não estavam concluindo o fluxo esperado para links do YouTube; o usuário relatou dificuldade em baixar, salvar em pasta e renomear/organizar músicas.
- Exibir IP/endereço de origem de quem usa o formulário público, com bloqueio e desbloqueio para reduzir spam/sabotagem.
- Fazer uma única revisão ampla e uma única rodada manual, sem builds vazios intermediários.

### Limites técnicos e de plataforma
- Não implementar extração de áudio do YouTube nem contorno de anúncios/restrições. O player incorporado pode exibir anúncios servidos pela própria origem do YouTube; o bloqueador de domínios de terceiros não garante removê-los.
- Para offline, são suportados: arquivo MP3/WAV local autorizado ou URL HTTPS direta que entregue o arquivo de áudio. URL de página do YouTube não é URL direta de áudio.
- MAC não é disponibilizado ao servidor quando alguém acessa um site pela internet; o Worker pode registrar o IP público fornecido pelo Cloudflare. Não exibir campo MAC fictício.
- O código do Worker foi atualizado na branch, mas o serviço em produção `lyravoxen-pedidos.ferkt319.workers.dev` não foi implantado por esta sessão: não há conexão autorizada com a conta Cloudflare. Para ativar IP/rate-limit na URL pública, é necessária uma implantação única do novo código pelo painel Cloudflare. Pedidos antigos, criados antes do Worker novo, podem não ter IP.

### Implementações desta rodada
- Worker Cloudflare:
  - captura e armazena IP público `CF-Connecting-IP` junto com texto e horário do pedido;
  - bloqueio/desbloqueio autenticado por IP via `/bloqueios`;
  - limite básico de 5 envios por IP por janela de 10 minutos, além da fila global de até 150 pedidos;
  - aviso no formulário sobre registro do IP público e horário para prevenção de abuso, esclarecendo que MAC não é coletado;
  - documentação orienta a atualizar o Worker existente sem recriar KV ou trocar `ADMIN_TOKEN`.
  - KV é eventualmente consistente; o rate-limit no Worker é proteção básica. Para ataques concorrentes/coordenados, complementar com regra Rate Limiting no Cloudflare.
- App Pedidos:
  - sincroniza a lista de bloqueios remotos quando abre a janela;
  - exibe IP público por pedido quando o Worker atualizado o fornece;
  - oferece Bloquear este IP / Desbloquear este IP e Atualizar bloqueios da internet;
  - se IP vier vazio, avisa que o Worker público pode estar desatualizado;
  - normaliza e valida endereços IP ao cadastrar bloqueios.
- Biblioteca:
  - importar URL direta que falhe agora oferece selecionar arquivo MP3/WAV local;
  - colar URL do YouTube apresenta explicação e abre diretamente o seletor de arquivo autorizado;
  - botão de importação continua aceitando múltiplos MP3/WAV;
  - seleção de destino ao salvar pedido offline; não fixa tudo numa pasta genérica;
  - novos comandos Mover para outra pasta e Remover desta pasta (o segundo preserva o arquivo de áudio);
  - seletor permite criar nova pasta;
  - busca inclui título, intérprete e compositor;
  - renomear pasta valida nomes duplicados;
  - adicionar vídeo atual à pasta usa identidade exata (ID do vídeo ou caminho da mídia offline), preservando metadados;
  - SaveLibrary agora retorna sucesso/falha; operações críticas não exibem sucesso falso quando a persistência falha.
- Ajuda atualizada para os novos botões e comportamento.

### Validação final
- Workflow: [45894030900](https://github.com/jabesguitar/Lyravoxen/actions/runs/45894030900)
- SHA: `4f39f92562b6eb470b16be1d3513e9d1ecbe8543`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - Serviço offline: 21 verificações aprovadas (MP3/WAV, URL direta, deduplicação, SSRF, redirecionamentos, limite de tamanho, política de anúncios e expiração compartilhada).
  - Worker: 44 testes aprovados, incluindo bloqueio/desbloqueio por IP e rate-limit.
  - Ajuda: cobertura aprovada.
  - C# static checks: aprovados.
  - Formulário público em Chromium: 25 testes aprovados.
  - Página mobile em Chromium: 112 testes aprovados.
- Job `build`: sucesso.
  - Ícone e splash: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.
- Artefatos gerados:
  - `Lyravoxen-Windows-x64`: ID `15153435863`, 76,266,769 bytes.
  - `Lyravoxen-Windows-x64-portable`: ID `15153276186`, 76,302,238 bytes.
  - `Lyravoxen-Installer-Windows-x64`: ID `15153231348`, 53,845,674 bytes.
  - Expiração prevista dos artefatos: 24/02/2027.
- `main` continua no SHA `2051135a6e4915c13dda5730fa0248ed7dbcfe2f`; não foi alterada nem recebeu merge.

### Limitações ainda abertas
- Anúncios in-stream/first-party do YouTube continuam fora do alcance garantido do bloqueador; não prometer reprodução YouTube sem anúncios.
- O Worker em produção precisa ser atualizado manualmente uma única vez para IP e bloqueios remotos aparecerem nos pedidos futuros.
- Testes automatizados de mídia usam fixtures sintéticas e servidor HTTP controlado; reprodução real via WebView2/MediaElement e navegação real no PC anfitrião ainda exigem validação do usuário.
- O pacote está pronto para uma única rodada manual no PC anfitrião; não pedir testes de builds intermediários.

### Próxima ação
1. Usuário instala a versão consolidada.
2. Uma única implantação do Worker atualizado no Cloudflare, mantendo namespace KV e segredo existentes.
3. Uma única rodada manual com MP3/WAV real, salvar/mover/renomear, pedido público com IP e navegação YouTube.
4. Registrar os resultados antes de qualquer merge na `main`.

## 27/11/2026 — Esclarecimento do requisito de mídia offline do YouTube

### Solicitação e justificativa do usuário
- O usuário esclareceu que insiste no YouTube porque muitas gravações necessárias não existem em outras fontes, especialmente versões específicas de playback.
- Exemplos citados: mesma música em meio tom abaixo, dois tons abaixo e outras tonalidades/arranjos preparados por terceiros.
- Para o evento, não basta encontrar outra gravação com o mesmo título: precisa ser exatamente a versão selecionada, preservando tom, arranjo e identidade do vídeo.
- Objetivo operacional: ter previamente uma cópia local utilizável quando faltar energia ou internet, sem comprometer a continuidade do evento.
- Restrição de custo reafirmada: solução gratuita, sem APIs ou assinaturas pagas adicionais.

### Decisão de produto / interpretação
- Preservar o vínculo exato entre item de repertório e gravação: YouTube videoId + URL original + metadados/descrição da versão (ex.: -1 semitom, -2 tons, playback).
- Não substituir automaticamente uma gravação por outra que tenha o mesmo título.
- A interface deve distinguir claramente: disponível online, arquivo offline pronto, fonte não baixável diretamente e requer arquivo autorizado.
- O requisito do usuário é continuidade offline da versão exata, não apenas cache de letras ou link.

### Limite e alternativas técnicas
- Sites de terceiros que aceitam URL do YouTube normalmente extraem ou convertem o fluxo de mídia; o fato de existirem não significa que o Lyravoxen possa reproduzir essa técnica ou que ela seja estável/segura/permitida.
- Não implementar extração de streams protegidos, DRM bypass, nem contorno de anúncios/restrições do YouTube.
- YouTube Premium/offline mantém a mídia no ambiente oficial do YouTube e não disponibiliza um MP3/WAV comum para o Lyravoxen acessar como arquivo local.
- Caminhos gratuitos viáveis para manter a gravação exata: arquivo fornecido pelo próprio criador/intérprete/autor do playback; link direto de download disponibilizado oficialmente; arquivo MP3/WAV que o usuário já possua e tenha direito de usar; ou gravação/produção própria autorizada.
- O fluxo do Lyravoxen deve permitir anexar/importar essa cópia ao item já cadastrado no YouTube, preservando o videoId como referência da versão e o hash do arquivo como identidade da cópia local.
- Se não houver arquivo autorizado, manter o link exato para reprodução online pelo player oficial e informar que ainda não há cópia offline; não declarar “Baixado” quando só foi salvo o link.

### Pendência
- Avaliar UX para associar um arquivo offline ao item do YouTube sem perder título, intérprete, autor, tom e videoId; permitir que o operador escolha explicitamente qual gravação/arquivo corresponde à versão selecionada.
- Testar reprodução offline real dessa cópia local, com internet desligada, antes de declarar o fluxo aprovado.

## 27/11/2026 — Confirmação do fluxo desejado para “Baixar offline” e retenção

### Requisito confirmado pelo usuário
- Na janela **Pedidos**, ao receber um pedido com link do YouTube, deve existir a ação **Baixar offline** no próprio pedido, sem exigir que o operador procure manualmente um arquivo no computador.
- O usuário espera que o download seja iniciado a partir do link recebido e que o arquivo fique guardado localmente para uso no evento, evitando depender de internet/energia.
- O mesmo princípio de armazenamento temporário deve atender à Biblioteca Offline.
- O usuário quer escolher o prazo de retenção dentre as opções já planejadas: **5, 7, 14 ou 30 dias**.
- Ao vencer o prazo, apagar somente o arquivo de mídia local para evitar acúmulo e peso excessivo no computador; preservar pedido, título, link, letra, metadados e histórico.
- A seleção do prazo deve ser clara no fluxo de download/armazenamento; o vencimento precisa ser visível e a limpeza automática deve ser confiável.
- O usuário reforçou que a experiência desejada é pelo link do pedido, sem seletor de arquivos como caminho principal.

### Limite técnico e comportamento honesto
- Um link de página/vídeo do YouTube não é uma URL direta de arquivo MP3/WAV. O serviço de mídia atual rejeita explicitamente hosts YouTube.
- Não implementar extração do fluxo de áudio protegido do YouTube, contorno de DRM ou mecanismos de proteção/anúncios.
- Portanto, não apresentar a ação como se qualquer URL YouTube fosse baixável pelo Lyravoxen. A ação deve verificar a origem e explicar claramente quando o link não fornece um arquivo direto.
- Caminhos compatíveis para obter a cópia exata: URL direta de arquivo publicada para download pelo criador/fornecedor; arquivo fornecido pelo criador; ou arquivo MP3/WAV local que o usuário possua e esteja autorizado a usar. Associar essa cópia ao pedido original, preservando o YouTube videoId e os metadados da versão.
- Não substituir uma versão específica (ex.: meio tom abaixo ou dois tons abaixo) por outra gravação de mesmo título.

### Implementação necessária
- Rever a experiência do botão **Baixar offline**: iniciar tentativa de download direto apenas para fontes que realmente entreguem arquivo de áudio permitido; se a URL for página YouTube, não abrir imediatamente seletor como se o download estivesse acontecendo. Exibir estado/motivo e oferecer associação de cópia autorizada como alternativa explícita.
- Unificar o serviço de armazenamento entre Pedidos e Biblioteca Offline.
- Registrar por item: caminho local, hash, formato, tamanho, data de armazenamento e data de expiração.
- Aplicar retenção configurável 5/7/14/30 dias; executar limpeza automática na inicialização e periodicamente enquanto o app estiver aberto.
- A limpeza deve remover somente mídia expirada, não registros, letras, metadados, links, histórico ou pastas do usuário.
- Garantir atomicidade do download (arquivo temporário e promoção após validação), validação real MP3/WAV, deduplicação por hash e associação à gravação exata.
- Permitir que o usuário identifique claramente se a música está apenas online ou se a cópia offline está pronta.

### Estado
- [x] Usuário confirmou o fluxo pretendido e as opções de retenção 5, 7, 14 e 30 dias.
- [ ] Ajustar UI e lógica de Baixar offline nos Pedidos para distinguir link YouTube de URL direta de arquivo.
- [ ] Unificar cache temporário de Pedidos e Biblioteca Offline.
- [ ] Implementar/testar retenção e limpeza automática, preservando metadados.
- [ ] Validar reprodução offline da cópia exata com internet desligada.

## 27/11/2026 — Auditoria de continuidade antes da finalização consolidada

### Verificações já existentes no código
- A limpeza de cópias offline expiradas já está implementada em `MainWindow.xaml.cs`:
  - é executada durante `LoadLibrary()`;
  - timer de limpeza dispara a cada minuto enquanto o app está aberto;
  - remove referências expiradas da Biblioteca e dos Pedidos, preservando título, URL, letra e metadados;
  - só apaga os bytes quando nenhum item restante referencia o mesmo caminho;
  - persiste alterações em biblioteca e pedidos.
- `OfflineExpiryPolicy.CanDelete` e testes existentes cobrem preservação de arquivos ainda referenciados e remoção de arquivos sem referências.
- Portanto, retenção/limpeza não deve ser reescrita sem necessidade. A tarefa é validar cenários reais de prazo 5/7/14/30, reinício do app, arquivo compartilhado e falha de exclusão.
- O serviço central `OfflineMediaService` já aceita download HTTP(S) de MP3/WAV direto, com limite, validação de conteúdo, redirects limitados, proteção contra destinos privados, hash e deduplicação.
- A UI dos Pedidos ainda direciona links YouTube para seletor de arquivo local e apresenta a mensagem de que não extrai áudio. Essa é a razão concreta da experiência não corresponder ao pedido do usuário de baixar a partir do link YouTube.
- Os testes offline atuais verificam download direto MP3/WAV, importação local, recusa explícita de YouTube, SSRF, redirects, tamanho, HTML, deduplicação, política do navegador e expiração por referência.
- O teste de Worker já verifica envio com cabeçalho `CF-Connecting-IP`, persistência do IP, criação/listagem de bloqueio, bloqueio de novo pedido e desbloqueio.

### Limites operacionais
- O Worker gerado no código atual implementa `GET /bloqueios`, `POST /bloqueios` e registro `CF-Connecting-IP`; a tela do usuário recebeu 404 e IP ausente, evidência de Worker publicado antigo.
- Não há integração Cloudflare conectada para publicar diretamente o Worker nesta sessão. A atualização do Worker existente permanece dependente de ação no painel Cloudflare; preservar namespace KV `PEDIDOS` e secret `ADMIN_TOKEN`.
- Não implementar extração de áudio/streams protegidos do YouTube nem contorno de anúncios. A ação não pode declarar sucesso quando o link é somente uma página/vídeo.
- O navegador atual usa bloqueio por host e explicitamente não garante remover anúncios in-stream/first-party do YouTube. A auditoria de proteção deve manter compatibilidade do player e não prometer equivalência total ao Brave.

### Próxima execução consolidada
1. Priorizar a correção operacional do Worker e preparar instrução única de atualização, sem recriar recursos Cloudflare.
2. Revisar a UI de “Baixar offline” para não abrir seletor como se estivesse baixando do YouTube; manter tentativa de URL direta de áudio e alternativa explícita de associar arquivo autorizado à gravação exata.
3. Revisar o cache automático na Biblioteca e o vínculo com as faixas preparadas/projetadas; não baixar mídia de páginas YouTube por extração protegida.
4. Adicionar testes adicionais de retenção (5/7/14/30), limpeza após reinício, arquivo compartilhado entre pedido e biblioteca e ausência de perda de metadados.
5. Auditar proteção WebView2 e testes de regressão para navegação, pesquisa e reprodução.
6. Rodar workflow completo e gerar uma única compilação consolidada; pedir uma única rodada de testes manuais do usuário.

### Estado desta auditoria
- [x] Confirmada existência de limpeza automática a cada minuto e na carga da biblioteca.
- [x] Confirmada política de não excluir arquivos ainda referenciados.
- [x] Confirmados testes automatizados do Worker para IP/bloqueio/desbloqueio.
- [x] Confirmado que a UI atual não faz download de link YouTube; oferece importação local.
- [ ] Ampliar testes de retenção e integração de mídia.
- [ ] Atualizar Worker em produção no Cloudflare.
- [ ] Consolidar correções restantes e gerar build único.

## 27/11/2026 — Verificação do build #810 e testes automatizados

### Execução confirmada
- Workflow: [Windows build #810](https://github.com/jabesguitar/Lyravoxen/actions/runs/45931354035)
- Resultado geral: `completed successfully`.
- Branch: `feature/offline-library-on-redesign`.
- Commit compilado: `9531d4a6c65b89e5fdb3ddef4d9e50d665cf1ea7`.
- Job `cloud-worker-tests`: sucesso.
  - Teste do serviço de mídia offline: sucesso.
  - Cobertura da ajuda: sucesso.
  - Verificações estáticas C#: sucesso.
  - Testes do Cloudflare Worker: sucesso.
  - Testes Playwright do formulário público: sucesso.
  - Testes Playwright da página remota móvel: sucesso.
- Job `build`: sucesso.
  - Restore e publish Windows: sucesso.
  - Teste da linha do tempo: sucesso.
  - ZIP portátil, pasta Windows e instalador: publicados.

### Artefatos disponíveis do #810
- Instalador: `Lyravoxen-Installer-Windows-x64`, artifact ID `15168917805`, SHA-256 `2dd1fa63fa62cc8d9bafe8b4c061adf0a00ecac9d10bab50c72e37819554cc38`.
- Pasta Windows: `Lyravoxen-Windows-x64`, artifact ID `15168088378`, SHA-256 `19a63f08f8c40bd6a7a0c7613e77994e9ffffa012bc6c65ae051432a19132e5b`.
- ZIP portátil: `Lyravoxen-Windows-x64-portable`, artifact ID `15167933847`, SHA-256 `57949e6a49cad49bf204841daff8a9ebaecf695de71615b23ede8f7c38989773`.
- Artefatos expiram em 25/02/2027.

### Conclusão e limite da validação
- Os testes automatizados do código presente no commit #810 passaram.
- Isso não valida ainda o Worker que está efetivamente publicado no endereço Cloudflare do usuário. O endpoint fornecido não pôde ser inspecionado pelo navegador de pesquisa nesta sessão.
- A auditoria do código confirma que o Worker gerado contém rotas autenticadas `GET/POST /bloqueios` e coleta `CF-Connecting-IP`. A versão atualmente publicada pelo usuário já havia apresentado IP ausente/404, logo precisa de atualização manual.
- O próximo bloqueio operacional é publicar o Worker atualizado no Cloudflare existente, mantendo o KV `PEDIDOS` e o secret `ADMIN_TOKEN`. Não criar outro Worker nem apagar o KV.
- Após publicação, testar o formulário de pedido, recebimento do IP, bloqueio e desbloqueio com dois IPs de teste distintos; só então marcar esse fluxo como validado em produção.

### Próxima ação manual
- No Lyravoxen, abrir Pedidos → Pedidos pela internet → Gerar código do serviço (worker.js).
- No Cloudflare, abrir o Worker que atende `lyravoxen-pedidos.ferkt319.workers.dev`, editar o código, substituir pelo worker.js gerado no app e clicar Deploy.
- Preservar bindings e secrets existentes: `PEDIDOS` e `ADMIN_TOKEN`.



## 27/11/2026 — Retomada estrita e ajuste do fluxo YouTube em Pedidos

### Regra vigente
Trabalhar somente em IP/bloqueios, download/Biblioteca Offline e proteção de anúncios na aba Próxima Música. Não alterar o que já funciona, não fazer redesign e não tocar na branch `main`. Esta regra mais recente prevalece sobre pendências antigas de redesign registradas acima.

### Alteração aplicada
- Commit `78e88d6942a578ac4491b94b577fe9185c2b3211`, arquivo `src/Lyravoxen.Desktop/MainWindow.Requests.cs`.
- Para pedidos com URL do YouTube, o botão **Baixar offline** agora explica que o link não é arquivo MP3/WAV baixável diretamente e pergunta se o operador deseja associar um arquivo autorizado que já possua.
- Se responder Não, não abre seletor. Se responder Sim, mantém o fluxo existente de importação/associação ao pedido e Biblioteca.
- URLs não-YouTube continuam tentando download direto. Não houve extração de áudio nem alteração do player.

### Verificações
- Branch confirmada: `feature/offline-library-on-redesign`; comparação com `main`: 222 commits à frente, 0 atrás. Nenhum merge foi feito.
- Build #810 passou antes desta alteração; não conta como validação do commit novo.
- Push nesta branch executa `cloud-worker-tests`; o job Windows `build` só executa em `workflow_dispatch` ou na `main`. Workflow não foi alterado.

### Pendências / próxima ação
- [ ] Conferir CI acionado pelo commit `78e88d6`.
- [ ] Após CI verde, executar build Windows consolidado via workflow manual.
- [ ] Atualizar Worker existente no Cloudflare mantendo KV `PEDIDOS` e secret `ADMIN_TOKEN`; testar IP/bloqueio/desbloqueio em produção.
- [ ] Testar reprodução offline real da cópia autorizada exata.
- [ ] Manter explícito que anúncios first-party/in-stream do YouTube não podem ser garantidamente removidos sem comprometer o player.
- Continuar auditoria da Biblioteca e retenção sem reescrever a limpeza já existente.


## 27/11/2026 — Build consolidado #822 concluído; iniciar rodada única de testes

### Build e CI
- Workflow [Windows build #822](https://github.com/jabesguitar/Lyravoxen/actions/runs/45942283747) concluído com sucesso no commit `eeb1f78d433fe09d46a7448b91023ef3ef256c04`.
- `cloud-worker-tests`: todos os passos passaram, incluindo mídia offline, cobertura da Ajuda, C# estático, Worker, formulário público e página remota móvel.
- `build`: Restore, publish Windows x64, teste da linha do tempo, ZIP portátil, instalador Inno Setup e uploads passaram.
- Correção aplicada após log do usuário: `using System.IO;` nos arquivos `YoutubeAudioDownloadService.cs`, `PermanentLyricsArchive.cs` e `MainWindow.OfflineStorage.cs`.

### Artefatos disponíveis (expiração 25/02/2027)
- Instalador Windows x64 — artifact ID `15173087837`; SHA-256 `98203e478aed295ab6d7b5ed61da3b6462a0d2e20a7486536cde002a2ff03bad`.
- Pasta Windows x64 — artifact ID `15172753278`; SHA-256 `f1dbf9e007935adcdedfb3be252766572f865de75e4e07e57045afba59cd3c12`.
- ZIP portátil — artifact ID `15172354465`; SHA-256 `680ce96f6fd6322f62a574fb9fc832e81fd5946367f7b7291360d84a2e0a838e`.

### Instrução para a rodada manual consolidada
1. Abrir a execução #822 e, na seção Artifacts, baixar `Lyravoxen-Installer-Windows-x64`.
2. Extrair o ZIP baixado e executar `Lyravoxen-Setup-Windows-x64.exe`. Fechar o Lyravoxen antes de instalar. Não precisa baixar os três pacotes; o instalador é o recomendado.
3. Executar a lista abaixo sem apagar a biblioteca atual nem dados anteriores.

### Checklist de testes do usuário
- [ ] Abrir o aplicativo e confirmar que inicia normalmente, sem erro ou tela vazia.
- [ ] Configuração de armazenamento: abrir a opção de pasta da Biblioteca Offline; escolher/criar uma pasta dedicada; confirmar que o app cria `Musicas`, `Letras`, `Dados` e `Temporarios` dentro dela.
- [ ] Cadastro de letra: abrir uma música com letra e cues, salvar, fechar e reabrir; confirmar que letra e sincronização continuam registradas.
- [ ] Arquivo de áudio: associar/importar um MP3 ou WAV autorizado; confirmar que aparece na Biblioteca Offline e reproduz.
- [ ] Persistência: remover somente a cópia de áudio (não apagar a ficha/letra pelo app, se houver essa opção); baixar/importar novamente a mesma gravação; confirmar que a letra continua vinculada.
- [ ] Pedidos recebidos: abrir um pedido e clicar em **Baixar offline**; confirmar a resposta apresentada e que o arquivo fica na pasta configurada. Para link YouTube, anotar a mensagem/resultado exato; não considerar download concluído se não houver arquivo reproduzível.
- [ ] Preparar próxima música: selecionar a cópia offline vinculada ao pedido; desligar a internet; tocar a próxima e confirmar reprodução local da gravação exata.
- [ ] Retenção: conferir a validade selecionada e que a limpeza não apaga letras/metadados; não alterar a data do sistema para simular expiração.
- [ ] Próxima Música: navegar, pesquisar e reproduzir; confirmar que o player continua funcionando com proteção ligada.
- [ ] Proteção de anúncios: registrar se anúncios/trackers são bloqueados; anúncios in-stream do próprio YouTube podem continuar aparecendo e não devem ser considerados falha se o player permanecer funcional.
- [ ] Pedidos pela internet: verificar recebimento dos pedidos e se o IP aparece; conferir bloqueio/desbloqueio somente após atualização do Worker em produção.

### Limites e pendências
- O build #822 prova compilação e testes automatizados, não prova download real do YouTube, reprodução offline no PC nem publicação do Worker Cloudflare em produção.
- O Worker existente ainda precisa receber o código atualizado pelo usuário no painel Cloudflare, preservando binding KV `PEDIDOS` e secret `ADMIN_TOKEN`; não criar outro Worker nem apagar recursos.
- Não fazer merge na `main`. Branch de teste permanece `feature/offline-library-on-redesign`.
- Após o usuário executar os testes, registrar cada resultado (aprovado/falhou/não testado) e corrigir somente o que falhar, sem repetir o checklist inteiro desnecessariamente.


## 27/11/2026 — Melhorias de Biblioteca Offline e reprodução persistente

### Solicitações do usuário
- Destacar visualmente a opção selecionada nas listas de músicas utilizadas (Histórico de vídeos), pastas e músicas da Biblioteca.
- Fazer a reprodução offline continuar ao navegar entre abas, com controles de pausar/retomar, parar, volume e posição.
- Adicionar à Biblioteca Offline um campo para colar link, escolher pasta física de destino e baixar uma faixa individualmente.
- Usuário autorizou colocar as mudanças em prática e concluir a etapa para liberar tempo para outros projetos.

### Implementações enviadas à branch
- MainWindow.xaml: estilo global de ListBoxItem reforça seleção com fundo ciano/azul, borda e brilho; hover distinto. A alteração alcança listas do histórico e biblioteca.
- MainWindow.xaml.cs: handlers de Histórico e Biblioteca deixam de limpar SelectedItem imediatamente, mantendo a seleção visível após carregar/reproduzir.
- LocalAudioPlayer passou de UnloadedBehavior=Stop para Manual, evitando que a navegação de abas ordene explicitamente a parada do áudio.
- Barra global OfflinePlaybackBar adicionada no nível raiz da janela, com identificação da faixa, pausar/retomar, parar, volume e posição.
- PlayLocalAudio atualiza a barra, volume e posição; handlers controlam o MediaElement; timer atualiza o slider; encerramento oculta a barra.
- Biblioteca Offline recebeu campo de URL direta MP3/WAV, seletor de pasta física de destino e botão de download para a coleção selecionada.
- Download manual usa OfflineMediaService existente, que valida mídia direta e grava no destino; o item é registrado na coleção selecionada com retenção 5/7/14/30 dias e persistência na biblioteca.
- Links de página YouTube não são aceitos neste novo campo de download direto; mensagem orienta a importar uma cópia autorizada. Não há bypass de DRM, paywall ou anúncios.

### Commits
- 19536c982776a7c12fab7db6501ecfa8cd6ffd3c — destaque de seleção e barra global de controles no XAML.
- 5075494d10cc20cf2b80824e07aef783091419a6 — handlers de reprodução, pausa, parada, volume e posição.
- b87d62addaa7746017e74dcb6c99e44266d5cf21 — UI de download manual.
- 1e9e37813364f8750dc02d0b55533464b865cdb6 — lógica de download manual e escolha do destino.
- fd6c16f1215dfc49b05175a1c56cc0106e7d64f2 — manter item de histórico/biblioteca selecionado após ação.

### Estado de validação
- Alterações enviadas à branch feature/offline-library-on-redesign; nenhuma alteração na main.
- Ainda não há build Windows posterior a esses commits nem teste real de reprodução ao alternar abas, controles ou download manual.
- Precisa validar XML/XAML, compilação, referências dos handlers e os cenários de reprodução e download. Não declarar concluído até build verde.
- A barra de posição deve ser conferida em uso (sincronização do slider e seek); o destino físico externo à pasta padrão deve ser validado com retenção/limpeza.

### Próxima ação
- Rodar validações estáticas e workflow Windows build na branch. Corrigir qualquer falha de compilação. Depois entregar um único instalador atualizado e checklist curto focado apenas nas três mudanças desta etapa.


## Situação atual — 27/11/2026 (Build #855)

- Build #855 concluído com sucesso: https://github.com/jabesguitar/Lyravoxen/actions/runs/46018345034
- Instalador Windows x64 disponível no artefato `Lyravoxen-Installer-Windows-x64` (ID 15207121706). ZIP portátil: `Lyravoxen-Windows-x64-portable` (ID 15207491300). Artefatos expiram em 25/02/2027.
- Branch: `feature/offline-library-on-redesign`; `main` não foi alterada.
- Próxima etapa: instalar o artefato do build #855 e validar em execução real: (1) música offline continua ao trocar de abas; (2) pausar/retomar/parar/volume/posição; (3) seleção destacada no histórico e na Biblioteca; (4) link direto MP3/WAV, escolha de destino e registro na coleção; (5) retenção e preservação da letra/dados.
- Ainda pendente: publicação/validação do Worker Cloudflare em produção. Os testes automatizados do código passaram, mas produção não foi atualizada por esta execução.
- Não fazer merge em `main` sem autorização expressa.


## Atualização — 27/11/2026: lista da Biblioteca e janela de pedidos

- Corrigida a troca de pastas para limpar o filtro antigo antes de carregar as músicas da coleção selecionada.
- Comandos inferiores da coluna Músicas da coleção limitados em altura com rolagem própria para não ocultar a lista de músicas.
- Janela Pedidos recebidos redesenhada: janela maior, cabeçalho/contador, configurações recolhidas, cards por pedido com conjunto/cantor, título, link e botões de ação legíveis. Botão Copiar link removido dos cards; bloqueio de IP permanece secundário.
- Build #862: https://github.com/jabesguitar/Lyravoxen/actions/runs/46025648719 (em andamento no momento deste registro).
- Próxima etapa: aguardar #862. Se verde, baixar instalador e validar: trocar entre pastas com e sem filtro; conferir lista visível; abrir Pedidos recebidos e conferir cards, texto e botões. Não mexer na main.


## Atualização — 27/11/2026: redesign Controle pelo celular

- Janela Controle pelo celular redesenhada para combinar com Pedidos recebidos: fundo azul-escuro, cartões, QR destacado, endereço legível/copiar, PIN em destaque e botão Gerar novo PIN. Mantidos QR, endereços, PIN e instruções existentes.
- Commit: c4b7796e38dd502c4a276a603987dc0c331be18a.
- Build #866: https://github.com/jabesguitar/Lyravoxen/actions/runs/46029745807 (em andamento).
- Próxima ação: aguardar build. Se verde, baixar instalador único e validar visualmente as telas Biblioteca Offline, Pedidos recebidos e Controle pelo celular. Branch feature/offline-library-on-redesign; não alterar main.

- Observação operacional: o push de documentação cancelou a execução concorrente #866; acompanhar a execução mais recente disparada pelo commit final de documentação antes de liberar o instalador.


## Atualização — 27/11/2026: filtro conservador de endpoints de anúncios YouTube

- Implementada política de requisições que bloqueia caminhos conhecidos `/pagead/` e `/api/stats/ads` em `youtube.com` e subdomínios, além da lista de hosts já existente.
- Preservados API IFrame, páginas normais do YouTube, `googlevideo.com` e exceções de domínio permitidas pelo usuário.
- Testes adicionados para confirmar bloqueio desses endpoints e preservação dos recursos de reprodução.
- Commits: `c026684` (política), `b27d130` (integração WebView2), `c554d1c` (testes).
- Build #870 passou antes dessas alterações, mas não valida os commits novos. Acompanhar a execução disparada pelo commit mais recente.
- Próxima ação: confirmar workflow verde; instalar/abrir o app e testar vários vídeos na aba Próxima música, incluindo início, reprodução contínua, troca de vídeo e carregamento de letras. Registrar se anúncios pré-roll ainda aparecem ou se algum vídeo/player falha.
- Limite conhecido: não é bloqueio garantido de anúncios in-stream/servidos dinamicamente; nenhuma alteração no player principal foi feita.
- Branch `feature/offline-library-on-redesign`; `main` permanece intocada.


## Atualização — 27/11/2026: correção CS0103 BrowserAdBlocker

- Log recebido mostrou nove erros CS0103: `BrowserAdBlocker` não existia no contexto de `MainWindow.xaml.cs`.
- Causa: `BrowserAdBlocker.cs` estava com namespace/classe errados (conteúdo de `BrowserRequestPolicy`), removendo o serviço esperado.
- Serviço restaurado em `Lyravoxen.Services`, com integração ao novo filtro de endpoints YouTube preservada.
- Commit: `bfebc4b14ebba8deea3801cf63e7295d447b53d9`.
- Build #876: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034132906 (em andamento ao registrar).
- Próxima ação: aguardar #876 e, se falhar, abrir logs do job build e corrigir a próxima falha. Avisos CS8602/CS4014 permanecem não fatais e fora do escopo desta correção.
- Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: teste real confirmou anúncios ainda presentes

- Usuário testou a compilação e relatou dois anúncios já na primeira música reproduzida na aba Próxima música.
- Conclusão: filtro pontual por caminhos de anúncio não resolveu pré-roll/in-stream; funcionalidade ainda não atende ao objetivo.
- Build #878 passou: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034192649. Build verde não comprova bloqueio de anúncios.
- Pesquisa de alternativa: estudar integração do motor upstream `brave/adblock-rust` (MPL-2.0), que oferece filtro ABP, bloqueio de rede, cosmético e scriptlets. Não copiar o wrapper ZWebWrap (GPL-3.0-or-later) como um todo.
- Próxima ação: fazer protótipo isolado da integração Rust/C ABI + C# P/Invoke/WebView2; medir compatibilidade, build e impacto em CPUs antigas antes de conectar ao player. Criar testes com URLs/tipos de recurso e testes manuais com YouTube.
- Limite: nem motor ABP/uBO garante identificar anúncios inseridos no mesmo fluxo de mídia do vídeo.
- Nenhuma alteração adicional no código após o teste do usuário. Não mexer na main.


## Atualização — 27/11/2026: correção CS0117 WebSocket

- Build #886 falhou porque o enum WebView2 1.0.2903.40 não define `CoreWebView2WebResourceContext.WebSocket`.
- Removido esse case; os demais tipos de requisição permanecem e recursos sem mapeamento usam `other`.
- Commit: `db889fbb79c6e292a21b9505259e4f22f8256e76`.
- Acompanhar novo workflow. Próximo objetivo: validar compilação do Rust e .NET, DLL nativa incluída na publicação e testes; não considerar anúncios resolvidos antes de teste real.


## Atualização — 27/11/2026: teste visual falhou

- Duas capturas enviadas pelo usuário mostram anúncios em vídeo Pantene e Mercado Livre, além de anúncios patrocinados laterais na aba Próxima música.
- Conclusão: proteção ainda não atende ao requisito. Não solicitar novas provas.
- O motor ABP em implementação não basta por si só: falta validar carregamento nativo em runtime e avaliar filtros cosméticos/scriptlets para interface; anúncios in-stream são um problema separado e não há garantia de bloqueio por URL.
- Próxima ação: conferir build mais recente e a inicialização efetiva da DLL/listas; depois desenhar uma abordagem separada para elementos patrocinados da página e anúncios dentro do player. Testar antes de pedir novo teste ao usuário.
- Não apresentar a proteção como concluída nem entregar versão como solução. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: protótipo com extensão open source no WebView2

- Mudança de abordagem após evidência visual de anúncios: integrar extensão pronta, em vez de insistir apenas no motor próprio.
- Extensão escolhida: uBlock Origin Lite (Edge), release 2026.1124.1811, GPL-3.0, distribuída sem modificações.
- Workflow baixa a versão oficial, extrai a pasta com manifest.json, inclui no pacote Windows e obtém o LICENSE.
- Inicialização WebView2 corrigida para criar CoreWebView2Environment com AreBrowserExtensionsEnabled=true, perfil persistente LocalAppData/Lyravoxen/WebView2 e AddBrowserExtensionAsync.
- A revisão com essa integração ainda precisa de build; build #891 verde refere-se ao protótipo Rust anterior e não valida extensão.
- Próximo passo: validar compilação e bundle; depois confirmar em runtime que a extensão aparece em GetBrowserExtensionsAsync/IsEnabled e testar filtros de página. Atenção: API de extensão existe no WebView2, mas não há ainda confirmação de compatibilidade integral das APIs usadas pelo uBOL.
- Branch feature/offline-library-on-redesign; main intocada. Não solicitar ao usuário que prove novamente presença de anúncios.


## Atualização — 27/11/2026: teste real do uBlock Origin Lite não funcionou

- Usuário testou build #897 e a captura mostra anúncio em vídeo "Aproxime-se de Deus" (1 de 2), anúncio lateral e anúncio patrocinado; portanto resultado negativo.
- Build #897 compilou e empacotou, mas não comprova que a extensão foi ativada nem que suas regras foram aplicadas.
- Código atual chama AddBrowserExtensionAsync mas não confirma com GetBrowserExtensionsAsync, IsEnabled ou diagnóstico de regras. Status da extensão é sobrescrito depois pela mensagem "Player pronto". Painel "81.671 regras / 0 solicitações bloqueadas" mede apenas o bloqueador legado, não uBOL.
- Próxima ação: melhorar diagnóstico e instalação idempotente: consultar extensão já instalada, confirmar ID/nome/IsEnabled, evitar reinstalar, guardar versão/erros/WebView2 Runtime em log local e mostrar estado real no painel. Validar DNR separadamente antes de nova compilação para o usuário.
- Não pedir novas provas; usuário já mostrou anúncios em três capturas e quer avançar. Não declarar bloqueio resolvido.
- Manter este arquivo e MEMORIA_CONTINUA.md sempre atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: nova captura confirma anúncios ainda presentes

- Nova captura do usuário na aba Próxima música, busca "harpa crista 15": anúncio em vídeo Amazon Prime/Blade Runner 2099, marcado "Patrocinado · 2 de 2", duração 0:06 e reprodução em 0:03/0:06; anúncio patrocinado lateral também visível.
- Conclusão: uBlock Origin Lite integrado não resolveu o problema. Não solicitar novas provas.
- Próxima etapa antes de nova compilação: instrumentar GetBrowserExtensionsAsync, confirmar ID/nome/versão/IsEnabled; instalar apenas quando ausente; registrar versão WebView2, caminho e HRESULTs; separar estado real da extensão do contador legado; validar DNR com fixture controlada. Se DNR funcionar e anúncios continuarem, estudar outra solução open source compatível em vez de repetir a mesma abordagem.
- Não declarar proteção eficaz nem pedir novo teste até termos diagnóstico técnico. Build #897 verde apenas para compilação/empacotamento; teste real falhou.
- Manter este arquivo e MEMORIA_CONTINUA.md atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Requisito atual prioritário — sequência de letra (27/11/2026)

O usuário quer DUAS opções:

- **Automática (preferida):** colar a letra original sem reorganizar; o sistema reconhece no áudio a ordem real das frases e as repetições do coro, mesmo quando o coro aparece uma única vez no texto do site.
- **Manual (alternativa):** editor visual de blocos selecionáveis, onde o usuário marca trechos e monta a ordem real; pode repetir um bloco sem duplicar o texto-fonte; salva sequência vinculada à música para reutilização.

Regras:
- Preservar letra original, blocos-fonte, sequência de ocorrências e tempos como dados distintos.
- Não exigir que o usuário rotule estrofe/coro.
- Sequência manual precisa persistir, ser recuperável e editável.
- O matcher atual `LiveLyricsMatcher` é sequencial/monotônico e não resolve repetições fora de ordem; não anunciar automático como pronto sem desenvolver/testar.
- Atualizar a aba Ajuda junto com os recursos, incluindo uso, atalhos e recuperação.
- Próximo passo: modelar persistência de blocos e ocorrências; implementar/testar organizador manual persistente primeiro; depois desenvolver alinhamento automático com repetição.
- Não entregar somente marcação linear por espaço como solução final.
- Frente de anúncios continua pausada; não misturar com esta etapa.
- Branch feature/offline-library-on-redesign; main intocada.
# ESTADO ATUAL — RETOMADA PRIORITÁRIA (27/11/2026)

> Leia esta seção antes de continuar. Resumo do estado real; histórico abaixo preservado.

## Decisão atual do usuário
A frente de bloqueio de anúncios do YouTube está **PAUSADA**. O usuário precisa avançar para outras funcionalidades e não quer mais consumir tempo com compilações sem evidência de eficácia. Não prometer remoção de anúncios do YouTube.

## Repositório
- https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/offline-library-on-redesign`
- `main` intacta.
- Build #901 passou, mas não valida eficácia de anúncios.

## Frente de anúncios — estado
- Tentativas feitas: bloqueador por domínios/listas, filtros de endpoints, protótipo Brave adblock-rust e extensão uBlock Origin Lite no WebView2.
- Testes do usuário confirmaram anúncios patrocinados em vídeo e na lateral; objetivo não alcançado.
- Não há garantia técnica de que uBlock Lite ou botão de controle remova anúncios in-stream/first-party do YouTube.
- Ideia sugerida pelo usuário: botão redondo uBlock abaixo do controle de tema na aba Próxima música.
- Um botão pode controlar habilitar/desabilitar uma extensão que esteja instalada no WebView2, mas isso não equivale a bloquear anúncios. **Não implementar como indicador de proteção eficaz.**
- Nenhum botão foi implementado nesta decisão.
- Preservar código experimental; não apagar ou reverter sem necessidade.
- Estado: PAUSADO até existir solução com evidência técnica suficiente.

## Outras implementações existentes
- Biblioteca Offline com pasta configurável e subpastas Musicas/Letras/Dados/Temporarios.
- Arquivo independente de letras/sincronizações e recuperação por ID/URL.
- Integração de armazenamento com Pedidos; importação MP3/WAV e fluxo para URL direta autorizada.
- Retenção configurável 5/7/14/30 dias.
- Barra global de reprodução offline e seleção visual em listas.
- Redesign de Pedidos recebidos e Controle pelo celular.
- Ajustes no painel Próxima música e lista da Biblioteca; alguns cenários ainda dependem de validação manual consolidada.

## Próxima ação
Perguntar/seguir a próxima funcionalidade do Lyravoxen que o usuário deseja priorizar. Não voltar à frente de anúncios por iniciativa própria. Manter `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` atualizados após mudanças significativas.

## Regras
- Não pedir provas já fornecidas.
- Distinguir implementado, compilado, testado e aprovado.
- Não entregar builds intermediários como se fossem finais.
- Não alterar `main` sem autorização.
- Preservar o histórico abaixo desta seção.

---
---

# Lyravoxen — Registro de retomada
**Atualizado em:** 26/11/2026  
**Branch:** `feature/offline-library-on-redesign`  
**Commit de referência:** `0f5b591aa417c408cc7ca55df43096ae26043130`

## Objetivo imediato
Consolidar as correções da aba **Próxima música**, o fluxo real de mídia offline e a documentação, antes de pedir uma única rodada de testes manuais ao usuário.

## Evidências recebidas do usuário
Foram recebidas duas capturas de tela em 26/11/2026.

### 1. Aba Próxima música
- O painel lateral esquerdo ainda apresenta barra de rolagem vertical.
- Os controles de preparar, confirmar/verificar, proteção, permitir, voltar/avançar, atualizar/copiar link e fontes continuam ocupando espaço vertical e parte das opções fica abaixo da área visível.
- Pedido do usuário: reorganizar os controles em layout compacto/minimalista, mantendo as ações necessárias visíveis sem rolar.
- Restrição: não reduzir a área útil do navegador/WebView2 nem prejudicar pesquisa, abas e reprodução.

### 2. Botão “Baixar offline” nos Pedidos
- A ação atual abre uma caixa de diálogo para escolher um arquivo MP3/WAV já existente.
- O usuário esperava que o botão baixasse a mídia da fonte autorizada e a salvasse automaticamente na Biblioteca Offline, sem abrir um seletor de arquivo para localizar algo.
- Correção de produto necessária: distinguir claramente **Baixar de URL direta autorizada** de **Importar arquivo MP3/WAV local**. A importação local deve continuar disponível como alternativa.
- Ao baixar de uma URL direta autorizada, salvar em armazenamento do Lyravoxen, validar tipo MIME/extensão/tamanho/timeout, calcular hash, evitar duplicatas e associar a cópia à identidade exata do pedido/gravação.
- Se o pedido contiver somente URL do YouTube, preservar URL/ID e explicar que o link por si só não fornece um arquivo offline autorizado. Não implementar extração de áudio, DRM bypass ou contorno de restrições da plataforma.
- Ao preparar/tocar novamente, priorizar a cópia local vinculada à versão exata e não procurar correspondência apenas pelo título.

## CI concluído — execução 45874275889
**Status:** sucesso em 26/11/2026.  
**Branch:** `feature/offline-library-on-redesign`  
**SHA:** `0f5b591aa417c408cc7ca55df43096ae26043130`

Jobs aprovados:
- `cloud-worker-tests`: sucesso.
  - Check Help coverage
  - Extract and test Cloudflare Worker
  - Install Playwright Chromium
  - Test mobile remote page
- `build`: sucesso.
  - Restore e Build .NET
  - Test cue timeline
  - Pacote portátil ZIP
  - Instalador Inno Setup
  - Upload dos artefatos

Artefatos gerados:
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15144741646`
- `Lyravoxen-Windows-x64-portable` — artifact ID `15144651792`
- `Lyravoxen-Windows-x64` — artifact ID `15143443015`

A execução comprova build e testes automatizados indicados acima. **Não comprova** inspeção visual em diferentes resoluções, reprodução real offline, nem download de áudio por URL.

## Decisões e restrições preservadas
- Não fazer merge na `main` sem aprovação explícita.
- Não pedir ao usuário para instalar builds intermediários.
- O usuário só fará uma rodada manual quando o conjunto estiver consolidado.
- Manter o app leve e preservar o redesign aprovado.
- Preservar histórico, letras, metadados, URLs e identidade exata das gravações.
- Manter importação manual MP3/WAV.
- Não prometer remoção de anúncios first-party/in-stream do YouTube.

## Checklist de trabalho
### A fazer
- [ ] Inspecionar e reorganizar o painel esquerdo de Próxima música para remover a necessidade de rolagem, sem clipping.
- [ ] Manter editor/prévia/navegador com áreas úteis preservadas.
- [ ] Implementar download de URL direta de áudio autorizada, separado da importação local.
- [ ] Validar MIME, extensão, tamanho, timeout, hash, deduplicação e mensagens de erro.
- [ ] Garantir que o arquivo baixado seja reproduzido offline pelo fluxo de preparar/tocar a próxima música.
- [ ] Implementar/validar expiração automática enquanto o app estiver aberto, apagando somente o arquivo e preservando ficha/letra/metadados.
- [ ] Revisar proteção do navegador e exceção “Permitir neste site”.
- [ ] Atualizar Ajuda e “Novidades desta versão”.
- [ ] Executar build, testes automatizados e verificações estáticas/visuais possíveis.
- [ ] Gerar uma única compilação consolidada para a rodada manual do usuário.

### Feito e confirmado
- [x] Capturas de tela analisadas e problemas reproduzidos visualmente no relato.
- [x] Run `45874275889` terminou com sucesso.
- [x] Artefatos Windows x64, portátil e instalador foram gerados.
- [x] Testes do Worker, página remota mobile e cobertura da Ajuda passaram no run citado.

### Testes manuais — somente após consolidação
- [ ] Próxima música: verificar que todos os controles necessários ficam visíveis sem rolagem.
- [ ] Próxima música: verificar pesquisa, abas e reprodução no navegador.
- [ ] Pedidos: testar URL direta autorizada e confirmar download/salvamento automático.
- [ ] Pedidos: testar URL apenas do YouTube e confirmar mensagem transparente sem falsa indicação de download.
- [ ] Pedidos: importar arquivo MP3/WAV local como alternativa.
- [ ] Preparar/tocar: desligar internet e confirmar reprodução da cópia local exata.
- [ ] Biblioteca Offline: conferir validade e preservação de letras/metadados após expiração.
- [ ] Proteção: alternar proteção e exceção de domínio sem quebrar sites necessários.

## Próxima ação
Continuar diretamente na branch `feature/offline-library-on-redesign`, inspecionando os XAML e serviços existentes antes de alterar. Não pedir nenhuma ação ao usuário agora. Atualizar este registro e `MEMORIA_CONTINUA.md` após mudanças significativas.


## Atualização após as capturas — 26/11/2026
- Alterado o painel esquerdo da aba Próxima música no commit 7580049ac07b6096e1b86fd602bb8716541df236.
- Removido o ScrollViewer que permitia rolagem vertical; os controles foram reorganizados em grade compacta, com botões de menor altura/padding e fontes menores. As ações de proteção, navegação, atualização, copiar link, fontes e abas foram mantidas.
- A coluna direita que contém o navegador/WebView2 foi preservada sem alteração intencional de largura/estrutura.
- Workflow acionado automaticamente pelo push: 45875746475 (status queued no último acompanhamento). Não instalar/testar até o CI terminar e até a rodada consolidada.
- A alteração visual ainda precisa passar por build e inspeção real; não declarar como validada visualmente antes disso.

## Registro documental
- Arquivo completo de retomada: este arquivo, mantido no repositório.
- Histórico cronológico: MEMORIA_CONTINUA.md atualizado no commit 8a115be77d78aab91945537d425a7b8c6bc65134.
- Cópia local para o usuário: RETOMADA_ATUAL_LYRAVOXEN.md.


## Pacote único de correções solicitado — 26/11/2026

O usuário pediu que as correções abaixo sejam tratadas como um único bloco integrado, sem entregas ou testes fragmentados. Nenhuma dessas tarefas deve ser considerada concluída apenas por estar planejada.

### A. Navegador com proteção contra anúncios e rastreadores
- O usuário já havia solicitado que o navegador interno se comporte de forma semelhante a um navegador com proteção, reduzindo anúncios intrusivos, pop-ups e rastreadores.
- A proteção atual baseada em listas/domínios e a exceção Permitir neste site foram relatadas como não funcionando corretamente; precisam ser investigadas, corrigidas e testadas.
- Melhorar bloqueio de anúncios e rastreadores de terceiros, pop-ups e redirecionamentos indesejados, mantendo exceções por site e controles claros de ligar/desligar proteção.
- Preservar compatibilidade com YouTube, pesquisa, login, abas, sites de letras, downloads autorizados e reprodução WebView2.
- Limite técnico a comunicar: não prometer bloqueio de anúncios first-party/in-stream servidos pelo próprio YouTube ou pela mesma origem do conteúdo. Não quebrar player ou APIs essenciais para tentar removê-los.
- Incluir explicação honesta na Ajuda sobre o que a proteção bloqueia, o que pode permanecer e como permitir um site.

### B. Painel da aba Próxima música
- Corrigir a rolagem vertical do painel lateral esquerdo, deixando os comandos principais acessíveis sem rolar.
- Usar botões minimalistas/compactos e reorganização em grade, sem cortar comandos.
- Preservar integralmente a área útil do navegador/WebView2, pesquisa, abas e reprodução.
- A primeira alteração visual foi enviada no commit 7580049ac07b6096e1b86fd602bb8716541df236; ainda depende do CI e inspeção visual real.

### C. Sistema único de Biblioteca Offline — Pedidos e Biblioteca
O usuário confirmou que o mesmo problema do botão Baixar offline dos Pedidos também ocorre na aba Biblioteca Offline: a ação abre seletor/pesquisador de arquivos ou pastas e não salva a mídia na Biblioteca como esperado. Corrigir ambos os pontos com um único serviço central.

**Pedidos**
- Baixar URL direta de arquivo de áudio autorizada e salvar automaticamente no armazenamento interno do Lyravoxen, sem pedir pasta de destino nem abrir seletor de arquivo de origem.
- Associar o arquivo ao pedido e à identidade exata da gravação/versão.
- Se a URL for apenas do YouTube, preservar URL/ID e informar que não há arquivo offline autorizado disponível; não extrair áudio nem contornar restrições da plataforma.

**Biblioteca Offline**
- A ação para adicionar/preparar mídia offline deve salvar a cópia no armazenamento interno do Lyravoxen e registrar o item na coleção/pasta selecionada.
- Não abrir seletor de pasta de destino no fluxo normal de download/salvamento.
- Manter ação separada Importar MP3/WAV para selecionar um arquivo já existente no computador; após selecionar, copiar para o armazenamento interno e criar/atualizar o registro da Biblioteca.

**Serviço comum e critérios técnicos**
- Um diretório interno padrão, criação automática de pastas, registro persistente, progresso/estado e mensagens claras.
- Validar protocolo, MIME, extensão, tamanho máximo e timeout para URL direta autorizada.
- Calcular hash e deduplicar sem confundir gravações ou tons diferentes; nunca casar somente pelo título.
- Unificar metadados e prazo de expiração (5, 7, 14 ou 30 dias), limpeza automática enquanto o app estiver aberto e após reinicialização.
- Expiração remove somente o arquivo local; preservar ficha, letra, histórico, metadados e link.
- Garantir que preparar/tocar use a cópia local exata, inclusive após reiniciar o app e sem internet.

### D. Documentação, testes e entrega
- Atualizar Ajuda e Novidades da versão para navegador/proteção, Pedidos, Biblioteca, importação, download e limites.
- Atualizar MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md cronologicamente.
- Rodar build e testes automatizados; fazer inspeção estática e visual possível; não afirmar teste manual que não ocorreu.
- Só depois entregar uma única compilação consolidada e um checklist de testes para o usuário.
- Não solicitar instalação de builds intermediários e não fazer merge na main sem aprovação explícita.

### Checklist integrado de aceitação
- [ ] Próxima música: comandos principais visíveis sem rolagem e sem clipping; navegador mantém tamanho útil.
- [ ] Navegador: proteção liga/desliga; bloqueio de terceiros/pop-ups funciona; Permitir neste site cria exceção efetiva; YouTube/pesquisa/login/abas/letras/reprodução continuam funcionais.
- [ ] Navegador: Ajuda explica limites de anúncios first-party/in-stream do YouTube.
- [ ] Pedidos: URL direta autorizada baixa e salva automaticamente na pasta interna.
- [ ] Pedidos: URL somente YouTube não é falsamente apresentada como arquivo baixado; URL/ID permanecem vinculados.
- [ ] Biblioteca: adicionar mídia registra e salva automaticamente na coleção selecionada, sem pedir pasta de destino.
- [ ] Biblioteca: importar MP3/WAV seleciona origem, copia para armazenamento interno e cadastra o item.
- [ ] Pedidos e Biblioteca usam o mesmo serviço, hash/deduplicação, metadados e validade.
- [ ] Reprodução da cópia correta funciona offline e após reiniciar o app.
- [ ] Expiração remove apenas mídia e preserva registros/letras/metadados.
- [ ] Ajuda, Novidades, testes CI e build consolidado aprovados.


## 26/11/2026 — Correção do erro de cobertura da Ajuda
- Erro reportado pelo usuário: `tests/help_coverage.py` falhou porque o botão `Permitir site` não era citado literalmente na Ajuda.
- Atualizado `MainWindow.Help.cs` para documentar o rótulo exato `Permitir site`, seu alias `Permitir neste site` e os passos para criar exceção persistente e recarregar a página.
- A validação local do conteúdo atual encontrou zero rótulos ausentes na comparação textual executada nesta sessão. O resultado oficial será o workflow do GitHub após o commit.
- Commit da correção: `4e70f3846631deac46ba686082e4f183516ccbbb`.
- O build completo ainda não foi declarado pronto. O próximo passo é conferir o workflow acionado por esse commit e corrigir qualquer falha antes de solicitar teste manual.

## Observação funcional importante sobre Biblioteca Offline
- Inspeção do código confirmou que `ImportAudio_Click` abre `OpenFileDialog` para escolher um arquivo-fonte MP3/WAV e depois copia o arquivo para `%LOCALAPPDATA%/Lyravoxen/Media`, cria `LibraryVideo` offline e chama `SaveLibrary`. Esse seletor é de origem do arquivo, não de destino. O fluxo de URL direta ainda não existe na Biblioteca; `AddCurrentVideoToFolder_Click` guarda apenas link/ID e letra, sem baixar mídia.
- Em Pedidos, `ImportOfflineForRequest` também abre seletor de arquivo-fonte, copia para a pasta interna e associa ao pedido; não é download da URL do pedido.
- Para atender ao pedido do usuário, o pacote deve tornar explícito o fluxo: URL direta autorizada = download automático; arquivo local = selecionar origem e copiar automaticamente para a biblioteca interna; link YouTube isolado = não oferecer falso download nem extrair áudio.


## Continuação executada — 26/11/2026

### Estado atual da implementação
- Branch preservada: `feature/offline-library-on-redesign`. A `main` não foi alterada.
- Criado o projeto compartilhado `src/Lyravoxen.Offline`, sem dependência de WPF, para permitir testes funcionais multiplataforma.
- Implementado `OfflineMediaService` para download de URLs diretas autorizadas e importação local MP3/WAV:
  - limite padrão de 50 MB, timeout de 45 segundos, cancelamento e remoção de arquivos temporários após falha;
  - validação HTTP/HTTPS, MIME quando informado, extensão e assinatura MP3/WAV;
  - validação DNS/IP público, bloqueio de redes privadas e redirecionamentos limitados; conexão usa o IP público validado para reduzir risco de DNS rebinding;
  - hash SHA-256 e deduplicação por conteúdo;
  - links do YouTube são recusados como fonte de arquivo de áudio.
- Aba Pedidos: URLs diretas de áudio são baixadas; links somente do YouTube explicam a limitação e oferecem seleção de arquivo autorizado local. A cópia é associada ao pedido e à Biblioteca.
- Biblioteca: aceita URL direta ou importação local. Adicionado editor de título, intérprete e letra na própria aba Biblioteca, sem depender da aba Cadastrar letras. A sincronização existente é preservada.
- Pastas distintas podem referenciar a mesma mídia deduplicada sem duplicar os bytes.
- Expiração: limpeza a cada minuto e na inicialização. O arquivo só é excluído quando não há outra referência ativa na Biblioteca ou em Pedidos; fichas, letras e metadados permanecem.
- Aba Próxima música: painel de comandos reorganizado em layout compacto, mantendo a coluna do navegador/WebView2.
- Proteção: política de bloqueio extraída para componente puro e testável. Os domínios protegidos do YouTube/Googlevideo permanecem permitidos; domínios de anúncios podem ser bloqueados e exceções do usuário são respeitadas.

### Testes automatizados adicionados
Projeto: `tests/Lyravoxen.OfflineTests`.
- Importação local WAV e MP3.
- Download direto WAV e MP3 com respostas HTTP controladas.
- Hash/deduplicação e preservação dos bytes.
- Recusa de YouTube como fonte de áudio.
- Bloqueio de DNS privado e redirecionamento para rede privada.
- Redirecionamento HTTPS permitido, limite de tamanho e recusa de HTML.
- Política do navegador: preservar YouTube/googlevideo, bloquear domínio de anúncio, respeitar exceções e evitar correspondência parcial.
- Expiração: preservar arquivo ainda referenciado por outra pasta ou pedido e permitir excluir quando não houver referências.

### Evidência de CI
- Run `45888141360`, commit `1c888e98`: job `cloud-worker-tests` concluído com sucesso. Serviço offline, cobertura da Ajuda, C# static checks, testes do Worker e página remota mobile aprovados. O teste offline nessa revisão cobria os fluxos de WAV, URL direta, redirecionamento, limite de tamanho e política do navegador; ainda não incluía os testes de expiração e MP3 acrescentados depois.
- Run `45887612874`, commit `5003f831`: jobs `cloud-worker-tests` e `build` concluídos com sucesso. A compilação Windows confirmou a integração inicial do serviço com Pedidos/Biblioteca e o timer de expiração, mas ocorreu antes do editor da Biblioteca e da compactação final da aba Próxima música. Não é a compilação final desta rodada.
- Run `45888415155`, commit `2b9f8418`: no último acompanhamento, o teste offline, cobertura da Ajuda, C# static checks e testes do Worker estavam aprovados; Playwright / teste mobile ainda estava em execução. Esse run contém os testes adicionais de MP3 e política de expiração. Aguardar conclusão antes de liberar build.

### Limitações que ainda impedem declarar pronto
- Os testes de mídia usam arquivos sintéticos e handlers HTTP controlados; ainda não comprovam reprodução real de MP3/WAV pelo MediaElement do Windows nem download contra diferentes servidores externos.
- A política do bloqueador está testada, mas ainda falta teste de integração com WebView2 real confirmando que a pesquisa, login e reprodução do YouTube permanecem funcionais e que a exceção “Permitir site” funciona em navegação real.
- A nova disposição da aba Próxima música foi validada por XAML/build, mas ainda requer inspeção visual em uma janela real e em diferentes resoluções.
- A execução Windows `45887612874` é evidência de build intermediário, não da versão final com o editor e o layout compactado.
- O workflow contém cron diário `17 10 * * *`, mas GitHub Actions executa `schedule` somente a partir da branch padrão. Como não foi autorizado merge na `main`, a rotina diária ainda não está ativa para esta branch. Os testes continuam sendo executados a cada push e podem ser acionados manualmente pela interface do GitHub.

### Próximas ações
1. Aguardar o término do run `45888415155` e conferir os logs completos dos 21 testes funcionais.
2. Fazer uma compilação Windows consolidada com todas as alterações atuais; corrigir qualquer falha de build e repetir.
3. Atualizar este registro com o SHA final, os jobs e os artefatos reais.
4. Só então preparar a única compilação para a rodada de testes do usuário, com checklist específico de navegação real, reprodução offline, expiração e editor da Biblioteca.
5. Não fazer merge na `main` sem aprovação explícita.


## Resultado da compilação consolidada — 26/11/2026

<badge color="success">CI e build Windows aprovados</badge>

- Workflow: [45889091270](https://github.com/jabesguitar/Lyravoxen/actions/runs/45889091270)
- SHA validado: `76e1f018a9e84c65505de05064eb50534ae0cd86`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - 21 verificações do serviço offline e políticas de navegador/expiração.
  - Cobertura da Ajuda: sucesso.
  - C# static checks: sucesso.
  - Cloudflare Worker tests: sucesso.
  - Playwright Chromium / mobile remote page: sucesso.
- Job `build`: sucesso.
  - Geração de ícone e splash compacta: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.

### Artefatos desta compilação
- `Lyravoxen-Windows-x64` — artifact ID `15150797165` — 76,260,202 bytes.
- `Lyravoxen-Windows-x64-portable` — artifact ID `15150578815` — 76,294,856 bytes.
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15150673234` — 53,834,443 bytes.
- Os três artefatos constavam como disponíveis e não expirados no momento da consulta.

### Correção realizada durante a compilação
- A primeira tentativa completa falhou por uma referência ambígua a `HorizontalAlignment.Right` no editor da Biblioteca.
- Corrigido para `System.Windows.HorizontalAlignment.Right`.
- A compilação seguinte no SHA acima passou por completo.

### Situação para a rodada única do usuário
- A compilação Windows consolidada foi gerada e está disponível nos artefatos do workflow.
- Ainda não há comprovação manual em um PC com WebView2 real de anúncios, pesquisa/login/reprodução do YouTube; a política de bloqueio foi testada isoladamente.
- A reprodução real de MP3/WAV offline e o comportamento visual do editor/layout em diferentes resoluções também dependem da validação manual no computador anfitrião.
- Não fazer merge na `main` sem aprovação explícita.
- Rotina diária: cron está no workflow da branch, mas GitHub Actions só dispara `schedule` na branch padrão. Como a `main` permanece intacta, os testes diários ainda não estão ativos; o CI roda a cada push e pode ser iniciado manualmente pela interface do GitHub.

### Próxima ação
Entregar ao usuário esta única compilação consolidada e o checklist manual final. Se os testes manuais forem aprovados, registrar a aprovação antes de considerar merge na `main`.


## Revisão corretiva — Pedidos, Biblioteca Offline e anúncios — 26/11/2026

### Solicitações do usuário
- A aba Próxima música ainda mostra anúncios no início do vídeo.
- Pedidos e Biblioteca Offline não estavam concluindo o fluxo esperado para links do YouTube; o usuário relatou dificuldade em baixar, salvar em pasta e renomear/organizar músicas.
- Exibir IP/endereço de origem de quem usa o formulário público, com bloqueio e desbloqueio para reduzir spam/sabotagem.
- Fazer uma única revisão ampla e uma única rodada manual, sem builds vazios intermediários.

### Limites técnicos e de plataforma
- Não implementar extração de áudio do YouTube nem contorno de anúncios/restrições. O player incorporado pode exibir anúncios servidos pela própria origem do YouTube; o bloqueador de domínios de terceiros não garante removê-los.
- Para offline, são suportados: arquivo MP3/WAV local autorizado ou URL HTTPS direta que entregue o arquivo de áudio. URL de página do YouTube não é URL direta de áudio.
- MAC não é disponibilizado ao servidor quando alguém acessa um site pela internet; o Worker pode registrar o IP público fornecido pelo Cloudflare. Não exibir campo MAC fictício.
- O código do Worker foi atualizado na branch, mas o serviço em produção `lyravoxen-pedidos.ferkt319.workers.dev` não foi implantado por esta sessão: não há conexão autorizada com a conta Cloudflare. Para ativar IP/rate-limit na URL pública, é necessária uma implantação única do novo código pelo painel Cloudflare. Pedidos antigos, criados antes do Worker novo, podem não ter IP.

### Implementações desta rodada
- Worker Cloudflare:
  - captura e armazena IP público `CF-Connecting-IP` junto com texto e horário do pedido;
  - bloqueio/desbloqueio autenticado por IP via `/bloqueios`;
  - limite básico de 5 envios por IP por janela de 10 minutos, além da fila global de até 150 pedidos;
  - aviso no formulário sobre registro do IP público e horário para prevenção de abuso, esclarecendo que MAC não é coletado;
  - documentação orienta a atualizar o Worker existente sem recriar KV ou trocar `ADMIN_TOKEN`.
  - KV é eventualmente consistente; o rate-limit no Worker é proteção básica. Para ataques concorrentes/coordenados, complementar com regra Rate Limiting no Cloudflare.
- App Pedidos:
  - sincroniza a lista de bloqueios remotos quando abre a janela;
  - exibe IP público por pedido quando o Worker atualizado o fornece;
  - oferece Bloquear este IP / Desbloquear este IP e Atualizar bloqueios da internet;
  - se IP vier vazio, avisa que o Worker público pode estar desatualizado;
  - normaliza e valida endereços IP ao cadastrar bloqueios.
- Biblioteca:
  - importar URL direta que falhe agora oferece selecionar arquivo MP3/WAV local;
  - colar URL do YouTube apresenta explicação e abre diretamente o seletor de arquivo autorizado;
  - botão de importação continua aceitando múltiplos MP3/WAV;
  - seleção de destino ao salvar pedido offline; não fixa tudo numa pasta genérica;
  - novos comandos Mover para outra pasta e Remover desta pasta (o segundo preserva o arquivo de áudio);
  - seletor permite criar nova pasta;
  - busca inclui título, intérprete e compositor;
  - renomear pasta valida nomes duplicados;
  - adicionar vídeo atual à pasta usa identidade exata (ID do vídeo ou caminho da mídia offline), preservando metadados;
  - SaveLibrary agora retorna sucesso/falha; operações críticas não exibem sucesso falso quando a persistência falha.
- Ajuda atualizada para os novos botões e comportamento.

### Validação final
- Workflow: [45894030900](https://github.com/jabesguitar/Lyravoxen/actions/runs/45894030900)
- SHA: `4f39f92562b6eb470b16be1d3513e9d1ecbe8543`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - Serviço offline: 21 verificações aprovadas (MP3/WAV, URL direta, deduplicação, SSRF, redirecionamentos, limite de tamanho, política de anúncios e expiração compartilhada).
  - Worker: 44 testes aprovados, incluindo bloqueio/desbloqueio por IP e rate-limit.
  - Ajuda: cobertura aprovada.
  - C# static checks: aprovados.
  - Formulário público em Chromium: 25 testes aprovados.
  - Página mobile em Chromium: 112 testes aprovados.
- Job `build`: sucesso.
  - Ícone e splash: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.
- Artefatos gerados:
  - `Lyravoxen-Windows-x64`: ID `15153435863`, 76,266,769 bytes.
  - `Lyravoxen-Windows-x64-portable`: ID `15153276186`, 76,302,238 bytes.
  - `Lyravoxen-Installer-Windows-x64`: ID `15153231348`, 53,845,674 bytes.
  - Expiração prevista dos artefatos: 24/02/2027.
- `main` continua no SHA `2051135a6e4915c13dda5730fa0248ed7dbcfe2f`; não foi alterada nem recebeu merge.

### Limitações ainda abertas
- Anúncios in-stream/first-party do YouTube continuam fora do alcance garantido do bloqueador; não prometer reprodução YouTube sem anúncios.
- O Worker em produção precisa ser atualizado manualmente uma única vez para IP e bloqueios remotos aparecerem nos pedidos futuros.
- Testes automatizados de mídia usam fixtures sintéticas e servidor HTTP controlado; reprodução real via WebView2/MediaElement e navegação real no PC anfitrião ainda exigem validação do usuário.
- O pacote está pronto para uma única rodada manual no PC anfitrião; não pedir testes de builds intermediários.

### Próxima ação
1. Usuário instala a versão consolidada.
2. Uma única implantação do Worker atualizado no Cloudflare, mantendo namespace KV e segredo existentes.
3. Uma única rodada manual com MP3/WAV real, salvar/mover/renomear, pedido público com IP e navegação YouTube.
4. Registrar os resultados antes de qualquer merge na `main`.

## 27/11/2026 — Esclarecimento do requisito de mídia offline do YouTube

### Solicitação e justificativa do usuário
- O usuário esclareceu que insiste no YouTube porque muitas gravações necessárias não existem em outras fontes, especialmente versões específicas de playback.
- Exemplos citados: mesma música em meio tom abaixo, dois tons abaixo e outras tonalidades/arranjos preparados por terceiros.
- Para o evento, não basta encontrar outra gravação com o mesmo título: precisa ser exatamente a versão selecionada, preservando tom, arranjo e identidade do vídeo.
- Objetivo operacional: ter previamente uma cópia local utilizável quando faltar energia ou internet, sem comprometer a continuidade do evento.
- Restrição de custo reafirmada: solução gratuita, sem APIs ou assinaturas pagas adicionais.

### Decisão de produto / interpretação
- Preservar o vínculo exato entre item de repertório e gravação: YouTube videoId + URL original + metadados/descrição da versão (ex.: -1 semitom, -2 tons, playback).
- Não substituir automaticamente uma gravação por outra que tenha o mesmo título.
- A interface deve distinguir claramente: disponível online, arquivo offline pronto, fonte não baixável diretamente e requer arquivo autorizado.
- O requisito do usuário é continuidade offline da versão exata, não apenas cache de letras ou link.

### Limite e alternativas técnicas
- Sites de terceiros que aceitam URL do YouTube normalmente extraem ou convertem o fluxo de mídia; o fato de existirem não significa que o Lyravoxen possa reproduzir essa técnica ou que ela seja estável/segura/permitida.
- Não implementar extração de streams protegidos, DRM bypass, nem contorno de anúncios/restrições do YouTube.
- YouTube Premium/offline mantém a mídia no ambiente oficial do YouTube e não disponibiliza um MP3/WAV comum para o Lyravoxen acessar como arquivo local.
- Caminhos gratuitos viáveis para manter a gravação exata: arquivo fornecido pelo próprio criador/intérprete/autor do playback; link direto de download disponibilizado oficialmente; arquivo MP3/WAV que o usuário já possua e tenha direito de usar; ou gravação/produção própria autorizada.
- O fluxo do Lyravoxen deve permitir anexar/importar essa cópia ao item já cadastrado no YouTube, preservando o videoId como referência da versão e o hash do arquivo como identidade da cópia local.
- Se não houver arquivo autorizado, manter o link exato para reprodução online pelo player oficial e informar que ainda não há cópia offline; não declarar “Baixado” quando só foi salvo o link.

### Pendência
- Avaliar UX para associar um arquivo offline ao item do YouTube sem perder título, intérprete, autor, tom e videoId; permitir que o operador escolha explicitamente qual gravação/arquivo corresponde à versão selecionada.
- Testar reprodução offline real dessa cópia local, com internet desligada, antes de declarar o fluxo aprovado.

## 27/11/2026 — Confirmação do fluxo desejado para “Baixar offline” e retenção

### Requisito confirmado pelo usuário
- Na janela **Pedidos**, ao receber um pedido com link do YouTube, deve existir a ação **Baixar offline** no próprio pedido, sem exigir que o operador procure manualmente um arquivo no computador.
- O usuário espera que o download seja iniciado a partir do link recebido e que o arquivo fique guardado localmente para uso no evento, evitando depender de internet/energia.
- O mesmo princípio de armazenamento temporário deve atender à Biblioteca Offline.
- O usuário quer escolher o prazo de retenção dentre as opções já planejadas: **5, 7, 14 ou 30 dias**.
- Ao vencer o prazo, apagar somente o arquivo de mídia local para evitar acúmulo e peso excessivo no computador; preservar pedido, título, link, letra, metadados e histórico.
- A seleção do prazo deve ser clara no fluxo de download/armazenamento; o vencimento precisa ser visível e a limpeza automática deve ser confiável.
- O usuário reforçou que a experiência desejada é pelo link do pedido, sem seletor de arquivos como caminho principal.

### Limite técnico e comportamento honesto
- Um link de página/vídeo do YouTube não é uma URL direta de arquivo MP3/WAV. O serviço de mídia atual rejeita explicitamente hosts YouTube.
- Não implementar extração do fluxo de áudio protegido do YouTube, contorno de DRM ou mecanismos de proteção/anúncios.
- Portanto, não apresentar a ação como se qualquer URL YouTube fosse baixável pelo Lyravoxen. A ação deve verificar a origem e explicar claramente quando o link não fornece um arquivo direto.
- Caminhos compatíveis para obter a cópia exata: URL direta de arquivo publicada para download pelo criador/fornecedor; arquivo fornecido pelo criador; ou arquivo MP3/WAV local que o usuário possua e esteja autorizado a usar. Associar essa cópia ao pedido original, preservando o YouTube videoId e os metadados da versão.
- Não substituir uma versão específica (ex.: meio tom abaixo ou dois tons abaixo) por outra gravação de mesmo título.

### Implementação necessária
- Rever a experiência do botão **Baixar offline**: iniciar tentativa de download direto apenas para fontes que realmente entreguem arquivo de áudio permitido; se a URL for página YouTube, não abrir imediatamente seletor como se o download estivesse acontecendo. Exibir estado/motivo e oferecer associação de cópia autorizada como alternativa explícita.
- Unificar o serviço de armazenamento entre Pedidos e Biblioteca Offline.
- Registrar por item: caminho local, hash, formato, tamanho, data de armazenamento e data de expiração.
- Aplicar retenção configurável 5/7/14/30 dias; executar limpeza automática na inicialização e periodicamente enquanto o app estiver aberto.
- A limpeza deve remover somente mídia expirada, não registros, letras, metadados, links, histórico ou pastas do usuário.
- Garantir atomicidade do download (arquivo temporário e promoção após validação), validação real MP3/WAV, deduplicação por hash e associação à gravação exata.
- Permitir que o usuário identifique claramente se a música está apenas online ou se a cópia offline está pronta.

### Estado
- [x] Usuário confirmou o fluxo pretendido e as opções de retenção 5, 7, 14 e 30 dias.
- [ ] Ajustar UI e lógica de Baixar offline nos Pedidos para distinguir link YouTube de URL direta de arquivo.
- [ ] Unificar cache temporário de Pedidos e Biblioteca Offline.
- [ ] Implementar/testar retenção e limpeza automática, preservando metadados.
- [ ] Validar reprodução offline da cópia exata com internet desligada.

## 27/11/2026 — Auditoria de continuidade antes da finalização consolidada

### Verificações já existentes no código
- A limpeza de cópias offline expiradas já está implementada em `MainWindow.xaml.cs`:
  - é executada durante `LoadLibrary()`;
  - timer de limpeza dispara a cada minuto enquanto o app está aberto;
  - remove referências expiradas da Biblioteca e dos Pedidos, preservando título, URL, letra e metadados;
  - só apaga os bytes quando nenhum item restante referencia o mesmo caminho;
  - persiste alterações em biblioteca e pedidos.
- `OfflineExpiryPolicy.CanDelete` e testes existentes cobrem preservação de arquivos ainda referenciados e remoção de arquivos sem referências.
- Portanto, retenção/limpeza não deve ser reescrita sem necessidade. A tarefa é validar cenários reais de prazo 5/7/14/30, reinício do app, arquivo compartilhado e falha de exclusão.
- O serviço central `OfflineMediaService` já aceita download HTTP(S) de MP3/WAV direto, com limite, validação de conteúdo, redirects limitados, proteção contra destinos privados, hash e deduplicação.
- A UI dos Pedidos ainda direciona links YouTube para seletor de arquivo local e apresenta a mensagem de que não extrai áudio. Essa é a razão concreta da experiência não corresponder ao pedido do usuário de baixar a partir do link YouTube.
- Os testes offline atuais verificam download direto MP3/WAV, importação local, recusa explícita de YouTube, SSRF, redirects, tamanho, HTML, deduplicação, política do navegador e expiração por referência.
- O teste de Worker já verifica envio com cabeçalho `CF-Connecting-IP`, persistência do IP, criação/listagem de bloqueio, bloqueio de novo pedido e desbloqueio.

### Limites operacionais
- O Worker gerado no código atual implementa `GET /bloqueios`, `POST /bloqueios` e registro `CF-Connecting-IP`; a tela do usuário recebeu 404 e IP ausente, evidência de Worker publicado antigo.
- Não há integração Cloudflare conectada para publicar diretamente o Worker nesta sessão. A atualização do Worker existente permanece dependente de ação no painel Cloudflare; preservar namespace KV `PEDIDOS` e secret `ADMIN_TOKEN`.
- Não implementar extração de áudio/streams protegidos do YouTube nem contorno de anúncios. A ação não pode declarar sucesso quando o link é somente uma página/vídeo.
- O navegador atual usa bloqueio por host e explicitamente não garante remover anúncios in-stream/first-party do YouTube. A auditoria de proteção deve manter compatibilidade do player e não prometer equivalência total ao Brave.

### Próxima execução consolidada
1. Priorizar a correção operacional do Worker e preparar instrução única de atualização, sem recriar recursos Cloudflare.
2. Revisar a UI de “Baixar offline” para não abrir seletor como se estivesse baixando do YouTube; manter tentativa de URL direta de áudio e alternativa explícita de associar arquivo autorizado à gravação exata.
3. Revisar o cache automático na Biblioteca e o vínculo com as faixas preparadas/projetadas; não baixar mídia de páginas YouTube por extração protegida.
4. Adicionar testes adicionais de retenção (5/7/14/30), limpeza após reinício, arquivo compartilhado entre pedido e biblioteca e ausência de perda de metadados.
5. Auditar proteção WebView2 e testes de regressão para navegação, pesquisa e reprodução.
6. Rodar workflow completo e gerar uma única compilação consolidada; pedir uma única rodada de testes manuais do usuário.

### Estado desta auditoria
- [x] Confirmada existência de limpeza automática a cada minuto e na carga da biblioteca.
- [x] Confirmada política de não excluir arquivos ainda referenciados.
- [x] Confirmados testes automatizados do Worker para IP/bloqueio/desbloqueio.
- [x] Confirmado que a UI atual não faz download de link YouTube; oferece importação local.
- [ ] Ampliar testes de retenção e integração de mídia.
- [ ] Atualizar Worker em produção no Cloudflare.
- [ ] Consolidar correções restantes e gerar build único.

## 27/11/2026 — Verificação do build #810 e testes automatizados

### Execução confirmada
- Workflow: [Windows build #810](https://github.com/jabesguitar/Lyravoxen/actions/runs/45931354035)
- Resultado geral: `completed successfully`.
- Branch: `feature/offline-library-on-redesign`.
- Commit compilado: `9531d4a6c65b89e5fdb3ddef4d9e50d665cf1ea7`.
- Job `cloud-worker-tests`: sucesso.
  - Teste do serviço de mídia offline: sucesso.
  - Cobertura da ajuda: sucesso.
  - Verificações estáticas C#: sucesso.
  - Testes do Cloudflare Worker: sucesso.
  - Testes Playwright do formulário público: sucesso.
  - Testes Playwright da página remota móvel: sucesso.
- Job `build`: sucesso.
  - Restore e publish Windows: sucesso.
  - Teste da linha do tempo: sucesso.
  - ZIP portátil, pasta Windows e instalador: publicados.

### Artefatos disponíveis do #810
- Instalador: `Lyravoxen-Installer-Windows-x64`, artifact ID `15168917805`, SHA-256 `2dd1fa63fa62cc8d9bafe8b4c061adf0a00ecac9d10bab50c72e37819554cc38`.
- Pasta Windows: `Lyravoxen-Windows-x64`, artifact ID `15168088378`, SHA-256 `19a63f08f8c40bd6a7a0c7613e77994e9ffffa012bc6c65ae051432a19132e5b`.
- ZIP portátil: `Lyravoxen-Windows-x64-portable`, artifact ID `15167933847`, SHA-256 `57949e6a49cad49bf204841daff8a9ebaecf695de71615b23ede8f7c38989773`.
- Artefatos expiram em 25/02/2027.

### Conclusão e limite da validação
- Os testes automatizados do código presente no commit #810 passaram.
- Isso não valida ainda o Worker que está efetivamente publicado no endereço Cloudflare do usuário. O endpoint fornecido não pôde ser inspecionado pelo navegador de pesquisa nesta sessão.
- A auditoria do código confirma que o Worker gerado contém rotas autenticadas `GET/POST /bloqueios` e coleta `CF-Connecting-IP`. A versão atualmente publicada pelo usuário já havia apresentado IP ausente/404, logo precisa de atualização manual.
- O próximo bloqueio operacional é publicar o Worker atualizado no Cloudflare existente, mantendo o KV `PEDIDOS` e o secret `ADMIN_TOKEN`. Não criar outro Worker nem apagar o KV.
- Após publicação, testar o formulário de pedido, recebimento do IP, bloqueio e desbloqueio com dois IPs de teste distintos; só então marcar esse fluxo como validado em produção.

### Próxima ação manual
- No Lyravoxen, abrir Pedidos → Pedidos pela internet → Gerar código do serviço (worker.js).
- No Cloudflare, abrir o Worker que atende `lyravoxen-pedidos.ferkt319.workers.dev`, editar o código, substituir pelo worker.js gerado no app e clicar Deploy.
- Preservar bindings e secrets existentes: `PEDIDOS` e `ADMIN_TOKEN`.



## 27/11/2026 — Retomada estrita e ajuste do fluxo YouTube em Pedidos

### Regra vigente
Trabalhar somente em IP/bloqueios, download/Biblioteca Offline e proteção de anúncios na aba Próxima Música. Não alterar o que já funciona, não fazer redesign e não tocar na branch `main`. Esta regra mais recente prevalece sobre pendências antigas de redesign registradas acima.

### Alteração aplicada
- Commit `78e88d6942a578ac4491b94b577fe9185c2b3211`, arquivo `src/Lyravoxen.Desktop/MainWindow.Requests.cs`.
- Para pedidos com URL do YouTube, o botão **Baixar offline** agora explica que o link não é arquivo MP3/WAV baixável diretamente e pergunta se o operador deseja associar um arquivo autorizado que já possua.
- Se responder Não, não abre seletor. Se responder Sim, mantém o fluxo existente de importação/associação ao pedido e Biblioteca.
- URLs não-YouTube continuam tentando download direto. Não houve extração de áudio nem alteração do player.

### Verificações
- Branch confirmada: `feature/offline-library-on-redesign`; comparação com `main`: 222 commits à frente, 0 atrás. Nenhum merge foi feito.
- Build #810 passou antes desta alteração; não conta como validação do commit novo.
- Push nesta branch executa `cloud-worker-tests`; o job Windows `build` só executa em `workflow_dispatch` ou na `main`. Workflow não foi alterado.

### Pendências / próxima ação
- [ ] Conferir CI acionado pelo commit `78e88d6`.
- [ ] Após CI verde, executar build Windows consolidado via workflow manual.
- [ ] Atualizar Worker existente no Cloudflare mantendo KV `PEDIDOS` e secret `ADMIN_TOKEN`; testar IP/bloqueio/desbloqueio em produção.
- [ ] Testar reprodução offline real da cópia autorizada exata.
- [ ] Manter explícito que anúncios first-party/in-stream do YouTube não podem ser garantidamente removidos sem comprometer o player.
- Continuar auditoria da Biblioteca e retenção sem reescrever a limpeza já existente.


## 27/11/2026 — Build consolidado #822 concluído; iniciar rodada única de testes

### Build e CI
- Workflow [Windows build #822](https://github.com/jabesguitar/Lyravoxen/actions/runs/45942283747) concluído com sucesso no commit `eeb1f78d433fe09d46a7448b91023ef3ef256c04`.
- `cloud-worker-tests`: todos os passos passaram, incluindo mídia offline, cobertura da Ajuda, C# estático, Worker, formulário público e página remota móvel.
- `build`: Restore, publish Windows x64, teste da linha do tempo, ZIP portátil, instalador Inno Setup e uploads passaram.
- Correção aplicada após log do usuário: `using System.IO;` nos arquivos `YoutubeAudioDownloadService.cs`, `PermanentLyricsArchive.cs` e `MainWindow.OfflineStorage.cs`.

### Artefatos disponíveis (expiração 25/02/2027)
- Instalador Windows x64 — artifact ID `15173087837`; SHA-256 `98203e478aed295ab6d7b5ed61da3b6462a0d2e20a7486536cde002a2ff03bad`.
- Pasta Windows x64 — artifact ID `15172753278`; SHA-256 `f1dbf9e007935adcdedfb3be252766572f865de75e4e07e57045afba59cd3c12`.
- ZIP portátil — artifact ID `15172354465`; SHA-256 `680ce96f6fd6322f62a574fb9fc832e81fd5946367f7b7291360d84a2e0a838e`.

### Instrução para a rodada manual consolidada
1. Abrir a execução #822 e, na seção Artifacts, baixar `Lyravoxen-Installer-Windows-x64`.
2. Extrair o ZIP baixado e executar `Lyravoxen-Setup-Windows-x64.exe`. Fechar o Lyravoxen antes de instalar. Não precisa baixar os três pacotes; o instalador é o recomendado.
3. Executar a lista abaixo sem apagar a biblioteca atual nem dados anteriores.

### Checklist de testes do usuário
- [ ] Abrir o aplicativo e confirmar que inicia normalmente, sem erro ou tela vazia.
- [ ] Configuração de armazenamento: abrir a opção de pasta da Biblioteca Offline; escolher/criar uma pasta dedicada; confirmar que o app cria `Musicas`, `Letras`, `Dados` e `Temporarios` dentro dela.
- [ ] Cadastro de letra: abrir uma música com letra e cues, salvar, fechar e reabrir; confirmar que letra e sincronização continuam registradas.
- [ ] Arquivo de áudio: associar/importar um MP3 ou WAV autorizado; confirmar que aparece na Biblioteca Offline e reproduz.
- [ ] Persistência: remover somente a cópia de áudio (não apagar a ficha/letra pelo app, se houver essa opção); baixar/importar novamente a mesma gravação; confirmar que a letra continua vinculada.
- [ ] Pedidos recebidos: abrir um pedido e clicar em **Baixar offline**; confirmar a resposta apresentada e que o arquivo fica na pasta configurada. Para link YouTube, anotar a mensagem/resultado exato; não considerar download concluído se não houver arquivo reproduzível.
- [ ] Preparar próxima música: selecionar a cópia offline vinculada ao pedido; desligar a internet; tocar a próxima e confirmar reprodução local da gravação exata.
- [ ] Retenção: conferir a validade selecionada e que a limpeza não apaga letras/metadados; não alterar a data do sistema para simular expiração.
- [ ] Próxima Música: navegar, pesquisar e reproduzir; confirmar que o player continua funcionando com proteção ligada.
- [ ] Proteção de anúncios: registrar se anúncios/trackers são bloqueados; anúncios in-stream do próprio YouTube podem continuar aparecendo e não devem ser considerados falha se o player permanecer funcional.
- [ ] Pedidos pela internet: verificar recebimento dos pedidos e se o IP aparece; conferir bloqueio/desbloqueio somente após atualização do Worker em produção.

### Limites e pendências
- O build #822 prova compilação e testes automatizados, não prova download real do YouTube, reprodução offline no PC nem publicação do Worker Cloudflare em produção.
- O Worker existente ainda precisa receber o código atualizado pelo usuário no painel Cloudflare, preservando binding KV `PEDIDOS` e secret `ADMIN_TOKEN`; não criar outro Worker nem apagar recursos.
- Não fazer merge na `main`. Branch de teste permanece `feature/offline-library-on-redesign`.
- Após o usuário executar os testes, registrar cada resultado (aprovado/falhou/não testado) e corrigir somente o que falhar, sem repetir o checklist inteiro desnecessariamente.


## 27/11/2026 — Melhorias de Biblioteca Offline e reprodução persistente

### Solicitações do usuário
- Destacar visualmente a opção selecionada nas listas de músicas utilizadas (Histórico de vídeos), pastas e músicas da Biblioteca.
- Fazer a reprodução offline continuar ao navegar entre abas, com controles de pausar/retomar, parar, volume e posição.
- Adicionar à Biblioteca Offline um campo para colar link, escolher pasta física de destino e baixar uma faixa individualmente.
- Usuário autorizou colocar as mudanças em prática e concluir a etapa para liberar tempo para outros projetos.

### Implementações enviadas à branch
- MainWindow.xaml: estilo global de ListBoxItem reforça seleção com fundo ciano/azul, borda e brilho; hover distinto. A alteração alcança listas do histórico e biblioteca.
- MainWindow.xaml.cs: handlers de Histórico e Biblioteca deixam de limpar SelectedItem imediatamente, mantendo a seleção visível após carregar/reproduzir.
- LocalAudioPlayer passou de UnloadedBehavior=Stop para Manual, evitando que a navegação de abas ordene explicitamente a parada do áudio.
- Barra global OfflinePlaybackBar adicionada no nível raiz da janela, com identificação da faixa, pausar/retomar, parar, volume e posição.
- PlayLocalAudio atualiza a barra, volume e posição; handlers controlam o MediaElement; timer atualiza o slider; encerramento oculta a barra.
- Biblioteca Offline recebeu campo de URL direta MP3/WAV, seletor de pasta física de destino e botão de download para a coleção selecionada.
- Download manual usa OfflineMediaService existente, que valida mídia direta e grava no destino; o item é registrado na coleção selecionada com retenção 5/7/14/30 dias e persistência na biblioteca.
- Links de página YouTube não são aceitos neste novo campo de download direto; mensagem orienta a importar uma cópia autorizada. Não há bypass de DRM, paywall ou anúncios.

### Commits
- 19536c982776a7c12fab7db6501ecfa8cd6ffd3c — destaque de seleção e barra global de controles no XAML.
- 5075494d10cc20cf2b80824e07aef783091419a6 — handlers de reprodução, pausa, parada, volume e posição.
- b87d62addaa7746017e74dcb6c99e44266d5cf21 — UI de download manual.
- 1e9e37813364f8750dc02d0b55533464b865cdb6 — lógica de download manual e escolha do destino.
- fd6c16f1215dfc49b05175a1c56cc0106e7d64f2 — manter item de histórico/biblioteca selecionado após ação.

### Estado de validação
- Alterações enviadas à branch feature/offline-library-on-redesign; nenhuma alteração na main.
- Ainda não há build Windows posterior a esses commits nem teste real de reprodução ao alternar abas, controles ou download manual.
- Precisa validar XML/XAML, compilação, referências dos handlers e os cenários de reprodução e download. Não declarar concluído até build verde.
- A barra de posição deve ser conferida em uso (sincronização do slider e seek); o destino físico externo à pasta padrão deve ser validado com retenção/limpeza.

### Próxima ação
- Rodar validações estáticas e workflow Windows build na branch. Corrigir qualquer falha de compilação. Depois entregar um único instalador atualizado e checklist curto focado apenas nas três mudanças desta etapa.


## Situação atual — 27/11/2026 (Build #855)

- Build #855 concluído com sucesso: https://github.com/jabesguitar/Lyravoxen/actions/runs/46018345034
- Instalador Windows x64 disponível no artefato `Lyravoxen-Installer-Windows-x64` (ID 15207121706). ZIP portátil: `Lyravoxen-Windows-x64-portable` (ID 15207491300). Artefatos expiram em 25/02/2027.
- Branch: `feature/offline-library-on-redesign`; `main` não foi alterada.
- Próxima etapa: instalar o artefato do build #855 e validar em execução real: (1) música offline continua ao trocar de abas; (2) pausar/retomar/parar/volume/posição; (3) seleção destacada no histórico e na Biblioteca; (4) link direto MP3/WAV, escolha de destino e registro na coleção; (5) retenção e preservação da letra/dados.
- Ainda pendente: publicação/validação do Worker Cloudflare em produção. Os testes automatizados do código passaram, mas produção não foi atualizada por esta execução.
- Não fazer merge em `main` sem autorização expressa.


## Atualização — 27/11/2026: lista da Biblioteca e janela de pedidos

- Corrigida a troca de pastas para limpar o filtro antigo antes de carregar as músicas da coleção selecionada.
- Comandos inferiores da coluna Músicas da coleção limitados em altura com rolagem própria para não ocultar a lista de músicas.
- Janela Pedidos recebidos redesenhada: janela maior, cabeçalho/contador, configurações recolhidas, cards por pedido com conjunto/cantor, título, link e botões de ação legíveis. Botão Copiar link removido dos cards; bloqueio de IP permanece secundário.
- Build #862: https://github.com/jabesguitar/Lyravoxen/actions/runs/46025648719 (em andamento no momento deste registro).
- Próxima etapa: aguardar #862. Se verde, baixar instalador e validar: trocar entre pastas com e sem filtro; conferir lista visível; abrir Pedidos recebidos e conferir cards, texto e botões. Não mexer na main.


## Atualização — 27/11/2026: redesign Controle pelo celular

- Janela Controle pelo celular redesenhada para combinar com Pedidos recebidos: fundo azul-escuro, cartões, QR destacado, endereço legível/copiar, PIN em destaque e botão Gerar novo PIN. Mantidos QR, endereços, PIN e instruções existentes.
- Commit: c4b7796e38dd502c4a276a603987dc0c331be18a.
- Build #866: https://github.com/jabesguitar/Lyravoxen/actions/runs/46029745807 (em andamento).
- Próxima ação: aguardar build. Se verde, baixar instalador único e validar visualmente as telas Biblioteca Offline, Pedidos recebidos e Controle pelo celular. Branch feature/offline-library-on-redesign; não alterar main.

- Observação operacional: o push de documentação cancelou a execução concorrente #866; acompanhar a execução mais recente disparada pelo commit final de documentação antes de liberar o instalador.


## Atualização — 27/11/2026: filtro conservador de endpoints de anúncios YouTube

- Implementada política de requisições que bloqueia caminhos conhecidos `/pagead/` e `/api/stats/ads` em `youtube.com` e subdomínios, além da lista de hosts já existente.
- Preservados API IFrame, páginas normais do YouTube, `googlevideo.com` e exceções de domínio permitidas pelo usuário.
- Testes adicionados para confirmar bloqueio desses endpoints e preservação dos recursos de reprodução.
- Commits: `c026684` (política), `b27d130` (integração WebView2), `c554d1c` (testes).
- Build #870 passou antes dessas alterações, mas não valida os commits novos. Acompanhar a execução disparada pelo commit mais recente.
- Próxima ação: confirmar workflow verde; instalar/abrir o app e testar vários vídeos na aba Próxima música, incluindo início, reprodução contínua, troca de vídeo e carregamento de letras. Registrar se anúncios pré-roll ainda aparecem ou se algum vídeo/player falha.
- Limite conhecido: não é bloqueio garantido de anúncios in-stream/servidos dinamicamente; nenhuma alteração no player principal foi feita.
- Branch `feature/offline-library-on-redesign`; `main` permanece intocada.


## Atualização — 27/11/2026: correção CS0103 BrowserAdBlocker

- Log recebido mostrou nove erros CS0103: `BrowserAdBlocker` não existia no contexto de `MainWindow.xaml.cs`.
- Causa: `BrowserAdBlocker.cs` estava com namespace/classe errados (conteúdo de `BrowserRequestPolicy`), removendo o serviço esperado.
- Serviço restaurado em `Lyravoxen.Services`, com integração ao novo filtro de endpoints YouTube preservada.
- Commit: `bfebc4b14ebba8deea3801cf63e7295d447b53d9`.
- Build #876: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034132906 (em andamento ao registrar).
- Próxima ação: aguardar #876 e, se falhar, abrir logs do job build e corrigir a próxima falha. Avisos CS8602/CS4014 permanecem não fatais e fora do escopo desta correção.
- Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: teste real confirmou anúncios ainda presentes

- Usuário testou a compilação e relatou dois anúncios já na primeira música reproduzida na aba Próxima música.
- Conclusão: filtro pontual por caminhos de anúncio não resolveu pré-roll/in-stream; funcionalidade ainda não atende ao objetivo.
- Build #878 passou: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034192649. Build verde não comprova bloqueio de anúncios.
- Pesquisa de alternativa: estudar integração do motor upstream `brave/adblock-rust` (MPL-2.0), que oferece filtro ABP, bloqueio de rede, cosmético e scriptlets. Não copiar o wrapper ZWebWrap (GPL-3.0-or-later) como um todo.
- Próxima ação: fazer protótipo isolado da integração Rust/C ABI + C# P/Invoke/WebView2; medir compatibilidade, build e impacto em CPUs antigas antes de conectar ao player. Criar testes com URLs/tipos de recurso e testes manuais com YouTube.
- Limite: nem motor ABP/uBO garante identificar anúncios inseridos no mesmo fluxo de mídia do vídeo.
- Nenhuma alteração adicional no código após o teste do usuário. Não mexer na main.


## Atualização — 27/11/2026: correção CS0117 WebSocket

- Build #886 falhou porque o enum WebView2 1.0.2903.40 não define `CoreWebView2WebResourceContext.WebSocket`.
- Removido esse case; os demais tipos de requisição permanecem e recursos sem mapeamento usam `other`.
- Commit: `db889fbb79c6e292a21b9505259e4f22f8256e76`.
- Acompanhar novo workflow. Próximo objetivo: validar compilação do Rust e .NET, DLL nativa incluída na publicação e testes; não considerar anúncios resolvidos antes de teste real.


## Atualização — 27/11/2026: teste visual falhou

- Duas capturas enviadas pelo usuário mostram anúncios em vídeo Pantene e Mercado Livre, além de anúncios patrocinados laterais na aba Próxima música.
- Conclusão: proteção ainda não atende ao requisito. Não solicitar novas provas.
- O motor ABP em implementação não basta por si só: falta validar carregamento nativo em runtime e avaliar filtros cosméticos/scriptlets para interface; anúncios in-stream são um problema separado e não há garantia de bloqueio por URL.
- Próxima ação: conferir build mais recente e a inicialização efetiva da DLL/listas; depois desenhar uma abordagem separada para elementos patrocinados da página e anúncios dentro do player. Testar antes de pedir novo teste ao usuário.
- Não apresentar a proteção como concluída nem entregar versão como solução. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: protótipo com extensão open source no WebView2

- Mudança de abordagem após evidência visual de anúncios: integrar extensão pronta, em vez de insistir apenas no motor próprio.
- Extensão escolhida: uBlock Origin Lite (Edge), release 2026.1124.1811, GPL-3.0, distribuída sem modificações.
- Workflow baixa a versão oficial, extrai a pasta com manifest.json, inclui no pacote Windows e obtém o LICENSE.
- Inicialização WebView2 corrigida para criar CoreWebView2Environment com AreBrowserExtensionsEnabled=true, perfil persistente LocalAppData/Lyravoxen/WebView2 e AddBrowserExtensionAsync.
- A revisão com essa integração ainda precisa de build; build #891 verde refere-se ao protótipo Rust anterior e não valida extensão.
- Próximo passo: validar compilação e bundle; depois confirmar em runtime que a extensão aparece em GetBrowserExtensionsAsync/IsEnabled e testar filtros de página. Atenção: API de extensão existe no WebView2, mas não há ainda confirmação de compatibilidade integral das APIs usadas pelo uBOL.
- Branch feature/offline-library-on-redesign; main intocada. Não solicitar ao usuário que prove novamente presença de anúncios.


## Atualização — 27/11/2026: teste real do uBlock Origin Lite não funcionou

- Usuário testou build #897 e a captura mostra anúncio em vídeo "Aproxime-se de Deus" (1 de 2), anúncio lateral e anúncio patrocinado; portanto resultado negativo.
- Build #897 compilou e empacotou, mas não comprova que a extensão foi ativada nem que suas regras foram aplicadas.
- Código atual chama AddBrowserExtensionAsync mas não confirma com GetBrowserExtensionsAsync, IsEnabled ou diagnóstico de regras. Status da extensão é sobrescrito depois pela mensagem "Player pronto". Painel "81.671 regras / 0 solicitações bloqueadas" mede apenas o bloqueador legado, não uBOL.
- Próxima ação: melhorar diagnóstico e instalação idempotente: consultar extensão já instalada, confirmar ID/nome/IsEnabled, evitar reinstalar, guardar versão/erros/WebView2 Runtime em log local e mostrar estado real no painel. Validar DNR separadamente antes de nova compilação para o usuário.
- Não pedir novas provas; usuário já mostrou anúncios em três capturas e quer avançar. Não declarar bloqueio resolvido.
- Manter este arquivo e MEMORIA_CONTINUA.md sempre atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: nova captura confirma anúncios ainda presentes

- Nova captura do usuário na aba Próxima música, busca "harpa crista 15": anúncio em vídeo Amazon Prime/Blade Runner 2099, marcado "Patrocinado · 2 de 2", duração 0:06 e reprodução em 0:03/0:06; anúncio patrocinado lateral também visível.
- Conclusão: uBlock Origin Lite integrado não resolveu o problema. Não solicitar novas provas.
- Próxima etapa antes de nova compilação: instrumentar GetBrowserExtensionsAsync, confirmar ID/nome/versão/IsEnabled; instalar apenas quando ausente; registrar versão WebView2, caminho e HRESULTs; separar estado real da extensão do contador legado; validar DNR com fixture controlada. Se DNR funcionar e anúncios continuarem, estudar outra solução open source compatível em vez de repetir a mesma abordagem.
- Não declarar proteção eficaz nem pedir novo teste até termos diagnóstico técnico. Build #897 verde apenas para compilação/empacotamento; teste real falhou.
- Manter este arquivo e MEMORIA_CONTINUA.md atualizados. Branch feature/offline-library-on-redesign; main intocada.
# ESTADO ATUAL — RETOMADA PRIORITÁRIA (27/11/2026)

> Leia esta seção antes de continuar. Resumo do estado real; histórico abaixo preservado.

## Decisão atual do usuário
A frente de bloqueio de anúncios do YouTube está **PAUSADA**. O usuário precisa avançar para outras funcionalidades e não quer mais consumir tempo com compilações sem evidência de eficácia. Não prometer remoção de anúncios do YouTube.

## Repositório
- https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/offline-library-on-redesign`
- `main` intacta.
- Build #901 passou, mas não valida eficácia de anúncios.

## Frente de anúncios — estado
- Tentativas feitas: bloqueador por domínios/listas, filtros de endpoints, protótipo Brave adblock-rust e extensão uBlock Origin Lite no WebView2.
- Testes do usuário confirmaram anúncios patrocinados em vídeo e na lateral; objetivo não alcançado.
- Não há garantia técnica de que uBlock Lite ou botão de controle remova anúncios in-stream/first-party do YouTube.
- Ideia sugerida pelo usuário: botão redondo uBlock abaixo do controle de tema na aba Próxima música.
- Um botão pode controlar habilitar/desabilitar uma extensão que esteja instalada no WebView2, mas isso não equivale a bloquear anúncios. **Não implementar como indicador de proteção eficaz.**
- Nenhum botão foi implementado nesta decisão.
- Preservar código experimental; não apagar ou reverter sem necessidade.
- Estado: PAUSADO até existir solução com evidência técnica suficiente.

## Outras implementações existentes
- Biblioteca Offline com pasta configurável e subpastas Musicas/Letras/Dados/Temporarios.
- Arquivo independente de letras/sincronizações e recuperação por ID/URL.
- Integração de armazenamento com Pedidos; importação MP3/WAV e fluxo para URL direta autorizada.
- Retenção configurável 5/7/14/30 dias.
- Barra global de reprodução offline e seleção visual em listas.
- Redesign de Pedidos recebidos e Controle pelo celular.
- Ajustes no painel Próxima música e lista da Biblioteca; alguns cenários ainda dependem de validação manual consolidada.

## Próxima ação
Perguntar/seguir a próxima funcionalidade do Lyravoxen que o usuário deseja priorizar. Não voltar à frente de anúncios por iniciativa própria. Manter `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` atualizados após mudanças significativas.

## Regras
- Não pedir provas já fornecidas.
- Distinguir implementado, compilado, testado e aprovado.
- Não entregar builds intermediários como se fossem finais.
- Não alterar `main` sem autorização.
- Preservar o histórico abaixo desta seção.

---
---

# Lyravoxen — Registro de retomada
**Atualizado em:** 26/11/2026  
**Branch:** `feature/offline-library-on-redesign`  
**Commit de referência:** `0f5b591aa417c408cc7ca55df43096ae26043130`

## Objetivo imediato
Consolidar as correções da aba **Próxima música**, o fluxo real de mídia offline e a documentação, antes de pedir uma única rodada de testes manuais ao usuário.

## Evidências recebidas do usuário
Foram recebidas duas capturas de tela em 26/11/2026.

### 1. Aba Próxima música
- O painel lateral esquerdo ainda apresenta barra de rolagem vertical.
- Os controles de preparar, confirmar/verificar, proteção, permitir, voltar/avançar, atualizar/copiar link e fontes continuam ocupando espaço vertical e parte das opções fica abaixo da área visível.
- Pedido do usuário: reorganizar os controles em layout compacto/minimalista, mantendo as ações necessárias visíveis sem rolar.
- Restrição: não reduzir a área útil do navegador/WebView2 nem prejudicar pesquisa, abas e reprodução.

### 2. Botão “Baixar offline” nos Pedidos
- A ação atual abre uma caixa de diálogo para escolher um arquivo MP3/WAV já existente.
- O usuário esperava que o botão baixasse a mídia da fonte autorizada e a salvasse automaticamente na Biblioteca Offline, sem abrir um seletor de arquivo para localizar algo.
- Correção de produto necessária: distinguir claramente **Baixar de URL direta autorizada** de **Importar arquivo MP3/WAV local**. A importação local deve continuar disponível como alternativa.
- Ao baixar de uma URL direta autorizada, salvar em armazenamento do Lyravoxen, validar tipo MIME/extensão/tamanho/timeout, calcular hash, evitar duplicatas e associar a cópia à identidade exata do pedido/gravação.
- Se o pedido contiver somente URL do YouTube, preservar URL/ID e explicar que o link por si só não fornece um arquivo offline autorizado. Não implementar extração de áudio, DRM bypass ou contorno de restrições da plataforma.
- Ao preparar/tocar novamente, priorizar a cópia local vinculada à versão exata e não procurar correspondência apenas pelo título.

## CI concluído — execução 45874275889
**Status:** sucesso em 26/11/2026.  
**Branch:** `feature/offline-library-on-redesign`  
**SHA:** `0f5b591aa417c408cc7ca55df43096ae26043130`

Jobs aprovados:
- `cloud-worker-tests`: sucesso.
  - Check Help coverage
  - Extract and test Cloudflare Worker
  - Install Playwright Chromium
  - Test mobile remote page
- `build`: sucesso.
  - Restore e Build .NET
  - Test cue timeline
  - Pacote portátil ZIP
  - Instalador Inno Setup
  - Upload dos artefatos

Artefatos gerados:
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15144741646`
- `Lyravoxen-Windows-x64-portable` — artifact ID `15144651792`
- `Lyravoxen-Windows-x64` — artifact ID `15143443015`

A execução comprova build e testes automatizados indicados acima. **Não comprova** inspeção visual em diferentes resoluções, reprodução real offline, nem download de áudio por URL.

## Decisões e restrições preservadas
- Não fazer merge na `main` sem aprovação explícita.
- Não pedir ao usuário para instalar builds intermediários.
- O usuário só fará uma rodada manual quando o conjunto estiver consolidado.
- Manter o app leve e preservar o redesign aprovado.
- Preservar histórico, letras, metadados, URLs e identidade exata das gravações.
- Manter importação manual MP3/WAV.
- Não prometer remoção de anúncios first-party/in-stream do YouTube.

## Checklist de trabalho
### A fazer
- [ ] Inspecionar e reorganizar o painel esquerdo de Próxima música para remover a necessidade de rolagem, sem clipping.
- [ ] Manter editor/prévia/navegador com áreas úteis preservadas.
- [ ] Implementar download de URL direta de áudio autorizada, separado da importação local.
- [ ] Validar MIME, extensão, tamanho, timeout, hash, deduplicação e mensagens de erro.
- [ ] Garantir que o arquivo baixado seja reproduzido offline pelo fluxo de preparar/tocar a próxima música.
- [ ] Implementar/validar expiração automática enquanto o app estiver aberto, apagando somente o arquivo e preservando ficha/letra/metadados.
- [ ] Revisar proteção do navegador e exceção “Permitir neste site”.
- [ ] Atualizar Ajuda e “Novidades desta versão”.
- [ ] Executar build, testes automatizados e verificações estáticas/visuais possíveis.
- [ ] Gerar uma única compilação consolidada para a rodada manual do usuário.

### Feito e confirmado
- [x] Capturas de tela analisadas e problemas reproduzidos visualmente no relato.
- [x] Run `45874275889` terminou com sucesso.
- [x] Artefatos Windows x64, portátil e instalador foram gerados.
- [x] Testes do Worker, página remota mobile e cobertura da Ajuda passaram no run citado.

### Testes manuais — somente após consolidação
- [ ] Próxima música: verificar que todos os controles necessários ficam visíveis sem rolagem.
- [ ] Próxima música: verificar pesquisa, abas e reprodução no navegador.
- [ ] Pedidos: testar URL direta autorizada e confirmar download/salvamento automático.
- [ ] Pedidos: testar URL apenas do YouTube e confirmar mensagem transparente sem falsa indicação de download.
- [ ] Pedidos: importar arquivo MP3/WAV local como alternativa.
- [ ] Preparar/tocar: desligar internet e confirmar reprodução da cópia local exata.
- [ ] Biblioteca Offline: conferir validade e preservação de letras/metadados após expiração.
- [ ] Proteção: alternar proteção e exceção de domínio sem quebrar sites necessários.

## Próxima ação
Continuar diretamente na branch `feature/offline-library-on-redesign`, inspecionando os XAML e serviços existentes antes de alterar. Não pedir nenhuma ação ao usuário agora. Atualizar este registro e `MEMORIA_CONTINUA.md` após mudanças significativas.


## Atualização após as capturas — 26/11/2026
- Alterado o painel esquerdo da aba Próxima música no commit 7580049ac07b6096e1b86fd602bb8716541df236.
- Removido o ScrollViewer que permitia rolagem vertical; os controles foram reorganizados em grade compacta, com botões de menor altura/padding e fontes menores. As ações de proteção, navegação, atualização, copiar link, fontes e abas foram mantidas.
- A coluna direita que contém o navegador/WebView2 foi preservada sem alteração intencional de largura/estrutura.
- Workflow acionado automaticamente pelo push: 45875746475 (status queued no último acompanhamento). Não instalar/testar até o CI terminar e até a rodada consolidada.
- A alteração visual ainda precisa passar por build e inspeção real; não declarar como validada visualmente antes disso.

## Registro documental
- Arquivo completo de retomada: este arquivo, mantido no repositório.
- Histórico cronológico: MEMORIA_CONTINUA.md atualizado no commit 8a115be77d78aab91945537d425a7b8c6bc65134.
- Cópia local para o usuário: RETOMADA_ATUAL_LYRAVOXEN.md.


## Pacote único de correções solicitado — 26/11/2026

O usuário pediu que as correções abaixo sejam tratadas como um único bloco integrado, sem entregas ou testes fragmentados. Nenhuma dessas tarefas deve ser considerada concluída apenas por estar planejada.

### A. Navegador com proteção contra anúncios e rastreadores
- O usuário já havia solicitado que o navegador interno se comporte de forma semelhante a um navegador com proteção, reduzindo anúncios intrusivos, pop-ups e rastreadores.
- A proteção atual baseada em listas/domínios e a exceção Permitir neste site foram relatadas como não funcionando corretamente; precisam ser investigadas, corrigidas e testadas.
- Melhorar bloqueio de anúncios e rastreadores de terceiros, pop-ups e redirecionamentos indesejados, mantendo exceções por site e controles claros de ligar/desligar proteção.
- Preservar compatibilidade com YouTube, pesquisa, login, abas, sites de letras, downloads autorizados e reprodução WebView2.
- Limite técnico a comunicar: não prometer bloqueio de anúncios first-party/in-stream servidos pelo próprio YouTube ou pela mesma origem do conteúdo. Não quebrar player ou APIs essenciais para tentar removê-los.
- Incluir explicação honesta na Ajuda sobre o que a proteção bloqueia, o que pode permanecer e como permitir um site.

### B. Painel da aba Próxima música
- Corrigir a rolagem vertical do painel lateral esquerdo, deixando os comandos principais acessíveis sem rolar.
- Usar botões minimalistas/compactos e reorganização em grade, sem cortar comandos.
- Preservar integralmente a área útil do navegador/WebView2, pesquisa, abas e reprodução.
- A primeira alteração visual foi enviada no commit 7580049ac07b6096e1b86fd602bb8716541df236; ainda depende do CI e inspeção visual real.

### C. Sistema único de Biblioteca Offline — Pedidos e Biblioteca
O usuário confirmou que o mesmo problema do botão Baixar offline dos Pedidos também ocorre na aba Biblioteca Offline: a ação abre seletor/pesquisador de arquivos ou pastas e não salva a mídia na Biblioteca como esperado. Corrigir ambos os pontos com um único serviço central.

**Pedidos**
- Baixar URL direta de arquivo de áudio autorizada e salvar automaticamente no armazenamento interno do Lyravoxen, sem pedir pasta de destino nem abrir seletor de arquivo de origem.
- Associar o arquivo ao pedido e à identidade exata da gravação/versão.
- Se a URL for apenas do YouTube, preservar URL/ID e informar que não há arquivo offline autorizado disponível; não extrair áudio nem contornar restrições da plataforma.

**Biblioteca Offline**
- A ação para adicionar/preparar mídia offline deve salvar a cópia no armazenamento interno do Lyravoxen e registrar o item na coleção/pasta selecionada.
- Não abrir seletor de pasta de destino no fluxo normal de download/salvamento.
- Manter ação separada Importar MP3/WAV para selecionar um arquivo já existente no computador; após selecionar, copiar para o armazenamento interno e criar/atualizar o registro da Biblioteca.

**Serviço comum e critérios técnicos**
- Um diretório interno padrão, criação automática de pastas, registro persistente, progresso/estado e mensagens claras.
- Validar protocolo, MIME, extensão, tamanho máximo e timeout para URL direta autorizada.
- Calcular hash e deduplicar sem confundir gravações ou tons diferentes; nunca casar somente pelo título.
- Unificar metadados e prazo de expiração (5, 7, 14 ou 30 dias), limpeza automática enquanto o app estiver aberto e após reinicialização.
- Expiração remove somente o arquivo local; preservar ficha, letra, histórico, metadados e link.
- Garantir que preparar/tocar use a cópia local exata, inclusive após reiniciar o app e sem internet.

### D. Documentação, testes e entrega
- Atualizar Ajuda e Novidades da versão para navegador/proteção, Pedidos, Biblioteca, importação, download e limites.
- Atualizar MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md cronologicamente.
- Rodar build e testes automatizados; fazer inspeção estática e visual possível; não afirmar teste manual que não ocorreu.
- Só depois entregar uma única compilação consolidada e um checklist de testes para o usuário.
- Não solicitar instalação de builds intermediários e não fazer merge na main sem aprovação explícita.

### Checklist integrado de aceitação
- [ ] Próxima música: comandos principais visíveis sem rolagem e sem clipping; navegador mantém tamanho útil.
- [ ] Navegador: proteção liga/desliga; bloqueio de terceiros/pop-ups funciona; Permitir neste site cria exceção efetiva; YouTube/pesquisa/login/abas/letras/reprodução continuam funcionais.
- [ ] Navegador: Ajuda explica limites de anúncios first-party/in-stream do YouTube.
- [ ] Pedidos: URL direta autorizada baixa e salva automaticamente na pasta interna.
- [ ] Pedidos: URL somente YouTube não é falsamente apresentada como arquivo baixado; URL/ID permanecem vinculados.
- [ ] Biblioteca: adicionar mídia registra e salva automaticamente na coleção selecionada, sem pedir pasta de destino.
- [ ] Biblioteca: importar MP3/WAV seleciona origem, copia para armazenamento interno e cadastra o item.
- [ ] Pedidos e Biblioteca usam o mesmo serviço, hash/deduplicação, metadados e validade.
- [ ] Reprodução da cópia correta funciona offline e após reiniciar o app.
- [ ] Expiração remove apenas mídia e preserva registros/letras/metadados.
- [ ] Ajuda, Novidades, testes CI e build consolidado aprovados.


## 26/11/2026 — Correção do erro de cobertura da Ajuda
- Erro reportado pelo usuário: `tests/help_coverage.py` falhou porque o botão `Permitir site` não era citado literalmente na Ajuda.
- Atualizado `MainWindow.Help.cs` para documentar o rótulo exato `Permitir site`, seu alias `Permitir neste site` e os passos para criar exceção persistente e recarregar a página.
- A validação local do conteúdo atual encontrou zero rótulos ausentes na comparação textual executada nesta sessão. O resultado oficial será o workflow do GitHub após o commit.
- Commit da correção: `4e70f3846631deac46ba686082e4f183516ccbbb`.
- O build completo ainda não foi declarado pronto. O próximo passo é conferir o workflow acionado por esse commit e corrigir qualquer falha antes de solicitar teste manual.

## Observação funcional importante sobre Biblioteca Offline
- Inspeção do código confirmou que `ImportAudio_Click` abre `OpenFileDialog` para escolher um arquivo-fonte MP3/WAV e depois copia o arquivo para `%LOCALAPPDATA%/Lyravoxen/Media`, cria `LibraryVideo` offline e chama `SaveLibrary`. Esse seletor é de origem do arquivo, não de destino. O fluxo de URL direta ainda não existe na Biblioteca; `AddCurrentVideoToFolder_Click` guarda apenas link/ID e letra, sem baixar mídia.
- Em Pedidos, `ImportOfflineForRequest` também abre seletor de arquivo-fonte, copia para a pasta interna e associa ao pedido; não é download da URL do pedido.
- Para atender ao pedido do usuário, o pacote deve tornar explícito o fluxo: URL direta autorizada = download automático; arquivo local = selecionar origem e copiar automaticamente para a biblioteca interna; link YouTube isolado = não oferecer falso download nem extrair áudio.


## Continuação executada — 26/11/2026

### Estado atual da implementação
- Branch preservada: `feature/offline-library-on-redesign`. A `main` não foi alterada.
- Criado o projeto compartilhado `src/Lyravoxen.Offline`, sem dependência de WPF, para permitir testes funcionais multiplataforma.
- Implementado `OfflineMediaService` para download de URLs diretas autorizadas e importação local MP3/WAV:
  - limite padrão de 50 MB, timeout de 45 segundos, cancelamento e remoção de arquivos temporários após falha;
  - validação HTTP/HTTPS, MIME quando informado, extensão e assinatura MP3/WAV;
  - validação DNS/IP público, bloqueio de redes privadas e redirecionamentos limitados; conexão usa o IP público validado para reduzir risco de DNS rebinding;
  - hash SHA-256 e deduplicação por conteúdo;
  - links do YouTube são recusados como fonte de arquivo de áudio.
- Aba Pedidos: URLs diretas de áudio são baixadas; links somente do YouTube explicam a limitação e oferecem seleção de arquivo autorizado local. A cópia é associada ao pedido e à Biblioteca.
- Biblioteca: aceita URL direta ou importação local. Adicionado editor de título, intérprete e letra na própria aba Biblioteca, sem depender da aba Cadastrar letras. A sincronização existente é preservada.
- Pastas distintas podem referenciar a mesma mídia deduplicada sem duplicar os bytes.
- Expiração: limpeza a cada minuto e na inicialização. O arquivo só é excluído quando não há outra referência ativa na Biblioteca ou em Pedidos; fichas, letras e metadados permanecem.
- Aba Próxima música: painel de comandos reorganizado em layout compacto, mantendo a coluna do navegador/WebView2.
- Proteção: política de bloqueio extraída para componente puro e testável. Os domínios protegidos do YouTube/Googlevideo permanecem permitidos; domínios de anúncios podem ser bloqueados e exceções do usuário são respeitadas.

### Testes automatizados adicionados
Projeto: `tests/Lyravoxen.OfflineTests`.
- Importação local WAV e MP3.
- Download direto WAV e MP3 com respostas HTTP controladas.
- Hash/deduplicação e preservação dos bytes.
- Recusa de YouTube como fonte de áudio.
- Bloqueio de DNS privado e redirecionamento para rede privada.
- Redirecionamento HTTPS permitido, limite de tamanho e recusa de HTML.
- Política do navegador: preservar YouTube/googlevideo, bloquear domínio de anúncio, respeitar exceções e evitar correspondência parcial.
- Expiração: preservar arquivo ainda referenciado por outra pasta ou pedido e permitir excluir quando não houver referências.

### Evidência de CI
- Run `45888141360`, commit `1c888e98`: job `cloud-worker-tests` concluído com sucesso. Serviço offline, cobertura da Ajuda, C# static checks, testes do Worker e página remota mobile aprovados. O teste offline nessa revisão cobria os fluxos de WAV, URL direta, redirecionamento, limite de tamanho e política do navegador; ainda não incluía os testes de expiração e MP3 acrescentados depois.
- Run `45887612874`, commit `5003f831`: jobs `cloud-worker-tests` e `build` concluídos com sucesso. A compilação Windows confirmou a integração inicial do serviço com Pedidos/Biblioteca e o timer de expiração, mas ocorreu antes do editor da Biblioteca e da compactação final da aba Próxima música. Não é a compilação final desta rodada.
- Run `45888415155`, commit `2b9f8418`: no último acompanhamento, o teste offline, cobertura da Ajuda, C# static checks e testes do Worker estavam aprovados; Playwright / teste mobile ainda estava em execução. Esse run contém os testes adicionais de MP3 e política de expiração. Aguardar conclusão antes de liberar build.

### Limitações que ainda impedem declarar pronto
- Os testes de mídia usam arquivos sintéticos e handlers HTTP controlados; ainda não comprovam reprodução real de MP3/WAV pelo MediaElement do Windows nem download contra diferentes servidores externos.
- A política do bloqueador está testada, mas ainda falta teste de integração com WebView2 real confirmando que a pesquisa, login e reprodução do YouTube permanecem funcionais e que a exceção “Permitir site” funciona em navegação real.
- A nova disposição da aba Próxima música foi validada por XAML/build, mas ainda requer inspeção visual em uma janela real e em diferentes resoluções.
- A execução Windows `45887612874` é evidência de build intermediário, não da versão final com o editor e o layout compactado.
- O workflow contém cron diário `17 10 * * *`, mas GitHub Actions executa `schedule` somente a partir da branch padrão. Como não foi autorizado merge na `main`, a rotina diária ainda não está ativa para esta branch. Os testes continuam sendo executados a cada push e podem ser acionados manualmente pela interface do GitHub.

### Próximas ações
1. Aguardar o término do run `45888415155` e conferir os logs completos dos 21 testes funcionais.
2. Fazer uma compilação Windows consolidada com todas as alterações atuais; corrigir qualquer falha de build e repetir.
3. Atualizar este registro com o SHA final, os jobs e os artefatos reais.
4. Só então preparar a única compilação para a rodada de testes do usuário, com checklist específico de navegação real, reprodução offline, expiração e editor da Biblioteca.
5. Não fazer merge na `main` sem aprovação explícita.


## Resultado da compilação consolidada — 26/11/2026

<badge color="success">CI e build Windows aprovados</badge>

- Workflow: [45889091270](https://github.com/jabesguitar/Lyravoxen/actions/runs/45889091270)
- SHA validado: `76e1f018a9e84c65505de05064eb50534ae0cd86`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - 21 verificações do serviço offline e políticas de navegador/expiração.
  - Cobertura da Ajuda: sucesso.
  - C# static checks: sucesso.
  - Cloudflare Worker tests: sucesso.
  - Playwright Chromium / mobile remote page: sucesso.
- Job `build`: sucesso.
  - Geração de ícone e splash compacta: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.

### Artefatos desta compilação
- `Lyravoxen-Windows-x64` — artifact ID `15150797165` — 76,260,202 bytes.
- `Lyravoxen-Windows-x64-portable` — artifact ID `15150578815` — 76,294,856 bytes.
- `Lyravoxen-Installer-Windows-x64` — artifact ID `15150673234` — 53,834,443 bytes.
- Os três artefatos constavam como disponíveis e não expirados no momento da consulta.

### Correção realizada durante a compilação
- A primeira tentativa completa falhou por uma referência ambígua a `HorizontalAlignment.Right` no editor da Biblioteca.
- Corrigido para `System.Windows.HorizontalAlignment.Right`.
- A compilação seguinte no SHA acima passou por completo.

### Situação para a rodada única do usuário
- A compilação Windows consolidada foi gerada e está disponível nos artefatos do workflow.
- Ainda não há comprovação manual em um PC com WebView2 real de anúncios, pesquisa/login/reprodução do YouTube; a política de bloqueio foi testada isoladamente.
- A reprodução real de MP3/WAV offline e o comportamento visual do editor/layout em diferentes resoluções também dependem da validação manual no computador anfitrião.
- Não fazer merge na `main` sem aprovação explícita.
- Rotina diária: cron está no workflow da branch, mas GitHub Actions só dispara `schedule` na branch padrão. Como a `main` permanece intacta, os testes diários ainda não estão ativos; o CI roda a cada push e pode ser iniciado manualmente pela interface do GitHub.

### Próxima ação
Entregar ao usuário esta única compilação consolidada e o checklist manual final. Se os testes manuais forem aprovados, registrar a aprovação antes de considerar merge na `main`.


## Revisão corretiva — Pedidos, Biblioteca Offline e anúncios — 26/11/2026

### Solicitações do usuário
- A aba Próxima música ainda mostra anúncios no início do vídeo.
- Pedidos e Biblioteca Offline não estavam concluindo o fluxo esperado para links do YouTube; o usuário relatou dificuldade em baixar, salvar em pasta e renomear/organizar músicas.
- Exibir IP/endereço de origem de quem usa o formulário público, com bloqueio e desbloqueio para reduzir spam/sabotagem.
- Fazer uma única revisão ampla e uma única rodada manual, sem builds vazios intermediários.

### Limites técnicos e de plataforma
- Não implementar extração de áudio do YouTube nem contorno de anúncios/restrições. O player incorporado pode exibir anúncios servidos pela própria origem do YouTube; o bloqueador de domínios de terceiros não garante removê-los.
- Para offline, são suportados: arquivo MP3/WAV local autorizado ou URL HTTPS direta que entregue o arquivo de áudio. URL de página do YouTube não é URL direta de áudio.
- MAC não é disponibilizado ao servidor quando alguém acessa um site pela internet; o Worker pode registrar o IP público fornecido pelo Cloudflare. Não exibir campo MAC fictício.
- O código do Worker foi atualizado na branch, mas o serviço em produção `lyravoxen-pedidos.ferkt319.workers.dev` não foi implantado por esta sessão: não há conexão autorizada com a conta Cloudflare. Para ativar IP/rate-limit na URL pública, é necessária uma implantação única do novo código pelo painel Cloudflare. Pedidos antigos, criados antes do Worker novo, podem não ter IP.

### Implementações desta rodada
- Worker Cloudflare:
  - captura e armazena IP público `CF-Connecting-IP` junto com texto e horário do pedido;
  - bloqueio/desbloqueio autenticado por IP via `/bloqueios`;
  - limite básico de 5 envios por IP por janela de 10 minutos, além da fila global de até 150 pedidos;
  - aviso no formulário sobre registro do IP público e horário para prevenção de abuso, esclarecendo que MAC não é coletado;
  - documentação orienta a atualizar o Worker existente sem recriar KV ou trocar `ADMIN_TOKEN`.
  - KV é eventualmente consistente; o rate-limit no Worker é proteção básica. Para ataques concorrentes/coordenados, complementar com regra Rate Limiting no Cloudflare.
- App Pedidos:
  - sincroniza a lista de bloqueios remotos quando abre a janela;
  - exibe IP público por pedido quando o Worker atualizado o fornece;
  - oferece Bloquear este IP / Desbloquear este IP e Atualizar bloqueios da internet;
  - se IP vier vazio, avisa que o Worker público pode estar desatualizado;
  - normaliza e valida endereços IP ao cadastrar bloqueios.
- Biblioteca:
  - importar URL direta que falhe agora oferece selecionar arquivo MP3/WAV local;
  - colar URL do YouTube apresenta explicação e abre diretamente o seletor de arquivo autorizado;
  - botão de importação continua aceitando múltiplos MP3/WAV;
  - seleção de destino ao salvar pedido offline; não fixa tudo numa pasta genérica;
  - novos comandos Mover para outra pasta e Remover desta pasta (o segundo preserva o arquivo de áudio);
  - seletor permite criar nova pasta;
  - busca inclui título, intérprete e compositor;
  - renomear pasta valida nomes duplicados;
  - adicionar vídeo atual à pasta usa identidade exata (ID do vídeo ou caminho da mídia offline), preservando metadados;
  - SaveLibrary agora retorna sucesso/falha; operações críticas não exibem sucesso falso quando a persistência falha.
- Ajuda atualizada para os novos botões e comportamento.

### Validação final
- Workflow: [45894030900](https://github.com/jabesguitar/Lyravoxen/actions/runs/45894030900)
- SHA: `4f39f92562b6eb470b16be1d3513e9d1ecbe8543`
- Branch: `feature/offline-library-on-redesign`
- Job `cloud-worker-tests`: sucesso.
  - Serviço offline: 21 verificações aprovadas (MP3/WAV, URL direta, deduplicação, SSRF, redirecionamentos, limite de tamanho, política de anúncios e expiração compartilhada).
  - Worker: 44 testes aprovados, incluindo bloqueio/desbloqueio por IP e rate-limit.
  - Ajuda: cobertura aprovada.
  - C# static checks: aprovados.
  - Formulário público em Chromium: 25 testes aprovados.
  - Página mobile em Chromium: 112 testes aprovados.
- Job `build`: sucesso.
  - Ícone e splash: sucesso.
  - Restore e `dotnet publish` Windows x64: sucesso.
  - Cue timeline tests: sucesso.
  - ZIP portátil: sucesso.
  - Instalador Inno Setup: sucesso.
  - Upload dos três artefatos: sucesso.
- Artefatos gerados:
  - `Lyravoxen-Windows-x64`: ID `15153435863`, 76,266,769 bytes.
  - `Lyravoxen-Windows-x64-portable`: ID `15153276186`, 76,302,238 bytes.
  - `Lyravoxen-Installer-Windows-x64`: ID `15153231348`, 53,845,674 bytes.
  - Expiração prevista dos artefatos: 24/02/2027.
- `main` continua no SHA `2051135a6e4915c13dda5730fa0248ed7dbcfe2f`; não foi alterada nem recebeu merge.

### Limitações ainda abertas
- Anúncios in-stream/first-party do YouTube continuam fora do alcance garantido do bloqueador; não prometer reprodução YouTube sem anúncios.
- O Worker em produção precisa ser atualizado manualmente uma única vez para IP e bloqueios remotos aparecerem nos pedidos futuros.
- Testes automatizados de mídia usam fixtures sintéticas e servidor HTTP controlado; reprodução real via WebView2/MediaElement e navegação real no PC anfitrião ainda exigem validação do usuário.
- O pacote está pronto para uma única rodada manual no PC anfitrião; não pedir testes de builds intermediários.

### Próxima ação
1. Usuário instala a versão consolidada.
2. Uma única implantação do Worker atualizado no Cloudflare, mantendo namespace KV e segredo existentes.
3. Uma única rodada manual com MP3/WAV real, salvar/mover/renomear, pedido público com IP e navegação YouTube.
4. Registrar os resultados antes de qualquer merge na `main`.

## 27/11/2026 — Esclarecimento do requisito de mídia offline do YouTube

### Solicitação e justificativa do usuário
- O usuário esclareceu que insiste no YouTube porque muitas gravações necessárias não existem em outras fontes, especialmente versões específicas de playback.
- Exemplos citados: mesma música em meio tom abaixo, dois tons abaixo e outras tonalidades/arranjos preparados por terceiros.
- Para o evento, não basta encontrar outra gravação com o mesmo título: precisa ser exatamente a versão selecionada, preservando tom, arranjo e identidade do vídeo.
- Objetivo operacional: ter previamente uma cópia local utilizável quando faltar energia ou internet, sem comprometer a continuidade do evento.
- Restrição de custo reafirmada: solução gratuita, sem APIs ou assinaturas pagas adicionais.

### Decisão de produto / interpretação
- Preservar o vínculo exato entre item de repertório e gravação: YouTube videoId + URL original + metadados/descrição da versão (ex.: -1 semitom, -2 tons, playback).
- Não substituir automaticamente uma gravação por outra que tenha o mesmo título.
- A interface deve distinguir claramente: disponível online, arquivo offline pronto, fonte não baixável diretamente e requer arquivo autorizado.
- O requisito do usuário é continuidade offline da versão exata, não apenas cache de letras ou link.

### Limite e alternativas técnicas
- Sites de terceiros que aceitam URL do YouTube normalmente extraem ou convertem o fluxo de mídia; o fato de existirem não significa que o Lyravoxen possa reproduzir essa técnica ou que ela seja estável/segura/permitida.
- Não implementar extração de streams protegidos, DRM bypass, nem contorno de anúncios/restrições do YouTube.
- YouTube Premium/offline mantém a mídia no ambiente oficial do YouTube e não disponibiliza um MP3/WAV comum para o Lyravoxen acessar como arquivo local.
- Caminhos gratuitos viáveis para manter a gravação exata: arquivo fornecido pelo próprio criador/intérprete/autor do playback; link direto de download disponibilizado oficialmente; arquivo MP3/WAV que o usuário já possua e tenha direito de usar; ou gravação/produção própria autorizada.
- O fluxo do Lyravoxen deve permitir anexar/importar essa cópia ao item já cadastrado no YouTube, preservando o videoId como referência da versão e o hash do arquivo como identidade da cópia local.
- Se não houver arquivo autorizado, manter o link exato para reprodução online pelo player oficial e informar que ainda não há cópia offline; não declarar “Baixado” quando só foi salvo o link.

### Pendência
- Avaliar UX para associar um arquivo offline ao item do YouTube sem perder título, intérprete, autor, tom e videoId; permitir que o operador escolha explicitamente qual gravação/arquivo corresponde à versão selecionada.
- Testar reprodução offline real dessa cópia local, com internet desligada, antes de declarar o fluxo aprovado.

## 27/11/2026 — Confirmação do fluxo desejado para “Baixar offline” e retenção

### Requisito confirmado pelo usuário
- Na janela **Pedidos**, ao receber um pedido com link do YouTube, deve existir a ação **Baixar offline** no próprio pedido, sem exigir que o operador procure manualmente um arquivo no computador.
- O usuário espera que o download seja iniciado a partir do link recebido e que o arquivo fique guardado localmente para uso no evento, evitando depender de internet/energia.
- O mesmo princípio de armazenamento temporário deve atender à Biblioteca Offline.
- O usuário quer escolher o prazo de retenção dentre as opções já planejadas: **5, 7, 14 ou 30 dias**.
- Ao vencer o prazo, apagar somente o arquivo de mídia local para evitar acúmulo e peso excessivo no computador; preservar pedido, título, link, letra, metadados e histórico.
- A seleção do prazo deve ser clara no fluxo de download/armazenamento; o vencimento precisa ser visível e a limpeza automática deve ser confiável.
- O usuário reforçou que a experiência desejada é pelo link do pedido, sem seletor de arquivos como caminho principal.

### Limite técnico e comportamento honesto
- Um link de página/vídeo do YouTube não é uma URL direta de arquivo MP3/WAV. O serviço de mídia atual rejeita explicitamente hosts YouTube.
- Não implementar extração do fluxo de áudio protegido do YouTube, contorno de DRM ou mecanismos de proteção/anúncios.
- Portanto, não apresentar a ação como se qualquer URL YouTube fosse baixável pelo Lyravoxen. A ação deve verificar a origem e explicar claramente quando o link não fornece um arquivo direto.
- Caminhos compatíveis para obter a cópia exata: URL direta de arquivo publicada para download pelo criador/fornecedor; arquivo fornecido pelo criador; ou arquivo MP3/WAV local que o usuário possua e esteja autorizado a usar. Associar essa cópia ao pedido original, preservando o YouTube videoId e os metadados da versão.
- Não substituir uma versão específica (ex.: meio tom abaixo ou dois tons abaixo) por outra gravação de mesmo título.

### Implementação necessária
- Rever a experiência do botão **Baixar offline**: iniciar tentativa de download direto apenas para fontes que realmente entreguem arquivo de áudio permitido; se a URL for página YouTube, não abrir imediatamente seletor como se o download estivesse acontecendo. Exibir estado/motivo e oferecer associação de cópia autorizada como alternativa explícita.
- Unificar o serviço de armazenamento entre Pedidos e Biblioteca Offline.
- Registrar por item: caminho local, hash, formato, tamanho, data de armazenamento e data de expiração.
- Aplicar retenção configurável 5/7/14/30 dias; executar limpeza automática na inicialização e periodicamente enquanto o app estiver aberto.
- A limpeza deve remover somente mídia expirada, não registros, letras, metadados, links, histórico ou pastas do usuário.
- Garantir atomicidade do download (arquivo temporário e promoção após validação), validação real MP3/WAV, deduplicação por hash e associação à gravação exata.
- Permitir que o usuário identifique claramente se a música está apenas online ou se a cópia offline está pronta.

### Estado
- [x] Usuário confirmou o fluxo pretendido e as opções de retenção 5, 7, 14 e 30 dias.
- [ ] Ajustar UI e lógica de Baixar offline nos Pedidos para distinguir link YouTube de URL direta de arquivo.
- [ ] Unificar cache temporário de Pedidos e Biblioteca Offline.
- [ ] Implementar/testar retenção e limpeza automática, preservando metadados.
- [ ] Validar reprodução offline da cópia exata com internet desligada.

## 27/11/2026 — Auditoria de continuidade antes da finalização consolidada

### Verificações já existentes no código
- A limpeza de cópias offline expiradas já está implementada em `MainWindow.xaml.cs`:
  - é executada durante `LoadLibrary()`;
  - timer de limpeza dispara a cada minuto enquanto o app está aberto;
  - remove referências expiradas da Biblioteca e dos Pedidos, preservando título, URL, letra e metadados;
  - só apaga os bytes quando nenhum item restante referencia o mesmo caminho;
  - persiste alterações em biblioteca e pedidos.
- `OfflineExpiryPolicy.CanDelete` e testes existentes cobrem preservação de arquivos ainda referenciados e remoção de arquivos sem referências.
- Portanto, retenção/limpeza não deve ser reescrita sem necessidade. A tarefa é validar cenários reais de prazo 5/7/14/30, reinício do app, arquivo compartilhado e falha de exclusão.
- O serviço central `OfflineMediaService` já aceita download HTTP(S) de MP3/WAV direto, com limite, validação de conteúdo, redirects limitados, proteção contra destinos privados, hash e deduplicação.
- A UI dos Pedidos ainda direciona links YouTube para seletor de arquivo local e apresenta a mensagem de que não extrai áudio. Essa é a razão concreta da experiência não corresponder ao pedido do usuário de baixar a partir do link YouTube.
- Os testes offline atuais verificam download direto MP3/WAV, importação local, recusa explícita de YouTube, SSRF, redirects, tamanho, HTML, deduplicação, política do navegador e expiração por referência.
- O teste de Worker já verifica envio com cabeçalho `CF-Connecting-IP`, persistência do IP, criação/listagem de bloqueio, bloqueio de novo pedido e desbloqueio.

### Limites operacionais
- O Worker gerado no código atual implementa `GET /bloqueios`, `POST /bloqueios` e registro `CF-Connecting-IP`; a tela do usuário recebeu 404 e IP ausente, evidência de Worker publicado antigo.
- Não há integração Cloudflare conectada para publicar diretamente o Worker nesta sessão. A atualização do Worker existente permanece dependente de ação no painel Cloudflare; preservar namespace KV `PEDIDOS` e secret `ADMIN_TOKEN`.
- Não implementar extração de áudio/streams protegidos do YouTube nem contorno de anúncios. A ação não pode declarar sucesso quando o link é somente uma página/vídeo.
- O navegador atual usa bloqueio por host e explicitamente não garante remover anúncios in-stream/first-party do YouTube. A auditoria de proteção deve manter compatibilidade do player e não prometer equivalência total ao Brave.

### Próxima execução consolidada
1. Priorizar a correção operacional do Worker e preparar instrução única de atualização, sem recriar recursos Cloudflare.
2. Revisar a UI de “Baixar offline” para não abrir seletor como se estivesse baixando do YouTube; manter tentativa de URL direta de áudio e alternativa explícita de associar arquivo autorizado à gravação exata.
3. Revisar o cache automático na Biblioteca e o vínculo com as faixas preparadas/projetadas; não baixar mídia de páginas YouTube por extração protegida.
4. Adicionar testes adicionais de retenção (5/7/14/30), limpeza após reinício, arquivo compartilhado entre pedido e biblioteca e ausência de perda de metadados.
5. Auditar proteção WebView2 e testes de regressão para navegação, pesquisa e reprodução.
6. Rodar workflow completo e gerar uma única compilação consolidada; pedir uma única rodada de testes manuais do usuário.

### Estado desta auditoria
- [x] Confirmada existência de limpeza automática a cada minuto e na carga da biblioteca.
- [x] Confirmada política de não excluir arquivos ainda referenciados.
- [x] Confirmados testes automatizados do Worker para IP/bloqueio/desbloqueio.
- [x] Confirmado que a UI atual não faz download de link YouTube; oferece importação local.
- [ ] Ampliar testes de retenção e integração de mídia.
- [ ] Atualizar Worker em produção no Cloudflare.
- [ ] Consolidar correções restantes e gerar build único.

## 27/11/2026 — Verificação do build #810 e testes automatizados

### Execução confirmada
- Workflow: [Windows build #810](https://github.com/jabesguitar/Lyravoxen/actions/runs/45931354035)
- Resultado geral: `completed successfully`.
- Branch: `feature/offline-library-on-redesign`.
- Commit compilado: `9531d4a6c65b89e5fdb3ddef4d9e50d665cf1ea7`.
- Job `cloud-worker-tests`: sucesso.
  - Teste do serviço de mídia offline: sucesso.
  - Cobertura da ajuda: sucesso.
  - Verificações estáticas C#: sucesso.
  - Testes do Cloudflare Worker: sucesso.
  - Testes Playwright do formulário público: sucesso.
  - Testes Playwright da página remota móvel: sucesso.
- Job `build`: sucesso.
  - Restore e publish Windows: sucesso.
  - Teste da linha do tempo: sucesso.
  - ZIP portátil, pasta Windows e instalador: publicados.

### Artefatos disponíveis do #810
- Instalador: `Lyravoxen-Installer-Windows-x64`, artifact ID `15168917805`, SHA-256 `2dd1fa63fa62cc8d9bafe8b4c061adf0a00ecac9d10bab50c72e37819554cc38`.
- Pasta Windows: `Lyravoxen-Windows-x64`, artifact ID `15168088378`, SHA-256 `19a63f08f8c40bd6a7a0c7613e77994e9ffffa012bc6c65ae051432a19132e5b`.
- ZIP portátil: `Lyravoxen-Windows-x64-portable`, artifact ID `15167933847`, SHA-256 `57949e6a49cad49bf204841daff8a9ebaecf695de71615b23ede8f7c38989773`.
- Artefatos expiram em 25/02/2027.

### Conclusão e limite da validação
- Os testes automatizados do código presente no commit #810 passaram.
- Isso não valida ainda o Worker que está efetivamente publicado no endereço Cloudflare do usuário. O endpoint fornecido não pôde ser inspecionado pelo navegador de pesquisa nesta sessão.
- A auditoria do código confirma que o Worker gerado contém rotas autenticadas `GET/POST /bloqueios` e coleta `CF-Connecting-IP`. A versão atualmente publicada pelo usuário já havia apresentado IP ausente/404, logo precisa de atualização manual.
- O próximo bloqueio operacional é publicar o Worker atualizado no Cloudflare existente, mantendo o KV `PEDIDOS` e o secret `ADMIN_TOKEN`. Não criar outro Worker nem apagar o KV.
- Após publicação, testar o formulário de pedido, recebimento do IP, bloqueio e desbloqueio com dois IPs de teste distintos; só então marcar esse fluxo como validado em produção.

### Próxima ação manual
- No Lyravoxen, abrir Pedidos → Pedidos pela internet → Gerar código do serviço (worker.js).
- No Cloudflare, abrir o Worker que atende `lyravoxen-pedidos.ferkt319.workers.dev`, editar o código, substituir pelo worker.js gerado no app e clicar Deploy.
- Preservar bindings e secrets existentes: `PEDIDOS` e `ADMIN_TOKEN`.



## 27/11/2026 — Retomada estrita e ajuste do fluxo YouTube em Pedidos

### Regra vigente
Trabalhar somente em IP/bloqueios, download/Biblioteca Offline e proteção de anúncios na aba Próxima Música. Não alterar o que já funciona, não fazer redesign e não tocar na branch `main`. Esta regra mais recente prevalece sobre pendências antigas de redesign registradas acima.

### Alteração aplicada
- Commit `78e88d6942a578ac4491b94b577fe9185c2b3211`, arquivo `src/Lyravoxen.Desktop/MainWindow.Requests.cs`.
- Para pedidos com URL do YouTube, o botão **Baixar offline** agora explica que o link não é arquivo MP3/WAV baixável diretamente e pergunta se o operador deseja associar um arquivo autorizado que já possua.
- Se responder Não, não abre seletor. Se responder Sim, mantém o fluxo existente de importação/associação ao pedido e Biblioteca.
- URLs não-YouTube continuam tentando download direto. Não houve extração de áudio nem alteração do player.

### Verificações
- Branch confirmada: `feature/offline-library-on-redesign`; comparação com `main`: 222 commits à frente, 0 atrás. Nenhum merge foi feito.
- Build #810 passou antes desta alteração; não conta como validação do commit novo.
- Push nesta branch executa `cloud-worker-tests`; o job Windows `build` só executa em `workflow_dispatch` ou na `main`. Workflow não foi alterado.

### Pendências / próxima ação
- [ ] Conferir CI acionado pelo commit `78e88d6`.
- [ ] Após CI verde, executar build Windows consolidado via workflow manual.
- [ ] Atualizar Worker existente no Cloudflare mantendo KV `PEDIDOS` e secret `ADMIN_TOKEN`; testar IP/bloqueio/desbloqueio em produção.
- [ ] Testar reprodução offline real da cópia autorizada exata.
- [ ] Manter explícito que anúncios first-party/in-stream do YouTube não podem ser garantidamente removidos sem comprometer o player.
- Continuar auditoria da Biblioteca e retenção sem reescrever a limpeza já existente.


## 27/11/2026 — Build consolidado #822 concluído; iniciar rodada única de testes

### Build e CI
- Workflow [Windows build #822](https://github.com/jabesguitar/Lyravoxen/actions/runs/45942283747) concluído com sucesso no commit `eeb1f78d433fe09d46a7448b91023ef3ef256c04`.
- `cloud-worker-tests`: todos os passos passaram, incluindo mídia offline, cobertura da Ajuda, C# estático, Worker, formulário público e página remota móvel.
- `build`: Restore, publish Windows x64, teste da linha do tempo, ZIP portátil, instalador Inno Setup e uploads passaram.
- Correção aplicada após log do usuário: `using System.IO;` nos arquivos `YoutubeAudioDownloadService.cs`, `PermanentLyricsArchive.cs` e `MainWindow.OfflineStorage.cs`.

### Artefatos disponíveis (expiração 25/02/2027)
- Instalador Windows x64 — artifact ID `15173087837`; SHA-256 `98203e478aed295ab6d7b5ed61da3b6462a0d2e20a7486536cde002a2ff03bad`.
- Pasta Windows x64 — artifact ID `15172753278`; SHA-256 `f1dbf9e007935adcdedfb3be252766572f865de75e4e07e57045afba59cd3c12`.
- ZIP portátil — artifact ID `15172354465`; SHA-256 `680ce96f6fd6322f62a574fb9fc832e81fd5946367f7b7291360d84a2e0a838e`.

### Instrução para a rodada manual consolidada
1. Abrir a execução #822 e, na seção Artifacts, baixar `Lyravoxen-Installer-Windows-x64`.
2. Extrair o ZIP baixado e executar `Lyravoxen-Setup-Windows-x64.exe`. Fechar o Lyravoxen antes de instalar. Não precisa baixar os três pacotes; o instalador é o recomendado.
3. Executar a lista abaixo sem apagar a biblioteca atual nem dados anteriores.

### Checklist de testes do usuário
- [ ] Abrir o aplicativo e confirmar que inicia normalmente, sem erro ou tela vazia.
- [ ] Configuração de armazenamento: abrir a opção de pasta da Biblioteca Offline; escolher/criar uma pasta dedicada; confirmar que o app cria `Musicas`, `Letras`, `Dados` e `Temporarios` dentro dela.
- [ ] Cadastro de letra: abrir uma música com letra e cues, salvar, fechar e reabrir; confirmar que letra e sincronização continuam registradas.
- [ ] Arquivo de áudio: associar/importar um MP3 ou WAV autorizado; confirmar que aparece na Biblioteca Offline e reproduz.
- [ ] Persistência: remover somente a cópia de áudio (não apagar a ficha/letra pelo app, se houver essa opção); baixar/importar novamente a mesma gravação; confirmar que a letra continua vinculada.
- [ ] Pedidos recebidos: abrir um pedido e clicar em **Baixar offline**; confirmar a resposta apresentada e que o arquivo fica na pasta configurada. Para link YouTube, anotar a mensagem/resultado exato; não considerar download concluído se não houver arquivo reproduzível.
- [ ] Preparar próxima música: selecionar a cópia offline vinculada ao pedido; desligar a internet; tocar a próxima e confirmar reprodução local da gravação exata.
- [ ] Retenção: conferir a validade selecionada e que a limpeza não apaga letras/metadados; não alterar a data do sistema para simular expiração.
- [ ] Próxima Música: navegar, pesquisar e reproduzir; confirmar que o player continua funcionando com proteção ligada.
- [ ] Proteção de anúncios: registrar se anúncios/trackers são bloqueados; anúncios in-stream do próprio YouTube podem continuar aparecendo e não devem ser considerados falha se o player permanecer funcional.
- [ ] Pedidos pela internet: verificar recebimento dos pedidos e se o IP aparece; conferir bloqueio/desbloqueio somente após atualização do Worker em produção.

### Limites e pendências
- O build #822 prova compilação e testes automatizados, não prova download real do YouTube, reprodução offline no PC nem publicação do Worker Cloudflare em produção.
- O Worker existente ainda precisa receber o código atualizado pelo usuário no painel Cloudflare, preservando binding KV `PEDIDOS` e secret `ADMIN_TOKEN`; não criar outro Worker nem apagar recursos.
- Não fazer merge na `main`. Branch de teste permanece `feature/offline-library-on-redesign`.
- Após o usuário executar os testes, registrar cada resultado (aprovado/falhou/não testado) e corrigir somente o que falhar, sem repetir o checklist inteiro desnecessariamente.


## 27/11/2026 — Melhorias de Biblioteca Offline e reprodução persistente

### Solicitações do usuário
- Destacar visualmente a opção selecionada nas listas de músicas utilizadas (Histórico de vídeos), pastas e músicas da Biblioteca.
- Fazer a reprodução offline continuar ao navegar entre abas, com controles de pausar/retomar, parar, volume e posição.
- Adicionar à Biblioteca Offline um campo para colar link, escolher pasta física de destino e baixar uma faixa individualmente.
- Usuário autorizou colocar as mudanças em prática e concluir a etapa para liberar tempo para outros projetos.

### Implementações enviadas à branch
- MainWindow.xaml: estilo global de ListBoxItem reforça seleção com fundo ciano/azul, borda e brilho; hover distinto. A alteração alcança listas do histórico e biblioteca.
- MainWindow.xaml.cs: handlers de Histórico e Biblioteca deixam de limpar SelectedItem imediatamente, mantendo a seleção visível após carregar/reproduzir.
- LocalAudioPlayer passou de UnloadedBehavior=Stop para Manual, evitando que a navegação de abas ordene explicitamente a parada do áudio.
- Barra global OfflinePlaybackBar adicionada no nível raiz da janela, com identificação da faixa, pausar/retomar, parar, volume e posição.
- PlayLocalAudio atualiza a barra, volume e posição; handlers controlam o MediaElement; timer atualiza o slider; encerramento oculta a barra.
- Biblioteca Offline recebeu campo de URL direta MP3/WAV, seletor de pasta física de destino e botão de download para a coleção selecionada.
- Download manual usa OfflineMediaService existente, que valida mídia direta e grava no destino; o item é registrado na coleção selecionada com retenção 5/7/14/30 dias e persistência na biblioteca.
- Links de página YouTube não são aceitos neste novo campo de download direto; mensagem orienta a importar uma cópia autorizada. Não há bypass de DRM, paywall ou anúncios.

### Commits
- 19536c982776a7c12fab7db6501ecfa8cd6ffd3c — destaque de seleção e barra global de controles no XAML.
- 5075494d10cc20cf2b80824e07aef783091419a6 — handlers de reprodução, pausa, parada, volume e posição.
- b87d62addaa7746017e74dcb6c99e44266d5cf21 — UI de download manual.
- 1e9e37813364f8750dc02d0b55533464b865cdb6 — lógica de download manual e escolha do destino.
- fd6c16f1215dfc49b05175a1c56cc0106e7d64f2 — manter item de histórico/biblioteca selecionado após ação.

### Estado de validação
- Alterações enviadas à branch feature/offline-library-on-redesign; nenhuma alteração na main.
- Ainda não há build Windows posterior a esses commits nem teste real de reprodução ao alternar abas, controles ou download manual.
- Precisa validar XML/XAML, compilação, referências dos handlers e os cenários de reprodução e download. Não declarar concluído até build verde.
- A barra de posição deve ser conferida em uso (sincronização do slider e seek); o destino físico externo à pasta padrão deve ser validado com retenção/limpeza.

### Próxima ação
- Rodar validações estáticas e workflow Windows build na branch. Corrigir qualquer falha de compilação. Depois entregar um único instalador atualizado e checklist curto focado apenas nas três mudanças desta etapa.


## Situação atual — 27/11/2026 (Build #855)

- Build #855 concluído com sucesso: https://github.com/jabesguitar/Lyravoxen/actions/runs/46018345034
- Instalador Windows x64 disponível no artefato `Lyravoxen-Installer-Windows-x64` (ID 15207121706). ZIP portátil: `Lyravoxen-Windows-x64-portable` (ID 15207491300). Artefatos expiram em 25/02/2027.
- Branch: `feature/offline-library-on-redesign`; `main` não foi alterada.
- Próxima etapa: instalar o artefato do build #855 e validar em execução real: (1) música offline continua ao trocar de abas; (2) pausar/retomar/parar/volume/posição; (3) seleção destacada no histórico e na Biblioteca; (4) link direto MP3/WAV, escolha de destino e registro na coleção; (5) retenção e preservação da letra/dados.
- Ainda pendente: publicação/validação do Worker Cloudflare em produção. Os testes automatizados do código passaram, mas produção não foi atualizada por esta execução.
- Não fazer merge em `main` sem autorização expressa.


## Atualização — 27/11/2026: lista da Biblioteca e janela de pedidos

- Corrigida a troca de pastas para limpar o filtro antigo antes de carregar as músicas da coleção selecionada.
- Comandos inferiores da coluna Músicas da coleção limitados em altura com rolagem própria para não ocultar a lista de músicas.
- Janela Pedidos recebidos redesenhada: janela maior, cabeçalho/contador, configurações recolhidas, cards por pedido com conjunto/cantor, título, link e botões de ação legíveis. Botão Copiar link removido dos cards; bloqueio de IP permanece secundário.
- Build #862: https://github.com/jabesguitar/Lyravoxen/actions/runs/46025648719 (em andamento no momento deste registro).
- Próxima etapa: aguardar #862. Se verde, baixar instalador e validar: trocar entre pastas com e sem filtro; conferir lista visível; abrir Pedidos recebidos e conferir cards, texto e botões. Não mexer na main.


## Atualização — 27/11/2026: redesign Controle pelo celular

- Janela Controle pelo celular redesenhada para combinar com Pedidos recebidos: fundo azul-escuro, cartões, QR destacado, endereço legível/copiar, PIN em destaque e botão Gerar novo PIN. Mantidos QR, endereços, PIN e instruções existentes.
- Commit: c4b7796e38dd502c4a276a603987dc0c331be18a.
- Build #866: https://github.com/jabesguitar/Lyravoxen/actions/runs/46029745807 (em andamento).
- Próxima ação: aguardar build. Se verde, baixar instalador único e validar visualmente as telas Biblioteca Offline, Pedidos recebidos e Controle pelo celular. Branch feature/offline-library-on-redesign; não alterar main.

- Observação operacional: o push de documentação cancelou a execução concorrente #866; acompanhar a execução mais recente disparada pelo commit final de documentação antes de liberar o instalador.


## Atualização — 27/11/2026: filtro conservador de endpoints de anúncios YouTube

- Implementada política de requisições que bloqueia caminhos conhecidos `/pagead/` e `/api/stats/ads` em `youtube.com` e subdomínios, além da lista de hosts já existente.
- Preservados API IFrame, páginas normais do YouTube, `googlevideo.com` e exceções de domínio permitidas pelo usuário.
- Testes adicionados para confirmar bloqueio desses endpoints e preservação dos recursos de reprodução.
- Commits: `c026684` (política), `b27d130` (integração WebView2), `c554d1c` (testes).
- Build #870 passou antes dessas alterações, mas não valida os commits novos. Acompanhar a execução disparada pelo commit mais recente.
- Próxima ação: confirmar workflow verde; instalar/abrir o app e testar vários vídeos na aba Próxima música, incluindo início, reprodução contínua, troca de vídeo e carregamento de letras. Registrar se anúncios pré-roll ainda aparecem ou se algum vídeo/player falha.
- Limite conhecido: não é bloqueio garantido de anúncios in-stream/servidos dinamicamente; nenhuma alteração no player principal foi feita.
- Branch `feature/offline-library-on-redesign`; `main` permanece intocada.


## Atualização — 27/11/2026: correção CS0103 BrowserAdBlocker

- Log recebido mostrou nove erros CS0103: `BrowserAdBlocker` não existia no contexto de `MainWindow.xaml.cs`.
- Causa: `BrowserAdBlocker.cs` estava com namespace/classe errados (conteúdo de `BrowserRequestPolicy`), removendo o serviço esperado.
- Serviço restaurado em `Lyravoxen.Services`, com integração ao novo filtro de endpoints YouTube preservada.
- Commit: `bfebc4b14ebba8deea3801cf63e7295d447b53d9`.
- Build #876: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034132906 (em andamento ao registrar).
- Próxima ação: aguardar #876 e, se falhar, abrir logs do job build e corrigir a próxima falha. Avisos CS8602/CS4014 permanecem não fatais e fora do escopo desta correção.
- Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: teste real confirmou anúncios ainda presentes

- Usuário testou a compilação e relatou dois anúncios já na primeira música reproduzida na aba Próxima música.
- Conclusão: filtro pontual por caminhos de anúncio não resolveu pré-roll/in-stream; funcionalidade ainda não atende ao objetivo.
- Build #878 passou: https://github.com/jabesguitar/Lyravoxen/actions/runs/46034192649. Build verde não comprova bloqueio de anúncios.
- Pesquisa de alternativa: estudar integração do motor upstream `brave/adblock-rust` (MPL-2.0), que oferece filtro ABP, bloqueio de rede, cosmético e scriptlets. Não copiar o wrapper ZWebWrap (GPL-3.0-or-later) como um todo.
- Próxima ação: fazer protótipo isolado da integração Rust/C ABI + C# P/Invoke/WebView2; medir compatibilidade, build e impacto em CPUs antigas antes de conectar ao player. Criar testes com URLs/tipos de recurso e testes manuais com YouTube.
- Limite: nem motor ABP/uBO garante identificar anúncios inseridos no mesmo fluxo de mídia do vídeo.
- Nenhuma alteração adicional no código após o teste do usuário. Não mexer na main.


## Atualização — 27/11/2026: correção CS0117 WebSocket

- Build #886 falhou porque o enum WebView2 1.0.2903.40 não define `CoreWebView2WebResourceContext.WebSocket`.
- Removido esse case; os demais tipos de requisição permanecem e recursos sem mapeamento usam `other`.
- Commit: `db889fbb79c6e292a21b9505259e4f22f8256e76`.
- Acompanhar novo workflow. Próximo objetivo: validar compilação do Rust e .NET, DLL nativa incluída na publicação e testes; não considerar anúncios resolvidos antes de teste real.


## Atualização — 27/11/2026: teste visual falhou

- Duas capturas enviadas pelo usuário mostram anúncios em vídeo Pantene e Mercado Livre, além de anúncios patrocinados laterais na aba Próxima música.
- Conclusão: proteção ainda não atende ao requisito. Não solicitar novas provas.
- O motor ABP em implementação não basta por si só: falta validar carregamento nativo em runtime e avaliar filtros cosméticos/scriptlets para interface; anúncios in-stream são um problema separado e não há garantia de bloqueio por URL.
- Próxima ação: conferir build mais recente e a inicialização efetiva da DLL/listas; depois desenhar uma abordagem separada para elementos patrocinados da página e anúncios dentro do player. Testar antes de pedir novo teste ao usuário.
- Não apresentar a proteção como concluída nem entregar versão como solução. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: protótipo com extensão open source no WebView2

- Mudança de abordagem após evidência visual de anúncios: integrar extensão pronta, em vez de insistir apenas no motor próprio.
- Extensão escolhida: uBlock Origin Lite (Edge), release 2026.1124.1811, GPL-3.0, distribuída sem modificações.
- Workflow baixa a versão oficial, extrai a pasta com manifest.json, inclui no pacote Windows e obtém o LICENSE.
- Inicialização WebView2 corrigida para criar CoreWebView2Environment com AreBrowserExtensionsEnabled=true, perfil persistente LocalAppData/Lyravoxen/WebView2 e AddBrowserExtensionAsync.
- A revisão com essa integração ainda precisa de build; build #891 verde refere-se ao protótipo Rust anterior e não valida extensão.
- Próximo passo: validar compilação e bundle; depois confirmar em runtime que a extensão aparece em GetBrowserExtensionsAsync/IsEnabled e testar filtros de página. Atenção: API de extensão existe no WebView2, mas não há ainda confirmação de compatibilidade integral das APIs usadas pelo uBOL.
- Branch feature/offline-library-on-redesign; main intocada. Não solicitar ao usuário que prove novamente presença de anúncios.


## Atualização — 27/11/2026: teste real do uBlock Origin Lite não funcionou

- Usuário testou build #897 e a captura mostra anúncio em vídeo "Aproxime-se de Deus" (1 de 2), anúncio lateral e anúncio patrocinado; portanto resultado negativo.
- Build #897 compilou e empacotou, mas não comprova que a extensão foi ativada nem que suas regras foram aplicadas.
- Código atual chama AddBrowserExtensionAsync mas não confirma com GetBrowserExtensionsAsync, IsEnabled ou diagnóstico de regras. Status da extensão é sobrescrito depois pela mensagem "Player pronto". Painel "81.671 regras / 0 solicitações bloqueadas" mede apenas o bloqueador legado, não uBOL.
- Próxima ação: melhorar diagnóstico e instalação idempotente: consultar extensão já instalada, confirmar ID/nome/IsEnabled, evitar reinstalar, guardar versão/erros/WebView2 Runtime em log local e mostrar estado real no painel. Validar DNR separadamente antes de nova compilação para o usuário.
- Não pedir novas provas; usuário já mostrou anúncios em três capturas e quer avançar. Não declarar bloqueio resolvido.
- Manter este arquivo e MEMORIA_CONTINUA.md sempre atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Atualização — 27/11/2026: nova captura confirma anúncios ainda presentes

- Nova captura do usuário na aba Próxima música, busca "harpa crista 15": anúncio em vídeo Amazon Prime/Blade Runner 2099, marcado "Patrocinado · 2 de 2", duração 0:06 e reprodução em 0:03/0:06; anúncio patrocinado lateral também visível.
- Conclusão: uBlock Origin Lite integrado não resolveu o problema. Não solicitar novas provas.
- Próxima etapa antes de nova compilação: instrumentar GetBrowserExtensionsAsync, confirmar ID/nome/versão/IsEnabled; instalar apenas quando ausente; registrar versão WebView2, caminho e HRESULTs; separar estado real da extensão do contador legado; validar DNR com fixture controlada. Se DNR funcionar e anúncios continuarem, estudar outra solução open source compatível em vez de repetir a mesma abordagem.
- Não declarar proteção eficaz nem pedir novo teste até termos diagnóstico técnico. Build #897 verde apenas para compilação/empacotamento; teste real falhou.
- Manter este arquivo e MEMORIA_CONTINUA.md atualizados. Branch feature/offline-library-on-redesign; main intocada.


## Requisito atual prioritário — sequência de letra (27/11/2026)

O usuário quer DUAS opções:

- **Automática (preferida):** colar a letra original sem reorganizar; o sistema reconhece no áudio a ordem real das frases e as repetições do coro, mesmo quando o coro aparece uma única vez no texto do site.
- **Manual (alternativa):** editor visual de blocos selecionáveis, onde o usuário marca trechos e monta a ordem real; pode repetir um bloco sem duplicar o texto-fonte; salva sequência vinculada à música para reutilização.

Regras:
- Preservar letra original, blocos-fonte, sequência de ocorrências e tempos como dados distintos.
- Não exigir que o usuário rotule estrofe/coro.
- Sequência manual precisa persistir, ser recuperável e editável.
- O matcher atual `LiveLyricsMatcher` é sequencial/monotônico e não resolve repetições fora de ordem; não anunciar automático como pronto sem desenvolver/testar.
- Atualizar a aba Ajuda junto com os recursos, incluindo uso, atalhos e recuperação.
- Próximo passo: modelar persistência de blocos e ocorrências; implementar/testar organizador manual persistente primeiro; depois desenvolver alinhamento automático com repetição.
- Não entregar somente marcação linear por espaço como solução final.
- Frente de anúncios continua pausada; não misturar com esta etapa.
- Branch feature/offline-library-on-redesign; main intocada.


## Atualização de escopo — 27/11/2026

- Todo o fluxo de preparação e sincronização de letras deve ficar na aba **Cadastrar letras**: entrada da letra, análise automática, organizador manual, repetição de blocos, revisão, salvar e recuperar.
- Não distribuir esse fluxo por outras abas. A aba Ao vivo segue dedicada à reprodução e projeção durante o evento.
- Usuário autorizou retirar botões disfuncionais, não utilizados ou redundantes no escopo trabalhado. Antes de remover, inspecionar eventos, referências e dependências; não apagar controles úteis ou atalhos ativos.
- Simplificar a interface para operação rápida, com funções essenciais claras e Ajuda atualizada para explicar todos os recursos implementados.
- Próxima ação: auditar a aba Cadastrar letras (XAML + code-behind + handlers) e o painel de controles manuais, mapear controles ativos/inativos, depois implementar os dois modos e a limpeza segura em uma rodada coerente.


### Nova etapa — Cadastro de letras funcional (27/11/2026)

**Solicitação e requisitos confirmados pelo usuário**
- Transformar a aba Cadastrar letras em editor funcional de preparação e sincronização; não fazer apenas redesign visual.
- **Automático:** usuário informa o vídeo/link e cola a letra integral; o sistema analisa o áudio real, reconhece a correspondência entre frases e posiciona tempos de entrada, permitindo revisão antes de finalizar. Não confundir estimativa uniforme com sincronização automática real.
- **Manual:** mostrar frases/linhas em blocos quadrados selecionáveis; selecionar com mouse ou teclado/setas, acompanhar a reprodução e marcar cada entrada no instante correto. Permitir voltar, corrigir, reordenar e concluir.
- Ao finalizar, salvar permanentemente letra original, ordem de execução, repetições de refrão, tempos/cues, autor, intérprete, título e vínculo com origem/URL/ID. Reabrir deve recuperar a sincronização sem refazer o trabalho.
- Disponibilizar a mesma função no controle remoto por IP como terceira aba, além de Ao vivo e Bíblia; computador e celular compartilham biblioteca, persistência e resultados, com layout adaptado.
- Remover controles/botões sem função real ou sem uso. Não deixar ações decorativas ou promessas que não executam.
- Preservar funções úteis e não alterar a branch main sem autorização.

**Auditoria inicial do código na branch feature/offline-library-on-redesign**
- LiveAudioTranscriptionService.cs: captura local do áudio do Windows e transcrição incremental via Whisper.net em blocos de 5 segundos, idioma português, sem API paga. É reconhecimento durante a reprodução, não análise integral prévia do vídeo.
- LiveLyricsMatcher.cs + AutoSyncPlanner.cs: correspondência incremental monotônica e estimativa de tempos para linhas puladas. Não é alinhamento forçado completo e não garante todas as repetições de refrão.
- MainWindow.TapSync.cs + TapSyncPlanner.cs: modo manual divide texto em estrofes e grava um toque por estrofe (Espaço/botão); ainda não implementa cartões por frase/linha selecionáveis com setas/mouse.
- PermanentLyricsArchive.cs: arquivo JSON independente com backup, chave por ID do YouTube/URL/metadados e cópia de letra/cues. MainWindow.xaml.cs consulta _permanentLyrics ao abrir vídeo; auditar e completar todos os pontos de gravação/recuperação do novo fluxo.
- MainWindow.RemoteLive.cs: permite colar letra para música atual/próxima, salvar texto, estimar tempos e marcar por toque. Página remota ainda precisa da aba de cadastro e editor completo.
- MainWindow.xaml: cadastro atual tem painel de toque por estrofe, editor de texto e prévia; não corresponde ao editor em blocos quadrados pedido.

**Pesquisa técnica iniciada (referências abertas, não decisões aprovadas)**
- k2-fsa/sherpa-onnx: documenta forced alignment (timestamps de palavras a partir de áudio + transcrição); investigar Windows/CPU, português, tamanho e licenças.
- m-bain/whisperX: referência para timestamps em nível de palavra/alinhamento; avaliar dependências Python/PyTorch e peso para app leve.
- jordisantamaria/karaoke-subs e ACE4AKSHAY/TimeStamper: referências de pipeline e ferramentas de alinhamento; estudar abordagem e auditar licença/dependências antes de reutilizar.
- aubio e Sonic Visualiser/MATCH Vamp: possíveis ferramentas auxiliares de análise/inspeção temporal, não decisão de implementação.

**Critérios obrigatórios**
- Não declarar pronto por compilar ou aparecer na interface.
- Testar canto em português, playback instrumental, ruído/intro, pausas, linhas repetidas e refrão repetido; indicar baixa confiança e permitir correção manual.
- Testar persistência após fechar/reabrir e carregar outro vídeo da mesma música; recuperar a gravação/ID correto.
- Confirmar que controle remoto e Windows compartilham registros, nos dois sentidos.
- Validar mouse, setas, Enter/Espaço, desfazer, voltar, corrigir, concluir e salvar.
- Remover somente botões comprovadamente sem ação/uso; preservar recursos válidos e documentar remoções.

**Etapa atual:** especificação confirmada e auditoria inicial concluída; implementação ainda não iniciada nesta etapa. Próxima ação: mapear handlers e persistência de cues, provar mecanismo de alinhamento com áudio em português e implementar editor comum para desktop e remoto, seguido de testes e build integrado.


### Complemento confirmado — estrutura musical, velocidade e preservação do produto (27/11/2026)

**Novos requisitos explícitos do usuário**
- O modo automático deve identificar e estruturar estrofes e coro/refrão, inclusive quando a ordem de execução for Estrofe 1 → Coro → Estrofe 2 → Coro → Estrofe 3 → Coro. Não presumir que o texto original seja a ordem linear da execução.
- Detectar indicações editoriais de sites como [Estrofe], [Coro], [Refrão], [Refrão 2x] quando existirem, mas também funcionar quando o site não fornecer rótulos.
- Preservar texto-fonte sem duplicação e criar uma sequência de ocorrências de execução: o mesmo bloco de coro pode ser referenciado diversas vezes com timestamps diferentes.
- Rapidez é requisito de operação ao vivo: preparar estrutura antes do evento quando possível, manter reconhecimento incremental de baixa latência durante a música, evitar análise demorada na hora da apresentação e oferecer correção manual imediata.
- Preservar o layout moderno/atual e todas as funções que já funcionam. Alterar somente a área/fluxo solicitado. Não restaurar layout antigo, não refatorar telas não relacionadas, não remover recursos válidos e não sobrescrever a versão moderna.
- Usuário autorizou pesquisa ampla, experimentos e comandos; manter histórico de todas as mudanças e cópia no GitHub para retomada futura.

**Pesquisa técnica adicional — achados**
- Librosa `segment.recurrence_matrix` calcula recorrência/semelhança entre frames de áudio; a documentação explica que conexões indicam frames repetidos. `recurrence_to_lag` e `recurrence_novelty` ajudam a identificar repetição e fronteiras entre seções. Isso pode apoiar agrupamento estrutural, mas não atribui semanticamente o rótulo 'coro' sozinho.
- WhisperX `alignment.py` inclui modelo Hugging Face para português (`jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`) e faz forced alignment palavra/trecho com transcrição conhecida. É tecnicamente promissor para alinhamento de texto já conhecido; dependências PyTorch/torchaudio e tamanho/carga devem ser medidos antes de uso no produto.
- sherpa-onnx é multiplataforma, offline e tem suporte a várias linguagens/CPU, mas a tabela oficial consultada de modelos de forced alignment lista exemplos em inglês/chinês e não confirmou um modelo português pronto. Não selecionar para alinhamento português sem prova concreta.
- Essentia é C++ e otimizada para processamento de áudio, mas a documentação indica licença AGPLv3 (ou comercial) e suporte Windows parcial. Isso pode conflitar com distribuição gratuita/proprietária; não incorporar sem revisão jurídica/licença.
- `marcjohnce/keytool` descreve segmentação estrutural com recorrência de CQT/MFCC, agrupamento espectral e rótulos heurísticos (coro como parte recorrente mais forte; estrofe como outra parte recorrente). Usar como referência de arquitetura, verificar licença e não copiar código sem auditoria.
- `chiranr19/hookfinder` foi descartado como dependência: o próprio repositório informa licença source-available sem permissão de copiar, modificar ou redistribuir. Pode ser lido apenas como referência conceitual não reutilizável.

**Arquitetura recomendada para protótipo (proposta técnica, ainda não aprovada como implementação)**
1. Parser textual: preservar blocos/linhas e reconhecer cabeçalhos/indicações explícitas de estrofe, coro, ponte, repetição e número de vezes.
2. Agrupamento por texto: normalização para comparar blocos idênticos/quase idênticos; marcar duplicatas prováveis como mesma seção com múltiplas ocorrências, sem fundir versos diferentes por engano.
3. Análise de áudio offline/preparatória: extrair características harmônicas/temporais e recorrência para encontrar seções musicalmente semelhantes; combinar com limites de silêncio, mudanças de energia e batida. Resultado é hipótese com confiança, não verdade absoluta.
4. Alinhamento: testar WhisperX Portuguese forced alignment em arquivo local, comparando qualidade/tempo/CPU com Whisper.net existente. Para execução ao vivo, manter reconhecedor incremental já existente como caminho rápido e usar estrutura preparada para mapear repetição/retorno.
5. Sequência de execução: modelo de ocorrências com `SectionId`, `OccurrenceIndex`, `StartSeconds`, `EndSeconds`, `Confidence` e referência ao bloco-fonte. Permite coro reaparecer 2x/3x sem duplicar o texto-fonte.
6. Revisão expressa: antes de entrar ao vivo, exibir sequência detectada e permitir corrigir rótulos/ordem com poucos cliques; no evento, operação de marcação deve ser imediata.

**Preservação de interface e escopo**
- Branch criada para isolar esta etapa: `feature/lyrics-structure-fast-sync`, partindo de `feature/offline-library-on-redesign` após os commits documentais.
- Manter XAML, estilos, recursos visuais, navegação e handlers atuais que já funcionam. Fazer alterações localizadas apenas na aba Cadastrar letras e nos pontos mínimos de serviço/modelo/controle remoto necessários.
- Antes de cada alteração: registrar arquivo/hash/trecho afetado; depois: registrar diff, motivo, teste e resultado. Não substituir arquivos inteiros por versões antigas.
- Não afirmar implementação/teste/build concluído sem executar e registrar.

**Estado:** pesquisa adicional feita e arquitetura de protótipo delimitada; nenhum código funcional foi alterado nesta etapa. Próxima ação técnica: criar protótipo de parser/agrupador de blocos com casos de repetição, em seguida comparar motor de alinhamento português e medir latência; só então integrar no editor preservando layout atual.


### Protótipo inicial de estrutura textual criado (27/11/2026)
- Criado `src/Lyravoxen.Desktop/Models/LyricsStructureAnalyzer.cs` na branch `feature/lyrics-structure-fast-sync`.
- O protótipo reconhece marcadores textuais explícitos para estrofe/verso, coro/refrão, ponte, intro e final; interpreta marcadores de repetição `2x`/`x2` até 8 repetições.
- Blocos sem rótulo com texto normalizado idêntico compartilham uma identidade de seção e geram ocorrências separadas na ordem de execução. Isso evita duplicar o texto-fonte para refrões repetidos.
- Blocos únicos sem evidência permanecem `Unknown` e `NeedsReview`; o protótipo não inventa classificação de estrofe/coro.
- Adicionados casos de teste ao `tests/Lyravoxen.TimelineTests/Program.cs` e inclusão do modelo no `.csproj` de testes: sequência estrofe/coro, coro 2x, repetição sem rótulo, identidade de bloco e incerteza de classificação.
- Atualizado `.github/workflows/windows-build.yml` para incluir a branch de protótipo nos gatilhos e na condição de build.
- Limitação atual: ainda é somente parser textual. Não analisa áudio, não descobre repetições quando o texto-fonte contém apenas uma ocorrência de coro sem rótulo e não está integrado à UI/cadastro/arquivo permanente.
- Validação: não foi possível executar `dotnet run` nesta sessão porque o ambiente local não tem .NET SDK. A API do GitHub também não mostrou execução de Actions para a branch no momento da consulta. Portanto, código/testes estão commitados, mas ainda não foram compilados nem aprovados.
- Próxima ação: executar CI/build no GitHub, corrigir eventuais erros, depois implementar análise preparatória de áudio e integrar com sequência de ocorrências, sem modificar o layout moderno fora da área solicitada.


### Persistência da estrutura musical adicionada ao modelo (27/11/2026)
- `LibraryVideo` agora contém `Sections` e `ExecutionOrder`, além de `FullLyrics` e `Cues`, separando blocos-fonte e ocorrências na ordem da execução.
- `PermanentLyricsArchive` foi ampliado para copiar/gravar/recuperar profundamente seções e ocorrências no arquivo JSON permanente; registros com sequência de execução também podem ser arquivados.
- A suíte `Lyravoxen.TimelineTests` inclui um caso de salvar e reabrir o arquivo permanente e verificar que as duas ocorrências do coro permanecem distintas.
- Os arquivos de teste incluem `LyricsStructureAnalyzer.cs` e `PermanentLyricsArchive.cs`.
- **Validação ainda pendente:** a execução de Actions da branch foi cancelada por concorrência entre os commits sucessivos; não há resultado de compilação/teste do último conjunto de mudanças. O teste de persistência está escrito, mas ainda não aprovado.
- Próxima ação: obter uma execução CI completa sobre o commit mais recente; corrigir erros antes de ligar o parser à interface. A UI moderna não foi alterada e nenhuma função existente foi removida.


### Correção do primeiro teste de estrutura (27/11/2026)
- O log do job `Test cue timeline` mostrou falha em `Program.cs:263`: a asserção esperava 6 ocorrências.
- Contagem correta do caso: 3 estrofes + coro 1 + coro 2 + coro final 2x = 7 ocorrências. O teste estava errado; a falha não indicava erro no parser.
- Corrigida a expectativa de 6 para 7 e detalhada a conta na mensagem do teste. As demais asserções do caso continuam verificando quatro ocorrências de coro, quatro blocos-fonte (três estrofes + um coro) e índices do coro de 1 a 4.
- Próximo passo: aguardar a execução completa do CI no novo commit. Até ela terminar, a correção está commitada, mas não aprovada.


## Protocolo de continuidade confirmado — 27/11/2026
**Instrução do usuário:** continuar o desenvolvimento sem pausas para perguntas rotineiras e só interromper para esclarecer mudanças que possam afetar estrutura ou funções já funcionais.

### Regras operacionais
1. Antes de começar uma nova conversa, ler `MEMORIA_CONTINUA.md`, este arquivo e conferir branch, commits e Actions reais.
2. Depois de cada marco significativo, atualizar o histórico no GitHub; manter `MEMORIA_CONTINUA.md` cronológico e este arquivo curto/operacional.
3. Se o GitHub estiver indisponível, produzir aqui um registro Markdown pronto para retomada e não alegar publicação.
4. Não recomeçar trabalho já documentado nem declarar testes/build aprovados sem evidência.
5. Preservar funções existentes e layout moderno. Perguntar apenas quando uma decisão puder alterar/remover comportamento funcional, estrutura de dados/protocolo ou arquitetura fora do escopo.
6. Não fazer merge na `main` sem autorização.

### Preferências já confirmadas que não precisam ser perguntadas novamente
- Solução gratuita e, sempre que viável, leve para PCs modestos.
- Cadastro de letras com automático como prioridade e modo manual por cartões/blocos como alternativa funcional.
- Sequência de execução separada do texto-fonte, com refrões repetidos sem duplicação da letra.
- Persistência para reabrir a música com a estrutura/sincronização preservada.
- Versão equivalente no controle pelo celular.
- Botões precisam executar ações reais; remover apenas controles comprovadamente sem uso, sem apagar funções úteis.


## Próximo ajuste registrado — Help coverage
CI #1106 está falhando porque RegisterHelp não menciona quatro controles existentes: “Usar letra + tempos”, “Usar texto para revisar”, `{Binding MarkButtonText}` e “🧪 Testar chave”. O próximo commit deve alterar somente RegisterHelp em MainWindow.Help.cs; depois rodar CI completo.


## 29/11/2026 — Auditoria e correção do CI #1113 (antes do patch)
- **Pedido do usuário:** preservar os últimos erros de compilação; auditar o histórico GitHub da reconstrução do Cadastro de Letras e as referências FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics; conferir compatibilidade com o funcionamento atual do Lyravoxen; atualizar a Ajuda e a área Letras do controle remoto quando necessário; preservar as demais áreas funcionais; registrar tudo em Markdown aqui e no GitHub.
- **Evidência confirmada:** CI #1113 (e8c8f5c, run 46220868857) passou o job auxiliar: protocolo de continuidade, mídia offline, Help coverage, verificações C# estáticas, Worker, formulário e Playwright móvel. O job Windows falhou ao compilar MainWindow.Help.cs(222,245) com CS1003, pois falta uma vírgula após o HelpItem “🧪 Testar chave”.
- **Outras falhas em sequência:** #1105/#1106/#1107 pararam em Help coverage, inicialmente por quatro controles sem documentação; #1108 incluiu os textos da Ajuda, mas omitiu a vírgula final do item “🧪 Testar chave”; #1108/#1110 pararam no Playwright por seletor textual ambíguo (“Projetar”) e depois porque o teste tentou mover o primeiro bloco para cima, ação corretamente desabilitada; #1112 falhou no guard de continuidade por falta dos marcadores requeridos.
- **Dano documental identificado:** a atualização do commit 997e354 substituiu o conteúdo de MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e docs/HISTORICO_CADASTRO_LETRAS.md por pequenos trechos iniciados com a palavra undefined. A íntegra anterior foi recuperada da versão Git no commit 7a958db e será restaurada, preservando a cronologia.
- **Intenção desta etapa:** restaurar integralmente os três documentos de continuidade a partir do commit histórico 7a958db, acrescentar os marcadores exigidos pelo guard e registrar a sequência de CI #1105–#1113. Em seguida, corrigir somente a vírgula em src/Lyravoxen.Desktop/MainWindow.Help.cs; não alterar XAML, handlers, player, Próxima Música, biblioteca offline, Pedidos, Bíblia, projeção ou outras áreas.
- **Arquivos planejados:** MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md (restauração documental); depois, em commit separado, apenas src/Lyravoxen.Desktop/MainWindow.Help.cs.
- **Próxima validação:** repetir workflow completo na branch; exigir job auxiliar e build Windows verdes, revisar diff e registrar os resultados reais. Não declarar entrega final nem merge em main antes desses resultados.

## Resultado desta etapa de continuidade
A versão íntegra dos documentos foi recuperada do commit 7a958db. O patch de código seguinte permanece deliberadamente limitado a uma vírgula em RegisterHelp; a compilação só será considerada corrigida depois de um novo CI Windows verde.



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
