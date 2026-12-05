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


## Continuidade da rodada — novos lotes DEX (05/12/2026, atualização posterior)

- PR30 DEX-PLATFORM-0b preflight por display: branch feature/android-dex-0b-launch-preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd. Run 47562683907 #555 QUEUED no último check. Commit anterior c392c0818d736ee572903312156697393c7a2675 run 47562569398 #552 em andamento; df1509cf0f6c6f9d290e1fdfbe10072c3e447b44 run 47562663071 #554 em andamento. Não usar SHA anterior como validação do HEAD atual.
- PR31 DEX-APP-1B recents: branch feature/android-dex-app1-recents, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento. Histórico local de 12 pacotes, newest-first, aplicado apenas após lançamento externo confirmado; grid ordenado recentes primeiro. Favoritos e fallback de display ainda faltam.
- PR25 DEX-APP-1A continua run 47561992204 #546 em instrumentação após compilação verde. PR26 PBOX-1B run 47562102996 #547 em instrumentação após compilação verde. PR27 PBOX-2 run 47562161893 #548 em instrumentação após compilação verde. PR28 PBOX-3A run 47562232694 #549 em instrumentação após compilação verde. PR29 PBOX-3B run 47562311447 #550 em instrumentação após compilação verde; o commit docs-only posterior tem run 47562623303 #553.
- PR24 PBOX-1 é o único lote PhoneBox novo integralmente CI-validado até aqui: run 47561639538 #542 SUCCESS; 208 unitários + 98 instrumentados; APK gerado e hash documentado.

### Critério de métrica atualizado
DEX-PLATFORM-0b não deve receber ainda os 8 pontos propostos: a revisão encontrou ausência de launchPreflightByDisplay no caminho do diagnóstico. PR30 fecha essa lacuna com preflight público por display e JSON por display. Até o run #555 passar, DeX oficial permanece NÃO CLASSIFICADO e 70% não pode ser declarado. O 62,25% geral Android permanece separado.


## Auditoria de lotes CI concluídos — 05/12/2026

### APKs e relatórios conferidos manualmente
- PR25 DEX-APP-1A, SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57, run 47561992204 #546 SUCCESS: 203 unit + 99 instrumentados = 302, 0 falhas/erros/ignorados. APK artifact 15951156502, ZIP SHA256 3297e02464eaccd2be49bb7c7911b2f10077a78cdb3837e0956366da65c655b3, APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B, SHA bff794d715cf2a86560700cec3d09f1fc1594a3b, run 47562102996 #547 SUCCESS: 208 unit + 99 instrumentados = 307, 0 falhas/erros/ignorados. APK artifact 15951301289, ZIP SHA256 afa5099445b3f6d1ee725b59b26f751278e7fa64615899aae5250064ac2110a7, APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 SAF, SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0, run 47562161893 #548 SUCCESS: 212 unit + 100 instrumentados = 312, 0 falhas/erros/ignorados. APK artifact 15950642351, ZIP SHA256 64d097f01e1d928f64ce1a7fb3e17ce4833b16e9bc59d4f80166d9021d1cfb81, APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A stream + SHA256, SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a, run 47562232694 #549 SUCCESS: 217 unit + 100 instrumentados = 317, 0 falhas/erros/ignorados. APK artifact 15950661765, ZIP SHA256 d5768ec8ee2cb06527184c55857996a02820a230cb6c9ab94e78538066bce208, APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B dedup/expiry policy, SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5, run 47562311447 #550 SUCCESS: 223 unit + 100 instrumentados = 323, 0 falhas/erros/ignorados. APK artifact 15950198565, ZIP SHA256 2f07f2000be82eaafd9a78a2b2c01aeba084fff47045249dc68653cb03ee1f31, APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.

### Lotes ainda em validação
- PR30 DEX-PLATFORM-0b per-display launch preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd, run 47562683907 #555 em andamento; versões anteriores c392 (#552) e df1509 (#554) também foram iniciadas. Somente o SHA mais novo poderá validar o HEAD atual.
- PR31 DEX-APP-1B recent apps, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento.
- PR32 PBOX-3C catálogo atômico, HEAD aaa08838923bb983fe7d93605bb6c5c84c760d9b, run 47563087616 #558 em andamento.
- PR29 docs-only HEAD atual contém correções de continuidade; o run #550 valida o SHA de código da PR29 antes da atualização documental, sem alterações Kotlin depois dele.

### Métrica
O Android geral permanece com seu número histórico de 62,25%; ele não é uma métrica DeX. DeX continua oficialmente NÃO CLASSIFICADO porque a matriz de pesos é proposta e DEX-PLATFORM-0b ainda aguarda o preflight público por display no PR30. Não declarar 70% nem atribuir os 8 pontos propostos antes da CI do SHA 4cca419c.


## Validação confirmada após conclusão dos runs — 05/12/2026

### Lotes concluídos com APK + relatórios inspecionados
- PR25 DEX-APP-1A — run #546 / 47561992204 SUCCESS; SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57; 203 unit + 99 instrumentados = 302; APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B — run #547 / 47562102996 SUCCESS; SHA bff794d715cf2a86560700cec3d09f1fc1594a3b; 208 + 99 = 307; APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 — run #548 / 47562161893 SUCCESS; SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; 212 + 100 = 312; APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A — run #549 / 47562232694 SUCCESS; SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a; 217 + 100 = 317; APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B — run #550 / 47562311447 SUCCESS; SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5; 223 + 100 = 323; APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.
- PR30 DEX-PLATFORM-0b preflight — run #555 / 47562683907 SUCCESS; SHA 4cca419c480bfbdf35338cc03e12a168ac9b34bd; 199 + 98 = 297; APK SHA256 57f1da8343f7e887b4f1d5a9ac150abb897db126b71a59b670d1de2b9557b72b. Report JSON inclui resultado por display; API <26 UNSUPPORTED, API 26–28 UNKNOWN, API 29+ usa ActivityManager público. Secondary HOME continua UNKNOWN.

Todos os resultados acima têm 0 falhas, 0 erros e 0 testes ignorados. Os APKs e relatórios foram baixados dos artefatos correspondentes e os hashes dos APKs extraídos foram calculados localmente.

### Ainda em andamento
- PR31 DEX-APP-1B recents: run #556 / 47562895138, SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 valida SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; atualização documental HEAD 8f22dca856e2c4de5052fd8e152fd28427b91d37 em run #559 / 47563303030.
- PR33 DEX-APP-1C favoritos: run #560 / 47563461667, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84.

### Métrica honesta
DEX-PLATFORM-0b agora cumpre o lote de 8 pontos na matriz DeX proposta, após PR30 SUCCESS. Isso é 8/100 pontos propostos, não 70%. O progresso oficial DeX permanece não classificado até aprovação do denominador. O 62,25% Android geral continua isolado e não é reutilizado. Não houve homologação física de OEM, USB-C/HDMI, DeX-like behavior, multi-window ou third-party app windows.

### PhoneBox
PBOX-1, PBOX-1B, PBOX-2, PBOX-3A e PBOX-3B passaram CI integral e geraram APK. PBOX-3C aguarda CI. Catálogo e política não autorizam ainda exclusão automática; falta integração end-to-end do copy transaction com TTL da OfflineLibrary. PBOX-4, PBOX-5 e PBOX-6 permanecem pendentes.


## DEX-APP-1C — novo lote em CI (05/12/2026)
PR33 aberto em draft: branch feature/android-dex-app1-favorites, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84, run 47563461667 #560 em andamento. Inclui painel de favoritos no celular, busca MAIN/LAUNCHER, favoritos locais por pacote, prioridade favorites > recents > alphabetical e listener de SharedPreferences limitado ao lifecycle STARTED da ExternalDesktopActivity. Testes unitários e instrumentado adicionados. Não declarar validado até APK/relatórios do SHA atual. PR31 DEX-APP-1B continua em run #556; PR25 DEX-APP-1A passou #546.


## Correção CI DEX-APP-1C — 05/12/2026
O run #560 / 47563461667 do SHA f2332aa4f2825d146eb19016c542ae6ef5996a84 falhou em um teste unitário: a política adicionava novo favorito ao fim, enquanto a expectativa de prioridade recente era inserir no início. A implementação foi corrigida no SHA 793aefcb34d02543391db0895ecde3d1b72a087e para colocar o favorito recém-adicionado no início. Novo run #563 / 47563745611 está em andamento. Não creditar PR33 antes da validação integral deste novo SHA. O restante das assertions foi preservado.

PR31 #556 e PR32 #558/#559/#562 permanecem em validação instrumentada. PR32 código atual ainda é o mesmo SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; commits posteriores são documentação e têm execuções próprias.


## Evidência final adicional — PR31/PR32 (05/12/2026)
- PR31 DEX-APP-1B recent apps: run #556 / 47562895138 SUCCESS no SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3; 207 unitários + 100 instrumentados = 307, zero falhas/erros/ignorados. APK artifact 15950688606; ZIP SHA256 e0b6088c36556e6b2033d03653a1e9c58db42d063d3f47cbc6a37c450aedd4e3; APK SHA256 e95f07d3eb33112e36f6786327b2e562410d79b03a27914d3dc4db9e5fbe042d.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 SUCCESS no SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; 223 unitários + 104 instrumentados = 327, zero falhas/erros/ignorados. APK artifact 15950783434; ZIP SHA256 19aedc6fea6b10a026ee597d598388ed1b952472f6bb5ec564dca2e2e6ece06d; APK SHA256 1f604b201c3e8131ce58422dd0b6dcf3dd485526a12de8da77aaa8ce7e395f84.
- PR32 HEAD documental atual é feac74cb0482327c3f8fdfba0fff96ebbc1af0a1; commits posteriores ao SHA aaa088 são apenas docs. Run #562 valida atualização de documentação; não altera o APK/código já validado.
- PR33 DEX-APP-1C: run #560 falhou em um teste de ordenação de favorito recém-adicionado. Correção publicada em SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 em andamento. Não creditar PR33 ainda.

Resumo dos lotes agora CI-validados: PR23, PR24, PR25, PR26, PR27, PR28, PR29, PR30, PR31 e PR32. PR33 segue pendente. Todos os 10 lotes concluídos tiveram APK e relatórios inspecionados; nenhuma PR foi mesclada.


## Atualização de continuidade — rodada de expansão DeX + PhoneBox (05/12/2026, checkpoint posterior)

### Novos lotes com CI + APK + relatórios inspecionados
- PR33 DEX-APP-1C favoritos — SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 / 47563745611 SUCCESS; 208 unitários + 100 instrumentados = 308; zero falhas/erros/ignorados; APK SHA-256 6af628e69049e3f77f957cd9edf2f2c519d22c424c0903e35208de57d9c869a5.
- PR34 PBOX-3D OfflineLibrary → PhoneBox catalog — SHA 1228c6b86b08581a44bc8dc8e0948d656f6d9425; run #567 / 47565266238 SUCCESS; 224 + 106 = 330; APK SHA-256 847b27bfcc674316ab68e5b9d473daa023f88d3b85cdb57d8f9a4acfc665007e.
- PR35 DEX-INPUT-1A — SHA 317f9edf66791dce12990767b863469d1e9d2512; run #573 / 47566327816 SUCCESS; 214 + 101 = 315; APK SHA-256 2ac16e7dc3fd280e62ebfda43a4b6c81077ab1a1fc2b39daa92a8ce36d7212b2. Implementa modos AUTO/PHYSICAL/PHONE/MIXED, inventário físico lifecycle-bound, touchpad de navegação e texto IME restrito ao Lyravoxen.
- PR37 PBOX-4A DesktopWorkspace — SHA f6ade308147e9f13d02c4e98753ed09a44bc2827; run #570 / 47566057305 SUCCESS; 224 + 107 = 331; APK SHA-256 7aebcca1e8acecb66edeffb0ff91a4956ffec00c4c99a64fbc60f001863c6d6e.
- PR38 PBOX-5A reconexão SAF/hotplug — SHA a4c7c953347cdb4c4d34a5c95041a9989eed550d; run #574 / 47566485026 SUCCESS; 225 + 108 = 333; APK SHA-256 e8dd449f0f9977b6413399ff6b5dd83e2737c122a7b96cf0e9133962572c873c.

Os cinco runs acima tiveram zero falhas, erros ou testes ignorados. Artefatos e APKs foram baixados; hashes foram calculados sobre os APKs extraídos.

### PRs abertas e validação pendente
- PR36 DEX-AUDIO-1A — branch feature/android-dex-audio1-route-inventory, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6; ainda sem run CI associado na última consulta. Não creditar.
- PR39 PBOX-6A pairing seguro — branch feature/android-phonebox-pbox6-secure-pairing, HEAD ed14976a94dbc325168d484ad685e3e072ec6d35; run #577 / 47566870726 em instrumentação. Não creditar antes do APK/relatório do SHA atual.
- PR40 DEX-INPUT-1B ponteiro do celular — branch feature/android-dex-input1b-phone-pointer, HEAD 54c58832579d6ea0a0a7cf693022ae899dfd431e; run #576 / 47566816999 em instrumentação. Não creditar antes do APK/relatório.
- PR41 PBOX-5B exportação SAF — branch feature/android-phonebox-pbox5b-saf-export, HEAD 38584325fb196de24f2010d8ceb6c5e15e5a6543; run #582 / 47567243064 em instrumentação. Run #578 falhou antes em dependência indevida de PhoneBoxSharePolicy; corrigido removendo a dependência e definindo limite local de exportação. A nova execução precisa validar o HEAD atual.
- PR42 DEX-APP-1D fallback explícito para abrir app no celular — branch feature/android-dex-app1-phone-fallback, HEAD 68f11250731d6e2e952e980af41b678ffe46f47e; sem CI associado na última consulta. Não creditar.

### Escopo funcional entregue nesta rodada
- PBOX-3D: catálogo PhoneBox espelha snapshots verificados da OfflineLibrary; OfflineRequestStore continua autoridade de TTL e exclusão.
- PBOX-4A: PhoneBox aparece no DesktopWorkspace canônico como painel de cota, espaço, integridade e status SAF.
- PBOX-5A: observação de reconexão sem polling, com estados distintos PERMISSION_REVOKED e TEMPORARILY_UNAVAILABLE.
- PBOX-5B: exportação streaming para árvore SAF, SHA-256, limite de bytes, rollback do destino se falhar e origem interna preservada; botão adicionado à Biblioteca Offline.
- PBOX-6A: token de pareamento efêmero, expiração, nonce anti-replay e política de conteúdo; ainda não existe servidor de rede nem transferência de bytes.
- DEX-INPUT-1A/1B: controle por gestos/teclado IME e ponteiro limitado ao DesktopWorkspace; não injeta eventos em apps terceiros.
- DEX-AUDIO-1A: inventário público de saídas e handoff para configurações do Android; não presume rota selecionada nem força roteamento.
- DEX-APP-1D: fallback explícito para display principal após bloqueio no display externo; aguarda CI.

### Métrica e meta de 70%
A métrica oficial DeX continua NÃO CLASSIFICADA até o denominador/pesos serem formalmente aprovados. O 62,25% do Android geral não é reutilizado. Os 8 pontos de DEX-PLATFORM-0b continuam sendo 8/100 da matriz proposta, não 70%. Os novos lotes com CI aprovada demonstram avanço de implementação, mas não homologam comportamento OEM, apps de terceiros, USB-C/HDMI, áudio Bluetooth/USB/HDMI ou janelas multi-app em aparelhos físicos. Não declarar 70% sem scorecard aprovado e evidência por critério.

### Próximas ações prioritárias
1. Concluir runs #577, #576 e #582 e obter run para PR36/PR42.
2. Corrigir qualquer falha sem retirar assertions; baixar APK/relatórios e calcular SHA do APK.
3. PBOX-5B: testar exportação com SAF provider real em SD/USB e validar rollback/duplicata.
4. PBOX-6B: somente depois, implementar transporte local criptografado autenticado, limites e consentimento explícito; não abrir HTTP simples.
5. DEX-INPUT-1C: hit-testing de conteúdo interno e integração de teclado com mais campos Lyravoxen.
6. DEX-WINDOWS-2, DEX-SHELL-3, DEX-MULTI-4 e homologação física continuam pendentes.

Nenhuma PR foi mesclada automaticamente. PR21, PR22, PR23 e PR24–PR42 permanecem preservadas.

## Validação adicional confirmada — runs #576, #577 e #582 (05/12/2026)

- PR39 PBOX-6A pairing seguro: run #577 / 47566870726 SUCCESS no SHA de código ed14976a94dbc325168d484ad685e3e072ec6d35; 226 unitários + 110 instrumentados = 336; zero falhas/erros/ignorados; APK SHA-256 723b106a0c2bfca47c47b3f1014f49c620a45a61d9979b4717b89699cbff9dc0. HEAD documental posterior eba9bc88faf7ba74c02dadd5d93548bda8553b84 contém somente atualização de documentação.
- PR40 DEX-INPUT-1B ponteiro: run #576 / 47566816999 SUCCESS no SHA 54c58832579d6ea0a0a7cf693022ae899dfd431e; 216 unitários + 102 instrumentados = 318; zero falhas/erros/ignorados; APK SHA-256 3ec4cf1f898ed4152a757a63b50cfa55fe4f8c58c8437244bfefc3784a359cd8.
- PR41 PBOX-5B exportação SAF: run #582 / 47567243064 SUCCESS no SHA 38584325fb196de24f2010d8ceb6c5e15e5a6543; 225 unitários + 110 instrumentados = 335; zero falhas/erros/ignorados; APK SHA-256 b32cf80a6206667329a2a8e34494832c21ec2c73658d88df89fa5fb308db493e.

Os três relatórios e APKs foram baixados dos artefatos e inspecionados; hashes calculados localmente.

### PRs ainda sem CI/execução associada
- PR36 DEX-AUDIO-1A, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6: sem run associado; não creditar.
- PR42 DEX-APP-1D fallback, HEAD bbf3b64d0323755df39325f1af3b304da63ecd58: sem run associado; não creditar.
- PR43 DEX-WINDOWS-2A, HEAD 679ff910db071e2e34d1f21df23049a60009612d: sem run associado; não creditar.
- PR44 PBOX-6B AES-GCM frames, HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605: sem run associado; não creditar.

### Estado dos lotes funcionais
PBOX-5B agora possui botão de exportação na Biblioteca Offline, streaming para SAF com SHA-256, tamanho limitado, rollback de destino em falha e preservação da origem. Não há exclusão automática em SD/USB.
PBOX-6A + PBOX-6B oferecem token efêmero, nonce anti-replay e codec AES-GCM; não há servidor LAN nem transmissão de arquivos ativa.
DEX-INPUT-1A/1B passou CI e oferece modos, gestos, texto IME e ponteiro limitado à navegação do DesktopWorkspace.
DEX-AUDIO-1A e DEX-WINDOWS-2A aguardam CI. Nenhum desses diagnósticos comprova roteamento real ou janela livre OEM.

### Métrica
O total de lotes CI-validados aumentou, mas não equivale ao percentual de compatibilidade DeX. A métrica DeX permanece NÃO CLASSIFICADA até aprovar denominador e pesos; os 62,25% Android geral não são reutilizados. Nenhum valor de 70% será declarado sem critério aprovado e evidência. Homologação física ainda pendente.
