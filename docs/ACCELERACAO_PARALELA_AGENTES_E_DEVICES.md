# Aceleração paralela — agentes e dispositivos

> Protocolo obrigatório: consulte primeiro [AGENTS.md](../AGENTS.md), depois [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md) e [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md). Este documento apenas distribui trabalho; não substitui as regras de segurança, continuidade e não regressão.

## Estado base — 11/12/2026
- Último gate de referência anterior ao lote 14F-B1: CI #3660, run `48807402606`, SHA `484530d7929c5764562c93dbc00e2d345416858c`, branch `feature/ai-sync-equipe-right`: SUCCESS 6/6.
- Lote 14F-B1 foi enviado em `4b8ee740569d6297278476163cdc361eeb604793`; run #3664 / `48811608458` ainda estava em execução na última consulta (4 jobs SUCCESS; build pendente).
- Não confundir compilação/testes sintéticos com precisão acústica real. Aceite acústico depende de gravações PT-BR autorizadas, anotações independentes/adjudicação e holdout real.

## Divisão das tarefas paralelas — ferramentas mantidas

| ID | Agente/ferramenta sugerida | Escopo exclusivo | Arquivos/superfícies | Critério de pronto |
|---|---|---|---|---|
| P14F-A | Gemini CLI ou GitHub Copilot | Auditoria read-only da ligação shadow/preview | `VocalPlaybackShadowPreviewService`, `VocalReferenceSegmentBuilder`, `MainWindow.AiStudioWorkspace.cs`, testes | Mapa de chamadas reais, gates, cancelamento, sessão obsoleta, ausência de mutação de cues |
| P14D-A | Aider ou Cline/Roo | Auditoria read-only do benchmark | `run_validation_batch.py`, testes benchmark, workflow | Comandos para i5/Xeon, cold/warm, 3 repetições e limites; sem inventar medições |
| P14.3D-A | Jules ou GitHub Copilot CLI | Auditoria read-only de alinhamento segmento vocal→instrumental | `PlaybackReferenceAlignmentService`, Mapper, ChromaSubsequenceAligner, testes | Cobertura de repetição, transposição, ambiguidade, monotonicidade, offset/drift e abstenção |
| P14E-A | Qodo | Auditoria read-only de corpus/anotações | `AuthorizedSingingCorpusManifestValidator`, `SingingCorpusAnnotationCsvValidator`, evaluator/WhisperX | Separar contratos estruturais de evidência acústica e listar falhas de teste reproduzíveis |
| REVIEW | CodeRabbit | Revisão independente de PR consolidado | Diff do PR, sem editar ou aceitar automaticamente | Relatório de bugs, regressões, segurança, escopo e testes ausentes |
| TEST | Qodo | Testes direcionados em arquivos diferentes do implementador | Apenas projeto de teste atribuído e autorizado | Testes executáveis, sem mocks como evidência de qualidade acústica |
| IMPLEMENT | Aider / Cline / Roo Code / Kilo Code | Implementação após auditorias e pré-registro | Arquivos exclusivos, definidos por issue | Diff isolado, comando, saída e SHA; sem push concorrente |
| REVIEW-ALT | Gemini CLI | Segunda revisão do diff final | Somente leitura | Concordâncias/divergências documentadas com referência ao código |

Ferramentas externas mantidas na fila: **GitHub Copilot Free, GitHub Copilot CLI, Gemini CLI, Aider, Cline, Roo Code, CodeRabbit, Qodo, Jules e Kilo Code**. São ferramentas candidatas, não agentes já executados. Nesta sessão não há credenciais/sessões conectadas verificáveis para elas; não alegar execução sem tarefa enviada e retorno/PR verificável.

## Remoção do Railway da fila
- A pedido do usuário, Railway/OpenHands foi retirado da matriz de agentes e sua automação de auditoria Equipe `2710fabe-30f1-49b8-a8b6-d6232a80b235` foi desativada em 11/12/2026.
- Motivo operacional: falhas anteriores `402 Payment Required: Agent usage limit reached`; não insistir em novas execuções pagas.
- A automação foi **desativada**, não excluída; histórico preservado. O serviço Railway não foi apagado nem alterado, pois isso seria uma ação destrutiva separada.
- Nenhuma ferramenta mantida será marcada como ativa até haver sessão autenticada, tarefa realmente enviada e resultado verificável.

## Plano máximo pré-registrado — 12 lotes sequenciais
Lotes são unidades de trabalho planejadas, não promessa de execução automática fora desta sessão. Cada lote só avança após critério de pronto e CI/validação correspondente.

1. **14F-C1** — confirmar call graph e ligar alinhamento por segmentos ao fluxo shadow do Assistente IA; somente diagnóstico/NeedsReview, sem cue ativo.
2. **14F-C2** — construção de referências vocais por seção/ocorrência, identidade estável e mapeamento para playback instrumental.
3. **14F-C3** — testes de sessão obsoleta, cancelamento, concorrência, identidade e proteção contra mutação de cues.
4. **14.3D-B1** — auditoria/ajustes de monotonicidade, offset e drift no alinhador de segmentos.
5. **14.3D-B2** — casos de repetição de refrão, ambiguidade, transposição e abstenção segura.
6. **14E-B1** — validar pipeline de manifesto, autorização, hashes e vínculo gravação/letra/arranjo.
7. **14E-B2** — evaluator com holdout por música, anotações independentes/adjudicação e métricas mediana/P95/máximo/drift/confiança; sem corpus real, registrar bloqueio.
8. **14D-B1** — benchmark reproduzível de CPU/RAM/latência em hardware disponível, cold/warm e repetições; sem inventar medições.
9. **14D-B2** — limites de desempenho e regressão em i5/Xeon, somente com resultados físicos reproduzíveis.
10. **14P-A1** — auditoria de compatibilidade dos serviços comuns na branch `feature/ai-sync-original-left`, sem merge/rebase.
11. **14P-A2** — portagem seletiva aprovada para Principal/esquerda, preservando layout e testes próprios.
12. **14Z-FINAL** — revisão independente, CI terminal nas branches tocadas, auditoria de escopo e atualização dos registros.

## Regras para evitar conflitos
1. Paralelizar auditoria/read-only em módulos independentes.
2. Não permitir que dois agentes editem o mesmo arquivo ou a mesma branch ao mesmo tempo.
3. Receber patch/PR, verificar branch e SHA-base, revisar diff e executar testes antes de aceitar.
4. Manter apenas um push por branch por vez; aguardar Actions terminal antes do próximo push devido ao `cancel-in-progress`.
5. Pré-registrar na memória e retomada antes de implementação. Agrupar alterações e fazer um commit de código consolidado por lote.
6. Portar para `feature/ai-sync-original-left` apenas depois da variante Equipe verde, preservando layout Principal/esquerda.
7. Não tocar em `main`, Android/APK/DeX, player, cues/timeline ativos, projeção ou layouts.

## Comandos de validação
Executar apenas os caminhos confirmados no checkout:

```powershell
dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj
dotnet test <caminho-confirmado>.csproj
gh run view <RUN_ID> --repo jabesguitar/Lyravoxen
gh run view <RUN_ID> --repo jabesguitar/Lyravoxen --log
```

Para Python, usar os módulos realmente presentes e declarados no workflow. Não executar benchmark físico fora do hardware alvo e não reportar medição simulada.

## Prompts prontos
**Auditoria:** “Leia AGENTS.md, MEMORIA_CONTINUA.md e RETOMADA_ATUAL.md. Trabalhe somente na branch e no escopo atribuído. Faça leitura somente; entregue branch/SHA-base, arquivos e linhas, testes existentes, lacunas e comandos dirigidos. Não edite nem faça push.”

**Implementação:** “Implemente apenas os achados reproduzíveis pré-registrados e atribuídos a você. Não toque em main, outra variante, Android/APK/DeX, UI/layout/XAML, player, cues ativos, projeção ou fallback. Rode somente testes dos arquivos alterados. Entregue diff, comandos, saída e SHA; não faça push concorrente.”

**Review:** “Revise o diff como revisor independente. Não implemente. Procure mudanças de comportamento fora do escopo, regressões, insegurança, contratos incompatíveis e testes ausentes. Não considere fixtures/CI como evidência de sincronismo musical real.”


### 14F-C2 — transferência de tempos por palavra (Equipe/direita)
- Implementar mapeamento de cada intervalo CTC vocal para o playback instrumental por interpolação entre âncoras segmentadas já aprovadas.
- Recusar extrapolação, mapa inválido/não comparável, palavras inválidas ou sobrepostas e resultado não monotônico.
- Mostrar até 30 palavras com intervalos vocal → instrumental, sempre NeedsReview e sem aplicar cues, timeline ou projeção.
- Testar interpolação, abstenção fora das âncoras, sobreposição e ordem; fixtures são testes de contrato, não prova acústica real.
- Base prevista: commit `68325e4ed12ec0a48f2ee71119b56db5a9d75c4e`; commit consolidado do lote e CI terminal antes do 14F-C3.


## 11/12/2026 — lote 14F-C3: guarda de sessão e descarte de resultados obsoletos (Equipe)
- Base: 034e7601956fc0ba923070a577ccbefcea8dee8c; escopo exclusivo da variante Equipe/direita.
- Auditoria anterior confirmou risco de substituição/descarte do mesmo CancellationTokenSource em operações concorrentes, controles de seleção ainda ativos durante preparação/CTC e aceitação de resultado CTC após alteração da letra ou do áudio.
- Implementação: TurboOperationSessionGuard serializa operações, identifica a sessão proprietária, rejeita concorrência e invalida resultados de sessões encerradas/superadas. Cada handler usa token local e só a sessão proprietária encerra e descarta sua fonte de cancelamento.
- O CTC captura caminho completo, letra imutável e hashes; após o await verifica cancelamento, hash atual do áudio, hash atual da letra e identidade da sessão antes de publicar latestTurboPreview. Resultado obsoleto é descartado.
- Durante preparação/CTC, seleção do instrumental e alinhamento playback ficam desabilitados; controles são restaurados ao terminar. Nenhum player, cue/timeline ativa, projeção, fallback/manual sync ou layout foi alterado.
- Testes adicionados para início, concorrência, identidade da sessão, encerramento e invalidação. São testes de contrato/sessão, não prova de sincronismo acústico real.
- Estado: commit consolidado enviado; aguardar CI terminal antes de novo push. Próximo lote planejado: 14.3D-B1.


## 11/12/2026 — lote 14.3D-B1: métricas de offset, resíduos e drift (Equipe)
- Base: 6f231be2a03500f80d3ec165129503481553c97b; branch exclusiva feature/ai-sync-equipe-right.
- PlaybackReferenceMapper passa a expor DriftMillisecondsPerMinute, calculado por regressão linear do offset (playback − vocal) em função do tempo de referência; complementa mediana do offset, P95 residual e máximo residual.
- Mantidos gates de âncoras mínimas, monotonicidade, continuidade máxima e identidade de seção/ocorrência. O mapa permanece NeedsReview=true e exclusivamente diagnóstico; não cria cues nem autoriza projeção.
- Testes: offset constante com drift nulo, deriva linear conhecida (3.000 ms/min), caminho playback não monotônico e gap excessivo. Fixtures não comprovam precisão acústica real.
- Aceite real pendente: gravações PT-BR autorizadas, pares vocal/instrumental do mesmo arranjo, anotação independente e holdout por música; medir mediana/P95/máximo/drift contra referências adjudicadas.
- Estado: commit consolidado enviado; aguardar CI terminal antes do próximo push. Próximo lote previsto: 14.3D-B2.


## Correção CI 14.3D-B1 — 11/12/2026
- A execução #3686 detectou duplicação da classe PlaybackReferenceMapperTests: o projeto já possui essa classe em PlaybackReferenceMapperTests.cs, enquanto Program.cs apenas a invoca. A definição duplicada adicionada em Program.cs foi removida; os novos casos foram incorporados à classe existente.
- Falha observada foi de compilação dos testes (CS0101/CS0111), não de cálculo de drift. Nenhuma aprovação funcional foi atribuída à alteração antes da correção.
- Próximo passo: nova CI após este commit; manter o lote 14.3D-B1 aberto até Ubuntu, Windows e build concluírem com sucesso.


## 11/12/2026 — continuidade após CI #3687; issue #163

- Issue de continuidade criada: https://github.com/jabesguitar/Lyravoxen/issues/163. Ela reúne o checkpoint técnico, o pré-registro 14.3D-B2/14E/14D e os guardrails sem declarar os lotes executados.
- CI #3687 / run `48822149772` / SHA `693f60ab82f1b671181f5bde8ea911cb673832cd`: SUCCESS 6/6 na Equipe. Artefatos Windows x64 `16543018382`, portable `16543642456`, installer `16543402527`.
- Último HEAD documental: `d66e32815619e6536ae0061c010aec38d42b1bc8` (checkpoint dos arquivos de continuidade). O commit é documental; workflow ignora Markdown.
- Pré-registro técnico: 14.3D-B2 auditar negativos difíceis de subsequência (transposição, repetição, andamento/hop variável, gaps, janelas e margem); 14E-B1 revisar contrato de corpus/anotações; 14E-B2 somente com corpus PT-BR autorizado, duas anotações independentes, adjudicação e holdout por música; 14D requer harness real e ensaio físico i5/Xeon.
- Issue #159 segue referência de aceite do usuário; playback instrumental é o caso dominante e referência cantada não precisa ser a mesma gravação, mas deve corresponder à composição/arranjo e o timing precisa ser validado no playback real.
- Limitação encontrada: `ChromaSubsequenceAligner` atual é fixed-frame v1; DTW/andamento variável continua extensão futura. A suíte de CI cobre fixtures sintéticas e contrato, não qualidade acústica.
- Branch Principal confirmada no SHA `a6aeea007bd4d62ba464dc0a9e177310516cbd3f`; diverge fortemente da Equipe. Sem merge/rebase/cópia em massa. A portagem exige revisão seletiva pós-validação da Equipe.
- Agentes externos não ativos/verificados nesta sessão. Railway/OpenHands permanece fora da fila por quota; não fazer tentativas pagas. Ferramentas restantes são candidatos até haver autenticação e resultado real.
- Próxima ação: executar 14.3D-B2 como auditoria read-only ou implementar microcorreção apenas se achado reproduzível; consolidar um push e aguardar CI terminal. Preservar main, Android/APK/DeX, layouts, player, cues ativos, projeção, sync manual e fallback.


## 11/12/2026 — checkpoint CI #3692 e registro de agentes reutilizáveis

- Branch de trabalho: `feature/ai-sync-equipe-right`; HEAD validado antes deste lote: `f45977bfd6e15487be07dbae71e957f91380e87f`.
- CI #3692 / run `48829094609`: COMPLETED / SUCCESS, 6/6 jobs. A correção incluiu `HardwareBenchmarkExecutionService.cs` no projeto explícito de compilação de OfflineTests; Ubuntu, Windows, cloud-worker-tests, Playwright, build e FlaUI passaram.
- Artefatos #3692: Windows x64 ID `16545204216`, SHA-256 `171e42000106f32ea33744e31f70dd3ad086621e32b4cc86cc2fbcc8826353cd`; portable ID `16547232277`, SHA-256 `c25934b1a07611bed90054fd19a2408d515ab81bb0acb91716c864645832426b`; installer ID `16545304068`, SHA-256 `e7e8d8416a360461336d454a473380691cee298a04be739c44dc5b5aa783501a`. Artefatos expiram em 11/03/2027.
- CI #3691 falhou em cloud-worker-tests porque `HardwareBenchmarkExecutionService.cs` não estava no Compile explícito. Correção em #3692 validada; não ocultar a falha intermediária.
- Lote 14D-B2: auditoria encontrou que `Process.PeakWorkingSet64` é pico de vida do processo, não pico observado durante a execução medida. Este commit substitui esse valor por amostragem periódica de 100 ms durante a janela medida e adiciona assert de contrato. A métrica continua limitada ao processo host; não representa automaticamente toda a árvore de processos/worker. Não é benchmark físico i5/Xeon.
- Registro de agentes consultado no Railway: 22 tarefas históricas no ambiente Lyravoxen Night Engineering; 16 concluídas e 6 falhas, 0 em execução no momento da consulta; todas associadas a Claude Sonnet 5.5. Concluída inclui auditoria sem alterações e patch local; não significa publicação. Falhas incluem limite 402 e falta de permissão GitHub de escrita.
- Publicação verificável atribuída ao agente: lote 14C.5 na branch `feature/ai-sync-original-left`, commit `5f3f3e4e`. Patches 14D, 14E.1/14E.2 e adapter WhisperX foram relatados em workspaces locais e não devem ser contados como integrados sem SHA/CI no remoto.
- Agentes/ferramentas candidatos para reutilização: GitHub Copilot/Copilot CLI, Gemini CLI, Aider, Cline, Roo Code, CodeRabbit, Qodo, Jules e Kilo Code. Nenhuma execução dessas ferramentas foi confirmada neste registro. GitHub Actions é CI, não agente. OpenHands é o ambiente/serviço de execução, não um segundo modelo.
- Não há economia de horas ou aumento percentual global atribuível aos agentes medidos. Não converter número de tarefas, commits ou jobs em percentual funcional. O score acústico permanece 92/100 histórico até validação real independente.
- Próximo gate: aguardar CI deste commit; depois revisar logs e artefatos. A preparação real ainda depende de três gravações PT-BR autorizadas, letras, duas anotações independentes e adjudicação, além de teste físico Windows/Holyrics e hardware i5/Xeon.


## 11/12/2026 — #3693 aprovado e lote 14E-B1

- CI #3693 / run `48830903941` / commit `d0f1efc1ab3d2aab6ce2c337ee4140fdc692c0c9`: COMPLETED / SUCCESS, seis jobs aprovados: cloud-worker-tests, Sync Ubuntu, Sync Windows, Playwright, Windows build e Desktop UI smoke/FlaUI.
- Lote 14D-B2 validado por CI: amostragem de Working Set do processo host em intervalos de 100 ms durante a execução medida. Não equivale a pico de toda a árvore de processos e não substitui benchmark físico i5/Xeon.
- Próximo lote iniciado: 14E-B1. O CSV de anotações passa a exigir section_id, occurrence_id e layer em cada linha e a rejeitar regressão temporal de start/end dentro de cada tripla de identidade. Fixtures negativas cobrem cabeçalho sem identidade, valor vazio e timeline não monotônica.
- Protocolo de agentes gratuito atualizado em `docs/AGENT_REGISTRY_REUSE.md`: Kilo Auto Free, OpenCode Zen free models, Copilot Free, Antigravity CLI, Cline, Aider, OpenHands self-hosted e modelos locais. Distinguir software gratuito de inferência gratuita. Cotas variam; Auto Free do Kilo pode enviar prompts a provedores que registram dados, não usar com código confidencial.
- Correções de disponibilidade: Gemini CLI consumer foi sucedido por Antigravity CLI; Jules está read-only desde 11/11/2026 e encerra 31/12/2026, não usar em novos projetos; Roo Code removido da lista ativa. Claude Sonnet 5.5 via Railway permanece classificado como modelo com uso/créditos, não gratuito.
- Regra futura do usuário: em projetos novos, antes de implementar, apresentar agentes gratuitos primeiro, depois free tiers limitados e pagos; informar limites, requisitos e privacidade; perguntar "Quer que eu utilize estes agentes neste projeto? Sim ou não?" e só ativar após aprovação. Limites gratuitos são aceitáveis e podem ser distribuídos entre ferramentas. Não pedir nova aprovação para equipe já aprovada do Lyravoxen.
- Nenhuma das ferramentas gratuitas acima foi comprovada executando neste projeto nesta sessão. A lista é inventário de opções para conectar/autorizar, não alegação de uso.
- Não há medição de economia de horas atribuível aos agentes. Não converter taxa de conclusão de tarefas em percentual funcional.


## 11/12/2026 — correção da CI #3694 e reenvio 14E-B1

- CI #3694 / run `48832516049` / commit `55640a8df6cd76bb4d47f2f47b00d5f691581b36`: FAILURE em cloud-worker-tests, etapa `Test offline media service`; Ubuntu Sync, Windows Sync e Playwright passaram; build/FlaUI foram skipped por dependência.
- Erro reproduzido no compilador: CS0165, variável local `end` possivelmente não atribuída no avaliador de intervalo do `SingingCorpusAnnotationCsvValidator.cs`. Causa: short-circuit de `&&` envolvendo parâmetros `out`.
- Correção em preparação no lote 14E-B1: inicializar `start` e `end` antes de executar as duas conversões finitas separadamente; depois calcular `validInterval`. Atualizar comentário XML para refletir as três colunas de identidade obrigatórias.
- Não retirar as validações novas: cabeçalho e cada linha devem conter `section_id`, `occurrence_id`, `layer`; início/fim devem ser monotônicos dentro de cada grupo. Fixtures negativas permanecem necessárias.
- Próximo gate: CI após correção deve passar OfflineTests em Linux/Windows, depois build/FlaUI. Não declarar 14E-B1 concluído antes de CI verde.


## 11/12/2026 — #3695: correção de compatibilidade dos fixtures 14E-B1

- CI #3695 / run `48832833077` / commit `07f928a9d4af65731c1eda9c3f6277900e7a6f5d`: FAILURE em cloud-worker-tests. O CS0165 anterior foi resolvido; os testes avançaram até encontrar um fixture antigo de intervalo sem `section_id`, `occurrence_id`, `layer`. Como o validador rejeita corretamente cabeçalho sem identidade antes de validar o intervalo, o teste não chegava à condição que pretendia cobrir.
- Ubuntu Sync, Windows Sync e Playwright passaram; build/FlaUI foram skipped pela falha de OfflineTests.
- Correção seguinte: atualizar fixtures de intervalo inválido e score inválido para incluir identidades válidas, preservando o foco de cada teste; corrigir também escapes de newline nos três novos fixtures de identidade para que escrevam CSVs reais em vez de texto com barra+n literal.
- Não afrouxar o validador. O próximo CI deve demonstrar que os testes negativos de cabeçalho/valor/monotonicidade e os testes anteriores de intervalo/score passam juntos.


## 11/12/2026 — CI #3696 aprovada e lote 14E-B2

- CI #3696 / run `48833149855` / commit `5f88c0eb05b3e0947fe9cf3d75475109565bae20`: COMPLETED / SUCCESS, seis jobs aprovados. Sync Ubuntu, Sync Windows, cloud-worker-tests, Playwright, build Windows e FlaUI passaram. Os OfflineTests passaram após corrigir os fixtures para incluir identidade nos casos que pretendiam testar intervalo/score.
- 14E-B1: validador C# agora exige `section_id`, `occurrence_id`, `layer` no cabeçalho e por linha; rejeita regressão temporal dentro do grupo de identidade. CI verde confirma estrutura e regressão automatizada, não precisão de anotação humana.
- 14E-B2 enviado em seguida: `annotations_to_json.py --require-identities` passa a exigir os três campos no CSV de referência e previsão e rejeitar valores vazios; modo exploratório legado permanece opcional. Testes Python cobrem CSV válido, cabeçalho ausente, valor vazio e preservação dos campos. Runbook de aceite atualizado para usar conversão estrita.
- Próximo gate: CI do commit 14E-B2. Após CI verde, auditoria final do runner/manifesto e critérios de aceite, depois 14F regressão final e pacote Equipe. A validação acústica real ainda depende de três gravações PT-BR autorizadas, letras exatas, duas anotações independentes + adjudicação e ensaio físico Windows/Holyrics em i5/Xeon.
- O catálogo de agentes gratuitos e a regra de oferta/consentimento para novos projetos permanecem em `docs/AGENT_REGISTRY_REUSE.md`; não afirmar que Kilo/OpenCode/Copilot/Antigravity foram executados no Lyravoxen. Nesta rodada, o agente externo comprovado continua sendo Claude Sonnet 5.5 via Railway/OpenHands, com uso/créditos, não gratuito.
