# Pré-registro de aceleração contínua — lotes 14C.3 a 14F.1

> Protocolo obrigatório: ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os comandos de retomada antes de executar cada lote. Este documento pré-registra a fila técnica; não declara lotes implementados nem aprovados.

**Branch de execução:** feature/ai-sync-original-left (Principal-first).  
**Branch Equipe:** somente portagem seletiva após fechamento e CI verde da Principal.  
**Estado de partida:** CI #3594 / run 48691681010 / SHA 1ebf89f829db546aabc6bcd795ca862be383a325, com os quatro grupos de testes iniciais concluídos com SUCCESS e job build ainda em execução na última consulta.  
**Score acústico:** permanece 92/100; nenhuma alteração por CI, fixtures ou documentação.

## Regra de aceleração

- Ao terminar cada CI: ler todos os jobs/logs/artefatos; corrigir a causa raiz se houver falha; se estiver verde, avançar para o próximo lote elegível sem aguardar nova ordem.
- Enquanto CI estiver ativa: preparar auditoria, desenho, revisão de APIs, testes e patches que não exijam push. Não empilhar commits de código na mesma branch durante validação ativa.
- Consolidar mudanças compatíveis em um único commit funcional por pacote. O workflow serializa por branch com cancel-in-progress=false; o GitHub mantém apenas uma execução pendente por grupo. Não usar commits vazios nem documentação para fingir que há uma fila de execução autônoma.
- Documentação Markdown é ignorada pelo gatilho push do workflow. Portanto, pré-registro documental preserva a sequência para retomada, mas **não agenda nem executa código automaticamente**. GitHub Actions só executa o que o workflow já contém.
- A fila abaixo é uma ordem de trabalho pré-aprovada pelo pedido de continuidade do usuário, não autorização para ultrapassar gates científicos, licenças, credenciais ou hardware.
- A IA geral offline foi retirada do escopo por decisão explícita do usuário. Não criar novos modelos, runtimes ou recursos de IA geral offline. Isso não autoriza remover testes offline, validadores, execução local de arquivos de áudio ou mecanismos de sincronismo existentes sem necessidade demonstrada.

## Fila pré-registrada

### 14C.3 — produtor de eventos acústicos a partir de cromagrama
**Prioridade:** primeira implementação após CI #3594 terminal e verde.

- Auditar LocalAudioFingerprintService.ExtractTemporalChromaFrames, ChromaSubsequenceAligner, PlaybackReferenceAlignmentService e o contrato atual de evidência assinada.
- Projetar um produtor isolado que receba caminhos/identificadores de vocal e playback, compute SHA-256 dos dois arquivos antes/depois da extração, associe frames/eventos com timestamps e emita candidatos diagnósticos com método/versão, sessão, IDs únicos, fingerprint e métricas de similaridade/margem.
- Detectar alterações dos arquivos durante a análise; rejeitar silêncio, frames inválidos, cobertura insuficiente, sequência cruzada, duplicidade, baixa margem e incompatibilidade temporal.
- O artefato deve ser serializado deterministicamente e seu SHA-256 deve cobrir todos os campos que o mapper consome. A assinatura deve vir de um signer/host confiável externo ao produtor; nunca criar chave de fornecedor, chave de confiança implícita ou assinar com segredo embutido no cliente.
- Resultado inicial é somente candidato/diagnóstico. Não criar WordCue, não promover automaticamente e não projetar.

**Arquivos candidatos:** novo serviço dedicado em src/Lyravoxen.Desktop/Services/; testes em tests/Lyravoxen.OfflineTests/Program.cs e .csproj; documentação 14C.  
**Aceite CI:** testes determinísticos de hash estável, mutação do áudio, frames inválidos, silêncio, ordem, IDs, sessão e artefato canônico; build Windows e demais gates verdes.  
**Não prova:** alinhamento real, até haver gravações autorizadas e comparação humana.

### 14C.4 — ponte de evidência para o mapeador vocal→instrumental
- Conectar candidatos 14C.3 ao VocalToInstrumentalAnchorMapper sem bypass do IAcousticAnchorPairEvidenceTrustProvider.
- Garantir correspondência exata entre campos do anchor, payload assinado, hashes dos dois áudios e hash do artefato; qualquer divergência deve bloquear.
- Manter MappedForReview, RequiresHumanReview=true e CanApplyAutomatically=false.
- Adicionar regressões de replay, troca de sessão, troca de arquivo após extração, adulteração de timestamp/ID/fingerprint/similarity/margin, âncoras cruzadas, extrapolação e repetição de refrão.
- Não compor trust de produção sem chave pública/manifesto legítimos e aprovados.

**Arquivos candidatos:** mapper, provider de confiança, novo produtor 14C.3 e OfflineTests.  
**Aceite CI:** teste integrado ponta a ponta com signer de fixture apenas para contrato, todos os ataques negativos bloqueados e CI completa verde.  
**Não prova:** origem confiável de fornecedor nem transferência acústica real.

### 14B.1 — benchmark comparativo de engines cantadas PT-BR (shadow-only)
- Auditar adapters/parsers existentes para WhisperX, mVocalToolkit, Turbo-Lyrics e Qwen3-ASR; separar transcrição lexical, alinhamento forçado, confiança calibrada e timestamps acústicos.
- Criar harness comparativo versionado com entrada/saída normalizada, hashes, idioma, versão de engine/modelo, tempo, cobertura, WER/CER, abstenção e métricas temporais quando houver anotação humana.
- Priorizar engines/serviços online e opções com licença compatível; não introduzir novos modelos offline na IA geral. Não tratar ASR genérico de fala como relógio de canto.
- Executar primeiro contratos/fixtures; benchmark real somente com gravações PT-BR autorizadas, engine acessível e duas anotações independentes.
- Saída shadow/diagnóstico; não escolher vencedor automaticamente nem alterar a rota ativa.

**Arquivos candidatos:** adapters/parsers existentes, harness de benchmark, OfflineTests e documentação 14B.  
**Aceite CI:** contratos, parsing, timeout/cancelamento, erros de serviço, normalização PT-BR e relatório reproduzível.  
**Bloqueios externos:** gravações, credenciais/endpoints e direitos de uso.

### 14D.1.1 — precisão do harness de hardware/worker
- Revisar HardwareBenchmarkExecutionService: separar processo host de worker; adicionar captura por PID/worker e amostragem temporal de CPU/memória somente quando a API permitir.
- Distinguir explicitamente pico de vida do processo, pico durante inferência e snapshot; não renomear uma métrica para outra.
- Completar exportação JSON/CSV com capacidades de CPU disponíveis, consulta de memória e falhas/indisponibilidade de telemetria.
- Manter o harness independente do player e do scheduler.

**Aceite CI:** testes cross-platform de métricas, exportação e ausência de dados; build verde.  
**Bloqueio externo:** medições reais ainda exigem três execuções cold e três warm em cada dispositivo i5/Xeon. CI hospedada não é benchmark físico.

### 14E.1 — pacote de corpus autorizado, anotações e holdout
- Melhorar o validador/empacotador do manifesto para três gravações PT-BR distintas, vocal e playback relacionados, SHA-256, direitos/consentimento, versão/arranjo e proveniência.
- Criar contrato para duas anotações independentes, adjudicação e separação treino/calibração/holdout por música/arranjo, com prevenção de leakage.
- Incluir validações para caminhos seguros, arquivos ausentes/alterados, duplicatas, hashes repetidos, metadados incompletos e holdout contaminado.
- Não adicionar áudio/letra protegida ao GitHub; o pacote de dados deve permanecer local/privado e compartilhar apenas manifesto não sensível quando permitido.

**Aceite CI:** validação de manifestos e casos negativos com fixtures sintéticas claramente identificadas.  
**Bloqueio externo:** corpus real autorizado e anotadores humanos.

### 14A.2 — composição de confiança do host e prontidão de fornecedor
- Auditar o caminho de composição de SignedAlignmentEngineTrustProvider e SignedAcousticAnchorPairEvidenceTrustProvider.
- Implementar apenas a injeção explícita de trust anchors públicos fornecidos por canal confiável, rotação/revogação e diagnóstico de ausência; sem fallback permissivo.
- Sem chave pública e manifesto legítimos do fornecedor, o estado deve continuar BLOCKED/deny-all. Não gerar trust anchor próprio para se passar por fornecedor.
- Não habilitar atualização ou engine em produção com assinatura de fixture.

**Aceite CI:** testes de ausência, chave desconhecida, revogada, expirada, rotação e falha fechada.  
**Bloqueio externo:** chave/manifesto legítimos do fornecedor e evidência de licença.

### 14F.1 — gate integrado de pré-validação e projeção controlada
- Construir/fortalecer harness E2E que encadeie identidade de áudio, seleção de letra/referência, alinhamento vocal, transferência para instrumental, sessão/cancelamento, seek/restart e saída de diagnóstico.
- Garantir que somente evidência aprovada pelo gate possa chegar a qualquer consumidor; até o aceite real, manter NeedsReview e fallback manual.
- Incluir regressões de troca rápida de música, sessão obsoleta, arquivo alterado, falha de rede, serviço externo indisponível e resultado parcial.
- Não modificar player, scheduler, timeline ativa, projeção/Holyrics ou layouts sem lote específico e diff mínimo autorizado.

**Aceite CI:** E2E automatizado de contratos/fluxo sem mídia protegida e build/FlaUI verde.  
**Bloqueio externo:** 14A–14E com evidências reais, teste em palco e aceite humano.

## Dependências e sequência

1. Finalizar CI #3594; corrigir se falhar.
2. 14C.3 → 14C.4.
3. Em paralelo apenas na preparação sem push: 14B.1, 14D.1.1 e 14E.1.
4. 14A.2 pode avançar no fail-closed e composição host, mas não pode liberar engine sem trust anchor real.
5. 14F.1 somente após integração de contratos e gates; aceite final continua bloqueado até evidências reais.
6. Após fechar pacote Principal e CI verde, portar seletivamente para feature/ai-sync-equipe-right, sem copiar XAML/layout e com CI própria.

## Insumos externos indispensáveis para testes reais

- Três gravações PT-BR autorizadas com vocal e playback relacionado, hashes e direitos/consentimento.
- Duas anotações humanas independentes por faixa e adjudicação.
- Trust anchor/manifesto assinado real do fornecedor para qualquer engine que dependa de atestação de fornecedor.
- Acesso a engines/endpoints e credenciais quando necessário; não armazenar segredos no repositório.
- Acesso físico ao Intel i5 e Xeon para 14D; ambiente real de projeção/Holyrics para 14F.

**Critério de encerramento:** nenhuma etapa é marcada como sincronismo acústico real apenas por compilação, testes sintéticos, harness, benchmark de serviço sem corpus, ou documentação. O score permanece 92/100 até validação independente.


## Catálogo externo de testes incorporado à Principal

- O catálogo reutilizável de frameworks, farms de dispositivos, projetos de áudio/música e skills foi espelhado para esta branch em docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md (origem validada na branch Equipe). Usar Playwright e FlaUI nos gates existentes; pytest e ferramentas MIR/DTW como harnesses de avaliação quando apropriado. Appium/Maestro só entram se houver alvo mobile autorizado, e farms comerciais exigem aprovação de custo. Não instalar nem assumir serviço externo ativo apenas por estar catalogado.


## Registro de execução — 14C.3

- Estado: EM ANDAMENTO na branch feature/ai-sync-original-left.
- Pré-condição atendida: CI #3594 / run 48691681010 COMPLETED / SUCCESS nos seis jobs, incluindo FlaUI e build Windows com três artefatos verificados.
- Ação: produtor isolado de candidatos acústicos com hashes de origem/destino antes e depois da extração, eventos/âncoras diagnósticos determinísticos, artefato canônico e rejeição de mutação/ambiguidade/entrada inválida.
- Não produzir assinatura de confiança no cliente, não gerar WordCue e não autorizar aplicação/projeção. O trust provider existente permanece fail-closed.
- Proteções: não alterar XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual/fallback, Android/APK/DeX, main ou Equipe em paralelo.
- Critério de saída: testes específicos e CI Principal completos verdes; sincronismo real continua não validado sem corpus autorizado e anotação independente.


### Atualização operacional — 14C.3
- Serviço e testes adicionados na Principal: `AcousticAnchorCandidateProducer.cs`, inclusão explícita no `Lyravoxen.OfflineTests.csproj` e testes em `Program.cs`.
- Commits: `ee2639c` (serviço), `5d18ed2` (csproj), `8393883` (testes), `7deccad` (tratamento de erros), `458f80b` (limites temporais dos fixtures), `52ad257` (fingerprint/identidade do hash).
- CI #3600 / run 48692971840, commit `52ad257b4e9f6cd99edccf99e6ba4a55bd90ce62`: PENDING na última consulta. Não enviar novos commits de código até a execução ficar terminal.
- Revisão seguinte já identificou melhoria necessária antes de fechar 14C.3: expor o payload canônico serializado além do hash, para que o host signer externo possa assinar exatamente os bytes que o produtor gerou; limitar tamanho de sessão/quantidade de segmentos. Preparar sem push enquanto #3600 estiver ativa.


## Auditoria paralela durante CI #3595/#3600 (11/12/2026)
- 14B.1: os componentes encontrados são WhisperX local-only (ambiente HF offline e modelo local), Qwen3-ASR offline-only, mVocalToolkit via serviço loopback e TurboLyricsAlignmentParser (parser, não engine/endpoint). Não há adapter de engine de canto online pronto para benchmark real nesta auditoria. Manter o harness shadow-only; não inventar endpoint/credencial nem adicionar runtime offline à IA geral. Próximo passo é normalizar capacidades/saídas dos adapters existentes e registrar bloqueio para benchmark real até existir endpoint autorizado ou gravação anotada.
- 14D.1.1: HardwareBenchmarkExecutionService mede o processo host atual. WorkingSet/PeakWorkingSet pertencem ao host; PeakWorkingSet é pico de vida do processo, e ManagedMemory é snapshot GC. Não há PID/telemetria amostrada do worker. CSV ainda omite SSE/SSE2/AVX512F/F16C, GC MemoryLoad/HighMemoryLoadThreshold e PhysicalMemoryFailureReason, embora parte exista no perfil serializado JSON. A extensão deve separar explicitamente métricas host e worker e nunca renomear pico de vida como pico da inferência.
- 14E.1: AuthorizedSingingCorpusManifestValidator já valida PT-BR, mínimo de três músicas distintas, partições train/calibration/holdout, hashes de vocal/instrumental/letra/anotações, consentimento/direitos, duas anotações independentes + uma adjudicação, paths seguros, symlinks, duplicidade de paths/conteúdo e leakage de música entre splits. Não duplicar o validador; auditar extensão de duração/formato/identidade do arranjo e schema verificável de anotações. Corpus real permanece privado e ausente.
- CI de código: #3595 / run 48692907264 / SHA ee2639c está in_progress no build Windows, com cloud, Playwright e sync Windows/Ubuntu SUCCESS; teste offline transacional em andamento. #3596–#3599 foram canceladas pela concorrência de pushes sucessivos. #3600 / run 48692971840 / SHA 52ad257 está PENDING aguardando o grupo de concorrência; esta é a validação que contém o conjunto final de serviço + csproj + testes. Não enviar novos commits de código até #3595 e #3600 ficarem terminais.


### Revisão de dependências 14C.3 antes do resultado da CI
- A inspeção do `Lyravoxen.OfflineTests.csproj` mostrou que o projeto de testes ainda não inclui `TemporalChromaFrame`, `ChromaSubsequenceAligner`, `PlaybackReferenceMapper` e `PlaybackReferenceAlignmentService`; portanto, a compilação de testes do #3600 provavelmente exigirá inclusão explícita desses quatro arquivos.
- O novo serviço também chama diretamente `LocalAudioFingerprintService`, que depende de NAudio e modelos Desktop não ligados ao projeto OfflineTests. A correção preparada é injetar um delegate de extração temporal em `ProduceFromAudioFiles`, permitindo ao host Desktop passar `LocalAudioFingerprintService.ExtractTemporalChromaFrames` e aos testes fornecer frames controlados, sem adicionar dependência WPF/NAudio à suíte cross-platform.
- Não aplicar enquanto #3595/#3600 estiverem ativos. Após o resultado terminal, fazer a correção mínima, adicionar teste de hashes reais dos arquivos e detecção de mutação durante o delegate, atualizar docs e disparar uma única CI consolidada.

- Compatibilidade com o mapper: a revisão do contrato 14C.2 confirma que `AcousticAnchorPair.FingerprintSha256` deve ser igual ao `EvidenceArtifactSha256` assinado. O hash por frame hoje produzido deve ser nomeado separadamente como `FeatureFingerprintSha256`; o candidato final deve expor `FingerprintSha256 = EvidenceArtifactSha256`, sem circularidade no payload canônico. Expor também o JSON canônico exato (bytes UTF-8 usados no SHA-256) para assinatura externa. Ajustar após #3595/#3600 terminal.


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



## CI #3604 — falha localizada e correção preparada
- Commit \`d4177dd55374129cf0a28171edf14cbe7d226014\`, run 48698575844: cloud-worker-tests FAILURE por CS7036 em \`AcousticAnchorEvidenceArtifactValidator.ReadDouble\` (JsonElement.TryGetDouble exige parâmetro out). Sync Windows/Ubuntu e Playwright SUCCESS; build/FlaUI skipped pelo gate.
- Correção: capturar o valor diretamente em \`TryGetDouble(out value)\` e validar finitude. Nenhuma alteração de comportamento ou trust.

## 14F — recuperação da sessão incremental anterior
- A implementação 14F já existia na branch de trabalho \`feature/ai-sync-batch-13c-current-session-guard\`: estados Queued/ExtractingAudio/AligningVocal/MappingPlayback/Ready/Abstained/Cancelled/Failed, progresso por unidades concluídas, cancelamento, bloqueio de revisão/playback obsoletos e publicação apenas de blocos validados.
- Portar seletivamente para Principal o contrato e testes existentes, preservando compatibilidade legada e exigindo binding estrito de fontes vocal/playback, faixa, revisão da letra, geração de cancelamento e proveniência de sequência. Não ligar a projeção nem alterar player/scheduler.

## 14B.2 — reconciliação de paridade
- Histórico recuperado: F (testes/validação) aprovado em CI #3301; G (extrator chroma temporal) foi implementado no branch de trabalho no commit \`0b191ef90d1c5993d171f6919ad755927989c536\`; H (robustez tempo/ruído) no commit \`b64f35d0fcd6d7216aa265e77f2acf6c552c83fa\`, CI #3304 SUCCESS.
- A Principal atual já contém \`ChromaSubsequenceAligner\`, \`PlaybackReferenceAlignmentService\` e extração temporal em \`LocalAudioFingerprintService\`; não sobrescrever esses contratos pelo matcher antigo. Verificar cobertura equivalente e portar somente lacunas, sem duplicar extratores/matchers.



## 14B.2 — portagem de paridade Principal: matcher cromático DTW
- Histórico: 14B.2-F/G/H passou nos CI #3301–#3304 da branch de trabalho. A Principal já contém extração cromática temporal e matcher de janela fixa, mas ainda não tinha o alinhador DTW de tempo variável e os testes de stress H.
- Portagem aditiva: \`TempoWarpedChromaSubsequenceMatcher\`, isolado do \`ArrangementSubsequenceMatcher\` existente, com rotação tonal global, subsequência semiglobal, orçamento de custo, limite de frames, cancelamento e abstinência por baixa energia/ambiguidade.
- Adaptador \`MatchTemporal\` recebe \`TemporalChromaFrame\` da extração atual. Testes sintéticos cobrem variação temporal, intro/outro, transposição global, repetição ambígua, ruído leve, mudança tonal local, silêncio, NaN e cancelamento.
- Saída permanece candidate-only/shadow-only: não cria cues, não altera timeline e não autoriza projeção. Portagem ainda precisa da CI Principal.



## 14B.1 — resumo comparativo multi-engine
- Adicionado \`AnalyzeEngineSet\`: agrupa saídas por engine/versão e calcula resumo lado a lado por gravação, mantendo para cada engine os gates de duas anotações independentes, adjudicação única e execuções repetidas.
- Métricas agregadas: latência mediana/P95, WER, CER, cobertura lexical e drift observado; resultados por gravação e recusas permanecem visíveis. Não cria ranking de promoção nem autorização de uso automático.
- Teste compara WhisperX e mVocalToolkit com o mesmo conjunto sintético adjudicado. É verificação do harness, não corpus real nem benchmark de engine em gravações autorizadas.



## 14F.1 — sessão incremental integrada ao alinhamento vocal→playback
- Adicionado \`VocalPlaybackIncrementalSessionOrchestrator\`: recebe extrator de frames injetável, valida SourceBinding, revisão da letra, track, playback, geração de cancelamento e proveniência das sequências extraídas.
- Fluxo: Queued → ExtractingAudio → AligningVocal → MappingPlayback → Ready, com 4 unidades de trabalho monotônicas. Rejeita provenance divergente, revisão obsoleta, fontes não independentes, cancelamento e mapa sem anchors válidos.
- Usa \`PlaybackReferenceAlignmentService\` e \`PlaybackReferenceMapper\`; devolve mapa candidate-only e NeedsReview=true. Não cria cues, não modifica timeline, não executa player e não projeta.
- Testes com frames sintéticos validam mapa vocal→instrumental, progresso 100%, offset, revisão obsoleta, lyric revision divergente, provenance adulterada e cancelamento. A integração com a UI/worker real e gravações autorizadas permanece pendente.



## CI #3608 — resultado e correção mínima
- Run 48701674488 / commit 6f6d5be: cloud worker, sync Windows/Ubuntu e Playwright SUCCESS. Build Windows falhou somente porque \`VocalPlaybackIncrementalSessionOrchestrator.cs\` não importava \`System.IO\` para \`IOException\` e \`InvalidDataException\`; FlaUI foi skipped pelo gate.
- Correção mínima: adicionar \`using System.IO;\`. Nenhuma alteração no fluxo, contrato ou testes. Reexecutar CI integral.
- O contrato 14F.1 e seus testes passaram nos jobs Sync Windows/Ubuntu; o build de produto ainda não foi validado.


## CI #3609 — divergência Windows no teste 14F.1
- Sync Windows/Ubuntu, cloud worker e Playwright SUCCESS; build Windows falhou no teste final de publicação do mapa incremental 14F.1. O log identifica apenas a asserção agregada; a causa específica (estado/progresso/mapa/offset/segmentos) ainda não foi isolada.
- Próxima execução imprime diagnóstico de estado, progresso, motivo, comparabilidade, quantidade de anchors, offset e segmentos. Não relaxar gate nem aceitar resultado sem mapa validado.


## CI #3610 — correção do diagnóstico de 14F.1
- A falha do build foi no próprio código de diagnóstico: os nomes `Status` e `PlaybackEndSeconds` não existem em `PlaybackReferenceSegmentDiagnostic`. O contrato usa `IsComparable`, `PlaybackStartSeconds`, `Similarity`, `Margin` e `ReasonCode`.
- Corrigir somente os nomes de propriedades; o teste funcional final ainda não foi executado no build Windows. Próxima CI deve imprimir diagnóstico válido antes da asserção.



## CI #3611 — causa identificada no teste de 14F.1
- O build Windows executou o diagnóstico: sessão foi corretamente para Abstained em 3/4, motivo \`segment_alignment_abstained\`; o segmento verse foi recusado com \`subsequence_candidates_too_close\`. Isso é um fail-closed correto, não um defeito do gate.
- A fixture one-hot tinha vetores muito semelhantes em janelas deslocadas. A correção substitui o padrão periódico por vetores cromáticos determinísticos densos e independentes, preservando os limiares de similarity/margin. Não baixar threshold nem forçar mapa.
- Próxima CI deve confirmar mapa sintético inequívoco em Windows/Ubuntu e build; gravações reais continuam necessárias para qualidade acústica.


## Execução após checkpoint #3612 — lotes 14D.1.1
- #3613 (run 48705535972, SHA 7e152a7) reforça asserts de PID/CPU delta/working set/pico do worker. Sync Windows/Ubuntu, Cloud Worker e Playwright reportados SUCCESS; build Windows ativo na última consulta; FlaUI e artifacts dependem desse job.
- #3614 (run 48705602608, SHA 71a2186) reforça verificação das colunas CSV host/worker e está pendente em fila serializada atrás da #3613.
- Não declarar lote 14D.1.1 funcionalmente concluído: PID é fornecido pelo chamador, amostragem é pontual, pico é desde o início do processo e worker fixture não prova integração de WhisperX runtime. Próximo passo após CI: caller real deve fornecer PID; avaliar amostragem periódica e memória máxima por janela sem inferir dado não medido.


## 11/12/2026 — plano de conclusão enxuto (meta do usuário: 5–6 horas)
- Pedido do usuário: rejeita a estimativa anterior de 60–120 horas; define meta de 5–6 horas para concluir a entrega funcional. Reconhece trabalhos e testes anteriores; não reconstruir nem repetir fases já validadas. Registrar a meta como janela-alvo, não promessa infundada.
- Correção de rumo: a estimativa 60–120h foi retirada por superdimensionar gates externos como se fossem reconstrução do produto. Prioridade é integrar e fechar o caminho funcional mínimo usando componentes existentes.
- Evidência: CI #3613 / run 48705535972 / SHA 7e152a7 terminou SUCCESS 6/6, incluindo build Windows, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, três artefatos Principal e FlaUI. Artefatos: x64 16482218623, portable 16482528140, installer 16483922615.
- Falha isolada #3614: run 48705602608 / SHA 71a2186 falhou somente na assertion do CSV por string de aspas excessivamente escapada; worker PID/CPU/memória passou. Correção mínima aplicada no commit a728784 (uma linha de teste), CI #3615 / run 48706888085 em execução. Não alterar serviço/runtime para corrigir assertion de formatação.
- Tecnologia já disponível: WhisperX forced alignment, mVocalToolkit adapter/client/parser, Qwen3-ASR worker, Whisper.NET, FFmpeg, librosa/DTW/chroma, vocal separation e pipeline de avaliação; FlaUI, Playwright, OfflineTests e runners Windows/Ubuntu já estão no workflow. Não trocar engines nem refazer parsers/aligners existentes.
- Skills/agentes: memória anterior cita perfis locais audio-sync-evaluation, device-farm-testing, ci-failure-triage e tool-and-model-audit; não estão presentes como skills instaladas nesta sessão. O documento docs/ACCELERATED_TESTING_AI_SKILLS_ROADMAP.md não foi encontrado no branch atual. Não afirmar que agentes externos foram acionados; usar os papéis como checklists.
- VMs: windows-latest e ubuntu-24.04 do GitHub Actions já são runners virtualizados e cobrem build/testes automatizados. Não simulam fielmente Intel i5/Xeon, áudio de hardware ou saída Holyrics; teste físico só quando necessário para esses critérios.
- Plano comprimido 5–6h: (1) até 30 min: terminar #3615 e inspecionar artefatos; (2) 90 min: ligar orquestrador 14F.1 ao caller/worker existente e fornecer PID/proveniência reais, com diff mínimo; (3) 60 min: smoke integrado com WhisperX/mVocalToolkit e fontes de teste autorizadas já disponíveis; (4) 60 min: validar Principal e Equipe nos runners existentes e corrigir apenas falhas reproduzíveis; (5) 60–90 min: gerar/verificar quatro entregáveis Windows (Principal/Equipe instalável/portable), FlaUI/Playwright e documentar somente os testes manuais externos restantes.
- Regra de corte: não adicionar engine, modelo, framework de testes, pesquisa especulativa ou redesign; não repetir testes verdes. Dependência de trust anchor, corpus privado, hardware físico ou aceite Holyrics deve ser descrita como dependência externa específica, não convertida em horas de desenvolvimento.
- Escopo protegido: não alterar main, não fazer merge, preservar Principal/Equipe e layouts; sem Android/APK/DeX, player, scheduler, timeline/cues ativos, projeção/Holyrics, sincronismo manual ou fallback.
- Próximo passo: aguardar #3615. Se SUCCESS, voltar à integração real 14F.1, localizar caller WhisperX/Qwen3 e worker process handle, fazer o menor patch end-to-end. Se falhar, corrigir somente a causa do log.

## 11/12/2026 — atualização após #3613/#3614 e auditoria de reuso
- #3613 / run 48705535972 / SHA 7e152a7: COMPLETED/SUCCESS 6/6. Windows build, OfflineTests, Qwen3 offline inference, Rust/native AdBlock, verificação de assets, timeline, publicação dos três artefatos e FlaUI Principal passaram. Artefatos Principal x64 16482218623, portable 16482528140, installer 16483922615.
- #3614 / run 48705602608 / SHA 71a2186: FAILURE apenas no assert de CSV; log: worker PID/CPU delta/memória passou, falha na asserção de cabeçalhos CSV por aspas escapadas em excesso. Não é falha do serviço/worker.
- #3615 / run 48706888085 / SHA a728784: correção de uma linha no teste de aspas CSV. Sync Windows/Ubuntu, Cloud Worker e Playwright SUCCESS; build Windows ativo. OfflineTests passou; Qwen3 offline inference em execução na última consulta. Aguardar terminal e FlaUI.
- Auditoria de reuso encontrou amostragem de processo já implementada em tools/whisperx-aligner/run_validation_batch.py: psutil, processo raiz + descendentes, CPU amostrada, RSS máximo observado, sampling interval e sampling_error_count. Lotes históricos 61–63 e CI #2321/#2322/#2324 já validaram a base. Não duplicar amostrador C#; 14D.1.1 atual é contrato opcional e não deve consumir mais tempo depois do #3615.
- Auditoria 14F: LocalAudioFingerprintService.ExtractTemporalChromaFrames já extrai TemporalChromaFrame com timestamps reais; VocalPlaybackIncrementalSessionOrchestrator aceita extractor injetado, valida binding/proveniência e produz mapa candidate-only NeedsReview. MainWindow.AiStudioWorkspace já tem seleção de vocal stem, mVocalToolkit e Turbo-Lyrics; a lacuna objetiva é ligar playback source + segmentos de letra + extractor/orchestrator ao fluxo existente, sem novo motor, sem gerar cues nem projetar automaticamente.
- Histórico para não repetir: CI #2331/#2332 e #3346/#3347 foram aprovadas; #3605/#3606 também passaram com artefatos; #3613 agora passou. Essas entregas comprovam builds e contratos, mas o histórico também registra que playback/YouTube/Holyrics reais já divergiram em teste anterior e que corpus/aceite acústico real continuou pendente. Portanto, reutilizar tudo e não declarar qualidade acústica por build verde.
- Plano ativo: meta de 5–6 horas solicitada pelo usuário, com timebox e corte de escopo em docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md. Não repetir 14D; fechar #3615; concentrar o trabalho em integração runtime mínima 14F.1; validar ambos os layouts e pacotes; dependências físicas externas devem ser isoladas como NOT VALIDATED.
- Automação Lyravoxen — avanço noturno foi atualizada com o plano comprimido, Principal-first, reuso de ferramentas existentes, não duplicação do sampler e sequência de CI. Mantida programação já configurada; não prometer execução contínua entre disparos.

## 11/12/2026 — retomada após Windows build #3747 / execução U3d
- Entrada confirmada: commit `dbeaaa8d8363b5943e9886b2407a997b2923dc1e`, branch `feature/ai-sync-original-left`, run `48864676392`, Windows build #3747 COMPLETED/SUCCESS.
- Jobs verificados 6/6: Sync engine Ubuntu, Sync engine Windows, Remote Control/public form Playwright, cloud-worker-tests, build Windows e Desktop UI smoke test FlaUI Principal. Três artefatos não expirados publicados: Windows x64 ID `16563558703` (88,334,028 bytes), portable ID `16564357444` (88,327,362 bytes), installer ID `16564877166` (62,769,817 bytes), expiração 11/03/2027.
- U3d foi concluído no commit de entrada: testes para arquitetura incompatível, processadores insuficientes, RAM total/disponível insuficiente, volume não pronto, feature CPU desconhecida, RAM recomendada advisory e não inferência de RAM a partir do tamanho do modelo. Reutiliza o avaliador existente em `TechnologyEngineRegistry.cs`; não duplicar coletor nem repetir U3d.
- Auditoria de continuidade: 14C.3 já está implementado; 14C.4 está preparado no plano, mas a ponte canônica integral para mapper ainda é a próxima pendência principal. O produtor existente gera `EvidenceArtifactJson` determinístico e SHA-256; o mapper exige pares com evidência e provider de confiança. O provider ECDSA verifica assinatura/chave/validade, mas chave pública/manifesto legítimos de fornecedor não estão disponíveis; o estado de produção permanece deny-all/NeedsReview.
- 14D.1.1 já contém campos opcionais PID/CPU/working set para worker e exportação CSV/JSON; a CI #3747 valida build/contratos, não amostragem temporal real do worker em WhisperX nem benchmark físico i5/Xeon. Reutilizar HardwareBenchmarkExecutionService e sampler psutil Lotes 61–63; não criar coletor duplicado.
- 14E.1 já possui AuthorizedSingingCorpusManifestValidator com hashes, direitos/consentimento, três músicas, splits sem leakage, duas anotações e uma adjudicação. Corpus autorizado real continua ausente; não adicionar mídia protegida ao GitHub.
- 14B.1 tem resumo comparativo/harness shadow-only; adapters atuais não fornecem engine online de canto com endpoint/credenciais validados. Não inventar acesso nem trocar engine ativa.
- Regra vigente confirmada em AGENTS.md: Principal única durante desenvolvimento; Equipe congelada até cópia final com mudança somente da navegação lateral. Proibido main/merge/Android/APK/DeX/layout/player/scheduler/timeline/projeção/sync manual/fallback.
- O usuário retirou execução/instalação de IA geral offline por custo; manter funcionalidades locais específicas do alinhamento e verificações já existentes, sem baixar novos modelos nem reintroduzir IA geral offline.
- Score acústico permanece 92/100. Build, testes sintéticos e harness não elevam score nem comprovam alinhamento cantado PT-BR real.
- Próxima fila técnica segura: 14C.4 — conectar o artefato canônico integral a evidências assinadas por host externo e ao mapper, com verificações 1:1 e ataques negativos, mantendo provider real obrigatório e CanApplyAutomatically=false; em seguida rever pendências não bloqueadas de 14B.1/14D.1.1/14E.1 e 14A.2 fail-closed, sem promover confiança sem âncora legítima.

## CI #3748 — falha localizada no fixture 14C.4 e correção mínima
- Run `48866700724`, commit `aef3e23de1fa379fb94149046df4325203d1763d`, Windows build #3748: Sync engine Windows e Ubuntu falharam ao compilar `AcousticAnchorEvidenceContractTests.cs`; logs mostram CS0128 (nome local `alteredArtifact` duplicado) e CS1061 (`Status` acessado sobre string). A falha não alcançou execução das novas asserções.
- Correção mínima enviada: renomear somente o relatório do último caso para `alteredArtifactReport`; sem alteração no produto, mapper, provider, thresholds ou pipeline.
- Commit corretivo: `64fad71f9d4a1aec458bd3d8cc928682a652eec6`. Próxima CI automática é a validação desta correção. Não empilhar código enquanto estiver ativa.


## 11/12/2026 — estado de término e fila restante após #3749
- Pedido do usuário: retirar Railway/OpenHands deste projeto por indisponibilidade/limite de uso; manter o recurso para outro projeto, sem novas tarefas, automações ou delegações Railway relacionadas ao Lyravoxen. Execução atual usa GitHub Actions e integração GitHub desta sessão; nenhuma sessão OpenHands foi iniciada. O serviço Railway existente não está conectado ao repositório Lyravoxen e não tem autorização de escrita; não alterar nem remover serviço/automação porque o usuário o preserva para outro projeto.
- #3749 / run `48866928760` / SHA `64fad71f9d4a1aec458bd3d8cc928682a652eec6`: COMPLETED/SUCCESS 6/6. Jobs: cloud-worker-tests; sync engine Windows; sync engine Ubuntu; Remote Control/Public Form Playwright; Windows build; Desktop UI smoke test Principal/FlaUI. A execução #3748 falhou somente por nomes/asserção duplicados no teste; #3749 comprova a correção e as novas regressões executadas.
- Artefatos Principal verificados, não expirados até 11/03/2027: x64 ID `16566835863` (88,334,037 bytes), portable ID `16564874782` (88,327,240 bytes), installer ID `16565443872` (62,772,656 bytes).
- 14C.4: seis novos casos negativos foram compilados/executados em Windows e Ubuntu e #3749 completa o pipeline. Serviço de produção, trust provider, assinatura, thresholds e UI não foram alterados; a ponte canônica e testes existentes já estavam no código. Resultado mantém provider externo obrigatório, NeedsReview e CanApplyAutomatically=false. Não existe trust anchor/manifesto de fornecedor real configurado; portanto não há trust de produção nem alinhamento acústico validado.
- Auditoria do Assistente IA confirmou que existe um fluxo WPF manual de diagnóstico: escolhe vocal stem, executa Turbo-Lyrics CTC sombra, escolhe instrumental, calcula SHA-256 antes/depois, extrai cromagramas, calcula proveniência e chama VocalPlaybackIncrementalSessionOrchestrator, produzindo mapa candidate-only/NeedsReview. Isto é útil como caminho de revisão, mas não é alinhamento de canto calibrado e validado nem passa pelo signer externo de evidência para transferência confiável; nenhuma cue/timeline/projeção é aplicada.
- Estado por frente e estimativa em unidades discretas (estimativa de planejamento, não contagem oficial de issues):
  - 14C.3 e 14C.4: código/contratos/tests presentes; 14C.4 CI #3749 verde. 0 novos lotes de implementação identificados nesta faixa, fora validação real externa.
  - 14B: matcher chroma/DTW e comparação shadow já presentes; falta endpoint/motor online de canto elegível, licença/credencial e benchmark real. 1 sublote condicional de adapter/integração online + 1 sublote de avaliação/holdout, caso o fornecedor/acesso exista; sem esse insumo, manter BLOCKED sem código especulativo.
  - 14D: contrato de métricas host/worker e sampler psutil já presentes (Lotes 61–63). Não duplicar; falta executar 3 cold + 3 warm no Intel i5 e no Xeon, usando manifestos e áudio autorizado: 2 campanhas por dispositivo (4 campanhas) ou 1 lote externo com 4 perfis de resultado, conforme acesso real.
  - 14E: validador/contrato de manifesto já presente; falta obter 3 gravações PT-BR autorizadas com vocal/instrumental relacionado, hashes, direitos, duas anotações independentes e adjudicação, mantendo holdout por música. Preparação pode ser 1 sublote; ingestão/validação do corpus + avaliação independente é 1 sublote assim que os dados existirem. Sem corpus: BLOCKED.
  - 14A: integridade local e provider ECDSA de verificação existem; falta trust anchor público, manifesto/assinatura do fornecedor, licença e processo de rotação/revogação legítimos. Estimar 1 sublote para configuração/rotação fail-closed após receber o trust pack; atualmente BLOCKED por insumo externo, não por falta de escrever mais código.
  - 14F: matcher por segmentos e orquestrador incremental existem; UI manual de comparação já chama orquestrador com hashes/proveniência e permanece review-only. Falta fechar integração com evidência externa/autoridade (1 sublote de integração depois de 14A/14B/14E) e 1 sublote de E2E em gravações autorizadas + playback/Holyrics e aceite humano. Não ligar projeção automaticamente.
  - Encerramento Principal/Equipe: 1 lote de revisão final/diff + espelho/cópia Principal para Equipe alterando exclusivamente lateral + 1 compilação de entrega Equipe; Principal x64/portable/installer já existem a cada CI verde.
- Estimativa central de trabalho restante sem dependências externas: 3 lotes/sub-lotes internos prováveis (integração final 14F, regressões/relatório final, cópia e build Equipe); 2–4 slots GitHub Actions adicionais, dependendo de agrupar integração/teste/entrega e de eventuais correções. A contagem não inclui a disponibilidade de recursos externos nem as campanhas físicas/corpus.
- Para encerramento funcional real com insumos externos: estimativa de planejamento de mais 6–9 sublotes condicionais (14A trust pack, 14B adapter/benchmark, 14D quatro campanhas em hardware físico ou uma campanha agrupada com dois devices, 14E corpus/adjudicação, 14F E2E/Holyrics); 4–7 slots CI adicionais para os patches/tests de contrato e integração, mais resultados humanos/físicos fora de CI. A contagem é condicional e pode diminuir se fornecedor/corpus/benchmarks estiverem prontos, ou aumentar se surgirem falhas.
- Definição de “entrega técnica”: Principal build/CI verde + fluxo assistente revisão-only + artefatos Windows + revisão/cópia da Equipe com navegação lateral invertida e build. Definição de “sincronismo validado”: além disso, evidência de fornecedor, corpus real PT-BR, holdout adjudicado, i5/Xeon, métricas WER/CER/P50/P95/máximo/drift, comparação vocal→instrumental e aceite playback/Holyrics. As duas datas de término não devem ser confundidas.
- Progresso acústico legado permanece 92/100; sem recalcular nem declarar score novo até validação real. Testes sintéticos/build não elevam esse score.
- Agents: catalog only Codex Cloud, Claude Code, GitHub Copilot, BrowserStack, Sauce Labs e Device Run não estão confirmados conectados nesta sessão. Não afirmar que estão em execução. Nenhum serviço pago será ativado sem autorização/custo aprovado. Railway/OpenHands fica fora desta frente por pedido do usuário.
- Não alterar main, não mergear, manter Equipe congelada até o lote final, sem Android/APK/DeX, XAML/layout, player, scheduler, timeline ativa, projeção, sync manual ou fallback.
- Próxima ação técnica segura: 14F integração/revisão final candidate-only sem promover trust, somente se existir uma mudança real necessária; caso contrário consolidar checklist de entrega e preparar cópia final Equipe. Não criar lote novo só para aumentar número de commits ou slots.


## 11/12/2026 — 14F.3 enviado: regressões de guarda da sessão incremental
- O usuário autorizou avançar lotes em sequência sem pedir confirmação a cada etapa. Railway/OpenHands continua explicitamente excluído do Lyravoxen; não iniciar tarefas nele. Não afirmar que agentes alternativos estão ativos sem conectores/sessões confirmados.
- Novo arquivo `tests/PlaybackReferenceMapper.Tests/IncrementalVocalPlaybackGuardRegressionTests.cs` adicionado no commit `6e9db8524ff3ed1f215de2a969c2c4eb0dacfa6d`; suite registrada no entrypoint `Program.cs` no commit `f15c45cb727d25604b935d01efc05da868c84a58`.
- Casos adicionados 14F.3: rejeição de playbackId incorreto; track identity incorreta; cancelamento antes da extração sem publicar mapa; proveniência do playback divergente depois de alteração de frames; revisão de letra divergente; vocal source divergente. Todos exigem ausência de mapa publicável e motivo/state esperado. Estes são testes de regressão sintéticos do contrato, não prova de sincronismo musical real.
- CI do novo SHA ainda não apareceu na última consulta imediatamente após os commits; deve ser aguardada/inspecionada antes de declarar validado. O workflow é acionado por alterações em código/testes, mas ignora Markdown.
- Próximo sublote: auditar a integração dos testes 14F.3 na suíte completa e, se CI passar, avançar para validação adicional do builder/segmentação (ordem, duplicidade, identidade e fronteiras) sem promover saída a cue/projeção. Em seguida documentar o resultado e avançar outro lote.


## 11/12/2026 — 14F.4 enviado: regressões de fronteira/identidade dos segmentos
- Novo teste `tests/PlaybackReferenceMapper.Tests/VocalReferenceSegmentBoundaryRegressionTests.cs` no commit `a8228097aae7a1292eb38916481d518500596339`, registrado em `Program.cs` no commit `a6d5936ea6a15d65a2cc7948b5885d95560d3073`.
- Casos 14F.4: normalização determinística de spans fora de ordem; rejeição de reentrada da mesma estrofe após ocorrência posterior; aceitação de fronteiras adjacentes; rejeição de identidade de seção negativa; rejeição de fronteiras temporais não finitas. Mantém o builder sem alteração de timeline/projeção.
- 14F.3 (commits `6e9db852` e `f15c45cb`) e 14F.4 agora estão enfileirados no workflow Windows. #3750 e #3751 foram observados em andamento/pendente; não declarar nenhum deles verde até o resultado final. O commit #3752 deve ser inspecionado após a conclusão da fila.
- Próxima sequência: aguardar os gates, corrigir exclusivamente falhas reproduzíveis, depois avançar para revisão final de integração e preparação da cópia Equipe. Nenhum dado sintético será contado como sincronismo real.


## 11/12/2026 — CI terminal 14F.3/14F.4 e pré-registro 14F.5
- Pedido do usuário: acelerar os lotes ao máximo nesta sessão, sem reiniciar o projeto, sem pedir autorização repetida e sem comprometer os gates de qualidade.
- Verificação terminal do workflow #3753 / run `48868906981` / SHA `a6d5936ea6a15d65a2cc7948b5885d95560d3073`: **SUCCESS 6/6**. Playwright, Cloud Worker, Sync Windows, Sync Ubuntu, build Windows e Desktop UI smoke Principal/FlaUI concluídos com sucesso. O job FlaUI terminou SUCCESS; steps 1–11 concluídos.
- A mesma rodada validou a suite 14F.3 registrada em `f15c45cb727d25604b935d01ef05da868c84a58` e 14F.4 registrada em `a6d5936ea6a15d65a2cc7948b5885d95560d3073`. Run anterior #3750 / `48868782577` também terminou SUCCESS 6/6, mas o gate integrado de ambos é #3753.
- 14F.3: seis regressões de vínculo/proveniência/cancelamento da sessão incremental; 14F.4: cinco regressões de normalização/identidade/fronteiras de segmentos. São provas contratuais sintéticas; não elevam score acústico nem comprovam alinhamento de canto real.
- Pré-registro do próximo sublote 14F.5: adicionar testes de contrato para `PlaybackReferenceMapper` cobrindo interpolação dentro do intervalo, inclusão dos limites, recusa de extrapolação, rejeição de mapa inválido/não monotônico e preservação do estado `NeedsReview`/candidate-only. Reutilizar o mapper existente; não alterar algoritmo de produção, timeline, cues, projeção, player, scheduler, layout ou trust provider. Confirmar comportamento atual antes de codificar; se o código já cumprir integralmente os casos, registrar auditoria sem patch artificial.
- Próxima ação: após este pré-registro, implementar somente a suíte isolada 14F.5 se houver lacuna verificável; executar CI Principal e registrar SHA/resultado. Equipe permanece congelada até cópia final; sem main/merge/Android/APK/DeX.


## 11/12/2026 — 14F.5 implementado; validação CI pendente
- Após o pré-registro e confirmação de que faltavam testes explícitos de fronteira, foi adicionada a suíte `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapperBoundaryContractRegressionTests.cs` no commit `be34d95a5326863885ac6ccd1f89cd4106f3f083`.
- A suíte cobre: interpolação inclusiva no primeiro/último anchor; rejeição de mapa nulo/não comparável; timestamps não finitos; menos que quatro anchors; gaps acima do limite de continuidade; mantém `NeedsReview` e não altera o mapper de produção.
- Registro no entrypoint `tests/PlaybackReferenceMapper.Tests/Program.cs`: commit `098f03c664452d8a51b240d4722e153deabeca0f`.
- Workflow #3754 / run `48871611802` foi observado em execução no commit de criação do arquivo. Como o registro no entrypoint ocorreu no commit subsequente, não considerar a suíte 14F.5 validada até localizar e aguardar a CI correspondente ao SHA `098f03c664452d8a51b240d4722e153deabeca0f` (ou confirmar que o run incorpora esse SHA). Não fazer pushes concorrentes enquanto o workflow serializado estiver em andamento.
- Natureza da evidência: regressões determinísticas do contrato de interpolação; não são gravações reais, não validam canto/tempo acústico e não alteram score 92/100. Sem mudança em produção, UI, timeline, cues, projeção, player, scheduler, trust provider, layout, Equipe ou main.
- Próxima ação: aguardar CI do SHA com o registro incluído, corrigir apenas falhas reproduzíveis e depois executar auditoria final do fluxo candidate-only e checklist de cópia final Principal→Equipe.


## 11/12/2026 — resultado final 14F.3/14F.4 (#3753)
- Run #3753 `48868906981`, SHA `a6d5936ea6a15d65a2cc7948b5885d95560d3073`: **SUCCESS 6/6**; FlaUI Principal finalizado SUCCESS. O workflow integrou as regressões 14F.3 e 14F.4.
- Artefatos da Principal publicados e confirmados não expirados: Windows x64 ID `16566268887` (88,334,025 bytes); portable ID `16567712888` (88,327,250 bytes); installer ID `16567638420` (62,776,977 bytes). Expiração informada: 11/03/2027 20:27:01 UTC.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48868906981
- Estes resultados validam CI/build/UI smoke e testes sintéticos de contrato; não substituem corpus acústico PT-BR, assinatura/trust de fornecedor, campanhas físicas i5/Xeon ou aceite Holyrics.


## 11/12/2026 — 14F.5 validado (#3755) e pré-registro 14F.6
- Run #3755 / `48871626273` / SHA `098f03c664452d8a51b240d4722e153deabeca0f`: **SUCCESS 6/6**. Testes Sync Windows/Ubuntu, Cloud Worker, Playwright, build Windows e Desktop UI smoke Principal/FlaUI aprovados.
- Os sete cenários 14F.5 aparecem explicitamente como OK no log Windows: mapper review-only; limites inicial/final inclusivos; mapa nulo/não comparável; timestamps não finitos; anchors insuficientes; gap acima do limite de continuidade. O teste mantém o resultado NeedsReview; nenhuma alteração no mapper de produção.
- Artefatos Principal publicados e confirmados não expirados: x64 ID `16567708907` (88,334,023 bytes); portable ID `16567394506` (88,327,297 bytes); installer ID `16570181123` (62,771,557 bytes). Expiração: 11/03/2027 20:42:30 UTC.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48871626273
- 14F.3, 14F.4 e 14F.5 têm CI terminal SUCCESS; são contratos/testes determinísticos e não constituem prova acústica real.
- Pré-registro 14F.6: reforçar cancelamento cooperativo no `VocalPlaybackIncrementalSessionOrchestrator`: verificar CancellationToken imediatamente após cada extração (vocal e playback), antes/depois do alinhamento síncrono e antes da publicação/transição Ready. Adicionar regressões em que o extrator cancela a sessão durante a extração vocal e durante a extração instrumental, mesmo que retorne frames; assegurar estado Cancelled, mapa nulo, e que a fase seguinte não execute quando a sessão já estiver cancelada. Não alterar UI, player, scheduler, timeline, cues, projeção, trust provider, thresholds, layouts ou Equipe.
- Motivo: inspeção do orquestrador mostrou que o token era verificado no início e passado ao extrator, mas não era verificado explicitamente depois que o extrator retornava. Um extrator que completasse mesmo após cancelamento poderia permitir trabalho subsequente/candidato obsoleto. Patch pequeno e fail-safe.
- Sequência: registrar intenção antes do patch; implementar 14F.6 em Principal; CI sequencial; registrar SHA e resultado terminal. Não empilhar pushes durante CI.


## 11/12/2026 — 14F.6 validado (#3756/#3757); pré-registro 14F.7
- Implementação 14F.6 no orquestrador: commit `590bbb3b440a5e6fac075c13fb5f47d400155972`; verifica cancelamento imediatamente após extração vocal/instrumental, antes/depois do alinhamento e antes da publicação/transição Ready.
- Testes 14F.6: commit `577f01c6a5e28604db944b7d44d9e909614eded1`; dois cenários novos demonstram que cancelamento durante extração vocal impede extração instrumental e que cancelamento durante extração instrumental impede alinhamento. Ambos exigem estado Cancelled e mapa nulo.
- CI #3756 / run `48874978813` / SHA `590bbb3b440a5e6fac075c13fb5f47d400155972`: SUCCESS 6/6, incluindo Sync Windows/Ubuntu, Cloud Worker, Playwright, build Principal e FlaUI. Este SHA contém a correção de produção, mas ainda não a suíte nova 14F.6.
- CI #3757 / run `48875003984` / SHA `577f01c6a5e28604db944b7d44d9e909614eded1`: **SUCCESS 6/6**; logs Windows confirmam explicitamente os dois casos 14F.6 OK. Inclui Cloud Worker, Playwright, Sync Windows/Ubuntu, build e FlaUI.
- Artefatos Principal #3757, não expirados: x64 ID `16569458315` (88,334,088 bytes); portable ID `16570151325` (88,327,442 bytes); installer ID `16569523201` (62,766,098 bytes). Expiração: 11/03/2027 21:02:13 UTC. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48875003984
- Limite: CI/testes sintéticos validam o comportamento de cancelamento, não sincronismo acústico real nem reprodução ao vivo durante processamento.
- Pré-registro 14F.7: corrigir o contrato `AiSyncIncrementalSessionContract.CanStartPlayback`, que atualmente permite iniciar apenas em AligningVocal/MappingPlayback/Ready e nega ExtractingAudio mesmo após progresso mensurável. A exigência documentada do usuário permite começar a tocar com 10%, 20%, 50% etc. Ajustar somente o contrato para permitir início em ExtractingAudio quando `TotalWorkUnits > 0` e `CompletedWorkUnits > 0`; manter Queued/0% bloqueado. Adicionar testes de 0%, 10% e 20%; manter `CanPublishValidatedBlock` restrito a MappingPlayback/Ready e a bloco validado. Não alterar player, scheduler, timeline, cues, projeção, UI ou layouts. Esta etapa é de contrato e não será descrita como integração de playback real.


## 11/12/2026 — 14F.7 validado (#3758/#3759); pré-registro 14F.8
- 14F.7 produção: `AiSyncIncrementalSessionContract.CanStartPlayback` agora permite iniciar durante `ExtractingAudio` somente quando `TotalWorkUnits > 0` e `CompletedWorkUnits > 0`; 0% e estado Queued continuam bloqueados. Commit `7bd8921d5d487819fae131a152baed382d29fff4`.
- Testes em `AiSyncIncrementalSessionContractTests.cs`: 0%, 10%, 20% e separação entre autorização de iniciar playback e publicação de blocos. Commit `9f2d7116530f97c074c482711aef0b3f1c9d0acf`; a classe é chamada pelo runner `tests/Lyravoxen.TimelineTests/Program.cs`.
- CI #3758 / run `48877251393` / SHA `7bd8921d5d487819fae131a152baed382d29fff4`: SUCCESS 6/6 (sync Windows/Ubuntu, Cloud Worker, Playwright, build Principal e FlaUI).
- CI #3759 / run `48877277461` / SHA `9f2d7116530f97c074c482711aef0b3f1c9d0acf`: **SUCCESS 6/6**; o passo `Test cue timeline` executou o runner que chama `AiSyncIncrementalSessionContractTests.Run()` e terminou sem exceção; build Windows e FlaUI também passaram.
- Artefatos Principal #3759, não expirados: x64 ID `16572235833` (88,334,151 bytes); portable ID `16571595647` (88,327,717 bytes); installer ID `16571536134` (62,777,861 bytes). Expiração 11/03/2027 21:15:21 UTC. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48877277461
- Limite: 14F.7 atualiza o contrato de prontidão, não integra o controle ao botão/player em runtime. A reprodução efetiva enquanto o AI Studio processa ainda exige verificação de caller; não alterar player/scheduler nesta frente sem lote específico.
- Pré-registro 14F.8: reforçar separação entre início antecipado de playback e publicação de candidato. Testar que `CanPublishBoundCandidate` recusa estado `ExtractingAudio` mesmo com 10% e binding/proveniência válidos; recusa também `Abstained`, `Cancelled` e `Failed`; manter somente MappingPlayback/Ready com bloco validado. Teste isolado em `AiSyncIncrementalSessionContractTests`; sem alteração de produção, UI, player, scheduler, timeline, cues ou projeção.


## 11/12/2026 — Pré-registro e correção FlaUI #3764 (smoke UI Principal)
- Pedido do usuário nesta retomada: contextualizar a build #3764 e continuar a execução sequencial dos lotes; fonte da verdade é o GitHub, sem confirmação intermediária.
- Evidência terminal #3764 / run 48884902226 / SHA de checkout 511854578e7534fa9f44368d7511f3ef42bcf1d4: sync Windows SUCCESS, sync Ubuntu SUCCESS, Cloud Worker SUCCESS, Playwright SUCCESS, build Windows SUCCESS (inclui geração de x64/portable/installer e verificação de artefatos); falhou exclusivamente Desktop UI smoke test (Principal/FlaUI).
- Log exato: FlaUI.Core.Tools.Com.Call → FlaUI.UIA3.UIA3Automation.FromHandle(IntPtr hwnd) → Program.cs:114, dentro do callback EnumWindows; Win32 0x800705B4 (timeout). Download do artefato e SHA-256 passaram. Portanto a regressão é do harness de UI Automation, não do motor sync nem da extração vocal vazia 14F.9.3.
- Intenção pré-registrada antes do patch: alterar somente tests/Lyravoxen.DesktopUiSmokeTests/Program.cs; coletar HWNDs/títulos do PID exclusivamente via Win32 dentro de EnumWindows e realizar automation.FromHandle após o callback retornar. Preservar título esperado, PID, timeout total, estado enabled, diagnóstico, encerramento do processo e demais subsistemas.
- Critério de aceite: compile e execute o smoke test FlaUI no Windows runner; em paralelo, preservar testes Sync Windows/Ubuntu, Cloud Worker, Playwright e build/artifacts. Não aumentar artificialmente timeout nem remover o gate UI.
- Fora do escopo: produção WPF, UI/XAML/layout, player, scheduler, timeline/cues, projeção/Holyrics, sync manual/fallback, IA/extração, Equipe, main, Android/APK/DeX.
- Status: patch aplicado nesta revisão, CI ainda não executada; nenhuma validação declarada. Score acústico oficial continua 92/100; falha de harness não altera evidência acústica.

## 11/12/2026 — 14F.9.3 + correção do harness FlaUI (#3764 → #3765 SUCCESS)
- Branch Principal: feature/ai-sync-original-left. Commit de código/teste sync: 511854578e7534fa9f44368d7511f3ef42bcf1d4 adicionou regressão fail-closed: extração vocal vazia termina em Failed / session_failed_ArgumentException, preserva progresso 0/4, não extrai playback e não publica mapa/candidato. Isto não foi a causa da falha #3764.
- Diagnóstico #3764 / run 48884902226: cinco jobs/gates de base e build Windows SUCCESS; falhou exclusivamente Desktop UI smoke test (Principal / FlaUI). Log mostrou Win32 0x800705B4 em UIA3Automation.FromHandle dentro do callback EnumWindows (Program.cs:114). O executável publicado/artefato baixado e seu SHA-256 passaram.
- Correção isolada do harness em tests/Lyravoxen.DesktopUiSmokeTests/Program.cs: EnumWindows agora coleta somente HWND/título/PID via Win32; chamadas FlaUI FromHandle foram movidas para depois da enumeração, preservando prazo 90s, título Estúdio de Letras, PID, enabled, diagnóstico e cleanup. Nenhuma alteração em produção WPF, UI, player, scheduler, timeline/cues, projeção, extração, engine, Equipe ou main.
- Commit da correção: 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5 (fix(test): avoid FlaUI COM calls inside EnumWindows callback).
- CI #3765 / run 48887672473 / SHA 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5: **SUCCESS 6/6**, concluída em 11/12/2026 22:24:03 UTC. Jobs verdes: Sync Ubuntu, Sync Windows, Playwright (form/remoto móvel), Cloud Worker, build Windows Principal e Desktop UI smoke Principal/FlaUI. O novo FlaUI localizou e validou a janela WPF; regressão #3764 resolvida.
- Artefatos Principal #3765 publicados, não expirados (expiração 11/03/2027 22:18:11 UTC): x64 ID 16575950195 (88,334,126 bytes); portable ID 16575302020 (88,327,496 bytes); installer ID 16576000378 (62,779,169 bytes). A etapa Verify three published release artifacts passou. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48887672473.
- O run #3763 / 48884284414 (commit 617f420) também terminou SUCCESS; #3762 / 48884201386 foi cancelado e não conta como gate verde. Não retriar #3764, pois o commit #3765 corrigiu o defeito e passou pela mesma validação.
- Próximos lotes elegíveis: seguir Principal-first e somente após #3765 terminal; auditar a fronteira de dados reais 14A/14E sem fabricar trust anchor/corpus; consolidar anotação e métricas do harness WhisperX já existente; planejar 14D somente com Intel i5/Xeon físicos disponíveis; 14F runtime/Holyrics depende de gravações autorizadas e aprovação humana. Preservar as APIs/engines e não alterar os fluxos estáveis.
- Bloqueios reais não resolvidos por esta CI: trust anchor/manifesto de fornecedor autenticável; pelo menos três gravações PT-BR distintas e autorizadas (vocal + playback), duas anotações independentes por palavra, adjudicação e holdout; acesso físico ao i5/Xeon; validação manual de playback/seek/Holyrics. Fixtures, contratos e build não provam sincronismo acústico real.
- Score acústico oficial permanece **92/100**; não recalcular percentual funcional nem declarar ganho de 5 pontos percentuais com base em smoke/build. Railway/OpenHands continua suspensa pelo usuário; não foram iniciados agentes externos. Equipe congelada até cópia final; não alterar main, merge ou Android/APK/DeX.
- Próxima ação de implementação deve ser pré-registrada antes de qualquer alteração, reutilizando adapters, scripts, samplers e ferramentas existentes; sem novo push enquanto qualquer CI Principal estiver ativa.

## 11/12/2026 — Pré-registro 14E.1b: identidades de predição explicitamente pendentes
- CI #3765 / run 48887672473 / SHA 544d1e005380f0ecd7b9a99eadaf350c51ebdbe5 terminou SUCCESS 6/6. FlaUI Principal passou após isolar UI Automation fora do callback EnumWindows; três artefatos Windows confirmados.
- Auditoria read-only do WhisperX identificou que run_validation_batch.py grava section_id/occurrence_id vazios e layer=lead nas linhas predicted_words.csv. Atribuir lead por suposição mascara a ausência de anotação e conflita com --require-identities.
- Intenção: alterar somente tools/whisperx-aligner/run_validation_batch.py e tests/whisperx_evaluator_tests.py para exportar section_id/occurrence_id/layer como NULL (colunas vazias em CSV) e adicionar regressão que exige a ausência explícita de identidade como pendente; preservar word, start, end, score, métricas, tempos, worker response, model pin, guardas de autorização e processo de execução.
- Não criar identidade a partir de ordem prevista, texto ou score. A camada vocal pode ser lead/backing/harmony/ad-lib e só anotação humana pode identificar. O avaliador --require-identities deve rejeitar predições antes da anotação. Manter avaliação não obrigatória legacy compatível.
- Fora do escopo: produção WPF, engines, orquestrador, playback, player/scheduler, timeline/cues ativa, projeção/Holyrics, layout, Equipe, main, Android/APK/DeX, pipeline offline geral. Nenhum áudio/manifesto/consentimento é criado.
- Critério: tests/whisperx_evaluator_tests.py em CI; todas as regressões atuais permanecem verdes; diff limitado aos dois arquivos; sem corpus ou timestamps sintéticos apresentados como prova musical.

## 11/12/2026 — 14E.1b implementado; CI #3766 pendente
- Pedido do usuário: continuar os lotes automaticamente e registrar cada marco na Principal.
- Auditoria: run_validation_batch.py exportava section_id/occurrence_id vazios, mas atribuía layer=lead por suposição. Isso poderia transformar uma previsão não anotada em alegação de camada lead.
- Implementação: `tools/whisperx-aligner/run_validation_batch.py` agora exporta `section_id`, `occurrence_id` e `layer` vazios até anotação humana. Preserva palavra, timestamps, score, estrutura CSV e demais resultados.
- Testes: `tests/whisperx_evaluator_tests.py` adiciona teste de regressão garantindo que identidades não anotadas permaneçam ausentes e que a avaliação estrita (`--require-identities`) rejeite a predição até anotação humana.
- Commits: export `bd19cf4287348d8ce467c1fe912d062bc83698e1`; testes `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`.
- CI #3766 / run 48889122614 foi criada no primeiro commit (SHA `bd19cf4`); ela valida o export antes do commit de teste. Branch HEAD após os dois commits: `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`. **Aguardar uma CI cujo SHA inclua o commit de testes antes de declarar 14E.1b validado.**
- Sem corpus, licença/consentimento ou anotação humana; este lote não valida áudio musical. Score acústico oficial segue 92/100. Sem alterações no worker, modelo, engine, WPF, UI, player, scheduler, timeline/cues, projeção, Equipe, main ou Android.

## 11/12/2026 — Resultado CI #3766 e espera da CI #3767 (14E.1b)
- Run #3766 / 48889122614 / SHA `bd19cf4287348d8ce467c1fe912d062bc83698e1`: **SUCCESS 6/6**. Jobs: Playwright, Sync Windows, Sync Ubuntu, Cloud Worker, Windows build Principal, Desktop UI smoke/FlaUI. O FlaUI baixou o executável publicado e validou a janela WPF; três artefatos foram gerados e verificados.
- Artefatos #3766: installer ID `16575274740`; Windows x64 ID `16574664717`; portable ID `16574024989`. Não expirados; expiração `2027-03-11T22:27:22Z`.
- #3766 foi disparado pelo commit de export `bd19cf4`, portanto não incorpora o segundo commit de teste `025f5de`. A CI #3767, com SHA `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`, está `queued` após serialização; requer resultado terminal antes de concluir 14E.1b.
- O sublote 14E.1b remove a inferência incorreta `layer=lead` no CSV previsto; as identidades `section_id`, `occurrence_id` e `layer` agora ficam vazias até anotação humana. Novo teste garante preservação da incompletude e rejeição pelo gate de identidades estritas.
- Guia `docs/14E1_CORPUS_VALIDATOR_CLI.md` atualizado no commit `0d14f54` para descrever o fix integrado e a necessidade de aguardar #3767.
- Score acústico continua 92/100; não há corpus autorizado e anotado neste repositório. CI/build não comprovam sincronismo acústico real.

## 11/12/2026 — 14E.1b validado; CI #3767 SUCCESS
- Run #3767 / `48889128092` / SHA testado `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`: **SUCCESS 6/6**, terminou 11/12/2026 22:39:24 UTC. Jobs: Sync Windows, Sync Ubuntu, Playwright, Cloud Worker, Build Windows Principal e Desktop UI smoke/FlaUI.
- O job Cloud Worker executou `tests/whisperx_evaluator_tests.py`; a regressão 14E.1b para identidades pendentes passou sem quebrar testes de score CTC, ocorrências/camadas ou medição de fases.
- `tools/whisperx-aligner/run_validation_batch.py`: `section_id`, `occurrence_id` e `layer` permanecem vazios em `predicted_words.csv` até anotação humana. Removida a atribuição presumida `layer=lead`. Palavra, timestamps e score preservados.
- `tests/whisperx_evaluator_tests.py`: teste de export pendente adicionado e executado na CI. A identidade em falta deve bloquear avaliação estrita `--require-identities`; não atribuir identidades com base em ordem prevista/texto/score.
- Artefatos #3767, não expirados; expiração `2027-03-11T22:27:24Z`: Windows x64 ID `16577245253` (88,334,127 bytes), portable ID `16576366496` (88,327,757 bytes), installer ID `16576132608` (62,782,632 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48889128092.
- #3766 / `48889122614` também SUCCESS 6/6 para o commit de export `bd19cf4`; #3767 valida o commit com teste `025f5de`.
- Limite de evidência: teste sintético CSV/identidade e CI não validam áudio, música, sincronismo acústico nem vocal→instrumental real. Não há corpus PT-BR autorizado, anotações independentes, holdout ou trust anchor. Score oficial permanece 92/100.

## 11/12/2026 — Pré-registro 14E.1c: chamar o avaliador estrito real no teste
- Auditoria do teste `test_predicted_csv_does_not_invent_layer_or_occurrence` mostrou que ele valida a ausência de identidades, mas duplica manualmente a regra de `--require-identities` em vez de executar o CLI real `tools/whisperx-aligner/evaluate_alignment.py`.
- Intenção: alterar somente `tests/whisperx_evaluator_tests.py`; substituir a verificação manual por subprocess real com `sys.executable`, JSON temporário e `evaluate_alignment.py --require-identities`; exigir exit code 2 e JSON status invalid_input com indicação de `predicted[0]` e os três campos. Também validar caminho anotado completo retorna zero e JSON status measured/no_matches sem alterar o avaliador.
- Reutilizar CSV pendente exportado e parser já existente; nenhuma identidade humana será inventada. Manter os outros testes e arquivos intocados; sem áudio/corpus, sem alteração a produção/engines/UI/player/scheduler/timeline/Equipe/main/Android.
- Critério: suite `tests/whisperx_evaluator_tests.py` verde no Cloud Worker CI; nova rodada Principal completa precisa concluir 6/6, incluindo build/FlaUI.

## 11/12/2026 — Lote 14E.1c validado; CI #3768 SUCCESS
- Run #3768 / `48891186680` / SHA `95082637e040babccf973cb7d1c82905e7e7d8ab`: **SUCCESS 6/6**, finalizado 11/12/2026 22:46:58 UTC. Jobs verdes: Cloud Worker, Sync Windows, Sync Ubuntu, Playwright, build Windows Principal e Desktop UI smoke/FlaUI.
- A etapa Cloud Worker `Test WhisperX evaluator diagnostics` executou `tests/whisperx_evaluator_tests.py` com o teste 14E.1c. O teste chama subprocess real `evaluate_alignment.py --require-identities`: export sem section/occurrence/layer retorna exit code 2 e `invalid_input`; cópia com as três identidades anotadas é aceita e produz relatório. CI confirmou.
- Commit de teste: `95082637e040babccf973cb7d1c82905e7e7d8ab`. O export de identidades pendentes é `bd19cf4287348d8ce467c1fe912d062bc83698e1`; o teste original 14E.1b foi `025f5de5bb870170b3bee151f84d5a4e49ba7a4d`.
- Artefatos #3768, não expirados; expiração `2027-03-11T22:40:42Z`: Windows x64 ID `16578711026` (88,334,125 bytes), portable ID `16578051210` (88,327,567 bytes), installer ID `16579055676` (62,772,793 bytes). Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48891186680.
- Status do sublote 14E.1: validação de contrato/export/teste/CI **concluída**. Isso não valida 14E real: não há corpus PT-BR autorizado de vocal+playback, anotação independente, adjudicação nem holdout disponíveis. Score acústico oficial continua 92/100.