# STATUS — atualização 12/12/2026 — regressão temporal reposicionada

## Branch e CI
- Branch: `feature/ai-sync-original-left` (Principal). HEAD de código: `7c8778617490b781667a2513410569726366f36c`.
- CI #3883 / run `49004912477` / SHA `6e5fe76`: Sync Windows SUCCESS, Sync Ubuntu SUCCESS, Playwright SUCCESS; Cloud Worker FAILURE por teste colocado em projeto que não linked o serviço; Build/FlaUI skipped.
- Erro específico: CS0103 em OfflineTests para `LocalAudioFingerprintService`. Causa isolada e documentada.
- Correção de teste em `7c87786`: regressão movida ao `AudioExtractionTests` existente em PlaybackReferenceMapper.Tests, que já referencia NAudio e LocalAudioFingerprintService. OfflineTests restaurado sem referência nova.
- CI #3884: aguardar execução sobre HEAD corrigido; não declarar a extração cancelável aprovada até sucesso total.

## Implementação em validação
- `LocalAudioFingerprintService.ExtractTemporalChromaFrames`: token opcional, verificação na entrada, por buffer e por frame.
- UI Principal: hash incremental assíncrono com token e token propagado para extração vocal e playback; nenhuma mudança visual.
- Cancelamento cooperativo entre leituras/frames; decoder síncrono individual não pode ser interrompido dentro da chamada nativa.

## Limites
- Trust anchor/manifesto independente de produção continuam ausentes; composição mVocalToolkit confiável ainda não está conectada à UI.
- Score acústico permanece 92/100. Não há validação acústica real PT-BR nesta etapa.
- Equipe congelada; main, Android/APK/DeX, player, scheduler, timeline/cues ativas e projeção intocados.

---

