# Retomada objetiva — 14F.1 — 11/12/2026

> Protocolo obrigatório: leia [AGENTS.md](../AGENTS.md) antes de qualquer execução ou alteração.

## Ponto de controle GitHub
- Repositório: `jabesguitar/Lyravoxen`.
- Branch Principal: `feature/ai-sync-original-left`.
- Último commit funcional/teste: `5f3fd60362ee38bceeb9d3005261141334250154`.
- Commit de preparação do projeto de testes: `ced2fedfcd18087b0b5eb78bdad8baa855bab5b7`.
- Não alterar `main`, não mesclar branches e não misturar layouts.

## Execuções verificadas
- Windows build #3615 — run [48706888085](https://github.com/jabesguitar/Lyravoxen/actions/runs/48706888085), SHA `a728784abf1a078f903dc6621b5fd5470f0fcd97`: SUCCESS 6/6. Corrigiu a asserção de aspas CSV do teste 14D.1.
- Run [48718067302](https://github.com/jabesguitar/Lyravoxen/actions/runs/48718067302), commit `ced2fedfcd18087b0b5eb78bdad8baa855bab5b7`: SUCCESS 6/6, incluindo build Windows, Playwright, sync Windows/Ubuntu e FlaUI Principal.
- Run [48718088668](https://github.com/jabesguitar/Lyravoxen/actions/runs/48718088668), commit `5f3fd60362ee38bceeb9d3005261141334250154`: SUCCESS 6/6, incluindo os testes incrementais 14F.1 em Windows e Ubuntu.
- Artefatos do run 48718088668: Principal x64 `16490260150`; Principal installer `16489338926`; Principal portable `16488937207`.
- `main` permaneceu em `af1707305fc6851628fcf070f5a19b26b2471134`.

## Alterações deste ciclo
- `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj`: adicionados links de compilação para `AiSyncIncrementalSessionContract` e `VocalPlaybackIncrementalSessionOrchestrator`.
- `tests/PlaybackReferenceMapper.Tests/Program.cs`: adicionado `IncrementalVocalPlaybackSessionTests`.
- Evidência: o log Windows e o log Ubuntu confirmam:
  - `14F.1 incremental orchestrator publishes only a bound candidate requiring human review`;
  - `14F.1 rejects stale result revisions without publishing a candidate`.
- Um warning `CS8629` preexistente no teste de janela explícita continua aparecendo na linha próxima de 198; não causou falha. Corrigir em uma alteração focada futura.

## Estado técnico real
- O contrato e o orquestrador incremental estão cobertos por teste executável em Windows e Ubuntu.
- A integração de runtime ao Estúdio de IA ainda NÃO está concluída: `MainWindow.AiStudioWorkspace.cs` oferece vocal stem e preview, mas ainda não possui seleção explícita de áudio instrumental de playback ligada ao orquestrador.
- A integração proposta deve reutilizar `TurboLyricsAlignmentPreview.OccurrenceCues` para agrupar seções/ocorrências em `VocalReferenceSegment`, selecionar separadamente o playback WAV, extrair frames via `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, calcular proveniência e executar `VocalPlaybackIncrementalSessionOrchestrator`. Resultado permanece candidate-only/NeedsReview.
- Não criar novo motor, não criar cues, não alterar timeline ativa nem projetar automaticamente.
- Validação acústica com gravações reais autorizadas, holdout, métricas mediana/P95/máximo/drift e hardware físico continua NOT VALIDATED. Score permanece 92/100.

## Paridade Principal/Equipe
- A branch Equipe `feature/ai-sync-equipe-right` não contém atualmente `AiSyncIncrementalSessionContract.cs` nem `VocalPlaybackIncrementalSessionOrchestrator.cs`.
- Por isso, os novos testes não foram portados para Equipe: faltam as implementações de origem nessa branch. Não copiar cegamente o layout nem transplantar em bloco. Reconciliar diferenças e fazer portagem seletiva após a integração Principal ser validada.

## Próxima sequência
1. Aguardar nenhuma CI ativa na Principal antes de novo push.
2. Implementar seleção separada do playback instrumental e caller incremental no painel existente, preservando os fluxos mVocalToolkit/Turbo-Lyrics e o layout.
3. Adicionar testes focados para agrupamento de ocorrências, ausência de segmentos suficientes, fontes idênticas, cancelamento e hash/proveniência alterados.
4. Rodar CI Principal e revisar FlaUI.
5. Só então avaliar portagem seletiva para Equipe, começando por reconciliar a ausência dos serviços incrementais.
6. Não declarar sincronismo acústico real validado sem áudio autorizado e evidência adjudicada.


## Integração de runtime — 11/12/2026 (continuação)
- Commit `605ba69170a2aac79eef6e84897c5099e1362d49`: adicionou ao painel Turbo-Lyrics seleção separada de instrumental WAV e ação “Comparar vocal × playback”. Usa `OccurrenceCues` para segmentar por seção/estrofe, SHA-256 antes/depois, proveniência independente, sessão incremental e resultado apenas diagnóstico/NeedsReview.
- O run `48719886077` falhou apenas no gate de cobertura da Ajuda: os dois rótulos novos não estavam documentados; os testes de sincronismo Windows/Ubuntu e Playwright passaram. Correção em `924f30cf69db759907e036bf6ffedd57639df1c7` documentou ambos os controles.
- Run `48720025454` — SUCCESS 6/6, incluindo Help coverage, build Windows, pacote portable/installer e FlaUI Principal.
- Commit `2b925d801090fb76da728dd2f2e8f0883ff1bce8`: adiciona bloqueio se a letra mudou após o CTC e se o SHA do vocal mudou desde a prévia; também elimina warning nullable `CS8629` do teste.
- Run `48720762590` — SUCCESS em todos os seis jobs: Cloud Worker, Playwright, sync Windows/Ubuntu, build Windows e FlaUI Principal. Artefatos: x64 `16490681316`, portable `16490487706`, installer `16490252895`.
- O gate de build e o smoke test de janela passaram; isso comprova compilação e abertura do WPF, não uma sessão acústica real com áudio fornecido pelo usuário.

## Próxima validação
- Testar a seleção separada de WAV e o fluxo com gravações reais autorizadas, verificando segmentos identificados, hash vocal igual ao da prévia CTC, hash estável durante extração, proveniência independente, âncoras monotônicas e abstinência em caso de ambiguidade.
- Não aplicar cues nem projetar. Registrar mediana/P95/máximo/drift após adjudicação humana.
- A branch Equipe continua sem os dois serviços incrementais; portagem requer reconciliar primeiro os serviços e o layout, sem cópia cega.


## 14F.2 — segmentação determinística e validação CI
- Commit `2fe0c0b54e4ac5c767eadc1f1364d0568171cfcb`: criou `VocalReferenceSegmentBuilder`, substituiu o agrupamento inline da UI pelo builder validado e acrescentou quatro testes.
- Testes 14F.2 confirmados nos logs Windows e Ubuntu: agrupamento por seção/estrofe, recusa de ocorrência única, rejeição de limites sobrepostos e rejeição de intervalos inválidos.
- Run [48721687471](https://github.com/jabesguitar/Lyravoxen/actions/runs/48721687471) — SUCCESS 6/6: cloud-worker/help/static checks, sync Windows, sync Ubuntu, Playwright, build Windows e FlaUI Principal.
- Artefatos desse run: portable `16490153820`; installer `16490044388`; x64 `16489994228`.
- A build e o smoke test de janela passaram; não há evidência ainda de execução acústica real com áudio autorizado do usuário.
- Próxima ação: teste de ponta a ponta do fluxo no AI Studio com vocal stem e instrumental WAV autorizados, confirmar abstinência em casos ambíguos, medir mediana/P95/máximo/drift e adjudicar manualmente. Não aplicar timeline/projeção.
