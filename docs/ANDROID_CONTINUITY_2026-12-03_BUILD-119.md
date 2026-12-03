# Continuidade Android — build #119 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `6bd765eca3a4719b01fb62352eabc332d8e3d4f3`

## Resultado

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47026550123
- Run ID: `47026550123`
- Build: #119
- Resultado: success.
- Kotlin/recursos + JUnit: sucesso.
- assembleDebug: sucesso.
- Upload: sucesso.
- Artefato: `Lyravoxen-Android-APK-debug`
- Artifact ID: `15681684005`
- Tamanho: 12.788.865 bytes
- SHA-256: `f8fab44e8583c89f3e4da331889c41d2ff297fd7ebe03fabedd78cf94ac5bbd7`
- Expira em: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47026550123/artifacts/15681684005

## Código validado

- Caminho de abertura manual e automático agora passa o contexto de aplicação para Presentation de forma consistente, deixando o próprio Android criar o contexto de janela/display.
- Verificação de apresentação existente consulta `DisplayManager.getDisplay(displayId)` para usar o estado atual, em vez de confiar em objeto Display armazenado.
- Evento `onDisplayChanged` também consulta display atualizado para validar presença/estado.
- Build confirma compilação/testes/empacotamento, não comportamento físico de HDMI, hot-plug, mouse ou teclado.

## Próximas etapas

- A build #120 valida a nova UI completa e interativa no monitor externo.
- A #121 valida owners de lifecycle/saved-state no ComposeView externo.
- A #122 valida mapeamento de atalhos de teclado com testes JUnit.
- Continuar teste físico por modelo/variante e não declarar compatibilidade universal.
