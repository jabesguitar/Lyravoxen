# STATUS — Lyravoxen

## Checkpoint atual — 12/12/2026

- Branch autorizada: `feature/ai-sync-original-left`; `main` e Android/APK/DeX permanecem intocados; Equipe permanece congelada.
- Última CI concluída: #3892 / run `49012673808` / commit `4a9c1059cce91c51722c010a9a09fe2dc41e9690` — SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, Build Windows e FlaUI Principal.
- Próxima revisão: regressões de lista Count-only para playback acima de 4096, recorte de referência acima de 512 por segmento e preservação de progresso 25%/ausência de hash de playback no orquestrador.
- Testes adicionados nesta revisão são contratos sintéticos; aguardam CI #3893. Não representam validação acústica real.
- Score acústico oficial: 92/100. Mapeamento permanece candidate-only/NeedsReview; assinatura de produção bloqueada por trust anchor legítimo e autoridade independente.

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

