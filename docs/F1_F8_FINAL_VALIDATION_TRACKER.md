> Protocolo obrigatório: ler [AGENTS.md](../AGENTS.md), MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md antes de qualquer alteração.

# F1–F8 — Rastreador de fechamento Windows / IA musical
Data de abertura: 2026-12-08 (BRT). Origem: solicitação do usuário nesta conversa para avançar o máximo de lotes sem refazer etapas. F1–F8 são a divisão operacional aprovada pelo usuário; os identificadores técnicos N8/N9/N10 permanecem a fonte de verdade para dependências.

## Baseline confirmado (sem alteração funcional)
- Principal: run 48208451736 (#3161), SHA 84f707730d5a0f7fe551da9efcc48f3d17e87c47, cloud-worker-tests/build SUCCESS; artefatos x64 16240836454, portable 16240425663, installer 16239463380.
- Equipe: run 48208429054 (#3160), SHA defa721235c65c1ae3a64e4e9f64f4509e1e2bf5, cloud-worker-tests/build SUCCESS; artefatos x64 16239368366, portable 16238553456, installer 16239772237.
- Seis artefatos presentes; isso comprova publicação e CI, não execução física nem qualidade acústica real.
- N8.3, N9.1, N9.2 e N9.3 base já implementados: não recriar.
- Score acústico documentado 92/100, congelado até holdout e validação física.

## Status dos lotes operacionais
| Lote | Escopo | Evidência e pendência | Estado |
|---|---|---|---|
| F1 | Integridade e distribuição | 3 artefatos por branch, builds e upload gate SUCCESS; hashes documentados no roadmap | CI concluída; download/execução local não realizados |
| F2 | Instalação e hardware | Empacotamento passou; instalação limpa, atualização, i5/Xeon/NoAvx físicos não realizados | Pendente teste físico |
| F3 | IA e engines | N8.3 já existe; N8.4 lock Python completo com hashes/trust manifest, N8.5 harness ASR cantado e N8.6 licença de pesos pendentes | Parcial/bloqueado |
| F4 | Acústica e recuperação | N9.2 shadow-only e N9.3 base existem; N9.3a testes não-zero, N10 holdout/provider real pendentes | Parcial/bloqueado |
| F5 | Offline/híbrido/online | CI offline passou; teste completo de ponta a ponta e fallback físico não realizado | Parcial |
| F6 | Player, biblioteca, projeção, remoto | Testes automatizados de remoto e timeline passaram; Holyrics/projeção física não realizada | Parcial |
| F7 | Música real | Corpus PT-BR cantado autorizado, duas anotações independentes, mediana/P95/drift, i5/Xeon | Pendente |
| F8 | Homologação | Paridade física das duas versões, relatório, aceitação, hashes e limites | Pendente |

## Sequência de execução segura
1. F3/N8.4: obter lock transitive Python com hashes reais, manifest confiável de modelo; falhar fechado se indisponível, sem gerar hashes fictícios.
2. F4/N9.3a: adicionar testes determinísticos WER/CER substituição/omissão/inserção e desvio temporal não-zero; ausência de métrica não é zero.
3. F3/N8.5: harness ASR offline isolado, coleta de hashes de áudio/modelo/runtime, duração, timeout, cancelamento, CPU/RSS e saída JSON; não afirmar smoke cantado sem gravação autorizada.
4. F4/N10: provider de proveniência real e benchmark holdout independente; não promover WordCue automaticamente.
5. F3/N8.6 e N8.7: pesos/separador dependem de licença exata aprovada; nenhum stem fictício.
6. F2/F5/F6/F7/F8: instalar as duas versões em hardware real e executar checklist de ponta a ponta, incluindo Holyrics e controle remoto.

## Limites e proteção
- Somente feature/ai-sync-original-left e feature/ai-sync-equipe-right. Não tocar main, Android, XAML, geometria, player, biblioteca, sincronismo manual, cues ativas, fallback, controle remoto ou projeção durante lotes de infraestrutura.
- Mudanças funcionais devem ser aditivas, testadas primeiro na Equipe e portadas seletivamente à Principal, sem substituir arquivos de layout.
- O workflow usa cancel-in-progress: true; não fazer pushes concorrentes na mesma branch enquanto uma CI estiver ativa.
- Testes fakes provam contrato, não acurácia musical; resultado shadow nunca vira cue ativa.
- Para cada lote: pré-registro, código/teste, CI exata nas duas variantes, revisão de diff, hashes e atualização cronológica dos checkpoints.

## Próxima ação
Iniciar N9.3a e N8.4 com inspeção dos arquivos reais e testes existentes; não alterar comportamento de produção até a revisão de dependências. F1–F8 não são oito tarefas já concluídas, e sim oito frentes de fechamento.

## Pré-registro F4/N9.3a — cobertura lexical e temporal
- Pedido do usuário: adiantar F1, F2, F3 e F4 nesta rodada.
- Baseline: LyricSyncBenchmarkService já calcula WER/CER, substituições, inserções/remoções internamente e P95/máximo temporal; os testes offline atuais ainda não afirmam explicitamente WER/CER não-zero para substituição, inserção e omissão.
- Alteração autorizada e isolada: somente adicionar fixtures sintéticas determinísticas em tests/Lyravoxen.OfflineTests/Program.cs para três erros lexicais separados e desvio temporal não-zero; não alterar algoritmo, engines, cues ativas ou UI.
- Comportamento protegido: N9.2 shadow-only, benchmark exige duas anotações independentes + adjudicação + duas execuções, NeedsReview e ausência de promoção automática.
- Aceite: cada cenário elegível; WER/CER não nulos e >0 nos casos de erro; contagens específicas de substituição/inserção/omissão; P95 e máximo de boundary delta não-zero; cenário perfeito mantém métricas zero válidas (não null).
- F3/N8.4: não existe lock transitive com hashes no caminho auditado; não criar lock inventando hashes. Continuar inspeção do worker/bootstrap/manifest e registrar dependências faltantes; N8.5 harness permanece separado.
- F1: os seis artefatos dos runs #3160/#3161 têm IDs e SHA-256 registrados no roadmap; validar apenas integridade/publicação CI.
- F2: CI/publish/installers confirmados, mas instalação física, i5/Xeon e CPUs sem AVX exigem máquina/runner real; não declarar feito por CI.
- Não alterar main, XAML, layouts, player, projeção, controle remoto, biblioteca, sync manual, cues ativas ou Android.


## F1–F4 — rodada de avanço (09/12/2026)
- F1: rechecados os registros de publicação dos seis artefatos de #3160/#3161; nomes, IDs e SHA-256 já constam neste checkpoint. Integridade declarada pelo gate final da API em ambos. Download e execução local dos pacotes ainda não foram feitos.
- F2: CI e pacotes confirmados; instalação limpa/upgrade, Intel i5, Xeon e CPU sem AVX continuam pendentes de execução física. Não contar como homologado por build.
- F3: auditoria do tree confirmou tools/qwen3-asr/requirements-bootstrap.txt e runtime-manifest.schema.json, mas não há lock transitive com hashes no caminho auditado. Não foram inventados hashes nem liberada a engine; manter fail-closed. N8.3 preservado.
- F4/N9.3a: adicionados testes offline em tests/Lyravoxen.OfflineTests/Program.cs para WER/CER zero versus null, substituição, inserção, omissão e P95/máximo de boundary delta de 125 ms. Apenas fixtures sintéticas; não equivalem a precisão acústica real. Algoritmo de benchmark e cues ativas não foram alterados.
- Equipe commit ee9be121e227b0f151f48a8588306ad0c05c7041, run #3162 / 48211968449; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Principal commit a1f6353ceb565be907abf71045094cbfb8f9a98f, run #3163 / 48211985792; cloud-worker-tests estava IN_PROGRESS na última consulta.
- Próximo: aguardar CI terminal nas duas variantes; corrigir qualquer falha pelos logs. Não avançar para F5 até confirmar ambas estáveis.
- Score acústico permanece 92/100; não alterar main, XAML, layouts, player, projeção, sync manual, cues ativas, fallback, biblioteca, remoto ou Android.


## F5–F8 — preparação e avanço documental (09/12/2026)
- Criado `docs/F5_F8_REAL_WORLD_ACCEPTANCE_PLAN.md` nas duas variantes. O documento separa evidência automatizada existente, critérios complementares e testes físicos obrigatórios.
- F5: contratos de importação/armazenamento offline, integridade/hash, expiração, staging/rollback e Qwen Chat offline têm cobertura automatizada; falta provar queda/retorno real de rede durante reprodução e preservação de posição/letra.
- F6: timeline, seek, blocos de projeção, ocorrências e controle remoto móvel têm testes automatizados; falta validar player, telas/projetor, Holyrics e controle via celular em rede real.
- F7: preparado protocolo de corpus PT-BR autorizado com hashes de áudio/letra, duas anotações independentes, adjudicação, repetições, WER/CER, mediana/P95/máximo/drift e métricas de CPU/RAM. Continua pendente de gravações autorizadas e execução real.
- F8: preparado checklist de homologação para ambas as variantes, artefatos 3/3, instalação limpa/upgrade, i5/Xeon/CPU sem AVX, regressão visual, relatório e aprovação do usuário. Não é homologação concluída.
- Runs #3162 / 48211968449 (Equipe) e #3163 / 48211985792 (Principal): cloud-worker-tests SUCCESS em ambos; jobs build ainda IN_PROGRESS na última consulta. Equipe já publicou temporariamente x64 artifact 16241416736 e portable 16242436060; installer ainda não verificado. Principal ainda sem artefatos na última consulta. Não declarar builds finais.
- Próxima ação: aguardar terminal SUCCESS dos dois runs antes de qualquer alteração funcional; depois executar F5 automatizado e F6 automatizado em lotes isolados, Equipe primeiro e portagem seletiva para Principal.
- F7/F8: o assistente pode preparar código de coleta, validação, documentação e auditorias; áudio autorizado, máquinas i5/Xeon, rede local, telas e Holyrics dependem de execução física do usuário.
- Score acústico permanece 92/100. Não tocar main, Android, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou remoto fora do escopo aprovado.
