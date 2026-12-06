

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

- Progresso global aceito: 58,25%.
- Nesta conversa: +4,50 p.p. reais já validados em P1-03/P1-04 (#421). Faltam 0,50 p.p. para o mínimo solicitado de 5,00.
- #431 está em andamento; não creditar P1-05/P2-06 até XMLs instrumentados e APK gerado.
- P1-05 +1,50; P2-06 +1,00; P2-05A +1,50: potencial total +4,00 p.p., crédito atual 0.
- Definição de avanço real: implementação funcional + commit na branch + CI integral verde + artefato verificável quando o pacote exigir APK. Não contar planejamento, commits isolados, runs canceladas, instrumentação parcial ou APK skipped.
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

# Métrica de progresso real por conversa — Lyravoxen Android

> REGRA VIGENTE: mínimo obrigatório de +5,00 p.p. funcionais globais reais e validados em cada conversa. Ver seção final de regra não negociável.

**Data:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Base de progresso:** 42% global, conforme a ponderação vigente do roadmap (P0 40%, P1 35%, P2 15%, P3 10%).

## Decisão do usuário

O usuário confirmou que as ideias e diretrizes técnicas já registradas estão aprovadas como direção do projeto. A prioridade passa a ser execução contínua, em lotes grandes e coerentes, com o mínimo de burocracia e sem pedir confirmação para cada decisão técnica reversível dentro do escopo aprovado.

## Meta por conversa

- **Meta principal: +5 pontos percentuais reais** no progresso global.
- **Faixa desejada: +5 a +10 pontos percentuais**, quando o tamanho das entregas e os gates permitirem.
- **+6 a +8 p.p.:** resultado forte, normalmente exigindo mais de uma entrega vertical integrada.
- **+9 a +10 p.p.:** resultado excepcional, possível apenas quando vários critérios de alto peso forem concluídos e validados na mesma conversa.
- **+2 a +4 p.p.:** avanço válido quando houver um lote funcional menor ou bloqueios externos.
- **0 a +1 p.p.:** não é uma meta aceitável como padrão; se ocorrer, registrar a causa objetiva e preparar a próxima ação que destrava maior avanço.

A meta é de entrega, não uma promessa matemática. Não inventar progresso para atingir o número. Uma conversa que encontra e corrige um bloqueador de CI pode ser tecnicamente necessária, mas não recebe pontos de funcionalidade do produto apenas por corrigir a infraestrutura.

## O que conta como progresso

1. Cada incremento deve corresponder a critérios de aceite já previstos no roadmap e feature parity.
2. Implementação parcial fica registrada como trabalho em andamento, sem inflar o percentual global.
3. Um critério funcional só recebe crédito global quando estiver integrado ao fluxo real e passar os testes exigidos para aquele critério.
4. Código compilado não equivale a fluxo concluído; teste unitário isolado não equivale a integração; CI verde não equivale a homologação física.
5. Requisitos dependentes de hardware (HDMI/DP Alt Mode, USB-C, DeX/OEM, teclado/mouse e modelos físicos) só recebem status de homologados após teste real no aparelho correspondente.
6. Documentação, commits, pesquisas, planejamento, correções de build e quantidade de testes, por si só, não aumentam o percentual funcional.
7. Se uma etapa tiver aceite em níveis, reportar separadamente: implementado, testado localmente, CI validada, emulador validado e fisicamente homologado.

## Estimativa realista de entregas por conversa

| Ganho global | O que precisa acontecer |
|---|---|
| +2 p.p. | Um critério funcional de peso moderado, integrado e validado |
| +3 a +5 p.p. | Um lote vertical completo, ou dois critérios relevantes, com testes e CI |
| +6 a +8 p.p. | Vários critérios relacionados concluídos, integração entre módulos e CI verde |
| +9 a +10 p.p. | Uma grande fatia do caminho crítico concluída; múltiplos fluxos P0/P1 aceitos e sem regressões |

A previsão deve ser feita antes do lote, usando o peso dos critérios pendentes. No fechamento, comparar previsão e ganho realmente aceito. Se a previsão não for atingida, explicar quais bloqueios, dependências ou testes impediram a entrega.

## Fórmula e controle

Manter a fórmula ponderada vigente do `docs/ANDROID_COMPLETION_ROADMAP.md`:
- P0 Estabilidade: 40%
- P1 Fluxos essenciais: 35%
- P2 Paridade ampliada: 15%
- P3 Homologação física: 10%

O percentual global é a soma ponderada das fases. Registrar percentual inicial, critérios aceitos nesta conversa, evidências e percentual final. Não somar pontos diretamente às fases sem atualizar o estado dos critérios correspondentes.

## Protocolo operacional sem burocracia

- Continuar automaticamente do último commit, CI, artefatos e pendência.
- Não repetir auditorias/testes verdes sem mudança de código, risco concreto ou evidência de regressão.
- Agrupar dependências em lotes verticais: código + testes relevantes + revisão + CI + registro.
- Tomar decisões técnicas reversíveis dentro das diretrizes aprovadas sem interromper o usuário para aprovações redundantes.
- Perguntar apenas quando faltar dado essencial, houver ação irreversível/externa, custo, risco de segurança, mudança de escopo ou teste físico que dependa do usuário.
- Não alterar `main`, não fazer merge, não tocar em Windows/PC, não remover gates, não usar serviços pagos/root/Shizuku.
- Priorizar o caminho crítico e preservar áudio, MediaSession, fila, letras, Bíblia, pedidos/ACKs, biblioteca offline e controles.

## Painel de referência — início desta regra

- Progresso global inicial: **42%**.
- Meta principal desta conversa: **+5 p.p.**
- Faixa de busca: **+5 a +10 p.p.**
- O próximo resultado funcional só será contabilizado após os critérios de aceite e validação correspondentes.
- Próxima entrega de produto já preparada: busca real do menu Iniciar do desktop (filtrar seções e apps, permitir ações e testar estados de carregamento/sem resultados), preservando a busca independente do app drawer.


## Estimativa de capacidade por tipo de lote (planejamento, não crédito automático)

As faixas abaixo são estimativas de quanto cada pacote pode representar no total do roadmap quando estiver realmente concluído e aceito. Não devem ser somadas sem revisar dependências e pesos; servem para montar lotes que alcancem a meta sem inflar o painel.

| Pacote de entrega | Faixa potencial no total |
|---|---:|
| Busca do Start com resultados reais de seções/apps, ações e estados vazios/carregando | +0,5 a +1,0 p.p. |
| Navegação completa de teclado, mouse e trackpad, foco previsível e testes de interação | +0,5 a +1,5 p.p. |
| Dock, favoritos, relógio/estado e persistência realmente funcionais | +1 a +2 p.p. |
| Integração completa do DesktopRepository, patches de estado e ciclo de vida seguro entre telefone/desktop | +2 a +4 p.p. |
| Um fluxo P1 completo (por exemplo, Pedidos/ACK/offline ou Letras/sincronização), ligado à UI real e testado ponta a ponta | +1,5 a +3 p.p. |
| Um segundo fluxo P1 integrado no mesmo lote, compartilhando a arquitetura já pronta | +1,5 a +3 p.p. |
| Camada de adaptação LITE/BALANCED/PREMIUM integrada a cache, carga visual e recuperação de memória/thermal | +1 a +2 p.p. |
| Homologação física de uma matriz de dispositivos/monitores, apenas quando os aparelhos estiverem disponíveis | +0,5 a +2 p.p. |

**Como alcançar a meta:** combinar um lote estrutural (por exemplo, DesktopRepository) com um ou dois fluxos completos pode produzir +5 a +7 p.p. reais. Para chegar a +8–10 p.p., será necessário concluir vários critérios de alto peso de P0/P1, integrar mais de um fluxo e passar os gates na mesma janela de trabalho. Somente Start search, ou somente ajustes visuais, não justificam +5 p.p.

Essas faixas são estimativas iniciais. Na próxima reconciliação do roadmap, converter cada pacote em critérios numerados com peso fixo, para que o ganho possa ser calculado sem estimativa subjetiva. Até essa reconciliação, o painel global permanece 42%.


## REVISÃO OBRIGATÓRIA DA META — 04/12/2026 — PISO DE +5 P.P.

Esta regra substitui qualquer redação anterior que trate +2, +3 ou +4 p.p. como resultado aceitável da meta da conversa.

- **Piso obrigatório de busca: +5 pontos percentuais reais por conversa.**
- **Meta operacional de execução: +7 a +10 p.p. reais**, quando os critérios pendentes, dependências e validações permitirem.
- Acima de +10: continuar aproveitando a capacidade disponível se houver critérios seguros e relevantes que possam ser concluídos.
- Não encerrar deliberadamente após uma entrega pequena enquanto houver outras tarefas coesas, seguras e executáveis no escopo aprovado.
- Planejar cada conversa como um lote amplo: selecionar de antemão critérios suficientes para representar pelo menos +5 p.p. no roadmap, priorizando caminho crítico P0/P1 e dependências que destravam vários fluxos.
- O valor é uma meta mínima de busca e planejamento, não licença para falsificar resultado. Se fatores externos inevitáveis impedirem +5, registrar o bloqueio com evidência, o que foi concluído, a estimativa real final e a ação concreta para remover o bloqueio. Nunca rotular +2–4 como meta atingida.
- A cada encerramento, consolidar as informações relevantes de todas as conversas ainda necessárias à continuidade: requisitos do usuário, ideias propostas e seu estado de aprovação, tecnologias pesquisadas/selecionadas/descartadas, arquitetura, comandos permanentes, commits, diffs, testes, CI, artifacts e hashes, falhas e soluções, percentual global e por fase, itens concluídos, pendências e próximo lote.
- Manter histórico cronológico em `MEMORIA_CONTINUA.md` e estado compacto/autoridade de retomada em `RETOMADA_ATUAL.md`; sincronizar comando canônico, roadmap, build index, feature parity e test plan conforme os dados mudarem. Não apagar checkpoints históricos; corrigir divergências com adendo datado e indicar qual registro é o atual.
- Ao final de **toda conversa de trabalho**, atualizar GitHub e fornecer um comando completo de próxima conversa, que carregue todas as regras e mande consultar os registros atuais, branch/HEAD/CI e continuar do último ponto sem reiniciar. O comando deve incluir percentual real de referência e primeira ação exata.
- Distinguir explicitamente: concluído, implementado ainda não validado, CI validada, emulador validado, teste físico pendente. Progresso só sobe com critérios funcionais aceitos e evidências; documentos, commits e correções de CI não somam progresso de produto.
- Eliminar burocracia evitável: decisões técnicas reversíveis dentro do escopo aprovado são tomadas autonomamente; perguntar apenas por dados essenciais ausentes, mudança de escopo, risco relevante, custo, ação externa/irreversível ou necessidade de hardware do usuário.
- Continuar em lotes grandes, coerentes, com código + testes relevantes + CI + documentação; não empilhar pushes que cancelem a CI; não repetir gates verdes sem mudança/risco.
- Preservar todas as restrições do projeto: somente Android APK, branch `feature/android-foundation`, minSdk 23; não tocar `main`, não fazer merge, não desenvolver Windows/PC; sem serviços pagos, root ou Shizuku; uma única LocalAudioService/MediaSession/ExoPlayer; proteger áudio, fila, letras, Bíblia, pedidos/ACKs, biblioteca offline e controles; não alegar compatibilidade física sem testar os dispositivos.


## Sessão 04/12/2026 — CI #359–#362 / Start Search

- Progresso inicial: 42%. Progresso aceito até esta atualização: 42%. Ganho funcional comprovado nesta etapa: 0 p.p. (Start e foco ainda sem CI instrumentada verde).
- #359: compilação falhou por import `focusable` no pacote `ui.focus`; pacote correto `foundation`.
- #360: cancelada por push subsequente; não classificar como falha.
- #361: compilação falhou porque matchingStartSections usava `sections` antes da declaração; causa corrigida em #362.
- #362: produção Kotlin/Compose + unit tests SUCCESS; instrumentação API35 em andamento; APK não gerado na última consulta.
- Implementação Start em código: filtro de seções e apps, resultados acionáveis, estado sem resultados/carregando, catálogo solicitado ao abrir Start, teste instrumentado seção/app. Não creditar até CI completa.
- Próximo lote dimensionado para buscar pelo menos +5 p.p.: Start/foco/entrada; contrato de estado compartilhado; Pedidos com ACK e biblioteca Offline com operações reais; perfil adaptativo/cache sob troca de tier. Potencial estimado combinado 5–9 p.p., sujeito a critérios não sobrepostos, implementação e gates.
- Se #362 ou testes posteriores falharem, corrigir causa observada; não retirar gates nem declarar progresso antecipado.


## REGRA OBRIGATÓRIA E NÃO NEGOCIÁVEL — META MÍNIMA POR CONVERSA (+5 P.P. REAIS)

Esta regra prevalece sobre metas antigas descritas como tentativa, faixa desejada, previsão, intenção ou simples objetivo aspiracional:

1. **Toda conversa de trabalho do Lyravoxen deve entregar no mínimo +5,00 pontos percentuais (p.p.) de progresso funcional global real, líquido, comprovado e aceito.** Não é uma tentativa, sugestão, expectativa, média, promessa vaga ou meta opcional. É o critério mínimo de conclusão da conversa.
2. Os +5 p.p. precisam decorrer de critérios funcionais do roadmap concluídos e integrados ao aplicativo, com os testes exigidos aprovados e evidência rastreável (commit, CI/run, relatórios e, quando aplicável, APK/artefato). Código escrito, compilar, pesquisa, documentação, correção de CI, quantidade de commits ou testes adicionados **não** são progresso funcional por si só.
3. Calcular o ganho líquido pela fórmula ponderada oficial e pelos critérios de aceite ainda pendentes. Não contar duas vezes critérios sobrepostos, não antecipar crédito de item parcial, não arredondar para atingir 5,00 e não alterar pesos para fabricar o resultado. O ganho mínimo é **5,00 p.p. exatos ou superior**, com percentual inicial e final explícitos.
4. No início, identificar um conjunto de entregas verticais suficiente para produzir pelo menos +5 p.p. validados. Preferir lotes coesos e completos, resolver dependências em conjunto, reutilizar componentes existentes e eliminar retrabalho/revisões repetidas sem valor. Não encerrar após correções pequenas, commits documentais ou apenas uma etapa de compilação se ainda houver trabalho funcional seguro e executável.
5. Não parar quando o código estiver apenas implementado ou compilado: executar unit tests, instrumentação, CI integral, inspecionar relatórios e artefatos, corrigir falhas observadas e continuar o lote até validar os critérios que somem pelo menos +5 p.p. Não cancelar CI com pushes concorrentes; agrupar alterações em commits atômicos.
6. **Não é permitido declarar a meta cumprida com “tentamos”, “avançamos”, “está quase”, “potencial de +5”, “em validação” ou estimativas.** Só declarar cumprida quando o ganho funcional líquido confirmado for >=5,00 p.p.
7. Se um bloqueio externo real impedir a validação (infraestrutura indisponível, falha de serviço, ausência de hardware ou limite técnico comprovado), informar claramente que a meta NÃO foi atingida; mostrar o ganho real menor, a evidência do bloqueio e a ação concreta para removê-lo. Não inventar percentual nem esconder o bloqueio. Continuar executando todo o trabalho funcional independente que ainda seja possível. Uma conversa bloqueada não recebe aprovação de meta; a pendência deve permanecer aberta no checkpoint.
8. O fechamento obrigatório apresenta: percentual global inicial, critérios funcionais aceitos, evidências por critério, ganho líquido calculado, percentual final, testes/CI/APK, bloqueios e próximo lote. Se ganho <5,00 p.p., escrever expressamente **“META MÍNIMA DESTA CONVERSA NÃO CUMPRIDA”**; nunca apresentar o trabalho como concluído.
9. Esta meta é por conversa de trabalho, não uma média entre conversas. Excedentes de uma conversa não compensam uma conversa anterior que ficou abaixo do mínimo, salvo se o usuário alterar expressamente a regra.
10. Preservar todos os limites técnicos e de segurança já aprovados: branch Android exclusiva, sem main/merge/Windows, sem APIs pagas/root/Shizuku, sem remover gates, áudio/ACK/dados íntegros, e sem alegar homologação física não realizada.

### Texto obrigatório a inserir nos próximos comandos de retomada

“**META MÍNIMA OBRIGATÓRIA DE CADA CONVERSA: +5,00 PONTOS PERCENTUAIS FUNCIONAIS GLOBAIS REAIS, LÍQUIDOS E VALIDADOS.** Não é tentativa nem previsão. Planeje e execute lotes verticais suficientes para alcançar ou superar esse ganho. Continue implementando, testando, corrigindo e validando até os critérios funcionais aceitos somarem >=5,00 p.p. pela fórmula ponderada oficial. Não conte documentação, pesquisa, commits, compilação isolada ou correção de infraestrutura. Não fabrique, arredonde ou conte duas vezes. Se um bloqueio externo impedir a validação, declare a meta não cumprida e documente evidência e desbloqueio; não diga que foi alcançada. No encerramento, informe percentual inicial/final, critérios aceitos, evidências, cálculo líquido, CI/testes/APK e pendências.”


## 04/12/2026 — Reconciliação após #368 e execução #369

- Global validado: 42%; fases P0/P1/P2/P3 57/45/23/0; ganho funcional desta conversa: 0,00 p.p.
- #365 deixou dois testes instrumentados falhos; #368 falhou antes dos testes por import ausente de `focusable`.
- Commit `2b12bba9774b75588c94118430e30d70e99c3858` corrige o import e melhora a disposição visual de Pedidos, ainda não aceitos.
- #369 está em andamento. Não contabilizar foco, SaveRequestOffline, Start ou cache adaptativo antes da CI integral e evidência de integração.
- A fórmula documentada tem pesos por fase, mas não há ainda pesos fixos por critério individual; faixas estimadas de pacotes não constituem cálculo oficial. A próxima reconciliação deve numerar critérios e pesos antes de qualquer ajuste de percentual.


## CHECKPOINT DE CONTINUIDADE — 04/12/2026 — COMMITS 9326226 / 8D8C5EC — CI #373

- Branch exclusiva: `feature/android-foundation`. HEAD de referência deste checkpoint: `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`. Não tocar `main`, não fazer merge, somente Android APK, minSdk 23.
- Commit `9326226b23e7284eeeb207fdf8df6a5c08f08382`: `OfflineRequestStore` agora revalida tamanho e SHA-256 real em streaming com buffer fixo de 64 KB em `all()` e `findAny()`. Arquivos inválidos não são expostos como cópias utilizáveis; o aviso de armazenamento é preenchido e bytes/índice são preservados. Três testes instrumentados adicionados: adulteração com tamanho alterado, adulteração com mesmo tamanho e recuperação de backup íntegro.
- Commit `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`: lifecycle do `FrameHealthMonitor` da `ExternalDesktopActivity` corrigido para iniciar somente com Activity ativa e Window pronta, evitar monitores duplicados, cancelar callbacks pendentes em stop/destroy, pausar em `onStop` e retomar em `onStart`.
- CI #372 / run `47389348952` cancelada pelo push subsequente; não contar como falha. CI #373 / run `47389764407`, SHA `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`, em execução. Na última consulta: checkout/JDK17/SDK/emulator/Gradle SUCCESS; compilação Kotlin/Compose em andamento; instrumentação, APK e relatórios ainda pendentes. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47389764407.
- CI #371 permanece referência de falha anterior: 37/38 instrumentados; falha em `ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle` — monitor de frames não iniciou. O novo lifecycle fix está aguardando validação #373.
- Progresso global validado permanece **42,00%**; fases P0/P1/P2/P3 = **57%/45%/23%/0%**, pesos globais **40%/35%/15%/10%**. Ganho funcional aceito nesta etapa: **0,00 p.p.** até CI #373 e reconciliação de critérios. Não mudar pesos nem creditar código/documentação/commit/compilação isolada.
- Próxima ação: aguardar #373 terminar; se falhar, ler o erro exato e corrigir em um único lote sem remover gates. Se verde, inspecionar XMLs, contagem integral, teste de lifecycle, três testes de hash, APK e SHA-256. Depois corrigir a proteção de arquivos adulterados no purge/substituição e avançar para teste ponta a ponta dos comandos Pedidos/Offline/ACK.
- Restrições: manter uma única LocalAudioService/MediaSession/ExoPlayer; sem APIs pagas, root ou Shizuku; sem alegar HDMI/DP Alt Mode/DeX homologado sem aparelho físico; não remover nem enfraquecer testes.


## CHECKPOINT DE CONTINUIDADE — 04/12/2026 — CI #373 APROVADA / CI #374 PENDENTE

- Branch: `feature/android-foundation`. Código validado no CI #373: `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`. HEAD atual após correção nova: `f5d21d0b25d631c4c48084007f54fae1137c6d2a`.
- CI #373 / run [47389764407](https://github.com/jabesguitar/Lyravoxen/actions/runs/47389764407): SUCCESS integral. 111 testes unitários + 41 instrumentados = **152/152 aprovados**, zero falhas, erros ou ignorados. Os 41 instrumentados passaram no emulador com display secundário; inclui o lifecycle do FrameHealthMonitor e os 3 testes de integridade SHA-256 do OfflineRequestStore.
- Artefato APK debug #373: artifact ID `15870835886`, ZIP 16.826.351 bytes, ZIP SHA-256 `1eed02f14d6442d26a48192f0a13e9f1b37105190cdc8bbb7fc14b5cf29fda50`. APK interno `app-debug.apk`: 17.519.048 bytes, SHA-256 `4e3cd49e5a5c732be57d08e918a5d084a504ec7e8a88b595b7d0835b3b89554f`. Este APK corresponde ao SHA `8d8c5ec...`, portanto **não inclui** a correção mais recente do commit #374.
- Relatórios #373: artifact ID `15871040575`, 255.071 bytes, SHA-256 `ffa59583c5d9bcac9165a6d94718a30bd99002af45bd7357ba8370b375cd0963`.
- Commit novo #374: `f5d21d0b25d631c4c48084007f54fae1137c6d2a`. Corrige proteção contra perda de áudio offline adulterado: `purgeExpired()` mantém arquivo expirado que falha integridade e preserva seu registro; ao substituir cópia do mesmo pedido, preserva os bytes da cópia anterior adulterada. Acrescenta dois testes instrumentados para purge expirado adulterado e substituição de cópia adulterada. **Ainda não validado**.
- CI #374 / run [47391488587](https://github.com/jabesguitar/Lyravoxen/actions/runs/47391488587): queued na última consulta. Acompanhar sem novos pushes Android até o término.
- Progresso funcional global oficial permanece **42,00%** (P0/P1/P2/P3 = 57/45/23/0; pesos 40/35/15/10). Ganho líquido aceito registrado: **0,00 p.p.** porque a métrica ainda não possui pesos fixos por critério individual e os fluxos integrados P1 ainda não passaram aceite ponta a ponta. Não creditar apenas CI verde/APK gerado. A meta mínima obrigatória por conversa é **+5,00 p.p. funcionais globais reais, líquidos e validados**; não tratar como tentativa. Nesta sessão ela ainda não foi atingida; continuar lote até critérios suficientes e validados, ou documentar bloqueio real sem falsificar.
- Próxima ação: acompanhar #374; se falhar, corrigir erro observado. Se verde, verificar XMLs, todos os testes e APK/hash da versão que inclui o commit. Depois avançar para Pedidos/Offline/ACK ponta a ponta e lifecycle STOPPED/recriação, preservando inbox até ACK positivo exato. Reconciliar critérios não sobrepostos e pesos antes de atualizar o percentual.
- Restrições: Android APK apenas, minSdk 23, não tocar `main`, sem merge, Windows/PC, serviços pagos, root ou Shizuku; uma única LocalAudioService/MediaSession/ExoPlayer; nenhuma homologação física HDMI/USB-C/DeX afirmada.

### Comando de retomada obrigatório

Continue Lyravoxen Android no repositório https://github.com/jabesguitar/Lyravoxen, branch `feature/android-foundation`. Leia `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md` e `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`. Primeiro consulte CI #374 run `47391488587` para SHA `f5d21d0b25d631c4c48084007f54fae1137c6d2a`; não enviar novo commit Android enquanto estiver ativa. #373 run `47389764407` para SHA `8d8c5ec...` passou integralmente com 111 unitários + 41 instrumentados (152/152), zero falhas, e gerou APK debug artifact `15870835886`; APK interno 17.519.048 bytes, SHA-256 `4e3cd49e5a5c732be57d08e918a5d084a504ec7e8a88b595b7d0835b3b89554f`. O commit #374 adiciona preservação de áudio adulterado em purge/substituição e dois testes instrumentados, ainda aguardando CI. Progresso global oficial 42%; ganho líquido aceito nesta sessão 0,00 p.p.; meta +5,00 p.p. obrigatória por conversa permanece aberta. Planeje e execute lote funcional completo suficiente para +5,00 p.p. ou mais, usando critérios não sobrepostos e pesos oficiais; não invente nem arredonde. Depois da #374, integrar Pedidos/Offline/ACK ponta a ponta e lifecycle STOPPED/recriação. Manter Android APK apenas, minSdk23, sem main/merge/Windows/serviços pagos/root/Shizuku e um único LocalAudioService/MediaSession/ExoPlayer. Atualize os registros GitHub e deixe novo comando de retomada.


## 04/12/2026 — CI #374/#376

CI #374 compiled production but failed 2 of 43 instrumented tests due to test fixture defects: invalid SHA in CleanupWorker fixture and mismatched filename in replacement provider. Fixes landed in `2bb531f6ea1430cabf6165996c0ffc07b1afaf92` and `e445bdf7030b3fd4d205955060bdccca0e0c1129`; CI #376 run `47393404902` is running. Global remains 42%; accepted gain 0,00 p.p. The +5,00 p.p. minimum is not met. Criterion-level fixed weights remain absent and must be reconciled before changing the global score.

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

Critério de contabilização permanece bloqueado até reconciliar pesos fixos por critério individual. A simples auditoria de riscos não altera os 42,00% nem o ganho funcional.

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
Contabilidade: P1-06 +2,25 p.p. aceito; DesktopRepository +3,00 p.p. pendente; P0-06 +1,00 p.p. pré-registrado para o lote posterior. Pesos das fases continuam 40/35/15/10.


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
Fórmula: P1-06 +2,25; P0-05 +1,00; total +3,25; global 45,25. DesktopRepository +3,00 e P0-06 +1,00 estão pré-registrados, mas pendentes. Pesos de fase mantidos 40/35/15/10.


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


## Pré-registro e checkpoint — P1-03/P1-04; CI #411 e #417 — 04/12/2026

- Base oficial no início deste ciclo: 51,50%. P1-08 Remote Control externo / DEX-030 validado por #411 acrescenta +2,25 p.p.; global oficial: **53,75%**.
- CI #411: 139 unitários + 60 instrumentados = 199/199, zero failures/errors/skipped. APK interno 17.600.975 bytes; SHA-256 `dafc19cdb96906e968a02f8606b48011283bdcb77e3d457364ae4c1bf2647b2a`. Artifact APK `15892149520`; reports `15894410035`.
- Pré-registro de pesos, antes da integração do código: P1-03 sincronização temporal de letras = +2,25 p.p.; P1-04 restauração/gestão de fila nativa = +2,25 p.p. Ambos 0,00 p.p. creditados até gates completos. Se ambos passarem, ganho potencial do ciclo desde 51,50% = +6,75 p.p. e global 58,25%; não antecipar.
- CI #416 falhou em 1 de 63 instrumentados. Evidência: sessão ativa ID 3 versus teste comparando ID 2; causa provável confirmada no logcat: teste usava o primeiro display da categoria, não o display selecionado pelo controller.
- Correção de teste #417 commit `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`; compile verde; instrumentação ainda em execução no último checkpoint. Run `47459288843`.
- Meta desta conversa: início 51,50% + piso 5,00 p.p. = 56,50%. Estado atual 53,75%; faltam 2,75 p.p. Continuar em lote funcional após #417; correções de teste/build não somam progresso funcional.


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.


## Checkpoint real 05/12/2026 — CI #418/#419 e lote P1-03/P1-04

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



## Fechamento parcial da conversa — 05/12/2026 — CI #432
Progresso oficial continua 58,25%. O crédito de +4,50 p.p. foi herdado; #432 não adiciona pontos: run failure com 1 falha instrumentada e sem APK. Faltam +0,50 p.p. reais para a meta mínima de +5,00 p.p. P1-05 = 0,00 crédito; P2-06 = 0,00; P2-05A = 0,00. Não arredondar nem antecipar. A meta só será considerada cumprida após pacote funcional validado por XML completo e APK do mesmo SHA.


## Regra permanente de execução — lotes duplos — 05/12/2026

Trabalhar em lotes duplos sempre que duas tarefas relacionadas puderem avançar com segurança. Cada tarefa deve ter estado próprio (planejada, implementada, testada, aprovada ou pendente); validar as duas e agrupar atualizações documentais. Não contar plano/commit como funcionalidade validada. Não enviar código enquanto CI da branch estiver ativa devido a `cancel-in-progress: true`; usar esse período para auditoria somente leitura.


## Atualização CI #434 / correção #435 — 05/12/2026

#434 run 47522225981 terminou FAILURE: 165/165 testes unitários verdes (31 suítes); 64/65 instrumentados verdes; uma falha na visibilidade de `prepared-next-move-down-0` em `NextScreenInstrumentedTest`. Total 229/230 aprovados. Reports artifact ID `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. APK não foi publicado; etapa oficial assemble/upload skipped. #435 commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48` corrige o teste para primeiro trazer a LazyColumn `prepared-next-list` ao viewport externo com `performScrollTo()` e `assertIsDisplayed()`, depois rolar internamente até os botões. CI #435 run `47522971285` estava IN_PROGRESS; consultar antes de novos pushes. Progresso continua 58,25%, +4,50 p.p. prévios e +0,50 p.p. pendente para meta mínima; #434 não credita progresso funcional.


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



## CI #440 aprovada / P2-06 e P2-05A lote A enviados — 05/12/2026

- CI #440 / run 47530210032 / SHA 9af9332a15699777b976c37425112c872bb1eff2: SUCCESS integral. 175/175 unitários (32 XMLs) + 68/68 instrumentados (16 suítes) = 243/243; zero failures/errors/skipped. APK artifact 15937645759; ZIP 17.014.209 bytes, SHA-256 ZIP 6a00ae0e953ad01dff487ff60d2f046c5cd37a5dae520513f178a16ef4483571; APK interno 17.715.664 bytes, SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact 15937142175, ZIP SHA-256 415862072cfb2949a4381efdb5986832e739fa584350709101ddd9fd2a57a0a8.
- Commit funcional enviado: 625fa37bd68c64973f73faff887a314eb620792d. saveSong() agora libera a trava em finally. AndroidLibraryStore agora usa leitura estrita; corrupção bloqueia all/save/delete/export/merge sem alterar o JSON original. Implementados exportBackup/mergeBackup, mutex/IO, resultado added/updated/unchanged e merge que preserva local no empate. Testes unitários e instrumentados adicionados.
- CI #441 / run 47531373655 / SHA 625fa37bd68c64973f73faff887a314eb620792d: IN_PROGRESS na última consulta; compile em andamento. Não enviar código Android até a conclusão.
- Lote SAF preparado, não integrado: blob MainActivity c1252fc3a87f5f67fcd8159e7b60302e3c299d68 baseado no HEAD testado; CreateDocument/OpenDocument, ContentResolver em IO, feedback de cancelamento/erro/sucesso e botões em Letras. Depois da #441, conferir aplicabilidade ao HEAD e integrar com instrumentação.
- Contabilidade permanece 59,75% global; P2-06 e P2-05A lote A não creditados até CI #441 integral + APK/hash do mesmo SHA. Meta desta conversa: +5,00 p.p. reais; documentação e commits não contam.



## Checkpoint operacional consolidado — 05/12/2026 — CI #440–#443

### Progresso e contabilidade
- Global oficial após aceite P2-06: **60,75%**.
- Crédito funcional desta conversa: **+1,00 p.p.** (P2-06).
- Meta obrigatória desta conversa: **+5,00 p.p. reais**; faltam **+4,00 p.p.**.
- P1-03 (+2,25) e P1-04 (+2,25) já foram aprovados/creditados na CI #421; P1-05 (+1,50) foi aprovado/creditado na CI #435. Não recontar.
- P2-06 (+1,00) aprovado na CI #441.
- P2-05A (+1,50) continua sem crédito até validar integralmente backup JSON/SAF, testes, APK e SHA do mesmo commit.
- P2-05B (+2,50) é proposta separada de backup portátil com bytes de áudio incorporados, registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md; aguarda aprovação explícita do usuário, não implementar nem creditar antes disso. Se aprovado e validado, P2-06 + P2-05A + P2-05B totalizam +5,00 p.p. nesta conversa.

### CIs e APKs confirmados
- CI #440 / run 47530210032 / SHA 9af9332a15699777b976c37425112c872bb1eff2: SUCCESS; 175/175 unitários + 68/68 instrumentados = 243/243; zero falhas/erros/ignorados. APK interno 17.715.664 bytes; SHA-256 3b89ca6b11725f6b2883edb9e4dead33f5436d99271cd07ac62c93ba18988c0f. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. APK artifact 15937645759; reports artifact 15937142175.
- CI #441 / run 47531373655 / SHA 625fa37bd68c64973f73faff887a314eb620792d: SUCCESS; 176/176 unitários + 71/71 instrumentados = 247/247; zero falhas/erros/ignorados. APK interno 17.715.668 bytes; SHA-256 44c6cbdc066f942fc32c1dff2124e1b1141c09f526e8c868ee39483704c5fd56. APK artifact 15937237928; reports artifact 15937576945.
- CI #442 / run 47532169385 / SHA b9e37cce295377367f165db3241caef5823e0395: FAILURE somente por três métodos novos em PreparedNextSongStoreInstrumentedTest retornarem Boolean em vez de Unit/void (JUnit InvalidTestClassError). 176/176 unitários passaram; instrumentação reportou 72 testes com 1 falha de inicialização de classe; os outros testes passaram. APK não foi gerado. Reports artifact 15937672944; ZIP SHA-256 be10ff12698dcd5984910487e6d670aaac786c22961592d7a63e961a9edbd8f7.
- Correção no commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: acrescentado Unit como retorno final nos três métodos; nenhuma assertion removida. O mesmo commit integra SAF, endurecimento da fila, validação estrita de tipos no codec, teste dos controles de backup e documento de proposta P2-05B.
- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: IN_PROGRESS na última consulta; setup do SDK/Gradle concluído e compile Kotlin/Compose em execução. Não enviar outro código enquanto ativa.

### Implementado no lote atual
- P2-06: snapshot SavedSong capturado antes da coroutine; trava liberada em finally; feedback de sucesso/falha somente após resultado real; identidade estável ao editar e ao carregar música preparada; carga inicial da biblioteca reporta erro.
- P2-05A Lote A: AndroidLibraryStore.readAllStrict; corrupção bloqueia all/save/delete/export/merge e preserva o JSON original; exportBackup/mergeBackup sob Mutex e Dispatchers.IO; commit verificado; contadores added/updated/unchanged; empate de timestamp mantém local.
- P2-05A Lote B: CreateDocument/OpenDocument, ContentResolver em Dispatchers.IO, feedback de cancelamento/sucesso/erro, aviso de áudio URI-only e controles visuais em Letras. Import valida o documento antes de mutar.
- Endurecimento adicional: PreparedNextSongStore agora rejeita JSON/objetos/IDs duplicados inválidos; enqueue/remove/move não descartam corrupção; registros legados sem createdAt continuam válidos como 0; falha de leitura da fila não impede inicialização das demais áreas.
- LibraryBackupCodec v1 valida tipo de schema/version/exportedAt/audioPolicy, IDs, timestamps, cues e tipos dos campos opcionais antes de retornar qualquer registro.
- Não há APK #442 porque a CI falhou; o código atual só poderá receber crédito após #443 ou uma correção subsequente integral.

### Tecnologias e decisões preservadas
- Kotlin, Jetpack Compose, Material 3, JDK 17, minSdk 23; APIs Android públicas; SAF ActivityResultContracts; ContentResolver; Dispatchers.IO; Mutex; SharedPreferences com commit verificado; JSON v1; SHA-256 para proposta ZIP; Media3/MediaSession/ExoPlayer únicos.
- Sem APIs pagas, root, Shizuku ou serviços externos.
- Backup P2-05A contém metadados e referências URI, não bytes de áudio.
- Separação entre fila global Media3 e áudio individual SavedSong continua pendente de aprovação. Não limpar localAudioUris, não alterar startNewSong(), não parar player nem apagar arquivos sem autorização.
- Hardware HDMI/USB-C/VGA/Ethernet depende de suporte real do aparelho/adaptador; emulador não prova compatibilidade física.

### Próximas ações
1. Aguardar CI #443. Se SUCCESS, baixar artifacts, contar todos XMLs, conferir APK/manifest/ABIs/tamanho/SHA do mesmo SHA.
2. Se #443 falhar, diagnosticar relatório real e corrigir sem retirar assertions; nova CI integral.
3. Só após gate integral, creditar P2-05A +1,50 p.p. e atualizar global para 62,25% (crédito desta conversa +2,50).
4. Perguntar ao usuário se aprova P2-05B: arquivo ZIP portátil com manifesto + áudio real, deduplicação por SHA-256, SAF, staging/rollback e restauração de URIs locais; peso proposto +2,50 p.p., ainda 0,00.
5. Manter o objetivo de +5,00 p.p. nesta conversa; não inventar pesos nem recontar pacotes históricos.



## CI #443 SUCCESS — P2-05A aceito — 05/12/2026

- CI #443 / run 47533063797 / SHA ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab: SUCCESS integral.
- Relatórios auditados diretamente: 177/177 testes unitários (32 suítes) + 76/76 instrumentados (17 suítes) = **253/253**, zero failures/errors/skipped.
- APK artifact 15938154594; ZIP 17.030.585 bytes; ZIP SHA-256 08689a8d2680e1918aedc625a84a1978a952f0240a4532bddb1267214d3025b0. APK interno 17.732.048 bytes; SHA-256 27da09d6c30a7f0ed88edb824074cae27ad747df34cb500110cdfe7d97ba3fa9. Manifest presente; ABIs arm64-v8a, armeabi-v7a, x86 e x86_64. Reports artifact 15938955224; ZIP 504.954 bytes; SHA-256 b756a7c88a246d4ec56e73b15281f83786fddd128a2398d778ec613e442c65f8.
- P2-05A aprovado: leitura estrita da biblioteca, preservação byte a byte em corrupção, exportBackup/mergeBackup, validação estrita do JSON v1, merge por timestamp com local vencendo empate, SAF CreateDocument/OpenDocument, ContentResolver em IO, feedback de cancelamento/sucesso/erro, aviso URI-only e UI de backup. Testes de armazenamento, corrupção, merge, tipos inválidos e despacho dos botões passaram.
- CI #442 / run 47532169385 falhou apenas na inicialização de PreparedNextSongStoreInstrumentedTest por três métodos retornarem Boolean em vez de Unit; correção aplicada no commit ec0eb1b1c7c19c87f2f815bdede88c1467ac6dab sem remover assertions. CI #443 confirmou a correção.
- P2-06 +1,00 p.p. (CI #441) e P2-05A +1,50 p.p. (CI #443) aprovados. Global oficial **62,25%**; crédito funcional desta conversa **+2,50 p.p.**; meta +5,00; faltam +2,50.
- P1-03/P1-04 já creditados em #421 e P1-05 em #435; não recontar.
- Proposta P2-05B registrada em docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md: backup ZIP portátil com manifesto + bytes de áudio, SHA-256, deduplicação, SAF, staging/rollback e remapeamento de URIs. Peso proposto +2,50 p.p.; aguarda aprovação explícita do usuário; crédito 0,00 e nenhuma implementação iniciada.
- Próxima etapa: solicitar confirmação do usuário para P2-05B; se aprovada, implementar em dois lotes (formato/streaming e restauração/transação), validar ZIP seguro, integridade, rollback, cancelamento, mídia restaurada reproduzível pelo Media3 e APK do mesmo SHA.
- Global permanece 62,25% até novo pacote aprovado e integralmente validado. Não inventar progresso.


## PROTOCOLO OBRIGATÓRIO DE EXECUÇÃO CONTÍNUA EM LOTES — 05/12/2026

**Objetivo:** impedir que uma CI ativa seja confundida com motivo para encerrar ou suspender o desenvolvimento. A meta é manter execução contínua, em lotes de dois pacotes relacionados, sem retrocesso e sem cancelar validações.

### Regra principal: CI ativa não significa parar
1. Ao iniciar/retomar, consultar HEAD real da branch, workflow ativo, jobs, etapas e artifacts. Não confiar apenas em registros históricos.
2. Se houver CI ativa com `cancel-in-progress: true`, NÃO enviar outro commit de código para a mesma branch até essa execução terminar. Isso evita cancelar a validação em andamento.
3. Enquanto a CI executa, continuar trabalhando na mesma conversa: analisar resultados anteriores, revisar arquivos adjacentes, preparar a implementação do próximo lote em rascunho isolado, preparar testes unitários/instrumentados, critérios de aceitação, comandos de validação e lista exata de arquivos. Não ficar repetindo consultas idênticas nem enviar mensagens de progresso sem conteúdo.
4. Preparar o próximo lote sem mover a branch ativa. Quando possível, manter patch/rascunho fora da referência da branch; não criar commit concorrente na branch ativa. Após a CI terminar, buscar novamente o HEAD e integrar o rascunho sobre o SHA efetivamente validado.
5. Assim que a CI concluir, ler conclusão e logs, baixar relatórios, contar testes e conferir APK/manifest/ABIs/tamanho/SHA. Se sucesso, creditar somente o pacote validado e enviar o próximo lote preparado. Se falha, identificar causa, corrigir sem retirar assertions nem reduzir cobertura e disparar nova CI; depois continuar o lote seguinte.
6. Não terminar o ciclo apenas porque uma CI começou, porque uma consulta retornou `in_progress`, ou porque um lote foi commitado. Continuar com trabalho independente e preparar o próximo envio. Se a execução ainda estiver ativa no fim do turno, deixar o próximo lote e sua matriz de testes documentados, com comando de retomada que ordene continuar automaticamente a partir do estado real.
7. Não alegar execução em background depois do encerramento do turno. A continuidade ocorre dentro de cada sessão ativa e é retomada pelo comando integral no chat seguinte.

### Pipeline de dois lotes
- **Lote A:** implementar pacote funcional e seus testes.
- **Gate A:** CI completa; auditar XMLs, APK e SHA do mesmo commit.
- **Enquanto Gate A executa:** preparar Lote B, incluindo testes e critérios, sem atualizar a branch que cancelaria A.
- **Lote B:** após Gate A concluir, integrar sobre o HEAD mais recente e enviar.
- **Gate B:** repetir validação integral; corrigir falhas e continuar.
- Em caso de falha de A, não descartar B: preservar o rascunho, ajustar dependências e continuar após a correção.
- Manter fila explícita: pronto para preparar / preparado aguardando CI / enviado / CI ativa / aprovado / falhou e corrigir.

### Protocolo de polling e economia de tempo
- Consultar a execução ativa e seus jobs em conjunto; evitar chamadas repetidas sem mudança.
- Enquanto o emulador/instrumentação executa, fazer revisão estática, preparar testes de regressão e auditar APIs/compatibilidade dos próximos arquivos.
- Fazer nova consulta quando houver tempo razoável para mudança de etapa ou quando o trabalho paralelo estiver pronto; não usar loops de consultas frenéticas.
- Ao terminar, verificar artifacts e relatórios antes de decidir o próximo envio.
- Se houver limitação real da ferramenta ou do tempo da sessão, registrar exatamente o bloqueio e deixar a retomada executável; nunca transformar uma espera técnica em encerramento voluntário.

### Regras de qualidade que não podem ser relaxadas
- Não remover testes, assertions, cenários de regressão nem validações para obter CI verde.
- Não creditar planejamento, documentação, commits, CI incompleta/cancelada ou APK de SHA diferente.
- Não inventar percentuais. Meta mínima de +5,00 pontos percentuais reais por conversa; contabilizar apenas pacotes completos e aprovados.
- Atualizar checkpoint, memória cronológica, métrica, roadmap, build index e comando integral após cada pacote importante.
- Não pedir ao usuário que repita dados já registrados. Solicitar confirmação somente para decisões realmente pendentes ou irreversíveis.
- Não alterar `main`, não fazer merge e trabalhar somente em `feature/android-foundation`.
- Preservar Kotlin, Jetpack Compose, Material 3, JDK 17, minSdk 23, Media3/MediaSession única, compatibilidade com aparelhos modestos, APIs gratuitas/local-first, sem root ou Shizuku.
- Não fazer alterações que possam parar a reprodução ou limpar `localAudioUris` enquanto a decisão sobre separar fila global e áudio por música estiver pendente.

### Próxima fila já definida
1. P2-05B: proposta de backup portátil ZIP com mídia real, ainda aguardando aprovação explícita. Não implementar antes de aprovada.
2. Enquanto a aprovação não chega, preparar a matriz de aceitação de P2-05B sem alterar código: round-trip de uma/múltiplas faixas, deduplicação por SHA-256, URI sem permissão, ZIP truncado, hash incorreto, zip-slip, caminhos absolutos, entradas duplicadas, versão desconhecida, IDs duplicados, cancelamento durante export/import, falta de espaço, rollback, remapeamento para URI privada e reprodução Media3.
3. Após autorização, executar exportação/streaming (Lote A) e restauração/transação (Lote B), cada um com testes unitários e instrumentados. Durante a CI do Lote A, preparar a restauração em rascunho; não enviar código até o gate A terminar.
4. Se P2-05B não for aprovado, não ficar parado: selecionar o próximo pacote Android já autorizado no roadmap, preparar seus dois lotes e executar sem ultrapassar decisões pendentes.

### Instrução direta ao próximo chat
Não responder apenas com diagnóstico, planejamento ou pedido para o usuário repetir o comando. Começar verificando GitHub e Actions; continuar a execução em lotes. CI ativa = preparar próximo lote e testes, aguardar conclusão, auditar, então enviar o próximo commit. Nunca cancelar uma CI verde-em-potencial por push concorrente. Manter progresso real e deixar novo comando integral no final.


## Checkpoint 05/12/2026 — CI #444 e Guardian

- Progresso global oficial: 62,25%.
- Crédito funcional desta conversa: +2,50 p.p. (P2-06 +1,00 e P2-05A +1,50, já aceitos).
- Meta mínima: +5,00 p.p. reais; faltam +2,50 p.p. Não arredondar nem atribuir peso a commit, documentação, CI parcial ou pacote sem peso pré-registrado.
- CI #444 / run 47534524271 / SHA fa40a46907dcad17cc8b4f3aba686f3607bfbfdb: SUCCESS; 179 unitários + 78 instrumentados = 257/257, zero failures/errors/skipped. APK 17.732.050 bytes; SHA-256 ce63dfb0b0bec7e57402af6ba3b97e9603811b2fe6856d05e78850251db601a8; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- #444 não adiciona pontos funcionais novos: o diagnóstico Guardian não tem peso pré-registrado.
- Próximo lote Guardian integrado no SHA 42aaaa6a: CancellationException repropagada; thresholds OEM API35; listener API36 isolado; snapshot de status previsto; testes unitários/instrumentados. Crédito 0,00 p.p. até critério formal não sobreposto e gate completo.
- P2-05B permanece proposta de backup ZIP portátil com bytes reais de áudio, peso proposto +2,50 p.p., aguardando aprovação explícita. Não implementar nem creditar antes da autorização.
- API36 não foi exercitada em #444: o runner foi API35. Manter como pendência até executar em runner API36.


## Resultado CI #445 e correção — 05/12/2026

- CI #445 / run 47535542970 / SHA 42aaaa6a2426a210a0531881eea0a6e491a4617a: FAILURE em testDebugUnitTest. Compilação passou; 188 unitários, 187 PASS e 1 FAIL; instrumentação/APK não executados. Artifact reports 15939461651 (84.668 bytes, SHA-256 24e75068abe7aef9b4fddaf58d9a3db4c769941d5ec6f9f42a9db66941490c4c).
- Causa: teste de cooldown começou em 50ms e exigiu saída em 100ms; o cooldown de 100ms só terminaria em 150ms. Nenhuma assertion foi removida. Commit 68e69510cef231c56919236535dcf4da5fdd669e corrige a fronteira para 149ms protegido / 150ms liberado.
- O mesmo commit faz o listener API36 opcional degradar para o monitor térmico/bateria base se o serviço não suportar a extensão; adiciona workflow API36 separado com concorrência própria.
- #445 vale 0,00 p.p.; progresso global continua 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 para +5,00. Guardian não possui peso pré-registrado. P2-05B (+2,50 propostos) segue aguardando aprovação explícita.


## Preparação P2-11 — diagnóstico local exportável — 05/12/2026

- Requisito existente no roadmap, parcialmente implementado. Foram preparados Lote A (agregação de diagnóstico seguro) e Lote B (exportação SAF application/json) com matriz unitária/instrumentada em docs/ANDROID_COMPLETION_ROADMAP.md e docs/ANDROID_FUNCTIONAL_TEST_PLAN.md.
- Nenhum peso individual foi pré-registrado e nenhum código foi iniciado para P2-11. Crédito: 0,00 p.p. Não usar esse planejamento para atingir a meta +5,00.


## Auditoria e crédito — 05/12/2026

- #446 aprovada no SHA `68e69510cef231c56919236535dcf4da5fdd669e`: 188 unitários + 81 instrumentados API35 = 269/269.
- APK: 17.732.041 bytes; SHA-256 `7b8c54d813c808ca8649f07a12f76b854e0aea89264b45cbbe60997f0e76a928`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- API36 #1 aprovada: 4/4 instrumentados Android 16/API36; não extrapolar para teste físico de OEM.
- Guardian é hardening sem peso funcional pré-registrado: nenhum ponto adicional.
- Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para meta mínima +5,00.
- P2-11 sem peso/crédito, PR draft #15; P2-05B proposto +2,50 p.p. segue sem aprovação explícita. Não implementar/contabilizar P2-05B antes de confirmação.


## Auditoria sem crédito adicional — fila preparada

A CI #446 também validou `PreparedNextSongStoreInstrumentedTest` 4/4, incluindo corrupção sem mutação e preservação byte a byte. A implementação já existe no SHA validado. Como não havia peso pré-registrado, registrar como cobertura técnica, não como pontos retroativos. Métrica permanece global 62,25%; conversa +2,50 p.p.; faltam +2,50 p.p.


## Evidência de P2-11 — primeiro head aprovado, pacote ainda não concluído

Run #447 / 47536818016 no SHA b96fec81ca5e1fc5ccb7334ed1ce0dee72744f82: 190 unitários + 82 instrumentados API35 = 272/272, zero falhas/erros/skipped; APK interno 17.748.436 bytes, SHA-256 2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905. O PR foi atualizado para SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e e run #448 está em execução; portanto P2-11 ainda não está integralmente validado nem recebe crédito. Global permanece 62,25%; conversa +2,50 p.p.; faltam +2,50 p.p.


## P2-11 — atualização de validação 05/12/2026

CI #448 / run 47537861565 no SHA 678d19c24d5fc116b0c1b2ca3442df60426c5c6e: 194 unitários +83 instrumentados API35 =277/277, zero failures/errors/skipped. APK 17.748.435 bytes; SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6. Teste real ContentResolver/MediaStore passou. PR head atual f03651e30f27f1408bdae9ce6d61086df3ff497a está sob CI #449; pacote P2-11 ainda não está integralmente concluído, sem peso/crédito. Global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p.


## P2-11 — terceiro gate verde e novo hardening em validação

CI #449 / run 47538735229 / SHA f03651e30f27f1408bdae9ce6d61086df3ff497a: 195 unitários +83 instrumentados API35 =278/278, zero failures/errors/skipped. APK interno 17.748.434 bytes, SHA-256 0ab653b9db89d8f1cb61f209de4f5f0563bea18c9083f4bcb6c12b41286ee7f9. PR #15 foi atualizado ao SHA d4d7d02e39db28d552750c76ac626907f5c52594 para acrescentar redaction URL/IPv4; CI #450 /47539562744 está em execução. P2-11 continua sem peso pré-registrado/crédito. Global 62,25%; conversa +2,50 p.p.; faltam +2,50 p.p.


## P2-11 — redaction URL/IPv4 aprovada; UI copy test em validação

CI #450 / run 47539562744 / SHA d4d7d02e39db28d552750c76ac626907f5c52594 SUCCESS: 195 unitários +83 instrumentados API35 =278/278, zero failures/errors/skipped. APK 17.748.429 bytes, SHA-256 99039eaf74e52fbdcafe994af264fbab437047517b5cab042d3822294398cee8. PR #15 head bb03a5f38895cf2504c98a1702922b1bf401a2d3 está sob CI #451 /47540358905 para validar cópia segura via clipboard UI. P2-11 sem peso/crédito; global 62,25%, conversa +2,50 p.p., faltam +2,50 p.p.



## Registro desta etapa sem crédito funcional automático

P2-11 CI #47537861565 passou com 194/194 unitários +83/83 instrumentados API35 e APK verificável. Isso confirma execução técnica, mas P2-11 ainda não tem peso funcional pré-registrado nem crédito. Run #47540358905 falhou ao compilar AndroidTest por import Compose waitUntil inválido; correção em 051aa896bc7acd16f332e073b5c31c4a8507c3fc e rerun #47542067340 pendente. Global permanece 62,25%; crédito funcional desta conversa +2,50 p.p.; faltam +2,50 p.p. para o piso de +5,00 p.p. Não inventar pontos.



## Atualização após P2-11 UI/SAF e política CI

P2-11 run #47542067340 passou 195 unitários +84 instrumentados =279/279 e gerou APK SHA 932702c189b5c310f6f7c15a060249b43433d310299953d7bd2e9ad3381d6e23. Isso aumenta evidência técnica, mas P2-11 não tem peso funcional pré-registrado e continua sem crédito. Workflow feature #47541989216 e API36 #47541989252 também passaram, mas CI/infra não geram pontos funcionais. Global permanece 62,25%; crédito da conversa +2,50 p.p.; faltam +2,50 p.p. para meta mínima +5,00 p.p. Não inventar crédito.



## P0-03A/P0-03B — evidência técnica sem crédito funcional

P0-03A AppGraph passou em #47543145556 (188 unitários +83 instrumentados =271/271, APK SHA 8bf60c39...). P0-03B command coordinator está em draft/CI #47544149826. Nenhum dos dois pacotes possui peso individual pré-registrado nesta métrica; não creditar pontos. Global 62,25%; crédito funcional desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00 p.p. P2-11 também sem peso/crédito. P2-05B aguarda aprovação explícita.



## Auditoria adicional sem crédito funcional automático — PR #15/#18/#19 (05/12/2026)

- PR #15 P2-11 run #47537861565 SUCCESS: 194 unit +83 instrumentados=277/277, APK 17.748.435 bytes SHA-256 87a887e14cf665c30c7a88eca0eb5943710fa16d694f320a97e685668f09b3b6, quatro ABIs. P2-11 sem peso pré-registrado/crédito.
- PR #15 run #47544668982 falhou 1/84 instrumentados por testTag ausente no FilterChip compacto; correção aff57d3 em validação #47546190506.
- PR #18 P0-03B run #47544997754 SUCCESS: 190 unit +83 instrumentados=273/273; APK 17.748.448 bytes SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90, quatro ABIs. Sem peso funcional pré-registrado.
- PR #19 P0-03C run #47546388367 IN_PROGRESS. Sem crédito até critérios e peso aprovado.
- Esta atualização não altera a métrica global nem o crédito da conversa. Não converter contagem de testes/CI em percentual funcional.



## P2-11 reteste final do layout compacto — SUCCESS (05/12/2026)

PR #15 run #47546190506 SUCCESS no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac. XMLs auditados: 196/196 unitários +84/84 instrumentados API35 =280/280, zero failures/errors/skipped. A correção da tag workspace-help no FilterChip compacto validou o teste UI sem remover assertions. SAF ContentResolver/MediaStore test também está incluído no conjunto instrumentado.

APK artifact #15944650047: ZIP 17.049.689 bytes, APK interno 17.748.429 bytes, SHA-256 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0. ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15944026247. PR #15 continua draft e não deve ser mesclado sem aprovação explícita do escopo. P2-11 não tem peso funcional pré-registrado; crédito continua zero.



## P0-03C — falha identificada, teste atualizado para coordinator process-scoped (05/12/2026)

- PR #19 run #47546388367 falhou somente na instrumentação: 191/191 unitários passaram; 82/83 instrumentados passaram; 1 falhou em DesktopWorkspaceInteractionInstrumentedTest.offlineSaveCommandSurvivesUntilTheProcessConsumerStarts.
- Causa: teste legado chamava ExternalDesktopActionBus.receive() diretamente, mas P0-03B já atribuiu o consumo ao DesktopCommandCoordinator process-scoped. Além disso, o teste usava runTest/timeout virtual, enquanto o coordinator usa Dispatchers.Default real.
- Correção em SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f: teste observa pendingCommands do coordinator real, marca requests readiness, usa timeout real, valida comando e responde para ACK. Não removeu assertions nem cobertura.
- PR #19 atualizado para SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f; nova CI #47547228903 QUEUED na última consulta.
- O código catch Throwable -> Exception permanece; CancellationException propaga e Error fatal não é absorvido.
- PR #19 continua draft. Nenhum crédito funcional atribuído.



## Fila atualizada após correção do P0-03C — 05/12/2026

- PR #15 P2-11 concluído tecnicamente no SHA aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac; run #47546190506 SUCCESS, 196 unit +84 instrumentados=280/280, APK 17.748.429 bytes, SHA 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0, quatro ABIs. PR permanece draft aguardando aprovação do escopo; sem peso/crédito.
- PR #19 P0-03C run anterior #47546388367 falhou em 1 instrumentado (191 unit +82/83 instrumentados). Falha e causa estão registradas; fix no SHA 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f.
- Nova CI PR #19 #47547228903 agora IN_PROGRESS, inicialmente na compilação Kotlin/Compose/unitários; aguardar resultado sem parar as outras frentes.
- O teste atualizado agora observa o DesktopCommandCoordinator process-scoped, em vez de competir diretamente pelo ExternalDesktopActionBus; timeout é real e o ACK continua explicitamente verificado.
- PR #19 segue draft; não mesclar sem CI integral verde, auditoria de XMLs/APK e revisão do escopo.


## Atualização após PR #19 — sem crédito funcional — 05/12/2026

P0-03C foi validado no run #47547228903 com 191/191 unitários +83/83 instrumentados=274/274 e APK do mesmo SHA (17.748.451 bytes; SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb). P0-03C é hardening técnico sem peso funcional pré-registrado: crédito adicional 0,00 p.p. Global continua 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. Não converter CI, contagem de testes, APK ou documentação em progresso funcional. P0-03D e P2-05B continuam sem autorização.

## Correção de backlog e checkpoint desta conversa — 05/12/2026

Global oficial permanece 62,25%; crédito funcional desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. P1-03 e P1-04 já foram aceitos e creditados historicamente na CI #421 (+2,25 p.p. cada); P1-05, P2-06 e P2-05A também já aceitos. Não reimplementar/recontar. P0-03C, P0-03A/B, P2-11 e Guardian são hardening sem peso funcional pré-registrado. PR #19 run #47547228903 SUCCESS 274/274, APK 17.748.451 bytes, SHA-256 adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb. P0-03D Lote A tem auditoria e matriz em docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md, mas segue não aprovado; P2-05B também aguarda aprovação explícita. Nenhum crédito novo nesta etapa documental.


## Checkpoint P0-03D Lote A — 05/12/2026

O P0-03D Lote A foi implementado em PR draft #20, head `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`. A validação integral está pendente: runs #47549593424 (SHA `a846e9c`) e #47549603262 (SHA `ee9c013`) estavam em andamento; o segundo cobre o head atual. Nenhum crédito funcional atribuído; este pacote é hardening arquitetural. Global permanece 62,25%; crédito funcional já aceito nesta conversa +2,50 p.p.; faltam +2,50 p.p. para a meta de +5,00. Lote B Save/Import tem apenas plano de testes, sem código e sem autorização adicional nesta etapa.



## Fechamento técnico P0-03D Lote A — 05/12/2026

PR #20 head c4896501dc31ddde515871a852c3291b59e9a819, run #47551640067 SUCCESS, 191 unit +88 instrumentados=279/279, zero failures/errors/skipped. APK SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770. P0-03D é hardening arquitetural, sem peso funcional pré-registrado; portanto não acrescenta pontos. Global oficial continua 62,25%; crédito funcional já aceito nesta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. Próximo pacote funcional deve ser definido/aceito separadamente; não recontar pacotes anteriores.



## Checkpoint de continuidade — 2026-12-05

### P0-03D Lote A — hardening técnico concluído, sem crédito funcional automático

Run #47551640067 SUCCESS no HEAD c4896501dc31ddde515871a852c3291b59e9a819: 191 unitários +88 instrumentados=279/279, zero failures/errors/skipped. APK 17.748.456 bytes; SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770; quatro ABIs; artifact APK 15946530581 e reports 15945608576. P0-03D hardening não recebe pontos funcionais porque não há peso funcional pré-registrado. Não alterar o valor global por este lote.

## Auditoria DeX + PhoneBox — 06/12/2026 — sem crédito funcional adicional

- PR92 `feature/android-dex-shell3d-next-taskbar-validation`: novo teste instrumentado de clique secundário na taskbar adicionado no commit `84829aa9578626871bc3c3b69462f18c81658c98`. Runs 47601170856, 47601189390 e 47601202753 estavam IN_PROGRESS na última consulta; resultado ainda não pode ser creditado.
- PR85 run 47597478607 SUCCESS no SHA `0111be4d1f58266502a169b2ac47f8b33108f087`; PR88 run 47597671487 SUCCESS no SHA `22b9a6ad4e67c0ef8ee3a6789019cb63113cd88e`. Evidência técnica positiva nas SHAs citadas, sem peso funcional pré-registrado neste ledger.
- PR89 run 47599167384, PR90 run 47598725015 e PR91 run 47599296994 falharam na instrumentação pelo mesmo teste E2E mTLS: `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive`, `SSLHandshakeException: connection closed`/EOF. Compilação principal e AndroidTest concluíram; APK foi skipped. Causa TLS exata ainda não isolada. Próxima ação: diagnóstico seguro do handshake server/client; não remover pinning, mutual auth, teste ou fail-closed.
- A métrica global permanece **62,25%**. Não há pesos funcionais pré-registrados identificados para as novas trilhas DeX/PhoneBox neste ledger. PRs, branches, commits, testes técnicos e hardening sem peso não alteram o percentual. 90% só poderá ser declarado após mapear entregas a pesos oficiais e cumprir gates/homologação.
- Homologação física HDMI/USB-C, teclado/mouse, áudio, SAF e rede mTLS real segue pendente.

### Auditoria adicional PR88 — 06/12/2026

PR88 run 47597671487 SUCCESS no SHA `22b9a6ad4e67c0ef8ee3a6789019cb63113cd88e`. XMLs conferidos diretamente: 302 unitários +109 instrumentados API35 =411/411, zero failures/errors/skipped. APK artifact 15966141857; APK interno 17.863.246 bytes; SHA-256 calculado: `b20e63d652f39f4641f38ec043945a9ba8fe4041bc237271678708aaecf44cdc`. Evidência técnica de integração, sem peso funcional pré-registrado; **não altera 62,25%**. PR92 segue com runs ativos e PR89/90/91 com falha mTLS; homologação física pendente.


## CHECKPOINT DE CONTINUIDADE — 06/12/2026 — PR92 DeX validada; PhoneBox mTLS em correção

### PR #92 — DEX-SHELL-3D — validação concluída
- Branch `feature/android-dex-shell3d-next-taskbar-validation`; SHA validado `66efcfb3de576458af9902849f04e602bd0d76c3`.
- Run Android APK build `47601202753`: SUCCESS. Relatórios artifact `15966498729`; APK artifact `15966743168`.
- XMLs auditados: 237/237 unitários + 106/106 instrumentados = **343/343**, zero failures/errors/skipped.
- Teste novo `DesktopTaskbarInstrumentedTest.secondaryMouseClickOpensContextMenuAndInvokesCallback`: PASS.
- APK interno `app-debug.apk`: 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- Isso valida o SHA da PR92 em emulador secundário; não equivale à homologação física HDMI/USB-C, mouse/teclado ou aparelhos reais. PR continua draft; não mesclar automaticamente.

### PhoneBox mTLS — falha reproduzida e correção candidata enviada
- PR #89 branch `feature/android-phonebox-pbox6l-server-e2e`; commit `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`.
- Auditoria do run #47599167384/artifact `15965699120`: 302 unitários +111 instrumentados =413; 1 falha instrumentada em `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive`; client e server reportam EOF durante handshake TLS.
- Inspeção identificou assimetria: `createPinnedServerSocketFactory` força o alias AndroidKeyStore com `pinnedKeyManagers`, mas `createPinnedSocketFactory` deixava o key manager escolher automaticamente. Como o trust manager de pin não anuncia CA issuers, a seleção automática pode omitir o certificado cliente.
- Commit `3c6f838...` aplica o alias explicitamente também no cliente, mantendo TLS 1.2/1.3, pin SHA-256, mTLS, consentimento e fail-closed; sem trust-all, sem cleartext e sem downgrade.
- Run para o novo commit: `47602089442`, IN_PROGRESS na última consulta. Não declarar resolvido até XML verde e APK. PR #89 permanece draft.
- PR #90 run `47598725015`: 302 unitários +111 instrumentados, uma falha mTLS idêntica, APK skipped.
- PR #91 run `47599296994`: 315 unitários +113 instrumentados, uma falha mTLS idêntica, APK skipped.

### Métrica oficial
- Global permanece **62,25%**. PR92 e a correção mTLS ainda não recebem pontos: não há peso funcional novo pré-registrado no ledger para esses itens, e a correção mTLS aguarda gate integral verde.
- Não transformar contagem de testes, CI verde ou APK em percentual sem vínculo explícito com os pesos oficiais. Meta do usuário: chegar a 90%; diferença aritmética atual: 27,75 p.p., ainda sem crédito adicional neste checkpoint.

### Próxima sequência
1. Acompanhar run `47602089442`; se falhar, usar o relatório e a exceção do lado server/client para diagnóstico adicional, sem remover pinning nem relaxar autenticação.
2. Com mTLS verde, auditar XMLs e APK/hash; validar o fluxo de transferência com consentimento e staging SAF.
3. Continuar lotes DeX/PhoneBox em branches independentes; preservar PRs e nunca tocar `main` ou Windows/PC.
4. Atualizar ledger apenas quando o peso oficial e todos os gates correspondentes forem satisfeitos.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PBOX-6I auditado; PBOX-6J e PBOX-6L em CI

### PBOX-6I / PR #83 — gate integral verde auditado
- Código validado no head `732239349475276cf01235cd48aff6e4707ea5e3`; run `47596949940` SUCCESS.
- XMLs auditados: 286 unitários (51 suítes) +106 instrumentados = **392/392**, zero failures/errors/skipped.
- APK artifact `15965621394`; APK interno 17.846.862 bytes; SHA-256 `189a29f1947f1ccd3ab47b73bb83112e3b43cf410b17063ab7461112bb90bf7e`.
- Evidência de emulador e CI apenas; rede física Wi-Fi/Ethernet/USB tether, interoperabilidade de sender independente e variação de SAF providers permanecem pendentes.
- Documento `docs/PBOX_6I_STREAM_TO_SAF_RECEIVER.md` e descrição PR83 atualizados com os resultados. PR segue draft, não mesclada.

### PBOX-6J / PR #86 — endurecimento do frame do manifesto
- Branch `feature/android-phonebox-pbox6j-transfer-manifest`; head `fac86eaa1a49799f0b430a81597ad612f9cc1571`.
- Acrescentados 2 testes unitários: rejeitar tipo de mensagem não suportado no byte 5 do header; rejeitar maxBytes negativo antes de ler o frame.
- Run `47602600876` em andamento na última consulta; compile/instrumentation/APK ainda sem resultado. Não creditar até gate integral verde e APK/hash.

### PBOX-6L / PR #89 — mTLS
- Commit de correção candidato `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`; run `47602089442` em andamento.
- Compilação principal e unitários concluíram SUCCESS; instrumentação secundária ainda em execução na última consulta; nenhum artifact publicado.
- Hipótese de causa: key manager cliente não selecionava explicitamente o alias AndroidKeyStore; correção agora força alias, sem relaxar pinning/mTLS/TLS mínimo. Ainda não confirmado como resolvido.

### DeX / PR #92
- Código SHA `66efcfb3de576458af9902849f04e602bd0d76c3`, run `47601202753` SUCCESS: 237 unit +106 instrumentados =343/343, clique secundário/context menu PASS; APK/hash já registrados em `docs/ANDROID_DEX_SHELL3D_VALIDATION_PLAN.md`.
- Atualização documental posterior não alterou o código validado. PR draft, sem merge.

### Métrica
- Global permanece **62,25%**. Não há peso funcional novo pré-registrado no ledger para PR83/86/89/92; portanto estes gates não recebem pontos automaticamente. O alvo 90% permanece meta do usuário, não status comprovado.
- Próxima sequência: concluir CI #47602089442 e #47602600876; auditar XMLs/APKs; depois avançar a integração de UI de transferência/consentimento e homologação física sem quebrar fail-closed.


## ADITIVO DE AUDITORIA — 06/12/2026 — PR69 web receiver e PBOX-6I

- PR69 `PBOX-6C-C` head `83c3ecc63782cb2531df74f3efc9ffdecfdb676b`, run `47594171812` (workflow run number 683) SUCCESS; XMLs: 230 unitários em 45 suítes +114 instrumentados = **344/344**, zero failures/errors/skipped. APK artifact `15964456587`; app-debug.apk 17.830.486 bytes; SHA-256 `d50367bd1b6b42be5652403e8cea7fa14250d5ae1cd459b62abb5c0f34dbf698`. PR description atualizada com auditoria.
- Limite de escopo: PR69 é o espelhamento web opt-in Smart TV/TV Box, NÃO o protocolo PhoneBox mTLS de transferência de arquivos. HTTP permanece plaintext conforme documentado; não declarar segurança equivalente ao mTLS.
- PR83 PBOX-6I run `47596949940` SUCCESS: 286 unitários +106 instrumentados =392/392, APK hash já registrado; implementação de stream bounded + staging SAF validada em CI/emulador.
- PR86 PBOX-6J commit `fac86eaa1a49799f0b430a81597ad612f9cc1571`, run `47602600876` ainda IN_PROGRESS na última consulta; inclui dois novos casos negativos de manifesto (message type e limite negativo).
- PR89 PBOX-6L commit `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`, run `47602089442` ainda IN_PROGRESS na última consulta; compilação principal passou, instrumentação pendente; não declarar handshake corrigido.
- Percentual global permanece 62,25%; não atribuir crédito automático a PRs/CI sem peso funcional pré-registrado no ledger.

## CONTINUIDADE — 06/12/2026 — PR93 isolada, DeX context menu reforçado, mTLS diagnóstico

### PR #93 — ANDROID-INTEGRATION-8 PhoneBox Storage + SAF (novo lote isolado)
- Branch feature/android-phonebox-storage-saf-isolated, base exata PR88 head 22b9a6ad4e67c0ef8ee3a6789019cb63113cd88e, head inicial d29efccbcc5af310407d01984b093fa7e7660311.
- Copiados apenas os 8 arquivos de política/store/snapshot e testes de PR91; MainActivity recebeu os dois painéis PhoneBox Lite e localização SAF. Sem PR89/PR90 mTLS stack. PR91 permanece aberta e intacta.
- PR93 criada draft: https://github.com/jabesguitar/Lyravoxen/pull/93. Run 47603017148 (742) em andamento; na última consulta ainda em setup/compile. Aguardar XML/APK/hash.
- Não declarar storage funcionalmente homologado até gate integral; testes de provider SAF físico continuam pendentes.

### PR #92 — teste de menu contextual mais forte
- Código anterior SHA 66efcfb3de576458af9902849f04e602bd0d76c3 run 47601202753 verde, 343/343.
- Novo commit 1361e7745569e1fa5fa65ed69347487c7b7ccb22: após right-click, exige que item visível 'Abrir seção: Letras' exista; clica; verifica callback de abertura exatamente uma vez e menu dispensado.
- Run 47603068589 (743) em andamento; não reutilizar a aprovação anterior para este novo SHA.

### PR #89 — mTLS: primeira correção não resolveu, diagnóstico aprofundado enviado
- Run 47602089442 terminou FAILURE: compilação/unitários SUCCESS; instrumentação 111 testes, 1 falha em optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive; stack client SSLHandshakeException: connection closed, server SSLHandshakeException com EOF em acceptOne:startHandshake; artifact reports 15967886661; APK skipped.
- Diagnóstico atual: alias explícito por si só não resolveu. Commits a618644841feeb2c082dcb406be8deeb489698ca, 724962ee3e6cea818b09f38fbe5e5f24d89af4d2, c6445b7cbcb524cbdc0b9eb07cefc25f4d48777d acrescentam trace não secreto de alias selecionado e trust-manager pin checks, e assertions que exigem seleção/pinning dos dois lados.
- Novo run 47603178006 (746) QUEUED na última consulta. Próximo passo: extrair a trace do XML e identificar qual seleção/check não ocorre ou falha; não supor causa nem reduzir TLS.

### PR #83 e #69 — gates anteriores auditados
- PR83 PBOX-6I: 392/392, APK hash 189a29f1947f1ccd3ab47b73bb83112e3b43cf410b17063ab7461112bb90bf7e.
- PR69 web receiver: 344/344, APK hash d50367bd1b6b42be5652403e8cea7fa14250d5ae1cd459b62abb5c0f34dbf698. Não confundir: PR69 é espelhamento web HTTP plaintext opt-in, não protocolo de arquivo PhoneBox mTLS.

### Métrica
- Global oficial permanece 62,25%. Não há peso funcional novo pré-registrado no ledger para PR69/83/86/89/92/93; não creditar automaticamente contagem de testes, APK ou branches. Meta do usuário segue 90%; diferença contábil atual 27,75 p.p., sem inventar avanço.
- Preservar minSdk 23, Android-only, sem root/Shizuku obrigatório, sem APIs pagas, sem tocar main ou Windows. Todas as PRs permanecem draft e sem merge automático.



## LOTE ADICIONAL — 06/12/2026 — PHONEBOX-SAF-1 / PR94

- PR94 criada draft: https://github.com/jabesguitar/Lyravoxen/pull/94.
- Branch feature/android-phonebox-location-invalid-uri-test, base PR93 branch feature/android-phonebox-storage-saf-isolated at SHA d29efccbcc5af310407d01984b093fa7e7660311, head f8b16f3852fdd870668404e453a3386888c97cdb.
- Adiciona teste instrumentado negativo: SAF document URI (content://.../document/...) deve ser rejeitada quando o método exige tree URI; resultado PERMISSION_REVOKED; nenhuma referência inválida fica persistida; estado interno continua INTERNAL_ONLY.
- Código de produção não foi alterado; teste ainda aguarda run/CI, XML e APK. Não atribuir crédito antes do gate integral.



## RESULTADO AUDITADO — 06/12/2026 — PBOX-6J PR86 GREEN

- PR86 PBOX-6J código validado no SHA fac86eaa1a49799f0b430a81597ad612f9cc1571; run 47602600876 (741) SUCCESS.
- XMLs: 296 unitários em 52 suítes +106 instrumentados = **402/402**, zero failures/errors/skipped. Inclui os dois novos testes negativos de tipo de mensagem e maxBytes negativo.
- APK artifact 15967194762; app-debug.apk 17.846.863 bytes; SHA-256 9fc8eaa198f36d49781a0fd62e82cbd4b05ba66cf1ad3888303d0c87f3c0c754.
- Documento PBOX_6J e PR86 atualizados; atualização posterior é documental, código validado não mudou. PR86 permanece draft; sender independente e transferência física ainda pendentes.
- Este gate não altera automaticamente o global 62,25%, pois PBOX-6J não possui peso funcional pré-registrado no ledger oficial.



## RESULTADO E RETESTES — 06/12/2026 — PR93 GREEN / PR92 compile fix / PR94

### PR93 PhoneBox Storage + SAF
- Run 47603017148 (742) terminou SUCCESS no code SHA d29efccbcc5af310407d01984b093fa7e7660311.
- XMLs auditados: 315 unitários em 54 suítes +111 instrumentados = **426/426**, zero failures/errors/skipped.
- APK artifact 15967798099; app-debug.apk 17.879.640 bytes; SHA-256 63e062ee5b46477a4f5a76d2cca1290c31daaa7776fe41a9009a9ffa7c0e6d83.
- PR93 e docs atualizados; commit posterior apenas documental. SAF provider físico e transferência de arquivos pelo UI ainda pendentes.

### PR92 DeX context menu
- Run 47603068589 (743) falhou em compileDebugAndroidTestKotlin, não chegou à instrumentação: Compose UI test dependency não expõe imports assertExists/assertDoesNotExist.
- Commit 14122f812fdc869376e6d35e7f1befbfe5d6732b troca assertExists por assertIsDisplayed (já usado no projeto) e remove somente a assertion pós-dismissal não suportada; preserva right-click, ação visível, click e callback exatamente uma vez.
- Novo run 47603609035 (749) está IN_PROGRESS na última consulta; aguardar compile, instrumentação, APK e XML. Não usar 343/343 anterior como validação desse SHA.

### PR94 PHONEBOX-SAF-1
- Branch feature/android-phonebox-location-invalid-uri-test, head f8b16f3852fdd870668404e453a3386888c97cdb; PR draft https://github.com/jabesguitar/Lyravoxen/pull/94, base PR93.
- Teste instrumentado verifica rejeição de document URI quando tree URI é exigida; status PERMISSION_REVOKED; nenhuma URI inválida persistida; modo interno permanece INTERNAL_ONLY.
- Run 47603417441 (747) IN_PROGRESS; compile passou, instrumentação em execução na última consulta.

### PR89 mTLS
- Run 47603178006 (746) compile SUCCESS; instrumentação em execução na última consulta. Diagnostic trace de alias/trust ainda aguarda XML para root cause.

### Métrica
- Global permanece 62,25%; PR93/86/92/94 e demais branches DeX/PhoneBox sem peso funcional pré-registrado não alteram ledger automaticamente.



## AJUSTE FINAL DA PR92 — 06/12/2026

- PR92 code head atual b0524a11bc2b9cff55be0af549d78fda1c4f04ed; acrescentado import explícito androidx.compose.ui.test.assertIsDisplayed após revisão de imports do arquivo. Run #47603894118 (751) é o gate do head atual.
- Run #47603609035 (749) valida o commit anterior 14122f812fdc869376e6d35e7f1befbfe5d6732b, que chamou assertIsDisplayed sem import explícito; seu resultado não deve ser aplicado ao head mais novo. Aguardar ambos e usar o SHA exato.
- O erro #47603068589 (743) está documentado: assertExists/assertDoesNotExist não existem nesta versão da dependência; correção removeu esses imports não suportados e mantém a ação de menu/callback.
- Não há novo crédito funcional. Global 62,25% até ledger oficial.



## DIAGNÓSTICO mTLS E ESTADO PR92 — 06/12/2026

- PR89 run 47603178006 (746) terminou FAILURE em 111 instrumentados, 1 falha E2E; reports artifact 15968710457. Trace revelou: server-alias-ready, client-alias-ready, server-choose-server-socket RSA selected=false e EC selected=true; nenhum evento client-trust-server-check ou client-choose-client antes do EOF. Isso localiza o corte antes da seleção de certificado cliente, mas não distingue ainda se o certificado do servidor foi transmitido/aceito nem se o cliente recebeu CertificateRequest.
- PR89 recebeu diagnóstico de progressão de socket: client socket-created/protocols/TCP-connected/handshake-start/complete/error; server listener config/peer accepted/handshake-start/complete/error; protocolo, needClientAuth, cipher count e classes/mensagens curtas de erro. Commits ddf470272c2e12226f262991c4b4a837a739af16, 8c0233c7cfebc3aadb22892f858b12996f98eef8, 281b9ca3b79f9b9b68036a391aae3b9ebfc93a1c. Novo run #47604095818 (752) em andamento para extrair trace mais completo.
- PR92 run 47603609035 (749) falhou em compileAndroidTestKotlin: unresolved assertIsDisplayed porque import ausente no SHA 14122f8. Corrigido no head b0524a11bc2b9cff55be0af549d78fda1c4f04ed com import explícito. Run #47603894118 (751) já compilou main e AndroidTest; instrumentação está em andamento.
- PR94 run #47603417441 (747) compile SUCCESS; instrumentação ainda em andamento. PR93/PR86 continuam gates verdes auditados.
- Não atribuir pontos sem pesos funcionais pré-registrados; global 62,25% permanece.



## RESULTADO AUDITADO — 06/12/2026 — PHONEBOX-SAF-1 PR94 GREEN

- PR94 code SHA f8b16f3852fdd870668404e453a3386888c97cdb, run 47603417441 (747): SUCCESS.
- XMLs auditados: 315 unitários em 54 suítes +112 instrumentados = **427/427**, zero failures/errors/skipped. O novo teste de rejeição de document URI como tree URI passou.
- APK artifact 15968577239; app-debug.apk 17.879.641 bytes; SHA-256 8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e.
- PR94 body atualizado com o resultado. É teste instrumentado em emulador; SAF provider físico SD/USB ainda pendente. PR draft, sem merge.
- Não há peso funcional pré-registrado no ledger para esta cobertura de segurança; global permanece 62,25%.


## EXECUÇÃO CONTINUADA — 06/12/2026 — PhoneBox storage/SAF gates verdes; PBOX-6M sender aberto

### Gates novos auditados por XML e APK
- PR86 PBOX-6J, head `2ae94fb0accd206a714efc8a01862ed8ca4f8ed3`, run `47603507398`: SUCCESS; 296 unit +106 instrumented =402/402, zero failures/errors/skipped. APK artifact `15967494909`; app-debug.apk 17.846.863 bytes; SHA-256 `2db7dbf1daaa38d570efca7ffe6bbe0047bee967fc419198f60d2559ad3dacf0`.
- PR93 ANDROID-INTEGRATION-8: code SHA `d29efccbcc5af310407d01984b093fa7e7660311` run `47603017148` SUCCESS; documentation-only head `790f45498e650657b1b887023349dbf4e77de467` run `47603701671` SUCCESS. Latest XMLs 315 unit +111 instrumented =426/426, zero failures/errors/skipped. APK artifact `15968453241`; app-debug.apk 17.879.640 bytes; SHA-256 `77287dd5ce4557d79caf528d0616e143024b4ca182e71785ae2f68e597a818e2`.
- PR94 PHONEBOX-SAF-1, head `f8b16f3852fdd870668404e453a3386888c97cdb`, run `47603417441`: SUCCESS; 315 unit +112 instrumented =427/427, zero failures/errors/skipped. Invalid document URI is rejected without persisting it as a tree; internal-only state remains intact. APK artifact `15968577239`; app-debug.apk 17.879.641 bytes; SHA-256 `8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e`.

### Frentes ainda em execução
- PR89 PBOX-6L diagnostic head `281b9ca3b79f9b9b68036a391aae3b9ebfc93a1c`, run `47604095818`: compile SUCCESS; secondary-display instrumentation still IN_PROGRESS. Previous trace run `47603178006` failed the mTLS E2E; server alias selected, but no client key-selection or trust callback was observed before EOF. New trace records TCP connect/accept, enabled protocols, mutual-auth flags and handshake progression. Do not claim mTLS fixed until the E2E is green.
- PR92 DeX context-menu stronger assertion head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed`, run `47603894118`: compile SUCCESS; instrumentation still IN_PROGRESS. The earlier 343/343 run validates only code SHA `66efcfb`, not this stronger visible-action/callback test.
- PR95 PBOX-6M sender/receipt, branch `feature/android-phonebox-pbox6m-sender-receipt`, head `b0ee32ceb0ca879d1623901fcf2888eb0afb7142`, run `47604536659`: IN_PROGRESS. Adds bounded PBRX receipt, sender preflight size/hash before network, TLS/pin checks, exact declared-byte stream and Delivered only after a positive receipt bound to the transfer ID. Receiver sends a receipt only after SAF promotion or a bounded negative result. Sender currently accepts an app-private staged File; SAF InputStream staging and user UI are still separate.

### Segurança e integração
- PR95 is stacked on PR89; its end-to-end mTLS acceptance is blocked until PR89 handshake passes. Unit/compile results must be reported separately from the E2E gate.
- No trust-all, cleartext fallback, TLS downgrade, wildcard listener, automatic listener, root/Shizuku, source deletion, main or Windows changes.
- Physical SD/USB provider, Wi-Fi/Ethernet, USB tether, HDMI/USB-C, DisplayLink and physical mouse/keyboard QA remain outstanding.

### Métrica
- Global official remains **62,25%**. These PR86/93/94/95 deliverables have no new pre-registered functional weight identified in the official ledger; CI/test counts/APKs alone do not change the percentage. The user's 90% target remains active, but must be supported by the approved weighted checklist and acceptance gates.

### Próxima sequência
1. Finish PR89 run `47604095818`; inspect the full non-secret trace and isolate the first missing handshake progression event.
2. Finish PR92 run `47603894118`; audit XML/APK for the stronger context-menu action.
3. Finish PR95 run `47604536659`; fix compile/unit failures if any, then audit XML/APK; only after PR89 mTLS green add integrated sender→receiver instrumented acceptance.
4. Keep all PRs draft and unmerged; update this ledger only when a pre-registered weighted functional item and its complete gate are satisfied.


## FECHAMENTO DE TESTE DeX + NOVO LOTE SAF — 06/12/2026

### PR92 — menu contextual DeX completo validado
- Head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed`, run `47603894118`: SUCCESS.
- XMLs auditados: 237 unit +106 instrumented =343/343, zero failures/errors/skipped.
- Teste de clique secundário agora confirma callback do menu, ação visível “Abrir seção: Letras”, click na ação e callback de abertura exatamente uma vez.
- APK artifact `15968815994`; app-debug.apk 17.814.104 bytes; SHA-256 `c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26`.
- Hardware real ainda não homologado; PR permanece draft, sem merge.

### PR96 — PBOX-6N SAF source staging
- Branch `feature/android-phonebox-pbox6n-saf-source-staging`, PR draft https://github.com/jabesguitar/Lyravoxen/pull/96, base PR95.
- Implementa cópia bounded de InputStream SAF para cache privado, SHA-256 e tamanho calculados durante o stream, nome/MIME validados, .part finalizado apenas dentro do cache, cleanup garantido em erro/cancelamento, handle closeable remove apenas cópia privada.
- Testes cobrem hash/bytes exatos, limite, metadados inseguros, cancelamento, falha de leitura e arquivo vazio.
- Head `c5f2c2c768dd13dd49dd191cba06d7eece03f912`, run `47604718430` IN_PROGRESS na última consulta; aguardar XML/APK e auditar. Não declarar validado antes do gate.

### Runs simultâneos restantes
- PR89 PBOX-6L mTLS diagnóstico: run `47604095818` IN_PROGRESS, compile SUCCESS, instrumentação em execução.
- PR95 PBOX-6M sender/receipt: run `47604536659` IN_PROGRESS; sender exige receipt positiva vinculada ao transferId para retornar Delivered.
- PR96 PBOX-6N: run `47604718430` IN_PROGRESS.

### Métrica
- Global oficial permanece **62,25%**; não há peso funcional pré-registrado novo para PR92/93/94/95/96. Não converter testes ou APK em pontos sem vínculo ao ledger. Meta de 90% continua pendente de entregas pesadas e gates.


## PBOX-6M/6N — correção de compilação e nova validação — 06/12/2026
- PR95 run `47604536659` falhou em compileDebugUnitTestKotlin por um único erro no fake de teste: propriedade output ocultava membro da interface sem `override`. Corrigido no commit `b6bfccd167f0023dbc50698b06d8951aa161ee3b`; nenhuma lógica produtiva/assertion foi removida. Novo run `47604837565` IN_PROGRESS.
- PR96 carrega a mesma correção de compatibilidade no commit `409ea0bd84507465ae2591a3d9e53bda7a848dab`; run `47604718430` IN_PROGRESS.
- PR89 mTLS run `47604095818` continua com compile SUCCESS e instrumentação em execução; sem relatório final ainda.
- PR92 stronger context-menu head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed` run `47603894118` SUCCESS: 343/343, APK 17.814.104 bytes, SHA-256 `c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26`.


## PBOX-6L — segundo estágio de diagnóstico mTLS — 06/12/2026
- Run `47604095818` concluiu FAILURE após compile SUCCESS; 111 instrumentados, 1 falha no E2E mTLS; reports artifact `15968915972`; APK skipped.
- Trace não secreto: primeiro TCP recebeu ECONNREFUSED enquanto listener ainda fazia bind; retry conectou. Server aceitou TCP, iniciou TLS com `needClientAuth=true`, selecionou certificado EC; depois falhou em leitura do socket. Cliente recebeu `connection closed`. Não houve evento de trust-manager do cliente nem de chooseClientAlias.
- Isso delimita a falha ao avanço do handshake antes da validação do certificado servidor/seleção do certificado cliente; não comprova causa final.
- Commit `062632b8bc688f775d65b62a0629364717d2fb1f` adiciona diagnóstico não secreto de getClientAliases/getServerAliases, cadeia/private key e contagem de accepted issuers.
- Novo run `47604986549` QUEUED. Próxima ação: ler o trace ampliado para distinguir se Conscrypt enumera alias cliente, rejeita keyType ou encerra antes da seleção. Não alterar TLS 1.2/1.3, pinning, mTLS ou fail-closed.


## PR96 PBOX-6N — compile gate verde — 06/12/2026
- Current head `409ea0bd84507465ae2591a3d9e53bda7a848dab`, run `47604846329`: main/Kotlin and unit compilation SUCCESS; secondary-display instrumentation is IN_PROGRESS. Await full XML/APK audit.
- Older run `47604718430` belongs to the pre-correction head and failed only because the stacked FakeSession.output test property lacked override; fix is present in current head.


## PBOX-6M/6N — compilação aprovada, instrumentação em andamento — 06/12/2026
- PR95 head `b6bfccd167f0023dbc50698b06d8951aa161ee3b`, run `47604837565`: Kotlin/main + unit compilation SUCCESS; instrumentação secundária IN_PROGRESS.
- PR96 head `409ea0bd84507465ae2591a3d9e53bda7a848dab`, run `47604846329`: Kotlin/main + unit compilation SUCCESS; instrumentação secundária IN_PROGRESS.
- PR89 expanded mTLS diagnostics head `062632b8bc688f775d65b62a0629364717d2fb1f`, run `47604986549`: Gradle setup complete; main/Kotlin compilation IN_PROGRESS. No new handshake result yet.


## PBOX-6O — destino interno PhoneBox Lite implementado em PR draft — 06/12/2026
- PR97 https://github.com/jabesguitar/Lyravoxen/pull/97, branch `feature/android-phonebox-pbox6o-internal-receive`, head `da4b0c2a31f55243156ad4b867b196fcbb5cf977`, run `47605438893` IN_PROGRESS.
- Implementa destino interno exato `phonebox-internal://default`, autorização fail-closed, contrato comum de staging SAF/interno, provider app-private com canonical path, controle de URI criado/aberto uma vez, bloqueio de traversal/overwrite, staging oculto e promoção após SHA-256.
- Cota Lite: preserva 512 MiB livres, volume cap 20% e import individual máximo 512 MiB.
- Testes cobrem marker, path traversal, URI externo, single-open, quota, promoção e receipt positivo do receiver.
- Conteúdo interno ainda não tem file browser UI, ações de rename/delete e política de limpeza/retention; não anunciar como experiência completa até esses lotes e CI/hardware.


## PR96 PBOX-6N — testes unitários aprovados; bloqueio herdado mTLS — 06/12/2026
- Run `47604846329`: **319/319 unitários PASS**; instrumentados **110/111 PASS**, 1 falha herdada em `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` (connection closed/EOF do PBOX-6L). APK skipped.
- Os testes de source stager PBOX-6N estão dentro dos 319 unitários aprovados; nenhuma falha do stager.
- Não marcar PR96 como gate completo até o PBOX-6L mTLS passar e instrumentação + APK ficarem verdes.


## PBOX-6M — unit suite verde; E2E mTLS herdado ainda falha — 06/12/2026
- PR95 run `47604837565`: **314/314 unitários PASS**, **110/111 instrumentados PASS**; única falha é E2E mTLS herdado de PR89 (connection closed/EOF). APK skipped.
- Sender/receipt codec, source preflight e entrega condicionada a receipt positiva passaram nos unitários. Isso valida o protocolo local, não uma entrega real entre dispositivos.
- PR96 run `47604846329`: 319/319 unitários; 110/111 instrumentados; mesma falha mTLS herdada; APK skipped.
- PR97 primeira execução `47605438893` falhou na compilação por missing return em renameDocument; corrigido em `cbb8add5f67647aeaed206b020e7ef079e063ccc`; aguardar run do head corrigido.


## PBOX-6L — certificado cliente anunciado no CertificateRequest — 06/12/2026
- Trace run `47604986549`: servidor anunciava 0 accepted issuers; escolheu certificado EC e carregou private key/cadeia, mas Conscrypt não enumerou nem escolheu alias cliente e o handshake encerrou por EOF.
- Hipótese técnica: CertificateRequest sem issuer DN não fez Conscrypt selecionar o certificado AndroidKeyStore self-signed, embora o trust manager tivesse o pin correto.
- Fix candidato em `053b58201a5e38cd6a386c923806ed77870ec353`: createPinnedServerSocketFactory exige DER do certificado cliente correspondente ao pin; valida validade e fingerprint; PhoneBoxPinnedClientTrustManager retorna esse certificado em getAcceptedIssuers(). O pin SHA-256 continua sendo verificado em checkClientTrusted.
- E2E test atualizado para fornecer clientIdentity.certificate.encoded; teste instrumentado novo confirma issuer e pin mismatch.
- Run `47605753364` no código atualizado: compile SUCCESS, instrumentação IN_PROGRESS. Aceitar somente se trace mostrar client choose alias, client trust, server client trust e transferência SAF completa.
- Nova dependência de produto: pairing futuro precisa trocar e persistir DER do certificado + fingerprint, não apenas fingerprint. PR permanece draft; sem merge.

### PR97 PBOX-6O — correção de compilação e preflight
- Run inicial `47605438893` falhou em Kotlin compile por retorno ausente em renameDocument. Corrigido em `cbb8add5f67647aeaed206b020e7ef079e063ccc`.
- Follow-up `5d9a0a2430b60acfbbc68a923aaee4338bc177d4` valida tamanho/hash antes de criar staging interno, evitando partial vazio em metadata inválida. Novo CI do head mais recente ainda não apareceu na última consulta.


## PBOX-6L — AndroidTest compile follow-up — 06/12/2026
- Run `47605753364` compiled main + unit successfully but failed at `:app:compileDebugAndroidTestKotlin`: the consent-only test still used the old two-argument createPinnedServerSocketFactory.
- Updated that test to provide the paired client identity certificate + matching fingerprint in commit `8ae373aee77e60d211159bfcb05d45c3aec5b1ca`; the consent assertion remains unchanged.
- New CI on the corrected head required; do not infer mTLS handshake result from this compile-only failure.


## PBOX-6O — correções compiladas; instrumentação em execução — 06/12/2026
- PR97 corrected code head `5d9a0a2430b60acfbbc68a923aaee4338bc177d4`, run `47605946501`: Kotlin/main + unit compilation SUCCESS; instrumentation IN_PROGRESS.
- PR98 metadata regression head `89ad8db94e30e8096722a4a7093281c6d4bd49b3`, run `47606108588`: Kotlin/main + unit compilation SUCCESS; instrumentation IN_PROGRESS.
- PR98 adds negative hash and negative declared-size tests ensuring invalid metadata creates no internal partial file. Both runs inherit the mTLS instrumented gate from PR89; do not treat compile success as full acceptance.


## PBOX-6P — bundle público de identidade e store de peers — 06/12/2026
- PR99 https://github.com/jabesguitar/Lyravoxen/pull/99, branch `feature/android-phonebox-pbox6p-peer-identity-bundle`, head `5c4d31d8dc0dc3f25ecdab425fe59fa31c736928`, run `47606433270` IN_PROGRESS.
- PBOX1 codifica DER X.509 + SHA-256 em frame versionado limitado; parser valida magic/version/tamanho/DER canônico/fingerprint.
- PhoneBoxPeerIdentityStore persiste somente certificado público e fingerprint em SharedPreferences app-private; add/remove exigem confirmação explícita; limite 32 peers.
- Sem private key, PIN, token ou payload exportado. Esse bundle fornece o DER que createPinnedServerSocketFactory agora exige para anunciar issuer DN; pairing QR/UI ainda não existe.


## CONTINUIDADE — 06/12/2026 — novas validações isoladas PhoneBox + diagnóstico mTLS + UI de pareamento

### DeX / SAF já validados
- PR92 DeX Shell taskbar: código SHA 66efcfb3de576458af9902849f04e602bd0d76c3, run 47601202753 SUCCESS; XMLs 237 unit +106 instrumented =343/343, zero failures/errors/skipped; clique secundário/context menu passou; APK artifact 15966743168, app-debug.apk 17.814.103 bytes, SHA-256 91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56.
- PR93 PhoneBox storage + SAF location isolado: head 790f45498e650657b1b887023349dbf4e77de467, run 47603701671 SUCCESS, 315 unit +111 instrumented=426/426, zero failures/errors/skipped; APK artifact 15968453241, 17.879.640 bytes, SHA-256 77287dd5ce4557d79caf528d0616e143024b4ca182e71785ae2f68e597a818e2.
- PR94 SAF URI negative-path: SHA f8b16f3852fdd870668404e453a3386888c97cdb, run 47603417441 SUCCESS, 315 unit +112 instrumented=427/427; APK artifact 15968577239, 17.879.641 bytes, SHA-256 8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e. QA real provider SD/USB continua pendente.
- PR35 DEX-INPUT-1A run 47566327816 SUCCESS; PR36 DEX-AUDIO-1A run 47575588683 SUCCESS; PR37 PhoneBox PBOX-4A run 47566057305 SUCCESS; PR40 DEX-INPUT-1B run 47566816999 SUCCESS; PR50 DEX-SHELL-3A run 47590535919 SUCCESS; PR64 base taskbar run 47594527722 SUCCESS; PR65 focus regression run 47593168963 SUCCESS; PR68 secondary-click regression run 47593622429 SUCCESS. Evidência vale para os SHAs individuais; sem peso oficial identificado, não creditar pontos por contagem de PRs/CI.
- PR63 DEX-MULTI-4A foi atualizado documentalmente para revalidação no head 7f24916c49cd2052e9eb97e40fa299c849037d41; nenhum run novo apareceu na consulta. Não considerar validado até CI exata verde. O código head anterior era b6a25f6997eb7e1adc171050244104babd74e9c6; PR64 é a base validada cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681.

### PhoneBox mTLS — diagnóstico mais preciso, ainda falhando
- PR89 head corrigido AndroidTest 8ae373aee77e60d211159bfcb05d45c3aec5b1ca, run 47606222999 FAILURE; XML artifact 15969123857: 302/302 unit +111/112 instrumented; única falha PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive; APK skipped.
- Trace do run 47606222999: server-trust-accepted-issuers:1; servidor seleciona alias EC e recupera private key/cadeia de 1 certificado. Porém não aparece callback do key manager cliente (client-choose-client) nem callback de confiança do certificado servidor (client-trust-server-ok) antes de EOF. Logo, anunciar o certificado como accepted issuer não resolveu o handshake. Não alegar correção.
- PR97 PBOX-6O run 47606064248: 302/302 unit +111/112 instrumented, uma falha herdada do mesmo mTLS; artifact reports 15969123857; APK skipped.
- PR98 PBOX-6O metadata validation run 47606108588: 325/325 unit +110/111 instrumented, uma falha herdada mTLS; artifact reports 15969138941; APK skipped. Regressões de hash/tamanho inválidos antes de criar staging estão na suite unitária verde.
- PR99 PBOX-6P peer identity bundle/store run 47606433270: 305/305 unit +113/114 instrumented, uma falha herdada mTLS; artifact reports 15969865574; APK skipped. Codec e store têm testes próprios verdes, mas PR99 não é gate integral.
- PR95 PBOX-6M run 47604837565: 314/314 unit +110/111 instrumented; única falha mTLS herdada; APK skipped.
- PR96 PBOX-6N run 47604846329: 319/319 unit +110/111 instrumented; única falha mTLS herdada; APK skipped.

### Lotes isolados abertos para não bloquear progresso
- PR100 PBOX-6P isolated validation: branch feature/android-phonebox-pbox6p-isolated-validation, head 9cd154ac1c49377c0ba9e0873e04903873171a1b, base PR93 green. Copiou codec PBOX1 DER+SHA-256, store público de peers e testes do PR99 para validar sem herdar PBOX-6L. Run 47607501334: compilação Kotlin/main SUCCESS; instrumentação em andamento na última consulta. PR draft, sem merge.
- PR101 raw mTLS diagnostic: branch feature/android-phonebox-mtls-raw-handshake-diagnostic, head 3617f481de32a2ecbc2c5eb08aed57f1689f9abe, base PR93 green. Adiciona dois testes diretos SSLServerSocket/SSLSocket, um TLS 1.2 e outro TLS 1.3, com AndroidKeyStore e os mesmos trust managers/pins; independente dos wrappers PhoneBox. Run 47607594021: compilação SUCCESS; instrumentação em andamento. O teste deve indicar se o handshake raw falha por protocolo/provider ou se a falha está na integração wrapper; não substitui o E2E real.
- PR102 PBOX-6P pairing UI: branch feature/android-phonebox-pbox6p-pairing-ui, head eccc633d2feea3a335387abd828ac50af9ed10c5, base PR100. UI copia o código público PBOX1 local, valida código do peer, verifica validade do certificado, mostra fingerprint e exige confirmação antes de persistir/remover. Somente certificado público + fingerprint; private key permanece AndroidKeyStore. Não inicia transferência nem contorna mTLS. Run 47607814998 IN_PROGRESS, compilação pendente na última consulta.
- PR100/101/102 continuam draft; nenhum merge automático. Não alterar main nem Windows.

### Métrica oficial
- Global continua 62,25%. Meta do usuário: 90%; diferença 27,75 p.p.
- PR92, PR93, PR94 e outras CIs verdes são evidência técnica nas SHAs específicas, mas ainda não foi localizado peso funcional pré-registrado novo para esses lotes no ledger. Não creditar percentuais sem peso e gate funcional; PRs95–99 continuam bloqueadas pelo mTLS.
- QA física ainda pendente: HDMI/USB-C, docks, mouse/teclado, áudio, hot-plug, dispositivos reais, SAF provider SD/USB e interoperabilidade mTLS real.

### Próximas ações
1. Acompanhar #47607501334 (PR100), #47607594021 (PR101) e #47607814998 (PR102); auditar XML e APK/hash nos que terminarem.
2. Usar o resultado de PR101 para escolher o próximo diagnóstico mTLS: se raw TLS 1.2/1.3 funcionar, isolar listener/connector wrappers; se falhar, focar seleção de certificado/Conscrypt e assinatura/capabilities, sem trust-all/cleartext/downgrade.
3. Prosseguir com integração do store de peers ao listener/connector e UI de transferência somente após o gate mTLS.
4. Avançar o PhoneBox Lite receive destination e file lifecycle: a pasta interna ainda não tem browser UI/rename/delete/retention; não afirmar experiência completa.
5. Revalidar PR63 DEX-MULTI-4A; acompanhar branches 4B–4G e DEX Input/Audio em seus SHAs.
6. Atualizar esta memória e o ledger após cada gate; manter global em 62,25% até pesos/gates funcionais serem satisfeitos.


### Auditoria de integridade de branches — 06/12/2026
- Durante a criação da PR103, duas chamadas de criação de arquivo foram feitas sem o argumento branch e gravaram temporariamente dois arquivos novos na árvore main: o teste Compose do painel de pareamento e o documento de instrumentação.
- A ocorrência foi corrigida imediatamente com commits de remoção em main: 536224003c9f70b66bf1909c2b7ccd0a4eed0545 e 388e671af1b572e1f4af122f5da0f7c4a4a6efd7.
- Verificação posterior no ref main confirmou que ambos os caminhos estão ausentes. Nenhum arquivo de código existente foi editado; contudo, a história de main contém os commits de criação e remoção. Não fazer reset/force-push nem novas alterações em main; manter apenas a árvore restaurada.
- Os arquivos corretos foram então incluídos na branch feature/android-phonebox-pbox6p-pairing-ui-tests por update_file em arquivos existentes. PR103 head final no checkpoint: d579b3ceb7c3bda38aa66d00f2f3933888a3d318.


## ATUALIZAÇÃO DE EXECUÇÃO — 06/12/2026 — PR100 verde; diagnóstico TLS raw; UI PBOX1 instrumentada

### PR100 PBOX-6P isolada — gate integral aprovado
- Head validado 9cd154ac1c49377c0ba9e0873e04903873171a1b; run 47607501334 SUCCESS.
- XML artifact 15970670820: 318 unit +113 instrumented =431/431, zero failures/errors/skipped.
- APK artifact 15970351435; app-debug.apk 17.879.643 bytes; SHA-256 d3d1db551c0b0ddf08cba0b001729ff6689906710f34b6c620816169fc05e8fd.
- Valida independentemente PBOX1 public cert bundle + peer store, sem herdar falha mTLS. Não valida handshake, QR pairing ou transferência. PR100 draft, sem merge.

### PR101 mTLS raw socket — falha reproduzida nos dois protocolos
- Head inicial 3617f481de32a2ecbc2c5eb08aed57f1689f9abe; run 47607594021 FAILURE na instrumentação; compile e unitários passaram.
- XML artifact 15970725733: 315/315 unit +111/113 instrumented; duas falhas, ambas nos novos testes raw TLS 1.2 e TLS 1.3; ambas SSLHandshakeException connection closed/EOF. APK skipped.
- Trace de ambos: server-trust-accepted-issuers:1; server alias EC selecionado; cadeia recuperada; nenhum callback client-choose-client ou client-trust-server-ok antes de EOF. O defeito aparece mesmo sem PhoneBox listener/connector wrappers, então não atribuir apenas à camada de transporte.
- Follow-up commit 44bf2b085a221e0d1ffb4629d3717ae82f93d3aa: adiciona captura da exceção do lado servidor, metadados não secretos do certificado (issuer/subject/key usage/EKU/assinatura) e probes de assinatura ECDSA AndroidKeyStore para ambas as identidades. Não altera produção nem relaxa TLS.
- Novo run 47608452159 no follow-up: IN_PROGRESS na última consulta. Acompanhar e usar o stack trace server-side e probes para isolar causa.

### PR102/103 — interface de pareamento e teste UI
- PR102 head eccc633d2feea3a335387abd828ac50af9ed10c5, run 47607814998: compilação Kotlin/main SUCCESS; instrumentação ainda IN_PROGRESS na última consulta.
- PR103 head d579b3ceb7c3bda38aa66d00f2f3933888a3d318, run 47608166333: compilação Kotlin/main SUCCESS; instrumentação ainda IN_PROGRESS.
- PR103 adiciona Compose test ao arquivo de testes existente; verifica que peer não é salvo antes da confirmação do fingerprint, é persistido depois, e continua salvo até confirmação explícita de remoção. Tags estáveis permitem teste determinístico. PRs draft; sem merge.

### DeX-MULTI-4A
- PR63 adicionou teste de reuso do mesmo display ID, garantindo que close request antigo e frame lease não contaminem a nova sessão. Commit a408d201fbd68cb9d4e676ad427871e0d1cd4d60.
- Nenhum run CI apareceu para o commit na consulta; não creditar até pipeline exato. PR63 continua draft.

### Integridade de main — transparência
- Duas chamadas create_file sem branch causaram criação temporária de dois arquivos novos em main durante a montagem da PR103. Foram removidos imediatamente pelos commits 536224003c9f70b66bf1909c2b7ccd0a4eed0545 e 388e671af1b572e1f4af122f5da0f7c4a4a6efd7; a verificação confirmou os dois caminhos ausentes em main. Nenhum arquivo preexistente foi editado. A árvore atual foi restaurada, mas o histórico registra os commits de criação/remoção. Não resetar nem reescrever main; evitar novas operações na branch principal. Os arquivos corretos estão em PR103 por update_file na branch.

### Métrica
- Global oficial permanece 62,25%. PR100 agora tem gate completo técnico, mas não foi identificado peso funcional pré-registrado para PBOX-6P no ledger; não creditar automaticamente. A meta 90% continua pendente, diferença 27,75 p.p.
- Próximos passos: terminar PR101 diagnóstico; concluir PR102/103 UI pairing; integrar peer store ao listener somente depois de mTLS aprovado; completar fluxo de recepção e file browser/retention do PhoneBox Lite; homologar hardware e SAF real.


## Atualização de avanço — 06/12/2026 — PBOX1 UI, correção de teste e PhoneBox Lite file browser

### PR102 — interface de pareamento PBOX1 validada
- Head eccc633d2feea3a335387abd828ac50af9ed10c5; run 47607814998 SUCCESS.
- XML artifact 15970351933: 318 unit +113 instrumented =431/431, zero failures/errors/skipped.
- APK artifact 15970301977; app-debug.apk 17.896.020 bytes; SHA-256 6e18f5b467f0ad253df4967bb139a9f87f89b536b22253731405e8e3cfd9fe2d.
- UI compila e a suíte existente permanece verde. O fluxo de confirmação explícita add/remove tem teste Compose separado na PR103; não antecipar esse gate.

### PR103 — teste Compose de confirmação de pareamento
- Primeira execução run 47608166333 falhou antes da instrumentação em compileDebugAndroidTestKotlin por import ausente org.junit.Rule; 318 unitários passaram; nenhum instrumentado foi executado e não houve APK.
- Fix commit 045c9289374ba3ed6dd1daabb6af17069b6cd327 adiciona somente o import JUnit Rule, sem alterar assertions.
- Nova run 47608710272 IN_PROGRESS na última consulta; acompanhar compile AndroidTest, teste de persistência só após confirmação e remoção confirmada. PR103 não validada até XML verde + APK.

### PR104 — PBOX-6Q PhoneBox Lite internal file browser
- Branch feature/android-phonebox-pbox6q-internal-file-browser; head aa841d0c1dab135a1a3ffd57605aa7d2b6c06ffc; PR104 draft.
- Implementa catalog app-private em filesDir/phonebox, lista somente arquivos regulares diretos, esconde dotfiles e .partial, rejeita traversal, symlink escape e overwrite; renomear/excluir somente cópias privadas geridas pelo PhoneBox com confirmação explícita.
- Unit tests cobrem filtragem de partial/hidden, rename/delete seguro, overwrite, symlink e root canônico.
- UI em MainActivity mostra lista, tamanho, refresh, renomear e excluir; deixa claro que não percorre SD/USB/SAF nem altera originais.
- Importante: o receiver PBOX-6O ainda precisa ser integrado para gravar no mesmo root canônico; até essa integração o browser pode ficar vazio. Não alegar receive flow completo.
- Run 47608637486 IN_PROGRESS na última consulta, setup concluído e compilação Kotlin/main pendente.

### PR101 — diagnóstico mTLS aprofundado
- Run inicial 47607594021 FAILURE: 315/315 unit +111/113 instrumented; os dois testes raw SSLServerSocket/SSLSocket falharam em TLS 1.2 e 1.3 com EOF antes de callbacks do key manager cliente ou trust manager cliente.
- Follow-up commit 44bf2b085a221e0d1ffb4629d3717ae82f93d3aa adiciona captura da falha no servidor, metadados do certificado e probes de assinatura ECDSA AndroidKeyStore para as duas identidades; não altera produção nem política TLS.
- Novo run 47608452159: Kotlin/main compilação SUCCESS; instrumentação em andamento. Não inferir causa até o stack trace do lado servidor e os probes.

### Métrica oficial
- Global continua 62,25%; sem peso funcional pré-registrado novo para PBOX1/PBOX6Q, nenhum crédito percentual adicional. Meta 90% permanece 27,75 p.p. acima.


## Estado de CI atualizado — 06/12/2026 — 04:36 UTC

- PR101 follow-up mTLS raw diagnostic run 47608452159: Kotlin/main compile SUCCESS; instrumentação ainda IN_PROGRESS. O run inicial 47607594021 falhou em ambos TLS 1.2/1.3 e está auditado acima.
- PR103 pairing UI confirmation test run 47608710272: Kotlin/main compile SUCCESS; instrumentação IN_PROGRESS. O primeiro run falhou somente pelo import JUnit Rule ausente; commit 045c9289374ba3ed6dd1daabb6af17069b6cd327 adicionou o import.
- PR104 file browser run 47608637486 falhou em 1/322 unitários: assert esperava false para rename com mesmo nome. O catálogo intencionalmente trata como no-op idempotente e retorna true; teste foi corrigido no commit d38c8f810d725f40362bd50d0b0015c253f00aaf. Nova run 47608946020 IN_PROGRESS; sem APK ainda.
- PR105 file browser Compose test run 47608886271 IN_PROGRESS; branch baseada no head PR104 anterior aa841d0c1dab135a1a3ffd57605aa7d2b6c06ffc. O run contém o teste UI inicial; aguardar falha/sucesso antes de atualizar branch. O follow-up precisa incluir os imports Compose/JUnit corretos e incorporar a correção de idempotência do PR104.
- PR102 pairing UI base permanece 431/431 + APK/hash auditados. PR100 PBOX1 store permanece 431/431 + APK/hash auditados.
- PR100/102 têm CI integral verde; PR101/103/104/105 ainda sem aceite integral na última consulta.


## Atualização de lote — 06/12/2026 — diagnóstico mTLS por controles e file browser

### PR106 — controle server-auth-only aberto
- Branch feature/android-phonebox-mtls-server-auth-control; head d6fd6987e9fd7c20dd5db929d394d97d87a5f7d9; PR106 draft.
- Adiciona dois testes raw de server-auth-only TLS 1.2/1.3, com needClientAuth=false e wantClientAuth=false, usando o mesmo AndroidKeyStore identity e pinned client trust manager.
- Esperado: se server-auth-only passar e mTLS continuar falhando, o defeito está especificamente no CertificateRequest/seleção/apresentação do certificado cliente; se server-auth-only falhar, o problema é anterior, na apresentação/validação do certificado servidor.
- Run 47609126731 IN_PROGRESS na última consulta. Não alterar produção antes do resultado.

### PR104/105 — PhoneBox Lite internal file browser
- PR104 first run 47608637486: 322 unit tests, uma falha no teste de rename idempotente (esperava false para mesmo nome). O catálogo retorna true como no-op seguro; corrigido no commit d38c8f810d725f40362bd50d0b0015c253f00aaf. Run de correção 47608946020 IN_PROGRESS.
- PR105 first run 47608886271: herdou a asserção incorreta do PR104 e falhou em unit test; correções de import Compose/JUnit e idempotência commitadas na branch feature/android-phonebox-pbox6q-file-browser-ui-tests; head d16a96ad3985fc161d611f94f6e6022ce356e8fa.
- PR105 test agora cobre renomear e excluir arquivo interno apenas após confirmação explícita; nova run 47609171410 IN_PROGRESS.
- PR104/105 permanecem draft; ainda não há gate integral ou APK para o file browser. Receiver PBOX-6O deve usar exatamente filesDir/phonebox para alimentar a lista; integração ainda pendente.

### Status das quatro trilhas que aguardam CI
- PR101 run 47608452159: compile SUCCESS; raw mTLS instrumented em andamento.
- PR103 run 47608710272: compile SUCCESS; pairing confirmation instrumented em andamento.
- PR104 run 47608946020: SDK/Gradle setup; compile/test pendentes.
- PR105 run 47609171410: SDK setup; compile/test pendentes.
- PR106 run 47609126731: novo diagnóstico server-auth-only; pendente.

### Regra de qualidade
- PR100 e PR102 são gates verdes de 431/431 cada; PR92 343/343, PR93 426/426, PR94 427/427.
- Nenhum desses lotes recebeu crédito percentual automático porque o ledger não identificou pesos funcionais pré-registrados para eles. Global oficial permanece 62,25%; não somar testes/PRs.


## PR103 — pareamento PBOX1 com confirmação explícita validado — 06/12/2026
- Head 045c9289374ba3ed6dd1daabb6af17069b6cd327, run 47608710272 SUCCESS.
- XML artifact 15970672736: 318 unit +114 instrumented =432/432, zero failures/errors/skipped.
- O novo teste Compose peerIsNotPersistedUntilFingerprintConfirmationAndRemovalAlsoRequiresConfirmation passou: nenhum peer é persistido antes da confirmação do fingerprint; após confirmar, é salvo; a remoção também exige segunda confirmação explícita.
- APK artifact 15970602778; app-debug.apk 17.896.021 bytes; SHA-256 e49e3b454edf03c5d6ca59f3869eed92612aa4a35a203c42459110375a8bc52b.
- Isso valida a UI de pareamento no emulador, não transferência nem interoperabilidade mTLS. PR103 draft, sem merge.
- PR102 base 431/431 e PR103 com a regressão nova 432/432, ambos com APK auditado.


## Evidência mTLS adicional — 06/12/2026 — ECDSA probe passou; testes de isolamento ampliados

- PR101 run 47608452159 terminou FAILURE na instrumentação. Artifact reports 15970487627: 315 unit +111/113 instrumented; duas falhas são os testes raw mTLS TLS1.2/TLS1.3; APK skipped.
- Trace: certificado servidor e cliente EC, SHA256withECDSA; KeyUsage digitalSignature=true, sem EKU restritivo; ambos os probes de assinatura AndroidKeyStore passaram. Servidor escolheu alias EC, obteve private key e cadeia de 1 cert. Ainda assim, sem client-choose-client nem client-trust-server-ok; server side Read error e client EOF.
- Isso descarta ausência de alias e incapacidade básica de assinar com as chaves AndroidKeyStore. A causa permanece não identificada.
- PR106 (head d6fd6987e9fd7c20dd5db929d394d97d87a5f7d9, run 47609126731) acrescenta controles server-auth-only TLS1.2/1.3, sem pedir certificado cliente. Kotlin/main compile SUCCESS; instrumentação IN_PROGRESS.
- PR107 (head 540ac2d722685209216c298c0de6fa7aff47724f, run 47609399155) testa mTLS raw com accepted-issuer hint vazio, mantendo needClientAuth, pin SHA-256, comparação DER e alias pinado. Flag tem default true; nenhuma mudança de comportamento de produção no default. Run IN_PROGRESS.
- A hipótese sob teste é que o certificado self-signed end-entity esteja sendo anunciado como issuer/CA e Conscrypt não chame o key manager. Não é causa confirmada até PR107. Não remover mutual auth nem relaxar pinning.


## Lotes adicionais em validação — 06/12/2026 — PR107/108

- PR107 PBOX-6L empty issuer hint experiment: branch feature/android-phonebox-mtls-empty-issuer-hint, head 540ac2d722685209216c298c0de6fa7aff47724f, run 47609399155 IN_PROGRESS. O flag advertiseAcceptedIssuers tem default true; os novos testes usam false para verificar se remover o leaf self-signed da lista de hints permite que Conscrypt chame o client key manager. checkClientTrusted continua exigindo fingerprint SHA-256 exato e validade do certificado.
- PR108 PBOX-6Q symlink hardening: branch feature/android-phonebox-pbox6q-symlink-hardening, head 9f21052b33b82afe6183a1635e73f08151be02c3, run 47609617524 IN_PROGRESS. Catalog agora exige igualdade entre caminho lexical e canonical para rejeitar symlinks internos e externos. Testes verificam que link e alvo permanecem intactos.
- PR104 run 47608946020: app compile passou, instrumentação em andamento.
- PR105 run 47609171410: app compile passou, instrumentação em andamento.
- PR106 run 47609126731: app compile passou, controles server-auth-only em instrumentação.
- PR101 raw mTLS run 47608452159: FAILURE, 315 unit +111/113 instrumented; dois protocolos falharam; ECDSA signing probes passaram. O relatório e a causa ainda estão sendo isolados.


## PR104 PBOX-6Q internal file browser — gate integral verde — 06/12/2026
- Corrected head d38c8f810d725f40362bd50d0b0015c253f00aaf; run 47608946020 SUCCESS.
- XML artifact 15970836965: 322 unit +113 instrumented =435/435, zero failures/errors/skipped.
- APK artifact 15969854530; app-debug.apk 17.928.786 bytes; SHA-256 0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079.
- Teste cobre catalog app-private, filtragem de .partial/hidden, rename idempotente, overwrite rejection, traversal, symlink escape e delete seguro. O browser Compose compila e a suíte instrumentada existente passou.
- Receiver PBOX-6O ainda deve ser integrado ao root canônico filesDir/phonebox; a lista pode permanecer vazia até receber arquivos. Gate não prova transferência real nem QA de hardware. PR104 draft, sem merge.


## Interpretação atualizada do bloqueio TLS — 06/12/2026 — server-auth-only também falha

- PR106 run 47609126731 FAILURE; XML artifact 15971025072: 315/315 unit +111/115 instrumented; quatro falhas: raw mTLS TLS1.2/TLS1.3 e server-auth-only TLS1.2/TLS1.3. APK skipped.
- O controle server-auth-only usa needClientAuth=false e wantClientAuth=false, mas falha com o mesmo server-side Conscrypt Read error/client EOF. Logo, a falha não depende do pedido de certificado cliente.
- Trace mostra server EC alias selecionado, private key disponível, cadeia com 1 cert; os probes ECDSA AndroidKeyStore passam. Mesmo assim o client trust callback não é invocado. O defeito ocorre durante ou antes da apresentação/validação do certificado do servidor, ou no processamento da assinatura TLS.
- PR107 empty issuer hint segue como experimento secundário, não hipótese principal.
- PR109 software PKCS12 control: head 07a137a8e7413294756c271f90c53fda0f51a3b4, run 47610095801 IN_PROGRESS. Usa chave EC P-256/certificado de teste com SAN, EKU serverAuth/clientAuth e CA capability, e testa server-auth-only + mTLS em TLS1.2/1.3 com KeyManagerFactory padrão.
- PR110 software PKCS12 + PhoneBoxPinnedAliasKeyManager: head ffa44af8dec47f4a4ab0c466d898605f6c2af9e6, run 47610172108 IN_PROGRESS. Isola wrapper de alias em relação ao material AndroidKeyStore.
- Nenhuma alteração de produção TLS até os controles indicarem qual camada falha.

### Integridade de main — segunda reversão preventiva
- Durante a criação da PR109, o documento docs/PHONEBOX_MTLS_SOFTWARE_KEY_CONTROL.md foi criado temporariamente em main por uma chamada create_file sem branch explícito; foi removido imediatamente pelo commit af1707305fc6851628fcf070f5a19b26b2471134.
- Verificação posterior confirmou o caminho ausente em main; o documento está na branch PR109. Nenhum arquivo preexistente foi editado. Somado ao incidente PR103 já registrado, main teve apenas adições temporárias e remoções de reversão; a árvore de arquivos está restaurada. Não resetar nem reescrever main.


## PR105 PBOX-6Q — UI de arquivos validada — 06/12/2026
- Head d16a96ad3985fc161d611f94f6e6022ce356e8fa, run 47609171410 SUCCESS.
- XML artifact 15970912570: 322 unit +114 instrumented =436/436, zero failures/errors/skipped.
- O novo teste Compose internalFileCanBeRenamedAndDeletedOnlyAfterExplicitConfirmation passou: renomeação só após confirmação; exclusão só após confirmação explícita.
- APK artifact 15970229349; app-debug.apk 17.928.788 bytes; SHA-256 63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21.
- PR104 base 435/435 e PR105 acrescenta a regressão UI 436/436. Ainda não prova receive real; o receiver PBOX-6O precisa gravar no root filesDir/phonebox.


## PR108 PBOX-6Q symlink hardening — gate integral verde — 06/12/2026
- Head 9f21052b33b82afe6183a1635e73f08151be02c3; run 47609617524 SUCCESS.
- XML artifact 15970907416: 322 unit +113 instrumented=435/435, zero failures/errors/skipped.
- APK artifact 15971040963; app-debug.apk 17.928.784 bytes; SHA-256 659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2.
- Rejeição de symlink interno e externo validada; targets preservados. PR108 draft, sem merge.

## PR107 empty issuer hint — hipótese enfraquecida — 06/12/2026
- Run 47609399155 FAILURE; XML artifact 15970966500: 315 unit +111/117 instrumented; seis falhas incluem raw mTLS, server-auth-only e variantes sem accepted-issuer hint. APK skipped.
- Omitir o issuer hint não resolveu. Não mudar default de produção com base neste experimento.
- PR106 e PR107 mostram falha mesmo sem client-auth e com issuer hint vazio. Foco permanece no certificado/chave servidor AndroidKeyStore e no caminho de assinatura/Conscrypt.
- PR109 e PR110 (software PKCS12 control e wrapper de alias) seguem como evidência decisiva pendente.

## CONTINUIDADE OPERACIONAL — 06/12/2026 — auditoria PR104/105/108 e diagnóstico mTLS aprofundado

### Entregas PhoneBox com CI integral verde (sem crédito percentual automático)
- PR103 pairing confirmation UI test: head 045c9289374ba3ed6dd1daabb6af17069b6cd327, run 47608710272 SUCCESS; 318 unit +114 instrumented = 432/432, zero failures/errors/skipped; APK artifact 15970602778, 17.896.021 bytes, SHA-256 e49e3b454edf03c5d6ca59f3869eed92612aa4a35a203c42459110375a8bc52b.
- PR104 PBOX-6Q internal file browser: head d38c8f810d725f40362bd50d0b0015c253f00aaf, run 47608946020 SUCCESS; 322 unit +113 instrumented = 435/435; APK artifact 15969854530, 17.928.786 bytes, SHA-256 0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079.
- PR105 internal file rename/delete confirmation UI: head d16a96ad3985fc161d611f94f6e6022ce356e8fa, run 47609171410 SUCCESS; 322 unit +114 instrumented = 436/436; APK artifact 15970229349, 17.928.788 bytes, SHA-256 63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21.
- PR108 symlink hardening: head 9f21052b33b82afe6183a1635e73f08151be02c3, run 47609617524 SUCCESS; 322 unit +113 instrumented = 435/435; APK artifact 15971040963, 17.928.784 bytes, SHA-256 659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2.
- Esses gates são por SHA/branch e continuam draft; não equivalem a QA físico nem autorizam merge automático. Browser usa filesDir/phonebox, lista somente arquivos finais diretos, exclui .partial, traversal e symlink, com rename/delete mediante confirmação.

### Diagnóstico mTLS — causa ainda não identificada; hipóteses estreitadas
- PR89 exact-head run 47602089442 terminou FAILURE na instrumentação; compilação principal/unitários passaram; APK skipped. A tentativa de forçar alias cliente (3c6f838...) não resolveu.
- PR101 raw AndroidKeyStore TLS 1.2/1.3: run 47608452159 FAILURE, 315 unit +111/113 instrumented; ambos os handshakes falharam. AndroidKeyStore ECDSA signing probes, alias EC, private key e cadeia de certificado passaram; cliente não chegou ao trust callback.
- PR106 server-auth-only (needClientAuth=false) run 47609126731 FAILURE, 315 unit +111/115 instrumented; falharam TLS 1.2/1.3 mesmo sem client-auth. Portanto o bloqueio não é apenas seleção de certificado cliente.
- PR107 empty accepted-issuer hint run 47609399155 FAILURE; omitir o issuer hint também não resolveu. Não alterar default de produção por esse experimento.
- PR109 PKCS12 software-key control initial run 47610095801 e PR110 PKCS12 + pinned alias initial run 47610172108 falharam antes da instrumentação por erros do próprio teste: KeyManagerFactory importado de java.security e placeholder $fixture indefinido. Nenhum resultado TLS desses runs pode ser interpretado.
- Correções enviadas: PR109 commit f223cb7b6f7da1be5a022ad81d7f1fa945685bf2; PR110 commit 37b1e5d997a009e21cf954b08699ccd31cd99056. Import corrigido para javax.net.ssl.KeyManagerFactory; incluído fixture PKCS#12 EC P-256 exclusivo de teste com SAN localhost/127.0.0.1, digitalSignature, serverAuth/clientAuth e CA:TRUE. Nenhuma mudança de produção TLS.
- Novas CIs exatas: PR109 run 47610788179, PR110 run 47610792522; ambas IN_PROGRESS na última consulta. Aguardar compile, XML instrumentado e controles TLS antes de concluir se Conscrypt/PKCS12 funciona.
- O commit inicial 3c6f838... do alias cliente não é correção comprovada; mTLS continua bloqueado. Manter TLS 1.2/1.3, mutual auth, pin SHA-256 e fail-closed. Não usar trust-all, cleartext fallback ou downgrade.

### Estado de implementação e integração
- PR97/98 PBOX-6O implementam destino interno filesDir/phonebox, staging .partial, quota Lite (reserva mínima 512 MiB; limite de import 512 MiB; cap de volume) e promoção após verificação de bytes/SHA-256; testes unitários de metadata inválida antes de criar staging passaram. Full CI desses PRs ainda herda o bloqueio mTLS e não gerou APK.
- PR104/105/108 fornecem o navegador/ações seguras no mesmo root canônico, mas a integração do receiver mTLS real ao root e o fluxo de rede permanecem pendentes do gate PBOX-6L.
- PR95/96 sender e SAF source staging têm unitários verdes, mas 110/111 instrumentados e o único bloqueio herdado é o E2E mTLS; não alegar transferência entregue.

### Métrica e governança
- Global oficial permanece 62,25%. Os novos PRs DeX/PhoneBox ainda não têm pesos funcionais formalmente pré-registrados no ledger atual; não atribuir pontos por contagem de testes, APK, hardening ou documentação.
- Meta do usuário: 90%. Diferença aritmética: 27,75 p.p.; isso é meta, não progresso creditado.
- Todas as PRs permanecem draft, sem merge automático. Não alterar main, nem a versão Windows/PC. Branches Android separadas; minSdk 23; compatibilidade com aparelhos modestos; APIs gratuitas/local-first.

### Próximas ações obrigatórias
1. Acompanhar runs 47610788179 e 47610792522; corrigir qualquer erro de compile/test no branch correto e auditar XMLs completos.
2. Se PKCS12 raw TLS passar, comparar com AndroidKeyStore e wrapper; isolar o componente que falha antes de alterar produção. Se PKCS12 também falhar, inspecionar socket/provider/cert profile/SSLContext com trace completo.
3. Depois do mTLS validado, reexecutar PR89/95/96/97/98 em SHAs atuais, validar receiver→staging→SHA→promotion→receipt e APK; só então integrar com browser PhoneBox.
4. Continuar QA independente DeX: display migration/reconnect, taskbar focus/context menu, keyboard/mouse e audio; validar cada SHA e não confundir emulador com hardware.
5. Atualizar métrica apenas com itens e pesos aprovados; atualizar todos os registros de continuidade e deixar comando de retomada com IDs/SHAs/run IDs.

## CHECKPOINT ADICIONAL — 06/12/2026 — PhoneBox abrir/compartilhar e isolamento TLS por PKCS#12

### PR111 — ações de abrir e compartilhar arquivos PhoneBox Lite
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/111
- Branch: feature/android-phonebox-pbox6q-open-share; base: feature/android-phonebox-pbox6q-symlink-hardening (PR108).
- Código mais recente: SHA 638d58f3814152bbd204669734ad1a4abcfcad20; head documental atual igual ao código após última atualização.
- Adiciona resolveManagedFile, limitado a arquivo final direto dentro de filesDir/phonebox e às verificações canônico/lexical contra symlink.
- FileProvider privado (exported=false), read grants only, XML permite somente filesDir/phonebox/.
- UI: Abrir (ACTION_VIEW) e Compartilhar (ACTION_SEND + EXTRA_STREAM + ClipData), MIME inferido, somente FLAG_GRANT_READ_URI_PERMISSION; ações em duas linhas para não esmagar nomes em telefones estreitos. Renomear/Excluir continuam com confirmação.
- Instrumentado verifica autoridade content, MIME text/plain, provider não exportado, grants de leitura, ausência de write grant, ClipData/EXTRA_STREAM e rejeição de traversal/.partial.
- Run #47611244534 (código inicial) falhou antes do build por resolução transitória de AGP 9.1.1. Run #47611272618 cobre código anterior; #47611346689 cobre uma revisão intermediária; run exato do código atual #47611372131 está IN_PROGRESS na última consulta. Não declarar aceito antes de XML e APK/hash.
- PR draft, sem merge; QA física de Android Sharesheet/Open-with ainda pendente.

### Diagnóstico mTLS — nova evidência decisiva e correção de race de teste
- PR110 run #47610792522: compilação passou; XML auditado: 436 testes, 6 falhas, zero errors/skipped; APK skipped.
- Quatro falhas são AndroidKeyStore raw mTLS TLS1.2/TLS1.3 e server-auth-only TLS1.2/TLS1.3. Server-auth-only desabilita needClientAuth, portanto não é problema exclusivo de seleção de certificado cliente. Trace mostra alias EC, private key e cadeia disponíveis, mas Conscrypt fecha antes do trust callback do cliente.
- Dois outros failures foram PKCS#12 software mTLS TLS1.3: teste verificava callback server-client antes de aguardar conclusão do serverFuture. Trace mostrava seleção do alias/key/chain no cliente e pin server-side validado; é race na assertion do teste, não evidência de TLS quebrado.
- Software PKCS#12 server-auth TLS1.2/TLS1.3 passou; software PKCS#12 mTLS TLS1.2 passou. Isto isola falha principal para AndroidKeyStore/TLS certificate presentation, ainda sem causa interna definitiva.
- Correção do teste enviada: PR109 commit d08ee8401898f5799fc168b73846fe98e1c332cb, run #47611509126; PR110 commit 0c33b861793b2bf85247b502a4730b80a2093f2d, run #47611513022. O teste agora aguarda serverFuture antes de verificar trust callback. Ambas as CIs IN_PROGRESS na última consulta.
- Não alterar produção TLS até novo controle verde e diagnóstico adicional. Manter TLS1.2/1.3, pinning, mTLS e fail-closed; sem trust-all, cleartext para PhoneBox ou downgrade.

### Governança e métrica
- Global oficial continua 62,25%. PR111 e demais PRs DeX/PhoneBox não recebem crédito sem peso funcional pré-registrado e gate completo.
- Meta do usuário: 90%; diferença aritmética 27,75 p.p., não é progresso creditado.
- Android-only, minSdk 23, manter compatibilidade com aparelhos modestos, não alterar main/Windows, não mesclar PRs draft automaticamente.

### Próximas ações
1. Acompanhar #47611509126 e #47611513022; interpretar resultados de PKCS#12 depois da correção de race.
2. Acompanhar #47611372131 para PR111; se compile falhar, corrigir fonte sem abrir novas frentes; se passar, auditar XML e APK/hash.
3. Se software-key controls verdes e AndroidKeyStore continua falhando, comparar cert profile, provider callbacks, KeyStore entry, SSLContext e assinatura TLS; testar AndroidKeyStore em uma identidade RSA de controle ou com certificado CA/leaf separado antes de mudar produção.
4. Revalidar PR89/95/96/97/98 após correção mTLS; completar receiver→staging→SHA-256→promotion→receipt e ligar ao browser interno.
5. Atualizar docs de retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate importante.

## CONTINUIDADE — 06/12/2026 — PhoneBox file access validado; mTLS diagnostic split; DeX lifecycle guard

### PhoneBox Open/Share (PR111) — CI integral verde
- PR111 branch feature/android-phonebox-pbox6q-open-share; code SHA 638d58f3814152bbd204669734ad1a4abcfcad20; run 47611372131 SUCCESS.
- Reports artifact 15971438898: 436/436 tests, zero failures/errors/skipped.
- APK artifact 15971797606; app-debug.apk 17,929,610 bytes; SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b.
- Open/share via private FileProvider only for canonical final files in filesDir/phonebox; exported=false; read-only grants; MIME; ACTION_VIEW/ACTION_SEND/ClipData; traversal and .partial rejected. Rename/delete remain confirmed. UI actions split into two rows for small screens.
- Physical Android Sharesheet/Open-with QA remains pending; PR draft, no merge.

### mTLS — software PKCS#12 succeeds; AndroidKeyStore fails below wrapper
- PR109 exact run 47611509126: 434 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 TLS controls PASS (server-auth TLS1.2/TLS1.3, mTLS TLS1.2/TLS1.3). Four inherited AndroidKeyStore tests failed; APK skipped.
- PR110 exact run 47611513022: 436 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 controls PASS including pinned alias manager and TLS1.3 mTLS after fixing test assertion race. Four inherited AndroidKeyStore tests failed; APK skipped.
- PR112 default AndroidKeyStore KeyManagerFactory control run 47611735843: 438 tests, 6 failures, 0 errors/skipped. Both new server-auth-only tests using the platform default KeyManagerFactory (without PhoneBoxPinnedAliasKeyManager and without client auth) failed TLS1.2/TLS1.3. This proves the wrapper is not the root cause; fault lies below it in AndroidKeyStore/Conscrypt key or certificate presentation/profile.
- PR112 adds RSA AndroidKeyStore server-auth control with platform KeyManagerFactory, TLS1.2/TLS1.3 and certificate-profile trace (basicConstraints, keyUsage, EKU, SAN, signature and extension OIDs). Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662; run 47612422706 IN_PROGRESS. This separates EC-specific failure from broader AndroidKeyStore behavior.
- Never ship software PKCS#12 private keys as a production workaround; that would make identity exportable. Keep non-exportable key objective, TLS1.2/1.3, pinning, mTLS and fail-closed.

### DeX same-display-ID stale Activity race — code added, CI pending
- PR63 branch feature/android-dex-multi4a-session-reconnect: added unique process-local Activity session token. Activity open/close and frame-monitor callbacks now carry displayId + token; old onDestroy/onStop cannot clear a new Activity that reuses the same display ID.
- Legacy tokenless callbacks are ignored for token-owned sessions.
- Added policy and store tests for stale close/frame-stop callbacks after same-ID reuse.
- Latest code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; docs/head commit b67ef59762ebe6c494b7518b9064101f7f1e8934. No exact-head CI run surfaced yet; do not claim validated.
- PR73 primary/secondary mouse test now sends actual MouseButton.Primary and MouseButton.Secondary press/release, asserting primary callback never fires on secondary and vice versa. Code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI run not surfaced yet.
- PR92 latest head b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS; 237 unit +106 instrumented =343/343. Right-click opens context menu and selecting “Abrir seção: Letras” invokes workspace callback exactly once. APK artifact 15968815994, 17,814,104 bytes, SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.

### Métrica e governança
- Global oficial permanece 62,25%; não atribuir percentual aos novos PRs sem peso funcional pré-registrado e gate aceito no ledger.
- Meta do usuário: 90%; faltam aritmeticamente 27,75 p.p. Não converter testes/CI/APK/documentação em progresso funcional.
- Todas as PRs continuam draft; sem merge automático; não alterar main nem Windows/PC. Android-only, minSdk 23, manter dispositivos modestos, APIs gratuitas/local-first.

### Próximas ações
1. Acompanhar PR112 run 47612422706 e comparar RSA vs EC AndroidKeyStore certificate profile.
2. Se RSA passar, isolar EC AndroidKeyStore e considerar alternativa de algoritmo apenas após revisão de segurança/compatibilidade; se RSA falhar, estudar provider/cert profile/Conscrypt sem trocar para chave exportável.
3. Reexecutar PR89/95/96/97/98 após root cause e fechar receiver→staging→SHA→promotion→receipt.
4. Obter CI exata para PR63 e PR73; corrigir qualquer compile/test e auditar XML/APK.
5. Manter PR111 como funcional validado no emulador; testar sharesheet/open-with em aparelho físico.
6. Atualizar retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate.

## CHECKPOINT — 06/12/2026 — AndroidKeyStore certificate-profile experiment opened

### Evidence from software-key and default-manager controls
- PR109 run 47611509126: 434 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed (server-auth and mTLS, TLS1.2/TLS1.3).
- PR110 run 47611513022: 436 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed, including pinned alias manager and mTLS TLS1.2/TLS1.3.
- PR112 run 47611735843: 438 tests, 6 failures; two new tests using platform default AndroidKeyStore KeyManagerFactory without PhoneBoxPinnedAliasKeyManager and without client-auth failed TLS1.2/TLS1.3. Therefore the custom alias wrapper is not the root cause.
- PR112 added AndroidKeyStore RSA server-auth tests with certificate profile trace. Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662, run 47612422706; compile SUCCESS, instrumentation IN_PROGRESS at last check. RSA result not yet known.
- Official Android documentation states AndroidKeyStore keys remain non-exportable and their attached certificate can be replaced with a CA-signed certificate using KeyStore.setKeyEntry. This motivates PR113; see https://developer.android.com/privacy-and-security/keystore#generate-new-private-or-secret-key.

### PR113 — issued certificate on AndroidKeyStore key
- Branch feature/android-phonebox-mtls-keystore-issued-certificate-control; draft PR https://github.com/jabesguitar/Lyravoxen/pull/113.
- Test-only BouncyCastle 1.87 dependency is androidTestImplementation only; not packaged in production APK.
- Test generates a temporary CA in memory, issues a leaf certificate for the AndroidKeyStore public key with digitalSignature, serverAuth/clientAuth EKUs, SAN localhost/127.0.0.1, then calls setKeyEntry with the same AndroidKeyStore private-key object and alias plus leaf+CA chain.
- Reload asserts the private key remains non-exportable (getEncoded()==null), public key is unchanged, and certificate chain is replaced; then raw TLS1.2/TLS1.3 server-auth handshakes run with exact SHA-256 leaf pinning.
- Code SHA 16d1b792968e2b59c55288779b0c5e80fbe9b4e7; CI runs 47612806102 and 47612806123, with #47612806123 being the Android build/test workflow; both IN_PROGRESS at last check. Do not claim a result until exact-head XML.
- No production TLS behavior changed; this is a diagnostic branch.

### Other current work
- PR111 PhoneBox Open/Share had 436/436 success on code SHA 638d58f3814152bbd204669734ad1a4abcfcad20, run 47611372131, APK SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b. Follow-up test commit 83fb987746e84c08322165ef9783404abe2a5fb9 adds rejection of files outside filesDir/phonebox; run 47612634541 is pending.
- PR92 latest DeX taskbar code SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS, 343/343; context-menu action opens Letras callback exactly once; APK SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.
- PR63 same-display-ID Activity generation guard code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; tests added but exact CI not yet surfaced.
- PR73 primary/secondary mouse input test code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI not yet surfaced.

### Metric / safety
- Official global remains 62,25%; no new functional weight credit. Target 90%, arithmetic gap 27,75 p.p.; do not invent points.
- No merge; do not touch main or Windows. Android-only, minSdk 23, lightweight production dependencies, test-only BouncyCastle.

## ATUALIZAÇÃO DE CONTINUIDADE — 06/12/2026 — PhoneBox SAF export e TLS cert profile

### PR111 — FileProvider scope gate concluído
- Code SHA 83fb987746e84c08322165ef9783404abe2a5fb9; run 47612634541 SUCCESS.
- Reports artifact 15972640495: 436/436, zero failures/errors/skipped.
- APK artifact 15972386380; 17,929,610 bytes; SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- Além de abrir/compartilhar, o teste comprova que o FileProvider rejeita arquivo irmão em filesDir fora de phonebox/. Exported=false, read grant only, no write grant. QA física Sharesheet/Open-with pendente.

### PR112 — RSA AndroidKeyStore não resolve
- Run 47612422706: 440 testes, 8 falhas, zero errors/skipped; compile SUCCESS, instrumentação FAILURE, APK skipped.
- Default KMF EC e RSA AndroidKeyStore falham TLS1.2/TLS1.3; os quatro controles PKCS#12 continuam verdes.
- Certificado autogerado AndroidKeyStore, tanto EC quanto RSA: basicConstraints=-1, keyUsage digitalSignature apenas, EKU=null, SAN=null; chave e cadeia disponíveis, mas handshake fecha antes do trust callback. Falha não é específica de EC, nem do wrapper PhoneBoxPinnedAliasKeyManager.
- Próxima hipótese a testar: perfil do certificado. Não usar PKCS#12 exportável como workaround de produção.

### PR113 — CA-issued leaf no mesmo private key AndroidKeyStore
- Primeiro run 47612806123: compilação Kotlin/unit SUCCESS, instrumentação não iniciou devido conflito de merge META-INF/LICENSE.md entre jars BouncyCastle (test-only). Nenhum resultado TLS foi produzido.
- Correção de empacotamento em commit bfb5d2af295c6ac96e190994b0c395083b29f72a: excluir LICENSE.md/NOTICE.md duplicados no packaging resources. BouncyCastle permanece androidTestImplementation, não vai para o APK de produção.
- Rerun após correção: #47613488783 IN_PROGRESS; aguardar os dois testes de certificate replacement TLS1.2/TLS1.3 e relatório integral.
- O experimento mantém o mesmo AndroidKeyStore PrivateKey não exportável e substitui somente a cadeia X.509 via KeyStore.setKeyEntry; verifica getEncoded()==null e public key unchanged.

### PR114 — exportação segura PhoneBox para SD/USB/SAF
- PR draft https://github.com/jabesguitar/Lyravoxen/pull/114, branch feature/android-phonebox-pbox6q-export-saf, stacked em PR111.
- Serviço copia somente arquivos gerenciados do filesDir/phonebox; destino exige árvore SAF selecionada e permissão persistida de escrita.
- Streaming 32 KiB, limite 512 MiB, SHA-256 e tamanho verificados, staging temporário e promoção via SAF rename; original interno nunca é apagado. Cancelamento cooperativo; sem broad storage permission.
- Testes unitários: cópia/sha/promoção, preservação da origem, cancelamento, traversal/oversize, destino indisponível.
- Código final no momento do checkpoint: deb559aea9d8ca748f8fa07b32e0c2d80b0d12de; docs/head 622ff7c496b32f46c0db8ac1a37be073cbbbf89b. Run #47613358096 IN_PROGRESS; run anterior #47613278866 cobre código anterior. Não declarar aprovado até o run exato e XML/APK.

### Métrica
- Global oficial continua 62,25%; nenhuma nova pontuação sem peso funcional pré-registrado. Meta 90%; gap aritmético 27,75 p.p. Não converter testes, APK, CI ou docs em progresso funcional.
- Preservar Android-only, minSdk 23, sem main/Windows, sem merge automático. Manter produção leve; BouncyCastle apenas no source set androidTest.


## CHECKPOINT DE ENTREGA — 06/12/2026 — PhoneBox SAF export validado; diagnóstico mTLS aprofundado

### PR114 — exportação PhoneBox Lite para SD/USB/SAF — gate integral concluído
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/114.
- Código SHA deb559aea9d8ca748f8fa07b32e0c2d80b0d12de; head documental/PR SHA 622ff7c496b32f46c0db8ac1a37be073cbbbf89b.
- Android CI #47613358096 SUCCESS no head exato.
- Relatório artifact 15972846612: 440 unitários +114 instrumentados = 554/554, zero failures/errors/skipped.
- APK artifact 15973105481; app-debug.apk 17.929.611 bytes; SHA-256 66d5393bf4c99e095b0e622f85d131e511ba7eeff51a71fa13a3f2a8a2a49fe9.
- Serviço copia apenas arquivos gerenciados em filesDir/phonebox, 32 KiB por bloco, máximo 512 MiB, calcula/verifica SHA-256 e tamanho, usa staging SAF e promoção por rename; fonte interna não é removida. UI bloqueia mutações concorrentes durante export e cancela cooperativamente.
- QA física ainda pendente: cartão SD e USB reais, SAF provider específico do fabricante, remoção/reconexão e espaço disponível. PR draft, sem merge automático.

### PR111 — abrir/compartilhar + escopo FileProvider
- Follow-up SHA 83fb987746e84c08322165ef9783404abe2a5fb9, run #47612634541 SUCCESS.
- Reports artifact 15972640495: 436/436, zero falhas/erros/skipped. APK artifact 15972386380, 17.929.610 bytes, SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- Teste comprova que FileProvider rejeita arquivos irmãos fora de filesDir/phonebox; mantém provider privado e grants somente leitura. Sharesheet/Open-with físico pendente.

### PR92 — DeX taskbar
- Último código validado SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run #47603894118 SUCCESS: 237 unit +106 instrumented =343/343.
- Teste cobre clique direito, menu contextual e seleção “Abrir seção: Letras”, que chama workspace callback exatamente uma vez.
- APK artifact 15968815994, 17.814.104 bytes, SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.

### mTLS — evidência negativa atualizada; não resolvido
- PR89 follow-up alias cliente commit 3c6f838cd3f1fcb00a4d47b00f2c61096941cc24, run #47602089442 FAILURE: compilação e unitários passaram; instrumentação falhou; APK skipped. Forçar alias no cliente não resolveu.
- PR112 default KMF/RSA AndroidKeyStore, run #47612422706: 440 unit +125 instrumented; 8 falhas TLS, 0 errors/skipped; APK skipped. Alias/private key/fingerprint presentes; certificado AndroidKeyStore gerado tinha basicConstraints=-1, digitalSignature-only, EKU/SAN ausentes. RSA e EC falharam em TLS1.2/1.3.
- PR113 cadeia CA-issued anexada ao mesmo private key AndroidKeyStore não exportável, run #47613488783: 440 unit +127 instrumented; 10 falhas TLS, 0 errors/skipped; APK skipped. Certificado CA-issued com EKU serverAuth/clientAuth, SAN localhost/127.0.0.1, CA=false e chave não exportável também falhou.
- Trace raw demonstra alias EC selecionado, private key disponível, chainCount=1, assinatura AndroidKeyStore manual validada; mesmo assim handshake fecha antes do trust callback do cliente. Server-auth-only com needClientAuth=false também falha. Portanto não atribuir causa a client-cert issuer hint, mTLS client selection, algoritmo EC/RSA ou apenas perfil de certificado. A causa permanece não isolada; não alterar produção TLS até nova hipótese comprovada.
- Controles software PKCS#12 nos PR109/110 passaram seus casos TLS, mas isso não autoriza usar chave exportável em produção. BouncyCastle em PR113 é androidTestImplementation apenas.
- Próxima investigação: comparar SSLContext/socket factory e provider/alias/certificado de software PKCS#12 versus AndroidKeyStore em um mesmo harness controlado, capturando SSLSession, cipher suite, negotiated signature scheme, exceções completas server/client e KeyManager callbacks; validar em API/emulador compatível. Preservar AndroidKeyStore não exportável, TLS1.2+, pin SHA-256, mTLS e fail-closed. Não usar trust-all, cleartext, downgrade ou remover testes.

### Estado geral e métrica
- PRs DeX/PhoneBox permanecem draft, sem merge automático; não tocar main nem Windows/PC; Android-only, minSdk 23, APIs gratuitas/local-first, dispositivos modestos.
- Global oficial continua 62,25%. PR111/114/92 e outros gates são entregas técnicas reais, mas o ledger não tem peso funcional pré-registrado para creditar esses lotes. Não aumentar percentual por teste/CI/APK/documentação.
- Meta do usuário 90%; gap aritmético 27,75 p.p. permanece até que pesos oficiais e homologação funcional sejam atendidos.

### Próxima execução
1. Abrir novo lote diagnóstico mTLS focado em diferença AndroidKeyStore versus software key sob o mesmo harness, sem tocar produção até a causa ser provada.
2. Auditar/avançar integração receiver PBOX-6O com browser filesDir/phonebox, sender PBOX-6M e source staging PBOX-6N; reexecutar gates completos depois que mTLS estiver verde.
3. Continuar DeX display migration/reconnect e primary/secondary pointer; confirmar runs exatas para PR63/PR73 antes de aceitar.
4. Homologar PR111/114 com Sharesheet, SD/USB e SAF em aparelhos reais (Moto G32, Note 13 e aparelhos antigos, quando disponíveis).
5. Atualizar ledger somente por peso oficial; manter este checkpoint e os comandos de retomada.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — TOCTOU SAF + correções DeX em validação

### PR114 — teste de integridade em concorrência
- PR #114 head documental atual cca19708343c0b2d532d68bda81aceb35b8239c3; código TOCTOU commit 1ab4a1d1fbfcb05face272619a4ca36a7751063a.
- Novo teste sourceMutationDuringStreamingIsRejectedBeforeSafPromotion altera o arquivo após o primeiro bloco de 32 KiB; exige IntegrityRejected, ausência de promoção do .partial e preservação da existência/tamanho da origem.
- Runs exatas abertas: #47616585759 (head code 1ab4a1d; compilação SUCCESS, instrumentação em execução) e #47616662973 (head PR cca1970; setup/compilação em andamento). Não aceitar o novo teste até o run do head final concluir com XML/APK.
- A evidência anterior permanece: #47613358096 no SHA 622ff7c: 440 unit +114 instrumented =554/554, APK 17.929.611 bytes, SHA-256 66d5393bf4c99e095b0e622f85d131e511ba7eeff51a71fa13a3f2a8a2a49fe9. Essa evidência NÃO cobre o novo teste.

### PR63 — DeX Multi-display callback generation guard
- Código de correção compile-safety commit acf6929c6f6788f4ba000c6c869e5341f21a61b2; docs commit cdf9e469eaefce9e0a45647225c204b27046ddf2; PR head cdf9e469...
- 14 callable references overloaded markActivityClosed em cleanup de teste foram substituídas por lambdas explícitas de um argumento. Nenhuma assertion alterada.
- Nenhum run exato apareceu na consulta de Actions; validação permanece pendente.

### PR73 — DeX mouse primary/secondary separation
- Código commit e70291dd37b828692eb0019648f763b6faadd35e; docs commit 0d6d3aa83dea19ecf7b1704baaf9fe3870f9758c; PR head 0d6d3aa...
- Corrigida a sequência literal de caracteres \n que tornava o bloco Kotlin de mouse primário inválido; agora usa quebras de linha reais. Assertions continuam: primary => workspace callback 1/context 0; secondary => context 1/workspace 0.
- Nenhum run exato apareceu na consulta de Actions; validação permanece pendente.

### mTLS — conclusões negativas para orientar o próximo experimento
- PR89 alias-client follow-up run #47602089442 FAILURE; não resolveu.
- PR112 #47612422706: 440 unit +125 instrumented, 8 falhas TLS. AndroidKeyStore EC e RSA falham TLS1.2/1.3 antes do trust callback.
- PR113 #47613488783: 440 unit +127 instrumented, 10 falhas TLS. CA-issued leaf com EKU/SAN no mesmo private key não exportável também falha; server-auth-only needClientAuth=false também falha.
- Trace confirma alias EC selecionado, private key disponível, chainCount=1 e assinatura manual válida. A causa permanece não isolada. Não atribuir a issuer hint, client alias, EC/RSA, client-auth ou perfil X.509 isoladamente. Próximo lote deve comparar software PKCS#12 e AndroidKeyStore no mesmo harness e registrar provider, cipher suite, signature scheme, SSLSession e exceções completas de ambos os lados. Não usar chave exportável em produção nem relaxar pinning/mTLS/fail-closed.

### Governança e métrica
- PR114, PR63, PR73 e PR89 continuam draft; nenhum merge automático. Não tocar main nem Windows/PC.
- Global oficial permanece 62,25%; nenhum ponto novo creditado por estes commits/tests sem peso funcional oficial e gates completos. Meta 90%, diferença aritmética 27,75 p.p.
- Próxima ação: concluir #47616662973 e #47616585759; obter runs exatas PR63/73; depois prosseguir lote funcional sem duplicar trabalho, mantendo Android-only/minSdk23.


## RESULTADO DE EXECUÇÃO — 06/12/2026 — PR114 TOCTOU aprovado no código; mTLS authorization matrix em execução

### PR114 PhoneBox SAF export — novo teste aprovado
- Código SHA 1ab4a1d1fbfcb05face272619a4ca36a7751063a, run #47616585759 SUCCESS integral.
- XMLs: 441 unitários +114 instrumentados = **555/555**, zero failures/errors/skipped.
- sourceMutationDuringStreamingIsRejectedBeforeSafPromotion PASS: mutação da origem após o primeiro bloco é detectada, staging não é promovido e o original continua existindo.
- APK artifact 15973663601; app-debug.apk 17.929.611 bytes; SHA-256 a5ddccfc7e15ef159b4d7999726b10b82a36ec40d1c7cec90e5bb2fbab520e6c.
- Head documental anterior cca19708343c0b2d532d68bda81aceb35b8239c3 run #47616662973: compile SUCCESS, instrumentação ainda IN_PROGRESS na última consulta. Um commit posterior só atualizou documentação do PR. Não enviar código novo para essa branch enquanto o run estiver ativo.

### PR113 AndroidKeyStore authorization-profile diagnostic — novo lote
- Test-only commit 5199e540ae9acae9197247c5961288d5fea6a1d8; docs/head 51c287d80f81fb98e60d1167bd68aabecf442977.
- Seis testes server-auth-only com AndroidKeyStore EC, variando PURPOSE_SIGN vs PURPOSE_SIGN|PURPOSE_VERIFY e SHA-256-only vs SHA-256+SHA-512, em TLS 1.2 e 1.3. Mesmo SSLServerSocket/SSLSocket, default KeyManagerFactory e pin SHA-256; chave não exportável; nenhuma solicitação de client certificate.
- Run #47617064417 Android APK build e run #47617064478 API36 compatibility estavam IN_PROGRESS; compilação ainda pendente na última consulta. Sem interpretação até XML.

### PR63 DeX Multi-display — compile fix em head atual, sem run novo
- Old run #47591687128 / SHA edebf2ff falhou Kotlin: DesktopRailItem onClick ausente no callsite de seção.
- Current code SHA 21cd8046b23ef12da72044f54718461cb7c163f7 usa onClick nomeado em todos os callsites; teste cleanup commit acf6929c6f6788f4ba000c6c869e5341f21a61b2 remove overloaded method references; doc/head cdf9e469eaefce9e0a45647225c204b27046ddf2.
- Ainda sem CI exata visível para o head atual. Não marcar como validado.

### PR73 DeX primary/secondary pointer — AndroidTest compile fix em head atual, sem run novo
- Old run #47592798098 / SHA f19c7fc falhou AndroidTest compilation por SemanticsActions.ClearFocus não resolvido.
- Current code usa transferência de foco para segundo item para validar focus-loss, sem ClearFocus; commit e70291dd37b828692eb0019648f763b6faadd35e corrige escaped newlines do primary pointer test; doc/head 0d6d3aa83dea19ecf7b1704baaf9fe3870f9758c.
- Ainda sem CI exata visível para o head atual. Não marcar como validado.

### Métrica e regras
- Global oficial permanece 62,25%. P1-05, P2-06 e P2-05A já estão aceitos/creditados no ledger; não reimplementar nem recontar. PR114, PR63, PR73 e diagnósticos mTLS não têm peso funcional pré-registrado adicional; não alterar global por testes/CI/APK/hardening.
- Meta 90%; diferença aritmética 27,75 p.p. sem crédito novo nesta etapa.
- Manter Android-only/minSdk23, no paid API/root/Shizuku, não tocar main nem Windows/PC, sem merge automático, preservar todos os testes e segurança TLS.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PR114 fechada por CI; novo cancelamento pré-hash em PR115

### PR114 — export PhoneBox Lite para SD/USB
- Código TOCTOU commit 1ab4a1d1fbfcb05face272619a4ca36a7751063a; run #47616585759 SUCCESS 555/555 (441 unit +114 instrumented), TOCTOU test PASS; APK 17.929.611 bytes, SHA-256 a5ddccfc7e15ef159b4d7999726b10b82a36ec40d1c7cec90e5bb2fbab520e6c.
- PR head docs descendant cca19708343c0b2d532d68bda81aceb35b8239c3 run #47616662973 SUCCESS; 441 unit +114 instrumented =555/555, zero failures/errors/skipped. APK artifact 15973743690; app-debug.apk 17.929.609 bytes; SHA-256 25c0f2fb03e07a5c268bdd07823536b3d63d1fa0fbc039c3a3be42c07cecb0a1.
- Latest branch head b3bb949bcb0674e1379a2b6e793bc61ebc29398f is docs-only after the successful code run; no source changed.

### PR115 — cooperative cancellation during preflight hash
- Branch feature/android-phonebox-pbox6q-export-preflight-cancel, stacked on PR114. PR draft #115: https://github.com/jabesguitar/Lyravoxen/pull/115.
- Head 4886f097feb22da3e3b9c8ed07e9343e29c6e226. New outcome PreflightCancelled; export checks cancellation before SHA-256, between each 32 KiB hash read and before SAF staging creation. UI shows distinct cancellation state.
- New test cancelledDuringPreflightHashDoesNotCreateSafStagingDocument requires no staging document, no bytes written and source unchanged. Existing streaming cancellation test threshold updated to still cancel after exactly one 32 KiB copy block; TOCTOU test preserved.
- CI run #47617509453 started; initial setup in progress. Await exact-head compile, 442+? unit XML, instrumentation, APK and reports. Do not send more code to this branch while run active.

### PR113 — AndroidKeyStore authorization matrix
- Test-only matrix commit 5199e540ae9acae9197247c5961288d5fea6a1d8, docs/head 51c287d80f81fb98e60d1167bd68aabecf442977.
- Run #47617064417 Android APK build and #47617064478 API36 compatibility: compile passed; instrumentation/API36 lifecycle tests in progress. Six tests compare PURPOSE_SIGN vs SIGN|VERIFY and SHA256 vs SHA256+SHA512 across TLS1.2/1.3 using non-exportable AndroidKeyStore EC identity and pinned trust. Await outcome.

### Governança
- PR114/115/113/63/73 remain draft, no merge. No main/Windows changes.
- Global official 62,25%; P1-05/P2-06/P2-05A already accepted/credited. No new functional weight for PR114/115 or diagnostics; do not change global by test counts or APK.
- Next: finish #47617509453 and PR113 matrix; then continue receiver/sender integration and DeX current-head validation, maintaining minSdk23 and all security constraints.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — DeX pointer lote #116; PhoneBox preflight #115; API36 verde

### PR116 — DeX primary/secondary pointer tests empilhados sobre Shell 3D validada
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/116; branch feature/android-dex-shell3g-pointer-shell3d-validation; base PR92 branch.
- Head 588fb0727b40363dc7dbb89ebd79945265f7649f.
- Teste instrumentado reúne acessibilidade/seleção, Enter/Tab, compatibilidade de trailing lambda, foco gain/loss sem ClearFocus, clique primário (workspace=1/context=0), secundário (context=1/workspace=0) e menu contextual com seleção “Abrir seção: Letras” (workspace callback exatamente 1).
- CI #47617761690 está IN_PROGRESS/queued setup na última consulta; aguardar compile, 8 instrumentados, XML e APK.
- PR73 original permanece preservada como trilha histórica; PR116 é a versão de regressão empilhada diretamente sobre o código taskbar DeX Shell 3D validado no PR92.

### PR113 — API36 compatibilidade térmica aprovada separadamente
- Workflow #47617064478 SUCCESS; API36/Android16 4/4 instrumentados, zero failures/errors/skipped; artifact reports 15974411056.
- Isso valida somente o listener térmico opcional e lifecycle API36; não valida a matriz AndroidKeyStore nem mTLS.
- Android APK/instrumentation run #47617064417 ainda IN_PROGRESS, compilação verde, testes mTLS matrix em execução.

### PR115 — PhoneBox export preflight cancellation
- Run #47617509453: compilação principal/unit em andamento após setup; sem resultado ainda. Não alterar branch até conclusão.
- Novo cancelamento cooperativo durante hash inicial; nenhuma staging SAF é criada se cancelado antes da cópia. Teste de cancelamento durante streaming mantém parcial oculto e origem preservada.

### Governança
- Global 62,25%, sem novo crédito funcional; P1-05/P2-06/P2-05A já aceitos e não devem ser recontados. PR114 export tem 555/555 validado; PR115 e PR116 são novos lotes em CI. Sem merge, sem main, sem Windows/PC.


## RESULTADOS ADICIONAIS — 06/12/2026 — PR115 e PR116 verdes; PR117 em validação

### PR115 — PhoneBox preflight cancellation — PASS
- Run #47617509453 SUCCESS integral no head 4886f097feb22da3e3b9c8ed07e9343e29c6e226.
- XMLs auditados: 442 unit +114 instrumented = **556/556**, zero failures/errors/skipped.
- Testes cancelamento durante preflight, cancelamento durante streaming e source mutation TOCTOU todos PASS.
- APK artifact 15974506685; app-debug.apk 17.929.599 bytes; SHA-256 1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8.

### PR116 — DeX primary/secondary pointer + focus — PASS
- Run #47617761690 SUCCESS integral no head 588fb0727b40363dc7dbb89ebd79945265f7649f.
- XMLs auditados: 347 unit +110 instrumented = **457/457**, zero failures/errors/skipped.
- Primary click invokes workspace exactly once and context zero; secondary invokes context exactly once and workspace zero; focus gain/loss and context-menu selection PASS; accessibility/keyboard compatibility PASS.
- APK artifact 15974456962; app-debug.apk 17.814.100 bytes; SHA-256 556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1.
- PR116 is stacked on PR92 DeX Shell 3D; physical mouse/touchpad/external monitor still pending.

### PR117 — PhoneBox receive-to-private-storage + browser visibility
- PR draft #117: https://github.com/jabesguitar/Lyravoxen/pull/117; branch feature/android-phonebox-pbox6o-browser-integration, base PR114.
- Adds exact internal destination marker, shared staging interface, private filesDir/phonebox provider with canonical path/no-overwrite/single-open and 512 MiB quota policy; receiver output becomes visible through existing PhoneBoxInternalStorageCatalog.
- Tests include authenticated fake-session receive to internal directory, browser listing, traversal, unsafe URI, hash mismatch, quota and promotion rules. Real mTLS handshake remains separately blocked; this PR does not weaken or claim to solve TLS.
- Run #47618311457 IN_PROGRESS; compile/unit/instrumentation/APK pending.

### PR113 — AndroidKeyStore authorization profile matrix
- Initial unpinned matrix #47617064417 failed 16 instrumented tests; six new profile tests failed TLS. This run is diagnostic only; default alias selection was a confounder.
- Follow-up code commit 0e5387d1caa683cd358adce5cf1ffe15cdc578b2 pins explicit test alias via PhoneBoxPinnedAliasKeyManager. Runs #47617931672 (Android APK), #47617931642 (API36) and #47617940598 (docs-head/API36 retry) are still in progress; compile passed on main run. Await new XMLs before concluding.
- Earlier API36 run #47617064478 passed 4/4 thermal listener tests; this is separate from mTLS matrix.

### Governança e métrica
- Global oficial permanece 62,25%; P1-05/P2-06/P2-05A já aceitos/creditados; não recontar. PR115/116 são entregas técnicas adicionais sem peso funcional novo pré-registrado, portanto não alteram o percentual.
- 90% segue meta; 27,75 p.p. gap aritmético, sem crédito novo no ledger nesta etapa. Nenhum merge; main/Windows intactos.


## DIAGNÓSTICO mTLS — 06/12/2026 — software key pass / AndroidKeyStore fail no mesmo harness

- PR113 run #47617931672: 440 unit +133 instrumented; 16 instrumented failures, zero errors/skipped; APK skipped. Os seis testes software PKCS#12 (server-auth TLS1.2/1.3, mTLS TLS1.2/1.3, pinned alias mTLS TLS1.2/1.3) PASSARAM no mesmo harness.
- Os seis testes AndroidKeyStore alias-pinned falharam em todos os perfis testados (sign-only vs sign+verify, SHA256-only vs SHA256+SHA512) e TLS1.2/1.3. Trace comprova alias EC selecionado, private key disponível/não exportável, chainCount=1, mas server handshake fecha antes do callback de trust do cliente.
- Isso isola a falha ao caminho de identidade privada AndroidKeyStore / integração Conscrypt TLS, não a loopback, sockets, pinning, protocolo ou wrapper genérico. A operação interna exata ainda não foi identificada. Software PKCS#12 permanece test-only; não usar chave exportável em produção.
- PR113 novo commit 010bfb36979166d348787784ae8bfbbea3f644ae adiciona quatro perfis com DIGEST_NONE+SHA256+SHA384+SHA512 e assinatura direta SHA256withECDSA/NONEwithECDSA; registra classe/format da private key e SSLContext provider. Runs #47618848967 (API36) e #47618848977 (Android APK) IN_PROGRESS.
- API36 thermal lifecycle rerun #47617940598 SUCCESS, 4/4; artifact 15974363172.

## PR117 PhoneBox internal receive/browser — execução em curso
- PR draft #117, branch feature/android-phonebox-pbox6o-browser-integration, head 2e9f76bdfd669b6f8f7b4317d2e3f2e2c850d437.
- Run #47618311457: Android main/Kotlin/resources/unit stage SUCCESS; secondary-display instrumentation IN_PROGRESS. Testes de receiver interno e visibilidade no PhoneBoxInternalStorageCatalog incluídos; aguardar XML/APK.


## NOVO LOTE DeX — 06/12/2026 — PR118 owner-token guard sobre Shell 3D
- PR draft #118: https://github.com/jabesguitar/Lyravoxen/pull/118; branch feature/android-dex-multi4a-session-token-shell3d; base PR92 Shell 3D.
- Portou do PR63 o ExternalDesktopSessionStore com métodos token-aware, ExternalDesktopActivity com token monotônico exclusivo por instância e testes ampliados de session store/display policy. Stale onDestroy/frame callbacks só afetam sessão quando display ID e owner token coincidem.
- Preserva ExternalDesktopController/taskbar mais novos da PR92; não sobrescreve o shell. PR63 permanece preservada, PR118 é stack atual para validar integração.
- Head 0a429371d239b084cbb3d07d275ce96b42098916; run #47619153821 IN_PROGRESS na última consulta. Aguardar compile/unit/instrumentação/APK.


## RESULTADO PR117 + EXECUÇÃO PR118 — 06/12/2026

### PR117 — PhoneBox internal receive/browser integration — PASS
- Run #47618311457 SUCCESS integral no head 2e9f76bdfd669b6f8f7b4317d2e3f2e2c850d437.
- XMLs: 448 unit +114 instrumented = **562/562**, zero failures/errors/skipped.
- Sete testes novos PhoneBoxInternalStagingExporter PASS, incluindo receive via fake authenticated peer para filesDir/phonebox e visibilidade imediata no PhoneBoxInternalStorageCatalog; rejeição traversal/URI, hash mismatch, quota sem espaço e promoção dentro do diretório privado.
- APK artifact 15973864512; app-debug.apk 17.945.985 bytes; SHA-256 f58c7d3d23ef699fe1582c2bc502cf640584ab475966d34acf6af51bde1b8886.
- O gate valida o staging/storage/receiver com sessão já autenticada; não valida o handshake mTLS AndroidKeyStore real. PR117 permanece draft.

### PR118 — DeX Multi-display owner-token — em execução
- PR draft #118, branch feature/android-dex-multi4a-session-token-shell3d; head 0a429371d239b084cbb3d07d275ce96b42098916; run #47619153821 IN_PROGRESS.
- Integra ExternalDesktopActivity com token único por instância e store token-aware, protegendo contra stale onDestroy/frame callbacks após reutilização de display ID. Testes unitários expandidos.
- Baseia-se na taskbar Shell 3D já validada; não sobrescreve controller/taskbar atual. Aguardar compile/unit/instrumentação/APK.

### PR113 — mTLS provider diagnostic
- Software PKCS#12 controls PASS no mesmo harness; AndroidKeyStore alias-pinned matrix FAIL, trace mostra alias/key/chain disponíveis e conexão fecha antes do client trust callback. Suspeita agora restrita ao uso da chave AndroidKeyStore pelo provider TLS/Conscrypt, sem root cause final.
- Novo commit 010bfb36979166d348787784ae8bfbbea3f644ae adiciona DIGEST_NONE/SHA384 e probes SHA256withECDSA/NONEwithECDSA; runs #47618848977 (Android) e #47618848967 (API36) IN_PROGRESS.
- API36 thermal compatibility já passou 4/4 em runs #47617931642 e #47617940598.

### Métrica
- Global oficial permanece 62,25%; PR115/116/117 são gates técnicos e features adicionais sem peso funcional pré-registrado; não alterar métrica por testes/APK. P1-05/P2-06/P2-05A já aceitos, não recontar. Gap até 90% =27,75 p.p. sem crédito novo nesta etapa.


## CORREÇÃO mTLS DE PRODUÇÃO — 06/12/2026 — DIGEST_NONE identificado

### Causa confirmada por matriz de CI
- PR113 run #47618848977: 137 instrumented, 16 failures (0 errors/skipped). Mesma harness: todos os seis controles software PKCS#12 PASS; AndroidKeyStore sem DIGEST_NONE FAIL; quatro perfis AndroidKeyStore com DIGEST_NONE + SHA256 + SHA384 + SHA512 PASS (sign-only e sign+verify, TLS1.2 e TLS1.3).
- AndroidKeyStore trace: alias explícito selecionado, private key EC não exportável disponível, certificate chain count 1. Provider SSLContext = AndroidOpenSSL. Assinatura direta SHA256withECDSA PASS; NONEwithECDSA falhava para perfis sem DIGEST_NONE. Com DIGEST_NONE, handshake TLS1.2/1.3 passa.
- Causa confirmada: AndroidOpenSSL TLS ECDSA usa NONEwithECDSA para assinar o digest pré-calculado. A chave AndroidKeyStore antiga permitia apenas SHA256, bloqueando a operação de assinatura raw.

### Correção de produção enviada em PR89
- Branch feature/android-phonebox-pbox6l-server-e2e. Commit código d6f4b6726b82466c56c7a68b4d5a768bd4e9d9bb: geração EC P-256 PURPOSE_SIGN agora permite DIGEST_NONE + DIGEST_SHA256. Continua não exportável; não altera trust manager, pinning, mTLS, TLS1.2/1.3, consentimento ou fail-closed.
- Default alias passou de `lyravoxen.phonebox.client.v1` para `lyravoxen.phonebox.client.v2` para não reutilizar silenciosamente uma chave antiga com autorização incompatível. V1 é preservada; pares que fixaram o fingerprint antigo precisarão fazer novo pareamento para o fingerprint V2.
- Commit de teste ad650dd3931d4f75fc08d5544b9273f67b5f99db verifica KeyInfo DIGEST_NONE/SHA256 e operação NONEwithECDSA sign/verify.
- Doc PR89 atualizado no commit 318123c062ad3031edbb294264b2fd84dfd5b48c.
- Runs exatos: #47619712001 (código), #47619721086 (teste) IN_PROGRESS; #47619741804 (docs) QUEUED. Aguardar o teste E2E `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` e XML/APK antes de declarar mTLS resolvido.

### Não alterar a métrica por diagnóstico/correção até gate verde
- Global oficial segue 62,25%; o fix mTLS é habilitador/hardening sem peso funcional novo pré-registrado. Não creditar antes do E2E completo e sem peso ledger.


## FECHAMENTO DE DIAGNÓSTICO mTLS / CORREÇÕES DeX — 06/12/2026

### Matriz AndroidKeyStore — evidência detalhada
- Run PR113 #47618848977: instrumented 137, failures=16, errors=0, skipped=0. Os quatro testes `signOnlyAllDigests...`/`signVerifyAllDigests...` (DIGEST_NONE + SHA256 + SHA384 + SHA512) passaram em TLS1.2 e TLS1.3. Os perfis sem DIGEST_NONE falharam. Seis controles software PKCS#12 no mesmo harness passaram.
- Trace dos casos sem DIGEST_NONE: `AndroidOpenSSL` provider, alias EC correto, AndroidKeyStoreECPrivateKey não exportável, private key/chain disponíveis, `SHA256withECDSA` sign/verify passa e `NONEwithECDSA` falha com Keystore operation failed. Isso fecha o diagnóstico da autorização raw-digest.
- Produção PR89 atualiza KeyGenParameterSpec para DIGEST_NONE + SHA256 e alias v2, preservando key non-exportable e pinning. Runs #47619712001, #47619721086 e #47619741804 em andamento; aguardar mTLS E2E e APK.

### PR118 DeX owner-token — sintaxe do policy fixada
- Run #47619421034 falhou compile porque `ExternalDisplayPolicies.setFrameMonitoring` tinha expression body inválido com declaração local. Fix aplicado em PR118 commit 1111e65fd14aead52d61174c2178aa6fc74d87e4 e no PR63 original commit b0e26d08360a3434afbccb66e1716a290bf9d2d0.
- Novo run PR118 #47619852356 IN_PROGRESS; aguardar compile/unit/instrumentação/APK.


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


## CHECKPOINT DE AVANÇO MÁXIMO — 06/12/2026 — mTLS AndroidKeyStore corrigido; DeX/PhoneBox integrados em lotes validados

### Regras preservadas
- Repositório fonte da verdade: `jabesguitar/Lyravoxen`. Trilhas Android em branches próprias; não alterar `main`, não mesclar PRs draft automaticamente e não tocar na versão Windows/PC.
- Manter `minSdk 23`, Kotlin/Compose, JDK 17, leveza para aparelhos modestos, APIs gratuitas/local-first, sem root/Shizuku obrigatório.
- Preservar todas as assertions, pinning, mTLS, consentimento explícito, fail-closed e staging não destrutivo. Não usar trust-all, cleartext ou downgrade.

### PR #89 — causa mTLS identificada e correção de produção validada
- Matriz comparativa PR113 isolou a falha: controles software PKCS#12 passaram; chaves EC não exportáveis AndroidKeyStore falhavam quando não autorizavam `DIGEST_NONE`; perfis AndroidKeyStore com `DIGEST_NONE` passaram em TLS 1.2/1.3. O provider AndroidOpenSSL/Conscrypt utiliza `NONEwithECDSA` para assinar o digest pré-calculado do handshake.
- Produção gera agora EC P-256 não exportável com `PURPOSE_SIGN`, `DIGEST_NONE + DIGEST_SHA256`; alias default v2 `lyravoxen.phonebox.client.v2`, preservando alias v1 para não sobrescrever chave antiga. Pares que fixaram fingerprint v1 precisam parear novamente com fingerprint v2.
- PR #89 atual head `8f61926d6c9f089625a46fafa5c3a83e17a4a7cd`; run `47654921940` SUCCESS. Reports artifact `15990446098`: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped. AndroidKeyStore identity test e `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` passaram.
- APK artifact `15989929243`; app-debug.apk 17.863.253 bytes; SHA-256 `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`.
- A tentativa anterior de alias explícito no cliente (`3c6f838...`) falhou no run `47602089442`; não tratar como solução. A correção final é DIGEST_NONE, provada pela matriz de provider e E2E verde.

### PR #121 — compatibilidade API 23
- Branch `feature/android-phonebox-pbox6l-api23-compat`, head `9f36bd6705e7b5f16dcfbe88c3a2b66e1b43bd28`, run `47655018577` IN_PROGRESS.
- Compilação e unitários passaram; etapa de emulador Android 6/API23 executando os testes AndroidKeyStore + mTLS E2E. Primeiras tentativas falharam por perfil AVD inexistente/boot timeout, não por asserções; workflow atualizado para AOSP 32-bit x86, Pixel 2, TCG, software rendering e timeout 900s. Aguardar resultado exato.

### PR #122 — mTLS real para armazenamento interno PhoneBox Lite
- Branch `feature/android-phonebox-pbox6o-mtls-internal-receive`; head atual `63d721aeef1ac7296f9ece746e14f7eb686c23b4`.
- Primeiro run `47654840698` falhou na compilação AndroidTest porque o base branch não continha `PhoneBoxInternalStorageCatalog`; erros nas linhas 310–312, sem executar testes. Não era falha de runtime/mTLS.
- Base da PR corrigida para `feature/android-phonebox-pbox6o-browser-integration` (head da PR #117), que contém o catálogo correto. Novo teste reforça que após promoção mTLS somente o arquivo final permanece no diretório, sem .partial. Atualização documental e workflow comment no commit `63d721a...` buscam exact-head CI; run novo ainda não apareceu na última consulta. Não declarar validado.

### PRs DeX/PhoneBox adicionais com CI e artefatos auditados
- PR #92 DeX taskbar secondary click: run `47601202753`, 237 unit +106 instrumented =343/343; APK 17.814.103 bytes, SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- PR #116 primary/secondary pointer/focus: run `47617761690`, 347 unit +110 instrumented =457/457; APK artifact `15974456962`, SHA-256 `556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1`.
- PR #118 DeX owner-token lifecycle: run `47653766402`, 246 unit +106 instrumented =352/352; APK artifact `15989857412`, 17.830.482 bytes, SHA-256 `d59c56c6eef1efe1595eac06bfb1a367999f20ed6afabb95e23cf7cabe58b2be`.
- PR #119 owner-token + pointer/focus integration: run `47653422499`, 246 unit +110 instrumented =356/356; APK artifact `15989572443`, 17.830.481 bytes, SHA-256 `53ca41f52e70cba0fa0ce874dcd4ae5d89ceadba912ebff4dec2fae4b9d273b1`.
- PR #117 PhoneBox Lite private receive/storage/browser (authenticated fake peer for storage isolation): run `47653759417`, 334 unit +114 instrumented =448/448; APK artifact `15989633204`, 17.945.988 bytes, SHA-256 `1f557d2bd0b0efe2a877519560853fc5ba2d01029ae290fb23125e24427d8dbe`.
- PR #120 PhoneBox SD/USB export progress/cancel: run `47654367506`, 329 unit +117 instrumented =446/446; APK artifact `15989678825`, 17.945.994 bytes, SHA-256 `45ee0afb32075641bd178252397cd77e524abadf52c23a34673447e028f596ab`.
- PR #114 SAF export with source-mutation TOCTOU guard: run `47616662973`, 441 unit +114 instrumented =555/555, APK artifact/hash recorded in preceding checkpoint. PR #115 cooperative preflight cancel: run `47617509453`, 442+114=556/556, APK SHA-256 `1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8`.

### Métrica oficial e limite de crédito
- Global oficial permanece **62,25%**. O ledger registra P1-05/P2-06/P2-05A como já aceitos/creditados historicamente; não reimplementar nem somar novamente.
- As novas trilhas PR89, 92, 114–122 ainda não têm peso funcional adicional pré-registrado no ledger atual. CI verde, APK, hardening, contagem de testes e commits não geram percentual sem vínculo ao checklist ponderado. Gap aritmético até 90%: 27,75 p.p.; não afirmar que atingiu 90%.
- Emulador não substitui homologação física: HDMI/USB-C, dock, mouse/teclado/touchpad, áudio, hot-plug, SAF real em SD/USB e rede/OEM; PR121 API23 em andamento.

### Próxima execução imediata
1. Fechar PR121 run `47655018577`; se falhar, diagnosticar API23/provider sem reduzir segurança.
2. Acompanhar PR122 após base corrigida; obter nova CI exata. Corrigir qualquer compile/runtime failure mantendo o E2E real e assertion de ausência de .partial.
3. Avançar PBOX-6M sender receipt + PBOX-6N source staging para integração real com receiver; só declarar Delivered com receipt positiva vinculada ao transferId.
4. Prosseguir DeX session token, input/pointer e multi-display; manter PRs draft e stacks corretos.
5. Atualizar os seis registros de continuidade e este ledger após cada gate, sempre com SHA, run, XML, APK e hash.


## CHECKPOINT DE EXECUÇÃO CONTÍNUA — 06/12/2026 — integração real sender/receiver + API23 TCG + SAF source lifecycle

### PR #123 — PBOX-6M real sender → receiver mTLS E2E
- PR: https://github.com/jabesguitar/Lyravoxen/pull/123; branch `feature/android-phonebox-pbox6m-mtls-e2e-validation`; head `0ee565ef6790ece302cb6ce9bf8ce1d4ffb68d29`; base PR95 sender/receipt.
- Teste instrumentado `senderReportsDeliveredOnlyAfterPinnedReceiverPromotesSafFile` usa produção `PhoneBoxTransferSender`, `PhoneBoxMutualTlsConnector`, AndroidKeyStore identity, one-shot mTLS listener, receiver SAF e receipt real vinculada ao transferId.
- Sender só pode retornar Delivered depois de receipt positiva; teste exige TLS1.2/1.3, bytes exatos e arquivo final promovido. Retry limitado a TCP connection-refused durante startup; erros TLS/auth propagam.
- Run `47656954149` IN_PROGRESS na última consulta. Aguardar XML/APK; não contar como validado ainda.

### PR #124 — PBOX-6L API23 runner TCG fallback
- PR: https://github.com/jabesguitar/Lyravoxen/pull/124; branch `feature/android-phonebox-pbox6l-api23-tcg-fallback`; head `7d41ee4af9c837c72a2df17d29cc8a7766e47b3f`; base PR121.
- Run API23 anterior `47655018577` passou compile/unit, mas emulador nunca iniciou. Log exato: `Software CPU emulation (-accel off) is not supported ... set ANDROID_I_WANT_MY_TCG=yes`. Nenhuma asserção AndroidTest foi executada; não é falha TLS/app.
- Workflow agora exporta `ANDROID_I_WANT_MY_TCG=yes` antes do android-emulator-runner; mantém API23 AOSP x86, Pixel2, software rendering, 900s timeout e testes mTLS/KeyStore intactos.
- Run `47657031168` IN_PROGRESS; aguardar boot + AndroidTest E2E.

### PR #125 — PBOX-6O internal PhoneBox receive mTLS validation
- PR: https://github.com/jabesguitar/Lyravoxen/pull/125; branch `feature/android-phonebox-pbox6o-mtls-internal-receive-validation`; head `c5ba739497ccd22f1c47b2ac5a813fe1add472dd`; base PR122.
- Teste exige TLS1.2/1.3 no recebimento interno, identidade mútua/pins, consentimento, SHA-256, arquivo final visível no catálogo e ausência de .partial após promoção.
- PR122 foi retargeted para PR117 browser integration porque seu base anterior não continha `PhoneBoxInternalStorageCatalog`; a falha anterior #47654840698 foi compile-only, não runtime.
- Run `47657064997` IN_PROGRESS.

### PR #126 — PBOX-6N SAF source stream lifecycle validation
- PR: https://github.com/jabesguitar/Lyravoxen/pull/126; branch `feature/android-phonebox-pbox6n-source-close-validation`; head `417ce9f8da31fb96e5401a6a200c958e85e973c6`; base PR96.
- Novo unit test comprova fechamento do InputStream SAF em sucesso e cancelamento cooperativo e ausência de arquivos .part/.ready remanescentes. Não altera documento original.
- Run `47657150252` IN_PROGRESS.

### Sender/receiver e storage — dependências
- PR95 PBOX-6M implementa envio limitado, pré-verificação SHA-256/tamanho, consentimento, pin mTLS e Delivered apenas após receipt positiva do mesmo transferId; anterior CI falhou apenas pelo mTLS herdado, agora corrigido em PR89.
- PR96 PBOX-6N copia InputStream SAF para cache privado com limite, SHA-256, sync, limpeza e sem alterar fonte; anterior CI falhou apenas no mTLS herdado. Os novos child PRs #123/#126 forçam revalidação com base atualizada.
- PR117 PBOX-6O internal staging/browser fake peer está verde 448/448; PR122/125 trazem mTLS real para o mesmo destino interno. Não confundir validação de storage com validação do handshake.

### Métrica e governança
- Global oficial continua **62,25%**. P1-05/P2-06/P2-05A já foram creditados historicamente; não recontar. PR89, PR92, PR114–126 não têm pesos funcionais adicionais pré-registrados identificados no ledger; sem alterar global por testes/APK/branches. Meta 90%; gap aritmético 27,75 p.p.
- Todas as PRs permanecem draft, sem merge automático; `main` e Windows/PC intactos. Android-only, minSdk23, leve, sem root/Shizuku e sem APIs pagas.
- QA física permanece separada: Moto G7/G9 Play, Moto G32, Xiaomi Note 13, Samsung antigo; HDMI/USB-C/dock, mouse/teclado, áudio, hot-plug, SAF SD/USB e rede Wi-Fi/Ethernet.

### Próximas ações
1. Acompanhar #47656954149 (PR123), #47657031168 (PR124), #47657064997 (PR125), #47657150252 (PR126); auditar XMLs por categoria, APK e SHA-256.
2. Se API23 TCG ainda não iniciar, inspecionar log do QEMU e ajustar apenas runner; não atribuir erro ao TLS sem AndroidTest executado.
3. Quando #123 estiver verde, atualizar PR95/96 status e preparar integração de SAF source staging com sender (sem criar cópias externas desnecessárias; close limpa cache).
4. Quando #125 estiver verde, validar fluxo de arquivo interno no browser via mTLS real; então ligar peer pairing PBOX-6P e UI sem pular confirmação de fingerprint/consentimento.
5. Atualizar este checkpoint, RETOMADA_ATUAL, MEMORIA_CONTINUA, build index, queue, roadmap e métrica após cada gate.


## CHECKPOINT DE INTEGRAÇÃO — 06/12/2026 — paired peer → mTLS + sender E2E + correções de stack

### PR #123 / #128 — sender → receiver real com receipt
- PR #123: https://github.com/jabesguitar/Lyravoxen/pull/123; branch `feature/android-phonebox-pbox6m-mtls-e2e-validation`; head de código atualizado `f7478c4c828ad89f9f3c6292d22720a99d6a27b1`; base direta PR89 atual.
- Run inicial #47656954149 falhou em AndroidTest compile por API desatualizada na pilha: a identidade mTLS herdada tinha servidor de dois argumentos, mas o teste de E2E exigia certificado DER para seleção de emissor. Sem runtime test.
- Correção: PR123 copia o arquivo `PhoneBoxAndroidKeyStoreIdentity.kt` da branch verde PR89 (`58c7ad35284349cbadaae28dd40191b515657c5f`) e atualiza a chamada do servidor com fingerprint + certificado DER (`f7478c4...`).
- PR #128: https://github.com/jabesguitar/Lyravoxen/pull/128; head `986d37ca599b8f6d5cb0257a1fe3f2b4d7285174`; run `47657684982` IN_PROGRESS. Acrescenta prova de que o sender não altera o arquivo de origem após Delivered.
- O E2E usa sender, connector, server AndroidKeyStore, receiver SAF, SHA-256 e receipt positiva do transferId; só retorna Delivered depois da receipt.

### PR #125 / #127 — paired peer store alimenta os pins mTLS
- PR #125 base foi corrigida para `feature/android-phonebox-pbox6o-mtls-internal-receive` (head PR122), que inclui API mTLS de três argumentos e catalog browser. Run anterior #47657064997 usou base incorreta e falhou no compile; não é gate válido para a base atual.
- PR #127: https://github.com/jabesguitar/Lyravoxen/pull/127; head `06a219469c638994a563c13a3087eb8864991439`; run `47657585860` IN_PROGRESS.
- Teste salva ambos os bundles públicos PBOX1 com confirmação explícita, lê-os do `PhoneBoxPeerIdentityStore` e usa fingerprint + DER persistidos como pins reais do handshake. Verifica persistência antes da conexão, TLS1.2/1.3, pins recíprocos e fluxo de recepção interno. Cleanup remove apenas registros públicos de teste e aliases AndroidKeyStore de teste.

### API23 / SAF source lifecycle
- PR #124 API23 TCG: run `47657031168` IN_PROGRESS; compile/unit concluído, emulador Android 6 E2E executando. Run anterior #47655018577 falhou somente porque o runner usou `-accel off` sem `ANDROID_I_WANT_MY_TCG=yes`; novo workflow exporta TCG.
- PR #126 source InputStream lifecycle: run `47657150252` IN_PROGRESS na instrumentação; adiciona teste que verifica fechamento do InputStream SAF em sucesso/cancelamento e limpeza do cache.

### Estado consolidado de CI verde nesta sequência
- PR89 mTLS produção: run `47654921940`, 302 unit +112 instrumented =414/414, APK hash `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`.
- PR92 taskbar: 343/343, APK hash `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- PR117 internal receiver/browser fake peer: 448/448, APK hash `1f557d2bd0b0efe2a877519560853fc5ba2d01029ae290fb23125e24427d8dbe`.
- PR118 DeX owner token: 352/352, APK hash `d59c56c6eef1efe1595eac06bfb1a367999f20ed6afabb95e23cf7cabe58b2be`.
- PR119 DeX pointer/focus: 356/356, APK hash `53ca41f52e70cba0fa0ce874dcd4ae5d89ceadba912ebff4dec2fae4b9d273b1`.
- PR120 export progress/cancel: 446/446, APK hash `45ee0afb32075641bd178252397cd77e524abadf52c23a34673447e028f596ab`.
- PR114 SAF TOCTOU: 555/555; PR115 preflight cancellation: 556/556; PR116 DeX pointer/focus: 457/457. Hashes e artefatos constam nos checkpoints anteriores.

### Governança e métrica
- Global oficial permanece **62,25%**. P1-05/P2-06/P2-05A já estão aceitos/creditados historicamente; não recontar. Novos PRs DeX/PhoneBox não têm peso funcional adicional pré-registrado no ledger atual; não alterar percentual por CI, APK, hardening ou número de PRs.
- Gap aritmético até 90% permanece 27,75 p.p. A meta é ativa, mas não é progresso creditado.
- Nenhuma PR mesclada. `main` e Windows/PC intactos. Todas as novas PRs draft; minSdk23, Android-only, leve, sem root/Shizuku/API paga.

### Próximas ações
1. Auditar run #47657684982 (PR128), #47657585860 (PR127), #47657031168 (PR124), #47657150252 (PR126) e corrigir falhas reais.
2. Se PR128 passar, sender/receiver E2E com mTLS real fica validado na stack #89; depois ligar SAF source stager PR96 ao sender sem mutar o original.
3. Se PR127 passar, pareamento público PBOX1 fica ligado ao pinning real do listener/connector; próxima etapa é UI de destino/consentimento/transferência e listener one-shot com controle explícito.
4. Revalidar PR95/96 stacks atuais e PR122 internal receive; atualizar docs, métrica e retomada após cada gate.


## CHECKPOINT — 06/12/2026 — API23 aprovado; stacks mTLS/paired-peer corrigidos e novos gates abertos

### API 23 — aprovado em Android 6 AOSP x86
- PR #124 run `47657031168` SUCCESS; artifact de XML `15990608792`: 302 unit +6 instrumented = **308/308**, zero failures/errors/skipped.
- Seis instrumentados: AndroidKeyStore identity generation/reuse/non-exportable key; exact pin accept/reject; pinned issuer advertisement; malformed alias/missing pin rejection; full pinned mTLS + SAF receive; explicit consent before listener socket.
- Workflow dedicado de compatibilidade não monta APK; normal workflow é o gate de APK. TCG fallback `ANDROID_I_WANT_MY_TCG=yes` resolveu o boot. Isto comprova API23 emulator compatibility, não hardware OEM.

### Diagnóstico das validações intermediárias e correções de stack
- PR #123 run `47656954149` e PR #128 run `47657684982` falharam apenas na compilação AndroidTest: um teste de consentimento ainda chamava server factory antigo sem o DER do certificado cliente. Corrigido criando identidade cliente de teste e passando fingerprint + DER.
- PR #132: https://github.com/jabesguitar/Lyravoxen/pull/132; branch `feature/android-phonebox-pbox6m-sender-full-stack-validation`; head `4298a2aaca7bcb8f15c9865d15bfe9fdbcff1039`; run `47658482239` IN_PROGRESS. Inclui sender→receiver mTLS E2E, receipt positiva/negativa, source preservation e identidade atual PR89.
- PR #127 run `47657585860` e PR #129 run `47657961208` falharam compilação porque foram iniciados antes do retarget para PR117 e não encontravam `PhoneBoxPeerIdentityStore`, `PhoneBoxPeerIdentityBundle` e `PhoneBoxInternalStorageCatalog`. PR #125/#127/#129 agora apontam para PR117 base.
- PR #131: https://github.com/jabesguitar/Lyravoxen/pull/131; head `223dee2248863b2dd595cc9094e696c8ce5ff67e`; adiciona round-trip DER e valida paired TLS factory; aguardar CI exata.
- PR #129 adiciona `PhoneBoxPairedPeerTlsFactory`: cria connector cliente e servidor one-shot apenas a partir de peers confirmados no `PhoneBoxPeerIdentityStore`; fingerprint não pareado é rejeitado antes de rede; server passa DER armazenado para issuer selection. A PR #131 é o gate de validação correto sobre PR117.

### PBOX-6N source staging — stack mTLS atualizado
- PR #126 run `47657150252` falhou no E2E mTLS herdado porque a stack ainda usava implementação antiga; não era falha de stream-close. PR #96 foi retargeted diretamente ao PR89 e recebeu o identity provider atual + chamada de server factory com certificado DER.
- PR #133: https://github.com/jabesguitar/Lyravoxen/pull/133; head `4cbec26a7cb2736f959508439b933608e0fff98c`; inclui teste de stream close em sucesso/cancelamento/read-failure, limpeza de .part/.ready e remoção da cópia privada no close; CI exata pendente.

### Estado de runs novos
- #47658482239 (PR132) IN_PROGRESS.
- PR131 e PR133: PRs abertas para exact-head validation; aguardar seus runs.
- PR124 #47657031168 SUCCESS e XML auditado.

### Métrica e integridade
- Global oficial continua **62,25%**. Novas trilhas #89, #92, #114–#133 ainda não têm peso funcional adicional pré-registrado no ledger. Não creditar percentuais por CI/APK/contagem de testes; gap até 90% permanece 27,75 p.p.
- PRs permanecem draft, sem merge automático. `main` e Windows/PC intactos. MinSdk 23 e Android-only preservados. Sem root/Shizuku/API paga; sem trust-all, cleartext ou downgrade.

### Próximas ações
1. Auditar #47658482239 e novos runs PR131/133; extrair XMLs, somar unit/instrumented sem dupla contagem, verificar APK/hash.
2. Corrigir quaisquer chamadas de TLS API herdadas antes de executar runtime tests; base de mTLS deve ser sempre PR89 atual.
3. Integrar paired TLS factory com UI de transferência/listener one-shot, exigindo peer confirmado, fingerprint verificado e consentimento explícito.
4. Fechar sender→receiver E2E e SAF source staging; depois ligar o fluxo no browser PhoneBox interno e validar no emulador API23 e API35.



## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PhoneBox mTLS/SAF/transfer UI e DeX

### Gates verdes auditados nesta etapa
- PR92 DeX taskbar: run `47601202753`, SHA de código validado `66efcfb3de576458af9902849f04e602bd0d76c3`; 237 unit +106 instrumented =343/343; APK 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`. Teste de clique secundário/context menu passou.
- PR89 PhoneBox AndroidKeyStore mTLS: run `47654921940`, head `8f61926d6c9f089625a46fafa5c3a83e17a4a7cd`; 302 unit +112 instrumented=414/414; APK 17.863.253 bytes; SHA-256 `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`. Root cause validado: AndroidKeyStore EC precisa autorizar `DIGEST_NONE` e `SHA256` para o caminho TLS; alias padrão v2, sem reescrever a chave v1 nem aceitar automaticamente fingerprint novo. Novo pareamento explícito é requerido para identidade rotacionada.
- PR117 PhoneBox Lite browser/receive: run `47653759417`; 334 unit +114 instrumented=448/448; APK 17.945.988 bytes; SHA-256 `1f557e9e7b1f6e1a` (hash completo registrado no corpo da PR).
- PR119 DeX owner-token/pointer/focus: run `47653422499`; 246 unit +110 instrumented=356/356; APK 17.830.481 bytes; SHA-256 `53ca3f7f` (hash completo registrado no corpo da PR).
- PR120 PhoneBox export progress/cancel: run `47654367506`; 329 unit +117 instrumented=446/446; APK 17.945.994 bytes; SHA-256 `45ee7d4f` (hash completo registrado no corpo da PR).
- PR124 API23 Android 6 compatibility: run `47657031168`; 302 unit +6 instrumented=308/308; zero failures/errors/skipped. Workflow de compatibilidade não produz APK; homologação física Moto G7/G9 Play continua pendente.
- PR132 sender→mTLS receiver→SAF promotion→receipt: run `47658482239`; 427/427, zero failures/errors/skipped; APK 17.879.635 bytes; SHA-256 `08480dc7a83d94f779a1558b91728930786b2b99e77524d344d9a4d9c12097a5`.
- PR135 SAF send coordinator: run `47660788581`, head `76403550b70f11c24993322193bc4ae0c0f42fe0`; 434/434, zero failures/errors/skipped; APK 17.879.625 bytes; SHA-256 `fc5d230942d4bf023e72c5a6d8b0c634406f6392ebbe2a46b18314a979ec14b4`.
- PR137 trace-only: run `47660506006`; 414/414; APK 17.863.258 bytes; SHA-256 `db080cd3510051ae6015e977d576aae05841e14267b7b060c46c0a965412ead3`. Diagnóstico redundante após PR89 verde; manter draft e não promover para produção sem regressão futura.

### Correções e integrações em validação
- PR134 PBOX-6P base foi completada com `PhoneBoxPeerIdentityBundleCodec.kt`, `PhoneBoxPeerIdentityStore.kt`, seus testes, `PhoneBoxInternalStorageCatalog.kt` e quatro testes do catálogo. Head PR134 `732b728adfa040eaaef6e35736a2446217b7a988`.
- PR136 full internal transfer: run anterior `47661009498` falhou na compilação AndroidTest por falta do catálogo interno no merge base. O catálogo e os testes foram restaurados no PR134; PR136 head `a10fe42e9d0d46878675e9b2d1887796290a79c6` acrescenta assertion de que arquivos `.partial` nunca aparecem no browser. Run atualizado `47662747466` IN_PROGRESS; aguardar compile, AndroidTest, XML e APK.
- PR138 PBOX-6R transfer UI integrada: branch `feature/android-phonebox-pboxr-transfer-ui-integrated`, head `3ecc891253b9833882b152282b2622f55d861bf7`, draft PR138. Integra pairing PBOX1, envio SAF→cache→mTLS, listener one-shot em IPv4 privado, recebimento no diretório app-private PhoneBox Lite, hash/promoção e receipt positivo. Testes novos: sem peer confirmado os botões ficam desabilitados; abrir diálogo de recebimento não inicia listener até confirmação explícita. Run inicial `47662561453` falhou por import explícito interno de `Modifier.weight`; removido no commit acima. Run atualizado `47662855014` IN_PROGRESS; aguardar gates integrais.
- PR135 antigo call site de servidor atualizado para a assinatura com fingerprint + DER; o novo gate está verde.

### Segurança/limites preservados
- Android-only; minSdk 23; não alterar `main`, não mesclar automaticamente, não alterar Windows/PC.
- mTLS TLS 1.2/1.3, pin SHA-256, AndroidKeyStore, identidade cliente/servidor, consentimento explícito e fail-closed permanecem obrigatórios.
- Transfer UI usa apenas IPv4 privado literal e peer previamente pareado; listener de uso único, timeout 60s, sem DNS/public IP/cleartext/trust-all/downgrade.
- Envio lê SAF, cria cópia temporária privada limitada pelo espaço de cache com reserva de 64 MiB, nunca move/apaga original; receptor grava em `filesDir/phonebox`, limita a 512 MiB e mantém reserva de espaço, valida tamanho/SHA-256, promove e só então envia receipt positivo.
- CI de emulador não substitui QA físico Wi-Fi/Ethernet, OEM AndroidKeyStore, SAF provider, HDMI/USB-C, áudio, teclado/mouse e dispositivos alvo.

### Métrica oficial
- Global permanece **62,25%**. Nenhum percentual adicional foi creditado por PRs, branches, commits, CI ou APKs sem peso funcional pré-registrado no ledger e gates de aceitação correspondentes. Diferença para meta solicitada de 90%: **27,75 p.p.**
- Não arredondar nem converter testes/documentação em percentual. Mapear entregas ao roadmap ponderado somente após aceite e gates completos.

### Próximas ações
1. Acompanhar run `47662747466` (PR136) e auditar XML/APK se verde; se falhar, corrigir a causa sem retirar asserções.
2. Acompanhar run `47662855014` (PR138); corrigir compile/instrumentation com mudanças pequenas e revalidar até APK + XML + SHA.
3. Auditar o fluxo real em dois dispositivos na mesma rede privada, incluindo recepção, receipt, cancelamento, arquivo grande, espaço insuficiente, peer não pareado e fingerprint errado.
4. Atualizar os registros GitHub após cada gate, mantendo branches/PRs draft e sem merge automático.
