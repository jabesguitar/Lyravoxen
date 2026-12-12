# MEMORIA CONTINUA — LYRAVOXEN

## PRIORIDADE ATUAL
- Desenvolvimento exclusivamente em feature/ai-sync-original-left (Principal).
- Equipe congelada até cópia final seletiva; main, Android/APK/DeX e merges permanecem proibidos.
- Último sucesso funcional anteriormente confirmado: Windows build #3779, SHA dd529a1. O score acústico permanece 92/100; CI não é validação acústica real.
- Estado dos agentes: ChatGPT coordenador nesta conversa; CodeRabbit com revisões automáticas habilitadas no Lyravoxen; Codex pendente de login/workspace; Antigravity bloqueado pela elegibilidade da conta Google; Railway/OpenHands suspensos por quota.

## PROTOCOLO obrigatório
- Antes de editar, ler AGENTS.md, RETOMADA_ATUAL.md, este arquivo e o catálogo de ferramentas.
- Distinguir conexão, configuração, execução e validação. Não declarar agente ativo sem autenticação e tarefa observável.
- Não criar duplicatas, não repetir testes verdes sem justificativa, não inventar percentuais.
- Sincronismo real exige gravações PT-BR autorizadas, dupla anotação independente, adjudicação, holdout, signer legítimo e trust anchor provisionado pelo host.
- Manter abstenção/revisão humana; não liberar projeção automática a partir de evidência unsigned.

## 12/12/2026 — Correção de estado operacional confirmada nesta sessão
- #3779 / run 48910560680 foi consultada diretamente no GitHub: `completed`, `success`, branch `feature/ai-sync-original-left`, SHA `dd529a1c45248b8daf5cb1932e88cb2f825657f4`. O commit altera apenas README de fixtures, testes do avaliador e conversor ELAN existente.
- HEAD documental consultado antes deste registro: `d1c2adebf79247026fb7cff9d7f3289340efa908`; não houve commit funcional depois de #3779 nesta verificação.
- Revisados AGENTS.md, checkpoint, memória cronológica, catálogo de toolchain, plano de aceleração, registro operacional dos agentes e protocolo Principal-first. A decisão Principal única está vigente; textos históricos contraditórios não prevalecem.
- Railway consultado nesta sessão: automação `Lyravoxen — agente paralelo de engenharia Principal-first` (`e437ecff-609c-4655-b44d-58089fff738b`) **enabled=false**; automação de auditoria Equipe (`2710fabe-30f1-49b8-a8b6-d6232a80b235`) **enabled=false**. Histórico de tarefas tem falhas HTTP 402 por limite de uso, e outras tarefas sem publicação por falta de escrita. Nenhum agente Railway ativo agora. Não criar duplicatas nem reativar serviço suspenso.
- O usuário pediu registrar reclamação, tecnologias, ferramentas, agentes e medidas corretivas para projetos futuros. Conteúdo consolidado no checkpoint; a memória interna do ChatGPT não pôde ser gravada nesta sessão, então não alegar atualização interna concluída.


## 12/12/2026 — Continuidade: cadeia 14E.2c e estado atual do branch
- HEAD remoto da Principal após a última consolidação documental: `125df9b535b71b67e2b68be2af0ec6d20a0a8bdd`. Commits documentais desta sessão registram a reclamação, toolchain, estado Railway, causa-raiz #3775–#3777, recuperação #3778/#3779 e disponibilidade dos pacotes; não são novos commits de código de produto.
- Cadeia CI conferida por consulta direta: #3775 FAILURE, #3776 FAILURE, #3777 FAILURE (todos no mesmo teste offline/expectativa de código genérico); #3778 SUCCESS 6/6 após expectativa atualizada para `instrumental_duplicate_content_hash`; #3779 SUCCESS 6/6 em `dd529a1`. As falhas anteriores permanecem no histórico; não reexecutar nem apagar.
- #3779 job summary e steps conferidos individualmente: Playwright/public form, Cloud Worker, Sync Windows, Sync Ubuntu, build Windows e FlaUI Principal todos SUCCESS; build inclui Qwen3 offline chat smoke, AdBlock Rust, .NET, assets/payload, timeline e três pacotes.
- O importador ELAN EAF foi acrescentado ao avaliador existente; não refazer nem duplicar.
- Ferramentas e limites atuais registrados: Codex local / Antigravity CLI / CodeRabbit / Copilot ainda exigem ativação individual e não são agentes ativos comprovados; Railway automations estão desativadas, uso Railway/OpenHands suspenso; Huawei/Hawaii proibido.
- Próximo ponto de avanço não é outro lote de parser: é integrar o fluxo de evidência independente existente apenas quando signer/trust anchor legítimo e gravações autorizadas estiverem disponíveis. Até lá, manter abstenção/revisão humana. O pacote #3779 pode ser testado de forma controlada no Windows do usuário; o teste físico não foi executado pelo assistente.

## 12/12/2026 — Registro de agentes após ativação CodeRabbit e tentativa Antigravity
- O usuário solicitou manter os agentes registrados no contexto do ChatGPT e no GitHub para o Lyravoxen, sem confundir instalação com execução.
- CodeRabbit: captura de Review settings para Lyravoxen mostrou Automatic reviews Enabled, Incremental review Enabled, Code guidelines Enabled e Auto approvals Disabled. Revisão automática configurada; ainda não há PR/review desta sessão que prove execução concreta.
- Antigravity: aplicativo abriu a tela de login, mas a conta Google apresentou bloqueio de elegibilidade (18+ e idade verificada). Não autenticado, não operacional. Não contornar restrição.
- Codex: página de download para Windows foi aberta; ainda não foi apresentada evidência de instalação, login e abertura do workspace. Status pendente, não agente ativo.
- ChatGPT permanece coordenador nesta conversa com GitHub MCP. Não pode converter ferramentas externas em subagentes internos permanentes nem garantir execução em background após o fim da sessão. A conexão local Codex exige login e workspace no PC.
- GitHub registra matriz de papéis, estados e regras de colaboração no catálogo e AGENTS. Score acústico 92/100 inalterado; último CI funcional previamente confirmado #3779 SUCCESS. Próxima ação: auditoria de call sites do pipeline existente na Principal, sem duplicar mapper/evaluator e sem afirmar validação acústica sem corpus autorizado.
