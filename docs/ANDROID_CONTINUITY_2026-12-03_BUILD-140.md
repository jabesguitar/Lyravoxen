# Lyravoxen Android — continuidade do build #140

Data: 03/12/2026
Branch: `feature/android-foundation`
Base de código: `3ef69d58b06748bfb1e654f5c85c0c557725eeb3`

## Objetivo
Melhorar operação desktop físico com teclado, sem interferir na digitação normal.

## Implementação
- `DesktopKeyPolicy` mapeia Ctrl+1..5 para Ao vivo, Letras, Próxima, Bíblia e Ajuda.
- F1..F5, Page Up/Down, Ctrl+setas e teclas de mídia preservados.
- Números sem Ctrl retornam null e não são interceptados.
- Ajuda Android atualizada.
- Teste unitário cobre os cinco atalhos e a não interceptação de números comuns.

## Base de validação
Build #139 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47123835616
APK artifact `15730238565`, 12.817.050 bytes, SHA-256 `9a4387ecec837c0f361772b9b4e0eba2844c0f0abc5e19a0020af770880aa598`.
Relatórios JUnit artifact `15729589036`; contagem XML detalhada ainda não inspecionada.

## Pesquisa tecnológica
Compose BOM recomendado `2026.11.01`; Compose UI/Foundation/Runtime `1.13.1`; Material 3 `1.5.0`; Material 3 Adaptive estável `1.3.0`. Não houve atualização de dependências porque Kotlin `2.0.21`, AGP `8.7.3`, Gradle `8.9` e compileSdk/targetSdk `35` precisam ser verificados como matriz compatível.

## Validação
- CI #140: pendente.
- Teste físico com teclado: pendente.
- Nenhuma homologação USB-C/HDMI declarada.

## Próximas etapas
1. Confirmar CI #140 e inspecionar relatório XML/JUnit.
2. Instrumentar atalhos e navegação no display secundário simulado.
3. Completar menus contextuais, hover, scrollbars, foco e atalhos de edição padrão.
4. Criar etapa isolada de modernização coordenada Kotlin/AGP/Gradle/SDK/Compose.
5. Evoluir desktop Tier 1: painéis configuráveis, múltiplas janelas quando suportadas e drag-and-drop.

## Proteção de escopo
Somente Android e documentação na branch `feature/android-foundation`; nenhum arquivo Windows/PC, `main` ou merge.


## Resultado final #140

Workflow: sucesso. APK artifact `15730384556`, ZIP 12.817.195 bytes; APK interno 13.381.131 bytes, SHA-256 `2ba6e705c0c1a5cee6ca5d09522d173717e1ffde0bb29f3501f3cc66952b8f75`. Relatórios artifact `15730449393`; XML inspecionados: 30 testes, 0 falhas, 0 erros, 0 ignorados, sete classes.
