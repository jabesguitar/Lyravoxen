# Lyravoxen — regra oficial de conclusão por marcos inteiros

**Data:** 13/12/2026  
**Branch autorizada:** `feature/ai-sync-original-left` (Principal)  
**Estado funcional verificado:** 5/9 — não alterado por CI.

## Diretriz confirmada pelo usuário

A conclusão deve avançar somente pelos quatro marcos funcionais inteiros abaixo. Não subdividir marcos em sublotes para contabilizar progresso, nem confundir commits, jobs, testes contratuais, compilações ou artefatos com avanço funcional.

| Marco | Nome | Evidência obrigatória para aceite |
|---|---|---|
| **6/9** | Alinhamento acústico real | Pelo menos três pares PT-BR vocal/instrumental autorizados, letras correspondentes, direitos e consentimento documentados, duas anotações humanas independentes por gravação, adjudicação, holdout sem vazamento e execução real do fluxo vocal→instrumental. |
| **7/9** | Calibragem real | Calibração baseada nos resultados do marco 6, com holdout congelado e métricas observadas: cobertura, omissões/extras, erro temporal P50/mediana, P95, máximo e drift. |
| **8/9** | Testes físicos | Execução nos computadores Intel i5 e Xeon reais, com identificação de CPU/ISA, RAM, SO, versões/hashes, latência, CPU e memória. CI hospedada não substitui esses testes. |
| **9/9** | Aceitação final | Teste ponta a ponta no layout Principal: preparação, playback, seek/restart, sincronização, projeção e integração Holyrics, com aceite humano. |

## Regras de execução

- Trabalhar na branch Principal autorizada. Não alterar `main`, `feature/ai-sync-equipe-right`, Android/APK/DeX, layouts, player, timeline ou projeção de produção.
- Executar lotes de engenharia completos e coesos; não publicar sublotes como marcos funcionais.
- Corrigir defeitos reproduzíveis e reutilizar producer, extrator, mapper, loader, harness e validadores existentes. Não duplicar componentes.
- Preservar `unsigned`, `NeedsReview`, `MappedForReview`, shadow-only e trust fail-closed até existir signer/trust anchor legítimo provisionado pelo host.
- Não gerar chave, assinatura, licença, consentimento, gravação ou anotação fictícia para contornar gates.
- Não tratar fixture, mock, áudio sintético, compilação, CI verde ou revisão estática como prova de alinhamento acústico real.
- A intenção do usuário de enviar os dados foi confirmada; os arquivos ainda precisam ser recebidos e validados. Nenhum corpus ou autorização é presumido.
- O marco seguinte só pode ser aceito após a evidência do marco anterior. Não afirmar que 7/9, 8/9 ou 9/9 foram concluídos antes das respectivas medições e aceites.

## Checkpoint de referência

- Último commit de código validado: `7d6f8e330a7c2e2597b8cfe2c87931d2103b0a13`.
- Windows build #3954, run `49059048607`: SUCCESS 6/6. Isso valida a suíte de CI, não sincronismo musical real.
- HEAD documental consultado antes deste registro: `141bac19afe38187bd993ce7e61b0349e3288148`.
- Bloqueios externos identificados: corpus PT-BR autorizado e adjudicado; trust anchor/signer de produção provisionado pelo host; acesso físico aos equipamentos; aceite humano Principal/Holyrics.

Este registro formaliza a sequência e os critérios de aceite. Não declara nenhum marco adicional concluído.


## Atualização operacional — 13/12/2026

- Plano de desbloqueio executável: `docs/PLAN_DEBLOQUEIO_REAL_MARCO_6_DE_9_2026-12-13.md` (commit `5872b254b12d805ab25d7c776293b17a58c38d70`).
- #3956 / run `49060912417`: SUCCESS 6/6 no commit `d9eb6e843e9f026086fc842ebddfd153f838765b`.
- #3957 / run `49062081644`: SUCCESS 6/6 no commit `34c0d74623381306e581b6f6ce35452d2cb8821d`.
- O 6/9 continua condicionado a três pares PT-BR autorizados, letras liberadas, anotação independente dupla, adjudicação, holdout e execução real com runtime legítimo. O CI não altera o marco funcional 5/9.
- Preferir stems exportados da mesma sessão DAW; WAV PCM 24-bit/44.1–48 kHz. ELAN/Praat para anotação humana; FFmpeg já disponível no toolchain. Ver plano para papéis, sequência e rota XIM Audio.
