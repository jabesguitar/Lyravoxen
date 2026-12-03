## ESTADO MAIS RECENTE — 03/12/2026 — PRIORIDADE DESKTOP FÍSICO ESTILO DEX

**Instrução prioritária do usuário:** o Lyravoxen Android deve abrir seu próprio desktop no monitor quando o celular for conectado fisicamente a um dock/adaptador. Prioridade número 1 é HDMI/VGA + USB (mouse/teclado) + rede/energia quando o hardware permitir. A experiência deve lembrar Samsung DeX, mas não depender de DeX nem de desktop do fabricante. Receptor LAN/TV Box é rota secundária. Maximizar cobertura de aparelhos econômicos e antigos por DP Alt Mode, DisplayLink USB Graphics e padrões legados específicos (MHL/SlimPort/MyDP). Não declarar compatibilidade sem comprovação.

### Estado atual confirmado
- Branch exclusiva: `feature/android-foundation`; Windows original e `main` preservados.
- Run #38 (ID `47011760096`) passou: compilação Kotlin, assembleDebug e upload. Artefato ID `15674861561`, `Lyravoxen-Android-APK-debug`, 9.583.456 bytes.
- Commit mais recente de código desta etapa: `d5a5b2bdf8c1288b995d2addacb883dd6f4782ca`, shell externo estilo desktop com barra superior, lançador lateral, área de trabalho e barra de tarefas inferior.
- CI #39 (run ID `47012660683`) foi acionado para o commit `d5a5b2b`; consultar antes de distribuir.
- `ExternalDesktopController` usa `DisplayManager` + `Presentation`; navegação externa está ligada ao estado do telefone e os botões de bloco controlam a projeção local.

### Decisões técnicas
- Caminho preferencial: USB-C DisplayPort Alt Mode + hub HDMI/VGA/USB/PD quando o telefone suportar.
- Caminho alternativo essencial: DisplayLink Presenter Android + dock/adaptador com chip DisplayLink genuíno + USB Host/OTG. Synaptics documenta Android 5.0+, mas limitações incluem USB Ethernet não suportada e comportamento variável de carga/USB Host. Meta conservadora de resolução: 1080p.
- MHL/SlimPort/MyDP só em modelos antigos com suporte físico explícito.
- Wi-Fi/LAN/TV Box permanece alternativa, não prioridade.
- O shell Lyravoxen deve ser próprio, sem exigir Samsung DeX. Não incorporar código GPL-3.0 de Dextop/Android Display Extend sem decisão explícita de licença.

### Próximas ações obrigatórias
1. Acompanhar CI #39 e confirmar artefato.
2. Implementar diagnóstico de displays secundários, hot-plug e reconexão do Presentation.
3. Ajustar desktop para resoluções e proporções comuns, com foco em mouse/teclado.
4. Implementar player, fila, letras, Bíblia e biblioteca como operações Android locais e compartilhadas entre telefone/monitor.
5. Validar DP Alt Mode e DisplayLink em hardware real; pedir ao usuário modelo do telefone/dock quando chegar a etapa de teste físico.

---
## ESTADO MAIS RECENTE — 03/12/2026

A atualização cronológica e o estado atual estão registrados no fim deste arquivo. Consulte a seção ATUALIZAÇÃO DE CONTINUIDADE — 03/12/2026 — CONTROLES REAIS NO DISPLAY EXTERNO antes de seguir instruções históricas mais antigas. O estado de CI #38 estava pendente na última consulta. Branch exclusiva: feature/android-foundation; Windows e main intocados.

---
# RETOMADA_ATUAL — Lyravoxen Android

Atualizado em: 02/12/2026 (horário da sessão; commits registrados pelo GitHub em 03/12/2026 UTC)
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch de trabalho Android: `feature/android-foundation`

## Instrução para a próxima conversa

Antes de sugerir ou executar qualquer alteração:
1. Leia este arquivo (`RETOMADA_ATUAL.md`).
2. Leia `MEMORIA_CONTINUA.md` para o histórico geral e `docs/ANDROID_IMPLEMENTATION_LOG.md` para o histórico técnico Android.
3. Consulte a branch `feature/android-foundation` e o GitHub Actions mais recente.
4. Continue do ponto registrado abaixo; não refaça etapas concluídas e não presuma que etapas pendentes foram concluídas.
5. Preserve a separação entre Android e Windows. Não faça merge para `main` nem altere a branch Windows sem autorização explícita.

## Objetivo atual

Construir a versão Android nativa do Lyravoxen, com interface adaptável a celular e tela externa/DeX, preservando a aplicação Windows. A entrega atual é uma primeira estrutura visual; ainda não representa portabilidade funcional completa.

## Decisões e limites confirmados

- O trabalho Android fica isolado em `feature/android-foundation`.
- Não modificar a aplicação Windows nesta etapa.
- Não declarar funções prontas só porque os elementos visuais estão presentes.
- Preservar funcionalidades existentes; conectar as telas Android aos serviços reais em etapas separadas.
- Registrar alterações, commits, erros, correções e pendências neste arquivo e em `MEMORIA_CONTINUA.md`.
- Não fazer merge na branch principal sem aprovação do usuário.

## Feito nesta sessão

1. Atualizado `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt` com estrutura adaptativa:
   - navegação lateral em telas largas;
   - navegação por abas em telas estreitas;
   - áreas Ao Vivo, Letras, Próxima Música, Bíblia e Ajuda;
   - tema claro/escuro;
   - tela Letras com editor e blocos, três colunas em tela larga;
   - tela Próxima Música com área principal de pesquisa/navegação e painel de ações secundário em telas largas;
   - prévia local da projeção.
2. Criado `docs/ANDROID_IMPLEMENTATION_LOG.md`.
3. Investigada falha anterior do workflow: configuração Android solicitava pacote legado `tools`.
4. Corrigido `.github/workflows/android-build.yml`, removendo a solicitação do pacote legado e configurando `platform-tools` e aceite das licenças.
5. Commits relevantes:
   - `98fd65fe7bc209cb7be9943f8a63fe93a5bb8ad0` — primeira implementação da interface adaptativa.
   - `cb06d2666cf5417c7c08ac2331271b9c711d51b0` — documentação inicial Android.
   - `da7b3810ab55a3dc9a553202d23ecf59e089f677` — correção do workflow Android SDK.
6. Somente arquivos Android/documentação/workflow Android foram alterados nesta sequência; nenhum arquivo Windows foi intencionalmente alterado.

## Ponto exato em que parou

GitHub Actions:
- Workflow: `Android APK build`
- Execução: [run #5](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046)
- Run ID: `47003631046`
- Commit da execução: `da7b3810ab55a3dc9a553202d23ecf59e089f677`
- Estado observado: `in_progress`
- Etapas concluídas: checkout, JDK 17, Android SDK, Gradle e `gradle tasks`.
- Etapa em andamento na última consulta: `1 - Compile Android layout and Kotlin sources`.
- Etapas ainda não executadas/concluídas: geração do APK debug e upload do artefato.
- Portanto, **não afirmar que o APK foi gerado nem que a compilação terminou com sucesso**.

## Pendências — executar nesta ordem

### Prioridade 1 — terminar a validação da compilação
- [ ] Consultar novamente o run #5 e verificar o resultado da compilação Kotlin.
- [ ] Se falhar, abrir logs do job e corrigir apenas os erros comprovados.
- [ ] Se passar, confirmar execução de `:app:assembleDebug`.
- [ ] Confirmar upload do artefato `Lyravoxen-Android-APK-debug`.
- [ ] Registrar SHA/commit, resultado e link do artefato.

### Prioridade 2 — validação visual em aparelho
- [ ] Instalar APK debug em aparelho Android compatível.
- [ ] Conferir abertura, ícone, navegação, fontes, tema claro/escuro e adaptação a telas largas/DeX.
- [ ] Conferir se a tela Letras mostra três colunas de blocos no modo largo e se a leitura está confortável.
- [ ] Registrar capturas, erros e correções.
- [ ] Não confundir seleção local de bloco/prévia local com projeção real em monitor externo.

### Prioridade 3 — integração funcional Android
- [ ] Inspecionar arquitetura e serviços já existentes antes de implementar conexões.
- [ ] Integrar player e pesquisa musical.
- [ ] Integrar sincronização automática e manual de letras.
- [ ] Integrar fila/ações da Próxima Música.
- [ ] Integrar biblioteca e reprodução offline.
- [ ] Integrar Bíblia e fontes/pacotes de tradução autorizados.
- [ ] Integrar projeção independente para tela externa.
- [ ] Integrar comunicação com controle remoto/rede quando aplicável.
- [ ] Testar cada função individualmente e registrar resultados.

## Limitações conhecidas da interface atual

- Os botões demonstrativos sem ligação com serviços ainda não executam as funções reais.
- A seleção de bloco atualiza apenas o texto de prévia local.
- A pesquisa de músicas não está conectada a um mecanismo de busca/player.
- A Bíblia ainda não carrega texto de tradução.
- A projeção externa, integração com Holyrics e comunicação em rede precisam de integração e testes.
- A tela adaptativa atual é base de interface, não paridade com Windows.

## Como retomar

Na próxima conversa, o pedido pode ser:
“Leia o arquivo RETOMADA_ATUAL.md, a MEMORIA_CONTINUA.md e o registro Android no GitHub. Consulte o estado atual do Actions e continue exatamente da pendência indicada, sem refazer o que já foi feito e sem alterar a versão Windows.”

## Regra de atualização contínua

Ao encerrar cada etapa importante:
- atualizar este arquivo com estado, pendências e próxima ação;
- acrescentar a entrada cronológica em `MEMORIA_CONTINUA.md`;
- atualizar `docs/ANDROID_IMPLEMENTATION_LOG.md` com detalhes técnicos;
- nunca registrar como concluído algo que ainda não foi validado.


## Registro desta atualização de continuidade

- Criado este arquivo: commit `41c060107f16a67ddf34cf65e1ffb5fbc3451fc6`.
- Atualizado o histórico Android: commit `b70b01367d3d7d53c211b0d7b90d630b0bb18d4a`.
- Acrescentada a atualização cronológica em `MEMORIA_CONTINUA.md`: commit `baef058670ddb7d26d0f8df94fd983e3e4d497d5`.
- Na última consulta após as atualizações documentais, o run #5 ainda aparecia como `in_progress`; a compilação Kotlin não tinha resultado final. Consultar novamente antes de retomar o desenvolvimento.


---

## ATUALIZAÇÃO DE ESTADO — 02/12/2026 — APK DEBUG GERADO

Esta seção substitui o status antigo de execução #5 que ainda aparecia como “in_progress”. A consulta real ao GitHub Actions confirmou a conclusão.

### Resultado confirmado
- Branch: `feature/android-foundation`
- Commit compilado: `da7b3810ab55a3dc9a553202d23ecf59e089f677`
- Workflow: [Android APK build — execução #5](https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046)
- Run ID: `47003631046`
- Resultado: **success**
- Job: `Build Android APK` — concluído com sucesso.
- Compilação Kotlin: `BUILD SUCCESSFUL`.
- Geração: `:app:assembleDebug` — `BUILD SUCCESSFUL`.
- Upload: concluído; artefato `Lyravoxen-Android-APK-debug` disponível.
- Artefato ID: `15672010410`; tamanho ZIP: 9.462.400 bytes; retenção indicada pelo GitHub até 17/12/2026.
- Link direto para baixar o artefato: https://github.com/jabesguitar/Lyravoxen/actions/runs/47003631046/artifacts/15672010410

### Situação real do produto
O APK está pronto para **primeiro teste de instalação e interface**, não para homologação de todas as funções do Lyravoxen Windows. A revisão do código confirmou:
- Navegação, mudança de tema durante a sessão, edição local de título/intérprete/letra, separação de blocos e prévia local estão presentes.
- A seleção de bloco altera apenas a prévia local do próprio aplicativo.
- Botões de controle ao vivo, preparar/tocar próxima e localizar Bíblia ainda são demonstrativos/inertes.
- A caixa de pesquisa não executa busca real; não há player YouTube integrado.
- O cliente HTTP remoto existe como classe, mas não está conectado à interface nem foi validado contra o servidor Windows.
- Não há ainda biblioteca persistente de músicas/letras, sincronização temporal real, leitura bíblica, projeção externa independente ou reprodução offline.
- Não foi possível testar em aparelho físico pelo ambiente de CI. O usuário precisa fazer o primeiro teste em Android real.

### Como instalar e fazer o primeiro teste
1. Abra o link do artefato acima, estando conectado ao GitHub.
2. Baixe `Lyravoxen-Android-APK-debug` (arquivo ZIP) e extraia o conteúdo.
3. No Android, permita temporariamente a instalação de aplicativos desta fonte, se o sistema solicitar.
4. Toque em `app-debug.apk` para instalar. O app exige Android 8.0/API 26 ou superior.
5. Abra o Lyravoxen e teste: abertura/ícone; navegação entre Ao vivo, Letras, Próxima Música, Bíblia e Ajuda; tema claro/escuro; digitação de título/intérprete; colagem de letra com parágrafos separados por linha em branco; seleção de blocos e mudança da prévia local; rotação e tamanhos de tela.
6. Em celular, verifique legibilidade e rolagem. Em tela externa/DeX, verifique painel lateral, proporção e três colunas de blocos.
7. Não use os botões inertes como teste de função: eles ainda não executam comandos reais. Não considerar prévia local como projeção para telão.
8. Envie capturas e descreva qualquer falha (modelo do aparelho, versão Android, tela, ação e resultado esperado/obtido).

### Próxima etapa técnica
- [ ] Obter retorno do teste físico inicial (instalação, abertura, ícone, navegação, responsividade e estabilidade).
- [ ] Corrigir problemas comprovados de interface/estabilidade, sem alterar Windows.
- [ ] Em seguida, implementar e testar funções reais por módulo: persistência local e biblioteca; integração remota com API Windows; player e pesquisa; sincronização; Bíblia com fonte autorizada; projeção externa; offline.
- [ ] Cada função só será marcada concluída após teste real.

**Regra de continuidade:** não declarar o projeto Android completo. O APK #5 é uma compilação debug válida para primeiro teste de interface, com as limitações acima. Branch Windows e `main` permanecem intocadas.


---

## CONTINUIDADE — PORTABILIDADE WINDOWS → ANDROID/DeX — 02/12/2026

### Diretriz do usuário
Ler e estudar o código Windows como fonte funcional e transferir o que for possível para Android/DeX. **Não modificar arquivos Windows, não mesclar branches e não alterar main.** Objetivo: concentrar o máximo de recursos num único pacote antes de pedir o teste físico do usuário.

### Leitura da implementação Windows
Foram inspecionados diretamente os serviços/fluxos existentes, incluindo:
- `MainWindow.Remote.cs`: mapa de comandos aceitos pelo servidor remoto e fluxo de autenticação PIN.
- `RemoteControlServer.cs`: HTTP local, rota `/api`, PIN, pedidos, áudio e QR.
- `MainWindow.RemoteLive.cs`: envio de letras atual/próxima, estimativa de tempos, marcação por toque e estado de sincronização.
- `MainWindow.RemoteQueue.cs` e `MainWindow.NextLyrics.cs`: fila, preparar/tocar próxima, consulta e confirmação de letra, biblioteca e nomes.
- `BibleReaderService.cs`: Midvash, versões autorizadas e cache de livros/capítulos.
- `TapSyncPlanner.cs`: separação de estrofes, estimativa de início e construção de cues.

### Portado para Android nesta etapa
- Cliente remoto agora interpreta JSON e erros HTTP/PIN do endpoint Windows.
- Tela Ao Vivo: endereço IP/porta e PIN persistidos, teste de estado, play/pausa, encerrar, frase anterior/próxima, limpar telão e voltar ao automático.
- Próxima Música: player YouTube incorporado oficial e busca, preparar/trocar próxima, tocar próxima, adicionar à fila, avanço automático, seek/volume, verificar/confirmar letra, corrigir nomes e busca Vagalume usando a chave já configurada no Windows.
- Letras: biblioteca local persistente no aparelho, enviar letra para faixa atual/próxima, estimar tempos e iniciar/marcar/desfazer/finalizar/cancelar marcação no Windows.
- Bíblia: consulta dos livros/capítulos pela mesma API Midvash e versões listadas no serviço Windows; cache local privado; comandos para projetar capítulo/limpar telão no PC.
- Projeção independente: classe Android `Presentation` para enviar blocos selecionados a display secundário que o Android classifique como Presentation.
- Todas as alterações permanecem sob `android/**`; nenhum arquivo Windows foi alterado intencionalmente.

### Limites conhecidos — não prometer paridade total ainda
- Comandos remotos exigem PC, Windows Lyravoxen ativo, rede local e PIN.
- Player Android é o embed oficial do YouTube; depende de internet/políticas do YouTube, sem extração ou remoção de anúncios.
- Biblioteca local guarda metadados e letras, não áudio protegido.
- Sincronização temporal/estimativa e marcação por toque executadas no Windows conectado; reconhecimento automático Android ainda não existe.
- Bíblia exige internet na primeira consulta; depois capítulos consultados ficam em cache local.
- Projeção Android Presentation depende de o DeX/dock expor display secundário; ainda não testada em hardware real.
- APK é debug, não release assinada.

### Build
- O build #5 aprovado pertence à fundação anterior, não valida as novas funções.
- Commits recentes de portabilidade e build runs #7 em diante devem ser consultados; o último commit desta atualização documental e o Actions correspondente devem ser verificados antes de distribuir o APK.
- Próximo passo: aguardar o Actions do HEAD mais recente, corrigir erros de compilação; somente após sucesso baixar o artefato daquele commit.

### Teste único desejado pelo usuário
Depois de build verde, usuário fará uma sessão de teste integrada, quando tiver montado celular + DeX/dock + HDMI + teclado/mouse. Checklist único: instalação/abertura/ícone; interface ampla e celular; player YouTube; conexão PC/IP/PIN; play/pausa e seek; preparar/tocar próxima/fila; envio de letra; marcação/estimativa; leitura bíblica/cache/projeção Windows; projeção Presentation em tela externa; persistência da biblioteca; reconexão/rede. Coletar todas as pequenas correções depois dessa rodada, sem pedir testes fragmentados antes.


### Roteiro único de validação física
- Criado `docs/ANDROID_DEX_TEST_CHECKLIST.md` com uma sessão integrada para instalação, interface, player, integração PC/IP/PIN, letras/sincronização, Bíblia, DeX e projeção externa. O usuário prefere executar tudo depois de montar o equipamento, e devolver as pequenas correções em lote.
- Link: https://github.com/jabesguitar/Lyravoxen/blob/feature/android-foundation/docs/ANDROID_DEX_TEST_CHECKLIST.md


---

## BUILD FINAL PARA PRIMEIRO TESTE INTEGRADO — 02/12/2026

<badge>Build aprovado</badge>
- GitHub Actions: [Android APK build #23](https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500)
- Run ID: `47006132500`
- Commit do workflow/build: `6df143ae0c68118b83f9497412fca959d422e376`
- Resultado: **success**.
- Compilação Kotlin e `:app:assembleDebug`: sucesso.
- Upload do artefato: sucesso.
- Artefato: `Lyravoxen-Android-APK-debug`, ID `15671577280`, ZIP de 9.543.230 bytes, válido até 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47006132500/artifacts/15671577280
- O build inclui o código Android/DeX portado e o botão de abrir/fechar a projeção externa. É APK debug, não release assinada.

### Entrega para o usuário
- Executar uma única sessão de teste integrado quando o equipamento DeX estiver montado.
- Seguir `docs/ANDROID_DEX_TEST_CHECKLIST.md`; enviar todas as falhas e capturas em uma única devolutiva.
- A primeira consulta bíblica exige internet; a integração remota exige Windows ativo e mesma rede; o YouTube usa player oficial; a projeção externa depende de suporte do DeX/dispositivo.
- Não há validação física realizada pelo CI. O build verde confirma compilação e empacotamento, não garante comportamento em todos os aparelhos.

### Pendências reais após o teste
- Corrigir pequenos problemas de compatibilidade/layout encontrados no hardware do usuário.
- Evoluir recursos Android independentes que ainda não foram portados: reconhecimento automático de áudio, player/offline de mídia local e demais integrações que exigem hardware/serviços específicos.
- Não alterar Windows nem fazer merge para `main` sem autorização.


---

## NOVA DIRETRIZ PRIORITÁRIA — 03/12/2026 — Android independente e desktop próprio

### Decisão expressa do usuário
O Android/DeX deve ser **totalmente independente do Lyravoxen Windows e do Holyrics**. O usuário não dispõe de Samsung DeX e quer que o próprio Lyravoxen abra uma área de trabalho horizontal em monitor/TV quando conectar um cabo/hub USB-C. O sistema deve funcionar no maior número possível de aparelhos, inclusive econômicos.

O modo desktop não pode depender do desktop do fabricante. Deve ser uma interface do próprio Lyravoxen, com navegação, área de trabalho, barra de ferramentas e operação com mouse/teclado.

### Pesquisa feita
- USB-C DP Alt Mode: melhor caminho cabeado, mas depende de vídeo nativo no telefone.
- DisplayLink: alternativa USB para aparelhos sem DP Alt Mode, mas exige chipset DisplayLink real, USB Host/OTG e energia; há restrições no Android.
- Receptor Web local: alternativa a desenvolver para telefones sem saída física, usando navegador de Smart TV/TV Box na mesma rede.
- XDesk GPL-3.0: referência aberta para estudar arquitetura de desktop e receiver sem fio; revisar licença antes de qualquer reutilização.
- Miracast/cast: opção adicional quando suportada, não universal.

Documento completo: `docs/ANDROID_EXTERNAL_DISPLAY_COMPATIBILITY.md`.
Arquitetura atualizada: `docs/ANDROID_ARCHITECTURE.md`.

### Auditoria técnica já realizada
- O atual `ExternalProjectionController.kt` mostra apenas texto via Presentation; não é um desktop completo.
- `MainActivity.kt` só adapta a interface à largura da janela e não detecta/abre automaticamente um desktop externo.
- A versão atual ainda chama comandos remotos Windows para várias funções; isso não cumpre a independência solicitada.
- Hub HDMI/VGA genérico não gera vídeo se o celular não tiver DP Alt Mode. DisplayLink é uma tecnologia diferente e requer hardware próprio.
- Não exigir root/Shizuku/ADB como requisito básico para o público geral.

### Trabalho documentado nesta atualização
- Pesquisa de caminhos de saída, limites e matriz inicial de compatibilidade.
- Plano de desktop externo completo, receptor Web local e serviços Android locais.
- Nenhum arquivo Windows foi alterado; nenhuma mudança foi feita em `main`.

### Próximas tarefas obrigatórias
1. Implementar detector de displays e eventos de conexão/desconexão.
2. Criar workspace completo no monitor externo (não apenas apresentação de letras).
3. Criar receptor Web local com autenticação/reconexão para aparelhos sem vídeo cabeado.
4. Migrar player, fila, sincronização, biblioteca, Bíblia e Ao Vivo para serviços Android locais; remover dependência obrigatória do servidor Windows.
5. Avaliar DisplayLink com hardware genuíno e testes reais antes de recomendar compra.
6. Otimizar para RAM/CPU baixas e saída 720p/1080p.
7. Validar em CI e só depois preparar novo APK para uma única sessão de teste integrado.

**Estado atual:** pesquisa e arquitetura atualizadas; os novos caminhos ainda não estão implementados. O APK #23 não deve ser tratado como entrega que atende à nova exigência.

 
---

## IMPLEMENTAÇÃO EM ANDAMENTO — 03/12/2026 — Desktop externo + receiver Web

### Código criado
- `android/app/src/main/java/com/lyravoxen/android/data/ExternalDesktopController.kt`: detector DisplayManager e shell Compose próprio em Presentation; tenta abrir automaticamente ao detectar display externo.
- `android/app/src/main/java/com/lyravoxen/android/data/WebDesktopReceiver.kt`: receiver HTTP local opcional para navegador de TV/TV Box, porta 8765, token aleatório temporário, endpoint somente leitura e página responsiva.
- `MainActivity.kt`: atualiza snapshot para o desktop externo; Ajuda permite ligar/desligar receiver e copiar URL; receiver encerra no onDestroy.
- Commits de código nesta sequência: `d728e5b697e433da62db9094c645c0684d8bbadf`, `d92dded8ac66de367f99f131d5ec9806edb39269`, `ea77bcecee52c048bf336cb841f947bc0c7bda71`, `a90d5c6396e5f199818f6ab65abc3c02b72be1cf`, `3fc634777dfb24a37e2e9cbd82e2ce01c08dcf0b`, `937cd754a4451ca1212e0e438098eec661aa924d`, `0b191933a1fbeeee21b6ccb52ac240c3a1e5bef4`, `ab7e0b5c116283e7d4ce1bdcaf32f566fe1a8a06`.

### Como testar quando houver APK verde
1. Instalar o APK novo.
2. Se houver conexão cabeada que o Android reconheça, abrir Lyravoxen; a área externa Compose deve aparecer automaticamente.
3. Para aparelho sem saída de vídeo, conectar telefone e TV/TV Box à mesma rede Wi-Fi, abrir Ajuda > Iniciar receptor, copiar URL e abrir no navegador da TV.
4. Verificar se a tela mostra música/intérprete/letra; desligar receiver ao terminar.

### Limites ainda presentes
- Presentation é shell visual; não é ainda uma área de trabalho completa com todas as funções.
- Receiver Web é somente visualização; sem botões de controle, streaming de áudio ou acesso à biblioteca.
- O receiver precisa de rede local com comunicação entre dispositivos habilitada.
- DisplayLink não foi integrado ao APK; exige Presenter oficial e dock/adaptador genuíno.
- Funções essenciais ainda dependem de Windows em alguns fluxos. Não declarar independência total.
- Build CI do código mais recente ainda precisa ser confirmado; não distribuir APK anterior como se incluísse esta implementação.

### Próximas tarefas
1. Confirmar build e corrigir erros.
2. Melhorar desktop externo para compartilhar navegação/ações do app.
3. Tornar receiver persistente e seguro, com controles locais autorizados, se necessário.
4. Migrar operações Ao Vivo, player/fila, sincronização, Bíblia e biblioteca para serviços Android locais.
5. Fazer matriz de compatibilidade e teste em aparelhos econômicos.

Preservar Windows e não fazer merge em main.

### Atualização de validação — 03/12/2026
- Correção de contexto da Presentation: `ab7e0b5c116283e7d4ce1bdcaf32f566fe1a8a06`.
- Ajuste de rótulo do receiver: `3929b4afc97701258e41732e52a7ed4605fb82f2`.
- Actions #31 e #32 foram canceladas por pushes sucessivos e não validam o código.
- Actions #34, run ID `47009704953`, para o commit `3929b4afc97701258e41732e52a7ed4605fb82f2`, estava em execução antes da compilação Kotlin na última consulta. Verificar resultado e logs.
- Não entregar APK anterior como se incluísse o desktop externo e receiver Web.


## Atualização — correção da compilação Android #34 (03/12/2026)

A execução #34 (run `47009704953`, commit `3929b4afc97701258e41732e52a7ed4605fb82f2`) falhou em `:app:compileDebugKotlin`. Erro exato: `ExternalDesktopController.kt:17:43 Cannot access 'val RowColumnParentData?.weight: Float': it is internal in file.` A causa identificada foi a importação explícita `androidx.compose.foundation.layout.weight`, que não deve ser importada diretamente; os usos `Modifier.weight(...)` permanecem nos escopos de `Row`/`Column`. Correção mínima enviada no commit `4647dce22eff3c2b7bfd7c0868a7598e7442df21`, removendo somente essa linha de importação. Windows e `main` não foram alterados. **Pendente:** confirmar nova execução do workflow e sucesso de compilação; ainda não declarar APK aprovado.

**Retomada:** conferir o workflow Android acionado pelo commit corretivo. Se não houver execução, iniciar uma compilação na branch `feature/android-foundation`. Corrigir somente o próximo erro comprovado, se existir.

### Atualização adicional — 03/12/2026
- `minSdk` Android foi reduzido de 26 para 23 (Android 6.0) no commit `ad576f2`; Android 5.x ainda não é suportado pelo APK atual.
- O fluxo de projeção duplicado foi unificado: `MainActivity` agora usa `ExternalDesktopController.toggle()` para abrir/fechar o único desktop externo; a segunda `Presentation` de texto deixou de ser usada para evitar sobreposição.
- Commits de integração: `2ec5abf` (toggle/ocultação manual), `1d199ea` (unificação em MainActivity), `bc3d73e` (rótulos do desktop) e `ad576f2` (minSdk 23).
- Execuções #39 e #40 foram canceladas por pushes subsequentes, não são falhas de compilação. A execução #41 também foi cancelada durante nova atualização; a alteração `minSdk=23` ainda precisa de build final confirmado.

## Retomada — matriz inicial de aparelhos do usuário e correção CI (03/12/2026)

### Aparelhos disponíveis para orientar compatibilidade
- Motorola Moto G32.
- Xiaomi Redmi Note 13 (variante 4G/5G ainda não confirmada).
- Motorola Moto G9 Play.
- Motorola Moto G7 Play.
- Samsung antigo, estimado pelo usuário em torno de 2018; modelo desconhecido.

### Leitura técnica inicial (não equivale a teste físico)
- Redmi Note 13 convencional: Xiaomi confirma USB-C e OTG, mas informa explicitamente que não suporta saída de vídeo com fio. Não recomendar cabo USB-C→HDMI passivo para esse modelo. Avaliar DisplayLink com hardware genuíno e Presenter, sujeito a teste.
- Moto G9 Play: ficha Motorola confirma USB-C 2.0; não foi encontrada confirmação oficial de DisplayPort Alt Mode. Tratar vídeo USB-C direto como não confirmado e investigar OTG/DisplayLink.
- Moto G7 Play: ficha Motorola informa USB-C e USB 2.0; não há confirmação de saída de vídeo. Tratar como não compatível com cabo HDMI passivo até prova oficial em contrário; avaliar OTG/DisplayLink.
- Moto G32: Motorola confirma USB-C para carga, transferência de arquivos e dados com dispositivos conectados; isso não confirma vídeo DisplayPort. Tratar DP Alt Mode como não confirmado e avaliar DisplayLink.
- Samsung antigo: compatibilidade impossível de determinar sem modelo/código SM-xxxx. Não presumir DeX nem MHL.

### Falha de compilação identificada e correção enviada
- Android build #43, run ID `47012907744`, commit `ad576f2`, falhou na compilação Kotlin.
- Erros exatos em `ExternalDesktopController.kt`: referência `width` não resolvida (linha 210) e `fillMaxHeight` não resolvida (linha 233).
- Causa: imports ausentes de `androidx.compose.foundation.layout.width` e `fillMaxHeight`.
- Correção mínima enviada no commit `cb1275c43e181ca3aa734d45c1a1171cf06ad905`; nenhuma lógica de interface foi alterada.
- Pendente: confirmar o próximo workflow Android. Não há APK novo aprovado após essa correção.

### Próxima etapa
1. Confirmar o build após `cb1275c`.
2. Criar diagnóstico dentro do app para coletar modelo Android, versão, USB Host/OTG e displays externos detectados.
3. Usar o diagnóstico para classificar o Samsung antigo e os aparelhos em perfis de conexão.
4. Evoluir suporte DisplayLink e desktop, sem tratar adaptador USB-C HDMI passivo como solução universal.

Preservar `main` e Windows sem alterações. Trabalho permanece em `feature/android-foundation`.


## Continuidade — desktop físico como prioridade absoluta (03/12/2026)

O usuário reforçou que o desktop físico estilo DeX é o produto principal, sem reduzir o projeto a paliativos. Wi-Fi/LAN/TV Box é contingência para aparelhos em que não exista caminho físico viável. Não solicitar que o usuário traga/identifique um telefone específico; planejar por famílias de hardware e marcas, com diagnóstico automático no próprio app.

### Build confirmado
- Run #44: `47014034619`, commit `cb1275c`, sucesso em Kotlin, assembleDebug e upload.
- Artefato #44: `Lyravoxen-Android-APK-debug`, ID `15674848548`, SHA-256 `4a454444fb77dff9dbe3d2c673dcb87a4f633a4d267299f944e9568f9df37336`, expira 17/12/2026.
- Esse artefato antecede o diagnóstico e a alteração de manifesto descritos abaixo; não o apresentar como versão com essas duas mudanças.

### Implementações posteriores ao #44 (build pendente)
- Commit `f254c28`: Ajuda agora coleta relatório de fabricante/modelo/dispositivo, versão/API Android, ABI, USB Host declarado, dispositivos USB conectados e telas detectadas (resolução/refresh/estado/flags), com botão copiar.
- Commit `c030828`: `MainActivity` declara `resizeableActivity=true` para participação em multi-window/desktop windowing quando o sistema oferece suporte.
- Build Android pós-alterações pendente; aguardar CI e corrigir somente erros comprovados.

### Arquitetura de compatibilidade definida
1. Android desktop nativo do fabricante/sistema, quando o aparelho oferece saída de vídeo e desktop windowing.
2. DP Alt Mode + desktop próprio Lyravoxen em `Presentation`, quando a tela secundária é exposta pelo Android.
3. DisplayLink Presenter + dock genuíno como rota física alternativa em aparelhos OTG sem DP Alt Mode; considerar espelhamento e interface Lyravoxen própria otimizada, sem prometer segunda tela independente.
4. Receiver LAN/TV Box como contingência final.

Limitações: DisplayLink oficial documenta 1 monitor até 1080p, OTG/USB Host, restrição de conteúdo protegido, Ethernet USB não suportada e possível conflito de carga/USB Host. DP Alt Mode é hardware/SoC dependente. Desktop windowing Android é OEM/device dependent. USB Host detectado não prova DP Alt Mode.

### Próximas etapas
1. Confirmar build após `f254c28` e `c030828`.
2. Criar modo de interface espelhada Lyravoxen para DisplayLink, claramente separado da Presentation independente.
3. Acrescentar atalhos de teclado, navegação por foco, hover e mouse/trackpad.
4. Construir player Android local com Media3/MediaSessionService, seleção de arquivos SAF e fila compartilhada.
5. Integrar Letras/Bíblia/Biblioteca ao mesmo estado operacional e ao desktop externo.
6. Automatizar testes de estado, reconexão de display, diferentes densidades/resoluções e fluxo de mídia.

Não tocar em `main` nem nos arquivos Windows. Não afirmar compatibilidade física sem teste/documentação específica.


## Estado de continuidade — 03/12/2026, etapa de desktop adaptável

- Build #44 (`47014034619`) confirmado verde e artefato #44 disponível; ele não contém os diagnósticos e ajustes posteriores.
- Diagnóstico de hardware foi implementado em `MainActivity.kt` no commit `f254c28`.
- Manifesto declara `resizeableActivity=true` no commit `c030828`.
- Desktop externo recebeu navegação de teclado no commit `0fe0948`: setas/PageUp/PageDown para blocos; F1–F5 para áreas.
- Layout principal ativa a composição ampla a partir de 600dp no commit `bfce4da`, para acomodar telas externas de densidade alta/720p.
- CI consolidado para as alterações até `0fe0948`: run #47 foi cancelado por push posterior, não falha. Run #48, ID `47014874054`, commit `bfce4da`, está em execução e inclui diagnóstico, manifesto, teclado e breakpoint. Aguardar resultado.
- Pesquisa oficial confirmou: Android 16 QPR3 connected display apenas em dispositivos suportados; DP Alt Mode depende de hardware; DisplayLink Presenter usa espelhamento USB/OTG, com limites oficiais de um monitor até 1080p, restrição de conteúdo protegido, Ethernet USB não suportada e possível conflito de energia/USB Host.
- Xiaomi Redmi Note 13 4G/5G não oferece saída de vídeo com fio, embora aceite OTG; DisplayLink é a rota física alternativa a investigar. Moto G32/G9 Play/G7 Play não foram confirmados com DP Alt Mode.
- Próxima grande etapa funcional: player Android local com Media3/MediaSessionService, seleção persistente de MP3/WAV via Storage Access Framework, fila e estado compartilhado com o desktop. O app atual ainda depende do computador Windows para alguns comandos; independência total não está concluída.


## CONTINUIDADE — build #48 e robustez de monitor (03/12/2026)

- CI #48 (run ID 47014874054) concluiu com sucesso: compilação Kotlin, geração do APK debug e upload do artefato.
- Commit validado pelo CI: bfce4da5446ac573312508db3c4be5f36b975269.
- Artefato: Lyravoxen-Android-APK-debug, ID 15675414934, SHA-256 9c72fb101ef8a72f58979b10f4d7854b12051b0ca5e3ff5f08116985efccbb63. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47014874054
- Após o build #48, ExternalDesktopController.kt foi endurecido para selecionar a tela Presentation ligada com maior resolução disponível, validar conexão/estado, tratar hot-plug e religamento, e descartar apresentações inválidas. Commit: 7bd45dc0a2d2d38c6f1bd1fb3f8e4bd1d9221a35.
- A Ajuda Android agora explica a diferença entre desktop independente via Presentation e espelhamento do DisplayLink Presenter, orientando rotação para paisagem no modo espelhado. Commit: a50fbdc77d3f5c2f02b4ac779b7b8359c6371f9a.
- Atenção: o APK do build #48 não contém essas duas alterações posteriores. O próximo build Android precisa validá-las.
- Próxima etapa: auditar e implementar player Android local-first com Media3 + MediaSessionService + Storage Access Framework; em seguida, integração dos controles e estado com desktop externo. Ainda não há validação física em aparelhos ou docks.


## ETAPA EM CURSO — player local Android (03/12/2026)

- Adicionada dependência AndroidX Media3 ExoPlayer + MediaSession 1.5.1, compatível com o minSdk 23 pretendido.
- Criado LocalAudioService com MediaSessionService/ExoPlayer para reprodução em segundo plano e integração com controles de mídia do Android.
- Manifesto registra o serviço foreground mediaPlayback e as permissões exigidas.
- Tela Letras ganhou seletor de arquivo de áudio via Storage Access Framework e controles reproduzir/pausar. URI escolhida e permissão persistente são registradas nas preferências; não é feita cópia automática do arquivo para a pasta privada.
- Código da implementação: commits 57378af5b66a421b65e09c80b819ee2dc1812491, 5689941de6cc592bd70af251a581c78bbd82b406, 2abee2c11edad89583bf1fb2ddeb2f8217480242, 2c47e2abea5aa29f0be5038aea1d25c4bd9c77b9, bca238d8cf369db826793dd354a07409a312ec33, 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1.
- CI #56 (run ID 47015797001) estava em execução na etapa de compilação Kotlin na última consulta. Não afirmar que o player compila ou funciona até concluir o CI e testar em aparelho.
- Pendências imediatas: validar CI #56; corrigir erros de compilação; confirmar reprodução local, controles de mídia/notification, retorno ao app e acesso URI após reiniciar; depois adicionar fila/metadata e controles no desktop externo.


## RESULTADO DA VALIDAÇÃO — CI #56 (03/12/2026)

- Run #56, ID 47015797001, terminou com sucesso no commit 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1.
- Etapas: compilação de layout/Kotlin, assembleDebug e upload do APK — todas concluídas com sucesso.
- Artefato: Lyravoxen-Android-APK-debug, ID 15676901156, 12.766.434 bytes, SHA-256 5b0b3dd83c948ab8d8d154c5b7d28984571e0fc42028b0a397d9be17949db218.
- Link Actions: https://github.com/jabesguitar/Lyravoxen/actions/runs/47015797001
- Isso valida compilação e empacotamento; ainda não valida reprodução em aparelho, notificação em segundo plano, persistência de URI em todos os provedores, nem compatibilidade física com monitores.
- Próxima ação: teste de áudio local em Android 6+ (SAF, MP3/WAV, pausa/retomada, segundo plano e reabertura); depois evoluir playlist, metadados e sincronização com o desktop externo.


## VALIDAÇÃO DA FILA DE ÁUDIO — CI #60 (03/12/2026)

- CI #60 (run ID 47016349727) passou no commit ccf1cc560dbf75084ddc05fa8f3432733e79689f.
- Compilação Kotlin, assembleDebug e upload concluídos com sucesso.
- Artefato: Lyravoxen-Android-APK-debug, ID 15677895643, 12.770.426 bytes, SHA-256 d40cd5668fa64c7bfbf159d11f1ebc93947c3d76662f35568df14e974a6960bd.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016349727
- Tela Letras agora seleciona múltiplos arquivos via SAF, monta fila local, apresenta contagem, oferece anterior/tocar/pausar/próxima e define título de faixa para metadados do MediaSession. A fila/URIs são persistidos em preferências.
- Limite atual: seleção de novo conjunto substitui a fila anterior; não há ainda gestão/ordenação individual de faixas nem teste real de reprodução em aparelho. O arquivo continua no local original.
- Próximo: comparar fila persistida com fila ativa do serviço para evitar restauração obsoleta, validar acesso URI após reinício e testar controles de mídia em aparelho.


## VALIDAÇÃO — CI #62 (03/12/2026)

- CI #62 passou no commit 67c82ab594839d1a4ff8a402e06b563f936fc513. Kotlin, APK e upload aprovados.
- Artefato ID 15676766606, tamanho 12.770.596 bytes, SHA-256 fa69dc48cca3ccfa74f919a8c430491c15f72e0e2c4870a52824adbc8a8bcde0.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47016799403
- A restauração da fila agora compara as URIs persistidas com a fila ativa do MediaSession; evita reinicializar a fila se já for a mesma e substitui fila ativa divergente.
- Próxima etapa aprovada sem necessidade de decisão: conectar controles do player ao desktop externo, mantendo o mesmo MediaController/MediaSession.


## VALIDAÇÃO DO DESKTOP + PLAYER — CI #67 (03/12/2026)

- CI #67 passou no commit 11bdc9870534f839c51f6434c62fb42bc2ecf893. Compilação, APK e upload concluídos.
- Artefato ID 15677534196, 12.775.276 bytes, SHA-256 5f5d6babaca345b60386776b5b5a4d9a401815c6f6d421b1fdeceda352cab651. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017463145
- CI #66 falhou por ausência do import android.content.Context no helper de metadados; correção aplicada em #67. A lógica de desktop/player externo foi compilada junto e está no APK #67.
- O desktop Presentation agora exibe faixa atual/estado e botão Tocar/Pausar; botão e tecla Media Play/Pause acionam o mesmo MediaController do telefone. Estado do MediaSession é refletido no snapshot do monitor.
- Próxima etapa: controles anterior/próxima no desktop externo e reforçar reconexão/estado do serviço; ainda precisa de teste físico de áudio e monitor.


## VALIDAÇÃO — CI #72 (03/12/2026)

- CI #72 passou no commit a554a3c0797bc1edf5035e069880d36a60307b5b. Compilação, assembleDebug e upload aprovados.
- Artefato ID 15677653006, 12.776.784 bytes, SHA-256 434e4fb70e91d892175168c84e214529025836fc8c4ab83d497a95c39034ccf7.
- Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47017970525
- O desktop externo agora tem faixa atual, Tocar/Pausar, Anterior e Próxima ligados ao mesmo MediaController; botões anterior/próxima ficam desativados quando a fila tem uma faixa ou está vazia. Teclas multimídia play/pause/previous/next também são tratadas.
- Próxima etapa: adicionar testes de lógica do snapshot/queue e auditoria de dimensões do desktop em 4:3, 16:9, 720p e 1080p; teste físico ainda pendente.


## TESTES UNITÁRIOS E CI #78 — 03/12/2026

- Adicionado AudioQueueStore puro para codificar/decodificar URIs SAF e comparar fila persistida com a fila ativa do MediaSession.
- Quatro testes JUnit verificam round-trip e ordem, entradas vazias/brancas, duplicatas e comparação de fila/ordem.
- Workflow Android agora executa :app:testDebugUnitTest antes de gerar APK.
- CI #78 passou no commit 394f963d2d13bf8ec61826f8a45d71668fb31c55; compilação e testes unitários, assembleDebug e upload aprovados.
- Artefato ID 15678635589, 12.777.728 bytes, SHA-256 42c93a02c80502c0fe1fe6f71080abbff79cd9e59734cd8d399305d53a17099e. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47018478049
- Próxima etapa: ampliar testes do ciclo de vida do monitor externo e estado de áudio; ainda não há testes em hardware real.


## RESPONSIVIDADE DESKTOP EXTERNO — CI #81 (03/12/2026)

- CI #81 passou no commit 760164254751624fb88f18ad7fb2ba19a05308ad. Artefato ID 15678487200, 12.777.886 bytes, SHA-256 c78b1147e14ff097dc1c478f4f05f89981bde54952c334ef7defa71d53aa29d5. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47019065295
- Desktop Presentation agora adapta padding, tipografia, largura do menu e painel quando maxWidth <900dp ou maxHeight <540dp; removeu navegação duplicada no rodapé para liberar espaço.
- PageUp/PageDown avançam blocos; Ctrl+Setas também. Setas simples ficam disponíveis para navegação de foco/controles, evitando bloquear mouse/teclado.
- O CI confirma compilação e APK, mas não prova layout visual em cada proporção/densidade. Matriz 4:3/16:9, 720p/1080p ainda precisa ser executada em hardware real.


## BIBLIOTECA ANDROID VINCULADA AO ÁUDIO — CI #85 (03/12/2026)

- SavedSong agora persiste audioUris junto com título, artista, URL e letra. Formato antigo continua compatível: audioUris ausente é interpretado como fila vazia.
- Ao salvar música, a fila SAF selecionada é associada à música. Ao carregar, o app restaura a fila e prepara o MediaSession; se a música não tiver áudio vinculado, pausa e limpa fila anterior para evitar tocar áudio da música errada.
- CI #85 passou no commit d0d8877854b83455e32738fdfa67d41cd386235e. Testes JUnit, assembleDebug e upload passaram.
- Artefato ID 15677649969, 12.780.298 bytes, SHA-256 3011d712427161d5e4fb2073674c79926c9800debb88d9dc33c35238b2ba7541. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47019786826
- Pendência: testar associação/retorno em aparelho físico e garantir que as permissões SAF continuam válidas após reinício e mudança de provedor de arquivos.


## VALIDAÇÃO — CI #87 (03/12/2026)

- CI #87 terminou com sucesso após repetir o job que havia falhado temporariamente por HTTP 429 no Maven Central. Não houve erro de código na primeira tentativa; retry passou.
- Commit: 137a619ec1558a0c213900a0e75438c8ca38febc. Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47020334921
- APK artifact ID 15678519720, tamanho 12.780.471 bytes, SHA-256 4506ee952876eeedff04e44cabc616397dd27133545fcba5e1eba845d6500b9b.
- Inclui persistência de fila de áudio por SavedSong, limpeza de fila ao carregar música sem áudio, UI mostrando contagem de faixas vinculadas e workflow com JUnit AudioQueueStore.
- Próxima etapa: testes unitários de breakpoints do desktop e exibição da faixa atual no painel do telefone; hardware ainda não testado.


## CONTINUIDADE — desktop externo por área e sincronização de Bíblia (03/12/2026)

### Trabalho implementado nesta etapa
- O desktop externo agora apresenta conteúdo contextual por área, em vez de repetir apenas o texto da letra: Letras mostra o bloco ativo; Bíblia mostra referência, versão e versículos; Ao Vivo apresenta o estado do controle; Próxima mostra a pesquisa/link em edição.
- O snapshot compartilhado ganhou campos para referência/versão/texto bíblico, pesquisa da próxima música e estado remoto.
- Removida a atualização concorrente redundante do snapshot externo que podia substituir campos de áudio por valores padrão; a atualização única e completa agora mantém estado do player e conteúdo da área juntos.
- O cartão de conexão externo foi renomeado para não afirmar falsamente que todo display usa USB/HDMI.
- Adicionado teste JUnit para estabilidade de codificação/normalização da fila de áudio.

### Commits
- 80fe2d6b3ab7610516791e54b1d6aee6f216f97d — conteúdo contextual no desktop externo.
- b265f8bdd8c74b36c4fd5cdf6511cc0ec785ea14 — sincronização dos dados Bíblia/Próxima/estado remoto e unificação do snapshot.
- 3a6424597e16a7dac3126bd42092b7a4c7700f7e — teste de regressão da fila.

### CI
- Execução #93 (run 47021567591) foi cancelada por push subsequente; não é falha de compilação.
- Execução #94 (run 47021607817) acionada para a sequência de código/testes e estava em andamento na última consulta. Não distribuir APK até confirmar Kotlin, testes, assemble e upload.

### Pendências de produto
- Ainda falta teste físico de Presentation/DisplayLink e áudio em aparelho real.
- A área Próxima e Ao Vivo no desktop externo ainda não é uma paridade completa dos controles Windows; o player Android local e a fila já existem, mas sincronização automática de letras e outras funções precisam ser migradas para serviços locais.
- Revalidar estado/URI quando provedor de arquivos revoga permissões e melhorar mensagens de erro do player.
- Continuar sem tocar em main ou nos arquivos Windows.


### Atualização posterior — perfil de monitor e CI #100 (03/12/2026)
- A `Presentation` agora cria seu `ComposeView` com o contexto da própria tela externa, para respeitar densidade/recursos do display conectado em vez de herdar o contexto padrão do celular (commit `fbaa7dc97e34f3adbbacb8b1742ed561580c4a6b`).
- O diagnóstico em Ajuda passou a mostrar pixels, tamanho lógico em dp e densidade dpi por display, além de resolução física e refresh (commit `59d6bbe423d66adeec710ae04bf807414581bce0`).
- Testes de `DesktopLayoutProfile` cobrem 4:3, 16:9 720p/1080p, baixa área lógica/densidade e orientação retrato (commit `b09a3a7855cc7213967708728ace4f153426b31a`).
- Execuções #94, #97, #98 e #99 foram canceladas por pushes subsequentes/concurrency; não são falhas de compilação confirmadas. CI #100, run `47021989090`, está em andamento para o HEAD de código `b09a3a7`. Aguardar conclusão integral antes de declarar APK.
