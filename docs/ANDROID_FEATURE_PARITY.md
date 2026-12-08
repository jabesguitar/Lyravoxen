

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


## Checkpoint 05/12/2026

- P1-05 local next-song queue: UI has manual enqueue/load/move/remove and semantic tags; the reordering callback was the outstanding instrumented behavior. #431 is running the corrected test. Do not claim parity until it passes.
- P2-06 library folders: folder metadata, filters and legacy compatibility are implemented; complete gate + APK still required for credit.
- P2-05A backup: JSON codec v1 and 5 unit tests passed in #430. SAF and AndroidLibraryStore integration remain pending.
- DeX-independent multi-display, device compatibility, audio continuity, Requests/offline and Guardian constraints remain as recorded in architecture/product vision docs.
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

# ATUALIZAÇÃO DE PARIDADE — 04/12/2026

## Desktop externo / app launcher
- #321 validou 103/103 testes no SHA `944998786c89668adc3f099ef5b26072743ebf4c`.
- Catálogo consulta MAIN/LAUNCHER e Manifest <queries> restrito; sem QUERY_ALL_PACKAGES.
- Drawer/busca/grade existem na Activity externa independente; Presentation fallback não oferece launcher de apps terceiros.
- Launch no secondary display depende de API >=26, FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e autorização do sistema (preflight API29+). Não implica freeform, minimizar/maximizar ou multitarefa universal.
- Pendente: teste dedicado para pacote removido após catálogo; abrir app de terceiros/retornar mantendo estado; áudio único MediaSession durante app switch físico.

## Perfil de desempenho automático
- Esqueleto enviado: um APK, tiers LITE/BALANCED/PREMIUM escolhidos via ActivityManager low-RAM/memory class e API.
- Pendente: policy com RAM física + testes de limites; integrar tiers à UI do DesktopWorkspace/MainActivity; lazy icon loading/paginação; reduzir efeitos/background apenas para trabalho não essencial; teste em hardware Lite e Premium.
- Não produzir APKs separados Lite/Pro; o mesmo pacote escolhe comportamento em runtime.

## Shell e sincronização
- Dock/Start/favoritos/relógio/status ainda sem paridade completa.
- Acessibilidade/teclado/mouse parcial; faltam foco, TalkBack, Tab/Enter, mouse hover e context menu.
- DesktopWorkspace externo é snapshot simplificado; MainPanel completo e fluxos Bíblia/Pedidos/Offline/Próxima/remoto ainda não migrados integralmente.
- ExternalDesktopSessionStore tem reducer para workspace/bloco, mas substituição total de snapshots pode sobrescrever campos mais recentes. DesktopRepository/DesktopUiState e patches por domínio permanecem P0.

---

## 04/12/2026 — P0-03: política inicial criada, aguardando CI

- Criados `ExternalDisplayLaunchPolicy.kt` e `ExternalDisplayLaunchPolicyTest.kt` nos SHAs `a41b6bf` e `1ebc16d`.
- A política preserva Presentation em API <26, quando a feature do sistema não existe, quando o preflight API29+ não é positivo e em recusas explícitas.
- API 26–28 permite tentativa protegida porque a API pública de preflight não está disponível nessa faixa.
- Build #285 / run 47249677675 estava em andamento. A política ainda não está ligada ao controller nem substitui Presentation; paridade e independência externa permanecem pendentes.

---

## 04/12/2026 — Build #283 aprovada: monitor de frames da Presentation validado

- Run #283 / 47247869781 / SHA a309404e7e50a7ae0d32d99c4c20390ece1ac295: SUCCESS.
- Relatórios XML inspecionados: 59 testes unitários + 24 instrumentados = **83/83**, zero falhas, zero erros, zero ignorados.
- O teste `ExternalDesktopControllerInstrumentedTest.presentationFollowsSecondaryDisplayAndHostLifecycle` passou (6,247 s), incluindo as novas assertions: monitor de frames inicia quando Presentation abre, snapshot é finalizado ao encerrar e tracker não permanece ativo após dismiss.
- APK artifact 15798450042, ZIP 16.695.179 bytes, APK interno 17.387.637 bytes, SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2.
- Relatórios artifact 15798560062, ZIP 108.200 bytes, digest e52aba91a66e88085d7097a0dc212c76c98a9118f90010225bb73a0e5799ae2a.
- Runs #281, #282 e #283 aprovadas nos seus SHAs individuais; #283 é a evidência direta do ciclo de vida do tracker externo. Artefatos expiram em 18/12/2026.
- D8/R8 emitiu avisos de Kotlin metadata; builds #281–#283 concluíram com SUCCESS. Mantida pendência P0-09 para teste comparativo de compatibilidade, não classificada como falha funcional.
- Próxima tarefa de código: iniciar a arquitetura Activity externa API26+ e Presentation fallback API23–25 conforme `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`. Não remover fallback atual.
- O monitor de frames da Presentation está CI-validado, mas isso não torna o DeX independente do lifecycle da MainActivity. Essa independência permanece pendente.

---

# ATUALIZAÇÃO DE STATUS — 04/12/2026

Este bloco é a fonte atual para corrigir estados antigos registrados mais abaixo. O restante do documento preserva a auditoria histórica e os requisitos originais; quando houver contradição de status, prevalecem os commits/CI mais recentes e este resumo.

## Evidência mais recente
- Build #280 / run 47246454914 / SHA 80b282c: SUCCESS.
- 59 testes unitários + 24 instrumentados = 83/83, zero falhas, erros ou ignorados.
- APK artifact 15793573924; reports artifact 15794737890; SHA-256 APK f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658.
- DataStore 1.2.1 e migração das sete preferências simples na MainActivity foram validados no #280. PIN/token permanecem nos cofres Android Keystore; minSdk23.
- Pedidos/offline já avançaram além dos estados antigos: existe OfflineRequestStore com download direto de áudio permitido, importação MP3/WAV pela SAF, TTL 7/14/30, limpeza automática e preservação da inbox em falhas. Ainda requer validação de jornadas reais e integração/associação com fila Media3.
- RemoteControlPinVault e RequestTokenVault foram implementados para proteção local por Keystore; não confundir proteção em repouso com transporte seguro. O cliente remoto ainda usa o contrato do servidor Windows e há pendência de HTTP/GET com PIN, que não será corrigida alterando Windows nesta branch.
- Presentation interativa com o MainPanel compartilhado existe e tem testes instrumentados em display overlay. Ainda fecha em Activity.ON_STOP; não é desktop independente do lifecycle do telefone.
- JankStats monitora janela do telefone; monitor específico da Presentation foi adicionado nos commits 7fa4354/89e920f/a309404. Runs #281/#282/#283 estavam em andamento na última consulta.
- Nenhum aparelho/cabo/dock/monitor foi homologado fisicamente.

## Classificação atual de paridade
- Implementado no código e validado em CI: várias partes de player/MediaSession, armazenamento offline, Pedidos, cofres Keystore, Presentation/lifecycle, DataStore, policies de layout/teclado e Guardian parcial. A validação vale apenas para os SHAs/runs respectivos.
- Parcial: letras/sincronização temporal, fila nativa, Bíblia offline completa, Pedidos/ACKs/Worker e servidor LAN, integração Holyrics direta, diagnóstico/logs.
- Pendente de portabilidade: importação WhatsApp, formulário HTML offline/QR, backup/restore, pastas/cues/timeline avançada, voz e reconhecimento local de música/letras.
- Pendente de homologação: DP Alt Mode/HDMI/DP/VGA, teclado/mouse físico, áudio longo, PD, hot-plug, sleep/wake, temperatura e desempenho em aparelhos de entrada.

Roteiro de conclusão com critérios P0–P3: [docs/ANDROID_COMPLETION_ROADMAP.md](ANDROID_COMPLETION_ROADMAP.md).

---

# Lyravoxen Android — Matriz de paridade com o projeto original

Data da revisão: 03/12/2026  
Fonte de referência: branch \`main\` do repositório \`jabesguitar/Lyravoxen\` (aplicativo Windows/WPF).  
Implementação Android: branch \`feature/android-foundation\`.  
Regra: preservar o Windows; portar comportamento e contratos para Android, não copiar arquivos WPF/XAML literalmente.

## Objetivo

A versão Android deve incorporar o conjunto de funções úteis do Lyravoxen original, adaptadas ao ciclo de vida, armazenamento, permissões, rede, mídia e interface do Android. Uma função só será considerada concluída quando houver implementação, teste apropriado e registro da validação. O conteúdo abaixo diferencia o que já existe do que ainda falta.

## Inventário de módulos do original (branch main)

| Módulo original | Responsabilidade observada no código | Situação Android |
|---|---|---|
| \`MainWindow.xaml(.cs)\` | Shell principal, abas e estado de operação | Interface Compose existente; paridade completa ainda pendente |
| \`MainWindow.Requests.cs\` | Lista Pedidos, polling de nuvem, importação WhatsApp, ações abrir/preparar/descartar | Primeira etapa Android implementada nesta branch; recursos adicionais pendentes |
| \`CloudRequestClient.cs\` | Ping, GET /pedidos?v=, parse de resposta e ACK | Cliente Android de ping/fetch implementado; ACK ainda não portado |
| \`CloudWorker.cs\` | Worker Cloudflare, endpoints /pedido, /enviar, /ping, /pedidos e /confirmar, fila KV e expiração | Android consome o Worker existente; gerador/deploy do Worker não é responsabilidade do APK |
| \`OfflineRequestForm.cs\` | Formulário HTML com fallback sem JavaScript, múltiplas músicas, WhatsApp e envio cloud | Formulário público já existe no Worker; geração local/exportação HTML Android pendente |
| \`SongRequestStore.cs\` | Validação de URL, deduplicação, parse #LYRA, mensagens e conversas WhatsApp | Parser #LYRA/texto simples e inbox persistente portados; importação integral de conversas pendente |
| \`WhatsAppSettings.cs\` | Número, grupo, convite, clipboard watch, URL/token cloud e polling | URL/token e sincronização cloud portados; grupo, convite e importação clipboard pendentes |
| \`RemoteControlServer.cs\` | HTTP local, PIN, API remota, endpoint /pedido, rate limit, QR, streaming de áudio | Cliente Android para API Windows existente; receptor Android atual só publica estado (/ e /state); servidor Android completo pendente |
| \`MainWindow.Remote.cs\` | Controle remoto, PIN, QR, áudio e comandos | Cliente Android já conversa com /api do Windows; ampliar cobertura de comandos pendente |
| \`MainWindow.RemoteQueue.cs\` | Fila, set-next, auto-advance, busca de letra e ações remotas | Android envia setnext/qadd ao Windows; fila/auto-advance nativos Android pendentes |
| \`MainWindow.RemoteLive.cs\` | Estado ao vivo e projeção remota | Base de controle Android existente; cobertura integral pendente |
| \`MainWindow.LinkLyrics.cs\`, \`NextLyrics.cs\`, \`TapSync.cs\` | Busca, revisão, sincronização manual e letras da próxima | UI Android de letras/próxima existe em nível inicial; portabilidade dos fluxos completos pendente |
| \`MainWindow.BibleKeys.cs\`, \`QuickBible.cs\` | Bíblia e comandos/atalhos | Bíblia Android com consulta/cache e controle remoto existente; paridade de atalhos/voz pendente |
| \`MainWindow.Voice.cs\` | Fluxos de voz | Não portado integralmente |
| \`MainWindow.Backup.cs\`, \`BackupService.cs\` | Backup e restauração da biblioteca/configurações/mídia/pedidos | Backup/restore Android pendente |
| \`AudioMonitorService.cs\`, \`LiveAudioTranscriptionService.cs\` | Captura WASAPI, transmissão PCM e transcrição local | Media3 para áudio local Android existe; captura/transcrição WASAPI é específica Windows e precisa de arquitetura Android própria |
| \`LibraryFolder.cs\`, \`LyricCue.cs\`, \`CueTimeline.cs\` | Biblioteca, metadados e sincronização de letras | AndroidLibraryStore salva música/letra local; pastas, cues e edição avançada pendentes |
| \`BibleReaderService.cs\`, \`BibleReferenceParser.cs\` | Consulta e interpretação bíblica | BibleRepository Android implementado em parte |
| \`LyricsPreviewService.cs\`, \`VagalumeLyricsService.cs\`, \`LyricsTextCleaner.cs\` | Prévia, fontes e limpeza de letras | Portar/adaptar fontes e cache é pendência |
| \`ProjectionWindow.xaml(.cs)\`, \`HolyricsClient.cs\` | Projeção e integração Holyrics | Android Presentation independente existe; integração direta Android/Holyrics pendente, mantendo controle Windows quando conectado |
| \`AppLog.cs\`, \`WhisperDiagnostics.cs\`, \`AndroidDisplayDiagnostics.kt\` | Diagnóstico e logs | Diagnóstico de display Android existe; centralização e exportação de logs pendente |

## Pedidos — comportamento já portado nesta etapa

Arquivos Android:
- \`android/app/src/main/java/com/lyravoxen/android/data/CloudRequests.kt\`
- \`android/app/src/main/java/com/lyravoxen/android/MainActivity.kt\`
- \`android/app/src/test/java/com/lyravoxen/android/data/CloudRequestsTest.kt\`

Implementação:
1. Nova aba \`Pedidos\` no shell Android e na área desktop externa.
2. Cliente HTTPS para o Worker original, usando \`/ping\` e \`/pedidos?v=\`.
3. Compatibilidade com o formato original de formulário \`#LYRA:\` Base64/JSON e texto simples com links e grupo.
4. Fila local persistente em SharedPreferences; pedidos já recebidos permanecem visíveis sem internet e após fechar/reabrir o app.
5. Deduplicação por ID da nuvem e URL, com janela local de 2 dias para URL repetida.
6. Polling automático a cada 20 segundos quando configurado.
7. Retentativa exponencial após falha: 20 s, 40 s, 80 s, 160 s, até 300 s.
8. Timeout de conexão de 6 s e leitura de 12 s; HTTP 401 e demais erros exibem estado de falha.
9. Ações na lista: abrir link, copiar link, descartar, preparar próxima no computador e adicionar à fila remota do computador.
10. Atalhos F6/Ctrl+6 para abrir Pedidos no desktop externo.

## Pedidos — pendências para paridade completa

- Importar conversas WhatsApp exportadas (.txt), com separação de remetente, mensagens e últimas 40 entradas.
- Importação manual de mensagem colada e detecção segura de conteúdo #LYRA.
- Configurações de número do operador, nome/link de grupo e texto de convite.
- Geração/exportação de formulário HTML offline com fallback sem JavaScript.
- QR code e exibição/cópia de links de rede local e cloud na interface Android.
- Servidor HTTP Android para receber pedidos diretamente pela LAN, com rate limit, validação, PIN quando aplicável e lifecycle robusto.
- ACK \`/confirmar\` e política explícita de retenção/expiração com o Worker.
- Testes de rede offline/online, timeout, 401, respostas inválidas, retomada, duplicidade e perda de conexão durante o polling.
- Armazenamento seguro do token usando Android Keystore; nesta primeira etapa o token fica no armazenamento privado de preferências do app, ainda sem criptografia adicional.
- A ação Preparar próxima nesta etapa utiliza o computador Windows conectado via PIN. O fluxo de reprodução/próxima totalmente nativo Android ainda precisa ser ligado ao player Android.

## Queda de conexão — política adotada

- A interface não limpa a fila local quando a rede cai.
- O marcador de versão da nuvem só avança após resposta válida; em falha, o marcador anterior é preservado para permitir nova busca.
- A sincronização não executa duas requisições simultâneas.
- O app informa desconexão e tenta novamente com backoff.
- Limite externo conhecido: o Worker original grava pedidos com TTL de 12 horas. Se o aparelho ficar desconectado por mais de 12 horas, um pedido ainda não sincronizado pode expirar no servidor. A fila local protege o que já foi baixado, não o que nunca chegou ao aparelho. Aumentar TTL exige atualizar e publicar o Worker; ainda não foi alterado.

## Próximos módulos na ordem de portabilidade

1. Finalizar homologação do desktop externo e o teste instrumentado de Presentation.
2. Fechar paridade de Pedidos (importação WhatsApp, formulário HTML, QR e servidor LAN).
3. Portar biblioteca com pastas, cues, metadados e backup/restore.
4. Portar fluxo de letras: fontes, busca, confirmação, LRC/SRT, sincronização manual e preview.
5. Completar player/próxima/fila local Android e recuperação após processo/áudio interrompido.
6. Bíblia: parser, busca, navegação, atalhos e operação offline/cache.
7. Integração Holyrics e comandos remotos, sem quebrar o contrato Windows atual.
8. Diagnósticos, logs exportáveis e testes de regressão.
9. Homologação física por SKU, adaptador, monitor, teclado, mouse e rede.

## Classificação das evidências

- **Implementado:** código presente na branch Android.
- **CI aprovado:** build e testes executados com sucesso.
- **Simulado:** validado em emulador/display overlay.
- **Físico:** validado no modelo real de aparelho, cabo, dock e monitor.
- **Pendente:** não declarar como entregue até fechar o teste correspondente.



## 03/12/2026 — Paridade original e aba Pedidos Android

- Auditoria da branch \`main\` identificou os módulos originais de pedidos: MainWindow.Requests, CloudRequestClient, CloudWorker, OfflineRequestForm, SongRequestStore, WhatsAppSettings e RemoteControlServer.
- A auditoria também listou os demais módulos de biblioteca, Bíblia, letras, player/fila, backup, áudio, voz, projeção/Holyrics e diagnóstico na matriz \`docs/ANDROID_FEATURE_PARITY.md\`.
- Implementado cliente Android para o Worker Cloudflare original, parser do payload #LYRA e texto simples, inbox persistente local, deduplicação por ID/URL, polling de 20 s e retentativa exponencial até 5 min.
- Criada a aba Pedidos com configuração do endpoint/token, teste de conexão, atualização manual, estado de sincronização, lista persistente e ações abrir/copiar/descartar/preparar próxima/adicionar à fila remota.
- Adicionados atalhos F6/Ctrl+6 para Pedidos na área desktop externa.
- A ação preparar próxima/fila usa o computador Windows conectado via PIN; reprodução e fila totalmente nativas Android permanecem pendentes.
- O Worker original tem TTL de 12 h; se o app ficar offline por mais tempo antes de baixar um pedido, o pedido pode expirar no serviço. Aumentar TTL requer publicar Worker atualizado.
- Token é armazenado em preferências privadas do app, ainda sem camada adicional Android Keystore; hardening pendente.
- Builds #150 (cliente e testes) e #151 (aba UI) em validação; não declarar aprovados antes de CI completo.


## Requisitos adicionais definidos pelo usuário — Pedidos e biblioteca offline

Estes itens são requisitos do usuário e não devem ser confundidos com funcionalidades que já estejam no código original atual:

- A aba Pedidos deve oferecer uma ação para baixar/salvar offline o conteúdo ou referência do pedido na biblioteca do aparelho para uso em eventos.
- A biblioteca offline deve permitir prazo configurável de 7, 14 ou 30 dias e apagar automaticamente itens vencidos.
- Se o link recebido não for um arquivo de áudio direto, deve existir fluxo para importar/associar um MP3/WAV local como alternativa.
- A fila de pedidos já baixada deve continuar acessível sem internet; ao voltar a rede, o app deve retomar a sincronização automaticamente.
- A implementação Android atual ainda não tem o botão de download offline ligado à biblioteca nem a expiração automática. Esses itens permanecem pendentes e serão integrados sem apagar o pedido antes de a cópia offline estar confirmada.


## 03/12/2026 — Build #158: correção definitiva do emulador CI

- A configuração anterior usava um input que não existe no reactivecircus/android-emulator-runner; o nome aceito é disable-linux-hw-accel.
- A ação detecta acesso a /dev/kvm. Se indisponível, seleciona -accel off; Android Emulator 37.3.10 exige ANDROID_I_WANT_MY_TCG=yes para aceitar TCG.
- Build #158 instala regra udev para KVM e, quando não acessível, define ANDROID_I_WANT_MY_TCG=yes no GITHUB_ENV. Usa disable-linux-hw-accel: auto e boot timeout 600 s.
- #154–#157 estavam em execução com a configuração anterior; #158 é a primeira execução com os nomes e fallback corretos.
- Não declarar homologação instrumentada até connectedDebugAndroidTest terminar.
- Referências: https://github.com/ReactiveCircus/android-emulator-runner; https://app.semanticdiff.com/gh/pytorch/executorch/commit/a73bcb5ada28292a72e29517aeb83bd0b2396296.


## 03/12/2026 — #158/#159 emulador

- #158: KVM/TCG setup e boot do Android Emulator 37.3.10 passaram; 36 testes unitários aprovados. Instrumentação não rodou porque a action executou cd android e gradle em shells separados, levando o Gradle à raiz sem settings.gradle.
- #159: configurado working-directory: android no reactivecircus/android-emulator-runner; script agora executa somente o comando connectedDebugAndroidTest.
- Resultado #159 pendente. Ainda não há homologação instrumentada de Presentation.


## Desktop Android — perfil lógico em três níveis (03/12/2026)

- `DesktopLayoutProfile` classifica superfícies por dp em `COMPACT`, `EXPANDED` e `LARGE`; fornece recomendações de largura para navegação, gutters e largura máxima do conteúdo em ultrawide.
- O perfil é puro Kotlin, não usa API nova nem consulta pixels físicos; mantém `minSdk 23` e compatibilidade da função `isCompact`.
- Métricas zero, inválidas, NaN ou infinitas são tratadas como compactas para evitar layout inválido em inicialização/transição.
- Esta etapa ainda é política testável; próxima implementação deve aplicar os valores ao shell compartilhado em `Presentation` e `MainActivity` e instrumentar mudanças de configuração/densidade.
- Não altera nem comprova saída física, DP Alt Mode ou DisplayLink.


## Auditoria de paridade Android/PC — 03/12/2026

### Capacidades Android locais confirmadas no código
- Biblioteca de letras: `AndroidLibraryStore` mantém canções/metadados no armazenamento privado local.
- Reprodução local: `LocalAudioService` usa Media3 `ExoPlayer` + `MediaSessionService`; a fila usa URIs persistentes concedidas via SAF (`AudioQueueStore`).
- Bíblia: `BibleRepository` tem cache local de livros/capítulos, mas a primeira consulta requer rede.
- Pedidos: `CloudRequestsClient` busca o Worker HTTPS e `CloudRequestStore` persiste/deduplica a inbox; o polling tem backoff e reconexão.
- Desktop externo: `Presentation` compartilha o `MainPanel` real com a UI do telefone; navegação Pedidos e `RequestsScreen` têm callbacks reais.

### Dependências ainda explícitas de PC / serviços externos
- `RemoteControlClient.command()` envia comandos `/api` protegidos por PIN ao servidor Windows. Play/pause ao vivo, encerrar/limpar telão, cues, preparar próxima e `qadd/setnext` remotos não são operações independentes do Android.
- Biblioteca de letras local guarda texto/metadados, mas não substitui ainda uma biblioteca robusta com pastas, busca local por conteúdos, backup/restore e expiração.
- Pedidos Android consomem nuvem e mantêm cópia local, mas não têm ainda download offline ligado à biblioteca, TTL configurável de 7/14/30 dias, importação de conversas WhatsApp, ACK completo, servidor LAN Android ou token protegido por Android Keystore.
- Fila Media3 é local para arquivos selecionados; a fila nativa ainda precisa de operações de adicionar/remover/reordenar/auto-advance e associação segura com pedidos.
- Bíblia usa API externa para primeira carga; cache offline existe, mas experiência offline precisa ser testada e enriquecida.
- Fontes de letras, busca e sincronização manual avançada permanecem parciais; não confundir `Presentation` local com integração Holyrics ou sync temporal completo.

### Direção de implementação
1. Não remover o controle remoto Windows; mantê-lo como integração opcional para quem já usa PC.
2. Fazer os controles locais Android usarem player/fila Media3 sempre que o recurso não exigir controle do Windows.
3. Portar queue/advance offline e fluxo de pedidos sem descartar item até cópia local confirmada.
4. Adicionar Android Keystore para token de administração e manter rede HTTPS.
5. Testar perda/retorno de rede, processo encerrado, reinicialização, armazenamento cheio/permissões SAF e cache da Bíblia.
6. Não iniciar esses módulos em paralelo até a validação #165 e a aplicação do perfil aos containers de desktop; registrar cada lote e teste.

### Limites de homologação
- CI #164 validou lifecycle da Presentation em display overlay virtual.
- Nenhum teste físico de cabo/dock/DP Alt Mode/DisplayLink, PD, áudio, mouse, teclado ou sleep/wake.
- Nenhuma API de desktop OEM é requisito; connected display Android 16 QPR3 é integração complementar, não pré-requisito.


### Integração visual do perfil adaptativo — 03/12/2026
- `Presentation` agora consome o tier COMPACT/EXPANDED/LARGE para determinar largura do rail, gutters/spacing e limite de largura do conteúdo, em vez de usar 215dp/12dp/1800dp fixos.
- O `MainPanel` compartilhado, os callbacks e a navegação existentes foram preservados; a mudança limita-se ao container externo.
- No perfil COMPACT, rail permanece oculto e chips horizontais continuam como navegação; em Expanded/Large o rail recebe largura responsiva (208/232dp).
- CI desta integração será identificado pelo novo commit; o #165 permanece separado e pendente na instrumentação conforme última consulta.


## Integração responsiva do shell externo — Build #166 (03/12/2026)
- Commit: 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39 (feat(android): apply adaptive profile to external desktop shell).
- MainActivity.kt no container Presentation agora consome DesktopLayoutProfile.tier, navigationRailWidthDp, contentGutterDp e maxContentWidthDp.
- Substituídos valores fixos do shell externo (rail 215dp, padding/gutter 12dp e max width 1800dp) por dimensões responsivas; modo compacto mantém chips horizontais e Expanded/Large mantêm rail.
- MainPanel, estado, callbacks, navegação e funções Pedidos/player preservados; sem alteração Windows/PC, minSdk, dependências ou serviços remotos.
- Build #166 run 47145048035 está em execução; checkout passou, setup Android SDK em andamento na última consulta. Sem conclusão ou artefatos.
- Build #165 run 47143785154 continua in_progress em connectedDebugAndroidTest, sem conclusão final ou artefatos. Não marcar homologação instrumentada como aprovada.


## Auditoria aprofundada da aba Pedidos — 03/12/2026
- CloudRequestStore atualmente persiste inbox pendente e IDs/URLs vistos em SharedPreferences; SongRequest não possui metadados de arquivo local, validade ou status de download.
- RequestsScreen oferece sincronizar/abrir/preparar/adicionar fila/copiar/remover; não existe ação de download offline nem TTL configurável.
- prepareRequestAsNext remove o pedido da inbox quando o comando remoto retorna sucesso. Para a futura função offline, preservar regra segura: não remover/arquivar pedido até confirmar a cópia local ou confirmação de preparo conforme opção do usuário; evitar perda de pedido em queda de rede.
- AndroidLibraryStore guarda metadados de música/lyrics e URIs, mas não é armazenamento de bytes de download nem gerenciador de expiração.
- Próxima implementação proposta: novo OfflineRequestStore separado, usando SAF/ContentResolver para bytes e URI persistida, metadados receivedAt/savedAt/expiresAt/sourceUrl/status, opções TTL 7/14/30 dias, limpeza apenas de cópias expiradas, mantendo a inbox original independente. Download somente para URLs diretas permitidas e arquivo verificado; YouTube deve permanecer como link/preparação online, não fingir que baixou áudio.
- Antes de codificar, desenhar tratamento de duplicidade, permissões SAF revogadas, falta de espaço, rede interrompida e rollback sem remover o pedido original.

---

## Pedidos — biblioteca offline Android (implementada no código, aguardando CI/hardware)
- [Parcial, aguardando validação] cópia local real de arquivos de áudio diretos HTTP/HTTPS; sem baixar YouTube/streaming.
- [Parcial, aguardando validação] importação MP3/WAV/áudio existente pela SAF, copiada ao diretório app-private.
- [Implementada no código] TTL selecionável 7/14/30 dias, padrão 14, datas expiresAt, limpeza de cópias vencidas; periodicidade de cleanup ainda pendente.
- [Implementada no código] pedido inbox original preservado durante download/importação e em falhas; descarte da inbox é ação separada.
- [Implementada no código] validação do host, HTTPS, redirecionamento, MIME, tamanho máximo 100 MiB e magic bytes de áudio, SHA-256 e publicação de temporário só após sucesso.
- [Pendente] validação CI do HEAD final, transferência real, armazenamento cheio/interrompido, reboot e teste em telefone.
- [Pendente] UI separada de biblioteca para reproduzir, visualizar vencimento e excluir cópias.
- [Pendente] integrar cópias ao Media3 queue sem autoplay e sem perder associação do pedido.


### Correção de compilação da UI #173
- Builds #169/#170/#171 falharam com `Unresolved reference savedOffline` em MainActivity.kt, linha 1241/1242.
- Corrigido em `8a1cc936dcd742d74cc4f65a7f30b25562993b47`: lookup movido para escopo de cada item da LazyColumn.
- Run #173 `47150284691` em andamento na última consulta. A biblioteca offline continua aguardando CI verde e testes em aparelho.


### Evidência de teste offline — #167/#168
- #167 aprovou 38 testes unitários + 1 instrumentado.
- #168 aprovou 42 testes unitários (42/42 XML, inclui 4 OfflineRequestPolicyTest) + 1 instrumentado.
- A UI integrada ainda depende de validação por #173: #169–#171 falharam no escopo da variável `savedOffline`.


## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

- Activity independente API26+ implementada em código na branch Android; Presentation continua fallback para API23–25 e recusas OEM.
- Estado externo compartilhado via StateFlow; Activity se conecta à MediaSession existente por MediaController, sem criar player paralelo.
- Atalhos, seção Pedidos, seleção de blocos e comandos de áudio foram conectados ao snapshot/bridge.
- A UI independente atual usa DesktopWorkspace baseado em snapshot. A migração integral do MainPanel e dos fluxos avançados ainda não foi concluída.
- CI #300 compilou Kotlin com sucesso; instrumentação ainda em execução na última consulta. CI #301 e #302 pendentes. Não marcar como homologado.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

- Activity independente API26+ e Presentation fallback passaram no teste instrumentado do #305.
- Estado externo compartilhado via StateFlow; Activity conecta MediaController à LocalAudioService existente, sem player paralelo.
- Fechamento manual, taskAffinity exclusiva, hot-plug, frame monitor e fallback por timeout adicionados.
- Teste multi-display aceita ambos os caminhos e #305 concluiu 91/91.
- DesktopWorkspace ainda é versão baseada em snapshot; migração integral do MainPanel e todos os fluxos avançados segue pendente.
- Sem homologação em aparelho físico. #308 valida Kotlin 2.4 e Emulator retry; instrumentação pendente.


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

- Activity externa inicial validada em #308 com 91/91 testes; Presentation fallback, StateFlow, MediaController compartilhado, fechamento manual, taskAffinity, hot-plug e frame monitoring.
- Kotlin 2.4.0 alinhado: zero avisos D8 metadata.
- A UI externa continua DesktopWorkspace snapshot simplificado. Pedidos e Biblioteca Offline ainda não têm paridade interativa completa; MainPanel avançado precisa ser extraído.
- Nenhum aparelho/monitor físico homologado.

## 04/12/2026 — Status do contrato tipado

- Build #310 validou os tipos iniciais `SelectWorkspace` e `StepLyricsBlock` e o canal buffered.
- Paridade funcional ainda não implementada para ações externas de Bíblia, Pedidos, Offline Library e controle remoto. Não contar presença de tela/snapshot como paridade de ações.
- Ação futura só pode ser marcada implementada quando tem consumidor independente do MainActivity, operação real/repository, erro/estado refletido e testes.


## Atualização 04/12/2026 — estado externo

Comando tipado de workspace/bloco agora é aplicado ao snapshot process-scoped via reducer e observado por StateFlow; MainActivity não depende mais do Channel para receber comandos externos. Isto cobre apenas navegação e bloco de letra. Paridade completa de Bíblia, Pedidos, Offline, Próxima e controles remotos entre celular/monitor segue pendente. Ver arquitetura/research 04/12.


## Estado confirmado por #316 — 04/12/2026

A seleção de workspace e avanço de bloco via reducer + StateFlow estão compilados e passaram nos 71 testes unitários e 24 instrumentados de display secundário. Ainda não declarar paridade completa de Bíblia, Pedidos, Offline, Próxima, biblioteca e controles remotos: os campos já existem no snapshot, mas fluxo de dados e ações entre Activities ainda não foram migrados integralmente.


## Validação #317

A navegação de workspace/bloco por reducer atômico + StateFlow passou 74 unitários e 24 instrumentados. A integridade de índice em deltas extremos e concorrência está coberta. Paridade completa dos domínios Bíblia, Pedidos, Offline, Próxima e remoto ainda pendente.


## 04/12/2026 — Paridade Desktop / apps de terceiros

#320 introduz catálogo de Activities com intent MAIN/LAUNCHER, busca/grade no DesktopWorkspace e tentativa de launch no display externo com ActivityOptions, condicionada a API 26+, feature de Activities em displays secundários e preflight Android API29+. Isso não implementa taskbar de processos abertos, freeform, minimizar/maximizar ou janelas livres por conta própria. Esses recursos dependem de Android/OEM; em API23–25 permanece Presentation. Paridade completa de shell, app switcher e multitarefa nativa segue pendente e só pode ser marcada após CI e teste físico.


## Status de paridade do app drawer — #321 pendente
Código do catálogo, busca/grade e tentativa de launch em display externo está presente; compile passou em #321, mas instrumentação ainda não terminou. Não marcar paridade de multitarefa/freeform: isso depende do Android/OEM e de homologação física.


## Android Desktop — visual/product quality gate (04/12/2026)
The user rejected the previous basic, Windows-remote-like UI and requires a real, premium Android desktop workspace. The initial shell is a foundation only. Acceptance now requires restrained elegant desktop canvas, coherent vector iconography, no duplicate navigation, functional Start search, compact dock/taskbar, real clock/connection state, adaptive display sizing, keyboard/mouse/focus and accessibility, plus performance on LITE hardware. See docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md. Keep parity status partial until all gates and CI are verified.

## Adaptive DeX-inspired external desktop — partial
DisplayManager listener and automatic openIfAvailable path exist for eligible external displays while host Activity is started. Full user-requested plug-and-open flow is not yet accepted: hardware profile must use physical RAM and thermal signals, window-size class must be separate from performance tier, background Activity launch rules must be respected, and actual monitor/adapter/device validation remains pending. See docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md.


## Desktop adaptativo — estado 04/12/2026
Implementada policy pura que converte sinais de RAM física/pressão/thermal em orçamento LITE/BALANCED/PREMIUM e limites de recursos; tamanho/geometria do display continua independente. Lote A está submetido a CI #331 e não deve ser chamado concluído antes do sucesso integral. #327 passou 106/106 em emulador API35; sem homologação física. Atualizações térmicas em runtime e conexão do budget aos consumidores ainda pendentes. Áudio, projeção, letras e controles críticos devem manter prioridade.


## Método de execução em lotes
Funcionalidades de desktop e compatibilidade devem avançar em lotes coerentes de arquitetura, implementação, testes e documentação. Evitar fragmentação e microentregas; manter um commit por lote e CI como gate. Não reduzir a qualidade nem misturar Android com Windows/Desktop PC.

## Estado térmico e adaptativo
Já existem AndroidPowerMonitor, DevicePowerRepository e ThermalGuardHysteresis compartilhados por leases process-scoped. A próxima integração deve alimentar um budget de recursos unificado para MainActivity e ExternalDesktopActivity. Ainda não foi comprovado que o tier de desempenho altera a renderização real.


## 04/12/2026 — Regra de meta mínima por conversa e CI #358

- Regra do usuário: piso de busca/planejamento **+5 pontos percentuais reais por conversa**; meta de execução **+7 a +10 p.p.**, continuando além se houver trabalho seguro/coeso. +2–4 não é meta aceitável. Não fabricar números: bloqueios externos devem ser demonstrados e registrados.
- O fechamento de cada conversa deve consolidar requisitos, autoria/aprovação das ideias, tecnologias, decisões, commits, testes, CI/artifacts/hashes, falhas/soluções, percentuais, concluído, pendências e próximo lote; atualizar os registros GitHub e deixar comando completo de retomada.
- Progresso global continua 42% (P0 57%, P1 45%, P2 23%, P3 0%; pesos 40/35/15/10). Documentação e correção de build não contam como progresso funcional.
- CI #357 falhou por falta de versão do Compose UI test no runtime AndroidTest. 109 unitários e compilação de produção passaram; instrumentação não iniciou. Fix 19b852f90ca2da2f1d0c67160cdb70020811147c: Compose BOM adicionado ao escopo AndroidTest.
- CI #358 / run 47373890280 valida o fix; última consulta: compilação Kotlin/Compose e KVM passaram; instrumentação estava em execução, APK pendente. Aguardar resultado antes de outro commit Android.


## 04/12/2026 — Estado atual Start / input / P1

- Start search: **implementado em código, aguardando CI #362**. Filtra módulos por nome/label e apps por label/package; aciona seleção/launch; inclui empty/loading state; catálogo solicitado ao abrir Start. Teste instrumentado de seção e app adicionado. Não marcar completo até CI verde.
- Rail keyboard focus: `focusable` explícito em código; teste RequestFocus + Enter permanece ativo. #359 falhou no import; #361 falhou antes de testes por Start search; #362 é o primeiro gate a validar o conjunto.
- Mouse: secondary-click/context menu já tem teste instrumentado anterior; hover já implementado. Scroll em listas usa componentes lazy Compose; verificar scroll de mouse/trackpad em teste de integração.
- Pedidos/ACK e Offline: repositórios e operações reais existem no MainActivity, mas a Activity externa ainda não oferece paridade interativa completa. Próxima integração deve reutilizar os fluxos e o ACK exato, sem duplicar MediaSession/ExoPlayer.
- LITE/BALANCED/PREMIUM: política, perfil, Memory Guardian e LRU já existem; avaliar recriação do cache quando maxConcurrentVisualTasks/tier muda em runtime.
- Sem homologação física HDMI/USB-C/DP Alt Mode/DeX/OEM.


## 04/12/2026 — Auditoria de paridade após CI #365

- Start search e o layout externo existem em código, mas não marcar como paridade concluída até testes instrumentados específicos passarem.
- Pedidos/Offline no shell externo mostram dados do snapshot e emitem comandos tipados. A execução reutiliza funções existentes da MainActivity; ainda não está provado que sobreviva a MainActivity STOPPED/recriada.
- O teste #365 encontrou ausência de SaveRequestOffline na lista capturada pelo callback de UI. Há teste adicional de buffer/barramento em commit `5d1cddba6a040897fabd3b1423fdb08d6302e7ff`; precisa validar integração end-to-end na CI subsequente.
- Foco por teclado permanece pendente até comprovar RequestFocus + Enter após correção no rail.
- Cache de ícones tem LRU, limites por tier, lazy loading e cancelamento no lifecycle; adaptação dinâmica e comportamento com pressure precisam gate positivo.
- Nenhum aparelho, cabo, monitor, OEM ou DeX foi homologado fisicamente nesta etapa.


## 04/12/2026 — Gate de foco e ações Requests/Offline (#368/#369)

- #368 impediu validar o foco porque a compilação falhou por falta do import `androidx.compose.foundation.focusable`.
- Commit #369 corrigiu o import e dividiu ações em duas linhas, com espaço explícito para “Salvar offline”.
- A integração UI -> ActionBus -> operações da MainActivity ainda não foi aprovada end-to-end. Preservar pedido/inbox até o ACK necessário; não considerar a reorganização visual como conclusão funcional.
- CI #369 em andamento, sem resultados de instrumentação ou APK até o checkpoint.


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

## Auditoria de consumidores e cancelamento — 04/12/2026

- `MainActivity.syncCloudRequests()` executa `requestStore.merge(batch)`, `setCloudVersion()` e `all()` dentro do ramo `onSuccess` do `Result.fold`; exceções do armazenamento local podem escapar do callback e encerrar a coroutine sem mensagem consistente. Tratar falha local de persistência separadamente da falha de rede e nunca avançar `cloud_version` se merge não for persistido.
- `removeRequest()` envolve apenas `requestStore.remove()` no `runCatching`; o `requestStore.all()` executado dentro de `onSuccess` também pode lançar fora desse `runCatching`. A atualização da UI deve ser transacional/segura e refletir apenas persistência confirmada.
- `ExternalDesktopActionBus` usa `Channel.UNLIMITED` process-scoped. O buffer retém comandos ainda não recebidos enquanto o collector não existe, mas depois de o collector receber e iniciar handlers com `rememberCoroutineScope().launch`, uma STOPPED/recriação pode cancelar o trabalho sem re-enfileirar o comando. O lote P1 deve cobrir o intervalo receive→ACK/resultado, com envelope de comando e conclusão idempotente/retry ou mecanismo equivalente, sem duplicar efeitos.
- Não confundir fila em memória com persistência durável: processo morto pode perder comandos; documentar a garantia pretendida e usar armazenamento durável somente se o requisito de sobrevivência a process death for aceito no escopo. A exigência atual explicitamente cobre Activity STOPPED/recriada; testar esse cenário separadamente.
- CI #376 segue `in_progress` na última consulta, run `47393404902`, SHA de código `e445bdf7030b3fd4d205955060bdccca0e0c1129`. Compilação e setup do emulador passaram; etapa 9 instrumentada continua ativa; APK ainda pendente; logs/artifacts não disponíveis enquanto ativa. Não enviar commit Android até fechar.
- Nenhum progresso funcional é creditado por esta auditoria. Global oficial 42,00%, ganho aceito 0,00 p.p.; meta obrigatória +5,00 p.p. continua não cumprida nesta conversa.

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
Paridade: DesktopRepository é código presente, não ainda funcionalmente aceito nesta revisão; não marcar a paridade de estado como concluída antes de #397 e APK/hash.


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
Paridade: cache adaptativo por perfil aprovado. Estado compartilhado ainda sem teste instrumentado de dois observadores no SHA validado; commit a9902019 adiciona a prova e navegação por teclado/ponteiro, aguardando CI.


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


## Checkpoint 04/12/2026 — Remote Control externo e lifecycle
- Remote Control externo / DEX-030 validado em #411: 139 unitários + 60 instrumentados = 199/199; APK do mesmo SHA gerado e hash conferido. Funcionalidade aceita; não confundir com a linha P1-08 Metadados da tabela principal.
- Desktop externo: #416 ainda falhou em um teste de lifecycle por comparar a sessão ativa (display ID 3) com o primeiro display enumerado (ID 2). #417 corrige o teste para seguir o ID efetivamente selecionado pelo controller. Até #417 concluir, lifecycle do display externo permanece sob validação; sem homologação física.
- P1-03 (cues locais/antecipação) e P1-04 (restauração de fila) pré-registrados, ainda sem crédito funcional ou validação CI.


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.


## 05/12/2026 — P1-03/P1-04 preparados; aceitação pendente

- P1-03: UI de marcação temporal, cues por estrofe, antecipação 0–3 s, persistência e atualização de display externo preparados no commit 3259778. Pendências de hardening identificadas: sincronizar posição quando pausado/seek e resetar para bloco inicial no rewind anterior ao primeiro cue. Não marcar como concluído.
- P1-04: add/remove/reorder, anterior/próxima, repeat, auto-advance e restore policy preparados. Não marcar como concluído até CI integral e APK do mesmo SHA.
- Lifecycle de monitor: lease por display ID impede Activity antiga de desativar monitor de sessão nova; teste adicional preparado.


## Atualização de validação — 05/12/2026 — #432
Fila local Próxima: implementação existe (enqueue/load/move/remove e persistência), mas o teste integrado falhou na visibilidade do botão mover devido à rolagem aninhada; status = implementação parcial, validação bloqueada. Não declarar paridade concluída. Pastas/playlists continuam sem crédito. Desktop externo multi-display: teste de lifecycle passou em #432; isso valida o cenário de emulador, não compatibilidade universal com hardware físico.


## Regra de execução adicionada — lotes duplos — 05/12/2026

Agrupar a evolução em lotes duplos sempre que seguro: duas tarefas relacionadas, implementação e validação independentes, registro explícito do estado de cada uma. Não contabilizar planejamento ou commit sem testes como progresso concluído. Não enviar código enquanto CI da branch estiver ativa (`cancel-in-progress: true`); aproveitar a espera para auditoria somente leitura. As duas tarefas podem ser registradas como um lote, mas nunca devem ser marcadas como aprovadas sem evidência.


## Atualização de validação — CI #434 / correção #435 — 05/12/2026

CI #434 run 47522225981: 165/165 unitários passaram; 64/65 instrumentados passaram; falha única em `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`, botão `prepared-next-move-down-0` não exibido. Total 229/230 pass. Relatório artifact ID `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. APK oficial não gerado/publicado. Correção #435 commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48`: teste agora chama `performScrollTo()` e `assertIsDisplayed()` na lista interna para revelar a lista dentro do scroll externo antes de rolar seus itens; assertions de ações preservadas. CI #435 run `47522971285` estava em execução; verificar resultado. Não marcar fila como validada até todos os testes e APK passarem. Progresso oficial 58,25%; crédito histórico +4,50 p.p.; faltam +0,50 p.p. reais para meta mínima +5,00.


## P2-06 — bloqueio de edição sem duplicação — 05/12/2026

Antes de creditar pastas/coleções, corrigir identidade de edição: `saveSong()` hoje deriva ID do videoId ou cria `local-${System.currentTimeMillis()}`; ao carregar uma música sem URL e salvá-la após editar a pasta, pode criar duplicata. Guardar ID da música carregada (`editingSavedSongId`), reutilizar ao salvar, e limpar apenas ao iniciar explicitamente uma música nova. Adicionar instrumentado que carrega música sem URL, altera pasta, salva, reabre store e confirma mesmo ID, um único registro e pasta atualizada; também cobrir música com URL. Política/filtros de pastas existentes não devem ser refeitos. P2-06 permanece sem crédito até esse critério e CI/APK verdes.


## Gate #435 — P1-05 validado; P2-06 ainda bloqueado — 05/12/2026

CI #435 run `47522971285` SUCCESS no SHA `8fb263225ab13ddbdd81bfe591d6b79596be2a48`. Testes: 165 unitários + 65 instrumentados = **230/230 PASS**, zero falhas/erros/ignorados. APK artifact ID `15934850109`; APK 17.699.274 bytes, SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`. Reports artifact ID `15934895099`; SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.

P1-05 fila local passa gate de UI e persistência: enfileirar, carregar, mover, remover, manter metadados manuais e ordem. Crédito aceito +1,50 p.p.; progresso global 59,75%; ganho nesta conversa +6,00 p.p., mínimo de +5,00 cumprido. P2-06 não creditar ainda: edição de música local sem URL pode criar novo ID e duplicar. Corrigir estado `editingSavedSongId`, botão Nova música e testes de edição com e sem URL. P2-05A backup permanece pendente: integração segura store/SAF. Endurecimento futuro também para leitura permissiva de `PreparedNextSongStore`.



## Fechamento CI #443 — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab SUCCESS: 177 unitários + 76 instrumentados = 253/253, zero failures/errors/skipped.
- APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. APK artifact 15938154594; reports 15938955224.
- P2-05A +1,50 p.p. aprovado; P2-06 +1,00 p.p. aprovado. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para a meta mínima.
- P1-03/P1-04/P1-05 são históricos já creditados (#421/#435), não recontar.
- P2-05B continua proposta não aprovada, +2,50 p.p. propostos, 0,00 creditado. Só iniciar implementação após confirmação do usuário. Objetivo: ZIP portátil com manifesto, bytes de áudio, hash SHA-256, deduplicação, SAF, staging/rollback, validação zip-slip e remapeamento de URIs para armazenamento privado.
- Próximo comando: pedir confirmação para P2-05B; se autorizado, executar em dois lotes, sem APIs pagas/root/Shizuku, preservando Media3/MediaSession única, validar testes completos e APK do mesmo SHA.

 
## Regra de continuidade — 07/12/2026
Toda mudança funcional Windows deve ser auditada para paridade funcional no Android DeX. Não é cópia visual/WPF; adaptar ao shell Android DeX, controles touch/keyboard/mouse, ciclo de vida e limites Android. Nenhuma alteração Windows é autorizada por este registro. O mapeamento detalhado fica em docs/WINDOWS_TO_DEX_PARITY_MATRIX.md. MyA é um identificador citado pelo usuário, ainda sem correspondência literal encontrada no código; manter pendente.

## Checkpoint PhoneBox — PBOX-6S/T/U
PR #139 HEAD cf5a181c83debec0c24f675393f914c14d4f4966; CI #908 em instrumentação após compile/unit success. PBOX-6S inclui grants SAF, metadata IO, cleanup interno com proteção symlink e preservação de SAF. PBOX-6T branch feature/android-phonebox-pbox6t-transfer-recovery-verification HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a adiciona política testável de grant e regressões de abort. PBOX-6U branch feature/android-phonebox-pbox6u-send-cache-lifecycle HEAD 565c2535a04e58b8a8024de12a87183cc21615f1 adiciona testes de limpeza de cópia privada do envio. Nenhum destes lotes novos conta no progresso até CI integral verde.

 
## Continuidade adicional — PRs #139–#141 / CI #908–#910 — 07/12/2026

- PR #139 PBOX-6S, HEAD cf5a181c83debec0c24f675393f914c14d4f4966, CI #908 run 47851549518: compile/unit SUCCESS; instrumentação secondary-display em andamento na última consulta; APK pendente.
- PR #140 PBOX-6T, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a, CI #909 run 47853146906: em execução.
- PR #141 PBOX-6U, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1, CI #910 run 47853194870: queued na última consulta.
- O workflow android-build.yml usa concurrency group independente por ref e run ID, com cancel-in-progress=false; os três gates podem ser acompanhados em paralelo, sem cancelar o run anterior.
- Todos os PRs permanecem open/draft/not merged. A sequência é #139 → #140 → #141; documentação fica empilhada após PBOX-6U.
- Branch documental feature/android-continuity-pbox6s-20261207 foi atualizada com commit 52638dfd88d07bcf5b1026a7259a70afb222779c, incluindo roadmap, implementation log, functional test plan e matriz Windows→DeX.
- Progresso global funcional segue 62,25%, meta 75,00%, gap 12,75 p.p. Sem crédito antecipado; DeX sem percentual aprovado.

 
## Atualização de continuidade — 07/12/2026

- PBOX-6S PR #139 / CI #908 SUCCESS: 359 unit +125 instrumented =484/484, APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
- PBOX-6T PR #140 / CI #909: instrumentação secondary-display em andamento após compile/unit success.
- PBOX-6U PR #141 / CI #910: tentativa inicial falhou antes do compile por plugin com.android.application:9.1.1 não resolvido; retry somente do job falho, attempt 2 em andamento.
- PBOX-6V branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508 adiciona teste instrumentado de limpeza no startup/refresh do painel, preservando arquivos finais e hidden não relacionados; ainda sem PR/CI.
- Progresso global permanece 62,25%, alvo 75%, gap 12,75 p.p.; não atribuir crédito até pesos e gates oficiais.

 
## Estado atualizado — PR #143 / CI #911 — 07/12/2026

PR #143 PBOX-6V: branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation, HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508; CI #911 run 47854729249 queued. Novo teste instrumentado abre PhoneBoxTransferPanel e confirma limpeza de .partial na primeira atualização, preservando arquivos finais e ocultos não relacionados.
CI #909 (PBOX-6T) está em instrumentação após compile/unit SUCCESS. CI #910 (PBOX-6U) attempt 2 está em instrumentação após compile SUCCESS; attempt 1 foi falha ambiental de resolução do plugin 9.1.1 antes do compile.
PBOX-6S / CI #908 é o gate verde: 484/484, APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
Todos os PRs continuam draft/sem merge. Progresso global segue 62,25%; meta 75%; gap 12,75 p.p.

 
## PBOX-6T gate fechado — CI #909 — 07/12/2026

PR #140 PBOX-6T / HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a: SUCCESS. Auditoria independente 366 unit +125 instrumented =491/491, zero failures/errors/skips. APK artifact 16075089684, 18.027.911 bytes, SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
PR #141 PBOX-6U / CI #910 attempt 2: compile/unit SUCCESS, instrumentação secondary-display IN_PROGRESS.
PR #143 PBOX-6V / CI #911: compile/unit SUCCESS, instrumentação secondary-display IN_PROGRESS.

 
## PBOX-6U — validação final — 07/12/2026

PR #141 / CI #910 attempt 2 SUCCESS. Auditoria independente: 369 unitários +125 instrumentados =494/494 PASS. APK artifact 16076260990, 18.027.910 bytes, SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464. Reports artifact 16076600455.
PR #143 / CI #912 está em compile após correção de import assertFalse no commit 2a20848989044890ad9fc975fc4bf3928199e5a5. #911 anterior falhou no compile dos testes Android por import ausente; não foi falha de lógica.

 
## PBOX-6W — lease de staging ativo — 07/12/2026

PR #144 / branch feature/android-phonebox-pbox6w-active-staging-leases, HEAD 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5. CI #913 run 47857030547 está no setup do emulador Android; compile e testes pendentes.
Foi identificado e tratado risco de corrida entre refresh de uma segunda instância do painel e sessão de recebimento ainda ativa. Novo PhoneBoxInternalStagingLeaseRegistry serializa create/register, promotion/release, delete/release e sweep; o catálogo não apaga staging com lease ativo. Teste unitário cobre duas instâncias de catálogo.
PBOX-6V PR #143 / CI #912: compile/unit SUCCESS, instrumentação secundária em andamento. #910 PBOX-6U SUCCESS 494/494.

 
## PBOX-6V validado / PBOX-6W pendente — 07/12/2026

PR #143 / CI #912 SUCCESS: 369 unit +126 instrumented =495/495, zero failures/errors/skips. APK artifact 16077466350, 18.027.909 bytes, SHA-256 9f7ee88b6c6e8750227d86cc9384a1f8a073708f310e86707fffb860076db783.
PR #144 / CI #913 compile/unit SUCCESS; instrumentação secondary-display em andamento. PBOX-6W inclui PhoneBoxInternalStagingLeaseRegistry, lock compartilhado para criação/registro/promoção/exclusão/sweep e teste de proteção contra limpeza por outra instância.


---

## RETOMADA AUTOMATICA — CHECKPOINT ANDROID DeX / IA — 08/12/2026

### REGRA PERMANENTE DE RETOMADA
A partir desta atualização, em TODA retomada do projeto o usuário enviará SOMENTE a última compilação/execução do GitHub Actions (título, link, run ID ou trecho de resultado). Não exigir comando textual adicional, nome do repositório, branch, preferências ou repetição do histórico.

Ao receber a última compilação:
1. Identificar run ID/número, PR, branch, HEAD SHA, conclusão, workflow, artefatos e data.
2. Consultar GitHub diretamente; conferir o HEAD atual do PR/branch e distinguir o SHA realmente validado do HEAD atual. Um run antigo não valida alterações posteriores.
3. Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, roadmap, build index, implementation log, feature parity, functional test plan, progress metric e execution queue. Atualizar o contexto a partir dos arquivos e do GitHub.
4. Retomar do ponto mais recente sem reiniciar, descartar implementação aprovada ou repetir gates já verdes no mesmo SHA.
5. Classificar falhas em código/teste, infraestrutura/runner, dependência e ambiente. Abrir logs/relatórios, corrigir a causa comprovada e preservar assertions; nunca declarar sucesso baseado em outro SHA.
6. Executar lotes em sequência e em paralelo quando forem independentes; não enviar commit para a mesma branch/head enquanto seu CI estiver validando. Nunca cancelar, sobrescrever ou invalidar CI em curso.
7. Atualizar os registros cronológicos e o estado compacto do projeto após checkpoints relevantes. Sempre mostrar progresso, itens validados, pendências e próxima ação.
Esta regra substitui comandos antigos que pediam um comando de retomada separado.

### ÚLTIMOS RUNS RECEBIDOS E CONFERIDOS DIRETAMENTE
| CI | Run ID | PR | Lote / branch | SHA validado | Resultado |
|---|---:|---:|---|---|---|
| #965 | 48107742687 | #158 | AI-14 / feature/android-ctc-quality-gate-ai14 | 5d4e4e1ce76a6e00bddf20d5d7b1cc8e8d67320f | SUCCESS |
| #964 | 48107478265 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #963 | 48107441041 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #962 | 48107417461 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #961 | 48107038893 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #960 | 48106639783 | #156 | AI-12 / feature/android-ai-model-installer-ai12 | 99942c6aa07140bd9ca60ceb557212b2c1ceabcb | FAILURE |

Importante: AI-12 #955 (run 48105934182) foi SUCCESS, mas no SHA antigo 7a2498083f53292365b28353a415f596a5755bd0. Não valida o HEAD atual 99942c6...; #958 e #960 falharam no HEAD atual.

### SITUAÇÃO DOS LOTES
- AI-05 / PR #148: #961 e #962 SUCCESS no SHA c4fe36d.... A correção mantém a regra CTC de blank obrigatório entre rótulos repetidos; o fixture do teste de memória foi ajustado, sem remover a regra algorítmica.
- AI-09 / PR #153: #963 e #964 SUCCESS no SHA 7d5208b.... Código integra busca local por YouTube ID validado, comportamento Offline/Hybrid/Online, gate de fingerprint/revision e fallback de metadados da próxima música. Confirmar PR HEAD atual e auditar XML/APK/hash antes de aceite do lote completo.
- AI-14 / PR #158: #965 SUCCESS no SHA 5d4e4e1.... Quality gate CTC calibrável; mede log-probability média/pior, razão de tokens fracos e cobertura não-wildcard; rejeita spans malformados, sobrepostos ou fora dos limites. Resultado positivo significa ACCEPTED_FOR_HUMAN_REVIEW, não aprovação automática, gravação automática de timestamps ou dispensa da revisão humana. Sem thresholds ligados a corpus real, o gate não pode aceitar produção.
- AI-12 / PR #156: HEAD conhecido 99942c6...; #960 FAILURE e #958 FAILURE. Obter logs e corrigir causa real; #955 verde é SHA antigo.
- AI-13 / PR #157: estado registrado anteriormente como HEAD 1ad49c7... e #959 FAILURE. Verificar novo HEAD/run antes de mexer, e validar o contrato exato de vocabulário/tokenizer.
- AI-11 / PR #155: correção de inicialização de constantes no HEAD cf7e89b...; #951 SUCCESS no SHA 19fe2e... foi registrado no histórico. Consultar o HEAD mais recente e confirmar identidade do SHA validado.
- AI-10 / PR #154: #947 SUCCESS no SHA 312a3f3...; confirmar artifact/hash na auditoria do PR se necessário.
- AI-08 / PR #152: #945 SUCCESS no SHA ab05cec...; cache atômico local, chaveado por vídeo/modo/fingerprint/revisão/engine.
- AI-07 / PR #150/#151: #944 e #941 SUCCESS em SHAs anteriores; validar HEAD atual e política Online antes de aceitar.
- AI-06 / PR #149: #940 SUCCESS, 539/539 (413 unitários +126 instrumentados); APK 18.093.444 bytes, SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533.
- AI-02 / PR #146: #924 SUCCESS, 512/512 (386 unitários +126 instrumentados); APK 18.060.682 bytes, SHA-256 a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189.
- AI-01 / SYNC-J23 PR #145: #914 SUCCESS, 505/505 (379 unitários +126 instrumentados); APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Comparação diagnóstica de ocorrências/camadas; não comprova precisão de sincronização acústica.
- AI-03 / PR #147: consultar status terminal do HEAD atual; não aceitar run de SHA antigo como validação do atual.

### PROGRESSO — NÃO INVENTAR
- Último percentual global funcional oficial encontrado nos registros: 62,25%, com meta anterior de checkpoint em 75,00%. Este é o último valor histórico oficialmente documentado, não um recálculo atualizado depois dos lotes AI-01–AI-14.
- Os cinco CIs verdes desta mensagem validam código/testes nos SHAs indicados, mas não provam sozinhos engine acústica integrada, modelo/pesos PT-BR aprovados, precisão em canto real, validação física ou experiência DeX completa.
- DeX continua sem percentual oficial auditável enquanto a matriz de 100 pontos não tiver pesos/aceite definidos. Não atribuir 90%, 95% ou progresso com base em contagem de PRs, commits ou workflows.
- Na próxima retomada, recalcular pelos pesos/checklists aprovados com evidência. Requisito sem peso ou critério auditável deve ficar marcado como não pontuado até sua formalização.
- Meta de trabalho definida pelo usuário: lotes contínuos, preferencialmente 2+ independentes por ciclo, buscando +5,00 p.p. por conversa (ideal +7–10 p.p.) quando houver entrega funcional mensurável. Isso é meta, não crédito garantido.

### PRÓXIMAS AÇÕES
1. AI-12: abrir logs de #960 (e #958), encontrar a causa, corrigir em branch adequada e executar gate completo no novo HEAD: compile, unit, AndroidTest, XML, APK e SHA-256.
2. AI-13: consultar status atual/erro de #959 e HEAD; corrigir apenas a causa observada e validar novo SHA.
3. AI-09: registrar #963/#964 verdes, inspecionar PR #153 e confirmar a integração das dependências; não repetir CIs verdes.
4. AI-14: registrar #965 verde e manter a exigência de calibração real + revisão humana.
5. Reconciliar a pilha AI-07→AI-14 para integração final de produto; manter ASR/transcrição, CTC forced alignment e revisão humana como etapas distintas. Ainda não há pesos de produção aprovados.
6. Em seguida: avaliação acústica com cantores/vozes não vistas, modelo/tokenizer com licença e SHA aprovados, instalação em aparelhos reais e regressão DeX/HDMI/USB-C/áudio/display/temperatura.
7. Continuar a linha PhoneBox/PBOX já validada sem retrabalho: preservar originais SAF, integridade, consentimento, AndroidKeyStore, mTLS e limpeza segura de staging.

### REGRAS DE CONTINUIDADE E ESCOPO
- Projeto: Lyravoxen Android / DeX. Não misturar ArteMica, quizzes ou outros projetos.
- GitHub é fonte da verdade. Manter PRs em draft e sem merge salvo autorização expressa. Não alterar main.
- Esta linha é Android-only: não modificar Windows/PC. Consultar o Windows como referência de paridade quando necessário, sem alterar suas branches.
- Preservar o shell Android DeX/DesktopWorkspace novo; não substituir pelo layout WPF/Windows antigo.
- minSdk 23; compatibilidade com aparelhos antigos e CPU; versão leve; sem root/Shizuku obrigatório, APIs pagas ou serviços pagos.
- Não descartar implementação validada nem repetir gate verde no mesmo SHA. Mudanças funcionais devem atualizar Ajuda/testes e documentos pertinentes.
- PhoneBox: nunca apagar arquivo SAF/original do usuário; manter mTLS AndroidKeyStore TLS 1.2/1.3, pin SHA-256, pares previamente confirmados e consentimento explícito.
- Não tratar likelihood CTC como probabilidade calibrada; revisão humana permanece obrigatória.
- Sugestões são propostas até confirmação expressa do usuário.

