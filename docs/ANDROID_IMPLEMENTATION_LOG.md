

## 04/12/2026 — CI #336 e lote E aprovados

- #336 SUCCESS no SHA `c0cd3245b3ea9e1186e716f00ce8acfed21c752d`: 100 unit +25 instrumented =125/125; zero failures/errors/skipped. APK 17.453.245 bytes; SHA-256 `943fc52f64b1e1c0aeb68fbb60546be4dbadf2addf63ef961dbae5b87c04ed2c`.
- Lote E substituiu atualizações completas do snapshot por patches workspace/audio; dois testes novos comprovam preservação cruzada.
- Memory Guardian inicial permanece validado por #335; o consumo do orçamento visual ainda não está integrado.
- Próximo lote C2: trim event flow, LRU icon cache, app drawer lazy, cache eviction e consumo de perfil LITE/BALANCED/PREMIUM.



## 04/12/2026 — CI #335 e auditoria de estado compartilhado

- #335 SUCCESS no SHA `5869a1c2cbead9242a7e21d8fb12c617a76849d9`: 98 unit +25 instrumented =123/123; zero failures/errors/skipped. APK 17.453.242 bytes; SHA-256 `9a033753d5f4ca1711132b78d7c8cd529138f956ed3f3d6d21caa8ef3c1e6fae`.
- Memory Guardian inicial validado por CI. ComponentCallbacks2 é process-scoped; a política atual afeta polling e orçamento lógico, mas o cache eviction e consumo visual ainda não estão integrados.
- Auditoria E: ExternalDesktopSessionStore.update(value) substitui o snapshot completo; MainActivity e ExternalDesktopActivity escrevem dados de domínios diferentes. Não há falha reproduzida, mas o desenho permite sobrescrita. Próxima implementação: patches atômicos workspace/audio, mantendo MediaSession única; adicionar testes de preservação cruzada.



## 04/12/2026 — CI #334 e lote Memory Guardian #335

- #334 SUCCESS no SHA `2e9a32db62d3c0885f487e34c806da89a44a9a05`: 91 unit +25 instrumented =116/116, zero failures/errors/skipped. APK 17.453.242 bytes, SHA-256 `7ad5da1ae10261022bcc3e5d13daccc2158bedcf83aec99dff671fa003529fb9`.
- Commit `5869a1c`: ComponentCallbacks2 process-scoped em DevicePowerRepository; MemoryPressurePolicy mapeia trim signals e recovery; DevicePowerPolicy acrescenta MEMORY_PRESSURE; DesktopPerformancePolicy/Profile recebem sinal de trim; sete testes unitários adicionados.
- CI #335 / run 47275187677 testa o SHA 5869a1c. Não marcar lote concluído antes de inspecionar XMLs e APK.
- Pendências: teste instrumentado da integração callback real, liberação de caches em UI_HIDDEN e consumo do budget no app drawer/Compose.

## 04/12/2026 — Build #283 aprovada; protocolo permanente e progresso registrados

- Build #283 / run 47247869781 / SHA a309404: SUCCESS. 59 testes unitários + 24 instrumentados = 83/83; zero falhas, erros ou ignorados. Teste Presentation confirmou início e encerramento do FrameHealthMonitor.
- APK artifact 15798450042; APK interno SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2. Relatórios artifact 15798560062. Builds #281–#283 aprovadas.
- D8/R8 emitiu warnings Kotlin metadata nos logs, mas CI terminou SUCCESS; acompanhar compatibilidade, sem classificar como falha funcional.
- Percentual de conclusão estimado: 40% ponderado (P0 50%, P1 45%, P2 23%, P3 0%). Método/pesos documentados em docs/ANDROID_COMPLETION_ROADMAP.md.
- Criado docs/CONTINUITY_AND_QUALITY_PROTOCOL.md com regra obrigatória para toda nova conversa: ler registros, confirmar HEAD e Actions, inspecionar logs/artefatos, continuar do primeiro bloqueador, executar testes e atualizar memória/checkpoint.
- Criado checkpoint docs/LYRAVOXEN_CHECKPOINT_2026-12-04_BUILD283_CONTINUITY.md.
- P0-02 concluído. Próximo bloqueador: desktop externo independente da Activity host (Activity própria API26+, Presentation fallback API23–25). Ainda não implementado.
- Nenhum aparelho físico homologado. Manter foco em APK Android leve, grátis, minSdk23, áudio, letras, Pedidos, offline e compatibilidade de entrada.

---

## 04/12/2026 — Build #283 aprovada: monitor de frames da Presentation validado

- Run #283 / 47247869781 / SHA a309404e7e50a7ae0d32d99c4c20390ece1ac295: SUCCESS.
- Relatórios XML inspecionados: 59 testes unitários + 24 instrumentados = **83/83**, zero falhas, zero erros, zero ignorados.
- O teste `ExternalDesktopControllerInstrumentedTest.presentationFollowsSecondaryDisplayAndHostLifecycle` passou (6,247 s), incluindo as novas assertions: monitor de frames inicia quando Presentation abre, snapshot é finalizado ao encerrar e tracker não permanece ativo após dismiss.
- APK artifact 15798450042, ZIP 16.695.179 bytes, APK interno 17.387.637 bytes, SHA-256 b3537e371175a2174737b4943e0036567fbfb7b2fe8aec34cb117fefc05029d2.
- Relatórios artifact 15798560062, ZIP 108.200 bytes, digest e52aba91a66e88085d7097a0dc212c76c98a9118f90010225bb73a0e5799ae2a.
- Runs #281, #282 e #283 aprovadas nos seus SHAs individuais; #283 é a evidência direta do ciclo de vida do tracker externo. Artefatos expiram em 18/12/2026.
- D8/R8 emitiu avisos de Kotlin metadata; builds #281–#283 concluíram com SUCCESS. Mantida pendência P0-09 para teste comparativo de compatibilidade, não classificada como falha funcional.
- Próxima tarefa de código: iniciar a arquitetura Activity externa API26+ e Presentation fallback API23–25 conforme `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`. Não remover fallback atual.
- O monitor de frames da Presentation está CI-validado, mas isso não torna o DeX independente do lifecycle da MainActivity. Essa independência permanece pendente.

---

## 04/12/2026 — Builds #281 e #282 aprovadas; #283 em validação

- #281 / run 47247848170 / SHA 7fa4354: SUCCESS. 59 testes unitários + 24 instrumentados = 83/83; zero falhas/erros/ignorados. APK artifact 15795127530, APK interno 17.387.643 bytes, SHA-256 5d75f1d7e5e2673eae3f712ce10ce95d619f2ed09f5f1ddcf228d9c148efef39. Reports artifact 15795067755.
- #282 / run 47247860034 / SHA 89e920f: SUCCESS. 59 unitários + 24 instrumentados = 83/83; zero falhas/erros/ignorados. APK artifact 15796830046, APK interno 17.387.637 bytes, SHA-256 32b5b5fee69cd7ed063d10f2a4eabd8aae99eda03b02a6d9a2b687b41bb3ea89. Reports artifact 15797065063.
- #281 valida compilação e suíte completa com monitor JankStats na Presentation; #282 valida compilação do probe interno de lifecycle. A confirmação instrumentada explícita de start/stop está no commit a309404 e depende de #283.
- #283 / run 47247869781 / SHA a309404 segue in_progress na última consulta; aguardar XML, APK e resultado final.
- Avisos D8/R8 sobre parsing/rewriting Kotlin metadata persistiram em logs dos dois runs, mas ambos finalizaram SUCCESS. Manter issue P0-09 de compatibilidade/limpeza de toolchain; não tratar aviso como falha fatal nem ignorar risco.
- Próxima etapa após #283: Activity própria no display secundário API26+, Presentation fallback API23–25, conforme docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md.

---

## 04/12/2026 — Build #280 aprovada; Frame Health na janela externa submetido

- #280 / run 47246454914 / SHA 80b282c: SUCCESS. 59 unitários + 24 instrumentados = 83/83, zero falhas/erros/ignorados. APK artifact 15793573924; APK interno 17.387.644 bytes; SHA-256 f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658. Relatórios artifact 15794737890.
- A migração DataStore da MainActivity está validada no #280. minSdk23 preservado.
- FrameHealthMonitor foi conectado à Window da Presentation; monitor inicia após show, encerra em dismiss/ON_STOP, guarda snapshot e registra resumo somente em debug. Teste instrumentado agora verifica início/finalização do tracker.
- Commits: 7fa4354 (monitor), 89e920f (probe de estado), a309404 (teste de lifecycle). Runs #281 (47247848170), #282 (47247860034), #283 (47247869781) continuam in_progress, sem logs/steps/artifacts visíveis. Não declarar esta etapa aprovada até os três resultados e XMLs.
- Criado roteiro de conclusão P0–P3 em docs/ANDROID_COMPLETION_ROADMAP.md, arquitetura de Activity externa em docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md e plano funcional em docs/ANDROID_FUNCTIONAL_TEST_PLAN.md.
- Atualizados docs/ANDROID_FEATURE_PARITY.md e docs/ANDROID_PROJECT_CONTEXT.md para distinguir código, CI, simulação e homologação física. Nenhum aparelho foi homologado.
- Próximo: fechar #281–#283; depois iniciar Activity externa API26+ com Presentation fallback API23–25, usando repository/StateFlow e MediaController único.

---

## 04/12/2026 — Build #280 aprovada e Frame Health no monitor externo

- #280 / run 47246454914 / SHA 80b282c: SUCCESS, 59 unitários + 24 instrumentados = 83/83; zero falhas, erros ou ignorados. APK artifact 15793573924; reports artifact 15794737890; APK SHA-256 f05a0633b20c4753e0a3e92626037d53e05e696f35ae18f3f0652993c069f658.
- MainActivity/DataStore integration aprovada no #280. minSdk23 preservado.
- Identificada lacuna: JankStats monitorava só Window da MainActivity. Agora ExternalDesktopController cria FrameHealthMonitor para Window da Presentation, finaliza no dismiss/ON_STOP, salva snapshot e registra resumo apenas em debug.
- Commits: 7fa4354 (monitor externo), 89e920f (probe lifecycle), a309404 (teste instrumentado start/stop).
- Runs #281/#282/#283 em andamento na última consulta; ainda sem aprovação para esta etapa.
- Próximo: fechar CI; depois tratar independência real da Presentation em relação ao lifecycle do telefone via Activity externa API26+, Presentation fallback API23–25.
- Checkpoint: docs/LYRAVOXEN_CHECKPOINT_2026-12-04_BUILD280-EXTERNAL-FRAME-HEALTH.md.

---

# Registro de implementação Android/DeX

## 2026-12-02 — primeira implementação da área de trabalho adaptativa

Branch: `feature/android-foundation`
Commit: `98fd65fe7bc209cb7be9943f8a63fe93a5bb8ad0`

### Implementado nesta etapa

- Substituída a tela única demonstrativa por uma estrutura adaptativa para celular e telas largas.
- Em telas largas, navegação lateral persistente e área principal de trabalho.
- Em telas estreitas, navegação horizontal por abas.
- Seções iniciais: Ao Vivo, Letras, Próxima Música, Bíblia e Ajuda.
- Cadastro de Letras contém área de edição e área Blocos.
- Em tela larga, área Blocos dispõe três colunas expansíveis para leitura visual de letras e seleção manual de um bloco.
- Próxima Música reserva a maior parte da área para pesquisa/navegação e mantém fila/ações em painel secundário compacto em telas largas.
- Ao Vivo apresenta prévia de projeção em área principal e controles separados.
- Tema claro/escuro mantido.

### Importante — limites desta entrega

Esta é a primeira implementação da estrutura visual e de interação local, não a portabilidade funcional completa. A seleção de bloco atualiza a prévia local; ainda não envia a apresentação a um monitor externo. Pesquisa de música, player, sincronização, Bíblia com textos licenciados/offline, terminais de rede e conexão de projeção ainda precisam ser ligados aos respectivos serviços e testados.

### Proteção do original

Somente `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` foi alterado nesta entrega, na branch Android. Nenhum arquivo da aplicação Windows foi modificado.

### Validação pendente

O workflow `Android APK build` está configurado para ser acionado por push nesta branch quando arquivos Android mudam. Confirmar no GitHub Actions se a compilação conclui; corrigir eventuais erros antes de distribuir o APK.


## 2026-12-02 — continuação da implementação adaptativa e correção do CI

Branch: `feature/android-foundation`

### Interface Android
- Atualizado `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` com estrutura adaptativa: navegação lateral em telas largas e abas horizontais em telas estreitas.
- Áreas disponíveis: Ao Vivo, Letras, Próxima Música, Bíblia e Ajuda.
- Letras: editor e cartões de blocos; em telas largas, distribuição em três colunas para leitura/seleção.
- Próxima Música: área ampla reservada para pesquisa/navegação e painel secundário compacto em telas largas.
- Tema claro/escuro e prévia local de projeção.
- Atenção: vários controles ainda são demonstrativos; a seleção de bloco altera a prévia local, mas ainda não comanda uma tela externa.

### CI Android
- A execução anterior revelou falha na configuração do Android SDK por solicitação do pacote legado `tools`.
- Atualizado `.github/workflows/android-build.yml` para solicitar `platform-tools` e aceitar as licenças, sem pedir o pacote legado.
- Commit da correção: `da7b3810ab55a3dc9a553202d23ecf59e089f677`.
- Execução iniciada: [Android APK build #5](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046), run ID `47003631046`.
- Última consulta: JDK, Android SDK, Gradle e verificação `gradle tasks` concluídos; compilação Kotlin em andamento. Geração e upload do APK ainda pendentes. Não declarar build aprovado até consultar o resultado final.

### Proteção de escopo
- Trabalho restrito à branch Android; nenhum arquivo da aplicação Windows foi intencionalmente alterado nesta etapa.
- Não fazer merge para `main` sem autorização.

### Continuidade
- Criado `RETOMADA_ATUAL.md` com ponto exato de parada, decisões, commits, pendências ordenadas e instruções para a próxima conversa.
- Na retomada, ler `RETOMADA_ATUAL.md`, este histórico e consultar novamente o estado do GitHub Actions antes de qualquer alteração.


## 2026-12-02 — primeira compilação Android aprovada e artefato publicado

Branch: `feature/android-foundation`  
Commit compilado: `da7b3810ab55a3dc9a553202d23ecf59e089f677`

### Validação CI confirmada
- Workflow [Android APK build #5](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046), run ID `47003631046`: **success**.
- Job `Build Android APK`: todas as etapas concluídas com sucesso.
- `gradle tasks`: sucesso.
- `:app:compileDebugKotlin`: `BUILD SUCCESSFUL`.
- `:app:assembleDebug`: `BUILD SUCCESSFUL`.
- Upload do artefato concluído.
- Artefato: `Lyravoxen-Android-APK-debug`, ID `15672010410`, ZIP de 9.462.400 bytes.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046/artifacts/15672010410
- O artefato expira em 17/12/2026 segundo o GitHub Actions. Trata-se de APK debug, não release assinada para distribuição pública.
- Log mostrou apenas avisos de empacotamento/depreciação, sem falha de compilação.

### Escopo realmente pronto para o primeiro teste físico
- Abrir o aplicativo e navegar pelas cinco áreas.
- Alterar tema claro/escuro durante a sessão.
- Digitar título, intérprete e letra; dividir blocos por linhas em branco; selecionar um bloco e observar a prévia local.
- Conferir adaptação entre celular e janela larga/DeX.

### Limitações encontradas na revisão do código
- Ações de Ao Vivo, Próxima Música e localizar Bíblia ainda possuem callbacks vazios ou apenas texto de demonstração.
- Pesquisa não consulta uma fonte real e não há player integrado.
- Prévia é local; não envia texto para monitor externo.
- `RemoteControlClient` está presente mas não ligado à interface; não foi testado com o servidor Windows.
- Não há persistência de biblioteca/letras, sincronização temporal, texto bíblico, projeção independente ou modo offline implementados nesta fundação.
- Portanto, o build aprovado valida compilação e empacotamento, não a funcionalidade integral nem o funcionamento em aparelho físico.

### Roteiro do teste do usuário
1. Baixar o ZIP do artefato no link acima e extrair `app-debug.apk`.
2. Instalar em Android 8.0/API 26 ou superior, autorizando a instalação desta fonte se solicitado.
3. Conferir ícone, abertura e navegação nas cinco áreas.
4. Alternar tema claro/escuro.
5. Em Letras, preencher título/intérprete, colar texto com parágrafos separados por linha em branco, selecionar os blocos e conferir a prévia local.
6. Testar rotação, tamanhos de tela, legibilidade e modo DeX/tela externa (se disponível).
7. Registrar travamentos, cortes, sobreposição, fontes pequenas e comportamento inesperado com modelo do aparelho e versão Android.
8. Não testar botões demonstrativos como se fossem funções ativas; não esperar projeção em monitor externo nesta versão.

### Próxima etapa
Receber o resultado do teste físico inicial; corrigir somente defeitos observados; depois implementar as funções reais em módulos isolados, validando cada uma. Preservar a branch Windows e não fazer merge em `main` sem autorização.


## 2026-12-02 — portabilidade funcional Windows → Android/DeX

### Fontes Windows inspecionadas
Foram lidos diretamente os handlers do servidor remoto, fila/próxima música, envio de letras, marcação/estimativa temporal, leitor bíblico, planejador de cues e parser de links. O desktop foi tratado apenas como referência: nenhum arquivo em `src/Lyravoxen.Desktop/**` foi editado.

### Implementações Android adicionadas
- `data/RemoteControlClient.kt`: autenticação por PIN, GET ao endpoint /api existente, interpretação de JSON e mensagens HTTP.
- `data/AndroidLibraryStore.kt`: biblioteca local persistente de títulos, intérpretes, URLs e letras em SharedPreferences.
- `data/BibleRepository.kt`: consulta Midvash, catálogo das quatro versões gratuitas declaradas no serviço Windows, cache local de livros e capítulos.
- `data/ExternalProjectionController.kt`: saída de texto via Android Presentation para monitor secundário disponível na categoria Presentation.
- `MainActivity.kt`: conexão com PC, controles de player/ao vivo, fila/próxima, ações de letra e marcação remota, player YouTube oficial incorporado, biblioteca local, Bíblia e adaptação celular/DeX.

### Comandos remotos reaproveitados
`state`, `live`, `toggle`, `endlive`, `cueprev`, `cuenext`, `clearlive`, `auto`, `setnext`, `playnext`, `qadd`, `autoadvance`, `seek`, `vol`, `nextcheck`, `nextconfirm`, `fixnames`, `lyricsfetch`, `lyricsnow`, `lyricsnext`, `estimate`, `tapstart`, `tapmark`, `tapundo`, `tapfinish`, `tapcancel`, `ref` e `clear`. Os handlers continuam no PC e só são chamados pelo Android via rede; o projeto Windows não foi alterado.

### Limites e segurança operacional
- O embed YouTube é oficial; não baixa nem extrai áudio e mantém as regras/anúncios da plataforma.
- O cliente remoto exige rede local, servidor Windows ativo, PIN e acesso à porta do servidor.
- A biblioteca local salva texto/metadados, não mídia protegida.
- Sincronização/estimativa e marcação temporal executadas no Windows conectado; não há reconhecimento automático Android nesta etapa.
- Bíblia consulta a API Midvash e armazena capítulos consultados no cache privado do app; primeira consulta requer internet.
- Projeção Presentation depende de suporte do display externo e ainda precisa de validação física DeX.
- Artefato debug não é pacote de distribuição assinado.

### Validação pendente
Os commits Android posteriores ao build #5 acionaram execuções #7 em diante. A aprovação do build #5 não cobre o código novo. Aguardar e validar o workflow associado ao HEAD atual; corrigir qualquer falha real antes de enviar o APK para a sessão de teste único do usuário.


## 2026-12-02 — build final da portabilidade Android/DeX

- Execução [Android APK build #23](https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500), run ID `47006132500`: **success**.
- Commit do workflow: `6df143ae0c68118b83f9497412fca959d422e376`.
- Compilação de recursos e Kotlin: sucesso.
- `:app:assembleDebug`: sucesso.
- Upload: sucesso.
- Artefato `Lyravoxen-Android-APK-debug`, ID `15671577280`, tamanho ZIP 9.543.230 bytes, expiração 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500/artifacts/15671577280
- Workflow otimizado: removida a etapa redundante `gradle tasks`; a compilação de recursos/Kotlin e o empacotamento APK são a validação efetiva.
- Esta execução valida o código Android/DeX portado até o commit atual da aplicação. Ainda não houve teste físico; o usuário fará uma única sessão integrada conforme `docs/ANDROID_DEX_TEST_CHECKLIST.md`.
- Não foram alterados arquivos Windows nem realizado merge.


## 2026-12-03 — pesquisa de compatibilidade ampla para desktop externo autônomo

### Requisito confirmado
O usuário esclareceu que não possui Samsung DeX nos aparelhos e não quer depender do modo desktop do fabricante. Ao conectar um hub/tela, o próprio Lyravoxen deve apresentar uma área de trabalho horizontal, controlável por teclado/mouse. Android deve funcionar integralmente sem Windows e sem Holyrics.

### Pesquisa concluída
- DP Alt Mode: caminho cabeado nativo, mas depende de o celular oferecer saída de vídeo no hardware.
- DisplayLink: existe Presenter oficial para Android 5+, mas exige adaptador/dock com chipset DisplayLink, USB Host/OTG e energia. Há limitações de monitor, resolução, conteúdo protegido e Ethernet.
- XDesk: projeto aberto GPL-3.0 com experiência de desktop externo e receptor sem fio; serve como referência para estudo de arquitetura/licença, não como código automaticamente incorporado.
- Receptor Web local: alternativa proposta para telefone sem saída de vídeo, usando navegador de Smart TV/TV Box na mesma rede.
- Miracast/cast: rota adicional oportunista, não universal.

Fontes e matriz: `docs/ANDROID_EXTERNAL_DISPLAY_COMPATIBILITY.md`.

### Auditoria do código atual
- `ExternalProjectionController.kt` usa DisplayManager/Presentation e mostra apenas texto; não constitui desktop externo completo.
- `MainActivity.kt` adapta layout pela largura da janela, mas não implementa descoberta/abertura automática de workspace em monitor externo.
- A interface ainda contém dependências/callbacks de RemoteControlClient para funções Windows; isso precisa ser removido das operações essenciais do Android.
- Não foi alterado nenhum arquivo Windows.

### Implementação realizada nesta etapa
- Criado documento de pesquisa, matriz de compatibilidade e plano de execução.
- Atualizado `docs/ANDROID_ARCHITECTURE.md` com o requisito de desktop autônomo e transportes de vídeo alternativos.
- Nenhum driver proprietário DisplayLink foi copiado ou incorporado.
- Nenhum adaptador foi recomendado para compra sem validação real.

### Próxima execução
1. Implementar detector de displays e estado de conexão.
2. Criar workspace externo completo em Compose/Presentation.
3. Prototipar receptor Web local seguro para TVs/TV Boxes.
4. Em paralelo, migrar funcionalidades essenciais para serviços Android locais e eliminar dependência obrigatória do Windows.
5. Compilar e testar em CI; depois organizar uma única sessão de teste físico do usuário.

**Status honesto:** pesquisa e arquitetura documentadas; implementação desses novos caminhos ainda pendente. APK #23 não satisfaz o requisito de independência total nem de compatibilidade universal.

## 2026-12-03 — primeira prova de conceito de desktop externo e receptor Web

### Código adicionado
- `data/ExternalDesktopController.kt`: registra DisplayManager.DisplayListener, procura displays Presentation ativos, abre uma Presentation com ComposeView, fecha/reabre quando o display desaparece/muda e atualiza snapshot de seção, música, intérprete e letra.
- `data/WebDesktopReceiver.kt`: servidor HTTP LAN opcional na porta 8765; token aleatório de 192 bits; página HTML responsiva para TV/TV Box; endpoint somente leitura `/state`; polling de 1 segundo; sem upload, acesso a arquivos ou comandos remotos.
- `MainActivity.kt`: conecta snapshot do workspace ao desktop externo e ao receiver; inicializa detector automaticamente; tela Ajuda oferece iniciar/desligar receiver e copiar URL; Activity encerra receiver ao ser destruída.

### Decisões de segurança
- O receptor não inicia automaticamente: usuário precisa tocar em Iniciar receptor.
- A URL contém token aleatório temporário e não deve ser compartilhada fora da rede confiável.
- O receptor expõe somente estado visual, não arquivos ou comandos.
- Receptor é encerrado ao destruir a Activity.

### Validação pendente
- Aguardar GitHub Actions no HEAD atualizado; corrigir erros comprovados.
- Testar Presentation em aparelho com display externo real.
- Testar acesso Web por navegador de TV/TV Box na mesma rede, reconexão e desligamento.
- Testar se a rede Wi-Fi permite comunicação entre clientes.
- Medir CPU/RAM em aparelho econômico.

### Estado funcional honesto
Esta é uma primeira camada visual de saída externa. Não representa ainda o Lyravoxen completo no monitor nem independência funcional: player, fila, sincronização, biblioteca, Bíblia e Ao Vivo ainda precisam ser migrados para serviços Android locais. A branch Windows e main permanecem intocadas.

### Correções após a primeira integração
- `ExternalDesktopController.kt` passou a reter o Context da Presentation para criação correta do ComposeView (commit `ab7e0b5c116283e7d4ce1bdcaf32f566fe1a8a06`).
- `MainActivity.kt` atualizou o rótulo da seção no receiver (commit `3929b4afc97701258e41732e52a7ed4605fb82f2`).
- Actions #31 e #32 foram canceladas durante pushes sucessivos; não contam como build aprovado.
- Actions #34 (run ID `47009704953`) foi acionada para o commit `3929b4afc97701258e41732e52a7ed4605fb82f2`; no momento do registro estava em execução, ainda antes da etapa de compilação Kotlin. Consultar o resultado final antes de distribuir APK.


## 03/12/2026 — Correção de erro Kotlin no desktop externo

Build Android #34 falhou por importação explícita indevida de `androidx.compose.foundation.layout.weight` em `ExternalDesktopController.kt` (linha 17). A compilação reportou acesso à propriedade interna `RowColumnParentData?.weight`. Removida apenas a importação; chamadas `Modifier.weight(...)` e estrutura visual foram preservadas. Commit corretivo: `4647dce22eff3c2b7bfd7c0868a7598e7442df21`. Aguardar/confirmar nova execução CI antes de considerar resolvido.

## ATUALIZAÇÃO DE CONTINUIDADE — 03/12/2026 — CONTROLES REAIS NO DISPLAY EXTERNO

### Estado verificado antes desta etapa
- A execução Android #35 (run ID 47010659788), commit 4647dce22eff3c2b7bfd7c0868a7598e7442df21, concluiu com sucesso: compilação Kotlin, assembleDebug e upload do artefato.
- Artefato #35: Lyravoxen-Android-APK-debug, ID 15674401079, ZIP 9.577.764 bytes, expiração 17/12/2026.
- Branch de trabalho: feature/android-foundation.
- Nenhum arquivo Windows foi alterado e nenhum merge foi realizado.

### Implementação Android realizada nesta etapa
- ExternalDesktopController.kt agora recebe callbacks para navegação e avanço/retorno entre blocos de letra.
- O workspace no display externo oferece as mesmas seções da navegação Android (Ao vivo, Letras, Próxima, Bíblia e Ajuda); ao selecionar uma seção, a tela principal do telefone acompanha a seleção.
- Na seção Letras, os comandos Bloco anterior/Próximo bloco alteram o bloco ativo na tela do telefone e atualizam a saída ExternalProjectionController.
- DesktopSnapshot agora carrega os blocos e o índice ativo, mantendo telefone e Presentation sincronizados.
- MainActivity.kt conecta a seleção externa e a navegação dos blocos ao estado real já existente.
- Correção preventiva: callbacks foram passados explicitamente ao objeto DesktopPresentation, evitando referência inválida da classe aninhada ao controlador externo.

### Commits desta etapa
- d01727b194dace218aa4241b4bd58a25074ebd64 — navegação e controles de blocos no display externo.
- 6c6f815ae761355f3b71e6046c8b977a9994e32d — integração com o estado compartilhado de MainActivity.
- 756a4be10800f325a55c798bd661dd87973bc206 — passagem correta dos callbacks para Presentation.

### CI desta etapa
- Run #37, ID 47011715739, foi cancelado automaticamente após novo push corretivo; não é build aprovado nem falha de compilação.
- Run #38, ID 47011760096, acionado para o commit corretivo; estava na fila na última consulta. Aguardar o resultado final e confirmar artefato antes de distribuir.

### Pesquisa técnica complementar
- Media3/ExoPlayer + MediaSessionService é a arquitetura Android oficial recomendada para reprodução local e em segundo plano; Media3 é open source e distribuído sob Apache 2.0. Será a base preferida para o futuro player Android, sem APIs pagas.
- Storage Access Framework permite selecionar MP3/WAV sem permissão ampla de armazenamento; é necessário persistir a autorização URI para acesso após reiniciar o aparelho.
- XDesk é GPL-3.0 e foi estudado apenas como referência de UX/arquitetura; não foi copiado nem incorporado.
- DisplayLink continua dependente de hardware genuíno e do Presenter oficial; não é solução universal para hubs HDMI comuns.

### Estado honesto e pendências
- O display externo agora tem navegação ligada ao workspace do telefone e controle funcional de blocos de letra; ainda não é paridade completa com o Windows nem uma área operacional independente para player, fila, Bíblia e biblioteca.
- O receptor Web permanece somente leitura nesta etapa.
- Ainda falta implementar player local Android com serviço de mídia, biblioteca de áudio persistente/offline, fila local, sincronização independente, Bíblia/cache robusto e controles operacionais completos no display externo e receptor Web.
- O teste físico integrado continua pendente; não há validação de HDMI/DeX/DisplayLink em aparelho real.

### Próxima ação
1. Confirmar Run #38 e baixar o artefato correspondente ao commit 756a4be se aprovado.
2. Implementar player local Android com Media3, MediaSessionService e seleção de arquivos pelo Storage Access Framework, preservando as funções já existentes.
3. Migrar fila e estado operacional para serviços locais, para que Android funcione sem PC/Windows.
4. Evoluir o display externo e receptor Web para consumir a mesma fonte de estado e ações locais.
5. Atualizar este registro após cada etapa e manter o trabalho exclusivamente em feature/android-foundation.

Regra de isolamento mantida: não tocar em main, não alterar arquivos Windows, não copiar código GPL/proprietário sem análise de licença e não declarar teste físico sem realizá-lo.
### Referências técnicas abertas consultadas
- AndroidX Media3 / ExoPlayer, player básico: https://developer.android.com/media/media3/exoplayer/hello-world
- MediaSessionService e reprodução em segundo plano: https://developer.android.com/media/implement/playback-app
- Storage Access Framework e permissões persistentes de URI: https://developer.android.com/training/data-storage/shared/documents-files
- Otimização Jetpack Compose para aparelhos modestos: https://developer.android.com/develop/ui/compose/performance
- Referência de desktop externo/wireless XDesk (GPL-3.0; não incorporado): https://github.com/n2ray/xdesk
- Exemplo aberto de player Android Media3/Room/MediaSessionService para estudo comparativo: https://github.com/skaftab-in/android-music-player
## 03/12/2026 — prioridade DeX física e shell desktop

### Direção confirmada pelo usuário
- Prioridade principal: conectar o celular fisicamente a um dock/adaptador com HDMI/VGA/USB/rede e abrir o desktop próprio do Lyravoxen no monitor, com experiência semelhante ao DeX.
- Receptor por Wi-Fi/LAN/TV Box é alternativa complementar; não substitui o dock físico.
- Buscar compatibilidade máxima com celulares econômicos e antigos, investigando DP Alt Mode, DisplayLink USB Graphics e padrões legados MHL/SlimPort/MyDP quando disponíveis no hardware.
- Preservar Windows e trabalhar exclusivamente em `feature/android-foundation`.

### Pesquisa técnica comprovada
- Android 16 QPR3 trouxe connected-display desktop windowing a modelos suportados, mas não é universal nem requisito para o shell próprio do Lyravoxen.
- Synaptics DisplayLink Presenter funciona em Android 5.0+ com USB Host/OTG e adaptador/dock DisplayLink real; documentação de suporte indica um monitor até 1080p, enquanto a ficha atual do Play Store anuncia até 4K. Usar 1080p como alvo conservador até teste.
- DisplayLink pode espelhar a tela ou exibir conteúdo apresentado por apps; `Presentation` já é a API usada no Lyravoxen e precisa ser validada com o Presenter real.
- Ethernet USB do dock não é suportada pelo Presenter; manter Wi-Fi para rede. USB Host e carregamento simultâneo variam entre dispositivos e docks.
- MHL/SlimPort são padrões legados dependentes de suporte físico no aparelho; não podem ser habilitados por software em qualquer telefone.
- Dextop e Android Display Extend foram encontrados como projetos de referência GPL-3.0; não foram copiados nem adicionados ao app.

### Alteração de código desta etapa
- Commit `d5a5b2bdf8c1288b995d2addacb883dd6f4782ca`: `ExternalDesktopController.kt` recebeu shell externo mais próximo de desktop DeX, com barra superior, lançador lateral de aplicativos, área principal e barra de tarefas inferior persistente.
- Mantidos os callbacks já conectados para navegação entre seções e avanço/retorno dos blocos de letra.
- CI acionado: Android APK build #39, run ID `47012660683`, commit `d5a5b2b`; estado inicial em andamento.

### Validação anterior confirmada
- Run #38, ID `47011760096`, commit `756a4be10800f325a55c798bd661dd87973bc206`, concluiu com sucesso em Kotlin compile, assembleDebug e upload.
- Artefato #38: `Lyravoxen-Android-APK-debug`, ID `15674861561`, 9.583.456 bytes, SHA-256 `5edfa4877713796eaa2c4c4331c7c80cc3d28399492b0deb0c8864c8f23fa115`, expira 17/12/2026.

### Próxima implementação
1. Confirmar build #39 e obter o APK se aprovado.
2. Adicionar diagnóstico de displays (nome, resolução, estado, flags/categoria), detecção de conexão e tratamento robusto de reconexão.
3. Garantir adaptação do desktop a resoluções 720p/1080p e proporções 4:3/16:9, com mouse e teclado.
4. Implementar player local e estado único de operação; ligar as seções do desktop a ações reais, sem controles cenográficos.
5. Planejar teste DP Alt Mode e DisplayLink com aparelhos/docks reais antes de declarar compatibilidade.
### Compatibilidade mínima Android — atualização
- `android/app/build.gradle.kts`: `minSdk` foi reduzido de 26 para 23 (Android 6.0), para ampliar o alcance em aparelhos de entrada e antigos sem forçar agora a troca das versões Compose/Activity já utilizadas.
- A Synaptics anuncia DisplayLink Presenter para Android 5.0+, mas o Lyravoxen neste momento exige Android 6.0+. Uma redução adicional para API 21 será avaliada separadamente, após auditoria de todas as dependências AndroidX atuais e teste de build.
- Referências: Compose permite configurar API 21 ou superior em projetos compatíveis (https://developer.android.com/develop/ui/compose/setup); Media3 1.9.0 elevou minSdk a 23 (https://github.com/androidx/media/blob/release/RELEASENOTES.md); AndroidX atualmente adota API 23 como padrão para novas bibliotecas (https://developer.android.com/jetpack/androidx/versions).

### Correção de arquitetura da saída externa
- O app possuía dois objetos `Presentation` concorrentes no mesmo monitor: o desktop completo e uma projeção de texto independente. Isso poderia sobrepor janelas e confundir a saída.
- `MainActivity.kt` agora encaminha Abrir/fechar desktop ao próprio `ExternalDesktopController`; a projeção de texto acompanha o estado do desktop. A segunda apresentação independente foi retirada do fluxo ativo.
- `ExternalDesktopController.toggle()` controla a única apresentação e impede reabertura automática quando o usuário a fecha manualmente. Desconectar/reconectar o monitor continua sendo tratado pelo listener de display.

## 03/12/2026 — validação do build #44 e diagnóstico de hardware

### CI
- Run #44, ID `47014034619`, commit `cb1275c43e181ca3aa734d45c1a1171cf06ad905`: sucesso em compilação Kotlin, geração do APK e upload.
- Artefato `Lyravoxen-Android-APK-debug`, ID `15674848548`, 9.646.996 bytes, SHA-256 `4a454444fb77dff9dbe3d2c673dcb87a4f633a4d267299f944e9568f9df37336`, expira em 17/12/2026.
- Este build valida o shell externo anterior e a correção dos imports; não inclui ainda o diagnóstico adicionado depois.

### Implementação de diagnóstico
- Commit `f254c28b2775fca79e7c5837db325e9468cf6880`: Ajuda ganhou diagnóstico local com fabricante, modelo, dispositivo, versão/API Android, ABI, declaração de USB Host, dispositivos USB enumerados e telas detectadas com resolução/refresh/flags/estado.
- Relatório pode ser atualizado e copiado. Não exige permissão ampla de armazenamento.
- Limite explícito: USB Host/OTG não comprova DP Alt Mode; a API pública não consegue afirmar que qualquer USB-C transmite vídeo. A confirmação DP Alt Mode ainda depende de documentação do fabricante ou teste físico.

### Adaptação ao desktop Android nativo
- Commit `c030828d2a3f6118d69f205f1049c4facfdc5b18`: atividade Android declara `resizeableActivity=true`, para permitir redimensionamento e janelas livres em sistemas que oferecem desktop/multi-window.
- Android documenta suporte desktop/connected display somente em aparelhos compatíveis; não é universal. A aplicação deve adaptar a UI ao tamanho real da janela e pode usar Presentation para uma segunda tela quando o sistema a expõe.
- Recomendação de interação: suporte consistente a teclado, mouse, trackpad, foco, hover, navegação Tab/setas e atalhos para controles de mídia.

### Pesquisa técnica refinada
- Android 16 QPR3 connected-display desktop é disponibilizado em modelos compatíveis, não em todos os aparelhos Android.
- Android AOSP desktop windowing depende de configuração OEM e elegibilidade da tela; não pode ser habilitado por um APK comum em todos os aparelhos.
- Android `Presentation` é API pública para conteúdo secundário; o contexto e recursos são dimensionados para a tela de destino.
- DisplayLink Presenter oficial descreve espelhamento externo via USB/OTG; limitações oficiais incluem um monitor até 1080p, restrições de vídeo protegido, Ethernet USB não suportada e possível conflito entre USB Host e carregamento. Não prometer que ele entrega uma segunda área de trabalho independente em qualquer aparelho.
- Próxima pesquisa/implementação deve separar explicitamente: (1) desktop nativo do sistema; (2) desktop próprio Lyravoxen em display secundário DP Alt Mode; (3) saída DisplayLink por espelhamento com interface Lyravoxen otimizada; (4) receiver LAN como último recurso.

### Próximas tarefas
1. Confirmar build do diagnóstico e manifesto.
2. Evoluir o modo espelhado de desktop para DisplayLink sem fingir que é uma Presentation independente.
3. Implementar atalhos de teclado e interação mouse/trackpad no desktop externo.
4. Consolidar estado operacional Android único (player, fila, letras, Bíblia, biblioteca) e conectar o desktop às ações reais.
5. Testes automatizados e matriz por família de hardware; sem teste físico, status permanece “não validado”.


### Interação com teclado no desktop externo
- Commit `0fe09485e7138f362b41446db46e6dce4793daaf`: Presentation agora aceita teclas de navegação para blocos de letra e teclas F1–F5 para alternar as áreas Ao vivo, Letras, Próxima, Bíblia e Ajuda.
- Setas esquerda/direita e PageUp/PageDown avançam/retornam blocos. Ações são encaminhadas ao estado do workspace no telefone.
- Ainda falta testar teclado/mouse físicos e implementar atalhos de reprodução quando o player Android local estiver implementado.


### Layout adaptável para monitores menores e tablets — 03/12/2026
- Commit `bfce4da5446ac573312508db3c4be5f36b975269`: breakpoint principal do workspace Android passou de 850dp para 600dp.
- Motivo: aparelhos e monitores conectados com densidade alta podem reportar largura lógica inferior a 850dp mesmo em 720p; 600dp é um limiar mais inclusivo para ativar a disposição em duas colunas/desktop. O shell externo Presentation permanece separado e já usa layout próprio.
- A mudança precisa ser validada visualmente em 4:3, 16:9, 720p, 1080p e diferentes densidades; o breakpoint não garante que todos os painéis tenham proporção ideal sem esses testes.
- CI associado: run #48, ID `47014874054`, commit `bfce4da`; aguardar conclusão.


## 03/12/2026 — CI #48 e tratamento de hot-plug

O build #48 (run ID 47014874054) foi concluído com sucesso em bfce4da5446ac573312508db3c4be5f36b975269. A compilação, geração do APK e upload foram aprovados. Artefato debug ID 15675414934; SHA-256 9c72fb101ef8a72f58979b10f4d7854b12051b0ca5e3ff5f08116985efccbb63.

Depois desse build, o controller foi atualizado para selecionar o monitor Presentation ligado com maior resolução, verificar validade/estado em hot-plug e alterações de display, e recuperar a janela quando o monitor é removido ou reconectado. A Ajuda distingue explicitamente o modo Presentation independente do modo de espelhamento DisplayLink Presenter, recomendando paisagem para espelhamento. Commits: 7bd45dc0a2d2d38c6f1bd1fb3f8e4bd1d9221a35 e a50fbdc77d3f5c2f02b4ac779b7b8359c6371f9a. Aguardar próximo CI para validar esses dois commits.

O breakpoint 600dp é uma heurística inicial, não garantia de layout perfeito em toda densidade, proporção ou resolução. Validar 4:3, 16:9, 720p, 1080p e escalas de densidade distintas. Compatibilidade física depende de modelo, porta, chipset, dock e firmware; a compilação não comprova sinal HDMI.


## 03/12/2026 — primeira integração do player local

Implementada a estrutura inicial de reprodução local Android: dependências Media3 ExoPlayer/MediaSession 1.5.1; LocalAudioService como MediaSessionService; serviço foreground mediaPlayback no manifesto; seletor SAF com permissão URI persistente; botões de reprodução/pausa na área Letras; restauração da URI selecionada ao reconectar ao serviço. A seleção de áudio é local e não extrai áudio do YouTube nem copia automaticamente o arquivo selecionado.

CI #56 (run ID 47015797001, commit 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1) estava na etapa de compilação Kotlin na última verificação. Portanto, compilação, APK e reprodução ainda não estão confirmados. Próximos testes: build; serviço/notification; seleção e reprodução de MP3/WAV; persistência após fechar/reabrir; foco/áudio em segundo plano; depois fila e sincronização de letras.


## Validação CI #56 — player local Android

O CI #56 (run ID 47015797001) terminou com sucesso. Compilação Kotlin/Compose, assembleDebug e upload do APK aprovados. Commit: 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1. Artefato ID 15676901156, 12.766.434 bytes, SHA-256 5b0b3dd83c948ab8d8d154c5b7d28984571e0fc42028b0a397d9be17949db218. O build valida compilação/empacotamento, não reprodução física nem funcionamento de áudio em segundo plano. O teste real em aparelho permanece pendente.


## CI #60 — fila de áudio local

CI #60 (run ID 47016349727) aprovado no commit ccf1cc560dbf75084ddc05fa8f3432733e79689f. Kotlin/Compose, assembleDebug e upload passaram. Artefato ID 15677895643; 12.770.426 bytes; SHA-256 d40cd5668fa64c7bfbf159d11f1ebc93947c3d76662f35568df14e974a6960bd. A UI local agora suporta seleção múltipla de faixas SAF, fila de áudio e navegação anterior/próxima. Testes em hardware real continuam pendentes.


## CI #62 — restauração idempotente da fila

CI #62 (run ID 47016799403) aprovado no commit 67c82ab594839d1a4ff8a402e06b563f936fc513. Compilação, APK e upload concluídos. Artefato ID 15676766606; 12.770.596 bytes; SHA-256 fa69dc48cca3ccfa74f919a8c430491c15f72e0e2c4870a52824adbc8a8bcde0. A restauração compara as URIs salvas com a fila do MediaController, preservando a fila ativa quando já corresponde ao armazenamento. Próxima tarefa: controles sincronizados de áudio na janela desktop externa.


## CI #67 — MediaSession compartilhado com Presentation

CI #67 (run ID 47017463145) passou após correção do import Context que causou falha no #66. Commit: 11bdc9870534f839c51f6434c62fb42bc2ecf893. Artefato ID 15677534196; 12.775.276 bytes; SHA-256 5f5d6babaca345b60386776b5b5a4d9a401815c6f6d421b1fdeceda352cab651. O shell externo exibe metadado/estado do áudio e aciona play/pause no mesmo MediaController do telefone via callback compartilhado. Tecla Media Play/Pause também suportada. A validação CI não substitui teste real.


## CI #72 — controles de faixa no desktop externo

CI #72 (run ID 47017970525) aprovado. Commit: a554a3c0797bc1edf5035e069880d36a60307b5b. Artefato ID 15677653006; 12.776.784 bytes; SHA-256 434e4fb70e91d892175168c84e214529025836fc8c4ab83d497a95c39034ccf7. O shell Presentation tem faixa atual e botões anterior/tocar-pausar/próxima, ligados ao MediaController do telefone; navegação anterior/próxima é desativada para fila com até uma faixa. Teclas multimídia suportadas.


## CI #78 — JUnit no pipeline Android

CI #78 (run ID 47018478049) passou no commit 394f963d2d13bf8ec61826f8a45d71668fb31c55. A etapa 1 executa compilação e :app:testDebugUnitTest; os testes de AudioQueueStore passaram. Etapas assembleDebug e upload também aprovadas. Artefato ID 15678635589; 12.777.728 bytes; SHA-256 42c93a02c80502c0fe1fe6f71080abbff79cd9e59734cd8d399305d53a17099e. A partir daqui, cada alteração Android é verificada por testes unitários de fila antes de gerar APK.


## CI #81 — breakpoint e composição compacta Presentation

CI #81 (run ID 47019065295) passou no commit 760164254751624fb88f18ad7fb2ba19a05308ad. Artefato ID 15678487200; 12.777.886 bytes; SHA-256 c78b1147e14ff097dc1c478f4f05f89981bde54952c334ef7defa71d53aa29d5. DesktopWorkspace usa BoxWithConstraints e modo compacto para largura abaixo de 900dp ou altura abaixo de 540dp: reduz menu, margens e fontes, simplifica rodapé. Teclas de navegação foram ajustadas para preservar foco com setas simples. Ainda é necessária inspeção visual em 4:3/16:9 e densidades reais.


## CI #85 — persistência de áudio por música

CI #85 (run ID 47019786826) aprovado. Commit d0d8877854b83455e32738fdfa67d41cd386235e. Testes JUnit, assembleDebug e upload concluídos. Artefato ID 15677649969; 12.780.298 bytes; SHA-256 3011d712427161d5e4fb2073674c79926c9800debb88d9dc33c35238b2ba7541. Modelo SavedSong acrescenta audioUris opcional, com compatibilidade para JSON antigo. Salvar grava associação da fila local; carregar reconstitui a fila e prepara MediaSession; música sem áudio limpa fila anterior. Requer validação física das permissões URI.


## CI #87 — persistência de fila por música

CI #87 (run ID 47020334921) concluído com sucesso no commit 137a619ec1558a0c213900a0e75438c8ca38febc. A primeira execução encontrou HTTP 429 no Maven Central; o retry passou em compilação, testes JUnit, assembleDebug e upload. Artefato ID 15678519720; 12.780.471 bytes; SHA-256 4506ee952876eeedff04e44cabc616397dd27133545fcba5e1eba845d6500b9b. A biblioteca exibe contagem de faixas vinculadas por música.


## 2026-12-03 — desktop externo contextualizado por área

### Implementação
- DesktopSnapshot passou a transportar bibleReference, bibleVersion, bibleText, nextQuery e remoteStatus.
- DesktopWorkspace agora escolhe o conteúdo de acordo com a seção: bloco ativo de letra, leitura bíblica formatada, estado do controle remoto ou pesquisa da próxima música.
- MainActivity preenche o snapshot completo com a Bíblia atualmente carregada, versão selecionada, pesquisa e estado remoto.
- Removida a atualização parcial redundante da Presentation em outro LaunchedEffect; o receptor Web continua recebendo seu próprio snapshot.
- Corrigido texto do cartão de ambiente para não presumir transporte físico específico.
- Acrescentado teste JUnit para codificação normalizada e idempotente da fila SAF.

### Commits e validação
- 80fe2d6b3ab7610516791e54b1d6aee6f216f97d — renderização contextual do desktop.
- b265f8bdd8c74b36c4fd5cdf6511cc0ec785ea14 — sincronização dos campos da aplicação.
- 3a6424597e16a7dac3126bd42092b7a4c7700f7e — teste da fila.
- CI #93 (47021567591) cancelado por push posterior. CI #94 (47021607817) em andamento na última consulta. A aprovação depende de compilação Kotlin, testes JUnit, assembleDebug e upload.

### Limites
A compilação não substitui validação em aparelho real. O desktop contextual ainda não representa paridade completa com todas as operações Windows; o áudio local e sua fila já são operações Android, enquanto comandos de Ao Vivo/Próxima ligados ao PC continuam dependentes da conexão remota.


## 2026-12-03 — contexto de densidade da Presentation e matriz de breakpoints

- `DesktopPresentation` agora instancia `ComposeView(this@DesktopPresentation)`, usando o contexto/configuração do display secundário para densidade e recursos.
- Relatório de Ajuda informa dimensões físicas em px, dimensões lógicas em dp e densityDpi de cada tela, além de resolução e taxa de atualização.
- Adicionado `DesktopLayoutProfileTest`: valida 4:3, 16:9 720p e 1080p, telas com menos área lógica devido à densidade, retrato e limite exato do breakpoint expandido.
- Commits: `fbaa7dc97e34f3adbbacb8b1742ed561580c4a6b`, `59d6bbe423d66adeec710ae04bf807414581bce0`, `b09a3a7855cc7213967708728ace4f153426b31a`.
- CI #100 (`47021989090`) compila o estado completo e estava em andamento. Execuções anteriores foram canceladas por pushes mais recentes; não representam falhas de código.


## 2026-12-03 — consolidação da continuidade após build #101

- Branch: `feature/android-foundation`.
- Commit compilado no Android APK build #101: `f42fff3767c55e22430cc2f269b78c2b763852a7`.
- Run ID `47022361130`: job único concluiu com sucesso; etapas de compilação Kotlin/recursos/testes unitários, geração do APK debug e upload passaram.
- Mudança de código do build #101: `ExternalDesktopController.kt` cria Context associado ao display conectado e usa-o no ComposeView da Presentation, para aplicar densidade/recursos do monitor corretamente.
- O HEAD foi posteriormente avançado apenas por documentação para `b3ea4fa31cc5e6a0c662bc17bd4edb6ce21c9621`.
- Auditoria do HEAD identificou serviços já presentes: Media3/MediaSession, áudio SAF, fila persistida, biblioteca local, cliente remoto, Bíblia Midvash/cache, desktop Presentation e receptor web. Ainda é necessária validação funcional e física.
- Criado `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md` com arquitetura observada, limites, decisões do usuário e sequência de engenharia.
- Próxima etapa: desktop externo confiável em ciclo de vida/hot-plug/entrada teclado-mouse/estado compartilhado e diagnóstico de recursos USB/display; depois robustez dos módulos locais.
- Nenhum arquivo Windows nem `main` foi alterado.


## 2026-12-03 — diagnóstico físico e testes de alegação de compatibilidade

- Criado serviço `AndroidDisplayDiagnostics.kt` para relatório JSON de fabricante/modelo, versão, USB Host/dispositivos e display IDs/categorias/estado/resolução/densidade/refresh/rotação.
- `HelpScreen` usa o serviço estruturado e mantém atualização/cópia do relatório.
- Criado `DisplayCompatibilityClaims.kt` e testes unitários que exigem evidência independente para DP Alt Mode, DisplayLink e padrões legados.
- Builds intermediários #102–#104 cancelados por novos pushes; run #105 estava in_progress e ainda sem artefato na última consulta. Último commit observado para integração da UI `29311e6600fc53ebb1a7d5b3d2c8141c9766a3b8`; consultar novo run para esse HEAD antes de declarar sucesso.
- O trabalho permaneceu na branch Android, sem edição intencional do Windows ou merge em main.


## 2026-12-03 — falha #107 identificada e corrigida

- #106 e #107 falharam na tarefa `:app:compileDebugKotlin` por uso inválido de `display.realSize` no `AndroidDisplayDiagnostics.kt` (linhas 82, 95, 96); não era problema do Gradle/SDK.
- Corrigido no commit `8d12c9c6876132a1a111686939af4183989f9bdc`: removida chamada não suportada e adotados `Display.Mode` e `DisplayMetrics` como fontes de dimensão.
- Alterada concorrência do workflow para enfileirar builds (`cancel-in-progress: false`). Validar o run do commit corrigido antes de declarar sucesso.



## 2026-12-03 — build #108 e endurecimento do desktop externo

- Build #108 (run `47025030684`, commit `8d12c9c`) aprovada: compilação Kotlin/recursos + JUnit, assembleDebug e upload. Artifact ID `15679949063`; 12.784.875 bytes; SHA-256 `4118bb082d51baada9a089e9b10894b2f5745831c51514ae5275e8c0b8b5d30b`; expira em 17/12/2026.
- Causa #106/#107: uso inválido de `Display.realSize`; correção usa Display.Mode e DisplayMetrics.
- Commit `355cdb7`: `DesktopPresentation.onStop()` notifica controlador, remove referência obsoleta e recupera a apresentação se o controlador estiver ativo e o usuário não tiver fechado manualmente.
- Commit `e9c12ec`: seleção usa primeiro display válido/ligado na ordem de preferência do `DisplayManager`, não maior resolução arbitrária.
- Commits `01edb39`, `991cfc0`, `1c0fb81`: políticas puras de seleção e recuperação e JUnit `ExternalDisplayPolicyTest` cobrindo preferência, filtros de display, recuperação e fechamento manual.
- Ajuste de concorrência `809bc74`: grupo do workflow baseado em `github.run_id`, porque grupo por branch/ref mantém somente uma execução pendente e pode substituir pendentes anteriores.
- Consultar runs #109 em diante antes de considerar essas mudanças aprovadas; builds canceladas antes da execução não contam como falha de código.
- Pesquisa técnica e limites em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`; registro de continuidade em `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-108.md`.
- Ainda não homologado em hardware: DP Alt Mode, docks/PD, DisplayLink, hot-plug, foco/teclado/mouse e áudio físico. CI não substitui teste real.



## 2026-12-03 — build #109 e resiliência do desktop externo

- Build #109 (run `47025432589`, commit `355cdb79087ea34c33a8b4c342fd3acd67e6b324`) passou em Kotlin/recursos + JUnit, assembleDebug e upload. Artifact `15680343771`, 12.785.630 bytes, SHA-256 `ce61154d7d33e07177cd05b20ab34af3fdda5eb55af0e5f7afb75544ad1da0aa`, expira 17/12/2026.
- `DesktopPresentation.onStop()` notifica o controlador para limpar estado obsoleto e tentar recuperar se o app estiver ativo e o usuário não tiver fechado manualmente.
- Seleção do display agora preserva a ordem de preferência do Android; políticas puras e JUnit verificam escolha, filtros e recuperação.
- Pipeline usa `github.run_id` como grupo para não substituir execuções pendentes da mesma branch/ref.
- ComposeView externo solicita foco inicial; em validação no #115.
- Presentation usa o contexto de janela próprio do Dialog para Compose/densidade; o seletor evita o display que já hospeda a Activity, para coexistência com sessão desktop Android 16; #116 em validação.
- Diagnóstico USB identifica VID/nome potencial DisplayLink como indício, sem alegar driver/vídeo; evita divisão por densidade zero e tem testes JUnit; #117 em validação.
- Runs #113–#117 precisam concluir antes de declarar HEAD aprovado. Consulte `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-109.md` e `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.
- Não há homologação física de HDMI/DP, dock/PD, DisplayLink, mouse/teclado ou hot-plug.



## 2026-12-03 — correção da pesquisa DisplayLink Direct 2.1.0

- A conclusão anterior de que Android USB não-rooted não estava disponível foi supersedida. DisplayLink Direct 2.1.0 (16/11/2026) suporta apps Android de produção sem root, usando `UsbManager` + JNI + libusb para anexar adaptador e enviar frames diretamente; multi-display é suportado.
- Isso abre rota potencial de desktop Lyravoxen independente em dispositivos ARM64 com USB Host/OTG e adaptador DisplayLink, mesmo sem DP Alt Mode. SDK API21+; libusb >=1.0.27; USB 3.2 Gen1 recomendado.
- Core proprietário/fechado e licença com restrições de finalidade/redistribuição em object code para chips Synaptics. Não adicionar binários ao APK sem confirmar termos e eventual custo.
- Pesquisa e plano de protótipo em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`; matriz em `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.



## 2026-12-03 — build #118 aprovada

- Run `47025980823`, commit `ef4a1b39c14909f41f5c10873fd01bf8aa01c249`: Kotlin/recursos + JUnit, assembleDebug e upload aprovados. Artifact `15681382171`, 12.788.741 bytes, SHA-256 `879db1ae8b71849d26e7e02dc9fdac81e95ac94fd06a7ee55787f93c4a315731`; expira 17/12/2026.
- `ComposeView(getContext())` corrigiu o erro de tipo #116/#117; #118 também contém exclusão do display que hospeda a Activity, políticas puras de seleção/recovery e testes, foco inicial e diagnóstico USB DisplayLink indicativo.
- Builds #113/#114/#115 aprovadas. #116/#117 falharam pelo Context, sem outros erros reportados; #118 validou correção.
- DisplayLink Direct 2.1.0 é nova rota potencial sem root para output independente em USB Host/ARM64; licença proprietária e distribuição/custo precisam ser esclarecidos. Não integrar ainda.
- Ver `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-118.md`, `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md` e `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.
- Não há homologação física de DP/HDMI/DisplayLink nem teste físico de mouse/teclado.



## 2026-12-03 — build #119 aprovada

- Run `47026550123`, commit `6bd765eca3a4719b01fb62352eabc332d8e3d4f3`: Kotlin/recursos + JUnit, assembleDebug e upload aprovados. Artifact `15681684005`, 12.788.865 bytes, SHA-256 `f8fab44e8583c89f3e4da331889c41d2ff297fd7ebe03fabedd78cf94ac5bbd7`.
- Verificação do monitor atualizada para consultar `DisplayManager.getDisplay(displayId)` e não depender de Display cacheado; abertura manual/automática usa contexto consistente.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-119.md`.



## 2026-12-03 — build #120 aprovada: interface completa no monitor externo

- Run `47026840870`, commit `5903ebfd8ff0faafd769ac2f8f42fe51bee2a170`: Kotlin/recursos + JUnit, assembleDebug e upload aprovados. Artifact `15681562626`, 12.806.025 bytes, SHA-256 `08df808ef21877d96da346e8eeec779233da7686b832b106517ffb499faded50`.
- A Presentation aceita uma função Compose viva e renderiza o MainPanel completo com os estados do telefone, não só o dashboard snapshot. Interface externa oferece tabs, letras, Bíblia, Próxima, Help, biblioteca, áudio e controle remoto.
- #121 adiciona owners da Activity ao ComposeView; #122 extrai política de atalhos e JUnit. Aguardando CI.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-120.md`.



## 2026-12-03 — plano de testes físicos

- Adicionado `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md` com validação por modelo/variante: DP Alt Mode, dock/PD, 720p/1080p, 4:3/ultrawide, teclado/mouse, áudio, WebView, offline, hot-plug, sleep/wake e thermal.
- DisplayLink Direct permanece gate de licença/produção/custo; sample oficial Android exige API36+ ARM64; SDK base documenta API21+. libdlo/udlfb só cobre hardware antigo DL-1x0/DL-1x5.



## 2026-12-03 — builds #124 e #125 aprovadas

- #124 run `47027678038`: lifecycle host Activity + teste de recovery; artifact `15682715860`, SHA-256 `8d19a949348ab239871d4d8bd2a2501067d6cf6063d3a2be50b2ca87a1b02ce9`.
- #125 run `47027795874`: Ajuda com atalhos externos; artifact `15682765822`, SHA-256 `015fce18c6ed9923c2da3bf82fc00993434c7c04ad864f3a8d8176745d28ea4f`.
- #126 implementa LifecycleOwner/SavedStateRegistryOwner próprios para a Presentation; #127/#128 layout responsivo por dp; aguardando validação.



## 2026-12-03 — compatibilidade por SKU Xiaomi

- Atualizada matriz com Xiaomi 15 (saída cabeada documentada) e exclusões oficiais de DP Alt Mode para Xiaomi 15T, POCO F7/F8 Pro/X7, Redmi Note 15/15 Pro+ e Redmi 15C. Xiaomi Pad Mini exige porta USB-C específica.
- Ver `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.



## 2026-12-03 — atualização de matriz de compatibilidade por SKU

- Adicionadas evidências oficiais Samsung DeX wired, Motorola Smart Connect Wired Display e Xiaomi wired-video/DP Alt Mode por modelo exato, incluindo exceções e aparelhos wireless-only.
- Ver `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`; nenhum desses modelos foi ainda homologado fisicamente pelo Lyravoxen.



## 2026-12-03 — Google Pixel wired video

- Matriz inclui Pixel 8 e posteriores como saída cabeada oficial DP/HDMI–USB-C; ressalva: documentação confirma mirroring/projection, não desktop multiwindow. Ver `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.



## 2026-12-03 — builds #130/#131 aprovadas e ajuste CI

- #130 `47028342107`: JUnit para layout ultrawide, artifact `15682428915`, SHA-256 `eaa8f98ba2777da5accad0e0bc68d1e989daf2b5a276925130a74f6f3d0c9f68`.
- #131 `47028383113`: diagnóstico diferencia DisplayLink Presenter e Direct 2.1.0, artifact `15682346917`, SHA-256 `b3b0aaebf2e0d31d3a5ab1014c9b33b028ad54204481d8b80334bc9c801eaeac`.
- #129 falhou por HTTP 429 do Maven Central. #132 limita workers Gradle a dois e desativa paralelismo para reduzir pressão de resolução de dependências.



## 2026-12-03 — build #132 aprovada

- Run `47028835434`: success, artifact `15682117667`, SHA-256 `4bcf387dc4725aad8810a0e6ca15bfc127ceb90b0bb9569184ce57c0855174ba`.
- Gradle `parallel=false`, workers=2, workflow `--max-workers=2`; reduz pressão de resolução Maven após #129 HTTP 429.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-132.md`.



- Índice consolidado de builds e artefatos #119–#134: `docs/ANDROID_BUILD_INDEX.md`.



## 2026-12-03 — build #133 aprovada

- Run `47029076285`: success; artifact `15683087648`, SHA-256 `d9075767dd5c76b62e68bc24ab91bfedfd1454df811f14ac5a5f222d325ec085`.
- Ajuda esclarece desktop externo completo, Presenter vs Direct e bloqueio de licença/custo Direct.
- #134 unifica breakpoints; #135 lifecycle guards; #136 USB Host opcional.



## 2026-12-03 — build #134 aprovada

- Run `47029309386`: success, artifact `15682762299`, SHA-256 `7c387c9e0115a0a88ef358e46841e4c919273713755d9eae83fa9ba75bfc0b75`.
- `DesktopLayoutProfile.isCompact(widthDp,heightDp)` unifica breakpoint de telefone e monitor e considera altura/densidade.
- #135 lifecycle guards; #136 USB Host opcional; #137 licença Direct esclarecida.



## 2026-12-03 — build #135 aprovada

- Run `47029475485`: success, artifact `15683755445`, SHA-256 `ba86b9d94fb464582cc075bc316c6d962e8bf37d5ce09a921ec5a18d93f9ebf2`.
- Lifecycle da Presentation tem guardas contra transições duplicadas e save depois de DESTROYED.
- #136 USB Host opcional; #137 atualização da licença Direct.



## 2026-12-03 — build #136 aprovada

- Run `47029512447`: success, artifact `15682717650`, SHA-256 `ca7c3fd60c2e4177b9c98fba9b24f08a5251e2f79404d0e0ddb2b247342ff0f3`.
- Manifest declara `android.hardware.usb.host` como opcional, evitando filtragem de aparelhos sem USB Host.
- #137 atualiza diagnóstico/Ajuda sobre licença Direct.



## 2026-12-03 — DisplayLink Direct: licença e uso em produção

- Revisão confirma modo técnico não-rooted Android, mas EULA limita uso a configuração/teste e deixa ambíguo o runtime/redistribuição em APK público. Não integrar binários até confirmação escrita de licença/custo.
- Ver `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`; contato Synaptics aguarda autorização do usuário.



## 2026-12-03 — build #137 aprovada

- Run `47029803412`: success, artifact `15682388399`, SHA-256 `2b403bab10e8347b08d995f84a619bf4dffd6a8abfab84863eaab8efa7b11a31`.
- Diagnóstico JSON adiciona `production_rights_unconfirmed`; Help explica ambiguidade entre modo técnico não-root e licença de produção Direct.
- Sem binários proprietários integrados; aguarda decisão sobre contato Synaptics.



## 2026-12-03 — build #138: relatórios de teste

- Workflow publica os relatórios HTML/XML de `testDebugUnitTest` em artefato separado com `if: always()`; run `47030423301` aguardando conclusão.



## 2026-12-03 — build #138 aprovada e relatórios JUnit auditáveis

- Run #138 `47030423301`, código `8f1310485ab1fad5eb71ab1a0c067d6244daed33`: compile, testDebugUnitTest, assembleDebug e uploads concluídos com sucesso.
- APK artifact `15681959569`, 12.816.770 bytes, SHA-256 `e5d3205bfac2069b57a7aea8f95ec98df66e28c14c039bd95c7a7a71b1438cc5`.
- JUnit artifact `15682448798`, SHA-256 `abbc251d2f19251ad46bb22488cc9b0ca68716281c351fc1838a99624df67f84`.
- XML: 25 testes, 0 failures/errors/skipped: AudioQueueStoreTest 5; DesktopKeyPolicyTest 3; DesktopLayoutProfileTest 4; DisplayCompatibilityClaimsTest 4; ExternalDisplayPolicyTest 6; UsbDisplayAdapterClassifierTest 3.
- Commit #138 adiciona upload HTML/XML JUnit separado com `if: always()`; nenhuma alteração funcional Android nesse commit.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-138.md`.


## 2026-12-03 — continuidade build #139 (validação pendente)

- HEAD auditado: `458988040b32f32d8ef62ed06ba365dd7cea59fa`; branch `feature/android-foundation`.
- Auditoria do controller identificou que a decisão de manter uma Presentation estava inline e sem teste unitário direto para troca do display preferido, display removido/inválido ou desligado.
- Extraída a regra pura `PresentationConnectionPolicy.shouldKeep`; comportamento mantido: só conservar a Presentation se o mesmo display continuar válido, ligado e ainda for o destino preferido do Android. Caso contrário, descartar a sessão antiga e seguir o fluxo existente de reavaliação.
- Adicionados quatro testes unitários para manutenção, troca de display preferido, display inválido/desligado e ausência de display atual/preferido.
- Alteração restrita a arquivos Android e documentação. Nenhum arquivo Windows, workflow Windows ou `main` alterado.
- Build #139: aguardando GitHub Actions. Não declarar CI aprovado antes do resultado final.
- Teste físico: não executado; nenhum monitor/dock/aparelho foi homologado nesta etapa.


## 03/12/2026 — pesquisa Android Connected Displays e entrada desktop

- Google confirma Android 16 QPR3 connected display em aparelhos suportados, com sessão desktop, janelas livres/maximizadas e compatibilidade de teclado/mouse. É recurso do sistema/OEM em modelos selecionados; não é requisito para o workspace próprio via Presentation e não garante DP Alt Mode em aparelhos arbitrários.
- Diretrizes oficiais recomendam não presumir Display/configuração fixos, reconsultar métricas, adaptar densidade e preservar estado em mudança de display.
- Diretrizes Compose pedem testes de teclado completo (Tab/setas/Enter), foco explícito para composables customizados, clique direito/context menu, hover, scroll e drag-and-drop.
- AOSP recomenda display secundário simulado como etapa de validação multi-display antes do hardware físico. Esse teste não prova saída de vídeo por USB-C/HDMI.
- Fontes: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays ; https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays ; https://source.android.com/docs/core/display/multi_display/testing-dev-environment ; https://developer.android.com/develop/ui/compose/touch-input/input-compatibility-on-large-screens
- Plano SIM-001–SIM-005 incluído em `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`.


## 03/12/2026 — Build #140: navegação desktop por Ctrl+1–5

- Base de código: `3ef69d58b06748bfb1e654f5c85c0c557725eeb3`; build #139 concluído com sucesso.
- Build #139 gerou APK e publicou artefatos: APK artifact `15730238565`, 12.817.050 bytes, SHA-256 `9a4387ecec837c0f361772b9b4e0eba2844c0f0abc5e19a0020af770880aa598`; relatório de testes artifact `15729589036`. Contagem detalhada de testes ainda não inspecionada.
- Implementado Ctrl+1 a Ctrl+5 na política de teclado do desktop para alternar Ao vivo, Letras, Próxima, Bíblia e Ajuda. Sem Ctrl, teclas numéricas continuam livres para digitação.
- Ajuda Android atualizada para apresentar F1–F5 e Ctrl+1–5.
- Teste unitário novo verifica os cinco atalhos e garante que números sem Ctrl não sejam interceptados.
- Build #140: CI pendente; teste físico/teclado real pendente.
- Escopo: Android e documentação; Windows/PC, `main` e merge não tocados.


## 03/12/2026 — descoberta MediaRouter e vídeo USB-C

- Documentação oficial de `Presentation` recomenda MediaRouter como mecanismo para obter o display preferido e reagir a `onRoutePresentationDisplayChanged`; o display recomendado pode mudar sem troca de rota.
- Avaliar MediaRouter como fonte preferencial, mantendo DisplayManager como fallback. Não substituir controller antes de testes em display simulado, HDMI cabeado e rota sem apresentação.
- AndroidX MediaRouter 1.9.0 estável exige minSdk 24; projeto atual é minSdk 23. Preservar API 23 por ora e avaliar API framework legada com cautela, ou aceitar mudança de minSdk só após decisão técnica fundamentada.
- USB Host não cria sinal DisplayPort. DP Alt Mode/USB4 depende de suporte elétrico/hardware no aparelho e no caminho de conexão; evidência e homologação precisam ser separadas.
- Pesquisa completa e fontes oficiais em `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.


## 03/12/2026 — Build #141: modernização coordenada do toolchain Android

- Base: `fcdd14336c09ac896bfcdae19d2873e656dc70cd`.
- Alterações coordenadas: AGP `8.7.3 → 8.13.2`; Kotlin + Compose compiler `2.0.21 → 2.3.0`; Gradle CI `8.9 → 8.13`; compileSdk `35 → 36`; Compose BOM `2024.12.01 → 2026.11.01`.
- Mantidos minSdk `23` e targetSdk `35` para preservar cobertura de aparelhos e evitar mudanças de comportamento de runtime durante a migração de build.
- Motivo: a combinação anterior usava Kotlin 2.0.21 fora da faixa de compatibilidade plenamente suportada com Gradle 8.9/AGP 8.7.3; a nova combinação segue a matriz Kotlin 2.3.0/AGP 8.13.x/Gradle 8.13 e o suporte oficial a API 36.
- Não adicionadas dependências de runtime nem APIs proprietárias. Nenhum código Windows/PC alterado.
- Build #141: CI pendente.
- Risco monitorado: mudanças de resolução de dependências/Compose BOM e possíveis incompatibilidades de compilação; rollback disponível pelo commit anterior sem afetar o build #139 aprovado.


## Build #140 — resultado final

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47125295023 — sucesso.
- Commit: `092c7b0967ea994525194d88714d629c1a5b6b0d`.
- APK artifact `15730384556`, ZIP 12.817.195 bytes; APK interno 13.381.131 bytes; SHA-256 do APK `2ba6e705c0c1a5cee6ca5d09522d173717e1ffde0bb29f3501f3cc66952b8f75`.
- Relatórios artifact `15730449393`, SHA-256 ZIP `42c799013cf154d59769f293591893f787df177d1c0db82bf77383e750ff7901`.
- XML inspecionados: 30 testes, 0 falhas, 0 erros, 0 ignorados, sete classes.


## Build #141 — falha identificada e correção preparada

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47125821011 — falhou na configuração Kotlin antes da compilação de fontes.
- Erro exato: `Using 'jvmTarget: String' is an error. Please migrate to the compilerOptions DSL`, em `android/app/build.gradle.kts:25`.
- Causa: Kotlin 2.3 descontinuou a configuração antiga `kotlinOptions.jvmTarget`.
- Correção commitada em `55f178c80b9b439bf3bd11920b02d93c499accdb`: substituída por `kotlin { compilerOptions { jvmTarget.set(JvmTarget.JVM_17) } }`.
- Build #142 será a validação da correção. Não declarar migração aprovada até CI completo.


## Etapa corrente — build #142
- Corrigido erro do Kotlin 2.3: configuração antiga `kotlinOptions.jvmTarget` substituída pela DSL `compilerOptions.jvmTarget = JVM_17`.
- Commit da correção: `55f178c80b9b439bf3bd11920b02d93c499accdb`.
- Build #142 aguarda GitHub Actions.
- Build #140 permanece como APK estável aprovado (30/0/0/0).
- Próxima ação: confirmar compilação, JUnit, assembleDebug e artefatos #142; corrigir novos erros com logs reais.


## 03/12/2026 — Build #142: correção da DSL Kotlin JVM target

- Base de código: `55f178c80b9b439bf3bd11920b02d93c499accdb`.
- Correção: substituir `kotlinOptions { jvmTarget = "17" }` (erro fatal com Kotlin 2.3) pela DSL `kotlin.compilerOptions.jvmTarget = JvmTarget.JVM_17`.
- Nenhuma mudança de comportamento do app; Java/Kotlin continuam em JVM 17.
- CI #142 em andamento na última consulta: https://github.com/jabesguitar/Lyravoxen/actions/runs/47126177784.
- Build #140 estável: 30 testes, 0 falhas, APK e relatórios publicados.
- Build #141 falhou apenas na configuração do DSL antigo; correção já commitada para #142.
- Próximo: confirmar compilação Kotlin, testes, assembleDebug e upload; se surgir outro erro, tratar pelo log real.


## 03/12/2026 — Build #142: falha AAR metadata; #143: alinhamento completo

- Build #142 falhou em `:app:checkDebugAarMetadata` após a correção da DSL Kotlin. Foram 26 avisos/erros de metadados: Compose Material3 1.5.0, Compose UI/Foundation 1.13.0 e androidx.core 1.19.0 exigem compileSdk 37 e AGP 9.1.0 ou superior; o build estava em compileSdk 36/AGP 8.13.2.
- Evidência: log do run https://github.com/jabesguitar/Lyravoxen/actions/runs/47126177784.
- Correção de matriz commitada para build #143: AGP 9.1.1, Gradle 9.3.1, Kotlin/Compose compiler 2.5.0, compileSdk 37, Compose BOM 2026.11.01.
- Migrado para Kotlin integrado do AGP 9: removido plugin `org.jetbrains.kotlin.android` do root e módulo; mantido `org.jetbrains.kotlin.plugin.compose` alinhado ao Kotlin 2.5.0.
- minSdk 23 e targetSdk 35 mantidos para separar toolchain/API compile de mudanças de runtime.
- CI #143 pendente; registro `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-143.md`.


## 03/12/2026 — Build #143/#144: Kotlin integrado AGP 9

- Auditoria pós-commit #143 identificou que id("org.jetbrains.kotlin.android") ainda permanecia no módulo android/app/build.gradle.kts, apesar do Kotlin integrado do AGP 9.1.1. O plugin antigo conflita com a extensão Kotlin já registrada pelo AGP.
- Correção commitada em #144: removida a aplicação do plugin org.jetbrains.kotlin.android do módulo. O plugin Compose 2.5.0 permanece, e AGP 9.1.1 fornece Kotlin integrado.
- Build #143 estava em execução sobre o commit anterior; resultado final deve ser registrado separadamente. Build #144 valida a remoção do plugin legado.
- Nenhum código de runtime foi alterado. minSdk 23 e targetSdk 35 mantidos.


## 03/12/2026 — Builds #143–#145: Kotlin integrado e preservação minSdk 23

- #143 falhou por plugin org.jetbrains.kotlin.android ainda aplicado em conjunto com Kotlin integrado AGP9; #144 removeu o plugin legado do módulo.
- #144 avançou até Manifest merge e falhou porque Compose Material3 ripple 1.5.0 declara minSdk 24. Não usar tools:overrideLibrary nem elevar minSdk silenciosamente.
- #145 altera somente Compose BOM para 2026.09.00, cuja linha estável inclui Material3 1.4.0/Compose 1.12.1, mantendo minSdk 23. AGP9.1.1, Gradle9.3.1, Kotlin2.5.0, compileSdk37, targetSdk35 e Kotlin integrado permanecem.
- Motivo: preservar instalação em Android 6.0 enquanto mantém toolchain moderno; validação do BOM e das dependências fica a cargo do CI #145.
- CI #145 pendente; APK não aprovado até build completo.


## Build #145 — homologação CI aprovada (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47127482665 — sucesso em todas as etapas: compile resources/Kotlin, JUnit, assembleDebug e upload dos artefatos.
- Commit: `2d8f10a7bdd10edb368b706d2dd1e65d4a794028`.
- APK artifact `15732982212`; ZIP 14.821.947 bytes; APK interno 15.431.731 bytes; SHA-256 `157ea1b30329622073ee99e3713158543a1de4d6e7b7a5404d402387eadaad46`.
- JUnit artifact `15733057022`; sete classes, 30 testes, 0 falhas, 0 erros, 0 ignorados.
- Toolchain validada: AGP 9.1.1 / Gradle 9.3.1 / Kotlin 2.5.0 integrado / Compose compiler plugin 2.5.0 / compileSdk 37 / Compose BOM 2026.09.00 / minSdk 23 / targetSdk 35.
- Classificação: CI e testes unitários aprovados. Não representa homologação física de DP Alt Mode, HDMI, docks, PD, hot-plug ou compatibilidade por SKU.

## Build #146 — atualização Media3 1.11.1

- Atualização isolada de `media3-exoplayer` e `media3-session` de 1.5.1 para 1.11.1, versão estável oficial publicada em 10/09/2026.
- Referência: https://developer.android.com/jetpack/androidx/releases/media3.
- Mantidos minSdk 23, targetSdk 35 e restante do toolchain.
- CI #146 ainda pendente; atualizar resultado após execução.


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

- A configuração anterior usava um input que não existe no reactivecircus/android-emulator-runner; o nome aceito é disable-linux-hw-accel.
- A ação detecta acesso a /dev/kvm. Se indisponível, seleciona -accel off; Android Emulator 37.3.10 exige ANDROID_I_WANT_MY_TCG=yes para aceitar TCG.
- Build #158 instala regra udev para KVM e, quando não acessível, define ANDROID_I_WANT_MY_TCG=yes no GITHUB_ENV. Usa disable-linux-hw-accel: auto e boot timeout 600 s.
- #154–#157 estavam em execução com a configuração anterior; #158 é a primeira execução com os nomes e fallback corretos.
- Não declarar homologação instrumentada até connectedDebugAndroidTest terminar.
- Referências: https://github.com/ReactiveCircus/android-emulator-runner; https://app.semanticdiff.com/gh/pytorch/executorch/commit/a73bcb5ada28292a72e29517aeb83bd0b2396296.


## 03/12/2026 — #158/#159 emulador

- #158: KVM/TCG setup e boot do Android Emulator 37.3.10 passaram; 36 testes unitários aprovados. Instrumentação não rodou porque a action executou cd android e gradle em shells separados, levando o Gradle à raiz sem settings.gradle.
- #159: configurado working-directory: android no reactivecircus/android-emulator-runner; script agora executa somente o comando connectedDebugAndroidTest.
- Resultado #159 pendente. Ainda não há homologação instrumentada de Presentation.


---

## Build #160 — resultado final e diagnóstico
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47138160888.
- Commit: `8992a93d892bb963696134be8f62a0f7f5dd74a8`.
- Compile Kotlin e configuração KVM/TCG passaram; emulador API 35 iniciou.
- `connectedDebugAndroidTest` falhou com `Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test`.
- A Activity auxiliar estava declarada no manifesto androidTest, mas ActivityScenario não consegue iniciá-la como Activity do processo alvo nesse arranjo.
- A Presentation de produção não chegou a ser exercitada; não atribuir a falha ao ExternalDesktopController.
- Relatório artifact 15744965449; APK e upload foram ignorados porque a etapa instrumentada falhou.

## Correção #161 — Activity host no source set debug
- Criado `android/app/src/debug/java/com/lyravoxen/android/data/DesktopTestHostActivity.kt`.
- Criado `android/app/src/debug/AndroidManifest.xml` registrando a Activity somente no APK debug do app alvo.
- Teste usa `instrumentation.targetContext` para Intent e AppOp do pacote alvo.
- Removido `android/app/src/androidTest/AndroidManifest.xml` para não declarar a Activity no pacote de instrumentação.
- Commits: bb84a4f5a3e90acc4e40d4eb5900012b6ddf0590; 632236c52e1a09ecd6281df07015c37d77d9826c; dc843ccb17fc553eb237ea77d4e6f3a33cd2be41; 5999abcb015d145b7968aa587f327c7690d2f8a2.
- CI #161 pendente de confirmação. Não declarar sucesso até o teste instrumentado completar criação/STOP/RESUME/remoção da Presentation.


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


## Build #164 — teste instrumentado multi-display aprovado (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708 — conclusão SUCCESS.
- Commit: `5999abcb015d145b7968aa587f327c7690d2f8a2` (`Remove test APK activity declaration; host now lives in debug app`).
- #161/#164 validado: host de teste no source set debug do app-alvo; declaração redundante do manifesto androidTest removida.
- Etapas: compilação Kotlin, emulador/KVM, `connectedDebugAndroidTest`, geração APK e upload concluídas com sucesso.
- Testes JUnit: 36 testes unitários, 0 falhas, 0 erros, 0 ignorados; 1 teste instrumentado, 0 falhas/erros/ignorados. Total: 37 aprovados.
- Teste instrumentado `presentationFollowsSecondaryDisplayAndHostLifecycle`: display secundário simulado, abertura de Presentation, fechamento em STOP, recuperação em RESUME e fechamento após remoção; duração 6,235 s.
- APK artifact `15743957332`, ZIP 15.124.140 bytes; [download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708/artifacts/15743957332). Digest ZIP: `sha256:45dd43d08140c852bc2b17a012a37840aae6637505b58c30a3dadd4e65fc2141`.
- Relatórios artifact `15744172243`, ZIP 47.698 bytes; [download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47140386708/artifacts/15744172243). Digest ZIP: `sha256:9a6c91f088c4da18084900959f3ed0aace113643f2cb800b21dd536a49da7bbb`.
- Artefatos expiram em 17/12/2026.
- Limite: teste usa display virtual do sistema no emulador API 35. Não comprova HDMI/DP Alt Mode, DisplayLink, energia PD, áudio físico, mouse/teclado físico, sleep/wake ou homologação por SKU.
- APK é debug; assinatura release e teste físico permanecem pendentes.

### Pesquisa de arquitetura — desktop
- Android 16 QPR3 connected displays foi confirmado como disponível em dispositivos suportados desde 03/03/2026; recomendações adaptativas atuais incluem WindowManager 1.5.0 e classes de largura Large/Extra-large. Usar como integração complementar, não base mínima.
- O teste de display simulado é alinhado à recomendação AOSP, mas tem limites explícitos de confiança e não substitui hardware real.
- Repositórios avaliados: Taskbar (Apache-2.0) para padrões de UX e interação, XDesk/Termux:X11 (GPL-3.0) como pesquisa de pipeline gráfico, MagicDesk (GPL-3.0; Android 14+/15+ e alguns recursos privilegiados) como referência de workstation. Não copiar código/licença incompatível nem introduzir Shizuku/root/Android novo como dependência obrigatória.
- Arquitetura priorizada continua: Compose + DisplayManager/Presentation para minSdk 23, e adaptação a desktop windowing nativo Android quando disponível.


---

## Build #165 — perfil adaptativo desktop
- Commit: `41465043eac21ebd499fdac611c27e779cf7567e`.
- Adicionado `DesktopLayoutTier` com três categorias de tamanho lógico e políticas puras para rail, gutter e limite ultrawide.
- `DesktopLayoutProfile.isCompact` preservado; minSdk 23 e dependências mantidos.
- Testes JVM ampliados para seis métodos.
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47143785154.
- Estado na última consulta: `in_progress`, compilação/Kotlin/JUnit; instrumentação, APK e upload pendentes. Resultado não presumido.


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

---

## 03/12/2026 — Build #166 concluído e primeira implementação da biblioteca offline de Pedidos

### Estado GitHub confirmado
- Repositório: `jabesguitar/Lyravoxen`
- Branch exclusiva Android: `feature/android-foundation`
- HEAD observado nesta atualização: `be9139043e1b541f0a07c727efa93a5ad0bf941e`.
- Build #165: SUCCESS; 38 testes unitários + 1 instrumentado (39/39), APK artifact `15745598479`, reports artifact `15745559356`.
- Build #166: SUCCESS; run `47145048035`, commit `2334ee1e7da3e4f5780af1ebc4a24c3e97b04d39`; compilação, teste instrumentado, assembleDebug e upload concluídos. APK artifact `15747560955`, ZIP 15.124.947 bytes, digest `sha256:cfef0957941b2fe7621b8819c1ebc84223c9da2232b56989f57c1379cf4633e7`; reports artifact `15746311406`, ZIP 50.122 bytes, digest `sha256:ce8f42b19b606fc2db8de032e57c98e4dbe1c8c3a2f3bb4ad36a2a8c3c17f1aa`.
- Artefatos #166 expiram em 17/12/2026. O teste multi-display continua sendo emulador/virtual, não homologação HDMI física.

### Alterações de Pedidos offline enviadas à branch
- Criado `OfflineRequestStore.kt` isolado da inbox `CloudRequestStore`.
- Armazena arquivos no diretório privado persistente do app (`filesDir/offline-requests`), sem exigir permissões amplas de storage.
- Downloads apenas por HTTPS direto; domínios YouTube/youtu.be/googlevideo, credenciais embutidas e destinos não permitidos rejeitados. Limite máximo por arquivo 100 MiB; timeouts e máximo de cinco redirecionamentos.
- Arquivo é transmitido a `.part`, limitado por bytes, recebe SHA-256 e assinatura/magic bytes do formato antes de ser renomeado e registrado no índice JSON. Falha remove apenas o parcial, nunca o pedido original.
- Formatos magic-byte verificados: MP3, WAV, M4A/MP4, OGG, FLAC e AAC; para outros MIME áudio exige-se declaração áudio e arquivo não vazio.
- Importação de arquivo de áudio existente usa seletor SAF, copia para armazenamento privado; a URI original não é necessária após a cópia.
- Metadados: requestId, título, URL/URI de origem, caminho privado, MIME, tamanho, SHA-256, savedAt, expiresAt, TTL, flag imported.
- Validades aceitas: 7, 14 ou 30 dias; padrão 14; escolha fica em preferências do app.
- Limpeza remove somente cópias offline expiradas/inexistentes, nunca itens da inbox.
- Tela Pedidos recebeu controles de validade, botão Baixar offline e Importar MP3/WAV. Status após sucesso informa que inbox foi preservada.
- A exclusão da inbox continua explícita pelo botão Descartar. Operação remota de preparar próxima pode ter comportamento preexistente de ACK e merece revisão funcional separada antes de alterar.
- Repetição idempotente evita baixar de novo uma cópia não expirada do mesmo requestId.
- Testes JVM de política em `OfflineRequestPolicyTest.kt`: TTL permitido, fronteira de expiração, bloqueio HTTP/YouTube/googlevideo/credenciais, MIME e nomes seguros.

### Commits relacionados à nova etapa
- `32d7653f363570c69721a8607d69fcb33847bd80` — armazenamento OfflineRequestStore.
- `3987558b8587a7a067b57bfe51cb2e6fbb1320c7` — testes da política offline.
- `b24509b8a36282864ab9a019452d6ebf2dc0ad4e` — integração na tela Pedidos.
- `46e1bef8371cfdd20481bba41f4d41ff29c585cd` — correção de ligação nos shells.
- `b11d733587df63b573cf2be37c973737bb4d2518` — hardening HTTPS e idempotência.
- `eac214ac9008caf493cc721479837be8a88fc5eb` — anotação de descarte explícito.
- `be9139043e1b541f0a07c727efa93a5ad0bf941e` — validação de assinatura de arquivo antes da promoção.

### CI da etapa offline — ainda sem conclusão nesta atualização
- Build #167 run `47149315886`, commit `32d7653...`: ainda in_progress na compilação; sem artefatos.
- Build #168 run `47149346464`, commit `3987558...`: ainda in_progress na compilação; sem artefatos.
- Build #169 run `47149437780`, commit `b24509b...`: ainda in_progress na compilação; sem artefatos.
- Build #170 foi disparado por hardening #171/última revisão e ainda deve ser consultado; #167–#169 têm execuções concorrentes de commits intermediários e podem ser canceladas/superadas pela política do workflow. Não declarar a etapa aprovada até um CI no HEAD final passar.
- Sem teste de transferência em servidor real, sem medição com MP3/WAV físico; implementação ainda requer validação instrumentada e dispositivo.

### Decisões técnicas
- Não usar Android DownloadManager como dependência da biblioteca privada: é serviço do sistema, mas a documentação Android sinaliza riscos de segurança relevantes. Download fica controlado no app.
- Armazenamento app-specific é removido na desinstalação; a documentação e UI devem deixar isso claro antes de tratar cópias como backup permanente.
- WorkManager periodic não garante execução exata do vencimento; mínimo 15 minutos e sujeito a Doze. Limpeza também roda ao iniciar/tela abrir, para corrigir vencidos antes de uso.
- HTTPS obrigatório; não inferir que toda URL com MIME genérico é conteúdo correto; validação por assinatura limita falso positivo, mas ainda não é antivírus nem validação completa de codec.
- minSdk 23 mantido. Sem mudanças em Windows/PC, main, merge ou workflow Windows.

### Pendências diretas
1. Consultar workflows #167–#170 e aguardar conclusão do CI do HEAD final; corrigir apenas erros comprovados nos logs.
2. Revisar APIs/compilação de OfflineRequestStore e UI em ambos os shells; adicionar testes de armazenamento/durabilidade, parcial interrompido, tamanho máximo, MIME enganoso, falha de disco e purge idempotente.
3. Mostrar biblioteca offline persistida em tela de consulta/gerenciamento, incluindo abrir/tocar, validade restante e apagar cópia.
4. Criar agendamento WorkManager após definir dependência compatível com API23, ou manter limpeza por entrada/uso com registro explícito da limitação.
5. Melhorar reconciliação segura do ACK do pedido: não remover inbox com resposta ambígua; remover/arquivar apenas com política de confirmação explícita. Não tocar no Worker Cloudflare sem decisão separada.
6. Guardar token ADMIN_TOKEN com Android Keystore; revisar migração de token antigo e fallback.
7. Player Media3: ligar o áudio offline importado/baixado à fila local com operação explícita, sem forçar play automático.
8. Testar perda/retorno de rede, app encerrado, reboot, pouco espaço, downloads interrompidos, SAF revoked e arquivos grandes.
9. Teste físico do desktop externo e periféricos segue pendente; #165/#166 não validam HDMI/DP físico.
10. Atualizar docs por cada novo build até APK de debug confiável e posteriormente criar processo separado para APK release assinado, sem publicar sem autorização.

### Fontes técnicas consultadas
- Android app-specific storage: https://developer.android.com/training/data-storage/app-specific
- SAF document access: https://developer.android.com/training/data-storage/shared/documents-files
- DownloadManager security considerations: https://developer.android.com/privacy-and-security/risks/unsafe-download-manager
- WorkManager periodic constraints: https://developer.android.com/reference/androidx/work/PeriodicWorkRequest
- XDM open-source download reference, fair-use restrictions and license must be reviewed before reuse: https://github.com/itsolaph/xdm


---

## Correção #173 — escopo da cópia offline na UI (03/12/2026)
- Builds #169 run `47149437780`, #170 run `47149623178` e #171 run `47149649120` falharam em `:app:compileDebugKotlin`.
- Log: `MainActivity.kt:1242/1241 Unresolved reference 'savedOffline'`.
- Causa: lookup da cópia offline estava sendo usado no cartão da LazyColumn sem declaração no escopo do item.
- Correção: commit `8a1cc936dcd742d74cc4f65a7f30b25562993b47`; `savedOffline` agora é calculado dentro do bloco `items(items, key = { it.id }) { item -> ... }`, antes do cartão.
- Build #173 run `47150284691`, commit `8a1cc936...`; última consulta: setup Android SDK em andamento; compile, unit tests, instrumentação, APK e artefatos ainda pendentes.
- Build #172 run `47149736179` usa commit `be913904...`, anterior à correção. Não valida #173.
- Falha restrita à referência Kotlin na UI. Não houve mudança no OfflineRequestStore, parser Cloudflare, player, Presentation ou projeto Windows.
- Sem alteração em `main`, Windows/PC ou workflow Windows.

### Acompanhamento do Build #173 — runner sem atualização observável
- Run `47150284691`, job `144409526180`, HEAD do run `8a1cc936dcd742d74cc4f65a7f30b25562993b47`.
- Consultas repetidas ao run e steps mostram checkout/JDK/SDK/Gradle concluídos e step 6 `Compile Android layout and Kotlin sources` ainda `in_progress`; passos KVM, instrumentação, APK e upload ainda pending.
- `updated_at` do run segue `2026-12-03T16:25:00Z` e o início `2026-12-03T16:24:56Z`; endpoint de logs retorna `BlobNotFound`. Não é possível confirmar travamento nem sucesso/erro só com esses sinais.
- Decisão: não disparar rerun enquanto o run está ativo e sem erro diagnosticado. Continuar consulta do status; se concluir failure, usar logs quando disponíveis; se continuar ativo por tempo anormal, reavaliar run metadata e ação de rerun apenas após confirmar que terminou.

## Relatórios extraídos — #167 e #168 (03/12/2026)
- Baixados ZIP de relatórios Actions: artifact `15748038465` do run #167 e `15749605673` do run #168; os XMLs JUnit foram lidos diretamente.
- #167: 38 testes unitários (38 aprovados, 0 falhas, 0 erros, 0 ignorados); 1 instrumentado também aprovado conforme job steps; APK artifact `15747938570`, 15.140.135 bytes, digest `sha256:54a486b3e0c8f723fdbd695cd7b0e067f9441697dfba3fa06249fe4b8aba83cd`; reports artifact `15748038465`, digest `sha256:8906bc87bde3cc6033b87054b36da1cc167a64938c1372142de9e8d12e7a4da5`.
- #168: 42 testes unitários (42 aprovados, 0 falhas, 0 erros, 0 ignorados), com 4 casos em `OfflineRequestPolicyTest`; 1 instrumentado também aprovado conforme job steps; APK artifact `15749180270`, 15.140.141 bytes, digest `sha256:ad81eff9a111219e40ebad95cf86a8357ad3240ff8a730a1a3394db898f87425`; reports artifact `15749605673`, digest `sha256:8b150e7c97a4bdc8790ed8b01348b6493b500a09721c1aef2814569341063886`.
- Builds #167 e #168: instrumented test, APK generation, APK/report upload todos SUCCESS. Artifacts expiram 17/12/2026.
- Os dois builds são commits intermediários e não validam a integração RequestsScreen nem o hardening posterior; #169–#171 falharam com savedOffline no UI; #173 no commit corretivo continua sendo o alvo de validação.


---

### Build #173/#174 — correção do import ausente
- #173 run `47150284691` falhou em `MainActivity.kt:1230:101`: `Unresolved reference File`. A correção anterior tinha movido `savedOffline` para o escopo do item, mas faltava importar `java.io.File`.
- Commit de correção: `ff1801ceb2343869e305dfcf293e5edddb8725d8` — somente o import `java.io.File` foi adicionado em `MainActivity.kt`.
- Build #174 run `47151164052`, commit `ff1801c`; última consulta: checkout/JDK/SDK/Gradle SUCCESS, etapa compile in_progress, sem artefatos; instrumentation/APK pendentes.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052
- Aguardar CI completo; não declarar aprovado com base em setup concluído.

## Build #174 — aprovação completa da integração de Pedidos offline (03/12/2026)
- Workflow run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052
- Build #174, run ID 47151164052; commit de código testado: ff1801ceb2343869e305dfcf293e5edddb8725d8; branch feature/android-foundation.
- Conclusão global SUCCESS. Etapas checkout, JDK 17, Android SDK, Gradle, compile/resources/Kotlin/JUnit, preparação KVM/TCG, connectedDebugAndroidTest em display secundário virtual, assembleDebug, upload APK e upload dos relatórios concluíram SUCCESS.
- APK debug artifact 15748084880, ZIP 15.157.468 bytes; SHA-256 do ZIP: 05483b1b9d7a711c07786b44d2f36d439756da7f379f8f5da2aaac363032f10b. O ZIP contém app-debug.apk com 15.782.191 bytes. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052/artifacts/15748084880
- Relatórios artifact 15750330952, ZIP 48.688 bytes, SHA-256: 397840740cdb16eeeafd574f98aa1cf737310e7f5b0bc64940e61a3a6bad12c5. Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47151164052/artifacts/15750330952
- XML JUnit extraídos diretamente: 42 testes unitários, zero failures/errors/skipped. Distribuição: AudioQueueStoreTest 5; CloudRequestsTest 6; DesktopKeyPolicyTest 4; DesktopLayoutProfileTest 6; DisplayCompatibilityClaimsTest 4; ExternalDisplayPolicyTest 6; OfflineRequestPolicyTest 4; PresentationConnectionPolicyTest 4; UsbDisplayAdapterClassifierTest 3.
- XML instrumentado: 1 teste, zero failures/errors/skipped. ExternalDesktopControllerInstrumentedTest.presentationFollowsSecondaryDisplayAndHostLifecycle; emulador emulator-5554 API 35 com display secundário virtual 1280x720/160. É validação de emulador, não homologação física HDMI/DP/USB-C.
- Logs confirmam JDK17, Gradle 9.3.1 e BUILD SUCCESSFUL. Avisos Node/action deprecation não afetaram o resultado.
- Anotações antigas que diziam #174 in_progress ficam substituídas por esta confirmação definitiva.

## HEAD documental após #174
- HEAD consultado da branch: 407ca0f6eba5b5db80b9f46469e57ae5422ddb43, commit apenas documental "docs(android): update offline continuity for build 174".
- Código testado por #174 permanece ff1801ceb2343869e305dfcf293e5edddb8725d8. O HEAD documental não disparou Android workflow porque os filtros do workflow abrangem android/** e android-build.yml.

## Auditoria técnica pós-#174
- MainActivity já executa download e importação em Dispatchers.IO; não bloquear a thread principal. LocalAudioService já usa Media3 ExoPlayer/MediaSession e MainActivity cria MediaController; reutilizar, sem duplicar player.
- Pedidos já tem opções TTL 7/14/30, Baixar offline e Importar MP3/WAV nos dois contextos de interface. A cópia não remove a inbox e o descarte continua explícito.
- Não existe ainda tela independente Biblioteca Offline: cópias vinculadas podem ficar sem gestão visual quando o pedido é removido da inbox. A tela dedicada precisa listar OfflineRequestStore.all() independentemente dos itens CloudRequests.
- OfflineRequestStore usa .part, limita bytes, valida assinatura inicial, calcula SHA-256, promove arquivo e guarda metadados em index.json. Testes atuais cobrem apenas política (TTL, URL, MIME/nome); faltam testes reais de ciclo do armazenamento, interrupção, falha, purge e recuperação.
- Risco a tratar: readRecords() converte erros de leitura/JSON em lista vazia; writeRecords() tenta renameTo e depois escrita direta do índice. Um índice corrompido pode tornar arquivos existentes invisíveis. Planejar robustez do índice (temp, backup/atomic replace quando suportado, validação de canonical path, recuperação controlada) e limpeza de .part órfãos sem apagar cópias válidas.
- ADMIN_TOKEN permanece em SharedPreferences; migrar cuidadosamente para Android Keystore, compatível minSdk23, preservando valor anterior até confirmar migração.
- setnext tem remoção baseada em strings de resposta; revisar ACK ambíguo somente após mapear o contrato real do serviço e criar testes. Não tocar Windows/PC nem Worker Cloudflare.
- Manifest declara usesCleartextTraffic=true; verificar chamadas LAN locais e migrar para exceções explícitas por domínio/IP com Network Security Config somente depois de inventariar fluxos para evitar quebrar receptor e controle remoto.
- minSdk23 confirmado.

## Próxima sequência
1. Testes storage com Context real: ciclo de gravação/import, tamanho, MIME adulterado, parcial interrompido, índice danificado, purge/remoção idempotentes.
2. Corrigir atomicidade e recuperação do índice com validação de path confinado em filesDir/offline-requests.
3. Criar Biblioteca Offline independente da inbox: mostrar título, tamanho/formato, data e validade; Tocar/Abrir com Media3 pelo controller já existente; Remover cópia sem tocar no pedido.
4. Agendar limpeza com WorkManager compatível API23, lembrando intervalo periódico mínimo de 15 min e execução inexata; manter purge ao iniciar/abrir.
5. Migrar ADMIN_TOKEN para Keystore; revisar ACK de setnext e reconexão/backoff.
6. Cobrir UI/instrumentação para rede interrompida/retomada, relaunch, hot-plug, foco, teclado e mouse.
7. Prosseguir Desktop DeX independente e matriz física por SKU/firmware/cabo/dock. CI/emulador não prova DP Alt Mode.
8. DisplayLink Direct só após confirmação escrita Synaptics para uso de produção e redistribuição.

## Limites
- #174 é APK debug aprovado e teste instrumentado em emulador secundário, não APK release assinada nem homologação física.
- Artefatos #174 expiram em 17/12/2026.
- Não alterar Windows/PC, main ou fazer merge; somente feature/android-foundation, arquivos Android e documentação Android; manter minSdk23.


---

## 03/12/2026 — Hardening OfflineRequestStore / builds #175–#182

- Código mais recente no momento deste registro: `57e4b2917aae62efa130407b6e6d3e81be8858b2`, branch `feature/android-foundation`.
- Build #174 (run 47151164052, commit ff1801c) permanece a última compilação FINAL aprovada: SUCCESS, 42 unitários +1 instrumentado, APK artifact 15748084880 e reports 15750330952, expiração 17/12/2026.
- Série de hardening:
  - #175 run 47154459387 / commit 7d0765c: backup recuperável de index.json, gravação temp/sync/promoção, path confinement.
  - #176 run 47154503524 / commit ad04a54: três testes instrumentados de recuperação do catálogo, path fora da pasta e backup.
  - #177 run 47155326634 / commit 278d313: `all()` expõe aviso de catálogo corrompido e preserva dados.
  - #178 run 47155483854 / commit efd9e1a: aviso de integridade na aba Pedidos; inicialização de catálogo em IO.
  - #179 run 47155518211 / commit 8f957e6: quarto teste instrumentado para índice corrompido sem backup.
  - #180 run 47155615231 / commit 43b3f1e: atualização de catálogo após save em IO.
  - #181 run 47155663303 / commit 7e000e7: qualificação do dispatcher no código.
  - #182 run 47155756330 / commit 57e4b29: import/save e refresh do catálogo no mesmo bloco IO, incluindo ambos os shells.
- Último estado consultado dos oito workflows: nenhum tinha erro/conclusão final/artefato. #175–#177 em `connectedDebugAndroidTest`; #178–#182 em `compileDebugKotlin/testDebugUnitTest`. Consultar novamente antes de qualquer conclusão. Endpoint de logs retornou BlobNotFound para jobs ainda ativos, que não equivale a falha.
- Testes instrumentados adicionados no arquivo `OfflineRequestStoreInstrumentedTest.kt`: (1) recuperar índice corrompido do backup mantendo áudio, (2) purge não apaga caminho externo ao offline root, (3) manter backup em atualização, (4) índice sem backup não derruba chamador e avisa sem apagar áudio/índice. Esperado #182: 42 unitários + 5 instrumentados; validar com XMLs.
- `OfflineRequestStore.kt`: `index.json.bak`; temp write via FileOutputStream + fd.sync; recuperação de backup; corrupt file preservado para diagnóstico; canonical path check para listar/remover/expirar; leitura corrompida não vira empty-list silencioso.
- `MainActivity.kt`: estado da biblioteca inicia vazio e carrega via Dispatchers.IO; purge/load fora da UI; aviso de integridade entregue em RequestsScreen no telefone e Presentation; refresh depois de download/import também executado em IO.
- Diff cumulativo desde #174: somente AndroidRequestStore/MainActivity/teste instrumentado e Markdown de documentação; nenhum arquivo Windows/PC ou workflow foi alterado. Nenhuma alteração main/merge.
- Risco a verificar nos testes: comportamento de fallback caso o índice principal e backup estejam inválidos; a lista deve permanecer acessível com aviso, sem apagar arquivos. `purgeExpired()` pode lançar para a tela, que agora o captura no startup.
- Próxima ação: concluir #175–#182; a validação definitiva é #182. Se verde, ampliar testes e construir Biblioteca Offline independente da inbox. Reutilizar Media3/MediaController existentes.
- Documento completo: `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md`.


## Update 03/12/2026 — Actions #175–#182 após hardening offline
- #175 SUCCESS (run 47154459387, commit 7d0765c): XML verificado, 42 unitários +1 instrumentado, sem falhas; APK artifact 15750527899 (ZIP 15.158.522 bytes, SHA-256 e10cfc4f8c3e4880bf1a61110bd93bd47caf4bfec1edcd630a9922edfe43f838); reports 15751217114 (50.273 bytes, SHA-256 badf1035defe184afdef5aa38c849c5822c540d8596c6d5d6184847908163c7f).
- #176 SUCCESS (run 47154503524, commit ad04a54): XML verificado, 42 unitários +4 instrumentados, zero falhas; APK 15751309347 (ZIP 15.158.521 bytes, SHA-256 b644b20ace63f89e0ba2264c088ecc23f8cc085df7172b62b995adac39006548); reports 15749624030 (56.979 bytes, SHA-256 54ce71fc9258e3adf7d101f41a28eb288f24127ff9c730319ac731eb46b8996e).
- #177 SUCCESS (run 47155326634, commit 278d313): XML verificado, 42 unitários +4 instrumentados, zero falhas; APK 15752235268 (ZIP 15.158.806 bytes, SHA-256 ac5c927e9a09622216e8eff192ca251def207cdfde09f867e8def5a976bc136a); reports 15750029284 (54.887 bytes, SHA-256 0a831fe17e9100b69a460a5c3e98685bd730ca7b42a4c608ef47a67130702d2b).
- #180 FAILURE (run 47155615231, commit 43b3f1e): erro confirmado no log, MainActivity.kt:596 e :814, `Unresolved reference withContext`. Não é falha no armazenamento nem no teste; é compilação da referência de dispatcher nos callbacks. Corrigida em commits posteriores: #181 7e000e7 qualifica o dispatcher; #182 57e4b29 muda os callbacks para obter Result + lista no bloco IO e atualiza estado Compose fora do IO.
- #178 (efd9e1a), #179 (8f957e6), #181 (7e000e7), #182 (57e4b29) estavam na instrumentação em andamento na última consulta; compile + JUnit e KVM tinham sucesso, sem falhas declaradas. #182 é HEAD de código e valida os quatro testes novos OfflineRequestStore; aguardar XML e APK.
- #175–#177 artefatos expiram em 17/12/2026. Links nos records da Actions/artefact IDs acima. Para detalhes completos e cronologia, consultar `docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md`.
- Próxima ação: monitorar #178/#179/#181/#182, analisar resultado #182 e se verde avançar para Biblioteca Offline.


## Resultado CI atualizado 03/12/2026 — builds #178 e #181
- #178 run 47155483854, commit efd9e1a, SUCCESS. XML: 42 unitários +4 instrumentados, zero failures/errors/skipped. APK artifact 15749329756 (ZIP 15.161.241 bytes, SHA-256 6d4d178f62523ea30114e93c97d8d4f6456abd6637b07c81ecbf3a6c59ab0108); reports 15751827837 (54.715 bytes, SHA-256 56af00b827ed1b0310449730b5352f70bfd321cc5b654e7f55423cddff51c8c7).
- #181 run 47155663303, commit 7e000e7, SUCCESS. XML: 42 unitários +5 instrumentados, zero failures/errors/skipped. APK artifact 15749499750 (ZIP 15.163.196 bytes, SHA-256 2448d20beaa71ecc2f05ff32b10c073c8131b73e0006f2a825fe625b785d7f66); reports 15751951218 (54.598 bytes, SHA-256 35652b0f94770de516a0b503ba246bfc6b522a941376990318efc4fbe29dcf32).
- #181 instrumentado adicional: corruptPrimaryWithoutBackupShowsWarningAndPreservesAudio; quatro testes OfflineRequestStore + teste Presentation secundário.
- #175/#176/#177 já SUCCESS e XML verificados; #180 é a única falha conhecida nesta série: erro "Unresolved reference withContext" em MainActivity.kt linhas 596/814, corrigida nos commits posteriores #181/#182.
- #179 (run 47155518211, commit 8f957e6) ainda instrumentação em andamento; #182 (run 47155756330, commit 57e4b29 HEAD de código) ainda instrumentação em andamento. Ambos compileDebugKotlin/testDebugUnitTest success; aguardar conclusão e artefatos, especialmente #182.
- Detalhes/digests e histórico em docs/ANDROID_CONTINUITY_2026-12-03_OFFLINE-INDEX.md.


## 03/12/2026 — Biblioteca Offline: etapa preparatória e teste #183
- #182 SUCCESS validada: 42 unitários +5 instrumentados, XMLs inspecionados sem falhas.
- #183: commit `174c9956f0dea1b48718b920d0ddefe17c15b881`; expansão de OfflineRequestStoreInstrumentedTest com cinco casos adicionais. Run `47157638705` em andamento no último registro; instrumentação de API35 ainda não tinha concluído.
- Inspeção de arquitetura: `MainPanel` é compartilhado telefone e Presentation; `RequestsScreen` entra como slot; `OfflineRequestStore.all()` é a fonte da biblioteca; player Media3 e MediaController já existem no workspace.
- Próximo passo: introduzir destino de navegação Biblioteca Offline e slot compartilhado, sem novo player e sem acoplar sua lista à inbox. Tocar somente sob ação explícita do usuário. UI não deve descartar inbox ao remover cópia local.
- Registro técnico detalhado: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-183.md`.


## 03/12/2026 — Biblioteca Offline standalone e correções Media3 (estado em validação)
- Arquitetura confirmada: OfflineLibraryScreen.kt dedicado, destino Workspace.OFFLINE_LIBRARY, integrado nos 3 hosts Android (Presentation externa ampla, activity ampla e compacta). Mantém biblioteca independente da inbox.
- Visual: título, MIME, tamanho, origem (importado/baixado), data salva, vencimento/TTL, estado do arquivo, Atualizar, Tocar, Remover.
- Reusa LocalAudioService/Media3/MediaController; playback explícito, sem autoplay. addMediaItem + seekTo + prepare/play preserva playlist existente; não usar setMediaItem.
- Correções:
  - Parâmetro unavailableIds corretamente exposto e passado para a tela.
  - Removidas funções playOfflineCopy/removeOfflineCopy duplicadas.
  - File.isFile removido da composição de OfflineLibraryScreen; estado de disponibilidade calculado pelo host em Dispatchers.IO.
  - Refresh de biblioteca retorna records completos mais IDs indisponíveis; mantém card com arquivo ausente visível, Tocar desabilitado.
  - Remoção de cópia pausada: retira primeiro item correspondente da playlist Media3, depois apaga storage em IO. Se item está tocando, bloqueia até pausar. Preserva demais itens da playlist.
- Commits relevantes: #197 df856b7 remove duplicatas; #200 31d662b remove filesystem I/O da composição; #201 cbbe546 mantém cópias ausentes; #202 6896aec remove mídia pausada da playlist antes de excluir arquivo.
- #196 (run 47159150222, commit d82282e) FAILURE com duplicatas e argumentos de função divergentes.
- #197 run 47159348222, commit df856b7: na última consulta compileDebugKotlin/testDebugUnitTest + KVM SUCCESS; connectedDebugAndroidTest em andamento.
- #198 run 47159709841, commit e0326a4: FAILURE de compilação; código tinha handlers duplicados.
- #199 run 47159759808, commit 87beddc: compile/KVM SUCCESS; instrumentação em andamento.
- #200 run 47160097094, commit 31d662b: setup concluído, compile em andamento na última consulta.
- #201 run 47160125045, commit cbbe546: setup concluído, compile em andamento na última consulta.
- #202 run 47160178407, commit 6896aec: setup concluído, compile em andamento na última consulta; valida remoção segura de item pausado Media3 e é o candidato principal para o estado mais recente.
- Última atualização de RETOMADA_ATUAL em commit 86b86a5. HEAD documental deve ser reconsultado antes de editar.
- Não há resultado final nem artifact confirmado para #197/#199/#200/#201/#202 no último ponto de verificação. Consultar os runs até conclusão. Não chamar o novo OfflineLibrary UI aprovado até que o run de código atual passe compile, instrumentation, assemble, artifacts e XMLs.
- Versão aprovada de referência anterior: #183 run 47157638705, commit 174c9956f0dea1b48718b920d0ddefe17c15b881, 42 unitários +10 instrumentados zero falhas; APK 15752331517; reports 15753775291.
- Emulador secondary display é teste virtual, não homologação física DeX.

## Próxima ordem
1. Consultar #197/#199/#200/#201/#202; abrir logs de qualquer falha; baixar XMLs e APK da última build de código verde.
2. Garantir que #202 ou build mais novo cobre código final após #200/#201. Não utilizar artefato #183 para dizer que a biblioteca foi validada.
3. Testar playlist paused/playing e inexistência de arquivo; ampliar testes instrumentados de OfflineLibraryScreen sem nova dependência pesada se possível.
4. WorkManager cleanup API23, Android Keystore para requests_token/ADMIN_TOKEN com migração segura, ACK setnext/reconexão.
5. Testes de foco, teclado, mouse, hot-plug, multi-monitor; homologação física depois.


## 03/12/2026 — ContentResolver import regression test
- #202: 10/11 instrumentados passaram, novo importAudio replacement test falhou antes da substituição porque a origem Uri.fromFile não garantia MIME/nome reconhecível.
- Migrado para provider de teste content:// (Manifest apenas em src/androidTest). #205 falhou na compilação do provider por inferência de Array<Any>; corrigido no commit 17a3f335 com Array<Any?> explícito.
- #206 run 47162696191 valida a correção; última situação conhecida: etapa de compile em andamento.


## 03/12/2026 — Verificação dos builds #174–#209 e correção SAF

- #174 / run 47151164052 / commit ff1801ceb2343869e305dfcf293e5edddb8725d8: job completo SUCCESS. Etapas compile, KVM/TCG, connectedDebugAndroidTest, assembleDebug e uploads APK/reports passaram; registro detalhado em docs/ANDROID_CONTINUITY_2026-12-03_BUILD-174.md. APK artifact 15748084880; reports artifact 15750330952. Não é homologação física.
- #206 / run 47162696191: compile e unitários passaram, instrumentação falhou em replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot; mensagem ContentResolver import deve suceder, MIME/extensão do fixture não reconhecida.
- #207 / run 47164333106: compile principal passou, compileDebugAndroidTestKotlin falhou: OfflineTestAudioProvider não implementava queryRoots(projection).
- #208 / run 47164480446: mesma falha de contrato Android queryRoots(projection); D8/R8 emitiu warnings de parsing/rewrite metadata Kotlin no dexing do APK de teste. A falha declarada principal foi abstract member não implementado.
- Correção commit f88de1e13d045ad3d6a18aff55785279a5b89fea: OfflineTestAudioProvider agora declara queryRoots(projection: Array<out String>?) e constrói linha compatível com as colunas solicitadas. Isolado em src/androidTest; nenhuma validação de produção foi relaxada.
- #209 / run 47166127254 criado para esse commit; na última consulta estava queued. Conclusão pendente. Não marcar SAF aprovado sem logs, XML e APK do run.
- O arquivo RETOMADA_ATUAL.md foi atualizado para apontar a fila correta após #209; MEMORIA_CONTINUA.md conserva histórico e versões anteriores, que devem ser interpretados sob as decisões atuais Android-only.


## 03/12/2026 — evolução após SAF #209 até #230

### SAF de teste
- Corrigida a declaração de provider exportado e, após evidência de SecurityException MANAGE_DOCUMENTS, fixture trocada de DocumentsProvider para ContentProvider genérico em androidTest.
- Fixture usa getType(audio/mpeg), OpenableColumns.DISPLAY_NAME/SIZE e openFile; cache do pacote de teste é criado com mkdirs antes de gravar áudio.
- Código de produção OfflineRequestStore não teve validações relaxadas.

### Lifecycle desktop
- Teste passa a mover tarefa para background e retornar a mesma ActivityManager.AppTask via moveToFront.
- taskInfo é nullable e foi corrigido com safe call no commit 767248f.
- Não houve mudança no ExternalDesktopController de produção.

### Pedidos
- RequestCommandAckPolicy exige mensagem positiva exata de setnext para o videoId esperado. HTTP 200 genérico não é aceito como ACK. Três testes unitários.

### Biblioteca Offline
- WorkManager 2.11.2 / work-testing 2.11.2, compatível com minSdk23. Worker periódico 24h, único, sem requisito de rede; purgeExpired em IO. A limpeza ao abrir permanece.

### Credenciais
- RequestTokenVault com Android Keystore AES/GCM, AAD, migração de preferência plaintext com commit atômico antes de remover legado e aviso de migração pendente. Token não usa rememberSaveable.

### Evidência
- XML #225: 45/45 unitários e 13/15 instrumentados; ACK 3/3, Worker 1/1, Keystore 3/3. Duas falhas remanescentes: lifecycle e diretório de fixture. Correções posteriores em 9cf3642, cd58824 e 767248f aguardam validação #230.
- #230 run 47171055581: compile principal e unitários passaram; instrumentação estava em andamento. Nenhum APK aprovado ainda.
- D8/R8 emitiu warnings de metadata Kotlin 2.5.0 com R8 9.1.31; não fatal, investigar antes de release/minificação.


## 03/12/2026 — correção final da fixture ContentResolver

#230 confirmou que o teste de lifecycle do desktop passou; a única falha restante foi FileNotFoundException no cache do pacote de instrumentação, mesmo após mkdirs. A diferença de contexto/UID impede depender desse filesystem.

A fixture foi redesenhada para não gravar arquivo: o teste chama ContentResolver.call com byte array MP3; o provider guarda o conteúdo em memória, responde getType/OpenableColumns e entrega openFile por ParcelFileDescriptor.createPipe com thread escritor. O teste limpa por call no finally. Commits 325804e e b0990b5. Aguardando #232 para validação final.


## 03/12/2026 — #233 e primeira camada de gerenciamento de energia

### Falha #233
- Run 47174246023 / commit 6d108d820c3d3847a464b0648d53510fb93fd451.
- Compilação principal e setup do emulador passaram. 15 instrumentados iniciados; 1 falhou em replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot.
- Logcat: NoClassDefFoundError: kotlin/jvm/internal/Intrinsics dentro de OfflineTestAudioProvider.call; fixture IPC rejeitada. assembleDebug e upload APK foram skipped. Reports artifact 15760861561.
- Correção: androidTestImplementation("org.jetbrains.kotlin:kotlin-stdlib:2.5.0") em android/app/build.gradle.kts, commit 03d3a4e5a0638d33ca8510098b08c99977e7ceff.

### Energia e térmica
- DevicePowerPolicy.kt: NORMAL 20 s, BATTERY_SAVER 60 s, THERMAL_GUARD 90 s; Battery Saver ou bateria <=20% sem carregar ativa economia; thermal status >= MODERATE ativa proteção.
- AndroidPowerMonitor.kt: ACTION_BATTERY_CHANGED, ACTION_POWER_SAVE_MODE_CHANGED e listener PowerManager API29+; fallback sem thermal listener API23–28.
- DevicePowerPolicyTest.kt: cinco testes unitários.
- MainActivity inicia monitor em onStart, encerra em onStop e adapta polling de Pedidos.
- Commits 80091ce, 5adc500, 6898d7a e cec1dd2.
- Restante: seletor Automático/Economia/Normal, redução real de efeitos e tarefas secundárias, diagnóstico na UI e testes físicos de consumo/temperatura.

### DeX multitarefa
- ExternalDesktopController fecha Presentation em Activity.ON_STOP; isso não mantém o desktop ativo quando o usuário troca para outro app no telefone.
- Priorizar Android 16 QPR3 Connected Displays/Desktop Windowing e Activity/task no display externo quando suportados. Presentation segue fallback; não remover guardas sem evidência.
- Referências: Android connected displays, PowerManager, PerformanceHintManager e ADPF sample https://github.com/android/games-samples/tree/main/agdk/adpf.
- #234 47176017977 iniciou no commit 03d3a4e antes dos commits de energia; CI do HEAD cec1dd2 ainda necessário.


### Build #238 — camada de energia em validação
- Run 47176187225, commit cec1dd2cf130e8541aced9f5823ff386acdec16e.
- Estado atualizado: compilação Kotlin/layout e setup do emulador SUCCESS; connectedDebugAndroidTest em andamento; geração APK e artifacts pendentes.
- #234 (47176017977) é do commit anterior 03d3a4e e não valida as classes energéticas.


## 2026-12-03 — aprovação Device Guardian + Freeze Guardian e correção da fixture

### Aprovação e escopo
O usuário aprovou todas as proteções preventivas já propostas e a ampliação específica para travamentos no DeX/desktop externo e no telefone durante reprodução de áudio. O documento mestre consolidado é docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md. A implementação foi autorizada, em etapas, com prioridade para áudio/MediaSession, desktop externo, fila, letras, pedidos e ACKs.

### Auditoria #238
- Run 47176187225, commit cec1dd2cf130e8541aced9f5823ff386acdec16e.
- Compilação Kotlin/layout e setup de emulador passaram.
- Instrumentação falhou em 1/15: OfflineRequestStoreInstrumentedTest.replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot.
- Logcat: NoClassDefFoundError kotlin.jvm.internal.Intrinsics em OfflineTestAudioProvider.call. APK não foi gerado.
- Relatórios: artifact 15760053153.

### Correção já enviada
- 4a9996fb6e63d43d8856f9338211c67ad488095d removeu o provider Kotlin da fixture.
- 9fa3e478fc7242c7b90040ee3958dce0de6f2335 adicionou OfflineTestAudioProvider.java para retirar a dependência de Kotlin runtime no processo do provider.
- Aguardando nova CI; nenhuma aprovação de APK declarada.

### Tecnologias anti-travamento consolidadas
- StrictMode em debug, main thread sem I/O/rede/locks pesados, coroutines e dispatchers apropriados.
- Compose tracing, FrameTimeline/Perfetto, frozen frames, ANR e Macrobenchmark.
- Media3 MediaSessionService independente da Activity, AudioFocus e tratamento de troca de rota.
- Backpressure, limites de concorrência, retries com jitter e prevenção de tempestade de reconexão.
- ComponentCallbacks2, limites de cache e recuperação de estado.
- Lifecycle independente para monitor externo, hot-plug e reconexão idempotente.

### Próximas ações
1. Verificar CI após 9fa3e478 e corrigir fixture até instrumentação verde.
2. Auditar thread/lifecycle do Media3 e do desktop externo antes de ampliar otimizações.
3. Implementar Freeze Guard básico e testes.
4. Implementar Memory/thermal/render/storage/network guardians por commits pequenos.
5. Rodar Macrobenchmark/Perfetto e homologação física em sessões longas.


## Atualização após build #240 — 03/12/2026

- Run #240 (47177962612), commit 9fa3e478: compilação Kotlin/layout passou; KVM/emulador configurado; instrumentação em andamento na última consulta; APK ainda pendente.
- O run #240 não inclui StrictMode, adicionado depois.
- StrictMode debug implementado em MainActivity nos commits 906a346 e 6db6e72: detecta disk reads/writes e network na main thread quando FLAG_DEBUGGABLE está ativo; penaltyLog sem crash. CI específico do HEAD 6db6e72 ainda não confirmado.
- O plano Device Guardian + Freeze Guardian está aprovado e consolidado em docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md.


## 2026-12-03 — auditoria dos builds #240–#243 e correção do provider Java

### Evidência dos builds
- #240 (run 47177962612, commit 9fa3e47): compilação principal passou; compilação Java do androidTest falhou em `OfflineTestAudioProvider.openFile`, pois `throws IOException` não é permitido na sobrescrita de ContentProvider.openFile. APK e upload foram pulados.
- #241 (run 47178238188, commit 906a346) e #242 (run 47178295451, commit 6db6e72) repetiram a mesma falha.
- Relatórios foram publicados em artifacts separados, IDs 15762551221 e 15760688091; nenhum deles é APK.

### Correção implementada
- Commit `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76` em `feature/android-foundation`.
- `openFile` declara `FileNotFoundException`; exceção de `ParcelFileDescriptor.createPipe()` é capturada como IOException e reemitida com causa preservada.
- Pipe continua transmitindo fixture em thread dedicada e fecha stream ao terminar; consumer pode cancelar/fechar antecipadamente.
- Build #243 (run 47201830287) foi disparado; resultado ainda pendente na última consulta.

### Auditoria Freeze/Device Guardian
- StrictMode em MainActivity é condicionado por `ApplicationInfo.FLAG_DEBUGGABLE` e usa disk reads/writes, network e penaltyLog. CI #241/#242 falhou antes de executar os instrumentados, então StrictMode não foi aprovado por CI verde.
- LocalAudioService mantém ExoPlayer e MediaSession em MediaSessionService; preservar esta fronteira.
- ExternalDesktopController ainda fecha Presentation no ON_STOP. Requisito de telefone livre com desktop persistente segue não atendido; estudar Activity/task no display externo com guards de API/feature e Presentation como fallback.
- DevicePowerPolicy não implementa histerese nem thermal headroom; AndroidPowerMonitor coleta thermal status desde API29. Próximo passo: transições testáveis, sem interferir em áudio/ACKs.
- MainActivity e stores devem passar por auditoria de I/O na main thread após a estabilização do CI.

### Pesquisa oficial
- ContentProvider.openFile permite FileNotFoundException e pipes para streaming.
- Android recomenda main thread sem operações bloqueantes, StrictMode como diagnóstico e coroutines/dispatchers para trabalho longo.
- Frozen frame >700ms é diferente de ANR; FrameTimeline/Perfetto ajudam a diagnosticar jank.
- Macrobenchmark é recomendado para fluxos Jetpack Compose e pode gerar traces/JSON.
- Media3 recomenda Player/MediaSession dentro de MediaSessionService para playback em background.
- Connected Displays Android 16 QPR3 é condicionado a dispositivos suportados; ActivityOptions.setLaunchDisplayId desde API26 depende de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS.


### Achado adicional — I/O síncrono no caminho de UI
A auditoria estática de `MainActivity.kt` identificou chamadas diretas a `OfflineRequestStore.all()` em inicialização/handlers. O método lê o índice privado `index.json` por `readRecords()` e faz parse JSON sob lock. Também há chamadas diretas a `AndroidLibraryStore.all()`, que lê SharedPreferences e parseia JSON. O StrictMode debug pode expor estas operações. Próxima correção deve introduzir carregamento assíncrono e cache/coalescência, serializar mutações para evitar perda de dados e manter player/MediaSession fora desse refactor. Não foi feita alteração funcional neste checkpoint.


### Correção da auditoria estática de I/O — revisão de call sites
Após inspecionar o contexto completo de cada chamada em MainActivity, a anotação anterior sobre `OfflineRequestStore.all()` foi refinada: os call sites observados para a Biblioteca Offline estão dentro de `withContext(Dispatchers.IO)`/LaunchedEffect IO. Portanto, não classificar essas chamadas como I/O comprovado na main thread. O risco confirmado está em `AndroidLibraryStore.all()/save()/delete()` e `CloudRequestStore.all()/merge()/remove()/cloudVersion()`, chamados diretamente durante inicialização/handlers e após retorno da rede. Ambos usam SharedPreferences e parse JSON; o sync de Pedidos atualmente retorna ao contexto chamador após fetch IO e executa merge/all no contexto da UI. Próxima auditoria deve mover essas operações para IO com serialização/mutex e manter ACK/estado durável. `OfflineRequestStore` continua exigindo IO, mas seus call sites inspecionados já usam dispatcher IO.


## Atualização de estado do build #243 — última consulta
- Branch remota atual: `feature/android-foundation`, HEAD `ea0e86683360e9de3cf5c29bcc3ca009862d0c05` (último commit apenas documental).
- Código da correção validado pelo run #243: `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`.
- Run #243 (47201830287) permanece `in_progress`; compilação Kotlin/layout e preparação do emulador/KVM concluídas com sucesso; instrumentação secundária em execução; geração e upload do APK ainda pendentes; nenhum artifact publicado até esta consulta.
- O run #243 não valida os commits documentais posteriores, mas estes não alteraram código Android.


## 04/12/2026 — CI #332 / lote A1
CI #332 (run 47271611961, SHA f86c1de98bd54247bc5a6c08bb902db8b9930ee6) SUCCESS: 91 unitários +25 instrumentados =116/116, zero failures/errors/skipped. APK interno 17.453.242 bytes, SHA-256 091cca0d579b98f39a769d31c80fa61e0f96b09a981b909e0df919ae7b13c176; artifacts 15811679208 e 15811890799.

Lote A1 enviado no commit 22250d2160861b7eff8311643188f121da16a618: o tier representa capacidade-base e não deve mudar por memória livre ou pressão térmica transitória. A pressão reduz somente orçamento de cache/preload/concorrência e tarefas não essenciais. 13 testes adaptativos atualizados. CI A1 pendente de confirmação. Progresso global mantido em 42%.


### CI #344 — 04/12/2026

Run 47357057877 no SHA d847356: 104 unit tests passaram; instrumentação executou 28 casos, 27 passaram e 1 falhou. Falha única em ExternalDesktopControllerInstrumentedTest.iconCacheAppliesRealTrimBudgetAndRestoresCapacity: ausência da flag GET_ACTIVITIES na consulta PackageInfo. Corrigido no commit 4470d19; CI #345 run 47359239111 disparada automaticamente e permanece em execução na última consulta. APK não foi gerado na #344. Reports artifact ID 15851643874, ZIP 120144 bytes, SHA-256 7ddecc9f11d8086c058e800d74d27c4b5989c86bc3e6f943eda2560ba00d9171.

### CI #345 + InputManager — 04/12/2026

#345 run 47359239111 SUCCESS, SHA de código 4470d19: 104/104 unitários, 28/28 instrumentados, zero falhas/erros/ignorados. APK artifact 15853871504, ZIP 16.770.566 bytes; APK extraído 17.469.631 bytes, SHA-256 7a50f1ff5ce53e0bb4802934384c844bf46f5a284500bf868f47ba898f743b63. Reports artifact 15853871508, ZIP 120.887 bytes, SHA-256 262877c4883d823c54c44cb08846ac9306931da164abc2bac4cce4d66a286c7f. Commit 6bb3164 adiciona monitor InputManager e 3 testes de policy; commit 2d3f470 remove guard API26 incorreto para SOURCE_TOUCHPAD (API9), preservando guard API29 para isExternal. CI #346 cancelada antes de terminar por novo push; #347 queued. Não contar #346 como falha.

## Log técnico — PBOX-6R/S/T/U — 07/12/2026

- PBOX-6R: PR #138, HEAD 924ec19e6c3929aaa4061a023cb0f98198b97db8. CI #906 SUCCESS, 356 unit +125 instrumented =481/481. APK artifact 16073747291, 18,027,904 bytes, SHA-256 7bac7d34de00ada2115c601a1e38b3b21d7c365425559edc3fb504deb3bc6430.
- PBOX-6S: PR #139, branch feature/android-phonebox-pbox6s-saf-grants-staging-cleanup. Implementado SAF grant persistível com fallback honesto, metadata em Dispatchers.IO, cleanup interno limitado e proteção contra symlink. SAF permanece não destrutivo.
- CI #907 falhou 355/356 unitários por Regex com escaping excessivo. Fix no commit cf5a181c83debec0c24f675393f914c14d4f4966. CI #908: Kotlin compile + unit tests SUCCESS; secondary display instrumentation em andamento; APK pendente.
- PBOX-6T branch feature/android-phonebox-pbox6t-transfer-recovery-verification HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a: política SAF grant testável, metadata race guard, testes de falha/aborto/symlink/SAF non-deletion.
- PBOX-6U branch feature/android-phonebox-pbox6u-send-cache-lifecycle HEAD 565c2535a04e58b8a8024de12a87183cc21615f1: testes de limpeza da cópia privada após falha mTLS, cancelamento e rejeição de consentimento/pin.
- Todos os lotes S/T/U permanecem sem crédito funcional até CI integral verde.

 
## Continuidade adicional — PRs #139–#141 / CI #908–#910 — 07/12/2026

- PR #139 PBOX-6S, HEAD cf5a181c83debec0c24f675393f914c14d4f4966, CI #908 run 47851549518: compile/unit SUCCESS; instrumentação secondary-display em andamento na última consulta; APK pendente.
- PR #140 PBOX-6T, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a, CI #909 run 47853146906: em execução.
- PR #141 PBOX-6U, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1, CI #910 run 47853194870: queued na última consulta.
- Workflow android-build.yml usa concurrency independente por ref e run ID, cancel-in-progress=false; acompanhar todos os gates sem cancelar os anteriores.
- Todos os PRs continuam abertos/draft/sem merge. Documentação empilhada após PBOX-6U.
- Progresso global funcional 62,25%, meta 75,00%, gap 12,75 p.p.; sem crédito antecipado. DeX sem percentual aprovado.

 
## Atualização de continuidade — 07/12/2026

- PBOX-6S PR #139 / CI #908 SUCCESS: 359 unit +125 instrumented =484/484, APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
- PBOX-6T PR #140 / CI #909: instrumentação secondary-display em andamento após compile/unit success.
- PBOX-6U PR #141 / CI #910: tentativa inicial falhou antes do compile por plugin com.android.application:9.1.1 não resolvido; retry somente do job falho, attempt 2 em andamento.
- PBOX-6V branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508 adiciona teste instrumentado de limpeza no startup/refresh do painel, preservando arquivos finais e hidden não relacionados; ainda sem PR/CI.
- Progresso global permanece 62,25%, alvo 75%, gap 12,75 p.p.; não atribuir crédito até pesos e gates oficiais.

 
## Estado atualizado — PR #143 / CI #911 — 07/12/2026

PR #143 PBOX-6V: branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation, HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508; CI #911 run 47854729249 queued. Novo teste instrumentado abre PhoneBoxTransferPanel e confirma limpeza de .partial na primeira atualização, preservando arquivos finais e ocultos não relacionados.
CI #909 (PBOX-6T) está em instrumentação após compile/unit SUCCESS. CI #910 (PBOX-6U) attempt 2 está em instrumentação após compile SUCCESS; attempt 1 foi falha ambiental de resolução do plugin 9.1.1 antes do compile.
PBOX-6S / CI #908 é o gate verde: 484/484, APK SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
Todos os PRs continuam draft/sem merge. Progresso global segue 62,25%; meta 75%; gap 12,75 p.p.

 
## PBOX-6T gate fechado — CI #909 — 07/12/2026

PR #140 PBOX-6T / HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a: SUCCESS. Auditoria independente 366 unit +125 instrumented =491/491, zero failures/errors/skips. APK artifact 16075089684, 18.027.911 bytes, SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1.
PR #141 PBOX-6U / CI #910 attempt 2: compile/unit SUCCESS, instrumentação secondary-display IN_PROGRESS.
PR #143 PBOX-6V / CI #911: compile/unit SUCCESS, instrumentação secondary-display IN_PROGRESS.

 
## PBOX-6U — validação final — 07/12/2026

PR #141 / CI #910 attempt 2 SUCCESS. Auditoria independente: 369 unitários +125 instrumentados =494/494 PASS. APK artifact 16076260990, 18.027.910 bytes, SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464. Reports artifact 16076600455.
PR #143 / CI #912 está em compile após correção de import assertFalse no commit 2a20848989044890ad9fc975fc4bf3928199e5a5. #911 anterior falhou no compile dos testes Android por import ausente; não foi falha de lógica.

 
## PBOX-6W — lease de staging ativo — 07/12/2026

PR #144 / branch feature/android-phonebox-pbox6w-active-staging-leases, HEAD 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5. CI #913 run 47857030547 está no setup do emulador Android; compile e testes pendentes.
Foi identificado e tratado risco de corrida entre refresh de uma segunda instância do painel e sessão de recebimento ainda ativa. Novo PhoneBoxInternalStagingLeaseRegistry serializa create/register, promotion/release, delete/release e sweep; o catálogo não apaga staging com lease ativo. Teste unitário cobre duas instâncias de catálogo.
PBOX-6V PR #143 / CI #912: compile/unit SUCCESS, instrumentação secundária em andamento. #910 PBOX-6U SUCCESS 494/494.

 
## PBOX-6V validado / PBOX-6W pendente — 07/12/2026

PR #143 / CI #912 SUCCESS: 369 unit +126 instrumented =495/495, zero failures/errors/skips. APK artifact 16077466350, 18.027.909 bytes, SHA-256 9f7ee88b6c6e8750227d86cc9384a1f8a073708f310e86707fffb860076db783.
PR #144 / CI #913 compile/unit SUCCESS; instrumentação secondary-display em andamento. PBOX-6W inclui PhoneBoxInternalStagingLeaseRegistry, lock compartilhado para criação/registro/promoção/exclusão/sweep e teste de proteção contra limpeza por outra instância.


---

## 08/12/2026 — PBOX-6W validado; paridade J23 identificada

PR #144 adicionou `PhoneBoxInternalStagingLeaseRegistry` process-wide com lock compartilhado, registro imediato de staging, proteção contra sweep por outra instância, liberação em promoção/exclusão e recuperação de resíduos após process death. CI #913 SUCCESS: 496 unit +126 instrumented =622/622; APK 18.027.903 bytes; SHA-256 `9184f811fd6a7010c416e8147dccc3e9e1104e2fda1f94bab93da4e6e8d83291`.

Na auditoria Windows→DeX, commit Windows J23 `36ce1a22a0532e1944239c4afc31b1ba969c0edb` introduziu SectionId, OccurrenceId e Layer em WordCue e comparação por ocorrência/camada. Android ainda não tem WordCue equivalente. Próxima implementação proposta: SYNC-J23 com modelo, validador, comparador e testes Kotlin.

Ver `docs/ANDROID_CONTINUITY_CHECKPOINT_2026-12-08_PBOX-6W_SYNC-J23.md` para o checkpoint completo, evidências de CI/APK, regra permanente Windows→DeX e próxima sequência.


---

## SYNC-J23 — portagem em execução — 08/12/2026

PR #145 / branch feature/android-sync-j23-occurrence-parity / HEAD fe267a4cdce225dedf28fd2e61080be521e8a02f, empilhada sobre PBOX-6W #144. Implementados modelo WordCue, validador, comparador diagnóstico com identidade section/occurrence/layer e fallback legado, indexador lexical e testes. CI #914 run 48094839798 IN_PROGRESS; nenhum resultado de compilação/instrumentação/APK pode ser declarado antes do estado terminal.

A auditoria Windows identificou gaps adicionais: J19/J20 (runtime lease/path guard/backup rollback), J21/J22 (manifesto de corpus PT-BR com hashes e direitos, fluxo local de aceite). Android não possui runtime de engine IA nem validador de corpus equivalente. Pesquisa técnica está registrada em docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.



## Atualização adicional — AI-02 / PR #146 / CI #915 (08/12/2026)

- PR #146: https://github.com/jabesguitar/Lyravoxen/pull/146
- Branch: feature/android-ai-corpus-integrity-j21; HEAD: f8e2338a89f1aa4c7941aa9373df58b337c12317; base: PR #145 / SYNC-J23.
- Run Android #915 / ID 48095756929: QUEUED na última consulta; não declarar build/teste até estado terminal.
- Implementados contrato BenchmarkCorpusManifest schema 2, validador local de exatamente três gravações pt-BR, consentimento/direitos, caminhos e documentos distintos, SHA-256 streaming de áudio, hash de letra, UTF-8 estrito e limite de 4 MiB para arquivo de letra.
- SafCorpusDocumentResolver percorre a árvore SAF segmento por segmento, sem concatenar caminhos arbitrários; a UI de seleção/permissão persistente ainda não foi implementada.
- Testes com fake resolver cobrem corpus válido, hash duplicado, caminho repetido/traversal, hash divergente, consentimento/direitos ausentes, áudio vazio, UTF-8 inválido e schema/idioma incorretos.
- CI #914 / run 48094839798 da PR #145 continua IN_PROGRESS na última consulta; os dois runs validam SHAs diferentes e não devem ser confundidos.
- Novo roadmap completo: docs/ANDROID_AI_ENGINE_PARITY_ROADMAP.md. Pesquisa: docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.
- Próximos pacotes depois dos gates: AI-03 runtime/modelo seguro (J17-J20), AI-04/05 ASR + forced alignment local, AI-06 coordinator/cache/modos, AI-07 fingerprint, AI-08 integração produto e AI-09 aceite físico/acústico.



## Auditoria de encadeamento PhoneBox — 08/12/2026

Foi comparado o conteúdo real das branches PR #136 e PR #138. Os blobs são idênticos para:
- PhoneBoxTransferSendCoordinator.kt — `6c645b0d23d39226a29a5e2e31a183fed5ffc031`.
- PhoneBoxTransferSender.kt — `90d5381769180038ad35740820a7aae3f571e077`.
- PhoneBoxTransferSourceStager.kt — `f9972ac2a76bc8e678af4a995e2218443ec1bd8d`.
- PhoneBoxMutualTlsServer.kt — `7ec6c39c16d49c9e2c73d2db075b0259b553071e`.

Portanto, a transferência pareada PBOX-6P/N/M do PR #136 não foi perdida: os mesmos componentes estão presentes na cadeia de UI PBOX-6R PR #138 e, por encadeamento #138→#139→#140→#141→#143→#144, entram na validação #913. Também foi confirmado que PhoneBoxAndroidKeyStoreIdentity.kt em PR #89 e PR #138 possui o mesmo blob `a9a4d83b00b0d2174fae06e6efc0096422ab96b6`; o código contém PhoneBoxPinnedAliasKeyManager e seleção explícita do alias em chooseClientAlias/chooseServerAlias. O conector de PR #138 acrescenta a interface PhoneBoxPeerConnector e é diferente do conector antigo de PR #89.

Não abrir retrabalho do mTLS já validado. PR #136 e #89 permanecem draft/sem merge como branches históricas paralelas; a cadeia integrada mais recente é PR #144/#913. Não fazer merge nem fechar PRs sem autorização.



## Resultado terminal — SYNC-J23 / PR #145 / CI #914 — 08/12/2026

- Run #914 / ID `48094839798`: COMPLETED / SUCCESS; SHA `fe267a4cdce225dedf28fd2e61080be521e8a02f`.
- XMLs auditados diretamente do artifact `16185035298`: 64 XML unitários =379 testes; 1 XML instrumentado =126 testes; total 505/505, 0 failures, 0 errors, 0 skipped.
- APK artifact `16183114354`: ZIP 17.349.584 bytes; APK interno 18.060.679 bytes; SHA-256 APK `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`; SHA-256 ZIP `71946f52c61c24a2910e85c560c0f0c1791d9f67af4dc50df5c32332cfc79e8b`.
- Reports ZIP SHA-256 `ff6126cd146e7fa81c883ef25ea8403dde8acae0e3b31762fd0f4b4275bd52a0`.
- Este gate valida a fundação J23 e o APK, não a precisão de sincronização em áudio cantado nem a integração com engine real. Homologação acústica/física permanece pendente.

## Falha encontrada e correção rastreada — AI-02

- CI #916 / run `48096054810`, SHA `42f6a2e41a4724ee3e8dbcce5bdd5512c0567ab0`: FAILURE em 1 de 385 testes unitários. A compilação Kotlin passou; falhou `VocalAlignmentComparisonServiceTest.normalizesAccentedPortugueseAndRejectsMultipleWords` na asserção de token com separador de pontuação.
- Causa: normalização já preservava separadores como espaços para paridade com Windows, mas a validação ainda não rejeitava espaço gerado pela normalização.
- Correção enviada: exigir `token.contains(' ')` além de whitespace original; aplicada em PR #146 commit `769dbdc199489c1b448210261c673c4cdd587484` e repetida no ramo empilhado PR #147 commit `3381e6460bad1dd51f408434c7931068cb11ac46`.
- Runs #918 (PR #146, SHA #769dbd) e #919 (PR #147, SHA #3381e6) iniciados; aguardar resultados terminais. Não tratar #916 como aprovado nem esconder a falha.
- PR #145 permanece base validada; a correção de paridade de pontuação está no follow-up #146/#147. Não mesclar PR #145 isoladamente antes de resolver a pilha completa.

## Estado de pilha atual

- PR #145 SYNC-J23: CI #914 SUCCESS 505/505; APK auditado.
- PR #146 AI-02: branch `feature/android-ai-corpus-integrity-j21`, HEAD atualizado após correção #769dbd; run #918 em andamento.
- PR #147 AI-03: branch `feature/android-ai-runtime-safety-j19-j20`, HEAD #3381e6; run #919 em andamento.
- Runs antigos #915/#916/#917 validam SHAs anteriores; não usar como validação dos HEADs atuais.



## AI-05 — CTC Viterbi / WordCue — PR #148 — 08/12/2026

- PR #148: https://github.com/jabesguitar/Lyravoxen/pull/148
- Branch: feature/android-ctc-viterbi-ai05; latest HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; base PR #147 / runtime safety.
- Run #938 / ID `48100000959` valida SHA anterior `cdb095aab3da1fd87b96a0c53953e79013663d9b`; o HEAD atual após comentário/semântica de score requer run subsequente #939 (aguardar). Não declarar CI final ainda.
- CtcViterbiAligner recebe log-softmax por frame + sequência de tokens conhecida; implementa hold max(blank, token), STAR wildcard para gaps/ad-libs e backpointers bit-packed (1 bit/célula, teto 16 MiB). Não executa ASR nem reescreve letra.
- CtcWordCueBuilder agrupa tokens em WordCue e exige sectionId/occurrenceId/layer; confidence=1.0 porque a letra é fornecida; alignmentScore armazena log-likelihood bruto médio, não probabilidade, conforme contrato Windows.
- Nenhum modelo/peso foi incluído. Inferência ONNX, tokenizer/vocab, agrupamento por seção, gate acústico, NeedsReview e integração UI permanecem pendentes.
- Referência de algoritmo: LoggeL/turbo-lyrics (MIT), sem Python/Torch/NumPy no APK; o modelo PT-BR wav2vec2 tem licença Apache-2.0 separada e permanece opcional/experimental, pesado e treinado para fala.

## Estado consolidado dos gates atuais

- SYNC-J23 PR #145 / CI #914: SUCCESS, 505/505 (379 unitários +126 instrumentados), APK SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475.
- AI-02 PR #146: CI #918 SUCCESS em SHA anterior; PR atual inclui guard local-only e teste de provedor remoto; run #924 / SHA 83e290d7f5cb23ca1edb3a655caf74bfae7297fc IN_PROGRESS. Run #923 falhou porque o FakeResolver não implementava isLocalOnly; correção incluída no #924.
- AI-03 PR #147: CI #919 SUCCESS em SHA anterior; run #927 / SHA 424f3f931f76f7aef894958de43c3d8cdec33fd7 IN_PROGRESS para lease corrotina/cancelamento, API 23 e promoção/rollback. Runs #917 falhou antes da correção do normalizador; #920–#926 validam SHAs intermediários.
- AI-05 PR #148: runs #928–#938 validam SHAs intermediários; acompanhar #939 para HEAD atual.
- Não atribuir pontos de progresso funcional até gates terminais e integração. Percentual oficial continua 62,25%.



## Atualização de auditoria — CI #927 e pilha AI-05/06/07 — 08/12/2026

### AI-03 / PR #147 — gate integral aprovado no SHA atual da pilha
- CI #927 / run `48098731178`, SHA `424f3f931f76f7aef894958de43c3d8cdec33fd7`: SUCCESS.
- XMLs do artifact `16185711199`: 396 unitários +126 instrumentados =522/522; 0 failures, 0 errors, 0 skipped.
- APK artifact `16185927698`: `app-debug.apk` 18.077.062 bytes; SHA-256 `497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464`.
- ZIP APK SHA-256 `9caa0974e03849a9160f0ca017e41926426db37a83404bb7180be4820ad84558`; ZIP reports SHA-256 `8bd3aee2d414bb20c75e4531eb2eb34c667a5311c3e1dd452878a406e98ae6f8`.
- Este SHA valida leases corrotina/API23, app graph, path guard, promoção/rollback e estados de falha sem runtime anterior. Não valida ainda o HEAD posterior do PR #147? O HEAD #424f3 é o gate #927; commits posteriores só devem ser contados após novo run.

### AI-05 / PR #148 — CTC Viterbi
- Run #928 / `48099353300` SUCCESS em SHA inicial `54c3e27974055b7ad5531ebebe039ba165ad46a0` (alinhador base, antes do WordCueBuilder).
- Run #933 / `48099792799` SUCCESS em SHA `5d681ee64a923c70f90e884b0e70cb42e4d8c8c2` (confinamento monotônico do builder).
- Run #936 / `48099907626` SUCCESS em SHA `82dd1d735c2f49a1ef6ab216b4ae9b82457c3f97` (score CTC bruto separado da probabilidade).
- Run #937 falhou por indisponibilidade transitória de resolução do plugin Gradle 9.1.1; não é falha de teste do código. Runs #938/#939 ainda em andamento para o HEAD mais recente `effb69cde0b085ffb7f36c8274fc423801dbe2e1`. Aguardar #939 antes de declarar o PR integralmente validado.

### AI-06 / PR #149 — modo e status feed
- Run #940 / `48100577552`, SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compilação/unitários SUCCESS; instrumentação secundária em andamento. Ainda sem gate integral.

### AI-07 / PR #150 — single-flight
- Run #941 / `48101657616`, SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: setup de JDK/SDK concluído; instalação/validação do emulador em andamento. Aguardar XMLs e APK.

### Falhas intermediárias documentadas, não ocultadas
- AI-02 #923: falhou porque FakeResolver de teste não implementava a nova propriedade `isLocalOnly`; o teste/implementação foi corrigido antes do SHA mais recente #924.
- AI-05 #932: teste de timeline esperava rejeição de overlap abaixo da tolerância; a asserção foi corrigida para usar overlap acima da tolerância e o builder passou a rejeitar tokens fora de ordem.
- AI-05 #935: teste esperava probabilidade em `alignmentScore`; o contrato Windows define esse campo como score bruto. Implementado `meanPathLogProbability` e ajustado o teste para -0,2.
- AI-05 #937: falha de resolução do plugin Gradle, sem evidência de erro de código.
- Não usar runs intermediárias como validação do HEAD atual.

### Progresso
- Progresso funcional global Android permanece 62,25%; DeX permanece sem percentual oficial aprovado. Não creditar pontos por quantidade de PRs, commits ou CIs isoladas. Os pacotes AI-01/02/03/05/06/07 ainda precisam de integração funcional e peso oficial.



## Gates integrais concluídos — AI-02 e AI-05 — 08/12/2026

### AI-02 / PR #146 — CI #924 SUCCESS
- SHA `83e290d7f5cb23ca1edb3a655caf74bfae7297fc`; run `48098495249`.
- XMLs artifact `16185851716`: 386 unitários +126 instrumentados =512/512, 0 failures, 0 errors, 0 skipped.
- APK artifact `16185876669`: 18.060.682 bytes; SHA-256 `a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189`.
- ZIP APK SHA-256 `0540a8c3ecb32b5e06571bdd2be96daf386332797b739055c15f1a5054827dfa`; ZIP reports SHA-256 `c1ed1e335b3d36bc8e8ff06d19d818a430b9775be7410c2e94433eb84e140c7c`.
- Confirma schema 2, hash streaming, validação de manifesto e rejeição fail-closed de providers SAF não locais. Não é ainda UI SAF nem corpus PT-BR de produção.

### AI-05 / PR #148 — CI #939 SUCCESS
- SHA `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; run `48100024483`.
- XMLs artifact `16187515104`: 407 unitários +126 instrumentados =533/533, 0 failures, 0 errors, 0 skipped.
- APK artifact `16187620416`: 18.077.057 bytes; SHA-256 `2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d`.
- ZIP APK SHA-256 `9461e292a4a1209021615a6e581a2d0c00cbc7a2baf85ac9568d2549618bd159`; ZIP reports SHA-256 `b0bd769fd2888941d4723aa1a90d38b327ea659e1a9d7c11551e3554357c26c4`.
- Confirma CTC Viterbi bit-packed, STAR, score bruto log-likelihood e conversão de tokens para WordCue com section/occurrence/layer. Ainda não há ONNX inference, tokenizer/model weights, integração pipeline/UI ou validação acústica real.

### AI-06/AI-07 em validação
- PR #149 / CI #940 / SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compile + unit SUCCESS; 126 instrumentados em execução.
- PR #150 / CI #941 / SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: compile + unit SUCCESS; instrumentação secundária iniciada.
- Aguardar os dois gates terminais e auditar XML/APK/hash. Não atualizar percentuais por estes resultados isoladamente.



## AI-06 gate finalizado — 08/12/2026
PR #149 / CI #940, SHA 6387993df2dbe2def28401fd75f5a7d963480361: 539/539 (413 unitários +126 instrumentados), zero falhas/erros/skips. APK 18.093.444 bytes, SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533. O modo Offline/Hybrid/Online e o feed de status estão validados. Não equivale à pipeline real de preparação; AI-07 PR #150 / CI #941 ainda está em instrumentação. Percentual global Android permanece 62,25%; DeX sem percentual oficial.


---

## RETOMADA AUTOMATICA — CHECKPOINT ANDROID DeX / IA — 08/12/2026

### REGRA PERMANENTE DE RETOMADA
A partir desta atualização, em TODA retomada do projeto o usuário enviará SOMENTE a última compilação/execução do GitHub Actions (título, link, run ID ou trecho de resultado). Não exigir comando textual adicional, nome do repositório, branch, preferências ou repetição do histórico.

Ao receber a última compilação:
1. Identificar run ID/número, PR, branch, HEAD SHA, conclusão, workflow, artefatos e data.
2. Consultar GitHub diretamente; conferir o HEAD atual do PR/branch e distinguir o SHA realmente validado do HEAD atual. Um run antigo não valida alterações posteriores.
3. Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, roadmap, build index, implementation log, feature parity, functional test plan, progress metric e execution queue. Atualizar o contexto a partir dos arquivos e do GitHub.
4. Retomar do ponto mais recente sem reiniciar, descartar implementação aprovada ou repetir gates já verdes no mesmo SHA.
5. Classificar falhas em código/teste, infraestrutura/runner, dependência e ambiente. Abrir logs/relatórios, corrigir a causa comprovada e preservar assertions; nunca declarar sucesso baseado em outro SHA.
6. Executar lotes em sequência e em paralelo quando forem independentes; não enviar commit para a mesma branch/head enquanto seu CI estiver validando. Nunca cancelar, sobrescrever ou invalidar CI em curso.
7. Atualizar os registros cronológicos e o estado compacto do projeto após checkpoints relevantes. Sempre mostrar progresso, itens validados, pendências e próxima ação.
Esta regra substitui comandos antigos que pediam um comando de retomada separado.

### ÚLTIMOS RUNS RECEBIDOS E CONFERIDOS DIRETAMENTE
| CI | Run ID | PR | Lote / branch | SHA validado | Resultado |
|---|---:|---:|---|---|---|
| #965 | 48107742687 | #158 | AI-14 / feature/android-ctc-quality-gate-ai14 | 5d4e4e1ce76a6e00bddf20d5d7b1cc8e8d67320f | SUCCESS |
| #964 | 48107478265 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #963 | 48107441041 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #962 | 48107417461 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #961 | 48107038893 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #960 | 48106639783 | #156 | AI-12 / feature/android-ai-model-installer-ai12 | 99942c6aa07140bd9ca60ceb557212b2c1ceabcb | FAILURE |

Importante: AI-12 #955 (run 48105934182) foi SUCCESS, mas no SHA antigo 7a2498083f53292365b28353a415f596a5755bd0. Não valida o HEAD atual 99942c6...; #958 e #960 falharam no HEAD atual.

### SITUAÇÃO DOS LOTES
- AI-05 / PR #148: #961 e #962 SUCCESS no SHA c4fe36d.... A correção mantém a regra CTC de blank obrigatório entre rótulos repetidos; o fixture do teste de memória foi ajustado, sem remover a regra algorítmica.
- AI-09 / PR #153: #963 e #964 SUCCESS no SHA 7d5208b.... Código integra busca local por YouTube ID validado, comportamento Offline/Hybrid/Online, gate de fingerprint/revision e fallback de metadados da próxima música. Confirmar PR HEAD atual e auditar XML/APK/hash antes de aceite do lote completo.
- AI-14 / PR #158: #965 SUCCESS no SHA 5d4e4e1.... Quality gate CTC calibrável; mede log-probability média/pior, razão de tokens fracos e cobertura não-wildcard; rejeita spans malformados, sobrepostos ou fora dos limites. Resultado positivo significa ACCEPTED_FOR_HUMAN_REVIEW, não aprovação automática, gravação automática de timestamps ou dispensa da revisão humana. Sem thresholds ligados a corpus real, o gate não pode aceitar produção.
- AI-12 / PR #156: HEAD conhecido 99942c6...; #960 FAILURE e #958 FAILURE. Obter logs e corrigir causa real; #955 verde é SHA antigo.
- AI-13 / PR #157: estado registrado anteriormente como HEAD 1ad49c7... e #959 FAILURE. Verificar novo HEAD/run antes de mexer, e validar o contrato exato de vocabulário/tokenizer.
- AI-11 / PR #155: correção de inicialização de constantes no HEAD cf7e89b...; #951 SUCCESS no SHA 19fe2e... foi registrado no histórico. Consultar o HEAD mais recente e confirmar identidade do SHA validado.
- AI-10 / PR #154: #947 SUCCESS no SHA 312a3f3...; confirmar artifact/hash na auditoria do PR se necessário.
- AI-08 / PR #152: #945 SUCCESS no SHA ab05cec...; cache atômico local, chaveado por vídeo/modo/fingerprint/revisão/engine.
- AI-07 / PR #150/#151: #944 e #941 SUCCESS em SHAs anteriores; validar HEAD atual e política Online antes de aceitar.
- AI-06 / PR #149: #940 SUCCESS, 539/539 (413 unitários +126 instrumentados); APK 18.093.444 bytes, SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533.
- AI-02 / PR #146: #924 SUCCESS, 512/512 (386 unitários +126 instrumentados); APK 18.060.682 bytes, SHA-256 a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189.
- AI-01 / SYNC-J23 PR #145: #914 SUCCESS, 505/505 (379 unitários +126 instrumentados); APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Comparação diagnóstica de ocorrências/camadas; não comprova precisão de sincronização acústica.
- AI-03 / PR #147: consultar status terminal do HEAD atual; não aceitar run de SHA antigo como validação do atual.

### PROGRESSO — NÃO INVENTAR
- Último percentual global funcional oficial encontrado nos registros: 62,25%, com meta anterior de checkpoint em 75,00%. Este é o último valor histórico oficialmente documentado, não um recálculo atualizado depois dos lotes AI-01–AI-14.
- Os cinco CIs verdes desta mensagem validam código/testes nos SHAs indicados, mas não provam sozinhos engine acústica integrada, modelo/pesos PT-BR aprovados, precisão em canto real, validação física ou experiência DeX completa.
- DeX continua sem percentual oficial auditável enquanto a matriz de 100 pontos não tiver pesos/aceite definidos. Não atribuir 90%, 95% ou progresso com base em contagem de PRs, commits ou workflows.
- Na próxima retomada, recalcular pelos pesos/checklists aprovados com evidência. Requisito sem peso ou critério auditável deve ficar marcado como não pontuado até sua formalização.
- Meta de trabalho definida pelo usuário: lotes contínuos, preferencialmente 2+ independentes por ciclo, buscando +5,00 p.p. por conversa (ideal +7–10 p.p.) quando houver entrega funcional mensurável. Isso é meta, não crédito garantido.

### PRÓXIMAS AÇÕES
1. AI-12: abrir logs de #960 (e #958), encontrar a causa, corrigir em branch adequada e executar gate completo no novo HEAD: compile, unit, AndroidTest, XML, APK e SHA-256.
2. AI-13: consultar status atual/erro de #959 e HEAD; corrigir apenas a causa observada e validar novo SHA.
3. AI-09: registrar #963/#964 verdes, inspecionar PR #153 e confirmar a integração das dependências; não repetir CIs verdes.
4. AI-14: registrar #965 verde e manter a exigência de calibração real + revisão humana.
5. Reconciliar a pilha AI-07→AI-14 para integração final de produto; manter ASR/transcrição, CTC forced alignment e revisão humana como etapas distintas. Ainda não há pesos de produção aprovados.
6. Em seguida: avaliação acústica com cantores/vozes não vistas, modelo/tokenizer com licença e SHA aprovados, instalação em aparelhos reais e regressão DeX/HDMI/USB-C/áudio/display/temperatura.
7. Continuar a linha PhoneBox/PBOX já validada sem retrabalho: preservar originais SAF, integridade, consentimento, AndroidKeyStore, mTLS e limpeza segura de staging.

### REGRAS DE CONTINUIDADE E ESCOPO
- Projeto: Lyravoxen Android / DeX. Não misturar ArteMica, quizzes ou outros projetos.
- GitHub é fonte da verdade. Manter PRs em draft e sem merge salvo autorização expressa. Não alterar main.
- Esta linha é Android-only: não modificar Windows/PC. Consultar o Windows como referência de paridade quando necessário, sem alterar suas branches.
- Preservar o shell Android DeX/DesktopWorkspace novo; não substituir pelo layout WPF/Windows antigo.
- minSdk 23; compatibilidade com aparelhos antigos e CPU; versão leve; sem root/Shizuku obrigatório, APIs pagas ou serviços pagos.
- Não descartar implementação validada nem repetir gate verde no mesmo SHA. Mudanças funcionais devem atualizar Ajuda/testes e documentos pertinentes.
- PhoneBox: nunca apagar arquivo SAF/original do usuário; manter mTLS AndroidKeyStore TLS 1.2/1.3, pin SHA-256, pares previamente confirmados e consentimento explícito.
- Não tratar likelihood CTC como probabilidade calibrada; revisão humana permanece obrigatória.
- Sugestões são propostas até confirmação expressa do usuário.

