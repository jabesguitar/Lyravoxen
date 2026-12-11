# RETOMADA NOTURNA — LYRAVOXEN
Data de registro: 2026-12-11
Fuso: America/Maceio (UTC-03:00)
Status: ponto de retomada criado após a compilação Windows build #3615.

## 1. Ponto exato de retomada (verificado no GitHub)
- Repositório: https://github.com/jabesguitar/Lyravoxen
- Execução mais recente informada e consultada: https://github.com/jabesguitar/Lyravoxen/actions/runs/48706888085
- Workflow: Windows build
- Run: #3615; run_id 48706888085; status completed; conclusion success.
- Branch de origem do run: feature/ai-sync-original-left
- Commit: a728784abf1a078f903dc6621b5fd5470f0fcd97
- Mensagem: test(benchmark): fix CSV quote assertion for worker export
- Arquivo modificado: tests/Lyravoxen.OfflineTests/Program.cs
- Alteração: corrige a string esperada no teste de exportação CSV para a asserção de aspas do campo fixture,engine.
- O run começou em 2026-12-11 03:35:08Z e terminou em 03:41:58Z (00:35–00:41 no fuso UTC-03).
- Interpretação: CI Windows aprovado para esse commit. Isso NÃO comprova alinhamento acústico real, sincronismo de playback instrumental, qualidade de letras, nem validação com gravações reais.

## 2. Ordem obrigatória ao retomar
1. Ler este arquivo primeiro.
2. Ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos de continuidade/engenharia que existirem na branch e nos diretórios docs. Se algum arquivo não existir, procurar por nomes próximos e registrar claramente a ausência; não inventar conteúdo.
3. Consultar o run #3615 e a árvore atual da branch. Identificar commits posteriores antes de editar.
4. Consultar o workflow e os logs/jobs relevantes para entender se a aprovação incluiu testes funcionais ou apenas compilação/testes automatizados.
5. Continuar do commit/estado mais recente real, sem reiniciar o projeto, sem refazer lotes já concluídos e sem inventar progresso percentual.
6. Antes de cada novo lote, registrar objetivo, arquivos esperados, testes, critério de aceite e risco de regressão.
7. Ao concluir um lote, registrar commit, branch, run ID/URL, duração observada, jobs, testes efetivamente executados e resultado.
8. Atualizar este ponto de retomada e a memória cronológica no mesmo fluxo de trabalho, quando a infraestrutura de automação permitir.

## 3. Restrições invioláveis
- Nunca alterar a branch main nem fazer merge nela.
- Não alterar a versão Windows/PC de forma não intencional; as correções necessárias ao engine devem respeitar o escopo e os contratos existentes.
- Não misturar layouts ou implementações: manter feature/ai-sync-equipe-right e feature/ai-sync-original-left separadas.
- Linhas de trabalho de sincronismo autorizadas: feature/ai-sync-original-left e feature/ai-sync-equipe-right. Antes de escrever, verificar a branch efetiva e não presumir que a branch atualmente selecionada é a correta.
- Validar primeiro Equipe quando a tarefa exigir portabilidade; depois portar seletivamente para Principal/original-left, respeitando diferenças visuais e de arquitetura.
- Não tratar adapters simulados, mocks, fixtures sintéticas, testes estáticos, benchmarks, ou compilação como evidência de sincronismo musical real.
- Nunca declarar sincronismo validado sem entradas de áudio reais/autorizadas, letra de referência, alinhamento temporal acústico observável, métricas e revisão dos resultados.
- Não declarar uma funcionalidade pronta apenas porque CI verde.
- Usar gravações autorizadas pelo usuário ou devidamente licenciadas; não coletar nem baixar áudio protegido sem autorização.
- Não publicar, imprimir ou solicitar segredos. Chaves e tokens devem permanecer no Railway/ambiente seguro.

## 4. Objetivo técnico de continuidade
Prosseguir nos lotes 14A–14E (e dependências identificadas pelo estado atual), priorizando:
- alinhamento acústico real entre áudio vocal de referência e instrumental/playback;
- transferência de referência vocal para playback instrumental com âncoras temporais robustas;
- detecção de drift, pausas, repetições, introduções, pontes, finais e mudanças de andamento;
- avaliação com gravações autorizadas, não apenas áudio artificial;
- trilha de evidências reproduzível, exportação de métricas e logs;
- manter as interfaces Equipe e Principal independentes.
A sequência histórica citada nas conversas inclui lotes 14A–14E, além de 14F e subtarefas de benchmark/worker. Antes de executar, reconciliar a lista com os requisitos e o histórico Git real: não assumir que todos ainda estão pendentes nem reenviar lotes completos sem verificar.

## 5. Plano noturno solicitado — janela 01:30 a 11:00
O usuário pediu execução noturna de 01:30 até 11:00 (America/Maceio). Esta janela é requisito operacional solicitado, NÃO confirmação de agendamento ativo.
- Antes de ativar qualquer programação, conferir horário/data da máquina de automação e converter explicitamente para America/Maceio.
- Evitar duas automações concorrentes. Desativar a antiga somente depois de confirmar que a nova configuração foi importada e validada, conforme a interface de automação disponível.
- Usar fila serial: um lote por vez, sem concorrência entre alterações que disputem os mesmos arquivos/branches.
- Pre-registrar a sequência de tarefas possíveis com dependências explícitas; cada próxima tarefa só pode iniciar após a anterior encerrar, verificar o resultado e registrar estado.
- Não criar loop ilimitado de commits/CI. Limitar novas tentativas por tarefa, interromper após falhas repetidas ou sinais de regressão e abrir diagnóstico.
- Priorizar trabalho útil e auditável, não quantidade de commits.
- Parar novas submissões às 11:00; permitir que uma execução já iniciada conclua apenas se a política de automação permitir e houver limite de tempo seguro.
- Se a autenticação do OpenHands não estiver Connected, a fila não deve alegar que está operando nem executar tarefas dependentes desse backend.
- O ChatGPT não consegue garantir trabalho contínuo após o fim da sessão; a continuidade fora da sessão depende de automação externa efetivamente configurada, autenticada e testada.

## 6. Estimativas operacionais — hipóteses, não medições do projeto
Não há uma média histórica confiável calculada a partir de uma série completa de execuções nesta retomada. Usar apenas como planejamento inicial e medir novamente:
- CI Windows de compilação/testes: reservar 5–15 min por execução como faixa provisória.
- Teste unitário/local focado: 1–5 min como faixa provisória.
- Integração com worker/áudio e processamento: 5–20 min ou mais, dependendo de duração do áudio e hardware.
- Validação acústica com gravações reais, inspeção e análise de drift: 15–45 min ou mais por conjunto, dependendo dos ativos e da revisão humana.
- Diagnóstico/correção após falha: imprevisível; não forçar uma média artificial.
Após cada execução, gravar started_at, completed_at, elapsed_seconds, classe do teste, branch, commit e conclusão. Só então calcular média/mediana real (separada por classe). Não converter essas faixas em promessa de quantos lotes cabem na noite.

## 7. Fila recomendada para a automação (serial, sujeita a reconciliação)
Fase 0 — Preflight (obrigatório)
- Verificar autenticação OpenHands/backend e acesso ao repositório.
- Consultar branch heads e último commit nas duas branches autorizadas.
- Ler requisitos e logs de lotes já executados.
- Verificar execução #3615; capturar jobs e logs antes de decidir o próximo código.
- Gerar inventário de testes, ativos reais autorizados disponíveis e lacunas.

Fase 1 — Diagnóstico e planejamento do alinhamento
- 14A: inspecionar arquitetura, contratos, entradas/saídas, âncoras e critérios de alinhamento.
- 14B: validar modelo de alinhamento e transferência da referência vocal para instrumental; verificar se o áudio contém evidência suficiente.
- 14C: tratar drift, offsets, tempo variável, pausas e segmentos sem correspondência.
Fase 2 — Implementação incremental
- 14D: instrumentação/worker, telemetria, exportação e benchmarking com medições reais, sem confundir benchmark com prova funcional.
- 14E: integração ponta a ponta com gravações autorizadas, comparação de referência e instrumental, métricas e relatório de falhas.
Fase 3 — Validação e portabilidade
- Rodar testes de regressão focados e CI na branch correta.
- Validar Equipe primeiro quando couber; portar seletivamente para original-left sem copiar layout.
- Não marcar o lote como validado enquanto não houver evidência acústica real e critérios de aceitação cumpridos.
Fase 4 — Registro e próxima tarefa
- Atualizar logs, este arquivo e memória cronológica.
- Preparar a próxima tarefa na fila serial somente após revisar o resultado.
Observação: os rótulos 14A–14E são uma organização de trabalho, não autorização para reimplementar funcionalidades já existentes. Reconciliar com commits e documentos antes de iniciar.

## 8. Formato obrigatório de log por execução
Para cada lote/execução, registrar:
- lote e objetivo;
- branch e SHA inicial/final;
- arquivos alterados;
- testes executados (nomes e comandos);
- tipo de evidência: unitário, integração, benchmark, CI, áudio real autorizado;
- run_id, URL, status e conclusion;
- horários UTC e America/Maceio, elapsed_seconds;
- achados, falhas, correções, limitações e risco residual;
- critério de aceite atendido ou pendente;
- próxima tarefa concreta.
Não atribuir percentual de progresso sem inventário de requisitos e evidências verificáveis. Manter métricas de progresso separadas: código implementado, CI aprovado, integração funcional e validação acústica real.

## 9. OpenHands / Railway — dependência manual
Links informados pelo usuário:
- Railway projeto: https://railway.com/project/3f3ef7bd-5aea-40c8-a756-bee72d36752e
- OpenHands Canvas: https://openhands-production-90f7b1ee.up.railway.app/canvas
Procedimento seguro:
1. Abrir Railway > serviço OpenHands > Variables.
2. Copiar LOCAL_BACKEND_API_KEY apenas para uso local/privado; nunca colar em conversa, issue, commit, log público ou arquivo do repositório.
3. No Canvas, inserir a chave na configuração de backend/autenticação.
4. Confirmar estado literal Connected.
5. Somente então executar tarefa mínima de teste e verificar logs.
6. Importar e ativar a nova programação noturna de 01:30–11:00; confirmar explicitamente fuso horário, dias, timezone, concorrência e comando executado.
7. A desativação da programação antiga só deve ocorrer após comprovar a nova ativa.
O repositório não armazena a chave nem a configuração secreta.

## 10. Prompt de retomada para nova conversa
"Retome o Lyravoxen a partir de docs/RETOMADA_NOTURNA_2026-12-11.md na branch feature/ai-sync-original-left. A última execução verificada é Windows build #3615, run 48706888085, commit a728784abf1a078f903dc6621b5fd5470f0fcd97, concluída com sucesso. Primeiro leia este arquivo e reconcilie com AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e os documentos de requisitos existentes. Não altere main, não faça merge, mantenha feature/ai-sync-equipe-right e feature/ai-sync-original-left independentes, não recomece lotes concluídos. Continue o alinhamento acústico real e transferência da referência vocal para instrumental usando gravações autorizadas. Mocks, fixtures e CI verde não comprovam sincronismo real. Verifique a automação OpenHands/Railway e só considere a janela 01:30–11:00 ativa após Connected e execução agendada confirmados. Registre toda execução com SHA, branch, run ID, duração medida, testes e evidências. Não invente médias nem percentuais."

## 11. Status no momento da gravação
- Última CI verificada: #3615 SUCCESS.
- Última branch verificada do run: feature/ai-sync-original-left.
- Branch principal do repositório: main; protegê-la contra alterações nesta tarefa.
- Automação noturna 01:30–11:00: NÃO confirmada por esta gravação.
- OpenHands backend Connected: NÃO confirmado por esta gravação.
- Lotes 14A–14E: precisam de reconciliação com o histórico antes de execução; não afirmar que estão concluídos ou pendentes sem inspeção.
- Sincronismo acústico real: NÃO declarado validado.
