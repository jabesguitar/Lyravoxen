# Lyravoxen Android — fundação independente

Este é um aplicativo Android nativo em Kotlin + Jetpack Compose, separado do projeto Windows WPF.

## Build local
Requisitos: JDK 17, Android SDK 35 e Gradle 8.9.

```bash
cd android
gradle :app:assembleDebug
```

APK: `app/build/outputs/apk/debug/app-debug.apk`.

## Build pelo GitHub Actions
Workflow: **Android APK build** em `.github/workflows/android-build.yml`.
Execute manualmente em Actions ou envie alterações para `android/**`. O artefato `Lyravoxen-Android-APK-debug` contém o APK instalável de depuração.

## Arquitetura inicial
- `app/src/main/java/com/lyravoxen/android/MainActivity.kt`: interface Compose, navegação entre as cinco áreas e preferência claro/escuro.
- `data/RemoteControlClient.kt`: integração opcional com a API HTTP local do Lyravoxen Windows.
- `res/`: identidade visual e ícone Android vetorial independente.
- `AndroidManifest.xml`: permissões de rede e entrada do aplicativo.

## Limite desta primeira fundação
O APK inicial é uma base de interface e conectividade, não uma versão funcional completa equivalente ao Windows. As telas e a comunicação com o servidor Windows são o ponto de partida. Player oficial do YouTube, armazenamento local de letras, sincronização, biblioteca offline, projeção Android, leitura bíblica local e operação independente serão implementados em etapas próprias e testados separadamente. Não há extração nem download de áudio do YouTube nesta fundação.


## Última compilação validada

- GitHub Actions: [Android APK build #5](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046) — sucesso.
- Commit: `da7b3810ab55a3dc9a553202d23ecf59e089f677`.
- Artefato instalável debug: [Lyravoxen-Android-APK-debug](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046/artifacts/15672010410).
- Requisito mínimo: Android 8.0 (API 26).

## Primeiro teste em aparelho

1. Baixe o artefato ZIP pelo link acima e extraia `app-debug.apk`.
2. Instale no aparelho Android; autorize a instalação da fonte usada se o sistema solicitar.
3. Abra e confira ícone, estabilidade e navegação pelas cinco áreas.
4. Alterne tema claro/escuro.
5. Em Letras, digite título/intérprete, cole a letra separando parágrafos com uma linha em branco, selecione blocos e confira a prévia local.
6. Teste rotação, telas de tamanhos diferentes e DeX/tela externa, se disponíveis.
7. Informe modelo do aparelho, versão Android, capturas e passos que causaram qualquer falha.

**Importante:** este APK é uma versão debug de teste inicial. Ainda não equivale ao Windows: pesquisa/player, sincronização real, fila funcional, Bíblia com texto, biblioteca persistente/offline, integração remota ligada à tela e projeção externa não estão concluídos. Os controles demonstrativos não devem ser tratados como comandos operacionais. A compilação aprovada confirma build e empacotamento, não validação física nem paridade funcional.
