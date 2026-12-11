# Registro reutilizável de agentes e engenharia assistida

Atualizado em 11/12/2026. Este arquivo é um inventário factual, não uma garantia de disponibilidade futura. Antes de reutilizar, conferir conexão, permissões, limites de uso e política do projeto de destino.

## Agente efetivamente utilizado

### Claude Sonnet 5.5 — Railway Cloud Agent / OpenHands
- Provedor/modelo confirmado no histórico: Claude Sonnet 5.5.
- Ambiente: Railway project `Lyravoxen Night Engineering`, serviço OpenHands.
- Histórico consultado: 22 tarefas, 16 concluídas e 6 falhas; 0 em execução no instante da consulta.
- Tipos de trabalho realizados: auditorias read-only de 14A/14B/14C/14D/14E, análises de integração WhisperX, patches locais para validador de corpus, benchmark e alinhamento, além de uma publicação do lote 14C.5.
- Publicação comprovada: commit `5f3f3e4e` em `feature/ai-sync-original-left`. Outras entregas que ficaram em workspaces locais não são código integrado.
- Limitações verificadas: houve falhas por limite de uso `402 Payment Required`; em outras tarefas a leitura Git funcionou, mas o push foi recusado por falta de credencial/permissão. Não repetir tentativas pagas quando o limite estiver esgotado.
- OpenHands identifica o ambiente/serviço de execução, não um modelo adicional.

## Ferramentas candidatas para outros projetos

Estas ferramentas constavam da matriz de aceleração, mas sua execução não foi comprovada nesta rodada. Ativar somente se a conta/projeto tiver integração e permissão disponíveis.

| Ferramenta | Uso recomendado | Estado factual nesta rodada |
|---|---|---|
| GitHub Copilot / Copilot CLI | implementação assistida, explicação e testes no repositório | candidata; não confirmado executando |
| Gemini CLI | auditoria independente e segunda opinião técnica | candidata; não confirmado executando |
| Aider | patches focados e alterações delimitadas por arquivo | candidata; não confirmado executando |
| Cline | execução de tarefas de engenharia com ferramentas locais | candidata; não confirmado executando |
| Roo Code | implementação e coordenação de tarefas delimitadas | candidata; não confirmado executando |
| CodeRabbit | revisão independente de PR/diff | candidata; não confirmado executando |
| Qodo | testes direcionados, qualidade e revisão | candidata; não confirmado executando |
| Jules | tarefas autônomas isoladas e propostas de patch | candidata; não confirmado executando |
| Kilo Code | implementação assistida em escopo isolado | candidata; não confirmado executando |

GitHub Actions é o sistema de CI e não deve ser listado como agente de programação.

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
