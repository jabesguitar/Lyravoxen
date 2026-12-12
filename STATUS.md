# STATUS — atualização 12/12/2026 — lookup de âncoras otimizado

## CI
- CI #3885 / run `49005831716` / SHA `d1fdbe9`: SUCCESS 6/6.
- HEAD de código: `b7b3d7c013f2234f05665ccd611e0ea1df366957`.
- CI #3886 / run `49006552390` / SHA `b7b3d7c`: queued; validar otimização.

## Alterações validadas
- Proveniência da sequência temporal observa CancellationToken e tem teste pré-cancelado no harness existente; #3885 passou 6/6.
- Extração temporal e hashing UI canceláveis foram validados na #3884.

## Alteração em validação
- `AcousticAnchorCandidateProducer`: índice first-wins para diagnóstico por (SectionId, OccurrenceId); lower-bound binário com token para encontrar frame pelo EndSeconds monotônico. Evita buscas lineares repetidas por âncora.
- Sem mudanças em score thresholds, critérios de alinhamento, layout, UI, timeline/cues ativas ou projeção.

## Limites
- Trust anchor/manifesto independente continuam ausentes; mVocalToolkit trusted composition ainda não conectado à UI.
- Score acústico permanece 92/100; não há validação acústica real PT-BR nesta etapa.
- Principal-only; Equipe congelada; main, Android/APK/DeX, player e scheduler intocados.

---

