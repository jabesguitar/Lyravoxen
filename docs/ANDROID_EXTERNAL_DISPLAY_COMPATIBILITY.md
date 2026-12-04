# Lyravoxen Android — compatibilidade de monitor externo e modo área de trabalho

Atualizado em: 03/12/2026  
Branch: `feature/android-foundation`

## Objetivo confirmado pelo usuário

O Lyravoxen Android deve ser totalmente independente do Lyravoxen Windows e do Holyrics. Ao conectar um monitor/TV/projetor, o usuário quer abrir uma área de trabalho própria do Lyravoxen, com interface horizontal, tela ampla, navegação, barra de ferramentas e controle por teclado/mouse. O aparelho não deve precisar ter Samsung DeX ou modo desktop do fabricante.

A prioridade social é funcionar no maior número possível de celulares, inclusive modelos econômicos. Não prometer compatibilidade universal quando a limitação for física do aparelho, do adaptador ou do sistema Android.

## Resultado da pesquisa técnica

### Caminho A — USB-C com DisplayPort Alt Mode

- É o caminho cabeado de menor latência e mais simples para o app.
- O celular precisa implementar saída de vídeo DisplayPort Alt Mode pela porta USB-C.
- Um hub USB-C comum com HDMI/VGA/Ethernet/USB não cria saída de vídeo se o celular não fornecer sinal de vídeo.
- O app pode detectar o monitor secundário exposto pelo Android e apresentar seu próprio workspace.

Fontes:
- https://localdesktop.github.io/docs/user/using-an-external-display/
- https://support.displaylink.com/knowledgebase/articles/1915774-android-phone-is-not-cloning-to-a-displaylink-scre

### Caminho B — USB Graphics DisplayLink

- A Synaptics mantém o DisplayLink Presenter para Android 5.0+.
- Exige dock/adaptador com chip DisplayLink real; não funciona com qualquer hub HDMI.
- Requer USB Host/OTG e alimentação suficiente; alguns aparelhos não conseguem alimentar o dock.
- Documentação oficial registra limitações no Android: um monitor, limite de 1920x1080 na página de suporte, conteúdo protegido pode não ser exibido e Ethernet cabeada do dock não é suportada.
- A página da Play Store pode apresentar capacidades/resoluções diferentes; validar modelo, chipset, versão do app e aparelho antes de recomendar compra.
- O DisplayLink Presenter é software proprietário de terceiro. Não presumir que seu driver possa ser incorporado ao APK Lyravoxen nem que o app possa controlá-lo silenciosamente.

Fontes:
- https://www.synaptics.com/products/displaylink-graphics/downloads/android
- https://support.displaylink.com/knowledgebase/articles/557853
- https://support.displaylink.com/knowledgebase/articles/557862
- https://play.google.com/store/apps/details?id=com.displaylink.presenter

### Caminho C — monitor/receptor sem fio ou navegador local

- Criar um modo de apresentação local no Lyravoxen Android e servir uma tela receptora por Wi-Fi/LAN, para abrir no navegador de uma Smart TV, TV Box ou outro dispositivo.
- O telefone executa todas as funções e envia apenas a apresentação para o receptor; não depende de Windows nem Holyrics.
- Pode atender celulares sem DP Alt Mode, desde que o telefone e o receptor tenham conectividade de rede e o receptor tenha navegador compatível.
- É uma alternativa de maior alcance para aparelhos econômicos, mas depende de rede local, tem latência variável e exige implementar segurança/autenticação, reconexão e transporte de mídia/texto.
- Estudar o XDesk (GPL-3.0) como referência de UX e arquitetura para tela externa/wireless. Avaliar compatibilidade de licença antes de copiar ou adaptar código. Não integrar código de terceiros sem revisão de licença e dependências.

Fontes:
- https://github.com/n2ray/xdesk
- https://github.com/dotnetdreamer/open-android-dex

### Caminho D — receptor USB DisplayLink dedicado

Investigar adaptadores USB gráficos baseados em DisplayLink como alternativa cabeada para telefones sem DP Alt Mode, mas somente quando USB Host/OTG, chipset e alimentação forem compatíveis. Não recomendar adaptadores USB-C genéricos sem identificação do chipset DisplayLink.

## Estratégia recomendada para o Lyravoxen

Implementar uma arquitetura com um único workspace e múltiplos transportes de saída:

1. **Workspace Lyravoxen Desktop:** interface própria em Compose, independente do launcher ou desktop do fabricante; modo telefone continua disponível quando não houver monitor.
2. **DisplayManager / Presentation:** detectar displays físicos secundários reconhecidos pelo Android e abrir a interface de apresentação/desktop no display externo. Não assumir que todos os aparelhos expõem displays externos.
3. **USB DisplayLink:** documentar e testar como caminho de hardware alternativo, sem embutir driver proprietário.
4. **Receptor Web local:** caminho de compatibilidade para aparelhos sem vídeo cabeado; a TV/TV Box abre a página local do Lyravoxen no navegador.
5. **Wireless cast:** avaliar como opção adicional quando o Android e receptor suportarem Miracast/cast, sem tratar isso como universal.
6. **Fallback no próprio telefone:** se nenhum monitor externo for detectado, permitir usar o workspace em paisagem no próprio aparelho e informar qual caminho de saída não foi reconhecido.

## Requisitos de implementação

- Remover dependência obrigatória do cliente remoto Windows; as funções essenciais precisam de serviços locais Android.
- Separar estado de apresentação, sincronização, fila, player, biblioteca e Bíblia em camadas locais reutilizáveis pelo display principal e externo.
- A interface externa deve ter navegação, barra superior/inferior, cartões de função e suporte a mouse/teclado; não pode ser somente a tela de letras.
- Monitor externo não deve duplicar controles sensíveis ou interromper a tela do telefone sem decisão explícita do usuário.
- Detectar conexão/desconexão e rotação; reconectar sem perder música, letra ou estado ao vivo.
- Otimizar para aparelhos de baixo custo: renderização 1080p/720p configurável, animações reduzidas, cache, uso moderado de memória e fallback sem aceleração gráfica.
- Não prometer saída HDMI por software quando o aparelho não tem DP Alt Mode nem um adaptador USB DisplayLink compatível.
- Não exigir root como caminho padrão. Soluções que exigem Shizuku/ADB devem ser opcionais, nunca requisito básico para o público geral.

## Matriz inicial de compatibilidade

| Aparelho / adaptador | Possibilidade | Condição |
|---|---|---|
| USB-C com DP Alt Mode + hub HDMI | Cabeado nativo | Vídeo suportado pelo celular |
| USB-C sem DP Alt Mode + hub HDMI genérico | Não gera vídeo | Limitação física; software não cria o sinal |
| USB-C/OTG + dock DisplayLink | Cabeado via USB | Chip DisplayLink real, host USB, alimentação e Presenter |
| Telefone sem saída de vídeo + TV/TV Box com navegador | Receptor Web local | Rede local e navegador compatível |
| Telefone + receptor Miracast/cast | Sem fio | Suporte do telefone e receptor |
| Somente tela do telefone | Workspace local | Funciona sem monitor |

## O que foi verificado no repositório

- Branch ativa de trabalho: `feature/android-foundation`.
- `MainActivity.kt` contém interface Compose adaptativa, mas o modo largo atual depende apenas da largura da janela principal.
- `ExternalProjectionController.kt` usa `DisplayManager.DISPLAY_CATEGORY_PRESENTATION` e exibe somente uma tela de texto via `Presentation`; ainda não é uma área de trabalho completa.
- `AndroidManifest.xml` declara somente a Activity principal; ainda não há fluxo de descoberta/abertura automática de workspace em display externo.
- `RemoteControlClient.kt` e callbacks remotos ainda aparecem na interface; isso precisa ser desacoplado/substituído por serviços locais para cumprir a independência solicitada.
- `minSdk=26` (Android 8.0) na configuração atual; não reduzir compatibilidade sem avaliar dependências e testes.

## Plano de execução

### Etapa 1 — arquitetura e prova de saída
- [ ] Criar detector de displays e estados de conexão/desconexão.
- [ ] Separar um modelo de estado do workspace para não duplicar lógica entre telefone e monitor.
- [ ] Criar um desktop externo funcional mínimo via Presentation/Compose quando o Android expuser display.
- [ ] Criar modo receptor Web local para aparelhos sem saída física.
- [ ] Definir permissões, autenticação local, encerramento e reconexão.
- [ ] Validar build e testes automatizados sem alterar arquivos Windows.

### Etapa 2 — independência funcional
- [ ] Portar para serviços Android locais o controle Ao Vivo, fila, player, sincronização, biblioteca e Bíblia.
- [ ] Substituir todas as ações obrigatórias que hoje chamam o servidor Windows.
- [ ] Manter integração Windows apenas como opção futura e explicitamente opcional, se o usuário desejar.

### Etapa 3 — compatibilidade e otimização
- [ ] Criar matriz de aparelhos/SoC/Android/USB Host/DP Alt Mode.
- [ ] Testar DisplayLink Presenter com hardware genuíno e registrar limitações.
- [ ] Testar receptor Web em Smart TVs/TV Boxes e redes comuns.
- [ ] Testar aparelhos com RAM limitada, 720p, orientação horizontal, teclado e mouse.
- [ ] Publicar uma lista clara de adaptadores e cenários efetivamente testados; não recomendar compra antes dos testes.

## Estado

Esta pesquisa define a estratégia técnica; não significa que os novos modos já estejam implementados. O APK #23 não entrega ainda desktop independente nem compatibilidade universal. A próxima implementação deve começar pela camada de saída externa e pelo receptor Web, em paralelo à substituição das dependências Windows por serviços locais. A aplicação Windows e a branch `main` permanecem intocadas.
 
## Implementação inicial — 03/12/2026

Foi adicionada uma primeira prova de conceito no código Android:
- `ExternalDesktopController.kt`: observa eventos do DisplayManager e abre automaticamente uma Presentation Compose própria quando o Android expõe um display externo na categoria Presentation. A tela externa tem navegação lateral e painéis de música/intérprete/conteúdo; recebe snapshot do app principal.
- `WebDesktopReceiver.kt`: servidor HTTP local opt-in na porta 8765 para navegador de Smart TV/TV Box. A página tem layout desktop responsivo e atualiza o snapshot via polling. A URL usa token aleatório temporário; somente GET de página/estado é exposto, sem API de arquivos ou comandos.
- `MainActivity.kt`: inicia detector de monitor enquanto o app está aberto; adiciona controles de ligar/desligar receptor e copiar URL na Ajuda; encerra o receptor ao destruir a Activity.

### Limites da prova de conceito
- A tela Presentation ainda é um shell visual com snapshot de título/intérprete/letra; não é ainda o aplicativo completo em múltiplas janelas nem todas as ações são operacionais na tela externa.
- O receptor Web é uma tela de visualização/monitoramento, não uma sessão remota completa com comandos. Exige que telefone e TV/TV Box estejam na mesma rede local e que a rede permita comunicação entre clientes.
- O receptor Web não transforma HDMI nem elimina a exigência de hardware para saída cabeada.
- DisplayLink continua dependendo do Presenter oficial e de hardware genuíno; não foi integrado ao APK.
- O app ainda contém ações que dependem do servidor Windows. A independência funcional total continua pendente.

O build/CI do novo código precisa terminar com sucesso antes de distribuir um APK. Nenhum arquivo Windows foi alterado e não houve merge em main.

## Atualização — 03/12/2026 — navegação compartilhada

O workspace Presentation passou a enviar seleção de seção para a interface principal do telefone e a oferecer avanço/retorno de blocos na seção Letras. Os blocos são enviados no DesktopSnapshot; o callback atualiza o estado da tela do telefone e a projeção Android local. Essa integração ainda precisa de teste físico em monitor reconhecido pelo Android. As áreas Próxima, Bíblia e demais operações ainda não foram portadas integralmente para controles autônomos no monitor.

O receptor Web continua somente leitura. Ele é uma rota alternativa para TV/TV Box na mesma rede, não um substituto de HDMI cabeado e não transmite áudio ou comandos nesta versão.
### Referências abertas revisadas nesta retomada
- XDesk (GPL-3.0): https://github.com/n2ray/xdesk — referência de experiência desktop e receptor web; não incorporado devido à licença e ao escopo.
- Android Jetpack Compose performance: https://developer.android.com/develop/ui/compose/performance — boas práticas para reduzir recomposições e custo de renderização.
- Media3/ExoPlayer e MediaSessionService: https://developer.android.com/media/implement/playback-app — base recomendada para player Android local e operação em segundo plano.
- Storage Access Framework: https://developer.android.com/training/data-storage/shared/documents-files — seleção de MP3/WAV pelo usuário com permissões persistentes sem exigir acesso amplo ao armazenamento.
## PRIORIDADE CONFIRMADA PELO USUÁRIO — 03/12/2026

A prioridade número 1 é conexão FÍSICA do celular a um dock/adaptador e abertura automática do desktop próprio do Lyravoxen no monitor, com experiência visual e operacional inspirada no Samsung DeX. A rede local/TV Box é rota alternativa, não substitui nem rebaixa a prioridade do dock físico.

### Rotas de vídeo que serão suportadas/investigadas

#### 1. USB-C DisplayPort Alt Mode — caminho preferencial
- Usar hubs USB-C com HDMI/VGA, USB-A para teclado/mouse, Ethernet e Power Delivery quando o celular realmente implementar DisplayPort Alt Mode.
- Não exigir Samsung DeX: o Lyravoxen usa o segundo display Android e abre sua própria área de trabalho.
- A disponibilidade de desktop de sistema do Android 16 QPR3 é restrita a modelos suportados; não confundir essa disponibilidade com a capacidade do Lyravoxen de abrir seu próprio `Presentation` quando o Android expõe um segundo display.

#### 2. DisplayLink USB Graphics — caminho alternativo importante para aparelhos econômicos/antigos
- A Synaptics fornece o DisplayLink Presenter para Android 5.0+; exige USB Host/OTG e hardware DisplayLink genuíno (dock ou adaptador com o chip/logo correspondente).
- A documentação oficial de suporte descreve saída de um monitor até 1920x1080, espelhamento e conteúdo apresentado por aplicativos como PowerPoint. A ficha atual do Google Play descreve até 3840x2160; devido à divergência entre as fontes, adotar 1080p como alvo conservador até teste real.
- O Android USB Ethernet do dock não é suportado pelo Presenter; manter Wi-Fi do telefone para rede e receptor.
- A compatibilidade com carregamento enquanto em USB Host depende do telefone/dock. A documentação DisplayLink registra dispositivos USB-C que perdem USB Host quando recebem carga pelo mesmo cabo; pode ser necessário adaptador OTG USB-A e alimentação separada para o dock. Não presumir que qualquer dock com PD carregará e manterá Host ativo.
- O Presenter pode espelhar a tela Android ou mostrar conteúdo apresentado por um app. O Lyravoxen já usa a API `Presentation`; será validado se o Presenter expõe esse segundo conteúdo de forma útil no equipamento real. Não afirmar que o Presenter transforma qualquer telefone em desktop Android de sistema.

#### 3. MHL / SlimPort / MyDP — compatibilidade legada
- Investigar apenas para aparelhos antigos cuja ficha técnica declare explicitamente suporte MHL ou SlimPort/MyDP.
- São padrões dependentes de hardware; adaptador micro-USB para HDMI genérico não ativa esses recursos em telefone incompatível.
- Não serão a rota de compra padrão para igrejas; são uma alternativa para reaproveitar aparelhos específicos.

#### 4. Wi-Fi / Miracast / receptor LAN — rota complementar
- Receptor local por navegador ou display sem fio para aparelhos sem saída física compatível.
- Não é a prioridade de implementação e não substitui o dock físico; exige Wi-Fi/rede estável e pode ter latência maior.

### Arquitetura de software do desktop Lyravoxen
- O aplicativo terá seu próprio shell desktop em `Presentation`, independente da marca do telefone e do DeX do fabricante, quando Android fornecer um display secundário utilizável.
- O shell externo terá barra superior, lançador lateral, área de trabalho e barra de tarefas persistente; o commit `d5a5b2b` iniciou essa evolução visual.
- O estado deve ser único e compartilhado: telefone, monitor externo e receptor LAN devem acionar os mesmos comandos de player, fila, letras, Bíblia e biblioteca.
- Não depender de APIs ocultas/privilegiadas ou Shizuku para o fluxo básico. Projetos como Dextop e Android Display Extend serão referências de estudo, não dependências obrigatórias; exigem privilégios/integração do sistema e licenças que precisam ser avaliadas.

### Referências técnicas verificadas em 03/12/2026
- Android connected displays / Android 16 QPR3 (3 Mar 2026): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- AOSP Desktop windowing: https://source.android.com/docs/core/display/desktop-windowing
- Android `DisplayManager` / `Presentation`: https://developer.android.com/reference/android/hardware/display/DisplayManager
- Synaptics DisplayLink for Android: https://www.synaptics.com/products/displaylink-graphics/downloads/android
- DisplayLink Android connection: https://support.displaylink.com/knowledgebase/articles/557853
- DisplayLink Android limitations: https://support.displaylink.com/knowledgebase/articles/557862-known-issues-and-limitations-with-displaylink-for
- DisplayLink USB-C host/charging troubleshooting: https://support.displaylink.com/knowledgebase/articles/1885696
- MHL consumer FAQs: https://www.mhlconsortium.com/consumerFAQs.aspx
- Open source desktop/display manager reference (GPL-3.0; not integrated): https://github.com/jqssun/android-display-extend
- Open source Dextop reference (GPL-3.0; not integrated): https://github.com/NarYuki/Dextop

### Pendências específicas de compatibilidade
1. Detectar e listar displays secundários reais; registrar nome, estado, resolução e categoria para diagnóstico sem exigir root.
2. Tratar conexão/desconexão e recriação do `Presentation` de forma confiável.
3. Validar DP Alt Mode em telefone compatível.
4. Validar DisplayLink Presenter + adaptador genuíno em telefone OTG sem DP Alt Mode, incluindo exibição de conteúdo `Presentation` e alimentação.
5. Só depois publicar uma matriz de modelos confirmados. Não inferir compatibilidade apenas pelo conector USB-C.
### MinSDK e alcance do APK
- O `minSdk` foi reduzido de 26 para 23 (Android 6.0) na branch Android para ampliar compatibilidade com aparelhos econômicos/antigos, mantendo por enquanto a pilha de dependências já usada.
- Embora o DisplayLink Presenter anuncie compatibilidade a partir do Android 5.0, isso não significa que o APK Lyravoxen já instale em Android 5.x: a versão atual do APK exige Android 6.0 ou superior.
- Avaliar API 21 (Android 5.x) depois de auditar as versões de Activity Compose, Compose Material3, Navigation e Lifecycle e comprovar compilação e inicialização.

## Matriz inicial de aparelhos disponíveis para teste (03/12/2026)

| Aparelho | Evidência documental | Rota física a investigar | Estado |
|---|---|---|---|
| Motorola Moto G32 | USB-C para carga, transferência e dados; isso não comprova DP Alt Mode | USB Host/OTG + DisplayLink genuíno; vídeo nativo somente se confirmado por diagnóstico/ficha específica | Não testado |
| Xiaomi Redmi Note 13 | Xiaomi confirma OTG e informa que não há saída de vídeo com fio | DisplayLink genuíno + Presenter, condicionado ao USB Host e teste real | Não testado |
| Motorola Moto G9 Play | USB-C 2.0 conforme ficha Motorola | OTG + DisplayLink genuíno; não presumir DP Alt Mode | Não testado |
| Motorola Moto G7 Play | USB-C/USB 2.0 conforme ficha Motorola | OTG + DisplayLink genuíno; não presumir DP Alt Mode | Não testado |
| Samsung antigo (~2018, modelo desconhecido) | Sem código de modelo não é possível confirmar DeX, DP Alt Mode ou MHL | Identificar modelo/código SM-xxxx; então consultar suporte oficial | Não classificado |

### Observações
- A variante exata do Redmi Note 13 (4G/5G) precisa ser confirmada; a FAQ consultada é para o Redmi Note 13 convencional.
- OTG significa que o telefone pode atuar como host USB para periféricos; não significa que a porta transmita vídeo HDMI.
- DisplayLink requer chip compatível no dock/adaptador e o Presenter oficial; um hub USB-C HDMI comum não se transforma em DisplayLink.
- A matriz só será marcada como compatível após evidência técnica específica e teste real. O app deve incluir diagnóstico local para mostrar fabricante/modelo, versão Android, USB Host, dispositivos USB conectados e displays secundários.
- Referências: Motorola Moto G32 hardware (https://help.motorola.com/hc/3332/13/global/pt-br/CGT2002173049.html); Xiaomi Redmi Note 13 specs (https://www.mi.com/br/product/redmi-note-13/specs/); Xiaomi Redmi Note 13 FAQ (https://www.mi.com/ph/support/faq/details/KA-91513/); Motorola Moto G9 Play specs (https://en-us.support.motorola.com/app/answers/detail/a_id/153419/~/moto-g9-play---specifications); Motorola Moto G7 Play specs (https://en-us.support.motorola.com/app/answers/detail/a_id/137729/~/specifications--moto-g7-play).


### Pesquisa por ecossistema e fabricantes — 03/12/2026

#### Samsung
- Samsung publica uma lista restrita de famílias Galaxy com DeX por HDMI/cabo (S, Note, Fold e modelos selecionados de tablets/A90 5G); a presença de USB-C ou One UI não basta.
- DeX do fabricante pode coexistir com o desktop próprio Lyravoxen, mas o Lyravoxen não deve depender dele. Em Samsung compatível, priorizar saída nativa e deixar o sistema gerir o ambiente desktop; oferecer a interface própria do app dentro desse ambiente.
- Fonte oficial atual: https://www.samsung.com/us/support/answer/ANS10001972/ e documentação Samsung Developer https://developer.samsung.com/samsung-dex/how-it-works.html.

#### Motorola
- Ready For / Smart Connect existem em modelos Motorola selecionados, mas não são recursos garantidos em toda a linha Moto G. A documentação Motorola descreve Smart Connect/Ready For como modos USB em modelos Edge selecionados.
- Moto G32, G9 Play e G7 Play não devem ser classificados como saída nativa DP Alt Mode com base apenas no conector USB-C; as fichas consultadas descrevem carga/dados/USB 2.0, sem confirmar vídeo.
- Fontes: https://en-us.support.motorola.com/app/answers/detail/a_id/166838/~/about-your-hardware---moto-g32; https://en-us.support.motorola.com/app/answers/detail/a_id/153419/~/moto-g9-play---specifications; https://en-us.support.motorola.com/app/answers/detail/a_id/137729/~/specifications--moto-g7-play; exemplo de Ready For em aparelho Edge: https://help.motorola.com/hc/7130/14/global/pt-br/CG1154650347.html.

#### Xiaomi / Redmi
- FAQ oficial Xiaomi confirma que Redmi Note 13 4G e Redmi Note 13 5G aceitam OTG, mas não saída de vídeo com fio. O caminho cabeado passivo USB-C→HDMI não funciona nesses modelos.
- Fontes: https://www.mi.com/ph/support/faq/details/KA-91513/; https://www.mi.com/global/support/faq/details/KA-91453/.

#### Padrão para as demais marcas
- Criar perfil por modelo exato/variante e SoC, não por marca ou formato do conector.
- Prioridade de evidência: ficha técnica oficial do modelo; suporte oficial da marca; certificação DP Alt Mode/USB; confirmação pelo sistema; teste real.
- Separar sempre quatro capacidades: USB Host/OTG; DP Alt Mode; suporte a desktop windowing do fabricante/Android; compatibilidade com DisplayLink Presenter.
- Não usar listas agregadas não oficiais como prova final de compatibilidade; podem orientar pesquisa, mas o status permanece “não confirmado” sem fonte primária.

#### Implicação para o produto
O Lyravoxen deve funcionar como aplicação de desktop dentro do desktop do sistema quando o fabricante oferecer DeX/Ready For/connected display, e manter sua própria interface em tela externa via Presentation quando Android expuser um display secundário. Em aparelhos sem saída nativa, investigar DisplayLink genuíno e uma interface espelhada Lyravoxen; rede local é a última alternativa. Nenhuma dessas rotas pode ser declarada universal.


## Atualização de compatibilidade — build #48 e hot-plug

O build #48 (run ID 47014874054) passou com sucesso, incluindo compilação Kotlin, assembleDebug e upload. Artefato debug ID 15675414934, SHA-256 9c72fb101ef8a72f58979b10f4d7854b12051b0ca5e3ff5f08116985efccbb63. O breakpoint da interface ampla foi reduzido para 600dp; isso melhora a chance de ativar a composição desktop em monitores 720p com densidade alta, mas precisa de validação visual em resoluções e densidades reais.

Commits posteriores ao #48 endurecem a descoberta de telas Presentation e recuperação hot-plug (7bd45dc0a2d2d38c6f1bd1fb3f8e4bd1d9221a35) e explicam o comportamento de espelhamento do DisplayLink Presenter na Ajuda (a50fbdc77d3f5c2f02b4ac779b7b8359c6371f9a). O CI desses commits ainda precisa passar. O DisplayLink Presenter deve ser tratado como espelhamento da tela do telefone, não como garantia de desktop independente em segundo monitor. Para espelhamento, a interface deve ser usada em paisagem.

Não há validação em aparelhos físicos. Não declarar que o desktop funciona em todos os modelos; classificar a compatibilidade por recursos reais do aparelho e adaptador.


## Atualização CI #81 — layout responsivo

O shell externo agora usa BoxWithConstraints para alternar entre layout padrão e compacto conforme largura/altura lógica. Em telas compactas, reduz rail lateral, padding, títulos e tipografia de conteúdo; simplifica o rodapé para evitar overflow horizontal. PageUp/PageDown e Ctrl+Setas navegam blocos; setas sem Ctrl permanecem para navegação de foco. CI #81 aprovado, artefato ID 15678487200, SHA-256 c78b1147e14ff097dc1c478f4f05f89981bde54952c334ef7defa71d53aa29d5. Validar em monitores reais 4:3/16:9, 720p/1080p.


## Atualização CI #87

CI #87 aprovado após retry de HTTP 429 transitório no Maven Central. Artefato ID 15678519720, SHA-256 4506ee952876eeedff04e44cabc616397dd27133545fcba5e1eba845d6500b9b. A associação de áudio local por música está incluída; a lista da biblioteca indica quantas faixas locais estão vinculadas. Teste de permissões SAF em aparelho real continua pendente.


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


### Gate CI #344 — 04/12/2026

O teste de cache real falhou por metadados incompletos na consulta PackageInfo (flag GET_ACTIVITIES omitida); produção compilou e manifesto registra Activity principal e Activity externa. Correção no commit 4470d19; CI #345 pendente. Não declarar suporte físico HDMI/USB-C com base em overlay display de emulador. Só enumerar display que o Android reportar e manter fallback Presentation/Activity já existente.

### CI #345 — 04/12/2026

CI #345 passou testes instrumentados de display secundário no emulador API35 e gerou APK. Isso confirma a lógica de display no ambiente virtual, não HDMI/USB-C em hardware. APK minSdk23 pelo build config; pacote contém ABIs arm64-v8a, armeabi-v7a, x86 e x86_64. Nenhum ensaio físico foi feito. Lote de InputManager em CI #347.