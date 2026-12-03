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

## RETOMADA PRIORITÁRIA — build #101 (03/12/2026)

- Branch: `feature/android-foundation`; preservar Windows e `main`, sem merge.
- HEAD validado: `b3ea4fa31cc5e6a0c662bc17bd4edb6ce21c9621` (registro de continuidade criado após build #101; build #101 em si compilou o pai `f42fff3767c55e22430cc2f269b78c2b763852a7`).
- Android APK build #101, run ID `47022361130`: sucesso em compilação Kotlin/recursos/testes unitários, assembleDebug e upload. Commit #101: `f42fff3767c55e22430cc2f269b78c2b763852a7`.
- Arquivo mestre detalhado desta retomada: [docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md](docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md).
- A branch já contém desktop Presentation, player Media3/MediaSession, importação SAF/fila local, biblioteca, controle remoto Windows, Bíblia Midvash/cache e receptor web local. Esses módulos ainda requerem auditoria funcional e teste físico; CI verde não equivale a validação de hardware.
- Próxima prioridade: endurecer desktop externo (ciclo de vida/hot-plug/foco/teclado/mouse/estado compartilhado), diagnóstico técnico de USB/display e ampliar testes unitários; depois completar os módulos Android com critérios funcionais.
- A cada build, criar novo registro `docs/ANDROID_CONTINUITY_YYYY-MM-DD_BUILD-N.md` e atualizar este arquivo, `MEMORIA_CONTINUA.md` e `docs/ANDROID_IMPLEMENTATION_LOG.md`.


## ATUALIZAÇÃO — diagnóstico e evidência de compatibilidade Android (03/12/2026)

- Arquivo de continuidade detalhado: [docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md](docs/ANDROID_CONTINUITY_2026-12-03_BUILD-101.md), com módulos já existentes, decisões e pendências, atualizado com a etapa de diagnóstico.
- Criado `AndroidDisplayDiagnostics.kt`: diagnóstico JSON reutilizável de aparelho, Android, USB host/periféricos e displays com resolução, dp, densidade, refresh e categoria Presentation.
- A tela Ajuda foi integrada ao relatório estruturado com botões atualizar/copiar; mantém ressalva de que USB Host não comprova vídeo.
- Criado `DisplayCompatibilityClaims.kt` + teste unitário para impedir alegações indevidas de compatibilidade: DP Alt Mode exige confirmação específica, DisplayLink exige host + adaptador verificado + display detectado, legado exige confirmação do modelo exato.
- Build #101 (run `47022361130`) é o último APK comprovadamente aprovado até aqui. A execução posterior #105 (run `47023475393`, commit `0be6cb6`) ainda estava em andamento na última consulta; houve execução #102–#104 canceladas pela chegada de novos commits, sem falha reportada.
- Commit mais recente de integração UI observado: `29311e6600fc53ebb1a7d5b3d2c8141c9766a3b8`; o CI correspondente ainda precisa ser consultado. Não distribuir #101 como se tivesse o diagnóstico novo.
- Nenhum arquivo Windows foi intencionalmente alterado; não houve merge para `main`.


## Correção de compilação — AndroidDisplayDiagnostics (03/12/2026)

- Diagnóstico real obtido nos logs do Actions #107, job `143971530008`: falha em `AndroidDisplayDiagnostics.kt` linhas 82, 95 e 96. A API `Display.realSize` não estava disponível como propriedade Kotlin; isso gerou também falhas de inferência e referências `x/y` não resolvidas.
- Corrigido no commit `8d12c9c6876132a1a111686939af4183989f9bdc`: removido o uso incorreto de `display.realSize`; resolução usa `Display.mode.physicalWidth/physicalHeight` quando disponível e fallback de `DisplayMetrics.widthPixels/heightPixels`.
- A correção é localizada; não altera Windows nem a lógica da Presentation. A compilação do HEAD corrigido ainda precisa concluir no Actions antes de considerar resolvido.
- A política de concorrência do workflow foi alterada para `cancel-in-progress: false`, para enfileirar validações em vez de interromper builds ativos.



## RETOMADA — Android desktop físico próprio (03/12/2026, após build #108)

- Prioridade confirmada pelo usuário: desktop físico Lyravoxen independente, tipo DeX; DP Alt Mode é rota principal quando o modelo suporta. DisplayLink Presenter/espelhamento e rede/TV Box são contingências, não substitutos do desktop independente.
- Build #108 (run `47025030684`, commit `8d12c9c`) concluída com sucesso: Kotlin/recursos + JUnit, assembleDebug e upload. APK debug artifact `15679949063`, 12.784.875 bytes, SHA-256 `4118bb082d51baada9a089e9b10894b2f5745831c51514ae5275e8c0b8b5d30b`; expira 17/12/2026.
- Corrigido erro de compilação do diagnóstico (`Display.realSize`); o relatório usa Display.Mode e DisplayMetrics.
- Correção posterior `355cdb7`: trata `Presentation.onStop()`, limpa referência antiga e tenta recuperar o desktop sem reabrir após fechamento manual. Build #109 precisa ser confirmada.
- Commit `e9c12ec`: seleciona primeiro display elegível na ordem preferida pelo Android, em vez de maior resolução. Políticas extraídas/testes em commits `01edb39`, `991cfc0`, `1c0fb81`; consultar Actions para resultado final.
- Concorrência foi ajustada no commit `809bc74` para usar grupo único por run_id; a configuração anterior ainda permitia que uma execução pendente fosse substituída por outra no mesmo grupo.
- Pesquisa técnica: `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`; registro desta etapa: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-108.md`.
- Próxima ação: consultar #109 e builds mais recentes; depois auditar foco/teclado/mouse e ampliar testes de hot-plug. Não marcar compatibilidade física sem aparelho/monitor reais. Windows e `main` permanecem intocados.



## RETOMADA — após build Android #109 (03/12/2026)

- Build #109 aprovada: run `47025432589`, commit `355cdb79087ea34c33a8b4c342fd3acd67e6b324`; Kotlin/recursos + JUnit, assembleDebug e upload passaram. Artifact `15680343771`, 12.785.630 bytes, SHA-256 `ce61154d7d33e07177cd05b20ab34af3fdda5eb55af0e5f7afb75544ad1da0aa`; expira 17/12/2026. [Baixar artefato](https://github.com/jabesguitar/Lyravoxen/actions/runs/47025432589/artifacts/15680343771).
- Build #109 valida `Presentation.onStop()`: limpeza da referência antiga e tentativa de recuperação quando Android encerra a janela, respeitando fechamento manual.
- Alterações posteriores em validação: #113 políticas JUnit; #114 concorrência por run_id; #115 foco de teclado; #116 contexto correto da Presentation e exclusão do display que hospeda a Activity; #117 diagnóstico USB potencial DisplayLink + testes.
- Detalhes e SHA de cada alteração: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-109.md`. Pesquisa tecnológica e fontes: `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.
- Próxima ação: consultar Actions #113–#117 e validar o HEAD. Ainda não há teste físico de HDMI/DP/DisplayLink, nem homologação por modelo. Windows e `main` continuam fora do escopo.



## Descoberta tecnológica crítica — DisplayLink Direct 2.1.0 (03/12/2026)

- Correção de pesquisa: a release Synaptics DisplayLink Direct 2.1.0 (16/11/2026) agora suporta Android sem root via `UsbManager`/JNI/libusb; envia buffers diretamente ao adaptador, sem compositor do host. É candidato real a desktop Lyravoxen independente em aparelhos sem DP Alt Mode.
- Requisitos: adaptador DisplayLink genuíno, USB Host/OTG, ARM64 `arm64-v8a`, Android API 21+ no SDK; libusb >=1.0.27; USB 3.2 Gen 1 recomendado para maior resolução/múltiplos displays. O sample Android usa API35.
- O SDK é proprietário/fechado. Licença permite redistribuição object-code sob condições para uso com chips Synaptics e limita finalidade; não embutir no APK até confirmar por escrito licença, distribuição em app de produção e eventual custo.
- Próxima investigação: protótipo isolado (imagem estática → UI dinâmica → entrada mouse/teclado), sem alterar rota DP Alt Mode/Presentation. Ver `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md` e `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`.



## RETOMADA — build Android #118 aprovada (03/12/2026)

- Build #118 aprovada: run `47025980823`, commit `ef4a1b39c14909f41f5c10873fd01bf8aa01c249`; Kotlin/recursos + JUnit, assembleDebug e upload passaram.
- APK artifact `15681382171`, 12.788.741 bytes, SHA-256 `879db1ae8b71849d26e7e02dc9fdac81e95ac94fd06a7ee55787f93c4a315731`, expira 17/12/2026. [Download APK](https://github.com/jabesguitar/Lyravoxen/actions/runs/47025980823/artifacts/15681382171).
- #113, #114, #115 também passaram. #116/#117 falharam pelo uso de Presentation como Context; corrigido por `getContext()` e validado em #118.
- Código validado: política de seleção/recovery com testes, foco ComposeView externo, evitar selecionar display que já hospeda Activity, diagnóstico USB potencial DisplayLink e proteção de densidade zero.
- Registro individual: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-118.md`; resumo #113–#118: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-113-118.md`.
- Descoberta nova: DisplayLink Direct 2.1.0 suporta USB Android sem root e envio direto de frames, potencial rota de desktop independente em aparelhos ARM64/USB Host sem DP Alt Mode. SDK proprietário; licença e custo/redistribuição precisam de confirmação antes de integrar. Ver `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.
- Próxima ação: decidir a licença do DisplayLink Direct; em paralelo, seguir auditoria do desktop Presentation e testes automatizados. Ainda não há homologação física. Windows e `main` permanecem intocados.



## Build #119 aprovada — 03/12/2026

- Run `47026550123`, commit `6bd765eca3a4719b01fb62352eabc332d8e3d4f3`: Kotlin/recursos + JUnit, assembleDebug e upload passaram. Artifact `15681684005`, 12.788.865 bytes, SHA-256 `f8fab44e8583c89f3e4da331889c41d2ff297fd7ebe03fabedd78cf94ac5bbd7`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47026550123/artifacts/15681684005).
- Controller usa contexto consistente da Presentation e consulta DisplayManager para validar display atual em vez de confiar em objeto antigo. Registro `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-119.md`.



## Build #120 aprovada — desktop externo com interface completa (03/12/2026)

- Run `47026840870`, commit `5903ebfd8ff0faafd769ac2f8f42fe51bee2a170`: Kotlin/recursos + JUnit, assembleDebug e upload passaram.
- APK artifact `15681562626`, 12.806.025 bytes, SHA-256 `08df808ef21877d96da346e8eeec779233da7686b832b106517ffb499faded50`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47026840870/artifacts/15681562626).
- Presentation externa agora renderiza a interface completa e interativa do Lyravoxen usando o mesmo estado Compose do telefone: Ao vivo, Letras, Próxima, Bíblia, Ajuda, biblioteca, áudio e controle remoto. F1–F5 e navegação de blocos preservadas. Branding usa Android Desktop, sem depender de DeX.
- #121 acrescenta owners de lifecycle/saved-state ao ComposeView; aguarda CI. #122 adiciona testes de atalhos de teclado; aguarda CI.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-120.md`. Sem teste físico ainda.



## Documentação de validação física e rota Direct

- Criado `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md` com 20 testes de DP Alt Mode/Presentation e 8 testes futuros de DisplayLink Direct, todos marcados pendentes/bloqueados corretamente até hardware/licença.
- DisplayLink Direct 2.1.0 tem integração Android sem root, mas o sample Android oficial requer API36+ e ARM64; núcleo SDK API21+ conforme docs. A Synaptics posiciona a solução para handset como enterprise e direciona a Sales. Licença/produção/custo não confirmados; não integrar binários ainda. Ver `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md`.
- Existe alternativa comunitária libdlo/udlfb para chips DisplayLink DL-1x0/DL-1x5 antigos, mas é legado e GPL/LGPL; apenas pesquisa experimental, não rota principal.



## Builds #124 e #125 aprovadas; #126–#128 em andamento (03/12/2026)

- #124 run `47027678038`, commit `253d1893a3b5ef812179b0173266c4ec356492e3`: success, artifact `15682715860`, 12.808.622 bytes, SHA-256 `8d19a949348ab239871d4d8bd2a2501067d6cf6063d3a2be50b2ca87a1b02ce9`. Lifecycle host Activity e recovery testada.
- #125 run `47027795874`, commit `2ef36ad2577dda8dca1bb043c3c88087dda8a4d6`: success, artifact `15682765822`, 12.808.791 bytes, SHA-256 `015fce18c6ed9923c2da3bf82fc00993434c7c04ad864f3a8d8176745d28ea4f`. Ajuda documenta atalhos do desktop.
- #121–#123 falharam durante a introdução de owners Compose; #124 corrigiu e passou. #126 implementa owner próprio na Presentation (em andamento). #127 ajusta layout compacto/4:3/ultrawide, #128 corrige fechamento de bloco no mesmo código.
- Registros: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-124.md`, `BUILD-125.md`, `BUILD-121-126.md`.
- Plano de hardware: `docs/ANDROID_DESKTOP_HARDWARE_TEST_PLAN.md`.



## Compatibilidade Xiaomi por SKU — atualização de pesquisa

- Matriz agora registra Xiaomi 15 com saída de vídeo cabeada documentada pela Xiaomi; Xiaomi 15T, POCO F7/F8 Pro/X7, Redmi Note 15/15 Pro+ e Redmi 15C aparecem em FAQs oficiais como sem DP Alt Mode/vídeo cabeado. Xiaomi Pad Mini tem DP1.4 apenas na porta USB-C longa.
- Isso confirma que não se pode inferir vídeo pela marca nem pela presença de USB-C; consultar `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md` antes de classificar um aparelho.



## Matriz oficial Samsung/Motorola/Xiaomi atualizada

- Motorola publicou matriz Smart Connect Wired Display por modelo: Edge+ 2020/2022/2023, Edge 20 Pro, Edge 30 Fusion/Pro/Ultra, Edge 40 Pro, Edge 50 Pro/Ultra, Edge 2024, Razr 2022/Razr Fold, moto g100/g200, Signature e ThinkPhone são candidatos wired; muitos Edge 60/70, Razr 50/60 e Moto G recentes são wireless-only.
- Samsung oficial confirma DeX cabeado em S8–S26, Note8–Note20, Fold/Z Fold2–Z Fold8, Z TriFold, Z Flip7/8 e tablets compatíveis, com exceções S26 FE, Z Flip7 FE e Flip antigos.
- Xiaomi 15 wired video documentado; 15T, POCO F7/F8 Pro/X7, Redmi Note 15/15 Pro+ e Redmi 15C sem DP Alt Mode nas FAQs consultadas.
- Detalhes e links oficiais em `docs/ANDROID_DEVICE_COMPATIBILITY_MATRIX.md`. Cada modelo ainda precisa de teste físico no Lyravoxen.



- Google Pixel: suporte oficial confirma vídeo cabeado por DP/HDMI–USB-C em Pixel 8 e posteriores; Pixel 8/8 Pro/8a explicitados no Feature Drop. Isso confirma transporte de vídeo, mas não garante desktop multiwindow. Matriz atualizada com a distinção.



## Builds #130 e #131 aprovadas; CI ajustado (#132)

- #130 run `47028342107`, commit `cd162b9b1c472359c59eb371eb4f9ec393483042`: success, artifact `15682428915`, 12.815.976 bytes, SHA-256 `eaa8f98ba2777da5accad0e0bc68d1e989daf2b5a276925130a74f6f3d0c9f68`. Testes de layout ultrawide.
- #131 run `47028383113`, commit `42f672ea0ff06b93fe0acec5387cbc3b6d25daca`: success, artifact `15682346917`, 12.816.320 bytes, SHA-256 `b3b0aaebf2e0d31d3a5ab1014c9b33b028ad54204481d8b80334bc9c801eaeac`. Diagnóstico distingue DisplayLink Presenter e Direct SDK.
- #129 falhou por HTTP 429 Maven Central; não era erro de código. #132 limita Gradle a 2 workers e desativa paralelismo para reduzir rate limit; run `47028835434` em andamento.
- #126–128 tiveram falhas de import/escopo corrigidas em commits seguintes; #129–131 registrados em `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-129.md`, `BUILD-130.md`, `BUILD-131.md`.



## Build #132 aprovada — mitigação Maven Central (03/12/2026)

- Run `47028835434`, commit `8e07b3e1235fd25ea4ab712a9c03ad0ec58bf030`: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact `15682117667`, 12.816.316 bytes, SHA-256 `4bcf387dc4725aad8810a0e6ca15bfc127ceb90b0bb9569184ce57c0855174ba`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47028835434/artifacts/15682117667).
- Gradle agora limita workers a 2 e desativa paralelismo de projeto para reduzir risco de HTTP 429; build passou. #133 valida a Ajuda atualizada e está em andamento.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-132.md`.



- Índice cronológico das builds #119–#134 criado em `docs/ANDROID_BUILD_INDEX.md`. Último APK aprovado: #132; #133/#134 ainda em andamento.



## Build #133 aprovada — Ajuda técnica atualizada

- Run `47029076285`, commit `67cce33fc3fa07285f1e5656bad5f171bec1b267`: success; artifact `15683087648`, 12.816.390 bytes, SHA-256 `d9075767dd5c76b62e68bc24ab91bfedfd1454df811f14ac5a5f222d325ec085`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47029076285/artifacts/15683087648).
- Ajuda agora descreve corretamente workspace completo, compartilhamento de estado, Presenter espelhamento, Direct SDK ainda não integrado/licença pendente e testes físicos pendentes.
- #134, #135, #136 em andamento/fila. Índice: `docs/ANDROID_BUILD_INDEX.md`; registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-133.md`.



## Build #134 aprovada — breakpoint responsivo unificado

- Run `47029309386`, commit `e6e6af0174ea8251def5e44c894d1be040527d77`: success; artifact `15682762299`, 12.816.484 bytes, SHA-256 `7c387c9e0115a0a88ef358e46841e4c919273713755d9eae83fa9ba75bfc0b75`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47029309386/artifacts/15682762299).
- Telefone e monitor agora usam a mesma política `DesktopLayoutProfile.isCompact(widthDp,heightDp)`; layout considera largura e altura lógica/densidade, não apenas largura.
- #135 guarda eventos de lifecycle duplicados; #136 declara USB Host opcional; #137 esclarece licença Direct. Runs `47029475485`, `47029512447`, `47029803412` em andamento.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-134.md`; índice atualizado.



## Build #135 aprovada — lifecycle protegido

- Run `47029475485`, commit `fc9e735f542e4d370b5b23ed9d50e7fd9d5e7c48`: success; artifact `15683755445`, 12.816.566 bytes, SHA-256 `ba86b9d94fb464582cc075bc316c6d962e8bf37d5ce09a921ec5a18d93f9ebf2`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47029475485/artifacts/15683755445).
- Lifecycle da Presentation evita transições duplicadas e save após DESTROYED. #136 USB Host opcional e #137 licença Direct em validação.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-135.md`.



## Build #136 aprovada — USB Host opcional

- Run `47029512447`, commit `85c72d2d0483e1496a6773218de157a4561b7b68`: success; artifact `15682717650`, 12.816.653 bytes, SHA-256 `ca7c3fd60c2e4177b9c98fba9b24f08a5251e2f79404d0e0ddb2b247342ff0f3`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47029512447/artifacts/15682717650).
- Manifest marca USB Host como opcional para permitir adaptadores futuros sem filtrar aparelhos sem USB Host; DP Alt Mode continua disponível nos modelos compatíveis.
- #137 esclarece a licença Direct e está em andamento.
- Registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-136.md`.



## Gate de licença DisplayLink Direct — decisão pendente

- A documentação técnica Direct 2.1.0 confirma modo Android não-rooted com UsbManager/FD/JNI; SDK base API21/ARM64; sample Android Video Wall API36+.
- A licença pública é proprietária e a seção 2(b) limita uso a configuração/teste de produtos com ICs Synaptics; seção 2(c) restringe redistribuição em código objeto. O direito de usar o SDK como runtime de vídeo no Lyravoxen e distribuir no APK de produção não está claro, nem há preço público confirmado.
- Não integrar binários nem declarar Direct pronto até obter confirmação escrita da Synaptics sobre uso runtime, redistribuição e custo. Ver `docs/DISPLAYLINK_DIRECT_LICENSE_REVIEW.md` e `docs/ANDROID_DISPLAY_TECHNOLOGY_RESEARCH.md`.
- Requer autorização do usuário para solicitar esclarecimento à Synaptics; sem essa resposta, seguir com DP Alt Mode nativo e manter Direct apenas como rota potencial.



## Build #137 aprovada — licença Direct esclarecida

- Run `47029803412`, commit `2cf38d7815da7c43daa6fcf8afca12f0c3aa8a0c`: success; artifact `15682388399`, 12.816.770 bytes, SHA-256 `2b403bab10e8347b08d995f84a619bf4dffd6a8abfab84863eaab8efa7b11a31`, expira 17/12/2026. [Download](https://github.com/jabesguitar/Lyravoxen/actions/runs/47029803412/artifacts/15682388399).
- Diagnóstico/Ajuda agora deixam claro: Direct 2.1.0 tem modo técnico não-root, mas EULA limita uso a configuração/teste e o direito de runtime/redistribuição em produção não está confirmado. Nenhum binário foi integrado.
- Índice atualizado: `docs/ANDROID_BUILD_INDEX.md`; registro: `docs/ANDROID_CONTINUITY_2026-12-03_BUILD-137.md`.
- Decisão pendente do usuário: autorizar solicitação formal sem compromisso à Synaptics para confirmar runtime, redistribuição e custos. Enquanto isso, manter DP Alt Mode como caminho principal.



## Build #138 em andamento — relatórios JUnit como artefato

- Run `47030423301`, commit `8f1310485ab1fad5eb71ab1a0c067d6244daed33`: adiciona upload de `testDebugUnitTest` HTML/XML em artefato separado, mesmo quando a etapa anterior falha (`if: always()`).
- Build em andamento; último APK aprovado permanece #137 até a #138 concluir.
