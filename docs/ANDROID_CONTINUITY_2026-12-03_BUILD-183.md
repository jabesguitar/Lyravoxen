# Continuidade Android — Build #183 e expansão de testes do OfflineRequestStore

Atualizado em 03/12/2026.

## Escopo e proteção
- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch de trabalho: `feature/android-foundation`
- Alterações desta etapa limitadas a arquivos em `android/**` e documentação Android.
- Não alterar `main`, não fazer merge e não tocar no Windows/PC, nem em workflows Windows.
- Manter minSdk 23; sem root ou Shizuku.
- Distinguir CI/emulador de homologação física.

## Base confirmada antes desta etapa
- Build #182 — run 47155756330 — SUCCESS.
- Commit de código validado: `57e4b2917aae62efa130407b6e6d3e81be8858b2`.
- O job completou compile Kotlin/Compose/recursos, 42 testes unitários, teste instrumentado em emulador API 35 com display secundário, APK debug e upload de relatórios.
- XML dos relatórios descarregado e inspecionado: 42 unitários + 5 instrumentados, zero failures/errors/skipped.
- Artefato APK: 15750173619. Artefato de relatórios: 15750323728. Ambos com retenção até 17/12/2026 (UTC).
- APK dentro do ZIP: 15.782.188 bytes. APK é debug, não release assinada.
- Instrumentação de display é emulador com display virtual, não prova DP Alt Mode, HDMI, dock ou DeX em hardware físico.

## Alteração nova em validação
- Commit: `174c9956f0dea1b48718b920d0ddefe17c15b881`
- Mensagem: `test(android): expand offline library storage lifecycle coverage`.
- Arquivo alterado: `android/app/src/androidTest/java/com/lyravoxen/android/data/OfflineRequestStoreInstrumentedTest.kt`.
- Foram preservados os quatro cenários instrumentados prévios e adicionados cinco:
  1. Primary index e backup simultaneamente corrompidos são reportados e preservados;
  2. purge é idempotente e mantém cópias ainda válidas;
  3. remoção de cópia gerenciada é idempotente;
  4. reconstrução do store lê o catálogo persistido e preserva os bytes/hash;
  5. arquivo parcial `.part` não aparece como cópia concluída.
- A contagem prevista é 42 unitários + 10 instrumentados (9 OfflineRequestStore + 1 Presentation/display). Esta contagem só pode ser declarada aprovada depois de verificar os XMLs do workflow.

## GitHub Actions #183
- Run ID: 47157638705.
- URL: https://github.com/jabesguitar/Lyravoxen/actions/runs/47157638705
- Branch e HEAD do run confirmados como `feature/android-foundation` e `174c9956f0dea1b48718b920d0ddefe17c15b881`.
- No último estado consultado: workflow/job em `in_progress`; setup, checkout, JDK 17, Android SDK, Gradle e etapa `processDebugResources + compileDebugKotlin + testDebugUnitTest` concluíram SUCCESS; KVM/TCG setup SUCCESS; `connectedDebugAndroidTest` em andamento; assemble APK e uploads pendentes.
- Logs do job ativo retornaram BlobNotFound. Isso não é prova de falha.
- Próxima ação obrigatória: consultar run/jobs novamente, aguardar conclusão, baixar os artifacts, inspecionar XML JUnit unitário/instrumentado e confirmar contagens/failures antes de atualizar o estado para SUCCESS.
- Se houver falha, registrar a mensagem real e corrigir exclusivamente o problema confirmado.

## Arquitetura existente relevante para a Biblioteca Offline
- `OfflineRequestStore` mantém cópias no armazenamento privado do app, índice JSON e backup, integridade SHA-256, validação inicial de formato, tamanho máximo, HTTPS e proteção de caminho canônico.
- `MainActivity` já carrega/limpa catálogo em Dispatchers.IO; os estados Compose são atualizados de volta na coroutine de UI.
- `LocalAudioService` já usa Media3 ExoPlayer + MediaSessionService.
- `MainActivity` já cria um `MediaController` para o serviço; reutilizar esse controller, sem criar segundo player.
- `MainPanel` é compartilhado entre layout telefone e Presentation externa. `RequestsScreen` é atualmente slot próprio em `requestContent`. Adicionar destino `OFFLINE_LIBRARY` ao mesmo enum/painel e passar conteúdo por slot novo compartilhado, para tela única em telefone/monitor externo.
- A tela Biblioteca Offline deve usar a lista de `OfflineRequestStore.all()`, independentemente da inbox de Pedidos; cópias continuam acessíveis mesmo se o pedido cloud for removido.
- Campos visuais sugeridos: título, origem (download/importado), tamanho, formato/MIME, data salva e vencimento/TTL. Ações: Tocar/Abrir e Remover. Reprodução somente por ação explícita, sem autoplay. Remover cópia offline não deve remover pedido da inbox.
- Não tocar no ACK de `setnext` sem antes mapear protocolo e acrescentar testes do contrato real.

## Sequência técnica depois da #183
1. Confirmar #183 e inspecionar artifacts XML/APK.
2. Implementar a tela Biblioteca Offline independente da inbox, compartilhada no telefone e desktop externo; reutilizar MediaController/Media3.
3. Acrescentar instrumentação da tela: lista permanece disponível sem inbox, item removido some do catálogo, reprodução só com ação do usuário, remoção não remove pedido.
4. Agendar limpeza com WorkManager compatível com API 23 (periódico no mínimo 15 min e execução inexata); preservar purge no startup/abertura.
5. Migrar `requests_token` / `ADMIN_TOKEN` de SharedPreferences para Android Keystore com migração reversível e só apagar valor legado depois de confirmar leitura/gravação da credencial nova.
6. Testar comportamento de ACK remoto e reconexão/backoff sem remover pedido em retorno ambíguo.
7. Expandir teclado, mouse, foco, hot-plug, múltiplos displays, rotação e retomada; homologação física por modelo/cabo/dock.
8. Revisar `usesCleartextTraffic=true` só depois de inventariar conexões LAN Android. Não quebrar a integração com PC/receptor.
9. Não integrar DisplayLink Direct sem autorização escrita para uso e redistribuição.

## COMANDO PARA RETOMADA
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repositório jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos Android listados em RETOMADA_ATUAL.md, incluindo docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md. Consulte HEAD, branch, árvore e GitHub Actions antes de alterar. #182 (run 47155756330, commit 57e4b29) está SUCCESS e os XMLs foram inspecionados: 42 unitários +5 instrumentados, zero falhas; APK artifact 15750173619 e reports 15750323728. Commit atual de testes: 174c9956f0dea1b48718b920d0ddefe17c15b881. Build #183 (run 47157638705) valida cinco testes instrumentados adicionais no OfflineRequestStore; no último estado compile/JUnit/KVM passaram, connectedDebugAndroidTest estava in_progress e APK/upload pendentes. Consulte o run #183, baixe XMLs/APK, confirme resultados reais antes de considerar aprovado; contagem esperada 42 unitários +10 instrumentados. Depois construa Biblioteca Offline independente da inbox e compartilhada entre telefone e Presentation externa, reutilizando Media3/MediaController existentes, sem autoplay; depois WorkManager API23, Keystore, ACK seguro, reconexão e testes DeX. NÃO alterar main, NÃO fazer merge, NÃO tocar Windows/PC/workflows Windows. Preservar minSdk23, sem root/Shizuku. Registrar commits, falhas, correções, testes e artefatos em Markdown; distinguir emulador de teste físico.
```

## Atualização após #183 e implementação Biblioteca Offline — 03/12/2026

### #183 aprovado
- Run: 47157638705 — SUCCESS.
- Commit do run: `174c9956f0dea1b48718b920d0ddefe17c15b881`.
- XML conferidos: 42 testes unitários +10 instrumentados, zero failures/errors/skipped.
- Instrumentados: 9 cenários OfflineRequestStore + 1 Presentation em display virtual API35.
- Artifact APK: 15752331517; ZIP 15.160.856 bytes; digest SHA-256 `ad3a5bd6fa8e06e6fe35ebabf50efc1cb8fd27f1e139b83afd026ff851fdaec0`.
- Artifact de relatórios: 15753775291; ZIP 60.872 bytes; digest SHA-256 `36fcb5ec2f66f0d66a562b51c481aa0583eef90675000ce35792416c25efdd1e`.
- APK extraído: 15.782.188 bytes. Artefatos expiram em 17/12/2026. Build debug; não release assinada.

### Correção de path confinement
- Revisão posterior encontrou em `OfflineRequestStore.writeCompletedCopy` exclusão do arquivo antigo via `File(old.localPath).delete()`, sem passar pelo guard `managedFile()`.
- Alteração: exclusão passou a `managedFile(old.localPath)?.delete()`.
- Adicionado teste instrumentado que importa uma substituição real via `ContentResolver`/Uri de arquivo enquanto o índice antigo aponta para um arquivo no cache fora da pasta privada; a importação deve manter o arquivo externo.
- O teste está no commit atual abaixo e ainda aguarda CI.

### Biblioteca Offline implementada
- Novo `OfflineLibraryScreen.kt`: lista offline independente da inbox, título, tipo MIME, tamanho, origem, data salva, validade, aviso/indisponibilidade, refresh, ações Tocar e Remover.
- Novo destino `Biblioteca Offline` adicionado em `Workspace`.
- `MainPanel` ganhou slot de conteúdo offline. Slot conectado nos três anfitriões: Presentation desktop ampla, activity ampla e activity compacta.
- `playOfflineCopy` usa o MediaController/LocalAudioService Media3 já existente, reproduz apenas sob ação explícita. Não cria segundo player.
- `removeOfflineCopy` executa store em Dispatchers.IO, atualiza catálogo e interrompe áudio apenas se o item removido estava tocando. A remoção é só da cópia local, não do pedido cloud.
- A tela não usa `file://` para lançar áudio fora do sandbox privado. A ação de playback fica dentro do MediaController.
- A lista continua baseada em `OfflineRequestStore.all()`, sem depender da presença do pedido original na inbox.

### HEAD e CI da tela integrada
- Commit corrente de código após alteração do store/teste: `d82282e42058d5546ded1cabe59551b0df528d6a`.
- Build #196 — run `47159150222` — iniciado automaticamente para este HEAD.
- No último estado observado: checkout, JDK17, Android SDK, Gradle concluídos; compilação Kotlin/Compose em andamento. Instrumentação, APK e upload ainda pendentes.
- #183 não é validação da tela (tela foi adicionada depois); #196 é a execução correta para validar a integração e o path fix.

### Próximas ações
1. Confirmar #196 por inteiro e inspecionar os XMLs de unitário/instrumentado.
2. Corrigir somente erro que apareça nos logs.
3. Adicionar instrumentação da Biblioteca Offline: estado vazio, listagem independente da inbox, remoção sem apagar a inbox, tocar só após ação do usuário e atualização após remoção.
4. WorkManager compatível API23: tarefa periódica (mínimo 15 min, execução inexata) e purge ao iniciar/abrir biblioteca.
5. Android Keystore para requests_token/ADMIN_TOKEN com migração reversível; testar persistência e não apagar valor legado antes da validação.
6. ACK setnext/reconexão; nunca remover pedido quando resposta é ambígua.
7. Testar foco/teclado/mouse/hot-plug/multimonitor e fazer homologação física.



## Atualização de estado — Build #199 em validação (03/12/2026)
- #196 run `47159150222` falhou por causa real: overloads duplicadas para `playOfflineCopy` e `removeOfflineCopy`. Corrigido na ponta com uma única definição de cada em commit `87beddc89479d51ee767062f1b2b78f065af6aa8`.
- Build #199 run `47159759808`, para o commit acima: checkout/JDK17/SDK/Gradle success; compilação Kotlin/Compose em andamento no último poll, instrumentação, APK e upload ainda pendentes.
- Verificação estática no HEAD: 1 handler de cada; 3 slots Biblioteca Offline nos layouts da Activity/Presentation; enum e branch presentes; remoção antiga do path antigo no OfflineRequestStore usa `managedFile()`.
- A instrumentação #199 deve confirmar 42 unit +11 instrumentados; conferir XMLs quando run terminar.
- Próxima ação: acompanhar #199, abrir logs se falhar, baixar os XMLs e APK se passar. Depois adicionar pause/resume à tela para não deixar o botão remover bloqueado por faixa em playback, criar UI instrumentation e continuar WorkManager API23/Keystore/ACK.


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


## Situação mais recente dos workflows #199–#202 (atualizado 03/12/2026)

A compilação falhou em #196 por duplicação de handlers. Foram feitas tentativas em commits sequenciais:
- #199 / run 47159759808 — commit `87beddc89479d51ee767062f1b2b78f065af6aa8`: compile SUCCESS, emulador secondary-display ainda `in_progress` na última consulta.
- #200 / run 47160097094 — commit `31d662b1f2f734e10841092939836c1a392478a1`: compile SUCCESS, instrumentação `in_progress`.
- #201 / run 47160125045 — commit `cbbe54661648596cf7b9387bca3be251c12556d7`: compile SUCCESS, instrumentação `in_progress`.
- #202 / run 47160178407 — HEAD mais novo `6896aeca852d12fa0e8ee3f88f6652a0992f74ee`: checkout/JDK17/SDK/Gradle/compile SUCCESS, KVM/TCG setup SUCCESS; `connectedDebugAndroidTest` ainda `in_progress`; assemble APK e uploads pendentes.
- Os logs do job durante execução retornam BlobNotFound; sem conclusão de teste isso não significa falha.
- Todos os runs foram criados por pushes sequenciais em `android/**`; workflow usa grupo de concorrência baseado em github.run_id, por isso os emuladores rodam em paralelo. O conector não expõe ação de cancelar workflow ativo.
- Não abrir novos commits Android até que #202 feche, para não aumentar essa fila.

### HEAD confirmado e revisão estática
- HEAD da branch na última consulta: `6896aeca852d12fa0e8ee3f88f6652a0992f74ee`.
- MainActivity: exatamente 1 `playOfflineCopy`, 1 `removeOfflineCopy`, 3 slots `offlineLibraryContent`, destino `Workspace.OFFLINE_LIBRARY`.
- OfflineLibraryScreen: lista separada da inbox; metadados e validade; refresh; tocar/remover; arquivo ausente é mostrado desabilitado.
- Playback usa MediaController Media3 existente e identifica cópia como `offline:<requestId>`. Remoção bloqueia faixa em reprodução; uma faixa pausada é retirada da fila antes de apagar o arquivo local.
- OfflineRequestStore: a substituição agora usa `managedFile(old.localPath)?.delete()`, evitando path externo.
- Teste adicional verifica importação verdadeira via `importAudio(..., Uri.fromFile(replacement), ...)` e que arquivo indicado por índice malicioso fora do diretório permanece.

### Próxima ação imediata
1. Consultar run #202 47160178407; esperar conclusão e baixar reports/APK artifacts. Contagem esperada 42 unit +11 instrumentados (a nova regressão path import, confirmar XML).
2. Se #202 falhar, baixar logs depois do término e corrigir somente a falha real.
3. Após CI verde, adicionar pause/resume direto na Biblioteca Offline para a regra "não remover enquanto tocando" não deixar a ação bloqueada sem controle de pausa. Adicionar testes de UI da biblioteca: lista independente da inbox; remoção local não remove pedido cloud; tocar só por ação explícita; remover faixa pausada limpa a fila e arquivo.
4. Depois WorkManager 2.11.2 (a linha 2.11 mudou minSdk para API23; não usar 2.12.x pois exige API24), job periódico ≥15 min + purge ao abrir.
5. Migrar requests_token de SharedPreferences para AES-GCM Android Keystore com migração reversível (KeyGenParameterSpec é API23); só remover legado depois de readback validado.
6. Revisar ACK setnext e reconexão sem descartar pedido em resposta ambígua.
7. Continuar testes de mouse/teclado/multimonitor e homologação em dispositivo físico DeX/HDMI. Emulador não é homologação física.


## Correção do provider de teste e Build #206 — 03/12/2026

- Run #205: 47161643828, commit `4fcb4333ae609b53f875eacc577fd45f7e80ca0a`. Compile do app principal SUCCESS, compile dos testes instrumentados falhou.
- Log real: `OfflineTestAudioProvider.kt:37`, tipo reificado de `MatrixCursor.addRow` inferido como interseção `Comparable<*>? & Serializable?`; Kotlin exigiu tipo explícito.
- Correção: `val row: Array<Any?> = columns.map {...}` + casts explícitos para `String as Any?` e `Long as Any?`, commit `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`.
- Build #206, run `47162696191`, HEAD `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`. Último estado: setup completo; etapa compile Android sources/unit tests in_progress; connectedDebugAndroidTest, APK e uploads pendentes.
- #202 (run 47160178407) XML foi verificado: 42 unitários aprovados, 11 instrumentados executados, 10 aprovados e 1 falhou em `replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot` na asserção `result.isSuccess`; o teste antigo com `Uri.fromFile` não exercitava ContentResolver válido. Substituído por `content://` usando provider de teste.
- #205 foi verificada e a instrumentação não chegou a executar; erro no próprio provider de teste, não no app principal.
- Próxima ação: consultar #206. Se compile passar, aguardar instrumentação. Se a importação falhar, usar exceptionOrNull e stack trace do resultado para diagnóstico. Não remover a asserção de confinamento do arquivo externo.


## Atualização — Build #206 ativo e distinção entre HEAD documental/código (03/12/2026)

- #206 run `47162696191`, commit Android testado `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`.
- Setup JDK17/SDK/Gradle SUCCESS; compile Kotlin/Compose e unit tests SUCCESS; KVM/TCG SUCCESS; `connectedDebugAndroidTest` ainda `in_progress`; APK/upload não iniciados até o último poll.
- Branch HEAD documental atual `e0bc29de5e4c2be6528781f1df848fc2f617ea87`; compare confirma que os commits após `17a3f335` alteraram somente os cinco arquivos Markdown de continuidade. Nenhum arquivo Android mudou depois do commit que #206 está testando.
- #205 (run 47161643828, commit 4fcb4333a) não chegou à instrumentação: falhou em `compileDebugAndroidTestKotlin` pela inferência reificada em `OfflineTestAudioProvider.kt:37`. Correção `Array<Any?>` explícito enviada no commit que #206 compila.
- #204 foi um commit intermediário antes da correção e falhou pelo mesmo motivo; #203 foi Manifest isolado e falhou em instrumentação sem incluir o provider/teste completo.
- Não tratar #203/#204 como validação final. Priorizar #206 e conferir o XML do teste `replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot`.
- Logs enquanto o job ativo retornam BlobNotFound; não é falha. Próxima ação é aguardar conclusão e baixar XMLs/APK. 
