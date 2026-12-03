# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026 — sessão de continuidade após Build #174 e correção SAF #209.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/android-foundation`
**HEAD observado antes desta atualização:** `f88de1e13d045ad3d6a18aff55785279a5b89fea` (commit de código). A atualização documental cria outro commit; reconsultar HEAD ao retomar.
**Último commit documental desta sessão:** `f0902cda8ad501862180a3c76823b7a5f059c762`.

## Resultado #174
- Run `47151164052`, commit `ff1801ceb2343869e305dfcf293e5edddb8725d8`: SUCCESS completo.
- Compile Android, 42 unitários, 1 instrumentado (Presentation/display secundário virtual API35), APK e reports upload.
- APK artifact `15748084880`; reports artifact `15750330952`.
- Isto confirma #174, mas não valida sozinho a Biblioteca Offline adicionada posteriormente.

## Estado atual e problema que está sendo corrigido
- Código da OfflineRequestStore e tela OfflineLibraryScreen existem. Biblioteca separa cópias locais da inbox, usa Media3/MediaController existente, sem autoplay e deve preservar fila.
- #206 run `47162696191` falhou em instrumentação: ContentResolver não reconheceu metadados de áudio do provider fixture.
- #207 run `47164333106` e #208 run `47164480446` falharam em compileDebugAndroidTestKotlin: provider de teste não implementava a assinatura obrigatória `queryRoots(projection)`.
- Correção enviada no commit `f88de1e13d045ad3d6a18aff55785279a5b89fea`, arquivo `android/app/src/androidTest/java/com/lyravoxen/android/data/OfflineTestAudioProvider.kt`: assinatura de queryRoots recebe projection e retorna somente as colunas pedidas.
- Provider é exclusivamente de androidTest; validação de produção não foi afrouxada.
- Build #209 run `47166127254`, commit `f88de1e...`: foi criado, inicialmente queued. **A conclusão ainda precisa ser verificada**. Não declarar correção aprovada antes de #209 passar e XMLs serem inspecionados.
- Atualização detalhada dos runs e commits: `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-REQUESTS.md`.

## Ordem de continuação
1. Consultar o HEAD e #209. Buscar logs e workflow artifacts. Confirmar 42 unitários + 11 instrumentados esperados no XML (10 OfflineRequestStore +1 Presentation/display), sem falhas, e baixar APK.
2. Se #209 falhar, agir só sobre o erro reproduzido no provider SAF. Verificar authority/manifest de androidTest, queryRoots/queryDocument/queryChildDocuments/getType/OpenableColumns e permissões URI.
3. Validar Biblioteca Offline: cópia preservada quando inbox é removida; item ausente continua visível com Tocar desabilitado; reprodução somente explícita; Media3 fila existente preservada; remover item pausado da playlist antes do arquivo; não permitir apagar enquanto tocando. Nenhum I/O de filesystem durante composição Compose.
4. A seguir: WorkManager cleanup API23 (periodic mínimo 15 minutos e execução inexata sob Doze; manter purge em startup/abertura).
5. Depois: Android Keystore para requests_token / ADMIN_TOKEN com migração reversível, sem apagar legado antes de validar leitura/gravação.
6. Mapear ACK de Pedidos e respostas ambíguas antes de mudar comportamento; preservar inbox em falha/rede instável.
7. Avançar player/fila/reconexão, teclado/mouse/foco/hot-plug/múltiplos monitores/sleep-wake.
8. Fazer pesquisa e homologação real por SKU/cabo/dock/monitor. Emulador não prova DeX físico, DP Alt Mode, HDMI ou DisplayLink.

## Regras que não podem ser violadas
- Trabalhar somente em `feature/android-foundation`.
- **NÃO alterar `main`, NÃO fazer merge.**
- **NÃO alterar Windows/PC, seus serviços ou workflows Windows.**
- Manter `minSdk 23`. Sem root/Shizuku.
- Nenhum arquivo/serviço Windows é requisito para operação desktop Android independente; controle Windows pode continuar integração opcional.
- Distinguir CI, emulador, teste simulado e homologação física.
- Registrar commits, erros, soluções, resultados, artifacts e próximas ações em Markdown.
- Não confundir funcionalidades implementadas com paridade concluída.

## Documentos de continuidade para leitura
- `MEMORIA_CONTINUA.md` (histórico global; tem decisões antigas de Windows, aplicar o estado ativo Android descrito neste arquivo).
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

## COMANDO PARA O PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB — NÃO RECOMECE.

Repo: jabesguitar/Lyravoxen
Branch: feature/android-foundation

Primeiro consulte o HEAD atual, árvore Git, commits recentes e GitHub Actions. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e todos os documentos Android listados em RETOMADA_ATUAL.md.

Build #174 (run 47151164052; commit ff1801c) está confirmado SUCCESS: 42 unitários + 1 instrumentado em display secundário virtual API35; APK 15748084880; reports 15750330952. Isso não basta para aprovar a Biblioteca Offline posterior.

A OfflineRequestStore e OfflineLibraryScreen já existem. #206 falhou em teste SAF de ContentResolver. #207/#208 falharam porque OfflineTestAudioProvider não implementava queryRoots(projection). Correção enviada em f88de1e13d045ad3d6a18aff55785279a5b89fea, somente em androidTest. Build #209 run 47166127254 valida essa correção e estava queued na última consulta. Confirme #209 completo, inspecte job/logs/artifacts e XML; esperado 42 unitários + 11 instrumentados (confirmar, não presumir). Não declarar aprovado sem APK e relatórios do commit correto.

Se #209 falhar, corrigir somente falha comprovada do fixture SAF (manifest/authority/queryRoots/queryDocument/queryChildDocuments/getType/OpenableColumns/permissões). Não afrouxar validação da produção.

Após #209 verde: validar Biblioteca Offline e Media3; depois implementar WorkManager cleanup minSdk23, Android Keystore com migração reversível, ACK seguro/reconexão e testes desktop Android de teclado/mouse/foco/hot-plug/multimonitor/sleep-wake. Preservar fila Media3, sem autoplay, sem I/O na composição Compose, sem apagar cópias em falha.

NÃO alterar main; NÃO fazer merge; NÃO tocar Windows/PC/workflows Windows; minSdk23; sem root/Shizuku. Desktop Android precisa ser independente; controle de PC é opcional. Diferenciar emulador de teste físico. Salvar todo avanço e erros em Markdown e atualizar RETOMADA_ATUAL.md a cada checkpoint.
```
