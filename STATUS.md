# STATUS — atualização 12/12/2026 — deduplicação de candidatos

## CI
- CI #3886 / run `49006552390` / SHA `b7b3d7c`: SUCCESS 6/6.
- HEAD de código: `b47a472b299f322b7a5f172c8d7c7c97a05f3e5f`.
- CI #3887 / run `49007124811` / SHA `b47a472`: queued; validar deduplicação por buckets.

## Alteração em validação
- `TempoWarpedChromaSubsequenceMatcher.Match`: deduplicação de picos de localização agora usa buckets de 52 frames, pesquisa vizinha limitada e token de cancelamento.
- O critério exato de equivalência de localização por par foi mantido; score, margem, DP, limites e estados não mudaram.
- Otimização anterior de lookup de candidatos passou #3886 6/6.

## Limites
- Trust anchor/manifesto independente continuam ausentes; mVocalToolkit trusted composition não conectada à UI.
- Score acústico 92/100; sincronismo real PT-BR não validado.
- Principal-only; Equipe congelada; main, Android/APK/DeX, UI visual, player, scheduler, timeline ativa e projeção intocados.

---

