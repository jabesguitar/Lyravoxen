> Protocolo: leia `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de continuar.

# U1 — Auditoria de consumidores do hardware capability

Atualizado: 08/12/2026

## Escopo
Auditoria pré-implementação para ampliar a detecção adaptativa sem quebrar N7, as engines locais ou as variantes Windows. Não altera layouts, player, projeção, main ou comportamento de sincronização.

## Evidência examinada
- `HardwareCapabilityService.cs`: profile posicional com OS, arquitetura do processo, PROCESSOR_IDENTIFIER, processadores lógicos, memória disponível, AVX, AVX2, FMA e string RecommendedProfile.
- `AutonomousAlignmentOrchestrator.cs`: injeta `Func<HardwareCapabilityProfile>`, usa `LogicalProcessors`, `AvailableMemoryBytes` e `Avx` em `DetermineConcurrency`; perfil com <=2 logical processors, memória abaixo de 8 GiB ou sem AVX limita concorrência a 1; caso contrário limita por memória e logical processors. Não verifica AVX2 nem RAM estimada por engine.
- `tests/Lyravoxen.OfflineTests/Program.cs`: constrói HardwareCapabilityProfile positionalmente no fixture de TestAutonomousAlignmentOrchestrator; qualquer extensão deve preservar o construtor atual.
- `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`: compila HardwareCapabilityService diretamente e liga o orquestrador ao harness; preservar diferenças de dependências existentes entre Principal e Equipe.

## Achados / riscos
1. `RecommendedProfile` é texto heurístico, não contrato de seleção nem prova de compatibilidade.
2. A detecção atual de AVX/AVX2/FMA é feita por .NET intrinsics, o que é preferível a inferir pelo nome comercial.
3. O orquestrador usa somente AVX como gate de concorrência; AVX não deve ser tratado como requisito global de todas as engines. Compatibilidade deve ser requisito declarado por engine.
4. `AvailableMemoryBytes` vem de `GC.GetGCMemoryInfo().TotalAvailableMemoryBytes`; não equivale necessariamente à RAM física instalada nem à memória livre do sistema no instante da inferência.
5. O perfil não inclui SSE/SSE2, AVX-512, memória em uso/threshold, espaço disponível de staging, GPU, driver ou backend.
6. O processo Windows atual é x64; não anunciar suporte ARM64/x86 até builds e dependências correspondentes.
7. Busca de referências globais por code search não retornou resultados confiáveis; auditoria de consumidores permanece parcial. Antes de alterar a assinatura posicional, validar no build e procurar todas as construções/usos por CI/static check.

## Plano seguro U2
- Preservar integralmente o construtor posicional de HardwareCapabilityProfile.
- Acrescentar propriedades init-only opcionais para SSE/SSE2/AVX-512F e métricas GC (MemoryLoadBytes/HighMemoryLoadThresholdBytes), preenchidas pelo runtime.
- Manter propriedades opcionais false/zero nos fixtures antigos; atualizar fixture explícito e testar coerência do snapshot.
- Não adicionar P/Invoke de GPU nem dependência de driver nesta fase.
- Não mudar heurística de concorrência N7 neste sublote; U3 fará orçamento por engine depois de inventário de memória/modelo.
- Testar por CI Windows x64 nas duas variantes. A CI hospedada não substitui testes físicos em CPUs sem AVX.

## Critérios de aceite U1/U2a
- Construtor e consumidores existentes continuam compatíveis.
- Features reportadas refletem APIs `System.Runtime.Intrinsics.X86`, não strings de CPU.
- Métricas GC são identificadas como orçamento/limites do runtime, não como memória livre física.
- Testes validam flags e invariantes sem fingir testar CPUs físicas não disponíveis.
- Sem mudança de UI, layout, player, cues, projeção ou trust gate.



## Addendum U2a — estado após implementação (08/12/2026)
- O profile recebeu propriedades init-only `Sse`, `Sse2`, `Avx512F`, `MemoryLoadBytes` e `HighMemoryLoadThresholdBytes`; construtor posicional original preservado.
- O snapshot usa `.NET Intrinsics` para flags ISA e `GC.GetGCMemoryInfo()` para métricas de memória do runtime. Essas métricas não são RAM física livre nem memória livre do sistema.
- Fixture compara os valores com o próprio runtime. Isso prova coerência do snapshot no runner, não compatibilidade de toda CPU física.
- Runs finais em validação: Principal #3079 / 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e; Equipe #3080 / 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe. cloud-worker-tests SUCCESS em ambos na última consulta; build Windows em andamento. U2a pendente até terminal SUCCESS dos dois.
- U2b deve tratar disco/staging sem efeito colateral; U2c deve usar provider opcional para GPU/backend; U3 fica condicionado a requisitos e medições por modelo/engine. Não mudar scheduler por heurística sem evidência.


## Resultado U2a — CI dupla aprovada (08/12/2026)
- Principal #3079 / 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e: jobs cloud-worker-tests e build SUCCESS.
- Equipe #3080 / 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe: jobs cloud-worker-tests e build SUCCESS.
- Adição SSE/SSE2/AVX-512F e métricas GC foi compilada/testada nas duas variantes; construtor positional preservado. CI x64 não prova execução em CPU física sem AVX.
- U2b liberado para adicionar diagnóstico passivo de armazenamento/staging em HardwareCapabilityService.cs e testes OfflineTests/Program.cs; sem criar pastas, alterar scheduler, UI ou layouts.
