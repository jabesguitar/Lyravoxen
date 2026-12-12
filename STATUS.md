# STATUS — Lyravoxen

## Checkpoint atual — 12/12/2026

- Branch autorizada: `feature/ai-sync-original-left`; `main` e Android/APK/DeX permanecem intocados; Equipe permanece congelada.
- CI #3897 / run `49017202229` / commit `69cda25197ba864ef08d6de2fd254bd73ed0b0da`: FAILED nos testes Sync Windows/Ubuntu e Cloud Worker. Playwright passou; Build/FlaUI foram skipped.
- Diagnóstico: (1) WordCue é classe, não record; teste de ocorrência usou `with` inválido (CS8858). (2) AcousticAnchorPairEvidence ainda tinha default SchemaVersion=1, embora provider/validator da ponte nova exijam v2; artefato e âncoras foram rejeitados no teste offline.
- Correção: default de evidência passa a schema v2; teste muta OccurrenceId no objeto WordCue diretamente, sem record clone. CI #3898 validará.
- Score acústico oficial: 92/100. Mapeamento permanece candidate-only/NeedsReview; trust anchor de produção e signer independente continuam bloqueados por insumos legítimos externos.

---

# STATUS — 12/12/2026 — proteção integral do orçamento DP

## CI consolidada
- CI #3889 / run `49009008866` / SHA `daaeedc`: SUCCESS 6/6.
- CI #3890 / run `49010772441` / SHA `63a56fdbcd2e61ac3a04e579036fb4d3b73e4992`: SUCCESS 6/6, incluindo Build Windows/artefatos e FlaUI Principal.
- Base de código validada antes desta atualização: `63a56fdbcd2e61ac3a04e579036fb4d3b73e4992`.

## Correções nesta sequência
- Orçamento DP agora conta a matriz efetivamente alocada `(n + 1) × (m + 1)`, não apenas `n × (m + 1)`.
- Teste de fronteira verifica orçamento insuficiente (49) versus tamanho exato (50) para matriz 5×10.
- `MatchTemporal` passa a recusar sequências acima de MaxReferenceFrames/MaxPlaybackFrames antes de validar ou copiar.
- Validação e cópia dos frames temporais observam CancellationToken.
- Testes reforçam integridade/monotonicidade do path reconstruído, recusa sem enumeração e cancelamento no meio da validação.

## Próxima ação
- Validar esta atualização na próxima CI automática da branch Principal; corrigir somente falhas observadas.
- Após CI verde, continuar auditoria do fluxo de evidência acústica real e limites de extração, sem duplicar engines/adapters.

## Limites
- Score acústico oficial: 92/100; sincronismo acústico real PT-BR ainda não validado.
- Candidate-only/NeedsReview; sem promoção automática de mapa, cues ou projeção.
- Trust anchor/manifesto independente de produção continuam ausentes.
- Principal-only; Equipe congelada; main, Android/APK/DeX, UI visual, player, scheduler, timeline ativa e projeção intocados.

