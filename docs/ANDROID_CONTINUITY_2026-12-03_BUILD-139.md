# Lyravoxen Android — continuidade do build #139

Data: 03/12/2026
Branch: `feature/android-foundation`
Base auditada: `458988040b32f32d8ef62ed06ba365dd7cea59fa`

## Objetivo
Fortalecer a decisão de ciclo de vida da Presentation para mudanças na topologia de monitores, sem alterar o comportamento de funcionalidades existentes.

## Diagnóstico e implementação
- A decisão de conservar uma Presentation estava inline e não tinha testes unitários específicos para troca do display preferido, display inválido ou desligado.
- Extraída a política pura `PresentationConnectionPolicy.shouldKeep` em `ExternalDisplayPolicies.kt`.
- `ExternalDesktopController` usa a política para conservar a Presentation somente quando o ID atual continua sendo o ID preferido e o display está válido e ligado.
- Mantido o fluxo existente de descartar uma Presentation obsoleta e reavaliar o destino disponível.
- Adicionados quatro testes unitários de regressão.

## Arquivos Android alterados
- `android/app/src/main/java/com/lyravoxen/android/data/ExternalDisplayPolicies.kt`
- `android/app/src/main/java/com/lyravoxen/android/data/ExternalDesktopController.kt`
- `android/app/src/test/java/com/lyravoxen/android/data/ExternalDisplayPolicyTest.kt`

## Validação
- Base CI: build #138 aprovada, 25 testes/0 falhas/0 erros/0 ignorados.
- Build #139: aguardando GitHub Actions.
- Teste físico real: não executado.
- Esta alteração não acrescenta compatibilidade de vídeo físico; evidência continua por SKU/fabricante.

## Proteção de escopo
Somente branch Android. Nenhuma alteração em Windows/PC, `main`, merge ou release.

## Próxima ação
Consultar resultado completo do build #139; corrigir somente falhas comprovadas; planejar camada instrumentada de Presentation, foco e hot-plug. Homologação HDMI/DP exige aparelho, cabo/dock e monitor reais.


## Pesquisa complementar — connected displays e entrada desktop (03/12/2026)

Fontes oficiais Android:
- Connected displays: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays
- Android 16 QPR3 connected display: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Display secundário simulado: https://source.android.com/docs/core/display/multi_display/testing-dev-environment
- Input compatibility Compose: https://developer.android.com/develop/ui/compose/touch-input/input-compatibility-on-large-screens

### Conclusões
1. Android 16 QPR3 oferece desktop windowing/connected display em aparelhos suportados, com janelas livres/maximizadas e mouse/teclado. É capacidade do sistema/OEM em modelos selecionados, não universal e não deve ser confundida com a Presentation própria do Lyravoxen nem com suporte físico em qualquer USB-C.
2. O app não deve presumir que Display/configuração permaneça constante: resolução, refresh e densidade podem mudar. Deve consultar métricas dinamicamente, usar dp e preservar/restaurar estado quando Activity for movida/recriada.
3. Em Compose, Button/clickable geralmente participa da navegação por teclado; componentes customizados precisam de foco explícito e grupos de foco em estruturas complexas. Testar interface sem mouse, incluindo Tab/setas/Enter.
4. Homologação desktop precisa cobrir clique direito/context menu, hover/cursor, scroll de roda/trackpad e drag-and-drop. Clique primário isolado não aprova entrada desktop completa.
5. AOSP documenta display secundário simulado como método rápido para testar multi-display. Isso testa UI/Presentation, mas não comprova DP Alt Mode, HDMI, dock ou compatibilidade elétrica.

### Validação incremental
- Adicionar etapa SIMULATED DISPLAY antes da homologação de cabo: ativar Force desktop mode nas opções do desenvolvedor, reiniciar se solicitado, criar display simulado e interagir com mouse/teclado.
- Separar resultados: UI em display simulado; Presentation em display secundário; teste físico DP/HDMI por SKU; transporte USB gráfico apenas se autorizado.
- Próxima auditoria de código: foco visível/Tab/setas, clique direito, hover, drag-and-drop, scroll e revalidação de configuração/densidade.

Esta pesquisa não altera a matriz de compatibilidade por SKU nem prova saída física em qualquer aparelho. Nenhum teste físico foi realizado.
