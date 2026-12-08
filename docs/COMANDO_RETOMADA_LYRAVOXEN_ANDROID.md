

```text
RETOMAR LYRAVOXEN ANDROID — CI #432
Repo https://github.com/jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Não alterar main, não fazer merge e não tocar Windows/PC; minSdk23; sem root/Shizuku; sem APIs pagas.
CI #432 run 47519519150: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150. Código testado SHA 2c6628f3d063f0e53be1df7c36cc68a2d1cda82c. Compilação principal e task unitária SUCCESS; instrumentação em andamento na última consulta; APK pendente. Não fazer push até a CI encerrar.
#431: 165 unitários verdes; 63/65 instrumentados. Falha de fila corrigida no #432 rolando primeiro o cabeçalho da fila e depois o botão. Falha de desktop corrigida no teste para aceitar migração de sessão para outro display válido, mas exigir fechamento após remoção de todos os overlays.
Progresso oficial 58,25%; +4,50 p.p. reais já validados nesta conversa; faltam +0,50 para meta mínima de +5,00. P1-05 +1,50, P2-06 +1,00 e P2-05A +1,50 ainda 0,00 creditados até CI integral verde e APK. Não arredondar nem antecipar.
Depois de #432, baixar XMLs, conferir contagem e falhas, baixar APK se gerado, verificar SHA-256, atualizar todos os arquivos de memória/roadmap/build/paridade/testes e deixar novo comando. Se falhar, corrigir causa real e repetir CI.
Preservar requisitos do docs/ANDROID_USER_REQUIREMENTS_MASTER.md: APK Android leve, DeX-like independente, multi-display, USB-C/HDMI/VGA/USB/Ethernet quando suportado, áudio Media3, letras e metadados manuais, fila local, pedidos/ACK, offline e backup SAF. Device Guardian e Freeze Guardian aprovados.
```


## Atualização de execução — CI #432 — 05/12/2026

- Código submetido: `2c6628f3d063f0e53be1df7c36cc68a2d1cda82c`.
- A tarefa `1 - Compile Android layout and Kotlin sources` terminou SUCCESS. Ela executa `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`; portanto compilação principal e tarefa unitária passaram. Contagem exata de unitários aguarda o relatório final.
- A etapa `1b - Run Android instrumentation tests on a secondary-display emulator` está em andamento na última consulta. APK e upload ainda pendentes.
- Não iniciar novo push de código enquanto #432 estiver em execução; isso cancela o run pela regra de concorrência. Atualizações documentais não alteram os paths do workflow.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150.
# Comando de retomada — 05/12/2026 — após CI #431

```text
CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO REAL DO GITHUB — NÃO RECOMECE.
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation. Não alterar main, não fazer merge, não tocar no Windows/PC.
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md, docs/ANDROID_USER_REQUIREMENTS_MASTER.md e o último arquivo docs/ANDROID_CONTINUITY_2026-12-05_CI-431.md. Confira HEAD real e Actions antes de qualquer alteração.
CI #431 run 47518560988 terminou FAILURE: 165 unitários verdes, 63/65 instrumentados, 2 falhas, APK skipped. Artifact de relatório 15931624564, SHA256 a5f958b38d9aee461b0d028a5fa600124613556530e98f57c91fc9616956d795.
Falha fila: botão prepared-next-move-down-0 não estava visível porque o cabeçalho/cartão externo ainda estava fora da área rolada. Commit 2c6628f... agora rola o cabeçalho da fila e depois o botão, preservando assertIsDisplayed/assertIsEnabled/performClick/assert Pair(0,1).
Falha desktop: teste esperava activeDisplayId null após remoção do display 2, mas controlador migrou para display 3 válido com frameMonitoring=true. Commit 2c6628f... aceita sessão encerrada ou migrada para outro display válido; ainda exige fechar depois de remover todas as telas simuladas.
CI #432 run 47519519150: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150. SHA de código 2c6628f3d063f0e53be1df7c36cc68a2d1cda82c. Não faça push enquanto #432 estiver rodando.
P1-05 fila e P2-06 pastas seguem sem crédito até CI integral verde + APK. P2-05A backup JSON v1 tem codec e cinco unit tests verdes; faltam merge atômico AndroidLibraryStore, SAF CreateDocument/OpenDocument, I/O Dispatchers.IO, UI/avisos, testes instrumentados e APK.
Progresso oficial 58,25%; +4,50 p.p. reais já creditados nesta conversa; faltam +0,50 para o mínimo obrigatório +5,00. Não contar #431, commits, testes parciais ou planejamento como avanço aceito.
Restrições: APK Android leve, Kotlin/Compose, JDK17, minSdk23, sem root/Shizuku, sem APIs pagas, não tocar Windows. Preservar DeX-like independente, multi-display, áudio Media3, pedidos/ACKs, offline, letras, fila e metadados manuais. Device Guardian e Freeze Guardian aprovados. Manter todos os requisitos no docs/ANDROID_USER_REQUIREMENTS_MASTER.md.
Continue: conclua #432, baixe XMLs/APK/hash, corrija falhas reais, avance backup SAF em commits pequenos com CI, atualize memória/roadmap/métrica/build/paridade/testes e deixe novo comando para a próxima conversa. Nunca diga que salvou sem commit.
```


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
# Comando completo de retomada — 05/12/2026

```text
CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO REAL DO GITHUB — NÃO RECOMECE.
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation. Não alterar main, não fazer merge, não tocar no Windows/PC.
Leia primeiro RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Confira o HEAD real e as Actions atuais.
CI #431: https://github.com/jabesguitar/Lyravoxen/actions/runs/47518560988 (run 47518560988; código SHA c995b34a4294296c733aac605b351c61e8d80ed8). Compilação principal e compilação AndroidTest passaram; instrumentação estava em andamento. Não faça push enquanto a CI estiver rodando para não cancelar.
#430: 165 unitários, 0 falhas/erros/ignorados; 5 testes do LibraryBackupCodec passaram. AndroidTest não executou por import ausente assertIsDisplayed; correção enviada em c995b34. #423/#426 tiveram 64/65 instrumentados por callback move null. #427/#428/#429 canceladas e não contam.
Teste da fila usa tags semânticas, botão prepared-next-move-down-0, performScrollTo, assertIsDisplayed, assertIsEnabled, performClick e assertion Pair(0,1). Não remover/relaxar assertion.
P2-06 pastas implementado, mas sem crédito até CI integral + APK. P1-05 fila também pendente.
P2-05A: codec JSON v1 e 5 unit tests verdes; falta AndroidLibraryStore.mergeImported atômico, SAF CreateDocument/OpenDocument, I/O Dispatchers.IO, UI/status/avisos, testes instrumentados de merge/export/import, CI integral + APK. Áudio apenas por referência URI; sem bytes/credenciais.
Progresso global oficial 58,25%; +4,50 p.p. reais já creditados nesta conversa por P1-03/P1-04. Mínimo exigido +5,00 p.p. reais; faltam +0,50. P1-05 +1,50, P2-06 +1,00 e P2-05A +1,50 permanecem 0,00 até validação completa. Não arredondar nem antecipar.
Restrições: APK Android, Kotlin/Compose, JDK17, minSdk23, leve, sem root/Shizuku, sem APIs pagas, não tocar no Windows. Preservar DeX-like independente, multi-display, USB-C/HDMI/VGA/USB/Ethernet quando suportado, uso do telefone com tela externa, áudio Media3/MediaSession, pedidos/ACK, offline, letras, fila e metadados manuais. Device Guardian e Freeze Guardian aprovados.
Continue ao máximo: conclua #431, obtenha XMLs e APK/hash; corrija falhas reais; implemente a integração SAF/merge em lotes pequenos com CI; atualize memória, roadmap, métrica, build index, paridade, plano de testes e histórico no GitHub. Registre tudo e termine com novo comando para o próximo chat. Nunca diga que salvou sem commit confirmado.
```


---
## CHECKPOINT DE CONTINUIDADE — 05/12/2026 — CI #431

### Repositório e regras imutáveis
- Repositório: `jabesguitar/Lyravoxen`; branch exclusiva `feature/android-foundation`. Não alterar `main`, não fazer merge e não tocar no app/workflows Windows/PC.
- Projeto desta trilha: APK Android, Kotlin + Jetpack Compose/Material3, JDK 17, Android SDK, Gradle, minSdk 23. Não elevar minSdk. Sem root, sem Shizuku, sem APIs/serviços pagos.
- O usuário exige continuidade a partir do GitHub: ler os arquivos de retomada/memória/comando/roadmap/métrica/build/paridade/testes antes de alterar código; não recomeçar do zero; registrar ideias, decisões, commits, testes, erros e pendências; terminar cada conversa com comando completo para a próxima.
- Meta solicitada: pelo menos +5,00 pontos percentuais **reais** por conversa. Só contar funcionalidade implementada, commit/push, testes e build aprovados e artefato verificável. Não contar planos, código não validado, CI cancelada ou APK não gerado. Não arredondar nem antecipar.

### Estado real dos builds
- Último gate integral verde ainda é #421, run `47478873731`, SHA `ec7835c216433cc6a02adbf626e49a4c2b400ffb`: 158 testes unitários + 64 instrumentados = 222/222; APK artifact `15915189174`, SHA-256 `736bd84e4166742aeaa065fa539927df4ccfa63282ecbc17e69493dde5183b03`.
- #422 run `47479689626`: instrumentação não compilou por chamadas Compose inexistentes `onLast()/onFirst()`.
- #423 run `47480130146`: 160 unitários passaram; 64/65 instrumentados; o callback de mover a fila local permaneceu null.
- #424 run `47480952526`: compilação dos testes falhou por import ausente de `testTag`.
- #425 run `47481214636`: compilação passou; 64/65 instrumentados; callback de mover ainda null.
- #426 run `47481407035`: 160 unitários e compilação passaram; 64/65 instrumentados; mesma falha de mover; APK não gerado.
- #427 run `47482180415`, #428 `47482254752` e #429 `47482370665`: canceladas por commits concorrentes na mesma branch; não são validação.
- #430 run `47482400951`, SHA `522e9ed578b426f364b181ded3b8f87f84b21d1b`: relatório de testes baixado e inspecionado. 31 suítes, **165 unitários, 0 falhas, 0 erros, 0 ignorados**. Os cinco testes do `LibraryBackupCodecTest` passaram. O passo de testes instrumentados nem chegou a executar: `compileDebugAndroidTestKotlin` falhou por import ausente `assertIsDisplayed`. O APK foi skipped. Corrige-se aqui qualquer resumo anterior que tenha descrito #430 como uma falha de callback em runtime.
- Correção commit `c995b34a4294296c733aac605b351c61e8d80ed8`: adiciona `import androidx.compose.ui.test.assertIsDisplayed` sem remover assertions.
- **CI #431** run `47518560988`, SHA de código `c995b34a4294296c733aac605b351c61e8d80ed8`: compilação principal e compilação dos testes instrumentados concluídas com sucesso; etapa `1b - Run Android instrumentation tests on a secondary-display emulator` estava em execução na última consulta. APK ainda pendente. Acompanhar: https://github.com/jabesguitar/Lyravoxen/actions/runs/47518560988.
- HEAD atual da branch pode incluir commits somente de documentação após o SHA de código acima; sempre consultar o ref real antes de fazer commit. A atualização deste checkpoint é apenas em Markdown e não altera o código submetido à #431.

### Fila local e pastas de biblioteca
- Implementado na UI da aba Próxima: título e intérprete manuais, enfileirar localmente, carregar em Letras, mover, remover; não depender dos comandos Windows para a fila local. Teste instrumentado `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands` deve provar os callbacks.
- Controles têm tags semânticas `prepared-next-enqueue`, `prepared-next-move-up-$index`, `prepared-next-move-down-$index`, `prepared-next-load-$index`, `prepared-next-remove-$index`.
- O teste foi ajustado para clicar `prepared-next-move-down-0` (primeira linha, ação habilitada), com `performScrollTo()`, `assertIsDisplayed()`, `assertIsEnabled()`, `performClick()` e assertion `Pair(0,1)` preservada. #431 é a primeira execução que poderá validar essa versão completa; não declarar fila aprovada antes do XML instrumentado.
- Pastas/playlists: campo Pasta/playlist, persistência em `SavedSong.folder`, filtros Todas/Sem pasta/pasta selecionada e compatibilidade de registros antigos sem campo. Testes de política e round-trip instrumentado passaram em execução anterior, mas P2-06 só recebe crédito após gate integral verde + APK.

### P2-05A — backup/restauração (parcial, sem crédito)
- Implementado `LibraryBackupCodec.kt` + `LibraryBackupCodecTest.kt`; schema `lyravoxen-library-backup`, versão 1, política `uri-references-only`. Preserva ID, título, intérprete, autor, URL, letra, updatedAt, referências de áudio, cues, antecipação e pasta.
- Decode valida o documento inteiro antes de retornar registros: schema/versão/política, IDs, duplicatas, cues, antecipação e timestamps. Merge por ID mantém registro local em empate/mais recente e substitui somente se importado for mais novo. 5 testes unitários passaram em #430.
- Não inclui bytes de áudio nem credenciais/PIN/tokens. Referências URI podem exigir nova seleção/permissão no aparelho de destino.
- Pendente: método atômico `AndroidLibraryStore.mergeImported()` sob Mutex/Dispatchers.IO; SAF real com `CreateDocument("application/json")` e `OpenDocument()`; leitura/escrita em IO; UI de exportar/importar com estado e aviso de áudio por referência; testes instrumentados de merge e controles/UI SAF; CI integral + APK/hash.

### Progresso oficial e crédito
- Progresso global aceito: **58,25%**.
- Nesta conversa já havia +4,50 p.p. validados por P1-03 e P1-04 em #421. Faltam +0,50 p.p. para o mínimo solicitado de +5,00 p.p. reais.
- P1-05 fila local: +1,50 p.p. potencial, 0,00 creditado até instrumentação + APK.
- P2-06 pastas: +1,00 p.p. potencial, 0,00 creditado até gate integral + APK.
- P2-05A backup/restauração: +1,50 p.p. potencial, 0,00 creditado até integração SAF, testes e APK.
- Se #431 passar integralmente, reavaliar P1-05/P2-06 com base nos testes efetivamente incluídos; não creditar P2-05A só porque o codec unitário passou.

### Próximas ações obrigatórias
1. Acompanhar #431 até estado final; obter XMLs, contar unitários/instrumentados, identificar cada falha e verificar se APK foi gerado. Não fazer push de código enquanto o run estiver em curso, para não cancelá-lo.
2. Se #431 falhar na fila, ler stacktrace/XML; corrigir a causa real mantendo assertions de enqueue/load/move/remove. Não relaxar teste nem marcar funcionalidade pronta.
3. Se #431 passar, baixar artifact APK, calcular/verificar SHA-256 e registrar o artifact ID; só então creditar os pacotes efetivamente cobertos.
4. Prosseguir P2-05A: integração atômica no store, SAF export/import, feedback claro, merge seguro e instrumentação. Cada lote com CI própria.
5. Atualizar todos os arquivos de continuidade e criar novo registro cronológico após cada gate importante.

### Ideias e requisitos do usuário a preservar
- APK Android gratuito, leve e adaptável a aparelhos antigos e modernos; exemplos de referência: Moto G7 Play, Moto G9 Play, Moto G32, Xiaomi Redmi Note 13 e Samsung antigo. Não afirmar compatibilidade física sem teste real.
- Modo desktop DeX-like independente do Samsung DeX, Windows, Holyrics e Rollerix; saída externa por USB-C/HDMI/VGA/USB/Ethernet conforme hardware/Android suportar; celular deve continuar utilizável e áudio/sessão continuar quando suportado. Usar Android Presentation/multi-display e arquitetura própria; documentar limitações por aparelho/adaptador.
- Preservar áudio Media3/MediaSession, fila, letras, pedidos, ACKs, offline library e sessão externa; Device Guardian e Freeze Guardian foram aprovados pelo usuário para evitar travamentos e proteger áudio/tela externa.
- Letras: sincronização com áudio/vídeo, antecipação configurável, blocos/estrofes, preview, marcação manual e futura automação local; preservar exatamente título/autor/intérprete informados e nunca substituir metadados pelo título do YouTube.
- Fila Próxima: link YouTube, pesquisa/preview interno, histórico/playlist, pastas de músicas, enfileirar/carregar/mover/remover offline sem PC. Usuário mencionou busca em múltiplas abas e limite diário de links; validar viabilidade/licença/termos antes de prometer.
- Offline: pedidos podem ser salvos localmente com validade configurável 7/14/30 dias e limpeza automática; botão para salvar pedido offline; importar MP3/WAV local quando URL não for áudio direto; se houver internet, tocar online; sem internet, usar cópia local. Não afirmar que URLs de streaming/YouTube viram arquivos offline.
- Usuário deseja ausência de anúncios e browser mais limpo; não prometer bloqueio de anúncios do player oficial do YouTube nem burlar restrições da plataforma. Player incorporado oficial não baixa nem extrai áudio.
- Biblioteca: backup JSON exportável/importável, sem credenciais, áudio apenas por referência URI; merge seguro sem apagar biblioteca existente.
- UI premium/moderna, cantos arredondados, botões neon discretos, tema claro/escuro, fontes legíveis, navegação responsiva; modo externo e telefone devem funcionar em conjunto.
- Priorizar APIs e processamento local/gratuito; sem serviço pago ou API paga.

### Comando para a próxima conversa
```text
CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO REAL DO GITHUB — NÃO RECOMECE.
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/android-foundation. Não alterar main, não fazer merge, não tocar no app/workflows Windows/PC.
Antes de qualquer alteração, leia: RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Confira HEAD real e Actions atuais.
CI #431: https://github.com/jabesguitar/Lyravoxen/actions/runs/47518560988 — run 47518560988, SHA c995b34a4294296c733aac605b351c61e8d80ed8. A compilação principal e a compilação AndroidTest passaram; na última consulta o emulador ainda executava os testes instrumentados. Não fazer push de código até o run terminar, para não cancelar.
#430: 165/165 unitários, 0 falhas/erros/ignorados; cinco LibraryBackupCodecTest passaram. Falhou antes de instrumentação por import ausente assertIsDisplayed; corrigido no commit c995b34. #423/#426 tiveram 64/65 instrumentados, callback de mover da fila null. #428/#429 canceladas; não contam.
A fila local foi ajustada para clicar prepared-next-move-down-0 com scrollTo, assertIsDisplayed, assertIsEnabled e performClick; manter assertion Pair(0,1), não relaxar. #431 deve validar.
P2-06 pastas: campo Pasta/playlist, SavedSong.folder, filtros Todas/Sem pasta/pasta e legado. Crédito pendente até CI integral + APK.
P2-05A: codec JSON v1 implementado e 5 testes unitários verdes; falta AndroidLibraryStore.mergeImported atômico, SAF CreateDocument/OpenDocument, I/O Dispatchers.IO, UI/avisos, testes instrumentados de import/export/merge, CI integral + APK. Áudio só por referência URI; sem bytes, PIN, token ou credenciais.
Progresso global oficial 58,25%; +4,50 p.p. reais nesta conversa já validados em P1-03/P1-04. Mínimo exigido +5,00 p.p. reais; faltam +0,50. P1-05 +1,50, P2-06 +1,00 e P2-05A +1,50 continuam 0,00 creditados até os gates integrais e APK. Não arredondar, não contar planejamento/commit isolado/CI cancelada.
Restrições: minSdk 23; sem root/Shizuku; sem APIs/serviços pagos; APK Android leve; não alterar Windows. Preservar DeX-like independente, multi-display, USB-C/HDMI/VGA/USB/Ethernet conforme hardware, áudio Media3, pedidos/ACK, offline, letras, fila e metadados manuais. Device Guardian e Freeze Guardian aprovados.
Continue até o máximo possível: conclua #431, baixe XMLs/APK/hash, corrija falhas reais, avance P2-05A com commits pequenos e CI, registre tudo no GitHub. Atualize os arquivos de memória, roadmap, build, paridade, testes e comando de retomada. Ao final deixe novo comando completo para a conversa seguinte. Nunca diga que salvou se não fez commit.
```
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

# RETOMADA MAIS RECENTE — 04/12/2026

Antes de implementar:
1. Leia integralmente `RETOMADA_ATUAL.md`, início e final de `MEMORIA_CONTINUA.md`, `docs/ANDROID_BUILD_INDEX.md`, roadmap, paridade, functional test plan, Desktop product vision, migration, arquitetura externa e checkpoint mais recente.
2. Confirme HEAD remoto da branch `feature/android-foundation`, último commit de código e Actions recentes; separar docs-only de código.
3. Confirme #321 run `47262593493`: SUCCESS, 78 unit + 25 instrumented = 103/103; APK SHA-256 `a9ad4ed3079f8c337531a82542adc01d39d6934a24dc9d9f2b97aba0732056a1`.
4. Consulte #325 run `47265793373`, SHA `5beb17368b9f4b8303081eaa2b519331dd750f69`, última consulta in_progress. Fechar essa CI antes de novo lote; coletar logs/XML/test counts/APK/hash.
5. Não confiar nos históricos de status se estiverem desatualizados; verificar Actions e HEAD no GitHub.

## Estado
- Branch `feature/android-foundation`; não tocar `main`, Windows, merge ou serviços pagos.
- minSdk23, JDK17, Compose/Material3, DataStore1.2.1, Media3 1.11.1, uma única LocalAudioService/MediaSession/ExoPlayer.
- #321 validou app drawer/catalog/policy; não homologou launch de todo app third-party nem hardware.
- DesktopPerformanceProfile LITE/BALANCED/PREMIUM foi criado em um APK, mas não conectado à UI. CI #325 pendente.
- ExternalDesktopSessionStore pode receber snapshot completo obsoleto; DesktopRepository/DesktopUiState com reducers/patches por domínio é prioridade.
- DesktopWorkspace externo simplificado; MainPanel e Bible/Requests/Offline/Next/remote ainda não migrados integralmente.
- Dock/Start/favoritos/relógio/status/busca/acessibilidade parciais ou pendentes.
- Preview browser: `docs/ANDROID_PREVIEW_GUIDE.md`; upload manual do artifact em Appetize; nenhuma sessão automática.

## Ordem de trabalho
A. Fechar #325; se falhar, fetch job logs e XML, corrigir causa sem remover testes.
B. Rever tier com `ActivityManager.MemoryInfo.totalMem` + `isLowRamDevice` + `memoryClass`; policy pura com testes de limites. Não usar largeMemoryClass isoladamente como proxy da RAM física.
C. Integrar perfil à UI: efeitos Lite reduzidos, lazy icons/cache limitado e orçamento maior Premium; não esconder apps; separar performance tier de display/video capabilities.
D. DesktopRepository/DesktopUiState, reducers/patches para cada domínio; impedir snapshots obsoletos; nenhum Activity/Context visual/lambda Compose no singleton.
E. Migrar MainPanel/fluxos por domínio: Letras/player, Bíblia, Pedidos/ACK, Offline HTTPS/MIME/SHA/TTL 7/14/30, Próxima e remoto. Operações IO, estado Busy/Error e consumidor estável independente de MainActivity.
F. Dock/Start, favoritos persistentes DataStore, clock/status, busca, acessibilidade TalkBack, teclado/mouse e layout responsivo.
G. Testar app third-party launch/return, package removed, host STOPPED, MediaController único, hot-plug e API fallback; CI completa após commit vertical único.
H. Revisar matriz de modelos/SKUs e receiver Wi-Fi para apresentação sem HDMI; nenhum DP Alt Mode pode ser presumido.
I. Atualizar todos os registros e checkpoint após cada marco.

## Preview no navegador
Appetize: https://appetize.io/upload. Enviar app-debug.apk do artifact GitHub Actions. Firebase Android Device Streaming é alternativa via Android Studio e sujeito a cotas. Não adicionar credenciais/API paga ao repo sem autorização.

## Progresso
Global último reconciliado 42% concluído / 58% restante. Últimas fases anotadas: P0 57%, P1 45%, P2 23%, P3 0%, pendentes de recálculo com escopo desktop atualizado. Sem homologação física; não declarar 65%.

Restrições imutáveis: não alterar main/Windows nem merge; não remover testes; não serviço pago; sem root/Shizuku obrigatório; sem janela falsa; minSdk23; uma LocalAudioService/MediaSession/ExoPlayer; um APK com perfil runtime.

# Comando oficial de retomada e aceleração — Lyravoxen Android + Lyravoxen Desktop

**Copie integralmente o bloco abaixo para iniciar a próxima conversa.** Ele substitui os comandos antigos e consolida o estado técnico, as regras de qualidade, a pesquisa DeX/Desktop e a estratégia de aceleração em lotes.

---

Continue o projeto **Lyravoxen Android e Lyravoxen Desktop** no repositório https://github.com/jabesguitar/Lyravoxen, branch `feature/android-foundation`.

Atue com o máximo da sua capacidade de engenharia, análise, pesquisa e execução. O prazo é curto: precisamos avançar com velocidade, mas sem sacrificar qualidade, segurança, compatibilidade, testes ou estabilidade. Não fique apenas sugerindo: leia o estado real, pesquise, implemente, compile, teste, corrija, execute a CI completa, registre e prossiga. Trabalhe em lotes verticais de alto valor, evitando tarefas pequenas isoladas quando puder entregar um fluxo completo e testável.

## 1. Regras inegociáveis

1. Antes de alterar código, confirme o HEAD atual da branch e leia os documentos indicados na seção 2.
2. Trabalhe exclusivamente em `feature/android-foundation`. Não alterar `main`, não fazer merge e não misturar o projeto Windows.
3. Não adicionar API paga, telemetria externa, SDK proprietário, serviço pago ou custo sem autorização explícita.
4. Não reduzir testes, remover asserts, ignorar falhas ou declarar sucesso sem evidência da CI.
5. Preserve minSdk 23, aparelhos modestos/antigos e a meta de APK leve. Evite dependências grandes e recursos pesados.
6. Áudio deve continuar com uma única `LocalAudioService` / MediaSession / ExoPlayer. Activities usam MediaController; nunca criar outro player.
7. Não armazenar Activity, View, Context visual, callback Compose ou referência de janela em singleton/process repository.
8. Operações de rede, arquivos e inventário de apps fora da Main Thread; usar lifecycle-aware collection e cancelamento correto.
9. Distinguir claramente: implementado, compilado, unitariamente testado, instrumentado, hardware homologado e apenas proposto.
10. Ideias propostas pelo assistente não são decisões aprovadas até confirmação do usuário; a autorização condicional para o shell desktop vale para implementações pequenas, seguras e sem atrasar o núcleo.
11. Depois de cada lote de código, aguarde a CI integral antes de enviar outro lote. Documentação pode ser atualizada enquanto a CI roda, mas não empilhe mudanças de código que cancelem builds.
12. Use GitHub Actions como fonte de verdade. Registre run ID, número, SHA, contagem de testes, falhas/ignorados, APK e SHA-256 dos artefatos.
13. Use ferramentas GitHub para ler e gravar o repositório. Não diga que atualizou arquivo sem commit confirmado.
14. Ao fim de cada etapa importante, atualize os arquivos de continuidade, roadmap, build index, plano de testes e relatório de pesquisa.
15. Mostre percentuais e gráficos de progresso. Não invente métricas. Último percentual global reconciliado: 42%; a meta urgente é superar 65% com critérios reais, mas só depois de recalcular os itens ponderados.
16. Use o máximo útil da conversa. Antes do limite, gere checkpoint cronológico, estado compacto, próximos passos e este comando atualizado.

## 2. Documentos que devem ser lidos no início

- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`
- `docs/ANDROID_ACCELERATED_DELIVERY.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
- `docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md`
- `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`

O relatório Desktop Product Vision contém a matriz de capacidade, a decisão arquitetural, as fontes oficiais, os repositórios open source, licenças, desenho premium, limites de hardware e plano de lotes. Ele é a referência atual para o projeto DeX/Desktop.

## 3. Estado técnico confirmado

### Últimas builds aprovadas
- #316: 71 unitários + 24 instrumentados = 95/95.
- #317: 74 unitários + 24 instrumentados = 98/98.
- #318: 78 unitários + 24 instrumentados = 102/102.
- #319: 79 unitários + 25 instrumentados = 104/104.
- Última build verde antes do lote de app drawer: #319, run `47260568004`, SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`.
- APK #319 extraído SHA-256: `dedd4d277b73ce33885ba86f210554f52e1073e0dfcd3e4ecc1bc518cb35ee91`.
- Artefatos #319 expiram em 18/12/2026.

### Último lote enviado
- #320 / run `47262193465` / SHA `1883ffbcceabaabbefa7858c6fbefbcf29eeeb3e`: falhou na compilação por política de launch duplicada; corrigido em #321.
- Commit de código #321: `944998786c89668adc3f099ef5b26072743ebf4c`.
- Run #321: `47262593493`, compile Kotlin/Compose e setup de emulador SUCCESS; instrumentação de display secundário IN_PROGRESS; APK ainda pendente.
- Alterações #320:
  - `InstalledAppCatalog` consulta apps com ACTION_MAIN/CATEGORY_LAUNCHER.
  - `DesktopWorkspace` ganhou busca/grade de aplicativos e botão Todos os apps.
  - `ExternalDisplayAppLauncher` tenta abrir Activity de outro app no display externo com `ActivityOptions.setLaunchDisplayId`.
  - Policy de lançamento exige API 26+, `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e, em API 29+, aprovação de `isActivityStartAllowedOnDisplay`.
  - Quatro testes unitários cobrem API 25, ausência de feature, API 26–28 e bloqueio/aprovação API 29+.
  - Manifest #321 inclui `<queries>` MAIN/LAUNCHER específico, sem `QUERY_ALL_PACKAGES`.
  - Catálogo e ícones são carregados sob demanda; app drawer fica oculto na Presentation fallback.
- O lote #320/#321 é uma primeira fundação de app drawer/launch; não equivale a um desktop OS completo e não garante janelas livres em hardware sem suporte nativo.

## 4. Prioridade imediata — prazo até amanhã

1. Consultar build #321 (run 47262593493) e corrigir erros exatos, se houver.
2. Confirmar compilação, unit tests e instrumentação do app drawer e do display secundário.
3. Completar teste instrumentado do catálogo de apps e do fluxo de launch em display secundário, com fallback quando o sistema bloquear.
4. Não permitir que uma Activity removida/desinstalada entre o scan e o clique cause crash.
5. Validar lifecycle: abrir app de terceiros, voltar ao desktop, preservar estado e áudio em reprodução.
6. Adicionar mensagens explícitas quando o aparelho não oferece Activity em display secundário; não fingir suporte a janelas.
7. Fazer o acabamento premium do shell: dock, Início, busca, favoritos, relógio/estado, foco de teclado/mouse, responsividade e modo econômico.
8. Executar CI completa depois de cada lote e registrar evidências.
9. Atualizar progresso por checklist ponderado. Não declarar 65% até que as tarefas reais sejam concluídas.
10. Separar testes de emulador de homologação física. A versão candidata não está homologada até testar aparelhos/monitores reais.

## 5. Direção técnica do projeto Lyravoxen Desktop / DeX

**Não criar WindowManager paralelo nem janelas falsas para aplicativos de terceiros.** Android WindowManager deve controlar tasks, janelas reais, foco, input, minimize/maximize e lifecycle. Nosso projeto implementa o shell, launcher, dock, workspaces e integração. Priorizar API pública e recursos nativos.

### Backends por capacidade
- Android 16 QPR3+ em aparelho/OEM compatível: usar o desktop windowing nativo do sistema; sistema gerencia as janelas e taskbar.
- API 26+ com `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e display público permitido: tentar launch no display com `ActivityOptions.setLaunchDisplayId`; não prometer freeform se o sistema não oferecer.
- API 23–25 ou sem feature: `Presentation` fallback para o conteúdo Lyravoxen; apps de terceiros podem ficar restritos à tela principal.
- Sem saída de vídeo: avaliar receiver Wi-Fi opcional; DisplayLink permanece proprietário/fechado, ARM64-only e fora do baseline até autorização/licença/custo/compatibilidade.

### UI premium
- Azul-marinho/grafite e ciano discreto, com superfícies elegantes e cantos suaves.
- Dock inferior com apps favoritos, botão Início, busca, relógio e status.
- Menu de aplicativos com busca instantânea, grade de ícones, favoritos e recentes.
- Molduras/controles de janelas fornecidos pelo Android WindowManager.
- Layout responsivo para 16:9, 16:10, 4:3 e resoluções pequenas.
- Perfil econômico: sem blur pesado, parallax ou animações contínuas; movimento curto, reduzível e acessível.
- Mouse, teclado, toque, atalhos e alvos de toque generosos.
- Workspaces e restauração de sessão como evolução, sem bloquear o APK básico.

### Repositórios open source já pesquisados
- Taskbar: https://github.com/farmerbb/Taskbar — Apache-2.0, minSdk 21, melhor referência para launcher/dock/app drawer. `libtaskbar` é declarado abaixo de 0,5 MB, mas adiciona SYSTEM_ALERT_WINDOW/PACKAGE_USAGE_STATS e depende de launcher padrão e Developer Options. Auditar antes de integrar.
- XDesk: https://github.com/n2ray/xdesk — GPL-3.0, Android 11+, Wireless Debugging/Shizuku e receiver Wi-Fi; referência de UX, não importar código sem decisão de licença.
- Dextop: https://github.com/NarYuki/Dextop — GPL-3.0, Android 14+, runtime privilegiado e compatibilidade OEM desigual; não é baseline universal.
- MagicDesk: https://github.com/mekhontsev/magicdesk — GPL-3.0, ARM64 Android 14+, Managed Desktop Android 15+, Shizuku/root para algumas funções; apenas referência.
- DroidOS: https://github.com/Katsuyamaki/DroidOS — referência de dock/tiling/trackpad; LICENSE não encontrado na raiz consultada, não reutilizar código sem confirmar licença.
- AOSP Desktop Windowing: https://source.android.com/docs/core/display/desktop-windowing
- Android 16 QPR3 Connected Displays: https://android-developers.googleblog.com/2026/03/android-devices-extend-seamlessly-to.html
- ActivityOptions.setLaunchDisplayId: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- Package visibility: https://developer.android.com/training/package-visibility/declaring

## 6. Limites de hardware que devem ser explicados e testados

- USB-C HDMI só funciona se o aparelho tiver saída de vídeo compatível, como DisplayPort Alt Mode, ou solução USB gráfica compatível. Adaptador passivo não cria vídeo onde o hardware não fornece.
- VGA depende de conversor ativo e de uma saída de vídeo funcional.
- Ethernet é rede, não saída de vídeo.
- Wi-Fi receiver aumenta a possibilidade de conexão, mas adiciona latência, consumo e exige outro dispositivo/receptor.
- Confirmar modelo/SKU/firmware dos Moto G7 Play, Moto G9 Play, Moto G32, Redmi Note 13 e Samsung 2018. Não inferir suporte pelo nome comercial.
- Nunca dizer que o app funcionará em todos os celulares ou adaptadores.

## 7. Desempenho, qualidade e testes

- Preservar DevicePowerRepository process-scoped, leases ref-counted e AndroidPowerMonitor com start transacional/rollback.
- Aplicar `reduceVisualEffects` e `deferNonEssentialWork` somente a tarefas não essenciais; nunca atrasar áudio, comandos ao vivo, sincronização crítica ou ACK de segurança.
- DesktopRepository/DesktopUiState centralizados, reducer único, updates por domínio e proteção contra snapshot obsoleto seguem como prioridade P0.
- Testar MainActivity STOPPED com ExternalDesktopActivity ativa e áudio em background.
- Adicionar testes de lifecycle, concorrência, cancelamento, app removido, display removido, permission denied e retry.
- Depois de jornadas estáveis: Macrobenchmark, Baseline Profile, Perfetto, JankStats/FrameMetrics e testes em hardware físico.

### Comandos de diagnóstico (ajustar package/task real antes de executar)
```bash
adb shell getprop ro.build.version.sdk
adb shell getprop ro.product.cpu.abi
adb shell pm list features | grep -E 'activities_on_secondary_displays|freeform|usb.host'
adb shell dumpsys display
adb shell dumpsys activity activities
adb shell dumpsys window
adb shell dumpsys gfxinfo com.lyravoxen.android framestats
```

### Gradle / testes
Antes de executar, confirme os nomes de módulos e tasks no workflow atual. Usar as tasks equivalentes a:
```bash
./gradlew testDebugUnitTest
./gradlew connectedDebugAndroidTest
./gradlew assembleDebug
```
Nunca executar testes apenas para “fazer passar” removendo cenários ou assertions.

## 8. Continuidade e entregáveis GitHub obrigatórios

Ao final de cada lote, atualizar:
- `RETOMADA_ATUAL.md` — estado compacto, commits, build, próxima ação.
- `MEMORIA_CONTINUA.md` — cronologia de decisões, testes, erros e soluções.
- `docs/ANDROID_BUILD_INDEX.md` — run, SHA, testes e artefatos.
- `docs/ANDROID_COMPLETION_ROADMAP.md` — concluído/pendente e pesos.
- `docs/ANDROID_FEATURE_PARITY.md` — paridade real por domínio.
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md` — cenários e resultados.
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md` — decisões e pesquisa Desktop.
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md` — comando seguinte atualizado.
- Checkpoint datado quando fechar uma etapa ou aproximar o limite da conversa.

Incluir em cada checkpoint:
- Branch/HEAD código/HEAD docs.
- Commit e SHA do lote.
- Build number/run/status e contagens.
- Artifact IDs, SHA-256, tamanhos e expiração.
- Percentual global e por fase com fórmula/evidência.
- O que está aprovado, o que está em andamento, o que falhou e como foi corrigido.
- Pendências priorizadas e próxima ação exata.
- Repositórios/fontes avaliados e decisões de licença.

## 9. Progresso

Último percentual global reconciliado é 42%, anterior ao lote #320. Não reutilizar percentuais antigos de documentos se houver divergência. Recalcular os pesos com o roadmap atual e marcar como concluído apenas o que tiver evidência. Mostrar um gráfico de progresso global e por fase. Meta urgente: chegar a 65% real até amanhã se o escopo e a evidência permitirem; nunca inflar números para cumprir prazo.

**Comece imediatamente consultando o resultado real da build #321 (run 47262593493), confirme o HEAD e corrija/complete o app drawer e o lançamento de apps em display externo. Não reinicie trabalho já concluído e não encerre apenas com recomendações.**


## Correção após falha #320

- #320 run 47262193465 falhou em compile devido a ExternalDisplayLaunchPolicy duplicada e chamada canLaunch inexistente.
- Correção enviada #321: commit `944998786c89668adc3f099ef5b26072743ebf4c`, run `47262593493`, compile verde e instrumentação em andamento.
- Launcher reutiliza ExternalDisplayLaunchPolicy.resolve; manifest queries MAIN/LAUNCHER sem QUERY_ALL_PACKAGES; catálogo carrega sob demanda; app drawer oculto em Presentation.
- Consultar #321 antes de continuar.


## Correção após #320 — 04/12/2026

#320 run 47262193465 falhou na compilação devido a ExternalDisplayLaunchPolicy duplicada e chamada canLaunch incompatível. #321 commit 944998786c89668adc3f099ef5b26072743ebf4c unificou com resolve(), adicionou manifest queries MAIN/LAUNCHER, adiou catálogo até abrir drawer e ocultou app drawer na Presentation fallback. Run #321 47262593493: compile/KVM setup passaram; instrumentação em andamento; APK pendente.


## Hardware — evidências adicionais
A pesquisa de 04/12 indica Redmi Note 13 (variante 4G consultada) sem saída de vídeo cabeada; Moto G9 Play USB-C 2.0 e sem A/V out; Moto G7 Play sem A/V out; Moto G32 permanece não confirmado; Samsung 2018 só terá DeX se for modelo compatível como S8/S9/Note8/Note9. Ver fontes e ressalvas em docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md. Não prometer HDMI universal.


## CI #321 — status parcial
Compile Kotlin/Compose e setup do emulador passaram; testes instrumentados de display secundário estão em andamento; APK ainda não gerado. Aguardar status final.

- `docs/LYRAVOXEN_CHECKPOINT_2026-12-04_DESKTOP_APP_DRAWER.md` — checkpoint consolidado do lote Desktop/app drawer e CI #321.


---
# ADENDO OBRIGATÓRIO — RETOMADA DESKTOP PREMIUM (04/12/2026)

Na próxima conversa, leia primeiro RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e docs/ANDROID_FUNCTIONAL_TEST_PLAN.md na branch feature/android-foundation. Não confie apenas neste comando; confira HEAD remoto e workflow mais recente.

Feedback do usuário: a UI Android vista no Appetize parecia básica e como controle da versão Windows; faltava a área de trabalho real. O usuário quer desktop Android de primeira linha, moderno, elegante, sofisticado, suave, minimalista, bonito, fácil de usar e agradável para trabalhar. Evitar visual artificial, excesso de botões/cartões, neon e efeitos gratuitos. Toda pesquisa, decisão, plano, código, teste, erro e resultado deve ser registrado no GitHub. Ao final de cada conversa, atualizar registros e gerar novo comando completo.

Estado conhecido: #325 SUCCESS (106/106; APK SHA-256 d4f5ab7a6ed8f471274254d4183f68e9da29443709b330c6ef065480d077be12). #326 FAILURE por falta de import Compose Box; não gerou APK nem executou testes. Fix commit 3969fa177d84337400d5bd28f8c227c3b41c0fd1. #327 run 47268265723 estava IN_PROGRESS, com etapa de compilação Kotlin/Compose ativa; checar resultado. Shell inicial commit 26c0b195... é só fundação e não aprovação visual.

Executar em lotes: (1) fechar #327 e capturar logs/testes/APK/hash; (2) polir desktop removendo navegação duplicada, substituindo glyphs Unicode por ícones vetoriais, adicionando wallpaper discreto, atalhos e dock enxuto; (3) tornar Start search, relógio, conexão e estado ativo reais; (4) persistir favoritos com testes; (5) corrigir sincronização de snapshot com reducers/patches de áudio e conteúdo; (6) migrar módulos, janelas internas reais, mouse/teclado/TalkBack, desempenho; (7) validar emulador e aparelhos físicos separadamente.

Regras: apenas feature/android-foundation; nunca main/merge; nunca alterar Windows/Desktop PC; minSdk23; sem APIs pagas, root, Shizuku ou QUERY_ALL_PACKAGES obrigatório; um APK LITE/BALANCED/PREMIUM; uma LocalAudioService/MediaSession/ExoPlayer; não remover testes; não fingir janelas de terceiros; Presentation fallback; compatibilidade USB-C/DP Alt Mode depende do aparelho. Não enviar commits Android sequenciais durante CI porque concurrency cancela execução anterior. Global permanece 42% até critérios verificados. Consultar docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md para design, engenharia, pesquisa e aceite.

---
# NOVO BLOCO OBRIGATÓRIO — DESKTOP ADAPTATIVO DEX-INSPIRED

O usuário acrescentou a exigência de que Lyravoxen Android tenha experiência inspirada no Samsung DeX: abrir o app, conectar adaptador/monitor compatível, detectar display lógico externo, classificar automaticamente a capacidade do telefone e abrir o desktop. A interface deve ser a mesma identidade premium em todos os aparelhos, com adaptação de layout ao espaço real e adaptação de desempenho LITE/BALANCED/PREMIUM separada. Aparelho modesto conectado a monitor grande continua com desktop externo grande e legível, mas usa menos efeitos, animações, preloads, cache e tarefas simultâneas. Evitar reduzir fonte/resolução. Monitorar estado térmico onde disponível e reduzir trabalho visual opcional, sem prejudicar áudio ou controles.

Evidência: ExternalDesktopController já usa DisplayManager.DisplayListener e abre Activity/Presentation em onDisplayAdded quando host está visível. Ainda não é a solução final. DesktopPerformanceProfile atual usa largeMemoryClass como critério PREMIUM; corrigir usando ActivityManager.MemoryInfo.totalMem e sinais auxiliares, com testes. Thermal APIs API29+/30+, respeitar background launch restrictions. Se adaptador não expõe display lógico, não prometer saída de vídeo. Não depender de Samsung DeX instalado nem de integração proprietária.

Leia docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md, seção “DeX-inspired adaptive desktop mode”. Feche #327 (run 47268265723) primeiro: compilação já passou, instrumented tests estavam em andamento. Não envie código Android antes do fim da CI.


## Detalhe obrigatório para implementação do DeX adaptativo
Auto-open deve ser o padrão com o Lyravoxen visível e display externo elegível, mas respeitar fechamento manual durante a conexão e Android Background Activity Launch quando app estiver oculto. Manter o mesmo design system; window size class define geometria; LITE/BALANCED/PREMIUM define o orçamento visual/recursos. Bandas <=3GB, 3–6GB, >=6GB são somente hipóteses iniciais, não decisões definitivas; calibrar em aparelhos reais. Nunca usar largeMemoryClass como RAM física ou wide gamut como potência GPU.


## Estado CI/documentação mais recente desta conversa
HEAD documental conhecido: feb067915e5ca89cea96875718d02f82d6269379. Código sob teste: 3969fa177d84337400d5bd28f8c227c3b41c0fd1. #327 run 47268265723: compile Kotlin/Compose SUCCESS; instrumented tests IN_PROGRESS na última consulta; zero artifacts publicados até então. Não assumir sucesso integral. Próxima tarefa é fechar a CI e, depois, implementar a policy pura de classificação LITE/BALANCED/PREMIUM usando totalMem, lowRam, pressão de memória e thermal signals, com testes de fronteira. Os testes atuais só validam enum e valores construídos manualmente, não detect().


## RETOMADA 04/12/2026 — ATUALIZAÇÃO #327 / LOTE A / CI #331

Branch obrigatória: `feature/android-foundation`.
HEAD desta atualização: `3f0f301320e5e767fc3f866090716ee6ac75f000`.
CI #327 fechada SUCCESS (106/106, 81 unit + 25 instrumented) e APK com SHA-256 `6a444653eb17872cb19d295c34da9032575e367e3abb2742e305c6f333130c1f`; artifacts APK ID `15810585950`, reports ID `15810671425`.
Lote A de policy real: código no branch com `MemoryInfo.totalMem/availMem/lowMemory`, `isLowRamDevice`, memoryClass auxiliar, tier + budget separado da janela, thermal snapshot API29+/30+. 11 testes isolados locais passam; isso não substitui CI.
CI #328 e #329 foram canceladas durante pushes e não contam como gate. CI #331 run `47270874368` / SHA `3f0f301320e5e767fc3f866090716ee6ac75f000` estava IN_PROGRESS. Fechar #331 primeiro e guardar logs, contagem, artifacts, APK size e SHA-256.
Não marcar lote A aprovado antes da CI verde. Atualizar o checkpoint e todos os documentos quando concluir.
Depois: integrar orçamento ao monitor térmico process-scoped/histerese (sem atrasar áudio/controle crítico), implementar DesktopDisplayModePolicy, auto-open foreground/dismiss manual/background restrictions, Activity externa e Presentation fallback; evoluir desktop premium e testes físicos.
Global fica 42% até recalcular formalmente por critérios. Não tocar main, não fazer merge, não mexer no Windows/Desktop PC.

## COMANDO PERMANENTE ADICIONAL — TRABALHAR EM LOTES
O usuário determinou desenvolvimento em lotes substanciais, não em pedacinhos. Planejar o lote inteiro; agrupar mudanças relacionadas de arquitetura/código/testes/documentação; analisar conflitos e dependências antes de editar; revisar diff e executar validações locais; um commit por lote; CI completa antes de avançar para lote dependente; corrigir causas comprovadas sem remover testes; registrar evidências e atualizar todos os documentos. Evitar microaprovações para decisões já autorizadas pelas regras permanentes. Nunca juntar escopos incompatíveis ou declarar sucesso antecipadamente. Esta regra deve ser repetida em todos os comandos futuros de retomada.

## Atualização 04/12/2026 — CI #331/#332
#331 run 47270874368 no SHA 3f0f301 falhou em `:app:compileDebugUnitTestKotlin`, por token corrompido `assertTrukk...` no teste DesktopPerformanceProfileTest.kt linha 130. Código de produção compilou; sem APK/artifact. Arquivo de testes corrigido e expandido para 13 casos, commit `f86c1de98bd54247bc5a6c08bb902db8b9930ee6`. #332 run 47271611961 valida esse SHA e estava em andamento na compilação Kotlin/Compose. Fechar #332 antes de novos commits Android.

Já existem AndroidPowerMonitor, DevicePowerRepository, DevicePowerSnapshot e ThermalGuardHysteresis. Próximo lote deve integrar o orçamento adaptativo a essa arquitetura process-scoped, sem criar monitor duplicado e preservando áudio/projeção/letras/controles.


## CHECKPOINT CONTÍNUO — 04/12/2026 — CI #337 E PRÉ-CARREGAMENTO NÃO BLOQUEANTE

- Branch obrigatória: `feature/android-foundation`; sem alteração de `main`, sem merge e sem escopo Windows/Desktop PC. minSdk 23 e APK Android único.
- CI #337 / run `47277611001` / código `9bc6691ff2d530da10607d64a972dd9921a6ab42`: **SUCCESS**. Kotlin/Compose compile, instrumentação em display secundário, geração/upload do APK e upload de relatórios concluídos.
- Relatórios JUnit analisados do artifact: **101 testes unitários + 25 instrumentados = 126/126**, zero falhas, erros ou ignorados. A instrumentação ocorreu em emulador; não é homologação física.
- APK extraído: `17.469.628` bytes; SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Artifact ZIP APK ID `15813933129`, ZIP SHA-256 `8fcefb696ab35fa5fcf1358bbf619f4cc5c8f575391e467298d3b5102c8a0f5f`.
- Reports artifact ID `15813943198`, ZIP 111.183 bytes, SHA-256 `097df66f2b292137a876b86b32c688fd8c69d4f22fdb4a686b9f09534c49a149`. Artifacts expiram em 18/12/2026 UTC.
- Próximo commit funcional `6d6d61f0ea8e618a3c12d5ea36cf9ad70151253d`: catálogo de aplicativos é publicado na UI antes de iniciar preload de ícones PREMIUM em job independente; preload é cancelado em trim-memory, onStop e onDestroy. Não altera áudio, MediaSession, fila, letras, projeção ou ACKs.
- A CI correspondente ao commit `6d6d61f` ainda não foi encontrada nas consultas de runs/status; portanto **não declarar este commit validado** nem iniciar lote dependente até confirmar a CI.
- Revisão adicional pendente: corrigir o cache LruCache para que trim reduza o limite real (resize, não apenas trimToSize), validar recuperação/restauração do budget e integrar a atualização de perfil com o snapshot térmico/memória sem polling. O código atual de Activity mantém o tier/profile lazy da sessão; runtime tier/budget completo ainda não está fechado.
- Pesquisa oficial confirma que `ComponentCallbacks2.onTrimMemory` deve liberar alocações reconstruíveis e UI_HIDDEN é oportunidade para liberar bitmaps/UI; níveis são ordenados, valores intermediários podem surgir e COMPLETE/MODERATE/RUNNING_* foram depreciados no API 35 e não são notificados desde API 34. Ajustar a policy para comparações por faixas/ordem sem depender de igualdade exata. Fonte: https://developer.android.com/reference/android/content/ComponentCallbacks2.html
- Pesquisa oficial confirma `ActivityOptions.setLaunchDisplayId` desde API 26, mas exige display permitido/FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e tratamento de exceções; não prova suporte físico a DP Alt Mode. Fonte: https://developer.android.com/reference/android/app/ActivityOptions
- Progresso global de referência permanece **42% concluído / 58% restante**; não recalcular sem roadmap objetivo e critérios de aceite completos. Nenhuma homologação física declarada.


## COMANDO COMPLETO PARA A PRÓXIMA CONVERSA — RETOMAR DO HEAD DOCUMENTAL ATUAL

CONTINUAR LYRAVOXEN ANDROID — EXECUÇÃO EM LOTES, SEM RECOMEÇAR

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch obrigatória: feature/android-foundation
Último commit de código desta etapa: 6d6d61f0ea8e618a3c12d5ea36cf9ad70151253d
Último HEAD documental: f383023344c349bd7c83536a657adcde574a8f72
Base validada: CI #337 / run 47277611001 / SHA 9bc6691ff2d530da10607d64a972dd9921a6ab42.

PRIMEIRA AÇÃO OBRIGATÓRIA:
1. Localizar/acionar a CI Android para o commit 6d6d61f0ea8e618a3c12d5ea36cf9ad70151253d na branch feature/android-foundation. A consulta de runs por commit ainda não retornou execução; se não existir run automático, iniciar pelo GitHub Actions UI e acompanhar até terminar.
2. Não iniciar lote dependente antes de CI verde. Se falhar, coletar logs do job, corrigir a causa real, preservar todos os testes e gerar nova CI.
3. A CI #337 já está fechada SUCCESS: 101 unitários +25 instrumentados =126/126, zero falhas/erros/ignorados. APK extraído 17.469.628 bytes, SHA-256 a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7; APK ZIP SHA-256 8fcefb696ab35fa5fcf1358bbf619f4cc5c8f575391e467298d3b5102c8a0f5f; relatórios ZIP SHA-256 097df66f2b292137a876b86b32c688fd8c69d4f22fdb4a686b9f09534c49a149. Artifacts APK 15813933129 e reports 15813943198. Expiração 18/12/2026.

LOTE FUNCIONAL JÁ ENVIADO:
- Commit 6d6d61f: ExternalDesktopActivity agora publica a lista de apps imediatamente após appCatalog.load(), antes de iniciar o preload Premium em job separado. O preload é cancelado em trim-memory, onStop e onDestroy.
- O lote não está aprovado até CI correspondente verde.
- Revisão pendente: as tarefas produceState dos ícones visíveis ainda precisam ser explicitamente desabilitadas/canceladas quando Activity sai de STARTED ou chega pressão de memória; não confundir cancelamento do preload com cancelamento de todo trabalho visual.

PRÓXIMO LOTE, APÓS CI VERDE:
A. Corrigir DesktopAppIconCache:
- LruCache.trimToSize() sozinho não altera maxSize e permite crescimento novamente; usar resize() para limite real, manter orçamento configurado e orçamento temporário por trim.
- UI_HIDDEN/pressão crítica deve liberar cache reconstruível; recuperação deve restaurar capacidade sem perder catálogo/metadados.
- Tornar concorrência visual ajustável com cancelamento das tarefas antigas antes de trocar Semaphore.
- Criar testes de policy para severidades, recuperação, limites zero e eventos repetidos; instrumentar integração de cache/trim se possível.
B. Lifecycle e pressão:
- Controlar carregamento lazy de ícones por Activity STARTED e snapshot de memória/thermal; cancelar jobs em ON_STOP e quando pressão sobe.
- Reativar tarefas opcionais somente quando pressão/thermal recuperarem e a Activity estiver STARTED.
- Garantir que preload nunca bloqueie a apresentação da lista.
C. Perfil adaptativo runtime:
- Integrar DesktopPerformanceProfile ao DevicePowerRepository/DevicePowerSnapshot/ThermalGuardHysteresis existente; não criar segundo monitor nem polling de headroom.
- Um APK, tiers LITE/BALANCED/PREMIUM. Separar geometria da janela do orçamento de recursos. Não reduzir fontes, canvas, áudio, projeção, letras, controles, fila ou ACKs.
D. Política Android trim:
- Android documenta que onTrimMemory usa níveis ordenados; comparar por faixas, não igualdade exata, pois podem surgir níveis intermediários.
- API 35 deprecia RUNNING_*, MODERATE e COMPLETE; desde API 34 alguns não são enviados. Preservar fallback seguro para UI_HIDDEN e BACKGROUND.
- Fonte oficial: https://developer.android.com/reference/android/content/ComponentCallbacks2.html.
E. DeX:
- Revisar ExternalDesktopController/DisplayManager, display externo real, ActivityOptions.setLaunchDisplayId e preflight ActivityManager.isActivityStartAllowedOnDisplay API29+.
- Respeitar feature ACTIVITIES_ON_SECONDARY_DISPLAYS, SecurityException, restrições de background e dismiss manual.
- Presentation fallback para API23+, sem prometer HDMI/DP Alt Mode por mera presença USB-C.
- Pesquisar repositórios/licenças/manutenção antes de nova dependência; não adicionar bibliotecas grandes sem benefício medido.
F. Preservar áudio contínuo, única MediaSession/Media3, letras, projeção, controles, fila, pedidos e ACKs.

DOCUMENTOS DE CONTINUIDADE:
Os dez documentos foram atualizados com o checkpoint CI #337 e commit 6d6d61f:
RETOMADA_ATUAL.md; MEMORIA_CONTINUA.md; docs/ANDROID_BUILD_INDEX.md; docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md; docs/ANDROID_POWER_THERMAL_STRATEGY.md; docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md; docs/ANDROID_ARCHITECTURE.md; docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md; docs/ANDROID_EXTERNAL_DISPLAY_COMPATIBILITY.md; docs/LYRAVOXEN_CHECKPOINT_2026-12-04_DESKTOP_APP_DRAWER.md.
Manter histórico cronológico, estado atual, erros/soluções, commits, CI, testes, tamanho e hashes. Um commit por lote funcional; commits documentais podem atualizar os registros. Nunca declarar uma sugestão como aprovada sem confirmação.

REGRAS PERMANENTES:
- Não alterar main; não fazer merge.
- Android APK apenas; não misturar Windows/Desktop PC.
- minSdk 23; um APK adaptativo; compatibilidade ampla e leve.
- Não remover testes para obter CI verde.
- Não considerar emulador como homologação física.
- Não reduzir fontes, canvas, áudio ou funções essenciais para economizar memória.
- Trabalhar em lotes substanciais; analisar dependências; implementar, testar, revisar diff integral e documentar; aguardar CI verde antes de dependências.
- Atualizar GitHub e fornecer próximo comando de retomada em toda etapa importante.
- Progresso global de referência: 42% concluído /58% restante. Não recalcular sem critérios objetivos.

RESULTADO ESPERADO DA PRÓXIMA CONVERSA:
Fechar a CI do commit 6d6d61f; então executar o lote completo de cache/lifecycle/runtime budget e DeX, sem repetir A1/C1/E; atualizar os dez documentos e deixar o próximo comando completo.


## LOTE VALIDÁVEL — PERFIL RUNTIME, CACHE E RECUPERAÇÃO — COMMIT 1a3c00f

- Commit funcional único: `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`; branch `feature/android-foundation`. Este é o commit substituto revisado do mesmo lote; não usar o SHA anterior `628e86e`.
- Escopo: 8 arquivos Android de produção/teste. A lista de aplicativos é publicada sem esperar por ícones; perfil é reavaliado quando mudam sinais process-scoped de memória/temperatura; preload e ícones visíveis são cancelados/desabilitados fora do ciclo STARTED ou sob pressão. LITE/BALANCED continuam carregando ícones visíveis sob demanda, sem preload; o limite de concorrência permanece do tier.
- Cache: capacidade-base LITE/BALANCED/PREMIUM separada do limite transitório, LruCache.resize aplica o teto real, trim libera entradas reconstruíveis, retorno ao foreground/recuperação restaura capacidade. Pressão interrompe trabalho visual opcional.
- Memória: níveis intermediários são classificados por faixas ordenadas; UI_HIDDEN libera cache sem classificar pressão global; sinais críticos liberam caches; recuperação é observada no callback do monitor de energia existente, sem criar segundo loop de polling.
- Térmica: DesktopPerformanceProfile recebe separadamente thermalGuardActive com histerese do DevicePowerRepository; não confundir thermal guard com memoryPressure. O tier de hardware permanece estável e só o orçamento não essencial muda.
- Testes adicionados: faixas intermediárias de trim, liberação de cache em níveis críticos e thermal guard filtrado que reduz orçamento opcional sem alterar tier nem forjar pressão de memória. Nenhum teste foi removido.
- Pesquisa de display: ActivityOptions.setLaunchDisplayId (API 26+) depende de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS; ActivityManager.isActivityStartAllowedOnDisplay (API 29+) deve ser verificado e SecurityException tratado. Isso não comprova DP Alt Mode nem saída de vídeo via USB-C. Referências: https://developer.android.com/reference/android/app/ActivityOptions ; https://developer.android.com/reference/android/app/ActivityManager .
- Projetos open source estudados: https://github.com/jqssun/android-display-extend (DisplayManager; Shizuku para funções privilegiadas), https://github.com/mekhontsev/magicdesk (APK Android 14+, Desktop gerenciado Android 15+, fora do contrato minSdk 23), https://github.com/n2ray/xdesk (UX multi-display/telefone como dispositivo de entrada). São referências arquiteturais; nenhuma dependência foi incorporada.
- CI do commit `1a3c00f`: **PENDENTE**. Consultas de workflow runs e status não retornaram execução. O workflow `.github/workflows/android-build.yml` contém `workflow_dispatch`; iniciar em Actions → Android APK build → Run workflow → branch `feature/android-foundation`. A integração GitHub desta sessão lê runs/logs e altera arquivos/commits, mas não oferece ação de dispatch. Não declarar verde até compile, unit tests, instrumented tests, APK, relatórios, tamanho e SHA-256.
- CI #337 / run `47277611001` permanece a última base validada: 126/126 testes, APK extraído 17.469.628 bytes, SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Não atribuir esses resultados ao commit novo.
- Progresso global continua em 42% até validar este lote e recalcular por pesos/aceite do roadmap. Não declarar homologação física; emulador não substitui Moto G32/G9/G7, Xiaomi Note 13 e adaptadores reais.


## RETOMADA IMEDIATA — LOTE DE PERFIL RUNTIME / CI #343

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
Último commit funcional: 1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5
HEAD documental anterior a este adendo: da1a590ca8dc8eb583bd42a826af296965c1d047

PRIMEIRA AÇÃO: acompanhar CI #343 — run 47354747949:
https://github.com/jabesguitar/Lyravoxen/actions/runs/47354747949

Estado observado: Checkout/JDK/Android SDK/Gradle SUCCESS; :app:processDebugResources, :app:compileDebugKotlin e :app:testDebugUnitTest concluídos SUCCESS; configuração KVM/TCG SUCCESS; teste instrumentado em display secundário ainda IN_PROGRESS; APK e uploads aguardando. Não iniciar lote dependente até a execução terminar.

Após CI #343:
1. Baixar artifacts e XMLs; contabilizar testes unitários e instrumentados, falhas/erros/ignorados; extrair APK, tamanho e SHA-256.
2. Se verde, adicionar teste instrumentado direto de DesktopAppIconCache para resize real, UI_HIDDEN, trim e recuperação; validar fluxo de trim events/recovery no DevicePowerRepository. Se falhar, corrigir sem remover testes.
3. Em seguida, lote DeX de capabilities usando a arquitetura existente: DisplayManager/FLAG_PRESENTATION/FLAG_PRIVATE, Display.Mode, DeviceProductInfo API31+ e InputDevice.isExternal API29+. Não criar controlador duplicado; ActivityOptions API26+, preflight API29+, Presentation fallback. Excluir displays privados/inválidos; não inferir DP Alt Mode por USB-C.
4. Integrar a classificação de capabilities ao controller/UI e testes de hot-plug/mode changes; preservar minSdk23, um APK, áudio/MediaSession única, letras, projeção, controles, fila e ACKs.
5. Considerar suporte teclado/mouse e foco/hover/context menu como extensão do P0-06; DesktopKeyPolicy existente já mapeia F1–F6, Ctrl+1–6, PageUp/PageDown, Ctrl+setas e teclas de mídia. Não duplicar.
6. Atualizar os dez documentos de continuidade com resultados, novo HEAD, gráfico recalculado e comando seguinte.

Lote funcional atual já foi enviado em um commit: perfil runtime separado de memory/thermal pressure, lifecycle gating, cache LruCache.resize/restore, faixas de trim e recuperação pelo monitor existente. CI #343 é o gate exato desse commit.

Progresso global de referência permanece 42% até CI #343 e critérios ponderados do roadmap. Metodologia oficial: P0 40%, P1 35%, P2 15%, P3 10%; último quadro reconciliado P0 57%, P1 45%, P2 23%, P3 0%. Não inventar incremento. Nenhuma homologação física foi feita.

Regras: não alterar main, não fazer merge, Android APK apenas, minSdk23, um APK adaptativo, não remover testes, não reduzir fontes/canvas/áudio essenciais, trabalhar em lotes substanciais com um commit funcional por lote e CI verde antes do próximo lote dependente.


## CI #343 — GATE PARCIAL ATUALIZADO

- Run `47354747949` / workflow Android APK build #343 / SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5` / branch `feature/android-foundation`.
- Checkout, JDK 17, Android SDK, setup Gradle, `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`: **SUCCESS**. A etapa de compilação/testes unitários concluiu em 2m23s.
- KVM/TCG setup: SUCCESS. Instrumentação em display secundário: **IN_PROGRESS** na última consulta. APK generation/upload e reports upload ainda pendentes. Artifacts e hashes ainda não existem para este run.
- Não atribuir os resultados do CI #337 ao SHA #343. Não marcar lote concluído nem aumentar o progresso global antes de instrumentação, APK, reports, size e SHA-256.
- Próximo passo: acompanhar run `https://github.com/jabesguitar/Lyravoxen/actions/runs/47354747949`; se falhar, obter logs e corrigir sem remover testes. Se verde, acrescentar teste instrumentado direto de DesktopAppIconCache/trim/recovery e avançar para a capability matrix do display externo usando APIs públicas, sem duplicar ExternalDisplayLaunchPolicy.
- Progresso global continua em **42% / 58%** conforme metodologia ponderada P0 40%, P1 35%, P2 15%, P3 10%; último quadro P0 57%, P1 45%, P2 23%, P3 0%. Recalcular somente após gate e revisão dos critérios.
- Nenhuma homologação física. Emulador de display secundário não confirma DP Alt Mode, HDMI/VGA, adaptadores ou compatibilidade por SKU.


## CI #343 — SUCCESS / APK E RELATÓRIOS VERIFICADOS

- Run `47354747949` SUCCESS no SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`, branch `feature/android-foundation`.
- Relatórios XML extraídos e somados: **103 testes unitários +25 instrumentados =128/128**, zero failures, errors ou skipped; 19 arquivos XML analisados.
- APK extraído: `17.469.629` bytes; SHA-256 `de0b0314c2e8741f12cf37f6824c6af3fe0deaffd7d0d62b27943b4930894d18`.
- Artifact ZIP APK `15851662241`: 16.768.018 bytes; SHA-256 `061f7c030cf4fe356833261f165542e3b9ca0427fd3b18ad445e4700b4a47d1e`.
- Artifact ZIP reports `15851327348`: 111.970 bytes; SHA-256 `9b62088d4d85ac52a673383a395529d9d77b6b80fea37c76f9c4206b4dfdc678`.
- Artifacts expiram em `2026-12-18T14:39Z`. Os hashes foram calculados nos ZIPs e no APK extraído, separadamente.
- Lote de perfil runtime/cache/lifecycle/histerese térmica está validado por CI #343. Ainda falta teste instrumentado direto do LruCache real e fluxo de trim/recovery; não declarar toda a memória guardian concluída.
- Próximo lote dependente liberado: teste instrumentado do DesktopAppIconCache/trim/recovery + capability snapshot de display externo, usando as políticas já existentes e sem duplicar controlador. Manter minSdk23 e não inferir suporte físico de USB-C.
- Progresso global de referência ainda precisa ser recalculado pelo roadmap ponderado; não usar commits/docs como pontos. Nenhuma homologação física foi feita.


## RETOMADA IMEDIATA APÓS CI #343 — GATE VERDE

Branch: feature/android-foundation
Último commit funcional validado: 1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5
CI #343: https://github.com/jabesguitar/Lyravoxen/actions/runs/47354747949 — SUCCESS.
HEAD documental antes deste adendo: consulte o HEAD real da branch antes de editar.

Evidências CI #343:
- 103 unitários +25 instrumentados =128/128; zero falhas, erros ou ignorados.
- APK extraído 17.469.629 bytes; SHA-256 de0b0314c2e8741f12cf37f6824c6af3fe0deaffd7d0d62b27943b4930894d18.
- APK ZIP artifact 15851662241; 16.768.018 bytes; SHA-256 061f7c030cf4fe356833261f165542e3b9ca0427fd3b18ad445e4700b4a47d1e.
- Reports artifact 15851327348; 111.970 bytes; SHA-256 9b62088d4d85ac52a673383a395529d9d77b6b80fea37c76f9c4206b4dfdc678.
- Não confundir SHA do ZIP com SHA do APK extraído. Artifacts expiram 18/12/2026 UTC.

PRÓXIMO LOTE FUNCIONAL (liberado após #343):
1. Teste instrumentado direto do DesktopAppIconCache: maxSize real antes/depois de trim moderado, UI_HIDDEN, pressão crítica, updateBudget e recuperação; expor apenas accessor internal de teste se necessário.
2. Testar DevicePowerRepository trimMemoryEvents e recovery; adicionar logs agregados apenas em transições, sem spam.
3. Implementar ExternalDisplayCapabilitiesReader/Policy usando DisplayManager, FLAG_PRESENTATION/FLAG_PRIVATE, Display.Mode e DeviceProductInfo API31+; classificar direto/transitivo/presentation-unverified/built-in. Não inferir DP Alt Mode de USB-C; não usar APIs novas que quebrem minSdk23.
4. Integrar a capability policy ao ExternalDesktopController existente, sem duplicar ExternalDisplayLaunchPolicy nem Presentation fallback. Preservar restrições de background, feature checks, preflight API29+ e SecurityException.
5. Testar hot-plug, display change, mode/density e Presentation/Activity path. Depois ampliar teclado/mouse: DesktopKeyPolicy existente já implementa F1–F6, Ctrl+1–6, PageUp/Down, Ctrl+setas e media keys; não duplicar. Cobrir foco Tab/setas/Enter, hover, clique direito e scroll.
6. Um commit por lote funcional; revisar diff integral; aguardar CI verde antes de lote dependente.
7. Atualizar os dez documentos e recalcular o percentual somente com critérios do roadmap. P0-05 segue parcial até teste instrumentado direto e logs agregados. P0-04 capability matrix e P0-06 navegação desktop avançada continuam pendentes.

Progresso global de referência: 42% /58% até reconciliação ponderada de P0 40%, P1 35%, P2 15%, P3 10%. Não inflar. Nenhuma homologação física.


## COMANDO PARA PRÓXIMA CONVERSA — CI #344 / LOTE D

CONTINUAR LYRAVOXEN ANDROID SEM RECOMEÇAR.

Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
Último commit funcional: d847356f0a4bd47118fec0fcf82f5d73415efaa6
Último HEAD documental antes do registro deste checkpoint: consultar HEAD real da branch.
CI obrigatória: #344 / run 47357057877 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47357057877

Primeira ação: conferir status e steps de #344. Se falhar, baixar logs, corrigir causa real sem remover testes, criar novo commit funcional e aguardar nova CI. Se verde, baixar XMLs/artefatos, contabilizar unitários/instrumentados/failures/errors/skipped, extrair APK, registrar bytes e SHA-256. Não presumir os 128 testes do #343: recalcular pelo XML do #344.

Lote D já enviado no commit d847356: LruCache zero-budget agora evictAll + resize(1) (LruCache exige maxSize positivo), probes internal para testes, instrumentação com ícone real, testes onTrimMemory/onLowMemory e snapshot de memória; ExternalDisplayCapabilitiesReader lê estado/flags/modos/DeviceProductInfo API31+ e integra com ExternalDesktopController; teste unitário de elegibilidade e instrumentação com overlay display.

Depois do gate verde, próximo lote P0-06: InputManager.InputDeviceListener API16+ para hot-plug; InputDevice.supportsSource para teclado/mouse/trackpad; InputDevice.isExternal API29+ com fallback desconhecido em API23–28. Integrar foco visual, Tab/setas/Enter, hover, clique direito, scroll e preservar atalhos F1–F6/Ctrl+1–6 e mídia existentes. Testar conexão/desconexão e mudança de configuração. Não duplicar DesktopKeyPolicy.

Preservar minSdk23, APK Android único e adaptativo, sem Windows/Desktop PC; não alterar main, não fazer merge, não remover testes, não reduzir fontes/canvas/áudio essencial; manter áudio/MediaSession/letras/projeção/controles/fila/ACKs. Não inferir DP Alt Mode nem HDMI pela presença de USB-C ou por DisplayManager. Sem homologação física declarada.

Atualizar os dez documentos, o roadmap e este comando em cada etapa importante. Um commit funcional por lote, CI verde antes de dependências. Progresso de referência: 42%; não aumentar sem critérios ponderados comprovados.


## COMANDO DE RETOMADA — VERIFICAR HEARTBEAT DA CI #344

CONTINUAR A PARTIR DO LOTE D, SEM RECOMEÇAR.

Branch: feature/android-foundation
Último commit funcional: d847356f0a4bd47118fec0fcf82f5d73415efaa6
Último commit documental antes deste registro: 3ac990ea057978dff0dd474be6d752572f945987
CI #344: https://github.com/jabesguitar/Lyravoxen/actions/runs/47357057877
Job: 145124288744

Primeira ação: consultar run e steps. Último estado visto: IN_PROGRESS; setup/SDK/emulador/Gradle SUCCESS; compile Kotlin IN_PROGRESS desde 14:44:36Z, sem atualização de run após 14:44:04Z, sem artifacts/logs disponíveis enquanto ativo. Se continuar sem heartbeat, o usuário deve cancelar e reexecutar #344 no GitHub Actions UI; a integração atual não expõe cancel nem workflow_dispatch. Não marcar verde nem falha por inferência.

O lote D já está no SHA funcional acima: DesktopAppIconCache zero budget faz evictAll + resize(1), cache probes internal para instrumentação; testes instrumentados do ícone real, trim, recuperação e DevicePowerRepository; ExternalDisplayCapabilitiesReader com Display.Mode/flags/DeviceProductInfo API31+, integrado ao ExternalDesktopController; testes unitário e de overlay display.

Depois da CI: analisar XMLs, contagem total, falhas/erros/ignorados, APK bytes e SHA-256. Se falhar, corrigir sem remover testes. Se verde, próximo lote P0-06: InputManager.InputDeviceListener API16+, InputDevice.supportsSource para teclado/mouse/trackpad, isExternal API29+ com fallback API23–28, foco visível, Tab/setas/Enter, hover, clique direito, scroll, testes hot-plug. Preservar atalhos DesktopKeyPolicy já existentes.

Progresso global: 42% /58% até gate e reconciliação ponderada. Não inflar. Nenhuma homologação física.


### Comando adicional de retomada — estado 04/12/2026

CONTINUAR SEM RECOMEÇAR: verificar primeiro CI #345 run 47359239111 (commit 4470d19b7a260dca33007dc5b055edb12bbc1e22), coletar jobs/logs/XMLs/artifacts; exigir 132/132, APK, tamanho e SHA-256. #344 falhou em 1 teste porque getPackageInfo(packageName, 0) não preenche activities; correção usa PackageManager.GET_ACTIVITIES. Se #345 falhar, diagnosticar log e corrigir sem remover testes. Se verde, trabalhar em lote substancial InputManager/InputDevice hot-plug, classificação keyboard/mouse/trackpad, foco visível, Tab/Shift+Tab/setas/Enter, hover, clique direito/contexto e scroll; preservar atalhos atuais. Atualizar dez documentos, roadmap, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e comando de retomada; um commit funcional por lote; sem alterar main/merge/Windows; minSdk23/APK único; percentual só por critérios verificados, sem homologação física fictícia.

### Retomada adicional — #345 concluída e #347 pendente

CONTINUAR SEM RECOMEÇAR. Primeiro acompanhar CI #347 run 47362381125, SHA 2d3f470f94216cd0c05e7cfd888eda0de6f02bb9; #346 run 47362189589 foi cancelada por push posterior, não falha. #345 run 47359239111 SUCCESS: 132/132 (104 unit +28 instrumented), APK 17.469.631 bytes SHA-256 7a50f1ff5ce53e0bb4802934384c844bf46f5a284500bf868f47ba898f743b63, quatro ABIs, minSdk23. Reports ZIP SHA 262877c4883d823c54c44cb08846ac9306931da164abc2bac4cce4d66a286c7f. Implementação InputManager commit 6bb3164; fix SOURCE_TOUCHPAD API23+ commit 2d3f470. Se #347 verde, adicionar instrumented test start/stop/listener lifecycle e avançar foco visual Tab/setas/Enter, hover e secondary click/context menu; preservar TextField e atalhos existentes. Scroll usa containers Compose já existentes e validar roda/trackpad. Manter APK adaptativo; considerar R8/release para reduzir tamanho só com medição. Atualizar dez docs, roadmap, MEMORIA_CONTINUA, RETOMADA_ATUAL e comando. Sem main/merge/Windows; sem homologação física fictícia; percentual pela fórmula ponderada, atualmente 42%.

## REGRA PERMANENTE DE CONTINUIDADE E EXECUÇÃO EM LOTES — 04/12/2026

Esta regra foi solicitada explicitamente pelo usuário e deve ser tratada como orientação operacional permanente em toda conversa futura do Lyravoxen:

1. **Retomada autônoma:** no início de cada conversa, antes de perguntar qualquer coisa ou propor reinício, consultar a branch `feature/android-foundation`, ler `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`, roadmap, índice de builds e logs técnicos relevantes. Verificar HEAD, commits recentes e GitHub Actions. Recuperar comandos, ideias, tecnologias, decisões, testes, falhas e soluções já registrados. Não exigir que o usuário repita instruções existentes.
2. **Execução em lotes grandes:** agrupar tarefas relacionadas em lotes coerentes e substanciais; fazer auditoria concentrada, implementar o máximo seguro no mesmo lote, executar testes unitários/instrumentados/build e análise de artefatos, corrigir causas comprovadas e avançar automaticamente para o próximo lote enquanto houver capacidade e não existir bloqueio real. Evitar entregas fragmentadas, microtarefas, relatórios intermediários extensos, consultas repetidas e perguntas de confirmação desnecessárias.
3. **Velocidade sem sacrificar qualidade:** reduzir latência evitável usando chamadas paralelas quando independentes, leitura concentrada, reaproveitamento dos resultados já obtidos, ferramentas disponíveis e commits consolidados. Não repetir operações já concluídas. Não afirmar que limites da plataforma, GitHub, CI, emulador, rede ou ferramentas foram removidos; são limites externos. Contorná-los apenas por meios legítimos e seguros, mantendo evidências, qualidade e rastreabilidade.
4. **Pesquisa e tecnologia:** preservar e reavaliar as tecnologias, repositórios open source, referências oficiais, arquiteturas e ideias já discutidas. Pesquisar alternativas melhores quando isso puder agregar valor real. Registrar tecnologia considerada, motivo, compatibilidade com API 23+, custos/licenças, riscos, testes e decisão. Nenhuma proposta do assistente se torna decisão aprovada sem confirmação do usuário; ideias explicitamente solicitadas pelo usuário permanecem requisitos.
5. **Continuidade e segurança:** não alterar `main`, não fazer merge e não trabalhar na versão Windows/PC; atuar somente na branch Android `feature/android-foundation`. Manter `minSdk 23`, APK Android adaptativo, sem serviços pagos, sem root/Shizuku. Não remover ou enfraquecer testes para obter CI verde. Preservar áudio contínuo, uma única MediaSession/player, letras, projeção, fila, controles e ACKs. Distinguir evidência de emulador de homologação em hardware real. Não alegar compatibilidade HDMI/DP Alt Mode sem hardware compatível e teste.
6. **Commits e documentação:** um commit funcional consolidado por lote, após revisão e testes; documentação de continuidade em operação consolidada e sem sobrescrever alterações concorrentes. Registrar o que foi feito, arquivos, commit/SHA, CI/run, resultados e contagens, APK/artifacts/hash quando houver, erros e correções, decisões confirmadas, propostas ainda não aprovadas, tecnologias avaliadas, pendências e próxima ação. Nunca declarar gravação no GitHub sem confirmação do commit/HEAD.
7. **Fim de cada conversa:** ao se aproximar do limite prático de contexto/tokens, parar em um ponto seguro, atualizar GitHub, calcular progresso somente por critérios do roadmap comprovados e deixar no chat um comando completo e copiável para a próxima conversa. Esse comando deve ordenar a leitura automática dos registros e continuar do próximo item pendente, sem reiniciar nem pedir ao usuário que repita as regras. Fazer isso em toda conversa, não apenas quando solicitado.
8. **Progresso:** manter gráfico/percentual global e pesos P0–P3 conforme roadmap; não inflar percentual por documentação, pesquisa, commits ou CI parcial. Só contabilizar funcionalidade validada. Registrar claramente o que falta de testes em aparelhos reais.
9. **Autonomia de execução:** não parar após cada lote para perguntar se deve continuar. Continuar enquanto houver trabalho útil, ferramentas disponíveis e contexto suficiente. Parar apenas por bloqueio técnico real, risco de alteração destrutiva, necessidade de decisão do usuário ou limite efetivo da sessão; explicar objetivamente o bloqueio e preparar retomada.

### COMANDO PADRÃO PARA TODA CONVERSA NOVA

CONTINUE O LYRAVOXEN ANDROID DO ÚLTIMO ESTADO CONFIRMADO, SEM RECOMEÇAR. Antes de qualquer pergunta ou alteração, leia os registros de continuidade desta branch, verifique HEAD e GitHub Actions, recupere decisões/ideias/tecnologias/comandos já documentados e identifique a próxima pendência real. Trabalhe autonomamente em LOTES GRANDES: audite, implemente, teste, corrija e avance para o próximo lote sem microfragmentação ou confirmações desnecessárias. Pesquise e reaproveite tecnologias open source e referências oficiais quando agregarem valor. Use chamadas paralelas para tarefas independentes e evite repetir consultas/etapas concluídas. Preserve qualidade, testes, rastreabilidade e todas as restrições do projeto. Registre no GitHub cada etapa importante e, ao final do limite prático desta conversa, atualize os registros e entregue um comando completo para a conversa seguinte. Não peça ao usuário que repita estas orientações.

**Limite honesto:** otimizar ao máximo o fluxo e remover desperdício evitável; não alegar que limites externos do ChatGPT, ferramentas, GitHub Actions, emuladores ou rede foram desativados.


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


## MÉTRICA DE ENTREGA OBRIGATÓRIA POR CONVERSA

Leia `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md` antes de definir a entrega. Meta principal: +5 pontos percentuais reais por conversa; buscar +5–10 p.p. quando os critérios de aceite e o tamanho do lote sustentarem. +6–8 é forte; +9–10 excepcional; não garantir nem inflar. Só contar critérios do roadmap integrados e validados; documentação, commits, pesquisa, correção de build ou testes isolados não aumentam o percentual funcional. Calcular delta pela ponderação P0 40%, P1 35%, P2 15%, P3 10%. Prever antes do lote e comprovar depois. Se o ganho ficar abaixo de +2 p.p., explicar o bloqueio e preparar ação de desbloqueio.

O usuário confirmou como aprovadas as ideias e diretrizes técnicas já registradas. Avançar com autonomia e pouca burocracia em lotes grandes, sem pedir confirmação para cada decisão técnica reversível dentro do escopo. Perguntar apenas quando houver dado essencial ausente, ação irreversível/externa, custo, risco de segurança, mudança de escopo ou dependência de teste físico. Não remover gates, não falsificar progresso, não repetir trabalho já validado sem motivo.

**Checkpoint mais recente:** CI #357 falhou antes da instrumentação por falta de versão resolvida para `androidx.compose.ui:ui-test-junit4` no runtime AndroidTest. Os 109 unit tests passaram; produção Kotlin compilou. Fix no commit `19b852f90ca2da2f1d0c67160cdb70020811147c`: importar o Compose BOM também em `androidTestImplementation`. Validar esse commit antes do próximo lote de código. Progresso continua 42% até critérios funcionais aceitos.


# REGRA DE CONTINUIDADE E META — LEITURA OBRIGATÓRIA

O usuário exige que cada conversa de trabalho busque **no mínimo +5 pontos percentuais reais**, com meta operacional de **+7 a +10 p.p.**, avançando além disso se houver tarefas coesas e seguras disponíveis. Não apresentar +2–4 p.p. como meta satisfatória. Planejar o lote antes de começar com critérios do roadmap suficientes para +5 p.p. ou mais; executar em lote grande e até o limite prático de capacidade. Não parar depois de pequena entrega enquanto houver trabalho útil aprovado no escopo. Não inventar percentuais: se bloqueio externo inevitável impedir o piso, demonstrar logs/evidências e a ação para desbloquear. Documentação, commits, pesquisas, correções de CI e testes isolados não aumentam progresso funcional.

**Em toda conversa, preservar e consolidar todas as informações materiais acumuladas:** requisitos e comandos do usuário; ideias do usuário separadas das propostas do assistente e status de aprovação; tecnologias pesquisadas, selecionadas e descartadas; arquitetura; decisões; arquivos e commits; testes, CI, artifacts e hashes; erros e soluções; progresso global e por fase; itens concluídos, em andamento, pendências e próxima sequência. Ao terminar cada conversa de trabalho, atualizar os registros no GitHub, sem apagar o histórico, e entregar um comando completo de retomada com percentual real e primeira ação exata. Manter `MEMORIA_CONTINUA.md` cronológica, `RETOMADA_ATUAL.md` como estado compacto atual e sincronizar este comando, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md` e `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md` quando houver mudanças correspondentes.

## CONTINUIDADE IMEDIATA — 04/12/2026
- Projeto: https://github.com/jabesguitar/Lyravoxen
- Branch exclusiva: `feature/android-foundation`. Nunca alterar `main`, não fazer merge, não tocar Windows/PC.
- Escopo: Android APK, minSdk 23, compatibilidade com aparelhos modestos, sem APIs pagas, root ou Shizuku.
- Preservar uma única LocalAudioService/MediaSession/ExoPlayer e todos os fluxos de áudio, fila, letras/sync, Bíblia, Pedidos/ACKs, Offline Library, controles e projeção. DeX/desktop externo depende de permissões Android/OEM e teste físico; não alegar compatibilidade sem teste.
- Progresso global real mais recente: **42% concluído / 58% restante**; P0 57%, P1 45%, P2 23%, P3 0%, pesos 40/35/15/10. Não alterar até critérios funcionais aceitos.
- CI #357 falhou no classpath AndroidTest por Compose UI test sem versão; 109 unit tests e compilação de produção passaram. Fix aplicado em `19b852f90ca2da2f1d0c67160cdb70020811147c` adicionando Compose BOM ao escopo `androidTestImplementation`.
- CI #358 / run `47373890280` valida esse commit; última leitura: compilação produção SUCCESS e instrumentação em andamento; APK pendente. **Primeira ação:** consultar conclusão da #358, logs e relatórios; se verde, registrar contagens e hash APK; se falhar, corrigir somente a causa nova. Não enviar outro commit Android enquanto run estiver ativa.
- Depois do gate: implementar busca real do menu Start (filtro de seções/apps por label/package, resultados acionáveis, loading/empty state, catálogo lazy e testes instrumentados); planejar junto navegação teclado/mouse/trackpad e DesktopRepository/integração de estado conforme dependências para montar um lote de pelo menos +5 p.p. Depois completar um ou mais fluxos P1 ponta a ponta.
- Ler antes de agir: `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md`, `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`, além dos documentos de arquitetura/desktop/Guardian relacionados ao lote. Conferir HEAD, diff e CI atual; não repetir trabalho já aceito.
- Trabalhar autonomamente em lotes grandes, decisões técnicas reversíveis aprovadas sem pedir confirmação redundante. Perguntar somente por dado essencial, risco relevante, custo, mudança de escopo, ação externa/irreversível ou dependência de hardware do usuário.
- Antes de encerrar esta nova conversa, atualizar GitHub com o checkpoint cronológico, estado atual, comandos, tecnologias, testes/CI/artifacts, gráfico percentual e pendências. Emitir o próximo comando completo, nunca uma instrução genérica.


## COMANDO CANÔNICO ATUAL — 04/12/2026 — HEAD FUNCIONAL #362

Continue o Lyravoxen Android exatamente do GitHub, sem reiniciar.

Repo: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/android-foundation
Último commit funcional: 118d4f3c49877d47084f19125877e5e1378c5f57
CI #362: https://github.com/jabesguitar/Lyravoxen/actions/runs/47377113719

Primeira ação obrigatória: verificar conclusão #362, logs, XMLs, contagens unitárias/instrumentadas, geração/upload do APK, artifact IDs, tamanho e SHA-256. Compilação e unit tests já passaram; instrumentação API35 estava em execução na última consulta. Não iniciar commit Android enquanto a CI estiver ativa.

Se #362 verde, avançar em lote vertical amplo:
1. completar testes de Tab/Shift+Tab/setas, foco/Enter, hover, secondary click e scroll mouse/trackpad;
2. integrar estado/ações reais de Pedidos com ACK e Biblioteca Offline no DesktopWorkspace externo, reutilizando CloudRequestStore, OfflineRequestStore, RequestCommandAckPolicy e as funções existentes do MainActivity;
3. ampliar contrato process-scoped DesktopSnapshot/ExternalDesktopActionBus, preservando áudio/fila e sem criar player;
4. integrar mudanças LITE/BALANCED/PREMIUM ao cache LRU/concurrency quando o perfil mudar;
5. executar testes e CI integral.
Selecionar critérios não sobrepostos com potencial ≥+5 p.p.; meta operacional +7–10 p.p.; continuar acima disso se houver trabalho seguro. Não inventar progresso. Global permanece 42% até critérios funcionais integrados e validados.

Se #362 falhar, corrigir somente a causa observada, sem retirar testes. Um commit atômico por lote funcional usando tree/commit/update_ref quando possível, evitando pushes que cancelem CI.

Restrições: Android APK apenas, minSdk23, sem main/merge/Windows/PC, sem APIs pagas/root/Shizuku; preservar uma LocalAudioService/MediaSession/ExoPlayer, áudio, fila, letras/sync, Bíblia, Pedidos/ACKs, biblioteca offline, projeção e controles. HDMI/USB-C/DeX/OEM só homologar com teste físico.

Em todo fechamento: atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, este comando, métrica, roadmap, build index, feature parity e test plan; registrar commits, CI, artifacts/hashes, erros/soluções, percentual inicial/final real, critérios aceitos, pendências e próximo lote. Fornecer comando completo para a conversa seguinte.


## 2026-12-04 — lote funcional da área externa (aguardando CI #365)

- Correção de foco: commit `7f07e8d9f80337e1180fa1a3fe801f30e87a9520` removeu o `.focusable()` redundante do item clicável da navegação. CI #363 foi substituída pelo lote integrado antes de receber conclusão final.
- Lote funcional integrado: commit `e8f8be29b616965c745a2f11b95b639354f3181c`. Adiciona dados reais de Pedidos e Biblioteca Offline ao `DesktopSnapshot`, cartões e comandos na área externa, canal tipado com buffer ilimitado e integração no MainActivity reaproveitando funções existentes de Pedidos/ACK e reprodução offline. Inclui testes instrumentados de despacho dos comandos.
- Ajuste de compilação preventivo: commit `f5cfdd91cf22fbf26309737476711079a8d82645` adicionou o import explícito de `DesktopPerformanceTier` usado pela recriação do cache de ícones quando muda o perfil ou o limite de concorrência.
- CI #365: run `47380333362`, commit `f5cfdd91cf22fbf26309737476711079a8d82645`. No checkpoint, workflow em execução e ainda na instalação/preparação do emulador. Verificar compilação, instrumentação, APK e artefatos antes de creditar funcionalidades.
- Progresso funcional oficial permanece **42%**; crédito desta conversa permanece **0 p.p. validado** até a CI aprovar os testes. O código foi implementado, mas não confundir implementação com validação.
- Próximo passo: acompanhar CI #365. Se falhar, corrigir somente erros observados nos logs. Se passar, conferir os relatórios instrumentados, tamanho/hash do APK e testar os comandos de Pedidos/Offline. Só então calcular progresso não sobreposto; meta mínima da conversa continua **+5 p.p. funcionais reais**.

### Comando de retomada atualizado

Continue Lyravoxen Android em https://github.com/jabesguitar/Lyravoxen, branch `feature/android-foundation`. Leia `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md` e `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`. Verifique primeiro CI #365: https://github.com/jabesguitar/Lyravoxen/actions/runs/47380333362, SHA `f5cfdd91cf22fbf26309737476711079a8d82645`. O lote atual integra Pedidos e Biblioteca Offline no desktop externo por comandos tipados e bufferizados, reaproveitando `prepareRequestAsNext` com ACK exato, `addRequestToQueue`, `openRequest`, `saveDirectAudio`, `playOfflineCopy` e `removeOfflineCopy`; também adapta o cache de ícones ao perfil/concorrência. Se CI passar, continue ampliando navegação por teclado/mouse e finalize validação; se falhar, corrija a causa real. Preserve um único LocalAudioService/MediaSession/ExoPlayer, não toque em `main`, trabalhe em lotes grandes e não declare progresso sem testes. Meta mínima: +5 p.p. funcionais reais nesta conversa; global segue 42% até critérios aprovados. Atualize os registros e deixe novo comando ao encerrar.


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


## COMANDO GERAL DEFINITIVO — META MÍNIMA REAL DE +5 P.P. EM TODA CONVERSA

Copie este comando integralmente ao iniciar qualquer nova conversa de trabalho. Ele é uma regra operacional obrigatória e prevalece sobre instruções antigas que chamem +5 p.p. de tentativa ou mera meta desejada:

```text
CONTINUE O LYRAVOXEN ANDROID EXATAMENTE DO ESTADO REGISTRADO NO GITHUB.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation

CONTINUIDADE:
- Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos de continuidade, roadmap, métrica, build index, feature parity, arquitetura e testes.
- Confirme HEAD, commits, Actions, logs, relatórios e artefatos reais antes de alterar código.
- Continue da primeira pendência verdadeira. Não recomece, não repita tarefas aprovadas sem causa e não descarte decisões anteriores.

REGRA CENTRAL — +5,00 P.P. FUNCIONAIS REAIS POR CONVERSA:
- A conversa só pode ser considerada concluída quando entregar no mínimo +5,00 pontos percentuais de progresso funcional global líquido, real, comprovado e validado.
- NÃO é tentativa, desejo, previsão, intenção ou meta opcional. É o mínimo obrigatório de entrega por conversa.
- No início, calcule o conjunto de critérios funcionais pendentes que permita alcançar pelo menos +5 p.p.; trabalhe em lotes verticais completos e integrados, não em pequenas entregas isoladas.
- Continue implementando, testando, corrigindo falhas reais e executando a CI completa até os critérios de aceite aprovados totalizarem >=5,00 p.p. líquidos.
- Só conte funcionalidade integrada e validada conforme o roadmap, com testes e evidências. Documentação, pesquisa, commits, compilação isolada, correção de CI e quantidade de testes não geram pontos funcionais por si sós.
- Calcule pela fórmula ponderada oficial; não invente, arredonde, conte duas vezes, altere pesos nem dê crédito a funcionalidade parcial.
- Se bloqueio externo comprovado impedir atingir 5 p.p., declare expressamente META NÃO CUMPRIDA, mostre o ganho menor real, evidências e ação concreta para desbloquear. Não diga que cumpriu e não fabrique números. Continue todo o trabalho independente ainda executável; deixe a pendência aberta.
- O relatório final deve mostrar percentual inicial e final, critérios aceitos, cálculo líquido, commits, CI, contagens de testes, APK/hash quando gerado, bloqueios e próximo lote. Nunca afirmar cumprimento sem >=5,00 p.p. validados.

EXECUÇÃO:
- Trabalhe em lotes grandes, coesos, com decisões técnicas reversíveis tomadas sem aprovações redundantes.
- Agrupe mudanças em commit atômico; aguarde CI completa antes de outro commit Android que possa cancelar a execução.
- Reaproveite arquitetura existente; não duplique player, MediaSession, fila ou stores.
- Preserve todos os fluxos e dados: áudio, letras/sincronização, Bíblia, projeção, fila, Pedidos/ACKs, Biblioteca Offline, controles e desempenho.

RESTRIÇÕES:
- Somente Android APK, minSdk 23, branch feature/android-foundation.
- Não tocar main, não fazer merge, não trabalhar na versão Windows/PC.
- Não usar serviços/APIs pagos, root ou Shizuku obrigatório.
- Não remover testes/gates para fazer CI passar.
- Não declarar HDMI, USB-C, DeX ou compatibilidade OEM homologados sem teste físico.

AO ENCERRAR:
- Atualize os registros de continuidade no GitHub com resultados verdadeiros.
- Deixe o próximo comando completo para a conversa seguinte.
- Se o ganho confirmado for menor que +5,00 p.p., registre META MÍNIMA NÃO CUMPRIDA; não encerre como entrega concluída.

BASE DE PROGRESSO: consultar o último valor efetivamente reconciliado nos documentos e na CI; não presumir que um número antigo continua válido.

PRIMEIRA AÇÃO DESTA RETOMADA: verificar a última CI e o último commit de código registrados no checkpoint, resolver o gate pendente e prosseguir no lote funcional suficiente para alcançar +5,00 p.p. reais.
```


---

## RETOMADA CANÔNICA — ESTADO MAIS RECENTE APÓS CI #365 (04/12/2026)

Copie o comando abaixo integralmente na próxima conversa:

```text
CONTINUE O LYRAVOXEN ANDROID EXATAMENTE DO ESTADO REGISTRADO NO GITHUB.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/android-foundation
Progresso global funcional atual: 42%.
Ganho funcional validado nesta conversa: 0,00 p.p.
CI mais recente fechada: #365, run 47380333362, SHA f5cfdd91cf22fbf26309737476711079a8d82645 — FAILURE (35/37 instrumentados, duas falhas).
Commits posteriores ainda aguardando CI conhecida: 2bdd7a5e618f5830e6b71bc5206d2d35af64b7e1; 6e5798e598c9bb595913b0746a5283f5669d7691; 5d1cddba6a040897fabd3b1423fdb08d6302e7ff.

REGRA OBRIGATÓRIA POR CONVERSA:
META MÍNIMA OBRIGATÓRIA: +5,00 PONTOS PERCENTUAIS FUNCIONAIS GLOBAIS REAIS, LÍQUIDOS E VALIDADOS. Não é tentativa nem previsão. Trabalhe em lotes completos até os critérios aceitos totalizarem pelo menos +5,00 p.p. pela fórmula oficial. Documentação, pesquisa, commits, compilação isolada e correções de infraestrutura não contam. Não invente, arredonde ou conte duas vezes. Se bloqueio comprovado impedir a meta, declare META MÍNIMA NÃO CUMPRIDA, informe ganho real e ação de desbloqueio; não declare sucesso.

PRIMEIRA AÇÃO:
1. Consultar HEAD remoto atual de feature/android-foundation e Actions para commit 5d1cddba6a040897fabd3b1423fdb08d6302e7ff. A busca de runs por push pode retornar vazia: confirmar branch head e Actions list antes de concluir.
2. Se a CI da correção de foco/barramento estiver em andamento, aguardar a execução completa. Não empilhar commits de Android nem cancelar CI.
3. Corrigir as falhas reais:
   - Foco do item Letras e ativação Enter, preservando assertions.
   - SaveRequestOffline no desktop externo e consumidor process-scoped; provar callback, Channel e efeito real, com MainActivity STOPPED/recriada, sem remover pedido antes de ACK e sem perder arquivo.
4. Entregar teste end-to-end de Pedidos + Biblioteca Offline com preservação de ACK e integridade HTTPS/MIME/SHA/TTL, e validar adaptação do cache por perfil runtime. Agrupar um lote atômico e só contabilizar critérios após CI verde.
5. Depois, executar lote funcional P1/P0 adicional para alcançar >=+5 p.p. sem sobreposição; global fica em 42% até aceite.

LEITURA OBRIGATÓRIA:
RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md, docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md e docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md.

RESTRIÇÕES:
Somente Android APK, minSdk 23, feature/android-foundation; não tocar main, não fazer merge, não desenvolver Windows/PC; sem APIs pagas, root ou Shizuku obrigatório; preservar único LocalAudioService/MediaSession/ExoPlayer, fila, letras, Bíblia, projeção, Pedidos/ACKs, Biblioteca Offline e controles; não remover testes/gates; não declarar homologação física HDMI/USB-C/DeX/OEM sem aparelho, SKU, cabo e monitor realmente testados.

EXECUÇÃO E FECHAMENTO:
Trabalhar em lotes verticais, evitar retrabalho e cancelar builds, corrigir logs reais, executar unit tests/instrumentação/CI completa e coletar APK/tamanho/SHA quando existir. Atualizar checkpoint, memória cronológica, roadmap, build index, parity, test plan e comando. Mostrar percentual global inicial/final, critérios aceitos, cálculo líquido, testes, run, APK, bloqueios e próximo lote. Só declarar meta cumprida com >=5,00 p.p. validados.
```


---

## COMANDO DE RETOMADA MAIS RECENTE — 04/12/2026 — CI #369

Copie integralmente:

```text
CONTINUE O LYRAVOXEN ANDROID EXATAMENTE DO ESTADO REGISTRADO NO GITHUB.
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD: 2b12bba9774b75588c94118430e30d70e99c3858
Progresso global validado: 42%.
Ganho funcional validado nesta conversa até agora: 0,00 p.p.
META MÍNIMA OBRIGATÓRIA DE CADA CONVERSA: +5,00 P.P. FUNCIONAIS REAIS, LÍQUIDOS E VALIDADOS. Não é tentativa nem previsão. Planeje lotes verticais suficientes; continue implementando, testando, corrigindo e validando até ≥5,00 p.p. pela fórmula oficial. Não conte documentação, pesquisa, commits, compilação isolada, correções de CI ou testes apenas adicionados. Não fabrique, arredonde nem conte duas vezes. Se bloqueio comprovado impedir atingir +5, declare META MÍNIMA NÃO CUMPRIDA e preserve pendência.

PRIMEIRA AÇÃO:
1. Verificar CI #369: https://github.com/jabesguitar/Lyravoxen/actions/runs/47383372414 no SHA 2b12bba9774b75588c94118430e30d70e99c3858.
2. Se ainda ativa, aguardar a execução completa; não fazer push Android concorrente.
3. Se falhar, ler logs de compilação/testes e corrigir só o novo erro real. Se passar, verificar testes instrumentados, artefatos e APK.
4. Confirmar: foco do rail com RequestFocus + Enter; teste de callback SaveRequestOffline (quatro comandos); teste de entrega do ActionBus; fluxo real MainActivity STOPPED/recriada; ACK de pedidos, arquivo offline, MIME/SHA/TTL; Start search; cache adaptativo.
5. Se o teste de SaveRequestOffline ainda falhar, inspecionar UI bounds/semantics e callback real; nunca remover a assertion nem o gate. Fazer um commit atômico depois da CI e executar novamente.
6. Atualizar a métrica apenas com critérios funcionais não sobrepostos e aceitos. O global não sobe por import, layout, documentação ou testes; continua 42% até aceite real. Os pesos atuais 40/35/15/10 são por fase e as faixas estimadas não são pesos fixos; reconciliar critérios numerados antes de cálculo.

RESTRIÇÕES:
Somente Android APK, minSdk 23, branch feature/android-foundation. Não tocar main, não fazer merge, não trabalhar em Windows/PC. Sem APIs pagas, root ou Shizuku obrigatório. Não remover testes/gates. Preservar uma única LocalAudioService/MediaSession/ExoPlayer e os fluxos áudio, fila, letras/sincronização, Bíblia, projeção, Pedidos/ACKs, Biblioteca Offline e controles. Sem declarar HDMI/USB-C/DeX/OEM homologados sem teste físico.

LEITURA:
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md e docs/ANDROID_FUNCTIONAL_TEST_PLAN.md.

EXECUÇÃO:
Lotes grandes, atômicos; não cancelar CI com commits concorrentes. Continuar além de pequenas correções. Registrar cada falha, solução, commit, status dos testes, APK/tamanho/SHA quando gerado e próximo lote. Fechar esta conversa apenas com +5,00 p.p. ou declarar explicitamente meta não cumprida.
```

 
## ESTADO DE FECHAMENTO MAIS RECENTE — 04/12/2026

- Global: 42%; ganho funcional desta conversa: 0,00 p.p.
- **META MÍNIMA DESTA CONVERSA NÃO CUMPRIDA.**
- HEAD remoto `feature/android-foundation`: `3722f6864406db5e9c5704748586be9d1a68102b`.
- Código em validação: `2b12bba9774b75588c94118430e30d70e99c3858`.
- CI #369 run `47383372414`: in_progress na compilação `:app:compileDebugKotlin`, ainda sem testes instrumentados/APK.
- Primeira ação: verificar https://github.com/jabesguitar/Lyravoxen/actions/runs/47383372414, esperar gate completo, examinar logs/XML/artifacts, corrigir apenas falhas reais e não empilhar commits enquanto CI roda.
- Persistem os dois critérios de #365: keyboard focus RequestFocus+Enter e SaveRequestOffline callback; #368 esclareceu import ausente `focusable`, corrigido em #369.
- Exigir prova end-to-end de ação Requests/Offline e MainActivity STOPPED/recriada, preservando ACK/inbox e integridade do arquivo. Depois finalizar critérios P0/P1 suficientes para no mínimo +5 p.p. calculados com pesos fixos e não sobrepostos.


## ADENDO DE CONTINUIDADE — #369 COMPILE GREEN / INSTRUMENTAÇÃO ATIVA

- CI #369 / run `47383372414`, código `2b12bba9774b75588c94118430e30d70e99c3858`: compilação Kotlin/Compose passou; KVM/TCG passou; instrumentação no emulador secundário segue em execução; APK pendente.
- Não fazer push de código enquanto o run estiver ativo (workflow cancela execução anterior por concurrency).
- Auditoria adicional identificou race no MainActivity: collector de comandos e carga inicial Requests/Offline são LaunchedEffects independentes. Comandos que chegam antes de requests/offline carregarem podem ser descartados como não encontrados. Próximo lote após #369 deve introduzir gate de prontidão para Requests e Offline, com testes de comando recebido durante load e recriação da Activity. Manter inbox/ACK e arquivo offline.
- Global permanece 42%; ganho funcional aceito nesta conversa permanece 0,00 p.p. A meta +5,00 p.p. não está cumprida.


## ADENDO MAIS RECENTE — 04/12/2026 — CI #371

- Código: `76a0ad206919149ca2ce4975dbef8e54917921c5`.
- Run #371: `47385263059`, recém-iniciada.
- #369 passou 37/38 instrumentados; única falha foi Enter sem acionar seleção após foco. #370 falhou na compilação por falta dos imports `KeyEvent.type` e `KeyEvent.key`.
- #371 corrige imports, adiciona readiness gate para comandos Requests/Offline e dois testes unitários. Aguardar CI integral.
- Global continua 42%; ganho validado desta conversa 0,00 p.p.; meta +5,00 p.p. ainda pendente.
- Próxima ação: acompanhar #371, corrigir logs reais, validar foco/Enter, readiness, Requests/Offline e APK; só depois selecionar próximo lote funcional P0/P1.


## CHECKPOINT ANDROID — 04/12/2026 — SHA 8D8C5EC — CI #373

- Implementação offline: `OfflineRequestStore` verifica tamanho e SHA-256 do arquivo real em streaming (64 KB) antes de listá-lo/reutilizá-lo. Falhas geram `storageWarning()` e preservam arquivo/índice. Três testes instrumentados adicionados (arquivo alterado de tamanho, adulteração same-size e backup íntegro).
- Lifecycle externo: `ExternalDesktopActivity` cria o `FrameHealthMonitor` apenas após `onStart` e Window pronta; inicialização idempotente, callback cancelável, stop/retomada seguros e limpeza em `onDestroy`.
- CI #373 / run 47389764407 / SHA `8d8c5ecb80b88625f7001a271ec6764a6800cd5c`: setup de checkout/JDK17/SDK/emulator/Gradle concluído; compilação Kotlin/Compose em andamento na última consulta; instrumentação, APK e relatórios pendentes. CI #372 cancelada por push seguinte, não classificar como falha.
- Gate anterior #371: 37/38 instrumentados; falha no início do monitor da Activity externa. #373 é a validação específica do fix.
- Progresso global continua 42,00%; P0/P1/P2/P3 57/45/23/0; pesos 40/35/15/10. Ganho funcional aceito ainda 0,00 p.p. até validação integral e reconciliação de critérios. Sem mudança de pesos.
- Próximos testes: compilar produção/unitários, instrumentar lifecycle e integridade, verificar XMLs, gerar APK e hash; depois testar preservação de arquivo adulterado durante purge/substituição e integração real de Pedidos/Offline/ACK.
- Restrições permanentes: Android APK, branch feature/android-foundation, minSdk 23; não tocar main/Windows; sem APIs pagas/root/Shizuku; uma LocalAudioService/MediaSession/ExoPlayer; sem homologação física inventada.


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


## Comando de retomada obrigatório — estado pós-CI #374

Retome Lyravoxen Android no repositório https://github.com/jabesguitar/Lyravoxen, branch exclusiva `feature/android-foundation`. Confirme o HEAD e Actions. CI #374 / run `47391488587` falhou: compilação Kotlin/Compose OK, 41/43 instrumentados aprovados, 2 falharam por fixture; APK não produzido. Correções: SHA válido no fixture CleanupWorker commit `2bb531f6ea1430cabf6165996c0ffc07b1afaf92`; nome URI corrigido commit `e445bdf7030b3fd4d205955060bdccca0e0c1129`. CI #376 / run `47393404902` valida SHA `e445bdf7030b3fd4d205955060bdccca0e0c1129` e estava em andamento; consultar primeiro, sem novo push enquanto ativa.

Depois da CI, inspecionar XMLs, contagem completa, failures/errors/skipped, relatórios e APK com tamanho/SHA. Avançar em lote para readiness robusto: não marcar Requests/Offline ready se store falhar; preservar comandos e permitir retry/erro recuperável; provar MainActivity STOPPED/recriada sem perda/duplicação; manter ACK positivo exato para remover inbox; salvar áudio real e validar tamanho/SHA/TTL; reproduzir apenas após `findAny` confirmar integridade; validar Remove/Refresh no store e MediaController já existente. Não duplicar LocalAudioService, MediaSession, ExoPlayer, fila ou stores.

**META MÍNIMA OBRIGATÓRIA DE CADA CONVERSA: +5,00 PONTOS PERCENTUAIS FUNCIONAIS GLOBAIS REAIS, LÍQUIDOS E VALIDADOS.** Planejar e executar trabalho suficiente para alcançar ou ultrapassar esse ganho. Não contar documentação, pesquisa, commits, testes adicionados, compilação ou correção de infraestrutura. Não inventar, arredondar ou contar duas vezes. Global oficial 42,00%; P0/P1/P2/P3 57/45/23/0; pesos de fase 40/35/15/10. A métrica ainda não define pesos fixos por critério individual; reconciliar critérios não sobrepostos antes de alterar o percentual. Se a meta não for validada, declarar `META MÍNIMA NÃO CUMPRIDA` e registrar evidência/bloqueio.

Restrições: Android APK apenas; minSdk 23; não tocar `main`, não fazer merge, sem Windows, APIs pagas, root ou Shizuku; compatibilidade com aparelhos modestos; API26+ Activity externa e API23–25 Presentation fallback; áudio único e módulos existentes preservados; sem alegar HDMI/USB-C/DP Alt Mode/DeX físico sem ensaio real.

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

Na próxima execução, após CI #376, implementar também os três bloqueadores identificados: parsing estrito da inbox local, readiness seguro para falha do índice Offline e revalidação SHA em `playOfflineCopy`. Adicionar testes de preservação de bytes e não descarte de comandos. Não enviar novo código enquanto #376 estiver ativa.

## Auditoria de consumidores e cancelamento — 04/12/2026

- `MainActivity.syncCloudRequests()` executa `requestStore.merge(batch)`, `setCloudVersion()` e `all()` dentro do ramo `onSuccess` do `Result.fold`; exceções do armazenamento local podem escapar do callback e encerrar a coroutine sem mensagem consistente. Tratar falha local de persistência separadamente da falha de rede e nunca avançar `cloud_version` se merge não for persistido.
- `removeRequest()` envolve apenas `requestStore.remove()` no `runCatching`; o `requestStore.all()` executado dentro de `onSuccess` também pode lançar fora desse `runCatching`. A atualização da UI deve ser transacional/segura e refletir apenas persistência confirmada.
- `ExternalDesktopActionBus` usa `Channel.UNLIMITED` process-scoped. O buffer retém comandos ainda não recebidos enquanto o collector não existe, mas depois de o collector receber e iniciar handlers com `rememberCoroutineScope().launch`, uma STOPPED/recriação pode cancelar o trabalho sem re-enfileirar o comando. O lote P1 deve cobrir o intervalo receive→ACK/resultado, com envelope de comando e conclusão idempotente/retry ou mecanismo equivalente, sem duplicar efeitos.
- Não confundir fila em memória com persistência durável: processo morto pode perder comandos; documentar a garantia pretendida e usar armazenamento durável somente se o requisito de sobrevivência a process death for aceito no escopo. A exigência atual explicitamente cobre Activity STOPPED/recriada; testar esse cenário separadamente.
- CI #376 segue `in_progress` na última consulta, run `47393404902`, SHA de código `e445bdf7030b3fd4d205955060bdccca0e0c1129`. Compilação e setup do emulador passaram; etapa 9 instrumentada continua ativa; APK ainda pendente; logs/artifacts não disponíveis enquanto ativa. Não enviar commit Android até fechar.
- Nenhum progresso funcional é creditado por esta auditoria. Global oficial 42,00%, ganho aceito 0,00 p.p.; meta obrigatória +5,00 p.p. continua não cumprida nesta conversa.

Na implementação, também tratar exceções locais em `syncCloudRequests()` e `removeRequest()`, sem avançar cloud_version em falha de persistência. Auditar o intervalo entre `Channel.receive` e conclusão do handler: a fila em memória não basta se a coroutine `rememberCoroutineScope` for cancelada após o comando ter sido recebido. Cobrir STOPPED/recriada e documentar separadamente process death.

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


## Regra operacional adicional — lotes e ACK (04/12/2026)

Trabalhar em lotes funcionais integrados, preferencialmente dois por ciclo. Para comandos externos, o ACK só pode ocorrer após o Job do handler concluir; se a Activity for cancelada antes da conclusão, liberar o envelope para nova reivindicação. A entrega é at-least-once apenas durante a vida do processo; não afirmar durabilidade após process death nem exatamente-uma-vez para efeitos remotos sem idempotência no servidor. Para biblioteca offline, toda gravação/importação/remoção deve envolver leitura estrita, tratamento de falhas e finally para limpar offlineBusyId; preservar bytes se a persistência do índice falhar.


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
Retomada: verificar primeiro CI #397, inspecionar todos os XMLs e APK/hash, corrigir falhas, depois contabilizar DesktopRepository. Não repetir etapas P1-06/#395 ou #396.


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
Retomar pela CI #399. Inspecionar 24 XMLs unitários e test-result.textproto instrumentado, APK e SHA-256. Não repetir validações #395/#398. Não fazer push Android enquanto #399 ativa.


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


---

# COMANDO DE RETOMADA ATUALIZADO — 04/12/2026 — P1-03/P1-04 e CI #417

Copie este bloco integralmente no próximo chat. Ele substitui os estados antigos acima quando houver divergência.

Continue o repositório https://github.com/jabesguitar/Lyravoxen na branch `feature/android-foundation`, exclusivamente Android APK.

1. Antes de alterar código, confirme o HEAD remoto, leia `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md`, `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`, `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md` e este comando.
2. Restrições: não alterar `main`, não fazer merge, não tocar no projeto Windows, não usar API/serviço pago, root ou Shizuku obrigatório. Manter minSdk 23, aparelhos antigos/modestos e APK leve. Usar JDK17, Compose/Material3 e Media3 1.11.1.
3. Preservar uma única LocalAudioService/MediaSession/ExoPlayer. Não criar player duplicado. Segredos/PIN continuam no Android Keystore; não colocar credenciais em snapshots/logs.
4. Progresso global oficial: **53,75%**. Base do ciclo: 51,50%; Remote Control externo / DEX-030 validado por CI #411: +2,25 p.p. Piso obrigatório desta conversa: +5,00 p.p., meta 56,50%; faltam 2,75 p.p. Buscar +7 a +10 p.p. se os critérios permitirem. Não inventar nem creditar implementação parcial.
5. CI #411 SUCCESS: run `47432183683`, SHA `8be3db5d9b9a79c05c944b84ad1501e63dd42767`; 139 unitários + 60 instrumentados = 199/199. APK artifact `15892149520`, interno 17.600.975 bytes, SHA-256 `dafc19cdb96906e968a02f8606b48011283bdcb77e3d457364ae4c1bf2647b2a`.
6. Último commit de código conhecido `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`. CI #417 / run `47459288843`: compile passou; instrumentação ainda precisa ser conferida. #416 falhou porque o teste comparava display ID 2 com sessão real no ID 3. #417 corrige o teste para acompanhar o ID ativo real. Primeiro feche #417, inspecione todos os XMLs e artefatos.
7. Depois de #417, integrar o lote preparado P1-03/P1-04, se os blobs ainda estiverem acessíveis ou recriar os patches a partir do HEAD:
   - P1-03 (+2,25 p.p. pré-registrados): marcação temporal por bloco, sincronização automática com o relógio MediaController, antecipação 0–3 s, persistência em SavedSong, compatibilidade JSON legado e UI de marcar/limpar tempos. Limpar cues quando a letra for editada.
   - P1-04 (+2,25 p.p. pré-registrados): fila adicionar/remover/reordenar, anterior/próxima, repeat/auto-advance e restauração após processo. Política de restauração deve selecionar faixa/posição salva; se faixa não existir, iniciar no primeiro item e não retomar automaticamente.
   - Blobs preparados no GitHub (não integrados à branch): MainActivity `b71ef85a1246d5b23dffa36cad8e94e3b7ec3b1b`; AndroidLibraryStore `9583a5c666f175634814e496e44cdf5c0dfcaba7`; AndroidLibraryStoreInstrumentedTest `28a38bb28b72ba27b28d14010e2cc9df2aa393e5`; LyricTimingPolicy `1d8cb29580a929051a8bba1553416b50b669c953`; LyricTimingPolicyTest `a708bd2f44a650a961f77f8b367d11680bcc3164`; AudioQueueRestorePolicy `dd7f70a41a2b9df8d723b5d753c314426664e572`; AudioQueueRestorePolicyTest `5acecb520c3742d311f5f59d821de74519f788bb`.
8. Não fazer push de código enquanto uma CI estiver ativa. Agrupar P1-03/P1-04 num commit vertical, rodar CI integral e corrigir erros reais sem remover testes/asserts.
9. Para crédito: compile verde, todos os XMLs contados, zero failures/errors/skipped, instrumentação aprovada, APK gerado no mesmo SHA e SHA-256 interno conferido. Hardware físico continua pendente; não declarar homologação universal.
10. Ao fim, atualizar no GitHub: RETOMADA_ATUAL, MEMORIA_CONTINUA, métrica, roadmap, build index, paridade, plano funcional e este comando. Deixar próximo comando completo. Continue até o limite útil da conversa; não pare apenas ao atingir +5 p.p.


## Atualização de qualidade — CI #417 verde; cobertura restaurada para #418 — 04/12/2026

- CI #417 / run `47459288843` / SHA `02c89bc3aa5332eab4e0c64cd5572d408af2a4ba`: SUCCESS técnico. XMLs: 132 unitários + 63 instrumentados = 195/195, zero failures/errors/skipped. O teste de display secundário passou após acompanhar o ID real da Activity/controller.
- APK #417 artifact `15906599442`, ZIP 16.942.991 bytes, SHA-256 ZIP `27f3afccb3d71640a09dfdc6caa28f78abbe94aa34d89c21529728924c5f13a9`; APK interno 17.650.127 bytes, SHA-256 `c9ecbe951befabc6f646cadda2da709b8889cf467154c8061565fe38d01f516c`. Reports artifact `15906509878`, ZIP 367.310 bytes, SHA-256 `2b1b7aa250f1bf8b75a8d7e9df4e98ad04e3180363379ccdc1699e4f72a49fe3`.
- Auditoria comparativa detectou redução involuntária da suíte unitária: `ExternalDesktopSessionStoreTest` caiu de 12 para 2 testes porque o arquivo existente foi substituído. #417 não será tratado como gate final de qualidade, apesar do status SUCCESS.
- Correção de cobertura no commit `6e53234f6b7f5e65dd96e036431a1b213ddcd07e`: restaurados os 12 testes originais e adicionados 2 novos casos (liberação do lease de frame ao fechar a Activity correspondente; Activity antiga não pode limpar uma sessão mais nova). A classe agora contém 14 testes.
- CI #418 / run `47460285870` valida o commit de restauração; estado inicial QUEUED. Esperado após restauração: 144 unitários + 63 instrumentados = 207, sujeito à contagem real dos XMLs. APK e hashes ainda pendentes.
- A correção de display está validada em #417, mas o aceite final do conjunto de testes fica condicionado a #418. Não creditar pontos funcionais por correções de teste/CI.
- Progresso funcional oficial permanece **53,75%**. Meta mínima desta conversa **56,50%**; faltam **2,75 p.p.**. P1-03 e P1-04 permanecem pré-registrados em +2,25 p.p. cada, ainda 0,00 creditado.
- Próxima ação: fechar #418 e inspecionar XMLs/APK/hash. Só então integrar os blobs preparados de P1-03/P1-04 em um lote vertical.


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



## ATUALIZAÇÃO DE BUILDS — 05/12/2026 — #422/#423 falharam em testes; #424 em fila

- #422 run `47479689626`, SHA `b65a155f2d1c49429822affd8adf161fafafed14`: compilação/Kotlin + 160 unitários SUCCESS. Instrumentação não compilou por uso de API Compose inexistente `onLast()/onFirst()` no teste novo; APK não gerado.
- #423 run `47480130146`, SHA `0b4f3c0321612d31e36f39eb2a5621c1e702ba7d`: 160/160 unitários; instrumentados 64/65, uma falha, zero errors/skipped. Falha única em `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`: callback de reordenação permaneceu null porque o seletor textual acionou alvo ambíguo/errado. XMLs inspecionados. APK skipped.
- #423 comprovou os instrumentados de persistência de `AndroidLibraryStore` (incluindo folder) e `PreparedNextSongStore`; falha isolada foi o acionamento do botão de mover na UI.
- Correção enviada no commit `7f200eb616a3a14e12a4fa09320dd957faa80d14`: tags semânticas estáveis nos controles Enqueue/MoveUp/MoveDown/Load/Remove; teste usa `onNodeWithTag` e `assertIsEnabled` antes de mover. Nenhuma assertion removida.
- CI #424 run `47480952526`, SHA `7f200eb616a3a14e12a4fa09320dd957faa80d14`: QUEUED na última consulta. Próximo passo é aguardar a execução integral, baixar XMLs e APK/hash.
- Progresso funcional permanece **58,25%**; P1-03 e P1-04 creditados +4,50 p.p. P1-05 +1,50 p.p. e P2-06 +1,00 p.p. ainda 0,00 creditados até #424 SUCCESS + APK.
- P2-06 folders: código de pasta em SavedSong/JSON, input Pasta/playlist, filtros Todas/Sem pasta/pasta; dois testes unitários e round-trip instrumentado foram aprovados na #423. Não creditar até CI completa.
- Potencial combinado pendente: +2,50 p.p.; global potencial 60,75%; ganho potencial desta conversa +7,00 p.p. O mínimo de +5,00 ainda não foi cumprido até validação final.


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



CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO REAL DO GITHUB — NÃO RECOMECE.
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation. Trabalhar somente no APK Android. Não modificar main, não fazer merge, não tocar Windows/PC; minSdk 23; sem root/Shizuku; sem APIs pagas.
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Consulte HEAD real e Actions.
CI #432 run 47519519150 terminou FAILURE: https://github.com/jabesguitar/Lyravoxen/actions/runs/47519519150. SHA testado 2c6628f3d063f0e53be1df7c36cc68a2d1cda82c; HEAD pós-run consultado e76ab4a6b8c14d756f7c153a70e7510338e08afc. 165/165 unitários verdes (31 suítes); 65 instrumentados: 64 PASS, 1 FAIL, 0 errors/skipped. Total: 230 testes, 229 PASS, 1 FAIL.
Falha única: NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands, linha 63: prepared-next-move-down-0 not displayed. O desktop externo externalDesktopFollowsSecondaryDisplayAndHostLifecycle passou. Reports artifact 15932618858; ZIP 436799 bytes; SHA256 c7ba760059f42786104b43586c9ee5e3fb9f4922ce5c14777277d4f610a576a8. APK não gerado (skipped).
Diagnóstico: NextScreen em android/app/src/main/java/com/lyravoxen/android/MainActivity.kt usa Column.verticalScroll externa envolvendo Card da fila e LazyColumn interna heightIn(max=260/310dp). O teste rola cabeçalho externo e depois botão filho; a fila interna não fica garantidamente rolada. Corrigir com LazyListState/semantics e sincronização interna ou simplificar hierarquia. NÃO remover assertions assertIsDisplayed/assertIsEnabled/performClick/Pair(0,1). Não repetir o mesmo performScrollTo sem controlar lista interna.
Clone direto foi bloqueado por DNS nesta sessão; nenhuma correção nem push foi feito. Continuar via acesso GitHub, revisar o arquivo inteiro e aplicar patch real. Não dizer que patch está implementado.
Progresso oficial 58,25%; crédito desta conversa +4,50 p.p. previamente registrado; faltam +0,50 p.p. para +5,00. Nada da #432 conta como avanço funcional. P1-05 fila, P2-06 pastas e P2-05A backup SAF continuam 0,00 crédito até CI integral verde e APK verificável.
Próximo: corrigir causa da rolagem e preservar assertions; executar CI; baixar XMLs e conferir cada teste/contagem; APK do mesmo SHA; registrar tamanho, SHA-256 e artifact ID. Depois prosseguir P2-05A: merge atômico AndroidLibraryStore, SAF CreateDocument/OpenDocument, Dispatchers.IO, referências de áudio URI-only, avisos e testes instrumentados.
Preservar requisitos de ANDROID_USER_REQUIREMENTS_MASTER.md: DeX-like independente/multi-display, USB-C/HDMI/VGA/USB/Ethernet quando suportado, Media3, letras/metadados manuais, fila local, Pedidos/ACK, biblioteca offline, Device Guardian e Freeze Guardian. Compatibilidade com aparelhos antigos deve ser comprovada; minSdk 23.
Atualizar cada ação/erro/correção/teste nos documentos de continuidade. Não contar plano, commit isolado, CI cancelada, testes incompletos ou APK inexistente. Terminar com novo comando integral de retomada.


## Regra permanente — lotes duplos — 05/12/2026

Em toda continuação, avançar em **lotes duplos**: escolher duas tarefas técnicas relacionadas, implementar ambas quando seguro, validar ambas, registrar separadamente o estado de cada uma e agrupar documentação em lote coerente. Não chamar planejamento de progresso. Não fazer push de código enquanto a CI da branch estiver em execução, porque `.github/workflows/android-build.yml` usa `cancel-in-progress: true`. Se uma tarefa depender do resultado da CI, usar o tempo de execução para auditoria somente leitura e preparar o próximo lote sem alterar código.

Estado a consultar primeiro: CI #434 run `47522225981`, SHA `eee1c30b1012573cf1d059b543c0a31cfa643646`, https://github.com/jabesguitar/Lyravoxen/actions/runs/47522225981. Compilação principal/unitária passou; instrumentação estava em andamento; APK ainda não confirmado. Conferir o estado atual antes de qualquer ação.

Próximo lote duplo planejado: (1) merge de backup atômico no `AndroidLibraryStore`; (2) SAF `CreateDocument`/`OpenDocument` com I/O em `Dispatchers.IO`, aviso de áudio URI-only e testes instrumentados. Codec JSON v1 e cinco testes unitários já existem. Pastas/playlists também já estão implementadas e testadas unitariamente; não refazer.

Manter progresso global em 58,25% até validação adicional. Há +4,50 p.p. previamente creditados nesta conversa; faltam +0,50 p.p. reais para a meta mínima de +5,00. Nunca contar commit isolado, CI cancelada, instrumentação parcial, planejamento ou APK ausente.


## Atualização CI #434 e correção #435 — 05/12/2026

CI #434 run 47522225981 terminou FAILURE no teste instrumentado da fila. SHA `eee1c30b1012573cf1d059b543c0a31cfa643646`. XMLs confirmam 31 suítes/165 unitários: 165 PASS, 0 falhas/erros/ignorados; 65 instrumentados: 64 PASS, 1 FAIL, 0 erros/ignorados. Total 230: 229 PASS, 1 FAIL. Falha: `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`, `prepared-next-move-down-0` não exibido após scroll apenas na lista interna. Relatório artifact `15933008958`, 426390 bytes, SHA-256 `dbfdb0b0a0a4e4db448393bc6708b0ee6707547c881adeff1fa36f1733f673d4`. `packageDebug` foi executado durante compilação dos testes, mas etapa oficial assemble/upload APK foi skipped; sem APK publicado.

Correção #435: commit `8fb263225ab13ddbdd81bfe591d6b79596be2a48`, somente teste `NextScreenInstrumentedTest.kt`. Agora chama `performScrollTo()` no nó `prepared-next-list` e `assertIsDisplayed()` para primeiro trazer a LazyColumn para dentro da janela da Column.verticalScroll externa; depois faz scroll interno até cada botão. Nenhuma assertion funcional removida. CI #435 run `47522971285`: IN_PROGRESS na última consulta, compilação principal/unitária em execução. Não fazer push de código até encerrar.

Diagnóstico da falha: a UI de Próxima usa Column verticalScroll externa envolvendo cartão da fila e LazyColumn interna limitada a 260/310dp. Rolagem da lista interna não garantia que o cartão/lista estivesse dentro do viewport externo. A correção testa os dois níveis.

Progresso oficial 58,25%; crédito anterior +4,50 p.p.; faltam +0,50 p.p. reais para meta mínima +5,00. #434 não conta. Após #435, validar XMLs completos e APK do mesmo SHA. Depois executar lote duplo P2-05A: (1) merge atômico em AndroidLibraryStore, leitura estrita para mutações e proteção contra JSON local corrompido; (2) SAF CreateDocument/OpenDocument, I/O em Dispatchers.IO, aviso de áudio URI-only e testes instrumentados. Codec JSON v1 e cinco testes unitários já existem; pastas/playlists já implementadas, não recriar.


## Integridade obrigatória da biblioteca — 05/12/2026

Antes de concluir backup/restore, tornar `all()`, `save()`, `delete()` e `mergeBackup()` estritos diante de JSON local corrompido. Nenhuma mutação pode usar fallback `getOrDefault(emptyList())`. Erro de parse/estrutura/IDs duplicados deve interromper operação e ser mostrado na UI, preservando a string local byte a byte. Testes instrumentados devem provar que salvar, excluir e importar falham sem alterar conteúdo local corrompido; backup inválido também não pode produzir mutação parcial.


## P2-06 — bloqueio de edição sem duplicação — 05/12/2026

Antes de creditar pastas/coleções, corrigir identidade de edição: `saveSong()` hoje deriva ID do videoId ou cria `local-${System.currentTimeMillis()}`; ao carregar uma música sem URL e salvá-la após editar a pasta, pode criar duplicata. Guardar ID da música carregada (`editingSavedSongId`), reutilizar ao salvar, e limpar apenas ao iniciar explicitamente uma música nova. Adicionar instrumentado que carrega música sem URL, altera pasta, salva, reabre store e confirma mesmo ID, um único registro e pasta atualizada; também cobrir música com URL. Política/filtros de pastas existentes não devem ser refeitos. P2-06 permanece sem crédito até esse critério e CI/APK verdes.


## RESULTADO VALIDADO — CI #435 SUCCESS — 05/12/2026

- Run #435: https://github.com/jabesguitar/Lyravoxen/actions/runs/47522971285 — SUCCESS integral.
- SHA efetivamente testado: `8fb263225ab13ddbdd81bfe591d6b79596be2a48` (branch `feature/android-foundation`). Commits documentais posteriores não alteraram o código testado.
- XMLs: 31 suítes unitárias, **165/165 PASS**, 0 failures/errors/skipped; 16 suítes instrumentadas, **65/65 PASS**, 0 failures/errors/skipped. Total **230/230 PASS**.
- `NextScreenInstrumentedTest.localNextQueueUiSupportsManualEnqueueLoadMoveAndRemoveWithoutWindowsCommands`: 1/1 PASS. O teste primeiro traz `prepared-next-list` ao viewport externo com `performScrollTo()` e `assertIsDisplayed()`, depois rola a LazyColumn interna para mover/carregar/remover. A falha #434 foi corrigida sem remover assertions.
- APK artifact ID `15934850109`; arquivo ZIP 17.004.000 bytes; digest SHA-256 do ZIP `a8f94bc36d2db6efdd2cffcdcd25422eea84dce2104e1e7aef77825182d53f46`. APK interno `app-debug.apk`: **17.699.274 bytes**, SHA-256 `b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec`.
- Reports artifact ID `15934895099`; 554.220 bytes; SHA-256 `8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227`.
- **P1-05 fila local aprovada e creditada: +1,50 p.p.** Enqueue/load/move/remove UI, metadados manuais, persistência e política passaram no gate integral + APK. Progresso global sobe de 58,25% para **59,75%**. Crédito nesta conversa passa de +4,50 para **+6,00 p.p.**, superando a meta mínima de +5,00 em +1,00 p.p.
- **P2-06 pastas permanece 0,00 crédito** apesar de filtro/persistência passarem: auditoria encontrou que salvar música local sem URL após carregar pode criar ID novo e duplicar registro. Corrigir `editingSavedSongId`, oferecer ação explícita de nova música e testar edição com/sem URL antes de creditar +1,00.
- **P2-05A backup/restore permanece 0,00**: codec JSON v1 e cinco unitários existem; falta integração segura no store, SAF e testes. Leitura permissiva atual precisa ser eliminada de todos os caminhos de mutação (`all/save/delete/mergeBackup`) ou substituída por erro explícito; JSON local corrompido não pode virar lista vazia nem ser sobrescrito.
- Endurecimento adicional pendente: `PreparedNextSongStore.readAll()` também usa fallback `emptyList()` em mutações; criar leitura estrita e testes de preservação bruta em lote posterior, sem misturar com a CI já concluída.


## COMANDO DE RETOMADA ATUAL — após CI #435 SUCCESS — 05/12/2026

```text
CONTINUE LYRAVOXEN ANDROID A PARTIR DO HEAD REAL DO GITHUB — NÃO RECOMECE.
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD documental atual: f4101a3b8abdd2b6cc7817e9a235a91d30d75c1d
Último SHA de código validado: 8fb263225ab13ddbdd81bfe591d6b79596be2a48

PRIMEIRO: leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md e docs/ANDROID_USER_REQUIREMENTS_MASTER.md. Confirme HEAD e Actions antes de qualquer alteração.

CI #435 SUCCESS: https://github.com/jabesguitar/Lyravoxen/actions/runs/47522971285
165/165 unitários + 65/65 instrumentados = 230/230 PASS, zero failures/errors/skipped. P1-05 fila local validada e creditada +1,50 p.p. APK artifact ID 15934850109; APK app-debug.apk 17.699.274 bytes; SHA256 b78b84206ddb8785190682e2c43eb8d8c8a423108c33afa3b36ecfbca1b6a0ec. Reports artifact ID 15934895099; SHA256 8211cd0cc0e6725145f2fb5094f41c79e9ba0865d45bf25c2d4e1961f96ec227. O APK contém classes.dex, Manifest, recursos e bibliotecas arm64-v8a/armeabi-v7a/x86/x86_64. O usuário recebeu link direto ao APK nesta conversa.

PROGRESSO: global 59,75%; nesta conversa +6,00 p.p. (4,50 p.p. prévios +1,50 P1-05); meta mínima +5,00 p.p. cumprida e superada em 1,00. Não creditar P2-06 ou P2-05A ainda.

PRÓXIMO LOTE DUPLO P2-06:
1) Corrigir identidade da música carregada: `loadSavedSong(song)` deve guardar `editingSavedSongId`; `saveSong()` reutiliza esse ID mesmo quando URL está vazia ou muda. Adicionar ação explícita “Nova música” que limpa o ID e os campos necessários.
2) Adicionar testes instrumentados para editar música local sem URL e com URL: mesmo ID, apenas um registro, pasta atualizada e metadados preservados. P2-06 vale +1,00 p.p. potencial, ainda 0,00 até CI integral + APK.

PRÓXIMO LOTE DUPLO P2-05A:
1) Integrar LibraryBackupCodec ao AndroidLibraryStore com `exportBackup`/`mergeBackup`, Mutex e Dispatchers.IO. Leitura estrita em all/save/delete/mergeBackup; nunca usar fallback `getOrDefault(emptyList())` para mutação. JSON local corrompido deve abortar e preservar conteúdo bruto byte a byte.
2) Integrar SAF CreateDocument/OpenDocument, JSON MIME, leitura/escrita em IO, validação antes da gravação, UI de status, aviso de áudio somente por URI; testar cancelamento, arquivo inválido, merge e ausência de perda de dados.
Codec JSON v1 e cinco unitários já existem. Acrescentar teste de timestamp igual (local vence) e instrumentados de store/SAF. P2-05A +1,50 p.p. potencial, 0,00 creditado.

ENDURECIMENTO FUTURO P1-05: PreparedNextSongStore.readAll também usa fallback emptyList nas mutações enqueue/remove/move; adicionar leitura estrita e testes preservando JSON bruto corrompido, em lote separado.

REGRAS: executar em lotes duplos de duas tarefas relacionadas; validar separadamente. Não modificar main, não fazer merge, não tocar Windows/PC; somente APK Android; minSdk 23; sem root/Shizuku e sem APIs pagas. Não fazer push enquanto CI da branch estiver ativa. Não contar plano/commit sem CI e APK como progresso. Atualizar GitHub com commits confirmados e deixar novo comando de retomada no final.
```


## CI #436 em andamento — identidade de edição P2-06 — 05/12/2026

Commit de código `983cb7062a8ad25e85ec0b7793704ae3bb5140d3` adiciona `SavedSongIdentityPolicy`, estado `editingSavedSongId`, ação `Nova música`, quatro testes unitários de identidade e teste instrumentado que edita música local sem URL mantendo um único ID e atualizando pasta. CI #436 run `47524083268` está IN_PROGRESS no SHA acima; não fazer push de código até terminar.

Auditoria pós-commit encontrou mais um caso que precisa ser coberto antes de aceitar P2-06: `loadPreparedNextSong(song)` (MainActivity.kt, perto da linha 1255) preenche uma nova música da fila, mas ainda não limpa `editingSavedSongId`. Se o usuário carregar uma música salva para edição e, em seguida, carregar outra da fila Próxima, o próximo salvamento pode sobrescrever a música antiga. Corrigir após #436 terminar, adicionando `editingSavedSongId = null` em `loadPreparedNextSong`, e teste que prova que carregar item preparado abandona o modo edição anterior. `startNewSong()` já limpa o ID explicitamente. Não creditar P2-06 até validar ambos os caminhos.


## Caso adicional do estado de edição — exclusão da música carregada — 05/12/2026

Na próxima correção de estado P2-06, cobrir também `deleteSavedSong(song)`: se `editingSavedSongId == song.id`, limpar o modo de edição e o formulário (reutilizar `startNewSong()` após exclusão confirmada). Caso contrário, salvar depois de excluir pode recriar involuntariamente a música removida. Teste obrigatório: carregar música A, excluir A, iniciar/salvar música nova B e confirmar que A não reaparece nem é sobrescrita. Corrigir junto com `loadPreparedNextSong` limpando o ID de edição. Não fazer push enquanto CI #436 estiver ativa.




## Continuidade 05/12/2026 — CI #437 e CI #438
CI #437 SUCCESS (run 47527424315, SHA 9a12ade710e89c0f5585eda660916b5553b65ec7): 172 unitários + 68 instrumentados = 240/240. APK 17.715.672 bytes, SHA-256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f. Artefato ID 15936066592; relatórios ID 15936226159.
CI #438 (run 47528324754, SHA a2b87a3e51ca87e9d8866a18194b4743696bd2f9) valida reserva síncrona de ID, trava de save concorrente, geração do rascunho para descartar callbacks obsoletos e limpeza de pasta ao carregar item preparado. No momento do registro, QUEUED; aguardar antes de novo código.
Risco de áudio ainda não resolvido: localAudioUris é usado como fila Media3 e também como SavedSong.audioUris; evitar herança entre músicas sem apagar fila global/arquivos ou interromper reprodução sem decisão arquitetural.
P2-05A: LibraryBackupCodec JSON v1 e cinco testes existem; AndroidLibraryStore.readAll ainda usa fallback emptyList permissivo. Próximo lote deve implementar readAllStrict, exportBackup/mergeBackup, preservação byte a byte do JSON corrompido e SAF CreateDocument/OpenDocument com testes completos. Empate de timestamp preserva local. PreparedNextSongStore permissivo fica em lote separado.
Global oficial 59,75%; crédito desta conversa 0,00 p.p. até novo pacote funcional aprovado. Meta mínima desta conversa +5,00 p.p. reais; não creditar planejamento, documentação ou CI parcial.
Checkpoint compacto e comando de retomada atuais: docs/ANDROID_CHECKPOINT_ATUAL.md e docs/COMANDO_RETOMADA_ATUAL.md.




## Auditoria final de continuidade — CI #437/#438 e save snapshot — 05/12/2026
CI #437 run 47527424315 SUCCESS: 172 unitários + 68 instrumentados = 240/240. APK SHA-256 2c0fffb05c59efde0ce539da4d6cbacf70ca7cbd2a60ca56b4e525fede2be76f; tamanho 17.715.672 bytes; artifact ID 15936066592.
CI #438 run 47528324754 valida o commit a2b87a3e51ca87e9d8866a18194b4743696bd2f9. No checkpoint, instrumentação no emulador secundário ainda estava em execução. Não enviar código até terminar.
Risco adicional: saveSong constrói SavedSong dentro da coroutine; ao trocar rascunho durante a operação, pode ler campos Compose já alterados e gravar dados B sob ID A. Próximo código deve criar snapshot imutável de todos os campos antes de scope.launch. Remover três mensagens de sucesso imediatas após saveSong que mascaram erros/trava.
Risco áudio: localAudioUris é compartilhado por fila Media3 e SavedSong.audioUris; precisa separar fila global da associação por música ou obter decisão explícita antes de limpar/parar fila. Risco de pasta ao carregar item preparado corrigido no commit #438.
P2-05A: AndroidLibraryStore.readAll permissivo com fallback emptyList pode sobrescrever biblioteca corrompida. Implementar readAllStrict, exportBackup/mergeBackup, preservação raw byte a byte, contagem added/updated/unchanged, Mutex/IO, commit verificado e SAF. Codec JSON v1 e cinco testes existentes. PreparedNextSongStore permissivo será endurecido em lote separado.
Global 59,75%; crédito desta conversa 0,00 p.p. até pacote funcional integralmente validado; piso +5,00 p.p. permanece aberto. Comando atual: docs/COMANDO_RETOMADA_ATUAL.md; checkpoint: docs/ANDROID_CHECKPOINT_ATUAL.md.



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


## COMANDO DE RETOMADA ATUAL — 07/12/2026 — PBOX-6R / RUN #903

```text
CONTINUE O PROJETO EXISTENTE LYRAVOXEN ANDROID/DeX EXATAMENTE DO ESTADO REAL DO GITHUB. NÃO RECOMECE, NÃO DESCARTE IMPLEMENTAÇÕES E NÃO REPITA BUILDS APROVADOS SEM NECESSIDADE.

Repo: https://github.com/jabesguitar/Lyravoxen
PR atual: #138 — PBOX-6R — integrate paired PhoneBox local send/receive UI
Branch: feature/android-phonebox-pboxr-transfer-ui-integrated
HEAD corrigido: 46cdaaa386c798c28e5f135b0556e91c7c5bf97a
CI #903: https://github.com/jabesguitar/Lyravoxen/actions/runs/47845631376
Estado da última consulta: IN_PROGRESS. Primeiro consulte o estado final deste run; não envie novo commit de código enquanto estiver ativo.

PR #136 / PBOX-6P/N/M foi aprovada no run #901 (47662747466), SHA a10fe42e9d0d46878675e9b2d1887796290a79c6. PR #138 run #902 (47662855014) falhou apenas na compilação de androidTest: assertDoesNotExist não existe na versão Compose usada. Correção aplicada no SHA acima, trocando as verificações de ausência por onAllNodesWithText(...).assertCountEquals(0), mantendo ambas as assertions. Validar #903 antes de qualquer outra alteração de código.

Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_FUNCTIONAL_TEST_PLAN.md, docs/ANDROID_USER_REQUIREMENTS_MASTER.md e docs/CONTINUITY_AND_QUALITY_PROTOCOL.md. Consulte HEADs, PRs, workflow runs, jobs, logs, relatórios XML, artifacts e hashes diretamente no GitHub; se documento e GitHub divergirem, o estado real do GitHub prevalece.

REGRAS: não alterar main; não fazer merge automático; preservar PRs anteriores e branches empilhadas; não misturar Windows/PC, ArteMica ou quizzes; minSdk 23; targetSdk 35; sem root/Shizuku, sem cleartext, sem downgrade TLS, sem trust-all/TOFU, sem permissões amplas e sem APIs pagas não autorizadas. Não remover assertions ou controles de segurança para tornar CI verde.

REGRA PERMANENTE WINDOWS → DeX, solicitada pelo usuário em 07/12/2026: toda funcionalidade, recurso, fluxo, comportamento ou atualização funcional implementada na versão Windows do Lyravoxen, inclusive mudanças feitas depois da criação do DeX e o recurso chamado pelo usuário de “MyA”, deve também ser portada para a versão Android DeX. A cada atualização Windows, registrar a origem e implementar/testar o equivalente Android/DeX. Não copiar cegamente código Windows; preservar arquitetura Android. O layout desktop DeX já preparado pode e deve continuar se for melhor para monitor, touch, teclado e mouse. Se reutilizar qualquer UI Windows, usar somente o layout novo/atual; o layout antigo está obsoleto e proibido. Esta regra não autoriza modificar agora Windows/main nem fazer merge; executar a paridade nas branches Android/DeX.

PhoneBox: manter pareamento explícito, AndroidKeyStore, mTLS TLS 1.2/1.3, pin SHA-256, peer confirmado, consentimento, listener one-shot IPv4 privado, SAF staging limitado, verificação tamanho/SHA-256, armazenamento interno e recibo positivo antes de Delivered. Arquivo original não pode ser movido/excluído e staging parcial não pode aparecer no catálogo.

Progresso global registrado: 62,25%; não alterar sem pesos oficiais e gates completos. Próximo: fechar #903; corrigir eventual falha; concluir PBOX-6R; avançar lotes DeX de entrada/multi-display/integração; atualizar memória, build index, roadmap, matriz de paridade e novo comando. Não declarar concluído no primeiro CI verde; validar APK, XML, hashes e homologação física aplicável.
```

 
## COMANDO DE RETOMADA — PBOX-6S/T/U — 07/12/2026

```text
CONTINUE LYRAVOXEN ANDROID EXATAMENTE DO ESTADO ATUAL DO GITHUB. NÃO RECOMECE.
Repo: https://github.com/jabesguitar/Lyravoxen
Não alterar main, Windows, ArteMica ou quizzes. Não fazer merge. Manter PRs draft.

PR #138 base PBOX-6R: branch feature/android-phonebox-pboxr-transfer-ui-integrated, HEAD 924ec19e6c3929aaa4061a023cb0f98198b97db8. CI #906 SUCCESS, 481/481, APK SHA-256 7bac7d34de00ada2115c601a1e38b3b21d7c365425559edc3fb504deb3bc6430.
PR #139 PBOX-6S: branch feature/android-phonebox-pbox6s-saf-grants-staging-cleanup, HEAD cf5a181c83debec0c24f675393f914c14d4f4966. Acompanhar CI #908: https://github.com/jabesguitar/Lyravoxen/actions/runs/47851549518. Compile e unit SUCCESS; instrumentação secundária estava IN_PROGRESS; APK/upload pendentes.
CI #907 falhou 355/356 por regex escapada excessivamente; correção enviada no commit cf5a181c... Não remover assertion.

Após #908: se green, baixar XMLs/APK e calcular SHA-256 do APK extraído. Abrir PR draft #140 para PBOX-6T contra branch PR #139: feature/android-phonebox-pbox6t-transfer-recovery-verification, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a. Testar SAF grant policy, metadados IO, races, falha de abertura/escrita, protocolo, symlink e garantir SAF não destrutivo.
Depois de #140 green, abrir PR draft #141 PBOX-6U: feature/android-phonebox-pbox6u-send-cache-lifecycle, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1. Validar limpeza de cache privado em falha mTLS, cancelamento, consentimento e pin ausentes.

Branch documental: feature/android-continuity-pbox6s-20261207. Atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, BUILD_INDEX, FEATURE_PARITY, EXECUTION_QUEUE, PROGRESS_METRIC, COMANDO_RETOMADA e WINDOWS_TO_DEX_PARITY_MATRIX.md; não afirmar que foi atualizado antes do commit.

Regras: SAF nunca apaga documentos do usuário. Só o exporter interno apaga URI temporária criada/rastreada por ele; sweep limitado ao diretório privado, nome .partial reconhecido, filho direto, arquivo regular e sem symlink. Preservar AndroidKeyStore, mTLS TLS1.2/1.3, SHA-256 pinning, pares confirmados, consentimento, IPv4 privado, limites e integrity/receipt. Sem cleartext fallback/trust-all/TOFU/downgrade/root/Shizuku obrigatório/APIs pagas. minSdk23, targetSdk35, compileSdk37.

Progresso global oficial 62,25%; alvo 75,00%; gap 12,75 p.p. Não creditar PBOX-6S/T/U antes dos gates e pesos oficiais. DeX sem percentual aprovado. Regra Windows→DeX: auditar cada feature/change Windows e portar funcionalmente para Android DeX; MyA permanece sem mapeamento literal e não deve ser adivinhado.
```

 
## Estado mais recente de continuidade — 07/12/2026

PR #139 PBOX-6S HEAD cf5a181c83debec0c24f675393f914c14d4f4966, CI #908 run 47851549518 em instrumentação após compile/unit SUCCESS.
PR #140 PBOX-6T HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a, CI #909 run 47853146906 em execução.
PR #141 PBOX-6U HEAD 565c2535a04e58b8a8024de12a87183cc21615f1, CI #910 run 47853194870 queued.
Workflow tem concurrency independente por run; acompanhar todos sem cancelar.
Branch documental feature/android-continuity-pbox6s-20261207. HEAD documental atual d80fc05fdcf187b9773308ce68a1366dbf7bb48c.

 
## Último estado para retomada — 07/12/2026

PR #139 PBOX-6S: CI #908 SUCCESS, 484/484; APK artifact 16075695198, 18,027,907 bytes, SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
PR #140 PBOX-6T: CI #909 run 47853146906; compile/unit success, instrumentação secundária em andamento.
PR #141 PBOX-6U: CI #910 run 47853194870; tentativa 1 falhou antes do compile por resolução transitória do Android Gradle Plugin 9.1.1; retry apenas do job falho (attempt 2) em andamento.
PBOX-6V branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508; teste instrumentado de startup cleanup preparado.
PR #142 documentação draft; branch feature/android-continuity-pbox6s-20261207.

 
## Estado mais recente — 07/12/2026

#139 PBOX-6S: CI #908 SUCCESS 484/484; APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
#140 PBOX-6T: CI #909 compile/unit SUCCESS, instrumentação secondary-display IN_PROGRESS.
#141 PBOX-6U: CI #910 attempt 1 falha ambiental plugin 9.1.1 antes de compile; attempt 2 compile SUCCESS, instrumentação IN_PROGRESS.
#143 PBOX-6V: branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508; CI #911 run 47854729249 queued.
#142 docs: branch feature/android-continuity-pbox6s-20261207; HEAD documental 60600e1ae97d2df79fe036769aa6b132a7ae2d92.

 
## Estado mais recente — 07/12/2026

#139 PBOX-6S CI #908 SUCCESS 484/484; APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
#140 PBOX-6T CI #909 SUCCESS 491/491; APK SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
#141 PBOX-6U CI #910 attempt 2 compile/unit SUCCESS; instrumentação secondary-display em andamento.
#143 PBOX-6V CI #911 compile/unit SUCCESS; instrumentação secondary-display em andamento.
Docs PR #142 branch feature/android-continuity-pbox6s-20261207, HEAD documental anterior 66cff4fa8c55425bd7eef96e93237a9563ee7036.

 
## Estado mais recente — 07/12/2026

#139 PBOX-6S CI #908 SUCCESS 484/484; APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
#140 PBOX-6T CI #909 SUCCESS 491/491; APK SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
#141 PBOX-6U CI #910 attempt 2 SUCCESS 494/494; APK SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464.
#143 PBOX-6V CI #912 run 47855907737; compile Kotlin em andamento após correção do import assertFalse commit 2a20848989044890ad9fc975fc4bf3928199e5a5.
Docs PR #142 branch feature/android-continuity-pbox6s-20261207, HEAD documental dc8817be87451e655c9bd4f302f386389c3f4839.

 
## Último estado para retomada — 07/12/2026

#139 PBOX-6S CI #908 SUCCESS 484/484; APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
#140 PBOX-6T CI #909 SUCCESS 491/491; APK SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
#141 PBOX-6U CI #910 attempt 2 SUCCESS 494/494; APK SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464.
#143 PBOX-6V CI #912 compile/unit SUCCESS, instrumentação secundária em andamento; HEAD 2a20848989044890ad9fc975fc4bf3928199e5a5.
#144 PBOX-6W CI #913 run 47857030547 em setup de emulator; HEAD 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5.
Docs PR #142 branch feature/android-continuity-pbox6s-20261207, HEAD documental 7c0246d47493375f8234eddbc761d8d797a8dea1.

 
## Último estado para retomada — 07/12/2026

#139 PBOX-6S CI #908 SUCCESS 484/484; APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
#140 PBOX-6T CI #909 SUCCESS 491/491; APK SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
#141 PBOX-6U CI #910 attempt 2 SUCCESS 494/494; APK SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464.
#143 PBOX-6V CI #912 SUCCESS 495/495; APK SHA-256 9f7ee88b6c6e8750227d86cc9384a1f8a073708f310e86707fffb860076db783.
#144 PBOX-6W CI #913 compile/unit SUCCESS, instrumentação secundária em andamento; HEAD 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5.
Docs PR #142 branch feature/android-continuity-pbox6s-20261207, HEAD documental 6b37855b2208460657af9769150e064ed2cf6566.

---
# COMANDO CANÔNICO DE RETOMADA AUTOMÁTICA — 08/12/2026

```text
CONTINUE O LYRAVOXEN ANDROID/DeX DO ESTADO REAL MAIS RECENTE DO GITHUB. NÃO RECOMECE E NÃO EXIJA UMA MENSAGEM DE RETOMADA SEPARADA.

REPOSITÓRIO: https://github.com/jabesguitar/Lyravoxen
CHECKPOINT: docs/ANDROID_CONTINUITY_CHECKPOINT_2026-12-08_PBOX-6W_SYNC-J23.md

Quando o usuário enviar somente a última compilação/log, consulte o GitHub para identificar automaticamente PR, branch, SHA, run ID, resultado, artefatos e commits mais recentes. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, ANDROID_EXECUTION_QUEUE.md, ANDROID_CONVERSATION_PROGRESS_METRIC.md, ANDROID_BUILD_INDEX.md, ANDROID_COMPLETION_ROADMAP.md, ANDROID_IMPLEMENTATION_LOG.md, ANDROID_FEATURE_PARITY.md, ANDROID_FUNCTIONAL_TEST_PLAN.md, WINDOWS_TO_DEX_PARITY_MATRIX.md e este comando. Compare a informação enviada com o HEAD real; não presuma que o número da compilação enviada é o mais recente.

ESTADO VALIDADO:
- PR #144 PBOX-6W, branch feature/android-phonebox-pbox6w-active-staging-leases, SHA 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5.
- CI #913 run 47857030547 SUCCESS: 496 unitários +126 instrumentados =622/622; APK 18.027.903 bytes; SHA-256 9184f811fd6a7010c416e8147dccc3e9e1104e2fda1f94bab93da4e6e8d83291; artifact 16077347082.
- PRs #138–#144 permanecem abertas/draft/sem merge. Não alterar main, não fazer merge e não alterar Windows.
- Progresso funcional global 62,25%; meta 75%; gap 12,75 p.p.; DeX sem percentual oficial aprovado.

PRÓXIMO LOTE: SYNC-J23. Portar do Windows commit 36ce1a22a0532e1944239c4afc31b1ba969c0edb a identidade de seção/ocorrência/camada de WordCue, validador de timeline, comparador LCS e indexador lexical para Kotlin Android. Preservar fallback legado sem identidade, rejeitar metadados incompletos quando identidade for usada, manter comparação diagnóstica sem aprovação automática. Basear branch Android no HEAD validado #144.

REGRA WINDOWS→DeX: cada commit/alteração Windows posterior à criação do DeX deve ser inventariado e portado funcionalmente ao Android quando aplicável, inclusive MyA depois de localizar seu contrato. Usar apenas o layout Windows novo; nunca usar o layout antigo. Manter shell DesktopWorkspace/DeX Android quando for melhor, sem copiar WPF cegamente. Portar as funcionalidades de Principal/Original e Equipe, preservando seus comportamentos.

PESQUISA: buscar repositórios open-source, documentação, benchmarks e engenharia reversa de protocolos/formatos públicos e legalmente acessíveis no Brasil e no mundo. Analisar licenças; não copiar código proprietário, não adotar copyleft incompatível sem aprovação, não usar APIs pagas, root ou Shizuku obrigatório. Medir RAM/CPU/bateria/latência e compatibilidade API 23.

REGRAS: minSdk 23, targetSdk 35; preservar TLS 1.2/1.3, mTLS, AndroidKeyStore, pin SHA-256, consentimento, SAF não destrutivo, integrity/receipt e arquivos originais. Não cancelar CI ativa; cada CI valida somente o SHA exato. Não remover assertions para obter verde. Não contar commits/documentação/testes repetidos como progresso funcional. Não declarar homologação física com base em emulador.

EXECUÇÃO: trabalhar em lotes grandes, em sequência ou em branches independentes quando CI ativa impedir push na mesma branch. Executar o máximo de ações seguras possível enquanto houver capacidade; nunca inventar resultados nem invalidar builds. Após cada marco, auditar XML, APK isolado, SHA-256, atualizar memória/retomada/fila/métrica/build index/roadmap/paridade e manter este comando atualizado. Antes do limite prático da conversa, consolidar o estado no GitHub e avisar quando o limite máximo desta conversa for alcançado.

O usuário só precisa enviar a última compilação. Faça a contextualização, recuperação do estado e retomada automaticamente, sem pedir que ele escreva outro comando.
```



## Continuação do comando — SYNC-J23 em andamento (08/12/2026)

- PR #145, branch `feature/android-sync-j23-occurrence-parity`, HEAD `fe267a4cdce225dedf28fd2e61080be521e8a02f`, base PR #144/PBOX-6W.
- CI Android #914 / run `48094839798`: IN_PROGRESS na última consulta. Aguardar estado terminal, inspecionar logs, XML unitários/instrumentados, APK e SHA-256. Não declarar aprovação antes disso.
- Implementação adiciona WordCue, validador, comparador LCS por seção/ocorrência/camada e fallback legado, indexador lexical e testes. É fundação diagnóstica; ainda não integra engine de alinhamento nem aprova perfis.
- Próximos gaps Windows→Android: J19/J20 runtime lease/path guard/rollback; J21/J22 manifesto de corpus PT-BR com três gravações/lyrics, consentimento/direitos e SHA-256; fluxo local de aceite com duas execuções e anotações humanas; engine ASR/forced alignment Android ainda inexistente.
- Pesquisa obrigatória registrada em `docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md`; whisper.cpp MIT é candidato ASR, ONNX Runtime/NNAPI/XNNPACK candidato CTC, wav2vec2 PT-BR Apache-2.0 é experimental e pesado, MMS-FA CC-BY-NC não será embarcado. DeX usa APIs oficiais Presentation/DisplayManager com shell próprio; não depender de root/Shizuku.
- MyA não foi localizado como literal no código/documentação Windows; manter como item de identificação, sem adivinhar.
- Regra de paridade: toda mudança Windows posterior à criação do DeX deve ser portada quando aplicável; somente layout Windows novo como referência; manter DesktopWorkspace/DeX quando melhor; nunca tocar Windows durante lotes Android.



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



## Status de execução — AI-01/02/03 (08/12/2026)

- AI-01 / SYNC-J23 PR #145: CI #914 SUCCESS, 379 unitários +126 instrumentados =505/505, APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Foundation validada; integração acústica ainda não.
- AI-02 / PR #146: latest HEAD 769dbdc199489c1b448210261c673c4cdd587484; run #918/48096935178 IN_PROGRESS. Run #916 anterior falhou em um teste de token com hífen; correção adicionou validação do espaço produzido pela normalização. Aguardar #918.
- AI-03 / PR #147: latest HEAD 3381e6460bad1dd51f408434c7931068cb11ac46; run #919/48096942789 IN_PROGRESS. Foundation de leases/path guard/promoção/rollback ainda não validada.
- Run #915 valida SHA antigo do PR #146 e não substitui #918; run #917 valida SHA antigo do PR #147 e não substitui #919.
- Progresso funcional oficial continua 62,25%; não atribuir pontos até integração e aceite ponderado.



## Diferenças entre as duas branches Windows — auditoria de paridade (08/12/2026)

- J17/J18: feature/ai-sync-original-left contém RuntimeModelPathGuard.cs e AsyncSemaphoreLease.cs; os mesmos arquivos não foram encontrados em feature/ai-sync-equipe-right. Android está portando a semântica segura de ambas: caminho canônico sem symlink/traversal e lease suspensivo/cancelável com liberação única. O registry Android é por processo; cross-process será necessário somente se o engine for movido a processo separado.
- J19/J20: AtomicRuntimePromotion.cs difere entre Original e Equipe. A versão Original protege melhor pares de backup/manifesto durante limpeza e recuperação; a versão Equipe tem caminho de limpeza distinto. Android adotará a regra conservadora: não sobrescrever backup existente, não excluir backup incompleto, quarentenar runtime inválido e restaurar somente backup validado. Ainda falta adicionar manifesto/pares de arquivos e política de retenção validada.
- J21/J22: BenchmarkCorpusManifest.cs possui blob idêntico nas duas branches Windows; Android AI-02 porta schema 2 para SAF e hashes em streaming.
- J23: WordCue e VocalAlignmentComparisonService diferem entre branches; a identidade section/occurrence/layer foi encontrada na Equipe, não na Original. Android porta a capacidade mais completa e mantém fallback legado.
- Builds Windows confirmados: Equipe #2998 / run 48089131301 SUCCESS (SHA 36ce1a22...); Principal #2996 / run 48087894135 SUCCESS (SHA dd241278...). Não alterar nenhuma das branches Windows. Manter a matriz por SHA, não assumir paridade automática entre os layouts.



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


# RETOMADA AUTOMÁTICA CANÔNICA — 08/12/2026

```text
CONTINUE DO ESTADO REAL DO GITHUB. NÃO RECOMECE E NÃO PEÇA OUTRA MENSAGEM DE RETOMADA. Quando eu enviar apenas a última compilação, consulte automaticamente os PRs, HEADs, Actions, artifacts, XMLs e os documentos listados abaixo; contextualize e continue.

REPO: https://github.com/jabesguitar/Lyravoxen
PRs em pilha, todos draft/sem merge: #145 SYNC-J23; #146 AI-02 corpus; #147 AI-03 runtime safety; #148 AI-05 CTC Viterbi; #149 AI-06 mode/status; #150 AI-07 single-flight.
Branch de documentação: feature/android-continuity-pbox6s-20261207.
Branches Windows somente leitura: feature/ai-sync-equipe-right e feature/ai-sync-original-left.

REGRAS:
- Não alterar main, não fazer merge sem autorização e não modificar Windows/PC nesta trilha.
- Android APK somente, minSdk 23, leve, sem root/Shizuku e sem APIs pagas.
- Toda atualização feita no Windows, antes ou depois do DeX, deve ser auditada e portada também para DeX/Android. Registrar SHA e paridade.
- Se aproveitar visual Windows, somente o layout novo: principal/esquerda e equipe/direita. Nunca usar layout antigo. Se o shell DeX próprio for superior, preservá-lo e integrar os recursos.
- Não enfraquecer testes. Corrigir causa real, auditar XMLs/APK/hash.
- Agrupar commits por lote coerente para evitar Actions redundantes; não cancelar CIs úteis. Continuar após o primeiro CI verde.
- Ao se aproximar do limite da conversa, atualizar memória, fila, roadmap e este comando. Não declarar conclusão sem testes reais.

LER ANTES DE ALTERAR: RETOMADA_ATUAL.md; MEMORIA_CONTINUA.md; docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md; docs/ANDROID_EXECUTION_QUEUE.md; docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md; docs/ANDROID_BUILD_INDEX.md; docs/ANDROID_COMPLETION_ROADMAP.md; docs/ANDROID_FEATURE_PARITY.md; docs/ANDROID_FUNCTIONAL_TEST_PLAN.md; docs/ANDROID_USER_REQUIREMENTS_MASTER.md; docs/WINDOWS_TO_DEX_PARITY_MATRIX.md; docs/ANDROID_AI_ENGINE_PARITY_ROADMAP.md; docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md; docs/CONTINUITY_AND_QUALITY_PROTOCOL.md; docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md; docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md. Confirmar os paths e HEADs atuais.

GATES VERIFICADOS:
- PR #145 / CI #914: 505/505; APK 18.060.679 bytes; SHA d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475.
- PR #147 / CI #927: 522/522; APK 18.077.062 bytes; SHA 497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464.
- PR #146 / CI #924: 512/512; APK 18.060.682 bytes; SHA a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189.
- PR #148 / CI #939: 533/533; APK 18.077.057 bytes; SHA 2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d.
- PR #149 / CI #940: compile/unit SUCCESS; instrumentação em andamento na última consulta.
- PR #150 / CI #941: compile/unit SUCCESS; instrumentação em andamento na última consulta.
CIs intermediárias não validam o HEAD mais novo. Auditar o run do SHA exato.

TECNOLOGIAS:
- Letra conhecida: CTC Viterbi (referência turbo-lyrics MIT), STAR wildcard, backpointers bit-packed; sem ASR reescrever a letra.
- Letra desconhecida: ASR local separado com whisper.cpp/NDK.
- ONNX Runtime e MCFL multi14 como candidatos leves, condicionados a licença dos pesos e benchmark de canto PT-BR.
- TIFA/SOFA são singing-oriented, mas sem modelo PT-BR validado no catálogo auditado; não prometer ainda. HubertFA ONNX também sem modelo PT-BR listado.
- Separação vocal sob demanda, nunca por padrão.
- Preservar Device Guardian/Freeze Guardian, leases canceláveis, path guard, manifest/hash, recuperação fail-closed e backup seguro.
- Referências e licenças: docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.

PRÓXIMAS AÇÕES:
1. Concluir #940 e #941; baixar XMLs/APKs, contar unitários+instrumentados, conferir 0 falhas/erros/skips, tamanho e SHA-256.
2. Revisar bases/HEADs/diffs da pilha #145–#150 sem merge; evitar divergência Principal/Equipe.
3. AI-08 cache persistente; AI-09 pipeline local-first integrado a PreparedNextSongStore/AndroidLibraryStore e modos Offline/Hybrid/Online.
4. ONNX/CTC inference, manifesto de modelo, tokenizer/vocab PT-BR, sample rate/frame step, SHA/licença, download opcional e NeedsReview; ASR whisper.cpp separado.
5. Integrar WordCue por section/occurrence/layer e validar repetições, backing vocals, duetos, offsets, drift e instrumentais em gravações reais PT-BR.
6. Continuar DeX: HOME/launcher, multi-display, hotplug, foco/teclado/mouse, taskbar, HDMI/USB-C e testes físicos.
7. Atualizar todos os registros após cada lote/gate.

MÉTRICA: Android global oficialmente 62,25%; DeX sem percentual oficial. Não transferir o percentual Android para DeX. Não creditar commits, PRs, documentação ou CI isolada; só pesos oficiais e gates funcionais completos.
```



## AI-06/AI-07 — último estado auditado — 08/12/2026
- PR #149 / CI #940 SUCCESS, SHA 6387993df2dbe2def28401fd75f5a7d963480361: 413 unitários +126 instrumentados =539/539; APK 18.093.444 bytes; SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533. Artifact APK 16184984878; reports 16186339251.
- PR #150 / CI #941: compile/unit SUCCESS; instrumentação em andamento; não fazer push no branch #150 até o run terminar.
- Próximo passo obrigatório: baixar e auditar XML/APK/hash do #941; depois AI-08 cache persistente e AI-09 pipeline local-first.
- Progresso oficial Android permanece 62,25%; DeX sem percentual oficial. Não atribuir pontos automáticos ao PR #149 sem reconciliação do checklist e integração funcional.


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

## COMANDO-PADRÃO DE RETOMADA (08/12/2026)

**Não é necessário que o usuário cole este comando em novas conversas.** Ele enviará somente a última compilação do GitHub Actions. Ao recebê-la, consultar automaticamente os registros e o GitHub e seguir a regra de retomada automática descrita em RETOMADA_ATUAL.md.

Se for necessário copiar um texto para outra ferramenta, usar:
```text
RETOMAR LYRAVOXEN ANDROID / DeX PELO ÚLTIMO CI ENVIADO
O usuário enviou somente a última compilação. Identifique run, PR, branch e SHA; confira GitHub Actions e HEAD atual; leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e documentos oficiais de roadmap, build, paridade, testes, fila e progresso. Continue exatamente do estado real do GitHub. Não reinicie, não repita gates verdes, não altere main/Windows, não faça merge. Corrija falhas comprovadas, continue com lotes independentes, registre progresso auditável e atualize os documentos.
```

### Checkpoint atual 08/12/2026
Últimos runs recebidos: #965 AI-14 SUCCESS; #964/#963 AI-09 SUCCESS; #962/#961 AI-05 SUCCESS; #960 AI-12 FAILURE. Os SHAs exatos, estado dos lotes, regras e fila estão em RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md. AI-12 #955 verde é SHA antigo, não valida o HEAD que falhou em #958/#960.

Percentual oficial histórico encontrado: 62,25%; manter como referência histórica até novo recálculo pelos pesos aprovados. DeX sem percentual auditável aprovado. Não atribuir pontos apenas por CI verde, PR ou commit.
