# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repo: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD de código: 57e4b2917aae62efa130407b6e6d3e81be8858b2 (commit validado em #182; confira a ref atual porque docs continuarão recebendo commits).
Última compilação final aprovada de referência antes da série offline: #174, commit ff1801ceb2343869e305dfcf293e5edddb8725d8.

## Ações e resultados
- #174 SUCCESS: run 47151164052; 42 unitários +1 instrumentado; APK 15748084880; reports 15750330952.
- #175 SUCCESS: run 47154459387, commit 7d0765c; 42 unitários +1 instrumentado, XML verificado; APK 15750527899; reports 15751217114.
- #176 SUCCESS: run 47154503524, commit ad04a54; 42 unitários +4 instrumentados, XML verificado; APK 15751309347; reports 15749624030.
- #177 SUCCESS: run 47155326634, commit 278d313; 42 unitários +4 instrumentados, XML verificado; APK 15752235268; reports 15750029284.
- #178 SUCCESS: run 47155483854, commit efd9e1a; 42 unitários +4 instrumentados, XML verificado; APK 15749329756; reports 15751827837.
- #179 run 47155518211, commit 8f957e6: instrumentação em andamento na última consulta; compile/JUnit success.
- #180 FAILURE: run 47155615231, commit 43b3f1e; causa exata: MainActivity.kt:596 e :814, "Unresolved reference withContext". Corrigida nos commits posteriores; não repetir #180.
- #181 SUCCESS: run 47155663303, commit 7e000e7; 42 unitários +5 instrumentados, XML verificado; APK 15749499750; reports 15751951218.
- #182 run 47155756330, commit 57e4b29 (HEAD de código): instrumentação em andamento na última consulta; compilação/JUnit success. Esperado 42 unitários +5 instrumentados; aguardar XML/APK antes de declarar SUCCESS. É validação final do atual código.
- Todos os resultados bem detalhados, digests e links estão em docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md; artefatos expiram em 17/12/2026.

## Mudanças em validação
- OfflineRequestStore: backup index.json.bak, escrita temporária com fd.sync, promoção com rename, recuperação do backup, preservação de índice corrompido, canonical path confinement para impedir remoção fora da pasta privada.
- all() não derruba UI no caso de catálogo corrompido: expõe storageWarning e preserva áudio/índice para diagnóstico.
- MainActivity: purge e leitura no início em Dispatchers.IO; aviso de integridade em Pedidos tanto no shell telefone como no Presentation externo; save/import e refresh do catálogo no dispatcher IO.
- Teste instrumentado OfflineRequestStoreInstrumentedTest: quatro cenários de recuperação do catálogo, path safety, backup persistente e catálogo sem backup.
- Compare de #174 a #182: alterações em Android e Markdown Android; sem arquivos Windows/PC/workflows Windows, sem main e sem merge.

## Próxima ação
1. Acompanhar #179 e principalmente #182; baixar reports e APK; conferir XML unitário/instrumentado e logs. A #182 é a referência do HEAD.
2. Corrigir apenas falha confirmada, não repetir #180 porque já tem correção posterior.
3. Com #182 verde, ampliar testes reais do store (ContentResolver, reconstrução, limites, MIME falso, interrupção, purge idempotente, falha de escrita) e então criar Biblioteca Offline independente da inbox.
4. Reutilizar Media3/MediaSessionService/MediaController existentes; mostrar título, tamanho, formato, validade, origem, tocar/remover; sem autoplay.
5. WorkManager API23, cleanup periodic inexact minimum 15m and purge at startup/library open.
6. Android Keystore para ADMIN_TOKEN com migração reversível; depois rever ACK setnext e reconexão.
7. DeX: testes teclado/mouse/foco/hot-plug/multimonitor/rotação/sleep-wake e homologação física.

## Regras invariáveis
- Somente feature/android-foundation; NÃO alterar main; NÃO fazer merge.
- NÃO tocar Windows/PC, serviços ou workflows Windows.
- minSdk 23; sem root/Shizuku.
- USB Host não prova DP Alt Mode; consultar SKU/firmware; DisplayLink Direct depende de autorização escrita de produção/redistribuição.
- Separar CI/emulador de validação física; registrar todas as etapas em Markdown.

## Leia obrigatoriamente
MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md.

## COMANDO PARA PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Consulte HEAD, árvore Git e Actions antes de alterar algo. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e todos os documentos Android listados. #174–#178 e #181 estão SUCCESS; XMLs foram baixados e conferidos: #175 42+1, #176 42+4, #177 42+4, #178 42+4, #181 42+5, tudo zero falhas. #180 falhou com Unresolved reference withContext em MainActivity linhas 596/814, corrigida depois. #179 (run 47155518211, commit 8f957e6) e #182 (run 47155756330, commit 57e4b29, HEAD de código) ainda estavam em instrumentação na última consulta, com compile/JUnit success; #182 é o teste final requerido. Baixe XMLs/APK e confirme contagem de #182 antes de seguir. Mudanças incluem backup/recuperação de index.json, canonical path guard, aviso de corrupção, IO fora da UI, 4 testes instrumentados. Depois construir Biblioteca Offline independente da inbox reutilizando Media3/MediaController; em seguida WorkManager API23, Android Keystore ADMIN_TOKEN, ACK setnext seguro, reconexão e testes DeX de teclado/mouse/hot-plug/multimonitor. Somente feature/android-foundation; nunca alterar main, fazer merge ou tocar Windows/PC; minSdk23, sem root/Shizuku. Diferenciar emulador de homologação física. Registrar tudo em Markdown. Não reiniciar etapas já concluídas.
```


## Atualização de continuidade — 03/12/2026 (Build #183)
- Documento detalhado: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md`.
- #182 foi confirmada SUCCESS; XMLs inspecionados: 42 unitários +5 instrumentados, zero failures/errors/skipped. APK artifact 15750173619; reports 15750323728.
- HEAD de código anterior: `57e4b2917aae62efa130407b6e6d3e81be8858b2`.
- Commit novo com cinco testes instrumentados adicionais em OfflineRequestStore: `174c9956f0dea1b48718b920d0ddefe17c15b881`.
- Build #183 run `47157638705`; no último estado consultado, compile/JUnit e KVM/TCG passaram, instrumentação connectedDebugAndroidTest em andamento, APK/artifacts pendentes. Não declarar aprovado até conferir XMLs.
- Próxima etapa após #183: Biblioteca Offline independente da inbox, compartilhada telefone/Presentation e usando Media3/MediaController existentes, sem autoplay.


## Atualização atual — Biblioteca Offline e build #196 (03/12/2026)

- Último CI final aprovado da versão anterior: #183, run 47157638705, commit 174c9956f0dea1b48718b920d0ddefe17c15b881. XMLs conferidos: 42 unitários +10 instrumentados, zero falhas/errors/skipped. APK artifact 15752331517; reports artifact 15753775291; detalhes e digests em docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md.
- Depois da #183, implementada a tela independente Biblioteca Offline em OfflineLibraryScreen.kt e destino Workspace.OFFLINE_LIBRARY, integrado em três hosts (Presentation externa ampla, activity ampla e activity compacta). Reutiliza MediaController/LocalAudioService Media3 e não faz autoplay. Remoção local não altera pedido cloud.
- Store hardening: substituição do arquivo anterior usa managedFile() para não excluir path externo. Teste instrumentado de importAudio() com Uri de arquivo fora do diretório gerencia a regressão. Commit atual de código: d82282e42058d5546ded1cabe59551b0df528d6a.
- Build #196 (run 47159150222), para o commit d82282e, foi criado automaticamente. Último estado visto: checkout/JDK/SDK/Gradle success; compilação Kotlin/Compose em andamento; instrumentação/APK/artefatos pendentes. Consultar run e XMLs; não usar #183 como validação dessa tela.
- Documentação detalhada e comando de retomada: docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md.

## Próximas ações
1. Aguardar e inspecionar #196: XML unitário/instrumentado, APK debug, zero failures.
2. Corrigir apenas falha confirmada.
3. Adicionar testes de UI para Biblioteca Offline: lista independente da inbox, remoção local sem remover inbox, toque explícito e refresh.
4. Implementar cleanup periódico WorkManager compatível minSdk23 (mínimo 15 min / execução inexata) + purge startup/open.
5. Migrar requests_token/ADMIN_TOKEN para Android Keystore com migração reversível; preservar legado até confirmação.
6. Revisar ACK setnext/reconexão sem descartar pedidos em resposta ambígua.
7. Homologar teclado/mouse/foco/hot-plug/multimonitor em hardware físico, sem confundir com emulador.

Regras permanecem: somente feature/android-foundation; NÃO main, NÃO merge, NÃO Windows/PC, manter minSdk23, sem root/Shizuku.


## Resultado da integração e correção CI — 03/12/2026 (Build #199)
- Build #196 run 47159150222 falhou em `compileDebugKotlin`: duplicação de `playOfflineCopy(OfflineRequestCopy)` e `removeOfflineCopy(OfflineRequestCopy)` em MainActivity.kt (CONFLICTING_OVERLOADS e lambdas ambíguas). Falha lida nos logs reais.
- Commits intermediários de diagnóstico/ajuste: e0326a4209950743d7054c64903cc9ea47e295cc e 87beddc89479d51ee767062f1b2b78f065af6aa8.
- HEAD confirmado: `87beddc89479d51ee767062f1b2b78f065af6aa8`; há exatamente uma declaração de cada handler e 3 slots de Biblioteca Offline.
- Build #199 run 47159759808 foi iniciado para este HEAD; último estado: checkout/JDK17/SDK/Gradle SUCCESS e `compileDebugKotlin` em andamento; instrumentação, APK e uploads pendentes.
- #183 continua sendo a última suite aprovada (42 unit +10 instrumentados), não valida a nova tela. Não declarar #199 verde até XML e APK analisados.
