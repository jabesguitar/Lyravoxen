# Lyravoxen Android — catálogo universal de aplicativos no Desktop Space

**Data:** 05/12/2026  
**Origem:** solicitação explícita do usuário para abrir aplicativos Android externos dentro da experiência DeX do Lyravoxen.  
**Estado:** requisito confirmado; parte da infraestrutura já existe; expansão e homologação ainda pendentes.

## Objetivo do usuário

O Desktop Space não deve ficar limitado às funções internas do Lyravoxen. Deve permitir localizar e abrir aplicativos instalados no telefone, incluindo YouTube, navegador Google/Chrome, WhatsApp e outros aplicativos que exponham uma Activity de inicialização. A meta é oferecer catálogo geral, não uma lista fixa de aplicativos escolhidos manualmente.

## Auditoria do código existente

A implementação já possui os seguintes componentes:

- `InstalledAppCatalog`: consulta Activities com `ACTION_MAIN` + `CATEGORY_LAUNCHER`, exclui o próprio Lyravoxen, elimina duplicados e ordena por nome. A consulta evita solicitar `QUERY_ALL_PACKAGES`; o Manifest declara uma consulta limitada por intent em `<queries>`.
- `DesktopLaunchableApp`: representa packageName, activityName, componentName e label.
- `ExternalDesktopAppLauncher`: valida se a Activity ainda existe, verifica `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`, consulta `isActivityStartAllowedOnDisplay` quando disponível e tenta lançar no display externo com `ActivityOptions.setLaunchDisplayId`.
- `ExternalDesktopActivity`: carrega catálogo em Dispatchers.IO, publica a lista antes do pré-carregamento de ícones, limita cache/preload conforme o perfil de desempenho e conecta os callbacks de busca, biblioteca e inicialização ao `DesktopWorkspace`.
- `DesktopWorkspace`: já tem rail Apps, biblioteca, pesquisa, menu Iniciar, resultados de aplicativos e estado de lançamento.

## Limites atuais verificados

- A abertura em display externo só funciona quando Android/OEM permitem Activities em displays secundários e a política de segurança aceita o destino.
- O gerenciamento de janelas, minimizar, foco, alternância e tarefas de aplicativos externos pertence ao Android WindowManager; o Lyravoxen não controla a implementação interna de outros apps.
- A consulta mostra Activities publicadas no contrato MAIN/LAUNCHER. Apps sem Activity de inicialização visível não aparecem como atalhos normais.
- Quando a abertura externa retorna UNSUPPORTED ou BLOCKED, a UI atual informa a limitação; ainda não oferece uma rota alternativa integrada para abrir o app no display principal e manter o Desktop Space externo como painel de controle.
- A rota antiga `Presentation` não é equivalente a uma Activity desktop completa. É preciso verificar e documentar como a biblioteca de apps se comporta nessa rota, sem presumir que consiga lançar apps de terceiros dentro de uma Presentation.
- Não existe API pública genérica que permita embutir arbitrariamente a UI de outro aplicativo como uma janela filha dentro do Compose do Lyravoxen. Não usar captura de tela, acessibilidade, root ou Shizuku como substituto.

## Requisitos de expansão

1. Catálogo geral dinâmico de apps lançáveis, com nome, ícone, busca, atualização após instalação/remoção e estados vazios/erro.
2. Favoritos e recentes, persistidos localmente sem telemetria e sem serviço pago.
3. Abertura externa por intent explícito, mantendo o display ID atual e tratamento seguro de ActivityNotFoundException, SecurityException e IllegalArgumentException.
4. Estratégia de fallback clara:
   - Preferência: abrir no display externo quando o Android permitir.
   - Alternativa: abrir no display principal com explicação visível, sem afirmar que está embutido no desktop.
   - Se o usuário optar por manter o Desktop Space na TV, conservar a sessão e oferecer retorno rápido/alternância; validar por OEM se o Android permite essa simultaneidade.
   - Em aparelhos sem Activities externas, manter os apps internos do Lyravoxen operacionais e explicar a limitação; não fingir janela externa.
5. Barra de tarefas/visão de tarefas: usar mecanismos públicos do Android e atalhos de navegação; não prometer controle sobre janela de apps terceiros que o sistema não expõe.
6. Testes unitários para catálogo, filtragem, duplicados, app removido, permissões e políticas de display; instrumentação para Activity externa e fallback; matriz física OEM.
7. Perfil leve: carregar catálogo fora da main thread, ícones sob demanda, cache limitado por memória/thermal profile e cancelar preload em pressão de memória.

## Matriz de homologação

Testar, quando disponíveis:
- Android 8/API26 ou superior com suporte declarado a Activities em displays secundários.
- Android sem suporte a Activities secundárias: fallback de forma honesta.
- Samsung DeX / Motorola Ready For / Xiaomi ou outros ambientes de fabricante, sem depender deles como requisito.
- YouTube, Chrome, WhatsApp e mais apps de categorias diferentes, instalados e atualizados.
- HDMI/USB-C com vídeo nativo e adaptadores DisplayLink quando suportados; conectar/desconectar display.
- Teclado e mouse USB/Bluetooth, foco, retorno ao Lyravoxen, áudio Media3 e sessão externa.
- Tela principal e display externo em resoluções/densidades diferentes.

## Critérios de aceite

- Catálogo lista todos os aplicativos lançáveis expostos pelo Android, sem hardcode de YouTube/Chrome/WhatsApp.
- A busca encontra por nome e package.
- A tentativa de abrir usa o display externo quando suportado e permitido.
- Cada falha é apresentada com mensagem correta e sem crash.
- Fallback principal é explícito e não simula integração de janela inexistente.
- A reprodução Media3 do Lyravoxen permanece sob a única sessão existente.
- Testes passam sem remover assertions e APK de CI é produzido com hash verificável.

## Lotes propostos

- **DEX-APP-1 — auditoria e cobertura:** testes do catálogo/launcher, tratamento de app removido, visibilidade do pacote, estados da UI e documentação dos resultados por API.
- **DEX-APP-2 — fallback e multitarefa:** fallback de abertura no display principal, retorno ao desktop, estado de apps recentes/favoritos e integração de navegação.
- **DEX-APP-3 — robustez multi-OEM:** matriz de testes emulador + aparelhos reais, resolução/densidade, hot-plug e teclado/mouse.
- **DEX-APP-4 — refinamento visual:** biblioteca em grade com ícones e categorias, busca rápida, favoritos e recentes; respeitar tema e perfil LITE.

Os lotes são sequência de trabalho proposta. Não declarar concluídos até implementação, CI, APK e validação física correspondente.


## Expansão aprovada como direção de produto — plataforma desktop completa

O requisito foi ampliado pelo usuário em 05/12/2026: não basta abrir aplicativos; pesquisar e preparar uma plataforma desktop Android com janelas horizontais, redimensionáveis e múltiplas, agrupamento de apps e futura integração de outras plataformas. A pesquisa consolidada, fontes oficiais, auditoria de licenças e plano DEX-PLATFORM-0..7 estão em `docs/ANDROID_DESKTOP_PLATFORM_RESEARCH_2026-12-05.md`.

Direção técnica:
- Preferir o desktop windowing nativo Android 16 QPR3+ em aparelhos compatíveis.
- Usar APIs públicas de displays/Activities quando suportadas.
- Android 16/API36 com targetSdk36 deve ser avaliado em lote de compatibilidade; projeto hoje compila SDK37, minSdk23 e targetSdk35.
- Não forçar orientação de apps terceiros em aparelhos antigos. Android desktop windowing pode redimensionar janelas portrait lock; apps non-resizable podem ser escalados mantendo proporção.
- Lançamento em display virtual não concede permissão para executar arbitrary apps nesse display.
- Manter requisito anterior sem root/Shizuku como dependência obrigatória.
- Taskbar Apache-2.0 é candidato a estudo/reuso seletivo após auditoria. Dextop/Display Extend/MagicDesk/XDesk GPL-3.0 são referências de arquitetura/UX; não copiar código sem decisão formal de licenciamento. MagicDesk/Display Extend e outros recursos avançados dependem de privilégios que não serão requisito base.
- Futuro Web/PWA e Linux GUI serão módulos separados; Linux não entra no APK Lite obrigatório.


## DEX-APP-1A implementation checkpoint — 2026-12-05
PR25 branch feature/android-dex-app1-catalog-refresh, current HEAD 4e4f159a4ca4145dd5da76f5dc247ed458c88a57. Package ADDED/REMOVED/CHANGED/REPLACED broadcasts refresh the catalog only while ExternalDesktopActivity is started; the receiver is lifecycle-bound, refresh bursts are debounced, stale loads are cancelled, disabled/non-exported components are filtered, and search policy matches label/package name. Unit and instrumentation catalog tests are present. Initial run 47561750489 failed on missing imports; corrected. Run 47561992204 #546 compiled successfully and instrumentation remains in progress. This is DEX-APP-1A only, not full DEX-APP-1: favorites/recents, phone fallback and physical OEM matrix remain pending.
