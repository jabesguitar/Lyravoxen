# P2-11 — hardening adicional de privacidade

Data: 05/12/2026  
Base: `678d19c24d5fc116b0c1b2ca3442df60426c5c6e`  
Branch: `draft/android-p2-11-privacy-hardening`  
HEAD atual: `10dcd01ff932f175874a3394d68627350495076a`

## Mudanças preparadas

1. O campo `reason` no JSON não confia em `ProcessExitDiagnostic.reasonLabel` fornecido no objeto. Ele é reconstruído a partir do código numérico por `ProcessExitDiagnostics.reasonLabel(reasonCode)`, que retorna somente rótulos fixos conhecidos.
2. Campos textuais de fabricante, marca, modelo, versão Android e categorias/estado de display passam por limpeza de caracteres de controle e limites de tamanho.
3. Teste adicional cobre rótulo de saída malicioso, controle de newline, limite de tamanho do modelo e conversão de reasonCode para enum seguro.

## Motivo

O relatório é allow-list, mas uma allow-list ainda deve normalizar conteúdo textual que entra nos campos permitidos. A mudança evita traces arbitrários dentro do rótulo de saída de processo e reduz risco de texto de diagnóstico excessivo/injetado.

## Estado da validação

- Run #447 / 47536818016 aprovou head anterior `b96fec81...`: 190 unitários + 82 instrumentados API35 = 272/272; APK SHA-256 `2e0322888662cf6b70ef417d9a361e1848ed1df438637e93a2c6511709243905`.
- Run #448 / 47537861565 valida head `678d19c...` e estava em andamento na instrumentação API35 na última consulta.
- Esta branch ainda não está no PR #15. Só aplicar após #448 terminar; depois rodar CI novamente.
- Não creditar P2-11 nem integrar sem validação integral e aprovação do usuário.

- Hardening extra: rótulos de fabricante/marca/modelo/Android e estado/categorias de display agora usam allow-list de caracteres imprimíveis (letras, dígitos e pontuação técnica limitada), removendo caracteres invisíveis/bidi; testes incluem U+202E e garantem remoção. 
- O campo `reason` é derivado do `reasonCode` enum, nunca do texto arbitrário `reasonLabel` recebido.

- Métricas de frames agora incluem `available` e `source=main_activity_window`. MainActivity só entrega snapshot se `FrameHealthMonitor.start(window)` retornou sucesso ou se `stop()` confirmou amostra ativa; quando monitor indisponível, relatório declara `available=false` em vez de exportar zeros como se fossem medição real. Testes unitário e instrumentado cobrem origem e disponibilidade.

- Última revisão: `safeLabel` remove também padrões explícitos de URL HTTP(S) e IPv4 antes da allow-list de caracteres. Fixture unitária injeta URL, IPv4 e U+202E em campo de fabricante e exige ausência no JSON exportado. Commits `eac67a1124d95fe4eb63db94c118386b2fbd28cb` e correção de regex `a302c440027d07f60ebef65a415bb595921c23ec`.


## Validação do head anterior e fila atual — 05/12/2026

- CI #449 / run `47538735229` / SHA `f03651e30f27f1408bdae9ce6d61086df3ff497a` SUCCESS: 195 unitários +83 instrumentados API35 =278/278, zero failures/errors/skipped. APK interno 17.748.434 bytes, SHA-256 `0ab653b9db89d8f1cb61f209de4f5f0563bea18c9083f4bcb6c12b41286ee7f9`; artifacts APK `15940477629`, reports `15941200792`.
- Depois do #449, foi acrescentado redaction de URL HTTP(S) e IPv4 nos campos textuais allow-listed, com fixture unitária; branch privacy hardening atual head `d4d7d02e39db28d552750c76ac626907f5c52594`.
- PR #15 atualizado para esse head; CI #450 / run `47539562744` está em andamento. Aguardar XMLs/APK/hash antes de declarar o novo hardening aprovado.

- Achado adicional de revisão: botão antigo **Copiar relatório** copiava JSON bruto de AndroidDisplayDiagnostics, que contém build ID, deviceName/serial USB e nomes de display. Foi substituído por **Copiar diagnóstico seguro**, reutilizando o mesmo builder allow-list usado no SAF; status/erros/cancelamento são tratados e CancellationException é repropagada. Commit `8a3d584691c2b2408cb6243101bb0feeda41574a`. Esta alteração ainda aguarda nova CI após #450.

- Test instrumentado de UI preparado: `AndroidSupportDiagnosticsUiInstrumentedTest` navega para Ajuda, aciona **Copiar diagnóstico seguro**, lê clipboard Android e verifica schemaVersion/privacy sem buildId/deviceName/serialNumber/PRIVATE/URL. Head da branch foi atualizado com este teste; ainda não validado por CI.

- Robustez do UI test: aguarda o botão **Copiar diagnóstico seguro** estar habilitado (diagnóstico carregado) antes de clicar, evitando race com o `LaunchedEffect` inicial. Commit `02c9d87f2fb876f7282da091a53e8403e116a152`; aguarda validação após #451.

- Para reduzir fragilidade do UI test, foram adicionados tags semânticos estáveis `workspace-help` e `support-copy-safe`; o teste navega/aciona por tag em vez de texto localizado. A aba Ajuda usa `performScrollTo()` antes do clique. Commits `bab631697ca761b48346fc818a037bf5e3b2efa2`, `d9e37e732e98e6762c495a4d8e993bce139a5643`, `f8d00abf53f4ea0429dc33c6e759cd344bf5556d`. Ainda não validados; aplicar após #451.


## Resultado #451 e correção do teste de UI — 05/12/2026

- Run #451 / `47540358905` / SHA `bb03a5f38895cf2504c98a1702922b1bf401a2d3` FAILURE durante `:app:compileDebugAndroidTestKotlin`; 195 unitários passaram, mas instrumentação nem iniciou e APK foi skipped.
- Causa exata: import inválido `androidx.compose.ui.test.waitUntil`; `waitUntil` é método do `ComposeTestRule`, chamado como `composeRule.waitUntil`, sem import top-level.
- Nenhuma assertion foi removida. Correção em commit `9fce4e2ea33eacaf7909a1a0b657560cc70fc2c5`, removendo somente o import inválido. Tags semânticos `workspace-help` e `support-copy-safe` foram preparados para estabilidade do UI test.
- Próximo passo: atualizar PR #15 para o head atual desta branch depois da CI #451 ter terminado e executar run #452. Aguardar 84 instrumentados ou contagem real, zero falhas/skipped e APK do mesmo SHA.
