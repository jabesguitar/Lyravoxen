# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/android-foundation`
HEAD de código mais recente: `57e4b2917aae62efa130407b6e6d3e81be8858b2` (Build #182 em validação no último estado consultado).
HEAD documental muda após esta atualização: consultar a ref antes de continuar.
Última build final aprovada de referência antes da série offline: #174, commit `ff1801ceb2343869e305dfcf293e5edddb8725d8`.

## Builds e CI
- **#174 SUCCESS** run 47151164052: 42 unitários +1 instrumentado; APK 15748084880, reports 15750330952. Artefatos expiram 17/12/2026.
- **#175 SUCCESS** run 47154459387 commit 7d0765c: XML baixado e conferido, 42 unitários +1 instrumentado, zero falhas; APK artifact 15750527899; reports 15751217114.
- **#176 SUCCESS** run 47154503524 commit ad04a54: XML conferido, 42 unitários +4 instrumentados, zero falhas; APK 15751309347; reports 15749624030.
- **#177 SUCCESS** run 47155326634 commit 278d313: XML conferido, 42 unitários +4 instrumentados, zero falhas; APK 15752235268; reports 15750029284.
- **#178** run 47155483854 commit efd9e1a: instrumentação em andamento na última consulta; compilação/JUnit SUCCESS.
- **#179** run 47155518211 commit 8f957e6: instrumentação em andamento; compilação/JUnit SUCCESS.
- **#180 FAILURE** run 47155615231 commit 43b3f1e: log exato revela `Unresolved reference withContext` em MainActivity.kt linhas 596 e 814. Corrigido em commits posteriores.
- **#181** run 47155663303 commit 7e000e7: instrumentação em andamento; compilação/JUnit SUCCESS. Qualificou dispatcher.
- **#182** run 47155756330 commit 57e4b29: HEAD de código. Instrumentação em andamento na última consulta; compilação/JUnit SUCCESS. Refatoração definitiva de refresh de save/import para IO. Esperado 42 unitários +5 instrumentados; confirmar XML e APK.
- Para runs #178, #179, #181 e #182, consultar Actions até conclusão e buscar relatórios/APK. O último run (#182) é a validação final mais importante desta série. Não declarar sucesso sem XMLs.
- Logs #180: `Unresolved reference 'withContext'` (two callback sites). #181 e #182 compilaram com essa correção; não repetir #180 porque commits posteriores substituem o código.
- Relatórios #175, #176 e #177 foram baixados e inspecionados diretamente; 0 failures/errors/skipped. Artefatos da série expiram em 17/12/2026. Detalhes e digests completos em `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md`.

## Alterações sob validação
- `OfflineRequestStore.kt`: backup recuperável `index.json.bak`, escrita temp + fd.sync + replace por rename, recuperação do backup, preservação do JSON corrompido, canonical path confinando ações de arquivo ao diretório privado.
- `all()` expõe `storageWarning()` e não encerra a tela se o catálogo estiver corrompido sem backup; arquivos ficam preservados.
- `MainActivity.kt`: startup purge/list e atualização dos arquivos após download/import em Dispatchers.IO; aviso de catálogo dentro da aba Pedidos nos dois shells.
- `OfflineRequestStoreInstrumentedTest.kt`: 4 testes novos (corrupt primary/backup recovery, path traversal purge, backup retention, corrupt no backup warning/preservation).
- Diff desde #174: arquivos Android acima + documentação. Nenhum Windows/PC, workflow Windows ou main modificado; nenhum merge.

## Prioridade imediata
1. Consultar runs #178/#179/#181/#182, capturar logs, XMLs e artefatos. Para #182, baixar APK e reports e inspecionar contagens. Se falhar, corrigir somente causa comprovada.
2. Aumentar testes reais de OfflineRequestStore: ContentResolver import, reload/reconstruction, limite bytes, MIME/header falso, interrupção, purge idempotente, falha de escrita e recuperação quando os dois índices são inválidos.
3. Criar tela Biblioteca Offline independente da inbox; deve listar cópias salvas ainda que a inbox descarte o pedido, mostrar título/tamanho/formato/data/validade e oferecer Tocar/Abrir/Remover.
4. Reutilizar o Media3/LocalAudioService/MediaController atual, sem segundo player e sem autoplay.
5. Implementar limpeza periódica WorkManager compatível API23, considerando mínimo de 15 minutos e execução inexata por Doze; manter purge ao iniciar/abrir.
6. Migrar ADMIN_TOKEN de SharedPreferences para Android Keystore com migração reversível e confirmar gravação antes de apagar o segredo antigo.
7. Testar ACK setnext, reconexão/retry sem perda do pedido. Não alterar Windows/PC.
8. Rever usesCleartextTraffic após mapear os caminhos LAN atuais.
9. Expandir foco, teclado, mouse, hot-plug e multi-display; homologar em hardware físico.

## Regras fixas
- Somente `feature/android-foundation`.
- NÃO alterar `main`, NÃO fazer merge.
- NÃO modificar arquivos, serviços ou workflows Windows/PC.
- minSdk 23; sem root/Shizuku.
- Não confundir USB Host com vídeo DP Alt Mode; verificar SKU/firmware.
- Não integrar DisplayLink Direct sem autorização escrita para produção/redistribuição.
- Distinguir CI, emulador e homologação física.
- Registrar avanços e problemas em Markdown.

## Leitura obrigatória
`MEMORIA_CONTINUA.md`, `docs/ANDROID_PROJECT_CONTEXT.md`, `docs/ANDROID_ARCHITECTURE.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_FEATURE_PARITY.md`, `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md` e `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md`.

## COMANDO PARA PRÓXIMO CHAT
```text
CONTINUE LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e todos os documentos Android listados em RETOMADA_ATUAL.md. Consulte HEAD, árvore Git e Actions. #174 é build de referência SUCCESS (42 unitários +1 instrumentado). #175, #176 e #177 também SUCCESS com relatórios XML verificados (42 unitários +1, +4 e +4 instrumentados respectivamente). #180 falhou por Unresolved reference withContext nas linhas 596/814 de MainActivity; correção posterior nos commits #181 e #182. HEAD de código mais recente na última conferência: 57e4b2917aae62efa130407b6e6d3e81be8858b2, run #182 47155756330; compilação/JUnit SUCCESS e instrumentação em andamento, esperado 42 unitários +5 instrumentados. Confirme resultado final e artefatos #178/#179/#181/#182, especialmente #182; baixe reports, leia XMLs e APK antes de continuar. A série endureceu index.json com backup/recuperação, path confinement, aviso de corrupção e IO fora da UI. Depois construir Biblioteca Offline independente da inbox, reutilizando Media3/MediaController existente, com Tocar/Remover/validade. Em seguida WorkManager API23, Android Keystore ADMIN_TOKEN, ACK setnext seguro, reconexão e testes de teclado/mouse/hot-plug/multimonitor. Somente feature/android-foundation; NÃO alterar main, NÃO fazer merge, NÃO tocar Windows/PC ou workflows Windows; manter minSdk23, sem root/Shizuku. Não tratar emulador como homologação física. Registrar tudo em Markdown e não reiniciar o projeto.
```
