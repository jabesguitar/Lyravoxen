# Comando oficial de retomada e aceleração — Lyravoxen Android + Lyravoxen Desktop

**Copie integralmente o bloco abaixo para iniciar a próxima conversa.** Ele substitui os comandos antigos e consolida o estado técnico, as regras de qualidade, a pesquisa DeX/Desktop e a estratégia de aceleração em lotes.

---

Continue o projeto **Lyravoxen Android e Lyravoxen Desktop** no repositório https://github.com/jabesguitar/Lyravoxen, branch `feature/android-foundation`.

Atue com o máximo da sua capacidade de engenharia, análise, pesquisa e execução. O prazo é curto: precisamos avançar com velocidade, mas sem sacrificar qualidade, segurança, compatibilidade, testes ou estabilidade. Não fique apenas sugerindo: leia o estado real, pesquise, implemente, compile, teste, corrija, execute a CI completa, registre e prossiga. Trabalhe em lotes verticais de alto valor, evitando tarefas pequenas isoladas quando puder entregar um fluxo completo e testável.

## 1. Regras inegociáveis

1. Antes de alterar código, confirme o HEAD atual da branch e leia os documentos indicados na seção 2.
2. Trabalhe exclusivamente em `feature/android-foundation`. Não alterar `main`, não fazer merge e não misturar o projeto Windows.
3. Não adicionar API paga, telemetria externa, SDK proprietário, serviço pago ou custo sem autorização explícita.
4. Não reduzir testes, remover asserts, ignorar falhas ou declarar sucesso sem evidência da CI.
5. Preserve minSdk 23, aparelhos modestos/antigos e a meta de APK leve. Evite dependências grandes e recursos pesados.
6. Áudio deve continuar com uma única `LocalAudioService` / MediaSession / ExoPlayer. Activities usam MediaController; nunca criar outro player.
7. Não armazenar Activity, View, Context visual, callback Compose ou referência de janela em singleton/process repository.
8. Operações de rede, arquivos e inventário de apps fora da Main Thread; usar lifecycle-aware collection e cancelamento correto.
9. Distinguir claramente: implementado, compilado, unitariamente testado, instrumentado, hardware homologado e apenas proposto.
10. Ideias propostas pelo assistente não são decisões aprovadas até confirmação do usuário; a autorização condicional para o shell desktop vale para implementações pequenas, seguras e sem atrasar o núcleo.
11. Depois de cada lote de código, aguarde a CI integral antes de enviar outro lote. Documentação pode ser atualizada enquanto a CI roda, mas não empilhe mudanças de código que cancelem builds.
12. Use GitHub Actions como fonte de verdade. Registre run ID, número, SHA, contagem de testes, falhas/ignorados, APK e SHA-256 dos artefatos.
13. Use ferramentas GitHub para ler e gravar o repositório. Não diga que atualizou arquivo sem commit confirmado.
14. Ao fim de cada etapa importante, atualize os arquivos de continuidade, roadmap, build index, plano de testes e relatório de pesquisa.
15. Mostre percentuais e gráficos de progresso. Não invente métricas. Último percentual global reconciliado: 42%; a meta urgente é superar 65% com critérios reais, mas só depois de recalcular os itens ponderados.
16. Use o máximo útil da conversa. Antes do limite, gere checkpoint cronológico, estado compacto, próximos passos e este comando atualizado.

## 2. Documentos que devem ser lidos no início

- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`
- `docs/ANDROID_ACCELERATED_DELIVERY.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
- `docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md`
- `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`

O relatório Desktop Product Vision contém a matriz de capacidade, a decisão arquitetural, as fontes oficiais, os repositórios open source, licenças, desenho premium, limites de hardware e plano de lotes. Ele é a referência atual para o projeto DeX/Desktop.

## 3. Estado técnico confirmado

### Últimas builds aprovadas
- #316: 71 unitários + 24 instrumentados = 95/95.
- #317: 74 unitários + 24 instrumentados = 98/98.
- #318: 78 unitários + 24 instrumentados = 102/102.
- #319: 79 unitários + 25 instrumentados = 104/104.
- Última build verde antes do lote de app drawer: #319, run `47260568004`, SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`.
- APK #319 extraído SHA-256: `dedd4d277b73ce33885ba86f210554f52e1073e0dfcd3e4ecc1bc518cb35ee91`.
- Artefatos #319 expiram em 18/12/2026.

### Último lote enviado
- #320 / run `47262193465` / SHA `1883ffbcceabaabbefa7858c6fbefbcf29eeeb3e`: falhou na compilação por política de launch duplicada; corrigido em #321.
- Commit de código #321: `944998786c89668adc3f099ef5b26072743ebf4c`.
- Run #321: `47262593493`, compile Kotlin/Compose e setup de emulador SUCCESS; instrumentação de display secundário IN_PROGRESS; APK ainda pendente.
- Alterações #320:
  - `InstalledAppCatalog` consulta apps com ACTION_MAIN/CATEGORY_LAUNCHER.
  - `DesktopWorkspace` ganhou busca/grade de aplicativos e botão Todos os apps.
  - `ExternalDisplayAppLauncher` tenta abrir Activity de outro app no display externo com `ActivityOptions.setLaunchDisplayId`.
  - Policy de lançamento exige API 26+, `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e, em API 29+, aprovação de `isActivityStartAllowedOnDisplay`.
  - Quatro testes unitários cobrem API 25, ausência de feature, API 26–28 e bloqueio/aprovação API 29+.
  - Manifest recebeu alterações de código #320, mas verificar se o elemento `<queries>` para MAIN/LAUNCHER foi efetivamente incluído. Se ausente, corrigir depois de #320 verde, sem pedir `QUERY_ALL_PACKAGES`.
- O lote #320 é uma primeira fundação de app drawer/launch; não equivale a um desktop OS completo e não garante janelas livres em hardware sem suporte nativo.

## 4. Prioridade imediata — prazo até amanhã

1. Consultar build #321 (run 47262593493) e corrigir erros exatos, se houver.
2. Confirmar compilação, unit tests e instrumentação do app drawer e do display secundário.
3. Completar teste instrumentado do catálogo de apps e do fluxo de launch em display secundário, com fallback quando o sistema bloquear.
4. Não permitir que uma Activity removida/desinstalada entre o scan e o clique cause crash.
5. Validar lifecycle: abrir app de terceiros, voltar ao desktop, preservar estado e áudio em reprodução.
6. Adicionar mensagens explícitas quando o aparelho não oferece Activity em display secundário; não fingir suporte a janelas.
7. Fazer o acabamento premium do shell: dock, Início, busca, favoritos, relógio/estado, foco de teclado/mouse, responsividade e modo econômico.
8. Executar CI completa depois de cada lote e registrar evidências.
9. Atualizar progresso por checklist ponderado. Não declarar 65% até que as tarefas reais sejam concluídas.
10. Separar testes de emulador de homologação física. A versão candidata não está homologada até testar aparelhos/monitores reais.

## 5. Direção técnica do projeto Lyravoxen Desktop / DeX

**Não criar WindowManager paralelo nem janelas falsas para aplicativos de terceiros.** Android WindowManager deve controlar tasks, janelas reais, foco, input, minimize/maximize e lifecycle. Nosso projeto implementa o shell, launcher, dock, workspaces e integração. Priorizar API pública e recursos nativos.

### Backends por capacidade
- Android 16 QPR3+ em aparelho/OEM compatível: usar o desktop windowing nativo do sistema; sistema gerencia as janelas e taskbar.
- API 26+ com `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e display público permitido: tentar launch no display com `ActivityOptions.setLaunchDisplayId`; não prometer freeform se o sistema não oferecer.
- API 23–25 ou sem feature: `Presentation` fallback para o conteúdo Lyravoxen; apps de terceiros podem ficar restritos à tela principal.
- Sem saída de vídeo: avaliar receiver Wi-Fi opcional; DisplayLink permanece proprietário/fechado, ARM64-only e fora do baseline até autorização/licença/custo/compatibilidade.

### UI premium
- Azul-marinho/grafite e ciano discreto, com superfícies elegantes e cantos suaves.
- Dock inferior com apps favoritos, botão Início, busca, relógio e status.
- Menu de aplicativos com busca instantânea, grade de ícones, favoritos e recentes.
- Molduras/controles de janelas fornecidos pelo Android WindowManager.
- Layout responsivo para 16:9, 16:10, 4:3 e resoluções pequenas.
- Perfil econômico: sem blur pesado, parallax ou animações contínuas; movimento curto, reduzível e acessível.
- Mouse, teclado, toque, atalhos e alvos de toque generosos.
- Workspaces e restauração de sessão como evolução, sem bloquear o APK básico.

### Repositórios open source já pesquisados
- Taskbar: https://github.com/farmerbb/Taskbar — Apache-2.0, minSdk 21, melhor referência para launcher/dock/app drawer. `libtaskbar` é declarado abaixo de 0,5 MB, mas adiciona SYSTEM_ALERT_WINDOW/PACKAGE_USAGE_STATS e depende de launcher padrão e Developer Options. Auditar antes de integrar.
- XDesk: https://github.com/n2ray/xdesk — GPL-3.0, Android 11+, Wireless Debugging/Shizuku e receiver Wi-Fi; referência de UX, não importar código sem decisão de licença.
- Dextop: https://github.com/NarYuki/Dextop — GPL-3.0, Android 14+, runtime privilegiado e compatibilidade OEM desigual; não é baseline universal.
- MagicDesk: https://github.com/mekhontsev/magicdesk — GPL-3.0, ARM64 Android 14+, Managed Desktop Android 15+, Shizuku/root para algumas funções; apenas referência.
- DroidOS: https://github.com/Katsuyamaki/DroidOS — referência de dock/tiling/trackpad; LICENSE não encontrado na raiz consultada, não reutilizar código sem confirmar licença.
- AOSP Desktop Windowing: https://source.android.com/docs/core/display/desktop-windowing
- Android 16 QPR3 Connected Displays: https://android-developers.googleblog.com/2026/03/android-devices-extend-seamlessly-to.html
- ActivityOptions.setLaunchDisplayId: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- Package visibility: https://developer.android.com/training/package-visibility/declaring

## 6. Limites de hardware que devem ser explicados e testados

- USB-C HDMI só funciona se o aparelho tiver saída de vídeo compatível, como DisplayPort Alt Mode, ou solução USB gráfica compatível. Adaptador passivo não cria vídeo onde o hardware não fornece.
- VGA depende de conversor ativo e de uma saída de vídeo funcional.
- Ethernet é rede, não saída de vídeo.
- Wi-Fi receiver aumenta a possibilidade de conexão, mas adiciona latência, consumo e exige outro dispositivo/receptor.
- Confirmar modelo/SKU/firmware dos Moto G7 Play, Moto G9 Play, Moto G32, Redmi Note 13 e Samsung 2018. Não inferir suporte pelo nome comercial.
- Nunca dizer que o app funcionará em todos os celulares ou adaptadores.

## 7. Desempenho, qualidade e testes

- Preservar DevicePowerRepository process-scoped, leases ref-counted e AndroidPowerMonitor com start transacional/rollback.
- Aplicar `reduceVisualEffects` e `deferNonEssentialWork` somente a tarefas não essenciais; nunca atrasar áudio, comandos ao vivo, sincronização crítica ou ACK de segurança.
- DesktopRepository/DesktopUiState centralizados, reducer único, updates por domínio e proteção contra snapshot obsoleto seguem como prioridade P0.
- Testar MainActivity STOPPED com ExternalDesktopActivity ativa e áudio em background.
- Adicionar testes de lifecycle, concorrência, cancelamento, app removido, display removido, permission denied e retry.
- Depois de jornadas estáveis: Macrobenchmark, Baseline Profile, Perfetto, JankStats/FrameMetrics e testes em hardware físico.

### Comandos de diagnóstico (ajustar package/task real antes de executar)
```bash
adb shell getprop ro.build.version.sdk
adb shell getprop ro.product.cpu.abi
adb shell pm list features | grep -E 'activities_on_secondary_displays|freeform|usb.host'
adb shell dumpsys display
adb shell dumpsys activity activities
adb shell dumpsys window
adb shell dumpsys gfxinfo com.lyravoxen.android framestats
```

### Gradle / testes
Antes de executar, confirme os nomes de módulos e tasks no workflow atual. Usar as tasks equivalentes a:
```bash
./gradlew testDebugUnitTest
./gradlew connectedDebugAndroidTest
./gradlew assembleDebug
```
Nunca executar testes apenas para “fazer passar” removendo cenários ou assertions.

## 8. Continuidade e entregáveis GitHub obrigatórios

Ao final de cada lote, atualizar:
- `RETOMADA_ATUAL.md` — estado compacto, commits, build, próxima ação.
- `MEMORIA_CONTINUA.md` — cronologia de decisões, testes, erros e soluções.
- `docs/ANDROID_BUILD_INDEX.md` — run, SHA, testes e artefatos.
- `docs/ANDROID_COMPLETION_ROADMAP.md` — concluído/pendente e pesos.
- `docs/ANDROID_FEATURE_PARITY.md` — paridade real por domínio.
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md` — cenários e resultados.
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md` — decisões e pesquisa Desktop.
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md` — comando seguinte atualizado.
- Checkpoint datado quando fechar uma etapa ou aproximar o limite da conversa.

Incluir em cada checkpoint:
- Branch/HEAD código/HEAD docs.
- Commit e SHA do lote.
- Build number/run/status e contagens.
- Artifact IDs, SHA-256, tamanhos e expiração.
- Percentual global e por fase com fórmula/evidência.
- O que está aprovado, o que está em andamento, o que falhou e como foi corrigido.
- Pendências priorizadas e próxima ação exata.
- Repositórios/fontes avaliados e decisões de licença.

## 9. Progresso

Último percentual global reconciliado é 42%, anterior ao lote #320. Não reutilizar percentuais antigos de documentos se houver divergência. Recalcular os pesos com o roadmap atual e marcar como concluído apenas o que tiver evidência. Mostrar um gráfico de progresso global e por fase. Meta urgente: chegar a 65% real até amanhã se o escopo e a evidência permitirem; nunca inflar números para cumprir prazo.

**Comece imediatamente consultando o resultado real da build #321 (run 47262593493), confirme o HEAD e corrija/complete o app drawer e o lançamento de apps em display externo. Não reinicie trabalho já concluído e não encerre apenas com recomendações.**


## Correção após falha #320

- #320 run 47262193465 falhou em compile devido a ExternalDisplayLaunchPolicy duplicada e chamada canLaunch inexistente.
- Correção enviada #321: commit `944998786c89668adc3f099ef5b26072743ebf4c`, run `47262593493`, compile verde e instrumentação em andamento.
- Launcher reutiliza ExternalDisplayLaunchPolicy.resolve; manifest queries MAIN/LAUNCHER sem QUERY_ALL_PACKAGES; catálogo carrega sob demanda; app drawer oculto em Presentation.
- Consultar #321 antes de continuar.


## Correção após #320 — 04/12/2026

#320 run 47262193465 falhou na compilação devido a ExternalDisplayLaunchPolicy duplicada e chamada canLaunch incompatível. #321 commit 944998786c89668adc3f099ef5b26072743ebf4c unificou com resolve(), adicionou manifest queries MAIN/LAUNCHER, adiou catálogo até abrir drawer e ocultou app drawer na Presentation fallback. Run #321 47262593493: compile/KVM setup passaram; instrumentação em andamento; APK pendente.


## Hardware — evidências adicionais
A pesquisa de 04/12 indica Redmi Note 13 (variante 4G consultada) sem saída de vídeo cabeada; Moto G9 Play USB-C 2.0 e sem A/V out; Moto G7 Play sem A/V out; Moto G32 permanece não confirmado; Samsung 2018 só terá DeX se for modelo compatível como S8/S9/Note8/Note9. Ver fontes e ressalvas em docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md. Não prometer HDMI universal.


## CI #321 — status parcial
Compile Kotlin/Compose e setup do emulador passaram; testes instrumentados de display secundário estão em andamento; APK ainda não gerado. Aguardar status final.

- `docs/LYRAVOXEN_CHECKPOINT_2026-12-04_DESKTOP_APP_DRAWER.md` — checkpoint consolidado do lote Desktop/app drawer e CI #321.
