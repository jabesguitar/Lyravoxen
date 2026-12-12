# Lyravoxen — estado autoritativo de retomada
Atualizado em 12/12/2026 após verificação direta do GitHub Actions.

## Fonte de verdade e limites
- Repositório: `jabesguitar/Lyravoxen`.
- Branch exclusiva autorizada: `feature/ai-sync-original-left` (Principal).
- Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, timeline/cues ativos ou projeção nesta frente.
- GitHub é a fonte de verdade. Este arquivo é o resumo operacional compacto; `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e a fila preservam o histórico cronológico.
- CI e fixtures não demonstram sincronismo musical real. Score oficial continua 92/100; não alterar sem corpus autorizado, anotações independentes, adjudicação e holdout.

## Último estado verificado
- Último commit funcional: `82c90f7c1f20afb1befdeb5d499d04fb25aa3286` — restaura a preparação do fixture de corpus que havia sido removida acidentalmente.
- Windows build #3920, run `49034048325`: COMPLETED / SUCCESS, seis jobs SUCCESS.
- Jobs confirmados: Cloud Worker/OfflineTests, Sync Engine Windows, Sync Engine Ubuntu, Playwright, Windows build (offline tests, Qwen3 local, Rust, empacotamento e três artefatos) e Desktop UI smoke/FlaUI Principal.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/49034048325

## Diagnóstico de atraso e retrabalho — fatos observados
1. O lote 14B.1a substituiu inadvertidamente `TestAuthorizedSingingCorpusManifest(root)` ao registrar o novo teste. #3919 falhou no Cloud Worker/OfflineTests porque o fixture `authorized-corpus/manifest.json` não foi criado; Build Windows e FlaUI foram pulados por dependência do gate.
2. A correção mínima restaurou a chamada antiga junto às novas chamadas; commit `82c90f7...`; #3920 passou 6/6. Esse retrabalho era evitável por revisão de diff e preservação explícita dos testes legados.
3. A primeira pré-auditoria 14B.2 declarou que não havia extrator PCM→features. A inspeção posterior localizou `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, que já faz extração temporal de chroma em blocos, timestamps derivados de sampleFrame/sampleRate, cancelamento e limite de 24.000 frames. A conclusão inicial estava incorreta e foi corrigida; não criar extrator duplicado.
4. A documentação operacional estava desatualizada: arquivos de retomada/memória têm histórico muito extenso e repetitivo; a fila e a issue #162 ainda continham estados antigos de #3916/#3919. Isso dificultava distinguir plano histórico de estado corrente.
5. A fila mistura vários gates independentes: integração do motor, ground truth, trust anchor, corpus autorizado, hardware físico i5/Xeon, ComfyUI local e aceite Holyrics. Parte depende de recursos externos e não pode ser concluída só por CI. O escopo efetivo cresceu além de um lote de um dia; isso deveria ter sido explicitado com marcos e bloqueios, em vez de parecer uma tarefa única quase concluída.

## 14B.1a — situação
- Contrato isolado schema v1 + codec/validador: `0226a40dd9f9320a64e6ad3d45b16f0814e115d0`.
- Inclusão no OfflineTests: `8bad9185851cdf4c1af0bf70975855d6d0835810`.
- Casos positivos/negativos: `b1a9b1c926c1054607d106a51b4b8c8147803f4b`.
- Fixture legado restaurado: `82c90f7c1f20afb1befdeb5d499d04fb25aa3286`.
- Estado: contrato e testes validados pelo #3920; permanece isolado, sem integração opt-in ao manifesto e sem uso pelo mapper.

## 14B.2 — próximo trabalho técnico
- Reutilizar `LocalAudioFingerprintService.ExtractTemporalChromaFrames`; não duplicar extração cromática.
- Orquestrador já limita playback a `TempoWarpedChromaSubsequenceMatcher.MaxPlaybackFrames` (4096), mas não verifica limite explícito equivalente para frames vocais antes de `ComputeSequenceProvenance` alocar o array canônico.
- Próxima mudança segura: rejeitar sequência vocal acima de 24.000 frames antes de calcular proveniência; adicionar teste de regressão com coleção contadora preguiçosa para provar rejeição antes de enumerar/copiar conteúdo. Preservar playback 4096, candidate-only/NeedsReview e cancelamento.
- Antes de editar, localizar o harness de testes correto e verificar todos os call sites; publicar um SHA e aguardar CI terminal antes do próximo push.
- Depois: 14B.1b (integração opt-in/hash físico de anotação) somente após confirmar ordem segura; 14B.3 métricas; 14B.4 corpus autorizado. Não misturar com trust/host/UI.

## Bloqueios externos que não devem ser mascarados
- 14A: trust anchor/signer de produção legítimo provisionado pelo host.
- 14E: gravações PT-BR autorizadas, letra correspondente, duas anotações independentes, adjudicação e holdout.
- 14D: benchmark físico Intel i5 e Xeon.
- 14F: aceite real playback/seek/restart/projeção/Holyrics.
- FIO-3: runtime e modelos ComfyUI reais acessíveis localmente.
Sem esses recursos, registrar bloqueio objetivo; não simular aceite.

## Regra de continuidade
Em cada checkpoint, atualizar este resumo compacto e a issue #162 com SHA, run, jobs, resultado, falhas/correções e próxima ação. Arquivos históricos não devem ser tratados como estado corrente. Não empilhar pushes na mesma branch enquanto o workflow serializado estiver ativo; usar auditoria read-only em paralelo e só avançar o SHA após terminal.
