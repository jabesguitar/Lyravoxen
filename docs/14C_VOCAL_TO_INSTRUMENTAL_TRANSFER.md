> Protocolo obrigatório: consulte [AGENTS.md](../AGENTS.md) antes de modificar este documento.

# 14C — Transferência de referência vocal para playback instrumental

**Estado:** especificação pronta; sem transferência acústica real validada.

Pipeline: (1) identificar playback por hash exato e fingerprint de arranjo, sem confundir fingerprint aproximado com identidade; (2) extrair eventos independentes da letra (onsets, mudanças harmônicas/timbrais e seções); (3) associar passagens vocais ao playback preservando ocorrências repetidas, intro/outro, cortes e transposições; (4) estimar mapa temporal monotônico apenas com âncoras acústicas independentes; (5) calcular offset, drift, cobertura, incerteza e erro contra referência humana; (6) abster em passagens ambíguas, baixa cobertura, arranjo incompatível, âncoras cruzadas ou extrapolação.

Evidência: par vocal/playback licenciado, hashes, versões, alinhamento humano adjudicado e holdout; métricas por seção/ocorrência: acerto de associação, cobertura, falso match, erro mediano/P95/máximo e drift. Testar playback real, seek/restart e projeção controlada com aceite humano.

O mapa 04.5 é contrato matemático condicionado a âncoras; não extrai eventos nem cria âncoras. Chroma/DTW sozinho não prova identidade nem transferência. Não copiar timestamps WordCue diretamente. Resultado: bloqueado por 14A, adapter acústico e corpus autorizado.


## 10/12/2026 — 14C.1 implementação do mapeador (parcial)
- Implementado `VocalToInstrumentalAnchorMapper` em `src/Lyravoxen.Desktop/Services/VocalToInstrumentalAnchorMapper.cs`.
- Entrada exige pelo menos três pares de eventos acústicos independentemente extraídos, identificadores únicos, fingerprint SHA-256, similaridade e margem de desambiguação mínimas.
- Exige monotonicidade temporal e escala local limitada; mapeia cues por interpolação linear por trechos; bloqueia extrapolação fora do intervalo de âncoras.
- Preserva texto, seção, ocorrência e camada. A saída é sempre `MappedForReview`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`.
- Testes OfflineTests cobrem mapeamento, âncoras cruzadas, baixa margem e extrapolação proibida. Esses testes validam o algoritmo com âncoras sintéticas; não provam extração acústica nem transferência real.
- Pendente: extrator e matcher de eventos diretamente de áudio autorizado, avaliação contra anotações independentes e holdout.


## Auditoria de integridade 14C.2 — achado para correção
- Revisão do contrato encontrou um risco concreto: a assinatura ECDSA cobre o hash do artefato de cada âncora, mas o mapper recebe separadamente IDs dos eventos, tempos e scores e não recebe/recalcula o conteúdo canônico do artefato. Portanto, um par de âncoras poderia ser alterado mantendo o mesmo hash assinado, sem que o mapper detecte que os campos consumidos divergem do artefato.
- Próximo lote de código: vincular criptograficamente os campos efetivamente consumidos (source/target event IDs, source/target timestamps, fingerprint e, se usados na elegibilidade, similarity/margin) à evidência assinada; comparar os valores recebidos com os valores assinados antes de mapear. Manter compatibilidade apenas via overload legado que abstenha; não confiar em campos autodeclarados nem no booleano IndependentlyExtracted.
- Testes negativos obrigatórios: alterar isoladamente ID, timestamp vocal, timestamp playback, fingerprint e scores mantendo a evidência original; todos devem resultar BLOCKED. Teste positivo com evidência assinada íntegra deve permanecer MappedForReview.
- Ainda não implementado nem validado por CI nesta auditoria. Não declarar 14C fechado; sem áudio real continua bloqueado.


## 11/12/2026 — 14C.3 produtor de candidatos acústicos (implementado; CI pendente)
- Adicionado `AcousticAnchorCandidateProducer` em `src/Lyravoxen.Desktop/Services/AcousticAnchorCandidateProducer.cs`, com entrada de arquivos vocal/playback, SHA-256 antes/depois da extração, rejeição de mutação, uso do extrator temporal e alinhador por subsequência já existentes.
- O núcleo determinístico produz dois eventos por seção alinhada, IDs distintos por origem/destino, timestamps, similaridade, margem, fingerprint SHA-256 de features e hash canônico do conjunto de candidatos. O resultado permanece `NeedsReview=true`.
- A suíte OfflineTests passou a compilar o serviço e contém contratos para quatro eventos em duas seções, identidade determinística, hash vinculado à sessão, hash de áudio malformado e abstenção em cromagrama silencioso.
- Commits de implementação/testes na Principal: `ee2639c`, `5d18ed2`, `8393883`, `7deccad`, `458f80b`, `52ad257`. CI #3600 / run 48692971840 disparada para o commit `52ad257`; estava PENDING na última consulta.
- Limite: o produtor não assina evidência e não deve ser tratado como trust provider. O artefato deve ser validado por signer/host externo confiável antes de qualquer ponte 14C.4. Nenhum WordCue, autoapply, player ou projeção é tocado. Não há validação com gravação real autorizada; score acústico permanece 92/100.


## CI #3595 — diagnóstico e correção pendente após build
- CI #3595 / run 48692907264 / SHA `ee2639c8409081d29e21389c4a41bb7b382dd7eb`: cloud-worker-tests, Playwright, sync Windows e sync Ubuntu SUCCESS; build Windows FAILED; FlaUI SKIPPED. Offline tests transacionais e Qwen3 chat inference concluíram SUCCESS antes do build.
- Causa raiz no build: `AcousticAnchorCandidateProducer.cs` sem `using System.IO;` (File, IOException, InvalidDataException, FileStream, FileMode, FileAccess, FileShare, FileOptions não resolvidos) e serialização de fingerprint com propriedades anônimas duplicadas (CS0833).
- Correção parcial já presente no SHA mais recente `52ad257`: agrupa features em objetos `source` e `target`, e corrige cálculo de hash de arquivo para não aplicar SHA-256 duas vezes. A importação explícita `System.IO` ainda precisa ser adicionada.
- CI #3600 / run 48692971840 / SHA `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62` está IN_PROGRESS com sync Ubuntu/Windows, Playwright e cloud-worker-tests executando. Aguardar terminal; não enviar push de código durante esta execução.
- Próximo pacote corretivo consolidado: import explícito `System.IO`; injeção de extractor temporal no serviço para evitar dependência NAudio/Desktop no projeto de testes; links explícitos de `ChromaSubsequenceAligner.cs`, `PlaybackReferenceMapper.cs` e `PlaybackReferenceAlignmentService.cs` no OfflineTests; payload JSON canônico exposto; `FeatureFingerprintSha256` separado e `FingerprintSha256` igual ao hash do artefato conforme contrato do mapper. Testar hash real e mutação durante extração.


## CI #3600 — falha localizada na suíte OfflineTests
- CI #3600 / run 48692971840 / SHA `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62`: sync Ubuntu SUCCESS; cloud-worker-tests FAILED na etapa `Test offline media service`; sync Windows e Playwright ainda estavam em execução na última leitura. Build/FlaUI ainda aguardam dependências do workflow.
- Log do cloud-worker-tests confirmou somente dependências de compilação ausentes no projeto OfflineTests: `PlaybackReferenceSegmentDiagnostic`, `VocalReferenceSegment` e `TemporalChromaFrame` não encontrados, pois os arquivos `PlaybackReferenceAlignmentService.cs`, `ChromaSubsequenceAligner.cs` e `PlaybackReferenceMapper.cs` não estão ligados no csproj.
- Causa raiz confirmada, não inferida: incluir os três arquivos de serviço/contratos explicitamente no OfflineTests csproj. Também aplicar a correção preparada de injetar o extractor temporal para evitar referência Desktop/NAudio não disponível nessa suíte; adicionar `using System.IO;` explícito no serviço.
- Aguardando conclusão terminal do #3600 para consolidar a correção num único push. Preservar os resultados já SUCCESS; não cancelar nem empilhar código.


## 11/12/2026 — correção consolidada 14C.3 enviada; validação em andamento
- CI #3600 / run 48692971840 / SHA `52ad257`: COMPLETED / FAILURE. Sync Ubuntu, sync Windows e Playwright SUCCESS; cloud-worker-tests falhou somente por referências de tipos não ligadas no csproj OfflineTests (`TemporalChromaFrame`, `VocalReferenceSegment`, `PlaybackReferenceSegmentDiagnostic`). Build/FlaUI foram skipped por dependência do cloud gate.
- Correção consolidada iniciada com commits `0230fc2`, `5fd630d`, `8cd5f92`: serviço agora injeta o extrator temporal, inclui `System.IO`, disponibiliza JSON canônico exato, separa `FeatureFingerprintSha256` e faz `FingerprintSha256` corresponder ao hash do artefato; OfflineTests liga explicitamente ChromaSubsequenceAligner, PlaybackReferenceMapper e PlaybackReferenceAlignmentService; testes cobrem hashes reais dos arquivos e mutação durante extração.
- CI #3601 / run 48693647708 / SHA `0230fc24d31294c993c191bdc03bb16f41a12519`: IN_PROGRESS; primeira etapa de serviço e jobs de sync/cloud estão executando. CI #3602 foi CANCELLED por concorrência; CI #3603 / run 48693658880 / SHA `8cd5f92ad8295c108121e44ffaec2f8b7fd60555` está PENDING e contém o conjunto final serviço + csproj + testes. Não enviar outro push de código até #3601/#3603 terminais.
- Não marcar 14C.3 como concluído até #3603 verde e revisão dos testes; depois prosseguir 14C.4.


## CI #3601 — validação intermediária do serviço isolado
- CI #3601 / run 48693647708 / SHA `0230fc24d31294c993c191bdc03bb16f41a12519`: sync Ubuntu SUCCESS; cloud-worker-tests FAILED porque esta execução foi disparada pelo commit intermediário do serviço antes do commit do csproj; log confirma os mesmos tipos ainda não ligados (`TemporalChromaFrame`, `VocalReferenceSegment`, `PlaybackReferenceSegmentDiagnostic`). Sync Windows e Playwright ainda estavam em andamento na última consulta.
- A correção do csproj está no commit subsequente `5fd630d`; a validação completa com csproj + testes está no #3603 / run 48693658880, pendente. Não tratar #3601 como teste do pacote completo e não enviar novos pushes de código.


## CI #3603 — testes de contrato 14C.3 aprovados; build em andamento
- CI #3603 / run 48693658880 / SHA `8cd5f92ad8295c108121e44ffaec2f8b7fd60555`: cloud-worker-tests SUCCESS; sync engine Ubuntu SUCCESS; sync engine Windows SUCCESS; Playwright SUCCESS. Job build iniciou; FlaUI ainda depende do build.
- Log cloud confirmou explicitamente PASS para: quatro eventos monotônicos review-only; fingerprint e hash canônico; determinismo; sessão vinculada ao hash; SHA-256 exato dos arquivos vocal/playback; bloqueio por mutação durante extração; rejeição de hash inválido; abstenção em cromagrama silencioso.
- 14C.3 ainda não é terminal até build Windows, publicação/verificação de artefatos e FlaUI SUCCESS. Não enviar novo código enquanto build/FlaUI estiverem ativos.


### Preparação técnica 14C.4 — ponte de evidência assinada
- A ponte consumirá `AcousticAnchorCandidateProductionResult` e uma coleção de `AcousticAnchorPairEvidence` assinada por host externo. Antes do mapper, recalcular SHA-256 de `EvidenceArtifactJson` em UTF-8 e exigir igualdade exata com `EvidenceArtifactSha256`.
- Exigir correspondência 1:1, sem duplicatas, entre cada candidato e a evidência assinada: SessionId, ProducerId/Version, MethodId, hashes vocal/playback, SourceEventId, TargetEventId, timestamps, similarity, margin e fingerprint. Para compatibilidade com o contrato 14C.2, `FingerprintSha256` e `EvidenceArtifactSha256` devem ser iguais ao hash do artefato; `FeatureFingerprintSha256` permanece no conteúdo canônico como fingerprint de sinal.
- A ponte não assina e não possui chave privada. Só aceita evidências assinadas pelo signer externo e verificadas por `IAcousticAnchorPairEvidenceTrustProvider`; chamar o mapper existente sem bypass. Resultado permitido: `MappedForReview`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`.
- Casos negativos: artefato alterado, JSON/hash divergente, evidência faltante/excedente, replay de sessão, arquivo vocal/playback trocado, IDs/tempos/scores adulterados, fingerprint divergente, assinatura inválida/expirada/chave desconhecida/revogada e provider ausente/exception. Qualquer falha resulta BLOCKED sem WordCue aplicado.



## 11/12/2026 — retomada #3603 e fila de aceleração

- #3603 / run 48693658880 / SHA \`8cd5f92ad8295c108121e44ffaec2f8b7fd60555\`: 6/6 jobs SUCCESS; artefatos Principal Windows x64 16478497396, portable 16478342769 e installer 16477363925 conferidos.
- 14C.3 validado em CI para contratos sintéticos, hash dos arquivos e mutation guard. Não é validação acústica real.
- Próximo lote: 14C.4, ponte do artefato canônico integral para mapper, com SHA-256 UTF-8, identidade de sessão/produtor/método/áudios, IDs únicos, cobertura 1:1, campos de tempo/similarity/margin/fingerprint e bloqueio de adulteração. Trust provider externo continua obrigatório; sem assinatura/âncora legítima, bloquear.
- 14B.1: benchmark shadow PT-BR e adapters existentes. 14B.2: ainda não existe no plano anterior; definir aceite após relatório de 14B.1, sem trocar engine ativa.
- 14D.1.1: separar métricas host/worker, PID, CPU, working set e pico, com telemetria ausente explícita.
- 14E.1: completar regressões do manifesto local; três gravações, vocal/instrumental/letra, direitos/consentimento, hashes, duas anotações e adjudicação, splits por música. Não subir mídia protegida.
- 14A.2: manter deny-all sem chave pública/manifesto legítimo do fornecedor.
- 14F.1: gate E2E contratual após os demais gates; manter NeedsReview e fallback manual.
- A referência “14F.E” não está definida no plano. Não criar lote duplicado; 14E.1 é o lote de corpus.
- IA offline geral pertence a outro projeto e não é escopo desta branch.
- Proibições preservadas: main, merge, Equipe em paralelo, Android/APK/DeX, XAML/layout, player, scheduler, timeline ativa, projeção/Holyrics, sync manual e fallback.
- Score permanece 92/100 até corpus autorizado, holdout independente, trust anchor, hardware físico i5/Xeon e aceite playback/Holyrics.


## 14C.1 — Cobertura de âncoras por ocorrência (13/12/2026)

O contrato de ground truth deve espelhar o mapper: mínimo global de três âncoras e **mínimo de duas âncoras em cada par (SectionId, OccurrenceId)**. A validação de corpus rejeita 2+1 distribuído entre duas ocorrências, em vez de aceitar o manifesto e deixar o mapper bloqueá-lo mais tarde. A fixture válida contém quatro pares, duas âncoras em cada ocorrência. CI #3953 / run `49058331487` passou 6/6.


## 14C.2 — Fonte única dos limites de âncoras (13/12/2026)

O mapper é a fonte única dos limites `MinimumAnchorCount`, `MinimumAnchorsPerOccurrence` e `MaximumAnchorCount`. O contrato de ground truth reutiliza as mesmas constantes; assim, o intake não aprova combinações que o mapper recusará por contagem. CI #3954 / run `49059048607` passou 6/6.


## 15/12/2026 — Reprodutibilidade de evidência entre culturas
IDs de eventos candidatos usam formatação numérica invariante para tempos fracionários, evitando que configurações regionais pt-BR/en-US alterem o hash de um mesmo artefato. Regressão compara IDs, JSON e SHA-256 do mesmo fixture nas duas culturas. Não altera correspondência, limiares, cues, aprovação de trust nem artefatos históricos já assinados. Teste do novo SHA pendente no CI; não comprova canto humano.


## Candidato — formato PCM extensível
O produtor de âncoras verificava somente os 16 bits iniciais do GUID SubFormat. O candidato exige o GUID PCM completo (KSDATAFORMAT_SUBTYPE_PCM), extensão declarada de pelo menos 22 bytes contida no chunk e bits válidos não superiores ao contêiner. Seis fixtures verificam PCM válido, GUID impostor, float, extensão curta/longa e bits incompatíveis. Referência: https://learn.microsoft.com/en-us/windows/win32/api/mmreg/ns-mmreg-waveformatextensible e https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-rdpeai/84835e47-1f12-470f-aacb-80775c854b04. Teste estrutural, não validação acústica humana; CI pendente.

## Candidato — JSON canônico sem ambiguidade
Validador de artefato e avaliador diagnóstico rejeitam membros duplicados na raiz ou em objetos aninhados, mesmo com hash recalculado e último valor correto. Regressão no harness OfflineTests. Não confere trust, não cria cues e não substitui corpus humano. Candidato independente b06af065a24d936e58eedeca67fc5b1dc6dc80e7 incorporado por conteúdo exato, sem sobreposição com PCM; CI pendente.


## 14M.4 — Portagem seletiva do matcher legado
Limites de 512 frames de referência e 4096 de playback, limite de candidatos e cancelamento propagado; três regressões do PR #171. Revisão estática e testes locais relatados pelo agente; CI integrado pendente. Saída permanece diagnóstica/NeedsReview.


## 14M.5 — Orçamento antecipado do matcher legado
Portagem seletiva de 500269f8ecac2852bb51386a8fa3ba39d13c8de9. Conta apenas starts elegíveis, limita candidatos e operações antes de pontuar, reutiliza cromas normalizados. Três regressões; validação integrada pendente. Não implica ganho medido de latência, aceitação acústica ou alteração da timeline.


## Candidato 14M.6 — seleção linear revisada
Portagem seletiva do PR #171 bff13570b443c9bec4f2286399b3707be656cc7d. Após ordenar, o primeiro candidato é o melhor; o primeiro candidato com sobreposição temporal inferior a 74% com o melhor é exatamente o segundo pico do redutor guloso. A varredura de picos termina nesse ponto, sem buckets, preservando o critério temporal inclusive em durações irregulares. Testes do agente relatados como aprovados, incluindo comparação com oráculo guloso; CI integrado pendente. Não representa medição de latência real nem aceite acústico 6/9.

## 15/12/2026 — Cancelamento cooperativo e relógio do matcher direto
O matcher DTW direto verifica cancelamento antes do preflight, durante normalização dos frames e a cada 64 colunas da matriz. Timestamps negativos são recusados, como já ocorre no adaptador temporal. Regressões cobrem cancelamento disparado ao ler o segundo frame de cada sequência e timestamps negativos nos dois lados. Sem alteração de limiares ou autorização de cues; CI pendente.

## 15/12/2026 — Pré-voo de janela e seleção de dois picos DTW (candidato isolado)
Sem início não silencioso dentro da janela, o matcher retorna o mesmo motivo de abstenção sem alocar matrizes DP. Na seleção global, o primeiro pico e o primeiro candidato fora do raio do melhor bastam para reproduzir a margem gulosa, evitando materialização dos picos posteriores. A comparação algorítmica externa em JavaScript passou 12.000 casos sintéticos; não equivale à execução C#. Três regressões C# adicionadas; CI pendente. Sem alteração de limiares ou aceitação acústica.

## 15/12/2026 — poda exata de células inalcançáveis DTW
A busca ignora colunas anteriores ao primeiro início permitido e posteriores ao último início + limite de passos. O score local só é calculado após verificar predecessor alcançável. Não altera janela, orçamento de matriz, índices, pontuação ou confiança. Oráculo independente de recorrência em JS: 9537 casos sintéticos equivalentes de custos e caminhos; chamadas de score modeladas 2543207 → 917511. Não é benchmark de tempo nem teste do C#. Regressão com padding e índices absolutos adicionada; CI pendente.

## 15/12/2026 — Fonte complementar de evidência por notas (Basic Pitch)
Referência oficial: https://github.com/spotify/basic-pitch (Apache-2.0); formato CSV upstream em https://github.com/spotify/basic-pitch/blob/main/basic_pitch/inference.py. O novo BasicPitchNoteEvidenceAdapter lê eventos start/end/pitch/velocity e cauda opcional de pitch bends, projeta notas simultâneas em 12 classes com ponderação por duração e velocidade, preserva silêncio e relógio de origem, limita recursos e chama o matcher DTW diagnóstico existente. Sem dependência instalada, inferência real, alteração de UI, promoção de cue ou autorização de projeção. O modelo externo deve ser avaliado em áudio próprio/autorizado, com versões/licenças fixadas e latência/erros medidos. Sync Toolbox (https://github.com/groupmm/synctoolbox, MIT) é outra referência de pesquisa; verificar dependências e pesos antes de portar. Songscription é referência de capacidade, não dependência do produto. Regressões sintéticas de polifonia, transposição, repetição, entradas inválidas e cancelamento incorporadas; CI pendente.

## Checkpoint #4123 e alinhamento de notas por seções — 15/12/2026
- #4123 terminal SUCCESS 7/7; SHA 8774a7dbccfdec40dabbab2d1701ce7831ccf690; run 49568125790. Artefatos ativos: x64 16895411272, portátil 16895880893, instalador 16895950810, checkpoint 16895881254.
- BasicPitchNoteEvidenceAdapter ganhou AlignSections: referência completa até 24.000 quadros, playback até 4.096, seção individual até 512 via serviço existente; preserva tempos absolutos e identidades de ocorrência. Rejeita intervalos fora da duração e quantidade inválida de seções antes de parsing. Sem duplicar motor, sem alteração de limiares/trust/cues/projeção. Regressões sintéticas novas pendentes de CI; não é inferência neural nem benchmark acústico.
- Marco funcional 5/9. Próxima frente: inferência local Basic Pitch com versão/modelo fixados, direitos comprovados e benchmark por seção contra o produtor cromático existente. Corpus PT-BR autorizado, anotações independentes, adjudicação/holdout e testes físicos pendentes. Sem novo serviço pago, sem alteração de UI/Ajuda/Remoto ou main, Equipe, Android/APK/DeX.


## Checkpoint #4124 e diagnóstico por trecho — 15/12/2026
- #4124 terminal SUCCESS 7/7, SHA fa8c1b6199ea8195968d30d5015b7d0c83a9f578, run 49573622715. Artefatos ativos: x64 16897610861, portátil 16896687447, instalador 16897082344, checkpoint 16898040700.
- Portagem seletiva do candidato 3ad30101e2238a6318738f3a23102c52f6eec566: AlignExcerpt permite localizar trechos depois do limite de 512 frames da referência completa, sem reduzir busca do playback, remover silêncio ou alterar índices absolutos. Valida duração finita e mantém apenas frames completos do intervalo. Cinco regressões sintéticas, execução C# pendente CI.
- CodeRabbit acionado no PR #171, nenhuma revisão ainda observada; OpenCode 256a4c2 em auditoria, Mistral/Hoplite sem branch nova confirmada. Não repetir tarefa delegada de inferência nem reativar BenchmarkRunner pausado. Sem despesas adicionais, sem alteração de trust, cues, UI/Ajuda/Remoto ou áreas protegidas. Marco 5/9: corpus humano autorizado e inferência real pendentes.


## Candidato de precisão do relógio Basic Pitch durante #4125 — 15/12/2026
- Base cb4b05120d66f01ab7a7fcf2f6aba8bcb76e9e4a; #4125 run 49578801881 em execução na consulta. Branch isolada candidate/basic-pitch-clock-grid-4125; não integrar até confirmar CI/HEAD.
- Corrige arredondamento na quantidade de frames e índices de sobreposição usando limites multiplicados reais, preservando intervalos positivos, orçamento e cancelamento. Oráculo independente JS: 49.500 verificações (4.500 contagens, 45.000 intervalos), 97 divergências na contagem antiga, nenhuma divergência na variante corrigida. Não é execução C# nem benchmark acústico. Três regressões C# adicionadas.
- Sem alterar limiares, projeção, UI/Ajuda/Remoto, trust ou escopo protegido; sem dependências pagas. 5/9 mantido. Inferência neural e corpus autorizado pendentes.


## Candidato de comparação de mapas durante #4126 — 15/12/2026
- Base b6ede90e6f46c112eba867edf6dcb09840c5e92e, #4126 run 49583272094 em execução; candidato isolado candidate/basic-pitch-map-agreement-4126.
- CompareDiagnosticMaps reutiliza mapas do motor atual para quantificar divergência entre cromagrama FFT e evidência de notas: compara somente ocorrências com identidade igual e intervalo comum, não compara frames por índice, não extrapola ou cria cues. Registra cobertura parcial e diferença assinada/max em ms. Exige dois anchors por ocorrência; não certifica identidade do áudio, precisão ou aceitação. Cinco regressões sintéticas adicionadas, C# pendente.
- Sem reativar BenchmarkRunner, sem novo motor ou mudança de UI, Ajuda, Remoto, trust/projeção, limiares, main/Equipe/Android/APK/DeX. Sem serviço pago. Marco 5/9; corpus autorizado e inferência neural real pendentes.

