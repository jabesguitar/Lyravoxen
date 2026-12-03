# Continuidade Android — build #134 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `e6e6af0174ea8251def5e44c894d1be040527d77`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029309386
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682762299`, 12.816.484 bytes.
- SHA-256: `7c387c9e0115a0a88ef358e46841e4c919273713755d9eae83fa9ba75bfc0b75`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029309386/artifacts/15682762299

## Mudança
O breakpoint responsivo do telefone e do monitor agora usa a mesma política `DesktopLayoutProfile.isCompact(widthDp, heightDp)`, em vez de apenas verificar largura >=600dp. Isso considera altura e densidade:
- layouts compactos em telas pequenas/alta densidade, inclusive 720p lógico 853×480dp;
- layout expandido com sidebar em telas maiores;
- perfil 4:3/16:9/ultrawide coberto por testes.

## Limites
- Build valida código e testes unitários, não substitui teste físico em monitores de proporções/resoluções reais.
