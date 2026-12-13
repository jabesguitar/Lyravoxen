# 14B — Alinhamento acústico real da referência vocal

**Estado:** especificação pronta; execução real bloqueada por runtime/engine elegível e gravação autorizada.

Entrada: arquivo PCM identificado por SHA-256, taxa/canais/duração, letra UTF-8 preservada e hash, idioma pt-BR, recording/version ID e licença/consentimento. O adapter declara versão de código/modelo, hashes verificados pelo 14A, capacidades reais de canto/forced alignment e método de processamento.

Saída: timestamps por palavra e, quando suportado, fonema/sílaba; token e ocorrência preservados; confiança lexical/acústica separadas; provenance do artefato/método; códigos de abstenção por trecho. Avaliar contra referência humana independente: cobertura, omissões/extras, WER/CER, erro onset/offset mediano/P95/máximo, drift por seção, melismas/sustentações e falsos alinhamentos.

ASR genérico de fala não é presumido apto a canto PT-BR. Fixture, parser, build ou score do adapter não prova precisão. Sem evidência suficiente: LowEvidence/NeedsReview; não inventar timestamps, aplicar cues ou projetar.

Dependências: trust 14A e licença confirmados; referência vocal autorizada; anotações humanas independentes/adjudicação 14E; execução repetível do adapter real. Nenhum áudio real foi alinhado nesta rodada; score permanece 92/100.

## Atualização 14B — 13/12/2026 — fluxo real disponível, corpus pendente

- O fluxo vocal→instrumental já está ligado no AI Studio (`MainWindow.AiStudioWorkspace.cs` L555–831): vocal stem WAV PCM, CTC local em modo sombra, playback WAV PCM, extração de cromas temporais com `LocalAudioFingerprintService`, `VocalPlaybackIncrementalSessionOrchestrator` e candidato unsigned/NeedsReview.
- O CTC usa modelo português de fala `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; a UI avisa que o checkpoint não foi treinado em canto. Não presumir precisão de canto PT-BR.
- A comparação vocal→instrumental não altera cues, timeline, player ou projeção. A evidência continua unsigned; sem signer independente não é elegível para mapper confiável.
- O impedimento imediato de 6/9 é corpus autorizado e adjudicado, não falta de botão ou de extrator. Exigência: pelo menos três pares PT-BR vocal/instrumental correspondentes, letras, direitos/consentimento, duas anotações independentes por gravação, adjudicação e holdout.
- CoVox (CC BY-NC-SA) não confirma instrumental pareado; MSingers não tem licença confirmada nem playback instrumental confirmado; Team BRAPA Public Corpus tem Custom ToS e conteúdo pareado não verificado. Contato público Team BRAPA: contato@teambrapa.com.br.
- Nenhum alinhamento acústico real foi executado nesta rodada. Score 92/100 e progresso 5/9 permanecem.


## 14B.3 — correção do matcher (13/12/2026)

A revisão encontrou uma falha no matcher nearest-first: a escolha local do candidato mais próximo podia reduzir o número total de correspondências 1:1 válidas. O avaliador foi alterado para programação dinâmica monotônica, com objetivo lexicográfico: (1) maximizar correspondências e (2) minimizar o erro absoluto total na origem. A matriz de decisões é limitada pelo contrato de no máximo 5.000 âncoras.

A regressão adversarial passou no Cloud Worker/OfflineTests e o build #3969 (run `49112116787`) concluiu SUCCESS 7/7, incluindo build Windows, artefatos e FlaUI. A correção melhora a confiabilidade das métricas de diagnóstico; não comprova sincronismo real nem eleva o gate 6/9. Marco permanece 5/9, score 92/100, até corpus PT-BR autorizado, anotações independentes/adjudicação, holdout, trust host legítimo e testes físicos/finais.


## 14B.3 — cancelamento cooperativo (13/12/2026)

O AI Studio encaminha agora seu token de cancelamento ao avaliador vocal→instrumental. O token é observado no início dos overloads, na validação dos candidatos, durante a programação dinâmica (por linha e a cada 256 candidatos), no backtracking e antes/depois da validação do artefato do produtor. A UI preserva o tratamento existente de `OperationCanceledException`; nenhum XAML/layout, timeline, cue ou projeção foi alterado.

Testes de cancelamento nos dois overloads passaram em Cloud Worker e Windows OfflineTests. Build #3970 (run `49112954829`) concluiu SUCCESS 7/7, incluindo FlaUI. A correção melhora responsividade/cancelamento, mas não é evidência de alinhamento acústico real. Marco funcional permanece 5/9 até corpus PT-BR autorizado, anotações independentes/adjudicação, holdout, hardware físico e aceite final.
