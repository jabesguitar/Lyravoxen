# Continuidade Android — build #125 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `2ef36ad2577dda8dca1bb043c3c88087dda8a4d6`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47027795874
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682765822`, 12.808.791 bytes.
- SHA-256: `015fce18c6ed9923c2da3bf82fc00993434c7c04ad864f3a8d8176745d28ea4f`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47027795874/artifacts/15682765822

## Mudanças
- Aba Ajuda agora documenta atalhos do desktop externo:
  - F1 Ao vivo; F2 Letras; F3 Próxima; F4 Bíblia; F5 Ajuda.
  - Page Up/Down e Ctrl + setas para navegar blocos.
  - Play/Pause, Anterior e Próxima para áudio.
- Atalhos já têm mapeamento isolado e testes JUnit adicionados na #122; a #124 validou os testes após corrigir os owners do ComposeView.

## Limites
- Build não comprova comportamento físico de teclado/mouse; consultar `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`.
