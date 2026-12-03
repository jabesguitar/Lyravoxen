# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026 — checkpoint de encerramento desta conversa.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/android-foundation`

**Commit de código desta etapa:** `f88de1e13d045ad3d6a18aff55785279a5b89fea` — correção do contrato `DocumentsProvider.queryRoots(projection)`, somente em `androidTest`.
**Último commit documental enviado nesta etapa:** `6d02d0e13a49a05d4f64964cb078ea07f198afbf`. As atualizações documentais subsequentes podem avançar o HEAD; consultar a ref real ao retomar.
**Build pendente no instante do último polling:** #209, run `47166127254`, URL https://github.com/jabesguitar/Lyravoxen/actions/runs/47166127254.

## Estado de compilação #209 — ainda não finalizado nesta conversa
- Commit testado pelo run: `f88de1e13d045ad3d6a18aff55785279a5b89fea`.
- Setup, checkout, JDK 17, Android SDK e Gradle: SUCCESS.
- `processDebugResources + compileDebugKotlin + testDebugUnitTest`: SUCCESS.
- KVM/TCG: SUCCESS.
- `connectedDebugAndroidTest`: IN_PROGRESS na última consulta.
- `assembleDebug`, upload APK e upload de reports: pendentes.
- Artifacts: ainda não publicados no último polling.
- Logs retornaram BlobNotFound enquanto job estava em execução; isso não deve ser interpretado como falha.
- Próximo passo imediato: consultar #209 até conclusão, puxar logs/artifacts e ler todos XMLs JUnit. Esperado conforme o código: 42 unitários + 11 instrumentados (10 OfflineRequestStore + 1 Presentation), mas declarar somente o que os XMLs confirmarem.

## Builds confirmados e histórico recente
- #174 — run 47151164052 — commit ff1801ceb2343869e305dfcf293e5edddb8725d8 — SUCCESS completo; 42 unitários +1 instrumentado em emulador API35 com display secundário virtual; APK artifact 15748084880; reports 15750330952.
- #183 — run 47157638705 — commit 174c9956f0dea1b48718b920d0ddefe17c15b881 — SUCCESS registrado, 42 unitários +10 instrumentados; APK 15752331517; reports 15753775291. Esta é a referência verde para a expansão do storage offline, mas antecede a tela Biblioteca Offline e o provider SAF mais recente.
- #206 — run 47162696191 — falhou na instrumentação SAF: ContentResolver não reconheceu o fixture como áudio.
- #207 — run 47164333106 — falhou em compileDebugAndroidTestKotlin: provider não implementava `queryRoots(projection)`.
- #208 — run 47164480446 — repetiu falha de assinatura `queryRoots(projection)`; warnings D8/R8 de metadata Kotlin durante dexing de testes também apareceram, mas a falha fatal explícita foi o membro abstrato não implementado.
- #209 — corrige exclusivamente o fixture/provider de teste. Status final precisa ser consultado.

## Implementado no código Android
- Aplicativo Android nativo Kotlin/Jetpack Compose, minSdk 23.
- Workspace adaptativo em telefone e monitor externo com Presentation, tiers compacto/expandido/largo e estado compartilhado.
- Navegação inicial Ao Vivo, Letras, Próxima, Bíblia e Ajuda; Pedidos e Biblioteca Offline adicionados.
- Player Media3/ExoPlayer + MediaSessionService e MediaController existentes, para reutilização. Fila nativa completa e auto-advance ainda pendentes.
- Cliente Android para o Worker de Pedidos/Cloudflare, inbox persistente, parsing #LYRA/texto simples, deduplicação, polling e backoff/reconexão inicial.
- Download offline de arquivo direto HTTPS, bloqueio YouTube/googlevideo, redirects limitados, limite 100 MiB, .part, SHA-256, MIME/magic-byte, índice/backup, recuperação e proteção de caminho canônico.
- Importação de áudio pela SAF, TTL 7/14/30 dias, separação entre inbox e cópia local.
- Tela Biblioteca Offline independente, ações de tocar/remover/atualizar; deve continuar mantendo cópia mesmo se pedido cloud for removido.
- Regras Media3: sem autoplay; preservar playlist existente; usar addMediaItem/seek/prepare/play; retirar referência pausada da fila antes de excluir arquivo; bloquear exclusão enquanto a cópia estiver tocando.
- Arquivos ausentes devem continuar visíveis e com Tocar desabilitado. Não fazer I/O de filesystem durante composição Compose.

## Pendências técnicas priorizadas
1. Finalizar #209 e comprovar SAF/importação pelos XMLs.
2. Expandir testes do armazenamento: import válido/inválido, hash/bytes, tamanho máximo, falha parcial, rede interrompida, reload, TTL, purge, remoção, índice corrompido/backup, path traversal e preservação da inbox.
3. Validar UI Offline + Media3/playlist no emulador e depois aparelho real.
4. Agendar limpeza com WorkManager compatível com API23. Não adotar WorkManager 2.12.0, que elevou minSdk para 24; avaliar 2.11.2 e suas transitivas. PeriodicWorkRequest: intervalo mínimo 15 min e execução inexata sob Doze. Manter limpeza no startup/abertura.
5. Migrar token Pedidos para Android Keystore AES/GCM, com migração reversível e testes; só apagar token legado depois de validar leitura/decriptação.
6. Auditar ACK `setnext` e respostas ambíguas; nunca remover inbox por uma resposta de rede incerta.
7. Robustez de reconexão, estado offline, fila local, próxima música e auto-advance totalmente Android.
8. Portar Biblioteca geral, letras/cues/sync, Bíblia/cache, backup/restore, voz/áudio local e integração Holyrics como recurso opcional.
9. Cobertura DeX: teclado, mouse, foco, atalhos, hot-plug, mudança de resolução/rotação, múltiplos displays e sleep/wake.
10. Homologação física por SKU/modelo, firmware, cabo, dock, PD e monitor. Emulador/display virtual não confirma DP Alt Mode/HDMI/DeX físico.
11. Documentar cada etapa nos arquivos Markdown e atualizar este arquivo de retomada.

## Regras absolutas
- Somente `feature/android-foundation`.
- NÃO alterar `main`; NÃO fazer merge.
- NÃO modificar Windows/PC, serviços Windows, seus arquivos ou workflows Windows.
- Manter minSdk 23; sem root e sem Shizuku.
- O desktop Android deve ser independente; controle Windows é recurso opcional, não dependência.
- Distinguir CI, emulador, teste simulado e homologação física.
- Não enfraquecer segurança/validação de produção apenas para passar fixture.

## Arquivos de continuidade que devem ser lidos
- `MEMORIA_CONTINUA.md` — histórico global; o bloco final Android/DeX atualiza a prioridade anterior.
- `docs/ANDROID_PROJECT_CONTEXT.md`
- `docs/ANDROID_ARCHITECTURE.md`
- `docs/ANDROID_IMPLEMENTATION_LOG.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md`
- `docs/ANDROID_CONTINUITY_2026-12-03_DESKTOP-PROFILE.md`

## COMANDO PARA INICIAR O PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. NÃO RECOMECE E NÃO PEÇA PARA EU EXPLICAR O PROJETO NOVAMENTE.

Repositório: jabesguitar/Lyravoxen
Branch: feature/android-foundation

PRIMEIRA TAREFA OBRIGATÓRIA:
1. Consulte o HEAD real da branch, árvore Git e últimos commits.
2. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e TODOS os documentos Android listados em RETOMADA_ATUAL.md.
3. Consulte GitHub Actions #209: https://github.com/jabesguitar/Lyravoxen/actions/runs/47166127254
   Commit esperado: f88de1e13d045ad3d6a18aff55785279a5b89fea.
   No último polling desta conversa: compile principal SUCCESS, KVM/TCG SUCCESS, connectedDebugAndroidTest IN_PROGRESS, APK e artifacts pendentes.
4. Não assuma sucesso. Consulte status final, logs, APK/artifact e relatórios XML. Confirme contagens reais (esperadas 42 unitários +11 instrumentados) e falhas/ignorados.
5. Se falhar, corrija somente a causa comprovada no fixture SAF/provider. #206 falhou por ContentResolver não reconhecer o áudio; #207/#208 falharam por queryRoots(projection) ausente. A correção #209 está exclusivamente em androidTest. Não afrouxe segurança de produção.
6. Depois de #209 verde, validar Biblioteca Offline e Media3 antes de seguir.

CONTEXTO JÁ IMPLEMENTADO:
- App Android nativo Kotlin/Compose, minSdk23.
- Workspace adaptativo telefone/monitor externo com Presentation e tiers COMPACT/EXPANDED/LARGE.
- Player Media3/ExoPlayer/MediaSessionService e MediaController já existem.
- Pedidos Cloudflare/Worker, inbox persistente, #LYRA, polling/backoff inicial.
- OfflineRequestStore com HTTPS direto, bloqueio YouTube/googlevideo, redirects limitados, 100MiB, .part, SHA-256, magic bytes/MIME, índice/backup/recuperação/path guard e TTL 7/14/30.
- Importação SAF e tela Biblioteca Offline independente já estão no código, mas ainda sem aprovação final do CI mais recente.
- Tela offline usa Media3 existente, sem autoplay; preservar fila com addMediaItem/seek/prepare/play; remover referência pausada antes do arquivo; bloquear remoção se está tocando.
- Pedido cloud e cópia offline são independentes. Falha de download/import não pode apagar o pedido.
- Não fazer filesystem I/O na composição Compose; disponibilidade em Dispatchers.IO; arquivos ausentes seguem visíveis com Tocar desabilitado.

PRÓXIMAS ETAPAS:
A. Concluir #209 e validar XML/artifacts.
B. Expandir testes storage/SAF e UI/Media3, sem aumentar dependências desnecessariamente.
C. Implementar limpeza periódica WorkManager compatível API23: não usar 2.12.0 (minSdk24); avaliar 2.11.2; periodic mínimo 15 min, execução inexata sob Doze; manter purge ao iniciar/abrir.
D. Migrar token de Pedidos para Android Keystore AES/GCM com fallback/migração reversível; validar decrypt antes de apagar legado.
E. Mapear e corrigir ACK setnext/rede/reconexão com testes de respostas ambíguas, sem modificar Windows.
F. Avançar fila nativa, próxima/auto-advance, player offline e paridade dos módulos (letras, cues, Bíblia/cache, biblioteca, backup/restore, voz e Holyrics opcional).
G. Expandir teste DeX de teclado/mouse/foco/atalhos/hot-plug/multimonitor/rotação/sleep-wake e fazer homologação física por modelo/cabo/dock/monitor.

REGRAS:
- NÃO alterar main.
- NÃO fazer merge.
- NÃO tocar Windows/PC nem workflows Windows.
- Somente feature/android-foundation.
- minSdk23, sem root, sem Shizuku.
- Desktop Android independente; PC opcional.
- Diferenciar CI/emulador de homologação física.
- Pesquisar tecnologias/repositórios atuais, priorizando AndroidX/Jetpack/Media3 e projetos open-source maduros/licenças compatíveis; conferir minSdk e licença antes de adotar dependências.
- Registrar toda alteração, teste, erro, correção, SHA, build e artefato em Markdown e manter RETOMADA_ATUAL.md sincronizado.
- Não parar em progresso cosmético; executar o máximo tecnicamente possível com mudanças pequenas, testadas e seguras.
```
