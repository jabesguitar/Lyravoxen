# RETOMADA_ATUAL — Lyravoxen Android Desktop

Atualizado: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch Android: `feature/android-foundation`
HEAD documental: `5999abcb015d145b7968aa587f327c7690d2f8a2`
Último APK/CI totalmente aprovado: build #146. Código mais recente enviado: correção de harness #161; CI ainda pendente.

## Estado atual
**Build #138 aprovada.**
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301
- APK artifact `15681959569`, 12.816.770 bytes.
- SHA-256: `e5d3205bfac2069b57a7aea8f95ec98df66e28c14c039bd95c7a7a71b1438cc5`.
- [Baixar APK #138](https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15681959569)
- Relatórios JUnit artifact `15682448798`; [baixar relatórios](https://github.com/jabesguitar/Lyravoxen/actions/runs/47030423301/artifacts/15682448798).
- Relatórios inspecionados: **25 testes aprovados, zero falhas/erros/ignorados**, seis classes.
- Artefatos expiram em 17/12/2026.
- Commits após o código #138 são documentais; código Android validado permanece igual.

## Implementado
- Interface Android Compose: Ao vivo, Letras, Próxima, Bíblia, Ajuda.
- Workspace externo completo/interativo via DisplayManager + Presentation, estado Compose compartilhado com telefone.
- Lifecycle/SavedStateRegistry próprios, recovery, guardas contra eventos duplicados e respeito ao fechamento manual.
- Layout compacto/expandido por largura/altura dp, sidebar em telas largas, abas em compactas e limite ultrawide.
- Atalhos F1–F5, PageUp/Down, Ctrl+setas e teclas de mídia.
- Diagnóstico JSON aparelho/USB/displays e regras de compatibilidade baseadas em evidência.
- Media3/ExoPlayer, MediaSession, SAF, fila persistida e biblioteca local.
- Bíblia com cache local; cliente remoto ao serviço Windows; receptor web LAN.
- USB Host opcional no Manifest; CI publica APK e relatórios JUnit, Gradle com dois workers.

## Não concluído
- Nenhum teste físico homologado em monitor/dock/telefone.
- DP Alt Mode depende do modelo exato; matriz é documental.
- DisplayLink Presenter é espelhamento, não desktop independente.
- DisplayLink Direct 2.1.0 não integrado; aguarda autorização escrita Synaptics para runtime/redistribuição/custo.
- Mouse/teclado/áudio HDMI/hot-plug/sleep-wake/PD/temperatura ainda precisam de teste físico.
- Alguns módulos Android precisam de validação funcional completa; certas ações remotas dependem do PC/servidor Windows.
- APK é debug, não release assinada.

## Próxima etapa exata
1. Ampliar testes instrumentados Android para Presentation/lifecycle/foco/hot-plug/múltiplos displays.
2. Auditar cada módulo no monitor e separar ações locais Android das dependentes do PC.
3. Homologar DP Alt Mode por modelo/SKU e docks/PD; não inferir vídeo por USB-C.
4. Continuar pesquisa de transporte físico; protótipo Direct somente após licença aprovada.
5. Organizar homologação física por SKU depois de completar testes automatizáveis.

## Regra absoluta de escopo
**Não mexer na versão Windows/PC que está funcionando.** Não alterar arquivos/projetos/workflows Windows, não alterar `main`, não fazer merge. Trabalhar apenas em `feature/android-foundation` e arquivos Android/documentação/CI Android. Mudança compartilhada deve ser isolada ou submetida à autorização.

## Registro obrigatório de continuidade
Toda etapa deve atualizar este arquivo, `MEMORIA_CONTINUA.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md`, `docs/ANDROID_BUILD_INDEX.md` e criar `docs/ANDROID_CONTINUITY_YYYY-MM-DD_BUILD-N.md` por compilação. Registrar commits, run IDs, resultados, artefatos, SHA-256, testes, falhas, correções e próxima ação. Diferenciar código, CI, evidência do fabricante e teste físico.

## Comando para uma conversa NOVA

```text
CONTINUE O PROJETO LYRAVOXEN ANDROID DESKTOP A PARTIR DO ESTADO REAL DO GITHUB. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_IMPLEMENTATION_LOG.md e docs/ANDROID_BUILD_INDEX.md na branch feature/android-foundation. Consulte HEAD e o último GitHub Actions antes de agir. Continue exatamente da próxima etapa pendente, sem repetir trabalho concluído. Prioridade máxima: desktop físico independente do Lyravoxen, estilo DeX, sem depender do DeX do fabricante. Faça o máximo possível de implementação, pesquisa, testes e compilações. REGRA ABSOLUTA: não altere a versão Windows/PC que funciona, não altere main e não faça merge; trabalhe apenas em feature/android-foundation e arquivos Android/documentação/workflow Android. Registre TODA alteração, teste, falha, correção, decisão, resultado e pendência em Markdown no GitHub, atualizando RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e um registro de continuidade por build. Diferencie código implementado, CI aprovado, compatibilidade documentada e teste físico real. Não alegue vídeo por USB-C/USB Host sem evidência do modelo exato. Não integre DisplayLink Direct sem autorização escrita Synaptics para runtime, redistribuição e custo. Só pare por bloqueio real ou decisão que dependa de mim.
```

Contexto integral: `docs/ANDROID_PROJECT_CONTEXT.md`.


## Etapa corrente — build #139
- Política de retenção da Presentation extraída para função pura: manter somente se o display atual continuar válido, ligado e preferido.
- Quatro testes JUnit novos cobrem troca de monitor, display inválido/desligado e IDs ausentes.
- Build #139 aguarda resultado; teste físico continua pendente.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-139.md`.
- Próxima etapa: camada instrumentada de ciclo de vida/foco/hot-plug e auditoria funcional por módulo.


## Pesquisa técnica adicional
- Revisadas as diretrizes oficiais Android Connected Displays/Android 16 QPR3 e input Compose.
- Novo plano SIM-001–SIM-005 para display secundário simulado, teclado, mouse, alteração de configuração e remoção/recriação. Não substitui teste físico HDMI/DP.
- Próxima auditoria: foco completo, Tab/setas/Enter, clique direito, hover, scroll, drag-and-drop e atualização de configuração/densidade.


## Build #139 — em execução
- Commit de código: `2db98971c63ce76859019911198e00bcca42da7e`.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47123835616
- Etapa de compilação Kotlin + JUnit: sucesso.
- Geração do APK: em andamento na última consulta; upload e artefatos ainda pendentes.
- Não declarar build aprovada até a conclusão do workflow.


## Etapa corrente — build #140
- Build #139 aprovado: APK e relatórios publicados; APK 12.817.050 bytes, SHA-256 `9a4387ecec837c0f361772b9b4e0eba2844c0f0abc5e19a0020af770880aa598`.
- Implementados atalhos Ctrl+1–5 para as cinco áreas; números sem Ctrl continuam disponíveis para digitação.
- Testes JUnit novos adicionados; build #140 aguardando CI.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-140.md`.
- Próximo: auditar menu contextual, hover, scroll/trackpad, foco e suporte adaptativo; planejar atualização coordenada de Compose/Kotlin/AGP.


## 03/12/2026 — descoberta MediaRouter e vídeo USB-C

- Documentação oficial de `Presentation` recomenda MediaRouter como mecanismo para obter o display preferido e reagir a `onRoutePresentationDisplayChanged`; o display recomendado pode mudar sem troca de rota.
- Avaliar MediaRouter como fonte preferencial, mantendo DisplayManager como fallback. Não substituir controller antes de testes em display simulado, HDMI cabeado e rota sem apresentação.
- AndroidX MediaRouter 1.9.0 estável exige minSdk 24; projeto atual é minSdk 23. Preservar API 23 por ora e avaliar API framework legada com cautela, ou aceitar mudança de minSdk só após decisão técnica fundamentada.
- USB Host não cria sinal DisplayPort. DP Alt Mode/USB4 depende de suporte elétrico/hardware no aparelho e no caminho de conexão; evidência e homologação precisam ser separadas.
- Pesquisa completa e fontes oficiais em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.


## Nova trilha técnica pendente
- Avaliar MediaRouter como seleção preferencial de display, com fallback DisplayManager, sem alterar política atual antes dos testes.
- Manter minSdk 23; MediaRouter AndroidX 1.9.0 requer minSdk 24.
- Separar comprovação de USB Host de comprovação DP Alt Mode/USB4.


## Etapa corrente — build #141
- Build #140 (atalhos Ctrl+1–5) em validação; status final ainda pendente na última consulta.
- Modernização coordenada do toolchain: AGP 8.13.2, Kotlin/Compose compiler 2.3.0, Gradle 8.13, compileSdk 36, Compose BOM 2026.11.01.
- minSdk 23 e targetSdk 35 mantidos.
- CI #141 pendente; registro `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-141.md`.
- Se falhar, corrigir com base nos logs ou reverter somente o commit da migração, mantendo APK #139 aprovado.


## Etapa corrente — build #142
- Corrigido erro do Kotlin 2.3: configuração antiga `kotlinOptions.jvmTarget` substituída pela DSL `compilerOptions.jvmTarget = JVM_17`.
- Commit da correção: `55f178c80b9b439bf3bd11920b02d93c499accdb`.
- Build #142 aguarda GitHub Actions.
- Build #140 permanece como APK estável aprovado (30/0/0/0).
- Próxima ação: confirmar compilação, JUnit, assembleDebug e artefatos #142; corrigir novos erros com logs reais.


## Etapa corrente — build #142
- Corrigida DSL de compilação Kotlin JVM target para Kotlin 2.3.
- CI #142 em andamento; compilação/testes/APK ainda sem resultado final.
- Registro por build: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-142.md`.


## Etapa corrente — build #143
- Build #142 falhou por 26 incompatibilidades de AAR metadata: Compose 1.13.0/Material3 1.5.0/Core 1.19.0 exigem compileSdk 37 e AGP 9.1+.
- Alinhamento aplicado: AGP 9.1.1 + Gradle 9.3.1 + Kotlin 2.5.0 + Compose BOM 2026.11.01 + compileSdk 37.
- Kotlin integrado do AGP 9 ativado; plugin kotlin-android removido.
- minSdk 23 e targetSdk 35 mantidos.
- CI #143 pendente. Rollback isolado disponível caso a nova DSL revele incompatibilidades.


## Etapa corrente — build #144
- Removido plugin legado org.jetbrains.kotlin.android do módulo Android; AGP 9.1.1 já fornece Kotlin integrado.
- Compose compiler plugin 2.5.0 permanece.
- Build #143 pode falhar por essa duplicidade; build #144 valida a correção.
- Registro: docs/ANDROID_CONTINUITY_2026-12-03_BUILD-144.md.


## Etapa corrente — build #145
- Preservado minSdk 23; Compose BOM ajustado para 2026.09.00 após BOM 2026.11.01 puxar material3-ripple 1.5.0 com minSdk24.
- AGP9.1.1 / Gradle9.3.1 / Kotlin2.5.0 / compileSdk37 / targetSdk35 mantidos.
- Build #145 aguardando CI.
- Registro: docs/ANDROID_CONTINUITY_2026-12-03_BUILD-145.md.


## 03/12/2026 — Build #145 aprovado; próxima etapa #146

- Build #145: sucesso no GitHub Actions (run `47127482665`), commit de código `2d8f10a7bdd10edb368b706d2dd1e65d4a794028`.
- Toolchain validada: AGP 9.1.1, Gradle 9.3.1, Kotlin 2.5.0 integrado ao AGP, Compose Compiler plugin 2.5.0, compileSdk 37, Compose BOM 2026.09.00, minSdk 23, targetSdk 35.
- APK artifact `15732982212` (ZIP 14.821.947 bytes; APK interno 15.431.731 bytes), SHA-256 APK `157ea1b30329622073ee99e3713158543a1de4d6e7b7a5404d402387eadaad46`.
- Relatórios artifact `15733057022`; XML inspecionados: 30 testes, 0 falhas, 0 erros, 0 ignorados, sete classes.
- Próxima alteração isolada #146: atualizar `media3-exoplayer` e `media3-session` de 1.5.1 para 1.11.1; manter minSdk 23. Versão estável e notas oficiais: https://developer.android.com/jetpack/androidx/releases/media3 (1.11.1, 10/09/2026).
- CI #146 pendente; não declarar atualização aprovada até testes, APK e relatórios concluídos.


## Build #147 — instrumentação Android multi-display

- Adicionado AndroidJUnitRunner e AndroidX Test estáveis: core 1.7.0, ext.junit 1.3.0 e runner 1.7.0, compatíveis com minSdk 23.
- Criado host Activity mínimo exclusivo de androidTest.
- Teste instrumentado cria display overlay simulado, inicia ExternalDesktopController, verifica Presentation ativa, fechamento em ON_STOP, recuperação em ON_START e fechamento após remoção do display.
- Workflow executa connectedDebugAndroidTest em emulador API 35 e inclui os relatórios instrumentados no artefato de testes.
- Teste de display simulado valida o ciclo Android/Presentation; não substitui homologação física DP Alt Mode/HDMI nem valida compatibilidade por SKU.
- CI #147 pendente; resultado não presumido.


## Build #148 — reforço do ambiente instrumentado

- Reaplicada a suíte de instrumentação multi-display após a etapa documental #147.
- Teste agora habilita explicitamente o AppOp \`android:system_alert_window\` para o pacote de instrumentação antes de criar o overlay display, seguindo o padrão observado nos testes CTS/AOSP.
- Manifesto de androidTest define tema também no nível da aplicação, para que o Context de Presentation tenha tema consistente.
- Alteração restrita ao harness de teste; lógica de produção do desktop permanece igual.
- Build #148 pendente; confirmar connectedDebugAndroidTest e APK antes de declarar homologação.


## Build #146 — Media3 1.11.1 aprovado (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47129676404 — success.
- Commit de código: \`d82a23d8882a856d9f18f5d2cef9ae2b45c25e4a\`.
- Atualização de \`media3-exoplayer\` e \`media3-session\` para 1.11.1 compilou e gerou APK sem regressão de compilação.
- APK artifact \`15734203070\`; ZIP 15.061.606 bytes; APK interno 15.683.829 bytes; SHA-256 \`4598b39e60a939f5f6989847dd00248fa3a8671f4997582a324ab2f7d5739b47\`.
- JUnit artifact \`15733753507\`; 30 testes, 0 falhas, 0 erros, 0 ignorados.
- minSdk 23 / targetSdk 35 preservados.
- Classificação: build e testes unitários aprovados; sem teste físico de player/saída HDMI nesta etapa.


## 03/12/2026 — Paridade original e aba Pedidos Android

- Auditoria da branch \`main\` identificou os módulos originais de pedidos: MainWindow.Requests, CloudRequestClient, CloudWorker, OfflineRequestForm, SongRequestStore, WhatsAppSettings e RemoteControlServer.
- A auditoria também listou os demais módulos de biblioteca, Bíblia, letras, player/fila, backup, áudio, voz, projeção/Holyrics e diagnóstico na matriz \`docs/ANDROID_FEATURE_PARITY.md\`.
- Implementado cliente Android para o Worker Cloudflare original, parser do payload #LYRA e texto simples, inbox persistente local, deduplicação por ID/URL, polling de 20 s e retentativa exponencial até 5 min.
- Criada a aba Pedidos com configuração do endpoint/token, teste de conexão, atualização manual, estado de sincronização, lista persistente e ações abrir/copiar/descartar/preparar próxima/adicionar à fila remota.
- Adicionados atalhos F6/Ctrl+6 para Pedidos na área desktop externa.
- A ação preparar próxima/fila usa o computador Windows conectado via PIN; reprodução e fila totalmente nativas Android permanecem pendentes.
- O Worker original tem TTL de 12 h; se o app ficar offline por mais tempo antes de baixar um pedido, o pedido pode expirar no serviço. Aumentar TTL requer publicar Worker atualizado.
- Token é armazenado em preferências privadas do app, ainda sem camada adicional Android Keystore; hardening pendente.
- Builds #150 (cliente e testes) e #151 (aba UI) em validação; não declarar aprovados antes de CI completo.


## 03/12/2026 — Builds #147/#149 e correção do emulador

- #147 e #149 compilaram fontes e testes unitários, mas falharam antes de executar androidTest porque o emulador foi iniciado com \`-accel off\`.
- Log inequívoco: \`Software CPU emulation (-accel off) is not supported. A hardware CPU accelerator is required\`; o dispositivo \`emulator-5554\` nunca apareceu no ADB e o runner terminou em \`Timeout waiting for emulator to boot\`.
- Portanto, não é uma falha de código do Presentation nem uma falha assertiva do teste; é configuração do runner. Ainda não há resultado de teste instrumentado.
- Correção aplicada no workflow: \`disable-linux-hardware-acceleration: false\`, para permitir KVM/hardware acceleration no runner Ubuntu. Novo CI será a evidência desta correção.
- #150/#151 em validação: cliente Android de Pedidos e integração da nova aba. Resultados pendentes.


## 03/12/2026 — Diagnóstico e correção da primeira integração Pedidos

- Builds #150, #151, #152 e #153 chegaram à compilação Kotlin, mas o JUnit falhou em dois testes novos da classe CloudRequestsTest: o parser #LYRA retornava apenas uma mensagem em vez de duas e a mensagem com URL incompleta https:// era preservada como texto cru.
- Causa identificada no ambiente JVM: o parser usa org.json, mas os testes locais não tinham a implementação JVM de org.json no classpath. Também faltava distinguir um prefixo de URL incompleto de uma mensagem livre sem link.
- Correção #154: adicionada dependência de teste org.json:json:20240303 e o parser passou a não criar placeholder de texto cru quando a mensagem contém prefixo HTTP/HTTPS inválido.
- Resultado #154 observado: compilação Kotlin e testDebugUnitTest concluíram com sucesso; connectedDebugAndroidTest ainda em execução no emulador API 35.
- Correção #155: limite de 1.000 URLs no histórico de deduplicação e validação explícita de endereço HTTPS/token ao salvar configuração.
- Correção #156: adicionado ConnectivityManager.NetworkCallback para disparar sincronização imediatamente quando uma rede com INTERNET fica disponível; #156 passou por compilação e JUnit, com instrumentação em andamento.
- #147/#149 falharam no boot do emulador por -accel off, não por falha da Presentation. Workflow ajustado para aceleração de hardware.
- Pendência de revisão: NetworkCallback deve observar valores atualizados de URL/token/auto-sync e só alterar estado Compose na coroutine principal; ajustar chaves/rememberUpdatedState antes de considerar reconexão homologada.


## Requisitos adicionais definidos pelo usuário — Pedidos e biblioteca offline

Estes itens são requisitos do usuário e não devem ser confundidos com funcionalidades que já estejam no código original atual:

- A aba Pedidos deve oferecer uma ação para baixar/salvar offline o conteúdo ou referência do pedido na biblioteca do aparelho para uso em eventos.
- A biblioteca offline deve permitir prazo configurável de 7, 14 ou 30 dias e apagar automaticamente itens vencidos.
- Se o link recebido não for um arquivo de áudio direto, deve existir fluxo para importar/associar um MP3/WAV local como alternativa.
- A fila de pedidos já baixada deve continuar acessível sem internet; ao voltar a rede, o app deve retomar a sincronização automaticamente.
- A implementação Android atual ainda não tem o botão de download offline ligado à biblioteca nem a expiração automática. Esses itens permanecem pendentes e serão integrados sem apagar o pedido antes de a cópia offline estar confirmada.


## 03/12/2026 — Build #158: correção definitiva do emulador CI

- A configuração anterior tentou usar disable-linux-hardware-acceleration, que não é o nome de input aceito por reactivecircus/android-emulator-runner. O input oficial é disable-linux-hw-accel.
- A ação detecta KVM verificando acesso de leitura/escrita a /dev/kvm. No runner hospedado, o dispositivo pode existir sem permissão para o usuário do runner; nesse caso a ação escolhe -accel off.
- O Android Emulator 37.3.10 rejeita TCG/software emulation sem a variável ANDROID_I_WANT_MY_TCG=yes.
- Build #158 adiciona a regra udev oficial para permitir acesso ao KVM; se o dispositivo não existir ou continuar inacessível, define ANDROID_I_WANT_MY_TCG=yes no GITHUB_ENV.
- A ação passa a usar disable-linux-hw-accel: auto e emulator-boot-timeout: 600. Esta é a primeira execução que valida a configuração correta; não declarar homologação instrumentada até connectedDebugAndroidTest terminar.
- Runs #154–#157 ainda estavam na etapa de emulador com a configuração anterior e não devem ser tratados como resultado conclusivo.
- Referências oficiais: https://github.com/ReactiveCircus/android-emulator-runner; diagnóstico do erro 37.3.10: https://app.semanticdiff.com/gh/pytorch/executorch/commit/a73bcb5ada28292a72e29517aeb83bd0b2396296.


## 03/12/2026 — #158 e #159: emulator CI

- #158 provou que o runner pode iniciar o Android Emulator 37.3.10 com TCG: KVM/TCG step passou, boot confirmado em ~30 s, e relatório JUnit teve 36 testes aprovados (0 falhas/erros/ignorados).
- #158 falhou antes do connectedDebugAndroidTest porque o script da action executou cd android e gradle em processos separados; o Gradle foi executado na raiz e não encontrou settings.gradle.
- #159 corrige o problema com working-directory: android diretamente na action e um único comando Gradle.
- #159 em execução; não declarar homologação Presentation até testes instrumentados passarem.


## Resultado final #156
- Compile e JUnit passaram.
- Instrumentação não iniciou porque o runner usou -accel off sem ANDROID_I_WANT_MY_TCG=yes; log terminou em timeout waiting for emulator to boot.
- Nenhum teste Presentation foi executado nesse run. Correção KVM/TCG e diretório está no #158/#159.


## 03/12/2026 — Primeiro teste instrumentado executado

- #159: emulator API35 bootou e connectedDebugAndroidTest executou pela primeira vez. JUnit unitário: 36 testes aprovados. Instrumented: 1 teste falhou na inicialização da Activity auxiliar por incompatibilidade entre targetContext e pacote de instrumentação.
- O erro exato foi "Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test". A Presentation de produção ainda não foi exercitada porque o teste falhou antes de iniciar o controller.
- #160 corrigiu o teste para criar Intent com instrumentation.context e aplicar AppOp ao pacote de instrumentação. A lógica de produção não foi alterada.
- Relatório de teste #159: artifact 15740546652. D8 mostrou warnings de Kotlin metadata/R8, mas não causou a falha.
- Próxima validação: #160 precisa passar no ciclo completo de Presentation (abrir, host stop/resume, remover display).


---

## Estado mais recente — 03/12/2026 — Build #160 falhou; correção #161 enviada

**Branch:** `feature/android-foundation`  
**Último commit de correção:** `5999abcb015d145b7968aa587f327c7690d2f8a2`  
**CI #161:** aguardando confirmação do GitHub Actions.  
**Última validação completa:** #146 (APK + 30 testes JVM); a Presentation ainda não passou no teste instrumentado.

### Diagnóstico #160
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47138160888
- Commit: `8992a93d892bb963696134be8f62a0f7f5dd74a8`.
- Compile Kotlin: sucesso. Setup KVM/TCG: sucesso. Emulador API 35: inicializado.
- Falha em `connectedDebugAndroidTest`: Activity auxiliar estava declarada no APK de instrumentação, mas ActivityScenario tentou iniciá-la pelo processo alvo. Erro: `Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test`.
- APK não gerado devido à falha instrumentada.
- Relatório: https://github.com/jabesguitar/Lyravoxen/actions/runs/47138160888/artifacts/15744965449

### Correção enviada (#161)
- Host Activity agora vive no source set `src/debug` do aplicativo principal e no manifesto debug.
- Teste usa `instrumentation.targetContext` para criar Intent e aplicar AppOp ao pacote alvo.
- Removido `src/androidTest/AndroidManifest.xml`, que declarava a Activity no APK de teste.
- Commits sequenciais: `bb84a4f`, `632236c`, `dc843cc`, `5999abc`.
- **Ainda não validado:** aguardar CI #161. Se falhar, obter log atualizado antes de qualquer nova alteração.

### Próxima ação exata
Consultar Actions para o commit `5999abcb015d145b7968aa587f327c7690d2f8a2`; conferir compile, JUnit, boot do emulador e connectedDebugAndroidTest. Só depois da instrumentação verde, verificar geração e publicação do APK.

### Pendências de produto que continuam abertas
- Completar desktop independente estilo DeX via Presentation, sem depender do desktop do fabricante.
- Compatibilidade física: DP Alt Mode/USB4 por modelo; DisplayLink Presenter como solução de terceiro condicionada a hardware genuíno; receptor LAN como alternativa secundária.
- Paridade Android: player, letras/sincronização, fila, biblioteca, Bíblia, projeção e Pedidos.
- Pedidos: download offline confirmado antes de remover item; expiração automática 7/14/30 dias; associação/importação MP3/WAV para URL não direta; retomar sincronização ao recuperar rede.
- Rever NetworkCallback para estado/configuração atualizada e alterações de UI na main thread.
- Token protegido com Android Keystore.
- Testes de teclado/mouse/foco/hover/scroll/drag-drop/hot-plug e homologação física por SKU.
- APK release assinado, acessibilidade, consumo CPU/RAM/bateria e distribuição.

### Regra inviolável
Não alterar Windows/PC, branch `main`, workflows Windows nem fazer merge. Trabalhar somente na branch Android e documentação/CI Android. Manter minSdk 23 enquanto possível. Registrar cada build e distinguir código implementado, CI, documentação do fabricante e teste físico real.

### Comando para iniciar um NOVO CHAT

```text
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO ESTADO REAL DO GITHUB. Repositório jabesguitar/Lyravoxen, branch feature/android-foundation. Antes de agir, leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e o registro de continuidade do último build. Consulte o HEAD e o GitHub Actions mais recente. PONTO EXATO: build #160 (commit 8992a93) falhou no connectedDebugAndroidTest com Activity de teste em processo/pacote incorreto; correção #161 foi enviada nos commits bb84a4f, 632236c, dc843cc e 5999abc: host Activity movido para src/debug do app, manifesto debug criado, teste usa targetContext e manifesto androidTest removido. Primeiro confirme CI #161; não repita etapas anteriores e não presuma sucesso. Prioridade máxima: desktop independente estilo DeX, com Presentation real em monitor externo, e compatibilidade ampla de aparelhos modestos e modernos. Pesquise tecnologias e repositórios open source confiáveis; prefira APIs Android públicas, Kotlin/Compose, Media3, arquitetura local-first, baixo consumo e minSdk 23. Não confunda USB Host com vídeo DP Alt Mode; não integre DisplayLink Direct sem autorização escrita Synaptics. Continue implementando, testando e corrigindo com base em logs reais. REGRA ABSOLUTA: não alterar Windows/PC, main nem fazer merge; trabalhar apenas em feature/android-foundation e arquivos Android/documentação/CI Android. Após cada build, atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e criar docs/ANDROID_CONTINUITY_YYYY-MM-DD_BUILD-N.md. Registrar commits, run IDs, APK/artifacts, hashes, testes, falhas e pendências. Só pare para decisão importante que dependa de mim ou bloqueio real.
```


## CI #161 associado
- GitHub Actions run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708
- Commit de código: `5999abcb015d145b7968aa587f327c7690d2f8a2`.
- Estado na atualização documental: `in_progress`; resultado final ainda não observado.


## Pesquisa open source — desktop Android (03/12/2026)
- Taskbar (Apache-2.0) avaliado como referência de UX para menu, atalhos, mouse/teclado e desktop mode; não é solução universal de saída física e não será dependência de runtime.
- MagicDesk (GPL-3.0; Android 14+ e desktop gerenciado 15+) avaliado apenas como referência avançada; não atende minSdk 23 como base e não adicionaremos Shizuku/root como requisito.
- OpenDisplay Android é o sentido inverso (Android como monitor de PC), não serve como núcleo do desktop do telefone.
- Pesquisa registrada em docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md, commit 64aa8c984e7bea367fe146bb7d266f1ca0f56647.
- Diretriz: manter Compose + Presentation/DisplayManager; usar connected display Android 16 QPR3 como complemento em aparelhos compatíveis, sem depender disso para os demais.


### Estado do CI #161 na última consulta
- Run 47140386708: https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708
- Job `Build Android APK`: `in_progress`.
- Setup JDK/SDK/Gradle e checkout concluídos; etapa 1 de compilação Android ainda em execução. KVM/TCG, instrumentação, geração APK e upload ainda não começaram.
- Portanto, não há resultado de aprovação ou falha do patch #161 até esta consulta.


## Estado atual após Build #164 — 03/12/2026
- CI #161/#164 confirmado SUCCESS; run https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708.
- 36 JUnit + 1 instrumentado aprovados (37/37; zero falhas/erros/ignorados).
- Teste da Presentation cobre display simulado, START/STOP/RESUME e remoção.
- APK artifact 15743957332; relatórios 15744172243. Ambos expiram em 17/12/2026.
- Último commit: 5999abcb015d145b7968aa587f327c7690d2f8a2.
- Próxima etapa: evoluir workspace em módulos/painéis e interação desktop adaptativa, auditar ações 100% locais Android vs dependência PC, ampliar instrumentação teclado/mouse/configuração de display, manter minSdk 23.
- Limite: ainda sem teste físico HDMI/DP/DisplayLink; APK debug.

### Comando de retomada para conversa nova
```text
CONTINUE LYRAVOXEN ANDROID / DESKTOP DeX NO ESTADO REAL DO GITHUB. Repositório jabesguitar/Lyravoxen, branch feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/ANDROID_PROJECT_CONTEXT.md, docs/ANDROID_ARCHITECTURE.md, docs/ANDROID_IMPLEMENTATION_LOG.md, docs/ANDROID_BUILD_INDEX.md e o registro do último build. Consulte HEAD e GitHub Actions antes de modificar. Build #164 (run 47140386708, commit 5999abc) foi SUCCESS: 36 testes unitários + 1 instrumentado aprovados; teste cobre Presentation em display virtual, STOP/RESUME e remoção. APK artifact 15743957332 e JUnit artifact 15744172243 (expiram 17/12/2026). Próxima etapa: desktop Android independente mais completo, com painéis e UX para mouse/teclado, paridade funcional local-first, compatibilidade ampla e testes instrumentados. Prioridade no desktop físico sem depender do DeX do fabricante; adaptar também ao desktop windowing Android 16 QPR3 quando disponível. Preserve minSdk 23 sempre que tecnicamente viável. Pesquise projetos open-source, respeite licenças, não adote Shizuku/root nem APIs privileged como requisito básico. NÃO altere Windows/PC, NÃO altere main e NÃO faça merge. DisplayLink Direct só com autorização escrita Synaptics para runtime/redistribuição/custo. Registre cada mudança/build/resultado/erro/solução nos quatro arquivos de continuidade e no registro por build. Diferencie teste em emulador, CI e homologação física. Não repita etapa concluída; só pare por bloqueio real ou decisão importante.
```


## Etapa de perfil adaptativo — build #165 em validação
- Commit Android: `41465043eac21ebd499fdac611c27e779cf7567e` (`feat(android): add three-tier adaptive desktop profile`).
- Alteração: `DesktopLayoutTier` COMPACT/EXPANDED/LARGE; perfil baseado em dp; recomendações puras de rail/gutter/limite de conteúdo; `isCompact` mantido e minSdk 23 inalterado.
- Novos testes: 6 casos de perfil adaptativo, inclusive inválidos/NaN/infinito.
- Run #165: https://github.com/jabesguitar/Lyravoxen/actions/runs/47143785154 — workflow ativo; SDK/Gradle concluídos; compilação Kotlin/JUnit em andamento; instrumentação/APK aguardam.
- Não marcar a etapa como aprovada até CI completar.


## Auditoria de paridade Android/PC — 03/12/2026

### Capacidades Android locais confirmadas no código
- Biblioteca de letras: `AndroidLibraryStore` mantém canções/metadados no armazenamento privado local.
- Reprodução local: `LocalAudioService` usa Media3 `ExoPlayer` + `MediaSessionService`; a fila usa URIs persistentes concedidas via SAF (`AudioQueueStore`).
- Bíblia: `BibleRepository` tem cache local de livros/capítulos, mas a primeira consulta requer rede.
- Pedidos: `CloudRequestsClient` busca o Worker HTTPS e `CloudRequestStore` persiste/deduplica a inbox; o polling tem backoff e reconexão.
- Desktop externo: `Presentation` compartilha o `MainPanel` real com a UI do telefone; navegação Pedidos e `RequestsScreen` têm callbacks reais.

### Dependências ainda explícitas de PC / serviços externos
- `RemoteControlClient.command()` envia comandos `/api` protegidos por PIN ao servidor Windows. Play/pause ao vivo, encerrar/limpar telão, cues, preparar próxima e `qadd/setnext` remotos não são operações independentes do Android.
- Biblioteca de letras local guarda texto/metadados, mas não substitui ainda uma biblioteca robusta com pastas, busca local por conteúdos, backup/restore e expiração.
- Pedidos Android consomem nuvem e mantêm cópia local, mas não têm ainda download offline ligado à biblioteca, TTL configurável de 7/14/30 dias, importação de conversas WhatsApp, ACK completo, servidor LAN Android ou token protegido por Android Keystore.
- Fila Media3 é local para arquivos selecionados; a fila nativa ainda precisa de operações de adicionar/remover/reordenar/auto-advance e associação segura com pedidos.
- Bíblia usa API externa para primeira carga; cache offline existe, mas experiência offline precisa ser testada e enriquecida.
- Fontes de letras, busca e sincronização manual avançada permanecem parciais; não confundir `Presentation` local com integração Holyrics ou sync temporal completo.

### Direção de implementação
1. Não remover o controle remoto Windows; mantê-lo como integração opcional para quem já usa PC.
2. Fazer os controles locais Android usarem player/fila Media3 sempre que o recurso não exigir controle do Windows.
3. Portar queue/advance offline e fluxo de pedidos sem descartar item até cópia local confirmada.
4. Adicionar Android Keystore para token de administração e manter rede HTTPS.
5. Testar perda/retorno de rede, processo encerrado, reinicialização, armazenamento cheio/permissões SAF e cache da Bíblia.
6. Não iniciar esses módulos em paralelo até a validação #165 e a aplicação do perfil aos containers de desktop; registrar cada lote e teste.

### Limites de homologação
- CI #164 validou lifecycle da Presentation em display overlay virtual.
- Nenhum teste físico de cabo/dock/DP Alt Mode/DisplayLink, PD, áudio, mouse, teclado ou sleep/wake.
- Nenhuma API de desktop OEM é requisito; connected display Android 16 QPR3 é integração complementar, não pré-requisito.


### Atualização do run #165 — compile/JUnit passou (03/12/2026)
- Run `47143785154`: etapa `Compile Android layout and Kotlin sources` concluiu `success`; execução Gradle inclui `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`.
- Configuração KVM/TCG/emulador concluída `success`.
- `connectedDebugAndroidTest` está em andamento; assembleDebug e uploads ainda pendentes.
- Não declarar teste instrumentado/APK aprovados até conclusão do job.


### Diagnóstico de duração do run #165 (03/12/2026)
- Run `47143785154` permanece `in_progress`; iniciou `2026-12-03T15:52:25Z`, último `updated_at` retornado pelo endpoint `2026-12-03T15:52:30Z`.
- Step 8 `1b - Run Android instrumentation tests on a secondary-display emulator` permanece `in_progress`; passos 6 (compile/Kotlin/JUnit) e 7 (KVM/TCG) concluíram success.
- Passos 9 (assembleDebug), 10 (upload APK) e 11 (upload reports) ainda pending. Nenhum artefato #165 listado.
- Download de logs do job retorna `BlobNotFound` no endpoint GitHub Actions; isto não equivale a falha da build. Não existe ação de cancelamento de workflow disponível pela conexão atual.
- Não iniciar rerun nem marcar aprovado; próxima consulta deve verificar status, logs e artefatos reais.


### Integração visual do perfil adaptativo — 03/12/2026
- `Presentation` agora consome o tier COMPACT/EXPANDED/LARGE para determinar largura do rail, gutters/spacing e limite de largura do conteúdo, em vez de usar 215dp/12dp/1800dp fixos.
- O `MainPanel` compartilhado, os callbacks e a navegação existentes foram preservados; a mudança limita-se ao container externo.
- No perfil COMPACT, rail permanece oculto e chips horizontais continuam como navegação; em Expanded/Large o rail recebe largura responsiva (208/232dp).
- CI desta integração será identificado pelo novo commit; o #165 permanece separado e pendente na instrumentação conforme última consulta.


## Integração responsiva do shell externo — Build #166 (03/12/2026)
- Commit: 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39 (feat(android): apply adaptive profile to external desktop shell).
- MainActivity.kt no container Presentation agora consome DesktopLayoutProfile.tier, navigationRailWidthDp, contentGutterDp e maxContentWidthDp.
- Substituídos valores fixos do shell externo (rail 215dp, padding/gutter 12dp e max width 1800dp) por dimensões responsivas; modo compacto mantém chips horizontais e Expanded/Large mantêm rail.
- MainPanel, estado, callbacks, navegação e funções Pedidos/player preservados; sem alteração Windows/PC, minSdk, dependências ou serviços remotos.
- Build #166 run 47145048035 está em execução; checkout passou, setup Android SDK em andamento na última consulta. Sem conclusão ou artefatos.
- Build #165 run 47143785154 continua in_progress em connectedDebugAndroidTest, sem conclusão final ou artefatos. Não marcar homologação instrumentada como aprovada.


### Atualização tardia do run #165 — instrumentação aprovada (03/12/2026)
- Run 47143785154 avançou: connectedDebugAndroidTest concluiu SUCCESS; compilação/Kotlin/JUnit e KVM também estavam SUCCESS.
- Etapa 2 Generate debug APK está em andamento; upload APK e relatórios aguardam.
- Run global ainda in_progress; sem artefatos listados na consulta. Ainda não declarar build final verde até assembleDebug e uploads concluírem.


## Build #165 — SUCCESS final (03/12/2026)
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47143785154 — conclusão SUCCESS; commit 41465043eac21ebd499fdac611c27e779cf7567e.
- 38 testes unitários aprovados + 1 instrumentado aprovado = 39/39; zero falhas, erros ou ignorados. Relatórios XML baixados e contados diretamente.
- Teste instrumentado presentationFollowsSecondaryDisplayAndHostLifecycle: 1 teste, 0 falhas/erros/ignorados, 6,878 s; display secundário virtual e lifecycle Presentation.
- APK artifact 15745598479, ZIP 15.124.546 bytes, SHA-256 sha256:f95ecd90d560fa889b7d8d74f28b0af68648fb517ea57ae7ed9397a74111e2b6. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47143785154/artifacts/15745598479
- Relatórios artifact 15745559356, ZIP 47.519 bytes, SHA-256 sha256:3158051e3de1fa9cbc193e2998d53878c545dc4b9326eb77cee75a02b6e5c83d. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47143785154/artifacts/15745559356
- Ambos expiram em 17/12/2026. APK debug, sem homologação física.

## Build #166 — integração responsiva do Presentation
- Run 47145048035, commit 2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39; workflow in_progress na última consulta, compilação Kotlin em andamento. Instrumentação, APK e artefatos pendentes.


## Auditoria aprofundada da aba Pedidos — 03/12/2026
- CloudRequestStore atualmente persiste inbox pendente e IDs/URLs vistos em SharedPreferences; SongRequest não possui metadados de arquivo local, validade ou status de download.
- RequestsScreen oferece sincronizar/abrir/preparar/adicionar fila/copiar/remover; não existe ação de download offline nem TTL configurável.
- prepareRequestAsNext remove o pedido da inbox quando o comando remoto retorna sucesso. Para a futura função offline, preservar regra segura: não remover/arquivar pedido até confirmar a cópia local ou confirmação de preparo conforme opção do usuário; evitar perda de pedido em queda de rede.
- AndroidLibraryStore guarda metadados de música/lyrics e URIs, mas não é armazenamento de bytes de download nem gerenciador de expiração.
- Próxima implementação proposta: novo OfflineRequestStore separado, usando SAF/ContentResolver para bytes e URI persistida, metadados receivedAt/savedAt/expiresAt/sourceUrl/status, opções TTL 7/14/30 dias, limpeza apenas de cópias expiradas, mantendo a inbox original independente. Download somente para URLs diretas permitidas e arquivo verificado; YouTube deve permanecer como link/preparação online, não fingir que baixou áudio.
- Antes de codificar, desenhar tratamento de duplicidade, permissões SAF revogadas, falta de espaço, rede interrompida e rollback sem remover o pedido original.


### Atualização do Build #166 — compilação aprovada, instrumentação ativa (03/12/2026)
- Run 47145048035: checkout, JDK, SDK, Gradle e etapa compileDebugKotlin/testDebugUnitTest concluíram success.
- KVM/TCG setup concluído success.
- connectedDebugAndroidTest em andamento; assembleDebug e upload de APK/relatórios aguardam.
- Nenhum artefato #166 listado na última consulta. Resultado global ainda in_progress.
