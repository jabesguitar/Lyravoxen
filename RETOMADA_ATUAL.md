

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
## 08/12/2026 — N6: sincronização autônoma multi-IA (Principal)

- Pedido do usuário: sincronização manual de palavras/timestamps não deve ser fluxo normal; a IA deve orquestrar engines, detectar divergências, reprocessar e refinar automaticamente, sem inventar resultado quando faltar evidência.
- Principal #3054 / run 48168007266 / SHA 8dcf925f11f7984bcf05213be8b9834dd0d7fbe1: cloud-worker-tests e build SUCCESS; artefatos Windows x64, portable e installer verificados.
- Equipe #3055 / run 48168097109 / SHA 759eb31871e25151819215dc9b68c74ec3b272c9: cloud-worker-tests e build SUCCESS; artefatos Windows x64, portable e installer verificados.
- N5: falha #3052 Principal e #3053 Equipe foi igualdade exata de double em 50 ms; correção tolerante <0.001 ms passou nos runs #3054/#3055. Teste sintético não demonstra precisão acústica.
- Auditoria: LyricEngineShadowRouter permanece shadow-only (EffectiveCues originais e NeedsReview=true); VocalAlignmentComparisonService apenas compara timelines prontas; parsers mVocalToolkit/Turbo-Lyrics são review-only. Não há orquestração e promoção automática comprovadas.
- Especificação comum registrada em docs/AI_AUTONOMOUS_SYNC_N6_SPEC.md, espelhada nesta branch a partir da Equipe. Documento propõe N6 contrato de evidências, N7 orquestrador, N8 adaptadores, N9 refinamento acústico, N10 seleção calibrada, N11 integração dos quatro fluxos, N12 UI não-manual, N13 corpus/compatibilidade e N14 release.
- Score musical permanece 92/100. Não pontuar por commits, pesquisa, CI sintética ou documentação.
- Próxima ação: auditoria final dos pontos de entrada reais e implementação de N6 em ambas as variantes, apenas após confirmar Actions quiescente. Preservar layout left/right, não alterar main, não fazer merge.



## CI do Lote C6a — acompanhamento (feature/ai-sync-original-left)
- Commit funcional testado: `b19d7d5ae2d5da6bdec2f0009b85a912440f3484`.
- GitHub Actions run #2695, ID `47905197934`, foi criado e confirmado para o SHA exato acima.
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
- Último HEAD documental anterior à auditoria: `d9236e69a5d0392f9659303e2371ea93f4f56c04`. Novo commit documental da auditoria: `0ef6409cfd7be05f0279d9a72f8cf54a781c3c69` (MEMORIA_CONTINUA blob SHA `eeaf94d42bc3fbe504193a1497346bf1d1419a50`). Nenhum código foi alterado neste registro.
- Último SHA de código/teste conhecido: `b711480172a0fcd4dbff121e9835500e42ce6e08`.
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
## Pedido novo e etapa seguinte — Assistente IA multimídia (2026-12-07)
- O usuário quer que a aba IA seja não apenas pesquisa; deverá gerar imagem e vídeo com alta qualidade, incluir opção de workflows JSON para exportar/importar e oferecer preparação automática dentro do app, sem PowerShell nem configuração manual.
- Situação real: tab atual tem Biblioteca offline e Pesquisa online WebView2; não é ainda gerador nem chatbot geral. Preparação musical Offline/Híbrido/Online e coordenador WhisperX continuam independentes.
- Tecnologias a avaliar: ComfyUI API (licença GPL-3.0), FLUX.1 Schnell (pesos Apache-2.0), Wan2.2 TI2V-5B (Apache-2.0; 720p/24 fps; 24GB VRAM indicado), LTX-2.5 (código Apache-2.0, pesos licença própria). Avaliar opções locais e remotas separadas, hardware detectado pelo app, peso dos modelos fora do package base.
- Não empacotar ComfyUI/weights nos instaladores atuais até revisão de licença/tamanho. Não alterar layout exterior nem tocar no motor musical.
- Próximo passo: pré-registro já preparado nesta memória; mapear requisitos do runtime, hardware, modelos, contratos JSON, testes e UI interna. D1 já passou CI nas duas branches (#2687/#2688), artifacts e IDs documentados nas linhas anteriores. Progresso motor musical 92/100.



## 2026-12-07 — Registro final dos artefatos D1 e pendências de aceite
- D1 validado por CI nas duas branches, runs #2687/#2688 completed/success, com seis artifacts não expirados. IDs, tamanhos e SHA dos builds documentados no início deste arquivo.
- Pacotes podem ser usados para teste físico orientado, mas CI não é aceite físico. Permanecem pendentes os 6 pontos acústicos e 2 pontos físicos.
- Próxima etapa no app multimídia: mapear instalação gerenciada e integração legalmente compatível. Não empacotar ComfyUI/weights no installer atual sem revisão da licença e do efeito no tamanho; manter modelos grandes sob download opcional no próprio app e workflows JSON prontos.


## 2026-12-07 — D1 CI final concluída nas duas variantes
- #2687 / run `47894204040`: `completed / success`; `cloud-worker-tests` SUCCESS e `build` SUCCESS. HEAD: `4ac141fd2ce93f9804d50b142cd4df35df6fb41d`.
- Todos os passos concluídos, incluindo Restore, build nativo, WPF Build, asset_integrity, teste cue timeline, Portable ZIP e geração/upload Inno Setup.
- Artefatos não expirados:
  - `Lyravoxen-Principal-Windows-x64` — ID `16092069450` — 87.941.613 bytes
  - `Lyravoxen-Principal-Windows-x64-portable` — ID `16092854860` — 87.942.833 bytes
  - `Lyravoxen-Principal-Installer-Windows-x64` — ID `16092323251` — 62.502.145 bytes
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
### A1 — regra adicional de segurança

- Resultados LRCLIB `Synced` não têm `SourceVideoId`, mas o caminho atual os autoaplica com base em título/intérprete. O lote A1 vai torná-los candidatos NeedsReview até que a origem declare o mesmo VideoId de destino; a ação manual continuará disponível sem sobrescrever a ficha de origem.

## RESULTADO VALIDADO — Principal CI #2612 (2026-12-07)

- Branch: `feature/ai-sync-original-left`; commit de código validado `d9fbf97744c169c65a04a60c5024d982e7faa298`.
- Run `47871921676`: cloud-worker-tests SUCCESS; build SUCCESS.
- Mobile remote test passou após estabilização do estado autenticado no harness. C# static checks, IA layout parity, asset integrity, WhisperX evaluator, worker/formulário, .NET Windows x64, teste CueTimeline, portable e installer: SUCCESS.
- Artifacts: Windows build `16083607941`; portable `16082789933`; installer `16081954800`. O ZIP do instalador foi baixado e inspecionado; contém `Lyravoxen-Setup-Windows-x64.exe`.
- CI não substitui teste físico. Ainda pendem Windows físico, controle LIRAVOX, Holyrics e projeção. Não liberar como versão final.
- Equipe CI #2611 também SUCCESS; artifacts registrados na memória da Equipe.
- Próxima ação: executar Lote A1 NeedsReview por identidade exata nas duas variantes, preservando os layouts; depois auditar runtime Whisper e Windows 10.
- Progresso ponderado oficial: 92/100, inalterado.

---

## PRÓXIMO LOTE — A1 NeedsReview por identidade exata (2026-12-07)

- Auditoria: origem `SourceVideoId` já é mantida pela prévia; o carregamento do Ao Vivo não aplica cues de outra gravação, mas a mensagem NeedsReview não é exibida. Próxima Música/controle remoto e JSON de Pedidos ainda podem rotular uma prévia equivalente como sincronizada/autoSync mesmo com origem diferente.
- Lote A1 planejado: helper para diferenciar timeline exata de candidata estrangeira; status NeedsReview visível; impedir `autoSync` quando source VideoId divergir; manter candidatos sem copiar tempos; preservar a ficha original e perfis Validated; teste automatizado de identidade.
- Alterações ainda não iniciadas. Esperar conclusão do CI Principal #2612 antes de iniciar novo push.
- Progresso ponderado oficial: 92/100, sem alteração.

---

## PENDÊNCIA CI PRINCIPAL — teste remoto #2609 (2026-12-07)

- Run `47871135864`: cloud-worker-tests failure; build skipped. A falha é `tests/js/phone.test.mjs:454`, `page.click('#t-live')` excedeu 30s aguardando visibilidade após o fluxo de abrir IA. Log: locator encontrou botão mas o elemento ficou invisível.
- Equipe run `47871157403`: cloud-worker-tests success; build Windows em andamento.
- Lote de estabilização planejado: antes do cenário de troca de PIN após abrir IA, reafirmar o PIN válido do mock (1234), localStorage e estado visual com `show()`; depois trocar o PIN do servidor para 7777 e confirmar o retorno ao PIN box. Somente alterar harness `tests/js/phone.test.mjs`, sem código de produto.
- Etapa atual: pré-registro documental. Próxima ação: aplicar a guarda determinística no teste Principal e executar novo CI; não repetir o build Equipe se já concluir com sucesso.
- Progresso funcional ponderado: 92/100, inalterado.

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



## 30/11/2026 — Resultado final da navegação por setas: CI #1358 SUCCESS
- Commit compilado: `7fb27c5074d02695bdec5ea6c79dfab1aff922d3` na branch `feature/lyrics-structure-fast-sync`.
- CI #1358 concluída com SUCCESS nos dois jobs: `cloud-worker-tests` e `build`. Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/46512668922.
- Artefatos publicados e disponíveis até 28/02/2027: `Lyravoxen-Windows-x64` (86.750.821 bytes), `Lyravoxen-Windows-x64-portable` (86.745.369 bytes) e `Lyravoxen-Installer-Windows-x64` (61.878.522 bytes).
- O ZIP Portable e o instalador foram gerados a partir do commit 7fb27c5 que contém a navegação por teclado. Download pelo link da execução, seção Artifacts.
- Testes automatizados passaram; ainda falta teste manual no computador com Holyrics aberto para confirmar o comportamento visual/teclas no ambiente do usuário.

## Próxima ação
Baixar o artefato `Lyravoxen-Windows-x64-portable` na execução #1358, substituir a cópia local depois de fechar o app e testar digitação, setas, seleção, leitura e projeção no Holyrics. Se houver falha, enviar o relatório atualizado antes de ampliar o escopo.

---



## 30/11/2026 — Navegação bíblica por setas (implementação enviada à CI)
- Pedido do usuário: navegação completa pela seta do teclado, como no Holyrics, com cópia disponível na compilação do GitHub.
- Implementação: ←/→ navega versículo anterior/próximo e projeta; ↑/↓ navega capítulo anterior/próximo e projeta o primeiro/último versículo; Ctrl+←/→ e PageUp/PageDown navegam capítulos; Ctrl+Shift+setas navegam livros. Limites de primeiro/último livro/capítulo geram status explicativo.
- Captura no PreviewKeyDown da janela, antes do TextBox interno invisível consumir as setas. O ComboBox de versão mantém navegação nativa e a prioridade de confirmação por voz/toque é preservada.
- Ao navegar, o filtro temporário e o texto interno de pesquisa são limpos; foco permanece na Central Bíblica. Ajuda Bíblia atualizada. Controle remoto não alterado.
- Próximo: validar CI e testes, depois disponibilizar Portable/instalador como artefato da execução aprovada.

## Próxima ação
Aguardar CI da navegação por setas, confirmar build/testes; então disponibilizar Portable/instalador no artefato aprovado e solicitar teste manual no Holyrics.

---

## Implementação enviada para CI — commit 8e8531d
- Removida a barra visual de pesquisa fixa; o campo interno de referência permanece invisível para preservar o parser/atalhos já existentes. A digitação na aba Bíblia continua roteada pelo PreviewTextInput para o filtro incremental; Enter mantém o comportamento de projetar a referência completa.
- Toolbar compactada: seletor de versão, atualização Holyrics e microfone permanecem; instrução passa a orientar digitação direta.
- Área direita redimensionada: livros passam a ocupar proporção vertical menor; capítulos e versículos recebem proporção maior. Favoritos/Histórico continuam no topo.
- Corrigido o erro do relatório em ApplyBibleVerseLayout: removida a busca/cast de recursos WPF inexistentes; o template numérico já está declarado no próprio BibleVersesList no XAML.
- Atualizada a Ajuda para explicar pesquisa pelo teclado sem barra fixa.
- Commit de código: `8e8531d8e1afa34cc8880248e9c5a83e0fb0ffc6`. Arquivos: `MainWindow.xaml`, `MainWindow.xaml.cs` (somente método da Bíblia), `MainWindow.Help.cs` (BibleHelp).
- Controle remoto não alterado: o campo no celular continua necessário para entrada tátil e a API de comandos permanece idêntica.
- CI #1352 iniciou sobre o commit documental anterior `eb1f883`; não conta como validação do código `8e8531d`. Aguardar uma execução cujo `head_sha` seja o commit de código ou posterior.

### Status atualizado
- [x] Relatório e capturas analisados.
- [x] Backup pré-código criado.
- [x] Registro da etapa commitado antes do código.
- [x] Ajuste visual/teclado e correção WPF implementados.
- [x] Ajuda atualizada.
- [ ] CI da implementação e revisão final de diff.
- [ ] Teste manual do usuário.

**Próxima ação:** validar CI do commit `8e8531d`; se aprovada, baixar Portable/instalador e testar digitação direta, navegação, seleção, leitura e projeção Holyrics. Não alterar módulos fora da Bíblia.

---

# RETOMADA ATUAL — Central Bíblica: pesquisa pelo teclado e correção visual (30/11/2026)

**Branch:** `feature/lyrics-structure-fast-sync`  
**HEAD de partida:** `c67e6db2dbb6b7e9f5837e36d08091a63d0c39f9` — CI #1349 SUCCESS.  
**Backup pré-código:** `backup/pre-bible-keyboard-layout-fix-2026-11-30-c67e6db`.  
**Histórico específico:** `docs/HISTORICO_BIBLIA.md`.

## Pedido aprovado
- Remover a barra de pesquisa fixa, liberando espaço para leitura, livros, capítulos e versículos.
- Pesquisar por digitação direta no teclado, com filtro incremental e apresentação das opções na grade, seguindo a referência Holyrics enviada.
- Reposicionar os controles no topo da área de seleção; diminuir a altura do painel de livros e ampliar capítulos/versículos e leitura.
- Corrigir os erros exibidos no relatório sem alterar as demais áreas funcionais.
- Atualizar histórico, Ajuda e Controle remoto somente quando necessário para o fluxo bíblico.

## Diagnóstico confirmado no relatório
- `ResourceReferenceKeyNotFoundException`: `BibleVerseListPanel` ausente.
- `InvalidCastException`: `ApplyBibleVerseLayout(Boolean)`, MainWindow.xaml.cs:586, converte `MS.Internal.NamedObject` em `ItemsPanelTemplate`.
- O relatório também contém erros independentes antigos de Whisper, Holyrics indisponível em 127.0.0.1:8091 e editor de letras. Eles não fazem parte desta correção sem reprodução e autorização específica.

## Limites de escopo
Alterar apenas `BibleWorkspaceTab`, lógica de pesquisa/teclado e carregamento de versículos, Ajuda Bíblia e testes específicos. Preservar parser/66 livros, integração e projeção Holyrics, fontes/edições, favoritos/histórico, microfone e todos os outros módulos. Não mesclar em `main`.

## Critérios de aceite
- Nenhuma barra de pesquisa fixa visível.
- Digitação em foco na aba Bíblia filtra livros e referências; prefixos ambíguos exibem opções; referência completa seleciona livro/capítulo/versículo sem projetar automaticamente.
- Mais espaço vertical para capítulos/versículos e leitura; grade de livros compacta.
- Nenhuma exceção por recursos WPF inexistentes ou conversão de template.
- Testes C#, Help coverage, Worker/mobile, build WPF/Windows e artefatos aprovados.
- Confirmar que os comandos e a projeção Holyrics continuam preservados.

## Status
- [x] Relatório e capturas analisados.
- [x] Código e layout atuais auditados.
- [x] Backup criado antes do código.
- [ ] Registro pré-implementação commitado.
- [ ] Correções de layout/teclado e erro WPF.
- [ ] CI completa e revisão de diff.
- [ ] Teste manual do usuário.

**Próxima ação:** registrar esta etapa antes de editar código; em seguida fazer a alteração mínima na Central Bíblica e validar na CI.

---

## 30/11/2026 — Resultado da reconstrução da Central Bíblica (CI #1346 SUCCESS)

**Estado atual:** implementação funcional compilada e empacotada na branch `feature/lyrics-structure-fast-sync`. **HEAD:** `7896bb51478ff528ac1688f202da7e0b8005fca5`. **Execução:** [Windows build #1346 — SUCCESS nos dois jobs](https://github.com/jabesguitar/Lyravoxen/actions/runs/46502107181).

### O que foi entregue
- Central Bíblica refeita na área útil da aba, baseada na primeira captura do Holyrics: leitura de versículos à esquerda; mosaico colorido dos 66 livros à direita; capítulos e versículos em grades; barra compacta para versão e pesquisa.
- Pesquisa incremental: prefixo `O` mantém Oseias e Obadias como opções; `OS` restringe a Oseias; `Ob` restringe a Obadias. Seleção única carrega o capítulo e os versículos sem exigir Enter adicional.
- Seleção sincronizada entre leitura e grade numérica; projeção segue explícita por botão/duplo clique/atalho, sem projetar durante a digitação.
- Favoritos (12) e Histórico (20) guardados em `%LocalAppData%\\Lyravoxen\\bible-shortcuts.json`; duplo clique reabre sem projetar.
- Controle móvel recebe sugestões dos 66 livros no campo bíblico; os comandos de navegação/projeção existentes não foram alterados.
- Ajuda atualizada com pesquisa, Localizar, capítulos/versículos, favoritos/histórico, seleção de versão, microfone e controle móvel.
- Paleta de cartões em tons azuis usando recursos dinâmicos do tema.

### Integridade das versões e limites conhecidos
O mecanismo/licença Holyrics e a seleção de versão foram preservados. A prévia local continua identificada como fonte local e não é anunciada como ARC SBB 2009; quando uma versão Holyrics é escolhida, a projeção utiliza a versão instalada/licenciada do Holyrics. Portanto, o layout e a navegação passam a estar no Lyravoxen, mas a edição exata exibida pela fonte local pode diferir da versão ARC selecionada para o telão.

### Commits e CI
- `d02a147fa8a89a4957d64cb9b048256379cae116` — layout novo, filtro/parser, leitor sincronizado, controle móvel, Ajuda e testes.
- `2e6753ec05d71880ea4829c0661cb045a79757b2` — Ajuda com todos os rótulos obrigatórios e cores adaptáveis ao tema.
- `f58ff45fc1aab3b75daa1e0e74389f7a6c6ed396` — qualificação do tipo WPF na sincronização das listas.
- `7896bb51478ff528ac1688f202da7e0b8005fca5` — qualificação do tipo WPF no duplo clique dos atalhos.
- CI #1343 falhou na cobertura da Ajuda; #1344/#1345 detectaram usos ambíguos de `ListBox` devido ao WinForms; todos corrigidos. **CI #1346 passou**: Help coverage, C# static, serviço offline, Worker, Playwright do formulário e do controle móvel, Build WPF/Windows, engine nativa, teste de timeline, Portable ZIP e Instalador.

### Artefatos disponíveis na execução #1346
- Instalador Windows x64 — artifact ID `15419962402`, 61.9 MB.
- Portable ZIP Windows x64 — artifact ID `15419911753`, 86.7 MB.
- Pacote Windows x64 — artifact ID `15419212030`, 86.7 MB.

Abrir a [execução #1346 no GitHub](https://github.com/jabesguitar/Lyravoxen/actions/runs/46502107181) e baixar na seção **Artifacts**. Não foi feito merge em `main`.

### Pendências reais
- [ ] Teste manual no computador com resolução real: conferir que o mosaico e a leitura ocupam a área útil conforme a captura.
- [ ] Testar `O`, `OS`, `Ob`, referências completas (ex.: `Jo 3:16`, `Sl 23`, `1 Co 13:4-7`) e navegação capítulo/versículo.
- [ ] Confirmar a versão ARC instalada no Holyrics, diferença entre prévia local e projeção e resultado no telão.
- [ ] Testar Favoritos/Histórico persistindo após fechar e abrir o aplicativo e sugestões no celular.

**Próxima ação:** instalar/abrir o artefato Portable ou o Instalador da execução #1346 e executar a validação manual acima. A CI prova compilação e testes automatizados; não substitui a verificação visual e física no computador, Holyrics e celular.

---

## 30/11/2026 — RETOMADA PRIORITÁRIA: reconstrução da Central Bíblica

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**HEAD de partida:** `6d7f241c4bca363359f3cd4c25c750bc4a41dd11` — Windows build #1339 SUCCESS (documentação/continuidade; não inclui a nova Bíblia).  
**Backup pré-código:** `backup/pre-bible-workspace-rebuild-2026-11-30-6d7f241`.

### Pedido aprovado nesta etapa
Reconstruir a Central Bíblica dentro do Lyravoxen, começando a interface do zero a partir das capturas do Holyrics: usar toda a área útil, sem cabeçalho/logo que comprima a tela; leitura/versículos em coluna à esquerda; livros em cartões coloridos e capítulos/versículos em grades à direita; pesquisa incremental por prefixo que restrinja os livros enquanto digita (ex.: `OS` → Oseias; prefixos ambíguos exibem as opções); capítulo e versículo devem ficar disponíveis imediatamente ao escolher o livro. Aplicar a identidade azul do Lyravoxen, do tom claro ao escuro conforme os grupos bíblicos. Atualizar a Ajuda e, existindo a versão móvel, melhorar a pesquisa bíblica do Controle sem quebrar os comandos atuais.

### Auditoria do estado real antes da implementação
- O usuário forneceu duas capturas do Holyrics; a primeira é a referência principal: leitura em coluna lateral, mosaico de livros, capítulos e versículos, com seletor de versão. A segunda mostra um painel intermediário inadequado que não deve ser reproduzido.
- A branch atual tem Central Bíblica com parser de 66 livros, seleção de capítulos/versículos, prévia, projeção Holyrics e projeção própria. O layout atual ainda é comprimido por título/descrição e organiza 4 colunas independentes, distante da captura.
- `BibleReferenceParser` e `BibleReaderService` já existem. Preservar parser, tabela de capítulos, cache local e tratamento de referências completas. Adicionar apenas o que for necessário para lista de sugestões e filtro incremental.
- A fonte real ARC/versões do Holyrics é acessada por `HolyricsClient`; a prévia local pode ser de outra tradução. Nunca rotular texto local como ARC SBB 2009 se não for exatamente essa edição. A projeção da versão Holyrics continua usando o identificador selecionado/licenciado no próprio Holyrics.
- O Controle móvel já tem a aba Bíblia e os comandos `ref`, `prev`, `next`, `chprev`, `chnext`, `project` e `clear`. Preservar esses contratos; melhoria móvel prevista: sugestões de nomes de livros no campo de referência, mantendo a digitação livre.

### Escopo de alteração autorizado
- Desktop: somente `MainWindow.xaml` na seção `BibleWorkspaceTab`, lógica de seleção/pesquisa/leitura bíblica em `MainWindow.xaml.cs`, `MainWindow.QuickBible.cs`, propriedades de apresentação/filtragem no `BibleReferenceParser.cs`, e a seção Bíblia em `MainWindow.Help.cs`.
- Controle móvel: somente o campo e as sugestões da seção `p-bible` em `Services/RemoteControlServer.cs`; sem modificar reprodução, áudio, fila, Pedidos ou abas Letras/Ao vivo.
- Testes: regressões do parser e verificações estáticas de layout/Ajuda/controle bíblico.
- Não alterar player, áudio, sincronização de letras, Estúdio, Pedidos, biblioteca offline, projeção de letras, fluxo geral de navegação, nem mesclar em `main`.

### Plano visual/funcional
1. Remover o título/descrição interno redundante e usar o espaço integral da aba.
2. Construir toolbar compacta com versão Holyrics/local, atualizar Holyrics, busca, localizar e controles de voz existentes.
3. Coluna de leitura à esquerda com referência, tradução/prévia identificada e lista de versículos selecionáveis.
4. Área direita com livros em mosaico; grupos por gênero bíblico em uma paleta de azuis; abaixo, placas grandes de capítulos e versículos. Seleção de livro carrega imediatamente o capítulo 1; ao digitar prefixo único, seleciona o livro e preenche capítulos/versículos automaticamente.
5. Reaproveitar projeção, anterior/próximo, atalhos, reconhecimento de voz e seleção de versão existentes.
6. Incluir favoritos/histórico de referências como atalhos rápidos, sem interferir no fluxo de leitura.
7. Controle móvel: datalist/sugestões de livros no input existente; os botões e comandos continuam idênticos.
8. Atualizar Ajuda e registrar resultados/testes em cada marco.

### Testes de aceite
- `O` mostra mais de uma opção; `OS` restringe a Oseias; `Ob` restringe a Obadias; `Jo 3:16`, `Sl 23` e `1 Co 13:4-7` preservam referência e intervalo.
- Seleção de livro preenche capítulos; seleção de capítulo preenche versículos; seleção no painel de leitura e no mosaico mantém o mesmo versículo selecionado.
- Favorito/histórico reabre uma referência sem projetar automaticamente; Projetar/Enter envia apenas quando solicitado.
- A seleção ARC/versões Holyrics e a saída própria/local continuam distinguíveis; nenhum texto local é anunciado como tradução Holyrics.
- Controle móvel sugere os 66 livros e mantém os comandos atuais.
- Executar testes C# de parser/timeline, C# static, Help coverage, testes mobile/Worker, build WPF/Windows, publicação Portable/Windows/Instalador e revisar diff contra o backup.
- Teste físico final continua necessário para conferir layout em resolução real, ARC instalada, seleção/projeção no Holyrics e controle por celular.

### Status
- [x] Leitura dos arquivos normativos e estado anterior concluída.
- [x] CI #1339 confirmada SUCCESS.
- [x] Backup de branch criado antes do código.
- [x] Registro pré-implementação preparado antes de editar o código.
- [x] Implementação funcional e testes automatizados concluídos — CI #1346 SUCCESS.
- [x] CI completa e três artefatos Windows enviados.
- [ ] Teste manual no computador/Holyrics/celular — pendente com o usuário.

**Próxima ação:** finalizar a implementação isolada da Central Bíblica e atualizar Help/controle; não tocar nas partes funcionais fora do escopo acima.

---

# RETOMADA ATUAL — Lyravoxen: projeção automática e metadados de Pedidos (30/11/2026)

## Objetivo ativo
Fazer qualquer vídeo tocar com a sincronização salva, sem exigir preparação prévia pela aba Pedidos/Próxima música, e distinguir título/intérprete de quem enviou o pedido.

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Commit de código:** `3b42a5480ebb4988d2f1bd65a96019a8e958177c`  
**HEAD validado pela CI #1335:** `52c0264435a2bb6a9dda315d75a89f73f39d9fb1`  
**Backup anterior às alterações:** `backup/pre-auto-sync-requests-metadata-2026-11-30-3a41b18`  
**Histórico detalhado:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Alterações concluídas
- Carregamento direto consulta o vídeo mesmo sem preparação prévia e tenta encontrar uma única ficha já sincronizada por título/intérprete.
- Reutiliza cues temporizados por snapshot da reprodução atual; a ficha de origem permanece intacta.
- Correspondências ambíguas não projetam uma letra possivelmente errada.
- Pedidos separa intérprete (`Artist`) do grupo/remetente (`Group`), preserva o título original (`SubmittedName`) e mostra “TÍTULO INFORMADO” quando difere do título identificado.
- Identificação pelo oEmbed é cacheada por VideoId; intérpretes conhecidos são copiados antes do await para evitar enumerar coleções da UI em continuação assíncrona.
- Limpeza de títulos remove playback, legendado, ao vivo, parênteses e indicações de tom abaixo/acima/alto/baixo.
- Estados hover, pressionado, foco e desabilitado dos botões mantêm rótulos legíveis.

## CI #1335 — SUCCESS
- [Execução Windows build #1335](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243) — os dois jobs concluíram com sucesso.
- Testes incluíram continuidade, offline media, C# static, formulário, controle remoto Playwright (153 ok/0 falhas), Rust, WPF, timeline e empacotamento.
- Portable: [ID 15407832576](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407832576).
- Windows x64: [ID 15408563395](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15408563395).
- Instalador: [ID 15407344339](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407344339).

## Validação física pendente
- [ ] Abrir portable/instalador no computador afetado.
- [ ] Iniciar diretamente uma faixa com sincronização salva sem preparar em Pedidos e conferir projeção automática.
- [ ] Testar gravação diferente da mesma música com ficha única salva e caso ambíguo.
- [ ] Conferir título, intérprete, pedido por e título original em Pedidos.
- [ ] Verificar leitura dos rótulos dos botões pressionados/desabilitados.
- [ ] Confirmar apresentação no telão e integração real com Holyrics.

A CI confirma testes e empacotamento, não o comportamento físico do player/projetor.


## Nova etapa — desmarcar sincronização salva incorreta (30/11/2026)
- Pedido confirmado: link direto e preparação Próxima/Pedidos funcionaram; adicionar apenas opção para suspender uma letra salva incorreta e buscar outra, sem alterar o restante.
- Backups: `backup/pre-live-saved-lyrics-optout-2026-11-30-cb8fd9c` e `backup/pre-saved-sync-optout-hotfix-2026-11-30-a8c9e0d`.
- CheckBox “Usar sincronização salva” marcado por padrão quando há tempos. Desmarcar suspende os cues só na sessão atual, limpa projeção própria/Holyrics, permite buscar outra versão e não modifica o cadastro original. Marcar novamente restaura a cópia dos tempos em memória. Resultado de catálogo só substitui após “Salvar cadastro”.
- Rascunho pendente impede reativar a sincronização até salvar/cancelar, preservando a edição.
- CI #1337 aprovou a opção de desmarcar; o hotfix de busca posterior está em validação pela #1338. Teste físico: desmarcar, buscar/usar outra, restaurar a anterior e conferir que a ficha original continua preservada.

## CI #1337 — SUCCESS
- [Execução Windows build #1337](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370), commit `a8c9e0d382805f9df045c3a88e8d13a768a6390b`: ambos os jobs aprovados.
- Portable: [ID 15409959625](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15409959625).
- Windows x64: [ID 15412351109](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412351109).
- Instalador: [ID 15412570454](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412570454).
- Ajuda recebeu a instrução para desmarcar, pesquisar outra versão e restaurar a sincronização original.
- Hotfix posterior: permitir pesquisa quando a ficha rejeitada também contém texto completo e evitar rascunho automático de intérprete antes da escolha. Aguardar CI #1338.

## Próxima ação
Validar a CI #1338 e testar no PC: desmarcar uma sincronização incorreta, pesquisar/aplicar outra versão, restaurar a anterior e confirmar que a ficha original permanece intacta. Não modificar os fluxos de reprodução aprovados e não mesclar em `main` antes dos testes.


## 30/11/2026 — Nova etapa autorizada: espaço da Bíblia, prefixo inválido e histórico funcional
- **Pedido do usuário:** retirar a barra superior alta da Central Bíblica e ampliar o mosaico dos livros até o topo; mover a escolha de versão para ficar somente acima da área de leitura dos versículos; remover o botão/controles visíveis “Segure para falar”, que não funcionam; corrigir busca por abreviações para limpar automaticamente um prefixo sem correspondência e permitir nova digitação; tornar Histórico realmente visível, gravar as referências recentes e reabri-las; finalizar a aba, atualizar Ajuda e preservar o restante do aplicativo.
- **Evidência analisada:** captura do Lyravoxen em 30/11/2026 e relatório técnico Texto colado(9).txt (gerado 18:21:41; build compilada 21:14). O relatório mostra prefixos sem correspondência permanecendo acumulados (gd, ffttru), enquanto O, OS, Ob, Rute e Filipenses geram sugestões/seleção. Também contém erros antigos WPF (BibleVerseListPanel ausente e cast de NamedObject para ItemsPanelTemplate, 17:45–17:50); no código atual ApplyBibleVerseLayout já está vazio e não busca esses recursos. O trecho mais recente do relatório mostra leitura/projeção de Gênesis funcionando; não reabrir a regressão antiga sem nova evidência.
- **Diagnóstico visual:** o seletor de versão/microfone ocupa uma barra em largura total antes dos livros. O painel Favoritos/Histórico foi colocado num TabControl dentro de uma linha fixa de 42 px, altura insuficiente para mostrar conteúdo; isso explica a impressão de que o Histórico não grava/abre referências, embora a persistência local já exista em bible-shortcuts.json.
- **Plano autorizado:** remover a barra global; colocar versão e atualização Holyrics no cabeçalho da leitura à esquerda, imediatamente acima do texto dos versículos; iniciar o mosaico dos 66 livros no topo direito; deslocar Favoritos/Histórico para uma faixa visível e navegável na coluna de leitura; aumentar a altura útil dos livros/capítulos/versículos. Ocultar a faixa de microfone e confirmação por voz e desativar o atalho F4 na Bíblia, mantendo os serviços compartilhados sem remoção ampla.
- **Busca:** aproveitar BibleReferenceParser.FindBooksByPrefix e os 66 aliases existentes. Quando o prefixo não corresponder a livro algum, limpar o campo, restaurar todos os cartões e deixar a digitação pronta para recomeçar. Preservar 1, 2 e 3 como prefixos numéricos incompletos para permitir 1 Samuel, 2 Reis, 3 João etc. Prefixos ambíguos continuam visíveis; não limpar O, E, S e outros que tenham opções.
- **Histórico:** corrigir o espaço de apresentação das abas, exibir as referências recentes numa faixa com rolagem horizontal, persistir gravação com escrita atômica, e registrar também após projeção bem-sucedida. Duplo clique deve reabrir a referência sem projetar automaticamente. Favoritos permanecem separados e funcionais.
- **Ajuda:** atualizar a página Bíblia com posição do seletor, regra de limpeza automática, histórico/favoritos e remoção da voz por botão/F4. Não alterar o contrato do Controle remoto; revisar se há ação equivalente necessária antes de encerrar.
- **Proteção:** branch de trabalho feature/lyrics-structure-fast-sync; HEAD de partida d1fb3e037731a4b76917a18845aafdb376e9f2eb; backup integral criado antes do código em backup/pre-bible-layout-history-search-2026-11-30-d1fb3e0. Não mesclar em main.
- **Arquivos planejados:** MainWindow.xaml (somente BibleWorkspaceTab), MainWindow.QuickBible.cs, MainWindow.xaml.cs (somente persistência/registro da Bíblia e projeção), MainWindow.Voice.cs/handler global apenas para desativar F4 sem apagar serviço, MainWindow.Help.cs, testes de regressão e documentação de continuidade. Controle móvel somente se a revisão comprovar que a mesma experiência precisa ser atualizada.
- **Critério de aceite:** build WPF; O e E mostram opções; OS→Oseias, Ob→Obadias; prefixo inválido limpa o campo; 1 permite completar livro numerado; histórico mostra as últimas referências, persiste após reiniciar e duplo clique reabre; fonte Holyrics continua selecionável e projetando; nenhuma aba não relacionada é alterada. Teste manual no Holyrics ainda é obrigatório.

## Etapa atual — implementação pendente
Aguardar o commit de código e a CI. Não afirmar que a busca, layout ou histórico estão corrigidos até compilar e validar os testes.


## 30/11/2026 — Implementação da etapa de layout, busca e histórico enviada à CI
- Commits de implementação: 1b7045c81f480265dcb52ba03deab902d3b95d1c (layout, histórico, limpeza de prefixo, Ajuda, testes); 461b418683c770f899e65162b059c3792abab9ef e 942ccf0aa64abbbeb2da2cf36471f25674a9a79f (preservação e identificação de prefixos numéricos 1/2/3 no parser).
- XAML: a barra superior de versão/microfone foi removida da área global. Seletor de versão e atualização Holyrics estão agora no cabeçalho do painel de leitura, imediatamente acima dos versículos. Mosaico dos livros inicia no topo da área direita. Favoritos/Histórico foram movidos para faixa visível no painel esquerdo, com altura útil e rolagem horizontal. Capítulos e versículos ficam abaixo dos livros.
- Voz: botão/medidor/seletor de microfone e painel de confirmação foram retirados da interface visível, mantendo os elementos internos colapsados para não quebrar referências existentes; o atalho F4 deixou de iniciar captura na Bíblia. Serviço de voz compartilhado não foi removido.
- Pesquisa: prefixo sem correspondência limpa o campo, restaura os 66 livros e mantém foco pronto para nova tentativa. Prefixos ambíguos continuam aparecendo. Parser agora retorna sugestões quando a digitação contém somente 1, 2 ou 3, permitindo completar livros numerados.
- Histórico: gravação de favoritos/histórico passou a usar arquivo temporário + substituição atômica; referências projetadas com sucesso também são registradas. A reabertura por duplo clique continua sem projetar automaticamente.
- Ajuda Bíblia revisada com a nova posição do seletor, pesquisa que se limpa quando não encontra livro, rolagem de Favoritos/Histórico e remoção da opção de voz.
- Controle móvel: não alterado nesta etapa porque sua Bíblia é um campo de referência com datalist e comandos próprios, sem a barra visual/grade/favoritos/histórico do desktop; os comandos e sugestões existentes permanecem intactos.
- Testes adicionados: prefixos ambíguos O, abreviações OS/Ob e prefixos numéricos 1/2/3; verificações estáticas para layout, limpeza de busca, persistência atômica e histórico após projeção.
- **Status:** implementação enviada à CI; ainda não declarar aprovada. Aguardar Help coverage, C# static, parser/timeline, build Windows/WPF e os três artefatos. Teste manual de persistência após reiniciar e projeção Holyrics continua pendente.

## Próxima ação
Validar a CI da implementação acima; corrigir somente falhas demonstradas pelo log. Depois baixar o Portable aprovado e testar no PC: prefixo errado limpa, livros 1/2/3, faixa Histórico/Favoritos visível, persistência após reiniciar, reabertura por duplo clique, seletor de versão e projeção no Holyrics.

## 30/11/2026 — CI #1366 SUCCESS: Central Bíblica compactada e Histórico revisado
- [Windows build #1366](https://github.com/jabesguitar/Lyravoxen/actions/runs/46518075857), HEAD 13ab39b4e4ac0888b8f5c2ceea203711c9e39ce5: SUCCESS nos dois jobs (cloud-worker-tests e build).
- Job cloud-worker-tests aprovou protocolo de continuidade, testes do serviço offline, cobertura da Ajuda, verificações estáticas C#, Worker Cloudflare, formulário público e controle remoto móvel.
- Job build aprovou Restore, engine nativa, publicação WPF Windows x64, teste de timeline, Portable ZIP, upload dos artefatos, instalador e upload do instalador.
- Artefatos disponíveis até 28/02/2027:
  - Lyravoxen-Windows-x64-portable — ID 15426705703 (86.745.280 bytes).
  - Lyravoxen-Windows-x64 — ID 15426406372 (86.750.487 bytes).
  - Lyravoxen-Installer-Windows-x64 — ID 15425464615 (61.863.928 bytes).
- Comparação com o HEAD anterior d1fb3e0: alterações limitadas a MainWindow.xaml (BibleWorkspaceTab), MainWindow.QuickBible.cs, parser bíblico, persistência/projeção da Bíblia em MainWindow.xaml.cs, desativação do F4 em MainWindow.Voice.cs, Ajuda, testes estáticos/timeline e os três registros de continuidade. Nenhuma alteração em player, letras, Pedidos, biblioteca offline ou comandos do Controle remoto.
- Backup de segurança preservado: backup/pre-bible-layout-history-search-2026-11-30-d1fb3e0.
- Limite da validação: CI e build aprovadas; ainda é necessário teste manual no PC com o Holyrics aberto e reiniciar o Lyravoxen para confirmar visualização e persistência real do Histórico. Não marcar teste físico como concluído.

## Próxima ação
Baixar o Portable da execução #1366, fechar a versão atual, extrair/substituir e testar: livros no topo, seletor acima da leitura, digitação de prefixo inválido e recuperação, prefixos 1/2/3, Histórico/Favoritos, fechar e reabrir para confirmar persistência, duplo clique para recuperar sem projetar e projeção real no Holyrics. Enviar novo relatório se algum ponto falhar.

## 30/11/2026 — Correção adicional: janelas rápidas do Holyrics acumuladas
- **Evidência do usuário:** captura mostra seis ou mais janelas independentes com título “Apresentação Rápida” abertas simultaneamente após navegar entre versículos. Isso confirma que a API estava criando popups sem encerrar os anteriores.
- **Causa no código:** `HolyricsClient.ShowBibleVerseAsync` enviava `ShowVerse` com `quick_presentation=true` a cada mudança, sem consultar/encerrar a apresentação rápida ativa.
- **Base oficial da API:** `ShowVerse.quick_presentation=true` abre popup; `GetCurrentQuickPresentation` informa a apresentação rápida atual; `CloseCurrentQuickPresentation` encerra-a. Referência: https://github.com/holyrics/API-Server/blob/main/README.md (seção ShowVerse e Quick Presentation).
- **Correção implementada:** serializar chamadas bíblicas com SemaphoreSlim; antes de cada novo ShowVerse, consultar o popup atual e fechar sucessivamente os popups encontrados (máximo 24, com limite de segurança); só então abrir a referência atual. A apresentação principal do Holyrics não é encerrada.
- **Compatibilidade:** se o token antigo não permitir GetCurrentQuickPresentation, fecha ao menos a janela rápida atual, registra aviso e mantém projeção disponível. Recomenda-se habilitar também GetCurrentQuickPresentation no token para drenar janelas acumuladas; CloseCurrentQuickPresentation já era exigida.
- **Ajuda:** documentada a prevenção e as permissões do token. Teste estático incluído para serialização, consulta, fechamento, limite de segurança e Ajuda.
- **Backup:** `backup/pre-holyrics-quick-presentation-cleanup-2026-11-30-09e44bf` (HEAD anterior `09e44bf6fcccedab7b73ddf1aac26b0b55773b67`).
- **Status:** commit de código enviado; aguardar CI #1367 ou superior. Não afirmar correção aprovada antes do build. Teste manual com Holyrics aberto deve navegar por pelo menos 20 versículos e confirmar que a barra de tarefas mantém no máximo uma janela rápida.

## Próxima ação
Validar a CI da limpeza de apresentações rápidas. Depois, com o Holyrics aberto, navegar por 20 ou mais versículos e conferir que não surgem popups acumulados; confirmar que a apresentação principal do culto é preservada. Se o diagnóstico mostrar GetCurrentQuickPresentation negada, habilitar essa permissão no token do API Server Local.

## 30/11/2026 — CI #1369 SUCCESS: limpeza de janelas rápidas do Holyrics
- [Windows build #1369](https://github.com/jabesguitar/Lyravoxen/actions/runs/46519737004), commit `50afdbda39bd43d33bb678e9dd5f6bff67ff3424`: SUCCESS nos jobs cloud-worker-tests e build.
- Testes automatizados aprovados: protocolo de continuidade, serviço offline, cobertura da Ajuda, C# static checks (incluindo serialização/consulta/fechamento de popups), Worker Cloudflare, formulário público, Controle remoto móvel, publicação WPF, testes de timeline, Portable ZIP e instalador.
- Artefatos da correção:
  - `Lyravoxen-Windows-x64-portable` — ID `15426741559` (86.746.529 bytes).
  - `Lyravoxen-Windows-x64` — ID `15427061337` (86.752.905 bytes).
  - `Lyravoxen-Installer-Windows-x64` — ID `15426468274` (61.872.445 bytes).
- Backup preservado antes da alteração: `backup/pre-holyrics-quick-presentation-cleanup-2026-11-30-09e44bf`.
- Permissão: para limpar toda a pilha de popups antigos, o token do Holyrics deve permitir `GetCurrentQuickPresentation` e `CloseCurrentQuickPresentation`. Se a consulta for negada, a aplicação mantém compatibilidade e fecha pelo menos o popup atual, registrando aviso. Habilitar `GetCurrentQuickPresentation` para a limpeza completa.
- **Limite da validação:** build e CI aprovadas; teste manual no PC ainda pendente. Com o Holyrics aberto, navegar por 20+ versículos, conferir que a barra de tarefas não acumula janelas e que a apresentação principal do culto permanece aberta.

## Próxima ação
Baixar o Portable da CI #1369. Se o diagnóstico do Holyrics indicar GetCurrentQuickPresentation negada, habilitar essa permissão no token do API Server Local. Testar navegação por 20 ou mais versículos e confirmar que existe no máximo uma janela rápida, que a apresentação principal permanece aberta e que o Lyravoxen continua responsivo.

## 30/11/2026 — Etapa autorizada: pesquisa por iniciais e localização rápida Livro/Capítulo/Versículo
- **Feedback do teste visual:** o usuário aprovou a distribuição atual da Central Bíblica (livros à direita, leitura à esquerda, capítulos e versículos em painéis amplos). Não redesenhar esse layout.
- **Pedido novo:** além das siglas/abreviações, aceitar iniciais e prefixos progressivos (ex.: `SAM`/`S A M` para Samuel); apresentar opções enquanto digita. Permitir iniciar digitação em qualquer área não editável da aba Bíblia, sem clicar antes na grade/campo invisível.
- **Referência de interação:** segunda captura anexada do Holyrics mostra a localização rápida em primeiro plano com os campos/etapas Livro, Capítulo e Versículo. Reproduzir esse fluxo no Lyravoxen, sem copiar a janela do Holyrics nem alterar a projeção principal: digitar livro, escolher entre opções ambíguas, digitar capítulo, digitar versículo e confirmar/projetar.
- **Escopo previsto:** `BibleReferenceParser.cs`, `MainWindow.QuickBible.cs`, roteamento de teclado em `MainWindow.xaml.cs`, overlay de localização rápida na seção `BibleWorkspaceTab` de `MainWindow.xaml`, seção Bíblia de `MainWindow.Help.cs`, testes do parser e verificações estáticas. Não alterar leitor/serviço de versões, layout base dos livros/capítulos/versículos, projeção Holyrics, histórico/favoritos, controle remoto, Ao Vivo, Estúdio, Pedidos, player ou biblioteca offline.
- **Comportamento a preservar:** digitação/filtragem nunca projeta automaticamente; somente confirmação final projeta. Escape fecha primeiro o painel de localização rápida; fora dele, conserva o comportamento atual de limpar o telão. Campos editáveis e seletor de versão mantêm a edição/seleção normal.
- **Critérios de aceite:** `SAM` retorna 1 e 2 Samuel; `S A M` e `1SM` também são reconhecidos; prefixos ambíguos ficam visíveis e selecionáveis; nomes completos e siglas existentes continuam funcionando; fluxo teclado Livro → Capítulo → Versículo projeta apenas na confirmação; digitação pode começar com foco em livros/capítulos/versículos/leitura e fundo da aba.
- **Backup antes do código:** `backup/pre-bible-quick-entry-initials-2026-11-30-7f7e716` (HEAD `7f7e7162175079951c56d6e3669fa1fcbfb9b733`).
- **Status inicial:** análise de imagens e arquivos concluída; backup criado; implementação e CI pendentes.

## Próxima ação
Implementar correspondência por iniciais e overlay de localização rápida Livro/Capítulo/Versículo com entrada global na aba Bíblia; adicionar regressões e atualizar Ajuda. Não tocar no layout base nem nos módulos fora do escopo.

## 30/11/2026 — Correção de compilação: nome de tupla no parser de iniciais
- CI #1373 (`a00f6f83271b8752caed1462b2cc67c2ecb9e0f1`) teve cloud-worker-tests SUCCESS e build FAILURE exclusivamente em `BibleReferenceParser.cs(125,40)`: `CS8126 Tuple element name 'Rest' is disallowed at any position`.
- Correção mínima commitada: renomear o elemento de tupla `Rest` para `Tail` e atualizar o acesso `split.Tail`; nenhuma mudança na lógica de pesquisa ou interface.
- Commit da correção: `6daea64cf0c8f59e560585eac2c4538edd691b66`. Nova CI ainda pendente de execução/resultado.
- Ajuda ajustada para apresentar uma única instrução de Esc: fecha o painel rápido quando aberto; fora dele, limpa o telão.
- Não baixar nem distribuir artefato da etapa anterior: a compilação #1373 falhou e não publicou Portable/instalador.

## Próxima ação
Aguardar nova CI após o commit `6daea64`. Se a compilação passar, baixar o Portable e testar `SAM`/`S A M`, escolha entre 1 e 2 Samuel com setas, capítulo, versículo e confirmação; verificar que a digitação começa com foco em diferentes áreas da aba Bíblia e que o layout aprovado não mudou.

## 30/11/2026 — Regressão de busca Jo/Jó identificada e corrigida
- CI #1375 confirmou que a correção da tupla compilou e que os testes de `SAM`, `S A M`, `1SM` e `1 S M` passaram. O teste de timeline encontrou uma regressão: o prefixo sem acento `Jo` retornava Jó em vez de João.
- Causa: a nova comparação de chaves normalizadas considerou `Jó` e `Jo` equivalentes antes de respeitar a abreviação convencional `Jo` = João.
- Correção: tratar explicitamente `Jo` como João e `Jó` (com acento) como Jó, com duas regressões diretas no parser. O restante da busca por iniciais permanece inalterado.
- Próxima validação: CI #1376 ou posterior deve aprovar a suíte completa, publicação Windows e empacotamento. A CI #1375 não publicou artefatos devido à regressão.

## Próxima ação
Aguardar CI após a correção Jo/Jó. Se a suíte completa e o build Windows passarem, baixar o Portable e testar a localização rápida no PC, sem alterar o layout base aprovado.

## 30/11/2026 — CI #1376 SUCCESS: pesquisa por iniciais e localização rápida Livro/Capítulo/Versículo
- [Windows build #1376](https://github.com/jabesguitar/Lyravoxen/actions/runs/46526575060), commit `d5b5f4e83e93d7a9e9dc1af77ab9ff4ec8045558`: SUCCESS nos dois jobs (`cloud-worker-tests` e `build`).
- `cloud-worker-tests`: protocolo de continuidade, serviço offline, Help coverage, C# static checks, Worker Cloudflare, formulário público e controle remoto móvel aprovados.
- `build`: Restore, engine nativa, publicação WPF Windows x64, testes de timeline/parser, Portable ZIP, pacote Windows e instalador aprovados.
- Regressões aprovadas: `SAM` e `S A M` exibem 1/2 Samuel; `1SM` e `1 S M` identificam 1 Samuel; `1SM 2:4` é reconhecida; `Jo` permanece João e `Jó` permanece Jó; abreviações e referências existentes continuam funcionando.
- Artefatos Windows disponíveis até 28/02/2027:
  - `Lyravoxen-Windows-x64-portable` — ID `15429283707` (86.753.361 bytes).
  - `Lyravoxen-Windows-x64` — ID `15429612835` (86.758.904 bytes).
  - `Lyravoxen-Installer-Windows-x64` — ID `15430157779` (61.877.139 bytes).
- Ajuda atualizada com painel rápido, iniciais, sequência de entrada e atalhos. Controle remoto não alterado porque o contrato móvel existente não precisou de mudanças.
- Layout base aprovado preservado: mosaico dos livros, painel amplo de capítulos/versículos e leitura não foram redesenhados. Overlay é uma camada temporária em primeiro plano; a entrada de teclado fica restrita à aba Bíblia e a áreas não editáveis.
- Backup pré-código: `backup/pre-bible-quick-entry-initials-2026-11-30-7f7e716`.
- **Validação manual ainda pendente:** no Portable, clicar em diferentes áreas da aba Bíblia e digitar; testar `SAM`, `S A M`, escolher 1/2 Samuel com ↑/↓; Enter para livro, capítulo e versículo; confirmar que a projeção ocorre somente no último Enter e que Escape fecha o painel. Confirmar também que outras abas e campos editáveis continuam normais.

## Próxima ação
Baixar o Portable da CI #1376 e executar o teste manual descrito acima. Não redesenhar a Central Bíblica nem alterar módulos que já estão funcionando. Após a confirmação visual e funcional, fechar esta etapa.

## 30/11/2026 — Correção fechada: janelas rápidas acumuladas e projeção com um clique
- **Evidência visual:** captura enviada mostra várias janelas 'Apresentação Rápida' do Holyrics simultâneas na barra de tarefas; a janela principal do Holyrics permanece aberta.
- **Causa no código anterior:** a limpeza dependia da API `GetCurrentQuickPresentation`/`CloseCurrentQuickPresentation`; quando a API/token não listava todos os popups, janelas anteriores permaneciam. `ShowVerse(quick_presentation=true)` cria nova janela a cada referência.
- **Correção commitada:** `25322306737d0c616d87ccb35f8d0cb702a3b1be`. `NativeWindows` enumera janelas visíveis e envia `WM_CLOSE` apenas às que têm título 'Apresentação Rápida' ou 'Quick Presentation'; a janela principal não é alvo. `HolyricsClient` combina API + limpeza nativa, espera e verifica as janelas restantes antes de abrir outra apresentação. Se persistirem, bloqueia a nova abertura para evitar acumular popups.
- **Projeção com um clique:** clique único em versículo na grade ou no texto de leitura seleciona e projeta automaticamente após 110 ms de estabilização. Eventos rápidos de seleção são agrupados; apenas o estado final é enviado. Seleções programáticas durante carregamento continuam protegidas por `_bibleUiUpdating`.
- **Duplo clique removido:** removidos handler e vínculo XAML de `BibleVersesList_MouseDoubleClick`. Enter continua como alternativa.
- **Ajuda atualizada:** documenta um clique = selecionar/projetar e limpeza das janelas rápidas pelo Windows + API.
- **Layout visual:** manter exatamente a distribuição aprovada da Central Bíblica.
- **Backup pré-alteração:** `backup/bible-single-click-window-cleanup-2026-11-30-0894e07`.
- **CI:** pendente após commit `2532230`; teste manual pendente.

## Próxima ação
Aguardar CI após `2532230`. Se passar, baixar o Portable e validar: clicar uma vez num versículo deve projetar; clicar noutro deve atualizar a mesma apresentação rápida, sem acumular janelas; a janela principal do Holyrics deve continuar aberta. Não redesenhar o layout.

## 30/11/2026 — Ajustes do verificador CI após a correção de um clique
- A CI #1379 encontrou apenas duas verificações estáticas desatualizadas: o XAML ainda tinha um vínculo de duplo clique duplicado (removido por completo) e a Ajuda precisava citar nominalmente `GetCurrentQuickPresentation`/`CloseCurrentQuickPresentation` para documentar o fluxo API + limpeza nativa.
- Correção: remover todas as ocorrências restantes do vínculo antigo no XAML e manter os nomes das duas ações API na explicação da Ajuda.
- Nenhuma alteração adicional na lógica funcional da projeção ou na limpeza de janelas.
## 30/11/2026 — CI #1380 SUCCESS: limpeza de popups e projeção bíblica com um clique
- [Windows build #1380](https://github.com/jabesguitar/Lyravoxen/actions/runs/46528934660), commit `3003c16014578cd9d4688cf054df2f9629a26688`: SUCCESS nos jobs `cloud-worker-tests` e `build`.
- `cloud-worker-tests`: todos os testes de serviços offline, cobertura da Ajuda, verificações C# estáticas, Workers/formulário e controle remoto aprovados.
- `build`: publicação Windows x64, testes de timeline/parser, Portable ZIP, pacote e instalador aprovados.
- Artefatos finais da CI #1380: Portable `15431210840` (86.754.668 bytes); Windows x64 `15430489873` (86.760.174 bytes); instalador `15431765872` (61.873.927 bytes).
- Mudanças entregues: limpeza combinada pela API do Holyrics e `WM_CLOSE` nativo de todas as janelas visíveis com título 'Apresentação Rápida'/'Quick Presentation'; verificação de janelas restantes antes de abrir a próxima; projeção imediata com clique único em versículo na grade ou no painel de leitura; remoção do vínculo de duplo clique; debounce de 110 ms para enviar apenas a seleção final.
- O CI #1379 falhou apenas em duas verificações estáticas desatualizadas; corrigidas no commit `3003c16`. A CI #1380 confirmou a suíte completa.
- **Teste manual ainda pendente:** usuário deve abrir o Portable, selecionar um versículo com um clique e verificar projeção imediata; selecionar outro e confirmar que o popup anterior fecha e apenas a janela atual permanece. Confirmar que a janela principal do Holyrics permanece aberta. Não redesenhar o layout aprovado.
- Backup pré-correção: `backup/bible-single-click-window-cleanup-2026-11-30-0894e07`.

## Próxima ação
Baixar o Portable da CI #1380 e validar manualmente projeção de um clique e ausência de janelas rápidas acumuladas. Se o teste passar, encerrar a etapa. Não alterar o layout aprovado.


## 30/11/2026 — Ajuste aprovado em análise: localização bíblica sem Enter entre Livro e Capítulo
- Base confirmada: branch `feature/lyrics-structure-fast-sync`, HEAD `ae14e0e66889aa30033e47de5edbb9088157f0e6`; o commit/CI #1381 é documental e a última compilação de código aprovada segue sendo a #1380 (`3003c16`).
- Evidência do usuário: a janela LOCALIZAÇÃO RÁPIDA mostra `Gênesis 10:1` e informa versículo inválido. A tela anterior da Central Bíblica deve continuar mostrando o mosaico dos 66 livros e as grades de capítulos/versículos; não redesenhar a distribuição.
- Diagnóstico no código: o fluxo atual exige Enter para confirmar Livro e novamente para Capítulo. A validação final consulta apenas `BibleVersesList.Items`, que é alimentada assincronamente pelo catálogo local; isso pode recusar um número válido enquanto a prévia local ainda carrega, mesmo quando a saída selecionada é o Holyrics.
- Próxima implementação: resultado único de livro seleciona automaticamente e avança para Capítulo após breve pausa de digitação; resultados ambíguos (ex.: 1/2 Samuel) continuam visíveis e exigem ↑/↓ + Enter; o número do Capítulo avança automaticamente para Versículo após breve pausa; Versículo mantém Enter como confirmação final da projeção. Backspace e Esc permanecem disponíveis.
- Ao usar uma versão Holyrics, a aplicação não deve rejeitar a referência por falta/atraso da lista local: a validação final cabe à API/versão Holyrics. Em fonte local, manter validação exata pelo número de versículos efetivamente carregado e aguardar a tarefa de catálogo quando necessário.
- Escopo: `MainWindow.QuickBible.cs`, atribuição/espera da tarefa de carregamento bíblico em `MainWindow.xaml.cs`, texto de Ajuda Bíblia e verificações em `tests/csharp_lint.py`. Não modificar o layout aprovado, projeção de um clique, limpeza dos popups do Holyrics, parser de 66 livros, Controle remoto ou qualquer outra aba.
- Backup criado antes do código: `backup/pre-bible-quick-entry-autoadvance-2026-11-30-ae14e0e` (base `ae14e0e`).
- Estado no registro: análise concluída; documentação pré-implementação registrada; código e CI ainda pendentes. Não declarar concluído antes de CI completa e teste manual.


## 30/11/2026 — IMPLEMENTAÇÃO CONCLUÍDA: localização bíblica automática Livro → Capítulo → Versículo
- **Solicitação do usuário:** ao abrir a aba Bíblia, manter a composição atual com os 66 livros, capítulos e versículos disponíveis; operar a localização rápida sem selecionar cada campo com o mouse. Livro único deve ser escolhido automaticamente; capítulo digitado deve levar automaticamente ao versículo; livros ambíguos precisam continuar oferecendo escolha segura.
- **Diagnóstico confirmado:** o fluxo anterior exigia Enter para confirmar Livro e Capítulo. Na etapa Versículo, a validação consultava somente `BibleVersesList.Items`, uma lista alimentada assincronamente pela prévia local. Quando a saída era o Holyrics e a prévia local ainda não estava carregada (ou tinha contagem/edição diferente), um versículo que existia no Holyrics podia ser recusado. Esse era o caminho que podia produzir a mensagem da captura `Gênesis 10:1` inválido.
- **Implementação no código:**
  - `src/Lyravoxen.Desktop/MainWindow.QuickBible.cs` — commit `7dd81365bb3d7215cea2cda079b9d9fe1ae44b6d`: avanço automático após pausa de 450 ms; livro com resultado único é selecionado e passa a Capítulo; resultados múltiplos mantêm as setas ↑/↓ e Enter para escolha; capítulo numérico válido passa a Versículo; Enter final confirma a referência e projeta. Enter/Tab continuam como avanço imediato opcional. Backspace corrige e Esc fecha. O temporizador é cancelado quando a digitação continua, evitando avançar com prefixo incompleto.
  - `src/Lyravoxen.Desktop/MainWindow.xaml.cs` — commit `7c32640848225653c3e7dd4184e1cefdc86165cb`: a tarefa de carregamento do catálogo local passa a ser guardada para que a entrada pela versão local possa aguardá-la.
  - `src/Lyravoxen.Desktop/MainWindow.Help.cs` — commit `10ce53fe9911909e18249fbbe504277c1d889b54`: Ajuda atualizada para explicar livro único automático, ambiguidades, capítulo automático e confirmação final.
  - `src/Lyravoxen.Desktop/MainWindow.xaml` — commit `408ae0149efdba94a6d051e94f25e76187513f8e`: texto de orientação do painel alinhado ao novo fluxo.
  - `tests/csharp_lint.py` — commit `842f9b76d16559aa596f34932dccc58d099f33ed`: verificações para avanço automático, prontidão do catálogo local e validação independente da saída Holyrics.
- **Validação por fonte:** quando uma versão Holyrics está selecionada, a contagem da prévia local não bloqueia a projeção; a versão selecionada no Holyrics valida o versículo. Quando uma versão local está selecionada, o aplicativo aguarda o catálogo e confere o número real de versículos carregados.
- **Preservação do que já funcionava:** layout da Central Bíblica não foi redesenhado; os livros/capítulos e a abertura padrão em Gênesis 1 foram mantidos; parser de 66 livros, abreviações/iniciais, favoritos/histórico, projeção por clique único e limpeza das janelas rápidas do Holyrics não foram alterados por esta etapa. Outras abas e o Controle remoto não foram modificados; não houve necessidade de atualizar sua versão.
- **Backup anterior ao código:** branch `backup/pre-bible-quick-entry-autoadvance-2026-11-30-ae14e0e`, baseada no commit `ae14e0e66889aa30033e47de5edbb9088157f0e6`.
- **CI #1389 — SUCCESS nos dois jobs:** [execução 46561656199](https://github.com/jabesguitar/Lyravoxen/actions/runs/46561656199), commit `842f9b76d16559aa596f34932dccc58d099f33ed`. `cloud-worker-tests` e `build` concluíram com sucesso. Foram aprovados continuidade, serviço offline, cobertura da Ajuda, verificações C# estáticas, Worker, formulário público, página do Controle móvel, publicação Windows, mecanismo nativo, teste de timeline e geração dos pacotes.
- **Artefatos da CI #1389 (não usar os arquivos antigos da #1380):**
  - Portable ZIP — ID `15446265917`, 86.756.054 bytes.
  - Windows x64 — ID `15445738200`, 86.761.661 bytes.
  - Instalador — ID `15446965056`, 61.879.472 bytes.
  - Download: abra [a execução #1389](https://github.com/jabesguitar/Lyravoxen/actions/runs/46561656199) e, em Artifacts, selecione `Lyravoxen-Windows-x64-portable` para o Portable.
- **Teste manual ainda pendente no computador do usuário:** abrir o Portable da #1389 com o Holyrics ativo; na aba Bíblia digitar `Gn` ou `Gênesis`, aguardar a seleção única e conferir o foco lógico em Capítulo; digitar `10`, aguardar Versículo; digitar `1` e pressionar Enter uma vez para projetar Gênesis 10:1. Conferir que não aparece mais a falsa mensagem de versículo inválido. Testar também `SAM`/`S A M` com ↑/↓ e Enter, `1SM`, Backspace, Esc e uma fonte local. A confirmação real de projeção com a instalação/licença do Holyrics depende desse teste manual.
- **Estado atual:** implementação e CI concluídas; aguardando somente validação prática do usuário no Portable. Não reabrir o layout nem alterar outros módulos sem evidência de falha.

## Próxima ação
Testar o Portable da CI #1389 com o Holyrics aberto usando primeiro `Gênesis 10:1`, depois os casos ambíguos `SAM` e `S A M`. Registrar o resultado observado antes de qualquer nova alteração.


## 01/12/2026 — NOVA ETAPA PLANEJADA: telas exclusivas Favoritos/Histórico e acabamento visual do Cadastro de Letras
- **Base verificada:** branch `feature/lyrics-structure-fast-sync`, HEAD antes da etapa `90c0145cabd6f729d9fea5ee8c66312ca7899b42`. Última etapa de código é a localização rápida Livro → Capítulo → Versículo; CI #1389 passou e os artefatos daquela compilação não incluem as mudanças visuais desta etapa.
- **Backup criado antes de qualquer alteração de código:** `backup/bible-shortcuts-lyrics-layout-2026-12-01-90c0145`, apontando para `90c0145cabd6f729d9fea5ee8c66312ca7899b42`.
- **Solicitação atual — Bíblia:** Favoritos e Histórico deixam de ser duas listas horizontais pequenas dentro da área de leitura. Devem abrir como duas visualizações exclusivas, ocupando toda a área de trabalho da aba Bíblia, com ação clara de voltar à Central Bíblica. Selecionar uma referência deve reutilizar a navegação já existente e não alterar parser, fonte, seleção de livro/capítulo/versículo, projeção nem persistência.
- **Solicitação atual — Cadastro de Letras:** somente reorganização XAML/layout. Compactar cabeçalho de metadados; dar à grade de blocos a altura restante da aba; manter painel direito com prévia e ferramentas/tabs Letra, Buscar e Sincronizar; mover Cancelar edição/Salvar cadastro para a base do painel direito; remover a barra inferior larga. Corrigir o estilo de seleção/hover/foco de `SubTabItemStyle` no modo escuro para usar azul/ciano claro legível, sem texto branco sobre fundo branco.
- **Restrições obrigatórias:** não alterar lógica C#, eventos de busca, importação, geração de blocos, sincronização, atalhos, projeção, salvamento, rascunhos, biblioteca, integração Holyrics ou Controle remoto. Preservar nomes de controles e handlers. Não atualizar versão do Controle; não é escopo desta etapa. Ajuda só será atualizada se a navegação das novas telas exigir orientação.
- **Estado:** plano e backup registrados; implementação, testes estáticos, CI e nova compilação Windows ainda pendentes. Não declarar concluído até CI completa e teste visual/manual.

## Próxima ação
Implementar as duas mudanças exclusivamente na composição visual da aba Bíblia e do Cadastro de Letras, mantendo os controles existentes e seus eventos. Adicionar regressões estáticas para exigir as visualizações exclusivas e garantir que o fluxo funcional do Cadastro permaneça intacto.


## 01/12/2026 — IMPLEMENTAÇÃO VISUAL ENTREGUE À CI: Favoritos/Histórico exclusivos e Cadastro de Letras ampliado
- **Base/backup:** branch `feature/lyrics-structure-fast-sync`; backup pré-alteração `backup/bible-shortcuts-lyrics-layout-2026-12-01-90c0145` (HEAD `90c0145cabd6f729d9fea5ee8c66312ca7899b42`).
- **Bíblia — código:** `MainWindow.xaml` commit `97070a623e722674e175fe62ec53f158fecf029b`; `MainWindow.xaml.cs` commit `4345d7e4778dd7f84893e0032eef5e4ee79312e7`.
  - Os botões Favoritos e Histórico abrem uma tela ampla sobre a área principal da Central Bíblica, ocultando visualmente os painéis de livros/capítulos/versículos. A tela tem abas Favoritos/Histórico e botão Voltar à Bíblia.
  - Os nomes `BibleFavoritesList` e `BibleHistoryList`, a persistência JSON, o evento existente `BibleShortcutList_MouseDoubleClick` e a chamada `LocateBibleReferenceAsync(project: false)` foram preservados. A seleção no histórico/favoritos localiza a referência sem disparar projeção automática.
- **Cadastro de Letras — apenas XAML:** cabeçalho de metadados compactado; removido o rodapé externo largo para a grade de blocos usar a altura restante; estado do rascunho e ações Cancelar/Salvar foram movidos para a base do painel direito, abaixo das ferramentas e prévia. Busca, geração, cartões, sincronização, projeção, salvamento e atalhos C# não foram alterados.
- **Tema:** estilo selecionado/hover das abas internas ajustado para azul/ciano claro (`#8DEBFF`, fundo azul) no modo escuro, evitando branco sobre branco.
- **Verificações adicionadas:** `tests/csharp_lint.py`, commit `9767081c79a29fcbc8f6b98a01580da60c0a552a`, exige os eventos da visualização exclusiva, preservação dos controles de salvar/cancelar e cor de seleção clara.
- **Escopo preservado:** não houve alteração em Controle remoto, versão do Controle, motores de letra, sincronização, projeção, biblioteca ou integração Holyrics. Ajuda não foi alterada porque os botões e o retorno são autoexplicativos; pode ser atualizada se o teste revelar necessidade.
- **Histórico de edição:** uma tentativa intermediária de edição do XAML produziu um arquivo truncado; ela foi imediatamente revertida usando a cópia integral do backup, antes da aplicação final. O arquivo atual voltou ao tamanho íntegro (~98 KB) e os contadores estruturais de Grid/TabControl/TabItem/StackPanel estão equilibrados. A compilação/CI é a validação definitiva restante.
- **CI:** commit de código/lint `9767081c79a29fcbc8f6b98a01580da60c0a552a`; execução associada [#1397](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565039902), inicialmente em fila. Execuções intermediárias #1392–#1396 foram canceladas/substituídas durante a sequência de commits; não usar artefatos dessas execuções como versão final.
- **Estado:** alterações enviadas, aguardando CI completa e validação visual no Portable novo. Não declarar concluído até build Windows e teste manual das duas áreas.

## Próxima ação
Acompanhar a CI #1397. Se passar, baixar o Portable recém-gerado e testar: (1) Favoritos e Histórico ocupam a área toda e retornam à Bíblia; (2) duplo clique em referência localiza sem projetar automaticamente; (3) Cadastro de Letras mantém busca, blocos, prévia, salvar/cancelar e sincronização; (4) abas internas ficam azul claro selecionadas no modo escuro.


### Correção da Ajuda e resultado de CI intermediária (01/12/2026)
- A CI #1398 [falhou na etapa Check Help coverage](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565044221), exclusivamente porque o novo botão `← Voltar à Bíblia` ainda não estava documentado. Os testes offline passaram; o job Windows foi corretamente ignorado pelo bloqueio de cobertura.
- Correção aplicada em `MainWindow.Help.cs`, commit `a5be84c8e661828b2b13e6eb9f4dade0dbc38bf7`: nova seção explica como abrir Favoritos/Histórico em tela ampla, localizar por duplo clique sem projetar automaticamente e retornar à Bíblia.
- Próxima CI após a atualização da Ajuda: #1400 (46565134116), estado inicial `pending`. Ainda não há Portable novo desta etapa.


### Ajustes adicionais após CI #1398 (01/12/2026)
- A Ajuda foi corrigida para documentar o botão literal `← Voltar à Bíblia` (commit `a5be84c8e661828b2b13e6eb9f4dade0dbc38bf7`), resolvendo a única falha de cobertura da CI #1398.
- O estilo `SubTabItemStyle` também recebeu gatilhos próprios para `IsSelected` e `IsMouseOver`, com texto ciano claro e fundo azul (commit `c78b864839338c86dd8cd264c44154e00efff8bc`). Isso é necessário porque o estilo explícito das abas internas não herda os gatilhos do estilo implícito global.
- Foi criada e removida uma cópia XAML em caminho incorreto durante o ajuste; o arquivo duplicado foi removido no commit `deebc319dbb79de37d9f1db711d552b48c75067b`. O arquivo correto permanece `src/Lyravoxen.Desktop/MainWindow.xaml`.
- CI mais recente para o XAML corrigido: [#1404](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565238020), commit `c78b864839338c86dd8cd264c44154e00efff8bc`, em execução. Não baixar nem testar artefatos de runs anteriores cancelados.


### Comportamento final da seleção de Favoritos/Histórico
- Ao dar duplo clique em uma referência, o painel exclusivo agora fecha automaticamente, a Central Bíblica volta a aparecer e a referência é localizada com `LocateBibleReferenceAsync(project: false)`. A projeção continua manual/segura, sem disparo acidental. Código: commit `072102301e1eca8021e8efadda7b98e1f76054d3`.
- A Ajuda descreve o retorno automático e o botão Voltar à Bíblia: commit `5f790000438ed335294551d35f48017e2de81b1b`.
- CI #1407 (execução `46565434172`) foi iniciada para essa revisão; no momento deste registro ainda estava em execução, sem artefatos novos.


## 01/12/2026 — Revisão visual guiada pelas imagens do usuário: três sub-abas Bíblicas e editor em duas colunas
- **Pedido confirmado pelo usuário:** na Bíblia, usar sub-abas reais `Bíblia | Favoritos | Histórico` no mesmo espaço. Bíblia contém os versículos; Favoritos e Histórico substituem a área de leitura, sem faixa vazia de 84/86 px. Trocar sub-aba não pode alterar busca, livro, capítulo nem seleção. Duplo clique em referência guardada retorna à sub-aba Bíblia, localiza a referência e não projeta automaticamente.
- **Cadastro de Letras:** a coluna esquerda (área marcada em vermelho) deve ocupar toda a altura e largura disponível para a grade de blocos. A coluna direita (verde) reúne no topo título/intérprete e busca/fontes/estado; abaixo ficam as abas Projetar/Letra/Buscar/Sincronizar e prévia; no rodapé da direita ficam o aviso de rascunho e os botões Cancelar/Salvar. O rótulo redundante “CADASTRO DE LETRAS” junto aos campos foi removido. Botões compactados sem alterar seus eventos.
- **Contraste:** estilo de abas internas recebe estado selecionado azul-ciano claro (`#8DEBFF`) e fundo azul escuro, em especial Projetar/Letra/Buscar/Sincronizar no modo escuro.
- **Preservação funcional:** não alterar serviços, armazenamento JSON de Favoritos/Histórico, parser de referências, carregamento da Bíblia, projeção Holyrics, busca, geração de blocos, sincronização, atalhos, autosave, edição, catálogo, biblioteca offline ou Controle remoto. A mudança bíblica só reorganiza os três ListBoxes já existentes dentro de um único TabControl. A mudança de cadastro é XAML/layout; eventos e nomes dos controles são preservados.
- **Ajuda:** atualizada para explicar as três sub-abas e o retorno automático após duplo clique.
- **Testes estáticos:** `tests/csharp_lint.py` atualizado para exigir as três sub-abas, a leitura dentro da sub-aba Bíblia, ausência da faixa fixa vazia, retorno após seleção e contraste ciano.
- **Validação pendente:** build Windows/Portable e teste visual real. Não considerar finalizado antes da CI e do teste no Portable. Controle remoto não precisa de alteração; seus recursos não fazem parte deste ajuste.


### Preservação adicional de controle do Cadastro de Letras
- Na reorganização da coluna direita, o texto de estado `ManualSyncProgressText` foi mantido no rodapé junto de Cancelar/Salvar, pois o código de sincronização manual atualiza esse controle. Nenhum handler ou serviço de sincronização foi alterado.
- O teste estático passou a exigir que esse controle continue no XAML.


### CI e cobertura da Ajuda — correção dos rótulos após reorganização visual
- A execução #1409 [falhou apenas na cobertura da Ajuda](https://github.com/jabesguitar/Lyravoxen/actions/runs/46568231841): a interface passou a exibir o rótulo compacto `▣ Salvar · Ctrl+S` e o botão existente `☆ Favoritar`, mas a Ajuda não continha essas duas legendas literais.
- A Ajuda foi atualizada com os dois rótulos e com a explicação das três sub-abas reais `Bíblia | Favoritos | Histórico`. A falha era de documentação/coverage, não dos testes de mídia offline.
- O status de sincronização manual `ManualSyncProgressText` também foi mantido no rodapé da coluna direita, preservando todas as referências usadas pelo código existente.


## 01/12/2026 — Correção efetiva do layout no XAML (não apenas documentação)
- **Falha identificada:** a revisão anterior atualizou textos da Ajuda e registros, mas o XAML da branch ainda mantinha o TabControl de Favoritos/Histórico com Height=84 e o BibleReadingList fora dele. O editor ainda tinha cabeçalho horizontal com “CADASTRO DE LETRAS” e rodapé atravessando a tela. Portanto, a mudança visual anterior não estava implementada como o usuário pediu.
- **Correção aplicada diretamente ao arquivo que compila a janela:** `src/Lyravoxen.Desktop/MainWindow.xaml`.
- **Bíblia:** a única área de leitura agora é um TabControl chamado `BibleSubTabs`, com três abas reais: `Bíblia` (contém o BibleReadingList), `Favoritos` e `Histórico`. A faixa fixa de 84/86 px e a linha separada dos versículos foram removidas. O duplo clique em Favoritos/Histórico seleciona primeiro a aba Bíblia e localiza a referência sem projetar.
- **Cadastro de Letras:** o Grid raiz agora tem duas colunas. A esquerda preserva integralmente o painel/grade de blocos existente e ocupa toda a altura. A direita tem três linhas: metadados e busca no topo; painel de prévia/abas no centro; aviso de rascunho, estado da sincronização manual e botões originais Cancelar/Salvar no rodapé. O rótulo redundante “CADASTRO DE LETRAS” junto aos campos foi removido.
- **Contraste:** estilo das sub-abas selecionadas usa texto ciano claro `#8DEBFF` sobre azul escuro; o estilo geral de TabItem também deixa de usar texto branco no estado selecionado.
- **Preservação:** os ListBoxes existentes, bindings dos metadados, Click handlers, preview, abas internas, controles de sincronização manual, Cancelar/Salvar, serviços bíblicos, Holyrics, armazenamento e Controle remoto não foram reescritos. O ajuste é de composição visual e retorno de navegação.
- **Ajuda:** os textos de Ajuda que descrevem Bíblia/Favoritos/Histórico e salvar/favoritar permanecem alinhados com as legendas reais dos botões. O Controle remoto não requer alteração para este layout de desktop.
- **Validação obrigatória:** CI Windows precisa concluir build, pacote Portable e instalador. Só considerar a mudança entregue depois de confirmar os artefatos da execução desta revisão.


## 01/12/2026 — Estado atual após correções visuais e limite bíblico
- **Branch:** `feature/lyrics-structure-fast-sync`.
- **Base validada antes desta correção:** commit `97226c804c4729b946afa5ddfa4a522a609d3afe`; Windows build #1412, execução `46570567417`, jobs `cloud-worker-tests` e `build` com sucesso.
- **Backup:** `backup/pre-chapter-history-sidebar-2026-12-01-97226c8`, apontando para a base anterior à alteração.
- **Alterações nesta rodada:** (1) Favoritos/Histórico em cartões pequenos e responsivos, várias referências por linha; (2) capítulos rápidos limitados ao total do livro, com saturação no máximo — ex.: 1 Timóteo 100 → 6; (3) rodapé do Cadastro com aviso/status em largura total e Cancelar/Salvar minimalistas na linha inferior; (4) abas Projetar/Letra/Buscar/Sincronizar com seleção azul e texto branco; (5) Ajuda e testes de regressão estática atualizados.
- **Arquivos alterados:** `MainWindow.xaml`, `MainWindow.QuickBible.cs`, `MainWindow.Help.cs`, `tests/csharp_lint.py`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`.
- **Não alterado:** Controle remoto, bibliotecas/serviços, integração Holyrics, áudio, Ao Vivo, biblioteca offline, pedidos, persistência e lógica do editor de letras.
- **Próxima validação:** conferir CI acionada pelo commit; depois baixar somente o Portable da nova execução e verificar visualmente (a) 1 Timóteo + capítulo 100 vira 6 sem erro; (b) Histórico mostra cartões compactos em várias linhas; (c) abas internas selecionadas ficam azuis com texto branco; (d) no Cadastro, texto do rodapé não quebra em coluna estreita, Cancelar/Salvar ficam pequenos e a prévia/ações aparecem na lateral sem barra de rolagem na aba Projetar.
- **Critério de encerramento:** CI completa aprovada e teste visual no Portable. Se houver falha, corrigir somente o item comprovadamente defeituoso, sem reabrir componentes já validados.


## 01/12/2026 — Estado atual: restauração do fluxo Pedidos → Próxima → Ao Vivo
- **Branch:** `feature/lyrics-structure-fast-sync`.
- **Base:** commit `18ef2387eead02b18929655cb71f509a106e7f81`, CI #1413 SUCCESS.
- **Backup:** `backup/pre-request-auto-sync-restore-2026-12-01-18ef238`.
- **Objetivo:** pedido com sincronização salva deve tocar e projetar automaticamente; campos de título/intérprete não devem exigir edição/busca quando a sincronização está ativa.
- **Mudanças:** Pedidos injeta a prévia da ficha sincronizada (VideoId exato ou correspondência única por título/intérprete) na fila antes de tocar; o carregamento atualiza o estado do editor após carregar cues e restaura bloqueio dos campos; Ajuda e C# static checks atualizados.
- **Preservado:** ambiguidade não aplica letra, ficha-fonte não é alterada, opt-out permite suspender sincronização incorreta, sem alteração ao player/Worker/Holyrics.
- **Próxima ação:** conferir CI desta alteração e testar no Portable: (1) pedido com mesmo VideoId; (2) outra gravação com uma única ficha correspondente; (3) correspondência ambígua não deve projetar; (4) desmarcar sincronização libera a busca e mantém ficha original.
- **Critério de encerramento:** CI completa aprovada e teste real com música de Pedidos no computador/Holyrics.


## 01/12/2026 — Retomada permanente e Controle remoto
- **Arquivo de retomada:** `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` criado nesta etapa como ponto de entrada obrigatório para novas conversas e agentes.
- **Pedido do usuário:** atualizar Ajuda e Controle remoto sem alterar o que já funciona.
- **Mudanças:** preparar pedido pelo celular injeta sincronização salva inequívoca; Controle remoto informa “Sincronização salva pronta” e não solicita confirmação dessa ficha; pedidos exibem estado de sincronização antes de preparar; Ajuda do PC/celular e testes estáticos atualizados.
- **Backup:** `backup/pre-continuity-remote-help-2026-12-01-679bf7a`.
- **Não alterado intencionalmente:** protocolo/rotas do controle, PIN/QR, áudio remoto, comandos Bíblicos, Holyrics, player, biblioteca offline, Worker, formulário público e layout geral do celular.
- **CI base:** #1414 SUCCESS no commit `679bf7a` (jobs Worker e build). A nova etapa ainda precisa da própria CI.
- **Validação:** pendente de CI desta etapa e teste físico no celular/PC; não declarar pronto antes dos dois.


## 01/12/2026 — Protocolo de leitura obrigatória e estado da atualização remota
- `AGENTS.md` agora exige leitura de `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` em toda nova tarefa/agente.
- O novo MD inclui regra funcional, limites de escopo, backups, histórico temático e checklist para retomar sem recomeçar.
- Commits de implementação remota: `d8272b8f69937c16f2e551a479f0016e0a5aff52` e `4325bf1c1cafde17c0d96a04f154d2c1338c132d`.
- CI #1414 SUCCESS apenas para a base desktop anterior. CI #1416 (`46577292871`) verifica `d8272b8`; a revisão `4325bf1` requer conferir a execução subsequente.
- Próxima ação: confirmar CI mais recente, depois testar pedidos com sincronização salva no PC e celular; validar que casos ambíguos não recebem letra automaticamente.


## 01/12/2026 — Revisão do relatório do usuário
- Criado `docs/REVISAO_RELATORIO_EXECUCAO_2026-12-01.md` com achados, evidências por linha/captura, classificação (confirmado/suspeito/comportamento correto), testes pendentes e próxima ação.
- Relatório indica timeout de 8 s no Holyrics, `No presentation available` em duas ocasiões, consultas de capítulo repetidas e faixa atual sem cues sincronizadas/offline correspondente no momento do diagnóstico.
- Metadados `- Videoletra — Tua presença` suspeitos; falta URL/VideoId e título/canal originais para confirmar extração errada.
- Captura do Cadastro de letras mostra dica/ToolTip estreita; verificar com cursor fora antes de alterar layout.
- Validação bíblica de capítulo inválido está correta; prévia Almeida 1911 e saída ARC são diferenciadas no log.
- CI #1418 SUCCESS no HEAD `c77cc57dfe026043be18845a98c531752167e873`, jobs Worker e build SUCCESS; artefatos Portable, Windows x64 e instalador disponíveis.
- Nenhum código foi alterado; próximo passo é reproduzir os pontos prioritários sem tocar no que funciona.

## 01/12/2026 — Pré-registro: erro ao tocar pedido preparado e sincronização salva
- **Pedido do usuário:** após clicar em “Preparar para a próxima” em Pedidos e depois “Tocar a próxima”, o aplicativo mostra abaixo do player `Erro ao carregar o player: Index was outside the bounds of the array.`. O usuário solicita backup antes de qualquer alteração, preservação de todas as funções boas, atualização da Ajuda quando houver mudança significativa e revisão do Controle remoto somente se necessário.
- **Prioridade funcional confirmada:** quando o pedido tiver sincronização salva válida, o clique em “Tocar a próxima” deve iniciar o vídeo e a letra sincronizada em conjunto, automaticamente, sem busca, confirmação ou marcação manual. Correspondência deve ser pelo VideoId exato; se for outra gravação, somente ficha única e inequívoca por título/intérprete. Ambiguidade nunca aplica letra.
- **Checkbox:** o usuário reporta que “Usar sincronização salva” aparece desmarcado/ativo quando esperava a sincronização marcada por padrão. Deseja estado padrão marcado e uma ação explícita de conferência que permita abrir edição quando necessário, sem apagar nem modificar a ficha original. O desenho final desta segunda ação deve manter a reprodução salva segura; validar a UX atual antes de implementar.
- **Evidência:** captura do usuário `image(20261201-045451).png`, resolução 1366×768. Player mostra miniatura “Tua presença”; campos exibem intérprete `3AM` e título `3AM, Cry - Su Contacto (Videoletra)`; mensagem inferior literal `Erro ao carregar o player: Index was outside the bounds of the array.`; status superior informa letra sincronizada preparada com 69 frases, ainda pedindo “Confira e clique em Salvar cadastro”.
- **Backup criado antes do código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, apontando para `d057b0df050dd988e9fc206022a834cbd3d9b202`.
- **Auditoria inicial:** fluxo relevante em `MainWindow.Requests.cs` (`PrepareRequestAsNext`), `MainWindow.NextLyrics.cs` (`PrepareNextForRemote`/`GetPreparedLyricsPreviewForPlaybackAsync`), `MainWindow.xaml.cs` (`LoadVideoAsync`), `MainWindow.LinkLyrics.cs` (checkbox `SavedLyricsEnabledBox`) e `MainWindow.LyricsEditor.cs` (montagem de cartões). O código tenta injetar uma prévia de ficha salva ao preparar o pedido e depois copiar cues para um snapshot temporário, mas a reprodução falha durante `LoadVideoAsync` com uma exceção sem stack trace exibida.
- **Limite diagnóstico:** o catch atual em `LoadVideoAsync` mostra apenas `ex.Message`; sem stack trace não é possível atribuir com segurança o IndexOutOfRange a um método específico. Não inventar causa. Próxima implementação deverá registrar a exceção completa e a etapa exata, e isolar falha secundária de atualização do editor para que ela não impeça a abertura do player.
- **Escopo planejado (mínimo):** corrigir e testar somente preparação/tocar próxima e aplicação da ficha sincronizada; estado/UX da opção de conferência; logging/isolamento do erro durante carregamento; atualizar Ajuda e testes diretamente ligados. Controle remoto só será alterado se a auditoria mostrar que usa o mesmo caminho defeituoso ou se a mesma regra funcional precisar ser refletida no celular.
- **Proteções:** não alterar Bíblia, Holyrics, layout global, player fora do caminho necessário, biblioteca offline, formulário público, outras abas ou recursos aprovados. Não mesclar em `main`. A ficha fonte não pode ser modificada pelo snapshot de reprodução.
- **Etapa:** diagnóstico e backup concluídos; pré-registro feito antes do código. Implementação e testes ainda não iniciados. Não declarar o erro resolvido até build e teste real com pedido sincronizado.

## 01/12/2026 — Correção do fluxo Pedidos → Tocar a próxima e conferência da sincronização
- **Backup anterior ao código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, commit-base `d057b0df050dd988e9fc206022a834cbd3d9b202`. Backup verificado e preservado.
- **Pré-registro antes da implementação:** commit `a854e757ddb4df0065f272653327f40c5efabfbe` em `feature/lyrics-structure-fast-sync` e atualização de `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` e histórico de Pedidos.
- **Implementação principal:** `f0fcba25e562c2fc819ddd646e1bb1d5e6a96b54`; correção da Ajuda e metadados: `0fc49c2f1f4c640b971a5f1f045f145d29439b74`; proteção final do estado desabilitado e correção do escopo `reviewMode`: `18d72c003e8c6fd1ca2dba4e60a01056fff3fd15` e `16ea5a140cc0536b118ad966c39018b75cfaac83`.
- **Tocar a próxima:** `LoadVideoAsync` ganhou parâmetro opcional `autoplay`; o botão principal de tocar próxima e o caminho de fallback online chamam com `autoplay: true`. O HTML do player recebe `autoplay` e executa `playVideo()` quando o YouTube sinaliza `onReady`. Carregamento manual por link e histórico mantêm o comportamento anterior (sem autoplay).
- **Pedidos e correspondência:** ao preparar um pedido, as fichas equivalentes da Biblioteca e do arquivo permanente agora são consideradas em conjunto, deduplicadas por VideoId; somente uma correspondência única é aplicada. Mais de uma ficha distinta é registrada como ambígua e não recebe tempos automaticamente.
- **Metadados:** quando uma ficha salva equivalente é reutilizada, título, intérprete e compositor da ficha salva prevalecem sobre o título bruto do vídeo do YouTube, evitando substituir os metadados cadastrados pelo usuário.
- **Falha IndexOutOfRange:** o carregamento registra etapa e exceção completa via `AppLog.Error`. Atualização visual do editor e atualização do histórico foram isoladas para que falhas secundárias não impeçam o player de receber o vídeo e os cues já carregados. A chamada redundante de atualização de direitos antes do carregamento de cues foi removida. **A origem exata da exceção vista na captura ainda não está confirmada**; se persistir, o relatório agora deve conter stack trace e etapa.
- **Sincronização salva / conferência:** `Usar sincronização salva` fica marcada e desabilitada enquanto a sincronização está ativa e protegida. A nova caixa `Conferir / editar esta sincronização` libera o editor em rascunho sem suspender os cues do Ao Vivo. As alterações só substituem a ficha após Salvar cadastro; Cancelar restaura a versão salva. Durante um rascunho não salvo, a sincronização não pode ser suspensa acidentalmente.
- **Sugestões de catálogo:** o status agora diz explicitamente `Sugestão sincronizada do catálogo ... Ainda não está salva`, distinguindo sugestão externa de ficha sincronizada salva.
- **Ajuda:** `MainWindow.Help.cs` atualizada com o fluxo de reprodução automática, proteção da sincronização salva e modo Conferir/editar.
- **Controle remoto:** nenhum código do controle móvel foi alterado porque o caminho corrigido é o `LoadVideoAsync` acionado pelo botão desktop; os testes existentes do controle remoto continuaram aprovados na CI.
- **CI final:** Windows build #1425 — SUCCESS, run `46581842309`, commit `16ea5a140cc0536b118ad966c39018b75cfaac83`. Jobs `cloud-worker-tests` e `build` SUCCESS. Verificações estáticas C#, cobertura da Ajuda, serviço offline, Worker, formulário público, página móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador concluídos.
- **Artefatos publicados (não expirados na verificação):** Portable ID `15455437697`; Windows x64 ID `15455018487`; Instalador ID `15455990012`. Links no run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309.
- **Tentativa intermediária:** run #1422 falhou somente no teste estático da Ajuda por uma frase de orientação que deixou de conter a expressão exigida; texto corrigido em `0fc49c2f1f4c640b971a5f1f045f145d29439b74`. Run #1424 foi cancelado durante a atualização seguinte; run #1425 é a validação final aprovada.
- **Teste manual ainda pendente:** no PC do usuário, selecionar em Pedidos uma música cujo VideoId exato tenha sincronização salva; clicar Preparar para a próxima e depois Tocar a próxima. Confirmar que vídeo e letra iniciam juntos, que a caixa Usar sincronização salva aparece marcada/desabilitada e que Conferir/editar abre o rascunho sem interromper a reprodução. Repetir com uma gravação diferente que tenha uma única ficha equivalente e com caso ambíguo.
- **Se o erro IndexOutOfRange reaparecer:** gerar o Relatório/Diagnóstico depois da falha e enviar o log completo; agora a etapa e o stack trace devem identificar o método. Não adivinhar a causa nem alterar outras abas.
- **Escopo preservado:** Bíblia, integração Holyrics, biblioteca offline, formulário público, layout global e outras abas não foram redesenhados. Não houve merge em `main`.
- **Etapa atual:** implementação e CI concluídas; aguarda validação manual do usuário com um pedido real sincronizado. Não declarar o fluxo validado em ambiente real até esse teste.

## 01/12/2026 — Correção definitiva do carregamento automático de letras sincronizadas
- **Evidência nas novas capturas:** ao preparar pedidos e tocar a próxima, a interface exibia `Letra sincronizada no catálogo: ...`, mas o player informava `YouTube tocando. Nenhuma letra sincronizada foi carregada.` e a prévia permanecia em `Aguardando a próxima frase...`.
- **Causa confirmada no código:** `LoadVideoAsync` só convertia resultados `LyricsAvailability.Library` em cues de reprodução. Resultados `LyricsAvailability.Synced` do LRCLIB eram exibidos como sugestão (`UseCatalogLyricsButton`) e não eram copiados para `_currentVideo.Cues` / `_cues`, que é a lista consumida pelo temporizador de projeção. Na carga direta de YouTube, o caminho de carregamento também não chamava o resolvedor do catálogo; a verificação posterior apenas mostrava o resultado.
- **Correção:** o carregamento compartilhado consulta a prévia já preparada para Pedidos/Próxima ou consulta biblioteca/catálogo para link direto. Uma sincronização de catálogo só é aplicada automaticamente se vier temporizada (2+ cues), com título identificado e intérprete/versão confirmados (`ArtistMatches`). Os cues entram no mesmo `_cues` que o timer usa para projetar; não é necessário buscar, confirmar ou importar manualmente outra vez.
- **Todos os caminhos:** Pedidos → Preparar próxima → Tocar a próxima; Próxima música → Preparar → Tocar a próxima; Carregar YouTube diretamente. O controle remoto usa a mesma rotina `LoadVideoAsync` ao mandar tocar uma faixa; o texto de retorno da verificação remota também foi ajustado para indicar quando a sincronização já será aplicada automaticamente.
- **Proteção contra letra errada:** correspondência ambígua, letra sem tempos ou catálogo sem confirmação do intérprete não é aplicada automaticamente. Nesses casos a sugestão continua disponível para conferência. Quando a sincronização do catálogo é carregada, o controle aparece como `Usar sincronização do catálogo`, marcado e protegido; `Conferir / editar esta sincronização` abre o rascunho. Desmarcar para suspender exige entrar na conferência. Salvar cadastro grava explicitamente a revisão; a ficha original não é substituída apenas por carregar o vídeo.
- **Metadados:** intérprete e título existentes não são sobrescritos. Metadados sugeridos do catálogo só preenchem campos vazios.
- **Projeção:** os cues são entregues ao motor antes do player iniciar quando a consulta está pronta; se a busca termina depois do início do vídeo, a mesma rotina adota os cues e alinha a frase à posição atual. Falhas no painel de edição são isoladas e não devem bloquear o motor de projeção.
- **Ajuda:** `MainWindow.Help.cs` atualizada para documentar o comportamento em Carregar YouTube, Pedidos, Próxima música e controle móvel.
- **Regressão:** `tests/csharp_lint.py` agora exige que Carregar YouTube consulte o catálogo, que a prévia preparada entre no motor de cues, que o resultado LRCLIB confirmado seja aplicado e que a UI diferencie catálogo de ficha salva.
- **Backup imediatamente anterior a esta correção:** `backup/pre-auto-catalog-playback-sync-2026-12-01-5fb36e3` (commit `5fb36e3dba70859408a8f0607e4be2485a118bca`). Backup anterior também preservado: `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d` (commit `d057b0df050dd988e9fc206022a834cbd3d9b202`).
- **Commits desta rodada:** implementação principal `c614b755ef8f9d91b431183bee7b89212c67b343`; ajuda `0603e1d48adccdaba79fbc34ef23ac453fdf4010`; isolamento das falhas de UI e retorno do controle remoto `dd96cfa11c056436344348ff83ff55b12a6a49e7`.
- **CI final #1430:** SUCCESS — run `46685071079`, commit `4aa3ce2b470cafbc2e3647899c7ae122eb6e63e7`. Jobs `cloud-worker-tests` e `build` SUCCESS. Continuidade, testes offline, cobertura da Ajuda, C# estático, Worker, formulário público, controle móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador passaram. A falha intermediária #1427 foi apenas o teste de texto da Ajuda; corrigida e validada em #1430.
- **Artefatos #1430 publicados e verificados como não expirados:** Portable ID `15507168825`; Windows x64 ID `15509490138`; Instalador ID `15510030202`. Links: [Portable](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15507168825), [Windows x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15509490138), [Instalador](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15510030202).
- **Teste real pendente:** a CI não reproduz a conta/sessão real do YouTube nem o conteúdo dos pedidos do usuário. Após a compilação final, validar uma faixa sincronizada em Pedidos, uma em Próxima música e uma pelo botão Carregar YouTube. O teste é apenas para confirmar a integração no PC; a correção do caminho de código não depende de ação manual de buscar/confirmar letra.
- **Escopo protegido:** não redesenhar Bíblia, Holyrics, biblioteca offline, formulários, layout global ou outras abas. Não alterar a página do controle remoto além da mensagem de status, pois ela já aciona o mesmo caminho de reprodução.
- **Etapa atual:** implementação e CI #1430 concluídas; a versão portátil está publicada. Falta somente o teste operacional no PC com uma faixa de Pedidos, uma da Próxima música e um link direto. Não é necessário buscar ou confirmar a letra manualmente; o teste serve para verificar a projeção real.

## 01/12/2026 — Estado após auditoria da CI #1431
- **HEAD:** `5ba79906a17b5a3ddd602b445bff48e3fe813a44`; CI #1431 SUCCESS nos jobs `cloud-worker-tests` e `build`. A alteração funcional entrou na #1430 (`4aa3ce2`); #1431 registra continuidade e recompila o mesmo código.
- **Evidência antiga:** capturas 12:36/12:38 e relatório 12:43:42 foram produzidos antes da #1430 (12:56:10–13:01:03); o relatório informa executável compilado às 05:28. Portanto, mostram falha da versão antiga, não teste da correção #1430/#1431.
- **Portable #1431:** artefato ID `15509735916`. Windows x64 ID `15510310817`; instalador ID `15510195970`. [Execução #1431](https://github.com/jabesguitar/Lyravoxen/actions/runs/46686243055).
- **Auditoria do código:** Pedidos/Próxima entregam a sincronização salva ao caminho comum; Carregar YouTube consulta o resolvedor; cues confirmados alimentam `_cues`; associação ambígua ou versão sem intérprete confirmado não é aplicada. Ajuda PC/celular já documenta o fluxo.
- **Pendência única:** teste físico no Portable #1431 com uma faixa de Pedidos, uma de Próxima música e um link direto. Apenas tocar/rolar; não usar Buscar letra/Confirmar letra/Salvar para fazer a sincronização funcionar. Conferir se as frases avançam no painel/telão.
- **Suspeita não confirmada:** nas capturas, artes/vídeos “Sinceridade” e “Eu sonhei” aparecem junto de metadados “Paulo e Silas” e “Calmaria”. Sem URL/VideoId não é possível provar associação errada.
- **Se falhar:** enviar o Relatório produzido na #1431, o VideoId/link exato e o caminho utilizado. Até então: CI aprovada; validação física pendente. Nenhum código nem área protegida foi alterado nesta auditoria.

## 01/12/2026 — Ajustes compactos de layout (em validação)
- Usuário confirmou sucesso dos três caminhos de sincronização automática. Não alterar lógica funcional.
- Mudança somente em MainWindow.xaml: remover cabeçalhos redundantes de Ao vivo, Biblioteca Offline e navegador de Próxima música; elevar comandos; ampliar botões; usar área inferior da Próxima música para prévia ligada aos elementos atuais; Biblioteca primeiro e Histórico segundo; caminho de armazenamento abaixo do botão em fonte pequena.
- Nomes de controles e eventos preservados. Ajuda/controle remoto sem mudança funcional necessária.
- Status: aguardar CI antes de distribuir. Próxima ação: validar aparência no Windows.

## 01/12/2026 — Layout aprovado, execução em validação
- Prévia visual aprovada pelo usuário.
- Aplicado somente ajuste XAML: Ao vivo sem tab fantasma e prévia ampliada/mais alta; Próxima música sem faixa sob o navegador, com prévia transferida para o espaço inferior da coluna esquerda; Biblioteca Offline com espaçamento vertical reduzido e caminho da pasta compacto.
- Lógica funcional e handlers mantidos. Não alterar player, sincronização, pedidos, navegador, biblioteca persistida, Bíblia, Holyrics ou controle remoto.
- Status: aguardando CI Windows. Próximo passo: verificar CI e depois solicitar conferência visual do usuário.
## 01/12/2026 — Implementação inicial da navegação lateral compacta (aguardando CI e teste visual)
- **Ponto de partida:** Windows build #1434, commit-base `9822ed930cba3b2c7bb9914ded4c62d301eae6ec`, branch `feature/lyrics-structure-fast-sync`.
- **Backup pré-layout criado:** `backup/pre-unified-layout-2026-12-01-9822ed9`, apontando para o commit-base #1434.
- **Pedido confirmado pelo usuário:** aplicar layout sem alterar funcionalidades; preservar as áreas grandes de reprodução, pesquisa/navegador, grade de blocos, prévias e projeção. Navegação das abas deve ficar na lateral esquerda, em botões menores, sem uma segunda barra de navegação acima/abaixo. Manter identidade azul-marinho/ciano. Na aba Próxima Música, manter YouTube/Google/Letras na lateral esquerda junto aos controles, mantendo navegador grande e prévia abaixo. Na aba Ao Vivo, retirar visualmente Escolher fundo e Abrir projeção própria, por não estarem em uso.
- **Arquivos alterados nesta etapa:** `src/Lyravoxen.Desktop/MainWindow.xaml` e `src/Lyravoxen.Desktop/MainWindow.Help.cs`. Nenhum arquivo de lógica C#, serviço, player, sincronizador, banco, API, protocolo remoto ou Worker foi alterado.
- **Navegação:** WorkspaceTabs mudou de TabStripPlacement Top para Left; largura de faixa lateral definida em 142 px; altura mínima dos botões 43 px; cantos reduzidos e fonte do estilo compactada. Ícones dos cabeçalhos foram reduzidos de 29 para 22 px. A faixa lateral reduz a largura total disponível em 142 px; as áreas internas de conteúdo existentes foram mantidas sem alteração de proporção/estrutura, e a aba Próxima Música continua com coluna do navegador em estrela ocupando o restante.
- **Ao Vivo:** botão Escolher fundo removido do XAML. Botão Abrir projeção própria ficou Visibility=Collapsed para preservar referência/event handler existente sem exibi-lo. A rotina de projeção e os comandos de sair/encerrar música não foram alterados. Rótulo vazio PROJEÇÃO retirado da barra. URL, carregar YouTube, tocar próxima, Holyrics, controle celular, diagnóstico, backup, pedidos, fixar e relatório mantidos.
- **Próxima Música:** atalhos existentes YouTube/Google/Letras permanecem na coluna lateral onde já estavam; somente estilo visual foi ajustado com cores de marca (YouTube vermelho, Google branco, Letras azul/amarelo). Navegador WebView2, BrowserTabs, busca, proteção, preparar/confirmar/verificar, prévia e handlers mantidos. Não foi feita alteração estrutural da grade ou do tamanho relativo das colunas.
- **Cadastro de Letras, Bíblia e Biblioteca Offline:** nenhum conteúdo funcional ou grade interna foi alterado nesta primeira passagem. A grade de blocos mantém o mesmo Grid 2.6*:1 e WrapPanel de cartões; a mudança de tabstrip lateral libera a navegação do topo e muda a área útil externa, que precisa ser validada visualmente em monitor real.
- **Tema e marca:** botão de tema reposicionado para canto inferior esquerdo, dentro da faixa da navegação; ícone do aplicativo reposicionado e reduzido para 38 px na região inferior da lateral. Confirmar visualmente que não sobrepõe abas nem a barra de reprodução offline.
- **Ajuda:** `MainWindow.Help.cs` atualizada para explicar navegação lateral, ausência visual dos comandos de projeção própria/fundo e preservação da área de pesquisa/prévia.
- **Preservação:** handlers e nomes x:Name existentes foram mantidos; o botão oculto de projeção própria não foi removido do code-behind porque a rotina de atualização ainda o referencia. Nenhum comportamento de reprodução, sincronização automática, projeção Holyrics, Bíblia, biblioteca offline, Pedidos ou controle remoto foi intencionalmente modificado.
- **Commits desta implementação:** navegação/ocultação dos comandos `236834676a3356930fa455ef3cd9fb26a4aabaae`; atalhos de sites `06d472897d7b74164e892403e613ec92c50eef6f`; remoção do rótulo de projeção `ef0bbbf440663a3ddb6c31e05a84809fc2f11aac`; Ajuda `f62b97d71f6019c1f73f78527ed740a4a395f2ed`; faixa lateral estreitada `398366cb7bfa308c4bd887e8d459e06510755253`.
- **Status honesto:** alterações registradas no GitHub; ainda não há confirmação de compilação nem de CI. Não distribuir nem declarar preservação funcional comprovada até Windows build/testes passarem. Após CI, validar visualmente especialmente Próxima Música (largura útil do navegador), Cadastro (área da grade), Ao Vivo (player/prévia), botão de tema e barra de reprodução offline.
- **Próxima ação:** conferir execução de CI disparada pelos commits; corrigir somente problemas de layout/compilação relacionados a esta etapa. Depois pedir ao usuário teste de abrir abas, tocar faixa, avançar letra, preparar próxima música, pesquisar nos três sites, abrir Bíblia/Biblioteca e confirmar que nada funcional regrediu.
## 01/12/2026 — Nova rodada de revisão visual com capturas reais (aguardando aprovação das prévias)
- **Capturas recebidas e analisadas:** Cadastro de Letras, Próxima Música, Bíblia e Biblioteca Offline (todas 1366×768). As capturas foram comparadas com o XAML atual da branch.
- **Regra reiterada pelo usuário:** trabalho exclusivamente estético. Não alterar reprodução, sincronização, projeção, seleção bíblica, armazenamento offline, pedidos, navegação do navegador, controle remoto, eventos, serviços ou APIs.
- **Cadastro de Letras:** preservar a área da grade (`Grid.ColumnDefinitions 2.6*:1*`, coluna lateral com `MinWidth=350`) e o `WrapPanel ItemWidth=272 / ItemHeight=170`; proposta é reduzir somente margens/intervalos excedentes no painel de comandos, mantendo a prévia e todos os controles.
- **Próxima Música:** preservar a coluna lateral atual (220 px) com preparação, busca, proteção, navegação, atalhos YouTube/Google/Letras e prévia inferior. Preservar a coluna `*` do navegador WebView2 como área dominante; não mover atalhos para a barra principal nem reduzir o navegador.
- **Bíblia:** manter proporções atuais de leitura, livros, capítulos e versículos; ajustar somente margens e preenchimento para evitar vazios sem reduzir áreas de leitura ou seleção.
- **Biblioteca Offline — problema identificado na captura e no XAML:** o seletor de pasta está em uma linha `Auto` acima do TabControl interno; isso empurra as abas Biblioteca/Histórico para baixo e cria desalinhamento em relação ao topo da navegação principal. Proposta pendente de aprovação: colocar seletor de armazenamento e abas internas na mesma faixa superior, com abas à esquerda e seletor à direita; conteúdo começa logo abaixo, ganhando altura útil. Manter os mesmos `TabItem`, controles, nomes e handlers.
- **Ao Vivo:** manter player, painel de sincronização e prévia em destaque; remover somente espaços vazios de WrapPanel e manter todos os comandos ativos. Os dois comandos já ocultados/retirados na etapa anterior continuam fora da interface conforme pedido.
- **Prévia atual:** foram produzidas imagens anotadas baseadas nas capturas reais, com regiões preservadas e áreas propostas para ajuste. São propostas visuais, não alteração de código. Arquivos entregues ao usuário como `Lyravoxen_previas_correcao_layout.zip` e imagens individuais.
- **Estado do código:** nenhuma alteração de XAML/C# nesta rodada de revisão; aguardando aprovação explícita das prévias antes de implementar a próxima correção.
- **Próxima ação:** receber aprovação/correções do usuário. Depois implementar somente XAML/layout, criar backup/commit, atualizar Ajuda, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e registro cronológico, e aguardar CI antes de recomendar instalação.


## 2026-12-07 — Preparação da integração do motor IA nas variantes Windows (Principal)

- Pedido do usuário: concluir a integração do motor IA nos layouts Windows Principal e Equipe e nos respectivos controles remotos, preservando integralmente os layouts aprovados; entregar instalável e portable de cada variante.
- Etapa em andamento: auditoria comparativa e preparação do porte seletivo. Nenhuma implementação de IA foi aplicada ainda nesta etapa documental.
- Bases protegidas: Principal usa o layout aprovado da variante esquerda; Equipe usa o layout aprovado da variante direita. Não substituir os respectivos XAMLs nem copiar o controle remoto antigo do branch do motor IA.
- Evidência inicial: o painel IA `MainWindow.AiQuickPanel.cs` existe no branch `feature/ai-lyrics-sync-engine`, mas não está nas duas branches de integração. O projeto IA também contém serviços/modelos de WhisperX e recursos de preparação que precisam ser mapeados individualmente antes de copiar.
- Controle remoto: os arquivos remotos da Equipe nas branches de integração correspondem à referência `feature/equipe-layout-right-sidebar`; o controle remoto do motor IA é anterior e não será usado como base. A Principal será comparada com suas referências aprovadas antes do porte.
- Próximas ações: mapear dependências e pontos de integração do painel/engine; portar seletivamente nas duas variantes; integrar IA no controle remoto atual sem alterar suas áreas; habilitar CI nas branches de integração; executar build e gerar os quatro artefatos.
- Restrições: não alterar `main`, não fazer merge, não declarar 100% de IA (a validação acústica real e o aceite físico continuam pendentes), não declarar artefatos antes de existirem.



## 2026-12-07 — Compatibilidade do motor IA com o serviço de letras atual (Principal)

- Corrigida incompatibilidade encontrada pela CI: `AiPreparationCoordinator` dependia de `LyricsPreviewService.CheckLocal` e `CheckOnlineAsync`, ausentes no serviço mais recente da variante.
- Portadas somente as duas rotinas necessárias do motor IA para o serviço atual, preservando a implementação recente de `CheckAsync`, resolução de metadados e busca por candidatos. O resultado local sem correspondência usa o estado `NotFound` existente na variante.
- Commit da correção: `7e1ab7c56f35dabcb133c72eb51c370545197d43`.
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


## 2026-12-07 — Estado cruzado da validação Principal/Equipe

- Principal: o workflow `47741654710` no commit `5850539d479c918ed51198fae47bfe8a1eeb46b0` concluiu com sucesso e publicou os artefatos de build, portable ZIP e instalador registrados no GitHub Actions. Esses pacotes comprovam a compilação do SHA, mas não comprovam a integração acústica completa da IA nem a revisão humana ponta a ponta.
- Equipe: o workflow `47741674085` falhou em uma única asserção Playwright em 360 px: as quatro abas principais não ficaram na mesma linha (210 verificações passaram). O erro anterior `live is not a function` não é a falha atual; o teste atual já calcula o estado no Node e passa o objeto serializável ao navegador.
- Correção de CSS aplicada somente à branch Equipe em `4c5a40406a33cf28e3b00396cb00ad511d0c9086`, com commits documentais posteriores `fcaacc3bdcb11e73aa96298988fed519f63baf2b` e `4b858476bbc4fe6369b35abc83768c277ab364ef`. A CI desses commits está em execução; aguardar resultado antes de declarar correção validada.
- Integração IA: painel `MainWindow.AiQuickPanel.cs`, coordenador `AiPreparationCoordinator`, `WhisperXSetupService` e `LiveAudioTranscriptionService` existem nas duas branches. A aba remota `aiopen` apenas abre o assistente no PC; não executa o pipeline completo de preparação/alinhamento/revisão/aplicação no navegador. Não declarar esse fluxo remoto completo.
- Próxima ação: validar CI do commit atual da Equipe; então fechar a integração funcional desktop com os serviços/perfis e confirmar o acesso remoto limitado com mensagem clara. Preservar os dois XAMLs e sincronizações existentes. Não alterar `main`, não fazer merge e não declarar 100% sem testes acústicos reais.


## 2026-12-07 — Paridade IA e correção de encerramento do reconhecimento

- Branch de trabalho: `feature/ai-sync-original-left`. Branch complementar: `feature/ai-sync-equipe-right`.
- CI final aprovado: Principal run `47753620010` / SHA `9910de3a5043d58224125aae61da57f3d134ca38`; Equipe run `47753633993` / SHA `d0691083cc323e2a8e0ad0e8350c9f685b899552`. Ambos passaram nos jobs de testes e build Windows e publicaram executável, portable e instalador.
- Auditoria: os 22 arquivos relevantes de serviço/modelo do motor antigo estão presentes nas duas branches novas. A integração compartilhada e a revisão de perfis foram alinhadas entre Principal e Equipe; os XAMLs atuais foram preservados.
- Correção crítica: o encerramento anterior podia cancelar o worker antes de drenar os segmentos e remover o handler de transcrição antes da entrega dos eventos finais. Criada `LiveAudioSegmentQueue`; o serviço agora conclui a captura, faz flush do bloco parcial, drena a fila e aguarda o worker. A janela mantém handler/estado ativos e entrega cada callback ao Dispatcher antes de salvar o perfil NeedsReview.
- Testes: fila drenável, ordem dos segmentos, bloco final e fila vazia; testes de paridade verificam a ordem segura de encerramento. C# static checks, paridade IA e Test cue timeline passaram nos dois CIs.
- Progresso oficial do motor permanece 92/100. Restam 6 pontos de avaliação acústica em três gravações reais pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção. Não creditar esses pontos por CI sintético.
- Artefatos Principal: IDs `16031760579`, `16031037674`, `16030628182`. Artefatos Equipe: IDs `16031188501`, `16031671190`, `16030784867`.
- A branch histórica `feature/ai-lyrics-sync-engine` ainda existe; está sem proteção e sem PR aberto. A exclusão não foi executada porque a conexão GitHub disponível não oferece ação de apagar branch. Não declarar exclusão.
- Próxima ação: teste acústico real no PC e aceite físico de projeção/Holyrics. Não alterar `main`, não fazer merge automático.

## 2026-12-07 — IA incorporada ao layout atual, controle remoto e métricas acústicas

- Branch desta variante: `feature/ai-sync-original-left`. Não alterar `main`, não fazer merge automático e não misturar projetos.
- Decisão visual confirmada pelo usuário: somente o layout novo; nenhum painel ou janela independente do layout antigo.
- Assistente IA convertido de janela auxiliar para área persistente dentro de WorkspaceTabs, com AiWorkspaceTab/AiWorkspaceHost. A preparação WhisperX e sua barra/status/cancelamento agora aparecem dentro da própria área IA; não há new Window no arquivo MainWindow.AiQuickPanel.cs.
- Principal: navegação lateral esquerda preservada; a aba Assistente IA é um item da própria faixa lateral existente.
- O painel usa recursos do tema atual (Accent, TextMuted, Brush_071A3B, Brush_020A18 e Brush_245B88) com fallback seguro. Geometrias-base e organização das outras abas foram preservadas.
- Controle remoto: a aba IA do celular envia aiopen; o desktop seleciona o espaço IA integrado. A página informa que o assistente abre dentro do layout atual. O teste Playwright verifica a aba e o envio do comando.
- Revisão acústica: o score CTC por palavra agora é preservado pelo runner CSV e pelo conversor JSON. O avaliador reporta distribuição global/por ocorrência e a tela de revisão exibe CTC por palavra, mediana e scores ausentes/baixos. O CTC é diagnóstico não calibrado; não é gate automático.
- Testes adicionados: assets/ícone ICO/PNG/splash/worker WhisperX; validação do publish Windows; scores CTC, valores ausentes, faixa [0,1], isolamento de occurrence_id/layer; proibição de janela IA separada; teste de abertura pelo celular.
- Pesquisa de tecnologias registrada em docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md: turbo-lyrics como primeiro candidato de shadow benchmark pt-BR; w2v-bert-2.0-music-lyrics-ctc como auxiliar experimental de VAD/onsets; Singhouse como referência de fusão CTC; modelos Echora excluídos por idioma/licença. Nenhum candidato externo foi ativado como padrão.
- CIs #2558/#2560: todos os testes de nuvem passaram, mas o publish Windows falhou por falta de ponto e vírgula no retorno de aiopen. Correção aplicada no código e proteção adicionada ao teste de paridade.
- CIs de correção: Equipe run #2562 / 47758658604; Principal run #2564 / 47758669346. No registro deste lote, a validação de nuvem está em execução; build Windows/artefatos ainda aguardam conclusão. Não declarar sucesso antes do status final.
- Pontuação oficial do motor IA permanece 92/100 (92%). Não atribuir pontos acústicos sem três gravações pt-BR autorizadas com referência independente, nem pontos físicos sem teste Windows/Holyrics.
- Próximas ações: concluir os dois CIs, corrigir falhas concretas, conferir os seis artefatos e hashes, depois executar benchmark com áudio real e aceite físico. Sem áudio autorizado e acesso ao PC/Holyrics, esses gates continuam pendentes.
## 2026-12-07 — correção de namespace WPF e CI de confirmação (feature/ai-sync-original-left)
- Alias explícito adicionado: `using Brush = System.Windows.Media.Brush;` no painel IA, evitando ambiguidade com `System.Drawing.Brush`. Código: `98dc402c4a092b3e76d95cd1c8f4c9daa05ce267`.
- Proteção de paridade exige esse alias e verifica o retorno completo do comando remoto `aiopen`. Commit de teste/HEAD de código: `f5fcf245330fc9688f90d27185a8f1f5846a4145`.
- CI 2568 / 47759052756: jobs de nuvem em execução na última consulta. C# static checks, paridade IA, integridade de assets e testes do avaliador passaram; Playwright mobile ainda estava em execução. Build Windows e artefatos ainda não confirmados.
- O CI anterior #2562 identificou a ambiguidade Brush depois da correção do ponto e vírgula; esta alteração é a correção correspondente. Não considerar os pacotes anteriores como aprovados.
- Progresso oficial permanece 92/100. A avaliação acústica pt-BR e o aceite físico continuam sem evidência.

## 2026-12-07 — CI #2568 concluído e artefatos Windows publicados
- Branch: `feature/ai-sync-original-left` (Principal — navegação à esquerda).
- Run GitHub Actions: 47759052756 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47759052756
- HEAD de código validado: `f5fcf245330fc9688f90d27185a8f1f5846a4145`.
- Resultado final: jobs `cloud-worker-tests` e `build` concluídos com `success`.
- Testes de nuvem concluídos: protocolo de continuidade, testes offline, Help coverage, C# static checks, paridade do layout IA, integridade de assets/worker, testes do avaliador WhisperX/CTC, Cloudflare Worker, formulário público e teste mobile remoto.
- Build concluído: geração de ícone/splash, restore, compilação .NET e motor nativo, verificação dos recursos publicados e payload do worker IA, cue timeline, ZIP portable e instalador Inno Setup. Os três uploads foram concluídos.
- Artefatos publicados (não expirados na consulta de 2026-12-07; expiração indicada pelo GitHub: 2027-03-07):
- Lyravoxen-Principal-Windows-x64 — artifact ID 16033905113 — sha256:8e79944649bc772552b7dc698883c254ddd3dfd5ab4910e34b2ce87cbcb04704
- Lyravoxen-Principal-Installer-Windows-x64 — artifact ID 16033735996 — sha256:2d41ef9dd0e0dffc9c87ee20f9d6a74f64ef99042da403451c04bd92b18091f0
- Lyravoxen-Principal-Windows-x64-portable — artifact ID 16033453618 — sha256:49a323d9e5451b233fe41e72f9b8527e09d3caf0dbb8fc7676e111f2446cb2ea
- Escopo visual mantido: somente o workspace IA embutido no layout atual; nenhuma janela Assistente IA separada. Principal conserva navegação à esquerda; Equipe conserva navegação à direita.
- Histórico de correções que levou ao verde: (1) ponto e vírgula no retorno remoto `aiopen`; (2) alias `using Brush = System.Windows.Media.Brush;` para eliminar ambiguidade WPF/System.Drawing. Os testes de paridade impedem regressão para a janela antiga.
- **Limite da validação:** CI e artefatos aprovados não equivalem a precisão acústica validada em gravações reais nem a aceite físico no Windows/Holyrics. Progresso oficial do motor permanece **92/100**. Os 6 pontos acústicos dependem de pelo menos três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; os 2 pontos finais dependem do teste físico com áudio real, pausa/retomada/seek, troca de faixa, projeção palavra a palavra e integração/contingência Holyrics.
- Próxima etapa: obter os três conjuntos de áudio/letra/anotação, executar benchmark reprodutível e comparar WhisperX com candidatos em shadow mode (sem trocar o padrão de produção); em seguida fazer aceite físico no PC Windows/Holyrics. Não ativar turbo-lyrics ou qualquer modelo externo como padrão sem validação pt-BR, recursos e licenças.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR criado por este lote.


## 2026-12-07 — lote de telemetria por fase WhisperX (CI #2571)
- Branch: `feature/ai-sync-original-left`; HEAD de código do lote completo: `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- Alterações espelhadas nas duas variantes: `align.py` mede importação, carregamento de áudio, carregamento do modelo, alinhamento e pós-processamento; `worker_total_seconds` preserva o tempo total. `run_validation_batch.py` valida tempos finitos/não negativos e registra os tempos no resumo por execução. Campos ausentes permanecem null, nunca zero.
- Testes determinísticos ampliados para arredondamento, preservação, ausência e rejeição de valores negativos/NaN/infinito/não numéricos. Os arquivos Python compartilhados possuem os mesmos blobs nas duas branches.
- CI cloud: run 47790590095 (#2571) — ainda `pending`; run anterior 47790568902 (#2569), associado ao commit intermediário `24aeb3e6b0db774ded92273901355693f767fc53`, continua `in_progress` e o endpoint de steps ainda não expõe etapas. Não interpretar a espera/cancelamento de execuções intermediárias como falha do código. O run #2571 corresponde ao HEAD final com o conjunto completo de arquivos e testes; aguardar a fila e conferir todos os passos antes de aprovar.
- Os commits de código/teste não alteram o layout: Principal continua com navegação à esquerda; Equipe continua com navegação à direita. Assistente IA permanece embutido no workspace novo, sem janela antiga separada.
- O progresso ponderado permanece **92/100**. Instrumentação de desempenho e CI não comprovam precisão musical. Permanecem 6 pontos condicionados a três gravações cantadas pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; e 2 pontos condicionados ao aceite físico Windows/Holyrics.
- Próxima ação: concluir os runs finais, registrar os três artefatos e hashes por variante, depois executar o lote offline com três áudios reais e as duas repetições por faixa. Manter resultados/áudios/letras fora do Git.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento de status — CI Principal #2571 (2026-12-07)
- Run 47790590095 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47790590095 — HEAD de código `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- A execução intermediária #2569 / 47790568902, commit `24aeb3e6b0db774ded92273901355693f767fc53`, terminou `cancelled` ao liberar a fila; ela não é a execução terminal do conjunto completo.
- Run #2571 está `in_progress`. No último acompanhamento, C# static checks, paridade IA, integridade de assets/worker, testes WhisperX evaluator/CTC (incluindo validação de tempos por fase), Cloudflare Worker e formulário público passaram; teste da página remota mobile está em execução. Job build ainda não começou.
- Não existem artefatos do novo HEAD Principal confirmados ainda. Aguardar cloud-worker-tests e build, conferir publicação Windows x64, portable ZIP e instalador, IDs e SHA-256 antes de declarar sucesso.
- Progresso permanece 92/100; não atribuir pontos por CI ou telemetria sintética. Gates acústico (6) e físico Windows/Holyrics (2) continuam pendentes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento de acompanhamento — Principal #2571, cloud concluído (2026-12-07)
- Run 47790590095 / CI #2571: job `cloud-worker-tests` agora está `completed / success`; teste mobile remoto concluiu com sucesso. Todos os testes de nuvem, incluindo telemetria por fase WhisperX, passaram.
- Job `build` está `in_progress`, ID 146535275540. Restore, setup Rust e cache Cargo concluíram com sucesso; no último acompanhamento, `Build native adblock engine` estava em execução. Ainda não declarar build/artefatos Principal aprovados.
- Próximos passos: aguardar Build, verificação de assets/worker, cue timeline, portable ZIP, uploads Windows/portable, Inno Setup, installer e upload. Depois registrar os três IDs e SHA-256.
- Run #2574 Equipe já concluiu success e publicou os três pacotes; não confundir o estado da Equipe com o da Principal.
- Progresso do motor permanece 92/100; sem áudio pt-BR autorizado, letras exatas, anotações humanas independentes e aceite físico Windows/Holyrics não se atribuem os 8 pontos finais.


## Complemento — Principal #2571: build e dois pacotes publicados (2026-12-07)
- Run 47790590095; HEAD de código `0f35e8b389e4b94b6ef70901a760f2f66c778e57`; cloud-worker-tests concluído success.
- No job build, Restore, setup Rust, Build native adblock engine, Build, verificação de assets/worker, bundling nativo, extensão uBlock Origin Lite, Test cue timeline, Package portable ZIP, upload Windows x64 e upload portable passaram.
- Pacotes já publicados:
  - Lyravoxen-Principal-Windows-x64 — ID 16046744876 — sha256:82a4280b03856a80d0285cc9938b03767c68fc57a8537bef9941434aaa5deaa4
  - Lyravoxen-Principal-Windows-x64-portable — ID 16047308033 — sha256:b5e2bc9d8ec54805e9f85d0b478b2d54174e8ba650571f0d543090ebaa7bd70d
- No último acompanhamento, Inno Setup já estava instalado e `Build Windows installer` estava em andamento; o upload do instalador ainda não estava confirmado. Não declarar o run completo até esse passo terminar.
- Progresso oficial segue 92/100; CI e empacotamento não pontuam precisão acústica ou aceite físico.


## Complemento final — CI #2571 Principal concluído (2026-12-07)
- Run 47790590095 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47790590095 — `cloud-worker-tests` e `build` completed/success. HEAD de código: `0f35e8b389e4b94b6ef70901a760f2f66c778e57`.
- Todos os passos concluíram com sucesso: Restore, Build native adblock engine, Build, verificação de assets/worker, cue timeline, ZIP portable, upload Windows x64, upload portable, Inno Setup, build installer e upload installer.
- Três artefatos publicados e não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16046744876 — sha256:82a4280b03856a80d0285cc9938b03767c68fc57a8537bef9941434aaa5deaa4
  - Lyravoxen-Principal-Windows-x64-portable — ID 16047308033 — sha256:b5e2bc9d8ec54805e9f85d0b478b2d54174e8ba650571f0d543090ebaa7bd70d
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16047591124 — sha256:8c9f4c795700b6da28c7dc938f78e4df7c6a86efedbdfb86c7c2c297042152bc
- A versão contém a telemetria por fase do worker WhisperX e passou pelos testes de nuvem correspondentes.
- Em conjunto com Equipe CI #2574 / run 47790617774, ambas as variantes passaram por cloud-worker-tests e build, com três pacotes cada. Progresso oficial continua 92/100; a validação acústica real e o aceite físico ainda não foram executados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Atualização 2026-12-07 — telemetria estatística WhisperX e CIs recentes
- Os arquivos compartilhados `tools/whisperx-aligner/run_validation_batch.py`, `tests/whisperx_evaluator_tests.py` e `tools/whisperx-aligner/align.py` foram conferidos nas duas branches e possuem blobs idênticos. O runner agora agrega min/mediana/P95/máximo de cada fase globalmente e por gravação; campos null são contados como ausentes, nunca como zero. O resumo vazio não inventa gravações nem estatísticas.
- Testes determinísticos cobrem distribuição global/por caso, P95, ausências e lote vazio.
- Principal HEAD de código/testes: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. CI #2577 / run 47837322878 terminou com `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47837322878.
- Artefatos não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272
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
- Branch desta documentação: `feature/ai-sync-original-left`; HEAD de código/testes atual: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-original-left`; HEAD de código/testes: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- CI #2580 / run 47839545917: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47839545917.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16067189002 — sha256:62e3c72b5b04b3ad9fbbc00a05e117ddb93d9f1fe4aab6c881a3f2f99e4150f9
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068437066 — sha256:9a23851d879bfe4c982a719401b571e29ea9fdc3d92c3f2f051720d749ca350e
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068702325 — sha256:5bbbae3cedcfd564a4422e65cb9cf16e561226e85c99ae8d48e2e8894bb6c664
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Retomada da auditoria — 2026-12-07 — A1/A2 + controle Windows

Estado consultado pelo conector GitHub na branch `feature/ai-sync-original-left`. Nenhuma implementação funcional foi alterada nesta etapa.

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
- Variante: **Principal**.
- Branch: `feature/ai-sync-original-left`.
- HEAD consultado no GitHub: `292526fe89747c0f35dcddcb2de677842f10b4b4`.
- CI associado ao HEAD: #2604 / 47869145023. Última consulta nesta gravação: `in_progress`; não declarar workflow completo nem build Windows verde até resultado terminal.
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


## Estado de A1 após CI #2613/#2614 — 2026-12-07
- Principal HEAD: \`5f75ac18345e03b5d41b9ec3152bbd4feb2b9f62\` — CI #2613 falhou em \`csharp_lint.py\`; compilação não executada.
- Equipe HEAD: \`503673574af0c3f2b7f8dff61cc5dd41255206db\` — CI #2614 falhou em \`csharp_lint.py\`; compilação não executada.
- Falhas: verificações estáticas desatualizadas em Ao Vivo, Controle remoto e Próxima Música; revisar os padrões para a arquitetura centralizada de identidade.
- Pendências A1: exibir \`SyncReviewMessage\` no status do Ao Vivo; impedir Confirmar letra quando \`exactSourceTimeline\` já está autoaplicável; atualizar Ajuda; adicionar teste móvel para NeedsReview e sincronização exata sem confirmação.
- Não liberar instalador. Não alterar \`main\`, não fazer merge, manter layouts Principal/Equipe separados.
- Progresso oficial: **92/100**, sem alteração até evidência ponderada e validação física.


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


## Retomada oficial — A1 validado / B1 próximo (2026-12-07)

### Repositório e branches
- Repo: https://github.com/jabesguitar/Lyravoxen
- Principal: `feature/ai-sync-original-left` — HEAD funcional `581966e8688f1c30808b7a48a6586d570bd16786`.
- Equipe: `feature/ai-sync-equipe-right` — HEAD funcional `ff74ad9bd45267dea7b9cec069e1cddf4169e449`.
- Não tocar `main`; não fazer merge; manter Principal e Equipe separados; espelhar somente correções funcionais.

### Último CI terminal
| Variante | CI | Run | Resultado |
|---|---:|---|---|
| Principal | #2629 | 47878433491 | SUCCESS |
| Equipe | #2630 | 47878459015 | SUCCESS |

Build Windows, asset verification, Test cue timeline, portable e installer concluídos. Artefatos Actions: Principal 16086252264 / 16086118512 / 16085818084; Equipe 16085193620 / 16084998993 / 16084854911. Não declarar aceite físico.

### Etapa concluída
- A1 identidade musical: automação somente com `SourceVideoId == target VideoId`; catálogo sem origem exata e fichas de gravação diferente ficam NeedsReview.
- `AiPreparationCoordinator` diferencia cache/revisão e marca origem exata em previews da biblioteca.
- Confirmação manual salva ficha separada para o destino e preserva a origem e perfis Validated.
- Testes de timeline e teste remoto passaram nos dois layouts.

### Falhas históricas já corrigidas
- #2604/#2607: `Keyboard` sem using e `SyncReviewMessage` ausente nos HEADs daqueles runs. Using adicionado; propriedade transitória `JsonIgnore` presente no modelo atual.
- #2613/#2614: lint com expectativas antigas; #2615/#2616: paridade com assinatura antiga; #2622: helper `liveTab` ausente; #2624: CueCount duplicado. Todas corrigidas antes dos CIs finais #2629/#2630.

### Progresso oficial
- **92/100**, sem crédito adicional por correção de regressão.
- 6 pontos acústicos dependem de três gravações cantadas reais, autorizadas, letras exatas e anotações humanas independentes.
- 2 pontos finais dependem de teste físico Windows, áudio, projeção e Holyrics.

### Próxima execução — B1
1. Investigar e registrar runtime nativo Whisper.NET: `RuntimeOptions.LoadedLibrary`, DLL carregada, AVX/AVX2/FMA/F16C.
2. Verificar compatibilidade Windows 10: 1.9.1 documenta Windows 11/Server 2022; avaliar 1.8.1 com runtime CPU e NoAvx, sem aplicar downgrade sem CI.
3. Confirmar DLLs no publish e teste que carregue realmente o runtime NoAvx.
4. Separar explicitamente Whisper.NET native ASR de WhisperX Python forced alignment.
5. Manter turbo-lyrics/turbo-roformer em shadow mode.
6. Prosseguir A2/C1/C2/D1/D2/E1 sem regressões.

### Restrições
- Não misturar Android/APK/DeX/PhoneBox, ArteMica ou quizzes.
- Não remover o workspace IA atual nem restaurar layout antigo.
- Não liberar instalador como concluído antes de teste físico no PC.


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


## Pré-registro — correção do build D1 e ampliação multimídia da aba IA (2026-12-07)

- **Pedido do usuário:** continuar o motor IA musical Windows das branches oficiais; não exigir PowerShell nem passos manuais do usuário; incluir opção JSON de workflow/execução junto aos pacotes de geração; ampliar a aba IA atual, que hoje é pesquisa/navegação, para pesquisa e criação de imagens/vídeos de alta qualidade.
- **Diagnóstico confirmado:** Principal #2675 / run 47891231119 e Equipe #2676 / run 47891242744 falharam no mesmo erro CS0104 em `MainWindow.AiQuickPanel.cs(109,39)`: `ComboBox` ambíguo entre WPF e Windows Forms. Nos dois runs o `cloud-worker-tests` passou; o job `build` falhou no passo `Build`; verificação/pacotes/portable/instalador foram ignorados e a lista de artifacts retornou vazia.
- **HEADs dos runs:** Principal `4f476845e307707911b04904618f8725dba94371`; Equipe `f5b6144d22612aa0535d89228eeca4b995aaab60`.
- **Correção mínima planejada:** qualificar somente a instanciação do seletor de escopo como `System.Windows.Controls.ComboBox`, sem tocar nos XAMLs/layouts. Portar o mesmo patch nas duas branches; executar novas CIs e inspecionar logs/artefatos.
- **Expansão proposta para a aba IA (não implementada neste pré-registro):** separar pesquisa web, biblioteca/descoberta musical, geração de imagem, geração de vídeo e histórico/arquivos; preservar navegação WebView2 e modo de preparação Offline/Híbrido/Online. Usar backend local aberto integrável, com descoberta automática de capacidades e instalação/configuração pelo aplicativo, sem PowerShell. Incluir exportar/importar workflow em JSON com explicação humana, sem pedir ao operador para editar JSON.
- **Pesquisa técnica inicial:** ComfyUI expõe API HTTP/WebSocket para fila, andamento, histórico e arquivos; licença do servidor é GPL-3.0, exigindo revisão de obrigações antes de embutir/distribuir. FLUX.1 Schnell tem pesos Apache-2.0; FLUX.1 Dev usa licença não comercial. Wan2.2 TI2V-5B tem checkpoint Apache-2.0 e suporta texto/imagem para vídeo até 720p/24fps; documentação oficial indica GPU com 24 GB VRAM para caminho 720p. LTX-2.5 tem código Apache-2.0, mas pesos sob licença comunitária separada. Fontes: https://github.com/Comfy-Org/ComfyUI, https://docs.comfy.org/development/comfyui-server/comms_routes, https://github.com/black-forest-labs/flux, https://github.com/Wan-Video/Wan2.2, https://github.com/Lightricks/LTX-2.
- **Limitações a investigar:** desempenho e disponibilidade real dependem da GPU/VRAM/driver/disco. Computadores sem GPU compatível devem oferecer geração remota opcional ou explicar indisponibilidade, sem fingir geração local. Não integrar engenharia reversa de APIs privadas, bypass de licença, DRM ou autenticação; somente interoperabilidade documentada e código com licença compatível.
- **Progresso:** permanece 92/100. Este lote não produz evidência acústica das três gravações reais nem aceite físico Windows/Holyrics.
- **Proteções:** não alterar `main`; sem merge/fechar PR; preservar os layouts; não misturar Android/DeX/ArteMica/quizzes; não substituir motores existentes.


## 2026-12-07 — Correção de gate de continuidade D1

- CI Principal #2677 / run 47892754098 não chegou à compilação: `cloud-worker-tests` falhou em `Check project continuity protocol` porque `MEMORIA_CONTINUA.md` não começava pelos marcadores `PRIORIDADE ATUAL` e `PROTOCOLO obrigatório`. O job `build` foi skipped.
- A memória foi corrigida no commit `40d8cce55b81b6d400ff724120bd054439a9e8a7`, restaurando ambos os marcadores sem apagar o histórico. A correção de código `System.Windows.Controls.ComboBox` permanece no commit anterior `e6a32cf2803fbf2e45d0fbcdb96d7dc0cf5fdcba`.
- Nova CI precisa ser acionada por mudança de código ou workflow, pois commit apenas documental não iniciou run. Não repetir build antes de resolver o gate.
- Equipe #2678 / run 47892772163 ainda estava em execução ao iniciar o diagnóstico; confirmar conclusão e artefatos antes de planejar a repetição.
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


### C7b — correção do teste BrokenPipe após evidência CI
- Run #2708 / 47911605817 falhou no OfflineTests: o fixture que tentou fechar stdin com Console.In/OpenStandardInput não encerrou o pipe nativo como esperado; a escrita de 1 MiB atingiu o limite de 5 s e lançou OperationCanceledException. O cleanup em finally foi executado; nenhum build Windows ocorreu.
- Correção no commit f612b45ec3e076f974de4f778e6d50a1c36b0650: fixture agora escreve sinal de prontidão e encerra o processo; teste aguarda a saída real do worker antes de escrever, garantindo que o pipe do filho foi fechado pelo SO. Escrita continua limitada a 5 s e cleanup permanece em finally.
- Run #2709 / 47912022714 no SHA f612b45ec3e076f974de4f778e6d50a1c36b0650 está em execução. C7b continua pendente até testes/build terminal.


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


## Pré-registro D1b — leitura real de metadados WAV (07/12/2026)
- Pedido do usuário nesta continuação: continuar implementando lotes Windows até esgotar o trabalho verificável, preservando continuidade e gerar novo comando de retomada ao final.
- Resultado CI anterior confirmado antes deste pré-registro: Principal #2723 run `47925058719` COMPLETED/SUCCESS no SHA funcional `3702514ee9a925aa59ec1233431eef11f0b12a5a`; Equipe #2724 run `47925072891` COMPLETED/SUCCESS no SHA funcional `62c6eecf8e5fd2e84ec3ce64e34bdfd5e2222ad2`. Ambas produziram Windows x64, Portable e Installer; artefatos registrados nas seções anteriores.
- Intenção do lote D1b: parar de confiar exclusivamente nos metadados declarados pelo manifesto e ler a estrutura real de WAV PCM antes de aceitar origem/stems. Implementar parser RIFF/WAVE restrito e fail-closed, conferir tamanho/chunks/fmt/data/blockAlign/byteRate/bit depth/sample rate/channels/duração; cruzar os metadados físicos com o manifesto. Exigir conjunto mínimo `vocals + instrumental` e manter timeline da origem.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/WaveAudioMetadataReader.cs`; atualização mínima de `VocalStemManifestValidator.cs`; incluir o novo arquivo no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`; ampliar `tests/Lyravoxen.OfflineTests/Program.cs` com WAV sintético válido, chunk truncado, header inconsistente, sample rate/canais/duração divergentes e stems obrigatórios. Atualizar `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md` e continuidade.
- Limite deliberado: nesta etapa só WAV PCM terá metadados físicos verificados. FLAC ficará bloqueado até implementação e testes de parser FLAC STREAMINFO; não declarar FLAC validado. Nenhum modelo/engine neural será baixado, instalado ou executado. WhisperX permanece baseline. Nenhuma UI/XAML/player/Holyrics/layout será tocada.
- Ordem: registrar este pré-registro primeiro nas duas branches; implementar Principal; validar diff/testes/CI; espelhar Equipe; CI Equipe. Evitar commits paralelos por `cancel-in-progress`.
- Pendências que não serão marcadas como concluídas por este lote: separador neural real, comparação acústica original-vocals, D2, E1, B2 PT-BR, teste físico Windows/Holyrics. Pontuação permanece 92/100.


## D1b — parser físico WAV PCM implementado; validação em curso (07/12/2026)
- Implementação Principal commit `c8a746f77284a5f536af2c9d4be16c45df5e5e58`.
- Arquivos: novo `src/Lyravoxen.Desktop/Services/WaveAudioMetadataReader.cs`; atualizado `VocalStemManifestValidator.cs`; adicionado ao OfflineTests csproj; Program.cs ampliado com fixtures WAV.
- O leitor streaming valida RIFF/WAVE, tamanho físico do RIFF, limites/padding de chunks, fmt/data únicos, PCM inteiro 8/16/24/32, 1–8 canais, 8–192 kHz, byteRate, blockAlign, frames completos e duração. Não carrega payload de áudio inteiro.
- O validador cruza origem e stems com metadados físicos, exige vocals+instrumental e bloqueia reparse points em segmentos intermediários. FLAC temporariamente bloqueado até parser STREAMINFO independente. Nenhum separador/modelo executado/baixado; WhisperX intacto.
- Testes offline no run #2725 (`47927745669`) passaram; C# static checks passaram; 15 checks cloud concluídos, incluindo Chromium, formulário e página remota móvel. Job cloud-worker-tests terminou SUCCESS. Build Windows dependente `147008454426` está em execução; não declarar CI completa nem artefatos antes do resultado final.
- O ambiente local desta sessão não possui `dotnet`; não foi possível executar a suíte fora do GitHub Actions.
- Não altera XAML/layout, player, Holyrics, engine de alinhamento nem integração do separador. Pontuação continua 92/100; não atribuir pontos por testes sintéticos.
- Próximo passo: aguardar build Windows do #2725. Se SUCCESS, registrar artefatos, espelhar exatamente o código/testes D1b na Equipe e iniciar sua CI. Se falhar, corrigir a causa exata somente na Principal antes de espelhar.


## D1b — CI Principal concluída (07/12/2026)
- Run #2725 / ID `47927745669`: COMPLETED / SUCCESS no SHA de código `c8a746f77284a5f536af2c9d4be16c45df5e5e58`.
- `cloud-worker-tests` e `build` concluídos com sucesso. Testes offline D1b, C# static checks, layout parity, assets, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel passaram. Build Windows Rust, .NET/WPF, asset payload, bundle nativo, uBlock, cue timeline, portable, Windows x64 e installer passaram.
- Artefatos Principal D1b: `Lyravoxen-Principal-Windows-x64` ID `16109081638` (87.953.364 bytes); `Lyravoxen-Principal-Windows-x64-portable` ID `16108331661` (87.954.500 bytes); `Lyravoxen-Principal-Installer-Windows-x64` ID `16109385322` (62.506.145 bytes). Não expirados.
- Próxima ação: espelhar apenas o delta D1b na Equipe, sem substituir seus arquivos/estrutura divergentes, e validar a Equipe antes de avançar D1c.


## D1b — resultado final das duas variantes e pré-registro D1c (07/12/2026)
- D1b Principal: run #2725 / `47927745669` COMPLETED/SUCCESS, código `c8a746f77284a5f536af2c9d4be16c45df5e5e58`. Artefatos Windows x64 `16109081638`, Portable `16108331661`, Installer `16109385322`.
- D1b Equipe: run #2726 / `47929014752` COMPLETED/SUCCESS, código `dd08c973b66b949880b5eb863b52a3f3d165ca8a`. Artefatos Windows x64 `16108142912`, Portable `16106919767`, Installer `16107583925`.
- Ambos os runs aprovaram cloud-worker-tests e build Windows. D1b validou parser WAV PCM físico e cruzamento com manifesto; FLAC permanece bloqueado. Não houve separação neural real, download de pesos ou alteração do WhisperX.
- Pré-registro D1c: implementar `VocalAlignmentComparisonService` como comparador determinístico de duas timelines `WordCue` (mistura original vs stem vocal), usando alinhamento sequencial por LCS de tokens normalizados para preservar ordem e ocorrências repetidas. Relatório: matched/missing/extra, deltas absolutos de início/fim (mediana/P95/máximo), offset inicial/final e drift. Entradas inválidas ou timelines fora de ordem tornam o resultado não comparável.
- O comparador nunca aprova automaticamente, nunca altera perfil/timeline original e sempre marca `RequiresHumanReview=true`. Métricas são comparativas, não probabilidade de acerto. Não criar threshold clínico/de qualidade sem corpus de referência; apresentar métricas para adjudicação humana.
- Arquivos planejados: novo `src/Lyravoxen.Desktop/Services/VocalAlignmentComparisonService.cs`; include no OfflineTests csproj; testes sintéticos no Program.cs para alinhamento com deslocamento, palavras omitidas/extras, refrões/repetições, timelines inválidas e ausência de autoaprovação; atualizar docs D1 e continuidade.
- Sem UI/XAML, player, Holyrics, layouts ou alteração do alinhador WhisperX. Sem engine neural/modelos. D1c é apenas harness comparativo sintético; evidência acústica real continua pendente.
- Ordem: Principal primeiro, CI completa; depois espelhar delta na Equipe e CI completa. Não empilhar pushes concorrentes. Score permanece 92/100.


## D1c — Principal CI/build Windows concluídos (07/12/2026)
- Commit de código: `233fae2c8402974c7c0edfc3c08c69b4a2e00887`. Run #2727 / `47930421114`: COMPLETED / SUCCESS. Cloud tests e build Windows aprovados.
- Cloud: OfflineTests com comparator D1c, C# static checks, Help, AI layout parity, asset integrity, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel aprovados.
- Windows: Rust native engine, .NET/WPF build, payload IA, bundle nativo, uBlock Lite, cue timeline, Portable, Windows x64 e Installer aprovados.
- Artefatos Principal D1c: Windows x64 ID `16109898009` (87.959.577 bytes); Portable ID `16109947922` (87.958.741 bytes); Installer ID `16109459736` (62.515.199 bytes). Não expirados.
- Próxima ação: portar seletivamente o serviço/testes D1c para Equipe e validar CI/build Windows. Não repetir Principal.
- D1c é comparação sintética de timelines; não prova qualidade de separação nem precisão acústica. NeedsReview permanece. Score continua 92/100.


## D1c — resultado final das duas variantes e pré-registro D1d (07/12/2026)
- D1c Principal: run #2727 / `47930421114` COMPLETED/SUCCESS, código `233fae2c8402974c7c0edfc3c08c69b4a2e00887`. Artefatos Windows x64 `16109898009`, Portable `16109947922`, Installer `16109459736`.
- D1c Equipe: run #2728 / `47931926963` COMPLETED/SUCCESS, código `6f7a6edb2ec4d3027a0ab225b443dfd836c52344`. Artefatos Windows x64 `16109633241`, Portable `16109839847`, Installer `16110621510`.
- Cloud tests e build Windows passaram em ambas as variantes. Comparador original-vocal D1c está espelhado e validado; nenhuma timeline é aprovada automaticamente. D1c usa somente fixtures sintéticas, não prova qualidade acústica real.
- Pré-registro D1d: criar `WaveAudioSignalAnalyzer` para análise streaming de WAV PCM validado, com peak, RMS, DC offset, clipping fraction e near-silence fraction. Flags são diagnósticas e nunca invalidam automaticamente um stem nem aprovam sincronismo. Preservar áudio e timeline originais.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs`; include no OfflineTests csproj; fixtures de WAV sintético com silêncio, amplitude saudável e clipping em `Program.cs`; atualizar docs D1 e continuidade.
- Métricas propostas: normalização de amostras PCM 8/16/24/32; clipping em |sample| >= 0.999 e fração >0.1%; near-silence em |sample| <=0.001; DC offset absoluto >0.02; mostly-silent se fração de near-silence >=98% e RMS <=0.003. São heurísticas iniciais de diagnóstico, não thresholds de aceitação musical; documentar como calibráveis e sempre NeedsReview.
- Como o reader atual rejeita WAVE float e codecs comprimidos, NaN/Inf não são representáveis no PCM inteiro suportado; não afirmar detecção de NaN/Inf. FLAC segue bloqueado. Não baixar modelo nem integrar separador neural.
- Sem UI/XAML/player/Holyrics/layout. Ordem Principal → CI completa → Equipe → CI completa. Pontuação permanece 92/100.


## D1d — análise streaming de qualidade do sinal PCM (implementação Principal em CI)
- Novo `src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs` no commit `4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5`. Lê o payload PCM WAV em streaming, sem carregar o áudio inteiro.
- Métricas: peak, RMS, DC offset, fração de amostras clipped e near-silent; flags `clipping`, `dc_offset`, `mostly_silent`. Nenhuma flag bloqueia o stem ou aprova sincronismo automaticamente.
- Decode PCM inteiro 8/16/24/32 bits; usa os metadados validados pelo `WaveAudioMetadataReader`. WAVE float, FLAC e codecs comprimidos continuam bloqueados. Como o suporte atual é PCM inteiro, não declarar detecção de NaN/Inf.
- Heurísticas são diagnósticas/calibráveis, não critérios finais: clipping |sample|>=0.999 e fração >0.1%; near-silence |sample|<=0.001; DC offset abs>0.02; mostly-silent near-silence>=98% e RMS<=0.003.
- Fixtures sintéticas adicionadas: sinal saudável, silêncio e clipping/DC offset.
- CI #2729 / run `47933265198` no SHA acima: OfflineTests e C# static checks já passaram na última consulta; Chromium e gates cloud seguintes ainda estão em execução. Build Windows e artefatos pendentes.
- Nenhum modelo/engine neural executado, nenhum áudio real usado. Score permanece 92/100; NeedsReview permanece obrigatório.


## D2-A — índice de ocorrências lexicais PT-BR (07/12/2026)
- Implementado src/Lyravoxen.Desktop/Services/LyricOccurrenceIndexer.cs, commit 95cd1e7a91bdd4d09d005f3e95322f6ce9eebbc8.
- O serviço tokeniza palavras Unicode, preserva a grafia original e spans de caracteres, atribui índice sequencial e contador de ocorrência por palavra normalizada, removendo diacríticos para comparar formas como Graça/graça. Não atribui timestamps, não identifica fonemas, refrões/estrofes e não estima confiança acústica.
- Projeto OfflineTests compila o novo serviço: commit 3de6e189a50b0f142220e2cb1723ceb093eca97b.
- Testes adicionados para ocorrências repetidas, acentos PT-BR, spans originais e entrada vazia: commit 8d25fee2b71cb4308fea5bb4a79438c587a6b240.
- CI #2738 / run 47938481265 foi observada QUEUED no SHA 3de6e189a50b0f142220e2cb1723ceb093eca97b. Ainda não há aprovação; verificar conclusão e logs antes de continuar.
- O D2-A é somente indexação lexical; não alegar alinhamento fonético nem prontidão acústica. Progresso oficial permanece 92/100.
- A portagem para feature/ai-sync-equipe-right está bloqueada até resolver CI #2736, que permanecia IN_PROGRESS sem atualização desde 22:44:14Z. Não enviar push nessa branch durante a execução.

## D2-A — checkpoint CI #2739 (07/12/2026)
- Run 47938500960, workflow #2739, SHA 8d25fee2b71cb4308fea5bb4a79438c587a6b240, branch feature/ai-sync-original-left.
- Offline media tests SUCCESS, incluindo as assertions novas do LyricOccurrenceIndexer; Help coverage SUCCESS; C# static checks SUCCESS; AI layout parity SUCCESS; asset integrity SUCCESS; WhisperX evaluator SUCCESS; Cloudflare Worker SUCCESS.
- Última consulta: Install Playwright Chromium IN_PROGRESS; Test public request form e Test mobile remote page PENDING; job Windows build ainda não iniciou; nenhum artefato publicado.
- Runs #2737 (SHA 95cd1e7) e #2738 (SHA 3de6e18) foram CANCELLED por commits subsequentes na mesma branch, não representam falhas do código. #2739 contém o SHA final com os testes adicionados.
- D2-A implementado no Principal como indexador lexical de ocorrências, não como fonética/forced alignment. A aprovação completa da CI ainda depende de Playwright e Windows build.
- D1d Equipe run #2736 / 47937188019 continua IN_PROGRESS sem mudança de updated_at desde 22:44:14Z; não fazer push Equipe até status terminal.

## Pré-registro D2-B / D2-C / E1 / S1 / V1 — 07/12/2026

Protocolo obrigatório: seguir `AGENTS.md` e `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`. Escopo Windows exclusivo; Principal e Equipe permanecem em branches separadas; não alterar `main`, não mesclar automaticamente, não mexer nos layouts/XAMLs, não baixar pesos/engines sem aprovação técnica e não declarar precisão acústica sem corpus real.

### Pedido do usuário e intenção desta etapa
- Pedido: avançar o máximo possível nos lotes D2, E1, S1 e V1, após D2-A, mantendo CI sem concorrência e registrando evidências reais.
- Estado de CI observado nesta sessão: D1d Equipe #2736 / run `47937188019` no SHA `cf05a63620b5bbc1a65cc93a7412b088f4f73392` continua `in_progress`; job cloud-worker-tests, sem artefatos. D2-A Principal #2739 / run `47938500960` no SHA `8d25fee2b71cb4308fea5bb4a79438c587a6b240`: cloud-worker-tests SUCCESS e build Windows ainda `in_progress` na etapa Restore; sem artefatos no instante da leitura. Não empilhar novos pushes enquanto esses runs estiverem ativos.
- HEADs documentais consultados: Principal `57cf41e1f1b33cd6a172ac566f31cfbd9c4b5f89`; Equipe `9008fa0088b39b13412b23d99e751835dfda3768`.

### Implementações verificadas
- D2-A Principal: `LyricOccurrenceIndexer.cs` está incluído nos OfflineTests; implementa índice sequencial, contagem de ocorrência por token normalizado, grafia original e offsets de caracteres. CI #2739 é a validação pendente desse SHA.
- Equipe: `LyricOccurrenceIndexer.cs` ainda não existe e o OfflineTests csproj não o inclui; a paridade D2-A permanece incompleta até portagem seletiva e CI Equipe.
- D1c comparator existe nas duas variantes; compara timelines já temporizadas usando LCS lexical e ocorrências ordenadas, mas não executa alinhamento fonético. `RequiresHumanReview` é sempre true.
- D1d Equipe tem fixture self-contained no SHA `cf05a63620b5bbc1a65cc93a7412b088f4f73392`; a CI #2736 ainda não concluiu.
- D2-A não prova fonemas PT-BR, precisão acústica ou timestamps corretos; normalização lexical atual remove diacríticos e reduz a ASCII.

### Lotes planejados (propostas técnicas, não decisão aprovada de comportamento/UI)
- D2-B: introduzir identidade de ocorrência estável por documento/seção/linha/token e preservar mapeamento em refrões repetidos; comparar sequências com LCS determinístico e testes extensos de estrofes repetidas, sem timestamps inferidos.
- D2-C: relatório de omissões/extras, drift inicial/final e por trecho, métricas robustas e estado NeedsReview sempre obrigatório; distinguir medidas de texto/tempo de confiança fonética.
- D2-D: contrato de evidência fonética PT-BR e harness para avaliação por fonema; declarar engine/cobertura apenas após implementação e evidência humana/acústica.
- E1: router de engines em modo sombra: manter resultado original imutável, executar candidatos explicitamente selecionados, comparar resultados, marcar divergências e forçar NeedsReview; nenhuma promoção automática ou substituição silenciosa.
- S1: harness de benchmark reproduzível para corpus autorizado, duas anotações humanas independentes, adjudicação, duas execuções por gravação, mediana/P95/máximo, drift, omissões/extras, precisão/cobertura e regressões. Sem corpus e anotações, relatar “não executado”; não preencher dados sintéticos como benchmark acústico.
- V1: manifesto/registro local de tecnologias e engines com versão, licença, hashes, runtime/compatibilidade, origem e política de atualização/rollback; comparação antes de substituição; downloads de pesos permanecem bloqueados por aprovação técnica.

### Documentos e arquivos previstos
- Alterações planejadas inicialmente em serviços isolados sob `src/Lyravoxen.Desktop/Services/`, testes OfflineTests e estes quatro documentos. Nenhum XAML/layout, player, worker remoto ou integração Holyrics está no escopo.
- A política de release estabelece artefatos por ambas as variantes; workflow atual usa `cancel-in-progress: true`. Primeiro aguardar as CIs já ativas; depois portar/validar uma variante por vez.
- Documentação futura: manter este pré-registro append-only e acrescentar commits, testes, falhas e próximos passos depois de cada lote, sem sobrescrever o histórico.

### Progresso
- Pontuação funcional oficial permanece 92/100. Não subir sem checklist ponderado e evidência acústica humana/física. As pendências acústicas continuam sendo três gravações PT-BR autorizadas, duas anotações independentes por gravação, duas execuções por gravação, adjudicação, métricas e teste físico Windows/Holyrics/projeção.


## Pré-registro E1-A — contrato do roteador em modo sombra (07/12/2026)
Protocolo: ler e cumprir `AGENTS.md` e `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`. Escopo Windows, serviços/testes sem UI. Não alterar layouts/XAML, `main`, player ou integração Holyrics. Não iniciar push em branch com CI ativa.

Pedido do usuário: avançar os lotes E1/S1/V1 mantendo o resultado original, preservando engines e exigindo revisão humana.

Intenção técnica desta etapa: formalizar e testar um roteador *shadow-mode* sem promover nem substituir timelines. O contrato proposto exige:
- Cada execução recebe uma referência de job, texto de referência e snapshot imutável do resultado original.
- Cada candidato tem ID e versão; erro/timeout/resultado inválido permanece como diagnóstico individual e não apaga o original.
- A comparação registra correspondência, omissões, extras, métricas de tempo apenas quando ambos os resultados possuem timestamps válidos e alinhados.
- Divergência lexical, divergência temporal, engine indisponível, timeout ou dado incompleto define `NeedsReview=true`.
- O resultado selecionado para consumo permanece sempre a origem original enquanto não houver adjudicação humana explícita.
- Nenhuma promoção automática, nenhuma mutação do resultado original, nenhum download de pesos e nenhuma confiança fonética inventada.

Proposta de arquivos isolados:
- Novo serviço `src/Lyravoxen.Desktop/Services/LyricEngineShadowRouter.cs`.
- Inclusão explícita no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`.
- Testes de isolamento no `tests/Lyravoxen.OfflineTests/Program.cs`: uma engine; duas engines concordantes; engines divergentes; exceção; lista vazia; timeout/resultado inválido; preservação byte-a-byte/lógica do original; NeedsReview obrigatório; sem promoção.
- A API do roteador será síncrona sobre resultados já produzidos nesta fase, sem gerenciar processo, rede ou instalação. Integração real com processos será fase separada depois de definir contratos de runtime e cancelamento.
- O nome “confidence” não será usado para similarity lexical. Métricas acústicas serão explicitamente não disponíveis até fonte acústica calibrada.

Critérios de aceite previstos:
1. Resultado original é preservado exatamente e retornado como resultado efetivo.
2. Cada engine candidata gera uma observação independente; falhas de uma engine não interrompem as demais.
3. Inconsistência torna NeedsReview obrigatório.
4. Não existe operação de autoaprovação/promote/apply.
5. Testes OfflineTests, C# lint, cloud CI e build Windows devem passar em cada variante.
6. Paridade funcional Principal/Equipe deve ser verificada sem alterar XAML/layout.

Status desta etapa: apenas pré-registro; sem implementação e sem CI própria.

## E1-A — roteador shadow-mode implementado na Principal (07/12/2026)
- Serviço criado: `src/Lyravoxen.Desktop/Services/LyricEngineShadowRouter.cs`.
- Compile Include adicionado ao projeto OfflineTests.
- Testes adicionados a `tests/Lyravoxen.OfflineTests/Program.cs` para acordo sem promoção, preservação/cópia isolada da timeline original, divergência lexical, falha/timeout de candidato e ausência de engines alternativas.
- Commits funcionais: router `3b26aa084ebd0fe4fbdba3a29b4a2290d483e450`; inclusão no csproj `854eecc72b1b29b061ec1a7b77c396d5063cab5d`; testes `36e2a8f42dc2aa3a36c51b10738b92e851e0a1fb`. Blob final de Program.cs: `a1f1eb0952fad5f4b867ab9c71db2609a22fa9df`.
- O serviço não executa engines, não baixa modelos, não promove resultados nem modifica o original. Cada candidato é observado isoladamente e NeedsReview é sempre true.
- Limitação: consome resultados já produzidos; ainda não está integrado à execução de processos reais nem à UI.
- Nenhum build local .NET foi possível nesta sessão; CI D2-A #2739 já estava ativa durante a edição. Não declarar E1-A validado até CI específica após conclusão segura da rodada.

## E1-A — hardening de limite computacional (07/12/2026)
- Revisão estática do novo roteador identificou que o comparador LCS subjacente aloca matriz O(n*m). Para evitar que um resultado candidato muito grande provoque alocação excessiva, foi adicionado limite prévio de 4.000.000 células antes de chamar o comparador.
- Commit: `454b65df3a8994ab1bcc75e0999f3b2439290e47`; arquivo `LyricEngineShadowRouter.cs`.
- Quando o limite é excedido, o candidato recebe observação não utilizável, falha diagnóstica e NeedsReview permanece true; o original continua efetivo.
- Revisão do diff/compilação ainda pendente; não há CI E1-A específica e não atribuir aprovação.

## D2-B — identidade de ocorrências por linha/estrofe (07/12/2026)
- `LyricOccurrenceIndexer.cs` agora acrescenta `LineIndex` e `StanzaIndex` às ocorrências, mantendo os campos anteriores e offsets originais de caracteres. Identidade global de cada token continua sequencial; `OccurrenceNumber` continua contando repetições do mesmo token normalizado ao longo da letra, inclusive refrões repetidos.
- A divisão de estrofes é inferida apenas por linhas em branco; não infere rótulos de seção como [Refrão] ou [Ponte]. Os campos `SectionIndex`/`SectionLabel` permanecem reservados e não são preenchidos, para evitar semântica inventada.
- Testes adicionados: repetição entre estrofes, índice de linha, índice de estrofe, grafia/offsets, LF e CRLF. Testes são lexicais/sintéticos, não evidência fonética ou acústica.
- Commits: indexer `c6d067263343eef98b570830f21450cd57037d33`; teste D2-B `7bad83a574b513140010d39b39065fd8351cb98b`. O comentário do contrato foi posteriormente clarificado em commit separado.
- Ainda precisa de revisão de limite de CRLF, execução dotnet/CI e portagem Equipe. Não declarar D2-B concluído até validação nas duas variantes.

## Fechamento desta rodada — D2-B / E1-A parciais, CI ainda ativa (07/12/2026)
- Não houve merge, alteração de main, XAML ou layout.
- Principal contém E1-A shadow-router e testes, incluindo limite de alocação antes do comparador quadrático. Implementação e testes estão registrados, mas sem build/CI posterior ao conjunto final de commits.
- Principal contém D2-B com LineIndex/StanzaIndex e testes LF/CRLF, repetição em estrofes e offsets. O índice segue lexical; SectionIndex/SectionLabel não são inferidos. Não declarar D2-B aprovado.
- D2-C, D2-D, S1 e V1 não foram implementados nesta rodada. Foram pré-registrados como escopos propostos e exigem trabalho próprio. S1 não pode gerar métricas até receber corpus autorizado e anotações humanas.
- Equipe ainda não contém LyricOccurrenceIndexer.cs nem LyricEngineShadowRouter.cs; OfflineTests.csproj e Program.cs da Equipe não contêm testes desses lotes. Paridade D2-A/D2-B/E1 segue pendente.
- CIs na última checagem: Equipe #2736/run 47937188019 em andamento no SHA cf05a63620b5bbc1a65cc93a7412b088f4f73392; Principal #2739/run 47938500960 em andamento no SHA 8d25fee2b71cb4308fea5bb4a79438c587a6b240. Nenhum artefato dessas execuções foi listado. Não disparar pushes/re-runs por cancel-in-progress true.
- Progress score permanece 92/100. Nenhum incremento autorizado: checklist de validação ponderada, evidências acústicas e aceite físico continuam pendentes.
- Próxima sequência operacional: reconsultar #2736 e #2739; corrigir somente falhas concretas dos logs; quando ambas estiverem terminais, espelhar D2-A/D2-B/E1-A seletivamente na Equipe; validar cada branch sem concorrência; avançar D2-C; criar S1 runner mantendo métricas ausentes até corpus real; implementar V1 registry local sem downloads; definir contrato fonético D2-D sem alegar cobertura não medida.
- Não confundir commits de implementação da Principal com SHAs efetivamente validados pelas CIs pendentes.

## E1-A — validação da timeline original antes dos candidatos (07/12/2026)
- Revisão adicional encontrou cenário em que uma timeline original inválida ainda permitia tentar comparar candidatos. O roteador agora bloqueia a comparação de todos os candidatos quando a origem está inválida, registra cada observação como não utilizável e preserva NeedsReview.
- Commit: 12d6d123fe655f48009b690d28c8e9c52947b071.
- Esta é uma correção baseada em inspeção estática; ainda requer testes de regressão e CI. Não declarar E1-A validado.

## Pré-registro desta continuação — correção D2-B e diagnóstico D2-C (07/12/2026)
Pedido do usuário: avançar mais lotes nesta conversa, preservar o histórico no GitHub e preparar comando de retomada. Sugestão técnica desta etapa: corrigir o cálculo de estrofes para reconhecer linhas vazias LF/CRLF e criar relatório D2-C derivado das comparações já existentes, com omissões/extras por janela e drift temporal observado. Decisão aprovada: manter escopo Windows, sem layouts/XAML, sem main/merge, sem promoção automática, sem métricas acústicas inventadas.
Arquivos planejados na Principal: `LyricOccurrenceIndexer.cs`, novo serviço `VocalAlignmentDiagnosticsService.cs`, `Lyravoxen.OfflineTests.csproj`, `Program.cs`. Após validação estática, portar seletivamente para Equipe sem sobrescrever fixtures próprias. Os relatórios são diagnósticos de timelines previamente temporizadas; não são medição de qualidade acústica.

## Pré-registro V1-A — manifesto local de engines sem download (07/12/2026)
Pedido: avançar o gerenciador de tecnologias V1. Proposta técnica: criar catálogo local declarativo com identidade, versão, origem, licença, SHA-256, runtimes suportados, estado habilitado/desabilitado e metadados de rollback. O componente não instala, baixa, executa ou substitui engines; upgrades são apenas comparações de manifestos e exigem aprovação humana explícita. Arquivos previstos: `TechnologyEngineRegistry.cs`, inclusão no OfflineTests csproj, testes de validação/hash/compatibilidade/comparação/rollback e documentação. Sem alterações de UI, layouts, XAML ou workflow.

## Pré-registro S1-A — avaliador de benchmark com gate humano (07/12/2026)
Pedido: avançar benchmark S1 sem inventar corpus ou resultados. Proposta técnica: criar avaliador puro que só calcula métricas quando recebe, por gravação, duas anotações independentes e adjudicação humana explícita, além de pelo menos duas execuções do motor. Métricas: latência mediana/P95/máxima, omissões/extras, precisão/cobertura lexical e drift temporal comparado à referência adjudicada. O avaliador não cria gravações, não simula resultados de produção, não afirma qualidade acústica. Arquivos planejados: `LyricSyncBenchmarkService.cs`, OfflineTests csproj/Program.cs e portagem Equipe. Testes sintéticos cobrem apenas aritmética/guardas, não benchmark acústico real.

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
- Estado: Principal CI #2824 SUCCESS em `718671c4f63bc66c40380d2deea559f886eef933`; Equipe CI #2826 falhou somente na assertion `controle remoto indica sincronização de identidade exata pronta` de `tests/js/phone.test.mjs` (217 ok, 1 falha). Build Windows Equipe foi skipped por dependência.
- Causa provável confirmada pelo fluxo do teste: aguarda `confirmbox` oculto antes de aguardar o `pollLive()` assíncrono; o elemento já inicia oculto. Ajuste planejado: esperar explicitamente `#nstatus` conter `Sincronização salva pronta` antes das assertions relacionadas.
- Arquivo planejado: `tests/js/phone.test.mjs` somente; aplicar nas duas branches. Não tocar no app, `MainWindow.xaml`, launch screen, navegação ou layout. Após pré-registro, alterar teste e executar CI em cada variante.
- Pendências acústicas e físicas continuam: três gravações autorizadas PT-BR, seis execuções, duas anotações independentes por gravação, adjudicação e teste Windows/Holyrics/projeção. Score 92/100.


## CI #2827 — Principal concluída (2026-12-08)
- HEAD validado: `ef4d30a5cf8edbcd46fb25a3b006de5c1fd82e19`; run `47977281557` / #2827 COMPLETED/SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS.
- Correção Playwright: espera explícita por `#nstatus` conter `Sincronização salva pronta` antes de validar a confirmação; página remota móvel passou. O ajuste foi aplicado nas duas branches.
- Artefatos: Windows x64 ID `16131895342` (88,001,274 bytes); portable ID `16130833757` (88,001,683 bytes); installer ID `16131770147` (62,543,737 bytes). Todos não expirados na consulta.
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
- mVocalToolkit payload corrigido conforme API oficial: service `00fb452c1d0c79815dcbe7114a0ab9e4d29857a1`; progresso/job status `2b4ce00df1160504c8b36657467e4e0556eec26c`; UI `19b7caee736843d7c22be0edd559495404054206` e progresso `ab7bff715e2f925d3dd3a219a28476b36d24aedb`.
- CI Principal #2931 Run 47986979057 — em execução na última consulta.


## Auditoria de compatibilidade PT-BR — catálogo mVocalToolkit e alinhadores locais (2026-12-08)
- Catálogo oficial `Megageorgio/mVocalToolkit-catalog`, commit/blob `62833fcc040693d5cd3461ad6b4765f1698817c5`, contém 57 modelos. A inspeção de todos os engines `sofa`, `hubertfa`, `tifa` não encontrou modelo com idioma `pt`. Os itens portugueses (IDs 45–53) são WFL-ASR/MCFL de segmentação fonética, não alinhadores cantados por palavra. Portanto, mVocalToolkit pode estar instalado e anunciar Portuguese para outras tarefas, mas o catálogo público atual não oferece alinhador SOFA/HubertFA/TIFA PT-BR pronto. Não habilitar Align para pt só porque existe modelo de segmentação.
- `falabrasil/ufpalign` é alinhador fonético para Português Brasileiro (Kaldi), MIT, gera TextGrid multinível (fonemas, sílabas, palavras, transcrição fonética e ortográfica), mas o upstream declara Linux-only e requer Kaldi/Praat. É uma referência brasileira relevante e possível serviço isolado futuro; não é drop-in Windows nem default do app.
- `LoggeL/turbo-lyrics` é o candidato mais forte para benchmark sombra: alinhamento de letra conhecida sobre vocal stem, CTC/Viterbi, VAD e gate de qualidade; registra checkpoint Portuguese `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; código MIT e README declara checkpoints CTC registrados Apache-2.0. Fornece palavras com start/end/score, não exige Whisper para referência conhecida, usa CPU e reporta benchmarks de terceiros em Intel/AMD/Apple recentes. Dependências principais: PyTorch >=2.3, Transformers >=4.40, faster-whisper, soxr, NumPy; README declara primeiro download de aproximadamente 2 GB. O projeto classifica Linux/macOS e CI testa Ubuntu/macOS, não Windows; portanto Windows 10/11, CPU AVX2 e Xeon/i5 precisam smoke test dedicado antes de qualquer distribuição. Não assumir performance/precisão PT-BR cantado com base no benchmark alemão.
- `singhouse/lyricsync` tem biblioteca separada dual MIT/AGPL-3.0-only; a implementação documentada usa modelos CTC ingleses (HuBERT/wav2vec2) e não prova suporte PT-BR. Pode-se estudar conceitos de filler states, Viterbi e fusão; não copiar componentes AGPL para o Lyravoxen sem decisão formal. O app Singhouse é AGPL-3.0.
- Plano recomendado: adaptar turbo-lyrics como engine opcional/isolado (venv separado, CPU, cache e cancelamento) e testar primeiro em modo shadow sobre três gravações cantadas PT-BR autorizadas; manter WhisperX como baseline. Comparar erro mediano/P95, cobertura, omissões/extras, repetições, deriva, RTF, RAM e CPU em Windows real. Só promover se passar gate humano e de hardware. mVocalToolkit fica como catálogo multi-engine e alinhador alternativo onde haja modelo compatível; UFPAlign é rota brasileira de laboratório Linux.
- Nenhum resultado externo substitui corpus próprio, não há evidência ainda de desempenho em louvor PT-BR nem de compatibilidade Windows de turbo-lyrics. Score musical permanece 92/100.
Fontes primárias: https://github.com/Megageorgio/mVocalToolkit-catalog/blob/main/catalog.json ; https://github.com/falabrasil/ufpalign ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse/tree/main/lyricsync .


## A0 Principal aplicado — CI #2940 em validação (2026-12-08)
- Correção em lote único commit `e55938ee6ea808925009e66e2e7054c7eed4d37e`: aliases WPF explícitos (Color, Brushes, Button, TextBox, ListBox, Orientation, OpenFileDialog), qualificação de seis propriedades HorizontalAlignment e imports System.IO nos três serviços. Não alterou XAML/layout Principal.
- Run #2940 / `47994444240`: cloud-worker-tests COMPLETED/SUCCESS; build Windows em andamento na última consulta, etapa Build native adblock engine. Não declarar build aprovado até run terminal e artefatos.
- Equipe A0 já validado no run #2939 / `47994097925`, COMPLETED/SUCCESS, com três artefatos publicados. Não usar esse resultado como prova da Principal.

## Protocolo obrigatório de retomada dinâmica — última compilação enviada pelo usuário
- Quando o usuário iniciar a próxima conversa com a última compilação/log/comando, não assumir que o texto é o HEAD atual. Consultar GitHub Actions para ambas as branches oficiais e localizar o run mais recente por branch e seu `head_sha`; validar run/jobs/status/conclusion, logs do job build e lista de artifacts.
- Ler antes de editar: `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e este comando. O arquivo AI_STUDIO_MASTER_EXECUTION_PLAN.md existe na Equipe; verificar existência na Principal antes de presumir.
- Retomar a partir do SHA mais novo verificado, preservar lotes e resultados já aprovados; não repetir build aprovado sem mudança de código, não usar build de uma branch como prova da outra. Workflow tem `cancel-in-progress: true` por branch: não empilhar push de código enquanto CI estiver ativa.
- Ordem imediata: confirmar #2940 Principal; se verde, auditar os artefatos e paridade com Equipe; se falhar, corrigir somente erros reais do log. Em seguida seguir lote B com engine PT-BR especializada.
- Lote B recomendado: turbo-lyrics como engine opcional isolado, CPU, referência de letra conhecida sobre vocal stem, modo sombra, gate de qualidade, parser WhisperX-compatible e preview NeedsReview; manter WhisperX baseline e mVocalToolkit apenas para modelos realmente compatíveis. Testar Windows antes de distribuir; upstream turbo-lyrics não possui CI Windows.
- Restrições: não tocar `main`, não merge, não alterar Android/APK/DeX, não reverter layout aprovado. Principal = rail esquerdo; Equipe = rail direito. Paridade funcional com portagem seletiva, não copiar XAML.
- Score musical permanece 92/100 até corpus real com três gravações cantadas PT-BR autorizadas, duas anotações independentes e adjudicação por gravação, duas execuções por gravação e aceite físico Windows/Holyrics. Não inventar percentual.

### Comando curto para iniciar a próxima conversa
CONTINUE LYRAVOXEN WINDOWS IA EXATAMENTE DO GITHUB. BUSQUE A ÚLTIMA COMPILAÇÃO DE CADA BRANCH OFICIAL (feature/ai-sync-equipe-right e feature/ai-sync-original-left), IDENTIFIQUE SHA/RUN/STATUS/LOGS/ARTEFATOS E LEIA TODOS OS DOCUMENTOS DE CONTINUIDADE LISTADOS ACIMA. NÃO RECOMECE, NÃO REPITA BUILDS APROVADOS, NÃO TOQUE main/Android/APK/DeX E NÃO ALTERE OS DOIS LAYOUTS. CONCLUA A VALIDAÇÃO A0 NAS DUAS VARIANTES E AVANCE O MÁXIMO DE LOTES REAIS POSSÍVEL, PRIORIZANDO TURBO-LYRICS PT-BR EM MODO SOMBRA, TESTES WINDOWS/CPU, VALIDAÇÃO LEXICAL/ACÚSTICA E REVISÃO HUMANA. ATUALIZE MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md E ROADMAPS APÓS CADA MARCO. MANTENHA O SCORE 92/100 ATÉ EVIDÊNCIA REAL.


## Principal — lote B1 parser turbo-lyrics portado e aprovado (2026-12-08)
- Commit `a30214edceed79d479cefe5812df53f5168b49e7`; run #2943 / `47996007023`: COMPLETED/SUCCESS. OfflineTests, static checks, paridade, worker, formulário, controle remoto e build Windows passaram.
- Artefatos Principal: Windows ID `16140100111`, 88,053,169 bytes, SHA256 `63a00df6c88e86736f2867283518bfa353a7a9115d930b18c3f83d7865c61422`; portable ID `16139112218`, 88,052,576 bytes, SHA256 `f4421e656112d9908a09a8cfdcce34e1433153e11fac23cd4f17f588909c096b`; installer ID `16139007062`, 62,577,780 bytes, SHA256 `d877771aa04edd752fb18c581ce86159c4a86e31a8ed75357f52ce1251906d97`.
- Parser `TurboLyricsAlignmentParser.cs` e os sete cenários offline B1 agora estão nas duas variantes. Resultado permanece preview não destrutivo/NeedsReview; não há integração de runtime turbo-lyrics na Principal ainda.
- Equipe possui serviço B2 `TurboLyricsLocalService.cs` e smoke Windows no commit `cce03748058beff52ab23998567172277008b5cd`; teste Windows run `47996230186` passou carregando o checkpoint CTC em PyTorch CPU. A portagem B2 para Principal aguarda correção FFmpeg PATH, UI e build Equipe verde.
- Score musical permanece 92/100; build e parser sintético não provam precisão em canto PT-BR.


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
- Código J12 Principal: `eb2c33356795b44776b48341b41412a585949a94`.
- Windows build #2957 / run `48002560845`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Principal #2957:
  - Windows x64 ID `16142226537`, 88,077,696 bytes, SHA-256 `3d4a7e41313efa832d40b8a7a6ac0e35515809a0cc574259f2f65f3d87cdeacf`.
  - Portable ID `16141618192`, 88,075,769 bytes, SHA-256 `a382c5daaba03212057f05a6fe0ac4641ef2d169fc2f326fab193d0ae2075474`.
  - Installer ID `16142755793`, 62,600,897 bytes, SHA-256 `593dc48cef9cb94bfeb6abb427a66a201d7fe513ced45b4fd4c7f743963a058e`.
- CPU compatibility Principal #7 / run `48001586006`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.



## J13 — implementação enviada e validação lock-specific em andamento (08/12/2026)
- Código J13 Principal: `49caa80a11acdfeb595ae4a3412f803fb77b3ff6`; adiciona lock Windows CPU exato, recurso embarcado, validação de versões, snapshot `pip freeze --all`, SHA-256 no manifesto schema 2 e detecção de lock/snapshot adulterados.
- Windows build #2959 / run `48005732269`: COMPLETED/SUCCESS, ambos os jobs aprovados. Artefatos:
  - Windows x64 ID `16143042932`, 88,080,607 bytes, SHA-256 `933e758415e9a302ae2e4b17d94c7f8a452b30a98389999c08c2fdd3db88b4c9`.
  - Portable ID `16143950553`, 88,078,642 bytes, SHA-256 `d8618e5bcad43a24a29ee91c97982417cc9840edcb6e320787a34527948d946a`.
  - Installer ID `16142654130`, 62,601,250 bytes, SHA-256 `be542663dfef5a89a46e8e3f86dc2c89ead471e80e8564e9260657d57e164ee0`.
- CPU compatibility #9 / run `48005732171`: SUCCESS, porém ainda executou o workflow antigo (dependências por faixa no Python global), portanto não valida o novo lock.
- Workflow CPU atualizado para consumir o lock no venv aninhado, validar todas as versões e carregar o modelo nesse mesmo ambiente. Commit de workflow: `99f990ecb43f941eed6251e6eef51f20a1ed40df`.
- Execuções lock-specific atuais: Windows build #2961 / `48006545967` e CPU compatibility #11 / `48006545930`, ambas IN_PROGRESS na última consulta. Não marcar J13 concluído até ambas terminarem com sucesso e artefatos serem inspecionados.


## J13 — dependência ausente identificada no lock-specific Windows CPU #10
- CPU compatibility Equipe #10 / run `48006521582` falhou ao carregar CTC porque o lock não continha `typing-extensions==4.16.0`; logs mostram que huggingface-hub 0.36.2 e torch 2.15.0+cpu exigem esse pacote.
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
- Código final Principal: `4a80e120fb9554bb08ec48e421d0bcaebd1136df`.
- CPU compatibility #13 / run `48007473291`: COMPLETED/SUCCESS no venv aninhado, com lock versionado, pip 26.3, `typing-extensions==4.16.0`, validação de todas as versões, pip check, carregamento CTC PT-BR, FFmpeg/WAV e rejeição de silêncio.
- Windows build #2963 / run `48007473252`: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Principal #2963:
  - Windows x64 ID `16144066887`, 88,080,633 bytes, SHA-256 `ab0a4f585f08dd9f16ee33e5219f85df4279747945817c10a3a89c5b2226dc35`.
  - Portable ID `16143587938`, 88,078,628 bytes, SHA-256 `1839e5e8808061a0052a18850d4cb55deaae2ae4bc838f92636d14eeb5f15db4`.
  - Installer ID `16142699877`, 62,600,725 bytes, SHA-256 `6ae2d3293fe97c46a0d9b3f7fd3c5b5de27a5e7221d3e1a7b66008815513f749`.
- Manifest schema 2 registra SHA-256 do lock e snapshot `pip freeze --all`, além do perfil CPython 3.11 / Windows x64 / pip 26.3. `IsPrepared` recusa lock/snapshot ausentes ou alterados.
- O workflow de compatibilidade foi atualizado para usar o mesmo venv aninhado do aplicativo, lock versionado e checagem explícita de exit codes.
- J13 aprovado nas gates CI/CPU; não representa prova de precisão acústica em canto real. Score permanece 92/100.
- Próximo lote: J14 recuperação após interrupção no meio da promoção transacional; pré-registrado, ainda não implementado.



## J14 — correção de compilação pré-registrada (08/12/2026)
- Windows build #2964 / run `48008826211` na Equipe falhou no OfflineTests antes do build Windows: `TurboLyricsRuntimeManifest` expõe a propriedade `Version`, não `EngineVersion`. O novo método `IsRecoverableRuntimePair` usou o nome incorreto.
- Correção limitada: comparar `manifest.Version == EngineVersion`; manter a validação de source commit, modelo, Python, lock e snapshot.
- CPU compatibility Principal #15 / run `48008917352` permanece em execução e não compila o C# helper; acompanhar separadamente.
- Não declarar J14 aprovado até testes offline e Windows build passarem nas duas branches, além de verificar cenários de recuperação.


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


## J19 — revisão do teste de limpeza e recuperação (08/12/2026)
- Base: build #2979 / run `48074223524`, commit `53b1e3f15655b7ecac8bed37a03fe9e1f49d6ec1`, SUCCESS com OfflineTests Ubuntu + Windows/NTFS, build e três artefatos.
- Alterações subsequentes na branch `feature/ai-sync-original-left`: helper de promoção recebeu proteção para não descartar manifesto se a limpeza do diretório falhar; commit `2c6f655a719f3c1f34fb8b37211142d44a52e700`. Teste complementar inicialmente em `a09c4fab5cd7def3d974738147798fabc1a246b0`.
- Windows build #2981 / run `48078852180` falhou no passo OfflineTests Ubuntu; build Windows ficou skipped. Log identificou apenas o assertion recém-adicionado J19, que usou fixture sem manifesto correspondente válido, portanto a recuperação não deveria retornar true.
- Corrigido o fixture em commit `31505c606a6102f1470287303cfd7e094e0b1aa4`: agora o teste modela backup completo com runtime ativo válido e usa PairValid. A nova chamada a workflow runs por SHA retornou vazia; verificar HEAD e disparo CI antes de considerar validado.
- Limitação permanece: não foi feita injeção determinística de falha entre Directory.Delete e File.Delete. Não alegar que o run atual testa esse erro de filesystem. A sequência real de limpeza ainda pode perder a pasta de rollback se Directory.Delete for concluído e File.Delete falhar depois; a mitigação tentada por recriação vazia não restaura payload e precisa ser redesenhada para backup por renomeação/quarentena ou estratégia equivalente antes de fechar J19.
- CI #2979 é válida para J18 anterior, mas J19 não está aprovado. Score musical permanece 92/100. Sem mudanças de UI/layout/player/timeline.


## J19 — correção de fixture e redesenho de limpeza (08/12/2026)
- A CI #2981/run `48078852180` falhou no assertion J19 por fixture incorreto: o estado ativo foi declarado válido, mas o manifesto não correspondia ao marcador do runtime. O build Windows ficou skipped.
- Fixture corrigido em `31505c606a6102f1470287303cfd7e094e0b1aa4`; CI #2982/run `48079063836` foi disparada no SHA corrigido.
- Auditoria posterior rejeitou a mitigação de recriar diretório vazio após remoção parcial: isso não recupera payload antigo. Helper alterado em `88940b32ef154854b4a1c7c981b957567ab8de5c` para primeiro renomear diretório e manifesto de backup para namespace `.cleanup-*` e somente depois excluir; se o pareamento dos nomes falhar, tenta restaurar as entradas `.rollback-*`. Teste adicional de limpeza de par completo em `585d9ac8c39676c13a49066f8576c555b30930ac`.
- Ainda não há teste de injeção de falha real após renomeação parcial nem após a primeira exclusão dentro da quarentena. A limpeza não pode ser marcada aprovada até CI completa/NTFS e revisão desses cenários.
- Próximo passo: verificar Actions para `585d9ac8...`; após CI terminal, auditar logs e artefatos. Não enviar novo push durante CI. Não tocar na variante Equipe ou `main` nesta etapa, pois ela tem HEAD próprio e precisa ser tratada sequencialmente.


## Pré-registro J20 — próxima bateria IA local (08/12/2026)
- J19 continua aguardando CI terminal no run #2985 (`48079373188`), SHA `e17c65ed855d5f35a8b17ed34eedddc9da30f198`; gates C# offline, static, IA parity, source assets, WhisperX evaluator e Cloudflare worker passaram; instalação Playwright Chromium ainda estava ativa e testes de formulário/remote page pendentes.
- Não disparar novos pushes até concluir #2985 porque a branch usa `cancel-in-progress: true`.
- J20 pré-registrado em MEMORIA_CONTINUA.md: revisar propriedade do RuntimeGate em cancelamento/erro, serialização de alinhamento vs preparação, integridade/fingerprint do modelo e rejeição de path traversal. Manter escopo sem UI/layout/player.


## Estado J19 — retenção de rollback fail-safe (08/12/2026)
- Além da proteção na promoção, agora `RecoverInterruptedPromotion` não apaga backup quando runtime ativo é válido. Isso reduz risco de perda do payload antigo por falha entre exclusões.
- Código: `7e63def15d8487c3a71f6d3d7489c72457a4030d`; teste da retenção: `d44fce129c936df424ddb695f1646d754402856b`; memória cronológica em `MEMORIA_CONTINUA.md` seção J19.
- Último CI terminal antes dessas alterações: #2984 falhou por `PairValid` fora de escopo; #2985 (SHA `e17c65e`) passou Ubuntu e NTFS, mas foi substituído por pushes posteriores antes de completar build/artefatos.
- HEAD de código atual `d44fce1`; HEAD documental após este registro. Próxima ação obrigatória: aguardar a CI disparada pelo último commit de código; conferir Ubuntu, NTFS, build, timeline, artefatos Windows/ZIP/installer. Branch é `feature/ai-sync-original-left`; nenhuma alteração em `main`.
- Política agora mantém backups íntegros quando ativo já é válido. Isso pode acumular espaço; retenção/expurgo seguro é pendente. Não existe ainda teste de fault injection entre exclusões; J19 não deve ser chamado de totalmente concluído até uma decisão/teste específico ou documentar explicitamente este limite.


## CI #2987 — ajuste de expectativa J19 (08/12/2026)
- Run #2987 / `48080371640`, SHA `d44fce129c936df424ddb695f1646d754402856b`, falhou apenas no teste antigo de recuperação que ainda esperava limpeza de backup completo quando o ativo era válido. O novo teste de preservação passou; OfflineTests interrompeu antes dos demais jobs.
- Corrigido em `fc61cfc69c81942807be1952d3146527db8e0dd2`: expectativa do cenário de retry agora exige preservar o par rollback completo e íntegro quando ativo já é válido, alinhada à política fail-safe implementada em `7e63def`.
- Novo push deve disparar CI #2988; aguardar e validar antes de novo lote. Não alterar outra branch enquanto concurrency cancela execuções.


## Correção adicional J19 — assertion duplicado restante (08/12/2026)
- Run #2988 / `48080585003` falhou no teste `J19 limpa par de rollback completo...`; log revelou que a asserção antiga permaneceu num segundo fixture `cleanup-retry`, apesar de a primeira ocorrência ter sido atualizada. A asserção nova para preservar backup passou.
- Corrigida a segunda ocorrência no commit `13992c3df99111c3f3d392a243d5e4798409da60`: agora exige `RecoverInterruptedPromotion` retornar false e preservar diretório de backup + manifesto quando runtime ativo já é válido.
- Aguardar CI nova (próximo run #2989 esperado), sem outros pushes de código até ficar terminal.


## Correção J19 — terceiro teste com expectativa antiga (08/12/2026)
- Run #2989 / `48080708105` falhou em `quarantineCleaned`: o teste ainda esperava excluir backup quando runtime ativo era válido. Os dois testes de retenção anteriores passaram.
- Corrigido em `754b9a5d5767a5953dd2615fa5f11ac4c1aadc33`: o cenário `quarantineCleaned` agora exige que o backup de runtime e o manifesto `.rollback-*` permaneçam íntegros, alinhando todos os cenários com a decisão fail-safe.
- Aguardar próximo run #2990 esperado e não empilhar novo código até o resultado terminal.


## Novo escopo — botão único Atualizar acervo (08/12/2026)
- Especificação criada em `docs/ACERVO_UPDATE_SPEC.md` no commit `71c75ffa855d1ac952c4f0069e59ccca78209131`.
- Requisito: um único botão manual, incremental e idempotente; importar apenas novos/alterados; nunca apagar itens ausentes; preservar tempos, IDs internos, pastas, mídias e rascunhos; resumo final de novas/alteradas/iguais/pendentes/erros.
- Holyrics: documentação oficial confirma `GetSongs` (v2.21+) e `GetLyrics`/`GetSong` (v2.19+), com slides, descrições, ordem, autor e copyright. Requer adicionar permissões explícitas ao token e fazer teste de leitura local.
- Louvor JA: o exporter público encontrado só comprova tabela SQLite `MUSICAS(id,nome,album,url_instrumental)` e endpoint `open-song` para acionar reprodução; não prova que o texto da letra esteja acessível. Não alegar importação de letras até localizar API de leitura ou exportação autorizada.
- Direitos: não há licença geral verificada para redistribuir os cinco hinários. Harpa Cristã e Cantor Cristão têm itens individuais em domínio público, mas não autorização para scraping/cópia em massa. Hinário para o Culto Cristão, Novo Cântico e Hinário Adventista exigem autorização/avaliação de edição; CPB reserva direitos sobre a plataforma adventista. Fonte por item/licença precisa ser preservada.
- CI #2990 ainda em andamento no momento da auditoria: Ubuntu OfflineTests, static checks, IA parity, assets, Cloudflare, Chromium e formulário público passaram; mobile remote page estava em execução. Não iniciar push de código até #2990 terminal por cancel-in-progress. O commit da spec é apenas Markdown e não cancela o workflow.
- Próximo: finalizar #2990; depois implementar GetSongs/GetLyrics + sincronizador transacional/deduplicação no código, testes unitários específicos e um único botão. Resolver a fonte de letras do Louvor JA com evidência, não por suposição. Implementação não concluída.


## Pré-registro J20 — propriedade do gate e confinamento do modelo (08/12/2026)
- Pedido do usuário preservado: prioridade principal continua sendo sincronização automática de letra com áudio/vídeo pela IA e conclusão/validação da aba de IA. O botão "Atualizar acervo" é complementar e não reordena essas prioridades.
- CI #2990 / run 48080841978 concluiu COMPLETED/SUCCESS no SHA de código/testes `754b9a5d5767a5953dd2615fa5f11ac4c1aadc33`. Ubuntu cloud-worker-tests e Windows build passaram; artefatos Windows x64, portable e installer publicados. Commits documentais posteriores `71c75ff` e `dcc7526` registram apenas o escopo complementar do acervo.
- J20: fortalecer propriedade explícita do RuntimeGate compartilhado por preparação e alinhamento Turbo-Lyrics; garantir cancelamento antes da aquisição não libera semáforo alheio e liberação ocorre exatamente uma vez. A auditoria inicial mostrou que WaitAsync antes do try atual já evita liberar quando a espera cancela; a mudança será uma abstração lease testável, não uma correção de bug já comprovado.
- J20: centralizar validação do caminho relativo do modelo, rejeitar caminhos absolutos, segmentos "."/"..", raiz ou escape de DataRoot e componentes reparse point; preservar verificação SHA-256 já existente e adicionar testes determinísticos para traversal/fingerprint.
- Escopo de código planejado: novo helper de lease assíncrono, novo guard de caminho de runtime, TurboLyricsLocalService.cs, OfflineTests csproj/Program.cs. Sem XAML, layout, player, timeline, Android/APK, main ou alterações no acervo.
- Critérios: testes offline para cancelamento pré-aquisição, cancelamento enquanto aguarda, lease idempotente, serialização de uso do gate, caminho relativo válido, traversal e raiz proibida; depois CI completa Windows/NTFS e artefatos Principal. Portar seletivamente para Equipe após validação Principal, preservando seu layout.
- Score musical permanece 92/100: CI sintética e integridade de runtime não substituem corpus cantado PT-BR autorizado, duas anotações independentes/adjudicação e aceite físico Windows/Holyrics.


## J20 — resultado da primeira CI e correção do harness (08/12/2026)
- Run Windows #2991 / `48082992706`, SHA `956aef212cbca6fea7047877f7f031b879afcb7a`: falhou no primeiro passo `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`, erro CS1529 em `Program.cs(1273,1)`. Causa exata: diretiva `using Lyravoxen.Services;` duplicada inserida após declarações locais; o arquivo já importa o namespace no início. O job Windows build foi skipped por dependência do job cloud.
- Correção mínima preparada: remover apenas a diretiva redundante; os novos testes e os dois helpers permanecem. Nenhuma mudança em UI, player, timeline ou algoritmo de sincronização.
- Turbo-Lyrics Windows CPU Compatibility #18 / run `48082992711` no mesmo SHA permanece independente e em andamento; workflow declara `cancel-in-progress: false`, portanto a correção do harness não interrompe essa prova de compatibilidade.
- J20 permanece em validação: aguardar a CI seguinte com OfflineTests, C# static checks, AI parity, build Windows, cue timeline e artefatos. Não atribuir sucesso ao run #2991.
- Score musical continua 92/100; a alteração é confiabilidade de runtime/test harness, não evidência acústica.


## J20 — CI corrigida e estado intermediário (08/12/2026)
- Correção do harness commitada em `77aa986c4a10759b577bd813dcadbf1d0d60a88a`: removida a diretiva using duplicada de `Program.cs`; o namespace já estava importado no topo. O erro CS1529 do run #2991 foi endereçado sem mudar lógica funcional.
- Turbo-Lyrics Windows CPU Compatibility #18 / run `48082992711` terminou COMPLETED/SUCCESS no SHA `956aef212cbca6fea7047877f7f031b879afcb7a`. Log confirma `TURBO_LYRICS_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`; compatibilidade básica Windows CPU aprovada, sem prova de precisão em canto real.
- Windows build #2992 / run `48083482671`, SHA `77aa986c4a10759b577bd813dcadbf1d0d60a88a`, continua IN_PROGRESS. Já passaram: OfflineTests (incluindo J20), Help coverage, C# static checks, AI layout parity, source assets/worker payload, WhisperX evaluator diagnostics e Cloudflare Worker. Na última consulta, `Install Playwright Chromium` estava em andamento; formulário público e controle remoto móvel ainda pendentes; job Windows build ainda não iniciou. Nenhum artefato deste SHA confirmado.
- Não fazer novo push de código na Principal enquanto #2992 estiver ativo; workflow usa cancel-in-progress=true. Atualização documental não aciona Windows build por paths-ignore de Markdown.
- J20 permanece parcialmente validado: helpers de lease/path e testes offline passaram no Ubuntu; aguardar Chromium, job Windows/NTFS, build, timeline e três artefatos antes de fechar.
- Próxima portagem: depois da validação Principal, integrar J19 fail-safe + J20 nas duas branches oficiais com portagem seletiva; a Equipe ainda está em J18 e não contém o J19/J20 atualizados.
- Prioridade mantida: sincronização automática IA letra-vídeo e aba IA; botão Atualizar acervo é backlog complementar documentado, não substitui nem reordena as prioridades. Score musical 92/100.


## Pré-registro J21 — integridade do corpus acústico e caminho local (08/12/2026)
- Prioridade do usuário reafirmada: sincronização automática IA letra-vídeo e aba IA são o trabalho central; Atualizar acervo é melhoria complementar.
- J20 / Windows build #2992 / run 48083482671, SHA 77aa986c4a10759b577bd813dcadbf1d0d60a88a: job Ubuntu concluiu SUCCESS, incluindo OfflineTests, C# lint, paridade IA Principal, assets, evaluator, Cloudflare Worker, Playwright Chromium, formulário público e controle remoto móvel. Job Windows passou nos OfflineTests transacionais/NTFS; no último poll, Build native adblock engine estava em andamento. Aguardar build, cue timeline, ZIP, installer e uploads. Não iniciar push de código enquanto run ativa (cancel-in-progress=true).
- Auditoria adicional identificou lacuna no BenchmarkCorpusManifestValidator: os testes S1-B usam o mesmo SHA-256 e o mesmo arquivo para as três gravações, e o validador aceita o corpus. Isso contradiz o requisito de três gravações distintas.
- J21 (próximo lote de código após #2992 terminal): exigir três SHA-256 distintos e caminhos distintos; rejeitar caminhos relativos vazios, rooted/traversal e escapes; validar reparse points/symlinks em cada diretório intermediário e no root; usar comparação de caminho sensível ao sistema operacional; tratar entradas nulas/malformadas sem NullReferenceException. Atualizar fixture para três WAVs distintos com hashes calculados.
- Testes J21: corpus válido com três WAVs distintos; duplicata exata de hash; caminho repetido; traversal ../; diretório intermediário symlink/reparse point apontando para fora; root reparse point; manifesto/recordings nulos ou vazios; hash adulterado.
- Não alterar a origem dos arquivos, não commitar áudio ou letras protegidas. Hashes distintos só rejeitam duplicatas byte a byte; reencodes da mesma gravação ainda exigem confirmação humana de independência musical e autorização.
- J22 proposto: fluxo de aceite real dentro da aba IA, sem terminal visível, para selecionar três gravações autorizadas e letras exatas, executar duas rodadas por gravação, exportar pacote de evidências local e importar anotações independentes/adjudicadas. Preservar dados no computador do usuário; nenhum áudio/letra deve ser enviado ao GitHub.
- Pontuação permanece 92/100: 6 pontos de avaliação acústica real e 2 pontos de aceite físico Windows/Holyrics ainda não concedidos. O runner/benchmark e testes sintéticos não substituem gravações autorizadas, anotações independentes e projeção física.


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

SYNC-S1 implementa metadados de seção em LyricOccurrenceIndexer: marcadores conhecidos deixam de ser tokens cantados; cada passagem por verso/refrão recebe índice próprio; ocorrências repetidas preservam ordem e offsets. A primeira execução expôs falha no reconhecimento de marcadores; corrigida por parser delimitador simples e fixture CRLF real. Principal HEAD 258e111 contém a correção, mas ainda necessita CI completa; run #3026 (48151486374) falhou no SHA antigo 5f454710. Equipe HEAD 4c547fa está em validação no run #3025 (48151359008): cloud-worker-tests SUCCESS e build Windows em andamento no momento deste registro.

Pesquisa global registrada em docs/AI_SYNC_GLOBAL_TECHNOLOGY_RESEARCH_2026-12-08.md. Qwen3-ASR declara suporte a canto/música com BGM e Português; Qwen3-ForcedAligner suporta Português, mas o upstream o descreve para fala, então exige validação específica em canto. Singhouse/lyricsync e AutoKaraoke são referências de arquitetura com revisão de licenças obrigatória. Nenhum código externo foi copiado.

Lacunas: mVocalToolkit e Turbo-Lyrics continuam separados em modo sombra; não há separador neural integrado; Qwen3-ASR/ForcedAligner ainda não executam no app; chat local precisa smoke test de inferência real/histórico/offline; atualização por pacote offline e rollback pendentes; corpus cantado PT-BR e aceite físico Windows/Holyrics pendentes.

Score musical oficial permanece 92/100; nenhuma pontuação adicional por CI sintética, pesquisa ou parser. Próximas etapas: fechar CI dos dois SHAs; propagar SectionLabel até a prévia de alinhamento; criar smoke test real do chat local; depois integrar pipeline de múltiplas IAs e stems.


## 08/12/2026 — SYNC-S2 e chat local com inferência real

### Validações concluídas na Principal
- SYNC-S1/SYNC-S2: run #3027, ID 48152625433, SHA 925e4633330eb1782ba96919916a31ce3ed4cfad, cloud-worker-tests SUCCESS e Windows build SUCCESS. A prévia Turbo-Lyrics carrega SectionIndex/SectionLabel para cada ocorrência, inclusive refrão repetido.
- Turbo-Lyrics Windows CPU: run #23, ID 48152625495, SUCCESS. O log confirma criação do ambiente Python isolado, instalação do lock, carregamento do checkpoint CTC em CPU, decodificação WAV por FFmpeg e rejeição do controle negativo de silêncio.
- Chat Qwen3 local: run #3030, ID 48154056945, SHA ecd2dddea32cd561a63c2ac963a445dd5fa892dc, cloud-worker-tests SUCCESS e build SUCCESS.
- O smoke test executou o LocalChatRuntimeService real. Runtime llama.cpp: SHA-256 19dacdc381efc6791e5100e12ffa7708591a4c2ef22fac3149d135e0e036df26, 25.640.500 bytes. Modelo Qwen3-0.6B Q4_K_M: SHA-256 b0638f08417a2d3c8652760462eb5407c6e30173cf9608ad0820757a281eea0e, 396.704.416 bytes. O servidor local gerou LYRAVOXEN_LOCAL_OK e o teste recuperou pergunta/resposta do histórico.
- Esta execução baixou e verificou os artefatos antes da inferência. Ainda não bloqueou a rede durante a inferência; um smoke complementar com firewall/saída externa bloqueada continua pendente.

### Equipe
- SYNC-S1/SYNC-S2: run #3029, ID 48152824936, SHA 1d5918984037722f0c746e55c74da3837ebdd2d3, cloud-worker-tests SUCCESS e Windows build SUCCESS.
- Turbo-Lyrics Windows CPU: run #24, ID 48152679925, SUCCESS; carregamento do modelo, FFmpeg e controle negativo de silêncio aprovados.
- Chat Qwen3 local: run #3032, ID 48154776947, SHA f8579665b2c4e6f21c339794c51bdd7729cfcb29. Cloud-worker-tests SUCCESS; o smoke de inferência real e histórico avançou para as etapas finais do build. Resultado final e artefatos devem ser confirmados antes de marcar a variante como concluída.
- Falha intermediária #3031: duplicidade de DataRoot no shim de testes. Corrigida preservando o caminho WhisperX original como fallback e permitindo override pelo ambiente de teste.

### SYNC-S3 — pré-registro do próximo lote
Objetivo: transportar identidade de ocorrência até WordCue e comparar motores por WordIndex/SectionIndex, em vez de depender apenas de LCS textual quando há palavras repetidas.
- WordCue receberá metadados opcionais e compatíveis com arquivos antigos: WordIndex, OccurrenceNumber, LineIndex, StanzaIndex, SectionIndex e SectionLabel.
- TurboLyricsAlignmentParser e MVocalToolkitResultParser preencherão esses campos somente quando a sequência lexical da letra de referência coincidir exatamente e a contagem de cues for válida.
- VocalAlignmentComparisonService usará identidade explícita quando ambos os timelines a possuírem; o LCS permanece como fallback legado e nunca autoriza promoção.
- LyricEngineShadowRouter.CloneCue deve preservar todos os metadados.
- Teste obrigatório: quando duas palavras iguais aparecem em ocorrências distintas e uma engine omite a primeira, a comparação deve associar a segunda ocorrência ao WordIndex correto, sem deslocar o refrão.
- NeedsReview e bloqueio de promoção permanecem ativos. Este lote não habilita projeção automática.

### Pontuação e pendências
Score musical oficial permanece 92/100. SYNC-S1/SYNC-S2, carregamento de modelo e chat local não substituem benchmark acústico cantado PT-BR nem aceite físico Windows/Holyrics. Pendentes: rede bloqueada durante inferência local; orquestração real entre mVocalToolkit/Turbo-Lyrics/Qwen3; Qwen3-ASR/ForcedAligner executados no app; separação vocal real; pacote offline de atualização com hash/compatibilidade/rollback; benchmark PT-BR autorizado.


## Correção técnica do pré-registro SYNC-S3 — 08/12/2026

A inspeção comparativa das variantes encontrou um contrato de identidade de ocorrência já implementado na Equipe, mas ausente na Principal. O próximo lote deve portar esse contrato existente, não criar um segundo esquema numérico concorrente.

Contrato canônico em WordCue:
- SectionId: identidade estável da seção (por exemplo, refrao).
- OccurrenceId: identidade da passagem específica da seção (por exemplo, refrao_02 e refrao_03).
- Layer: camada vocal (lead como padrão para a letra de referência; backing/adlib quando explicitamente informado).

Implementação SYNC-S3:
1. Estender LyricWordOccurrence/LyricOccurrenceIndexer para gerar SectionId e OccurrenceId determinísticos a partir de SectionLabel e SectionIndex, preservando WordIndex/OccurrenceNumber numéricos no indexador.
2. TurboLyricsAlignmentParser e MVocalToolkitResultParser devem transferir SectionId/OccurrenceId/Layer para cada WordCue somente quando a correspondência lexical e a contagem de cues forem exatas.
3. Portar para Principal a comparação por identidade de ocorrência que já existe na Equipe (SectionId + OccurrenceId + Layer + token); manter LCS textual apenas para timelines legadas sem identidade.
4. LyricEngineShadowRouter.CloneCue deve preservar SectionId, OccurrenceId e Layer.
5. Adicionar teste de repetição de refrão em que a primeira ocorrência idêntica é omitida; a segunda deve continuar associada a occurrence_id correto. Testar também divergência de Layer.
6. Nenhuma promoção automática: NeedsReview continua obrigatório.

### Correção do teste offline estrito
Run #3033 / 48155987376 falhou apenas na criação da regra de firewall: o Windows rejeitou a notação de intervalo IP usada em RemoteAddress. SHA dos artefatos e cache do modelo foram confirmados antes da falha; o teste de inferência não chegou a executar nessa tentativa. O lote #3034 usa CIDR válidos e está em andamento. Após aprovação na Principal, aplicar a mesma regra na Equipe.

O score musical permanece 92/100. A falha de sintaxe do firewall não altera a evidência positiva de inferência local já obtida em #3030/#3032.


## Atualização do teste offline estrito — 08/12/2026

- Run #3033 falhou porque a sintaxe de intervalo IP foi rejeitada pelo New-NetFirewallRule.
- Run #3034 também falhou: o cmdlet rejeitou os prefixos CIDR. Runtime e modelo continuaram com SHA-256 confirmados; o smoke não chegou à inferência.
- Run #3035 usa os grupos nativos RemoteAddress "Internet" e "Internet6", preservando o loopback local. Resultado pendente.
- Não declarar o teste offline estrito aprovado até o run #3035 concluir com inferência Qwen3 e histórico recuperado enquanto a saída externa estiver bloqueada.


## Resultado final do teste offline estrito — 08/12/2026

Run #3035 / 48157631054 / SHA 63af0dd14080f7eeb6b4e2a35cca2f2e17074789 concluiu SUCCESS em cloud-worker-tests e Windows build.

Evidência no log:
- OFFLINE_EGRESS_BLOCK_ACTIVE para llama-server.exe, dotnet.exe e pwsh.exe.
- OFFLINE_NETWORK_EGRESS_BLOCKED_OK.
- LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN_LOCAL_OK.
- SHA-256 do runtime e do Qwen3-0.6B verificados antes de bloquear a saída externa.
- O teste de histórico local também foi executado pelo smoke harness.

Artefatos:
- Windows x64: 16213847209 (88.11 MB).
- Portable ZIP: 16214642850 (88.11 MB).
- Instalador: 16213772354 (62.62 MB).

A Principal agora tem evidência automatizada de inferência Qwen3 local com saída externa bloqueada. Repetir o mesmo teste na Equipe é obrigatório antes de marcar a capacidade offline como validada nas duas variantes.


## Retomada e arquitetura — run #3037 + continuidade IA híbrida/sincronismo (08/12/2026)

### Build de referência desta retomada
- Run #3037, ID `48159650957`, branch `feature/ai-sync-original-left`, SHA `6fcf9389aab707fb5aa0c16211f4cc111626a837`, completed/success.
- Jobs `cloud-worker-tests` e `build`: SUCCESS.
- Commit `fix(test): separate baseline and sectioned lyric fixtures` alterou somente fixtures em `tests/Lyravoxen.OfflineTests/Program.cs`: Turbo-Lyrics usa referência sem cabeçalhos; mVocalToolkit usa referência sectioned. É separação de cenários de teste, não prova de alinhamento acústico.
- O SHA consultado da branch correspondia ao SHA do run no momento da retomada.

### Registro das explicações e decisões de arquitetura
- Ao Vivo, Próxima Música e Pedidos são três entradas para o mesmo pipeline de sincronismo, não três engines divergentes.
- Cada áudio/timeline deve estar vinculado à identidade exata da gravação (Video ID/origem, hash do áudio, hash da letra, versão de modelo/engine e parâmetros). Mesmo título/artista não comprova mesma gravação.
- O pipeline resolve letra, reconhece áudio, alinha texto, compara sinais e estrutura, valida cues, grava proveniência e gera estados explícitos. Divergência relevante => NeedsReview; nunca inventar timestamp nem marcar como sincronizado sem evidência.
- Ao Vivo prepara a timeline ao carregar; durante playback acompanha a posição real do player, seek, pause/resume e drift.
- Próxima Música prepara antecipadamente e só reutiliza cache da mesma gravação e letra exatas.
- Pedidos entra pela fila pública, resolve identidade e letra, passa pelo mesmo pipeline e usa estados recebido/identificado/letra localizada/em preparação/validado/precisa revisão/pronto/erro.
- Integração das três rotas precisa ser auditada no código real antes de dizer que está pronta.

### Estado atualizado de tecnologias — evidência vs pesquisa
- Whisper.NET/Whisper: ASR existente.
- WhisperX/forced alignment: integração existente no fluxo atual.
- WordCueAligner/timeline: infraestrutura existente e testes lexicais/temporais.
- mVocalToolkit, SOFA, HuBERTFA, TIFA, MCFL/mRefiner, MFA, turbo-lyrics/CTC, Demucs, librosa, whisper.cpp e Basic Pitch: tecnologias pesquisadas/candidatas; não declarar todas integradas. Executar benchmark comparativo no mesmo corpus cantado PT-BR e revisar licenças de código, pesos e dados.
- Não fazer média cega de motores. Criar/adotar contrato comum de engine/adaptadores apenas depois de auditar a arquitetura atual; orquestrador compara cobertura, fonemas, fronteiras, repetições, onsets e drift. Sem consenso validado => NeedsReview.
- Não confundir cobertura lexical com confiança acústica. Modelos treinados em fala não devem ser presumidos eficazes em canto.
- O comando completo recebeu adendo em `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md`, commit documental `708af78301acde04627bdc28744c75fde152dd70` na branch Principal.

### IA híbrida
- Há nova evidência anterior ao run #3037: Principal run #3030 testou LocalChatRuntimeService com llama.cpp e Qwen3-0.6B Q4_K_M; inferência local e histórico passaram, mas o smoke inicial não bloqueava rede.
- Principal run #3035 / `48157631054` / SHA `63af0dd14080f7eeb6b4e2a35cca2f2e17074789` concluiu SUCCESS nos jobs cloud-worker-tests e Windows build. Logs registraram bloqueio de saída externa para llama-server.exe/dotnet.exe/pwsh.exe, `OFFLINE_NETWORK_EGRESS_BLOCKED_OK`, inferência local `LOCAL_CHAT_INFERENCE_OK: LYRAVOXEN_LOCAL_OK` e teste de histórico.
- Isto comprova um smoke automatizado de chat local offline na Principal para esse runtime/modelo; não comprova respostas amplas de alta precisão, geração visual, áudio/voz ou paridade offline na Equipe.
- Equipe ainda precisa repetir o teste offline estrito. Não marcar paridade completa.
- Biblioteca offline e pesquisa WebView2 existem. Geração gerenciada de imagem/vídeo continua sem comprovação ponta a ponta no inventário anterior.
- Runtime visual e motor musical devem permanecer isolados; detectar CPU/RAM/GPU/VRAM/disco e explicar limitações; sem download grande sem consentimento; atualizar por staging/hash/licença/rollback.

### Pontuação e gates
- Motor musical oficial permanece 92/100.
- 6 pontos acústicos: três gravações autorizadas PT-BR, letras exatas, duas anotações independentes por faixa, adjudicação, duas execuções e métricas de cobertura/omissões/extras/erro temporal mediana-P95-máximo/drift/CPU/RAM/duração.
- 2 pontos físicos: Windows 10/11, CPU antiga/alvo, playback/seek/pause/resume e projeção Holyrics.
- Run #3037 não soma pontos. Não declarar 100% por sucesso de CI ou integração técnica isolada.

### Pesquisa avançada solicitada
- Fazer pesquisa aprofundada em documentação oficial, repositórios abertos, papers, benchmarks públicos, APIs e formatos públicos autorizados, registrando licença, versão, pesos, dados, dependências, hardware, segurança e benchmark reprodutível.
- A solicitação do usuário por Dark Web foi registrada como desejo por pesquisa técnica mais abrangente. Não acessar Dark Web/mercados clandestinos nem baixar código, modelos, dumps, credenciais ou dados não autorizados; isso não é necessário para pesquisa de engenharia robusta e aumenta riscos para máquina e projeto.
- Engenharia reversa somente para interoperabilidade lícita e interfaces autorizadas; nunca contornar DRM, login, paywall, licença, rate limit, endpoint privado ou proteção técnica.

### Próximas ações
1. Consultar HEADs e CIs atuais nas branches Principal e Equipe; não pressupor que a última execução recebida é sempre a última execução global.
2. Ler documentos reais e verificar existência. Priorizar `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_MULTIMODAL_AND_SYNC_QUALITY_ROADMAP.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e comando completo.
3. Continuar do código atual; auditar Ao Vivo/Próxima/Pedidos e o estado de SYNC-S3 antes de criar novos adaptadores ou lotes.
4. Verificar branches/estado do teste offline estrito e executar paridade na Equipe sem alterar main/layouts.
5. Implementar e testar um pipeline comum incrementalmente; depois benchmark acústico B2.
6. Atualizar cronologia, pontuação e comando em ambas as branches apenas com resultados realmente comprovados.


## Pré-registro N1 — iniciar preparação IA ao selecionar Próxima Música e Pedidos (08/12/2026)

### Evidência da auditoria
- HEAD documental atual antes do lote: `884a243be538a28831a63c5bfb345695f41c6749`; último build de código #3037 validou SHA `6fcf9389aab707fb5aa0c16211f4cc111626a837`.
- `PrepareNext_Click` em `MainWindow.xaml.cs` identifica e persiste o Video ID, mas não submete imediatamente a música a `AiPreparationCoordinator`; a descoberta de letra ocorre apenas quando `LoadVideoAsync` inicia a reprodução.
- `PrepareRequestAsNext` em `MainWindow.Requests.cs` define a próxima faixa, mas também não promove imediatamente a descoberta/preparação de letra ao coordenador.
- A rota Ao Vivo já passa por `PrepareAiLyricsAsync(videoId, CurrentPlayback)` dentro de `LoadVideoAsync`; `AiPreparationCoordinator` oferece single-flight e prioridade NextTrack/Request.
- Limite conhecido: este coordenador atualmente prepara descoberta/prévia de letra e perfis locais; não deve ser descrito como execução automática garantida de Turbo-Lyrics/WhisperX acústico end-to-end. Este lote fecha apenas o gatilho de preparação antecipada já suportado.

### Objetivo funcional do lote
- Ao selecionar Preparar na aba Próxima Música, submeter a faixa ao mesmo coordenador com prioridade `NextTrack`, sem interromper a faixa atual.
- Ao escolher Preparar próxima em um pedido com Video ID válido, submeter a mesma identidade com prioridade `Request` ou promover para `NextTrack` quando o pedido virar a próxima faixa; o single-flight deve reutilizar o trabalho já existente.
- O clique em Tocar próxima deve reutilizar o resultado em andamento/concluído e não criar uma segunda tarefa concorrente.
- Falha na descoberta não pode impedir a reprodução; exibir status NeedsReview/Failed e manter os caminhos manuais existentes.
- Offline não faz chamadas de rede; respeitar `_aiPreparationMode` e a política já existente.

### Arquivos planejados
- Principal: `src/Lyravoxen.Desktop/MainWindow.xaml.cs`, `src/Lyravoxen.Desktop/MainWindow.Requests.cs`, testes estáticos/harness de rota e documentação.
- Equipe: portar seletivamente o mesmo comportamento funcional depois da validação Principal, sem tocar no XAML/geometria.
- Não alterar serviços de player, layouts, projeto Android, `main` ou outras abas.

### Critérios de aceite
- Preparar Próxima gera status com prioridade NextTrack e mantém player atual inalterado.
- Pedido preparado gera status com prioridade Request/NextTrack, e seleção duplicada do mesmo Video ID compartilha single-flight.
- Tocar próxima mantém caminho existente e a análise não bloqueia o playback.
- Offline não executa lookup online; Hybrid/Online seguem política atual.
- Testes de regressão/estáticos e CI Windows verde nos dois branches; quatro artefatos verificados antes de anunciar entrega completa.
- Score musical permanece 92/100; este lote não prova alinhamento acústico nem acrescenta pontos.

### Próxima ação
Implementar a submissão antecipada com tratamento de exceções não bloqueante, inspecionar como `GetPreparedLyricsPreviewForPlaybackAsync` consome tarefas/caches para evitar duplicação, adicionar testes de rota, validar Principal e depois portar Equipe.


## Pré-registro N2 — endurecer elegibilidade do benchmark humano/acústico (08/12/2026)

### Achado de auditoria
`LyricSyncBenchmarkService.AnalyzeRecording` conta IDs distintos de anotadores, mas não valida as timelines fornecidas por cada anotação independente, não exige identidade independente do adjudicador, e aceita execuções sem identidade completa/RunId duplicado. Isso pode tornar um benchmark elegível com evidência humana estruturalmente inválida.

### Alteração planejada
- Tratar entradas nulas/malformadas sem NullReferenceException.
- Exigir no mínimo dois anotadores independentes com IDs não vazios e distintos.
- Exigir exatamente uma adjudicação com ID próprio, não compartilhado com os anotadores.
- Validar cada timeline humana com `WordCueTimelineValidator`; comparar cada anotação com a adjudicada para confirmar comparabilidade estrutural, sem impor concordância temporal artificial nem transformar divergência em aprovação.
- Exigir pelo menos duas execuções com RunId/EngineId/EngineVersion completos, RunId único e cues comparáveis; manter uma única versão de engine por gravação.
- Continuar retornando Eligible=false e métricas nulas se qualquer gate falhar.

### Testes planejados
- Caso válido existente permanece válido.
- Timeline de anotador vazia/inválida => inelegível.
- IDs de anotador repetidos => contagem insuficiente.
- Adjudicador com ID ausente ou compartilhado => inelegível.
- RunId duplicado, identidade de engine incompleta, cues nulos/inválidos => inelegível.
- Garantir que falhas não geram métricas parciais.

### Arquivos
- `src/Lyravoxen.Desktop/Services/LyricSyncBenchmarkService.cs`
- `tests/Lyravoxen.OfflineTests/Program.cs`
- `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`
- Portagem seletiva idêntica na branch Equipe; nenhum XAML/layout, player, Android ou main.

### Critério
CI completa para SHA exato nas duas variantes; score permanece 92/100. O lote melhora a integridade do gate de avaliação, mas não representa benchmark PT-BR real nem pontos acústicos.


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


## Resultado N2 + N4 — Principal (08/12/2026)
- N2 final code/test SHA `94732c0820ec1b6cf26b98fd4bfbcb0720f2fb29`; Windows build #3042 / run `48162671876` SUCCESS. cloud-worker-tests e build SUCCESS; Windows x64 artifact `16219650925`, portable `16220180877`, installer `16220296423`.
- N2 confirmou testes offline, C# static checks e build completos. A pontuação musical permanece 92/100.
- N4 smoke robusto enviado no commit `878c03f6fc1f8b7e383ed46b8fe461749daf78e1`; Windows build #3045 / run `48163884066` em execução na última verificação. cloud-worker-tests SUCCESS; build Windows ainda em andamento. Não declarar N4 concluído até terminal e artefatos.


## Resultado N3 — Principal (08/12/2026)
- Primeira execução #3049 / `48165334637` falhou apenas na compilação WPF: `CultureInfo` sem namespace no novo painel. OfflineTests, C# static checks e cloud-worker-tests passaram. Correção: usar `System.Globalization.CultureInfo.InvariantCulture` e explicitar cues validados no comparador.
- SHA corrigido `20f8a32037a02266d9413fe453734cd84545a9d6`; Windows build #3051 / run `48166408433` SUCCESS, cloud-worker-tests e build SUCCESS.
- Artefatos: Windows x64 `16217419847`, portable `16218149502`, installer `16219878470`.
- N3 integra comparação pareada mVocalToolkit × Turbo-Lyrics por SHA-256 do áudio e da letra no painel IA Musical. Comparação permanece diagnóstica; NeedsReview=true e CanPromote=false.

## Pré-registro N5 — métricas de concordância entre anotadores humanos
- O gate N2 já exige dois anotadores distintos, adjudicador independente e timelines válidas; falta quantificar a concordância entre os anotadores antes de usar a adjudicação como referência.
- Para cada par não ordenado de anotações independentes, executar `VocalAlignmentComparisonService.Compare` usando identidade SectionId + OccurrenceId + Layer quando presente.
- Expor no `LyricSyncBenchmarkRecordingResult` métricas: número de pares, matched/missing/extra, lexical agreement e mediana/P95/máximo das diferenças absolutas de fronteira (início/fim). Não usar as métricas para aprovar automaticamente ou descartar divergência legítima; comparabilidade impossível => inelegível e NeedsReview.
- Registrar método e limites; nenhuma média de timestamps. Manter dados de pares e métricas reproduzíveis. Testar 2 e 3 anotadores, timelines iguais, diferença temporal, omissão/excesso lexical e ausência de interseção comparável.
- Arquivos previstos: `LyricSyncBenchmarkService.cs`, `Program.cs`, documentação. Portar idêntico nas duas variantes. Score musical permanece 92/100; métricas de anotador não equivalem a benchmark PT-BR nem acrescentam pontos.
