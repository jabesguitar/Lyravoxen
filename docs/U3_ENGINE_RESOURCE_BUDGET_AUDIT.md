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
