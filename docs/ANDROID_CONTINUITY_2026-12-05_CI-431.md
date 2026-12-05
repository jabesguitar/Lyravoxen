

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
# Continuidade cronológica — 05/12/2026 — CI #431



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


## Registro da conversa

1. Inspecionado run #430 e baixado artifact de relatórios; identificado que a falha foi de compilação do teste Android, não callback em runtime: import ausente de assertIsDisplayed.
2. Relatórios #430 confirmaram 165 testes unitários em 31 suítes, zero falhas/erros/ignorados; os cinco testes de LibraryBackupCodec passaram.
3. Corrigido o import no commit c995b34a4294296c733aac605b351c61e8d80ed8.
4. CI #431: compilação principal e compilação de AndroidTest passaram; instrumentação em execução na última consulta.
5. Próximos passos: aguardar #431; validar fila e pastas; gerar APK/hash; continuar integração SAF/merge do backup.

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
