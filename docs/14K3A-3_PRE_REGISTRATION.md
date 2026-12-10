# 14K.3A-3 — deterministic fail-closed orchestration tests

> Protocolo obrigatório: consultar e cumprir [AGENTS.md](../AGENTS.md) e a retomada do projeto antes de qualquer alteração.

Date: 2026-12-09
Branch: feature/ai-sync-batch-13c-current-session-guard
Prerequisite: CI #3401 / run 48433820900 / commit 933b785c2acb94bb2a62732d0117668508d758df — SUCCESS (cloud-worker-tests + Windows build; three Equipe artifacts).

## Pedido e intenção

Pedido do usuário: “avança”. Prosseguir no lote 14K.3A-3 previamente registrado, após o gate CI #3401 verde.

Intenção: acrescentar testes determinísticos para os caminhos fail-closed do orquestrador 14K.3A-2, começando por request ausente, identidade/pacote incompleto, cancelamento anterior ao processamento e garantias CandidateOnly/sem scheduler/sem projeção. Os fakes de teste devem detectar qualquer invocação inesperada de runner, integridade ou mapper.

## Arquivos planejados

- Novo: `tests/Lyravoxen.TimelineTests/SingingAlignmentEvaluationOrchestratorTests.cs`.
- Atualização: `tests/Lyravoxen.TimelineTests/Program.cs` para registrar a suíte.
- Atualização: `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj` para compilar explicitamente o orquestrador.
- Continuidade: este registro e, após a execução, os documentos de retomada/memória.

## Baseline e superfícies protegidas

- 14K.3A-2 é candidate/evaluation-only; não grava WordCue, não publica no scheduler, não altera playback e não projeta.
- Preservar engines existentes, runner real opt-in, fallback, modo offline, sincronismo manual, player, cues, projeção/Holyrics, layouts Principal/Equipe e UI.
- Sem áudio, letra integral, caminhos locais, segredos ou dados pessoais no Git.
- Sem alteração de `main`, merge, Android/APK/DeX ou branches Principal/Equipe.

## Escopo dos testes desta etapa

1. Request nulo é rejeitado com motivo estável.
2. Pacote incompleto é rejeitado antes de qualquer dependência ser chamada.
3. Cancelamento solicitado antes do início retorna Cancelled e não chama dependências.
4. Resultado público permanece CandidateOnly=true, PublishedToScheduler=false e CanProject=false em todos os casos.
5. Os fakes falham imediatamente se forem invocados; nenhum fake simula alinhamento bem-sucedido.

Os casos restantes — manifesto/URI/hash divergente, runner desabilitado/abstenção, mapa inválido e mutação entre snapshots — serão adicionados somente quando fixtures válidas e isoladas puderem ser montadas sem enfraquecer os contratos. Não alegar cobertura desses casos antes de testes explícitos.

## Critério de aceite

- TimelineTests e Windows build passam no SHA exato.
- Diff limitado aos arquivos acima e à documentação de continuidade.
- CI SUCCESS não é evidência de alinhamento acústico real.
- Métricas acústicas permanecem **NÃO MEDIDAS** até 14K.4 com WAVs autorizados e ground truth humano independente.


## 10/12/2026 — execução e validação CI

- Implementação concluída no commit `c0304da1fded98e1557153351eb77fd6b981d8ed`.
- Arquivos: novo `SingingAlignmentEvaluationOrchestratorTests.cs`; registro no `Program.cs`; inclusão explícita do orquestrador no `Lyravoxen.TimelineTests.csproj`.
- Testes incluídos: request ausente; pacote incompleto rejeitado antes de chamar adapters; cancelamento antes do início; invariantes candidate-only e não projetável; adapters configurados para detectar chamadas indevidas.
- CI #3404 / run 48435663933: SUCCESS nos jobs cloud-worker-tests e build. O log Windows confirma execução do TimelineTests em Release. Três artefatos Equipe publicados.
- O escopo implementado é parcial e explícito. Não foram testados ainda arquivo mutado durante a execução, manifesto/URI/hash divergente, runner desabilitado/abstenção ou mapa inválido. Esses testes permanecem pendentes para lotes seguintes.
- 14K.3A-4 (wiring e CI) considerado validado pelo mesmo run #3404.
- Não é prova de alinhamento acústico. Métricas continuam **NÃO MEDIDAS**.
