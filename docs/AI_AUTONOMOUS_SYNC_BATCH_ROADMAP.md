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

## U1/U2a — auditoria e expansão conservadora de capabilities (08/12/2026)
- Pedido do usuário: avançar em lotes mantendo compatibilidade do computador modesto ao avançado; i5/Xeon são máquinas atuais de teste, não limites do produto.
- Auditoria documentada em `docs/U1_HARDWARE_CONSUMER_AUDIT.md`. Consumidor confirmado: `AutonomousAlignmentOrchestrator.DetermineConcurrency`, que lê LogicalProcessors, AvailableMemoryBytes e Avx; fixture de OfflineTests instancia HardwareCapabilityProfile posicionalmente. O code search global não trouxe resultados confiáveis, então a auditoria de consumidores não deve ser tratada como exaustiva.
- U2a autorizado como alteração aditiva: propriedades init-only para SSE/SSE2/AVX-512F e métricas de memória do GC; preservar assinatura posicional atual. Não introduzir GPU/PInvoke ou alterar scheduler neste sublote.
- Arquivos funcionais planejados: HardwareCapabilityService.cs e OfflineTests/Program.cs; preservar diferenças existentes de OfflineTests.csproj entre Principal/Equipe. CI obrigatória nas duas variantes. U3 continuará separado para orçamento por engine.


## Continuação U/L — lotes seguintes pré-registrados (08/12/2026)
- U2a foi implementado em HardwareCapabilityService.cs e OfflineTests/Program.cs, preservando o construtor posicional. CI Principal #3079 / 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e e Equipe #3080 / 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe estavam in_progress na última consulta; cloud-worker-tests SUCCESS em ambos e jobs Windows ativos. Não declarar U2a concluído até terminal SUCCESS nas duas variantes.
- **U2b armazenamento/staging:** snapshot opcional de volume/raiz de staging, espaço total/livre quando consultável, existência, acessibilidade e erro. Não presumir que volume do áudio seja o volume de staging; diagnóstico sem criar diretórios.
- **U2c GPU/backend:** contrato opcional/injetável para enumerar dispositivos/backends suportados; sem P/Invoke ad hoc ou inferência por nome; CPU permanece caminho básico.
- **U3 orçamento por engine/modelo:** requisitos declarados e medidos de RAM/VRAM, pesos, contexto, batch e buffers; limites numéricos somente após benchmark.
- **U4 fallback CPU baseline:** auditar runtimes nativos/NoAvx e garantir dispatch seguro; CI x64 não certifica CPUs antigas.
- **L1 inventário/SBOM:** listar publish/installer/portable, NuGet, Cargo, Python, binários, extensão e modelos/pesos com origem, versão, hash e licença.
- **L2–L6:** licenças oficiais das versões exatas, separação código/pesos/datasets/runtime/codecs/serviços, notices, FFmpeg flags e gate CI.
- **U6–U8:** benchmarks reproduzíveis em hardware baixo/médio/alto, testes físicos e relatório por nível de evidência.
- Escopo: U2b service/contratos/testes; U2c provider isolado; U3/U4 orquestrador/testes mantendo trust provider e shadow-only; L1–L6 manifests/NOTICE/gates. Portagem seletiva nas duas variantes. Sem main, XAML, layout, player, projeção, controle remoto ou cues.
- Não aumentar score 92/100 sem evidência acústica real, holdout independente e aceite físico.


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
- L6 fica concluído quanto ao gate de build e geração dos artefatos; inspeção do conteúdo empacotado dos quatro pacotes continua como verificação de distribuição separada.


## U4b — implementação enviada nas duas variantes; CI em validação (08/12/2026)
- Equipe código/testes: commit inicial `ad90606b89f7710cc203544d19a775180655c7f7`; correção do namespace do teste `a906b6fff07fec957beb1c02ff9421eef08a9faf`. Run #3089 / 48190725609 / SHA a906b6... COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal foi portada seletivamente em quatro commits: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: cloud-worker-tests SUCCESS; build Windows em andamento. Nenhum artefato Principal ainda.
- Os testes sintéticos cobrem x64 completo, ausência individual AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Score musical permanece 92/100.
- Não enviar novos commits de código até o run #3093 terminar, devido a cancel-in-progress. Após terminal, registrar artefatos e concluir a validação dupla; depois iniciar próximo lote independente.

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
- N8.1/N8.2 scaffold adicionado em `tools/qwen3-asr/`: worker CPU/offline, contrato JSON, schema, bootstrap pin `qwen-asr==0.0.6` e testes negativos de manifesto. O worker exige revisão imutável do modelo e hash confiável do manifesto, confere SHA-256 de todos os arquivos e recusa symlinks/traversal.
- N8 não é runtime de produto: falta lock transitivo com hashes de wheels, geração/aprovação do manifesto com hashes upstream de cada arquivo, integração C# trusted manifest, timeout/cancelamento e smoke de inferência real Windows com fixture autorizada. Não registrar engine como instalada nem habilitar UI.
- N9: `AlignmentRecoveryWindowPlanner` cria propostas determinísticas e limitadas de janelas locais a partir de omissões/extras/drift; mantém contexto, limites de duração/tentativas, identidade de candidate/engine e estado shadow-only. Não executa retries nem altera cues.
- Testes offline adicionados para limites/identidade/shadow e entrada inválida. A validação real depende dos próximos Actions Windows nas duas branches.
- N8/N9 não alteram score musical: permanece 92/100 até benchmark cantado PT-BR independente e medição acústica real.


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


## 08/12/2026 — Atualização dos lotes N9.2/N9.3 e publicação por variante

### Commits de implementação
- Equipe: N9.2/N9.3 em `3a6eb3bde312b30f799d54a368c9cb8afa364fc8`; correção explícita `using System.IO` em `ebf1c53199ae9cff769e846277dc325e9c3a0382`.
- Principal: N9.2/N9.3 em `386a48c527cb9b7372e9bbcaf03b7ebd68c04a4c` (coordenador inclui System.IO desde o início).
- O coordenador shadow valida SHA-256 de áudio/letra, candidateId, engineId, model revision, idioma, duração e timeline; usa planner e executor existentes; não modifica nem promove WordCue.
- Benchmark passou a expor WER/CER, substituições e P95/máximo dos desvios temporais. Testes executados em fixture sintética verificam identidade e timeline imutável; não contam para precisão acústica.
- O teste Qwen adicional confirma que o bootstrap não é lock transitive completo; o worker segue bloqueado até lock completo e hashes reais de artefatos.

### Correções de empacotamento e estado dos runs
- Equipe workflow dinâmico: `ba2c37756322bdb637e9453366371bdc23b3825d`.
- Principal workflow dinâmico + `OutputBaseFilename=Lyravoxen-Principal-Setup-Windows-x64`: `56a00d301660bcb239c25a2ffc8251b401019b24`.
- Corrigida expressão do upload portátil e adicionado verificador final que exige três artefatos: `defa721235c65c1ae3a64e4e9f64f4509e1e2bf5` (Equipe) e `84f707730d5a0f7fe551da9efcc48f3d17e87c47` (Principal).
- Equipe #3158 / run `48207593937` / SHA `ba2c37756322bdb637e9453366371bdc23b3825d`: COMPLETED/SUCCESS em cloud e build; inventário mostrou dois artefatos (x64 e installer), faltando ZIP porque `with.path` do upload usava sintaxe PowerShell e não expression do GitHub Actions. Corrigido no commit `defa721`.
- Principal #3157 / run `48207073721` / SHA `386a48c527cb9b7372e9bbcaf03b7ebd68c04a4c`: jobs cloud/build funcionais concluíram SUCCESS; inventário só retornou dois artefatos Equipe, sem installer. Corrigido no commit `56a00d3` e subsequentemente no commit `84f7077` para path portátil + verificação final.
- Runs de validação das correções:
  - Equipe #3160 / run `48208429054` / SHA `defa721235c65c1ae3a64e4e9f64f4509e1e2bf5`: IN_PROGRESS na última observação (cloud passou os testes .NET, lint, paridade IA, asset integrity, WhisperX, Qwen manifest e Cloudflare; Playwright Chromium estava sendo instalado).
  - Principal #3161 / run `48208451736` / SHA `84f707730d5a0f7fe551da9efcc48f3d17e87c47`: IN_PROGRESS na última observação (mesmos testes base passaram; Playwright Chromium em instalação).
- Não declarar os três artefatos finais como aprovados até consulta terminal dos runs #3160/#3161 e verificação do inventário de artefatos de ambos.

### Próximos lotes
1. Fechar #3160/#3161; confirmar exatamente três artefatos por variante e nomes Principal/Equipe corretos.
2. N8.4: continuar resolução de lock Python transitive com hashes; não liberar instalação Qwen sem manifest trust verificável.
3. N8.5: harness de smoke real Qwen3-ASR CPU Windows com métricas/timeout/identity; execução real depende de faixa cantada PT-BR autorizada.
4. N9.3: acrescentar testes não triviais WER/CER (substituição, omissão e inserção), separar métricas ausentes de zero, ampliar proveniência/dataset. A versão atual só tem smoke exato em fixture.
5. N10: reforçar gates de holdout independente e provider confiável; sem avaliação externa, promoção permanece bloqueada.
6. N8.6/N8.7 seguem travados por licença dos pesos/separador; não introduzir Demucs ou stems sem aprovação.
7. Depois dos runs, atualizar checkpoint, memória e roadmap com resultados reais. Layouts/estáveis permanecem protegidos. Score 92/100, sem alteração.

### Restrições
- Somente branches `feature/ai-sync-equipe-right` e `feature/ai-sync-original-left`; não tocar `main` nem fazer merge.
- Não alterar XAML, geometria de layout, controle remoto, player, projeção, sincronismo manual, biblioteca, engine ativa ou fallback.
- Commits sequenciais em cada branch; `cancel-in-progress: true` cancela runs anteriores da mesma branch.


## 08/12/2026 — Lotes N9.2/N9.3 e gate de artefatos
- N9.2: `AlignmentRecoveryShadowCoordinator` liga diagnostics/planner/executor de forma shadow-only, validando SHA-256 de áudio e letra, candidate/engine/model/language/duração e imutabilidade das cues. Commits de código: `3a6eb3b` (Equipe) e `386a48c` (Principal); System.IO corrigido em `ebf1c53` na Equipe.
- N9.3: relatório de benchmark inclui WER/CER, substituições, P95/máximo de desvio temporal; testes atuais usam fixture sintética e não provam precisão musical.
- Packaging: workflows dinâmicos em `ba2c377` (Equipe) e `56a00d3` (Principal); nome do instalador Principal explícito. Correção do upload portable via contexto de expressão e verificador final dos três artefatos em `defa721` (Equipe) e `84f7077` (Principal).
- #3158 / 48207593937 terminou SUCCESS, mas API mostrou apenas x64 + installer; portable estava ausente por caminho incorreto no uploader. #3157 / 48207073721 concluiu jobs SUCCESS, mas artefatos estavam com nome Equipe e installer ausente. Ambos os defeitos foram corrigidos.
- #3160 / 48208429054 (Equipe, SHA de execução defa721) cloud SUCCESS; build Windows em andamento. #3161 / 48208451736 (Principal, SHA 84f7077) cloud SUCCESS; build Windows em andamento. Consultar inventário após terminal SUCCESS e exigir três nomes por variante.
- Bloqueios: N8.4 lock transitive Python/hashes e manifest confiável pendentes; N8.5 teste Qwen3-ASR cantado PT-BR depende de áudio autorizado; N10 holdout/provider real pendente; N8.6/N8.7 pesos/separador não aprovados. Score musical permanece 92/100.
- Proteções: não tocar main, layouts/XAML, player, projeção, cues ativas, biblioteca, sync manual ou fallback. CI/fixtures não aumentam score.


## 08/12/2026 — Resultado operacional das validações de release #3160/#3161

- Equipe #3160 / run 48208429054 / SHA funcional de workflow defa721235c65c1ae3a64e4e9f64f4509e1e2bf5: cloud-worker-tests COMPLETED/SUCCESS; build passou setup variante, testes offline Windows, inferência Qwen3 Chat offline, Restore, toolchain e build Rust, dotnet build/publish, asset integrity, native bundle, uBlock Edge, cue timeline, ZIP portable, upload Windows e upload portable. Última observação: Build Windows installer em andamento.
- Principal #3161 / run 48208451736 / SHA 84f707730d5a0f7fe551da9efcc48f3d17e87c47: cloud-worker-tests COMPLETED/SUCCESS; build passou setup variante, testes offline Windows, inferência Qwen3 Chat offline, Restore, toolchain/build Rust, dotnet publish, asset integrity, native bundle, uBlock Edge, cue timeline, ZIP portable, upload Windows e upload portable. Última observação: Build Windows installer em andamento.
- Os runs continuam IN_PROGRESS até a última leitura; instaladores e verificador final de três artefatos ainda não estavam concluídos. Não marcar release final aprovado até resultado terminal e inventário confirmar 3 artefatos de cada branch.
- Os commits funcionais / workflow permanecem: Equipe defa721; Principal 84f7077. HEAD documental Equipe f800325 não alterou código e não substituiu o SHA usado pelo run #3160.
- Próxima ação: aguardar término de Inno Setup/upload/verificador; conferir artifact names, IDs, SHA/digest e tamanhos. Corrigir sem cancelar outra branch.
- N8.4 continua pendente: requirements-bootstrap não é lock transitive hash e modelo requer trust manifest completo. N8.5 smoke ASR cantado PT-BR real está condicionado a áudio autorizado. N9.3 ainda precisa testes WER/CER de substituição/omissão/inserção e separar ausência de dado de zero. N10 holdout/provider real pendente. N8.6/N8.7 permanecem bloqueados por licença dos pesos/separador. Score acústico 92/100 permanece.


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
- O upload portable exigiu corrigir o contexto do campo `with.path`, pois o PowerShell não interpola variáveis nesse campo. O gate final consulta a API de Actions e falha se faltar um artefato.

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


# CHECKPOINT DE RETOMADA — 09/12/2026 — FECHAMENTO DAS BUILDS #3160/#3161

## Última compilação confirmada
- Equipe: run #3160, ID 48208429054, SHA executado `defa721235c65c1ae3a64e4e9f64f4509e1e2bf5`, cloud-worker-tests SUCCESS e build SUCCESS.
- Principal: run #3161, ID 48208451736, SHA executado `84f707730d5a0f7fe551da9efcc48f3d17e87c47`, cloud-worker-tests SUCCESS e build SUCCESS.
- Os seis artefatos foram conferidos na API de Actions, com nomes e SHA-256:

### Equipe
- Windows x64 — artifact ID `16239368366`; 88,207,695 bytes; SHA-256 `ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776`.
- Portable ZIP — ID `16238553456`; 88,204,430 bytes; SHA-256 `d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7`.
- Installer — ID `16239772237`; 62,686,075 bytes; SHA-256 `c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4`.

### Principal
- Windows x64 — artifact ID `16240836454`; 88,183,545 bytes; SHA-256 `18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc`.
- Portable ZIP — ID `16240425663`; 88,182,740 bytes; SHA-256 `27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346`.
- Installer — ID `16239463380`; 62,669,515 bytes; SHA-256 `c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598`.

## Lotes já implementados — não reiniciar
- N8.3: Qwen3 ASR worker client/bootstrap base e seus gates existentes. Atenção: não confundir Qwen3 Chat offline com Qwen3-ASR cantado.
- N9.1: planner/executor de recuperação por janelas existente.
- N9.2: AlignmentRecoveryShadowCoordinator integrado em modo shadow-only; valida hashes/identidade de áudio, letra, recording, candidate, engine, model revision, idioma e duração; não escreve/promove WordCue nem altera timeline ativa.
- N9.3 base: LyricSyncBenchmarkService com WER/CER, substituições e P95/máximo de desvio temporal. Cobertura atual ainda sintética; faltam casos lexicais não-zero e proveniência/dataset ampliados.
- Packaging: seleção dinâmica Principal/Equipe, nome próprio do instalador Principal, upload ZIP com expressão GitHub correta e gate que exige os três artefatos publicados.
- Testes CI aprovados em #3160/#3161 incluem .NET/offline, C# lint, paridade IA, asset integrity, WhisperX evaluator, manifesto Qwen, Cloudflare Worker, formulário público, controle remoto mobile, build Windows, publish, bundle nativo, Edge extension, timeline e empacotamento.

## Sequência de lotes restantes — executar em ciclos com o máximo de trabalho seguro
1. N8.4 — resolver lock Python transitive completo com hashes e trust manifest do modelo; fail-closed, sem inventar hashes. Worker continua inelegível até todas as dependências e artefatos estarem verificados.
2. N9.3a — adicionar testes WER/CER de substituição, omissão, inserção e desvio temporal não-zero; distinguir medição ausente (null) de zero. Ampliar provenance, corpus manifest e cobertura sem declarar precisão acústica real com fixtures.
3. N8.5 — harness Qwen3-ASR Windows CPU offline com SHA de áudio/modelo/runtime, timeout, cancelamento, duração, CPU/RSS e JSON validado. Smoke real de canto PT-BR somente com amostra autorizada e identificada; Qwen3 Chat não satisfaz este gate.
4. N10 — validação de identidade/proveniência, abstenção, provider confiável e holdout independente pré-registrado; nenhuma promoção automática sem evidência real.
5. N8.6 — auditoria legal/técnica de separador vocal e pesos exatos. Demucs/pesos continuam bloqueados até licença verificável e aprovação.
6. N8.7 — geração/validação de stems somente após N8.6 aprovado; WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento, SHA/proveniência e staging isolado. Não gerar stem fictício.
7. Testes físicos finais: Intel i5 e Xeon, áudio cantado PT-BR autorizado, sincronização real, Holyrics/projeção, controle remoto, biblioteca/offline e comparação Principal/Equipe.
8. Fechamento: registrar resultados reais, hashes, limitações e checklist de release. Score acústico permanece 92/100 até evidência independente e aceite físico.

## Comandos e procedimento obrigatório de retomada
- Entrada da próxima conversa: o usuário enviará apenas a última compilação/Action. Identificar run ID, número, branch e SHA automaticamente; não pedir para repetir histórico nem reiniciar etapas.
- Consultar HEAD das duas branches e ler, antes de qualquer mudança: `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_IA_OFFLINE_ONLINE.md`, `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md` e `docs/N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md`; procurar também `AGENTS.md` e instruções específicas da branch.
- Confirmar se há Actions ativas antes de publicar código; `cancel-in-progress: true` pode cancelar o run anterior da mesma branch. Fazer commits sequenciais por branch, aguardando resultado terminal.
- Implementar e validar primeiro em uma branch; portar seletivamente para a outra, preservando as diferenças Principal/esquerda e Equipe/direita.
- Rodar testes offline, lint, paridade IA, assets, WhisperX, Qwen manifest, Cloudflare/Playwright e Windows build; inspecionar jobs e logs, não inferir sucesso pelo commit.
- Conferir inventário da API: exatamente três artefatos por variante (Windows x64, portable ZIP, installer), nomes corretos e digests registrados.
- Ao terminar cada ciclo, atualizar cronologicamente estes cinco arquivos de checkpoint/comando em ambas as branches.
- Nunca alterar `main`, fazer merge, ou modificar XAML/geometria/layout, player, projeção, cues/timeline ativa, sincronismo manual, fallback, biblioteca ou Android sem pedido explícito.
- Não misturar Lyravoxen com ArteMica ou quizzes. Sem APIs pagas ou nuvem obrigatória; inferência local/offline quando disponível. Não presumir AVX2/GPU; medir.
- Não declarar 100% ou aumentar score sem dados reais. CI verde e fixture sintética não provam sincronização acústica.

## Estado de retomada
A etapa de compilação/empacotamento Principal e Equipe está concluída e os seis artefatos foram confirmados. Próxima etapa: N8.4 + N9.3a como primeiro ciclo paralelo de implementação; N8.5 harness em seguida/concorrente somente se arquivos independentes e gates permitirem. N10 depende de holdout/provider. N8.6/N8.7 ficam bloqueados por licença. Score 92/100. Os testes físicos permanecem pendentes.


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


## N8.4a — comparação lexical local da saída ASR com a letra (09/12/2026)
- Subetapa pré-registrada em `docs/N8_4A_ASR_LEXICAL_RECONCILIATION.md`.
- Adicionar serviço C# puro para comparar a transcrição ASR com a letra cadastrada, preservar repetições, ignorar cabeçalhos conhecidos e calcular WER/CER + contagens de substituição/inserção/omissão.
- O serviço é diagnóstico lexical apenas: sem timestamps, WordCue, confiança acústica, rede, runtime Python ou promoção; sempre exige revisão humana.
- Testes determinísticos de correspondência exata, acentos PT-BR, refrão repetido, erros lexicais e limites de processamento.
- N8.4 runtime continua bloqueado pelo lock transitive com hashes reais; N8.5 depende de inferência real offline e áudio cantado autorizado; N8.6/N8.7 dependem da licença exata dos pesos do separador.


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

 
## 09/12/2026 — Continuidade: Lotes 00–03 conferidos; próximo foco Lotes 04–09
- Retomada a partir da execução Windows #3179 / run `48221322749`, commit `df8ce44f77a902ccde6ff1735f73f27e5a540eee`, branch `feature/ai-sync-equipe-right`. Jobs `cloud-worker-tests` e `build`: SUCCESS. Artefatos Equipe confirmados: portable ID `16246520173`, Windows x64 ID `16246085763`, instalador ID `16244794159`. O build não comprova teste real de sincronismo acústico.
- Lotes 00–03 estão documentados na issue #159 e no arquivo `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md` (commit checkpoint `5bf06a80d00098ec0c795cf49f2f2da928d3a4f4`).
- Lote 00: diagnóstico Whisper/player com cadeia interna e inventário; falha de carga nativa ainda sem causa concreta no PC.
- Lote 01: autoplay manual e eventos de identidade do player; precisa teste físico.
- Lote 02: inventário/runtime Whisper; nenhuma comprovação física i5/Xeon/AVX2/sem AVX2.
- Lote 03: troca de videoId em playlist/radio limpa cues antigas e prepara a faixa nova; sem reconhecimento de cover/composição por áudio ainda.
- Auditoria confirmou que LiveAudioTranscriptionService captura o mix via WASAPI, segmenta a cada 5 s e Whisper retorna tokens; UI usa deslocamento estimado fixo de 0,5 s e pode criar tempos para linhas puladas (NeedsReview). Esse rascunho não é tempo acústico observado nem justifica projeção automática antecipada. O caminho manual deve ser preservado.
- O orquestrador N7, Qwen3-ASR, WhisperX, Turbo-Lyrics, mVocalToolkit e recovery permanecem shadow/preview ou sem adaptador real conectado à rota de playback. Qwen3 runtime permanece bloqueado por falta de lock transitive com hashes reais; separador vocal bloqueado por licença dos pesos.
- Próximos lotes: 04 composição/cover recognition para playback instrumental; 05 letra e referência cantada licenciada; 06 alinhamento de vocal com timeline por ocorrência e sem timestamps inventados; 07 scheduler de pré-projeção com lead ~1 s medido; 08 integração Ao Vivo/Próxima/Cadastro aditiva; 09 corpus autorizado PT-BR e validação em hardware. A especificação detalhada está em `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md`.
- Principal HEAD consultado: `dd213f5e09d3d6cd0deaf0f05fec861d97c5d7a9`; os Lotes 01–03 ainda precisam de portagem seletiva depois da validação terminal da Equipe. Preservar botão esquerdo/direito e não alterar XAML.
- Sem merge, sem main, sem Android, sem alteração de layout. Score de evidência acústica permanece 92/100; sem atualização de percentual por CI ou fixtures sintéticas.


## 09/12/2026 — Lote 04: auditoria do fingerprint e gate de cover recognition
- Reaproveitar, não duplicar, `LocalAudioFingerprintService` (blob `06cd3ab9ba2e1dc630ae6d7962fa936f2c16ff68`). Ele cria SHA-256 de conteúdo normalizado para identidade de gravação idêntica e calcula chroma temporal em 12/48 segmentos, hash global invariante a transposição e sequência de 48 segmentos comparável por DTW com rotações de pitch class.
- Comentários do serviço definem arrangement hash/features como descoberta de candidatos somente; não validam nem aplicam perfil.
- `SyncProfileStore.FindBestExactArrangementAsync` ainda exige igualdade exata do fingerprint de arranjo e revisão da letra; `ValidatedSyncProfileApplicator` mantém o mesmo gate. O comparador de chroma não tem chamada de produção confirmada nem teste dedicado no TimelineTests (busca de usages + inspeção dos testes não encontrou referência).
- Lote 04, sublote 04.1: criar suíte específica de semelhança musical com fixtures determinísticas para identidade exata, cover/transposição, mudança moderada de andamento, arranjo diferente e negativos difíceis (música distinta com progressão comum, silêncio, ruído, áudio curto, intro diferente). Registrar limiares e margem entre primeiro/segundo candidato; não validar perfil nem transferir timing.
- Lote 04, sublote 04.2: estender a representação para comparação subsequencial/recortes de duração diferente e variação de introdução, com abstention quando score/margem/duração/evidência insuficientes. Testes devem quantificar falso positivo/negativo; sem corpus autorizado, somente resultados sintéticos não contam como prova acústica.
- Lote 05 deve consumir apenas identidade de composição como evidência para localizar letra e referência vocal, sem herdar tempo da gravação de origem. Lote 06/07 seguem separados.
- Pesquisa/licença: Essentia, turbo-lyrics e demais candidatos estão somente documentados; não adicionar dependência/weights sem licença exata, runtime Windows e validação Intel. Não usar código AGPL ou pesos NC no produto.
- Nenhuma alteração de código neste sublote; auditoria concluiu com bloqueio de integração. Checkpoint detalhado: `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md`.


## 09/12/2026 — Revisão dos gates dos Lotes 05–09
- Lote 05 (letra/referência): `LyricsPreviewService` pode sugerir letras e metadados, mas título/intérprete ou semelhança de arranjo não provam que a composição/versão é a correta. Manter origem/licença, composição, versão, lyric revision e occurrence map separados. Fonte sem licença clara não pode produzir projeção automática.
- Lote 06 (alinhamento): `TurboLyricsLocalService.AlignReferenceAsync` exige vocalStemWavPath e referência; parser valida saída, mas serviço entrega preview e não insere cues. `VocalStemManifestValidator` garante integridade do stem, mas não cria o stem. `WhisperX` e `WordCueAligner` não podem ser descritos como alinhadores cantados calibrados em PT-BR.
- Lote 07 (pré-projeção): `ProjectionLeadSeconds` e o bloco atual existem, mas o reconhecimento ao vivo envia bloco observado sem scheduler de lead calibrado; offset +0,5s e linhas puladas são estimativas. Criar serviço isolado de agendamento/telemetria antes de conectá-lo ao player; medir target/actual lead, late/early, duplicated/missed lines, P50/P95/max e drift. Sem dados confiáveis, fail closed.
- Lote 08 (integração): contrato esperado deve carregar sessionId/videoId/source recording/composition/lyrics revision/occurrence map e cancelar jobs imediatamente na troca de vídeo. Implementar aditivo depois de Lotes 04–07, sem alterar manual sync/fallback ou layouts.
- Lote 09 (aceite): benchmark existente exige duas anotações independentes e adjudicação; exige corpus PT-BR autorizado. Sem material, reportar blocked, não zero-error nem PASS. Corpus: mínimo 3 gravações; referência cantada e playback instrumental pareados; duas anotações humanas por áudio e adjudicação, preservando privacidade e não comitar áudio/letra/stem ao Git.
- Workable without real audio: contract validation, deterministic tests of invalidation/cancellation, synthetic signal smoke for numeric correctness only, worker lifecycle/timeout, schema/manifest/lock gates, diagnostic packaging. Not evidence of singing accuracy.
- Next code candidate (after new pre-registration): Lote 07a isolated projection scheduler + metrics model/unit tests, not yet wired to existing live projection. This avoids changing current manual/live path before the lead logic has a testable clock contract. Do not count as fully completed Lote 07.


## Pré-registro — Lote 07a: scheduler de pré-projeção isolado
- Objetivo restrito: criar serviço puro e testável que, a partir de posição absoluta do player, estado de reprodução, lista validada de cues e número de linhas, determina janela para preparar próximo bloco e mede lead observado versus alvo. Padrão de bloco: 4 linhas; alvo de preparação: ~1 s antes da primeira linha do próximo bloco, configurável.
- O scheduler não pode enviar texto ao monitor/Holyrics, alterar cues, aplicar perfil ou se conectar ao fluxo ativo nesta etapa. Entrada deve declarar fonte dos cues e recusar `NeedsReview`, tempos estimados, cue inválido ou sessão/VideoId divergente. Não inventar timestamp para linha sem evidência.
- Saída: plano imutável com sessionId/videoId, índice de bloco atual/próximo, horário de preparação (posição absoluta), lead alvo, estado e reason code. Telemetria registra target lead, actual lead, delta, early/late, missed/duplicate e drift. Sem clock válido/tocando, nenhum plano é emitido.
- Testes puros no `Lyravoxen.TimelineTests`: boundaries, pausa/buffering/cued, seek para frente/atrás, cue NeedsReview, identidade/session mismatch, bloco com menos de 4 linhas, bloco final, relógio regressivo e atraso. Fixtures sintéticas validam somente aritmética/contratos; não provam precisão musical.
- Arquivos previstos: novo `Models/ProjectionScheduleContracts.cs`, novo `Services/ValidatedProjectionScheduler.cs`, TimelineTests csproj e Program.cs. Não editar `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.PlayerIdentity.cs`, Holyrics, `LiveAudioTranscriptionService` ou `AutoSyncPlanner` nesta etapa.
- Gate: cloud test + Windows build; no próximo lote, revisão manual de diff e teste físico para validar o relógio. Manter manual sync e caminho atual intactos.


## 09/12/2026 — Lote 07a codificado; CI #3180 aguardando término do teste móvel
- Código commit `5bd6c93d5a51b63e2997ec3dabf92e2beea0191e` na `feature/ai-sync-equipe-right`; arquivos novos `ProjectionScheduleContracts.cs` e `ValidatedProjectionScheduler.cs`; ampliados `Lyravoxen.TimelineTests.csproj` e `Program.cs`. Um único commit atômico, sem cancelar workflows prévios.
- Serviço é puro e não está ligado ao player/monitor/Holyrics. Exige SessionId/VideoId/revisão da letra exatos, profile Validated, timing source AcousticObserved e estado Playing; rejeita pause/buffering/cued, NeedsReview, Estimated, relógio inválido, identidade divergente e ausência de bloco seguinte. Mede lead previsto/real e sinaliza preparo antecipado/atrasado/alvo perdido.
- 16 assertions novas foram incluídas para janela, estado, identidade, letra, revisão, timestamp estimado, bloco final e telemetria. Sintéticas apenas validam aritmética e gates, não sincronismo musical.
- CI #3180 / run `48223658655` no SHA acima: no último estado consultado, `cloud-worker-tests` IN_PROGRESS; 16 de 21 steps concluídos com sucesso, incluindo Test offline media service, C# static checks, AI tech parity, assets, WhisperX, Qwen, Cloudflare Worker, Chromium e public request form. Step `Test mobile remote page` ainda IN_PROGRESS; steps de post-job pendentes. Job Windows build ainda não iniciou. Não declarar CI ou lote aprovado até run COMPLETED/SUCCESS e artefatos.
- Logs do step móvel retornam BlobNotFound no endpoint temporário, portanto não foi possível inspecionar output. Não assumir travamento nem falha.
- Revisão estática do scheduler identificou pendência antes de aprovar: lote atual agrupa contagem de linhas sem impor fronteiras de SectionId/OccurrenceIndex. Próximo ajuste deve impedir que bloco avance para seção/ocorrência seguinte e acrescentar teste de refrão repetido. Não fazer novo push enquanto #3180 estiver ativo para evitar cancel-in-progress; fazer correção consolidada depois do término/diagnóstico.
- Não editados MainWindow, XAML, PlayerIdentity, LiveAudioTranscriptionService, AutoSyncPlanner, Holyrics ou perfil ativo. Sincronismo manual e fallback permanecem inalterados. Score acústico oficial continua 92/100.
- Próxima ação após CI #3180: (1) fechar/ler resultado cloud e build; (2) patch único para seção/ocorrência no scheduler e teste; (3) CI novo; (4) depois definir portagem seletiva para Principal. Lotes 04–06 e 08–09 ainda pendentes conforme este checkpoint.


## 09/12/2026 — Atualização de requisito de blocos e referências externas
- Blocos de projeção usam configuração ativa de 1–10 linhas; quatro linhas foi somente exemplo. Não fixar quatro. Cada bloco sucessivo deve avançar sem repetir texto anterior, mas repetições reais da música (por exemplo, refrão) precisam ser representadas por OccurrenceIndex distinto.
- Scheduler deve agrupar por SectionId e OccurrenceIndex; nunca atravessar a fronteira. O bloco seguinte deve ser preparado antes do início da próxima ocorrência vocal, com lead medido pelo relógio do player. O scheduler isolado atual não é ainda integração funcional.
- Pesquisa arquitetural: singhouse/singhouse, GiacoBot/AutoKaraoke, Ax-Easy/Ax-Easy-Lyricist-Sync-Desktop, osmanahmadxai/open-karaoke. Revisar separadamente licença de código, modelos/pesos, datasets, runtime e redistribuição. Não copiar componente AGPL/NC para pacote incompatível. Repositórios não são dependências aprovadas.
- Limites: pesquisa e engenharia reversa apenas de interfaces/formats públicos e interoperabilidade lícita; sem Dark Web, vazamentos, bypass de DRM/autenticação ou materiais de procedência duvidosa.
- Próximos passos: (1) concluir correção 07a por seção/ocorrência com linhas 1–10; (2) Lote 04.1: validar fingerprint existente para candidatos de cover e negativos difíceis; (3) Lote 04.2: matching subsequencial/intro variável com abstention; (4) Lote 05: resolver letra/referência vocal com origem/licença; (5) Lote 06: alinhamento de canto + stem automático licenciado; (6) Lote 07: buffer contínuo configurável e scheduler; (7) Lote 08 integração aditiva; (8) Lote 09 corpus e hardware. Não avançar integração de projeção antes da evidência.


## Pesquisa técnica complementar (09/12/2026)
- Ver relatório detalhado em docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md.
- Candidato prioritário de alinhamento em mix vocal: w2v-BERT 2.0 Music Lyrics CTC (MIT) com export ONNX INT8 CPU (cerca de 587 MB); treinamento não documentado, sem avaliação PT-BR específica e offsets de palavras não confiáveis. Ainda não aprovado para incorporação.
- Turbo-Lyrics (MIT) tem caminho CPU e modelo CTC português Apache-2.0, mas requer stem vocal e o modelo português é treinado para fala, não especificamente canto.
- Qwen3-ASR Apache-2.0 suporta português e música com canto, mas sem benchmark PT-BR cantado; ForcedAligner é de fala.
- Sylla-600M é GPL-3.0, sem resultado PT-BR e com corpus de gravações comerciais não distribuído; apenas referência de pesquisa.
- Essentia é AGPLv3 para uso não comercial e modelos CC BY-NC-SA; CoversBR oferece metadados/features, não áudio, sob CC BY-NC-SA. Não incluir esses componentes/dados na distribuição sem licenças compatíveis.


## 09/12/2026 — Atualização após CI #3182
- Lote 07a: bloco configurável 1–10, sem cruzar seção/ocorrência, com reinício do índice no próximo bloco; CI #3181 e #3182 passaram. Não integrado ao player.
- Lote 04.1 inicial preparado: comparador de chroma testável e regressões sintéticas para mesma sequência, transposição, sequência não relacionada, silêncio e payload inválido. Próxima etapa é ampliar para negativos difíceis e margem top-1/top-2 sem calibrar thresholds com dados sintéticos.
- Lote 04.2: subsequência/recortes/intro variável e caminho de mapeamento de tempo entre gravação vocal e playback instrumental.
- Pesquisa técnica e revisão de licenças em `docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md`.

 
## Rodada 10/12/2026 — retomada após Windows build #3477
- Entrada: build #3477 / run 48487725881 / commit eacc6f3, correção somente de fixture Vagalume. Não é evidência de sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (run #3347 / 48364368282 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (run #3346 / 48364357971 SUCCESS).
- Estado preservado: N8.3 worker Qwen3-ASR scaffold; N9.1 planner/executor; N9.2 shadow coordinator; N9.3 base benchmark. Não reiniciar.
- Ordem do checkpoint mais recente: N8.4 lock transitivo/hashes/trust manifest; N9.3a regressões WER/CER e erro temporal não-zero; N8.5 harness Windows CPU; N10 holdout/calibração; N8.6/N8.7 bloqueados por licença.
- N8.4 permanece BLOQUEADO: requirements-bootstrap.txt fixa apenas qwen-asr==0.0.6; não há requirements.lock nem hashes transitivos por wheel/plataforma. Não inventar hashes e não habilitar Qwen3-ASR para produção.
- N9.3a acrescenta fixtures sintéticas exclusivamente para provar cálculo/semântica de benchmark; não representam gravação musical nem corpus autorizado. RequiresHumanReview continua obrigatório.
- Testes do manifesto usam arquivos temporários sintéticos apenas para verificar contrato de SHA-256, separação áudio/letra, caminho, idioma e referências de consentimento/direitos. Não declarar corpus PT-BR validado.
- Não alterar engine ativa, WordCue/timeline/projeção de runtime, XAML, player, sync manual/fallback, layouts, main ou Android/APK.
- Score acústico oficial permanece 92/100; teste físico e corpus real autorizado seguem pendentes.

 
## N8.5 — harness de execução do cliente Qwen3-ASR (10/12/2026)
- Adicionado harness controlado de processo para o cliente Qwen3AsrWorkerClient: sucesso JSON vinculado ao SHA de áudio, erro JSON, exit code falho, timeout, cancelamento e digest do manifesto inválido.
- O harness executa o próprio binário de teste em modo worker controlado, sem shell, sem Python, sem pacote Qwen instalado e sem baixar ou carregar pesos. Essa camada valida apenas o contrato de processo/JSON/timeout/cancelamento.
- NÃO é smoke de inferência Qwen3-ASR; não prova instalação, execução CPU, desempenho ou precisão em canto PT-BR.
- Smoke real permanece bloqueado até lock transitivo/hashes (N8.4), manifesto confiável com arquivos reais, e gravação cantada PT-BR autorizada.
- N8.6/N8.7 seguem bloqueados pela licença dos pesos/separador vocal.
- N10 holdout independente e avaliador externo confiável continua pré-condição de promoção.
- Score acústico 92/100, sem alteração.


## Correção N8.5 harness após Actions #3480 (10/12/2026)
- O primeiro ensaio #3480 alcançou e aprovou testes N9.3a, mas falhou na primeira chamada RunAsync porque não encaminhava o argumento de worker-success para o processo filho. O binário iniciou o fluxo normal e o timeout atuou como proteção.
- Corrigida a chamada para encaminhar explicitamente `--offline-test-qwen-worker-success`; removido bloco morto que não afirmava nada.
- Próxima CI deve verificar JSON válido, JSON inválido, exit code 2, timeout, cancelamento e digest malformado.
- Contrato de processo apenas: não prova inferência Qwen, CPU/RAM, nem qualidade de canto.


## Correção N8.5 — respeitar a API pública do cliente (10/12/2026)
- Run #3481 expôs que Qwen3AsrWorkerClient.RunAsync não aceita argumento customizado; apenas EngineExecutorContract recebe arguments. Corrigido o desenho do harness para não injetar assinatura inexistente.
- O harness agora valida saída JSON malformada usando ParseOutput no retorno controlado do processo, exit code falho, timeout e cancelamento no EngineExecutorContract; valida digest inválido e worker ausente diretamente pela API pública RunAsync, antes do launch.
- Nenhum teste afirma que os bytes/worker sintético fazem ASR; os testes permanecem limitados a processo, validação, timeout e cancelamento.


## Estado consolidado da rodada — 10/12/2026 (atualizado após #3479 e #3482)

### Commits enviados
- Equipe N9.3a: `f99e166c2ba735727ad4cd157c85622a91f92870` — benchmark lexical/temporal ligado ao projeto de testes isolado.
- Principal N9.3a: `f84f3daf05f56e5613a1ab357341529f0b83704a` — portagem seletiva, layout independente preservado.
- Equipe N8.5 tentativa inicial: `22082ac3dc404630085719731f04621a57ea6b08` — #3480 falhou por timeout no subcomando fixture.
- Equipe N8.5 tentativa 2: `945f72c9c3850bf59a6af5279d3ea00d1c944be0` — #3481 falhou por argumento inexistente na API pública RunAsync.
- Equipe N8.5 correção atual: `e9ceefe27088386869838e4cc39857d821ff2338` — respeita API pública; ParseOutput recebe JSON controlado; timeout/cancelamento ficam no EngineExecutorContract. Run #3482 já passou cloud-worker-tests e está em build Windows.

### CI e artifacts
- Principal #3479 / run `48575250966` / SHA `f84f3daf05f56e5613a1ab357341529f0b83704a`: **COMPLETED / SUCCESS**. Cloud Worker e build Windows passaram, incluindo testes transacionais, Qwen Chat offline, Restore, build nativo, assets, Test cue timeline, installer e verificação dos três artifacts.
  - Windows x64 artifact `16420660387`, 88,192,105 bytes, SHA-256 `842052da0392bfc5583ee881f983baa42b96da2302d61d5ddb773ebbb271c7a4`.
  - Portable ZIP artifact `16418848185`, 88,189,970 bytes, SHA-256 `777908eceb7b7cfa023ce96326c9f2c83dbc08945328e6b38d3f8940d7f79b99`.
  - Installer artifact `16420655503`, 62,670,950 bytes, SHA-256 `a4d67ecd641ad528892d77a12ea0e3da7933e0dda6d4ec2b205a34675db151fc`.
- Equipe #3482 / run `48576546399` / SHA `e9ceefe27088386869838e4cc39857d821ff2338`: cloud-worker-tests **SUCCESS**; job Windows build **IN_PROGRESS** na última verificação. Sem artifacts ainda.
- Equipe #3478 foi CANCELLED por `cancel-in-progress` ao enviar outra revisão; #3480 e #3481 foram FAILURE diagnosticadas. Não contar como sucesso.

### Lotes e interpretação dos testes
- N9.3a: código implementado nas duas variantes. Logs #3480 mostraram aprovação de substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero e `null` versus zero; build #3479 validou o lado Principal em run terminal SUCCESS. Equipe aguarda build Windows #3482. Fixtures são sintéticas e não demonstram precisão em música.
- N8.5: harness de processo em validação na Equipe; #3482 precisa concluir build Windows e teste OfflineTests para considerar aprovado. Harness é apenas contrato de processo/JSON/timeout/cancelamento — não carrega Qwen, não faz inferência ASR e não mede canto.
- N8.4: BLOQUEADO até lock Python transitivo, hashes por wheel/plataforma e trust manifest real. Não inventar hashes.
- N10: BLOQUEADO até corpus cantado PT-BR autorizado, anotações independentes/adjudicação e avaliador confiável.
- N8.6/N8.7: BLOQUEADOS por licença dos pesos exatos de separação vocal.

### Restrições preservadas e próxima ação
- Nenhuma alteração em `main`, nenhum merge, nenhuma alteração em Android/APK, XAML/layout, player, projeção, cues/timeline ativa, sync manual ou fallback.
- Após término do #3482, portar seletivamente N8.5 para Principal, atualizar docs das duas variantes e executar CI própria da Principal.
- Depois dos gates N8, retomar os lotes musicais 04.1b/04.2: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento de cover/referência vocal para instrumental. Não integrar ao scheduler/projeção antes da evidência.
- Score acústico permanece **92/100**. Faltam corpus real autorizado, inferência cantada efetiva, holdout e ensaios físicos Intel i5/Xeon/Holyrics.


## Checkpoint final da rodada — Equipe (10/12/2026)
- Commit de código N9.3a: f99e166c2ba735727ad4cd157c85622a91f92870. Portagem N9.3a também validada na Principal pelo run #3479.
- N8.5 harness de processo: commit e9ceefe27088386869838e4cc39857d821ff2338, run #3482 / 48576546399 **COMPLETED / SUCCESS** nos jobs cloud-worker-tests e build Windows. A suíte OfflineTests, build, cue timeline, installer e verificação dos 3 artifacts terminaram com sucesso.
- Artefatos Equipe: Windows x64 ID 16420646579 (88,231,448 bytes; sha256 e5bd0c2097a5a6d749709a2485f898965913cd73cd977acda562e208d9cf1550); portable ID 16419997359 (88,229,623 bytes; sha256 f65cdceccdb64f299e3adbc181344d9c326b5d81a23fcaab62544ce134d6d3f2); installer ID 16418279637 (62,696,922 bytes; sha256 c8f3ce4f9e42754b5cba8ee9365ceb1fc349e01251ae99e3db655603ccaac16c).
- N8.5 aqui é somente harness de processo/JSON, timeout, cancelamento e validação prévia. Não instala/carrega Qwen, não faz inferência musical e não mede qualidade de canto.
- N8.4 permanece BLOCKED por ausência de lock transitivo/hash verificável de wheels e trust manifest completo; N10 por falta de corpus cantado autorizado/avaliador independente; N8.6/N8.7 por licença dos pesos exatos de separação.
- N9.3a usa fixtures sintéticas para testar a matemática WER/CER/temporal. Isso não representa acurácia acústica. Score permanece 92/100; ensaios reais i5/Xeon/Holyrics continuam pendentes.
- Preservados main, sem merge, Android/APK, UI/layout/XAML, player, cues runtime, projeção, sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** em Cloud Worker e Windows build. A suíte OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e validação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ZIP ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- Equipe N8.5 e N9.3a: run #3482 / `48576546399` **COMPLETED / SUCCESS**, com Cloud Worker, Windows build, Test cue timeline, installer e verificação dos 3 artifacts aprovados.
- Principal N9.3a: run #3479 / `48575250966` **COMPLETED / SUCCESS**. Resultado e artifacts também permanecem verificados.
- N9.3a está validado em ambos os branches. N8.5 está validado em ambos os branches, limitado ao harness de processo/JSON, timeout, cancelamento, validação de digest e caminhos. Não existe ainda smoke real Qwen3-ASR cantado.
- Falhas intermediárias não apagadas do histórico: Equipe #3478 CANCELLED por cancel-in-progress; #3480 e #3481 falhas de harness diagnosticadas/corrigidas. Principal #3483/#3484/#3485 falhas de contrato/asserção/fonte, corrigidas antes do #3486 verde.
- N8.4 permanece BLOCKED por lock Python transitivo/hash e trust manifest; N10 por corpus cantado PT-BR autorizado e avaliador independente; N8.6/N8.7 pelo licensing dos pesos de separação vocal.
- Score acústico oficial segue **92/100**. Fixtures sintéticas, CI e sucesso de compilação não são prova de sincronismo musical real. Pendente: benchmark cantado autorizado, ensaio físico Intel i5/Xeon, playback instrumental e aceitação Holyrics.
- Escopo preservado: sem main, merge, Android/APK, mudanças de UI/XAML/layout, player, projeção, cues/timeline ativos, sync manual ou fallback.
- Próxima etapa de engenharia: retomar 04.1b/04.2 em Equipe, com negativos difíceis, ranking top-1/top-2, margem e abstenção, depois mapeamento de referência vocal para playback instrumental. Manter somente descoberta/diagnóstico até dados reais e gates legais/qualidade passarem.


## Rodada de avanço — lotes 04.1b/04.2 (10/12/2026)
- 04.1b ampliado com testes determinísticos para transposição global, negativo difícil não-transposto, empate top-1/top-2 com abstenção, ordenação estável e limiar não finito; features malformadas nunca promovem candidato.
- 04.2 recebeu suíte de diagnóstico vocal→instrumental: offset constante versus drift acumulado, ocorrência de refrão distinta, camada lead/backing, identidade parcial inválida e compatibilidade legada sem identidade.
- Escopo exclusivamente de testes de diagnóstico/ranking; não toca player, scheduler, cues ativos, projeção, sincronismo manual/fallback, UI ou APK. Fixtures são sintéticas e não alteram score acústico 92/100.
- Próxima etapa: CI na Equipe; corrigir somente falhas reproduzíveis. Depois portar seletivamente para Principal, sem pushes concorrentes durante Actions.


## 10/12/2026 — Atualização após build #3522 e lote 14.3A
- #3522 (run 48619706903; Original Left; SHA 4aa72876acfe468a794e1359737e56e771d49628) terminal SUCCESS nos jobs cloud-worker-tests e build Windows, três artefatos verificados. O diff foi de importação de áudio/letra/legenda; não é prova acústica.
- Execução principal continua Equipe primeiro e Original Left depois, por portagem seletiva.
- 14.3A introduziu PlaybackReferenceMapper e testes de monotonicidade, offset, drift, ocorrência repetida e abstenção. É diagnóstico de âncoras de referência vocal→instrumental já fornecidas, não extração acústica, não geração de cues e não autorização de projeção.
- Commits Equipe: eea4a1eab4ffd9131ec001bf149d399c817c6a2b; 3edd5822a62b92ca7aae2502687491472379e670; 6f86f6e5996259a496b9880d89cae1138cc2ccde; a6d68db2f237d40008426b182e4bd6ab5ea92270; docs 9d60f0f2ac6fc0f284f39b7bb04a987f0688703b, 61bc0ac0e26fbd6beb89da052ef7367b3380594f e 3a5f750fd2603d4d06cca441ac3daba40fcbdbb7.
- Gate seguinte: conferir a nova CI Equipe terminal; corrigir eventuais falhas; depois Lote 14.3B para extrair/alinha âncoras por subsequência/cross-similarity em features reais de áudio autorizado. Proibido inferir âncoras a partir de fixtures sintéticas.
- Score 92/100 permanece; CI e fixtures sintéticas não mudam score.


## Correção da CI #3526 — 10/12/2026
- Run 48622699924 / SHA a6d68db2f237d40008426b182e4bd6ab5ea92270: cloud-worker-tests FAILED no `dotnet run` por NETSDK1022: `PlaybackReferenceMapperTests.cs` foi incluído explicitamente no csproj e automaticamente pelo SDK. Não houve erro de lógica do mapper ainda; build Windows foi skipped e sem artifacts.
- Corrigido removendo apenas o `<Compile Include="PlaybackReferenceMapperTests.cs" />` redundante. O SDK continua incluindo o arquivo de teste por default; a referência ao serviço fora do diretório de testes permanece explícita.
- Correção commit: 723128aac73d0e274233bd564655186addd65b9c. Próxima CI ainda precisa confirmar compile, execução das assertions e Windows build. Não declarar lote aprovado até run terminal SUCCESS.


## Correção CI #3527 — classe de teste fora do projeto (10/12/2026)
- Run 48622923519 revelou CS0103: PlaybackReferenceMapperTests não estava visível, pois o SDK inclui arquivos implícitos somente do diretório do projeto e a classe separada ficava numa subpasta/fora do compile glob esperado após organização específica. O step OfflineTests falhou; build foi pulado; sem artifacts.
- Correção consolidada: movida a classe de assertions do mapper para o final do Program.cs, arquivo já compilado no projeto; chamada direta removida e teste invocado no próprio runner. Removido o arquivo auxiliar redundante PlaybackReferenceMapperTests.cs. O serviço PlaybackReferenceMapper.cs permanece ligado explicitamente via csproj.
- Commits corretivos: Program.cs 912d8a24fe9be55181756d0b003fb6423c00c47d; remoção do arquivo auxiliar 8064585706b1303cc7fabc84a6b22ced5b398466. Próxima CI deve validar compile + asserts + Windows build. Ainda não declarar 14.3A aprovado.


## Interrupção operacional #3528 — 10/12/2026
- Run 48623101674 / #3528 / SHA 912d8a24fe9be55181756d0b003fb6423c00c47d foi CANCELLED por `cancel-in-progress` quando os commits documentais subsequentes foram enviados. Os jobs cloud-worker-tests e build ficaram cancelados; não existe resultado sobre a correção compilada neste run.
- Para evitar mais cancelamentos: encerrar pré-registro documental em um commit único antes da próxima alteração de código; enviar um único commit de código consolidado por branch; não atualizar documentos enquanto Actions estiver em andamento. Atualizações documentais serão feitas somente após CI terminal.
- A correção de runner está no HEAD de Equipe, mas não foi efetivamente testada pela #3528. A próxima ação é inspecionar os refs/HEAD e disparar uma única CI consolidada; aguardar terminal SUCCESS/FAILURE antes de qualquer outro push.


## 10/12/2026 — Correção consolidada antes do novo gate Equipe
- Run #3528 foi cancelada por novos pushes, sem resultado de teste; registrar apenas CANCELLED.
- Nova consolidação do lote 14.3A: `Program.cs` contém agora método `TestPlaybackReferenceMapper()` e chamada explícita no runner (commit c33ebe4497010d71be186713d293bb7771c097ef). O teste não depende de arquivo auxiliar externo. `PlaybackReferenceMapper.cs` agora rejeita conflito de SectionId dentro de uma mesma OccurrenceId (commit b80d7a2a1e784fa28b299d64f91c9db689b44787).
- O serviço mapeia somente âncoras fornecidas; não encontra âncoras em áudio, não cria cues nem libera projeção. O teste cobre offset, drift, repetição e abstenção, sem ser evidência acústica.
- Após estes commits, não enviar mais commits até a nova Actions terminar. Documentar somente após estado terminal. Ainda não declarar 14.3A concluído.


## Correção CI #3531 — C# top-level statements (10/12/2026)
- Run 48623352009 / #3531 / SHA c33ebe4497010d71be186713d293bb7771c097ef: `cloud-worker-tests` FAILURE em compile (`CS8803: Top-level statements must precede namespace and type declarations`); build Windows skipped, sem artifacts.
- Causa: o método `TestPlaybackReferenceMapper()` foi anexado depois de declarações de tipos ao fim do Program.cs. Corrigido movendo o método para a região de métodos top-level antes da primeira declaração de tipo, mantendo a chamada do teste no runner.
- Commit da correção: c367095d0a7b5f02b15c2db8551352fe17ceeb3f. Não foi enviado commit posterior ainda; a próxima CI deve confirmar a compilação/testes e Windows build. O lote segue em validação.


## Ajuste da correção CS8803 — 10/12/2026
- Revisão do HEAD posterior à primeira correção constatou que o método `TestPlaybackReferenceMapper()` ainda permanecia após a primeira declaração de tipo; a posição anterior não tinha sido corrigida de fato. Foi movido agora para imediatamente antes de `sealed class StubHandler`, mantendo a chamada no runner.
- Novo commit: a76d9d8ca4d08d077bbc5bf37d987f8b48908634. Esta é a revisão estrutural efetiva. Nenhuma CI nova foi considerada ainda; aguardar execução sem novos pushes.


## Pré-registro de execução — 14.3A mapper em correção (10/12/2026)
- Última alteração de código: commit `181301619608207af8a9b36ee0c4c039824bb4d4`, que move `TestPlaybackReferenceMapper()` antes do primeiro tipo auxiliar, para a região de funções top-level estáticas.
- Runs anteriores #3526, #3527 e #3531/#3533 falharam por integração do teste (Compile duplicado, classe de teste fora do projeto e CS8803); #3528/#3530 canceladas. Nenhuma dessas runs aprova 14.3A.
- Aguardar a CI do commit de código e não enviar outro push durante execução. Só após terminal SUCCESS seguir para 14.3B; se falhar, corrigir a causa pelo log e consolidar novo push único.

## Reposicionamento efetivo do teste 14.3A — 10/12/2026
- Run #3533 / 48623636844 falhou novamente em CS8803 (Program.cs linha 2110) porque o método ainda estava depois de tipos auxiliares. O log do CI apontou a linha do método; inspeção do HEAD localizou o primeiro método top-level estático existente (`TestVocalStemManifestValidator`) antes da declaração de tipos.
- Correção efetiva: movido `TestPlaybackReferenceMapper()` para a região de funções top-level, imediatamente antes de `TestVocalStemManifestValidator`, no commit `181301619608207af8a9b36ee0c4c039824bb4d4`. Verificação estrutural: índice do novo método 33245, primeira classe auxiliar `StubHandler` no índice 35179.
- A CI #3533 ainda é FAILURE; esta nova alteração precisa de uma CI própria. Não houve PASS do lote 14.3A ainda.


## Correção estrutural final do teste 14.3A — 10/12/2026
- #3534 / 48623800051 falhou novamente em CS8803, agora apontando a linha 630: a região de funções top-level já tinha cruzado declarações de tipos. O método separado foi removido e suas assertions foram inseridas diretamente no runner top-level após `TestAlignmentRecoveryShadowCoordinator(root)`, antes de qualquer tipo. Não há mais função `TestPlaybackReferenceMapper()` nem chamada auxiliar; os asserts executam inline no mesmo corpo do programa.
- Commit corretivo: `508f70232c295d04c5f151e6fb92bcc8a1e25a42`. Próxima CI é o primeiro gate que pode validar essa estrutura. O serviço mapper permanece incluído no `.csproj`; score acústico 92/100 e estado musical pendente inalterados.


## Checkpoint validado #3538 — 10/12/2026
- Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/48624857868 — run id 48624857868; branch `feature/ai-sync-equipe-right`; commit `c04934edde4bb390987af13c319066f13abae6ba`.
- Resultado terminal: cloud-worker-tests success; Windows build success. Etapas relevantes com SUCCESS: OfflineTests, Help coverage, C# static checks, AI technology parity, assets/worker, WhisperX diagnostics, Qwen3-ASR guards, Cloudflare Worker, Playwright Chromium, formulário público e página remota; Windows: testes transacionais, inferência real Qwen3 offline, restore, Rust/native adblock, build, payload, bundle native engine, extensão oficial uBlock Origin Lite, cue timeline, ZIP portable, installer e verificação dos 3 artefatos.
- Artefatos publicados e íntegros:
- Lyravoxen-Equipe-Windows-x64: ID 16444269227; 88234542 bytes; expired=false.
- Lyravoxen-Equipe-Windows-x64-portable: ID 16444212883; 88233385 bytes; expired=false.
- Lyravoxen-Equipe-Installer-Windows-x64: ID 16443263519; 62701154 bytes; expired=false.
- `tests/Lyravoxen.OfflineTests/Program.cs` foi restaurado do checkpoint verde #3487 (`389bca6d59feae9bb0b17c0c99252e670e70e911`); a validação do mapper está isolada em `tests/PlaybackReferenceMapper.Tests/`, sem alterar a estrutura do runner original.
- Lote 14.3A: `PlaybackReferenceMapper` é diagnóstico-only. Recebe âncoras previamente fornecidas, valida monotonicidade/identidade de ocorrência e mede offset/resíduo; mantém `NeedsReview=true`. Não extrai âncoras do áudio, não gera WordCue, não aciona scheduler nem libera projeção. O projeto de teste separado ainda precisa de execução dedicada na CI antes de considerar suas assertions aprovadas.
- Limite: #3538 comprova testes cloud, testes da aplicação e build/empacotamento Windows da Equipe. Não comprova sincronismo acústico real voz→instrumental nem teste prático em PC i5/Xeon/Holyrics com gravações cantadas PT-BR autorizadas. Score acústico oficial permanece 92/100; não aumentar por CI ou fixtures.
- Próxima ação técnica: Lote 14.3B para extrair âncoras acústicas reais via alinhamento por subsequência/cross-similarity em gravações autorizadas pareadas vocal/instrumental; medir offset, P95, máximo e drift; manter shadow-only e abstenção quando ambíguo. Equipe primeiro; após CI verde e amostras reais, portagem seletiva para Original Left.
- Restrições mantidas: não alterar main, não mesclar, não alterar Android/APK, XAML/layout, player, timeline ativa, sync manual, projeção ou fallback.