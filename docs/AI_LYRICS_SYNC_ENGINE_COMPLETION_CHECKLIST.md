# Lyravoxen AI Lyrics Sync Engine — weighted completion checklist

Updated: 2026-12-06
Branch: `feature/ai-lyrics-sync-engine`
Scope: Windows Desktop only. `main` read-only; Android/APK untouched.

This is the calculation source. Weights total exactly 100 points. Partial credit is awarded only for code present and connected to a real path; validation credit requires actual Windows CI evidence.

| Work package | Weight | Earned | Evidence / remaining work |
|---|---:|---:|---|
| Shared coordinator, deduplication, priority queue and bounded workers | 14 | 14 | Live/next/requests/remote routes, deduplication, promotion, bounded workers and reference-counted queued cancellation |
| Offline/Hybrid/Online policy and local-first lyric discovery | 7 | 7 | Persisted mode, strict Offline path and current library lyrics overriding stale cache |
| Persistent preparation cache and provenance | 7 | 7 | Atomic JSON cache keyed by video, mode and engine version, source and expiry |
| Per-song status feed and Windows UI surfaces | 7 | 7 | Per-track feed, 200-item retention, live alignment, cache save and profile-save states |
| Local audio-content fingerprint | 11 | 11 | Streaming constant-memory exact hash plus 12-segment coarse identity and 48-segment fine chroma sequence; bounded DTW handles global transposition, local tempo changes and tested section removal; candidate-only, never auto-applies |
| Safe Validated profile application | 9 | 8 | Exact local audio hash + lyrics revision + composition + 90% average lexical-similarity gate and 82% per word, explicit operator review and confirmation; YouTube/alternate-arrangement identity remains |
| Sung-word alignment | 19 | 11 | Whisper token timestamps, ordered lexical matching, positive-duration cues, monotonic timeline validation and rejection of material overlaps (>80 ms), plus lexical similarity gates; true music-aware forced alignment remains |
| Whisper model lifecycle manager | 6 | 6 | Consent, byte/percent progress, cancellation, retry, pinned model source, size and SHA-256 verification |
| All entry routes and remote/queue/history/library integration | 6 | 6 | Ao Vivo/LoadVideo, Próxima, Pedidos, remote req/lib/url queue, history selection and local MP3/WAV all enter the shared coordinator; route audit completed |
| Playback clock, seek/pause, projection and Holyrics integration | 4 | 3 | Stateless word clock and active-word highlighting in local projection for exact Validated profiles; Holyrics word-level projection remains |
| Windows build, automated execution and acceptance matrix | 10 | 8 | Windows build, tests, portable ZIP and installer have passed in prior CI; two points reserved for final real-PC/live/projection acceptance |
| **TOTAL** | **100** | **88** | **12 weighted points remain** |

## Current percentage

- Implementation and CI coverage: **88%**
- Remaining weighted work: **12%**
- This is the weighted AI synchronization engine scope only, not the percentage of the entire Lyravoxen application.

## Calculation corrections

The previous 82% figure was superseded because its category weights totaled 108 rather than 100. The corrected 76% figure was then increased only for subsequently implemented and tested local profile review and word-level projection playback. The current weights above sum exactly 100.

## Safe profile approval

A new WordCue draft remains `NeedsReview`. The Windows manual-sync tab now offers an explicit approval action. Approval requires:
1. Exact composition key.
2. Exact normalized local audio-content fingerprint.
3. Exact non-empty lyrics revision.
4. At least 90% confidence.
5. At least one valid word cue.
6. Operator confirmation after viewing a timestamped sample of the first 12 words.

If any check fails or the operator declines, the draft remains `NeedsReview`. The approval flow is restricted to local audio files with a usable local path. YouTube/remote recording identity still requires further work.

## Playback behavior

For an exact `Validated` local profile, a stateless absolute-clock lookup selects the active word and highlights it in the local ProjectionWindow. It naturally supports pause and backward/forward seek. Holyrics still receives phrase-level cues; word-level Holyrics projection remains open.

## Fingerprint limitations

The local audio-content hash is SHA-256 over normalized decoded audio samples. It tolerates gain changes but is not Chromaprint and is not invariant to pitch, tempo, encoding changes or alternate performances. Those arrangement-analysis capabilities remain.

## Evidence status

- Windows CI #1676 completed build, regression tests, portable ZIP and installer successfully.
- Windows CI #1678 completed build/tests after cancellation work.
- Windows CI #1679 completed successfully after fingerprint-worker serialization.
- Windows CI #1683 passed build/tests for live status publication.
- Windows CI #1691 passed build/tests and packaging for word-level local projection and local fingerprint persistence.
- Windows CI #1695 passed build/tests for explicit safe profile approval and confidence gates.
- Windows CI #1697 passed build/tests after stale-track guards; #1698 passed build/tests and portable packaging with timestamped review sample, installer was still running at the last check.
- CI #1699 validates fail-closed behavior when lyrics revision is missing.
- No local .NET SDK is available in the chat environment; compilation/test claims refer to Windows GitHub Actions.
- Two validation points remain reserved for final manual Windows playback, physical audio capture and Holyrics/projection acceptance.


## Additional regression coverage — Whisper model quarantine

A no-network test verifies that a model with the expected byte length but invalid content hash is quarantined and rejected. This strengthens the existing model lifecycle package; it does not change earned weight or the 79/21 weighted total.

## Local audio preparation through the shared coordinator

The latest coordinator route now performs local MP3/WAV fingerprinting, composition candidate lookup, lyrics revision calculation and exact Validated profile lookup. The live local-audio path consumes the returned result; the strict identity and stale-track safeguards remain in place.


## Latest CI evidence — batch 16/17

- CI #1706: completed successfully — Windows publish, full console regression suite, portable ZIP, Inno Setup installer build and artifact uploads.
- CI #1707: Windows publish, full console regression suite (including silent-audio spool cleanup), portable ZIP and artifacts passed; installer build/upload was still running at the last check.
- Two manual acceptance points remain reserved for real PC playback, physical audio capture and Holyrics/projection smoke test. Weighted total remains 81/100.


## CI #1707 final result

CI #1707 completed successfully: Windows publish, full console tests, portable ZIP, Inno Setup installer generation and artifact uploads. The manual Windows playback/audio/Holyrics acceptance points remain reserved.


## Atualização de estabilidade — CI #1735–#1738

Os quatro runs falharam após o publish da aplicação, na etapa de testes: #1735 WordCue→LyricCue; #1736/#1737 CS0128 por variável de teste duplicada; #1738 retenção do status feed (teste esperava 200, código mantinha 250). Correção aplicada no commit `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`, alinhando o limite a 200 e removendo constante morta. O run subsequente ainda precisa confirmar a correção. **Percentual funcional permanece 87/100**, sem crédito de conclusão por mera correção de regressão.


## CI #1739 — regressão de retenção corrigida

Run 47684066288 (#1739) validou com sucesso Restore, Windows publish, `Test cue timeline`, pacote portátil ZIP e uploads do executável e ZIP. O teste de retenção passou com limite de 200 entradas. Inno Setup foi instalado; no último acompanhamento, a etapa Build Windows installer ainda estava em andamento, portanto o resultado terminal/artefato do instalador não está confirmado. O percentual funcional permanece **87/100**; corrigir a regressão e passar CI valida estabilidade, não acrescenta escopo funcional.


## CI #1739 — resultado final (2026-12-06)

Run `47684066288` concluído com `success`. Windows Restore, publish/build, suíte `Test cue timeline`, pacote ZIP portátil, upload do executável, upload do ZIP, instalação do Inno Setup, geração do instalador Windows e upload do instalador passaram. A regressão de retenção do status feed em 200 entradas está validada. O percentual funcional permanece **87/100 (13 pontos restantes)**: correção de regressão e validação CI não acrescentam pontos funcionais. Aceite manual em PC/projeção continua pendente.


## Lote 27 — fingerprint temporal fino com DTW (2026-12-06)

A fingerprint local mantém o SHA-256 normalizado como identidade exata e acrescenta ArrangementFeatures, uma sequência cromática de 48 segmentos. Um DTW limitado compara sequências com uma única rotação global de semitons e tolera variações locais de andamento e uma seção intermediária removida. O recurso só descobre perfis candidatos da mesma composição; não altera a regra de aplicação, que continua exigindo fingerprint SHA-256 exato, revisão exata da letra e aprovação humana.

Validações sintéticas adicionadas:
- Progressão harmônica transposta: reconhecida como candidata.
- Mudança local de duração entre seções: reconhecida.
- Remoção de seção intermediária: reconhecida como candidata.
- Progressão em ordem invertida: rejeitada como candidato forte.
- Integração do coordenador: perfil de gravação alternativa aparece apenas em ArrangementCandidates; perfil exato Validated continua sendo escolhido somente por SHA-256 e revisão de letra.
- Compatibilidade: assinaturas antigas chroma-temporal-v2 ainda podem gerar candidato por igualdade exata; não são convertidas em identidade exata.

CI #1780 (47686005874) concluiu build, suíte Test cue timeline, ZIP portátil, instalador e uploads com success. CI #1785 (47686193761) também concluiu com success: Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads passaram, incluindo os testes de mudança local de andamento e remoção de seção. CI #1786 passou Restore, Build e Test cue timeline com a regressão adicional de cópia de ArrangementFeatures nos snapshots; empacotamento/instalador ainda estava em execução na última verificação.

O item de fingerprint passa de 10/11 para 11/11. O total ponderado sobe de **87/100 para 88/100**; restam **12 pontos**. Não há crédito adicional para forced alignment, perfil remoto/YouTube, projeção palavra-a-palavra no Holyrics ou aceite físico em Windows.
