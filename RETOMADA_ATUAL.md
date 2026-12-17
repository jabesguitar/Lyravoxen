

## 08/12/2026 — Correção N7 de namespace + trust gate enviada; nova CI ativa

- Os runs #3071 Principal e #3072 Equipe falharam no build Windows por ausência de System.IO no novo orquestrador; cloud-worker-tests havia passado 21/21 em ambos. Causa corrigida adicionando using System.IO.
- Endurecimento aplicado junto: IAlignmentEngineTrustProvider passa a ser obrigatório para tornar adapter elegível; hashes em formato SHA-256 declarados pelo próprio adapter não bastam. Sem provider confiável, engines são excluídas com reason code. Teste fake apenas valida o filtro.
- Commits de correção: Equipe b21194adf84af5a17503b330775ae1559ef7ec0c; Principal 7f33eb048813cdb57f24dfd6c3e72354b63a9752.
- Novas CIs: Equipe #3073 / run 48179854068; Principal #3074 / run 48179991322. Ambas estavam em cloud-worker-tests, sem falhas, no último check; builds Windows ainda não haviam começado.
- N7.1/N7.2 continuam em validação, não declarar concluídos até ambos builds Windows SUCCESS. Não iniciar N7.3 ainda.


## N7.1/N7.2 — falha de build Windows identificada (08/12/2026)

- Principal #3071 / run 48178819789: cloud-worker-tests SUCCESS 21/21; build Windows FAILED por falta de using System.IO em AutonomousAlignmentOrchestrator.cs (File, Path, Directory, FileStream, IOException não resolvidos). O erro está no arquivo novo, não em serviços preexistentes.
- Equipe #3072 / run 48178824195: cloud-worker-tests SUCCESS 21/21; build estava em andamento no último check, mas o mesmo erro de namespace é esperado e será corrigido nas duas branches antes de nova validação.
- Correção pontual planejada: adicionar using System.IO; no orquestrador em ambas as branches. Revisar também o gate de confiança dos hashes de engine/model para não aceitar autodeclaração do adapter como prova de proveniência; sem trust provider de manifesto, engine deve ficar inelegível.
- N7.1/N7.2 ainda pendentes de build Windows SUCCESS nas duas variantes. Não iniciar N7.3.


## 08/12/2026 — N7.1/N7.2 implementados; CI em validação

- Código criado: src/Lyravoxen.Desktop/Services/AutonomousAlignmentOrchestrator.cs. Define IAutonomousAlignmentEngineAdapter, request/result/report, filtros de elegibilidade (canto, letra de referência, timestamps de palavra, idioma, instalação, licença conhecida e hashes SHA-256), cálculo de hashes reais de áudio/letra, staging por engine, limite de concorrência baseado em HardwareCapabilityService, timeout por engine, budget global, cancelamento e coleta shadow-only. Não altera cues/projeção/UI.
- Teste OfflineTests adicionado para dois adapters de teste, identidade exata, concorrência limitada e exclusão de licença desconhecida. Fakes só testam scheduler/contratos, não precisão musical.
- Equipe commit de implementação/teste: e21f5362d04d577ae87ff06c854e3c6fb4f72308; HEAD posterior observado 182de9283a3dff8a7a4156c2a37860b4d3d8f3e6 (mudança adicional no harness para executar TestAutonomousAlignmentEvidenceContracts; preservar e auditar antes de portar). Run #3072 / 48178824195: cloud-worker-tests SUCCESS 21/21; build Windows em andamento no último check.
- Principal commit de portagem seletiva: 5c8f4454916bda4d22ecf50dd267f6800af6e56c. Run #3071 / 48178819789: cloud-worker-tests SUCCESS 21/21; build Windows em andamento no último check.
- Correção de portagem: Principal OfflineTests.csproj e Program.cs foram restaurados do HEAD validado 8244d382 e receberam somente a referência/método/teste N7; referências preexistentes AsyncSemaphoreLease e RuntimeModelPathGuard preservadas. O run #3070 falhou porque uma portagem ampla substituiu essas referências; corrigido seletivamente em #3071.
- Run #3067 Team também falhou inicialmente por argumento ausente no fake AlignmentCandidate; fixture corrigido no commit e21f...; #3069 foi cancelado pelo commit seguinte. Não confundir esses runs intermediários com CI final.
- N7.1/N7.2 ainda NÃO estão concluídos: aguardam builds Windows de #3072 e #3071. N7.3 cache e N7.4 retry/report ainda pendentes. Próxima ação: confirmar CI e revisar elegibilidade/proveniência antes de ampliar o orquestrador; sem adapters reais ainda, não há sincronização autônoma real em produção.


## 08/12/2026 — Harness N6/N7: chamadas explícitas e correção de fixture

- Run #3067 / 48178040272 executou SHA antigo 0162c95b6143e2281f92302de86601b1ba6e18dc e falhou ao compilar Program.cs:1644: fixture AlignmentCandidate sem Metrics. O HEAD atual e21f5362d04d577ae87ff06c854e3c6fb4f72308 já tinha Array.Empty<AlignmentCandidateMetric>() nessa chamada; a falha é anterior ao HEAD.
- N7 já é chamado no corpo principal do harness e testa concurrency/identity/eligibility. TestAutonomousAlignmentEvidenceContracts existia apenas como função local não invocada. Correção adiciona chamada explícita após TestAutonomousAlignmentOrchestrator(root), para realmente executar os testes N6 no CI.
- Próxima CI deve validar HEAD e21f... + chamada explícita N6. Ainda não espelhar para Principal até confirmar o Equipe verde.


## N7 port — recuperação de diferenças pré-existentes na Principal (08/12/2026)

- A CI Principal #3070 / run 48178392896 revelou que a portagem inicial do OfflineTests.csproj da Equipe sobrescreveu referências específicas que já existiam na Principal (AsyncSemaphoreLease.cs e RuntimeModelPathGuard.cs). Isso gerou erros de compilação em TurboLyricsLocalService; não são erros do novo orquestrador.
- A portagem inicial de Program.cs também foi ampla demais. Correção: restaurar Program.cs e csproj da Principal a partir do HEAD validado 8244d382550a47adf71aec04de26c4e9ed4074d8 e aplicar somente o método/teste N7 e a referência do novo arquivo, preservando todas as diferenças legítimas da Principal.
- Nenhuma alteração de serviço de produção fora do orquestrador; comparar os arquivos funcionais compartilhados e preservar referências pré-existentes específicas da branch.


## N7.1/N7.2 — primeira CI encontrou erro de compilação no fixture (08/12/2026)

- Equipe run #3067 / 48178040272 falhou no build de OfflineTests: Program.cs linha 1644, CS7036, construtor AlignmentCandidate recebeu argumentos deslocados e não recebeu Metrics. Causa no fake adapter do teste, não no orquestrador em runtime.
- Correção pontual planejada: adicionar EngineId como segundo argumento do AlignmentCandidate no fixture; revisar assinatura completa e rerodar CI. Nenhum score fake será usado como prova acústica; fixture serve apenas para scheduling e identidade.
- Próxima ação: corrigir fixture na Equipe, validar, depois portar idêntico para Principal. Não iniciar N7.3 antes de N7.1/N7.2 compilarem nas duas variantes.


## N7.1 + N7.2 — implementação inicial planejada (08/12/2026)

- Escopo: criar AutonomousAlignmentOrchestrator.cs com interface adapter, request imutável, elegibilidade por canto/referência/word timestamps/idioma/licença/instalação/hash do código e modelo; hash SHA-256 exato de áudio e letra; staging por engine; concorrência limitada por hardware; timeout individual e budget global; cancelamento; validação de identidade do candidate; relatório shadow-only.
- Reutilizar HardwareCapabilityService para o limite de paralelismo. Engines não elegíveis são skip com reason code. Sem engine fake em runtime; testes de infraestrutura podem usar fake adapter.
- Arquivos previstos: src/Lyravoxen.Desktop/Services/AutonomousAlignmentOrchestrator.cs; tests/Lyravoxen.OfflineTests/Program.cs; tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj. Nenhum XAML/UI/layout/player/cues.
- Após implementação, rodar CI nas duas variantes e inspecionar os logs antes de continuar N7.3/N7.4.


## 08/12/2026 — Auditoria de continuidade e roteiro mestre

- Usuário pediu confirmar registro de decisões, propostas, comandos e lotes e avançar sem reiniciar.
- Criado docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md com lotes N7.1–N7.5, N8–N11 e sequência operacional.
- Equipe #3066 / run 48175843475 / SHA 02945cc2cabebb5c21e5efe8cfa4ea075115108f / SUCCESS.
- Principal #3065 / run 48175614579 / SHA 8244d382550a47adf71aec04de26c4e9ed4074d8 / SUCCESS. SHAs diferentes.
- Próxima etapa: N7.1 + N7.2, shadow-only, sem UI/layout/cues/projeção. Reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService.
## 08/12/2026 — N7.1 implementação autorizada pelo protocolo do projeto
N7.1 cria serviço isolado AutonomousAlignmentOrchestrator com adapters injetados, gates de capability/licença/idioma/singing/reference-lyrics, hashes SHA-256 exatos de áudio/letra, scheduling limitado, timeout/cancelamento, isolamento de erros e cache identity-aware com gravação atômica. Sem engine adapter real nesta etapa, sem WordCue gerado, sem promoção, sem UI/projeção. Testes fake provam só infraestrutura. N7.2 adaptará clients existentes após provar contratos; Qwen3-ASR e separação vocal automática seguem em N8.


## 08/12/2026 — Hardening N6 + J16 corrigido e CI concluída

- Última validação #3066 / run 48175843475: `COMPLETED / SUCCESS`, SHA `02945cc2cabebb5c21e5efe8cfa4ea075115108f`; ambos jobs `cloud-worker-tests` e `build` SUCCESS. 
- J16: falha foi divergência histórica entre branches. Equipe tinha versão de AtomicRuntimePromotion que limpava backups quando ativo válido; Principal tinha versão que preserva rollback. Portada versão segura da Principal à Equipe (blob SHA comum `3ed2b9ec861a83a91e41e277ef3d5833aa1ccf11`). Teste atualizado para exigir `false` e preservar backup completo + manifests órfãos quando runtime ativo é válido.
- Run intermediário #3063 Principal falhou em J16 antes de chegar ao N6; Equipe #3064 falhou pela implementação antiga; após sincronizar serviço e expectativa, #3065/#3066 passaram todos os testes e builds.
- N6 provenance hardening: métrica agora requer producer identity/version/hash, evidence artifact SHA-256, benchmark manifest SHA-256, evaluation method/version e calibration report; policy recebe `IAlignmentEvidenceTrustProvider`. Sem provider confiável configurado, BLOCKED. Test provider é fake e só testa a lógica.
- Commits: hardening Equipe `93724c163e27591ef28b5ca95ecab02d5c6c807c`, Principal `acd748c4343ed9cd8d6ff4d2ccc1660bab1b9ed1`; Equipe J16 `05d11ccf61627894f94d067300f0af802a3bf3d3`; Principal J16 `05d11ccf61627894f94d067300f0af802a3bf3d3`. CI final: Equipe `02945cc2cabebb5c21e5efe8cfa4ea075115108f`; Principal `02945cc2cabebb5c21e5efe8cfa4ea075115108f`.
- Artefatos da compilação final:
| Artefato | ID | Bytes | SHA-256 |
|---|---:|---:|---|
| Lyravoxen-Equipe-Windows-x64 | 16224337583 | 88157713 bytes | 8df11c9d310b628aa952080df995d90d354688d85fe0882e0271e669d58ea4b7 |
| Lyravoxen-Equipe-Windows-x64-portable | 16224786767 | 88155503 bytes | 325ee5b2a8d17880b1af47e01e25a920258415c2961359557afc7bc0d3cd8568 |
| Lyravoxen-Equipe-Installer-Windows-x64 | 16224192726 | 62649690 bytes | 33eb7ce28a2ee712659c64a8653a3b6561ca04d483f48830a8aa1ad7d223601b |
- Nenhuma mudança de layout/XAML/UI; nenhuma aplicação automática de timeline. Score de sincronismo musical permanece 92/100, ainda dependente de corpus acústico cantado PT-BR e aceitação física.
- Próximo trabalho: N7, orquestrador local-first em shadow, reusando EngineExecutorContract/WorkerProcessLifecycle/HardwareCapabilityService, com adapters elegíveis por capabilities/licenças, concorrência limitada, timeout/cancelamento, retries e cache idempotente. Antes de iniciar, verificar Actions quiescente. N8 será adapter real Qwen3-ASR e separação vocal automática licenciada; Turbo-Lyrics continua fora do fluxo automático até esse stem estar disponível.


## 08/12/2026 — Divergência Principal/Equipe encontrada em AtomicRuntimePromotion

- #3064 Equipe voltou a falhar em J16 após ajuste de teste. A inspeção direta dos branches identificou causa real: `AtomicRuntimePromotion.cs` não era igual. Equipe ainda apagava backups completos quando `isActiveValid()` retornava true; Principal já preservava rollback material e retornava false.
- Teste sincronizado sozinho não bastava. Correção: portar implementação segura da Principal para Equipe, preservar material de rollback quando runtime ativo válido, e rodar nova CI. Não tocar N6 contracts nem UI/layout.
- Esse achado evidencia que a sincronização entre branches precisa comparar serviços funcionais, não só arquivos N6 recém-criados.


## 08/12/2026 — CI 3063: falha antiga J16 identificada e expectativa alinhada à política atual

- Principal run #3063 / 48175078896 falhou no teste pré-existente J16 em TestInterruptedRuntimePromotionRecovery, Program.cs:120. Não falhou no novo N6: o harness encerrou antes de alcançar o teste N6.
- O código atual de AtomicRuntimePromotion.RecoverInterruptedPromotion retorna false imediatamente quando isActiveValid() é true, e seu comentário diz expressamente que NÃO remove material de rollback durante recovery para preservar pares em caso de falha de filesystem. A falha era o teste exigir limpeza de staleBackup e staleManifest, comportamento incompatível com a política implementada.
- Equipe #3062 / 48174984870 estava em andamento no último estado consultado; conferir run/resultado antes do próximo push.
- Escopo corretivo: somente Program.cs, caso J16 alterado para confirmar false e preservar diretório backup, manifesto e manifesto órfão quando runtime ativo válido. AtomicRuntimePromotion não é alterado. Portar idêntico às duas branches em commit consolidado. N6 provenance gate fica intacto.


## 08/12/2026 — N6 provenance hardening: implementação enviada

- N6 foi reforçado: toda métrica exige produtor/versão, SHA-256 do producer payload, evidence artifact, benchmark manifest, evaluation method/version e calibration report. O validator verifica os hashes e os vínculos com a attestation do bundle.
- PromotionPolicy agora exige IAlignmentEvidenceTrustProvider externo e attestation que vincule calibration id, report hash, benchmark manifest hash, evaluator id/version. Sem provider, retorna BLOCKED. O provedor de teste é fake e só verifica a lógica; não é um validador real de benchmark nem prova de qualidade acústica.
- Arquivos alterados neste escopo: AutonomousAlignmentContracts.cs e OfflineTests/Program.cs; testes atualizados para ausência de trusted provider bloqueada e fake provider de teste. Sem UI/layout/player.
- Próxima ação: espelhar o mesmo commit nas duas branches via Git Data API (um commit por variante), executar #CI; em caso de regressão corrigir e revalidar. N7 só começa após esse gate estabilizar.


## 08/12/2026 — Hardening da proveniência do N6 antes do N7

- Pedido vinculante: o usuário não quer alinhar/corrigir palavras e timestamps manualmente; a integração deve detectar conflitos e reprocessar automaticamente. Não promover uma métrica declarada pela própria engine sem proveniência verificável.
- Auditoria do N6 identificou risco: AlignmentCandidateMetric.Value e CalibrationId eram inseridos pelo candidato/adaptador, sem prova de quem calculou o score ou qual artefato/relatório sustentou o valor. Um adapter poderia preencher score alto; por isso não conectar N6 a produção.
- Alteração planejada antes do código: acrescentar provenance record por métrica (producer id/version/hash, evidence artifact SHA-256, benchmark manifest SHA-256, evaluation method id/version e calibration id); validator exige provenance coerente com bundle; promoção exige trust provider externo configurado, que confirme o relatório de calibração/holdout. Sem provider confiável, promoção deve continuar BLOCKED. O teste positivo usa fake trust provider somente para testar a função, não prova evidência acústica.
- Arquivos de código planejados: AutonomousAlignmentContracts.cs, tests/Lyravoxen.OfflineTests/Program.cs; csproj só se arquivos auxiliares forem criados. Portar igualdade para Principal/Equipe em um commit consolidado por branch; não tocar UI/layout/player.
- Contexto N7: infraestrutura deve reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService; N7 apenas coordena em shadow, sem auto-promoção nem aplicação a projeção. Engines Qwen3-ASR e separador vocal serão adapters posteriores em N8; Turbo-Lyrics não pode depender de seleção manual do stem.


## 08/12/2026 — N7 orquestrador: intenção e escopo pré-registrados

- Pedido: IA deve sincronizar sem exigir edição manual; engines precisam trabalhar juntas e se corrigir, com fallback/reprocessamento automático e resultado honesto quando não houver evidência.
- N6 foi aprovado nas duas branches no run #3060 (Equipe) e #3061 (Principal), ambos jobs cloud-worker-tests e build SUCCESS, com três artifacts por variante.
- Próximo lote N7 registrado em docs/N7_AUTONOMOUS_ALIGNMENT_ORCHESTRATOR_PLAN.md. Prevê orquestrador local-first, idempotente, adaptadores por capability/licença, concorrência limitada, cancelamento/timeouts, retries locais limitados, cache por SHA-256 e diagnósticos em shadow.
- N7 explicitamente não muda UI, layouts, projeção, fluxo de Pedidos/Biblioteca ou auto-promoção. Turbo-Lyrics ainda depende de vocal stem; seleção manual pelo operador não deve permanecer no fluxo final, então separador automático fica em N8.
- Próximos arquivos de código propostos: AutonomousAlignmentOrchestrator.cs (+ AlignmentRetryPlanner.cs se necessário); adicionar testes e csproj. Testes com fake adapters apenas para orquestração, nunca para afirmar precisão acústica.
- Antes de código N7, pré-registrar caminho e plano no RETOMADA/MEMORIA de ambas variantes e commitar documentos primeiro. Actions deve estar quiescente por cancel-in-progress.
## 08/12/2026 — Lote N6 implementado: contratos e gate de promoção

- Requisito vinculante do usuário: sincronização manual palavra/timestamp não pode ser o fluxo normal. Objetivo é orquestração de engines que se verificam, refinam e reprocessam automaticamente. Ajuste manual fica só como diagnóstico excepcional; em baixa evidência, não inventar sincronismo.
- Implementação N6 em ambas variantes: `AutonomousAlignmentContracts.cs` define capacidades/licenças/idiomas, candidates, métricas separadas, evidência de áudio/letra, retry plan, decisão de promoção e validator.
- `AutonomousAlignmentPromotionPolicy` exige holdout pré-registrado, ID de calibração exato, diversidade de pelo menos duas engines independentes e métricas calibradas acústica/temporal/estrutural. Gate bloqueado sem todas as provas. Esta fase NÃO promove resultados reais; teste positivo é apenas sintético de política.
- `Lyravoxen.OfflineTests.csproj` inclui contrato novo e `Program.cs` tem testes para áudio/letra divergentes, revisão/licença ausente, hashes, duração, timeline, métricas NaN, timeout, falta de diversidade, calibração/holdout ausentes e cenário sintético completo.
- Equipe commit código: `c872af030edee9a7247dd3c8e13618163440d5a1`; csproj `278d869b419b5d7dfb0debc8c8958248a47294f2`; testes `25e9f09e0a13cdf12e1c5acf451cd7066edf890e`.
- Principal commit código: `0a95b53b60101873592ed9d1e765607f6208c87e`; csproj `b504645282462603d0ba8ff2208885c46fbb256d`; testes `acc0012dfa6d08f4b234f6fdaaa9d9c41ae5f233`.
- CI Equipe #3060 run `48172256783`: `cloud-worker-tests` SUCCESS; build ainda ativo em `Build Windows installer`. Artefatos: Windows x64 ID `16220944861`, portable ID `16224290037`; installer pendente no último checkpoint.
- CI Principal #3061 run `48172266523`: run COMPLETED SUCCESS, `cloud-worker-tests` e `build` SUCCESS. Artefatos: x64 ID `16221304564`, portable ID `16224005351`, installer ID `16223142764`.
- Score funcional musical permanece 92/100; sem aumento por contrato/testes sintéticos. N6 implementa fundação contratual; não faz integração real, separação vocal ou auto-promoção.
- Próximo lote N7: auditoria final dos serviços e contratos, criar orquestrador de jobs idempotente/cancelável, adaptadores para engines existentes (WhisperX, mVocalToolkit, Turbo-Lyrics apenas se houver stem automático), shadow report e retry planner. Não ligar produção/projeção nesta etapa. N8 inclui adapter real Qwen3-ASR e separação vocal licenciada/gerenciada.
- Preservar layout Principal à esquerda e Equipe à direita. Não alterar main, não mesclar. Verificar se Actions está quiescente antes de novo commit por cancel-in-progress.
## 08/12/2026 — N6: requisito de sincronização autônoma multi-IA (registro de continuidade)

- Pedido explícito do usuário: sincronização de letras não deve depender de correção manual de timestamps/palavras como etapa normal. Objetivo do produto: máquina de inteligências integradas, que confronte resultados, corrija/reprocesse automaticamente e prepare timeline pronta para projeção. Revisão manual apenas como contingência excepcional; se qualidade insuficiente, não inventar sincronismo.
- Build #3055 Equipe / run 48168097109 / SHA 759eb31871e25151819215dc9b68c74ec3b272c9 SUCCESS nos jobs cloud-worker-tests e build; três artefatos verificados.
- Build par #3054 Principal / run 48168007266 / SHA 8dcf925f11f7984bcf05213be8b9834dd0d7fbe1 SUCCESS nos mesmos dois jobs; três artefatos verificados.
- Falhas anteriores N5: Principal #3052 e Equipe #3053 falharam na assertion que exigia igualdade exata de 50ms em double. Logs confirmam assertion N5; alteração seguinte usa tolerância abs(delta-50)<0.001. #3054/#3055 passaram. A correção é do teste numérico, não constitui evidência acústica real.
- Achado de arquitetura: LyricEngineShadowRouter continua explicitamente shadow-only, mantém cues originais e NeedsReview=true; VocalAlignmentComparisonService apenas compara timelines já produzidas; parsers mVocalToolkit/Turbo-Lyrics permanecem review-only. Não há promoção automática/orquestração de retries demonstrada.
- Novo documento de especificação registrado: docs/AI_AUTONOMOUS_SYNC_N6_SPEC.md (commit documental b54625769d937095bf8dfbf33624ae65b8f90f6c). Define contrato de evidências, orquestrador, adaptadores, retry plan, refinamento acústico, política calibrada de promoção, projeção automática e lotes N6–N14.
- Pesquisa técnica: Qwen3-ASR upstream declara suporte a Portuguese, Singing Voice e Songs with BGM; Qwen3-ForcedAligner upstream declara áudio speech, portanto é apenas experimental até benchmark de canto. Singhouse/lyricsync oferece referência de arquitetura CTC ensemble, mas aplicativo AGPL-3.0-only; não copiar código sem revisão. Demucs original está arquivado desde 01/01/2025; avaliar alternativa mantida antes de escolhê-lo como novo componente. 
- Score musical permanece 92/100; sem aumento por CI sintética, pesquisa ou spec.
- Próxima ação: auditar os pontos de entrada reais e clientes em Ao Vivo/Próxima Música/Pedidos/Biblioteca; implementar N6 contrato canônico + testes em shadow; depois N7 orquestrador. Não integrar promoção na projeção até calibração acústica PT-BR.
- Não alterar main, não fazer merge, preservar XAML/posições das variantes Principal e Equipe; espelhar código e testes nas duas branches. Antes de novo push, verificar workflows ativos por causa de cancel-in-progress.



## CI do Lote C6a — acompanhamento (feature/ai-sync-equipe-right)
- Commit funcional testado: `cdc94866c60a4996ee6710cc4b34dd798aed5cb7`.
- GitHub Actions run #2696, ID `47905240613`, foi criado e confirmado para o SHA exato acima.
- Job `cloud-worker-tests` iniciou; os passos concluídos até a última consulta foram: continuity_guard, setup .NET, Test offline media service (inclui os novos casos C6a), Help coverage, C# static checks, AI layout parity, asset integrity, WhisperX evaluator e Cloudflare Worker.
- Playwright Chromium estava em instalação; os testes de formulário e página remota ainda estavam pendentes. O job Windows build depende da conclusão do job cloud e ainda não iniciou. Nenhum artefato foi publicado nessa leitura.
- Não declarar CI terminal success nem pacote pronto até confirmar o run completo e os três artefatos.



## Lote C6a — regressão de fronteiras do WordCueTimelineValidator (07/12/2026)
- O histórico recuperado não contém definição inequívoca de escopo para um lote chamado C6/C6a; para não inventar uma decisão anterior, este commit registra um sublote novo e explícito de robustez do sincronismo.
- Implementação: `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` agora compila diretamente `WordCueTimelineValidator.cs`; `Program.cs` ganhou cinco grupos de assertions para: aceitar exatamente 80 ms de sobreposição; rejeitar sobreposição superior a 80 ms; rejeitar duração zero; rejeitar início negativo; rejeitar limites de sobreposição NaN, infinito ou acima de 0,5 s.
- O código do validador de produção não foi alterado; a cobertura exercita a implementação existente sem alterar limiares nem layouts.
- Commits funcionais espelhados: Principal `b19d7d5ae2d5da6bdec2f0009b85a912440f3484`; Equipe `cdc94866c60a4996ee6710cc4b34dd798aed5cb7`.
- Os arquivos de teste/projeto foram idênticos nas duas branches antes da alteração e foram espelhados com o mesmo conteúdo.
- Verificação CI por SHA consultada imediatamente após o push: nenhum run associado aos dois commits ainda; não declarar teste compilado/aprovado. Ambiente desta sessão não possui dotnet instalado, portanto a execução local de `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release` não foi possível.
- A pontuação musical permanece 92/100. Testes de fronteira não substituem B2 acústico com gravações reais nem aceite físico.
- Próxima ação: obter CI nos dois SHAs, verificar resultado do teste offline e build Windows. Se CI não iniciar, investigar o evento de push/Actions antes de novo commit; não empilhar commits.

## Estado dos lotes C6/C7
- Não foi localizada definição histórica verificável para C6/C7 nas memórias recuperadas ou nos documentos atuais; C6a acima é uma divisão técnica nova, não uma reconstrução de decisão do usuário.
- Continuar demais lotes documentados no roadmap: S (sync) e V (multimídia), com prioridade para fluxo B2 e robustez do motor musical.


## RETOMADA — auditoria de CI/IA (07/12/2026 16:43 BRT)

### Situação verificada
- Último HEAD documental anterior à auditoria: `8c6d1183002ba467b1ff9b7147e7436115f17333`. Novo commit documental da auditoria: `cb4a66572646edd4e095f7a267211fd3188d6e47` (MEMORIA_CONTINUA blob SHA `a9c21e496d02e27e776d8a1af210a00bce6285d1`). Nenhum código foi alterado neste registro.
- Último SHA de código/teste conhecido: `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- Runs #2691/#2692 queued em SHAs anteriores e retornam zero jobs. Runs #2693/#2694 startup_failure na Equipe e zero jobs; nenhum artefato.
- Workflow Windows build ativo; concurrency cancel-in-progress=true. Evitar pushes concorrentes.
- Status público GitHub Actions consultado em 07/12/2026 estava operacional; causa específica dos startup_failure não determinada.
- docs/CONTINUITY_AND_QUALITY_PROTOCOL.md ausente (404) na branch.
- Motor musical 92/100; B2 acústico real e aceite físico Windows/Holyrics ainda não executados.
- Gerenciador AI upgrade e runtime visual/serviços de workflow não comprovados como implementados.

### Próximo passo obrigatório
1. Verificar detalhes de fila/runners no GitHub Actions para #2691/#2692 e histórico de startup_failure #2693/#2694.
2. Quando o gatilho puder ser executado sem alterar HEAD nem cancelar execução, rodar workflow_dispatch uma vez por branch e confirmar o SHA exato.
3. Só entregar quatro artefatos Windows (Principal/Equipe instalável + portable) quando existirem em runs aprovados correspondentes às variantes atuais.
4. Executar B2 no PC com três gravações autorizadas PT-BR, letras exatas, duas anotações independentes e adjudicação; depois validar Windows 10/11 e projeção Holyrics.

Não marcar TESTAR REAL verde enquanto qualquer gate estiver faltando.


## Estado operacional final desta sessão — validação pendente de runner (2026-12-07)
- Comando de retomada salvo em `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md` nas duas branches.
- Último código/teste Principal: `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe: `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`. HEADs de branch atuais são posteriores por commits exclusivamente documentais: Principal `87c3d47303b50b126d9292f3bc24ca6b84fd9273`; Equipe `b03518fba64eec71f9f093419e24fb6362a13e3b`.
- Actions: Principal #2691/run `47899693284` continua queued no SHA antigo `f30298bdff63a1b25829f4005020550b86d2677d`. Equipe #2692/run `47899698240` continua queued no SHA antigo `5cbc214b170640bef1df32d800c3d9236a00d925`; Equipe #2693/run `47900524136` terminou `startup_failure` no SHA `b3a747aef1369b744748407dd73201c33f85e550`, sem jobs executados. Nenhum desses runs valida os SHAs de código/teste finais.
- Não repetir pushes nesta rodada para evitar agravar o enfileiramento. Próxima sessão deve primeiro inspecionar Actions/runner e validar o HEAD de código atual, sem mexer no conteúdo aprovado. A CI #2689 é SUCCESS apenas para o SHA anterior de testes lexicais, não para a correção de versão/métrica.
- Artefatos #2689 (Principal) e #2688 (Equipe) permanecem disponíveis para os respectivos SHAs anteriores; não tratá-los como build da correção final.


## HEAD final desta rodada e CI exata pendente (2026-12-07)
- Últimos commits de código/teste após correção de versão e métrica lexical: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`. O último commit adiciona teste de tokens recebidos fora de ordem, garantindo ordenação temporal antes do alinhamento.
- HEADs atuais confirmados: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- A consulta de Actions não mostra run associado a esses SHAs. Runs #2691 (47899693284) e #2692 (47899698240) continuam queued e referem-se a SHAs anteriores `f30298bdff63a1b25829f4005020550b86d2677d` e `5cbc214b170640bef1df32d800c3d9236a00d925`; não podem validar o HEAD final. #2690 também queued em SHA anterior. Não declarar correção de versão/métrica validada por CI até uma execução terminal no SHA atual de cada branch.
- Última CI terminal comprovada: Principal #2689/run `47899565049` SUCCESS no SHA `db6bddf757d6adb8578e1e80309e05433a027943`, artefatos Principal IDs `16094843870`, `16095677398`, `16096546692`; Equipe #2688/run `47894211728` SUCCESS no SHA anterior `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`, artefatos IDs `16094440452`, `16091864874`, `16093411703`.
- O build #2689 valida os testes lexicais anteriores, mas não inclui a correção de versão/métrica final. Não usar esses artefatos como release da correção nova.
- Progresso oficial permanece 92/100; nenhuma evidência acústica real ou aceite físico foi adicionada.


## Correção do perfil IA e situação da validação final (2026-12-07)
- Correção aplicada nas duas branches: o identificador do motor foi alinhado ao pacote fixado Whisper.NET 1.8.1 (antes havia string 1.9.1 incorreta); quando WhisperX é aceito, a métrica textual persistida agora vem da própria cobertura lexical do resultado final WhisperX, não da média do rascunho ASR anterior; a descrição distingue cobertura de palavras de similaridade lexical. Nenhuma dessas métricas é confiança acústica calibrada. NeedsReview permanece obrigatório.
- Adicionado guard em `tests/csharp_lint.py` para versão, proveniência da métrica e texto de relatório.
- Commits da correção funcional: Principal `21b167f7ed8a1f70fe9d49cbe2c8bffc1523df10`; Equipe `d12e53b0ed29d957993777d98a3ccad1c213e3be`. Clarificação e teste estático final: Principal `f77832898aafbc29bae596fa8a791bd38d929500` e `f172075eeea125c64cc50104330e5d9a313a19e9`; Equipe `b3a747aef1369b744748407dd73201c33f85e550` e `7f185c2bdcc8e07d585e4cc160a27a4aeaa4e44b`.
- Cuidado de CI: #2691 Principal (run `47899693284`) está queued no SHA anterior `f30298bdff63a1b25829f4005020550b86d2677d`; #2692 Equipe (run `47899698240`) queued no SHA anterior `5cbc214b170640bef1df32d800c3d9236a00d925`. Os HEADs atuais são Principal `f172075eeea125c64cc50104330e5d9a313a19e9` e Equipe `7f185c2bdcc8e07d585e4cc160a27a4aeaa4e44b`; não há ainda run visível associado a esses HEADs. Não declarar esta correção validada por CI até haver runs terminais exatamente nesses SHAs.
- Principal #2689 / run `47899565049` completou SUCCESS no SHA anterior de testes lexicais `db6bddf757d6adb8578e1e80309e05433a027943`, com três artefatos IDs `16094843870`, `16095677398`, `16096546692`; não são os pacotes da correção de versão/métrica.
- Engine continua 92/100; B2 e aceite físico ainda pendentes. Não atribuir pontos por correção de metadados nem por testes sintéticos.


## CI de regressão lexical PT-BR — Principal #2689 (2026-12-07)
- Run `47899565049`, HEAD testado `db6bddf757d6adb8578e1e80309e05433a027943`: `completed/success`; jobs cloud-worker-tests e build SUCCESS.
- A suíte de mídia offline, Ajuda/F1, C# static checks, paridade IA, assets, avaliador WhisperX, Worker, formulário público, página remota móvel, Restore, build nativo, WPF, timeline e empacotamento concluíram sem falhas.
- Artefatos novos e não expirados: Windows x64 ID `16094843870` (87.941.626 bytes); Portable ID `16095677398` (87.942.860 bytes); Installer ID `16096546692` (62.503.461 bytes).
- Estes pacotes incorporam a bateria nova de testes lexicais do WordCueAligner. A Equipe #2690 está queued para validar o mesmo conjunto. Nenhum ponto de precisão acústica foi concedido; engine 92/100.


## Auditoria de consistência do motor — achado para correção após CI #2689/#2690 (2026-12-07)
- Em `MainWindow.AiSyncProfiles.cs`, a versão persistida como engine para o caminho ASR declara `whisper.net-1.9.1-token-timestamps`, mas o `.csproj` das duas variantes fixa Whisper.NET 1.8.1. Corrigir o identificador para 1.8.1 para que cache/diagnóstico não atribua versão falsa.
- Quando `forcedAlignmentUsed` é true, o perfil substitui os tempos pelos cues WhisperX, mas `SyncProfile.Confidence` continua escolhendo a média de similaridade dos alinhamentos manuais anteriores quando `_manualDraftWordAlignmentCount > 0`. O perfil pode, portanto, salvar métrica textual que não corresponde ao conjunto final de cues. Corrigir para usar `forcedAlignmentResult.LexicalCoverage` quando o WhisperX foi realmente aceito; manter o valor explicitamente descrito como cobertura/similaridade lexical, nunca confiança acústica.
- Melhorar `ReferenceDescription` para distinguir cobertura de quantidade de palavras (`Words.Count / ExpectedWordCount`) de similaridade lexical retornada pelo worker. Não alterar limiares nem promover NeedsReview.
- Adicionar guard estático em `tests/csharp_lint.py` para impedir divergência entre versão do pacote e engine version, e garantir que o caminho forced-alignment use sua própria cobertura lexical.
- Não enviar esta correção enquanto #2689 Principal e #2690 Equipe estiverem em execução, para não cancelar CI. Os dois runs cobrem a bateria nova de testes lexicais adicionada nas branches.


## Lote de regressão lexical PT-BR — testes adicionados (2026-12-07)
- O harness `tests/Lyravoxen.OfflineTests` agora compila diretamente `WordCue.cs` e `WordCueAligner.cs` e cobre: normalização de acentos mantendo texto da letra, preservação de timestamps, omissões sem timestamps inventados, fuzzy match somente para palavra longa e acima do limiar, palavras curtas sem fuzzy, timestamps inválidos ignorados, pontuação e referência vazia.
- Commit-base multi-arquivo: Principal `f30298bdff63a1b25829f4005020550b86d2677d`; Equipe `2b1874763a3c9b0e51b6ac3564d07dbd51c03d92`. Complemento que dispara CI: Principal `db6bddf757d6adb8578e1e80309e05433a027943`; Equipe `5cbc214b170640bef1df32d800c3d9236a00d925`.
- Principal run #2689 / 47899565049 iniciou e passou os testes estáticos, paridade, integridade de assets e avaliador WhisperX; Playwright ainda em andamento na última consulta. Equipe ainda sem run visível para o HEAD novo, deve ser disparada/confirmada antes de aceitar paridade.
- Esses são testes lexicais/sintéticos do alinhador; não medem precisão acústica. Engine continua 92/100 e B2 ainda precisa de gravações reais e duas anotações humanas independentes.


## 2026-12-07 — Backlog de excelência IA e sincronismo ampliado
- Nova solicitação do usuário: avaliar as tecnologias adicionais e engenharia reversa legal de soluções abertas; ampliar melhorias do Assistente IA e priorizar sincronismo de letras; buscar qualidade máxima/10 de 10 por dimensão; preservar todas as ideias e progresso no GitHub e gerar comando de retomada ao fim.
- Criado `docs/AI_MULTIMODAL_AND_SYNC_QUALITY_ROADMAP.md` (commit do documento: Principal `e72a5bc9f69b8b4b5879f147c1f274858fdc90ff`; Equipe `7576f883b1b07b8bbe4214a45adaa7c86eaf931d`). Contém inventário open-source e licenças, arquitetura multimídia, roteiro de sincronismo, métricas B2, critérios de segurança, scorecard 10 dimensões, lotes e limites legais de engenharia reversa.
- Tecnologias analisadas: WhisperX BSD-2, stable-ts MIT, Montreal Forced Aligner MIT, whisper-timestamped AGPL-3 (não integrar sem revisão), whisper.cpp MIT, Demucs MIT, librosa ISC, Basic Pitch Apache-2.0, FFmpeg com licença dependente do build; ComfyUI GPL-3.0, templates MIT, Wan2.2 Apache-2.0, LTX-2 código Apache-2.0 com pesos sujeitos a termos próprios, FLUX com licença por checkpoint.
- Nenhuma nota 10/10 atribuída ainda; a escala exige métricas e evidências. A engine musical permanece 92/100 até evidência acústica humana e aceite físico.
- Estado: pesquisa/planejamento registrado; integração de tecnologias adicionais ainda não executada. Próximo passo é auditoria comparativa dos pontos de integração do motor existente e execução dos lotes com testes.
## Pré-registro técnico — Assistente IA multimídia v1 (2026-12-07)

**Pedido do usuário confirmado:** transformar a aba Assistente IA de pesquisa apenas em um espaço de pesquisa + geração de imagens + geração de vídeos, com alta qualidade possível; disponibilizar opção JSON em Portable/EXE sem exigir que o usuário abra/edite JSON; não depender de PowerShell ou configuração manual.

**Decisão técnica de arquitetura (proposta do agente, ainda sem declarar integrada):**
- Manter Biblioteca offline, Pesquisa online/WebView2 e preparação Whisper/WhisperX musical intactas.
- Adicionar áreas internas Imagem e Vídeo ao painel Assistente IA já existente, sem mexer em `MainWindow.xaml`, no layout superior ou na geometria independente Principal/Equipe.
- Manter interface de backend visual abstrata para permitir motores locais e eventuais provedores online opcionais.
- Começar com runtime ComfyUI portátil oficial, instalado/download pelo próprio aplicativo a partir dos links de releases oficiais documentados em `Comfy-Org/ComfyUI/docs/installation.md` (não incluí-lo no instalador/portable-base). Não fixar versão, tamanho ou SHA-256 até consultar a release/asset efetivamente resolvida; a API de releases do suposto repositório `ComfyUI_windows_portable` não foi confirmada. Selecionar NVIDIA/AMD/Intel e legacy cu126 conforme hardware. A distribuição do Core é GPL-3.0 e exige análise de conformidade antes de qualquer redistribuição/combinação.
- Template oficial de workflows ComfyUI é MIT; incluir JSON pequeno de presets com licença/atribuição MIT, mantendo versão/hash de origem. Importar/exportar por botões simples. JSON de fluxo não é vídeo/imagem; é configuração editável do processo. Não executar JSON arbitrário sem validação/allowlist.
- Imagem local candidata: FLUX.2 Klein 4B (4B parâmetros, Apache-2.0, texto-para-imagem e edição de imagem/referências; ~13 GB VRAM indicado pelo fornecedor). Não baixar/embutir sem confirmação de licença/compatibilidade e avaliação de armazenamento.
- Vídeo local inicial candidato: Wan2.2 TI2V-5B (Apache-2.0, texto/imagem para vídeo, 720p/24fps, arquivo principal 10GB na fonte de template; VRAM alta e perfil de execução a medir). Wan 3.0 e LTX-2.5 encontrados nos templates atuais como API nodes de serviços hospedados, não são candidatos a geração local gratuita. LTX-2.5 também tem licença de pesos separada.
- Detectar GPU/vendor/VRAM, RAM e disco; não prometer local generation em hardware incompatível. Perfis (NVIDIA/AMD/Intel/CPU) só serão anunciados se o runtime/modelo real suportar. Sem GPU, oferecer aviso e rota online só opcional, com credenciais/termos/custos explícitos.
- Runtime, modelos e dados visuais devem estar numa pasta VisualAI isolada, nunca no ambiente Whisper/WhisperX. O aplicativo gerenciará instalação, hash, extração segura, início/parada do servidor localhost, health-check, progresso/cancelamento/reparo, sem exigir PowerShell do usuário.
- Não integrar Comfy Desktop AGPL como produto embutido sem licença comercial ou publicação de código exigida. Preferir runtime oficial portátil baixado diretamente pelo usuário via app, com avisos/licenças; exigir revisão jurídica antes do produto público.
- Engenharia reversa fica limitada a código aberto, documentação, APIs e formatos publicados. Proibido contornar DRM, autenticação, licença, API privada ou proteção de acesso.

**Arquivos planejados para a primeira entrega de código (apenas após este pré-registro):**
- `src/Lyravoxen.Desktop/Services/VisualAiRuntimeService.cs` — detecção/paths/manifesto/instalação/start/stop/health check.
- `src/Lyravoxen.Desktop/Services/VisualAiWorkflowService.cs` — catálogo/presets/validação JSON/import/export e submissão API allowlisted.
- `src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs` — somente acrescentar duas subáreas WPF internas em Imagem e Vídeo, sem alterar a Pesquisa/Biblioteca nem dimensões globais.
- `src/Lyravoxen.Desktop/MainWindow.Help.cs` — Ajuda/F1 da aba IA, import/export, hardware, modelos e licenças.
- `src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj` — conteúdo dos presets JSON e referências necessárias (apenas dependências com licença compatível e verificada).
- `assets/visual-ai/workflows/*.json` e `assets/visual-ai/manifest.json` — presets pequenos versionados e atribuição/licenças.
- `tests/visual_ai_contract_tests.py`, atualização de `tests/csharp_lint.py`, `tests/asset_integrity.py`, `tests/help_coverage.py`.
- Espelhar lógica e testes nas duas branches oficiais. Não editar `MainWindow.xaml`, `RemoteControlServer.cs`, Worker, pedidos, biblioteca musical, ou layout geometry neste lote sem dependência provada.

**Critérios de aceite v1:** runtime detectável/gerenciável sem comandos externos; API apenas loopback; instalação com hash; cancelamento/reparo; JSON válido e inválido tratado com segurança; fila e progress real; saída salva em diretório do usuário; Help/F1 cobre cada controle; os quatro pacotes/duas branches passam CI.

**Progresso:** a métrica oficial do motor musical continua 92/100. IA multimídia recebe métrica separada após primeiro código funcional. D1 CI #2687/#2688 e os artefatos (seis IDs) constam no estado consolidado. Sem merge ou edição de main.

---

# LYRAVOXEN — ESTADO ATUAL CONSOLIDADO (07/12/2026)

> Leia primeiro `AGENTS.md`. Este bloco é o resumo vigente; o histórico abaixo é cronológico e pode conter estados antigos devidamente datados.

## Estado vigente
- Escopo: Windows AI Music Sync nas branches oficiais `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe).
- D1: concluído por CI terminal. Principal #2687/run `47894204040` SUCCESS, build SHA `4ac141fd2ce93f9804d50b142cd4df35df6fb41d`. Equipe #2688/run `47894211728` SUCCESS, build SHA `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`. Cada execução publicou build Windows, Portable ZIP e Installer EXE; seis IDs/tamanhos constam abaixo.
- Correção D1: `System.Windows.Controls.ComboBox` explícito no seletor WPF; regressão protegida pelo `tests/csharp_lint.py`.
- Motor musical: 92/100. CI não acrescenta ponto de precisão. Pendente B2 (três gravações autorizadas pt-BR, letras exatas, duas anotações independentes, adjudicação, duas execuções cada, cobertura/omissões/extras, mediana/P95/drift/CPU/RAM/tempo) e aceite físico Windows/Holyrics/projeção (2 p.p.).
- Assistente IA atual: Biblioteca offline + Pesquisa online WebView2. Não é chatbot geral nem gerador de mídia. Foi solicitado ampliar com geração de imagem e vídeo, pesquisa e workflows JSON simplificados.
- Pesquisa multimídia: ComfyUI possui API HTTP/WebSocket e workflow JSON documentados, licença GPL-3.0; FLUX.1 Schnell modelo Apache-2.0; Wan2.2 TI2V-5B Apache-2.0 (24GB VRAM documentados para 720p); LTX-2.5 pesos sob Community License. Runtime/pesos não são empacotados no instalador base até revisão de licenças e experiência de provisionamento.
- Não expor JSON bruto como requisito: botões simples Importar/Exportar fluxo; fornecer presets; validar schema/versão/nós antes de executar.
- Usuário não executará PowerShell. Runtime visual deve ser instalado/gerenciado pelo aplicativo, com progresso/cancelar/reparar e nenhuma falsa indicação de capacidade em hardware incompatível.
- Preservar layouts aprovados e separar totalmente IA visual do pipeline Whisper/WhisperX.
- Nenhuma engenharia reversa de APIs privadas, bypass DRM/auth/licenças; usar APIs públicas e projetos open source autorizados.
- Não alterar `main`, não mesclar, não fechar PR. Sem Android/DeX/PhoneBox/ArteMica/quizzes.

## Próxima etapa vigente
1. Planejar runtime adapter local com interface verificável e workflow import/export JSON.
2. Integrar apenas depois de revisão de licença/empacotamento; modelos baixados sob demanda fora do instalador/portable base.
3. Acrescentar aba interna Imagem e Vídeo ao Assistente IA existente, mantendo Pesquisa online e Biblioteca offline; atualizar F1 Help.
4. Espelhar serviço, UI e testes nas duas branches, mantendo XAMLs/layouts separados e intactos.
5. Validar tests, Help coverage, asset integrity, CI Windows, Installer + Portable em ambas.
6. Continuar B2/C/E musical sem alterar 92/100 até evidência comprovada.

---



## Próxima etapa — IA visual/multimídia
- Nova solicitação: ampliar Assistente IA para pesquisa, geração de imagem e geração de vídeo, com JSON fácil de importar/exportar e preparação automática no app, sem PowerShell.
- Ainda não foi implementada geração visual. Manter WebView2 e pesquisa musical/geral; não alterar Whisper/WhisperX nem layouts.
- Pré-registro em MEMORIA_CONTINUA e docs/AI_LYRICS_SYNC_ENGINE_PROGRESS. Estudar backend local e licenças antes de empacotar, especialmente ComfyUI GPL-3.0 e pesos LTX-2.5 sob licença própria. Detectar hardware e baixar modelos sob demanda.


## 2026-12-07 — Registro final dos artefatos D1 e pendências de aceite
- D1 validado por CI nas duas branches, runs #2687/#2688 completed/success, com seis artifacts não expirados. IDs, tamanhos e SHA dos builds documentados no início deste arquivo.
- Pacotes podem ser usados para teste físico orientado, mas CI não é aceite físico. Permanecem pendentes os 6 pontos acústicos e 2 pontos físicos.
- Próxima etapa no app multimídia: mapear instalação gerenciada e integração legalmente compatível. Não empacotar ComfyUI/weights no installer atual sem revisão da licença e do efeito no tamanho; manter modelos grandes sob download opcional no próprio app e workflows JSON prontos.


## 2026-12-07 — D1 CI final concluída nas duas variantes
- #2688 / run `47894211728`: `completed / success`; `cloud-worker-tests` SUCCESS e `build` SUCCESS. HEAD: `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`.
- Todos os passos concluídos, incluindo Restore, build nativo, WPF Build, asset_integrity, teste cue timeline, Portable ZIP e geração/upload Inno Setup.
- Artefatos não expirados:
  - `Lyravoxen-Equipe-Windows-x64` — ID `16094440452` — 87.969.135 bytes
  - `Lyravoxen-Equipe-Windows-x64-portable` — ID `16091864874` — 87.969.480 bytes
  - `Lyravoxen-Equipe-Installer-Windows-x64` — ID `16093411703` — 62.517.904 bytes
- Esta validação conclui o D1 por CI para as duas variantes e libera os pacotes para a próxima fase de teste físico, mas não prova precisão acústica real nem aceite Windows/Holyrics.
- Progresso ponderado do motor musical permanece **92/100**. Os 6 pontos acústicos e 2 pontos físicos continuam pendentes.

## 2026-12-07 — Execução CI D1 #2687/#2688
- Principal #2687 / run `47894204040` / SHA `4ac141fd2ce93f9804d50b142cd4df35df6fb41d`: cloud-worker-tests SUCCESS. Build job `146893203862` iniciado; estava em Restore (in_progress) na última consulta. Nenhum artefato publicado nessa leitura.
- Equipe #2688 / run `47894211728` / SHA `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`: cloud-worker-tests SUCCESS; job Windows `146893338905` queued. Nenhum artefato publicado nessa leitura.
- Não declarar build aprovado nem entregar instalador/portable antes do estado terminal e IDs verdadeiros. Progresso 92/100.


## Atualização CI #2687/#2688 (2026-12-07)
- Runs nas duas variantes passaram até o estágio de Playwright/controle remoto móvel; C# lint e AI parity passaram. O job cloud ainda não estava terminal na última consulta, então aguardar antes de classificar o build.
- Próxima ação: consultar jobs, build e IDs dos quatro pacotes ao concluir. Não distribuir artifacts intermediários; manter 92/100.


## Continuação — estado atual do CI #2685/#2686 (2026-12-07)
- A verificação de WPF ComboBox foi movida para antes do encerramento de `tests/csharp_lint.py`; usa `ROOT_DIR` existente e não depende de novo import. Commits atuais: Principal `e241aee180746c1696f760a0336a1958a195fc7d`; Equipe `8d27ab4f4c2c3e50b16ea241593f758c68cdaebf`.
- Runs #2685/#2686 são a primeira validação dessa versão final do teste; confirmar cloud-worker-tests, Build, timeline, Portable, Windows x64 e Installer, com IDs reais dos artefatos.
- Run #2678 foi cancelado por push concorrente após Build/asset verification terem sucesso; não tratar como terminal SUCCESS.
- Não avançar para artefatos de teste físico antes de ambas variantes terminarem SUCCESS e publicarem instalador/portable.
- Progresso do motor musical continua 92/100.


## 2026-12-07 — Estado retomado: correção de CI e expansão do Assistente IA

- Correção aplicada na Equipe: `fc8ff456920ac6db5997c801b6d545c83152b2ea`; Principal: `e6a32cf2803fbf2e45d0fbcdb96d7dc0cf5fdcba`. Os builds novos precisam ser consultados no estado terminal; não declarar sucesso antes disso.
- Causa: CS0104 em ComboBox no seletor do escopo de pesquisa; qualificado como controle WPF. Nenhuma alteração visual ou nos XAMLs.
- Próxima ação: executar/consultar CI e confirmar artefatos; depois auditar contratos da aba IA e desenhar integração de geração multimídia, com JSON opcional, sem comandos PowerShell para o usuário.
- Progresso 92/100 mantido.
### A1 — regra adicional de segurança

- Resultados LRCLIB `Synced` não têm `SourceVideoId`, mas o caminho atual os autoaplica com base em título/intérprete. O lote A1 vai torná-los candidatos NeedsReview até que a origem declare o mesmo VideoId de destino; a ação manual continuará disponível sem sobrescrever a ficha de origem.

## PRÓXIMO LOTE — A1 NeedsReview por identidade exata (2026-12-07)

- Auditoria: origem `SourceVideoId` já é mantida pela prévia; o carregamento do Ao Vivo não aplica cues de outra gravação, mas a mensagem NeedsReview não é exibida. Próxima Música/controle remoto e JSON de Pedidos ainda podem rotular uma prévia equivalente como sincronizada/autoSync mesmo com origem diferente.
- Lote A1 planejado: helper para diferenciar timeline exata de candidata estrangeira; status NeedsReview visível; impedir `autoSync` quando source VideoId divergir; manter candidatos sem copiar tempos; preservar a ficha original e perfis Validated; teste automatizado de identidade.
- Alterações ainda não iniciadas. Esperar conclusão do CI Principal #2612 antes de iniciar novo push.
- Progresso ponderado oficial: 92/100, sem alteração.

---

## RESULTADO VALIDADO — Equipe CI #2611 (2026-12-07)

- Branch: `feature/ai-sync-equipe-right`; HEAD de código validado `addf6dffff7c31392d07aa46ec70d15bfb0c5be6`.
- Run `47871157403`: cloud-worker-tests SUCCESS; build SUCCESS.
- Build Windows x64 / dotnet publish, asset integrity, teste CueTimeline, portable ZIP e instalador: SUCCESS; artifacts presentes no run.
- IDs: installer `16081164592`; Windows build `16081054796`; portable `16080679983`.
- Este resultado é validação de CI e geração de artefatos; ainda não houve teste físico Windows/Holyrics/projeção. Não é liberação final.
- Principal: CI #2612 / run `47871921676` em andamento após estabilização do teste remoto; build ainda depende de cloud-worker-tests.
- Próxima ação: concluir CI Principal e, em seguida, iniciar lote A1 NeedsReview sem alterar layout antigo.
- Progresso ponderado oficial: 92/100, inalterado.

---

## EM ANDAMENTO — correção mínima dos CIs Windows #2604/#2607 (2026-12-07)

- Branches protegidas: Principal `feature/ai-sync-original-left`; Equipe `feature/ai-sync-equipe-right`.
- HEADs documentais de partida: Principal `5e4292f9ac420720c5c171e5cc6b4faa99437255`; Equipe `8016765ac0ff4c3df5e56239241a1500476bbc9f`. Os commits de código imediatamente anteriores registrados nos históricos são Principal `292526fe89747c0f35dcddcb2de677842f10b4b4` e Equipe `28d63a83937b98aadc30fb7541e604f1947147a0`.
- CI #2604 / run `47869145023`: cloud-worker-tests success; build failure. CI #2607 / run `47869768944`: cloud-worker-tests success; build failure.
- Falhas idênticas comprovadas: CS0103 `Keyboard` sem namespace em `MainWindow.Requests.cs`; CS1061 `LibraryVideo.SyncReviewMessage` ausente em `MainWindow.xaml.cs`.
- Correção planejada, sem alteração de layout: qualificar `System.Windows.Input.Keyboard`; declarar `SyncReviewMessage` como propriedade transitória com JsonIgnore em `Models/LibraryFolder.cs` para preservar dados serializados e permitir o fluxo NeedsReview já iniciado.
- Não alterar outros avisos nem ampliar escopo sem falha demonstrada. Não tocar main, não fazer merge, não alterar layouts/XAML, não misturar Android/APK/DeX/ArteMica/quizzes.
- Etapa atual: pré-registro documental. Próxima ação: implementar as duas correções mínimas nas duas branches e executar a validação completa.
- Progresso ponderado oficial: 92/100, inalterado. Sem teste físico Windows/Holyrics e sem evidência acústica real; não liberar instaladores como conclusão.

---

> Antes de continuar, leia `AGENTS.md` e siga o protocolo obrigatório. Consulte também `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.

# RETOMADA ATUAL — política permanente Windows Principal + Equipe (06/12/2026)

## Regra permanente aprovada — versões Windows Principal + Equipe (06/12/2026)

- Pedido explícito do usuário: toda alteração futura no Lyravoxen Windows deve manter a versão Principal/Original (navegação à esquerda) e a versão Equipe (navegação à direita), sem alterar a geometria aprovada de cada layout.
- A mudança funcional deve ser portada para as duas variantes; não entregar apenas uma, salvo impedimento documentado ou autorização do usuário.
- Entrega padrão obrigatória: quatro artefatos por ciclo — Principal instalável + Principal portable + Equipe instalável + Equipe portable.
- Preservar dimensões, alturas/larguras, margens, espaçamentos, proporções, alinhamentos, ordem e posição dos controles. Não trocar XAMLs entre variantes; integrar funcionalidades seletivamente.
- “Principal” é a versão original do produto, não a branch Git `main`. Não alterar `main`, não fazer merge automático e não misturar Android/ArteMica/quizzes.
- Branches oficiais de trabalho desta etapa: `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`.
- Política completa: `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.
- Artefatos-alvo:
  - `Lyravoxen-Principal-Installer-Windows-x64`
  - `Lyravoxen-Principal-Windows-x64-portable`
  - `Lyravoxen-Equipe-Installer-Windows-x64`
  - `Lyravoxen-Equipe-Windows-x64-portable`
- Antes de declarar entrega completa, confirmar CI verde para os SHAs corretos, os quatro artefatos reais, revisão de diff dos layouts e documentação atualizada. Não inventar resultados.

**Estado desta etapa:** política documental registrada nesta branch. Nenhum código, XAML, workflow de build ou layout foi alterado nesta etapa. Nenhum dos quatro novos pacotes foi compilado por esta alteração documental.

**Próxima ação:** em toda mudança Windows, ler a política, implementar a mesma funcionalidade nas duas variantes, preservar os dois layouts e produzir/verificar os quatro artefatos. Antes de anunciar os quatro pacotes como disponíveis, configurar/confirmar os workflows e executar CI em ambas as branches.

---

> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

## 02/12/2026 — Confirmação de download offline no controle remoto

- **Pedido:** após o usuário escolher 5/7/14/30 dias no celular, o controle deve mostrar a mesma confirmação que o computador apresenta quando a cópia está pronta, incluindo a data de validade. Não mexer no que já funciona.
- **Diagnóstico:** o celular recebia somente a resposta imediata “Download iniciado”; a página não apresentava o resultado final retornado pela rotina de importação. O estado do pedido já era atualizado no PC e consultado pelo controle a cada 3 segundos.
- **Implementação mínima:** o PC mantém o resultado da rotina remota por ID do pedido; o JSON de Ao Vivo/Pedidos agora informa se há download em andamento, cópia local existente e válida, validade formatada em dd/MM/yyyy ou falha/expiração. O controle mostra essa informação no cartão do pedido e altera o botão para “⏳ Baixando” enquanto aguarda ou “✓ Offline” após confirmação.
- **Confirmação verdadeira:** “✓ CÓPIA OFFLINE PRONTA · válida até DD/MM/AAAA” só é publicado quando o arquivo local existe e a validade ainda está ativa; a rotina ImportOfflineForRequestAsync continua sendo a única rotina de download e salvamento. A gravação na Biblioteca continua sendo confirmada por SaveLibrary antes da mensagem de sucesso.
- **Preservação:** não alterados endpoint/comando reqdownload, seleção de dias, autorização/fallback, motor de download, botão desktop, modelo de biblioteca, player/áudio, sincronização, Bíblia, fila, nem layout geral. Ajuda atualizada. A mesma alteração foi aplicada às branches Principal e Equipe.
- **Arquivos alterados:** MainWindow.Remote.cs; MainWindow.NextLyrics.cs; Services/RemoteControlServer.cs; MainWindow.Help.cs; tests/js/phone.test.mjs.
- **Testes acrescentados:** verificam que o controle mostra a mensagem final de validade recebida do PC, que o botão fica concluído/desabilitado e que o estado de download é exibido enquanto pendente.
- **CI:** execução da Principal e da Equipe iniciada; aguardar resultado do job cloud-worker-tests e build Windows. Não distribuir instalador/ZIP antes de CI verde.
- **Teste real pendente:** concluir download de um pedido no PC com celular conectado e confirmar que o cartão atualiza sozinho para “CÓPIA OFFLINE PRONTA · válida até …”; conferir falha/cancelamento sem mensagem de sucesso.


## Objetivo ativo — Lyravoxen Equipe (02/12/2026)

- Branch: `feature/equipe-layout-right-sidebar`; base funcional: branch `feature/lyrics-structure-fast-sync`.
- Versão Principal preservada na branch original. Não houve alteração nela.
- Implementação Equipe: barra lateral de 150 px e área principal foram espelhadas no XAML; logo e seis botões permanecem no mesmo painel e com os mesmos tamanhos, ordem, margens e conteúdo. Alterada somente a posição horizontal e a borda divisória.
- Executável/instalador/artefatos identificados como Equipe para coexistir com a Principal: assembly `LyravoxenEquipe.exe`, diretório e AppId próprios, nomes de artefatos próprios.
- Commits: pré-registro `a3922ef`, `c9f1cd2`, `cf66cd1`; layout `283d075`; identidade de build `54b36fa`; instalador `903fc67`, correção do instalador `44fdc0d`; workflow `812fb5c`, correção de caminho `e3b8466`.
- CI desta branch: ainda não confirmada no momento deste registro. Build e testes pendentes; não distribuir até CI verde.
- Próxima ação: acompanhar/acionar CI completa, conferir os três artefatos e revisar diff final. Teste visual no PC da equipe ainda pendente.


# RETOMADA PRIORITÁRIA — IMPLEMENTAÇÃO DO LAYOUT DO CONTROLE REMOTO (02/12/2026)

## Objetivo ativo
Implementar no controle remoto móvel o layout aprovado pelo usuário, reorganizando somente apresentação e navegação e preservando comandos, serviços, contratos JSON/API e comportamentos funcionais.

**Status:** baseline anterior validado (CI #46893913120 e #46895122852); nova etapa de seletores Bíblia no celular e grade 3-colunas no Estúdio desktop pré-registrada em 02/12/2026; implementação e CI desta etapa pendentes.

- Repositório: `jabesguitar/Lyravoxen`.
- Branch: `feature/lyrics-structure-fast-sync`.
- HEAD-base: `473771edefcc7f3c2fca80e051fae929147b0d28` (commit documental; CI #1462 falhou antes da compilação).
- Backup pré-implementação: `backup/pre-remote-layout-implementation-2026-12-02-473771e`.
- Histórico: `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.

## Auditoria da compilação #1462
- Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/46799814584.
- Commit `473771e`: `docs(remote): record final compact Bible and expanded Live mockup`.
- `cloud-worker-tests` falhou em `Check project continuity protocol`: `RETOMADA_ATUAL.md: missing required continuity marker: Objetivo ativo`.
- As etapas seguintes foram ignoradas e o job `build` ficou `skipped`. Não houve compilação Windows nessa execução.
- O commit alterou somente `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`; nenhum código de interface foi alterado.

## Estado real no HEAD-base
- Cabeçalho ainda mostra `CONTROLE REMOTO`.
- Navegação ainda usa 3 colunas; Ajuda quebra para outra linha.
- QR continua global, fora de `p-bible`.
- Bíblia ainda não tem cartão móvel de prévia.
- Ao Vivo e Letras ainda acumulam funções em páginas verticais longas.
- Cartões móveis ainda exibem seção, tempo e status junto da letra.
- Ajuda móvel ainda não explica subabas, pois elas não existem no código atual.

## Especificação aprovada
1. Cabeçalho compacto: somente Lyravoxen; manter REDE LOCAL e alternância claro/escuro.
2. Bíblia, Ao Vivo, Letras e Ajuda numa única linha.
3. QR de pedidos somente em Bíblia.
4. Bíblia um pouco mais compacta; versículo anterior/próximo na primeira linha e capítulo anterior/próximo na segunda; incluir prévia da referência/texto/fonte, distinguindo prévia local e saída Holyrics.
5. Ao Vivo com área “No telão agora” maior; manter frase, limpar, voltar ao automático, seek, volume, pausa/continuar e encerrar em controles compactos. Funções secundárias nas subabas Próxima, Pedidos, Fila, Biblioteca e Mais.
6. Letras com subabas Preparar, Blocos e Sincronizar. Preparar mantém pesquisa LRCLIB, fontes externas, colagem e gerar blocos. Blocos mostra grade 2×2/paginação de quatro itens, cartões somente com número e texto. Sincronizar reúne modos, marcação, salvar/descartar, repetir e mover.
7. Ajuda mantém o conteúdo e indica as novas localizações.
8. Não remover botões sem prova de inutilidade.

## Preservações obrigatórias
Não alterar a semântica dos comandos remotos, player, áudio, volume, seek, projeção, sincronização, Pedidos, fila, biblioteca, PIN, QR endpoint, integração Holyrics ou contratos JSON/API. Ocultar seção/tempo/status apenas na apresentação dos cartões, preservando cues e metadados internos. Não mesclar em `main`.

## Arquivos no escopo
- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — HTML/CSS/JS móvel.
- Partial C# responsável por `BuildLiveJson` — acrescentar somente os campos atuais da prévia bíblica, se identificada a declaração; reaproveitar os TextBlocks WPF existentes e não criar novo comando de projeção.
- `tests/js/phone.test.mjs` — regressões de layout, subabas, cartões e comandos.
- Ajuda móvel em `p-help` no HTML servido.
- Este arquivo, `MEMORIA_CONTINUA.md` e histórico temático.

## Validação exigida
- Corrigir o marcador que interrompeu #1462.
- Playwright/mobile: abas em uma linha; QR somente Bíblia; subabas alternam; comandos seguem iguais.
- Prévia bíblica identifica referência, texto local, fonte e estado sem alegar equivalência com Holyrics.
- Cartões mostram número/texto; paginação preserva índice global de `lyricsproject`.
- Sincronização salva segue bloqueando edição e permitindo projeção.
- Help coverage, testes mobile/Worker, checks C#, build WPF/Windows e Portable/Windows/instalador.
- Inspecionar logs e diff; não declarar sucesso sem CI verde.
- Teste manual no telefone segue pendente após CI.

## Próxima ação
Implementar a organização visual com alterações mínimas, executar testes, corrigir somente falhas comprovadas e registrar resultados reais neste arquivo, na memória e no histórico.

## Atualização de implementação — 02/12/2026 (etapa visual 1)
- Commit da página móvel: `6fa45bcaf32205aeef3a38d6014515a2c3d59ebd`, arquivo `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`.
- Commit da prévia bíblica no JSON já existente: `0f3a05af7a5a0ac1e0c763520887fefce27b9b95`, arquivo `src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs`.
- Implementados na página servida: cabeçalho compacto, quatro abas principais, QR movido para Bíblia, cartão de prévia Bíblia, área Ao Vivo com controles compactos e subabas Próxima/Pedidos/Fila/Biblioteca/Mais, Letras com Preparar/Blocos/Sincronizar, paginação visual de quatro cartões e orientação adicional na Ajuda.
- Cartões usam `index` e `text` originais para `lyricsproject`; `section/time/status` e demais dados continuam no objeto recebido, mas não são apresentados nos cartões.
- O JSON `livejson` só recebeu o objeto adicional `biblePreview` usando os TextBlocks existentes; nenhum comando remoto novo foi criado.
- Revisão já identificou uma correção necessária antes dos testes: `pastepanel` foi agrupado em Mais, mas também pode ser aberto pelo comando Criar letra na subaba Próxima; deve ser colocado fora das subabas e permanecer acessível. Testes Playwright precisam trocar explicitamente para a subaba que contém cada controle.
- Uma tentativa intermediária publicou o HTML em caminho incorreto `src/Lyravoxen/Services/RemoteControlServer.cs`; foi removida no commit `b4d6aa092fd9b7a2fe66a198edc88ccac3a9182f`. O serviço correto é somente `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`; a cópia indevida já não existe na branch.
- Ainda **não** houve execução de Playwright, Worker tests ou build Windows para estes commits. Não considerar concluído.
- Próxima ação: pré-registrar e corrigir o painel de colagem, revisar IDs e estado dos painéis, adaptar `tests/js/phone.test.mjs`, executar testes e somente então iniciar CI completa.


## Pré-registro da etapa de integração e testes — 02/12/2026
- **Nova intenção desta etapa:** corrigir o acesso transversal do painel de colagem e alinhar os testes existentes à nova localização dos controles, sem mudar os comandos.
- **Risco encontrado na revisão:** `pastepanel` está dentro de `live-more`, mas pode ser aberto pela ação “Criar letra” em `live-next`; mover o painel para fora das subabas, ainda dentro de `p-live`, para que permaneça visível em qualquer subaba.
- **Paginação:** evitar que o polling de estado force a página de volta à página do bloco selecionado; só reposicionar automaticamente quando o índice selecionado ficar fora da página atualmente visível.
- **Testes previstos:** adaptar `tests/js/phone.test.mjs` para abrir explicitamente as subabas Pedidos, Próxima, Biblioteca, Mais e Preparar/Blocos/Sincronizar antes de interagir; atualizar a asserção de ordem DOM para a nova estrutura.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação:** nenhum endpoint, comando, contrato JSON, player, áudio, projeção, Holyrics, fila, biblioteca ou lógica de sincronização será alterado nesta correção.
- **Próxima ação:** aplicar a correção mínima do painel/paginação, adaptar os testes mobile, executar a suíte Playwright e inspecionar a diff antes de abrir a CI completa.

## Pré-registro da correção dos testes de subabas — 02/12/2026
- Workflow testado: https://github.com/jabesguitar/Lyravoxen/actions/runs/46803909271, commit `a0063dab0e830558cd1b669ca6028825351910fc`.
- Resultados: continuidade, offline media, Help coverage, C# static checks, Worker tests e formulário público passaram. Playwright móvel executou 159 verificações e reportou 5 falhas; a build Windows foi `skipped` por depender do job móvel.
- Falhas exatas: `sem próxima: orienta a escolher um pedido` (teste verifica `nextempty` enquanto Pedidos está selecionado); `painel de pedidos começa recolhido` e `painel de pedidos pode ser expandido`, `painel da biblioteca começa recolhido` e `painel da biblioteca pode ser expandido` (os testes repetiram essas verificações depois de os painéis terem sido abertos em verificações anteriores).
- Diagnóstico: expectativas de visibilidade/estado persistido dos testes não acompanharam as novas subabas; não há evidência nestas falhas de defeito nos comandos de pedidos/biblioteca ou de falha de compilação.
- Correção planejada, somente em `tests/js/phone.test.mjs`: alternar para Próxima antes de verificar a mensagem sem música preparada e retornar a Pedidos para selecionar; forçar `details.open=false` antes de verificar que Pedidos/Biblioteca começam recolhidos e podem ser expandidos. Nenhum arquivo de produção, comando, contrato ou comportamento do app será alterado nesta correção.
- Próxima ação: executar a suíte Playwright novamente; se passar, aguardar a CI completa e validar build Windows. Se aparecer falha funcional real, registrar antes de alterar produção.
## Pré-registro — ajuste final da Bíblia no Controle Remoto + análise do relatório (02/12/2026)
- **Estado inicial preservado:** CI #46804201844 concluída com sucesso no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; passaram o job cloud-worker-tests (incluindo Playwright da página móvel) e a build Windows (build, pacote Portable ZIP e instalador).
- **Backup pré-correção:** `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Solicitação nova do usuário:** a navegação/exploração de capítulos na aba Bíblia do controle remoto não funcionou no teste; diminuir controles, acrescentar opção direta para informar o número do capítulo, aumentar bastante a prévia e posicionar o QR de pedidos entre a prévia e os botões. Verificar os comandos do controle e atualizar Ajuda se necessário. As outras abas do controle foram consideradas visualmente boas pelo usuário; manter os comportamentos já testados.
- **Evidência do relatório anexado:** às 10:01–10:03 a aplicação repetiu `Escolha um versículo (ou digite a referência) antes de projetar.`. Em `MainWindow.RemoteLive.cs`, `ChangeBibleChapterForRemoteAsync` chama `ChangeBibleChapterAsync` e logo tenta projetar; em `MainWindow.BibleKeys.cs`, `ChangeBibleChapterAsync` recarrega o capítulo sem passar `selectVerseStart`, e em `MainWindow.xaml.cs` a projeção exige `VerseStart`. Portanto, a troca de capítulo pode deixar a seleção vazia e falhar ao projetar. Corrigir para carregar/selecionar o versículo 1 antes de projetar.
- **Evidência visual:** a prévia móvel estava pequena, QR aparecia depois de todos os controles e o painel informava texto indisponível/sem seleção enquanto o PC registrava catálogo local carregado. O preview precisa crescer e receber os dados de estado atual em polling; se capítulo novo não tiver seleção, o fluxo remoto deve escolher versículo 1.
- **Alteração planejada na Bíblia móvel:** mostrar capítulo atual e contador; adicionar campo numérico compacto `Ir para capítulo`; reduzir altura/padding dos controles; aumentar o texto de prévia (alvo aproximado 250–300 px em tela móvel); mover QR para logo abaixo da prévia e antes dos botões; manter a busca de referência e os botões Versículo/Capítulo existentes.
- **Fluxo de seleção:** ao enviar referência somente com livro+capítulo, selecionar/projetar o versículo 1; ao informar referência completa como `João 10:2` (aceitar também `João 10.2` conforme parser existente), projetar o versículo indicado; ao navegar capítulo anterior/próximo ou escolher número, carregar e projetar o versículo 1. Em limites do livro, mostrar estado claro e não projetar capítulo inválido.
- **Ajuda:** acrescentar instrução do novo campo e do comportamento do versículo inicial; preservar demais tópicos e as abas Ajuda existentes.
- **Preservação:** somente HTML/CSS/JS da Bíblia móvel, produtor do JSON de navegação, roteamento de comando remoto e testes relacionados. Não alterar engine/player/áudio, fila, pedidos, biblioteca, sincronização de letras, Holyrics API, endpoints existentes nem outros painéis aprovados.
- **Análise separada do relatório:** erros WPF antigos `TextElement.FontSize = 0` ocorreram às 21:03:39, 21:03:43 e 21:06:25; não se repetem nas inicializações posteriores registradas a partir de 21:22 e 09:54. Manter como observação histórica, não expandir escopo sem nova evidência.
- **Verificação exigida:** Playwright deve testar quatro abas na linha, preview/QR/ordem dos controles, envio `ref` para capítulo completo e capítulo-only, novo comando de navegação por número e botões `chprev`/`chnext`; C# deve compilar; executar CI Worker + Playwright + build Windows e inspecionar log. Teste físico no celular/integração Holyrics permanece pendente para o usuário.
- **Próxima ação:** implementar o fluxo de seleção de versículo ao trocar capítulo e o seletor numérico, atualizar Help, ampliar preview/realocar QR, ajustar testes, registrar resultados e rodar CI completa.
## Implementação da correção final da Bíblia móvel — 02/12/2026 (código gravado; CI pendente)
- **Baseline verde preservado:** build #46804201844 no commit `a40040ac8273d14651ebb37cda3d0d15a399c570`; backup `backup/pre-bible-mobile-navigation-2026-12-02-a40040a`.
- **Causa confirmada:** `ChangeBibleChapterForRemoteAsync` delegava para `ChangeBibleChapterAsync`, que atualizava o capítulo sem `selectVerseStart`; em seguida tentava `ProjectBibleSelectionAsync`, que exige `VerseStart`. Isso produzia exatamente o status repetido no relatório: “Escolha um versículo (ou digite a referência) antes de projetar.”
- **Correção C#:** nova navegação remota calcula o capítulo alvo (incluindo cruzar para último capítulo do livro anterior/primeiro do livro seguinte), limpa filtro antigo, seleciona livro/capítulo, aguarda catálogo local, carrega explicitamente versículo 1 e projeta. A referência do versículo 1 fica preservada para projeção Holyrics mesmo quando a cópia local não está disponível.
- **Novo comando:** `biblechapter` recebe o número digitado no controle, valida o limite do livro atualmente selecionado no PC, seleciona o capítulo e projeta versículo 1. `ref` remoto agora tem opção para selecionar/projetar o versículo 1 quando recebe somente livro+capítulo; referências com versículo continuam selecionando o versículo informado.
- **JSON:** `livejson` passou a expor `bibleNavigation.book`, `chapter` e `chapterCount`, além de `biblePreview` já existente.
- **Layout móvel:** prévia expandida para cerca de 245–260 px mínimos em telas pequenas; QR movido para imediatamente abaixo da prévia e antes dos comandos; botões da Bíblia compactados; adicionado campo numérico “Ir para capítulo”; informação do livro/capítulo atual é atualizada via polling. A Ajuda móvel explica essa navegação.
- **Arquivos/commits:** `MainWindow.xaml.cs` (`235ee1e`), `MainWindow.RemoteLive.cs` (`539c682`), `MainWindow.Remote.cs` (`c315d9c`), `MainWindow.NextLyrics.cs` (`05593cf`), `Services/RemoteControlServer.cs` (`fbf3958`), `tests/js/phone.test.mjs` (`4c742d2`, `29b4d6a`).
- **Correção de caminho:** um rascunho temporário de `MainWindow.Remote.cs` foi gravado fora de `Lyravoxen.Desktop`; arquivo removido no commit `bc77d25` e roteamento reaplicado ao caminho correto no commit `c315d9c`. O caminho incorreto não deve permanecer na branch.
- **Testes adicionados:** Playwright confere tamanho da prévia, posição QR/prévia/botões, exibição do livro/capítulo, seleção direta por número e referência `João 10.2`; verificações estáticas confirmam que o código C# carrega versículo 1 antes de projetar e que o comando está roteado.
- **Status:** código e testes atualizados, mas Playwright/Worker e build Windows desta nova alteração ainda não foram executados. A build #46804201844 é o baseline anterior, não valida esta etapa.
- **Relatório separado:** exceção antiga `TextElement.FontSize = 0` ocorreu às 21:03:39, 21:03:43 e 21:06:25; não reapareceu nas inicializações subsequentes visíveis às 21:22 e 09:54. Não expandir a correção de Bíblia para esse ponto sem nova ocorrência.
- **Próxima ação:** conferir o diff contra o backup, executar Playwright/Worker e build Windows; corrigir regressões reais; registrar resultados; aguardar teste físico do usuário no celular e verificação de projeção com Holyrics.
## Pré-registro consolidado — refinamento do Ao Vivo e da grade de Letras móvel (02/12/2026)
- **Pedido do usuário:** encerrar a etapa anterior e reunir numa ação a correção da Bíblia móvel já em andamento com dois ajustes finos novos: (1) retirar o botão “Limpar telão” da linha isolada no topo do Ao Vivo e posicioná-lo depois de “Encerrar”, na mesma linha de “Pausar / continuar”; (2) preencher a área de blocos de Letras em três colunas, sem o espaço lateral vazio, reduzindo a rolagem e mantendo a leitura/projeção dos cartões.
- **Etapa anterior incluída nesta mesma rodada:** corrigir navegação de capítulo na Bíblia do controle remoto, com seleção/projeção do versículo 1; campo para informar capítulo; prévia ampliada; QR entre prévia e controles; atualizar Ajuda. Código já gravado em commits anteriores desta branch, mas CI ainda estava em andamento/pendente para o HEAD.
- **Decisão autorizada pelo usuário nesta mensagem:** ajuste estritamente visual de posição do botão Limpar telão na área Ao Vivo. Isto é uma exceção pontual à proteção de outras áreas do app: não mudar o comando, confirmação, estado do player, projeção, modo automático ou comportamento de pausa/encerramento.
- **Grade de Letras:** CSS atual usa 2 colunas e paginação de 4 blocos. Proposta aprovada nesta implementação: 3 colunas com até 6 cartões por página (duas linhas completas), mantendo `item.index` como índice global e mantendo a projeção pelo comando `lyricsproject` sem alteração. Os campos de seção, ocorrência, tempo e estado continuam fora dos cartões.
- **Ajuda:** atualizar Ajuda do controle móvel para esclarecer a posição de Limpar telão e a grade de três colunas/seis cartões por página; sem alterar o restante da Ajuda.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs` (somente se a revisão identificar instrução desatualizada no help do Windows), `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/HISTORICO_CONTROLE_REMOTO_LAYOUT_2026-12-01.md`.
- **Preservação obrigatória:** manter os comandos remotos existentes `clearlive`, `endlive`, `lyricsproject`, navegação/paginação por índice global, Player, áudio/volume/seek, sincronização de letras, Bíblia/fluxo novo, pedidos, fila, biblioteca, PIN, QR e endpoints. Não alterar XAML geral, engine de projeção, Holyrics API compartilhada ou abas fora das duas pequenas áreas autorizadas.
- **Backup antes do código:** branch `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`, baseada no HEAD anterior `a618c8f1ca5dcc6e2b79a816bd6ce4e16a5ba2fd`.
- **Testes planejados:** Playwright verifica posição e ordem Pause → Encerrar → Limpar, ausência da linha isolada para Limpar, preservação dos mesmos comandos/confirm; grade com exatamente três colunas em largura móvel, seis cartões na primeira página e continuação na segunda, projetando com índice global correto; regressões da Bíblia (prévia/QR/campo capítulo/navegação), Ajuda, formulário, Worker, C# e build Windows.
- **Status do pré-registro:** gravar esta intenção nos três arquivos de continuidade antes de editar código. Não considerar qualquer item testado até o CI do commit final concluir.
## Implementação consolidada — Bíblia, Ao Vivo e grade de Letras no controle móvel (02/12/2026)
- **Escopo executado em uma só rodada conforme pedido do usuário:** fechar a correção anterior da Bíblia móvel e combinar dois ajustes finos adicionais; sem refazer as demais abas já aprovadas.
- **Bíblia (etapa incluída):** novo seletor numérico de capítulo, seleção/projeção do versículo 1 ao trocar capítulo, prévia ampliada, QR abaixo da prévia e antes dos botões. Referências completas continuam projetando o versículo indicado. Estado do livro/capítulo chega pelo JSON já utilizado pelo controle.
- **Ao Vivo — solicitação nova do usuário:** removido o botão Limpar telão da linha isolada. Ações exibidas juntas e nesta ordem: Pausar / continuar → Encerrar → Limpar telão. O botão Limpar conserva a confirmação e o comando `clearlive`; Encerrar conserva confirmação e `endlive`; Pausar/continuar conserva `toggle`. “Voltar ao automático” continua aparecendo apenas quando o modo manual está ativo, sem alterar seu comando `auto`.
- **Letras — solicitação nova do usuário:** grade móvel alterada de 2 para 3 colunas; paginação mudou de 4 para 6 cartões por página (duas linhas completas). Cada cartão continua apresentando somente número e texto. Índice original `item.index` continua sendo enviado pelo `lyricsproject`, inclusive em páginas posteriores.
- **Ajuda:** texto da Ajuda móvel atualizado para explicar a linha única de controles do Ao Vivo e a grade de três colunas/seis cartões por página. A Ajuda do Windows não foi modificada porque o ajuste solicitado é exclusivamente na página do controle móvel.
- **Arquivos/commits de código e teste:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — commit `2da109aeefec60c038dc8054e1fcc5b8139aa6f1`; `tests/js/phone.test.mjs` — commits `844ccccb489dd9f225737a84349a1972d0a2a573` e `6faad14ece88351cde33a0034f85e6fa79973e3d`.
- **Testes adicionados:** verificam ordem/contagem/parent das três ações Ao Vivo, callbacks originais e confirmação; grade com três colunas no viewport móvel; seis cartões na primeira página e o sétimo na segunda; preservação do índice global `6` ao projetar o sétimo cartão. Mantidas as verificações anteriores da Bíblia, QR, campo de capítulo, referências completas e Ajuda.
- **Falha intermediária diagnosticada:** workflow #46891578069 parou antes dos testes de tela por `ReferenceError: remoteLiveSource is not defined`. O arquivo C# `MainWindow.RemoteLive.cs` estava declarado como `remoteBibleSource`, mas as asserções consultavam `remoteLiveSource`. A declaração foi renomeada no commit `6faad14`; não era defeito do código de navegação bíblica.
- **Preservação:** sem alteração dos endpoints existentes, comandos `toggle`, `endlive`, `clearlive`, `lyricsproject`, player, áudio, sincronização, fila, Pedidos, Biblioteca, Holyrics ou dados de tempo/status internos. Nenhum merge em `main`.
- **Backup:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f` aponta para o estado anterior aos dois ajustes finos.
- **Status:** implementação e testes gravados; CI final consolidada ainda pendente. Runs intermediários anteriores foram interrompidos/substituídos por commits posteriores; não tratá-los como validação do estado final.
- **Próxima ação:** executar Playwright da página móvel, Worker/forms/Help/static checks e build Windows completa no commit consolidado; corrigir qualquer falha real pelo log; confirmar a geração dos artefatos. Teste físico no celular e projeção real no Holyrics continuam dependendo da instalação e teste do usuário.
## Resultado da primeira CI consolidada e correção pontual da prévia — 02/12/2026
- Workflow final da rodada: [#46892758271](https://github.com/jabesguitar/Lyravoxen/actions/runs/46892758271), commit `213bda926021212d908cc49b24484c29d15987a6`.
- Passaram: protocolo de continuidade, testes do serviço offline, Help coverage, C# static checks, Worker Cloudflare, instalação do Chromium e formulário público (25 verificações).
- Playwright móvel executou 181 verificações: **180 ok, 1 falha**. A falha foi a única asserção `a prévia da Bíblia ficou bem maior (96 px)`. Não houve falha nas asserções novas da ordem dos três botões do Ao Vivo, na grade de três colunas/seis cartões ou no índice global de projeção.
- Diagnóstico CSS: o elemento da prévia bíblica conserva as classes `slide mini bible-preview-text`. A regra `.slide.mini` é mais específica do que `.bible-preview-text`, portanto a altura mínima antiga de 96 px prevalece. Corrigir com seletor ID `#biblePreviewText` para que o tamanho ampliado seja aplicado também em navegador móvel.
- Correção planejada: somente CSS de `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, definindo `min-height`/`max-height` do `#biblePreviewText` a 260/340 px no geral e 245/320 px em viewport de até 390 px. Preservar HTML, comandos, estado de seleção, posição do QR, botões Ao Vivo, grade e paginação.
- Nenhuma alteração adicional de teste é necessária porque a própria asserção de geometria detectou corretamente o conflito de especificidade.
- Build Windows ficou `skipped` por depender do Playwright móvel. Não existe artefato final desta rodada ainda.
- Próxima ação: aplicar a regra CSS específica, conferir a ordem da cascata, submeter CI e verificar Playwright móvel + build Windows antes de concluir.
## Marco de validação — Playwright verde; build Windows em andamento (02/12/2026)
- Workflow: [#46893186313](https://github.com/jabesguitar/Lyravoxen/actions/runs/46893186313), HEAD `2d4a304fe3eace2c84ad4a7e68b44d22ded6b4ff`.
- Correção CSS da prévia: `#biblePreviewText` agora define altura mínima 260 px em geral e 245 px em viewport móvel até 390 px; seletor ID tem especificidade suficiente para vencer a regra antiga `.slide.mini`.
- **cloud-worker-tests concluído com sucesso:** continuidade, offline service, Help coverage, C# static checks, Worker, Chromium, formulário público e Playwright móvel, tudo `success`. A asserção anterior de 96 px foi resolvida; agora a prévia satisfaz a medida mínima, e os testes do Ao Vivo/Letras continuam verdes.
- **build Windows:** job `build` em execução. Já passaram `Generate application icon`, `Generate compact Windows splash`, `Setup .NET`, `Restore` e `Setup Rust toolchain`. O passo corrente é `Build native adblock engine`; ainda não houve confirmação do WPF `Build`, timeline, ZIP ou instalador.
- **Status real:** controle remoto e testes móveis aprovados; compilação e artefatos Windows ainda não concluídos. Não liberar artefato final até o job `build` concluir `success` e disponibilizar os uploads.
- **Próxima ação de retomada:** consultar run #46893186313, continuar pelo passo `Build native adblock engine`, verificar build WPF, native bundle, uBlock Origin Lite, teste cue timeline, ZIP portátil e instalador. Em caso de falha, ler o log exato e corrigir antes de concluir.
## FECHAMENTO FINAL — CI #46893913120 concluída com sucesso (02/12/2026)
- **Execução final:** https://github.com/jabesguitar/Lyravoxen/actions/runs/46893913120 — commit validado `96b523f98042053b61a2a42b8d8f46ea889a48a6`; conclusão `success`.
- **Job cloud-worker-tests:** sucesso. Incluiu protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 testes) e Playwright móvel (Bíblia, QR, seletor de capítulo, botões Ao Vivo, grade 3 colunas/6 cartões e índices de projeção).
- **Job build Windows:** sucesso. Passaram Setup .NET, Restore, Rust toolchain, build do motor nativo, build WPF, bundle nativo, inclusão do uBlock Origin Lite para Edge, teste da cue timeline, pacote ZIP, build do instalador Inno Setup e upload dos três artefatos.
- **Artefatos gerados e publicados (não expirados):** `Lyravoxen-Installer-Windows-x64` — ID `15611576879`, 61.873.254 bytes; `Lyravoxen-Windows-x64-portable` — ID `15610137352`, 86.772.640 bytes; `Lyravoxen-Windows-x64` — ID `15609887755`, 86.780.033 bytes.
- **Resultado consolidado:** correção funcional de navegação bíblica incluída; prévia bíblica aumentada e QR reposicionado; Ao Vivo com Pausar/continuar, Encerrar e Limpar telão juntos; Letras com 3 colunas e até 6 cartões por página; comandos/índices globais preservados. Todos os testes automáticos e a build Windows passaram.
- **Limite da validação:** Playwright valida a página móvel em navegador automatizado. Ainda cabe ao usuário instalar o artefato no PC/telefone e testar a navegação bíblica conectada ao catálogo real, projeção Holyrics, áudio e os botões em uso real.
- **Backup mantido:** `backup/pre-live-lyrics-remote-finetune-2026-12-02-a618c8f`. Nenhum merge em `main` foi realizado.
- **Próxima etapa:** testes manuais do usuário. Registrar qualquer falha concreta antes de alterar novamente o código.
## Pré-registro — seletores Bíblia no celular + grade de três blocos no Estúdio (02/12/2026)
- **Baseline:** branch `feature/lyrics-structure-fast-sync`, HEAD `c27fa8a3d43f1b9fe04405f4097aa146a70eb541`; CI #46893913120 e #46895122852 concluídas com sucesso para a versão anterior. Nenhum código desta nova etapa foi validado ainda.
- **Backup:** `backup/pre-bible-selectors-and-three-column-editor-2026-12-02-c27fa8a`, criado sobre o HEAD acima antes de alterações.
- **Pedido mais recente do usuário:** juntar na mesma compilação duas mudanças. (1) Controle remoto > Bíblia: pesquisar referência; logo abaixo, seletores manuais Bíblia/Livro, Capítulo e Versículo; em seguida botões funcionais; QR dos pedidos entre botões e prévia; prévia no final, de tamanho intermediário (menor que 245 px, maior que miniatura) e conjunto visível sem rolagem no telefone. Seletores precisam controlar a seleção real no PC; Projetar continua sendo ação explícita. (2) Estúdio de Letras desktop: a imagem anexada mostra duas colunas de cartões no painel e uma terceira faixa vazia destacada em vermelho; reduzir largura/altura dos cartões para três blocos por linha e ocupar a área inteira, melhorando visibilidade e reduzindo rolagem.
- **Confirmação da fonte bíblica:** o comando remoto atua sobre a seleção do PC e a saída final usa a versão selecionada em `BibleSourceBox` (Holyrics ou fonte local). Quando o PC está usando uma versão Holyrics, a prévia textual local atual pode usar outra tradução aberta pelo `BibleReaderService`; a tela informa isso em `BiblePreviewVersionText`/status. O celular não escolhe nem substitui a versão de saída. Incluir no JSON os metadados `sourceTitle`, `sourceIsHolyrics` e `previewSource` para exibir essa distinção sem sugerir que prévia local e saída Holyrics são idênticas.
- **Layout Bíblia (ordem aprovada):** campo de pesquisa existente → três selects na mesma faixa (Bíblia/Livro, Capítulo, Versículo) → botões existentes de Projetar, Limpar, anterior/próximo versículo e capítulo → QR de pedidos → prévia do telão. Reduzir preview para cerca de 155–175 px em viewport de 360–390 px; compactar cartão, gaps e botões. O campo de referência livre continua disponível.
- **Comandos remotos novos planejados:** `biblebook` (selecionar livro por número), `biblechapterselect` (selecionar capítulo e carregar catálogo sem projetar), `bibleverse` (selecionar versículo e atualizar prévia sem projetar). Reutilizar `project` para envio deliberado. Preservar `ref`, `biblechapter`, `chprev`, `chnext`, `prev`, `next`, `clear` existentes e sua semântica.
- **Grade do Estúdio desktop:** XAML atual usa `WrapPanel ItemWidth=272 ItemHeight=170`, fazendo caber apenas duas colunas na largura disponível. Ajustar apenas a apresentação de `LyricsLineCardsList` para três colunas (alvo ItemWidth≈244, ItemHeight≈150), comprimir margem/padding e largura interna do texto; manter dados, `LyricsCardSequenceBuilder`, seleção/projeção por clique, tempo/cues, metadados, sincronização, salvamento, atalhos, eventos e ordenação intocados.
- **Ajuda:** atualizar apenas texto da seção Bíblia do controle remoto para explicar os três seletores, que a seleção não projeta automaticamente e que Projetar confirma; explicar que a saída é a fonte escolhida no PC, e que a prévia local pode ser uma tradução distinta quando a saída é Holyrics. O help desktop do Estúdio só será alterado se já descrever explicitamente o layout de duas colunas.
- **Arquivos no escopo:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs` (JSON), `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs`, `src/Lyravoxen.Desktop/MainWindow.xaml` (somente DataTemplate/ItemsPanel da grade de cartões), `tests/js/phone.test.mjs`, `tests/csharp_lint.py` e os três registros MD. `MainWindow.xaml.cs`, `MainWindow.QuickBible.cs`, serviços de áudio/player, projeção, Pedidos, fila, Biblioteca, abas Ao Vivo/Letras do controle e integrações compartilhadas ficam protegidas.
- **Testes planejados:** Playwright verifica ordem dos cinco blocos da Bíblia, opções dos 66 livros, encadeamento livro→capítulo→versículo, seleção sem projetar, Projetar confirma, Limpar e navegação existentes, QR no local correto, tamanho intermediário da prévia, rótulo real da fonte PC e aviso de prévia local distinta. Static/C# verifica comandos roteados e semântica `project`. Teste estático XAML verifica grade desktop com ItemWidth/Height compactos que acomodem três cartões; build WPF valida XML/XAML. Diff confirma nenhum arquivo protegido.
- **Próxima ação:** pré-registro e backup concluídos; implementar com o menor diff possível; atualizar a Ajuda; revisar a diff; executar Playwright/Worker/Help/C# checks e build Windows com ZIP/instalador. Testes reais com Holyrics e computador do usuário continuam necessários após CI.

## 02/12/2026 — Continuação aprovada: seletores funcionais da Bíblia móvel + terceira coluna do Estúdio
- **Pedido do usuário:** no Controle remoto > Bíblia, manter a pesquisa no topo; incluir três controles funcionais Livro, Capítulo e Versículo; deixar os botões de ação acima do QR de pedidos; colocar a prévia menor no fim da página, tudo visível no celular sem rolagem vertical. No Estúdio desktop, preencher a faixa vazia marcada na captura com uma terceira coluna e cartões mais compactos para visualizar mais letra sem rolar.
- **Baseline conferida:** branch `feature/lyrics-structure-fast-sync`, HEAD `9c50eadcedde7b7a99b6ceb38ed682663584807a` (run #1516, commit documental). O run #1516 passou `cloud-worker-tests` e `build` e publicou artefatos, mas não contém as novas alterações funcionais desta etapa.
- **Backup criado antes da edição:** `backup/pre-bible-selectors-three-column-2026-12-02-9c50ead`, apontando para o HEAD `9c50ead`. O backup anterior `backup/pre-bible-selectors-and-three-column-editor-2026-12-02-c27fa8a` permanece preservado.
- **Arquivo .sav:** busca recursiva na árvore versionada do commit-base não encontrou arquivo com extensão `.sav`. A continuidade existente está nos Markdown e nas branches de backup; não inventar ou afirmar a existência de um save não localizado.
- **Comportamento aprovado:** escolher Livro atualiza a lista de capítulos e carrega o capítulo inicial; escolher Capítulo carrega os versículos; escolher Versículo atualiza a prévia. Essas escolhas feitas pelo celular não projetam. O botão Projetar continua sendo a única confirmação de envio da seleção feita por esses controles. A pesquisa de referência existente e os comandos atuais conservam sua semântica.
- **Fonte bíblica:** manter a versão/saída definida no computador. Exibir separadamente o nome da fonte de saída e a origem da prévia local, que pode diferir quando a saída é Holyrics. O controle móvel não troca a versão selecionada no PC.
- **Ordem visual móvel:** pesquisa → Livro/Capítulo/Versículo → botões Projetar/Limpar/versículo anterior-próximo/capítulo anterior-próximo → QR → prévia compacta no final. Reduzir paddings e espaços somente na aba Bíblia; priorizar uma única tela móvel sem rolagem vertical nos tamanhos-alvo de teste.
- **Estúdio desktop:** alterar somente o `ItemsPanel` e o template dos itens de `LyricsLineCardsList` para três cartões por linha; reduzir dimensão, margens e padding o suficiente para preencher a largura disponível e mostrar mais blocos, mantendo texto, ordem, seleção, clique que projeta, cues, atalhos, sincronização e salvamento intactos.
- **Arquivos em escopo:** `RemoteControlServer.cs`, `MainWindow.NextLyrics.cs` (estado JSON), `MainWindow.Remote.cs`, `MainWindow.RemoteLive.cs`, `MainWindow.xaml` (somente template/grade de cartões), testes de controle móvel e verificadores diretamente relacionados, Ajuda e registros Markdown. Não tocar em player/áudio, Holyrics compartilhado, player de Bíblia, Pedidos, biblioteca, fila, outras abas, motor de sincronização ou dados persistidos.
- **Testes requeridos:** encadeamento livro→capítulo→versículo; nenhum comando de projeção durante seleção; Projetar envia a seleção; Limpar e navegações antigas continuam; QR e prévia na ordem; fonte PC versus prévia local; rolagem vertical ausente no viewport alvo; três colunas verificadas por XAML/build e teste visual/estrutural. Executar Help coverage, C# static, Worker/Playwright e build Windows + ZIP + instalador.
- **Status pré-código:** inspeção e backup concluídos; implementação desta etapa ainda não iniciada; nenhum teste novo executado. Não considerar #1516 validação destas mudanças.
- **Próxima ação:** implementar diff mínimo, testar seleção sem projeção, validar grade e layout; registrar resultados reais e submeter a CI completa. Teste físico de Holyrics/celular fica pendente após o build.


## 02/12/2026 — Código atualizado; CI pendente
- Controle remoto > Bíblia: seletores Livro/Capítulo/Versículo com comandos de seleção sem projeção; Projetar é confirmação explícita. Pesquisa por referência e comandos legados preservados. QR reposicionado para entre ações e prévia; botão QR mantém classe e estilo. Prévia reduzida para 155–175 px.
- Estúdio desktop: atualização de grade e cartões está em preparação separada; ainda não foi aplicada neste commit.
- Testes da Bíblia atualizados para seleção sem projeção, confirmação e layout. Nenhum teste/build desta alteração foi executado ainda.


## 02/12/2026 — Grade do Estúdio implementada; CI pendente
- `LyricsLineCardsList` agora usa WrapPanel 244×150 e margens/padding menores para caber três cartões por linha na largura útil. O cartão mostra somente “Bloco N” e o texto da letra.
- Dados internos de seção, ocorrência, tempo, confiança, revisão e estado continuam preservados na classe `LyricsEditorCard`; apenas a apresentação foi simplificada. Eventos, ordem dos controles, clique/projeção e sincronização não foram alterados.
- Verificador estático atualizado para as novas dimensões e largura interna. Build/CI ainda pendentes.


## 02/12/2026 — Correção da cascata CSS da prévia móvel
- Primeiro Playwright da etapa detectou uma falha: no breakpoint de até 390 px, o seletor `#biblePreviewText` ainda mantinha min-height 245 px, vencendo a regra geral de 155 px. Corrigido o override móvel para 155–175 px. A falha foi de cascata CSS, não de QR ou comandos.
- Novo Playwright e build Windows ainda pendentes.


## 02/12/2026 — Correção de compilação após CI #1521
- Build WPF identificou `CS0246` em `MainWindow.Remote.cs`: o novo roteamento de seleção de livro usava `BibleBookInfo`, mas esse arquivo parcial não importava `Lyravoxen.Models`. Adicionado somente o using correspondente.
- A etapa `cloud-worker-tests` passou integralmente. A build Windows parou no compile C# antes de gerar artefatos; novo run será executado após esta correção.


## FECHAMENTO — Implementação e CI #1522 aprovadas (02/12/2026)
- **Commit de código validado:** `00070a46cd64902da81e6fc3e5e80aaaaa659bca` na branch `feature/lyrics-structure-fast-sync`.
- **Workflow:** [#1522 — success](https://github.com/jabesguitar/Lyravoxen/actions/runs/46926044802). Jobs `cloud-worker-tests` e `build` concluídos com sucesso.
- **Validações:** protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 verificações), Playwright móvel (incluindo seletores bíblicos, ausência de projeção automática, ordem/altura da prévia e QR), build WPF, engine nativa, bundle, uBlock Origin Lite, cue timeline, ZIP e instalador.
- **Correção intermediária identificada:** o primeiro build falhou por falta de `using Lyravoxen.Models;` em `MainWindow.Remote.cs`; corrigido no commit acima. A rodada final compilou e empacotou com sucesso.
- **Artefatos gerados (não expirados):** `Lyravoxen-Windows-x64-portable` ID `15632495688` (86.777.135 bytes); `Lyravoxen-Windows-x64` ID `15632440648` (86.783.901 bytes); `Lyravoxen-Installer-Windows-x64` ID `15632221052` (61.881.779 bytes).
- **Escopo concluído:** Estúdio desktop com grade compacta 244×150 e três colunas; cartões exibem apenas “Bloco N” e letra, mantendo metadados internos e lógica de sincronização. Bíblia móvel com seletores Livro/Capítulo/Versículo que atualizam seleção/prévia sem projetar; botão Projetar confirma. QR reposicionado entre ações e prévia, sem alterar tamanho/classe; prévia intermediária em 155–175 px.
- **Preservação:** sem alteração da ordem dos controles da aba Cadastro de Letras, nem dos comandos antigos de busca/navegação/projeção, player/áudio, fila, pedidos, biblioteca, sincronização ou integração Holyrics.
- **Limite da validação:** Playwright e build Windows passaram. Falta teste físico no computador/celular do usuário, inclusive seleção de livro/capítulo/versículo com catálogo real e projeção no Holyrics. Nenhum merge em `main` foi realizado.
- **Próxima ação:** baixar o instalador ou ZIP do run #1522, instalar/testar e relatar qualquer diferença visual ou funcional concreta. Não refazer etapas automáticas já aprovadas sem evidência de regressão.


## 02/12/2026 — Ajuste final do Controle remoto > Bíblia (em validação)
- **Pedido autorizado:** retirar somente o quadro inferior de capítulo numérico (informação “Selecionado”, campo e botão “Ir para capítulo”); mover o QR dos pedidos para logo após os controles; ampliar a prévia do telão. Manter pesquisa, seletores Livro/Capítulo/Versículo, Projetar, Limpar telão e navegação por versículo/capítulo.
- **Baseline:** branch `feature/lyrics-structure-fast-sync`, versão documental #1523 / commit de referência `d5d469568204fd6b08a853c8395d1ad8a98b77a5`. Backup criado: `backup/pre-remove-bible-chapter-box-2026-12-02-d5d4695`.
- **Implementação:** removido apenas o cartão de capítulo manual e seus estilos/atualização visual no HTML móvel; mantido o comando legado `biblechapter` no servidor para não quebrar compatibilidade. QR já estava depois dos controles e permanece nesse lugar. Prévia ampliada de 155–175 px para 230–250 px, inclusive no breakpoint móvel. Ajuda atualizada para refletir seletores, confirmação explícita por Projetar e nova ordem QR/prévia.
- **Proteção funcional:** não alterados comandos bíblicos ativos, integração Holyrics, Ao Vivo, Letras, Cadastro de Letras, Pedidos, fila, Biblioteca, player, sincronização ou código WPF de projeção.
- **Testes atualizados:** Playwright agora exige ausência do campo/botão removidos, prévia entre 220–270 px e QR entre controles e prévia; mantém testes de seleção Livro/Capítulo/Versículo sem projeção automática, botão Projetar, referência completa e demais abas.
- **Status:** alterações registradas no código e nos arquivos de continuidade; testes/CI ainda precisam executar. Não declarar compilação aprovada até o GitHub Actions concluir com sucesso.

- **Revisão estática pós-alteração:** 10 verificações de estrutura passaram: IDs do quadro removido ausentes; nenhum JavaScript restante referencia os elementos removidos; QR segue após os controles e antes da prévia; duas regras CSS (base e breakpoint móvel) fixam a prévia em 230–250 px; Ajuda e testes Playwright refletem o novo comportamento.
- **CI/compilação:** ainda não há execução do GitHub Actions associada aos commits desta alteração. A integração GitHub disponível nesta sessão permite editar/consultar arquivos, mas não oferece a ação `workflow_dispatch`; portanto, não vou declarar Playwright, build WPF, ZIP ou instalador como aprovados. O código está atualizado na branch e aguarda disparo do workflow pelo GitHub Actions.


## 02/12/2026 — Busca/colagem de letras dentro de Pedidos no controle remoto
- **Pedido do usuário:** reproduzir no controle móvel o fluxo já existente em Pedidos do computador: abrir Buscar letra por pedido, pesquisar versões ou colar texto e encaminhar a música para Próxima para conferência/projeção manual.
- **Referência analisada:** `MainWindow.Requests.cs` — `BuildRequestLyricsExpander`, `SearchRequestLyricsAsync`, `SaveRequestLyricsCandidate` e `SaveRequestPlainLyrics`. O fluxo original mantém a letra vinculada ao pedido/VideoId, salva texto sem tempos no arquivo permanente, e não altera a música atual.
- **Implementação:** cada cartão em Ao Vivo > Pedidos no controle remoto agora tem `🔎 Buscar letra`. O painel carrega título/intérprete do pedido, permite pesquisar versões no catálogo gratuito, mostra prévias e estado (sincronizada/somente texto), permite selecionar uma versão ou colar letra autorizada.
- **Encaminhamento:** após salvar texto/versão, a música é preparada automaticamente em Próxima quando essa posição está livre. Se outra música ou faixa offline já estiver preparada, ela é preservada e o painel informa que não substituiu. A música atual nunca é iniciada, pausada ou reposicionada por essa ação. O pedido permanece na lista até o operador usar Preparar, evitando remoção inesperada.
- **Proteção:** aproveita o workspace e as rotinas já existentes do desktop; texto fica vinculado ao VideoId exato. Letras somente em texto não são marcadas como sincronizadas e não rodam automaticamente. Resultados sincronizados continuam protegidos pelas verificações existentes contra substituição de tempos.
- **Arquivos atualizados:** `MainWindow.Requests.cs`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.
- **Ajuda:** instruções adicionadas tanto à Ajuda do aplicativo quanto à Ajuda do controle remoto.
- **Testes preparados:** Playwright cobre presença do botão por pedido, carregamento dos metadados, busca e apresentação de candidatos, envio da letra com quebras de estrofe e preparação de Próxima sem tocar a faixa atual. Também verifica que Preparar/Fila/Offline continuam presentes.
- **Backup:** `backup/before-mobile-request-lyrics-2026-12-02` criado antes da implementação.
- **Status:** revisão estática dos arquivos e rotas passou; GitHub Actions ainda não reportou execução associada aos commits desta alteração. Não declarar compilação nem testes Playwright aprovados até o workflow terminar com sucesso.


### Correção de teste — carregamento do painel Buscar letra (02/12/2026)
- Falha observada no CI: os campos Título e Intérprete eram verificados antes de terminar a resposta assíncrona de `reqlyricsstate`; o painel já estava visível, mas ainda não havia concluído a hidratação dos dados. O clique de busca também podia ocorrer antes da liberação dos controles.
- Ajuste: o painel agora mostra “Carregando título e intérprete do pedido…”, mantém campos e ações desabilitados durante a carga, libera os controles a partir dos elementos do próprio painel e marca `data-state-loaded=1` ao concluir.
- Teste Playwright atualizado para aguardar o estado carregado, em vez de apenas aguardar o painel ficar visível.
- Correção de escopo JavaScript: a liberação usa `panel.querySelectorAll('input,textarea,button')`, evitando referências a variáveis locais inexistentes.
- Ainda pendente: confirmar a execução do workflow no commit atual e verificar o resultado completo do teste móvel e da compilação Windows. Nenhum resultado de CI foi declarado como aprovado nesta etapa.


### Ajuste complementar do teste de seleção de versão (02/12/2026)
- O CI passou pelo carregamento do painel e pela busca; a falha seguinte ocorreu após selecionar uma versão, ao aguardar a troca para a aba Próxima.
- Causa identificada no mock de `tests/js/phone.test.mjs`: a resposta simulada usava “próxima música preparada” com inicial minúscula, enquanto o controle procura a frase “Próxima música preparada” para abrir a aba. A resposta real do servidor usa a inicial maiúscula.
- Correção: texto da resposta simulada alinhado ao contrato real, sem alterar código de produção ou comportamento funcional.
- Commit do teste: `b5e84417480d93a6dd46e88f616bed1c5dc62635`. Aguardar nova execução do Actions para validar a suíte completa e a compilação.


## 02/12/2026 — Validade de cópia offline confirmada no celular
- **Pedido do usuário:** em Ao Vivo > Pedidos, ao tocar em ⬇ Offline, a escolha da validade (5, 7, 14 ou 30 dias) deve acontecer no próprio celular; após confirmar, o computador deve executar o download/validação e salvar a cópia na Biblioteca Offline, sem abrir a pergunta dos dias no PC.
- **Causa encontrada:** o botão móvel enviava apenas o ID e o comando remoto chamava diretamente `ImportOfflineForRequest`, que abria `PromptForText` no computador.
- **Implementação:** botão Offline móvel agora solicita os dias no próprio navegador do celular, valida somente 5/7/14/30 e envia `requestId` + `days`. O roteador remoto valida os dados e aguarda a nova rotina assíncrona compartilhada `ImportOfflineForRequestAsync(request, days)`.
- **Preservação:** a janela Pedidos do computador continua usando o mesmo diálogo e agora chama a rotina compartilhada com os dias confirmados. Download YouTube/autorização, download direto MP3/WAV, fallback para arquivo local, pasta Pedidos recebidos, vínculo pelo ID, expiração, salvamento da biblioteca e estado do pedido foram mantidos. A confirmação de autorização de áudio YouTube na primeira utilização e a seleção de arquivo local em caso de fallback continuam no computador, pois são etapas distintas da escolha de validade.
- **Ajuda:** atualizada para explicar a confirmação dos dias no celular e o salvamento no computador.
- **Testes:** Playwright atualizado para simular o prompt móvel e verificar que 14 dias e o ID do pedido chegam ao comando remoto; teste estático verifica que o computador chama a rotina compartilhada. Execução do CI/build ainda pendente.
- **Arquivos alterados:** `MainWindow.Requests.cs`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs`, este registro e `MEMORIA_CONTINUA.md`.
- **Escopo protegido:** nenhuma alteração intencional em reprodução, fila, sincronização de letras, Bíblia, layout geral ou demais controles de Ao Vivo.


## 02/12/2026 — Correção do teste de confirmação após o prompt Offline no celular

- Falha observada no Actions: `FALHOU: preparar sem próxima anterior não pede confirmação` (celular: 200 ok, 1 falhas).
- Causa confirmada no teste `tests/js/phone.test.mjs`: o teste global acumula diálogos do Playwright. A nova etapa Offline abre corretamente um `window.prompt` para escolher 5/7/14/30 dias; esse prompt permanecia no array `dialogs`. Mais adiante, a asserção de preparar pedido sem próxima anterior verificava `dialogs.length===0` e interpretava o prompt esperado de prazo como se fosse uma confirmação indevida.
- Correção mínima: o teste agora verifica que o prompt de prazo realmente apareceu e, após validar o payload enviado ao computador, limpa o histórico de diálogos antes do teste independente de preparação da próxima música. Nenhum comportamento de produção foi alterado nesta correção.
- Arquivo alterado: `tests/js/phone.test.mjs`.
- Commit: `b149e6baf3dcc51273f57408ff89fabd74352014`.
- Estado de validação: correção enviada para a branch; ainda é necessário confirmar o resultado do GitHub Actions no commit novo. Não declarar build/testes aprovados até a execução terminar.
- Observação separada: o relatório técnico do usuário também registra `System.IndexOutOfRangeException` em `BuildCurrentLyricsDraftCues()` (LyricsEditor.cs:1538) durante failover YouTube→offline, com zero frases temporizadas. Esse problema é independente e permanece pendente de investigação própria.


### 02/12/2026 — correção do teste de validade Offline no celular (segunda falha)
- Falha reportada: `FALHOU: controle móvel solicita a validade no próprio celular`.
- Causa confirmada por inspeção do teste: `offlinePromptAccepted` era calculado antes do clique no botão Offline. Assim, o teste consultava o histórico de diálogos antes de o `window.prompt` ser disparado e falhava mesmo com o código de produção contendo o prompt e enviando `{requestId, days}` ao computador.
- Correção mínima: mover a verificação de `dialogs.some(...)` para depois do clique e da espera pelo diálogo. O payload continua validado para 14 dias e o teste verifica que o computador chama `ImportOfflineForRequestAsync(request, input.Days)`.
- Nenhum código de produção, fluxo de download ou funcionalidade do aplicativo foi alterado nesta correção; somente `tests/js/phone.test.mjs` foi modificado.
- Commit da correção: `bd320dcc9c328a0fd1ac15be20ceed70ad516e42`.
- Validação: aguardando execução do GitHub Actions acionada pelo push. Não declarar testes ou compilação aprovados até conferir os resultados da execução.


### 02/12/2026 — correção do erro de compilação no salvamento Offline
- Erro reportado no `dotnet publish`: `MainWindow.Requests.cs(1336,59): CS0126 An object of a type convertible to 'string' is required`.
- Causa confirmada: `ImportOfflineForRequestAsync` foi refatorado para retornar `Task<string>`, mas o caminho de cancelamento do fallback para endereço direto ainda continha um `return;` sem valor.
- Correção mínima: substituir esse retorno por `return "Download cancelado.";`, mantendo o cancelamento e a lógica de download/importação intactos.
- Varredura do método completo após a correção: nenhum `return;` sem valor restante; os caminhos de sucesso e exceção já retornavam string.
- Arquivo de produção alterado: `src/Lyravoxen.Desktop/MainWindow.Requests.cs`. Nenhuma outra funcionalidade foi modificada. O aviso CS8629 em `LyricsEditor.cs` e avisos CS8602/CS4014 em `MainWindow.xaml.cs` não são erros bloqueantes deste publish e ficaram fora do escopo.
- Commit: `5645e55c9939ccca2093ae720f3e13fc21de2491`.
- Validação pendente: executar novamente `dotnet publish src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj -c Release -r win-x64 --self-contained true -o artifacts/windows-x64` e os testes JS/Playwright no Actions. Não declarar compilação aprovada antes de ver o resultado verde.


## ETAPA EM ANDAMENTO — failover automático YouTube ↔ offline (02/12/2026)
- **Base:** `feature/lyrics-structure-fast-sync`, commit `803613a72a8fd18448f92849b034724ba1ff0d8b` (último build #1572 informado pelo usuário como SUCCESS).
- **Pedido:** reduzir o atraso de failover/retorno, usar automaticamente a cópia offline já baixada e manter áudio, posição e letra sem operação manual; não alterar o que já funciona.
- **Relatório analisado:** cópia local correspondente encontrada por ID, mas `Cues=0`; transição tentou iniciar, porém falhou por `IndexOutOfRangeException` em `BuildCurrentLyricsDraftCues → CaptureLyricsEditorDraftBeforeMediaTransition → PlayLocalAudio → SwitchToOfflineAtCurrentPositionAsync`. O estado final também reporta zero frases temporizadas no Ao Vivo.
- **Diagnóstico de código:** monitor de 1 s, limiares de 3 s buffering/5 s sem avanço, mais duas falhas de sonda; página de player já publica tempo/estado a cada 200 ms. Caminho automático passa pela captura de rascunho do editor, que não deve bloquear o áudio.
- **Escopo autorizado:** arquivos do monitor/failover e snapshot do editor estritamente necessários; testes de timeline; Ajuda apenas no texto da troca automática; documentação e continuidade. Não alterar layout, ordem/controles, Pedidos, biblioteca persistida, controle remoto, fila, Bíblia, Holyrics ou tema. Não mesclar em `main`.
- **Critério de sincronização:** preservar e usar cues válidos já carregados. Se tanto a ficha online quanto a cópia offline não tiverem cues, não há tempos para avanço automático da letra; registrar como pré-requisito/limite, nunca fabricar tempos.
- **Concluído antes do código:** AGENTS, instruções Copilot, memória/retomada e arquivos obrigatórios de continuidade foram consultados; branch e HEAD conferidos; roteiro antigo de failover revisado. Pré-registro foi preparado para commit separado antes do código.
- **Pendências:** implementar; incluir testes para transições/limiares e captura resiliente; rodar cloud-worker-tests, Help coverage, C# static, offline media tests, timeline e build Windows; revisar diff; testar queda/retorno de rede e projeção no PC do usuário.
- **Próxima ação:** concluir o pré-registro no GitHub e então aplicar a correção mínima; confirmar o run/artefatos antes de pedir instalação.


## ATUALIZAÇÃO — failover online/offline (02/12/2026, CI pendente)
- Pré-registro: `cdc4d8c25f6a092951f06ce3cd78cbaaf1ac654f`, feito antes do código.
- Captura do rascunho do Cadastro agora é protegida: exceção registrada, mas não bloqueia `PlayLocalAudio`. Armazenamento e isolamento por faixa permanecem.
- Monitor reduz para 2 s em buffering persistente e 3 s sem avanço. A cópia local só é pausada depois que o YouTube confirma reprodução e alinhamento.
- Cues ativos são preservados; o relatório tem Cues=0, portanto a letra não avança automaticamente sem sincronização temporizada preparada.
- Próxima ação: revisar diff, fazer commit, confirmar CI/artefatos e testar perda/retorno real de rede.


## Ajuste complementar — cues salvos no retorno online (02/12/2026)
- O Ao Vivo usa cues da ficha de reprodução salva no retorno YouTube; o rascunho permanece isolado no Cadastro.
- Entrada no failover não refaz a captura do editor; atualiza apenas o estado do editor da mesma faixa e preserva os dados pendentes.
- CI e validação física de rede pendentes.


## BLOQUEIO EXTERNO — workflow não disparado (02/12/2026)
- HEAD atual: `469369ceba317cc1449c8143718cf288da567170`.
- A lista de execuções do GitHub Actions ainda não apresenta run associado a esse HEAD (nem ao commit anterior `c9f3f05`); o último verde continua sendo #1572 no código-base `803613a`.
- O conector disponível permite editar/commitar, mas não executar `workflow_dispatch`. Portanto, não há build, testes, Portable ZIP ou instalador validados para esta etapa.
- Próximo passo: GitHub → Actions → Windows build → Run workflow → selecionar `feature/lyrics-structure-fast-sync`; depois conferir os dois jobs e artefatos.


## ETAPA EM ANDAMENTO — limites da Bíblia + retomada automática do failover (02/12/2026)
- Pedido: corrigir excesso de versículo para o máximo real do capítulo, manter capítulo no máximo do livro; failover deve retomar ponto/volume e voltar ao YouTube sem clique manual; investigar latência aproximada de 4 s.
- Evidências: três capturas do usuário em 02/12/2026; Bíblia Habacuque 3 com entrada 201; failover offline reiniciou do começo/volume diferente; retorno online exigiu Play.
- Auditoria: capítulo já tem clamp; versículo apenas valida 1–176 e rejeita excesso. Contagem precisa vir da fonte selecionada. Failover usa GetPlaybackSeconds + MediaOpened seek; offline recebe OfflineVolumeSlider.Value; retorno depende de sonda HTTP e confirmação.
- Backup: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701, base 2679701e34a8a1e2dc10317795b87eeaec95f594.
- Escopo: QuickBible e contagem; failover/volume/posição; testes; Ajuda; Controle remoto apenas se necessário. Não tocar nas demais abas; sem merge em main.
- Estado: pré-registro e auditoria inicial concluídos; implementação ainda não iniciada. Build #1576 anterior cancelado; #1575 sucesso apenas documental.
- Próxima ação: confirmar fonte da contagem e rastrear posição/volume/estado; implementar e rodar testes/CI.


## ESTADO ATUAL — clamp bíblico + failover (02/12/2026)
- HEAD de código: fce3b46a2cf612166086ab61b3193dfe8f2ff1cf. Backup: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701.
- Bíblia: clamp por contagem real da prévia local; saída Holyrics não espera a prévia e delega validação quando a contagem ainda não chegou. Testes adicionados para 20/21/201 com máximo 19 e capítulo acima do máximo.
- Failover: volume capturado no heartbeat YouTube, transferido para o player local e restaurado ao retornar; autoplay online mudo até estado PLAYING; seek local reaplicado e posição real verificada; limiares 1,5 s.
- Ajuda Ao Vivo e Bíblia atualizadas; Controle remoto não alterado por não haver função remota relacionada.
- CI #1579/#1580 falhou em C# static por uma versão inicial que bloqueava a saída Holyrics pela prévia local; correção no HEAD fce3b46. CI #1582 estava em andamento no último registro. Confirmar resultado, build e artefatos.
- Teste físico ainda pendente. Não distribuir build até Actions verde e não declarar comportamento real aprovado antes do teste de rede.


## Correção da CI #1583 — prioridade do buffering (02/12/2026)
- Diagnóstico confirmado no log: o teste falhou em `player health: buffering below 1.5 seconds is tolerated` (Program.cs linha 815). O monitor aplicava o relógio de ausência de progresso mesmo enquanto o estado do player era BUFFERING, causando failover antes do fim da tolerância de buffering.
- Correção em `YouTubePlaybackHealthMonitor.IsStalled`: quando existe buffering ativo, somente o cronômetro de buffering decide; o relógio de ausência de progresso volta a valer após sair do buffering.
- A bateria de testes já cobre a tolerância de buffering, disparo após o limite, retomada de progresso, ausência de progresso, pausa e seek para trás.
- A CI #1583 falhou apenas na etapa `Test cue timeline`; `cloud-worker-tests` passou e os testes de limites bíblicos passaram antes da falha. A compilação/artefatos ainda não foram validados.
- Próxima etapa: confirmar o novo run completo e corrigir qualquer falha adicional antes de distribuir o Portable.


## NOVA ETAPA — desbloqueio remoto de Letras ao fim da música (02/12/2026)
- **Pedido ativo:** manter a proteção de faixa sincronizada durante reprodução; liberar automaticamente Preparar/Pesquisar/Colar no controle remoto assim que a música terminar. O refresh do navegador deve refletir o estado correto. Manter o botão desktop existente de conferência/edição.
- **Diagnóstico:** `EndPlayback()` seta `_playbackEnded=true`, mas `BuildRemoteLyricsStateJson()` não considera essa flag ao gerar `synchronized`. O HTML do controle bloqueia campos baseado nesse valor. A raiz está no estado JSON enviado pelo desktop, não em cache do navegador.
- **Escopo previsto:** `MainWindow.RemoteLive.cs`, teste de regressão do estado remoto, Ajuda/documentação somente se necessário. Sem alterações ao player, cues, salvamento, outras abas ou ao botão desktop de conferência.
- **Estado:** diagnóstico e pré-registro concluídos; implementação ainda não iniciada.
- **Próxima ação:** corrigir a condição de bloqueio remota, validar fim natural/manual e pausa, atualizar docs e executar CI. Não recomendar instalação antes da CI verde.

## Implementação — desbloqueio remoto após fim da música (02/12/2026)
- Corrigido `synchronized` no JSON remoto: sincronização salva só mantém o Cadastro bloqueado enquanto `!_playbackEnded`.
- Preservados botão desktop de conferência/edição, cues salvas e bloqueio durante pausa.
- Alterados: `MainWindow.RemoteLive.cs`, `tests/js/phone.test.mjs`, `MainWindow.Help.cs`; commits `d78ea69`, `f704b0e`, `9aca7cc`.
- CI #1592 estava em andamento; aguardar nova execução após este registro. Teste físico no celular pendente.
- Próxima ação: validar CI e testar fim natural, encerramento manual, pausa e áudio offline.


## NOVA ETAPA — Download offline pelo Controle remoto (02/12/2026)
- **Pedido:** selecionar 5/7/14/30 dias em Pedidos no celular deve iniciar no PC anfitrião o mesmo download/salvamento que funciona no desktop.
- **Auditoria:** o comando móvel já chega como `reqdownload` e chama a rotina compartilhada `ImportOfflineForRequestAsync`. A rota HTTP espera a conclusão do handler e tem timeout de 45 s; os testes atuais validam somente prompt/payload/chamada, não o início independente nem a gravação final.
- **Escopo:** desacoplar a resposta HTTP da execução no PC, reutilizar a rotina desktop e impedir duplicação do mesmo pedido. Preservar autorização, fallback, armazenamento, validade e o botão desktop; nenhuma mudança em outras abas/funções.
- **Implementação:** o comando remoto agora dispara `CompleteRemoteRequestOfflineAsync` no PC e responde sem esperar o download completo; downloads simultâneos do mesmo pedido são bloqueados. A rotina compartilhada do desktop permanece intacta.
- **Commits:** `45c9876` (código), `221e271` (testes), `f9f7407` (Ajuda). Pré-registro: `130d9ff`, `c3599b9`, `cbba827`.
- **Estado:** código e documentação enviados; CI ainda precisa ser conferida. Teste real no computador/celular ainda pendente.
- **Próxima ação:** confirmar CI verde e depois testar um pedido real: selecionar 30 dias no celular, confirmar que o PC inicia o download e que o arquivo aparece em Biblioteca Offline > Pedidos recebidos com validade de 30 dias.


# OBJETIVO ATIVO — VERSÃO LYRAVOXEN EQUIPE (02/12/2026)

- Branch isolada: `feature/equipe-layout-right-sidebar`, criada a partir de `feature/lyrics-structure-fast-sync`.
- A versão Principal permanece na branch original, sem alterações por esta tarefa.
- Pedido aprovado: criar uma cópia Equipe com a barra lateral de navegação e o logotipo reposicionados para a direita, mantendo exatamente as dimensões, proporções, espaçamentos, identidade visual e seis destinos atuais (Ao Vivo, Cadastro de Letras, Próxima Música, Bíblia, Biblioteca Offline e Ajuda).
- Escopo exclusivo: apresentação/posicionamento da barra lateral no XAML; nenhuma alteração de handlers, comandos, player, sincronização, biblioteca, Bíblia, controle remoto, serviços ou contratos.
- A versão Equipe deve ter artefatos identificáveis separadamente da Principal. Antes de alterar identidade de assembly/instalador ou diretórios de dados, verificar referências e evitar mudanças de comportamento ou colisão de instalação.
- Registro prévio: esta intenção e os arquivos planejados foram registrados antes da implementação. Arquivos de código previstos: `src/Lyravoxen.Desktop/MainWindow.xaml`; workflow Windows e script de instalador somente se forem estritamente necessários para distinguir os artefatos; documentação de continuidade.
- Validação: diff restrito ao layout lateral e empacotamento; testes de continuidade/Help/Worker/mobile/timeline e build Windows; conferir que a Principal não recebeu commits. Não declarar teste físico concluído.
- Estado: pré-registro concluído; implementação pendente.
- Próxima ação: aplicar o espelhamento horizontal da barra lateral na Equipe, sem tocar nos controles internos.


## Correção do download offline pelo controle remoto — 02/12/2026

- Relato confirmado pelo usuário com captura: no controle móvel, Pedidos → Offline → validade (ex.: 30 dias) retornava “Não foi possível identificar o pedido.”; o PC não iniciava o download.
- Causa no código: a página do controle envia JSON com a propriedade camelCase `requestId`; `MainWindow.Remote.cs` desserializava `RemoteRequestOfflineInput` com as opções padrão de `System.Text.Json`, que por padrão não ignoram diferença entre maiúsculas/minúsculas. A propriedade C# é `RequestId`, portanto ficava vazia e a validação rejeitava o comando.
- Correção mínima em ambas as variantes: configurar somente essa desserialização com `PropertyNameCaseInsensitive = true`. Aceita o formato enviado pelo celular e também mantém compatibilidade com o nome PascalCase. Não altera o payload do controle, o protocolo geral nem o caminho do download.
- A execução continua usando `ImportOfflineForRequestAsync(request, days)`, a mesma rotina do botão desktop, com a trava de download duplicado já existente.
- Teste mobile reforçado em `tests/js/phone.test.mjs` para verificar que o handler ativa a desserialização case-insensitive e mantém a chamada à rotina desktop.
- Ajuda atualizada em `MainWindow.Help.cs` com o passo a passo no controle móvel e validade 5/7/14/30 dias.
- Arquivos alterados nas duas branches: `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `tests/js/phone.test.mjs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs`, além dos dois registros de continuidade.
- Commits Principal: `7ce088c` (handler), `f0c25e7` (teste), `aab6b37` (Ajuda). Commits Equipe: `7acbae0` (handler), `c963d14` (teste), `7a0a984` (Ajuda).
- CI Principal #1616 / run `46977530901`: em andamento no registro inicial. CI Equipe #1620 / run `46977565625`: na fila. Não afirmar aprovação antes da conclusão.
- Não alterados: tela/estrutura visual do controle remoto, fluxo de outros comandos, rotina de importação, player, sincronização, Bíblia, pedidos no desktop, biblioteca offline ou qualquer comportamento que já funciona.
- Próxima ação: acompanhar ambas as CIs; se verdes, validar em uso real com um pedido pendente, selecionar 30 dias no celular, confirmar o início no PC e verificar a cópia na Biblioteca Offline com validade correta.


### Correção de teste após CI — 02/12/2026

- A execução #1637 falhou no passo **Test mobile remote page**, linha 208 de `tests/js/phone.test.mjs`: `TypeError: live is not a function`. Os passos anteriores, incluindo verificações C# e serviço offline, passaram; não foi falha de compilação do aplicativo.
- Causa: a função auxiliar `live()` pertence ao contexto Node.js do teste e foi chamada incorretamente dentro de `page.evaluate`, que executa no contexto do navegador.
- Correção isolada: calcular `const finalOfflineState = live()` no Node e passar esse objeto serializável para `page.evaluate(state => render(state), finalOfflineState)`. Nenhuma lógica do aplicativo, fluxo de download, layout ou funcionalidade foi modificada por essa correção.
- Commits de correção do teste: Principal `dad77c3`; Equipe `5d26213`. Aguardar novas execuções CI antes de declarar aprovado.


## 2026-12-07 — Preparação da integração do motor IA nas variantes Windows (Equipe)

- Pedido do usuário: concluir a integração do motor IA nos layouts Windows Principal e Equipe e nos respectivos controles remotos, preservando integralmente os layouts aprovados; entregar instalável e portable de cada variante.
- Etapa em andamento: auditoria comparativa e preparação do porte seletivo. Nenhuma implementação de IA foi aplicada ainda nesta etapa documental.
- Bases protegidas: Principal usa o layout aprovado da variante esquerda; Equipe usa o layout aprovado da variante direita. Não substituir os respectivos XAMLs nem copiar o controle remoto antigo do branch do motor IA.
- Evidência inicial: o painel IA `MainWindow.AiQuickPanel.cs` existe no branch `feature/ai-lyrics-sync-engine`, mas não está nas duas branches de integração. O projeto IA também contém serviços/modelos de WhisperX e recursos de preparação que precisam ser mapeados individualmente antes de copiar.
- Controle remoto: os arquivos remotos da Equipe nas branches de integração correspondem à referência `feature/equipe-layout-right-sidebar`; o controle remoto do motor IA é anterior e não será usado como base. A Principal será comparada com suas referências aprovadas antes do porte.
- Próximas ações: mapear dependências e pontos de integração do painel/engine; portar seletivamente nas duas variantes; integrar IA no controle remoto atual sem alterar suas áreas; habilitar CI nas branches de integração; executar build e gerar os quatro artefatos.
- Restrições: não alterar `main`, não fazer merge, não declarar 100% de IA (a validação acústica real e o aceite físico continuam pendentes), não declarar artefatos antes de existirem.



## 2026-12-07 — Compatibilidade do motor IA com o serviço de letras atual (Equipe)

- Corrigida incompatibilidade encontrada pela CI: `AiPreparationCoordinator` dependia de `LyricsPreviewService.CheckLocal` e `CheckOnlineAsync`, ausentes no serviço mais recente da variante.
- Portadas somente as duas rotinas necessárias do motor IA para o serviço atual, preservando a implementação recente de `CheckAsync`, resolução de metadados e busca por candidatos. O resultado local sem correspondência usa o estado `NotFound` existente na variante.
- Commit da correção: `5294c7b75014052f17e4c36b7b22169285579851`.
- CI disparada para o commit; na última consulta ainda estava em execução, portanto compilação WPF e artefatos não estão confirmados.
- O painel visual IA do branch do motor depende de controles do XAML antigo que não existem no layout atual. A integração visual deverá ser feita seletivamente no espaço atual, sem substituir o XAML aprovado.
- O controle remoto atual das duas variantes permanece preservado; a integração de ações IA no controle ainda não foi concluída.
- Próxima etapa: validar CI, adaptar a UI IA às duas janelas atuais, conectar handlers/serviços e adicionar comandos IA ao controle remoto atualizado; depois gerar os quatro pacotes.


## 2026-12-07 — REGRA BLOQUEANTE: layout novo é a única base autorizada; integração IA sem regressão

### Decisão explícita do usuário
- O layout novo aprovado de cada variante é a única interface-base válida: Principal (feature/ai-sync-original-left, navegação à esquerda) e Equipe (feature/ai-sync-equipe-right, navegação à direita).
- É proibido alterar, substituir, restaurar, reaproveitar ou voltar ao layout antigo para integrar qualquer funcionalidade. O layout novo só poderá ser modificado mediante solicitação explícita do usuário para mudança, renovação ou criação de layout.
- Esta regra vale para todas as conversas futuras, agentes, lotes, branches, commits, builds, instaladores e portables. Deve ser lida antes de qualquer alteração Windows.
- A IA já existente deve ser reutilizada. Não recriar o motor, não reiniciar o projeto e não usar o painel antigo como fonte de XAML. Adaptar a integração da IA ao layout novo, preservando integralmente geometria, dimensões, posições, abas, ícones, margens e comportamento visual aprovados.
- O painel/controles antigos só podem ser removidos depois de mapear dependências e comprovar que nenhum serviço, modelo ou fluxo do motor IA depende deles. Remover referências obsoletas sem apagar serviços/modelos úteis do motor.
- Integrar também a IA no controle remoto ATUAL, preservando o visual, os comandos e as áreas existentes. Não copiar nem restaurar o controle remoto antigo do branch IA.
- Instalação, dependências, preparação e inicialização necessárias devem ficar incorporadas ao instalador/aplicativo. O usuário não deve precisar executar PowerShell nem comandos manuais.

### Correção de rumo e dificuldade identificada
- O erro de abordagem foi tentar portar o painel IA dependente do XAML antigo antes de adaptar sua camada visual aos XAMLs novos já aprovados.
- A dificuldade real é de integração de dependências e contratos: o painel antigo referencia controles/nomes ausentes no layout novo; é necessário separar motor/serviços/modelos da camada visual antiga e conectar os serviços a entradas e estados compatíveis com a interface atual.
- Isso não justifica recriar a IA, refazer o layout ou executar novamente etapas já concluídas. O trabalho deve ser uma adaptação seletiva, com testes de integração e build.

### Estado comprovado nesta atualização
- Principal run #2358 (47740037463): cloud-worker-tests concluído com SUCCESS; job build ainda em andamento, empacotando Portable ZIP. Nenhum artefato estava publicado na consulta.
- Equipe run #2359 (47740043104): cloud-worker-tests concluído com SUCCESS; job build ainda em andamento, upload do pacote Windows em execução. Nenhum artefato estava publicado na consulta.
- Esses testes validam serviço offline, Help coverage, verificações estáticas C#, Cloudflare Worker, formulário público e página remota móvel. Não validam sincronização acústica por IA nem integração visual da IA nos layouts novos.
- A entrada visual IA ainda não está integrada aos layouts novos e os comandos IA no controle remoto atual ainda estão pendentes. Portanto, esses builds em andamento não devem ser apresentados como entrega IA pronta.

### Próxima execução obrigatória — sem reiniciar o projeto
1. Preservar os XAMLs atuais e comparar seus SHAs antes/depois de cada lote.
2. Isolar/reutilizar motor, serviços e modelos IA já portados; remover dependência do painel/XAML antigo.
3. Integrar entrada e painel IA discretos nas duas interfaces atuais, sem mudança de geometria não autorizada.
4. Integrar comandos/estado IA no controle remoto atual nas duas variantes.
5. Incorporar instalação/preparação/recursos necessários no instalador e no aplicativo; sem comandos PowerShell para o usuário.
6. Rodar CI completa, revisar diffs de XAML/controle remoto, confirmar quatro artefatos reais e só então liberar teste do usuário.
7. Registrar resultados, dificuldades e SHAs reais neste arquivo e em MEMORIA_CONTINUA.md.

Próxima ação: concluir a integração seletiva do motor IA no layout novo e no controle remoto atual; não pedir ao usuário para executar PowerShell. Não declarar concluído nem enviar pacote sem a IA acessível no aplicativo.


## 2026-12-07 — Resultado final das execuções #2358/#2359

- Principal run 47740037463: cloud-worker-tests SUCCESS; job build terminou CANCELLED. Foram publicados somente os artefatos Lyravoxen-Principal-Windows-x64 (ID 16025711352) e Lyravoxen-Principal-Windows-x64-portable (ID 16024874545). Não há artefato de instalador nesta execução.
- Equipe run 47740043104: cloud-worker-tests SUCCESS; job build terminou CANCELLED. Foram publicados somente Lyravoxen-Equipe-Windows-x64 (ID 16025672725) e Lyravoxen-Equipe-Windows-x64-portable (ID 16025572276). Não há artefato de instalador nesta execução.
- Os ZIPs são resultados de build do estado desses commits, não uma entrega da integração IA na interface. A entrada visual IA e a integração no controle remoto atual ainda não foram concluídas; não apresentar esses pacotes como versão IA pronta para teste.
- O usuário solicitou não usar PowerShell: toda preparação/instalação necessária deve estar no instalador/aplicativo. O instalador ainda não foi publicado por esses runs.
- Próxima ação: finalizar integração da IA nas duas interfaces novas e nos controles remotos atuais; ajustar workflow para completar o job build e publicar os instaladores; executar novamente e verificar os quatro artefatos.


## 2026-12-07 — Lote rápido de integração IA: entrada no desktop e no controle remoto atual

- Regra mantida: layout novo é a única base; não substituir XAML, não alterar dimensões/estrutura e não restaurar interface antiga. Alteração visual somente por pedido explícito do usuário. Nesta etapa foram adicionados apenas pontos de acesso funcionais.
- Principal: adicionado botão compacto `✨ IA` na barra de ações existente da aba Ao Vivo, ligado ao método já existente `OpenAiQuickPanel_Click` em `MainWindow.AiQuickPanel.cs`.
- Equipe: mesmo ponto de acesso `✨ IA`, mantendo a variante com navegação lateral direita.
- Controle remoto atual das duas variantes: adicionada aba `✨ IA`, painel de orientação e comando `aiopen`; o handler desktop abre o assistente existente no computador. A navegação JS foi atualizada para mostrar/ocultar corretamente o painel `p-ai` e destacar a aba.
- Reutilização confirmada: `MainWindow.AiQuickPanel.cs`, `AiPreparationCoordinator`, `LiveAudioTranscriptionService` e `WhisperXSetupService` já existem nas branches. Não houve recriação do motor.
- Commits Principal: XAML `2a44e6c`; comando remoto `937c3dd`; aba remota `5dc5598`; correção da navegação remota `8f33746`.
- Commits Equipe: XAML `ef32abc`; comando remoto `b8dead3`; aba remota `78f43ab`; correção da navegação remota `ecbf2aa`.
- Integridade visual: os XAMLs-base eram `934509533f443ac2d51e3bafd818d571fdd1041e` (Principal) e `3acbd41a6b4e46116b6b016cc00f068bd4d7dcd0` (Equipe). As mudanças foram inserções pontuais, sem substituição do layout. Conferir diff final e geometria no teste visual.
- CI dos commits finais de código: Principal run `47741605957`; Equipe run `47741612991`. No momento do registro, ambos estavam `pending`; build, testes e artefatos ainda não confirmados.
- Limite desta entrega parcial: a aba remota abre o assistente na tela do PC; não executa o alinhamento completo remotamente no navegador. A UI IA continua sendo uma janela auxiliar aberta pelo botão do layout atual. Integração remota mais profunda de estados/ações de preparação ainda precisa de validação/implementação.
- Preparação: `WhisperXSetupService` e o script `ai/whisperx-aligner/prepare_whisperx_pt.ps1` já são empacotados pelo projeto e executados pelo próprio aplicativo; o usuário não precisa abrir PowerShell. A preparação do modelo permanece iniciada pela interface IA e exige conexão na primeira instalação. Não afirmar que o modelo já vem pré-instalado no instalador.
- Próximas ações: validar CI final; corrigir falhas concretas; revisar diff de XAML e HTML remoto; finalizar integração de estado/ação IA necessária no controle remoto; confirmar o empacotamento dos quatro artefatos antes de pedir teste ao usuário.


## 2026-12-07 — Correção responsiva das quatro abas principais (Equipe)

- Evidência da falha: workflow `47741674085`, job móvel `146374111679`; 210 verificações aprovadas e uma falha: as quatro abas principais não permaneceram na mesma linha em viewport de 360 px.
- Causa localizada no CSS embutido em `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`: a grade tinha quatro colunas, mas os itens não limitavam explicitamente largura/mínimo/tamanho de caixa, permitindo que regras globais de botões causassem estouro.
- Correção aplicada seletivamente: `.tabs` agora ocupa 100% com `min-width:0` e `box-sizing:border-box`; cada botão recebe `width:100%`, `min-width:0`, `max-width:100%`, `box-sizing:border-box`, `overflow:hidden` e `text-overflow:ellipsis`. Mantidas as quatro colunas e a ordem das abas; sem alteração do layout desktop.
- Commit real: `4c5a40406a33cf28e3b00396cb00ad511d0c9086` na branch `feature/ai-sync-equipe-right`.
- Estado após o commit: CI disparada automaticamente pelo push; aguardando resultado. A correção ainda não é considerada validada até o teste Playwright passar.
- Próxima ação: validar o run desse SHA; se aprovado, repetir a verificação de build e artefatos. A integração funcional completa do motor IA continua pendente e não é declarada concluída.


## 2026-12-07 — Paridade IA e correção de encerramento do reconhecimento

- Branch de trabalho: `feature/ai-sync-equipe-right`. Branch complementar: `feature/ai-sync-original-left`.
- CI final aprovado: Principal run `47753620010` / SHA `9910de3a5043d58224125aae61da57f3d134ca38`; Equipe run `47753633993` / SHA `d0691083cc323e2a8e0ad0e8350c9f685b899552`. Ambos passaram nos jobs de testes e build Windows e publicaram executável, portable e instalador.
- Auditoria: os 22 arquivos relevantes de serviço/modelo do motor antigo estão presentes nas duas branches novas. A integração compartilhada e a revisão de perfis foram alinhadas entre Principal e Equipe; os XAMLs atuais foram preservados.
- Correção crítica: o encerramento anterior podia cancelar o worker antes de drenar os segmentos e remover o handler de transcrição antes da entrega dos eventos finais. Criada `LiveAudioSegmentQueue`; o serviço agora conclui a captura, faz flush do bloco parcial, drena a fila e aguarda o worker. A janela mantém handler/estado ativos e entrega cada callback ao Dispatcher antes de salvar o perfil NeedsReview.
- Testes: fila drenável, ordem dos segmentos, bloco final e fila vazia; testes de paridade verificam a ordem segura de encerramento. C# static checks, paridade IA e Test cue timeline passaram nos dois CIs.
- Progresso oficial do motor permanece 92/100. Restam 6 pontos de avaliação acústica em três gravações reais pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção. Não creditar esses pontos por CI sintético.
- Artefatos Principal: IDs `16031760579`, `16031037674`, `16030628182`. Artefatos Equipe: IDs `16031188501`, `16031671190`, `16030784867`.
- A branch histórica `feature/ai-lyrics-sync-engine` ainda existe; está sem proteção e sem PR aberto. A exclusão não foi executada porque a conexão GitHub disponível não oferece ação de apagar branch. Não declarar exclusão.
- Próxima ação: teste acústico real no PC e aceite físico de projeção/Holyrics. Não alterar `main`, não fazer merge automático.


## 2026-12-07 — Estado após auditoria dos lotes

- HEAD Equipe: `bf25f77a3c15605b5ede2d5cff032595a017d8af`; CI #2512 / run `47754466323`: success nos dois jobs e três artefatos Equipe publicados (Windows, portable, installer).
- CI Principal correspondente: run `47753620010` / SHA `9910de3a5043d58224125aae61da57f3d134ca38`: success nos dois jobs e três artefatos Principal publicados.
- Commit `bf25f77` é documental em relação ao pai `d0691083cc323e2a8e0ad0e8350c9f685b899552`; sem alteração de código/XAML nesse commit.
- Achado aberto: botão IA no layout novo abre janela WPF separada criada em `MainWindow.AiQuickPanel.cs`, com tema azul-escuro. O teste de paridade atual só verifica presença estrutural e não assegura integração visual ao layout novo verde. Não marcar paridade visual completa antes da correção/decisão.
- Engine permanece 92/100; 6 pontos exigem três gravações pt-BR autorizadas com anotação independente; 2 pontos exigem teste físico Windows/áudio/projeção/Holyrics. Não simular resultados.
- Nenhuma alteração de código ou novo teste local foi feito nesta auditoria. Próximo passo: definir a apresentação visual correta do Assistente IA e adaptar a menor área possível nas duas variantes; em seguida executar CI das duas e prosseguir com os testes externos.
- Restrições: main intocada, sem merge automático, sem escopo Android/APK, ArteMica ou quizzes.

## 2026-12-07 — IA incorporada ao layout atual, controle remoto e métricas acústicas

- Branch desta variante: `feature/ai-sync-equipe-right`. Não alterar `main`, não fazer merge automático e não misturar projetos.
- Decisão visual confirmada pelo usuário: somente o layout novo; nenhum painel ou janela independente do layout antigo.
- Assistente IA convertido de janela auxiliar para área persistente dentro de WorkspaceTabs, com AiWorkspaceTab/AiWorkspaceHost. A preparação WhisperX e sua barra/status/cancelamento agora aparecem dentro da própria área IA; não há new Window no arquivo MainWindow.AiQuickPanel.cs.
- Equipe: navegação lateral direita preservada; botão IA Musical adicionado na barra existente e seleciona a aba IA.
- O painel usa recursos do tema atual (Accent, TextMuted, Brush_071A3B, Brush_020A18 e Brush_245B88) com fallback seguro. Geometrias-base e organização das outras abas foram preservadas.
- Controle remoto: a aba IA do celular envia aiopen; o desktop seleciona o espaço IA integrado. A página informa que o assistente abre dentro do layout atual. O teste Playwright verifica a aba e o envio do comando.
- Revisão acústica: o score CTC por palavra agora é preservado pelo runner CSV e pelo conversor JSON. O avaliador reporta distribuição global/por ocorrência e a tela de revisão exibe CTC por palavra, mediana e scores ausentes/baixos. O CTC é diagnóstico não calibrado; não é gate automático.
- Testes adicionados: assets/ícone ICO/PNG/splash/worker WhisperX; validação do publish Windows; scores CTC, valores ausentes, faixa [0,1], isolamento de occurrence_id/layer; proibição de janela IA separada; teste de abertura pelo celular.
- Pesquisa de tecnologias registrada em docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md: turbo-lyrics como primeiro candidato de shadow benchmark pt-BR; w2v-bert-2.0-music-lyrics-ctc como auxiliar experimental de VAD/onsets; Singhouse como referência de fusão CTC; modelos Echora excluídos por idioma/licença. Nenhum candidato externo foi ativado como padrão.
- CIs #2558/#2560: todos os testes de nuvem passaram, mas o publish Windows falhou por falta de ponto e vírgula no retorno de aiopen. Correção aplicada no código e proteção adicionada ao teste de paridade.
- CIs de correção: Equipe run #2562 / 47758658604; Principal run #2564 / 47758669346. No registro deste lote, a validação de nuvem está em execução; build Windows/artefatos ainda aguardam conclusão. Não declarar sucesso antes do status final.
- Pontuação oficial do motor IA permanece 92/100 (92%). Não atribuir pontos acústicos sem três gravações pt-BR autorizadas com referência independente, nem pontos físicos sem teste Windows/Holyrics.
- Próximas ações: concluir os dois CIs, corrigir falhas concretas, conferir os seis artefatos e hashes, depois executar benchmark com áudio real e aceite físico. Sem áudio autorizado e acesso ao PC/Holyrics, esses gates continuam pendentes.
## 2026-12-07 — correção de namespace WPF e CI de confirmação (feature/ai-sync-equipe-right)
- Alias explícito adicionado: `using Brush = System.Windows.Media.Brush;` no painel IA, evitando ambiguidade com `System.Drawing.Brush`. Código: `5af13660acb5edea1722e99fd734c6bfecbbec6c`.
- Proteção de paridade exige esse alias e verifica o retorno completo do comando remoto `aiopen`. Commit de teste/HEAD de código: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- CI 2567 / 47759046166: jobs de nuvem em execução na última consulta. C# static checks, paridade IA, integridade de assets e testes do avaliador passaram; Playwright mobile ainda estava em execução. Build Windows e artefatos ainda não confirmados.
- O CI anterior #2562 identificou a ambiguidade Brush depois da correção do ponto e vírgula; esta alteração é a correção correspondente. Não considerar os pacotes anteriores como aprovados.
- Progresso oficial permanece 92/100. A avaliação acústica pt-BR e o aceite físico continuam sem evidência.

## 2026-12-07 — CI #2567 concluído e artefatos Windows publicados
- Branch: `feature/ai-sync-equipe-right` (Equipe — navegação à direita).
- Run GitHub Actions: 47759046166 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47759046166
- HEAD de código validado: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- Resultado final: jobs `cloud-worker-tests` e `build` concluídos com `success`.
- Testes de nuvem concluídos: protocolo de continuidade, testes offline, Help coverage, C# static checks, paridade do layout IA, integridade de assets/worker, testes do avaliador WhisperX/CTC, Cloudflare Worker, formulário público e teste mobile remoto.
- Build concluído: geração de ícone/splash, restore, compilação .NET e motor nativo, verificação dos recursos publicados e payload do worker IA, cue timeline, ZIP portable e instalador Inno Setup. Os três uploads foram concluídos.
- Artefatos publicados (não expirados na consulta de 2026-12-07; expiração indicada pelo GitHub: 2027-03-07):
- Lyravoxen-Equipe-Windows-x64 — artifact ID 16033756037 — sha256:e868d0f87745467c735ce51bb0fc5389c4f6599daaca2dfce8457d1f6dd5f207
- Lyravoxen-Equipe-Installer-Windows-x64 — artifact ID 16033722173 — sha256:3858999ccffd709c5bda760d59d27fec79b720d21812ea59d9b9012b6125eae8
- Lyravoxen-Equipe-Windows-x64-portable — artifact ID 16033970465 — sha256:02c71cb81fbb82f81edd9fbf0cc44a79e68512b5d7b7f3f79cc90a70b733a1b7
- Escopo visual mantido: somente o workspace IA embutido no layout atual; nenhuma janela Assistente IA separada. Principal conserva navegação à esquerda; Equipe conserva navegação à direita.
- Histórico de correções que levou ao verde: (1) ponto e vírgula no retorno remoto `aiopen`; (2) alias `using Brush = System.Windows.Media.Brush;` para eliminar ambiguidade WPF/System.Drawing. Os testes de paridade impedem regressão para a janela antiga.
- **Limite da validação:** CI e artefatos aprovados não equivalem a precisão acústica validada em gravações reais nem a aceite físico no Windows/Holyrics. Progresso oficial do motor permanece **92/100**. Os 6 pontos acústicos dependem de pelo menos três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; os 2 pontos finais dependem do teste físico com áudio real, pausa/retomada/seek, troca de faixa, projeção palavra a palavra e integração/contingência Holyrics.
- Próxima etapa: obter os três conjuntos de áudio/letra/anotação, executar benchmark reprodutível e comparar WhisperX com candidatos em shadow mode (sem trocar o padrão de produção); em seguida fazer aceite físico no PC Windows/Holyrics. Não ativar turbo-lyrics ou qualquer modelo externo como padrão sem validação pt-BR, recursos e licenças.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR criado por este lote.


## 2026-12-07 — lote de telemetria por fase WhisperX (CI #2574)
- Branch: `feature/ai-sync-equipe-right`; HEAD de código do lote completo: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Alterações espelhadas nas duas variantes: `align.py` mede importação, carregamento de áudio, carregamento do modelo, alinhamento e pós-processamento; `worker_total_seconds` preserva o tempo total. `run_validation_batch.py` valida tempos finitos/não negativos e registra os tempos no resumo por execução. Campos ausentes permanecem null, nunca zero.
- Testes determinísticos ampliados para arredondamento, preservação, ausência e rejeição de valores negativos/NaN/infinito/não numéricos. Os arquivos Python compartilhados possuem os mesmos blobs nas duas branches.
- CI cloud: run 47790617774 (#2574) — job `cloud-worker-tests` concluído com `success`, incluindo C# static, paridade IA, assets/worker, teste WhisperX evaluator/CTC (com os novos testes), Cloudflare Worker, formulário e página remota mobile. Job `build` está em andamento; Build, verificação de assets/worker, cue timeline e ZIP portable passaram; upload Windows x64 e portable passaram; Inno Setup instalado; compilação do instalador está em andamento e upload do instalador ainda pendente. Artefatos já publicados: Windows x64 ID 16045684616 SHA-256 23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3; portable ID 16047181991 SHA-256 6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae. Não declarar job completo até upload do instalador e status terminal do run.
- Os commits de código/teste não alteram o layout: Principal continua com navegação à esquerda; Equipe continua com navegação à direita. Assistente IA permanece embutido no workspace novo, sem janela antiga separada.
- O progresso ponderado permanece **92/100**. Instrumentação de desempenho e CI não comprovam precisão musical. Permanecem 6 pontos condicionados a três gravações cantadas pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; e 2 pontos condicionados ao aceite físico Windows/Holyrics.
- Próxima ação: concluir os runs finais, registrar os três artefatos e hashes por variante, depois executar o lote offline com três áudios reais e as duas repetições por faixa. Manter resultados/áudios/letras fora do Git.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento — CI #2574 Equipe finalizado (2026-12-07)
- Run 47790617774: `cloud-worker-tests` e `build` completed/success. HEAD de código validado: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Todos os passos do build passaram: Restore, Build native adblock engine, Build, Verify published assets and AI worker payload, cue timeline, portable ZIP, upload Windows x64, upload portable, instalação Inno Setup, build installer e upload installer.
- Artefatos publicados, não expirados na consulta:
  - Lyravoxen-Equipe-Windows-x64 — ID 16045684616 — sha256:23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16047181991 — sha256:6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16045934141 — sha256:6457d34b4117b2d55a09ee4ea1c551ee435102d396fc0e6ce4de694f6226dc1d
- O novo lote de telemetria por fase foi incluído nesse build. A validação de nuvem confirmou os testes de diagnóstico WhisperX/CTC e os testes novos de tempos por fase.
- Limite inalterado: build aprovado não valida precisão em canto real nem aceite físico Windows/Holyrics. Motor segue 92/100 até fechar os gates acústico e físico.


## Atualização 2026-12-07 — telemetria estatística WhisperX e CIs recentes
- Os arquivos compartilhados `tools/whisperx-aligner/run_validation_batch.py`, `tests/whisperx_evaluator_tests.py` e `tools/whisperx-aligner/align.py` foram conferidos nas duas branches e possuem blobs idênticos. O runner agora agrega min/mediana/P95/máximo de cada fase globalmente e por gravação; campos null são contados como ausentes, nunca como zero. O resumo vazio não inventa gravações nem estatísticas.
- Testes determinísticos cobrem distribuição global/por caso, P95, ausências e lote vazio.
- Equipe HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`. CI #2578 / run 47837330656 terminou com cloud e build em `success`; link https://github.com/jabesguitar/Lyravoxen/actions/runs/47837330656.
- Artefatos não expirados do #2578:
  - Lyravoxen-Equipe-Windows-x64 — ID 16066828047 — sha256:c3b3d670096ddcc80b06daca724b92545d36a0b83a79acc5e461401a67c3b102
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16066768071 — sha256:9aa51c90c94d9e9f2a1a4c5b3ccdefb7ae17beb400d8de5a338f7f9e3ca8cac6
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068720418 — sha256:a1185e199d27483a22ecbaa2dbe87a7377dc3b0bccc77583e33a4aaf0667cc12
- CI #2579 / run 47838503426 foi iniciado após o teste adicional de lote vazio. Cloud-worker-tests passou em todos os passos (incluindo mobile remoto); job build está em andamento. Não declarar #2579 completo até build e três uploads terminarem.
- O CI #2577 Principal e #2578 Equipe já verificaram o código de telemetria e compilaram as duas variantes. A alteração mais recente do teste de lote vazio na Equipe está sob validação adicional no #2579.
- Progresso do motor permanece **92/100**. Métricas de tempo, testes sintéticos e CI não provam precisão acústica em canto real. Permanecem os 6 pontos dependentes de três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas, e os 2 pontos de aceite físico Windows/Holyrics.
- O setup de IA de canto já está integrado no aplicativo: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. A preparação inicial requer internet e espaço em disco; depois o modelo deve ser verificado offline. O teste acústico ainda depende dos arquivos reais autorizados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Fechamento do lote de telemetria estatística — 2026-12-07
- Os três arquivos comuns do worker/testes estão com blobs idênticos nas duas variantes: `align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`.
- O resumo estatístico global e por caso calcula mínimo, mediana, P95 e máximo; ausências ficam null e são contadas explicitamente. O teste adicional de lote vazio confirma que não são inventados casos nem valores estatísticos.
- A suíte de nuvem e o build validaram a telemetria por fase, agregação de distribuição, casos ausentes e lote vazio na Equipe #2579 e na Principal #2577; a Principal recebeu a mesma cobertura de teste no commit de espelhamento e está em novo CI #2580.
- Motor IA permanece 92/100; CI, build e dados sintéticos não substituem a validação de canto real nem o aceite físico Windows/Holyrics.
- O registro de decisões `docs/AI_ENGINE_DECISION_REGISTER.md` consolida decisões aprovadas, requisitos antigos do Windows, ideias experimentais, propostas não aprovadas e itens que não devem ser reintroduzidos sem autorização.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.

### CI Principal #2577 — run 47837322878 — sucesso
- HEAD validado: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
- Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
- Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272

### CI Equipe #2579 — run 47838503426 — sucesso
- HEAD validado: `d13bac184779d1de3301e020a303ced18536fa65`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
- Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
- Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33

### HEAD atual e CI adicional
- Branch desta documentação: `feature/ai-sync-equipe-right`; HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-equipe-right`; HEAD de código/testes: `d13bac184779d1de3301e020a303ced18536fa65`.
- CI #2579 / run 47838503426: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47838503426.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Retomada da auditoria — 2026-12-07 — A1/A2 + controle Windows

Estado consultado pelo conector GitHub na branch `feature/ai-sync-equipe-right`. Nenhuma implementação funcional foi alterada nesta etapa.

### Evidências atuais
- Branches oficiais: `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); preservar seus layouts sem cópia de XAML entre branches.
- CIs anteriores do HEAD funcional consultado: Principal #2580 / run 47839545917 / SHA 86952f5c4a9365e818032fb7919516a4946cecd0 — sucesso; Equipe #2579 / run 47838503426 / SHA d13bac184779d1de3301e020a303ced18536fa65 — sucesso. Esses CIs são anteriores a esta retomada e não validam as próximas alterações.
- `MainWindow.xaml.cs` tem uma rota que, quando `preparedLyricsPreview.SourceVideoId` difere do `videoId` atual e a disponibilidade é `Library`, seleciona a ficha com cues de outra gravação e chama `CreateEquivalentSavedPlaybackSnapshot`, tornando os cues ativos na reprodução atual. Esse atalho precisa ser bloqueado por padrão. Correspondências de outra gravação devem aparecer somente como candidatas `NeedsReview`; preservar fonte, cues e perfis validados.
- `MainWindow.Requests.cs` nas duas variantes ainda cria janela com `ScrollViewer` externo e `StackPanel` interno. `RefreshRequestsWindow()` limpa e recria todos os filhos sem preservar offset nem foco. A rolagem estrutural existe, mas a estabilidade da posição após refresh não está implementada; comportamento visual físico ainda precisa ser testado.
- O botão `Baixar offline`, associação do caminho/VideoId/formato/expiração, importação para a pasta Pedidos e preparação da próxima faixa continuam presentes. `PrepareRequestAsNext` evita casar uma cópia de outro vídeo só pelo título. Não alterar essas ações/dados durante correção de scroll.
- A reprodução offline já aplica posição explícita/salva e usa o valor de `OfflineVolumeSlider`. O failover YouTube→offline captura `GetPlaybackSeconds()` e chama `PlayLocalAudio(... preserveProjection: true)`; ainda é necessário auditar a volta offline→YouTube e a sincronização do volume entre os dois players. Não declarar essa continuidade validada sem teste em PC.
- O Assistente IA é uma aba embutida em `AiWorkspaceHost`, com pesquisa offline e online; a regra é manter esse workspace. Não restaurar janela/layout antigo.
- `WhisperDiagnostics.CreateFactory` chama `WhisperFactory.FromPath` (Whisper.NET nativo) e o diagnóstico só reporta AVX, ausência de verificação explícita AVX2/ISA e CRT. Isso é distinto do worker Python WhisperX. Próxima auditoria deve mapear pacotes nativos publicados, ISA e fallback CPU compatível sem AVX2 antes de mudar runtime.
- A preparação atual `AiPreparationCoordinator` faz descoberta/cache/perfis por VideoId e não é forced aligner. WhisperX alignment recebe referência textual; ASR cantado precisa continuar etapa separada.

### Plano A1/A2 e lotes seguintes
1. Bloquear herança automática de cues quando `SourceVideoId != videoId`; guardar candidato separado para revisão; preservar exact-ID e cues manuais.
2. Confirmar restauração por VideoId exato da timeline arquivada e uma fonte única de timeline consumida por Ao Vivo, Pedidos e Próxima Música.
3. Corrigir rolagem/foco de Pedidos sem tocar nas rotinas de download/offline/recebimento; adicionar teste de regressão e espelhar a correção nas duas variantes.
4. Auditar transições online/offline nos dois sentidos, persistência de posição/volume, pause/resume/seek e projeção Holyrics; manter o player atual sem interrupção ao preparar a próxima.
5. Diagnosticar Whisper.NET CPU/ISA e WhisperX Python em separado; avaliar fallback sem AVX2; manter turbo-lyrics/turbo-roformer em shadow mode.
6. Incluir controle Windows/controle remoto do aplicativo no escopo dos testes de regressão, sem misturar o APK/DeX.

### Métricas e limitações
- Progresso funcional oficial permanece 92/100. Nenhum ponto novo é concedido nesta atualização documental; os 6 pontos acústicos exigem validação real em três gravações pt-BR autorizadas com anotação independente/adjudicação, e os 2 restantes exigem teste físico Windows/Holyrics.
- Nenhuma build/CI foi iniciada nesta conversa até este registro. Nenhuma sincronização, scroll, failover, controle remoto ou execução física foi declarada aprovada.
- Regras preservadas: `main` não tocada; sem merge; sem Android/APK/DeX/ArteMica/quizzes; layouts Principal/Equipe separados; não liberar instalador como solução concluída até teste físico.

### Próximo passo exato
Continuar A1/A2 no código existente, primeiro removendo aplicação automática da timeline de VideoId diferente e cobrindo-a por teste automatizado; depois tratar scroll Pedidos e auditoria do failover/volume. Antes de qualquer alteração funcional, confirmar os HEADs e atualizar este registro novamente.


## Atualização de implementação A1/A2 e Pedidos — 2026-12-07

- Principal: proteção de identidade implementada em `MainWindow.xaml.cs` no commit inicial `4289336195ca875d797dfa7f162448105cceb20c`; teste de identidade em `tests/Lyravoxen.TimelineTests/Program.cs` no commit `baa6f9fa7b66e0907a5ff8235c2d66b97edd08b1`; estabilização do viewport e foco de Pedidos em `MainWindow.Requests.cs` no commit atual após portagem `90b3af0fe6e89f46f8504947c15905d71403fcac`.
- Equipe: proteção de identidade `e04f025df2301473641a103a5c24bd4db85a1df7`; teste `01db8a4c65a643e691163ab74652822391a8426a`; viewport/foco Pedidos atual `13ac09a01598b544c70623de3d1687fde6bd37ad`.
- A aplicação automática de timeline oriunda de outro `SourceVideoId` foi removida; a origem fica registrada como candidata, a timeline não é copiada para a reprodução ativa e a ficha original permanece intacta. A candidata ainda precisa de fluxo visual de revisão/aprovação apropriado; não considerar A1/A2 concluído.
- Pedidos agora mantém `ScrollViewer` de referência e captura offset/foco antes de reconstruir o conteúdo em prioridade Background. A função de encontrar/restaurar controle tenta localizar a ação de preparar a faixa pelo `RequestId`. Botão Baixar offline, pasta/arquivo, associação de VideoId, data de expiração e PrepareNext continuam presentes no código.
- Testes do código atual: Principal run #2587 / 47867010179 em execução; Equipe run #2588 / 47867022552 pendente. Não afirmar compilação/testes verdes antes do resultado terminal. Runs anteriores #2581/#2583 foram cancelados devido a pushes sequenciais; não contam como validação.
- Não houve execução de interface no PC, gravação cantada real, confirmação física de scroll, teste online/offline ida e volta com volume/posição, nem teste Holyrics nesta etapa. Não declarar nenhuma dessas aprovações.
- Progresso ponderado permanece 92/100. Nenhum ponto acrescido: falta validar automatizada/CI, 6 pts de evidência acústica real independente e 2 pts de aceite físico.
- Whisper.NET ainda chama `WhisperFactory.FromPath`; diagnóstico mostra AVX e existência da DLL mas não diagnostica ISA exigida, AVX2 nem biblioteca alternativa. WhisperX Python segue separado; não alterar ainda os binários sem mapear pacote nativo/CI.
- Próximos lotes: finalizar CI A1/scroll; adicionar apresentação visual NeedsReview sem ativação automática; consolidar cue timeline compartilhada exata por VideoId nas três abas; mapear persistência da posição e volume em cada transição Youtube↔offline; mapear e corrigir Whisper.NET CPU sem AVX2 com testes; confirmar Pesquisa IA embutida; auditar controle remoto/controle do aplicativo Windows; executar a suíte completa e builds em ambas as variantes.



## Continuidade — auditoria A1/A2, Pedidos, failover e controle Windows — 2026-12-07

### Estado exato desta rodada
- Variante: **Equipe**.
- Branch: `feature/ai-sync-equipe-right`.
- HEAD consultado no GitHub: `28d63a83937b98aadc30fb7541e604f1947147a0`.
- CI associado ao HEAD: #2607 / 47869768944. Última consulta nesta gravação: `in_progress`; não declarar workflow completo nem build Windows verde até resultado terminal.
- Progresso ponderado oficial permanece **92/100**. Nenhum ponto adicional foi atribuído: CI e commits não substituem os critérios de aceitação acústica (6 pts) ou a validação física Windows/Holyrics (2 pts).

### Implementações desta rodada
1. **Identidade A1 — proteção de gravações diferentes.** A busca por metadados continua capaz de localizar uma possível ficha salva, mas deixa de converter automaticamente essa ficha em `LyricsAvailability.Library` quando o `SourceVideoId` é diferente do `VideoId` que está sendo tocado. Não copia cues/timeline de outra gravação para a reprodução. A ficha de origem permanece preservada; a correspondência por ID exato continua elegível para recuperação. A candidata está identificada no log e exige fluxo explícito de revisão; a apresentação/aprovação visual ainda precisa ser concluída.
2. **Pedidos — viewport e foco.** A janela mantém referência ao `ScrollViewer`, captura offset e ação em foco, reconstrói após o refresh, espera o layout (`DispatcherPriority.Loaded`) e restaura posição/foco. Eventos de atualização ocorridos durante o refresh são coalescidos e processados em seguida. Os handlers de baixar offline, importar arquivo, preparar próxima faixa, remover pedido, links, bloqueio e configurações foram preservados.
3. **Offline/online — posição e volume.** O caminho de posição já existente permanece nas duas direções. A Principal recebeu a integração de volume que já existia parcialmente na Equipe: leitura de volume enviado pelo player YouTube, compartilhamento com slider/player local, inicialização do player que retoma online com o volume atual e restauração de volume na confirmação de retorno. Isso é uma implementação no código; não é evidência de teste físico com queda/restauração real de rede.
4. **Controle Windows/Liravox remoto.** O controle remoto já aceita `seek`, volume e mute durante reprodução offline; o seek atualiza `LocalAudioPlayer.Position` e persiste a posição, e volume/mute atualizam slider e estado compartilhado. O caminho remoto YouTube permanece existente.
5. **Workspace IA.** Mantido dentro do layout atual em `AiWorkspaceHost`; pesquisa offline e pesquisa externa continuam separadas. Nenhuma janela ou layout antigo foi reintroduzido.
6. **Whisper.** O projeto já referencia `Whisper.net.Runtime.NoAvx` 1.9.1 junto de `Whisper.net` 1.9.1. Diagnóstico de ISA/runtime e verificação de DLL nativa publicada ainda pendentes. Whisper.NET nativo e WhisperX Python continuam motores distintos; ASR musical e forced alignment ainda devem ser tratados como etapas separadas.

### Verificações CI já observadas
- Em execuções anteriores, ambos os workflows passaram por continuidade, teste offline, Help, C# lint, paridade IA, integridade de assets, diagnóstico WhisperX e Worker; execuções foram canceladas antes dos passos Playwright devido a pushes subsequentes.
- Equipe #2606 falhou por expectativa estática de volume no arquivo errado; a asserção foi corrigida e o HEAD atual está em #2607.
- Principal #2604 passou por continuidade, offline, Help, C# lint, IA parity, asset integrity, WhisperX diagnostics e Worker; estava em instalação Playwright na última consulta.
- Equipe #2607 estava na fase de teste offline ao ser consultada. Aguardar os resultados finais antes de qualquer declaração.
- O build Windows só inicia depois de toda a suíte Linux verde. CI Windows não substitui execução no PC real.

### Pendências obrigatórias / próximo lote
1. Finalizar os CIs atuais #2604 e #2607; corrigir qualquer falha somente depois de ler o log e evitar pushes sequenciais que cancelem workflow.
2. Concluir a visualização/revisão da candidata de sincronização de gravação diferente, mantendo bloqueio de aplicação automática.
3. Confirmar restauração por `VideoId` exato e a timeline compartilhada única no Ao Vivo, Pedidos e Próxima Música.
4. Auditar e executar em PC os cenários offline: download de Pedidos, queda de internet, mesmo segundo e volume, retomada de YouTube, seek, pause/resume, troca de faixa e não interrupção da música atual durante preparação.
5. Testar scroll/foco da janela Pedidos durante chegada/remoção de pedidos, com várias linhas e atualização contínua, sem alterar a função Baixar offline.
6. Testar controle Liravox remoto enquanto toca YouTube e arquivo offline; validar volume, mute, seek e persistência.
7. Fechar diagnóstico Whisper.NET: CPU com AVX sem AVX2; confirmar DLLs nativas empacotadas e seleção Runtime.NoAvx em publish Windows; manter WhisperX Python separado.
8. Auditar ASR cantado, forced alignment, perfis NeedsReview/Validated, turbo-lyrics e turbo-roformer em shadow mode; não validar perfis automaticamente.
9. Executar mesma faixa no Ao Vivo/Pedidos/Próxima Música e verificar projeção Holyrics.
10. Não liberar instalador como solução concluída até validação física no PC.

### Limites de declaração
- Sem evidência de execução física, não afirmar que scroll, failover real, volume ou Holyrics foram aprovados.
- Sem run terminal, não afirmar CI completo.
- Sem três gravações cantadas com anotação independente, manter os 6 pontos acústicos em aberto.
- Sem teste físico Windows/Holyrics, manter os 2 pontos finais em aberto.
- Não tocar `main`, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes.

### Comando exato de retomada
Continuar Lyravoxen Windows a partir do HEAD atual desta branch — **não recomeçar**. Primeiro consultar os resultados dos CIs #2604 (Principal) e #2607 (Equipe) e o conteúdo de AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e os documentos AI. Corrigir apenas falhas comprovadas, sem pushes em sequência que cancelem os workflows. Prosseguir com o fluxo visual NeedsReview para correspondências entre VideoIds diferentes, timeline única exata por VideoId nas três áreas, auditoria Whisper.NET Runtime.NoAvx vs WhisperX Python, ASR separado de forced alignment, shadow mode turbo-lyrics/turbo-roformer, Pedidos scroll/offline, failover posição+volume e controle remoto Liravox. Espelhar correções nas branches Principal e Equipe mantendo layouts separados. Atualizar documentação antes/depois. Não tocar main, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes. Manter 92/100 até critérios ponderados validados e não liberar instalador antes do teste físico PC/Holyrics.


## Retomada A1 — correção após CI #2618 (2026-12-07)
- Principal: HEAD de código \`40b4dcaa95b428f1e9d298257fe825d7735f0837\` (docs avançaram separadamente); CI #2617 compilou, mas falhou no teste de timeline por fixture sem \`CueCount=2\`.
- Equipe: HEAD \`06783487a8acb96790d74614ab2b96ce0c8336de\`; CI #2618 compilou, mas falhou no mesmo fixture sem \`CueCount=2\`.
- Próximo lote: corrigir os dois fixtures; mostrar \`SyncReviewMessage\` no status do Ao Vivo; impedir confirmação remota para identidade exata; atualizar Ajuda e testar NeedsReview/autoSync no controle remoto.
- Não liberar instalador antes de CI completo e teste físico Windows. Não tocar \`main\`, não fazer merge, não misturar layouts.
- Progresso oficial: **92/100**.


## Retomada — prioridade regressão Pedidos / preservar baseline pré-IA (2026-12-07)
- Diretriz reafirmada pelo usuário: funcionalidades que já estavam aprovadas antes da IA devem continuar como antes. IA é adição; não reescrever/reduzir o produto existente. O único problema funcional que se pretende resolver estruturalmente é sincronização de letras em versões sem cues.
- Lote atual: corrigir fixture duplicado \`CueCount\` (CI Equipe #2624 CS1912), validar harness remoto, diagnosticar rolagem/foco da janela Pedidos e reduzir moderadamente a janela (não a fonte), mantendo ações e conteúdo.
- A janela Pedidos atual é criada em \`MainWindow.Requests.cs\` (920x760, min 720x560), com ScrollViewer vertical; refresh reconstrói toda a árvore e tenta restaurar offset/foco. Investigar se o rebuild/atualizações assíncronas causam perda de interação.
- HEADs no início do lote: Principal \`86b8b2d327c2a0ee4add8bc8613749280f155ed3\`; Equipe \`cdd0559b7f449b61b9f3e5b4758fb2186017101b\`. Não tocar \`main\`, não fazer merge, layouts separados.
- Próximo: corrigir o erro de compilação confirmado; testar scroll/foco com atualizações; atualizar Ajuda; executar CI completo nas duas variantes. Sem liberação antes de teste físico Windows/Holyrics.
- Progresso oficial permanece 92/100.


## Retomada após CI #2629/#2630 — próximo lote Pedidos (2026-12-07)
- Principal #2629 / run \`47878433491\`: completed/success, HEAD \`581966e8688f1c30808b7a48a6586d570bd16786\`. Artefatos Windows, portable e installer publicados com hashes registrados no histórico.
- Equipe #2630 / run \`47878459015\`: completed/success, HEAD \`ff74ad9bd45267dea7b9cec069e1cddf4169e449\`. Artefatos Windows, portable e installer publicados com hashes registrados no histórico.
- Os dois CIs passaram em cloud-worker-tests e build, inclusive Test cue timeline e mobile remote. Isso não substitui teste físico.
- Próximo lote já pré-registrado: reduzir discretamente a janela Pedidos de 920x760 para 860x680 (mínimo 680x500), manter todas as fontes/conteúdo/ações, reforçar rolagem com PreviewMouseWheel e foco; atualizar Ajuda e lint. Aplicar nas duas branches, sem alterar layout global.
- Depois do lote: CIs completos nas duas variantes; testar rolagem real com muitos pedidos, atualização assíncrona, foco, download offline e troca de faixa sem interromper música atual.
- Progresso oficial: 92/100; não pontuar sem evidência funcional ponderada. Não liberar até PC/Holyrics.


## Retomada oficial — A1 validado / A2 e B1 próximos (2026-12-07)

### Repositório e branches
- Repo: https://github.com/jabesguitar/Lyravoxen
- Principal: `feature/ai-sync-original-left` — HEAD funcional `581966e8688f1c30808b7a48a6586d570bd16786`.
- Equipe: `feature/ai-sync-equipe-right` — HEAD funcional `ff74ad9bd45267dea7b9cec069e1cddf4169e449`.
- Não tocar `main`; não fazer merge; manter layouts separados.

### Últimos CIs terminais
| Variante | CI | Run | Resultado |
|---|---:|---|---|
| Principal | #2629 | 47878433491 | SUCCESS |
| Equipe | #2630 | 47878459015 | SUCCESS |

Build Windows, asset verification, Test cue timeline, portable e installer concluídos. Artefatos e hashes registrados no histórico. Isso não substitui teste físico.

### A1 concluído em software
- Autoaplicação só com VideoId de origem idêntico ao destino.
- Catálogo sem SourceVideoId exato e ficha de outra gravação ficam NeedsReview.
- AiPreparationCoordinator marca cache/final como NeedsReview quando a identidade não é exata e define SourceVideoId em previews locais exatos.
- Confirmação manual salva ficha independente e preserva origem/perfis Validated.
- Testes de timeline e remote mobile passaram nas duas variantes.

### Próximas etapas
1. A2: provar que Ao Vivo, Pedidos e Próxima Música resolvem a mesma timeline exata por VideoId.
2. B1: verificar DLL Whisper.NET publicada/carregada, RuntimeOptions.LoadedLibrary e AVX/AVX2/FMA/F16C; avaliar compatibilidade Win10.
3. B2: separar Whisper.NET native ASR de WhisperX Python forced alignment; manter turbo-lyrics/turbo-roformer em shadow mode.
4. C1/C2: Pedidos/offline, scroll/foco, janela 860x680 (mín. 680x500), download/validade e failover posição/volume.
5. D1/D2: workspace IA novo, pesquisa externa/offline independentes.
6. E1: compilar/testar ambos e executar aceite físico Windows/Holyrics.

### Achado B1 pendente
- Whisper.NET 1.9.1 documenta Windows 11/Server 2022; risco para Windows 10.
- Whisper.NET 1.8.1 documenta Visual C++ 2019 e expõe `RuntimeOptions.LoadedLibrary`; avaliar 1.8.1 com runtimes CPU e NoAvx. Ainda não aplicado.
- Sem aceite físico; não liberar instalador como conclusão.

### Progresso
- **92/100**. Não aumentar sem evidência ponderada. Restam 6 pontos acústicos e 2 pontos físicos.


## Pré-registro B1 — auditoria de runtime Whisper.NET (2026-12-07 14:36 -03:00)

- Pedido do usuário: avançar em lotes sem recomeçar; preservar integralmente as funcionalidades anteriores à IA e manter a IA como camada adicional. A aba Pedidos não pode perder rolagem, atualização, foco, download offline ou preparação de música.
- Estado de entrada: A1 já validado automaticamente em Principal #2629 / run 47878433491 / HEAD 581966e8688f1c30808b7a48a6586d570bd16786 e Equipe #2630 / run 47878459015 / HEAD ff74ad9bd45267dea7b9cec069e1cddf4169e449. Os dois jobs de cada run terminaram SUCCESS e os artefatos Windows foram publicados. Testes físicos continuam pendentes.
- Pedido/decisão aprovada: prosseguir com B1 para verificar compatibilidade Windows 10/11 do Whisper.NET, runtime nativo efetivamente publicado/carregado, RuntimeOptions.LoadedLibrary, capacidades AVX/AVX2/FMA/F16C e smoke test do runtime CPU/NoAvx. Avaliar Whisper.NET 1.8.1 contra 1.9.1; não alterar versão/dependências sem evidência e sem CI das duas variantes.
- Escopo planejado: inspeção dos serviços de ASR, projeto Desktop, referências NuGet, publish e testes; eventual alteração mínima de diagnóstico/seleção de runtime somente após confirmação do contrato real da versão do pacote. Whisper.NET nativo permanece ASR; WhisperX Python permanece forced alignment separado. turbo-lyrics/turbo-roformer seguem shadow mode.
- Arquivos candidatos, ainda não autorizados a mudar sem confirmação técnica: src/Lyravoxen.Desktop/*.cs relacionado ao Whisper, src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj, testes diretamente relacionados e documentação B1. Preservar os dois XAMLs e todo layout aprovado.
- Não tocar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Espelhar qualquer mudança funcional aplicável nas duas branches, mantendo geometrias Principal esquerda e Equipe direita.
- Progresso ponderado permanece 92/100. Pesquisa, logging ou smoke test isolado não recebem pontos acústicos sem as três gravações pt-BR autorizadas e anotação humana independente.
- Próxima ação: mapear os arquivos reais e a API da versão usada, confirmar requisitos de SO/runtime e verificar DLLs no publish; depois decidir se existe correção mínima justificável. Não declarar teste físico Windows/Holyrics concluído.


## Pré-registro A2 — auditoria da timeline única entre Ao Vivo, Pedidos e Próxima Música (2026-12-07)

- Objetivo: provar por rastreamento de código e testes que as três entradas de reprodução convergem para a mesma timeline em memória, vinculada ao VideoId exato; nenhuma área pode aplicar cues de outra gravação sem NeedsReview/validação.
- Escopo: auditar LoadVideoAsync, preparação de Pedidos, preparação de Próxima Música, AiPreparationCoordinator, armazenamento permanente e projeção/timer; adicionar testes de regressão apenas se faltar cobertura demonstrável.
- Preservar player, layouts, XAMLs, comandos remotos, biblioteca offline, Holyrics e todos os comportamentos existentes. Não duplicar nem reconstruir o motor de timeline.
- Critério: demonstrar que o VideoId exato usa os cues da ficha exata; origem diferente fica candidata NeedsReview; confirmação manual salva ficha independente; após carregar a faixa, Ao Vivo/Próxima/Pedidos consomem a mesma lista ativa de cues, sem timeline paralela ou reset indevido.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado continua 92/100 até validação acústica e física.


## B1 — instrumentação do runtime Whisper em validação (2026-12-07)

- Implementado nas duas variantes: o diagnóstico existente agora informa RuntimeOptions.LoadedLibrary, versão gerenciada Whisper.net, Windows/arquitetura e AVX/AVX2/FMA/F16C; lista DLLs whisper.dll presentes no pacote. A tela Diagnóstico existente exibe os dados e a inicialização real de LiveAudioTranscriptionService registra o relatório em AppLog.
- O verificador asset_integrity agora exige os campos de diagnóstico e, durante publish, confirma que ao menos uma whisper.dll nativa foi empacotada. Isso verifica presença, não comprova sozinho o caminho da DLL carregada nem o funcionamento em hardware real.
- Commits Principal: de30132590a07ddfcde08d09a9cac64251bd688d (WhisperDiagnostics), 4efe599ab3b0d2b3e2d8c2064880c5c73248b96e (LiveAudioTranscriptionService), 774c3071bca196ef1725039d857a33ea1fa25a47 (MainWindow.Diagnostics), ed1c5bffc3f579a2f2b0df87d402cb27a0419c90 (asset_integrity).
- Commits Equipe: 571d7ddffa271415b500c781bff8ee2962a20ba9 (WhisperDiagnostics), a441a67a48c68be8e1d2c355969382dede477b31 (LiveAudioTranscriptionService), e18a13a943522d91d97dcd58d81788687671fbb6 (MainWindow.Diagnostics), 47d5d9fada1760a46dd1b64d056fc8f341c2418c (asset_integrity).
- CI Principal run 47881326865: cloud-worker-tests SUCCESS; build Windows ainda em andamento no passo Build native adblock engine. CI Equipe run 47881367327: todos os passos de cloud-worker-tests observados concluídos, mas estado terminal ainda não confirmado; build ainda não iniciado.
- Não foi alterada ainda a versão NuGet. Evidência externa: 1.9.1 declara Windows 11/Server 2022 como requisito tanto para CPU como NoAvx; 1.8.1 documenta Windows x86/x64 e Visual C++ 2019 sem aquele requisito mínimo explícito. Avaliar downgrade 1.8.1 + runtime CPU e NoAvx como candidato; ainda não aplicado nem validado.
- Progresso funcional permanece 92/100. Sem teste de áudio cantado real ou validação física, não creditar pontos acústicos/físicos.


## Pré-registro D1 — Ajuda e navegação geral do Assistente IA (2026-12-07)

- Pedido do usuário: o Assistente IA deve servir tanto para pesquisa/navegação geral quanto para pesquisa musical e preparação de letras/sincronização; atualizar a Ajuda e manter o controle remoto coerente.
- Auditoria do HEAD: MainWindow.AiQuickPanel.cs já tem biblioteca offline, seletor Offline/Híbrido/Online e WebView2 embutido, mas a busca online sempre acrescenta “música letra” ao termo e não há barra de endereço nem comandos voltar/avançar/atualizar. MainWindow.Help.cs não mapeia AiWorkspaceTab; a Ajuda dessa aba cai incorretamente em LiveHelp.
- Escopo mínimo planejado: oferecer dois escopos de busca (musical, preservando o comportamento atual por padrão; geral, sem sufixo musical), barra de endereço HTTP/HTTPS e controles de navegação dentro do WebView2 já existente; mapear AiWorkspaceTab para página AiHelp que documenta somente funções reais. Preservar o layout das outras abas e não substituir WebView2 nem criar dependência paga.
- Controle remoto: a aba IA atual envia aiopen e abre o assistente no desktop; não afirmar que o navegador completo é controlável pelo telefone. Documentar essa limitação e não alterar comandos remotos nesta etapa.
- Testes planejados: Help coverage, C# static, Playwright remoto sem regressões, build Windows e verificação de navegação/URL em testes apropriados. A validação física do WebView2 permanece necessária.
- Proposta técnica, ainda sujeita a revisão após inspeção: pesquisa musical como padrão para não quebrar o comportamento existente; modo geral explícito para pesquisas sem sufixo; navegação direta por URL válida. Nenhuma outra alteração visual será feita.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado permanece 92/100 até critérios funcionais/acústicos e físicos.


## Pré-registro A3 — importação em lote e corrida de atualização da janela Pedidos (2026-12-07)

- Pedido do usuário: corrigir travamento/rolagem da aba Pedidos; auditar atualização automática, chegada simultânea, preservação de foco, preparação IA, botões e download offline; manter fontes e registros recebidos.
- Achado confirmado no código: CloudTickAsync percorre cada mensagem e chama ImportMessageText; cada chamada faz Save, UpdateRequestsButton, RefreshRequestsWindow e PrecheckRequestLyrics. Em um lote com várias mensagens isso repete reconstrução e pré-verificação sobre a fila inteira, podendo gerar trabalho O(n²).
- Achado de corrida: callback DispatcherPriority.Loaded captura o ScrollViewer antigo e pode executar após fechamento/reabertura da janela, tentando localizar foco em _requestsPanel nulo ou pertencente a outra janela.
- Correção mínima planejada: permitir importação diferida sem efeitos de UI; no CloudTickAsync acumular os novos pedidos e, ao fim do lote, salvar/atualizar/refresh/precheck uma única vez; preservar importação de clipboard e POST individual com comportamento atual. No callback, confirmar identidade da janela/painel/scroll antes de restaurar offset/foco e limpar flags ao fechar.
- Testes planejados: C# static checks para batching, uma única chamada de precheck/refresh por lote e guard de janela; build Windows e testes do Worker/formulário/controle remoto. Teste físico de várias chegadas simultâneas e rolagem permanece pendente.
- Não reduzir fontes, não remover informações/ações, não alterar APIs do Worker, JSON, PIN, IP blocking, download offline ou fluxo de preparação de letra. Preservar janela 860×680 e geometrias dos dois layouts.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado permanece 92/100 até validação física/acústica.


## Pré-registro B1b — compatibilidade Windows 10/CPU antigo do Whisper.NET (2026-12-07)

- Evidência: a documentação NuGet do Whisper.NET 1.9.1 exige Windows 11/Windows Server 2022 e Visual C++ Redistributable 2022 tanto para runtime CPU quanto NoAvx. Isso conflita com o requisito do Lyravoxen Windows 10/11.
- A documentação NuGet 1.8.1 lista Windows x86/x64/ARM64 e Visual C++ Redistributable 2019, sem declarar o piso Windows 11. O runtime CPU exige AVX/AVX2/FMA/F16C; o runtime NoAvx é a alternativa para CPUs sem AVX. O loader 1.8.1 seleciona CPU antes de NoAvx por padrão.
- Alteração planejada, somente após a CI de diagnóstico atual: alinhar Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx em 1.8.1 nas duas variantes. Não forçar backend; deixar o loader selecionar CPU otimizado ou NoAvx conforme suporte e DLL disponível.
- Teste de aceitação automática: restore/build/publish nas duas variantes, assert de referências e presença de DLL nativa no publish. Limite: CI Windows atual não substitui teste em Windows 10 real nem prova CPU sem AVX; o relatório do diagnóstico no computador deve confirmar RuntimeOptions.LoadedLibrary e módulos DLL carregados.
- Reversão: se API/restore/build/publish falhar, reverter somente os três PackageReferences ao conjunto anterior 1.9.1 e registrar o erro real; não mexer no motor ASR/WhisperX nem no layout.
- Não alterar main, não fazer merge, não misturar Android/DeX/ArteMica/quizzes. Progresso ponderado continua 92/100.


## B1 — correções de compilação do diagnóstico F16C (2026-12-07)

- Primeira CI de diagnóstico Principal #2642 / run 47881326865: cloud-worker-tests SUCCESS; build falhou com CS0103 porque .NET 8 não possui classe F16c. Correção: consultar F16C por CPUID.
- Segunda CI Principal #2643 / run 47882120456: cloud-worker-tests SUCCESS; build falhou com CS1061 porque X86Base.CpuId retorna tupla (Eax, Ebx, Ecx, Edx), não Vector128. Correção aplicada para usar X86Base.CpuId(1, 0).Ecx e testar bit 29.
- Correção CPUID Principal: WhisperDiagnostics commit 1abad2138899c00b2aae38a3dc9d099ddc05c15c; asset_integrity commit abdb8073dda7b4de309942e85d5c42e67fe6b1e3. Nova CI Principal run 47882947954 (run #2646) pendente no momento deste registro.
- Correção CPUID Equipe: WhisperDiagnostics commit 6415eb6225df5f51c120262a8edcc433355bdb91; asset_integrity commit 9450f5da59f906a621bae8331ed9c334b0f4620a. Nova CI Equipe run 47882972082 (run #2648) em execução; o run anterior 47882143675 foi cancelado por substituição do commit e não é uma falha de teste.
- O código também enumera Process.Modules para reportar caminhos de módulos whisper/ggml realmente carregados, além de DLLs candidatas no diretório runtimes. Ainda aguarda compilação e execução real no PC.
- Progresso ponderado não mudou: 92/100. Não creditar resultado acústico nem teste físico.


## A2 — achado de integração IA nas entradas de reprodução (2026-12-07)

- Comparação com a branch pré-IA feature/lyrics-structure-fast-sync: QueueLyricsCheck usava LyricsPreviewService.CheckAsync; na branch atual usa PrepareAiLyricsAsync com prioridade Request. Isso confirma que a IA foi integrada ao pré-check de Pedidos, mas pode aumentar o custo da preparação quando muitos pedidos chegam juntos.
- Achado adicional: em LoadVideoAsync, a faixa direta Ao Vivo (quando não vem de Próxima já preparada) ainda usa LyricsPreviewService.CheckAsync, enquanto Próxima/Pedidos usam o resolvedor PrepareAiLyricsAsync. As três entradas acabam usando a mesma timeline _cues após carregar, mas o caminho de descoberta/preparação IA não é uniforme.
- Próxima correção mínima planejada: direcionar o caminho direto de Ao Vivo ao resolvedor PrepareAiLyricsAsync com prioridade CurrentPlayback, mantendo o ramo preparado e a mesma lista ativa de cues. Não alterar identidade exata, NeedsReview/Validated, nem autoaplicar gravação diferente.
- Observação: a comparação demonstra diferença de código entre pré-IA e atual; não prova por si só que o uso da IA é a causa única do travamento de Pedidos. O batching A3 e limite de concorrência devem evitar rajadas excessivas sem desativar a camada IA.


## A3 — comparação com a referência pré-IA (2026-12-07)

- Comparação direta de MainWindow.Requests.cs entre feature/lyrics-structure-fast-sync e feature/ai-sync-original-left: o loop CloudTickAsync → ImportMessageText → Save/Update/Refresh/Precheck já era igual na branch pré-IA. Portanto, a repetição O(n²) é uma fragilidade preexistente, não uma regressão comprovadamente introduzida pela IA. A correção continua autorizada pelo pedido atual para suportar chegada simultânea sem travamento.
- Comparação de MainWindow.NextLyrics.cs: a branch pré-IA fazia QueueLyricsCheck com LyricsPreviewService.CheckAsync; a atual usa PrepareAiLyricsAsync com prioridade Request. Esse é o incremento de processamento diretamente associado à integração IA e deve permanecer, com concorrência/atualização controladas.
- A branch pré-IA é apenas referência comportamental; não copiar XAML nem restaurar seu layout. Manter integralmente os layouts novos das branches Principal/Equipe.


## B1 — diagnóstico CPUID compilado e Equipe publicada; B1b em andamento (2026-12-07)

- Equipe run #2648 / 47882972082 concluído SUCCESS: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos reais publicados e não expirados: Lyravoxen-Equipe-Installer-Windows-x64 ID 16088641888 (61.977.259 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16088379761 (86.896.205 bytes); Lyravoxen-Equipe-Windows-x64 ID 16088369725 (86.904.484 bytes).
- Essa CI compilou o diagnóstico CPUID com X86Base.CpuId(1, 0).Ecx e publicou a DLL Whisper; não prova execução em Windows 10 físico nem seleção correta em CPU sem AVX.
- B1b aplicado nas duas branches: Whisper.net, Whisper.net.Runtime e Whisper.net.Runtime.NoAvx alinhados em 1.8.1, para disponibilizar runtime CPU otimizado e fallback NoAvx sem o requisito Windows 11 declarado na versão 1.9.1. Teste asset_integrity verifica as três referências e o publish continua exigindo whisper.dll.
- Commits B1b Principal: csproj 4f3b994257ab0165aa24a4624d0134f1cd5b472c; teste 10979bfd476c472a08de6c66d57d7459b48d6220. CI Principal run 47884470505 (#2650) pendente.
- Commits B1b Equipe: csproj 2b981d4d8bb1dbb0f7d8ab8f78827599adf5de4f; teste 1c0ede2db2da5e9680b863d55bca4a8fdf2dbb1c. CI Equipe run 47884491798 (#2652) queued.
- Run Principal #2646 / 47882947954 (diagnóstico com 1.9.1) foi substituído pela execução de B1b antes de iniciar; não contar como aprovado nem como falha.
- Progresso ponderado permanece 92/100. Os artefatos Equipe #2648 são intermediários e não devem ser distribuídos como pacote final até B1b e demais lotes concluírem.


## B1b — Whisper.NET 1.8.1 validado por CI nas duas variantes (2026-12-07)

- Principal run #2650 / 47884470505: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos publicados, não expirados: Lyravoxen-Principal-Installer-Windows-x64 ID 16089327544 (62.496.935 bytes); Lyravoxen-Principal-Windows-x64-portable ID 16088869235 (87.939.129 bytes); Lyravoxen-Principal-Windows-x64 ID 16088812631 (87.937.824 bytes).
- Equipe run #2652 / 47884491798: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos publicados, não expirados: Lyravoxen-Equipe-Installer-Windows-x64 ID 16088527679 (62.517.605 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16090415393 (87.963.500 bytes); Lyravoxen-Equipe-Windows-x64 ID 16089203049 (87.963.909 bytes).
- As duas variantes compilaram com Whisper.net 1.8.1 + Runtime CPU 1.8.1 + Runtime.NoAvx 1.8.1. O publish passou pela verificação asset_integrity que exige DLL whisper.dll e referências alinhadas.
- Esses artefatos são builds de validação intermediária; não são ainda o conjunto final porque os lotes A2/A3/D1 permanecem pendentes. Não orientar o usuário a testar esta revisão antes da próxima CI consolidada.
- Limite da evidência: CI comprova restore/build/publish e presença da DLL; não comprova execução física do Whisper em Windows 10 nem seleção real de backend em CPU sem AVX/AVX2. Isso exige relatório de diagnóstico no computador.
- Progresso ponderado permanece 92/100; sem creditar validação acústica ou física.


## A2/A3 — implementação aplicada; CIs de regressão em execução (2026-12-07)

- A2: LoadVideoAsync agora direciona a reprodução direta Ao Vivo para PrepareAiLyricsAsync com prioridade CurrentPlayback; as entradas Próxima/Pedidos continuam usando o mesmo coordenador e convergem para a timeline ativa _cues. O AiPreparationCoordinator mantém _lookup padrão em LyricsPreviewService.CheckAsync e _onlineLookup em CheckOnlineAsync; portanto a busca local/online legada continua como camada de descoberta, com IA adicional e cache/single-flight. O teste estático antigo foi atualizado para validar ambos os contratos.
- A3: CloudTickAsync importa mensagens com deferUiRefresh=true; depois do lote, salva uma vez, atualiza o contador uma vez e agenda uma atualização/precheck coalescida. ImportMessageText mantém o comportamento imediato para outras origens. HandleSongRequestAsync também usa a agenda coalescida.
- A3: adicionada proteção para callback Loaded verificar identidade de Window/ScrollViewer/Panel antes de restaurar rolagem/foco; ao fechar, flags de refresh pendente/queued são limpas. Metadados de pedidos limitados a duas consultas simultâneas com SemaphoreSlim, sem bloquear o Dispatcher.
- Testes estáticos adicionados para caminho IA CurrentPlayback, preservação de CheckAsync/CheckOnlineAsync no coordenador, batching cloud, coalescing, callback obsoleto e limite de concorrência.
- Principal commits A2/A3: MainWindow.xaml.cs, MainWindow.Requests.cs e MainWindow.NextLyrics.cs foram atualizados em commits sequenciais imediatamente antes do teste estático; os SHAs individuais completos não foram expostos na resposta da ferramenta e não serão inventados. Último commit de código/teste confirmado: csharp_lint `dbdcc17d29520bd83b6f74f8ddf1d5a23fb05911`. CI Principal #2661 / run 47886581434 em execução.
- Equipe commits A2/A3: MainWindow.xaml.cs, MainWindow.Requests.cs e MainWindow.NextLyrics.cs foram atualizados em commits sequenciais equivalentes; os SHAs individuais completos não foram expostos na resposta da ferramenta e não serão inventados. Último commit de código/teste confirmado: csharp_lint `9deb5c2fcd9d4a9dc79f58495b469fc1fed6f1aa`. CI Equipe aguardando disparo/confirmação.
- O primeiro CI da Principal falhou somente porque o teste estático antigo exigia LyricsPreviewService.CheckAsync diretamente no MainWindow.xaml.cs. A inspeção confirmou que o coordenador IA chama CheckAsync/CheckOnlineAsync internamente. Teste corrigido para validar a camada correta; nenhuma funcionalidade foi removida.
- Progresso ponderado permanece 92/100 até CI verde, áudio real e aceite físico.


## A2/A3 — Equipe CI final aprovada; Principal em finalização (2026-12-07)

- Equipe run #2662 / 47886595274: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Equipe-Windows-x64 ID 16090672414 (87.964.354 bytes); Lyravoxen-Equipe-Installer-Windows-x64 ID 16089699339 (62.516.572 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16089228727 (87.964.782 bytes).
- Principal run #2661 / 47886581434: cloud-worker-tests SUCCESS; build ainda em execução no passo Upload portable package no momento do registro.
- A2/A3 continuam sem teste físico de rolagem com rajada de pedidos, execução acústica e confirmação no Holyrics. Não creditar progresso ponderado ainda.


## A2/A3 — validação CI concluída nas duas variantes (2026-12-07)

- Principal run #2661 / 47886581434: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Principal-Windows-x64-portable ID 16090398301 (87.939.302 bytes); Lyravoxen-Principal-Installer-Windows-x64 ID 16089298824 (62.498.493 bytes); Lyravoxen-Principal-Windows-x64 ID 16088739898 (87.938.070 bytes).
- Equipe run #2662 / 47886595274: cloud-worker-tests SUCCESS e build SUCCESS. Artefatos não expirados: Lyravoxen-Equipe-Windows-x64 ID 16090672414 (87.964.354 bytes); Lyravoxen-Equipe-Installer-Windows-x64 ID 16089699339 (62.516.572 bytes); Lyravoxen-Equipe-Windows-x64-portable ID 16089228727 (87.964.782 bytes).
- Ambos os runs passaram pelos testes cloud, C# static, timeline, Help coverage, asset integrity, WhisperX evaluator, testes do formulário público/controle remoto e build Windows. Os detalhes individuais estão nos logs dos runs #2661 e #2662.
- A2/A3 ficam aprovados por CI. Ainda pendem: teste físico de rajada de Pedidos/rolagem/foco, validação física de áudio/Whisper em Windows 10 e teste real de projeção no Holyrics. Não declarar esses itens aprovados.
- Progresso funcional ponderado permanece 92/100 porque o critério de incremento requer validação acústica e física, não apenas build.


## D1 — navegação geral e Ajuda do Assistente IA implementadas; CI pendente (2026-12-07)

- MainWindow.AiQuickPanel.cs: seletor de escopo da pesquisa online com padrão Música e letras (preserva o sufixo musical anterior) e opção Pesquisa geral (sem sufixo). O modo de preparação IA Offline/Híbrido/Online permanece separado e inalterado.
- WebView2 recebeu barra de endereço HTTP/HTTPS, busca Google quando o texto não é URL, e comandos Voltar/Avançar/Atualizar/Ir. Não foi adicionada API paga nem dependência externa nova; a pesquisa geral é navegação web integrada, não um chatbot conversacional.
- MainWindow.Help.cs: AiWorkspaceTab agora abre AiHelp própria, com biblioteca offline, busca musical/geral, endereço, navegação, preparação Whisper/WhisperX, NeedsReview/Validated e limitações do controle remoto.
- RemoteControlServer.cs: Ajuda móvel explica que Abrir IA no computador abre o assistente no Windows; a navegação geral e a barra de endereço são operadas no PC, não pelo celular. Nenhum comando remoto foi alterado.
- tests/help_coverage.py ampliado para exigir mapeamento AiWorkspaceTab, documentação dos controles do navegador e explicação na Ajuda remota.
- Commits D1 Principal: AiQuickPanel `25f633f6443967a023caa302234849f363146015`; Help `df960dd667677305baf6c07b0540bf98a908c2c5`; RemoteControlServer `4a21852c34c061514071c56ed4ae443aca52bc97`; help_coverage `889d41c136195c82664fab626993ee1a07ef153c`. CI #2669 / run 47888972363 em execução.
- Commits D1 Equipe: AiQuickPanel `c84327027d82bf0e1d9347b4a13ba6efc77c20b7`; Help `23f9da41bf9e6c0eecf5975d530c356778e6ce23`; RemoteControlServer `1c7a9fa4adfc1e6cb5c3f19948ae48b5b7ee599c`; help_coverage `140e748e92fde6663882a54dd52b1297e189f9df`. CI #2670 / run 47888985125 em execução/fila.
- Limite: pesquisa geral é feita pelo navegador WebView2 integrado; não existe ainda uma conversa/chat de IA geral independente. O controle remoto móvel apenas abre a aba no desktop.
- Progresso ponderado continua 92/100 até validação acústica/física e aceite do usuário.


## 2026-12-07 — Correção de gate de continuidade D1

- Correção da memória para o guard de continuidade no commit `bcf55ff15c457af72100856c84db6fcd4f33c2d5`, restaurando os marcadores `PRIORIDADE ATUAL` e `PROTOCOLO obrigatório` sem apagar histórico. Correção de código `System.Windows.Controls.ComboBox`: `fc8ff456920ac6db5997c801b6d545c83152b2ea`.
- CI Equipe #2678 / run 47892772163 estava ainda em execução na última consulta; confirmar estado terminal, jobs e artifacts.
- Progresso oficial permanece 92/100.

## Retomada auditada — 2026-12-07 16:31 BRT
- Fonte principal consultada: `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md`.
- Últimos commits de código/teste registrados: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- HEAD documental conferido: Principal `8f7a505fbd11ed998b3ef2fbdfb86150f9973880`; Equipe `2c284859c39b9b90137f3e3dd4d50b159106eaf8`.
- CI Principal #2691/run `47899693284`: queued no SHA antigo `f30298bdff63a1b25829f4005020550b86d2677d`.
- CI Equipe #2692/run `47899698240`: queued no SHA antigo `5cbc214b170640bef1df32d800c3d9236a00d925`.
- CI Equipe #2693/run `47900524136`: startup_failure no SHA `b3a747aef1369b744748407dd73201c33f85e550`, sem jobs.
- Nenhuma das três CIs valida os commits finais de código/teste. Artefatos #2688/#2689 pertencem a versões anteriores; não distribuir como correção mais recente.
- Motor musical permanece 92/100: 6 pontos aguardam evidência acústica humana em três gravações autorizadas PT-BR; 2 pontos aguardam aceite físico Windows/Holyrics/projeção.
- Assistente IA: WebView2 e Biblioteca offline existem. Geração visual e runtime local gerenciado ainda não demonstrados como implementados; scorecard 10 dimensões sem nota até evidências.
- Próximo lote: investigar filas/runners; validar CI terminal exatamente nos HEADs de código/teste; depois testar Ao Vivo/Próxima Música/Pedidos/projeção e fluxo in-app B2; só então publicar novos Installer/Portable.
- Restrições preservadas: não alterar `main`, não mesclar, não fechar PR, não misturar variantes, não tocar Android/DeX/PhoneBox, ArteMica ou quizzes; não alterar layouts XAML.


## Ampliação técnica — IA atualizável, sincronismo de canto e pesquisa legal (2026-12-07)
### Decisões e descobertas novas
- O usuário solicitou maximizar implementação/testes nesta rodada, engines atualizáveis por opção Upgrade, pesquisa comparativa e engenharia reversa limitada à interoperabilidade legal. Prioridade permanece sincronismo musical. Pedido do indicador visual grande e verde **TESTAR REAL** quando todos os pré-requisitos de teste físico estiverem prontos.
- Pesquisa atual encontrou: mVocalToolkit (API local modular) com opções SOFA, HubertFA, TIFA, WFL-ASR, MCFL e mRefiner; turbo-lyrics (alinhamento CTC de letra conhecida e caminho ASR) como referência experimental; ATLAS como benchmark de canto expressivo; syncalong para LRC por linha. São candidatos para harness/benchmark, não dependências aprovadas. Fontes: https://github.com/Megageorgio/mVocalToolkit ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/agiorgio99/atlas ; https://iainchesworthlabs.github.io/iclforge/karaoke/forced-alignment/ .
- Achado crítico: stable-ts foi arquivado em 2026-05-30 segundo a pesquisa consultada. Manter apenas como baseline congelado; não adotar como motor com upgrade futuro. Não confundir alinhadores de fala com canto. Evidência publicada de outros projetos não é evidência do Lyravoxen nem de PT-BR cantado.
- A avaliação experimental deve comparar WhisperX atual, MFA PT-BR, SOFA, HubertFA, TIFA e mRefiner (refinamento pós-alinhamento) no mesmo corpus, letra exata e anotação de referência. turbo-lyrics/CTC e qualquer fine-tune de canto só entram após verificação de licença de código E pesos. Modelo tuneperfect/tunestudio-aligner e base MMS encontrados em licença CC-BY-NC-4.0: não integrar como default redistribuível sem análise jurídica e aprovação de uso; a prioridade é opção comercialmente redistribuível ou treinamento próprio com dados autorizados. Não incorporar ctc-forced-aligner/modelos CC-BY-NC.
- SOFA/HuBERTFA/TIFA e mRefiner devem ser wrappers isolados atrás de IAlignmentEngine; capacidades, idioma, requisitos e licença declarados por manifesto. Não criar média cega entre motores: roteador seleciona candidato, comparador pontua fronteiras, cobertura, drift e divergência; consenso só quando métricas validadas; desacordo vira NeedsReview.
### Gerenciamento de versões e upgrade (novo requisito de produto)
- Criar catálogo/manifesto versionado de engines, modelos, dicionários, vocabulários, runtime e workflow packs: ID, semver/tag, revisão imutável, URL oficial, SHA-256 (obrigatório quando publicado; caso contrário integridade estrutural + TLS e aviso), tamanho, licença SPDX, origem, dependências, idiomas, capabilities, hardware mínimo/recomendado, versão mínima/máxima do app, changelog, assinatura/autenticidade e status de segurança.
- UI Assistente IA > Gerenciar IA: Verificar atualizações, Atualizar agora, selecionar versão, notas da versão, espaço necessário, compatibilidade, licença e consentimento. Canais Stable/Beta/Experimental separados; padrão Stable. Atualização não silenciosa, não substituir versão em uso durante tarefa; baixar para staging, validar hash/assinatura, instalar atomicamente, smoke-test, manter versão anterior e rollback. Atualizar runtime separadamente dos pesos e dos workflows; pin/reproducibilidade por projeto.
- Atualização automática pode notificar, mas instalação exige consentimento. Bloquear downgrade inseguro, dependências incompatíveis e pacote sem origem verificável. Exportar relatório de versões sem segredos.
- Gerenciador deve manter múltiplas versões quando o espaço permitir, snapshots de config, cache de modelos compartilhado com refcount, limpeza segura de versões não usadas, cancelamento e retomada de download, repair, uninstall e rollback. Mostrar armazenamento e custo; não fazer download de dezenas de GB sem confirmação.
- O motor musical e IA visual permanecem isolados. Atualizar ComfyUI/Python/modelos visuais não pode alterar Whisper.NET/WhisperX, e vice-versa.
### Engenharia reversa / auditoria legal
- Permitido: auditoria de código open-source conforme licença; leitura de documentação, issues, changelogs, formatos, protocolos e APIs públicas; testes de interoperabilidade black-box em interfaces autorizadas; análise de comportamento observável de arquivos próprios; comparação de resultados e reprodução independente de funcionalidades.
- Proibido: contornar DRM, autenticação, licenças, paywalls, rate limits, assinaturas, endpoints privados, proteção técnica ou extrair segredos; copiar código proprietário; usar dumps de modelos/dados sem direitos; violar termos. Guardar fonte, versão, licença, atribuição e alterações em THIRD_PARTY_NOTICES/SBOM. Separar clean-room notes quando a análise exigir.
- Para cada tecnologia candidata, gerar ficha: função, repo/model card oficial, licença do código, licença separada dos pesos/dados, dependências, risco de copyleft/non-commercial, atividade de manutenção, plataforma, benchmarks reproduzíveis, integração possível e decisão (adotar/experimentar/rejeitar).
### Bíblia — apenas registro para projeto futuro, NÃO implementar neste repositório Windows
- Próximo projeto de Bíblias próprias deve nascer com camada canônica independente de UI e sem misturar textos/licenças. Estudar USFM 3.2, USX, USJ/JSON como formatos de import/export; OSIS e API SWORD/JSword para interoperabilidade. Não ler/escrever diretamente o formato interno SWORD; usar API. Versificação, cânon, idioma, edição, revisão, copyright, licença, proveniência, notas, referências cruzadas e variantes devem ser metadados explícitos.
- Não copiar traduções protegidas. Cada texto precisa de licença/permite-uso comprovado e checksum; manter textos próprios do usuário separados. CC0 ou domínio público só após validação da edição/território. Nenhuma feature bíblica será adicionada ao Lyravoxen nesta etapa.
- Fontes: https://docs.usfm.bible/usfm/latest/introduction.html ; https://docs.usfm.bible/usfm/latest/release-notes.html ; https://wiki.crosswire.org/File_Formats ; https://crosswire.org/sword/develop/swordmodule/ .
### Critério de avanço e estado
- Esta atualização é pesquisa e decisão arquitetural documentada; não afirma integração de SOFA/HuBERTFA/TIFA/mRefiner nem runtime multimídia. Arquivos VisualAiRuntimeService.cs e VisualAiWorkflowService.cs não existem nas branches verificadas.
- Progresso musical permanece 92/100. IA multimídia continua sem score funcional. Nenhum ponto é concedido por pesquisa.
- Próximo lote executável: (1) runner/CI: runs #2691/#2692 continuam queued sem jobs disponíveis no endpoint consultado; #2693 startup_failure sem jobs; (2) implementar manifesto e UI de upgrade para motores/modelos já existentes sem alterar XAML global; (3) harness comparativo de alinhadores, primeiro com fixtures sintéticas e depois corpus real; (4) criar fluxo in-app para pacote B2 e exibir **TESTAR REAL** grande, verde e habilitado somente quando build atual, checks automatizados, evidência e instruções estiverem prontos; (5) implementar IA visual em etapas isoladas.
- Não mexer em main, não mesclar, não misturar variantes, não alterar layouts, não executar pushes concorrentes enquanto runner estiver bloqueado. Espelhar decisões nas duas branches.


## Preparação do lote C6b — contrato do worker WhisperX (07/12/2026)
- Pedido do usuário: avançar o máximo possível nesta conversa, preservando as duas variantes Windows e sem alterar main/merge/layouts ou misturar Android/DeX/PhoneBox/outros projetos.
- Estado inicial confirmado: C6a teve CI terminal success nas duas branches; runs #2695 (Principal, SHA b19d7d5ae2d5da6bdec2f0009b85a912440f3484) e #2696 (Equipe, SHA cdc94866c60a4996ee6710cc4b34dd798aed5cb7). Ambos jobs cloud-worker-tests e build passaram. Seis artefatos foram publicados, três por variante.
- Intenção desta etapa: testar diretamente o parser público WhisperXForcedAlignmentClient.ParseWorkerOutput com fixtures JSON sintéticas, cobrindo resposta válida e contratos inválidos sem iniciar Python, baixar modelos ou usar áudio real.
- Arquivos planejados: tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj, Program.cs e novo shim de dependências estritamente de teste. Não alterar o comportamento do worker nem limiares do motor.
- O shim fornece somente a normalização textual usada pelo parser e SettingsPath de teste; não substitui código de produção. Os testes devem rejeitar protocolo/status/idioma/modelo/duração/tempos/palavras/telemetria malformados.
- Esta etapa é uma proposta técnica de implementação do agente dentro do pedido amplo do usuário; não altera decisão do usuário nem concede pontos de precisão acústica. NeedsReview permanece.
- Antes de implementação, esta intenção foi registrada conforme AGENTS.md. Após o lote, registrar diffs, CI e artefatos reais. Fazer push/CI de uma branch por vez devido a cancel-in-progress por ref.


## C6b — contrato do parser WhisperX (07/12/2026)
- Implementação espelhada nas branches Windows Principal e Equipe. O teste OfflineTests compila diretamente o WhisperXForcedAlignmentClient.cs de produção, com shim restrito à normalização textual e ao caminho de configuração para não carregar UI/setup nem iniciar Python.
- Adicionados casos sintéticos para contrato v1 válido; preservação do modelo e telemetria; rejeição de protocolo incompatível, status não-ok, idioma não pt, modelo não aprovado, duração zero, recurso negativo, ausência de words, sobreposição excessiva e JSON inválido; score bruto fora de 0..1 é descartado (não usado como confiança).
- O comportamento de produção não foi alterado. Não foram baixados modelos, executado WhisperX real ou usados áudios reais. Estes testes verificam o contrato JSON, não precisão musical.
- Principal commit final do lote: a7dac1943ad227460d0b803b7b3f183e13b1c70c; CI #2703 / run 47907746726 estava in_progress na última consulta, no SHA exato. Equipe commit final: 2139cd200afaa8765e5b5e0034e60406c6d51496; ainda sem run associado retornado na primeira consulta; confirmar evento antes de declarar CI.
- Não executar novos pushes de código na Principal enquanto #2703 estiver ativo devido a cancel-in-progress: true. Confirmar execução da Equipe separadamente.
- C6a terminalmente aprovado: Principal #2695/run 47905197934, SHA b19d7d5ae2d5da6bdec2f0009b85a912440f3484; Equipe #2696/run 47905240613, SHA cdc94866c60a4996ee6710cc4b34dd798aed5cb7. Ambos jobs cloud e build Windows passaram.
- Artefatos C6a (válidos para os SHAs acima): Principal installer ID 16099760364, SHA-256 8a85bcd58f1185434292e11f50adc2ebe2ca9d0628d2ebdc9ca283bf26826162; portable ID 16099735279, SHA-256 922d7e51c78021fa3651769505d9e8b6db7a48eddff81b4dd2d07f13e7c8c549; Windows x64 ID 16099535648, SHA-256 5e92598024875b38fe259c455b9de56804595976ef40387c86f3a2a910505771.
- Equipe installer ID 16098476465, SHA-256 b6f0cf8987f9d1b7d6246fa7256d23afd2fdf3df9af51334fcfc7f39d63fedfd; portable ID 16097758496, SHA-256 e4e6a2a205fe270fc2fbd140feb8ce682370b2c2ee2a26bb52225731996d53cb; Windows x64 ID 16097429100, SHA-256 85f65904676b3f5a87e3dccae3f6e7dd9315b85601612fcb08492dbc251f6936.
- Os seis artefatos C6a expiram em 07/03/2027. São builds CI, não substituem teste de instalação/execução física e não validam B2 acústico.
- Score musical continua 92/100; NeedsReview permanece; aceite físico e evidência acústica real ainda pendentes.


## Preparação do sublote C7a — cancelamento/timeout do worker C# (07/12/2026)
- Proposta técnica do agente, ainda não implementada nem aprovada como definição histórica do lote C7/C7a: endurecer o ciclo de vida do processo local iniciado por WhisperXForcedAlignmentClient.
- Auditoria do código atual identificou que o timeout/cancelamento cobre WriteAsync e WaitForExitAsync, mas a leitura final de stdout/stderr ocorre fora do bloco que captura OperationCanceledException. A drenagem dos streams pode cancelar fora do tratamento que mata o processo.
- Escopo planejado: mover espera e drenagem dos streams para o escopo protegido por cancelamento; centralizar encerramento da árvore do worker, aguardar término com limite de limpeza, observar tarefas stdout/stderr canceladas e preservar distinção entre cancelamento solicitado e timeout interno.
- Teste planejado: processo filho de fixture, sem rede/modelos/áudio, com stdout/stderr redirecionados; validar que o helper termina o processo e observa as tarefas de saída. Não usar PowerShell.
- Arquivos previstos: WhisperXForcedAlignmentClient.cs, OfflineTests/Program.cs, OfflineTests/WhisperXContractTestShims.cs ou novo helper de fixture, além de documentação. Não alterar layout ou política NeedsReview.
- Gate: não enviar código para uma branch enquanto a CI C6b dessa branch estiver pendente/em execução, por cancel-in-progress=true. Só iniciar após confirmação terminal C6b e executar uma branch por vez.
- Este sublote é uma proposta do agente dentro do pedido amplo do usuário. Não atribuir escopo histórico a C7 sem confirmação documental.


### Atualização de execução C6b — Principal #2703
- Run `47907746726`, SHA `a7dac1943ad227460d0b803b7b3f183e13b1c70c`: job cloud-worker-tests concluído com success. Confirmados: teste OfflineTests (inclui parser C6b), Help coverage, C# static checks, paridade de layout, integridade de assets, avaliador WhisperX, Cloudflare Worker; Playwright formulário `25 ok, 0 falhas` e página móvel `160 ok, 0 falhas`.
- Job build Windows estava ativo em Build native adblock engine na última consulta; ainda não há artefatos para C6b.
- Equipe #2704 / run `47907788199` estava pending, sem jobs atribuídos; não alterar a branch até o run iniciar/terminar.
- Esta atualização é documental; não cria novo workflow por paths-ignore de Markdown.


### Resultado terminal Principal / andamento Equipe — C6b
- Principal #2703 / run 47907746726: **completed / success**, SHA a7dac1943ad227460d0b803b7b3f183e13b1c70c. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Principal C6b: Windows x64 ID 16099464249 SHA-256 50f8a99b16ea24c5ddfd8f19f7d3deb5ed69b219014e3eea0d372ae7f21134a0; Portable ID 16099860982 SHA-256 a4cffdc3b138cfb4e1b810ccc2af14c60b327258eb06851e2b6355c4b82c6ce7; Installer ID 16099267109 SHA-256 cc27c494866fc66c44a60160680b91b8a0423f117d198eb25b44ef075c0fa515.
- Equipe #2704 / run 47907788199, SHA 2139cd200afaa8765e5b5e0034e60406c6d51496: job cloud-worker-tests **completed / success**; job build Windows estava em Restore na última consulta. Sem artefatos Equipe C6b publicados ainda.
- No cloud Equipe: OfflineTests, Help coverage, C# static checks, layout parity, assets, evaluator, Worker Cloudflare, Playwright form e mobile page passaram.
- A atualização é somente Markdown; não dispara build por paths-ignore. Não enviar código à Equipe enquanto #2704 estiver ativo.


## C7a — encerramento/cancelamento de worker C# (Principal em validação; 07/12/2026)
- Implementação Principal commit 72c233ef2279e915e1b41e4a541edf43f6137169: novo WorkerProcessLifecycle.cs com encerramento bounded da árvore do processo (5 s) e observação segura de tarefas de stdout/stderr; WhisperXForcedAlignmentClient agora inclui a drenagem de stdout/stderr dentro do escopo de timeout/cancelamento e invoca o helper; WhisperXSetupService reutiliza o helper quando a preparação é cancelada.
- Teste OfflineTests lança uma instância fixture do próprio executável, aguarda sinal de prontidão, encerra a árvore e confirma saída do processo; nenhum PowerShell, rede, modelo ou áudio é usado.
- CI Principal #2705 / run 47909480518, SHA 72c233ef2279e915e1b41e4a541edf43f6137169: o passo OfflineTests terminou success; C# static checks estava ativo na última consulta. Build Windows ainda não iniciado.
- Equipe ainda não recebeu C7a porque C6b #2704 permanece executando build Windows/instalador. Espelhar somente após #2704 terminal para não cancelar execução útil.
- Limite: TerminateTreeAsync é best-effort, limitado a 5 s e depende da capacidade do SO de matar a árvore enquanto o processo raiz ainda está ativo; não alegar garantia universal contra descendente órfão se o processo raiz já tiver terminado.
- C7a não altera o motor acústico, parser, limiares, layouts ou status NeedsReview. Pontuação musical permanece 92/100.


## Fechamento C6b nas duas variantes + C7a espelhado (07/12/2026)
- C6b Principal #2703 / run 47907746726: completed/success, SHA a7dac1943ad227460d0b803b7b3f183e13b1c70c. Artefatos: Windows ID 16099464249 SHA-256 50f8a99b16ea24c5ddfd8f19f7d3deb5ed69b219014e3eea0d372ae7f21134a0; Portable ID 16099860982 SHA-256 a4cffdc3b138cfb4e1b810ccc2af14c60b327258eb06851e2b6355c4b82c6ce7; Installer ID 16099267109 SHA-256 cc27c494866fc66c44a60160680b91b8a0423f117d198eb25b44ef075c0fa515.
- C6b Equipe #2704 / run 47907788199: completed/success, SHA 2139cd200afaa8765e5b5e0034e60406c6d51496. Artefatos: Windows ID 16097924251 SHA-256 bfa3b60ea4f1453e53c1ffb8e160856cdaa77441c285a3757c6d3b4ee24644cd; Portable ID 16098378361 SHA-256 2632a816a09a4c9ebd8d5e621da421dc759fa2293e30dcef6a1d77f69a54b763; Installer ID 16098094910 SHA-256 619d8f61164ceec84e91f5b68f896843d7c2f4909ccfd0f2a2c86bd8c9ea6d68.
- C7a foi espelhado: Principal commit 72c233ef2279e915e1b41e4a541edf43f6137169; Equipe commit 7034cec830a841ada9abfdc7da6c3086261d6356. Arquivos: WorkerProcessLifecycle.cs novo; ajuste de WhisperXForcedAlignmentClient e WhisperXSetupService; teste de processo fixture no OfflineTests; link do helper no csproj.
- C7a Principal #2705 / run 47909480518: OfflineTests e C# static checks success; build Windows em execução. C7a Equipe #2706 / run 47909761801: OfflineTests em execução na última consulta.
- C6b artifacts expiram em 07/03/2027. Não representam aceite físico nem evidência acústica.
- Score musical permanece 92/100; NeedsReview não foi removido. Ainda faltam três gravações autorizadas PT-BR com anotação independente/adjudicação e o teste físico Windows/Holyrics.


### C7a — confirmação de testes offline nas duas variantes
- Principal #2705 / run 47909480518: job cloud-worker-tests completed/success; OfflineTests, C# static checks, Help, layout parity, assets, evaluator e Cloudflare Worker passaram. O build Windows passou Build, asset verification, cue timeline e pacote Portable; instalador ainda estava sendo gerado.
- Equipe #2706 / run 47909761801: OfflineTests e C# static checks passaram; Playwright Chromium estava em instalação na última consulta, antes dos testes de formulário/móvel.
- Os cinco arquivos funcionais/testes do C7a foram comparados por blob SHA e estão idênticos nas duas branches.
- Nenhum teste de áudio real, WhisperX com canto, Holyrics ou PC físico foi executado.


## Preparação do sublote C7b — falha de pipe/BrokenPipe do worker (07/12/2026)
- Proposta técnica do agente, ainda não implementada e sem atribuição de escopo histórico ao C7 original: tratar IOException quando o worker fecha stdin/stdout antes de concluir.
- Auditoria após C7a: AlignAsync protege cancelamento/timeout e observa as tarefas de stream, mas não possui tratamento específico para falha de pipe (IOException). Um worker que fecha stdin inesperadamente pode deixar a operação falhar sem executar a mesma rotina de encerramento.
- Escopo planejado: tratar IOException no ciclo de comunicação; encerrar a árvore do worker via WorkerProcessLifecycle; observar stdout/stderr; lançar erro de domínio claro sem expor stderr sensível; preservar exceção original como InnerException.
- Teste planejado: processo fixture fecha stdin e continua vivo; o processo pai confirma BrokenPipe ao escrever, chama o mesmo helper de encerramento e confirma que o worker termina. Sem rede, PowerShell, modelos ou áudio.
- Gate: não enviar C7b enquanto C7a #2705/#2706 estiverem ativos; aguardar builds Windows terminais nas duas variantes.


## C7b — BrokenPipe / IOException (Principal implementada; CI pendente)
- Principal commit 177d92fdb920b226360aa53c4722864572116119: WhisperXForcedAlignmentClient captura IOException durante escrita/leitura de streams; termina a árvore do worker, observa stdout/stderr e retorna InvalidOperationException de domínio com a IOException original como InnerException. Não expõe stderr no texto da exceção.
- OfflineTests adiciona fixture que fecha stdin e permanece ativo; o teste tenta escrever 1 MiB, confirma IOException, encerra o processo e verifica saída.
- CI Principal #2707 / run 47911059978 no SHA acima estava executando Test offline media service; resultado ainda não confirmado.
- Não espelhado na Equipe até confirmar C7a #2706 terminal. Preservar execução em andamento.


## C7a terminal nas duas variantes; C7b em validação (07/12/2026)
- C7a Principal #2705 / run 47909480518: completed/success. Artefatos: Windows x64 ID 16097914561 SHA-256 00abf939feabdd01a3b74d0be76be0c40b984806d024562b838b64242cb0c3ed; Portable ID 16101095067 SHA-256 4ae6e2dfef13e15b5f1d94994171827ab618ead3b7fc02936407d4d6244b3e8e; Installer ID 16099757333 SHA-256 b0d80e52059b9d9377d6da189649b9adc92ff950db5cf9a6ceedae0d32b9ea2b.
- C7a Equipe #2706 / run 47909761801: completed/success. Artefatos: Windows x64 ID 16099757955 SHA-256 bcb1c3c08f7384948bcdf2f164d2c26909ed4bb634d2cfc855488a67b33ab954; Portable ID 16100831043 SHA-256 03a2368e686121f62f3c80274d33ac995334fdf7138718ad410bf4bce0ecf0b6; Installer ID 16101780485 SHA-256 b78d11139d9fb3119b48205c013a7bb7d6e5632513d27ae59a26516e25a05e73.
- C7a aprovado nas duas variantes: os jobs cloud-worker-tests e build passaram. Código e testes comparados por blob SHA, idênticos entre branches.
- C7b Principal: commit 177d92fdb920b226360aa53c4722864572116119 acrescentou tratamento IOException/BrokenPipe e fixture de worker que fecha stdin. Run #2707/47911059978 foi cancelado automaticamente quando o teste de fixture ficou bloqueado; correção de teste no commit 056f52d876ee9b5967212b591fcceee906c6cdc8 fecha também Console.In e limita a escrita a 5 s com limpeza em finally.
- C7b Principal run #2708 / 47911605817 está em execução no SHA 056f52d876ee9b5967212b591fcceee906c6cdc8; OfflineTests ainda ativo na última consulta. Não declarar C7b aprovado ainda.
- C7b ainda não foi espelhado na Equipe. Aguardar #2708 terminal; depois espelhar e validar a segunda variante.
- Score musical permanece 92/100. C7a é robustez de processo; não soma pontos de precisão acústica nem substitui corpus PT-BR real/aceite físico.


### C7b — BrokenPipe espelhado nas duas variantes
- Principal: código em commit 177d92fdb920b226360aa53c4722864572116119; fixture corrigida em f612b45ec3e076f974de4f778e6d50a1c36b0650. CI #2709 / run 47912022714 ainda em execução na última consulta; OfflineTests, C# static checks, Help, layout parity, assets, evaluator, Cloudflare Worker e formulário Playwright passaram; página móvel estava ativa.
- Equipe: espelhamento do catch IOException e fixture corrigida em commit 8529bd6a6987675ea3664358c7cad87b5c66759c. CI #2710 / run 47912476277 estava queued, aguardando execução.
- #2708 falhou porque a fixture não fechava o pipe nativo e a escrita atingiu timeout de 5 s. A versão atual faz o processo filho sair, aguarda a saída e tenta escrever no pipe já fechado; a escrita tem timeout e o helper é executado em finally.
- C7b ainda não está aprovado até #2709 e #2710 passarem integralmente, incluindo build Windows e artefatos.


### C7b — testes cloud aprovados nas duas variantes
- Principal #2709 / run 47912022714, SHA f612b45ec3e076f974de4f778e6d50a1c36b0650: job cloud-worker-tests completed/success. OfflineTests passou incluindo os três asserts BrokenPipe; C# static checks, Help, layout parity, assets, evaluator, Cloudflare Worker, formulário e mobile Playwright passaram. Build Windows em execução.
- Equipe #2710 / run 47912476277, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c: job cloud-worker-tests completed/success; os mesmos asserts BrokenPipe e gates cloud passaram. Build Windows em execução.
- O código C7b está espelhado. Não declarar o lote aprovado integralmente até ambos os jobs Windows terminarem e artefatos serem confirmados.


### C7b — Principal terminal success; Equipe em build
- Principal #2709 / run 47912022714: completed/success, SHA f612b45ec3e076f974de4f778e6d50a1c36b0650. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Principal: Windows x64 ID 16100129233 SHA-256 e22a2b1ab0d4769551d8f5dda2c927a5e894e53946d5415a5e7be648dc809c10; Portable ID 16102516164 SHA-256 08ae0eff629393266c98de0f0ed93db2d95f8875d1d18959270eb8c337ccc4ab; Installer ID 16101157629 SHA-256 78dcca93a25b537ef9974c235d61dca053143c90144c27f8ccc7acb42a8a7ddf.
- Equipe #2710 / run 47912476277, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c: cloud-worker-tests success; build Windows em upload do pacote Portable na última consulta. Artefatos parciais ainda não indicam conclusão até installer.
- C7b não está terminal nas duas variantes até Equipe concluir build/installer.


### C7b terminal success — Equipe (07/12/2026)
- Equipe #2710 / run 47912476277: completed/success, SHA 8529bd6a6987675ea3664358c7cad87b5c66759c. Jobs cloud-worker-tests e build Windows passaram.
- Artefatos Equipe: Windows x64 ID 16102341816 SHA-256 96b1384d6202816b50637473520dcc7b746160f8a0c13642c5553f6ac83dc6cf; Portable ID 16101327458 SHA-256 981b23ac8f43f50b93aac295e63acb486c89a2aa9a80f8af72c6cb62ef7ff8d5; Installer ID 16101129467 SHA-256 374dde0be97fdf270f3bb7a739e64b0869768397cc2e70017396909d1cc7f4da.
- C7b agora está terminalmente aprovado nas duas variantes: Principal #2709 success e Equipe #2710 success. Ambos têm três artefatos.
- Os artefatos C7b expiram em 07/03/2027. Ainda não substituem teste físico em Windows real, projeção Holyrics nem evidência acústica PT-BR.
- Motor musical continua 92/100. Não conceder pontos por testes sintéticos de contrato/processo; NeedsReview permanece.


## Lacunas de continuidade documental verificadas nesta sessão (07/12/2026)
- Conforme AGENTS.md, foram consultados MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md, docs/HISTORICO_CADASTRO_LETRAS.md e os documentos de aceite WhisperX/layout.
- docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md não foi encontrado (404). Não reconstruir nem presumir seu conteúdo; registrar como pendência documental para o responsável do projeto.
- docs/CONTINUITY_AND_QUALITY_PROTOCOL.md também permanece ausente (404), conforme auditoria anterior. AGENTS.md continua sendo o protocolo normativo disponível.
- Esta lacuna não bloqueou os lotes de robustez do worker WhisperX, que foram limitados a serviços de sincronismo/testes e não alteraram a UI/layout.


## ESTADO ATUAL DE RETOMADA — fechamento da rodada C6a–C7b (07/12/2026)
- Escopo: somente Lyravoxen Windows nas branches feature/ai-sync-original-left (Principal) e feature/ai-sync-equipe-right (Equipe). main intocada, sem merge, sem alterações nos layouts.
- Código/testes atuais: Principal C7b `f612b45ec3e076f974de4f778e6d50a1c36b0650`; Equipe C7b `8529bd6a6987675ea3664358c7cad87b5c66759c`.
- CIs terminais aprovadas: C6a #2695/#2696; C6b #2703/#2704; C7a #2705/#2706; C7b #2709/#2710. Runs #2707 e #2708 não são os finais: #2707 cancelado durante fixture bloqueada; #2708 falhou porque o pipe não fechou; o teste foi corrigido e a versão final passou em #2709/#2710.
- Os três artefatos (Windows x64, Portable e Installer) existem para cada variante em C7b. IDs e SHA-256 completos constam nas seções C7b acima; expiração 07/03/2027.
- Verificação de paridade final: WhisperXForcedAlignmentClient.cs, WhisperXSetupService.cs, WorkerProcessLifecycle.cs, OfflineTests/Program.cs e OfflineTests.csproj têm blob SHA idêntico nas duas branches. O shim de teste tem somente diferença de comentário, sem diferença funcional.
- Melhorias concluídas: C6a valida fronteiras de WordCueTimelineValidator; C6b testa parser/contrato JSON WhisperX com resposta válida, rejeições e sanitização de score; C7a centraliza encerramento bounded da árvore do worker e observa stdout/stderr em cancelamento/timeout; C7b trata IOException/BrokenPipe com cleanup e mensagem de domínio sem expor stderr.
- Pontuação musical permanece 92/100. Esses lotes aumentam robustez/contrato de processo; não adicionam evidência de precisão acústica. NeedsReview permanece obrigatório.
- Pendências que impedem TESTAR REAL verde: fluxo B2 com três gravações cantadas PT-BR autorizadas, letras exatas, duas anotações humanas independentes, adjudicação, duas execuções por faixa e métricas de erro/cobertura/omissões/extras/drift/CPU/RAM; aceite físico em Windows 10/11, reprodução local, projeção Holyrics e Quick Presentation.
- Próxima ação proposta: iniciar D1 (separação vocal / Demucs) por auditoria de licença, hardware, formato e arquitetura de adaptador, depois implementar harness/validador de stems sem baixar modelo nem substituir WhisperX até comparação controlada. D2 (fonemas/refrões/repetições/drift) e E1 (roteador de engines/NeedsReview) seguem na fila. Esta ordem é proposta técnica, não aprovação histórica do usuário.
- Documentos obrigatórios ausentes identificados: docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md (404) e docs/CONTINUITY_AND_QUALITY_PROTOCOL.md (404); não inventar o conteúdo. AGENTS.md é o protocolo disponível.


## Pré-registro D1 — separação vocal por stems (2026-12-07)
- Pedido do usuário: continuar Lyravoxen Windows do estado C6a–C7b, avançar D1 e tudo que for verificável nesta sessão, sem reiniciar, misturar variantes, alterar main/layouts ou pedir PowerShell.
- Intenção técnica: auditar e preparar adaptadores locais intercambiáveis de separação vocal, começando com contratos/harness offline de stems sintéticos; preservar áudio original e a trilha WhisperX atual; nenhum modelo grande será baixado ou habilitado antes de validar licença de código e pesos, Windows 10/11, dependências, tamanho e hardware.
- Pesquisa externa inicial: Demucs código MIT, mas licença/proveniência dos pesos exige verificação separada; UVR declara uso de seus próprios modelos sob MIT com atribuição, devendo pin de cada checkpoint; checkpoints BS-RoFormer com licença ausente/desconhecida ficam bloqueados. Nenhum modelo aprovado para redistribuição nesta etapa.
- Escopo de arquivos planejado (sem UI/XAML): novo contrato/validador/manifesto sob `src/Lyravoxen.Desktop/Services/`, fixtures e testes em `tests/Lyravoxen.OfflineTests/`, docs de D1/licenças e continuidade.
- Guardrails: não integrar saída de stems automaticamente no WhisperX ainda; comparação sempre original vs vocal-isolated, manter timeline de origem, validar duração/canais/sample rate/encoding/clip/NaN/inf e reportar divergências como NeedsReview. Sem mudanças em layouts, Player, Holyrics ou UI.
- Pré-registro feito antes da implementação; os próximos commits serão sequenciais por branch devido cancel-in-progress.


## D1 — primeiro contrato de stems implementado; validação CI em andamento (07/12/2026)
- Pedido do usuário: avançar D1 e preparar o máximo possível para testes reais, mantendo Windows-only, duas branches, layouts intactos, `main` intocada e sem merge.
- Implementado `VocalStemManifestValidator` em `src/Lyravoxen.Desktop/Services/VocalStemManifestValidator.cs`: manifesto versionado com engine/model revision, licenças separadas de código/pesos, SHA-256 de modelo/origem/stems, tamanho, duração, sample rate, canais, encoding e caminhos confinados.
- Guardas: versão inválida, licença de pesos desconhecida, hash inválido/divergente, source/stem ausente, path traversal, symlink/junction/reparse point, stem duplicado, duração fora de 50 ms, sample rate divergente, canais inválidos e formatos fora de WAV/FLAC são rejeitados.
- Testes sintéticos adicionados ao `tests/Lyravoxen.OfflineTests`: stem vocal+instrumental válido, duração divergente, path traversal, hash alterado, licença desconhecida, tipos duplicados e sample rate divergente. Não há áudio cantado nem engine neural executada.
- Espelhamento funcional: validator blob SHA `aa8c84b0a2623e184a38de0e4958c45a8a366e0a` idêntico nas duas branches; OfflineTests project e Program.cs também espelhados com blob SHA idêntico. A arquitetura foi documentada em `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md`.
- Falhas CI corrigidas por evidência: primeira CI revelou `using System.Text` ausente no lint; segunda camada do build WPF revelou `using System.IO` ausente no Desktop, embora OfflineTests tivesse passado. Ambas corrigidas nas duas branches; preservar histórico dos runs falhos, sem chamá-los de aprovados.
- Últimos commits funcionais corrigidos: Principal `3702514ee9a925aa59ec1233431eef11f0b12a5a`; Equipe `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`.
- Não há CI final aprovada nem artefatos D1 novos até o próximo registro. Não considerar builds anteriores #2709/#2710 como validação do D1.
- Licenciamento: Demucs código MIT, pesos exigem autorização individual; UVR/MDX é candidato sujeito a licença/hash de cada checkpoint; BS-RoFormer sem weights license está bloqueado. Nenhum modelo baixado, redistribuído ou integrado. WhisperX permanece baseline e NeedsReview obrigatório.
- Não foi alterado XAML/layout, player, Holyrics, UI, app principal, ou `main`. D1 ainda parcial: falta worker/adaptador, leitura real de metadados de áudio, métricas de clipping/NaN/Inf/silêncio, cancelamento/timeout, comparação original vs vocals e benchmark em hardware real.
- Pontuação musical permanece 92/100; testes sintéticos de integridade não medem precisão acústica. B2 e aceite físico Windows/Holyrics continuam pendentes.


## Resultado de CI D1 — Principal concluída; Equipe pendente (07/12/2026)
- Principal #2723 / run 47925058719: COMPLETED / SUCCESS no SHA `3702514ee9a925aa59ec1233431eef11f0b12a5a`. Cloud worker-tests passou com 21 etapas, incluindo OfflineTests para manifesto/stems, C# lint, Help, paridade de layout, verificação de assets/worker IA, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel. Build Windows passou: build nativo Rust, .NET/WPF, verificação de assets, bundle nativo, uBlock Origin Lite, cue timeline, Portable e Installer.
- Artefatos Principal: `Lyravoxen-Principal-Windows-x64` ID `16105954487` (87.949.411 bytes); `Lyravoxen-Principal-Windows-x64-portable` ID `16108410050` (87.951.799 bytes); `Lyravoxen-Principal-Installer-Windows-x64` ID `16106014169` (62.511.763 bytes). Todos listados como não expirados.
- Equipe #2724 / run `47925072891`, SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`: segue `in_progress` no step `Install Playwright Chromium` na última consulta. Os 13 passos anteriores estão verdes; formulário e controle móvel ainda não começaram. Logs de job não disponíveis via endpoint (404 do storage); não há falha publicada.
- Resultado do D1: validado integralmente por CI/build Windows na Principal; código/testes estão espelhados, mas a Equipe ainda não foi validada integralmente. A entrega dupla permanece parcial até #2724 success e seus três artefatos.
- Não foi executado separador neural, não foi baixado modelo, não houve teste acústico PT-BR ou aceite físico Windows/Holyrics. NeedsReview permanece. Pontuação continua 92/100.
- Próxima ação: monitorar #2724 sem novo push. Se o runner concluir Chromium, exigir formulário, remote page, build Windows e três artifacts. Se terminar com falha, obter log/causa e corrigir apenas Equipe, sem refazer Principal.


## Bloqueio de infraestrutura Actions — Equipe #2724 (07/12/2026)
- Run Equipe #2724 / ID `47925072891` / SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2` segue `in_progress`; job `cloud-worker-tests` ID `146998101524` sem conclusão terminal.
- Treze passos concluídos com sucesso: checkout, setup Node/Python/.NET, protocolo, OfflineTests, Help, C# static checks, paridade do layout, assets/payload IA, diagnostics WhisperX e Cloudflare Worker.
- O step `Install Playwright Chromium` iniciou às 2026-12-07 21:38:16 UTC e não apresenta `completed_at` na consulta. Testes do formulário e do controle móvel não começaram. Build Windows dependente também não começou.
- `fetch_workflow_job_logs` retornou 404 BlobNotFound para o job; causa do atraso não pode ser determinada com os logs disponíveis. Isso é atraso/bloqueio do runner ou storage de logs, não evidência de falha de código.
- Não cancelar nem fazer push adicional nesta branch enquanto #2724 está ativo. Próxima retomada: consultar run #2724 e step 14; se terminar, analisar o resultado e prosseguir build. Se continuar bloqueado ou terminar falhando, usar Run UI/job logs no GitHub Actions para identificar problema do runner Chromium; só então decidir rerun de job específico ou ajuste de workflow, sem refazer Principal.
- A Principal #2723 (run `47925058719`) continua `COMPLETED / SUCCESS` com três artefatos D1 listados; não repetir seu build.
- D1 permanece parcial no produto: ainda não há separador neural real nem comparação acústica; score permanece 92/100, NeedsReview, teste acústico PT-BR e aceite físico pendentes.


## Pré-registro D1b — leitura real de metadados WAV (07/12/2026)
- Pedido do usuário nesta continuação: continuar implementando lotes Windows até esgotar o trabalho verificável, preservando continuidade e gerar novo comando de retomada ao final.
- Resultado CI anterior confirmado antes deste pré-registro: Principal #2723 run `47925058719` COMPLETED/SUCCESS no SHA funcional `3702514ee9a925aa59ec1233431eef11f0b12a5a`; Equipe #2724 run `47925072891` COMPLETED/SUCCESS no SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`. Ambas produziram Windows x64, Portable e Installer; artefatos registrados nas seções anteriores.
- Intenção do lote D1b: parar de confiar exclusivamente nos metadados declarados pelo manifesto e ler a estrutura real de WAV PCM antes de aceitar origem/stems. Implementar parser RIFF/WAVE restrito e fail-closed, conferir tamanho/chunks/fmt/data/blockAlign/byteRate/bit depth/sample rate/channels/duração; cruzar os metadados físicos com o manifesto. Exigir conjunto mínimo `vocals + instrumental` e manter timeline da origem.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/WaveAudioMetadataReader.cs`; atualização mínima de `VocalStemManifestValidator.cs`; incluir o novo arquivo no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`; ampliar `tests/Lyravoxen.OfflineTests/Program.cs` com WAV sintético válido, chunk truncado, header inconsistente, sample rate/canais/duração divergentes e stems obrigatórios. Atualizar `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md` e continuidade.
- Limite deliberado: nesta etapa só WAV PCM terá metadados físicos verificados. FLAC ficará bloqueado até implementação e testes de parser FLAC STREAMINFO; não declarar FLAC validado. Nenhum modelo/engine neural será baixado, instalado ou executado. WhisperX permanece baseline. Nenhuma UI/XAML/player/Holyrics/layout será tocada.
- Ordem: registrar este pré-registro primeiro nas duas branches; implementar Principal; validar diff/testes/CI; espelhar Equipe; CI Equipe. Evitar commits paralelos por `cancel-in-progress`.
- Pendências que não serão marcadas como concluídas por este lote: separador neural real, comparação acústica original-vocals, D2, E1, B2 PT-BR, teste físico Windows/Holyrics. Pontuação permanece 92/100.


## D1b — portagem na Equipe aguardando CI (07/12/2026)
- Commit funcional Equipe: `dd08c973b66b949880b5eb863b52a3f3d165ca8a`. Delta funcional portado seletivamente e sem alterar XAML/layout: `WaveAudioMetadataReader.cs`, `VocalStemManifestValidator.cs`, include no OfflineTests csproj e novos casos no Program.cs.
- Os arquivos de teste/validador foram comparados com Principal: o delta D1b foi aplicado sem substituir conteúdo preexistente da Equipe. Validator blob `f3bebbfc274c1797970496f1d95b4160eda78b5b`; Program blob `e8965638a3368419efb8f605f7e06c2762a0a733`; csproj blob `1a84a24cf8e0e123a8af50cabb53472c2e72bccf`.
- CI Equipe ainda não foi observada na última consulta. Aguardar run no SHA exato antes de qualquer outro push; validar OfflineTests, C# lint, cloud, build Windows e três artefatos.
- Principal #2725 SUCCESS no SHA `c8a746f77284a5f536af2c9d4be16c45df5e5e58`, com três artefatos; não repetir Principal.
- Score funcional permanece 92/100; D1b ainda não adiciona precisão acústica, separação neural nem evidência real. Próximo lote D1c só após a CI Equipe aprovar.


## D1b — resultado final das duas variantes e pré-registro D1c (07/12/2026)
- D1b Principal: run #2725 / `47927745669` COMPLETED/SUCCESS, código `c8a746f77284a5f536af2c9d4be16c45df5e5e58`. Artefatos Windows x64 `16109081638`, Portable `16108331661`, Installer `16109385322`.
- D1b Equipe: run #2726 / `47929014752` COMPLETED/SUCCESS, código `dd08c973b66b949880b5eb863b52a3f3d165ca8a`. Artefatos Windows x64 `16108142912`, Portable `16106919767`, Installer `16107583925`.
- Ambos os runs aprovaram cloud-worker-tests e build Windows. D1b validou parser WAV PCM físico e cruzamento com manifesto; FLAC permanece bloqueado. Não houve separação neural real, download de pesos ou alteração do WhisperX.
- Pré-registro D1c: implementar `VocalAlignmentComparisonService` como comparador determinístico de duas timelines `WordCue` (mistura original vs stem vocal), usando alinhamento sequencial por LCS de tokens normalizados para preservar ordem e ocorrências repetidas. Relatório: matched/missing/extra, deltas absolutos de início/fim (mediana/P95/máximo), offset inicial/final e drift. Entradas inválidas ou timelines fora de ordem tornam o resultado não comparável.
- O comparador nunca aprova automaticamente, nunca altera perfil/timeline original e sempre marca `RequiresHumanReview=true`. Métricas são comparativas, não probabilidade de acerto. Não criar threshold clínico/de qualidade sem corpus de referência; apresentar métricas para adjudicação humana.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/VocalAlignmentComparisonService.cs`; include no OfflineTests csproj; testes sintéticos no Program.cs para alinhamento com deslocamento, palavras omitidas/extras, refrões/repetições, timelines inválidas e ausência de autoaprovação; atualizar docs D1 e continuidade.
- Sem UI/XAML, player, Holyrics, layouts ou alteração do alinhador WhisperX. Sem engine neural/modelos. D1c é apenas harness comparativo sintético; evidência acústica real continua pendente.
- Ordem: Principal primeiro, CI completa; depois espelhar delta na Equipe e CI completa. Não empilhar pushes concorrentes. Score permanece 92/100.


## D1c — Principal aprovada; portagem Equipe iniciada (07/12/2026)
- Principal D1c commit `233fae2c8402974c7c0edfc3c08c69b4a2e00887`, run #2727 / `47930421114` COMPLETED/SUCCESS, com três artefatos Windows registrados na Principal.
- Próxima implementação Equipe: portar somente `VocalAlignmentComparisonService.cs`, adicionar seu Compile Include ao OfflineTests csproj e inserir as assertions D1c no Program.cs da Equipe. Não substituir arquivos inteiros; preservar o delta já feito em D1b e diferenças preexistentes.
- Exigir CI Equipe com cloud tests, build Windows e três artefatos. Não marcar D1c concluído nas duas variantes antes desse run.
- O comparador nunca aprova automaticamente; relatório sempre `RequiresHumanReview=true`. Sem áudio real/engine neural. Score permanece 92/100.


## D1c — resultado final das duas variantes e pré-registro D1d (07/12/2026)
- D1c Principal: run #2727 / `47930421114` COMPLETED/SUCCESS, código `233fae2c8402974c7c0edfc3c08c69b4a2e00887`. Artefatos Windows x64 `16109898009`, Portable `16109947922`, Installer `16109459736`.
- D1c Equipe: run #2728 / `47931926963` COMPLETED/SUCCESS, código `6f7a6edb2ec4d3027a0ab225b443dfd836c52344`. Artefatos Windows x64 `16109633241`, Portable `16109839847`, Installer `16110621510`.
- Cloud tests e build Windows passaram em ambas as variantes. Comparador original-vocal D1c está espelhado e validado; nenhuma timeline é aprovada automaticamente. D1c usa somente fixtures sintéticas, não prova qualidade acústica real.
- Pré-registro D1d: criar `WaveAudioSignalAnalyzer` para análise streaming de WAV PCM validado, com peak, RMS, DC offset, clipping fraction e near-silence fraction. Flags são diagnósticas e nunca invalidam automaticamente um stem nem aprovam sincronismo. Preservar áudio e timeline originais.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs`; include no OfflineTests csproj; fixtures de WAV sintético com silêncio, amplitude saudável e clipping em `Program.cs`; atualizar docs D1 e continuidade.
- Métricas propostas: normalização de amostras PCM 8/16/24/32; clipping em |sample| >= 0.999 e fração >0.1%; near-silence em |sample| <=0.001; DC offset absoluto >0.02; mostly-silent se fração de near-silence >=98% e RMS <=0.003. São heurísticas iniciais de diagnóstico, não thresholds de aceitação musical; documentar como calibráveis e sempre NeedsReview.
- Como o reader atual rejeita WAVE float e codecs comprimidos, NaN/Inf não são representáveis no PCM inteiro suportado; não afirmar detecção de NaN/Inf. FLAC segue bloqueado. Não baixar modelo nem integrar separador neural.
- Sem UI/XAML/player/Holyrics/layout. Ordem Principal → CI completa → Equipe → CI completa. Pontuação permanece 92/100.


## Pré-registro de retomada D1d → D2 → E1 (07/12/2026)

Pedido do usuário: continuar exclusivamente Lyravoxen Windows nas branches feature/ai-sync-original-left (Principal) e feature/ai-sync-equipe-right (Equipe), preservar layouts aprovados, não alterar main, não mesclar automaticamente e avançar o máximo possível com evidências reais.

Auditoria confirmada nesta sessão:
- Principal D1d: SHA de código 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729 / run 47933265198 COMPLETED/SUCCESS.
- A CI publicou três artefatos: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes). Todos não expirados na consulta.
- Branch principal avançou depois por commit documental 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir HEAD documental com SHA testado.
- D1d não está espelhada na Equipe: WaveAudioSignalAnalyzer.cs retorna 404 na branch feature/ai-sync-equipe-right. Head da Equipe consultado: 125fb5611208fe2b0d897f6db7d128c40b0249ac (documental/pré-registro D1d).
- O workflow .github/workflows/windows-build.yml consultado na Equipe inclui Equipe mas não Principal no filtro push e job build; tem workflow_dispatch. Não presumir execução automática para Principal via push nesse workflow. concurrency usa cancel-in-progress: true; não empilhar pushes na mesma branch.
- A análise de sinal PCM cobre peak, RMS, DC offset, clipping fraction, near-silence fraction; suporte PCM inteiro 8/16/24/32; flags apenas diagnósticas. WAVE float, FLAC e codecs comprimidos seguem fora do escopo.
- A regra de layout em docs/WINDOWS_LAYOUT_RELEASE_POLICY.md foi lida: sempre manter Principal + Equipe, preservar XAML/layouts, validar CI completa e artefatos; quatro pacotes mínimos (instalável + portable nas duas variantes).
- O AGENTS.md foi lido; exige registros antes de implementar, sem reescrever história. As leituras das quatro docs centrais em Equipe foram bem-sucedidas. Alguns arquivos auxiliares solicitados não foram encontrados na branch, registrar lacuna se necessário.
- WordCueAligner atual é alinhador ASR/lexical sequencial, normaliza com regex ASCII após remoção de diacríticos; não é alinhador fonético PT-BR nem medidor de confiança acústica. Nenhum arquivo de fonemas encontrado pelo code search (o code search retornou vazio, evidência não conclusiva).
- Pontuação musical oficial permanece 92/100. Sem áudio real PT-BR, sem dupla anotação humana, sem seis execuções B2, sem aceite físico Windows/Holyrics nesta sessão.
- Próximos arquivos planejados: portar D1d seletivamente para Equipe após pré-registro; criar testes D2 de ocorrências/refrões/ordem/drift sem inventar timestamps; projetar E1 como roteador que nunca substitui o original e força NeedsReview em divergências. D2/E1 precisam de arquitetura e testes específicos, não prometer precisão fonética sem motor comprovado.
- Não alterar MainWindow.xaml, geometrias, worker, layouts ou main. Não implementar engine fonética externa nem baixar modelos até licença/runtime/compatibilidade e comparação controlada validados.


## Pré-registro de continuidade D1d → D2 → E1 — 07/12/2026
Protocolo: seguir AGENTS.md e docs/WINDOWS_LAYOUT_RELEASE_POLICY.md antes de qualquer implementação. Pedido do usuário: Lyravoxen Windows apenas; manter branches Principal/Equipe separadas; preservar layouts; não alterar main nem realizar merge; não repetir builds aprovados.

Auditoria GitHub:
- D1d Principal código SHA 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729/run 47933265198 COMPLETED/SUCCESS.
- Artefatos dessa CI: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes); todos não expirados na consulta.
- HEAD documental posterior da Principal: 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir SHA documental com SHA validado pela CI.
- Equipe ainda não contém src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs (consulta 404). HEAD documental consultado da Equipe antes dos novos registros: 125fb5611208fe2b0d897f6db7d128c40b0249ac.
- Quatro documentos centrais foram lidos na Equipe e atualizados em commits separados antes de qualquer implementação: MEMORIA_CONTINUA, RETOMADA_ATUAL, AI_LYRICS_SYNC_ENGINE_PROGRESS e D1_VOCAL_SEPARATION_ARCHITECTURE.
- Workflow .github/workflows/windows-build.yml lido na Equipe: evento push inclui Equipe, não Principal; job build também não inclui Principal em push. workflow_dispatch está habilitado. concurrency group por ref tem cancel-in-progress=true. Não empilhar pushes; Principal precisa de disparo por workflow_dispatch seguro para validação futura.
- AGENTS.md e WINDOWS_LAYOUT_RELEASE_POLICY.md lidos. Preservar os dois XAML e as geometrias; artefatos de ambas as variantes necessários.
- D1d analisa WAV PCM inteiro 8/16/24/32 em streaming e calcula peak, RMS, DC offset, clipping e near-silence. Flags apenas diagnósticas; WAV float, FLAC e comprimidos seguem fora do parser.
- WordCueAligner existente é lexical/ASR e normaliza para ASCII após remover diacríticos; não é alinhador fonético PT-BR nem confiança acústica calibrada.
- B2 ainda sem corpus real: faltam 3 gravações cantadas PT-BR autorizadas, 2 anotações independentes por gravação, 2 execuções por gravação (6 execuções), adjudicação e medições comparativas; falta aceite físico Windows/Holyrics/projeção.
- Progresso funcional permanece 92/100. Não acrescentar pontos por CI sintética.
- Próximas etapas: D1d Equipe seletiva após confirmar os mesmos testes e referências locais; D2 com ocorrências/refrões/ordem/drift e contrato explícito sem inventar tempo; E1 router com comparação, preservação do original e NeedsReview obrigatório. Não reivindicar fonemas PT-BR até existir um motor implementado e avaliado. Não baixar modelos/weights antes de licença, hash, runtime e compatibilidade.


## D1d — portagem de código e regressão Equipe (07/12/2026)
- Pré-registro documental desta etapa está nos quatro documentos da Equipe, com commits prévios 340e1fae (memória), 15bb365c (retomada), 0bc55e90 (progresso) e 93d36cd1 (arquitetura).
- Portado somente WaveAudioSignalAnalyzer.cs da implementação Principal (blob de origem 4c51c11d) para Equipe: commit 6713ba1821cb09cf0d16bee5befb9b00c988fc7f.
- Adicionado Compile Include ao OfflineTests: commit 6a426a050f3e8060086ee3c6facde0d883f8d869.
- Adicionadas assertions independentes para PCM saudável, silencioso e clipping: commit be6c46215d0f0af1153a87ac0e5bc770bf32364c.
- A CI completa ainda não foi acionada/verificada. Não declarar D1d Equipe concluída até confirmar cloud tests, build Windows e artefatos desta execução.
- Próxima ação: revisar arquivo/testes e atualizar os quatro documentos com resultado; depois disparar validação apenas da Equipe, evitando concorrência. O workflow atual possui cancel-in-progress=true.

## D1d Equipe — correção baseada em falha comprovada (07/12/2026)
- CI #2732/run 47936829219 no commit be6c46215d0f0af1153a87ac0e5bc770bf32364c falhou exclusivamente no job cloud-worker-tests, etapa Test offline media service; job Windows foi skipped e nenhum artefato foi gerado.
- Log exato: CS0103 em Program.cs linhas 585, 595 e 601; CreatePcmWave não existia no Program.cs da Equipe.
- Comparação com a Principal demonstrou helper existente MakePcmWav(short[]). Corrigidos somente os testes D1d para reutilizar esse helper existente, preservando serviço e produção.
- Correção commit f40834fa2636b73b168b6c36a4645939b0fadbf0. Necessária nova CI para confirmar a correção.
- As execuções intermediárias #2730 (serviço) e #2731 (csproj) foram canceladas por pushes subsequentes no mesmo grupo de concurrency; não usar como validação.
- Workflow ainda precisa incluir Principal nos eventos push e no job build. A inclusão seletiva de Principal+Equipe foi registrada em workflow commit 56029b0a48bf255f077039b7d858d9c55f731b39, mas nenhuma CI foi acionada após essa alteração nesta anotação.

## D1d Equipe — segunda correção baseada no log CI (07/12/2026)
- CI #2734/run 47936971144, SHA f40834fa2636b73b168b6c36a4645939b0fadbf0, falhou em Test offline media service por símbolos/escopo não existentes no arquivo Equipe: sourceDir e MakePcmWav (CS0103); build Windows não iniciou e não houve artefatos.
- A versão Principal demonstrou o helper MakePcmWav dentro do escopo local do teste, não acessível pelo ponto de inserção usado na Equipe. A correção anterior usou referências inválidas por inferência de outra variante.
- Testes D1d foram reescritos na Equipe usando o root temporário e MakeWav helper local já existente nessa branch. Commit: a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc.
- Necessária nova CI. Não atribuir D1d Equipe aprovado e não reutilizar artefatos anteriores. Revisar próxima falha pelo log exato antes de editar.
- Commits de documentação imediatamente anteriores mantêm o detalhe histórico da primeira falha e correção.

## D1d Equipe — terceira correção de fixture (07/12/2026)
- CI #2735/run 47937078195 no SHA a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc falhou em cloud-worker-tests/Test offline media service, sem execução de build Windows e sem artefatos.
- Erro exato: CS0103 MakePcmWav não existe no escopo no ponto onde os testes D1d foram inseridos. A helper existente na Principal é escopada dentro de outro bloco e não pode ser presumida acessível na Equipe.
- Correção: D1d agora usa um helper local BuildD1dPcmWav, definido no próprio bloco de teste, para construir fixture WAV PCM 16-bit mono; arquivos de fixture ficam no root temporário existente. Commit cf05a63620b5bbc1a65cc93a7412b088f4f73392.
- A próxima CI deve confirmar compilação e execução das assertions; D1d Equipe continua pendente até SUCCESS e artefatos.

## Observação de runner CI #2736 (07/12/2026)
- Run 47937188019, SHA cf05a63620b5bbc1a65cc93a7412b088f4f73392: no último estado consultado, job cloud-worker-tests permanece in_progress; steps 7–13 SUCCESS; step 14 Install Playwright Chromium in_progress; Test public request form e Test mobile remote page ainda pending; build Windows depende do job cloud e ainda não iniciou; nenhum artefato disponível na consulta.
- A consulta via API repetida não avançou o updated_at após 22:44:14Z, mas isso não é evidência suficiente para cancelar/reiniciar o run. Não fazer push concorrente nem declarar CI pendente permanentemente. Próxima sessão deve verificar run #2736 antes de qualquer novo push.
## Portagem seletiva D2-A/D2-B/E1-A para Equipe — 07/12/2026
- Serviços adicionados sem tocar em layouts/XAML: `LyricOccurrenceIndexer.cs` (commit 2cfc5c7c49d5b005469bb2148ee468d6cb0089a9) e `LyricEngineShadowRouter.cs` (commit e37002981d13ed58a02f59d18ddf4c308ba3e6f9).
- OfflineTests csproj atualizado para compilar ambos: commit 9537642719a498a1b75d7d5722f30737bfae74f0.
- Casos de teste D2-B e E1-A portados seletivamente ao Program.cs da Equipe: commit a1db4b3ea3237a8e392c7a8462b57663c7eceda3. A portagem preservou os testes D1d locais já existentes, incluindo o helper BuildD1dPcmWav.
- Não houve substituição integral de Program.cs ou csproj; os deltas foram acrescentados aos arquivos próprios da Equipe.
- CI ainda não disparada para estes commits. A CI D1d #2736 continuava ativa na última leitura, então não empilhar push na branch Equipe antes de encerrar o run.
- Paridade de código/testes proposta concluída no working tree Git, mas aceitação depende de CI e inspeção de diff; não declarar D2-B/E1-A concluídos/validados.

## D2-B/E1-A na Equipe — preservação dos testes D1d (07/12/2026)
- Portagem seletiva inicial dos serviços e testes D2-B/E1-A executada nos commits já registrados nesta seção.
- Revisão comparativa identificou que a cópia de blocos de teste não incluía as assertions de sinal PCM D1d específicas da Equipe. Para não regredir D1d, foram restauradas as três assertions (sinal saudável, silêncio e clipping) com helper self-contained `BuildD1dPcmWav` local ao bloco novo, preservando também as fixtures e helper existentes da Equipe.
- Commit corretivo de testes: `73402237d1ffc7c8f905a307a0cfab1e7294fa7b`.
- Inspeção estática pós-edição: delimitadores de bloco equilibrados; testes D1d, D2-B e E1-A presentes; helper auto-contido presente. Isso não substitui compilação.
- CI #2736 ainda estava em andamento na última observação; não iniciar novo push/re-run até terminar por causa de cancel-in-progress.

## Avanço D2-B fix / D2-C / S1-A / V1-A — 07/12/2026
- D2-B: corrigido cálculo de `StanzaIndex`. A implementação anterior verificava a linha atual (que contém o token) e não contava a linha vazia anterior; agora conta as linhas vazias cruzadas ao avançar para a próxima linha e colapsa sequências de linhas vazias em uma única fronteira de estrofe. Compatível com LF/CRLF. Commit Principal/Equipe do indexer: blob final `212c697e3f6df6ab2016e84a463d9af86b84f0ad`.
- D2-C: novo `VocalAlignmentDiagnosticsService.cs` gera janelas determinísticas por número de palavras, matched/missing/extra, offset inicial/final e drift observado por trecho. Tokens extras são atribuídos a uma única janela (após a ocorrência correspondente anterior), sem duplicação. NeedsReview permanece true; só compara timelines já temporizadas e não mede fonemas/precisão acústica.
- S1-A: novo `LyricSyncBenchmarkService.cs` exige duas anotações humanas independentes (não adjudicadas), exatamente uma referência adjudicada e ao menos duas execuções da mesma versão de engine para cada gravação. Calcula latência mediana/P95/máxima, precisão/cobertura lexical, omissões/extras e mediana do drift. Sem os insumos humanos reais, não produz métricas.
- V1-A: novo `TechnologyEngineRegistry.cs` valida manifesto local (ID/nome/versão/origem HTTPS ou file/licença/SHA-256/runtimes/data), verifica hash de payload e compara versões/compatibilidade, guardando o manifesto atual como rollback. Não baixa, instala, executa ou promove engines.
- Testes sintéticos adicionados ao OfflineTests para D2-C, S1 e V1; a cobertura de D1d e os casos anteriores D2-B/E1 foram preservados. Inspeção estática confirmou inclusões no csproj, marcadores de testes e delimitadores equilibrados; nenhum `dotnet`/CI foi executado após esses commits nesta rodada.
- Paridade de implementação/testes preparada nas branches Principal e Equipe; exige CI completa em cada SHA antes de aprovação. Não alterar layouts/XAML, main ou fazer merge. Progresso oficial permanece 92/100.
- Pendências: revisão compilada/CI, validar edge cases do comparador/benchmark, integrar router a executores reais apenas após contratos de runtime, D2-D contrato fonético, corpus autorizado de três gravações PT-BR com duas anotações independentes cada, adjudicação, seis execuções e teste físico Windows/Holyrics/projeção.


## Auditoria e marco D2-B/D2-C/S1-A/V1-A — CI #2794/#2795 aprovada (2026-12-07)

### Pedido e decisões
- Pedido do usuário: avançar o máximo possível em lotes Windows, evitar repetir CI/testes aprovados, preparar os testes reais acústicos e preservar toda a continuidade no GitHub.
- Decisões aprovadas mantidas: somente branches `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); não alterar `main`, não fazer merge automático, preservar layouts/XAML, manter WhisperX como baseline sem substituição sem benchmark.
- Proposta técnica do agente nesta etapa: fechar primeiro contratos de evidência fonética, execução shadow isolada e persistência do registro, mantendo aprovação humana explícita. Esta proposta não autoriza troca de engine nem mudança visual.

### Auditoria CI — resultados reais
- Principal: HEAD funcional `632ef8179edb396cca395eee71e07a8a6d23dd51`; Actions #2794 / run `47948916131`; jobs `cloud-worker-tests` (147081530506) e `build` (147082388936) COMPLETED/SUCCESS.
- Equipe: HEAD funcional `dcc68f7bae081d299b204dbbf438a79a1b49fa40`; Actions #2795 / run `47948996510`; jobs `cloud-worker-tests` (147081797086) e `build` (147082674516) COMPLETED/SUCCESS.
- Cloud CI validou Test offline media service, Help coverage, C# static checks, AI technology parity, asset/worker payload integrity, WhisperX evaluator diagnostics, Cloudflare Worker, Playwright Chromium, formulário público e página remota móvel. Na Principal os logs reportam formulário 25 ok/0 falhas e celular 160 ok/0 falhas; as etapas equivalentes da Equipe terminaram success.
- Build Windows dos dois runs terminou SUCCESS.
- Artefatos Principal: Windows x64 ID 16118690381 (87,981,618 bytes); portable ID 16116953058 (87,982,477 bytes); installer ID 16115834900 (62,536,415 bytes).
- Artefatos Equipe: Windows x64 ID 16116144377 (88,008,801 bytes); portable ID 16118865178 (88,008,286 bytes); installer ID 16118920184 (62,544,619 bytes).
- Todos não expirados na consulta; expiração 2027-03-07. SHA-256 de ZIP/EXE ainda não calculado. Não alegar hashes.
- Observados avisos não bloqueantes de depreciação Node 20 em actions/* e depreciação do módulo punycode; registrar backlog de atualização de actions/runtime, sem tratar como falha deste run.

### Limites funcionais constatados por leitura dos serviços
- D2-B: indexador lexical fornece identidade global, ocorrência repetida, linha/estrofe, grafia e offsets de origem, inclusive LF/CRLF. Não reconhece fonemas, nem rótulos semânticos de seção.
- D2-C: diagnóstico segmentado contabiliza matches/omissões/extras, offsets e drift observado em timelines já existentes. Não estima qualidade acústica.
- E1-A: shadow router preserva timeline original, mede divergência lexical/temporal, trata falha/timeout relatados, NeedsReview obrigatório e limita comparações LCS a 4.000.000 células. Ainda recebe resultados já produzidos; não cria processos, não executa engine, não gerencia timeout real, isolamento ou fallback real.
- S1-A: avaliador exige duas anotações humanas independentes, uma referência adjudicada e pelo menos duas execuções por gravação/versão; calcula métricas lexicais e latência. Não coleta nem cria corpus e não fornece métricas quando os gates não são atendidos.
- V1-A: registry valida manifestos, versão, licença, origem, SHA-256, runtimes e avaliação de upgrade/rollback de manifesto. Ainda não é persistente, não instala/atualiza engine e não faz rollback de payload.

### Estado e score
- Score funcional oficial permanece 92/100. CI verde e testes sintéticos não equivalem a precisão acústica nem aceite em culto/projeção.
- Não afirmar D2 completo: D2-D (evidência fonética/avaliação por fonema) não está integrado a alinhador acústico calibrado.
- Não afirmar E1 completo: executores reais, isolamento, timeout/cancelamento, fallback e UI/revisão humana ainda pendentes.
- Não afirmar S1 benchmark definitivo: faltam três gravações autorizadas cantadas PT-BR, duas anotações independentes por gravação, adjudicação, duas execuções por gravação (seis), métricas reais e pacote de auditoria.
- Não afirmar V1 completo: faltam persistência, histórico imutável, instalação/upgrade controlados, validação de assinatura/proveniência, rollback de runtime e testes de recuperação.
- Falta teste físico Windows 10/11 em máquina real, Holyrics, troca de música, projeção e estabilidade de sessão.

### Próxima implementação planejada (não declarar concluída até commit/CI)
- D2-D: contrato versionado de evidência fonética PT-BR, com token/ocorrência, IPA ou sequência de fonemas, origem da transcrição, confiança por fonema separada de score lexical, alinhamentos/intervalos, convenções para vogais nasais, encontros consonantais, clíticos e repetições; UNKNOWN permitido e NeedsReview por padrão; nenhuma confiança acústica inventada. Contrato não alegará avaliação fonética sem backend suportado.
- E1-B: interface de executor com processo filho isolado, argumentos sem shell, diretório de trabalho exclusivo, timeout wall-clock, cancelamento, limites de memória/CPU, captura stdout/stderr, validação de saída, path sandbox/reparse guard e fallback seguro; retorno shadow sempre separado do timeline original.
- V1-B: armazenamento JSON versionado/atômico do registry, histórico append-only, migração de schema, validação de arquivo/hash, restauração transacional de manifesto e rollback controlado, sem download automático nesta etapa.
- S1-B: manifesto e estrutura de pacote de corpus anonimizado/autorizado, formato de anotação e adjudicação, checklist de consentimento/licença e gerador de relatório que recusa conjunto incompleto. Sem gravações reais ainda, nenhuma métrica de produção.
- Portar por commit seletivo para as duas branches e validar CI de cada SHA, sem tocar XAML/layout.
- Não empilhar push se workflow concurrency cancel-in-progress estiver ativo; fazer uma branch por vez e confirmar runs/artifacts por SHA.

### Próxima ação do usuário para testes reais
- Selecionar três gravações cantadas PT-BR para as quais tenha autorização de uso e disponibilizá-las, com letra exata de cada gravação. O fluxo exige duas anotações independentes por gravação e uma adjudicação humana por gravação; as duas execuções do engine são feitas sobre cada gravação. Não usar dados sintéticos para score.
- Separadamente, executar artefatos em Windows 10/11 e verificar abrir app, Assistente IA, sincronizar letra, avançar/voltar, saída de projeção/Holyrics, desconectar/reconectar e estabilidade prolongada.

### Regra de continuidade
- Antes de cada lote: AGENTS.md e os documentos centrais de continuidade/política; pré-registro no histórico e retomada antes de editar implementação. Depois de cada marco: atualizar os quatro documentos. Preserve todo o histórico anterior, acrescente esta seção e não reescreva o passado.


## PRÉ-REGISTRO — lotes D2-D / E1-B / S1-B / V1-B (2026-12-08)
Pedido do usuário: avançar lotes maiores e preparar teste acústico PT-BR real sem reiniciar nem modificar layouts.
Escopo desta implementação: contratos e serviços internos sem UI/XAML; evidência fonética versionada e fail-closed; execução local por processo sem shell, timeout/cancelamento e saída limitada; registry local persistente com escrita atômica e histórico/rollback de manifesto; validador de manifesto para corpus PT-BR de exatamente três gravações, consentimento e SHA-256.
Arquivos planejados: `src/Lyravoxen.Desktop/Services/PhoneticEvidenceContract.cs`, `src/Lyravoxen.Desktop/Services/EngineExecutorContract.cs`, `src/Lyravoxen.Desktop/Services/PersistentTechnologyEngineRegistry.cs`, `src/Lyravoxen.Desktop/Services/BenchmarkCorpusManifest.cs`; OfflineTests csproj/Program.cs. A execução do engine não é uma sandbox de segurança do Windows e requer política de isolamento OS para produção. O rollback desta etapa reverte manifesto, não payload instalado. Nenhuma métrica de produção será calculada sem anotações/adjudicação e seis execuções reais.



## PRÉ-REGISTRO — lote E1-B/D2-D/S1-B/V1-B (2026-12-08)
- Pedido: concluir o máximo possível de contratos testáveis e preparar entrada nos testes acústicos reais. Escopo exclusivo Windows, duas branches oficiais, sem mudança XAML/layout, main ou merge.
- Implementações em andamento: contrato de evidência fonética PT-BR ligado a ocorrências exatas de letra; executor local sem shell com timeout/cancelamento e captura limitada; registry persistente com histórico e rollback apenas de manifesto; manifesto de corpus PT-BR com consentimento/direitos e SHA-256.
- Testes planejados: Unknown/Available/invalid phonetic evidence; preservação da grafia/ocorrência; persistência e rollback do registry; corpus de três itens e recusa incompleta; execução local fixture sem shell. A execução de teste deve ocorrer em CI; dotnet local não está disponível neste ambiente.
- Limites: processo filho não equivale a sandbox OS; timeout real/isolamento OS e fallback integrado ao WhisperX seguem pendentes. Contrato fonético não inclui alinhador por fonema nem modelo acústico adicional. Rollback de manifesto não restaura payload de engine. O manifesto do corpus verifica hash/paths/consent references mas não coleta/anonimiza dados.


## Implementação em revisão — lote E1-B/D2-D/S1-B/V1-B (2026-12-08)
- Serviços adicionados de forma espelhada: `PhoneticEvidenceContract.cs`, `EngineExecutorContract.cs`, `PersistentTechnologyEngineRegistry.cs`, `BenchmarkCorpusManifest.cs`.
- OfflineTests csproj foi atualizado nas duas branches para compilar os quatro serviços; Program.cs recebeu fixtures para estado Unknown e Available de evidência fonética, recusa de mismatch de ocorrência/idioma/NeedsReview, persistência de versões/rollback de manifesto, corpus de três entradas com hash correto e recusa de corpus incompleto, e execução local de um processo-fixture sem shell.
- Verificação de conteúdo confirmou os quatro serviços e csproj byte-a-byte idênticos nas duas branches. Program.cs também foi sincronizado para conteúdo idêntico após corrigir fixture duplicada.
- Ainda não validado por dotnet/CI. Não marcar lotes concluídos antes de run CI para os SHAs finais. Score permanece 92/100.
- Revisão estática detectou necessidade de conferir o escape de newline em `EngineExecutorContract.cs` e garantir que fixture echo receba comando correto. Corrigir antes de disparar CI.


## Lote D2-D / E1-B / S1-B / V1-B — código e testes em validação CI (2026-12-08)
- Serviços implementados nas duas branches: `PhoneticEvidenceContract.cs` (schema PT-BR ligado a WordIndex/OccurrenceNumber/grafia original; IPA, evidência por fonema, tempos/confiança opcionais; NeedsReview obrigatório e estado Unknown explícito); `EngineExecutorContract.cs` (ProcessStartInfo sem shell, ArgumentList, diretório de trabalho absoluto, timeout/cancelamento, stdout/stderr limitados, encerramento da árvore via WorkerProcessLifecycle); `PersistentTechnologyEngineRegistry.cs` (JSON local versionado, revisão, histórico, escrita temporária/atômica, rollback de manifesto); `BenchmarkCorpusManifest.cs` (exatamente três gravações PT-BR, consentimento/direitos, paths relativos confinados, sem reparse point e SHA-256 físico).
- Testes do OfflineTests adicionados: evidência Unknown e Available; rejeição de idioma/NeedsReview/mismatch de ocorrência; persistência entre instâncias e rollback de manifesto; manifesto de três itens com hash e rejeição de dois itens; executor de processo fixture sem shell.
- Correção durante revisão estática: marca de truncamento de saída do executor escapada como `\n` literal C#; fixture de processo duplicada/removida e teste de execução garantido. Arquivos de serviço e csproj confirmados idênticos nas duas branches; Program.cs também alinhado byte-a-byte antes dessa última correção e novamente verificado após portagem.
- Commits de implementação foram registrados no histórico da branch (ver commits recentes da branch); a CI ainda precisa confirmar compilação e execução. Não alegar aprovação local: este ambiente não dispõe de dotnet.
- Limite explícito: executor cria processo filho, mas não é sandbox OS; CPU/RAM/job object e ACL/low-integrity/AppContainer ainda requerem hardening Windows. Não conecta automaticamente outro engine nem integra fallback em produção. Contrato fonético não prova que o modelo gera evidência fonética confiável. V1 rollback restaura somente manifesto, não executáveis/pesos. S1-B valida o pacote, não gera rótulos nem métricas.
- Score permanece 92/100. Faltam três gravações autorizadas, seis execuções (duas por arquivo), duas anotações independentes e adjudicação por gravação, benchmark humano/acústico, e ensaio físico Windows/Holyrics.
- Próximo passo: validar CI exata de cada SHA. Corrigir somente falhas reais. Depois integrar E1 com o WhisperX atual e a UI de revisão sem mudar layout; implementar limites nativos Windows e restauração/rollback de payload; completar D2-D apenas com backend que emita fronteiras fonéticas validadas.


## PRÉ-REGISTRO — correção do teste remoto móvel (2026-12-08)
- HEAD Equipe: `8ffb741af63f3d33ecc36215eb886d40dba95281`; CI #2826 falhou no SHA anterior `77325963e0a88ba66c3bea2cc2612fbe6eb3644a` somente na assertion `controle remoto indica sincronização de identidade exata pronta` de `tests/js/phone.test.mjs` (217 ok, 1 falha). Build Windows foi skipped por dependência.
- Causa provável confirmada pelo fluxo do teste: aguarda `confirmbox` oculto antes de aguardar o `pollLive()` assíncrono; o elemento já inicia oculto. Ajuste planejado: esperar explicitamente `#nstatus` conter `Sincronização salva pronta` antes das assertions relacionadas.
- Arquivo planejado: `tests/js/phone.test.mjs` somente; aplicar nas duas branches. Não tocar no app, `MainWindow.xaml`, launch screen, navegação ou layout. Após pré-registro, alterar teste e executar CI em cada variante.
- Pendências acústicas e físicas continuam: três gravações autorizadas PT-BR, seis execuções, duas anotações independentes por gravação, adjudicação e teste Windows/Holyrics/projeção. Score 92/100.


## CI #2828 — Equipe concluída (2026-12-08)
- HEAD validado: `77e75e4c1364e5e2ff93fbb93efc2aee85dcaaa9`; run `47977289282` / #2828 COMPLETED/SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS.
- Correção Playwright: espera explícita por `#nstatus` conter `Sincronização salva pronta` antes de validar a confirmação; página remota móvel passou. O ajuste foi aplicado nas duas branches.
- Artefatos: Windows x64 ID `16131695872` (88,028,715 bytes); portable ID `16131277285` (88,026,725 bytes); installer ID `16131720834` (62,553,197 bytes). Todos não expirados na consulta.
- Pendência visual: CI executa `New-Splash.ps1` para gerar `LyravoxenSplash_Compact.png`, atualmente referenciado no `.csproj`. O repositório também contém splash Windows 1920x1080 e oficial 1080x1920 não referenciados. Confirmar qual é o splash Windows aprovado antes de declarar entrega visual final.
- Não houve alteração de layout/XAML ou launch nesta correção. Score 92/100; testes reais PT-BR e Holyrics continuam pendentes.


## NOVA DIRETRIZ APROVADA — Identidade musical, sincronização sem erro e Estúdio IA (2026-12-08)
- Usuário esclareceu falha crítica: vídeo em reprodução e letra exibida eram músicas completamente diferentes, não simples drift temporal. Hipótese a investigar: associação indevida por equivalência/cache; causa raiz ainda não comprovada.
- Regra fail-closed: identidade da gravação e letra devem ser verificadas antes do alinhamento/projeção. Sem certeza, bloquear nova letra e preservar última projeção válida. Nunca projetar letra de outra música.
- Um único estado/timeline deve alimentar player, prévia e projeção. Cache por video ID + fingerprint do áudio analisado + hash da letra + versão de modelos/pipeline; não reutilizar equivalência aproximada sem prova.
- Preparação automática aprovada em Ao Vivo, Próxima Música e Pedidos; botão IA no Ao Vivo passa a diagnosticar/corrigir sessão atual, não navegar para a aba IA.
- Projeção por buffer de 3/4/5 linhas, sem duplicar ocorrência, respeitando repetições reais da música. Holyrics exige ACK/confirmação real de envio/encerramento.
- Pesquisa técnica registrada em docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md: Chromaprint/AcoustID como fingerprint auxiliar; turbo-lyrics, Singhouse/lyricsync, UltraStarKaraokeMaker e WhisperX/wav2vec2 como candidatos a benchmark PT-BR; MelBand-RoFormer/BS-Roformer e pymss para separação opcional; MOSS-Music como segunda opinião experimental pesada; ComfyUI e Wan2.1 como candidatos ao Estúdio IA.
- Estúdio IA aprovado: área central ampla de pesquisa/criação/visualização e navegação lateral para Música, Pesquisa, Imagens, Vídeos/Animação, Projetos e Motores/Atualizações. Pesquisa não pode ser apenas navegador externo.
- Compatibilidade: diagnóstico AVX/AVX2, memória/GPU, dependências Whisper DLL; perfil CPU sem AVX2 e fallback. Não presumir que presença de DLL significa carregamento válido.
- Testes bloqueantes: caso de letra de outra música deve ser rejeitado; três gravações PT-BR autorizadas, seis execuções, duas anotações independentes/adjudicação e ensaio físico Windows/Holyrics.
- Score continua 92/100. Pesquisa não significa implementação; tecnologias devem passar auditoria de licença, hardware e benchmark.
- Preservar Principal/Equipe, não alterar main, não fazer merge, não tocar Android/APK. Detalhes, URLs, licenças, critérios e ordem de lotes estão no documento técnico.


## Hotfix fail-closed — bloqueio de letra de gravação não verificada (2026-12-08)
- Inspeção do código encontrou uma rota de risco concreta em `LyricsPreviewService.CheckAsync`: `FindEquivalentSavedVideo` podia retornar a ficha/cues de outro VideoId como `Availability.Library`, com base em título/canal, e armazenar esse resultado sob o VideoId consultado. Isso é compatível com o sintoma relatado (músicas diferentes), embora o log fornecido não prove sozinho que essa rota específica foi a causa da letra exibida.
- Alteração aplicada nesta branch: equivalência de outra gravação permanece somente como candidata/log para revisão; não retorna mais a ficha salva como letra do destino.
- Alteração aplicada em `MainWindow.xaml.cs`: cues sincronizados do catálogo LRCLIB não são enviados automaticamente à projeção enquanto `SourceVideoId` não comprovar identidade exata com o vídeo atual. O resultado permanece candidato; a projeção automática é bloqueada.
- Comportamento intencional temporário: pode tocar vídeo sem letra automática quando a gravação não está validada. É preferível não projetar do que projetar letra de música diferente. A próxima implementação deve substituir este bloqueio por validação acústica forte e não por fuzzy title matching.
- Principal: serviço commit `4bbdd54c1c74b34b38a24ee2a06f0a366db224b7`; MainWindow commit `e316f94ddd9474a96a4bedcf30eafc214f777d59`.
- Equipe: serviço commit `d8f85da671bf1a0b8ad386e863f4b3eec343e623`; MainWindow commit `3a95a7bc66fe7227f57d722484156ee159b3cd8a`.
- CI e compilação destas alterações ainda pendentes de confirmação. Não considerar hotfix validado até CI verde e teste de regressão de letra de outra música.
- Não alterados: layouts, XAML, main, merge, Android/APK. Score oficial permanece 92/100.


## Diretriz do usuário — Plataforma IA modular e upgrades (2026-12-08)
- Usuário exige implementar, não apenas pesquisar, as melhores tecnologias internacionais e brasileiras aplicáveis ao Lyravoxen Windows, com experiência em português brasileiro e possibilidade de upgrade contínuo sem reconstruir o app.
- Botão de atualização deve pesquisar internet/upstream, exibir melhorias, changelog/versão, compatibilidade e licença; preparar upgrade verificado e oferecer rollback. Nunca ativar release sem hash/assinatura/licença/health check. Não executar scripts ou custom nodes arbitrários.
- Estúdio IA aprovado: rail lateral e workspace central amplo, com IA Musical, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações; prompt PT-BR, prévias, fila, progresso, cancelamento, histórico, logs, hardware/estado local e online.
- Imagem de preview criada em 2026-12-08 é conceito visual, não screenshot de build. Context search não recuperou screenshot original da aba; identificou o painel antigo `MainWindow.AiQuickPanel.cs` com pesquisa local, WebView2 e setup WhisperX.
- Novo código adicionado nas duas branches: `MainWindow.AiStudioWorkspace.cs` (shell e painéis); `AiEngineUpdateCatalogService.cs` (consulta GitHub releases/commits e download de release asset com allowlist HTTPS + SHA256 em staging). Entrada antiga encaminha para novo workspace.
- Estado honesto: pesquisa de versões e staging verificado estão implementados no serviço; ativação automática, assinatura TUF/Sigstore, rollback e adapters reais ComfyUI/Wan ainda pendentes. Não afirmar que motor já está instalado/atualizado.
- Fontes prioritárias e arquitetura detalhadas em `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, incluindo Singhouse/lyricsync, turbo-lyrics, sherpa-onnx, whisper.cpp, faster-whisper, MMS_FA, Qwen3-ASR/utasub, MOSS-Music, Chromaprint/AcoustID, MelBand/BS-RoFormer, Demucs, ComfyUI, Wan2.1, FFmpeg, ONNX Runtime, OpenVINO, TUF e Sigstore/Cosign.
- Plano de lotes S0-S7, M1-M9, C1-C6, P1-P4 e V1-V6. Estado, critérios e pendências no roadmap.
- Preservar Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`; não alterar main, não fazer merge, não tocar Android/APK. Validar CI/build em ambas. Score continua 92/100 até evidências reais.


## Complemento — tecnologias brasileiras PT-BR (2026-12-08)
- mVocalToolkit (Megageorgio) adicionado como candidato prioritário de adapter: API local, jobs com progresso/cancelamento, SOFA/HubertFA/TIFA, WFL-ASR/MCFL, mRefinerModel e catálogo dinâmico; MIT no código, engines/modelos com licenças separadas. https://github.com/Megageorgio/mVocalToolkit
- UltraStarKaraokeMaker (walterfr, Fortaleza-CE) avaliado para Windows e pipeline local; código MIT, mas MMS_FA padrão CC-BY-NC 4.0. Não redistribuir peso NC sem autorização; alternativa Whisper documentada. https://github.com/walterfr/UltraStarKaraokeMaker
- UFPAlign/FalaBrasil/UFPA adicionado como referência de fonemas/sílabas/palavras PT-BR; upstream Linux-only, portanto não instalar no Windows sem port próprio. https://github.com/falabrasil/ufpalign
- Team-BRAPA/DiffSinger é síntese vocal PT-BR, não sincronizador; fica para futuro módulo de criação, condicionado à licença de cada voz/modelo. https://github.com/Team-BRAPA/BRAPA-DiffSinger
- Catálogo de atualização recebeu mVocalToolkit, USKMaker e UFPAlign nas duas branches.


## Qwen3-ASR prioritizado (2026-12-08)
- QwenLM/Qwen3-ASR adicionado ao catálogo. O upstream declara ASR de fala/música/canto e Portuguese; Qwen3-ForcedAligner-0.6B declara timestamps de texto-áudio em 11 idiomas, incluindo Portuguese; pesos do aligner Apache-2.0 (1,84 GB). Candidato prioritário, não validado ainda para canto PT-BR ao vivo. Streaming vLLM não entrega timestamps; usar batch + aligner no pré-processamento. Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B.


## Implementação adicional — diagnóstico local de geração (2026-12-08)
- Criado `Services/ComfyUiLocalService.cs`: verifica somente ComfyUI em loopback `127.0.0.1:8188/system_stats`, coleta Python/PyTorch/dispositivo/VRAM e, para Wan, inspeciona `/object_info` em busca de nós Wan/HunyuanVideo. Não chama workflows nem executa nodes.
- Painéis Imagens e Vídeos agora executam diagnóstico real do backend local. Geração permanece bloqueada até workflow allowlisted, modelo, compatibilidade, licença e execução real serem integrados.
- Painel Atualizações permite selecionar release e baixar artefato apenas quando existe digest SHA-256 publicado, para pasta EngineStaging. O download usa timeout de até 30 minutos e não ativa/executa o arquivo. Instalação/rollback/TUF continuam pendentes.
- Os lotes S0, S1, S2 e parte de S3 estão em implementação; build/CI das últimas alterações ainda pendentes.


## Integração de geração de imagem via ComfyUI (2026-12-08)
- `ComfyUiLocalService` agora consulta a API local em loopback, lista checkpoints instalados e cria workflow controlado com nós padrão (CheckpointLoaderSimple, CLIPTextEncode, EmptyLatentImage, KSampler, VAEDecode, SaveImage), enviando a solicitação a `POST /prompt` e devolvendo o prompt_id.
- Painel Imagens usa a integração real: verifica ComfyUI, lista checkpoints e envia prompt para fila local. Não executa custom nodes/workflows arbitrários. O resultado é gravado na pasta de saída configurada no ComfyUI; o painel informa o ID da tarefa.
- Painel Vídeos faz diagnóstico ComfyUI e procura nós Wan/HunyuanVideo; a geração Wan permanece bloqueada até workflow validado e modelos compatíveis.
- A execução depende de ComfyUI instalado/ativo, checkpoint instalado, GPU/VRAM suficiente e modelos/licenças aceitos pelo usuário. Nenhum modelo é instalado silenciosamente.
- Este é um avanço funcional inicial do Estúdio IA; atualização de motores, adapters Qwen/mVocalToolkit e geração Wan seguem nos próximos lotes.


## Atualização do catálogo — Hugging Face (2026-12-08)
- O botão Atualizações agora consulta também metadados de snapshots no Hugging Face para Qwen3-ASR 0.6B, Qwen3-ForcedAligner 0.6B, MOSS-Music 8B Instruct e wav2vec2 XLSR português, além dos releases/commits GitHub.
- Exibe SHA curto, data, número de arquivos e licença do model card quando disponível. Ainda não baixa esses pesos: o próximo lote deve verificar LFS SHA-256 por arquivo, tamanho, licença, arquitetura e runtime antes de permitir staging/ativação.


## Geração de vídeo Wan 2.1 conectada (2026-12-08)
- Painel Vídeos agora envia workflow nativo Wan 2.1 1.3B para ComfyUI local, com prompt PT-BR, modelo UNET `wan2.1_t2v_1.3B_fp16.safetensors`, text encoder UMT5 e VAE oficial; resolução inicial 832x480, 33 frames a 16 FPS (clipe curto). Requer nós core do ComfyUI e os três modelos já instalados.
- Serviço valida presença dos nós e dos arquivos de modelo antes de enviar `POST /prompt`; não instala pesos automaticamente nem executa custom nodes. Falhas de hardware/modelo são apresentadas sem declarar geração concluída.
- Painel Imagens já envia workflow padrão de texto para imagem via ComfyUI com checkpoint selecionado.
- Catálogo agora acompanha também `Comfy-Org/workflow_templates` e o snapshot `Comfy-Org/Wan_2.1_ComfyUI_repackaged` no Hugging Face para acompanhar atualizações de workflow/modelo.
- Fontes oficiais: workflow Wan 2.1 T2V do ComfyUI (https://comfy.org/workflows/text_to_video_wan/), templates (https://github.com/Comfy-Org/workflow_templates), modelos (https://huggingface.co/Comfy-Org/Wan_2.1_ComfyUI_repackaged).


## Correção de origem de modelo (2026-12-08)
- MOSS-Music 8B Instruct usa o ID oficial Hugging Face `OpenMOSS-Team/MOSS-Music-8B-Instruct` (não `OpenMOSS/...`). Model card declara Apache-2.0 e o snapshot é cerca de 18,1 GB; exigir hardware dedicado/VRAM e não selecionar como motor padrão para PCs Intel antigos.
- Fonte primária: https://huggingface.co/OpenMOSS-Team/MOSS-Music-8B-Instruct


## Diagnóstico de hardware no Estúdio IA (2026-12-08)
- Criado `HardwareCapabilityService`: arquitetura, identificador de CPU, processadores lógicos, memória disponível ao runtime e flags AVX/AVX2/FMA. Painel Motores mostra perfil indicativo Leve/Equilibrado e ajuda a evitar selecionar engine incompatível com CPUs antigas.
- GPU/VRAM é consultada separadamente no diagnóstico ComfyUI; a recomendação de CPU não substitui benchmark nem medição de VRAM.


## mVocalToolkit API local integrada (2026-12-08)
- Criado `Services/MVocalToolkitClient.cs`: cliente HTTP restrito a loopback `127.0.0.1:8765`, consulta `/health` e `/languages?task=align`, identifica modelos anunciados para Portuguese, e implementa contratos de envio `POST /align`, consulta `GET /jobs/{id}` e cancelamento `POST /jobs/{id}/cancel`.
- Painel Motores ganhou botão para verificar o serviço local, versão, GPU e modelos de Portuguese. O adaptador não inicia alinhamento sem áudio local, letra e model ID explícitos.
- Próximo lote: integração do resultado de alinhamento com cues do Lyravoxen, conversão TextGrid/JSON para timeline e gate de confiança. Só usar se o catálogo tiver modelo compatível com PT-BR e o benchmark de canto passar.
- O mVocalToolkit upstream instala via `uv tool install git+https://github.com/Megageorgio/mVocalToolkit`, serve em 127.0.0.1:8765 e oferece jobs com progresso/cancelamento. Para controle do Lyravoxen, iniciar com `mvt serve --no-update` ou `MVT_NO_UPDATE=1` para evitar atualização autônoma não supervisionada; atualizações passam pelo catálogo do app. Código MIT, engines/modelos com licenças próprias.
- API primária: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md


## Paridade visual Principal/Equipe do Estúdio IA (2026-12-08)
- Principal mantém rail de ferramentas IA à esquerda; Equipe mantém rail à direita, alinhado à navegação principal da variante. Workspace central permanece amplo em ambas; não trocar posição dos botões principais.


## Bancada de teste mVocalToolkit no Estúdio IA (2026-12-08)
- Aba IA Musical recebeu bancada isolada: consultar modelos Portuguese, selecionar áudio local, colar letra, escolher modelo, solicitar alinhamento, consultar estado do job e cancelar.
- Primeiro uso de modelo não instalado exige confirmação, pois o mVocalToolkit pode baixar pesos sob demanda. O cliente só usa loopback local.
- Resultado do mVocalToolkit NÃO é importado automaticamente para a projeção; permanece teste isolado até parser/conversor de saída, validação lexical/acústica, revisão e testes PT-BR. Não conectar ao Ao Vivo antes disso.


## Precisão de escopo Qwen3 (correção técnica 2026-12-08)
- Qwen3-ASR-0.6B/1.7B é candidato forte para transcrição de voz cantada e músicas com acompanhamento; upstream declara Portuguese entre 52 idiomas/dialetos e apresenta benchmarks de canto (M4Singer, MIR-1k-vocal, Opencpop, Popcs). Isso não comprova acurácia em louvor PT-BR; precisa benchmark brasileiro.
- Qwen3-ForcedAligner-0.6B alinha pares texto-fala em 11 idiomas incluindo Portuguese. O upstream o descreve como forced alignment de speech, não como alinhador comprovado de canto. Portanto, não presumir que ele fornece timestamps precisos para música; avaliar em bancada e preferir alinhadores treinados para canto (TIFA/HubertFA/SOFA/turbo-lyrics/Singhouse) para a etapa temporal.
- O catálogo HF agora acompanha os checkpoints Transformers atuais `Qwen/Qwen3-ASR-0.6B-hf` e `Qwen/Qwen3-ForcedAligner-0.6B-hf`.
- Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf.


## ESTADO DE RETOMADA — Estúdio IA modular, motores e bancada de alinhamento (2026-12-08)
- Branch Principal: `feature/ai-sync-original-left`; Equipe: `feature/ai-sync-equipe-right`. main/Android/APK intocados; sem merge.
- Novo workspace `MainWindow.AiStudioWorkspace.cs`: rail lateral, pesquisa integrada, IA Musical, Imagens, Vídeos, Projetos, Motores e Atualizações. Principal rail à esquerda; Equipe rail à direita.
- Pesquisa: WebView2, busca geral/música-letras/Bíblia, endereço, voltar/avançar/atualizar.
- IA Musical: modos Offline/Híbrido/Online preservados; preparação WhisperX preservada; pesquisa local; bancada experimental mVocalToolkit com seleção de áudio, letra, modelo Portuguese, envio POST /align, consulta/cancelamento de job. O resultado mVocalToolkit NÃO entra na projeção ao vivo ainda.
- Motores: HardwareCapabilityService (AVX/AVX2/FMA, arquitetura, processadores lógicos e memória); ComfyUI local; mVocalToolkit local.
- Imagens: ComfyUI local, lista checkpoint e envia workflow texto-para-imagem via /prompt.
- Vídeos: workflow Wan 2.1 1.3B nativo no ComfyUI, 832x480, 33 quadros/16 FPS; verifica nós e arquivos de modelo antes de enviar. Requer os pesos já instalados. Animações avançadas ainda pendentes.
- Atualizações: catálogo GitHub (releases/commits) + Hugging Face (snapshots de modelos); cache de 15 min; download staging de release GitHub somente com HTTPS permitido + SHA-256 publicado; não executa/ativa arquivo. Download HF, TUF/Sigstore, ativação atômica e rollback continuam pendentes.
- Tecnologias pesquisadas e registradas: mVocalToolkit, Qwen3-ASR (ASR de canto; não confundir com Qwen3 ForcedAligner, que é alinhador de speech), Singhouse/lyricsync, turbo-lyrics, WhisperX/wav2vec2, sherpa-onnx, whisper.cpp, UFPAlign/FalaBrasil, UltraStarKaraokeMaker, Chromaprint, RoFormer, Demucs, MOSS-Music, ComfyUI, Wan 2.1, TUF e Sigstore.
- Código recente Principal: mVocalToolkit workbench `ab7af9a6e17c3ed89a50420a1bb4454bbc83f344`; Qwen HF catalog `4d8e811b294048c8a4a7e447404f4b4a6381d029`; mVocalToolkit cancel overload `78906caf0d73ce2652041e1c9d5215b647e265ed`.
- Código recente Equipe: mVocalToolkit workbench `41afef22cf725d7620d9504d0aa3e26fe6eadeff`; Qwen HF catalog `a37da9ec7c6a6c56fc4d5430378a5925f2fedf1b`; mVocalToolkit cancel overload `83506af50755cd34b56dc8fd4369cb9b37595e4b`.
- CI atual Principal #2924 Run 47986666223; Equipe #2925 Run 47986674333. Ambos em execução/na fila na última consulta. CIs anteriores foram canceladas por novos commits; não declarar build validado.
- Docs: `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` atualizados nas duas branches.
- Score funcional oficial permanece 92/100; não recalcular sem checklist ponderado e testes.

### Próximas ações obrigatórias
1. Aguardar e auditar CI #2924/#2925; corrigir build/compilação e help/layout parity se falhar.
2. Validar ComfyUI imagem e Wan 2.1 em máquina com modelos reais; verificar fila, outputs, erros e prévia.
3. Verificar se mVocalToolkit anuncia modelos Portuguese; testar canto PT-BR e converter TextGrid/JSON/labels para cues com confiança, sem ativar projeção.
4. Integrar Qwen3-ASR como transcrição/segunda opinião para canto; avaliar Qwen ForcedAligner apenas como speech até benchmark de canto provar o contrário.
5. Implementar fingerprint acústico e gate de identidade antes da letra; manter fail-closed.
6. Implementar TUF/Sigstore, download HF snapshot com hash por arquivo, instalação isolada, health-check, promoção e rollback.
7. Persistir fila/projetos, preview real de imagem/vídeo e workflows de animação.
8. Testar CPU AVX2 e sem AVX2, Intel i5/Xeon, RAM/GPU e Windows 10/11.


## Correção e ampliação do contrato mVocalToolkit (2026-12-08)
- O cliente foi ajustado conforme a API oficial: `POST /align` recebe `input.items`, `model`, `language` e `output.formats=[htk,textgrid,json]` com `return_labels=true`; jobs terminam com estado `done` (além de failed/cancelled), não `completed`.
- Consulta de job usa long-poll curto `GET /jobs/{id}?wait=1` e expõe etapa/progresso no Estúdio IA. Cancelamento usa `POST /jobs/{id}/cancel`.
- Fonte de contrato consultada: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md (base 127.0.0.1:8765; idiomas/modelos, payload, formatos, jobs e estados documentados).


## Última atualização de continuidade — 2026-12-08
- mVocalToolkit payload corrigido conforme API oficial: service `bfb598e0ee686a6f0f50e8af889e84f8526db1a9`; progresso/job status `29a018e95bce5d8763101f3f4f36d632b3bc8ae9`; UI `68c7b420e437053b66f35a289cf9f0b9cfe8113b` e progresso `d8db7e50b9e0bfa1cfc6695200423490116c78eb`.
- CI Equipe #2933 Run 47986997002 — em execução na última consulta.


## RETOMADA IMEDIATA — CI #2934 → A0 → B (2026-12-08)
- Registro obrigatório pré-correção gravado na MEMORIA_CONTINUA.md, commit `81957fad4f2974a2f25148a0ac22fc3a649d5390`.
- Run #2934 `47988821431`, SHA compilado `ee950f379231af9c01bbb954b03b3dc69845f7b3`: cloud-worker-tests SUCCESS; build FAILURE; sem artefatos.
- Causa confirmada nos logs: ambiguidades WPF/WinForms em Orientation/OpenFileDialog e seis referências HorizontalAlignment.Left; imports System.IO ausentes nos serviços AiEngineUpdateCatalogService, ComfyUiLocalService e MVocalToolkitClient.
- A0 em preparação, ainda sem alteração de código: aliases explícitos `Orientation = System.Windows.Controls.Orientation`, `OpenFileDialog = Microsoft.Win32.OpenFileDialog`; qualificar `System.Windows.HorizontalAlignment.Left`; adicionar `using System.IO;` nos três serviços.
- Branch exclusiva desta correção: `feature/ai-sync-equipe-right`. Não tocar main, Principal, Android/APK/DeX nem alterar a posição do rail direito.
- Próximo passo: implementar o diff mínimo, disparar uma CI e esperar resultado terminal no SHA exato; não empilhar commits enquanto build útil estiver em execução. Depois de build verde, continuar B: converter o resultado real mVocalToolkit para timeline em área experimental, com parser e gate de confiança; ainda não conectar à projeção até validação lexical/acústica.
- Progresso musical oficial continua 92/100; nenhuma pontuação nova sem corpus real, anotações independentes e aceite físico.


## RETOMADA EXATA — CI #2939 após A0 adicional (2026-12-08)
- Branch: `feature/ai-sync-equipe-right`.
- Run #2938 `47993036782`, SHA `f619bbe960976dc6ba99672467dcb2ab79c57a6e`: cloud-worker-tests SUCCESS completo; build FAILURE apenas por cinco CS0176 remanescentes em `MainWindow.AiStudioWorkspace.cs` linhas 554,570,584,595,651. Sem artefatos.
- Correção commitada: `f20e556589672b9a0350632c6cd095d04f78aba4` (qualifica as cinco propriedades como `System.Windows.HorizontalAlignment.Left`).
- CI exata #2939 Run `47994097925`: última leitura, cloud-worker-tests em progresso; build depende dessa etapa. Consultar run/jobs pelo SHA exato antes de qualquer nova alteração. Não empilhar commits: workflow tem cancel-in-progress por branch.
- Todos os testes cloud até #2939 já passaram até C# static checks, AI parity, assets, WhisperX evaluator e Worker; Playwright Chromium já instalado. Formulário público estava em execução na última leitura.
- Se #2939 passar: auditar artefatos e teste de timeline; depois portar A0 seletivamente para `feature/ai-sync-original-left`, uma alteração por vez e aguardar CI. Se falhar: buscar logs do job build e corrigir exclusivamente os erros reais.
- Próximo lote B: integrar resultado real mVocalToolkit. Contrato upstream confirmado: `JobInfo.result.items[].label.tiers` com intervalos start/end/text/confidence e arquivos em `files`; status terminal `done`, não `completed`. O cliente já envia `input.items`, model/language/output e consulta /jobs/{id}?wait=1; UI ainda não converte resultado para timeline, não importa automaticamente. Criar parser/validador + preview isolado/NeedsReview; sem projeção automática.
- Progresso musical continua 92/100. Três gravações autorizadas com anotações independentes e aceite físico Windows/Holyrics ainda faltam.
- Preservar layout Equipe azul/rail direito; não tocar main, Android/APK/DeX, nem variante Principal nesta etapa.


## Auditoria de compatibilidade PT-BR — catálogo mVocalToolkit e alinhadores locais (2026-12-08)
- Catálogo oficial `Megageorgio/mVocalToolkit-catalog`, commit/blob `62833fcc040693d5cd3461ad6b4765f1698817c5`, contém 57 modelos. A inspeção de todos os engines `sofa`, `hubertfa`, `tifa` não encontrou modelo com idioma `pt`. Os itens portugueses (IDs 45–53) são WFL-ASR/MCFL de segmentação fonética, não alinhadores cantados por palavra. Portanto, mVocalToolkit pode estar instalado e anunciar Portuguese para outras tarefas, mas o catálogo público atual não oferece alinhador SOFA/HubertFA/TIFA PT-BR pronto. Não habilitar Align para pt só porque existe modelo de segmentação.
- `falabrasil/ufpalign` é alinhador fonético para Português Brasileiro (Kaldi), MIT, gera TextGrid multinível (fonemas, sílabas, palavras, transcrição fonética e ortográfica), mas o upstream declara Linux-only e requer Kaldi/Praat. É uma referência brasileira relevante e possível serviço isolado futuro; não é drop-in Windows nem default do app.
- `LoggeL/turbo-lyrics` é o candidato mais forte para benchmark sombra: alinhamento de letra conhecida sobre vocal stem, CTC/Viterbi, VAD e gate de qualidade; registra checkpoint Portuguese `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; código MIT e README declara checkpoints CTC registrados Apache-2.0. Fornece palavras com start/end/score, não exige Whisper para referência conhecida, usa CPU e reporta benchmarks de terceiros em Intel/AMD/Apple recentes. Dependências principais: PyTorch >=2.3, Transformers >=4.40, faster-whisper, soxr, NumPy; README declara primeiro download de aproximadamente 2 GB. O projeto classifica Linux/macOS e CI testa Ubuntu/macOS, não Windows; portanto Windows 10/11, CPU AVX2 e Xeon/i5 precisam smoke test dedicado antes de qualquer distribuição. Não assumir performance/precisão PT-BR cantado com base no benchmark alemão.
- `singhouse/lyricsync` tem biblioteca separada dual MIT/AGPL-3.0-only; a implementação documentada usa modelos CTC ingleses (HuBERT/wav2vec2) e não prova suporte PT-BR. Pode-se estudar conceitos de filler states, Viterbi e fusão; não copiar componentes AGPL para o Lyravoxen sem decisão formal. O app Singhouse é AGPL-3.0.
- Plano recomendado: adaptar turbo-lyrics como engine opcional/isolado (venv separado, CPU, cache e cancelamento) e testar primeiro em modo shadow sobre três gravações cantadas PT-BR autorizadas; manter WhisperX como baseline. Comparar erro mediano/P95, cobertura, omissões/extras, repetições, deriva, RTF, RAM e CPU em Windows real. Só promover se passar gate humano e de hardware. mVocalToolkit fica como catálogo multi-engine e alinhador alternativo onde haja modelo compatível; UFPAlign é rota brasileira de laboratório Linux.
- Nenhum resultado externo substitui corpus próprio, não há evidência ainda de desempenho em louvor PT-BR nem de compatibilidade Windows de turbo-lyrics. Score musical permanece 92/100.
Fontes primárias: https://github.com/Megageorgio/mVocalToolkit-catalog/blob/main/catalog.json ; https://github.com/falabrasil/ufpalign ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse/tree/main/lyricsync .


## CI #2939 — A0 Equipe aprovado e pacote completo (2026-12-08)
- Run #2939 / `47994097925`, código SHA `f20e556589672b9a0350632c6cd095d04f78aba4`: COMPLETED / SUCCESS. Cloud-worker-tests e build Windows passaram. As cinco referências HorizontalAlignment remanescentes foram qualificadas; Restore, Rust/native, publish, asset integrity, cue timeline, portable e installer concluídos.
- Artefatos: Windows x64 ID `16138951151`, 88,074,840 bytes, SHA256 `5b2e805b18a0c13252831e9131dab7640f304f85db9f93c275e1f9cee0b993c7`; portable ID `16138199127`, 88,073,568 bytes, SHA256 `8fb786968905ed2de57e85f9083e9049f98714168abfe6e1e4b6b46260ee69be`; installer ID `16137184474`, 62,593,560 bytes, SHA256 `1a64715de793c68469c1dfbd5fbbd1e9ecfd542cdc4bab2718f0363a230bbe09`. Artefatos expiraram em 2027-03-08, se não removidos antes.
- Isso valida build/empacotamento da variante Equipe, não teste físico de instalação/projeção. Layout azul/rail direito preservado por escopo; ainda exige execução real em Windows 10/11 e teste Holyrics.
- Variante Principal: correção A0 commit `e55938ee6ea808925009e66e2e7054c7eed4d37e`; CI #2940 / run `47994444240` com cloud-worker-tests SUCCESS e build Windows ainda em execução na última leitura (Rust native em andamento). Não marcar Principal aprovada até run terminal e três artefatos.

## Protocolo obrigatório de retomada dinâmica — última compilação enviada pelo usuário
- Quando o usuário iniciar a próxima conversa com a última compilação/log/comando, não assumir que o texto é o HEAD atual. Consultar GitHub Actions para ambas as branches oficiais e localizar o run mais recente por branch e seu `head_sha`; validar run/jobs/status/conclusion, logs do job build e lista de artifacts.
- Ler antes de editar: `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e este comando.
- Retomar a partir do SHA mais novo verificado, preservar lotes e resultados já aprovados; não repetir build aprovado sem mudança de código, não usar build de uma branch como prova da outra. Workflow tem `cancel-in-progress: true` por branch: não empilhar push de código enquanto CI estiver ativa.
- Ordem imediata: confirmar #2940 Principal; se verde, comparar/validar paridade de A0 e seguir lote B com engine PT-BR especializada; se falhar, corrigir somente erros reais do log.
- Lote B recomendado após A0 nas duas variantes: turbo-lyrics como engine opcional isolado, CPU, referência de letra conhecida sobre vocal stem, modo sombra, gate de qualidade, parser WhisperX-compatible e preview NeedsReview; manter WhisperX baseline e mVocalToolkit apenas para modelos realmente compatíveis. Testar Windows antes de distribuir; upstream turbo-lyrics não possui CI Windows.
- Restrições: não tocar `main`, não merge, não alterar Android/APK/DeX, não reverter layout aprovado. Principal = rail esquerdo; Equipe = rail direito. Paridade funcional com portagem seletiva, não copiar XAML.
- Score musical permanece 92/100 até corpus real com três gravações cantadas PT-BR autorizadas, duas anotações independentes e adjudicação por gravação, duas execuções por gravação e aceite físico Windows/Holyrics. Não inventar percentual.

### Comando curto para iniciar a próxima conversa
CONTINUE LYRAVOXEN WINDOWS IA EXATAMENTE DO GITHUB. BUSQUE A ÚLTIMA COMPILAÇÃO DE CADA BRANCH OFICIAL (feature/ai-sync-equipe-right e feature/ai-sync-original-left), IDENTIFIQUE SHA/RUN/STATUS/LOGS/ARTEFATOS E LEIA TODOS OS DOCUMENTOS DE CONTINUIDADE LISTADOS ACIMA. NÃO RECOMECE, NÃO REPITA BUILDS APROVADOS, NÃO TOQUE main/Android/APK/DeX E NÃO ALTERE OS DOIS LAYOUTS. CONCLUA A VALIDAÇÃO A0 NAS DUAS VARIANTES E AVANCE O MÁXIMO DE LOTES REAIS POSSÍVEL, PRIORIZANDO TURBO-LYRICS PT-BR EM MODO SOMBRA, TESTES WINDOWS/CPU, VALIDAÇÃO LEXICAL/ACÚSTICA E REVISÃO HUMANA. ATUALIZE MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md E ROADMAPS APÓS CADA MARCO. MANTENHA O SCORE 92/100 ATÉ EVIDÊNCIA REAL.


## Lote B1 — parser turbo-lyrics e suíte offline (2026-12-08)
- Commit de parser/tests: `c631db35493f1ab1a05deb059c8ea04ed7cceedf`. Primeiro run #2941 falhou somente porque a fixture WAV tentou gravar antes de criar a pasta temporária; não era falha do parser. Correção no commit `9debadddbadb1b4bd36d005572fd927e41fd3ed6` moveu `Directory.CreateDirectory(root)` para antes dos testes.
- CI #2942 / run `47995282775`, SHA `9debadddbadb1b4bd36d005572fd927e41fd3ed6`: cloud-worker-tests COMPLETED/SUCCESS. OfflineTests e C# static checks passaram, incluindo novos testes B1: gate, áudio idêntico, letra/acentos, repetição de refrão, score CTC separado de Confidence lexical, intervalo fora da duração e sobreposição. AI parity, worker, formulário e controle remoto móvel também passaram. Build Windows estava queued na última consulta; aguardar resultado terminal e artefatos.
- Parser `TurboLyricsAlignmentParser.cs` produz candidato não destrutivo, preserva ordem/repetições e marca `NeedsReview=true` sempre. Só considera elegível se gate, sequência lexical, identidade do áudio e timeline forem válidos. Não conecta nem aplica timeline.
- Próximo lote B2: serviço local isolado turbo-lyrics v0.1.0, commit upstream `6b5229ff22b2fb6b2d8b35b542c282f034aff8f2`, com Python 3.11, CPU, modelo wav2vec2 português já baixado pelo WhisperX em `WhisperXModels` (reutilizar, não duplicar 1.26 GB), cache offline e execução via EngineExecutorContract sem shell. O modelo é de ASR de fala/Common Voice, não treinado em canto; precisa teste real. Preferir vocal stem WAV; resultado permanece shadow/NeedsReview.
- Criar smoke workflow Windows para validar import/dependências e carregar modelo local em CPU, pois upstream turbo-lyrics CI oficial testa Linux/macOS e não declara Windows. Não assumir compatibilidade Windows até esse teste.
- Score permanece 92/100; parser sintético não acrescenta pontos de precisão acústica.


## Lote B2 — runner turbo-lyrics isolado e smoke Windows (2026-12-08)
- Commit de serviço/runner: `cce03748058beff52ab23998567172277008b5cd`. Adicionou `TurboLyricsLocalService.cs`, ambiente venv separado, instalação de turbo-lyrics v0.1.0 por commit upstream imutável, reuso do snapshot WhisperX PT-BR, fingerprint SHA-256 do snapshot, smoke de carregamento FP32 CPU, executor sem shell com timeout/cancelamento e parser de resultado em preview. Adicionou workflow dedicado `.github/workflows/turbo-lyrics-windows-compat.yml`.
- Windows compat run `47996230186` no SHA `cce03748058beff52ab23998567172277008b5cd`: COMPLETED/SUCCESS. Python 3.11.9, PyTorch 2.15.0+cpu, turbo-lyrics 0.1.0, Transformers 4.57.6; baixou checkpoint PT-BR pinned e carregou modelo CTC em CPU com FP32; log contém `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`. Isso comprova instalação e load no Windows, não inferência em canto.
- Build Windows #2944/run `47996230099` falhou antes do build porque OfflineTests compilou a classe real WhisperXSetupService junto com o shim `WhisperXContractTestShims.cs`. Correção commit `481fe4204c8b0811d2371c9f7aaf95f3a9b1e935`: removeu o Compile Include duplicado e ampliou o shim com DataRoot/IsPrepared. CI #2945/run `47996357112`: OfflineTests, C# static checks, AI parity, assets, WhisperX, Worker e formulário público passaram; página remota móvel em execução na última consulta, build ainda pendente.
- Auditoria adicional do upstream `turbo-lyrics/audio.py`: decode usa `subprocess.run(["ffmpeg", ...])` e requer ffmpeg disponível em PATH. O worker atual ainda precisa ler `DataRoot/ffmpeg.path`, validar o executável e prefixar sua pasta ao PATH herdado antes de executar. Não declarar fluxo áudio completo até corrigir e testar decode.
- Próxima etapa: (1) aguardar #2945 terminal; (2) corrigir PATH FFmpeg no worker; (3) fortalecer workflow Windows com teste de criação de venv a partir do Python já em venv e decode WAV via ffmpeg; (4) integrar controles de preparar/selecionar vocal stem/alinhamento/preview na área IA Musical, sem aplicação automática; (5) portar seletivamente para Principal e aguardar CI independente.
- O alinhador requer vocal stem WAV e letra conhecida; checkpoint é treinado em fala Common Voice, não canto. Resultado deve continuar shadow/NeedsReview. Progresso oficial 92/100.


## Retomada #2950 — novo ciclo de lotes J0–J11 (2026-12-08)
- Pedido do usuário: gerar novos lotes, loops de execução finitos no limite seguro, registrar toda mudança na Ajuda e no controle remoto, preservar tudo que funciona e extrair máximo da sessão; próxima conversa será iniciada pelo usuário enviando nova compilação, que deve ser descoberta automaticamente no GitHub.
- Ponto de partida confirmado nesta sessão: Equipe HEAD `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; Windows build #2950 / run `47998947125` SUCCESS no SHA `1ef138fb87edc9ffb5975865c69ba8d89b19437a`.
- Jobs #2950: `cloud-worker-tests` SUCCESS; `build` SUCCESS. Artefatos: Windows x64 `16140602747` (88,101,850 bytes), Portable `16140327309` (88,101,025 bytes), Installer `16140756030` (62,617,484 bytes), expiração `2027-03-08`.
- Mudança #2950: separa confiança lexical de score acústico/alinhamento; `Confidence` agora descreve match lexical exato e `AlignmentScore` recebe score do mVocalToolkit. Métrica acústica calibrada ainda não está provada.
- Lacunas: Principal precisa ser consultada/validada no HEAD correspondente; falta evidência B2 real (3 gravações PT-BR, 2 anotadores, adjudicação, 2 execuções/áudio) e teste físico Windows/Holyrics; engine musical fica 92/100.
- Novos lotes adicionados no plano mestre: J0 estado/release; J1 separação lexical/acústica; J2 catálogo/capabilities mVocalToolkit; J3 benchmark shadow; J4 relógio/timeline/1s; J5 orquestrador/entry points; J6 paridade Controle Remoto + Ajuda; J7 harness acústico in-app; J8 upgrades seguros; J9 IA multimídia; J10 build/artefatos das duas variantes; J11 fechamento/retomada.
- A política de release exige Principal e Equipe, instalável e portable. #2950 valida apenas Equipe e não encerra o pacote duplo.
- O workflow atual cancela runs anteriores na mesma branch (`cancel-in-progress: true`) e ignora exclusivamente Markdown no trigger push; novos commits funcionais devem ser serializados, não disparar pushes concorrentes.
- A ausência de `docs/ANDROID_COMPLETION_ROADMAP.md` e `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md` foi confirmada nesta branch. Registrar lacuna; não inventar nem misturar roadmap Android.
- Nenhum código/feature foi alterado neste marco; é atualização documental do plano e estado, sem build novo. Próxima ação: conferir Principal e selecionar J1/J2 após J0.


## Auditoria dinâmica da Principal após #2950 — 2026-12-08
- Branch Principal `feature/ai-sync-original-left` HEAD `27cc39e828ddf45bfb97270053e9d8a3314cec9a`.
- Run `48000109646` (workflow compatibilidade Windows CPU) iniciou no SHA exato e, na última consulta, job `windows-cpu-model-load` estava `in_progress`; nenhum artefato listado.
- Windows build #2951 / run `48000109735` iniciou no mesmo SHA; job `cloud-worker-tests` estava `in_progress`; nenhum artefato listado. Não declarar build Principal aprovado até terminal SUCCESS e artefatos correspondentes.
- As duas execuções têm workflows diferentes e permanecem concorrentes; não disparar novo push nem rerun enquanto estiverem ativas.
- Arquivos de continuidade verificados na Principal: AGENTS, RETOMADA_ATUAL, MEMORIA_CONTINUA, AI_LYRICS_SYNC_ENGINE_PROGRESS, AI_PLATFORM_AND_UPGRADE_ROADMAP, AI_SINGING_ALIGNMENT_TECH_RESEARCH, AI_STUDIO_PREVIEW_SPEC, WHISPERX_PTBR_ACCEPTANCE_RUNBOOK, WINDOWS_LAYOUT_RELEASE_POLICY e comando de retomada existem. `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md` não foi encontrado na Principal; o plano existe e foi atualizado na Equipe. Antes de portar, fazer comparação e criação seletiva na Principal sem sobrescrever decisões históricas.
- Na Equipe, lotes J0–J11 foram registrados e verificados nos documentos do plano/retomada/memória/comando. A CI #2950 permanece SUCCESS e seus três artefatos estão publicados.
- Próxima ação: aguardar a conclusão dos dois runs Principal; inspecionar logs do primeiro job com falha se houver. Depois comparar mudanças #2950 e lotes J na Principal e planejar portagem seletiva, preservando o rail esquerdo e o layout existente.


## 08/12/2026 — retomada automática e pré-registro do lote J12

**Pedido do usuário:** executar o máximo de lotes reais por conversa, sem parar entre lotes para pedir confirmação de continuidade. A cada nova compilação enviada, recuperar dinamicamente as duas branches no GitHub e seguir do HEAD real. Não imprimir comando de retomada no chat; o registro operacional permanece nos arquivos deste repositório.

**Estado GitHub verificado nesta rodada**
- Principal HEAD de código: `27cc39e828ddf45bfb97270053e9d8a3314cec9a`; Windows build #2951 / run `48000109735`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` passaram; Help coverage, testes da página remota móvel, cue timeline, build Windows, portable e installer concluídos.
- Principal artefatos do run #2951: Windows x64 ID `16141033141` (88,075,515 bytes); portable ID `16141720170` (88,074,605 bytes); installer ID `16141500904` (62,595,068 bytes). Todos não expirados na consulta; expiração 2027-03-08.
- Principal workflow CPU compatibility #5 / run `48000109646`: COMPLETED/SUCCESS. Windows Python 3.11, venv aninhado, FFmpeg, instalação do turbo-lyrics fixado, checkpoint CTC PT-BR carregado em CPU, decodificação WAV e controle negativo de silêncio rejeitado.
- Equipe HEAD documental: `c86969ce51fb252206a3957a43f1c54d7d9513e3`; último código validado permanece `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; Windows build #2950 / run `47998947125`: COMPLETED/SUCCESS, jobs cloud e build aprovados.
- Equipe artefatos #2950: Windows x64 ID `16140602747` (88,101,850 bytes); portable ID `16140327309` (88,101,025 bytes); installer ID `16140756030` (62,617,484 bytes). Não expirados na consulta; expiração 2027-03-08.
- `TurboLyricsLocalService.cs`, `MVocalToolkitResultParser.cs` e workflow de compatibilidade são idênticos nas duas branches. Arquivos de UI, Ajuda, parser CTC e testes diferem intencionalmente/por histórico; preservar os dois layouts.
- O teste CPU Windows é evidência de carregamento do modelo e controle negativo, não prova de precisão em música cantada. Score musical permanece 92/100. Corpus PT-BR autorizado, duas anotações independentes por gravação, adjudicação e teste físico Windows/Holyrics continuam pendentes.

**Pré-registro J12 — instalação transacional do runtime Turbo-Lyrics**
- Pedido do usuário: continuar os lotes e gerar ações concretas no GitHub.
- Proposta técnica do agente: substituir a preparação destrutiva atual (`python -m venv --clear` diretamente sobre o ambiente final) por staging isolado, smoke-test antes da promoção, troca com rollback, manifesto atualizado por operação atômica e limpeza segura. Serializar preparação/upgrade e alinhamento para não trocar o ambiente enquanto há job ativo.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/TurboLyricsLocalService.cs`, novo helper de promoção transacional, `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`, `tests/Lyravoxen.OfflineTests/Program.cs`, Ajuda/F1 somente se a UX/estado observável mudar.
- Critério: falha no staging ou no manifesto deve preservar o runtime anterior; instalação nova deve só ser marcada verified após o smoke-test; cancelamento/timeout não pode deixar runtime parcial ativo; teste offline cobre promoção, rollback e staging inválido. Não alterar XAML/layout, player ou timeline ao vivo.
- Decisão: pré-registro autorizado pelo pedido amplo de execução contínua; detalhes de arquitetura permanecem proposta técnica até implementação e validação.
- Próximo: implementar primeiro em Equipe e Principal em commits separados; não fazer push enquanto CI da respectiva branch estiver ativa. Manter score 92/100.

**Protocolo de continuidade**
- Ao receber nova compilação, buscar os runs mais recentes de ambas as branches, conferir SHA/jobs/logs/artefatos e ler AGENTS/retomada/memória/roadmaps antes de editar.
- Não pedir que o usuário copie comandos. Não emitir comando de retomada ao final da conversa.
- Avançar lotes independentes até o limite operacional, sem loops infinitos, sem builds redundantes e sem comprometer layouts/funcionalidades aprovados.


## J12 — diagnóstico da primeira CI e correção de fixture (08/12/2026)
- Commit J12 inicial Equipe `cbf94bd25a33c02a6a591ccd82297fe93651ef60`, run Windows #2952 / `48001471213`: cloud-worker-tests FAILURE no teste offline; build foi skipped. Principal commit `d9d808e835833cfe2bfee3bad42092bd4d95152e`, run #2953 / `48001585959`: mesma falha no teste offline; build skipped.
- Causa confirmada no log: `AtomicRuntimePromotion.Promote` rejeitou o fixture porque os diretórios active e staging do teste estavam em pastas-pai diferentes. O runtime real cria ambos sob `TurboLyricsSetupService.Root`, portanto o helper exige mesma pasta-pai para garantir promoção no mesmo volume.
- Todos os grupos de testes offline executados antes do novo teste J12 passaram; a falha é específica do fixture recém-adicionado. Não declarar J12 aprovado.
- Correção pré-registrada: reorganizar os diretórios de sucesso e rollback do teste sob uma pasta-pai comum, mantendo o caso de staging ausente e o caso de falha na promoção do manifesto. Não remover a proteção do helper.
- Workflows CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006` continuam independentes (concurrency cancel-in-progress=false) e estavam em execução na última consulta; preservar e acompanhar.
- Após corrigir os fixtures, validar CI completa e CPU compatibility; atualizar este registro com os resultados terminais.


## Próximo lote proposto — J13 dependências reproduzíveis
- J12 está em validação CI nas duas branches após correção do fixture de staging; os testes offline avançaram além da etapa que havia falhado.
- Workflow CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006` concluíram SUCCESS. Os testes comprovam instalação/carregamento do checkpoint em Windows CPU e controle negativo; não comprovam precisão em canto.
- Próxima proposta: congelar versões reais de dependências Python, registrar snapshot/sha no manifesto e validar integridade/reparo offline. As versões devem ser extraídas dos logs atuais antes de codificar, não copiadas por suposição.
- Não iniciar J13 até J12 obter CI Windows SUCCESS nos dois SHAs e os artefatos correspondentes; preservar o estado em andamento.


## J12 — segunda causa identificada na CI Windows (08/12/2026)
- Correção dos fixtures confirmada: OfflineTests passou em ambas as branches nos runs #2954/#2955.
- Cloud-worker-tests COMPLETED/SUCCESS nos dois runs; Help coverage, testes de formulário e página remota móvel passaram.
- Build Windows #2954 Equipe / `48001844151` e #2955 Principal / `48001864311` falharam no compile por ausência de `using System.IO;` em `AtomicRuntimePromotion.cs` (`File`, `Directory`, `FileNotFoundException` não resolvidos). Causa localizada e limitada ao novo helper; não há evidência de regressão em layouts ou outras áreas.
- Próxima correção pré-registrada: adicionar imports explícitos `System.IO` e `System.Linq` ao helper (não depender de implicit usings do projeto WPF), repetir uma compilação por branch e validar artefatos. Manter warnings preexistentes fora do escopo.
- CPU compatibility Equipe #6 / `48001471192` e Principal #7 / `48001586006`: SUCCESS, com modelo CTC PT-BR carregado em CPU, FFmpeg/WAV decode e controle negativo de silêncio rejeitado.


## Próximo lote proposto — J14 recuperação de promoção interrompida
- Após J12/J13, cobrir quedas de processo/energia durante renomeações de runtime/manifesto. O mecanismo atual faz rollback para exceções capturadas no processo; J14 adicionará recuperação de pares `.rollback-<id>` após reinício.
- Preservar sempre a última cópia íntegra; não remover backup órfão sem validar runtime ativo e manifesto.
- Pré-condição: J12 CI aprovada nas duas variantes. Nenhum avanço de score musical por esse lote.


## Evidência concreta para J13 — Windows CPU compatibility #6/#7
Ambas as execuções (#6 Equipe e #7 Principal) usaram Python 3.11.9 x64 e pip 26.3, resolveram o mesmo conjunto:
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0
- faster-whisper 1.2.1; transformers 4.57.6; turbo-lyrics 0.1.0
- ctranslate2 4.9.2; onnxruntime 1.32.0; av 18.1.1
- huggingface-hub 0.36.2; tokenizers 0.22.2; safetensors 0.8.0
- protobuf 7.36.2; flatbuffers 25.12.19; fsspec 2026.9.0
- MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; setuptools 84.2.1
- certifi 2026.11.20; charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1
Esta lista é o conjunto observado nos logs dos dois runners, não uma alegação de hash/wheel lock ainda. J13 deve materializar lock exato, verificar disponibilidade dos wheels e capturar `pip freeze --all`/SHA no manifesto.


## J12 concluído — CI e artefatos aprovados (08/12/2026)
- Código J12 Equipe: `4a30f195fe827d5e2a77572f72f2f7964a9a9cd8`.
- Windows build #2956 / run `48002525685`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Equipe #2956:
  - Windows x64 ID `16140554635`, 88,104,097 bytes, SHA-256 `e5b016277f52d9470dd4e7a9e1d4620365c72b0b9569739fd04d4498a688e576`.
  - Portable ID `16141422809`, 88,102,683 bytes, SHA-256 `c0f7ad7e71824cf7deae80ed86107d94fc56debb783dac4512c9d2e91f794314`.
  - Installer ID `16141477885`, 62,616,757 bytes, SHA-256 `404674bfd0273d2868fb4983a6f761dbc430f8e47251bc15f3a991e32c779142`.
- CPU compatibility Equipe #6 / run `48001471192`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.



## J13 — implementação enviada e validação lock-specific em andamento (08/12/2026)
- Código J13 Equipe: `bdcf74827984f59ca7f1fafded803e61dd19c9bf`; adiciona lock Windows CPU exato, recurso embarcado, validação de versões, snapshot `pip freeze --all`, SHA-256 no manifesto schema 2 e detecção de lock/snapshot adulterados.
- Windows build #2958 / run `48005654506`: COMPLETED/SUCCESS, ambos os jobs aprovados. Artefatos:
  - Windows x64 ID `16144125026`, 88,107,552 bytes, SHA-256 `e5abeb2847e3a2a849130c2828ecc6a7b3e2591dea342613e3b931240b44f4d5`.
  - Portable ID `16143501542`, 88,105,361 bytes, SHA-256 `0c6f5ca49ee0d0e151ec148deeac4ed0c5ab7b21cac99d1c5fa1df1cb0349ba4`.
  - Installer ID `16143296648`, 62,618,072 bytes, SHA-256 `503d4768051c77c64d5ba2b2d7b6096f6bffccaf17f10a360169b199a4a4055c`.
- CPU compatibility #8 / run `48005654660`: SUCCESS, porém ainda executou o workflow antigo (dependências por faixa no Python global), portanto não valida o novo lock.
- Workflow CPU atualizado para consumir o lock no venv aninhado, validar todas as versões e carregar o modelo nesse mesmo ambiente. Commit de workflow: `79d59bc72b8bf5e93b2e592af50bf1b3b69bd317`.
- Execuções lock-specific atuais: Windows build #2960 / `48006521577` e CPU compatibility #10 / `48006521582`, ambas IN_PROGRESS na última consulta. Não marcar J13 concluído até ambas terminarem com sucesso e artefatos serem inspecionados.


## J13 — dependência ausente identificada no lock-specific Windows CPU #10
- CPU compatibility #10 / run `48006521582` falhou ao carregar CTC porque o lock não continha `typing-extensions==4.16.0`; logs mostram que huggingface-hub 0.36.2 e torch 2.15.0+cpu exigem esse pacote.
- A etapa de validação de versões imprimiu sucesso porque o lock omisso não era detectado; `pip check` imprimiu a dependência ausente, mas o PowerShell não propagou o código de saída do processo nativo antes de seguir para o modelo.
- Correção pré-registrada: incluir `typing-extensions==4.16.0` no lock, validar o pacote na lista e fazer cada chamada pip do workflow verificar `$LASTEXITCODE` imediatamente. Não confiar apenas em `$ErrorActionPreference` para comandos nativos.
- CPU compatibility Principal #11 / `48006545930` ainda estava em execução na última consulta; acompanhar seu resultado. Build Windows #2960 / `48006521577` também estava em andamento; não fazer novo push até terminar, pois a concorrência de build cancela execuções anteriores.
- J13 não está aprovado até lock + `pip check` + carga de modelo em venv aninhado passarem nas duas variantes.


## J13 — lock específico validado em Windows CPU (08/12/2026)
- CPU compatibility Equipe #12 / run `48007390931`: COMPLETED/SUCCESS usando venv aninhado e lock do repositório. Logs confirmam pip 26.3, todas as versões do lock incluindo `typing-extensions==4.16.0`, `WINDOWS_CPU_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`.
- CPU compatibility Principal #13 / run `48007473291`: COMPLETED/SUCCESS com os mesmos sinais de validação e mesmas versões.
- O PowerShell agora verifica `$LASTEXITCODE` após cada instalação e `pip check`; o teste offline também confirma que o lock contém `typing-extensions==4.16.0`.
- Gates CPU/lock J13 passaram nas duas variantes. Windows builds lock-specific #2962 / `48007390581` e #2963 / `48007473252` ainda estavam em execução na última consulta; aguardar sucesso e inspecionar os seis artefatos antes de fechar J13.


## J13 concluído — lock de dependências e proveniência validados (08/12/2026)
- Código final Equipe: `5fcee874ff5590dfae663269845b208715097de0`.
- CPU compatibility #12 / run `48007390931`: COMPLETED/SUCCESS no venv aninhado, com lock versionado, pip 26.3, `typing-extensions==4.16.0`, validação de todas as versões, pip check, carregamento CTC PT-BR, FFmpeg/WAV e rejeição de silêncio.
- Windows build #2962 / run `48007390581`: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe #2962:
  - Windows x64 ID `16144615788`, 88,107,549 bytes, SHA-256 `fe3fd8f0eb7959f6517557db1545bd855e9f2b2919c5d3749585a9ad6979be55`.
  - Portable ID `16144058645`, 88,105,478 bytes, SHA-256 `ca02e5eb2692feb8b9482b2d8fe44e8e1b04d15eb22ebcb6c74fa32955331d19`.
  - Installer ID `16144741090`, 62,618,903 bytes, SHA-256 `6a852fb5ceca51e31f4bac7aa625aa2b6ce44a931fbf6f2aac631a20667f6618`.
- Manifest schema 2 registra SHA-256 do lock e snapshot `pip freeze --all`, além do perfil CPython 3.11 / Windows x64 / pip 26.3. `IsPrepared` recusa lock/snapshot ausentes ou alterados.
- O workflow de compatibilidade foi atualizado para usar o mesmo venv aninhado do aplicativo, lock versionado e checagem explícita de exit codes.
- J13 aprovado nas gates CI/CPU; não representa prova de precisão acústica em canto real. Score permanece 92/100.
- Próximo lote: J14 recuperação após interrupção no meio da promoção transacional; pré-registrado, ainda não implementado.



## J14 — correção de compilação pré-registrada (08/12/2026)
- Windows build #2964 / run `48008826211` falhou no OfflineTests antes do build Windows: `TurboLyricsRuntimeManifest` expõe a propriedade `Version`, não `EngineVersion`. O novo método `IsRecoverableRuntimePair` usou o nome incorreto.
- Correção limitada: comparar `manifest.Version == EngineVersion`; manter a validação de source commit, modelo, Python, lock e snapshot.
- CPU compatibility Equipe #14 / run `48008826314` permanece em execução e não compila o C# helper; acompanhar separadamente.
- Não declarar J14 aprovado até testes offline e Windows build passarem nas duas branches, além de verificar cenários de recuperação.


## J14 — recuperação após interrupção implementada; validação parcial
- Código Equipe: `a3b76796e86dbfedaa75051fd97e6745596a482c`; correção do nome da propriedade do manifesto aplicada (`Version`).
- Run Windows #2966 / `48009496821`: cloud-worker-tests COMPLETED/SUCCESS; OfflineTests passou incluindo cenários J14 (runtime novo inválido em quarentena, restauração de manifesto isolado, limpeza segura quando ativo íntegro e preservação de backup incompleto). Job build Windows ainda estava em execução.
- CPU compatibility #16 / `48009496705`: COMPLETED/SUCCESS, lock, modelo CTC, FFmpeg/WAV e controle negativo.
- J14 ainda precisa de build Windows aprovado e validação específica do filesystem Windows.

## Lote J15 — executar testes transacionais também no Windows
- Acrescentar ao job Windows build uma execução de `tests/Lyravoxen.OfflineTests` em Windows antes de publicar artefatos.
- Cobrir as mesmas operações de rename/move, quarentena e recuperação no filesystem Windows/NTFS, além do teste Ubuntu já existente.
- Não alterar layout nem código funcional; gate adicional de compatibilidade Windows.


## J15 — gate transacional nativo Windows/NTFS pré-registrado (08/12/2026)
- Pedido do usuário: prosseguir com o máximo de lotes técnicos possíveis, sem reiniciar o projeto nem repetir validações já aprovadas.
- Evidência verificada: J14 em Principal no código `4d9c1cfb7e9cc147e31f1ad653106ef3dff2421a`, Windows build #2967/run `48009531319` SUCCESS e CPU compatibility #17/run `48009531662` SUCCESS. Equipe no código `a3b76796e86dbfedaa75051fd97e6745596a482c`, Windows build #2966/run `48009496821` SUCCESS e CPU compatibility #16/run `48009496705` SUCCESS.
- Artefatos Principais do run #2967: Windows ID `16145490501` (88,082,245 bytes, sha256 `c60f448ba06ee7e143ab0cbf3d18bba802fd4eff12ddb5c61c7432bca8bb60e7`); portable ID `16143999196` (88,082,320 bytes, sha256 `3fc393cff72d08328255e8c98d0e208af74cce0f9174538fabbdfc37e3dd3dad`); installer ID `16145301638` (62,603,198 bytes, sha256 `32fc7e9dd06e52311f01954e4c1007fa011a6bf7c1f55c7ec770031a63a67c26`).
- Artefatos Equipe do run #2966: Windows ID `16145082935` (88,109,508 bytes, sha256 `5a98a6a2982d2c18e75ed8cadd18d4144345a920aa063af1df8ab9251ac59e7f`); portable ID `16145425912` (88,107,254 bytes, sha256 `4e08a0a1f252ee51e86f3385057ec3a712faa83dd050a139ed13eb8a088dee11`); installer ID `16145690751` (62,617,256 bytes, sha256 `ca26a90cfb7c9b441704f38068fca35b776f0008db09d957dcb9130ba9c9bb7a`). Todos não expirados na consulta.
- J14 teve os cenários de recuperação aprovados no OfflineTests executado em Ubuntu; CPU workflow Windows provou o carregamento do modelo/FFmpeg/controle negativo, não a recuperação NTFS.
- Gap confirmado: `.github/workflows/windows-build.yml` executa OfflineTests apenas em `cloud-worker-tests` Ubuntu. O job `build` Windows compila WPF e TimelineTests, mas não executa OfflineTests nativamente.
- J15 proposto: adicionar ao job Windows build, imediatamente após Setup .NET/Restore ou antes do publish, `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`, com nome explícito de passo. Isso exercita System.IO directory/file moves, rollback e quarentena em Windows/NTFS. Não alterar produção, XAML, player, layout ou timeline.
- Fazer alteração primeiro nesta branch por commit documental; depois implementar em cada branch oficial sequencialmente, aguardando CI de uma antes de iniciar a outra por causa de concurrency cancel-in-progress=true. Validar Windows build e os três artefatos em ambas; o teste Ubuntu existente permanece.
- Não elevar score musical (permanece 92/100). Nenhum corpus cantado PT-BR adjudicado nem teste físico Windows/Holyrics foi realizado.


## Estado de retomada — J15 (08/12/2026)
- J14 concluído nas gates CI e CPU das duas variantes: Principal SHA `4d9c1cfb7e9cc147e31f1ad653106ef3dff2421a` / Windows #2967 `48009531319` SUCCESS / CPU #17 `48009531662` SUCCESS; Equipe SHA de código `a3b76796e86dbfedaa75051fd97e6745596a482c` / Windows #2966 `48009496821` SUCCESS / CPU #16 `48009496705` SUCCESS.
- Os seis artefatos dos dois runs foram confirmados e não expirados; lista completa de IDs, tamanhos e SHA-256 em MEMORIA_CONTINUA.md, na seção J15.
- Pendência técnica: OfflineTests J14 roda em Ubuntu, não em Windows. J15 adicionará o mesmo comando ao job Windows para comprovar rename/move/quarentena no NTFS. Não alterar código de produção ou layouts.
- Próximo: registrar J15 antes do código; implementar workflow gate em Equipe e Principal sequencialmente; confirmar jobs/artefatos em ambas.
- Score musical permanece 92/100; corpus acústico PT-BR autorizado/adjudicado e teste físico Windows/Holyrics pendentes.

 
## Estado atual — após J15 / início de J16 (08/12/2026)
- J15 concluído nas duas variantes: Equipe #2968/run `48029447662`, SHA `05809678cb8dd39b5247872c4c30f927e54af3da`, SUCCESS; Principal #2969/run `48029455658`, SHA `398b7cf3aa263b0a5ad43e1dd6ff95160cb0f488`, SUCCESS. O passo transacional Windows/NTFS passou nos dois.
- Seis artefatos J15 confirmados; IDs, tamanhos e SHA-256 registrados em MEMORIA_CONTINUA.md.
- Próxima etapa J16: testes adversariais de recuperação (suffix mismatch, vários candidatos, orphan manifest e nenhum par válido), apenas em OfflineTests/Program.cs inicialmente; não alterar produção/layout.
- Implementação J16 deve ser registrada antes do código e portada em Principal/Equipe; aguardar CI exata e artefatos de ambas.
- Score musical 92/100; corpus de canto PT-BR adjudicado e aceite físico Windows/Holyrics seguem pendentes.

 
## Próximo lote pré-registrado — J17
- Dependência: J16 deve obter sucesso terminal nas duas variantes.
- Validar topology de paths no helper de promoção: os dois diretórios e manifestos precisam estar no mesmo diretório-pai; rejeitar colisões de caminho antes de tocar no runtime.
- Testar manifests externos e colisões, mantendo rollback/arquivos de runtime intactos em rejeições.
- Alterar apenas AtomicRuntimePromotion.cs e OfflineTests/Program.cs; manter os layouts. Score musical 92/100.

 
## Estado atual — J16 fechado / J17 em execução (08/12/2026)
- J16 SUCCESS nas duas variantes: Equipe SHA `9478b0fe246ece2b36e1885e4663e3029590f07b`, run #2970 `48071437950`; Principal SHA `21fe6c950ab4005dae52825e681618b3114eb1b2`, run #2971 `48071449185`. Ubuntu e Windows NTFS, build, timeline e artefatos passaram.
- Seis artefatos J16 com IDs e SHA-256 registrados em MEMORIA_CONTINUA.md; não expirados na consulta.
- J17: implementar guard de topologia de caminhos em AtomicRuntimePromotion e testes de rejeição de manifestos externos/caminhos colidentes, preservando estado. Alterar somente helper e OfflineTests, em ambas as branches.
- Score musical continua 92/100; precisão acústica real e aceite físico Windows/Holyrics permanecem pendentes.

 
## Próximo lote pré-registrado — J18
- Dependência J17 aprovada nas duas variantes.
- Corrigir limpeza pós-promoção para apagar somente backup completo (diretório + manifesto correspondente), mantendo artefatos órfãos/incompletos; se a remoção de uma metade falhar, não apagar a outra.
- Testar promoção válida com diretório ativo sem manifesto e com manifesto ativo sem diretório, provando preservação do material incompleto.
- Alterar somente AtomicRuntimePromotion.cs e OfflineTests/Program.cs; manter score 92/100.

 
## Estado atual — J17 fechado / J18 em execução (08/12/2026)
- J17 SUCCESS: Equipe SHA `e8498ef69f07c362c88b778ecacc571b9d4d95da` / run #2973 `48072881316`; Principal SHA `0bc98969b95c3ca162a67bed572fdc49174f65c2` / run #2975 `48072903839`. Ubuntu, Windows NTFS, build, timeline e os seis artefatos passaram.
- Artefatos J17, IDs, tamanhos e SHA-256 estão registrados em MEMORIA_CONTINUA.md.
- J18: preservar backups incompletos após promoção e só limpar par com diretório + manifesto correspondentes; teste de diretório órfão e manifesto órfão. Alterações só no helper e OfflineTests, nas duas variantes.
- Score musical permanece 92/100.


## Portagem J19/J20 para a variante Equipe — aguardando CI (08/12/2026)
- Commit de código Equipe: 3968ce840361ab9b465d0e164e3cc90eea53923d.
- Portados seletivamente: retenção fail-safe de backups completos/incompletos no AtomicRuntimePromotion (J19); AsyncSemaphoreLease; RuntimeModelPathGuard; proteção contra reparse points na fingerprint de diretórios; integração do lease no PrepareAsync/AlignReferenceAsync; testes offline de cancelamento/serialização/path traversal; csproj de OfflineTests.
- Ajustado o teste de recuperação que antes esperava apagar o backup rollback mesmo com runtime ativo válido. Agora o teste exige preservação integral do par de backup e manifesto órfão.
- Nenhum XAML, recurso visual, posição de navegação, player, timeline, Main ou APK foi alterado. A variante Equipe mantém a lateral direita.
- Status: código commitado, mas ainda não declarado aprovado. Aguardar Windows build, OfflineTests Ubuntu/NTFS, timeline e artefatos da própria branch Equipe.
- Score musical permanece 92/100; as mudanças são confiabilidade do runtime, não evidência acústica.


# RETOMADA — Estúdio IA conversacional + sincronismo prévio (08/12/2026)

Plano integral: `docs/PLANO_RECONSTRUCAO_ESTUDIO_IA_E_SYNC_PREVIO_2026-12-08.md`.

## CI e HEAD confirmados
- Principal: `feature/ai-sync-original-left`, SHA `dd2412780f4f813c9d511c7ce34844ceb496a000`, Windows #2996/run `48087894135`, SUCCESS. Artefatos: Windows x64 `16183045244`; portable `16183085171`; installer `16181992122`.
- Equipe: `feature/ai-sync-equipe-right`, SHA `36ce1a22a0532e1944239c4afc31b1ba969c0edb`, Windows #2998/run `48089131301`, SUCCESS. Artefatos: Windows x64 `16179484639`; portable `16180118510`; installer `16181242478`.
- Nos dois runs, cloud-worker-tests e build SUCCESS. Isso não comprova aceite real de chat, geração, sincronismo, tremulação ou Holyrics.

## Situação honesta
- IA: Google embutido; Imagens/Vídeos sem geração comprovada; ComfyUI localhost:8188 indisponível; Projetos vazio; Motores sem prova de runtime ativo; Atualizações precisa explicitar hash/licença/instalação; botão IA encaminha incorretamente.
- Sync: usuário demonstrou letra e gravação de canções diferentes associadas. Requisito não atendido. Playback instrumental exige referência cantada compatível e transferência temporal validada.
- Pedidos: tremulação vertical reportada; causa ainda não diagnosticada.
- Score 92/100. B2 acústico (6 pontos) e aceite físico Windows/Holyrics (2 pontos) pendentes.

## Próxima sequência
1. IA-0: mapear views, handlers, navegação, motores, contratos, persistência e estado dos runtimes.
2. SYNC-0: rastrear as três entradas até fingerprint, identificação de versão, fonte da letra, ASR de canto, alinhamento, transferência playback, timeline e projeção.
3. PED-0: reproduzir e isolar causa da tremulação.
4. Registrar arquivos/diff mínimo e pré-registro; então implementar seletivamente nas duas branches.
5. Atualizar Ajuda/testes, verificar CI e artefatos de ambas; manter B2/aceite físico separados.

Proteções: preservar layouts Principal esquerda/Equipe direita; não alterar main, não fazer merge, não tocar Android/APK/DeX. Alterações visuais limitadas ao workspace IA solicitado; Ao Vivo/Próxima/Pedidos somente para integração mínima do sync e correção comprovada da tremulação. Não projetar letra ambígua nem elevar score por CI/testes sintéticos.


## Auditoria IA/SYNC/PED-0 — 08/12/2026
- Pesquisa: Google é chamado diretamente por WebView2 em `BuildResearchPanel()`; Projetos é placeholder estático; Imagens/Vídeos enfileiram no ComfyUI, mas não recuperam o arquivo final para o usuário; botão IA reabre o último painel interno, por isso pode cair em Atualizações.
- Sync: Coordinator consulta catálogo/cache/perfis; não há ASR/alinhamento vocal no worker principal. Fingerprint local e perfil Validated exato funcionam como recuperação, mas perfil novo não é gerado automaticamente ao entrar link. mVocalToolkit adapter não está ligado ao pipeline nem oferece transcrição; WhisperX local é opcional e requer revisão humana.
- Pedidos: refresh por status Request reconstrói toda a lista e restaura scroll/foco; suspeito da tremulação, ainda sem reprodução que confirme.
- Arquivos compartilhados idênticos: AiPreparationIntegration, AiPreparationCoordinator, MVocalToolkitClient, WhisperXForcedAlignmentClient, AiSyncProfiles. Diferem por variante: AiStudioWorkspace, MainWindow.xaml, Requests, NextLyrics. Portar sem copiar XAML.
- Pesquisa técnica: mVocalToolkit API (transcribe/align/separate/refine/jobs) parece candidato a backend; confirmar modelos PT-BR/licenças. TIFA pesos não incluem PT e têm NC-SA. MOSS-Music 8B exige GPU; opcional. Singhouse lyricsync tem CTC Fusion e MIT para a biblioteca, mas app AGPL; avaliar PT-BR. ELYSY é referência de fluxo, não solução final. Chromaprint serve identidade near-duplicate, não mapear arranjos diferentes.
- Hardware capturado: 4 threads, ~7.9GB RAM, AVX sem AVX2/FMA; modelos 8B e vídeo local não são alvo viável desse PC.
- Próxima ação: correção de roteamento do chat, arquitetura/runtime conversacional, integração de transcrição+alinhamento vocal, teste de falso positivo e reprodução do bug Pedidos. Score 92/100; sem implementação de produto nesta auditoria.


## Requisitos adicionais confirmados pelo usuário — agentes cooperativos e intervalos instrumentais (08/12/2026)
- Não repetir apenas recomendações: integrar ferramentas como agentes cooperativos, com contratos de dados, evidências, confiança, comparação e árbitro. O fluxo deve iniciar automaticamente nos três pontos (Ao Vivo, Próxima, Pedidos).
- Pipeline de música: metadados/candidato cover → fingerprint/identidade → stem vocal → Qwen3-ASR canto PT-BR/segunda opinião → validação da letra → ensemble de alinhadores → transferência para playback do mesmo arranjo → detecção de vocal/instrumental → timeline/projeção.
- Playback instrumental não fornece fonemas; obter referência cantada compatível e transferir cues por estrutura/anchors/tempo. Recusar arranjo diferente ou baixa confiança.
- Novo controle de intervalos sem voz com 3 modos: ocultar texto e retornar no canto; manter fundo; exibir mídia fixa/animação/vídeo escolhidos. Seleção por música/intervalo, pré-carregamento, fades, overrides e hotkeys. Retorno de letra ~1 s antes do canto validado.
- Chat precisa pesquisar profundamente com fontes, transcrever áudio, conversar e gerar imagem/vídeo reais. ComfyUI só conta como sucesso após recuperar o output final via history/view, não ao receber prompt_id.
- Pesquisa de ferramentas: Qwen3-ASR (canto/PT), AutoKaraoke (Qwen+MMS; GPL-3), Turbo Lyrics (XLSR PT), inaVAMOS (speech/music/other; auxiliar), Demucs (stems), LangGraph (orquestração). Ver plano para limites/licenças.
- Não houve código implementado nesta atualização; score permanece 92/100.

## PRÉ-REGISTRO 08/12/2026 — IA nativa/offline-first e execução em lotes

### Pedido explícito do usuário
A IA deve ser integrada nativamente ao Lyravoxen Windows e continuar utilizável sem internet depois que runtimes, modelos e dependências forem instalados/verificados. Offline deve incluir chat/respostas/conversa, perguntas sobre conteúdo local, transcrição/áudio, sincronismo musical, geração de imagens e, quando o hardware suportar, vídeos. Ao enviar a última compilação numa conversa nova, o agente identifica run/SHA/branch, lê a memória e continua sem reiniciar.

### Distinção essencial
- “Nativo/offline” significa runtime integrado ao instalador/aplicativo e modelos armazenados localmente, com download inicial controlado/verificado quando houver internet; depois, execução sem conexão. Não significa que todos os pesos gigantes estarão dentro do instalador inicial.
- A assinatura ChatGPT do usuário não fornece automaticamente credencial/API nem permissão técnica para incorporar o modelo ChatGPT dentro de um aplicativo Windows de terceiros. Não copiar sessão/cookies, automatizar a interface ChatGPT ou expor chaves. Para respeitar o pedido sem API paga, a experiência offline usa modelos abertos locais com licenças verificadas. A assinatura ChatGPT permanece independente.
- Recursos locais são condicionados ao hardware. O PC capturado tem 4 processadores lógicos, ~7,9 GB disponíveis e AVX sem AVX2/FMA; chat pequeno e ASR leve são o primeiro alvo, imagem pode exigir GPU/RAM e vídeo generativo de alta qualidade não é realista nesse hardware. Detectar capacidade e não prometer o impossível. Outro PC/GPU na LAN pode ser servidor local sem internet.

### Arquitetura offline-first requerida
1. Offline AI Runtime Manager: detectar/instalar/atualizar/verificar/ativar/desativar runtimes e modelos locais; catálogo versionado com licença, origem, tamanho, SHA-256, arquitetura, requisitos CPU/RAM/VRAM, dependências, capability tags, path containment e status. Downloads retomáveis/canceláveis e atomicamente promovidos; executar somente artefatos verificados; rollback; consentimento.
2. Local Chat Runtime: backend local (avaliar llama.cpp/GGUF como baseline leve, ONNX Runtime/Sherpa para tarefas); conversa offline, histórico local, RAG sobre Ajuda, arquivos e documentos indexados. Sem internet, informar que conhecimento externo não está atualizado; respostas com base local identificam fontes.
3. Local Music Intelligence: workers locais coordenados por contratos: Qwen3-ASR canto quando hardware suportar, mVocalToolkit/lyricsync/Turbo Lyrics/WhisperX como adapters com licença/modelo validados, Demucs/MelBand-RoFormer para stem, fingerprint, lyric verification, aligner ensemble, arrangement transfer e vocal interval segmentation. Cache e execução offline.
4. Local Image Runtime: ComfyUI gerenciado, workflows versionados, modelos baixados/verificados; completar job até recuperar arquivo final. Offline depois da instalação.
5. Local Video Runtime: ComfyUI + Wan ou alternativa leve, capability gate por VRAM/RAM; pacote opcional, não instalado por padrão em PCs modestos; sem modelo adequado, explicar limitação.
6. Audio I/O: VAD, STT local, TTS local quando instalado; microfone e saída local.
7. Dados locais: conversas, projetos, mídia e índices em AppData/DataRoot com backups, retenção e exportação, sem sincronização obrigatória.
8. Híbrido opcional: atualizar catálogos/pesquisa externa quando houver internet ou usar servidor local na LAN. Nuvem/API não obrigatória.
9. Perfis Lite CPU, Balanced CPU/GPU e High VRAM; instalação por componentes, sem baixar modelos redundantes.
10. Licença por código/peso/dataset/custom node/runtime; bloquear redistribuição sem direito. SHA-256 verificado, SBOM/manifest, allowlist e sem executar scripts arbitrários.

### Lotes de implementação
- OFFLINE-0: pré-registro em memória, retomada e plano nas duas branches antes do código.
- OFFLINE-1: catálogo/contrato de capabilities e diagnóstico de runtimes; identificar modelos locais e ausências.
- OFFLINE-2: runtime manager seguro (manifest, path guard, SHA, downloads retomáveis, instalação atômica, rollback, consentimento).
- OFFLINE-3: chat local real (runtime leve, streaming, histórico e RAG) integrado ao painel Pesquisa/Chat.
- OFFLINE-4: ASR/transcrição e TTS locais, seleção de modelo e teste offline.
- OFFLINE-5: Music Intelligence Orchestrator no pipeline automático das três entradas, ensemble e gates.
- OFFLINE-6: ComfyUI gerenciado, geração de imagem offline com output final recuperado.
- OFFLINE-7: vídeo offline opcional com verificação de hardware/modelos.
- OFFLINE-8: projetos, memória local, fila retomável e Ajuda.
- OFFLINE-9: testes rede desligada, instalação limpa, corrupção/hash, interrupção de download, restart, sem GPU e ambas variantes.

### Pré-registro do primeiro lote de código
Primeiro lote autorizado: serviço de catálogo/diagnóstico de capacidades offline, sem redesenhar workspace e sem tocar layouts, player, sincronismo existente ou Pedidos. Arquivos planejados após leitura: novo Services/OfflineAiCapabilityService.cs, integração mínima apenas em BuildEnginePanel() de MainWindow.AiStudioWorkspace.cs, testes dedicados e Ajuda/retomada. Se contratos atuais não permitirem mudança segura, parar e registrar bloqueio.

### Regra de continuidade
Ao receber uma compilação/run do usuário, buscar execução e artefatos no GitHub, identificar branch/SHA, ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano, conferir commits/lotes e retomar sem reiniciar. Registrar último commit/run/artefatos reais nas duas variantes. Não alterar main, não fazer merge, não tocar Android/APK/DeX, não misturar layouts.

### Estado inicial
OFFLINE-0 pré-registro; implementação ainda não iniciada. Score de sync permanece 92/100; IA offline terá métricas próprias e não altera score antigo. Nenhum recurso declarado funcional sem teste offline real.

## AUDITORIA DE SOLUÇÃO REAL — 08/12/2026 (continuação)

### Correção de rumo exigida pelo usuário
O usuário rejeita novas descrições de abas/arquitetura e exige integração funcional dos motores, com pesquisa internacional de repositórios, forks, implementações e engenharia reversa pública. Não apresentar botão/diagnóstico como IA implementada. Dark web não será usada: não é necessária para obter código legítimo e verificável; priorizar repositórios públicos, releases, issues, papers e documentação. Não executar código clandestino, não usar credenciais/cookies de terceiros, nem contornar licenças.

### Auditoria objetiva da etapa anterior
- O primeiro lote OfflineAiCapabilityService foi apenas diagnóstico de pré-requisitos, não entrega de chat/geração.
- Runs Windows #3003 (48141503434) e #3004 (48141513289) falharam no mesmo erro de compilação: OfflineAiCapabilityService.cs(70,46) CS0103 HttpRequestException não existe no contexto. Causa: falta using System.Net.Http;. Cloud tests passaram; build Windows não. Não ocultar esta falha.
- Primeiro reparo mínimo desta etapa: adicionar using System.Net.Http; ao serviço nas duas branches, gerar novos runs e exigir build/artefatos antes de seguir.

### Pesquisa técnica externa e decisões técnicas preliminares (não confundir com implementação)
1. Chat local Windows: ggml-org/llama.cpp como runtime portátil gerenciado pelo app, llama-server.exe com API HTTP local/OpenAI-compatible; bind estrito em 127.0.0.1, processo controlado, health check, timeout, logs, encerramento, model path sob DataRoot. Alternativa secundária Ollama (Windows nativo e localhost:11434) apenas se compatibilidade/release binário e CPU antiga for melhor; não depender de serviço instalado separadamente.
2. Modelo chat inicial: Qwen3-0.6B GGUF Q4_K_M (~0.4–0.5 GB) como baseline de baixo consumo e smoke test, com aviso explícito de capacidade limitada; perfis maiores opcionais depois de benchmark. Modelo upstream Qwen3-0.6B tem licença Apache-2.0; usar GGUF de terceiro somente com revisão de origem/quantização e hash. Não afirmar que 0.6B é assistente de alta qualidade; serve para validar pipeline local e máquina modesta.
3. Voz/transcrição: Qwen3-ASR-0.6B/1.7B declara suporte offline a português, voz cantada e músicas com acompanhamento; Qwen3-ForcedAligner-0.6B suporta alinhamento português. Integrar como worker Python local isolado após benchmark em hardware, comparar com WhisperX/mVocalToolkit já existentes e não substituir pipeline validado sem testes A/B.
4. Imagem: leejet/stable-diffusion.cpp suporta Windows, CPU AVX/AVX2/AVX512, Vulkan/CUDA e GGUF/safetensors, além de sd-server. Alternativa ComfyUI Windows portable (inclusive CPU) já está no projeto. Implementar execução real + captura de output/history; CPU sem GPU pode ser muito lenta. Começar por SD Turbo/LCM/quantized apenas após validar modelo, licença, runtime e benchmark; não instalar por padrão.
5. Vídeo: ComfyUI + Wan 2.1 1.3B é opção real, mas mesmo versão 1.3B tem modelo/text encoder/vae pesados e ~8.19GB VRAM reportados em referência nativa; não é solução para PC de 8GB RAM/sem AVX2. Tratar como módulo opcional e permitir servidor de inferência na LAN, sem nuvem paga.
6. TTS: avaliar sherpa-onnx/Kokoro e Piper; selecionar voz PT-BR licenciada e testar empacotamento Windows, sem afirmar voz PT-BR pronta até prova.
7. ComfyUI tem API documentada para prompt, history, outputs e /view; não considerar job aceito como geração completa. O Lyravoxen deve consultar histórico, baixar o arquivo e salvar em sua biblioteca local.

### Primeira fatia funcional a construir
- Corrigir build primeiro.
- Implementar LocalChatRuntimeService: detectar/instalar runtime llama-server.exe e GGUF versionados, SHA-256, download retomável/atomicamente promovido, path guard, iniciar processo com argumentos sem shell, porta loopback livre, health-check /health e /v1/models, POST /v1/chat/completions, streaming SSE ou resposta incremental, histórico local persistido, cancelamento, erro legível, unload/stop. Não chamar qualquer API externa. Usar catálogo fixado por versão/arquitetura/licença/hash e consentimento explícito antes de baixar.
- UI do chat já existente deve enviar mensagens ao serviço real e mostrar resposta; sem redesenhar abas.
- Testes: parser do catálogo, path traversal, SHA incorreto, download interrompido, inicialização/health, chat mock HTTP, timeout, cancelamento, persistência e teste offline com modelo real em runner apropriado.
- Depois, integração real do ComfyUI (status/history/output) e depois Qwen3-ASR e pipeline musical. Vídeo só depois da validação de hardware.

### Estado e honestidade
O chat, imagem, vídeo e voz offline ainda NÃO estão entregues. O único lote enviado antes foi diagnóstico e está com build quebrado. Não somar percentual de conclusão sem checklist ponderado e testes. Não declarar funcional até executar prompt local real e desligar a rede durante o teste.

### Proteções permanentes
Duas branches oficiais: feature/ai-sync-original-left e feature/ai-sync-equipe-right; não alterar main, não mesclar, não misturar Android/APK/DeX ou outros projetos; preservar os dois layouts; qualquer mudança funcional deve ir para ambas. Antes de cada novo código, registrar pedido/arquivos no histórico e retomada nas duas branches. Ao receber a última compilação, buscar automaticamente run/SHA/branch/artefatos e continuar esta linha.

## PRÉ-REGISTRO OFFLINE-3A — CHAT LOCAL EXECUTÁVEL (08/12/2026)
Pedido: implementar tecnologia funcional, não apenas telas ou diagnóstico. Área: chat local do Estúdio de IA nas duas variantes Windows. Arquivos planejados: novo Services/LocalChatRuntimeService.cs; integração do painel de chat em MainWindow.AiStudioWorkspace.cs; Ajuda; testes e memória. Não alterar geometria geral nem áreas não relacionadas.

### Artefatos fixados para a primeira prova de inferência local
- Runtime oficial llama.cpp Windows CPU x64 release b13077: https://github.com/ggml-org/llama.cpp/releases/download/b13077/llama-b13077-bin-win-cpu-x64.zip — 25,640,500 bytes — SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26. Distribuição CPU x64 escolhida para compatibilidade com máquinas antigas; não pressupor AVX2.
- Modelo base Qwen/Qwen3-0.6B-GGUF, arquivo Qwen3-0.6B-Q4_K_M.gguf, commit Hugging Face fixo 8e42d41f70cb6c571f58c3f31bd9287b372d97cc — 397 MB — SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e. Licença upstream Qwen3: Apache-2.0. Modelo 0.6B é smoke-test/baixo consumo, não modelo premium; qualidade limitada, upgrades depois de benchmark.
- API local llama-server: bind exclusivo 127.0.0.1; nunca expor porta em LAN por padrão, nunca usar API externa. Modelo e runtime em WhisperXSetupService.DataRoot, que já resolve armazenamento AppData/portable.
- Instalação com consentimento explícito, download retomável, SHA-256 antes de ativar, extração ZIP com proteção contra path traversal, promoção atômica, processo iniciado sem shell, health check, request real /v1/chat/completions, histórico local e cancelamento/stop.
- O chat só pode ser declarado funcional após teste de inferência real com modelo e repetição com rede desligada. CI Windows sem modelo pode testar contrato/segurança e mock HTTP; não inventar smoke test real.

### Pesquisa técnica confirmada
- llama.cpp b13077 tem asset Windows CPU x64 com SHA oficial de release, e oferece llama-server.
- stable-diffusion.cpp tem release Windows CPU x64 e Vulkan x64 com SHA-256 publicado; isso permite lote posterior de imagem sem empacotar 1.5GB ComfyUI Intel portable por padrão.
- Qwen3-ASR (Apache-2.0) declara áudio speech/singing/song-with-BGM e offline, português; Qwen3-ForcedAligner tem suporte PT.
- ComfyUI tem API de job/history/output, mas a integração atual apenas enfileira prompt; lote posterior deve buscar histórico, baixar output via /view e importar no diretório do Lyravoxen.

### Bloqueios conhecidos
- Runs anteriores #3003/#3004 falharam por falta de using System.Net.Http no diagnóstico; corrigido nos commits 83aff53 e 58897c9. Novos runs #3005/#3006 estão verificando essa correção.
- Não marcar lote concluído até ambos builds passarem. O desenvolvimento do chat pode prosseguir depois da correção confirmada.

## MARCO DE CÓDIGO OFFLINE-3A — 08/12/2026

### Implementação enviada
- Novo serviço LocalChatRuntimeService: instala runtime llama.cpp CPU x64 b13077 e Qwen3-0.6B Q4_K_M GGUF; baixa com retomada por Range; verifica SHA-256; extrai ZIP com validação de path; inicia llama-server apenas em 127.0.0.1:11444; consulta /health; envia POST /v1/chat/completions; mantém histórico JSON local; permite parar o processo.
- O runtime binário é validado pela assinatura SHA-256 do ZIP oficial e gera hash local do executável para detectar corrupção posterior; modelo GGUF é validado pelo SHA-256 fixado.
- Painel CHAT LOCAL conectado ao serviço real; controles de preparar runtime/modelo, enviar mensagem e parar motor. Primeira instalação exige internet e baixa aproximadamente 420 MB; inferência após instalação não chama serviço externo.
- Ajuda atualizada com limitações do modelo 0.6B e fluxo real.

### Commits
- Principal: serviço e UI enviados; HEAD documental/código atual 3230ea18d906a9accad0ed8d46580a87d9d67d1f.
- Equipe: serviço e UI enviados; HEAD documental/código atual 9857312e6ac35afcbc1043a6d67e764b3f38714e.
- Arquivos principais: Services/LocalChatRuntimeService.cs, MainWindow.AiStudioWorkspace.cs, MainWindow.Help.cs.
- Pré-registro OFFLINE-3A já foi commitado antes da implementação em ambas as branches.

### Validação real — status honesto
- Runs Windows #3017 (48143588302) e #3018 (48143598202) estão em andamento no workflow; ambos ainda executam cloud-worker-tests, na etapa Test mobile remote page quando registrados. Nenhum build Windows foi declarado aprovado.
- C# static checks avançaram sem falha visível até a última consulta; Help coverage também avançou sem falha visível. A etapa completa, build e artefatos ainda aguardam conclusão.
- Nenhum modelo foi baixado neste ambiente e nenhum prompt local foi executado. Portanto o chat está implementado no código, mas ainda não está validado como funcional/offline. A validação final requer build CI, instalação do modelo em Windows e teste com internet desligada.
- O modelo Qwen3-0.6B é baseline de baixo consumo, não substituto de um modelo ChatGPT de grande porte; capacidade de resposta limitada. Evoluir para perfil 1.7B/3B apenas após benchmark no hardware.
- Imagens/vídeos ainda não foram completados: a integração ComfyUI atual envia job mas não recupera e importa output final. Próximo lote deve implementar consulta de history, download via /view e armazenamento local; depois integrar stable-diffusion.cpp CPU/Vulkan como alternativa leve. Qwen3-ASR/ForcedAligner continua como próximo lote musical.

### Próxima ação
Aguardar runs #3017/#3018; corrigir qualquer falha exata; quando ambos builds passarem, validar chat com rede desligada. Em seguida executar lote de recuperação real de outputs ComfyUI e lote de Qwen3-ASR, sempre nas duas variantes e com testes reais.

## PESQUISA TÉCNICA REFORÇADA — 08/12/2026 (fontes públicas verificadas)

### Correção de rota e critérios
- O usuário reforça que não quer novas estruturas de UI nem teste manual repetitivo; exige integração de motores reais e evidência objetiva. A preferência por pesquisa na dark web foi registrada, mas a execução será limitada a fontes públicas, repositórios e documentação verificáveis. Não usar executáveis/arquivos de origem obscura: a procedência não garante segurança, integridade ou ausência de malware. A responsabilidade do usuário não torna um binário desconhecido seguro.
- Nenhuma tecnologia deve ser marcada como funcional apenas por instalar, detectar serviço, aceitar prompt ou compilar. Critério de aceite: artefato gerado, baixado/importado, aberto no app, repetível, e teste offline quando a função promete operação offline.

### Descobertas novas, com fontes primárias
1. Chat local: manter llama.cpp como runtime base por suporte a CPU AVX/noAVX, AVX2/AVX512, Vulkan, CUDA, HIP, SYCL e híbrido CPU/GPU. A documentação oficial Qwen3 recomenda escolher build de acordo com ISA/hardware; não assumir AVX2 em Xeon antigo. Fontes: https://github.com/QwenLM/Qwen3/blob/main/docs/source/run_locally/llama.cpp.md ; https://github.com/ggml-org/llama.cpp.
2. Alternativas de runtime a benchmarkar antes de trocar o atual: KoboldCpp (portable one-file com builds CPU/old-PC, API local) e Ollama (serviço local fácil, mas exige gerenciar processo/instalação); Jan é app completo e não deve ser embutido como dependência. Nenhuma substituição até comparar binário, licença, requisitos ISA, API, inicialização/encerramento e RAM em Intel i5/Xeon alvo.
3. Reconhecimento musical: Qwen3-ASR 0.6B/1.7B declara explicitamente suporte a português, offline, fala cantada e músicas com acompanhamento; usar como motor ASR candidato A/B com WhisperX/mVocalToolkit. Qwen3-ForcedAligner suporta timestamps para fala em português, mas a documentação não afirma explicitamente canto; validar letras cantadas com dataset real antes de usá-lo como alinhador definitivo. Fonte: https://github.com/QwenLM/Qwen3-ASR.
4. Separação de voz/instrumental: Ultimate Vocal Remover GUI (UVR 5.6) oferece integração de modelos Demucs e MDX23C, pacotes Windows que incluem Python/PyTorch/dependências, DirectML para Radeon/Intel Arc. É uma referência útil para pipeline vocal, mas seu bundle completo é pesado e não deve ser copiado para o instalador Lyravoxen; avaliar extração do motor/modelos licenciados e execução worker sob demanda. Fontes: https://github.com/Anjok07/ultimatevocalremovergui ; https://github.com/Anjok07/ultimatevocalremovergui/releases.
5. Imagens: stable-diffusion.cpp (preferir upstream https://github.com/leejet/stable-diffusion.cpp e acompanhar forks ativos) suporta Windows, CPU AVX/AVX2/AVX512, CUDA, Vulkan, Metal, OpenCL, SYCL, GGUF/safetensors, VAE tiling/TAESD e inclui suporte recente a famílias de difusão maiores. Melhor candidato para benchmark leve e integração nativa do que empacotar ComfyUI + Python/PyTorch inteiro por padrão. Não afirmar rapidez em CPU: testar resolução pequena, RAM pico e tempo real. Fonte: https://github.com/leejet/stable-diffusion.cpp.
6. Vídeo: LTX-Video v0.9.x está marcado como legado; LTX-2.5 é a linha atual indicada pelo próprio Lightricks (código/pesos no repo LTX-2), com áudio/vídeo sincronizados e multi-shot. Porém requer pipeline PyTorch/ComfyUI e não há evidência de desempenho aceitável em CPU antiga; módulo opcional para máquina com GPU ou servidor local da LAN. Wan2.1 1.3B é alternativa de modelo pequeno, 480P recomendada; repo requer PyTorch >=2.4 e ainda usa modelos pesados. Fontes: https://github.com/Lightricks/LTX-Video ; https://github.com/Lightricks/LTX-2 ; https://github.com/Wan-Video/Wan2.1.
7. ComfyUI: fluxo atual do projeto precisa ser fechado. API oficial: POST /prompt -> prompt_id; acompanhar websocket /ws ou GET /history/{prompt_id}; extrair os outputs e baixar bytes por GET /view?filename=...&subfolder=...&type=output. Só depois salvar no DataRoot/Biblioteca, validar MIME/tamanho e abrir preview. O código atual que apenas retorna prompt_id não completa geração para o usuário. Fontes: https://github.com/Comfy-Org/ComfyUI/blob/master/script_examples/websockets_api_example.py ; https://github.com/Comfy-Org/ComfyUI/blob/master/tests/execution/test_execution.py.

### Ordem técnica revisada
- Gate 0: fechar CI Windows e chat local real; testar em hardware de menor capacidade sem AVX2 e com AVX2. Trocar o modelo 0.6B por perfil 1.7B/3B opcional apenas após benchmark de memória/latência/qualidade.
- Gate 1 (imagens): benchmark stable-diffusion.cpp CPU/noAVX e Vulkan, modelo compacto com licença revisada; integração deve esperar o processo, detectar sucesso, validar e importar PNG final. ComfyUI continua suportado como backend avançado, mas precisa recuperar arquivo de output.
- Gate 2 (música): comparar Qwen3-ASR com WhisperX/mVocalToolkit em conjunto de teste de músicas em português; métricas WER/CER, nomes repetidos/refrões, timestamps e alinhamento por seção; incluir UVR/MDX23C/Demucs como pré-processamento opcional para separar vocal quando o BGM prejudicar a letra.
- Gate 3 (vídeo): LTX-2.5 como candidato principal em GPU; Wan2.1 1.3B como perfil alternativo. Não prometer vídeo offline útil em Xeon CPU sem teste de desempenho; permitir execução remota na LAN sem serviço pago.
- Gate 4 (voz): avaliar TTS local PT-BR e licença da voz; não marcar TTS concluído até gerar WAV real e tocar no app.

### Política de validação anti-retrabalho
- Um único smoke test automatizado por motor antes de liberar interface: entrada de fixture -> inferência real -> arquivo/saída validada -> importação/preview. Testes de unidade e mock para falhas de rede/paths; não usar o usuário como testador de integração.
- Matriz hardware registra CPU/ISA, RAM, GPU/VRAM, sistema e tempos. Seleção automática de backend/modelo; não instalar todos os pesos por padrão.
- Toda versão e modelo com URL oficial fixada, licença, hash SHA-256, tamanho esperado, dependências e caminho de rollback. Sem baixar de domínio/drive desconhecido.
- Status atual permanece: chat foi implementado no código mas ainda aguarda build e inferência real; geração de imagem/vídeo não está concluída; Qwen3-ASR/UVR ainda não integrados.


## DIRETRIZ CENTRAL — IA HÍBRIDA E SINCRONISMO MUSICAL PRIORITÁRIO (08/12/2026)

### Prioridades obrigatórias, sem inversão
1. PRIORIDADE MÁXIMA: sincronismo inteligente de letras com a música. Múltiplas IAs/motores devem cooperar para reconhecer canto e música, identificar trechos e ocorrências repetidas, produzir timestamps/alinhamento, corrigir divergências e preparar antecipadamente os próximos blocos para projeção. A projeção precisa estar pré-carregada e disparar no tempo correto, sem atraso, salto ou repetição errada. O pipeline deve manter compatibilidade com o fluxo atual de projeção e com as duas variantes de layout.
2. IA independente híbrida: um único Lyravoxen deve operar online e offline. Offline: chat, recursos e modelos locais já baixados, processamento local, arquivos e biblioteca sem internet. Online: ampliar capacidades, permitir modelos maiores/serviços opcionais e obter atualizações reais. A alternância online/offline deve ser automática e transparente, sem perder conversa, arquivos, configuração, fila ou sessão. A interface deve informar modo ativo e recursos indisponíveis sem conexão.
3. Atualização real online/offline: online, consultar manifesto/versionamento assinado, baixar componentes/modelos, validar hash e licença, instalar com rollback; offline, permitir importar pacote de atualização previamente baixado por arquivo/local/rede USB, validar assinatura/hash e aplicar sem internet. Não chamar de atualização offline apenas abrir o aplicativo sem conexão.

### Tecnologias candidatas e repositórios oficiais para integração/avaliação
- LLM/chat local e API OpenAI-compatível: llama.cpp — https://github.com/ggml-org/llama.cpp (motor já iniciado no código; validar ISA CPU, chat real e modo sem internet).
- Modelos de chat: Qwen3 — https://github.com/QwenLM/Qwen3 (perfil leve e perfis maiores conforme RAM/CPU; pesos separados do runtime).
- ASR musical e fala cantada em português, offline/streaming: Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (candidato prioritário para A/B; README declara singing voice e songs with BGM).
- Alinhamento forçado de texto/áudio: Qwen3-ForcedAligner dentro do projeto Qwen3-ASR — https://github.com/QwenLM/Qwen3-ASR (documentado para speech; canto precisa teste real e não será presumido).
- Separação vocal/instrumental: UVR — https://github.com/Anjok07/ultimatevocalremovergui ; modelos/implementações Demucs — https://github.com/facebookresearch/demucs ; MDX-Net/MDX23C via ecossistema UVR. Usar como pré-processamento opcional, licenças e pesos revisados individualmente.
- Geração de imagens local: stable-diffusion.cpp — https://github.com/leejet/stable-diffusion.cpp (CPU/Vulkan/GPU; benchmark em hardware real antes de selecionar modelos).
- Orquestração multimodal e recuperação de outputs: ComfyUI — https://github.com/Comfy-Org/ComfyUI (não basta enfileirar prompt; recuperar arquivo final por history/view e importar à biblioteca).
- Geração de vídeo e áudio sincronizados: LTX-2 — https://github.com/Lightricks/LTX-2 (linha indicada pelo upstream como atual; GPU/VRAM de alto porte, módulo opcional ou worker LAN).
- Alternativa vídeo 1.3B: Wan2.1 — https://github.com/Wan-Video/Wan2.1 (avaliar tamanho, VRAM e velocidade; não prometer CPU antiga).
- TTS local: Piper — https://github.com/rhasspy/piper (avaliar licença atual do runtime e de cada voz PT-BR; só integrar após produzir WAV real e validar voz/licença).
- Downloads e pacotes: manter downloads retomáveis, SHA-256, manifesto assinado, origem oficial e rollback. Runtime/modelo devem ser módulos opcionais e sob demanda, não empacotar todos os pesos no instalador base.

### Critérios de validação para sincronismo (prioridade máxima)
- Montar conjunto de músicas brasileiras com áudio real e letras de referência, incluindo voz solo, banda cheia, backing vocals, refrões repetidos, introduções instrumentais, mudanças de andamento e gravações ao vivo.
- Medir WER/CER da letra, precisão temporal por palavra/linha, erro de início/fim, detecção de seção e identificação correta da ocorrência de refrão repetido.
- A/B test: pipeline atual WhisperX/mVocalToolkit vs Qwen3-ASR + alinhador; testar separação vocal UVR/Demucs como etapa opcional.
- Teste de projeção end-to-end: preparar letras antes da música, reproduzir áudio, verificar que cada bloco chega antes do instante de exibição e registrar latência/jitter e erros. Regressão nas duas variantes original-left e equipe-right.
- O motor só será considerado validado quando gerar alinhamento e projeção com arquivo/relatório de teste reproduzível; build verde sozinho não basta.

### Online/offline e atualização
- Um único perfil de dados e histórico local; conectividade seleciona recursos disponíveis, não uma aplicação diferente.
- Cache local dos modelos e componentes; após download verificado, inferência local deve funcionar com rede desligada.
- Atualização online: consultar versão, baixar delta/pacote, validar hash/assinatura, preparar staging, trocar atomicamente e permitir rollback.
- Atualização offline: importar pacote assinado de atualização; validar compatibilidade, assinatura/hash, dependências e versão; instalar sem rede e oferecer rollback.
- Registrar claramente o que funciona offline, o que requer internet e o que requer GPU/worker LAN.

### Comando de retomada
Ao usuário enviar a última compilação/execução GitHub Actions, localizar o run mais recente nas branches feature/ai-sync-original-left e feature/ai-sync-equipe-right; identificar SHA, jobs, artefatos e logs; ler este comando, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e plano de IA. Retomar sem pedir ao usuário para repetir contexto. Nunca alterar main nem misturar variantes. Prioridade imediata: (1) confirmar chat local real e build atual; (2) fechar o pipeline de sincronismo musical multi-IA e projeção antecipada; (3) implementar atualização online e pacote offline verificável; (4) recuperar/importar outputs do ComfyUI; (5) integrar os demais motores por gates de teste automatizado. Não marcar recurso concluído sem prova funcional.


## 08/12/2026 — Retomada IA híbrida / SYNC-S1 e pesquisa global

Pedido retomado: sincronismo musical multi-IA, chat local online/offline, atualização verificável e projeção antecipada. Branches exclusivas: Principal feature/ai-sync-original-left e Equipe feature/ai-sync-equipe-right; main e merge proibidos.

Baseline: Principal 3110863 / Windows #3019 / run 48145440053 SUCCESS; Equipe ed905ed / Windows #3020 / run 48145451166 SUCCESS. Ambos com artefatos Windows x64, portable e installer.

SYNC-S1 implementa metadados de seção em LyricOccurrenceIndexer: marcadores conhecidos deixam de ser tokens cantados; cada passagem por verso/refrão recebe índice próprio; ocorrências repetidas preservam ordem e offsets. A primeira execução expôs falha no reconhecimento de marcadores; corrigida por parser delimitador simples e fixture CRLF real. Principal HEAD 258e111 contém a correção, mas ainda necessita CI completa; run #3026 (48151486374) falhou no SHA antigo 5f454710. Equipe HEAD 4c547fa está em validação no run #3025 (48151359008): cloud-worker-tests SUCCESS, build Windows em andamento no momento deste registro.

Pesquisa global registrada em docs/AI_SYNC_GLOBAL_TECHNOLOGY_RESEARCH_2026-12-08.md. Qwen3-ASR declara suporte a canto/música com BGM e Português; Qwen3-ForcedAligner suporta Português, mas o upstream o descreve para fala, então exige validação específica em canto. Singhouse/lyricsync e AutoKaraoke são referências de arquitetura com revisão de licenças obrigatória. Nenhum código externo foi copiado.

Lacunas: mVocalToolkit e Turbo-Lyrics rodam separadamente em modo sombra; não há orquestração multi-IA que combine resultados nem promoção automática segura para timeline/projeção. Não há separador neural integrado; Qwen3-ASR/ForcedAligner ainda não executam no app; chat local precisa smoke test de inferência real/histórico/offline; atualização por pacote offline e rollback pendentes; corpus cantado PT-BR e aceite físico Windows/Holyrics pendentes.

Score musical oficial permanece 92/100; nenhuma pontuação adicional por CI sintética, pesquisa ou parser. Próximas etapas: fechar CI dos dois SHAs; propagar SectionLabel até a prévia de alinhamento; criar smoke test real do chat local; depois integrar pipeline de múltiplas IAs e stems.


## 08/12/2026 — Confirmação final do lote IA local nas duas variantes

- Principal #3030 / run 48154056945 / SHA ecd2dddea32cd561a63c2ac963a445dd5fa892dc: cloud-worker-tests SUCCESS, build SUCCESS e smoke real Qwen3 SUCCESS.
- Equipe #3032 / run 48154776947 / SHA f8579665b2c4e6f21c339794c51bdd7729cfcb29: cloud-worker-tests SUCCESS, build SUCCESS e smoke real Qwen3 SUCCESS.
- Nas duas variantes, o runtime llama.cpp (25.640.500 bytes; SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26) e o modelo Qwen3-0.6B Q4_K_M (396.704.416 bytes; SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e) foram verificados.
- A inferência retornou LYRAVOXEN_LOCAL_OK e o histórico local recuperou pergunta e resposta.
- Artefatos Equipe: Windows x64 16212239075 (88.14 MB), portable 16212283969 (88.13 MB), installer 16212289094 (62.64 MB).
- Artefatos Principal: Windows x64 16211868729 (88.11 MB), portable 16211269327 (88.11 MB), installer 16210569773 (62.62 MB).
- Turbo-Lyrics Windows CPU model-load SUCCESS nas duas variantes: Principal run 48152625495; Equipe run 48152679925. Ambos validaram carregamento CTC, FFmpeg WAV e rejeição de silêncio.
- O teste de inferência ainda não bloqueou saída externa; Principal recebeu o lote de firewall offline no run #3033. Equipe deve receber a mesma mudança depois da CI atual da Principal.

### SYNC-S3 — pré-registro técnico
Transportar WordIndex/OccurrenceNumber/LineIndex/StanzaIndex/SectionIndex/SectionLabel para WordCue a partir da letra de referência, nos parsers Turbo-Lyrics e mVocalToolkit. Atualizar VocalAlignmentComparisonService para comparar por identidade explícita quando disponível, mantendo LCS como fallback legado; preservar metadados em LyricEngineShadowRouter.CloneCue. Adicionar teste em que a primeira de duas palavras iguais é omitida, verificando que a segunda ocorrência não é deslocada. NeedsReview permanece obrigatório e nenhuma promoção automática será habilitada.

Score musical oficial permanece 92/100. Os testes estruturais e de inferência local não substituem benchmark acústico cantado PT-BR nem aceite físico Windows/Holyrics.


## Correção técnica do pré-registro SYNC-S3 — 08/12/2026

A inspeção comparativa confirma que a Equipe já possui o contrato de identidade de ocorrência em WordCue e no VocalAlignmentComparisonService. O próximo lote deve completar a propagação desse contrato e portá-lo para a Principal, não criar um segundo esquema numérico concorrente.

Contrato canônico:
- SectionId: identidade estável da seção (por exemplo, refrao).
- OccurrenceId: identidade da passagem específica (por exemplo, refrao_02 e refrao_03).
- Layer: camada vocal (lead como padrão; backing/adlib quando explicitamente informado).

Implementação SYNC-S3:
1. Estender LyricWordOccurrence/LyricOccurrenceIndexer para gerar SectionId e OccurrenceId determinísticos a partir de SectionLabel e SectionIndex, preservando WordIndex/OccurrenceNumber no indexador.
2. TurboLyricsAlignmentParser e MVocalToolkitResultParser transferem SectionId/OccurrenceId/Layer para cada WordCue somente quando a sequência lexical e a contagem de cues forem exatas.
3. Completar a propagação nos parsers da Equipe e portar para Principal a comparação já existente na Equipe (SectionId + OccurrenceId + Layer + token).
4. LyricEngineShadowRouter.CloneCue preserva SectionId, OccurrenceId e Layer.
5. Teste obrigatório: primeira ocorrência idêntica omitida, segunda ocorrência continua pareada ao occurrence_id correto; divergência de Layer deve ser rejeitada.
6. NeedsReview permanece obrigatório; nenhuma promoção automática.

### Correção do teste offline estrito
Principal run #3033 / 48155987376 falhou apenas na criação da regra de firewall: o Windows rejeitou a notação de intervalo IP usada em RemoteAddress. O smoke não chegou à inferência. O run #3034 usa CIDR válidos e está em andamento. Após aprovação na Principal, aplicar a mesma regra na Equipe.


## Resultado Principal #3035 — inferência Qwen3 com saída externa bloqueada

A Principal concluiu run #3035 / 48157631054 / SHA 63af0dd14080f7eeb6b4e2a35cca2f2e17074789 com SUCCESS nos jobs cloud-worker-tests e build.

O log confirma:
- OFFLINE_EGRESS_BLOCK_ACTIVE para llama-server.exe, dotnet.exe e pwsh.exe.
- OFFLINE_NETWORK_EGRESS_BLOCKED_OK.
- LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN_LOCAL_OK.
- Runtime e Qwen3-0.6B foram verificados por SHA-256 antes do bloqueio.
- O histórico local foi recuperado pelo smoke harness.

Artefatos Principal: Windows x64 16213847209 (88.11 MB), portable 16214642850 (88.11 MB), installer 16213772354 (62.62 MB).

A Equipe ainda precisa executar exatamente o mesmo teste offline estrito. O código de teste com grupos nativos Internet/Internet6 está preparado para ser aplicado na Equipe depois da validação do lote atual da Principal.


## Pré-registro N2 — endurecer elegibilidade do benchmark humano/acústico (08/12/2026)
Portagem da correção N2 da Principal: o avaliador deve rejeitar anotação humana vazia/inválida, anotadores repetidos, adjudicador sem identidade independente, RunId duplicado, engine sem identidade e execução sem timeline comparável. Métricas ficam nulas em qualquer falha. Arquivos: LyricSyncBenchmarkService.cs e OfflineTests/Program.cs. Preservar o layout Equipe (rail direito), sem alterações em XAML, player, Android ou main. Aguardar CI exata e artefatos desta branch. Score permanece 92/100; gate estrutural não prova benchmark acústico real.


## Pré-registro N3 — comparação pareada de engines por identidade real de áudio/letra (08/12/2026)

### Lacuna identificada
O Lyravoxen já executa mVocalToolkit e Turbo-Lyrics em modo sombra, mas os resultados aparecem em painéis separados. O parser confirma caminho do arquivo, porém caminho igual não é fingerprint de conteúdo. Ainda não há comparação pareada explícita que prove que ambos os engines receberam exatamente os mesmos bytes de áudio e a mesma revisão da letra.

### Objetivo
- Criar um contrato de evidência pareada que receba SHA-256 calculado localmente do áudio e da letra para cada execução.
- Rejeitar comparação se hashes de áudio/letra divergirem, estiverem ausentes/malformados ou se os motores/timelines não forem identificáveis/validáveis.
- Quando as identidades coincidirem, comparar timelines por palavra, seção, ocorrência e camada; calcular métricas de fronteira e encaminhar ao LyricEngineShadowRouter.
- Manter NeedsReview=true e CanPromote=false em todos os casos. A comparação nunca altera a timeline original nem projeta resultado automaticamente.
- Integrar o painel IA Musical para comparar resultados mVocalToolkit e Turbo-Lyrics apenas quando ambos tiverem sido executados com o mesmo vocal stem WAV e a mesma letra exata. Exibir divergência e motivos sem ocultar resultados individuais.

### Arquivos previstos
- Novo `src/Lyravoxen.Desktop/Services/LyricEngineShadowComparisonService.cs`.
- `src/Lyravoxen.Desktop/MainWindow.AiStudioWorkspace.cs` (somente conteúdo do painel IA Musical, sem alteração da geometria global/XAML).
- `tests/Lyravoxen.OfflineTests/Program.cs` e csproj.
- Portagem seletiva idêntica nas branches Principal e Equipe.

### Testes
- Mesmo SHA de áudio + mesmo SHA de letra + timelines válidas => comparável, mas revisão obrigatória.
- Áudio diferente, letra diferente, hash malformado/ausente, timeline inválida ou engine sem identidade => comparação bloqueada.
- Refrões repetidos com SectionId/OccurrenceId/Layer são comparados por ocorrência.
- Divergência temporal e lexical aparece em métricas/diagnósticos; nenhum resultado é promovido.
- Atualização de um dos resultados invalida a comparação anterior para evitar comparar jobs de versões diferentes.

### Critério
CI terminal exata nas duas variantes, quatro artefatos verificados e diff visual sem alterações de layout. O lote cria comparação shadow reproduzível, não comprova precisão acústica PT-BR nem acrescenta pontos ao score 92/100.


## Pré-registro N4 — robustez do smoke de inferência Qwen3 (08/12/2026)
Run Equipe #3043 / `48162691833` / SHA `f948bee57ba3b04dcbf6271f1816ce6d6f2119b6`: OfflineTests e C# static checks passaram; build parou no smoke Qwen3 porque a assertion exigia token literal `LYRAVOXEN_LOCAL_OK`, enquanto o modelo respondeu `LYRAVOXEN OK.`. Correção planejada somente em `tests/Lyravoxen.OfflineTests/Program.cs`: prompt curto com sentinela `LYRAVOXEN`; validar resposta não vazia/limitada e presença da sentinela no texto e histórico, mantendo verificações de SHA, runtime ativo, histórico e bloqueio de rede. Portar às duas branches e aguardar CI terminal antes de continuar N3. Não é falha do lote N2; score musical permanece 92/100.


## Resultado N2 + N4 — Equipe (08/12/2026)
- N2 inicial SHA `f948bee57ba3b04dcbf6271f1816ce6d6f2119b6`; run #3043 / `48162691833`: cloud-worker-tests SUCCESS e OfflineTests Windows SUCCESS, mas build parou no smoke Qwen3 por assertion excessivamente literal (`LYRAVOXEN_LOCAL_OK` vs resposta `LYRAVOXEN OK.`). Falha era do teste de formato, não dos testes N2.
- N4 ajustou o smoke para validar resposta não vazia/limitada e presença do sentinela `LYRAVOXEN`, mantendo hash, inferência local e histórico. SHA `d0299e08d42ac42a8e3e45c5be323ff9f0c6ba71`; Windows build #3044 / run `48163479605` SUCCESS em cloud-worker-tests e build.
- Artefatos: Windows x64 `16219341497`, portable `16220261454`, installer `16217258193`. A paridade de chat offline agora tem evidência de CI nesta branch para o smoke atual. Score musical permanece 92/100.


## Resultado N3 — Equipe (08/12/2026)
- Run #3048 / `48164978468` / SHA `23dda379229ae73350817118abfbcf0348d619b3` SUCCESS para contrato pareado e testes unitários iniciais; execução posterior com UI #3050 / `48166270433` / SHA `5ba14d79c5b971863738f59440f1ad9b3cac58d2` SUCCESS nos dois jobs.
- Artefatos #3050: Windows x64 `16221365337`, portable `16219083709`, installer `16218808752`.
- Painel Equipe agora compara mVocalToolkit × Turbo-Lyrics somente quando SHA-256 do áudio e da letra coincidem. Comparação diagnóstica; NeedsReview obrigatório, sem promoção automática.

## Pré-registro N5 — métricas de concordância entre anotadores humanos
- Mesmo escopo da Principal: calcular comparação de todos os pares independentes de anotações com `VocalAlignmentComparisonService`; expor pair count, matched/missing/extra, lexical agreement e mediana/P95/máximo da diferença absoluta das fronteiras de palavras.
- Comparabilidade impossível => benchmark inelegível; diferenças lexicais/temporais válidas são registradas, não escondidas nem convertidas em aprovação automática. Adjudicador continua referência; NeedsReview permanece obrigatório.
- Testes com 2/3 anotadores, alinhamento igual, desvio temporal, omissões/extras e falta de interseção. Portar no serviço/testes sem alterar layout Equipe. Score permanece 92/100.


## 08/12/2026 — Lotes U1 concluído em auditoria; U2a preparado
- Confirmado #3074 Principal / 48179991322 / SHA 7f33eb048813cdb57f24dfd6c3e72354b63a9752 e #3073 Equipe / 48179854068 / SHA b21194adf84af5a17503b330775ae1559ef7ec0c: ambos jobs cloud-worker-tests e build SUCCESS.
- Lida a política AGENTS e Windows layout. Arquivos obrigatórios de retomada, histórico de Cadastro e política Principal/Equipe foram consultados; docs legados de continuidade refletem estado antigo e não substituem RETOMADA_ATUAL.
- U1 audit: HardwareCapabilityProfile tem construtor positional; AutonomousAlignmentOrchestrator usa LogicalProcessors, AvailableMemoryBytes e Avx em DetermineConcurrency; fixture OfflineTests instancia o record posicionalmente. AvailableMemoryBytes é GC TotalAvailableMemoryBytes, não RAM física livre. Não há GPU/driver/VRAM nem AVX-512 no serviço atual. Code search global não retornou resultados confiáveis; consumidores não considerados exaustivamente mapeados.
- Documento `docs/U1_HARDWARE_CONSUMER_AUDIT.md` registra achados e plano U2a.
- U2a em preparação: adição compatível de propriedades init-only SSE/SSE2/AVX-512F e métricas GC; preservar construtor existente, não mexer em scheduler, UI, layout, player, cues, projeção ou trust gate.
- Próxima ação: commitar registros de intenção nas duas branches antes da implementação; então adicionar campos e testes, validar CI nas duas variantes. U3 depende de inventário de memória por engine/modelo.


## U2a — CI de detecção aditiva de capacidades em andamento (08/12/2026)
- Código alterado somente em `src/Lyravoxen.Desktop/Services/HardwareCapabilityService.cs`: propriedades init-only compatíveis `Sse`, `Sse2`, `Avx512F`, `MemoryLoadBytes`, `HighMemoryLoadThresholdBytes`; construtor positional preservado. Recomendação textual deixou de insinuar GPU como critério não detectado.
- Teste atualizado em `tests/Lyravoxen.OfflineTests/Program.cs`: compara flags com .NET intrinsics reais e métricas com `GC.GetGCMemoryInfo()`; explicita que métricas GC não equivalem a RAM física livre. Não foram alterados csproj, scheduler N7, UI, layout, player, cues, projeção ou trust gates.
- Commits funcionais desta variante: service + fixture. HEAD U2a: `0da4a7908dc48fbc3d6560592f56e0ef954ddffe`. CI #3080 / run 48182790467: iniciada, ainda `in_progress` no último check; nenhum sucesso de build declarado. Commits intermediários #3075/#3077 e #3076/#3078 foram cancelados pelo push de correção/qualificação subsequente; não são resultados finais.
- Próxima ação: aguardar run final desta variante, ler qualquer falha real, corrigir somente causa confirmada e repetir nas duas variantes. Após ambas verdes, espelhar resultado e seguir U2b (disco/staging e GPU/backend discovery via mecanismo opcional, sem P/Invoke ad hoc) ou U3 após orçamento por modelo.



## 08/12/2026 — Retomada U2a em CI e pré-registro de lotes U2b/U2c/U3/U4/L1–L6

- Pedido do usuário: avançar no máximo de lotes possíveis sem reiniciar o projeto.
- Runs em acompanhamento: Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e; Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe. Na última consulta, cloud-worker-tests SUCCESS nas duas e job build ainda em andamento. Não iniciar push funcional até ambas terminarem, devido ao cancel-in-progress do workflow.
- U2a adiciona flags SSE/SSE2/AVX-512F e métricas GC sem alterar assinatura posicional. Métricas GC não significam RAM física livre.
- Próxima ação imediata: consultar novamente os runs. Se ambos SUCCESS, registrar resultados e iniciar U2b; se algum falhar, inspecionar logs/steps e corrigir somente causa confirmada.
- Lotes seguintes pré-registrados no roadmap: U2b armazenamento/staging; U2c provider opcional GPU/backend; U3 orçamento medido por engine/modelo; U4 fallback CPU baseline; L1 SBOM/inventário de componentes; L2–L6 licenças exatas, notices e gate de redistribuição; U6–U8 benchmarks e validação física.
- Inventário L1 preliminar inspecionou csproj, Cargo.toml, lock Python, asset_integrity.py e workflow. Dependências declaradas são pendências de auditoria; nenhuma foi juridicamente aprovada. Confirmar transitivas, pesos, artefatos e hashes.
- Alterações somente Markdown são ignoradas pelo workflow via paths-ignore; esta rodada registra intenção e evidências sem iniciar nova CI. Próximo commit de código deve esperar os runs #3079/#3080 terminais.
- Score funcional musical permanece 92/100; não há nova evidência acústica nem teste físico. Não alterar main, layouts, player, projeção, cues ou trust gates.


## 08/12/2026 — U2a validado nas duas variantes; U2b liberado para implementação
- Principal #3079 / run 48182783230 / SHA 3d24a2a29cbe3a26c2fb55bf350b8467c041291e: COMPLETED / SUCCESS; jobs cloud-worker-tests e build SUCCESS.
- Equipe #3080 / run 48182790467 / SHA 0da4a7908dc48fbc3d6560592f56e0ef954ddffe: COMPLETED / SUCCESS; jobs cloud-worker-tests e build SUCCESS.
- U2a validado em CI Windows x64 e cloud: adição de SSE/SSE2/AVX-512F e métricas GC no HardwareCapabilityProfile, preservando construtor posicional e fixture. Não certifica CPUs físicas sem AVX, não mede RAM física livre e não aumenta score musical.
- Registros documentais U/L foram atualizados nas duas branches. Equipe recebeu os documentos HARDWARE_COMPATIBILITY_MATRIX.md e AI_ENGINE_LICENSE_REGISTRY.md.
- Próximo lote autorizado pelo plano: U2b, diagnóstico passivo de armazenamento/staging, sem criar diretórios, sem alterar scheduler/UI/layout/player/projeção/cues. Arquivos planejados: HardwareCapabilityService.cs e OfflineTests/Program.cs; preservar csproj específicos de cada variante. Depois U2c provider GPU opcional e U3 orçamento por modelo.


## Artefatos CI U2a — quatro pacotes verificados (08/12/2026)
- Principal run 48182783230: app x64 artifact 16226863065 (88,144,242 bytes); portable 16227402399 (88,142,051 bytes); installer 16227374421 (62,644,938 bytes). Todos não expirados.
- Equipe run 48182790467: app x64 artifact 16228521050 (88,169,398 bytes); portable 16227563971 (88,167,654 bytes); installer 16228336365 (62,658,388 bytes). Todos não expirados.
- O workflow produziu os três artefatos por variante. O padrão de release completo considera quatro pacotes (Principal instalável/portable e Equipe instalável/portable); os nomes reais da CI publicam também o app x64 separado, e o portable é um ZIP.


## U2b — implementação Equipe enviada; CI final #3082 em andamento (08/12/2026)
- Commit funcional inicial de U2b: 9bf63e0f545e53216364eee7a2ab15f23a2c9baa (HardwareCapabilityService.cs + OfflineTests/Program.cs).
- Revisão do fixture identificou que o caminho inválido precisava conter NUL real; corrigido em 5b095d39b1ddb21a508ebf1f77a0b039468b631e.
- Run #3081 / 48184070696 no SHA inicial foi CANCELLED pelo push corretivo. Não conta como falha nem sucesso.
- Run final #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: em andamento na última consulta; cloud-worker-tests executava a etapa de Playwright mobile remote page; nenhum resultado terminal ainda.
- A implementação é diagnóstico passivo: raiz do volume, existência da pasta, estado pronto, espaço livre/total e reason code; não cria diretórios. Testes cobrem diretório existente, caminho ausente sem criação e caminho com NUL.
- Não portar para Principal até CI final Equipe SUCCESS. Se falhar, ler o step exato e corrigir a causa; preservar csproj e layout.


## U2b — Equipe CI aprovada; portagem Principal liberada (08/12/2026)
- Run final Equipe #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: COMPLETED / SUCCESS. Jobs cloud-worker-tests e build SUCCESS.
- Artefatos do run #3082: app x64 16228452151 (88,170,923 bytes); portable 16229345329 (88,168,815 bytes); instalador 16226889056 (62,652,624 bytes). Artefatos gerados e não expirados no momento da consulta.
- U2b validado na Equipe: StorageCapabilitySnapshot e GetStorageSnapshot consultam raiz do volume, existência do diretório, estado pronto, espaço livre/total e reason code; não criam pasta. Testes incluem caminho existente, staging inexistente sem efeito colateral e caminho com NUL.
- Run #3081 / 48184070696 foi cancelado pelo ajuste do fixture; não conta como falha/sucesso. Run #3082 é o resultado terminal.
- Próxima ação: portar seletivamente o mesmo contrato/testes para Principal, preservando seu csproj e layout; depois CI completa na Principal. U2c e U3 ficam aguardando esta portagem dupla.


## Próxima sequência U2b Principal + L1 inventário (08/12/2026)
- Portagem U2b Principal enviada em commit a23555ca4192eaf3d7f0718d2c7706bdc007c4d5, somente HardwareCapabilityService.cs e OfflineTests/Program.cs; construtor original preservado, sem alterações de csproj/layout.
- CI Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5 estava QUEUED na última consulta. Aguardar resultado terminal; não declarar U2b completo nas duas variantes antes de SUCCESS.
- L1 inventário preliminar: registrar manifests e artefatos conhecidos, lacunas de lock/SBOM, pesos e licenças exatas. Arquivo planejado: docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md, somente evidências observadas; sem aprovar redistribuição ou adicionar dependências.
- Evidências atuais: NuGet direto com versões fixadas no csproj; Python lock com versões, mas sem hashes; Cargo.toml sem Cargo.lock versionado; FFmpeg instalado por Chocolatey sem versão/hash fixados no workflow; uBlock Origin Lite com release fixada, mas download de LICENSE é warning não bloqueante; Qwen3/llama.cpp e Whisper têm hashes/refs fixados em código, mas licenças de pesos/runtime ainda precisam ser confirmadas.
- Depois do inventário: L2 coletar licenças oficiais e transitivas; L3 auditar FFmpeg/codec e redistribuição; L4 notices; L5 trust gate; L6 CI gate. Não mexer no pacote para distribuição até revisão.


## Continuidade após portagem U2b Principal e L1 preliminar (08/12/2026)
- U2b Equipe está aprovado no run #3082 / 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e; artefatos app/portable/installer foram publicados.
- Portagem Principal enviada em SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5. Run #3083 / 48185155456 estava IN_PROGRESS na última consulta, job cloud-worker-tests executando Test mobile remote page; nenhum resultado terminal ou artefato ainda. Não declarar U2b duplo concluído.
- Criado docs/L1_COMPONENT_INVENTORY_PRELIMINARY.md nas duas branches. L1 parcial: NuGet direto, Python lock, Cargo.toml, Turbo-Lyrics/PT checkpoint, Whisper model, Qwen3/llama.cpp, uBlock, FFmpeg e artefatos observados. Bloqueadores registrados: Cargo.lock ausente, NuGet transitive lock/SBOM ausentes, Python lock sem hashes, FFmpeg sem versão/hash, licença de extensão não bloqueante, pesos/licenças por confirmar, SHA-256 de pacotes finais pendente.
- Próxima ação: concluir #3083; se SUCCESS, U2b duplo aprovado. Depois L2 coletar licenças upstream exatas; L3 fixar Cargo/FFmpeg; L4 SBOM/notices; L5 trust integration; L6 gate de release. U2c GPU só após escolher provider confiável sem dependência obrigatória; U3 só após medir requisitos reais de cada engine.
- Nenhuma alteração em main, layouts, player, projeção, cues, trust gates ou score funcional musical. Não aumentar 92/100 com testes de infraestrutura.


## L2 — coleta inicial de licenças upstream (08/12/2026)
- Foram encontrados arquivos de licença nos repositórios upstream/tag correspondentes para: whisper.net 1.8.1 (MIT, blob e04c158810e2f9ba197799f417611a8f6a6943bf); .NET runtime v8.0.0 (MIT, blob 984713a49622a96da110443c15477613bc12656b); adblock-rust v0.13.6 (MPL-2.0, blob d0a1fa1482eea82e19510e7920cbe3a03e41f691); llama.cpp b13077 (MIT, blob e7dca554bcb802f98408383a864404e3aa4eacca); faster-whisper v1.2.1 (MIT, blob 2d92330dc294fea86caf785fa626d22917850141); CTranslate2 v4.9.2 (MIT, blob aaa6a320e1facba1a794fdfe084ded21ee350c9b); ONNX Runtime v1.32.0 (MIT, blob 48bc6bb4996ac924359e8e28b9ae88970e5ed3fc); Transformers v4.57.6 (Apache-2.0, blob 68b7d66c97d66c58de883ed0c451af2b3183e6f3); PyTorch v2.15.0 (LICENSE file found, full package/third-party review pending).
- Essa coleta identifica arquivos upstream, mas ainda não autoriza redistribuição dos pacotes binários exatos nem dos pesos. Verificar pacote NuGet/wheel/crate efetivamente consumido, transitive dependencies, notices, exceções e build flags.
- Tentativas de localizar NAudio 2.2.1 e QRCoder 1.6.0 por refs/repositórios candidatos não retornaram arquivo de licença verificável; manter pending, sem inferir.
- WebView2, Whisper.net native runtimes, PyAV, numpy, soxr, Hugging Face model checkpoints, Qwen3 weights e Whisper weights ainda exigem revisão individual. O upstream license de uma biblioteca não cobre automaticamente pesos, runtime nativo ou dependências incluídas.
- Próximo passo: consolidar essas evidências no arquivo L2, continuar coleta de pacotes faltantes e obter metadados NuGet/PyPI/Cargo com hashes e SPDX; manter gate de distribuição fechado.


## L2 — evidência de modelos e pesos atualizada (08/12/2026)
- Qwen3-0.6B-GGUF: revisão exata 8e42d41f70cb6c571f58c3f31bd9287b372d97cc mostra licença Apache-2.0 no model card; arquivo Q4_K_M está presente na revisão. Falta arquivar LICENSE/hash do arquivo realmente baixado.
- Wav2Vec2 PT: model card informa Apache-2.0; workflow fixa revisão 634ac655299b e o card identifica Common Voice 6.1 como fonte de treino/validação. Licença/proveniência do dataset ainda precisa ser revisada.
- Whisper ggml-base: o repositório de modelos sandrohanea/whisper.net é marcado model-specific; licença MIT do binding não se transfere automaticamente aos pesos. A licença específica da revisão v4 e atribuição de origem continuam pendentes.
- Evidências e fontes foram registradas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md nas duas branches. Nenhum modelo foi baixado ou redistribuído nesta coleta; nenhum status approved foi concedido.


## L2a / U4 — metadados NuGet e requisito F16C registrados (08/12/2026)
- NuGet oficial confirma Microsoft.Web.WebView2 1.0.2903.40 com licença Microsoft de condições semelhantes a BSD-3-Clause; NAudio 2.2.1 MIT; QRCoder 1.6.0 MIT; System.Speech 8.0.0 MIT. NAudio declara subpacotes transitivos (Asio/Core/Midi/Wasapi/WinForms/WinMM); inventário de restore continua pendente.
- Whisper.net NuGet 1.8.1 descreve runtime CPU x86/x64 exigindo AVX, AVX2, FMA e F16C; Whisper.net.Runtime.NoAvx é indicado para CPUs sem AVX. A aplicação inclui ambos os runtimes, mas ainda falta comprovar seleção automática em hardware sem AVX.
- WhisperDiagnostics.cs já detecta F16C por CPUID, mas HardwareCapabilityProfile não expõe F16C ainda. Registrar como lacuna U4; qualquer alteração deve ser pré-registrada e validada nas duas variantes.
- Evidências e URLs foram adicionadas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Licença do pacote e licença de pesos continuam separadas.


## U2b — ambas variantes aprovadas; U4a F16C pré-registrado (08/12/2026)
- Principal #3083 / run 48185155456 / SHA a23555ca4192eaf3d7f0718d2c7706bdc007c4d5: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Principal: app x64 16227453950 (88,145,729 bytes); portable 16226809924 (88,142,586 bytes); installer 16229047693 (62,641,167 bytes).
- Equipe #3082 / run 48184125619 / SHA 5b095d39b1ddb21a508ebf1f77a0b039468b631e: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app x64 16228452151 (88,170,923 bytes); portable 16229345329 (88,168,815 bytes); installer 16226889056 (62,652,624 bytes).
- U2b completo nas duas variantes: diagnóstico passivo de volume/staging; não cria diretório; testes cobrem caminho existente, ausente e NUL.
- Próximo sublote U4a pré-registrado: expor F16C no HardwareCapabilityProfile, usando X86Base.CpuId com guarda X86Base.IsSupported e AVX; comparar fixture com a mesma consulta CPUID. Preservar construtor posicional, scheduler e runtime selection. Arquivos: HardwareCapabilityService.cs e OfflineTests/Program.cs nas duas variantes. Não alterar WhisperDiagnostics nem escolher runtime até testar.
- Depois U4a: validar CPU sem AVX fisicamente/em runner especializado; avaliar se runtime NoAvx é realmente selecionado. U2c GPU continua pendente de provider Windows suportado e não deve ser simulado.


## L2b — uBlock Origin Lite GPL-3.0 confirmado (08/12/2026)
- Tag upstream 2026.1124.1811 em uBlockOrigin/uBOL-home contém LICENSE; blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; texto GNU GPL v3.
- Workflow atual baixa LICENSE, mas falha gera warning não bloqueante. L6 deve tornar ausência de LICENSE um erro para release e verificar ZIP/hash/versão. Ainda não foi inspecionado o ZIP final para confirmar inclusão do arquivo.
- Registro completo em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Não marcar redistribuição aprovada até revisar obrigações do GPL-3.0 e pacote exato.


## L6 — release uBlock com digest oficial pré-validado (08/12/2026)
- GitHub Release oficial uBlockOrigin/uBOL-home tag 2026.1124.1811 informa asset Edge ZIP ID 788304214, 9,127,340 bytes, SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647.
- LICENSE no tag tem blob SHA f288702d2fa16d3cdf0035b15a9fcbc552cd88e7 e texto GPL-3.0.
- L6 proposto: workflow deve verificar size/SHA-256 do ZIP, exigir LICENSE, verificar licença/versão e gerar notice; qualquer ausência/falha deve bloquear artefato de release. Não aplicado ainda para não cancelar os runs U4a em andamento.
- Evidência registrada em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## L2d — origem Common Voice do Wav2Vec2 documentada (08/12/2026)
- Model card Wav2Vec2 PT usa Common Voice 6.1 para treino/validação. Documentação oficial Mozilla declara datasets de idioma CC0-1.0, salvo exceção específica de dataset de domínio; a revisão histórica 6.1 ainda precisa de confirmação arquivada.
- O modelo treinado continua marcado Apache-2.0 pelo publisher. Não confundir licença do dataset com licença do modelo.
- Fontes e ressalvas em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md. Status da origem dataset: provisoriamente CC0, pendente validação da revisão exata.


## L2e — peso Whisper base com hash correlacionado ao mirror MIT (08/12/2026)
- ggml-base.bin fixado no código: 147,951,465 bytes / SHA-256 60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe.
- O mesmo tamanho/hash é exibido para ggml-base.bin no mirror ggerganov/whisper.cpp, cuja página declara MIT. O mirror sandrohanea/whisper.net informa model-specific e ressalta que a licença do binding não se aplica automaticamente aos pesos.
- Estado: evidência MIT declarada para bytes idênticos; confirmar hash no download v4 real e preservar NOTICE/atribuição antes de aprovação final. Detalhes em docs/L2_UPSTREAM_LICENSE_EVIDENCE.md.


## U4a — F16C Equipe aprovado; Principal em validação (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe: app x64 16227784958 (88,171,128 bytes); portable 16230530243 (88,169,378 bytes); installer 16230585293 (62,654,773 bytes).
- Alteração aditiva: HardwareCapabilityProfile.F16C via X86Base.CpuId(1,0).Ecx bit 29 com guards X86Base.IsSupported e Avx.IsSupported; fixture valida contra a mesma consulta CPUID. Construtor posicional preservado; nenhum runtime é selecionado/ativado por esse campo ainda.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: na última consulta cloud-worker-tests SUCCESS e build ainda em execução no passo Build Windows installer. Não declarar U4a duplo concluído até terminal SUCCESS.
- Próxima sequência após #3085: registrar resultado duplo, então aplicar L6 ao workflow para validar SHA-256 e LICENSE do uBlock Edge; depois investigar seleção Whisper NoAvx e orçamento por engine.


## U4a — F16C aprovado nas duas variantes (08/12/2026)
- Equipe #3084 / run 48186541828 / SHA b7ad42a8e3add3a97264cabe1d60090fa0ab959c: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16227784958, portable 16230530243, installer 16230585293.
- Principal #3085 / run 48186689250 / SHA 2911391b595d821eaf2faee4c4065ea52bb1407d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos: app 16230275789, portable 16230485441, installer 16229912906.
- F16C agora faz parte do HardwareCapabilityProfile via CPUID guardado; fixture aprovado nas duas variantes. Isso só reporta capacidade; não altera runtime selection, scheduler ou score musical.
- L6 liberado para implementação: workflow precisa validar digest oficial do uBlock Edge ZIP (9,127,340 bytes; SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647), exigir LICENSE GPL-3.0 no tag 2026.1124.1811 e falhar se arquivo ausente. Gerar notice e preservar origem. Fazer alteração equivalente nas duas branches, validar CI; não alterar main.


## L6 — gate uBlock aplicado; CI dupla em andamento (08/12/2026)
- Equipe workflow commit a343684c9527158b8e9351a0a1f2dec2fabb29da; run #3086 / 48188137695.
- Principal workflow commit 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6; run #3087 / 48188193448.
- A etapa agora fixa o ZIP Edge por tamanho 9,127,340 e SHA-256 9f40380e26662ef755848106862dce7820c3f4541a21abc16778e5832a08b647; confere versão do manifest; exige LICENSE GPL-3.0; verifica Git blob SHA-1 f288702d2fa16d3cdf0035b15a9fcbc552cd88e7; copia LICENSE e cria THIRD_PARTY_NOTICES.txt. Falhas interrompem o build em vez de warning.
- Não declarar L6 concluído até #3086 e #3087 SUCCESS e inspecionar os artefatos para confirmar presença de LICENSE/THIRD_PARTY_NOTICES.
- Não alterar main. Nenhum score musical foi alterado.


## L3 — auditoria de lockfiles e runtimes de mídia pré-registrada (08/12/2026)
- Achados: Cargo.lock não está versionado em native/adblock; workflow executa cargo build sem --locked e cache key usa apenas Cargo.toml. NuGet usa versões diretas fixas mas não foi encontrado packages.lock.json nem RestoreLockedMode. Python lock enumera versões diretas/transitivas e pip usa --no-deps + pip check, porém não fixa hashes de wheels. FFmpeg é instalado por Chocolatey latest somente no workflow Turbo-Lyrics Windows CPU Compatibility, sem versão/hash/buildconf; esta evidência não prova que FFmpeg seja incluído no publish principal. PyAV 18.1.1 e codecs nativos exigem revisão própria.
- L3a: inventariar grafo NuGet restaurado, Cargo e Python com versões, origem e SHA-256; gerar SBOM por artefato.
- L3b: introduzir Cargo.lock e --locked, packages.lock.json e RestoreLockedMode, Python hashes por plataforma e ffmpeg version pin/hash após decidir versão e redistribuição. Alterar apenas após teste de compatibilidade e revisão de tamanho/licenças.
- L3c: capturar ffmpeg -version e -buildconf, identificar codecs/licenças e confirmar se DLLs/libav* entram no publish ou no ambiente do usuário.
- Arquivo de auditoria planejado: docs/L3_LOCKFILE_AND_MEDIA_RUNTIME_AUDIT.md. Sem mudança funcional nesta etapa.


## U3 — auditoria de orçamento por engine/modelo pré-registrada (08/12/2026)
- Código atual: AutonomousAlignmentOrchestrator.DetermineConcurrency usa limites genéricos fixos: 1 worker se <=2 processadores lógicos, AvailableMemoryBytes <8 GiB ou sem AVX; senão limite 2 workers abaixo de 16 GiB e 4 acima, limitado a metade dos logical processors e RequestedMaximumConcurrency.
- AvailableMemoryBytes é GC.GetGCMemoryInfo().TotalAvailableMemoryBytes (orçamento do runtime gerenciado), não RAM física livre do Windows. O profile agora também expõe MemoryLoadBytes/HighMemoryLoadThresholdBytes, igualmente métricas do GC.
- IsEligible não avalia requisitos de RAM/VRAM/disco/ISA por engine; RunAsync cria staging directory diretamente; EngineExecutorContract limita timeout e saída, não memória. U2b só adicionou snapshot de disco, ainda não integrado ao orquestrador.
- U3a: documentar requisitos declarados por engine/modelo/runtime e hashes; distinguir mínimo documentado, recomendado pelo fornecedor e pico medido em benchmark.
- U3b: coletar RAM física disponível via provider Windows seguro e manter métricas GC separadas; integrar StorageCapabilitySnapshot antes de criar staging, sem criar pasta em diagnóstico e com erro explícito no run.
- U3c: perfis adaptativos por engine com orçamento de memória/armazenamento, concurrency e fallback; valores numéricos só após benchmark de baixa/média/alta capacidade.
- U3d: testes com pressão de memória, disco cheio/indisponível, engines incompatíveis e fallback CPU; nunca bloquear inicialização do app por GPU ausente.
- Arquivo de auditoria planejado: docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md. Sem alteração de scheduler nesta etapa.


## U4b — risco de seleção do Whisper sem F16C identificado e pré-registrado (08/12/2026)
- Fonte exata Whisper.net v1.8.1: RuntimeOptions.cs define ordem padrão CPU seguida de CpuNoAvx; NativeLibraryLoader.IsRuntimeSupported exclui CPU runtime se faltar AVX, AVX2 ou FMA, mas não verifica F16C.
- A documentação NuGet v1.8.1 exige AVX, AVX2, FMA e F16C para Whisper.net.Runtime em x86/x64; Runtime.NoAvx é o fallback para CPUs sem AVX.
- O Lyravoxen já detecta F16C em WhisperDiagnostics e o profile U4a agora também expõe F16C, mas o app ainda chama WhisperFactory.FromPath sem ajustar RuntimeOptions.RuntimeLibraryOrder. Isso deixa risco específico de CPU que tenha AVX/AVX2/FMA, mas não F16C.
- U4b planejado: política pura de seleção para x86/x64; se faltar qualquer uma das quatro instruções, forçar RuntimeLibrary.CpuNoAvx antes da primeira WhisperFactory; em CPU com todas, manter Cpu e CpuNoAvx como fallback; ARM/ARM64 mantém ordem padrão. Testar policy com perfis sintéticos e preservar a seleção global antes da primeira factory.
- Não adicionar CUDA/Vulkan/OpenVINO; não alterar trust gate, modelo, player ou sincronismo. A implementação só pode ser enviada depois de #3086/#3087 terminarem, para não cancelar L6.


## U4b — implementação de seleção segura Whisper pré-registrada (08/12/2026)
- L6 foi confirmada SUCCESS nas duas variantes (#3086 Equipe / 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da; #3087 Principal / 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6). Ambos jobs cloud-worker-tests e build SUCCESS; três artefatos por variante foram gerados e permanecem não expirados.
- Próxima alteração de código autorizada pelo roteiro existente U4b: criar política pura de seleção Whisper x86/x64 que exige AVX+AVX2+FMA+F16C para runtime Cpu; quando faltar qualquer flag, selecionar somente CpuNoAvx antes da primeira WhisperFactory; quando todas existirem, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva a ordem upstream.
- A configuração global só pode ocorrer antes da primeira factory; se RuntimeOptions.LoadedLibrary já estiver definido, não alterar runtime carregado e registrar estado. Não forçar runtime por ForcedRuntimeLibrary.
- Arquivos planejados: novo WhisperRuntimeSelectionPolicy.cs; WhisperDiagnostics.cs; OfflineTests Program.cs e csproj (adicionar somente link do policy, preservando diferenças entre branches); docs U4b, roadmap, retomada e memória. Sem UI/XAML/player/projeção/cues/scheduler/trust gate.
- Testes sintéticos cobrirão x64 completo, ausência individual de AVX/AVX2/FMA/F16C, ARM64 e estado já carregado. CI Windows não substitui teste físico em CPU antiga. Score musical permanece 92/100.


## 08/12/2026 — Lotes B/H: latência bíblica e ativação do Holyrics pré-registrados
- Pedido do usuário: reduzir o atraso perceptível ao avançar/retroceder versículos com saída Holyrics e impedir que o acionamento do Holyrics faça piscar a barra de tarefas nas telas externas de projeção.
- Base funcional de referência: L6 validado em ambas as variantes — Principal run #3087 / 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6; Equipe run #3086 / 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da. Ambos os jobs cloud-worker-tests e build SUCCESS.
- Diagnóstico de código confirmado na Principal: MainWindow.xaml.cs espera 110 ms na seleção e, ao navegar capítulo, recarrega a Bíblia; StepBibleVerseAsync projeta em cada passo. HolyricsClient.ShowBibleVerseAsync adquire QuickPresentationGate, fecha/consulta apresentações rápidas, chama API GetCurrentQuickPresentation/CloseCurrentQuickPresentation, envia WM_CLOSE para janelas rápidas, aguarda 140 ms e então chama ShowVerse com quick_presentation=true. Este ciclo repetido é forte candidato para o lag observado e também pode explicar janela/ativação perceptível. Não está demonstrado que seja a causa única do piscar.
- Lote B1: medir/isolar latência em cada fase HTTP/Win32; remover round-trips e delays desnecessários quando nenhuma janela rápida existe; preservar serialização e fallback seguro. B2: avaliar atualização contínua/reutilização de apresentação apenas após confirmar suporte/documentação/versão do Holyrics; ao sair/limpar, fechar apresentação rápida explicitamente. B3: testes de debounce, navegação rápida, mudança de capítulo e erros/timeouts.
- Lote H1: auditar NativeWindows, ciclo de janelas do Holyrics e qualquer ativação/foreground. Identificar HWND/títulos/classes/processos efetivos em ambiente de teste; evitar chamada SetForegroundWindow ou mecanismo que roube foco. H2: projetar modo sem ativação para janelas auxiliares apenas se compatível com o comportamento do Holyrics; preservar a janela principal e o foco do operador. H3: testes multi-monitor/tela cheia/Taskbar com telas externas.
- Arquivos potenciais (não todos autorizados até revisão do diff): src/Lyravoxen.Desktop/MainWindow.xaml.cs (navegação e atualização de estado), src/Lyravoxen.Desktop/Integration/HolyricsClient.cs (protocolo de projeção), src/Lyravoxen.Desktop/Services/NativeWindows.cs (enumerar/fechar/diagnosticar janelas), MainWindow.Help.cs (ajuda Bíblia, se o fluxo mudar), OfflineTests/Program.cs (testes puros de política) e documentação específica.
- As duas branches possuem o mesmo conteúdo em HolyricsClient.cs, NativeWindows.cs e MainWindow.BibleKeys.cs nesta auditoria; MainWindow.xaml.cs e MainWindow.Help.cs divergem e deverão receber portagem seletiva, sem copiar layouts ou substituir XAMLs.
- Decisão de implementação: não forçar SetForegroundWindow nem alterar estilo HWND cegamente. Documentação Microsoft confirma que Windows pisca a barra quando um processo não pode assumir o foreground; documentação Holyrics confirma suporte nativo a projeção e apresentação de versículos, mas a semântica exata de ShowVerse/quick_presentation ainda requer validação da versão instalada. Fontes: Microsoft SetForegroundWindow https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setforegroundwindow ; Holyrics Features https://holyrics.com.br/tips/features.html .
- Aceite: CI Worker + Windows build nas duas variants; testes focados; comparar arquivos comuns; gerar artefatos de ambas. Teste físico pendente com Holyrics, duas telas, barra de tarefas e troca rápida de versículos.
- Métrica de sincronismo musical permanece 92/100; estes lotes não representam evidência acústica.


## L6 — validação terminal e artefatos confirmados (08/12/2026)
- Equipe #3086 / run 48188137695 / SHA a343684c9527158b8e9351a0a1f2dec2fabb29da: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16230052058 (88,171,635 bytes; digest SHA-256 0e364ff4a3a01c02fcf4619efe4c5e25edb8205d3302ebd166bb2e0402ffba50); portable 16230621363 (88,169,760 bytes; digest d6b5b3ff6a65f339ff62523df93d980d9c8b5e9083f4679cc48fa57de54963ee); installer 16231646139 (62,658,063 bytes; digest 8aca6164c98cd8536e9931f93adaef8d0a9576a8c8e9c14a2aa8740bd83a9153).
- Principal #3087 / run 48188193448 / SHA 01b6993cfc8ecd9f66b965c98b618c80f2aeb0a6: COMPLETED/SUCCESS; jobs cloud-worker-tests e build SUCCESS. Artefatos não expirados: app 16229794679 (88,146,412 bytes; digest 03c6f3b3d183190af4137d09ddabc312daa1f8da7580e6f88b81e2c747708235); portable 16231845139 (88,142,979 bytes; digest ab2760a73ab304e60944882674f0179b31706eafea08dfeef3a65cc864414228); installer 16231095681 (62,642,365 bytes; digest 51f60c8863d85bef5269506c342b2736f0c9c4319787baa42ad6867b4d4582cb).
- O workflow verifica ZIP oficial do uBlock Edge por tamanho e SHA-256, versão do manifest, LICENSE GPL-3.0 e blob SHA-1; inclui LICENSE e THIRD_PARTY_NOTICES no diretório de publicação. Os jobs verdes comprovam o fluxo de build, não substituem inspeção interna do conteúdo dos ZIPs de artefato.
- L6 fica concluído quanto ao gate de build e geração dos artefatos; inspeção do conteúdo empacotado dos quatro pacotes continua como verificação de distribuição separada.


## U4b — portagem Principal enviada; validação de CI em andamento (08/12/2026)
- Pré-registro: commits documentais já existentes em Principal (RETOMADA/MEMORIA), além do escopo U4b anterior.
- Commits funcionais em Principal, na ordem: política `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração Whisper `7668f97c845167b933c74a08c7f30440f479a81a`; csproj offline tests `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- A política e integração já existiam na Equipe; a Principal foi portata seletivamente. Os testes adicionados cobrem CPU x64 completa, ausência individual de AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. Releitura da árvore confirmou que o método de teste e sua invocação aparecem uma vez e que o csproj inclui o novo arquivo.
- Principal build: run #3093 / 48191338745, SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77. No último ponto consultado: job cloud-worker-tests ainda em progresso; offline tests, Help coverage, C# static checks, AI parity, assets, WhisperX evaluator e worker passaram; Playwright em curso. Build Windows ainda não apareceu (aguarda Worker).
- Equipe build: run #3089 / 48190725609, SHA a906b6fff07fec957beb1c02ff9421eef08a9faf. Worker SUCCESS. Build passou por testes offline transacionais, Qwen3 local, restore, Rust/adblock, publish, assets, uBlock/manifest/licenças, timeline e portable. Última consulta: upload x64 e portable SUCCESS; instalador Inno Setup em progresso.
- Não iniciar novos pushes em nenhuma branch até runs terminais, pelo `cancel-in-progress` do workflow.
- Nenhum teste físico CPU antiga foi executado. Score musical segue 92/100.


## U4b — implementação enviada nas duas variantes; CI em validação (08/12/2026)
- Equipe código/testes: commit inicial `ad90606b89f7710cc203544d19a775180655c7f7`; correção do namespace do teste `a906b6fff07fec957beb1c02ff9421eef08a9faf`. Run #3089 / 48190725609 / SHA a906b6... COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal foi portada seletivamente em quatro commits: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: cloud-worker-tests SUCCESS; build Windows em andamento. Nenhum artefato Principal ainda.
- Os testes sintéticos cobrem x64 completo, ausência individual AVX/AVX2/FMA/F16C, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Score musical permanece 92/100.
- Não enviar novos commits de código até o run #3093 terminar, devido a cancel-in-progress. Após terminal, registrar artefatos e concluir a validação dupla; depois iniciar próximo lote independente.


## U4b — CI dupla concluída com sucesso (08/12/2026)
- Equipe #3089 / run 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits de código/testes: `ad90606b89f7710cc203544d19a775180655c7f7` e `a906b6fff07fec957beb1c02ff9421eef08a9faf`.
- Artefatos Equipe não expirados: app 16231514759 (88,173,150 bytes; SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea); portable 16230843384 (88,170,828 bytes; SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252); installer 16231153260 (62,661,785 bytes; SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d333171e9c06f094ae193451a062).
- Principal #3093 / run 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Commits funcionais: policy `95cc97d7f0cd6b3c541f5b4f9fcaefee544c2c3f`; integração `7668f97c845167b933c74a08c7f30440f479a81a`; csproj `4687823b34c7ffcc05046108fc5a312b492b6112`; testes `9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77`.
- Artefatos Principal não expirados: app 16230543853 (88,148,061 bytes; SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af); portable 16230244327 (88,145,117 bytes; SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36); installer 16232655470 (62,647,468 bytes; SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f).
- Política implementada: x86/x64 exige AVX+AVX2+FMA+F16C para Cpu; se faltar qualquer flag, RuntimeLibraryOrder contém somente CpuNoAvx; se completo, Cpu seguido de CpuNoAvx; ARM/ARM64 preserva ordem padrão. Configuração antes de WhisperFactory; não usa ForcedRuntimeLibrary e não reconfigura runtime já carregado.
- Testes sintéticos passam para CPU completa, ausência individual de cada flag, ARM64 e runtime já carregado. CI não certifica CPU física sem AVX/F16C. Testar fisicamente em i5/Xeon disponível continua pendente.
- U4b está concluído em código e CI nas duas variantes. Score de sincronismo musical permanece 92/100; nenhuma evidência acústica nova foi gerada.

## 09/12/2026 00:02 — U4b encerrado; próximo foco B/H
- U4b validado nas duas variantes: Principal run #3093 / 48191338745 / SHA 9f0f5a6b7571cdab4eb5932d73ee3324cbb29c77 COMPLETED/SUCCESS; Equipe run #3089 / 48190725609 / SHA a906b6fff07fec957beb1c02ff9421eef08a9faf COMPLETED/SUCCESS. Worker + Windows build verdes em ambas.
- Principal artefatos: x64 16230543853 / 88,148,061 bytes / SHA-256 ec1a7da715611a5a75aebd97e122f0cbe779c3be853136ae70145a68d51078af; portable 16230244327 / 88,145,117 bytes / SHA-256 2adc8c33993934b46b9f92b509be3d768d8820a410c1db17e0161a4aad2d3a36; installer 16232655470 / 62,647,468 bytes / SHA-256 49c7d9781eeff345d8d063ace80ca45aa04d95e16ccbe5d51322f5a8e3833e2f.
- Equipe artefatos: x64 16231514759 / 88,173,150 bytes / SHA-256 3ea8ee268f71dab24cffd72c33b4ed4fc6862ab40e49d0b13a55bdd0ad64d1ea; portable 16230843384 / 88,170,828 bytes / SHA-256 c842542901fd966f7fe9187ea97cb1eb08823bff98c715902a0d3ddb403b7252; installer 16231153260 / 62,661,785 bytes / SHA-256 984d3fbbdfd07ca13b39da2b57cc6f6dd037d3331719e06f094ae193451a062.
- U4b altera apenas seleção de runtime Whisper e testes; sem layout/player/cues/trust gate. Score musical continua 92/100. CI sintético não substitui teste físico em CPUs antigas.
- Lote B/H: diagnóstico já gravado em docs/LOTES_B_H_BIBLIA_HOLYRICS_LATENCIA_E_TASKBAR_2026-12-08.md. Causa candidata confirmada de lag: debounce 110 ms, e cada ShowBibleVerseAsync chama limpeza de quick presentation; a limpeza executa chamadas HTTP GetCurrentQuickPresentation/CloseCurrentQuickPresentation, WM_CLOSE, espera fixa 140 ms e nova verificação antes de ShowVerse quick_presentation=true. Provável fonte de latência e cintilação, mas sem comprovação como causa única.
- Tarefa seguinte: Lote B1 instrumentar duração de cada fase; B2 reduzir round-trips/delay quando não há popup ativo; não reusar popup sem confirmar API compatível. Lote H1 identificar origem da ativação/taskbar; evitar SetForegroundWindow forçado; H2 não alterar estilo de janela que pertença ao Holyrics sem prova. Executar changes em Principal/Equipe, preservando XAML e testando os dois layouts.
- Não declarar lag/taskbar corrigidos até teste manual com Holyrics, duas telas externas e navegação rápida de versículos. Não alterar main.

## U3a — catálogo factual de requisitos por engine/modelo pré-registrado (08/12/2026)
- Após U4b SUCCESS nas duas variantes, iniciar inventário técnico U3a sem alterar scheduler nem limiares. Escopo: separar requisitos documentados pelo fornecedor, configuração atual do Lyravoxen, medições CI disponíveis e dados desconhecidos para Whisper.net/NoAvx, WhisperX/Wav2Vec2 PT, Turbo-Lyrics/Wav2Vec2 PT e Qwen3 Chat/llama.cpp.
- Fontes internas: csproj, WhisperDiagnostics/WhisperRuntimeSelectionPolicy, WhisperXSetupService, scripts de preparação/verificação, TurboLyricsLocalService, lock Python, workflow de compatibilidade, LocalChatRuntimeService e contratos N7. Fontes oficiais só podem preencher requisitos quando vinculadas à versão/tag/hash exatos.
- Arquivos planejados: atualizar docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md e docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md; registrar em RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md.
- Cada engine receberá status explícito: documentado, CI, medido ou desconhecido; não inventar RAM/VRAM mínima, pico de memória ou compatibilidade por família CPU. Não alterar DetermineConcurrency, contratos de execução, trust gate, player, cues ou layouts.
- Critério: catálogo identifica o que já pode ser afirmado e lista lacunas mensuráveis para U3b/U3c/U6. Score musical permanece 92/100.


## U3a concluído; U3b pré-registrado (08/12/2026)
- U3a registrou requisitos documentados e lacunas de Whisper.NET/NoAvx, WhisperX/Wav2Vec2 PT, Turbo-Lyrics/Wav2Vec2 PT, Qwen3 Chat/llama.cpp e parser mVocalToolkit em docs/U3_ENGINE_RESOURCE_BUDGET_AUDIT.md, espelhado nas duas variantes.
- Não foram inventados limites de RAM/VRAM nem picos de consumo. Qwen3 Chat foi explicitamente separado de ASR/forced alignment; parser mVocalToolkit não foi tratado como engine em execução.
- U3b planejado para adicionar snapshot de RAM física disponível/total por provider Windows suportado, com estado desconhecido seguro fora do Windows/falha de consulta; manter métricas GC separadas. Integrar snapshot U2b ao staging antes de criar diretório e bloquear apenas volume indisponível/sem espaço livre, sem threshold estimado de espaço por engine.
- Arquivos planejados U3b: HardwareCapabilityService.cs, AutonomousAlignmentOrchestrator.cs, OfflineTests/Program.cs e docs de continuidade; preservar construtor posicional, não mudar scheduler para valores por modelo ainda, não tocar UI/layout/player/cues/trust gate.
- Testes: provider Windows no runner, estado unknown em plataforma não suportada/falha simulada, volume ausente/sem espaço e staging que não deve ser criado em falha. Testes de memória não substituem benchmark de engine. Score musical permanece 92/100.


## U3b — correção pontual do static checker pré-registrada (09/12/2026)
- Equipe run #3099 / 48192911804 / SHA d4f7b354faf5af8c936e65a670943469af72144a: cloud-worker-tests falhou no step C# static checks; teste offline e Help coverage passaram; build Windows foi skipped.
- Log exato: tests/csharp_lint.py classificou os atributos padrão .NET `[MarshalAs(...)]` e `[StructLayout(...)]` em HardwareCapabilityService.cs como chamadas sem definição. Não foi reportado erro de compilação C# nem falha funcional no teste offline.
- Correção planejada: acrescentar somente `MarshalAs` e `StructLayout` ao conjunto restrito de atributos/keywords conhecidos do linter; manter as verificações restantes inalteradas. Depois repetir CI Equipe; não portar U3b para Principal até sucesso terminal.
- Arquivo adicional previsto: tests/csharp_lint.py. Não alterar o comportamento do provider, scheduler ou trust gate nesta correção.

## B1/H1 — alteração de foco enviada; validação CI em andamento (09/12/2026)
- Removida somente a chamada pós-projeção a BringToFrontAsync em MainWindow.xaml.cs. O método permanece no código, mas sem chamadas nesse caminho; não alterar o PinTop manual. XAML/layout intocados.
- Ajuda foi atualizada nas duas variantes para manter a explicação original de limpeza de quick presentations/permissões e acrescentar que Lyravoxen preserva o foco atual sem reativar a janela automaticamente.
- Principal: commit funcional `94b8ad0ec0c0a07e35e178905ce52cdee28122b1`, commit Ajuda atualizado `9cbe418f41f8064ce966ee58a7053ffc40ffca9d`; run #3101 / 48193250216 em andamento, último estado Worker/testes offline em execução.
- Equipe: commit funcional `a3950d4b6562d5ab95f359d3436a8a3b41c15894`, commit Ajuda `501b38dbb7fc182fb1a6faa752930d56f0f31379`; run #3102 / 48193256495 em andamento, Worker em execução.
- Runs #3098/#3099 falharam por causa de lint: Principal Ajuda tinha perdido a frase de prevenção de quick windows/permissões; Equipe U3b tinha atributos MarshalAs/StructLayout não reconhecidos por csharp_lint.py. Ajuda restaurada com conteúdo compatível; lint recebeu commit independente 'recognize standard interop attributes'. Builds finais ainda pendentes.
- Nenhum teste real com Holyrics/multimonitor foi feito. Mudança apenas elimina a reativação repetida do Lyravoxen, não prova que o Holyrics não pisque por abrir sua quick presentation. Lotes B2/H2 continuam pendentes.
## 09/12/2026 — B1/H1 foco não intrusivo validado por CI nas duas variantes
- Correção: removida a chamada a BringToFrontAsync após cada ShowBibleVerseAsync. Isso evita duas tentativas atrasadas de trazer o Lyravoxen à frente (300 ms e 800 ms), alternar Topmost/Activate e forçar foco ao campo Bíblia. Método auxiliar permanece sem chamadas nesse fluxo; XAML e layout não foram alterados.
- Ajuda manteve a explicação de GetCurrentQuickPresentation, CloseCurrentQuickPresentation, fallback de janelas rápidas, permissões do token e proteção contra acúmulo; acrescenta a preservação do foco do operador.
- Principal run #3101 / 48193250216 / SHA 9cbe418f41f8064ce966ee58a7053ffc40ffca9d: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos não expirados: x64 16231909023, 88,148,093 bytes, SHA-256 6a74662625d9ebdc5238ffb1d0a676df556b3c3201a09f9ceaf0430d4583c335; portable 16233915634, 88,145,803 bytes, SHA-256 c4be925098be4f625f35cce1f2b10bf3c28caf5be79fb5e247000f88908edf76; installer 16233290786, 62,649,436 bytes, SHA-256 10cfc448057a0a75664548293579b44cce5229b1a2c22e022352e66e5d457e49.
- Equipe run #3102 / 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos não expirados: x64 16231889091, 88,174,894 bytes, SHA-256 73a686edfc75fab0ed1dabc045840138884ad22a6c44ba9249c693f245aab2b8; portable 16231014823, 88,172,029 bytes, SHA-256 5feaedda167390fc9b353758e830a2adf139e9bcd188ba470ca065dda2c4ebf6; installer 16234030381, 62,660,930 bytes, SHA-256 3719377a60dc0407752f4ef42f3cdc5fbeefd0324eba006e6ebd7fb992688353.
- CI validou Help coverage, lint C#, testes offline, Qwen3 offline, AI parity, assets/worker, WhisperX evaluator, Worker Playwright (formulário e remoto móvel), build Windows, verificação uBlock/GPL, timeline e pacote/instalador.
- Limitação: não houve teste físico Holyrics + duas telas. A alteração elimina o re-foco do Lyravoxen, mas não prova que ShowVerse não ative a janela rápida do próprio Holyrics. B2 (latência HTTP/Win32) e H2/H3 (HWND/tela externa) continuam pendentes. Score musical continua 92/100.

## U3b — Equipe aprovado; portagem Principal pré-registrada (09/12/2026)
- Equipe #3102 / run 48193256495 / SHA 501b38dbb7fc182fb1a6faa752930d56f0f31379: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Código U3b: `ad3ad068569a31e34865e0c08f6745a347dbc94d`; fixture NUL corrigido em `d4f7b354faf5af8c936e65a670943469af72144a`; linter allowlist em `35551ac9518a9bc1f9da989e7fbc9db2b3703cc7`.
- Artefatos Equipe não expirados: app 16231889091 (88,174,894 bytes; SHA-256 73a686edfc75fab0ed1dabc045840138884ad22a6c44ba9249c693f245aab2b8); portable 16231014823 (88,172,029 bytes; SHA-256 5feaedda167390fc9b353758e830a2adf139e9bcd188ba470ca065dda2c4ebf6); installer 16234030381 (62,660,930 bytes; SHA-256 3719377a60dc0407752f4ef42f3cdc5fbeefd0324eba006e6ebd7fb992688353).
- Principal #3101 / run 48193250216 / SHA 9cbe418f41f8064ce966ee58a7053ffc40ffca9d: COMPLETED/SUCCESS antes da portagem U3b; jobs cloud-worker-tests e build SUCCESS. Artefatos: app 16231909023 (88,148,093 bytes; SHA-256 6a74662625d9ebdc5238ffb1d0a676df556b3c3201a09f9ceaf0430d4583c335); portable 16233915634 (88,145,803 bytes; SHA-256 c4be925098be4f625f35cce1f2b10bf3c28caf5be79fb5e247000f88908edf76); installer 16233290786 (62,649,436 bytes; SHA-256 10cfc448057a0a75664548293579b44cce5229b1a2c22e022352e66e5d457e49).
- Próxima ação: portar seletivamente HardwareCapabilityService, AutonomousAlignmentOrchestrator, Program.cs e a exceção específica do C# static checker para Principal; preservar testes/arquivos exclusivos da branch. Depois executar CI terminal. Sem alterar layouts ou limiares do scheduler; score musical segue 92/100.

## B2 — atualização do checkpoint antes do patch (09/12/2026)
- B1/H1 já passou CI nas duas variantes (#3101 Principal e #3102 Equipe, ambos SUCCESS). A correção retirou apenas BringToFrontAsync pós-projeção.
- B2: fast path e telemetria foram registrados no documento LOTES_B_H... em ambas as branches. O patch funcional ainda não foi enviado nesta etapa.
- Próximo patch deve manter o fluxo existente quando a apresentação rápida está ativa; somente ignorar CloseCurrentQuickPresentation/140 ms/GET redundante quando a API confirmar data vazia e a contagem nativa for zero. Instrumentação usa Stopwatch e registra apenas duração/status/contagens sem token, referência ou conteúdo.
- Ambos os layouts permanecem preservados. Score musical segue 92/100; esta correção refere-se apenas à latência da Bíblia e não mede sincronismo de letra.
## B2 — fast path e telemetria Holyrics enviados (09/12/2026)
- `HolyricsClient.ShowBibleVerseAsync` agora mede gate wait, consulta API, fechamento, Win32, espera de drenagem, verificação residual, ShowVerse e duração total via Stopwatch. Logs incluem somente tempos, status/caminho e contagens; não incluem token, host/URL, referência bíblica ou texto.
- Novo fast path: quando GetCurrentQuickPresentation responde sucesso com data vazia e CountQuickPresentationWindows()==0, retorna `empty_fast_path` sem CloseCurrentQuickPresentation, WM_CLOSE, espera fixa de 140 ms nem segunda consulta GET.
- Caminho com apresentação ativa conserva fechamento API, fechamento nativo, pausa/checagem, fallback nativo para 401/403 e limite MaxQuickPresentationsToClose. ShowVerse continua `quick_presentation=true`; sem alteração de layout.
- Arquivo idêntico nas duas branches; novo SHA `59419412a23c13fa5380dc9ef7151cc0020bd5b0`.
- CI pendente nos dois branches. Ainda sem teste físico Holyrics; fast path só reduz overhead quando não há quick window antes do envio. Em fluxo de troca contínua pode permanecer uma quick window ativa, então o ganho steady-state ainda precisa ser medido e a estratégia de reuso continua futura.
## REGRA PERMANENTE DE PROTEÇÃO DO QUE JÁ FUNCIONA — PRIORIDADE IA/SINCRONISMO (09/12/2026)

**Prioridade máxima do projeto:** tecnologias de IA ligadas à sincronização musical; integração funcional entre engines; aba Assistente IA / abas de IA e seus fluxos reais de execução, diagnóstico, comparação e validação. A implementação deve avançar pelo maior número de lotes possível por ciclo, sem sacrificar segurança, testes, licenças nem qualidade.

### Regra de não regressão — obrigatória antes de cada lote

1. **Não mexer no que está funcionando.** Nenhum lote pode substituir, remover, desativar, reconfigurar ou alterar comportamento aprovado de uma engine, serviço, aba, tela, integração, fluxo ou recurso existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar, registrar no plano/retomada: (a) comportamento funcional atual que deve permanecer; (b) arquivos/serviços/API que serão tocados; (c) componentes explicitamente fora do escopo; (d) compatibilidade e efeitos colaterais previstos; (e) testes de regressão que demonstrarão que o comportamento antigo continua funcionando.
3. Implementações novas devem ser **aditivas e isoladas** sempre que possível: adapter/engine/plugin/pipeline novo, feature flag ou modo shadow, contrato versionado, diagnósticos claros e fallback para a rota estável já existente.
4. **Não substituir a engine principal nem mudar a seleção ativa por conveniência.** Não alterar prioridade, pesos, ordem, provider, modelo, runtime, licença ou configuração de uma engine existente sem evidência comparativa, gate de qualidade aprovado e autorização explícita.
5. Nunca remover fallback estável, modo offline, funcionamento local, armazenamento, histórico, sincronismo manual, operação atual da aba IA ou integração já validada para introduzir uma nova tecnologia. A rota anterior deve continuar disponível até a nova rota provar equivalência ou superioridade em testes relevantes.
6. Testes obrigatórios antes da implementação e após cada lote: baseline da rota atual; contrato/API; testes unitários/offline; integração/worker; paridade Principal e Equipe; regressão de UI/abas; build; logs sem dados sensíveis. Para sincronismo musical, testar identidade exata de áudio/letra, PT-BR, palavras repetidas/seções, monotonicidade temporal, confiança lexical separada da acústica, mediana/P95/drift e holdout independente. Teste sintético não equivale a validação acústica real.
7. Se o diff alterar comportamento funcional existente não necessário ao lote, **parar e reduzir o escopo**; não aceitar o patch até o comportamento ser preservado. Em caso de dúvida, manter o comportamento atual e criar caminho novo em paralelo.
8. Não considerar sugestão do assistente como aprovação. Qualquer troca de engine/tecnologia, remoção de recurso ou mudança de comportamento requer confirmação expressa do usuário.
9. Alterações de Bíblia/Holyrics, taskbar, UI geral ou outros subsistemas ficam subordinadas à prioridade IA/sincronismo. Não podem atrasar, alterar ou quebrar engines, aba Assistente IA, abas de IA ou pipeline de sincronismo. Só tratar correção transversal se houver dependência comprovada e patch mínimo isolado.
10. Preservar os layouts Principal e Equipe; portar mudanças comuns seletivamente, sem copiar ou substituir XAML/posições específicas.

### Checklist de autorização e proteção pré-implementação

- [ ] Baseline atual capturado e comportamento aprovado enumerado.
- [ ] Mudança nova isolada/aditiva; nenhum recurso atual removido ou desativado.
- [ ] Fallback e modo offline preservados.
- [ ] Engines existentes continuam configuradas e disponíveis.
- [ ] Plano de rollback e logs sem segredos preparados.
- [ ] Testes de regressão relacionados escolhidos e executáveis.
- [ ] Paridade Principal/Equipe preservada.
- [ ] Escopo e diferenças registrados na retomada e memória antes do commit funcional.

**Regra de aceite:** se não for possível demonstrar que o comportamento que já funciona foi preservado, o lote não está aprovado para implementação/merge. Preferir não implementar a arriscar regressão.

**Regra de continuidade:** a cada retomada, ler esta regra antes de executar qualquer lote. Não assumir aprovação implícita de mudanças propostas pelo assistente.
## B2 — fast path de Bíblia e telemetria validado por CI nas duas variantes (09/12/2026)
- Principal #3105 / run 48195211341 / SHA 8e9cb045d6c18d00cbccbae11d6f760e68238f9f: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Principal artefatos: x64 16233207163 / 88,151,574 bytes / SHA-256 c32dfd680b6e2c71172d3b31d01a307791696f5c37406a8ebddfd011a7e05b44; portable 16232777639 / 88,150,094 bytes / SHA-256 b1bb499bb0e3edf438442760a28b05172518b50f4ec41c6fc0da1df716166d8e; installer 16234791465 / 62,652,038 bytes / SHA-256 6a446a44ffae0a2ae6fcb13a3b28dd039ade59cb4e7f38184bf0fd812320f3d8.
- Equipe #3106 / run 48195219585 / SHA fba1d7b531af30740608950e1cc69558f2ec4920: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Equipe artefatos: x64 16233463805 / 88,177,619 bytes / SHA-256 9ff67f4f11f74d7965340eb65dbed252eb7cbf12d98e0a78ff43a049a5186461; portable 16234461060 / 88,173,803 bytes / SHA-256 1a824db38dea9c565d5d4d88066a1448b148bfe1ffec0c6e87478ba018ef3444; installer 16232742869 / 62,663,538 bytes / SHA-256 7a8cc633e96906bb9e0ad323659d3e0a56c08a3118118e5997efb723b360d577.
- Implementado no mesmo HolyricsClient nas duas variantes: telemetria Stopwatch por fase sem segredos/conteúdo bíblico e fast path `empty_fast_path` somente quando API válida declara vazio e a contagem nativa é zero. Nesse caso não executa close, WM_CLOSE, espera 140 ms nem segunda consulta. Quando há estado ativo/desconhecido, o fallback de limpeza/segurança permanece.
- Primeiro build #3103/#3104 falhou só pela omissão do `using System.IO`; correção em `8e9cb045...` e `fba1d7b...`; runs #3105/#3106 passaram em CI.
- Limite: sem teste físico Holyrics, não há medida de ganho em troca sequencial enquanto quick presentation permanece ativa. A taskbar ainda não tem aceite multimonitor. B2 CI concluído, validação funcional no PC ainda pendente.
- Prioridade retomada agora: IA/sincronismo musical N7.1–N7.5. A regra de não regressão do usuário é mandatória: não substituir engines/fluxos funcionais; implementar aditivamente em shadow, preservar offline/fallback, sem promover cues nem alterar player/UI.

## 08/12/2026 — Retomada pós-build #3105/#3106 e proteção pré-implementação (continuidade IA)

### Estado mais recente confirmado
- Branch Equipe: `feature/ai-sync-equipe-right`; build #3106, run 48195219585, commit `fba1d7b531af30740608950e1cc69558f2ec4920`: cloud-worker-tests SUCCESS e build SUCCESS.
- Branch Principal/original: `feature/ai-sync-original-left`; build #3105, run 48195211341, commit `8e9cb045d6c18d00cbccbae11d6f760e68238f9f`: cloud-worker-tests SUCCESS e build SUCCESS.
- Os runs #3103 (Equipe, 48194500356) e #3104 (Principal, 48194489484) falharam no step Build por ausência de `using System.IO`; os testes de cloud-worker-tests passaram. Correção pontual foi aplicada nas respectivas branches e validada nos runs #3106/#3105.
- Os dois commits de documentação criados após os commits apresentados pelo usuário avançaram HEADs das branches; consultar HEAD em cada retomada e não assumir que SHA do build é ainda HEAD atual.
- O build Windows mais recente não altera por si só a pontuação de precisão musical. Score de sincronismo continua 92/100 até corpus PT-BR cantado, holdout independente e validação acústica/operacional real. Não inventar percentual nem promover score por CI de infraestrutura.

### Prioridade vinculante do usuário
Prioridade máxima: tecnologia de IA de sincronismo musical, interligação funcional das engines, aba Assistente IA e demais abas de IA, com capacidades online e offline. Avançar o máximo de lotes tecnicamente seguros por ciclo, sem pular gates e sem sacrificar estabilidade.

### REGRA DO USUÁRIO — NÃO ALTERAR O QUE JÁ ESTÁ FUNCIONANDO
Esta regra precisa ser lida e aplicada **antes de qualquer proposta de implementação e antes de cada lote**, e deve permanecer nos arquivos de retomada/memória das duas branches:

1. Não modificar, substituir, remover, desativar ou reconfigurar comportamento funcional já existente sem necessidade técnica demonstrada e autorização expressa do usuário.
2. Antes de codificar cada lote, registrar o baseline funcional que será preservado, arquivos/contratos estritamente necessários, exclusões explícitas, risco de regressão e testes que protegem o comportamento atual.
3. Preferir sempre implementação aditiva e paralela: novos adapters/providers/engines, pipeline separado, feature flag e shadow mode; não substituir a engine principal nem mudar seleção, pesos, ordem, configuração ou provider da rota atual.
4. Manter disponíveis a sincronização atual, fluxo manual, modo offline, armazenamento/histórico, fallback e telas/abas atuais. Não remover fallback ou caminho estável para introduzir tecnologia nova.
5. Se uma mudança puder afetar o comportamento existente, isolá-la atrás de opção independente ou não implementá-la. Na dúvida, preservar o estado atual e criar a funcionalidade em paralelo.
6. Nenhuma sugestão do assistente significa autorização. Alteração destrutiva, troca de engine ativa, mudança de fluxo/UX ou retirada de recurso exige aprovação explícita do usuário.
7. Antes e depois de cada lote: testes da rota antiga, testes de contrato e unidade, integração/offline, compatibilidade online/offline, regressão de abas/UI, CI Windows, paridade Principal/Equipe e revisão do diff. Para sincronismo: gravação exata, letra/hash, PT-BR, palavras repetidas/seções, monotonicidade, confiança lexical separada da acústica, mediana/P95/máximo/drift e holdout independente.
8. Testes fakes/sintéticos validam contratos e infraestrutura, nunca precisão musical real. Sem evidência real suficiente, declarar baixa confiança e preservar resultado anterior; não promover cues automaticamente.
9. Manter separados os layouts: Equipe com ações à direita; Principal/original com ações à esquerda. Portar somente código comum necessário, preservando diferenças legítimas de XAML, navegação e UX.
10. Não tocar em `main`; não fazer merge; não misturar ArteMica, quizzes ou outros projetos. Subsistemas Bíblia/Holyrics, taskbar e UI geral ficam subordinados à prioridade IA e só recebem correção mínima quando houver dependência demonstrada.
11. A compatibilidade de CPU deve ser aditiva e baseada em capabilities verificadas; CPU básica continua suportada, sem presumir AVX/AVX2 obrigatório. GPU é opcional. Não introduzir APIs pagas nem nuvem obrigatória; processamento local/offline permanece caminho válido.
12. Se o diff sair do escopo ou tocar comportamento funcional não relacionado, interromper a alteração, reduzir o lote e registrar o motivo antes de prosseguir.

### Lotes e estado de trabalho a retomar
- N7.1/N7.2: orquestrador `AutonomousAlignmentOrchestrator` e trust gate já existem; builds mais recentes confirmam correções de namespace e manifesto confiável, mas isso não prova adapters reais de canto nem precisão musical.
- N7.3: auditar implementação atual antes de declarar pendente/concluído; completar cache idempotente por hash exato da gravação/áudio/letra/modelo/configuração, staging isolado, escrita atômica e validação de identidade ao ler. Preservar cache/fluxos antigos.
- N7.4: retry determinístico e limitado apenas para falha/timeout/divergência, segmentado por seção/ocorrência e com contexto; proibir média cega e mutação de cues ativas. Relatório shadow-only.
- N7.5: provar concorrência, timeout, cancelamento, retry, cache, proveniência/trust, execução offline e paridade entre variantes; CI verde nas duas branches antes de fechar N7.
- N8: investigar e integrar adapter real de ASR para canto PT-BR (Qwen3-ASR, separado do chat) e separador vocal local/licenciado com código/pesos/versionamento/hash/manifesto verificados. Gerar stem em staging automaticamente, validar WAV PCM, duração, canais, sample rate e SHA-256. Não exigir escolha manual de stem. Engines desconhecidas/licença/hash não verificados não se tornam elegíveis.
- N9: alinhamento acústico/lexical/fonético/temporal/estrutural, repetição de refrões, melisma, pickups, instrumental, drift e reprocessamento automático de janelas problemáticas. Medir em corpus independente PT-BR cantado.
- N10: benchmark versionado, holdout independente e avaliador confiável; calibrar thresholds e permitir abstenção. Sem evidência confiável, não promover.
- N11: integração das rotas online/offline preservando UI e layouts, testes em Ao Vivo, Biblioteca, Holyrics, remoto e hardware baixo/médio/alto (incluindo Xeon/i5 e CPU sem AVX/AVX2); artefatos Principal e Equipe separados.

### Sequência obrigatória por ciclo/lote
1. Ler `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md` e regra de proteção acima.
2. Verificar HEAD real das duas branches, Actions ativas e diferenças de código/layout; não trabalhar sobre SHA obsoleto.
3. Documentar baseline, intenção, escopo, não-escopo, riscos e testes antes da alteração funcional.
4. Implementar na Equipe em patch mínimo/aditivo; testar e validar CI.
5. Inspecionar logs e diff completos. Corrigir a causa específica, sem mascarar falhas ou alterar comportamento antigo.
6. Portar seletivamente para Principal; manter layout original intacto; validar CI separadamente.
7. Comparar resultados e serviços compartilhados, registrar SHAs distintos e artefatos.
8. Só iniciar lote dependente após ambos os builds verdes e gates de regressão aprovados.

### Próxima ação
Auditar N7.3–N7.5 no código atual de ambas as branches, mapear os adapters reais já disponíveis e os contratos de cache/retry. Registrar primeiro o plano pré-implementação. Em seguida executar N7.3 em escopo aditivo, sem trocar engine, alterar UI/abas ou promover cues. Depois N7.4 e N7.5 em lotes isolados. Avançar para N8 somente após fechar e validar N7 nas duas variantes.


## 08/12/2026 — N7.3 cache shadow aditivo enviado; CI inicial encontrou e corrigiu referência do harness

- Serviço novo `AlignmentShadowResultCache.cs` criado para guardar somente payloads diagnósticos/shadow. Identidade inclui RecordingId, SHA-256 exato do áudio e letra, idioma, engine/version, model/revision, schema do pipeline e hash da configuração.
- Envelope com schema, data/hora UTC, payload JSON e SHA-256 do payload; leitura confere identidade completa, schema e hash; escrita usa arquivo temporário exclusivo, flush e rename atômico; payload limitado a 4 MB. Cache é dedicado e não toca biblioteca offline, runtime de engine nem timeline ativa.
- Testes adicionados para miss/hit, áudio/letra/modelo/config diferentes, adulteração de payload, identidade inválida, escritores simultâneos e temporário interrompido. A fixture usa raw string literal JSON.
- Primeira CI Equipe #3116 / run 48197127494 / commit 465dba1a7faf8376d488c7af840be573bb7469cb: cloud-worker-tests falhou porque o novo serviço ainda não estava incluído no OfflineTests.csproj; build ficou skipped. Logs confirmaram CS0246 para os novos tipos. Referência de compilação foi adicionada seletivamente.
- Nova CI Equipe #3119 / run 48197300076 / commit e0c72cadebeecd10a5124e52b381cc1d2c2dca24: em andamento na última consulta; cloud-worker-tests ainda executava, sem falha observada até então.
- Principal #3120 / run 48197329705 / commit 4adb25d0700f38e8442387114dd882397ae47fce: em andamento na última consulta; cloud-worker-tests ainda executava, sem falha observada.
- O serviço/teste também foi portado seletivamente à Principal e a referência csproj correspondente foi adicionada, preservando outras referências específicas da branch. Os hashes dos arquivos não foram copiados para substituir diferenças funcionais existentes.
- N7.3 ainda NÃO está concluído: depende de ambos os runs #3119 e #3120 terminarem SUCCESS, seguido de inspeção de logs e diff. Não integrar o cache no fluxo de produção/playback nesta fase.
- N7.4 retries e N7.5 fechamento continuam pendentes; N8 (ASR cantado real e separador vocal) vem depois. Score musical permanece 92/100; o cache valida infraestrutura, não qualidade acústica.
- Regra mantida: não alterar comportamento funcional existente; novo caminho shadow é aditivo; offline/manual/fallback e layout original/equipe permanecem protegidos.


## 08/12/2026 — Atualização CI N7.3 após correção dos harnesses
- Equipe #3119 / run 48197300076 foi criada no commit e0c72cadebeecd10a5124e52b381cc1d2c2dca24 e permanecia IN_PROGRESS no último polling; nenhuma falha reportada até o ponto consultado. O HEAD avançou depois com registros documentais; verificar se o run foi cancelado por cancel-in-progress e criar nova CI no HEAD final, se necessário.
- Principal #3120 / run 48197329705 / commit 4adb25d0700f38e8442387114dd882397ae47fce falhou no harness por declarações repetidas no orquestrador. A correção cirúrgica foi commitada como 2f7e656d1bd2e853c7578ac982495b91ce947e55; o registro documental posterior gerou HEAD 9055640fa95cee2d166025a585ed34997310161f. A CI do SHA corrigido ainda não foi encontrada na consulta final.
- Observação operacional: docs commits posteriores alteraram o HEAD durante Actions cancel-in-progress, então os resultados dos runs intermediários não validam os HEADs finais. É obrigatório disparar/confirmar builds para os SHA finais Equipe e Principal antes de fechar N7.3.
- Não confundir falhas do harness (reference link e duplicação local de scheduler) com falha de precisão musical. Ambas devem ser corrigidas sem alterar engines/fluxos de produção.


## 08/12/2026 — Rodada intensiva N7.3/N7.4 e preparação N8 (continuidade)

### Lotes de código enviados nas duas variantes
- N7.3: `AlignmentShadowResultCache.cs` — cache dedicado apenas a resultados shadow; identidade exata de gravação/áudio/letra/idioma/engine/modelo/configuração; envelope versionado, SHA-256 do payload, validação fail-closed, escrita temporária/flush/rename atômico, limites de tamanho. Não acessa nem altera cache da biblioteca, timeline ativa ou runtime instalado.
- N7.3 testes: miss/hit, isolamento por hashes/versões, payload adulterado, identidade inválida, concorrência e arquivo temporário interrompido. Serviço ligado explicitamente ao OfflineTests.csproj nas duas variantes.
- N7.4: `ShadowAlignmentRetryPolicy.cs` + `ShadowAlignmentRetryCoordinator.cs` — no máximo duas tentativas adicionais pela política (orquestrador atualmente configura uma tentativa adicional), retry apenas de falhas transitórias/timeout; cancelamento, incompatibilidade, divergência de identidade e falhas permanentes não repetem; backoff determinístico, budget global e staging por tentativa.
- N7.4 foi conectado ao `AutonomousAlignmentOrchestrator` exclusivamente no caminho shadow. Cada tentativa usa subdiretório próprio; os resultados não são aplicados a cues/projeção. Testes cobrem falha IO transitória seguida de sucesso, limites, cancelamento, budget global e preservação do shadow-only.
- N7.5: a suíte existente também protege o baseline: `LyricEngineShadowRouter` mantém cópia isolada da timeline original como EffectiveCues, exige NeedsReview e não expõe operação de promoção; testes de identidade de áudio/letra e engines incompatíveis continuam ativos. O gate completo N7.5 ainda depende dos dois builds finais e de auditoria final dos logs/diff.

### Compilações mais recentes desta rodada
- Equipe #3135 / run 48198399832 / SHA `45150bf6b3567cee5de3bbe1664479ab40b6c37a`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS e Cloudflare Worker SUCCESS; Playwright Chromium ainda em execução. Sem falhas observadas até então.
- Principal #3136 / run 48198421869 / SHA `d1175544ef68b67daee92c08beb668e0da4e85c8`: no último polling, Offline media tests SUCCESS, Help coverage SUCCESS, C# static checks SUCCESS, AI technology parity SUCCESS, source assets/worker payload SUCCESS, WhisperX evaluator diagnostics SUCCESS, Cloudflare Worker SUCCESS e public request form SUCCESS; mobile remote Playwright ainda em execução. Sem falhas observadas até então.
- Esses runs incluem a integração do retry no orquestrador e o teste de retry transitório por adapter. Não declarar build Windows SUCCESS até os jobs finalizarem e o job build rodar.
- Runs intermediários #3122–#3134 foram cancelados por commits posteriores ou falharam antes das correções; não contam como validação dos HEADs finais.

### N8 — auditoria e gate tecnológico
- Novo documento `docs/N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md` criado nas duas branches.
- Qwen3-ASR 0.6B é o candidato lexical prioritário: upstream declara Portuguese, Singing Voice e Songs with BGM; package qwen-asr declara Apache-2.0. Antes de runtime: pin de package/model revision, hash real de cada artefato, licença de pesos/dependências, instalação isolada e smoke de inferência offline CPU.
- Qwen3-ForcedAligner aceita português, mas upstream classifica tarefa como speech; não declarar alinhador de canto validado.
- Demucs: código MIT e CLI para vocals, porém repo arquivado e licença dos pesos não resolvida; pesos bloqueados de distribuição/auto-download até aprovação. Avaliar alternativas por licença de pesos individual.
- N8 ainda não tem engine real integrada. Próximo código só após pin imutável, hashes, runtime isolado, Windows CPU smoke e escolha de separador licenciado. Não criar fake ASR nem habilitar provider incompleto.

### Regra de preservação
- Nada altera main, faz merge, troca engine ativa, apaga cache antigo, modifica manual sync, offline library, projeção, cues ou XAML/layout.
- Equipe à direita e Principal à esquerda seguem independentes. Correções específicas da Principal foram limitadas à restauração da ordem das declarações scheduler/profile antes do gate de staging; nenhuma mudança de lógica de engine.
- Score oficial continua 92/100. CI de infraestrutura, retry fake e cache shadow não concedem pontos de precisão acústica. Corpus PT-BR cantado autorizado, duas anotações independentes/adjudicação e aceite físico Windows/Holyrics seguem pendentes.

### Próxima sequência
1. Esperar #3135 e #3136 terminarem; inspecionar falhas/logs, depois confirmar build Windows de ambas.
2. Fechar N7.5 com diff review e matriz regressiva; não integrar cache/retry em produção ainda.
3. Iniciar N8.1/N8.2: pin Qwen3-ASR-0.6B e pacote, manifesto verificável, runtime Python isolado, CPU smoke Windows, teste de inferência real autorizada e execução offline.
4. Em paralelo auditar modelos de separação vocal; Demucs weights ficam bloqueados até resolução da licença.
5. N9/N10: alinhamento acústico/fonético e benchmark independente; N11: conectar apenas após validação e sem substituir o fluxo atual.


## 08/12/2026 — Checkpoint N8/N9 (continuidade)
- N7 corretivo concluído nas duas variantes: Equipe #3137 / run 48199437793 / SHA `9920ea6497caedd686cdad8f12b6da3d7837c84b` e Principal #3138 / run 48199455428 / SHA `840ef3f81622376953dad8a89bd97fc03ae8eed7`; cloud-worker-tests SUCCESS e build SUCCESS em ambos.
- N8.1/N8.2 enviados como scaffold offline Qwen3-ASR com pin de package/model, verificação fail-closed de manifesto e arquivos, schema, worker CPU float32 batch 1 e testes negativos. Não é ainda integração de produto: faltam hashes oficiais de todos os arquivos no revision pin, lock completo com wheel hashes, trusted manifest C#, processo com cancelamento/timeout e inferência real autorizada.
- N9 enviado como planner de janelas de recuperação local, limitado por contexto/duração/tentativas, mantendo shadow-only e sem editar cues. Testes foram adicionados ao OfflineTests.
- Score oficial permanece 92/100. Nenhum aumento por scaffold, CI ou testes sintéticos.
- Próximo: validar os novos commits nas duas branches; corrigir falhas de compilação/testes; em seguida completar N8.3 adapter C# e N9 retry executor por janelas, sem promoção. Não alterar main, Android/APK, layouts ou engine ativa.


## 09/12/2026 — Pré-registro N8.4/N8.5/N9.2/N9.3/N10 e N8.6/N8.7

Pedido do usuário: avançar nos cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Escopo comum nas duas variantes, sem tocar main, Android, layouts, player, projeção ou engines estáveis.

Baseline preservado: N8.3 Qwen3AsrWorkerClient e N9.1 AlignmentRecoveryWindowExecutor permanecem shadow-only; cues/timeline/projeção não são alterados. N8.3 ainda não foi smoke-tested com Qwen3-ASR cantado real. A inferência Qwen3 Chat offline do workflow não é evidência de ASR. Score musical permanece 92/100.

Falha de CI a corrigir antes de lotes: Equipe run 48202359783 (#3147), job build 147958573558; Principal run 48202369777 (#3148), job build 147958515660. Ambos cloud-worker-tests SUCCESS; build Windows FAILED no step Build por CS0103/CS0246 em Qwen3AsrWorkerClient.cs: ausência de System.IO (Path, Directory, File, FileStream e exceções). Correção mínima planejada: adicionar using System.IO; nas duas branches e preservar o restante do arquivo.

Arquivos planejados e gates:
- N8.4: manifesto/lock offline confiável, hashes verificáveis e licenças por artefato. Não inventar hash nem tratar requirements-bootstrap como lock completo; se a origem de hash não estiver disponível, documentar bloqueio e manter worker inelegível.
- N8.5: smoke Windows CPU com áudio cantado PT-BR autorizado, execução offline, tempo/RAM/CPU, timeout/cancelamento e identidade SHA. Sem áudio autorizado disponível, criar harness e checklist, mas não declarar smoke real.
- N9.2: ligar executor de recuperação ao orquestrador apenas em shadow, com limites e identidade; nenhuma promoção de WordCue.
- N9.3: harness versionado para CER/WER, omissões/extras, cobertura, drift P50/P95/máximo, CPU/RAM e holdout; fakes/sintéticos não contam como benchmark real.
- N10: contratos de calibração/holdout, proveniência do avaliador, abstention e gates de promoção; sem dados independentes, promoção permanece bloqueada.
- N8.6/N8.7: auditar separadores e pesos por licença exata, hash e redistribuição; Demucs permanece bloqueado enquanto licença dos pesos não for resolvida. Só após aprovação técnica/legal implementar staging de stem e validação WAV PCM.

Próxima ação: corrigir System.IO e validar CI nas duas variantes antes de empilhar implementação. Não fazer push enquanto Actions da mesma branch estiverem ativas, pois cancel-in-progress cancela runs anteriores.


## CHECKPOINT DE RETOMADA — 09/12/2026 — N8.3/N9.1 validados nas duas variantes

### Última compilação Windows concluída
- **Equipe / layout com navegação à direita**
  - Branch: `feature/ai-sync-equipe-right`
  - Run #3153: `48203378137`
  - SHA compilado: `a60b3ad35829fb00dff67bb77e1258b59305d6e2`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961073254` SUCCESS; build Windows `147962026092` SUCCESS.
  - Artefatos listados pela API: portable ZIP ID `16236978455` (88,197,920 bytes); Windows x64 ID `16236698807` (88,198,854 bytes); installer ID `16236518670` (62,676,604 bytes). Todos não expirados na consulta.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203378137
- **Principal/Original / layout com navegação à esquerda**
  - Branch: `feature/ai-sync-original-left`
  - Run #3154: `48203385567`
  - SHA compilado: `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`
  - Resultado geral: SUCCESS
  - Jobs: cloud-worker-tests `147961097717` SUCCESS; build Windows `147962050142` SUCCESS.
  - **ATENÇÃO — entrega parcial a reconciliar:** a API de artifacts listou somente dois itens e ambos estão incorretamente nomeados como Equipe: Windows x64 ID `16236967992` (88,173,815 bytes) e portable ID `16236179041` (88,171,392 bytes). Não foi listado installer para esta run, embora os steps do job indiquem “Upload Windows installer” SUCCESS. Não afirmar quatro artefatos finais nem que os artefatos desta run representam Principal até auditar workflow/artifact upload e corrigir a identificação/ausência.
  - Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/48203385567
- Runs anteriores #3151 (Equipe, `48202359783`) e #3152 (Principal, `48202369777`) falharam no Build por falta de `using System.IO;` em `Qwen3AsrWorkerClient.cs`. Correção mínima aplicada nas duas variantes. Não usar as runs antigas como estado final.
- A compilação #3153/#3154 confirmou: testes offline Windows SUCCESS, inferência offline **Qwen3 Chat** SUCCESS, restore/build .NET SUCCESS, engine nativa adblock SUCCESS, verificação de assets/AI worker SUCCESS, cue timeline SUCCESS, portable packaging SUCCESS e steps de installer SUCCESS. **A inferência Qwen3 Chat NÃO é inferência Qwen3-ASR** e não prova reconhecimento de canto.
- Commits corretivos: Equipe `a60b3ad35829fb00dff67bb77e1258b59305d6e2`; Principal `c46986eedadb0ed5e24a7be7d89bd4075fba7be3`.
- Os commits documentais de pré-registro foram enviados antes da correção: Equipe RETOMADA `9b9dd234`, MEMORIA `bb74831a`, roadmap `434dddeb`; Principal RETOMADA `c74cb1b7`, MEMORIA `a7a57b6b`, roadmap `735f6906`.

### Baseline técnico preservado
- N8.1/N8.2: worker Qwen3-ASR scaffold offline, modelo `Qwen/Qwen3-ASR-0.6B`, revision `deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2`, package `qwen-asr==0.0.6`, manifesto/schema, verificação fail-closed de hashes e paths. O bootstrap pin NÃO é lock transitivo completo.
- N8.3: `Qwen3AsrWorkerClient.cs` implementado, invoca `EngineExecutorContract` sem shell, modo offline, valida manifesto confiável, SHA do áudio, identidade da saída, revisão/model/package/idioma e timeout/cancelamento; retorna resultado isolado shadow-only.
- N9.1: `AlignmentRecoveryWindowExecutor.cs` executa janelas de recuperação de forma sequencial/bounded com retry coordinator, budget, timeout/cancelamento e relatório shadow-only.
- N9 planner: `AlignmentRecoveryWindowPlanner.cs` propõe janelas a partir de diagnósticos de drift, omissões/extras e segmentos sem matches.
- Nenhum dos lotes N8.3/N9.1 promoveu WordCue, modificou timeline, player, projeção, manual sync, fallback, UI ou layouts. Manter esse isolamento.
- O worker Qwen3-ASR ainda **não** foi smoke-tested com áudio cantado PT-BR real em Windows. Não declarar Qwen3-ASR operacional em produção.
- Score musical oficial: **92/100**, inalterado. Não elevar por CI, scaffolds, fakes, Qwen3 Chat ou testes sintéticos.

### Sequência aprovada pelo usuário — executar sem reiniciar e sem pausas artificiais
O usuário autorizou: implementar primeiro os cinco lotes N8.4, N8.5, N9.2, N9.3 e N10; depois seguir para N8.6 e N8.7. Trabalhar nas duas branches oficiais, portagem seletiva e CI sequencial. “Máximo de lotes” não significa empilhar pushes enquanto Actions estão ativas: workflow tem cancel-in-progress e commits concorrentes cancelam validação.

1. **N8.4 — integridade e distribuição confiável do Qwen3-ASR**
   - Produzir lock transitivo completo com versões e hashes das wheels/artefatos, origem, licença e compatibilidade Windows/CPU.
   - Gerar/validar manifesto de modelo na revisão pinada com SHA-256 real de cada arquivo e origem verificável. Não inventar hashes; não aceitar hash autodeclarado sem origem confiável.
   - Resolver confiança do manifesto (digest fixado por release/registro confiável), schema, path traversal/symlink, notice/licenças e instalação offline verificável.
   - Se algum hash upstream não puder ser verificado, manter runtime inelegível e registrar exatamente a lacuna; não transformar `requirements-bootstrap.txt` em lock final.
2. **N8.5 — smoke real Qwen3-ASR Windows CPU**
   - Executar o worker real em Windows 10/11, CPU float32, batch 1, rede desabilitada, ambiente isolado, áudio autorizado cantado PT-BR.
   - Verificar modelo carregado, JSON, identidade/SHA do áudio, idioma, texto, tempo, pico de RAM/CPU, timeout, cancelamento e encerramento de descendentes.
   - Se ainda não existir fixture cantada autorizada, preparar harness e roteiro, mas marcar smoke real como BLOQUEADO por mídia; não usar inferência Qwen3 Chat nem fala sintética como substituto.
3. **N9.2 — integrar recuperação por janelas ao orquestrador**
   - Conectar planner + executor ao fluxo shadow/orquestrador com identidade exata de gravação/letra/candidate/engine, budget global, limites de janela/retry e cancelamento.
   - Saída somente diagnóstica; não escrever/promover WordCue, não alterar timeline/projeção e não mudar engine ativa.
4. **N9.3 — harness de benchmark**
   - Versionar dataset manifest e harness para CER/WER, omissões, extras, substituições, cobertura, taxa de abstenção, erro temporal por palavra/linha, drift por seção/ocorrência (mediana/P50, P95, máximo), CPU/RAM/tempo e estabilidade.
   - Separar lexical vs acústico; identidade exata de gravação/letra; refrões/repetições, melisma, backing vocals, BGM, pickups e trechos instrumentais.
   - Relatórios com proveniência e configuração reproduzível; sintético/fake apenas valida o harness, nunca recebe crédito acústico.
5. **N10 — calibração, holdout e gate de promoção**
   - Calibração em conjunto separado e holdout independente sem vazamento; registrar thresholds antes da avaliação.
   - Confiança lexical separada de confiança acústica calibrada; medir precisão/recall, cobertura, falsos alinhamentos, taxa de abstenção e drift.
   - Exigir avaliador/proveniência confiável, identidade de mídia/letra, duas anotações humanas independentes por faixa e adjudicação.
   - Até todos os gates passarem, NeedsReview/abstention obrigatório e promoção automática bloqueada; preservar último resultado bom.
6. **N8.6 — seleção legal/técnica do separador vocal**
   - Auditar código, pesos, datasets, runtime, licença exata, redistribuição, hashes, origem e compatibilidade de cada candidato.
   - Demucs permanece BLOQUEADO enquanto a licença dos pesos exatos não estiver resolvida. Não baixar/distribuir pesos não aprovados.
   - Comparar alternativas apenas com artefatos legalmente verificáveis e benchmark autorizado.
7. **N8.7 — geração e validação automática de stem**
   - Só após N8.6 aprovado, implementar separador em runtime isolado, offline após download consentido, staging privado, hash/proveniência e cancelamento.
   - Validar WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento temporal e SHA; preservar áudio original.
   - Conectar stem ao pipeline em shadow; não exigir seleção manual, mas também não promover resultado até validação acústica e licença.

### Critérios transversais e bloqueios
- Portar toda alteração funcional para Equipe e Principal seletivamente; não trocar/copiar XAML nem alterar geometria. Não tocar `main`, Android/APK, player, projeção, biblioteca, sincronismo manual, fallback, engines ativas ou layouts.
- Sem APIs pagas ou nuvem obrigatória. Online apenas para download/atualização com consentimento; inferência local offline.
- Não assumir AVX2/GPU; CPU baseline e compatibilidade devem ser medidas, não presumidas.
- Para teste real ainda hoje: depende de áudio cantado PT-BR autorizado disponível e de tempo de execução do modelo; não prometer conclusão antes de executar.
- Antes de novo lote: verificar HEAD/branch, Actions quiescentes, ler AGENTS, RETOMADA, MEMORIA, roadmap, gate N8 e este comando; pré-registrar arquivos/aceite. Fazer commits sequenciais para evitar cancel-in-progress.
- A pendência de artefatos da Principal na run #3154 deve ser investigada/corrigida como gate de entrega sem mexer no layout; confirmar quatro artefatos finais (Principal portable/installer e Equipe portable/installer) e nomes/identidades corretos.
- Atualizar cronologia e retomada após cada marco, registrando SHA, run, jobs, artifacts e testes reais.
- Não afirmar percentual de progresso ou 100% sem métricas verificáveis. Score 92/100 permanece fixo até evidência acústica independente e aceite físico.

### Instrução para a próxima conversa
O usuário vai enviar apenas a última compilação/execução do GitHub Actions após aguardar #3153/#3154 (já concluídas com SUCCESS). **Não pedir que repita histórico nem que copie comando.** Identificar automaticamente o run/branch/SHA a partir da mensagem, consultar o HEAD mais recente das duas branches e estes arquivos do GitHub, confirmar se houve commits posteriores e continuar do primeiro lote pendente, sem reiniciar N8.3/N9.1. Primeiro resolver a discrepância de artefatos da Principal; depois executar N8.4, N8.5, N9.2, N9.3, N10, N8.6 e N8.7 na sequência aprovada, em máximo de lotes possível, mantendo commits/CI sequenciais e gates reais.


## OBJETIVO ATIVO — lote em curso (09/12/2026)
Branch: `feature/ai-sync-equipe-right`.
Próxima ação: correção de nomes/entrega de artefatos; depois N8.4, N8.5 (harness; teste real condicionado a áudio autorizado), N9.2, N9.3 e N10; manter N8.6/N8.7 bloqueados onde licença/dados reais faltarem. O baseline N8.3/N9.1 permanece concluído e shadow-only. Score musical 92/100.
Preservar layout específico da branch; não tocar `main`, player, projeção, cues ativas, sincronismo manual, fallback, biblioteca, Android ou arteMica.


## Atualização ativa — 08/12/2026
HEAD da branch: `defa721235c65c1ae3a64e4e9f64f4509e1e2bf5`. Os runs #3160/#3161 estão em validação após correção do upload portátil. Continuar automaticamente pela última execução; não reiniciar N8.3/N9.1.


## Ponto ativo de retomada — 08/12/2026
Branch `feature/ai-sync-equipe-right`, HEAD documental `cf8a2556938b05a86310ab28eaeb651ca4da4908`. #3160 cloud SUCCESS e build Windows em andamento (executado SHA defa721). #3161 cloud SUCCESS e build Windows em andamento (SHA 84f7077). Próximo: aguardar ambos, confirmar 3 artefatos por variante, continuar N8.4/N8.5/N9.3/N10 conforme gates.


## Estado CI — 08/12/2026
Run #3160 (48208429054) ainda em andamento; cloud SUCCESS e Windows atingiu compilação do instalador após uploads x64/portable. Aguardar verificador final e inventário de três artefatos.


## Retomada atual — 08/12/2026
Runs #3160 Equipe e #3161 Principal terminaram COMPLETED/SUCCESS e seus três artefatos foram confirmados. Próximo: N8.4 lock verificado, N9.3a testes de erros lexicais não-zero, N8.5 harness ASR cantado PT-BR condicionado a amostra autorizada e N10 holdout/provider. Score 92/100. Não reiniciar N8.3/N9.1; preservar main/layout/player/projeção/cues ativas/sync manual/fallback.


# CHECKPOINT DE RETOMADA — 09/12/2026 — FECHAMENTO DAS BUILDS #3160/#3161

## Última compilação confirmada
- Equipe: run #3160, ID 48208429054, SHA executado `defa721235c65c1ae3a64e4e9f64f4509e1e2bf5`, cloud-worker-tests SUCCESS e build SUCCESS.
- Principal: run #3161, ID 48208451736, SHA executado `84f707730d5a0f7fe551da9efcc48f3d17e87c47`, cloud-worker-tests SUCCESS e build SUCCESS.
- Os seis artefatos foram conferidos na API de Actions, com nomes e SHA-256:

### Equipe
- Windows x64 — artifact ID `16239368366`; 88,207,695 bytes; SHA-256 `ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776`.
- Portable ZIP — ID `16238553456`; 88,204,430 bytes; SHA-256 `d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7`.
- Installer — ID `16239772237`; 62,686,075 bytes; SHA-256 `c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4`.

### Principal
- Windows x64 — artifact ID `16240836454`; 88,183,545 bytes; SHA-256 `18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc`.
- Portable ZIP — ID `16240425663`; 88,182,740 bytes; SHA-256 `27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346`.
- Installer — ID `16239463380`; 62,669,515 bytes; SHA-256 `c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598`.

## Lotes já implementados — não reiniciar
- N8.3: Qwen3 ASR worker client/bootstrap base e seus gates existentes. Atenção: não confundir Qwen3 Chat offline com Qwen3-ASR cantado.
- N9.1: planner/executor de recuperação por janelas existente.
- N9.2: AlignmentRecoveryShadowCoordinator integrado em modo shadow-only; valida hashes/identidade de áudio, letra, recording, candidate, engine, model revision, idioma e duração; não escreve/promove WordCue nem altera timeline ativa.
- N9.3 base: LyricSyncBenchmarkService com WER/CER, substituições e P95/máximo de desvio temporal. Cobertura atual ainda sintética; faltam casos lexicais não-zero e proveniência/dataset ampliados.
- Packaging: seleção dinâmica Principal/Equipe, nome próprio do instalador Principal, upload ZIP com expressão GitHub correta e gate que exige os três artefatos publicados.
- Testes CI aprovados em #3160/#3161 incluem .NET/offline, C# lint, paridade IA, asset integrity, WhisperX evaluator, manifesto Qwen, Cloudflare Worker, formulário público, controle remoto mobile, build Windows, publish, bundle nativo, Edge extension, timeline e empacotamento.

## Sequência de lotes restantes — executar em ciclos com o máximo de trabalho seguro
1. N8.4 — resolver lock Python transitive completo com hashes e trust manifest do modelo; fail-closed, sem inventar hashes. Worker continua inelegível até todas as dependências e artefatos estarem verificados.
2. N9.3a — adicionar testes WER/CER de substituição, omissão, inserção e desvio temporal não-zero; distinguir medição ausente (null) de zero. Ampliar provenance, corpus manifest e cobertura sem declarar precisão acústica real com fixtures.
3. N8.5 — harness Qwen3-ASR Windows CPU offline com SHA de áudio/modelo/runtime, timeout, cancelamento, duração, CPU/RSS e JSON validado. Smoke real de canto PT-BR somente com amostra autorizada e identificada; Qwen3 Chat não satisfaz este gate.
4. N10 — validação de identidade/proveniência, abstenção, provider confiável e holdout independente pré-registrado; nenhuma promoção automática sem evidência real.
5. N8.6 — auditoria legal/técnica de separador vocal e pesos exatos. Demucs/pesos continuam bloqueados até licença verificável e aprovação.
6. N8.7 — geração/validação de stems somente após N8.6 aprovado; WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento, SHA/proveniência e staging isolado. Não gerar stem fictício.
7. Testes físicos finais: Intel i5 e Xeon, áudio cantado PT-BR autorizado, sincronização real, Holyrics/projeção, controle remoto, biblioteca/offline e comparação Principal/Equipe.
8. Fechamento: registrar resultados reais, hashes, limitações e checklist de release. Score acústico permanece 92/100 até evidência independente e aceite físico.

## Comandos e procedimento obrigatório de retomada
- Entrada da próxima conversa: o usuário enviará apenas a última compilação/Action. Identificar run ID, número, branch e SHA automaticamente; não pedir para repetir histórico nem reiniciar etapas.
- Consultar HEAD das duas branches e ler, antes de qualquer mudança: `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_AUTONOMOUS_SYNC_BATCH_ROADMAP.md`, `docs/COMANDO_RETOMADA_LYRAVOXEN_IA_OFFLINE_ONLINE.md`, `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md` e `docs/N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md`; procurar também `AGENTS.md` e instruções específicas da branch.
- Confirmar se há Actions ativas antes de publicar código; `cancel-in-progress: true` pode cancelar o run anterior da mesma branch. Fazer commits sequenciais por branch, aguardando resultado terminal.
- Implementar e validar primeiro em uma branch; portar seletivamente para a outra, preservando as diferenças Principal/esquerda e Equipe/direita.
- Rodar testes offline, lint, paridade IA, assets, WhisperX, Qwen manifest, Cloudflare/Playwright e Windows build; inspecionar jobs e logs, não inferir sucesso pelo commit.
- Conferir inventário da API: exatamente três artefatos por variante (Windows x64, portable ZIP, installer), nomes corretos e digests registrados.
- Ao terminar cada ciclo, atualizar cronologicamente estes cinco arquivos de checkpoint/comando em ambas as branches.
- Nunca alterar `main`, fazer merge, ou modificar XAML/geometria/layout, player, projeção, cues/timeline ativa, sincronismo manual, fallback, biblioteca ou Android sem pedido explícito.
- Não misturar Lyravoxen com ArteMica ou quizzes. Sem APIs pagas ou nuvem obrigatória; inferência local/offline quando disponível. Não presumir AVX2/GPU; medir.
- Não declarar 100% ou aumentar score sem dados reais. CI verde e fixture sintética não provam sincronização acústica.

## Estado de retomada
A etapa de compilação/empacotamento Principal e Equipe está concluída e os seis artefatos foram confirmados. Próxima etapa: N8.4 + N9.3a como primeiro ciclo paralelo de implementação; N8.5 harness em seguida/concorrente somente se arquivos independentes e gates permitirem. N10 depende de holdout/provider. N8.6/N8.7 ficam bloqueados por licença. Score 92/100. Os testes físicos permanecem pendentes.


## 08/12/2026 — F1–F8: autorização de rodada e pré-registro
- Pedido do usuário: executar o máximo possível dos oito lotes operacionais F1–F8, sem reiniciar o projeto.
- Confirmados #3160 Equipe (defa721) e #3161 Principal (84f7077), dois jobs SUCCESS em cada e seis artefatos presentes.
- Novo rastreador `docs/F1_F8_FINAL_VALIDATION_TRACKER.md` nas duas branches registra mapeamento para N8/N9/N10, status, bloqueios, critérios e não regressão.
- F1 validado somente em CI; F2 e F7 exigem hardware/áudio real. N8.4 e N9.3a são as próximas frentes de código, ainda não executadas nesta rodada.
- Não alterar main, XAML, player, projeção, cues, fallback, biblioteca, controle remoto ou Android. Score 92/100 inalterado.
- Próxima ação: auditar contratos e testes existentes de N9.3a e dependências N8.4 antes de qualquer commit funcional; validar CI nas duas branches.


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


## 09/12/2026 — N8.4a pré-registro: comparação lexical ASR
- Pedido do usuário: avançar o máximo possível na frente de voz/reconhecimento vocal sem reiniciar o que já está concluído.
- Pré-registrada a subetapa N8.4a em `docs/N8_4A_ASR_LEXICAL_RECONCILIATION.md`: avaliador local de texto ASR contra letra cadastrada, com WER/CER e contagens de substituição/inserção/omissão; repetição de refrão preservada; cabeçalhos reconhecidos ignorados.
- Escopo funcional planejado: novo serviço puro C#, testes OfflineTests e referência no csproj. Sem worker/runtime/modelo, rede, GPU, cues, timestamps, projeção ou alteração de UI.
- N8.4 runtime permanece bloqueado pelo lock Python transitive com hashes reais ausente. N8.5 depende de inferência offline e gravação cantada PT-BR autorizada. N8.6/N8.7 seguem bloqueados por licença dos pesos do separador vocal.
- Aceite: testes determinísticos de texto exato, acentos, repetição, substituição, inserção, omissão, transcrição vazia e limites; sempre `NeedsHumanReview=true` e sem gerar WordCue.
- Próximo: implementar primeiro em `feature/ai-sync-equipe-right`, validar CI terminal e portar seletivamente para `feature/ai-sync-original-left`. Score acústico continua 92/100; sem alteração em main, layouts, player, projeção, cues ativas, sync manual, fallback, biblioteca ou Android.


## N8.4a — primeira CI e correção pontual de lint (09/12/2026)
- Implementado `AsrTranscriptComparisonService.cs` e testes OfflineTests; os testes executados no run #3166 / 48213726318 passaram: texto PT-BR, refrão repetido, cabeçalhos, acentos, substituição, inserção, omissão, transcrição vazia e limite de processamento.
- O run #3166 falhou apenas em `tests/csharp_lint.py`: o verificador estático não reconheceu a declaração de um helper que retorna tupla (`CalculateWordEdits`) e sinalizou a chamada como sem definição. Não foi falha de compilação/teste funcional; o log mostra PASS em todos os novos testes.
- Correção pontual pré-registrada: trocar o retorno de tupla por um record privado nomeado, preservando algoritmo e resultado; rerodar CI completa. Não portar para Principal antes da CI Equipe passar.
- Nenhum arquivo de UI/layout/player/projeção/cues ativas/sync manual/fallback/biblioteca/Android foi alterado. Score 92/100 inalterado.


## 09/12/2026 — Registro crítico de falhas e retomada obrigatória
- Issue de aceite: https://github.com/jabesguitar/Lyravoxen/issues/159
- Registro de reclamações, mensagem original, requisitos, capturas e pesquisa técnica: docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md
- Prioridade: playback instrumental; referência cantada para identificar composição/letra; troca de faixa detectada em playlist/radio; pré-projeção de blocos de 4 linhas (configurável) ~1 s antes da voz; bloquear projeção sem confiança.
- Corrigir botão IA de Ao Vivo para indicador de estado; redesenhar Estúdio IA em workspace amplo com controles laterais; corrigir Chat/Enter, Pesquisa, Imagens, Vídeos, Projetos, Motores/Atualizações; corrigir Pedidos, Próxima Música e Cadastro.
- Preservar funções aprovadas; inventariar regressões antes de alterar código. Equipe primeiro, CI terminal SUCCESS, portagem seletiva para Original e CI independente. Não alterar main, Android ou fazer merge.
- 11 capturas recebidas; binários ainda não foram anexados ao GitHub por limitação de upload da integração. Nomes e conteúdo visual estão documentados no registro; não inventar links.
- Pesquisa pública inicial no issue e registro: Essentia cover identification, lrc_fix, turbo-lyrics e lyric-align. Não aprovados antes de licença, integração e benchmark PT-BR. Nenhuma busca dark web foi feita.
- CI #3169 / 48216938947: cloud-worker-tests SUCCESS e build SUCCESS; teste manual da janela Pedidos ainda pendente. Commits 0aecf94fef674b19b0687bd996bf21885e0c9d4c e 692f15d079efaa6ef8774f66a2e40a330d4aea42.
- Score acústico permanece 92/100. Nenhum teste físico foi declarado concluído.

 
## 09/12/2026 — Continuidade: Lotes 00–03 conferidos; próximo foco Lotes 04–09
- Retomada a partir da execução Windows #3179 / run `48221322749`, commit `df8ce44f77a902ccde6ff1735f73f27e5a540eee`, branch `feature/ai-sync-equipe-right`. Jobs `cloud-worker-tests` e `build`: SUCCESS. Artefatos Equipe confirmados: portable ID `16246520173`, Windows x64 ID `16246085763`, instalador ID `16244794159`. O build não comprova teste real de sincronismo acústico.
- Lotes 00–03 estão documentados na issue #159 e no arquivo `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md` (commit checkpoint `5bf06a80d00098ec0c795cf49f2f2da928d3a4f4`).
- Lote 00: diagnóstico Whisper/player com cadeia interna e inventário; falha de carga nativa ainda sem causa concreta no PC.
- Lote 01: autoplay manual e eventos de identidade do player; precisa teste físico.
- Lote 02: inventário/runtime Whisper; nenhuma comprovação física i5/Xeon/AVX2/sem AVX2.
- Lote 03: troca de videoId em playlist/radio limpa cues antigas e prepara a faixa nova; sem reconhecimento de cover/composição por áudio ainda.
- Auditoria confirmou que LiveAudioTranscriptionService captura o mix via WASAPI, segmenta a cada 5 s e Whisper retorna tokens; UI usa deslocamento estimado fixo de 0,5 s e pode criar tempos para linhas puladas (NeedsReview). Esse rascunho não é tempo acústico observado nem justifica projeção automática antecipada. O caminho manual deve ser preservado.
- O orquestrador N7, Qwen3-ASR, WhisperX, Turbo-Lyrics, mVocalToolkit e recovery permanecem shadow/preview ou sem adaptador real conectado à rota de playback. Qwen3 runtime permanece bloqueado por falta de lock transitive com hashes reais; separador vocal bloqueado por licença dos pesos.
- Próximos lotes: 04 composição/cover recognition para playback instrumental; 05 letra e referência cantada licenciada; 06 alinhamento de vocal com timeline por ocorrência e sem timestamps inventados; 07 scheduler de pré-projeção com lead ~1 s medido; 08 integração Ao Vivo/Próxima/Cadastro aditiva; 09 corpus autorizado PT-BR e validação em hardware. A especificação detalhada está em `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md`.
- Principal HEAD consultado: `dd213f5e09d3d6cd0deaf0f05fec861d97c5d7a9`; os Lotes 01–03 ainda precisam de portagem seletiva depois da validação terminal da Equipe. Preservar botão esquerdo/direito e não alterar XAML.
- Sem merge, sem main, sem Android, sem alteração de layout. Score de evidência acústica permanece 92/100; sem atualização de percentual por CI ou fixtures sintéticas.


## 09/12/2026 — Lote 04: auditoria do fingerprint e gate de cover recognition
- Reaproveitar, não duplicar, `LocalAudioFingerprintService` (blob `06cd3ab9ba2e1dc630ae6d7962fa936f2c16ff68`). Ele cria SHA-256 de conteúdo normalizado para identidade de gravação idêntica e calcula chroma temporal em 12/48 segmentos, hash global invariante a transposição e sequência de 48 segmentos comparável por DTW com rotações de pitch class.
- Comentários do serviço definem arrangement hash/features como descoberta de candidatos somente; não validam nem aplicam perfil.
- `SyncProfileStore.FindBestExactArrangementAsync` ainda exige igualdade exata do fingerprint de arranjo e revisão da letra; `ValidatedSyncProfileApplicator` mantém o mesmo gate. O comparador de chroma não tem chamada de produção confirmada nem teste dedicado no TimelineTests (busca de usages + inspeção dos testes não encontrou referência).
- Lote 04, sublote 04.1: criar suíte específica de semelhança musical com fixtures determinísticas para identidade exata, cover/transposição, mudança moderada de andamento, arranjo diferente e negativos difíceis (música distinta com progressão comum, silêncio, ruído, áudio curto, intro diferente). Registrar limiares e margem entre primeiro/segundo candidato; não validar perfil nem transferir timing.
- Lote 04, sublote 04.2: estender a representação para comparação subsequencial/recortes de duração diferente e variação de introdução, com abstention quando score/margem/duração/evidência insuficientes. Testes devem quantificar falso positivo/negativo; sem corpus autorizado, somente resultados sintéticos não contam como prova acústica.
- Lote 05 deve consumir apenas identidade de composição como evidência para localizar letra e referência vocal, sem herdar tempo da gravação de origem. Lote 06/07 seguem separados.
- Pesquisa/licença: Essentia, turbo-lyrics e demais candidatos estão somente documentados; não adicionar dependência/weights sem licença exata, runtime Windows e validação Intel. Não usar código AGPL ou pesos NC no produto.
- Nenhuma alteração de código neste sublote; auditoria concluiu com bloqueio de integração. Checkpoint detalhado: `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md`.


## 09/12/2026 — Revisão dos gates dos Lotes 05–09
- Lote 05 (letra/referência): `LyricsPreviewService` pode sugerir letras e metadados, mas título/intérprete ou semelhança de arranjo não provam que a composição/versão é a correta. Manter origem/licença, composição, versão, lyric revision e occurrence map separados. Fonte sem licença clara não pode produzir projeção automática.
- Lote 06 (alinhamento): `TurboLyricsLocalService.AlignReferenceAsync` exige vocalStemWavPath e referência; parser valida saída, mas serviço entrega preview e não insere cues. `VocalStemManifestValidator` garante integridade do stem, mas não cria o stem. `WhisperX` e `WordCueAligner` não podem ser descritos como alinhadores cantados calibrados em PT-BR.
- Lote 07 (pré-projeção): `ProjectionLeadSeconds` e o bloco atual existem, mas o reconhecimento ao vivo envia bloco observado sem scheduler de lead calibrado; offset +0,5s e linhas puladas são estimativas. Criar serviço isolado de agendamento/telemetria antes de conectá-lo ao player; medir target/actual lead, late/early, duplicated/missed lines, P50/P95/max e drift. Sem dados confiáveis, fail closed.
- Lote 08 (integração): contrato esperado deve carregar sessionId/videoId/source recording/composition/lyrics revision/occurrence map e cancelar jobs imediatamente na troca de vídeo. Implementar aditivo depois de Lotes 04–07, sem alterar manual sync/fallback ou layouts.
- Lote 09 (aceite): benchmark existente exige duas anotações independentes e adjudicação; exige corpus PT-BR autorizado. Sem material, reportar blocked, não zero-error nem PASS. Corpus: mínimo 3 gravações; referência cantada e playback instrumental pareados; duas anotações humanas por áudio e adjudicação, preservando privacidade e não comitar áudio/letra/stem ao Git.
- Workable without real audio: contract validation, deterministic tests of invalidation/cancellation, synthetic signal smoke for numeric correctness only, worker lifecycle/timeout, schema/manifest/lock gates, diagnostic packaging. Not evidence of singing accuracy.
- Next code candidate (after new pre-registration): Lote 07a isolated projection scheduler + metrics model/unit tests, not yet wired to existing live projection. This avoids changing current manual/live path before the lead logic has a testable clock contract. Do not count as fully completed Lote 07.


## Pré-registro — Lote 07a: scheduler de pré-projeção isolado
- Objetivo restrito: criar serviço puro e testável que, a partir de posição absoluta do player, estado de reprodução, lista validada de cues e número de linhas, determina janela para preparar próximo bloco e mede lead observado versus alvo. Padrão de bloco: 4 linhas; alvo de preparação: ~1 s antes da primeira linha do próximo bloco, configurável.
- O scheduler não pode enviar texto ao monitor/Holyrics, alterar cues, aplicar perfil ou se conectar ao fluxo ativo nesta etapa. Entrada deve declarar fonte dos cues e recusar `NeedsReview`, tempos estimados, cue inválido ou sessão/VideoId divergente. Não inventar timestamp para linha sem evidência.
- Saída: plano imutável com sessionId/videoId, índice de bloco atual/próximo, horário de preparação (posição absoluta), lead alvo, estado e reason code. Telemetria registra target lead, actual lead, delta, early/late, missed/duplicate e drift. Sem clock válido/tocando, nenhum plano é emitido.
- Testes puros no `Lyravoxen.TimelineTests`: boundaries, pausa/buffering/cued, seek para frente/atrás, cue NeedsReview, identidade/session mismatch, bloco com menos de 4 linhas, bloco final, relógio regressivo e atraso. Fixtures sintéticas validam somente aritmética/contratos; não provam precisão musical.
- Arquivos previstos: novo `Models/ProjectionScheduleContracts.cs`, novo `Services/ValidatedProjectionScheduler.cs`, TimelineTests csproj e Program.cs. Não editar `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.PlayerIdentity.cs`, Holyrics, `LiveAudioTranscriptionService` ou `AutoSyncPlanner` nesta etapa.
- Gate: cloud test + Windows build; no próximo lote, revisão manual de diff e teste físico para validar o relógio. Manter manual sync e caminho atual intactos.


## 09/12/2026 — Lote 07a codificado; CI #3180 aguardando término do teste móvel
- Código commit `5bd6c93d5a51b63e2997ec3dabf92e2beea0191e` na `feature/ai-sync-equipe-right`; arquivos novos `ProjectionScheduleContracts.cs` e `ValidatedProjectionScheduler.cs`; ampliados `Lyravoxen.TimelineTests.csproj` e `Program.cs`. Um único commit atômico, sem cancelar workflows prévios.
- Serviço é puro e não está ligado ao player/monitor/Holyrics. Exige SessionId/VideoId/revisão da letra exatos, profile Validated, timing source AcousticObserved e estado Playing; rejeita pause/buffering/cued, NeedsReview, Estimated, relógio inválido, identidade divergente e ausência de bloco seguinte. Mede lead previsto/real e sinaliza preparo antecipado/atrasado/alvo perdido.
- 16 assertions novas foram incluídas para janela, estado, identidade, letra, revisão, timestamp estimado, bloco final e telemetria. Sintéticas apenas validam aritmética e gates, não sincronismo musical.
- CI #3180 / run `48223658655` no SHA acima: no último estado consultado, `cloud-worker-tests` IN_PROGRESS; 16 de 21 steps concluídos com sucesso, incluindo Test offline media service, C# static checks, AI tech parity, assets, WhisperX, Qwen, Cloudflare Worker, Chromium e public request form. Step `Test mobile remote page` ainda IN_PROGRESS; steps de post-job pendentes. Job Windows build ainda não iniciou. Não declarar CI ou lote aprovado até run COMPLETED/SUCCESS e artefatos.
- Logs do step móvel retornam BlobNotFound no endpoint temporário, portanto não foi possível inspecionar output. Não assumir travamento nem falha.
- Revisão estática do scheduler identificou pendência antes de aprovar: lote atual agrupa contagem de linhas sem impor fronteiras de SectionId/OccurrenceIndex. Próximo ajuste deve impedir que bloco avance para seção/ocorrência seguinte e acrescentar teste de refrão repetido. Não fazer novo push enquanto #3180 estiver ativo para evitar cancel-in-progress; fazer correção consolidada depois do término/diagnóstico.
- Não editados MainWindow, XAML, PlayerIdentity, LiveAudioTranscriptionService, AutoSyncPlanner, Holyrics ou perfil ativo. Sincronismo manual e fallback permanecem inalterados. Score acústico oficial continua 92/100.
- Próxima ação após CI #3180: (1) fechar/ler resultado cloud e build; (2) patch único para seção/ocorrência no scheduler e teste; (3) CI novo; (4) depois definir portagem seletiva para Principal. Lotes 04–06 e 08–09 ainda pendentes conforme este checkpoint.


## 09/12/2026 — Correção de requisito do Lote 07 e início da rodada de implementação
- Esclarecimento confirmado pelo usuário: quantidade de linhas por bloco é configurável de 1 a 10; quatro linhas foi somente exemplo, não padrão obrigatório. O scheduler deve consumir a configuração ativa e nunca fixar quatro como regra.
- Comportamento pretendido: preparar o próximo bloco antes do trecho vocal correspondente; ao concluir o bloco atual, apresentar o próximo conjunto de palavras/linhas, sem repetir texto já exibido, respeitando a ordem real das ocorrências cantadas. Refrões repetidos são novas ocorrências, não duplicatas a eliminar.
- O usuário espera pipeline automático, sem necessidade de retornar para corrigir implementação após teste. Isso orienta pesquisa ampla em repositórios públicos, literatura e tecnologias open source, mas não permite declarar precisão não medida. Engenharia reversa somente de interfaces/formats públicos e interoperabilidade lícita; não usar Dark Web, bypass, material vazado ou código/pesos sem proveniência/licença.
- Pesquisa inicial: Singhouse (repositório principal AGPL-3.0-only; subpacote lyricsync tem licença MIT própria), AutoKaraoke (GPL-3.0-or-later; referência arquitetural, não dependência aprovada), Ax-Easy Lyricist Sync Desktop (fluxo Demucs + Whisper + MMS_FA + VAD), Open Karaoke (MIT; sincroniza instrumental extraído da mesma gravação com letra temporizada). São referências de arquitetura, não componentes aprovados para incorporação. Fontes: https://github.com/singhouse/singhouse ; https://github.com/GiacoBot/AutoKaraoke ; https://github.com/Ax-Easy/Ax-Easy-Lyricist-Sync-Desktop ; https://github.com/osmanahmadxai/open-karaoke .
- Run #3180 / 48223658655 / SHA 5bd6c93d5a51b63e2997ec3dabf92e2beea0191e: COMPLETED/SUCCESS; cloud-worker-tests e build Windows SUCCESS. Artefatos Equipe: portable 16247365831 (88,221,264 bytes; SHA256 1305a5049d59c0fd4b862dc2b67d84c6c7d4d16d9d89206463558c2b9d4092c0), x64 16246774292 (88,225,132 bytes; SHA256 123ac92c2879126c83823071c4e8460762c3ee3ebf5464ae7110e6cef362f2e3), installer 16246682315 (62,691,874 bytes; SHA256 f4d795cb9ad609717e1dd6d255c1f7a885219e6a663cff397131a6c2b33124b5). CI verde prova build/testes automatizados, não sincronismo acústico.
- Branch HEAD antes deste pré-registro: fa1dbd583ba3daefebf700984276774a20a2ce6e (commit documental após código testado). Próxima implementação: corrigir scheduler para delimitar bloco por mesma SectionId + OccurrenceIndex e manter contagem configurável 1–10; adicionar testes de verso/refrão e refrão repetido. Depois pesquisar e construir Lote 04.1 sem alterar player/layout/engine ativa.
- Preservar manual sync, fallback, IA existente, layouts Principal/Equipe e APIs. Não conectar pré-projeção ao player até Lotes 04–06 fornecerem identidade/ocorrência/timing confiáveis. Score acústico permanece 92/100.


## Pesquisa técnica complementar (09/12/2026)
- Ver relatório detalhado em docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md.
- Candidato prioritário de alinhamento em mix vocal: w2v-BERT 2.0 Music Lyrics CTC (MIT) com export ONNX INT8 CPU (cerca de 587 MB); treinamento não documentado, sem avaliação PT-BR específica e offsets de palavras não confiáveis. Ainda não aprovado para incorporação.
- Turbo-Lyrics (MIT) tem caminho CPU e modelo CTC português Apache-2.0, mas requer stem vocal e o modelo português é treinado para fala, não especificamente canto.
- Qwen3-ASR Apache-2.0 suporta português e música com canto, mas sem benchmark PT-BR cantado; ForcedAligner é de fala.
- Sylla-600M é GPL-3.0, sem resultado PT-BR e com corpus de gravações comerciais não distribuído; apenas referência de pesquisa.
- Essentia é AGPLv3 para uso não comercial e modelos CC BY-NC-SA; CoversBR oferece metadados/features, não áudio, sob CC BY-NC-SA. Não incluir esses componentes/dados na distribuição sem licenças compatíveis.


## 09/12/2026 — Rodada 07a validada em CI e início do Lote 04.1
- Run #3181 `48224979156` — COMPLETED/SUCCESS, SHA `6753927a1ba7525c4c177a9a6f7b9c6bd37fffe2`. Artefatos Equipe: Windows x64 `16247826892` (88,225,248 bytes), portable `16248191220` (88,221,207 bytes), installer `16248051529` (62,688,229 bytes).
- Run #3182 `48225804868` — COMPLETED/SUCCESS, SHA `f2157dda10c772a11ae4f15034d069423d514209`. Cloud worker tests 22/22 e Windows build/timeline/installer/artifact verification SUCCESS. Artefatos Equipe: Windows x64 `16246654206` (88,225,279 bytes), portable `16246843790` (88,221,209 bytes), installer `16248076638` (62,697,824 bytes).
- Correção 07a validada em CI: blocos com tamanho configurado de 1–10; não atravessa seção/ocorrência; ao terminar a seção/ocorrência atual, prepara o início da próxima como novo bloco; `NextBlockIndex` reinicia em 0. Quatro linhas continua sendo apenas exemplo. Não há integração ao player nem validação acústica real.
- Lote 04.1 inicial preparado em commit `ac88ff730b703bd6de19bced737cfe3804824e82`: extração do comparador cromático para serviço puro testável, rejeição explícita de sequência cromática vazia/silêncio, testes sintéticos de sequência idêntica, transposição global, sequência não relacionada, silêncio e payload inválido. É teste de ranking/candidato, não identificação musical validada nem aplicação automática.
- Relatório de pesquisa técnica: `docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md`. Principais candidatos avaliados: w2v-BERT 2.0 Music Lyrics CTC + ONNX INT8 (alinhamento em mix vocal; sem validação PT-BR publicada), Turbo-Lyrics (modelo PT é speech-trained e exige stem vocal), Qwen3-ASR (PT e música, mas sem benchmark de canto PT-BR), Sylla (GPL-3 e sem PT), CoversBR (metadados/features sem áudio e CC BY-NC-SA). Pesos sem licença/proveniência foram excluídos.
- Próxima ação: enviar o commit do Lote 04.1 à branch depois de #3182; executar CI #3183. Depois ampliar 04.1 para negativos difíceis e margem top-1/top-2, sem inventar threshold. Em seguida 04.2 subsequência/intro variável e caminho referência vocal→instrumental.
- Score acústico permanece 92/100; CI verde não valida sincronismo musical. Nenhuma mudança em layout, player, manual sync ou fallback.


## 09/12/2026 — Checkpoint #3183: Sync Intelligence e plano de lotes
- Execução #3183 / run `48226625394` / commit `52c266762bf2979cfc5ce3305f0201610cd0c7c3`, branch `feature/ai-sync-equipe-right`: `cloud-worker-tests` e `build` COMPLETED/SUCCESS. Artefatos: x64 `16248630056`, portable `16248455810`, installer `16247238623`.
- Documento mestre: `docs/SYNC_INTELLIGENCE_REQUIREMENTS_AND_LOTOS_2026-12-09.md`; contém requisitos, arquitetura proposta, estágios, critérios, restrições e próximos lotes.
- Requisitos centrais confirmados: playback instrumental -> identificação de composição/cover -> localizar referência vocal apropriada e licenciada -> alinhamento vocal -> mapa referência/instrumental -> scheduler com lead medido. Progresso assíncrono permite play a qualquer percentual e continuar depois sem interromper. Resultados só são liberados por estágio após validação.
- Antigo botão IA da aba Ao Vivo vira indicador de sincronismo, nunca abre IA geral. IA geral é separada: manter chat/imagem/vídeo; remover pesquisa musical.
- Pré-análise também em Próxima Música e Pedidos; corrigir janela Pedidos trêmula. Priorizar PT-BR/gospel e internacionalização.
- Sequência: 04.1b, 04.2, 05, 06A, 06B, 07B, 08A, 08B, 08C, 09A, 09B, 09C. Detalhes e gates no documento mestre.
- Não mexer em main, Android, XAML/layout, Player, sync manual/fallback nem alterar score. Score acústico segue 92/100; CI não é prova acústica.


## Retomada de CI — falha #3186 e correção do fixture (09/12/2026)
- Run #3186 / 48228215567, SHA `ff1e3cd00854da01b38de2aa578ffd8164e76163`, branch `feature/ai-sync-equipe-right`: `COMPLETED / FAILURE`.
- Job `cloud-worker-tests`: SUCCESS; job `build`: FAILURE no passo `Test cue timeline`. Build principal do app e testes offline Windows passaram; empacotamento e upload foram pulados por causa da falha no teste de timeline.
- Diagnóstico do fixture: o negativo `Features(7)` era uma transposição uniforme do sinal de referência. Como `ArrangementFeatureComparer` testa as 12 transposições, esse dado não era um negativo independente. O fixture foi substituído por chroma determinístico com classes/intervalos variados por segmento, mantendo o caso de transposição separado no comparador já existente.
- Correção limitada a `ArrangementCandidateRankerTests.cs`; sem alteração de produção, XAML, player, projeção, sincronização manual ou fallback.
- O ambiente local desta sessão não possui .NET SDK; a execução final depende da próxima CI Windows. Não declarar 04.1b concluído antes dela.
- Próxima ação: executar CI no SHA de correção; se passar, registrar o resultado e iniciar 04.2. A falha anterior não foi escondida nem contada como sucesso.


## 09/12/2026 — Portagem seletiva 14G.2 para Equipe (em validação)
- Pedido do usuário: retomar após CI #3319 verde e enviar o maior número seguro de lotes nesta rodada.
- Base de referência: `feature/ai-sync-batch-13c-current-session-guard`, commit de código `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`, CI #3319 / run `48356894551` SUCCESS. Candidato para revisão humana permanece com `CanProject=false`; JSON legado compatível; UI móvel coberta.
- Portagem seletiva em `feature/ai-sync-equipe-right`. Não alterar `main`, não mesclar branches e não copiar/alterar XAML/layout.
- Arquivos adicionados/alterados: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs`, `tests/Lyravoxen.TimelineTests.csproj`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `tests/ai_layout_parity.py`.
- Commits enviados (sequência): `8b3f826eca490c46d5a8309563142fb48d86dce2`, `820e590f119c44362d7b7a9862a40b56388384f6`, `4e65084411a6f5ee9a40d3e6b36bcf7e2cc3d9e9`, `1201bc451bd11891ddd12eface66358f6d9c5332`, `aca8ac3fe0e6516be495f42b80b19b586a63b4d6`, `b78776153e74883db0ac5cc0d080c28660a65dec`, `5d7bd2ca9e4a2626c8a099c536b28b431b9badde`, `0b41b5f30d9160321dcd6fa1ba1d72ad5f100059`, `511f46885f47027fabb70c7e228e7404995a6cd2`, `7e26c16f06f7bfff70fa151b0e7a47fd4c340f0c`, `8929120a6908a5f76a5858b96f4235065d6e54a8`.
- CI #3335 / run `48360606839` falhou no guard estrutural que ainda exigia `act('aiopen')`, obsoleto após migração da aba móvel para `syncstatus`; build Windows foi skipped. CI #3337 / run `48360915481` cancelada por commit posterior; não contar como validação. CI #3339 / run `48360976419` iniciou antes da última correção do renderer.
- Correção do guard foi enviada e o handler `act('syncstatus')` passou a desserializar/renderizar a resposta real; o SHA atual `8929120a6908a5f76a5858b96f4235065d6e54a8` dispara novo gate. Consultar run mais recente antes de declarar status. Não considerar runs canceladas/anteriores aprovadas.
- A falha foi reproduzida/diagnosticada pelos logs; os testes anteriores ao guard passaram. Commits sequenciais geraram runs canceladas por `cancel-in-progress: true`; qualquer correção adicional deve ser agrupada em um único commit por branch.
- 14G.3 permanece bloqueado: os alinhamentos mVocalToolkit/Turbo-Lyrics não instanciam a sessão incremental nem invocam o mapper vocal→playback. Exigir identidade do playback instrumental e execução real do mapper; não inventar IDs/sessão, não publicar cues nem liberar projeção. Manter `CanProject=false`.
- Preservar engines, fallback/offline, sincronismo manual, player, cues, scheduler, projeção/Holyrics e layout Equipe com navegação à direita. Não houve mudança planejada no XAML.
- Estado deste registro: portagem funcional 14G.2 está em CI; aprovação e artefatos Equipe x64/portable/installer aguardam gate final.


## 10/12/2026 — Rodada acelerada a partir da retomada informada #3522
- Usuário forneceu como último checkpoint a execução #3522 / run 48619706903 / commit 4aa72876acfe468a794e1359737e56e771d49628 (feature/ai-sync-original-left), resultado COMPLETED/SUCCESS. Inspecionados diretamente os jobs: cloud-worker-tests SUCCESS e Windows build SUCCESS; timeline, empacotamento Windows x64/portable/installer e verificação dos três artefatos concluídos. Artefatos: x64 16440908457 (88,251,425 bytes; SHA-256 76156e642b4ff14b9b7d930bb750f7ae0044e7248d4efc7d51058486c65cd5ca); portable 16441810371 (88,249,645 bytes; SHA-256 a3ff0f19a50bd80b9b9f4b0d4163edbf090a399c7ce03ae3e3fe01485f525f4b); installer 16440398801 (62,715,161 bytes; SHA-256 80cdfb9341c6c5d502eb89e8c44fcd7097567ea995ff50f747252fb2577b9ead).
- O diff #3522 contém apenas importação de áudio/letra/legenda no workspace e testes do armazenamento. Isso avança a entrada de materiais, mas não executa identificação de cover nem prova sincronismo acústico real.
- A sequência registrada permanece: Equipe primeiro, depois portagem seletiva para Original Left. Não alterar main, merge, Android/APK, XAML/layout, player, projeção, timeline ativa, sync manual ou fallback.
- Auditoria do código Equipe confirmou ArrangementFeatureComparer + ArrangementCandidateRanker (ranking cromático fixo de 48 segmentos, transposição global; status Matched é explicitamente discovery-only), VocalAlignmentComparisonService/Diagnostics (comparação de timelines já existentes, sem alinhar áudio), e ausência de PlaybackReferenceMapper no HEAD consultado.
- Pré-lote 14.3A iniciado na Equipe: adicionado serviço diagnóstico PlaybackReferenceMapper, que valida monotonicidade/identidade de âncoras referência vocal→playback instrumental, estima offset e residual P95/máximo e mantém NeedsReview=true sempre. Adicionado PlaybackReferenceMapperTests.cs com casos de offset constante, drift, ocorrência de refrão, caminho não monotônico e evidência insuficiente; chamadas conectadas ao OfflineTests e itens Compile incluídos no csproj.
- Commits gerados: eea4a1eab4ffd9131ec001bf149d399c817c6a2b (serviço); 3edd5822a62b92ca7aae2502687491472379e670 (test file); 6f86f6e5996259a496b9880d89cae1138cc2ccde (test runner); a6d68db2f237d40008426b182e4bd6ab5ea92270 (csproj).
- IMPORTANTE: ainda não há resultado CI da Equipe para esta sequência. Inspecionar compilação/testes; corrigir erros de integração antes de ampliar. O serviço só mapeia âncoras fornecidas; ainda NÃO extrai âncoras de áudio, não gera WordCue, não autoriza projeção e não é sincronismo real.
- Score acústico oficial permanece 92/100. Não aumentar percentuais sem evidência medida. Corpus cantado PT-BR autorizado, referência/playback pareados, anotações adjudicadas e ensaio i5/Xeon/Holyrics seguem pendentes.


## Correção da CI #3526 — 10/12/2026
- Run 48622699924 / SHA a6d68db2f237d40008426b182e4bd6ab5ea92270: cloud-worker-tests FAILED no `dotnet run` por NETSDK1022: `PlaybackReferenceMapperTests.cs` foi incluído explicitamente no csproj e automaticamente pelo SDK. Não houve erro de lógica do mapper ainda; build Windows foi skipped e sem artifacts.
- Corrigido removendo apenas o `<Compile Include="PlaybackReferenceMapperTests.cs" />` redundante. O SDK continua incluindo o arquivo de teste por default; a referência ao serviço fora do diretório de testes permanece explícita.
- Correção commit: 723128aac73d0e274233bd564655186addd65b9c. Próxima CI ainda precisa confirmar compile, execução das assertions e Windows build. Não declarar lote aprovado até run terminal SUCCESS.


## Correção CI #3527 — classe de teste fora do projeto (10/12/2026)
- Run 48622923519 revelou CS0103: PlaybackReferenceMapperTests não estava visível, pois o SDK inclui arquivos implícitos somente do diretório do projeto e a classe separada ficava numa subpasta/fora do compile glob esperado após organização específica. O step OfflineTests falhou; build foi pulado; sem artifacts.
- Correção consolidada: movida a classe de assertions do mapper para o final do Program.cs, arquivo já compilado no projeto; chamada direta removida e teste invocado no próprio runner. Removido o arquivo auxiliar redundante PlaybackReferenceMapperTests.cs. O serviço PlaybackReferenceMapper.cs permanece ligado explicitamente via csproj.
- Commits corretivos: Program.cs 912d8a24fe9be55181756d0b003fb6423c00c47d; remoção do arquivo auxiliar 8064585706b1303cc7fabc84a6b22ced5b398466. Próxima CI deve validar compile + asserts + Windows build. Ainda não declarar 14.3A aprovado.


## Interrupção operacional #3528 — 10/12/2026
- Run 48623101674 / #3528 / SHA 912d8a24fe9be55181756d0b003fb6423c00c47d foi CANCELLED por `cancel-in-progress` quando os commits documentais subsequentes foram enviados. Os jobs cloud-worker-tests e build ficaram cancelados; não existe resultado sobre a correção compilada neste run.
- Para evitar mais cancelamentos: encerrar pré-registro documental em um commit único antes da próxima alteração de código; enviar um único commit de código consolidado por branch; não atualizar documentos enquanto Actions estiver em andamento. Atualizações documentais serão feitas somente após CI terminal.
- A correção de runner está no HEAD de Equipe, mas não foi efetivamente testada pela #3528. A próxima ação é inspecionar os refs/HEAD e disparar uma única CI consolidada; aguardar terminal SUCCESS/FAILURE antes de qualquer outro push.


## 10/12/2026 — Correção consolidada antes do novo gate Equipe
- Run #3528 foi cancelada por novos pushes, sem resultado de teste; registrar apenas CANCELLED.
- Nova consolidação do lote 14.3A: `Program.cs` contém agora método `TestPlaybackReferenceMapper()` e chamada explícita no runner (commit c33ebe4497010d71be186713d293bb7771c097ef). O teste não depende de arquivo auxiliar externo. `PlaybackReferenceMapper.cs` agora rejeita conflito de SectionId dentro de uma mesma OccurrenceId (commit b80d7a2a1e784fa28b299d64f91c9db689b44787).
- O serviço mapeia somente âncoras fornecidas; não encontra âncoras em áudio, não cria cues nem libera projeção. O teste cobre offset, drift, repetição e abstenção, sem ser evidência acústica.
- Após estes commits, não enviar mais commits até a nova Actions terminar. Documentar somente após estado terminal. Ainda não declarar 14.3A concluído.


## Correção CI #3531 — C# top-level statements (10/12/2026)
- Run 48623352009 / #3531 / SHA c33ebe4497010d71be186713d293bb7771c097ef: `cloud-worker-tests` FAILURE em compile (`CS8803: Top-level statements must precede namespace and type declarations`); build Windows skipped, sem artifacts.
- Causa: o método `TestPlaybackReferenceMapper()` foi anexado depois de declarações de tipos ao fim do Program.cs. Corrigido movendo o método para a região de métodos top-level antes da primeira declaração de tipo, mantendo a chamada do teste no runner.
- Commit da correção: c367095d0a7b5f02b15c2db8551352fe17ceeb3f. Não foi enviado commit posterior ainda; a próxima CI deve confirmar a compilação/testes e Windows build. O lote segue em validação.


## Ajuste da correção CS8803 — 10/12/2026
- Revisão do HEAD posterior à primeira correção constatou que o método `TestPlaybackReferenceMapper()` ainda permanecia após a primeira declaração de tipo; a posição anterior não tinha sido corrigida de fato. Foi movido agora para imediatamente antes de `sealed class StubHandler`, mantendo a chamada no runner.
- Novo commit: a76d9d8ca4d08d077bbc5bf37d987f8b48908634. Esta é a revisão estrutural efetiva. Nenhuma CI nova foi considerada ainda; aguardar execução sem novos pushes.


## Pré-registro de execução — 14.3A mapper em correção (10/12/2026)
- Última alteração de código: commit `181301619608207af8a9b36ee0c4c039824bb4d4`, que move `TestPlaybackReferenceMapper()` antes do primeiro tipo auxiliar, para a região de funções top-level estáticas.
- Runs anteriores #3526, #3527 e #3531/#3533 falharam por integração do teste (Compile duplicado, classe de teste fora do projeto e CS8803); #3528/#3530 canceladas. Nenhuma dessas runs aprova 14.3A.
- Aguardar a CI do commit de código e não enviar outro push durante execução. Só após terminal SUCCESS seguir para 14.3B; se falhar, corrigir a causa pelo log e consolidar novo push único.

## Reposicionamento efetivo do teste 14.3A — 10/12/2026
- Run #3533 / 48623636844 falhou novamente em CS8803 (Program.cs linha 2110) porque o método ainda estava depois de tipos auxiliares. O log do CI apontou a linha do método; inspeção do HEAD localizou o primeiro método top-level estático existente (`TestVocalStemManifestValidator`) antes da declaração de tipos.
- Correção efetiva: movido `TestPlaybackReferenceMapper()` para a região de funções top-level, imediatamente antes de `TestVocalStemManifestValidator`, no commit `181301619608207af8a9b36ee0c4c039824bb4d4`. Verificação estrutural: índice do novo método 33245, primeira classe auxiliar `StubHandler` no índice 35179.
- A CI #3533 ainda é FAILURE; esta nova alteração precisa de uma CI própria. Não houve PASS do lote 14.3A ainda.


## Correção estrutural final do teste 14.3A — 10/12/2026
- #3534 / 48623800051 falhou novamente em CS8803, agora apontando a linha 630: a região de funções top-level já tinha cruzado declarações de tipos. O método separado foi removido e suas assertions foram inseridas diretamente no runner top-level após `TestAlignmentRecoveryShadowCoordinator(root)`, antes de qualquer tipo. Não há mais função `TestPlaybackReferenceMapper()` nem chamada auxiliar; os asserts executam inline no mesmo corpo do programa.
- Commit corretivo: `508f70232c295d04c5f151e6fb92bcc8a1e25a42`. Próxima CI é o primeiro gate que pode validar essa estrutura. O serviço mapper permanece incluído no `.csproj`; score acústico 92/100 e estado musical pendente inalterados.


## Checkpoint validado #3538 — 10/12/2026
- Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/48624857868 — run id 48624857868; branch `feature/ai-sync-equipe-right`; commit `c04934edde4bb390987af13c319066f13abae6ba`.
- Resultado terminal: cloud-worker-tests success; Windows build success. Etapas relevantes com SUCCESS: OfflineTests, Help coverage, C# static checks, AI technology parity, assets/worker, WhisperX diagnostics, Qwen3-ASR guards, Cloudflare Worker, Playwright Chromium, formulário público e página remota; Windows: testes transacionais, inferência real Qwen3 offline, restore, Rust/native adblock, build, payload, bundle native engine, extensão oficial uBlock Origin Lite, cue timeline, ZIP portable, installer e verificação dos 3 artefatos.
- Artefatos publicados e íntegros:
- Lyravoxen-Equipe-Windows-x64: ID 16444269227; 88234542 bytes; expired=false.
- Lyravoxen-Equipe-Windows-x64-portable: ID 16444212883; 88233385 bytes; expired=false.
- Lyravoxen-Equipe-Installer-Windows-x64: ID 16443263519; 62701154 bytes; expired=false.
- `tests/Lyravoxen.OfflineTests/Program.cs` foi restaurado do checkpoint verde #3487 (`389bca6d59feae9bb0b17c0c99252e670e70e911`); a validação do mapper está isolada em `tests/PlaybackReferenceMapper.Tests/`, sem alterar a estrutura do runner original.
- Lote 14.3A: `PlaybackReferenceMapper` é diagnóstico-only. Recebe âncoras previamente fornecidas, valida monotonicidade/identidade de ocorrência e mede offset/resíduo; mantém `NeedsReview=true`. Não extrai âncoras do áudio, não gera WordCue, não aciona scheduler nem libera projeção. O projeto de teste separado ainda precisa de execução dedicada na CI antes de considerar suas assertions aprovadas.
- Limite: #3538 comprova testes cloud, testes da aplicação e build/empacotamento Windows da Equipe. Não comprova sincronismo acústico real voz→instrumental nem teste prático em PC i5/Xeon/Holyrics com gravações cantadas PT-BR autorizadas. Score acústico oficial permanece 92/100; não aumentar por CI ou fixtures.
- Próxima ação técnica: Lote 14.3B para extrair âncoras acústicas reais via alinhamento por subsequência/cross-similarity em gravações autorizadas pareadas vocal/instrumental; medir offset, P95, máximo e drift; manter shadow-only e abstenção quando ambíguo. Equipe primeiro; após CI verde e amostras reais, portagem seletiva para Original Left.
- Restrições mantidas: não alterar main, não mesclar, não alterar Android/APK, XAML/layout, player, timeline ativa, sync manual, projeção ou fallback.

## 10/12/2026 — Roteiro de aceleração: device testing, skills de agente e avaliação acústica

- Pedido do usuário: adotar tecnologias de teste em dispositivos/plataformas quando forem viáveis e acelerarem; integrar tecnologias/skills de sincronismo quando apresentarem vantagem comprovada; implementar skills de agentes úteis; registrar roteiro, decisões, comandos e resultados no GitHub para retomada pela última CI.
- Catálogo criado em `docs/TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md` (commit `1378e34b1095cc60b4d97d43816309eb56501afe`). Ele é uma lista de avaliação, não significa que serviços pagos foram contratados ou ferramentas instaladas.
- Diagnóstico #3540 (run `48628150431`, commit `479620421899155cb0f115dd2718de393f3172b1`) e #3541 (run `48629001206`, commit `1817ee560fd0ad10087169983cfdba48df7ec544`): ambos falharam no `Test cue timeline`, teste 14.3B de abstenção quando duas subsequências igualmente fortes disputam top-1. Restore, build .NET, engine Rust e etapas de bundle anteriores passaram; não é falha geral de runner. #3541 repetiu a mesma falha, portanto margem ainda não corrigida.
- Ação imediata do próximo lote: inspecionar implementação e fixtures do ChromaSubsequenceAligner; distinguir candidatos da mesma ocorrência (deduplicar transposições/janelas equivalentes) de ocorrências temporais independentes (preservar como alternativas); corrigir margem e acrescentar regressões para duplicata legítima e ambiguidade real. Não mascarar teste nem reduzir assertividade.
- Estratégia de teste: reutilizar Playwright já presente no workflow para formulário/controle remoto web; avaliar FlaUI para UI WPF Windows e Maestro/Appium apenas após confirmar alvo móvel e formato instalável; avaliar AWS Device Farm/BrowserStack como prova de conceito, sem credenciais/custos sem aprovação. Teste em PCs reais deve incluir matriz Windows/CPU/RAM e hardware i5/Xeon quando disponível. Serviços cloud não substituem testes físicos de áudio/latência.
- Estratégia de áudio: manter motores atuais como baseline; benchmark A/B isolado de WhisperX, MFA, librosa, madmom e DTW em corpus PT-BR cantado autorizado. Nenhum candidato será promovido automaticamente. Essentia requer revisão AGPL-3.0; stable-ts está arquivado; Demucs original sem manutenção ativa; verificar licença/pesos de cada modelo e pacote.
- Skills de agente planejadas em `.agents/skills/`: `audio-sync-evaluation`, `device-farm-testing`, `ci-failure-triage`, `tool-and-model-audit`. São instruções versionadas para agentes, não motores novos nem prova de execução. Fixar critérios de segurança/licença e produzir artefatos verificáveis.
- Arquitetura WPF confirmada em `src/Lyravoxen.Desktop/*.csproj` (`net8.0-windows`, WPF); workflow já usa Playwright para páginas web e executa cloud-worker-tests + build Windows. Não introduzir Detox (React Native) nem automação mobile nativa até existir app mobile compatível na branch autorizada.
- Escopo desta etapa: documentação, skills e harness de testes isolado. Preservar UI/XAML/layouts, player, cues/timeline ativa, motores aprovados e operação atual. Não alterar `main`, não fazer merge, não misturar Principal/Equipe, não alterar Android/APK/DeX.
- Ordem de execução: (1) fechar CI #3541; (2) skills de agente e guardrails; (3) ampliar testes de desktop WPF com FlaUI em job Windows separado/opt-in; (4) avaliar device farm em POC; (5) benchmark A/B dos motores em áudio autorizado; (6) integrar apenas candidato com ganho medido, licença aprovada e fallback estável; (7) portar seletivamente para Principal após Equipe verde e comparar diffs.
- Limites: nenhum serviço cloud pago será habilitado sem consentimento; não guardar gravações privadas em device farms; não enviar áudio/lyrics a terceiros sem autorização; não afirmar compatibilidade universal com dispositivos sem matriz de resultados.
- Último commit documental conhecido antes deste roteiro: `1378e34b1095cc60b4d97d43816309eb56501afe`. Esse commit não gerou workflow push porque o workflow ignora arquivos Markdown (`paths-ignore`). A CI #3541 continua a última CI de código conhecida; verificar novas execuções antes de qualquer novo push.



## 10/12/2026 — Implementação inicial de skills e FlaUI; fixture 14.3B corrigido

- Skills locais versionadas em .agents/skills/: audio-sync-evaluation (commit 01fb61e72d902146e29b6ff39379d9f518d4ce40), device-farm-testing (ceee6982fd2cf3c74a8a17e99d0f5dd49105f817), ci-failure-triage (3a2e87181107b197864af1dbf36ee0e36ce86f4d), tool-and-model-audit (b41a631e16825b7016ce006a6adf40dddb9f8c44), índice 4de34367222d07bfa307e429461126399a08ba53. Skills são instruções de agente, não engines ou modelos instalados.
- FlaUI integrado inicialmente no Equipe: projeto tests/Lyravoxen.DesktopUiSmokeTests, pacotes FlaUI.Core/UIA3 5.0.0 e job isolado Desktop UI smoke test (Equipe / FlaUI) no workflow. Commits: csproj 765bd8d07f00ac3d2bc4305d3a8d38d02cf5bf13; harness 54af23586ea6abdad1b745af6887273100b3242a; workflow abe0c77b691809fac69632b26a9e3c277378730b; diagnóstico de versão 341141532a4a96e1b237b87096cd81c00193d729.
- Runs #3542 (48632766864), #3543 (48632773708) e #3544 (48632782678) foram cancelados pela sequência de pushes na mesma branch, coerente com concurrency.cancel-in-progress: true. Não usar como prova de falha do FlaUI nem de aprovação.
- CI #3545 (48632836770) iniciou no SHA 341141532a4a96e1b237b87096cd81c00193d729; no momento deste registro o job cloud-worker-tests ainda executava OfflineTests. O HEAD da branch já avançou para 74481503353c7d03c8d3f6f93feb0aff6c69448f; portanto #3545 não valida esse commit posterior.
- Inspeção do teste 14.3B encontrou fixture temporalmente inválido: a cópia duplicada reutilizava timestamps antigos e fazia o relógio voltar. Corrigido em 74481503353c7d03c8d3f6f93feb0aff6c69448f deslocando a segunda ocorrência para timestamps monotônicos. É correção de teste, não alteração da engine. Ainda requer CI no SHA novo.
- Próximo passo: deixar #3545 terminar; depois executar CI no HEAD 744815... sem empilhar pushes. Confirmar primeiro que o fixture corrigido passa e que o job FlaUI realmente inicia o executável WPF e encontra o título da janela. Não declarar validação antes de SUCCESS.
- FlaUI 5.0.0 escolhido porque o NuGet declara suporte .NET 8; FlaUI 6.0 passou a focar .NET 10 e removeu .NET 6. Fontes: https://www.nuget.org/packages/FlaUI.Core/5.0.0 e https://github.com/FlaUI/FlaUI/blob/main/CHANGELOG.md.


## 10/12/2026 — Atualização de execução CI #3545–#3547
- #3545 / run 48632836770 (SHA 341141532a4a96e1b237b87096cd81c00193d729) foi CANCELLED por push subsequente; não validou FlaUI nem fixture.
- #3546 / run 48632925756 (SHA 74481503353c7d03c8d3f6f93feb0aff6c69448f) também foi CANCELLED por push subsequente; não validou a correção temporal.
- #3547 / run 48633083802 está IN_PROGRESS/QUEUED no SHA `1f8502b3ed9af041b773af11dc0cac243706c813`, que contém FlaUI, workflow e fixture de timestamps monotônicos, além da asserção de janela habilitada. Na última consulta, cloud-worker-tests havia iniciado no passo checkout; aguardar resultado terminal e ler todos os jobs.
- Causa das interrupções: múltiplos commits sequenciais na mesma branch acionaram `concurrency.cancel-in-progress: true`. Regra reforçada: consolidar alterações relacionadas e evitar novos pushes até run terminar. Não fazer novo push enquanto #3547 estiver ativo.

 
## 10/12/2026 — Diagnóstico terminal do CI #3547 e próximo lote FlaUI

- Run #3547 / ID `48633083802`, SHA `1f8502b3ed9af041b773af11dc0cac243706c813`, branch `feature/ai-sync-equipe-right`: terminou com conclusão geral FAILURE.
- Jobs `cloud-worker-tests` e `build` terminaram SUCCESS. Foram aprovados: continuidade, offline media tests, Help coverage, C# static checks, AI layout parity, assets, WhisperX evaluator, Qwen3-ASR manifest guards, Cloudflare Worker, Playwright do formulário público e da página mobile do Controle Remoto, build .NET/Rust, offline Qwen3 chat smoke, timeline, ZIP portable, instalador e verificação dos três artefatos.
- No job `build`, o passo `Test cue timeline` terminou SUCCESS; portanto o fixture de ambiguidade temporal corrigido em 744815... passou neste SHA.
- Única falha: job isolado `Desktop UI smoke test (Equipe / FlaUI)`, job ID `149467070421`. O artefato foi baixado com digest SHA-256 verificado. O executável abriu, mas FlaUI retornou a primeira janela top-level com título `Please wait while the application opens`; o harness comparou imediatamente esse título com `Estúdio de Letras` e falhou em Program.cs:37. A aplicação usa SplashScreen WPF em `Assets/LyravoxenSplash_Compact.png`; MainWindow.xaml declara título `Lyravoxen | Estúdio de Letras`. Diagnóstico: provável defeito no harness por tratar a primeira janela/splash como janela principal, não evidência suficiente de falha do aplicativo. Ainda não está validado até o harness esperar a janela principal real.
- Log adicional: o encerramento tentou fechar a janela transitória e deixou processo ativo; o runner limpou processos órfãos. Corrigir limpeza para encerrar o processo com segurança após teste.
- Próxima alteração isolada: no projeto `tests/Lyravoxen.DesktopUiSmokeTests`, enumerar janelas top-level e aguardar até 60s por título que contenha `Estúdio de Letras`; validar IsEnabled; registrar título/versão; em finally encerrar o processo iniciado, com fallback de kill apenas para o processo do próprio teste. Não alterar App.xaml.cs, MainWindow.xaml, serviços, engines, timeline, player ou layouts.
- Depois de aprovar Equipe, portar seletivamente o harness/workflow para `feature/ai-sync-original-left`, confirmando o nome do executável e preservando o XAML Principal. Não alterar `main`, não fazer merge e não tocar Android/APK/DeX.
- Paridade obrigatória: qualquer funcionalidade Windows que tenha uso remoto deve ter equivalente no Controle Remoto; atualizar Ajuda e tutoriais relacionados. Nesta etapa FlaUI é apenas teste de desktop; Playwright da página mobile já passou, mas isso não substitui teste físico no celular.
- Respeitar `concurrency.cancel-in-progress: true`: documentação pode ser atualizada com paths-ignore; após consolidar o patch do harness, fazer um único push de código e aguardar CI terminal antes de novo push.

 
## 10/12/2026 — CI #3548: build/artefatos aprovados; FlaUI bloqueado por API do harness

- Run #3548 / ID `48635953552`, SHA `066b1e0c481163cc0ee8b74b53abc1d73a195dd1`, branch `feature/ai-sync-equipe-right`: conclusão geral FAILURE.
- `cloud-worker-tests` SUCCESS e `build` SUCCESS. O passo Test cue timeline passou. Os três artefatos foram publicados: Windows x64 ID `16451580597` (88,240,124 bytes); portable ID `16451545669` (88,236,933 bytes); installer ID `16450529041` (62,710,641 bytes). Todos não expirados.
- Única falha no job FlaUI `149476296473`: compilação do harness, erros CS1061 em `Program.cs` linhas 45, 47, 83, 84, 90 e 91: FlaUI.Core 5.0.0 não expõe `Application.Process`. A falha ocorreu antes de executar o aplicativo; portanto a hipótese de que o novo polling encontrou a janela principal ainda não foi testada.
- API oficial FlaUI 5.0.0 consultada: `Application` expõe `HasExited`, `ExitCode`, `Close(bool killIfCloseFails = true)`, `Kill()` e `GetAllTopLevelWindows(automation)`; o campo interno `_process` é privado. Corrigir o harness usando essas APIs públicas: `app.HasExited`, `app.ExitCode`, `app.Close(killIfCloseFails: false)` e `app.Kill()` como fallback.
- Lacuna adicional identificada: `tests/PlaybackReferenceMapper.Tests/Program.cs` executa somente `ChromaSubsequenceAlignerTests.Run()`; o csproj não inclui `PlaybackReferenceMapper.cs`, e o workflow não executa esse projeto. Portanto 14.3A mapper ainda não tem teste ativo dedicado. O teste 14.3B está coberto pelo passo Test cue timeline, aprovado em #3548.
- Próximo patch consolidado: corrigir a API FlaUI; incluir testes executáveis para PlaybackReferenceMapper e extração temporal WAV; executar o projeto de testes de sincronismo em job separado para paralelizar com cloud/Playwright; evitar cancelamento de runs por SHA, sem disparar pushes concorrentes desnecessários.
- Não alterar produto, XAML, layout, player, timeline ativa, engines estáveis, Android/APK/DeX. Manter Equipe primeiro; portar para Original-left após CI verde. Toda funcionalidade aplicável ao operador móvel precisa de paridade no Controle Remoto e atualização da Ajuda/tutoriais.

 
## 10/12/2026 — CI #3550 verde e primeiro gate paralelo 14.3A/B/C

- Run #3550 / ID `48637672937`, SHA `ba68f5c5bc85100312fb992d387ea359aa7713a6`: conclusão SUCCESS em todos os jobs. cloud-worker-tests SUCCESS; Remote Control and public form (Playwright) SUCCESS; build Windows SUCCESS; FlaUI SUCCESS.
- FlaUI executou o app publicado (digest SHA-256 conferido), localizou `Lyravoxen | Estúdio de Letras`, confirmou janela habilitada e versão `1.1.0.0`. A mensagem `Application failed to exit` é Logger.Info da API FlaUI Close quando a janela não fecha graciosamente; o fallback `Application.Kill()` espera o encerramento e o job passou. Não foi falha de teste.
- Artefatos #3550: Windows x64 ID `16451202413` (88,240,134 bytes); portable ID `16451337306` (88,236,921 bytes); installer ID `16451257413` (62,706,072 bytes); todos não expirados.
- Run #3551 / ID `48638639957`, SHA `4003b54c3a2e08a2c90e4faa9fb8fa125cb8f167`: cloud-worker-tests SUCCESS e Remote Control/Playwright SUCCESS; os dois jobs Sync engine tests (ubuntu-24.04 e windows-latest) falharam no novo teste de agrupamento de janelas sobrepostas. Build foi corretamente skipped pelo gate.
- Nos dois sistemas, compilação do projeto de testes passou e os testes iniciais de localização cromática/similaridade passaram. Falha na assertion `14.3B agrupa janelas deslizantes sobrepostas...`: limiar de overlap 0.75 não suprime janela vizinha com sobreposição calculada ≈0.746; top-2 permanece ≈0.755, margem abaixo de 0.25. Ajuste previsto para limiar 0.74, mantendo ocorrências realmente distintas (ex.: repetição com 1,5s de separação) fora do mesmo cluster.
- Os testes do mapper 14.3A/14.3C e da extração WAV ainda não foram executados, pois o runner parou na primeira assertion. O warning CS8603 vem do shim de teste declarar AudioContentHash nullable; alinhar o shim ao modelo de produção (string não nula).
- Próximo patch: overlap threshold 0.74 e shim não nulo; manter o teste de repetição de ocorrência distinta e o teste de abstenção. Reexecutar os dois sistemas. Se passar, validar os testes seguintes de mapper/interpolação e extração WAV sintética. Isso não é ainda validação acústica com gravação autorizada.
- CI agora paraleliza cloud, Playwright e sync-engine tests (Ubuntu 24.04 + Windows); build aguarda os gates. Concurrency por branch+SHA evita cancelamento entre commits diferentes.
- Não alterar main, não fazer merge, preservar Principal/Equipe e Android/APK/DeX. Controle Remoto e Ajuda continuam critérios de paridade para recursos aplicáveis.

 
## 10/12/2026 — CI #3552: suíte de sincronismo 14.3A/B/C verde em dois sistemas

- Run #3552 / ID `48639158067`, SHA `48f021316fcc9f21601c482234819504b2667ec0`: cloud-worker-tests SUCCESS; Sync engine tests Ubuntu 24.04 SUCCESS; Sync engine tests Windows SUCCESS; Remote Control/Playwright FAILURE; build e FlaUI ficaram SKIPPED pelo gate.
- A suíte de sincronismo passou em Ubuntu e Windows: 7 checks Chroma (localização em intro/outro, similaridade/cobertura, supressão de janelas vizinhas, transposição global, abstenção em ocorrências repetidas, silêncio, dimensão inválida); 5 checks PlaybackReferenceMapper (mapa monotônico, identidade de ocorrência, identidade de seção, retrocesso, interpolação vocal→playback sem extrapolação); 4 checks WAV (decodificação PCM, timestamps monotônicos, cromagrama não nulo de sinal sintético, silêncio nulo).
- Correção NMS: threshold de sobreposição 0.74 separa janelas deslizantes da mesma ocorrência sem suprimir uma segunda ocorrência com 1,5s de separação. O runner confirma ambos os cenários.
- Limite importante: WAV sintético valida decodificação e extração de features, não sincronismo acústico de música real nem voz PT-BR cantada. Ainda não há gravação autorizada/holdout real no teste.
- Falha Playwright: `Install Playwright Chromium` chamou `playwright install --with-deps`; o apt falhou ao consultar `packages.microsoft.com/ubuntu/24.04/prod` com HTTP 403. Não é falha do Controle Remoto nem do teste de browser. Próximo patch: retirar `--with-deps` e instalar apenas o binário Chromium via CLI local do pacote já instalado; os runners já têm dependências comuns. Se o lançamento do browser apontar biblioteca ausente, adicionar apenas dependências Ubuntu específicas sem atualizar todos os repositórios externos.
- Próximo: corrigir instalação Playwright, CI completo verde; depois portar seletivamente os testes e FlaUI para Principal/Original-left, sem alterar layout. Em seguida avançar 14.3D/14.3E: comparação de áudio autorizado, mediana/P95/máximo/drift/holdout e integração shadow/preview sem liberar cues/projeção antes dos gates.
- Não alterar main, não fazer merge, preservar Principal/Equipe e Android/APK/DeX. Paridade de operações aplicáveis no Controle Remoto e Ajuda/tutoriais atualizados seguem obrigatórias.

 
## 10/12/2026 — auditoria e atualização de GitHub Actions para Node 24

- CI #3553 passou integralmente; os logs ainda registraram aviso de depreciação Node.js 20 em actions/checkout@v4, actions/download-artifact@v4 e actions/setup-dotnet@v4.
- Auditoria dos releases oficiais e action.yml confirmou runtimes Node 24 nas versões atuais: checkout v7.0.1, setup-dotnet v6.1.0, setup-node v7.2.0, setup-python v7.1.0, cache v6.1.0, upload-artifact v7.0.2 e download-artifact v8.0.2.
- Próximo commit atualizará apenas as referências de actions no workflow; sem mudança de produto, UI, engines ou artefatos. Validar novamente build, cache, upload/download e FlaUI em cada branch.

 
## 10/12/2026 — Equipe e Principal validadas; próximo sublote 14.3D

- CI #3553 / 48639551234 / SHA e6b3e2635e8e9c793860eeffb534850445b08171: SUCCESS completo. Cloud, Playwright do Controle Remoto/formulário, sync-engine-tests Ubuntu 24.04 e Windows, build Windows e FlaUI Equipe passaram.
- CI #3554 / 48640417149 / SHA 9682f417cf263f0264af4729921b9ce18ed5785e: SUCCESS completo na branch Principal. Cloud, Playwright, sync-engine-tests Ubuntu/Windows, build e FlaUI Principal passaram. Janela `Lyravoxen | Estúdio de Letras`, versão 1.1.0.0.
- Artefatos Principal #3554: Windows x64 ID 16453837056 (88,260,194 bytes); portable ID 16452433795 (88,256,305 bytes); installer ID 16452209078 (62,720,099 bytes). Não expirados.
- CI #3555 (Equipe) e #3556 (Principal) validam upgrades de GitHub Actions para Node24; em andamento na última consulta. Todos os gates de teste e build passaram até agora; FlaUI Equipe e o build/instalador Principal estão em andamento.
- 14.3A/B/C já está testado nos dois OS e nas duas linhas. Próximo sublote 14.3D: PlaybackReferenceAlignmentService para transformar segmentos temporais da gravação vocal em âncoras do playback instrumental, usando busca cromática por segmento, janelas de busca opcionais e restrição monotônica entre segmentos. Resultado permanece NeedsReview e não cria WordCue/projeção.
- Testes 14.3D previstos: dois segmentos únicos com offsets diferentes; repetição ambígua deve abster; janela de busca explícita deve desambiguar; playback fora de ordem deve rejeitar; interpolação sem extrapolação.
- Ainda falta 14.3E: avaliação com gravações autorizadas reais, holdout e métricas median/P95/max/drift/confiança; depois integração shadow/preview e paridade de controles no Controle Remoto + Ajuda. WAV sintético não prova sincronismo real.
- Preservar layouts, não alterar main, não fazer merge, não alterar Android/APK/DeX.

 
## 10/12/2026 — diagnóstico FlaUI após upgrade Node 24

- CI #3555 (Equipe) e #3556 (Principal): cloud, Playwright, sync-engine-tests Ubuntu/Windows e build/artefatos SUCCESS. Falha exclusiva no job FlaUI.
- Download Artifact v8 baixou os artefatos corretamente e conferiu SHA-256. Não houve erro de empacotamento nem de runtime da aplicação reportado antes do teste.
- Erro FlaUI: COMException 0x80131505 `Operation timed out` em `Application.GetAllTopLevelWindows`, dentro de UIAutomation `FindAllChildren` global filtrado por PID. O método de enumeração global do desktop é o ponto instável; não é evidência de falha do executável.
- Correção do harness: enumerar HWNDs Win32 com `EnumWindows`, filtrar pelo `Application.ProcessId`, ler título por `GetWindowText`, anexar FlaUI com `automation.FromHandle(hwnd).AsWindow()` e manter retry para COMException transitória. Continuar exigindo título `Estúdio de Letras`, IsEnabled e versão do executável.
- Não alterar o produto, XAML, player ou layout. Reexecutar FlaUI em Equipe e Principal.


## 10/12/2026 — pré-registro de portagem 14C.1 + correção FlaUI

- Contexto cruzado: Principal `feature/ai-sync-original-left` validou 14C.1 no commit `aa2e67bd79c13c913359f05c3712389b21ec3d6c`, CI #3575 / run 48681561011 SUCCESS em seis jobs. O serviço agora exige evidência tipada e provider externo, sessão única e hashes dos dois áudios; o booleano legado não autentica origem.
- Baseline Equipe: branch HEAD confirmado `7e838e09421a23f51cb5433e572e6e695c2fa208`. A variante já contém `PlaybackReferenceMapper`, `PlaybackReferenceAlignmentService` e suíte isolada `tests/PlaybackReferenceMapper.Tests`; não existe ainda `VocalToInstrumentalAnchorMapper.cs`. A portagem será aditiva e não substituirá esses serviços 14.3A–D.
- CI Equipe #3560 / run 48642918423 / SHA `7e838e0`: cinco jobs passaram; somente Desktop UI smoke/FlaUI falhou ao compilar `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs` com CS1628 na linha 118: parâmetro `out queryError` capturado pela callback de `EnumWindows`. Correção mínima planejada: usar variável local capturável e copiar o valor para o parâmetro out após a callback; manter enumeração Win32 por PID, título da janela e critérios FlaUI existentes.
- Intenção 14C.1 Equipe: adicionar `src/Lyravoxen.Desktop/Services/VocalToInstrumentalAnchorMapper.cs` com contrato tipado de evidência (SessionId, producer/version/method, SHA vocal/playback e artefato por evento), trust provider obrigatório, sessão homogênea, fail-closed e saída apenas MappedForReview. Manter `IndependentlyExtracted` apenas por compatibilidade; nunca aceitar o booleano como prova.
- Arquivos planejados adicionais: `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj` e `tests/PlaybackReferenceMapper.Tests/Program.cs` para testar 14C.1 sem reabrir o runner OfflineTests antigo; `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs` para correção CS1628; `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` para registro.
- Testes planejados: provider ausente/rejeitado/lançando exceção; evidência ausente/incompleta; sessão, produtor, método e hashes de áudio divergentes; artefato diferente do fingerprint; flag legada ignorada; monotonicidade, escala, ambiguidade, identidade de eventos, não extrapolação e preservação de SectionId/OccurrenceId/Layer; regressões existentes 14.3A–D e FlaUI.
- Proteções: não alterar XAML/layout Equipe, Player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual/fallback, controle remoto fora do necessário, Android/APK/DeX ou main. Preservar os serviços 14.3A–D atuais e seus testes. Provider de teste será explicitamente fixture; não alegar confiança acústica de produção.
- Sequência: este pré-registro vem antes de qualquer código; aplicar patch aditivo e correção mínima; executar uma CI consolidada; ler logs se houver falha; após SUCCESS verificar os três artefatos Equipe e atualizar os registros.
- Score acústico permanece 92/100; 14C.1 ainda depende de trust provider real, trust anchor legítimo e gravações autorizadas para produção.


## 10/12/2026 — portagem Equipe 14C.1 enviada; CI ainda não apareceu

- Commit funcional único: `27d412a29b282fed450977d14334488ba41d2770` — `feat(sync): port trusted 14C anchors and fix Equipe FlaUI smoke`.
- Arquivos alterados (somente quatro): novo `src/Lyravoxen.Desktop/Services/VocalToInstrumentalAnchorMapper.cs`; `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj`; `tests/PlaybackReferenceMapper.Tests/Program.cs`; `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`.
- A portagem adiciona contrato tipado de proveniência, provider externo obrigatório, mesma sessão/producer/version/method, hashes SHA-256 dos dois áudios e do artefato por evento, fail-closed e resultado somente MappedForReview. Os serviços `PlaybackReferenceMapper`, `PlaybackReferenceAlignmentService`, `ChromaSubsequenceAligner` e os testes 14.3A–D foram preservados; não houve alteração de XAML/layout.
- A suíte isolada `PlaybackReferenceMapper.Tests` agora inclui regressões 14C.1 para provider ausente/rejeitado/com exceção, evidência ausente, sessão e hashes cruzados, fingerprint/artefato, booleano legado, identidade de evento, monotonicidade, ambiguidade, escala, não extrapolação e identidade de ocorrência.
- Correção FlaUI: CS1628 eliminado usando `localQueryError` dentro da callback `EnumWindows` e atribuição a `queryError` após o retorno; preservados filtro por PID, enumeração Win32 e inspeção da janela Principal/Equipe.
- Verificação do commit: branch HEAD foi movido para `27d412a`; diff contém apenas os quatro arquivos listados. Na primeira consulta, `fetch_commit_workflow_runs` e status combinado ainda não retornaram execução/status para esse SHA. Não declarar CI disparada ou aprovada; acompanhar Actions. Se não surgir run, usar somente um mecanismo real disponível; não inventar workflow dispatch.
- Score acústico permanece 92/100. O provider nos testes é fixture; não há ainda provider criptográfico acústico de produção, trust anchor provisionado ou gravações autorizadas. A portagem valida contrato, não sincronismo real.
- Próximo passo: conferir CI do SHA exato `27d412a`; corrigir por logs qualquer falha; após SUCCESS verificar os três artefatos Equipe. Não fazer portagem inversa nem alterar Principal, main, Android/APK/DeX ou layouts.


## 10/12/2026 — Equipe 14C.1 e FlaUI validados; próximo sublote 14C.2

- CI #3576 / run 48683180299 / commit `27d412a29b282fed450977d14334488ba41d2770`: COMPLETED / SUCCESS em seis jobs: cloud-worker-tests, Sync engine tests Windows, Sync engine tests Ubuntu, Playwright Remote Control/public form, build Windows e Desktop UI smoke Equipe/FlaUI.
- O projeto isolado `PlaybackReferenceMapper.Tests` passou nos dois OS, incluindo os novos testes 14C.1 e as regressões cromáticas/segmentadas 14.3A–D. Cloud e Playwright passaram. Build Windows e smoke FlaUI Equipe passaram; a falha CS1628 do #3560 foi corrigida com variável local na callback e confirmada nesta execução.
- Artefatos Equipe verificados para SHA `27d412a`:
  - Installer ID `16473139149`, 62,720,581 bytes, SHA-256 `62bbc0f701cd5f7c9056a996297c40ee449d2731bfc7a481a7daba470d2c2e23`.
  - Portable ID `16471574334`, 88,249,132 bytes, SHA-256 `4f6d3ecc905d91008bc2f5cb52c1fab18af75c8e6c14b2a33e1129a06ae0299b`.
  - Windows x64 ID `16471459685`, 88,251,406 bytes, SHA-256 `11c0f489e2bc719b1eb21974faed5a2d11b5960a47cf33f61c0b531a73802102`.
  - Todos não expirados na consulta; validade até 11/03/2027 UTC.
- 14C.1 foi portado de forma aditiva; os serviços 14.3A–D e os layouts foram preservados. O provider de teste é fixture e não autentica fornecedor real. Não alegar sincronismo acústico real; score permanece 92/100.
- Próximo sublote proposto no escopo aprovado de confiança de evidência: 14C.2 — implementar verificador criptográfico ECDSA para atestações de evidência acústica (KeyId, assinatura, issued/expires, payload canônico), com trust anchors explícitos, revogação e fail-closed. As chaves usadas nos testes serão efêmeras de fixture; nenhuma chave de teste será aceita em produção. O host continua bloqueado até trust anchor legítimo provisionado.
- Arquivos planejados 14C.2: ambos os serviços `VocalToInstrumentalAnchorMapper.cs` (adicionar campos assinados ao contrato), novo `SignedAcousticAnchorPairEvidenceTrustProvider.cs`, projeto de testes correspondente (OfflineTests Principal e PlaybackReferenceMapper.Tests Equipe), e os dois registros de continuidade em ambas as branches. Não alterar engine ativa, player, scheduler, timeline/cues, XAML/layout, projeção/Holyrics, sync manual/fallback, Android/APK/DeX ou main.
- Antes do código: pré-registrar esta etapa em ambas as branches; testar assinatura válida, assinatura adulterada, chave desconhecida/revogada, validade futura/expirada, payload/hash adulterado, sessão cruzada e preservação dos testes atuais. Provider permanece desconectado da composição de produção até existir chave pública legítima.


### Detalhamento técnico pré-código — 14C.2

- Estender `AcousticAnchorPairEvidence` com campos opcionais e retrocompatíveis: `SchemaVersion=1`, `KeyId`, `IssuedAtUtc`, `ExpiresAtUtc` e `SignatureBase64`. Os sete campos atuais de identidade/sessão/hash permanecem na mesma ordem.
- Criar `SignedAcousticAnchorPairEvidenceTrustProvider` (ECDSA P-256, chave pública SubjectPublicKeyInfo em Base64, SHA-256), com allowlist explícita de KeyId, lista de revogação, janela de validade UTC e descarte seguro das instâncias ECDsa.
- A assinatura cobre payload JSON canônico versionado, com ordem fixa de campos e hashes normalizados em lowercase; exclui apenas SignatureBase64. O payload inclui session, producer/version/method, hashes vocal/playback/evento, KeyId e issued/expires.
- Rejeitar schema desconhecido, campos obrigatórios vazios, hash inválido, chave ausente/revogada/desconhecida, assinatura Base64 inválida, assinatura adulterada, issued no futuro, expiry vencida ou intervalo de validade invertido. Exceções do provider mantêm o mapper fail-closed.
- Testes usarão uma chave ECDSA P-256 gerada em memória, descartada ao fim do teste. Cobrir assinatura válida, integração do mapper com todos os anchors assinados, payload adulterado, assinatura malformada, chave desconhecida, chave revogada, evidência futura e expirada. Nenhuma chave fixture será incluída no repositório nem no runtime do produto.
- O provider criptográfico será uma implementação disponível, mas não será instalado/composto como confiança de produção sem chave pública legítima do fornecedor, provisionada fora dos testes e validada pelo processo 14A.


## 10/12/2026 — 14C.2 ECDSA validado na Equipe

- Commit `a8ac6ab40e609126e3206e183de9ee8df631cc90` portou o verificador ECDSA e regressões para a suíte isolada `PlaybackReferenceMapper.Tests`.
- CI #3578 / run 48684717785: SUCCESS em todos os seis jobs (cloud-worker-tests, Sync engine Windows/Ubuntu, Playwright, build Windows e FlaUI Equipe).
- Artefatos Equipe SHA `a8ac6ab`: Windows x64 ID `16472564068`, 88,255,351 bytes, SHA-256 `b8517a03eb925d72f60c31ac87473c0f6b569dfafdf342daeb2b1ad34aaaff77`; portable ID `16473113557`, 88,252,017 bytes, SHA-256 `7f0a6b566216d7f88f66d8ff808feb1c35a574777a9e629c03ed66c223f6260b`; installer ID `16474660475`, 62,716,763 bytes, SHA-256 `7652b35051b26f5f59e7ffe9ed826408427fb9dfdce2bdd1ed362b8e3308d909`. Todos não expirados; validade até 11/03/2027 UTC.
- A Equipe preserva `PlaybackReferenceMapper`, `PlaybackReferenceAlignmentService`, `ChromaSubsequenceAligner` e os testes 14.3A–D; o provider ECDSA foi adicionado à suíte sem alterar layout.
- Limite: provider ECDSA validado com chave fixture P-256, mas nenhum trust anchor de fornecedor está provisionado/composed em produção. 14C continua PARTIAL/BLOCKED para produção; score 92/100.
- Próximo trabalho: auditar os serviços de hardware/benchmark existentes antes de implementar 14D.1, evitando duplicar capacidades já presentes.


## 10/12/2026 — pré-registro 14D.1: harness de medição física

- Auditoria concluída: `HardwareCapabilityService` já captura OS/arquitetura, `PROCESSOR_IDENTIFIER`, logical processors, AVX/SSE/FMA/F16C, orçamento GC, RAM física quando suportada e armazenamento; `LyricSyncBenchmarkService` já calcula mediana/P95/máximo de latência, WER/CER, precisão/cobertura e drift com duas anotações independentes + adjudicação; `BenchmarkCorpusManifestValidator` valida exatamente três gravações PT-BR com hashes de áudio/letra, consentimento/direitos e caminhos seguros.
- Lacuna confirmada: ainda não há snapshot unificado por execução que associe hardware, CPU time do processo, working set/peak, real-time factor, cold/warm, engine/version, worker version, SHA do modelo e SHA do áudio, nem export JSON/CSV dessa medição.
- Implementar `src/Lyravoxen.Desktop/Services/HardwareBenchmarkExecutionService.cs`: wrapper async de uma execução real com Stopwatch, Process.TotalProcessorTime, working set, memória gerenciada, HardwareCapabilityService e cálculo de real-time factor. Incluir validação de identificadores/hashes/duração e reportar perfil de hardware sem inferir compatibilidade não medida.
- O mesmo serviço exportará JSON e CSV com timestamp UTC, runId, cold/warm, engine/version, workerVersion, audio/model SHA-256, duração, elapsed, CPU time, CPU média normalizada pelos logical processors, working set atual/pico, memória gerenciada e HardwareCapabilityProfile.
- Testes cross-platform usarão operação controlada de curta duração e diretório temporário; validarão métricas finitas, RTF, campos obrigatórios, export JSON/CSV e rejeição de hash/duração inválidos. Esses testes validam o harness, não o desempenho de i5/Xeon.
- Integrar o serviço aos projetos de teste existentes sem substituir `LyricSyncBenchmarkService`, `HardwareCapabilityService` ou `BenchmarkCorpusManifestValidator`. Não inventar métricas de GPU/VRAM quando a plataforma não fornece API confiável.
- Arquivos planejados: novo `HardwareBenchmarkExecutionService.cs`; `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` e `Program.cs` (Principal); `tests/PlaybackReferenceMapper.Tests/PlaybackReferenceMapper.Tests.csproj` e `Program.cs` (Equipe); atualizar `docs/14D_PHYSICAL_HARDWARE_MATRIX.md` na Equipe se ausente e os dois registros de continuidade em ambas as branches.
- Limites de aceite: nenhum número de i5/Xeon será publicado sem execução nos dispositivos físicos. CI hospedada prova somente build/testes do harness. Medições reais exigem Intel i5 de referência e Xeon da igreja, três repetições por condição e separação cold/warm conforme matriz 14D.
- Proteções: não tocar main, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics ou sync manual/fallback.


## 10/12/2026 — 14D.1 harness: falhas de integração corrigidas, CI seguinte pendente

- 14D.1 foi adicionado nas duas branches: novo `HardwareBenchmarkExecutionService.cs`, snapshot com perfil de hardware + CPU time + working set/pico + memória gerenciada + RTF, cold/warm, engine/worker version e hashes de áudio/modelo, export JSON/CSV. Testes usam operação curta controlada; não representam medição física i5/Xeon.
- CI inicial Principal #3579 / SHA `3faaa76`: cloud-worker-tests falhou por escape CSV com literal C# inválido; sync tests Windows/Ubuntu e Playwright passaram; build/UI foram skipped.
- CI inicial Equipe #3580 / SHA `722e97f`: sync tests Windows/Ubuntu falharam pelo mesmo erro de sintaxe CSV; cloud e Playwright passaram; build/UI foram skipped.
- Correção #3581 Principal / SHA `16b14e9` e #3582 Equipe / SHA `5db8e92`: escape CSV agora dobra aspas corretamente e o teste usa campo com vírgula para validar quoting. Sync tests Windows/Ubuntu e cloud passaram nas duas variantes. #3582 build falhou por falta de `using System.IO` no serviço compilado pelo projeto desktop (ImplicitUsings desativado); FlaUI foi skipped. #3581 ainda estava com build em andamento na última consulta.
- Correção adicional #3583 Principal / SHA `932d9bf` e #3584 Equipe / SHA `22c7bd2`: adiciona import explícito `System.IO` no serviço de benchmark. CI #3583 estava pending e #3584 in_progress na última consulta. Não declarar 14D.1 validado até ambos passarem build e FlaUI.
- Nenhuma falha foi ocultada: o harness permanece experimental e sem integração ao motor de sincronismo ativo. Não usar resultados de CI como medição física. A medição i5/Xeon exige executar o harness nos dispositivos reais, com três repetições cold/warm e corpus autorizado.

 
## 11/12/2026 — pré-registro 14E.0 Equipe: validação de enum do corpus

- Pedido do usuário: continuar avançando os lotes com o assistente e agentes disponíveis, preservando a continuidade.
- Base: branch `feature/ai-sync-equipe-right`, HEAD `02f8f5e9a58e26606679292d81f37e1ee6d4d03f`.
- Baseline observado: `BenchmarkCorpusManifestValidator` já valida exatamente três gravações PT-BR, hashes separados de áudio/letra, consentimento/direitos, caminhos contidos e symlink/reparse points. `VocalStemManifestValidator` valida proveniência e stems. Ainda não existe `AuthorizedSingingCorpusManifestValidator` nesta branch.
- Escopo deste micro-lote: criar contrato isolado de corpus autorizado com splits Train/Calibration/Holdout, identidade de música/arranjo, pares vocal/instrumental/letra, hashes, direitos/consentimento e duas anotações independentes + uma adjudicação; validar enum de split por allow-list explícita e fail-closed. Testar com fixtures locais sintéticas somente para contrato/estrutura.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/AuthorizedSingingCorpusManifestValidator.cs`; incluir o arquivo no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`; adicionar teste isolado ao `tests/Lyravoxen.OfflineTests/Program.cs`; atualizar este checkpoint e `MEMORIA_CONTINUA.md`.
- Fora do escopo: não criar nem alegar corpus real; não autorizar promoção; não alterar engines, adapters, thresholds, UI, layouts/XAML, player, scheduler, cues, timeline, projeção, sync manual/fallback, Android/APK/DeX; não alterar `main`.
- Aceite: testes de contrato locais + CI terminal no SHA exato. Isso valida apenas o validador e fixtures; 14E continua bloqueado para aceite acústico até haver gravações PT-BR autorizadas, anotações reais e adjudicação.
- Agentes: tarefas Railway recentes estão concluídas ou falharam por limite 402; não há agente ativo disponível neste instante. Não tentar repetidamente o mesmo endpoint enquanto a quota estiver bloqueada.
- Próxima ação: implementar o menor diff isolado, executar os testes, ler logs e registrar resultado. Não portar para Principal até a validação da variante Equipe.

 
## 11/12/2026 — resultado parcial do 14E.0 Equipe / CI #3590

- Commit de implementação: `de906178c918b272f564c3f6242958a758178333`; run `48802333507`.
- `Sync engine tests (ubuntu-24.04)` passou. `cloud-worker-tests` falhou ao compilar `tests/Lyravoxen.OfflineTests/Program.cs`, linha 580, por escape incorreto de aspas na string JSON do fixture de anotação. Causa identificada exatamente; não é falha do validador.
- Correção planejada: ajustar somente a string do fixture para JSON válido; manter contrato, validador e demais testes inalterados. Aguardar CI completa e registrar os demais gates.
- A execução ainda estava ativa para Playwright e Sync Windows na última consulta; não declarar CI terminal.

 
## 11/12/2026 — pré-registro 14E.1 Equipe: ampliar testes negativos do corpus

- Baseline: commit `de906178` introduziu validador e testes; CI correspondente falhou apenas por sintaxe de aspas no fixture. Commit `ea1c069f` corrigiu a string JSON; CI #3651 está validando essa correção.
- Próximo micro-lote aditivo, sem alterar produção: adicionar testes negativos específicos para identidade de anotador duplicada, múltiplos adjudicadores, reutilização de caminho de ativo, letra vazia e ausência de referência de direitos/consentimento.
- Arquivo planejado: somente `tests/Lyravoxen.OfflineTests/Program.cs`; nenhuma alteração de runtime, contrato, engine, layout ou fluxo.
- Aceite: os casos devem verificar códigos estáveis já emitidos pelo validador; CI terminal no SHA exato. Fixtures permanecem sintéticas e não são corpus autorizado real.

 
## 11/12/2026 — pré-registro 14E.2 Equipe: integridade dos fixtures WAV

- CI #3651 validou 11 testes 14E no cloud worker; CI #3652 está verificando os testes negativos adicionais.
- Auditoria do fixture detectou que os WAVs de teste recebiam um byte anexado depois do limite RIFF declarado. O validador de manifesto apenas calcula SHA e não decodifica áudio, então os testes passavam, mas o fixture não representava WAV fisicamente íntegro.
- Próximo lote test-only: gerar vocal/instrumental modificando bytes de amostra dentro do chunk `data` do WAV válido; verificar metadados físicos via `WaveAudioMetadataReader`. Nenhuma mudança no validador ou no runtime.
- Arquivo planejado: somente `tests/Lyravoxen.OfflineTests/Program.cs`. Aceite: fixtures WAV válidos e CI terminal; não equivale a corpus real autorizado nem teste de alinhamento.

 
## 11/12/2026 — pré-registro: tornar FlaUI resiliente a timeout UIA por janela

- Baseline: os testes funcionais e build das branches estão verdes, mas o FlaUI Principal (#3648) e Equipe (#3651) falharam com `TimeoutException: UIA Timeout` dentro de `automation.FromHandle(handle).AsWindow()` ao enumerar janela com título-alvo.
- Diagnóstico: o helper já captura `COMException`, mas FlaUI encapsula timeout em `TimeoutException`; essa exceção escapa do callback e encerra a inspeção inteira.
- Próximo lote test-harness-only: capturar `TimeoutException` junto com `COMException` no probe individual da janela, registrar como `queryError` e continuar enumeração/retry. Não alterar app, XAML, layout ou runtime.
- Arquivo planejado: `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`. Validar por CI FlaUI Equipe; após sucesso, portar seletivamente para Principal.

 
## 11/12/2026 — 14E.0/14E.1 Equipe validados em CI #3652

- SHA validado: `ef51e84969ad703902953054ae03523aeb8db5ff`; run `48802920838`; resultado **SUCCESS 6/6**: cloud-worker-tests, Sync Windows, Sync Ubuntu, Playwright, build Windows e FlaUI Equipe.
- Os logs do cloud worker confirmam 11 casos 14E aprovados: pares vocal/instrumental/letra, hashes, splits, enum inválido, vazamento de música entre partições, duas anotações independentes/uma adjudicação, anotador duplicado, adjudicação múltipla, caminho reutilizado, letra vazia e direitos/consentimento.
- Artefatos Equipe publicados e verificados:
  - Windows x64 ID `16532965711`, 88,267,028 bytes, SHA-256 `a2ceaeea0ac42fc69f13510bab233ff3175345b2ffdaf3c99853602c9a22afb5`.
  - Portable ID `16532241036`, 88,261,949 bytes, SHA-256 `f53e5342cc2562afd5db03cf58dd1cba059dc0d22a8b8aa9cf7f897cad663482`.
  - Installer ID `16531921512`, 62,726,787 bytes, SHA-256 `e032104849a6d55488862f4056569e134aa1a97851757e251d25b6ef83e562d2`.
  - Todos não expirados; validade até 11/03/2027 14:29:41 UTC.
- CI #3651 no SHA inicial `de906178` falhou em FlaUI com `TimeoutException: UIA Timeout`; o build e testes de código passaram. CI #3652 confirmou FlaUI Equipe SUCCESS sem alteração no produto.
- CI #3653 (fixtures WAV fisicamente válidos) está em andamento; cloud, Sync Windows/Ubuntu e Playwright já passaram, build pendente. CI #3654 (captura de TimeoutException no probe UIA por janela) foi enfileirada; objetivo é tornar o smoke test resiliente a timeout individual.
- O validador de corpus é infraestrutura de contrato; não verifica o conteúdo semântico interno das anotações nem executa alinhamento acústico. 14E segue **parcial/bloqueado para aceite real** até receber gravações PT-BR gospel autorizadas, anotação por duas pessoas e adjudicação.
- Próxima sequência: concluir #3653 e #3654; após validação Equipe, portar seletivamente os testes adicionais e a correção de FlaUI para Principal. Não misturar layouts nem alterar main/Android.

 
## 11/12/2026 — 14E.2 + FlaUI: CI #3653/#3654

- CI #3653 / run `48803725340`, SHA `8660fd7936302e29288398f89cab5841488c2d43`: cloud-worker, Sync Windows/Ubuntu, Playwright e build passaram; FlaUI Equipe falhou com o mesmo `TimeoutException: UIA Timeout` ao enumerar a janela. O lote test-only de fixtures WAV passou; os WAVs agora alteram amostras dentro do chunk `data` e são lidos por `WaveAudioMetadataReader`.
- CI #3654 / run `48803909171`, SHA `709ca7e02cace8a37892a9d03d81b18d30c6100b`: **SUCCESS 6/6**, incluindo FlaUI Equipe. Capturar `TimeoutException` junto de `COMException` no probe por janela permitiu retry e o smoke test passou.
- Artefatos #3654:
  - Windows x64 ID `16534665619`, 88,267,020 bytes, SHA-256 `07711042a776b904c751f77cee0497a644d74c655875d97940b78c5e430877d3`.
  - Portable ID `16533920859`, 88,261,978 bytes, SHA-256 `7f86f1faf653c69c67946115f094ab9fc767f9f652b1272e49a87ea22886b86b`.
  - Installer ID `16532916769`, 62,717,451 bytes, SHA-256 `2c2919f56515e9487d4e47c88acdd60ed2994e26aad9e9242564f43a310e0e30`.
  - Todos não expirados; validade padrão até 11/03/2027.
- Portagem seletiva para Principal registrada e commitada em `63aab5de`: os 14E testes expandidos/fixtures WAV válidos e a captura de timeout UIA foram copiados sem alterar XAML/layout. CI Principal #3655 / run `48805053794` está queued no momento do registro.
- 14E permanece parcial para aceite real: faltam gravações autorizadas, anotações reais e adjudicação. CI/fixtures não demonstram alinhamento acústico.

 
## 11/12/2026 — pré-registro 14E.3 Equipe: validar conteúdo das anotações

- Base: 14E validator passou em CI #3652 (11 casos); fixtures WAV válidos e FlaUI resiliente passaram em CI #3654 SUCCESS 6/6.
- Lacuna identificada: o manifesto verifica SHA-256, caminho e contagem de anotadores/adjudicador, mas não valida o conteúdo do arquivo de anotação. Os utilitários existentes `tools/whisperx-aligner/annotations_to_json.py` e `evaluate_alignment.py` definem o formato CSV aceito: colunas obrigatórias `word,start,end`; opcionais `score,section_id,occurrence_id,layer`; tempos finitos, start >= 0, end > start; score entre 0 e 1.
- Próximo micro-lote: adicionar validador CSV isolado, reutilizar exatamente esses campos/limites, ligar à validação de cada asset de anotação e converter fixtures para CSV válido. Acrescentar testes negativos para header ausente, intervalo inválido e score fora de faixa.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/SingingCorpusAnnotationCsvValidator.cs`; atualizar `AuthorizedSingingCorpusManifestValidator.cs`, `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` e `Program.cs`; atualizar checkpoint/memória.
- Fora do escopo: não inferir/validar conteúdo musical sem áudio autorizado; não alterar engine, alinhamento, limiares, runtime ou projeção. A validação CSV prova apenas estrutura temporal anotada, não correção da anotação.

 
## 11/12/2026 — CI #3656: 14E.3 annotation CSV validation needs correction

- Commit `1d50e789`, cloud-worker failed in the first positive assertion: a valid three-annotation manifest was rejected after CSV validation was added. Sync Windows/Ubuntu passed. Exact CSV validator error code is not yet visible because the assertion currently omits its error list.
- Next diagnostic: include `SingingCorpusAnnotationCsvValidator.Validate(...).Errors` in the positive assertion message, rerun, then fix only the parser/fixture mismatch. Do not relax required word/start/end, finite timing, end>start or score 0..1 rules.

 
## 11/12/2026 — diagnóstico 14E.3: hashes duplicados nos fixtures CSV

- CI #3658 revelou erro exato no teste positivo: `annotation_duplicate_content_hash`.
- Causa: os fixtures de anotações eram idênticos entre as três músicas sintéticas (mesma palavra, tempos e identidade de seção), apesar de serem arquivos distintos. O validador corretamente rejeita conteúdo duplicado globalmente para impedir reutilização inadvertida de uma anotação entre gravações.
- Correção mínima: incluir identidade de seção/ocorrência derivada do índice da música no conteúdo CSV sintético, preservando o mesmo formato e os limites de validação. Não enfraquecer a regra de hash.

 
## 11/12/2026 — 14E.3 annotation CSV: testes de conteúdo aprovados

- CI #3659 / SHA `ae448ce38a3c1d98a159506b54bcc3646d89d7e4`: cloud-worker SUCCESS; 15 verificações 14E passaram, incluindo CSV válido, header obrigatório, intervalos e score. Sync Windows, Sync Ubuntu e Playwright também SUCCESS. Build Windows ainda em execução.
- Erro anterior #3658 identificado: `annotation_duplicate_content_hash` devido aos fixtures de três músicas terem bytes CSV idênticos. Corrigido ao variar section_id/occurrence_id por música; regra de hash global foi mantida.
- Validador CSV agora usa o formato já consumido por `annotations_to_json.py`/`evaluate_alignment.py`: `word,start,end` obrigatórios; `score` opcional 0..1; identidades de seção/ocorrência/layer opcionais; tempos finitos, início não negativo e fim maior que início.
- Limite: a validação garante estrutura dos arquivos, não a qualidade acústica ou semântica das anotações.
- Após CI terminal, portar seletivamente para Principal: novo `SingingCorpusAnnotationCsvValidator.cs`, integração no validador do manifesto, inclusão no csproj de testes e casos negativos CSV. A correção FlaUI já está validada/portada.

 
## 11/12/2026 — 14E.3 build fix

- CI #3659: cloud-worker, Playwright, Sync Windows/Ubuntu e testes offline Windows passaram; o build final falhou somente porque `SingingCorpusAnnotationCsvValidator.cs` referenciava `IOException` sem `using System.IO;` explícito no projeto Desktop.
- Correção: adicionar `using System.IO;` explícito. Não alterar regras CSV, schema ou testes.
- Próxima execução deve validar o build completo e FlaUI; após sucesso, portar o validador CSV para Principal.


## 11/12/2026 — Retomada após CI #3660 / run 48807402606

### Última compilação confirmada
- Repositório: `jabesguitar/Lyravoxen`.
- Branch executada: `feature/ai-sync-equipe-right`.
- Commit/SHA: `484530d7929c5764562c93dbc00e2d345416858c` (`fix(sync): import IO namespace for annotation CSV validator`).
- Run: [Windows build #3660](https://github.com/jabesguitar/Lyravoxen/actions/runs/48807402606), ID `48807402606`, evento `push`, terminal `COMPLETED / SUCCESS`.
- Jobs confirmados no run: `Sync engine tests (windows-latest)`, `Sync engine tests (ubuntu-24.04)`, `Remote Control and public form (Playwright)`, `cloud-worker-tests`, `build` e `Desktop UI smoke test (Equipe / FlaUI)`: todos `SUCCESS`.
- O build verificou restore, testes offline Windows, inferência Qwen3 chat local, engine nativa de adblock, build Windows, assets/payload, cue timeline, ZIP portable, installer e verificação dos três artefatos. O run também não substitui ensaio acústico real.

### Contexto técnico preservado
- Esta continuação é exclusivamente a linha de sincronismo acústico IA da variante Equipe/direita. Não reiniciar lotes validados, não reescrever serviços existentes sem evidência.
- 14E.0/14E.1 e 14E.2 têm cobertura de contrato/fixtures; 14E.3 tem validador de CSV e teste estrutural do formato `word,start,end`, `score` opcional 0..1, identidades opcionais e intervalos finitos. O import `System.IO` resolveu a falha de compilação do #3659.
- O validador CSV e o manifesto atestam formato, caminhos, hashes, identidade/splits e estrutura das anotações; não atestam verdade semântica ou precisão musical das anotações.
- O mapeamento vocal→instrumental/PlaybackReferenceMapper e ChromaSubsequenceAligner permanece diagnóstico/NeedsReview/shadow-only; não criar WordCue ativo nem liberar scheduler/projeção com evidência sintética.
- Bloqueio de aceitação acústica: requer gravações PT-BR cantadas autorizadas, pares vocal/instrumental/letra do mesmo arranjo, anotações independentes e adjudicação, holdout separado por música, avaliação reproduzível e métricas mediana/P95/máximo/drift/confiança. Sem corpus real não elevar score acústico oficial (mantê-lo em 92/100).

### Agentes e ferramentas — inventário honesto
- GitHub App Codex Connector: instalado no usuário `jabesguitar`, instalação `181796036`; acesso ao repo verificado, permissão de push declarada pelo GitHub connector. Pode ler/escrever arquivos e consultar Actions pelo conector.
- Railway: projeto `Lyravoxen Night Engineering` (`3f3ef7bd-5aea-40c8-a756-bee72d36752e`), environment `production` (`b6602158-9cf2-4e05-854e-59ecda86bbb7`), serviço `OpenHands` implantado (`SUCCESS`) com volume persistente de 500 MB. O serviço está baseado em `dektionstudio/railway-template-images` / `main`, não no repo Lyravoxen. Tentativa de criar automação de auditoria foi recusada: `jabesguitar/Lyravoxen is not connected to a service in this environment`. Nenhuma automação de PR ou cron foi criada.
- Histórico Railway de agentes: auditorias read-only concluídas; houve entregas locais não publicadas (14D, validações 14E e 14F/preview), algumas sem patch anexável; houve falhas `402 Payment Required: Agent usage limit reached`; tentativas anteriores de push de alguns agentes foram negadas por credencial do Railway. Workspaces locais não são commits do GitHub. Reaproveitar apenas após recuperar patch e confirmar diff/base/testes.
- Agentes externos citados pelo usuário para cadastro/distribuição: GitHub Copilot Free, Gemini CLI, Aider, Cline, Roo Code, CodeRabbit, Qodo, Jules, GitHub Copilot CLI e Kilo Code. Não há credenciais/sessões conectadas verificáveis dessas ferramentas nesta execução; não afirmar que foram invocadas. Distribuir tarefas via prompts do próximo bloco e receber PR/patch para revisão.

### Próximas tarefas pequenas e paralelizáveis — pré-planejamento
1. [PARALELO / read-only] **14F-A — auditoria da integração shadow/preview**. Arquivos: procurar `VocalPlaybackShadowPreviewService`, `VocalReferenceSegmentBuilder`, chamadas em `MainWindow.AiStudioWorkspace.cs` e testes dedicados. Critério: mapear caminho efetivamente ligado, gates de NeedsReview/ShadowOnly, identidade de sessão, cancelamento e ausência de mutação de cues.
2. [PARALELO / read-only] **14.3D-A — alinhamento por segmentos**. Arquivos: `PlaybackReferenceAlignmentService`, `PlaybackReferenceMapper`, `ChromaSubsequenceAligner` e projetos de teste correspondentes. Critério: listar algoritmos, métricas, cenários negativos e comandos de teste que realmente executam.
3. [PARALELO / read-only] **14E-A — integridade do corpus**. Arquivos: `AuthorizedSingingCorpusManifestValidator.cs`, `SingingCorpusAnnotationCsvValidator.cs`, utilitários WhisperX/evaluator e workflow. Critério: separar cada gate de estrutura/formato da evidência acústica; identificar se os assets autorizados reais existem sem copiar conteúdo protegido.
4. [PARALELO / read-only] **14D-A — benchmark em hardware**. Arquivos: `run_validation_batch.py`, testes benchmark e workflow. Critério: definir comandos reproduzíveis em Intel i5 e Xeon, três repetições cold/warm e limites de comparação; não fabricar medições locais.
5. [SEQUENCIAL / após auditorias] **14F-B — correções funcionais pequenas**. Implementar apenas lacunas reproduzíveis confirmadas nas tarefas 1–4, em um commit consolidado, sem interface/layout/player/projeção.
6. [SEQUENCIAL / após CI verde Equipe] **Portagem seletiva Original Left**. Comparar antes os HEADs reais de `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`; aplicar apenas mudanças compatíveis, preservando layout Principal/esquerda. Não fazer merge.

### Comandos de validação direcionada
- Sync tests: `dotnet run --project tests/Lyravoxen.SyncEngine.Tests/Lyravoxen.SyncEngine.Tests.csproj` (executar apenas se esse caminho existir no checkout; confirmar workflow se o nome do projeto diferir).
- Offline tests: `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`.
- Testes mapper/segmentos: localizar o `.csproj` dedicado real e executar `dotnet test <caminho-confirmado>.csproj`.
- Avaliador WhisperX: `python -m unittest tests.whisperx_evaluator_tests` (confirmar módulo no checkout; não usar como medida acústica real).
- Playwright remoto: executar o comando de teste já declarado no workflow; instalar Chromium sem `--with-deps`/apt externo, conforme correção prévia do 403.
- CI completa somente após o lote documental/pré-registro e um lote de código consolidado; não disparar pushes concorrentes com `cancel-in-progress`.
- Para confirmar resultado do workflow: `gh run view 48807402606 --repo jabesguitar/Lyravoxen`; para job logs: `gh run view <RUN_ID> --repo jabesguitar/Lyravoxen --log`.

### Restrições permanentes
- Não alterar `main`, não mesclar, não misturar projetos, não alterar Android/APK/DeX.
- Trabalhar primeiro em `feature/ai-sync-equipe-right`; depois portar seletivamente para `feature/ai-sync-original-left`.
- Preservar as duas interfaces Principal/esquerda e Equipe/direita.
- Sem alterar layout/XAML, player, cues/timeline ativos, sync manual/fallback ou projeção nesta linha, salvo autorização específica.
- Fixtures sintéticas, testes de contratos, static checks e CI verde não são prova de sincronismo musical real.

### Estado exato ao fechar este registro
- Último commit de código validado: `484530d7929c5764562c93dbc00e2d345416858c`.
- Último CI: #3660 / run `48807402606` / `SUCCESS 6/6`.
- Branch atual de trabalho: `feature/ai-sync-equipe-right`.
- Nenhuma mudança de código adicional realizada após o commit validado.
- Próxima ação: concluir pré-registro na documentação das duas branches; depois executar as quatro auditorias paralelas, escolher o maior lote de correções independentes que os achados sustentem, rodar os testes direcionados e uma CI terminal por branch.



## 11/12/2026 — registro complementar de distribuição paralela
- Documento criado: `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICES.md` (commit `67d5fb2df029b7aef7101d0f9e32eb617b585cc9`). Contém matriz de agentes, atribuições read-only paralelizáveis, prompts, bloqueios verificados e comandos de validação.
- Nenhum agente externo listado (Copilot, Gemini CLI, Aider, Cline, Roo, CodeRabbit, Qodo, Jules, Copilot CLI, Kilo) foi alegado como executado sem sessão/retorno verificável. Railway OpenHands: serviço vivo, mas repositório não conectado para automação; não houve tarefa criada nesta etapa.
- Esta atualização não muda código funcional. Próximo: usar o documento como fila de auditorias antes do lote de implementação; só editar após achados concretos e pré-registro.


## 11/12/2026 — auditoria de divergência entre variantes após #3660
- HEAD observado de Equipe/direita no momento da comparação: `96373ad3f6759626fb467afacd53896b04c2e1b1` (inclui atualizações documentais pós-CI). HEAD de Principal/esquerda: `a6aeea007bd4d62ba464dc0a9e177310516cbd3f`.
- GitHub compare `feature/ai-sync-original-left...feature/ai-sync-equipe-right`: `status=diverged`, `ahead_by=1535`, `behind_by=1488`, merge-base `736c61d43a80a3a46dd0ff221cb9b020b45b7b26`. Há diferenças em numerosos arquivos de UI, serviços, workflow e testes.
- Decisão operacional: NÃO fazer merge, rebase, sincronização em massa nem portagem automática. Portagem só por arquivo/API equivalente depois de revisar a diff e os testes específicos; preservar layout Principal/esquerda e Equipe/direita. Essa divergência é razão técnica para não copiar arquivos completos entre branches.
- Próxima tarefa para agentes: auditar compatibilidade seletiva do validador CSV (e demais serviços comuns) em Principal; confirmar existência de arquivos/tests e adaptar somente diferenças mínimas. Sem push até análise do diff.


## 11/12/2026 — automações Railway alinhadas ao estado de continuidade
- Automação `2710fabe-30f1-49b8-a8b6-d6232a80b235` atualizada para `Lyravoxen — auditoria de sincronismo (Equipe)`, enabled=true, acesso FULL, somente leitura, branch exclusiva Equipe/direita. Trigger `d316c725-101c-4f8a-8f94-25e3ef4bd9cf` alterado para `0 7-16 * * 1-5` UTC (04:00–13:00 BRT, dias úteis). Cada execução é independente; não é trabalho contínuo entre execuções.
- Automação antiga Principal-first `e437ecff-609c-4655-b44d-58089fff738b` mantida desabilitada; não reativar enquanto instruções/checkpoint não forem atualizados e o acesso Railway de escrita não for comprovado.
- Serviço OpenHands continua implantado, mas não está conectado como source do repo Lyravoxen; por isso não pode presumir acesso/push. A automação ativa serve para auditoria read-only com acesso Railway FULL, porém não promete alterações nem commits.
- Nenhuma mudança foi feita no código funcional; o commit #3660 segue último código validado. Próxima execução programada é auditoria, não compilação nem patch automático.


## 11/12/2026 — pré-registro lote 14F-B1: orçamento global durante backoff shadow
- Pedido: avançar em paralelo com agentes e execução direta, priorizando sincronismo IA, sem regressões.
- Base: HEAD documental Equipe `a4a37dd10d63c16809d6d1e3ade2e2229f762916`; último código com CI verde #3660 permanece `484530d7929c5764562c93dbc00e2d345416858c`.
- Auditoria própria identificou lacuna em `src/Lyravoxen.Desktop/Services/ShadowAlignmentRetryCoordinator.cs`: o cancelamento por orçamento global é tratado quando ocorre dentro de `executeAttempt`, mas o `Task.Delay(..., budget.Token)` do backoff fica fora do tratamento; se o budget expirar durante a espera, a OCE escapa em vez de retornar diagnóstico `retry_global_budget_exhausted`. Cancelamento externo do usuário deve continuar sendo propagado.
- Arquivos planejados para lote único: `ShadowAlignmentRetryCoordinator.cs` e `tests/Lyravoxen.OfflineTests/Program.cs` (teste direcionado se houver forma determinística sem temporização frágil). Nenhum outro serviço, UI, layout, player, cue, projeção ou fallback será tocado.
- Critério de pronto: budget cancelado durante backoff retorna relatório TimedOut com razão global; cancelamento externo continua propagando; tentativa não excede budget; testes offline direcionados passam; CI terminal da branch.
- Execução Railway tentada via automação `2710fabe-30f1-49b8-a8b6-d6232a80b235`; run `7cffc87d-71c8-40c3-b92f-f292d26d4091` falhou antes de iniciar agente com `Agent usage limit reached`. Não há subagente externo em execução nesta etapa. Auditoria técnica feita diretamente nesta sessão.


## 11/12/2026 — decisão do usuário: retirar Railway e manter os demais agentes
- Pedido explícito: remover Railway da aceleração, manter as demais ferramentas e avançar com o maior número viável de lotes.
- A automação Railway Equipe `2710fabe-30f1-49b8-a8b6-d6232a80b235` foi desativada com sucesso (enabled=false). O histórico foi preservado; a automação não foi excluída. O serviço Railway/OpenHands não foi apagado nem alterado, pois isso exigiria uma ação destrutiva separada. Não iniciar novas execuções pagas do Railway.
- Ferramentas mantidas na fila: GitHub Copilot Free, GitHub Copilot CLI, Gemini CLI, Aider, Cline, Roo Code, CodeRabbit, Qodo, Jules e Kilo Code. Nesta sessão nenhuma delas tem sessão/credencial externa verificável; permanecem candidatas/prompts, não agentes ativos. Só marcar como executadas após tarefa enviada e retorno/PR verificável.
- Matriz e plano atualizados em `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICES.md`, commit `41c3bf0177e0caf886d8e897f99e723f174c41fa`.
- Plano máximo pré-registrado: 12 lotes sequenciais, IDs 14F-C1, 14F-C2, 14F-C3, 14.3D-B1, 14.3D-B2, 14E-B1, 14E-B2, 14D-B1, 14D-B2, 14P-A1, 14P-A2 e 14Z-FINAL. Não significa que os 12 já foram executados nem que continuarão após o encerramento da sessão; cada um depende de evidência, testes e CI terminal.
- Último HEAD de código observado antes do registro: `4b8ee740569d6297278476163cdc361eeb604793`. Run #3664 / `48811608458`: cloud-worker, Sync Windows, Sync Ubuntu e Playwright SUCCESS; build ainda IN_PROGRESS na última consulta. Não declarar CI completa até estado terminal.
- Próxima ação: aguardar/consultar run #3664; depois iniciar 14F-C1 com pré-registro e auditoria real do call graph antes de editar código. Um commit consolidado por lote; sem push concorrente.


## 11/12/2026 — pré-registro e implementação do lote 14F-C2
- Base: branch `feature/ai-sync-equipe-right`, commit validado #3683 `68325e4ed12ec0a48f2ee71119b56db5a9d75c4e`.
- Escopo: transferir intervalos individuais de palavras CTC do vocal para o playback instrumental usando somente `PlaybackReferenceMapper.TryMapPlaybackSeconds` e âncoras já produzidas pelo alinhamento segmentado.
- Arquivos de código: `VocalPlaybackShadowPreviewService.cs`, `MainWindow.AiStudioWorkspace.cs`, `tests/PlaybackReferenceMapper.Tests/Program.cs`.
- Regras de segurança: proibir extrapolação; exigir mapa comparável e NeedsReview; rejeitar tempos inválidos, índices fora de ordem, sobreposição vocal, intervalos instrumentais degenerados ou não monotônicos; manter saída diagnóstica, sem criar/aplicar WordCue, sem alterar timeline, player ou projeção.
- Critério de aceite: testes de interpolação, fora das âncoras, sobreposição, ordem e mapa inválido; CI terminal Windows/Ubuntu e teste visual; nenhuma alegação de precisão acústica real baseada em fixtures.
- Estado: implementação enviada neste commit consolidado; aguardando CI. Próxima etapa planejada: 14F-C3, proteção de sessão obsoleta/cancelamento/concorrência.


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


## 11/12/2026 — retomada após Windows build #3687

- Última CI informada e verificada nesta sessão: Windows build #3687, run `48822149772`, commit `693f60ab82f1b671181f5bde8ea911cb673832cd`, evento `push`, `COMPLETED / SUCCESS`.
- A correção `fix(sync): merge drift checks into existing mapper tests` moveu os casos de offset estável, drift linear, gap excessivo e resíduos para a classe de teste já existente, removendo a definição duplicada que causou CS0101/CS0111 na execução #3686.
- Regras lidas nesta retomada: `AGENTS.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`, `docs/ACCELERACAO_PARALELA_AGENTES_E_DEVICES.md`, roteiro de sincronismo e checkpoint. Branches oficiais confirmadas existentes: `feature/ai-sync-equipe-right` e `feature/ai-sync-original-left`.
- Não há agente externo comprovadamente em execução; Copilot, Gemini CLI, Aider, Cline/Roo, CodeRabbit, Qodo, Jules e Kilo permanecem ferramentas candidatas sem sessão/retorno autenticado verificável. Railway continua fora da fila por limite de uso, sem novas execuções pagas.
- Auditoria do código confirmou `PlaybackReferenceAlignmentService` e `PlaybackReferenceMapper` já implementados. O alinhador cromático atual documenta correspondência de quadro fixo; DTW/andamento variável permanece extensão futura. Não alterar isso sem lote específico e benchmark.
- Próximo lote técnico: 14.3D-B2, revisar negativos difíceis de repetição/transposição/andamento e limites de confiança/abstenção, sem alterar player, WordCue, timeline ativa, projeção, sync manual/fallback ou layouts. Primeiro obter CI terminal mais ampla no SHA atual; a #3687 foi apenas Windows build e não é gate completo de ambas as variantes.
- Depois: 14E-B1/B2, auditoria do manifesto/corpus autorizado, anotação independente e holdout. Se não houver gravações PT-BR autorizadas e adjudicação disponíveis, registrar bloqueio, sem inventar medições.
- Somente após Equipe validada, planejar portagem seletiva e revisão de diff em `feature/ai-sync-original-left`; branches são divergentes, portanto proibidos merge/rebase/cópia em massa. `main`, Android/APK/DeX e layouts permanecem protegidos.
- Nenhum percentual de progresso foi recalculado; CI verde de compilação não é evidência de sincronismo acústico real. Score oficial continua inalterado até validação real.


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


## Retomada e execução dos lotes — 11/12/2026 (após Windows build #3699)

### Ponto de partida verificado no GitHub
- Branch ativa: `feature/ai-sync-equipe-right`; último commit confirmado: `2ce0ad259f1d69b92f44f2c4af3a265566c79c3a` (`test(corpus): allow shared lyric text across recordings`).
- GitHub Actions run #3699 / ID `48836292511`: COMPLETED / SUCCESS. Jobs verdes: `cloud-worker-tests`, sync engine tests em Windows e Ubuntu, Playwright Controle Remoto/formulário, build Windows e FlaUI Equipe.
- Artefatos não expirados: installer Equipe ID `16551447810` (SHA-256 `f07177cacbd28bad3d43756e901cebba0d2b990d6f7c4c8d435f5cf75402ab7c`); Windows x64 ID `16550623665` (SHA-256 `1d747f07b09e2bd8ab4b1c6fa809e88a0776a7ff8495ba4e7cf4265ecce5fc9f`); portable ID `16550568840` (SHA-256 `e4db6b5d589f91d7ae0d130410ed385edf6fa8b374dd8e0a29d0f376e890c111`).
- O teste adicionado em #3699 comprova apenas aceitação de arquivos de letra distintos com conteúdo textual compartilhado, preservando unicidade de hashes de áudio. Não comprova transcrição/alinhamento cantado ou transferência acústica real.

### Protocolo obrigatório mantido
- Principal/Equipe continuam em branches separadas; não tocar `main`, não fazer merge, não alterar Android/APK/DeX.
- Equipe primeiro; após revisão e CI terminal, portar seletivamente para `feature/ai-sync-original-left`. Não copiar XAML/layout nem alterar UI/player/projeção/cues ativos/sync manual/fallback sem lote específico e autorização registrada.
- Não enviar commits enquanto uma Actions estiver ativa na mesma branch (`cancel-in-progress: true`). Consolidar cada lote em um único commit e só continuar após CI terminal.
- Não creditar percentual funcional ou score acústico por compilação/fixtures. Último score formal herdado: 92/100; permanece 92/100.

### Próxima sequência técnica recuperada (não reiniciar etapas concluídas)
- O registro de 09/12 mandava executar 04.1b e 04.2; o checkpoint posterior detalha 14.3A–14.3D e deixa 14.3E (corpus autorizado) pendente. A infraestrutura de mapper recebe âncoras prévias e NÃO as extrai do áudio.
- Código atual já contém `ChromaSubsequenceAligner`, `PlaybackReferenceAlignmentService`, `VocalToInstrumentalAnchorMapper`, `VocalPlaybackShadowPreviewService`, `VocalAlignmentComparisonService`, `AutonomousAlignmentOrchestrator`, validador de corpus e diagnóstico PCM. Não reconstruir estes componentes.
- #3699 passou `Test chroma alignment, reference mapping and WAV extraction` em Windows e Ubuntu. Isso confirma os testes automatizados presentes, não a extração de âncoras em canto PT-BR real.

### Pré-registro desta rodada: 14.3E-0 / auditoria de prontidão acústica
- Intenção: auditar ligação de ponta a ponta entre WAV vocal/instrumental autorizados, extração de chroma por janela, descoberta de subsequência, criação de âncoras, mapper e métricas median/P95/max/drift. Identificar exatamente o primeiro elo ainda não implementado ou não conectado.
- Área potencial: serviços de diagnóstico/shadow e testes dedicados; arquivos efetivos só serão definidos após auditoria do diff e do código da branch.
- Comportamento preservado: engine ativa, perfil validado, cue timeline, playback, scheduler, projeção, sincronismo manual/fallback, cache, histórico, layouts Principal/Equipe.
- Fora do escopo: alterar seleção/prioridade de engines, promover WordCue, ativar projeção, exigir GPU, instalar pesos sem licença, commitar áudios/letras autorizadas, modificar XAML/Windows UI geral, main ou Android.
- Testes de regressão: identidade e hashes de entrada, PCM inválido/curto/silêncio, gravação/arranjo diferente, repetição de refrão, transposição, variação de tempo/intro, top-1/top-2 e margem, monotonicidade, offset/P95/max/drift, abstenção; preservar 14.3A-D e todos os testes existentes.
- Só depois desta auditoria poderá ser pré-registrado lote de produção estreito. Sem corpus real autorizado disponível no repositório (não armazenar mídia protegida), 14.3E permanece pendente; preparar runbook para o proprietário fornecer corpus local e anotações.

### Estado operacional dos agentes
- GitHub Actions é o agente de validação automatizada e está confirmado no run #3699.
- O projeto Railway `Lyravoxen Night Engineering` possui serviço OpenHands ativo, mas as ferramentas disponíveis nesta sessão não expõem uma ação que inicie tarefa de coding agent nesse serviço; não afirmar execução paralela. Não alterar/deployar o serviço.
- O agente principal desta sessão executou leitura do repositório, inspeção de código, jobs, artifacts e registros. Não houve ainda commit de código nesta retomada.

 
## Pré-registro do próximo incremento — 14.3E-0 / fechamento do caminho acústico (11/12/2026)

- Base de código: Equipe após o checkpoint #3699; nenhuma alteração de produção feita nesta etapa.
- Lacuna constatada: PlaybackReferenceAlignmentService.AlignSegments consome TemporalChromaFrame pré-extraídos e segmentos temporais fornecidos. ChromaSubsequenceAligner faz busca de correspondência em frames já existentes. PlaybackReferenceMapper interpola âncoras já produzidas. VocalToInstrumentalAnchorMapper bloqueia a transferência sem evidência assinada/confiável de mesma sessão. A extração/produção verificável dessas âncoras ainda não está demonstrada pelo build #3699.
- Objetivo do incremento proposto: fechar apenas a ligação shadow/diagnóstica entre arquivos PCM de origem vocal e instrumental autorizados, extração temporal de características e produção de pares de âncoras com proveniência verificável, sem criar/alterar cues ativos, sem selecionar engine ativa e sem liberar projeção.
- Escopo candidato: novos contratos/adaptador de extração acústica e testes dedicados; conectar ao serviço de alinhamento existente só após revisar a API e os testes. Sem alteração em UI, XAML, player, scheduler, timeline ativa, projeção, sync manual/fallback, cache estável, layouts ou main.
- Gates: hashes SHA-256 dos dois áudios; PCM e duração válidos; frames monotônicos; correspondências por ocorrência/seção; negativos difíceis e repetição de refrão; top-1/top-2 e margem; offsets/escala local/drift; abstenção em ambiguidade; evidência de mesma sessão com assinatura e expiração; revisão humana sempre obrigatória.
- Dependência de teste real: mídia autorizada não é armazenada no GitHub. Corpus local exige três gravações cantadas PT-BR autorizadas, versão instrumental pareada, anotações humanas independentes e adjudicação. Sem corpus, somente contratos/fixtures podem ser validados e o status acústico não sobe.
- Proteções de build: consolidar cada lote em um único commit; não fazer push se houver Actions ativa na branch. Registrar falhas reais por log; não tratar cancelamentos como aprovação.
- Agentes: usar CI GitHub para validação automatizada e agente principal para revisão; o serviço OpenHands no Railway foi localizado mas, nesta sessão, não há ação executável para iniciar um agente de código nele. Nenhuma tarefa externa foi declarada como iniciada.

 
## Incremento 14.3E — extrator WAV cromático e gate CI (11/12/2026)

- Commit de código enviado para Equipe: f458e0aff98e598118c452fb8c59bbe821535baf (`feat(sync): extract timestamped chroma from PCM WAV for shadow alignment`).
- Arquivos: novo `PcmWaveChromaFeatureExtractor.cs`; suíte nova `PcmWaveChromaFeatureExtractorTests.cs`; projeto de testes incluiu WaveAudioMetadataReader e extrator; runner chama a suíte.
- O extrator aceita RIFF/WAVE integer PCM já suportado por WaveAudioMetadataReader, gera janelas temporais, calcula espectro com FFT radix-2 e normaliza vetor de 12 classes de pitch. Inclui SHA-256, limites de memória/tamanho, cancelamento, silêncio e validação de opções. É representação exploratória, não chroma calibrado nem evidência de precisão musical.
- Primeira execução de teste: run #3700 / 48839021229 vinculada ao SHA f458e0a. Ubuntu compilou, cinco testes passaram (normalização, timestamps monotônicos, C4->Dó, silêncio e opções inválidas); falhou somente assertion de áudio curto devido à expectativa incorreta de ReasonCode. Cloud-worker-tests passou. Windows e Playwright ainda em andamento na última checagem. Run #3700 não é verde.
- Correção de teste enviada separadamente em commit 46ea2fc4319c33b7622f3064b884c579ed4978ea: assertion agora espera `insufficient_non_silent_chroma_frames`, que é o código que o extrator realmente retorna quando a janela longa gera menos que MinimumFrames. Importante: o run #3700 é para SHA anterior; o commit corretivo ainda precisa de CI própria.
- Nenhuma produção/cue/layout/player/projeção foi ativada. Sem corpus real PT-BR, não medir qualidade de alinhamento; score acústico oficial permanece 92/100.

 
## Auditoria do 14.3E — três execuções de correção e estado atual (11/12/2026)

- Run #3700 / 48839021229 no commit f458e0a: FAILED em ambos os runners Ubuntu/Windows no teste de áudio curto. O extractor compilou e passou normalização, timestamps monotônicos, identificação de C4, rejeição de silêncio e opções inválidas. Cloud worker e Playwright passaram. Build e FlaUI foram skipped por dependência dos sync engine tests.
- Tentativa de correção 1: commit 46ea2fc alterou a assertion para reason code `insufficient_non_silent_chroma_frames`. Run #3701 / 48839166697 repetiu a falha porque o arquivo WAV de 20 s, com janela de 7 s/hop 1 s e MinimumFrames=3, na verdade produz várias janelas válidas; a hipótese de áudio curto estava errada. Não contar #3701 como sucesso.
- Correção efetiva seguinte: o caso agora exige também `Frames.Count == 0`, hash presente e duração lida de 20s, além do reason code de abstenção. Commit atual: `6bd57c2933b387cd6f423cdaa36e73e694cc5a55`. CI desse SHA é necessária; ainda sem sucesso confirmado.
- Lição: janelas de 7 s sobre 20 s com hop 1 s geram 14 frames não sobrepostos no critério de cobertura; o caso é curto apenas em relação a MinimumFrames após a filtragem. Teste assertivo deve verificar o contrato real, não supor ausência de frames pela duração.
- O componente continua novo/experimental, exclusivamente diagnóstico. O cálculo de chroma v1 é FFT + pitch-class bins, não substitui CQT/NNLS/HPSS, DTW variável ou anotações humanas, não mede precisão PT-BR e não é liberado para cue/scheduler/projeção.
- Todos os três documentos de continuidade permanecem atualizados. Score acústico formal segue 92/100.

 
## Incremento 14.3E.1 — wrapper PCM → alinhamento segmentado em modo shadow (11/12/2026)

- Escopo implementado em commit Git object ainda não publicado: serviço `PcmFilePlaybackReferenceAlignmentService`, que lê dois WAV PCM, extrai chroma temporal em ambas as gravações com os mesmos parâmetros, valida hashes distintos, hop idêntico, mínimo de frames e limites de segmento, então chama `PlaybackReferenceAlignmentService.AlignSegments`.
- O serviço exige segmentos fornecidos/revisados por humanos, mínimo de duas seções. O alinhador segue fixed-hop e ainda não oferece DTW variável; hops incompatíveis são recusados.
- A resposta carrega SHA-256/duração/relatórios de extração e alinhamento e permanece `NeedsReview=true`. Não gera trust evidence assinada, WordCue, timeline, scheduler ou projeção.
- Teste dedicado usa sequências senoidais sintéticas apenas para validar wiring de API/PCM e gates de segurança; não conta como evidência de precisão acústica com canto PT-BR. Corpus real autorizado e holdout adjudicado continuam pendentes; score formal 92/100.
- Revisão antes de publicar identificou que o extractor propaga IOException para arquivo ausente; wrapper corrigido para converter FileNotFound/DirectoryNotFound/UnauthorizedAccess/InvalidData/IOException em códigos reason fail-closed. Teste assertivo de missing WAV foi atualizado para `vocal_wav_file_not_found`. Ainda sem CI do wrapper, aguardando submissão validada na branch.

 
## Estado consolidado após CI #3704–#3706 (11/12/2026)

- Base de retomada da engenharia: Equipe branch `feature/ai-sync-equipe-right`, HEAD atual no momento deste registro: `13eee3903a2855e5efe26fb9f58a00cceca41365` (commit `fix(sync): import IO exceptions for diagnostic PCM alignment`, SHA curto `13eee39`).
- #3704 / run `48839909484`, commit `541d57e`: SUCCESS 6/6 jobs; Windows/Ubuntu sync, cloud-worker, Playwright, Windows build e FlaUI. Produziu Windows x64 e portable zip (instalador e verificação de três artefatos também concluídos). Contudo, o SHA #3704 antecede a integração 14.3E.1; portanto os artefatos não contêm o wrapper novo.
- #3705 / run `48840512900`, commit `87e4b79`: FAIL apenas no build; Windows+Ubuntu sync, cloud-worker e Playwright SUCCESS. O erro de build foi CS0246 para FileNotFoundException, DirectoryNotFoundException, InvalidDataException e IOException por falta de `using System.IO` em `PcmFilePlaybackReferenceAlignmentService.cs`. Motor Rust compilou.
- Correção aplicada: commit `13eee3903a2855e5efe26fb9f58a00cceca41365` adicionou `using System.IO;` nesse arquivo. #3706 / run `48841216206` foi disparada para esse SHA. Quatro jobs-base concluíram SUCCESS (sync Windows, sync Ubuntu, cloud-worker e Playwright). O job build ainda estava rodando na etapa Cache Cargo registry/native na última consulta; não declarar #3706 terminal até nova verificação.
- O wrapper 14.3E.1 conecta dois WAVs PCM a extração de chroma e AlignSegments com seções humanas revisadas, hashes, durações e hop validado. Mantém `NeedsReview=true`, sem assinatura trust, cues, timeline, scheduler ou projeção. Testes sintéticos são apenas wiring/contrato, não evidência acústica.
- Extrator WAV + wrapper foram validados por suítes nos dois runners Windows/Ubuntu (4 jobs completos da #3706), mas a integração depende também de Windows desktop publish e FlaUI para fechar validação de build.
- Agentes Railway: tentativa de auditoria e execução paralela retornaram `Agent usage limit reached`; nenhum novo agente foi iniciado. Não afirmar execução em background.
- Score acústico formal permanece 92/100. Para testes reais, falta corpus local autorizado com vocal cantado PT-BR e versão instrumental pareada, segmentos/letras anotados por humanos independentes e holdout adjudicado. Não armazenar áudio protegido no repositório.
- Próxima ação: verificar run #3706 terminal, analisar build / FlaUI e artefatos; se verde, auditar wrapper, documentar e só depois selecionar port para `feature/ai-sync-original-left`. Se falhar, corrigir só o erro provado e repetir CI. Main/Android/APK/DeX/UI/layout/player/cues/projeção permanecem fora do escopo.

 
## Lote 14.3E.2 — fixture harmônico + abstenção por repetição (11/12/2026)

- CI #3707 / run 48842718897 / SHA 61d9a8f: falhou no positivo de alinhamento comparável. O fixture antigo repetia oito notas a cada 12s, o que criava candidatos equivalentes em outras posições e abstenção correta.
- CI #3708 / run 48843000867 / SHA 6935b8c: falhou também no positivo. A sequência de notas diferentes por segundo não respeitou janelas de extração de 2s; cada frame misturou notas das duas posições e não criou um padrão de seção estável. Cloud-worker e Playwright passaram; sync Windows e Ubuntu falharam; build/FlaUI foram skipped por dependência.
- Novo teste preparado (blobs não publicados na última nota): positivo com dois segmentos harmônicos estáveis de 12s, C major [0,4,7] e D minor [2,5,9], playback com dois decoys antes de uma única ocorrência de cada; exige Alignment.IsComparable, mapa não nulo e duas seções comparáveis por threshold.
- Controle negativo adicionado: playback contém duas cópias do par C major/D minor; espera `subsequence_candidates_too_close` na primeira seção e abstenção, sem relaxar thresholds.
- Novo blob da suíte atualizado: `5eeaeed5a11c22339ce55a365ff4d07f7eff8cc7`; fixture é sintético de harmônicos, só testa a lógica e integração, não canto vocal real.
- Score formal segue 92/100. Não promover para Principal até CI e revisão; corpus PT-BR real autorizado ainda necessário.

 
## Correção do teste #3709 — método harmônico não incluído no commit (11/12/2026)

- #3709 / run 48843630884 / commit 16c207046 terminou falha em Windows e Ubuntu porque a chamada `WriteHarmonicSections` foi registrada sem substituir o método antigo `WriteSectionSequence`; o compilador reportou CS0103. Outros jobs worker e Playwright passaram; build/FlaUI foram skipped após falha de sync.
- O arquivo corrente confirma que a branch ainda tinha o gerador de nota isolada de 1 segundo, não o método harmônico. Preparado novo blob de teste `359dc7449254c593c2d219090c070a7318e9b580`, agora substituindo corretamente o método existente por acordes harmônicos de 12 segundos e alterando o playback positivo para duas seções-alvo únicas após duas seções decoy.
- O controle negativo foi atualizado para playback com duas ocorrências de cada acorde em quatro seções (12s cada), exigindo abstenção por `subsequence_candidates_too_close`.
- Assertion positiva permanece rigorosa: `Alignment.IsComparable`, mapa não nulo, duas seções comparáveis e score >= threshold. Não reduzir similaridade nem margem.
- Fixture sintético de harmônicos é teste de wiring/matcher, nunca evidência de sincronização vocal. Score formal segue 92/100. Novo commit e CI próprios ainda pendentes.

 
## Revisão da fixture #3713 — margens das janelas e segmentos (11/12/2026)

- #3713 (run 48844072148) reproduziu o erro de compilação anterior em Ubuntu (WriteHarmonicSections ausente no commit anterior) e a cópia de teste com gerador harmônico posterior falhou ainda no gate positivo. A sequência #3710 e #3711 foram commits de investigação/ordenação, ambas com falha no teste; #3712 ainda estava em progresso durante a consulta.
- Auditoria de PlaybackReferenceAlignmentService.AlignSegments confirmou seleção estrita de frames inteiramente contidos no segmento: frame.StartSeconds >= segment.StartSeconds e frame.EndSeconds <= segment.EndSeconds. Não usar janelas que cruzam as bordas da seção.
- Novo fixture preparado: blocos harmônicos constantes de 16s, com limites vocal [0,16] e [16,32], janela de extração 2s/hop 0,5s. Isso fornece margens de 2s e quantidade >= 6 de frames internos, sem janelas de transição. Playback mantém duas seções decoy antes de uma ocorrência de cada acorde-alvo.
- Negativo: playback repete os mesmos dois blocos-alvo duas vezes; exige abstention no primeiro bloco por duas ocorrências equivalentes. Segmento fora da fonte alterado para [31,38], excedendo duração 32s.
- Novo blob do teste preparado e não publicado ainda: `30d97d927d4b19d3bfb388858aedfc22ffdaf75b`. Precisa entrar em commit único após confirmar as Actions ativas.
- Warning de análise encontrado em WaveAudioMetadataReader: CA2014 por stackalloc dentro do loop de chunks; e nullable warning CS8629 em Program.cs. Não é a causa desta falha atual, mas recomenda correção limitada futura (reusar Span fora do loop) depois do gate de alinhamento.
- Fixtures permanecem ondas harmônicas sintéticas, não vocal humano. Score formal segue 92/100.

 
## Diagnóstico detalhado de #3715 — gate comparável ainda falha (11/12/2026)

- #3715 / run 48844581561 / commit 0ea68cf: cloud-worker SUCCESS; Ubuntu sync FAILED no gate positivo; Windows sync e Playwright ainda em andamento quando capturado. A suíte base do extrator passou todos os 6 testes; falha ocorre na primeira verificação ampla do wrapper.
- O fixture atual usa blocos de acordes estáveis de 16s, janela 2s/hop 0,5s; o AlignSegments seleciona somente frames integralmente dentro de cada segmento. Ainda não sabemos se a falha específica é de comparable, mapa, número de segmentos ou limiar.
- Próximo diagnóstico, preparado como blob de teste `5c7fb35412de550bae2d99db3e0b214953b9ddcb`: subdivide a assertion em gates separados para NeedsReview, hashes distintos, frames de ambos WAVs, existência de Alignment, IsComparable/map e duas seções. A assertion de comparable imprime `ReasonCode`, razão da primeira seção, Similarity e Margin.
- Não mudar limiares nem algoritmo antes dessa saída. Fixture sintético harmônico é apenas teste mecânico, não sincronização vocal real. Score permanece 92/100.

 
## Diagnóstico #3716 — margem insuficiente e novo decoy (11/12/2026)

- #3716 / run 48845000128 / commit cd840e4: Ubuntu sync FAILED no gate de comparabilidade; cloud-worker SUCCESS, Windows sync ainda executava, Playwright mobile ainda executava durante captura.
- A saída diagnóstica agora provou: ambos WAVs lidos (61 frames vocal, 125 instrumental), hashes distintos; `Alignment.ReasonCode=segment_alignment_abstained`; primeira seção `subsequence_candidates_too_close`; `Margin=0.004211904375363673`, abaixo do mínimo configurado 0.02. Não foi erro de extração nem build.
- O decoy do playback positivo tinha tríades cromaticamente similares/relacionadas; trocado para pitch classes [1,6,10] e [3,8,11] (fora das seções alvo [0,4,7] e [2,5,9]), mantendo duas seções-alvo únicas. Novo blob de teste `7c497c30abeeb43706257ec035e3fdd1ed9a4214`.
- MinimumSimilarity 0.70, MinimumMargin 0.02 e janelas 2s/0.5s inalterados. Repetição duplicada segue como negativo, deve continuar abstendo.
- Fixture continua sintetizado harmonicamente; nunca considerar prova de gravação vocal. Score formal 92/100.


## Pré-registro — lote 14.3E.2: supressão de janelas da mesma ocorrência (11/12/2026)

- **Pedido do usuário:** avançar lotes sem exigir comandos repetidos; corrigir falhas e registrar etapas. Agente Huawei/Railway explicitamente fora de uso; execução direta pelo GitHub.
- **Intenção:** corrigir o gate positivo do alinhamento PCM sem relaxar MinimumSimilarity=0.70 nem MinimumMargin=0.02, preservando a abstenção para duas ocorrências realmente separadas.
- **Evidência:** #3716 (run 48845000128, SHA cd840e4) e #3717 (run 48845426584, SHA 562f704) falharam em Windows e Ubuntu no mesmo gate, com margens 0.004211904375363673 e 0.0040309138163252545. Ambos WAVs são lidos e seus hashes são distintos. A mudança de acordes decoy em #3717 não resolveu a margem, enfraquecendo a hipótese de decoy harmônico semelhante.
- **Hipótese técnica a validar:** janelas deslizantes do mesmo bloco harmônico estável de 16s, deslocadas parcialmente, ainda são tratadas como ocorrências distintas porque a supressão atual exige sobreposição >= 0.74. Uma janela que compartilha a maioria da duração com a melhor janela deve ser agrupada na mesma ocorrência; cópias em blocos separados permanecem candidatas independentes.
- **Alteração planejada:** src/Lyravoxen.Desktop/Services/ChromaSubsequenceAligner.cs — mudar SameOccurrenceOverlapThreshold de 0.74 para 0.50, com comentário explicativo. A suíte atual já contém positivo com uma ocorrência e negativo com duas cópias separadas; manter os limiares de similaridade/margem e não alterar o fixture recém-atualizado.
- **Critério de aceite:** positivo comparável, mapa presente e duas seções; negativo continua abstendo com subsequence_candidates_too_close; sync tests Windows/Ubuntu, Cloud Worker e Playwright verdes. Build/FlaUI devem executar depois dos gates anteriores.
- **Proteções:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, layouts, cues ou projeção. Fixture sintético não prova sincronização vocal real; score formal continua 92/100.
- **Estado:** pré-registro; implementação não publicada. Próxima ação: aplicar o ajuste de agrupamento de janelas e executar CI única.

 
## Diagnóstico do matcher e hipótese 14.3E.3 (11/12/2026)

- CI #3717 / run 48845426584 / commit 562f704: Ubuntu sync FAILED no alinhamento positivo; extrator gerou 61 frames vocal e 125 instrumental. `segment_alignment_abstained`, primeira seção `subsequence_candidates_too_close`, margem `0.0040309138163252545` (<0.02). Mudar os decoys não resolveu.
- Auditoria de ChromaSubsequenceAligner: candidates são ranqueados por todas as 12 rotações de pitch-class. O agrupamento de janelas sobrepostas usa intervalo temporal, mas não distingue transposição. Hipótese: rotações alternativas da mesma localização temporal entram como runner-up e reduzem margin, apesar de serem uma única ocorrência física.
- Blobs preparados: fonte `ChromaSubsequenceAligner.cs` `c0bcdc82b7f394b83f059d88c3eae9dbcbd958ea` adiciona igualdade de TranspositionSemitones ao critério de agrupamento de janelas; teste `ChromaSubsequenceAlignerTests.cs` `87f3c226cb8056950c2546d5071f58cc020bb86a` adiciona 12 rotações concorrentes em uma só ocorrência.
- Esta mudança é hipótese, não correção declarada. Preservar: transposição global identificada e duas ocorrências físicas distintas causam abstention.
- Fixtures WAV continuam sintéticos e não validam canto vocal. Score formal 92/100.

 
## Continuação #3719 — busca delimitada para fixture positivo (11/12/2026)

- #3719 / run 48846130989 / SHA 27eaa3e: Ubuntu e Windows falharam no gate positivo com margem idêntica 0.00403; o agrupamento por transposição não alterou o fluxo file wrapper. Extrator: vocal 61 frames, instrumental 125. Other jobs ainda estavam em andamento na captura; aguardar estado terminal.
- Código confirma que o primeiro segmento procura todo o playback por padrão (MinimumPlaybackStartSeconds default 0), enquanto o segundo usa previousPlaybackEnd; assim o teste sintético podia escolher candidatos parecidos fora da posição correspondente pretendida.
- Novo fixture blob preparado `e783c6fd0a252f99c443ef4b0d9fce2cc601bef6`: o positivo agora define MinimumPlaybackStartSeconds e MaximumPlaybackStartSeconds iguais a 32s para o primeiro acorde e 48s para o segundo, alinhados à montagem known-layout do WAV. O negativo repetido continua sem bounds e ainda precisa abster.
- Essa restrição existe somente no fixture determinístico para verificar correspondência no local exato; não é descoberta automática nem teste acústico real. Não reduzir thresholds.
- O agrupamento por transposição continua como hipótese; exigir suíte dedicada e avaliar impacto da margem na repetição física e transposição global antes de aceitar como solução geral. Score acústico permanece 92/100.


## Pré-registro corretivo 14.3E.2 — fixture sem transposição e âncoras estritamente ordenadas (11/12/2026)

- #3720 / run 48846681054 / SHA 59b4cde restringiu o positivo às posições 32s e 48s. O matcher então produziu similaridade 0.9999999989442084 e margem 0.6146038691475832, mas o mapper rejeitou non_monotonic_or_discontinuous_path: as seções encontradas são contíguas, fazendo o fim da primeira âncora coincidir com o início da segunda. A busca exata também não valida descoberta global sem janela.
- **Novo fixture positivo:** playback ordenado como decoy não transposto [0,1,6], alvo C [0,4,7], decoy não transposto [2,4,11], alvo D [2,5,9]. Assim, C e D ficam separados por uma seção decoy, com âncoras de playback estritamente crescentes. Remover as janelas de busca fixas e voltar a usar segmentos sem limites de playback.
- **Correção do alinhador:** remover o filtro que só agrupa candidatos com mesmo TranspositionSemitones. O teste 14.3B de variantes de rotação já exige que shifts diferentes no mesmo intervalo temporal sejam agrupados como uma ocorrência; a condição do commit #3719 contradiz esse contrato.
- Manter SameOccurrenceOverlapThreshold=0.74, MinimumSimilarity=0.70, MinimumMargin=0.02 e o controle negativo com duas ocorrências do par vocal/playback. Não relaxar thresholds.
- **Aceite:** positivo sem janela fixa produz mapa comparável e duas seções; negativo repetido abstém; teste 14.3B de rotação passa; sync Windows/Ubuntu, Worker, Playwright e depois build/FlaUI verdes. Fixtures continuam sintéticos, não evidência de canto PT-BR real; score 92/100.
- **Escopo:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção.

 
## Diagnóstico #3720 — matcher forte, mapa não monotônico (11/12/2026)

- #3720 / run 48846681054 / commit 59b4cde: Ubuntu sync falhou no teste positivo; cloud-worker SUCCESS, Windows sync/Playwright estavam ativos durante a captura. Seis testes do extrator passaram.
- Resultado da primeira seção no wrapper: Alignment ReasonCode `non_monotonic_or_discontinuous_path`; Section ReasonCode `subsequence_discovery_requires_acoustic_validation`; Similarity `0.9999999989442084`; Margin `0.6146038691475832`. Assim, o matcher agora atende similarity e margin. A falha ocorre ao montar os anchors/mapa, não no extrator nem no score do primeiro match.
- Hipótese a testar: bounds fixos do fixture para a segunda seção podem conflitar com `previousPlaybackEndSeconds` e/ou gerar ancoragem de fim/início que excede `maximumAnchorGapSeconds`. Não relaxar mapper.
- Novo blob de teste preparado `27927b5c8884a4b13d8fabb030bc05410a2eb217` acrescenta diagnóstico detalhado de cada segmento (start/index/similarity/margin/reason) e os quatro anchors (reference/playback/section) na mensagem de falha.
- Publicar em commit próprio e executar CI #3721 para obter posições exatas. Score formal 92/100; fixture sintético não mede qualidade vocal.


## Pré-registro final do gate 14.3E.2 — limites de seção sem âncora duplicada (11/12/2026)

- #3722 / run 48847282540 / SHA 2790512 adicionou diagnóstico por seção e provou que os matches agora são corretos: verse playback start=16s, index=32, similarity=0.9999999991, margin=0.15180627; chorus playback start=48s, index=96, similarity=0.9999999989, margin=0.16013529. O bloqueio é exclusivamente o mapa: segmentos vocais [0,16] e [16,32] repetem a âncora de referência 16s; PlaybackReferenceMapper exige crescimento estrito.
- **Correção planejada:** alterar somente a fixture vocal da primeira seção para [0,15], mantendo a segunda [16,32]. Com os frames inteiramente contidos, as âncoras de referência ficam 0,15,16,32; as âncoras de playback permanecem 16,32,48,64. Não modificar PlaybackReferenceMapper nem os thresholds.
- Manter playback positivo [decoy não transposto 0,1,6] → [C 0,4,7] → [decoy não transposto 2,4,11] → [D 2,5,9], busca global sem janelas fixas, NMS temporal independente do shift e controle negativo com duas ocorrências equivalentes.
- **Aceite:** map comparável com quatro âncoras estritamente crescentes, duas seções comparáveis; repetição negativa continua abstendo; testes 14.3B de rotações cromáticas passam; sync Windows/Ubuntu, Worker, Playwright, build e FlaUI verdes. Fixture sintético não comprova sincronização vocal real; score 92/100.
- **Escopo:** somente teste PCM e documentação na feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção.

 
## Registro #3722 — tempos identificados e origem da revisão concorrente (11/12/2026)

- #3722 / run 48847282540 / SHA 2790512: Ubuntu falhou no gate de comparabilidade com diagnósticos:
  - verse: PlaybackStartSeconds 16, PlaybackStartIndex 32, similarity 0.9999999990848788, margin 0.151806269779991.
  - chorus: PlaybackStartSeconds 48, PlaybackStartIndex 96, similarity 0.9999999988919829, margin 0.16013529034659757.
  - ReasonCode geral `non_monotonic_or_discontinuous_path`; anchors vazios porque Mapper.Build rejeitou a sequência.
- A consulta do HEAD da branch mostrou que ela está em `debde8057e9b9e084e8503bb2188357c3c16b23d`; o fixture atual tem segmentos [0,15] e [16,32], sem Minimum/MaximumPlaybackStartSeconds. O teste anterior preparado de bounds (32/48s) não foi a revisão executada; não confiar no blob antigo.
- O primeiro match foi encontrado em 16s, o segundo em 48s; portanto os anchors podem ter um espaço de 33s entre o fim da seção 1 (aprox 31s) e o início da seção 2 (48s), excedendo maximumAnchorGapSeconds=20. É necessário definir limites de busca positivos corretamente e conferir anchors previstos.
- Próximo passo: editar o arquivo realmente retornado de HEAD `debde805`, delimitar primeiro start no intervalo de 32s e segundo start depois do fim do primeiro dentro da sequência, e acrescentar diagnóstico de anchors para validar a continuidade. Não relaxar limite 20s nem mapper.
- Score acústico formal permanece 92/100; fixtures continuam sintéticos.

 
## Ajuste de posição do fixture — confirmação da ordem real dos blocos (11/12/2026)

- CI #3725 / run 48847723732 / SHA a31df03: primeiro segmento `best_subsequence_below_similarity_threshold` sob bounds incorretos [32,32], sem best position. O teste WAV instrumental nesta versão contém decoy 0–16s, alvo C-major 16–32s, decoy 32–48s, alvo D-minor 48–64s. Portanto o primeiro alvo correto está em 16s, não 32s.
- Novo teste blob `d90dc16e940adbffa14dfaa6bcb19d9f091fb726` corrige apenas Minimum/MaximumPlaybackStartSeconds do primeiro segmento para 16; segundo permanece 48. Thresholds inalterados. Busca positiva conhecida/limitada; negativo repetido permanece livre e deve abster.
- Esta alteração corrige incoerência do fixture (não algoritmo), precisa de CI própria.


## Pré-registro 14.3E.3 — remover busca fixa e separar âncoras vocais contíguas (11/12/2026)

- #3726 / run 48848316403 / SHA 0974304 tentou fixar o primeiro match em 16s e o segundo em 48s. Isso evita o erro de posição da tentativa anterior, mas mantém a mesma fronteira vocal 16s duplicada entre o fim de verse [0,16] e o início de chorus [16,32]. O mapper exige ReferenceSeconds estritamente crescente.
- **Correção planejada:** primeira seção vocal [0,15], segunda [16,32], sem MinimumPlaybackStartSeconds/MaximumPlaybackStartSeconds. A busca deve continuar global. Playback permanece [decoy 0,1,6] → [C 0,4,7] → [decoy 2,4,11] → [D 2,5,9]; os matches esperados observados em #3723 foram 16s e 48s.
- Remover o teste shiftVariants que concatena 12 arrays com timestamps reiniciados; reforçar a assertion de overlap para explicitar agrupamento de shifts e manter o teste transposedPlayback. A cobertura de abstenção por duplicação permanece.
- **Aceite:** quatro âncoras estritamente crescentes; mapa PCM comparável; repetição ambígua continua abstendo; testes do aligner em Windows/Ubuntu; Worker, Playwright, build e FlaUI verdes.
- **Escopo:** somente testes e docs na feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção. Fixtures sintéticos não provam canto PT-BR; score 92/100.


## Fechamento 14.3E.1–14.3E.3 e pré-registro 14.3E.4 — calibração da taxa efetiva do FFT (11/12/2026)

- **CI #3727:** run 48848624811, SHA f509908b95f4285d35ce0f96315bde5618628528, COMPLETED / SUCCESS, 6/6 jobs: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright, Windows build e FlaUI Equipe. Artefatos publicados: Windows x64 16556803291; portable 16556843259; installer 16556493791.
- **Lotes cobertos pela suíte verde:** PCM WAV → chroma → alinhamento por seções; hashes distintos; mapa com quatro âncoras monotônicas; abstenção em duas ocorrências equivalentes; falha fechada para arquivo ausente/segmento inválido; rotação cromática; 14.3A/B/C/D; 14F-C1/C2/C3. Tudo sintético/contrato, não valida canto humano nem altera score 92/100.
- **Auditoria 14.3E.4:** PcmWaveChromaFeatureExtractor reduz cada janela para até 4096 amostras por indexação espaçada, mas calcula frequência e Nyquist usando o sampleRate original. A taxa efetiva dos dados FFT é sampleRate * bins / windowSamples. A discrepância depende de sample rate e WindowSeconds; o teste atual cobre apenas 16 kHz/1s e não protege 44,1/48 kHz nem a janela padrão de 2s.
- **Intenção:** usar a taxa efetiva do sinal decimado para frequency-bin e Nyquist, preservando a classe cromática independente do sample rate e da duração da janela.
- **Arquivos planejados:** src/Lyravoxen.Desktop/Services/PcmWaveChromaFeatureExtractor.cs e tests/PlaybackReferenceMapper.Tests/PcmWaveChromaFeatureExtractorTests.cs; adicionar matriz C4/A4 para 16 kHz, 44,1 kHz e 48 kHz com janelas 1s e 2s. Manter hash, timestamps, cancelamento, limites de memória, silêncio e opções existentes.
- **Critério:** classes de pitch esperadas idênticas entre sample rates e janelas; testes Windows/Ubuntu e CI completa 6/6. Não alterar thresholds de alinhamento nem promover saída para projeção.
- **Limite explicitado:** este lote corrige a escala de frequência após decimação. Filtragem anti-alias antes da decimação será auditada separadamente; não declarar o extrator plenamente calibrado até validar esse risco também.
- **Proteções:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção. Sem corpus autorizado real; score formal 92/100.

# Retomada atual — Lyravoxen Sync (11/12/2026)

> Protocolo obrigatório: seguir AGENTS.md, MEMORIA_CONTINUA.md e este arquivo antes de qualquer alteração. Não alterar main, Android/APK/DeX, layouts XAML ou variante Principal sem portagem seletiva e CI própria.

## Ponto de partida desta retomada
- O usuário informou como última compilação: Windows build #3727, Actions run 48848624811, commit f509908b95f4285d35ce0f96315bde5618628528, branch feature/ai-sync-equipe-right.
- Verificação GitHub: run #3727 completed/success; seis jobs SUCCESS: Sync engine tests Ubuntu, Sync engine tests Windows, Remote Control and public form (Playwright), cloud-worker-tests, Windows build e FlaUI Equipe.
- Artefatos Equipe publicados no run: Windows x64 ID 16556803291; portable ID 16556843259; installer ID 16556493791.
- A branch Equipe avançou depois para HEAD 719cb81a204d1d92dab0a2df86b46f21cf6d4bab (fix(sync): calibrate PCM chroma bins to effective sample rate). Este HEAD é o ponto de continuação; não retroceder para f509908.
- Commit 719cb81 altera PcmWaveChromaFeatureExtractor.cs para calcular effectiveSampleRate a partir dos bins amostrados uniformemente e aplicar essa taxa ao FFT/Nyquist; amplia testes C4/A4 para 16 kHz, 44,1 kHz e 48 kHz, janelas de 1s e 2s. A CI desse HEAD ainda precisa ser confirmada nesta retomada.

## Estado técnico e limites da evidência
- Lotes 14.3E.1–14.3E.3 estão registrados como incluídos no #3727; teste verifica PCM/chroma, alinhamento por seções, âncoras monotônicas, abstenção em ocorrências duplicadas e falhas fechadas.
- #3727 validou testes sintéticos de contrato/WAV, não voz humana cantada nem sincronização PT-BR em corpus real.
- Score formal de evidência acústica permanece 92/100. Não aumentar por build verde, tom senoidal, fixture harmônico ou teste de compilação.
- 14.3E.4: calibração de taxa efetiva FFT registrada em 719cb81; ainda falta CI verde no HEAD atual e auditoria separada da filtragem anti-alias antes da decimação.
- O fluxo de alinhamento vocal para playback instrumental continua diagnóstico/shadow: não criar cues nem autorizar projeção sem validação acústica independente e gates de confiança.
- A Principal (feature/ai-sync-original-left) não contém nos caminhos examinados os dois arquivos do extrator/teste PCM que existem na Equipe. Não copiar arquivos de forma ampla; mapear dependências e planejar portagem seletiva compatível com a implementação específica da Principal.

## Próximas ações
1. Verificar CI completa do HEAD 719cb81 e analisar qualquer falha pelos logs exatos.
2. Auditar anti-aliasing/decimação no extrator PCM e escrever teste de sinal fora da banda; não reduzir thresholds de similaridade/margem para acomodar fixture.
3. Se Equipe verde, preparar portagem seletiva para feature/ai-sync-original-left depois de comparar a árvore e as dependências. Validar CI da Principal independentemente.
4. Retomar lotes de integração somente após gates: referência vocal licenciada, alinhamento PT-BR cantado real, transferência de referência -> instrumental com abstenção conservadora, métricas mediana/P95/máximo/drift.
5. Não misturar áreas de IA geral, interface, Ao Vivo, Próxima Música, Pedidos, player, scheduler e projeção com lotes PCM sem pré-registro e revisão de escopo.
6. Registrar resultados reais e próximos passos nesta retomada e em MEMORIA_CONTINUA.md.

## Decisões do usuário preservadas
- Trabalhar somente nas branches feature/ai-sync-original-left e feature/ai-sync-equipe-right.
- Não alterar main, não fazer merge automático, não misturar Android/APK/DeX.
- Preservar layout Principal à esquerda e Equipe à direita.
- Avançar em lotes com agentes disponíveis, sem inventar porcentagens, CI, artefatos ou evidência acústica.
- O usuário pediu continuidade sem comandos repetidos; isso não autoriza alegar execução autônoma em background. Cada alteração deve ser publicada e comprovada no GitHub na sessão ativa.


## 11/12/2026 — 14.3E.5 pré-registrado: aliasing da decimação PCM

- **Ativo preservado:** implementação PCM em `src/Lyravoxen.Desktop/Services/PcmWaveChromaFeatureExtractor.cs`; calibração efetiva FFT/large windows de `719cb81` e testes C4/A4 de 16/44,1/48 kHz com janelas 1s/2s. Não recriar extrator nem sampler.
- **Lacuna objetiva:** para janelas maiores que 4096 amostras, o extrator seleciona uniformemente até 4096 pontos sem filtro anti-alias antes da redução de taxa. O cálculo `effectiveSampleRate` corrige o eixo de frequência do FFT, mas não remove energia acima do novo Nyquist que pode dobrar para falsas frequências.
- **Patch mínimo proposto:** aplicar filtro low-pass anti-alias determinístico à janela antes da amostragem uniforme quando `windowSamples > 4096`; preservar caminho existente quando não há decimação. Preferir implementação simples, estável e limitada em memória/CPU; sem dependência nova. Não alterar thresholds do matcher nem anchors.
- **Cobertura exigida:** tons em banda útil, tom fora do novo Nyquist com frequência escolhida para aliasar para classe diferente, mistura útil+fora de banda, sample rates 16/44,1/48k e janelas 1s/2s. Verificar pitch-class útil estável e rejeição/supressão da energia aliasada. Ficar atento a tom em 44,1/48k, janela 2s efetiva ~4,096kHz; novo Nyquist ~2,048kHz.
- **Aceite:** testes sync Ubuntu e Windows verdes; CI consolidada em Equipe, com build/artefatos; métricas sem regressão; documentação atualizada. Fixtures de tons continuam testes de DSP sintético, não prova de alinhamento vocal cantado.
- **Proteções:** somente Equipe neste sublote; não tocar UI, cues, player, scheduler, projeção, layouts, Android/APK/DeX, Principal ou main. A portagem para Principal só começa após CI verde e análise específica da implementação daquela branch.
- **Situação da #3728:** run 48850250636, SHA 719cb81a204d1d92dab0a2df86b46f21cf6d4bab. Sync Ubuntu/Windows, Worker e Playwright SUCCESS; job build ainda em andamento na última leitura durante Run transactional offline tests on Windows. Não declarar aprovação terminal ainda.


## 11/12/2026 — retomada do Sistema de Atualização do Estúdio IA

- Usuário direcionou explicitamente a execução para os lotes do sistema de atualização; não confundir com lotes PCM de sincronismo musical.
- #3728 / run 48850250636 no SHA 719cb81a204d1d92dab0a2df86b46f21cf6d4bab foi confirmado COMPLETED/SUCCESS, com seis jobs verdes: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright, Windows build e FlaUI Equipe.
- Artefatos Equipe: Windows x64 16556619804, portable 16558486745, installer 16557831440.
- AiEngineUpdateCatalogService consulta GitHub/Hugging Face; download GitHub exige HTTPS e digest SHA-256 e vai para EngineStaging, sem executar/ativar. TechnologyEngineRegistry, PersistentTechnologyEngineRegistry e AtomicRuntimePromotion existem; TUF/Sigstore, download HF por hash LFS, extração segura, adapters/health checks e promoção integrada continuam pendentes.
- Painel Atualizações lista tecnologias e baixa asset verificado; não anunciar instalação/upgrade operacional.
- Plano sequencial U1–U8 criado em docs/AI_UPDATE_SYSTEM_BATCH_PLAN.md. U1 hardening staging; U2 HF por arquivo; U3 manifestos/compatibilidade; U4 TUF/Sigstore; U5 instalação isolada; U6 health/promoção/rollback; U7 painel/fila; U8 paridade e quatro artefatos.
- U1 pré-registrado, ainda não implementado. Próxima ação: hardening do staging com testes offline para nome/path, SHA-256, concorrência/cancelamento/limpeza; validar Equipe, depois portar seletivamente e validar Principal.
- Preservar main, Android/APK/DeX, layouts, pipeline musical, engine ativa e jobs em execução. Não fazer push concorrente enquanto Actions estiver ativa.


## U1 — hardening do staging implementado na Equipe (11/12/2026)
- AiEngineUpdateCatalogService agora valida SHA-256 hexadecimal de 64 caracteres antes de baixar; valida nome de arquivo sem separadores/path traversal; usa nome final versionado pelo prefixo do digest; cria temporário exclusivo por tentativa; garante limpeza do parcial em falha/cancelamento; verifica o hash com comparação em tempo constante antes de mover para staging.
- OfflineTests passou a compilar o serviço e contém contrato para SHA válido/inválido e nomes maliciosos (../, ..\\, separadores, drive Windows, caractere reservado e nome vazio).
- Esta implementação está publicada aguardando CI; os testes de contrato não substituem teste de download real nem provam instalação/ativação. U1 só fecha após CI verde e portagem seletiva/CI da Principal.


## V78 — integração de revisão FastSync (17/12/2026)
> Protocolo obrigatório: AGENTS.md.
Pedido: concluir a coordenação de busca de versão cantada, leitura rápida, evidências musicais e entrega progressiva antes de novas baterias funcionais. Baseline Equipe dabf777d; preservar player, fluxo de preparação atual, layout, perfis aprovados, Bíblia/Ajuda/Controle Remoto e offline. Planejamento: serviço FastSyncReviewClient aditivo e opt-in, integração no método existente PrepareAiLyricsAsync para Pedidos/Próxima/Ao Vivo, validação da identidade e geração dos eventos, recibo separado NeedsReview, sem aplicar cues. Worker externo local autorizado, nenhum download/execução automática de modelo, sem despesas. Lab SHA 2047738a, não qualificado para distribuição. Não promover produção; Principal somente após verificar Equipe. Teste de build/contrato antes de qualquer aceite funcional; nenhuma alegação de projeção real. Pendências: aquisição autorizada e vínculo de mídia, runtime/manifesto, anotações independentes e prova de projeção. Registro anterior issue #159 comentário 7817473146.


## FastSync V94 — pré-registro técnico de portagem (17/12/2026)
> Protocolo: `AGENTS.md`.
Portar exclusivamente os dois blobs V88/V89 aprovados em laboratório para o bundle FastSync da Equipe, atualizar o inventário Git blob SHA-1 e sourceCommit; demais 17 arquivos do inventário permanecem idênticos. Origem laboratório `cadc13ebc31ea0c692d9952fd8172ff757f68624`, CI `50162992981` (8/8 cache), `50163436225` (4/4 e transferência controlada), `50163436288` (preflight). Base Equipe #4196 `3f8242d32c22c24c8404ad3658b80a4c80748042`. Não alterar C#, XAML, player, sincronismo salvo, modos de projeção, Ajuda/controle remoto ou Principal; nenhuma alteração de fluxo do operador. A portagem preserva revisão obrigatória. Próxima ação: commit isolado, CI Windows Equipe, conferência de inventário e artefatos. V92/V93 diagnósticos ainda ativos; 5/9, sem aprovação acústica ou automática.
