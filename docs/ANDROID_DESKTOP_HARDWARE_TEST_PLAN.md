# Plano de testes físicos — Lyravoxen Android Desktop

Data inicial: 03/12/2026  
Status geral: preparado; nenhum teste físico homologado até o momento.

## Regras de evidência

- Não registrar compatibilidade apenas porque a porta é USB-C.
- Para DP Alt Mode, confirmar suporte de vídeo no modelo/variante e firmware exatos.
- Para DisplayLink Direct, exigir adaptador genuíno, USB Host/OTG, ARM64 e licença de produção esclarecida.
- DisplayLink Presenter e SMI InstantView são testes de espelhamento, não de desktop independente.
- Salvar o relatório JSON da aba Ajuda, modelo/código SKU, versão Android, cabo/dock, monitor, fotos do setup e logs.
- Resultado por aparelho e variante, não por marca.

## Matriz de teste

| ID | Teste | Procedimento | Critério de aprovação | Status |
|---|---|---|---|---|
| HW-001 | Identificação do aparelho | Abrir Ajuda e copiar diagnóstico | Marca/modelo/Android/SDK/USB Host/display IDs aparecem sem erro | Pendente |
| HW-002 | DP Alt Mode direto | Conectar cabo USB-C–DP ou USB-C–HDMI compatível | Android expõe display externo e o Lyravoxen abre a área de trabalho | Pendente |
| HW-003 | Dock com PD | Conectar dock, monitor e carregador PD | Desktop aparece e o telefone continua carregando | Pendente |
| HW-004 | Resolução 720p | Configurar monitor em 1280×720 | Layout legível, sem cortes ou densidade errada | Pendente |
| HW-005 | Resolução 1080p | Configurar monitor em 1920×1080 | Layout aproveita a área e mantém controles proporcionais | Pendente |
| HW-006 | Proporção 4:3 | Conectar monitor 4:3 | Sidebar e conteúdo refluem sem sobreposição | Pendente |
| HW-007 | Ultrawide | Conectar 21:9/32:9 | Conteúdo central não estica excessivamente; navegação permanece acessível | Pendente |
| HW-008 | Teclado | F1–F5, PageUp/Down, Ctrl+setas, Tab, Enter, texto | Atalhos funcionam; foco visível; digitação sem perder eventos | Pendente |
| HW-009 | Mouse | Clique, hover, scroll, arrastar, seleção de texto | Controles respondem no monitor externo | Pendente |
| HW-010 | Áudio local | Tocar/pausar, anterior/próxima, mídia em background | Áudio e estado do player permanecem sincronizados | Pendente |
| HW-011 | Áudio HDMI | Selecionar saída HDMI/monitor quando disponível | Áudio sai pelo dispositivo esperado ou fallback informado | Pendente |
| HW-012 | Navegação completa | Abrir Ao vivo, Letras, Próxima, Bíblia e Ajuda | Cada módulo abre e responde; estado do telefone e monitor sincroniza | Pendente |
| HW-013 | WebView | Abrir aba Próxima, pesquisar e navegar | WebView carrega e recebe teclado/mouse sem bloquear a UI | Pendente |
| HW-014 | Biblioteca/offline | Abrir biblioteca, selecionar e tocar arquivo local | URIs/permissões persistem; playback funciona offline | Pendente |
| HW-015 | Hot-plug | Desconectar/reconectar monitor com app aberto | Janela fecha sem crash e reabre ao reconectar | Pendente |
| HW-016 | Sleep/wake | Apagar tela/hibernar e reativar | Desktop recupera ou informa estado; sem janela fantasma | Pendente |
| HW-017 | Troca de modo | Alterar resolução/refresh/densidade do monitor | Recursos/layout atualizam sem conteúdo cortado | Pendente |
| HW-018 | Fechamento manual | Fechar desktop pelo controle e reconectar display | Não reabre sozinho até o usuário solicitar | Pendente |
| HW-019 | Background/foreground | Alternar para outro app e voltar | Presentation respeita lifecycle da Activity e recupera corretamente | Pendente |
| HW-020 | Temperatura/energia | Uso contínuo 30–60 min com PD | Sem thermal throttling severo, queda de conexão ou consumo anormal | Pendente |

## Rota DisplayLink Direct (após liberação de licença)

| ID | Teste | Procedimento | Critério de aprovação | Status |
|---|---|---|---|---|
| DL-001 | USB permission | Conectar adaptador e conceder permissão USB | `UsbManager` autoriza e conexão permanece aberta | Bloqueado por licença |
| DL-002 | Attach/detach | Anexar, remover e reconectar adaptador | SDK recebe eventos e encerra conexão sem crash | Bloqueado por licença |
| DL-003 | Frame estático | Enviar framebuffer XRGB simples | Monitor mostra imagem sem DP Alt Mode | Bloqueado por licença |
| DL-004 | UI Lyravoxen | Renderizar interface em 720p | Texto/botões legíveis e atualizados | Bloqueado por licença |
| DL-005 | Letras dinâmicas | Atualizar versos/blocos | Latência adequada e sem frames perdidos perceptíveis | Bloqueado por licença |
| DL-006 | Mouse/teclado | Mapear eventos HID/trackpad para UI | Cursor, clique, scroll e atalhos funcionam na tela Direct | Bloqueado por licença |
| DL-007 | 1080p e banda | Aumentar modo/resolução | Sem excesso de CPU, RAM ou atraso | Bloqueado por licença |
| DL-008 | PD simultâneo | Testar dock USB-C com energia | Adaptador e telefone permanecem alimentados | Bloqueado por licença |

## Critérios de homologação por aparelho

Um modelo só passa para **Testado fisicamente** quando:
1. relatório do Lyravoxen identifica corretamente o aparelho/Android;
2. monitor é reconhecido pelo transporte escolhido;
3. workspace completo abre e responde;
4. teclado/mouse e áudio são testados;
5. hot-plug e sleep/wake passam;
6. resultado e evidências são salvos na matriz por SKU.

## Ordem recomendada

1. Um aparelho com DP Alt Mode confirmado + monitor 1080p.
2. Dock com PD e teclado/mouse.
3. Monitor 4:3 e 720p.
4. Hot-plug, sleep/wake, background/foreground.
5. Segundo fabricante e firmware diferente.
6. DisplayLink Direct somente depois da confirmação de licença/custo.
7. SMI/Presenter apenas como teste de espelhamento de contingência.

## Relatórios e artefatos

- Diagnóstico: Ajuda → Diagnóstico de vídeo externo → Atualizar/Copiar.
- Matriz de candidatos: `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.
- Pesquisa de tecnologias: `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.
- Licença Direct: `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.
- Builds: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-*.md`.


## Etapa pré-hardware — display secundário simulado

A documentação AOSP recomenda um display simulado, de propriedade do sistema, para validar apps multi-display antes de conectar hardware real. Em ambiente Android compatível, habilitar **Force desktop mode** nas opções de desenvolvedor, reiniciar se solicitado, criar display simulado e abrir o Lyravoxen nele com mouse/teclado.

| ID | Teste | Procedimento | Critério | Status |
|---|---|---|---|---|
| SIM-001 | Workspace em display simulado | Criar display secundário simulado e abrir o Lyravoxen | Presentation abre, usa métricas do display e telefone mantém estado | Pendente |
| SIM-002 | Navegação teclado | Percorrer interface sem mouse usando Tab, setas, Enter e F1–F5 | Foco visível, ordem previsível e ações corretas | Pendente |
| SIM-003 | Mouse/trackpad | Testar clique primário/secundário, hover, scroll e arrasto | Ações não dependem de toque e UI não bloqueia | Pendente |
| SIM-004 | Mudança de configuração | Alterar tamanho/densidade/resolução ou recriar display | UI se recompõe sem perder dados essenciais | Pendente |
| SIM-005 | Remoção/recriação | Remover e criar novamente com app aberto | Presentation encerra sem crash e recupera conforme política | Pendente |

**Limite:** display simulado não comprova DP Alt Mode, HDMI/DP/VGA físico, USB Host, PD, temperatura, latência de cabo ou compatibilidade do SKU. Esses itens continuam em HW-001–HW-020.

Fonte: https://source.android.com/docs/core/display/multi_display/testing-dev-environment


## Qualidade desktop Android — checklist adaptativo oficial

Metas Google:
- Tier 3: app funcional em tamanhos/janelas e suporte básico a teclado/mouse/trackpad.
- Tier 2: layout adaptativo otimizado e suporte avançado a entrada externa.
- Tier 1: experiência desktop diferenciada, incluindo painéis configuráveis, scrollbar, hover parity, menus desktop e fullscreen; onde aplicável, multitarefa, drag-and-drop e stylus.

| ID | Teste | Critério | Status |
|---|---|---|---|
| KEY-006 | Ctrl+1–5 | Alterna as cinco áreas e não captura números sem Ctrl | Implementação #140; CI pendente |
| KEY-007 | F1–F5 | Mantém atalhos existentes | Implementado; teste físico pendente |
| KEY-008 | Tab/setas/Enter | Ordem de foco completa e visível | Pendente |
| KEY-009 | Ctrl+C/X/V/Z/Y | Edição padrão sem interceptação indevida | Pendente |
| MOUSE-006 | Menu contextual | Clique secundário em listas/blocos abre ações | Pendente |
| MOUSE-007 | Hover/scrollbar | Feedback hover e barra de rolagem visível | Pendente |
| DESK-001 | Painéis configuráveis | Reorganizar/recolher painéis sem perder estado | Planejado |

Fonte: https://developer.android.com/guide/topics/large-screens/tier-1-overview


### Testes de periféricos — lote seguinte

Após CI #345 verde, validar InputManager hot-plug com teclado USB/Bluetooth, mouse USB/Bluetooth e trackpad (quando enumerado). Cobrir conectar/desconectar sem reiniciar, mudança de sources, foco visual, Tab/Shift+Tab, setas, Enter, hover, botão direito/contexto, scroll vertical/horizontal e retomada após reconexão. Separar emulador de ensaio físico; registrar modelo do aparelho, versão Android, adaptador, display enumerado e resultado. Nenhuma homologação física declarada em 04/12/2026.

### Entrada física — implementação inicial

Commit 6bb3164 adiciona InputManager.InputDeviceListener com registro em onStart e unregister em onStop, inventário inicial e atualização em add/remove/change. Commit 2d3f470 corrige detecção SOURCE_TOUCHPAD para API23–25 (constante existe desde API9); isExternal segue nullable antes API29. Testes unitários de policy adicionados. CI #347 deve validar compile/testes. Teste físico futuro: teclado USB/Bluetooth, mouse, trackpad, hot-plug e reconexão em cada aparelho; registrar modelos/OS/adaptadores. Ainda não homologado.