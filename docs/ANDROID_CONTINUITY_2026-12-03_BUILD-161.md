# Continuidade — Lyravoxen Android — Build #161

Data: 03/12/2026
Branch: `feature/android-foundation`
Commits: `bb84a4f`, `632236c`, `dc843cc`, `5999abc`
CI: aguardando associação/confirmação do GitHub Actions.

## Contexto
Build #160 (run 47138160888) compilou e iniciou o emulador API 35, mas falhou no connectedDebugAndroidTest antes de criar o ExternalDesktopController. Erro: `Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test`. A Activity host estava declarada no APK androidTest e não no APK alvo.

## Alteração #161
- Activity auxiliar movida para `src/debug` do app principal.
- Manifesto debug registra a Activity no pacote alvo.
- Instrumentation usa targetContext para Intent e AppOp.
- Manifesto androidTest removido.
- Nenhuma lógica de produção do ExternalDesktopController foi alterada.

## Critérios de aprovação
1. Compile Kotlin + testDebugUnitTest.
2. Emulador API 35 inicializa.
3. connectedDebugAndroidTest executa e passa.
4. Presentation abre no display simulado.
5. Presentation fecha quando host vai para STOP/CREATED.
6. Presentation recupera em RESUMED.
7. Presentation fecha quando o display simulado é removido.
8. APK debug é gerado e artefatos publicados.

## Próxima ação
Consultar run do commit `5999abcb015d145b7968aa587f327c7690d2f8a2`. Se falhar, obter logs e ajustar somente o harness, salvo evidência de bug de produção. Não declarar homologação física: emulador não valida DP Alt Mode/HDMI/dock/SKU.

## Pendências de produto
- Desktop externo DeX independente e paridade funcional.
- Auditoria de foco/teclado/mouse/hover/menu/scroll/drag-drop/hot-plug.
- Pedidos offline: salvar conteúdo antes de descartar, TTL 7/14/30 dias, importação MP3/WAV.
- Revisar NetworkCallback e proteção de token via Android Keystore.
- Homologação física por modelo e dock.
- Release APK assinado e avaliação de consumo/acessibilidade.

## Restrições
Não alterar Windows/PC, main ou fazer merge. Preservar minSdk 23. Não integrar DisplayLink Direct sem autorização escrita Synaptics.


## CI #161 associado
- GitHub Actions run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708
- Commit de código: `5999abcb015d145b7968aa587f327c7690d2f8a2`.
- Estado na atualização documental: `in_progress`; resultado final ainda não observado.
