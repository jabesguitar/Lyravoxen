# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
Commit da correção #173: 8a1cc936dcd742d74cc4f65a7f30b25562993b47
Sem alteração de main, Windows/PC ou merge.

## CI confirmado
- #165 SUCCESS: 38 testes unitários + 1 instrumentado (39/39).
- #166 SUCCESS: run 47145048035, commit 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39; APK artifact 15747560955, reports 15746311406. SHA-256 APK artifact ZIP: cfef0957941b2fe7621b8819c1ebc84223c9da2232b56989f57c1379cf4633e7.
- #169/#170/#171 falharam na compilação por Unresolved reference savedOffline na UI Pedidos.
- Correção #173 commit 8a1cc936dcd742d74cc4f65a7f30b25562993b47; run 47150284691: https://github.com/jabesguitar/Lyravoxen/actions/runs/47150284691. Última consulta: setup Android SDK em andamento; compilação/testes/instrumentação/APK/artefatos pendentes.
- #172 usa commit anterior à correção e não valida #173.

## Código offline implementado, CI pendente
- OfflineRequestStore.kt: diretório privado do app, download HTTPS de áudio direto; bloqueia YouTube/youtu.be/googlevideo e userinfo; limite 100 MiB; timeouts e redirects limitados; escrita .part, SHA-256, assinatura de MP3/WAV/M4A/OGG/FLAC/AAC antes de publicar arquivo.
- Importação SAF de arquivo de áudio existente, com cópia ao armazenamento privado.
- TTL 7/14/30 dias, padrão 14; expiresAt e purge só de cópias offline.
- RequestsScreen: seletor de validade, Baixar offline e Importar MP3/WAV, nos shells telefone e Presentation. Nova cópia/falha não remove pedido inbox; descarte pelo usuário segue separado.
- Idempotência evita duplicar cópia válida do mesmo requestId.
- Testes JVM de policy para validade, fronteiras, URL HTTPS, bloqueios de host, MIME e nome seguro.
- Build da feature offline ainda não foi aprovado.

## Próxima sequência
1. Consultar #173 até conclusão e confirmar compile/JUnit, instrumentação, APK e reports.
2. Se falhar, ler log do job e corrigir somente causa comprovada.
3. Baixar relatórios e contar testes após sucesso.
4. Expandir testes do Store (part/interrupção/size/MIME/signature/purge/durabilidade).
5. Criar tela da Biblioteca Offline: lista, abrir/tocar via Media3, validade restante, remover e associar pedido.
6. Avaliar WorkManager compatível API23 para cleanup periódico; manter limpeza ao abrir. Execução de periodic work não é pontual em Doze.
7. Revisar ACK/preparar próxima para respostas ambíguas; migrar ADMIN_TOKEN para Android Keystore.
8. Continuar player Media3, fila, reconexão, UX teclado/mouse/hot-plug e testes físicos.

## Regras
- Somente feature/android-foundation.
- Não alterar Windows/PC, main, workflow Windows ou fazer merge.
- Manter minSdk 23; sem root/Shizuku/privileged API como requisito.
- Não declarar teste físico a partir do emulador.
- Registrar cada alteração/resultado nos Markdown.

## Documentos obrigatórios para retomada
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-165.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-166.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md.

## COMANDO DE RETOMADA
```text
CONTINUE O LYRAVOXEN ANDROID / DESKTOP DeX A PARTIR DO ESTADO REAL DO GITHUB. Repositório jabesguitar/Lyravoxen, branch feature/android-foundation. Leia todos os documentos de continuidade listados em RETOMADA_ATUAL.md e consulte HEAD e GitHub Actions antes de alterar código. Builds #165 e #166 SUCCESS; #166 run 47145048035, APK artifact 15747560955. A implementação offline de Pedidos está no código, mas ainda NÃO homologada: OfflineRequestStore privado, download HTTPS de arquivo de áudio direto, bloqueio YouTube/googlevideo, limite 100 MiB, SHA-256/magic bytes, SAF import, TTL 7/14/30, purge de cópias e UI Baixar offline/Importar MP3-WAV em telefone e Presentation. Builds #169/#170/#171 falharam por unresolved reference savedOffline; correção commit 8a1cc936dcd742d74cc4f65a7f30b25562993b47, Build #173 run 47150284691. Primeiro confirmar status #173, revisar log, tests, instrumentação, APK e artefatos. Em seguida ampliar testes do store e implementar tela de Biblioteca Offline/Media3, cleanup periódico API23, ACK seguro e Android Keystore. Trabalhar APENAS em feature/android-foundation; não alterar Windows/PC, main, workflow Windows, não fazer merge; manter minSdk 23; não confundir emulador com teste físico; registrar tudo nos Markdown.
```
