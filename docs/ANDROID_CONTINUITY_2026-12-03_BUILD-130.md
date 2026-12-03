# Continuidade Android — build #130 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `cd162b9b1c472359c59eb371eb4f9ec393483042`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028342107
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682428915`, 12.815.976 bytes.
- SHA-256: `eaa8f98ba2777da5accad0e0bc68d1e989daf2b5a276925130a74f6f3d0c9f68`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028342107/artifacts/15682428915

## Mudanças validadas
- Testes de `DesktopLayoutProfile` incluem telas ultrawide 2560×1080 e 3440×1440.
- O perfil de layout do desktop externo seleciona modo compacto ou expandido com base em dp; a área principal tem largura máxima de 1800dp em ultrawide.
- Layout mantém navegação compacta em telas menores/alta densidade e sidebar em telas maiores.

## Limites
- CI verde não substitui teste físico em monitores 4:3, 16:9 e ultrawide.
