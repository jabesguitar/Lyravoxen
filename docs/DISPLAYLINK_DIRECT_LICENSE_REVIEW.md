# DisplayLink Direct 2.1.0 — revisão de licença e decisão de integração

Data: 03/12/2026  
Projeto: Lyravoxen Android  
Status: pesquisa concluída; integração de binários bloqueada até confirmação de uso/distribuição.

## Por que esta tecnologia é importante

A versão 2.1.0 do DisplayLink Direct, publicada em 16/11/2026, documenta integração Android sem root por `UsbManager`, JNI e libusb. O SDK envia buffers diretamente a monitores ligados a adaptadores DisplayLink, sem depender de DP Alt Mode nem de o Android enumerar o monitor como Display do sistema. É a rota mais promissora pesquisada para desktop próprio em celulares ARM64 com USB Host/OTG, mesmo quando não têm saída DP Alt Mode.

## Fatos técnicos confirmados

- Android não-rooted: suportado pela documentação atual.
- API/ABI do SDK: Android API 21+, `arm64-v8a`.
- Dependência: libusb >= 1.0.27.
- USB: USB 2.0 é mínimo para modo básico; USB 3.2 Gen 1 é recomendado para maior resolução/múltiplos displays.
- Integração: `UsbManager` pede permissão, `openDevice()` fornece FD, `dlsdk_usb_attach_device()` anexa; a conexão deve permanecer aberta até detach.
- Saída: buffers XRGB/XBGR, stride, dirty rectangles, EDID, modos, hotplug, power on/off e múltiplos monitores.
- Entrada: o display Direct não é necessariamente um Android Display; mouse/teclado e cursor precisam de integração própria no Lyravoxen.
- Sample Android oficial: Android 15/API35, AGP 9.5, Gradle 9.8.2, JDK21, ExoPlayer, SurfaceTexture, OpenGL ES e AHardwareBuffer. O SDK base aceita API21; não é obrigatório elevar o minSdk do app se implementarmos um pipeline próprio e testarmos as APIs usadas.

## Termos do LICENSE do repositório DisplayLink Direct

O arquivo LICENSE publicado no repositório é um End-User Software Library License da Synaptics. Pontos relevantes para análise:

- Seção 1: acessar/usar/baixar/instalar as bibliotecas significa aceitar o contrato.
- Seção 2(a): direito limitado de instalar as bibliotecas.
- Seção 2(b): uso descrito como exclusivamente para configuração e/ou testes de produtos do usuário que utilizem circuitos integrados Synaptics.
- Seção 2(c): cópia/redistribuição de bibliotecas em código objeto somente de acordo com o contrato e para uso com circuitos Synaptics.
- Seção 4(d): proíbe distribuir/publicar cópias fora do que o contrato permite.
- Seção 4(f): proíbe usar as bibliotecas para desenvolver/aperfeiçoar produto que concorra com produto Synaptics.
- Seção 7: fornecido "AS IS", sem garantias.
- Seção 10: licença pode terminar por descumprimento; exige cessar uso e destruir cópias após término.

O contrato não apresenta nesta cópia uma tabela de preço ou royalty explícito. Isso **não prova que o uso comercial/produção seja gratuito**. A seção 2(b) também precisa ser interpretada em conjunto com a documentação que chama o modo não-rooted de adequado a apps de produção. Não assumir que a licença de avaliação/teste autoriza distribuição pública do APK.

## Perguntas que precisam de resposta escrita da Synaptics

1. Um app independente como Lyravoxen pode integrar `libdlsdk.so` e `libusb-1.0.so` e distribuir ambos dentro de um APK público para usuários finais?
2. A licença atual permite uso em produção e redistribuição em app gratuito distribuído por GitHub/Play Store?
3. Há royalties, taxa de licença, contrato comercial, limitação de volume ou exigência de aprovação?
4. A cláusula 2(b) permite que o app funcione como desktop/launcher de produtividade e apresentação, ou limita a integração a configuração/teste do hardware?
5. Quais obrigações de NOTICE/atribuição e versão mínima de firmware devem ser incluídas?

Contato técnico listado na documentação: `technical-enquiries@synaptics.com`. Não foi enviada mensagem em nome do usuário.

## Plano se a licença for confirmada

1. Obter pacote oficial de release 2.1.0 e registrar versão/hash, headers, bibliotecas, firmware e NOTICE.
2. Criar módulo opcional `android-displaylink-direct` com NDK/CMake/JNI e ABI arm64, sem afetar o caminho DP Alt Mode.
3. Primeira prova: USB permission → attach → enumerar display/EDID → power on → frame XRGB sólido → detach seguro.
4. Segunda prova: renderizar uma tela Lyravoxen estática e depois atualizações de letras em framebuffer.
5. Terceira prova: integrar mouse/teclado/trackpad e cursor/gestos; definir trackpad no telefone se HID não for roteável para a tela virtual.
6. Medir 720p e 1080p, CPU, RAM, latência, temperatura, energia/PD e estabilidade em aparelhos modestos.
7. Manter o SDK opcional e detectar arm64/USB Host; outros aparelhos continuam com DP Alt Mode/Presentation ou fallback de rede.

## Plano se a licença não permitir ou tiver custo

- Não incluir binários proprietários no APK.
- Manter DP Alt Mode + Presentation como caminho principal.
- Usar DisplayLink Presenter ou SMI InstantView apenas como espelhamento, se o usuário escolher.
- Não tentar reimplementar protocolo proprietário nem contornar restrições do SDK.
- Reavaliar alternativas de hardware com suporte público/documentado.

## Referências

- Documentação Android não-rooted: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/
- API frame/USB/hotplug: https://displaylink.github.io/displaylink-direct/api-reference/api-documentation/
- Release notes 2.1.0: https://github.com/DisplayLink/displaylink-direct/blob/main/ReleaseNotes.txt
- LICENSE: https://github.com/DisplayLink/displaylink-direct/blob/main/LICENSE
- Sample Android: https://github.com/DisplayLink/displaylink-direct/tree/main/samples/android-video



## Complemento de pesquisa — 03/12/2026

- O sample oficial Android Video Wall atualmente exige Android 16/API36+, ARM64 e USB Host. Isso é requisito do sample; o SDK base continua documentado como API21. Um port para minSdk23 exige renderer próprio e teste, não usar o sample sem adaptação.
- O blog Synaptics de 24/11/2026 apresenta DisplayLink Direct para handset/extended desktop como solução enterprise e direciona interessados a Sales. Portanto, não presumir que o EULA público de SDK autoriza distribuição gratuita em produção; confirmar diretamente com Synaptics.
- Existe uma alternativa de legado open-source: libdlo LGPL2.1 para DL-1x0/DL-1x5 antigos, e driver udlfb GPL. O projeto é antigo e não cobre adaptadores modernos; só estudar para docks USB2 legados e após análise de compatibilidade de licença.
- Fontes: https://displaylink.github.io/displaylink-direct/code-samples/android-video-wall/ · https://www.synaptics.com/company/blog/displaylink-direct-control-what-every-display-shows-straight-from-your-application · https://wiki.freedesktop.org/libdlo/
