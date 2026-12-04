# Checkpoint atualizado — 04/12/2026 — #321 validada / #325 pendente

## Branch e restrições
- Repository jabesguitar/Lyravoxen; branch feature/android-foundation.
- HEAD de código conhecido: 5beb17368b9f4b8303081eaa2b519331dd750f69.
- Não alterar main, Windows/PC ou merge.

## #321 fechada
- Run 47262593493 / SHA 944998786c89668adc3f099ef5b26072743ebf4c: SUCCESS.
- 78 unit +25 instrumented =103/103; zero failures/errors/skipped.
- APK artifact 15806474323; ZIP 16.721.914 bytes; ZIP SHA fc2cf20a34256bded1732c278eee8cd99a378705fc2ed17d5817c7b20adebeb9.
- APK interno 17.420.476 bytes; SHA256 a9ad4ed3079f8c337531a82542adc01d39d6934a24dc9d9f2b97aba0732056a1.
- Reports artifact 15807887847; ZIP 111.889 bytes; SHA d76fef18af645e471cb8aad8cb125811394122983aa50d0ac282965aaca9bc96.
- Artifacts expiram em 18/12/2026. Emulador API35; nenhum hardware físico validado.

## Lote posterior #321
- c123d40: DesktopPerformanceProfile LITE/BALANCED/PREMIUM.
- 93cadfb: 3 testes.
- 8718a06: revalidação PackageManager antes de launch.
- 5beb173: ajuste de critério Premium.
- #322–324 canceladas; #325/run47265793373 estava in_progress em compile/unit na última consulta.
- O perfil ainda não está integrado à UI; largeMemoryClass deve ser refinado contra RAM física.

## Estado e pendências
- Drawer/catalogue CI aprovado, porém app-third-party launch/return e áudio na troca pendentes.
- DesktopWorkspace externo é resumido; MainPanel não migrado.
- StateFlow/reducer cobre workspace/bloco; updates completos obsoletos ainda podem sobrescrever campos de áudio.
- P0: DesktopRepository/DesktopUiState com ações e patches por domínio; preservar única LocalAudioService/MediaSession/ExoPlayer.
- Dock/Start/favorites/clock/status/accessibility incompletos.
- Otimizar catálogo com ícones lazy e cache limitado.
- Compatibilidade DP Alt Mode/USB-C por modelo/SKU, não presumir em todo aparelho.

## Preview
- Guia docs/ANDROID_PREVIEW_GUIDE.md.
- Appetize upload manual https://appetize.io/upload. Não há sessão automática.
- Web emulator não valida HDMI/DP Alt Mode nem Activity real em display secundário; Firebase Device Streaming é alternativa via Android Studio/cotas.

## Progresso
- Global 42% concluído /58% restante, último valor reconciliado.
- Fases últimas registradas P0 57%, P1 45%, P2 23%, P3 0%, não recalculadas.
- P3 hardware físico 0%; não declarar 65%.

## Próxima ordem
1. Fechar #325, extrair logs/relatórios/APK/hash.
2. Revisar tier com RAM física e policy pura/testável.
3. Integrar perfil à UI e lazy icons.
4. Implementar DesktopRepository/DesktopUiState e evitar snapshot overwrite.
5. Dock/Start/favorites/clock/status/busca/accessibility.
6. Teste real app launch/return e áudio único.
7. Migrar MainPanel/domínios ao desktop externo.
8. CI vertical e atualizar registros.

# Checkpoint — Lyravoxen Android + Desktop — 04/12/2026

## Estado do repositório
- Repository: https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- HEAD documental/código na criação deste checkpoint: `4fdff0bd773a0dd392a143dc680150939f56fc8f`
- Último commit de código enviado: `944998786c89668adc3f099ef5b26072743ebf4c` (#321)
- Não houve alteração em `main`, merge ou projeto Windows.

## Build e validação
- Última build integral verde: #319 / run `47260568004` / SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`.
- #319: 79 unitários + 25 instrumentados = 104/104, 0 falhas, 0 erros, 0 ignorados.
- APK extraído #319 SHA-256: `dedd4d277b73ce33885ba86f210554f52e1073e0dfcd3e4ecc1bc518cb35ee91`.
- #320 / run `47262193465` / SHA `1883ffbcceabaabbefa7858c6fbefbcf29eeeb3e`: falhou em compile por política `ExternalDisplayLaunchPolicy` duplicada e chamada `canLaunch` inexistente. Nenhum APK válido.
- #321 / run `47262593493` / SHA `944998786c89668adc3f099ef5b26072743ebf4c`: compile Kotlin/Compose SUCCESS; KVM/TCG setup SUCCESS; instrumentação em display secundário IN_PROGRESS na última consulta; assembleDebug e uploads ainda pendentes. Não declarar #321 verde antes de conclusão.

## Código enviado em #320/#321
- `InstalledAppCatalog`: consulta apps com ACTION_MAIN/CATEGORY_LAUNCHER; remove o próprio app; labels/ícones; deduplica e ordena.
- `DesktopWorkspace`: botão Todos os apps, busca e grade de ícones.
- `ExternalDisplayAppLauncher`: tenta lançar o app no display usando ActivityOptions.setLaunchDisplayId.
- Reutiliza a policy existente `ExternalDisplayLaunchPolicy.resolve(ExternalDisplayLaunchCapabilities)`; API 26+, feature de Activities em display secundário, preflight de segurança API29+.
- Testes de policy cobrem API25, feature ausente, API26–28, aprovação e bloqueio API29+.
- Manifest contém `<queries>` limitado a MAIN/LAUNCHER; não solicita QUERY_ALL_PACKAGES.
- Catálogo/ícones carregam sob demanda ao abrir drawer; drawer fica oculto na Presentation fallback.
- Abertura de apps, janelas livres, minimizar/maximizar e taskbar dependem de permissões e recursos do Android/OEM; ActivityOptions não cria freeform por si só.

## Pesquisa e decisão Desktop
- Criado `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`.
- Direção: shell desktop premium próprio em Compose/Material 3; Android WindowManager controla as tasks/janelas reais. Não simular janelas, não usar hidden APIs e não exigir root/Shizuku/ADB no modo normal.
- Taskbar (Apache-2.0, minSdk21) é a melhor referência para launcher/dock/app drawer, mas libtaskbar adiciona SYSTEM_ALERT_WINDOW/PACKAGE_USAGE_STATS e exige launcher padrão/Developer Options; não integrada.
- XDesk, Dextop e MagicDesk GPL-3.0; apenas referência sem copiar código. DroidOS sem LICENSE verificável; não reutilizar código.
- Backends: Android 16 QPR3+ em aparelhos/OEM compatíveis usa desktop nativo; API26+ com feature secundária permite tentar abrir apps em display; API23–25 mantém Presentation; aparelhos sem saída de vídeo precisam de alternativa wireless/receiver para a interface Lyravoxen, sem prometer multitarefa de terceiros.
- Hardware: FAQ Xiaomi informa Redmi Note 13 4G consultado sem wired video output; Moto G9 Play e Moto G7 Play sem A/V out listado; Moto G32 ainda não confirmado; Samsung 2018 depende do SKU (S8/S9/Note8/Note9 são compatíveis com DeX). Fontes no relatório Desktop Product Vision.

## Progresso
- Último percentual global reconciliado: 42%, anterior ao lote #320.
- Não incrementar automaticamente por commit ou build verde; recalcular com o roadmap ponderado.
- Fases registradas anteriormente: P0 57%, P1 45%, P2 23%, P3 0% — precisam de reconciliação com o escopo Desktop ampliado.
- Meta urgente do usuário: buscar 65% real até amanhã, sem inflar métricas.

## Próxima ação obrigatória
1. Poll run #321 `47262593493` até status final.
2. Se instrumentação falhar, baixar logs e corrigir causa sem remover testes.
3. Se #321 verde, extrair XMLs e confirmar contagens, falhas, APK e SHA-256.
4. Adicionar teste instrumentado do InstalledAppCatalog e fluxo app launch/return se viável; testar app removido entre scan e launch.
5. Preservar estado do DesktopWorkspace e reprodução única Media3 ao alternar app.
6. Lote seguinte: dock/favoritos/Start menu e capability diagnostics, sem dependências grandes.
7. Depois, consolidar DesktopRepository/DesktopUiState por domínio e resolver snapshots obsoletos.
8. Atualizar comando de retomada, roadmap, paridade, plano de testes e progresso real.

## Documentos atualizados
- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
- `docs/ANDROID_ACCELERATED_DELIVERY.md`
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`
