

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

## Checkpoint de continuidade — 06/12/2026
- PR92 DeX taskbar: run 47601202753 SUCCESS, 343/343; APK SHA-256 91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56.
- PhoneBox: PR103 432/432; PR104 435/435; PR105 436/436; PR108 435/435, todos com APK auditado e sem merge automático.
- mTLS ainda bloqueado. PR101 raw AndroidKeyStore TLS1.2/1.3 falha; PR106 server-auth-only também falha; PR107 empty issuer hint não resolve. PR109/110 tinham erros de compilação do teste corrigidos em commits f223cb7b6f7da1be5a022ad81d7f1fa945685bf2 e 37b1e5d997a009e21cf954b08699ccd31cd99056; runs exatas 47610788179 e 47610792522 em andamento.
- Próximo gate: verificar esses dois runs e determinar se PKCS12 software identity funciona com Conscrypt antes de alterar o código de produção. Não remover pinning, mTLS, TLS1.2/1.3 ou fail-closed.
- Global oficial 62,25%; sem crédito percentual automático por esses PRs, pois não há peso funcional pré-registrado para os itens no ledger.
- Preservar Android-only, minSdk23, branch feature/android-foundation como fonte documental, não tocar main/Windows, não fazer merge automático, manter PRs draft e atualizar memória/roadmap/build/queue após cada gate.

## CHECKPOINT ADICIONAL — 06/12/2026 — PhoneBox abrir/compartilhar e isolamento TLS por PKCS#12

### PR111 — ações de abrir e compartilhar arquivos PhoneBox Lite
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/111
- Branch: feature/android-phonebox-pbox6q-open-share; base: feature/android-phonebox-pbox6q-symlink-hardening (PR108).
- Código mais recente: SHA 638d58f3814152bbd204669734ad1a4abcfcad20; head documental atual igual ao código após última atualização.
- Adiciona resolveManagedFile, limitado a arquivo final direto dentro de filesDir/phonebox e às verificações canônico/lexical contra symlink.
- FileProvider privado (exported=false), read grants only, XML permite somente filesDir/phonebox/.
- UI: Abrir (ACTION_VIEW) e Compartilhar (ACTION_SEND + EXTRA_STREAM + ClipData), MIME inferido, somente FLAG_GRANT_READ_URI_PERMISSION; ações em duas linhas para não esmagar nomes em telefones estreitos. Renomear/Excluir continuam com confirmação.
- Instrumentado verifica autoridade content, MIME text/plain, provider não exportado, grants de leitura, ausência de write grant, ClipData/EXTRA_STREAM e rejeição de traversal/.partial.
- Run #47611244534 (código inicial) falhou antes do build por resolução transitória de AGP 9.1.1. Run #47611272618 cobre código anterior; #47611346689 cobre uma revisão intermediária; run exato do código atual #47611372131 está IN_PROGRESS na última consulta. Não declarar aceito antes de XML e APK/hash.
- PR draft, sem merge; QA física de Android Sharesheet/Open-with ainda pendente.

### Diagnóstico mTLS — nova evidência decisiva e correção de race de teste
- PR110 run #47610792522: compilação passou; XML auditado: 436 testes, 6 falhas, zero errors/skipped; APK skipped.
- Quatro falhas são AndroidKeyStore raw mTLS TLS1.2/TLS1.3 e server-auth-only TLS1.2/TLS1.3. Server-auth-only desabilita needClientAuth, portanto não é problema exclusivo de seleção de certificado cliente. Trace mostra alias EC, private key e cadeia disponíveis, mas Conscrypt fecha antes do trust callback do cliente.
- Dois outros failures foram PKCS#12 software mTLS TLS1.3: teste verificava callback server-client antes de aguardar conclusão do serverFuture. Trace mostrava seleção do alias/key/chain no cliente e pin server-side validado; é race na assertion do teste, não evidência de TLS quebrado.
- Software PKCS#12 server-auth TLS1.2/TLS1.3 passou; software PKCS#12 mTLS TLS1.2 passou. Isto isola falha principal para AndroidKeyStore/TLS certificate presentation, ainda sem causa interna definitiva.
- Correção do teste enviada: PR109 commit d08ee8401898f5799fc168b73846fe98e1c332cb, run #47611509126; PR110 commit 0c33b861793b2bf85247b502a4730b80a2093f2d, run #47611513022. O teste agora aguarda serverFuture antes de verificar trust callback. Ambas as CIs IN_PROGRESS na última consulta.
- Não alterar produção TLS até novo controle verde e diagnóstico adicional. Manter TLS1.2/1.3, pinning, mTLS e fail-closed; sem trust-all, cleartext para PhoneBox ou downgrade.

### Governança e métrica
- Global oficial continua 62,25%. PR111 e demais PRs DeX/PhoneBox não recebem crédito sem peso funcional pré-registrado e gate completo.
- Meta do usuário: 90%; diferença aritmética 27,75 p.p., não é progresso creditado.
- Android-only, minSdk 23, manter compatibilidade com aparelhos modestos, não alterar main/Windows, não mesclar PRs draft automaticamente.

### Próximas ações
1. Acompanhar #47611509126 e #47611513022; interpretar resultados de PKCS#12 depois da correção de race.
2. Acompanhar #47611372131 para PR111; se compile falhar, corrigir fonte sem abrir novas frentes; se passar, auditar XML e APK/hash.
3. Se software-key controls verdes e AndroidKeyStore continua falhando, comparar cert profile, provider callbacks, KeyStore entry, SSLContext e assinatura TLS; testar AndroidKeyStore em uma identidade RSA de controle ou com certificado CA/leaf separado antes de mudar produção.
4. Revalidar PR89/95/96/97/98 após correção mTLS; completar receiver→staging→SHA-256→promotion→receipt e ligar ao browser interno.
5. Atualizar docs de retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate importante.

## CONTINUIDADE — 06/12/2026 — PhoneBox file access validado; mTLS diagnostic split; DeX lifecycle guard

### PhoneBox Open/Share (PR111) — CI integral verde
- PR111 branch feature/android-phonebox-pbox6q-open-share; code SHA 638d58f3814152bbd204669734ad1a4abcfcad20; run 47611372131 SUCCESS.
- Reports artifact 15971438898: 436/436 tests, zero failures/errors/skipped.
- APK artifact 15971797606; app-debug.apk 17,929,610 bytes; SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b.
- Open/share via private FileProvider only for canonical final files in filesDir/phonebox; exported=false; read-only grants; MIME; ACTION_VIEW/ACTION_SEND/ClipData; traversal and .partial rejected. Rename/delete remain confirmed. UI actions split into two rows for small screens.
- Physical Android Sharesheet/Open-with QA remains pending; PR draft, no merge.

### mTLS — software PKCS#12 succeeds; AndroidKeyStore fails below wrapper
- PR109 exact run 47611509126: 434 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 TLS controls PASS (server-auth TLS1.2/TLS1.3, mTLS TLS1.2/TLS1.3). Four inherited AndroidKeyStore tests failed; APK skipped.
- PR110 exact run 47611513022: 436 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 controls PASS including pinned alias manager and TLS1.3 mTLS after fixing test assertion race. Four inherited AndroidKeyStore tests failed; APK skipped.
- PR112 default AndroidKeyStore KeyManagerFactory control run 47611735843: 438 tests, 6 failures, 0 errors/skipped. Both new server-auth-only tests using the platform default KeyManagerFactory (without PhoneBoxPinnedAliasKeyManager and without client auth) failed TLS1.2/TLS1.3. This proves the wrapper is not the root cause; fault lies below it in AndroidKeyStore/Conscrypt key or certificate presentation/profile.
- PR112 adds RSA AndroidKeyStore server-auth control with platform KeyManagerFactory, TLS1.2/TLS1.3 and certificate-profile trace (basicConstraints, keyUsage, EKU, SAN, signature and extension OIDs). Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662; run 47612422706 IN_PROGRESS. This separates EC-specific failure from broader AndroidKeyStore behavior.
- Never ship software PKCS#12 private keys as a production workaround; that would make identity exportable. Keep non-exportable key objective, TLS1.2/1.3, pinning, mTLS and fail-closed.

### DeX same-display-ID stale Activity race — code added, CI pending
- PR63 branch feature/android-dex-multi4a-session-reconnect: added unique process-local Activity session token. Activity open/close and frame-monitor callbacks now carry displayId + token; old onDestroy/onStop cannot clear a new Activity that reuses the same display ID.
- Legacy tokenless callbacks are ignored for token-owned sessions.
- Added policy and store tests for stale close/frame-stop callbacks after same-ID reuse.
- Latest code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; docs/head commit b67ef59762ebe6c494b7518b9064101f7f1e8934. No exact-head CI run surfaced yet; do not claim validated.
- PR73 primary/secondary mouse test now sends actual MouseButton.Primary and MouseButton.Secondary press/release, asserting primary callback never fires on secondary and vice versa. Code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI run not surfaced yet.
- PR92 latest head b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS; 237 unit +106 instrumented =343/343. Right-click opens context menu and selecting “Abrir seção: Letras” invokes workspace callback exactly once. APK artifact 15968815994, 17,814,104 bytes, SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.

### Métrica e governança
- Global oficial permanece 62,25%; não atribuir percentual aos novos PRs sem peso funcional pré-registrado e gate aceito no ledger.
- Meta do usuário: 90%; faltam aritmeticamente 27,75 p.p. Não converter testes/CI/APK/documentação em progresso funcional.
- Todas as PRs continuam draft; sem merge automático; não alterar main nem Windows/PC. Android-only, minSdk 23, manter dispositivos modestos, APIs gratuitas/local-first.

### Próximas ações
1. Acompanhar PR112 run 47612422706 e comparar RSA vs EC AndroidKeyStore certificate profile.
2. Se RSA passar, isolar EC AndroidKeyStore e considerar alternativa de algoritmo apenas após revisão de segurança/compatibilidade; se RSA falhar, estudar provider/cert profile/Conscrypt sem trocar para chave exportável.
3. Reexecutar PR89/95/96/97/98 após root cause e fechar receiver→staging→SHA→promotion→receipt.
4. Obter CI exata para PR63 e PR73; corrigir qualquer compile/test e auditar XML/APK.
5. Manter PR111 como funcional validado no emulador; testar sharesheet/open-with em aparelho físico.
6. Atualizar retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate.

## CHECKPOINT — 06/12/2026 — AndroidKeyStore certificate-profile experiment opened

### Evidence from software-key and default-manager controls
- PR109 run 47611509126: 434 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed (server-auth and mTLS, TLS1.2/TLS1.3).
- PR110 run 47611513022: 436 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed, including pinned alias manager and mTLS TLS1.2/TLS1.3.
- PR112 run 47611735843: 438 tests, 6 failures; two new tests using platform default AndroidKeyStore KeyManagerFactory without PhoneBoxPinnedAliasKeyManager and without client-auth failed TLS1.2/TLS1.3. Therefore the custom alias wrapper is not the root cause.
- PR112 added AndroidKeyStore RSA server-auth tests with certificate profile trace. Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662, run 47612422706; compile SUCCESS, instrumentation IN_PROGRESS at last check. RSA result not yet known.
- Official Android documentation states AndroidKeyStore keys remain non-exportable and their attached certificate can be replaced with a CA-signed certificate using KeyStore.setKeyEntry. This motivates PR113; see https://developer.android.com/privacy-and-security/keystore#generate-new-private-or-secret-key.

### PR113 — issued certificate on AndroidKeyStore key
- Branch feature/android-phonebox-mtls-keystore-issued-certificate-control; draft PR https://github.com/jabesguitar/Lyravoxen/pull/113.
- Test-only BouncyCastle 1.87 dependency is androidTestImplementation only; not packaged in production APK.
- Test generates a temporary CA in memory, issues a leaf certificate for the AndroidKeyStore public key with digitalSignature, serverAuth/clientAuth EKUs, SAN localhost/127.0.0.1, then calls setKeyEntry with the same AndroidKeyStore private-key object and alias plus leaf+CA chain.
- Reload asserts the private key remains non-exportable (getEncoded()==null), public key is unchanged, and certificate chain is replaced; then raw TLS1.2/TLS1.3 server-auth handshakes run with exact SHA-256 leaf pinning.
- Code SHA 16d1b792968e2b59c55288779b0c5e80fbe9b4e7; CI runs 47612806102 and 47612806123, with #47612806123 being the Android build/test workflow; both IN_PROGRESS at last check. Do not claim a result until exact-head XML.
- No production TLS behavior changed; this is a diagnostic branch.

### Other current work
- PR111 PhoneBox Open/Share had 436/436 success on code SHA 638d58f3814152bbd204669734ad1a4abcfcad20, run 47611372131, APK SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b. Follow-up test commit 83fb987746e84c08322165ef9783404abe2a5fb9 adds rejection of files outside filesDir/phonebox; run 47612634541 is pending.
- PR92 latest DeX taskbar code SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS, 343/343; context-menu action opens Letras callback exactly once; APK SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.
- PR63 same-display-ID Activity generation guard code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; tests added but exact CI not yet surfaced.
- PR73 primary/secondary mouse input test code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI not yet surfaced.

### Metric / safety
- Official global remains 62,25%; no new functional weight credit. Target 90%, arithmetic gap 27,75 p.p.; do not invent points.
- No merge; do not touch main or Windows. Android-only, minSdk 23, lightweight production dependencies, test-only BouncyCastle.

## ATUALIZAÇÃO DE CONTINUIDADE — 06/12/2026 — PhoneBox SAF export e TLS cert profile

### PR111 — FileProvider scope gate concluído
- Code SHA 83fb987746e84c08322165ef9783404abe2a5fb9; run 47612634541 SUCCESS.
- Reports artifact 15972640495: 436/436, zero failures/errors/skipped.
- APK artifact 15972386380; 17,929,610 bytes; SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- Além de abrir/compartilhar, o teste comprova que o FileProvider rejeita arquivo irmão em filesDir fora de phonebox/. Exported=false, read grant only, no write grant. QA física Sharesheet/Open-with pendente.

### PR112 — RSA AndroidKeyStore não resolve
- Run 47612422706: 440 testes, 8 falhas, zero errors/skipped; compile SUCCESS, instrumentação FAILURE, APK skipped.
- Default KMF EC e RSA AndroidKeyStore falham TLS1.2/TLS1.3; os quatro controles PKCS#12 continuam verdes.
- Certificado autogerado AndroidKeyStore, tanto EC quanto RSA: basicConstraints=-1, keyUsage digitalSignature apenas, EKU=null, SAN=null; chave e cadeia disponíveis, mas handshake fecha antes do trust callback. Falha não é específica de EC, nem do wrapper PhoneBoxPinnedAliasKeyManager.
- Próxima hipótese a testar: perfil do certificado. Não usar PKCS#12 exportável como workaround de produção.

### PR113 — CA-issued leaf no mesmo private key AndroidKeyStore
- Primeiro run 47612806123: compilação Kotlin/unit SUCCESS, instrumentação não iniciou devido conflito de merge META-INF/LICENSE.md entre jars BouncyCastle (test-only). Nenhum resultado TLS foi produzido.
- Correção de empacotamento em commit bfb5d2af295c6ac96e190994b0c395083b29f72a: excluir LICENSE.md/NOTICE.md duplicados no packaging resources. BouncyCastle permanece androidTestImplementation, não vai para o APK de produção.
- Rerun após correção: #47613488783 IN_PROGRESS; aguardar os dois testes de certificate replacement TLS1.2/TLS1.3 e relatório integral.
- O experimento mantém o mesmo AndroidKeyStore PrivateKey não exportável e substitui somente a cadeia X.509 via KeyStore.setKeyEntry; verifica getEncoded()==null e public key unchanged.

### PR114 — exportação segura PhoneBox para SD/USB/SAF
- PR draft https://github.com/jabesguitar/Lyravoxen/pull/114, branch feature/android-phonebox-pbox6q-export-saf, stacked em PR111.
- Serviço copia somente arquivos gerenciados do filesDir/phonebox; destino exige árvore SAF selecionada e permissão persistida de escrita.
- Streaming 32 KiB, limite 512 MiB, SHA-256 e tamanho verificados, staging temporário e promoção via SAF rename; original interno nunca é apagado. Cancelamento cooperativo; sem broad storage permission.
- Testes unitários: cópia/sha/promoção, preservação da origem, cancelamento, traversal/oversize, destino indisponível.
- Código final no momento do checkpoint: deb559aea9d8ca748f8fa07b32e0c2d80b0d12de; docs/head 622ff7c496b32f46c0db8ac1a37be073cbbbf89b. Run #47613358096 IN_PROGRESS; run anterior #47613278866 cobre código anterior. Não declarar aprovado até o run exato e XML/APK.

### Métrica
- Global oficial continua 62,25%; nenhuma nova pontuação sem peso funcional pré-registrado. Meta 90%; gap aritmético 27,75 p.p. Não converter testes, APK, CI ou docs em progresso funcional.
- Preservar Android-only, minSdk 23, sem main/Windows, sem merge automático. Manter produção leve; BouncyCastle apenas no source set androidTest.



## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PhoneBox mTLS/SAF/transfer UI e DeX

### Gates verdes auditados nesta etapa
- PR92 DeX taskbar: run `47601202753`, SHA de código validado `66efcfb3de576458af9902849f04e602bd0d76c3`; 237 unit +106 instrumented =343/343; APK 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`. Teste de clique secundário/context menu passou.
- PR89 PhoneBox AndroidKeyStore mTLS: run `47654921940`, head `8f61926d6c9f089625a46fafa5c3a83e17a4a7cd`; 302 unit +112 instrumented=414/414; APK 17.863.253 bytes; SHA-256 `513c8d2c9e47e7d9320e1c4f33d21b04c02a98c4ecf0a8a6b6e2f3e0b75b4e0a`. Root cause validado: AndroidKeyStore EC precisa autorizar `DIGEST_NONE` e `SHA256` para o caminho TLS; alias padrão v2, sem reescrever a chave v1 nem aceitar automaticamente fingerprint novo. Novo pareamento explícito é requerido para identidade rotacionada.
- PR117 PhoneBox Lite browser/receive: run `47653759417`; 334 unit +114 instrumented=448/448; APK 17.945.988 bytes; SHA-256 `1f557e9e7b1f6e1a` (hash completo registrado no corpo da PR).
- PR119 DeX owner-token/pointer/focus: run `47653422499`; 246 unit +110 instrumented=356/356; APK 17.830.481 bytes; SHA-256 `53ca3f7f` (hash completo registrado no corpo da PR).
- PR120 PhoneBox export progress/cancel: run `47654367506`; 329 unit +117 instrumented=446/446; APK 17.945.994 bytes; SHA-256 `45ee7d4f` (hash completo registrado no corpo da PR).
- PR124 API23 Android 6 compatibility: run `47657031168`; 302 unit +6 instrumented=308/308; zero failures/errors/skipped. Workflow de compatibilidade não produz APK; homologação física Moto G7/G9 Play continua pendente.
- PR132 sender→mTLS receiver→SAF promotion→receipt: run `47658482239`; 427/427, zero failures/errors/skipped; APK 17.879.635 bytes; SHA-256 `08480dc7a83d94f779a1558b91728930786b2b99e77524d344d9a4d9c12097a5`.
- PR135 SAF send coordinator: run `47660788581`, head `76403550b70f11c24993322193bc4ae0c0f42fe0`; 434/434, zero failures/errors/skipped; APK 17.879.625 bytes; SHA-256 `fc5d230942d4bf023e72c5a6d8b0c634406f6392ebbe2a46b18314a979ec14b4`.
- PR137 trace-only: run `47660506006`; 414/414; APK 17.863.258 bytes; SHA-256 `db080cd3510051ae6015e977d576aae05841e14267b7b060c46c0a965412ead3`. Diagnóstico redundante após PR89 verde; manter draft e não promover para produção sem regressão futura.

### Correções e integrações em validação
- PR134 PBOX-6P base foi completada com `PhoneBoxPeerIdentityBundleCodec.kt`, `PhoneBoxPeerIdentityStore.kt`, seus testes, `PhoneBoxInternalStorageCatalog.kt` e quatro testes do catálogo. Head PR134 `732b728adfa040eaaef6e35736a2446217b7a988`.
- PR136 full internal transfer: run anterior `47661009498` falhou na compilação AndroidTest por falta do catálogo interno no merge base. O catálogo e os testes foram restaurados no PR134; PR136 head `a10fe42e9d0d46878675e9b2d1887796290a79c6` acrescenta assertion de que arquivos `.partial` nunca aparecem no browser. Run atualizado `47662747466` IN_PROGRESS; aguardar compile, AndroidTest, XML e APK.
- PR138 PBOX-6R transfer UI integrada: branch `feature/android-phonebox-pboxr-transfer-ui-integrated`, head `3ecc891253b9833882b152282b2622f55d861bf7`, draft PR138. Integra pairing PBOX1, envio SAF→cache→mTLS, listener one-shot em IPv4 privado, recebimento no diretório app-private PhoneBox Lite, hash/promoção e receipt positivo. Testes novos: sem peer confirmado os botões ficam desabilitados; abrir diálogo de recebimento não inicia listener até confirmação explícita. Run inicial `47662561453` falhou por import explícito interno de `Modifier.weight`; removido no commit acima. Run atualizado `47662855014` IN_PROGRESS; aguardar gates integrais.
- PR135 antigo call site de servidor atualizado para a assinatura com fingerprint + DER; o novo gate está verde.

### Segurança/limites preservados
- Android-only; minSdk 23; não alterar `main`, não mesclar automaticamente, não alterar Windows/PC.
- mTLS TLS 1.2/1.3, pin SHA-256, AndroidKeyStore, identidade cliente/servidor, consentimento explícito e fail-closed permanecem obrigatórios.
- Transfer UI usa apenas IPv4 privado literal e peer previamente pareado; listener de uso único, timeout 60s, sem DNS/public IP/cleartext/trust-all/downgrade.
- Envio lê SAF, cria cópia temporária privada limitada pelo espaço de cache com reserva de 64 MiB, nunca move/apaga original; receptor grava em `filesDir/phonebox`, limita a 512 MiB e mantém reserva de espaço, valida tamanho/SHA-256, promove e só então envia receipt positivo.
- CI de emulador não substitui QA físico Wi-Fi/Ethernet, OEM AndroidKeyStore, SAF provider, HDMI/USB-C, áudio, teclado/mouse e dispositivos alvo.

### Métrica oficial
- Global permanece **62,25%**. Nenhum percentual adicional foi creditado por PRs, branches, commits, CI ou APKs sem peso funcional pré-registrado no ledger e gates de aceitação correspondentes. Diferença para meta solicitada de 90%: **27,75 p.p.**
- Não arredondar nem converter testes/documentação em percentual. Mapear entregas ao roadmap ponderado somente após aceite e gates completos.

### Próximas ações
1. Acompanhar run `47662747466` (PR136) e auditar XML/APK se verde; se falhar, corrigir a causa sem retirar asserções.
2. Acompanhar run `47662855014` (PR138); corrigir compile/instrumentation com mudanças pequenas e revalidar até APK + XML + SHA.
3. Auditar o fluxo real em dois dispositivos na mesma rede privada, incluindo recepção, receipt, cancelamento, arquivo grande, espaço insuficiente, peer não pareado e fingerprint errado.
4. Atualizar os registros GitHub após cada gate, mantendo branches/PRs draft e sem merge automático.
