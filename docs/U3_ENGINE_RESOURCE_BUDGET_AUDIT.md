> Protocolo obrigatório: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.

# U3 — Auditoria do orçamento de recursos por engine/modelo

**Data:** 08/12/2026  
**Status:** diagnóstico de arquitetura; nenhuma heurística nova aplicada.

## 1. Fotografia do código

### HardwareCapabilityProfile

O profile contém:
- OS, arquitetura do processo, CPU_IDENTIFIER, processadores lógicos;
- flags SSE, SSE2, AVX, AVX2, FMA, AVX-512F e F16C;
- AvailableMemoryBytes, MemoryLoadBytes e HighMemoryLoadThresholdBytes vindos de GC.GetGCMemoryInfo;
- snapshot de volume/staging via GetStorageSnapshot, adicionado em U2b.

**Semântica obrigatória:** AvailableMemoryBytes é TotalAvailableMemoryBytes do runtime GC. MemoryLoadBytes e HighMemoryLoadThresholdBytes também são métricas do GC. Nenhuma delas deve ser rotulada como RAM física livre do Windows. Espaço livre do volume é uma dimensão separada.

### AutonomousAlignmentOrchestrator

A elegibilidade atual exige engine instalada/ativada, suporte a canto/letra de referência/timestamps de palavra, idioma compatível, licença SPDX conhecida, hashes SHA-256 válidos e trust provider positivo.

A concorrência atual é calculada por regras genéricas:
- 1 worker se LogicalProcessors <= 2, AvailableMemoryBytes < 8 GiB ou AVX ausente;
- caso contrário, limite 2 workers se AvailableMemoryBytes < 16 GiB e 4 workers se >= 16 GiB;
- limitar também por RequestedMaximumConcurrency e metade dos processadores lógicos.

**Lacunas:** os limiares são genéricos e não derivados de medições por engine; não há memória mínima/recomendada por modelo, VRAM, espaço de staging por execução, pico P95, batch/contexto, buffers de áudio ou requisito explícito de ISA por runtime. O uso de AvailableMemoryBytes como orçamento aproximado do GC não mede memória física livre do sistema.

### Staging e executor

- RunAsync cria o stagingRoot com Directory.CreateDirectory antes de iniciar os adapters.
- U2b introduziu GetStorageSnapshot, mas o orquestrador ainda não usa o snapshot para avaliar espaço/estado antes de criar staging.
- EngineExecutorContract limita caminho, timeout, cancelamento e saída de stdout/stderr; não impõe limite de memória do processo.

## 2. Modelo de requisitos por engine

Cada adapter deve declarar um contrato versionado e vinculado aos hashes do código/modelo:

| Dimensão | Campo/medida necessária | Fonte aceitável |
|---|---|---|
| CPU ISA | SSE/SSE2/AVX/AVX2/FMA/F16C/AVX-512 e arquitetura | runtime oficial / documentação do build |
| CPU paralelismo | threads mínimas e recomendadas | documentação e benchmark |
| RAM | mínimo declarado, recomendado e pico P50/P95 medido | documentação + benchmark |
| VRAM | mínimo/recomendado e pico medido | documentação + benchmark |
| Backend GPU | CUDA/Vulkan/DirectML/OpenVINO etc. e versões de driver | runtime oficial e teste do dispositivo |
| Armazenamento | tamanho do modelo, cache, staging temporário e espaço livre necessário | manifestos e medição |
| Modelo | revisão, hash, quantização, precisão, contexto e batch | manifesto confiável |
| Áudio | limites de duração, canais, sample rate e buffers | engine e teste |
| Evidência | runner/hardware, OS, engine/model hash, versão, latência, peak memory, P95 e estabilidade | benchmark reproduzível |

Não misturar:
- requisito mínimo documentado pelo fornecedor;
- requisito recomendado pelo fornecedor;
- consumo observado em benchmark;
- consumo real da sessão em execução.

Um valor ausente deve permanecer desconhecido, não receber zero nem ser substituído por um palpite.

## 3. Estratégia de adaptação

1. Separar capacidades do sistema operacional, orçamento GC, RAM física disponível, memória GPU e armazenamento.
2. Avaliar recursos por adapter/modelo antes de iniciar execução.
3. Escolher quantização, contexto, batch e concorrência compatíveis com o orçamento declarado e medido.
4. Manter caminho CPU baseline quando disponível; GPU é aceleração opcional.
5. Se recurso opcional falhar, tentar fallback documentado; se requisito mínimo não for atendido, marcar engine como Incompatible com reason code.
6. Limitar memória/threads/tempo por processo quando a tecnologia permitir; não tratar timeout como limite de memória.
7. Integrar snapshot U2b ao staging antes de criar diretórios; distinguir caminho ausente, volume indisponível e espaço insuficiente.
8. Não promover resultado do motor de sincronismo: trust provider, validação de evidência e shadow-only permanecem intactos.

## 4. Próximos sublotes

- **U3a — catálogo de requisitos:** mapear Whisper/NoAvx, Turbo-Lyrics/Wav2Vec2, Qwen3/llama.cpp, WhisperX e demais adapters com documentação oficial e hashes.
- **U3b — memória física e staging:** provider Windows de memória física livre; integrar StorageCapabilitySnapshot ao orquestrador; estado desconhecido seguro em OS não suportado.
- **U3c — orçamento adaptativo:** contrato de requisitos por engine/modelo; aplicar concurrency/quantização somente com valores medidos ou requisitos oficiais.
- **U3d — teste de estresse:** pressão de RAM, disco cheio, volume removível, cancelamento e fallback; medir P50/P95/pico.
- **U6 — benchmark:** matriz baixa/média/alta e máquinas físicas Intel/AMD, sem usar apenas o nome comercial como critério.

## 5. Critérios de aceite

- Nenhuma engine é executada sem validar seus requisitos mínimos conhecidos.
- Requisitos desconhecidos são expostos como unknown e não recebem estimativas inventadas.
- Engine incompatível não derruba o app; motivo de fallback é registrado.
- GPU ausente/driver indisponível nunca impede o caminho CPU baseline.
- O orquestrador não cria staging quando o volume não está pronto ou não há espaço suficiente conforme o requisito conhecido.
- Concorrência e limites são derivados de requisitos/medições por engine, não de limiares genéricos sem evidência.
- Testes passam nas duas variantes e não alteram player, UI, layout, projeção, cues ou trust gate.

**Conclusão:** U3 requer medições e contrato por engine antes de remover/substituir os atuais limites de concorrência. Nenhum threshold novo foi inventado nem aplicado.


## U3a — catálogo factual inicial de requisitos por engine/modelo (08/12/2026)

Esta seção registra somente fatos localizados nos manifests, código e workflows atuais. “Desconhecido” significa que não foi encontrada evidência suficiente; não equivale a requisito zero. Os hashes abaixo são os hashes fixados no código para os artefatos citados, não substituem assinatura de fornecedor nem inventário SBOM completo.

| Engine/função | Runtime/plataforma efetivamente configurados | Modelo/artefato fixado | Requisitos conhecidos | RAM/VRAM e pico medido | Evidência e lacunas |
|---|---|---|---|---|---|
| Whisper.NET ASR | Whisper.net + Runtime + Runtime.NoAvx 1.8.1; processo Windows x64 no publish atual | ggml-base.bin; 147,951,465 bytes; SHA-256 `60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe` | Runtime CPU padrão em x86/x64 exige AVX, AVX2, FMA e F16C; U4b seleciona somente CpuNoAvx quando qualquer flag falta. | Desconhecidos; não há medição de RAM/VRAM/P95 registrada | csproj, WhisperModelManager e WhisperDiagnostics. Versões NuGet fixadas, mas hash do pacote NuGet não está no repo; sem teste físico em CPU sem F16C/AVX nesta rodada. |
| WhisperX forced alignment PT | Python 3.11 64-bit, virtualenv local, PyTorch CPU, WhisperX; FFmpeg localizado no Windows | `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`, revisão `634ac655299b`; fingerprint SHA-256 do diretório é gerado no manifesto local na preparação | CPU-only; script verifica Python 64-bit, import de torch/whisperx, carga offline do modelo e manifesto. Não foi encontrado requisito mínimo oficial de RAM/CPU na configuração atual. | Desconhecidos; nenhum pico de RAM ou tempo P95 persistido | WhisperXSetupService, prepare_whisperx_pt.ps1 e verify_model.py. Instalação de `torch`, `torchaudio`, `whisperx` e `psutil` não fixa versões; FFmpeg winget não fixa versão/hash. |
| Turbo-Lyrics / CTC PT-BR | CPython 3.11 / Windows x64; PyTorch CPU; Transcriber configurado com `threads=2`, `align_precision=fp32` | Wav2Vec2 Portuguese, revisão `634ac655299b`; Turbo-Lyrics source commit `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2` | Lock fixa versões Python (inclui torch 2.15.0+cpu, faster-whisper 1.2.1, CTranslate2 4.9.2, ONNX Runtime 1.32.0 e PyAV 18.1.1). Workflow valida import/carga do modelo em CPU e controle negativo com silêncio. | Desconhecidos; CI atual não registra RAM/VRAM/pico P95 nem latência em hardware fraco | turbo-lyrics-cpu-requirements.lock e turbo-lyrics-windows-compat.yml. Lock não contém hashes de wheels; FFmpeg Chocolatey sem versão/hash/buildconf. |
| Qwen3 Chat local | llama.cpp Windows CPU x64, build `b13077`; servidor local em `127.0.0.1` | Qwen3-0.6B-Q4_K_M GGUF, revision `8e42d41f70cb6c571f58c3f31bd9287b372d97cc`; SHA-256 `b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e` | Runtime ZIP 25,640,500 bytes, SHA-256 `19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26`; build CPU-only, sem API remota. | Desconhecidos; código verifica modelo acima de 300 MB, mas não define mínimo/pico RAM. Sem VRAM porque build é CPU-only. | LocalChatRuntimeService e smoke real de inferência no CI Windows. Não é engine ASR nem forced align; não deve ser contabilizado como sincronizador musical. |
| mVocalToolkit parser | Parser C# de resultados estruturados; nenhum runtime/modelo de produção foi identificado nos arquivos examinados | Nenhum peso/runtime fixado no parser | Não é possível atribuir requisito de ISA, CPU ou GPU ao parser de saída | Desconhecidos/não aplicável ao parser | MVocalToolkitResultParser.cs é parser/validador de payload; não prova que o engine esteja instalado ou executando no app. |

### Conclusões operacionais U3a
1. Nenhum requisito numérico de RAM/VRAM deve ser atribuído a essas engines com base apenas nos nomes/modelos. Para WhisperX e Turbo-Lyrics, a configuração documenta CPU, arquitetura e versões/revisões, mas não um mínimo de memória do fornecedor.
2. Qwen3 Chat local, Whisper ASR, WhisperX forced alignment e Turbo-Lyrics são funções diferentes; Qwen3 Chat não é ASR e não gera timestamps de letra.
3. O orquestrador N7 continua sem requisitos de memória por modelo; seu limite genérico de 8/16 GiB usa TotalAvailableMemoryBytes do GC e não RAM física livre. Não alterar DetermineConcurrency neste lote.
4. O snapshot de armazenamento U2b ainda não está integrado ao staging do orquestrador. O executor limita timeout e stdout/stderr, não memória.
5. Próxima medição U3b/U6: coletar RAM física disponível e pico de processo em runner/hardware real; registrar CPU exata, OS, engine/model hash, duração, contexto, batch, threads, peak working set/private bytes, P50/P95 e falhas. Não estimar a partir do tamanho do arquivo de pesos.
6. Nenhum GPU provider/backend/driver está ligado a essas configurações atuais. CPU permanece o caminho verificado; GPU deve continuar desconhecida/opcional até provider confiável e teste físico.

**Status U3a:** inventário inicial factual concluído para os runtimes/modelos examinados; requisitos de memória medidos, inventário completo de adapters de produção e hash de wheels continuam pendentes. Nenhum código/scheduler foi alterado; score musical permanece 92/100.

## U3b — portagem Principal pré-registrada após regra de não regressão (09/12/2026)
- Baseline: U3b Equipe foi validado no run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379. Principal #3101 validou B1/H1, mas ainda não recebeu U3b. Diferença confirmada em AutonomousAlignmentOrchestrator.cs: Equipe coleta perfil físico e storage snapshot; bloqueia volume não pronto/sem espaço apenas se há engines elegíveis e não cria staging quando nenhuma engine é elegível. Principal ainda cria staging incondicionalmente.
- Autorização para portagem é a sequência já prevista no roadmap U3b, reafirmada com a nova regra de não regressão: alterar somente HardwareCapabilityService.cs, AutonomousAlignmentOrchestrator.cs, OfflineTests/Program.cs e regra do `tests/csharp_lint.py` estritamente necessária para os atributos Windows MarshalAs/StructLayout.
- Não alterar assinatura positional de HardwareCapabilityProfile, critérios de elegibilidade, limites de concorrência, timeout, budget, adapter contract, trust provider, shadow-only, cues, player, UI ou XAML. Não alterar prioridade/seleção de engines. Preservar fallback e todas as rotas atuais.
- Testes que serão portados: RAM física Windows GlobalMemoryStatusEx; desconhecido em plataformas sem provider; separação RAM física/GC; snapshot storage com diretório existente/inexistente e NUL; sem pasta quando zero engines elegíveis; bloquear staging quando consulta de volume falha. O teste sintético não certifica hardware físico.
- Aceite: testes offline e C# lint passam, Worker + build Windows SUCCESS na Principal, comparação de diffs contra Equipe confirma portagem apenas dos blocos faltantes; depois do SUCCESS duplo, N7.1/N7.2 seguem em shadow sem promover resultados.
- Nenhuma alteração de código foi feita nesta portagem ainda. Commit documental antecede o patch.
## 11/12/2026 — U3b Principal confirmado; U3c próximo (CI #488601)
- O documento anterior ainda descrevia a portagem U3b para Principal como pendente. Essa descrição ficou histórica/desatualizada: a Principal já contém GlobalMemoryStatusEx, separação de RAM física e GC, StorageCapabilitySnapshot e gate de staging.
- Commits de código U3b presentes na ancestralidade Principal: `8fdd2764843305e4366af214f4012c9c13405a68` (RAM física), `62d9c89389802f67b8a16ee26787aec917fdb750` (staging gate), com correções subsequentes no orquestrador.
- CI #48860136324 / SHA `985c0fffd9ace921717d10fa5de70f0bc241824a` passou os testes `U3b não cria staging quando nenhuma engine é elegível` e `U3b bloqueia staging antes de criar pasta quando a consulta de volume falha`; também passou build Windows e FlaUI Principal.
- Não recriar nem reexecutar U3a/U3b por rotina. Próximo sublote é U3c: contrato versionado de requisitos de recurso por engine/modelo, com desconhecidos preservados como unknown, sem estimativas e sem alterar scheduler/prioridade/engine ativa.
- A antiga linha de aceite que pedia testes nas duas variantes fica substituída pela regra Principal-only e cópia final Equipe.

## U3c — pré-registro na Principal (11/12/2026)

- U3a e U3b estão concluídos/validados na Principal. Não reimplementar.
- Próximo contrato é `EngineResourceRequirements`, associado opcionalmente a `TechnologyEngineManifest`, e evaluator Compatible/Incompatible/Unknown. O contrato exige origem/revisão/hash de evidência para valores conhecidos; campos não documentados permanecem unknown.
- RAM física deve usar `PhysicalMemoryTotalBytes` / `PhysicalMemoryAvailableBytes`; nunca confundir com orçamento GC. VRAM/backend permanecem unknown sem provider de GPU. ModelBytes não é estimativa de RAM ou staging.
- Não alterar scheduler, prioridade, engine ativa, adapters, assinatura schema 1 ou layout. U3c é avaliação de compatibilidade de manifesto; trust/anti-rollback seguem U4.
- Fontes: Qwen3-ForcedAligner HF lista arquivo de 1.84 GB sem mínimo de hardware; Qwen3-ASR lista português e canto sem RAM/VRAM/CPU mínimos; mVocalToolkit documenta isolamento e downloads sob demanda. Nenhum peso será baixado.


## 11/12/2026 — U3c concluído na Principal; U3d pré-registrado

- Commit `ac2897403002951d7fab47ee120cbc25d8f90dd8`; CI run `48863405806` SUCCESS 6/6 (Cloud Worker, Playwright, Sync Ubuntu/Windows, build Windows, FlaUI Principal).
- `TechnologyEngineManifest` agora aceita propriedade init opcional `EngineResourceRequirements` schema 1, sem mudar construtor posicional nem `SignedAlignmentEngineManifest` schema 1.
- `TechnologyEngineResourceRequirementsValidator` valida números, consistência e proveniência HTTPS/revisão/SHA-256. `EngineResourceCompatibilityEvaluator` fornece Compatible/Incompatible/Unknown para arquitetura, CPU ISA, logical processors, RAM física e staging. GPU permanece Unknown sem provider; tamanho do modelo é apenas informativo.
- Dez testes U3c passaram; build Windows e FlaUI Principal passaram. Não é evidência de estresse físico nem de requisito mínimo real de RAM/VRAM dos modelos.
- U3d: ampliar cenários de incompatibilidade/unknown/warnings e não inferência; reutilizar sampler existente. Sem duplicar coleta.
- A regra Principal-only continua prevalecendo; Equipe somente no fechamento.
