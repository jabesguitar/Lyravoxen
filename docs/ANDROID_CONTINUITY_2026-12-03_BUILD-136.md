# Continuidade Android — build #136 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `85c72d2d0483e1496a6773218de157a4561b7b68`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029512447
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682717650`, 12.816.653 bytes.
- SHA-256: `ca7c3fd60c2e4177b9c98fba9b24f08a5251e2f79404d0e0ddb2b247342ff0f3`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029512447/artifacts/15682717650

## Mudança
Manifest declara `android.hardware.usb.host` com `required=false`:
- dispositivos com USB Host podem ser avaliados para adaptadores USB DisplayLink;
- aparelhos sem USB Host continuam podendo instalar o Lyravoxen e usar DP Alt Mode nativo;
- a loja não deve filtrar dispositivos apenas por não possuírem USB Host.

## Limites
- A declaração opcional não implementa DisplayLink Direct nem prova compatibilidade com adaptadores; o SDK segue bloqueado por revisão de licença.
