# Registro reutilizável de agentes e engenharia assistida

Atualizado em 11/12/2026. Revisão de disponibilidade gratuita em 11/12/2026. Este arquivo é um inventário factual, não uma garantia de disponibilidade futura. Antes de reutilizar, conferir conexão, permissões, limites de uso e política do projeto de destino.

## Agente efetivamente utilizado

### Claude Sonnet 5.5 — Railway Cloud Agent / OpenHands
- Provedor/modelo confirmado no histórico: Claude Sonnet 5.5.
- Ambiente: Railway project `Lyravoxen Night Engineering`, serviço OpenHands.
- Histórico consultado: 22 tarefas, 16 concluídas e 6 falhas; 0 em execução no instante da consulta.
- Tipos de trabalho realizados: auditorias read-only de 14A/14B/14C/14D/14E, análises de integração WhisperX, patches locais para validador de corpus, benchmark e alinhamento, além de uma publicação do lote 14C.5.
- Publicação comprovada: commit `5f3f3e4e` em `feature/ai-sync-original-left`. Outras entregas que ficaram em workspaces locais não são código integrado.
- Limitações verificadas: houve falhas por limite de uso `402 Payment Required`; em outras tarefas a leitura Git funcionou, mas o push foi recusado por falta de credencial/permissão. Não repetir tentativas pagas quando o limite estiver esgotado.
- OpenHands identifica o ambiente/serviço de execução, não um modelo adicional.

## Catálogo de agentes sem custo e de custo zero condicionado

**Importante:** nesta rodada, nenhum dos agentes abaixo foi confirmado como tendo executado tarefas no repositório. São opções disponíveis para aprovação e conexão em projetos futuros. "Software gratuito" não significa inferência gratuita: conferir a coluna de custo antes de iniciar.

| Agente/ferramenta | Modalidade sem pagamento | Limites e condições | Uso recomendado | Situação |
|---|---|---|---|---|
| Kilo Code / Auto Free | Hosted free models; plano individual gratuito | Rota `kilo-auto/free`; docs informam 200 req/h por IP, modelos/fornecedores mudam. Auto Free pode enviar prompts/saídas a provedores que registram e usam dados para melhoria; não enviar código confidencial. | Implementação em tarefas pequenas, testes e correções isoladas em repositórios públicos | Melhor candidato para testar primeiro; não conectado/confirmado nesta rodada |
| OpenCode + modelos Zen Free | Cliente Open Source e modelos selecionados a custo zero | Modelos gratuitos podem ser temporários, catálogo e limites mudam; requer conta OpenCode Console para provedor hosted. Não presumir cota fixa. | Agente CLI para dividir implementação, análise e tarefas em lote | Candidato; não conectado/confirmado |
| GitHub Copilot Free / Copilot CLI | Plano $0 | GitHub publica 2.000 completions/mês; acesso a agentes é limitado e créditos variam conforme plano/conta. | Ajuda de IDE, pequenas tarefas, revisão e comandos | Candidato; não conectado/confirmado |
| Google Antigravity CLI | Acesso individual gratuito | Cotas gratuitas limitadas; Google não publica número estável nesta referência. Gemini CLI individual deixou de servir requisições em 18/06/2026; Antigravity CLI é o caminho sucessor. | Segunda opinião e tarefas CLI | Candidato; não conectado/confirmado |
| Jules | Plano gratuito documentado | 15 tarefas/dia e 3 concorrentes no plano Free, mas o serviço entrou em read-only em 11/11/2026 e será encerrado em 31/12/2026. **Não recomendar para projetos novos.** | Arquivo histórico; não usar como agente futuro | Descontinuando |
| Cline | Extensão/CLI Open Source gratuita | Inferência é paga por uso via API/BYOK ou pode usar modelo local; custo zero só se conectado a modelo realmente gratuito/local. | Edição multi-arquivo com aprovação humana | Candidato; não conectado/confirmado |
| Aider | CLI Open Source gratuito | Modelo API pode custar; há provedores com cota gratuita limitada e suporte a modelos locais via Ollama. Qualidade depende do modelo. | Patches pequenos, Git diff e commits isolados | Candidato; não conectado/confirmado |
| OpenHands self-hosted | Software Open Source gratuito | Infraestrutura, máquina, energia e modelo podem gerar custo; local model pode evitar cobrança de API. | Agente autônomo em ambiente próprio | Candidato; requer implantação |
| Ollama / LM Studio + agente | Runtime local sem cobrança por token de API | Requer RAM/GPU/CPU, espaço e energia; velocidade/qualidade dependem do hardware e do modelo. | Modo offline e tarefas sem envio de código à nuvem | Opção de infraestrutura, não agente independente |

### Agentes pagos ou dependentes de créditos — manter separados

- Claude Sonnet 5.5 via Railway Cloud Agent/OpenHands: **foi o único modelo comprovadamente usado nesta execução**. Não classificar como gratuito; houve erros 402 quando o limite/uso do provedor foi atingido.
- CodeRabbit e Qodo: ferramentas candidatas para revisão/testes; não foram confirmadas como custo zero no plano atual. Verificar plano e limite antes de recomendar.
- Roo Code: retirar da lista ativa de novas instalações; disponibilidade do projeto mudou e não foi validada como opção atual.
- Gemini CLI: não tratar como tier gratuito individual atual; Google anunciou a transição para Antigravity CLI em 18/06/2026.

### Política de privacidade para planos gratuitos

1. Em modelos gratuitos hospedados, verificar retenção, logging e uso de prompts antes de enviar código.
2. Auto Free do Kilo pode rotear para provedores que registram prompts e outputs para melhoria; usar apenas em repositórios públicos ou conteúdo não confidencial.
3. Para código privado/confidencial, preferir modelo local ou provedor com termos de privacidade aprovados.
4. Nunca inserir segredos, tokens, senhas, certificados ou dados pessoais nos prompts.

### Protocolo de oferta para todo projeto futuro

Ao iniciar um projeto novo (ou iniciar trabalho em um projeto ainda sem equipe aprovada), antes de editar arquivos, apresentar ao usuário uma proposta curta com:
- agentes genuinamente gratuitos primeiro;
- agentes com plano gratuito/cota limitada em seção separada;
- agentes pagos/créditos em seção separada, sem misturar com gratuitos;
- capacidade, limite conhecido ou "não publicado", requisito de instalação/conta e ressalva de privacidade;
- divisão de lotes sem sobreposição de arquivos e plano de fallback quando uma cota acabar.

Perguntar explicitamente: **"Quer que eu utilize estes agentes neste projeto? Sim ou não?"** Só ativar/conectar/iniciar os agentes externos após aprovação. O usuário aceita limites de uso gratuitos e prefere aproveitar as cotas disponíveis, alternando agentes quando necessário. Não perguntar novamente no Lyravoxen: sua equipe está aprovada para esta etapa.

### Fontes oficiais para revalidar antes de cada projeto

- GitHub Copilot plans: https://docs.github.com/en/copilot/get-started/plans
- Google Antigravity CLI transition: https://developers.googleblog.com/an-important-update-transitioning-gemini-cli-to-antigravity-cli/
- Kilo free usage: https://kilo.ai/docs/getting-started/using-kilo-for-free
- Kilo cost and limits: https://kilo.ai/docs/getting-started/rate-limits-and-costs
- OpenCode free models: https://opencode.ai/docs/models
- OpenCode Zen: https://opencode.ai/docs/zen
- Cline pricing: https://cline.bot/pricing
- Aider free/local model support: https://aider.chat/docs/llms.html
- Jules limits and shutdown: https://jules.google/docs/usage-limits e https://jules.google/docs/changelog/2026-10-29

As condições comerciais e quotas mudam; confirmar nas páginas oficiais no início de cada projeto.

## Modelo de divisão de trabalho reutilizável

1. Um agente implementador por conjunto exclusivo de arquivos.
2. Um auditor read-only independente em outra área do código.
3. Um revisor de diff que não implementa nem aprova automaticamente.
4. CI central como gate obrigatório, com execução terminal antes do próximo push.
5. Um único responsável pela integração/push por branch; proibir dois agentes editarem os mesmos arquivos simultaneamente.
6. Toda tarefa deve retornar repositório, branch, SHA-base, arquivos alterados, diff, comandos, resultados e limitações.
7. Distinguir explicitamente: auditoria, patch local, commit, push, CI aprovada e validação funcional real.
8. Não considerar fixtures, mocks, compilação ou CI como evidência de desempenho/qualidade no mundo real.

## Prompt-base reutilizável

> Leia primeiro as instruções e os registros de continuidade do projeto. Trabalhe somente no repositório, branch e escopo explicitamente atribuídos. Não altere branches protegidas, arquivos fora do escopo, nem faça push concorrente. Antes de editar, confirme SHA-base e procure implementação existente para evitar duplicação. Faça alterações pequenas, execute testes específicos e informe exatamente o que foi executado. Entregue diff, arquivos, comandos, saídas, limitações e SHA. Diferencie patch local de commit/push/CI. Não invente métricas, evidências ou testes reais. Aguarde a CI terminal antes de iniciar o próximo lote.

## Métricas e economia de tempo

Não há linha de base de horas humanas, tempo de execução acumulado, taxa de retrabalho ou experimento comparativo para calcular economia de tempo. Portanto, não publicar percentual de economia ou progresso atribuído a agentes. Para projetos futuros, registrar por tarefa: tempo humano estimado sem agente, tempo de agente, tempo humano de revisão, retrabalho e resultado integrado; só então calcular economia líquida.
