# STATUS — atualização 12/12/2026 — alocação tardia de paths DP

## CI
- CI #3887 / run `49007230884` / SHA `b47a472`: SUCCESS 6/6.
- HEAD de código: `83b6048648c9636a99ab61d6865f6e655c1d8d5f`.
- CI #3888: validar refatoração de path allocation e backtracking cancelável.

## Mudança em validação
- Matcher DP coleta metadados por endpoint e só reconstrói PathPoint para picos sobreviventes.
- Deduplicação local usa buckets canceláveis; semântica de score, margin, start, end, length e path preservada.
- Backtracking observa CancellationToken.

## Limites
- Trust anchor/manifesto independente de produção continuam ausentes; mVocalToolkit trusted composition não conectada à UI.
- Score acústico 92/100; sincronismo real PT-BR não validado.
- Principal-only; Equipe congelada; main, Android/APK/DeX, UI visual, player, scheduler, timeline ativa e projeção intocados.

---

