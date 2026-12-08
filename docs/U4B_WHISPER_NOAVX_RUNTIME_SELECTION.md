> Protocolo obrigatório: leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md antes de continuar.

# U4b — Segurança de seleção do runtime Whisper NoAvx

**Data:** 08/12/2026  
**Status:** risco confirmado na implementação upstream v1.8.1; correção pré-registrada, ainda não aplicada.

## 1. Evidência da versão usada

O projeto fixa Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx na versão 1.8.1.

Arquivos upstream da tag 1.8.1:
- RuntimeOptions.cs: ordem padrão inclui Cpu antes de CpuNoAvx.
- RuntimeLibrary.cs: enum contém Cpu e CpuNoAvx.
- NativeLibraryLoader.cs: IsRuntimeSupported verifica AVX, AVX2 e FMA para RuntimeLibrary.Cpu em Windows/Linux x86/x64; não verifica F16C.
- NuGet README 1.8.1 exige AVX, AVX2, FMA e F16C para runtime CPU padrão e indica Runtime.NoAvx para CPUs sem AVX.

Refs:
- https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/LibraryLoader/RuntimeOptions.cs
- https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/LibraryLoader/RuntimeLibrary.cs
- https://github.com/sandrohanea/whisper.net/blob/1.8.1/Whisper.net/LibraryLoader/NativeLibraryLoader.cs
- https://www.nuget.org/packages/Whisper.net.Runtime/1.8.1

## 2. Situação no Lyravoxen

- WhisperDiagnostics detecta AVX, AVX2, FMA e F16C e registra o runtime carregado.
- HardwareCapabilityProfile agora expõe F16C (U4a).
- O projeto empacota Whisper.net.Runtime e Whisper.net.Runtime.NoAvx.
- WhisperDiagnostics.CreateFactory chama WhisperFactory.FromPath sem configurar explicitamente RuntimeOptions.RuntimeLibraryOrder.

O upstream v1.8.1 exclui CPU runtime se AVX/AVX2/FMA faltarem, mas não exclui quando somente F16C falta. Como o requisito documentado inclui F16C, há um risco específico para processadores x86/x64 com AVX+AVX2+FMA e sem F16C.

## 3. Correção proposta

Criar política pura e testável de seleção:
- Em x86/x64, se faltar qualquer uma das flags AVX, AVX2, FMA ou F16C, configurar RuntimeLibraryOrder para usar CpuNoAvx antes de qualquer CPU runtime otimizado.
- Em x86/x64 com todas as flags presentes, manter Cpu como preferência e CpuNoAvx como fallback.
- Em ARM/ARM64, preservar a seleção padrão por arquitetura; não aplicar requisitos x86.
- Configurar RuntimeOptions antes da primeira WhisperFactory, conforme contrato da biblioteca.
- Se RuntimeOptions.LoadedLibrary já estiver definido, registrar que a seleção já ocorreu e não tentar alterar o runtime em uso.
- Registrar no diagnóstico o motivo da política aplicada e o runtime efetivamente carregado.

A implementação atual não deve adicionar CUDA/Vulkan/OpenVINO nem mudar o runtime de outros engines.

## 4. Testes necessários

1. x64 com AVX+AVX2+FMA+F16C: CPU runtime padrão permitido.
2. x64 sem AVX: CpuNoAvx obrigatório.
3. x64 sem AVX2: CpuNoAvx obrigatório.
4. x64 sem FMA: CpuNoAvx obrigatório.
5. x64 sem F16C, mas com AVX+AVX2+FMA: CpuNoAvx obrigatório.
6. ARM64: não aplicar regra x86.
7. Runtime já carregado: não modificar seleção em uso.
8. CI Windows x64: testar policy e registrar RuntimeOptions.LoadedLibrary; isso não substitui teste físico em CPU sem F16C/AVX.

## 5. Critério de aceite

- Nenhuma CPU x86/x64 sem as quatro instruções exigidas pelo runtime padrão tenta carregar esse runtime.
- Runtime.NoAvx está presente no publish e é selecionado pela política quando necessário.
- Nenhuma regressão em ARM/ARM64.
- Testes passam nas branches Principal e Equipe.
- A documentação não afirma compatibilidade física sem teste real.

**Nota:** o fix corrige a seleção de runtime, mas não prova a precisão, velocidade ou sincronismo acústico da IA. O score funcional permanece separado.
