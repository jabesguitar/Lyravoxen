# COMANDO DE ACELERAÇÃO CONTÍNUA — LYRAVOXEN NIGHT ENGINEERING
Atualizado em 2026-12-11 | Horário local: America/Maceio (UTC-03:00)

Este documento define o comportamento esperado da automação externa. Não cria por si só um agendamento nem mantém o ChatGPT trabalhando após o término da sessão.

## Entrada obrigatória
- Ler docs/RETOMADA_NOTURNA_2026-12-11.md antes de qualquer ação.
- Reconhecer Windows build #3615, run 48706888085, commit a728784abf1a078f903dc6621b5fd5470f0fcd97 na branch feature/ai-sync-original-left como último ponto de controle verificado na criação deste arquivo.
- Detectar commits/execuções posteriores e sempre prevalecer o estado atual do GitHub sobre este snapshot.
- Consultar requisitos e logs existentes; não reiniciar o projeto.

## Janela solicitada
- De segunda a domingo, 01:30–11:00, timezone IANA America/Maceio.
- Esta janela precisa ser configurada e confirmada no scheduler. Não assumir UTC nem horário do servidor.
- Iniciar apenas se backend OpenHands estiver autenticado e Connected.
- Impedir sobreposição entre execuções.
- Não iniciar nova tarefa às 11:00 ou depois.
- A execução fica limitada à janela e aos limites de custo/tempo do scheduler.

## Execução em lotes
- Operação sequencial: no máximo 1 agente modificando código por vez e 1 workflow CI ativo por branch; aguardar resultado antes do próximo lote.
- Priorizar tarefas independentes apenas quando não tocarem os mesmos arquivos, branches ou recursos.
- A fila deve ser construída dinamicamente depois da reconciliação do histórico; não repetir lotes já aceitos.
- Plano inicial: preflight e inventário; diagnóstico de alinhamento; 14A; 14B; 14C; 14D; 14E; regressão; validação com áudio autorizado; portabilidade seletiva Equipe -> Principal; documentação.
- Não tratar essa lista como garantia de que cada lote está aberto. Conferir cada dependência, resultado e commit antes de executá-lo.
- Não gerar commits vazios, alterações artificiais ou testes sem valor apenas para aumentar quantidade de execuções.
- Depois de cada lote: testar, examinar diff, executar CI necessário, registrar resultado e só então enfileirar o seguinte.
- Em falha: uma correção focada e uma nova execução. Se falhar novamente, parar a cadeia daquele item, coletar logs e abrir diagnóstico. Não criar loop infinito.
- Em regressão crítica, vazamento de segredo, alteração de main ou cruzamento de layouts: interromper imediatamente a fila.

## Estimativas iniciais para dimensionamento (não são SLA nem médias históricas)
| Tipo | Reserva provisória |
|---|---:|
| CI Windows build + testes automatizados | 5–15 min |
| Teste unitário/local focado | 1–5 min |
| Worker/integrado com áudio | 5–20+ min |
| Validação acústica humana com gravações reais | 15–45+ min |
| Diagnóstico e correção | variável |

As reservas acima são hipóteses de planejamento, não tempos medidos da aplicação. Medir de verdade:
- started_at_utc, completed_at_utc, elapsed_seconds;
- branch, commit SHA, lote e tipo de teste;
- resultado, quantidade de tentativas e link de logs.
Calcular mediana e média separadamente para CI, unitário, integração e validação acústica somente depois de pelo menos 5 amostras comparáveis de cada classe. Não estimar quantos lotes cabem na janela sem essa série.

## Metas técnicas e critérios de qualidade
- Alinhamento de letra com áudio/playback instrumental usando evidências acústicas reais.
- Transferência de referência vocal para instrumental por âncoras temporais e mecanismos robustos a drift, pausas e variação de andamento.
- Dados de teste apenas autorizados/licenciados.
- Exigir relatório com offset, drift, mediana, P95, máximo, segmentos rejeitados/ambíguos e cobertura de alinhamento, quando tecnicamente aplicável.
- Separar resultado sintético, teste automatizado, integração e gravação real.
- CI verde significa somente que as etapas de CI passaram; não é prova de sync real.
- Não concluir funcionalidade sem critérios de aceitação explícitos e revisão da evidência.

## Proteções de Git
- Não alterar main. Não abrir PR/merge para main como parte desta automação.
- Trabalhar apenas em feature/ai-sync-equipe-right e feature/ai-sync-original-left, conferindo branch antes de cada alteração.
- Não mesclar estilos/layouts nem transplantar alterações em bloco.
- Fazer primeiro a validação Equipe quando aplicável; depois portar seletivamente para Principal, com revisão de diferenças.
- Preservar alterações existentes e não reescrever histórico compartilhado.
- Antes do commit, revisar git diff e arquivos tocados; depois registrar SHA e run.

## Atualização de continuidade obrigatória
Ao fim de cada lote:
1. adicionar uma entrada cronológica em docs/MEMORIA_CONTINUA.md (se não existir, criá-lo sem apagar histórico existente);
2. atualizar docs/RETOMADA_NOTURNA_2026-12-11.md com o checkpoint atual;
3. manter um resumo compacto de estado atual;
4. registrar pendências, falhas, soluções e próximo item.
Não substituir arquivos com histórico sem primeiro ler e preservar seu conteúdo.

## Logs
Cada execução deve registrar: objetivo; lote; branch; SHA inicial/final; arquivos modificados; testes e comandos; run ID/URL; status/conclusion; horários UTC e Maceió; duração observada; evidências reais/sintéticas; métricas; limitações; critério de aceite; próxima ação.
Nunca inventar percentual de avanço. Manter indicadores separados: implementação, CI, integração, validação acústica.

## Estado de segurança e dependências
- LOCAL_BACKEND_API_KEY nunca deve ser copiada para GitHub, arquivos de projeto, outputs, issue ou conversa.
- Backend precisa aparecer Connected no OpenHands Canvas.
- O scheduler precisa mostrar o novo agendamento ativo e timezone America/Maceio.
- Desativar a automação antiga somente depois de confirmar que a nova está importada, ativa e executou um teste mínimo.
- Se algum desses itens falhar, a automação deve registrar BLOQUEADO e aguardar ação do usuário, sem simular execução.

## Instrução de encerramento
Na conclusão da janela, parar novos lotes, concluir/registrar a tarefa em andamento de acordo com limites seguros, salvar os checkpoints e deixar a próxima ação explícita. O próximo ciclo deve continuar do último SHA validado, nunca do início.


## Atualização de horário — 2026-12-11
O arquivo de importação OpenHands mais recente foi regenerado como `openhands-lyravoxen-nightly-0140-11h.automation.json`.
- Janela solicitada: 01:40–11:00, America/Maceio.
- Cron padrão: `*/8 1-10 * * *`; o prompt aplica bloqueio antes de 01:40 e depois de 10:48.
- Último início elegível: 10:48; timeout de 360 segundos; concluir/reverter até 10:54; 10:54–11:00 somente relatório.
- Máximo teórico: 74 ocorrências elegíveis por dia, não 74 lotes concluídos.
- O arquivo está pronto para importação, mas sua ativação no OpenHands ainda depende de importação e confirmação manual. Não declarar scheduler ativo até comprovar.
