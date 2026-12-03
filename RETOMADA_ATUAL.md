# RETOMADA_ATUAL — Lyravoxen Android / Desktop DeX
Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/android-foundation`
HEAD de código consultado: `57e4b2917aae62efa130407b6e6d3e81be8858b2`
Último commit documental antes deste arquivo: `6b3c2feec45f1542d6526ebd04e8c70373ec3d31`
Código Android aprovado mais recente: #174, commit `ff1801ceb2343869e305dfcf293e5edddb8725d8`.
Reconsulte HEAD porque esta atualização documental será um novo commit.

## Estado confirmado
- #174 / run 47151164052: SUCCESS final; 42 unitários +1 instrumentado; zero erros/falhas/ignorados; APK artifact 15748084880; reports artifact 15750330952. Artefatos expiram 17/12/2026. Instrumentação em emulador API35 com display virtual 1280x720; NÃO comprova HDMI/DP físico.
- Builds #175–#182 foram criadas para hardening do OfflineRequestStore. Na última consulta:
  - #175 run 47154459387: instrumentação em andamento; compilação/JUnit SUCCESS.
  - #176 run 47154503524: instrumentação em andamento; compilação/JUnit SUCCESS.
  - #177 run 47155326634: instrumentação em andamento; compilação/JUnit SUCCESS.
  - #178 run 47155483854: compilação/JUnit em andamento.
  - #179 run 47155518211: compilação/JUnit em andamento.
  - #180 run 47155615231: compilação/JUnit em andamento.
  - #181 run 47155663303: compilação/JUnit em andamento.
  - #182 run 47155756330: compilação/JUnit em andamento; este corresponde ao HEAD de código mais novo.
- Nenhum dos #175–#182 tinha falha/conclusão final ou artefatos na última consulta. O endpoint de logs dos jobs ativos retornou BlobNotFound; não interpretar como falha.
- Resultado esperado #182: 42 testes unitários +5 instrumentados (1 desktop secondary display +4 OfflineRequestStore); confirmar em XMLs, não assumir.

## Alterações offline em validação
- `OfflineRequestStore.kt`: backup `index.json.bak`, gravação temp com fd.sync, promoção via rename, fallback de restauração, recuperação do backup se índice ausente/corrompido, preservação do JSON danificado para diagnóstico, canonical path confinando arquivo ao diretório privado.
- `all()` retorna lista segura sem crash e expõe `storageWarning()` quando o catálogo não pode ser lido. Arquivos/índice corrompido ficam preservados.
- `MainActivity.kt`: startup purge/list em Dispatchers.IO; aviso na tela Pedidos para telefone e Presentation; download/import + refresh do catálogo em IO.
- Novo arquivo `OfflineRequestStoreInstrumentedTest.kt`: 4 testes de recuperação, path safety, backup e índice corrompido sem backup.
- Comparação cumulativa desde #174 confirmou somente os três arquivos Android acima e documentação Android; sem arquivos Windows/PC, sem workflow alterado, sem main ou merge.

## Próxima ação obrigatória
1. Reconsultar os oito Actions #175–#182 e continuar até conclusão/artefatos. #182 é a validação principal. Não cancelar nem fazer rerun enquanto ativos.
2. Baixar os reports #182; conferir XML JUnit unitário + instrumentado, contagem exata e logs da instrumentação. Baixar APK e verificar tamanho/digest.
3. Se falhar, corrigir somente erro comprovado e registrar log/causa/commit. Não tratar BlobNotFound como falha.
4. Se verde, ampliar testes reais de armazenamento: persistência ao reconstruir Store, ContentResolver import, tamanho máximo, MIME falsificado, interrupção, purge idempotente e falha de escrita.
5. Construir tela/visualização Biblioteca Offline independente da inbox, mostrando cópias mesmo depois de o pedido original sair da fila; título, tamanho/formato, validade, importar/origem, tocar/abrir/remover.
6. Reutilizar o Media3/LocalAudioService/MediaController já existente; tocar apenas após ação explícita, sem autoplay.
7. Implementar limpeza programada WorkManager compatível API23; mínimo 15 minutos e execução inexata sob Doze, manter purge ao iniciar/abrir.
8. Migrar ADMIN_TOKEN de SharedPreferences para Android Keystore, com migração reversível e fallback confirmado antes de apagar o segredo antigo.
9. Rever ACK de setnext, reconexão/retry sem perda de pedido; não tocar Windows/PC.
10. Expandir teste DeX: foco/teclado/mouse/hot-plug/múltiplos displays/rotação/sleep-wake; depois homologação física por modelo/cabo/dock.

## Regras invariáveis
- Trabalhar somente `feature/android-foundation`.
- NÃO alterar `main`; NÃO fazer merge.
- NÃO modificar Windows/PC, serviços ou workflows Windows.
- minSdk 23; sem root ou Shizuku.
- Não concluir compatibilidade de vídeo por USB Host. DP Alt Mode é específico do SKU/firmware.
- Não integrar DisplayLink Direct sem autorização escrita Synaptics para runtime/redistribuição.
- Diferenciar CI, instrumentação em emulador e homologação física.
- Registrar cada avanço e problema em Markdown.

## Documentos obrigatórios
Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_FEATURE_PARITY.md, docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md e docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md.

## COMANDO PARA PRÓXIMO CHAT
```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO ESTADO REAL DO GITHUB. Repo jabesguitar/Lyravoxen; branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e todos os docs listados em RETOMADA_ATUAL.md. Consulte HEAD, árvore Git, Actions #175–#182 e artefatos. #174 é a última build final aprovada (run 47151164052, commit ff1801ceb2343869e305dfcf293e5edddb8725d8, 42 unitários +1 instrumentado, APK 15748084880, reports 15750330952). #175–#182 validam hardening do OfflineRequestStore; último HEAD de código 57e4b2917aae62efa130407b6e6d3e81be8858b2. Na última consulta #175–#177 estavam na instrumentação e #178–#182 na compilação/JUnit, sem falha declarada/artefato; reconsultar até conclusão. #182 deve cobrir 42 unitários +5 instrumentados (confirmar XML). Mudanças: backup e recuperação index.json, canonical path guard, aviso de integridade sem crash, operações de catálogo em Dispatchers.IO e 4 novos testes instrumentados. Se falhar, corrigir somente erro dos logs. Depois de CI aprovado, implementar Biblioteca Offline independente da inbox e integrar tocar/remover/validade com Media3/MediaController existente. Próximas: WorkManager API23, Android Keystore para ADMIN_TOKEN, ACK setnext seguro, reconexão, testes DeX com teclado/mouse/hot-plug/multi-display e homologação física. NÃO alterar main, NÃO fazer merge, NÃO tocar Windows/PC ou workflow Windows. Manter minSdk23, sem root/Shizuku. Não confundir emulador com teste físico. Registrar tudo em Markdown. Não recomeçar nem repetir etapas concluídas.
```
