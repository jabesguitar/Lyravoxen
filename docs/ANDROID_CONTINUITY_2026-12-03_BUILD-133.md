# Continuidade Android — build #133 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `67cce33fc3fa07285f1e5656bad5f171bec1b267`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029076285
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15683087648`, 12.816.390 bytes.
- SHA-256: `d9075767dd5c76b62e68bc24ab91bfedfd1454df811f14ac5a5f222d325ec085`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029076285/artifacts/15683087648

## Mudança
A aba Ajuda foi atualizada para refletir o estado real:
- A área de trabalho externa renderiza a interface completa e compartilha estado com o telefone.
- A Presentation não depende de Samsung DeX.
- DisplayLink Presenter é espelhamento, não segunda área independente.
- DisplayLink Direct 2.1.0 é candidato de vídeo USB sem root para ARM64/USB Host, mas não está integrado enquanto licença/custo de produção não forem confirmados.
- A interface completa está implementada; testes físicos ainda pendentes.

## Funcionalidade cumulativa
Inclui as mudanças anteriores da #132: desktop completo, lifecycle próprio, recovery, atalhos, layouts compacto/expandido/ultrawide, diagnóstico USB/display e mitigação Gradle workers=2.
