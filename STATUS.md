# STATUS — Estado operacional Principal (11/12/2026)

## Última CI validada
- Run: #3765 — https://github.com/jabesguitar/Lyravoxen/actions/runs/48887672473
- Resultado: SUCCESS 6/6 — Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, build Windows Principal e Desktop UI smoke (FlaUI).
- Commit: 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5.
- Artefatos: Windows x64 ID 16575950195; ZIP portátil ID 16575302020; instalador ID 16576000378. Todos não expirados na última leitura; expiração 11/03/2027 22:18:11 UTC.
- Correção #3764: EnumWindows agora coleta somente HWND/título/PID; FlaUI FromHandle é executado fora do callback, eliminando o timeout 0x800705B4. Nenhuma alteração no produto WPF.

## Estado de sincronismo
- 14F.9.3: extração vocal vazia termina em Failed, progresso 0/4, sem extração de playback e sem mapa/candidato. CI Sync Windows e Ubuntu passou na #3765.
- Orquestrador vocal→instrumental mantém binding/proveniência, cancelamento e NeedsReview; fixtures sintéticas não equivalem a evidência acústica real.
- Score acústico oficial permanece 92/100. Não inferir +5 p.p. funcional a partir de CI ou build.

## Próximos lotes
1. 14E.1: corrigir export de predições para marcar identidades como pendentes, sem assumir layer lead nem preencher occurrence/section automaticamente; adicionar regressões CI para CSV pendente e bloqueio de --require-identities.
2. 14E: só executar WhisperX contra corpus com pelo menos três gravações PT-BR distintas e autorizadas, vocal/playback relacionados, letras/revisões e consentimento para a avaliação.
3. 14A: trust anchor legítimo distribuído independentemente e manifesto assinado; nunca inventar chave de fornecedor ou confiar em hash proveniente do próprio manifesto.
4. 14D: campanha física em Intel i5 e Xeon; depende de acesso aos equipamentos.
5. 14F runtime/Holyrics: teste em playback real, seek, latência/jitter, projeção e aceite humano.

## Bloqueios e regras
- Nenhum corpus autorizado, evidência de consentimento, conjunto anotado independente, holdout ou trust anchor foi localizado nesta auditoria. Não declarar 14A/14E concluídos.
- Necessário duas anotações humanas independentes por palavra, terceira adjudicação, IDs section_id/occurrence_id/layer reais, holdout independente.
- Manter Principal-first; Equipe congelada até portagem final. Não tocar main, merge, Android/APK/DeX, layout, player, scheduler, timeline/cues ativa, projeção ou sync manual/fallback.
- Railway/OpenHands suspensa por decisão do usuário. Não acionar agentes externos não conectados/sem autorização.
- Próxima CI antes de qualquer novo push: verificar Actions ativas na branch.


## Atualização 11/12/2026 — CI #3766 e 14E.1b
- #3766 / 48889122614 / SHA bd19cf4287348d8ce467c1fe912d062bc83698e1: SUCCESS 6/6, inclusive FlaUI. Artefatos x64 16574664717, portable 16574024989, installer 16575274740.
- 14E.1b deixa section_id/occurrence_id/layer sem atribuição até anotação humana; teste de estrita incompletude está no commit 025f5de5bb870170b3bee151f84d5a4e49ba7a4d.
- #3767 com SHA 025f5de está queued; não marcar a suíte do novo teste como validada até #3767 completar.
- Score acústico continua 92/100; corpus PT-BR autorizado/holdout e trust anchor continuam bloqueios.
