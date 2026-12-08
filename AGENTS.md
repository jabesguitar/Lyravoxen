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
