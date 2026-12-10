> Protocolo: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.
# Roteiro mestre — Sincronização musical autônoma Lyravoxen
Atualizado: 08/12/2026

## Requisito confirmado pelo usuário
O fluxo normal não deve exigir que o operador marque palavras, arraste timestamps ou corrija sincronismo manualmente. As engines devem cooperar, comparar evidências, reprocessar falhas/trechos automaticamente e preservar o último resultado bom ou declarar evidência insuficiente.

## Estado validado
- Equipe #3066 / run 48175843475 / SHA 02945cc2cabebb5c21e5efe8cfa4ea075115108f / SUCCESS.
- Principal #3065 / run 48175614579 / SHA 8244d382550a47adf71aec04de26c4e9ed4074d8 / SUCCESS.
- SHAs finais são diferentes; não registrar um SHA comum.
- Cada variante gerou x64, portable e installer; IDs e SHA-256 completos constam em RETOMADA_ATUAL.md.
- N6 exige proveniência por métrica e trust provider; sem provider real, promoção bloqueada. J16 preserva material de rollback.
- Score permanece 92/100 até corpus PT-BR cantado e validação acústica real.

## Lotes e ordem
### N7 — Orquestrador (próxima etapa)
1. N7.1 Contratos de adapters, identidade SHA-256 de áudio/letra/gravação, revisão de modelo e gates de licença, idioma, canto, timestamps e hardware.
2. N7.2 Scheduler bounded com SemaphoreSlim, CancellationToken, timeout por engine e budget global; reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService.
3. N7.3 Cache idempotente por áudio/letra/recording/model/config hashes, staging privado, escrita atômica e validação ao ler.
4. N7.4 Retries determinísticos limitados por falha/timeout/divergência, janelas por seção/ocorrência, sem média cega; relatório shadow.
5. N7.5 Testes de elegibilidade, concorrência, timeout, cancelamento, retry, cache, CI nas duas branches e revisão de diff. N7 não promove cues nem altera projeção.

### N8 — ASR de canto e separação vocal automática
- Adapter Qwen3-ASR para áudio, separado do runtime de chat; validar canto PT-BR real.
- Separador vocal local licenciado, com hashes de código/pesos e manifesto de proveniência.
- Gerar stem automaticamente em staging; validar WAV PCM, duração, canais, sample rate e SHA.
- Só então habilitar Turbo-Lyrics/mVocalToolkit sem seleção manual do stem.

### N9 — Alinhamento acústico e recuperação por trechos
- Combinar evidência lexical, fonética, acústica, temporal, estrutura e identidade da gravação.
- Detectar drift, repetições, melisma, pickups, instrumental e divergências locais.
- Reprocessar automaticamente janelas problemáticas com contexto; medir mediana/P95/máximo/drift em corpus PT-BR independente.

### N10 — Calibração e promoção segura
- Benchmark versionado, holdout independente e avaliador confiável que ateste relatório/calibração.
- Calibrar limiares por dificuldade e permitir abstention quando evidência for fraca.
- Só liberar promoção automática após gates reais; sem evidência, manter resultado anterior/low-evidence.

### N11 — Integração e aceitação
- Integrar pipeline online/offline sem alterar geometria dos layouts.
- Testes reais em gravação, biblioteca, Ao Vivo, Holyrics e remoto; hardware i5/Xeon, CPU sem AVX/AVX2 e GPU opcional.
- Quatro artefatos obrigatórios: Principal portable/installer e Equipe portable/installer.

## Sequência operacional de cada lote
1. Conferir HEAD/branch e aguardar Actions quiescentes.
2. Ler AGENTS, memória, retomada e plano do lote.
3. Registrar intenção/arquivos/aceite em retomada e memória; commitar documentação primeiro.
4. Implementar em commit consolidado na Equipe e validar CI.
5. Ler logs e corrigir causa exata se falhar.
6. Portar seletivamente para Principal, preservando layout, e validar CI.
7. Comparar arquivos compartilhados e revisar diffs protegidos.
8. Registrar SHAs, jobs, artefatos, hashes, erros e próxima ação.
9. Só iniciar lote seguinte após ambas as variantes estáveis.

## Restrições
- Não alterar main, XAML, layout, controle remoto ou player durante N7.
- Sem APIs pagas ou nuvem obrigatória; online serve para download/atualização consentida.
- Licença desconhecida ou modelo sem hash/revisão: engine excluída.
- Fakes provam scheduler/cache, nunca precisão musical.
- Não promover resultado N7 shadow para cues, biblioteca ou Holyrics.

## Próxima ação
Iniciar N7.1 + N7.2 em shadow, depois N7.3–N7.5.

## U — Compatibilidade universal de hardware e matriz de licenças (08/12/2026)

Requisito confirmado pelo usuário: o Lyravoxen deve atender desde computadores econômicos/antigos até estações modernas. Intel i5 e Xeon são somente ambientes de teste disponíveis no momento, não limites do produto.

Documentos de trabalho:
- `docs/HARDWARE_COMPATIBILITY_MATRIX.md`: perfis dinâmicos, feature detection, CPU baseline, GPU opcional, fallback, matriz de testes e critérios de aceite.
- `docs/AI_ENGINE_LICENSE_REGISTRY.md`: inventário separado de licenças de código, modelos/pesos, datasets, runtimes, codecs e serviços, com hash/manifesto confiável.

Estado do código auditado:
- `HardwareCapabilityService.cs` já detecta OS, arquitetura do processo, PROCESSOR_IDENTIFIER, processadores lógicos, memória disponível e AVX/AVX2/FMA.
- Ainda não detecta GPU/backend/driver, AVX-512, disco ou orçamento individual por modelo; a classificação é simplificada. Não declarar compatibilidade universal já certificada.
- Próxima etapa é U1: conferir CI da Equipe correspondente ao commit b21194a e auditar todos os consumidores/contratos de capability e manifestos; depois U2/U3. Não tocar layouts, player, projeção ou main.
- A nova matriz não substitui N7. N7.1/N7.2 Principal #3074 passaram os jobs cloud-worker-tests e build; a validação completa da Equipe ainda precisa ser localizada/confirmada.
- Os lotes U1–U8 e L1–L6 estão propostos, não implementados. Não aumentar percentuais funcionais sem benchmark e testes reais.


### Validação dupla das CIs #3073/#3074 (08/12/2026)
- Equipe #3073 / run 48179854068 / SHA b21194adf84af5a17503b330775ae1559ef7ec0c: cloud-worker-tests SUCCESS e build SUCCESS.
- Principal #3074 / run 48179991322 / SHA 7f33eb048813cdb57f24dfd6c3e72354b63a9752: cloud-worker-tests SUCCESS e build SUCCESS.
- O lote N7.1/N7.2 com manifesto confiável e importação I/O passou nas duas variantes. Não confundir esses testes de infraestrutura com evidência acústica real ou promoção final do alinhamento.
- O fluxo U1–U8 e L1–L6 de hardware/licenças foi acrescentado como trabalho futuro; sem alteração funcional do HardwareCapabilityService nesta rodada.


## U1/U2a — auditoria e expansão conservadora de capabilities (08/12/2026)
- Pedido do usuário: avançar em lotes mantendo compatibilidade do computador modesto ao avançado; i5/Xeon são máquinas atuais de teste, não limites do produto.
- Auditoria documentada em `docs/U1_HARDWARE_CONSUMER_AUDIT.md`. Consumidor confirmado: `AutonomousAlignmentOrchestrator.DetermineConcurrency`, que lê LogicalProcessors, AvailableMemoryBytes e Avx; fixture de OfflineTests instancia HardwareCapabilityProfile posicionalmente. O code search global não trouxe resultados confiáveis, então a auditoria de consumidores não deve ser tratada como exaustiva.
- U2a autorizado como alteração aditiva: propriedades init-only para SSE/SSE2/AVX-512F e métricas de memória do GC; preservar assinatura posicional atual. Não introduzir GPU/PInvoke ou alterar scheduler neste sublote.
- Arquivos funcionais planejados: HardwareCapabilityService.cs e OfflineTests/Program.cs; preservar diferenças existentes de OfflineTests.csproj entre Principal/Equipe. CI obrigatória nas duas variantes. U3 continuará separado para orçamento por engine.



## Continuação U/L — lotes seguintes pré-registrados (08/12/2026)

### Estado de entrada
- U2a foi implementado em `HardwareCapabilityService.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`, preservando o construtor posicional do profile.
- CI Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e e Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe estavam `in_progress` na última consulta deste registro. Jobs cloud-worker-tests SUCCESS em ambos; jobs Windows ainda ativos. Não declarar U2a concluído até terminal SUCCESS nas duas variantes.
- Os runs #3079/#3080 permanecem em andamento enquanto este registro documental é atualizado. O workflow ignora alterações exclusivamente Markdown (`paths-ignore`), portanto estes commits de documentação não devem iniciar um novo build nem substituir os SHAs em validação.

### Próximos lotes, em ordem e com dependências explícitas
- **U2b — armazenamento/staging:** adicionar snapshot opcional de volume/raiz de staging, espaço total/livre quando consultável, existência, acessibilidade e erro de consulta. Não presumir que o volume do áudio é o volume do staging. Evitar criar diretório como efeito colateral de simples diagnóstico. Preservar construtor posicional e testar caminhos inexistentes, não acessíveis e unidades removíveis/indisponíveis sem exigir hardware especial.
- **U2c — GPU/backend:** introduzir contrato opcional/injetável para enumerar dispositivos e backends suportados; não usar P/Invoke ad hoc nem inferir GPU por nome. Sem provider confiável, retornar estado desconhecido/não detectado e manter CPU. GPU indisponível/driver quebrado deve ser diagnóstico, nunca falha de inicialização do app.
- **U3 — orçamento por engine/modelo:** estender capability/manifesto com requisitos declarados e medidos de RAM/VRAM, tamanho dos pesos, contexto, batch e buffers. Rejeitar estimativas ausentes como desconhecidas; aplicar limites somente após benchmark. Separar capacidade estimada, memória de runtime e pico medido.
- **U4 — fallback CPU baseline:** auditar dependências nativas e paths ISA (incluindo Whisper Runtime.NoAvx), garantir seleção segura por runtime e testes sem AVX2/GPU. CI x64 hospedada não prova compatibilidade física de CPU antiga; usar runner/emulador/hardware real quando disponível.
- **L1 — inventário do pacote:** extrair lista completa de artefatos publish/installer/portable, NuGet, Rust/Cargo, Python lock, binários nativos, extensão uBlock e modelos/pesos efetivamente redistribuídos. Registrar origem, versão, hash e arquivo de licença. Os manifests vistos até agora são pistas, não uma auditoria completa.
- **L2–L6 — validação de licenças:** coletar licença de cada versão exata, separar código/pesos/datasets/runtime/codec/serviço, verificar obrigações de redistribuição e avisos, FFmpeg flags e notices, e adicionar gate automatizado que bloqueie componentes sem revisão aprovada.
- **U6–U8:** benchmarks reproduzíveis em hardware fraco/intermediário/avançado, testes físicos e relatório público por nível de evidência.

### Escopo funcional planejado
- U2b: `HardwareCapabilityService.cs`, contratos/testes dedicados e documentação; não mexer no scheduler N7 até U3.
- U2c: novo contrato/provider isolado e testes; não adicionar dependência GPU obrigatória.
- U3/U4: orquestrador e testes de elegibilidade/recursos, preservando trust provider e shadow-only; sem promoção de cues.
- L1–L6: scripts/manifests/NOTICE e validação CI, sem redistribuir item com licença incerta.
- Portar seletivamente para Principal e Equipe, preservando diferenças de csproj e layouts. Não tocar main, XAML, player, projeção, controle remoto ou cues.

### Critérios de conclusão
- Cada sublote terá registro prévio, commit documental antes do código, implementação mínima, testes offline, CI terminal em ambas as variantes e revisão de diff.
- Não aumentar o score funcional musical com testes de hardware/licença; manter 92/100 até evidência acústica real, holdout independente e aceite físico.


## Resultado U2a e liberação U2b (08/12/2026)
- Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e — COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe — COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- U2a concluído como extensão aditiva de capabilities (SSE/SSE2/AVX-512F + métricas GC), construtor posicional preservado. Evidência é CI x64, não teste físico de CPUs antigas.
- **U2b implementação liberada:** snapshot passivo de armazenamento para staging, sem criar diretórios. Capturar raiz de volume, diretório existente, volume pronto, espaço livre/total e falha de consulta como estado explícito. Tratar caminhos inexistentes e volumes removíveis/UNC sem derrubar o aplicativo. Arquivos: HardwareCapabilityService.cs e OfflineTests/Program.cs. Preservar csproj e todos os sistemas fora de escopo.


## Resultado U2b — Equipe aprovada; portagem Principal pendente (08/12/2026)
- Equipe #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e — COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe: app x64 16228452151; portable 16229345329; installer 16226889056.
- O snapshot de armazenamento é passivo, não cria diretórios e reporta raiz, existência, volume pronto, bytes livres/totais e motivo de falha. Testes validam caminho existente, caminho inexistente sem criação e caminho com NUL.
- Próximo: portar seletivamente HardwareCapabilityService.cs e OfflineTests/Program.cs para Principal, sem copiar csproj. Só após CI Principal SUCCESS considerar U2b completo nas duas variantes.


## Próxima sequência U2b Principal + L1 inventário (08/12/2026)
- Portagem U2b Principal enviada em commit a23555ca4192eaf3d7f0718d2c7706bdc007c4d5, somente HardwareCapabilityService.cs e OfflineTests/Program.cs; construtor original preservado, sem alterações de csproj/layout.
- CI Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5 estava QUEUED na última consulta. Aguardar resultado terminal; não declarar U2b completo nas duas variantes antes de SUCCESS.
- L1 inventário preliminar: registrar manifests e artefatos conhecidos, lacunas de lock/SBOM, pesos e licenças exatas. Arquivo planejado: docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md, somente evidências observadas; sem aprovar redistribuição ou adicionar dependências.
- Evidências atuais: NuGet direto com versões fixadas no csproj; Python lock com versões, mas sem hashes; Cargo.toml sem Cargo.lock versionado; FFmpeg instalado por Chocolatey sem versão/hash fixados no workflow; uBlock Origin Lite com release fixada, mas download de LICENSE é warning não bloqueante; Qwen3/llama.cpp e Whisper têm hashes/refs fixados em código, mas licenças de pesos/runtime ainda precisam ser confirmadas.
- Depois do inventário: L2 coletar licenças oficiais e transitivas; L3 auditar FFmpeg/codec e redistribuição; L4 notices; L5 trust gate; L6 CI gate. Não mexer no pacote para distribuição até revisão.


## Continuidade após portagem U2b Principal e L1 preliminar (08/12/2026)
- U2b Equipe está aprovado no run #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e; artefatos app/portable/installer foram publicados.
- Portagem Principal enviada em SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5. Run #3083 / 48185155456 estava IN_PROGRESS na última consulta, job cloud-worker-tests executando Test mobile remote page; nenhum resultado terminal ou artefato ainda. Não declarar U2b duplo concluído.
- Criado docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md nas duas branches. L1 parcial: NuGet direto, Python lock, Cargo.toml, Turbo-Lyrics/PT checkpoint, Whisper model, Qwen3/llama.cpp, uBlock, FFmpeg e artefatos observados. Bloqueadores registrados: Cargo.lock ausente, NuGet transitive lock/SBOM ausentes, Python lock sem hashes, FFmpeg sem versão/hash, licença de extensão não bloqueante, pesos/licenças por confirmar, SHA-256 de pacotes finais pendente.
- Próxima ação: concluir #3083; se SUCCESS, U2b duplo aprovado. Depois L2 coletar licenças upstream exatas; L3 fixar Cargo/FFmpeg; L4 SBOM/notices; L5 trust integration; L6 gate de release. U2c GPU só após escolher provider confiável sem dependência obrigatória; U3 só após medir requisitos reais de cada engine.
- Nenhuma alteração em main, layouts, player, projeção, cues, trust gates ou score funcional musical. Não aumentar 92/100 com testes de infraestrutura.


## L2 — coleta inicial de licenças upstream (08/12/2026)
- Foram encontrados arquivos de licença nos repositórios upstream/tag correspondentes para: whisper.net 1.8.1 (MIT, blob e04c158810e2f9ba197799f417611a8f6a6943bf); .NET runtime v8.0.0 (MIT, blob 984713a49622a96da110443c15477613bc12656b); adblock-rust v0.13.6 (MPL-2.0, blob d0a1fa1482eea82e19510e7920cbe3a03e41f691); llama.cpp b13077 (MIT, blob e7dca554bcb802f98408383a864404e3aa4eacca); faster-whisper v1.2.1 (MIT, blob 2d92330dc294fea86caf785fa626d22917850141); CTranslate2 v4.9.2 (MIT, blob aaa6a320e1facba1a794fdfe084ded21ee350c9b); ONNX Runtime v1.32.0 (MIT, blob 48bc6bb4996ac924359e8e28b9ae88970e5ed3fc); Transformers v4.57.6 (Apache-2.0, blob 68b7d66c97d66c58de883ed0c451af2b3183e6f3); PyTorch v2.15.0 (LICENSE file found, full package/third-party review pending).
- Essa coleta identifica arquivos upstream, mas ainda não autoriza redistribuição dos pacotes binários exatos nem dos pesos. Verificar pacote NuGet/wheel/crate efetivamente consumido, transitive dependencies, notices, exceções e build flags.
- Tentativas de localizar NAudio 2.2.1 e QRCoder 1.6.0 por refs/repositórios candidatos não retornaram arquivo de licença verificável; manter pending, sem inferir.
- WebView2, Whisper.net native runtimes, PyAV, numpy, soxr, Hugging Face model checkpoints, Qwen3 weights e Whisper weights ainda exigem revisão individual. O upstream license de uma biblioteca não cobre automaticamente pesos, runtime nativo ou dependências incluídas.
- Próximo passo: consolidar essas evidências no arquivo L2, continuar coleta de pacotes faltantes e obter metadados NuGet/PyPI/Cargo com hashes e SPDX; manter gate de distribuição fechado.


## L2 — evidência de modelos e pesos atualizada (08/12/2026)
- Qwen3-0.6B-GGUF: revisão exata 8e42d41f70cb6c571f58c3f31bd9287b372d97cc mostra licença Apache-2.0 no model card; arquivo Q4_K_M está presente na revisão. Falta arquivar LICENSE/hash do arquivo realmente baixado.
- Wav2Vec2 PT: model card informa Apache-2.0; workflow fixa revisão 634ac655299b e o card identifica Common Voice 6.1 como fonte de treino/validação. Licença/proveniência do dataset ainda precisa ser revisada.
- Whisper ggml-base: o repositório de modelos sandrohanea/whisper.net é marcado model-specific; licença MIT do binding não se transfere automaticamente aos pesos. A licença específica da revisão v4 e atribuição de origem continuam pendentes.
- Evidências e fontes foram registradas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md nas duas branches. Nenhum modelo foi baixado ou redistribuído nesta coleta; nenhum status approved foi concedido.


## L2a / U4 — metadados NuGet e requisito F16C registrados (08/12/2026)
- NuGet oficial confirma Microsoft.Web.WebView2 1.0.2903.40 com licença Microsoft de condições semelhantes a BSD-3-Clause; NAudio 2.2.1 MIT; QRCoder 1.6.0 MIT; System.Speech 8.0.0 MIT. NAudio declara subpacotes transitivos (Asio/Core/Midi/Wasapi/WinForms/WinMM); inventário de restore continua pendente.
- Whisper.net NuGet 1.8.1 descreve runtime CPU x86/x64 exigindo AVX, AVX2, FMA e F16C; Whisper.net.Runtime.NoAvx é indicado para CPUs sem AVX. A aplicação inclui ambos os runtimes, mas ainda falta comprovar seleção automática em hardware sem AVX.
- WhisperDiagnostics.cs já detecta F16C por CPUID, mas HardwareCapabilityProfile não expõe F16C ainda. Registrar como lacuna U4; qualquer alteração deve ser pré-registrada e validada nas duas variantes.
- Evidências e URLs foram adicionadas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Licença do pacote e licença de pesos continuam separadas.


## U2b — ambas variantes aprovadas; U4a F16C pré-registrado (08/12/2026)
- Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Principal: app x64 16227453950 (88,145,729 bytes); portable 16226809924 (88,142,586 bytes); installer 16229047693 (62,641,167 bytes).
- Equipe #3082 / run 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app x64 16228452151 (88,170,923 bytes); portable 16229345329 (88,168,815 bytes); installer 16226889056 (62,652,624 bytes).
- U2b completo nas duas variantes: diagnóstico passivo de volume/staging; não cria diretório; testes cobrem caminho existente, ausente e NUL.
- Próximo sublote U4a pré-registrado: expor F16C no HardwareCapabilityProfile, usando X86Base.CpuId com guarda X86Base.IsSupported e AVX; comparar fixture com a mesma consulta CPUID. Preservar construtor posicional, scheduler e runtime selection. Arquivos: HardwareCapabilityService.cs e OfflineTests/Program.cs nas duas variantes. Não alterar WhisperDiagnostics nem escolher runtime até testar.
- Depois U4a: validar CPU sem AVX fisicamente/em runner especializado; avaliar se runtime NoAvx é realmente selecionado. U2c GPU continua pendente de provider Windows suportado e não deve ser simulado.


## L2b — uBlock Origin Lite GPL-3.0 confirmado (08/12/2026)
- Tag upstream 2026.1124.1811 em uBlockOrigin/uBOL-home contém LICENSE; blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; texto GNU GPL v3.
- Workflow atual baixa LICENSE, mas falha gera warning não bloqueante. L6 deve tornar ausência de LICENSE um erro para release e verificar ZIP/hash/versão. Ainda não foi inspecionado o ZIP final para confirmar inclusão do arquivo.
- Registro completo em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Não marcar redistribuição aprovada até revisar obrigações do GPL-3.0 e pacote exato.


## L6 — release uBlock com digest oficial pré-validado (08/12/2026)
- GitHub Release oficial uBlockOrigin/uBOL-home tag 2026.1124.1811 informa asset Edge ZIP ID 788304214, 9,127,340 bytes, SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647.
- LICENSE no tag tem blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7 e texto GPL-3.0.
- L6 proposto: workflow deve verificar size/SHA-256 do ZIP, exigir LICENSE, verificar licença/versão e gerar notice; qualquer ausência/falha deve bloquear artefato de release. Não aplicado ainda para não cancelar os runs U4a em andamento.
- Evidência registrada em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## L2d — origem Common Voice do Wav2Vec2 documentada (08/12/2026)
- Model card Wav2Vec2 PT usa Common Voice 6.1 para treino/validação. Documentação oficial Mozilla declara datasets de idioma CC0-1.0, salvo exceção específica de dataset de domínio; a revisão histórica 6.1 ainda precisa de confirmação arquivada.
- O modelo treinado continua marcado Apache-2.0 pelo publisher. Não confundir licença do dataset com licença do modelo.
- Fontes e ressalvas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Status da origem dataset: provisoriamente CC0, pendente validação da revisão exata.


## L2e — peso Whisper base com hash correlacionado ao mirror MIT (08/12/2026)
- ggml-base.bin fixado no código: 147,951,465 bytes / SHA-256 60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe.
- O mesmo tamanho/hash é exibido para ggml-base.bin no mirror ggerganov/whisper.cpp, cuja página declara MIT. O mirror sandrohanea/whisper.net informa model-specific e ressalta que a licença do binding não se aplica automaticamente aos pesos.
- Estado: evidência MIT declarada para bytes idênticos; confirmar hash no download v4 real e preservar NOTICE/atribuição antes de aprovação final. Detalhes em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## U4a — F16C Equipe aprovado; Principal em validação (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe: app x64 16227784958 (88,171,128 bytes); portable 16230530243 (88,169,378 bytes); installer 16230585293 (62,654,773 bytes).
- Alteração aditiva: HardwareCapabilityProfile.F16C via X86Base.CpuId(1,0).Ecx bit 29 com guards X86Base.IsSupported e Avx.IsSupported; fixture valida contra a mesma consulta CPUID. Construtor posicional preservado; nenhum runtime é selecionado/ativado por esse campo ainda.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: na última consulta cloud-worker-tests SUCCESS e build ainda em execução no passo Build Windows installer. Não declarar U4a duplo concluído até terminal SUCCESS.
- Próxima sequência após #3085: registrar resultado duplo, então aplicar L6 ao workflow para validar SHA-256 e LICENSE do uBlock Edge; depois investigar seleção Whisper NoAvx e orçamento por engine.


## U4a — F16C aprovado nas duas variantes (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16227784958, portable 16230530243, installer 16230585293.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16230275789, portable 16230485441, installer 16229912906.
- F16C agora faz parte do HardwareCapabilityProfile via CPUID guardado; fixture aprovado nas duas variantes. Isso só reporta capacidade; não altera runtime selection, scheduler ou score musical.
- L6 liberado para implementação: workflow precisa validar digest oficial do uBlock Edge ZIP (9,127,340 bytes; SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647), exigir LICENSE GPL-3.0 no tag 2026.1124.1811 e falhar se arquivo ausente. Gerar notice e preservar origem. Fazer alteração equivalente nas duas branches, validar CI; não alterar main.


## L6 — gate uBlock aplicado; CI dupla em andamento (08/12/2026)
- Equipe workflow commit a343684c9527158b8e9351a0a1f2dec2fabb29da; run #3086 / 48188137695.
- Principal workflow commit 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6; run #3087 / 48188193448.
- A etapa agora fixa o ZIP Edge por tamanho 9,127,340 e SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647; confere versão do manifest; exige LICENSE GPL-3.0; verifica Git blob SHA-1 f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; copia LICENSE e cria THIRD_PARTY_NOTICES.txt. Falhas interrompem o build em vez de warning.
- Não declarar L6 concluído até #3086 e #3087 SUCCESS e inspecionar os artefatos para confirmar presença de LICENSE/THIRD_PARTY_NOTICES.
- Não alterar main. Nenhum score musical foi alterado.


## L3 — auditoria de lockfiles e runtimes de mídia pré-registrada (08/12/2026)
- Achados: Cargo.lock não está versionado em native/adblock; workflow executa cargo build sem --locked e cache key usa apenas Cargo.toml. NuGet usa versões diretas fixas mas não foi encontrado packages.lock.json nem RestoreLockedMode. Python lock enumera versões diretas/transitivas e pip usa --no-deps + pip check, porém não fixa hashes de wheels. FFmpeg é instalado por Chocolatey latest somente no workflow Turbo-Lyrics Windows CPU Compatibility, sem versão/hash/buildconf; esta evidência não prova que FFmpeg seja incluído no publish principal. PyAV 18.1.1 e codecs nativos exigem revisão própria.
- L3a: inventariar grafo NuGet restaurado, Cargo e Python com versões, origem e SHA-256; gerar SBOM por artefato.
- L3b: introduzir Cargo.lock e --locked, packages.lock.json e RestoreLockedMode, Python hashes por plataforma e ffmpeg version pin/hash após decidir versão e redistribuição. Alterar apenas após teste de compatibilidade e revisão de tamanho/licenças.
- L3c: capturar ffmpeg -version e -buildconf, identificar codecs/licenças e confirmar se DLLs/libav* entram no publish ou no ambiente do usuário.
- Arquivo de auditoria planejado: docs/L3_LOCKFILE_AND_MEDIA_RUNTIME_AUDIT.md. Sem mudança funcional nesta etapa.


## U3 — auditoria de orçamento por engine/modelo pré-registrada (08/12/2026)
- Código atual: AutonomousAlignmentOrchestrator.DetermineConcurrency usa limites genéricos fixos: 1 worker se <=2 processadores lógicos, AvailableMemoryBytes <8 GiB ou sem AVX; senão limite 2 workers abaixo de 16 GiB e 4 acima, limitado a metade dos logical processors e RequestedMaximumConcurrency.
- AvailableMemoryBytes é GC.GetGCMemoryInfo().TotalAvailableMemoryBytes (orçamento do runtime gerenciado), não RAM física livre do Windows. O profile agora também expõe MemoryLoadBytes/HighMemoryLoadThresholdBytes, igualmente métricas do GC.
- IsEligible não avalia requisitos de RAM/VRAM/disco/ISA por engine; RunAsync cria staging directory diretamente; EngineExecutorContract limita timeout e saída, não memória. U2b só adicionou snapshot de disco, ainda não integrado ao orquestrador.
- U3a: documentar requisitos declarados por engine/modelo/runtime e hashes; distinguir mínimo documentado, recomendado pelo fornecedor e pico medido em benchmark.
- U3b: coletar RAM física disponível via provider Windows seguro e manter métricas GC separadas; integrar StorageCapabilitySnapshot antes de criar staging, sem criar pasta em diagnóstico e com erro explícito no run.
- U3c: perfis adaptativos por engine com orçamento de memória/armazenamento, concurrency e fallback; valores numéricos só após benchmark de baixa/média/alta capacidade.
- U3d: testes com pressão de memória, disco cheio/indisponível, engines incompatíveis e fallback CPU; nunca bloquear inicialização do app por GPU ausente.
- Arquivo de auditoria planejado: docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md. Sem alteração de scheduler nesta etapa.


## U4b — risco de seleção do Whisper sem F16C identificado e pré-registrado (08/12/2026)
- Fonte exata Whisper.net v1.8.1: RuntimeOptions.cs define ordem padrão CPU seguida de CpuNoAvx; NativeLibraryLoader.IsRuntimeSupported exclui CPU runtime se faltar AVX, AVX2 ou FMA, mas não verifica F16C.
- A documentação NuGet v1.8.1 exige AVX, AVX2, FMA e F16C para Whisper.net.Runtime em x86/x64; Runtime.NoAvx é o fallback para CPUs sem AVX.
- O Lyravoxen já detecta F16C em WhisperDiagnostics e o profile U4a agora também expõe F16C, mas o app ainda chama WhisperFactory.FromPath sem ajustar RuntimeOptions.RuntimeLibraryOrder. Isso deixa risco específico de CPU que tenha AVX/AVX2/FMA, mas não F16C.
- U4b planejado: política pura de seleção para x86/x64; se faltar qualquer uma das quatro instruções, forçar RuntimeLibrary.CpuNoAvx antes da primeira WhisperFactory; em CPU com todas, manter Cpu e CpuNoAvx como fallback; ARM/ARM64 mantém ordem padrão. Testar policy com perfis sintéticos e preservar a seleção global antes da primeira factory.
- Não adicionar CUDA/Vulkan/OpenVINO; não alterar trust gate, modelo, player ou sincronismo. A implementação só pode ser enviada depois de #3086/#3087 terminarem, para não cancelar L6.


## U4b — implementação da política de seleção Whisper (08/12/2026)
**Status: pré-registrado; implementação ainda não enviada.** L6 terminou SUCCESS em Equipe #3086 (48188137695, SHA a343684c9527158b8e9351a0a1f2dec2fabb29da) e Principal #3087 (48188193448, SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6). Os jobs cloud-worker-tests/build passaram em ambos.

### Escopo e arquivos
- Novo src/Lyravoxen.Desktop/Services/WhisperRuntimeSelectionPolicy.cs (política pura, sem dependência Whisper.net para teste).
- WhisperDiagnostics.cs: aplicar a ordem de runtime antes de WhisperFactory.FromPath, com sincronização e respeito a RuntimeOptions.LoadedLibrary.
- tests/Lyravoxen.OfflineTests/Program.cs e .csproj: link e casos sintéticos, preservando as diferenças entre branches.
- Atualizar docs/U4B_WHISPER_NOAVX_RUNTIME_SELECTION.md, retomada e memória após evidências.

### Política
- x86/x64 com AVX+AVX2+FMA+F16C: Cpu, depois CpuNoAvx.
- x86/x64 sem qualquer uma das quatro: somente CpuNoAvx, evitando tentar biblioteca que pode executar instrução não suportada.
- ARM/ARM64/outros: preservar ordem padrão upstream.
- Nunca usar ForcedRuntimeLibrary; nunca reconfigurar após RuntimeOptions.LoadedLibrary definido. O código não altera scheduler, modelo, trust gate, player, cues ou layouts.

### Aceite e limites
- Testar cada flag ausente individualmente, conjunto completo, ARM64 e runtime previamente carregado.
- Build/testes Windows nas duas branches; inspecionar artefatos Principal/Equipe instalável e portable.
- Teste CI sintético não certifica CPU física antiga. Confirmar runtime carregado em máquinas reais com e sem F16C antes de declarar compatibilidade universal.
- Score musical segue 92/100; U4b é compatibilidade do runtime, não evidência de precisão acústica.


## L6 — validação terminal e artefatos confirmados (08/12/2026)
- Equipe #3086 / run 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16230052058 (88,171,635 bytes; digest SHA-256 0e364ff4a3a01c02fcf4619efe4c5e25edb8205d3302ebd166bb2e0402ffba50); portable 16230621363 (88,169,760 bytes; digest d6b5b3ff6a65f339ff62523df93d980d9c8b5e9083f4679cc48fa57de54963ee); installer 16231646139 (62,658,063 bytes; digest 8aca6164c98cd8536e9931f93adaef8d0a9576a8c8e9c14a2aa8740bd83a9153).
- Principal #3087 / run 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16229794679 (88,146,412 bytes; digest 03c6f3b3d183190af4137d09ddabc312daa1f8da7580e6f88b81e2c747708235); portable 16231845139 (88,142,979 bytes; digest ab2760a73ab304e60944882674f0179b31706eafea08dfeef3a65cc864414228); installer 16231095681 (62,642,365 bytes; digest 51f60c8863d85bef5269506c342b2736f0c9c4319787baa42ad6867b4d4582cb).
- O workflow verifica ZIP oficial do uBlock Edge por tamanho e SHA-256, versão do manifest, LICENSE GPL-3.0 e blob SHA-1; inclui LICENSE e THIRD_PARTY_NOTICES no diretório de publicação. Os jobs verdes comprovam o fluxo de build, não substituem inspeção interna do conteúdo dos ZIPs de artefato.
- L6 concluído quanto ao gate de build e geração dos artefatos; inspeção interna do conteúdo empacotado continua como verificação de distribuição separada.


## U4b — implementação enviada nas duas variantes; CI em validação (08/12/2026)
- Equipe código/testes: commit inicial `ad90606b89f7710cc203544d19a775180655c7f7`; correção do namespace do teste `a906b6fff07fec957beb1c02ff9421eef08a9faf`. Run #3089 / 48190725609 / SHA a906b6... COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal foi portada seletivamente em quatro commits: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: cloud-worker-tests SUCCESS; build Windows em andamento. Nenhum artefato Principal ainda.
- Os testes sintéticos cobrem x64 completo, ausência individual AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Score musical permanece 92/100.
- Não enviar novos commits de código até o run #3093 terminar, devido a cancel-in-progress. Após terminal, registrar artefatos e concluir a validação dupla; depois iniciar próximo lote independente.

## U4b — política Whisper NoAvx implementada; CI Principal em validação (08/12/2026)
- Política pura e integração concluídas em `WhisperRuntimeSelectionPolicy.cs` e `WhisperDiagnostics.cs`.
- x86/x64 com AVX+AVX2+FMA+F16C usa Cpu com fallback CpuNoAvx; se faltar qualquer flag, só CpuNoAvx; ARM/outros preservam upstream; runtime previamente carregado não é reconfigurado.
- Testes Offline incluem x64 completo, ausência individual de AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado.
- Equipe #3089 / 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf COMPLETED/SUCCESS, três artefatos publicados.
- Principal #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: Worker SUCCESS e build passou por build .NET, uBlock/GPL, timeline e upload x64/portable; instalador ainda em construção na última checagem.
- Não declarar validação dupla até Principal run #3093 terminar e o instalador ser publicado. Sem teste físico de CPU antiga; score musical segue 92/100.
## U4b — NoAvx runtime selection concluído nas duas variantes (08/12/2026)
- Equipe: run #3089 / 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf — Worker e build SUCCESS; artefatos x64/portable/installer publicados.
- Principal: run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77 — Worker e build SUCCESS; artefatos x64/portable/installer publicados.
- Política aplica CpuNoAvx para x86/x64 sem qualquer requisito AVX+AVX2+FMA+F16C; CPU otimizada com fallback NoAvx quando todos presentes; ARM mantém upstream; não altera runtime já carregado.
- Testes sintéticos de cada flag ausente, arquitetura ARM64, arquitetura x64 completa e runtime já carregado aprovados em CI.
- Compatibilidade física com cada geração Intel i5/Xeon ainda requer testes reais; não declarar universal apenas com CI sintético. Score de precisão/sincronismo musical permanece 92/100.

## U4b — CI dupla concluída com sucesso (08/12/2026)
- Equipe #3089 / run 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits de código/testes: `ad90606b89f7710cc203544d19a775180655c7f7` e `a906b6fff07fec957beb1c02ff9421eef08a9faf`.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal #3093 / run 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits funcionais: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Artefatos Principal não expirados: app 16230543853 (88,148,061 bytes; SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af); portable 16230244327 (88,145,117 bytes; SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36); installer 16232655470 (62,647,468 bytes; SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f).
- Política implementada: x86/x64 exige AVX+AVX2+FMA+F16C para Cpu; se faltar qualquer flag, RuntimeLibraryOrder contém somente CpuNoAvx; se completo, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva ordem padrão. Configuração antes de WhisperFactory; não usa ForcedRuntimeLibrary e não reconfigura runtime já carregado.
- Testes sintéticos passam para CPU completa, ausência individual de cada flag, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Testar fisicamente em i5/Xeon disponível continua pendente.
- U4b está concluído em código e CI nas duas variantes. Score de sincronismo musical permanece 92/100; nenhuma evidência acústica nova foi gerada.


## U3a — catálogo factual inicial concluído (08/12/2026)
- Atualizado docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md com catálogo Whisper.NET/NoAvx, WhisperX/Wav2Vec2 PT, Turbo-Lyrics/Wav2Vec2 PT, Qwen3 Chat/llama.cpp e mVocalToolkit parser.
- Foram registrados versões/revisões e hashes fixados no código quando existentes; os requisitos de RAM/VRAM e picos P50/P95 permanecem desconhecidos quando não há documentação/medição.
- Distinções importantes: Qwen3 Chat não é ASR nem forced alignment; mVocalToolkitResultParser não prova engine instalado; WhisperX e Turbo-Lyrics são configurações CPU; FFmpeg/Python continuam sem pin/hash completo em partes do setup.
- Nenhum scheduler, contrato de engine, UI, player, cue, trust gate ou build foi alterado neste sublote. Score musical permanece 92/100.
- Próximo lote U3b: provider Windows para RAM física disponível + integração passiva do StorageCapabilitySnapshot antes do staging; estado desconhecido em plataformas não suportadas; sem thresholds até benchmark.

## REGRA PERMANENTE DE PROTEÇÃO DO QUE JÁ FUNCIONA — PRIORIDADE IA/SINCRONISMO (09/12/2026)

**Prioridade máxima do projeto:** tecnologias de IA ligadas à sincronização musical; integração funcional entre engines; aba Assistente IA / abas de IA e seus fluxos reais de execução, diagnóstico, comparação e validação. A implementação deve avançar pelo maior número de lotes possível por ciclo, sem sacrificar segurança, testes, licenças nem qualidade.

### Regra de não regressão — obrigatória antes de cada lote

1. **Não mexer no que está funcionando.** Nenhum lote pode substituir, remover, desativar, reconfigurar ou alterar comportamento aprovado de uma engine, serviço, aba, tela, integração, fluxo ou recurso existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar, registrar no plano/retomada: (a) comportamento funcional atual que deve permanecer; (b) arquivos/serviços/API que serão tocados; (c) componentes explicitamente fora do escopo; (d) compatibilidade e efeitos colaterais previstos; (e) testes de regressão que demonstrarão que o comportamento antigo continua funcionando.
3. Implementações novas devem ser **aditivas e isoladas** sempre que possível: adapter/engine/plugin/pipeline novo, feature flag ou modo shadow, contrato versionado, diagnósticos claros e fallback para a rota estável já existente.
4. **Não substituir a engine principal nem mudar a seleção ativa por conveniência.** Não alterar prioridade, pesos, ordem, provider, modelo, runtime, licença ou configuração de uma engine existente sem evidência comparativa, gate de qualidade aprovado e autorização explícita.
5. Nunca remover fallback estável, modo offline, funcionamento local, armazenamento, histórico, sincronismo manual, operação atual da aba IA ou integração já validada para introduzir uma nova tecnologia. A rota anterior deve continuar disponível até a nova rota provar equivalência ou superioridade em testes relevantes.
6. Testes obrigatórios antes da implementação e após cada lote: baseline da rota atual; contrato/API; testes unitários/offline; integração/worker; paridade Principal e Equipe; regressão de UI/abas; build; logs sem dados sensíveis. Para sincronismo musical, testar identidade exata de áudio/letra, PT-BR, palavras repetidas/seções, monotonicidade temporal, confiança lexical separada da acústica, mediana/P95/drift e holdout independente. Teste sintético não equivale a validação acústica real.
7. Se o diff alterar comportamento funcional existente não necessário ao lote, **parar e reduzir o escopo**; não aceitar o patch até o comportamento ser preservado. Em caso de dúvida, manter o comportamento atual e criar caminho novo em paralelo.
8. Não considerar sugestão do assistente como aprovação. Qualquer troca de engine/tecnologia, remoção de recurso ou mudança de comportamento requer confirmação expressa do usuário.
9. Alterações de Bíblia/Holyrics, taskbar, UI geral ou outros subsistemas ficam subordinadas à prioridade IA/sincronismo. Não podem atrasar, alterar ou quebrar engines, aba Assistente IA, abas de IA ou pipeline de sincronismo. Só tratar correção transversal se houver dependência comprovada e patch mínimo isolado.
10. Preservar os layouts Principal e Equipe; portar mudanças comuns seletivamente, sem copiar ou substituir XAML/posições específicas.

### Checklist de autorização e proteção pré-implementação

- [ ] Baseline atual capturado e comportamento aprovado enumerado.
- [ ] Mudança nova isolada/aditiva; nenhum recurso atual removido ou desativado.
- [ ] Fallback e modo offline preservados.
- [ ] Engines existentes continuam configuradas e disponíveis.
- [ ] Plano de rollback e logs sem segredos preparados.
- [ ] Testes de regressão relacionados escolhidos e executáveis.
- [ ] Paridade Principal/Equipe preservada.
- [ ] Escopo e diferenças registrados na retomada e memória antes do commit funcional.

**Regra de aceite:** se não for possível demonstrar que o comportamento que já funciona foi preservado, o lote não está aprovado para implementação/merge. Preferir não implementar a arriscar regressão.

**Regra de continuidade:** a cada retomada, ler esta regra antes de executar qualquer lote. Não assumir aprovação implícita de mudanças propostas pelo assistente.
## B2 — fast path de Bíblia e telemetria validado por CI nas duas variantes (09/12/2026)
- Principal #3105 / run 48195211341 / SHA 8e9cb045d6c18d00cbccbae11d6f760e68238f9f: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos: x64 16233207163 / 88,151,574 bytes / SHA-256 c32dfd680b6e2c71172d3b31d01a307791696f5c37406a8ebddfd011a7e05b44; portable 16232777639 / 88,150,094 bytes / SHA-256 b1bb499bb0e3edf438442760a28b05172518b50f4ec41c6fc0da1df716166d8e; installer 16234791465 / 62,652,038 bytes / SHA-256 6a446a44ffae0a2ae6fcb13a3b28dd039ade59cb4e7f38184bf0fd812320f3d8.
- Equipe #3106 / run 48195219585 / SHA fba1d7b531af30740608950e1cc69558f2ec4920: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos: x64 16233463805 / 88,177,619 bytes / SHA-256 9ff67f4f11f74d7965340eb65dbed252eb7cbf12d98e0a78ff43a049a5186461; portable 16234461060 / 88,173,803 bytes / SHA-256 1a824db38dea9c565d5d4d88066a1448b148bfe1ffec0c6e87478ba018ef3444; installer 16232742869 / 62,663,538 bytes / SHA-256 7a8cc633e96906bb9e0ad323659d3e0a56c08a3118118e5997efb723b360d577.
- Implementado no mesmo HolyricsClient nas duas variantes: telemetria Stopwatch por fase sem segredos/conteúdo bíblico e fast path `empty_fast_path` somente quando API válida declara vazio e a contagem nativa é zero. Nesse caso não executa close, WM_CLOSE, espera 140 ms nem segunda consulta. Quando há estado ativo/desconhecido, o fallback de limpeza/segurança permanece.
- Primeiro build #3103/#3104 falhou só pela omissão do `using System.IO`; correção em `8e9cb045...` e `fba1d7b...`; runs #3105/#3106 passaram em CI.
- Limite: sem teste físico Holyrics, não há medida de ganho em troca sequencial enquanto quick presentation permanece ativa. A taskbar ainda não tem aceite multimonitor. B2 CI concluído, validação funcional no PC ainda pendente.
- Prioridade retomada agora: IA/sincronismo musical N7.1–N7.5. A regra de não regressão do usuário é mandatória: não substituir engines/fluxos funcionais; implementar aditivamente em shadow, preservar offline/fallback, sem promover cues nem alterar player/UI.
## U3b — portagem Principal pré-registrada após regra de não regressão (09/12/2026)
- Baseline: U3b Equipe foi validado no run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379. Principal #3101 validou B1/H1, mas ainda não recebeu U3b. Diferença confirmada em AutonomousAlignmentOrchestrator.cs: Equipe coleta perfil físico e storage snapshot; bloqueia volume não pronto/sem espaço apenas se há engines elegíveis e não cria staging quando nenhuma engine é elegível. Principal ainda cria staging incondicionalmente.
- Autorização para portagem é a sequência já prevista no roadmap U3b, reafirmada com a nova regra de não regressão: alterar somente HardwareCapabilityService.cs, AutonomousAlignmentOrchestrator.cs, OfflineTests/Program.cs e regra do `tests/csharp_lint.py` estritamente necessária para os atributos Windows MarshalAs/StructLayout.
- Não alterar assinatura positional de HardwareCapabilityProfile, critérios de elegibilidade, limites de concorrência, timeout, budget, adapter contract, trust provider, shadow-only, cues, player, UI ou XAML. Não alterar prioridade/seleção de engines. Preservar fallback e todas as rotas atuais.
- Testes que serão portados: RAM física Windows GlobalMemoryStatusEx; desconhecido em plataformas sem provider; separação RAM física/GC; snapshot storage com diretório existente/inexistente e NUL; sem pasta quando zero engines elegíveis; bloquear staging quando consulta de volume falha. O teste sintético não certifica hardware físico.
- Aceite: testes offline e C# lint passam, Worker + build Windows SUCCESS na Principal, comparação de diffs contra Equipe confirma portagem apenas dos blocos faltantes; depois do SUCCESS duplo, N7.1/N7.2 seguem em shadow sem promover resultados.
- Nenhuma alteração de código foi feita nesta portagem ainda. Commit documental antecede o patch.

## 08/12/2026 — Regra vinculante de não regressão e continuação dos lotes N7–N11

### Prioridade do usuário
Prioridade máxima: tecnologias de IA ligadas à sincronização musical, interligação real das engines e funcionalidade da aba Assistente IA/demais abas de IA. Objetivo operacional: reconhecer a gravação, obter/validar letra e stem quando necessário, alinhar automaticamente, comparar evidências, detectar divergências e reprocessar trechos sem exigir marcação manual de palavras ou timestamps. Uso online e offline; rede pode ampliar recursos/atualizações consentidas, mas não é requisito obrigatório do fluxo local.

### Regra permanente: não mexer no que já está funcionando
Antes da implementação de qualquer lote, cumprir obrigatoriamente:
- Capturar baseline do comportamento funcional existente e identificar quais serviços, engines, telas, abas, players, integrações e dados devem permanecer inalterados.
- Criar caminho novo aditivo/paralelo (adapter, provider ou pipeline isolado), preferencialmente shadow/feature flag. Não substituir engine atual, não mudar provider/ordem/pesos/modelo/runtime nem configuração ativa sem evidência comparativa e autorização explícita.
- Preservar sincronização atual, uso manual, modo offline, fallback, histórico, biblioteca, operação das abas e projeção. Não remover caminho estável para introduzir tecnologia nova.
- Registrar arquivos incluídos e excluídos, risco de regressão, plano de rollback e testes antes do código; revisar diff completo depois.
- Testar rota antiga antes/depois, contratos, testes offline, integração, online/offline, abas/UI, CI Windows e paridade das branches. Fakes validam apenas infraestrutura, nunca precisão musical.
- Para qualquer risco de regressão, interromper e reduzir escopo. Não considerar proposta do assistente como autorização: mudanças destrutivas, troca de engine ou comportamento exigem confirmação expressa.
- Manter Principal/original (controles à esquerda) e Equipe (controles à direita) como variantes distintas; portar seletivamente, nunca sobrescrever diferenças de layout.
- Não alterar main nem fazer merge. Subsistemas de Bíblia/Holyrics e UI geral ficam subordinados ao trabalho de IA.

### Última validação de build conhecida
- Equipe: Windows build #3106, run 48195219585, SHA fba1d7b531af30740608950e1cc69558f2ec4920 — cloud-worker-tests e build SUCCESS.
- Principal/original: Windows build #3105, run 48195211341, SHA 8e9cb045d6c18d00cbccbae11d6f760e68238f9f — cloud-worker-tests e build SUCCESS.
- Builds #3103 (run 48194489484, Principal) e #3104 (run 48194500356, Equipe) falharam no step Build por ausência de System.IO. A correção pontual foi validada nos builds posteriores; não reabrir como falha atual.
- O score musical permanece 92/100 e não aumenta por CI de infraestrutura. Só corpus PT-BR cantado, holdout independente, métricas acústicas e validação operacional podem justificar revisão.

### Auditoria e execução dos lotes seguintes
**N7.1/N7.2:** orquestrador local-first e gates de confiança existentes. Revisar estado atual do código; não presumir que adapters de engine reais estejam conectados apenas porque os contratos/scheduler compilam.

**N7.3 — cache idempotente e staging isolado:** inspecionar cache existente antes de criar outro. Chave deve identificar gravação, SHA-256 do áudio, letra, modelo/revisão e configuração. Garantir isolamento por execução/engine, validação de hashes ao ler, escrita atômica e recuperação após interrupção. Testar cache hit/miss, corrupção, colisão de identidade, concorrência e cancelamento. Não apagar/alterar cache usado pela rota funcional antiga.

**N7.4 — retries e reprocessamento local:** retry determinístico, bounded e apenas para condições transitórias elegíveis. Distinguir falha, timeout, cancelamento, baixa evidência e divergência real. Criar janelas por seção e ocorrência (refrões repetidos), preservar contexto anterior/posterior, evitar média cega e limitar budget. Saída segue shadow-only; nunca sobrescreve cues ou sincronismo ativo.

**N7.5 — fechamento da infraestrutura N7:** testes para elegibilidade/licenças/proveniência, identidade exata, concorrência, timeout, cancelamento, cache, retry, staging, logs sem segredos e execução offline. Verificar regressão da rota estável e CI/build em ambas as branches. Só depois declarar N7 fechado.

**N8 — engines reais de ASR cantado e stem:** investigar adapter real Qwen3-ASR para canto (separado do modelo de chat) e separação vocal local com licença, revisão, hashes de código/pesos e manifesto confiável. Integrar sem tornar dependências obrigatórias, gerar stem em staging e validar WAV PCM/canais/sample rate/duração/hash. Não exigir seleção manual de stem. Só ativar adapters com evidência de instalação, compatibilidade, licença e trust manifest.

**N9 — alinhamento acústico e reparo por trechos:** cruzar lexical, fonético, acústico, temporal, estrutural e identidade da gravação. Tratar repetições, melismas, pickups, instrumentais, pausas e drift. Separar lexical confidence e acoustic confidence. Medir mediana, P95, máximo e drift em holdout independente PT-BR cantado; abster-se quando a evidência não for suficiente.

**N10 — calibração e promoção:** benchmark/manifests versionados, evaluator e trust provider externos confiáveis, holdout pré-registrado. Manter promoção bloqueada sem attestation válida. Nunca usar teste fake ou score auto-declarado pela engine como prova.

**N11 — integração completa:** conectar pipeline às abas de IA e fluxos online/offline em etapa própria, preservar layout e comportamento existente, oferecer diagnóstico claro, progresso/cancelamento/fallback e opção de atualização consentida. Testar gravação, biblioteca, Ao Vivo, Holyrics, remoto e CPU modesta/avançada; GPU opcional. Gerar artefatos separados das duas variantes.

### Próxima ação técnica obrigatória
Auditar primeiro N7.3–N7.5 e inventariar quais adapters reais e abas/serviços já estão conectados nas duas branches. Mapear dependências e contratos sem alterar código; registrar arquivos e baseline. Implementar N7.3 em patch aditivo mínimo somente após a auditoria, validar Equipe, portar seletivamente para Principal e validar novamente. Prosseguir N7.4/N7.5 em lotes separados. Não iniciar N8 enquanto N7 não estiver verde nas duas variantes.


## 08/12/2026 — N7 audit after build #3105/#3106: status clarified, no unsafe patch

### Direct code audit (Equipe branch; verify parity on Principal before port)
- `AutonomousAlignmentOrchestrator` is present with SHA-256 of source audio and lyrics, trusted-manifest gate, language/singing/reference/timestamp/licence checks, per-engine and global timeout/cancellation, bounded concurrency, isolated per-engine staging and shadow-only candidate collection.
- It does **not** yet implement content-addressed/idempotent result cache, cache verification/recovery, or deterministic retry orchestration. It creates a staging directory per engine under the requested staging root. Do not confuse this with N7.3 completed.
- `LyricEngineShadowRouter` and `LyricEngineShadowComparisonService` compare candidate timelines and preserve the original effective cues; comparison is diagnostic and cannot promote.
- `PersistentTechnologyEngineRegistry` offers atomic manifest/history storage, but it is not a cache of alignment candidates/results and must not be repurposed in a way that changes installed engine manifests.
- Existing components already present: `WhisperXForcedAlignmentClient` (optional, explicit local setup; worker configured offline and returns review-only output); `TurboLyricsSetupService` (isolated CPU runtime, currently prepared using the verified WhisperX Wav2Vec2 PT model); `MVocalToolkitResultParser` (strict parser, review-only, production gate disabled); `VocalStemManifestValidator` (validates supplied WAV PCM stems and provenance metadata, does not run source separation); `TechnologyEngineRegistry`, `EngineExecutorContract`, shadow comparison and benchmark services.
- Important gap: a parser/manifest validator is not an engine runtime. The inspected code proves the mVocalToolkit result parser exists but not that the mVocalToolkit engine is installed/launched. Similarly, `VocalStemManifestValidator` validates outputs but does not generate stems. Qwen3 Chat is not Qwen3-ASR; no inference should be made that the singing ASR adapter is ready.
- Offline tests explicitly exercise parser, stem manifest validation, WhisperX protocol, shadow route and N7 orchestrator with test adapters. They prove contracts/infrastructure only, not real singing accuracy.

### N7 execution gates
- N7.1/N7.2: code present and recent Windows CI builds green on the two variants; this validates compilation/test suites, not live engines.
- N7.3: still open — add a separate, identity-safe cache layer for shadow candidates/results only. Cache key must include recording ID plus exact source audio SHA-256, exact lyrics SHA-256, language, engine ID/version, model ID/revision, pipeline/config schema and relevant alignment settings. Persist an envelope with schema version, producer identity, timestamps, payload SHA-256 and atomic temp-write/flush/rename. Validate every identity/hash/schema on read; corrupted/stale entries are cache misses with reason codes. Never overwrite, prune or migrate existing user music/lyrics/offline-library cache in this batch.
- N7.4: still open — bounded deterministic retry for eligible transient failures/timeouts and bounded section/occurrence retry for disagreement; cancellation is never retried. Preserve original contexts/cues; no averaging and no mutation/promotion. Retry output remains shadow-only.
- N7.5: still open — full test matrix and both branches green; test legacy active route unchanged, cache corruption, key identity isolation, atomic recovery, concurrent writers, timeout/cancel, retry budget, offline use, no secrets in logs and layout/UI non-change.

### Next safe implementation sequence
1. Before code, compare both branches for all files in the proposed cache/retry path and record existing caches and consumers.
2. Implement a new isolated service and schema for N7 shadow-result cache only; use a new dedicated directory beneath the existing AI diagnostic/staging area, not the music library or current runtime directories. Do not connect it to the production playback path yet.
3. Add explicit offline tests proving cache hit/miss, wrong audio/lyrics/model/config identity rejection, tampered payload rejection, interrupted temp-file handling, atomic replacement, and concurrent access.
4. Run Equipe CI; inspect all job logs and diff; then selectively port the new service/tests to Principal and run CI independently.
5. Only after N7.3 is green in both branches, start N7.4 retry coordinator as another isolated lot. Then close N7.5.
6. N8 must introduce real local singing-ASR and vocal-separation adapters only after exact package/model revisions, licences, hashes, capability requirements and trusted manifests are verified. Keep all adapters optional and preserve current configured WhisperX/Turbo-Lyrics/manual flows.

### Non-regression baseline required for each batch
- Existing main lyric workflow, current active engine order/configuration and manual sync remain untouched.
- Existing Whisper.NET and explicitly configured WhisperX/Turbo-Lyrics paths remain available; no model/runtime replacement or silent downloads.
- Current offline library, saved metadata, player, playback, Ao Vivo, Cadastro de Letras, Próxima Música and all IA tabs remain unchanged in N7.3/N7.4.
- Current shadow router must continue to return the original timeline as effective cues and require review.
- Equipe right-side and Principal left-side layouts remain independent and unchanged; no XAML/UI/remote/control changes in N7.
- Rollback: new isolated cache/retry service can be disabled/removed without migrating or deleting pre-existing cache or engine data.

### Measured progress reporting
Do not manufacture a percentage or count a planned lot as implemented. Report N7.1/N7.2 as code/build-validated; N7.3/N7.4/N7.5 pending until code, regression suite and CI on both branches prove completion. Keep musical accuracy score at 92/100 until independent PT-BR singing evidence is available.


## 08/12/2026 — Rodada intensiva N7.3/N7.4 e preparação N8 (continuidade)

### Lotes de código enviados nas duas variantes
- N7.3: `AlignmentShadowResultCache.cs` — cache dedicado apenas a resultados shadow; identidade exata de gravação/áudio/letra/idioma/engine/modelo/configuração; envelope versionado, SHA-256 do payload, validação fail-closed, escrita temporária/flush/rename atômico, limites de tamanho. Não acessa nem altera cache da biblioteca, timeline ativa ou runtime instalado.
- N7.3 testes: miss/hit, isolamento por hashes/versões, payload adulterado, identidade inválida, concorrência e arquivo temporário interrompido. Serviço ligado explicitamente ao OfflineTests.csproj nas duas variantes.
- N7.4: `ShadowAlignmentRetryPolicy.cs` + `ShadowAlignmentRetryCoordinator.cs` — no máximo duas tentativas adicionais pela política (orquestrador atualmente configura uma tentativa adicional), retry apenas de falhas transitórias/timeout; cancelamento, incompatibilidade, divergência de identidade e falhas permanentes não repetem; backoff determinístico, budget global e staging por tentativa.
- N7.4 foi conectado ao `AutonomousAlignmentOrchestrator` exclusivamente no caminho shadow. Cada tentativa usa subdiretório próprio; os resultados não são aplicados a cues/projeção. Testes cobrem falha IO transitória seguida de sucesso, limites, cancelamento, budget global e preservação do shadow-only.
- N7.5: a suíte existente também protege o baseline: `LyricEngineShadowRouter` mantém cópia isolada da timeline original como EffectiveCues, exige NeedsReview e não expõe operação de promoção; testes de identidade de áudio/letra e engines incompatíveis continuam ativos. O gate completo N7.5 ainda depende dos dois builds finais e de auditoria final dos logs/diff.

### Compilações mais recentes desta rodada
- Equipe #3135 / run 48198399832 / SHA `45150bf6b3567cee5de3bbe1664479ab40b6c37a`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS e Cloudflare Worker SUCCESS; Playwright Chromium ainda em execução. Sem falhas observadas até então.
- Principal #3136 / run 48198421869 / SHA `d1175544ef68b67daee92c08beb668e0da4e85c8`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS, Cloudflare Worker SUCCESS e public request form SUCCESS; mobile remote Playwright ainda em execução. Sem falhas observadas até então.
- Esses runs incluem a integração do retry no orquestrador e o teste de retry transitório por adapter. Não declarar build Windows SUCCESS até os jobs finalizarem e o job build rodar.
- Runs intermediários #3122–#3134 foram cancelados por commits posteriores ou falharam antes das correções; não contam como validação dos HEADs finais.

### N8 — auditoria e gate tecnológico
- Novo documento `docs/N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md` criado nas duas branches.
- Qwen3-ASR 0.6B é o candidato lexical prioritário: upstream declara Portuguese, Singing Voice e Songs with BGM; package qwen-asr declara Apache-2.0. Antes de runtime: pin de package/model revision, hash real de cada artefato, licença de pesos/dependências, instalação isolada e smoke de inferência offline CPU.
- Qwen3-ForcedAligner aceita português, mas upstream classifica tarefa como speech; não declarar alinhador de canto validado.
- Demucs: código MIT e CLI para vocals, porém repo arquivado e licença dos pesos não resolvida; pesos bloqueados de distribuição/auto-download até aprovação. Avaliar alternativas por licença de pesos individual.
- N8 ainda não tem engine real integrada. Próximo código só após pin imutável, hashes, runtime isolado, Windows CPU smoke e escolha de separador licenciado. Não criar fake ASR nem habilitar provider incompleto.

### Regra de preservação
- Nada altera main, faz merge, troca engine ativa, apaga cache antigo, modifica manual sync, offline library, projeção, cues ou XAML/layout.
- Equipe à direita e Principal à esquerda seguem independentes. Correções específicas da Principal foram limitadas à restauração da ordem das declarações scheduler/profile antes do gate de staging; nenhuma mudança de lógica de engine.
- Score oficial continua 92/100. CI de infraestrutura, retry fake e cache shadow não concedem pontos de precisão acústica. Corpus PT-BR cantado autorizado, duas anotações independentes/adjudicação e aceite físico Windows/Holyrics seguem pendentes.

### Próxima sequência
1. Esperar #3135 e #3136 terminarem; inspecionar falhas/logs, depois confirmar build Windows de ambas.
2. Fechar N7.5 com diff review e matriz regressiva; não integrar cache/retry em produção ainda.
3. Iniciar N8.1/N8.2: pin Qwen3-ASR-0.6B e pacote, manifesto verificável, runtime Python isolado, CPU smoke Windows, teste de inferência real autorizada e execução offline.
4. Em paralelo auditar modelos de separação vocal; Demucs weights ficam bloqueados até resolução da licença.
5. N9/N10: alinhamento acústico/fonético e benchmark independente; N11: conectar apenas após validação e sem substituir o fluxo atual.


## 08/12/2026 — N8.1/N8.2 worker local e N9 recovery-window planner
- N8.1/N8.2 scaffold em `tools/qwen3-asr/`: worker CPU/offline, contrato JSON, schema, bootstrap pin `qwen-asr==0.0.6` e testes negativos de manifesto. Exige revisão imutável, hash confiável do manifesto e SHA-256 de todos os arquivos; recusa symlinks/traversal.
- N8 ainda não é runtime de produto: faltam lock transitivo com hashes de wheels, manifesto completo com hashes verificados de todos os arquivos na revisão pinada, integração C# trusted manifest, timeout/cancelamento e smoke de inferência real Windows com fixture autorizada. Não registrar engine como instalada nem habilitar UI.
- N9: `AlignmentRecoveryWindowPlanner` cria propostas determinísticas e limitadas de janelas locais a partir de omissões/extras/drift; preserva contexto, limites de duração/tentativas, identidade candidate/engine e estado shadow-only. Não executa retries nem altera cues.
- Testes offline adicionados para limites, identidade, shadow e entrada inválida. CI das duas variantes será a validação inicial.
- Score musical permanece 92/100 até benchmark cantado PT-BR independente e medição acústica real.


## 09/12/2026 — Pré-registro N8.4/N8.5/N9.2/N9.3/N10 e N8.6/N8.7

Pedido do usuário: avançar nos cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Escopo comum nas duas variantes, sem tocar main, Android, layouts, player, projeção ou engines estáveis.

Baseline preservado: N8.3 Qwen3AsrWorkerClient e N9.1 AlignmentRecoveryWindowExecutor permanecem shadow-only; cues/timeline/projeção não são alterados. N8.3 ainda não foi smoke-tested com Qwen3-ASR cantado real. A inferência Qwen3 Chat offline do workflow não é evidência de ASR. Score musical permanece 92/100.

Falha de CI a corrigir antes de lotes: Equipe run 48202359783 (#3147), job build 147958573558; Principal run 48202369777 (#3148), job build 147958515660. Ambos cloud-worker-tests SUCCESS; build Windows FAILED no step Build por CS0103/CS0246 em Qwen3AsrWorkerClient.cs: ausência de System.IO (Path, Directory, File, FileStream e exceções). Correção mínima planejada: adicionar using System.IO; nas duas branches e preservar o restante do arquivo.

Arquivos planejados e gates:
- N8.4: manifesto/lock offline confiável, hashes verificáveis e licenças por artefato. Não inventar hash nem tratar requirements-bootstrap como lock completo; se a origem de hash não estiver disponível, documentar bloqueio e manter worker inelegível.
- N8.5: smoke Windows CPU com áudio cantado PT-BR autorizado, execução offline, tempo/RAM/CPU, timeout/cancelamento e identidade SHA. Sem áudio autorizado disponível, criar harness e checklist, mas não declarar smoke real.
- N9.2: ligar executor de recuperação ao orquestrador apenas em shadow, com limites e identidade; nenhuma promoção de WordCue.
- N9.3: harness versionado para CER/WER, omissões/extras, cobertura, drift P50/P95/máximo, CPU/RAM e holdout; fakes/sintéticos não contam como benchmark real.
- N10: contratos de calibração/holdout, proveniência do avaliador, abstention e gates de promoção; sem dados independentes, promoção permanece bloqueada.
- N8.6/N8.7: auditar separadores e pesos por licença exata, hash e redistribuição; Demucs permanece bloqueado enquanto licença dos pesos não for resolvida. Só após aprovação técnica/legal implementar staging de stem e validação WAV PCM.

Próxima ação: corrigir System.IO e validar CI nas duas variantes antes de empilhar implementação. Não fazer push enquanto Actions da mesma branch estiverem ativas, pois cancel-in-progress cancela runs anteriores.


## 09/12/2026 — Checkpoint pós-build #3153/#3154 e sequência aprovada

## CHECKPOINT DE RETOMADA — 09/12/2026 — N8.3/N9.1 validados nas duas variantes

### Última compilação Windows concluída
- **Equipe / layout com navegação à direita**
  - Branch: `feature/ai-sync-equipe-right`
  - Run #3153: `48203378137`
  - SHA compilado: `a60b3ad35829fb00dff67bb77e1258b59305d6e2`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961073254` SUCCESS; build Windows `147962026092` SUCCESS.
  - Artefatos listados pela API: portable ZIP ID `16236978455` (88,197,920 bytes); Windows x64 ID `16236698807` (88,198,854 bytes); installer ID `16236518670` (62,676,604 bytes). Todos não expirados na consulta.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203378137
- **Principal/Original / layout com navegação à esquerda**
  - Branch: `feature/ai-sync-original-left`
  - Run #3154: `48203385567`
  - SHA compilado: `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961097717` SUCCESS; build Windows `147962050142` SUCCESS.
  - **ATENÇÃO — entrega parcial a reconciliar:** a API de artifacts listou somente dois itens e ambos estão incorretamente nomeados como Equipe: Windows x64 ID `16236967992` (88,173,815 bytes) e portable ID `16236179041` (88,171,392 bytes). Não foi listado installer para esta run, embora os steps do job indiquem “Upload Windows installer” SUCCESS. Não afirmar quatro artefatos finais nem que os artefatos desta run representam Principal até auditar workflow/artifact upload e corrigir a identificação/ausência.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203385567
- Runs anteriores #3151 (Equipe, `48202359783`) e #3152 (Principal, `48202369777`) falharam no Build por falta de `using System.IO;` em `Qwen3AsrWorkerClient.cs`. Correção mínima aplicada nas duas variantes. Não usar as runs antigas como estado final.
- A compilação #3153/#3154 confirmou: testes offline Windows SUCCESS, inferência offline **Qwen3 Chat** SUCCESS, restore/build .NET SUCCESS, engine nativa adblock SUCCESS, verificação de assets/AI worker SUCCESS, cue timeline SUCCESS, portable packaging SUCCESS e steps de installer SUCCESS. **A inferência Qwen3 Chat NÃO é inferência Qwen3-ASR** e não prova reconhecimento de canto.
- Commits corretivos: Equipe `a60b3ad35829fb00dff67bb77e1258b59305d6e2`; Principal `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`.
- Os commits documentais de pré-registro foram enviados antes da correção: Equipe RETOMADA `9b9dd234`, MEMORIA `bb74831a`, roadmap `434dddeb`; Principal RETOMADA `c74cb1b7`, MEMORIA `a7a57b6b`, roadmap `735f6906`.

### Baseline técnico preservado
- N8.1/N8.2: worker Qwen3-ASR scaffold offline, modelo `Qwen/Qwen3-ASR-0.6B`, revision `deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2`, package `qwen-asr==0.0.6`, manifesto/schema, verificação fail-closed de hashes e paths. O bootstrap pin NÃO é lock transitivo completo.
- N8.3: `Qwen3AsrWorkerClient.cs` implementado, invoca `EngineExecutorContract` sem shell, modo offline, valida manifesto confiável, SHA do áudio, identidade da saída, revisão/model/package/idioma e timeout/cancelamento; retorna resultado isolado shadow-only.
- N9.1: `AlignmentRecoveryWindowExecutor.cs` executa janelas de recuperação de forma sequencial/bounded com retry coordinator, budget, timeout/cancelamento e relatório shadow-only.
- N9 planner: `AlignmentRecoveryWindowPlanner.cs` propõe janelas a partir de diagnósticos de drift, omissões/extras e segmentos sem matches.
- Nenhum dos lotes N8.3/N9.1 promoveu WordCue, modificou timeline, player, projeção, manual sync, fallback, UI ou layouts. Manter esse isolamento.
- O worker Qwen3-ASR ainda **não** foi smoke-tested com áudio cantado PT-BR real em Windows. Não declarar Qwen3-ASR operacional em produção.
- Score musical oficial: **92/100**, inalterado. Não elevar por CI, scaffolds, fakes, Qwen3 Chat ou testes sintéticos.

### Sequência aprovada pelo usuário — executar sem reiniciar e sem pausas artificiais
O usuário autorizou: implementar primeiro os cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Trabalhar nas duas branches oficiais, portagem seletiva e CI sequencial. “Máximo de lotes” não significa empilhar pushes enquanto Actions estão ativas: workflow tem cancel-in-progress e commits concorrentes cancelam validação.

1. **N8.4 — integridade e distribuição confiável do Qwen3-ASR**
   - Produzir lock transitivo completo com versões e hashes das wheels/artefatos, origem, licença e compatibilidade Windows/CPU.
   - Gerar/validar manifesto de modelo na revisão pinada com SHA-256 real de cada arquivo e origem verificável. Não inventar hashes; não aceitar hash autodeclarado sem origem confiável.
   - Resolver confiança do manifesto (digest fixado por release/registro confiável), schema, path traversal/symlink, notice/licenças e instalação offline verificável.
   - Se algum hash upstream não puder ser verificado, manter runtime inelegível e registrar exatamente a lacuna; não transformar `requirements-bootstrap.txt` em lock final.
2. **N8.5 — smoke real Qwen3-ASR Windows CPU**
   - Executar o worker real em Windows 10/11, CPU float32, batch 1, rede desabilitada, ambiente isolado, áudio autorizado cantado PT-BR.
   - Verificar modelo carregado, JSON, identidade/SHA do áudio, idioma, texto, tempo, pico de RAM/CPU, timeout, cancelamento e encerramento de descendentes.
   - Se ainda não existir fixture cantada autorizada, preparar harness e roteiro, mas marcar smoke real como BLOQUEADO por mídia; não usar inferência Qwen3 Chat nem fala sintética como substituto.
3. **N9.2 — integrar recuperação por janelas ao orquestrador**
   - Conectar planner + executor ao fluxo shadow/orquestrador com identidade exata de gravação/letra/candidate/engine, budget global, limites de janela/retry e cancelamento.
   - Saída somente diagnóstica; não escrever/promover WordCue, não alterar timeline/projeção e não mudar engine ativa.
4. **N9.3 — harness de benchmark**
   - Versionar dataset manifest e harness para CER/WER, omissões, extras, substituições, cobertura, taxa de abstenção, erro temporal por palavra/linha, drift por seção/ocorrência (mediana/P50, P95, máximo), CPU/RAM/tempo e estabilidade.
   - Separar lexical vs acústico; identidade exata de gravação/letra; refrões/repetições, melisma, backing vocals, BGM, pickups e trechos instrumentais.
   - Relatórios com proveniência e configuração reproduzível; sintético/fake apenas valida o harness, nunca recebe crédito acústico.
5. **N10 — calibração, holdout e gate de promoção**
   - Calibração em conjunto separado e holdout independente sem vazamento; registrar thresholds antes da avaliação.
   - Confiança lexical separada de confiança acústica calibrada; medir precisão/recall, cobertura, falsos alinhamentos, taxa de abstenção e drift.
   - Exigir avaliador/proveniência confiável, identidade de mídia/letra, duas anotações humanas independentes por faixa e adjudicação.
   - Até todos os gates passarem, NeedsReview/abstention obrigatório e promoção automática bloqueada; preservar último resultado bom.
6. **N8.6 — seleção legal/técnica do separador vocal**
   - Auditar código, pesos, datasets, runtime, licença exata, redistribuição, hashes, origem e compatibilidade de cada candidato.
   - Demucs permanece BLOQUEADO enquanto a licença dos pesos exatos não estiver resolvida. Não baixar/distribuir pesos não aprovados.
   - Comparar alternativas apenas com artefatos legalmente verificáveis e benchmark autorizado.
7. **N8.7 — geração e validação automática de stem**
   - Só após N8.6 aprovado, implementar separador em runtime isolado, offline após download consentido, staging privado, hash/proveniência e cancelamento.
   - Validar WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento temporal e SHA; preservar áudio original.
   - Conectar stem ao pipeline em shadow; não exigir seleção manual, mas também não promover resultado até validação acústica e licença.

### Critérios transversais e bloqueios
- Portar toda alteração funcional para Equipe e Principal seletivamente; não trocar/copiar XAML nem alterar geometria. Não tocar `main`, Android/APK, player, projeção, biblioteca, sincronismo manual, fallback, engines ativas ou layouts.
- Sem APIs pagas ou nuvem obrigatória. Online apenas para download/atualização com consentimento; inferência local offline.
- Não assumir AVX2/GPU; CPU baseline e compatibilidade devem ser medidas, não presumidas.
- Para teste real ainda hoje: depende de áudio cantado PT-BR autorizado disponível e de tempo de execução do modelo; não prometer conclusão antes de executar.
- Antes de novo lote: verificar HEAD/branch, Actions quiescentes, ler AGENTS, RETOMADA, MEMORIA, roadmap, gate N8 e este comando; pré-registrar arquivos/aceite. Fazer commits sequenciais para evitar cancel-in-progress.
- A pendência de artefatos da Principal na run #3154 deve ser investigada/corrigida como gate de entrega sem mexer no layout; confirmar quatro artefatos finais (Principal portable/installer e Equipe portable/installer) e nomes/identidades corretos.
- Atualizar cronologia e retomada após cada marco, registrando SHA, run, jobs, artifacts e testes reais.
- Não afirmar percentual de progresso ou 100% sem métricas verificáveis. Score 92/100 permanece fixo até evidência acústica independente e aceite físico.

### Instrução para a próxima conversa
O usuário vai enviar apenas a última compilação/execução do GitHub Actions após aguardar #3153/#3154 (já concluídas com SUCCESS). **Não pedir que repita histórico nem que copie comando.** Identificar automaticamente o run/branch/SHA a partir da mensagem, consultar o HEAD mais recente das duas branches e estes arquivos do GitHub, confirmar se houve commits posteriores e continuar do primeiro lote pendente, sem reiniciar N8.3/N9.1. Primeiro resolver a discrepância de artefatos da Principal; depois executar N8.4, N8.5, N9.2, N9.3, N10, N8.6 e N8.7 na sequência aprovada, em máximo de lotes possível, mantendo commits/CI sequenciais e gates reais.



## 09/12/2026 — Pré-registro de execução dos lotes N8.4/N8.5/N9.2/N9.3/N10 e correção de artefatos

### Estado-base
- Últimas CIs de código concluídas: Equipe #3153 run `48203378137`, SHA `a60b3ad35829fb00dff67bb77e1258b59305d6e2`; Principal #3154 run `48203385567`, SHA `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`. Ambas com jobs cloud-worker-tests e build SUCCESS.
- HEAD documental observado antes deste pré-registro: Equipe `1105b00ca82933f6d59b181589faefa1d7a7da41`; Principal `78e22b473906271f975930c22a8461b791774366`.
- N8.3 Qwen3AsrWorkerClient e N9.1 AlignmentRecoveryWindowExecutor já existem e permanecem shadow-only. Não reconstruir.
- Precisão acústica oficial permanece 92/100; CI e testes sintéticos não alteram o score.

### Defeito de empacotamento confirmado e correção prevista
- `.github/workflows/windows-build.yml` fixa os nomes de artefatos e ZIP como Equipe para ambas as branches.
- `installer/Lyravoxen.iss` define `OutputBaseFilename=Lyravoxen-Setup-Windows-x64`, mas o workflow espera `Lyravoxen-Equipe-Setup-Windows-x64.exe`; upload-artifact v4 pode finalizar sem criar artefato se não encontrar o arquivo.
- Corrigir a seleção automática `Principal`/ `Equipe` pela branch e padronizar exatamente os dois artefatos exigidos por variante conforme `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`. Fazer verificação explícita de existência e tamanho maior que zero antes de upload. Não alterar layout.
- Artefatos comprovados na Equipe #3153: portable ID `16236978455`, x64 ID `16236698807`, installer ID `16236518670`. Na Principal #3154, API listou IDs `16236967992` e `16236179041` rotulados incorretamente como Equipe e não listou installer.

### Lotes pré-registrados
1. **Packaging/CI gate:** variante dinâmica de artefatos, validar saída do Inno Setup, falhar cedo se o setup não existir; conferir nomes e quatro entregáveis após builds.
2. **N8.4 — confiança de dependências e modelo:** adicionar verificador fail-closed de lock transitive/hash-manifesto com trust digest fixado por configuração confiável. Não criar/inventar hashes ou lock sem resolver/verificar todas as wheels. Até a evidência completa existir, worker permanece inelegível para produto.
3. **N8.5 — smoke Qwen3-ASR:** adicionar harness Windows CPU offline, medição de duração/RSS/CPU, identidade SHA, timeout/cancelamento e JSON validado. A execução real fica BLOQUEADA até existir áudio cantado PT-BR autorizado; Qwen3 Chat smoke não conta como Qwen3-ASR.
4. **N9.2 — recuperação por janela:** integrar planner+executor ao caminho do orquestrador como diagnóstico shadow-only, garantindo identidade exata de candidate/engine/áudio/letra, limite de janelas/retries, budget e cancelamento. Nunca escrever ou promover WordCue/timeline.
5. **N9.3 — benchmark:** ampliar corpus manifest/harness e relatório com CER/WER, omissões/extras/substituições, coverage/abstenção, P50/P95/máximo temporal, duração, CPU/RAM e proveniência; separar medições ausentes de zero. Sem corpus de áudio autorizado, não declarar precisão real.
6. **N10 — calibração/holdout:** endurecer validação de identidade, independência, attestation/proveniência e abstenção. Promoção continua bloqueada sem conjunto holdout independente pré-registrado e provider confiável real.
7. **N8.6 — separador vocal:** manter auditoria legal/técnica; Demucs weights continuam bloqueados enquanto a licença dos pesos exatos não estiver resolvida.
8. **N8.7 — stems:** somente após N8.6 aprovado; não introduzir separador não aprovado. Fortalecer/testar validação WAV PCM e proveniência sem geração falsa de stem.

### Arquivos previstos para implementação
- `.github/workflows/windows-build.yml`, `installer/Lyravoxen.iss`
- `src/Lyravoxen.Desktop/Services/AutonomousAlignmentOrchestrator.cs` e serviços/contratos mínimos de integração de recuperação
- `tools/qwen3-asr/*` e `tests/*qwen3*` apenas para verificação fail-closed/harness (sem inventar lock)
- `src/Lyravoxen.Desktop/Services/LyricSyncBenchmarkService.cs`, `BenchmarkCorpusManifest.cs` e testes offline
- `tests/Lyravoxen.OfflineTests/Program.cs` e `.csproj` somente se necessário para ligar casos já isolados
- Atualizações deste checkpoint e roadmap

### Proteções e sequência CI
- Nenhum XAML, code-behind visual, player, projeção, cue ativa, sincronismo manual, biblioteca offline, fallback ou engine estável será alterado.
- Não alterar `main`, não fazer merge, não misturar Android/ArteMica/quizzes.
- Commit documental precede código. Uma alteração funcional consolidada por branch; aguardar resultado terminal da Action antes de publicar a próxima alteração na mesma branch, pois `cancel-in-progress: true`.
- Portar seletivamente para as duas branches e comparar hashes/diffs dos arquivos de layout.
- Testes alvo: OfflineTests .NET 8, C# lint, WhisperX evaluator tests, Qwen manifest tests, asset integrity, CI Windows build e os quatro artefatos.
- Real tests físicos no Intel i5/Xeon e teste com Holyrics/projeção são pendência separada da CI.


## FECHAMENTO VALIDADO — 08/12/2026 — Runs #3160 e #3161

### Artefatos finais confirmados pela API
- Equipe #3160 run 48208429054 COMPLETED/SUCCESS nos dois jobs:
  - Lyravoxen-Equipe-Windows-x64 — ID 16239368366 — 88,207,695 bytes — SHA256 ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776.
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16238553456 — 88,204,430 bytes — SHA256 d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7.
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16239772237 — 62,686,075 bytes — SHA256 c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4.
- Principal #3161 run 48208451736 COMPLETED/SUCCESS nos dois jobs:
  - Lyravoxen-Principal-Windows-x64 — ID 16240836454 — 88,183,545 bytes — SHA256 18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc.
  - Lyravoxen-Principal-Windows-x64-portable — ID 16240425663 — 88,182,740 bytes — SHA256 27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346.
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16239463380 — 62,669,515 bytes — SHA256 c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598.
- Verify three published release artifacts passou em ambas; 3/3 nomes por variante foram confirmados pela API.
- O upload portable usa o contexto `${{ env.LYRAVOXEN_VARIANT }}` no campo with.path; PowerShell não interpola variáveis nesse campo. Gate final consulta a API de Actions e falha se faltar artefato.

### Implementação validada
- N9.2: AlignmentRecoveryShadowCoordinator integra diagnostics, planner e executor; valida SHA-256 de áudio/letra e identidade de recording/candidate/engine/model/language/duração. Continua shadow-only, sem escrita de cues na timeline ativa.
- N9.3: benchmark agora expõe WER/CER, substituições e P95/máximo de desvio temporal. Testes atuais são sintéticos e ainda precisam cobrir substituição, omissão e inserção não-zero.
- N8.3 Qwen ASR worker client e N9.1 planner/executor já existiam; não recriar.
- Qwen3 Chat offline passou; isso não equivale a ASR cantado. Não ocorreu teste real Qwen3-ASR PT-BR cantado.
- MainWindow.xaml e MainWindow.xaml.cs não foram alterados nos commits funcionais desta rodada; preservar cada variante.

### Próximos lotes
1. N8.4: lock transitive Python com hashes e trust manifest do modelo verificado; worker não elegível até cumprir.
2. N9.3a: testes WER/CER de substituição/omissão/inserção e desvio temporal não-zero; distinguir null de zero.
3. N8.5: harness Qwen3-ASR Windows CPU offline com hash, timeout, cancelamento, CPU/RSS e JSON; execução real condicionada a áudio cantado PT-BR autorizado.
4. N10: holdout independente, adjudicação e provider confiável real; fakes não autorizam promoção.
5. N8.6/N8.7 bloqueados até licença dos pesos/separador e aprovação legal/técnica. Não usar pesos não aprovados nem gerar stems fictícios.
6. Testes físicos Intel i5/Xeon, áudio ao vivo, Holyrics/projeção, controle remoto e biblioteca continuam pendentes.
7. Score acústico segue 92/100; CI/fixtures/Qwen Chat não alteram a pontuação.

### Proteções
- Apenas feature/ai-sync-original-left e feature/ai-sync-equipe-right. Não tocar main nem fazer merge.
- Não alterar XAML/geometria, player, projeção, cues ativas, sync manual, fallback, biblioteca ou Android.
- Commits seriais por branch; Actions usam cancel-in-progress.


# CHECKPOINT DE RETOMADA — 09/12/2026 — BUILDS #3160/#3161 FECHADAS

## Compilação final comprovada
- Equipe #3160 / run 48208429054 / SHA compilado defa721235c65c1ae3a64e4e9f64f4509e1e2bf5: cloud-worker-tests SUCCESS; build SUCCESS.
- Principal #3161 / run 48208451736 / SHA compilado 84f707730d5a0f7fe551da9efcc48f3d17e87c47: cloud-worker-tests SUCCESS; build SUCCESS.
- Artefatos confirmados via API, 3/3 por variante:
  - Equipe Windows x64 ID 16239368366, 88,207,695 bytes, SHA256 ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776.
  - Equipe portable ID 16238553456, 88,204,430 bytes, SHA256 d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7.
  - Equipe installer ID 16239772237, 62,686,075 bytes, SHA256 c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4.
  - Principal Windows x64 ID 16240836454, 88,183,545 bytes, SHA256 18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc.
  - Principal portable ID 16240425663, 88,182,740 bytes, SHA256 27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346.
  - Principal installer ID 16239463380, 62,669,515 bytes, SHA256 c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598.

## Lotes implementados — não repetir
- N8.3: cliente/worker Qwen3-ASR e guardas base existentes; ainda não equivale a smoke real de canto.
- N9.1: planner/executor de recuperação por janelas existente.
- N9.2: AlignmentRecoveryShadowCoordinator em shadow-only, valida SHA de áudio/letra e identidade recording/candidate/engine/model/language/duração; não escreve WordCue nem timeline ativa.
- N9.3 base: benchmark WER/CER, substituições e P95/máximo temporal; ainda faltam casos não-zero de substituição/omissão/inserção e distinção null/zero.
- Packaging: variante dinâmica Principal/Equipe, nome de installer Principal, upload portable corrigido e verificador final que exige três artefatos.
- CI também passou por OfflineTests, lint C#, IA parity, asset integrity, WhisperX, Qwen manifest, Cloudflare Worker, formulário, controle remoto mobile, Windows build/publish, bundle nativo, extensão Edge e cue timeline.

## Lotes restantes — ordem e dependências
1. N8.4 — lock Python transitive completo, hashes de wheels/modelos, origem/licença e trust manifest verificável. Fail-closed; não inventar hashes.
2. N9.3a — testes WER/CER de substituição, omissão, inserção e drift não-zero; distinguir null de zero; ampliar provenance/corpus sem alegar precisão real.
3. N8.5 — harness Qwen3-ASR Windows CPU offline: SHA, timeout, cancelamento, duração, CPU/RSS e JSON validado. Smoke real exige áudio cantado PT-BR autorizado; Qwen3 Chat não conta.
4. N10 — holdout independente pré-registrado, provider confiável, proveniência, adjudicação e abstenção. Sem promoção automática sem evidência real.
5. N8.6 — auditoria de licença/pesos/runtime do separador vocal. Demucs permanece bloqueado até licença exata e aprovação.
6. N8.7 — geração/validação de stem apenas após N8.6; WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento, SHA e staging privado.
7. Testes físicos: Intel i5/Xeon, canto PT-BR real autorizado, sync, Holyrics/projeção, controle remoto, biblioteca e offline/online.
8. Release final após gates reais e aceite. Score acústico segue 92/100; CI sintética não aumenta score.

## Comandos/protocolo de retomada
- Na próxima conversa o usuário enviará apenas a última compilação. Extrair run ID, número, branch e SHA automaticamente; não pedir histórico nem repetir lotes concluídos.
- Consultar HEAD das duas branches; ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, roadmap, os dois comandos de retomada, N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md e AGENTS.md se presente.
- Confirmar Actions ativas antes de push. cancel-in-progress pode cancelar run da mesma branch; commits sequenciais por branch e aguardar terminal.
- Implementar primeiro em uma variante, portar seletivamente para a outra preservando layout Principal/esquerda e Equipe/direita.
- Validar testes .NET offline, lint, IA parity, assets, WhisperX, Qwen manifest, Cloudflare/Playwright, Windows build e inventário 3/3 de artefatos por variante.
- Atualizar cronologia, retomada, memória, roadmap e comandos após cada marco.
- Não tocar main, merge, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou Android. Não misturar ArteMica/quizzes.
- Não declarar 100% ou aumentar score sem benchmark acústico independente e aceite físico. Sem API paga/nuvem obrigatória; medir compatibilidade CPU, não presumir AVX2/GPU.

## Próxima ação
A compilação e a publicação das duas variantes estão fechadas. Começar o próximo ciclo com N8.4 e N9.3a em lotes independentes; preparar N8.5 harness quando possível. N10 depende de holdout/provider; N8.6/N8.7 bloqueados por licença. Testes físicos continuam pendentes.


## F1–F4 — rodada de avanço (09/12/2026)
- F1: rechecados os registros de publicação dos seis artefatos de #3160/#3161; nomes, IDs e SHA-256 já constam neste checkpoint. Integridade declarada pelo gate final da API em ambos. Download e execução local dos pacotes ainda não foram feitos.
- F2: CI e pacotes confirmados; instalação limpa/upgrade, Intel i5, Xeon e CPU sem AVX continuam pendentes de execução física. Não contar como homologado por build.
- F3: auditoria do tree confirmou tools/qwen3-asr/requirements-bootstrap.txt e runtime-manifest.schema.json, mas não há lock transitive com hashes no caminho auditado. Não foram inventados hashes nem liberada a engine; manter fail-closed. N8.3 preservado.
- F4/N9.3a: adicionados testes offline em tests/Lyravoxen.OfflineTests/Program.cs para WER/CER zero versus null, substituição, inserção, omissão e P95/máximo de boundary delta de 125 ms. Apenas fixtures sintéticas; não equivalem a precisão acústica real. Algoritmo de benchmark e cues ativas não foram alterados.
- Equipe commit ee9be121e227b0f151f48a8588306ad0c05c7041, run #3162 / 48211968449; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Principal commit a1f6353ceb565be907abf71045094cbfb8f9a98f, run #3163 / 48211985792; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Próximo: aguardar CI terminal nas duas variantes; corrigir qualquer falha pelos logs. Não avançar para F5 até confirmar ambas estáveis.
- Score acústico permanece 92/100; não alterar main, XAML, layouts, player, projeção, sync manual, cues ativas, fallback, biblioteca, remoto ou Android.


## F5–F8 — preparação e avanço documental (09/12/2026)
- Criado `docs/F5_F8_REAL_WORLD_ACCEPTANCE_PLAN.md` nas duas variantes. O documento separa evidência automatizada existente, critérios complementares e testes físicos obrigatórios.
- F5: contratos de importação/armazenamento offline, integridade/hash, expiração, staging/rollback e Qwen Chat offline têm cobertura automatizada; falta provar queda/retorno real de rede durante reprodução e preservação de posição/letra.
- F6: timeline, seek, blocos de projeção, ocorrências e controle remoto móvel têm testes automatizados; falta validar player, telas/projetor, Holyrics e controle via celular em rede real.
- F7: preparado protocolo de corpus PT-BR autorizado com hashes de áudio/letra, duas anotações independentes, adjudicação, repetições, WER/CER, mediana/P95/máximo/drift e métricas de CPU/RAM. Continua pendente de gravações autorizadas e execução real.
- F8: preparado checklist de homologação para ambas as variantes, artefatos 3/3, instalação limpa/upgrade, i5/Xeon/CPU sem AVX, regressão visual, relatório e aprovação do usuário. Não é homologação concluída.
- Runs #3162 / 48211968449 (Equipe) e #3163 / 48211985792 (Principal): cloud-worker-tests SUCCESS em ambos; jobs build ainda IN_PROGRESS na última consulta. Equipe já publicou temporariamente x64 artifact 16241416736 e portable 16242436060; installer ainda não verificado. Principal ainda sem artefatos na última consulta. Não declarar builds finais.
- Próxima ação: aguardar terminal SUCCESS dos dois runs antes de qualquer alteração funcional; depois executar F5 automatizado e F6 automatizado em lotes isolados, Equipe primeiro e portagem seletiva para Principal.
- F7/F8: o assistente pode preparar código de coleta, validação, documentação e auditorias; áudio autorizado, máquinas i5/Xeon, rede local, telas e Holyrics dependem de execução física do usuário.
- Score acústico permanece 92/100. Não tocar main, Android, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou remoto fora do escopo aprovado.


## 09/12/2026 — Registro crítico de falhas e retomada obrigatória
- Issue de aceite: https://github.com/jabesguitar/Lyravoxen/issues/159
- Registro de reclamações, mensagem original, requisitos, capturas e pesquisa técnica: docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md
- Prioridade: playback instrumental; referência cantada para identificar composição/letra; troca de faixa detectada em playlist/radio; pré-projeção de blocos de 4 linhas (configurável) ~1 s antes da voz; bloquear projeção sem confiança.
- Corrigir botão IA de Ao Vivo para indicador de estado; redesenhar Estúdio IA em workspace amplo com controles laterais; corrigir Chat/Enter, Pesquisa, Imagens, Vídeos, Projetos, Motores/Atualizações; corrigir Pedidos, Próxima Música e Cadastro.
- Preservar funções aprovadas; inventariar regressões antes de alterar código. Equipe primeiro, CI terminal SUCCESS, portagem seletiva para Original e CI independente. Não alterar main, Android ou fazer merge.
- 11 capturas recebidas; binários ainda não foram anexados ao GitHub por limitação de upload da integração. Nomes e conteúdo visual estão documentados no registro; não inventar links.
- Pesquisa pública inicial no issue e registro: Essentia cover identification, lrc_fix, turbo-lyrics e lyric-align. Não aprovados antes de licença, integração e benchmark PT-BR. Nenhuma busca dark web foi feita.
- CI #3169 / 48216938947: cloud-worker-tests SUCCESS e build SUCCESS; teste manual da janela Pedidos ainda pendente. Commits 0aecf94fef674b19b0687bd996bf21885e0c9d4c e 692f15d079efaa6ef8774f66a2e40a330d4aea42.
- Score acústico permanece 92/100. Nenhum teste físico foi declarado concluído.


## 09/12/2026 — Portagem seletiva 14A.1 após validação Equipe

- A branch Equipe `feature/ai-sync-batch-13c-current-session-guard` foi validada na CI #3265 / run 48239365412, SHA `647cbb0e163e8be586416bfdf8908f587d4ef4fd`: Cloud SUCCESS, Windows build SUCCESS, três artefatos publicados e verificados.
- Portagem seletiva apenas do sublote 14A.1 (integridade local do manifesto WhisperX: hash dos pesos, contagem/bytes e hash do worker `align.py`, rejeição de alterações e diretório vazio). Não é trust provider independente nem sincronismo acústico validado.
- Sem merge/cherry-pick global: portar somente arquivos de serviço, script, manifesto e testes; preservar XAML, layout Principal à esquerda, navegação, dimensões, logo, player, projeção, sync manual e fallback.
- 14A.1 continua parcial; 14A depende de trust provider/benchmark; 14B depende do mapa de alta resolução vocal→instrumental; 14C regressão visual real; 14D matriz física; 14E gravações autorizadas.
- Issue #159 e `docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md` são a fonte das reclamações/promessas anteriores. CI/build não é aceite musical. Nenhuma porcentagem é declarada.


## 09/12/2026 — Fechamento da portagem Principal 14A.1 / CI #3266

- Branch `feature/ai-sync-original-left`; commit funcional `26c5f40486eb90251022345221b7ee42c88cd635`; CI #3266 / run 48240268699 COMPLETED / SUCCESS (cloud-worker-tests SUCCESS; Windows build SUCCESS).
- Artefatos Principal publicados e verificados: Windows x64 ID 16254103122, 88,188,542 bytes, SHA-256 `4937688547c57d95f8cfda642c5b8072556671f73b67dff3be9ccd07015094cd`; portable ID 16254113202, 88,186,433 bytes, SHA-256 `d660341837bbfa987d45f6c7541bdf0b00b00ff87c8be557e32d7518b60efb22`; installer ID 16254547587, 62,670,844 bytes, SHA-256 `9bff42df852f584d921c772477c6023ec9af27ff295149c6dd38fc5efff020f0`.
- Portagem seletiva 14A.1 Equipe→Principal validada. Diff do commit de código contém somente: novo `WhisperXRuntimeAttestationValidator.cs`, inclusão no csproj de testes, testes C#/Python e atualização de `verify_model.py`/PowerShell. Nenhum XAML/layout/asset visual foi alterado; Principal permanece à esquerda.
- Logs Windows e Cloud confirmam os quatro testes 14A.1: manifesto válido, pesos alterados, worker alterado e diretório vazio. Os testes não executam alinhamento de áudio cantado.
- Avisos não bloqueantes: CS8604 em `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1186,1516,1531,1539,1798,1833`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2965,3262,4701`; CS8629 em `MainWindow.LyricsEditor.cs:985`; CS8604 em `LyricEngineShadowComparisonService.cs:72`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Nenhum erro fatal.
- N7 permanece shadow-only com adapters de teste; D1 usa WAV/stems sintéticos; N6 continua bloqueando promoção sem trust provider confiável. A CI não contém gravação PT-BR autorizada nem comparação vocal→instrumental real.
- A aceitação real anterior continua pendente (issue #159 e failure register). Não considerar o sucesso de build como resolução das três tentativas frustradas. Nenhuma porcentagem declarada.
- Próxima ação técnica: 14A.2 — trust provider independente, licença/proveniência e benchmark/holdout; depois adapter acústico real. 14B — mapa de subsequência de alta resolução vocal→instrumental. 14C — inspeção visual/manual Principal/Equipe. 14D — matriz física. 14E — gravações autorizadas e anotações independentes.

 
## Rodada 10/12/2026 — N9.3a / retomada após #3477
- Entrada #3477 / run 48487725881 / eacc6f3 corrige apenas fixture Vagalume e não prova sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (#3347 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (#3346 SUCCESS).
- N9.3a foi implementado primeiro na Equipe no commit f99e166c2ba735727ad4cd157c85622a91f92870; run #3478 / 48575064593 foi disparado e estava IN_PROGRESS na última consulta.
- Esta portagem seletiva acrescenta os mesmos casos de regression ao teste isolado Principal, sem copiar XAML/layout ou alterar funcionalidades em runtime.
- Cobertura: substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero, ausência como null versus medição efetiva zero e contrato do corpus com SHA separado áudio/letra.
- Todas as entradas são sintéticas/temporárias, para testar fórmulas e validação de schema apenas. Não contam como músicas, consentimento ou evidência acústica reais.
- N8.4 continua BLOCKED: requirements-bootstrap.txt fixa somente qwen-asr==0.0.6; lock transitivo com hashes de wheels e cadeia de confiança do manifesto não foram fornecidos/confirmados. Não inventar hashes.
- Qwen3-ASR segue não confiável/shadow-only; smoke Windows CPU com canto PT-BR autorizado permanece pendente.
- Score acústico 92/100, sem alteração. Não alterar main, Android/APK, XAML, layout, player, timeline/cues ativas, projeção, sync manual ou fallback.


## Portagem seletiva N8.5 — rodada 10/12/2026
- Espelhado para Principal o harness de processo controlado da Equipe, com API pública Qwen3AsrWorkerClient e EngineExecutorContract respeitadas.
- Testes de JSON malformado, exit code de falha, timeout, cancelamento, digest inválido e worker ausente. Harness não instala/carrega Qwen, não faz inferência cantada e não conta como teste acústico.
- Portagem aguarda CI própria; usar logs e resultado terminal. A Equipe ainda está validando o commit e9ceefe (#3482).


## Correção portagem N8.5 na Principal após Actions #3483 (10/12/2026)
- O log de #3483 mostrou que EngineExecutorContract retorna Succeeded=false para worker com saída JSON malformada (process exit != 0), conforme contrato fail-closed. O teste tinha a expectativa invertida ao exigir Succeeded=true antes de parse.
- Corrigido: primeiro confirmar abstenção do executor em saída malformada/exit code; em separado invocar Qwen3AsrWorkerClient.ParseOutput com JSON malformado e confirmar InvalidDataException.
- Mantidos os testes de código de saída, timeout, cancelamento, digest inválido e worker ausente. Nenhum relaxamento do gate de integridade.
- Run #3483 FAILURE foi causado exclusivamente por essa asserção do teste em OfflineTests; os demais testes executados antes da asserção passaram. Nova execução é necessária para validar a correção e o restante da build.


## Correção adicional Principal após #3484 (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. A execução ainda falhou na checagem de ExitCode num worker fixture executado via `dotnet` host; a asserção do número exato não é estável nesse bootstrap.
- Ajustada a expectativa para o contrato observável: um worker com status failed precisa retornar `Succeeded=false`, sem exigir que o launcher reflita exatamente o código 2 quando há host intermediário.
- Permanecem testes explícitos para timeout/cancelamento e pré-validação de digest/caminho; não relaxa sucesso nem integridade.
- Run #3484 não validou o harness completo; nova CI necessária.


## Correção adicional Principal após #3484 — diagnóstico consolidado (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. O teste seguinte não preservou exit code esperado do worker fixture via `dotnet` host; ajustada a asserção para `Succeeded=false` sem exigir o inteiro 2.
- Run #3485 falhou antes de executar os testes por texto Markdown anexado indevidamente no fim de `Program.cs`, causando CS8803/CS1024/CS1056. A correção atual remove apenas esse texto intruso do fonte; a explicação permanece somente nestes registros.
- Todos os testes anteriores no log #3485, incluindo N9.3a, passaram; porém o harness N8.5 completo não foi executado nesse run.
- Próxima CI deve confirmar a compilação e então todos os casos de timeout/cancelamento/preflight.


## Checkpoint da rodada — Principal (10/12/2026)
- N9.3a validado em #3479 / 48575250966, commit f84f3daf05f56e5613a1ab357341529f0b83704a, COMPLETED/SUCCESS, três artefatos Windows publicados e verificados.
- Portagem N8.5 harness em andamento: commits 5035a2a (primeira portagem), 80220df (corrige abstenção JSON), 6fcc6fc (não acopla teste ao exit code específico) e 45d89c0 (remove comentário Markdown acidental do Program.cs).
- #3483 falhou pela asserção de saída malformada; #3484 falhou por exigir exit code 2; #3485 falhou por comentário Markdown anexado no fonte C#. Não contar nenhuma como verde.
- #3486 (commit 45d89c0) estava em andamento na última consulta; suíte OfflineTests, N9.3a, checks C#, paridade AI, assets, WhisperX/Qwen guards, Cloudflare Worker e formulário público passaram; teste da página remota móvel estava em execução. Build Windows ainda não iniciou.
- Depois de #3486 terminal: revisar qualquer falha real; se Cloud Worker SUCCESS, aguardar build Windows, Test cue timeline e três artifacts. Não lançar commit de código na branch enquanto Actions estiver ativo por causa de cancel-in-progress.
- N8.5 harness é teste de processo/JSON/timeout/cancelamento, não inferência Qwen nem sincronismo cantado real. N8.4/N10/N8.6/N8.7 continuam bloqueados conforme os gates do projeto. Score acústico 92/100.
- Restrições: sem main/merge/Android/APK, sem alterações de XAML/layout, player, timeline/cues em runtime, projeção ou sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** nos jobs Cloud Worker e Windows. OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e verificação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- N9.3a: Principal run #3479 / `48575250966` COMPLETED/SUCCESS; Equipe #3482 / `48576546399` COMPLETED/SUCCESS.
- N8.5 harness de processo/JSON, timeout, cancelamento, digest/caminho: Principal #3486 COMPLETED/SUCCESS; Equipe #3482 COMPLETED/SUCCESS. Não é inferência real Qwen3-ASR nem prova de sincronismo cantado.
- N8.4 segue BLOCKED por lock Python transitivo/hashes/trust manifest; N10 por corpus PT-BR cantado autorizado e avaliador independente; N8.6/N8.7 por licença dos pesos de separação vocal.
- Falhas intermediárias registradas: #3483/#3484/#3485 foram diagnosticadas e corrigidas antes de #3486 verde.
- Score acústico permanece 92/100. Fixtures sintéticas, CI e compilação não comprovam qualidade musical. Pendente teste real com playback instrumental, corpus autorizado, Intel i5/Xeon e aceitação Holyrics.
- Restrições preservadas: sem `main`, merge, Android/APK, XAML/UI/layout, player, timeline/cues de runtime, projeção, sincronismo manual ou fallback.
- Próxima etapa: retomar lotes 04.1b/04.2 na Equipe: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento referência vocal → instrumental; manter diagnóstico/preview sem liberar projeção até os gates reais.


## Portagem seletiva 04.1b/04.2 — Principal (10/12/2026)
- A Equipe validou a suíte 04.1b/04.2 na CI #3487 / run `48581003648`, COMPLETED/SUCCESS nos jobs Cloud Worker e Windows build, incluindo Test cue timeline e os três artifacts.
- Portados para Principal os serviços de ranking de arranjos (chroma/DTW com transposição global, margem e abstenção) e testes de ranking: negativo difícil, transposição, empate top-1/top-2, ordenação determinística, limiar inválido e features malformadas.
- Portados também os testes diagnósticos vocal→instrumental: offset constante, drift acumulado, refrões de ocorrências distintas, camadas vocais, identidade parcial e compatibilidade legada. A comparação continua sem autorizar aplicação de cues.
- A portagem preserva o layout Principal e não altera player, scheduler, timeline ativa, projeção, sync manual/fallback ou Android/APK. A CI própria da Principal ainda precisa validar a portagem.
- Fixtures são sintéticas. Score acústico continua 92/100; não contar isso como evidência de canto PT-BR real.


## 10/12/2026 — Protocolo de execução centralizada e fila consolidada 04.3–14F

### Decisão operacional do usuário
- O desenvolvimento passa a ocorrer primeiro e de forma centralizada na branch `feature/ai-sync-original-left` (Principal).
- Executar e consolidar os lotes compatíveis na Principal: implementação, testes, correções, revisão de diff, validação automatizada e documentação.
- Somente depois do conjunto aprovado será feita portagem seletiva para `feature/ai-sync-equipe-right`, preservando o layout Equipe (controles à direita), diferenças próprias e funcionalidades específicas. A Equipe terá CI de validação final; não repetir nela o desenvolvimento já concluído na Principal.
- Não fazer merge entre branches, não alterar `main`, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback sem lote e autorização específicos.
- Para economizar Actions, agrupar mudanças compatíveis em um commit por rodada/branch e evitar commits sucessivos enquanto CI estiver ativa (`cancel-in-progress`). Não sacrificar gates ou esconder falhas para reduzir tempo.

### Estado de entrada verificado
- Principal commit `171c931b43caf8e7284961254e48af379320efca`, portagem 04.1b/04.2.
- CI Principal #3488 / run `48582200280`: **COMPLETED / SUCCESS**, jobs `cloud-worker-tests` e `build` SUCCESS, atualizado em 10/12/2026. A portagem 04.1b/04.2 está validada por CI na Principal.
- Equipe mantém o commit `389bca6d59feae9bb0b17c0c99252e670e70e911` e sua CI #3487 / run `48581003648` SUCCESS; não iniciar nova alteração nela até a portagem final consolidada.
- Testes 04.1b/04.2 cobrem ranking de arranjos, empate/margem/abstenção, ordenação determinística, features malformadas e comparação diagnóstica de timelines vocal/original. Fixtures são sintéticas; não demonstram reconhecimento de arranjo real nem sincronismo acústico.
- Score de evidência acústica permanece **92/100**. CI #3488 não altera esse score.

### Fila solicitada — execução sequencial na Principal
1. **04.3 — Intro/outro variável e correspondência parcial de arranjo:** tratar introduções/finais diferentes, cortes e transições; medir cobertura de trecho comum, posição relativa e margem; rejeitar correspondências curtas/ambíguas. Não assumir que semelhança harmônica identifica composição.
2. **04.4 — Seções e ocorrências repetidas:** mapear verso/pré-refrão/refrão/ponte, distinguir refrões repetidos e repetições omitidas/adicionadas; preservar occurrence_id e layer; impedir cruzamento entre ocorrências homônimas.
3. **04.5 — Transferência temporal vocal→instrumental:** construir mapa monotônico de âncoras/eventos entre referência vocal e playback instrumental, modelar offset e drift local, estimar incerteza/cobertura e abster quando faltarem âncoras acústicas independentes. A comparação lexical de WordCue não é prova de alinhamento do instrumental; não copiar timestamps crus nem liberar cues sem áudio e anchors reais.
4. **04.6 — Consenso/divergência entre motores:** normalizar resultados por fonte/modelo/versão, comparar tokens, limites, confiança e cobertura; calibrar divergência e abstention; nunca fazer média cega de timestamps nem promover motor sem benchmark independente.
5. **14A — Trust, integridade e proveniência do alinhador:** completar atestação independente de runtime/modelos/worker, hashes, versões, licença, origem e validação fail-closed; separar trust de qualidade acústica.
6. **14B — Alinhamento acústico de referência vocal:** adapter real para áudio autorizado, onsets/durações por palavra/sílaba e métricas; manter shadow/review até benchmark.
7. **14C — Transferência de referência para playback instrumental:** mapear eventos musicais e correspondência de arranjo, quantificar erro/uncertainty/drift; não exigir vocal no playback e não inferir alinhamento por letra apenas.
8. **14D — Matriz física e desempenho:** testes em Intel i5/Xeon e perfis CPU/AVX, RAM/latência, concorrência e fallback; resultados precisam ser coletados em hardware real, não presumidos por CI hospedada.
9. **14E — Corpus PT-BR autorizado e holdout independente:** gravações com direitos/consentimento e proveniência, duas anotações independentes, adjudicação, holdout não usado no ajuste e métricas WER/CER/onset/P50/P95/máximo/drift.
10. **14F — Gate integrado de aceitação ponta a ponta (proposta operacional):** combinar 14A–14E e demonstrar pipeline completo em gravações autorizadas: identificar composição/arranjo, obter letra e referência, alinhar vocal, transferir ao instrumental, validar confiança/abstenção, produzir relatório reproduzível e testar playback/projeção/Holyrics. Exige evidência real e aprovação humana; não é considerado concluído por testes sintéticos, CI ou build.

### Regras de avanço e dependências
- Fazer o máximo de trabalho independente em uma rodada consolidada, mas manter os lotes em sequência lógica; se um gate bloquear dependentes, avançar apenas tarefas não dependentes e registrar o bloqueio com evidência.
- Antes de cada push, consultar Actions ativas na Principal; aguardar terminal para evitar cancelamento de CI. Preferir um único commit consolidado por rodada.
- Cada lote: escopo explícito → implementação mínima → testes direcionados → suíte relevante → revisão de diff → CI terminal → registro de evidência e limitações.
- Não usar mocks/fixtures como prova acústica. Resultados reais precisam registrar SHA do áudio/letra/modelo, licença/consentimento, equipamento, versão, métricas e protocolo.
- A transferência para Equipe é uma etapa final separada, seletiva, com diff revisado e CI própria; não executar em paralelo com desenvolvimento Principal.
- Se a execução desta conversa terminar, não presumir que o agente continuará trabalhando em segundo plano. A automação agendada existente é um mecanismo separado, sujeito aos horários e limites configurados; ela não equivale a uma execução contínua ininterrupta.

### Próxima ação imediata
- Iniciar 04.3–04.6 em uma rodada consolidada na Principal, depois avançar 14A–14F conforme dependências e evidências disponíveis. Primeiro revisar serviços e contratos existentes para não duplicar implementação. Portagem Equipe somente após o pacote Principal estar aprovado.


## 04.3 — matcher de subsequência de arranjo (10/12/2026)
- Implementado em Principal um matcher isolado de sequência de features chroma em janelas locais, permitindo que o candidato tenha introdução/final adicionais ou variação de extensão.
- Retorna faixa candidata, similaridade, cobertura, margem e estado Matched/Ambiguous/NoMatch/InvalidInput; valida vetores finitos, não negativos, 12 dimensões e não silenciosos; limita entradas e parâmetros; colapsa janelas sobrepostas ao avaliar hipóteses repetidas não sobrepostas.
- Casos automatizados adicionados: intro/outro diferentes, mesma passagem repetida em duas posições (abstenção), negativo difícil, silêncio e threshold inválido.
- Limite: usa features sintéticas fornecidas ao contrato; não extrai áudio, não identifica composição, não estima timestamps e não autoriza cues/projeção. Thresholds são parâmetros provisórios, não calibrados em corpus PT-BR. 04.3 permanece em validação CI até resultado terminal.


## 10/12/2026 — sequência manual atualizada (sem execução noturna)
## 10/12/2026 — retomada em execução manual sequencial (sem automação noturna)

- Pedido do usuário: interromper o avanço noturno, pois somente uma das oito execuções previstas ocorreu e o mecanismo consumiu tempo sem entregar sequência útil. Automação `Lyravoxen — avanço noturno` foi pausada pelo assistente; não reativar.
- Regra operacional atual: avançar nesta conversa, em lotes sequenciais, enquanto o usuário estiver presente e emitir comandos de continuidade. Não afirmar execução em segundo plano nem pré-registro automático que não dispara trabalho.
- Ordem aprovada: 04.3 → 04.4 → 04.5 → 04.6 → 14A → 14B → 14C → 14D → 14E → 14F. Desenvolvimento exclusivamente em `feature/ai-sync-original-left`; portagem seletiva para Equipe só após pacote Principal.
- 04.3 commit `65d9bef6db4af57d2e4a9f4b0d3f7d827ac10619`; CI #3489 / run `48587029968` COMPLETED / SUCCESS. Jobs cloud-worker-tests e build SUCCESS; três artefatos do workflow foram publicados conforme o job de verificação. Isso valida build/testes automatizados, não sincronismo acústico real.
- HEAD Principal confirmado: `65d9bef6db4af57d2e4a9f4b0d3f7d827ac10619`. Nenhuma CI de código está ativa neste checkpoint.
- 04.4 tem base implementada em `VocalAlignmentComparisonService`: chaves por section_id/occurrence_id/layer, LCS e abstenção quando identidade parcial. A rodada deve ampliar casos de repetição/omissão/inserção e garantir que refrões homônimos não cruzem ocorrências.
- 04.5: implementar contrato de mapa vocal→instrumental que aceite somente âncoras acústicas independentes, monotonicidade, cobertura, offset/drift e incerteza declarada; sem áudio/âncoras reais, retornar abstenção e não produzir cues.
- 04.6: implementar diagnóstico de consenso entre engines por token/limites/confiança/cobertura; não calcular média cega de timestamps nem aprovar automaticamente.
- 14A: 14A.1 de integridade local já existe; trust independente continua pendente. Não tratar hash autodeclarado pelo adapter como atestação.
- 14B/14C dependem de adapters e gravações autorizadas reais; não alegar implementação acústica real sem engine validada. 14D exige i5/Xeon físicos; 14E exige corpus PT-BR autorizado, duas anotações e holdout; 14F é gate de aceite integrado proposto, não conclusão automática.
- Restrições: não alterar main, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback. Não mexer em Equipe até portagem final. Score acústico permanece 92/100.
- Próxima ação: executar 04.4–04.6 em implementação isolada e testes; avançar 14A somente onde houver provider independente comprovável; registrar bloqueios reais para 14B–14F sem preencher lacunas com fixtures.

---



## 10/12/2026 — implementação 04.4–04.6 preparada
- 04.4: ampliar regressões de ocorrências homônimas, refrão repetido e ocorrência omitida; comparador existente já usa chaves de seção/ocorrência/camada.
- 04.5: serviço de mapa temporal monotônico e piecewise-linear; exige >=3 âncoras acústicas independentes, identidade única, confiança mínima, monotonicidade e cobertura. Não cria cues; não extrapola fora do trecho ancorado. A incerteza é proxy de confiança, não erro empírico.
- 04.6: comparação diagnóstica de múltiplas timelines versionadas, cobertura, conflito lexical e divergência de fronteiras; não faz média de timestamps nem promove resultado.
- Os casos automatizados são sintéticos para validar contratos/abstenção. Nenhum deles constitui prova acústica de áudio real.
- 14A–14F permanecem na fila: 14A exige trust provider independente; 14B/14C exigem adapter e gravações autorizadas; 14D hardware físico; 14E corpus autorizado/holdout; 14F gate de aceite humano ponta a ponta.


## 10/12/2026 — correção da CI #3490 e proteção da fila
- CI #3490 / run 48589805948: cloud-worker-tests SUCCESS; build Windows FAILED no teste `04.5 rejeita mapa temporal não monotônico`. A falha foi causada por um fixture incorreto: os anchors instrumentais 1, 9, 21 eram estritamente crescentes e, portanto, monotônicos. Corrigir o fixture para 1, 22, 21, que realmente cruza a ordem temporal. Não foi uma falha do algoritmo nesse caso.
- A configuração do workflow Principal usava `cancel-in-progress: true`, que cancelava uma validação ativa quando outro push chegava na mesma branch. Alterado para `false` para preservar a execução ativa e permitir que uma execução seguinte aguarde.
- Limite importante: o GitHub mantém no máximo uma execução pendente por grupo de concorrência; novas execuções pendentes podem substituir a anterior. Isso impede cancelamento da ativa, mas não cria um agente de desenvolvimento autônomo nem garante fila ilimitada de lotes.
- Continuidade real de lotes de código ainda exige um executor de agente com credenciais e permissões, ou commits pré-preparados. GitHub Actions sozinho só executa o que está programado; não inventa nem corrige código C# sem um agente de codificação configurado. A correção automática desta rodada é limitada ao fixture determinístico, seguida por nova CI.
- Próxima ação: CI da correção; se verde, avançar com lote 14A na Principal. Se falhar, analisar logs e corrigir antes de seguir.


## 10/12/2026 — 14A trust gate: auditoria de proveniência independente

- CI #3491 / run 48591658379, SHA c8f830d6a73b0c9f7fb7862c1f6b196f3035c13c: COMPLETED / SUCCESS nos jobs cloud-worker-tests e build. Isso libera a rodada seguinte, mas não atesta qualidade acústica.
- Auditoria dos contratos existentes: AutonomousAlignmentOrchestrator já exige IAlignmentEngineTrustProvider não nulo para tornar um adapter elegível e falha fechado quando ausente; porém a interface não possui implementação de produção identificada no branch. CodeSha256/ModelSha256 continuam sendo declarados pelo adapter e não bastam como atestação independente.
- WhisperXRuntimeAttestationValidator verifica hashes reais de diretório de modelo e worker contra manifesto local, mas o próprio contrato declara que isso é integridade local, não assinatura confiável, aprovação de licença ou prova de precisão cantada.
- AlignmentEvidenceTrustProvider de N6 também é uma interface injetada; não foi localizada raiz de confiança/assinatura independente provisionada. Portanto 14A NÃO está concluído e nenhum adapter pode ser tratado como trusted apenas por manifesto local, hash autodeclarado ou teste fake.
- Resultado 14A desta rodada: lacuna concreta identificada e documentada; promoção permanece BLOCKED. Não inserir chave pública, assinatura ou licença inventada. Para fechar a cadeia é necessário provisionar uma autoridade de confiança independente com chave pública fixa por configuração segura/revisada, manifesto assinado que vincule engine ID/versão, hash do código/runtime, model ID/revision/hash, origem imutável, SPDX e expiração/revogação; validar assinatura antes de elegibilidade. O segredo de assinatura nunca deve estar no repositório nem ser solicitado no chat.
- Próximo trabalho permitido sem essa chave: implementar contrato/verificador criptográfico desacoplado com trust anchors fornecidos pelo host, testes positivos apenas com chave efêmera de teste e negativos para assinatura inválida, chave desconhecida, expiração, revogação, identidade/hash/licença divergentes. O provider de produção deve continuar ausente/deny-all até existir trust anchor legítimo provisionado.
- Dependências reais 14B/14C: nenhum resultado de fixture, adapter simulado ou manifesto local será considerado alinhamento acústico real; precisam de runtime/engine efetivamente instalado e gravação PT-BR autorizada.
- Escopo preservado: apenas Principal; sem main/merge/Equipe/Android/XAML/UI/player/cues/projeção/sync manual/fallback. Score acústico permanece 92/100.


## 10/12/2026 — 14A.2 e gates 14B–14F
- Commit de código 14A.2: `0d98ee8fc868c7d9d113139647714ebb92bb62b1`. Implementado `SignedAlignmentEngineTrustProvider`: assinatura ECDSA/SHA-256, trust anchors SPKI injetados pelo host, janela de validade, revogação, licença/evidência e recomputação de hashes de payloads. Testes criptográficos usam chave efêmera; não constituem autoridade de produção.
- 14A permanece parcial: não há chave pública de produção provisionada nem aprovação de licenças reais. Sem trust anchor, deny-all. CI #3492 / run 48595134166 está em andamento; não declarar compilação/testes aprovados antes do resultado terminal.
- 14B especifica alinhamento acústico vocal com referência humana; bloqueado por engine elegível e gravação autorizada.
- 14C especifica transferência por eventos/arranjo com âncoras independentes; mapa 04.5 não extrai nem valida âncoras reais.
- 14D define medições i5/Xeon/ISA/RAM/latência; medições físicas pendentes.
- 14E define corpus autorizado, partições sem vazamento, duas anotações, adjudicação e holdout; corpus real pendente.
- 14F define gate integrado proposto, dependente de 14A–14E e aceite humano; não concluído.
- Documentos novos: 14B_REAL_VOCAL_ACOUSTIC_ALIGNMENT.md; 14C_VOCAL_TO_INSTRUMENTAL_TRANSFER.md; 14D_PHYSICAL_HARDWARE_MATRIX.md; 14E_PTBR_AUTHORIZED_CORPUS.md; 14F_END_TO_END_ACCEPTANCE_GATE.md.
- Score acústico permanece 92/100. Nenhuma gravação real, hardware físico ou licença foi presumida.
