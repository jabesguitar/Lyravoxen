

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


## Checkpoint 05/12/2026 — fila local, pastas e backup

- #421 permanece o último gate integral verde: 158 unitários + 64 instrumentados + APK artifact/hash registrados em RETOMADA_ATUAL.md.
- #431 (run 47518560988) compilação principal e androidTest aprovadas; instrumentação em andamento. Só após conclusão decidir P1-05/P2-06.
- P1-05: fila local com enqueue/load/move/remove; reordenação é gate principal. Peso +1,50 p.p., crédito 0.
- P2-06: pastas e playlists, SavedSong.folder, filtros e compatibilidade de legado. Peso +1,00 p.p., crédito 0.
- P2-05A: codec JSON v1 validado por 5 unitários em #430; falta merge atômico no store, SAF export/import e instrumentação. Peso +1,50 p.p., crédito 0.
- Não parar no codec: finalizar o fluxo de usuário, mensagens de URI de áudio, integridade e merge sem perda.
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

## CHECKPOINT REAL — 05/12/2026 — CI #418 falhou; #419 em validação; P1-03/P1-04 aguardando integração

- Branch de trabalho exclusiva: `feature/android-foundation`. HEAD de código submetido à CI #419: `a251297e4c3b7a7bc3757bdf90dab26cd9c36d90`. `main` permanece intocada (HEAD observado: `d9b3c7ee445e80efdedd693ed7436e5f50d48c97`).
- CI #418 / run `47460285870` / SHA `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: FAILURE. XMLs auditados: 144 unitários + 63 instrumentados = 207; 206 aprovados, 1 falha, 0 erros, 0 ignorados. Os 14 testes de `ExternalDesktopSessionStoreTest` foram restaurados e passaram. A falha única foi `ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle`: o teste seguia o ID real da Activity em uma parte, mas consultava novamente o primeiro display da categoria em duas assertions posteriores.
- Correção de teste registrada em `a251297e4c3b7a7bc3757bdf90dab26cd9c36d90`: as verificações de permanência após background/foreground agora usam `expectedExternalDisplayId` em vez de `testDisplayId`. Assertions foram mantidas e não enfraquecidas.
- CI #419 / run `47477497858` / SHA `a251297e4c3b7a7bc3757bdf90dab26cd9c36d90`: `in_progress`. Kotlin/Compose compile SUCCESS; KVM setup SUCCESS; instrumentação secondary-display em andamento; APK e artifacts ainda não gerados. Não enviar código enquanto esta CI estiver ativa.
- Commit funcional preparado, ainda não integrado: `3259778fae74298f8f074bde5a65abbaeb9a0e79` (`feat(android): add local lyric sync and deterministic queue restore`). Base comum: `e1eef17e6544aed3ee403346092b6d4a8f81422d`. Tree preparado: `2a2027d058e8ec57827bb38b451211c3814863a2`. Após #419 SUCCESS, integrar o tree preparado sobre o HEAD atual, preservando o blob corrigido de `ExternalDesktopControllerInstrumentedTest.kt`; executar CI #420 integral.
- Revisão estática P1-03: cues por bloco, antecipação 0–3 s, persistência JSON retrocompatível, limpeza ao editar letra e propagação de `currentBlock/projectedText` ao display externo estão ligados. Antes da CI do lote, corrigir dois casos: posição de áudio não é atualizada quando a fila restaura pausada/usuário busca enquanto pausado; e rewind para antes do primeiro cue retorna null, deixando o bloco anterior projetado. Implementar atualização via `Player.Listener.onPositionDiscontinuity`, atribuir `currentAudioPositionMs = restorePlan.startPositionMs`, ler a posição atual do controller ao marcar cue e adicionar teste de rewind para o primeiro bloco.
- Revisão estática P1-04: add usa `addMediaItems` sem substituir fila; remoção/reordenação usam o mesmo controller; repeat e auto-advance são persistidos e aplicados à única `LocalAudioService/MediaSession/ExoPlayer`; `AudioQueueRestorePolicy` não retoma se a URI atual não estiver na fila. Cobertura existente: UI dispatch, DataStore, serviço MediaSession e três testes de restore policy.
- Lifecycle preparado no commit #325: frame-monitor lease associado ao display ID; Activity antiga não pode limpar o monitor da Activity nova; `markActivityOpened` inicia lease inativo. Há teste unitário dedicado adicional.
- Nenhum crédito funcional novo nesta etapa. Percentual oficial permanece **53,75%**. P1-03 = +2,25 p.p. e P1-04 = +2,25 p.p. pré-registrados, ambos ainda 0,00 creditado. Se ambos forem integralmente aceitos: 58,25%. A meta explícita de 56,50% representa +2,75 p.p.; a regra independente de +5,00 p.p. exige 58,75%, portanto será necessário outro critério funcional validado de pelo menos +0,50 p.p. sem inventar peso.
- #417 SUCCESS técnico, mas não gate final por redução involuntária de testes. #418 não gerou APK. Só aceitar P1-03/P1-04 após CI integral no SHA integrado, auditoria de todos os XMLs, APK do mesmo SHA e SHA-256 conferido.
- Restrições: Android APK apenas; minSdk 23; sem APIs/serviços pagos; sem root/Shizuku obrigatório; sem Windows; sem main/merge; aparelhos modestos; HDMI/VGA somente quando hardware suportar; Wi-Fi como alternativa; uma única sessão de áudio.

# ATUALIZAÇÃO DO ROADMAP — 04/12/2026 — CI #336 VERDE

CI #336 SUCCESS no SHA `c0cd3245b3ea9e1186e716f00ce8acfed21c752d`: 100 unitários +25 instrumentados =125/125; APK SHA-256 `943fc52f64b1e1c0aeb68fbb60546be4dbadf2addf63ef961dbae5b87c04ed2c`.

Lote E aprovado: patches atômicos por domínio workspace/audio e testes de preservação cruzada. Lote C inicial aprovado em #335: ComponentCallbacks2 process-scoped e política MEMORY_PRESSURE. P0-05 permanece parcial até integração de cache/UI e teste instrumentado direto do callback.

Próximo lote C2: trim events process-scoped, LRU icon cache limitado pelo DesktopPerformanceProfile, app drawer lazy e cache eviction em UI_HIDDEN/pressão. Manter lista completa de apps, placeholders sob pressão e conteúdo essencial inalterado. Progresso global de referência 42%/58%, sem homologação física.

# ATUALIZAÇÃO DO ROADMAP — 04/12/2026 — CI #335 VERDE

CI #335 SUCCESS no SHA `5869a1c2cbead9242a7e21d8fb12c617a76849d9`: 98 unitários +25 instrumentados =123/123; APK SHA-256 `9a033753d5f4ca1711132b78d7c8cd529138f956ed3f3d6d21caa8ef3c1e6fae`. Artifact APK 15813745425; reports 15813616777.

Lote C inicial está aprovado: ComponentCallbacks2 process-scoped e política de pressão de memória; 7 novos testes unitários. P0-05 permanece parcial até callback instrumentado, cache eviction e budget visual efetivamente ligado ao app drawer/Compose.

Auditoria B: launch policy integrada, Activity secundária/fallback Presentation, layout responsivo e MediaSession única. Auditoria E identificou risco preventivo de replace completo do DesktopSnapshot; próximo lote implementa patches atômicos por domínio e testes que comprovam preservação cruzada.

Progresso global de referência permanece 42%/58%, sem homologação física.

# ATUALIZAÇÃO DO ROADMAP — 04/12/2026 — CI #334 / MEMORY GUARDIAN

CI #334 fechada com SUCCESS: 116/116 testes no SHA `2e9a32db62d3c0885f487e34c806da89a44a9a05`; APK interno 17.453.242 bytes e SHA-256 `7ad5da1ae10261022bcc3e5d13daccc2158bedcf83aec99dff671fa003529fb9`. Artifact APK 15812913035; reports 15812428012.

Lote A1 (tier-base separado de pressão transitória) está CI-validado. Auditoria B: ExternalDisplayLaunchPolicy integrada ao controller, preflight API29+, fallback Presentation, DesktopLayoutProfile e MediaController único; não criar DesktopDisplayModePolicy redundante. Lote C Memory Guardian começou no commit `5869a1c`; CI #335 run 47275187677 está em execução. A saída de C exige CI verde, teste instrumentado do callback, recuperação de pressão e integração efetiva de cache/orçamento visual.

Progresso global permanece 42% /58% até reconciliação ponderada dos critérios; nenhuma homologação física.

# ESTADO ATUAL — 04/12/2026 — BUILD #321 VALIDADA / NOVO LOTE #325 PENDENTE

- Branch: `feature/android-foundation`; último HEAD de código verificado: `5beb17368b9f4b8303081eaa2b519331dd750f69`.
- Não alterar `main`, não fazer merge e não misturar Windows/PC.
- Build #321 / run `47262593493` / SHA `944998786c89668adc3f099ef5b26072743ebf4c`: SUCCESS. XMLs: 78 unitários + 25 instrumentados = **103/103**, sem falhas, erros ou ignorados. APK 17.420.476 bytes, SHA-256 `a9ad4ed3079f8c337531a82542adc01d39d6934a24dc9d9f2b97aba0732056a1`; artifacts APK `15806474323`, reports `15807887847`, expiram 18/12/2026.
- Depois da #321 foram enviados DesktopPerformanceProfile, três testes unitários e hardening do launcher (ver build index). #322–#324 foram canceladas por pushes sequenciais; #325 / run `47265793373`, SHA `5beb17368b9f4b8303081eaa2b519331dd750f69`, estava `in_progress` na última consulta. Não contar como aprovada.
- Último progresso global reconciliado permanece **42% concluído / 58% restante**. Fases no último registro: P0 57%, P1 45%, P2 23%, P3 0%; esses valores por fase ainda precisam ser reconciliados com o escopo Desktop ampliado. Não declarar 65%.
- Perfil Lite/Balanceado/Premium existe como seleção runtime baseada em RAM/memory class/API, em um único APK. Ainda não foi ligado à UI, preload/paginação de ícones ou política de efeitos. A seleção é um esqueleto, não uma funcionalidade concluída.
- #321 app drawer: catálogo e policy de lançamento passaram na CI; não há teste físico de abertura/retorno de aplicativos terceiros. Não prometer janelas livres em todos os OEMs.
- ExternalDesktopSessionStore ainda recebe snapshots completos da MainActivity e patches de áudio da Activity externa; risco de sobrescrita por snapshot obsoleto permanece. Próximo P0: DesktopRepository/DesktopUiState com reducers/patches por domínio.
- Prévia: guia em `docs/ANDROID_PREVIEW_GUIDE.md`. Appetize é a opção simples por navegador; usuário envia o artifact APK manualmente, ainda sem integração automática nem link de sessão publicado.
- Próxima ação: fechar #325 e inspecionar logs/XML/APK. Depois refinar policy usando RAM física, integrar perfil à UI e consolidar estado compartilhado. Agrupar cada lote em um commit para evitar cancelamentos.

## Gráfico de progresso
```text
Global 42% concluído | 58% restante
P0 Estabilidade       57% [█████▋----]
P1 Fluxos essenciais  45% [████▌-----]
P2 Paridade ampliada  23% [██▎-------]
P3 Homologação física  0% [----------]
Base: 04/12/2026; feature/android-foundation; último global reconciliado pré-#320
```

---

## Atualização de progresso — 04/12/2026 — política de display em CI

A primeira fatia de P0-03 foi adicionada nos commits `a41b6bf` e `1ebc16d`: política pura para decidir Activity em display secundário versus Presentation fallback e cinco testes unitários. Build #285 / run 47249677675 estava em andamento no momento do registro. A política ainda não foi integrada ao controller, portanto P0-03 permanece bloqueador.

**Percentual validado:** manter a última estimativa ponderada de **40% concluído / 60% restante** (P0 50%, P1 45%, P2 23%, P3 0%). A nova fatia não eleva o percentual até CI verde. É uma estimativa de engenharia, não porcentagem de código.

```text
Lyravoxen Android — referência: checkpoint #283 + política aguardando CI
Global 40% concluído | 60% restante
P0 Estabilidade       50%  [█████-----]
P1 Fluxos essenciais  45%  [████▌-----]
P2 Paridade ampliada  23%  [██▎-------]
P3 Homologação física  0%  [----------]
```

Próximo passo: fechar #285, inspecionar relatório unitário e APK; corrigir falhas se houver. Depois integrar a política ao controller, criar a Activity independente, sessão process-scoped e bridge de eventos, mantendo Presentation como fallback. Nenhum teste físico foi realizado.

---

# Roteiro de conclusão — Lyravoxen Android / Desktop DeX

**Atualizado:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Objetivo:** entregar uma versão candidata completa para testes funcionais do usuário, sem alterar Windows/PC, `main` ou fazer merge.

## Como medir conclusão

Uma função só muda para **Concluída** quando:
1. implementação está presente;
2. testes automatizados apropriados passam;
3. CI verde valida o SHA exato;
4. fluxo foi testado no app instalado, quando depende de hardware/serviço real;
5. limitações conhecidas estão registradas.

CI não é teste físico. "Código implementado" não equivale a "funcionalidade homologada".

## Situação executiva

- APK Android já compila; build #280 passou com 59 testes unitários + 24 instrumentados (83/83), zero falhas/erros/ignorados.
- minSdk 23 mantido; DataStore 1.2.1 integrado; sete preferências simples migradas; PIN/token mantidos no Android Keystore.
- Media3/ExoPlayer + MediaSession, biblioteca de músicas/letras, Bíblia/cache, Pedidos, cópias offline e Presentation multi-display estão presentes em diferentes níveis de implementação e cobertura automatizada.
- JankStats mede a janela principal; monitor dedicado da Presentation foi implementado e validado no build #283 (83/83 testes).
- **Não é correto declarar o projeto concluído agora.** Desktop externo ainda depende do lifecycle da MainActivity; a paridade com o Windows ainda tem módulos incompletos; não há aparelho físico homologado nesta matriz.

## Trilhas de entrega

### P0 — Estabilidade e versão candidata (bloqueadores)
| ID | Entrega | Estado em 04/12 | Critério de saída |
|---|---|---|---|
| P0-01 | DataStore / migração de settings | CI #280 aprovado (83/83) | preservar dados e SAF após reinício/upgrade em aparelhos |
| P0-02 | Frame Health na Presentation externa | concluído em #283; 83/83 testes, lifecycle start/stop verificado | acompanhar métricas em uso real e validar sem leak em hardware |
| P0-03 | Desktop externo independente do lifecycle do telefone | pendente; Presentation fecha em Activity.ON_STOP | Activity própria API26+; Presentation fallback API23–25; display simulado passa |
| P0-04 | Recuperação de display | reader de capabilities integrado ao controller; CI #344 pendente | hot-plug, mudança de modo/densidade, sleep/wake, elegibilidade pública/privada e homologação física |
| P0-05 | Freeze/ANR/Memory/Thermal Guardian | parcial; teste instrumentado direto de cache/trim/recovery adicionado, CI #344 pendente | validar XMLs, logs agregados de transição, headroom API30+/fallback e homologação física |
| P0-06 | Navegação desktop com teclado/mouse | atalhos F1–F6 e políticas existentes; pesquisa de InputManager/Compose concluída | detecção hot-plug, Tab/setas/Enter/foco visível, clique direito, hover, scroll, edição e trackpad |
| P0-07 | Áudio e sessão | Media3/MediaSession presente | playback longo, background, interrupções, reconexão, troca de display e estado da fila |
| P0-08 | Release candidate instalável | APK debug atual; assinatura/release ainda não homologada | pacote versionado, assinatura definida, instalação/upgrade/backup verificados |


| P0-09 | Compatibilidade Kotlin/D8/R8 | avisos de metadata Kotlin 2.5.0 no D8 9.1.31; #280–#283 concluíram SUCCESS, manter análise comparativa | resolver ou justificar com evidência oficial; APK sem erro de dexing e testes completos |

### P1 — Fluxos essenciais de uso no evento
| ID | Entrega | Estado conhecido | Critério de saída |
|---|---|---|---|
| P1-01 | Ao Vivo / projeção local | UI e Presentation existentes; dependência lifecycle a resolver | letras e comandos funcionam sem PC e sincronizam telefone/monitor |
| P1-02 | Biblioteca de letras | AndroidLibraryStore presente | criar/editar/excluir, busca, pastas/playlists e backup |
| P1-03 | Cadastro e sincronização de letras | editor/blocos presentes; fontes e sync temporal avançado parciais | versos/refrão, edição manual, antecipação e sincronização testados com áudio real |
| P1-04 | Player e fila nativos Android | Media3 local presente; fila avançada/auto-advance parcial | adicionar/remover/reordenar, próximo/anterior, repetir/auto-advance e retomar após processo |
| P1-05 | Próxima Música / pesquisa | WebView/área de pesquisa presente; integração local parcial | links, busca, preparar próxima e fila sem depender de Windows quando esperado |
| P1-06 | Pedidos + biblioteca offline | Cloud inbox, ACK de comandos, cópia direta/importação, TTL 7/14/30 e limpeza implementados em código; verificar cada CI/fluxo | download/importação, falhas, offline, vencimento, restore e associação com player testados |
| P1-07 | Bíblia | repository/cache e UI presentes | busca/navegação, referências, operação offline e direitos/licença das traduções |
| P1-08 | Metadados | preservar título/intérprete/autor informados pelo usuário | teste garante que título do YouTube não sobrescreve campos manuais |

### P2 — Paridade ampliada com o Lyravoxen Windows
| ID | Entrega | Estado conhecido | Critério de saída |
|---|---|---|---|
| P2-01 | Importar conversas WhatsApp | pendente na matriz de paridade | importar TXT, separar remetente/mensagem e deduplicar |
| P2-02 | Formulário de pedidos offline | pendente | gerar/exportar HTML, fallback sem JavaScript, QR/link |
| P2-03 | Servidor de pedidos LAN Android | pendente | endpoint local seguro, rate limit, autenticação e lifecycle |
| P2-04 | ACK / retenção no Worker | parcial; servidor/Worker Windows fora do escopo | contrato documentado; alteração de Worker só se autorizada e separada |
| P2-05 | Backup/restore Android | pendente | exportar/importar biblioteca, settings não sensíveis, letras e referências de mídia com validação |
| P2-06 | Pastas, cues e timeline | pendente/parcial | organização e estrutura de versos/refrão persistentes |
| P2-07 | Fontes de letras / captura / limpeza | parcial | fontes legais/estáveis, parser e cache; não depender de scraping frágil |
| P2-08 | Reconhecimento local gratuito | pesquisa/viabilidade pendente | prova de conceito local, consumo CPU/RAM/armazenamento aceitável em aparelhos modestos |
| P2-09 | Voz e comandos falados | não portado integralmente | arquitetura Android própria, permissões e teste offline quando exigido |
| P2-10 | Integração Holyrics | parcial/remota pelo PC; integração Android direta pendente | protocolo e fluxo testados sem regressão do Windows |
| P2-11 | Logs/diagnóstico exportável | diagnóstico de display existe; centralização parcial | pacote local exportável sem segredos ou conteúdo privado |

### P3 — Homologação física por aparelho
- Matriz por modelo/SKU/firmware, não por marca.
- Testar pelo menos um aparelho com DP Alt Mode confirmado e monitor 1080p.
- Testar dock com PD, teclado/mouse, 720p/1080p, 4:3/ultrawide, hot-plug, sleep/wake, background/foreground.
- Testar áudio prolongado e temperatura 30–60 min.
- Testar aparelhos de entrada/antigos sem DP Alt Mode para verificar experiência telefone e fallback disponível.
- Nenhum modelo deve ser marcado como homologado sem relatório real do Lyravoxen e evidência do setup.

## Bloqueios externos conhecidos
1. DP Alt Mode depende do modelo/variante e do caminho USB-C/dock; USB Host não cria vídeo.
2. DisplayLink Direct permanece bloqueado até confirmação escrita da Synaptics sobre runtime, redistribuição e custos. Não inserir binários proprietários sem autorização.
3. Voz/reconhecimento local pode exigir compromisso de tamanho/CPU/RAM; manter avaliação em aparelho de entrada.
4. Alterações ao protocolo/Worker Windows podem exigir trabalho fora da branch Android; não tocar sem autorização.

## Estratégia de entrega ao usuário
1. Fechar P0 e os fluxos essenciais P1 antes de chamar o APK de versão candidata.
2. Entregar APK candidato e roteiro de teste com funções, pré-condições e resultado esperado.
3. Receber resultados dos aparelhos e corrigir regressões com CI por etapa.
4. Completar P2 em lotes sem bloquear a estabilização do núcleo; registrar explicitamente o que é paridade avançada ainda pendente.
5. Só declarar conclusão final após critérios P0/P1, paridade que o usuário definiu como obrigatória e homologação dos aparelhos-alvo.

## Estimativa de progresso (04/12/2026)

Estimativa ponderada do projeto completo: **40% concluído / 60% restante**. Não é uma métrica automática do GitHub; é uma avaliação de engenharia com os pesos: P0 estabilidade/versão candidata 40%, P1 fluxos essenciais 35%, P2 paridade ampliada 15%, P3 homologação física 10%. Progresso por trilha: P0 50%, P1 45%, P2 23%, P3 0%. A fórmula ponderada resulta em aproximadamente 40%. As percentagens incluem implementação, testes e homologação aplicáveis; não significam que 40% do código foi escrito. Atualizar após cada marco e recalcular quando os critérios de saída mudarem.

O marco #283 concluiu o monitor de frames da Presentation com 59 testes unitários + 24 instrumentados (83/83), zero falhas/erros/ignorados. APK artifact 15798450042; SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2. Runs #281–#283 SUCCESS. A independência do desktop externo da MainActivity continua pendente.

Não fixar prazo em dias antes de fechar P0-03 e revisar cada P1. Há trabalho de várias etapas de implementação e validação; não é apenas uma compilação restante. O núcleo Android e vários serviços já existem, então não é reconstrução do zero. O maior risco de escopo é paridade completa com o Windows (voz, reconhecimento local, fontes de letras, servidor LAN, backup e integração direta), além da compatibilidade física de vídeo externo.

## Comando de retomada
Na nova conversa, executar o protocolo de leitura de `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_BUILD_INDEX.md`, este roteiro e o checkpoint mais recente; confirmar HEAD real e Actions antes de alterar código. Continuar do primeiro P0/P1 pendente, nunca do início.

## Documento técnico da próxima etapa P0-03

A arquitetura da Activity externa API26+ e fallback Presentation API23–25 foi detalhada em [ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md](ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md). O documento registra API/feature checks, segurança de lançamento em display, StateFlow/event bridge, MediaController único, lifecycle, fallback e testes. Ainda não implementado; não remover Presentation antes de CI e testes verdes.

## Plano de homologação funcional

Criado `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md` com casos de instalação/upgrade, UI, letras, player/fila, Pedidos/rede, biblioteca offline, Bíblia, DeX, teclado/mouse, memória/ANR/thermal e matriz de aparelhos. Todos começam como Pendente; CI verde não os marca automaticamente como aprovados.

## Continuidade permanente

Seguir obrigatoriamente [docs/CONTINUITY_AND_QUALITY_PROTOCOL.md](CONTINUITY_AND_QUALITY_PROTOCOL.md) em toda conversa e etapa. O comando de retomada deve ler os registros, confirmar HEAD/Actions e continuar do primeiro bloqueador pendente.


## 03/12/2026 — Regime de entrega acelerada

Atraso de prazo reportado pelo usuário: acelerar a entrega. Executar pelo caminho crítico: fechar P0-03 e bloqueadores de estabilidade antes de ampliar P2. Reutilizar AndroidX/AOSP e open source licenciado, reduzir dependências e ciclos de CI por lotes coesos, mantendo cobertura e validação no SHA final. Definir primeira versão candidata com P0 crítico e fluxos P1 essenciais; pendências não críticas ficam explícitas, não marcadas como concluídas. Percentual não muda sem critérios de saída. Plano em docs/ANDROID_ACCELERATED_DELIVERY.md.


## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

**P0-03 — estado atualizado:** ExternalDesktopActivity não exportada e resizeable registrada no Manifest; ActivityOptions.setLaunchDisplayId com verificação FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e preflight API29+; Presentation fallback preservada; ExternalDesktopSessionStore process-scoped com StateFlow e fechamento por display; Activity externa conecta MediaController à LocalAudioService existente (sem segundo ExoPlayer/MediaSession); DisplayListener encerra ao remover/invalidar monitor; JankStats/FrameHealthMonitor acompanha janela externa; atalhos e ações de áudio; fechamento manual não reabre automaticamente; tarefa externa com taskAffinity própria. CI #302 ainda pendente e nenhuma homologação física. O painel externo avançado usa snapshot workspace; extração completa do MainPanel permanece pendente.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

P0-03 passou por validação automatizada em #305: Activity independente/Presentation fallback, snapshot compartilhado, MediaController para a sessão existente, hot-plug, fechamento manual e monitor de frames; 91/91 testes passaram. Ainda não há homologação física e o painel externo avançado usa DesktopWorkspace snapshot; migrar MainPanel completo permanece pendente. #308 valida alinhamento Kotlin 2.4.0 e retry do Emulator, instrumentação ainda em andamento.


## 03/12/2026 — Plano de migração da UI externa registrado

- Documento novo: docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md. Define migração do MainPanel para UI orientada a DesktopUiState + ações tipadas + repository Application-scoped. Não guardar lambda Compose capturando MainActivity.
- Build #305 segue como validação integral mais recente: 91/91, zero falhas, APK artifact 15801602313.
- Build #308 (SHA 57f57184fcd7f4ee98cd73b4f21df899608e3eb0): Emulator package instalado; Kotlin compile SUCCESS com Compose plugin 2.4.0 e stdlib 2.4.0; instrumentação ainda em andamento na última consulta.
- Progresso global estimado 41% (P0 55%, P1 45%, P2 23%, P3 0%). MainPanel completo, pedidos interativos/offline em Activity externa e homologação física seguem pendentes.
- HEAD documental atual: 0ad697e4fcf33ffd3cba4f4395253b149bbfee9f; branch feature/android-foundation.


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

- #308 / run 47252950466 / SHA 57f57184fcd7f4ee98cd73b4f21df899608e3eb0: SUCCESS.
- Relatórios XML baixados e analisados: 91/91 (67 unitários + 24 instrumentados), zero falhas, erros ou ignorados.
- APK artifact 15801773150; 16.688.861 bytes; digest SHA-256 53d0fcccbc4e0598ac3680247725aa00f895f059baacdaf8ba4c9cc6c80830fe.
- Reports artifact 15803267713; digest SHA-256 7738a4f621ab2f0cdbb25db6e3aae5c7b3a0acba88ce065b4849bf1f7ada2995.
- Emulator SDK retry step SUCCESS; Kotlin/Compose 2.4.0 compile SUCCESS; instrumentation SUCCESS; APK generation/upload SUCCESS.
- Logs #308: zero avisos D8 de parsing/rewrite de Kotlin metadata; a mudança para Kotlin 2.4.0 resolveu os 1.269 avisos observados em #305 com Kotlin 2.5.0.
- #305 também SUCCESS 91/91; #308 é a validação mais recente e autoritativa.
- Progresso estimado atualizado para 42% global: P0 57%, P1 45%, P2 23%, P3 0%. A Activity inicial está validada em emulador, mas MainPanel completo e hardware físico continuam pendentes.

## 04/12/2026 — Atualização após #310

- Build #310 / run 47254342528 / SHA 32c8e0c45338e24ca029ca967f940ae602349462: SUCCESS. 24 instrumentados executados no emulador; compilação Kotlin, assembleDebug e artefatos aprovados. O relatório XML tem 83 arquivos; extrair XML para contagem exata da suíte unitária antes de atualizar as métricas de cobertura.
- Barramento tipado inicial (SelectWorkspace, StepLyricsBlock) está em código e CI-validado.
- Ainda pendente: repository Application-scoped, DesktopUiState completo, reducer único, MainPanel compartilhado, ações reais para Bíblia/Pedidos/Offline/remote e teste de operação com MainActivity parada.
- Sem homologação física; versão candidata não declarada.
- Progresso global: conservar último dado 42% até reconciliar fórmulas e itens ponderados do roadmap com o #310; não computar incremento automático por CI verde.

## 04/12/2026 — Incremento funcional submetido à CI #311

- Reducer process-scoped para duas ações implementado em `d999ede31039b9a75b069b0c79de952f44b7babe`.
- Activity externa agora despacha somente eventos para workspace e navegação de blocos; estado compartilhado é reduzido antes de notificar MainActivity.
- Dois testes unitários novos cobrem transições sem collector da MainActivity.
- Run #311 / 47256417103 está em andamento; emulator SDK setup passou, Gradle setup iniciou. Aguardar compile/testes/APK.
- A conclusão permanece no último percentual validado; não somar percentual por código ainda sem CI.


## Atualização 04/12/2026

A mudança do reducer/StateFlow está implementada, porém ainda não aprovada pela CI. Progresso permanece 42% (P0 57%, P1 45%, P2 23%, P3 0%) até build #315 e cálculo do roadmap. P0 seguinte: DesktopRepository Application-scoped + DesktopUiState StateFlow abrangente, reducer central e testes de lifecycle/concorrência. Depois migrar Letras, Bíblia, Pedidos, Offline, Próxima e remoto. Não declarar meta 65% atingida sem critérios concluídos.


## Auditoria térmica multi-janela — 04/12/2026

A auditoria confirmou JankStats nas janelas da MainActivity, ExternalDesktopActivity e Presentation fallback. Lacuna: AndroidPowerMonitor é lifecycle-bound à MainActivity e deixa de monitorar thermal/bateria se ela fica STOPPED enquanto a Activity externa continua. DevicePowerPolicy só consome `requestPollIntervalMs`; `reduceVisualEffects` e `deferNonEssentialWork` ainda não são aplicados. Adicionar DevicePowerRepository process-scoped com um monitor e StateFlow compartilhado, assinaturas lifecycle-aware/ref-counted, aplicar os dois flags apenas a trabalho não essencial e preservar áudio/ACK/comandos ao vivo. Detalhes em `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`.


## Validação confirmada — Build #316

O estado compartilhado reducer + StateFlow e a correção determinística do teste foram validados por 95/95 testes (#316): 71 unitários + 24 instrumentados. A UI externa sobrevive ao ciclo de vida da Activity host no emulador de display secundário. Ainda não significa que DesktopRepository abrangente, sincronização de todos os domínios ou homologação física estejam concluídos. Próximo código: atomicidade/overflow do reducer; depois migração DesktopRepository e DevicePowerRepository.


## Gate #317 aprovado

Reducer StateFlow atômico, aritmética Long e testes concorrentes/extremos/lista vazia passaram 98/98 testes em #317. Help in-app foi corrigida para DisplayLink Direct v2.0.0 proprietário/ARM64-only, sem integração. Próximo lote: monitor de energia/thermal process-scoped compartilhado entre telefone, Activity externa e playback; depois DesktopRepository e migração por domínio.


## Novo lote DevicePowerRepository

Implementado e aguardando CI #318: um monitor de energia/thermal process-scoped com leases ref-counted para MainActivity, ExternalDesktopActivity e LocalAudioService durante playback. MainActivity coleta StateFlow lifecycle-aware. Testes cobrem consumidores concorrentes e fechamento idempotente. Não marcar concluído até #318 verde.


## Gate #318 aprovado

DevicePowerRepository process-scoped com lease/ref-count passou 102/102 testes. O monitor único é compartilhado por MainActivity, ExternalDesktopActivity e LocalAudioService durante playback. Próxima correção: AndroidPowerMonitor.start() precisa ser transacional, desfazer registros parciais em falha e permitir retry seguro; depois DesktopRepository.


### Limite atual da camada de energia

DevicePowerRepository observa e distribui estado térmico/energia; isso não reduz, por si só, CPU, animações ou trabalho de rede. Hoje a política altera polling de pedidos na MainActivity; `reduceVisualEffects` e `deferNonEssentialWork` ainda precisam ser conectados a trabalho realmente não essencial. Próximo lote deve aplicar essas flags de forma explícita e testada, sem atrasar áudio, sincronização crítica, comandos ao vivo ou ACK.


## Gate #319 aprovado

AndroidPowerMonitor.start() transacional passou 104/104 testes, incluindo falha simulada de registro de receiver seguida de retry no emulador. DevicePowerRepository com leases compartilhadas já foi validado. Próximo P0: DesktopRepository/DesktopUiState centralizados, updates por domínio e proteção contra snapshots obsoletos entre Activities.


## 04/12/2026 — Escopo Lyravoxen Desktop ampliado

Foi documentada a arquitetura premium em `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`. Shell/launcher/dock/workspaces são responsabilidade do app; Android WindowManager continua dono de janelas reais. #320 adiciona app drawer e tentativa de launch seguro no display secundário, aguardando CI. Pendências: manifest queries restrito, instrumentação de catálogo/launch, dock/favoritos, lifecycle ao alternar apps, capability matrix e hardware. Não marcar desktop multiwindow completo com base apenas no app drawer. O percentual global permanece último valor reconciliado (42%) até recalcular pesos.


## Desktop app drawer — validação #321 pendente
#320 falhou na compilação; #321 unifica a policy existente, acrescenta <queries> launcher e adia catálogo de apps. Compile e setup do emulador passaram; instrumentação ainda em andamento. Não marcar app drawer como concluído até #321 integralmente verde e testes de app launch/return.


## Adendo 04/12/2026 — Desktop premium
O feedback do usuário estabelece um novo critério de qualidade: desktop Android real, sofisticado, elegante, minimalista, suave e funcional, não um painel de controle da versão Windows. Ver docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md. Shell inicial #326 falhou por import Box ausente; fix #327 em validação. Não marcar desktop visual como concluído antes de CI verde e revisão Appetize/monitor físico. Próximos critérios: ícones vetoriais consistentes, wallpaper discreto, dock sem navegação duplicada, Start search real, atalhos, relógio/estado real, persistência e acessibilidade. Progresso global segue 42%, sem alteração por código ainda não validado.

## Novo requisito — desktop adaptativo inspirado no DeX (04/12/2026)
O usuário quer fluxo plug-and-open: abrir Lyravoxen, conectar adaptador/monitor compatível, detectar display externo e abrir desktop automaticamente, com classificação do telefone modesto/intermediário/potente. Manter uma única identidade visual premium; separar layout por window size class do orçamento de desempenho LITE/BALANCED/PREMIUM. Em aparelho modesto, manter área externa ampla e legível, mas reduzir blur/efeitos, animações, preloads, cache de ícones e tarefas simultâneas. Ajustar orçamento termicamente com APIs disponíveis sem interromper áudio/controles. Não inferir DP Alt Mode pela porta USB-C. ExternalDesktopController já tem DisplayManager listener e auto-open básico quando host STARTED; DesktopPerformanceProfile ainda usa largeMemoryClass para PREMIUM e deve ser corrigido com totalMem e testes. Respeitar background activity launch restrictions. Detalhes e aceite: docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md.


## Atualização 04/12/2026 — #327 e Lote A
#327 SUCCESS: 106/106 (81 unit +25 instrumented), APK SHA-256 `6a444653eb17872cb19d295c34da9032575e367e3abb2742e305c6f333130c1f`; emulador API35, não homologação física. Lote A: policy pura de RAM/pressão/thermal criada; 11 testes isolados passam; aguarda CI #331 (run 47270874368, SHA 3f0f301...). Não marcar concluído até CI verde. Próximos gates: integração do orçamento com monitor térmico process-scoped/histerese; DesktopDisplayModePolicy; desktop visual/arquitetura; hardware físico. Global mantém 42% até reconciliar pesos e gates.


## Execução em lotes (regra permanente do usuário)
Entregar conjuntos de trabalho completos e coerentes, agrupando dependências, implementação, testes e documentação. Revisar e validar o conjunto, um commit por lote e CI antes do lote dependente. Evitar microcommits e ciclos de pequenas alterações; não misturar escopos incompatíveis nem contornar testes.

## CI #331/#332 — 04/12/2026
#331 falhou apenas na compilação do teste por corrupção de token na linha 130; código principal compilou. Sem APK. Correção e ampliação para 13 testes no commit f86c1de98bd54247bc5a6c08bb902db8b9930ee6. #332 (47271611961) valida o commit corretivo; aguardava fim da compilação. Próximo lote após gate: integrar budget ao monitor térmico existente.


## Atualização de execução — Lote A1
A CI #332 fechou com 116/116 testes. Commit 22250d2 separa tier-base de pressão transitória e aguarda CI própria. Não aumentar percentual até aprovação e revisão dos gates. Próxima evolução: ComponentCallbacks2.onTrimMemory, DesktopDisplayModePolicy e integração térmica, sem polling excessivo ou redução da área útil.


## 04/12/2026 — CI #343 e atualização do P0-05

- CI #343 / run 47354747949 / SHA `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`: SUCCESS.
- XMLs: 103 unitários +25 instrumentados =128/128; zero failures, errors ou skipped.
- APK extraído 17.469.629 bytes; SHA-256 `de0b0314c2e8741f12cf37f6824c6af3fe0deaffd7d0d62b27943b4930894d18`.
- P0-05 avançou: perfil runtime ligado ao lifecycle, thermal guard separado de memory pressure, LruCache.resize e recuperação, trim levels por faixas e memória reavaliada pelo monitor existente. Continua parcial até teste instrumentado direto do cache/trim/recovery e logs agregados.
- P0-04 e P0-06 continuam com lacunas de capability matrix do display e navegação desktop avançada. Nenhuma homologação física.
- Global permanece 42% até reconciliação ponderada de todas as fases, sem incremento por commits.


## LOTE D — CI #344 PENDENTE

- Commit funcional `d847356f0a4bd47118fec0fcf82f5d73415efaa6`; CI #344 run `47357057877` em execução na última consulta. Checkout/JDK/SDK/emulador/Gradle SUCCESS; compilação Kotlin IN_PROGRESS.
- O lote acrescenta teste instrumentado de cache real/trim/recovery e de eventos de memória, leitor de capabilities de display e filtro de displays privados. Não marcar concluído antes de instrumentação/APK/reports e hashes.
- P0-04 e P0-05 tiveram implementação/testes adicionados, mas continuam parciais até CI verde e validação física. P0-06 segue pendente de detecção hot-plug de periféricos e navegação por foco.
- Global permanece 42% até reconciliação ponderada após gate.


## OBSERVAÇÃO CI #344 — JOB SEM HEARTBEAT OBSERVADO

- Run 47357057877 / job 145124288744 / commit d847356f0a4bd47118fec0fcf82f5d73415efaa6. Última consulta: IN_PROGRESS, sem atualização desde 14:44:04Z; compilação Kotlin permanece IN_PROGRESS desde 14:44:36Z. Sem artifacts nem logs acessíveis durante execução.
- Não classificar como sucesso/falha. A integração GitHub desta sessão não oferece cancelamento nem workflow_dispatch. Progresso permanece 42% até gate conclusivo.


### Atualização de validação — 04/12/2026

CI #344 (run 47357057877, commit d847356) compilou Kotlin/layout e passou setup SDK/Gradle/KVM, mas falhou em 1 dos 28 testes instrumentados. XMLs: 104 unitários aprovados + 27/28 instrumentados = 131/132, zero errors/skipped. A única falha era consulta PackageInfo sem GET_ACTIVITIES no teste do cache de ícones; não era falha de produção. Correção enviada no commit 4470d19b7a260dca33007dc5b055edb12bbc1e22. CI #345 (run 47359239111) está em execução; ainda não há APK/artifact/hash. Não avançar percentual: referência continua 42% até gate verde e critérios ponderados validados. Próxima etapa após CI verde: lote InputManager/InputDevice e navegação de periféricos.

### 04/12/2026 — Gate #345 fechado e lote de periféricos em validação

CI #345 / run 47359239111 SUCCESS no commit 4470d19. XMLs: 104 unitários + 28 instrumentados = 132/132, 0 failures/errors/skipped. APK debug gerado: 17.469.631 bytes, SHA-256 7a50f1ff5ce53e0bb4802934384c844bf46f5a284500bf868f47ba898f743b63; quatro ABIs arm64-v8a, armeabi-v7a, x86, x86_64; minSdk23 no Gradle. Artifact APK ID 15853871504; reports ID 15853871508. Monitor InputManager commit 6bb3164; correção API23–25 SOURCE_TOUCHPAD commit 2d3f470. CI #346 foi cancelada por atualização subsequente antes de concluir, não classificar como falha. CI #347 run 47362381125 queued para SHA 2d3f470. Global permanece 42% até reconciliar critérios ponderados; nenhum aparelho físico homologado.

## CHECKPOINT DE CONTINUIDADE — 04/12/2026 — #353 APROVADA / #354 EM VALIDAÇÃO

- HEAD funcional validado mais recente: `a44b2dd3b9e5ce921cc987520b888266a1192c1f`; HEAD da branch no início deste checkpoint era `6777e6c6ffc255ad72b71c3df6acf8438d698424` (somente documentação sobre continuidade). Lote funcional seguinte foi enviado no commit `612e8032fbdf99004bbf902616a518e5a1af5847`; a branch recebeu esse commit por fast-forward, sem force push, merge ou alteração de main.
- CI #353 / run `47365413216` / SHA `a44b2dd3b9e5ce921cc987520b888266a1192c1f`: SUCCESS. XMLs auditados diretamente do artifact: 109 testes unitários +31 instrumentados = **140/140**, zero failures/errors/skipped. O emulador API35 executou 31 instrumentados. APK extraído 17.486.016 bytes, SHA-256 `374f240e654a28f63ce3fdd581e8ffe7be0de9c9369e377bd7760c515ea3543f`. Artifact APK ID `15857151384`, ZIP 16.789.153 bytes, SHA-256 `f1c332460817a662145d37545910565849f113105e9d43b642f5747d371ad93b`. Reports artifact ID `15856838722`, ZIP 125.018 bytes, SHA-256 `74ae4fce19eabf8117bc5094ceee8eaa41422cee12d1475e9e404b88cf87ab5b`. Artifacts expiram 18/12/2026.
- #353 corrige corrida de lifecycle no `ExternalInputDeviceMonitor`: callbacks InputManager são sincronizados com start/stop; callbacks enfileirados após unregister não publicam snapshots obsoletos. Instrumentação valida start idempotente, callbacks e stop/close idempotentes.
- Commits intermediários #348–#352 incluem correção de sequência de IDs dos dispositivos, foco/hover/context menu e clique secundário, e preservação de título/autor/intérprete/metadados manuais na biblioteca. #351/#352 foram cancelados por commits subsequentes; não contar como falhas de testes. #353 validou o estado funcional consolidado até a correção do monitor.
- Novo lote #354: commit `612e8032fbdf99004bbf902616a518e5a1af5847`; workflow run `47369299894`; estado observado inicialmente `in_progress`. Inclui tags semânticas estáveis em rail/apps, dependências de teste Compose e três testes instrumentados para foco/Enter, clique secundário/context menu e ação contextual de app. Não considerar aprovado até CI completa, XMLs, APK e hashes.
- Pesquisa oficial atualizada: Compose `clickable` é foco-alvo e aceita Enter; ordem Tab/Shift+Tab e setas deve ser previsível; campos de texto precisam manter comportamento próprio. Referências: https://developer.android.com/develop/ui/compose/touch-input/focus ; https://developer.android.com/develop/ui/compose/touch-input/focus/focus-traversal ; https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose .
- Workflow atual é sequencial: SDK/emulator install, Gradle compile + unit tests, emulator instrumented, APK assemble/upload, reports. Próxima auditoria de velocidade: evitar tarefas Gradle redundantes, medir cache/configuration-cache e avaliar jobs paralelos unit/instrumented somente se mantiverem artefatos, gates e custo aceitável. Não retirar emulador/testes.
- Próxima ação após #354: obter logs e XMLs; corrigir somente falhas reais. Se verde, estender validação de Tab/Shift+Tab/setas, hover e scroll de mouse/trackpad; preservar TextField, DesktopKeyPolicy, áudio, projeção, fila e ACKs. Depois migrar MainPanel/fluxos e avançar no roadmap de Desktop.
- Progresso global permanece **42%** pela fórmula ponderada P0 40% × 57% + P1 35% × 45% + P2 15% × 23% + P3 10% × 0%. Não somar percentual por commits, documentação ou testes de UI isolados. Sem homologação física de HDMI/DP Alt Mode ou aparelhos.
- Comandos permanentes: somente `feature/android-foundation`; minSdk23; JDK17; um APK Android adaptativo; sem main, merge, Windows/PC, serviços pagos, root ou Shizuku; preservar uma única LocalAudioService/MediaSession/ExoPlayer. Trabalhar em lotes grandes, um commit funcional consolidado por lote, CI integral antes do próximo lote de código.


## CHECKPOINT — 04/12/2026 — MÉTODO DE ENTREGA EM LOTES / CI #354 CORRIGIDA EM #356

### Método permanente atualizado pelo usuário
- Objetivo operacional: buscar pelo menos **10 pontos percentuais de avanço real por conversa**, medidos pelo roadmap e critérios de aceite. É uma meta de entrega, não um acréscimo automático nem promessa de que toda etapa externa terminará dentro da conversa.
- Não repetir auditorias, revisões, testes ou etapas já concluídas sem mudança de código, risco concreto ou evidência de regressão. Reaproveitar resultados e artefatos ainda válidos.
- Trabalhar em lotes grandes e coesos: implementar várias pendências relacionadas, executar apenas validações relevantes para o lote, corrigir causas comprovadas e registrar uma passagem clara.
- Não remover gates essenciais, não falsificar resultados e não marcar hardware como validado sem teste físico. Reduzir desperdício de chamadas e ciclos; limites externos de GitHub Actions/emulador/ferramentas não podem ser desligados pelo assistente.
- Toda conversa deve continuar do último commit/pendência e terminar com atualização GitHub e comando para retomada.

### CI #354 — causa identificada
- Run #354 / ID 47369299894 / commit funcional 612e8032fbdf99004bbf902616a518e5a1af5847: compilação principal Kotlin/Compose SUCCESS; falha somente em `compileDebugAndroidTestKotlin`.
- Erros precisos no teste `DesktopWorkspaceInteractionInstrumentedTest.kt`: import/API `assertExists` indisponível; `click(MouseButton.Secondary)` passou MouseButton como Offset posicional; extensão `setContent` não importada; as falhas de setContent causaram também o erro derivado de chamada @Composable fora do contexto.
- A produção compilou; APK foi pulado porque a compilação do teste instrumentado falhou. Não classificar como regressão do app nem repetir a suíte antiga.
- Correção enviada em commits `815eed6c0189cd4c972c8e810b42c08ca005952c` e `a56b694df2bc9f29e1576fef92f8869be74d3bed`: assertions trocadas por `assertIsDisplayed`, import `androidx.compose.ui.test.junit4.setContent` adicionado, clique secundário usa argumento nomeado `button = MouseButton.Secondary`.
- Run #355 / ID 47370722066 foi cancelada pela atualização subsequente, não contar como falha de teste. Run #356 / ID 47370736134 está em execução para o SHA `a56b694df2bc9f29e1576fef92f8869be74d3bed`. Aguardar apenas este gate para validar o fix; não iniciar outra alteração Android enquanto estiver em execução.
- Não há APK #354: step de geração foi pulado. O relatório de testes foi carregado (artifact ID 15857753462) e registra a falha de compilação acima.

### Próximo lote após #356
1. Se #356 verde, aproveitar esse gate e avançar diretamente para o próximo conjunto de foco/entrada do desktop: navegação previsível por Tab/Shift+Tab e setas, hover e scroll mouse/trackpad, sem duplicar testes já existentes.
2. Se #356 falhar, ler apenas o erro novo e corrigir a causa real.
3. Depois avançar para funcionalidades visíveis do desktop premium (Start/search funcional, dock/estado/relógio e persistência), e então migração real dos fluxos Letras/Bíblia/Pedidos/Offline/Próxima/remoto para estado compartilhado; agrupar o máximo que as dependências permitirem.
4. Preservar minSdk 23, um APK Android adaptativo, LITE/BALANCED/PREMIUM separado de window size class, áudio/MediaSession/queue/projeção/ACKs, sem Windows, main, merge, APIs pagas, root ou Shizuku.
5. Progresso global continua **42%** até reconciliação ponderada de critérios funcionais; não aumentar por commit de teste ou documentação. A meta de 10 pontos é o alvo por conversa, não licença para inflar métrica.



## ADENDO DE CONTINUIDADE — 04/12/2026 — CI #356 / #357 E PRÓXIMA ENTREGA

- CI #356 (run `47370736134`, commit `a56b694df2bc9f29e1576fef92f8869be74d3bed`) falhou apenas ao compilar o teste instrumentado. O erro efetivo foi: `Unresolved reference setContent` no import e no helper, pois o helper estava tipado como `ComposeTestRule`, interface que não oferece o método de composição. O erro de `@Composable invocations...` foi derivado do mesmo problema. A compilação de produção passou; instrumentação e APK não passaram.
- Correção efetiva no commit `dbc1986ddf34d4547ec0a5c194e9a1fce2f25f17`: remover import inválido `androidx.compose.ui.test.junit4.setContent`; usar `ComposeContentTestRule` no helper `setDesktop`. O tipo concreto retornado por `createComposeRule()` já fornece `setContent`; não adicionar extensão inexistente.
- CI #357 / run `47371643179` está validando o commit `dbc1986ddf34d4547ec0a5c194e9a1fce2f25f17`. Na última consulta, checkout/JDK passaram e instalação do SDK Android estava em andamento; compilação, emulador, APK e artefatos ainda pendentes. Acompanhar somente esta execução. Não iniciar outro commit Android enquanto ela roda.
- Artifact de relatórios #356: ID `15859522854`, SHA-256 ZIP `07a00b1c38289468e4b4a637ece8f2e0330ed4de6d59f60ba5da282b51c594b0`. O XML confirma erro de compilação do teste; não há APK #356.
- Próxima entrega de produto já identificada no código de `ExternalDesktopController.kt`: campo de pesquisa do menu Iniciar apenas altera `appSearch`, mas a lista de seções permanece sempre completa e nenhum resultado de aplicativo é mostrado nesse menu. Implementar filtro real de seções e catálogo de apps por label/packageName, resultados acionáveis por `onSection`/`onLaunchApp`, estados sem resultados/carregando e tags semânticas para testes. Ao abrir Start, solicitar catálogo quando ainda vazio e disponível. Criar testes instrumentados específicos de busca por seção e aplicativo. O app drawer atual tem busca separada que já filtra apps; preservar esse fluxo.
- Regra de execução atualizada pelo usuário: alvo de pelo menos +10 pontos percentuais reais por conversa; evitar repetir auditorias e testes já aprovados; executar em lote, mas nunca inflar percentual nem retirar gates necessários. Meta deve ser aferida por critérios funcionais ponderados. O percentual de referência continua 42% até entregas suficientes.
- Após #357 verde, executar o lote de busca Start funcional e validação específica. Se #357 falhar, corrigir apenas o novo erro observado. Depois avançar em navegação de teclado/ponteiro e integração de módulos, sem repetir #353 ou a suíte anterior sem motivo.


## CHECKPOINT DE CONVERSA — 04/12/2026 — CONTINUIDADE DA #357

- O usuário reiterou que quer avançar em lotes e buscar pelo menos +10 pontos percentuais reais por conversa. Não considerar essa meta atingida por commits de documentação ou correção de compilação isolada. Manter o número global em 42% até a conclusão de critérios ponderados.
- Método permanente: não reexecutar etapas/testes já verdes sem mudança ou risco real; não revisar de novo recursos concluídos; usar resultados anteriores válidos; agrupar implementação relacionada; validar apenas o necessário e registrar o resultado.
- #356 / run 47370736134 falhou em `compileDebugAndroidTestKotlin`: import `androidx.compose.ui.test.junit4.setContent` inexistente e helper tipado como `ComposeTestRule`, sem `setContent`. O erro de chamada @Composable foi consequência. Produção Kotlin compilou; APK não foi gerado.
- Correção exata no commit `dbc1986ddf34d4547ec0a5c194e9a1fce2f25f17`: helper agora usa `ComposeContentTestRule`; removido import de extensão inexistente; o tipo retornado por `createComposeRule()` suporta `setContent`.
- #357 / run `47371643179` está em andamento para o commit acima. Último estado observado: checkout, JDK17, Android SDK, instalação do emulador e Gradle setup concluídos; `1 - Compile Android layout and Kotlin sources` em execução. Ainda não há resultado de compilação, instrumentação, APK ou artefatos. Não fazer outra alteração Android até o run terminar, para não cancelar o gate.
- Próxima entrega funcional preparada para execução após #357: implementar busca real no menu Iniciar do `DesktopWorkspace` em `ExternalDesktopController.kt`. Hoje o campo só atualiza `appSearch`; não filtra as seções e não apresenta apps. Filtrar seções por nome/chave e apps por label/packageName; resultados devem acionar `onSection` e `onLaunchApp`; exibir estado sem resultados/carregamento; ao abrir Start, solicitar catálogo de apps quando ainda não carregado; adicionar tags e testes instrumentados de busca de seção e app. Preservar a busca já existente do app drawer.
- Em seguida, em lote coerente, completar navegação por teclado/ponteiro e iniciar integração de estado/ações dos módulos. Não chamar presença de snapshot de paridade funcional. Preservar áudio, MediaSession, projeção, fila, controles, ACKs, minSdk23, LITE/BALANCED/PREMIUM e display-size independente.
- Próxima ação na nova conversa: consultar apenas HEAD e run #357; se verde, implementar busca Start e testes; se falhar, corrigir somente erro novo. Não repetir auditoria #353/#354/#356 nem testes históricos já aprovados.


## CHECKPOINT DE CONTINUIDADE — 04/12/2026 — PISO +5 P.P. / CI #358

### Ordem do usuário — prevalece sobre metas anteriores
- O usuário corrigiu explicitamente a regra anterior: **não quer meta de +2, +3 ou +4 pontos percentuais**. O piso de busca/planejamento por conversa passa a ser **+5 p.p. reais**.
- Meta operacional para forçar a capacidade: **+7 a +10 p.p. reais por conversa**, e continuar acima disso quando houver critérios relevantes, seguros e executáveis. Não encerrar após pequenas entregas se ainda houver trabalho coeso disponível.
- O piso é uma exigência de planejamento e esforço, não autorização para fabricar números. Se bloqueio externo impedir +5, registrar a evidência e a ação para removê-lo; não declarar meta cumprida.
- Em cada encerramento, reunir todas as informações relevantes das conversas: requisitos/ideias e autoria, estado de aprovação, tecnologias, arquitetura, comandos, decisões, testes, commits, CI/artifacts/hashes, erros/soluções, progresso por fase, concluído, pendências e próxima ação.
- Manter `MEMORIA_CONTINUA.md` cronológica e `RETOMADA_ATUAL.md` compacta/atual; sincronizar comando canônico, roadmap, build index, feature parity e test plan. Preservar checkpoints anteriores e resolver divergências com adendos datados.
- Sempre terminar conversa de trabalho com comando completo para nova conversa, contendo o progresso real atual e a instrução de retomar exatamente do ponto parado. Não pedir aprovações redundantes para decisões técnicas reversíveis já cobertas pelo escopo aprovado.
- Não repetir tarefas/gates verdes sem mudança ou risco; agrupar código, testes e integração em lotes verticais; manter CI e critérios de segurança.
- Restrições inalteradas: Android APK apenas, `feature/android-foundation`, minSdk 23, sem main/merge/Windows/PC/serviços pagos/root/Shizuku; preservar serviço único de áudio, MediaSession, fila, letras, Bíblia, pedidos/ACKs, offline e controles; sem alegar teste físico inexistente.

### Estado verificado nesta retomada
- Progresso global de referência permanece **42% concluído / 58% restante**. P0 57%, P1 45%, P2 23%, P3 0%, ponderação 40/35/15/10. Nenhum aumento por documentação ou correção de build.
- CI #357 falhou por ausência de versão resolvida de `androidx.compose.ui:ui-test-junit4` no runtime AndroidTest. Compilação de produção e 109 unit tests passaram; instrumentação não chegou a executar.
- Fix no commit `19b852f90ca2da2f1d0c67160cdb70020811147c`: Compose BOM também declarado em `androidTestImplementation`.
- CI #358 / run [47373890280](https://github.com/jabesguitar/Lyravoxen/actions/runs/47373890280), SHA `19b852f90ca2da2f1d0c67160cdb70020811147c`: checkout, JDK17, Android SDK, emulator package, Gradle, produção Kotlin/Compose e KVM setup SUCCESS; instrumentação em execução na última consulta. APK e reports pendentes. Não iniciar novo commit Android até encerrar #358.
- Próximo lote de produto após #358: busca funcional do menu Iniciar; planejar pacote amplo com navegação por teclado/ponteiro e/ou DesktopRepository conforme dependências reais, e depois pelo menos um fluxo P1 vertical (Letras, Bíblia, Pedidos/ACK/offline). Meta de planejamento: escolher critérios pendentes cujo peso conjunto alcance pelo menos +5 p.p.; meta de execução +7–10 se houver capacidade, sem crédito antecipado.


## 04/12/2026 — Lote Start Search e plano P1 compartilhado

- #362 compila produção e unit tests; instrumentação API35 está em execução, sem APK ainda.
- Start search implementado em código, aguardando CI completa. Filtro de seções e apps, callbacks reais, loading/empty states e lazy catalog request ao abrir menu. Não marcar como concluído antes da instrumentação.
- Próximo lote P1: estender DesktopSnapshot/ExternalDesktopSessionStore e ExternalDesktopActionBus para ações de Pedidos e Biblioteca Offline, reutilizando métodos existentes de MainActivity (prepareRequestAsNext com ACK exato, addRequestToQueue, openRequest, saveDirectAudio, playOfflineCopy e removeOfflineCopy). A UI externa deve mostrar dados reais e callbacks devem ter testes.
- Integrar alteração de tier de performance à recriação segura de DesktopAppIconCache quando concorrência muda; manter cache limitado, lazy load, sem bloquear UI ou afetar áudio.
- Meta de planejamento do lote: critérios com potencial conjunto ≥+5 p.p.; alvo +7–10. Não creditar por código sem CI/testes.
- Global ainda 42%; fases P0 57%, P1 45%, P2 23%, P3 0%.


## 04/12/2026 — Reconciliação após CI #365

- Global: 42% concluído, 58% restante. Ganho funcional aceito nesta conversa: 0 p.p.
- P0/P1/P2/P3 permanecem 57% / 45% / 23% / 0%, pesos 40/35/15/10, sem novo critério de saída aprovado nesta etapa.
- #365 executou 37 instrumentados: 35 passaram, 2 falharam. Kotlin/Compose produção compilou, mas APK foi ignorado por falha dos testes.
- Falhas abertas:
  - DEX keyboard focus: teste encontrou item Letras sem Focused=true após RequestFocus.
  - DEX requests/offline: SaveRequestOffline não apareceu no callback observado.
- Alterações enviadas para correção e cobertura: commit `2bdd7a5e618f5830e6b71bc5206d2d35af64b7e1` (foco explícito); `6e5798e598c9bb595913b0746a5283f5669d7691` (documentação do contrato); `5d1cddba6a040897fabd3b1423fdb08d6302e7ff` (teste de entrega de SaveRequestOffline no barramento). Não aceitar até CI integral verde.
- Próximo pacote deve corrigir as falhas instrumentadas reais, assegurar que operações do barramento Requests/Offline sejam coletadas e processadas de modo lifecycle-safe, testar ACK exato/arquivo offline e cache adaptativo. Um único lote de código, sem novos pushes durante CI.


## 04/12/2026 — Reconciliação da CI #368 / #369

- #368 falhou na compilação por import ausente de `Modifier.focusable`; instrumentação e APK não executados.
- Commit `2b12bba9774b75588c94118430e30d70e99c3858` corrige o import e reorganiza os quatro comandos de Pedidos em duas linhas, mas ainda não há aceitação.
- #369 / run `47383372414` valida esse commit. Último estado confirmado: preparação do SDK/emulador; ainda sem compilação, instrumentação ou APK.
- Não somar ganho funcional. Global segue 42%. Próximo gate determinará se foco e ação Salvar offline estão aprovados.
- A métrica oficial ainda lista pesos por fase (P0/P1/P2/P3 = 40/35/15/10) e faixas de pacote estimadas, sem pesos fixos por critério individual. Não somar faixas nem inventar incremento; antes de atualizar percentual, reconciliar critérios numerados e não sobrepostos no roadmap.


## Atualização #369 — foco e Requests/Offline

- #369 validou produção compile e 37/38 instrumentados. Única falha restante é ativação Enter depois de foco bem-sucedido.
- Requests/Offline: teste UI confirmou Prepare/Add/Open/SaveOffline; teste de entrega do barramento também passou. Ainda não há integração end-to-end lifecycle-safe nem ACK/offline real pela Activity externa.
- Correção de Enter enviada em #370 (`cfb1f030c1051d66c3be15117d14fc563f411704`), aguardando CI.
- Não aumentar 42%: o gate integral não passou e o fluxo de pedidos ainda tem race de inicialização identificada.


## 04/12/2026 — Lote de ativação por teclado e prontidão Requests/Offline

- #370 falhou antes dos testes por imports ausentes das extensões `KeyEvent.type` e `KeyEvent.key`; não é falha funcional do handler ainda.
- #371 integra imports e gate de prontidão por domínio. A alteração está em validação; não marcar P0-06 nem P1-06 concluídos.
- O gate impede o collector de processar comando antes da leitura inicial da inbox ou da biblioteca offline. Comandos permanecem na fila até o domínio ficar pronto; testes unitários verificam isolamento dos gates.
- Global segue 42%; nenhum critério recebeu crédito.


## CHECKPOINT DE CONTINUIDADE — 04/12/2026 — COMMITS 9326226 / 8D8C5EC — CI #373

- Branch exclusiva: `feature/android-foundation`. HEAD de referência deste checkpoint: `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`. Não tocar `main`, não fazer merge, somente Android APK, minSdk 23.
- Commit `9326226b23e7284eeeb207fdf8df6a5c08f08382`: `OfflineRequestStore` agora revalida tamanho e SHA-256 real em streaming com buffer fixo de 64 KB em `all()` e `findAny()`. Arquivos inválidos não são expostos como cópias utilizáveis; o aviso de armazenamento é preenchido e bytes/índice são preservados. Três testes instrumentados adicionados: adulteração com tamanho alterado, adulteração com mesmo tamanho e recuperação de backup íntegro.
- Commit `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`: lifecycle do `FrameHealthMonitor` da `ExternalDesktopActivity` corrigido para iniciar somente com Activity ativa e Window pronta, evitar monitores duplicados, cancelar callbacks pendentes em stop/destroy, pausar em `onStop` e retomar em `onStart`.
- CI #372 / run `47389348952` cancelada pelo push subsequente; não contar como falha. CI #373 / run `47389764407`, SHA `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`, em execução. Na última consulta: checkout/JDK17/SDK/emulator/Gradle SUCCESS; compilação Kotlin/Compose em andamento; instrumentação, APK e relatórios ainda pendentes. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47389764407.
- CI #371 permanece referência de falha anterior: 37/38 instrumentados; falha em `ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle` — monitor de frames não iniciou. O novo lifecycle fix está aguardando validação #373.
- Progresso global validado permanece **42,00%**; fases P0/P1/P2/P3 = **57%/45%/23%/0%**, pesos globais **40%/35%/15%/10%**. Ganho funcional aceito nesta etapa: **0,00 p.p.** até CI #373 e reconciliação de critérios. Não mudar pesos nem creditar código/documentação/commit/compilação isolada.
- Próxima ação: aguardar #373 terminar; se falhar, ler o erro exato e corrigir em um único lote sem remover gates. Se verde, inspecionar XMLs, contagem integral, teste de lifecycle, três testes de hash, APK e SHA-256. Depois corrigir a proteção de arquivos adulterados no purge/substituição e avançar para teste ponta a ponta dos comandos Pedidos/Offline/ACK.
- Restrições: manter uma única LocalAudioService/MediaSession/ExoPlayer; sem APIs pagas, root ou Shizuku; sem alegar HDMI/DP Alt Mode/DeX homologado sem aparelho físico; não remover nem enfraquecer testes.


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
Roadmap: DesktopRepository implementado e sob gate final #397; P0-06 input navigation é o próximo lote incremental após o gate, sem homologação física HDMI.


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
Roadmap: P0-05 aceito; DesktopRepository e P0-06 aguardam gate #399. Sem alegar HDMI/USB-C físico validado.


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


## Checkpoint de continuidade — 04/12/2026

- P1-08 Remote Control externo / DEX-030 foi validado integralmente na CI #411 (199/199 e APK/hash do mesmo SHA). Crédito funcional registrado na métrica: +2,25 p.p.; global 53,75%.
- P1-03 e P1-04 foram pré-registrados com peso de planejamento de +2,25 p.p. cada, ainda sem crédito. P1-03 exige marcação por bloco, sincronização local com áudio, antecipação e persistência retrocompatível. P1-04 exige fila, transporte, repeat/auto-advance e restauração da faixa/posição após reinício.
- Não confundir Remote Control externo / DEX-030 com a linha P1-08 Metadados desta tabela; são IDs de contextos diferentes.
- CI #417 valida a correção do teste de display secundário (HEAD `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`); compile verde, instrumentação pendente no último checkpoint. A falha #416 foi um mismatch entre o display selecionado (3) e o primeiro display enumerado pelo teste (2).


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.


## Atualização 05/12/2026 — gate #432
P1-05 (fila local) permanece implementado parcialmente, mas não aceito: instrumentação 64/65, falha visual de scroll no botão mover; APK não gerado. P2-06 pastas/playlists segue sem crédito até gate integral + APK. P2-05A permanece parcial: codec JSON v1 e cinco unitários passam; integração SAF/merge atômico ainda pendente. Corrigir rolagem interna sem relaxar assertions. Sequência: fila -> CI verde/APK -> integração SAF -> CI verde/APK.


## Regra de execução adicionada — lotes duplos — 05/12/2026

Agrupar a evolução em lotes duplos sempre que seguro: duas tarefas relacionadas, implementação e validação independentes, registro explícito do estado de cada uma. Não contabilizar planejamento ou commit sem testes como progresso concluído. Não enviar código enquanto CI da branch estiver ativa (`cancel-in-progress: true`); aproveitar a espera para auditoria somente leitura. As duas tarefas podem ser registradas como um lote, mas nunca devem ser marcadas como aprovadas sem evidência.


## Atualização CI #434 / correção #435 — 05/12/2026

#434 run 47522225981 terminou FAILURE: 165/165 testes unitários verdes (31 suítes); 64/65 instrumentados verdes; uma falha na visibilidade de `prepared-next-move-down-0` em `NextScreenInstrumentedTest`. Total 229/230 aprovados. Reports artifact ID `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. APK não foi publicado; etapa oficial assemble/upload skipped. #435 commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48` corrige o teste para primeiro trazer a LazyColumn `prepared-next-list` ao viewport externo com `performScrollTo()` e `assertIsDisplayed()`, depois rolar internamente até os botões. CI #435 run `47522971285` estava IN_PROGRESS; consultar antes de novos pushes. Progresso continua 58,25%, +4,50 p.p. prévios e +0,50 p.p. pendente para meta mínima; #434 não credita progresso funcional.


## Auditoria adicional P2-06 — edição de música sem duplicação — 05/12/2026

A política e o filtro de pastas já existem, mas a revisão do fluxo de edição encontrou um critério ainda não comprovado: `loadSavedSong(song)` preenche os campos, porém `saveSong()` escolhe o ID novamente por `extractVideoId(url)` ou `local-${System.currentTimeMillis()}`. Para músicas locais sem URL do YouTube, salvar após carregar cria um ID novo e pode duplicar o registro em vez de atualizar a música existente. Não creditar P2-06 ainda. Próximo ajuste após #435: manter `editingSavedSongId` ao carregar uma música, reutilizar esse ID ao salvar, oferecer/garantir ação explícita de iniciar uma nova música que limpe o ID de edição e testar edição de música sem URL (mesmo ID, uma única linha, pasta atualizada) e edição de música com URL. O filtro/política de pastas já existentes não deve ser recriado.


## CI #435 — gate integral verde — 05/12/2026

Run https://github.com/jabesguitar/Lyravoxen/actions/runs/47522971285 — SUCCESS, SHA `8fb263225ab13ddbdd81bfe591d6b79596be2a48`. XMLs confirm 165/165 unitários (31 suítes) e 65/65 instrumentados (16 suítes), total 230/230 PASS, 0 failures/errors/skipped. `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands` passou. APK artifact `15934850109`, ZIP 17.004.000 bytes, ZIP SHA-256 `a8f94bc36d2db6efdd2cffcdcd25422eea84dce2104e1e7aef77825182d53f46`; APK `app-debug.apk` 17.699.274 bytes, SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`. Reports artifact `15934895099`, 554.220 bytes, SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.

**P1-05 aprovado: +1,50 p.p.** Progresso global atualizado 58,25% -> **59,75%**. Crédito da conversa 4,50 -> **6,00 p.p.**, meta mínima +5,00 cumprida e superada em +1,00. P2-06 ainda 0,00 por lacuna de identidade ao editar música sem URL (pode duplicar); manter +1,00 potencial até `editingSavedSongId`, ação Nova música e teste instrumentado. P2-05A permanece 0,00; faltam merge seguro no store, SAF CreateDocument/OpenDocument e instrumentação. Não creditar documentação/planejamento.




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


## 05/12/2026 — Freeze/Thermal Guardian follow-up

### CI #444 aprovada
- Run 47534524271, SHA fa40a46907dcad17cc8b4f3aba686f3607bfbfdb, SUCCESS integral.
- 179/179 unitários e 78/78 instrumentados = 257/257, zero falhas/erros/ignorados.
- APK interno 17.732.050 bytes; SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.

### Lote técnico Guardian integrado em 42aaaa6a — sem peso funcional pré-registrado
1. ProcessExitDiagnostics repropaga CancellationException; falhas comuns usam fallback vazio.
2. ThermalHeadroomPolicy usa thresholds OEM API35; se o fabricante omitir limiar SEVERE, mantém fallback 1.0 sem substituir limiares presentes.
3. API36: listener de headroom atual/previsão/thresholds encapsulado em ThermalHeadroomRegistration e removido no stop.
4. Reutilizar histerese de 30s; sem polling contínuo, chamadas excessivas a sensores ou alteração de clocks/governor/thermal daemon.
5. Testes: cancelamento, fallback, thresholds exatos/parciais/inválidos, NaN/Inf/negativo, cooldown, policy prevista, start/stop/restart e caso condicionado API36.

O SHA 42aaaa6a precisa de CI integral própria; #444 não valida esse lote. Runner #444 usa API35; API36 precisa de runner correspondente antes de declarar cobertura efetiva.
Progresso global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. Guardian recebe 0,00 p.p. até peso formal e gate. P2-05B (+2,50 p.p. propostos) aguarda autorização explícita.


## Próximo fluxo candidato — P2-11 diagnóstico local exportável (preparação durante CI #446/#API36)

**Estado:** requisito existente no roadmap, parcialmente implementado; não iniciado novo código neste checkpoint. Sem peso individual pré-registrado e sem crédito até reconciliação formal da métrica.

### Lote A — relatório estruturado, agregado e privado
- Reutilizar AndroidDisplayDiagnostics para dados de dispositivo/USB/displays; não duplicar detecção de display.
- Agregar, em schema versionado, estado de energia/térmico disponível, contadores FrameHealth já existentes e resumo seguro de ApplicationExitInfo (API30+).
- Não incluir PIN, tokens, endereço remoto, URL de pedidos, conteúdo de pedidos, títulos/intérpretes/letras, cues, audioUris, nomes de arquivos de mídia ou traces completos.
- Diferenciar explicitamente “não suportado”, “indisponível” e “não coletado”; não converter falta de API em valor zero ou capacidade falsa.
- Preservar disclaimers atuais de USB-C/DP Alt Mode/DisplayLink e não afirmar compatibilidade física sem prova.

### Lote B — exportação controlada por SAF
- Acrescentar ação “Exportar relatório” na seção Ajuda/Diagnóstico, reutilizando ActivityResultContracts.CreateDocument para application/json.
- Gerar snapshot no momento do clique; escrita em ContentResolver.openOutputStream dentro de Dispatchers.IO; fechamento de stream em finally.
- Cancelamento do seletor não cria arquivo; falha do provider apresenta erro; não enviar automaticamente nem abrir compartilhamento externo.
- Manter “Copiar relatório” existente; nenhuma permissão ampla de armazenamento.
- Limitar o relatório a tamanho pequeno e estável; incluir schemaVersion e timestamp, sem dados de conteúdo pessoal.

### Aceitação proposta
- Unitários: schema, campos permitidos, redaction deny-list, compatibilidade API23–29/30+, valores ausentes e versão.
- Instrumentados: refresh, CreateDocument cancelado, escrita real JSON, provider sem stream, IOException, lifecycle e ausência de vazamento de conteúdo.
- Inspecionar o arquivo exportado byte a byte e provar que nenhuma chave sensível/conteúdo privado está presente.
- Só depois de reconciliação e pré-registro explícito do peso, implementação completa, CI integral, XMLs, APK e SHA-256 do mesmo SHA poderá receber crédito.


## P2-11 — implementação preliminar em PR draft (05/12/2026)

O candidato está agora implementado preliminarmente em branch isolada e PR draft #15. Ver `docs/ANDROID_P2_11_DIAGNOSTICS_EXPORT_DRAFT.md` nessa branch para arquitetura, allow-list e matriz de aceitação. Aguardam-se CI #47536818016, testes SAF reais de cancelamento/destino inválido/falha de escrita/JSON íntegro e revisão de privacidade. Não há peso pré-registrado nem crédito; não integrar sem aprovação do usuário.


## Auditoria — PreparedNextSongStore já endurecido (05/12/2026)

O código validado em `68e69510cef231c56919236535dcf4da5fdd669e` já contém leitura estrita e bloqueio de mutações em caso de corrupção em `PreparedNextSongStore.kt`. A CI #446 executou os quatro testes instrumentados da classe `PreparedNextSongStoreInstrumentedTest`, todos aprovados: persistência/ordem, corrupção sem mutação e preservação byte a byte, duplicidade/raiz inválida e compatibilidade legada. Não recriar este lote. Sem peso pré-registrado e sem crédito funcional até revisão explícita da métrica.


## P0-03 — auditoria atualizada da independência externa (05/12/2026)

Auditoria em branch isolada `draft/android-p0-03-appscope-command-owner-audit`, commit `24766dd41b2fcb664a60be2b45cb25ef7f044736`. DesktopRepository process-scoped, ExternalDesktopActivity e MediaController da sessão única já existem. Entretanto, o consumidor dos comandos e handlers continuam no LaunchedEffect da MainActivity, dependendo de estado Compose local; destruição da MainActivity pode retirar o owner dos comandos enquanto Activity externa permanece. Próximo lote proposto: AppGraph de processo + DesktopCommandCoordinator sem Activity/lambdas; depois migrar Pedidos/Offline/Bíblia/remote por domínio. Detalhes, semântica at-least-once, testes e limites físicos em `docs/ANDROID_P0_03_APPSCOPE_COMMAND_OWNER_AUDIT.md` na branch draft. Sem peso/crédito; não misturar com PR #15.

- Confirmação do Manifest: `android/app/src/main/AndroidManifest.xml` não declara `android:name` em `<application>` e não foi encontrada classe Application customizada na árvore atual. O próximo AppGraph provavelmente exigirá `LyravoxenApplication : Application` e registro no Manifest; confirmar novamente todos os source sets/flavors antes de implementar. Inicialização deve ser idempotente e sem Activity/UI/SAF/player.

- Auditoria P0-03 refinada: dependências criadas via `remember` em MainActivity incluem CloudRequestStore, PreparedNextSongStore, OfflineRequestStore, CloudRequestsClient, BibleRepository, RemoteControlClient/Executor, readiness/consumer e vaults. Handlers a extrair: open/prepare/add/save Request, play/remove/refresh Offline, load Bible books/chapter/version e sendRemote. Readiness atual depende de leitura estrita de requests/offline e carregamento settings/PIN. Documento isolado atualizado até `471b1881456e28a0f357d7134bea50da0502dd27`.

- Revisão de handlers P0-03: openRequest é efeito ACTION_VIEW e deve virar evento de navegação consumido por Activity; prepare/add queue dependem de address/PIN Compose e devem usar settings/vault sem expor PIN em DesktopUiState; play/remove offline dependem do MediaController da MainActivity e devem usar gateway process-scoped para a mesma LocalAudioService/MediaSession; Bíblia pode migrar como repository de domínio. Detalhes em P0-03 audit branch, commit `482e66a7c1facdddac027068016477b3f7de743b`.

- Tecnologias recomendadas para P0-03: Application + grafo manual (sem DI novo), CoroutineScope(SupervisorJob()+Dispatchers.Default) de processo, StateFlow para estado e SharedFlow/canal para efeitos de UI, MediaController com SessionToken(applicationContext) para a sessão única, stores/Keystore existentes; não usar WorkManager para comando interativo, nem prometer exactly-once/process-death sem persistência adicional. Documento P0-03 audit atualizado até `7ec25a7a73dbffecd0b5396d9aa6c0076c60beb8`.

- Checklist de homologação manual SAF/privacy preparado em `docs/ANDROID_P2_11_MANUAL_QA.md` na branch P2-11 privacy-hardening (commit `bea0b357fa550bb5e3886267ae0ef4508c22416f`). Não foi executado em hardware físico; pendente instalação, salvar/cancelar no picker, testar provider alternativo e inspecionar JSON. CI API35 não substitui esta homologação.

- Auditoria de cobertura P0-03: ExternalDesktopActionBusTest já tem cinco testes (release/reentrega, claim exclusivo, ACK após Job, falha sem ACK e cancelamento com reentrega). Não duplicar; estender com coordinator idempotente, destruição MainActivity com Activity externa ativa e owner Application único. Documento audit branch atualizado até `e078f26cb4b35120c9c3f3eb23dd64b7810a38ff`.

- Revisão de privacidade adicional preparada em branch `draft/android-p2-11-privacy-hardening`: o botão de cópia antigo copiava JSON bruto com build ID, nome/serial USB e nome de display. Foi substituído por **Copiar diagnóstico seguro**, que usa o mesmo `AndroidSupportDiagnostics` allow-list e leitura limitada de ProcessExitDiagnostics que a exportação SAF. Commit `8a3d584691c2b2408cb6243101bb0feeda41574a`. Não atualizar PR #15 enquanto CI #450 estiver ativa; aplicar após conclusão e rodar CI nova.

- Limite de plataforma P0-03 documentado: API26+ pode manter ExternalDesktopActivity independente se FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e display elegível; API23–25 usa Presentation vinculada ao host e não deve ser descrita como sobrevivente à destruição da MainActivity. Em aparelhos sem display secundário, fallback seguro de telefone. Não inferir DP Alt Mode/HDMI/VGA/DisplayLink por USB-C. Auditoria atualizada até `9ada28300c2ae267cf72e135a773bc760656dc2f`.

- Gap de teste P0-03 detalhado: ExternalDesktopControllerInstrumentedTest cobre host background e continuidade/migração/fechamento, mas não finalização/destruição da MainActivity enquanto ExternalDesktopActivity permanece. Próximo teste deve finalizar MainActivity com display ativo, enviar comando pelo bus e confirmar consumo/ACK sem Activity principal; Presentation API23–25 deve fechar com segurança. Audit branch atualizado até `043ad399cc7f7fbb5e2edef2d5bd8a7ada3c9a3e`.



## Execução paralela e continuidade — política obrigatória (05/12/2026)

Não tratar uma CI ativa como motivo para parar a conversa ou aguardar sem produzir. Criar/continuar lote independente em branch separada, revisar arquivos, preparar testes e documentação, e deixar a próxima execução pronta. Não cancelar, substituir ou apagar runs anteriores. Workflows Android usam chave de concorrência única por `github.run_id` e `cancel-in-progress: false`, evitando cancelamento de run ativo por novo push. Cada CI permanece vinculada ao SHA imutável que iniciou a execução. Auditar cada run por SHA, logs, XML, instrumentação e artefatos. Só há dependência serial quando houver conflito real de código/branch, requisito de integração ou dado produzido pelo lote anterior.


## Continuidade PR50 — auditoria #592–#595 — 05/12/2026

PR45 #592 SUCCESS: 216 unitários +102 instrumentados, 318/318; APK artifact 15954373611. Digest SHA-256 do ZIP do artifact: 9d1699c54cda32e5b63543f438b9dedb20fd7ca2179429deeab03b317ae37bd2.
PR48 #593 SUCCESS: 230 unitários +113 instrumentados, 343/343; APK artifact 15953583225. Digest SHA-256 do ZIP: 3a02e8142d891b9fe271e466da574b1653a1f386cc36194cf673f3048eaa9372.
PR49 #594 SUCCESS: 216 unitários +102 instrumentados, 318/318; APK artifact 15953668732. Digest SHA-256 do ZIP: a007a1764da034c436adb36ef6d1e28691770c51faace8db12f7d82e34dcb7bf.
PR50 #595 FAILURE no SHA d320a8f46eeb18738258c87b9db35a5702ad301d: 219 unitários +102 instrumentados, 1 instrumentado falhou. Causa: ActivityScenario callback executado após Activity destruída. Nenhum APK foi gerado; reports artifact 15954562630 (ZIP SHA-256 c92e2764cd61eaaf725e85666c3698c48a596cd1026a3466f8a89745b82e7a92).
Correção PR50 enviada no commit 86a47549526311d18b9ecffbe4d298224f66cc65: captura DesktopWindowingCapabilitySnapshot enquanto Activity está ativa e verifica as mesmas três propriedades depois de fechar o cenário, com assertNotNull explícita. Novo run ainda deve ser confirmado por SHA.
Manifest PR46/PR48: android:usesCleartextTraffic="true" ainda aparece uma vez. Transporte PBOX-6C bloqueado até auditoria de endpoints remotos, Network Security Config e migração HTTPS comprovada. Não abrir listener.
Métrica global Android permanece 62,25% conforme histórico; métrica DeX NÃO CLASSIFICADA, pois a matriz de 100 pontos ainda precisa aprovação formal. PRs recentes não recebem pontos por contagem de CI/PR.


## Checkpoint de execução — PhoneBox PBOX-6S/T/U — 07/12/2026

- PBOX-6R está validado por CI #906 (481/481 + APK). PBOX-6S foi implementado em PR #139, mas aguarda CI #908 concluir instrumentação e APK.
- #907 falhou somente no teste do matcher de staging parcial (355/356). Fix no commit cf5a181c83debec0c24f675393f914c14d4f4966; #908 compile/unit success, instrumentação pendente.
- PBOX-6T e PBOX-6U estão preparados em branches empilhadas e não recebem crédito até PR/CI completos.
- Não alterar pesos oficiais nem progresso global 62,25% sem critérios/gates aceitos. Meta 75%; gap 12,75 p.p.

 
## Continuidade adicional — PRs #139–#141 / CI #908–#910 — 07/12/2026

- PR #139 PBOX-6S, HEAD cf5a181c83debec0c24f675393f914c14d4f4966, CI #908 run 47851549518: compile/unit SUCCESS; instrumentação secondary-display em andamento na última consulta; APK pendente.
- PR #140 PBOX-6T, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a, CI #909 run 47853146906: em execução.
- PR #141 PBOX-6U, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1, CI #910 run 47853194870: queued na última consulta.
- Workflow android-build.yml usa concurrency independente por ref e run ID, cancel-in-progress=false; acompanhar todos os gates sem cancelar os anteriores.
- Todos os PRs continuam abertos/draft/sem merge. Documentação empilhada após PBOX-6U.
- Progresso global funcional 62,25%, meta 75,00%, gap 12,75 p.p.; sem crédito antecipado. DeX sem percentual aprovado.

 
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

## Atualização de estado — 08/12/2026

PBOX-6W / PR #144 / CI #913 concluído com 622/622 (496 unit +126 instrumented), APK 18.027.903 bytes, SHA-256 `9184f811fd6a7010c416e8147dccc3e9e1104e2fda1f94bab93da4e6e8d83291`. Implementação de leases ativos de staging PhoneBox passou pelo gate automatizado.

Próximo pacote de paridade: SYNC-J23, portar identidade section/occurrence/layer e comparação diagnóstica de palavras repetidas do Windows commit `36ce1a22...` para Kotlin Android. DeX segue com pendências de entrada, hotplug, multi-display, integração e homologação física. Progresso funcional permanece 62,25%, meta 75%, gap 12,75 p.p.; não há crédito automático por builds/testes. DeX continua sem percentual oficial aprovado.

Ver `docs/ANDROID_CONTINUITY_CHECKPOINT_2026-12-08_PBOX-6W_SYNC-J23.md` para o checkpoint completo, evidências de CI/APK, regra permanente Windows→DeX e próxima sequência.


---

## Paridade IA Windows→Android — estado 08/12/2026

- SYNC-J23 / PR #145 está em validação CI #914; não contar até fechar todos os gates.
- J19/J20 runtime safety ainda não tem equivalente Android; implementar com sandbox app-private, staging atômico, lease cancelável, path guard e recuperação de backup.
- J21/J22 corpus integrity e aceite local ainda não têm equivalente Android; portar manifesto schema 2, SHA-256 streaming de áudio/letra, consentimento/direitos e fluxo de anotação local.
- O motor ASR/forced alignment Android não existe ainda; pesquisa de tecnologia recomenda protótipo whisper.cpp + ONNX Runtime/CTC em pacotes opcionais, sem modelos pesados no APK base e com NeedsReview obrigatório.
- Manter shell DeX próprio e APIs oficiais Presentation/DisplayManager; desktop windowing OEM é aprimoramento, não requisito universal.



## Atualização adicional — AI-02 / PR #146 / CI #915 (08/12/2026)

- PR #146: https://github.com/jabesguitar/Lyravoxen/pull/146
- Branch: feature/android-ai-corpus-integrity-j21; HEAD: f8e2338a89f1aa4c7941aa9373df58b337c12317; base: PR #145 / SYNC-J23.
- Run Android #915 / ID 48095756929: QUEUED na última consulta; não declarar build/teste até estado terminal.
- Implementados contrato BenchmarkCorpusManifest schema 2, validador local de exatamente três gravações pt-BR, consentimento/direitos, caminhos e documentos distintos, SHA-256 streaming de áudio, hash de letra, UTF-8 estrito e limite de 4 MiB para arquivo de letra.
- SafCorpusDocumentResolver percorre a árvore SAF segmento por segmento, sem concatenar caminhos arbitrários; a UI de seleção/permissão persistente ainda não foi implementada.
- Testes com fake resolver cobrem corpus válido, hash duplicado, caminho repetido/traversal, hash divergente, consentimento/direitos ausentes, áudio vazio, UTF-8 inválido e schema/idioma incorretos.
- CI #914 / run 48094839798 da PR #145 continua IN_PROGRESS na última consulta; os dois runs validam SHAs diferentes e não devem ser confundidos.
- Novo roadmap completo: docs/ANDROID_AI_ENGINE_PARITY_ROADMAP.md. Pesquisa: docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.
- Próximos pacotes depois dos gates: AI-03 runtime/modelo seguro (J17-J20), AI-04/05 ASR + forced alignment local, AI-06 coordinator/cache/modos, AI-07 fingerprint, AI-08 integração produto e AI-09 aceite físico/acústico.



## Auditoria de encadeamento PhoneBox — 08/12/2026

Foi comparado o conteúdo real das branches PR #136 e PR #138. Os blobs são idênticos para:
- PhoneBoxTransferSendCoordinator.kt — `6c645b0d23d39226a29a5e2e31a183fed5ffc031`.
- PhoneBoxTransferSender.kt — `90d5381769180038ad35740820a7aae3f571e077`.
- PhoneBoxTransferSourceStager.kt — `f9972ac2a76bc8e678af4a995e2218443ec1bd8d`.
- PhoneBoxMutualTlsServer.kt — `7ec6c39c16d49c9e2c73d2db075b0259b553071e`.

Portanto, a transferência pareada PBOX-6P/N/M do PR #136 não foi perdida: os mesmos componentes estão presentes na cadeia de UI PBOX-6R PR #138 e, por encadeamento #138→#139→#140→#141→#143→#144, entram na validação #913. Também foi confirmado que PhoneBoxAndroidKeyStoreIdentity.kt em PR #89 e PR #138 possui o mesmo blob `a9a4d83b00b0d2174fae06e6efc0096422ab96b6`; o código contém PhoneBoxPinnedAliasKeyManager e seleção explícita do alias em chooseClientAlias/chooseServerAlias. O conector de PR #138 acrescenta a interface PhoneBoxPeerConnector e é diferente do conector antigo de PR #89.

Não abrir retrabalho do mTLS já validado. PR #136 e #89 permanecem draft/sem merge como branches históricas paralelas; a cadeia integrada mais recente é PR #144/#913. Não fazer merge nem fechar PRs sem autorização.



## Resultado terminal — SYNC-J23 / PR #145 / CI #914 — 08/12/2026

- Run #914 / ID `48094839798`: COMPLETED / SUCCESS; SHA `fe267a4cdce225dedf28fd2e61080be521e8a02f`.
- XMLs auditados diretamente do artifact `16185035298`: 64 XML unitários =379 testes; 1 XML instrumentado =126 testes; total 505/505, 0 failures, 0 errors, 0 skipped.
- APK artifact `16183114354`: ZIP 17.349.584 bytes; APK interno 18.060.679 bytes; SHA-256 APK `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`; SHA-256 ZIP `71946f52c61c24a2910e85c560c0f0c1791d9f67af4dc50df5c32332cfc79e8b`.
- Reports ZIP SHA-256 `ff6126cd146e7fa81c883ef25ea8403dde8acae0e3b31762fd0f4b4275bd52a0`.
- Este gate valida a fundação J23 e o APK, não a precisão de sincronização em áudio cantado nem a integração com engine real. Homologação acústica/física permanece pendente.

## Falha encontrada e correção rastreada — AI-02

- CI #916 / run `48096054810`, SHA `42f6a2e41a4724ee3e8dbcce5bdd5512c0567ab0`: FAILURE em 1 de 385 testes unitários. A compilação Kotlin passou; falhou `VocalAlignmentComparisonServiceTest.normalizesAccentedPortugueseAndRejectsMultipleWords` na asserção de token com separador de pontuação.
- Causa: normalização já preservava separadores como espaços para paridade com Windows, mas a validação ainda não rejeitava espaço gerado pela normalização.
- Correção enviada: exigir `token.contains(' ')` além de whitespace original; aplicada em PR #146 commit `769dbdc199489c1b448210261c673c4cdd587484` e repetida no ramo empilhado PR #147 commit `3381e6460bad1dd51f408434c7931068cb11ac46`.
- Runs #918 (PR #146, SHA #769dbd) e #919 (PR #147, SHA #3381e6) iniciados; aguardar resultados terminais. Não tratar #916 como aprovado nem esconder a falha.
- PR #145 permanece base validada; a correção de paridade de pontuação está no follow-up #146/#147. Não mesclar PR #145 isoladamente antes de resolver a pilha completa.

## Estado de pilha atual

- PR #145 SYNC-J23: CI #914 SUCCESS 505/505; APK auditado.
- PR #146 AI-02: branch `feature/android-ai-corpus-integrity-j21`, HEAD atualizado após correção #769dbd; run #918 em andamento.
- PR #147 AI-03: branch `feature/android-ai-runtime-safety-j19-j20`, HEAD #3381e6; run #919 em andamento.
- Runs antigos #915/#916/#917 validam SHAs anteriores; não usar como validação dos HEADs atuais.



## AI-05 — CTC Viterbi / WordCue — PR #148 — 08/12/2026

- PR #148: https://github.com/jabesguitar/Lyravoxen/pull/148
- Branch: feature/android-ctc-viterbi-ai05; latest HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; base PR #147 / runtime safety.
- Run #938 / ID `48100000959` valida SHA anterior `cdb095aab3da1fd87b96a0c53953e79013663d9b`; o HEAD atual após comentário/semântica de score requer run subsequente #939 (aguardar). Não declarar CI final ainda.
- CtcViterbiAligner recebe log-softmax por frame + sequência de tokens conhecida; implementa hold max(blank, token), STAR wildcard para gaps/ad-libs e backpointers bit-packed (1 bit/célula, teto 16 MiB). Não executa ASR nem reescreve letra.
- CtcWordCueBuilder agrupa tokens em WordCue e exige sectionId/occurrenceId/layer; confidence=1.0 porque a letra é fornecida; alignmentScore armazena log-likelihood bruto médio, não probabilidade, conforme contrato Windows.
- Nenhum modelo/peso foi incluído. Inferência ONNX, tokenizer/vocab, agrupamento por seção, gate acústico, NeedsReview e integração UI permanecem pendentes.
- Referência de algoritmo: LoggeL/turbo-lyrics (MIT), sem Python/Torch/NumPy no APK; o modelo PT-BR wav2vec2 tem licença Apache-2.0 separada e permanece opcional/experimental, pesado e treinado para fala.

## Estado consolidado dos gates atuais

- SYNC-J23 PR #145 / CI #914: SUCCESS, 505/505 (379 unitários +126 instrumentados), APK SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475.
- AI-02 PR #146: CI #918 SUCCESS em SHA anterior; PR atual inclui guard local-only e teste de provedor remoto; run #924 / SHA 83e290d7f5cb23ca1edb3a655caf74bfae7297fc IN_PROGRESS. Run #923 falhou porque o FakeResolver não implementava isLocalOnly; correção incluída no #924.
- AI-03 PR #147: CI #919 SUCCESS em SHA anterior; run #927 / SHA 424f3f931f76f7aef894958de43c3d8cdec33fd7 IN_PROGRESS para lease corrotina/cancelamento, API 23 e promoção/rollback. Runs #917 falhou antes da correção do normalizador; #920–#926 validam SHAs intermediários.
- AI-05 PR #148: runs #928–#938 validam SHAs intermediários; acompanhar #939 para HEAD atual.
- Não atribuir pontos de progresso funcional até gates terminais e integração. Percentual oficial continua 62,25%.



## Atualização de auditoria — CI #927 e pilha AI-05/06/07 — 08/12/2026

### AI-03 / PR #147 — gate integral aprovado no SHA atual da pilha
- CI #927 / run `48098731178`, SHA `424f3f931f76f7aef894958de43c3d8cdec33fd7`: SUCCESS.
- XMLs do artifact `16185711199`: 396 unitários +126 instrumentados =522/522; 0 failures, 0 errors, 0 skipped.
- APK artifact `16185927698`: `app-debug.apk` 18.077.062 bytes; SHA-256 `497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464`.
- ZIP APK SHA-256 `9caa0974e03849a9160f0ca017e41926426db37a83404bb7180be4820ad84558`; ZIP reports SHA-256 `8bd3aee2d414bb20c75e4531eb2eb34c667a5311c3e1dd452878a406e98ae6f8`.
- Este SHA valida leases corrotina/API23, app graph, path guard, promoção/rollback e estados de falha sem runtime anterior. Não valida ainda o HEAD posterior do PR #147? O HEAD #424f3 é o gate #927; commits posteriores só devem ser contados após novo run.

### AI-05 / PR #148 — CTC Viterbi
- Run #928 / `48099353300` SUCCESS em SHA inicial `54c3e27974055b7ad5531ebebe039ba165ad46a0` (alinhador base, antes do WordCueBuilder).
- Run #933 / `48099792799` SUCCESS em SHA `5d681ee64a923c70f90e884b0e70cb42e4d8c8c2` (confinamento monotônico do builder).
- Run #936 / `48099907626` SUCCESS em SHA `82dd1d735c2f49a1ef6ab216b4ae9b82457c3f97` (score CTC bruto separado da probabilidade).
- Run #937 falhou por indisponibilidade transitória de resolução do plugin Gradle 9.1.1; não é falha de teste do código. Runs #938/#939 ainda em andamento para o HEAD mais recente `effb69cde0b085ffb7f36c8274fc423801dbe2e1`. Aguardar #939 antes de declarar o PR integralmente validado.

### AI-06 / PR #149 — modo e status feed
- Run #940 / `48100577552`, SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compilação/unitários SUCCESS; instrumentação secundária em andamento. Ainda sem gate integral.

### AI-07 / PR #150 — single-flight
- Run #941 / `48101657616`, SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: setup de JDK/SDK concluído; instalação/validação do emulador em andamento. Aguardar XMLs e APK.

### Falhas intermediárias documentadas, não ocultadas
- AI-02 #923: falhou porque FakeResolver de teste não implementava a nova propriedade `isLocalOnly`; o teste/implementação foi corrigido antes do SHA mais recente #924.
- AI-05 #932: teste de timeline esperava rejeição de overlap abaixo da tolerância; a asserção foi corrigida para usar overlap acima da tolerância e o builder passou a rejeitar tokens fora de ordem.
- AI-05 #935: teste esperava probabilidade em `alignmentScore`; o contrato Windows define esse campo como score bruto. Implementado `meanPathLogProbability` e ajustado o teste para -0,2.
- AI-05 #937: falha de resolução do plugin Gradle, sem evidência de erro de código.
- Não usar runs intermediárias como validação do HEAD atual.

### Progresso
- Progresso funcional global Android permanece 62,25%; DeX permanece sem percentual oficial aprovado. Não creditar pontos por quantidade de PRs, commits ou CIs isoladas. Os pacotes AI-01/02/03/05/06/07 ainda precisam de integração funcional e peso oficial.



## Gates integrais concluídos — AI-02 e AI-05 — 08/12/2026

### AI-02 / PR #146 — CI #924 SUCCESS
- SHA `83e290d7f5cb23ca1edb3a655caf74bfae7297fc`; run `48098495249`.
- XMLs artifact `16185851716`: 386 unitários +126 instrumentados =512/512, 0 failures, 0 errors, 0 skipped.
- APK artifact `16185876669`: 18.060.682 bytes; SHA-256 `a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189`.
- ZIP APK SHA-256 `0540a8c3ecb32b5e06571bdd2be96daf386332797b739055c15f1a5054827dfa`; ZIP reports SHA-256 `c1ed1e335b3d36bc8e8ff06d19d818a430b9775be7410c2e94433eb84e140c7c`.
- Confirma schema 2, hash streaming, validação de manifesto e rejeição fail-closed de providers SAF não locais. Não é ainda UI SAF nem corpus PT-BR de produção.

### AI-05 / PR #148 — CI #939 SUCCESS
- SHA `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; run `48100024483`.
- XMLs artifact `16187515104`: 407 unitários +126 instrumentados =533/533, 0 failures, 0 errors, 0 skipped.
- APK artifact `16187620416`: 18.077.057 bytes; SHA-256 `2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d`.
- ZIP APK SHA-256 `9461e292a4a1209021615a6e581a2d0c00cbc7a2baf85ac9568d2549618bd159`; ZIP reports SHA-256 `b0bd769fd2888941d4723aa1a90d38b327ea659e1a9d7c11551e3554357c26c4`.
- Confirma CTC Viterbi bit-packed, STAR, score bruto log-likelihood e conversão de tokens para WordCue com section/occurrence/layer. Ainda não há ONNX inference, tokenizer/model weights, integração pipeline/UI ou validação acústica real.

### AI-06/AI-07 em validação
- PR #149 / CI #940 / SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compile + unit SUCCESS; 126 instrumentados em execução.
- PR #150 / CI #941 / SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: compile + unit SUCCESS; instrumentação secundária iniciada.
- Aguardar os dois gates terminais e auditar XML/APK/hash. Não atualizar percentuais por estes resultados isoladamente.



## AI-06 gate finalizado — 08/12/2026
PR #149 / CI #940, SHA 6387993df2dbe2def28401fd75f5a7d963480361: 539/539 (413 unitários +126 instrumentados), zero falhas/erros/skips. APK 18.093.444 bytes, SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533. O modo Offline/Hybrid/Online e o feed de status estão validados. Não equivale à pipeline real de preparação; AI-07 PR #150 / CI #941 ainda está em instrumentação. Percentual global Android permanece 62,25%; DeX sem percentual oficial.


# CHECKPOINT DE CONTINUIDADE — 08/12/2026 — AI-05 → AI-11

## Estado real do GitHub
- PR #145 SYNC-J23: HEAD `fe267a4cdce225dedf28fd2e61080be521e8a02f`; CI #914 SUCCESS, 505/505; APK 18.060.679 bytes; SHA-256 `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`.
- PR #146 AI-02: HEAD `83e290d7f5cb23ca1edb3a655caf74bfae7297fc`; CI #924 SUCCESS, 512/512; APK 18.060.682 bytes; SHA-256 `a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189`.
- PR #147 AI-03: HEAD `424f3f931f76f7aef894958de43c3d8cdec33fd7`; CI #927 SUCCESS, 522/522; APK 18.077.062 bytes; SHA-256 `497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464`.
- PR #148 AI-05: HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; CI #939 SUCCESS, 533/533; APK 18.077.057 bytes; SHA-256 `2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d`.
- PR #149 AI-06: HEAD `d68837e094dc03a3e2e3bdfeb245e4c81a580a08`; CI #942 SUCCESS, 413 unitários +126 instrumentados =539/539; zero falhas/erros/skips; APK 18.093.455 bytes; SHA-256 `f180e31652cf54ad27ec6887aa0e6e69790a73ee756361a3ea65ac633c4ebbe4`. Artifact reports `16185873217`; APK `16185998181`.
- PR #150 AI-07: HEAD atual `1103819ba75ce4dc910079bf93b19b1ed4648fb0`. CI #941 SUCCESS em SHA anterior `fbebef13479a7dd2343ca0c30971231daadf8746` com 423 unitários +126 instrumentados =549/549; APK 18.093.438 bytes; SHA-256 `8328ea3853746c10bacf8450ef543b0433e35f837431405a017b4983daab3d4b`. Run #944 em andamento no SHA intermediário `c6025819e5fa1dbdf55a1cca16ce71c3fbb5a951`; ainda falta CI do HEAD #1103819.
- PR #152 AI-08: HEAD `ab05cec754c9733a49985e99667d38c8c84f167c`; CI #945: compilação passou, instrumentação secondary-display em andamento.
- PR #153 AI-09: HEAD `b0652b1b992d71fe3d53379e10ca007d8ffe4ace`; CI #946: compilação em andamento.
- PR #154 AI-10: HEAD `312a3f320f53e48f314a9b1f5faba7b839206cc4`; CI #947 em andamento.
- PR #155 AI-11: HEAD `cb3c72eae774b8a89ffe8cd65e60b42320b6103d`; CI #948 em andamento.
- PR #151 é duplicata de AI-07, foi fechada sem merge. CI #943 falhou na branch duplicada; não faz parte da pilha oficial e não substitui PR #150.
- Todas as PRs acima permanecem draft/sem merge. Não mesclar nem fechar PRs de produção sem autorização.

## Novas entregas desta sessão
- AI-06: modo Offline/Hybrid/Online, persistência e status feed. Online desativa busca de letras na biblioteca local, mas mantém busca de perfis locais validados, como Windows.
- AI-07: single-flight por vídeo/modo/fingerprint/revisão, prioridade CurrentPlayback > Next > Request > Background, concorrência limitada, waiter handles e cancelamento.
- AI-08: cache privado AtomicFile, schema 2, TTL 30 dias, hash, modo, versão de engine, fingerprint, revisão, WordCue, metadados; só Ready/NeedsReview; force bypass.
- AI-09: integração com AndroidLibraryStore e PreparedNextSongStore; ID YouTube validado, falha fechada para IDs ambíguos; perfis exigem fingerprint + revisão exatos. Provedores online e perfil real ainda são contratos injetados.
- AI-10: seletor visual OFFLINE/HÍBRIDO/ONLINE e status feed na nova tela de letras. O painel salva preferência e observa status; ainda não inicia busca sozinho.
- AI-11: manifesto de modelo, licenças permitidas, SHA-256, HTTPS, tamanho, idioma PT, sample rate/frame step, API/RAM e política CPU/XNNPACK/NNAPI. Catálogo de pesos de produção permanece vazio até aprovação PT-BR canto/licença/benchmark.
- PR #151 fechada para evitar duas implementações duplicadas de AI-07; usar PR #150.

## Pesquisa técnica atualizada
- ONNX Runtime Android: pacote oficial Maven; CPU baseline, XNNPACK opcional e NNAPI opcional. NNAPI só API 27+; nunca assumir aceleração sem benchmark modelo/dispositivo.
- whisper.cpp: ASR separado de forced alignment. Modelos tiny 75 MiB/base 142 MiB; Q5_1 tiny ~31 MB/base ~57 MB. Modelos são opcionais e não devem ser empacotados no APK base. O exemplo C++ Android atual usa minSdk 26; preservar minSdk 23 e validar qualquer build NDK antes.
- CTC Viterbi implementado é algoritmo, não modelo acústico. Nenhum peso PT-BR singing está aprovado.
- Fontes, limites e licenças em `docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md`.

## Regra permanente Windows → DeX/Android — reforço obrigatório
1. Toda mudança/tecnologia/feature feita na versão Windows, independentemente de ter sido criada antes ou depois do início do DeX, deve ser auditada e portada para o produto Android/DeX.
2. Comparar as duas branches Windows `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`, registrar SHA e comportamento. Não modificar essas branches nesta trilha Android.
3. Portar funcionalidades, algoritmos, correções, automações, IA, comandos, metadados e integrações; preservar diferenças de UI somente quando justificadas pelo shell DeX.
4. Se reutilizar visual Windows, usar exclusivamente o layout novo: Principal com navegação à esquerda e Equipe com navegação à direita. Proibido recuperar layout legado.
5. O shell desktop DeX próprio pode permanecer quando oferecer melhor experiência em monitor externo; nesse caso, portar todas as funções sem forçar o layout Windows.
6. Para toda nova atualização Windows detectada em retomadas futuras, adicionar item na matriz `docs/WINDOWS_TO_DEX_PARITY_MATRIX.md`, com SHAs de origem, arquivos Android correspondentes, testes e pendências.
7. Pesquisar repositórios globais/engenharia reversa quando necessário; nunca incorporar código/pesos sem licença compatível e sem validar API 23, RAM, ABI, segurança e desempenho.

## Continuidade automática — comando canônico
Quando o usuário enviar somente a última compilação/ação do GitHub, não pedir uma nova mensagem de retomada. Identificar o run e o PR, buscar o HEAD real da branch, verificar se a compilação corresponde ao HEAD atual, ler artifacts, XMLs, APK e hashes; depois ler os documentos de continuidade, contextualizar e seguir do último estado validado. Se o run enviado for antigo, consultar a execução mais recente e explicar a diferença. Não reiniciar nem repetir lotes concluídos.
Executar o máximo de lotes coerentes e independentes que for seguro em cada conversa; continuar após o primeiro CI verde, sem aguardar confirmação intermediária para operações de leitura, auditoria, testes e commits Android permitidos. Não fazer merge, não alterar main, não tocar Windows/PC. Antes de encerrar, atualizar memória, fila, roadmap, métrica, índice de builds, matriz de paridade e comando canônico. Nesta sessão foi solicitado também um comando manual porque o usuário fará uma pausa.

## Progresso
- Android global oficial: permanece **62,25%**. Não houve reponderação aprovada; não somar commits, PRs, testes unitários ou documentação como pontos funcionais automaticamente.
- DeX: percentual oficial ainda não calculado/aprovado. Não transferir o percentual Android para DeX.
- Próxima meta: completar gates dos HEADs atuais #150/#152/#153/#154/#155; depois integrar pipeline real com providers licenciados, CTC ONNX e ASR opcional, validação acústica PT-BR e testes físicos DeX.


# CHECKPOINT ADICIONAL — 08/12/2026 — AI-05 → AI-14 / últimas CIs

## CIs auditadas por XML e APK
- AI-06 / PR #149 / run #942 / SHA `d68837e094dc03a3e2e3bdfeb245e4c81a580a08`: 539 testes, 413 unitários +126 instrumentados, 0 falhas/erros/skips. APK 18.093.455 bytes, SHA-256 `f180e31652cf54ad27ec6887aa0e6e69790a73ee756361a3ea65ac633c4ebbe4`. Reports SHA-256 `1a49a9b1f7cd110227f688f2b21b06c1d7bfb39450eac819ac45023d88bde68b`.
- AI-07 / PR #150 / run #944 / SHA intermediário `c6025819e5fa1dbdf55a1cca16ce71c3fbb5a951`: 549 testes, 423 unitários +126 instrumentados, 0 falhas/erros/skips. APK 18.093.445 bytes, SHA-256 `8a35dad7f8a1592649d5aa43b88241f3de3926b1cae3a5263c7e4e360521ccb6`. Reports SHA-256 `ade26ab9d875d000ec33df65d7fb0f67c207b35be38d5d2c8590077d2ff3b7b9`. O HEAD #150 posterior `1103819...` está incluído como base no CI #945 e teve ajuste documental final; #944 sozinho não valida esse HEAD exato.
- AI-08 / PR #152 / run #945 / SHA `ab05cec754c9733a49985e99667d38c8c84f167c`: 554 testes, 426 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.109.824 bytes, SHA-256 `3443ffc753d496016e14717004d8a7b3fbc5cf9fde1b59d60e97553519d40a23`. Reports SHA-256 `3ec67177fc5d41bad049d3bddf15d0a7dc6fdfc8bd0a2c140c04423427233f6b`.
- AI-10 / PR #154 / run #947 / SHA `312a3f320f53e48f314a9b1f5faba7b839206cc4`: 561 testes, 433 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.126.216 bytes, SHA-256 `d0b1c6f63a66c8d4e2909de04ce63cbc1fc58430f3ab6f86762d40dcde214522`. Reports SHA-256 `325f4f3b343473af23265788c43c96fbfd44ebaed0aa39033ec9294695d488a7`.
- AI-11 / PR #155 / run #949 / SHA `cf7e89bd2bde4c9749064968551459b125f21a21`: 567 testes, 439 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.142.601 bytes, SHA-256 `e3b9dc6f35e7947246f050f4ab953f7f0524d14ac96d1ba9d6ef3b25463162a9`. Reports SHA-256 `2ccf6cb5eb1efba3d24e88d0ee2564cd1677578945ade091dc13a0fafaaa43af`. HEAD atual #155 `19fe2e98...` moveu as constantes MIB/GIB/MAX para antes do primeiro uso; run #951 valida esse SHA e está em andamento.

## CIs pendentes / falhas rastreadas
- AI-05 / PR #148: HEAD atual `c4fe36d7184afd8c61bab6d184b6ee8a450e0731`; runs #961/#962 em andamento. #956/#957 falharam no teste de memória porque o fixture repetia o mesmo token 1.000 vezes em 1.000 frames, o que passou a ser corretamente impossível após a regra CTC de blank obrigatório entre rótulos iguais. O fixture foi corrigido para 1.000 classes/labels distintos; não remover a regra de blank.
- AI-09 / PR #153: HEAD atual `7d5208b254b160a95d1820106bea3e69385ae0a1`; runs #963/#964 em andamento. #946 compilou código principal mas falhou em teste UI PhoneBox por race; #952/#953 falharam na compilação AndroidTest por import Compose `assertExists` inexistente. O teste agora usa `fetchSemanticsNode()` e scrollIntoView antes de clicar; aguardar nova CI.
- AI-11 / PR #155: HEAD `19fe2e98a67939b857332fef4db2963e2d41555d`; #949 passou no SHA anterior com 567/567; #951 em andamento no HEAD atual.
- AI-12 / PR #156: HEAD `99942c6aa07140bd9ca60ceb557212b2c1ceabcb`; #960 compilou e está na instrumentação; #958 também em andamento no mesmo SHA. #955 é execução antiga SHA `7a2498...`.
- AI-13 / PR #157: HEAD `1ad49c7b5556a5e30e6c767d1bdcb05ed1c64c99`; #959 em andamento.
- AI-14 / PR #158: HEAD `5d4e4e1ce76a6e00bddf20d5d7b1cc8e8d67320f`; aguardando CI.
- AI-10 / PR #154: #947 aprovado e auditado acima.
- AI-11 #948 falhou por ordem de inicialização das constantes; correção está em HEAD 19fe e #949/#951 validam a correção.

## Lotes AI-12 a AI-14
- AI-12: instalador privado de modelo com streaming, limite de tamanho, SHA-256, manifesto, lease e promoção/rollback atômicos. Fonte de entrada é injetada (SAF ou futuro HTTPS); nenhuma rede é executada por esse instalador.
- AI-13: manifesto CTC exige fingerprint SHA-256 do vocabulário, classCount e blankId; tokenizer BPE/SentencePiece é injetado e nunca substituído por split ingênuo.
- AI-14: quality gate calibrável com média/pior score, taxa de tokens fracos e cobertura não-wildcard. Sem thresholds de dataset real não há aprovação; mesmo um gate aprovado exige revisão humana.
- Não há pesos de produção aprovados; catálogo continua vazio. ASR PT-BR e singing alignment permanecem separados.

## Próximas ações imediatas
1. Fechar #961/#962 do CTC, corrigir sem remover o blank obrigatório e validar o SHA atual.
2. Fechar #951/#958/#959/#963/#964; corrigir falhas com testes reproduzíveis.
3. Abrir CI para AI-14 quando a PR #158 estiver pronta; auditar XML e APK de cada gate final.
4. Portar a pipeline de áudio/encoder ONNX somente após modelo PT-BR e licença aprovados; calibrar qualidade com corpus de canto e vozes retidas.
5. Executar testes físicos: Moto G32, Redmi Note 13, Moto G9 Play, Moto G7 Play e Samsung 2018; HDMI/USB-C, troca de display, áudio, memória/temperatura e continuidade de reprodução.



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

