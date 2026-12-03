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
- Sample Android oficial Video Wall: Android 16/API36+, ARM64 e USB Host. O SDK base aceita API21 (`arm64-v8a`); o requisito API36 pertence ao sample de referência, não necessariamente ao SDK base. O Lyravoxen pode manter minSdk23 com renderer próprio, mas isso exige teste em aparelhos/versões suportados.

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

O contrato não apresenta nesta cópia uma tabela de preço ou royalty explícito. Isso **não prova que o uso comercial/produção seja gratuito**. Há uma ambiguidade material: a documentação técnica descreve o modo não-rooted como caminho para apps distribuídos pela Play Store/produção, mas a licença pública limita a seção 2(b) a configuração e/ou testes de produtos que utilizem ICs Synaptics. A seção 2(c) permite redistribuição em código objeto somente de acordo com o contrato e para uso com esses ICs. Não presumir que o modo técnico de produção concede, por si só, direito jurídico de usar o SDK como runtime de um app público. É necessária confirmação escrita da Synaptics.

## Perguntas que precisam de resposta escrita da Synaptics

1. Um app independente como Lyravoxen pode usar o SDK continuamente como runtime de renderização de letras/interface (não apenas para configurar/testar hardware) sob a licença atual?
2. A licença atual permite integrar `libdlsdk.so` e `libusb-1.0.so` no APK e redistribuir ambos a usuários finais por GitHub/Play Store?
3. Há royalties, taxa de licença, contrato comercial, limitação de volume ou exigência de aprovação?
4. A cláusula 2(b) limita a licença a configuração/teste do produto Synaptics, ou também cobre o uso normal do adaptador como saída de vídeo em uma aplicação de apresentação?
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


## Revisão crítica da licença — 03/12/2026

A leitura da licença oficial atual confirma que as bibliotecas centrais são proprietárias/fechadas e distribuídas como binários de release. A seção 2(b) concede uso **somente para configuração e/ou teste** de produtos que utilizem circuitos integrados Synaptics; a seção 2(c) permite redistribuir código objeto apenas conforme o contrato e para uso com ICs Synaptics. A documentação técnica descreve o modo não-rooted como apropriado a apps Play Store/produção, mas isso não elimina a restrição contratual. O preço não aparece no texto; não declarar gratuito.

A documentação atual do Android Direct declara:
- SDK base: ARM64 / API 21, `libusb >= 1.0.27`.
- Modo não-rooted: `UsbManager`, permissão do usuário, `openDevice()` e entrega do FD via JNI.
- Sample Android Video Wall: Android 16/API36+ (requisito do sample; não confundir com API mínima do SDK base).
- Core libraries: proprietary/closed-source, binary release assets.

**Decisão mantida:** não baixar, embutir ou distribuir os binários no APK de produção até obter resposta escrita da Synaptics sobre uso runtime, redistribuição e custos. O protótipo pode ser planejado/documentado, mas não integrar binários sem autorização.

Fontes primárias atualizadas:
- LICENSE (seções 2, 4, 7 e 14): https://github.com/DisplayLink/displaylink-direct/blob/main/LICENSE
- README (core libraries proprietary/closed-source): https://github.com/DisplayLink/displaylink-direct/blob/main/README.md
- Android non-rooted mode: https://displaylink.github.io/displaylink-direct/getting-started/installation-android/
- Android Video Wall sample (API36+): https://github.com/DisplayLink/displaylink-direct/tree/main/samples/android-video
- Release notes 2.1.0, 16/11/2026: https://github.com/DisplayLink/displaylink-direct/blob/main/ReleaseNotes.txt
