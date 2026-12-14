## RETOMADA — #4046 / motor híbrido

- Último código publicado b443c3cb171e5f7e1ad7dfa926bca52b79cea20d, [#4046](https://github.com/jabesguitar/Lyravoxen/actions/runs/49200505653) in_progress, conclusão pendente. Último verde confirmado #4045 (49199200283, e7751ac4fd305312c1b4271d721192bf99d7cd5f) 7/7 e artefatos conferidos. #4046 espelho IA tipado; nenhuma alteração XAML. Não alegar que a rota acústica já está ativa em links.
- Auditoria adicional do código: MainWindow.AiStudioWorkspace.cs linhas 801–851 usa VocalPlaybackIncrementalSessionOrchestrator e gera evidência UNSIGNED; LocalAudioFingerprintService.ExtractTemporalChromaFrames já existe; AcousticAnchorCandidateProducer.ProduceFromAudioFilesWithCancellation já existe; VocalToInstrumentalAnchorMapper retorna MappedForReview/Blocked, CanApplyAutomatically=false, exige trust provider. Portanto, preservar contratos; próximo passo não é inventar outro motor: mapear entradas autorizadas de áudio e ativação de evidência independente, estabelecer confiança legítima e medir contra corpus autorizado. Cache/links sem áudio não provam versão ou tempos. Revisar logs #4046 antes de avançar; se verde, trabalhar nessa conexão e no benchmark, não repetir #4045. Se falhar, corrigir somente causa comprovada. Estúdio IA tem chat/anexos, ComfyUI e fila existentes; recursos criativos não são parte da cadeia de prova de sincronismo. Reutilizar antes de ampliar. PC fraco/forte e futuro DeX, sem alteração de DeX agora, sem billing.

## CHECKPOINT — #4045 verde; motor híbrido e espelho IA

- #4045 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283) SUCCESS 7/7, código e7751ac4fd305312c1b4271d721192bf99d7cd5f, artefatos não expirados: x64 16711514786, portable 16712041926, installer 16711368400, checkpoint 16712086726. A fila antecipada Gemini foi integrada e passou em CI; não prova latência/acústica real. HEAD documental 1c6b37ca7d74ceb2d193650a2b6852ad704fd5cc. Candidato e80499590101b39e5f7179a2c658f82d4e53e8d0, sete paths revisados estaticamente, testes C# novos ainda não executados localmente; CI necessário. Espelho IA usa estados tipados da preparação, prioridades Ao Vivo > Próxima Música > Pedidos, separação descoberta/alinhamento e terminal/cancelamento. Mantém XAML, logo, botões e layout; barra indeterminada, sem percentual fictício.
- Ordem explícita do usuário: Gemini é especialista opcional, não motor principal; reconhecer composição e versão a partir de link, título, intérprete, compositor, melodia, harmonia, ritmo e referência fonética/vocal; instrumental sem voz, versões/covers, 12 tons, cortes, repetição, andamentos distintos; automatizar três entradas, sem exigir marcação manual, mostrar estado real no botão IA existente; antecipação de 1s, grupos 1–10 linhas. Projeção abstém em evidência ambígua, não inventa letra ou tempos. Preservar suporte a PC fraco/forte, preparar arquitetura portável para DeX futuro sem editar DeX agora. Plus para desenvolvimento, não licença API OpenAI embutida. Sem cobrança adicional ou downloads de IA offline não autorizados.
- Arquitetura escolhida: reutilizar AiPreparationCoordinator, AutonomousAlignmentOrchestrator, TechnologyEngineRegistry, HardwareCapabilityService, ChromaSubsequenceAligner, TempoWarpedChromaSubsequenceMatcher, PlaybackReferenceAlignmentService, VocalToInstrumentalAnchorMapper e política de consenso/trust. Hoje rota de links ainda dependente de Gemini para alinhamento antecipado; rota acústica existente diagnóstica/shadow, falta entrada de áudio autorizada, composição confiável de providers e evidência independente real. Não duplicar mapper nem contornar trust. Próxima tarefa: inventariar caminho autorizado para áudio local/referência, integrar evidência comparativa e cache por composição/gravação/revisão sob contrato existente; medir latência primeira letra e tempo total, cobertura, precisão de identidade, P50/P95, drift e falsos positivos. Meta de resposta em segundos é alvo a medir, não garantia.
- Pesquisa atual: Chromaprint https://github.com/acoustid/chromaprint (quase idênticos, não cover); MusicBrainz https://musicbrainz.org/doc/MusicBrainz_API (identidade obra/gravação/compositor, respeitar cota e licença); Essentia https://essentia.upf.edu/tutorial_similarity_cover.html (referência OTI/HPCP/local alignment; verificar licença antes de integração); Turbo-Lyrics https://github.com/LoggeL/turbo-lyrics e mVocalToolkit https://github.com/Megageorgio/mVocalToolkit (voz cantada, validar PT-BR/independência); ONNX Runtime https://onnxruntime.ai/docs/tutorials/mobile/ e XNNPACK https://onnxruntime.ai/docs/execution-providers/Xnnpack-ExecutionProvider.html (candidatos portáveis, quantização/benchmarks). Somente candidatos, sem novas dependências/downloads.
- Estúdio IA separado da projeção: reusar LocalChatRuntimeService e anexos/histórico, ComfyUiLocalService/JobStore; chat/arquivos primeiro, imagem/edição depois, vídeo e música criativa, agentes com sandbox e consentimento. llama.cpp https://github.com/ggml-org/llama.cpp (CPU/ARM Android); ComfyUI https://github.com/Comfy-Org/ComfyUI (workflows); ACE-Step https://github.com/ACE-Music/ACE-Step (música original; licença dos pesos à parte). Perfis de hardware, não incluir modelos pesados obrigatórios, priorizar projeção; CPU sem AVX2 usa apenas runtimes compatíveis comprovados; GPU forte habilita opcionalmente tarefas pesadas. Perfis ARM/DeX projetados, não portados. Sem gerar voz ou melodia como suposta evidência da música real. ChatGPT Plus não cobre API automaticamente (https://help.openai.com/en/articles/9039756-managing-billing-for-chatgpt-and-the-api-platform). Superpowers consultado; sem executor de subagentes confirmado. Não prometer processamento em background fora de CI.
- Marco 5/9 permanece. Exclusivamente Principal; main/Equipe/Android/APK/DeX intocados. Não reexecutar builds verdes nem cancelar CI. Registrar próximo run e retomar pelos gates.

## RETOMADA IMEDIATA — #4045 em execução

- Último código publicado: e7751ac4fd305312c1b4271d721192bf99d7cd5f, branch exclusiva `feature/ai-sync-original-left`. [Run #4045](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283), observado in_progress; resultado e artefatos ainda não confirmados. Último verde confirmado #4044, SHA b8fb4f1270403e6c51e562cf51930265143ca21f, 7/7. #4042 e #4043 também verdes 7/7.
- #4045 incorpora o candidato de alinhamento antecipado 99d7b2820797c83e239a21aeea26ba1686908c59 com nove paths de código/testes exatos sobre memória prévia 940fc1b84b6465c7eac99a09b93be9b7335a3ce2. Uma fila serial, três entradas; testes de dedup, prioridade e identidade, sem layout novo. Não declarar testes novos aprovados antes do run terminal.
- Ordem de retomada: consultar #4045 e todos os jobs, conferir artefatos e SHA; se falhar investigar log e corrigir causa específica; se verde verificar gaps reais de antecipação 1s, grupos 1–10 e repetição/ocorrências, planejar validação com gravações autorizadas; não repetir #4042–44. O teste de áudio real continua pendente (5/9). Não depender de automação indisponível nem prometer agentes não executados. Não ativar billing. Preservar todas as outras branches e interfaces.

## CHECKPOINT — #4044 verde / fila R5 de alinhamento compartilhado

- #4043 SUCCESS 7/7 (49197106688); #4044 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197897615) SUCCESS terminal 7/7, código b8fb4f1270403e6c51e562cf51930265143ca21f; artefatos observados x64 16711730389, portable 16710763319, installer 16711452834, checkpoint 16710879300. Cache schema 3 preserva origem e flags/revisão; regressões passaram. Não declarar aceite acústico por CI.
- Próximo candidato revisado 99d7b2820797c83e239a21aeea26ba1686908c59, parent b8fb4f1270403e6c51e562cf51930265143ca21f, [pré-registro #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685636266): prepara Gemini nas três entradas, estágio serial único, prioridade Ao Vivo > próxima > pedidos, chave exata por gravação/letra/evidência, dedup/cache em sessão, preempção, cancelamento com ownership, limite 20 prefetch por sessão, bloqueio offline/opt-in, pausa automática em 403/429. Background não altera timeline/biblioteca. Filtro de referência vocal rejeita playback e próprio ID. Mudança de label e ajuda, sem XAML/layout. Testes escritos e revisão estática; execução .NET local indisponível, CI necessário. API usa chave existente; gratuidade do projeto não garantida; não ativar billing/contratar serviço.
- Promover somente após conferir lease e diff de 9 paths. Após CI do lote, verificar resultados e artefatos antes de qualquer novo push; se falhar, corrigir apenas causa evidenciada. Se verde, priorizar aceite real e avaliar lacunas de latência/antecipação 1s, agrupamento 1–10, preservação de repetições. Marco 5/9 permanece por falta de áudio autorizado/medição real. Main/Equipe/Android/APK/DeX intocados. Sem executor de subagentes disponível; GitHub Actions executa jobs reais, não simular agentes. Automação consultada retornou 404; não depender dela.

## CHECKPOINT — #4043 e fila de identidade/revisão

- #4042 código 08e2b5d99b0833245fac10cb27d07129ab27e248 SUCCESS 7/7; artefatos x64 16710845278, portable 16710346742, instalador 16711005091. #4043 código 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197106688): completed, conclusão success, jobs cloud-worker-tests: success; Remote Control and public form (Playwright): success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: success; Desktop UI smoke test (Principal / FlaUI): success; Problem-solver checkpoint and failure triage (Principal): success. Artefatos observados: Lyravoxen-Principal-Installer-Windows-x64 16711515696; Lyravoxen-Principal-Windows-x64 16711196302; Lyravoxen-Principal-CI-Checkpoint 16711082909; Lyravoxen-Principal-Windows-x64-portable 16710319352.
- #4043 integra candidato de isolamento de faixa previamente registrado (26f2a2b): try/catch abrange descoberta, guardas de operação/faixa/token, descarte de obsoletos antes da persistência, rechecagem do dispatch e limpeza. Mudanças exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Não declarar aceite físico por CI.
- Candidato seguinte be408d1ab78c9fdceb95e91f56557562926c6f3b, parent 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685431680): preserva SourceVideoId e todos os campos do LyricCue no coordenador/cache; schema 3 explícito invalida caches antigos, sem apagar biblioteca; não promove NeedsReview; testes roundtrip e fronteira. Diff 7 arquivos revisado estaticamente; sem .NET local. Gate anterior confirmado, lote apto à publicação após lease e revisão de paths.
- Auditoria da automação: consulta 404, não afirmar execução; usuário não quer depender de automação noturna. Superpowers skills de verificação, revisão e colaboração consultadas; Context7 acessível, busca System.Text.Json não retornou docs Microsoft exatas. Nenhum executor de subagentes foi encontrado nesta sessão. Não simular agentes. Trabalhar com conector e CI reais, sem custos extras.
- Próxima prioridade de produto, após este lote: alinhar antecipadamente em Próxima Música/Pedidos usando GeminiLyricsService existente e um único estágio de preparação compartilhada. Hoje ambos usam descoberta de letras e disparam alinhamento Gemini ao entrar no Ao Vivo. Não confundir descoberta com alinhamento. Reusar chave/opt-in existentes somente dentro de condições gratuitas verificáveis; respeitar modo offline, não disparar repetidamente por refresh, preservar faixa atual e tempos aprovados. Candidatos de referência vocal local devem passar pelo filtro YouTubeSungReferencePolicy e não reutilizar playback/mesmo VideoId. Validar caso de referência errada, mudança de faixa, chave/cota indisponível, deduplicação e revisão. Não duplicar engine. Implementação maior ainda não validada.
- Marco 5/9 inalterado; CI não comprova áudio real. Preservar Principal, main/Equipe/Android/APK/DeX intocados. Não contratar serviço pago nem cancelar builds. Próximo lote deve ser publicado somente com CI anterior verde e parent validado.

## CHECKPOINT — #4042 aprovada / promoção do lote R5 de isolamento

- Branch exclusiva feature/ai-sync-original-left. SHA de código 08e2b5d99b0833245fac10cb27d07129ab27e248; [#4042](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245) SUCCESS terminal 7/7: Playwright, Cloud Worker, Sync Ubuntu/Windows, Build, FlaUI, checkpoint. Artefatos conferidos e não expirados: x64 16710845278, Portable 16710346742, instalador 16711005091, checkpoint 16711110306. Consenso por ocorrência confirmado nos testes existentes; não equivale a sincronismo físico.
- HEAD documental observado 16105bc0c435bfd9e6b108a26dd9e453f475e860; comparação com o SHA verde confirma somente quatro arquivos Markdown modificados. Candidato pré-registrado 26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69, parent 08e2b5d99b0833245fac10cb27d07129ab27e248, diff exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Reaplicar os blobs exatos sobre HEAD atual, com lease, preservando memória. Nenhuma promoção feita neste registro prévio.
- Usuário reafirma não depender de automação noturna, continuar sem comandos repetidos e preparar o próximo lote durante CI. Tentativa de consultar automação retornou erro 404; não presumir que esteja executando. Não criar outra automação concorrente. Executor de subagentes ainda não confirmado. Um escritor, sem serviços pagos, sem cancelar runs, sem main/Equipe/Android/APK/DeX.
- Próxima auditoria: caminho de Próxima Música/Pedidos e reutilização real de preparação de playback sem projetar faixa errada. Preservar 5/9 até evidência acústica autorizada. Registrar cada SHA, run e bloqueio para retomada.

## CHECKPOINT OPERACIONAL — #4041 aprovado / fila contínua R5–R6

- [Windows build #4041](https://github.com/jabesguitar/Lyravoxen/actions/runs/49194636495), SHA `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: terminal SUCCESS, 7/7 jobs (Sync Windows/Ubuntu, Playwright, Worker, Build, FlaUI, checkpoint). R4 automatizado aprovado; aceite físico ainda pendente. Artefatos conferidos: x64 16710415065, portable 16709777050, instalador 16710181724, checkpoint 16710157069 (não expirados na consulta).
- Ordem expressa do usuário: preparar/pré-registrar próximo lote enquanto CI atual roda, sem cancelar builds nem pedir novo comando; preservar todos os SHAs/runs/resultados na memória para retomada. Reutilizar issue #168, fila existente, um escritor, lease e avanço condicional ao CI verde. Não reativar avanço via GITHUB_TOKEN que falhou 403, nem criar infraestrutura paga. Sem executor contínuo confirmado nesta conversa; fila preparada não equivale a avanço automático sem agente/ação executora.
- R5 primeiro: corrigir concordância Gemini por ocorrência ordenada 1:1; não aprovar candidato incompleto, inválido ou com desvio acima de 1,5 s. Manter política provisória Revisar T2 e não substituir tempos aprovados. Reutilizar política existente, testes OfflineTests, sem novo motor.
- R5 sequência: auditar cancelamento/obsolescência do Ao Vivo e integração real Próxima Música/Pedidos; preparar somente alterações comprovadas em lote separado, condicionado ao resultado R5. R6: gate integrado e Portable; teste real autorizado não é CI. Não inventar lote nem aumentar 5/9.
- Nenhuma alteração em main, Equipe, Android/APK/DeX; sem custo adicional. Pré-voo abaixo é registro anterior à implementação. Histórico preservado.

# CI checkpoint ledger — Lyravoxen Principal — 13/12/2026

Branch: `feature/ai-sync-original-left`
HEAD documental após #3961: `b013283a943b3ec06b97e3ad620189c804716860`; SHA de código validado em #3961: `b2f35a54b13854a8a560bb13430a49c43df6f13c`
Issue de engenharia: https://github.com/jabesguitar/Lyravoxen/issues/162

## Runs reconciliados

| Build | Run ID | SHA | Resultado | Nota |
|---:|---|---|---|---|
| #3955 | `49060795623` | `c0273c546020571cf3698e7eb8219bc5284e6fab` | FAILURE | `cloud-worker-tests`, passo `Test WhisperX evaluator diagnostics`: `TypeError: a bytes-like object is required, not 'str'`. Os demais testes Playwright e Sync Engine (Windows/Ubuntu) passaram; build e FlaUI foram skipped. |
| #3956 | `49060912417` | `d9eb6e843e9f026086fc842ebddfd153f838765b` | SUCCESS 6/6 | Normaliza bytes XML antes da verificação de declarações DTD/ENTITY; corrigiu o TypeError no caminho de inspeção XML. |
| #3957 | `49062081644` | `34c0d74623381306e581b6f6ce35452d2cb8821d` | SUCCESS 6/6 | Cobertura UTF-16 BOM, LE/BE sem BOM, DTD/ENTITY rejection e UTF-16 válido. |
| #3958 | `49064896259` | `1bf9151f33c08e8e3a18f7d2bacda8607a2b3513` | SUCCESS 6/6 | JaCRC public-pair indexer, corpus intake, Playwright, Sync Engine Ubuntu/Windows, build Windows Principal e FlaUI. |
| #3959 | `49066455511` | `f5597983c246bc9f8c7af9adc3f9570793d35f94` | SUCCESS 6/6 | Corrige contrato upstream do job/result mVocalToolkit. |
| #3960 | `49067005223` | `3497e98bcd2c6224526c83f4a3155493aa69e38c` | SUCCESS 7/7 | Inclui Problem-solver checkpoint, artefato JSON e FlaUI. |
| #3961 | `49068278205` | `b2f35a54b13854a8a560bb13430a49c43df6f13c` | SUCCESS 7/7 | Hardening do Solution Scout; 10/10 testes unitários do reporter; Playwright, cloud-worker, Sync Engine Windows/Ubuntu, build Windows Principal, FlaUI e checkpoint reporter passaram. |

## Artefatos publicados

### #3958
- Windows x64: id `16655945973`, 88,383,950 bytes.
- Installer: id `16655532696`, 62,805,059 bytes.
- Portable: id `16655129711`, 88,379,448 bytes.

### #3959
- Windows x64: id `16656520196`, 88,383,965 bytes.
- Installer: id `16655764692`, 62,803,175 bytes.
- Portable: id `16656565208`, 88,379,417 bytes.

### #3960
- Windows x64: id `16656830300`, 88,383,972 bytes.
- Installer: id `16657210040`, 62,807,487 bytes.
- Portable: id `16656088051`, 88,379,680 bytes.
- Problem-solver JSON: id `16657065119`, 1,053 bytes.

## Regra de leitura

- #3960 é o último run terminal confirmado SUCCESS 7/7 antes do hardening #3961.
- HEAD documental `ca815389` e HEAD atual `b2f35a54` não são equivalentes ao SHA validado #3960; #3961 é a validação do hardening em andamento.
- Commits exclusivamente Markdown são ignorados pelo workflow por `paths-ignore`; não iniciar CI apenas para documentação.
- Builds verdes não provam alinhamento acústico, calibração, hardware físico nem aceite Holyrics.
- Estado funcional permanece **5/9**; percentuais/score legados sem critério reproduzível não são métricas oficiais.
- Não repetir testes verdes sem mudança de código ou causa justificada.

## Fontes

- #3955: https://github.com/jabesguitar/Lyravoxen/actions/runs/49060795623
- #3956: https://github.com/jabesguitar/Lyravoxen/actions/runs/49060912417
- #3957: https://github.com/jabesguitar/Lyravoxen/actions/runs/49062081644
- #3958: https://github.com/jabesguitar/Lyravoxen/actions/runs/49064896259
- #3959: https://github.com/jabesguitar/Lyravoxen/actions/runs/49066455511
- #3960: https://github.com/jabesguitar/Lyravoxen/actions/runs/49067005223
- #3961: https://github.com/jabesguitar/Lyravoxen/actions/runs/49068278205


## Agenda da equipe Railway
- Automation: `Lyravoxen — Equipe Autônoma de Solução Principal`, FULL, enabled.
- Triggers UTC: `0 5-14 * * *` e `30 5-13 * * *`, equivalentes a cada 30 minutos entre 02:00 e 11:00 BRT.
- IDs: `708e76d5-7c8d-4e3b-832a-a75ad358d221` e `2cab42f8-ba41-4205-89be-5948c64d9d5a`.
- A automação verifica execuções ativas antes de agir; não abre escrita ou compilação concorrente. Commits de documentação não iniciam build.


### #3961 artefatos
- Windows x64: id \`16657087549\`, 88,383,945 bytes.
- Installer: id \`16657351564\`, 62,806,258 bytes.
- Portable: id \`16656943128\`, 88,379,352 bytes.
- Checkpoint JSON: id \`16656124999\`, 1,077 bytes.

| Build | Run ID | SHA | Resultado | Nota |
|---:|---|---|---|---|
| #3962 | \`49068817765\` | \`c490676e86d8e7e7cb74e3c72e319c4884557538\` | QUEUED no snapshot | Implementa avaliador 14B.3; aguardar compilação/testes e resultado terminal. |

## 14B.3 em validação
- Commit: \`c490676e86d8e7e7cb74e3c72e319c4884557538\`.
- Novo serviço: \`src/Lyravoxen.Desktop/Services/VocalInstrumentalTransferEvaluator.cs\`.
- Novos testes: \`tests/Lyravoxen.OfflineTests/VocalInstrumentalTransferEvaluatorTests.cs\`.
- Métricas: cobertura, omissões/extras, P50/P95/máximo e drift ms/min, por ocorrência e global.
- Resultado marcado sempre como diagnóstico, revisão humana obrigatória, sem promoção ou evidência de aceite.
- Fixtures sintéticas não representam execução acústica real.

## #3961 reconciliado — terminal SUCCESS 7/7
- Run `49068278205`, SHA `b2f35a54b13854a8a560bb13430a49c43df6f13c`.
- Playwright, cloud-worker-tests, Sync Engine Windows/Ubuntu, build Windows Principal, FlaUI e Problem-Solver checkpoint: todos SUCCESS.
- Artefatos: x64 `16657087549` 88.383.945 B; portable `16656943128` 88.379.352 B; installer `16657351564` 62.806.258 B; checkpoint JSON `16656124999` 1.077 B.
- Comentário terminal #162: `7666245634`. JSON foi capturado antes do término do próprio checkpoint; API posterior confirmou sucesso.
- Não prova alinhamento acústico, holdout, hardware físico ou Holyrics.
- HEAD documental atual antes deste update: `b013283a943b3ec06b97e3ad620189c804716860`; SHA de código validado neste run permanece b2f35a54.

## #3969 — 14B.3 matching correction — terminal SUCCESS 7/7

- SHA: `633afd91ef668d089382b25e23c2660a2b8c8cee`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49112116787
- Root cause: nearest-first greedy matching could reduce valid one-to-one matches by consuming a candidate that a later expected event needed.
- Fix: monotonic dynamic programming; maximize matched cardinality, then minimize total absolute source-time error. Maximum contract size remains bounded at 5,000 candidates.
- Regression: adversarial case with two expected events and two candidates proves the previous greedy failure; PASS in Cloud Worker/OfflineTests.
- Result: **SUCCESS 7/7** — cloud-worker-tests, Sync Ubuntu, Sync Windows, Playwright, Windows build, FlaUI and Problem-Solver checkpoint.
- Cloud Worker log: 564 PASS lines, no failure/error matches. Windows OfflineTests and Qwen3 local inference smoke passed; native adblock, app build, asset checks, timeline, portable ZIP, installer and artifact verification passed.
- Artifacts:
  - x64 id `16675133241`, 88,399,439 bytes, SHA-256 `012ed633a4906ae1e84bd897c9728f3ef1f0d40919a5f1552ee345e6474daca9`.
  - portable id `16675632122`, 88,396,075 bytes, SHA-256 `04096690fe4a8c4f163450a4c65f4bcebf88b06e07d74c876529e19131d7a412`.
  - installer id `16674804234`, 62,820,709 bytes, SHA-256 `c4f8dcf789683cf77bd13c5d135314cd9153cd7171e36c80a25a229449175c77`.
  - checkpoint id `16675353610`, 1,074 bytes, SHA-256 `f07aaee9f53ce3abf0f92e8dce4984f467760580dd0b70ad876e3253646143dd`.
- Functional acceptance remains 5/9; no real PT-BR audio/holdout/hardware/Holyrics evidence was produced.


## #3970 — cancelamento cooperativo do avaliador 14B.3 — SUCCESS 7/7

- SHA: `adefbae818a8b71e332752765d98b864670cd442`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49112954829
- AI Studio encaminha `CancellationToken` ao avaliador. O avaliador verifica cancelamento na entrada, validação, DP por linha e blocos de 256 colunas, e backtracking; preserva o catch de cancelamento existente sem alterar layout/timeline.
- Novos testes para os overloads de lista e resultado do produtor: PASS.
- Cloud Worker: 566 linhas PASS, sem falhas. Sync Windows/Ubuntu, Playwright, OfflineTests Windows, Qwen3 inference, native adblock, build, timeline, artifacts e FlaUI: SUCCESS.
- Resultado terminal: **7/7 SUCCESS**.
- Artefatos: x64 `16675124446` / 88,399,381 bytes / SHA-256 `970a19ea2a4627824a6a121cbf739a3bf93c0ddaa63f4354c95afd0e8ec0b43a`; portable `16675373369` / 88,396,273 bytes / SHA-256 `756701b2e77dec07278901dce95c7e49edcc0a811155afd16295c7490d4daeb6`; installer `16675259010` / 62,816,832 bytes / SHA-256 `ea8eec6f980d1c37ea8d9517c1cca6123e05a95ff08682bafd626582ccf7f1b5`; checkpoint `16676265803` / 1,078 bytes / SHA-256 `97e9c3273b4dbff9b22a46fd8da37771d825a7f757cb554ff1d4657193988407`.
- Nenhuma gravação PT-BR real, anotação/adjudicação, holdout, hardware físico ou aceite Holyrics foi produzido; funcional permanece 5/9.


## #3971 — 14D.1.4 sampled per-run memory telemetry — SUCCESS 7/7

- SHA: `75f114ac961dd0ce0d18590e0193f9e7228cdc34`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49113719022
- New sampled metrics: host and stable worker peak working set during the run, sample counts and 50ms interval. Lifetime `PeakWorkingSet64` remains separate. JSON/CSV include all new fields.
- Worker sampled peak is emitted only when PID and StartTimeUtc remain stable; otherwise omitted. Sampling is approximate and may miss transients shorter than 50ms.
- 14D.1.4 assertions PASS in Cloud Worker and Windows OfflineTests; Cloud Worker log: 568 PASS lines, no failures.
- Result: **SUCCESS 7/7** — Sync Ubuntu/Windows, Playwright, Cloud Worker, Windows build, FlaUI and Problem-Solver checkpoint.
- Artifacts: x64 `16676650523` / 88,402,143 bytes / SHA-256 `3ec561050ce014aed7deec1dd721ae6ef311e2f2056a99748cfb9744c4aa3907`; portable `16676665577` / 88,399,793 bytes / SHA-256 `94e3dca361f15002c4fb207c5076521ff7ae35abe8104172f0823721be683534`; installer `16676675309` / 62,822,149 bytes / SHA-256 `67c48a1f2f715a4ebda2a7d47e5451b20664111207219c3f601a5cfe271ac33a`; checkpoint `16676261426` / 1,076 bytes / SHA-256 `92c9809ba465ac9e9146d62dc79270ad1245c047b6271d8b191b7f5b96ed118d`.
- CI runner measurements do not satisfy physical i5/Xeon benchmark acceptance; milestone 8/9 remains pending.


## #3972 / #3975 — falhas transitórias do novo Benchmark Runner

- #3972 run `49114884732`: falhou na publicação do projeto recém-criado porque o commit de scaffolding ainda não incluía `Program.cs` (entry point ausente). O arquivo de execução foi adicionado em commits seguintes.
- #3975 run `49115216829`: compilação do Runner encontrou ausência de `using System.IO` para `File` e `Path`. Corrigido com import explícito.
- As execuções pendentes #3973/#3974 foram substituídas/canceladas pela política de concorrência após pushes mais recentes.

## #3976 — Benchmark Runner local — SUCCESS 7/7

- Commit: `e99e623ea4b3070c0793e19719a02ee913f832d9`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49115712713
- Jobs SUCCESS: Cloud Worker, Sync Windows, Playwright, Sync Ubuntu, Windows build, FlaUI, Problem-Solver checkpoint.
- `Lyravoxen.BenchmarkRunner` publicado como artefato auxiliar self-contained Windows x64; `--self-test` PASS.
- Runner exige corpus local autorizado com hashes exatos, direitos completos e adjudicação; executa três medições do produtor cromático e grava JSON/CSV local. Não envia áudio.
- Artefato Runner id `16676862764`, 78.207.757 bytes, SHA-256 `d404551c728e388f4ee8267cdba0203c88a46d4ecf1b99069998270e17310a9e`.
- Runner ainda não calcula métricas de precisão temporal (coverage, omissions/extras, P50/P95/max/drift); portanto não satisfaz 6/9 ou 7/9 e não é evidência de 8/9 até execuções físicas.
- Artefatos principais: installer `16677435340`; x64 `16677042142`; portable `16676704304`; checkpoint `16677177631`.


## #3977 — falha de self-test corrigida

- Run `49116695474` falhou porque `VocalInstrumentalTransferEvaluator.Evaluate(null, null)` era ambíguo entre overloads. Corrigido no commit `c9b7876622e6495e9164411168186a8d5e319836` com cast explícito para `AcousticAnchorCandidateProductionResult?`.

## #3978 — Runner com métricas adjudicadas — SUCCESS 7/7

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/49117114099
- Commit: `c9b7876622e6495e9164411168186a8d5e319836`
- Todos os 7 jobs SUCCESS: Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, Build Windows, FlaUI e Problem-Solver checkpoint.
- O Runner compila, passa `--self-test` e publica artefato self-contained Windows x64.
- Integra `VocalInstrumentalTransferEvaluator` para coverage, omissions/extras, P50/median, P95, max e drift/min contra adjudicação. `alignment-evaluation.csv` resume por execução; `summary.json` guarda o relatório completo e métricas por ocorrência.
- Diagnóstico apenas; holdout automático não validado, trust não estabelecido, nenhuma promoção de cue.
- Runner id `16677696992`, 78.209.864 bytes, SHA-256 `63d36dc0573d706d7b07cc9266a21e53b2a3606a5c81b7e506e5752c658de3bc`.
- Main artifacts: x64 `16678120345`; installer `16678110330`; portable `16677164232`; checkpoint `16678101017`.
