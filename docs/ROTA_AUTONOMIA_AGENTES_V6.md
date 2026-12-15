## PRIORIDADE DE RETOMADA — incidente Desktop e recuperação — 15/12/2026 20:41 BRT
- Operador relata aproximadamente 4h08 de intervalo sem progresso percebido; GitHub confirma nenhum avanço de código/CI posterior a #4140. Suspender dependência do Desktop/Codex local não comprovado. Priorizar execução via GitHub e frentes independentes disponíveis.
- Protocolos anti-erro, aceleração, proatividade, anti-estagnação, coordenação, autonomia V6 e continuidade: aplicar regras e fila de recuperação em [incidente operacional](INCIDENTE_DESKTOP_RECUPERACAO_V7.md). Marco 5/9; preservar escopo, custo zero, sem CI redundante.

> Atualização #4140: consultar [checkpoint e fila de missões](CHECKPOINT_4140_AUTONOMIA_LOCAL_V6.md). Terminal físico ainda não conectado.

# Rota de autonomia V6 — 15/12/2026
Prioridade permanente: agentes gratuitos em nuvem capazes de executar missões sem comandos repetitivos; aceitar instalação local se nenhuma opção legítima adequada. Buscar alternativas a cada retomada, sem evasão de cotas, cobrança, acesso não autorizado ou alegação de execução sem prova. Gratuidade de agente não implica inferência/infraestrutura ilimitadas.
- OpenHands Agent Canvas: https://github.com/OpenHands/OpenHands e https://github.com/OpenHands/OpenHands/blob/main/docs/SELF_HOSTING.md . Agent Server e Automation Server coordenam execução própria/VM. Cloud anterior suspenso por quota; não presumir gratuidade ilimitada. Self-host exige máquina e modelo; não expor servidor público.
- Goose: https://goose-docs.ai/docs/getting-started/installation/ . Windows Installer ou Portable ZIP; Use a Local Model sem chave/conta. Receitas e agenda https://goose-docs.ai/docs/guides/recipes/session-recipes/ ; perfis https://goose-docs.ai/docs/guides/context-engineering/custom-agents/ . Host e backend precisam estar disponíveis.
- OpenCode + Ollama: https://opencode.ai/br/product ; https://ollama.com/download/windows ; https://github.com/ollama/ollama/blob/main/docs/integrations/opencode.mdx . Reaproveitar OpenCode existente, escolher modelo local e testar RAM/VRAM/contexto antes de baixar vários modelos.
- Catálogo adicional https://github.com/manishiitg/free-agent-tools ; confirmar cada oferta na fonte primária, não confiar automaticamente. Nenhuma oferta de nuvem permanente ilimitada 24h verificada.
## Ativação
1. Operador instala apenas um agente/modelo inicialmente, preferir Goose Portable ou OpenCode existente; medir hardware. Worktree/clone isolado da feature/ai-sync-original-left; nunca main.
2. Missão curta em sincronismo/Estúdio IA: hipótese, evidência, teste, SHA. Sem credenciais/arquivos pessoais ou ação destrutiva.
3. Após teste manual, avaliar fila de tarefas com lock, tempo máximo por tarefa, backoff, limites, checkpoint e parada segura. Sem loop infinito/rebuild vazio. Agenda somente com autorização e validação de hardware.
4. GitHub Actions para CI real, não inferência permanente ou evasão de quota. Revisão antes de integração.
Kilo aproveitado; Freebuff cc302610 recuperado/auditoria pendente; Mistral worker e cliente candidato aprovados; Cline/Freebuff quotas esgotadas, CodeLazr suspender se sem resultado. Nenhum Goose/OpenHands local/OpenCode+Ollama ativado por ChatGPT. Prioridade sync/Estúdio IA, marco 5/9, fila complementar V5. Custo zero adicional.
