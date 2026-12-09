# Política de autonomia segura e avanço contínuo — Lyravoxen
> Protocolo obrigatório: ler [AGENTS.md](../AGENTS.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md) e [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md) antes de qualquer execução.

**Status:** política aprovada pelo usuário em 09/12/2026; configuração do agente autônomo ainda pendente. Este documento registra limites e critérios, não afirma que a automação já está ativa.

## 1. Objetivo autorizado
O usuário autorizou que um agente de programação integrado ao GitHub possa analisar, implementar, testar, corrigir e avançar automaticamente os lotes previamente autorizados, sem exigir uma nova ordem manual entre cada lote. Prioridade: aumentar o volume de trabalho útil por ciclo mantendo qualidade, rastreabilidade e proteção de tudo o que já funciona.

A autonomia cobre somente a branch de desenvolvimento autorizada e os escopos/lotes aprovados. Não autoriza alterar `main`, fazer merge, publicar release estável, mudar credenciais, contratar serviços ou ampliar escopo por conta própria.

## 2. Superfícies funcionais protegidas
Tratar como superfícies de regressão crítica, preservando comportamento, configuração e disponibilidade existentes:
- engines e runtimes de IA já existentes, incluindo Whisper/WhisperX, Qwen3-ASR, Turbo-Lyrics/CTC, MFA, mVocalToolkit e serviços auxiliares;
- aba Assistente IA/abas de IA, fluxos reais de execução, diagnóstico, comparação, validação e atualização;
- seleção/prioridade/configuração dos motores, modelos, pesos, providers, cache e funcionamento offline;
- player, clock de reprodução, captura de áudio, monitoramento, cues, scheduler e projeção/Holyrics;
- sincronização manual, fallback, revisão humana, biblioteca, histórico e operação já validada;
- layouts Principal e Equipe, XAML, navegação, controle remoto, Ajuda e identidade visual aprovada;
- compatibilidade Windows x64, CPUs Intel i5/Xeon e caminhos sem aceleração disponível.

Nenhuma superfície protegida pode ser removida, substituída, desativada ou ter seu comportamento alterado por conveniência. Mudança necessária deve ser mínima, aditiva, isolada e acompanhada de justificativa técnica, testes de regressão e plano de rollback. Mudança de engine ativa, provider, pesos, runtime, licença, fallback ou comportamento do operador exige autorização explícita adicional do usuário.

## 3. Regras de isolamento e permissão
1. Branch permitida nesta retomada: `feature/ai-sync-batch-13c-current-session-guard`. Confirmar HEAD antes de cada escrita.
2. Proibido escrever em `main), fazer merge automático ou publicar release estável.
3. O agente deve usar permissões mínimas. Preferir GitHub App/token restrito à branch e operações necessárias; nunca expor tokens em logs, artefatos, prompts ou commits.
4. Não conceder acesso a secrets de produção, contas pessoais, dados de pedidos ou outros repositórios quando não forem indispensáveis.
5. Não executar código de PR/fork não confiável em workflow privilegiado. Qualquer `workflow_run` deve validar origem, branch, SHA e artefatos antes de obter permissões de escrita. Nunca combinar checkout de código não confiável com secrets/write token.
6. Fixar actions de terceiros por SHA quando aplicável, revisar dependências e manter permissões explícitas por job.
7. Agente não pode alterar seus próprios limites, permissões, branch allowlist, políticas de aprovação ou critérios de aceite.

## 4. Política de lote e volume
- Agrupar no mesmo ciclo os lotes independentes, com escopo compatível, testes e arquivos sem conflito; manter sublotes dependentes em ordem topológica.
- Fazer commits pequenos e lógicos; evitar um commit gigante que dificulte localizar regressões.
- Preparar análise, diff, testes e lotes independentes enquanto uma CI obrigatória está em execução, mas não fazer push que cancele ou invalide essa CI.
- Não iniciar código dependente antes de seu contrato/pré-requisito estar validado.
- Depois de CI terminal SUCCESS, registrar evidências e disparar o próximo grupo elegível automaticamente.
- Em falha, parar somente os lotes dependentes, obter logs, reproduzir e corrigir a causa comprovada. Lotes realmente independentes podem continuar se não compartilharem risco, arquivos ou pré-requisitos.
- Limitar tentativas automáticas por falha; após tentativas sem progresso ou causa incerta, congelar a sequência afetada e emitir relatório, sem relaxar testes.
- Não confundir quantidade de commits, linhas ou builds com progresso funcional. Priorizar lotes que conectem o fluxo real do produto, e não somente contratos/fixtures repetidos.

## 5. Gates obrigatórios por lote
Cada lote deve declarar: hipótese/objetivo, estado atual, comportamento protegido, arquivos permitidos/proibidos, dependências, risco, testes, critério de aceite e rollback.

Ordem de verificação:
1. revisão do diff e allowlist de arquivos;
2. testes unitários/contratuais e testes de regressão dos caminhos antigos;
3. testes de integração e de worker aplicáveis;
4. build Windows e testes de timeline;
5. validação de artefatos e proveniência;
6. teste real específico da funcionalidade, quando aplicável;
7. registro de commit, CI, jobs, logs, artefatos, limitações e próxima etapa.

Uma CI verde prova somente os testes executados. Fixtures sintéticas não provam qualidade musical real. Smoke de Qwen3 chat não prova Qwen3-ASR. Não marcar como pronto um engine que não iniciou/inferiu com modelo real.

## 6. Gates especiais de sincronização musical
- Até validação acústica independente, manter candidate/shadow, NeedsReview/Abstain e `CanProject=false`.
- Nunca liberar cue para projeção somente por similaridade cromática, contrato válido, fixture sintética ou score de engine isolado.
- Exigir áudio autorizado com hash, letra/revisão identificada, versão de modelo, proveniência, recibo de execução, alinhamento e ground truth humano.
- Medir cobertura, CER/WER quando aplicável, falsos positivos/omissões/extras, início/fim de palavra, mediana/P95/máximo, drift, repetições, abstenção, CPU/RAM/latência.
- Corpus PT-BR/gospel deve ter direitos/autorização e anotações independentes com adjudicação.
- Teste físico de player/clock/Holyrics é gate separado do CI.
- Manter progresso funcional oficial em 92/100 até que os gates acústicos e físicos definidos no registro sejam comprovados. Não arredondar nem estimar.

## 7. Orquestração contínua no GitHub
O mecanismo deve executar uma máquina de estados persistente:
`QUEUED → PREFLIGHT → IMPLEMENTING → TESTING → CI_WAIT → REVIEW → ACCEPTED → NEXT_BATCH`.
Estados alternativos: `RETRYING`, `BLOCKED`, `ABORTED`.

Requisitos:
- fila de lotes persistente e versionada no repositório;
- leitura dos documentos de continuidade e da branch/HEAD antes de cada lote;
- gatilho de conclusão de CI e verificação de SHA exato, branch, jobs obrigatórios e artefatos;
- lock para impedir dois agentes de escreverem na mesma branch ao mesmo tempo;
- idempotência para não repetir commits/lotes já aceitos;
- fila com dependências, tentativas máximas e pausa por falha;
- logs e relatórios sem segredos;
- checkpoints cronológicos após cada marco;
- mecanismo de cancelamento e pausa manual;
- orçamento/limite de minutos e de chamadas do agente.

A implementação não deve depender de uma cadeia longa de workflows `workflow_run`; usar orquestração persistente/um controlador que verifique a fila, respeitando os limites de encadeamento do GitHub Actions. Concurrency não pode cancelar silenciosamente uma CI necessária; revisar `cancel-in-progress` e fila antes de alterar o workflow.

## 8. Limites operacionais e custos
A execução autônoma pode consumir minutos do GitHub Actions, armazenamento de artefatos e créditos/custos do provedor do agente. Antes de habilitar o agente, identificar provedor, modelo, cobrança, quotas, retenção e permissões. Não criar segredo, ativar serviço pago, aceitar termos, alterar billing ou contratar plano automaticamente. Se faltar credencial ou autorização de cobrança, deixar a configuração pendente e reportar exatamente o que falta.

## 9. Condições de parada segura
Parar a sequência afetada quando houver:
- alteração fora da branch/allowlist;
- tentativa de tocar em superfície protegida sem autorização;
- falha persistente ou não reproduzível;
- testes removidos/enfraquecidos para obter verde;
- divergência de SHA, proveniência ou artefatos;
- acesso inesperado a segredo/dado pessoal;
- risco de custo sem limite;
- dúvida sobre licença, direito de uso ou segurança;
- qualquer possibilidade de liberar sincronização/projeção sem os gates acústicos/físicos.

## 10. Critério de ativação
A autonomia só será declarada **ATIVA** depois que:
1. o agente/provedor e as credenciais forem configurados com permissão mínima;
2. workflow/orquestrador e fila persistente estiverem versionados na branch autorizada;
3. o mecanismo passar teste de dry-run sem escrita;
4. uma sequência piloto de pelo menos dois lotes independentes executar automaticamente, esperar CI terminal, registrar resultados e avançar sem intervenção manual;
5. uma falha simulada demonstrar pausa, diagnóstico e não avanço indevido;
6. for comprovado que `main` e as superfícies protegidas não foram alteradas.

Até então, status é **POLÍTICA REGISTRADA / AUTOMAÇÃO NÃO ATIVADA**.

## 11. Próxima sequência funcional já autorizada
Manter a sequência técnica previamente registrada: concluir 14G.10 e sua CI; então avançar 14H, 14I, 14J, 14E e 14K conforme dependências, sem afirmar que lotes não executados foram concluídos. Priorizar integração com playback real e engines efetivamente executadas, sem pular corpus e validação física.
