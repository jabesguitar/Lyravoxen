# STATUS — atualização 12/12/2026 — hash cancelável no caller de sessão

## Branch e CI
- Branch: `feature/ai-sync-original-left` (Principal). Equipe congelada; main/Android/APK/DeX/layout não alterados.
- CI #3879 / run `49001335342` / SHA `c977b2a`: SUCCESS 6/6.
- CI #3880 / run `49003285189` / SHA intermediário `70b1ecc`: em execução na última consulta. Esse SHA alterou o hash do orquestrador mas deixou as duas chamadas finais sem token; provavelmente falhará no build por assinatura. Diagnosticar, não contar como validação.
- CI #3881 / run `49003298624` / SHA corrigido `3f869528d4075098c6f424155e14e6ca105a5936`: pendente/na fila. Esse SHA passa token em todas as quatro chamadas de hashing (antes/depois para vocal/playback).

## Implementação
- `AcousticAnchorCandidateProducer`: hash SHA-256 incremental em blocos de 1 MiB e validação RIFF/WAV com checagem de cancelamento.
- `VocalPlaybackIncrementalSessionOrchestrator`: mesma política incremental e cancelável aplicada ao hash de identidade de áudio antes/depois da extração; token encaminhado em todas as chamadas.
- A extração já recebe CancellationToken via API assíncrona. Ainda não se afirma interrupção interna de bibliotecas nativas/terceiros que não observem o token.

## Próximas ações
1. Fechar #3880 e #3881, corrigindo apenas falhas comprovadas pelos logs.
2. Se #3881 passar, avaliar teste determinístico de cancelamento durante hashing no harness existente; não criar projeto de teste paralelo.
3. Continuar bloqueio externo de trust anchor/signer independente sem inventar chaves. Score acústico segue 92/100; validação acústica real permanece pendente.

---

# STATUS — atualização operacional 12/12/2026 (HEAD recente)

## Branch e escopo
- Branch de implementação: `feature/ai-sync-original-left` (Principal). Equipe permanece congelada; `main`, Android/APK/DeX e layout não foram alterados.
- HEAD de código: `c977b2af40fe293a1d3aeddf5b9ac29429830d46`. Commit documental mais recente: será o commit desta atualização.

## CI recente
- #3877 / run `49000032472` / SHA `58e5c42a0de826313b0530e148cdb4c7d60275c6`: SUCCESS 6/6 (Cloud Worker, Sync Windows/Ubuntu, Playwright, Build Windows, FlaUI Principal).
- #3878 / run `49001320416` / SHA intermediário `b4af9f694c3c73fd9763c50e8e365d16dcc5a256`: falhou em compile, pois duas chamadas de HashFile não receberam o token novo. Logs Ubuntu/Windows confirmaram CS7036; commit corrigido subsequente.
- #3879 / run `49001335342` / SHA corrigido `c977b2af40fe293a1d3aeddf5b9ac29429830d46`: pendente na fila na última consulta. Aguardar conclusão completa antes de considerar o código validado.

## Alteração em validação
- `AcousticAnchorCandidateProducer`: validação RIFF/WAV observa cancelamento ao percorrer chunks; SHA-256 de arquivos passou a ser incremental em blocos de 1 MiB com verificações do token.
- As quatro chamadas de hash (antes/depois da extração, em ambos os arquivos) passam o token; as duas validações WAV também.
- O extractor legado continua sendo um delegate síncrono sem token. O produtor verifica cancelamento imediatamente depois do retorno; cancelamento durante a execução interna do extractor ainda não é cooperativo.

## Bloqueio de trust e aceite acústico
- A composição mVocalToolkit recebe trust anchors públicos provisionados pelo host; nenhum trust anchor de produção foi encontrado. Não criar chave autoassinada local, chave de teste em produção nem trust store paralelo.
- Ainda não há evidência de corpus PT-BR autorizado, duas anotações independentes, adjudicação, holdout e gravações de teste operacional suficientes para declarar sincronismo real.
- Score acústico oficial permanece 92/100. CI, fixtures sintéticas e build não alteram esse score nem comprovam alinhamento acústico real.

## Próxima ação
1. Aguardar #3878 encerrar e #3879 executar sobre o SHA corrigido; analisar qualquer falha pelo job/log específico.
2. Se #3879 passar, avaliar teste determinístico de cancelamento durante hashing sem fixture flakey ou harness duplicado.
3. Retomar a dependência externa do signer independente e provisionamento legítimo de trust anchor; manter fail-closed enquanto não existir.

---



## 12/12/2026 — Plano iniciado 14E.2a (serialização do manifesto autorizado)
- Pré-condições: #3770 / run 48901511999 SUCCESS 6/6; artefatos x64 16584252890, portable 16584144925, installer 16584349891. Não repetir esses gates sem mudança relevante.
- Escopo registrado antes da implementação: adicionar serializer/deserializer JSON estrito do `AuthorizedSingingCorpusManifest` schema 1, enum Split como string estável, fixture sintética redigida e round-trip/rejeição em `Lyravoxen.OfflineTests`.
- Não modificar `run_validation_batch.py` nem `tests/fixtures/whisperx-evaluation/manifest.example.json` (`cases[]` permanece compatível); não tocar em áudio real, UI, player, timeline, Equipe, main ou Android.
- Critérios: `camelCase` determinístico, propriedade desconhecida e enum numérico/desconhecido rejeitados; validador C# existente permanece autoridade para autorização, hashes, caminhos, pares vocal/instrumental, split e anotações. CI deve passar antes de avançar para 14E.2b.
- Score acústico segue 92/100; etapa é interoperabilidade/segurança do manifesto, não prova de sincronismo real.


## Atualização 12/12/2026 — CI #3770 SUCCESS; 14E.2 contrato de manifesto
- #3770 / run `48901511999` / SHA testado `062c1b228c4f171da2d83172b460f6ea374b2804`: **SUCCESS 6/6**. Jobs: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright, build Windows, Desktop UI smoke/FlaUI. Smoke WPF passou.
- Artefatos #3770, não expirados; expiração `2027-03-11T23:53:14Z`: Windows x64 ID `16584252890` (88,334,140 bytes), portable ID `16584144925` (88,327,361 bytes), installer ID `16584349891` (62,774,466 bytes).
- HEAD atual de continuidade/documentação foi avançado para `0f779ea29f2a060668f11d5ed2a9855abbf24032`; a CI #3770 validou o commit de código `062c1b2` (o commit posterior altera apenas docs).
- Novo documento `docs/14E2_MANIFEST_INTEROP_CONTRACT.md` / commit `2a35ccc00d7c39b3531c25b327b4b15b35915923`: separa os contratos `cases[]` operacional, `BenchmarkCorpusManifest` schema 2 e `AuthorizedSingingCorpusManifest` schema 1; define plano 14E.2a–d sem introduzir campos arbitrários.
- Próxima execução: implementar 14E.2a DTO JSON/desserialização/fixture sintético do `AuthorizedSingingCorpusManifest` schema 1 e teste round-trip; manter `manifest.example.json` operacional intacto. Depois 14E.2b adapter/gate e 14E.2c testes.
- Score acústico oficial continua 92/100. Nenhum corpus PT-BR autorizado, anotação independente, adjudicação/holdout ou trust anchor passou a existir; fixtures/CI não contam como prova acústica.


## Atualização 11/12/2026 — #3769 SUCCESS e #3770 em validação
- Run #3769 / `48901375024` / commit `75e76cfd725aceefcae46161c8fd2dfceaa76c63`: **SUCCESS 6/6**, incluindo Cloud Worker, sync Windows/Ubuntu, Playwright, build Windows, Desktop UI smoke/FlaUI. A falha FlaUI #3764 não se repetiu.
- Build #3769 produziu e verificou três artefatos: Windows x64 `16583128166` (88,334,093 bytes), ZIP portátil `16583073127` (88,327,503 bytes), instalador `16582958370` (62,771,146 bytes). Expiração 2027-03-11 23:52:11 UTC. Este commit incluiu por breve período exigência incompatível no runner; não adotar como HEAD estável.
- Formato documentado restaurado em `062c1b228c4f171da2d83172b460f6ea374b2804`: somente quatro remoções, sem novas exigências de schema. HEAD atual da branch após atualização documental: `e0609a9ff194d66c1ef86dfe53bc6ec2d4e71122`.
- Run #3770 / `48901511999` / SHA testado `062c1b2...` está em andamento; Sync Ubuntu SUCCESS, Sync Windows, Cloud Worker e Playwright ainda em curso na última consulta. Confirmar resultado terminal.
- Não afirmar aumento funcional acústico. Score segue 92/100; corpus autorizado e evidência independente ausentes. Próxima tarefa: planejar integração entre modelo C# `AuthorizedSingingCorpusManifest` schema 1 (pares vocal/instrumental, rights/consent, anotações e split) e batch runner Python, com fixture/teste explícitos; ainda não implementar até compatibilidade definida.


## Atualização 11/12/2026 — #3769 e correção de formato do manifesto
- Commit #3769 / SHA `75e76cfd725aceefcae46161c8fd2dfceaa76c63` adicionou uma exigência `schema_version: 2`, `language: pt-BR`, `owner` e `created_at_utc` ao runner WhisperX. A revisão do fixture `tests/fixtures/whisperx-evaluation/manifest.example.json` e do guia mostrou que esse schema não pertence ao formato operacional publicado (`cases[]` com `id`, `audio`, `lyrics_file`).
- A exigência especulativa foi removida integralmente em `062c1b228c4f171da2d83172b460f6ea374b2804`; o runner voltou exatamente ao bloco documentado anterior. Não contar #3769 como validação de alteração funcional do manifesto.
- #3769 / run `48901375024` ainda em andamento no job build, depois de passar Cloud Worker, Sync Windows, Sync Ubuntu, Playwright, OfflineTests transacionais e smoke de inferência offline. Está em Setup Rust toolchain no checkpoint desta atualização.
- #3770 / run `48901511999` para o SHA corrigido `062c1b2` está pendente/na fila na última leitura. Verificar resultado terminal antes de declarar #3769/#3770 fechados.
- Não foi aplicado gate novo de manifesto. Próxima execução 14E.2 deve alinhar o schema Python e o `AuthorizedSingingCorpusManifest` já existente (schema C# 1) antes de introduzir campos; adicionar testes e fixture juntos para manter compatibilidade. Nenhum áudio/corpus foi criado ou alterado.
- Score acústico permanece 92/100; bloqueios externos de corpus autorizado, anotações independentes, adjudicação, holdout e trust anchor permanecem.


## 11/12/2026 — Retomada após Windows build #3764 e lotes 14E.1b–1c
- Falha inicial #3764 / run 48884902226 / SHA 511854578e7534fa9f44368d7511f3ef42bcf1d4 foi isolada no job Desktop UI smoke/FlaUI: timeout UIA3 FromHandle (0x800705B4) enquanto chamada COM ocorria dentro do callback EnumWindows; sync Windows/Ubuntu, Cloud Worker, Playwright e build Windows tinham passado.
- Correção integrada em #3765 / SHA 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5: EnumWindows coleta HWND/título/PID; FlaUI COM roda após a enumeração. #3765 SUCCESS 6/6, artefatos x64/portable/installer verificados.
- 14E.1b validado em #3767 (run 48889128092, SHA 025f5de5bb870170b3bee151f84d5a4e49ba7a4d); 14E.1c validado em #3768 (run 48891186680, SHA 95082637e040babccf973cb7d1c82905e7e7d8ab), SUCCESS 6/6; artefatos IDs 16578711026, 16578051210 e 16579055676.
- 14E.1 concluído no nível de código/CI. Validação acústica real segue bloqueada: faltam três pares PT-BR autorizados, evidência de consentimento, duas anotações independentes + adjudicação e holdout sem vazamento.
- Próxima melhoria segura: pré-validação fail-closed do schema cases do runner WhisperX antes de invocar o worker; contrato Python ainda não valida metadados de autorização e relacionamento vocal/playback. Não adicionar nem inventar mídia/direitos.
- Score acústico permanece 92/100. CI e fixtures não contam como avanço funcional acústico.
# STATUS — Estado operacional Principal (11/12/2026)

## Última CI validada
- Run: #3765 — https://github.com/jabesguitar/Lyravoxen/actions/runs/48887672473
- Resultado: SUCCESS 6/6 — Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, build Windows Principal e Desktop UI smoke (FlaUI).
- Commit: 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5.
- Artefatos: Windows x64 ID 16575950195; ZIP portátil ID 16575302020; instalador ID 16576000378. Todos não expirados na última leitura; expiração 11/03/2027 22:18:11 UTC.
- Correção #3764: EnumWindows agora coleta somente HWND/título/PID; FlaUI FromHandle é executado fora do callback, eliminando o timeout 0x800705B4. Nenhuma alteração no produto WPF.

## Estado de sincronismo
- 14F.9.3: extração vocal vazia termina em Failed, progresso 0/4, sem extração de playback e sem mapa/candidato. CI Sync Windows e Ubuntu passou na #3765.
- Orquestrador vocal→instrumental mantém binding/proveniência, cancelamento e NeedsReview; fixtures sintéticas não equivalem a evidência acústica real.
- Score acústico oficial permanece 92/100. Não inferir +5 p.p. funcional a partir de CI ou build.

## Próximos lotes
1. 14E.1: corrigir export de predições para marcar identidades como pendentes, sem assumir layer lead nem preencher occurrence/section automaticamente; adicionar regressões CI para CSV pendente e bloqueio de --require-identities.
2. 14E: só executar WhisperX contra corpus com pelo menos três gravações PT-BR distintas e autorizadas, vocal/playback relacionados, letras/revisões e consentimento para a avaliação.
3. 14A: trust anchor legítimo distribuído independentemente e manifesto assinado; nunca inventar chave de fornecedor ou confiar em hash proveniente do próprio manifesto.
4. 14D: campanha física em Intel i5 e Xeon; depende de acesso aos equipamentos.
5. 14F runtime/Holyrics: teste em playback real, seek, latência/jitter, projeção e aceite humano.

## Bloqueios e regras
- Nenhum corpus autorizado, evidência de consentimento, conjunto anotado independente, holdout ou trust anchor foi localizado nesta auditoria. Não declarar 14A/14E concluídos.
- Necessário duas anotações humanas independentes por palavra, terceira adjudicação, IDs section_id/occurrence_id/layer reais, holdout independente.
- Manter Principal-first; Equipe congelada até portagem final. Não tocar main, merge, Android/APK/DeX, layout, player, scheduler, timeline/cues ativa, projeção ou sync manual/fallback.
- Railway/OpenHands suspensa por decisão do usuário. Não acionar agentes externos não conectados/sem autorização.
- Próxima CI antes de qualquer novo push: verificar Actions ativas na branch.


## Atualização 11/12/2026 — CI #3766 e 14E.1b
- #3766 / 48889122614 / SHA bd19cf4287348d8ce467c1fe912d062bc83698e1: SUCCESS 6/6, inclusive FlaUI. Artefatos x64 16574664717, portable 16574024989, installer 16575274740.
- 14E.1b deixa section_id/occurrence_id/layer sem atribuição até anotação humana; teste de estrita incompletude está no commit 025f5de5bb870170b3bee151f84d5a4e49ba7a4d.
- #3767 com SHA 025f5de está queued; não marcar a suíte do novo teste como validada até #3767 completar.
- Score acústico continua 92/100; corpus PT-BR autorizado/holdout e trust anchor continuam bloqueios.


## 11/12/2026 — 14E.1b validado; CI #3767 SUCCESS
- Run #3767 / `48889128092` / SHA testado `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`: **SUCCESS 6/6**, terminou 11/12/2026 22:39:24 UTC. Jobs: Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, Build Windows Principal e Desktop UI smoke/FlaUI.
- O job Cloud Worker executou `tests/whisperx_evaluator_tests.py`; a regressão 14E.1b para identidades pendentes passou sem quebrar testes de score CTC, ocorrências/camadas ou medição de fases.
- `tools/whisperx-aligner/run_validation_batch.py`: `section_id`, `occurrence_id` e `layer` permanecem vazios em `predicted_words.csv` até anotação humana. Removida a atribuição presumida `layer=lead`. Palavra, timestamps e score preservados.
- `tests/whisperx_evaluator_tests.py`: teste de export pendente adicionado e executado na CI. A identidade em falta deve bloquear avaliação estrita `--require-identities`; não atribuir identidades com base em ordem prevista/texto/score.
- Artefatos #3767, não expirados; expiração `2027-03-11T22:27:24Z`: Windows x64 ID `16577245253` (88,334,127 bytes), portable ID `16576366496` (88,327,757 bytes), installer ID `16576132608` (62,782,632 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48889128092.
- #3766 / `48889122614` também SUCCESS 6/6 para o commit de export `bd19cf4`; #3767 valida o commit com teste `025f5de`.
- Limite de evidência: teste sintético CSV/identidade e CI não validam áudio, música, sincronismo acústico nem vocal→instrumental real. Não há corpus PT-BR autorizado, anotações independentes, holdout ou trust anchor. Score oficial permanece 92/100.

## 11/12/2026 — Lote 14E.1c validado; CI #3768 SUCCESS
- Run #3768 / `48891186680` / SHA `95082637e040babccf973cb7d1c82905e7e7d8ab`: **SUCCESS 6/6**, finalizado 11/12/2026 22:46:58 UTC. Jobs verdes: Cloud Worker, Sync Windows, Sync Ubuntu, Playwright, build Windows Principal e Desktop UI smoke/FlaUI.
- A etapa Cloud Worker `Test WhisperX evaluator diagnostics` executou `tests/whisperx_evaluator_tests.py` com o teste 14E.1c. O teste chama subprocess real `evaluate_alignment.py --require-identities`: export sem section/occurrence/layer retorna exit code 2 e `invalid_input`; cópia com as três identidades anotadas é aceita e produz relatório. CI confirmou.
- Commit de teste: `95082637e040babccf973cb7d1c82905e7e7d8ab`. O export de identidades pendentes é `bd19cf4287348d8ce467c1fe912d062bc83698e1`; o teste original 14E.1b foi `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`.
- Artefatos #3768, não expirados; expiração `2027-03-11T22:40:42Z`: Windows x64 ID `16578711026` (88,334,125 bytes), portable ID `16578051210` (88,327,567 bytes), installer ID `16579055676` (62,772,793 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48891186680.
- Status do sublote 14E.1: validação de contrato/export/teste/CI **concluída**. Isso não valida 14E real: não há corpus PT-BR autorizado de vocal+playback, anotação independente, adjudicação nem holdout disponíveis. Score acústico oficial continua 92/100.