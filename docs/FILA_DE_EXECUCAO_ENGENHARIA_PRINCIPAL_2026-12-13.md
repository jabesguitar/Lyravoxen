## RETOMADA IMEDIATA — #4045 em execução

- Último código publicado: e7751ac4fd305312c1b4271d721192bf99d7cd5f, branch exclusiva `feature/ai-sync-original-left`. [Run #4045](https://github.com/jabesguitar/Lyravoxen/actions/runs/49199200283), observado in_progress; resultado e artefatos ainda não confirmados. Último verde confirmado #4044, SHA b8fb4f1270403e6c51e562cf51930265143ca21f, 7/7. #4042 e #4043 também verdes 7/7.
- #4045 incorpora o candidato de alinhamento antecipado 99d7b2820797c83e239a21aeea26ba1686908c59 com nove paths de código/testes exatos sobre memória prévia 940fc1b84b6465c7eac99a09b93be9b7335a3ce2. Uma fila serial, três entradas; testes de dedup, prioridade e identidade, sem layout novo. Não declarar testes novos aprovados antes do run terminal.
- Ordem de retomada: consultar #4045 e todos os jobs, conferir artefatos e SHA; se falhar investigar log e corrigir causa específica; se verde verificar gaps reais de antecipação 1s, grupos 1–10 e repetição/ocorrências, planejar validação com gravações autorizadas; não repetir #4042–44. O teste de áudio real continua pendente (5/9). Não depender de automação indisponível nem prometer agentes não executados. Não ativar billing. Preservar todas as outras branches e interfaces.

## CHECKPOINT — #4044 verde / fila R5 de alinhamento compartilhado

- #4043 SUCCESS 7/7 (49197106688); #4044 [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197897615) SUCCESS terminal 7/7, código b8fb4f1270403e6c51e562cf51930265143ca21f; artefatos observados x64 16711730389, portable 16710763319, installer 16711452834, checkpoint 16710879300. Cache schema 3 preserva origem e flags/revisão; regressões passaram. Não declarar aceite acústico por CI.
- Próximo candidato revisado 99d7b2820797c83e239a21aeea26ba1686908c59, parent b8fb4f1270403e6c51e562cf51930265143ca21f, [pré-registro #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685636266): prepara Gemini nas três entradas, estágio serial único, prioridade Ao Vivo > próxima > pedidos, chave exata por gravação/letra/evidência, dedup/cache em sessão, preempção, cancelamento com ownership, limite 20 prefetch por sessão, bloqueio offline/opt-in, pausa automática em 403/429. Background não altera timeline/biblioteca. Filtro de referência vocal rejeita playback e próprio ID. Mudança de label e ajuda, sem XAML/layout. Testes escritos e revisão estática; execução .NET local indisponível, CI necessário. API usa chave existente; gratuidade do projeto não garantida; não ativar billing/contratar serviço.
- Promover somente após conferir lease e diff de 9 paths. Após CI do lote, verificar resultados e artefatos antes de qualquer novo push; se falhar, corrigir apenas causa evidenciada. Se verde, priorizar aceite real e avaliar lacunas de latência/antecipação 1s, agrupamento 1–10, preservação de repetições. Marco 5/9 permanece por falta de áudio autorizado/medição real. Main/Equipe/Android/APK/DeX intocados. Sem executor de subagentes disponível; GitHub Actions executa jobs reais, não simular agentes. Automação consultada retornou 404; não depender dela.

## CHECKPOINT — #4043 e fila de identidade/revisão

- #4042 código 08e2b5d99b0833245fac10cb27d07129ab27e248 SUCCESS 7/7; artefatos x64 16710845278, portable 16710346742, instalador 16711005091. #4043 código 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [run](https://github.com/jabesguitar/Lyravoxen/actions/runs/49197106688): completed, conclusão success, jobs cloud-worker-tests: success; Remote Control and public form (Playwright): success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: success; Desktop UI smoke test (Principal / FlaUI): success; Problem-solver checkpoint and failure triage (Principal): success. Artefatos observados: Lyravoxen-Principal-Installer-Windows-x64 16711515696; Lyravoxen-Principal-Windows-x64 16711196302; Lyravoxen-Principal-CI-Checkpoint 16711082909; Lyravoxen-Principal-Windows-x64-portable 16710319352.
- #4043 integra candidato de isolamento de faixa previamente registrado (26f2a2b): try/catch abrange descoberta, guardas de operação/faixa/token, descarte de obsoletos antes da persistência, rechecagem do dispatch e limpeza. Mudanças exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Não declarar aceite físico por CI.
- Candidato seguinte be408d1ab78c9fdceb95e91f56557562926c6f3b, parent 36aa8d65b845220ca42dd0e1b1bf803877889dd9, [issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685431680): preserva SourceVideoId e todos os campos do LyricCue no coordenador/cache; schema 3 explícito invalida caches antigos, sem apagar biblioteca; não promove NeedsReview; testes roundtrip e fronteira. Diff 7 arquivos revisado estaticamente; sem .NET local. Gate anterior confirmado, lote apto à publicação após lease e revisão de paths.
- Auditoria da automação: consulta 404, não afirmar execução; usuário não quer depender de automação noturna. Superpowers skills de verificação, revisão e colaboração consultadas; Context7 acessível, busca System.Text.Json não retornou docs Microsoft exatas. Nenhum executor de subagentes foi encontrado nesta sessão. Não simular agentes. Trabalhar com conector e CI reais, sem custos extras.
- Próxima prioridade de produto, após este lote: alinhar antecipadamente em Próxima Música/Pedidos usando GeminiLyricsService existente e um único estágio de preparação compartilhada. Hoje ambos usam descoberta de letras e disparam alinhamento Gemini ao entrar no Ao Vivo. Não confundir descoberta com alinhamento. Reusar chave/opt-in existentes somente dentro de condições gratuitas verificáveis; respeitar modo offline, não disparar repetidamente por refresh, preservar faixa atual e tempos aprovados. Candidatos de referência vocal local devem passar pelo filtro YouTubeSungReferencePolicy e não reutilizar playback/mesmo VideoId. Validar caso de referência errada, mudança de faixa, chave/cota indisponível, deduplicação e revisão. Não duplicar engine. Implementação maior ainda não validada.
- Marco 5/9 inalterado; CI não comprova áudio real. Preservar Principal, main/Equipe/Android/APK/DeX intocados. Não contratar serviço pago nem cancelar builds. Próximo lote deve ser publicado somente com CI anterior verde e parent validado.

## CHECKPOINT — #4042 aprovada / promoção do lote R5 de isolamento

- Branch exclusiva feature/ai-sync-original-left. SHA de código 08e2b5d99b0833245fac10cb27d07129ab27e248; [#4042](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245) SUCCESS terminal 7/7: Playwright, Cloud Worker, Sync Ubuntu/Windows, Build, FlaUI, checkpoint. Artefatos conferidos e não expirados: x64 16710845278, Portable 16710346742, instalador 16711005091, checkpoint 16711110306. Consenso por ocorrência confirmado nos testes existentes; não equivale a sincronismo físico.
- HEAD documental observado 16105bc0c435bfd9e6b108a26dd9e453f475e860; comparação com o SHA verde confirma somente quatro arquivos Markdown modificados. Candidato pré-registrado 26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69, parent 08e2b5d99b0833245fac10cb27d07129ab27e248, diff exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Reaplicar os blobs exatos sobre HEAD atual, com lease, preservando memória. Nenhuma promoção feita neste registro prévio.
- Usuário reafirma não depender de automação noturna, continuar sem comandos repetidos e preparar o próximo lote durante CI. Tentativa de consultar automação retornou erro 404; não presumir que esteja executando. Não criar outra automação concorrente. Executor de subagentes ainda não confirmado. Um escritor, sem serviços pagos, sem cancelar runs, sem main/Equipe/Android/APK/DeX.
- Próxima auditoria: caminho de Próxima Música/Pedidos e reutilização real de preparação de playback sem projetar faixa errada. Preservar 5/9 até evidência acústica autorizada. Registrar cada SHA, run e bloqueio para retomada.

## CHECKPOINT — #4042 e próximo lote pré-registrado — 13/12/2026 BRT

- #4041 / código `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: SUCCESS 7/7; artefatos x64 16710415065, portable 16709777050, installer 16710181724. R4 gate automatizado fechado; não repetir o mesmo teste manualmente.
- #4042 / código `08e2b5d99b0833245fac10cb27d07129ab27e248` / [run 49195704245](https://github.com/jabesguitar/Lyravoxen/actions/runs/49195704245): in_progress, conclusão pendente. Jobs observados: Remote Control and public form (Playwright): success; cloud-worker-tests: success; Sync engine tests (ubuntu-24.04): success; Sync engine tests (windows-latest): success; build: in_progress. R5 corrige consenso de linhas Gemini: referência ordenada 1:1, sem reutilização de ocorrência, cobertura integral das linhas esperadas para Pronta, tolerância máxima de 1,5s, validação finita e regressões no OfflineTests existente. T2 Revisar e preservação de cues aprovados inalterados. Não declarar aceite real por CI.
- Próximo lote já preparado: `26f2a2b16128e2592cf0ff4f0eb05c78ed1adb69` (parent `08e2b5d99b0833245fac10cb27d07129ab27e248`), [registro na issue #168](https://github.com/jabesguitar/Lyravoxen/issues/168#issuecomment-7685169435). Corrige falhas/cancelamento antes do try no evento Gemini Ao Vivo e resultados obsoletos após awaits; revalida disparo automático, mantém modo manual e UI. Diff conferido: exclusivamente MainWindow.xaml.cs e gemini_auto_sync_toggle_contract_tests.py. Candidato não promovido nem compilado.
- Promoção: após #4042 terminal SUCCESS 7/7 e artefatos verificados, conferir HEAD atual, ausência de CI ativa e diff exclusivamente documental desde `08e2b5d99b0833245fac10cb27d07129ab27e248`; registrar pré-voo V2 com evidência real em docs antes do código. Reaplicar somente os dois blobs do candidato sobre HEAD atual com lease, sem sobrescrever documentos, e disparar um único workflow. Se falhar #4042 ou divergir código, parar a promoção e diagnosticar; não cancelar runs, não retestar sem justificativa.
- Usuário reafirma continuidade sem novos comandos, preparar fila enquanto CI roda e registrar todos os resultados para nova conversa. Sem automação de promoção por evento confirmada; GITHUB_TOKEN anteriormente retornou 403. Não afirmar execução futura instantânea. Manter um escritor, sem custo adicional, sem main/Equipe/Android/APK/DeX. Marco histórico 5/9 preservado; próxima evidência real precisa de referência vocal e instrumental autorizadas.

## CHECKPOINT OPERACIONAL — #4041 aprovado / fila contínua R5–R6

- [Windows build #4041](https://github.com/jabesguitar/Lyravoxen/actions/runs/49194636495), SHA `1ec764ef70303beb691e03c25b6ccee6b4c7bec1`: terminal SUCCESS, 7/7 jobs (Sync Windows/Ubuntu, Playwright, Worker, Build, FlaUI, checkpoint). R4 automatizado aprovado; aceite físico ainda pendente. Artefatos conferidos: x64 16710415065, portable 16709777050, instalador 16710181724, checkpoint 16710157069 (não expirados na consulta).
- Ordem expressa do usuário: preparar/pré-registrar próximo lote enquanto CI atual roda, sem cancelar builds nem pedir novo comando; preservar todos os SHAs/runs/resultados na memória para retomada. Reutilizar issue #168, fila existente, um escritor, lease e avanço condicional ao CI verde. Não reativar avanço via GITHUB_TOKEN que falhou 403, nem criar infraestrutura paga. Sem executor contínuo confirmado nesta conversa; fila preparada não equivale a avanço automático sem agente/ação executora.
- R5 primeiro: corrigir concordância Gemini por ocorrência ordenada 1:1; não aprovar candidato incompleto, inválido ou com desvio acima de 1,5 s. Manter política provisória Revisar T2 e não substituir tempos aprovados. Reutilizar política existente, testes OfflineTests, sem novo motor.
- R5 sequência: auditar cancelamento/obsolescência do Ao Vivo e integração real Próxima Música/Pedidos; preparar somente alterações comprovadas em lote separado, condicionado ao resultado R5. R6: gate integrado e Portable; teste real autorizado não é CI. Não inventar lote nem aumentar 5/9.
- Nenhuma alteração em main, Equipe, Android/APK/DeX; sem custo adicional. Pré-voo abaixo é registro anterior à implementação. Histórico preservado.

# Fila de execução de engenharia — Principal — 13/12/2026

Branch exclusiva: `feature/ai-sync-original-left`. Fonte de verdade: este repositório.
Proibido alterar `main`, Equipe, Android/APK/DeX.

## Regra de execução
O workflow `Windows build` dispara automaticamente em cada push de código desta branch. O workflow serializa execuções e mantém somente um run pendente; portanto, não empilhar commits de código enquanto um build está ativo. Concluir a validação atual, registrar seus artefatos e só então enviar o próximo lote de código. Cada run concluído permanece no histórico do GitHub Actions.

## Fila pré-registrada

| Lote | Escopo | Estado |
|---|---|---|
| R1 | Refresh sem mudança e cache de cartões de pedidos por ID, incluindo limpeza de pedidos removidos | Código enviado; validação do run 49155774269 em andamento para SHA anterior; correção posterior no SHA 8e431e6 |
| R2 | Testes de contrato do cache por ID, conteúdo, remoção, janela vazia e integração CI; ampliar smoke visual WPF | Pré-registrado; script e etapa CI já incluídos |
| R3 | Auditoria e correção da navegação Principal, botões laterais, área superior e posicionamento da logo, com comparação contra baseline aprovada | Pré-registrado |
| R4 | Auditoria funcional do Estúdio IA: módulos reais, progressos/cancelamento, engines disponíveis e alternativas locais gratuitas | Pré-registrado |
| R5 | Preparação musical, fluxo Ao Vivo, revisão fail-closed e verificação de transferência de referência vocal para playback | Pré-registrado; não declarar alinhamento acústico aprovado sem gravação autorizada |
| R6 | Regressão integrada, build Windows, portable ZIP, instalador, inventário de artefatos e roteiro manual | Gate para devolver a versão ao usuário |

## Compilações preservadas
- Run 49154260016: SUCCESS, artefatos publicados.
- Run 49154506415: SUCCESS, artefatos publicados.
- Run 49155774269: validação do commit `ff4837d`; estado IN_PROGRESS no último acompanhamento. Esse SHA contém uma edição intermediária defeituosa de extração do método; a correção foi enviada em `65f243e` e limpeza adicional em `8e431e6`. Não distribuir o artefato desse run como build válido.
- Commit atual do código corrigido do cache: `8e431e6f94810efbf74eac35b410e0254c8e5060`.
- Teste de contrato: `tests/requests_card_reuse_tests.py`, executado no job `cloud-worker-tests` por etapa adicionada a `.github/workflows/windows-build.yml`.

## Critérios de liberação para testes manuais
1. CI Windows, Ubuntu, Worker, Playwright e smoke visual Principal em SUCCESS no SHA corrigido.
2. Artefatos Windows x64, portable e instalador presentes e IDs registrados.
3. Teste de contrato e C# lint aprovados.
4. Roteiro de teste de Pedidos cobrindo refresh repetido, mudança de um pedido, expansão, foco, rolagem, remoção e fila vazia.
5. Testes manuais de credenciais Gemini/YouTube e persistência continuam necessários.
6. Teste manual acústico com gravação autorizada é separado; CI não prova precisão musical.


## Sequência T1–T4 e fila automatizada

- **T1 — Ao Vivo / IA / progresso / chave / instalador:** implementação de UI e credenciais já está no histórico de builds #4018/#4019; falta validação manual com chave real no computador do usuário.
- **T2 — confiança, fontes independentes, preservação de tempos e controle desligável:** política de revisão já existe; este lote acrescenta a opção persistente de desligar a execução automática, mantendo a sincronização manual disponível.
- **T3 — Próxima Música / Pedidos / YouTube Data API oficial / análise dos vídeos:** integrações principais já estão presentes no código; validação operacional de ponta a ponta continua pendente.
- **T4 — legendas, comparação de motores/voz, âncoras, transposição e cortes:** SRT/VTT, comparação de timelines, segmentação por ocorrência e busca cromática nas 12 transposições estão presentes. A separação explícita de backing vocal por camada ainda precisa de verificação/integração; não declarar T4 totalmente aceito antes disso.
- **Fila GitHub:** issue [#168](https://github.com/jabesguitar/Lyravoxen/issues/168) contém os SHAs pré-registrados T2 → R3 → T4. O avanço automático por `GITHUB_TOKEN` foi tentado, mas o GitHub bloqueou a atualização da branch com HTTP 403 (`Resource not accessible by integration`), apesar dos gates de produto passarem. O job foi removido para não transformar a fila em uma falha artificial; a branch será avançada pelo conector GitHub após cada run validado, e cada push dispara a próxima compilação. A fila permanece com parent SHA verificado e termina após T4.


## Lote T4 — camada backing, âncoras, transposição e cortes

- O Estúdio IA permite selecionar a camada vocal `lead`, `backing` ou `adlib`, passada ao parser CTC e gravada em `WordCue.Layer` e `TurboLyricsOccurrenceCue.Layer`.
- O construtor de segmentos exige uma camada por sessão e incorpora a camada em `SectionId`/`OccurrenceId`; mistura de lead/backing na mesma sessão é bloqueada para não criar âncoras ambíguas. Cada stem isolado pode ser alinhado separadamente contra o mesmo playback.
- Testes C# cobrem identidade distinta para backing, rejeição de camadas misturadas e todas as 12 transposições cromáticas.
- SRT/VTT já é aceito pelo importador do Estúdio IA; a comparação de engines e vocal→playback já existe em modo diagnóstico/NeedsReview. O lote adiciona identidade explícita de camada ao fluxo de âncoras.
- O corte por seção/estrofe já é construído por `VocalReferenceSegmentBuilder`; os segmentos continuam monotônicos e sem sobreposição dentro de cada camada.
- Limite: não promove cues automaticamente e não valida sincronização acústica real. O gate manual exigirá stems autorizados de voz principal e backing, instrumental correspondente e revisão humana dos tempos.


## R4 — restauração da navegação e identidade visual Principal
- Commit de engenharia: `f5b150b6466f11e917ed2437b87410f1cd551436` (filho do T4 com compatibilidade de IDs preservada).
- A aba lateral Assistente IA agora inicializa o workspace sob demanda ao ser selecionada; o título recebe AutomationId para smoke test. Isso corrige o caminho em que a aba podia abrir vazia.
- A navegação reserva uma faixa inferior de 52 px para identidade visual; o logotipo original foi alinhado ao botão de tema, o playback bar foi elevado e o status de progresso Gemini ficou compacto. O arquivo do logotipo não foi substituído.
- FlaUI agora seleciona a aba Assistente IA, aguarda o workspace e verifica a separação entre a navegação e a faixa inferior.
- T4 primeira tentativa: run `49159740670` falhou somente no teste legado de identidade de âncoras lead após a adição do sufixo; correção em `e5cfe7e1748f22922b98649eb100eed2ad8efd26` restaura IDs antigos para lead e mantém sufixos backing/adlib. Nova tentativa T4: run `49159960305` em execução.
- Windows CPU model-load: run `49159740644` SUCCESS. Isso valida o runner Windows hospedado, não substitui teste no processador do usuário sem AVX2.
- R3: run `49158724155` SUCCESS. T2: run `49157816807` teve todos os gates de produto/build/smoke SUCCESS; falhou apenas o job opcional de avanço automático por HTTP 403 do GITHUB_TOKEN. Esse job foi removido; a sequência permanece pré-registrada na issue [#168](https://github.com/jabesguitar/Lyravoxen/issues/168) e o avanço da branch é feito pelo conector após cada run validado.
- **Gate manual:** não solicitar testes manuais até R4 compilar, publicar os três artefatos e passar no FlaUI. O roteiro está em `docs/ROTEIRO_TESTES_MANUAIS_PRINCIPAL_APOS_T4_2026-12-13.md`.
