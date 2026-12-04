

## 04/12/2026 — CI #336 verde e próximo lote C2

- CI #336 SUCCESS no SHA `c0cd324`: 125/125 testes; não empilhar commits enquanto outra CI da branch estiver ativa.
- Lote E aprovado: patches atômicos workspace/audio, preservação cruzada em testes e MediaSession única.
- Próximo C2 integra trim events ao LRU icon cache e app drawer lazy com orçamento por DesktopPerformanceProfile; UI_HIDDEN limpa cache, pressão reduz carregamento visual, sem truncar apps ou afetar conteúdo essencial.
- Progresso global 42% até reconciliação objetiva; homologação física pendente.



## 04/12/2026 — CI #335 verde e próximo lote

- CI #335 / SHA `5869a1c`: 123/123 testes aprovados e APK hash verificado. Não enviar commits Android paralelos enquanto CI da branch estiver em execução.
- Memory Guardian inicial foi aprovado, mas callback instrumentado, cache eviction e budget visual aplicado ainda são critérios pendentes.
- Auditoria E identificou replace integral de DesktopSnapshot por fontes distintas. Próximo lote usa patches atômicos workspace/audio; não criar novo player/MediaSession.
- Progresso global permanece 42% até reconciliação objetiva do roadmap; sem homologação física.



## 04/12/2026 — Protocolo de lote e validação atual

- CI #334 é o gate verde do código A1 no SHA `2e9a32db62d3c0885f487e34c806da89a44a9a05`: 116/116 testes e APK com hash registrado no Build Index.
- Lote Memory Guardian #335 está em execução no SHA `5869a1c2cbead9242a7e21d8fb12c617a76849d9`; não empilhar commits Android enquanto a branch estiver sob `cancel-in-progress`.
- Distinguir política criada, integração callback, consumo real da UI, testes unitários, instrumentação/emulador e homologação física. Não marcar Memory Guardian completo apenas por ComponentCallbacks2 registrado.
- O launch mode já é coberto por ExternalDisplayLaunchPolicy integrada; evitar duplicar DesktopDisplayModePolicy. Preservar Presentation fallback e MediaSession única.

# Protocolo permanente de continuidade e qualidade — Lyravoxen

**Vigência:** 04/12/2026  
**Branch de trabalho:** `feature/android-foundation`  
**Repositório:** https://github.com/jabesguitar/Lyravoxen

## Objetivo
Manter a continuidade entre conversas e avançar o Lyravoxen Android até uma versão candidata completa, com qualidade técnica, compatibilidade ampla, desempenho em aparelhos modestos e validação real. Não reiniciar o projeto a cada conversa nem confundir sugestões com decisões aprovadas.

## Instrução obrigatória ao iniciar cada nova conversa
Antes de sugerir mudanças ou pedir ao usuário que repita informações:

1. Ler `RETOMADA_ATUAL.md`.
2. Ler o início e as últimas entradas de `MEMORIA_CONTINUA.md`.
3. Ler `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_COMPLETION_ROADMAP.md`, `docs/ANDROID_FEATURE_PARITY.md` e `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`.
4. Ler o checkpoint mais recente referenciado em `RETOMADA_ATUAL.md`.
5. Consultar no GitHub o HEAD real da branch e os Actions mais recentes; não confiar cegamente em SHA/status copiados dos documentos.
6. Distinguir último commit de código de commits somente documentais.
7. Inspecionar logs, relatórios XML, artefatos e hashes do build mais recente relevante.
8. Retomar do primeiro bloqueador aberto no roteiro; nunca reconstruir o que já foi concluído.
9. Se um dado não estiver acessível ou confirmado, declarar a limitação e não inventar.

## Protocolo de execução em cada etapa
- Auditar o código e testes atuais antes de editar.
- Consultar documentação oficial e alternativas tecnológicas atuais quando a escolha afetar arquitetura, compatibilidade, segurança, desempenho ou licenciamento.
- Preferir soluções gratuitas, locais e open-source quando viáveis; não introduzir APIs pagas ou serviços externos sem autorização.
- Priorizar arquitetura simples, sustentável, segura e compatível com aparelhos de entrada; medir impacto de RAM, CPU, armazenamento, bateria e latência.
- Fazer alterações pequenas, isoladas e reversíveis. Preservar funcionalidades já aprovadas.
- Não alterar `main`, Windows/PC ou fazer merge sem autorização expressa. O escopo atual é Android.
- Não declarar uma sugestão aprovada sem confirmação do usuário.
- Executar testes unitários, instrumentados, lint/build e verificações pertinentes. CI verde deve corresponder ao SHA exato.
- Quando houver falha, obter logs, identificar causa, corrigir e executar novamente; não mascarar falhas nem reduzir cobertura para obter build verde.
- Não considerar warnings automaticamente fatais ou irrelevantes: classificar risco e registrar evidência.
- Não afirmar homologação física sem teste real no aparelho, cabo, dock e monitor especificados.
- Preservar dados, credenciais e metadados manuais; nunca expor segredos em logs ou checkpoints.

## Registro contínuo
Após cada mudança significativa, registrar:
- data, branch, SHA e arquivos alterados;
- objetivo e justificativa técnica;
- alternativas consideradas e por que foram escolhidas/rejeitadas;
- testes executados e resultado por SHA/run;
- logs/erros, causa, correção e regressões verificadas;
- limitações, riscos, decisões ainda não aprovadas;
- percentual de progresso e método de cálculo, quando atualizado;
- próxima ação exata.

Atualizar, conforme aplicável:
- `MEMORIA_CONTINUA.md`: histórico cronológico, sem apagar registros anteriores;
- `RETOMADA_ATUAL.md`: estado compacto e instrução da próxima etapa;
- `docs/ANDROID_BUILD_INDEX.md`: runs, artefatos, hashes e resultados;
- `docs/ANDROID_COMPLETION_ROADMAP.md`: critérios de conclusão e progresso;
- checkpoint novo em `docs/` em cada marco importante.

Nunca afirmar que memória/arquivo foi atualizado antes de confirmar o commit e o conteúdo no GitHub.

## Limite de conversa e passagem para novo chat
- Não esperar a conversa terminar abruptamente. Quando o contexto estiver ficando longo ou uma etapa importante for concluída, consolidar o registro preventivamente.
- Atualizar primeiro os arquivos no GitHub e confirmar o HEAD.
- Preparar comando de retomada que instrua a nova conversa a ler os arquivos e verificar o GitHub.
- O novo chat deve continuar do estado real confirmado, mesmo que existam diferenças entre histórico da conversa e branch.
- O histórico completo permanece no repositório; não depender exclusivamente da memória automática do ChatGPT.

## Critério de qualidade e conclusão
Uma entrega só pode ser marcada como concluída quando código, testes, CI e validação aplicável estiverem aprovados. Para recursos dependentes de hardware, exigir homologação física. Não sacrificar segurança, compatibilidade, estabilidade ou cobertura para acelerar uma entrega.

## Preferências permanentes do usuário
- APK Android gratuito, leve e compatível com aparelhos antigos/modestos (minSdk 23 enquanto tecnicamente viável).
- Desktop externo semelhante ao DeX, sem depender de Windows, Holyrics ou Rollerix, respeitando limitações físicas de DP Alt Mode/USB-C.
- Áudio confiável, letras e projeção sincronizadas, biblioteca offline, Pedidos, Bíblia e preservação de metadados inseridos manualmente.
- Evitar APIs pagas; reconhecimento local/gratuito é objetivo de pesquisa e prova de conceito, não prometer antes de medir viabilidade.
- Interface moderna, legível, adaptativa e sem rolagem desnecessária.
- Priorizar qualidade e melhor tecnologia adequada ao hardware real, não apenas velocidade de implementação.

## Comando padrão de retomada
"Continue o projeto Lyravoxen Android seguindo integralmente o Protocolo Permanente de Continuidade e Qualidade. Leia os arquivos de retomada, memória cronológica, índice de builds, roadmap, paridade, plano de testes e checkpoint mais recente no GitHub. Confirme o HEAD real da branch feature/android-foundation e os Actions/artefatos mais recentes. Não reinicie o projeto, não repita etapas aprovadas, não altere main nem Windows. Continue do primeiro bloqueador pendente, implemente o próximo avanço tecnicamente correto, execute todos os testes necessários, corrija falhas e atualize os registros antes de encerrar."

## Relatório visual de progresso — requisito permanente (03/12/2026)

Em toda conclusão de etapa importante e em toda passagem de contexto antes do limite prático de uma conversa, apresentar um gráfico visual de progresso do aplicativo e registrar a mesma informação nos arquivos do projeto.

Regras obrigatórias:
- Mostrar percentual global concluído e percentual restante, além do progresso separado por P0, P1, P2 e P3.
- Usar o peso e a fórmula documentados em `docs/ANDROID_COMPLETION_ROADMAP.md`; não somar percentuais de trilhas sem ponderação.
- Distinguir estado implementado, testado em CI, validado em emulador e homologado fisicamente. Código criado sem CI verde não aumenta a conclusão validada.
- Não inferir homologação física a partir de testes instrumentados ou de emulador.
- Exibir um gráfico simples e legível (barra percentual ou gráfico de barras por trilha), com data, SHA/build de referência e indicação explícita de estimativa quando aplicável.
- Atualizar `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_BUILD_INDEX.md`, `docs/ANDROID_COMPLETION_ROADMAP.md` e criar checkpoint em `docs/` nos marcos relevantes.
- Antes de uma nova conversa, deixar o gráfico no checkpoint e no estado atual para que a retomada apresente a evolução e a diferença em relação ao registro anterior.
- Se os dados forem insuficientes, exibir "não recalculado" e explicar o que falta; nunca inventar porcentagem.

Modelo mínimo:
```text
Progresso global: NN% concluído | NN% restante
P0 Estabilidade: NN%  [█████-----]
P1 Fluxos essenciais: NN%  [████------]
P2 Paridade ampliada: NN%  [██--------]
P3 Homologação física: NN%  [----------]
Base: data + branch + SHA + run CI
```


## 03/12/2026 — Regime de entrega acelerada

O usuário informou atraso de prazo e solicitou execução acelerada. Pesquisar primeiro tecnologias e repositórios open source maduros, verificar licença e compatibilidade, reutilizar componentes já presentes e reduzir retrabalho/ciclos CI. Trabalhar pelo caminho crítico P0, agrupar mudanças coesas e validar no SHA exato. Não reduzir testes, ocultar falhas, duplicar MediaSession/ExoPlayer, introduzir APIs pagas ou comprometer minSdk/segurança. Continuar até próximo do limite prático da conversa; antes da passagem, atualizar registros, gráfico percentual e comando de retomada. Detalhes: docs/ANDROID_ACCELERATED_DELIVERY.md.


## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

O usuário solicitou aceleração máxima com qualidade, pesquisa de tecnologia e repositórios open source e continuidade até próximo do limite prático da conversa. Priorizar o caminho crítico, verificar licenças, reutilizar componentes maduros e agrupar arquivos coesos em um commit Git Tree para evitar execuções CI por arquivo. Não reduzir testes, ocultar falhas, duplicar MediaSession/ExoPlayer nem alterar main/Windows. Registrar SHA, build, testes, artefatos, riscos e próxima ação. Atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e checkpoint antes da passagem de conversa.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

A primeira Activity externa independente foi validada em #305 com 91/91 testes, sem falhas. Continuar pelo caminho crítico: confirmar #308 (Kotlin 2.4.0, R8 e Emulator retry), depois migrar MainPanel avançado para estado compartilhado e preparar homologação física. Progresso estimado atualizado para 41%; não marcar paridade total nem hardware como concluídos. Antes da passagem, atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, Build Index e checkpoint.


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

Build #308 validou o desktop externo inicial com 91/91 testes, zero falhas e zero D8 Kotlin metadata warnings após alinhamento Kotlin/Compose 2.4.0. Progresso 42%. Próximo caminho crítico: extração do MainPanel para DesktopUiState + ações tipadas + repository Application-scoped; completar Pedidos/Offline; homologação física. Manter fallback Presentation API23–25 e não declarar paridade completa sem testes físicos.

## 04/12/2026 — Build #310, confirmação e aceleração operacional

- #310 / run 47254342528 / SHA de código 32c8e0c45338e24ca029ca967f940ae602349462 finalizou SUCCESS. O HEAD documental 22c35001389d6d9aa836aeccec5f1539291c2687 é o commit docs-only imediatamente acima dele.
- Steps concluídos: Kotlin/Compose compile, instrumentação no emulador (24 testes), assembleDebug, publicação APK e relatórios.
- Artifact APK 15803712644; reports 15803752648. XML detalhado precisa ser lido para registrar a contagem total unitária, sem inferir contagem apenas pelo número de arquivos XML.
- Aceleração: preferir um commit de código por domínio vertical, com código+testes+docs no mesmo lote; usar caches e concorrência por ref já configurados; não criar commits sucessivos de um único arquivo se não houver necessidade. Após cada lote, executar CI completo no SHA exato.
- Antes de novas ações, confirmar se MainActivity está ativa; o fluxo atual não pode depender dela como único consumidor de comandos. A fonte de verdade deve ser um repository process/Application-scoped, com reducers idempotentes e Estado observável por ambas as Activities.
- Comandos de rede/arquivo devem ser suspensos/IO e manter os contratos de segurança existentes; não executar no Main thread.


## Atualização 04/12/2026 — qualidade e CI

Não confundir falha do step agregador de compilação/testes com falha Kotlin. Build #311 compilou Kotlin, mas teve 1 falha unitária entre 70 (69 passed, 0 skipped): evento residual no Channel. A substituição por StateFlow é a correção estrutural; #315 precisa validar. É proibido reduzir cobertura ou ocultar falha. Ver `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`.


## 04/12/2026 — CI #332 / lote A1
CI #332 (run 47271611961, SHA f86c1de98bd54247bc5a6c08bb902db8b9930ee6) SUCCESS: 91 unitários +25 instrumentados =116/116, zero failures/errors/skipped. APK interno 17.453.242 bytes, SHA-256 091cca0d579b98f39a769d31c80fa61e0f96b09a981b909e0df919ae7b13c176; artifacts 15811679208 e 15811890799.

Lote A1 enviado no commit 22250d2160861b7eff8311643188f121da16a618: o tier representa capacidade-base e não deve mudar por memória livre ou pressão térmica transitória. A pressão reduz somente orçamento de cache/preload/concorrência e tarefas não essenciais. 13 testes adaptativos atualizados. CI A1 pendente de confirmação. Progresso global mantido em 42%.

Regra: não reduzir fontes/canvas, não atrasar áudio, projeção, letras, comandos ou ACKs; preferir callbacks de pressão de memória em vez de polling.