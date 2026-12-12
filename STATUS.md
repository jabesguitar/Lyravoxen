# STATUS — atualização 12/12/2026 — cliente mVocalToolkit e cancelamento

## CI e commits
- CI #3881 / run `49003298624` / SHA `3f869528d4075098c6f424155e14e6ca105a5936`: SUCCESS 6/6, incluindo build Windows e FlaUI Principal.
- HEAD de código atual: `cff9f9a32f3cc118f87edc2017ead60149927b5d`.
- CI #3882 / run `49004110255` / SHA `cff9f9a`: em execução. Valida a correção do cancelamento em `MVocalToolkitClient.CheckAsync` e a regressão no OfflineTests.

## Alterações validadas
- Hash de áudio incremental cancelável no produtor acústico e no orquestrador de sessão; CI #3879 e #3881 passaram respectivamente.
- Todas as quatro chamadas de hashing no orquestrador de sessão passam o CancellationToken.
- Cancelamento no mVocalToolkit: após #3882 passar, o token caller não deve mais ser traduzido como runtime unavailable; timeout HTTP continua classificado como indisponibilidade.

## Integração/limites
- UI Principal usa mVocalToolkit manualmente para preview; não chama `MVocalToolkitTrustedHostComposition` nem `AutonomousAlignmentOrchestrator`. O caminho de alinhamento vocal→instrumental continua candidate-only/NeedsReview.
- Trust anchor/manifesto independente legítimo não foi provisionado; promoção de engine continua fail-closed.
- Score acústico oficial permanece 92/100. Sem corpus PT-BR autorizado, anotações independentes, adjudicação e holdout, não declarar sincronismo real.

## Próxima ação
1. Fechar CI #3882; corrigir somente falhas comprovadas por logs.
2. Depois da aprovação, revisar integração operacional mVocalToolkit sem ultrapassar o bloqueio de trust anchor.
3. Manter Principal-only, Equipe congelada; não tocar main, Android/APK/DeX, UI/layout, player, scheduler, timeline ativa ou projeção.

---

