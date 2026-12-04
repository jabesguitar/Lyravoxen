# ATUALIZAÇÃO — 04/12/2026 — PREVIEW E PERFIL ÚNICO

- Build #321 fechou 103/103 testes e validou app drawer baseline.
- Perfil LITE/BALANCED/PREMIUM foi adicionado como esqueleto ao mesmo APK (CI #325 pendente). Ainda não está ligado aos componentes visuais; a policy precisa ser revisada com RAM física, além de low-RAM/memoryClass.
- Não serão fornecidos APKs separados Lite/Pro. O dispositivo escolhe comportamento automaticamente no runtime.
- UI e layout devem adaptar a largura/altura/densidade/orientação/API/hardware. Capacidade de vídeo USB-C/DP Alt Mode, feature de Activities secundárias e suporte de janelas são eixos separados de RAM/performance.
- Android WindowManager/OEM permanece dono de tasks/janelas reais. Não simular janelas de terceiros, usar hidden APIs, nem exigir root/Shizuku/ADB no modo universal.
- Prévia no navegador: Appetize com upload manual do artifact; guia em `docs/ANDROID_PREVIEW_GUIDE.md`. Ainda não existe sessão automática publicada.
- Device Streaming via Android Studio/Firebase é opção avançada para dispositivos remotos, sujeita a cotas/limites.
- Próximos: dock/Start/favoritos/clock/status/busca/acessibilidade; DesktopRepository/DesktopUiState; migração dos domínios.
- Preservar minSdk23 e uma única LocalAudioService/MediaSession/ExoPlayer.

---

# Lyravoxen Desktop — visão de produto e decisão arquitetural
Data: 04/12/2026
Branch de trabalho: `feature/android-foundation`
Status: decisão técnica proposta; app drawer básico enviado no lote #320, aguardando CI.

## 1. Objetivo do produto

Construir um ambiente desktop Android premium para monitor/TV/projetor, independente de Windows e sem depender de Holyrics/Rollerix. A experiência deve permitir:

- Desktop visual elegante, suave e responsivo, com papel de parede, dock/barra de tarefas, menu de aplicativos, busca, favoritos, relógio/estado e alternância de áreas de trabalho.
- Executar Lyravoxen e outros aplicativos Android instalados no aparelho.
- Minimizar, maximizar, restaurar, redimensionar e alternar aplicativos quando o Android/OEM fornecer gerenciamento nativo de janelas.
- Manter a tela do telefone utilizável de forma independente.
- Operar com baixo consumo, sem animações caras, serviços pagos, root obrigatório ou dependência de computador.
- Degradar de forma explícita e honesta em aparelhos sem saída de vídeo ou sem suporte a múltiplas Activities em display secundário.

## 2. Decisão arquitetural principal

**Não construir um WindowManager paralelo e não simular janelas de outros apps com overlays.** Android WindowManager deve continuar dono de tasks, foco, input, lifecycle, minimizar/maximizar e superfícies de outras aplicações. O projeto implementa o shell visual, o launcher e a experiência de workspace; o sistema operacional administra as janelas reais.

Camadas:

1. **Desktop Shell (Compose/Material 3):** desktop home, app drawer, busca, dock, favoritos, relógio, status, workspaces e configurações.
2. **Display Host:** `ExternalDesktopActivity` API 26+ e `Presentation` fallback para API 23–25/recusas OEM.
3. **Windowing Backend:** preferir o desktop nativo do fabricante/AOSP; usar `ActivityOptions.setLaunchDisplayId()` somente quando o recurso público de Activities em displays secundários estiver presente e a política Android permitir.
4. **App Catalog:** `PackageManager` com intent `ACTION_MAIN + CATEGORY_LAUNCHER` e `<queries>` específico. Não solicitar `QUERY_ALL_PACKAGES`.
5. **Capability & Diagnostics:** detectar display, API, feature flags, RAM baixa, ABI e resultado real de launch; registrar fallback sem dados pessoais.
6. **State/Services:** estado process-scoped, áudio único MediaSession/ExoPlayer, monitor térmico compartilhado e trabalho de rede/arquivos fora da Main Thread.

## 3. Matriz de capacidade por versão

| Ambiente | Estratégia | O que podemos prometer |
|---|---|---|
| Android 16 QPR3+ em hardware/OEM compatível | Desktop windowing nativo conectado | O sistema fornece janelas livres, taskbar e alternância; Lyravoxen fornece integração visual e launcher |
| Android 26+ com `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e display público permitido | `ExternalDesktopActivity` + ActivityOptions para iniciar app no display | Abrir Activity de app no monitor quando a política permitir; não garantir freeform se o sistema não o oferecer |
| Android 23–25 ou aparelho sem feature secundária | `Presentation` | Exibir a interface Lyravoxen no monitor; apps de terceiros permanecem sob controle do display principal/launcher do aparelho |
| Sem saída de vídeo USB-C/HDMI | Receptor Wi-Fi opcional ou adaptador USB DisplayLink compatível | Não prometer HDMI nativo; testar receiver/latência/compatibilidade por dispositivo |

Android 16 QPR3 connected displays tornou a experiência desktop disponível em aparelhos Pixel e Samsung compatíveis, mas suporte continua dependente de modelo, firmware e hardware. O AOSP documenta a evolução de desktop windowing por display no Android 17. Isso não transforma todo Android 16/17 em DeX universal.

## 4. Fontes oficiais e APIs

- Android connected displays, anúncio GA Android 16 QPR3 (03/03/2026): https://android-developers.googleblog.com/2026/03/android-devices-extend-seamlessly-to.html
- AOSP Desktop Windowing: https://source.android.com/docs/core/display/desktop-windowing
- AOSP Multi-window / freeform: https://source.android.com/docs/core/display/multi-window
- ActivityOptions.setLaunchDisplayId (API 26): https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- AOSP Activity launch policy / display security: https://source.android.com/docs/core/display/multi_display/activity-launch
- Package visibility Android 11+: https://developer.android.com/training/package-visibility/declaring
- Android connected display user guidance: https://support.google.com/android/answer/16928875

`setLaunchDisplayId` não ignora segurança. O recurso é ignorado em aparelhos sem `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`; display privado/inválido ou não permitido pode resultar em rejeição. API 29+ permite preflight via `ActivityManager.isActivityStartAllowedOnDisplay`.

## 5. Pesquisa de repositórios open source

Pesquisa realizada em 04/12/2026. Os projetos abaixo são referências de arquitetura/UX, não autorização para copiar código.

### 5.1 Taskbar — melhor referência de launcher leve
- Repo: https://github.com/farmerbb/Taskbar
- License: Apache-2.0.
- README descreve Android 10 Desktop Mode, app drawer, start menu, recent apps, favoritos e uso com teclado/mouse.
- Build declara minSdk 21; próximo da nossa faixa de compatibilidade.
- `libtaskbar` README declara pacote abaixo de 0,5 MB, mas também adiciona permissões `SYSTEM_ALERT_WINDOW` e `PACKAGE_USAGE_STATS`, requer launcher padrão e configurações Developer Options de freeform/force desktop.
- Decisão: estudar padrões de app catalog, dock, taskbar e configuração; não integrar libtaskbar sem auditoria de permissões, comportamento em Compose, conflitos de dependências e testes nos aparelhos alvo.
- Referências: https://github.com/farmerbb/libtaskbar

### 5.2 XDesk — melhor referência de experiência multi-display
- Repo: https://github.com/n2ray/xdesk
- License: GPL-3.0.
- Android 11+ para app principal; receiver indicado para Android 5+.
- Usa wireless debugging/Shizuku e permissões de overlay em alguns fluxos; tem Launchpad, Dock, phone-as-touchpad e receiver Wi-Fi.
- Decisão: usar como referência conceitual para controle remoto/receiver e fluxo de monitor; não importar código GPL-3.0 para o app sem decisão jurídica/licença explícita.

### 5.3 Dextop — referência avançada, não baseline
- Repo: https://github.com/NarYuki/Dextop
- License: GPL-3.0.
- README informa Android 14+; runtime privilegiado integrado; suporte mais completo em Samsung DeX One UI 8+, Pixel incompleto, Xiaomi/HyperOS desabilitado e demais aparelhos experimentais.
- Decisão: estudar diagnóstico de compatibilidade, restauração de configurações e layouts; não adotar runtime privilegiado nem prometer compatibilidade universal.

### 5.4 MagicDesk — referência de workstation multi-backend
- Repo: https://github.com/mekhontsev/magicdesk
- License: GPL-3.0.
- README informa ARM64 Android 14+; Managed Desktop Android 15+ e Shizuku/provedor compatível/root para controle privilegiado.
- Decisão: estudar separação entre Android tasks, displays, workspaces e diagnóstico; não incorporar código GPL-3.0 ou requisitos ARM64/privileged ao baseline minSdk 23.

### 5.5 DroidOS — referência de dock/tiling/input
- Repo: https://github.com/Katsuyamaki/DroidOS
- README descreve launcher flutuante, queue-based tiling, trackpad/keyboard e Shizuku/accessibility.
- Não foi encontrado LICENSE na raiz consultada; não reutilizar código até confirmar licença válida.
- Decisão: apenas inspiração de UX/arquitetura, não dependência.

## 6. Direção visual premium

Identidade alinhada ao Lyravoxen (azul profundo + ciano), sem excesso de neon:

- Fundo: azul-marinho/grafite com gradiente discreto e wallpaper configurável.
- Superfícies: painéis translúcidos simulados com cores sólidas em hardware fraco; blur real opcional apenas em hardware capaz.
- Dock inferior: ícones favoritos, apps abertos quando o sistema expuser informação, botão Início/launcher, busca e relógio/status.
- Menu Iniciar: busca instantânea, grade de apps, favoritos e recentes; categorias simples.
- Janelas: usar controles e molduras do Android WindowManager; não desenhar janela falsa em torno de outra Activity.
- Interação: mouse, teclado, toque e atalhos; hit targets generosos.
- Movimento: animações curtas e discretas, desativáveis por modo econômico; evitar blur, parallax, sombras pesadas e recomposição constante em aparelhos modestos.
- Responsividade: layout por largura/altura real, orientação e density; suporte a 16:9, 16:10, 4:3 e resoluções inferiores.
- Workspaces: salvar favoritos e layout próprio; posicionamento de tasks de terceiros só quando o OS expuser API pública/permitida.

## 7. Restrições de hardware e promessa honesta

- USB-C para HDMI só funciona se o aparelho/porta suportar saída de vídeo (ex.: DisplayPort Alt Mode) ou se houver solução USB gráfica compatível. Cabo/adaptador passivo não cria saída de vídeo ausente.
- VGA normalmente exige conversor ativo a partir de uma saída de vídeo funcional; VGA não é uma capacidade gerada pelo app.
- Ethernet fornece rede, não vídeo.
- DisplayLink é uma rota proprietária que exige adaptador/driver compatível; já foi identificado como ARM64-only/fechado no contexto do projeto e permanece fora do baseline até licença, custo, compatibilidade e impacto de CPU confirmados.
- Wi-Fi receiver pode ampliar compatibilidade, mas exige outro endpoint/receiver e tem latência/consumo maiores que vídeo cabeado.
- A matriz Moto G7 Play, Moto G9 Play, Moto G32, Redmi Note 13 e Samsung 2018 precisa ser preenchida por SKU exato, firmware, ABI, feature flags e teste real de cabo. Não inferir suporte só pelo nome comercial.

## 8. Plano de implementação por lotes

### Lote imediato #320
- Catálogo de aplicativos por intent MAIN/LAUNCHER.
- Busca/grade no DesktopWorkspace.
- Tentativa de launch no display externo somente com API 26+, feature secundária e preflight de segurança API 29+.
- Fallback explícito e mensagens; Android WindowManager continua dono das janelas.
- Manifest `<queries>` limitado ao intent launcher; sem QUERY_ALL_PACKAGES.
- Testes de policy para API 23–25, API 26–28, feature ausente e bloqueio do sistema.
- Aguardar CI #320 completa antes de mais código.

### Lote #321 — acabamento premium e UX
- Dock/Start/clock/status e menu de aplicativos.
- Favoritos persistentes via DataStore já presente no projeto, sem novo backend.
- Ações de teclado/mouse e acessibilidade; foco/teclas de sistema respeitados.
- Layout adaptativo e perfil de desempenho para low-RAM.
- Não desenhar lista de tasks ativas se não houver API pública confiável.

### Lote #322 — backend/capability e testes
- Diagnóstico de display/feature/ABI/RAM/API e relatório local.
- Testes de reconexão, Activity launch denied, app removido entre scan e launch, lifecycle STOPPED/RESUMED e áudio em segundo plano.
- Testes físicos com cabo/monitor e matriz de OEM; registrar evidência por modelo.
- Avaliar modo receiver Wi-Fi separadamente; não bloquear o APK principal.

### Depois do prazo imediato
- Workspaces persistentes, restauração de sessão e layout multi-janela nativo.
- Baseline Profile/Macrobenchmark em jornadas estáveis, Perfetto e FrameMetrics/JankStats.
- Integração opcional com Taskbar/libtaskbar somente após auditoria e aprovação.
- Integração privilegiada (Shizuku/root) apenas como modo avançado opcional, nunca requisito da versão universal.

## 9. Critérios de aceite

- Não solicitar `QUERY_ALL_PACKAGES`, root, Shizuku ou ADB para o modo normal.
- Catálogo mostra apenas apps com launcher activity, ordenados, pesquisáveis e sem crash se app for removido.
- Tentativa de launch verifica feature e política do display; não promete freeform em aparelhos que não o oferecem.
- API 23–25 mantém Presentation e não tenta chamar API 26 sem guard.
- Áudio segue em uma única LocalAudioService/MediaSession/ExoPlayer mesmo ao alternar apps.
- UI do desktop não prende Activity em singleton/repository.
- CI unitária + instrumentada completa verde; hardware físico ainda é gate separado.
- Nenhum aumento de percentual global sem critérios ponderados do roadmap atualizados e evidência.

## 10. Estado em 04/12/2026

- Última build verde antes do lote do launcher: #319 / run 47260568004 / SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`, 79 unitários + 25 instrumentados = 104/104.
- Lote #320 submetido em SHA `1883ffbcceabaabbefa7858c6fbefbcf29eeeb3e`, run `47262193465`, aguardando CI no momento do registro.
- Código #320 contém InstalledAppCatalog, grid/busca de apps no DesktopWorkspace, ExternalDisplayAppLauncher e testes de policy. Verificar manifest query e acabamento após CI.
- Progresso global oficial ainda 42% (último percentual reconciliado antes destes lotes); não declarar 65% sem recalcular roadmap e validar fluxos completos.


## Atualização do lote de app drawer

#320 (run 47262193465) falhou na compilação por conflito com a política ExternalDisplayLaunchPolicy já existente. Correção #321 (run 47262593493) usa o resolver existente, corrige package visibility com <queries> MAIN/LAUNCHER e adia o scan de apps/ícones até abrir o drawer. O drawer só aparece na Activity externa API26+, não na Presentation fallback. Não declarar feature validada até #321 verde.


## 11. Metadados de repositórios verificados em 04/12/2026

Consulta GitHub API:
- Taskbar: Apache-2.0, 1.323 stars, 198 forks, atualizado 03/12/2026, não arquivado.
- XDesk: GPL-3.0, 25 stars, 2 forks, atualizado 03/12/2026, não arquivado.
- Dextop: GPL-3.0, 1.272 stars, 84 forks, atualizado 03/12/2026, não arquivado.
- MagicDesk: GPL-3.0, 264 stars, 19 forks, atualizado 03/12/2026, não arquivado.
- DroidOS: licença `NOASSERTION`, 437 stars, 14 forks, atualizado 02/12/2026, não arquivado.

Stars e atividade são apenas sinais de comunidade/manutenção, não certificação de qualidade, segurança, compatibilidade ou adequação. A licença foi confirmada por metadados GitHub e/ou arquivo LICENSE; DroidOS continua sem licença verificável e não deve fornecer código para reutilização.


## 12. Primeira verificação de aparelhos citados pelo usuário

Consulta de fontes oficiais/tecnológicas em 04/12/2026; confirmar variante/SKU antes de fechar homologação:

| Aparelho | Evidência encontrada | Conclusão para HDMI/desktop cabeado |
|---|---|---|
| Redmi Note 13 (4G global/Brasil) | FAQ oficial Xiaomi diz explicitamente que Type-C não suporta wired video output | Não contar com USB-C→HDMI passivo; considerar receiver sem fio. Variantes 5G devem ser verificadas separadamente |
| Moto G9 Play | Especificação Motorola confirma Type-C USB 2.0; banco técnico independente lista A/V out = No | Não contar com DP Alt Mode/HDMI nativo |
| Moto G7 Play | Banco técnico independente lista A/V out = No | Não contar com HDMI/MHL nativo |
| Moto G32 | Motorola descreve USB-C para carga, transferência e tethering; não encontrei confirmação oficial de DP Alt Mode | Tratar como não confirmado; testar no aparelho e não prometer HDMI |
| Samsung 2018 não identificado | Samsung confirma DeX por HDMI para Galaxy S8/S9 e Note8/Note9, entre outros modelos específicos | Só terá DeX cabeado se for um dos modelos compatíveis; modelo exato é indispensável |

Fontes: Xiaomi Redmi Note 13 FAQ (wired video output: No) https://www.mi.com/uk/support/faq/details/KA-91513/ ; Motorola Moto G9 Play specs https://en-emea.support.motorola.com/app/answers/detail/a_id/153419/~/moto-g9-play---specifications ; Moto G32 hardware https://en-apac.support.motorola.com/app/answers/detail/a_id/166838/~/about-your-hardware---moto-g32 ; Samsung DeX compatibility https://www.samsung.com/us/support/answer/ANS10001972/ ; referência técnica Moto G7 Play https://phonedb.net/index.php?c=motorola_moto_g7_play_dual_sim_lte-a_latam_32gb_xt1952-2__motorola_channel&id=14826&m=Device .

**Implicação de produto:** não devemos basear o desktop universal em HDMI USB-C. Para os modelos sem saída cabeada, a estratégia é: (1) manter Lyravoxen funcional no telefone; (2) oferecer receiver sem fio para a apresentação Lyravoxen quando possível; (3) explicar que abrir todos os apps Android em janelas no monitor depende de suporte do OS/OEM e não é possível ser habilitado por um APK comum em hardware sem capacidade de vídeo.


## User feedback refinement — 04/12/2026
The user clarified the desired quality: a modern, elegant, sophisticated, smooth, minimalist, beautiful desktop workspace that feels like a real computer and is easy and pleasant to use. The Appetize preview looked basic and like the Windows version's control panel; the real desktop area was missing. This is now a binding product requirement. Avoid artificial visual language, excessive buttons/cards, neon/glow and decorative clutter. The assistant's proposed restrained midnight/graphite palette with a single cool accent is a proposal, not a final user-approved brand system. Full acceptance criteria and implementation constraints are in docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md.

## 04/12/2026 — user requirement: DeX-inspired adaptive desktop
The user wants plug-and-open behavior: with Lyravoxen visible, connect a compatible adapter/monitor, detect the external logical display and open the desktop automatically. The app should classify the phone as modest/intermediate/powerful and adapt its performance budget to avoid unnecessary heat and resource use. Product decision: preserve one premium visual identity across all tiers; adapt layout from the actual window/display size and independently adapt effects/cache/preload/concurrency using LITE/BALANCED/PREMIUM. A modest phone must still use a full, readable external workspace. Do not reduce fonts/resolution to save pixels. Current DisplayManager listener already provides the first automatic-detection path; profile classification requires improvement because largeMemoryClass is not physical RAM. Details: docs/ANDROID_DESKTOP_VISUAL_DESIGN_SPEC.md.


## Checkpoint de implementação — 04/12/2026
A CI #327 foi fechada com SUCCESS, 106/106 testes (81 unitários, 25 instrumentados) e APK real extraído SHA-256 `6a444653eb17872cb19d295c34da9032575e367e3abb2742e305c6f333130c1f`. Instrumentação foi em emulador API35 com display secundário, sem homologação física.
A policy adaptativa foi extraída para classificação pura e orçamento separado da geometria do display. O adaptador lê RAM do kernel via MemoryInfo e aplica low-memory/thermal signals apenas à carga visual opcional. Faixas de RAM permanecem provisórias, pendentes de calibração em hardware. CI #331 (SHA `3f0f301320e5e767fc3f866090716ee6ac75f000`) aguardava compilação; não considerar lote A completo até resultado.


## Diretriz permanente de produtividade de desenvolvimento
O usuário determinou execução em lotes substanciais e completos para reduzir o tempo total: agrupar arquitetura, funcionalidades relacionadas, testes, validação e documentação; um commit por lote; CI obrigatória; evitar trabalho fragmentado e microaprovações. Não reduzir qualidade, não misturar escopos e preservar todos os comandos anteriores nas retomadas.

## Estado de CI — 04/12/2026
#331 falhou por token corrompido em teste, não na compilação de produção. Teste foi refeito com 13 casos no commit f86c1de; #332 em andamento na última consulta. Ainda sem APK deste lote.


## CHECKPOINT CONTÍNUO — 04/12/2026 — CI #337 E PRÉ-CARREGAMENTO NÃO BLOQUEANTE

- Branch obrigatória: `feature/android-foundation`; sem alteração de `main`, sem merge e sem escopo Windows/Desktop PC. minSdk 23 e APK Android único.
- CI #337 / run `47277611001` / código `9bc6691ff2d530da10607d64a972dd9921a6ab42`: **SUCCESS**. Kotlin/Compose compile, instrumentação em display secundário, geração/upload do APK e upload de relatórios concluídos.
- Relatórios JUnit analisados do artifact: **101 testes unitários + 25 instrumentados = 126/126**, zero falhas, erros ou ignorados. A instrumentação ocorreu em emulador; não é homologação física.
- APK extraído: `17.469.628` bytes; SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Artifact ZIP APK ID `15813933129`, ZIP SHA-256 `8fcefb696ab35fa5fcf1358bbf619f4cc5c8f575391e467298d3b5102c8a0f5f`.
- Reports artifact ID `15813943198`, ZIP 111.183 bytes, SHA-256 `097df66f2b292137a876b86b32c688fd8c69d4f22fdb4a686b9f09534c49a149`. Artifacts expiram em 18/12/2026 UTC.
- Próximo commit funcional `6d6d61f0ea8e618a3c12d5ea36cf9ad70151253d`: catálogo de aplicativos é publicado na UI antes de iniciar preload de ícones PREMIUM em job independente; preload é cancelado em trim-memory, onStop e onDestroy. Não altera áudio, MediaSession, fila, letras, projeção ou ACKs.
- A CI correspondente ao commit `6d6d61f` ainda não foi encontrada nas consultas de runs/status; portanto **não declarar este commit validado** nem iniciar lote dependente até confirmar a CI.
- Revisão adicional pendente: corrigir o cache LruCache para que trim reduza o limite real (resize, não apenas trimToSize), validar recuperação/restauração do budget e integrar a atualização de perfil com o snapshot térmico/memória sem polling. O código atual de Activity mantém o tier/profile lazy da sessão; runtime tier/budget completo ainda não está fechado.
- Pesquisa oficial confirma que `ComponentCallbacks2.onTrimMemory` deve liberar alocações reconstruíveis e UI_HIDDEN é oportunidade para liberar bitmaps/UI; níveis são ordenados, valores intermediários podem surgir e COMPLETE/MODERATE/RUNNING_* foram depreciados no API 35 e não são notificados desde API 34. Ajustar a policy para comparações por faixas/ordem sem depender de igualdade exata. Fonte: https://developer.android.com/reference/android/content/ComponentCallbacks2.html
- Pesquisa oficial confirma `ActivityOptions.setLaunchDisplayId` desde API 26, mas exige display permitido/FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e tratamento de exceções; não prova suporte físico a DP Alt Mode. Fonte: https://developer.android.com/reference/android/app/ActivityOptions
- Progresso global de referência permanece **42% concluído / 58% restante**; não recalcular sem roadmap objetivo e critérios de aceite completos. Nenhuma homologação física declarada.


## LOTE VALIDÁVEL — PERFIL RUNTIME, CACHE E RECUPERAÇÃO — COMMIT 1a3c00f

- Commit funcional único: `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`; branch `feature/android-foundation`. Este é o commit substituto revisado do mesmo lote; não usar o SHA anterior `628e86e`.
- Escopo: 8 arquivos Android de produção/teste. A lista de aplicativos é publicada sem esperar por ícones; perfil é reavaliado quando mudam sinais process-scoped de memória/temperatura; preload e ícones visíveis são cancelados/desabilitados fora do ciclo STARTED ou sob pressão. LITE/BALANCED continuam carregando ícones visíveis sob demanda, sem preload; o limite de concorrência permanece do tier.
- Cache: capacidade-base LITE/BALANCED/PREMIUM separada do limite transitório, LruCache.resize aplica o teto real, trim libera entradas reconstruíveis, retorno ao foreground/recuperação restaura capacidade. Pressão interrompe trabalho visual opcional.
- Memória: níveis intermediários são classificados por faixas ordenadas; UI_HIDDEN libera cache sem classificar pressão global; sinais críticos liberam caches; recuperação é observada no callback do monitor de energia existente, sem criar segundo loop de polling.
- Térmica: DesktopPerformanceProfile recebe separadamente thermalGuardActive com histerese do DevicePowerRepository; não confundir thermal guard com memoryPressure. O tier de hardware permanece estável e só o orçamento não essencial muda.
- Testes adicionados: faixas intermediárias de trim, liberação de cache em níveis críticos e thermal guard filtrado que reduz orçamento opcional sem alterar tier nem forjar pressão de memória. Nenhum teste foi removido.
- Pesquisa de display: ActivityOptions.setLaunchDisplayId (API 26+) depende de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS; ActivityManager.isActivityStartAllowedOnDisplay (API 29+) deve ser verificado e SecurityException tratado. Isso não comprova DP Alt Mode nem saída de vídeo via USB-C. Referências: https://developer.android.com/reference/android/app/ActivityOptions ; https://developer.android.com/reference/android/app/ActivityManager .
- Projetos open source estudados: https://github.com/jqssun/android-display-extend (DisplayManager; Shizuku para funções privilegiadas), https://github.com/mekhontsev/magicdesk (APK Android 14+, Desktop gerenciado Android 15+, fora do contrato minSdk 23), https://github.com/n2ray/xdesk (UX multi-display/telefone como dispositivo de entrada). São referências arquiteturais; nenhuma dependência foi incorporada.
- CI do commit `1a3c00f`: **PENDENTE**. Consultas de workflow runs e status não retornaram execução. O workflow `.github/workflows/android-build.yml` contém `workflow_dispatch`; iniciar em Actions → Android APK build → Run workflow → branch `feature/android-foundation`. A integração GitHub desta sessão lê runs/logs e altera arquivos/commits, mas não oferece ação de dispatch. Não declarar verde até compile, unit tests, instrumented tests, APK, relatórios, tamanho e SHA-256.
- CI #337 / run `47277611001` permanece a última base validada: 126/126 testes, APK extraído 17.469.628 bytes, SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Não atribuir esses resultados ao commit novo.
- Progresso global continua em 42% até validar este lote e recalcular por pesos/aceite do roadmap. Não declarar homologação física; emulador não substitui Moto G32/G9/G7, Xiaomi Note 13 e adaptadores reais.


## CI #343 — GATE PARCIAL ATUALIZADO

- Run `47354747949` / workflow Android APK build #343 / SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5` / branch `feature/android-foundation`.
- Checkout, JDK 17, Android SDK, setup Gradle, `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`: **SUCCESS**. A etapa de compilação/testes unitários concluiu em 2m23s.
- KVM/TCG setup: SUCCESS. Instrumentação em display secundário: **IN_PROGRESS** na última consulta. APK generation/upload e reports upload ainda pendentes. Artifacts e hashes ainda não existem para este run.
- Não atribuir os resultados do CI #337 ao SHA #343. Não marcar lote concluído nem aumentar o progresso global antes de instrumentação, APK, reports, size e SHA-256.
- Próximo passo: acompanhar run `https://github.com/jabesguitar/Lyravoxen/actions/runs/47354747949`; se falhar, obter logs e corrigir sem remover testes. Se verde, acrescentar teste instrumentado direto de DesktopAppIconCache/trim/recovery e avançar para a capability matrix do display externo usando APIs públicas, sem duplicar ExternalDisplayLaunchPolicy.
- Progresso global continua em **42% / 58%** conforme metodologia ponderada P0 40%, P1 35%, P2 15%, P3 10%; último quadro P0 57%, P1 45%, P2 23%, P3 0%. Recalcular somente após gate e revisão dos critérios.
- Nenhuma homologação física. Emulador de display secundário não confirma DP Alt Mode, HDMI/VGA, adaptadores ou compatibilidade por SKU.


## CI #343 — SUCCESS / APK E RELATÓRIOS VERIFICADOS

- Run `47354747949` SUCCESS no SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`, branch `feature/android-foundation`.
- Relatórios XML extraídos e somados: **103 testes unitários +25 instrumentados =128/128**, zero failures, errors ou skipped; 19 arquivos XML analisados.
- APK extraído: `17.469.629` bytes; SHA-256 `de0b0314c2e8741f12cf37f6824c6af3fe0deaffd7d0d62b27943b4930894d18`.
- Artifact ZIP APK `15851662241`: 16.768.018 bytes; SHA-256 `061f7c030cf4fe356833261f165542e3b9ca0427fd3b18ad445e4700b4a47d1e`.
- Artifact ZIP reports `15851327348`: 111.970 bytes; SHA-256 `9b62088d4d85ac52a673383a395529d9d77b6b80fea37c76f9c4206b4dfdc678`.
- Artifacts expiram em `2026-12-18T14:39Z`. Os hashes foram calculados nos ZIPs e no APK extraído, separadamente.
- Lote de perfil runtime/cache/lifecycle/histerese térmica está validado por CI #343. Ainda falta teste instrumentado direto do LruCache real e fluxo de trim/recovery; não declarar toda a memória guardian concluída.
- Próximo lote dependente liberado: teste instrumentado do DesktopAppIconCache/trim/recovery + capability snapshot de display externo, usando as políticas já existentes e sem duplicar controlador. Manter minSdk23 e não inferir suporte físico de USB-C.
- Progresso global de referência ainda precisa ser recalculado pelo roadmap ponderado; não usar commits/docs como pontos. Nenhuma homologação física foi feita.


## LOTE D — CACHE INSTRUMENTADO E CAPABILITIES DE DISPLAY — COMMIT d847356

- Commit funcional: `d847356f0a4bd47118fec0fcf82f5d73415efaa6`; base `81d270e581799bff4d4cee134f3bbc6b034a8ef4`; branch `feature/android-foundation`.
- CI #344: run `47357057877`, https://github.com/jabesguitar/Lyravoxen/actions/runs/47357057877. Último estado observado: checkout/JDK/SDK/emulador/Gradle SUCCESS; compilação Kotlin IN_PROGRESS; instrumentação/APK/artefatos pendentes.
- Cache: zero-entry executa evictAll e reduz o maxSize real ao mínimo permitido pelo LruCache (1, pois a API exige maxSize positivo); probes internal somente para testes; instrumentação usa Activity real do APK para verificar trim moderado, UI_HIDDEN, evicção e recuperação.
- DevicePowerRepository: instrumentação testa publicação de onTrimMemory/onLowMemory no SharedFlow e sinalização memoryPressure.
- Display: ExternalDisplayCapabilitiesReader coleta validade, estado, FLAG_PRESENTATION, FLAG_PRIVATE, Display.Mode e DeviceProductInfo API31+ quando disponível. ExternalDesktopController usa os fatos na seleção; displays privados/inválidos/off/host não devem ser selecionados. Teste usa overlay display e teste unitário cobre elegibilidade.
- Não inferir HDMI, USB-C DP Alt Mode ou qualidade do adaptador por DisplayManager. DeviceProductInfo pode informar DIRECT/TRANSITIVE/BUILT_IN/UNKNOWN, mas pode ser null e descrever dispositivo intermediário. Modos lógicos não provam compatibilidade física de cabos.
- Referências: https://developer.android.com/reference/android/view/Display ; https://developer.android.com/reference/android/hardware/display/DeviceProductInfo ; https://developer.android.com/reference/android/view/InputDevice ; https://developer.android.com/reference/android/hardware/input/InputManager ; https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose ; https://developer.android.com/develop/ui/compose/touch-input/keyboard-input/commands .
- Próxima etapa após CI #344 verde: baixar XMLs/artefatos, conferir failures/errors/skipped, tamanho e SHA-256 do APK; não presumir total de testes igual ao #343.
- Próximo lote: detecção dinâmica de teclado/mouse/trackpad via InputManager.InputDeviceListener (API16+) e InputDevice.supportsSource; isExternal é API29+ e exige fallback desconhecido em API23–28. Integrar foco visível, Tab/setas/Enter, hover, clique direito e scroll; preservar DesktopKeyPolicy e atalhos. Testar periféricos conectados/removidos.
- Roadmap: P0-04 recebeu leitura/capability de display, aguardando CI #344 e testes físicos; P0-05 recebeu instrumentação direta do cache e eventos, aguardando CI #344 e continua parcial até logs de transição/recovery e validação física; P0-06 continua com foco/hover/teclado/mouse pendentes.
- Progresso global permanece **42% /58%** até CI #344 verde e reconciliação objetiva. Não aumentar por commit ou código não validado. Nenhuma homologação física.
- Regra: um commit funcional por lote; documentação separada quando necessário; não alterar main, não fazer merge, Android APK apenas, minSdk23, não remover testes, preservar áudio/MediaSession/letras/projeção/fila/ACKs e área útil.


## OBSERVAÇÃO CI #344 — JOB DE COMPILAÇÃO SEM NOVA ATUALIZAÇÃO

- Run `47357057877` / job `145124288744` / commit funcional `d847356f0a4bd47118fec0fcf82f5d73415efaa6`.
- Última leitura: run `in_progress`; checkout, JDK17, SDK, pacote emulator e Gradle SUCCESS; `1 - Compile Android layout and Kotlin sources` IN_PROGRESS desde `2026-12-04T14:44:36Z`; updated_at não avançou além de `14:44:04Z`. Sem artifacts; logs indisponíveis enquanto job permanece ativo.
- Não interpretar IN_PROGRESS como sucesso ou falha. Integração GitHub conectada não expõe cancelamento nem workflow_dispatch; não foi possível forçar retry pelo agente. Aguardar atualização ou cancelar/reexecutar #344 pelo GitHub Actions UI se continuar sem heartbeat.
- HEAD documental anterior: `3ac990ea057978dff0dd474be6d752572f945987`; commit funcional alvo permanece `d847356f0a4bd47118fec0fcf82f5d73415efaa6`.
- Progresso global permanece 42%; sem aumento enquanto o gate estiver inconclusivo.
