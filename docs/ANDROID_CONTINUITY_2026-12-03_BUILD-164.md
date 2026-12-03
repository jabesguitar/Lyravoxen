# Continuidade Android — Build #164 — 03/12/2026

## Repositório
- Repo: https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- Commit: `5999abcb015d145b7968aa587f327c7690d2f8a2`
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708
- Resultado: SUCCESS.

## Mudança validada
A sequência #161 corrigiu o host de instrumentação: Activity em `src/debug`, manifesto debug para o APK do app-alvo, alvo via `instrumentation.targetContext`, manifesto androidTest removido. A build #164 removeu a declaração obsoleta do host no manifesto de teste.

## Evidência de CI
- Compile Kotlin: sucesso.
- Emulador API 35/KVM: sucesso.
- connectedDebugAndroidTest: sucesso.
- assembleDebug e upload: sucesso.
- Unit tests: 36; failures 0; errors 0; skipped 0.
- Instrumented: 1; failures 0; errors 0; skipped 0.
- Teste instrumentado: `presentationFollowsSecondaryDisplayAndHostLifecycle`, 6,235 s. Cria display overlay 1280x720/160, abre Presentation, fecha em host STOP, recupera em RESUME e fecha após remover display.

## Artefatos
- APK artifact: 15743957332; ZIP 15.124.140 bytes; SHA-256 ZIP `45dd43d08140c852bc2b17a012a37840aae6637505b58c30a3dadd4e65fc2141`.
- JUnit artifact: 15744172243; ZIP 47.698 bytes; SHA-256 ZIP `9a6c91f088c4da18084900959f3ed0aace113643f2cb800b21dd536a49da7bbb`.
- Expiram em 17/12/2026.

## Pesquisa e decisões
- Android 16 QPR3 connected display GA em dispositivos suportados; integrar como ambiente complementar, mantendo Presentation como compatibilidade Android 6/API23+.
- WindowManager 1.5.0 / breakpoint Large (1200–1600dp) e Extra-large (>=1600dp) merecem análise de dependência e versão mínima antes de integração.
- Taskbar Apache-2.0 é referência de UX/teclado/mouse, sem runtime dependency necessária.
- XDesk/Termux:X11 GPL-3.0 e MagicDesk GPL-3.0 não serão copiados sem análise legal; MagicDesk exige Android 14+ para APK e 15+ para managed desktop e pode depender de permissões elevadas.
- Não adotar Shizuku/root, shell privilegiado ou APIs ocultas como requisito para o produto.
- DisplayLink Direct não integrar até autorização Synaptics escrita de runtime, redistribuição e custo.

## Limites conhecidos
- Simulação AOSP de display secundário não é hardware HDMI/DP físico e possui regras de confiança do sistema.
- Sem teste por SKU, cabo, dock, PD, áudio, mouse/teclado físico ou sleep/wake.
- Sem confirmar saída física DP Alt Mode de aparelhos modestos; nenhum software consegue criar DP Alt Mode se o SoC/porta/firmware não oferecem.
- APK debug, sem release assinada.

## Próxima etapa
1. Fazer a workspace externa refletir seções/ações reais do Android e completar navegação Pedidos no display externo.
2. Projetar painéis adaptáveis configuráveis e estado persistente local, sem duplicar lógica nem degradar aparelho fraco.
3. Testes instrumentados de foco/Tab/Enter, mouse/scroll, atualização de configuração/densidade, múltiplos displays e hot-plug.
4. Auditar funções Android locais versus funções que ainda chamam PC/serviço remoto; avançar para paridade sem tocar WPF.
5. Planejar homologação física por SKU com inventário do equipamento real do usuário.

## Regras fixas
Não editar Windows/PC, main ou merge. Somente Android/documentação/workflow Android na branch feature/android-foundation. Registrar mudanças e resultados em RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_IMPLEMENTATION_LOG.md e docs/ANDROID_BUILD_INDEX.md.
