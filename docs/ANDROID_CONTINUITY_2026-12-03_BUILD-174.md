# Continuidade Lyravoxen Android / Desktop DeX — Build #174
Atualizado em: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: `feature/android-foundation`

## Resultado
Build #174: SUCCESS — https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052
- Commit de código compilado/testado: `ff1801ceb2343869e305dfcf293e5edddb8725d8`
- Run ID: `47151164052`
- Todas as etapas passaram: compile/resources/Kotlin/JUnit, KVM/TCG, connectedDebugAndroidTest, assembleDebug, APK upload e reports upload.
- Unitários: **42/42**, zero falhas/erros/ignorados.
- Instrumentado: **1/1**, teste `presentationFollowsSecondaryDisplayAndHostLifecycle`; emulador API35, display virtual 1280x720. NÃO é homologação física.
- APK artifact `15748084880`, ZIP 15.157.468 bytes, APK interno 15.782.191 bytes, SHA-256 ZIP `05483b1b9d7a711c07786b44d2f36d439756da7f379f8f5da2aaac363032f10b`. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052/artifacts/15748084880
- Reports artifact `15750330952`, ZIP 48.688 bytes, SHA-256 `397840740cdb16eeeafd574f98aa1cf737310e7f5b0bc64940e61a3a6bad12c5`. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052/artifacts/15750330952
- Artefatos expiram em 17/12/2026.
- O #174 corrigiu o import `java.io.File` que faltava no #173.

## Estado Git
- Após #174, HEAD avançou apenas em documentos para `294a20d2ffc1498745dedb4b1ce10e1f9ae2fa54` (última atualização da documentação).
- Código efetivamente aprovado permanece no commit `ff1801ceb2343869e305dfcf293e5edddb8725d8`.
- O HEAD atual é documental; verificar a ref antes de continuar, pois as atualizações de docs foram sequenciais.

## Implementado
- Android nativo Kotlin/Compose, API mínima 23.
- Workspace independente no monitor secundário via Presentation, perfil compacto/expandido/largo, estados compartilhados.
- Player Media3/ExoPlayer e MediaSessionService já criado e conectado por MediaController.
- Fila local, armazenamento de biblioteca, Bíblia/cache, controle remoto LAN e diagnósticos.
- Pedidos Android: sincronização Cloudflare, inbox persistente, backoff/reconexão, Baixar offline e Importar MP3/WAV com TTL 7/14/30 dias.
- OfflineRequestStore: app-private filesDir, HTTPS direto, bloqueio YouTube/googlevideo, limite 100MiB, redirects limitados, arquivo .part, SHA-256, checagem magic-byte, índice JSON. A cópia não remove pedido original.

## Auditoria técnica que deve guiar próximos commits
1. Testes de storage são insuficientes: OfflineRequestPolicyTest tem 4 casos puramente de política. Criar testes com Context real para import/gravação, limite, assinatura falsa, falha parcial, purge, remoção, reload e persistência.
2. Risco de integridade: readRecords() converte JSON corrompido em lista vazia; writeRecords() usa renameTo e fallback com escrita direta. Melhorar durabilidade e recuperação sem apagar arquivos salvos. Validar cada canonical path como filho do offline-requests. Limpar somente .part órfão que não tenha referência.
3. Biblioteca Offline independente da inbox: lista completa de cópias salvas, inclusive as cujo pedido foi removido, com título, tamanho, formato, data, validade, Tocar/Abrir e Remover.
4. Reutilizar LocalAudioService/MediaController existentes; não criar segundo player. Tocar só sob ação explícita do usuário; nenhuma reprodução automática.
5. WorkManager para cleanup, compatível API23; mínimo periódico 15 min e inexato, manter purge ao iniciar/abrir.
6. ADMIN_TOKEN está em SharedPreferences: migrar para Android Keystore com estratégia de fallback/rollback, só apagar segredo antigo depois de confirmar persistência nova. Avaliar implementação e bibliotecas licenciadas/compatíveis minSdk23.
7. ACK setnext é heurístico (resposta que não começa por textos de falha causa remoção do inbox). Mapear protocolo e criar testes de respostas antes de alterar; nenhuma mudança Windows/PC.
8. Manifest usa usesCleartextTraffic=true: inventariar chamadas LAN existentes e restringir cleartext somente após testar todas; não quebrar controle remoto/receptor.
9. Instrumentação desktop ainda limitada a 1 teste de display virtual e lifecycle. Expandir teclado, mouse, foco, hot-plug, múltiplos displays, rotação, resolução, sleep/wake. Depois exigir homologação física por SKU/cabo/dock.
10. Investigar UI de biblioteca e paridade funcional; player local, fila, auto-advance e modo offline ainda têm trabalho.

## Regras fixas
- Trabalhar somente `feature/android-foundation`.
- NÃO alterar `main`, NÃO fazer merge.
- NÃO modificar projetos, serviços, lógica ou workflows Windows/PC.
- minSdk 23; sem root ou Shizuku.
- Não alegar compatibilidade HDMI pelo fato de ter USB Host. DP Alt Mode é por modelo/variante/firmware.
- Não integrar DisplayLink Direct sem autorização escrita Synaptics para runtime e redistribuição.
- Diferenciar build CI, teste instrumentado/emulador e homologação física.
- Atualizar os Markdown a cada mudança/build.

## Próxima ação exata
Implementar primeiro testes reais do OfflineRequestStore e robustez do index.json em commits pequenos. Não iniciar a tela Biblioteca Offline antes de proteger os dados e ter testes suficientes. Cada commit deve disparar workflow Android e ser inspecionado até APK/reports.

## COMANDO PARA PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen; branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md. Consulte primeiro HEAD, árvore Git e GitHub Actions; código aprovado mais recente: ff1801ceb2343869e305dfcf293e5edddb8725d8. Build #174 run 47151164052 SUCCESS: 42 unitários +1 instrumentado, zero falhas; APK artifact 15748084880 e reports 15750330952 (expiram 17/12/2026). A documentação avançou após o #174; confirmar HEAD atual e não confundir HEAD documental com commit Android testado. Próxima tarefa: testes reais de OfflineRequestStore e robustez/recuperação atômica do index.json, path confinement e recuperação de .part órfão sem apagar cópias válidas. Depois criar Biblioteca Offline independente da inbox e integrar Tocar/Abrir/Remover com Media3 já existente por MediaController. Implementar cleanup WorkManager minSdk23, migrar ADMIN_TOKEN para Android Keystore, testar ACK seguro de setnext e reconexão. Prosseguir depois com foco/teclado/mouse/hot-plug/múltiplos displays e homologação física DeX independente por modelo. NÃO alterar Windows/PC, NÃO alterar main, NÃO fazer merge; somente feature/android-foundation, Android e documentação Android. Não exigir root ou Shizuku, manter minSdk23. Não integrar DisplayLink Direct sem autorização escrita de produção/redistribuição. Registrar toda mudança, teste, falha, correção e artefato em Markdown. Distinguir CI/emulador de teste físico. Não repetir etapas concluídas; trabalhar até bloqueio real.
```
