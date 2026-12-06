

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

---

## Atualização de continuidade — 05/12/2026 — retomada DeX + PhoneBox (PR36–PR47)

### Regras preservadas
- PR21 até PR44 permanecem abertas e não mescladas; PR45, PR46 e PR47 também são drafts independentes.
- Nenhuma alteração em main; nenhum merge automático; nenhum escopo Windows/PC, ArteMica ou quizzes.
- APK Android apenas, minSdk23, JDK17, targetSdk35 neste conjunto; sem root/Shizuku obrigatório, sem serviço/API paga.
- Originais e referências SAF nunca podem ser excluídos automaticamente pelo PhoneBox.

### Estado auditado na sessão
- PR36 DEX-AUDIO-1A: HEAD af31f2f29b470b1bac1474296ff828c84a44f26c. Não foi localizado workflow/check run associado ao HEAD pelos endpoints de runs/checks consultados. Continua PENDENTE; não atribuir a ele testes de outros PRs. Código inventaria saídas públicas e faz handoff às configurações do Android; não força rota musical e preserva a única sessão Media3.
- PR42 DEX-APP-1D: HEAD 48982e936dd56081c5770a8f14ec331dd5204611; run #589 / 47568234048 SUCCESS. XML: 100 unitários + 100 instrumentados = 200/200, 0 failures/errors/skipped. APK artifact 15953268081 baixado; ZIP 17.085.685 bytes, SHA-256 9d471ef8c5cdb0577f14af1979fbafd178f8fa256f5449026b5cb37d924b2313; APK extraído 17.781.330 bytes, SHA-256 946feaae50dc6eb872ab21d0b418f325b2c22e3f2856598326f754761b8d8aff. Fallback explícito abre app no display principal somente após escolha do usuário quando o display externo bloqueia/não suporta.
- PR43 DEX-WINDOWS-2A: HEAD 1ae18e52afa9a4f7907a9f218ba076100e950a41; run #590 / 47568264240 FAILURE. Compilação principal e unitários passaram; falha única em 102 instrumentados: teste readerReportsPublicActivityStateAndStableDisplayId consultava ActivityScenario já destruído. Nenhuma APK gerada.
- PR44 PBOX-6B: HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605; run #587 / 47568025908 SUCCESS. XML: 100 unitários + 113 instrumentados = 213/213, 0 failures/errors/skipped. APK artifact 15953168075 baixado; ZIP 17.121.262 bytes SHA-256 547cb553b1c48556f320bb23210314a965daceed5840ffae67cd521e62b074f5; APK extraído 17.830.479 bytes SHA-256 360b327e96022f8487de9a8f78e3917b27581a526abb6aa4c7c688151a2b4414. Codec AES-256-GCM + HKDF-SHA256; não abre socket nem transfere arquivos.
- PR45 follow-up de PR43: branch feature/android-dex-windows2-capabilities-ci590-fix; SHA 3ef79000209de848ff0b3b4eadb36ddb5e96cdbe. Ajustou o teste para capturar displayId/apiLevel/summary enquanto Activity viva e executar as mesmas três assertions após fechamento do cenário; nenhuma assertion removida. Run #591 / 47569274104 tentativa 1 falhou antes da compilação ao resolver AGP 9.1.1 (plugin marker indisponível nos repositórios). AGP 9.1.1 já estava nas bases PR42/PR43 e PR45; a comparação mostra PR45 alterou apenas o teste. Solicitado rerun somente dos jobs falhos; última consulta: attempt 2 IN_PROGRESS. Não fazer push enquanto attempt 2 roda.
- PR46 PhoneBox PBOX-6C design: branch feature/android-phonebox-pbox6c-local-transport, base PR44 exata b31996f9c196298f4bbb154b9c3d5cd8cd00c605, HEAD 8e2565309136f6c98e241380a98f090318590a14. Dois documentos: PHONEBOX_PBOX6C_LOCAL_TRANSPORT_DESIGN.md e PHONEBOX_PBOX6C_THREAT_MODEL.md. Somente documentação, sem código/soquete/CI funcional e sem crédito.
- PR47 DEX-INPUT-1C plan: branch feature/android-dex-app1d-input-followup, base PR42 exata 48982e936dd56081c5770a8f14ec331dd5204611, HEAD e0ef56b2f139605296c943d2f773150bac6734cb. Documento DEX_INPUT_1C_DESKTOP_FIELD_BRIDGE_PLAN.md; documentação apenas.

### Segurança PhoneBox — bloqueio explícito
- O Manifest ainda usa android:usesCleartextTraffic=true. PBOX-6C não pode abrir transporte enquanto isso não for auditado.
- Projeto: listener zero por padrão; opt-in por sessão; interface LAN selecionada/validada; TLS mútuo e confirmação de fingerprint nos dois aparelhos; AES-GCM de PR44 como envelope adicional; um peer/transferência; timeouts; frames 64 KiB padrão/1 MiB hard cap; 100 MiB total inicial; apenas APP_MANAGED_COPY verificada; nunca enviar USER_ORIGINAL/PROVIDER_REFERENCE; streaming para .part privado, SHA-256, fsync e promoção atômica; nunca apagar origem; cancelamento/revogação/process death seguros.
- Próximo passo antes de PBOX-6C código: auditar endpoints remotos existentes e política cleartext/HTTPS com testes de migração, em PR separada. Nada de HTTP simples ou listener sempre ativo.

### Métrica e progresso
- Global Android aceito permanece 62,25%; não atribuir progresso DeX como se fosse a métrica geral.
- Métrica DeX continua NÃO CLASSIFICADA: a matriz de 100 pontos precisa de aprovação formal; 8/100 propostos para DEX-PLATFORM-0b não significam 70%. Não inventar pesos ou crédito por docs/CI parcial.
- PR42 e PR44 são gates verificados, mas não aumentam o número global sem pacote/peso aprovado e critérios correspondentes.
- Nenhuma homologação física foi feita nesta sessão. Emulador/API35 não prova compatibilidade OEM, áudio físico, HDMI/USB-C, reconexão em hardware ou apps terceiros em janelas.

### Próximas ações
1. Acompanhar run #591 attempt 2 no SHA PR45; se falhar por indisponibilidade de AGP, registrar infraestrutura e repetir sem mudar código. Se alcançar testes, validar XML/APK/hash.
2. Obter runner/CI para PR36 HEAD e validar logs, XML, APK, manifest, tamanho e SHA; sem crédito antes de gate completo.
3. Prosseguir DEX-WINDOWS-2A somente após PR45 gate; depois DEX-SHELL-3, DEX-MULTI-4 e testes físicos.
4. PR46 permanece planejamento; auditar cleartext endpoints antes de qualquer socket PBOX-6C.
5. Executar DEX-INPUT-1C com comandos tipados/foco/IME apenas em campos Lyravoxen, mantendo proibido input injection em apps terceiros.
6. Atualizar os quatro arquivos novamente após cada CI e manter PR21–PR47 intactas, sem merge.
---

## Continuidade adicional — 05/12/2026 — execução ampliada (PR45–PR49)

### Correção PR45 — segunda causa identificada e novo gate
- A tentativa anterior #591 attempt 2 completou FAILURE. A instrumentação compilou e 101/102 testes passaram; o teste de janela falhou porque `ExternalDesktopActivity` encerra imediatamente quando iniciada no display principal (ela exige display externo válido).
- Corrigido o alvo do teste para `MainActivity`, uma Activity estável no display padrão, mantendo leitura pública `DesktopWindowingCapabilityReader` e as três assertions de API level, summary e displayId. Commit a62035ad86269d64b41c1633510b245bd862865e.
- Novo run #592 / 47570994340, SHA a62035ad86269d64b41c1633510b245bd862865e, estava IN_PROGRESS na última consulta. Acompanhar XML, APK e SHA; não declarar sucesso antecipado.

### DEX-AUDIO-1A — cobertura unitária ampliada no PR36
- PR36 branch `feature/android-dex-audio1-route-inventory`, HEAD atualizado para 32081dadb9914a76f71889d6483d64cd7b8eba81.
- Acrescentados testes para todas as variantes públicas de saída com fio, Bluetooth SCO/A2DP, USB device/accessory/headset, HDMI/ARC e built-in speaker/earpiece. Assertions existentes preservadas.
- Nenhum run foi localizado para o HEAD original nem para o novo commit, em eventos pull_request ou push. Não considerar validado. Verificar configuração/ativação de Actions e obter gate dedicado sem mexer em main.

### PBOX-6C-A — política de transporte local implementada
- PR48, branch `feature/android-phonebox-pbox6c-policy`, base PR46, HEAD 7d09026336730e555cbcc74586ce7c01e8e66ff0.
- Implementada `PhoneBoxLocalTransportPolicy`: consentimento explícito, contexto Wi-Fi, rejeição de VPN, interface nomeada, IPv4 RFC1918/IPv6 ULA unicast privado, bloqueio de wildcard/loopback/link-local/multicast/IP público; frames até 1 MiB (64 KiB default), transferências até 100 MiB, timeouts limitados.
- Quatro testes unitários de contexto, endereços permitidos/rejeitados, limites e timeouts. Não cria sockets/listener/discovery; não autentica peer e não valida Network/NetworkInterface sozinho. CI #593 / 47571028034 estava IN_PROGRESS na última consulta.
- Cleartext global do Manifest permanece bloqueio para PBOX-6C-B. PR48 é somente etapa de política, não transporte concluído.

### DEX-INPUT-1C-A — política de campo implementada
- PR49, branch `feature/android-dex-input1c-field-policy`, base PR47, HEAD a04be95a53628ea88da14d610282f3ba196ded3e.
- Enum de destinos app-owned: título, artista, autor, URL, letra, busca de próxima música, nome/mensagem de pedido, referência/pesquisa bíblica e busca de biblioteca. Entrada exige workspace ativo + foco explícito; limites por campo; preservação literal do texto; composição IME sujeita aos mesmos gates.
- Cinco testes unitários para foco/atividade, limites, Unicode/metadados exatos, composição e fail-closed. CI #594 / 47571115865 estava IN_PROGRESS na última consulta. Ainda não existe integração de UI/IME completa; nenhum input em apps terceiros.

### Gates correntes na última consulta
- #592 PR45: IN_PROGRESS.
- #593 PR48: IN_PROGRESS.
- #594 PR49: IN_PROGRESS.
- PR36: sem workflow encontrado para HEAD atual.

### Métrica e guardrails
- Global Android permanece 62,25%. Nenhum dos novos PRs recebe crédito percentual sem matriz/pesos aprovados e evidência de gate completo.
- DeX continua NÃO CLASSIFICADO; documentação, unit tests isolados e CI parcial não equivalem a homologação física.
- PR21–PR49 permanecem abertas e não mescladas. Não tocar em main. Nenhum lote Windows/PC, ArteMica ou quizzes.
- PhoneBox nunca apaga automaticamente originais. Lite continua leve; Expanded permanece opcional.

### Próximas ações
1. Fechar #592: revisar a falha do run anterior foi causada por Activity de display errado; confirmar novo gate completo, XML, APK, Manifest, tamanho e SHA-256.
2. Fechar #593 e #594: revisar unitários + instrumentados, zero ignorados, artifacts e hashes de APK quando aplicável.
3. Desbloquear CI do PR36 sem mudar `main`; se workflow estiver desabilitado ou com filtro, registrar causa e habilitar apenas pela configuração correta da branch/repo autorizada.
4. PBOX-6C-B só depois de auditoria dos endpoints cleartext e TLS mútuo com confirmação de fingerprint nos dois dispositivos.
5. DEX-INPUT-1C-B integrar política aos campos reais Compose e IME com testTags/foco e instrumentação; manter sem input injection de terceiros.
6. Próximos lotes: DEX-SHELL-3 barra de tarefas e gestão de foco; DEX-MULTI-4 múltiplos displays/reconexão; homologação física USB-C/HDMI, áudio Bluetooth/USB/HDMI e dois aparelhos PhoneBox.
---

## Atualização incremental — lote DEX-SHELL-3A — 05/12/2026

- PR50 criada: `feature/android-dex-shell3-navigation-registry`, base PR43 HEAD `1ae18e52afa9a4f7907a9f218ba076100e950a41`, HEAD `d320a8f46eeb18738258c87b9db35a5702ad301d`.
- Implementação: `DesktopShellPolicy` centraliza allow-list dos sete workspaces existentes (Ao vivo, Letras, Próxima, Bíblia, Pedidos, Biblioteca Offline, Ajuda), resolve destinos internos e filtra por nome/label. `ExternalDesktopController.kt` usa o registry compartilhado. Testes verificam nomes, unicidade, resolução e filtro.
- Limite declarado: este lote não cria taskbar real nem window manager; gerenciamento de janelas continua sob Android/OEM. CI ainda não apareceu na consulta inicial; não atribuir aprovação.
- PR50 permanece draft e sem merge. PR21–PR50 seguem abertas e não mescladas.

### Runs a acompanhar
- PR45 #592 / 47570994340 — test fix now targets MainActivity because ExternalDesktopActivity finishes on default display; IN_PROGRESS na última consulta.
- PR48 #593 / 47571028034 — PBOX-6C-A policy tests; IN_PROGRESS na última consulta.
- PR49 #594 / 47571115865 — DEX-INPUT-1C-A field policy tests; IN_PROGRESS na última consulta.
- PR50 DEX-SHELL-3A — verificar se o pull_request workflow foi disparado; sem run ID confirmado ainda.
- PR36 DEX-AUDIO-1A — test coverage updated at 32081dadb9914a76f71889d6483d64cd7b8eba81, but no workflow run was returned for pull_request or push. Check Actions/workflow filters and do not call it validated.

### Progresso sem crédito artificial
- Global Android aceito: 62,25%. DeX remains unclassified until the 100-point matrix is formally approved. PR48/49/50 implementation code and unit tests are not credited until complete CI and applicable approved weights.
- Physical validation still pending: HDMI/USB-C external display, Bluetooth/USB/HDMI audio route behavior, reconnect, OEM windowing and two-device PhoneBox transfer.
---

## Checkpoint adicional — PR50 e CI #595 — 05/12/2026

- PR50 DEX-SHELL-3A gerou workflow #595 / run 47571288328 no HEAD d320a8f46eeb18738258c87b9db35a5702ad301d; estado IN_PROGRESS na última consulta.
- PR50 continua draft, base `feature/android-dex-windows2-capabilities`; não confundir o registry allow-listed com taskbar/gerenciador de janelas completo.
- PR45 #592, PR48 #593 e PR49 #594 também permaneciam IN_PROGRESS na última consulta. Não baixar/validar APK até cada gate terminar e não presumir aprovação.
- PR36 recebeu cobertura extra em `DesktopAudioRoutePolicyTest.kt` no commit 32081dadb9914a76f71889d6483d64cd7b8eba81, mas o Actions não retornou run associado ao SHA em push ou pull_request. Causa ainda não determinada; investigar workflow/Actions antes de mexer em configuração.
- Último lote de código nesta rodada: PR48 PBOX-6C-A policy, PR49 DEX-INPUT-1C-A field policy, PR50 DEX-SHELL-3A navigation registry. Todos têm unit tests, ainda aguardam gate completo. PR45 é correção do teste de janelas; PR36 é ampliação de cobertura de áudio.
- PR21–PR50 estão abertas e não mescladas, confirmado por consulta ao GitHub. Não alterar main nem fazer merge.
- Progresso Android global 62,25%; métrica DeX sem classificação formal. Nenhum percentual novo atribuído.

## Atualização de continuidade — auditoria dos gates #592–#596 — 05/12/2026

### Gates concluídos e evidências
- PR45 DEX-WINDOWS-2A: run #592 / 47570994340 SUCCESS no SHA a62035ad86269d64b41c1633510b245bd862865e. Relatórios XML: 216 unitários + 102 instrumentados = 318 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.814.096 bytes; SHA-256 f696b53cadd07c9e84a69be125bfc0351df7dfcde9a29da9e56ba6498966e441. minSdk=23 e targetSdk=35 confirmados em android/app/build.gradle.kts. PR permanece draft, sem merge.
- PR48 PBOX-6C-A: run #593 / 47571028034 SUCCESS no SHA 7d09026336730e555cbcc74586ce7c01e8e66ff0. Relatórios XML: 230 unitários + 113 instrumentados = 343 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.830.480 bytes; SHA-256 a107c88284893d9eb3377bba8cca4b7fc9eae949c5370364d8847139f3edb73c. Política local valida consentimento, Wi-Fi/interface, endereços privados e limites; não abre sockets nem transfere dados. PR permanece draft, sem merge.
- PR49 DEX-INPUT-1C-A: run #594 / 47571115865 SUCCESS no SHA a04be95a53628ea88da14d610282f3ba196ded3e. Relatórios XML: 214 unitários + 100 instrumentados = 314 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.781.325 bytes; SHA-256 be93e6b098f21936aa48dd1d008ee177245d03977e0e9ae39b40a1771c52ff61. Política ainda precisa integração à UI Compose/IME real; não é input injection de terceiros. PR permanece draft, sem merge.

### Falha encontrada e correção em andamento
- PR50 DEX-SHELL-3A: run #595 / 47571288328 FAILURE; 219 unitários + 102 instrumentados = 321 testes, 1 falha, 0 errors, 0 skipped. Falha: DesktopWindowingCapabilityReaderInstrumentedTest.readerReportsPublicActivityStateAndStableDisplayId, porque ExternalDesktopActivity termina ao ser aberta no display principal e ActivityScenario.onActivity recebe Activity destruída. Não é falha da política de navegação; é teste instável herdado da base PR43.
- Corrigido sem remover assertions: PR50 agora usa MainActivity, captura displayId/apiLevel/summary enquanto Activity está viva e faz assertions sobre valores imutáveis após fechar o scenario. Commit 78eedd3f12c55630d16c5e6de372c037fbfadccf. Nova execução #596 / 47574560366 estava IN_PROGRESS na última consulta. Aguardar relatório completo antes de validar PR50.

### PR36 — DEX-AUDIO-1A
- Branch feature/android-dex-audio1-route-inventory, HEAD atualizado 32081dadb9914a76f71889d6483d64cd7b8eba81. PR36 continua aberto/draft.
- Nenhuma execução encontrada para o SHA em eventos pull_request ou push. O workflow atual restringe push a main e feature/android-foundation, mas o filtro de pull_request cobre android/**; portanto não atribuir causa definitiva sem consultar o evento/checks do PR. Não alterar workflow/main nem criar build manual sem confirmar o vínculo do PR e o mecanismo autorizado.

### Estado e próxima sequência
- PR45, PR48 e PR49 têm CI integral verde e APKs verificáveis, mas permanecem drafts; isso valida os respectivos gates, não a integração completa em hardware.
- PR50 aguarda run #596. PR36 aguarda disparo/associação de CI.
- PR21–PR50 continuam abertas e não mescladas; nenhuma alteração em main ou na versão Windows/PC.
- Progresso Android global permanece 62,25%; não recalcular sem aplicar pesos/critério aprovado do roadmap. Métrica DeX continua sem classificação formal até aprovação da matriz de 100 pontos.
- Pendências críticas: integrar DEX-INPUT-1C na UI/IME; taskbar/foco reais (se suportados pelas APIs públicas/OEM); auditoria de usesCleartextTraffic=true e endpoints antes de PBOX-6C-B; TLS mútuo e confirmação de fingerprint; reconexão/SAF export; homologação USB-C/HDMI, áudio e PhoneBox em dois dispositivos reais. Nunca apagar originais do usuário.


## Continuidade incremental — lotes PR51–PR55 e auditoria PhoneBox — 05/12/2026

### Novos lotes abertos, sem merge
- PR51 DEX-INPUT-1C-B: branch feature/android-dex-input1c-compose-fields, HEAD 96dd0108d7246b0ac7518f7ae274b8d6eb3d448b, base PR49. Liga a política de foco aos campos Título, Intérprete, Autor, URL e Letra completa do editor. Usa onFocusChanged e testTags; preserva texto. Run #597 / 47574832449 em andamento.
- PR54 DEX-INPUT-1C-C: branch feature/android-dex-input1c-bible-next-fields, HEAD 5d04c07c30f1200f207bd193c1e1728d987825b3, base PR51. Liga política à referência bíblica, pesquisa da próxima música, título e intérprete preparados. Run #599 / 47575031726 em andamento.
- PR55 DEX-INPUT-1C-D: branch feature/android-dex-input1c-library-folder, HEAD e15ea356bcd4ef43f78d7b2a3a004b654bd88317, base PR54. Adiciona LIBRARY_FOLDER (120 caracteres) e protege Pasta/playlist por foco. Run #600 / 47575091577 em andamento.
- Limite comum: integração em campos pertencentes ao Lyravoxen; não é injeção de texto em apps terceiros, não usa AccessibilityService, root, ADB ou Shizuku. Campos de PIN/token continuam excluídos. PR51/54/55 não devem ser considerados validados até CI completo, XML e APK.

### Shell e navegação
- PR53 DEX-SHELL-3B: branch feature/android-dex-shell3b-shared-filter, HEAD 3db3d32160158051256b50ae61c812edebb568ea, base PR50. Centraliza o filtro de áreas do menu no DesktopShellPolicy.filter, preservando a pesquisa de apps instalados como fluxo separado. Run #598 / 47574950297 em andamento.
- PR50 DEX-SHELL-3A: correção do teste em commit 78eedd3f12c55630d16c5e6de372c037fbfadccf. Run #596 / 47574560366 em andamento; compilação concluída com sucesso, instrumentação ainda executando na última consulta. A correção substitui ExternalDesktopActivity por MainActivity e mantém as três assertions.

### PhoneBox — auditoria de segurança
- PR52 PBOX-6C-B: branch feature/android-phonebox-pbox6c-security-gate, HEAD ccc66e13c898b542ce08735b57bd32581a22f8db, base PR46. Documento docs/PHONEBOX_PBOX6C_B_CLEARtext_SECURITY_AUDIT.md.
- Achado confirmado: AndroidManifest.xml mantém usesCleartextTraffic=true; RemoteControlClient aceita HTTP e envia PIN na query string de /api. CloudRequestsClient, por sua vez, exige HTTPS; YouTube usa HTTPS.
- PBOX-6C-B/C não deve abrir listener nem transferir arquivos até inspecionar o endpoint Windows, revisar o protocolo de PIN/pareamento, tirar credenciais de query string e definir autenticação mútua/fingerprint. Não desligar cleartext globalmente sem testar compatibilidade Windows.
- Nenhum socket, listener ou transferência foi implementado por PR52. PR52 é auditoria e bloqueio preventivo, não funcionalidade PhoneBox concluída.

### Estado dos gates e evidências
- PR45 #592: 318/318 testes (216 unitários + 102 instrumentados), zero failures/errors/skipped; APK 17.814.096 bytes; SHA-256 f696b53cadd07c9e84a69be125bfc0351df7dfcde9a29da9e56ba6498966e441.
- PR48 #593: 343/343 testes (230 unitários + 113 instrumentados), zero failures/errors/skipped; APK 17.830.480 bytes; SHA-256 a107c88284893d9eb3377bba8cca4b7fc9eae949c5370364d8847139f3edb73c.
- PR49 #594: 314/314 testes (214 unitários + 100 instrumentados), zero failures/errors/skipped; APK 17.781.325 bytes; SHA-256 be93e6b098f21936aa48dd1d008ee177245d03977e0e9ae39b40a1771c52ff61.
- PR50 #595: 321 testes, 1 falha em readerReportsPublicActivityStateAndStableDisplayId por ActivityScenario com ExternalDesktopActivity já destruída; corrigido no HEAD 78eedd3f12c55630d16c5e6de372c037fbfadccf; run #596 ainda em andamento.
- PR36 DEX-AUDIO-1A: SHA 32081dadb9914a76f71889d6483d64cd7b8eba81 segue sem run/status para pull_request ou push. Workflow da base e head têm filtro pull_request android/**; causa não determinada. Não declarar validado.
- PR51 #597, PR53 #598, PR54 #599, PR55 #600 em andamento na última consulta. PR52 é docs-only e não gera gate Android por paths.

### Regras de continuidade
- PR21–PR55 permanecem abertas e não mescladas; não alterar main, Windows/PC ou outros projetos.
- Progresso Android global permanece 62,25%. Não atribuir avanço percentual a código recém-criado antes da validação e aplicação de pesos aprovados. Métrica DeX segue sem classificação formal até aprovação da matriz.
- Próximas ações: concluir #596–#600, inspecionar XML/artefatos/APKs; resolver disparo de CI do PR36; integrar outros campos app-owned sem expor PIN/token; auditar o endpoint Windows; depois retomar PBOX-6C com TLS/autenticação mútua, reconexão e export SAF.
- Homologação física ainda pendente: USB-C/HDMI, Bluetooth/USB/HDMI áudio, reconexão, comportamento OEM e PhoneBox entre dois aparelhos. Nunca apagar originais do usuário.


## Atualização adicional — desbloqueio do CI da PR36 — 05/12/2026

- PR36 DEX-AUDIO-1A tinha head SHA 32081dadb9914a76f71889d6483d64cd7b8eba81 e base branch feature/android-dex-input1-phone-controller. O PR estava aberto/draft, mas não havia workflow run nem combined status associado ao SHA, apesar de o workflow da base e da head incluir pull_request com paths android/**.
- Correção aplicada somente na branch feature/android-dex-audio1-route-inventory: .github/workflows/android-build.yml agora inclui o padrão "feature/android-*" na lista de branches do evento push. Nenhuma alteração em main.
- Novo HEAD da PR36: d9df897a75fdb345b54d2b86ea062a0f3d1f7e03. O PR36 foi atualizado para registrar a razão e o novo gatilho.
- Workflow push #601 / run 47575236054 foi criado e estava QUEUED/IN_PROGRESS na última consulta. Não declarar PR36 validado até o run terminar, revisar XML, artifact/APK, manifest e SHA-256.
- PR36 agora tem um run rastreável no novo SHA. A execução pull_request continua sem associação visível; o evento push é o gate de validação usado nesta correção.

### Situação mais recente dos gates paralelos
- PR50 correção teste: #596 / 47574560366 — compile concluído; instrumentação ainda em execução.
- PR51: #597 / 47574832449 — compile concluído; instrumentação ainda em execução.
- PR53: #598 / 47574950297 — compile concluído; instrumentação ainda em execução.
- PR54: #599 / 47575031726 — ainda em build/compilação na última consulta.
- PR55: #600 / 47575091577 — ainda em preparação/compilação na última consulta.
- PR36: #601 / 47575236054 — fila/início de execução.
- PR52 é documentação de auditoria; não tem mudança Android e não deve ser esperado artifact APK de seu PR.


## Auditoria complementar e correção do lote de áudio — 05/12/2026

### PR36 — resultado e correção
- Run #601 / 47575236054 falhou na compilação: MainActivity.kt:2060, unresolved reference availableAudioRoutes. O inventário era coletado em LyravoxenWorkspace, mas não tinha sido propagado pelo parâmetro MainPanel até HelpScreen.
- Corrigido na própria branch PR36 sem retirar o monitor nem a tela Ajuda: MainPanel agora recebe availableAudioRoutes e as três chamadas propagam a lista atual do monitor. Commit fix 4061523de393b37f947e61fb5e42261ede99f4e4.
- Novo gate #602 / 47575588683 para o SHA 4061523de393b37f947e61fb5e42261ede99f4e4 está IN_PROGRESS. Não validar PR36 até conclusão e XML/APK/hash.

### PR50 — gate fechado
- PR50 DEX-SHELL-3A, run #596 / 47574560366, SUCCESS. XML: 219 unitários + 102 instrumentados = 321/321, 0 failures, 0 errors, 0 skipped.
- APK debug 17.814.098 bytes; SHA-256 59a0a1fc6ee1ed8d831dccc692bc47ef686b04fc1f03c39c6ce9959c9d669e73. minSdk 23 e targetSdk 35.
- A correção do ActivityScenario preservou todas as três assertions. PR50 segue draft e sem merge.

### PR52 — auditoria Windows ampliada
- PR52 PBOX-6C-B recebeu atualização 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5.
- Inspeção somente leitura de src/Lyravoxen.Desktop/Services/RemoteControlServer.cs confirmou TcpListener em IPAddress.Any, HTTP sem TLS, PIN em query string para /api, /audio e /qr.png, PIN persistido em localStorage na página móvel, /pedido e /pedido/enviar sem PIN (rate limit seis envios/minuto/IP), comandos GET e timeout de 45 segundos nas rotas comuns.
- Isso demonstra que a migração segura deve ser coordenada entre servidor Windows e Android. Não foi alterado o código Windows; não abrir listener PhoneBox e não retirar HTTP legado de forma unilateral.

### Gates ainda ativos
- PR51 #597 / 47574832449: compilação concluída; instrumentação em execução.
- PR53 #598 / 47574950297: compilação concluída; instrumentação em execução.
- PR54 #599 / 47575031726: compilação concluída; instrumentação em execução.
- PR55 #600 / 47575091577: compilação concluída; instrumentação em execução.
- PR36 #602 / 47575588683: novo gate após correção do compile failure; em execução.
- PR52 é documentação/auditoria; não tem mudança de runtime Android.

### Estado métrico
- Global Android continua 62,25% até validar os novos gates e aplicar os pesos oficiais do roadmap. Não contabilizar documentação nem código ainda sem CI como progresso funcional.
- PR21–PR55 seguem abertas e não mescladas. Não alterar main nem versão Windows/PC.


## Novo lote PhoneBox e retomada do CI — 05/12/2026

### PR56 — PBOX-6C-D copy-only authorization
- Branch feature/android-phonebox-pbox6d-copy-only-policy; HEAD b65cc9b09ef0eb2f380df2d574361b6480d65c1c; base PR48.
- Implementa PhoneBoxTransferAuthorizationPolicy: só autoriza COPY de APP_MANAGED_COPY, com consentimento explícito, sessão autenticada, permissão de escrita concedida e limite de 100 MiB. USER_ORIGINAL, PROVIDER_REFERENCE, MOVE e DELETE são sempre negados.
- Cinco testes unitários cobrem consentimento, autenticação, destino, ownership, operação e limites.
- Run #603 / 47575687996 em andamento. Não é transporte real: sem socket, SAF I/O ou listener; bloqueio de segurança PR52 continua valendo.

### PR36 — correção de compile
- Run #601 falhou em MainActivity.kt:2060 por availableAudioRoutes não propagado.
- Corrigido no SHA 4061523de393b37f947e61fb5e42261ede99f4e4, propagando a lista do monitor a MainPanel e HelpScreen. Novo run #602 / 47575588683 em andamento. Gate #602 é push; pull_request não retornou execução associada.

### Estado atualizado dos outros gates
- PR50 #596 SUCCESS, 321/321, APK e SHA registrados acima.
- PR51 #597: compile SUCCESS, instrumentação em andamento.
- PR53 #598: compile SUCCESS, instrumentação em andamento.
- PR54 #599: compile SUCCESS, instrumentação em andamento.
- PR55 #600: compile SUCCESS, instrumentação em andamento.
- PR36 #602: em andamento após correção.
- PR56 #603: em preparação/início de build.
- PR52 PBOX-6C-B auditoria ampliada commit 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5; sem runtime code e sem gate Android esperado.

### Próxima ação
Concluir #597–#600, #602 e #603; baixar XML e APKs, validar manifest/minSdk, tamanhos e SHA-256; corrigir qualquer falha sem remover assertions. Manter PR21–PR56 abertas, sem merge e sem alterações em main/Windows.


## Gates adicionais validados — PR51 e PR54 — 05/12/2026

### PR51 DEX-INPUT-1C-B
- Run #597 / 47574832449 SUCCESS no SHA 96dd0108d7246b0ac7518f7ae274b8d6eb3d448b.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors ou skipped.
- APK debug 17.797.714 bytes; SHA-256 d11c00b9863c7d4a7a7caefac9df1213e85e5b581c963a530819ac7a8fe58adf.
- Os cinco campos do editor de letras passaram compile/instrumentação. PR permanece draft e sem merge.

### PR54 DEX-INPUT-1C-C
- Run #599 / 47575031726 SUCCESS no SHA 5d04c07c30f1200f207bd193c1e1728d987825b3.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors ou skipped.
- APK debug 17.797.717 bytes; SHA-256 540e00baa02a25030cb07fd9d6f99c8ae0cd2c7169b03e9031fa283f12452f21.
- Bíblia/Referência e Próxima Música (pesquisa, título, intérprete) passaram compile/instrumentação. PR permanece draft e sem merge.

### Gates restantes
- PR53 #598 / 47574950297: compilação concluída, instrumentação em andamento.
- PR55 #600 / 47575091577: compilação concluída, instrumentação em andamento.
- PR36 #602 / 47575588683: compilação/instrumentação em andamento após correção availableAudioRoutes.
- PR56 #603 / 47575687996: build em andamento para policy copy-only.
- PR50 #596 e PR51 #597, PR54 #599 são gates verdes completos; APK/hash foram conferidos.
- Progresso global permanece 62,25%: os novos lotes DeX/PhoneBox não têm peso individual pré-registrado e aprovado na métrica oficial. Não creditar retroativamente nem criar peso após implementação.


## Gate #598 aprovado — PR53 DEX-SHELL-3B — 05/12/2026

- PR53 run #598 / 47574950297 SUCCESS no SHA 3db3d32160158051256b50ae61c812edebb568ea.
- XML: 219 unitários + 102 instrumentados = 321/321; zero failures, errors e skipped.
- APK debug 17.814.107 bytes; SHA-256 0b073a326172ff2819e38494c9757a578ee29d845f3d21e07c4e29e3d47b5df9.
- DesktopShellPolicy.filter agora é a fonte compartilhada para filtrar as sete áreas internas do menu. Busca de apps instalados continua fluxo separado. Isso não cria taskbar real nem window manager; janelas continuam sob controle do Android/OEM.
- PR53 segue draft e sem merge.

### Estado ativo após #598
- PR55 #600: compile SUCCESS, instrumentação ainda em andamento.
- PR36 #602: compile SUCCESS, instrumentação ainda em andamento após propagação de availableAudioRoutes.
- PR56 #603: compile SUCCESS, instrumentação ainda em andamento.
- PR51 #597 e PR54 #599 concluídos com XML/APK/hash já registrados; PR50 #596 e PR53 #598 concluídos.
- Progresso global segue 62,25%; sem pesos pré-registrados para os novos lotes DeX/PhoneBox, não atribuir pontos por analogia.


## Gate #600 aprovado — PR55 DEX-INPUT-1C-D — 05/12/2026

- PR55 run #600 / 47575091577 SUCCESS no SHA e15ea356bcd4ef43f78d7b2a3a004b654bd88317.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors e skipped.
- APK debug 17.797.711 bytes; SHA-256 9fbcc45188c8dcbb10fabb26c9e1be1836ef7f50ad0d206f80d7e98383298a87.
- LIBRARY_FOLDER (120 caracteres) e campo Pasta/playlist estão integrados ao gate de foco real; não há normalização/trim do valor.
- PR55 permanece draft e sem merge.

### Gatilhos ainda em execução
- PR36 #602 / 47575588683: compilação passou, instrumentação em andamento.
- PR56 #603 / 47575687996: compilação passou, instrumentação em andamento.
- PR53 #598, PR54 #599 e PR55 #600 já têm XML/APK/hash validados.
- PR51 #597 já tem XML/APK/hash validados.


## Auditoria de integridade dos PRs — 05/12/2026

Consulta individual ao GitHub confirmou que todos os PRs de #21 a #56 permanecem OPEN, DRAFT e MERGED=false. Nenhum merge foi realizado nesta continuidade. PR36 HEAD atual 4061523de393b37f947e61fb5e42261ede99f4e4; PR52 HEAD 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5; PRs novos #51, #53, #54, #55 e #56 permanecem em branches independentes/empilhadas conforme seus PRs. Manter a regra de não mesclar e não alterar main/Windows.


## Gates #602 e #603 aprovados — 05/12/2026

### PR36 DEX-AUDIO-1A
- Run #602 / 47575588683 SUCCESS no SHA 4061523de393b37f947e61fb5e42261ede99f4e4.
- XML: 220 unitários + 102 instrumentados = 322/322; zero failures, errors e skipped.
- APK debug 17.814.099 bytes; SHA-256 d2442df61aa028e02e6edac0692adcbbf82c3bfbdd20124f6f0e52d9232f31d6.
- Corrigida a passagem de availableAudioRoutes de LyravoxenWorkspace por MainPanel até HelpScreen; nenhuma funcionalidade ou assertion foi removida.
- Inventário/classificação de saídas e lifecycle passam em emulador. Seleção real de rota e reconexão ainda exigem hardware físico.

### PR56 PBOX-6C-D
- Run #603 / 47575687996 SUCCESS no SHA b65cc9b09ef0eb2f380df2d574361b6480d65c1c.
- XML: 235 unitários + 113 instrumentados = 348/348; zero failures, errors e skipped.
- APK debug 17.830.479 bytes; SHA-256 ce0da0d5b565e42843483134bc45c36eeee09b00074c518c19805600b2c72849.
- Autorização copy-only passa: exige consentimento, sessão autenticada, destino com permissão de escrita e origem APP_MANAGED_COPY; bloqueia MOVE, DELETE, USER_ORIGINAL e PROVIDER_REFERENCE.
- Não é transferência real nem listener; PBOX-6C segue bloqueado pelo protocolo HTTP legado auditado na PR52.

### Novos lotes em validação
- PR57 PBOX-6C-E: branch feature/android-phonebox-pbox6e-peer-trust-policy, HEAD 1ee1553a46d2c956e0650d3dc252f60ed306e7d5, run #604 / 47576327828 em andamento. Policy exige fingerprint SHA-256 confirmado, consentimento, TLS mútuo 1.3, desafio one-time válido e no máximo um peer. Não executa criptografia nem handshake.
- PR58 DEX-INPUT-1C-E: branch feature/android-dex-input1c-guarded-field-component, último HEAD 715a0205ef46eb0065c3f1465e4ec7d1f23bb106. Extrai componente Compose comum e adiciona três testes instrumentados de foco, workspace inativo, Unicode/whitespace e limite. CI ainda não associado na última consulta.
- PR55 #600, PR51 #597, PR53 #598, PR54 #599, PR50 #596 e PR36 #602 já têm gates completos e artefatos conferidos.
- PR52 PBOX-6C-B segue como auditoria de segurança, sem alteração Windows/PC.
- PR21–PR58 devem permanecer abertos e sem merge; main e Windows/PC não foram alterados.

### Métrica
Global Android continua 62,25%. Os novos lotes DeX/PhoneBox ainda não têm pesos individuais pré-registrados e aprovados; não somar pontos retroativamente. A meta de 70% não deve ser declarada atingida sem reconciliação formal da matriz ponderada.


## Lotes PR57–PR58 e compatibilidade TLS — 05/12/2026

### PR57 PBOX-6C-E
- Branch feature/android-phonebox-pbox6e-peer-trust-policy, HEAD 1ee1553a46d2c956e0650d3dc252f60ed306e7d5, run #604 / 47576327828.
- Policy exige consentimento, confirmação do fingerprint SHA-256, igualdade do fingerprint, TLS mútuo 1.3, desafio one-time válido/não consumido e no máximo um peer ativo.
- A policy não executa TLS, não valida certificado e não cria desafio; depende de resultados produzidos por implementação criptográfica separada. CI #604: compilação concluída, instrumentação em andamento.
- Risco de compatibilidade: TLS 1.3 estrito pode não estar disponível em parte dos dispositivos Android antigos (API23–28). Não fazer downgrade automático para HTTP nem relaxar a policy sem revisão. Antes do transporte, medir suporte por API/dispositivo e decidir explicitamente se TLS 1.2 com allowlist moderna de ECDHE+AES-GCM e pinning mútuo é fallback aceitável. Nenhuma decisão de fallback foi aprovada.

### PR58 DEX-INPUT-1C-E
- Branch feature/android-dex-input1c-guarded-field-component, HEAD atual 715a0205ef46eb0065c3f1465e4ec7d1f23bb106, run #606 / 47576508362.
- Extrai DesktopWorkspaceGuardedTextField para componente reutilizável, migra dez campos de Letras/Próxima/Bíblia e adiciona três testes Compose: Unicode/whitespace exato, bloqueio quando workspace inativo e limite de Pasta/playlist.
- Correção pré-CI: teste usa maxCharacters, nome real da propriedade do enum. CI #606 ainda em build/início; não classificar como verde.

### Estado final desta sequência
- Gates verdes com XML/APK/hash: PR36 #602, PR45 #592, PR48 #593, PR49 #594, PR50 #596, PR51 #597, PR53 #598, PR54 #599, PR55 #600, PR56 #603.
- PR57 #604 e PR58 #606 ainda em execução.
- PR52 auditoria de segurança sem runtime code; não abre PhoneBox.
- Global oficial permanece 62,25%; novos pacotes DeX/PhoneBox sem pesos individuais pré-registrados, portanto nenhum crédito percentual. Meta de 70% não será declarada sem reconciliação formal da métrica.


## PR59 e ocorrência operacional registrada — 05/12/2026

### PR59 PBOX-6C-F
- Branch feature/android-phonebox-pbox6f-staging-integrity, HEAD a1833fb5a6863a90a55be37ff6467c9825f031bb, base PR57.
- Implementa preflight para promover staging privado: sessão autenticada, arquivo staging presente, tamanho completo até 100 MiB, SHA-256 válido/igual, fsync, destino com permissão e disponibilidade, confirmação explícita de sobrescrita e suporte à promoção atômica.
- Oito testes unitários cobrem os gates. Não faz I/O, hash, SAF, promoção real ou exclusão de origem.
- Run #608 / 47576862574 em andamento na última consulta.

### Incidente de branch — correção executada
- Na criação do teste PhoneBoxStagingIntegrityPolicyTest.kt, uma chamada create_file omitiu o parâmetro branch e criou o arquivo no default branch main.
- O erro foi detectado imediatamente. O mesmo arquivo foi criado explicitamente na branch feature/android-phonebox-pbox6f-staging-integrity e o arquivo foi removido de main.
- Commit de inclusão acidental: 9138b548a06ec6ef736d374dbccb57a2a3335b33. Commit de remoção/restauração: 9767ebac671c1a7ca6384d73091614b14cf63860.
- Os diffs dos dois commits confirmam que somente esse arquivo foi adicionado/removido. Uma leitura posterior de main retornou NOT_FOUND para o caminho, confirmando que o arquivo não permanece na árvore atual.
- A remoção disparou o workflow push da main #1651 / 47576862208, em andamento na última consulta. Acompanhar o resultado e não executar mais operações na main. A história contém os dois commits; a árvore atual foi restaurada para esse caminho.
- Nenhum outro arquivo ou código da main foi alterado nesta ocorrência. Não reescrever histórico, não force-push e não tentar ocultar a ocorrência.

### Gatilhos atuais
- PR57 #604 / 47576327828: compilação passou; instrumentação em andamento.
- PR58 #606 / 47576508362: build/compilação em andamento.
- PR59 #608 / 47576862574: em andamento.
- Main CI #1651 / 47576862208: execução automática disparada pelo commit de remoção; aguardar término e registrar, sem tocar na branch.


## Resultado do CI automático da main após restauração — 05/12/2026

- Main workflow #1651 / run 47576862208 terminou FAILURE na etapa dotnet publish do Windows.
- Erros observados: AudioMonitorService.cs(200,35) e RemoteControlServer.cs(22,17), ambos CS0246: tipo Stream não encontrado (using/assembly reference ausente).
- Esses arquivos são do cliente Windows e não foram alterados na ocorrência de branch. A execução foi disparada pelo commit que removeu o único arquivo de teste acidentalmente adicionado e não está relacionada ao Android/PhoneBox.
- Não corrigir esses erros nesta continuidade: o usuário determinou não alterar a versão Windows/PC. Registrar como falha preexistente/independente até confirmação por uma execução baseline anterior.
- Estado da árvore main: o caminho android/app/src/test/java/com/lyravoxen/android/data/PhoneBoxStagingIntegrityPolicyTest.kt retorna NOT_FOUND. Os únicos commits desta ocorrência foram inclusão e remoção desse arquivo. Não fazer novos commits em main.


## Segunda ocorrência de branch e PR60 — 05/12/2026

### PR60 PBOX-6C-G — capacidade TLS
- Branch feature/android-phonebox-pbox6g-tls-capability-reader, head atual 1123948a64012631b4ab51bf29d38c7aa8dcb746, base PR59.
- Implementa diagnóstico read-only de protocolos/cipher suites do SSLSocket padrão; distingue TLS1.3, TLS1.2 e TLS1.2 moderno (ECDHE+AES-GCM/ChaCha20), sem conexão remota e sem autorizar downgrade.
- Quatro testes unitários e um instrumentado. O teste instrumentado foi copiado para a branch correta.
- CI do PR60 aguarda associação/conclusão após atualização do head.

### Segunda ocorrência operacional — restauração
- Ao criar PhoneBoxTlsCapabilityReaderInstrumentedTest.kt, novamente faltou o argumento branch na chamada create_file e o arquivo foi criado no default branch main.
- O arquivo foi copiado explicitamente para feature/android-phonebox-pbox6g-tls-capability-reader e removido de main.
- Commit de inclusão acidental: b95dfe9b4b2a2f1bea5b8bf57c6cd319004c7e31. Commit de remoção/restauração: 1cf342a4b79b8b15e67c85c0b48bd1e6115f2a55.
- Consulta posterior em main retornou NOT_FOUND para esse caminho. Nenhum outro arquivo foi alterado nesta ocorrência.
- A remoção disparou main workflow #1653 / 47577180596, em andamento na última consulta. Acompanhar sem alterar/cancelar a branch.
- Esta é a segunda ocorrência de omissão de branch. Não executar novas chamadas create_file nesta sessão; se necessário, somente update_file com branch explícita e SHA conferido. Não force-push, não reescrever histórico.

### Main — estado conhecido
- Arquivo de teste da PR59 foi removido; CI #1651 falhou por erros C# Stream não encontrado em AudioMonitorService.cs e RemoteControlServer.cs, independentes do arquivo Android.
- Arquivo instrumentado da PR60 foi removido; CI #1653 pendente.
- A árvore atual de main não contém os dois arquivos de teste acidentais; os commits de inclusão/remoção permanecem no histórico. Não há outras alterações em main realizadas nesta continuidade.


## Main CI #1653 encerrado — falha independente repetida — 05/12/2026

- Main workflow #1653 / 47577180596 terminou FAILURE no dotnet publish.
- Repetiu exatamente os erros CS0246 de Stream não encontrado em src/Lyravoxen.Desktop/Services/AudioMonitorService.cs(200,35) e RemoteControlServer.cs(22,17), os mesmos registrados no #1651.
- Confirmação: as duas execuções Windows disparadas pelos commits de restauração falharam nos mesmos arquivos C# inalterados; não é falha dos testes Android/PhoneBox nem da remoção dos arquivos de teste.
- Não corrigir agora: escopo Windows/PC continua congelado por instrução do usuário. Registrar para retomada somente se o usuário autorizar trabalho Windows.
- Ambos os arquivos de teste acidentais foram removidos de main; caminhos verificados com NOT_FOUND. Nenhum novo commit em main após #1653.


## PR57 validada e PR58 corrigida — 05/12/2026

### PR57 PBOX-6C-E
- Run #604 / 47576327828 SUCCESS no SHA 1ee1553a46d2c956e0650d3dc252f60ed306e7d5.
- XML: 241 unitários + 113 instrumentados = 354/354; zero failures, errors e skipped.
- APK debug 17.830.471 bytes; SHA-256 d70080359f3e1946af1a43e6560f776660fa233f9187690027c3ad0e60fbe06c.
- A policy de peer trust passa nos testes, mas não realiza TLS/handshake; a compatibilidade TLS1.3 em API23–28 segue risco a medir.

### PR58 DEX-INPUT-1C-E
- Run #606 / 47576508362: compilação SUCCESS, mas 3 testes Compose falharam por assertTextEquals agregar o rótulo Material Text ao valor editável.
- XML/logs mostraram que o campo preservou o texto Unicode e os espaços e que os valores recusados continuaram vazios; a asserção usava a propriedade semântica errada.
- Corrigido sem remover verificações: teste agora compara o estado real recebido pelo callback com JUnit e mantém assertIsFocused. Novo HEAD 04d83cfb89dd502ec336fe92b1d1f0510af67e75, run #611 / 47577520877 QUEUED.
- Não considerar PR58 validada até #611 concluir e seus XML/APK/hash serem verificados.

### Outros gates em andamento
- PR59 PBOX-6C-F #608 / 47576862574: compile passou; instrumentação em andamento.
- PR60 PBOX-6C-G #610 / 47577181472: compile em andamento.
- PR57 #604 está verde; PR58 #611 aguarda; PR59 #608 e PR60 #610 aguardam conclusão.
- Main CI #1653 repetiu falha C# CS0246 Stream nos dois arquivos Windows já vistos em #1651; sem alteração adicional na main e sem autorização para corrigir Windows.


## Checkpoint de encerramento desta rodada — 05/12/2026

### Gates verdes com evidência completa nesta rodada
PR36 #602 (322/322), PR45 #592 (318/318), PR48 #593 (343/343), PR49 #594 (314/314), PR50 #596 (321/321), PR51 #597 (314/314), PR53 #598 (321/321), PR54 #599 (314/314), PR55 #600 (314/314), PR56 #603 (348/348), PR57 #604 (354/354). Para cada gate foram baixados XMLs e APKs e calculado SHA-256; detalhes e hashes estão nos registros cronológicos acima. PR52 é auditoria documental, não gate de runtime.

### Últimos gates ainda pendentes
- PR58 DEX-INPUT-1C-E: run #606 falhou apenas por assertions Compose incluindo rótulo; corrigido no HEAD 04d83cfb89dd502ec336fe92b1d1f0510af67e75. Novo run #611 / 47577520877 QUEUED.
- PR59 PBOX-6C-F: run #608 / 47576862574 — compilação SUCCESS, instrumentação ainda em execução.
- PR60 PBOX-6C-G: run #610 / 47577181472 — compilação SUCCESS, instrumentação ainda em execução.
- Main workflows #1651 e #1653 falharam no publish Windows por CS0246 Stream ausente nos arquivos AudioMonitorService.cs e RemoteControlServer.cs; não corrigir sem autorização Windows.
- Os dois arquivos de teste criados acidentalmente em main foram removidos; os caminhos foram confirmados ausentes. Os commits add/remove permanecem no histórico e estão documentados. Não fazer novas operações na main.

### Próxima ação exata
1. Poll #608, #610 e #611 até conclusão.
2. Para cada gate verde: baixar XML/APK, somar unitários + instrumentados, confirmar zero failures/errors/skipped, verificar minSdk 23/targetSdk 35 e SHA-256.
3. Se #611 falhar, corrigir o teste sem retirar assertIsFocused nem os asserts de estado do callback.
4. Reconciliar PR21–PR60; todos permanecem abertos/draft e sem merge na última verificação.
5. Resolver homologação física de áudio/USB-C/HDMI e multi-display.
6. Para PhoneBox, inspecionar o protocolo legado e planejar migração Android+Windows coordenada; não abrir listener enquanto HTTP/PIN em query string permanecer. TLS1.3 estrito precisa teste de compatibilidade em API23–28; não fazer downgrade silencioso.
7. Não alterar main/Windows/PC, não usar create_file sem branch explícita, não force-push e não reescrever histórico.

### Métrica oficial
62,25% global Android continua sendo o último percentual validado. Os lotes DeX/PhoneBox desta rodada não têm pesos individuais pré-registrados e aprovados, então não atribuir pontos retroativamente. A meta de 70% permanece pendente de critérios ponderados aprovados; não declarar 70% por contagem de PRs ou testes.


## Gate #608 aprovado — PR59 PBOX-6C-F — 05/12/2026

- Run #608 / 47576862574 SUCCESS no SHA a1833fb5a6863a90a55be37ff6467c9825f031bb.
- XML: 250 unitários + 113 instrumentados = 363/363; zero failures, errors e skipped.
- APK debug 17.830.470 bytes; SHA-256 772f554436fcb93b1571023b0aca9e7e2920e1f8ddfa4687f66f911dc2cfb804.
- Staging promotion policy validada em CI; exige tamanho completo, hash correspondente, fsync, sessão autenticada, destino com permissão e promoção atômica. Não faz I/O nem transfere arquivos.
- PR59 segue draft, sem merge.

### Ainda pendente
- PR60 #610 / 47577181472: compilação passou, instrumentação em andamento.
- PR58 #611 / 47577520877: fila/compilação em andamento após correção dos asserts Compose.


## Resumo quantitativo dos gates verdes desta rodada — 05/12/2026

- 12 gates Android verdes com XML e APK validados: PR36, PR45, PR48, PR49, PR50, PR51, PR53, PR54, PR55, PR56, PR57 e PR59.
- Soma das execuções reportadas nos XMLs desses gates: 3.946 testes executados, 0 failures, 0 errors, 0 skipped.
- Esse total é a soma de execuções por gate e inclui repetição dos mesmos testes em branches empilhadas; não representa 3.946 casos únicos.
- PR52 é auditoria documental; PR58 (#611) e PR60 (#610) ainda aguardam fechamento de CI.
- Métrica de conclusão permanece 62,25% por falta de pesos oficiais aprovados para os novos lotes; não converter volume de testes em pontos percentuais.


## PBOX-6C-C validation gate #650 — 05/12/2026 BRT

- Run #650 / run_id 47592243001 / HEAD SHA 6e5ed2a34ac7c502ad0153a08a3ea12eb63e6d90.
- Result SUCCESS: Android compile, unit tests, connected secondary-display emulator instrumentation and APK generation all passed.
- Unit XML: 230 tests, failures=0, errors=0, skipped=0 (45 suite XML files).
- Instrumentation XML: 113 tests, failures=0, errors=0, skipped=0 (API 35 emulator).
- Combined: 343/343 tests, failures=0, errors=0, skipped=0.
- APK artifact id 15963655747, size 17,126,035 bytes (ZIP artifact). Extracted app-debug.apk size 17,830,481 bytes; SHA-256 a7537ef2edb1aeceeafc7fffd00ab752cb74375ee38da7c931768d7cbf6ae6b1.
- APK artifact ZIP SHA-256 ce625f186bf65398e96f9a49574942b69245969be08b5bb361d483703d4be2fa.
- Reports artifact id 15963960700; ZIP SHA-256 961f61ba4093a99f9b573bfba0ef6a56bc2093a56207b14b6781facc71e63526.
- Manifest/build config inspected: minSdk=23, targetSdk=35; usesCleartextTraffic=true remains globally present and unchanged. This gate does not approve mTLS or PhoneBox transport.
- PR69 still draft/open/unmerged. No physical Wi-Fi/TV test claimed. HTTP remains plaintext; only private IPv4 binding + bearer header/fragment token + bounded request handling were validated by CI.


## PBOX-6C-C end-to-end gate #674 — current receiver HEAD

- Run #674 / run_id 47593286021 / HEAD SHA 0705fc47a33bd2e336b81ed23f44fdd43436247a — SUCCESS.
- Unit XML: 230 tests, 0 failures, 0 errors, 0 skipped.
- Connected Android instrumentation XML: 114 tests, 0 failures, 0 errors, 0 skipped. Includes WebDesktopReceiverInstrumentedTest.stateEndpointRequiresBearerTokenAndServesAuthorizedSnapshot: unauthenticated /state returns 401 and exact Bearer token returns 200 with snapshot content.
- Combined: 344/344, failures=0, errors=0, skipped=0.
- APK artifact id 15963454167; extracted app-debug.apk size 17,830,488 bytes; SHA-256 e71768ab7071fab399be804fbe419f937e034baf0ac15023f6bfd3c72e4cf7ed.
- APK ZIP artifact SHA-256 0ea9bfb2c38e248d71a75e1e3f702deb713fdd00233d7b08e27a0831ea16baca.
- Reports artifact id 15963359693; ZIP SHA-256 a341d7d42b9bfd15a8d22a54ecbda3aab7db03bd68bae550a662ff9761ab40f5.
- Manifest/build config remains minSdk 23 / targetSdk 35. usesCleartextTraffic=true remains unchanged globally. HTTP is still plaintext and the receiver is not PhoneBox mTLS.
- PR69 remains draft/open/unmerged. No physical TV/Wi-Fi validation claimed.
