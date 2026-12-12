# STATUS — atualização 12/12/2026 — proveniência temporal cancelável

## Última CI concluída
- CI #3884 / run `49005055283` / SHA `7c8778617490b781667a2513410569726366f36c`: SUCCESS 6/6.
- HEAD de código: `d1fdbe9de6e8e31fb1d5ad57bf8037ebccd69258`.
- CI #3885: valida a alteração de cancelamento em `ComputeSequenceProvenance` e a regressão em TimelineTests.

## Alteração em validação
- `ComputeSequenceProvenance(frames, cancellationToken)`: checkpoints na entrada, por frame, antes/depois da serialização e após hash.
- Orquestrador e UI encaminham o token; regressão pré-cancelada adicionada ao teste existente `VocalPlaybackIncrementalSessionOrchestratorTests`.
- Extração temporal cancelável e hash incremental UI já validados na #3884; sem mudanças visuais.

## Limites e pendências
- Serialização JSON/SHA-256 são operações indivisíveis entre checkpoints, com volume limitado pelo máximo de frames. Não otimizar prematuramente.
- Trust anchor/manifesto independente continuam ausentes; mVocalToolkit trusted composition ainda não conectado à UI.
- Score acústico permanece 92/100; não há validação acústica real PT-BR nesta etapa.
- Principal-only; Equipe congelada; main, Android/APK/DeX, player, scheduler, timeline ativa e projeção intocados.

---

