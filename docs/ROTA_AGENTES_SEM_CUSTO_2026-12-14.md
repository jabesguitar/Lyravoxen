## Checkpoint #4129 e caminho crítico B — 15/12/2026
- #4129 SUCCESS 7/7, SHA b02a2a71f11c1675ddec0398e34147a4392729fc, run 49589925549. Artefatos ativos: x64 16903354700, portátil 16903632997, instalador 16905178153, checkpoint 16903428394.
- Prova A concluída: Basic Pitch human vocal diagnostic #2 run 49589925343, job 152704192732 SUCCESS. Log confirma regressão de newline, predict vocadito_10 e vocadito_14 e PASS de duas gravações humanas → CSV neural → adaptador C# existente. Artefato 16903173889 ativo; métricas internas não extraídas. Não comprova precisão de letra ou par instrumental.
- Próximo experimento B: novo workflow Basic Pitch public vocal instrumental diagnostic reutiliza indexador JaCRC (somente novas gravações CC BY 4.0), HTTP Range com orçamento 64 MiB e seleção determinística de um par por tamanho, recusa download integral/arquivos sem licença verificada. Reutiliza modelo ONNX validado e matcher FFT/Basic Pitch existente; compara mesmo trecho, registra abstenção, score e tempo, não presume relógio comum. CI pendente; suporte HTTP Range e acesso aos WAVs não confirmados. Chinês e jinghu, não PT-BR nem playback integral; sem ground truth, não promove 6/9.
- Protocolo V3: priorizar prova B em vez de novo polimento do matcher. Marco 5/9 até corpus PT-BR, anotação/adjudicação e trust legítimo. Sem custo adicional, sem reativar BenchmarkRunner nem alterar UI/Ajuda/Remoto, trust/cues, main/Equipe/Android/APK/DeX.

## Registro de agentes e despacho — 15/12/2026
- ChatGPT: engenharia e publicação via GitHub; não executa entre mensagens. GitHub Actions: executor confirmado, #4129 e diagnóstico neural #2 concluídos. CodeRabbit: revisão PR #171 confirmada; acionamento por comentário, sem contratação.
- OpenCode: branch candidate/opencode-night HEAD 8fda0bd76a1a0063845aab3b8de65d410eac866e na consulta; reconhecimento estrutural. Franquia esgotada na última captura, reset informado 14h30. Mistral Vibe: runtime/benchmark, cinco commits relatados na sessão, sem branch remota localizada. Freebuff: inspeção Basic Pitch/benchmark em execução na última captura, publicação não verificada. Kilo: Auto Free, auditoria instrumental, workspace local autenticado; solicitações de permissão na última captura, sem branch remota localizada.
- Copilot: reserva, branch histórica candidate/copilot-acoustic-6of9; Codex: candidatos históricos candidate/codex-chroma-path e candidate/codex-whisperx-jitter, sessão atual não confirmada. Antigravity/Cline: auxiliares catalogados, sem execução atual confirmada. Hoplite: autorização falhou, não contar como ativo. Jules: somente leitura até encerramento. Railway/OpenHands: suspensos por franquia/custo; não disparar. Superpowers e Context7 instalados, são metodologia/documentação, não agentes autônomos.
- Novas rotas pesquisadas: OpenCode GitHub App https://github.com/apps/opencode-agent e https://opencode.ai/docs/github/ (issue comments /opencode; exige workflow e provider/modelo autorizado, custo/quotas a validar); IssueClaw https://github.com/Free-AI-Things/issueclaw (Actions + chave OpenRouter, não instalado); Gitoodo https://gitoodo.com/ (orquestra agente local existente, instalação/execução necessária). Não instalar nem ativar sem validar permissões, versões, custo zero e escopo. Nenhuma destas novas rotas foi executada. Não prometer 24h ou acesso direto a sessões locais.
- Distribuição P0: ChatGPT/CI prova B; Mistral publicar runtime já implementado sem duplicação; Freebuff benchmark e comparação; Kilo correções de gargalos com teste; OpenCode reconhecimento estrutural e prospecção de corpus elegível ao retomar; CodeRabbit revisão. Em cada retomada conferir SHA, run, entregas remotas e estado real, não somar sessões como resultados.

# Rota operacional de assistentes sem custo — 14/12/2026

## Checkpoint terminal #4097 — 14/12/2026
- SUCCESS confirmado no run 49407407342 / produto 2493b3e19bd427b47e21caa365514e24e10e2472, todos os jobs concluídos. FlaUI 152077298140: PASS Whisper NoAVX e português nativo; PASS published PCM sintético → extrator Windows real → DTW → 4 âncoras não assinadas, max_error_ms=0.0, sem promoção de timeline; WPF iniciou. Artefatos não expirados: instalador 16817096973, portátil 16816097134, x64 16815244589, checkpoint 16815654765. Não é prova de canto humano ou teste físico.
- Candidato 22d779c1db5a6e80a5ba647acc94773b6ad8b351, dois commits sobre base verde sem divergência, integra bloqueio do relógio online durante retomada, status no remoto e Ajuda, e classificação diagnóstica do runner (exit 5 para medição insuficiente). Revisão textual feita; CI e compilação do runner ainda pendentes. Nenhuma autorização para alterar workflow pausado do runner.
- Operador autorizou Railway, exclusivamente alternativas sem custo. Conector Railway funcional, projeto Lyravoxen Night Engineering encontrado. Limite de agentes US$ 5 atingido, uso de agentes US$ 5,01, conta trial; Railway confirma que não há faturamento em plano pago nesta conta. Duas automações existentes desativadas. Execuções anteriores falharam com HTTP 402 e falta de escrita GitHub. Não aumentar limites, ativar automações ou iniciar novas tarefas pagas. Não divulgar credenciais. Agente externo não despachado nesta sessão.
- GitHub público e runners padrão gratuitos conforme documentação oficial. Antigravity Individual gratuito com cota semanal é alternativa a verificar na conta/app; Aider + modelo local sem chamada paga é alternativa dependente de hardware. Não confundir instalação com execução real. Detalhes e três tarefas independentes em docs/ROTA_AGENTES_SEM_CUSTO_2026-12-14.md.
- Gmail conectado: rascunho acadêmico para fonUFAL criado, não enviado; sem contratação. A dependência de corpus/consentimento/anotação permanece.
- Marco funcional 5/9; preparar 6/9 sem inventar evidência. Sem main/Equipe/Android/APK/DeX, despesas ou agendamentos.


## Prioridade e disponibilidade
| Recurso | Situação | Próxima ação |
|---|---|---|
| ChatGPT + GitHub | escrita confirmada; integração manual sob lease | integrar candidato aprovado na revisão e usar CI |
| GitHub Actions | repositório público; runners padrão sem cobrança de minutos | reutilizar fluxo existente, não gerar builds vazios; conferir retenção e armazenamento |
| Railway | conectado; quota de agentes esgotada, automações desligadas | não disparar; aproveitar somente leitura e resultados recuperáveis sem acordar VMs |
| Google Antigravity Individual | plano $0/mês, cota semanal, agentes paralelos; acesso específico não confirmado | operador pode abrir app, entrar na conta pessoal e usar somente cota grátis; não fornecer chave faturável |
| Copilot Free | créditos limitados; não assumir coding agent cloud elegível | usar só recursos efetivamente incluídos; não comprar créditos |
| Aider + Ollama local | sem API paga com modelo realmente local; compatibilidade e RAM/CPU por confirmar | executar apenas em máquina adequada e fora do playback; sem instalar no host sem consentimento |
 
Fontes verificadas: https://docs.github.com/en/actions/how-tos/write-workflows/choose-where-workflows-run/choose-the-runner-for-a-job ; https://antigravity.google/pricing/ ; https://developers.google.com/gemini-code-assist/docs/deprecations/code-assist-individuals ; https://github.com/features/copilot/plans ; https://aider.chat/docs/llms/ollama.html . A antiga autenticação pessoal do Gemini CLI/Code Assist não é rota atual (descontinuação em 18/06/2026).

## Pacote de despacho independente (não executado)
Todos devem ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e estado atual; fixar SHA remoto antes de trabalhar. Não modificar main, Equipe, Android, DeX, custos, workflows ou segredos; sem push direto. Entregar diff recuperável, testes e código de saída, ou diagnóstico reproduzível. Nenhum agente pode promover gate.

1. Auditor acústico: localizar fontes PT-BR de pares vocal/instrumental reais com licença explícita de gravação e composição/letra, consentimento, anotações e holdout. Entregar matriz fonte/direitos/idioma/pares/acesso e citar evidência; não baixar mídia sem autorização.
2. Auditor de reprodução: revisar MainWindow.MediaFailover.cs e relógio de retomada para cancelamento, sessões obsoletas e dupla saída de áudio. Entregar teste reproduzível e patch isolado se necessário; não modificar motor acústico.
3. Auditor de desempenho: revisar runner existente e caminho de telemetria; proposta para medir latência P95, RTF e RAM/CPU em i5/Xeon sem depender de plano pago; preservar classificação diagnóstica e trust. Não implementar segundo runner.

Integração única pelo responsável GitHub. Somente considerar tarefas executadas com ID real e evidência. Não ativar custos ou horários. 
