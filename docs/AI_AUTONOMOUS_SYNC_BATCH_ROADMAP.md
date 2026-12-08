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
