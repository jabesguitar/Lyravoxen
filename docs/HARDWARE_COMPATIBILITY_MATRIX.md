> Protocolo obrigatório: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de continuar.

# Matriz de compatibilidade universal de hardware — Lyravoxen

Atualizado: 08/12/2026

## Requisito do produto confirmado pelo usuário

O Lyravoxen deve atender ao maior espectro viável de computadores Windows: desde equipamentos econômicos/antigos até estações modernas de alto desempenho. Intel Core i5 e Xeon são máquinas de teste atualmente disponíveis ao usuário, não uma lista exclusiva nem limites mínimos do produto. A arquitetura deve também considerar Intel Core de outras classes/gerações, Xeon de várias gerações, AMD Ryzen/Athlon e demais CPUs x86/x64 compatíveis com o sistema operacional e os runtimes utilizados.

Não declarar uma família ou modelo como suportado apenas pelo nome comercial. Compatibilidade deve ser determinada por arquitetura, sistema operacional, instruções efetivamente disponíveis, memória, CPU lógica, armazenamento, GPU/backend, drivers, dependências e testes.

## Princípios obrigatórios

1. **CPU-first:** funções essenciais devem possuir caminho de execução em CPU; GPU é aceleração opcional, nunca pressuposto universal.
2. **Graceful degradation:** quando uma engine/modelo não couber ou não for suportado, reduzir modelo, concorrência, precisão ou recurso, ou selecionar fallback compatível. Não encerrar todo o aplicativo.
3. **Feature detection:** detectar instruções no runtime (incluindo SSE/SSE2 quando relevante, AVX, AVX2, FMA, AVX-512 e extensões adicionais por backend); não inferir suporte pelo rótulo i5/Xeon/Ryzen.
4. **Pacotes por capacidade:** binários e kernels otimizados devem ter dispatch seguro e fallback baseline; nenhum caminho AVX/AVX2/AVX-512 pode executar sem confirmação de suporte do processo/CPU/OS.
5. **Memória adaptativa:** estimar memória disponível, tamanho dos pesos, contexto, batch, buffers de áudio, cache e staging. Evitar usar apenas RAM física total como critério.
6. **Concorrência adaptativa:** limitar workers por CPU, memória, armazenamento e orçamento global; reduzir concorrência sob pressão e sempre permitir cancelamento.
7. **GPU opcional:** detectar fabricante, dispositivo, memória dedicada/compartilhada, driver e backend realmente disponível; falha de GPU deve voltar a CPU quando a engine oferecer esse caminho.
8. **Sistema operacional e arquitetura:** declarar separadamente suporte x64, ARM64 e x86 conforme build/dependências. Não confundir CPU compatível com OS compatível.
9. **Transparência:** apresentar perfil detectado, limitações, engine escolhida e motivo de fallback sem jargão desnecessário.
10. **Não inventar certificação:** builds verdes e testes sintéticos não certificam toda CPU do mercado. Manter matriz de hardware real e status por nível de evidência.

## Perfis de execução propostos (dinâmicos, não classes fixas de CPU)

| Perfil | Condições observadas | Comportamento esperado |
|---|---|---|
| Compatibilidade básica | CPU/OS baseline, pouca memória ou sem AVX | Recursos essenciais, CPU baseline, engines pequenas/compatíveis, concorrência mínima |
| Econômico | CPU antiga ou poucos núcleos, recursos limitados | Modelos compactos, batch pequeno, uma engine pesada por vez, cache restrito |
| Equilibrado | Recursos intermediários e RAM suficiente | Paralelismo limitado, modelos médios e fallback por tarefa |
| Alto desempenho | CPU multicore, memória ampla e/ou GPU compatível | Mais concorrência e modelos maiores somente após medir memória/backend |
| Acelerado | GPU/backend validado e driver compatível | Aceleração opcional por tarefa, monitorando memória e recuperação para CPU |

Os limites numéricos de núcleos/RAM/VRAM devem ser definidos por benchmark e orçamento de cada engine, não por palpites ou por uma tabela genérica de modelos.

## Cobertura mínima de testes

- CPU x64 sem AVX, quando houver runner/equipamento disponível.
- CPU x64 com AVX, mas sem AVX2.
- CPU x64 com AVX2/FMA.
- CPU com AVX-512, validando benefício real e ausência de regressão.
- Intel Core de várias gerações e classes.
- Xeon de gerações e configurações distintas.
- AMD Ryzen e outros x86/x64 compatíveis.
- Equipamento com pouca RAM e disco lento/limitado.
- Máquina sem GPU dedicada.
- GPUs suportadas por backend oficial, com driver funcional e memória limitada.
- GPU ausente, driver quebrado, dispositivo indisponível e fallback CPU.
- Execução prolongada para medir memória, estabilidade, aquecimento e cancelamento.

Cada caso deve registrar CPU exata, OS/build, arquitetura, features detectadas, RAM disponível, GPU/driver, engine/modelo/hash, perfil, latência, pico de memória, resultado e natureza da evidência (CI, benchmark sintético ou teste físico).

## Estado atual verificado no código

Arquivo: `src/Lyravoxen.Desktop/Services/HardwareCapabilityService.cs`.

A implementação atual já detecta:
- descrição do sistema operacional;
- arquitetura do processo;
- identificador de CPU via `PROCESSOR_IDENTIFIER`;
- processadores lógicos;
- memória disponível retornada pelo runtime;
- suporte a AVX, AVX2 e FMA via `System.Runtime.Intrinsics.X86`.

Limitações observadas:
- não há detecção de GPU/backend/driver nesse serviço;
- não há detecção explícita de SSE/SSE2/AVX-512;
- perfil recomendado é uma string simplificada, baseada sobretudo em AVX/AVX2 e memória;
- não há telemetria de pressão de memória, VRAM, espaço de disco ou orçamento por modelo/engine neste arquivo;
- não há evidência aqui de matriz extensa de CPUs reais já testadas.

Não remover nem substituir o serviço existente sem revisar todos os consumidores. Evoluir de forma compatível e com testes.

## Critérios de aceite

- O aplicativo inicia em hardware baseline suportado pelo sistema operacional.
- Ausência de AVX2 não provoca crash no caminho básico.
- Engine incompatível é excluída com motivo explícito e fallback selecionado.
- A execução não excede o orçamento de memória/concorrência configurado.
- Falha de GPU não impede fallback CPU quando suportado.
- Engine/modelo só é ativado quando manifesto, hashes, licença e requisitos técnicos forem verificados.
- Logs e diagnóstico não coletam dados pessoais desnecessários.
- CI Windows e testes offline passam nas variantes Principal e Equipe.
- Afirmações públicas de compatibilidade permanecem limitadas a ambientes realmente testados ou a requisitos documentados pelas dependências.

## Próximos lotes propostos

- U1: auditar consumidores de HardwareCapabilityService, formatos dos manifests e runtime de execução.
- U2: expandir contrato de capability com CPU features, RAM efetivamente disponível, disco, GPU/backend e OS/arquitetura.
- U3: implementar perfis de execução baseados em orçamento por engine/modelo, mantendo CPU baseline.
- U4: introduzir dispatch/fallback de instruções e testes sem AVX2/sem GPU.
- U5: inventariar engines, runtimes, codecs e pesos com licença, versão, origem, redistribuição e SHA-256.
- U6: benchmark de latência/memória/estabilidade em equipamento fraco, intermediário e avançado.
- U7: testes físicos i5 e Xeon disponíveis ao usuário, sem limitar matriz a esses equipamentos.
- U8: publicar relatório de compatibilidade com estados: documentado, CI, benchmark, teste físico e não verificado.

Esses lotes são propostas de engenharia derivadas do requisito do usuário; não representam implementação concluída nem aprovação de novos limites de hardware.

## Restrições de continuidade

- Não alterar `main`.
- Não trocar XAMLs, layouts Principal/Equipe, player, projeção ou controle remoto durante lotes de fundação de hardware.
- Preservar o orquestrador N7 e seus trust gates.
- Portar alterações funcionais às duas variantes Windows conforme `AGENTS.md` e `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.



## Atualização de estado U2a — 08/12/2026

A seção de estado acima descreve a fotografia anterior à implementação U2a e fica historicamente preservada. O serviço atual passou a detectar adicionalmente:
- SSE e SSE2 via .NET intrinsics;
- AVX-512F via .NET intrinsics;
- MemoryLoadBytes e HighMemoryLoadThresholdBytes via GC.GetGCMemoryInfo().

O construtor posicional de HardwareCapabilityProfile foi preservado. As duas métricas de GC descrevem carga/limite de memória do runtime gerenciado e não substituem RAM física livre ou consulta do sistema operacional. U2a aguarda conclusão dos runs #3079 Principal e #3080 Equipe; a CI x64 não certifica CPUs antigas sem AVX. Disco, GPU/backend/driver, VRAM e orçamento por modelo continuam pendentes.


## Atualização de estado U2a — 08/12/2026
A seção de estado acima preserva a fotografia anterior à implementação U2a. O serviço atual passou a detectar adicionalmente SSE, SSE2 e AVX-512F via .NET intrinsics, além de MemoryLoadBytes e HighMemoryLoadThresholdBytes via GC.GetGCMemoryInfo(). O construtor posicional foi preservado. Métricas GC não substituem RAM física livre ou consulta do sistema operacional. U2a aguarda conclusão dos runs #3079 Principal e #3080 Equipe; CI x64 não certifica CPUs antigas. Disco, GPU/backend/driver, VRAM e orçamento por modelo permanecem pendentes.
