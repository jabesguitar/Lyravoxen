> Protocolo obrigatório: leia e cumpra [AGENTS.md](../AGENTS.md) e os documentos de retomada antes de executar qualquer ensaio. Este roteiro não autoriza enviar mídia privada ao GitHub.

# 14K.4 — Checklist local para ensaio autorizado de alinhamento PT-BR

## Objetivo e limite

Preparar um ensaio **local, offline e candidate-only** do alinhador WhisperX existente. O checklist separa quatro provas diferentes: integridade/autorização das fontes; execução concreta do worker local; qualidade contra ground truth humano independente; e avaliação posterior de transferência para playback instrumental.

Nenhuma etapa libera publicação de WordCue, scheduler, player ou projeção. O estado continua NeedsReview/CandidateOnly até aprovação independente e autorização específica.

## A. Corpus e direitos — obrigatório antes de abrir o worker

- [ ] Existe um WAV vocal isolado, gravado/licenciado com autorização explícita para processamento local e avaliação de sincronização.
- [ ] Existe um WAV instrumental correspondente, independente da gravação vocal (não é loopback, mix do sistema, extração da mesma gravação nem cópia reencodificada da fonte vocal).
- [ ] O responsável confirmou por escrito a origem e o uso permitido de ambos os arquivos.
- [ ] O manifesto local usa IDs opacos; não inclui nome de pessoa, e-mail, caminho de usuário ou metadado desnecessário.
- [ ] Os dois arquivos são WAV PCM ou IEEE-float suportado; duração, sample rate, canais e tamanho foram inspecionados.
- [ ] SHA-256, tamanho e duração foram calculados localmente e permaneceram estáveis durante a leitura.
- [ ] A letra PT-BR corresponde exatamente à gravação vocal, com LyricRevisionId e SHA-256 do texto.
- [ ] A revisão da letra está autorizada para uso no ensaio; não incluir letra integral no repositório, logs ou receipt.
- [ ] O mapa vocal→instrumental foi preparado/revisado por pessoa competente para a mesma versão e arranjo, com ocorrências repetidas identificadas separadamente.
- [ ] Nenhuma identidade de ocorrência, camada vocal ou âncora foi inferida apenas por similaridade automática.

**Bloqueio:** se qualquer item acima estiver pendente, não iniciar o ensaio. Registrar NotMeasured/Rejected com motivo, sem fabricar receipt de sucesso.

## B. Ground truth independente

- [ ] Dois anotadores humanos marcam início/fim das palavras audíveis na voz principal, sem consultar timestamps previstos pelo WhisperX.
- [ ] Cada anotação identifica seção, ocorrência concreta (ex.: chorus_01, chorus_02) e camada (lead, backing_1, adlib).
- [ ] Divergências são adjudicadas por terceiro processo/revisor, sem deslocar a referência para coincidir com a previsão.
- [ ] A referência final é congelada e recebe hash antes de avaliar resultados.
- [ ] Faixas/casos de holdout são separados antes de observar os resultados; não reutilizar o holdout para ajustar parâmetros.
- [ ] A previsão é pareada por palavra/ocorrência/camada; palavras omitidas/extras são preservadas como erros, não removidas manualmente.

## C. Runtime e attestation WhisperX local

- [ ] WhisperXSetupService.IsPrepared confirma ambiente local preparado.
- [ ] Python, WhisperX, PyTorch, FFmpeg e modelo de alinhamento português existem no ambiente offline.
- [ ] whisperx-pt-environment.json confirma verified_offline, idioma pt, dispositivo cpu, modelo esperado e offline=true.
- [ ] O hash SHA-256 consolidado, quantidade e bytes do modelo foram calculados com -HashModelFiles.
- [ ] O SHA-256 do worker align.py corresponde ao manifesto.
- [ ] WhisperXRuntimeAttestationValidator.TryValidate retorna sucesso no diretório e worker exatos usados.
- [ ] Nenhum download implícito é permitido; manter HF_HUB_OFFLINE=1 e TRANSFORMERS_OFFLINE=1.
- [ ] O tempo limite e cancelamento encerram o processo filho e seus descendentes; logs não contêm áudio, letra integral, tokens ou caminhos sensíveis.
- [ ] Registrar versão/revisão do código, runtime, modelo, worker e attestation fingerprint.

**Nota de integração:** WhisperXForcedAlignmentClient.AlignAsync é um executor concreto de processo local. A auditoria 14K identificou que ainda falta uma implementação concreta de ISingingAlignmentLocalRunner ligada ao SingingAlignmentEvaluationOrchestrator. Não declarar o caminho 14K como executando WhisperX até esse adapter existir, ser testado e passar pelo gate de attestation. Não inventar EngineProfile, revisão imutável, licença verificada, RecordingId ou proveniência para preencher o contrato.

## D. Execução candidate-only

- [ ] Executar somente com a configuração local explicitamente habilitada e attestation válida.
- [ ] Conferir novamente hashes/duração dos dois WAVs antes e depois do processamento.
- [ ] Confirmar que a identidade do candidato corresponde ao WAV vocal exato e à revisão exata da letra.
- [ ] Confirmar que o worker não publicou cues, não alterou scheduler/player e não acessou rede.
- [ ] Preservar a resposta bruta e o log local em diretório protegido, sem commit.
- [ ] Emitir receipt de metadados sem bytes de áudio, texto integral da letra ou caminhos absolutos.
- [ ] Se não houver ground truth independente, manter métricas null e status CandidateReady/NotMeasured; nunca preencher zero.

## E. Métricas e relatório

Relatar separadamente:
- cobertura lexical, omissões, extras e duplicações;
- erro absoluto de início, fim e ponto médio: mediana, P95 e máximo;
- drift assinado global e por seção/ocorrência/camada;
- estabilidade entre repetições;
- CPU, RAM e tempo realmente observados (ausência = null, não zero);
- timeout, cancelamento, abstention, falha de attestation e alterações de arquivo;
- resultado no holdout que não participou do ajuste.

Definir critérios de aprovação antes de examinar os resultados. A tolerância ilustrativa de 150 ms não é automaticamente um limite de aceite. WhisperX é um forced aligner de fala e sua saída lexical não equivale, por si só, à confiança acústica de canto.

## F. Transferência vocal → playback instrumental

Este é um ensaio separado e posterior. Requer:
- [ ] par independente autorizado;
- [ ] mapa de âncoras auditado para o mesmo arranjo/ocorrência;
- [ ] sequências cromáticas com identidade/hash de cada gravação;
- [ ] matcher sem ambiguidade e sem atravessar lacunas/ocorrências distintas;
- [ ] validação por holdout independente;
- [ ] resultado permanece CandidateOnly/NeedsReview.

O alinhamento vocal não deve copiar timestamps crus para o instrumental. A transferência depende do mapa e da evidência de correspondência entre gravações.

## G. Registro final

| Campo | Valor permitido |
|---|---|
| Estado do corpus | autorizado / bloqueado |
| Runner concreto 14K | ausente / implementado e atestado |
| Execução WhisperX | não executada / concluída / abstida / falhou |
| Ground truth | ausente / independente / adjudicado |
| Holdout | ausente / executado |
| Mediana / P95 / máximo / drift | valor medido ou NÃO MEDIDO |
| Publicação/scheduler/projeção | sempre bloqueado nesta etapa |

## Critério de saída

Só considerar o ensaio 14K.4 executado quando o worker concreto ligado ao orquestrador passar a attestation, o par autorizado for processado localmente, o ground truth humano independente for comparado e o receipt/resultados forem revisados. CI verde e fixtures não substituem nenhuma dessas evidências.

**Estado neste checkpoint:** checklist criado; nenhum áudio real foi fornecido ou processado. Métricas acústicas permanecem **NÃO MEDIDAS**; score histórico 92/100 não é alterado.