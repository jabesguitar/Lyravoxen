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
