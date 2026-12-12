# STATUS — atualização 12/12/2026 — extração temporal cancelável

## CI e HEAD
- CI #3882 / run `49004110255` / SHA `cff9f9a32f3cc118f87edc2017ead60149927b5d`: SUCCESS 6/6.
- HEAD de código: `6e5fe76cd7b963d9699e4f7669c2dd87353b6dbe`.
- CI #3883 / run `49004912477` / SHA `6e5fe76`: queued; aguardar validação completa.

## Mudança em validação
- `LocalAudioFingerprintService.ExtractTemporalChromaFrames` agora aceita CancellationToken opcional e observa cancelamento na entrada, por buffer e durante processamento de frames.
- UI Principal passa token para extração de vocal e playback, e substituiu hash monolítico por SHA-256 incremental assíncrono com `ReadAsync(token)` nas quatro verificações antes/depois.
- Teste de regressão de token pré-cancelado adicionado ao harness OfflineTests existente.
- Não houve mudança visual, nem alteração de player, scheduler, timeline/cues ativas ou projeção.

## Limites e próximos passos
- O decoder síncrono de codec não pode ser interrompido no meio de uma chamada nativa individual; a extração observa cancelamento em cada buffer/frame.
- Após #3883 passar, auditar a próxima fronteira de cancelamento no pipeline real sem criar serviços equivalentes ou testes duplicados.
- Trust anchor/manifesto independente ainda não provisionado; mVocalToolkit trusted composition continua não conectado à UI. Score acústico permanece 92/100; sincronismo real PT-BR não validado.
- Somente Principal; Equipe congelada; main e Android/APK/DeX intocados.

---

