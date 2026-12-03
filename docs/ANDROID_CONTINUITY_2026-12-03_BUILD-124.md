# Continuidade Android — build #124 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `253d1893a3b5ef812179b0173266c4ec356492e3`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47027678038
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682715860`, 12.808.622 bytes.
- SHA-256: `8d19a949348ab239871d4d8bd2a2501067d6cf6063d3a2be50b2ca87a1b02ce9`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47027678038/artifacts/15682715860

## Mudanças
- Presentation externa respeita ciclo de vida da Activity hospedeira: abre quando a Activity inicia, fecha quando para, e não tenta recuperar quando o host está abaixo de STARTED.
- `PresentationRecoveryPolicy` agora considera o estado do host e tem teste JUnit para não reabrir com Activity parada.
- Fechamento manual continua respeitado; o monitor não é reaberto automaticamente depois de o usuário ocultar o desktop.

## Limites
- Sem teste físico ainda; #126 substitui os owners emprestados da Activity por lifecycle/saved-state próprios da Presentation, mais apropriados para o ciclo de vida da janela externa.
