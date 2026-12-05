# Pesquisa técnica — Lyravoxen Android Desktop Platform
**Data:** 05/12/2026  
**Escopo:** ampliar o Desktop Space para uma plataforma Android desktop, com aplicativos externos, janelas horizontais, múltiplos displays e possibilidade futura de integrar experiências Web e Linux.  
**Status:** pesquisa e arquitetura propostas; não representa funcionalidades já entregues.

## 1. Objetivo de produto

Evoluir o Lyravoxen de um desktop que hospeda as funções do próprio app para um ambiente de trabalho Android capaz de iniciar e organizar o maior número possível de aplicativos instalados. A experiência principal deve ser horizontal, com janelas livres, maximizadas, lado a lado, taskbar, Start, favoritos, recentes, teclado e mouse.

Aplicativos que não suportarem layout desktop devem continuar utilizáveis em uma janela vertical/letterboxed ou escalada, sem distorcer conteúdo nem prometer rotação que o aplicativo/sistema não oferece.

**Exemplos prioritários, sem limitar o catálogo:** YouTube, Chrome/navegador, WhatsApp, mensageria, vídeo, música, documentos, mapas, ferramentas e aplicativos instalados que exponham uma Activity de inicialização.

## 2. Descoberta principal: o sistema Android já oferece desktop windowing

### Android 16 QPR3 — connected displays
A documentação oficial e o anúncio de 03/03/2026 descrevem sessões desktop em monitores externos, com taskbar, apps lado a lado, janelas livres/redimensionáveis e maximização em aparelhos compatíveis. O Android 16 QPR3 finalizou comportamentos de janela, taskbar, teclado/mouse e tratamentos de compatibilidade para dimensionar janelas e evitar reinicializações ao trocar de display.

Referências:
- https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- https://developer.android.com/develop/adaptive-apps/guides/support-desktop-windowing
- https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays

### Android 16 / API 36 — orientação e resizability
Para apps que target API 36 em telas com smallest width >=600dp, o Android ignora restrições de orientação, aspect ratio e resizability para melhorar a experiência em telas grandes. A documentação de desktop windowing afirma que apps com orientação bloqueada podem ser redimensionados para janela horizontal; apps declarados não redimensionáveis podem ser escalados mantendo proporção.

Consequência: em dispositivos/sessões que implementam desktop windowing do Android 16, o caminho prioritário para abrir apps mobile em janela horizontal é deixar o WindowManager aplicar a compatibilidade oficial, não tentar girar à força a UI de outro pacote.

Referências:
- https://developer.android.com/guide/practices/device-compatibility-mode
- https://developer.android.com/develop/adaptive-apps/guides/app-orientation-aspect-ratio-resizability
- https://developer.android.com/develop/adaptive-apps/guides/support-desktop-windowing

### Android 17+ — desktop windowing por display
A documentação AOSP descreve desktop windowing por display e elegibilidade baseada em suporte a freeform, system decorations e modo de conteúdo do display. O WindowManager/Shell é a fonte do estado real de windowing. Isso é infraestrutura de sistema/OEM, não uma API pública que um APK comum possa habilitar livremente.

Referência:
- https://source.android.com/docs/core/display/desktop-windowing

## 3. Limites que não podem ser contornados por um APK comum

### Lançar Activity em display externo
`ActivityOptions.setLaunchDisplayId()` existe desde API 26. O lançamento depende de display público elegível, suporte a Activities em displays secundários e permissões/políticas de segurança. O Android pode ignorar o display solicitado quando o dispositivo não implementa o recurso.

Referências:
- https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- https://source.android.com/docs/core/display/multi_display/activity-launch

### Orientação de aplicativos de terceiros
Um APK normal não possui uma API pública universal para sobrescrever a orientação solicitada por outro pacote. Em desktop windowing compatível, o sistema pode redimensionar/compatibilizar janelas de apps orientados a retrato. Em Android antigo ou firmware sem esse suporte, o resultado pode permanecer vertical, letterboxed ou escalado. Não usar rotação forçada via APIs ocultas como promessa universal.

### Displays virtuais
`DisplayManager` e `Presentation` permitem que o Lyravoxen apresente sua própria UI em displays compatíveis. Isso não concede automaticamente o direito de executar qualquer Activity de terceiros em um display virtual criado pelo app. Android 10+ restringe lançamentos entre displays para proteger conteúdo sensível. Um espelhamento MediaProjection também não equivale a janelas independentes por aplicativo.

### Gerenciamento de janelas
O Lyravoxen pode ser launcher/host, organizar seus próprios painéis, salvar workspaces e solicitar lançamentos. O WindowManager/Shell do Android é quem controla janelas e tarefas nativas de terceiros. Não tentar desenhar molduras falsas sobre apps nem embutir arbitrary app UI dentro de Compose.

## 4. Auditoria da implementação Lyravoxen atual

No branch `draft/android-p0-03d-lot-b-save-import` já existem:
- `InstalledAppCatalog`: consulta MAIN/LAUNCHER, exclui o próprio Lyravoxen, remove duplicados e ordena por nome.
- `DesktopLaunchableApp`: metadados da Activity iniciável.
- `ExternalDisplayAppLauncher`: valida Activity, testa FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e `isActivityStartAllowedOnDisplay`, lança com `setLaunchDisplayId`, classifica LAUNCHED/UNSUPPORTED/BLOCKED/APP_NOT_FOUND.
- `ExternalDesktopActivity`: carrega catálogo em IO e controla cache/preload de ícones conforme perfil de memória/temperatura.
- `DesktopWorkspace`: biblioteca, busca, Start e callbacks para abrir apps.
- Manifest: `<queries>` limitado a MAIN/LAUNCHER; não usa QUERY_ALL_PACKAGES.

Gap principal: quando o lançamento externo não é suportado/bloqueado, a mensagem atual informa falha, mas falta uma estratégia de fallback bem definida e UX de continuidade. Também falta provar a compatibilidade horizontal/windowing por versão e OEM.

## 5. Pesquisa de projetos open source — análise de adoção

### Taskbar — farmerbb/Taskbar
URL: https://github.com/farmerbb/Taskbar  
Licença observada: Apache-2.0.  
Recursos documentados: Start com todos os apps, lista/grade, recentes, favoritos, teclado/mouse, Android desktop mode em display externo e freeform em Android 7+. Também possui libtaskbar para integração com launcher de terceiros.

Decisão: **referência de arquitetura e candidato a reutilização seletiva**. Revisar libtaskbar, dependências, versões Android, manutenção e APIs antes de adicionar qualquer código. Apache-2.0 permite integração com avisos/licença preservados; não copiar arquivos sem revisão.

### Dextop — NarYuki/Dextop
URL: https://github.com/NarYuki/Dextop  
Licença observada: GPL-3.0-or-later.  
Recursos documentados: display virtual com resolução/densidade/orientação, workspaces com layouts 2/3/4 painéis, cursor/touch, mouse/teclado, múltiplos displays, diagnóstico e fallback por device profile. Versões recentes têm runtime de acesso privilegiado e adaptadores dependentes de firmware; compatibilidade varia por fabricante.

Decisão: **referência de produto, UX, matriz de dispositivos e diagnóstico; não incorporar código GPL ao APK proprietário/atual sem decisão formal de licenciamento**. Seu runtime privilegiado não deve virar requisito do Lyravoxen.

### Display Extend — jqssun/android-display-extend
URL: https://github.com/jqssun/android-display-extend  
Licença observada: GPL-3.0.  
Recursos: gerenciamento de displays físicos/virtuais, resolução/DPI/rotação, touchpad, teclado e input routing. O README declara que Shizuku é necessário para compatibilidade completa e usa interfaces de sistema IWindowManager/IDisplayManager/IInputManager.

Decisão: **referência técnica de capacidade e matriz de features; não integrar código GPL nem depender de Shizuku/root**. Estudar apenas APIs públicas equivalentes e caminhos de fallback.

### MagicDesk — mekhontsev/magicdesk
URL: https://github.com/mekhontsev/magicdesk  
Licença observada: GPL-3.0.  
Recursos: janelas nativas Android, Linux GUI, terminais, workspaces multi-display, clipboard, drag/drop e automação. Managed Desktop exige Android 15+ e Shizuku/provedor compatível/root; Linux via Shroot depende de kernel Linux 5.15+ em ARM64.

Decisão: **referência para futura camada Android + Linux e workspace; não copiar código GPL nem impor Shizuku/root/kernel customizado**. Linux deve ser módulo opcional, não parte obrigatória do APK Lite.

### XDesk — n2ray/xdesk
URL: https://github.com/n2ray/xdesk  
Licença observada: GPL-3.0.  
Recursos: display externo/wireless, dock/launcher, telefone como teclado/touchpad, Linux via Termux:X11.

Decisão: referência de UX e fluxo de input; sem cópia de código GPL. Linux/X11 apenas estudo opcional.

### FreeformShell — bravoyush/FreeformShell
URL: https://github.com/bravoyush/FreeformShell  
Licença observada: Apache-2.0.  
Recursos: overlay de controles freeform, move/resize/minimize/snap. README depende de Shizuku/Binder e Accessibility Service e descreve estado experimental.

Decisão: estudar conceitos e testes, não adotar como base de produção nem depender de Shizuku/overlay de acessibilidade.

### FranCastLauncher — wochgn/FranCastLauncher
URL: https://github.com/wochgn/FranCastLauncher  
Licença declarada no README: Apache-2.0.  
Recursos: multi-display launcher, lançamento por display, mirror/touchpad, ajuste de resolução/DPI; requisito recomendado Android 12+ e Shizuku para cross-display.

Decisão: referência para UX de seleção de display e touchpad; sem dependência Shizuku.

### HyperDroid / PC Launcher
URL: https://github.com/windows-ui/HyperDroid  
Recursos descritos: desktop launcher, floating windows para WebApps, scaling, file manager. Verificar licença, código e se as janelas são apps nativos ou apenas WebApps antes de qualquer reutilização.

### XDesk / Dextop / Display Extend não são plug-ins drop-in
São sistemas completos com modelos de privilégio, licenças e dependências diferentes. Reutilizar apenas depois de revisão de licença, compatibilidade, segurança e testes.

## 6. Política de licenças e privilégios

Restrições de projeto preservadas: APK leve, sem serviços pagos, sem root e sem Shizuku como requisito. Isso exclui como dependência central os backends que dependem de privilégios via Shizuku/root ou APIs ocultas.

Antes de reutilizar código:
1. confirmar licença do repositório e de cada diretório/terceiro;
2. preservar LICENSE, NOTICE, atribuições e avisos;
3. não misturar GPL-3.0 em módulos do Lyravoxen sem decisão explícita sobre relicenciamento/distribuição;
4. preferir implementação própria baseada em APIs públicas Android e referências Apache-2.0 compatíveis;
5. registrar origem, commit/tag e arquivos incorporados.

## 7. Arquitetura alvo proposta

### Camada A — Native Android Desktop (prioridade máxima)
- Em Android 16 QPR3+ e aparelhos suportados: preferir desktop windowing nativo do sistema.
- O Lyravoxen funciona como launcher/portal, Start, dock, favoritos, recentes e painel de mídia.
- Usar Activities em displays externos apenas quando suportado e permitido.
- Não criar WindowManager paralelo.

### Camada B — Multi-display público
- DisplayManager para detectar telas e hot-plug.
- ActivityOptions.setLaunchDisplayId para lançamento em display público quando permitido.
- Presentation somente para UI própria/fallback visual.
- Consultar Display e WindowMetrics dinamicamente; não cachear Display como identidade eterna.
- Salvar por display resolução lógica, density, rotação observada e área útil, sem tentar impor parâmetros de sistema sem permissão.

### Camada C — App compatibility / orientação
- Primeiro tentar abrir janela horizontal via sistema desktop windowing.
- Se o sistema dimensionar o app mantendo portrait, aceitar letterbox/escala preservando proporção.
- Para apps que já são adaptáveis, aproveitar seu próprio layout landscape.
- Para apps que bloqueiam orientação em Android antigo, não forçar orientação de terceiros; oferecer maximizado vertical/letterboxed.
- Não distorcer câmera, vídeo, autenticação, DRM ou conteúdo protegido.

### Camada D — App Catalog & Task Experience
- Catálogo dinâmico MAIN/LAUNCHER e observação de instalação/remoção.
- Busca por nome/pacote, ícones sob demanda, categorias, favoritos, recentes, ocultar/mostrar e ações de app.
- App intents para compartilhamento, abrir URLs, MIME e deep links.
- Integração com MediaSession para controles de mídia quando o app externo publica sessão.
- Recentes/troca de tarefa devem usar APIs públicas disponíveis; não prometer enumerar/controlar tasks privadas que o Android não expõe.

### Camada E — Compatibilidade por versão
- API 23–25: desktop próprio em Presentation quando há display compatível; não existe setLaunchDisplayId público, então apps externos ficam sujeitos à navegação normal do aparelho.
- API 26–28: lançamento em display secundário quando feature/OEM permitem; freeform não garantido.
- API 29–35: desktop/freeform dependente de OEM e firmware; usar caminhos públicos, fallback e matriz de compatibilidade.
- API 36+: target SDK 36 e desktop windowing conectado, quando o dispositivo suporta; testar overrides de orientação/resizability e densidade.
- API 37+: acompanhar per-display desktop windowing e mudanças AOSP; usar apenas APIs públicas/estáveis para app comum.

### Camada F — Web e plataformas adicionais
- Web apps/PWA: abrir em browser instalado ou Custom Tabs; integração por intents e compartilhamento.
- WebView interno somente para serviços que aceitem incorporação e sem prometer substituir apps nativos.
- Linux GUI/Termux:X11: módulo experimental opcional e isolado, condicionado a armazenamento, RAM, arquitetura ARM64, GPU e licenças. Não instalar Linux no fluxo principal nem prejudicar APK Lite.
- Futuro: integração com provedores de arquivos, clipboard, arrastar/soltar, notificações e media sessions, sempre por APIs autorizadas.

## 8. Perfis de desempenho

### LITE
- Catálogo carregado em IO; ícones lazy e cache pequeno.
- Limite conservador de janelas simultâneas sugeridas, sem matar apps do sistema.
- Sem Linux/containers por padrão.
- Reduzir blur, animações e pré-carregamento.
- Compatível com aparelhos modestos; não prometer multitarefa nativa quando firmware não suporta.

### BALANCED
- Grade de apps, favoritos/recentes, duas a quatro áreas de trabalho salvas.
- Ícones pré-carregados limitados.
- Layout multi-painel e atalhos.

### PREMIUM
- Workspaces múltiplos, snapping, layouts salvos, múltiplos displays quando suportados.
- Pré-carregamento controlado, monitoramento de FPS/memória/temperatura.
- Integrações opcionais Web/Linux.

## 9. Plano de execução proposto

### DEX-PLATFORM-0 — Baseline e capabilities
- Criar `DesktopCapabilityReport` por aparelho: API, fabricante/modelo, display público/privado, feature de secondary activities, launch preflight, desktop/freeform observado, mouse/teclado, density e resolução.
- Registrar estratégia selecionada e motivo de fallback sem PII.
- Testes unitários puros de policy matrix.

### DEX-PLATFORM-1 — Catálogo universal
- Atualização após package add/remove/replace.
- Verificação de launcher activity, app labels/ícones, categorias, favoritos e recentes.
- Testes com app inexistente, pacote atualizado, múltiplas Activities e visibilidade restrita.
- Validar intents para YouTube, Chrome, WhatsApp e categorias variadas em aparelhos/emuladores.

### DEX-PLATFORM-2 — Horizontal windows & fallback
- Detectar desktop windowing real do sistema sem depender de APIs ocultas.
- Lançar no display externo via API pública quando permitido.
- Em Android 16+, testar apps portrait lock redimensionados em janela horizontal e apps non-resizable escalados.
- Fallback por API: janela nativa, tela cheia externa, abertura no display principal ou Presentation de UI própria.
- Mensagem precisa sobre por que o app não abriu no monitor.

### DEX-PLATFORM-3 — Desktop shell
- Taskbar, Start, app switch affordances, favoritos, recentes, snapping visual para painéis próprios, workspace save/restore.
- Teclas Meta/Alt+Tab/Esc, mouse hover, right-click, scroll e foco.
- Não simular controles de janela para tasks que o sistema não expõe.

### DEX-PLATFORM-4 — Multi-display/input
- Hot-plug, reconexão, rotação, resolução, density, cursor, teclado, touchpad e mapeamento de displays.
- Testar com Media3 session única preservada.

### DEX-PLATFORM-5 — Web ecosystem
- PWA, Custom Tabs, links, MIME/share, clipboard e downloads.
- Separar Web apps de apps nativos no catálogo.

### DEX-PLATFORM-6 — Linux experimental
- Estudo isolado de Termux:X11/PRoot/ARM64, licença, GPU, segurança e consumo.
- Só avançar se não exigir root/Shizuku e se houver UX de instalação/remoção transparente.
- Não bloquear APK principal nem versão Lite.

### DEX-PLATFORM-7 — Device certification
- Emuladores e matriz real: Moto G32, Xiaomi Note 13, Moto G9 Play, Moto G7 Play, Samsung 2018 (modelo a confirmar) e novos aparelhos com Android 16+.
- Registrar firmware, Android/API, adaptador USB-C/HDMI/DisplayLink, monitor, resultado por feature e logs.
- Classificar: Full desktop / Desktop parcial / Presentation only / sem vídeo externo.

## 10. Critérios de aceite globais

- Não limitar catálogo a uma lista manual: descobrir todos os aplicativos que o Android expõe para lançamento.
- Testar YouTube, Chrome, WhatsApp e pelo menos 10 apps de categorias diferentes.
- Em aparelho compatível, apps abrem no display externo e podem usar janelas nativas do sistema.
- Aplicativos portrait-only não são esticados; sistema decide compatibilidade, ou Lyravoxen mantém proporção.
- Em aparelho sem suporte, o app continua útil com fallback honesto.
- Sem root/Shizuku obrigatório, sem serviços pagos, sem quebrar minSdk 23.
- APK Lite preserva consumo moderado.
- Testes unitários, instrumentação, relatórios e APK com SHA-256 em CI antes de declarar lote pronto.
- Não mesclar PRs automaticamente.

## 11. Referências externas consultadas

Documentação oficial:
- Android Desktop Windowing: https://source.android.com/docs/core/display/desktop-windowing
- Android connected displays (03 Mar 2026): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Support desktop windowing: https://developer.android.com/develop/adaptive-apps/guides/support-desktop-windowing
- App orientation/aspect ratio/resizability: https://developer.android.com/develop/adaptive-apps/guides/app-orientation-aspect-ratio-resizability
- Device compatibility mode: https://developer.android.com/guide/practices/device-compatibility-mode
- Connected displays: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays
- Activity launch policy: https://source.android.com/docs/core/display/multi_display/activity-launch
- ActivityOptions.setLaunchDisplayId: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)

Open source:
- Taskbar (Apache-2.0): https://github.com/farmerbb/Taskbar
- Dextop (GPL-3.0-or-later): https://github.com/NarYuki/Dextop
- Display Extend (GPL-3.0): https://github.com/jqssun/android-display-extend
- MagicDesk (GPL-3.0): https://github.com/mekhontsev/magicdesk
- XDesk (GPL-3.0): https://github.com/n2ray/xdesk
- FreeformShell (Apache-2.0, experimental/privileged): https://github.com/bravoyush/FreeformShell
- FranCastLauncher (Apache-2.0, Shizuku): https://github.com/wochgn/FranCastLauncher
- HyperDroid: https://github.com/windows-ui/HyperDroid

**Importante:** esta pesquisa identifica possibilidades, não garante que cada aparelho suporte todos os recursos. O código deve selecionar backend por capabilities e provar cada caminho com testes reais.


## 12. Auditoria complementar — libtaskbar e targetSdk 36

### libtaskbar
Documentação: https://github.com/farmerbb/libtaskbar

A biblioteca declara tamanho inferior a 0,5 MB e integração para launchers de terceiros no Android 10+, mas exige que o app seja o launcher padrão e que o usuário habilite opções de desenvolvedor como "Enable freeform windows" e "Force desktop mode", com reboot. Também adiciona `SYSTEM_ALERT_WINDOW` e `PACKAGE_USAGE_STATS`, além de dependências AndroidX/AppCompat/Material.

Decisão: não adicionar automaticamente ao APK principal. Fazer um spike isolado para testar compatibilidade com Compose/AGP 9.1, targetSdk35/36, permissões especiais, launcher role e comportamento em aparelhos da matriz. Só integrar se não conflitar com o DesktopWorkspace, com a UI aprovada ou com o perfil Lite. A API desktop nativa do Android 16 QPR3 tem prioridade em dispositivos compatíveis.

### Target SDK 36
A documentação de comportamento do Android 16 esclarece que apps que target API36 têm restrições de orientação, aspect ratio e resizability ignoradas em displays >=600dp, com exceções para jogos e opção temporária de opt-out. Isso afeta o próprio Lyravoxen e precisa de regressão completa da UI em janelas pequenas/grandes, câmera/preview, editor de letras, Bíblia, pedidos e modo retrato do telefone.

Plano: criar branch/lote isolado de compatibilidade targetSdk36. Não alterar targetSdk35 do Lote B enquanto o CI offline está em execução. Preservar minSdk23. Executar testes em emuladores sw600dp e phones <600dp, mais displays externos reais.
Referência: https://developer.android.com/about/versions/16/behavior-changes-16


## 13. Nova rota estratégica — SECONDARY_HOME (launcher nativo por display)

A documentação AOSP do Android 10+ descreve uma pilha Home separada para displays configurados com system decorations. Um launcher pode declarar uma Activity com intent category `android.intent.category.SECONDARY_HOME`; o sistema usa uma instância por display elegível. O launchMode não pode ser `singleInstance` nem `singleTask`; a Activity deve suportar múltiplas instâncias e layout adaptável.

Referências:
- https://source.android.com/docs/core/display/multi_display/system-decorations
- https://source.android.com/docs/core/display/multi_display/testing-dev-environment

**Proposta prioritária para o Lyravoxen:** avaliar uma Activity própria `LyravoxenSecondaryHomeActivity`, separada do launcher principal do telefone, que hospede o DesktopWorkspace no display externo como home secundária quando o sistema OEM disponibilizar system decorations e resolver a categoria SECONDARY_HOME. Isso pode oferecer uma integração mais natural com tarefas e janelas nativas do que depender exclusivamente de uma Presentation ou iniciar manualmente uma Activity em display.

Limites:
- O OEM precisa habilitar system decorations/home stack no display.
- O usuário/launcher selecionado e a política do sistema determinam qual secondary home é resolvida; o APK não pode impor a seleção em todo aparelho.
- Display virtual privado criado por app não ganha home stack nem autorização para lançar apps terceiros.
- Manter ExternalDesktopActivity + Presentation como fallback atual; não substituir até a nova rota passar instrumentação e aparelhos reais.
- A Activity secundária deve permitir múltiplas instâncias (ex.: launchMode standard/singleTop), preservar estado compartilhado e não criar player/MediaSession paralelos.

Esse backend deve entrar no DEX-PLATFORM-0/2 como uma das primeiras experiências de prova de conceito, antes de qualquer implementação de janelas próprias.
