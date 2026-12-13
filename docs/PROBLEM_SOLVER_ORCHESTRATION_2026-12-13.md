# Lyravoxen Problem-Solver — protocolo de desbloqueio proativo

## Objetivo
Detectar e classificar obstáculos relevantes (CI, regressão, dependência, licença/corpus, runtime/trust, hardware ou aceite) e conduzir uma trilha com evidência, alternativas pesquisadas, teste de causa-raiz e próxima ação. O mecanismo não ignora direitos, credenciais, hardware ou políticas fail-closed.

## Equipe e responsabilidades
1. CI Observer (GitHub Actions): registra build Principal, SHA, jobs, steps e artefatos; publica checkpoint idempotente em #162 e JSON como artifact.
2. Failure Investigator (Railway/OpenHands): recebe tarefas isoladas com SHA/fingerprint, reproduz problemas e identifica causas.
3. Public Tech Scout (Railway/GitHub/web): pesquisa docs oficiais, repositórios, versões, codecs, runtimes e datasets; compara licença, idioma, formato, acesso e compatibilidade.
4. Integration Engineer (único escritor da branch): aplica a menor mudança reversível, valida diff e não publica durante CI ativa.
5. Evidence Gatekeeper: rejeita alegações sem prova e mantém os marcos 6–9 independentes.

O ambiente Railway fornece Cloud Agent com Claude Sonnet 5.5. A automação reutilizável “Lyravoxen — equipe de soluções Principal-first” está ativa com acesso FULL. Tarefas devem ser isoladas/deduplicadas; apenas um agente integrador pode publicar na branch. Registrar run/task/session ID e resultados reais.

## Fluxo
- A cada build Principal, o job problem-solver-checkpoint coleta run, jobs/steps e artefatos, publicando comentário idempotente na issue #162.
- Em falha, baixa logs apenas dos jobs falhos (máximo 3 jobs, 8 MiB/job), filtra linhas diagnósticas e redige possíveis segredos e query strings assinadas.
- Classifica permissão/autenticação, recursos, timeout/cancelamento, rede/dependência, compilação, regressão ou desconhecido.
- Calcula fingerprint por run/attempt/SHA/steps e consulta issues públicas somente por códigos CSxxxx, MSBxxxx, NUxxxx, NETSDKxxxx e TSxxxx. Referências são pistas; patches externos nunca são aplicados automaticamente.
- O relatório JSON é artifact do mesmo run. O reporter não altera código de produção.
- A automação a cada 30 minutos na janela 02:00–11:00 BRT verifica novos checkpoints, issue #162, HEAD, Actions e barreiras. Usa Railway/GitHub para tarefas independentes e agentes quando a quota permitir.
- Após run terminal, registrar em RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e issue #162.

## Proteções
- Branch autorizada: feature/ai-sync-original-left. Não tocar main, Equipe, Android/APK/DeX, layouts, XAML, player, scheduler, timeline/cues ou projeção sem autorização.
- Nunca usar dark web, vazamentos, scraping protegido, credenciais alheias ou modelos sem licença.
- Áudio privado e CC-NC não entram no GitHub. CC BY-NC só para pesquisa interna não comercial com atribuição; não embutir no app/installer nem usar comercialmente sem direitos adicionais.
- Dropbox é fonte opcional para consultar arquivos próprios, nunca dependência do produto.
- Não alterar os gates: 6/9 corpus PT-BR autorizado + dupla anotação cega + adjudicação + execução real; 7/9 holdout/calibração; 8/9 hardware físico Intel i5/Xeon; 9/9 Principal/Holyrics com aceite humano.
- CI, fixtures, mocks, corpus sintético, transcrição de fala ou stems parciais não são sincronismo musical concluído.
- Se a barreira exigir titular, anotadores, trust anchor do host, computador físico ou aceite humano, preparar instrumentação e registrar requisito; não simular evidência.

## Implementação
Reporter: tools/solution-scout/record_ci_checkpoint.py
Testes: tests/solution_scout_tests.py
Workflow: .github/workflows/windows-build.yml
Issue: https://github.com/jabesguitar/Lyravoxen/issues/162

O reporter é observabilidade/triagem de CI. A automação de engenharia continua a investigação/correção; o reporter não substitui o agente nem declara gates funcionais aprovados.


## Primeiro ciclo do checkpoint (13/12/2026)
- Build #3960 / run `49067005223` terminou SUCCESS 7/7 jobs, incluindo o job `problem-solver-checkpoint`.
- Reporter gerou JSON artifact `Lyravoxen-Principal-CI-Checkpoint` (id `16657065119`) e publicou comentário id `7666039975` em #162; a reconciliação terminal id `7666059747` registrou o SUCCESS posterior do próprio reporter.
- O JSON foi capturado enquanto o próprio job rodava e, corretamente, registrou-se `in_progress` no instante de coleta; a conclusão terminal foi checada após a execução terminar.
- Não houve falhas, fingerprint `2f54ec85ce502d602d99`, problem_class `none`.
- Os três artefatos Principal Windows foram publicados: x64 id `16656830300`, portable id `16656088051`, installer id `16657210040`.
- O checkpoint não é evidência acústica nem calibração/hardware/Holyrics.


## Hardening cycle 2 — redaction, classification and recurrence — 13/12/2026

- A auditoria read-only identificou dois riscos prioritários: o redactor não consumia valores entre aspas nem cabeçalhos Authorization completos; a classificação por ordem de palavras-chave podia classificar um erro CS1503 como timeout quando ambos apareciam no log.
- Correção aplicada em \`record_ci_checkpoint.py\`: redaction de Authorization/Bearer, segredos entre aspas, GitHub tokens, JWT e query strings assinadas; códigos de compilador/dependência explícitos têm prioridade sobre timeout genérico.
- O relatório agora distingue fingerprint idempotente por execução de uma assinatura estável de falha para reconhecer recorrência entre runs, e informa confiança da classificação.
- A busca de issues por código foi limitada ao repositório Lyravoxen para reduzir falsos positivos globais.
- Testes novos: Authorization e senha com espaços, JWT, prioridade CS+timeout, assinatura estável.
- Nenhuma ação automática reexecuta jobs ou altera código. O reporter continua limitado a leitura, comentário e artefato; a equipe Railway investiga e o integrador único decide/aplica correções.
- CI e fixtures continuam sem valor como evidência acústica. Marco funcional permanece 5/9.


## Auditoria independente da operação — 13/12/2026

Quatro Cloud Agents Claude Sonnet 5.5 foram executados em tarefas isoladas read-only:
- continuity-auditor: encontrou lacunas no registro de #3958, #3955/#3956 e conflito sobre o patch Qwen 13/13; recomendou ledger append-only e reconciliação por API.
- audio-benchmark-auditor: confirmou que não há consumidor de produção do contrato ground truth para comparar candidatos de transferência; recomendou 14B.3, serviço diagnóstico com cobertura/omissões/extras/P50/P95/máximo/drift.
- trust-security-auditor: confirmou trust fail-closed e ausência de caller de produção, signer/anchor e runtime mVocalToolkit legítimos; identificou separação de papéis de chave e canonicalização JSON como melhorias seguras.
- test-regression-auditor: identificou vazamento potencial de segredos em Authorization e valores entre aspas e prioridade incorreta de CS1503 vs timeout. Correção publicada no commit \`b2f35a54\`, em validação #3961.

O mecanismo não executa comandos arbitrários nem aplica patches de terceiros. Um único integrador publica mudanças; auditores não escrevem. A tentativa de iniciar agente implementador 14B.3 falhou antes de gerar sessão utilizável; a implementação permanece pendente e não é declarada como feita.



## Entrega 14B.3 — avaliador diagnóstico de transferência — 13/12/2026

Commit: \`c490676e86d8e7e7cb74e3c72e319c4884557538\`.
- Novo serviço \`VocalInstrumentalTransferEvaluator\` compara \`AcousticAnchorCandidateEvent\` unsigned com a anotação adjudicada obtida por \`VocalInstrumentalGroundTruthLoader\`.
- Revalida os três artefatos com \`VocalInstrumentalGroundTruthContract.Validate\`; exige os dois anotadores independentes e o adjudicador.
- Faz matching 1:1 por \`SectionId\`/\`OccurrenceId\` e tolerância de tempo de origem configurável.
- Calcula cobertura, omissões, extras, P50, P95, máximo e drift assinado em ms/min, global e por ocorrência.
- Report permanece \`DiagnosticOnly\`, \`RequiresHumanReview\`, \`CanApplyAutomatically=false\`, \`IsAcousticAcceptanceEvidence=false\`; não chama mapper nem cria WordCue.
- Fixtures são sintéticas e rotuladas; não provam alinhamento acústico real.
- Windows build #3962 / run \`49068817765\` foi iniciado para compilar e testar a mudança; aguardar conclusão terminal.
- Nenhum agente novo foi iniciado após HTTP 402 (usage limit). O integrador realizou a implementação diretamente.


## Reconciliação terminal #3961 — 13/12/2026
- Run `49068278205` terminou SUCCESS 7/7 jobs; SHA de código `b2f35a54b13854a8a560bb13430a49c43df6f13c`.
- Artefatos: Windows x64 `16657087549`, portable `16656943128`, installer `16657351564`, checkpoint JSON `16656124999`.
- JSON colhido durante execução registra checkpoint próprio como in_progress; API posterior confirmou sucesso. Issue #162 comentário terminal `7666245634`.
- O hardening validado melhora redaction de segredos e classificação de erros; o mecanismo continua não aplicando patches externos automaticamente.
- Build/CI não é evidência de sincronismo musical, holdout, hardware nem aceite Holyrics.

## Hardening cycle 3 — coleta de logs reais — 13/12/2026

- No run #3962, o checkpoint reporter classificou genericamente como regression_test o passo \`Test offline media service\`, embora o log contivesse \`CS0173\` na compilação do avaliador 14B.3.
- Causa: \`GitHub.logs()\` parava nas primeiras 12 linhas correspondentes e \`build_report()\` cortava novamente em 12; também limitava a coleta aos três primeiros jobs e silenciava falhas HTTP/ZIP como lista vazia.
- Correção preparada: coletor de ZIP limitado a 40 linhas, prioridade a \`##[error]\`, CS/MSB/NETSDK/NU, Traceback/Exception/AssertionError; preserva diagnósticos secundários, registra HTTP status e arquivo ZIP inválido, consulta até 10 jobs falhos.
- Testes novos simulam log ZIP com 24 linhas genéricas antes de CS0173, ZIP inválido, limite máximo e falha de permissão.
- O código 14B.3 recebeu correção explícita \`double? drift\` no commit c22a; #3963 mostrou que a compilação passou e a primeira comparação passou, mas a asserção exata das métricas falhou por igualdade de ponto flutuante. O teste agora usa tolerância numérica.
- Não executar novamente #3962. As correções do evaluator e do reporter serão validadas em um novo run após o #3963 terminal.


## Hardening cycle 4 — Actions log redirect and 14B.3 fail-closed test — 13/12/2026

- #3964's checkpoint JSON recorded \`log_fetch_http_401\`; the job already has least-privilege \`actions: read\`, so do not widen permissions blindly.
- The log endpoint returns a temporary redirect. The reporter now follows the signed HTTPS URL manually without forwarding the GitHub Authorization header, applies a 25 MiB cap, and distinguishes API 401 from signed-storage 401.
- Tests simulate the 302 redirect, assert the GitHub token is present only on the API request and absent from the signed-storage request, and distinguish a signed URL 401.
- The 14B.3 missing-adjudicator fixture originally expected the wrong reason. The loader correctly returns \`IsSuccess=false\` first; the revised test verifies that rejection and separately simulates a false-success result to prove the evaluator independently revalidates the contract.
- No permission scope is expanded beyond \`actions: read\`; no 403/401 is bypassed.
