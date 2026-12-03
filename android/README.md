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


## Portabilidade funcional atual — Android/DeX

A versão Android agora inclui uma primeira camada funcional integrada aos serviços existentes do Windows:
- Cliente HTTP com PIN para os comandos remotos já existentes em `RemoteControlServer`.
- Controles remotos para estado, play/pausa, encerrar, avançar/retroceder frases, limpar/retomar telão, preparar/trocar/tocar próxima, fila, volume, busca de letra no Vagalume configurado no PC, confirmação de letra, estimativa e marcação por toque.
- Envio de letra para a música atual ou próxima usando os comandos `lyricsnow` e `lyricsnext` do Windows.
- Player YouTube incorporado no app por WebView oficial, com busca e reprodução incorporada sem extrair/baixar áudio.
- Biblioteca local no aparelho para guardar título, intérprete, link e letra.
- Leitor bíblico com as mesmas versões livres/licenciadas declaradas no serviço Windows e cache local de livros/capítulos consultados.
- Saída de letras para monitor externo via Android Presentation, quando o sistema expõe um display de apresentação; seleção de bloco atualiza o texto da projeção.

### Preparação de rede
No computador, mantenha o Lyravoxen Windows aberto. Use o endereço e o PIN exibidos na janela Controle pelo celular. O celular e o PC precisam estar na mesma rede local; permita a porta do controle remoto no Firewall do Windows, se solicitado. Na aba Ao vivo do Android, informe o endereço completo (ex.: `http://192.168.0.10:5280`) e PIN.

### Limites que ainda permanecem
- A ligação remota depende do Windows estar ligado, com o Lyravoxen aberto e acessível na rede. Não altera nem substitui o programa Windows.
- O player YouTube incorporado depende de internet, disponibilidade do vídeo e políticas/restrições do próprio YouTube; anúncios do YouTube não são removidos.
- A biblioteca Android guarda metadados e texto de letra, não baixa áudio protegido.
- A marcação temporal e sincronização que comandam o player Windows são executadas no PC via comandos remotos. O Android ainda não tem reconhecimento automático de áudio próprio.
- A Bíblia usa a API Midvash na primeira consulta; livros/capítulos consultados ficam em cache privado local. O primeiro acesso requer internet.
- A projeção externa só funciona se o Android/DeX apresentar um display secundário na categoria Presentation. Não foi validada em hardware físico ainda.
- Ainda não há APK release assinado; o artefato do Actions é debug.


## APK integrado mais recente para teste

- Build #23 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500
- Artefato ZIP: https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500/artifacts/15671577280
- Teste integrado único: [docs/ANDROID_DEX_TEST_CHECKLIST.md](../docs/ANDROID_DEX_TEST_CHECKLIST.md)

## Primeira prova de conceito de desktop externo

- A área externa Compose é aberta automaticamente quando o Android informa um display secundário na categoria Presentation.
- Na aba Ajuda, o usuário pode iniciar um receptor Web local para TV/TV Box na mesma rede. O app mostra uma URL com token temporário e oferece copiar o endereço.
- O receptor mostra seção, música, intérprete e conteúdo de letra atualizados pelo celular. É uma tela de visualização, não um controle remoto completo.
- O receptor só inicia após ação explícita e deve ser desligado quando terminar.
- A saída HDMI continua dependente de DP Alt Mode ou hardware USB DisplayLink compatível. O receptor Web contorna a necessidade de vídeo no telefone usando outro dispositivo com navegador, mas exige rede local.


## Build Android #56 — player local incluído

- Run #56 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47015797001
- Commit: 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1
- Artefato ZIP: https://github.com/jabesguitar/Lyravoxen/actions/runs/47015797001/artifacts/15676901156
- SHA-256 do artefato: 5b0b3dd83c948ab8d8d154c5b7d28984571e0fc42028b0a397d9be17949db218
- O build compila Media3/ExoPlayer, MediaSessionService e o seletor SAF. A reprodução ainda precisa ser testada em aparelho Android; não interpretar CI como validação funcional física.
- minSdk do projeto Android: API 23 (Android 6.0), sujeito à compatibilidade final das dependências e testes.


## Build Android #60 — fila local de áudio

- Run #60 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016349727
- Commit: ccf1cc560dbf75084ddc05fa8f3432733e79689f
- Artefato ZIP: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016349727/artifacts/15677895643
- SHA-256: d40cd5668fa64c7bfbf159d11f1ebc93947c3d76662f35568df14e974a6960bd
- Inclui player local Media3, seleção múltipla SAF, fila e controles anterior/tocar/pausar/próxima. O build valida compilação e empacotamento; ainda requer teste em telefone.


## Build Android #62 — reconciliação da fila

- Run #62 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016799403
- Commit: 67c82ab594839d1a4ff8a402e06b563f936fc513
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016799403/artifacts/15676766606
- SHA-256: fa69dc48cca3ccfa74f919a8c430491c15f72e0e2c4870a52824adbc8a8bcde0
- Restauração da fila compara URIs persistidas e fila ativa antes de alterar o player.


## Build Android #67 — MediaSession no desktop externo

- Run #67 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017463145
- Commit: 11bdc9870534f839c51f6434c62fb42bc2ecf893
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017463145/artifacts/15677534196
- SHA-256: 5f5d6babaca345b60386776b5b5a4d9a401815c6f6d421b1fdeceda352cab651
- O Presentation mostra faixa/estado e permite play/pause via o mesmo MediaController do telefone; tecla Media Play/Pause também aciona.
- Build #66 falhou por import Context ausente no helper, corrigido e aprovado em #67.


## Build Android #72 — controles completos do player no desktop

- Run #72 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017970525
- Commit: a554a3c0797bc1edf5035e069880d36a60307b5b
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017970525/artifacts/15677653006
- SHA-256: 434e4fb70e91d892175168c84e214529025836fc8c4ab83d497a95c39034ccf7
- Desktop Presentation inclui faixa, anterior, play/pause e próxima; botões de navegação desativados para fila de uma faixa. Teclas multimídia também ligadas ao mesmo MediaController.


## Build Android #78 — testes JUnit habilitados

- Run #78 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47018478049
- Commit: 394f963d2d13bf8ec61826f8a45d71668fb31c55
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47018478049/artifacts/15678635589
- SHA-256: 42c93a02c80502c0fe1fe6f71080abbff79cd9e59734cd8d399305d53a17099e
- Quatro testes JUnit da fila local passam; workflow executa testDebugUnitTest antes do APK.


## Build Android #85 — áudio vinculado à biblioteca

- Run #85 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47019786826
- Commit: d0d8877854b83455e32738fdfa67d41cd386235e
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47019786826/artifacts/15677649969
- SHA-256: 3011d712427161d5e4fb2073674c79926c9800debb88d9dc33c35238b2ba7541
- SavedSong armazena audioUris; salvar associa fila SAF, carregar restaura e prepara o player. Registros antigos seguem compatíveis.


## Build Android #87

- Run #87 aprovado: https://github.com/jabesguitar/Lyravoxen/actions/runs/47020334921
- Commit: 137a619ec1558a0c213900a0e75438c8ca38febc
- Artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47020334921/artifacts/15678519720
- SHA-256: 4506ee952876eeedff04e44cabc616397dd27133545fcba5e1eba845d6500b9b
- Retry necessário por HTTP 429 temporário do Maven Central; segunda execução passou. Inclui associação de fila local por música e indicador na biblioteca.
