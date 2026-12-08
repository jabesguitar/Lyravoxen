# N7 — Orquestrador autônomo de alinhamento musical (plano de implementação)

Leia [AGENTS.md](../AGENTS.md) e cumpra todos os requisitos de continuidade antes de alterar código.

**Data:** 08/12/2026  
**Objetivo:** substituir execução manual isolada dos motores por uma coordenação automática, local-first, idempotente e observável, sem mudar UI/layout nem promover resultado ao palco neste lote.

## Requisito do usuário
Sincronização manual palavra/timestamp não é o caminho normal desejado. O Lyravoxen deve fazer engines cooperarem, confrontarem resultados, recuperarem falhas e refinarem trechos por conta própria. Nenhuma IA pode autoatribuir confiança sem evidência; quando não houver evidência suficiente, o sistema preserva o resultado anterior e comunica baixa evidência, sem inventar tempos.

## Estado base
- N6 implementado nas branches Equipe e Principal: `AutonomousAlignmentContracts.cs`, testes offline e referências no csproj.
- Equipe #3060 / run `48172256783`: SUCCESS em cloud-worker-tests e build; três artifacts confirmados: x64 `16220944861`, portable `16224290037`, installer `16223227953`.
- Principal #3061 / run `48172266523`: SUCCESS em ambos jobs; x64 `16221304564`, portable `16224005351`, installer `16223142764`.
- N6 tests confirmam identidade/hash, licenças, duração, timeline, métricas finitas, holdout, calibração e diversidade. Os valores positivos são fixtures sintéticas, não evidência acústica PT-BR.
- Atual N6 contratos recebem métricas normalizadas, mas a proveniência de cálculo ainda precisa ser reforçada antes de auto-promoção; por isso gate permanece shadow-only.
- Infra existente: `EngineExecutorContract` bounded process runner; `WorkerProcessLifecycle`; `MVocalToolkitClient` check/Align/GetJob/Cancel; `WhisperXForcedAlignmentClient.TryAlignConfiguredAsync`; `TurboLyricsLocalService.AlignReferenceAsync` somente se existir vocal stem PCM já gerado; `LocalAudioFingerprintService` para fingerprint; `SyncProfileStore`; `LyricEngineShadowComparisonService`.
- Não há `MusicPreparationOrchestrator.cs` existente. `VocalStemManifestValidator` valida manifestos, mas não cria stems. `LiveAudioTranscriptionService` captura mixagem de reprodução por WASAPI loopback, não stem vocal isolado.

## Escopo N7
### Criar
1. `src/Lyravoxen.Desktop/Services/AutonomousAlignmentOrchestrator.cs`
   - IAlignmentEngineAdapter, AlignmentEngineRequest, AlignmentEngineRunResult e configuração imutável.
   - Executar apenas adapters declarados e habilitados, com capability/language/license gates.
   - Disparar engines aptas em paralelo limitado por `SemaphoreSlim` (limite baixo e adaptativo, respeitando HardwareCapabilityService), usando CancellationToken e timeout por engine.
   - Idempotency key: SHA-256(audio bytes) + SHA-256(texto UTF-8 normalizado segundo regra documentada) + recording identity/version + engine/model revisions + config schema.
   - Não compartilhar arquivo mutável entre engines; usar paths exclusivos em pasta staging contida e limpeza segura.
   - produzir AlignmentEvidenceBundle, estado/progresso por engine e diagnósticos; garantir todos resultados têm proveniência original (audio SHA) e letra SHA.
   - retries limitados/determinísticos só quando há falha/time-out/divergência local; não repetir motores não elegíveis; budget global de tempo/CPU e no máximo 1 retry por janela.
   - comparar por seção/ocorrência; nunca média cega de timestamps.
   - status enum Preparing/Running/Retrying/Completed/LowEvidence/Cancelled/Failed; output diagnóstico não promove cues.
   - cache atomizado por key; validar novamente os hashes no uso; não cachear timeout/failure como sucesso; prevenir path traversal e corrupção concorrente.
2. Opcional helper puro em `AlignmentRetryPlanner.cs` para transformar issues em retry plans, cobrindo janelas e máximo de tentativas.
3. Testes isolados com fake adapters que provem bounded concurrency, timeout, cancellation, idempotency, hash mismatch, failures, retries, cache hit/miss, cache atomicity e no-engine available.

### Reutilização / adaptadores
- Reusar o código real dos clientes existentes; não duplicar process runners.
- WhisperX candidate só se worker local configurado/manifesto válido e idioma/recursos compatíveis; reconhecer que checkpoint atual pode ser ASR de fala.
- mVocalToolkit candidato só após capabilities do endpoint local, modelo PT elegível e resposta com audio path/letra exatos; poll/cancel assíncrono.
- Turbo-Lyrics não será invocado até o N8 providenciar vocal separator automático validado; não pedir ao usuário stem manual.
- Qwen3-ASR precisa do adapter dedicado N8; Qwen3 chat smoke não prova ASR de canto.
- MFA/Qwen forced aligner apenas candidate experimental até benchmark de canto.
- Licença SPDX de código e pesos, URL upstream, revisão imutável e SHA do payload são campos obrigatórios; desconhecido => adapter excluído.
- nenhuma chamada externa ou paid API; execução local/offline quando instalada. Online apenas pode facilitar obtenção consentida de modelo/atualizações, nunca é requisito de runtime.

## Segurança e recursos
- Local-only: endpoints loopback estritos para mVocalToolkit, validação de path, sem shell interpolation.
- Limitar tempo total, concorrência, RAM/VRAM e saída de processo; cancelamento termina árvore de processos.
- Não incluir letras ou mídia em telemetria/log padrão.
- Usar pasta staging privada por job e proteção de SHA.
- Fallback de hardware: Xeon/i5 CPU, sem AVX/AVX2 e GPU opcional; engines sem compatibilidade são skip, não crash.
- Dados de música e letra permanecem exatamente preservados; nenhuma normalização escreve de volta sobre fonte.

## Não alterar neste N7
- `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.AiSyncProfiles.cs`, `MainWindow.Requests.cs`, qualquer XAML, layouts ou controle remoto.
- `main`, workflow global, runtime model assets.
- Não mudar `NeedsReview`, não aplicar candidate a `_cues`, biblioteca ou Holyrics.
- Não criar fake ASR ou fake acoustic score para fazer gate passar.

## Critérios de aceite N7
- fake tests e CI passam nas duas branches.
- adapters com engine/model/licença não confirmados não executam.
- limites de concorrência/timeout/cancel/retry medidos.
- cache falha fechado e identity-aware.
- result report mantém outputs candidatos e reasons auditáveis.
- no app integration until N8/N9 adapters and N10 validated policy.
- Score musical segue 92/100 até corpus cantado PT-BR e teste físico.

## Próxima etapa
Após N7, N8 cria adapter real Qwen3-ASR para arquivo/mixagem (não chat), escolhe separador vocal mantido/licenciado e adiciona manifesto de provenance, para que Turbo-Lyrics/mVocalToolkit possam operar sem seleção manual de stem. N9 faz refinamento acústico; N10 calibra e só então permite promoção automática.


## Auditoria de reutilização e refinamento do gate — 08/12/2026

- `EngineExecutorContract` já faz execução de processos com ArgumentList (sem shell), timeout, cancelamento e captura de saída limitada; `WorkerProcessLifecycle` já encerra árvore de processos. Não duplicar estes componentes.
- `HardwareCapabilityService.GetLocalProfile()` expõe CPU, AVX/AVX2/FMA, logical processors e memória disponível; N7 usa isto para o grau de paralelismo.
- `MVocalToolkitClient` oferece status/capability via loopback, Align, GetJob e Cancel; manter endpoint loopback-only.
- `WhisperXForcedAlignmentClient` executa worker Python local opcional, sem rede, com modelo português configurado. Não presumir canto nativo.
- `TurboLyricsLocalService` requer stem vocal WAV. `VocalStemManifestValidator` apenas valida stems fornecidos e não chama separador. Logo Turbo permanece desabilitado no fluxo automático até N8 instalar/verificar separador vocal licenciado.
- `LyricEngineShadowRouter` e `LyricEngineShadowComparisonService` são comparação diagnóstica apenas, nunca promovem.
- `LocalAudioFingerprintService` contém cache de fingerprints e identidade de arranjo; `SyncProfileStore` preserva revision da letra. N7 não deve assumir que chroma/fingerprint de arranjo é SHA exato do arquivo; calcular hash de bytes em paralelo ou usar o fingerprint de conteúdo claramente identificado.
- O gate N6 usa métricas fornecidas pelo bundle e um calibration id, então não é ainda uma cadeia criptograficamente verificável. Antes de qualquer produção: adicionar proveniência vinculada ao hash da ferramenta/modelo, corpus/holdout id, método/versão e assinatura/hash do relatório calculado pelo harness; até isso existir, o gate permanece shadow-only. Um adapter não pode se autodeclarar calibrated apenas preenchendo um score.
- N7 deve ser primeiro um orquestrador fake-free de infraestrutura: interfaces adapters, eligibility filter, bounded scheduling, cache identity e lifecycle/retry reporting. Testes fakes provam só scheduling/cancellation/cache, nunca qualidade musical.
## N7.1 spec amendment — safe shadow orchestrator
- Implement orchestration as a standalone service with injected adapters; do not declare actual engine integrations that do not exist.
- Gate each adapter on known SPDX code/model licenses, installed/enabled state, pt-BR language, singing support, and reference-lyrics support.
- Hash audio bytes exactly and lyric UTF-8 bytes exactly; preserve source metadata and text.
- Bound concurrency using HardwareCapabilityService; use per-adapter timeout/cancellation, isolate adapter failures.
- Cache only completed diagnostic results; key includes audio SHA, lyrics SHA, recording identity, configuration schema and engine/model revision. Write temporary JSON in the same cache directory then atomically replace; revalidate identity on read.
- Do not generate WordCue from guessed scores, call the N6 promotion policy, alter UI/player, or connect candidate results to projection.
- Fake adapters test only orchestration infrastructure, never musical accuracy. N8 supplies Qwen3-ASR and automatic licensed vocal separation; Turbo-Lyrics unavailable to normal flow until stem generation is automatic and validated.
