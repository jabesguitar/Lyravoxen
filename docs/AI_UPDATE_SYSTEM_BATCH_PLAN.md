# Plano de lotes — Atualização segura do Estúdio IA

> Protocolo obrigatório: leia AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e docs/PRINCIPAL_FIRST_FINAL_EQUIPE_COPY_PROTOCOL.md antes de executar. A Principal é a única versão de implementação e testes; Equipe recebe cópia apenas no fechamento.

## Objetivo

Evoluir o sistema de atualização do Estúdio IA para consultar fontes upstream, identificar versões/modelos imutáveis, avaliar licença e compatibilidade, baixar para staging com integridade, instalar de forma isolada, executar health checks e rollback. A instalação de qualquer engine/peso permanece explícita pelo usuário. Não baixar automaticamente modelos de vários GB.

## Regra de execução e economia

- Implementar, testar e compilar exclusivamente em `feature/ai-sync-original-left` (Principal).
- Não portar lote por lote nem testar/buildar `feature/ai-sync-equipe-right`. Equipe fica congelada.
- Ao concluir todo o projeto, copiar a Principal para Equipe e alterar somente a posição lateral de abas, botões e ícones. Na Equipe, uma compilação final e verificação de diff/layout; não repetir a suíte funcional.
- Não reintroduzir IA offline, downloads de pesos ou runtimes locais retirados pelo usuário para economizar. Manter o que já existe sem ativar novos downloads/modelos.
- Consultar o inventário de agentes. Railway/OpenHands teve limite HTTP 402 nas últimas execuções e não há agente ativo confirmado; não disparar serviço pago nem duplicar automações. Usar ferramentas GitHub autorizadas diretamente.
- Não inventar métricas, compatibilidade, requisitos de hardware ou aprovação acústica. Valores ausentes são `unknown`.

## Estado por lote

| Lote | Escopo | Estado na Principal |
|---|---|---|
| U1 | Staging seguro, SHA-256, nomes/caminhos seguros, download temporário, concorrência e limpeza | Validado em #3739 e novamente no run #48860136324. Lacuna residual: teste de cancelamento real/limpeza do parcial |
| U2 | Snapshot Hugging Face por commit SHA, árvore paginada, digest por arquivo LFS | Concluído na Principal: parser/paginação, HTTP multi-page simulado, isolamento fail-soft e CI #48861821578/#48863405806 verdes. Consulta HF externa real não foi executada |
| U3a | Inventário factual de requisitos e recursos por engine/modelo | Concluído em docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md |
| U3b | RAM física, métricas GC separadas, snapshot de volume e gate de staging | Já implementado na Principal; testes passaram em #48860136324. Não recriar |
| U3c | Manifesto versionado de requisitos por engine/modelo e resolver de compatibilidade | Próximo lote após U2.1 |
| U3d | Testes de pressão de RAM/disco, volume indisponível, cancelamento e fallback | Próximo lote pré-registrado; contratos sintéticos separados de teste físico |
| U4 | Proveniência, assinatura, catálogo confiável, expiração e anti-rollback (TUF/Sigstore quando suportado) | Trust provider ECDSA de engines já existe; metadados TUF operacionais para updater ainda pendentes |
| U5 | Extração isolada e segura, zip-slip, symlink/reparse, path traversal, arquivos/scripts e limites de pacote | RuntimeModelPathGuard já existe; extrator transacional seguro do updater ainda pendente |
| U6 | Health check, promoção atômica, recuperação e rollback | AtomicRuntimePromotion e RecoverInterruptedPromotion já existem; integração com o updater/health check ainda pendente |
| U7 | Painel Atualizações, canais Stable/Beta/Experimental, progresso, pause/cancel/retry, instalação explícita | BuildUpdatesPanel já consulta catálogo e baixa artefato GitHub com SHA para staging; restante parcial |
| U8 | Integração Windows, gates e artefatos da Principal; cópia final para Equipe | Pendente até U1–U7 aprovados |

## U1 — staging seguro

Ativos existentes a reutilizar:
- `AiEngineUpdateCatalogService.DownloadVerifiedAssetAsync`: allowlist de origem HTTPS, nome seguro, SHA-256, arquivo temporário, staging versionado por digest, locks por caminho/hash, verificação antes de rename e limpeza de parcial.
- CI #3739 / run 48856608761 e #48860136324 aprovam build e testes de staging na Principal.
- Não reimplementar download/staging. Só adicionar o teste de cancelamento real com um stream que bloqueia até CancellationToken, se necessário para fechar a lacuna registrada.

## U2 — Hugging Face snapshot e integridade por arquivo

Implementado em `AiEngineUpdateCatalogService.cs`:
- Resolve commit SHA de 40 hex e consulta árvore por revisão imutável, nunca por `main`.
- Pagina usando `Link rel=next`, valida HTTPS/host/rota do snapshot, limita páginas e rejeita loops.
- Separa Git OID de LFS SHA-256, aceita `lfs.oid=sha256:<hex>` e `lfs.sha256=<hex>`, verifica conflito e tamanho.
- Rejeita path traversal, separadores invertidos, segmentos inválidos, caminhos duplicados intra/interpáginas, tamanho inválido e digest malformado.
- Não baixa nem instala pesos automaticamente.
- CI #48860136324 passou 6/6 e publicou os três artefatos Principal.

### U2.1 — hardening residual pré-registrado

1. Extrair a iteração HTTP paginada para método que receba HttpClient, URI e CancellationToken; testar duas páginas reais simuladas com StubHandler, cabeçalho Link, cursor, loop e link inválido.
2. No loop de `CheckAsync`, capturar `InvalidDataException` e `OverflowException` por modelo, retornando estado de consulta indisponível para aquele modelo sem abortar o catálogo inteiro.
3. Somar tamanhos de arquivos com overflow explícito/seguro.
4. Não alterar a revisão imutável, os critérios de digest, o staging U1 nem a UI.
5. CI Principal do SHA final deve passar OfflineTests, Cloud Worker, Sync Windows/Ubuntu, Playwright, build Windows, timeline e FlaUI.

Fonte técnica do limite de 50 resultados por página em `expand=true`: Hugging Face Hub API, https://huggingface.co/docs/huggingface_hub/package_reference/hf_api.

## U3 — compatibilidade e orçamento de recursos

### Ativos a reutilizar
- `HardwareCapabilityService`: CPU ISA, RAM física via GlobalMemoryStatusEx em Windows, orçamento GC separado e StorageCapabilitySnapshot.
- `AutonomousAlignmentOrchestrator`: gate de volume antes do staging e não criação de pasta quando não há engine elegível.
- `TechnologyEngineRegistry`: manifestos locais, validação de versão/licença/hash/runtime e comparação de upgrades.
- `U3_ENGINE_RESOURCE_BUDGET_AUDIT.md`: inventário U3a já concluído e evidência de U3b.

### U3c — contrato e avaliação

- Criar contrato versionado de requisitos por engine/modelo: arquitetura, ISA, processadores, RAM mínima/recomendada, VRAM/backend, tamanho do modelo e staging, runtime e proveniência.
- Campos sem evidência devem ser nulos/unknown. Não converter desconhecido em zero, não estimar RAM a partir do tamanho do peso e não inventar requisito por nome de CPU.
- Distinguir requisito oficial do fornecedor de medição própria. Exigir origem, revisão e hash de evidência para valores declarados.
- Implementar avaliação pura: Compatible / Incompatible / Unknown, com reason codes e sem ativação automática.
- Preservar construtores posicionais e adapters atuais; não alterar seleção/prioridade de engine, concorrência ou scheduler sem medições e autorização.

### U3d — estresse

- Testar pressão de RAM, volume sem espaço, caminho inexistente, volume removível/não pronto, cancelamento e fallback.
- Reutilizar o sampler existente em tools/whisperx-aligner/run_validation_batch.py; não criar outro.
- Medições físicas precisam registrar CPU/OS/engine/model hash, contexto, threads, peak working set/private bytes, P50/P95 e falhas. CI sintética não é hardware físico.

## U4 — confiança e anti-rollback

- Reutilizar SignedAlignmentEngineTrustProvider, assinaturas ECDSA, anchors, revogação, validade temporal, hashes de código/modelo e evidências de licença.
- Implementar metadados TUF específicos do updater (root, targets, snapshot, timestamp), validade, rotação de chaves, versões monotônicas e anti-rollback. Não alegar TUF operacional apenas por catalogar o projeto python-tuf.
- Sigstore/Cosign somente se existir suporte verificável e compatível com a distribuição Windows; sem dependência fictícia.
- Sem trust root/proveniência válida, bloquear instalação/promoção.

## U5 — extração isolada

- Reutilizar RuntimeModelPathGuard; acrescentar extração segura sem path traversal, symlink/reparse, hardlink, device file, arquivo executável/script inesperado, archive bomb ou colisão.
- Limitar tamanho total, número de arquivos, profundidade, razão de compressão e espaço disponível.
- Nunca executar script arbitrário do pacote; staging isolado e manifesto conferido antes de health check.

## U6 — health check e rollback

- Reutilizar AtomicRuntimePromotion e RecoverInterruptedPromotion.
- Integrar manifesto do pacote, validação de hashes, teste de inicialização/health check, promoção atômica e rollback do par runtime+manifesto.
- Nunca substituir versão ativa se health check falhar; preservar material de recuperação.

## U7 — painel Atualizações

- Reutilizar BuildUpdatesPanel e AiEngineUpdateCatalogService.
- Completar canais Stable/Beta/Experimental, detalhes de versão/changelog/licença/origem/compatibilidade/espaço, progresso real, pause/cancel/retry e instalação explícita.
- Download verificado em staging não significa instalação nem ativação. Nenhum download de pesos grandes sem consentimento.
- Não tocar layout Principal fora do painel autorizado; não criar uma versão paralela do serviço.

## U8 — entrega

- Testes/build completos na Principal e artefatos Principal verificados.
- Revisão final do diff e documentação de pendências manuais.
- Somente após todos os lotes aprovados: copiar a Principal para Equipe e mover exclusivamente a navegação lateral para o lado oposto.
- Uma compilação final da Equipe e verificação de artefatos; sem suíte funcional duplicada.

## Evidência recente — U2 Principal

- SHA: `985c0fffd9ace921717d10fa5de70f0bc241824a`.
- CI: https://github.com/jabesguitar/Lyravoxen/actions/runs/48860136324 — SUCCESS 6/6.
- Artifacts: Principal Windows x64 ID 16562951518; portable ID 16562178841; installer ID 16561409151. Todos expiram em 11/03/2027.
- Não comprova sincronismo acústico real, execução em CPU física antiga ou consulta externa real ao HF. É evidência de catálogo/parser, testes, build e smoke UI.


## U3c — pré-registro técnico detalhado (11/12/2026)

- Implementar `EngineResourceRequirements` como contrato versionado associado ao manifesto local `TechnologyEngineManifest`, com arquitetura, CPU ISA, logical processors, RAM física mínima/recomendada, RAM disponível mínima, VRAM/backend, tamanho do modelo e staging, origem/revisão/hash de evidência.
- O contrato deve preservar os construtores posicionais existentes via propriedade init opcional. Não alterar `SignedAlignmentEngineManifest` schema 1 nem quebrar assinaturas existentes; U4 tratará assinatura/proveniência do catálogo de atualização.
- Criar evaluator puro com estados `Compatible`, `Incompatible` e `Unknown`. `Unknown` é resultado legítimo e nunca pode ser convertido em zero, estimativa ou aprovação silenciosa.
- Reutilizar `HardwareCapabilityService` e `StorageCapabilitySnapshot`. Não usar `AvailableMemoryBytes` (orçamento GC) como RAM física; usar os campos explícitos de memória física. Sem provider de GPU, VRAM/backend ficam unknown.
- RAM recomendada abaixo do alvo é aviso, não incompatibilidade se o mínimo conhecido for atendido. `ModelBytes` é informativo e não implica mínimo de RAM nem de staging.
- Exigir evidência HTTPS, revisão imutável e SHA-256 para qualquer valor de requisito declarado. Requisitos sem fonte confiável não podem ser apresentados como fato.
- Não conectar ainda o evaluator ao scheduler ou promover/bloquear engine ativa; U3c é avaliação de compatibilidade do manifesto de atualização. Integração runtime somente após evidência e autorização.
- Testes: compatível com requisitos conhecidos; incompatível por arquitetura/ISA/RAM/storage; unknown quando RAM física/GPU não puder ser consultada; manifesto sem requisitos; rejeição de valores negativos e evidência ausente; diff de requisitos no upgrade assessment.
- Fontes consultadas: https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf (model.safetensors 1.84 GB; sem mínimo de RAM/VRAM/CPU declarado); https://huggingface.co/Qwen/Qwen3-ASR-0.6B-hf (português/fala/canto, sem mínimos de hardware); https://github.com/Megageorgio/mVocalToolkit (ambientes isolados e modelos sob demanda).
- Nenhum download de pesos ou ativação offline faz parte deste lote.


## U3d — pré-registro técnico (11/12/2026)

- Reutilizar `HardwareCapabilityService`, `StorageCapabilitySnapshot`, `EngineResourceCompatibilityEvaluator` e `tools/whisperx-aligner/run_validation_batch.py`. Não criar outro sampler ou coletor.
- Expandir testes contratuais para: arquitetura divergente; logical processors abaixo do mínimo; RAM física total abaixo do mínimo; RAM física disponível abaixo do mínimo; volume de staging não pronto; espaço livre abaixo do mínimo; ISA desconhecida; recomendação de RAM abaixo do alvo (warning, não incompatibilidade); modelBytes sem inferência de RAM/staging.
- Unknown continua Unknown quando o provider não mede o recurso. Não converter ausência de dado em zero nem em aprovação.
- Separar teste sintético de estresse real. O CI prova regras; não prova comportamento físico em i5/Xeon. Medições físicas futuras devem reutilizar o sampler existente e registrar hardware/OS, versão/hash do engine/modelo, CPU, working set/RSS, pico e erros de amostragem.
- Não alterar scheduler, prioridade, engine ativa, concorrência, UI, player ou layout. Não baixar pesos nem reintroduzir IA offline.
- Critério de aceite: testes U3d passam em Linux/Windows; build Principal e FlaUI passam; documentar claramente que a validação física permanece pendente se não houver hardware/runners autorizados.
