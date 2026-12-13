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
