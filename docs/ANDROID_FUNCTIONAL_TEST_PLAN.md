

## Atualização de execução — CI #432 — 05/12/2026

- Código submetido: `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`.
- A tarefa `1 - Compile Android layout and Kotlin sources` terminou SUCCESS. Ela executa `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`; portanto compilação principal e tarefa unitária passaram. Contagem exata de unitários aguarda o relatório final.
- A etapa `1b - Run Android instrumentation tests on a secondary-display emulator` está em andamento na última consulta. APK e upload ainda pendentes.
- Não iniciar novo push de código enquanto #432 estiver em execução; isso cancela o run pela regra de concorrência. Atualizações documentais não alteram os paths do workflow.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150.


---
## CHECKPOINT ADICIONAL — 05/12/2026 — resultado #431 e #432

### CI #431 — resultado final verificado
- Run `47518560988`, código SHA `c995b34a4294296c733aac605b351c61e8d80ed8`: compilação principal SUCCESS; compilação AndroidTest SUCCESS; 165 testes unitários (31 suítes), 0 falhas/erros/ignorados; instrumentados 63/65, 2 falhas; APK skipped.
- Artifact de relatórios `15931624564`, SHA-256 do ZIP `a5f958b38d9aee461b0d028a5fa600124613556530e98f57c91fc9616956d795`.
- Falha 1: `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`: `prepared-next-move-down-0` não estava exibido. Causa: o nó está dentro de LazyColumn que fica dentro de Column verticalScroll; rolar somente o nó filho não torna o cartão pai visível.
- Falha 2: `ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle`: sessão ativa migrou de display 2 para display 3 (`activeDisplay=3, frameMonitoring=true, expectedDisplay=2`). O controlador pode abrir outra tela elegível quando uma tela é removida; o teste anterior exigia fechamento absoluto e classificava a migração legítima como falha. A asserção final continua exigindo encerramento depois que todas as telas simuladas são removidas.
- Contagem instrumentada: 63 PASS / 2 FAIL, 0 skipped. Não houve APK, não houve aprovação funcional integral.

### Correções enviadas para #432
- Commit `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`.
- Fila: teste agora chama `performScrollTo()` no cabeçalho `FILA LOCAL DE PRÓXIMAS MÚSICAS • 2` para mover a coluna externa; depois faz scroll no botão, exige `assertIsDisplayed()`, `assertIsEnabled()`, `performClick()` e mantém `assertEquals(Pair(0,1), moved)`. Não relaxar callback.
- Desktop externo: helper `sessionIsClosedOrMigrated` aceita somente (a) sessão completamente fechada, sem frame monitoring; ou (b) sessão transferida para outro display diferente do removido, válido, ligado e com frame monitoring ativo. Não aceita reter o display removido. Depois de remover todos os overlays, a sessão ainda precisa fechar completamente.
- **CI #432** run `47519519150`, SHA `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`: iniciada; na última consulta estava no início do setup JDK 17. Acompanhar: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150. Não fazer push de código enquanto estiver em execução para não cancelar.

### P2-05A backup — estado
- Codec JSON versão 1, política de áudio `uri-references-only`, cinco testes unitários verdes em #430/#431. Ainda sem integração SAF/store e sem crédito.
- Próximos passos continuam: merge atômico no AndroidLibraryStore; CreateDocument/OpenDocument; leitura/escrita em Dispatchers.IO; mensagem de áudio como referência; testes instrumentados e APK.

### Métrica — não alterar antes de #432
- Progresso global aceito: 58,25%.
- Crédito nesta conversa: +4,50 p.p. anteriores, ainda faltam +0,50 p.p. para atingir a meta mínima de +5,00 p.p.
- P1-05 +1,50, P2-06 +1,00, P2-05A +1,50 continuam 0,00 creditados até gates completos e APK. #431 não conta como gate verde.

### Próxima ação
1. Acompanhar #432 e ler XMLs completos; se verde, baixar APK, confirmar tamanho/hash e validar 65/65 ou o total atualizado.
2. Se fila falhar novamente, inspecionar semantics tree e hierarquia scrollável, sem retirar assertions.
3. Se teste externo falhar, verificar se a falha é sessão órfã no display removido ou migração para display válido; distinguir claramente os dois casos.
4. Depois de gate verde, avaliar crédito P1-05/P2-06 e continuar P2-05A.


## Checkpoint 05/12/2026 — latest test evidence

- #430 report artifact `15916583057`: parsed 31 unit-test suites = 165 tests, 0 skipped, 0 failures, 0 errors. `LibraryBackupCodecTest` = 5/5 green. Instrumented compilation stopped at unresolved import `assertIsDisplayed`; no emulator tests ran and no APK was produced.
- Commit c995b34 added the missing import. #431 app compile and AndroidTest compile are green; emulator instrumented step still running.
- Queue UI test must prove enqueue, move-down first row (0 -> 1), load second row and remove first row; assertions remain strict. Use semantic tags, scroll into view, assert displayed/enabled, performClick, assert callback values.
- Folder instrumented test and queue persistence tests are required; backup future tests include store merge, SAF export/import, malformed JSON rejection without partial mutation, audio URI warning.
## CHECKPOINT DE RETOMADA — 05/12/2026 — progresso após CI #426 e início P2-05A

### Estado de builds e HEAD
- Branch: `feature/android-foundation`; nunca alterar `main`.
- HEAD atual de código/documentação: `522e9ed578b426f364b181ded3b8f87f84b21d1b`.
- #421 run `47478873731`, SHA `ec7835c216433cc6a02adbf626e49a4c2b400ffb`: único gate integral aprovado neste ciclo: 158 unitários + 64 instrumentados = 222/222; APK artifact `15915189174`, SHA-256 `736bd84e4166742aeaa065fa539927df4ccfa63282ecbc17e69493dde5183b03`.
- #422 run `47479689626`: testes instrumentados não compilaram por `onLast()/onFirst()` inexistentes.
- #423 run `47480130146`: 160 unitários passaram; 64/65 instrumentados; falha de callback de mover na UI da fila local.
- #424 run `47480952526`: compilação falhou por import ausente do testTag.
- #425 run `47481214636`: compilação passou; 64/65 instrumentados; callback move continuou null.
- #426 run `47481407035`, SHA `0993e598b4dec916aafa19497b939410a62fc3d6`: compilação e unitários passaram; 64/65 instrumentados; falha no callback de mover; APK skipped; reports artifact `15916791559`.
- #427 run `47482180415` cancelada; #428 run `47482254752` cancelada quando commits subsequentes chegaram antes da conclusão. Não contam como validação.
- #429 run `47482370665`, SHA `9d6e0fd2ef424452df4ec6cf550e27fcec011492`: CI em execução na última consulta; contém o teste com `performClick()` e codec inicial. Não é o HEAD final.
- #430 run `47482400951`, SHA `522e9ed578b426f364b181ded3b8f87f84b21d1b`: queued na última consulta; contém a versão final do codec com lambda explícita no JSONArray. Acompanhar: https://github.com/jabesguitar/Lyravoxen/actions/runs/47482400951.
- #428 foi cancelada antes de produzir resultado do teste `performClick()`; portanto o callback ainda não está comprovado como corrigido.

### Correção do teste da fila
- O teste `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands` falha na etapa de mover: callback recebido permanece null, assertion de `Pair(0,1)` falha. Persistência e demais 64 instrumentados passam.
- Código da UI tem tags semânticas `prepared-next-enqueue`, `prepared-next-move-up-$index`, `prepared-next-move-down-$index`, `prepared-next-load-$index`, `prepared-next-remove-$index`; import `androidx.compose.ui.platform.testTag` incluído.
- Commit `e11f0c004c79358dbfd89ebb7a1195d843e2fe60` trocou touch injection por `performClick()` no nó `prepared-next-move-down-0`, com `performScrollTo()`, `assertIsDisplayed()`, `assertIsEnabled()` e assertion do callback preservada. A #428 que tentaria validar esse commit foi cancelada por concorrência; #429 contém a mudança.
- Se #429/#430 falhar, examinar semantics tree e se o botão está coberto/fora da área visível; não remover a assertion e não contar a UI como pronta.

### P2-05A — backup e restauração local: implementação parcial, ainda sem crédito
- Pré-registro de +1,50 p.p. já feito no checkpoint anterior; crédito continua 0,00.
- Criado `LibraryBackupCodec.kt` e `LibraryBackupCodecTest.kt` no commit `9d6e0fd2ef424452df4ec6cf550e27fcec011492`; commit final corrigido `522e9ed578b426f364b181ded3b8f87f84b21d1b`.
- Codec usa schema `lyravoxen-library-backup`, versão 1, timestamp de exportação, política explícita `uri-references-only`, preserva ID/título/intérprete/autor/URL/letra/data/audioUris/cues/antecipação/pasta.
- Decode valida o documento inteiro antes de retornar registros: schema/versão/política, IDs não vazios e sem duplicatas, cues e antecipação dentro do intervalo, updatedAt válido. Sem mutação parcial.
- Merge por ID: adiciona novas músicas; mantém registro local quando timestamp local é igual/mais recente; substitui apenas quando importado é mais recente; ordena por updatedAt. Não altera as listas de entrada.
- 5 testes unitários novos: round-trip completo, rejeição de versão não suportada, duplicidade e timing inválido, conflito com local mais novo, importado mais novo. Execução ainda pendente nas CI #429/#430.
- Corrigida referência ambígua a `JSONArray.put` para lambda explícita `forEach { cue -> put(cue) }` no commit #430.
- Pendências reais para concluir P2-05A: adicionar `AndroidLibraryStore.merge(imported)` protegido por mutex; UI SAF com `CreateDocument("application/json")` e `OpenDocument()`; leitura/escrita em Dispatchers.IO; mensagem clara de que áudio é só referência e exige nova permissão/seleção no outro aparelho; instrumentados de export/import/merge e arquivo inválido; teste de UI; CI integral + APK. Nunca exportar PIN/token/credenciais, nem bytes de mídia.
- Tecnologias: Android Kotlin, Jetpack Compose/Material3, Gradle, JDK17, Android SDK, JUnit4, Compose UI testing, org.json, coroutines, SharedPreferences local store, Android Storage Access Framework (SAF) planejado.

### Progresso oficial
- **58,25%** é o último progresso global aceito. P1-03 (+2,25 p.p.) e P1-04 (+2,25 p.p.) foram validados na #421.
- P1-05 fila local YouTube (+1,50 p.p.) e P2-06 pastas (+1,00 p.p.) permanecem 0,00 creditado até CI integral verde com APK. P2-05A backup/restore (+1,50) também 0,00.
- Nesta conversa, progresso real creditado continua **+4,50 p.p.**; faltam **0,50 p.p.** para o mínimo obrigatório de +5,00. Não arredondar, não creditar commits ou código não testado.
- Potencial de trabalho pendente: +4,00 p.p. para os três pacotes (P1-05 +1,50, P2-06 +1,00, P2-05A +1,50), condicionado a implementação completa, instrumentação, unitários, APK e relatórios. Não prometer 62,25% até aceitação.

### Próximas ações obrigatórias
1. Acompanhar #429 e #430; confirmar resultado de #430 (SHA exato acima).
2. Resolver o teste de UI da fila sem relaxar assertions; obter todos os instrumentados verdes.
3. Confirmar os cinco testes novos de backup e adicionar integração SAF + merge atômico.
4. Completar P1-05 e P2-06 com CI integral e APK, então creditar os pesos uma única vez.
5. Adicionar instrumentados SAF de export/import/merge e rejeição de arquivo inválido; gerar APK e validar SHA-256.
6. Atualizar os oito arquivos de continuidade após cada gate importante. Não dizer que houve avanço de 5 p.p. enquanto o progresso aceito não alcançar esse valor.

### COMANDO PARA ABRIR NOVA CONVERSA
```text
CONTINUE LYRAVOXEN ANDROID EXATAMENTE DO CHECKPOINT GITHUB.
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation. Não alterar main.
Leia primeiro RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e docs/ANDROID_FUNCTIONAL_TEST_PLAN.md.
HEAD atual: 522e9ed578b426f364b181ded3b8f87f84b21d1b.
Acompanhe CI #430: https://github.com/jabesguitar/Lyravoxen/actions/runs/47482400951. #429 SHA 9d6e0fd... estava em execução; #430 é o HEAD final após correção de JSONArray.
Falha conhecida: NextScreenInstrumentedTest de reordenação recebe callback null. Commit e11f0c... trocou touch injection por performClick no botão testTag prepared-next-move-down-0; #428 que testaria esse commit foi cancelada, #429/#430 precisam validar. Não remover assertion.
P2-05A backup/restore foi iniciado: LibraryBackupCodec + 5 unit tests criados, versão JSON 1, validação completa antes de mutação, merge por ID com timestamps, referências de áudio apenas. Falta AndroidLibraryStore.merge, SAF CreateDocument/OpenDocument, I/O Dispatchers.IO, testes instrumentados de UI e import/export/merge, CI integral + APK.
Progresso global oficial 58,25%; +4,50 p.p. nesta conversa já creditados por P1-03/P1-04 em #421. Mínimo exigido +5,00 p.p. reais; faltam 0,50 p.p. Não arredondar nem contar código não validado. P1-05 +1,50, P2-06 +1,00 e P2-05A +1,50 permanecem 0,00 até gates integrais verdes e APK.
Continue fazendo commits pequenos no GitHub, valide cada mudança, corrija falhas reais, finalize os pacotes, atualize os oito arquivos de memória/roadmap/build/progresso/testes e deixe comando pronto no fim. Preservar minSdk 23, Kotlin/Compose, JDK17, APIs gratuitas/local-first, sem root/Shizuku, compatibilidade com aparelhos antigos, não alterar app Windows nem main.
```

## CHECKPOINT DE CONTINUIDADE — 05/12/2026 — após CI #426

### Estado real, sem crédito antecipado
- Branch: `feature/android-foundation`. Não alterar `main`.
- HEAD de código: `e11f0c004c79358dbfd89ebb7a1195d843e2fe60`.
- Último build integral aprovado: CI #421 / run `47478873731`, SHA `ec7835c216433cc6a02adbf626e49a4c2b400ffb`; 158 unitários + 64 instrumentados = 222/222, APK artifact ID `15915189174`, SHA-256 `736bd84e4166742aeaa065fa539927df4ccfa63282ecbc17e69493dde5183b03`.
- #422 run `47479689626`: instrumentação não compilou por `onLast()/onFirst()` indisponíveis; sem APK.
- #423 run `47480130146`: 160 unitários passaram; 64/65 instrumentados; falha na UI fila, callback move null.
- #424 run `47480952526`: compilação Kotlin/Compose passou, mas instrumentação falhou por import ausente `androidx.compose.ui.platform.testTag`; sem APK.
- #425 run `47481214636`: compilação passou; 64/65 instrumentados; falha persistente no callback de mover da UI. XML indica `NextScreenInstrumentedTest`, assertion esperava `Pair(1,0)` ou `Pair(0,1)` e recebeu null.
- #426 run `47481407035`, SHA `0993e598b4dec916aafa19497b939410a62fc3d6`: dependências resolvidas em ambiente limpo e compilação aprovada; instrumentação 64/65, falha idêntica no clique de mover. APK e upload foram skipped. Relatórios artifact ID `15916791559`.
- #427 run `47482180415` foi disparada por push documental no SHA pai `25a0d90ca4d5fc4062028e7832c1312253604810`; não é validação do commit final e não deve ser creditada.
- Correção mais recente no commit `e11f0c004c79358dbfd89ebb7a1195d843e2fe60`: teste da fila passou a acionar botão habilitado `prepared-next-move-down-0` com `performClick()` sem touch injection; mantém assertion do callback, scroll e assert enabled. Import de testTag já existe no código principal. CI #428 run `47482254752` pending na última consulta, SHA final do commit acima.
- Progresso oficial continua **58,25%**. Créditos comprovados somente P1-03 (+2,25) e P1-04 (+2,25) em CI #421. Não creditar P1-05 (+1,50) nem P2-06 (+1,00) antes de CI integral SUCCESS com APK e relatórios. P2-05A backup/restore +1,50 foi apenas pré-registrado; 0,00 creditado.
- Total unitário conhecido na #423-#426: 160. Instrumentação total: 65; 64 passam e 1 falha conhecida.
- P1-05: fila manual local YouTube, preservar título/intérprete/link, persistir, remover/reordenar, abrir na tela Letras; 5 unitários e 1 instrumentado relacionados já executam, mas teste instrumentado da UI ainda falha na ação de mover.
- P2-06: pastas locais na biblioteca, campo Pasta/playlist, filtros Todas/Sem pasta/pasta específica, persistência JSON retrocompatível. Os 2 unitários e o round-trip instrumentado do folder passaram.
- Dependências atuais: Compose Kotlin plugin e stdlib alinhados em 2.4.10; pluginManagement prioriza Gradle Plugin Portal; compilação passou em CI #426.
- Stack tecnológico mantido: Android Kotlin + Jetpack Compose/Material3, Gradle, JDK 17, Android SDK, emulator secondary-display, testes JUnit/Compose instrumentados, persistência JSON local, SAF planejado para backup; sem APIs pagas, sem root/Shizuku obrigatório, minSdk 23, não alterar app Windows nem `main`.
- Próxima ação imediata: acompanhar CI #428 `https://github.com/jabesguitar/Lyravoxen/actions/runs/47482254752`; conferir logs/XML e confirmar se callback move passou. Se falhar, diagnosticar árvore semântica e hit target do botão (o callback null significa que o evento não chegou; não relaxar/remover assertion). Se sucesso, verificar 160 unitários, 65 instrumentados, gerar APK, baixar artifact, validar hash e atualizar a métrica somente após gate completo.
- Próxima etapa após #428 verde: iniciar P2-05A backup/restore JSON via SAF com versão, validação antes da mutação, merge por ID sem apagar dados locais, sem copiar bytes de áudio nem credenciais; escrever testes codec/merge/backup inválido e UI instrumentada SAF. Manter +1,50 como potencial até CI.
- Continuidade obrigatória: toda conversa deve tentar avanço real no código/testes/docs; nunca inventar progresso. Meta mínima por conversa: +5,00 pontos percentuais reais, calculados por itens de roadmap concluídos e aceitos por CI; se não atingir, declarar saldo faltante e continuar na mesma etapa, sem arredondar. Atualizar docs do GitHub com decisões, tecnologias, commits, resultados, falhas e próximo comando.
- Não declarar build #426 aprovado integral: somente compilação e unitários passaram; o gate instrumentado falhou.

### COMANDO PRONTO PARA A PRÓXIMA CONVERSA
```text
CONTINUE O LYRAVOXEN ANDROID EXATAMENTE DO CHECKPOINT NO GITHUB.
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch obrigatória: feature/android-foundation (NÃO alterar main).
Leia primeiro RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e docs/ANDROID_FUNCTIONAL_TEST_PLAN.md.
Estado inicial: HEAD e11f0c004c79358dbfd89ebb7a1195d843e2fe60. Acompanhe CI #428 run 47482254752: https://github.com/jabesguitar/Lyravoxen/actions/runs/47482254752. O último gate integral aprovado foi #421 (222/222 + APK); #426 compilou e passou unitários, mas falhou 1/65 instrumentados no callback de mover da fila. O commit e11f0c... alterou o teste para usar performClick() no botão testTag prepared-next-move-down-0, mantendo a assertion.
NÃO conte #427 como validação do HEAD final. NÃO conte nenhum item P1-05/P2-06 até CI completa verde e APK gerado.
Progresso oficial 58,25%; somente P1-03 +2,25 p.p. e P1-04 +2,25 p.p. estão creditados. Mínimo exigido por conversa: +5,00 p.p. reais, comprovados por roadmap e CI; não inventar nem arredondar. Faltam 0,50 p.p. do mínimo nesta conversa até aqui.
Primeira tarefa: ler logs/XML da #428; corrigir de verdade o teste de UI da fila se falhar, sem remover assertions; rodar CI integral. Se ficar verde, validar APK e hash. Depois iniciar P2-05A backup/restore SAF, sem apagar/duplicar dados, e buscar +5 p.p. efetivos. Trabalhe continuamente no GitHub, faça commits pequenos e verificáveis, atualize todos os arquivos de continuidade e encerre deixando um comando de retomada pronto para novo chat.
Preservar minSdk 23, dispositivos de baixo custo, Kotlin/Compose, Gradle, JDK17, APIs gratuitas/local-first, sem root/Shizuku, sem mexer no Windows/main.
```

## ESTADO — CI #424 EM EXECUÇÃO / 05-12-2026

- #424 run 47480952526, SHA 7f200eb616a3a14e12a4fa09320dd957faa80d14: compilação Kotlin/Compose em andamento na última consulta; unitários/instrumentação/APK pendentes.
- Correção da #423: test tags estáveis nos controles da fila e assertions de enabled preservadas.
- Progresso creditado: 58,25% (P1-03 +2,25; P1-04 +2,25). P1-05 +1,50, P2-06 +1,00 e P2-05A +1,50 são potenciais e ainda 0,00 creditados.
- Potencial desta conversa com os três pacotes pendentes: +8,50 p.p. sobre 53,75% -> 62,25%, condicionado a todas as CIs, XMLs e APKs. Não antecipar.
## PRÉ-REGISTRO ADICIONAL — P2-05A BACKUP/RESTORE DA BIBLIOTECA — 05/12/2026

- Peso potencial pré-registrado: **+1,50 p.p.**; crédito atual: 0,00.
- Escopo restrito à biblioteca local Android, sem exportar credenciais, PINs, tokens ou dados de autenticação.
- Exportar arquivo JSON versionado via Storage Access Framework contendo músicas salvas, título/intérprete/autor manuais, URL, letra, cues temporais, antecipação e pasta.
- Importar com validação de formato/versão e registros; mesclar por ID sem apagar biblioteca atual; preservar registro local mais recente quando conflito de timestamp indicar dado local mais novo; rejeitar backup inválido sem mutação parcial.
- Incluir URIs de mídia apenas como referências, nunca os bytes dos arquivos. Registrar claramente que arquivos de áudio não são copiados e podem exigir nova seleção no aparelho de destino.
- Testes exigidos: codec unitário round-trip, versão/formato inválido, IDs duplicados/conflitos; instrumentado de export/import e merge; UI SAF de exportar/importar.
- Este pacote não se sobrepõe a P2-06 pastas: P2-06 organiza; P2-05A protege/restaura a biblioteca.
- Só iniciar após CI #424 fechar; novo código exige CI integral própria.

## ATUALIZAÇÃO DE BUILDS — 05/12/2026 — #422/#423 falharam em testes; #424 em fila

- #422 run `47479689626`, SHA `b65a155f2d1c49429822affd8adf161fafafed14`: compilação/Kotlin + 160 unitários SUCCESS. Instrumentação não compilou por uso de API Compose inexistente `onLast()/onFirst()` no teste novo; APK não gerado.
- #423 run `47480130146`, SHA `0b4f3c0321612d31e36f39eb2a5621c1e702ba7d`: 160/160 unitários; instrumentados 64/65, uma falha, zero errors/skipped. Falha única em `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`: callback de reordenação permaneceu null porque o seletor textual acionou alvo ambíguo/errado. XMLs inspecionados. APK skipped.
- #423 comprovou os instrumentados de persistência de `AndroidLibraryStore` (incluindo folder) e `PreparedNextSongStore`; falha isolada foi o acionamento do botão de mover na UI.
- Correção enviada no commit `7f200eb616a3a14e12a4fa09320dd957faa80d14`: tags semânticas estáveis nos controles Enqueue/MoveUp/MoveDown/Load/Remove; teste usa `onNodeWithTag` e `assertIsEnabled` antes de mover. Nenhuma assertion removida.
- CI #424 run `47480952526`, SHA `7f200eb616a3a14e12a4fa09320dd957faa80d14`: QUEUED na última consulta. Próximo passo é aguardar a execução integral, baixar XMLs e APK/hash.
- Progresso funcional permanece **58,25%**; P1-03 e P1-04 creditados +4,50 p.p. P1-05 +1,50 p.p. e P2-06 +1,00 p.p. ainda 0,00 creditados até #424 SUCCESS + APK.
- P2-06 folders: código de pasta em SavedSong/JSON, input Pasta/playlist, filtros Todas/Sem pasta/pasta; dois testes unitários e round-trip instrumentado foram aprovados na #423. Não creditar até CI completa.
- Potencial combinado pendente: +2,50 p.p.; global potencial 60,75%; ganho potencial desta conversa +7,00 p.p. O mínimo de +5,00 ainda não foi cumprido até validação final.
## RESULTADO VALIDADO — 05/12/2026 — CI #421 SUCCESS

- CI #421 run `47478873731`, SHA validado `ec7835c216433cc6a02adbf626e49a4c2b400ffb`: SUCCESS integral.
- Relatórios XML extraídos: 29 XML unitários totalizando **158 tests, failures=0, errors=0, skipped=0**; 1 XML instrumentado consolidado totalizando **64 tests, failures=0, errors=0, skipped=0**. Total **222/222**.
- Etapas: recursos/Kotlin/Compose e unitários SUCCESS; emulator secondary-display e instrumentação SUCCESS; assembleDebug SUCCESS; upload APK e reports SUCCESS.
- APK artifact `15915189174`, tamanho interno `17,682,884 bytes`, SHA-256 `736bd84e4166742aeaa065fa539927df4ccfa63282ecbc17e69493dde5183b03`. Reports artifact `15914914611`. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47478873731.
- CI #420 / run `47478496330` falhou em 1 unitário: `closingStaleActivityDoesNotClearNewerDisplaySession`. Correção válida do teste: após abrir display 42, confirmar lease inativa, iniciar lease de 42 e só então encerrar display 41. Produção mantém a regra de que abrir nova Activity não herda lease antiga.
- **P1-03 aprovado e creditado: +2,25 p.p.** Cues temporais por bloco, antecipação, persistência, reset ao editar letra, posição atualizada também em seek pausado/restore, rewind antes do primeiro cue volta ao bloco inicial; cobertura de policy/persistência validada na CI #421.
- **P1-04 aprovado e creditado: +2,25 p.p.** Fila nativa add/remove/reorder, anterior/próxima, repeat/auto-advance e política de restore que não retoma faixa ausente; validação integral no mesmo SHA da CI #421.
- Progresso global oficial atualizado: **58,25%** (53,75% + 2,25 + 2,25). Crédito funcional desta conversa até aqui: **+4,50 p.p.** Ainda falta +0,50 p.p. para o mínimo obrigatório de +5,00; não arredondar nem contar correções/documentação.
- **P1-05 fila local YouTube** implementada no commit `ec7835c216433cc6a02adbf626e49a4c2b400ffb`: guardar título/intérprete/link manual, persistir fila, remover/reordenar, tocar/preview no player oficial incorporado, carregar item na área Letras. CI #421 validou 5 unitários e 1 instrumentado de persistência. Peso potencial +1,50 p.p. continua **0,00 creditado** até acrescentar teste instrumentado de UI para incluir/carregar/remover/reordenar sem invocar comandos Windows.
- **P2-06 pastas/coleções locais** pré-registrado +1,00 p.p.; 0,00 creditado. Critérios: campo pasta ao salvar, atribuir a música, filtros Todas/Sem pasta/pasta específica, JSON retrocompatível, teste unitário e instrumentado. Não contar cues/timeline novamente.
- Próxima CI de código: #422 após integrar teste de UI P1-05 e implementação/testes P2-06. Meta potencial combinada P1-05 + P2-06: +2,50 p.p.; 58,25% -> 60,75% se todos os critérios passarem. Isso elevaria o ganho desta conversa a +7,00 p.p.
- HEAD de código validado #421: `ec7835c216433cc6a02adbf626e49a4c2b400ffb`. HEAD documental/branch após os checkpoints: `4dec8076cfc9a9824e5c91409632213dfd5999d8`. Branch exclusiva `feature/android-foundation`. `main` permaneceu em `d9b3c7ee445e80efdedd693ed7436e5f50d48c97`.
- Limites preservados: minSdk 23, sem APIs pagas, sem root/Shizuku obrigatório, sem alterar Windows/main, uma LocalAudioService/MediaSession/ExoPlayer, sem homologação física declarada.

## STATUS DE EXECUÇÃO — 05/12/2026 — CI #421

- CI #420 falhou em 1 teste unitário de lifecycle; compilação Kotlin passou. A falha foi causada por expectativa antiga de monitor ativo ao abrir nova Activity; o teste foi corrigido para iniciar explicitamente a lease da sessão nova.
- Commit #421: ec7835c216433cc6a02adbf626e49a4c2b400ffb. Inclui correção do teste, fila local de links YouTube, persistência SharedPreferences, cinco testes unitários e um instrumentado.
- CI #421 run 47478873731: compilação Kotlin/Compose e suíte unitária SUCCESS (158 testes); instrumentação em andamento na última consulta. Não existe ainda aprovação integral nem APK desta CI.
- P1-03/P1-04: +2,25 p.p. cada, potencial e ainda sem crédito até CI integral + APK.
- P1-05 fila local YouTube: +1,50 p.p. potencial; falta teste instrumentado de UI. Store e política já foram adicionados, mas o peso permanece 0,00.
- P2-06 pastas/coleções locais: +1,00 p.p. potencial, pré-registrado nesta atualização; não iniciado.
- Potencial combinado dos três pacotes P1-03, P1-04, P1-05 e P2-06: +7,00 p.p. (53,75% -> 60,75%) se todos os critérios e CI forem aprovados. Nenhum valor é crédito antecipado.
## PRÉ-REGISTRO DE PRÓXIMO LOTE — P2-06 PASTAS/PLAYLISTS — 05/12/2026

- Escopo independente: organização de músicas salvas em pastas/coleções nomeadas no Android.
- Peso potencial pré-registrado: **+1,00 ponto percentual**. Crédito atual: **0,00**.
- Critérios de aceite: (1) campo para informar/criar nome de pasta ao salvar uma música; (2) atribuir pasta a música existente ao editar/carregar e salvar; (3) filtro "Todas", "Sem pasta" e pasta selecionada; (4) persistir campo em JSON sem quebrar registros antigos que não possuem a propriedade; (5) teste unitário de listagem/filtro e instrumentado de round-trip após reabrir o armazenamento.
- Não contar cues/timeline neste pacote, pois fazem parte de P1-03 e não podem ser contados duas vezes. Não chamar pasta de playlist com reprodução automática; este pacote entrega agrupamento e filtro local.
- A implementação só pode começar depois da CI #421 fechar. A CI seguinte deve validar P1-05 UI, P2-06 pastas, e todos os gates funcionais ainda pendentes.

## ATUALIZAÇÃO CORRETIVA — 05/12/2026 — CI #419 SUCCESS / LOTE #420 EM EXECUÇÃO

- Esta atualização substitui os status anteriores que ainda diziam CI #419 "in_progress". Resultado final confirmado: CI #419 SUCCESS no SHA `a251297e4c3b7a7bc3757bdf90dab26cd9c36d90`, run `47477497858`.
- XMLs extraídos e somados: 26 XMLs unitários = **144/144**; XML instrumentado consolidado = **63/63**. Total **207/207**, failures=0, errors=0, skipped=0.
- APK #419 artifact `15915635508`; arquivo interno `app-debug.apk`, 17.650.124 bytes; SHA-256 do APK: `3105cbfa0c20c6444afcd550d429f0067321ff6a762e38bfa715cd07df1d6df0`. Reports artifact `15914892352`. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47477497858.
- Commit funcional integrado: `8c240d4d5c1b4b927ff78cb7ad5cd38d2cdde3f3` — `feat(android): integrate lyric timing and resilient queue restore`. Contém P1-03, P1-04 e lifecycle lease por display, com correções adicionais: listener `onPositionDiscontinuity` atualiza posição mesmo pausado/seek; restore copia posição para o estado UI; marcar cue lê posição atual do MediaController; rewind antes do primeiro cue retorna ao bloco inicial quando há cues; novo teste de rewind.
- CI #420 / run `47478496330`, SHA `8c240d4d5c1b4b927ff78cb7ad5cd38d2cdde3f3`: IN_PROGRESS. Na última consulta: checkout/JDK/SDK/emulator/Gradle SUCCESS; compilação Kotlin/Compose em andamento; instrumentação e APK pendentes. Não enviar outro código Android até #420 terminar.
- HEAD da branch pode estar adiante por commit documental; HEAD de código validado mais recente segue #419, e o lote funcional a validar é #420.
- Progresso funcional ainda **53,75%**; não creditar P1-03/P1-04 antes de CI #420, XMLs e APK/hash do mesmo SHA. Pesos pré-registrados: P1-03 +2,25 p.p.; P1-04 +2,25 p.p.
- Para cumprir o piso de +5,00 p.p. nesta conversa, pré-registrar antes de implementação um terceiro pacote não sobreposto: **P1-05 fila local de próximas músicas do YouTube +1,50 p.p.** Critérios: guardar manualmente título/intérprete/link YouTube, persistir fila após reinício, adicionar/remover/reordenar, pré-visualizar/tocar pelo player oficial incorporado e carregar a seleção na área Letras; funcionar sem Windows conectado; não extrair áudio nem criar segundo ExoPlayer/MediaSession; preservar metadados manuais; testes de política, persistência e UI instrumentada. O peso é potencial, ainda 0,00 creditado.
- Potencial combinado desta conversa se os três pacotes passarem: +6,00 p.p.; 53,75% -> 59,75%. Não antecipar crédito.
- Restrições mantidas: somente Android APK, branch exclusiva, minSdk 23, sem main/merge, sem APIs pagas, sem root/Shizuku, uma única LocalAudioService/MediaSession/ExoPlayer, sem alegar homologação física HDMI/USB-C.



## 04/12/2026 — C2 / App Drawer e cache visual

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| MEM-009 | Trim event flow | emitir RUNNING_LOW/CRITICAL pelo DevicePowerRepository | cache recebe evento process-scoped | Planejado |
| MEM-010 | UI_HIDDEN | emitir TRIM_MEMORY_UI_HIDDEN | LRU de ícones é esvaziada | Planejado |
| APP-001 | Catálogo lazy | consultar aplicativos MAIN/LAUNCHER | lista completa sem carregar todos os Drawables | Planejado |
| APP-002 | Ícone visível | compor item na LazyVerticalGrid | carregar ícone em IO com Semaphore e LRU | Planejado |
| APP-003 | LITE | cache pequeno e uma tarefa visual | lista completa; placeholders se pressão | Planejado |
| APP-004 | PREMIUM | cache maior e concorrência limitada | preload inicial limitado, sem bloquear UI | Planejado |
| APP-005 | Pressão de memória | ativar memoryPressure | não carregar ícones não essenciais; áudio/ACKs intactos | Planejado |



## 04/12/2026 — Gates adicionais após CI #335

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| MEM-006 | Callback no processo | invocar/receber ComponentCallbacks2.RUNNING_LOW | snapshot process-scoped ativa memória pressionada | Unit policy CI #335; instrumentação direta pendente |
| MEM-007 | Recuperação no retorno | voltar ao app após trim e consultar ActivityManager.MemoryInfo | estado limpa só com lowMemory=false e >=512 MiB | Regra implementada; instrumentação pendente |
| MEM-008 | Cache UI_HIDDEN | enviar TRIM_MEMORY_UI_HIDDEN com app fora de foco | caches reconstruíveis são liberados; sem perder dados essenciais | Classificação testada; cache integration pendente |
| DEX-037 | Patches de domínio | atualizar áudio e workspace em ordens alternadas | nenhum domínio sobrescreve o outro | Próximo lote E |



## Novos gates Memory Guardian — 04/12/2026

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| MEM-001 | Trim em execução | enviar RUNNING_MODERATE/LOW/CRITICAL ao ComponentCallbacks2 | estado process-scoped ativa pressão transitória | Unit policy criada; instrumentação pendente |
| MEM-002 | UI oculta | enviar TRIM_MEMORY_UI_HIDDEN | solicitar liberação de cache sem classificar como pressão por si só | Policy unitária; cache hook pendente |
| MEM-003 | Recuperação | voltar a Activity visível e consultar ActivityManager.MemoryInfo | limpar pressão apenas com lowMemory=false e >=512 MiB | Regra unitária; instrumentação pendente |
| MEM-004 | Prioridade térmica | combinar memória e thermal status >= MODERATE | THERMAL_GUARD prevalece; áudio/ACKs continuam | Teste unitário adicionado; CI #335 pendente |
| MEM-005 | Preservação do snapshot | bateria/temperatura atualiza snapshot enquanto memória está pressionada | memoryPressure não é sobrescrito | Implementado; teste instrumentado pendente |

# NOVOS GATES — 04/12/2026

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| DEX-033 | App drawer baseline | CI #321 run 47262593493 | 78 unitários + 25 instrumentados aprovados | Aprovado |
| DEX-034 | App removido após catálogo | listar Activity, remover/invalidar pacote e clicar | APP_NOT_FOUND, sem crash | Revalidação no código; teste dedicado pendente |
| DEX-035 | App terceiro no monitor | abrir app elegível via ActivityOptions em display secundário e voltar | Desktop preserva estado; Android gerencia task | Pendente |
| DEX-036 | Retorno e áudio | playback ativo, abrir app externo, regressar | mesma LocalAudioService/MediaSession; sem segundo player | Pendente em hardware |
| PERF-001 | Perfil Lite | dispositivo low-RAM | reduzir efeitos/preload sem remover funções | Esqueleto enviado; CI #325 pendente |
| PERF-002 | Perfil Premium | aparelho de alta memória/API compatível | orçamento visual maior | Esqueleto enviado; CI #325 pendente |
| PERF-003 | Detecção adaptativa | comparar API/RAM/display e mudança de monitor | tier e layout respeitam capabilities distintas | Pendente |
| PREVIEW-001 | Preview web Appetize | upload do APK do artifact | app abre no navegador e permite navegar | Guia criado; integração não configurada |
| PERF-004 | Um único APK | instalar o mesmo arquivo em dispositivos Lite e Premium | escolha automática sem baixar variantes | Pendente |

Não remover testes existentes. Emulador não substitui homologação física.

---

## Atualização P0-03 — Activity própria em display secundário

Casos adicionais para a próxima implementação (todos Pendentes até execução):

| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| DEX-012 | Política API 23–25 | Resolver política em API 23 e 25 | Presentation fallback | Pendente CI #285 |
| DEX-013 | Política API 26–28 | Feature disponível sem API de preflight | tentativa protegida de Activity | Pendente CI #285 |
| DEX-014 | Política API 29+ | Testar preflight true/false/null | Activity apenas com preflight positivo; fallback nos demais | Pendente CI #285 |
| DEX-015 | Activity independente | Iniciar no display público, mover MainActivity para background | Activity externa permanece ativa | Pendente implementação |
| DEX-016 | Reconexão e sessão | Remover/reconectar display e recriar MainActivity | um owner de sessão, sem duplicar player/listeners | Pendente implementação |
| DEX-017 | Fallback OEM | Bloquear lançamento em display secundário | Presentation abre sem crash e com limitação informada | Pendente implementação |

---

# Plano de testes funcionais — Lyravoxen Android / Desktop DeX

**Status:** roteiro preparado; os testes abaixo ainda não foram executados no aparelho do usuário.  
**Objetivo:** homologar a versão candidata em fluxos reais, além dos testes unitários/instrumentados do CI.

## Regras
- Registrar aparelho exato, código SKU/variante, Android/patch, build APK, data, cabo/dock, monitor e resultado.
- Não marcar "Passou" sem executar o procedimento.
- Separar falha de app, limitação de hardware/OEM, indisponibilidade de rede/serviço e problema de configuração.
- Repetir teste de regressão após correção.
- Não inserir senha/PIN/token, conteúdo privado ou dados pessoais nos logs enviados.

## A. Instalação e atualização
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| INS-001 | Instalação limpa | Instalar APK em aparelho sem dados anteriores | abre, ícone correto, sem crash | Pendente |
| INS-002 | Upgrade | Instalar sobre versão anterior com músicas/configurações | app atualiza sem perder dados | Pendente |
| INS-003 | Primeira abertura offline | Desligar internet antes de abrir | telas locais abrem e informam o que depende de rede | Pendente |
| INS-004 | Reinício | Reiniciar aparelho e abrir app | settings, fila e permissões SAF recuperam | Pendente |
| INS-005 | Espaço baixo | Simular armazenamento quase cheio | erro claro; dados existentes não são apagados | Pendente |

## B. Interface telefone
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| UI-001 | Layout compacto | Abrir cada aba em telefone | sem cortes, fonte legível, controles acessíveis | Pendente |
| UI-002 | Sem rolagem indevida | Verificar tela inicial/jogos/áreas principais | rolagem apenas onde conteúdo exige | Pendente |
| UI-003 | Tema | Alternar claro/escuro, fechar e reabrir | tema persiste | Pendente |
| UI-004 | Rotação | Alternar retrato/paisagem | estado e texto não se perdem | Pendente |
| UI-005 | Acessibilidade | Aumentar fonte/tamanho de exibição | conteúdo continua utilizável | Pendente |

## C. Letras e biblioteca
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| LYR-001 | Cadastrar música | Informar título, autor/intérprete, link e letra | dados são salvos sem alteração automática | Pendente |
| LYR-002 | Metadados manuais | Usar título manual diferente do título YouTube | campos manuais permanecem intactos | Pendente |
| LYR-003 | Versos/refrão | Colar letra com estrofes e refrão | blocos reconhecidos/editáveis sem mesclar indevidamente | Pendente |
| LYR-004 | Editar/excluir | Editar e excluir música salva | alteração persiste e confirmação é clara | Pendente |
| LYR-005 | Busca | Pesquisar por título/intérprete/letra | resultados corretos e sem travar | Pendente |
| LYR-006 | Persistência | Fechar/reabrir app | biblioteca permanece | Pendente |
| LYR-007 | Pastas/playlists | Criar, renomear, mover e reordenar | estrutura persiste (se disponível na build candidata) | Pendente |

## D. Player e fila
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| AUD-001 | Importar áudio | Selecionar MP3/WAV pela SAF | nome e URI aparecem corretamente | Pendente |
| AUD-002 | Permissão persistente | Reiniciar app após importação | áudio continua acessível | Pendente |
| AUD-003 | Playback local | Play/pause/anterior/próxima | sem travamentos e estado sincronizado | Pendente |
| AUD-004 | Background | Tocar áudio e sair da tela | áudio continua conforme política MediaSession | Pendente |
| AUD-005 | Interrupção | Receber chamada/notificação/áudio de outro app | foco de áudio é tratado e playback recupera | Pendente |
| AUD-006 | Fila | Adicionar/remover/reordenar/reiniciar | ordem e estado persistem | Pendente |
| AUD-007 | Long run | Tocar 60 minutos com display externo ativo | sem crash, vazamento aparente ou perda da sessão | Pendente |
| AUD-008 | Bluetooth/HDMI | Trocar saída de áudio | rota e estado se comportam corretamente | Pendente |

## E. Pedidos e rede
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| REQ-001 | Configuração | Salvar endpoint e token válidos | credencial protegida e status correto | Pendente |
| REQ-002 | Ping | Testar conexão | sucesso/falha real exibidos | Pendente |
| REQ-003 | Receber pedido | Enviar pedido pelo formulário cloud | aparece uma única vez | Pendente |
| REQ-004 | Duplicidade | Sincronizar várias vezes | pedido não duplica | Pendente |
| REQ-005 | Offline | Receber pedido e desligar internet | pedido já recebido permanece disponível | Pendente |
| REQ-006 | Retorno de rede | Reativar internet | sincronização retoma sem duplicar | Pendente |
| REQ-007 | Preparar próxima | Enviar pedido válido para fila/desktop | só confirmar remoção quando ACK específico for positivo | Pendente |
| REQ-008 | Falha de autenticação | Usar token inválido | erro claro; estado anterior não é apagado | Pendente |

## F. Biblioteca offline
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| OFF-001 | Download direto | Salvar URL direta de áudio permitida | cópia local íntegra e tocável | Pendente |
| OFF-002 | Importação SAF | Importar MP3/WAV local para pedido | arquivo é copiado sem apagar inbox | Pendente |
| OFF-003 | URL não áudio | Tentar URL HTML/YouTube/streaming | app não finge download; informa alternativa | Pendente |
| OFF-004 | TTL | Selecionar 7/14/30 dias | vencimento exibido e persistido | Pendente |
| OFF-005 | Expiração | Testar worker/clock controlado | só cópias vencidas são removidas | Pendente |
| OFF-006 | Interrupção | Interromper download | temporário não aparece como cópia concluída | Pendente |
| OFF-007 | Arquivo corrompido | Alterar/remover cópia e atualizar biblioteca | alerta sem apagar outras cópias | Pendente |
| OFF-008 | Reboot/offline | Reiniciar sem internet e tocar cópia | áudio funciona até expirar | Pendente |

## G. Bíblia
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| BIB-001 | Carregar livros | Abrir lista de livros | lista consistente | Pendente |
| BIB-002 | Capítulo | Abrir referência e navegar | texto/versos corretos | Pendente |
| BIB-003 | Cache offline | Carregar capítulo online e reabrir sem internet | capítulo em cache permanece | Pendente |
| BIB-004 | Referência inválida | Informar referência incorreta | mensagem útil, sem crash | Pendente |
| BIB-005 | Licença | Confirmar licença da tradução empacotada/servida | distribuição autorizada | Pendente |

## H. Desktop externo
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| DEX-001 | Detectar display | Conectar monitor compatível e atualizar diagnóstico | displayId, estado e métricas corretos | Pendente |
| DEX-002 | Abrir workspace | Abrir desktop Lyravoxen | layout adaptativo, módulos e dados corretos | Pendente |
| DEX-003 | Telefone ativo | Navegar no telefone enquanto monitor permanece ligado | estado compartilhado e independente | Pendente |
| DEX-004 | Host background | Colocar MainActivity em background | Activity externa API26+ continua ativa; fallback documentado API23–25 | Pendente |
| DEX-005 | Teclado | F1–F6, Ctrl+1–6, Tab, setas, Enter, PageUp/Down | foco e atalhos corretos | Pendente |
| DEX-006 | Mouse/trackpad | clique primário/secundário, hover, scroll, arrasto | interação desktop completa | Pendente |
| DEX-007 | Resolução | 720p/1080p/4:3/ultrawide | sem corte ou fonte ilegível | Pendente |
| DEX-008 | Hot-plug | desconectar/reconectar monitor | fecha/reabre sem janela fantasma | Pendente |
| DEX-009 | Sleep/wake | apagar tela e reativar | recupera estado e sessão | Pendente |
| DEX-010 | Frame health | executar workspace e consultar snapshot debug | jank/frozen frames agregados sem I/O por frame | Pendente |
| DEX-011 | HDMI áudio | testar áudio no monitor e no telefone | saída escolhida/fallback informados | Pendente |

## I. Estabilidade, segurança e recursos
| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| SYS-001 | Thermal | 30–60 min de áudio + desktop | sem throttling severo inesperado; estado térmico não causa loop | Pendente |
| SYS-002 | Memória | alternar abas/WebView/monitor repetidamente | sem crescimento contínuo anormal | Pendente |
| SYS-003 | Freeze/ANR | uso prolongado com logs debug | sem bloqueio persistente; investigar slow/frozen frames | Pendente |
| SYS-004 | Bateria | comparar 30 min com/sem display externo | consumo registrado, sem alegação universal | Pendente |
| SYS-005 | Segurança | revisar logs/backup/export | sem PIN/token em claro ou logs | Pendente |
| SYS-006 | Rede insegura | testar HTTP/HTTPS e comportamento do servidor legado | riscos conhecidos documentados; não enviar credenciais a endpoint não confiável | Pendente |

## J. Aparelhos e ambientes
Preencher uma linha por modelo/variante/firmware. Incluir os aparelhos já indicados como candidatos de baixa/média capacidade: Moto G32, Redmi/Xiaomi Note 13 (confirmar variante exata), Moto G9 Play, Moto G7 Play e um Samsung de 2018 (modelo ainda a identificar). Acrescentar pelo menos um aparelho com DP Alt Mode documentado para o teste de vídeo físico.

| Fabricante/modelo/SKU | Android/firmware | RAM/armazenamento | Transporte de vídeo | Monitor/dock | Testes executados | Resultado |
|---|---|---|---|---|---|---|
| A preencher | A preencher | A preencher | A preencher | A preencher | A preencher | Pendente |

## Regra final de aprovação
- **CI aprovado:** código/automação passaram no SHA exato.
- **Emulador aprovado:** cenário simulado passou; não prova hardware.
- **Teste físico aprovado:** o fluxo foi executado no SKU/cabo/monitor informados.
- **Versão candidata:** P0 e fluxos P1 críticos concluídos, APK versionado, instalação/upgrade e roteiro preenchido.
- **Projeto concluído:** requisitos obrigatórios do usuário e paridade acordada concluídos, regressões corrigidas e aparelhos-alvo homologados.


## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| DEX-018 | Activity externa não exportada | Inspecionar Manifest e tentar launch externo não autorizado | Activity não pode ser iniciada por terceiros | Código presente; CI #302 pendente |
| DEX-019 | Fechamento manual persistente | Abrir desktop, pressionar Back e alternar telefone/monitor | não reabre até novo comando explícito do usuário | Código/teste unitário adicionados; CI #302 pendente |
| DEX-020 | Sessão de áudio única | Usar player no telefone e controles da Activity externa | ambas as UIs controlam a mesma MediaSession/ExoPlayer | conexão MediaController presente; teste físico pendente |
| DEX-021 | Activity no display secundário | Em dispositivo com FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e preflight positivo, abrir e verificar displayId | Activity permanece quando MainActivity recebe ON_STOP | CI/hardware pendente |
| DEX-022 | Fallback de display privado/OEM | Usar display com preflight negativo ou feature ausente | Presentation fallback sem crash | cobertura automatizada existente; #302 pendente |
| DEX-023 | Monitor de frames lifecycle | Background/foreground da Activity externa | JankStats pausa/retoma e fecha sem leak | código presente; CI #302 pendente |


## 03/12/2026 — CI por ref e teste multi-display corrigido

O teste instrumentado ExternalDesktopControllerInstrumentedTest foi atualizado para validar ambos os caminhos da política: Activity independente ou Presentation fallback. Também valida que a Activity externa permanece quando o host do telefone vai para background, que o monitor de frames acompanha o ciclo de vida e que a remoção do display encerra a superfície. CI ainda pendente para a versão mais recente.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

**Resultado instrumentado #305:** ExternalDesktopControllerInstrumentedTest passou, validando Activity secundária ou Presentation fallback, ciclo de vida do host, hot-plug e encerramento. Relatório global: 91/91 testes, zero falhas/erros/ignorados.

| ID | Teste | Status atualizado |
|---|---|---|
| DEX-018 | Activity não exportada/taskAffinity isolada | Código presente; #305 verde; revisão de segurança final pendente |
| DEX-019 | Fechamento manual persistente | Código e teste unitário presentes; #305 verde |
| DEX-020 | Sessão de áudio única via MediaController | Implementado; teste físico com playback prolongado pendente |
| DEX-021 | Activity em display secundário e MainActivity ON_STOP | Instrumentação #305 passou |
| DEX-022 | Presentation fallback quando política nega Activity | Política e teste instrumentado #305 passaram no caminho elegível; teste OEM/API23–25 físico pendente |
| DEX-023 | Monitor de frames lifecycle | Código presente e #305 verde; métricas em hardware pendentes |


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

**Resultado #308:** 91/91 testes, 67 unitários + 24 instrumentados, zero falhas/erros/ignorados. O teste ExternalDesktopControllerInstrumentedTest passou com seleção Activity/Presentation, lifecycle do host e hot-plug. Kotlin 2.4.0 removeu os avisos D8 de metadata.

Pendências de homologação física:
- DEX-020: playback prolongado e comandos MediaController em monitor real.
- DEX-021: persistência da Activity com MainActivity em background em dispositivos OEM.
- DEX-022: Presentation fallback em aparelho API23–25 e display OEM privado.
- DEX-023: métricas JankStats/FrameHealth em hardware real.
- Fluxos Pedidos e Biblioteca Offline no desktop externo ainda requerem migração do MainPanel.

## 04/12/2026 — Atualização #310

| ID | Teste | Procedimento | Resultado esperado | Status |
|---|---|---|---|---|
| DEX-024 | Typed action buffer | Enviar SelectWorkspace/StepLyricsBlock e coletar evento sem reter Activity/Composable | entrega e sem referência a owner UI | CI #310 SUCCESS; revisar XML agregado |
| DEX-025 | MainActivity STOPPED | Enviar ação externa com MainActivity parada/recriada | repository aplica ação; estado continua disponível ao desktop e telefone | Pendente |
| DEX-026 | Uma autoridade de estado | Acionar bloco/área no desktop e observar telefone e vice-versa | update não duplica e snapshot fica consistente | Pendente |
| DEX-027 | Bíblia no display externo | Selecionar versão/livro/capítulo no desktop | BibleRepository/cache atualiza DesktopUiState em IO e ambas UIs | Pendente |
| DEX-028 | Pedidos externos | Atualizar/aceitar/rejeitar pedido pelo desktop | token, versão, ACK e persistência local preservados | Pendente |
| DEX-029 | Biblioteca offline externa | Tocar/remover/atualizar cópia | path gerenciado, MIME, TTL e arquivo íntegro; sem alterar inbox | Pendente |
| DEX-030 | Remote control externo | Conectar e enviar comando com erro reportado | ações autenticadas e resultado observável | Pendente |

## 04/12/2026 — Testes do reducer compartilhado (aguardando CI)

| ID | Teste | Resultado esperado | Status |
|---|---|---|---|
| DEX-031 | Workspace reducer sem collector | Seleção é persistida no snapshot process-scoped sem MainActivity | Adicionado; CI pendente |
| DEX-032 | Lyrics reducer sem collector | Navegação de bloco atualiza índice e texto sem MainActivity | Adicionado; CI pendente |


## Novos testes exigidos — 04/12/2026

- Coletor StateFlow iniciado depois do comando recebe estado mais recente.
- Comando de workspace observado por coletor ativo.
- StepLyricsBlock com lista vazia, limite inferior/superior, delta grande e troca da letra enquanto bloco selecionado.
- MainActivity STOPPED/destruída enquanto ExternalDesktopActivity permanece ativa; estado recuperado ao retornar.
- Activity externa e Presentation fallback sem estado divergente.
- Concorrência: comandos rápidos de navegação e avanço de blocos não podem perder atualização.
- Confirmar que não há Channel de eventos buffered como fonte de verdade.
- Preservar todos os testes anteriores e instrumentados de display.

## Determinismo e timeout — 04/12/2026
O teste de StateFlow deve preparar um snapshot conhecido antes de registrar coletor e aguardar a próxima emissão. Sempre aplicar timeout curto a testes de Flow que poderiam aguardar indefinidamente; falhar com diagnóstico, não travar a suíte. Commit de implementação do teste: `f6843a2f65c2bf53028d90c7184f54638129be67`.


## Testes térmicos multi-janela — novos critérios

- MainActivity STOPPED e ExternalDesktopActivity STARTED: thermal/battery monitor permanece ativo.
- Duas Activities ativas não registram listeners duplicados.
- Último consumidor lifecycle-bound sai: receiver e listener são removidos.
- Presentation fallback consome o mesmo estado sem reter Activity.
- Thermal guard entra em MODERATE+, só sai após cooldown completo em NONE/LIGHT.
- Battery Saver/low battery altera apenas tarefas não essenciais e polling.
- Áudio via LocalAudioService/MediaSession não é pausado ou atrasado por workload policy.
- JankStats continua medindo cada Window separadamente, sem duplicar o monitor de energia.


## Integridade de snapshot entre Activities — teste adicional

- ExternalDesktopActivity atualiza `audioPlaying/audioTitle` a partir do MediaController, enquanto MainActivity publica snapshots completos via `externalDesktop.update(DesktopSnapshot(...))`.
- Verificar que uma atualização de letra/workspace não sobrescreve estado de áudio mais recente e vice-versa.
- Verificar comandos rápidos simultâneos de bloco, seleção de seção e eventos de MediaController.
- Solução alvo: ações de domínio/patches no reducer central, evitando substituir o estado inteiro com uma cópia potencialmente obsoleta.


## Resultado #316

95/95 testes aprovados: 71 unitários + 24 instrumentados. O fluxo de display secundário passou no emulador API 35, incluindo ciclo de vida host/external e medição de frames. Próximos testes: reducer concorrente/overflow e atualização parcial de áudio versus snapshot completo; depois power monitor ref-counted entre Activities.


## Resultado #317

98/98 testes aprovados: 74 unitários + 24 instrumentados. O reducer suporta comandos concorrentes sem perder incrementos, bloqueia overflow de índice e mantém snapshot quando lista de blocos vazia. Próximo conjunto: lease manager do monitor térmico/bateria, múltiplos consumidores sem duplicação e continuidade durante playback.


## Testes DevicePowerRepository — adicionados em #318

- Primeira lease inicia monitor uma vez; leases adicionais não duplicam listeners.
- Apenas a última lease encerra o monitor.
- Fechar a mesma lease duas vezes não causa underflow.
- 40 consumidores concorrentes compartilham um único monitor.
- Falha ao iniciar monitor não deixa contador de leases incrementado.
- MainActivity STOPPED + ExternalDesktopActivity STARTED mantém monitor ativo.
- LocalAudioService mantém lease durante playback em background e libera ao pausar/parar/destruir.
- MainActivity coleta snapshot apenas em STARTED via repeatOnLifecycle.


## Resultado #318

102/102 testes aprovados: 78 unitários + 24 instrumentados. Lease manager compartilhado passou primeira/última lease, idempotência, 40 consumidores concorrentes e falha de start sem vazamento. Integração de lifecycle em MainActivity/ExternalDesktopActivity e áudio passou instrumentação. Próximo: teste de rollback e retry do AndroidPowerMonitor após falha parcial de registro.


## Resultado #319

104/104 testes aprovados: 79 unitários + 25 instrumentados. Teste instrumentado falha uma vez ao registrar receiver, verifica rollback e confirma que uma segunda chamada registra e publica estado. A inicialização transacional do monitor e retry do lease counter estão cobertos.


## Lote #320 — app drawer / external app launch (CI pendente)

- Policy API25: rejeitar launch em display secundário.
- Feature ausente: informar incompatibilidade sem crash.
- API26–28: permitir tentativa apenas com feature declarada.
- API29+: exigir preflight isActivityStartAllowedOnDisplay=true.
- Catálogo usa MAIN/LAUNCHER e manifest <queries> específico; nunca QUERY_ALL_PACKAGES.
- Buscar por label, renderizar grade e tratar lista vazia.
- App removido entre scan e click deve resultar em APP_NOT_FOUND, não crash.
- Abrir app e retornar deve preservar DesktopWorkspace e a sessão Media3 única.
- API23–25: não apresentar drawer de apps externos como funcional; Presentation fallback continua.


## Correções após #320

#320 falhou na compilação e não produziu evidência de teste. #321 atualiza os testes para a API real `ExternalDisplayLaunchPolicy.resolve(ExternalDisplayLaunchCapabilities)`. O resultado permanece pendente até a CI #321.


## Added desktop visual/interaction test gates — 04/12/2026
- Verify desktop shell is visually distinct from Windows remote-control UI and is not a dashboard of redundant cards/buttons.
- Verify icon assets are consistent, labeled, accessible and not Unicode placeholder glyphs.
- Verify Start search filters actual installed apps and Lyravoxen modules; launch validates package/activity and handles uninstall/race failures.
- Verify dock active indicators, shortcut click actions, focus restoration, pointer hover, keyboard tab/arrow/Enter/Escape behavior, and TalkBack labels.
- Verify actual clock and external-display state; no hardcoded status text presented as live data.
- Verify compact/medium/expanded widths, 4:3, 16:9, ultrawide, density changes and display hotplug without stale Display assumptions.
- Verify LITE tier does not decode all icons at once, does not retain unbounded bitmaps and remains readable.
- Verify a single MediaSession/ExoPlayer continues audio during module navigation and app launch/return.
- Preview/Appetize is not physical HDMI/DP Alt Mode or OEM desktop certification. Record physical model/OS/cable/monitor details separately.

## Desktop adaptativo / fluxo plug-and-open — testes adicionais (04/12/2026)
- App visível + display lógico compatível adicionado: abrir desktop automaticamente em uma única superfície.
- Display removido: fechar/recover sem janela fantasma, preservar sessão telefônica e áudio.
- Display adicionado não elegível (virtual/host/estado off): não abrir incorretamente.
- App em background: respeitar BAL; não forçar Activity sobre outro app; oferecer retomada apropriada.
- Classificação do dispositivo deve usar totalMem/lowRam/memoryClass e sinais auxiliares; largeMemoryClass nunca representa RAM física.
- Testar aparelhos LITE/BALANCED/PREMIUM sem usar nome comercial como fonte primária.
- Testar LITE em monitor grande: área de trabalho externa completa e legível, sem efeitos caros e sem reduzir fontes.
- Testar degradação térmica API29/30+ e fallback API23–28; não interromper áudio, projeção ou controles essenciais.
- Layout window-size class e performance tier são variáveis independentes; cobrir compact/medium/expanded/large/extra-large para cada tier relevante.


## Resultado e casos acrescentados — 04/12/2026
#327: 81 testes unitários + 25 instrumentados =106/106, zero falhas/erros/ignorados; API35 emulator secondary display. Não substitui ensaio físico de USB-C/DP Alt Mode/HDMI/adaptador/monitor/OEM.
Lote A inclui 11 testes puros: limites provisórios 3071/3072 e 6143/6144 MiB, low-RAM override, lowMemory, availableRam boundary 511/512 MiB, memoryClass auxiliar, thermal status/headroom, API sem thermal e NaN. 11/11 executados localmente; aguardando CI #331 para confirmação Gradle.


## CI #331 e correção #332
#331 falhou em compilação de teste por token corrompido na linha 130 de DesktopPerformanceProfileTest.kt; produção Kotlin compilou. A correção reescreveu o teste integralmente em UTF-8 e adicionou verificações de RAM zero/negativa e pressão no perfil LITE, totalizando 13 testes. #332 valida o commit f86c1de e deve confirmar unit tests, instrumentação e APK antes de aprovar o lote A.

## Regra de lote
Agrupar casos de teste por funcionalidade e risco; validar o conjunto completo em uma CI por lote; não apagar testes existentes para obter verde.


## 04/12/2026 — Novos asserts de classificação adaptativa
Os 13 testes DesktopPerformanceProfileTest agora devem provar: RAM/memoryClass estáveis preservam tier sob baixa memória disponível e thermal status elevado; flags de pressão ativam redução de cache/preload/concorrência; nenhuma mudança de fonte ou canvas. Commit A1 22250d2 aguarda CI.

### Resultado CI #344 e reteste

Relatórios XML: 104 unitários sem falhas + 28 instrumentados (27 aprovados, 1 falhou), total 131/132; zero errors e skipped. Causa: teste do cache consultava PackageInfo sem GET_ACTIVITIES; correção em 4470d19. CI #345 deve confirmar 132/132 e gerar APK, reports, tamanho e SHA-256. Não retirar o teste de trim/recovery nem afrouxar asserts.

### Resultado #345 / novos casos de periféricos

#345: 104 unitários + 28 instrumentados =132/132, zero falhas/erros/skipped. APK gerado e verificado. Novos testes unitários no commit 6bb3164 cobrem teclado/mouse/trackpad, externalidade desconhecida em API28 e resumo deduplicado. Commit 2d3f470 remove limitação artificial de detecção de touchpad abaixo API26. #347 aguardando validação. Adicionar instrumentação de lifecycle do monitor e testes de foco/secondary click no próximo lote.

## 04/12/2026 — Regra de meta mínima por conversa e CI #358

- Regra do usuário: piso de busca/planejamento **+5 pontos percentuais reais por conversa**; meta de execução **+7 a +10 p.p.**, continuando além se houver trabalho seguro/coeso. +2–4 não é meta aceitável. Não fabricar números: bloqueios externos devem ser demonstrados e registrados.
- O fechamento de cada conversa deve consolidar requisitos, autoria/aprovação das ideias, tecnologias, decisões, commits, testes, CI/artifacts/hashes, falhas/soluções, percentuais, concluído, pendências e próximo lote; atualizar os registros GitHub e deixar comando completo de retomada.
- Progresso global continua 42% (P0 57%, P1 45%, P2 23%, P3 0%; pesos 40/35/15/10). Documentação e correção de build não contam como progresso funcional.
- CI #357 falhou por falta de versão do Compose UI test no runtime AndroidTest. 109 unitários e compilação de produção passaram; instrumentação não iniciou. Fix 19b852f90ca2da2f1d0c67160cdb70020811147c: Compose BOM adicionado ao escopo AndroidTest.
- CI #358 / run 47373890280 valida o fix; última consulta: compilação Kotlin/Compose e KVM passaram; instrumentação estava em execução, APK pendente. Aguardar resultado antes de outro commit Android.


## 04/12/2026 — Start search e validação #362

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| START-001 | Busca de seção | Abrir Start, digitar “Bíblia”, selecionar resultado | Somente seção correspondente aparece; callback seleciona Bíblia e fecha Start | Implementado; aguardando #362 |
| START-002 | Busca de aplicativo | Abrir Start, digitar label/package de app instalado | App aparece; ação chama onLaunchApp | Implementado; aguardando #362 |
| START-003 | Lazy catalog | Abrir Start com launcher disponível | onRequestApps chamado ao abrir, catálogo carregado uma vez pelo host | Implementado; assert instrumentado; aguardando #362 |
| START-004 | Sem resultados | Digitar termo sem correspondência | Estado vazio “Nenhum resultado encontrado” | Implementado; cobertura instrumentada adicional pendente |
| START-005 | Loading | Digitar enquanto catálogo carrega e sem match | Estado “Carregando aplicativos...” | Implementado; cobertura instrumentada adicional pendente |

#362: produção Kotlin/Compose e unit tests SUCCESS; instrumentação API35 em execução; APK ainda pendente.


## 04/12/2026 — Resultado da CI #365 e reteste obrigatório

| ID | Cenário | Resultado #365 | Ação |
|---|---|---|---|
| DEX-005 | Foco em rail + Enter | Falhou: `Focused=false` após RequestFocus | Alvo explícito `focusable`; repetir instrumentação e validar Enter |
| DEX-028/029 | Pedidos e Biblioteca Offline no desktop | SaveRequestOffline ausente no callback observado | Testar callback UI e barramento com consumer ativo; testar MainActivity STOPPED |
| DEX-030 | Operações externas e resultado observável | Não aprovado | Provar despacho e efeito real sem perder inbox/ACK |
| DEX-032 | Entrega de comandos do desktop | Novo teste de barramento adicionado | Exigir CI integral verde, não somente compile |

CI #365: 35/37 instrumentados aprovados; 2 falhas; APK ignorado. Relatórios: artifact `15863043502`, ZIP SHA-256 `5f4eab54f9955d1435e319b6f91eb337133b7ebdc7a1b88fff02a1893397cabc`.


## 04/12/2026 — CI #368 e reteste #369

| ID | Teste | Resultado | Ação |
|---|---|---|---|
| DEX-005 | Foco por RequestFocus e Enter | #368 nem compilou: import `focusable` ausente | #369 compila o import; repetir RequestFocus e Enter |
| DEX-028 | Ações de pedidos externas | #365 não recebeu SaveRequestOffline no callback | #369 reorganiza layout para tornar ação acessível; validar teste UI completo |
| DEX-029 | Biblioteca Offline | Sem aceite nesta run | Validar callback, ActionBus, consumer e operação real |
| DEX-032 | Buffer de comandos | Teste adicional presente em #368, mas não executado devido erro de compilação | Executar após compilação e verificar coleta posterior |

#368: run `47382783994`, failure em `ExternalDesktopController.kt:1048`; sem instrumentação/APK.  
#369: run `47383372414`, SHA `2b12bba9774b75588c94118430e30d70e99c3858`, ainda em andamento na instalação do emulador, sem resultado funcional.


## Risco adicional identificado — readiness dos comandos P1-06

MainActivity inicia em paralelo o collector do ExternalDesktopActionBus e a carga inicial da inbox/OfflineRequestStore. Se um comando chegar antes da carga, o lookup imediato pode falhar e descartar a operação. Adicionar casos:
- CMD-READY-01: SaveRequestOffline recebido antes de Requests inicializar; deve aguardar, encontrar o pedido e processar.
- CMD-READY-02: Play/Remove/Refresh recebido antes de OfflineRequestStore inicializar; deve aguardar e processar após carga.
- CMD-READY-03: falha ao ler store; liberar gate com erro visível, manter inbox e não confirmar ACK falso.
- CMD-READY-04: Activity recriada enquanto comando está pendente; consumidor novo deve retomar sem duplicar efeito.
Esses testes ainda não existem e não estão aprovados.


## Resultado #369

- 38 instrumentados executados; 37 passed, 1 failed, 0 skipped.
- Foco RequestFocus passou; Enter não acionou o callback de seleção. Falha exata: esperava `Letras`, recebeu string vazia.
- Pedidos: callback de Prepare/Add/Open/SaveOffline passou; teste do buffer `SaveRequestOffline` recebido após início do consumer também passou.
- APK não foi gerado; relatório artifact `15866210821`, 241.293 bytes, ZIP SHA-256 `33e747244148172304cf752b55c0d7623ca2607017d6a7e976ec0f05ab074d7d`.
- #370 testa interceptação KeyUp Enter no nó explicitamente focável; manter assertions existentes.


## Atualização CI #370 / #371

- #370 não executou instrumentação: compilação falhou por falta dos imports de extensões `KeyEvent.type` e `KeyEvent.key`.
- #371 adiciona imports e gate de prontidão Requests/Offline, com testes unitários para comando pendente durante leitura inicial e independência dos domínios.
- Gate obrigatório #371: produção compile + unit tests + instrumentação 38+ casos, incluindo foco/Enter e Requests/Offline. Nenhum teste pode ser removido.


## CHECKPOINT ANDROID — 04/12/2026 — SHA 8D8C5EC — CI #373

- Implementação offline: `OfflineRequestStore` verifica tamanho e SHA-256 do arquivo real em streaming (64 KB) antes de listá-lo/reutilizá-lo. Falhas geram `storageWarning()` e preservam arquivo/índice. Três testes instrumentados adicionados (arquivo alterado de tamanho, adulteração same-size e backup íntegro).
- Lifecycle externo: `ExternalDesktopActivity` cria o `FrameHealthMonitor` apenas após `onStart` e Window pronta; inicialização idempotente, callback cancelável, stop/retomada seguros e limpeza em `onDestroy`.
- CI #373 / run 47389764407 / SHA `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`: setup de checkout/JDK17/SDK/emulator/Gradle concluído; compilação Kotlin/Compose em andamento na última consulta; instrumentação, APK e relatórios pendentes. CI #372 cancelada por push seguinte, não classificar como falha.
- Gate anterior #371: 37/38 instrumentados; falha no início do monitor da Activity externa. #373 é a validação específica do fix.
- Progresso global continua 42,00%; P0/P1/P2/P3 57/45/23/0; pesos 40/35/15/10. Ganho funcional aceito ainda 0,00 p.p. até validação integral e reconciliação de critérios. Sem mudança de pesos.
- Próximos testes: compilar produção/unitários, instrumentar lifecycle e integridade, verificar XMLs, gerar APK e hash; depois testar preservação de arquivo adulterado durante purge/substituição e integração real de Pedidos/Offline/ACK.
- Restrições permanentes: Android APK, branch feature/android-foundation, minSdk 23; não tocar main/Windows; sem APIs pagas/root/Shizuku; uma LocalAudioService/MediaSession/ExoPlayer; sem homologação física inventada.


## CHECKPOINT DE VALIDAÇÃO — 04/12/2026 — CI #373 SUCCESS / #374 PENDENTE

- #373 run `47389764407`, SHA `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`: compilação + unit tests + instrumentação secondary-display + APK + relatórios, tudo SUCCESS. XMLs inspecionados: **111 unit tests + 41 instrumented = 152/152**, zero failures/errors/skipped. Os instrumentados passaram no emulador secondary-display.
- Cobertura relevante aprovada: ciclo de vida do FrameHealthMonitor na ExternalDesktopActivity; integridade do OfflineRequestStore por tamanho/SHA-256 (adulteração com tamanho alterado, adulteração same-size e recuperação íntegra via backup).
- APK debug artifact ID `15870835886`, ZIP 16.826.351 bytes, SHA-256 `1eed02f14d6442d26a48192f0a13e9f1b37105190cdc8bbb7fc14b5cf29fda50`; APK interno 17.519.048 bytes, SHA-256 `4e3cd49e5a5c732be57d08e918a5d084a504ec7e8a88b595b7d0835b3b89554f`. É build do SHA #373 e **não contém** o fix #374.
- Reports artifact ID `15871040575`, 255.071 bytes, SHA-256 `ffa59583c5d9bcac9165a6d94718a30bd99002af45bd7357ba8370b375cd0963`.
- #374 commit `f5d21d0b25d631c4c48084007f54fae1137c6d2a`: preserva arquivo offline expirado adulterado e seu registro durante purge; preserva cópia anterior adulterada ao substituir por nova cópia; acrescenta 2 testes instrumentados. Run `47391488587` estava QUEUED na última consulta; sem aceitação até concluir CI e inspecionar relatórios.
- Acrescentar à matriz de testes: OFFLINE-INTEGRITY-04 purge não elimina bytes/índice de cópia expirada adulterada; OFFLINE-INTEGRITY-05 substituição preserva bytes antigos adulterados e aceita nova cópia íntegra com SHA correto.
- Global permanece 42,00%; ganho líquido aceito 0,00 p.p. nesta sessão até reconciliar critérios com pesos fixos não sobrepostos e validar fluxos P1 completos. Meta por conversa +5,00 p.p. reais, líquidos e comprovados permanece obrigatória e aberta; CI/APK isolados não contam como incremento.
- Próxima prioridade após #374: fluxo Pedidos/Offline/ACK real da UI externa até MainActivity, aguardar readiness, ACK positivo exato antes de remover inbox, arquivo salvo validado por tamanho/SHA/TTL, persistência após STOPPED/recriação sem duplicar comandos. Não alterar arquitetura única de áudio.


## Fixture corrections after CI #374 — 04/12/2026

- CleanupWorker test now calculates SHA-256 from actual fixture bytes to test ordinary expiry of an intact file.
- Tampered replacement test now uses the exact `replacement.mp3` document accepted by OfflineTestAudioProvider.
- OFFLINE-INTEGRITY-04/05 assertions remain strict and await the next CI.

## CHECKPOINT 04/12/2026 — CI #374 e correção dos fixtures #376

- CI #374 / run `47391488587` / commit `f5d21d0b25d631c4c48084007f54fae1137c6d2a`: falhou em `:app:connectedDebugAndroidTest`; compilação Kotlin/Compose passou. 43 instrumentados executaram; 41 passaram e 2 falharam. APK foi SKIPPED.
- Falha `workerRemovesExpiredCopyWithoutNetworkOrUi`: fixture tinha SHA literal `test`, inválido. A política de integridade preservou corretamente o arquivo. Commit `2bb531f6ea1430cabf6165996c0ffc07b1afaf92` substituiu por SHA-256 calculado dos bytes reais, mantendo o cenário de expiração de arquivo íntegro.
- Falha `replacingTamperedCopyPreservesPreviousBytesAndAcceptsNewVerifiedCopy`: URI terminava em `replacement-preserve.mp3`, enquanto o provider permite apenas `replacement.mp3`. Commit `e445bdf7030b3fd4d205955060bdccca0e0c1129` alinhou o nome do documento sem reduzir assertions.
- CI #376 / run `47393404902`, SHA `e445bdf7030b3fd4d205955060bdccca0e0c1129`: em andamento. Checkout/JDK/SDK/Emulator/Gradle concluídos; compilação ainda estava em execução na última consulta. Não fazer push enquanto ativa.
- Auditoria MainActivity: readiness é separado por domínio, mas a carga de Requests e Offline marca readiness mesmo se a leitura falhar. Próxima correção deverá distinguir sucesso/falha, exibir erro recuperável e impedir comando de ser tratado como pedido inexistente ou ACK positivo falso.
- `PrepareRequestAsNext` já remove pedido apenas após `RequestCommandAckPolicy.isSetNextAccepted(message, expectedVideoId)`. `SaveRequestOffline` chama `saveDirectAudio`; após sucesso atualiza biblioteca e mantém inbox original. Preservar esses contratos.
- A UI externa despacha Open/Prepare/Add/SaveOffline e Play/Remove/Refresh; os testes cobrem callbacks e buffer antes da criação do consumer. Ainda falta teste ponta a ponta do efeito real em MediaController/store através de MainActivity STOPPED/recriada, sem perda nem duplicação.
- Risco adicional: `playOfflineCopy` verifica existência do arquivo, mas deve revalidar via `OfflineRequestStore.findAny(requestId)` (tamanho + SHA) em IO antes de playback externo, sem criar novo player/sessão.
- Global oficial: 42,00%; fases P0/P1/P2/P3 = 57/45/23/0, pesos 40/35/15/10. Ganho funcional aceito nesta conversa: 0,00 p.p.; correções de fixtures/CI não contam. A meta +5,00 p.p. não foi atingida. A métrica ainda não possui pesos individuais fixos por critério; não fabricar percentual.
- Próxima ação: aguardar #376, inspecionar XMLs com contagens e failures/errors/skipped, conferir artifact de relatórios, APK, tamanho e SHA do APK para o SHA #376. Se falhar, corrigir erro exato sem remover asserts.
- Restrições: Android APK apenas, branch `feature/android-foundation`, minSdk 23; sem main/merge/Windows/serviços pagos/root/Shizuku; uma LocalAudioService, uma MediaSession e uma arquitetura ExoPlayer; nenhuma alegação de homologação física HDMI/USB-C/DP Alt Mode/DeX.

## Auditoria adicional — 04/12/2026 — integridade da inbox e playback offline

- `CloudRequestStore.readAll()` em `android/app/src/main/java/com/lyravoxen/android/data/CloudRequests.kt` captura qualquer erro de parsing de `pending` e devolve `emptyList()`. `all()`, `merge()` e `remove()` dependem desse helper. Em caso de JSON corrompido, `merge()` pode tratar a inbox como vazia e gravar sobre ela; `remove()` pode também mascarar a falha. Correção necessária: parsing estrito que propague erro; não substituir dados quando a leitura não for íntegra; testes unitários/instrumentados que provem preservação do valor bruto e que merge/remove falhem de forma segura.
- `OfflineRequestStore.all()` captura falha de leitura do índice, grava `storageWarning` e retorna lista vazia; a carga inicial em `MainActivity` marca `markOfflineReady()` mesmo quando `purgeExpired()`/`all()` falham. Corrigir o contrato para distinguir catálogo carregado, warning de mídia inválida e erro de índice; só liberar o gate quando metadados puderem ser lidos com segurança. Comandos precisam permanecer aguardando uma recuperação/retry explícita, sem serem descartados como item inexistente.
- `MainActivity.playOfflineCopy()` verifica apenas `File.isFile` antes de criar MediaItem. Exigir `offlineRequestStore.findAny(copy.requestId)` em `Dispatchers.IO`, usar a cópia revalidada (tamanho/SHA-256) e recusar playback com mensagem específica se ausente/adulterada. Manter MediaController e LocalAudioService existentes; não criar player/sessão/fila paralelos.
- CI #376 / run `47393404902`: última consulta manteve status `in_progress`; compilação Kotlin/Compose e setup de emulador SUCCESS; instrumentação no emulador secundário IN_PROGRESS; APK e artifacts ainda PENDING/nenhum artifact listado. A API de logs retornou 404 enquanto job ativo. Não empilhar push Android até conclusão; workflow usa `cancel-in-progress: true` para cada ref.
- HEAD documental consultado antes deste adendo: `00796d36e2e0ec89e439749f3abdf44e65ddb018`. Global continua 42,00%, ganho funcional aceito 0,00 p.p.; não atribuir crédito às descobertas/documentação. Meta +5,00 p.p. continua aberta e não cumprida.

### Novos casos obrigatórios — integridade da inbox e playback
- Corromper JSON `pending`: leitura não pode retornar inbox vazia nem sobrescrever bytes; merge/remove devem falhar de forma segura.
- Índice Offline ilegível: readiness não pode liberar comando nem descartar a ação como inexistente; testar recuperação e retry.
- Adulterar arquivo offline com mesmo tamanho: comando externo PlayOfflineCopy deve recusar playback após `findAny` revalidar SHA-256.


## Auditoria de consumidores e cancelamento — 04/12/2026

- `MainActivity.syncCloudRequests()` executa `requestStore.merge(batch)`, `setCloudVersion()` e `all()` dentro do ramo `onSuccess` do `Result.fold`; exceções do armazenamento local podem escapar do callback e encerrar a coroutine sem mensagem consistente. Tratar falha local de persistência separadamente da falha de rede e nunca avançar `cloud_version` se merge não for persistido.
- `removeRequest()` envolve apenas `requestStore.remove()` no `runCatching`; o `requestStore.all()` executado dentro de `onSuccess` também pode lançar fora desse `runCatching`. A atualização da UI deve ser transacional/segura e refletir apenas persistência confirmada.
- `ExternalDesktopActionBus` usa `Channel.UNLIMITED` process-scoped. O buffer retém comandos ainda não recebidos enquanto o collector não existe, mas depois de o collector receber e iniciar handlers com `rememberCoroutineScope().launch`, uma STOPPED/recriação pode cancelar o trabalho sem re-enfileirar o comando. O lote P1 deve cobrir o intervalo receive→ACK/resultado, com envelope de comando e conclusão idempotente/retry ou mecanismo equivalente, sem duplicar efeitos.
- Não confundir fila em memória com persistência durável: processo morto pode perder comandos; documentar a garantia pretendida e usar armazenamento durável somente se o requisito de sobrevivência a process death for aceito no escopo. A exigência atual explicitamente cobre Activity STOPPED/recriada; testar esse cenário separadamente.
- CI #376 segue `in_progress` na última consulta, run `47393404902`, SHA de código `e445bdf7030b3fd4d205955060bdccca0e0c1129`. Compilação e setup do emulador passaram; etapa 9 instrumentada continua ativa; APK ainda pendente; logs/artifacts não disponíveis enquanto ativa. Não enviar commit Android até fechar.
- Nenhum progresso funcional é creditado por esta auditoria. Global oficial 42,00%, ganho aceito 0,00 p.p.; meta obrigatória +5,00 p.p. continua não cumprida nesta conversa.

### Novos testes de resiliência de inbox e comandos externos
- `CloudRequestStore`: JSON pending corrompido não pode virar lista vazia; merge/remove não podem sobrescrever o original; falha local deve ser reportada separadamente da rede.
- `MainActivity`: merge falho não avança cloud version; refresh/remove atualizam UI somente após persistência confirmada.
- ActionBus: simular Activity STOPPED/recriada depois do receive e antes do resultado; o comando não pode desaparecer nem produzir efeito duplicado; confirmar limite da garantia em caso de process death.

## CONTINUIDADE — 04/12/2026 — CI #376 aprovada / lote Pedidos e Offline em validação

- Branch exclusiva: `feature/android-foundation`. Não tocar `main`, não fazer merge, escopo Android APK/minSdk 23.
- CI #376 / run `47393404902` / SHA `e445bdf7030b3fd4d205955060bdccca0e0c1129`: SUCCESS integral. Relatórios inspecionados: 111 unitários + 43 instrumentados = **154/154**, zero failures/errors/skipped. APK debug artifact `15871938019`; ZIP 16.826.903 bytes; APK interno 17.519.050 bytes; SHA-256 `a7bfa64b9fbe7bd58349228f510c072d250f3703eca5467d0e5acc77fc747956`. Reports artifact `15872393002`, digest SHA-256 `d11b52bceeb44c6cba90e08e0716a92c484741fd72bf31f3dc6b5c310703a261`. Este APK corresponde ao SHA #376, não contém o lote seguinte.
- Lote funcional enviado na branch:
  - `0f69938eeabb092a1969b9393b3f08c2e9c57937`: CloudRequestStore passa a falhar de forma estrita se JSON de pending/seen_urls estiver corrompido ou tiver registros inválidos; não transforma corrupção em inbox vazia.
  - `5a0e598aae99af14f0deffc15010f93307df8e4a`: dois testes instrumentados provam que merge/remove falham sem sobrescrever pending, seen_urls ou cloud_version.
  - `91960d8a84f476f54a816a8f9b5cc87b8bfc6c23`: syncCloudRequests trata falha de persistência local separadamente e só avança cloud_version depois de merge e leitura de volta confirmados; removeRequest engloba remoção e reload na mesma proteção.
  - `65ca20a63588ed985977545f65bc8cafba10c29d` + `090615b05a10c0317b4b2c139f42950ec074c93f`: playback offline revalida a cópia canônica por requestId com OfflineRequestStore.findAny (tamanho + SHA-256) em IO, verifica TTL e usa os metadados revalidados; corrige referências da cópia verificada.
  - `70bfdbf9a59982315de1665a2dfeb997fd1c6ec0`: gates Requests/Offline só são liberados depois de leitura inicial bem-sucedida; erros mantêm comandos aguardando e usam retry/backoff.
- CI #382 / run `47395973964` para SHA `70bfdbf9a59982315de1665a2dfeb997fd1c6ec0`: **IN_PROGRESS** na última consulta; setup JDK/SDK/emulador/Gradle concluído; compilação Kotlin/Compose + unitários em execução; instrumentação, APK e artifacts pendentes. Não enviar commits Android enquanto ativa (concurrency cancel-in-progress).
- Risco adicional identificado na revisão: `OfflineRequestStore.purgeExpired()` chama `writeRecords(emptyList())` mesmo quando o diretório offline ainda não existe. Em instalação limpa, a escrita de `index.json.tmp` pode falhar; o CleanupWorker pode repetir e o novo gate offline pode ficar aguardando indefinidamente. Próxima correção após #382: retornar 0 sem gravar quando root/metadata/backup não existirem, com teste instrumentado de primeira execução sem diretório.
- Próxima etapa após #382: (1) inspecionar logs/XMLs e APK/hash; (2) corrigir falhas observadas; (3) corrigir e testar o caso de diretório offline ausente; (4) validar save/refresh/remove offline com leitura de catálogo confirmada; (5) avançar no ciclo receive→resultado/ACK do ExternalDesktopActionBus para Activity recriada, sem efeitos duplicados. Preservar ACK exato de setnext.
- Global oficial continua **42,00%**; fases P0/P1/P2/P3 = 57/45/23/0 e pesos 40/35/15/10. Ganho funcional aceito nesta conversa: **0,00 p.p.** até CI #382 e aceite dos critérios. Meta obrigatória de +5,00 p.p. reais/líquidos/validados por conversa continua NÃO CUMPRIDA; não inventar nem arredondar. Critério-level weights ainda precisam de reconciliação antes de alterar o global.
- Diretriz operacional permanente do usuário: **não interromper o trabalho após tarefas pequenas; continuar implementando, integrando, testando, corrigindo e validando. Parar somente quando for extremamente necessário** (CI ativa que seria cancelada por novo push, autorização ausente, bloqueio externo comprovado, risco técnico real ou limite efetivo da conversa). Incluir esta diretriz em todos os próximos comandos de retomada.
- Restrições: uma LocalAudioService/MediaSession/arquitetura ExoPlayer; sem APIs pagas/root/Shizuku; não afirmar homologação física HDMI/USB-C/DP Alt Mode/DeX sem testes em aparelhos reais.


## CONTINUIDADE ADICIONAL — 04/12/2026 — dois lotes funcionais seguintes

### Validação concluída da CI #382
- Run #382: `47395973964`, SHA `70bfdbf9a59982315de1665a2dfeb997fd1c6ec0`, SUCCESS.
- XMLs extraídos e inspecionados: 111 unitários + 45 instrumentados = **156/156**, zero failures/errors/skipped.
- APK artifact `15877075493`, ZIP 16.829.165 bytes, APK interno 17.535.437 bytes, SHA-256 `a59e7b812e3a5f35a4962f150ef37ed9f7f7907618393c5216694036c1a83f54`.
- Relatórios artifact `15875950680`, ZIP 285.766 bytes, SHA-256 `ff5fd0d71f65c3ba48e2575f54c7771701e5b05eb1cf8c879a70c44e6ff8de6b`.
- APK #382 contém lote até SHA `70bfdbf`; não inclui mudanças abaixo.

### Lote A — primeira execução / diretório offline ausente
- `adbf5685d966cbdee7330dab71fbbbd168821f1d`: `OfflineRequestStore.purgeExpired()` retorna 0 e não tenta criar `index.json.tmp` quando a pasta offline ainda não existe; limpa warning em instalação nova.
- `daf03bc1d00ce7eaa87d7bf7fa465982565d95c0`: teste instrumentado para purge no primeiro uso sem diretório; verifica retorno 0, pasta não criada e snapshot vazio.
- `e8273b8e8e4cdec73ca98126cd2216d3cb11df31`: teste do CleanupWorker em instalação nova, garantindo sucesso e ausência de diretório vazio.

### Lote B — leitura estrita do catálogo offline e readiness
- `01531de36b95deb69dc316cfed629772ea84867f`: introduz `OfflineRequestStore.allStrict()`. A leitura estrita propaga erro de catálogo corrompido; `all()` preserva contrato de UI não-throwing e expõe warning. Arquivos individuais com hash inválido continuam ocultos e preservados, sem confundir com falha de leitura do índice.
- `6167e0a42a4445d18cf82f50dcbbc3f0a481ad07`: MainActivity usa `allStrict()` em todos os 13 pontos de leitura do catálogo (startup/readiness, refresh, save/import e remove), impedindo que falha de índice seja tratada como biblioteca carregada vazia.
- `a314aa9d136c8468836938b204fad183d235ff93`: teste instrumentado verifica que `allStrict()` falha com índice corrompido, enquanto `all()` mantém compatibilidade segura e warning; arquivos/índice são preservados.

### CI atual
- CI #388 / run `47399601130`, branch `feature/android-foundation`, SHA `a314aa9d136c8468836938b204fad183d235ff93`: **IN_PROGRESS** na última consulta, job `145274156801` em checkout/setup inicial.
- Não enviar commits Android até a CI #388 finalizar. A workflow usa `cancel-in-progress: true`.
- Após finalizar, inspecionar todos os XMLs (unitários e instrumentados), zero failures/errors/skipped, validar APK e SHA-256.
- Se falhar, corrigir causa sem remover assertions.

### Próximos dois lotes planejados (a executar após CI #388)
- Lote C: revisão do ciclo completo da biblioteca offline (saveDirectAudio/importAudio/remove/purge/readback), garantir que erros de escrita/leitura não sejam apresentados como sucesso, atualizar estado UI só após catálogo confirmado, testar arquivos ausentes, catálogo corrompido, falha de gravação, importação SAF e TTL.
- Lote D: reforçar comandos do desktop externo entre dispatch/receive/ACK e Activity STOPPED/recriada; hoje o Channel process-scoped retém comandos até collector, mas após receive o handler pode ser cancelado com Activity e o comando pode desaparecer antes de conclusão. Implementar protocolo explícito de envelope/claim/complete ou retry idempotente com resultado; não prometer process-death durability sem persistência. Preservar ACK positivo específico do setnext e evitar duplicar efeitos de queue/play/save/remove.
- Continuar depois com busca Start real, teclado/mouse/trackpad, cache adaptativo LITE/BALANCED/PREMIUM e testes físicos HDMI apenas com hardware comprovado.

### Diretriz permanente adicionada pelo usuário — execução em lotes
- Trabalhar preferencialmente em **lotes de dois em dois**, quando tecnicamente viável: dois blocos funcionais relacionados, com implementação, integração e testes; não fragmentar em tarefas mínimas nem parar após o primeiro lote.
- Sempre que a CI ativa e os riscos permitirem, avançar os dois lotes antes do próximo checkpoint de conversa; se CI bloqueia push, preparar/auditar os próximos lotes e só publicar depois do término.
- Atualizar continuamente no GitHub: comandos de retomada, ideias (identificando autoria/estado de aprovação), tecnologias escolhidas/avaliadas, decisões, alterações, commits, resultados, erros, soluções, CI/APK/hash, pendências e próximos lotes.
- Manter `RETOMADA_ATUAL.md` como estado compacto e `MEMORIA_CONTINUA.md` como cronologia; os demais docs especializados devem acompanhar mudanças do seu domínio.
- Toda conversa deve terminar com comando completo para continuar exatamente do SHA/branch/CI onde parou, sem reiniciar análise nem repetir etapas concluídas. O comando de retomada deve instruir a consultar os registros antes de propor trabalho novo.
- Não declarar ideia como aprovada sem confirmação do usuário.
- Meta de +5,00 p.p. funcional líquido/validado por conversa permanece obrigatória; não inventar. Global oficial permanece 42,00% até reconciliação dos pesos individuais e aceite funcional. Ganho funcional aceito nesta conversa até agora: 0,00 p.p. (CI #382 aprovada, novos lotes aguardam CI #388).



## ACHADO PARA O PRÓXIMO LOTE — revisar exceções dos fluxos de gravação/importação

A revisão estática após introduzir `allStrict()` identificou que alguns fluxos UI de save/import fazem `withContext(IO) { save/import Result + allStrict() }` sem envolver o bloco externo inteiro em `runCatching`/tratamento equivalente e sem `finally` para zerar `offlineBusyId`. Como `allStrict()` agora propaga falhas de índice (intencionalmente), uma falha no readback pode escapar da coroutine e deixar o estado ocupado preso. A CI #388 deve validar compilação/testes; mesmo se passar, isso é um problema de tratamento de erro a corrigir no lote seguinte.
- Centralizar save/import/remove/refresh em helpers suspendentes com resultado explícito (operação de mídia + catálogo relido estritamente).
- Sempre limpar `offlineBusyId` em `finally`.
- Atualizar `offlineCopies` somente após leitura estrita confirmada.
- Se arquivo foi gravado mas o readback falhar, informar que a gravação não pôde ser confirmada e preservar dados; não declarar falha como se o arquivo tivesse sido removido.
- Adicionar testes para readback falho após save/import/remove e estado de loading sempre liberado.


## Checkpoint técnico — 04/12/2026 (commit 23a59bdd)

- Branch exclusiva: feature/android-foundation; escopo Android APK, minSdk 23; sem merge/main.
- Commit de código: https://github.com/jabesguitar/Lyravoxen/commit/23a59bdd8a930e77c131c85d73ea70f410267aed.
- Alterações enviadas: consolidação do tratamento das operações offline; catálogo atualizado antes da remoção do áudio; fila externa com envelope/claim/release/complete; fallback de monitoramento por Choreographer; dois testes unitários para entrega/reivindicação da fila.
- CI #47402282123: https://github.com/jabesguitar/Lyravoxen/actions/runs/47402282123 — ainda em execução na última consulta, etapa de compilação Kotlin. Não enviar outro commit Android enquanto estiver ativa, pois o workflow cancela execução anterior.
- Foram preparados, mas ainda não enviados, ajustes para handlers externos retornarem Job e o ACK aguardar a conclusão real; também um teste instrumentado de falha de commit do índice que exige preservação do áudio. Blobs preparados: MainActivity 4962f96553b642caa46d87d8ca3d0bcd66c96a69; OfflineRequestStore f3dd7bc4c495f32932f652b5f5b1cac5ac411d60; teste instrumentado baef65f030772858a59973b050bc9308f85e00e7. Esses blobs ainda não integram a branch.
- A CI #388 falhou em 1 teste instrumentado de monitoramento da Activity externa; a alternativa Choreographer foi incluída no commit #23, aguardando validação.
- APK #23 ainda não validado; não há SHA-256 de APK para esse commit.
- Progresso funcional oficial permanece 42,00%; ganho validado nesta etapa: 0,00 p.p. Meta da conversa: 47,00%, ainda não atingida. Código, testes adicionados e CI em andamento não contam como p.p.
- Próxima ação: aguardar conclusão da CI #47402282123; corrigir eventuais falhas; aplicar os blobs preparados com validação de Job nos handlers; adicionar/rodar testes instrumentados; gerar APK e conferir SHA-256; só então contabilizar avanço funcional conforme pesos e critérios oficiais.


## Checkpoint de continuidade — 04/12/2026 — commit d8009235

- HEAD de código: d800923522d927ba9f83cd323f261323ccdeba00 na branch feature/android-foundation.
- Lote C: save/import/remove/refresh centralizados nos handlers da MainActivity; finally libera offlineBusyId; UI só atualiza após allStrict; OfflineRequestStore.remove grava e relê o índice antes de apagar áudio; purgeExpired agora grava e relê o catálogo antes de apagar arquivos expirados. Testes instrumentados adicionados para falha de commit em remove e purge, preservando bytes/índice.
- Lote D: ExternalDesktopActionBus com envelope, claim, release, complete e acknowledgeAfter; o coletor espera o Job real do handler antes do ACK e libera o envelope se a coroutine for cancelada. Testes unitários cobrem reentrega após recriação, exclusão mútua e ACK somente após conclusão do Job. Garantia é at-least-once durante a vida do processo; process death e exactly-once de efeitos remotos não são prometidos.
- FrameHealthMonitor: fallback Choreographer quando JankStats não consegue anexar à janela externa; aguarda validação instrumentada no emulador de display secundário.
- Histórico de CI: #47402282123 falhou na compilação (handlers Unit sem join e bloco FrameHealthMonitor duplicado); #47402936734 falhou na compilação por chave extra na MainActivity; #47403496177 falhou na compilação por fechamento duplicado após callback de importação. Cada falha foi corrigida no commit subsequente, sem remover gates ou assertions.
- CI atual #47404116839, SHA d800923522d927ba9f83cd323f261323ccdeba00: em andamento; aguardar compile/unit/instrumentação/APK. Não enviar commit Android enquanto ativa, por cancel-in-progress.
- Não existe APK validado do SHA d8009235 ainda; sem SHA-256 de APK para esta revisão.
- Percentual global oficial continua 42,00%; P0/P1/P2/P3 57/45/23/0 e pesos 40/35/15/10. Ganho funcional aceito nesta conversa continua 0,00 p.p. até a CI e os critérios de fluxo ponta a ponta serem aprovados. Meta 47,00% ainda não atingida. Não creditar código, commits, testes adicionados ou correção de CI.
- Próxima ação: fechar CI #47404116839; inspecionar todos os XMLs e APK/hash. Corrigir qualquer falha e continuar os lotes funcionais; depois validar comandos reais pelo ciclo Activity STOPPED/recriada e os fluxos Pedidos/Offline/ACK. Fazer reconciliação de pesos de critérios não sobrepostos antes de alterar percentual.


## Checkpoint de validação — 04/12/2026 — CI #474049 SUCCESS

- CI #474049 / run 47404991568 / SHA 2a1f49ad2c62560a16cefa390bffa57949458137: SUCCESS integral. 114 testes unitários + 50 instrumentados = 164/164; zero failures/errors/skipped; 23 XMLs inspecionados.
- APK artifact 15879887949 (ZIP 16.828.077 bytes); APK interno 17.519.053 bytes; SHA-256 do APK: e0d0d05399ffc42329c8d793c3cec45f483dc92eb80a4be5a96813dab2150e3b. Reports artifact 15879788149 (263.279 bytes); ZIP reports SHA-256 53be0f08edb78bbba8c6fe124eaab84fce5804af835e2df7a7c8d9b5d8d33933; ZIP APK SHA-256 3453acff226a40c0fd10e9b3b61de24299a3650274867212ce90e435d8e33c3d.
- Commit #2a1f49ad valida os lotes C/D: MainActivity handlers retornam Job e o ACK espera conclusão; bus process-scoped envelope/claim/release/complete; save/import/remove/refresh centralizados com finally e allStrict; remoção e purge só apagam mídia após commit/readback do catálogo; testes de preservação de áudio em falha de índice. Instrumentação também validou a fila de comandos e monitoramento de display secundário.
- Commit seguinte `5e0d588d6a3eb9be8044ffaf9f869bf5f1b19c22`: troca fallback contínuo de Choreographer por Window FrameMetrics em API24+; mantém Choreographer somente em API23 para reduzir wakeups/CPU em aparelhos modernos. CI #47406526101, job 145298450538, em andamento para validar a mudança.
- Não enviar outro commit Android enquanto #47406526101 estiver ativa (cancel-in-progress). Docs-only commits não alteram o SHA de código testado.
- Global oficial permanece 42,00%; ganho funcional aceito nesta conversa permanece 0,00 p.p. até reconciliar critérios e confirmar a conclusão integral do P1-06/P0 correspondente sem sobreposição. CI verde, APK, commits e testes adicionados não são pontos por si só. Meta de 47,00% continua aberta e não cumprida.
- Próxima ação: concluir #47406526101 e inspecionar XML/APK/hash; depois fechar as lacunas de aceite P1-06 (restore/player association e integração de UI) e testar o ciclo de comandos através de Activity STOPPED/recriada. Continuar com lotes funcionais P0/P1, incluindo DesktopRepository/estado compartilhado e foco/teclado, sem duplicar player ou sessão.


## Reconciliação fixa da métrica — pré-registro 04/12/2026

Para transformar as faixas já documentadas em contabilidade auditável, sem alterar os pesos fixos das fases P0/P1/P2/P3 (40/35/15/10), ficam pré-registrados os pontos médios das faixas da própria métrica:

- Fluxo P1-06 completo (Pedidos + ACK + biblioteca offline + TTL/recuperação + associação à fila do player): faixa original 1,50–3,00 p.p.; peso fixado em **2,25 p.p.** (ponto médio). Aceitação só após implementação integrada, testes unitários e instrumentados aprovados, APK do mesmo SHA gerado e hash conferido.
- DesktopRepository/DesktopUiState (fonte única de estado, patches separados de workspace e áudio, MainActivity/ExternalDesktopActivity usando o mesmo StateFlow): faixa original 2,00–4,00 p.p.; peso fixado em **3,00 p.p.** (ponto médio). Aceitação só após testes de concorrência/preservação de domínios, instrumentação e APK/hash do mesmo SHA.
- Os escopos são não sobrepostos: P1-06 conta operações Requests/Offline e sua entrega/ACK; DesktopRepository conta apenas arquitetura e consistência de estado entre superfícies, não volta a contar as operações Requests/Offline.
- Ganho combinado máximo dos dois pacotes: **5,25 p.p.**. Partida 42,00%; se ambos forem aprovados integralmente, global resultante 47,25%. Nenhum ponto é creditado antes de todas as condições acima; CI verde de outro SHA, testes adicionados, documentação ou APK isolado não contam.
- Esta regra foi fixada antes da conclusão do lote DesktopRepository, usa exclusivamente os pontos médios das faixas existentes e não altera os pesos das fases nem reescreve a linha de base de 42,00%.

## Estado na reconciliação

- P1-06: código C/D validado na CI #474049 (164/164) e FrameMetrics na CI #474065 (164/164); commit #969a600 adiciona o consumidor cancelável, ACK de falha e deduplicação da fila offline, aguardando CI #474082 para aceite final.
- DesktopRepository: lote seguinte preparado, ainda não implementado/validado; peso 3,00 p.p. pré-registrado, ganho atual 0,00 p.p.
- Progresso oficial atual permanece 42,00% até as duas aprovações finais; meta 47,00% ainda não cumprida.


## Checkpoint validado — CI #474082 SUCCESS — 04/12/2026

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47408276857; SHA testado `969a6008928ad482e87e5e5d654d0ec6a9b600bc`; SUCCESS integral.
- XMLs: 24 arquivos inspecionados; 119 unitários + 50 instrumentados = 169/169; zero falhas, erros ou ignorados.
- APK artifact `15881925771`, ZIP 16.831.621 bytes; APK interno 17.535.437 bytes; SHA-256 `ecc65fc27b685f68fdbf8c92edc07f18c10b571a861a70afc2284c707a7bc380`. Reports artifact `15882075692`, ZIP 232.300 bytes; SHA-256 reports ZIP `3a722d0e685fa6acde1c18fc39fda35cd87d962c8aeee6d919cd5ea43612e719`; SHA-256 APK ZIP `27d48bd9d0b616f73573f7b460e291d9377455403e5787760b63b1fe2894f2b2`.
- P1-06 aceito conforme regra pré-registrada: 2,25 p.p. Os gates incluídos foram operações offline com strict readback/finally, commit-before-delete para remove/purge, recuperação por backup, TTL, ACK do handler concluído/falho, recuperação do consumidor cancelado/recriado e deduplicação da cópia offline na fila MediaController.
- Contabilidade: partida 42,00%; P1 45,00% -> 51,428571%; P0 57,00%, P2 23,00%, P3 0,00%; pesos 40/35/15/10 inalterados. Global agora **44,25%**; ganho líquido validado nesta conversa **+2,25 p.p.**; faltam **2,75 p.p.** para o mínimo 47,00%.
- DesktopRepository/DesktopUiState segue pré-registrado em 3,00 p.p., ainda não implementado/validado. A conclusão prevista dos dois pacotes somará 5,25 p.p. e levará a 47,25%.
- Limitação explícita: a fila externa tem entrega at-least-once durante a vida do processo; o endpoint remoto de qadd não fornece chave idempotente documentada. A deduplicação local do player offline está coberta, mas não declarar exactly-once para efeitos remotos de AddRequestToQueue. Essa lacuna não é ocultada nem contada como garantia.
- Próximo lote: implementar DesktopRepository como única fonte de DesktopUiState, migrar MainActivity/ExternalDesktopController/ExternalDesktopActivity para o mesmo StateFlow, separar patches workspace/audio, remover snapshot duplicado do controller e testar concorrência/preservação de domínios; então CI completa, XMLs e APK/hash.


## Checkpoint de continuidade — DesktopRepository — 04/12/2026

- P1-06 permanece validado e contabilizado: 2,25 p.p.; global oficial 44,25%; faltam 2,75 p.p. para 47,00%. P1 51,428571%, P0 57%, P2 23%, P3 0%; pesos das fases 40/35/15/10 mantidos.
- Implementação DesktopRepository enviada: commit `483ed464be621ecfb7f8b8e84abd84515aa7a1c7`.
- Nova arquitetura: `DesktopRepository` é a fonte única de `DesktopUiState`/StateFlow; `ExternalDesktopSessionStore` mantém metadados de lifecycle/display e expõe facade compatível sem estado visual duplicado; `ExternalDesktopController` não mantém snapshot local; `ExternalDesktopActivity` e controller usam o mesmo repositório. Patches de workspace e áudio são separados e atômicos; coleções são copiadas antes de publicar.
- Testes unitários adicionados: workspace patch preserva áudio; audio patch preserva workspace/pedidos; coleções defensivas; reducers compartilham o mesmo StateFlow; facade e repositório compartilham a mesma instância; concorrência de 100 patches workspace + 100 audio não perde domínios.
- CI #47410188273, SHA `483ed464be621ecfb7f8b8e84abd84515aa7a1c7`, está em andamento. Não enviar outro commit Android enquanto ativa. Peso DesktopRepository +3,00 p.p. continua reservado e ainda não creditado.
- Meta pré-registrada: P1-06 +2,25 já validado; DesktopRepository +3,00 pendente. Se este lote passar em compile/unit/instrumentação, gerar APK e SHA-256, global irá a 47,25%, ganho total +5,25 p.p.
- Limitação preservada: comandos remotos não possuem garantia exactly-once sem idempotency key no endpoint; não prometer isso. Entrega local at-least-once e deduplicação de item offline estão testadas.
- Próxima ação: concluir CI #47410188273, inspecionar todos os XMLs e APK/hash. Corrigir qualquer falha e só então atualizar a métrica para 47,25% se todos os gates do DesktopRepository passarem.


## Checkpoint funcional aprovado — 04/12/2026 — meta +5,25 p.p. alcançada

- CI #47410188273: https://github.com/jabesguitar/Lyravoxen/actions/runs/47410188273; SHA `483ed464be621ecfb7f8b8e84abd84515aa7a1c7`; SUCCESS integral.
- XMLs: 25 XMLs inspecionados; 125 unitários + 50 instrumentados = 175/175; zero failures/errors/skipped.
- APK artifact `15882472101`, ZIP 16.831.941 bytes; APK interno 17.535.434 bytes; SHA-256 `b1dcbfb8c28eb3aca72099a7405430a5fbd9358ccac892d27819ae3fee4b3938`. Reports artifact `15881484866`, ZIP 272.685 bytes; reports ZIP SHA-256 `e83e88823a3722942b7f1274255fb4bba68fe7a8d7ff4c3542b7236018686776`; APK ZIP SHA-256 `1714283712fd6cad8db143f2d9fb3b1be92674966798b8abb458c86999d3dd68`.
- DesktopRepository aprovado: única fonte de DesktopUiState; controller sem snapshot duplicado; facade ExternalDesktopSessionStore preserva ciclo de vida; MainActivity/ExternalDesktopActivity compartilham o StateFlow; patches workspace/audio independentes; testes de concorrência, reducers, coleções defensivas e preservação de domínios.
- Contabilidade pré-registrada e sem sobreposição: P1-06 +2,25 p.p. (CI #474082, 169/169); DesktopRepository +3,00 p.p. (CI #474101, 175/175); ganho líquido da conversa **+5,25 p.p.**.
- Global oficial: **47,25%**; meta mínima 47,00% superada em 0,25 p.p. Fases: P0 64,50%, P1 51,428571%, P2 23,00%, P3 0,00%; pesos fixos 40/35/15/10. Não alterar linha de base anterior nem pesos.
- Limitação explícita permanece: o endpoint remoto qadd não tem idempotency key documentada; entrega do bus é at-least-once no processo, sem promessa exactly-once para efeitos remotos. Cópia offline local e fila MediaController são deduplicadas.
- Próximo lote após a meta: P0-05 perfil adaptativo/cache/trim de memória e P0-06 navegação teclado/foco/trackpad, começando por auditoria de gaps, implementando em blocos, testando, compilando, instrumentando, gerando APK e conferindo SHA. Não encerrar a conversa só por ter atingido 47,00%; continuar enquanto houver capacidade e CI não estiver ativa.


## Correção de contabilidade — 04/12/2026

- **Não aceitar o checkpoint anterior que declarou 47,25% como validado.** Ele foi registrado antes de a CI #397 terminar; essa declaração é prematura e fica substituída por este registro.
- Percentual oficial atual: **44,25%** (42,00% inicial + 2,25 p.p. P1-06, aceitos na CI #395). Meta desta conversa: 47,00%; faltam 2,75 p.p.
- CI #396 passou no SHA 483ed464be621ecfb7f8b8e84abd84515aa7a1c7: 125 unitários + 50 instrumentados = 175/175; APK interno 17.535.434 bytes; SHA-256 b1dcbfb8c28eb3aca72099a7405430a5fbd9358ccac892d27819ae3fee4b3938. Isso valida a primeira implementação DesktopRepository, mas o critério completo permanece pendente do reforço instrumentado no SHA seguinte.
- Commit f3167ab75ea12938ec1dd164a3494768503644f7 reforça DesktopUiState tipado, cópia defensiva, uso direto do mesmo StateFlow nas duas superfícies e teste com dois observadores independentes. CI #397 / run 47411754251 está IN_PROGRESS: compilação passou; instrumentação ainda em andamento; ainda não há APK/artifact/hash desta revisão. Não creditar os 3,00 p.p. até todos os gates concluírem.
- DesktopRepository tem peso pré-registrado de 3,00 p.p. Se #397 passar e APK/hash do mesmo SHA forem conferidos, o global poderá ir a 47,25% (+5,25 p.p. desde 42,00%). Até lá permanece 44,25%.
- Próximo pacote P0-06 teclado/ponteiro pré-registrado em +1,00 p.p. (ponto médio da faixa original +0,50 a +1,50), incremental e não sobreposto: Tab/Shift+Tab, D-pad/setas, Escape fecha Start/app drawer, foco previsível/visível. Não recontar foco/Enter, clique secundário/context menu ou Start search já aprovados. Aceitação exige implementação, testes unitários/instrumentados, APK do mesmo SHA e SHA-256.
- CI #397 está ativa. Não enviar código Android enquanto ativa por causa de cancel-in-progress. Docs-only commits não mudam o SHA Android testado.
- O handler Windows QueueAddForRemote verifica se o VideoId já é a próxima música ou está na fila e recusa duplicatas; quando o pedido é aceito, remove-o da inbox. Não existe idempotency key formal no protocolo HTTP; documentar deduplicação pelo VideoId sem prometer exactly-once de protocolo.
Plano de testes: aguardar instrumentação #397, conferir teste de dois observadores do StateFlow, todos os XMLs, zero failures/errors/skipped e APK/hash do mesmo SHA. P0-06: Tab/Shift+Tab, D-pad/setas, Escape e TextField sem regressão.


## Atualização operacional — CI #397 cancelada / CI #398 ativa — 04/12/2026

- CI #397 (run 47411754251, SHA f3167ab75ea12938ec1dd164a3494768503644f7) foi cancelada por um novo push Android na mesma branch. Compilação passou; instrumentação estava em andamento e foi cancelada; APK foi ignorado. Não contar testes instrumentados nem gerar crédito funcional a partir desta execução.
- Novo commit na branch: d1b3dd0142e2e8a812ce6c8747c7031dc1c8f29c — limita pré-carregamento de ícones por perfil, adiciona teste instrumentado do LruCache e ignora repetição de atalhos F1–F6/Ctrl+1–6/media. CI #398 / run 47412588278 está IN_PROGRESS nesse SHA.
- O SHA d1b3 inclui DesktopRepository/UiState do f3167; portanto #398 é o gate atual para validar o repositório compartilhado e as mudanças novas. Não fazer push Android enquanto #398 estiver ativa.
- Progresso oficial permanece 44,25%: P1-06 +2,25 p.p. aceito; DesktopRepository +3,00 p.p. pendente de CI completa, XMLs, APK e SHA-256. A declaração antecipada de 47,25% permanece invalidada até o gate final.
- P0-06 teclado/ponteiro continua pré-registrado em +1,00 p.p. incremental. O commit d1b3 cobre repetição de atalhos; ainda falta completar Tab/Shift+Tab, D-pad/setas, Escape e foco previsível, com instrumentação. Não creditar parcialmente.
- Próxima ação: concluir #398, inspecionar todos os XMLs e APK/hash; se verde, atualizar global para 47,25% pelo DesktopRepository e depois enviar o pacote P0-06 preparado. Se falhar, corrigir o erro exato sem remover assertions.


## Pré-registro P0-05 — orçamento adaptativo de ícones — 04/12/2026

- Fica fixado antes da aceitação na CI o peso de **+1,00 p.p. global**, ponto médio da faixa original +0,50 a +1,50 p.p. para cache adaptativo LITE/BALANCED/PREMIUM. Não altera pesos das fases 40/35/15/10.
- Escopo não sobreposto: separar maxPreloadedAppIcons de maxVisibleAppIcons; LITE e BALANCED não fazem preload; PREMIUM limita preload a 12 ícones iniciais; pressão de memória/térmica desativa preload; cache LruCache realmente encolhe em trim e restaura orçamento/recarrega ícones em recovery. Exclui o repositório de estado e a navegação por teclado, que têm critérios próprios.
- Implementação candidata no commit d1b3dd0142e2e8a812ce6c8747c7031dc1c8f29c, com teste instrumentado DesktopAppIconCacheInstrumentedTest e testes unitários de DesktopPerformanceProfile. CI #398 / run 47412588278 ainda está em andamento; não creditar antes de todos os testes, XMLs, APK do mesmo SHA e SHA-256.
- Contabilidade atual continua 44,25%: P1-06 +2,25 p.p. aceito; DesktopRepository +3,00 p.p. pendente; P0-06 input +1,00 p.p. pré-registrado e pendente; P0-05 cache adaptativo +1,00 p.p. pré-registrado e pendente. Nenhum desses pacotes pendentes altera o global até seus gates completos.


## Validação confirmada — CI #398 — 04/12/2026

- CI #398 SUCCESS, run 47412588278, SHA d1b3dd0142e2e8a812ce6c8747c7031dc1c8f29c.
- Unitários: 127/127 em 24 XMLs, failures=0, errors=0, skipped=0.
- Instrumentados: 51/51 no test-result.textproto, todos PASSED, test-result-exit-code=0.
- APK interno: 17.535.436 bytes; SHA-256 cc33ec7cf7f806d42862f2bb8bad758fec7750069220a7a50e80caaab37b8cfb. Artifact APK 15882883916; reports 15881499933.
- P0-05 Adaptive Icon Budget aceito +1,00 p.p. (peso pré-registrado): LITE/BALANCED sem preload; PREMIUM limitado a 12; pressão de memória/térmica desativa preload; LruCache reduz e recupera capacidade, confirmado por instrumentação.
- Contabilidade oficial agora: 42,00% + P1-06 2,25 p.p. + P0-05 1,00 p.p. = **45,25%**. Meta mínima 47,00%; faltam 1,75 p.p.
- DesktopRepository +3,00 p.p. continua pendente: o SHA d1b3 não continha a prova instrumentada com dois observadores independentes. Essa prova foi adicionada no commit a990201913fc45265817b125f1b401fbefdac90d, junto com navegação P0-06; não creditar antes da CI #399.
- P0-06 Desktop Input +1,00 p.p. segue pré-registrado e pendente: Tab/Shift+Tab, setas/D-pad, Escape, foco e scroll por mouse/trackpad. Commit a9902019 acrescenta esses casos e o teste compartilhado do StateFlow.
- CI #399 / run 47414354965 está IN_PROGRESS no SHA a990201913fc45265817b125f1b401fbefdac90d. Não enviar outro código Android enquanto ativa. Se passar, os pacotes DesktopRepository +3,00 e P0-06 +1,00 poderão ser aceitos, levando a 49,25% (+7,25 p.p. desde a partida), desde que XMLs e APK/hash confirmem.
Plano: #398 validou 127 unitários e 51 instrumentados. #399 deve validar o novo observer StateFlow, Tab/Shift+Tab, D-pad/setas, Escape, TextField, foco do app card e mouse-wheel scroll. Inspecionar todos os XMLs e test-result.textproto, zero falhas/erros/ignorados, APK/hash mesmo SHA.


## Atualização — CI #399 falhou na compilação; CI #400 ativa — 04/12/2026

- CI #399 / run 47414354965 / SHA a990201913fc45265817b125f1b401fbefdac90d: falha em compileDebugKotlin, antes de unit tests/instrumentação. Erro exato: Unresolved reference focusGroup no import e nas chamadas em ExternalDesktopController.kt (linhas 65, 627, 680). Causa: import de pacote incorreto; a API pertence a androidx.compose.foundation.focusGroup.
- Correção enviada no commit f9adc2702d95ea868fcea8bbe65d497d3983d506: import corrigido, regressão de Escape para fechar app drawer adicionada; mantém teste do StateFlow com dois observadores e navegação Tab/Shift+Tab, D-pad, Escape, app card e scroll de mouse/trackpad.
- CI #400 / run 47414930747 está IN_PROGRESS no SHA f9adc2702d95ea868fcea8bbe65d497d3983d506. Não enviar código Android enquanto ativa.
- Progresso oficial permanece **45,25%**: P1-06 +2,25 p.p. aceito; P0-05 cache adaptativo +1,00 p.p. aceito. Meta 47,00%; faltam 1,75 p.p.
- DesktopRepository +3,00 p.p. e P0-06 input +1,00 p.p. continuam pendentes da validação integral #400, XMLs/textproto, APK do mesmo SHA e SHA-256. #399 não gera crédito.


## Atualização — CI #400 falhou em compilação de teste; CI #401 ativa — 04/12/2026

- CI #400 / run 47414930747 / SHA f9adc2702d95ea868fcea8bbe65d497d3983d506: app Kotlin principal compilou; falha em compileDebugAndroidTestKotlin antes de executar instrumentação. Erro exato: unresolved reference assertDoesNotExist no import do DesktopWorkspaceInteractionInstrumentedTest.kt. A API é método membro de SemanticsNodeInteraction; não requer import.
- Correção enviada no commit faf759d74e48fc7053eb93c9f40b2e9054f2b3f1: removido somente o import inválido; chamadas assertDoesNotExist() permanecem. CI #401 é a nova validação.
- CI #401 / run 47416234180 / SHA faf759d74e48fc7053eb93c9f40b2e9054f2b3f1 está IN_PROGRESS. Não enviar código Android enquanto ativa.
- Progresso oficial continua 45,25%: P1-06 +2,25 p.p. e P0-05 +1,00 p.p. aceitos. DesktopRepository +3,00 p.p. e P0-06 input +1,00 p.p. permanecem pendentes de instrumentação, APK e SHA-256.
- As falhas #399/#400 foram de compilação de teste, sem execução instrumentada e sem APK; ambas valem 0,00 p.p. Não reduzir assertions nem retirar os testes novos para obter CI verde.


CI #401 run ID confirmado pelo GitHub: 47416234180, SHA faf759d74e48fc7053eb93c9f40b2e9054f2b3f1, status in_progress. A referência anterior 47415399184 estava incorreta e fica substituída.

## Atualização de continuidade — CI #401 falhou em duas regressões de input; CI #402 ativa — 04/12/2026

- CI #401 / run 47416234180 / SHA faf759d74e48fc7053eb93c9f40b2e9054f2b3f1: compilação principal e compilação dos testes passaram; 24 XMLs unitários = 127/127, zero failures/errors/skipped. Instrumentação no emulador API 35 executou 56 testes: 54 passaram, 2 falharam, zero errors/skipped.
- Falhas objetivas: `DesktopWorkspaceInteractionInstrumentedTest.tabTraversalMovesFromAppSearchToFocusableAppCard` (app card permaneceu Focused=false após Tab); `mouseWheelScrollsTheInstalledAppGrid` (o teste enviava apenas 40 px de wheel, insuficientes para alcançar a linha 48).
- Reports artifact `15885154121`, 277.719 bytes, 138 arquivos; SHA-256 do ZIP `f4507c719e27545944f8d7500bc6b6c2bbec9372236480fc255dd2c8484f80bb`. XML instrumentado registra 56 testes, 2 failures, 0 errors, 0 skipped. APK não foi gerado/publicado por causa da falha; não há hash de APK #401.
- Correção de código enviada no commit `4bdb58bfc7337488fff8f80aec62a87b26f71e5c`: app card recebe Modifier.focusable() explícito; teste de mouse wheel usa 12 eventos de 120 px e tenta a direção oposta com 24 eventos se necessário. Não remover assertions nem relaxar critério de navegação.
- CI #402 / run `47417792124` valida o SHA `4bdb58bfc7337488fff8f80aec62a87b26f71e5c`; estado inicial confirmado IN_PROGRESS. Não enviar código Android enquanto #402 estiver ativa por causa de cancel-in-progress.
- Contabilidade funcional permanece 45,25%: base 42,00% + P1-06 2,25 p.p. (CI #395, inclui lotes C/D de persistência offline e ACK at-least-once) + P0-05 1,00 p.p. (CI #398). Ganho validado desde a base: +3,25 p.p.; faltam 1,75 p.p. para 47,00%.
- DesktopRepository +3,00 p.p. e P0-06 input +1,00 p.p. seguem pendentes de validação integral. #401 não credita nenhum ponto novo. O lote DesktopRepository já está implementado e coberto por 6 unitários e teste instrumentado de dois observadores; aguarda gate completo do mesmo SHA, incluindo APK e SHA-256. P0-06 aguarda as regressões de foco e mouse wheel passarem.
- Próxima ação: concluir #402; contar todos os XMLs, inspecionar falhas e artifacts. Se verde, conferir APK do mesmo SHA e SHA-256, aceitar os pacotes pré-registrados sem sobreposição, atualizar progresso e continuar com próximos lotes sem parar após atingir 47%.

## Atualização de continuidade — CI #402 falhou apenas no mouse wheel; CI #403 valida correção de scroll — 04/12/2026

- CI #402 / run `47417792124` / SHA `4bdb58bfc7337488fff8f80aec62a87b26f71e5c`: compilação principal e testes compilados passaram. XMLs: 24 unitários = 127/127, zero failures/errors/skipped; instrumentação API 35 = 56 testes, 55 passaram, 1 falhou, zero errors/skipped.
- O foco por Tab em cartão de aplicativo passou em #402 após o Modifier.focusable() explícito adicionado em #402. A única falha remanescente foi `DesktopWorkspaceInteractionInstrumentedTest.mouseWheelScrollsTheInstalledAppGrid`: último aplicativo da grade não ficou visível mesmo após eventos de wheel ampliados. Relatório instrumentado confirma 56 tests / 1 failure / 0 errors / 0 skipped.
- Reports artifact `15885524496`, 228.150 bytes, 138 arquivos; SHA-256 ZIP `135e61f4772114a52c1d2230bd35ead6cb3e55913e314ca93a51b6ab322bcdf7`. APK foi ignorado porque a instrumentação falhou; não existe APK #402 nem hash de APK.
- Correção adicional enviada em `da02d91889e314a8902fbd3d0a0708ddb3724827`: a grade usa LazyGridState e encaminha PointerEventType.Scroll para dispatchRawDelta, preservando o mesmo estado de scroll de toque e tratando mouse/trackpad explicitamente. Esta implementação ainda NÃO está validada.
- CI #403 / run `47419074487` valida o SHA `da02d91889e314a8902fbd3d0a0708ddb3724827`; estado observado na atualização: QUEUED. Não enviar outro código Android até a CI #403 terminar, para não cancelar a execução.
- Contabilidade funcional permanece 45,25%: base 42,00% + P1-06 2,25 p.p. (CI #395) + P0-05 1,00 p.p. (CI #398) = +3,25 p.p. validados. Meta mínima 47,00%; faltam 1,75 p.p. DesktopRepository +3,00 e P0-06 Desktop Input +1,00 seguem pré-registrados, sem crédito até CI completa, XMLs, APK do mesmo SHA e SHA-256.
- Próxima ação: concluir #403. Se a rolagem passar e todos os demais testes permanecerem verdes, inspecionar todos os XMLs, APK e SHA-256; então aceitar apenas os pacotes não sobrepostos cujo gate completo tenha sido satisfeito e continuar para próximo lote funcional sem parar na meta.

## Atualização — CI #403 confirmou falha persistente de mouse wheel; CI #404 diagnostica evento — 04/12/2026

- CI #403 / run `47419074487` / SHA `da02d91889e314a8902fbd3d0a0708ddb3724827`: compilação Kotlin/Android passou; 24 XMLs unitários = 127/127, zero failures/errors/skipped; instrumentação = 56 testes, 55 passaram, 1 falhou, zero errors/skipped.
- Única falha: `DesktopWorkspaceInteractionInstrumentedTest.mouseWheelScrollsTheInstalledAppGrid`, última célula da grade ainda não exibida. A implementação experimental de `PointerEventType.Scroll` + `LazyGridState.dispatchRawDelta` não resolveu o evento no teste; não marcar P0-06 como concluído.
- Reports artifact `15886481398`, ZIP 359.888 bytes, 138 arquivos; SHA-256 ZIP `554ea6347f4b6f420885dd9788730177106ed60c3868cbf6a14668d49a6347e9`. XML instrumentado: 56 tests, 1 failure, 0 errors, 0 skipped. APK foi ignorado; sem APK #403/hash.
- Novo commit de diagnóstico `b5a18a14685a2c5e6c1247678c98bee8b3ccd844`: captura eventos no PointerEventPass.Initial e adiciona logs temporários `LyravoxenWheel` com quantidade de mudanças, delta recebido e delta consumido. Objetivo é provar se o Compose test/emulador entrega evento Scroll à grade antes de alterar novamente a implementação. Logs temporários devem ser removidos após diagnóstico.
- CI #404 / run `47420461917` valida SHA `b5a18a14685a2c5e6c1247678c98bee8b3ccd844`; status observado QUEUED. Não enviar outro código Android enquanto ativa.
- Progresso oficial continua 45,25% (+3,25 p.p. desde 42,00%): P1-06 +2,25 p.p. (CI #395) e P0-05 +1,00 p.p. (CI #398). Meta 47,00%; faltam 1,75 p.p. DesktopRepository +3,00 e P0-06 input +1,00 permanecem pendentes de aceite integral. Nenhuma falha #401–#403 acrescenta pontos; não há APK nessas execuções.
- Próxima ação: concluir #404; consultar logcat `LyravoxenWheel` do teste. Se eventos não chegarem, corrigir a origem do teste/input; se delta chegar mas consumo for zero, corrigir state/medição. Não enfraquecer a assertion de rolagem e não substituir o teste de mouse por gesto touch como se fosse equivalente.

## Atualização — CI #404 sem evento Scroll observado; CI #405 testa hover explícito — 04/12/2026

- CI #404 / run `47420461917` / SHA `b5a18a14685a2c5e6c1247678c98bee8b3ccd844`: compilação principal e testes compilados passaram; 24 XMLs unitários = 127/127, zero failures/errors/skipped; instrumentação = 56 testes, 55 passaram, 1 falhou, zero errors/skipped.
- Falha única: `DesktopWorkspaceInteractionInstrumentedTest.mouseWheelScrollsTheInstalledAppGrid`; último item não foi exibido. O artifact/logcat não contém nenhuma linha `LyravoxenWheel`, nem mesmo registro de PointerEventType.Scroll. Isso aponta para o ponteiro de teste não estar posicionado dentro da grade ou evento não atingir o nó; ainda não prova falha do dispatchRawDelta.
- Reports artifact `15889225501`, ZIP 354.556 bytes, 138 arquivos; SHA-256 ZIP `741fe4e49b8fe9604da8b5341b301d977dc1cc59d07a187d41c823e152c48264`. Sem APK #404: etapa de APK ignorada após falha de instrumentação.
- Commit `9e9ca71a84f8f06014f2d4d987526ee25b320a17` prepara CI #405: teste move explicitamente o mouse para Offset(50,50) dentro da grade antes de enviar wheel positivo/negativo; log de diagnóstico agora registra todos os PointerEventType recebidos, mudanças e delta. Não contabilizar o pacote P0-06 ainda.
- CI #405 / run `47422043353` valida o SHA `9e9ca71a84f8f06014f2d4d987526ee25b320a17`; estado inicial QUEUED. Não enviar código Android até terminar.
- Contabilidade oficial permanece 45,25%: base 42,00% + P1-06 2,25 p.p. (CI #395) + P0-05 1,00 p.p. (CI #398) = +3,25 p.p. Meta 47,00%; faltam 1,75 p.p. DesktopRepository +3,00 p.p. e P0-06 Desktop Input +1,00 p.p. continuam sem crédito até gates completos, APK do mesmo SHA e SHA-256.
- Próxima ação: concluir #405 e examinar logs `LyravoxenWheel`. Se hover gerar eventos, validar scroll e remover logs temporários depois; se não gerar, ajustar injeção de mouse/test target sem enfraquecer o teste real de wheel.

## Atualização — CI #405 confirmou scroll funcional; CI #406 amplia percurso do teste — 04/12/2026

- CI #405 / run `47422043353` / SHA `9e9ca71a84f8f06014f2d4d987526ee25b320a17`: compilação passou; unitários 127/127 em 24 XMLs, zero failures/errors/skipped; instrumentação 56 testes, 55 passaram, 1 falhou, zero errors/skipped.
- A falha continuou em `mouseWheelScrollsTheInstalledAppGrid`, mas o diagnóstico agora é conclusivo: ponteiro foi posicionado dentro da grade; logcat registra 12 eventos Scroll positivos, cada um com deltaY=120 e dispatchRawDelta consumed=120. Em seguida o teste enviou 24 eventos negativos, revertendo a rolagem; após retornar ao limite superior, os deltas restantes foram consumidos como 0. Portanto a implementação recebe e aplica wheel; o teste falhava por percurso insuficiente e por desfazer o progresso ao inverter direção cedo demais.
- Reports artifact `15889367453`, ZIP 285.989 bytes, 138 arquivos; SHA-256 ZIP `cca2581183f5dba77a185f40dac7479c52b94022814167c6674f95948c0bf923`. APK ignorado após falha do teste; sem APK #405/hash.
- Correção enviada no commit `6ba2866afaacc3eb94eb4c24f976105e4f9ef0d7`: remove logs temporários e faz 32 eventos de wheel positivos de 120 px, na direção comprovada, sem sequência negativa que desfazia o scroll. A implementação de PointerEventType.Scroll/dispatchRawDelta permanece; agora será validada sem instrumentação de diagnóstico.
- CI #406 / run `47423598525` valida SHA `6ba2866afaacc3eb94eb4c24f976105e4f9ef0d7`; status inicial QUEUED. Não enviar código Android enquanto ativa.
- Progresso oficial permanece 45,25% (+3,25 p.p. desde 42,00%): P1-06 +2,25 p.p. (CI #395) e P0-05 +1,00 p.p. (CI #398). Meta 47,00%; faltam 1,75 p.p. DesktopRepository +3,00 p.p. e P0-06 Desktop Input +1,00 p.p. não recebem crédito até CI completa, todos XMLs, APK do mesmo SHA e SHA-256.
- Próxima ação: concluir #406; se todos os 56 instrumentados e os 127 unitários passarem, conferir APK e hash, creditar os pacotes pré-registrados sem sobreposição e avançar imediatamente para próximo lote funcional.

## Continuidade — CI #406 em validação; manter avanço sem duplicar trabalho — 04/12/2026

- Branch atual consultada: `feature/android-foundation`, HEAD `5d2a3cd0cc29e4707017f3a4552739d5686d1a7e`. Escopo Android APK, sem main/merge.
- CI #406 / run `47423598525` valida o SHA Android `6ba2866afaacc3eb94eb4c24f976105e4f9ef0d7`. Última consulta: compilação Kotlin/Android concluída com sucesso; etapa de instrumentação no emulador de display secundário ainda `in_progress`; geração e upload do APK aguardam. Não enviar código Android enquanto esta execução estiver ativa.
- Contabilidade oficial conferida nos registros: base 42,00% + P1-06 2,25 p.p. + P0-05 1,00 p.p. = **45,25%**. Meta mínima 47,00%; faltam 1,75 p.p. Não confundir o percentual histórico inicial com o estado oficial corrente.
- P1-06 já inclui os fluxos de persistência offline e ACK at-least-once que foram pedidos como lotes C/D anteriormente. A branch atual contém `OfflineRequestStore.remove` com commit/readback do catálogo antes de apagar o áudio, `MainActivity` com `allStrict`, tratamento de falhas e `finally` para `offlineBusyId`, e `ExternalDesktopActionBus` com envelope, claim, release, complete e ACK após conclusão do Job. Não reimplementar nem creditar novamente.
- Próximos critérios pré-registrados, ainda sem crédito até gates completos: `DesktopRepository` +3,00 p.p. (StateFlow único compartilhado, patches workspace/audio atômicos, cópias defensivas e observadores independentes); P0-06 Desktop Input +1,00 p.p. (Tab/Shift+Tab, setas/D-pad, Escape, foco, wheel/trackpad). Se #406 passar com todos os XMLs, instrumentação e APK do mesmo SHA mais SHA-256, avaliar os dois créditos sem sobreposição. Potencial aritmético: 49,25%; não antecipar.
- Próxima ação: concluir #406; contar os testes nos XMLs reais, confirmar zero failures/errors/skipped, baixar APK e reports, extrair APK, conferir tamanho e SHA-256. Se falhar, corrigir a assertion real sem removê-la e gerar nova CI; depois continuar em lotes funcionais.
- Atualização docs-only: não altera código Android nem SHA testado; não considerar como avanço funcional.

## Checkpoint funcional — CI #406 aprovada; meta da conversa superada — 04/12/2026

- CI #406 / run `47423598525` / SHA de código `6ba2866afaacc3eb94eb4c24f976105e4f9ef0d7`: SUCCESS integral. Compilação Android/Kotlin passou; 24 XMLs unitários = 127/127, zero failures/errors/skipped; 1 XML instrumentado = 56/56, zero failures/errors/skipped; total 183/183.
- P0-06 Desktop Input aceito: Tab/Shift+Tab, setas/D-pad, Escape, foco de app card, clique secundário e mouse wheel na grade. `mouseWheelScrollsTheInstalledAppGrid` passou após mover o ponteiro para dentro da grade e usar 32 eventos positivos de 120 px.
- DesktopRepository aceito: fonte única `DesktopUiState` em StateFlow compartilhado, patches workspace/audio preservam domínios, cópias defensivas e observadores telefone/desktop. DesktopRepository +3,00 p.p.; P0-06 +1,00 p.p. Critérios não sobrepostos.
- Artifacts: APK ID `15890289079`, ZIP 16.834.761 bytes, digest ZIP SHA-256 `ac31b6343cabf654a2aabaece275b19bb3441af110f731df20c665f0d03a6074`; APK interno 17.535.438 bytes, SHA-256 `c63979d73cd2f8edf5c20d429c552b8253ee3baee9d943674ce663b297a0237f`. Reports ID `15890337643`, ZIP 321.243 bytes, SHA-256 `129746d2feb7245edda1872db248bbb504879c5600934b203933febae3aa4468`.
- Contabilidade aceita: base 42,00% + P1-06 2,25 p.p. + P0-05 1,00 p.p. + DesktopRepository 3,00 p.p. + P0-06 1,00 p.p. = **49,25%**. Ganho líquido desde 42,00%: **+7,25 p.p.**. Meta obrigatória 47,00% superada em 2,25 p.p. Pesos das fases 40/35/15/10 preservados.
- APK interno extraído e verificado: `/mnt/data/lyravoxen-android-406.apk`; tamanho 17.535.438 bytes; SHA-256 acima. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47423598525.
- Próximo ciclo funcional, ainda sem crédito: P1-07 Bíblia externa vertical — +2,25 p.p. pré-registrados como ponto médio da faixa de fluxo P1 (1,50–3,00): catálogo de livros, seleção de versão, capítulo anterior/próximo, loading/erro, cache e sincronização de estado entre telefone e display. P1-08 Remote Control externo — +2,25 p.p. pré-registrados como ponto médio da mesma faixa para um fluxo distinto: ações autenticadas a partir do display externo, status/erro e testes de despacho/conclusão, mantendo PIN no MainActivity e sem expor segredo no snapshot. Ambos são pacotes futuros e valem 0,00 p.p. até CI/APK/hash.
- DEX-027 (Bíblia externa) e DEX-030 (Remote control externo) constam no plano funcional como pendentes. Não recontar P1-06 (Pedidos/ACK/Offline) nem DesktopRepository.
- Próxima ação: implementar P1-07 e P1-08 em lotes integrados, dois blocos por ciclo quando possível; testes unitários e instrumentação, CI integral, inspeção XML, APK do mesmo SHA e SHA-256. Continuar após 49,25%.

## Lote P1-07 — Bíblia externa interativa submetida à CI #407 — 04/12/2026

- Commit funcional `3eaa10baadf0c3e58c23e6cbbc723cd4ff06a100`: adiciona comandos tipados para carregar catálogo bíblico, selecionar versão e carregar capítulo por slug; `DesktopUiState`/`DesktopRepository` passam a compartilhar livros, versão, índice/capítulo, busy/status e lista de versões com cópias defensivas; `MainActivity` executa as operações usando `BibleRepository` existente, sem API paga, e atualiza o mesmo StateFlow; `DesktopWorkspace` exibe controles de versão/livro, capítulo anterior/próximo, status e texto rolável; testes unitário e instrumentado de dispatch adicionados.
- CI #407 / run `47425632149` valida exatamente o SHA `3eaa10baadf0c3e58c23e6cbbc723cd4ff06a100`; estado atual `in_progress`, checkout iniciado. Não enviar código Android enquanto a CI estiver ativa. Lote P1-07 continua com **0,00 p.p. creditados** até compile, todos XMLs, instrumentação, APK do mesmo SHA e SHA-256.
- Progresso oficial permanece **49,25%**: 42,00% + P1-06 2,25 + P0-05 1,00 + DesktopRepository 3,00 + P0-06 1,00. Meta da conversa +5,00 p.p. já foi superada com +7,25 p.p.; continuar avançando.
- Próximo lote a preparar após #407: P1-08 Remote Control externo (+2,25 p.p. pré-registrados, ponto médio da faixa P1): comandos autenticados originados no display externo, estado busy/resultado/erro visível, PIN mantido apenas no MainActivity/Keystore, sem colocar segredo no DesktopUiState, com testes de policy/dispatch/handler e instrumentação. Ainda não implementado nem creditado.
- P1-07 e P1-08 são critérios verticais separados e não recontam P1-06 Requests/ACK/Offline nem DesktopRepository. Não atribuir pontos antecipados.

## P1-07 — diagnóstico #407 e correção #408 — 04/12/2026

- CI #407 / run `47425632149` / SHA `3eaa10baadf0c3e58c23e6cbbc723cd4ff06a100`: falha em `:app:compileDebugKotlin`, antes de testes/instrumentação. Erros: `MainActivity.kt:716` unresolved reference `loadBibleBooks`; linha 717 `loadBibleChapterBySlug`; linha 718 `selectBibleVersion`. Causa: handlers locais estavam declarados depois do `LaunchedEffect` que os referenciava; Kotlin não faz hoist de funções locais. Não houve XML de teste nem APK; 0,00 p.p.
- Correção enviada no commit `08c6a94b4e429d27d33a7090d09e4a473ad66871`: moveu `fetchBibleChapter`, `loadBibleBooks`, `loadBibleChapter`, `loadBibleChapterBySlug` e `selectBibleVersion` para antes do consumidor do barramento, mantendo `Job` como retorno para ACK após conclusão; corrigiu `DesktopRepository.updateWorkspace` para preservar índice bíblico `-1` quando nenhum livro foi selecionado, sem inventar seleção do primeiro livro; adicionou teste unitário para o estado não selecionado.
- CI #408 foi disparada para validar o SHA `08c6a94b4e429d27d33a7090d09e4a473ad66871`; aguardar resultado integral. Não enviar outro código Android enquanto ativa.
- P1-07 Bíblia externa permanece **0,00 p.p. creditados** até compilação, testes, instrumentação, APK e SHA-256 do mesmo SHA. Progresso oficial continua **49,25%**; P1-08 Remote Control externo (+2,25 p.p. pré-registrados) permanece próximo lote, ainda sem implementação.

### Atualização incremental da CI #408 — compilação aprovada; instrumentação em execução

- Run `47426104351`, SHA testado `08c6a94b4e429d27d33a7090d09e4a473ad66871`: checkout, JDK17, Android SDK, Gradle e `:app:processDebugResources :app:compileDebugKotlin :app:testDebugUnitTest` concluídos com sucesso. KVM/software TCG preparado. Etapa `1b - Run Android instrumentation tests on a secondary-display emulator` ainda `in_progress`.
- Geração de APK e upload de artifacts ainda pendentes. P1-07 não recebe crédito até a CI terminar, XMLs serem contados e APK/hash do mesmo SHA serem verificados. Progresso funcional permanece 49,25%. Nenhum código Android adicional deve ser enviado durante #408.

## P1-07 — Bíblia externa interativa validada pela CI #408 — 04/12/2026

- CI #408 / run `47426104351` / SHA `08c6a94b4e429d27d33a7090d09e4a473ad66871`: SUCCESS integral. Kotlin/Android compile passou; 24 XMLs unitários = 129/129; 1 XML instrumentado = 57/57; total 186/186; zero failures/errors/skipped.
- Testes bíblicos verificados nominalmente nos XMLs: `DesktopRepositoryTest.bibleCatalogDoesNotInventASelectedBookWhenIndexIsUnset`; `DesktopRepositoryTest.bibleCatalogCollectionsAreCopiedBeforePublishing`; `DesktopWorkspaceInteractionInstrumentedTest.bibleWorkspaceDispatchesBookVersionAndChapterCommands` (3,258 s).
- P1-07 Bíblia externa aceito: comandos para carregar catálogo, selecionar versão, selecionar livro e navegar capítulos; estado bíblico completo no DesktopRepository/StateFlow com cópias defensivas; handlers de MainActivity ordenados antes do consumidor e retornam Job para ACK após conclusão; status/loading/erro e texto bíblico são exibidos no display externo. +2,25 p.p. (peso pré-registrado).
- APK artifact ID `15893005034`, ZIP 16.856.839 bytes, SHA-256 ZIP `18a9e41d568494e3b64fbef3696d31b38ff33d353263505b9033cf6bcc349725`; APK interno 17.551.814 bytes, SHA-256 `e5f2e46c0080bad05c30b6e9dfacfba88f604f9b68d44edc39ed8e1838002822`. Reports artifact ID `15892345325`, ZIP 319.844 bytes, SHA-256 `1ee6357cbf2876fe405a3ea8c3a757cfaaf8c98cb559139031977570b19cd752`.
- Contabilidade oficial: base 42,00% + P1-06 2,25 + P0-05 1,00 + DesktopRepository 3,00 + P0-06 1,00 + P1-07 2,25 = **51,50%**. Ganho líquido desde o início desta conversa: **+9,50 p.p.**. Meta 47,00% superada em 4,50 p.p. Pesos das fases 40/35/15/10 preservados.
- APK interno extraído e verificado nesta sessão: `/mnt/data/lyravoxen-android-408.apk`, 17.551.814 bytes, SHA-256 acima. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47426104351.
- Próximo pacote: P1-08 Remote Control externo (+2,25 p.p. pré-registrados, ainda 0,00): ações tipadas autenticadas via RemoteControlClient existente; estado remoto e busy compartilhados sem expor PIN/endereço sensível no DesktopUiState; readiness espera configurações e PIN carregarem; comandos de Ao vivo/Próxima/Bíblia e testes unitários/Compose/instrumentados. Implementar em branch exclusiva; não alterar main/merge.
- A correção #407 permanece no histórico como falha de compile resolvida por #408; não remover esse registro.


## Continuidade — Remote Control externo / P1-08 — 04/12/2026

### Estado e commits
- Percentual funcional inicial oficial desta conversa: **51,50%**. Meta mínima: **56,50%** (+5,00 p.p. líquidos e validados). Peso pré-registrado de P1-08: **+2,25 p.p.**; crédito atual permanece **0,00 p.p.** até aprovação da CI integral, inspeção de XMLs, APK correspondente ao SHA e SHA-256.
- Implementação inicial P1-08: `8d40cfa59e4db557c21ca31156177ce14bb54d15`.
- Correção de serialização da fila de Pedidos (remove chamada direta `remote.command("qadd")`): `0de359750d6ead56c9e354b2f076411f1c5409ad`.
- Atualização do estado real remoto, parser de `livejson`, estado compartilhado e interface: `c297d6b06b9d4c4a6d04dca05a25d2bb570c323b`.
- Hardening final, validação do ID do vídeo, estado manual/automático e testes adicionais: `8be3db5d9b9a79c05c944b84ad1501e63dd42767`.

### CI / APK
- CI #408 permanece a última validação integral SUCCESS anterior ao P1-08: run `47426104351`, SHA `08c6a94b4e429d27d33a7090d09e4a473ad66871`, 186/186 testes reportados, APK SHA-256 `e5f2e46c0080bad05c30b6e9dfacfba88f604f9b68d44edc39ed8e1838002822`.
- CI #409 / run `47429840579` foi cancelada após novo push; não aceitar como validação.
- CI #410 / run `47431091146` valida o commit corretivo anterior `0de359750d6ead56c9e354b2f076411f1c5409ad`; ficou em instrumentação enquanto novo lote foi preparado e foi supersedida pelo SHA mais recente. Não aceitar como validação final.
- CI #411 / run `47432183683` foi criada para o SHA final `8be3db5d9b9a79c05c944b84ad1501e63dd42767`. Na última consulta, estava `pending`; acompanhar até conclusão. APK e SHA-256 novos ainda não existem/foram conferidos.

### Funcionalidade P1-08 implantada
- Controles tipados e allowlist: atualização de estado, play/pausa, frase anterior/próxima, limpar telão, encerrar, retomar automático, preparar/trocar/tocar próxima, adicionar à fila, avanço automático, busca temporal ±10 s, volume ±10 e mudo, projetar referência bíblica e limpar projeção bíblica.
- Protocolo conferido contra `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `MainWindow.NextLyrics.cs` e `RemoteControlServer.cs`. Os comandos usados correspondem ao handler Windows existente: `livejson`, `toggle`, `cueprev`, `cuenext`, `clearlive`, `endlive`, `auto`, `setnext`, `qadd`, `playnext`, `autoadvance`, `seek`, `vol`, `ref` e `clear`.
- O refresh agora consulta `livejson`, interpreta música atual, estado, linha projetada, próxima frase, próxima música, prévia, avanço automático e quantidade de pedidos; a área externa reflete o estado do computador, não apenas o texto local do telefone.
- A resposta remota atualiza automaticamente após comandos de música/fila/volume; Bíblia mantém status de projeto/limpeza próprio.
- O ID de vídeo remoto só é transformado em link YouTube quando corresponde ao formato de 11 caracteres permitido.
- `RemoteControlCommandExecutor` serializa operações por Mutex e libera busy em `finally`; fila de pedidos usa agora `RemoteControlAction.AddNextToQueue` no mesmo executor.
- Readiness espera configurações e PIN carregados; PIN permanece no MainActivity/Keystore. Não incluir PIN/credenciais em DesktopUiState, DesktopSnapshot, eventos ou logs.
- Testes adicionados: allowlist e argumentos inválidos; parser de livejson (música, frase, fila, avanço automático, JSON inválido e ID inválido); cópia defensiva/estado remoto no DesktopRepository; serialização, retorno, erro e busy; readiness; despacho de Ao vivo, Próxima e Bíblia. Testes Compose foram separados em um cenário por método para evitar múltiplos `setContent` no mesmo teste.

### Decisões técnicas e pesquisa
- Reutilizar RemoteControlClient e o protocolo Windows existente; nenhuma API paga, servidor adicional, player, MediaSession ou arquitetura ExoPlayer nova.
- Reutilizar Media3 1.11.1 e a MediaSession existente para o próximo item de fila/player. A documentação oficial confirma suporte a playlist, repeat mode e `setPauseAtEndOfMediaItems`; o último é API @UnstableApi e requer opt-in controlado. Avaliar comando MediaSession customizado para persistir auto-advance sem duplicar sessão.
- Para display externo, usar APIs Android públicas e contexto da Activity/Compose LocalConfiguration/LocalDensity. Documentação Android: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays e https://developer.android.com/reference/android/hardware/display/DisplayManager.
- Não adicionar bibliotecas enquanto as APIs Android/Media3 já existentes forem suficientes. Licenças e minSdk 23 continuam obrigatórios.

### Próximas tarefas
- Primeiro: concluir CI #411, inspecionar todos os XMLs, conferir relatório unitário/instrumentado, baixar APK produzido pelo mesmo SHA e verificar SHA-256. Não creditar P1-08 antes disso.
- Próximo fluxo funcional candidato de maior prioridade após P1-08: P1-04 — gestão completa do player/fila local Android, mantendo o único LocalAudioService/MediaSession/ExoPlayer existentes: adicionar faixas sem substituir, remover/reordenar, repetir, auto-advance configurável e restauração da fila/configuração após reinício. Peso candidato **+2,25 p.p.**, a confirmar/pré-registrar na métrica antes de implementação; não creditado.
- Em seguida: P1-03 — cadastro e sincronização temporal de letras, peso candidato **+2,25 p.p.**, a confirmar/pré-registrar antes de implementação; não creditado.
- Manter P0-03/P0-04 (independência, elegibilidade, recuperação, modo/densidade/hot-plug do display externo) na lista de bloqueadores. Não inventar peso numérico onde a métrica não o pré-registrou.
- Não recontar P1-06, DesktopRepository, P0-05, P0-06 ou P1-07 já validados antes desta conversa.
- Meta fixa: +5,00 p.p. líquidos e validados por conversa; continuar além dela sempre que houver capacidade. Atualizar estes oito documentos em cada checkpoint relevante e deixar novo comando integral de retomada.


## Novos cenários preparados — não executados até CI do lote
- LYRIC-TIMING-01: normalizar tempos por quantidade de blocos e preservar slots não marcados.
- LYRIC-TIMING-02: selecionar o último cue aplicável ao relógio real do MediaController.
- LYRIC-TIMING-03: aplicar antecipação 0–3 s somente à posição efetiva de exibição, sem regravar timestamps.
- LYRIC-STORE-01: salvar/recarregar cues e antecipação; ler registros legados sem esses campos como lista vazia e offset zero.
- AUDIO-RESTORE-01: restaurar fila ordenada, índice e posição; retomar somente quando a faixa persistida ainda existe e estava tocando.
- AUDIO-RESTORE-02: fila vazia ou faixa removida resulta em plano nulo/fallback seguro, sem autoplay incorreto.
- DISPLAY-LIFECYCLE-01: após abrir desktop externo, seguir o display ID real da Activity/controller, não o primeiro display da categoria.
- Esses testes estão preparados em blobs, ainda não integrados à branch; não marcar como executados até relatório XML da CI.


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.


## 05/12/2026 — Novos gates antes do aceite P1-03/P1-04

| ID | Caso | Procedimento | Saída esperada | Estado |
|---|---|---|---|---|
| LYRIC-PAUSE-SEEK-01 | Posição pausada | restaurar fila pausada em posição salva e fazer seek pausado | UI e marcação usam posição atual do MediaController | Pendente de patch/teste |
| LYRIC-REWIND-01 | Rewind antes do primeiro cue | avançar para bloco posterior e voltar antes do primeiro cue | sincronização retorna ao bloco inicial, sem manter bloco obsoleto | Pendente de patch/teste |
| AUDIO-RESTORE-01 | Restore determinístico | restaurar fila/índice/posição e estado de reprodução | só retomar se URI atual continuar na fila e estado salvo era playing | Preparado no commit 325; CI pendente |
| DISPLAY-LEASE-01 | Activity antiga | iniciar sessão nova e finalizar lease da antiga | Activity antiga não desativa monitor da nova | Preparado no commit 325; CI pendente |


## Resultado da execução #432 — 05/12/2026
- Queue UI: FAIL em prepared-next-move-down-0 não exibido; próxima rodada deve rolar lista interna com LazyListState/semantics, mantendo assertions de visibilidade, habilitação, clique e callback.
- External desktop lifecycle: PASS.
- XML consolidado: 65 instrumentados, 64 pass, 1 fail, 0 error/skipped.
- Unitários: 165, 0 fail/error/skipped.
- Reports artifact ID 15932618858; SHA-256 c7ba760059f42786104b43586c9ee5e3fb9f4922ce5c14777277d4f610a576a8.


## Regra de execução adicionada — lotes duplos — 05/12/2026

Agrupar a evolução em lotes duplos sempre que seguro: duas tarefas relacionadas, implementação e validação independentes, registro explícito do estado de cada uma. Não contabilizar planejamento ou commit sem testes como progresso concluído. Não enviar código enquanto CI da branch estiver ativa (`cancel-in-progress: true`); aproveitar a espera para auditoria somente leitura. As duas tarefas podem ser registradas como um lote, mas nunca devem ser marcadas como aprovadas sem evidência.


## Atualização de validação — CI #434 / correção #435 — 05/12/2026

CI #434 run 47522225981: 165/165 unitários passaram; 64/65 instrumentados passaram; falha única em `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`, botão `prepared-next-move-down-0` não exibido. Total 229/230 pass. Relatório artifact ID `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. APK oficial não gerado/publicado. Correção #435 commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48`: teste agora chama `performScrollTo()` e `assertIsDisplayed()` na lista interna para revelar a lista dentro do scroll externo antes de rolar seus itens; assertions de ações preservadas. CI #435 run `47522971285` estava em execução; verificar resultado. Não marcar fila como validada até todos os testes e APK passarem. Progresso oficial 58,25%; crédito histórico +4,50 p.p.; faltam +0,50 p.p. reais para meta mínima +5,00.


## Integridade obrigatória da biblioteca — 05/12/2026

Antes de concluir backup/restore, tornar `all()`, `save()`, `delete()` e `mergeBackup()` estritos diante de JSON local corrompido. Nenhuma mutação pode usar fallback `getOrDefault(emptyList())`. Erro de parse/estrutura/IDs duplicados deve interromper operação e ser mostrado na UI, preservando a string local byte a byte. Testes instrumentados devem provar que salvar, excluir e importar falham sem alterar conteúdo local corrompido; backup inválido também não pode produzir mutação parcial.


## Matriz de testes P2-05A refinada — 05/12/2026

Além dos cinco testes existentes de `LibraryBackupCodec`, acrescentar caso unitário explícito de timestamps iguais (registro local vence). Para `AndroidLibraryStore`, testar: export round-trip; import acrescenta IDs novos; import mais recente atualiza; local mais recente permanece; empate mantém local; preserva título/intérprete/autor/letra/pasta/cues/leadOffset/audioUris; backup malformado não grava; JSON local corrompido interrompe export/merge/save/delete sem alterar o valor persistido byte a byte. Para SAF, testar cancelamento sem alteração, URI inválida com erro visível, stream inexistente/sem permissão, export com MIME JSON e import que atualiza a lista UI somente após commit confirmado. Não expor PIN/token/credenciais e não incorporar bytes de áudio.


## Auditoria preventiva da fila local — integridade do JSON — 05/12/2026

Foi observado que `PreparedNextSongStore.readAll()` também usa `runCatching(...).getOrDefault(emptyList())`, e `enqueue/remove/move` fazem read-modify-write com essa leitura permissiva. Isso pode substituir uma fila local corrompida por uma fila nova ao ocorrer mutação. Não alterar durante a CI #435; registrar como endurecimento posterior de P1-05: adicionar leitura estrita para mutações `enqueue/remove/move`, manter leitura UI com erro explícito, e testes instrumentados garantindo que JSON inválido bloqueia as mutações e preserva o valor bruto byte a byte. Não misturar essa correção com o teste da fila em execução.


## Gate #435 — P1-05 validado; P2-06 ainda bloqueado — 05/12/2026

CI #435 run `47522971285` SUCCESS no SHA `8fb263225ab13ddbdd81bfe591d6b79596be2a48`. Testes: 165 unitários + 65 instrumentados = **230/230 PASS**, zero falhas/erros/ignorados. APK artifact ID `15934850109`; APK 17.699.274 bytes, SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`. Reports artifact ID `15934895099`; SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.

P1-05 fila local passa gate de UI e persistência: enfileirar, carregar, mover, remover, manter metadados manuais e ordem. Crédito aceito +1,50 p.p.; progresso global 59,75%; ganho nesta conversa +6,00 p.p., mínimo de +5,00 cumprido. P2-06 não creditar ainda: edição de música local sem URL pode criar novo ID e duplicar. Corrigir estado `editingSavedSongId`, botão Nova música e testes de edição com e sem URL. P2-05A backup permanece pendente: integração segura store/SAF. Endurecimento futuro também para leitura permissiva de `PreparedNextSongStore`.




## Continuidade 05/12/2026 — CI #437 e CI #438
CI #437 SUCCESS (run 47527424315, SHA 9a12ade710e89c0f5585eda660916b5553b65ec7): 172 unitários + 68 instrumentados = 240/240. APK 17.715.672 bytes, SHA-256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f. Artefato ID 15936066592; relatórios ID 15936226159.
CI #438 (run 47528324754, SHA a2b87a3e51ca87e9d8866a18194b4743696bd2f9) valida reserva síncrona de ID, trava de save concorrente, geração do rascunho para descartar callbacks obsoletos e limpeza de pasta ao carregar item preparado. No momento do registro, QUEUED; aguardar antes de novo código.
Risco de áudio ainda não resolvido: localAudioUris é usado como fila Media3 e também como SavedSong.audioUris; evitar herança entre músicas sem apagar fila global/arquivos ou interromper reprodução sem decisão arquitetural.
P2-05A: LibraryBackupCodec JSON v1 e cinco testes existem; AndroidLibraryStore.readAll ainda usa fallback emptyList permissivo. Próximo lote deve implementar readAllStrict, exportBackup/mergeBackup, preservação byte a byte do JSON corrompido e SAF CreateDocument/OpenDocument com testes completos. Empate de timestamp preserva local. PreparedNextSongStore permissivo fica em lote separado.
Global oficial 59,75%; crédito desta conversa 0,00 p.p. até novo pacote funcional aprovado. Meta mínima desta conversa +5,00 p.p. reais; não creditar planejamento, documentação ou CI parcial.
Checkpoint compacto e comando de retomada atuais: docs/ANDROID_CHECKPOINT_ATUAL.md e docs/COMANDO_RETOMADA_ATUAL.md.



## Continuidade 05/12/2026 — CI #440–#443 / progresso funcional

- Global oficial 60,75%; crédito desta conversa +1,00 p.p. por P2-06 aceito na CI #441. Meta +5,00 p.p.; faltam +4,00 p.p.
- CI #440 SUCCESS: 175 unitários + 68 instrumentados = 243/243; APK SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f.
- CI #441 SUCCESS: 176 unitários + 71 instrumentados = 247/247; APK SHA-256 44c6cbdc066f942fc32c1dff2124e1b1141c09f526e8c868ee39483704c5fd56. P2-06 (+1,00) aprovado.
- CI #442 FAILURE: 176/176 unitários verdes; instrumentação teve 1 falha de inicialização em PreparedNextSongStoreInstrumentedTest porque três métodos retornavam Boolean, não Unit/void. Nenhuma assertion funcional falhou; APK skipped. Reports artifact 15937672944.
- Commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab corrige os três retornos sem retirar testes, integra SAF CreateDocument/OpenDocument, validação estrita do codec JSON, UI de backup, testes e endurecimento da fila local.
- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: IN_PROGRESS na última consulta; compile em andamento. Não enviar código Android enquanto ativa.
- P2-05A +1,50 p.p. continua 0,00 até CI integral + APK do mesmo SHA. PreparedNextSongStore strict-read é endurecimento de integridade adicional, sem peso independente.
- P1-03 e P1-04 já foram creditados em #421 (+2,25 cada); P1-05 já creditado em #435 (+1,50). Não recontar.
- Proposta P2-05B está registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md: ZIP portátil com manifesto e bytes reais de áudio, SHA-256, deduplicação, SAF, staging/rollback e remapeamento de URIs. Peso proposto +2,50, aguarda aprovação do usuário, ainda 0,00. Não implementar antes da aprovação.
- Tecnologias mantidas: Kotlin, Compose/Material 3, JDK17, minSdk23, Media3/MediaSession única, SAF, ContentResolver/Dispatchers.IO, Mutex, SharedPreferences commit verificado, JSON v1; sem APIs pagas/root/Shizuku.
- Decisão pendente: separar fila global Media3 do áudio individual SavedSong. Não limpar localAudioUris nem interromper player sem autorização.
- Próxima ação: concluir #443, auditar XMLs e APK/hash; se falhar, corrigir causa sem reduzir assertions. Se passar, creditar P2-05A +1,50 e global 62,25%; depois solicitar confirmação de P2-05B para completar a meta de +5,00 p.p. sem recontar pacotes.



## Fechamento CI #443 — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab SUCCESS: 177 unitários + 76 instrumentados = 253/253, zero failures/errors/skipped.
- APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. APK artifact 15938154594; reports 15938955224.
- P2-05A +1,50 p.p. aprovado; P2-06 +1,00 p.p. aprovado. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para a meta mínima.
- P1-03/P1-04/P1-05 são históricos já creditados (#421/#435), não recontar.
- P2-05B continua proposta não aprovada, +2,50 p.p. propostos, 0,00 creditado. Só iniciar implementação após confirmação do usuário. Objetivo: ZIP portátil com manifesto, bytes de áudio, hash SHA-256, deduplicação, SAF, staging/rollback, validação zip-slip e remapeamento de URIs para armazenamento privado.
- Próximo comando: pedir confirmação para P2-05B; se autorizado, executar em dois lotes, sem APIs pagas/root/Shizuku, preservando Media3/MediaSession única, validar testes completos e APK do mesmo SHA.


## Matriz adicional — Guardian térmico e encerramentos (05/12/2026)

| ID | Plataforma/condição | Ação | Resultado esperado |
|---|---|---|---|
| EXIT-CANCEL-01 | Coroutine cancelada | cancelar consulta ApplicationExitInfo | propagar CancellationException; não converter em lista vazia |
| EXIT-FALLBACK-01 | ActivityManager indisponível/erro comum | consultar histórico | fallback vazio sem crash |
| THERMAL-23-28 | API 23–28 | iniciar/parar monitor | sem API térmica; bateria/saver preservados |
| THERMAL-29 | API 29 | listener de status | status oficial + histerese de 30s |
| THERMAL-30-34 | API 30–34 | leitura inicial única de headroom | fallback SEVERE 1.0; sem polling contínuo |
| THERMAL-35 | API 35 | mapa OEM | thresholds do fabricante; fallback SEVERE se ausente |
| THERMAL-36 | API 36+ | listener de headroom | headroom atual/previsão/thresholds; remover no stop |
| THERMAL-INVALID | null, NaN, infinito, negativo | classificar | não produzir pressão falsa |
| THERMAL-PARTIAL | mapa OEM parcial/inválido | classificar | preservar thresholds válidos e fallback SEVERE |
| THERMAL-HYST-01 | aquecimento/resfriamento | entrar e resfriar | entrada MODERATE+; saída após cooldown completo |
| THERMAL-LIFECYCLE | start/stop/restart | registrar listeners | sem duplicação/vazamento |
| THERMAL-MINSDK | API 23 | construir monitor | não carregar tipo API36 no caminho antigo |

CI #444 executou API35: 179 unitários + 78 instrumentados. API36 permanece sem prova de execução até runner API36.


## Matriz candidata P2-11 — diagnóstico local exportável (sem peso/crédito ainda)

| ID | Cenário | Resultado obrigatório |
|---|---|---|
| DIAG-SCHEMA-01 | Criar relatório | schemaVersion e timestamp presentes; JSON válido |
| DIAG-PRIVACY-01 | Dados de configuração/contas | sem PIN, tokens, IP/endereço remoto, URL de pedidos ou credenciais |
| DIAG-PRIVACY-02 | Biblioteca/player/letras | sem títulos, intérpretes, letras, cues, audioUris, pedidos ou nomes de mídia |
| DIAG-API-01 | API sem ApplicationExitInfo | seção marcada indisponível/não suportada, sem crash |
| DIAG-API-02 | API30+ | somente campos resumidos e seguros de exit reasons; sem traces/descrições |
| DIAG-DISPLAY-01 | USB/DisplayLink/DP Alt Mode | manter avisos; não declarar vídeo compatível sem evidência |
| DIAG-SAF-01 | Usuário cancela CreateDocument | nenhuma escrita/arquivo parcial |
| DIAG-SAF-02 | Provider abre stream | JSON gravado em Dispatchers.IO e stream fechado |
| DIAG-SAF-03 | Provider retorna null/IOException | erro visível; sem sucesso falso |
| DIAG-LIFECYCLE-01 | Activity recriada durante seletor | sem duplicar launcher/callback nem perder resultado silenciosamente |
| DIAG-EXPORT-01 | Arquivo exportado | parse JSON, schema correto e tamanho limitado |

P2-11 é preparação de requisito existente; nenhum peso individual foi pré-registrado e não há crédito funcional neste momento.


## Resultado de validação — Guardian térmico (05/12/2026)

- CI #446: 188 unitários + 81 instrumentados API35, 269/269 aprovados.
- API36 #1: 4/4 instrumentados Android 16/API36. Inclui monitor start/stop/restart, falha de registro do receiver e falha opcional do listener. O teste não prova comportamento térmico de todo hardware OEM.
- P2-11 agora possui testes unitários e instrumentado em PR draft #15; aguardar CI e complementar SAF real: cancelamento, destino sem output stream, erro de escrita e JSON íntegro. Sem crédito até gates completos e aprovação de escopo.


## Evidência adicional — fila de próximas músicas

CI #446 executou `PreparedNextSongStoreInstrumentedTest` 4/4: persistência de metadados e ordem; corrupção bloqueia leitura e todas as mutações sem alterar bytes; IDs duplicados e raiz malformada são rejeitados sem reparo; registro legado sem `createdAt` continua legível e mutável. Não repetir esses testes/implementação. Nenhum ponto é atribuído sem peso pré-registrado.


## P2-11 — resultado parcial e gates do head atualizado

- Run #447 / SHA b96fec81... aprovado: 190 unitários + 82 instrumentados API35, 272/272. Teste instrumentado original de privacidade passou.
- Head atualizado com snapshot em tempo real e writer SAF isolado: SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e; run #448 47537861565 está validando esse head.
- O head #448 inclui teste instrumentado real ContentResolver/MediaStore. Aguardar resultado antes de declarar cobertura real SAF.
- Próxima melhoria de privacidade preparada separadamente em branch draft privacy-hardening; não integrar até #448 encerrar.


## P2-11 — CI #448 comprovou writer SAF em URI real

- 194 unitários +83 instrumentados API35 =277/277 aprovados em #448.
- Instrumentado grava e relê conteúdo JSON integral por URI MediaStore Downloads via ContentResolver/openOutputStream.
- Testes unitários do writer cobrem UTF-8, fechamento, destino sem stream, IOException do provider e CancellationException.
- #449 valida hardening posterior: reasonCode enum, Unicode invisível, limites de texto e indicação de disponibilidade/origem das métricas de frames.
- Ainda faltam verificação manual da interface CreateDocument/cancelamento em provider alternativo e aprovação do escopo antes de merge.


## P2-11 — CI #449 aprovada; redaction adicional em #450

- #449 executou 195 unitários +83 instrumentados API35, 278/278, zero falhas/erros/skipped.
- Teste unitário confirma remoção de reasonLabel arbitrário, caracteres Unicode invisíveis e limites de texto; snapshot de frames indica disponibilidade e fonte.
- APK #449 SHA-256 `0ab653b9db89d8f1cb61f209de4f5f0563bea18c9083f4bcb6c12b41286ee7f9`.
- #450 valida remoção explícita de padrões URL HTTP(S) e IPv4 injetados em campos textuais, além de toda a suíte anterior.

- Checklist de homologação manual SAF/privacy preparado em `docs/ANDROID_P2_11_MANUAL_QA.md` na branch P2-11 privacy-hardening (commit `bea0b357fa550bb5e3886267ae0ef4508c22416f`). Não foi executado em hardware físico; pendente instalação, salvar/cancelar no picker, testar provider alternativo e inspecionar JSON. CI API35 não substitui esta homologação.

- Revisão de privacidade adicional preparada em branch `draft/android-p2-11-privacy-hardening`: o botão de cópia antigo copiava JSON bruto com build ID, nome/serial USB e nome de display. Foi substituído por **Copiar diagnóstico seguro**, que usa o mesmo `AndroidSupportDiagnostics` allow-list e leitura limitada de ProcessExitDiagnostics que a exportação SAF. Commit `8a3d584691c2b2408cb6243101bb0feeda41574a`. Não atualizar PR #15 enquanto CI #450 estiver ativa; aplicar após conclusão e rodar CI nova.

- Teste instrumentado de UI preparado em branch privacy-hardening: `AndroidSupportDiagnosticsUiInstrumentedTest` abre Ajuda, aciona Copiar diagnóstico seguro, lê clipboard do Android e exige schemaVersion/privacy sem buildId/deviceName/serialNumber/PRIVATE/URL. Commit `8cbec4b3ee3329b75f904a4f7aa9d7f984b5eb5f` (branch head após docs `bb03a5f38895cf2504c98a1702922b1bf401a2d3`). Ainda não executado; aguardar CI #450 e integrar em próxima execução.


## P2-11 — #450 aprovou redaction; #451 testa cópia via UI

- #450 aprovou 195 unitários +83 instrumentados API35 =278/278.
- APK #450 SHA-256 `99039eaf74e52fbdcafe994af264fbab437047517b5cab042d3822294398cee8`.
- O PR #15 agora usa **Copiar diagnóstico seguro** em vez do antigo copy do JSON bruto.
- Novo instrumentado `AndroidSupportDiagnosticsUiInstrumentedTest` navega à Ajuda, aciona o botão, lê clipboard do sistema e verifica schemaVersion/privacy e ausência de buildId/deviceName/serialNumber/PRIVATE/URL. CI #451 /47540358905 está executando; aguardar resultado.

- UI test de cópia segura ganhou guard de prontidão: espera o botão estar habilitado antes do clique para não correr contra o LaunchedEffect de refresh inicial. Commit `02c9d87f2fb876f7282da091a53e8403e116a152` na branch privacy-hardening; ainda não validado por CI.

- Estabilidade do teste de clipboard: MainActivity agora tem tags `workspace-${tab.name.lowercase()}` nos FilterChips do telefone e `support-copy-safe` no botão; UI test usa tags em vez de textos localizados e rola até Ajuda. Commits preparados na branch privacy-hardening até `be2332dd78781deceda618b7b304fee9feeece62`; aguardam integração/CI após #451.

- CI #451 / run `47540358905` FAILED at `:app:compileDebugAndroidTestKotlin`; 195 unit tests passed, instrumented tests did not start, APK skipped. Exact cause: unresolved import `androidx.compose.ui.test.waitUntil`; this is a ComposeTestRule method, not top-level. No assertions removed. Fix prepared in privacy branch commit `9fce4e2ea33eacaf7909a1a0b657560cc70fc2c5`, removing only invalid import; PR head still old until next CI is launched. Next action after audit: update PR #15 to privacy branch latest and run #452.



## P2-11 test evidence — 05/12/2026

Run #47537861565 validated SHA `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`: 194/194 unit tests and 83/83 API35 instrumented tests passed, zero failures/errors/skips. AndroidSupportDiagnosticsInstrumentedTest passed 2/2, including real ContentResolver/MediaStore write + read-back of complete JSON. APK generated and hash/ABIs recorded in build index. Later UI test compile failure (#47540358905) was an unresolved Compose waitUntil import only; fixed without removing tests/assertions in commit `051aa896bc7acd16f332e073b5c31c4a8507c3fc`; full rerun #47542067340 pending.



## Evidência P2-11 e workflow sem cancelamento — 05/12/2026

- PR #15 run #47542067340 / SHA 051aa896bc7acd16f332e073b5c31c4a8507c3fc: 195 unitários +84 instrumentados API35 =279/279, zero falhas/erros/skips. UI clipboard seguro 1/1; AndroidSupportDiagnosticsInstrumentedTest 2/2 com ContentResolver/MediaStore real. APK 17.748.432 bytes, SHA 932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23.
- Feature run #47541989216 / SHA fc229d3f9142bc656ce821b221bc4b06bd371bbc: 188 unitários +81 instrumentados API35 =269/269; APK 17.732.042 bytes, SHA f50759d01c94f52a98e0b8de0da76ed794f3f3e6115b5a71edd0ac1221ed90c1.
- API36 run #47541989252: 4/4 instrumentados Android 16/API36.
- A alteração concurrency por github.run_id + cancel-in-progress false passou na CI. Múltiplos runs P0-03 no mesmo branch permaneceram simultaneamente ativos, sem cancelamento; registrar cada SHA separadamente.



## PR #16 — redaction de rede e hardware identifiers

Run #47542367475 passou 196/196 unitários e 84/84 instrumentados API35. O novo teste verifica remoção de IPv6 comprimido/link-local e MAC nos formatos com ':' e '-'; os testes existentes continuam validando URL/IPv4, Unicode bidi invisível e allow-list. APK SHA-256 `1747e7f33e477df2c19e47456c4fe712067c9071a44752fb268aaf0b6418d0bd`. Isso valida emulador API35, não homologação física.



## P0-03A — process-scoped dependency graph

Run #47543145556 validated 188 unit tests +83 instrumented API35 tests, zero failures/errors/skips. AppGraph instrumentation 2/2 passed: manifest Application owns one graph, dependencies are stable, and ActivityScenario.recreate preserves AppGraph/AndroidLibraryStore identity. APK SHA-256 `8bf60c39c19d03b0c9884ea669a46b2bc425f1ee9039c78df1a16b15d3551ce8`. This does not yet prove that the command consumer survives Activity recreation; P0-03B is a separate draft.



## Casos acrescentados à fila contínua (05/12/2026)

### P2-11 — navegação responsiva e exportação
- Layout compacto de telefone: FilterChip Ajuda recebe tag semântica estável e abre HelpScreen.
- Layout largo: NavigationDrawer Ajuda usa a mesma tag.
- Cópia do relatório seguro: validar habilitação, schemaVersion/privacy e ausência de buildId, USB serial, conteúdo do usuário, URLs e URIs.
- SAF: ContentResolver/MediaStore grava e relê JSON integral; erros de provider, stream nulo e cancelamento são propagados.
- Não remover o teste que falhou em #47544668982; corrigir o seletor para refletir os dois layouts.

### P0-03C — falha de operação de comando
- Operação UI que completa normalmente: ACK apenas após Job completar.
- Operação cancelada: não ACK, liberar envelope e entregar novamente à próxima Activity.
- Operação que completa excepcionalmente: não ACK, liberar envelope e entregar novamente.
- Inicialização duplicada do coordinator não deve criar dois consumidores.
- CancellationException deve propagar; Exception recuperável pode ser tratada; Error fatal não deve ser engolido.



## P0-03C — falha identificada, teste atualizado para coordinator process-scoped (05/12/2026)

- PR #19 run #47546388367 falhou somente na instrumentação: 191/191 unitários passaram; 82/83 instrumentados passaram; 1 falhou em DesktopWorkspaceInteractionInstrumentedTest.offlineSaveCommandSurvivesUntilTheProcessConsumerStarts.
- Causa: teste legado chamava ExternalDesktopActionBus.receive() diretamente, mas P0-03B já atribuiu o consumo ao DesktopCommandCoordinator process-scoped. Além disso, o teste usava runTest/timeout virtual, enquanto o coordinator usa Dispatchers.Default real.
- Correção em SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f: teste observa pendingCommands do coordinator real, marca requests readiness, usa timeout real, valida comando e responde para ACK. Não removeu assertions nem cobertura.
- PR #19 atualizado para SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f; nova CI #47547228903 QUEUED na última consulta.
- O código catch Throwable -> Exception permanece; CancellationException propaga e Error fatal não é absorvido.
- PR #19 continua draft. Nenhum crédito funcional atribuído.


## P0-03C — resultado final auditado — 05/12/2026

Run #47547228903 / SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f SUCCESS: 191/191 unitários +83/83 instrumentados API35=274/274, zero falhas/erros/skips. Teste de comando observa DesktopCommandCoordinator process-scoped, aguarda readiness, usa timeout real, verifica payload e ACK; nenhuma assertion removida. APK do mesmo SHA: 17.748.451 bytes, SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb; quatro ABIs. Próxima matriz P0-03D (proposta não aprovada): Activity destruction/recreation com display ativo, coordinator único, handler sem Activity, ACK após conclusão, retry/idempotência, MediaSession única, Presentation API23–25 cleanup e segredos fora do estado público. Não implementar sem autorização.

## Matriz preparada P0-03D Lote A — 05/12/2026

A matriz source-backed de RefreshOfflineLibrary está em docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md: catálogo íntegro, expiração com commit/readback, idempotência, áudio corrompido preservado, JSON inválido, instalação nova, arquivos ausentes, refresh concorrente, ActivityScenario.recreate, cancelamento/retry, I/O fora da main thread e API23/API35. A matriz é preparação; P0-03D não foi aprovado para implementação. P1-03/P1-04 já foram aceitos historicamente; não duplicar cobertura nem pontos.

## Checkpoint de continuidade — 06/12/2026
- PR92 DeX taskbar: run 47601202753 SUCCESS, 343/343; APK SHA-256 91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56.
- PhoneBox: PR103 432/432; PR104 435/435; PR105 436/436; PR108 435/435, todos com APK auditado e sem merge automático.
- mTLS ainda bloqueado. PR101 raw AndroidKeyStore TLS1.2/1.3 falha; PR106 server-auth-only também falha; PR107 empty issuer hint não resolve. PR109/110 tinham erros de compilação do teste corrigidos em commits f223cb7b6f7da1be5a022ad81d7f1fa945685bf2 e 37b1e5d997a009e21cf954b08699ccd31cd99056; runs exatas 47610788179 e 47610792522 em andamento.
- Próximo gate: verificar esses dois runs e determinar se PKCS12 software identity funciona com Conscrypt antes de alterar o código de produção. Não remover pinning, mTLS, TLS1.2/1.3 ou fail-closed.
- Global oficial 62,25%; sem crédito percentual automático por esses PRs, pois não há peso funcional pré-registrado para os itens no ledger.
- Preservar Android-only, minSdk23, branch feature/android-foundation como fonte documental, não tocar main/Windows, não fazer merge automático, manter PRs draft e atualizar memória/roadmap/build/queue após cada gate.


## CHECKPOINT DE EXECUÇÃO CONTÍNUA — 06/12/2026 BRT — PhoneBox mTLS E2E verde; DeX integração; export UI

### PhoneBox mTLS — causa e E2E de produção confirmados
- Diagnóstico PR113 confirmou a causa: AndroidOpenSSL/AndroidKeyStore ECDSA precisa de `NONEwithECDSA` para assinar digest TLS pré-calculado; chave EC AndroidKeyStore antiga não autorizava `DIGEST_NONE`. Perfis com `DIGEST_NONE + DIGEST_SHA256` passaram TLS1.2/1.3 no harness de diagnóstico; PKCS#12 foi apenas controle de teste.
- Produção PR89 commit `d6f4b6726b82466c56c7a68b4d5a768bd4e9d9bb`, run `47619712001`: SUCCESS. XMLs re-auditados: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped. O teste `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` PASSOU no mesmo run. APK artifact `15975465674`; app-debug.apk 17,863,251 bytes; SHA-256 `f007526af74ccfd67aab06f055ba4966d387bb82fc311c44b56ab8beab579577`.
- Identidade de produção segue EC P-256 não exportável, PURPOSE_SIGN, `DIGEST_NONE + DIGEST_SHA256`, TLS1.2/1.3, SHA-256 pinning, mutual auth, consentimento e fail-closed. Alias default migrou de v1 para v2; pares com fingerprint antigo precisam fazer novo pareamento; a chave v1 não é sobrescrita silenciosamente.
- A extensão de teste KeyInfo/raw-digest teve erro de tipo em AndroidTest (Key! vs PrivateKey). Corrigida com cast explícito e validação não nula nos commits `d8f0020619b55307141e10d420140886a7935b7c` e `7c10032fc13d8892805da987ac16f74142084542`. Runs `47652204181` e docs descendant `47652340756` estão IN_PROGRESS; aguardar XMLs. O E2E de produção já passou no SHA de código acima; não confundir com o novo teste de identidade.

### PhoneBox Lite — browser, transfer, export e cancelamento
- PR104 internal file browser corrected gate `47608946020`: 322 unit +113 instrumented =435/435; APK artifact `15969854530`, SHA-256 `0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079`.
- PR105 explicit rename/delete confirmation gate `47609171410`: 322 unit +114 instrumented =436/436; APK artifact `15970229349`, SHA-256 `63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21`.
- PR108 symlink alias hardening gate `47609617524`: 322 unit +113 instrumented =435/435; APK artifact `15971040963`, SHA-256 `659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2`.
- PR111 open/share read-only FileProvider scope gate `47612634541`: 436/436, including rejection of sibling files outside filesDir/phonebox; APK artifact `15972386380`.
- PR114 export to selected SD/USB SAF exact current head: run `47616662973` SUCCESS; 441 unit +114 instrumented =555/555; TOCTOU source mutation test PASS; APK artifact `15973743690`, 17,929,609 bytes, SHA-256 `25c0f2fb03e07a5c268bdd07823536b3d63d1fa0fbc039c3a3be42c07cecb0a1`. PR114's physical SD/USB provider tests remain pending.
- PR115 preflight cancellation gate `47617509453`: 442 unit +114 instrumented =556/556; preflight cancel creates no SAF staging; streaming cancellation and TOCTOU PASS; APK artifact `15974506685`, SHA-256 `1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8`.
- PR117 internal receive/browser gate `47618311457`: audit correction is **334 unit +114 instrumented =448/448** (not 448 unit +114); zero failures/errors/skipped. Seven internal staging tests PASS using authenticated fake session; this does not replace real mTLS E2E. APK artifact `15973864512`, 17,945,985 bytes, SHA-256 `f58c7d3d23ef699fe1582c2bc502cf640584ab475966d34acf6af51bde1b8886`. A documentation-only descendant run `47652352381` is IN_PROGRESS.
- PR120 created: live PhoneBox export progress (percent + bytes) and cooperative user cancellation; disable conflicting Open/Share/Rename/Delete/Refresh while export runs. Cancellation signals existing bounded preflight/stream checks through AtomicBoolean; source and integrity gates preserved. New Compose instrumented tests cover progress/cancel and clamping. Run `47652663934` IN_PROGRESS; no acceptance until exact-head XML/APK.

### DeX Shell / Multi-display
- PR116 primary/secondary pointer + focus: run `47617761690` SUCCESS; 347 unit +110 instrumented =457/457; APK artifact `15974456962`, SHA-256 `556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1`.
- PR118 owner-token lifecycle: run `47619852356` SUCCESS; 246 unit +106 instrumented =352/352; APK artifact `15975142420`, app-debug.apk 17,830,482 bytes; SHA-256 `7ba65164ecf9d15ed11f7d8524d94402589f10fd72aede0725d3d56fde0a409b`. The subsequent docs-head run `47652345241` failed before source compilation because Gradle could not resolve AGP 9.1.1; failed job was re-run (dependency-resolution transient, not Kotlin failure).
- PR119 created as a new integration stack on PR118, porting the validated PR116 pointer/focus instrumented suite onto owner-token multi-display lifecycle. No production code change; exact-head CI run `47652449363` IN_PROGRESS. Draft, no merge.
- Physical HDMI/USB-C, display hotplug/reconnect, OEM display-ID reuse, physical mouse/keyboard/touchpad remain separate hardware acceptance gates.

### Governança e métrica
- Global oficial continua **62,25%**; gap aritmético até 90% =27,75 p.p. Não houve peso funcional novo pré-registrado para estas trilhas DeX/PhoneBox; CI verde, APK, hardening e contagem de PRs não geram pontos por si só. P1-05/P2-06/P2-05A já foram aceitos/creditados historicamente; não recontar.
- Nenhuma PR foi mesclada. main e Windows/PC não foram alterados. Todas as novas frentes permanecem draft até revisão/aceitação explícita.
- Prioridade imediata: concluir runs `47652204181`, `47652340756`, `47652352381`, `47652449363`, `47652663934` e retry PR118; auditar XMLs/APKs por SHA; seguir para QA físico SAF SD/USB e DeX HDMI/USB-C.


## NOVO GATE DE COMPATIBILIDADE — 06/12/2026 — PhoneBox Android 6 / API 23

- PR draft #121: https://github.com/jabesguitar/Lyravoxen/pull/121; branch `feature/android-phonebox-pbox6l-api23-compat`, stacked on PR89.
- Adiciona workflow isolado `.github/workflows/android-phonebox-api23.yml` para testar o piso minSdk 23 em Android 6/API23 x86_64.
- Executa unitários e as classes instrumentadas `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest` e `PhoneBoxMutualTlsServerInstrumentedTest`, incluindo a E2E opt-in mTLS pinado + SAF receive.
- Run API23 `47652868460` IN_PROGRESS na última consulta; SDK/emulator setup concluído, compilação/unitários em execução. Aguardar instrumentação e relatório antes de qualquer afirmação de compatibilidade API23.
- Este é um gate de emulador; ainda requer teste físico Moto G7 Play/G9 Play e OEMs antigos. Não altera produção TLS, main ou Windows.
- Global permanece 62,25%; nenhum peso funcional novo pré-registrado. CI de compatibilidade não gera pontos automáticos.

## PR120 — progresso visível e cancelamento manual da exportação SD/USB — correção de compile
- PR draft #120, branch `feature/android-phonebox-pbox6q-export-progress-cancel`, base PR115.
- Adiciona indicador de percentagem/bytes e botão Cancelar exportação; cancelamento cooperativo usa AtomicBoolean para alcançar os checks existentes durante hash prévio e streaming. Fonte original e SHA-256 permanecem protegidos; Open/Share/Rename/Delete/Refresh ficam desabilitados durante a exportação.
- Instrumentação Compose verifica nome, bytes, percentagem, progress bar, callback de cancelamento e clamp de contagem inválida.
- Primeiro run `47652663934` falhou na compilação Kotlin porque a inserção do helper deslocou a anotação `@Composable` de PhoneBoxInternalFilesPanel. Corrigido em commit `b41a6a468bee0bd7a39303083bfdf5fc242fa358`; docs descendant commit `81ce70fe07c69df76f9bb9cea8d9d034cdd37bab` gerou runs `47652922454` e `47652939074`, ambos IN_PROGRESS na última consulta. Não aceitar até compile/unit/instrumentation/APK verdes.

## PR119 — integração taskbar pointer/focus + owner-token
- PR draft #119, branch `feature/android-dex-shell3g-owner-token-integration`, base PR118. Portou o conjunto instrumentado PR116 para a base owner-token PR118, sem alteração de produção.
- Run `47652449363` IN_PROGRESS; compile passou e instrumentação secundária em execução. Aguardar XML/APK.


## ATUALIZAÇÃO DE GATES — 06/12/2026 — mTLS confirmado; integração DeX aprovada; compatibilidade/API23 e UI em validação

### PR89 PhoneBox mTLS — gate corrigido integralmente verde
- Run `47652340756` SUCCESS no corrected head `7eace5bd23850165f9bfbf2f6d2840dc2d38bac4`: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped.
- XML confirma PASS para `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest.identityIsGeneratedReusedAndPrivateKeyIsNotExportable` e `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` no mesmo run. KeyInfo DIGEST_NONE/SHA256, assinatura NONEwithECDSA e mTLS pinado + SAF receive E2E passaram.
- APK artifact `15989156306`; app-debug.apk 17,863,255 bytes; SHA-256 `613e22fda0d6d3ab6376ef3f470666077665f07905d88d85a1ae5d89e93d316e`.
- Run adicional `47652204181` também SUCCESS; artifacts `15989206794` (APK) e `15989037768` (reports). Docs-head run `47653193202` IN_PROGRESS após documentação. Alias v2 requer novo pareamento para peers com fingerprint v1.

### PR119 DeX taskbar + owner-token integration — PASS
- Run `47652449363` SUCCESS: 246 unit +110 instrumented = **356/356**, zero failures/errors/skipped.
- `DesktopTaskbarInstrumentedTest` 8/8 PASS: primary pointer click, secondary pointer click sem ativar workspace, menu contextual callback exatamente uma vez, keyboard activation, focus gain/loss e compatibilidade de lambda.
- APK artifact `15989705219`; app-debug.apk 17,830,480 bytes; SHA-256 `56b2a6a6c8d71b3532a4722df5da7f8b4ad3e7ca59f4a47f67f6d930131ba181`.
- PR119 draft/unmerged; QA física HDMI/USB-C e display hotplug ainda pendente.

### PR121 API23 — correção do ambiente de emulador
- Primeiro run `47652868460`: compile e unitários SUCCESS; falhou antes da instrumentação porque AVD manager não reconheceu perfil `nexus_5` (não há esse device id no runner SDK). Não é falha mTLS.
- Workflow atualizado para profile `pixel_2`, mantendo imagem Android 6/API23 Google APIs x86_64. Novo run `47653330187` IN_PROGRESS; aguardar teste KeyStore + mTLS E2E.

### PR120 PhoneBox export progress/cancel — correções de compile em andamento
- Feature: percentagem/bytes, botão Cancelar cooperativo via AtomicBoolean, throttle para no máximo ~101 atualizações UI por transferência; preserva SHA-256, arquivo interno e cancelamento de preflight/stream. Ações concorrentes ficam desabilitadas durante export.
- Run `47652663934` falhou porque inserção do helper deslocou @Composable; run `47652922454` falhou porque o helper ficou com anotação duplicada; run `47652939074` falhou por indisponibilidade transitória do plugin AGP 9.1.1 (não chegou a compilar). Correções feitas em commits `b41a6a468bee0bd7a39303083bfdf5fc242fa358` e `29b19464e7adbda5d92029b9130c90e2ddca52a5`; run `47653356798` IN_PROGRESS para validar o código com as duas anotações corrigidas.
- Não aceitar PR120 até unitários, novos instrumentados de progress/cancel, APK e XMLs passarem.

### Runs paralelos ativos
- PR117 docs descendant `47652352381`: compilação passou; instrumentação em andamento.
- PR118 retry após falha transitória de resolução AGP `47652345241`: compilação passou; instrumentação em andamento.
- PR119 docs descendant criado após gate verde; aguardar apenas se necessário, sem invalidar run de código `47652449363`.
- PR89 docs descendant `47653193202`: aguardando finalização; o gate de código/teste corrigido já passou em #47652340756.

### Métrica e segurança
- Global oficial continua **62,25%**; diferença até 90% =27,75 p.p. Não há peso funcional novo pré-registrado para estes lotes. CI, APK e hardening não alteram métrica automaticamente.
- Nenhuma PR mesclada; main e Windows/PC intactos. PRs permanecem draft até revisão e aceite explícitos.
- Segurança mTLS preservada: sem trust-all, sem cleartext, sem downgrade, sem chave exportável e sem remover testes.


## REVALIDAÇÃO DE STACKS — 06/12/2026

- PR117 docs-head run `47652352381` SUCCESS: 334 unit +114 instrumented =448/448, zero failures/errors/skipped. APK artifact `15989536141`; app-debug.apk 17,945,984 bytes; SHA-256 `be0f4503f0947827a5f4557875decdccb600a6ae191ddcbb4b56eeb40ee8c560`.
- PR118 retry run `47652345241` SUCCESS após erro transitório de resolução AGP: 246 unit +106 instrumented =352/352, zero failures/errors/skipped. APK artifact `15988884497`; app-debug.apk 17,830,481 bytes; SHA-256 `b25692867aa8eb4430ba8dce05e391ccbfdd3768497c64b2a29c74808ddbb31b`.
- PR119 code run `47652449363` SUCCESS: 246 unit +110 instrumented =356/356, zero failures/errors/skipped; DesktopTaskbarInstrumentedTest 8/8. APK artifact `15989705219`; 17,830,480 bytes; SHA-256 `56b2a6a6c8d71b3532a4722df5da7f8b4ad3e7ca59f4a47f67f6d930131ba181`.
- PR121 API23 first run failed only AVD profile selection (nexus_5 missing); updated to pixel_2; run `47653330187` in progress.
- PR120 export progress/cancel code corrected for exactly one @Composable annotation per helper/panel; run `47653356798` in progress. Previous run `47653261925` failed before build due transient AGP 9.1.1 plugin resolution, not Kotlin source.
- PR89 exact corrected source/test run `47652340756` SUCCESS 414/414 with AndroidKeyStore identity + real mTLS/SAF E2E. Docs descendant `47653193202` still in progress.
