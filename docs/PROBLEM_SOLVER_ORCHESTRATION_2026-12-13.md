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
- A automação horária verifica novos checkpoints, issue #162, HEAD, Actions e barreiras. Usa Railway/GitHub para tarefas independentes e agentes quando a quota permitir.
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
