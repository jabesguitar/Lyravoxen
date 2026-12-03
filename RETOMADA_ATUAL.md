# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: `feature/android-foundation`
Commit de código mais recente: `ff1801ceb2343869e305dfcf293e5edddb8725d8`
Não alterar main, Windows/PC ou workflows Windows; nenhum merge.

## Builds confirmados
- #165 SUCCESS: 38 unitários + 1 instrumentado.
- #166 SUCCESS: run 47145048035; APK artifact 15747560955.
- #167 SUCCESS: run 47149315886; 38 unitários + 1 instrumentado; APK 15747938570; reports 15748038465.
- #168 SUCCESS: run 47149346464; 42 unitários + 1 instrumentado; XML 42/42 aprovado; APK 15749180270; reports 15749605673.
- #169–#172 falharam em diferentes commits intermediários por integração UI.
- #173 run 47150284691 falhou por `Unresolved reference File` em MainActivity.kt:1230.
- #174 run 47151164052, commit ff1801c: import `java.io.File` corrigido. Último estado: compile in_progress; instrumentação/APK/artefatos pendentes. Verificar run até o fim.

## Código offline no Android
- OfflineRequestStore app-private, HTTPS-only, YouTube/youtu.be/googlevideo bloqueados, limite 100 MiB, redirects limitados, `.part`, SHA-256 e magic bytes para formatos de áudio.
- Importação SAF de áudio para cópia privada; TTL 7/14/30 dias; limpeza remove só cópias expiradas.
- UI Pedidos no telefone e Presentation tem botões Baixar offline / Importar MP3/WAV e seletor de validade; não remove inbox na operação de cópia ou em falha.
- A política isolada passou no #168; a UI integrada ainda depende do #174 (ou posterior) ficar verde.

## Próxima sequência
1. Acompanhar Build #174 e ler logs se falhar.
2. Se verde, baixar APK e reports; contar testes XML, validar instrumentação.
3. Expandir testes do store: interrupção, tamanho, assinatura/MIME, purge, dados corrompidos.
4. Implementar tela Biblioteca Offline, validade, abrir/tocar via Media3, remover cópia e associar pedido.
5. Cleanup WorkManager compatível API23 com limpeza ao iniciar.
6. Revisar ACK `setnext`, migrar ADMIN_TOKEN para Android Keystore.
7. Player/fila/auto-advance, reconexão, foco teclado/mouse/hotplug e teste físico.

## Documentos obrigatórios
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-165.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-166.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md.

## COMANDO PARA PRÓXIMO CHAT
```text
CONTINUE O LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Leia os documentos de continuidade em RETOMADA_ATUAL.md e consulte HEAD/Actions. Builds #165 e #166 SUCCESS; #167 SUCCESS (38 unitários +1 instrumentado, APK 15747938570); #168 SUCCESS (42 unitários +1 instrumentado, XML 42/42; APK 15749180270). #169-#173 foram tentativas com falhas de UI. #173 detectou `Unresolved reference File`, corrigido em #174 pelo commit ff1801ceb2343869e305dfcf293e5edddb8725d8 (import java.io.File). Run #174 47151164052 está em andamento na última consulta; validar compile, JUnit, instrumentação, APK e reports. Se falhar, corrigir somente erros comprovados no log. Depois ampliar testes OfflineRequestStore, construir Biblioteca Offline com Media3, cleanup WorkManager API23, ACK seguro e Android Keystore. NÃO alterar Windows/PC, main ou workflow Windows; sem merge; manter minSdk23; distinguir emulador de teste físico; registrar cada etapa em MD.
```