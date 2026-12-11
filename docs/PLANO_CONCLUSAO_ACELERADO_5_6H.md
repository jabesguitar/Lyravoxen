# Lyravoxen — plano de conclusão acelerado (meta 5–6 horas)

> Protocolo obrigatório: leia AGENTS.md antes de qualquer execução ou alteração.

## Objetivo
Concluir a entrega funcional mínima usando os componentes existentes. Não reconstruir, não ampliar escopo e não repetir testes verdes. A meta de 5–6 horas é a janela-alvo solicitada pelo usuário.

## Estado comprovado
- #3613 SUCCESS 6/6; build Windows, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, FlaUI Principal.
- Artefatos Principal: x64 16482218623, portable 16482528140, installer 16483922615.
- #3614 falhou somente na assertion de aspas do CSV; o teste de PID/CPU/memória do worker passou. Correção de uma linha no commit a728784; #3615 valida a correção.

## Reuso obrigatório
- Engines já presentes: WhisperX, mVocalToolkit, Whisper.NET, Qwen3-ASR, FFmpeg, librosa/chroma/DTW e vocal separation.
- Testes já disponíveis: OfflineTests, sync Windows/Ubuntu, Cloud Worker, Playwright, FlaUI.
- Usar runners GitHub Actions windows-latest e ubuntu-24.04 como VMs para build/teste automatizado. Não alegar que substituem Intel i5/Xeon físicos ou teste real de projeção.
- A amostragem periódica da árvore de processos já existe em tools/whisperx-aligner/run_validation_batch.py (psutil, descendentes, RSS máximo observado, CPU amostrada, intervalo e sampling_error_count; histórico dos Lotes 61–63). Reutilizar esse runner; não criar outro coletor em C# nem repetir esse trabalho.

## Sequência e timebox
1. 0:00–0:30 — concluir #3615, verificar três artefatos e não repetir 14D se verde.
2. 0:30–2:00 — integrar 14F.1 ao caller/worker real já existente; PID, provenance e saída do alinhador, sem novo motor.
3. 2:00–3:00 — smoke integrado com arquivos de teste autorizados já disponíveis; validar áudio→alinhamento vocal→mapa instrumental. Fixtures sintéticas não substituem áudio real.
4. 3:00–4:00 — CI consolidada nas variantes Principal e Equipe; corrigir somente falhas reais.
5. 4:00–5:30 — verificar Principal/Equipe instalável e portable, FlaUI e Playwright; gerar os quatro pacotes exigidos.
6. 5:30–6:00 — resumo de aceite, hashes, artefatos e lista curta de validações físicas externas.

## Corte de escopo
Não adicionar engines, modelos, frameworks, benchmarks especulativos ou redesign. Não repetir testes verdes. Não relaxar thresholds, licenças, hash/proveniência, fail-closed ou consentimento. Não alterar main, não fazer merge, preservar os dois layouts, não alterar Android/APK/DeX, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback.

## Skills e agentes
Perfis citados no histórico: audio-sync-evaluation, device-farm-testing, ci-failure-triage e tool-and-model-audit. Não aparecem como skills instaladas nesta sessão; usar como checklists, sem afirmar que um agente externo foi executado. O arquivo docs/ACCELERATED_TESTING_AI_SKILLS_ROADMAP.md não foi encontrado no branch.

## Dependências externas
Trust anchor legítimo do fornecedor, corpus privado autorizado e aceite em hardware/projeção só são exigidos para os critérios de produção correspondentes. Não inventar evidência nem bloquear a build candidate por falta de insumo externo; marcar claramente NOT VALIDATED e separar do que já foi concluído.

## Registro obrigatório de ativos certificados — NÃO RETRABALHAR
- O sampler de árvore de processos dos Lotes 61–63 está implementado e previamente validado em `tools/whisperx-aligner/run_validation_batch.py` com psutil (PID/descendentes, CPU amostrada, RSS/pico, intervalo e sampling_error_count). É proibido criar outro sampler ou repetir essa implementação. Só reabrir por falha reproduzível do sampler existente.
- Reutilizar os serviços e motores já implantados: `VocalPlaybackIncrementalSessionOrchestrator`, `PlaybackReferenceAlignmentService`, `ChromaSubsequenceAligner`, `AutonomousAlignmentOrchestrator`, `MVocalToolkitTrustedHostComposition`, `WhisperXForcedAlignmentClient`, `TurboLyricsLocalService`, `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, WhisperX, mVocalToolkit, Whisper.NET, Qwen3-ASR, FFmpeg, librosa, chroma/DTW, vocal separation.
- Reutilizar o caller/UI de AI Studio existente e auditar os call sites antes de criar fluxo duplicado. Reutilizar EngineExecutorContract, WorkerProcessLifecycle, HardwareCapabilityService e o catálogo `docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md`.
- CI #3615 (run 48706888085, SHA a728784abf1a078f903dc6621b5fd5470f0fcd97) SUCCESS em seis jobs. Não repetir os seis gates sem alteração que os invalide; selecionar somente testes impactados por patch novo.
- Regra: sucesso certificado permanece fechado; reabrir apenas por regressão, falha reproduzível, requisito alterado ou evidência insuficiente para a afirmação pretendida. Registrar a causa e corrigir o menor escopo possível.
- Engines concorrentes devem gerar evidência independente e comparável; não fazer média cega. Comparar tokenização, limites, confiança lexical/acústica, cobertura, drift, P95/máximo e proveniência; abster-se quando necessário.
- Sincronismo instrumental exige âncoras acústicas independentes e mapeamento monotônico vocal→instrumental. Sem gravação autorizada e âncoras reais, manter NeedsReview; fixtures e build verde não provam precisão musical. Score permanece 92/100.
- Preservar branches Principal/Equipe, main, layouts, Android/APK/DeX, player, scheduler, cues/timeline, projeção, sync manual e fallback conforme restrições registradas em RETOMADA_ATUAL.md.
- Meta do usuário para o escopo remanescente: até cinco horas. Não usar isso para esconder dependências externas de áudio/corpus/hardware; declarar apenas a validação que realmente não puder ser executada.


## Checkpoint 14F.1 — 11/12/2026
- Commits de teste na Principal: `ced2fedf` (links de compilação) e `5f3fd603` (testes de sessão incremental).
- Runs #48718067302 e #48718088668: SUCCESS 6/6 cada; o segundo comprova os testes 14F.1 em Windows e Ubuntu. Artefatos Principal publicados: x64 16490260150, installer 16489338926, portable 16488937207.
- O contrato incremental e o orquestrador estão testados, mas ainda não ligados ao caller do Estúdio de IA. A próxima implementação é adicionar seleção separada do instrumental e executar o orquestrador usando as ocorrências do preview vocal; manter candidate-only/NeedsReview.
- A branch Equipe não contém os dois serviços incrementais; não portar os testes isoladamente nem copiar layouts. Fazer portagem seletiva depois da integração Principal.
- Validação acústica real autorizada permanece NOT VALIDATED; score permanece 92/100. Ver `docs/RETOMADA_14F1_INCREMENTAL_2026-12-11.md` para SHAs, jobs, artefatos, limitações e sequência.


## Checkpoint de integração 14F.1 — 11/12/2026 (runtime)
- Integração Principal em `MainWindow.AiStudioWorkspace.cs`: botão para selecionar instrumental WAV separado e comparar vocal stem alinhado com playback. O caller reutiliza `VocalPlaybackIncrementalSessionOrchestrator`, hashes antes/depois e bindings de fonte/letra/sessão; resultado é candidate-only/NeedsReview.
- Guardas adicionais: bloqueia letra alterada após o preview CTC e vocal cujo SHA mudou desde a prévia. A Ajuda documenta os dois controles novos.
- Run #48719886077 falhou no Help coverage por rótulos sem documentação; correção em `924f30cf`. Run #48720025454 SUCCESS 6/6. Commit `2b925d8` adiciona guardas e remove warning CS8629; run #48720762590 SUCCESS em todos os jobs, incluindo FlaUI. Artefatos: x64 16490681316, portable 16490487706, installer 16490252895.
- Próxima etapa: teste controlado com gravações reais autorizadas e validação humana; não inferir qualidade acústica a partir de build ou fixtures. Score 92/100 permanece inalterado.
- A branch Equipe ainda não possui `AiSyncIncrementalSessionContract` nem `VocalPlaybackIncrementalSessionOrchestrator`; não portar os testes isoladamente.


## Checkpoint 14F.2 — 11/12/2026
- `VocalReferenceSegmentBuilder` agrupa spans por seção/estrofe e valida intervalos, monotonicidade, sobreposição e quantidade mínima. A UI usa o builder em vez de agrupar inline.
- Quatro testes 14F.2 passam em Windows e Ubuntu. Run #48721687471 SUCCESS 6/6, incluindo cloud-worker, Playwright, build Windows e FlaUI Principal.
- Artefatos Principal: portable 16490153820; installer 16490044388; x64 16489994228.
- Próximo passo é validação ponta a ponta com gravações reais autorizadas e adjudicação humana. Builds e fixtures não comprovam sincronismo acústico. Score 92/100 permanece inalterado.
