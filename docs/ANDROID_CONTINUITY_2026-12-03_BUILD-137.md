# Continuidade Android — build #137 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `2cf38d7815da7c43daa6fcf8afca12f0c3aa8a0c`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029803412
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682388399`, 12.816.770 bytes.
- SHA-256: `2b403bab10e8347b08d995f84a619bf4dffd6a8abfab84863eaab8efa7b11a31`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47029803412/artifacts/15682388399

## Mudança
Diagnóstico e Ajuda deixam explícita a distinção entre suporte técnico e autorização jurídica do DisplayLink Direct:
- O modo Android não-rooted 2.1.0 é documentado tecnicamente.
- A licença pública limita uso a configuração/teste e deixa ambíguo o runtime de vídeo em produção e a redistribuição do SDK em APK público.
- O JSON de diagnóstico inclui `licenseStatus=production_rights_unconfirmed` e declara que o Direct SDK não está integrado.
- O app não inclui nem distribui binários proprietários.

## Funcionalidade cumulativa
Inclui o código aprovado nas builds #120–#136: workspace completo no monitor, lifecycle próprio e protegido, layouts responsivos, atalhos, diagnóstico, USB Host opcional e ajustes CI.

## Decisão pendente
Não integrar DisplayLink Direct até receber confirmação escrita da Synaptics sobre runtime, redistribuição e custos/royalties. O usuário deve autorizar eventual contato sem compromisso.
