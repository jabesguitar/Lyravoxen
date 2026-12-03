# Continuidade — robustez do armazenamento offline (03/12/2026)

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: `feature/android-foundation`
HEAD consultado: `57e4b2917aae62efa130407b6e6d3e81be8858b2`
Código anterior aprovado: #174 / `ff1801ceb2343869e305dfcf293e5edddb8725d8`
Status da etapa atual: CI Android em andamento, ainda sem resultados finais nos runs #175–#182 na última consulta.

## Execuções Actions geradas nesta etapa

| Build | Run ID | Commit testado | Estado na última consulta |
|---|---:|---|---|
| #175 | 47154459387 | `7d0765cdd31525dc1a28c825c769865b06fcd19a` | instrumentação em andamento; compile + JUnit success |
| #176 | 47154503524 | `ad04a54a27c19f26f7cec3065c8a23d24f7739ac` | instrumentação em andamento; compile + JUnit success |
| #177 | 47155326634 | `278d313d99794c1979054b1729b31d78c8ef2405` | instrumentação em andamento; compile + JUnit success |
| #178 | 47155483854 | `efd9e1a41b03ef107c97f3f006449eb3ea982581` | compilação/Kotlin/JUnit em andamento |
| #179 | 47155518211 | `8f957e6c556d64040993042504b58376ab8f4035` | compilação/Kotlin/JUnit em andamento |
| #180 | 47155615231 | `43b3f1ec2e5bf08407d3f2a9bd1486e18dc80861` | compilação/Kotlin/JUnit em andamento |
| #181 | 47155663303 | `7e000e7ab462ed942725f0d33d0571dedda29aaa` | compilação/Kotlin/JUnit em andamento |
| #182 | 47155756330 | `57e4b2917aae62efa130407b6e6d3e81be8858b2` | compilação/Kotlin/JUnit em andamento |

- Na última consulta, nenhum dos oito runs tinha falha declarada, conclusão final ou artefatos publicados.
- Runs #175–#177 estavam na etapa `connectedDebugAndroidTest` com KVM/TCG e compilação já concluídos.
- Runs #178–#182 já tinham checkout, JDK17, Android SDK e Gradle concluídos; compilação em andamento.
- O endpoint de logs devolveu `BlobNotFound` para os jobs ativos. Não é evidência de erro; acompanhar status/steps/artefatos no Actions.
- Não fazer rerun enquanto estes jobs estiverem ativos. A validação decisiva é #182, pois aponta ao HEAD atual.

## Alterações de código enviadas

### 1) OfflineRequestStore — commit 7d0765c
Arquivo: `android/app/src/main/java/com/lyravoxen/android/data/OfflineRequestStore.kt`
- Introduz `index.json.bak` como cópia recuperável do último índice íntegro.
- Grava o novo JSON em `index.json.tmp` via FileOutputStream, chama `fd.sync()`, move o índice atual para backup e promove o novo temporário.
- Se a promoção falhar, tenta restaurar o backup; não escreve o JSON diretamente sobre o arquivo final.
- A leitura recupera o backup quando o índice primário está ausente ou corrompido; a versão corrompida fica preservada como `index.json.corrupt-<timestamp>` para diagnóstico.
- O leitor não converte mais todo JSON inválido em uma lista vazia silenciosa.
- Adiciona `managedFile()` com canonical path para garantir que listar, remover ou expirar um item não apague um arquivo fora de `filesDir/offline-requests`.
- Observação: este mecanismo é uma estratégia de backup/recuperação manual, com sincronização de conteúdo e bloqueio por monitor; reavaliar uso de AndroidX AtomicFile em etapa posterior. A classe AtomicFile não fornece bloqueio concorrente, então o lock da aplicação continua necessário.

### 2) Testes instrumentados de armazenamento — commit ad04a54
Arquivo: `android/app/src/androidTest/java/com/lyravoxen/android/data/OfflineRequestStoreInstrumentedTest.kt`
- Recuperação do índice principal corrompido a partir do backup e preservação do arquivo de áudio.
- `purgeExpired()` não remove caminho de arquivo fora da pasta privada.
- Atualização mantém o índice anterior no backup.

### 3) Erro de catálogo visível e inicialização segura — commit 278d313 + efd9e1a
Arquivos: `OfflineRequestStore.kt`, `MainActivity.kt`
- `all()` captura falha de leitura, devolve lista vazia sem apagar arquivos e expõe `storageWarning()`.
- A interface mostra aviso de integridade/recuperação dentro da aba Pedidos, em vez de encerrar a composição quando não existe backup íntegro.
- A lista começa vazia e é hidratada na inicialização do composable.

### 4) IO da biblioteca fora da UI — commits 43b3f1e, 7e000e7 e 57e4b29
Arquivo: `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt`
- Limpeza inicial e leitura da biblioteca executadas em `Dispatchers.IO`.
- Download/importação e atualização do catálogo são feitas na mesma operação IO; atualização de estado Compose ocorre depois, na coroutine da UI.
- Ambos os locais de renderização de Pedidos (telefone e Presentation/desktop Android externo) recebem o aviso de armazenamento e usam o catálogo carregado.
- Não foi criada uma segunda instância de player. O Media3/MediaController existente segue como caminho da futura biblioteca.

### 5) Quarto teste de recuperação — commit 8f957e6
- Índice corrompido sem backup válido não derruba o chamador.
- O chamador recebe `storageWarning()`.
- Arquivo de áudio e JSON danificado são mantidos para recuperação/diagnóstico.

## Contagem de testes esperada após #182
- Testes unitários existentes: 42.
- Testes instrumentados anteriores: 1 teste de desktop/secondary display.
- Novos testes instrumentados de OfflineRequestStore: 4 métodos.
- Esperado se todos executarem: 42 unitários + 5 instrumentados; só registrar como aprovado após ler os XMLs dos artefatos de #182.
- Nenhum teste físico de HDMI/DP/USB-C foi realizado.

## Auditoria de escopo
Compare entre código #174 e HEAD #182:
- Arquivos Android alterados: `OfflineRequestStore.kt`, `MainActivity.kt`, novo `OfflineRequestStoreInstrumentedTest.kt`.
- Arquivos Markdown/documentação Android atualizados.
- Nenhum arquivo Windows/PC alterado por esta série de mudanças.
- Nenhuma alteração de workflow Android ou Windows; nenhum merge; `main` não foi alterada.
- `minSdk 23` mantido.

## Pendências — ordem recomendada

1. Consultar os oito Actions #175–#182 até conclusão e artefatos; para #182 baixar APK e reports, inspecionar XML JUnit unitário e instrumentado e confirmar todos os resultados.
2. Se falhar, olhar primeiro a etapa e o log exato, corrigir apenas erro comprovado. Não tratar `BlobNotFound` como falha do build.
3. Após CI verde, adicionar testes instrumentados de importação real via ContentResolver/mock provider, persistência após reconstrução do store, tamanho máximo, cabeçalho de áudio falso, interrupção de leitura e purge idempotente.
4. Construir a visualização/tela Biblioteca Offline independente da inbox de Pedidos, exibindo cópias mesmo depois de o pedido original sair da inbox; título, bytes/formato, origem/importado, data/validade, tocar/abrir/remover.
5. Reutilizar o `LocalAudioService` e o `MediaController` existentes. Reprodução somente após ação explícita; sem autoplay.
6. Agendar limpeza com WorkManager após avaliar dependência compatível com API23; intervalo periódico mínimo 15 min e execução sujeita a Doze. Manter limpeza também ao abrir app/biblioteca.
7. Migrar `ADMIN_TOKEN` de SharedPreferences para Android Keystore com migração reversível e só remover o valor antigo após confirmar gravação/leitura da nova credencial.
8. Revisar ACK `setnext` com testes de respostas e preservar inbox em resultado remoto ambíguo; não alterar Windows/PC.
9. Revisar `usesCleartextTraffic=true` após inventariar tráfego LAN; não quebrar receiver/controle remoto.
10. Expandir testes de foco, teclado, mouse, hot-plug, múltiplos monitores e ciclo sleep/wake; depois homologar com hardware físico.

## Pesquisa oficial útil para as próximas fases
- AndroidX AtomicFile sincroniza o arquivo temporário antes da substituição e não fornece lock concorrente; manter sincronização externa: https://developer.android.com/reference/androidx/core/util/AtomicFile
- PeriodicWorkRequest tem mínimo 15 minutos e execução pode ser atrasada por otimização de bateria/Doze: https://developer.android.com/reference/androidx/work/PeriodicWorkRequest
- KeyGenParameterSpec existe desde API 23; chave AES pode ser gerada no AndroidKeyStore para GCM: https://developer.android.com/reference/android/security/keystore/KeyGenParameterSpec

## COMANDO PARA O PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX NO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md. Confirme o HEAD da branch: na última atualização 57e4b2917aae62efa130407b6e6d3e81be8858b2. Build #174 continua como última compilação final aprovada: run 47151164052, 42 unitários +1 instrumentado, APK artifact 15748084880, reports 15750330952. Builds #175–#182 foram criadas para endurecimento do índice offline e estão em andamento na última consulta; não declarar sucesso até consultar jobs, XMLs e artefatos. Prioridade imediata: acompanhar #175–#182; #182 é o HEAD atual e adiciona 4 testes instrumentados de OfflineRequestStore (esperado 42 unitários +5 instrumentados). Corrigir somente falhas comprovadas. Alterações: backup index.json.bak, recuperação do índice, canonical path safety, aviso de catálogo corrompido na UI e operações do catálogo em Dispatchers.IO. Depois de CI aprovado, implementar Biblioteca Offline independente da inbox, com tocar/remover/validade, reutilizando Media3/MediaController já existente. Em seguida WorkManager API23, Android Keystore para ADMIN_TOKEN, ACK setnext seguro, reconexão e testes teclado/mouse/hot-plug/multi-display. NÃO alterar main, NÃO fazer merge, NÃO modificar Windows/PC ou workflows Windows. Manter minSdk23; sem root/Shizuku. Distinguir emulador de homologação física. Registre cada avanço e falha em Markdown.
```


## Atualização de resultados Actions (03/12/2026, 16:56 UTC)

### Builds aprovadas com artefatos

**#175 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47154459387
- Commit: `7d0765cdd31525dc1a28c825c769865b06fcd19a`
- XML de relatórios baixados e inspecionados: 42 unitários +1 instrumentado, zero failures/errors/skipped.
- APK artifact 15750527899; ZIP 15.158.522 bytes; SHA-256 `e10cfc4f8c3e4880bf1a61110bd93bd47caf4bfec1edcd630a9922edfe43f838`; expires 17/12/2026 16:53:35Z.
- Reports artifact 15751217114; ZIP 50.273 bytes; SHA-256 `badf1035defe184afdef5aa38c849c5822c540d8596c6d5d6184847908163c7f`; expires 17/12/2026 16:53:36Z.
- Connected instrumented result: 1 test, 0 failures/errors/skipped.

**#176 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47154503524
- Commit: `ad04a54a27c19f26f7cec3065c8a23d24f7739ac`
- XML de relatórios baixados e inspecionados: 42 unitários +4 instrumentados, zero failures/errors/skipped. Os quatro instrumentados incluem o teste antigo de Presentation e os três testes de OfflineRequestStore.
- APK artifact 15751309347; ZIP 15.158.521 bytes; SHA-256 `b644b20ace63f89e0ba2264c088ecc23f8cc085df7172b62b995adac39006548`; expires 17/12/2026 16:53:22Z.
- Reports artifact 15749624030; ZIP 56.979 bytes; SHA-256 `54ce71fc9258e3adf7d101f41a28eb288f24127ff9c730319ac731eb46b8996e`; expires 17/12/2026 16:53:23Z.

**#177 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155326634
- Commit: `278d313d99794c1979054b1729b31d78c8ef2405`
- XML de relatórios baixados e inspecionados: 42 unitários +4 instrumentados, zero failures/errors/skipped.
- APK artifact 15752235268; ZIP 15.158.806 bytes; SHA-256 `ac5c927e9a09622216e8eff192ca251def207cdfde09f867e8def5a976bc136a`; expires 17/12/2026 16:55:40Z.
- Reports artifact 15750029284; ZIP 54.887 bytes; SHA-256 `0a831fe17e9100b69a460a5c3e98685bd730ca7b42a4c608ef47a67130702d2b`; expires 17/12/2026 16:55:41Z.

### Falha identificada e resolvida na sequência

**#180 — FAILURE de compilação**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155615231
- Commit testado: `43b3f1ec2e5bf08407d3f2a9bd1486e18dc80861`
- Log exato: `MainActivity.kt:596:61` e `MainActivity.kt:814:61`, `Unresolved reference 'withContext'`.
- Causa: dispatcher chamado sem import/qualificação em dois callbacks de importação.
- Corrigido nos commits seguintes: #181 (`7e000e7`) qualificou a referência; #182 (`57e4b29`) refatorou download/import + leitura de catálogo para ocorrer no mesmo bloco IO, antes dos callbacks Compose. Não fazer rerun de #180; versões posteriores o substituem.

### Estado mais recente no momento deste registro
- #178 (run 47155483854 / commit efd9e1a): instrumentação em andamento; compile/JUnit success.
- #179 (run 47155518211 / commit 8f957e6): instrumentação em andamento; compile/JUnit success.
- #181 (run 47155663303 / commit 7e000e7): instrumentação em andamento; compile/JUnit success.
- #182 (run 47155756330 / commit 57e4b29, HEAD de código): instrumentação em andamento; compile/JUnit success.
- O run #182 é a validação que precisamos usar para a última versão do código. Não declarar sucesso até obter conclusão, XMLs e artefatos.


## Atualização adicional — #178 e #181 concluídas (03/12/2026)

**#178 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155483854
- Commit: `efd9e1a41b03ef107c97f3f006449eb3ea982581`
- Reports artifact 15751827837: ZIP 54.715 bytes; SHA-256 `56af00b827ed1b0310449730b5352f70bfd321cc5b654e7f55423cddff51c8c7`.
- APK artifact 15749329756: ZIP 15.161.241 bytes; SHA-256 `6d4d178f62523ea30114e93c97d8d4f6456abd6637b07c81ecbf3a6c59ab0108`.
- XML baixado e inspecionado: 42 unitários +4 instrumentados, zero failures/errors/skipped.
- Instrumentados: Presentation secondary-display lifecycle + 3 cenários OfflineRequestStore de recuperação, caminho confinado e backup.

**#181 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155663303
- Commit: `7e000e7ab462ed942725f0d33d0571dedda29aaa`
- Reports artifact 15751951218: ZIP 54.598 bytes; SHA-256 `35652b0f94770de516a0b503ba246bfc6b522a941376990318efc4fbe29dcf32`.
- APK artifact 15749499750: ZIP 15.163.196 bytes; SHA-256 `2448d20beaa71ecc2f05ff32b10c073c8131b73e0006f2a825fe625b785d7f66`.
- XML baixado e inspecionado: 42 unitários +5 instrumentados, zero failures/errors/skipped.
- Teste instrumentado novo: `corruptPrimaryWithoutBackupShowsWarningAndPreservesAudio`, comprova que all() não derruba o caller, expõe warning e não apaga áudio/índice corrompido.
- O #181 passou pela compilação e todos os testes; inclui qualificação da chamada `withContext` após falha #180.

### Estado atualizado
- #179 run 47155518211 / commit 8f957e6: instrumentação em andamento; compile/JUnit já success.
- #182 run 47155756330 / commit 57e4b29 (HEAD de código): instrumentação em andamento; compile/JUnit já success. Este é o commit que mantém download/import e atualização do catálogo no mesmo bloco IO, com callback Compose fora do trecho suspenso.
- #178 e #181 concluídas; #175–#178 e #181 aprovadas. #180 é a única falha de compilação conhecida e foi substituída por commits posteriores.
- Aguardando resultado de #179 e especialmente #182; não declarar sucesso nem gerar novo APK de referência antes do último run.


## Validação final do HEAD de código — #179 e #182 (03/12/2026)

**#179 — SUCCESS**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155518211
- Commit: `8f957e6c556d64040993042504b58376ab8f4035`
- Reports artifact 15752335104, ZIP 55.666 bytes, SHA-256 `0a61f0613346e3a31df78bbe05a81c6964ec6f1d1c53dc9ab05de4f0f0a11867`.
- APK artifact 15752006344, ZIP 15.161.243 bytes, SHA-256 `297b6ccde1560efefaf2ab5fb38e8d3a15b6f98ff9f7c28cff10563fac895176`.
- XMLs lidos: 42 unitários +5 instrumentados; zero failures/errors/skipped.
- Cinco instrumentados: Presentation secondary display lifecycle + quatro métodos OfflineRequestStore (backup restore, backup retained, path escape blocked, corrupt primary/no backup warning).

**#182 — SUCCESS FINAL DO HEAD DE CÓDIGO**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47155756330
- Commit: `57e4b2917aae62efa130407b6e6d3e81be8858b2`
- Todas as etapas GitHub Actions passaram: checkout, JDK17, Android SDK, Gradle, compileDebugKotlin/testDebugUnitTest, KVM/TCG, connectedDebugAndroidTest, assembleDebug, APK upload e report upload.
- XMLs baixados e inspecionados diretamente: **42 unitários +5 instrumentados**, zero failures, zero errors, zero skipped.
- Instrumentados no emulator-5554 API 35: Presentation lifecycle/secondary display; corruptPrimaryWithoutBackupShowsWarningAndPreservesAudio; indexUpdatesKeepRecoverablePreviousSnapshot; purgeNeverDeletesAFileOutsideThePrivateOfflineDirectory; corruptedPrimaryIndexRecoversLastGoodBackupAndPreservesAudioFile.
- Reports artifact 15750323728, ZIP 57.044 bytes, SHA-256 `cf50ada58ba9c92e49d7dc321ec060b01a02391d8d9d2526a9a9ab3fa2c20b09`, expira 17/12/2026 16:58:28Z.
- APK artifact 15750173619, ZIP 15.160.857 bytes, SHA-256 `1c1df26a092666f3c8d484302d24d333003929959bef5e9f81f05ce56b6ae503`, expira 17/12/2026 16:58:27Z.
- Dentro do ZIP há `app-debug.apk` de 15.782.188 bytes, SHA-256 do APK extraído `ded4759f7e7d5e1ff2f31083fa6aa417cf76b26855f9706d56f02c5f76aa1a1e`.
- Arquivo extraído local para entrega nesta conversa: `/mnt/data/Lyravoxen-Android-182-debug.apk`.
- Este build é debug, não release assinada. Emulador não substitui homologação física.
- O commit #182 é a última versão de código aprovada antes de iniciar a próxima fase Biblioteca Offline.

## Próxima fase liberada
- Integrar uma tela/visualização Biblioteca Offline independente da inbox; exibir todas as cópias em OfflineRequestStore, inclusive se o pedido remoto foi removido da inbox.
- Reutilizar Media3/LocalAudioService/MediaController existentes, sem criar player duplicado e sem autoplay.
- Implementar abrir/tocar e remover cópia, validade e metadados; manter import/download existentes.
- Primeiro inspecionar o arquivo atual de OfflineRequestCopy e a estrutura de RequestsScreen nos dois shells. Testar navegação e estados nos dois layouts; adicionar testes e executar CI Android completo.

## Balanço das builds #175–#182
- SUCCESS: #175, #176, #177, #178, #179, #181, #182.
- FAILURE isolada corrigida: #180 por unresolved withContext nos dois callbacks; #181/#182 e respectivos testes passaram.
- Total acumulado na última build #182: 42 unitários +5 instrumentados, tudo verde.


## Biblioteca Offline — primeira implementação enviada (03/12/2026)

### Commits
- `e8e8df2bb866bcd58bd097fb646c72e659cfe0f9`: adiciona alternância de subview Pedidos/Biblioteca Offline em `RequestsScreen`, mesma UI usada no telefone e na Presentation externa.
- `31e9f1d50a487096def5a51b35823d89939cd51e`: move verificação de disponibilidade de arquivos para Dispatchers.IO, mantém IDs indisponíveis fora da composição e bloqueia remoção da cópia atualmente em reprodução.
- `9b65c39b98ed2dbee3ec773cea721b17e1e76b68`: ação Tocar usa `MediaController.addMediaItem + seekTo + prepare + play`, em vez de `setMediaItem`, para não limpar a playlist atual do usuário. Reutiliza o único MediaSessionService/ExoPlayer existente, sem segundo player e sem autoplay.

### Comportamento da tela
- Navegação local por chips `Pedidos` / `Biblioteca Offline (N)`.
- Biblioteca usa a lista completa `offlineCopies`, independente da inbox CloudRequests; cópias salvas continuam aparecendo se o pedido remoto sair da inbox.
- Card mostra título, formato/MIME, tamanho formatado, data e hora salvos, validade restante (TTL 7/14/30), origem importada/download.
- Ação `Tocar` só após toque do usuário; usa a sessão Media3 que já existe e adiciona a cópia à playlist para manter as faixas atuais.
- Ação `Remover cópia` apaga apenas o arquivo/index OfflineRequestStore, não remove o pedido remoto. Se o item dessa biblioteca é a faixa offline atualmente tocando, a remoção fica bloqueada até pausar a reprodução.
- Verificação de path/arquivo é feita em IO quando atualiza a biblioteca; nenhum `File.isFile` permanece dentro da composição da lista.
- A interface está ligada aos dois pontos de RequestsScreen: shell telefone e shell Presentation externo.

### GitHub Actions pós-interface
- #183 run 47157638705, commit documental 174c9956f0dea1b48718b920d0ddefe17c15b881: compile/JUnit SUCCESS, instrumentação em andamento na última consulta.
- #184 run 47157897226, commit UI e8e8df2: Kotlin/JUnit em andamento na última consulta.
- #185 run 47158066279, commit 31e9f1d: setup Gradle em andamento na última consulta.
- #186 run 47158137195, commit final UI 9b65c39: setup Android SDK em andamento na última consulta.
- Nenhum resultado negativo declarado nesse momento; consultar até conclusão e inspecionar APK/reports/XML de #186 como build de referência.
- A API de logs pode não disponibilizar os logs completos enquanto jobs estão ativos; usar steps/conclusion/artifacts como status oficial.


## Estado validado do hardening — resultados finais de #179 e #182

A execução final do código de armazenamento offline (HEAD Android #182) foi confirmada como SUCCESS, após inspeção direta dos XMLs.

**#179 — SUCCESS final**
- Run ID 47155518211; commit 8f957e6c556d64040993042504b58376ab8f4035.
- XML: 42 unitários +5 instrumentados; zero failures/errors/skipped.
- Relatórios artifact 15752335104; APK artifact 15752006344.

**#182 — SUCCESS final do código de armazenamento**
- Run ID 47155756330; commit 57e4b2917aae62efa130407b6e6d3e81be8858b2.
- XML: 42 unitários +5 instrumentados; zero failures/errors/skipped.
- Todas as etapas: compile, KVM, instrumentation, assembleDebug, upload APK/reports = SUCCESS.
- APK artifact 15750173619 (ZIP SHA-256 1c1df26a092666f3c8d484302d24d333003929959bef5e9f81f05ce56b6ae503), APK interno 15.782.188 bytes (SHA-256 ded4759f7e7d5e1ff2f31083fa6aa417cf76b26855f9706d56f02c5f76aa1a1e).
- Report artifact 15750323728.
- Essa é a base aprovada para a implementação Biblioteca Offline.

## Estado de Biblioteca Offline depois da primeira implementação

- Código da subview Pedidos/Biblioteca Offline e callbacks nos dois shells foi gravado em MainActivity.kt.
- #184 run 47157897226 testa o primeiro commit da UI.
- #185 run 47158066279 testa atualização da verificação de arquivo para IO.
- #186 run 47158137195 testa a versão final da primeira fatia de UI, commit 9b65c39b98ed2dbee3ec773cea721b17e1e76b68.
- Em última consulta, #183–#186 continuavam ativos, sem falha declarada; #183/#184 na instrumentação e #185/#186 na compilação. Nenhum artefato publicado ainda. Consultar esses runs de novo e aguardar a conclusão; #186 é a validação principal da primeira Biblioteca Offline.
- Biblioteca: lista offline independente da inbox, título/formato/tamanho/savedAt/TTL/origem, play via MediaController existente, remove offline separado. Tocar usa addMediaItem + seekTo, preservando playlist carregada; setMediaItem foi removido da ação pois limparia a playlist.
- Remoção da cópia atualmente tocando é bloqueada até pausar. Verificação de arquivos é feita em dispatcher IO; UI recebe IDs indisponíveis sem tocar o filesystem durante a composição.
- Sem testes Compose UI por falta de dependency; nenhuma dependência adicional adicionada nesta fase. APIs de playlist Media3 foram checadas na documentação oficial.

## Próxima ação após #186
1. Confirmar #183–#186, principalmente #186 com APK + reports/XMLs.
2. Se verde, não empilhar novos commits de UI imediatamente; avaliar manualmente o APK em Android real para navegação da subview, reprodução, preservação de fila e remoção.
3. Expandir testes reais de import e rede, depois WorkManager API23 e Keystore.
4. Manter claro: emulador secondary display não é teste físico DeX.


## Auditoria da Biblioteca Offline e falhas intermediárias (03/12/2026)

### Erros exatos encontrados após a primeira implementação
- #186 run 47158137195, commit 9b65c39: MainActivity.kt:1419 unresolved reference offlineUnavailableIds. Causa: variável em MainActivity foi usada dentro de RequestsScreen sem parâmetro. Corrigido em commit ad88a9c.
- #185 run 47158066279 / commit 31e9f1d: mesmo erro porque é commit anterior à correção.
- #187 run 47158570268, #188 run 47158646214, #191 run 47158883893 e #192 run 47158898501: mesmo unresolved reference, todos commits anteriores ao ad88a9c.
- #190 run 47158769737 e #193 run 47158923522: Conflicting overloads em MainActivity.kt linhas 324/341/399/432 e ambiguidades nas referências playOfflineCopy/removeOfflineCopy. Causa: duas implementações da mesma função foram adicionadas sequencialmente durante a edição.
- #192 também indicou nomes de argumentos antigos unavailableIds e onRefresh em um commit intermediário; os parâmetros atuais são offlineUnavailableIds e onRefreshOffline.
- Correção dos duplicados enviada em df856b763024aa61dfb114d565f5f1db9ce86265: remove exclusivamente os dois blocos antigos, mantém uma implementação de cada função, playOfflineCopy e removeOfflineCopy.
- Run #197 (47159348222) valida exatamente df856b7. Na última consulta status in_progress, etapa de compilação Kotlin ativa; sem falha declarada. Aguardar compile, instrumentation, assemble e artifact antes de aprovar.

### Estado atual do MainActivity no HEAD
- Uma função playOfflineCopy e uma removeOfflineCopy — conferido no arquivo atual.
- RequestsScreen recebe offlineUnavailableIds e duas instâncias passam o argumento, telefone e Presentation.
- Ações Tocar/Remover conectadas nos dois shells.
- O refresh lista todos os records e mantém IDs cujo arquivo não existe; a UI exibe aviso Arquivo não encontrado neste dispositivo, desabilita tocar e oferece remover o registro.
- Verificações físicas de arquivo ocorrem em Dispatchers.IO no refresh/save/import, não na composição dos cards.
- Reprodução usa MediaController.addMediaItem, seekTo, prepare, play; preserva a playlist existente e não começa automaticamente. Não usa setMediaItem, que apagaria fila.
- Remoção verifica se a cópia está tocando e impede remover até pausar.
- ATENÇÃO: confirmar se remover cópia pausada que permaneça na playlist deve também remover a entrada do controller antes de apagar o arquivo; a versão mantida bloqueia apenas a cópia atualmente tocando, evitando apagar arquivo em uso durante a reprodução, mas pode deixar referência pausada na playlist.
- A biblioteca e playback precisam de teste físico. Nenhum teste de UI Compose dedicado foi adicionado porque o projeto não possui Compose UI test dependency.



## 03/12/2026 — Biblioteca Offline standalone e correções Media3 (estado em validação)
- Arquitetura confirmada: OfflineLibraryScreen.kt dedicado, destino Workspace.OFFLINE_LIBRARY, integrado nos 3 hosts Android (Presentation externa ampla, activity ampla e compacta). Mantém biblioteca independente da inbox.
- Visual: título, MIME, tamanho, origem (importado/baixado), data salva, vencimento/TTL, estado do arquivo, Atualizar, Tocar, Remover.
- Reusa LocalAudioService/Media3/MediaController; playback explícito, sem autoplay. addMediaItem + seekTo + prepare/play preserva playlist existente; não usar setMediaItem.
- Correções:
  - Parâmetro unavailableIds corretamente exposto e passado para a tela.
  - Removidas funções playOfflineCopy/removeOfflineCopy duplicadas.
  - File.isFile removido da composição de OfflineLibraryScreen; estado de disponibilidade calculado pelo host em Dispatchers.IO.
  - Refresh de biblioteca retorna records completos mais IDs indisponíveis; mantém card com arquivo ausente visível, Tocar desabilitado.
  - Remoção de cópia pausada: retira primeiro item correspondente da playlist Media3, depois apaga storage em IO. Se item está tocando, bloqueia até pausar. Preserva demais itens da playlist.
- Commits relevantes: #197 df856b7 remove duplicatas; #200 31d662b remove filesystem I/O da composição; #201 cbbe546 mantém cópias ausentes; #202 6896aec remove mídia pausada da playlist antes de excluir arquivo.
- #196 (run 47159150222, commit d82282e) FAILURE com duplicatas e argumentos de função divergentes.
- #197 run 47159348222, commit df856b7: na última consulta compileDebugKotlin/testDebugUnitTest + KVM SUCCESS; connectedDebugAndroidTest em andamento.
- #198 run 47159709841, commit e0326a4: FAILURE de compilação; código tinha handlers duplicados.
- #199 run 47159759808, commit 87beddc: compile/KVM SUCCESS; instrumentação em andamento.
- #200 run 47160097094, commit 31d662b: setup concluído, compile em andamento na última consulta.
- #201 run 47160125045, commit cbbe546: setup concluído, compile em andamento na última consulta.
- #202 run 47160178407, commit 6896aec: setup concluído, compile em andamento na última consulta; valida remoção segura de item pausado Media3 e é o candidato principal para o estado mais recente.
- Última atualização de RETOMADA_ATUAL em commit 86b86a5. HEAD documental deve ser reconsultado antes de editar.
- Não há resultado final nem artifact confirmado para #197/#199/#200/#201/#202 no último ponto de verificação. Consultar os runs até conclusão. Não chamar o novo OfflineLibrary UI aprovado até que o run de código atual passe compile, instrumentation, assemble, artifacts e XMLs.
- Versão aprovada de referência anterior: #183 run 47157638705, commit 174c9956f0dea1b48718b920d0ddefe17c15b881, 42 unitários +10 instrumentados zero falhas; APK 15752331517; reports 15753775291.
- Emulador secondary display é teste virtual, não homologação física DeX.

## Próxima ordem
1. Consultar #197/#199/#200/#201/#202; abrir logs de qualquer falha; baixar XMLs e APK da última build de código verde.
2. Garantir que #202 ou build mais novo cobre código final após #200/#201. Não utilizar artefato #183 para dizer que a biblioteca foi validada.
3. Testar playlist paused/playing e inexistência de arquivo; ampliar testes instrumentados de OfflineLibraryScreen sem nova dependência pesada se possível.
4. WorkManager cleanup API23, Android Keystore para requests_token/ADMIN_TOKEN com migração segura, ACK setnext/reconexão.
5. Testes de foco, teclado, mouse, hot-plug, multi-monitor; homologação física depois.
