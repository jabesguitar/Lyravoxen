# 14B — Alinhamento acústico real da referência vocal

**Estado:** especificação pronta; execução real bloqueada por runtime/engine elegível e gravação autorizada.

Entrada: arquivo PCM identificado por SHA-256, taxa/canais/duração, letra UTF-8 preservada e hash, idioma pt-BR, recording/version ID e licença/consentimento. O adapter declara versão de código/modelo, hashes verificados pelo 14A, capacidades reais de canto/forced alignment e método de processamento.

Saída: timestamps por palavra e, quando suportado, fonema/sílaba; token e ocorrência preservados; confiança lexical/acústica separadas; provenance do artefato/método; códigos de abstenção por trecho. Avaliar contra referência humana independente: cobertura, omissões/extras, WER/CER, erro onset/offset mediano/P95/máximo, drift por seção, melismas/sustentações e falsos alinhamentos.

ASR genérico de fala não é presumido apto a canto PT-BR. Fixture, parser, build ou score do adapter não prova precisão. Sem evidência suficiente: LowEvidence/NeedsReview; não inventar timestamps, aplicar cues ou projetar.

Dependências: trust 14A e licença confirmados; referência vocal autorizada; anotações humanas independentes/adjudicação 14E; execução repetível do adapter real. Nenhum áudio real foi alinhado nesta rodada; score permanece 92/100.
