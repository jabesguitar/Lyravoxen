# CHECKPOINT — BUILD #280 APROVADA / EXTERNAL FRAME HEALTH

# ESTADO ATUAL — BUILD #280 APROVADA / MONITORAMENTO DO DESKTOP EXTERNO

**Data da atualização:** 04/12/2026 UTC  
**Branch:** `feature/android-foundation`  
**HEAD real confirmado pela API de branches:** `a309404e7e50a7ae0d32d99c4c20390ece1ac295`  
**Último código funcional submetido:** `a309404e7e50a7ae0d32d99c4c20390ece1ac295`  
**Builds em execução na última consulta:** #281 (47247848170), #282 (47247860034), #283 (47247869781). São commits sequenciais e cada run deve ser conferido separadamente.  
**Último build concluído e inspecionado:** #280 / [run 47246454914](https://github.com/jabesguitar/Lyravoxen/actions/runs/47246454914) — SUCCESS no SHA `80b282c2c404c7b668fa6401dd3c67a40d2cf30a`.

## Resultado #280 — DataStore UI migration aprovada
- 59 testes unitários + 24 instrumentados = **83/83**, zero failures, zero errors, zero skipped.
- Testes instrumentados incluíram migração DataStore, preservação de chaves Keystore, defaults, TTL e concorrência; testes de Presentation, persistência, offline e cofres também passaram.
- APK artifact: `15793573924`, ZIP 16.694.655 bytes; APK interno 17.387.644 bytes; SHA-256 interno `f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658`.
- Relatórios artifact: `15794737890`, ZIP 96.892 bytes, digest `a9f15924e0f382b06ec30fa00ea782a3721aa56c9d74b118909c83880569da59`.
- Artefatos disponíveis até 18/12/2026.
- #280 valida a integração DataStore na MainActivity. Não é homologação física nem release assinada.

## Nova etapa — Frame Health também na janela externa
- Auditoria confirmou que MainActivity já monitora frames da janela do telefone por JankStats, mas Presentation externa não tinha tracker próprio.
- Commit `7fa4354dc469f53a2883afce03cbe018357af0f3`: adiciona FrameHealthMonitor dedicado ao Window da Presentation, encerra tracking em dismiss/stop, salva snapshot e emite resumo somente em builds debuggable.
- Commit `89e920ff3d6f6ed71bfbdb6a2d5283055c641e0c`: adiciona probe interno para validar lifecycle do monitor.
- Commit `a309404e7e50a7ae0d32d99c4c20390ece1ac295`: teste instrumentado verifica início do monitor quando Presentation abre, finalização ao host ir para background e ausência de tracker ativo após dismiss.
- Builds associados: #281 / run 47247848170 (SHA 7fa4354), #282 / run 47247860034 (SHA 89e920f), #283 / run 47247869781 (SHA a309404). Todos estavam in_progress na última consulta. Não aprovar a etapa antes de examinar #283 e os resultados de #281/#282.
- Escopo estritamente Android; nenhum arquivo Windows, workflow Windows, main ou merge alterado.

## Próxima ação obrigatória
1. Aguardar e inspecionar #281, #282 e #283. Se qualquer run falhar, ler logs do commit/run exato; corrigir causa específica; gerar CI verde no HEAD.
2. Se #283 passar, revisar XMLs e confirmar contagem total, APK e hashes.
3. Próxima grande pendência de produto: Presentation é fechada em `Activity.ON_STOP`; logo, hoje a tela externa não tem independência real do lifecycle da Activity do telefone. Projetar e implementar caminho API26+ com Activity própria no display secundário, deixando Presentation como fallback API23–25. Fazer isso em fatias pequenas com teste de display simulado, sem quebrar o caminho atual.
4. Em seguida: validação completa de interação externa (teclado Tab/setas/Enter, clique direito, hover/scroll, foco), Macrobenchmark/Perfetto, memória/ANR e thermal headroom com fallback de API.
5. Preparar versão candidata completa e checklist de homologação física. A matriz de aparelhos continua sem nenhum modelo homologado fisicamente.

## Visão honesta de conclusão
- O APK Android já compila e os serviços centrais têm cobertura automatizada, mas o projeto não está pronto para declarar concluído: a independência real da tela externa ainda não está implementada, há testes adaptativos de entrada/desktop pendentes, e nenhuma homologação física foi feita.
- Meta de entrega desta fase: versão candidata funcional, CI verde e roteiro de testes de aparelhos reais. Só declarar produto concluído após os testes do usuário e correções de regressões.

## Restrições permanentes
- Não alterar `main`, não modificar Windows/Desktop, não fazer merge.
- Preservar minSdk 23; sem root, Shizuku ou APIs pagas.
- Preservar Media3/MediaSession, áudio, fila, letras, Bíblia, Pedidos/ACKs, offline/SAF, Keystore e DataStore.
- DisplayLink Direct continua bloqueado até confirmação escrita de licença/redistribuição/custo. DP Alt Mode exige hardware compatível; USB Host isoladamente não gera saída de vídeo.
- CI verde não equivale a homologação física. Não inventar resultados de hardware ou desempenho.

## Requisitos recuperados
- APK leve e gratuito, compatível com Android antigo (minSdk23).
- UI adaptativa de telefone e desktop, fontes legíveis, tema claro/escuro.
- Desktop externo Lyravoxen independente de Windows/Holyrics/Rollerix quando o transporte/hardware permitir.
- Áudio local/background estável; preservar metadados informados manualmente.
- Pedidos com sincronização, ações de fila e cópia offline; TTL 7/14/30 dias e importação MP3/WAV.
- Bíblia, biblioteca de letras, sincronização/projeção e recursos existentes sem regressão.
- Reconhecimento de letras gratuito/local é objetivo, sujeito à viabilidade técnica; não substituir por serviço pago.
- Manter histórico cronológico e checkpoint compacto no GitHub em cada etapa importante.

---


## Evidências verificadas
- Run #280: https://github.com/jabesguitar/Lyravoxen/actions/runs/47246454914
- APK artifact: https://github.com/jabesguitar/Lyravoxen/actions/runs/47246454914/artifacts/15793573924
- Reports artifact: https://github.com/jabesguitar/Lyravoxen/actions/runs/47246454914/artifacts/15794737890
- APK SHA-256: f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658
- JUnit: 59/59 unit + 24/24 instrumented, zero failures/errors/skipped.
- HEAD branch verificado por GET /branches/feature/android-foundation: a309404e7e50a7ae0d32d99c4c20390ece1ac295.
## 04/12/2026 — Build #283 aprovada: monitor de frames da Presentation validado

- Run #283 / 47247869781 / SHA a309404e7e50a7ae0d32d99c4c20390ece1ac295: SUCCESS.
- Relatórios XML inspecionados: 59 testes unitários + 24 instrumentados = **83/83**, zero falhas, zero erros, zero ignorados.
- O teste `ExternalDesktopControllerInstrumentedTest.presentationFollowsSecondaryDisplayAndHostLifecycle` passou (6,247 s), incluindo as novas assertions: monitor de frames inicia quando Presentation abre, snapshot é finalizado ao encerrar e tracker não permanece ativo após dismiss.
- APK artifact 15798450042, ZIP 16.695.179 bytes, APK interno 17.387.637 bytes, SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2.
- Relatórios artifact 15798560062, ZIP 108.200 bytes, digest e52aba91a66e88085d7097a0dc212c76c98a9118f90010225bb73a0e5799ae2a.
- Runs #281, #282 e #283 aprovadas nos seus SHAs individuais; #283 é a evidência direta do ciclo de vida do tracker externo. Artefatos expiram em 18/12/2026.
- D8/R8 emitiu avisos de Kotlin metadata; builds #281–#283 concluíram com SUCCESS. Mantida pendência P0-09 para teste comparativo de compatibilidade, não classificada como falha funcional.
- Próxima tarefa de código: iniciar a arquitetura Activity externa API26+ e Presentation fallback API23–25 conforme `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`. Não remover fallback atual.
- O monitor de frames da Presentation está CI-validado, mas isso não torna o DeX independente do lifecycle da MainActivity. Essa independência permanece pendente.

---

