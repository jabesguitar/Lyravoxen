# Métrica de progresso real por conversa — Lyravoxen Android

**Data:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Base de progresso:** 42% global, conforme a ponderação vigente do roadmap (P0 40%, P1 35%, P2 15%, P3 10%).

## Decisão do usuário

O usuário confirmou que as ideias e diretrizes técnicas já registradas estão aprovadas como direção do projeto. A prioridade passa a ser execução contínua, em lotes grandes e coerentes, com o mínimo de burocracia e sem pedir confirmação para cada decisão técnica reversível dentro do escopo aprovado.

## Meta por conversa

- **Meta principal: +5 pontos percentuais reais** no progresso global.
- **Faixa desejada: +5 a +10 pontos percentuais**, quando o tamanho das entregas e os gates permitirem.
- **+6 a +8 p.p.:** resultado forte, normalmente exigindo mais de uma entrega vertical integrada.
- **+9 a +10 p.p.:** resultado excepcional, possível apenas quando vários critérios de alto peso forem concluídos e validados na mesma conversa.
- **+2 a +4 p.p.:** avanço válido quando houver um lote funcional menor ou bloqueios externos.
- **0 a +1 p.p.:** não é uma meta aceitável como padrão; se ocorrer, registrar a causa objetiva e preparar a próxima ação que destrava maior avanço.

A meta é de entrega, não uma promessa matemática. Não inventar progresso para atingir o número. Uma conversa que encontra e corrige um bloqueador de CI pode ser tecnicamente necessária, mas não recebe pontos de funcionalidade do produto apenas por corrigir a infraestrutura.

## O que conta como progresso

1. Cada incremento deve corresponder a critérios de aceite já previstos no roadmap e feature parity.
2. Implementação parcial fica registrada como trabalho em andamento, sem inflar o percentual global.
3. Um critério funcional só recebe crédito global quando estiver integrado ao fluxo real e passar os testes exigidos para aquele critério.
4. Código compilado não equivale a fluxo concluído; teste unitário isolado não equivale a integração; CI verde não equivale a homologação física.
5. Requisitos dependentes de hardware (HDMI/DP Alt Mode, USB-C, DeX/OEM, teclado/mouse e modelos físicos) só recebem status de homologados após teste real no aparelho correspondente.
6. Documentação, commits, pesquisas, planejamento, correções de build e quantidade de testes, por si só, não aumentam o percentual funcional.
7. Se uma etapa tiver aceite em níveis, reportar separadamente: implementado, testado localmente, CI validada, emulador validado e fisicamente homologado.

## Estimativa realista de entregas por conversa

| Ganho global | O que precisa acontecer |
|---|---|
| +2 p.p. | Um critério funcional de peso moderado, integrado e validado |
| +3 a +5 p.p. | Um lote vertical completo, ou dois critérios relevantes, com testes e CI |
| +6 a +8 p.p. | Vários critérios relacionados concluídos, integração entre módulos e CI verde |
| +9 a +10 p.p. | Uma grande fatia do caminho crítico concluída; múltiplos fluxos P0/P1 aceitos e sem regressões |

A previsão deve ser feita antes do lote, usando o peso dos critérios pendentes. No fechamento, comparar previsão e ganho realmente aceito. Se a previsão não for atingida, explicar quais bloqueios, dependências ou testes impediram a entrega.

## Fórmula e controle

Manter a fórmula ponderada vigente do `docs/ANDROID_COMPLETION_ROADMAP.md`:
- P0 Estabilidade: 40%
- P1 Fluxos essenciais: 35%
- P2 Paridade ampliada: 15%
- P3 Homologação física: 10%

O percentual global é a soma ponderada das fases. Registrar percentual inicial, critérios aceitos nesta conversa, evidências e percentual final. Não somar pontos diretamente às fases sem atualizar o estado dos critérios correspondentes.

## Protocolo operacional sem burocracia

- Continuar automaticamente do último commit, CI, artefatos e pendência.
- Não repetir auditorias/testes verdes sem mudança de código, risco concreto ou evidência de regressão.
- Agrupar dependências em lotes verticais: código + testes relevantes + revisão + CI + registro.
- Tomar decisões técnicas reversíveis dentro das diretrizes aprovadas sem interromper o usuário para aprovações redundantes.
- Perguntar apenas quando faltar dado essencial, houver ação irreversível/externa, custo, risco de segurança, mudança de escopo ou teste físico que dependa do usuário.
- Não alterar `main`, não fazer merge, não tocar em Windows/PC, não remover gates, não usar serviços pagos/root/Shizuku.
- Priorizar o caminho crítico e preservar áudio, MediaSession, fila, letras, Bíblia, pedidos/ACKs, biblioteca offline e controles.

## Painel de referência — início desta regra

- Progresso global inicial: **42%**.
- Meta principal desta conversa: **+5 p.p.**
- Faixa de busca: **+5 a +10 p.p.**
- O próximo resultado funcional só será contabilizado após os critérios de aceite e validação correspondentes.
- Próxima entrega de produto já preparada: busca real do menu Iniciar do desktop (filtrar seções e apps, permitir ações e testar estados de carregamento/sem resultados), preservando a busca independente do app drawer.


## Estimativa de capacidade por tipo de lote (planejamento, não crédito automático)

As faixas abaixo são estimativas de quanto cada pacote pode representar no total do roadmap quando estiver realmente concluído e aceito. Não devem ser somadas sem revisar dependências e pesos; servem para montar lotes que alcancem a meta sem inflar o painel.

| Pacote de entrega | Faixa potencial no total |
|---|---:|
| Busca do Start com resultados reais de seções/apps, ações e estados vazios/carregando | +0,5 a +1,0 p.p. |
| Navegação completa de teclado, mouse e trackpad, foco previsível e testes de interação | +0,5 a +1,5 p.p. |
| Dock, favoritos, relógio/estado e persistência realmente funcionais | +1 a +2 p.p. |
| Integração completa do DesktopRepository, patches de estado e ciclo de vida seguro entre telefone/desktop | +2 a +4 p.p. |
| Um fluxo P1 completo (por exemplo, Pedidos/ACK/offline ou Letras/sincronização), ligado à UI real e testado ponta a ponta | +1,5 a +3 p.p. |
| Um segundo fluxo P1 integrado no mesmo lote, compartilhando a arquitetura já pronta | +1,5 a +3 p.p. |
| Camada de adaptação LITE/BALANCED/PREMIUM integrada a cache, carga visual e recuperação de memória/thermal | +1 a +2 p.p. |
| Homologação física de uma matriz de dispositivos/monitores, apenas quando os aparelhos estiverem disponíveis | +0,5 a +2 p.p. |

**Como alcançar a meta:** combinar um lote estrutural (por exemplo, DesktopRepository) com um ou dois fluxos completos pode produzir +5 a +7 p.p. reais. Para chegar a +8–10 p.p., será necessário concluir vários critérios de alto peso de P0/P1, integrar mais de um fluxo e passar os gates na mesma janela de trabalho. Somente Start search, ou somente ajustes visuais, não justificam +5 p.p.

Essas faixas são estimativas iniciais. Na próxima reconciliação do roadmap, converter cada pacote em critérios numerados com peso fixo, para que o ganho possa ser calculado sem estimativa subjetiva. Até essa reconciliação, o painel global permanece 42%.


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


## Sessão 04/12/2026 — CI #359–#362 / Start Search

- Progresso inicial: 42%. Progresso aceito até esta atualização: 42%. Ganho funcional comprovado nesta etapa: 0 p.p. (Start e foco ainda sem CI instrumentada verde).
- #359: compilação falhou por import `focusable` no pacote `ui.focus`; pacote correto `foundation`.
- #360: cancelada por push subsequente; não classificar como falha.
- #361: compilação falhou porque matchingStartSections usava `sections` antes da declaração; causa corrigida em #362.
- #362: produção Kotlin/Compose + unit tests SUCCESS; instrumentação API35 em andamento; APK não gerado na última consulta.
- Implementação Start em código: filtro de seções e apps, resultados acionáveis, estado sem resultados/carregando, catálogo solicitado ao abrir Start, teste instrumentado seção/app. Não creditar até CI completa.
- Próximo lote dimensionado para buscar pelo menos +5 p.p.: Start/foco/entrada; contrato de estado compartilhado; Pedidos com ACK e biblioteca Offline com operações reais; perfil adaptativo/cache sob troca de tier. Potencial estimado combinado 5–9 p.p., sujeito a critérios não sobrepostos, implementação e gates.
- Se #362 ou testes posteriores falharem, corrigir causa observada; não retirar gates nem declarar progresso antecipado.
