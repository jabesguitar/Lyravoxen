## EXCEÇÃO APROVADA — IA GERAL SOMENTE ONLINE (10/12/2026)

A regra de preservação do modo offline tem uma exceção delimitada e aprovada pelo usuário: a aba IA geral passa a depender de internet e serviços/motores online. Essa exceção **não alcança o motor de sincronização musical**, que permanece independente e deve preservar/avaliar todas as rotas tecnicamente viáveis, inclusive local/offline. Não remover runtime compartilhado, pesos, cache ou ferramentas até mapear consumidores e provar que são exclusivos da IA geral. Qualquer remoção deve ser aditiva/isolada, testada e registrada. A IA geral deverá ter botão de verificação/atualização de tecnologias com origem oficial, versões, hashes/assinaturas, licença, compatibilidade, staging e rollback; não executar código remoto arbitrário nem atualizar silenciosamente. O botão ainda precisa ser implementado.

# Lyravoxen — instruções obrigatórias para agentes

**Este arquivo é a primeira leitura obrigatória em qualquer tarefa deste repositório.** Não comece a investigar, propor alterações, editar código, responder sobre o estado ou executar tarefas com base apenas em memória da conversa.

## 1. Protocolo de continuidade — executar antes de qualquer trabalho

Leia nesta ordem:
1. `AGENTS.md` (este arquivo).
2. `.github/copilot-instructions.md`, quando a tarefa envolver agente Copilot.
3. `MEMORIA_CONTINUA.md` — memória cronológica completa e decisões antigas.
4. `RETOMADA_ATUAL.md` — estado compacto mais recente e próxima ação.
5. `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` — protocolo de retomada e proteção contra reinício de contexto; consultar sempre que existir.
6. `docs/HISTORICO_CADASTRO_LETRAS.md` — histórico técnico/funcional do cadastro de letras.
7. `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md` — escopo aprovado para o trabalho atual.
8. Outros arquivos/relatórios/roteiros indicados pela retomada.

Se algum arquivo obrigatório não existir ou estiver indisponível, registre a lacuna e não invente o seu conteúdo.

## 2. Registro obrigatório antes de progresso

Antes de qualquer alteração de código, configuração, workflow, teste ou documentação que represente progresso:
1. Registre no histórico o pedido do usuário, a intenção desta etapa, a área que será alterada e os arquivos planejados.
2. Atualize a retomada com a etapa em andamento, pendências e próxima ação.
3. Atualize a memória contínua sem apagar ou reescrever o histórico anterior.
4. Faça o commit desses registros no GitHub **antes** do commit de implementação.

Após cada marco importante, registre resultados reais, arquivos/commits tocados, testes executados, erros, soluções, pendências e próximo passo. Nunca diga que registrou algo sem verificar o commit/arquivo no GitHub.

Todo Markdown novo ou substancialmente atualizado neste projeto deve começar com uma chamada curta para este protocolo, apontando para `AGENTS.md`; preserve o texto e os links históricos.

## 3. Escopo estrito e proteção contra regressões

- Uma solicitação para reconstruir uma aba não autoriza reescrever o aplicativo inteiro.
- Para a reconstrução do Cadastro de Letras, altere somente a aba `ManualSyncTab`, o código/serviços dedicados exclusivamente a ela, a área **Letras** do controle remoto, a página de Ajuda correspondente, testes diretamente ligados a essas funções e a documentação de continuidade.
- Não altere a aba **Próxima Música**, o player geral, biblioteca offline, Pedidos, temas, Bíblia, projeção geral, integração Holyrics compartilhada, navegação global ou outras abas. Se uma dependência exigir alteração fora do escopo, explique a necessidade e isole o menor diff possível antes de editar.
- Preserve tudo o que funciona. Não remova ou altere funções existentes por conveniência; só reorganize/substitua a experiência do Cadastro de Letras conforme a solicitação.
- Não mescle a branch de trabalho em `main` sem ordem explícita do usuário.
- Prefira mudanças pequenas, reversíveis e revisáveis. Compare a diff e os arquivos protegidos antes de concluir.

## 4. Requisitos do novo Estúdio de Letras

O usuário rejeitou a aba atual como complexa/disfuncional e determinou uma reconstrução do zero **desta aba**, não do Lyravoxen inteiro. Não tratar o layout anterior como aprovado.

Referências que devem ser pesquisadas e comparadas antes de projetar:
- FreeShow
- OpenLP
- ProPresenter
- EasyWorship
- WorshipTools Presenter
- CCLI SongSelect
- Letras.mus.br
- Holyrics

Pesquise primeiro documentação pública e código aberto. Diferencie:
- projeto open source e sua licença;
- aplicativo gratuito, mas proprietário;
- serviço/catálogo de conteúdo licenciado;
- site de letras sem licença de reutilização do conteúdo.

Reutilize código somente de repositórios públicos com licença compatível, preservando avisos/atribuições e obrigações da licença. Para software/serviços proprietários, use apenas pesquisa de comportamento e padrões de interação; não copie código, recursos protegidos, marca ou conteúdo protegido.

A experiência deve ser simples para operador durante culto/apresentação, com fluxo principal claro e progressivo: localizar/obter letra → organizar versos, refrão e repetições → sincronizar/projetar → revisar e salvar. Não exponha dezenas de botões simultaneamente. Não invente funcionalidades que não sejam viáveis/testáveis.

## 5. Controle remoto e Ajuda

- Toda função nova do Cadastro de Letras que seja utilizável/necessária pelo operador no telefone deve ter equivalente coerente na área Letras do controle remoto; não redesenhe ou altere outras áreas do controle.
- Atualize a Ajuda do Lyravoxen sempre que um fluxo, rótulo ou comportamento do Cadastro de Letras mudar.
- O controle móvel e a Ajuda fazem parte dos critérios de aceite da mesma mudança; não deixe para uma fase indefinida.

## 6. Qualidade e critério de conclusão

Não considerar trabalho concluído apenas porque o XAML parece compilável.
Exigir:
- build Windows completo;
- testes unitários/de integração do modelo, estrutura, importação/exportação, execução e sincronização relacionados ao editor;
- teste da página remota móvel;
- validação de Help coverage;
- revisão de diff para confirmar que abas/serviços não relacionados ficaram intactos;
- artefatos Windows/portable/installer gerados;
- roteiro claro dos testes manuais restantes, especialmente projeção Holyrics.

Se um build falhar, leia o log e corrija a causa exata. Não esconda falha com commit cosmético ou reinicialização desnecessária.

## 7. Regra de autoria e decisão

Identifique sempre:
- **Pedido do usuário**;
- **Sugestão do agente**;
- **Decisão aprovada**;
- **Decisão pendente/rejeitada**.

Uma sugestão do agente não vira requisito aprovado sem confirmação do usuário. Em dúvida, mantenha-a como proposta. Nunca apresente teste não executado ou recurso não implementado como concluído.


## 8. Regra permanente — duas versões oficiais do Lyravoxen Windows

Leia e cumpra também [`docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`](docs/WINDOWS_LAYOUT_RELEASE_POLICY.md) em toda tarefa que afete o produto Windows.

- Manter sempre as duas variantes: **Principal/Original** (navegação à esquerda) e **Equipe** (navegação à direita).
- Toda alteração funcional Windows deve ser portada e validada nas duas variantes, salvo impedimento documentado ou autorização expressa do usuário.
- Preservar integralmente a geometria e a organização visual aprovadas de cada layout: dimensões, alturas, larguras, margens, espaçamentos, proporções, alinhamentos, ordem e posição. Não redesenhar nem trocar XAMLs entre variantes.
- O padrão de entrega é quatro artefatos: Principal instalável, Principal portable, Equipe instalável e Equipe portable. Uma entrega incompleta deve ser identificada como parcial.
- Confirmar CI e artefatos reais para ambas as variantes antes de declarar conclusão. Registrar SHA, execução, artefatos, testes e pendências em `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.
- “Principal” não é a branch Git `main`. Não alterar `main`, não fazer merge automático e não misturar Android, ArteMica ou quizzes.

## REGRA PERMANENTE DE PROTEÇÃO DO QUE JÁ FUNCIONA — PRIORIDADE IA/SINCRONISMO (09/12/2026)

**Prioridade máxima do projeto:** tecnologias de IA ligadas à sincronização musical; integração funcional entre engines; aba Assistente IA / abas de IA e seus fluxos reais de execução, diagnóstico, comparação e validação. A implementação deve avançar pelo maior número de lotes possível por ciclo, sem sacrificar segurança, testes, licenças nem qualidade.

### Regra de não regressão — obrigatória antes de cada lote

1. **Não mexer no que está funcionando.** Nenhum lote pode substituir, remover, desativar, reconfigurar ou alterar comportamento aprovado de uma engine, serviço, aba, tela, integração, fluxo ou recurso existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar, registrar no plano/retomada: (a) comportamento funcional atual que deve permanecer; (b) arquivos/serviços/API que serão tocados; (c) componentes explicitamente fora do escopo; (d) compatibilidade e efeitos colaterais previstos; (e) testes de regressão que demonstrarão que o comportamento antigo continua funcionando.
3. Implementações novas devem ser **aditivas e isoladas** sempre que possível: adapter/engine/plugin/pipeline novo, feature flag ou modo shadow, contrato versionado, diagnósticos claros e fallback para a rota estável já existente.
4. **Não substituir a engine principal nem mudar a seleção ativa por conveniência.** Não alterar prioridade, pesos, ordem, provider, modelo, runtime, licença ou configuração de uma engine existente sem evidência comparativa, gate de qualidade aprovado e autorização explícita.
5. Nunca remover fallback estável, modo offline, funcionamento local, armazenamento, histórico, sincronismo manual, operação atual da aba IA ou integração já validada para introduzir uma nova tecnologia. A rota anterior deve continuar disponível até a nova rota provar equivalência ou superioridade em testes relevantes.
6. Testes obrigatórios antes da implementação e após cada lote: baseline da rota atual; contrato/API; testes unitários/offline; integração/worker; paridade Principal e Equipe; regressão de UI/abas; build; logs sem dados sensíveis. Para sincronismo musical, testar identidade exata de áudio/letra, PT-BR, palavras repetidas/seções, monotonicidade temporal, confiança lexical separada da acústica, mediana/P95/drift e holdout independente. Teste sintético não equivale a validação acústica real.
7. Se o diff alterar comportamento funcional existente não necessário ao lote, **parar e reduzir o escopo**; não aceitar o patch até o comportamento ser preservado. Em caso de dúvida, manter o comportamento atual e criar caminho novo em paralelo.
8. Não considerar sugestão do assistente como aprovação. Qualquer troca de engine/tecnologia, remoção de recurso ou mudança de comportamento requer confirmação expressa do usuário.
9. Alterações de Bíblia/Holyrics, taskbar, UI geral ou outros subsistemas ficam subordinadas à prioridade IA/sincronismo. Não podem atrasar, alterar ou quebrar engines, aba Assistente IA, abas de IA ou pipeline de sincronismo. Só tratar correção transversal se houver dependência comprovada e patch mínimo isolado.
10. Preservar os layouts Principal e Equipe; portar mudanças comuns seletivamente, sem copiar ou substituir XAML/posições específicas.

### Checklist de autorização e proteção pré-implementação

- [ ] Baseline atual capturado e comportamento aprovado enumerado.
- [ ] Mudança nova isolada/aditiva; nenhum recurso atual removido ou desativado.
- [ ] Fallback e modo offline preservados.
- [ ] Engines existentes continuam configuradas e disponíveis.
- [ ] Plano de rollback e logs sem segredos preparados.
- [ ] Testes de regressão relacionados escolhidos e executáveis.
- [ ] Paridade Principal/Equipe preservada.
- [ ] Escopo e diferenças registrados na retomada e memória antes do commit funcional.

**Regra de aceite:** se não for possível demonstrar que o comportamento que já funciona foi preservado, o lote não está aprovado para implementação/merge. Preferir não implementar a arriscar regressão.

**Regra de continuidade:** a cada retomada, ler esta regra antes de executar qualquer lote. Não assumir aprovação implícita de mudanças propostas pelo assistente.

## REGRA PERMANENTE — EXECUÇÃO CONTÍNUA E MÁXIMO AVANÇO SEGURO POR SOLICITAÇÃO (09/12/2026)

Quando o usuário solicitar execução, continuidade, avanço ou envio de lotes do Lyravoxen, essa solicitação autoriza o agente a executar continuamente, no GitHub e na branch de trabalho autorizada, o maior número possível de lotes, sublotes, testes, verificações e correções tecnicamente seguros, sem exigir novo comando manual do usuário entre cada etapa.

### Política obrigatória de execução
1. **Avanço automático:** não parar após apresentar plano ou preparar lotes. Implementar, testar, commitar e enviar efetivamente ao GitHub tudo o que estiver autorizado e puder avançar com segurança. Continuar para a próxima etapa sem perguntar novamente, enquanto a solicitação original permanecer em execução e houver trabalho seguro disponível.
2. **Agrupar o máximo compatível:** enviar juntos, preferencialmente em um único commit/CI, vários lotes ou testes independentes, desde que tenham escopo compatível, pré-registro, revisão de dependências e critérios de aceite claros. Não criar commits/execuções separados desnecessários para testes que podem ser validados em conjunto.
3. **Respeitar dependências:** testes e lotes dependentes só podem ser implementados/enviados quando os contratos e pré-requisitos dos quais dependem estiverem comprovados. Lotes independentes podem avançar em paralelo ou ser agrupados sem aguardar gates sem relação de dependência.
4. **Correção imediata:** se um teste ou CI falhar, consultar logs e identificar a causa exata; corrigir o defeito ou fixture no menor escopo possível, adicionar/regredir o teste necessário, enviar a correção e reexecutar a validação. Não esconder falhas, enfraquecer assertions, afrouxar thresholds ou declarar sucesso sem evidência.
5. **Regras do GitHub antes de cada envio:** verificar branch e HEAD, workflows aplicáveis, filtros de paths/paths-ignore, dependências entre jobs, regras de concorrência (concurrency, cancel-in-progress), proteção de branch, estado da CI e possibilidade de cancelamento. Nunca empilhar commits se isso cancelar uma execução necessária; agrupar antes do envio ou aguardar apenas o gate realmente obrigatório.
6. **CI ativa:** se um novo commit de código cancelar a CI ativa, não enviá-lo durante essa execução. Enquanto aguarda, adiantar análise, revisão, desenho de testes e preparação dos lotes independentes; após o gate, enviar o maior grupo compatível possível. Atualizações somente Markdown podem ser feitas durante a CI quando os filtros do workflow comprovadamente as ignorarem e não alterarem o código testado.
7. **Pré-registro e continuidade:** cumprir o protocolo de AGENTS.md, registrar intenção, arquivos, comportamento protegido, dependências, testes e próxima ação nos documentos de continuidade antes de mudanças de código; após cada marco, registrar commits, runs, logs, resultados, artefatos, falhas, correções e pendências reais.
8. **Limites de autorização:** esta regra autoriza execução contínua dentro do escopo técnico já aprovado. Não autoriza alterar main, fazer merge, mudar branch sem necessidade documentada, substituir/remover engines ou funcionalidades existentes, alterar layouts/UI fora do escopo, mudar licenças/provedores, expor dados/segredos ou executar ações externas não autorizadas. Preservar fallback, modo offline, sincronismo manual, player, cues, projeção, controles remotos e variantes Principal/Equipe.
9. **Qualidade acima de volume:** “máximo de lotes” significa máximo de trabalho compatível e seguro, não commits em massa sem validação. Um gate obrigatório continua obrigatório. Se o workflow cancelar runs anteriores, respeitar isso. Se uma falha demonstrar que um lote subsequente depende da correção, bloquear apenas esse lote dependente; continuar os lotes independentes que não sejam afetados.
10. **Sem alegações indevidas:** diferenciar testes sintéticos/estruturais de validação acústica real; não inventar percentuais, resultados, artefatos ou conclusão. Para sincronismo musical real, exigir corpus autorizado, ground truth humano e métricas definidas.
11. **Limite de execução da conversa:** continuar enquanto a sessão/execução estiver ativa e as ferramentas permitirem. Não afirmar que continuará trabalhando em segundo plano depois que a sessão terminar; deixar checkpoint e próximo passo verificáveis no GitHub para retomada imediata.

### Comando operacional padrão
Ao receber “execute”, “continue”, “envie os lotes”, “avance” ou pedido equivalente, interpretar como: “Consulte os registros e as regras atuais do repositório; execute automaticamente o máximo de lotes/testes independentes compatíveis; respeite gates dos dependentes; corrija falhas comprovadas; verifique as regras do GitHub antes de cada push; atualize os registros e continue sem solicitar comandos manuais intermediários.”


## AUTONOMIA SEGURA DO AGENTE NO GITHUB — REGRA PERMANENTE (09/12/2026)

O usuário autorizou autonomia para o agente analisar, desenvolver, testar, corrigir e avançar automaticamente os lotes previamente aprovados, buscando maior volume com qualidade. Cumprir integralmente [docs/AUTONOMOUS_BATCH_GOVERNANCE_2026-12-09.md](docs/AUTONOMOUS_BATCH_GOVERNANCE_2026-12-09.md).

- Proteger engines e runtimes existentes, abas de IA, fluxos de diagnóstico/validação, player, captura, scheduler, cues, projeção/Holyrics, sincronismo manual, fallback, modo offline, biblioteca/histórico, controle remoto e layouts Principal/Equipe. Não remover, substituir, desativar ou alterar comportamento validado por conveniência.
- Mudanças devem ser aditivas, isoladas, com allowlist de arquivos, testes de regressão, diff revisado e rollback. Troca de engine ativa, modelo, provider, prioridade, pesos, runtime, licença ou comportamento exige autorização expressa adicional.
- Agente restrito à branch autorizada, sem escrita em main, sem merge e sem release estável. Permissões mínimas; secrets protegidos; nunca executar código não confiável em contexto privilegiado.
- Orquestrar fila persistente, dependências, lock, idempotência, CI terminal no SHA exato, limites de tentativas/custos e pausa segura. Agrupar o máximo de lotes independentes compatíveis; não empilhar commits que cancelem CI necessária.
- CI verde/fixtures não provam sincronismo musical real. Manter NeedsReview/Abstain e CanProject=false até gates acústicos e físicos; progresso oficial permanece 92/100 até evidência exigida.
- A autorização de autonomia não configura automaticamente um provedor externo, segredo ou cobrança. Declarar automação ATIVA somente após piloto automático de dois lotes, dry-run, falha simulada e verificação das proteções. Até lá: POLÍTICA REGISTRADA / AUTOMAÇÃO NÃO ATIVADA.
