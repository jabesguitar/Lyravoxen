# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/android-foundation
HEAD observado antes desta atualização: 6896aeca852d12fa0e8ee3f88f6652a0992f74ee. Reconsultar HEAD pois documentação também cria commits.
Último código de armazenamento aprovado: #183, commit 174c9956f0dea1b48718b920d0ddefe17c15b881, SUCCESS, 42 unitários +10 instrumentados.
#182 também SUCCESS, 42 unitários +5 instrumentados.

## Artefatos aprovados
- #182: APK 15750173619; reports 15750323728.
- #183: APK 15752331517; reports 15753775291.
- Artefatos são debug, não release assinada; expiração indicada pelo GitHub 17/12/2026.

## Armazenamento offline aprovado em #182/#183
- OfflineRequestStore no armazenamento privado do app, HTTPS direto, bloqueio de hosts de vídeo conhecidos, até 5 redirects, limite 100 MiB, validação de MIME/magic bytes, SHA-256, temporário .part, TTL 7/14/30.
- index.json com backup index.json.bak, escrita temporária sincronizada, recuperação de backup, preservação de JSON corrompido e canonical path guard.
- all() expõe storageWarning sem apagar dados em caso de catálogo danificado.
- #183: 42 unitários +10 instrumentados; 9 casos OfflineRequestStore e 1 Presentation/display.

## Biblioteca Offline — arquitetura atual
- Tela separada: android/app/src/main/java/com/lyravoxen/android/OfflineLibraryScreen.kt.
- Destino Workspace.OFFLINE_LIBRARY.
- Integrada a três hosts Android: Presentation externa ampla, activity ampla e activity compacta.
- Mostra título, MIME/formato, tamanho, origem importado/baixado, data, validade, disponibilidade; ações tocar/remover/atualizar.
- Catálogo separado da inbox; remover pedido cloud não apaga cópia local.
- Reutiliza LocalAudioService/Media3/MediaController existente; sem segundo player e sem autoplay.
- Playback via addMediaItem + seekTo + prepare/play para preservar fila; não usar setMediaItem.
- Remover item pausado da playlist antes de apagar arquivo. Se ainda toca, bloquear a remoção.
- Nenhum filesystem I/O deve ocorrer durante a composição Compose; disponibilidade deve ser calculada em Dispatchers.IO e entregue via unavailableIds.

## Histórico de CI da interface e falhas diagnosticadas
- #184 run 47157897226: primeira versão inicial da UI, SUCCESS.
- #185/#186: unresolved offlineUnavailableIds; parâmetro não passado para RequestsScreen.
- #187/#188/#191/#192: mesma falha em commits anteriores.
- #190/#193: funções playOfflineCopy/removeOfflineCopy duplicadas, causando conflicting overloads e ambiguidade.
- #194/#195/#196 também contiveram implementações duplicadas; não servem como validação final.
- #197 run 47159348222, commit df856b7: compile Kotlin/JUnit + KVM SUCCESS; instrumentação estava em andamento na última consulta.
- #198 run 47159709841: compile FAILURE em commit e0326a4 anterior à consolidação.
- #199 run 47159759808, commit 87beddc: compile/KVM SUCCESS; instrumentação em andamento na última consulta.
- #200 run 47160097094, commit 31d662b: removeu File.isFile da composição da tela.
- #201 run 47160125045, commit cbbe546: mantém records com arquivo ausente visíveis.
- #202 run 47160178407, commit 6896aec: remove item pausado da fila Media3 antes de apagar áudio local.
- Na última consulta #200/#201/#202 estavam em compile sem erro declarado, #197/#199 em instrumentação. Sem artifacts desses runs.
- HEAD observado: 6896aeca852d12fa0e8ee3f88f6652a0992f74ee. Consultar novamente; #202 é a validação mais próxima do código de playlist atualizado.

## Próximas ações prioritárias
1. Consultar #197/#199/#200/#201/#202 até conclusão; conferir logs, XML unitários/instrumentados e APK. Não declarar a Biblioteca Offline aprovada sem instrumentação e artifacts do código atual.
2. Corrigir somente falhas comprovadas; commits antigos com duplicatas/param errors não são a fonte da branch atual.
3. Verificar que OfflineLibraryScreen não usa File.isFile na UI e registros com arquivo ausente continuam visíveis, Tocar desabilitado.
4. Validar que remover item pausado o retira da playlist Media3 antes da exclusão, preservando outras faixas; impedir remoção enquanto estiver tocando.
5. Criar testes de UI somente se possível sem introduzir dependências pesadas; Gradle ainda não tem Compose UI test dependency.
6. Implementar WorkManager cleanup compatível API23, mínimo 15 min/executado inexatamente sob Doze; manter purge ao iniciar/abrir.
7. Migrar requests_token/ADMIN_TOKEN para Android Keystore com migração reversível; não apagar legado antes de confirmar gravação e leitura da nova chave.
8. Revisar ACK setnext/reconexão/backoff para não remover pedido em resposta ambígua.
9. Testar foco, teclado, mouse, hot-plug, múltiplos monitores e sleep/wake; depois homologar com hardware físico.

## Restrições
- Somente feature/android-foundation.
- NÃO alterar main, NÃO fazer merge.
- NÃO alterar Windows/PC, seus serviços ou workflows.
- minSdk 23; sem root/Shizuku.
- USB Host não prova DP Alt Mode; compatibilidade depende de SKU/firmware. DisplayLink Direct só com autorização escrita Synaptics para uso/redistribuição.
- Diferenciar CI/emulador de homologação física.
- Documentar commits, falhas, correções, testes, artefatos e retomada.

## Documentos obrigatórios
MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md.

## COMANDO PARA O PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Consulte HEAD, árvore Git, commits e GitHub Actions primeiro. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e todos os documentos Android listados. Últimos códigos aprovados: #182 (42 unitários +5 instrumentados; APK 15750173619; reports 15750323728) e #183 (42 unitários +10 instrumentados; APK 15752331517; reports 15753775291). #183 é a base aprovada do OfflineRequestStore, mas Biblioteca Offline entrou depois e ainda precisa validação completa. Tela atual: OfflineLibraryScreen.kt, Workspace.OFFLINE_LIBRARY, três hosts Android, Media3/MediaController existente. Runs #197/#199/#200/#201/#202 validam correções; na última consulta #197 e #199 em instrumentação, #200/#201/#202 em compile. #202 run 47160178407, commit 6896aec é a validação mais recente da playlist Media3. Confirme todos até conclusão, baixe relatórios XML e APK, confira contagens e falhas. Corrija somente erro comprovado. Biblioteca mantém cópias independentes da inbox, playback addMediaItem para preservar fila, disponibilidade em Dispatchers.IO, arquivos ausentes visíveis e remoção de item pausado da playlist antes de apagar o arquivo; bloqueia excluir enquanto toca. Próximas: WorkManager API23 (15 min mínimo, execução inexata), Android Keystore para requests_token/ADMIN_TOKEN com migração reversível, ACK setnext seguro, reconexão e testes DeX teclado/mouse/foco/hot-plug/multimonitor. NÃO alterar main, NÃO fazer merge, NÃO tocar Windows/PC ou workflows Windows. Manter minSdk23, sem root/Shizuku. Diferenciar emulador de teste físico. Registrar tudo em Markdown. Não recomeçar o projeto.
```


## Estado atual #202 — 03/12/2026
- HEAD: `6896aeca852d12fa0e8ee3f88f6652a0992f74ee`.
- #199/#200/#201/#202 estão em workflows paralelos devido pushes sequenciais; todas passaram compile, #199–#201 instrumentação ativa, #202 também instrumentação ativa; no último poll, APK/upload pendentes. Logs BlobNotFound enquanto ativo não indicam falha.
- #202 é run 47160178407 e cobre a ponta atual (UI Biblioteca Offline + reprodução/remoção de Media3 com fila pausada).
- Não criar mais commits android até #202 terminar.
- Detalhes/retomada: docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md.


## Atualização — Build #205/#206 (03/12/2026)
- #205 run 47161643828, commit 4fcb4333ae609b53f875eacc577fd45f7e80ca0a: compilação passou; falhou em compileDebugAndroidTestKotlin no provider de teste: tipo reificado inferido como interseção Comparable/Serializable na linha 37.
- Correção no OfflineTestAudioProvider.kt: `row: Array<Any?>` e casts explícitos para String/Long; commit `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`.
- Build #206 run 47162696191 testa esse commit; último estado: setup completo e compileDebugKotlin/testDebugUnitTest em andamento; instrumentação/APK pendentes.
- Branch HEAD no último poll: `17a3f33505d52d59b0c503cadc9b0b6631f4de2e`.
- Teste de substituição ainda não está aprovado; corrigimos o provider, aguardando #206.
