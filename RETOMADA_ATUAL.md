# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/android-foundation`
Código Android aprovado: `ff1801ceb2343869e305dfcf293e5edddb8725d8` (#174)
HEAD documental após atualizações desta etapa: `294a20d2ffc1498745dedb4b1ce10e1f9ae2fa54` (reconsultar HEAD antes de editar).
Regra absoluta: NÃO alterar main, NÃO fazer merge, NÃO alterar Windows/PC ou workflow Windows. minSdk 23.

## Builds
- #165 SUCCESS: 38 unitários +1 instrumentado.
- #166 SUCCESS: run 47145048035; APK 15747560955.
- #167 SUCCESS: 38 unitários +1 instrumentado; APK 15747938570; reports 15748038465.
- #168 SUCCESS: 42 unitários +1 instrumentado; XML validado.
- #169–#171 falharam por referência savedOffline fora de escopo; correção Kotlin aplicada após análise.
- #172/#173 são tentativas intermediárias; #173 falhou por import File ausente.
- **#174 SUCCESS FINAL**: run 47151164052, commit ff1801ceb2343869e305dfcf293e5edddb8725d8. Todas as etapas compile/JUnit, KVM, instrumentação, assembleDebug e uploads SUCCESS. 42 unitários +1 instrumentado, zero falhas/errors/skips.
- APK artifact 15748084880, ZIP 15.157.468 bytes, APK interno 15.782.191 bytes, digest sha256:05483b1b9d7a711c07786b44d2f36d439756da7f379f8f5da2aaac363032f10b.
- Reports artifact 15750330952, ZIP 48.688 bytes, digest sha256:397840740cdb16eeeafd574f98aa1cf737310e7f5b0bc64940e61a3a6bad12c5.
- Artefatos expiram 17/12/2026. Instrumentação em emulador API35 com display virtual 1280x720; não é validação HDMI física.

## Estado funcional
- Presentation desktop Android independente já implementada e perfil responsivo integrado.
- Media3 ExoPlayer/MediaSessionService já instalado; reutilizar MediaController existente.
- Pedidos offline: OfflineRequestStore em filesDir, HTTPS direto, hosts YouTube/googlevideo bloqueados, limite 100MiB, .part, SHA-256, magic-byte, SAF import e TTL 7/14/30; UI em Pedidos para baixar/importar e inbox preservada.
- Download/import já usa Dispatchers.IO nos dois shells.
- Tela Biblioteca Offline independente ainda não existe.

## Próximas prioridades
1. Testes reais de OfflineRequestStore (persistência, limite, MIME falsificado, interrupção, purge, remoção, reload).
2. Corrigir risco de index.json: readRecords falha silenciosamente para lista vazia; writeRecords fallback pode gravar diretamente. Implementar backup/replace/recuperação + validação canonical path e .part órfão com testes.
3. Biblioteca Offline independente da inbox, exibindo validade/tamanho/formato e Tocar/Abrir/Remover; reutilizar MediaController, sem autoplay.
4. WorkManager cleanup compatível API23 (periódico mínimo 15 min e inexato) + purge ao iniciar/abrir.
5. Migrar ADMIN_TOKEN de SharedPreferences para Android Keystore com migração/rollback.
6. Testar ACK setnext e resposta ambígua antes de alterar comportamento; preservar pedidos em queda de rede.
7. Rever cleartextTraffic depois de mapear LAN sem quebrar controle remoto.
8. Player/fila/auto-advance, reconexão, teclado/mouse/foco, hot-plug e multi-monitor.
9. Homologação física por modelo/variante, cabo/dock/HDMI/DP/USB-C; sem inferir vídeo de USB Host.
10. DisplayLink Direct somente com autorização escrita Synaptics para produção e redistribuição.

## Documentos de leitura obrigatória
Leia este arquivo, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md.

## COMANDO PARA NOVO CHAT
```text
CONTINUE O LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Consulte HEAD, árvore Git e GitHub Actions primeiro. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md. Build #174 run 47151164052 está SUCCESS, commit testado ff1801ceb2343869e305dfcf293e5edddb8725d8: 42 unitários +1 instrumentado sem falhas, APK artifact 15748084880, reports 15750330952, expiração 17/12/2026. Distinguir código testado de HEAD documental. Próximo trabalho: adicionar testes reais de armazenamento OfflineRequestStore e corrigir robustez/recuperação do index.json/path confinement/.part; depois Biblioteca Offline independente da inbox integrada ao Media3 já existente via MediaController. Em seguida WorkManager API23, Android Keystore, ACK seguro de setnext, reconexão e UX desktop teclado/mouse/hot-plug. Somente feature/android-foundation; NÃO alterar Windows/PC, main ou merge; manter minSdk23; sem root/Shizuku; sem DisplayLink Direct sem licença escrita de produção. Registrar tudo em Markdown, e nunca chamar testes de emulador de homologação física. Não recomeçar nem repetir trabalho concluído; avançar até bloqueio real.
```
