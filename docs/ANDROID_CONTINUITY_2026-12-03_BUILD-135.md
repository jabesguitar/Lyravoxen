# Continuidade Android — build #135 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `fc9e735f542e4d370b5b23ed9d50e7fd9d5e7c48`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029475485
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15683755445`, 12.816.566 bytes.
- SHA-256: `ba86b9d94fb464582cc075bc316c6d962e8bf37d5ce09a921ec5a18d93f9ebf2`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029475485/artifacts/15683755445

## Mudança
A Presentation externa agora protege as transições de lifecycle contra eventos duplicados:
- onStart() só avança se o estado estiver CREATED.
- onStop() envia ON_STOP apenas se o lifecycle estiver STARTED e ON_DESTROY apenas uma vez.
- onSaveInstanceState() não tenta salvar depois de DESTROYED.
- Mantém callback de recovery e limpeza da janela.

## Limites
- Build confirma compilação/testes, não ciclo de vida real de HDMI; validar sleep/wake, hot-plug e background/foreground no plano físico.
