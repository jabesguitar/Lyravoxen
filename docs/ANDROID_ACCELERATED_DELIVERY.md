

## 04/12/2026 — Próximo lote C2 depois da CI #336

- CI #336 SUCCESS (125/125), lote E aprovado.
- Próxima implementação: fluxo process-scoped de trim events, LRU icon cache, carregamento lazy dos ícones do app drawer e perfil LITE/BALANCED/PREMIUM aplicado à concorrência/cache.
- Evitar QUERY_ALL_PACKAGES; manter Intent MAIN/LAUNCHER e lista completa de apps. Não carregar todos os Drawables de uma vez.
- Testar LITE/BALANCED/PREMIUM, pressão, UI_HIDDEN, memória recuperada, scroll da grade, lançamento de app, ciclo de vida e display secundário. Um commit e CI completa por lote.



## 04/12/2026 — CI #335 concluída; lote E priorizado

- CI #335 SUCCESS (123/123) e APK validado. Memory Guardian inicial está aprovado.
- Próximo lote vertical: corrigir risco de snapshot completo com patches workspace/audio atômicos, testes de preservação cruzada e integração no controller, MainActivity e ExternalDesktopActivity.
- Depois: conectar trim events à LRU cache de ícones, carregamento sob demanda no app drawer e orçamento LITE/BALANCED/PREMIUM. Não reduzir fontes, canvas, áudio, letras, ACKs ou controles.
- Manter um commit Android por lote e CI completa antes do seguinte.



## 04/12/2026 — CI #334 fechada; lote #335 enviado

- CI #334 SUCCESS: 116/116 testes; APK gerado e artifacts inspecionados. Detalhes e hashes em `docs/ANDROID_BUILD_INDEX.md`.
- Auditoria do lote B confirmou `ExternalDisplayLaunchPolicy` integrada no controller, preflight API29+, fallback Presentation, DesktopLayoutProfile e MediaController único. Não duplicar políticas já existentes.
- Lote C iniciou Memory Guardian via ComponentCallbacks2 process-scoped no commit `5869a1c`; CI #335 está em andamento. Próxima camada após o gate: instrumentação do callback, recuperação e consumo do budget no app drawer/Compose/caches.
- Manter a regra: um commit Android por lote; aguardar CI antes de novo push por cancel-in-progress.

# Estratégia de entrega acelerada — Lyravoxen Android

**Vigência:** 03/12/2026 (horário local do usuário)
**Branch:** feature/android-foundation
**Objetivo:** reduzir o tempo até uma versão candidata entregável sem trocar velocidade por regressões, perda de dados, falhas de áudio ou incompatibilidade.

## Diretriz permanente solicitada pelo usuário

O projeto está atrasado em relação ao prazo. Priorizar execução acelerada e contínua até o limite prático de cada conversa. Não encerrar após uma resposta de planejamento quando houver trabalho técnico seguro e executável. Ao chegar perto do limite de contexto, atualizar os registros e entregar um comando exato de retomada.

## Regras de aceleração com qualidade
1. Trabalhar pelo caminho crítico: fechar o primeiro bloqueador P0 antes de ampliar paridade não essencial.
2. Reutilizar tecnologia madura: pesquisar primeiro AndroidX/AOSP e projetos open source ativos, com licença verificável; evitar reimplementar infraestrutura existente.
3. Reduzir ciclos de CI: agrupar alterações coesas e pequenas; executar testes unitários rápidos quando disponíveis; disparar CI completo após cada fatia integrável. Nunca acumular muitas mudanças sem validação.
4. Não duplicar subsistemas: uma única MediaSession/ExoPlayer; Activity externa observa/controla a sessão existente via MediaController.
5. Separar código de validação: implementação, testes unitários, instrumentados, CI verde, emulador e homologação física são estados diferentes.
6. Não esconder falhas: preservar cobertura; corrigir a causa real; não desabilitar testes nem relaxar asserts para obter build verde.
7. Evitar dependências novas sem necessidade: preferir bibliotecas já presentes; adicionar dependência somente quando reduzir risco/tempo de forma demonstrável.
8. Compatibilidade: manter minSdk 23 enquanto viável; usar APIs novas por guards e fallback; medir RAM/CPU/bateria.
9. Escopo: Android apenas. Não alterar main, Windows/PC, workflows Windows ou fazer merge.
10. Registrar continuamente: cada lote inclui SHA, arquivos, testes, resultado, risco, decisão e próxima ação.

## Pesquisa open source e decisões

### Multi-display
- AOSP CTS MultiDisplayActivityLaunchTests demonstra testes de Activity em display secundário: https://android.googlesource.com/platform/cts/+/cf266c05d499bbc17cb0a6fdafa0f85f54f6c41d/tests/framework/base/windowmanager/src/android/server/wm/MultiDisplayActivityLaunchTests.java
- API oficial ActivityOptions.setLaunchDisplayId existe desde API 26; regras de segurança e preflight isActivityStartAllowedOnDisplay API29+: https://developer.android.com/reference/android/app/ActivityOptions e https://source.android.com/docs/core/display/multi_display/activity-launch
- Não copiar chamadas ocultas, permissões de sistema ou hacks de launcher.
- android-desk depende de scrcpy, shell e virtual display; não é dependência incorporável a um APK comum: https://github.com/jitunayak/android-desk
- MagicDesk é referência de desktop Android, mas possui requisitos privilegiados/versões recentes em partes do produto; não é base compatível com minSdk 23: https://github.com/mekhontsev/magicdesk
- Decisão: Activity própria API26+ em display público elegível; Presentation fallback API23–25 e em recusas OEM. HDMI/DP Alt Mode depende de hardware/firmware.

### Desempenho
- Android Performance Samples (Apache-2.0) contém exemplos oficiais de JankStats, Macrobenchmark, Microbenchmark, Baseline Profiles e tracing: https://github.com/android/performance-samples
- Macrobenchmark mede startup e jornadas UI/Compose e pode rodar em CI: https://developer.android.com/topic/performance/benchmarking/macrobenchmark-overview
- Manter JankStats já existente; adicionar Perfetto/Macrobenchmark para riscos mensuráveis, sem profiling pesado contínuo em produção.

### Áudio
- Manter Media3 MediaSessionService como único dono do player/sessão; Activity externa conecta-se à sessão existente. Documentação: https://developer.android.com/reference/androidx/media3/session/MediaSessionService
- Referências: https://github.com/RcuDev/SimpleMediaPlayer e https://github.com/androidx/media. Usar padrões e revisar licença/versão antes de copiar.
- Não introduzir segundo ExoPlayer, MediaSession ou serviço para a Activity externa.

## Ordem acelerada
1. Fechar runs #284 e #285; inspecionar jobs, logs, XMLs e APK. Corrigir causa exata se falhar.
2. Integrar ExternalDisplayLaunchPolicy ao controller com testes de seleção e fallback.
3. Criar sessão process-scoped mínima com StateFlow e eventos tipados; não transportar lambda Compose que captura MainActivity para a Activity externa.
4. Implementar ExternalDesktopActivity API26+, Manifest não exportado, launch explícito com ActivityOptions e guards; manter Presentation fallback.
5. Instrumentar Activity em display público simulado/suportado; validar MainActivity ON_STOP, hot-plug, configuração e idempotência.
6. Reutilizar MediaSession existente via MediaController; validar playback longo e troca de display.
7. Executar regressão, build APK, revisar artefatos e atualizar percentual somente conforme critérios do roadmap.
8. Depois do P0, selecionar o menor conjunto P1 necessário para a primeira versão candidata; listar pendências pós-candidata explicitamente.

## Critério de saída da primeira versão candidata
- P0 crítico sem bloqueadores conhecidos; CI verde no SHA final.
- APK instalável e versionado; relatório de testes e hash disponíveis.
- Fluxos P1 críticos de música/letra/player/Pedidos/offline testados no app.
- Limitações de hardware descritas; nenhum teste físico alegado sem execução.
- Checklist de instalação/upgrade e regressões preenchido.

## Licenças
As fontes são referências, não autorização automática para copiar código. Conferir licença por repositório/arquivo, compatibilidade e avisos. Preferir APIs oficiais e dependências existentes. Não adicionar API paga sem autorização.

## 03/12/2026 — Evidência D8/R8 durante builds #284/#285

- Logs completos dos jobs #284 e #285 foram consultados. Ambos ainda estavam em andamento; a etapa de compilação/dexing emitia avisos D8: parsing/rewriting de Kotlin metadata falhou internamente (R8 9.1.31, classe Kotlin 2.5.0), sem linha de falha fatal/BUILD FAILED no trecho disponível.
- Configuração observada: AGP 9.1.1 e Kotlin Compose plugin 2.5.0; androidTest também declara kotlin-stdlib 2.5.0. A documentação oficial atual de compatibilidade lista suporte explícito até Kotlin 2.4/R8 9.1.29; Kotlin 2.5.0 é novo e a tabela ainda não o lista. Isso exige investigação, mas não prova incompatibilidade fatal.
- Não alterar versões durante runs em andamento. Depois dos resultados, testar uma matriz controlada com KGP/Compose e stdlib alinhados a versão oficialmente suportada pelo R8 incluído, sem degradar dependências nem reduzir cobertura. Referências: https://developer.android.com/build/kotlin-support e https://kotlinlang.org/docs/gradle-configure-project.html.
- D8/R8 warning é risco de toolchain a investigar, não falha confirmada. Registrar a conclusão dos runs #284/#285 separadamente.

## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

- Builds #284 e #285 concluídas SUCCESS. Relatórios baixados e inspecionados: #284 = 83 testes (59 unitários + 24 instrumentados), zero falhas/erros/ignorados; #285 = 88 testes (64 unitários + 24 instrumentados), zero falhas/erros/ignorados. #285 validou os cinco testes da ExternalDisplayLaunchPolicy.
- #300 / SHA 8665cf876aee331c275c10d46b1c4703938191e3: compilação Kotlin concluída SUCCESS; instrumentação em execução na última consulta.
- #301 / SHA bdcdbb5b4eb03c89ef0de0118751fc7be7b87225: em andamento; inclui identificação do display compatível com API 26–35.
- #302 / SHA 7b412a62ca3a43ae3ae26dfeb64186007cc838e3: em andamento; inclui ciclo de vida, fechamento manual, afinidade de task, navegação Pedidos e teste adicional.
- Runs #286–#299 incluem commits incrementais intermediários. Falhas de compilação encontradas nos SHAs parciais: Activity referenciada antes de ser adicionada e chamada estática incorreta de isActivityStartAllowedOnDisplay. Causas corrigidas em commits seguintes; não classificar como falha do HEAD atual sem consultar #302.
- Activity independente, store de sessão e MediaController para a sessão existente estão em código. Activity usa DesktopWorkspace alimentado por DesktopSnapshot; migração completa do MainPanel avançado ainda é pendência.
- Processo CI: evitar commits arquivo-a-arquivo. Agrupar arquivos relacionados com Git Tree + Commit para gerar uma única execução por fatia, reduzindo fila e tempo.

**Regra de progresso:** manter 40% global até CI verde do HEAD #302; não declarar homologação física.


## 03/12/2026 — CI por ref e teste multi-display corrigido

A instrumentação deve aceitar o resultado da política: Activity secundária quando permitida, Presentation fallback quando negada. Não testar somente uma implementação fixa. O controller agora deve cair para Presentation se a Activity não aparecer em até 5s; displays rejeitados são lembrados até desconectar/reconectar.

O workflow Android usa concorrência por ref com cancel-in-progress=true para cancelar validações obsoletas e executar o HEAD mais recente. Isso é mais eficiente durante a fase de correção; manter as refs main, feature e PR isoladas.


## Investigação de toolchain — 03/12/2026

Os logs D8/R8 9.1.31 repetiam falhas ao reescrever metadados Kotlin 2.5.0. A matriz oficial Android documenta Kotlin 2.4 com R8 mínimo 9.1.29, mas ainda não lista 2.5.0. Foi preparado alinhamento controlado do Compose compiler plugin e do stdlib de androidTest para Kotlin 2.4.0, mantendo AGP 9.1.1/Gradle 9.3.1. Validar no próximo CI; não considerar resolvido até confirmar ausência dos avisos e sucesso de unit/instrumented tests. Fonte: https://developer.android.com/build/kotlin-support e https://developer.android.com/build/releases/agp-9-1-0-release-notes.


## 03/12/2026 — CI com retry do pacote Emulator

- #303 concluiu compilação Kotlin com SUCCESS, mas o job falhou antes dos testes instrumentados porque sdkmanager não conseguiu ler o ZIP do pacote Android Emulator ("Error reading Zip content from a SeekableByteChannel"). Não é falha do código Android.
- Workflow ganhou instalação antecipada do pacote Emulator com até três tentativas, limpeza do pacote parcial e backoff crescente. A action emulator-runner encontrará o pacote já instalado.
- O workflow também mantém concurrency por ref com cancel-in-progress=true para que o run mais recente seja prioritário.
- Toolchain foi alinhada para Kotlin/Compose 2.4.0 e androidTest stdlib 2.4.0, versão coberta pela matriz oficial R8 9.1.29+. O run autoritativo deve confirmar se os avisos D8 de Kotlin metadata desaparecem.
- #307 foi iniciado com o alinhamento Kotlin 2.4.0; o próximo run acionado pelo retry será a validação mais recente. Progresso segue 40% até CI verde; sem homologação física.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

- #305 SUCCESS: 91/91 testes (67 unitários + 24 instrumentados), zero falhas/erros/ignorados; APK artifact 15801602313, SHA-256 54bbdbb735a9e7630499bf3ef1a512fc793d29720c71a6fbbfeeebfb9fe7a788; reports 15802112274.
- #308: pacote Emulator instalado com retry; Kotlin compile SUCCESS usando Compose plugin 2.4.0 e androidTest stdlib 2.4.0; instrumentação ainda em andamento. Verificar log final para confirmar D8 metadata warnings ausentes.
- Teste multi-display foi corrigido para aceitar Activity independente quando permitida e Presentation fallback quando negada. Controller cai para Presentation se Activity não for observada em 5s.
- A UI externa atual usa DesktopWorkspace com snapshot. A migração completa do MainPanel segue como pendência P1; nenhuma homologação física.
- Progresso atualizado para 41% global (P0 55%, P1 45%, P2 23%, P3 0%), após #305 91/91.


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

- #308 SUCCESS, 91/91 (67 unitários + 24 instrumentados), zero falhas/erros/ignorados.
- Kotlin/Compose 2.4.0 e androidTest stdlib 2.4.0: compile SUCCESS; zero avisos D8 de Kotlin metadata. Corrigidos 1.269 avisos observados em #305 com Kotlin 2.5.0.
- Emulator SDK retry step passou; instrumentação e geração/upload do APK passaram.
- APK artifact 15801773150 (16.688.861 bytes; SHA-256 53d0fcccbc4e0598ac3680247725aa00f895f059baacdaf8ba4c9cc6c80830fe); reports 15803267713.
- Progresso estimado 42% global (P0 57%, P1 45%, P2 23%, P3 0%).
- Próximo caminho crítico: migrar MainPanel para DesktopUiState + ações tipadas + repository Application-scoped; completar Pedidos/Offline; depois homologar hardware físico. Não declarar paridade completa.

## 04/12/2026 — Build #310 aprovada; próximo lote otimizado

- #310 SUCCESS no SHA 32c8e0c45338e24ca029ca967f940ae602349462; Kotlin compile, 24 instrumentados, APK e reports publicados.
- Artefatos: APK 15803712644 (16.690.916 bytes; SHA-256 do ZIP d218b75aad431c8506191ff1af42da03eae8436c3a14c9b0fd968c9035c5cb61); reports 15803752648 (101.945 bytes; SHA-256 04678d659c95e05df7c8bf26313c93e79fa4c19341a328fe6912e504bcd30cc1). Extrair resultados XML para total exato de unitários.
- Próximo lote não deve apenas aumentar quantidade de ações: deve unificar propriedade de estado e dispatch. O atual `ExternalDesktopActivity` modifica snapshot e envia evento; MainActivity recebe evento e atualiza seu estado local. Essa dualidade causa risco de desync quando MainActivity fica STOPPED.
- Implementar DesktopRepository Application-scoped como única autoridade para estado UI e execução de ações; primeiro portar seleção de workspace e navegação de blocos; cobrir por testes unitários e instrumentação com MainActivity parada/recriada.
- Depois portar Bíblia, Pedidos e Offline em entregas verticais, reaproveitando as classes reais existentes. Não enfraquecer tokens/ACK de pedidos, validação de arquivo/MIME/HTTPS/TTL/offline, SAF ou cache.
- Manter uma única LocalAudioService/MediaSession/ExoPlayer; as Activities só se conectam por MediaController.
- Agrupar cada vertical (código + testes + docs) com Git Tree/Commit e um CI; preferir zero dependência nova quando APIs Kotlin/Coroutines existentes bastarem. Nenhuma cópia de código externo sem revisar licença.

## 04/12/2026 — Execução acelerada #311

O primeiro lote de código após #310 foi agrupado em quatro arquivos (barramento, store, Activity externa e testes) e submetido em um único commit de código. Run #311 acionado automaticamente. A etapa de instalação do Android Emulator concluiu SUCCESS e Gradle setup está em andamento. Próximo checkpoint de aceitação é compile + unit tests + 24 instrumentados + APK. Não disparar CI adicional enquanto #311 não concluir.


## Aceleração — 04/12/2026

Acelerar significa reduzir retrabalho com commits menores, CI rastreável, diagnóstico de XML, implementação vertical e reutilização de tecnologias nativas/open source; não significa empilhar pushes que cancelam builds. #311: 69/70 unit tests; falha de evento residual no Channel. #312–314 foram canceladas por pushes sucessivos. #315 valida SHA 18044ad9...; aguardar. Pesquisa e sequência de execução em `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`.


## Controle de CI para acelerar sem desperdiçar execuções — 04/12/2026

O workflow usa `concurrency.cancel-in-progress: true` por branch. Os commits de código em sequência 350e1e4, 5bc60bb, 9aa5d37 e 18044ad cancelaram as runs #312–314 e deixaram apenas #315 para validação; a correção adicional de teste f6843a2 cancelou #315 e iniciou #316. Isso é esperado pelo contrato do workflow, mas consome tempo e torna a observação confusa.

**Novo procedimento:** agrupar alterações coerentes de código + testes em um único commit vertical; deixar documentação em commits docs-only depois do commit de código, sem editar `android/**` enquanto a CI estiver validando; só iniciar novo lote de código após concluir a run atual, salvo falha crítica que exija cancelamento. Assim a última run cobre exatamente o código final e não há múltiplos builds cancelados.


## Build #316 — ciclo validado

A correção de teste determinístico foi validada em uma única execução completa: #316 SUCCESS, 95/95 testes. Próximo ciclo deve agrupar reducer atômico, teste concorrente e Help text em um commit vertical único, aguardar CI completa, depois iniciar DesktopRepository. Não fazer push de código em série que cancele builds; docs-only depois do SHA validado.


## Lote #317

Commit único `1a0bbde1b3283f79baa43b5cfe5fa98390044396` agrupa código e testes: reducer atômico, overflow-safe, concorrência, lista vazia e correção de Help. Build #317 / run 47258413538 valida o conjunto. Não iniciar outro commit de código até fechar essa execução.


## Build #317 — ciclo completo

#317 passou 98/98 testes e gerou APK; reducer atômico, overflow-safe, concorrência e correção de Help estão validados. Próximo lote deve ser DevicePowerRepository + lease manager + testes de referência, agrupado em um único commit vertical. Não iniciar novo lote até o monitor compartilhado e suas dependências estarem implementados e testados.


## Lote #318 — monitor térmico

Um commit vertical adicionou DevicePowerRepository, leases ref-counted, integração telefone/desktop/serviço de áudio e quatro testes unitários. Run #318 é a validação; não empilhar novo código antes da conclusão.


## Build #318 — ciclo completo

#318 SUCCESS, 102/102 testes, APK gerado. Monitor process-scoped com leases/ref-count e integração tela externa/serviço de áudio validados. Próximo ciclo único: AndroidPowerMonitor.start() transacional, rollback de receiver/thermal listener e teste de retry. Depois migrar DesktopRepository.


## Aceleração para o prazo de 05/12 — lote #320

Pesquisa Desktop registrada em docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md. Lote vertical #320 cria app catalog, busca/grade no shell e launch de app no display apenas quando API/feature/security permitirem; quatro testes de policy. CI 47262193465 pendente. Próximo: validar CI, corrigir manifest queries, instrumentar launch/return e completar dock/favoritos sem dependências pesadas.


## CI #321 — andamento parcial
#320 falhou por duplicação de policy e foi corrigido. #321 (run 47262593493, SHA 944998786c89668adc3f099ef5b26072743ebf4c) passou compile Kotlin/Compose e setup KVM; testes instrumentados em display secundário seguem em andamento. APK pendente.


## 04/12/2026 — Aceleração com gates verificáveis
CI #332 fechada: 116/116 testes, APK interno 17.453.242 bytes, SHA-256 091cca0d579b98f39a769d31c80fa61e0f96b09a981b909e0df919ae7b13c176. Commit A1 22250d2160861b7eff8311643188f121da16a618 separa classificação-base de pressão transitória e atualiza os 13 testes de perfil. A1 depende da CI própria antes de avançar. Pesquisa oficial orienta usar ComponentCallbacks2.onTrimMemory em vez de polling frequente e preflight isActivityStartAllowedOnDisplay em API29+, mantendo fallback e SecurityException. Global permanece 42% até critérios objetivos.


## 04/12/2026 — Meta real de progresso por conversa e diagnóstico #357

- Nova regra: meta principal +5 p.p. reais por conversa; buscar +5–10 quando o lote permitir. +6–8 forte; +9–10 excepcional. A métrica e os critérios estão em `docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md`.
- Reduzir burocracia: execução autônoma de decisões reversíveis aprovadas; lotes verticais maiores; evitar auditorias e testes verdes repetidos. Manter validação e gates necessários.
- CI #357 falhou em `:app:mergeDebugAndroidTestAssets` porque `androidx.compose.ui:ui-test-junit4:` ficou sem versão no classpath AndroidTest. A compilação de produção passou e os 109 unitários passaram; instrumentação e etapa final de APK foram interrompidas. A causa é ausência do Compose BOM no escopo AndroidTest, não um teste instrumentado com assert falhando.
- Correção no commit `19b852f90ca2da2f1d0c67160cdb70020811147c`: acrescentar `androidTestImplementation(platform("androidx.compose:compose-bom:2026.09.00"))`. Aguardar CI deste commit.
- Depois do gate, próximo lote funcional: Start search real, resultados de seções e aplicativos acionáveis, estados de carregamento/vazio e testes instrumentados. Progresso global permanece 42% até critérios de produto aceitos.


## REVISÃO OBRIGATÓRIA DA META — 04/12/2026 — PISO DE +5 P.P.

Esta regra substitui qualquer redação anterior que trate +2, +3 ou +4 p.p. como resultado aceitável da meta da conversa.

- **Piso obrigatório de busca: +5 pontos percentuais reais por conversa.**
- **Meta operacional de execução: +7 a +10 p.p. reais**, quando os critérios pendentes, dependências e validações permitirem.
- Acima de +10: continuar aproveitando a capacidade disponível se houver critérios seguros e relevantes que possam ser concluídos.
- Não encerrar deliberadamente após uma entrega pequena enquanto houver outras tarefas coesas, seguras e executáveis no escopo aprovado.
- Planejar cada conversa como um lote amplo: selecionar de antemão critérios suficientes para representar pelo menos +5 p.p. no roadmap, priorizando caminho crítico P0/P1 e dependências que destravam vários fluxos.
- O valor é uma meta mínima de busca e planejamento, não licença para falsificar resultado. Se fatores externos inevitáveis impedirem +5, registrar o bloqueio com evidência, o que foi concluído, a estimativa real final e a ação concreta para remover o bloqueio. Nunca rotular +2–4 como meta atingida.
- A cada encerramento, consolidar as informações relevantes de todas as conversas ainda necessárias à continuidade: requisitos do usuário, ideias propostas e seu estado de aprovação, tecnologias pesquisadas/selecionadas/descartadas, arquitetura, comandos permanentes, commits, diffs, testes, CI, artifacts e hashes, falhas e soluções, percentual global e por fase, itens concluídos, pendências e próximo lote.
- Manter histórico cronológico em `MEMORIA_CONTINUA.md` e estado compacto/autoridade de retomada em `RETOMADA_ATUAL.md`; sincronizar comando canônico, roadmap, build index, feature parity e test plan conforme os dados mudarem. Não apagar checkpoints históricos; corrigir divergências com adendo datado e indicar qual registro é o atual.
- Ao final de **toda conversa de trabalho**, atualizar GitHub e fornecer um comando completo de próxima conversa, que carregue todas as regras e mande consultar os registros atuais, branch/HEAD/CI e continuar do último ponto sem reiniciar. O comando deve incluir percentual real de referência e primeira ação exata.
- Distinguir explicitamente: concluído, implementado ainda não validado, CI validada, emulador validado, teste físico pendente. Progresso só sobe com critérios funcionais aceitos e evidências; documentos, commits e correções de CI não somam progresso de produto.
- Eliminar burocracia evitável: decisões técnicas reversíveis dentro do escopo aprovado são tomadas autonomamente; perguntar apenas por dados essenciais ausentes, mudança de escopo, risco relevante, custo, ação externa/irreversível ou necessidade de hardware do usuário.
- Continuar em lotes grandes, coerentes, com código + testes relevantes + CI + documentação; não empilhar pushes que cancelem a CI; não repetir gates verdes sem mudança/risco.
- Preservar todas as restrições do projeto: somente Android APK, branch `feature/android-foundation`, minSdk 23; não tocar `main`, não fazer merge, não desenvolver Windows/PC; sem serviços pagos, root ou Shizuku; uma única LocalAudioService/MediaSession/ExoPlayer; proteger áudio, fila, letras, Bíblia, pedidos/ACKs, biblioteca offline e controles; não alegar compatibilidade física sem testar os dispositivos.


## Checkpoint de continuidade — 06/12/2026
- PR92 DeX taskbar: run 47601202753 SUCCESS, 343/343; APK SHA-256 91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56.
- PhoneBox: PR103 432/432; PR104 435/435; PR105 436/436; PR108 435/435, todos com APK auditado e sem merge automático.
- mTLS ainda bloqueado. PR101 raw AndroidKeyStore TLS1.2/1.3 falha; PR106 server-auth-only também falha; PR107 empty issuer hint não resolve. PR109/110 tinham erros de compilação do teste corrigidos em commits f223cb7b6f7da1be5a022ad81d7f1fa945685bf2 e 37b1e5d997a009e21cf954b08699ccd31cd99056; runs exatas 47610788179 e 47610792522 em andamento.
- Próximo gate: verificar esses dois runs e determinar se PKCS12 software identity funciona com Conscrypt antes de alterar o código de produção. Não remover pinning, mTLS, TLS1.2/1.3 ou fail-closed.
- Global oficial 62,25%; sem crédito percentual automático por esses PRs, pois não há peso funcional pré-registrado para os itens no ledger.
- Preservar Android-only, minSdk23, branch feature/android-foundation como fonte documental, não tocar main/Windows, não fazer merge automático, manter PRs draft e atualizar memória/roadmap/build/queue após cada gate.
