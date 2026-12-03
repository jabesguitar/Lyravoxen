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
