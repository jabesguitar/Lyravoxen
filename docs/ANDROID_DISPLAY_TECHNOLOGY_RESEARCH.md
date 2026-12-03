# Pesquisa técnica — vídeo externo e desktop Android do Lyravoxen

Data da pesquisa: 03/12/2026  
Branch de trabalho: `feature/android-foundation`  
Escopo: Android; não alterar Windows nem `main`.

## Objetivo do produto

O Lyravoxen deve oferecer uma área de trabalho própria no monitor externo, com interface independente da tela do telefone, controles de letras/ao vivo/Bíblia/áudio e entrada por mouse/teclado. O caminho físico é prioridade. Rede local, TV Box e espelhamento são alternativas de contingência, não substitutos do desktop físico.

## Conclusão executiva

Não existe uma técnica puramente por software que force vídeo HDMI em todo telefone Android. A saída física depende do hardware/firmware do aparelho, do adaptador e do modo USB suportado. A estratégia correta é uma arquitetura de transporte por capacidades, mantendo uma única experiência desktop Lyravoxen:

1. **USB-C DisplayPort Alt Mode (preferencial):** caminho nativo de menor latência e melhor integração quando o modelo/variante realmente oferece saída DisplayPort. O app detecta o monitor secundário via Android `DisplayManager` e abre a própria `Presentation` do Lyravoxen. USB-C, USB Host ou USB 3.x isoladamente não provam DP Alt Mode.
2. **Desktop windowing do Android 16 QPR3 (complementar, não proprietário):** em aparelhos oficialmente compatíveis, o sistema pode iniciar uma sessão desktop real no monitor. O Lyravoxen deve ser adaptável a janelas, teclado e mouse, sem depender de APIs Samsung. Isso não substitui a experiência própria `Presentation` em aparelhos sem suporte de sistema.
3. **DisplayLink Presenter (fallback de espelhamento):** requer hardware DisplayLink genuíno, USB Host/OTG e app Presenter. A documentação de suporte descreve espelhamento; não equivale a um monitor independente controlado pela `Presentation` do Lyravoxen. A página atual da Synaptics indica um display até 1920x1080 e limitações de energia/carga; a listagem atual da Play Store pode exibir limites diferentes por versão. Não anunciar como desktop independente universal.
4. **DisplayLink Direct SDK 2.1.0 (16/11/2026) — rota avançada com grande potencial:** a documentação atual confirma integração Android **sem root** para apps de produção, usando `UsbManager` para pedir permissão USB, manter `UsbDeviceConnection` aberta e entregar o file descriptor ao SDK nativo via JNI. O SDK envia buffers de pixels diretamente ao hardware DisplayLink, sem driver de vídeo/compositor do host, e suporta múltiplos monitores. A plataforma Android documentada é ARM64 (`arm64-v8a`), API 21; requer `libusb >= 1.0.27`. É a alternativa mais promissora para criar um desktop Lyravoxen próprio em aparelhos sem DP Alt Mode, mas exige um renderer/framebuffer e roteamento de mouse/teclado próprios, pois o monitor Direct não se torna necessariamente um Android Display do sistema. **O core é proprietário/fechado** e a licença limita o uso a produtos que utilizem circuitos Synaptics e restringe redistribuição a binário conforme os termos. Não embutir no APK de produção até confirmar por escrito condições de uso, distribuição, finalidade e eventual custo com Synaptics. O sample Android Video Wall oficial exige Android 16/API36+ e usa NDK/CMake/ExoPlayer/OpenGL/AHardwareBuffer; o SDK base continua API21/ARM64, portanto não se deve elevar automaticamente o minSdk do Lyravoxen.
5. **MHL / SlimPort / MyDP:** apenas para modelos legados cuja documentação oficial confirme a tecnologia. Não inferir por micro-USB ou USB-C.
6. **Miracast/rede/TV Box:** alternativa quando não há caminho físico suportado; pode ter latência e depender de rede/receiver. Não deve ser promovida como substituta do modo desktop físico.

## Evidência técnica consultada

- Android `DisplayManager`: enumera displays e disponibiliza `DISPLAY_CATEGORY_PRESENTATION`; a API informa que os displays retornados por categoria são ordenados por preferência do sistema. Por isso, o controlador agora escolhe o primeiro display válido/ligado em vez de selecionar arbitrariamente o de maior resolução.
- Android `Presentation`: é uma janela em display secundário e pode ser encerrada automaticamente quando a elegibilidade muda ou o display desaparece. O sistema chama `onStop()`; o controlador agora limpa referência obsoleta e tenta recuperar a sessão quando apropriado.
- Android 16 QPR3: anúncio oficial do Android em 03/03/2026 informa disponibilidade geral de connected display em dispositivos compatíveis, com sessões desktop, janelas livres/maximizadas, taskbar e entrada teclado/mouse. O anúncio cita Pixel 8/9/10 e modelos Samsung compatíveis naquele momento; a disponibilidade depende de aparelho/atualização/OEM.
- DisplayLink Android: documentação Synaptics requer Android 5+, USB Host Mode, OTG e hardware DisplayLink; o suporte oficial descreve um display e limitações de resolução/energia. O artigo de suporte informa explicitamente o modo espelhado.
- DisplayLink Direct: SDK para renderizar diretamente em displays DisplayLink; Android arm64 é listado, mas o core é proprietário e fechado. A documentação Android 2.1.0 atual descreve explicitamente modo USB não-rooted para apps Play Store, usando `UsbManager`/FD via JNI. Porém, a licença pública das bibliotecas limita a seção 2(b) a configuração/teste de produtos que utilizem ICs Synaptics; o direito de uso contínuo como runtime de app público e a redistribuição em APK precisam de confirmação escrita.

## Decisões de arquitetura

- Manter `ExternalDesktopController` como adaptador da experiência desktop Lyravoxen para displays que o Android realmente expõe.
- Não criar heurística que anuncie DP Alt Mode com base em USB-C, USB Host, velocidade USB ou marca do fabricante.
- Escolher o primeiro display elegível na ordem de preferência fornecida pelo Android; em etapa futura, oferecer seletor de display se houver demanda real por múltiplos monitores.
- Tratar `Presentation.onStop()`, `onDisplayRemoved()` e mudanças de estado como eventos normais de ciclo de vida, com recuperação sem loop de reabertura quando o usuário fecha manualmente.
- Construir diagnóstico copiável para coletar modelo exato, versão Android, USB devices e displays detectados. O diagnóstico orienta; não prova sozinho a capacidade elétrica DP Alt Mode.
- Manter matriz de compatibilidade por modelo/variante/firmware com fontes oficiais e estado de teste: `não verificado`, `documentado`, `detectado pelo sistema`, `testado fisicamente`.
- A interface deve suportar 4:3 e 16:9, densidades diferentes, orientação, mouse, teclado, hot-plug e monitores de baixa resolução lógica.

## Matriz de rotas

| Rota | Saída física | Tela independente | Requisito central | Status para Lyravoxen |
|---|---|---|---|---|
| USB-C DP Alt Mode | Sim | Sim, via Presentation quando Android expõe display | Modelo/variante com DP Alt Mode | Principal; código base implementado, hardware pendente |
| Android 16 QPR3 connected display | Sim, em aparelhos compatíveis | Sessão desktop do sistema; app roda como janela adaptável | Android/OEM/aparelho compatível | Complementar; adaptar app e validar |
| DisplayLink Presenter | Sim | Normalmente espelhamento | DisplayLink genuíno + OTG/USB Host + Presenter | Fallback, não desktop independente |
| DisplayLink Direct | Sim | Renderização direta possível via SDK | Hardware DisplayLink + SDK proprietário + USB Host/OTG | Pesquisa; modo não-root documentado, mas uso runtime/redistribuição em produção depende de confirmação escrita da licença |
| MHL/SlimPort/MyDP | Em aparelhos específicos | Depende do caminho de display Android | Modelo legado explicitamente compatível | Baixa prioridade |
| Miracast / rede / TV Box | Sem fio/rede | Depende do receiver e do sistema | Receiver/rede | Contingência |

## Plano de validação

### Automatizável no CI
- Compilação Kotlin/Compose e recursos.
- JUnit para política de escolha de display, regras de compatibilidade, perfil de layout e serialização de estado.
- Verificação de que o ciclo de vida não reabre quando `manuallyHidden=true`.
- Verificação de que reconexão e mudança de estado não deixam referência de Presentation obsoleta.
- Geração do APK debug e upload do artefato.

### Exige aparelho/monitor reais
- Cabo USB-C com vídeo + dock HDMI/DP + alimentação PD.
- Hot-plug, unplug, troca de entrada, sleep/wake e reconexão.
- Resolução, densidade, 4:3, 16:9, 720p/1080p e refresh.
- Mouse, scroll, clique direito, teclado, foco e atalhos.
- Áudio, MediaSession, fila, retorno à tela do telefone e rotação.
- DisplayLink Presenter somente em hardware genuíno, medindo latência e verificando a limitação de espelhamento.
- Teste por modelo/variante; não extrapolar resultados de um modelo para toda a marca.

## Referências oficiais

- Android DisplayManager API: https://developer.android.com/reference/android/hardware/display/DisplayManager
- Android Presentation API: https://developer.android.com/reference/android/app/Presentation
- Android 16 QPR3 connected displays (03/03/2026): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Android desktop windowing: https://source.android.com/docs/core/display/desktop-windowing
- Synaptics DisplayLink for Android: https://www.synaptics.com/products/displaylink-graphics/downloads/android
- DisplayLink Android support / OTG / mirror mode: https://support.displaylink.com/knowledgebase/articles/557853-how-do-i-connect-my-displaylink-device-to-my-andro
- DisplayLink Direct SDK: https://github.com/DisplayLink/displaylink-direct
- DisplayLink Direct Android integration: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/

## Próxima ação de engenharia

1. Validar CI #109 para tratamento de `Presentation.onStop()`.
2. Validar CI #110 para seleção do display na ordem preferida do Android.
3. Adicionar testes unitários do controlador por meio de políticas puras testáveis (sem depender de hardware Android).
4. Revisar foco e entrada teclado/mouse no ComposeView externo.
5. Evoluir diagnóstico para identificar DisplayLink VID/PID de forma indicativa, sem confundir presença USB com compatibilidade de vídeo.
6. Implementar matriz de compatibilidade com fontes e evidência por modelo, não lista genérica por marca.
7. Só depois preparar campanha de teste físico por rotas e aparelhos reais.

**Não declarar HDMI/DP/DisplayLink universal, nem marcar o desktop físico como homologado sem testes reais.**


## Evidência oficial por família (não substitui matriz por SKU)

- **Samsung Galaxy:** a página oficial DeX mantém lista de famílias com HDMI/DeX e ressalvas explícitas para variantes FE/Flip. Isso é uma fonte útil para selecionar aparelhos de teste com saída física conhecida, mas o Lyravoxen não chamará APIs DeX nem dependerá dele. A presença de saída HDMI/DeX é evidência forte de capacidade de vídeo do hardware; a Presentation do Lyravoxen ainda precisa ser validada no modelo e versão Android. Referências: https://www.samsung.com/us/apps/dex/ e https://www.samsung.com/us/support/answer/ANS10001972/
- **Google Pixel:** o suporte oficial informa conexão cabeada com monitor para Pixel 8 e posteriores, usando display/cabo USB-C compatível com DisplayPort/HDMI, e descreve espelhamento e projeção de Google Slides. O anúncio Android 16 QPR3 também cita connected display desktop nos Pixel 8/9/10 suportados. Não confundir a função de espelhamento de tela descrita no artigo de suporte com a sessão desktop QPR3 do sistema; testar as duas condições no aparelho/versão. Referências: https://support.google.com/pixelphone/answer/2865484?hl=pt-BR e https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- **Motorola:** a documentação Ready For exige cabo USB-C com vídeo USB 3.1 ou USB-C–HDMI e descreve conexão sem fio separadamente via Miracast. Isso reforça que cabo e porta precisam ser explicitamente compatíveis com vídeo; não comprova suporte em toda a linha Motorola. Referência: https://help.motorola.com/hc/apps/readyfor/rf30a/en-us/CG1140506955.html

A pesquisa não encontrou base oficial suficiente para declarar suporte geral de DP Alt Mode para Xiaomi/Redmi/POCO, realme, OPPO, Vivo ou OnePlus. Esses fabricantes devem ser avaliados por modelo e variante com manual/ficha oficial e, depois, teste físico. Uma lista agregada de terceiros pode ajudar a levantar candidatos, mas não deve ser a fonte final de aprovação.


## Segunda família de adaptadores USB gráficos: Silicon Motion InstantView

A pesquisa encontrou uma segunda solução real além de DisplayLink: adaptadores/docks com chipset Silicon Motion (SMI) e o app Android InstantView. O manual oficial SMI requer adaptador SMI, USB 3.0/3.1 Host e Android 8.0+, com permissão USB ao conectar. A versão Android publica espelhamento em até 1920×1080; a página do Google Play também descreve espelhamento, áudio USB e uso com teclado/mouse/periféricos. Portanto, é uma rota USB adicional para aparelhos com USB Host, mas **não fornece o desktop independente do Lyravoxen** na implementação Android publicada. A opção extended display do site de produto da SMI não deve ser atribuída automaticamente ao app Android; o manual Android consultado descreve mirror/clone.

- Manual SMI Android InstantView: https://www.siliconmotion.com/downloads/video/SMI_Android_InstantView_User_Manual.pdf
- App SMI InstantView (SM770): https://play.google.com/store/apps/details?id=com.siliconmotion.usbdisplay.SM77X
- Produto SMI USB Display SoC: https://www.siliconmotion.com/products/USB-Display-Docking-SoC/detail
- A documentação do manual inclui instruções de OTG para alguns aparelhos OPPO; isso demonstra que pode haver configuração OEM necessária, mas não prova vídeo DP Alt Mode nem compatibilidade universal.

### Atualização da estratégia
- Adicionar SMI InstantView à lista de adaptadores USB candidatos para teste de contingência/espelhamento.
- Não implementar SMI no Lyravoxen sem SDK público/licença/documentação de integração própria; o app do fabricante é uma solução separada.
- Não classificar SMI/DisplayLink Presenter como rota de desktop independente. A rota principal segue DP Alt Mode + Presentation própria ou sessão connected-display do Android em aparelhos suportados.


## Android 17 e evolução do toolkit (pesquisa atualizada em 03/12/2026)

Android 17 (API 37) já está estável. O projeto ainda compila com `compileSdk=35`, `targetSdk=35`, AGP 8.7.3, Gradle 8.9 e Compose BOM 2024.12.01. A documentação oficial exige AGP 9.1.1 para API 37 e Gradle 9.3.1; portanto, não é seguro simplesmente trocar `compileSdk` sem atualizar a cadeia de build.

Decisão técnica para esta etapa:
- Manter `targetSdk=35` enquanto o desktop e o controle remoto LAN estão sendo estabilizados. Não ativar mudanças de comportamento do Android 17 antes de migrar e testar permissões.
- Preparar atualização separada de toolchain para API 37 (AGP 9.1.1+, Gradle 9.3.1+, Kotlin/Compose compatíveis), com build isolada e correção de regressões antes de integrar.
- Antes de elevar `targetSdk` para 37, migrar o acesso HTTP à rede local: Android 17 exige `ACCESS_LOCAL_NETWORK` runtime ou fluxo mediado pelo sistema para comunicação local. O cliente de controle remoto e o receptor web local precisam ser auditados; não atualizar target sem isso.
- Android 17 remove opt-out de orientação/redimensionamento em telas grandes para apps target 37. O Manifest atual já marca a Activity como `resizeableActivity=true`, mas a UI precisa ser testada em janela mínima, livre, maximizada, 4:3 e ultrawide.
- Android 17 amplia recursos de teclado/trackpad/mouse e recomenda Compose atualizado. A BOM estável mais recente consultada é `2026.11.01`; Compose UI/Foundation 1.13.1, Material3 1.5.0 e Material3 Adaptive 1.3.0. O projeto usa BOM `2024.12.01`, portanto está atrasado e deve ser atualizado em etapa própria, junto com Kotlin/AGP, não no mesmo patch do ciclo de vida do monitor.

Fontes oficiais:
- Android 17 SDK setup e requisito AGP 9.1.1/API 37: https://developer.android.com/about/versions/17/setup-sdk
- Android 17 comportamento/resizability e local network: https://android-developers.googleblog.com/2026/06/Android-17.html
- Matriz AGP/Gradle/API: https://developer.android.com/build/releases/about-agp
- Compose BOM atual: https://developer.android.com/develop/ui/compose/bom
- Versões estáveis AndroidX: https://developer.android.com/jetpack/androidx/versions/stable-channel
- Material3 Adaptive: https://developer.android.com/jetpack/androidx/releases/compose-material3-adaptive
- Android 16 QPR3 connected display: https://android-developers.googleblog.com/2026/03/android-devices-extend-seamlessly-to.html

## Princípios de evolução

- A base principal é app-owned desktop via `Presentation` em display físico independente quando o Android expõe esse display; em Android 16/17 connected display, o Lyravoxen também deve funcionar como Activity adaptável na sessão desktop do sistema.
- Não depender de APIs proprietárias Samsung DeX/Ready For. A documentação dos fabricantes é usada apenas para encontrar candidatos físicos e confirmar capacidade de vídeo do modelo.
- Não prometer saída de vídeo em USB-C comum. A porta, o controlador, o firmware, o cabo/dock e o monitor têm que suportar o transporte.
- Para hardware sem DP Alt Mode, os apps DisplayLink Presenter e SMI InstantView são opções de espelhamento por USB; não entregam por si só um monitor independente controlado pelo Lyravoxen.


## Correção importante da pesquisa DisplayLink Direct (03/12/2026)

A avaliação anterior deste documento ficou desatualizada porque a versão consultada antes da 2.1.0 não oferecia integração USB Android sem root. A release 2.1.0, publicada em 16/11/2026, alterou isso: as notas oficiais listam suporte a Android não-rooted e adicionam um APK sample de vídeo. A documentação oficial atual descreve explicitamente o fluxo `UsbManager` → permissão USB → `openDevice()` → file descriptor → `dlsdk_usb_attach_device()`, sem root. Também documenta ARM64, API Android 21, libusb >=1.0.27, frame buffers, múltiplos displays e acesso a EDID. O sample Android usa API 35, Gradle 9.8.2, AGP 9.5.0, JDK 21 e pipeline ExoPlayer/SurfaceTexture/OpenGL/AHardwareBuffer.

Fontes primárias atualizadas:
- Android non-rooted integration: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/
- Direct output / multi-display / frame submission: https://displaylink.github.io/displaylink-direct/introduction/key-features/
- Supported Android platform ARM64: https://displaylink.github.io/displaylink-direct/introduction/supported-platforms/
- Device/USB bandwidth requirements: https://displaylink.github.io/displaylink-direct/requirements/device-requirements/ e https://displaylink.github.io/displaylink-direct/requirements/host-requirements/
- Release notes 2.1.0: https://github.com/DisplayLink/displaylink-direct/blob/main/ReleaseNotes.txt
- License: https://github.com/DisplayLink/displaylink-direct/blob/main/LICENSE
- Android sample architecture: https://github.com/DisplayLink/displaylink-direct/tree/main/samples/android-video

**Nova prioridade de investigação:** preparar um protótipo isolado DisplayLink Direct no Lyravoxen, sem mexer na rota DP Alt Mode/Presentation, depois de esclarecer a licença. O protótipo deve primeiro renderizar uma imagem estática, depois uma UI com atualização de texto e por fim encaminhar mouse/teclado. Não prometer compatibilidade universal: depende de adaptador DisplayLink genuíno, USB Host/OTG, ARM64, energia e largura de banda. USB 3.2 Gen 1 é recomendado para alta resolução/múltiplos monitores; USB 2.0 é mínimo para modo básico.


## Arquitetura proposta do protótipo DisplayLink Direct (sem integrar binários ainda)

O fluxo oficial permite um protótipo incremental sem alterar o caminho `Presentation`:

1. **Descoberta USB Kotlin:** observar `UsbManager.deviceList`, filtrar VID DisplayLink `0x17E9` como indício, pedir `UsbManager.requestPermission()` e abrir `UsbDeviceConnection`. Manter a conexão aberta enquanto o SDK possuir o file descriptor.
2. **Inicialização JNI/C++:** carregar `libdlsdk.so` e `libusb-1.0.so`; chamar `dlsdk_initialise_with_config()` com `DLSDK_CONFIG_FLAG_EXTERNAL_USB_DEVICES`; converter `UsbDevice.getDeviceName()` em bus/address e anexar com `dlsdk_usb_attach_device()`.
3. **Descoberta de monitor:** aguardar `DLSDK_HOTPLUG_EVENT_DEVICE_ARRIVED`, enumerar displays, consultar EDID e modos suportados, escolher um modo conservador (720p/1080p conforme USB/banda) e ligar o monitor.
4. **Render inicial:** enviar um framebuffer estático XRGB/XBGR. O SDK aceita buffer de pixels, stride e dirty rectangles; recomenda alinhamento de 64 bytes. `dlsdk_display_show()` não bloqueia; usar `dlsdk_display_wait_on_show()` e tratar `DLSDK_BUSY` descartando frame antigo/reduzindo atualizações.
5. **UI dinâmica:** renderizar a interface Lyravoxen em uma superfície própria e produzir bitmap/framebuffer. Começar com imagem estática e texto/lyrics de baixa frequência; só depois experimentar OpenGL/AHardwareBuffer para reduzir cópias e permitir vídeo.
6. **Entrada:** o monitor Direct não é necessariamente enumerado pelo Android como Display. Portanto, o SDK não entrega automaticamente janela Android, cursor nem eventos de teclado. Capturar teclado/mouse HID recebidos pelo app ou criar um modo de trackpad no telefone; mapear coordenadas para a área externa e desenhar cursor no framebuffer. Validar com dock/hub real antes de prometer mouse externo.
7. **Desconexão:** em `ACTION_USB_DEVICE_DETACHED` ou evento de hotplug, chamar `dlsdk_usb_detach_device()` antes de fechar `UsbDeviceConnection`; invalidar handles e recuperar a sessão sem travar a UI.
8. **Firmware:** a configuração pode desativar atualização automática; verificar compatibilidade de firmware e não iniciar atualização sem informar/confirmar o usuário.

### Estratégia de desempenho para telefones modestos

- Primeira prova: um monitor 1280×720, 30 Hz ou menos, XRGB, UI de baixa movimentação e atualização apenas quando o conteúdo mudar.
- Segundo perfil: 1920×1080/30–60 Hz conforme capacidade medida, USB 3.2 Gen1 preferido. USB 2.0 é requisito mínimo para um monitor básico, mas a taxa/resolução pode ser limitada.
- Um framebuffer XRGB 1920×1080 ocupa aproximadamente 8,3 MB; três buffers ocupam cerca de 24,9 MB antes de buffers internos/encoder. Para hardware antigo, iniciar com um ou dois buffers e 720p; só aumentar após medir memória, CPU, latência e estabilidade.
- A amostra oficial usa AHardwareBuffer/OpenGL ES/SurfaceTexture para evitar cópia `glReadPixels`; o Lyravoxen pode começar com bitmap/CPU para UI textual e otimizar depois, mas não deve usar software render contínuo de vídeo em aparelho modesto.

Fontes primárias: API frame/show/hotplug/USB attach-detach https://displaylink.github.io/displaylink-direct/api-reference/api-documentation/ ; sample Android e pipeline https://github.com/DisplayLink/displaylink-direct/tree/main/samples/android-video ; requisitos host https://displaylink.github.io/displaylink-direct/requirements/host-requirements/ .


## Alternativa open-source de legado: libdlo / udlfb

A Synaptics também aponta código aberto comunitário para chips DisplayLink antigos:
- `libdlo` é uma biblioteca LGPL 2.1, com suporte documentado a DL-120/DL-160 (DL-1x0) e DL-125/DL-165/DL-195 (DL-1x5); a wiki menciona um port Android 1.6 antigo.
- `udlfb/udl` é um driver Linux GPL para a geração USB 2.0; não é um driver Android moderno pronto.
- Essa via poderia ser estudada para docks USB 2.0 muito antigos, mas exige portar libusb/protocolo e respeitar LGPL/GPL; não cobre a família moderna completa e não é recomendada como rota principal.

Fonte: https://wiki.freedesktop.org/libdlo/ e https://dri.freedesktop.org/docs/drm/fb/udlfb.html

## Ajuste dos requisitos do sample oficial DisplayLink Direct

A documentação atual do sample Android Video Wall exige dispositivo ARM64 com USB Host e Android 16/API 36 ou superior. Isso é requisito do sample de referência, não do núcleo SDK: a página de integração declara ABI `arm64-v8a` e API `android-21` para o SDK base. O Lyravoxen pode manter minSdk23 se implementar seu próprio renderer sem depender de APIs recentes do sample, mas isso precisa ser testado e não deve ser presumido.

Fonte: https://displaylink.github.io/displaylink-direct/code-samples/android-video-wall/ e https://displaylink.github.io/displaylink-direct/getting-started/installation-android/

## Risco comercial da rota Direct

O blog corporativo Synaptics de 24/11/2026 posiciona o uso de DisplayLink Direct para handset/extended desktop como solução enterprise e orienta contato com Sales. Isso reforça que a licença pública do repositório não basta para concluir que há direito gratuito de distribuir um app de produção. A decisão de integração continua bloqueada até confirmação escrita sobre uso em produção, distribuição de APK e custo/royalties.

Fonte: https://www.synaptics.com/company/blog/displaylink-direct-control-what-every-display-shows-straight-from-your-application


## Distinção essencial: suporte técnico não é autorização jurídica (03/12/2026)

A documentação técnica atual confirma que DisplayLink Direct 2.1.0 possui modo Android não-rooted para aplicações distribuídas em dispositivos de consumo: o app pede permissão com `UsbManager`, abre `UsbDeviceConnection` e entrega o file descriptor ao SDK. O SDK base declara ARM64/API21; o sample Android Video Wall exige Android 16/API36+.

Entretanto, o repositório declara as bibliotecas centrais proprietárias/fechadas. O LICENSE permite uso das bibliotecas para configuração/teste de produtos que utilizem ICs Synaptics e redistribuição em código objeto apenas nos termos e para uso com esses ICs. A documentação de integração e o texto da licença não são suficientemente claros para concluir que um app como Lyravoxen pode usar o SDK como motor de vídeo em produção e redistribuir os binários em APK público. Portanto:
- Não baixar/embutir binários de produção ainda.
- Solicitar confirmação escrita da Synaptics sobre uso runtime, redistribuição e custos/royalties.
- Manter DisplayLink Direct como rota técnica promissora, mas juridicamente bloqueada até resposta.

Fontes primárias:
- Android non-rooted mode/API21: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/
- Sample Android API36+: https://github.com/DisplayLink/displaylink-direct/tree/main/samples/android-video
- Core libraries proprietary/closed-source: https://github.com/DisplayLink/displaylink-direct#readme
- LICENSE, especialmente seções 2(b), 2(c), 4(d), 7 e 14: https://github.com/DisplayLink/displaylink-direct/blob/main/LICENSE


**Correção de versão:** o sample Android Video Wall oficial exige Android 16/API36+, não API35. O SDK base continua documentado para API21/ARM64. A revisão jurídica foi detalhada em `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.


## Pesquisa complementar — connected displays e entrada desktop (03/12/2026)

Fontes oficiais Android:
- Connected displays: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays
- Android 16 QPR3 connected display: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Display secundário simulado: https://source.android.com/docs/core/display/multi_display/testing-dev-environment
- Input compatibility Compose: https://developer.android.com/develop/ui/compose/touch-input/input-compatibility-on-large-screens

### Conclusões
1. Android 16 QPR3 oferece desktop windowing/connected display em aparelhos suportados, com janelas livres/maximizadas e mouse/teclado. É capacidade do sistema/OEM em modelos selecionados, não universal e não deve ser confundida com a Presentation própria do Lyravoxen nem com suporte físico em qualquer USB-C.
2. O app não deve presumir que Display/configuração permaneça constante: resolução, refresh e densidade podem mudar. Deve consultar métricas dinamicamente, usar dp e preservar/restaurar estado quando Activity for movida/recriada.
3. Em Compose, Button/clickable geralmente participa da navegação por teclado; componentes customizados precisam de foco explícito e grupos de foco em estruturas complexas. Testar interface sem mouse, incluindo Tab/setas/Enter.
4. Homologação desktop precisa cobrir clique direito/context menu, hover/cursor, scroll de roda/trackpad e drag-and-drop. Clique primário isolado não aprova entrada desktop completa.
5. AOSP documenta display secundário simulado como método rápido para testar multi-display. Isso testa UI/Presentation, mas não comprova DP Alt Mode, HDMI, dock ou compatibilidade elétrica.

### Validação incremental
- Adicionar etapa SIMULATED DISPLAY antes da homologação de cabo: ativar Force desktop mode nas opções do desenvolvedor, reiniciar se solicitado, criar display simulado e interagir com mouse/teclado.
- Separar resultados: UI em display simulado; Presentation em display secundário; teste físico DP/HDMI por SKU; transporte USB gráfico apenas se autorizado.
- Próxima auditoria de código: foco visível/Tab/setas, clique direito, hover, drag-and-drop, scroll e revalidação de configuração/densidade.

Esta pesquisa não altera a matriz de compatibilidade por SKU nem prova saída física em qualquer aparelho. Nenhum teste físico foi realizado.


## Compose, arquitetura adaptativa e ciclo de atualização (pesquisa 03/12/2026)

### Estado observado no repositório
- Compose BOM: `2024.12.01`.
- Android Gradle Plugin: `8.7.3`; Kotlin/Compose compiler plugin: `2.0.21`; Gradle CI: `8.9`; compileSdk/targetSdk: `35`; minSdk: `23`.

### Tecnologia oficial consultada
- Guia oficial recomenda Compose BOM `2026.11.01`; releases listam Compose Foundation/UI/Runtime `1.13.1` e Material 3 `1.5.0` estáveis em 02/12/2026.
- Material 3 Adaptive estável `1.3.0`; linha `1.4.0-alpha` continua prévia.
- Google organiza qualidade adaptativa em Tier 3 (ready), Tier 2 (optimized) e Tier 1 (differentiated). Desktop diferenciado inclui painéis configuráveis, scrollbar, hover parity, menus desktop e fullscreen.

### Decisão técnica
Não atualizar Compose BOM isoladamente ainda. Fazer trilha de modernização em etapa isolada, verificando matriz Kotlin/Compose compiler, AGP, Gradle/JDK e SDK; atualizar em conjunto testável e executar JUnit, lint, instrumented tests e APK antes de promover. Workspace próprio via Presentation deve continuar funcionando em versões Android anteriores quando possível; connected display/desktop windowing nativo é capacidade complementar do sistema, não pré-requisito do produto.

Fontes: https://developer.android.com/develop/ui/compose/setup-compose-dependencies-and-compiler ; https://developer.android.com/jetpack/androidx/releases/compose ; https://developer.android.com/jetpack/androidx/releases/compose-material3-adaptive ; https://developer.android.com/docs/quality-guidelines/adaptive-app-quality ; https://developer.android.com/guide/topics/large-screens/tier-1-overview


## Roteamento de displays: descoberta de arquitetura (03/12/2026)

A referência oficial de `android.app.Presentation` recomenda considerar o `MediaRouter` para escolher o display preferido. O MediaRouter acompanha rotas de áudio/vídeo e emite `onRoutePresentationDisplayChanged` quando o display recomendado aparece, é removido ou muda propriedades, inclusive tamanho. A documentação também explica que o display preferido pode mudar mesmo sem troca da rota selecionada.

### Comparação com a implementação atual
- Atual: `DisplayManager.DISPLAY_CATEGORY_PRESENTATION` + preservação da ordem do Android + política pura de validade/estado/preferência.
- Candidato: consultar a rota de vídeo selecionada por `MediaRouter`, obter `RouteInfo.getPresentationDisplay()` e reagir a `onRoutePresentationDisplayChanged`.
- Estratégia recomendada para teste: MediaRouter como fonte preferencial quando retorna display válido; manter DisplayManager como fallback para displays externos enumerados que não estejam associados a uma rota utilizável. Não remover o fallback antes de validar HDMI cabeado, display simulado e rota sem apresentação.
- AndroidX MediaRouter 1.9.0 estável em 18/11/2026, mas seu minSdk padrão subiu para 24; o app atual declara minSdk 23. Não adicionar essa dependência sem decisão explícita de elevar minSdk. O API framework `android.media.MediaRouter` é alternativa sem dependência AndroidX e deve ser avaliada com cuidado por ser legado/depreciado.

### Decisão
Registrar MediaRouter como experimento de arquitetura para a próxima etapa, sem substituir ainda a política DisplayManager já aprovada. Criar testes de seleção/fallback e hot-plug antes de alterar o controller. Preservar minSdk 23 nesta etapa.

Fontes oficiais: https://developer.android.com/reference/android/app/Presentation ; https://developer.android.com/reference/androidx/mediarouter/media/MediaRouter.Callback ; https://developer.android.com/jetpack/androidx/releases/mediarouter

## Limite físico do USB-C

USB-C descreve o conector; vídeo por cabo depende de suporte DisplayPort Alt Mode/USB4 no dispositivo-fonte e no caminho de conexão. A VESA explica que DP Alt Mode reaproveita os pinos/ligações de alta velocidade do Type-C e que a presença do conector, por si só, não significa suporte de vídeo. O Android USB Host API permite enumerar e comunicar com periféricos USB; não cria por software os sinais DisplayPort nas lanes físicas. Portanto, USB Host e DP Alt Mode são capacidades distintas e devem ter evidências e testes separados.

Fontes: https://www.displayport.org/faq/ ; https://www.displayport.org/displayport-over-usb-c/ ; https://developer.android.com/develop/connectivity/usb/host


## Matriz proposta e aplicada no build #141

| Componente | Antes | Build #141 | Observação |
|---|---:|---:|---|
| AGP | 8.7.3 | 8.13.2 | Suporte a API 36; patch R8 com suporte Kotlin 2.3 |
| Kotlin + Compose compiler | 2.0.21 | 2.3.0 | KGP 2.3.0 compatível com Gradle 8.13 e AGP 8.13.x |
| Gradle CI | 8.9 | 8.13 | Mínimo requerido pelo AGP 8.13 |
| compileSdk | 35 | 36 | Compilar contra API 36 |
| targetSdk | 35 | 35 | Mantido para separar mudanças de toolchain de mudanças de comportamento Android |
| minSdk | 23 | 23 | Mantido para não excluir aparelhos Android antigos |
| Compose BOM | 2024.12.01 | 2026.11.01 | BOM oficial atual consultado; linhas estáveis recentes de Compose |

O build #141 é experimento controlado. A promoção depende de CI completo, relatórios JUnit e APK instalável. Se a migração gerar incompatibilidade, reverter apenas os arquivos de toolchain e retomar a migração em etapas menores.

Fontes: https://developer.android.com/build/releases/agp-8-13-0-release-notes ; https://kotlinlang.org/docs/whatsnew23.html ; https://kotlinlang.org/docs/gradle-configure-project.html ; https://developer.android.com/develop/ui/compose/setup-compose-dependencies-and-compiler


## Resultado de teste do build #140 e falha do build #141

- Build #140: 30 testes JUnit, zero falhas/erros/ignorados; atalhos Ctrl+1–5 aprovados no CI.
- Build #141: falha na configuração por remoção do DSL antigo `kotlinOptions.jvmTarget` no Kotlin 2.3; correção para `compilerOptions.jvmTarget` aplicada e submetida ao build #142.
- A modernização ainda não foi aprovada. O toolchain só será considerado atualizado após compilação, testes e APK completos.


## Ajuste da matriz Android após AAR metadata (03/12/2026)

Build #142 comprovou no CI que Compose BOM `2026.11.01` resolve Compose Material3 `1.5.0`, Compose UI/Foundation `1.13.0` e Core KTX `1.19.0`, que exigem compileSdk 37 e AGP 9.1.0+. Portanto AGP 8.13.2 + compileSdk36 não são suficientes para esta linha de dependências.

Nova matriz testada em #143:
- AGP `9.1.1` (suporta API37.0; requer Gradle9.3.1/JDK17).
- Gradle `9.3.1`.
- Kotlin/Compose compiler `2.5.0` (compatível com AGP9.1.1 e Gradle9.3.1).
- Kotlin integrado do AGP9; removido plugin `org.jetbrains.kotlin.android`; plugin Compose permanece na mesma versão Kotlin.
- compileSdk `37`; targetSdk `35`; minSdk `23`.
- Compose BOM `2026.11.01`.

A migração para Kotlin integrado segue a documentação oficial. Build #143 ainda precisa passar CI completo, testes e APK antes de ser considerada concluída.

Fontes: https://developer.android.com/build/releases/agp-9-1-0-release-notes ; https://developer.android.com/build/migrate-to-built-in-kotlin ; https://kotlinlang.org/docs/whatsnew25.html ; https://kotlinlang.org/docs/gradle-configure-project.html


## Decisão de compatibilidade Android 23 — Compose BOM

Build #144 confirmou que Compose Material3 1.5.0 inclui material3-ripple 1.5.0, cujo Manifest declara minSdk 24. Não elevaremos minSdk sem autorização, nem usaremos tools:overrideLibrary. A documentação oficial do Compose BOM recomenda 2026.09.00 e o mapeamento oficial associa Material3 1.4.0/Compose 1.12.1. O build #145 valida essa linha, mantendo minSdk23, targetSdk35 e toolchain AGP9.1.1/Gradle9.3.1/Kotlin2.5.0/compileSdk37.

Fontes: https://developer.android.com/develop/ui/compose/bom ; https://developer.android.com/develop/ui/compose/bom/bom-mapping ; https://developer.android.com/jetpack/androidx/releases/compose-material3


---

## Revisão de repositórios open source para desktop Android — 03/12/2026

A pesquisa encontrou projetos úteis como referência, mas nenhum deve ser copiado sem revisão de arquitetura, versão mínima e licença.

### 1. Taskbar — referência recomendada para UX de desktop
- Repositório: https://github.com/farmerbb/Taskbar
- Licença identificada no GitHub: Apache-2.0.
- Projeto público maduro, com menu iniciar, bandeja de apps recentes, favoritos, teclado/mouse e suporte ao desktop mode Android em dispositivos compatíveis.
- Uso recomendado: estudar padrões de interação de mouse/teclado, foco, atalhos, menu contextual e navegação desktop.
- Limite: Taskbar usa o desktop mode fornecido pelo Android em aparelhos compatíveis; não resolve saída física em aparelhos sem vídeo nem substitui o workspace Presentation próprio do Lyravoxen.
- Decisão: referência de UX; não adicionar como dependência de runtime.

### 2. MagicDesk — referência avançada, não base do app
- Repositório: https://github.com/mekhontsev/magicdesk
- Licença identificada: GPL-3.0.
- Projeto avançado de desktop Android multi-janela, com X11/Wayland, janelas, launcher, áudio, clipboard e integração com ambientes Linux.
- Requisitos declarados: Android 14+ para APK; desktop gerenciado Android 15+; algumas funções dependem de Shizuku ou root, embora outros recursos possam operar sem eles.
- Uso recomendado: estudar UX de gerenciamento de janelas, atalhos, foco, organização de áreas de trabalho e fronteiras de privilégios.
- Limite: Android 14+ conflita com a meta de compatibilidade do Lyravoxen desde API 23; GPL-3.0 e dependências privilegiadas exigem avaliação jurídica/técnica antes de qualquer incorporação.
- Decisão: não usar como base nem adicionar Shizuku/root como requisito.

### 3. OpenDisplay Android — não atende ao sentido principal do projeto
- Repositório: https://github.com/josepacelli/opendisplay-android
- É um cliente para usar um telefone/tablet Android como monitor secundário de um Mac/PC, com streaming H.264 por Wi-Fi/USB.
- Uso possível: referência de transporte de vídeo/latência e UI adaptativa; não serve como base do desktop Lyravoxen que roda no telefone e exibe sua própria interface em monitor externo.
- Decisão: não integrar ao fluxo principal.

### Diretriz técnica consolidada
- Manter shell e estado do Lyravoxen próprios em Compose + Presentation/DisplayManager, sem depender de APIs ocultas, root ou Shizuku.
- Em Android 16 QPR3 e aparelhos compatíveis, adaptar a Activity para desktop windowing do sistema e permitir janelas/redimensionamento; essa capacidade é complementar, não requisito universal.
- Usar Taskbar como referência de ergonomia de desktop e MagicDesk como leitura de arquitetura avançada; não importar código até auditar dependências/licenças e compatibilidade com minSdk 23.
- Não sacrificar aparelhos modestos para adotar recursos de Android 14/15/16 que podem ser opcionais.

### Fontes consultadas
- Android connected displays (03/03/2026): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Android Presentation: https://developer.android.com/reference/android/app/Presentation
- Android DisplayManager: https://developer.android.com/reference/android/hardware/display/DisplayManager
- Taskbar (Apache-2.0): https://github.com/farmerbb/Taskbar
- MagicDesk (GPL-3.0): https://github.com/mekhontsev/magicdesk
- OpenDisplay Android: https://github.com/josepacelli/opendisplay-android


## Pesquisa complementar — desktop Android e toolchain (03/12/2026)

### Connected displays e DeX

- Android 16 QPR3 disponibiliza connected-display desktop windowing em dispositivos compatíveis; o sistema oferece janelas redimensionáveis e suporte a mouse/teclado. Manter a Activity adaptável, resizável e sem orientação fixa.
- A MainActivity já declara `resizeableActivity=true` e `screenOrientation=unspecified`.
- Presentation/DisplayManager é a saída secundária de letras/projeção; não substitui o desktop windowing nativo do sistema.
- Android 17 adiciona per-display desktop windowing em displays elegíveis. Não usar APIs ocultas para contornar elegibilidade do sistema.
- Emulador com display simulado é útil para testar Presentation, mas não comprova compatibilidade com cabo HDMI/DP Alt Mode, dock, Samsung DeX ou periféricos reais.
- Jetpack WindowManager 1.5.1 é biblioteca oficial para form factors e multi-window; sua origem é foldables, então só adotar se métricas/adaptação de janela realmente precisarem dela. DisplayManager e APIs públicas continuam sendo a base de múltiplos displays.
- Próximos testes: teclado/foco/atalhos, mouse/hover/scroll, hot-plug, troca de densidade/rotação, sleep/wake, displays múltiplos e retomada do player.

### D8/R8 e Kotlin 2.5.0

- Os builds instrumentados mostram warnings de parsing/rewrite de Kotlin metadata 2.5.0 com R8 9.1.31 (AGP 9.1.1). Não impediram a compilação, mas merecem avaliação antes de release/minificação.
- A tabela oficial Android atualmente documenta suporte até Kotlin 2.4 e R8 9.1.29; o R8 upstream tem atualização de kotlin-metadata-jvm 2.4.0 descrita como suporte a Kotlin 2.5. Avaliar AGP 9.2.x + Gradle 9.4.1 em branch/commit isolado e executar toda a matriz antes de alterar a toolchain atual.
- Não modificar AGP/Gradle apenas para remover warnings enquanto a execução #230 ainda está em validação.

### Fontes oficiais
- Connected displays (Android 16 QPR3): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Android desktop windowing / multi-display: https://source.android.com/docs/core/display/desktop-windowing
- Teste de displays simulados e físicos: https://source.android.com/docs/core/display/multi_display/testing-dev-environment
- Jetpack WindowManager 1.5.1: https://developer.android.com/jetpack/androidx/releases/window
- Compose teclado e mouse: https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose
- Kotlin/D8/R8 compatibility: https://developer.android.com/build/kotlin-support
- Kotlin 2.5.0 release: https://kotlinlang.org/docs/whatsnew25.html
