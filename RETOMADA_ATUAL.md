# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: `feature/android-foundation`
Última correção de código: `8a1cc936dcd742d74cc4f65a7f30b25562993b47`
Sem alteração de main, Windows/PC ou merge.

## CI comprovado
- #165 SUCCESS: 38 testes unitários + 1 instrumentado.
- #166 SUCCESS: run 47145048035, commit 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39; APK artifact 15747560955, reports 15746311406.
- #167 SUCCESS: run 47149315886, commit 32d7653f363570c69721a8607d69fcb33847bd80; 38 unitários + 1 instrumentado; APK artifact 15747938570; reports 15748038465.
- #168 SUCCESS: run 47149346464, commit 3987558b8587a7a067b57bfe51cb2e6fbb1320c7; 42 unitários + 1 instrumentado; APK artifact 15749180270; reports 15749605673. XML verificados: 42 pass, 0 falhas/erros/ignorados.
- #169/#170/#171 falharam em MainActivity.kt por `Unresolved reference savedOffline`.
- #172 falhou em revisão anterior ao fix de escopo.
- #173 run 47150284691, commit 8a1cc936dcd742d74cc4f65a7f30b25562993b47; última consulta: in_progress na etapa compile, sem artefatos. Endpoint de logs retornou BlobNotFound; não prova falha nem sucesso.
- A camada offline tem CI verde parcial nos módulos/policy; integração da UI ainda depende de #173 ou posterior verde.

## Código implementado
- OfflineRequestStore: app-private, HTTPS direto, bloqueia YouTube/youtu.be/googlevideo e userinfo, limite 100 MiB, timeouts e até 5 redirects, .part, SHA-256 e assinatura de áudio MP3/WAV/M4A/OGG/FLAC/AAC.
- Importação SAF de áudio local para cópia interna.
- TTL 7/14/30 dias, default 14; metadata de expiração e purge apenas de cópias offline.
- RequestsScreen: seletor TTL, Baixar offline e Importar MP3/WAV em telefone e Presentation. Download/importação não remove a inbox; descarte manual segue separado.
- Idempotência para cópia válida existente; testes de política TTL, fronteiras, URLs e mime/name.
- Sem teste físico de download, reboot, armazenamento cheio ou reprodução offline.

## Próximas ações
1. Acompanhar #173 até conclusão e confirmar compile/JUnit, instrumentação, APK e reports.
2. Se falhar, ler log real e corrigir apenas causa demonstrada.
3. Depois de verde, baixar reports e conferir XML e APK/digest.
4. Expandir testes de armazenamento: parcial/interrupção, maxBytes, MIME/assinatura enganosa, purge idempotente e índice corrompido/disco cheio.
5. Criar painel Biblioteca Offline: lista, validade restante, excluir, abrir/tocar via Media3 e associar ao pedido.
6. Avaliar WorkManager API23, mantendo limpeza ao iniciar; não prometer horário exato em Doze.
7. Revisar ACK de setnext/remover em resposta ambígua; migrar ADMIN_TOKEN para Android Keystore.
8. Continuar fila Media3, auto-advance, reconexão, teclado/mouse/hot-plug e validação física.

## Documentos obrigatórios
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-165.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-166.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md.

## COMANDO DE RETOMADA
```text
CONTINUE O LYRAVOXEN ANDROID / DESKTOP DeX NO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Leia todos os documentos de continuidade em RETOMADA_ATUAL.md e consulte HEAD/Actions. Builds #165/#166 SUCCESS; #167 SUCCESS (38 unitários + 1 instrumentado, APK artifact 15747938570); #168 SUCCESS (42 unitários + 1 instrumentado, XML 42/42 aprovados, APK artifact 15749180270, reports 15749605673). Builds #169/#170/#171 falharam por `savedOffline` fora de escopo; correção #173 commit 8a1cc936dcd742d74cc4f65a7f30b25562993b47, run 47150284691, em andamento na última consulta. Primeiro validar #173 completamente (compile, unit tests, instrumentação, APK e artefatos). Se falhar, ler log e corrigir a causa real. Depois ampliar testes do Store, criar Biblioteca Offline com Media3, cleanup WorkManager API23, rever ACK seguro e Android Keystore. NÃO alterar Windows/PC, main ou workflow Windows; não fazer merge; manter minSdk 23; não declarar teste físico por emulador; registrar cada etapa em Markdown.
```