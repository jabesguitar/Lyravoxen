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


## U4b — implementação enviada nas duas variantes; CI em validação (08/12/2026)
- Equipe código/testes: commit inicial `ad90606b89f7710cc203544d19a775180655c7f7`; correção do namespace do teste `a906b6fff07fec957beb1c02ff9421eef08a9faf`. Run #3089 / 48190725609 / SHA a906b6... COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal foi portada seletivamente em quatro commits: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: cloud-worker-tests SUCCESS; build Windows em andamento. Nenhum artefato Principal ainda.
- Os testes sintéticos cobrem x64 completo, ausência individual AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Score musical permanece 92/100.
- Não enviar novos commits de código até o run #3093 terminar, devido a cancel-in-progress. Após terminal, registrar artefatos e concluir a validação dupla; depois iniciar próximo lote independente.

## 8. Correção de status (08/12/2026)

Na branch Equipe, o run #3089 terminou COMPLETED/SUCCESS e gerou os três artefatos listados na seção 6. A Principal permanece em validação no run #3093; a seção 7 contém seu estado mais recente e deve ser atualizada após o resultado terminal.
## 8. Resultado terminal da Principal — U4b validado nas duas variantes

Run #3093, ID `48191338745`, SHA `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build`: SUCCESS.

Artefatos Principal, não expirados:
- x64 ID `16230543853`, 88,148,061 bytes, SHA-256 `ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af`.
- portable ID `16230244327`, 88,145,117 bytes, SHA-256 `2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36`.
- instalador ID `16232655470`, 62,647,468 bytes, SHA-256 `49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f`.

U4b agora está validado por CI nas duas variantes: Principal #3093 e Equipe #3089. Não houve alteração nos layouts. A compatibilidade física com cada geração antiga de Intel i5/Xeon ainda requer teste em hardware real, sobretudo ausência de F16C/AVX. Score de sincronismo musical permanece 92/100.

## U4b — CI dupla concluída com sucesso (08/12/2026)
- Equipe #3089 / run 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits de código/testes: `ad90606b89f7710cc203544d19a775180655c7f7` e `a906b6fff07fec957beb1c02ff9421eef08a9faf`.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal #3093 / run 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits funcionais: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Artefatos Principal não expirados: app 16230543853 (88,148,061 bytes; SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af); portable 16230244327 (88,145,117 bytes; SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36); installer 16232655470 (62,647,468 bytes; SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f).
- Política implementada: x86/x64 exige AVX+AVX2+FMA+F16C para Cpu; se faltar qualquer flag, RuntimeLibraryOrder contém somente CpuNoAvx; se completo, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva ordem padrão. Configuração antes de WhisperFactory; não usa ForcedRuntimeLibrary e não reconfigura runtime já carregado.
- Testes sintéticos passam para CPU completa, ausência individual de cada flag, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Testar fisicamente em i5/Xeon disponível continua pendente.
- U4b está concluído em código e CI nas duas variantes. Score de sincronismo musical permanece 92/100; nenhuma evidência acústica nova foi gerada.
