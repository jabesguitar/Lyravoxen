# Matriz de compatibilidade — vídeo externo Android

Atualizada em 03/12/2026. Esta matriz é um inventário de candidatos de teste, não uma promessa de compatibilidade do Lyravoxen.

## Estados de evidência

- **Documentado pelo fabricante:** existe documentação oficial para vídeo externo/HDMI/DisplayPort naquela família; ainda exige variante exata.
- **Desktop do sistema documentado:** existe suporte do Android/OEM para sessão desktop em versões/modelos específicos.
- **Detectado:** o Android expõe um display secundário válido para `DISPLAY_CATEGORY_PRESENTATION` no relatório de diagnóstico.
- **Testado fisicamente:** cabo/dock/monitor, reconexão, teclado/mouse e áudio foram testados no aparelho/firmware específico.
- **Não verificado:** sem documentação oficial suficiente ou sem teste.

Nenhum aparelho nesta matriz foi fisicamente homologado pelo Lyravoxen até esta data.

## Candidatos documentados

| Fabricante | Família/modelos candidatos | Evidência oficial disponível | O que ainda precisa ser confirmado |
|---|---|---|---|
| Samsung | Galaxy S8–S26, Galaxy Note8–Note20, Galaxy Z Fold/Fold2–Fold8; Z Flip7/8 em modelos específicos; Galaxy Tab compatíveis | Lista oficial Samsung DeX para cabo HDMI/DeX | SKU/variante, versão One UI, se o Android expõe display de Presentation ao app sem depender do DeX, hot-plug, teclado/mouse. Atenção às exceções FE e Flip citadas pelo fabricante |
| Google Pixel | Pixel 8 e posteriores; Pixel 8/9/10 nas famílias citadas no anúncio Android 16 QPR3 | Google documenta conexão cabeada USB-C DisplayPort/HDMI para Pixel 8+; Android 16 QPR3 documenta connected display desktop em aparelhos suportados | Versão exata de Android/QPR/OEM; distinguir espelhamento cabeado de desktop do sistema; verificar se o Lyravoxen recebe display secundário independente |
| Motorola | ThinkPhone; razr 40/2022/2023; edge 20/30/40 e Edge Plus listados em Ready For; moto g100/g200 e demais modelos citados na página Ready For | Motorola documenta Ready For/Smart Connect, cabos USB-C 3.1 com vídeo e experiência Mobile Desktop; também alerta que nem todo telefone suporta vídeo por USB-C | A lista Ready For não significa que cada SKU tenha HDMI físico; confirmar o manual da variante e o relatório real de display |
| DisplayLink (adaptador, não fabricante de telefone) | Docks/adaptadores com chip DisplayLink genuíno | Synaptics documenta Presenter Android, USB Host/OTG e limitações de display/energia | VID/PID, Presenter, compatibilidade do modelo Android, espelhamento vs desktop independente e carregamento simultâneo |

## Famílias sem confirmação geral

| Fabricante | Famílias a pesquisar | Status atual |
|---|---|---|
| Xiaomi / Redmi / POCO | **Xiaomi 15** (saída de vídeo cabeada documentada); Xiaomi 15T, Redmi Note 15/15 Pro+, Redmi 15C, POCO F7/F8 Pro/X7 (DP Alt Mode não suportado nas FAQs oficiais consultadas) | Evidência forte por SKU; não generalizar para toda a linha. USB-C 2.0/OTG não significa vídeo. Confirmar variante/região e comportamento Android/HyperOS |
| OPPO | Find X, Reno, A | Não verificado por modelo/variante |
| OnePlus | OnePlus numerado, Nord | Não verificado por modelo/variante |
| realme | GT, Number, Narzo | Não verificado por modelo/variante |
| Vivo / iQOO | X, V, T, iQOO | Não verificado por modelo/variante |
| Honor | Magic, Number, X | Não verificado por modelo/variante |
| Huawei | Mate, Pura/P, Nova | Não verificado por modelo/variante |
| Tecno / Infinix | Phantom, Camon, Zero, Note | Não verificado por modelo/variante |

## Como adicionar um aparelho

Para cada registro, usar o modelo comercial e o código de modelo/SKU exatos (ex.: variantes regionais), versão Android/firmware, evidência oficial, cabo/adaptador, monitor e resultados. Não agrupar variantes diferentes como um único resultado.

Campos obrigatórios no futuro inventário de teste:
- Fabricante, modelo, código de modelo e região.
- Versão Android, build/patch e firmware OEM.
- Tipo de porta e suporte documentado: DP Alt Mode, HDMI, MHL/SlimPort/MyDP, DisplayLink ou wireless.
- USB Host, VID/PID e nome do adaptador quando aplicável.
- Display IDs, categoria Presentation, resolução, densidade e refresh.
- Resultado de abrir/fechar Presentation, desconectar/reconectar, sleep/wake.
- Teclado (atalhos/foco), mouse (clique/scroll/arrasto) e áudio.
- Alimentação/PD e capacidade de carregar durante o uso.
- Evidência anexada e status final.

## Fontes oficiais

- Samsung DeX: https://www.samsung.com/us/apps/dex/
- Samsung compatibilidade e exceções: https://www.samsung.com/us/support/answer/ANS10001972/
- Google Pixel USB display: https://support.google.com/pixelphone/answer/2865484?hl=pt-BR
- Android 16 QPR3 connected display: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Motorola Ready For devices: https://help.motorola.com/hc/apps/readyfor/rf50/en-us/T1051332039.html
- Motorola Smart Connect displays: https://help.motorola.com/hc/apps/smartconnect/sc90/pt-br/CG1690333466.html
- Motorola cabo USB-C com vídeo e limitações: https://help.motorola.com/hc/apps/readyfor/rf30a/en-us/CG1140506955.html
- Synaptics DisplayLink Android: https://www.synaptics.com/products/displaylink-graphics/downloads/android
- Android DisplayManager: https://developer.android.com/reference/android/hardware/display/DisplayManager

## Regra de aprovação

A compatibilidade do Lyravoxen só muda para **testado fisicamente** depois que o próprio app gera o relatório, a tela desktop independente abre e sobrevive a reconexão, e mouse/teclado/áudio funcionam no modelo/firmware informado. DeX/Ready For/Mobile Desktop de terceiros servem como evidência de capacidade do hardware, não como prova de que o desktop Lyravoxen funciona.


## Adaptadores USB adicionais

| Tecnologia | Evidência | Limite | Status |
|---|---|---|---|
| Silicon Motion InstantView (SMI) | Manual oficial requer adaptador SMI, USB 3.0/3.1 Host, Android 8+ e permissão USB; app Android publica espelhamento até 1920×1080 e áudio USB | App Android documentado é mirror/clone, não Presentation independente do Lyravoxen; pode exigir OTG habilitado em alguns OEMs | Candidato de contingência/espelhamento, não homologado |

Fonte: https://www.siliconmotion.com/downloads/video/SMI_Android_InstantView_User_Manual.pdf e https://play.google.com/store/apps/details?id=com.siliconmotion.usbdisplay.SM77X


## Rota avançada: DisplayLink Direct 2.1.0 (Android sem root)

| Tecnologia | Evidência oficial | Requisitos | Status para Lyravoxen |
|---|---|---|---|
| DisplayLink Direct 2.1.0 | Suporte oficial Android não-rooted; app pode anexar USB via `UsbManager` e enviar buffers diretamente ao adaptador; SDK oferece múltiplos displays | Adaptador com chip DisplayLink; USB Host/OTG; ARM64 `arm64-v8a`; Android API 21+ segundo SDK; libusb >=1.0.27; USB 3.2 Gen 1 recomendado para resoluções maiores/múltiplos displays | Candidato prioritário para protótipo de desktop independente sem DP Alt Mode. Não integrado até confirmar licença/redistribuição/custo; não testado fisicamente |

**Atenção à diferença:** DisplayLink Presenter é espelhamento do sistema; DisplayLink Direct é SDK para a própria aplicação enviar pixels ao adaptador. O segundo é a rota que pode sustentar um desktop Lyravoxen independente. O core é proprietário/fechado; a licença limita uso/redistribuição a condições relacionadas a chips Synaptics. Exigir confirmação de uso em APK de produção antes de embutir binários.

Fontes: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/ · https://displaylink.github.io/displaylink-direct/introduction/key-features/ · https://github.com/DisplayLink/displaylink-direct/blob/main/LICENSE



## Alternativa open-source de legado

| Tecnologia | Hardware coberto | Licença/limite | Status |
|---|---|---|---|
| libdlo / udlfb | DisplayLink DL-120/DL-160/DL-125/DL-165/DL-195 (famílias DL-1x0/DL-1x5 USB2 antigas) | libdlo LGPL 2.1; udlfb GPL; código antigo, port Android 1.6 citado, sem suporte Android moderno pronto | Experimento de legado, não rota principal nem suporte universal |

Fontes: https://wiki.freedesktop.org/libdlo/ · https://dri.freedesktop.org/docs/drm/fb/udlfb.html


## Exemplos Xiaomi/Redmi/POCO confirmados por FAQ oficial (03/12/2026)

| Modelo exato | Saída de vídeo cabeada / DP Alt Mode | Interpretação |
|---|---|---|
| Xiaomi 15 | FAQ oficial confirma saída de vídeo cabeada para monitor/TV por HDMI ou USB-C para HDMI; especificação oficial lista USB 3.2 Gen1 | Candidato confirmado por fabricante para teste físico; ainda não homologado pelo Lyravoxen |
| Xiaomi 15T | FAQ oficial diz sem saída de vídeo cabeada e sem DP Alt Mode | Não usar dock HDMI comum; USB-C/OTG não resolve DP Alt Mode |
| POCO F8 Pro | FAQ oficial diz sem saída de vídeo cabeada e sem DP Alt Mode | Sem vídeo DP nativo documentado |
| POCO F7 | FAQ oficial diz sem saída de vídeo cabeada e sem DP Alt Mode | Sem vídeo DP nativo documentado |
| POCO X7 | FAQ oficial diz que não suporta vídeo via adaptador USB-C–HDMI | Sem vídeo DP nativo documentado |
| Redmi Note 15 Pro+ 5G | FAQ oficial diz USB 2.0/OTG, sem DP Alt Mode | USB Host/OTG pode ajudar em periféricos/DisplayLink Direct, mas não é saída HDMI nativa |
| Redmi Note 15 / Note 15 5G | FAQs oficiais dizem sem DP Alt Mode | Sem vídeo DP nativo documentado |
| Redmi 15C | FAQ oficial diz sem saída de vídeo cabeada e sem DP Alt Mode | Sem vídeo DP nativo documentado |
| Xiaomi Pad Mini | USB-C longo suporta DP 1.4/Alt Mode; USB-C curto não | Porta física específica importa; não extrapolar para telefones |

Fontes oficiais Xiaomi:
- Xiaomi 15 wired video: https://www.mi.com/global/support/faq/details/KA-544001/ · specs USB 3.2 Gen1: https://www.mi.com/global/product/xiaomi-15/specs/
- Xiaomi 15T sem DP Alt Mode: https://www.mi.com/global/support/faq/details/KA-607966/
- POCO F8 Pro sem DP Alt Mode: https://www.mi.com/global/support/faq/details/KA-628083/
- POCO F7 sem DP Alt Mode: https://www.mi.com/uk/support/faq/details/KA-577311/
- POCO X7 sem vídeo cabeado: https://www.mi.com/global/support/faq/details/KA-524826/
- Redmi Note 15 Pro+ sem DP Alt Mode: https://www.mi.com/global/support/faq/details/KA-651624/
- Redmi Note 15 sem DP Alt Mode: https://www.mi.com/uk/support/faq/details/KA-651629/
- Redmi 15C sem DP Alt Mode: https://www.mi.com/global/support/faq/details/KA-597672/
- Xiaomi Pad Mini portas DP diferentes: https://www.mi.com/uk/support/faq/details/KA-607905/


## Motorola — compatibilidade oficial Smart Connect Wired Display (03/12/2026)

A tabela oficial da Motorola separa explicitamente **Wired Display (USB-C)** de **Wireless Display (Miracast)**. Modelos listados com Wired Display:

- Edge+: 2020, 2022 e 2023.
- Edge 20 Pro.
- Edge 30 Fusion, Edge 30 Pro e Edge 30 Ultra.
- Edge 40 Pro.
- Edge 50 Pro e Edge 50 Ultra.
- Edge 2024.
- Razr 2022 e Razr Fold.
- moto g100 e moto g200 5G.
- Motorola Signature e ThinkPhone.

A mesma tabela lista como sem Wired Display (mas com wireless/Miracast em muitos casos) modelos como Edge 2021, Edge 2022, Edge 30, Edge 30 Neo, Edge 40/40 Neo, Edge 50/50 Fusion/50 Neo, Edge 60/60 Fusion/60 Neo/60 Pro/60 Stylus, Edge 70/70 Fusion/70 Fusion Plus, Edge 2025, Razr 2023/2024/40/50/60, ThinkPhone 25 e vários Moto G recentes. Isso demonstra que mesmo dentro da linha Edge/razr não se pode generalizar.

Fonte oficial: https://en-emea.support.motorola.com/app/answers/detail/a_id/160550/p/12121


## Samsung — exceções importantes na lista oficial (03/12/2026)

A página oficial Samsung Brasil/US confirma saída DeX por cabo/HDMI para séries Galaxy S8–S26, Note8–Note20, Fold/Z Fold2–Z Fold8, Z TriFold, Z Flip7/8, A90 5G e tablets compatíveis. Exceções explicitamente indicadas:
- Galaxy S26 FE não suporta DeX por cabo HDMI.
- Galaxy Z Flip7 FE não suporta DeX por HDMI nem wireless DeX.
- Z Flip de gerações anteriores não é compatível com DeX para TV/monitor.
- Galaxy Tab S9 FE, S9 FE+, Tab S10 FE/FE+, Tab S10 Lite e alguns modelos A não oferecem HDMI DeX; confirmar a tabela atual por modelo exato.
- DeX for PC foi descontinuado para aparelhos One UI 7/Android 15+, mas isso não significa que a saída de vídeo cabeada tenha sido removida.

Fontes oficiais: https://www.samsung.com/br/apps/samsung-dex/ · https://www.samsung.com/us/apps/dex/ · https://www.samsung.com/us/support/answer/ANS10001972/


## Google Pixel — saída cabeada oficial (03/12/2026)

- O suporte oficial Google confirma que Pixel 8 e posteriores podem conectar por cabo a monitor/TV usando DisplayPort ou HDMI para USB-C; inclui espelhamento e projeção de conteúdo.
- O Google Feature Drop de junho de 2024 lista Pixel 8, Pixel 8 Pro e Pixel 8a como dispositivos com wired video-out via USB-C DisplayPort.
- A documentação de suporte não garante, por si só, um desktop Android multiwindow. O Lyravoxen deve usar sua própria Presentation ou o desktop de tela conectada do Android quando disponível.
- Pixel 6/7 e anteriores não têm DP Alt Mode segundo as informações oficiais/comunitárias consultadas; não assumir que USB-C físico significa vídeo.

Fontes oficiais: https://support.google.com/pixelphone/answer/2865484?hl=pt-BR · https://store.google.com/au/magazine/pixel-feature-drop-june-2024?hl=en-GB


### Estado de validação — 04/12/2026

CI #344 foi executada em emulador API 35: 131/132 testes passaram; falha única de teste corrigida em 4470d19; CI #345 pendente. Não converter resultado de emulador em homologação dos Moto G32/G9/G7, Xiaomi Note 13 ou Samsung antigo. Próximo ensaio físico deve identificar modelo/Android e periféricos, e classificar suporte de saída de vídeo somente quando Android enumerar display real.

### APK #345 e entrada física — 04/12/2026

APK #345 passou CI e inclui quatro ABIs. MinSdk23 configurado. Testes do emulador API35: 132/132. Não equivalem a ensaio em Moto G32/G9/G7, Xiaomi Note 13 ou Samsung antigo. O monitor usa SOURCE_TOUCHPAD em API23+ e só informa externalidade em API29+; em versões anteriores o campo é desconhecido, não false.