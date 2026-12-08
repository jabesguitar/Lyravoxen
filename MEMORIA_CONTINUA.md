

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


## AUDITORIA DE RETOMADA — 2026-12-07 16:43 BRT

### Resultado confirmado no GitHub
- Branch auditada: `feature/ai-sync-original-left`.
- HEAD atual consultado pelo endpoint commits/BRANCH: d9236e69a5d0392f9659303e2371ea93f4f56c04.
- HEAD de código/teste anterior registrado: b711480172a0fcd4dbff121e9835500e42ce6e08; os commits mais novos são documentais, conforme sequência observada na memória e no comando de retomada.
- CI #2691/run 47899693284 (Principal) permanece queued no SHA antigo f30298bdff63a1b25829f4005020550b86d2677d; endpoint de jobs retornou zero.
- CI #2692/run 47899698240 (Equipe) permanece queued no SHA antigo 5cbc214b170640bef1df32d800c3d9236a00d925; endpoint de jobs retornou zero.
- CI #2693/run 47900524136 (Equipe) completed/startup_failure no SHA b3a747aef1369b744748407dd73201c33f85e550; endpoint de jobs retornou zero.
- CI #2694/run 47900624927 (Equipe) completed/startup_failure no SHA 7f185c2bdcc8e07d585e4cc160a27a4aeaa4e44b; endpoint de jobs retornou zero.
- Nenhuma dessas execuções gerou artefatos. O workflow Windows build permanece ativo, mas não houve execução de job nem identificação de runner atribuído. Status público do GitHub consultado em 07/12/2026 indicava Actions operacional e nenhum incidente reportado para hoje; isso não identifica a causa interna destes runs.

### Estado técnico
- Motor musical permanece 92/100. Os oito pontos pendentes exigem evidência acústica real em três gravações cantadas PT-BR autorizadas, letra exata, duas anotações independentes, adjudicação e aceite físico Windows/Holyrics/projeção.
- Whisper.NET 1.8.1 e WhisperX são mantidos; o perfil final do WhisperX usa LexicalCoverage para compatibilidade textual, nunca confiança acústica calibrada. NeedsReview permanece obrigatório.
- Testes anteriores do WordCueAligner cobrem normalização, pontuação, omissões sem timestamps inventados, fuzzy match limitado e ordenação temporal; são testes sintéticos/lexicais, não medição acústica.
- B2: runner e avaliador existentes documentados; o fluxo in-app para selecionar três mídias, duas execuções por áudio, importar anotações e gerar pacote ainda precisa ser confirmado/implementado. Runbook diz explicitamente que o aceite real não foi executado.
- IA visual: Assistente IA tem Biblioteca offline e pesquisa WebView2. Não foram encontrados nos caminhos auditados VisualAiRuntimeService.cs, VisualAiWorkflowService.cs, IAlignmentEngine.cs nem visual_ai_contract_tests.py. Portanto não há geração visual gerenciada comprovada nem adaptadores comuns adicionais demonstrados.
- Gerenciador atualizável de engines/modelos/runtime/workflows, filas reais de geração visual, import/export JSON seguro e fila multimídia são requisitos documentados, não implementação comprovada.
- A auditoria de engenharia reversa legal está documentada: APIs/formats públicos, código aberto dentro das licenças e interoperabilidade autorizada; sem DRM/auth/licença bypass, APIs privadas ou cópia proprietária.
- Bíblia: preservar apenas as notas futuras USFM/USX/USJ/OSIS/SWORD/JSword; não implementar neste projeto Windows.

### Risco do workflow
- O arquivo .github/workflows/windows-build.yml usa concurrency group por github.ref com cancel-in-progress: true. Novos pushes na mesma branch podem cancelar run anterior pendente/em andamento; não criar pushes concorrentes.
- O workflow tem cloud-worker-tests (Ubuntu) e build (Windows) dependente, mas o startup_failure ocorre antes de jobs.
- O endpoint do conector não oferece ação documentada para workflow_dispatch manual, nem acesso a administração de runner. Não é possível disparar compilação exata por aqui sem commit de código/documentação que acione push, e isso pode causar cancelamento. Por isso nenhum push ou rerun foi disparado.

### Pendências de documentação
- docs/CONTINUITY_AND_QUALITY_PROTOCOL.md não foi encontrado nesta branch (404). Registrar e corrigir em lote documental futuro, sem sobrescrever protocolo existente.
- Documentos obrigatórios acessíveis foram lidos/amostrados: AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, comando de retomada, progress, roadmap, auditoria de IA, runbook, setup WhisperX e política de layout. Não foi possível ler um arquivo inexistente.

### Testes executados nesta conversa
- Consultas GitHub para branch heads, status combinado, Actions runs, jobs e artifacts.
- Leitura do workflow e de arquivos técnicos nas duas variantes.
- Inspeção de implementação atual do perfil WhisperX: engine version 1.8.1 e LexicalCoverage do resultado forçado; código já presente nas duas variantes.
- Não foi executado build no Windows runner, WhisperX sobre gravações reais, benchmark comparativo dos candidatos, nem teste físico Holyrics nesta conversa.

### Próxima ação exata
1. A partir do GitHub Actions, abrir run #2691 e #2692; verificar detalhes de runner/queue no UI, pois endpoint REST retornou zero jobs. Não apertar rerun indiscriminadamente.
2. Quando houver runner disponível, disparar workflow_dispatch separadamente em cada branch (ou usar mecanismo seguro de evento) para o HEAD exato atual: `d9236e69a5d0392f9659303e2371ea93f4f56c04`. Confirmar SHA do run antes de esperar CI terminal.
3. Se for necessário trigger via novo commit, fazê-lo um branch por vez e apenas depois de constatar que nenhuma execução útil está ativa; workflow cancel-in-progress está ativo.
4. Após CI aprovada e quatro artefatos da dupla Principal/Equipe identificados, preparar teste físico. Não usar artefatos antigos #2688/#2689 como correção mais nova.
5. Seguir B2 com dados reais autorizados; manter 92/100 até métricas/acoustic evidence e teste físico. Depois integrar Gerenciador de IA e runtime multimídia isolado.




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

## 2026-12-07 — Pré-registro multimídia do Assistente IA
- Pedido novo: ampliar Assistente IA para pesquisa + criação de imagem/vídeo de alta qualidade, adicionar workflows JSON acessíveis, e evitar exigir PowerShell ou configuração manual do operador.
- Estado existente: Biblioteca offline, pesquisa WebView2 e preparação Whisper/WhisperX musical; não há ainda geração visual. Preservar os modos e serviços musicais.
- Arquitetura proposta em estudo: UI interna no Assistente IA, backend visual separado, runtime local gerenciado pelo app, detecção GPU/VRAM, modelos baixados sob demanda, workflows JSON prontos/importáveis/exportáveis. Não empacotar modelos gigantes no installer-base.
- Licenças: ComfyUI GPL-3.0; FLUX.1 Schnell Apache-2.0; Wan2.2 TI2V-5B Apache-2.0 (720p/24fps, 24GB VRAM para perfil 720p); LTX-2.5 usa pesos em LTX-2.x Community License. Revisar a distribuição antes de embutir runtime/weights. Apenas APIs documentadas e interoperabilidade legal.
- Motor musical permanece 92/100. D1 CI #2687/#2688 SUCCESS e artefatos listados abaixo.

## 2026-12-07 — Pré-registro B2/C/E e expansão visual multimídia
- Pedido do usuário: além da pesquisa musical/geral na aba IA, criar imagens e vídeos em alta qualidade; quer JSON disponível no ciclo de portable/EXE, com interface simples, e não fará comandos PowerShell.
- Proposta do agente a investigar: preservar o navegador WebView2 e a preparação Whisper/WhisperX musical; adicionar área interna Imagem/Vídeo/Projetos no mesmo Assistente IA, sem mudar layouts externos.
- Pré-requisitos técnicos: backend local gerenciado pelo app, modelos baixados quando desejados, detecção GPU/VRAM/disco; JSON como workflow exportável/importável e presets prontos incluídos; sem edição manual pelo usuário. Nenhum gerador visual foi implementado ainda.
- Tecnologias pesquisadas: ComfyUI server (GPL-3.0; API HTTP/WebSocket documentada); FLUX.1 Schnell (Apache-2.0, 12B, pesos grandes); Wan2.2 TI2V-5B (Apache-2.0, texto/imagem para vídeo, 720p/24 fps, referência 24GB VRAM); LTX-2.5 (código Apache-2.0, pesos em LTX-2.x Community License). Revisar licenças antes de redistribuir runtime/weights. Pesquisa citada no docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md.
- Engenharia reversa fica limitada a leitura de projetos abertos e APIs públicas/documentadas; sem contornar autenticação, DRM, licenças ou endpoints privados.
- Prioridade atual da engine musical: concluir evidências B2/C/E; manter 92/100 até três gravações humanas e aceitação física Windows/Holyrics.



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
## 2026-12-07 — CI #2687/#2688 atualizada
- Principal #2687 (run 47894204040, SHA e241aee180746c1696f760a0336a1958a195fc7d) e Equipe #2688 (run 47894211728, SHA 5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5) chegaram à execução final dos testes cloud. C# static checks, AI parity, assets integrity, WhisperX diagnostics, Worker e formulário público passaram em ambas. Teste de controle remoto móvel ainda em andamento na última consulta.
- A correção da ambiguidade ComboBox está presente e o teste estático de regressão passou. Build/artefatos ainda precisam ser verificados depois do job cloud.
- Progresso permanece 92/100.

## 2026-12-07 — Histórico adicional de recuperação do CI D1
- Principal #2677 falhou no guard de continuidade antes do build; os marcadores obrigatórios foram restaurados na raiz.
- Equipe #2678 compilou com sucesso e passou a verificação de assets, mas foi cancelada por um push posterior durante Test cue timeline; não gerou artefatos finais.
- Principal #2679 e Equipe #2680 falharam no novo teste estático por erro do próprio script (ROOT era string e Path não estava importado). A versão intermediária usou ROOT_DIR existente, mas a execução ainda indicou que a verificação estava posicionada depois do sys.exit; por isso o bloco foi movido antes da saída.
- Correção atual de teste em ambos: commit Principal `e241aee180746c1696f760a0336a1958a195fc7d`, Equipe `8d27ab4f4c2c3e50b16ea241593f758c68cdaebf`. CIs #2685 e #2686 (runs 47893995107 e 47894005898) precisam ser acompanhadas até o resultado terminal e artefatos.
- Progresso 92/100; nenhum ponto novo.

# PROTOCOLO obrigatório — continuidade do Lyravoxen

Antes de qualquer alteração, consultar `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e os documentos de escopo citados pela retomada. Registrar pedido, intenção, arquivos planejados e estado antes de implementar. Não apagar o histórico existente; acrescentar registros cronológicos. Não alterar `main`, não fazer merge sem autorização e preservar as duas variantes Principal/Equipe.

# PRIORIDADE ATUAL

Recuperar os builds D1 das branches Windows e continuar o escopo multimídia da aba Assistente IA sem alterar os layouts aprovados. O progresso funcional ponderado do motor IA musical permanece em 92/100 até evidências acústicas reais e aceite físico.

---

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

---

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using TextBox = System.Windows.Controls.TextBox;
using Button = System.Windows.Controls.Button;
using TabControl = System.Windows.Controls.TabControl;
using ListBox = System.Windows.Controls.ListBox;
using WpfHorizontalAlignment = System.Windows.HorizontalAlignment;
using Microsoft.Web.WebView2.Wpf;
using Lyravoxen.Models;
using Lyravoxen.Services;

namespace Lyravoxen;

public partial class MainWindow
{
    private bool _aiWorkspaceInitialized;

    private sealed record AiLocalSearchResult(LibraryVideo Video, string DisplayTitle, string Detail);

    private void OpenAiQuickPanel_Click(object sender, RoutedEventArgs e)
    {
        if (_aiWorkspaceInitialized)
        {
            WorkspaceTabs.SelectedItem = AiWorkspaceTab;
            return;
        }

        // The assistant is hosted inside the active Lyravoxen workspace, never in a detached legacy window.
        var background = Brushes.Transparent;
        var inputSurface = TryFindResource("Brush_071A3B") as Brush ?? new SolidColorBrush(Color.FromRgb(7, 26, 59));
        var previewSurface = TryFindResource("Brush_020A18") as Brush ?? new SolidColorBrush(Color.FromRgb(2, 10, 24));
        var accent = TryFindResource("Accent") as Brush ?? new SolidColorBrush(Color.FromRgb(0, 217, 245));
        var muted = TryFindResource("TextMuted") as Brush ?? new SolidColorBrush(Color.FromRgb(177, 194, 205));
        var border = TryFindResource("Brush_245B88") as Brush ?? new SolidColorBrush(Color.FromRgb(36, 91, 136));
        var textBrush = TryFindResource("Brush_F2F6F8") as Brush ?? Brushes.White;

        var root = new Grid { Margin = new Thickness(16) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var heading = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
        heading.Children.Add(new TextBlock
        {
            Text = "✨ ASSISTENTE IA",
            FontSize = 21,
            FontWeight = FontWeights.Bold,
            Foreground = accent
        });
        heading.Children.Add(new TextBlock
        {
            Text = "Pesquise na sua biblioteca sem internet ou consulte fontes online sem sair do Lyravoxen.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 3, 0, 0)
        });

        var aiModeRow = new StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, Margin = new Thickness(0, 9, 0, 0) };
        aiModeRow.Children.Add(new TextBlock
        {
            Text = "PREPARAÇÃO IA",
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.Bold,
            Foreground = accent,
            Margin = new Thickness(0, 0, 10, 0)
        });
        var aiModeSelector = new System.Windows.Controls.ComboBox
        {
            Width = 290,
            MinHeight = 30,
            Background = inputSurface,
            Foreground = Brushes.White,
            ToolTip = "Escolha onde a IA pode procurar letras e sincronizações."
        };
        aiModeSelector.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = "Offline — somente biblioteca e perfis locais" });
        aiModeSelector.Items.Add(new ComboBoxItem { Content = "Híbrido — local primeiro, internet se necessário" });
        aiModeSelector.Items.Add(new ComboBoxItem { Content = "Online — descoberta externa permitida" });
        aiModeRow.Children.Add(aiModeSelector);
        heading.Children.Add(aiModeRow);
        var aiPreparationStatus = new TextBlock
        {
            Text = _lastAiPreparationMessage,
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 5, 0, 0)
        };
        heading.Children.Add(aiPreparationStatus);
        AttachAiPreparationControls(aiModeSelector, aiPreparationStatus);
        root.Children.Add(heading);

        var searchRow = new Grid { Margin = new Thickness(0, 0, 0, 10) };
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var query = new TextBox
        {
            MinHeight = 40,
            FontSize = 15,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Música, intérprete, trecho da letra ou assunto para pesquisa geral"
        };
        var searchScopeSelector = new ComboBox
        {
            MinHeight = 40,
            Width = 148,
            FontSize = 12,
            VerticalContentAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 2, 4, 2),
            ToolTip = "Escopo da pesquisa online: preserve a busca musical ou pesquise assuntos gerais."
        };
        searchScopeSelector.Items.Add("Música e letras");
        searchScopeSelector.Items.Add("Pesquisa geral");
        searchScopeSelector.SelectedIndex = 0;
        var localSearch = new Button
        {
            Content = "⌕ Buscar offline",
            MinHeight = 40,
            Margin = new Thickness(6, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6),
            Background = accent
        };
        var onlineSearch = new Button
        {
            Content = "🌐 Buscar online",
            MinHeight = 40,
            Margin = new Thickness(4, 2, 2, 2),
            Padding = new Thickness(14, 6, 14, 6)
        };
        Grid.SetColumn(searchScopeSelector, 1);
        Grid.SetColumn(localSearch, 2);
        Grid.SetColumn(onlineSearch, 3);
        searchRow.Children.Add(query);
        searchRow.Children.Add(searchScopeSelector);
        searchRow.Children.Add(localSearch);
        searchRow.Children.Add(onlineSearch);
        Grid.SetRow(searchRow, 1);
        root.Children.Add(searchRow);

        var tabs = new TabControl { Background = background, BorderThickness = new Thickness(0) };
        var offlineTab = new TabItem { Header = "◉ Biblioteca offline" };
        var offlineGrid = new Grid { Margin = new Thickness(8) };
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        offlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var modelReady = LiveAudioTranscriptionService.IsModelInstalled;
        var offlineStatus = new TextBlock
        {
            Text = modelReady
                ? "● Modelo Whisper de transcrição local instalado. O alinhador musical WhisperX pt-BR é preparado separadamente no botão abaixo."
                : "○ Modelo Whisper de transcrição ainda não instalado. Ele é separado do alinhador musical WhisperX pt-BR, preparado pelo botão abaixo.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 0, 0, 8)
        };
        var setupButton = new Button
        {
            Content = WhisperXSetupService.IsPrepared ? "↻ Verificar / reparar IA de canto" : "⚙ Preparar IA de canto automaticamente",
            MinHeight = 38,
            Padding = new Thickness(14, 6, 14, 6),
            HorizontalAlignment = WpfHorizontalAlignment.Left,
            Background = accent
        };
        var setupHint = new TextBlock
        {
            Text = WhisperXSetupService.IsPrepared
                ? "Ambiente e modelo local encontrados. Você pode verificar novamente."
                : "Prepara Python, FFmpeg, WhisperX e o modelo português. A primeira preparação exige internet.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 4, 0, 0)
        };
        var setupStatus = new TextBlock
        {
            Text = "A preparação ainda não foi iniciada.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = textBrush,
            Margin = new Thickness(0, 8, 0, 6),
            Visibility = Visibility.Collapsed
        };
        var setupBar = new System.Windows.Controls.ProgressBar
        {
            Height = 12,
            IsIndeterminate = true,
            Margin = new Thickness(0, 0, 0, 8),
            Visibility = Visibility.Collapsed
        };
        var cancelSetup = new Button
        {
            Content = "Cancelar preparação",
            MinHeight = 34,
            HorizontalAlignment = WpfHorizontalAlignment.Right,
            Visibility = Visibility.Collapsed
        };
        var setupPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        setupPanel.Children.Add(offlineStatus);
        setupPanel.Children.Add(setupButton);
        setupPanel.Children.Add(setupHint);
        setupPanel.Children.Add(setupStatus);
        setupPanel.Children.Add(setupBar);
        setupPanel.Children.Add(cancelSetup);
        offlineGrid.Children.Add(setupPanel);

        RoutedEventHandler? closeSetupHandler = null;
        setupButton.Click += async (_, _) =>
        {
            var confirmation = System.Windows.MessageBox.Show(
                "O Lyravoxen vai preparar o ambiente local de IA. Na primeira vez, o Windows poderá instalar Python e FFmpeg para o usuário e baixar PyTorch, WhisperX e o modelo de alinhamento em português. Isso pode consumir vários gigabytes e levar algum tempo. Deseja continuar?",
                "Preparar IA de canto",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Information);
            if (confirmation != MessageBoxResult.Yes) return;

            using var setupCancellation = new CancellationTokenSource();
            if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
            closeSetupHandler = null;
            setupStatus.Text = "Iniciando preparação automática...";
            setupStatus.Visibility = Visibility.Visible;
            setupBar.IsIndeterminate = true;
            setupBar.Value = 0;
            setupBar.Visibility = Visibility.Visible;
            cancelSetup.Content = "Cancelar preparação";
            cancelSetup.Visibility = Visibility.Visible;
            cancelSetup.IsEnabled = true;
            RoutedEventHandler cancelHandler = (_, _) => setupCancellation.Cancel();
            cancelSetup.Click += cancelHandler;
            setupButton.IsEnabled = false;

            var setupProgress = new Progress<string>(message => setupStatus.Text = message);
            try
            {
                await WhisperXSetupService.PrepareAsync(setupProgress, setupCancellation.Token);
                setupStatus.Text = "Concluído. Ambiente e modelo português verificados em modo offline.";
                setupBar.IsIndeterminate = false;
                setupBar.Value = 100;
                offlineStatus.Text = "● IA de canto pronta: WhisperX pt-BR configurado para processamento local. Os resultados continuam NeedsReview.";
                setupHint.Text = "Preparação concluída. Não será necessário abrir o PowerShell nas próximas utilizações.";
                setupButton.Content = "↻ Verificar / reparar IA de canto";
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            catch (OperationCanceledException)
            {
                setupStatus.Text = "Preparação cancelada. Execute novamente quando desejar; arquivos temporários incompletos serão descartados.";
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            catch (Exception ex)
            {
                setupStatus.Text = "Não foi possível concluir a preparação: " + ex.Message;
                setupBar.IsIndeterminate = false;
                cancelSetup.Content = "Fechar";
                cancelSetup.Click -= cancelHandler;
                if (closeSetupHandler is not null) cancelSetup.Click -= closeSetupHandler;
                closeSetupHandler = (_, _) =>
                {
                    setupStatus.Visibility = Visibility.Collapsed;
                    setupBar.Visibility = Visibility.Collapsed;
                    cancelSetup.Visibility = Visibility.Collapsed;
                };
                cancelSetup.Click += closeSetupHandler;
            }
            finally
            {
                setupButton.IsEnabled = true;
            }
        };

        var results = new ListBox
        {
            Background = previewSurface,
            Foreground = Brushes.White,
            BorderBrush = border,
            DisplayMemberPath = nameof(AiLocalSearchResult.DisplayTitle),
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(results, 1);
        offlineGrid.Children.Add(results);

        var loadLocal = new Button
        {
            Content = "Carregar música selecionada",
            MinHeight = 38,
            Padding = new Thickness(16, 6, 16, 6),
            HorizontalAlignment = WpfHorizontalAlignment.Right,
            Background = accent
        };
        Grid.SetRow(loadLocal, 2);
        offlineGrid.Children.Add(loadLocal);
        offlineTab.Content = offlineGrid;

        var onlineTab = new TabItem { Header = "🌐 Pesquisa online" };
        var onlineGrid = new Grid { Margin = new Thickness(8) };
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        onlineGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var onlineHint = new TextBlock
        {
            Text = "Navegador integrado: pesquise assuntos gerais ou músicas e letras, ou digite um endereço HTTP/HTTPS. A navegação exige conexão.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(0, 0, 0, 8)
        };
        Grid.SetRow(onlineHint, 0);
        onlineGrid.Children.Add(onlineHint);

        var navigationRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        navigationRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var backButton = new Button { Content = "Voltar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var forwardButton = new Button { Content = "Avançar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var refreshButton = new Button { Content = "Atualizar", MinHeight = 34, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 4, 0), IsEnabled = false };
        var addressBar = new TextBox
        {
            MinHeight = 34,
            FontSize = 13,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "Digite um endereço HTTP/HTTPS ou termos para pesquisar na web."
        };
        var goButton = new Button { Content = "Ir", MinHeight = 34, Padding = new Thickness(14, 4, 14, 4), Margin = new Thickness(4, 0, 0, 0) };
        Grid.SetColumn(backButton, 0);
        Grid.SetColumn(forwardButton, 1);
        Grid.SetColumn(refreshButton, 2);
        Grid.SetColumn(addressBar, 3);
        Grid.SetColumn(goButton, 4);
        navigationRow.Children.Add(backButton);
        navigationRow.Children.Add(forwardButton);
        navigationRow.Children.Add(refreshButton);
        navigationRow.Children.Add(addressBar);
        navigationRow.Children.Add(goButton);
        Grid.SetRow(navigationRow, 1);
        onlineGrid.Children.Add(navigationRow);

        var browser = new WebView2 { DefaultBackgroundColor = System.Drawing.Color.FromArgb(2, 10, 24) };
        Grid.SetRow(browser, 2);
        onlineGrid.Children.Add(browser);
        onlineTab.Content = onlineGrid;

        tabs.Items.Add(offlineTab);
        tabs.Items.Add(onlineTab);
        Grid.SetRow(tabs, 2);
        root.Children.Add(tabs);

        var footer = new TextBlock
        {
            Text = "Modo híbrido: use a internet para descobrir; salve letras, referências e sincronizações para reutilizar localmente.",
            TextWrapping = TextWrapping.Wrap,
            Foreground = muted,
            Margin = new Thickness(2, 10, 2, 0)
        };
        Grid.SetRow(footer, 3);
        root.Children.Add(footer);

        void SearchOffline()
        {
            var term = query.Text.Trim();
            if (term.Length == 0)
            {
                results.ItemsSource = null;
                offlineStatus.Text = "Digite o nome, intérprete ou trecho da letra para pesquisar na biblioteca local.";
                return;
            }

            var matches = _library
                .SelectMany(folder => folder.Videos)
                .Where(video =>
                    (video.TrackName + " " + video.Artist + " " + video.Title + " " + video.FullLyrics)
                    .Contains(term, StringComparison.CurrentCultureIgnoreCase))
                .Take(100)
                .Select(video => new AiLocalSearchResult(
                    video,
                    LibraryLabel(video) + " — " +
                    (video.IsOffline ? "Áudio local" : "Vídeo") +
                    (video.Cues.Count > 0 ? " · letra sincronizada" :
                     !string.IsNullOrWhiteSpace(video.FullLyrics) ? " · letra salva" : " · sem letra salva"),
                    string.IsNullOrWhiteSpace(video.FullLyrics) ? "Sem letra cadastrada" :
                        video.FullLyrics[..Math.Min(120, video.FullLyrics.Length)]))
                .ToList();

            results.ItemsSource = matches;
            offlineStatus.Text = matches.Count == 0
                ? "Nenhuma correspondência na biblioteca local. A busca offline consulta apenas músicas, letras e dados já salvos neste computador."
                : matches.Count + " resultado(s) local(is). Nenhuma conexão com a internet foi usada.";
        }

        var browserEventsAttached = false;
        async Task EnsureBrowserAsync()
        {
            await browser.EnsureCoreWebView2Async();
            if (browserEventsAttached) return;
            browserEventsAttached = true;
            browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            browser.CoreWebView2.NavigationCompleted += (_, args) =>
            {
                addressBar.Text = browser.Source?.ToString() ?? addressBar.Text;
                backButton.IsEnabled = browser.CoreWebView2.CanGoBack;
                forwardButton.IsEnabled = browser.CoreWebView2.CanGoForward;
                refreshButton.IsEnabled = true;
                if (!args.IsSuccess)
                    onlineHint.Text = "A navegação não foi concluída: " + args.WebErrorStatus + ".";
            };
        }

        async Task NavigateAddressAsync(string value)
        {
            var target = value.Trim();
            if (target.Length == 0) return;
            await EnsureBrowserAsync();
            if (Uri.TryCreate(target, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                addressBar.Text = uri.ToString();
                browser.CoreWebView2.Navigate(uri.ToString());
                return;
            }

            addressBar.Text = target;
            browser.CoreWebView2.Navigate("https://www.google.com/search?q=" + Uri.EscapeDataString(target));
        }

        async Task SearchOnlineAsync()
        {
            var term = query.Text.Trim();
            if (term.Length == 0) return;
            var suffix = searchScopeSelector.SelectedIndex == 0 ? " música letra" : "";
            tabs.SelectedItem = onlineTab;
            try
            {
                await NavigateAddressAsync(term + suffix);
            }
            catch (Exception ex)
            {
                onlineHint.Text = "Não foi possível abrir a pesquisa online: " + ex.Message;
            }
        }

        localSearch.Click += (_, _) => SearchOffline();
        onlineSearch.Click += async (_, _) => await SearchOnlineAsync();
        goButton.Click += async (_, _) => await NavigateAddressAsync(addressBar.Text);
        addressBar.KeyDown += async (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            args.Handled = true;
            await NavigateAddressAsync(addressBar.Text);
        };
        backButton.Click += (_, _) =>
        {
            if (browser.CoreWebView2?.CanGoBack == true) browser.CoreWebView2.GoBack();
        };
        forwardButton.Click += (_, _) =>
        {
            if (browser.CoreWebView2?.CanGoForward == true) browser.CoreWebView2.GoForward();
        };
        refreshButton.Click += (_, _) => browser.CoreWebView2?.Reload();
        query.KeyDown += async (_, args) =>
        {
            if (args.Key != Key.Enter) return;
            args.Handled = true;
            if (tabs.SelectedItem == onlineTab) await SearchOnlineAsync();
            else SearchOffline();
        };
        loadLocal.Click += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            WorkspaceTabs.SelectedIndex = 0;
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };
        results.MouseDoubleClick += async (_, _) =>
        {
            if (results.SelectedItem is not AiLocalSearchResult selected) return;
            WorkspaceTabs.SelectedIndex = 0;
            if (selected.Video.IsOffline && !string.IsNullOrWhiteSpace(selected.Video.LocalPath))
                PlayLocalAudio(selected.Video);
            else if (!string.IsNullOrWhiteSpace(selected.Video.Url))
                await LoadVideoAsync(selected.Video.Url, true);
        };

        AiWorkspaceHost.Children.Clear();
        AiWorkspaceHost.Children.Add(root);
        _aiWorkspaceInitialized = true;
        WorkspaceTabs.SelectedItem = AiWorkspaceTab;
        query.Focus();
    }
}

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


## PRÉ-REGISTRO — correção de sincronização do teste remoto móvel (2026-12-08)
- Pedido: avançar sem reiniciar o projeto, preservar os layouts novos e preparar a validação final.
- Achado CI Equipe #2826/run `47970872850`: todos os passos cloud anteriores passaram; `phone.test.mjs` falhou na assertion de status de sincronização exata porque o teste aguardava apenas `confirmbox` oculto, condição que já é verdadeira antes da primeira resposta assíncrona de `pollLive()`.
- Proposta limitada: tornar a espera determinística aguardando o texto `Sincronização salva pronta` em `#nstatus` antes de verificar o estado do botão; aplicar o mesmo ajuste no teste das duas branches. Nenhum código de produto, XAML, launch screen ou layout será alterado.
- Principal #2824/run `47970855211` passou cloud e build no SHA `718671c4f63bc66c40380d2deea559f886eef933`; artefatos já publicados. Equipe HEAD de referência antes do ajuste: `8ffb741af63f3d33ecc36215eb886d40dba95281`; CI #2826 falhou no SHA anterior `77325963e0a88ba66c3bea2cc2612fbe6eb3644a`.
- Score permanece 92/100. A correção de teste não é evidência acústica nem aceite físico.


## CI #2827 — correção do teste remoto e build Principal aprovado (2026-12-08)
- HEAD validado: `ef4d30a5cf8edbcd46fb25a3b006de5c1fd82e19`.
- Run `47977281557` / #2827: `cloud-worker-tests` SUCCESS e `build` SUCCESS. A espera Playwright agora aguarda o texto de status em `#nstatus` antes de validar o `confirmbox`; o teste remoto móvel passou.
- Artefatos Principal não expirados: Windows x64 ID `16131895342` (88,001,274 bytes); portable ID `16130833757` (88,001,683 bytes); instalador ID `16131770147` (62,543,737 bytes).
- Não houve alteração em XAML, layout, launch/splash ou código de produto nesta correção; apenas `tests/js/phone.test.mjs` foi alterado, após pré-registro nos quatro documentos.
- O workflow ainda executa `tools/New-Splash.ps1` e gera `LyravoxenSplash_Compact.png`; o `.csproj` referencia esse splash. Também existem os assets `LyravoxenSplash_Windows_1920x1080.png` e `Lyravoxen_SplashScreen_Logo_Oficial_1080x1920.png`, não usados pelo `.csproj`. A escolha da tela de abertura Windows permanece pendente de confirmação do usuário; portanto, estes artefatos provam build/CI, mas não devem ser chamados de versão visual final até resolver esse item.
- SHA-256 dos artefatos não calculado; não inventar.
- Score permanece 92/100. Sem benchmark acústico real e teste físico Windows/Holyrics.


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

 
## J15 concluído — teste transacional Windows/NTFS (08/12/2026)
- Equipe: commit testado `05809678cb8dd39b5247872c4c30f927e54af3da`; Windows build #2968/run `48029447662`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` passaram. O passo `Run transactional offline tests on Windows` foi concluído SUCCESS no runner Windows; build, ZIP portable e installer também passaram.
- Artefatos Equipe: Windows ID `16154117413`, 88,109,541 bytes, SHA-256 `937496c2e1daa86102c9a152d6cf5e4f5c2ddd43526c0888ffec4b921979ab94`; portable ID `16153863256`, 88,107,268 bytes, SHA-256 `d6795c5f2df5f27f0ee2746869bbc6ce68206088e41479ce546bd68bfdb46dc3`; installer ID `16153258365`, 62,620,460 bytes, SHA-256 `5ebd5d9f287a33214309bf81b2ffa59092f8b59c102b7ef1e566b1d4300c6d04`.
- Principal: commit testado `398b7cf3aa263b0a5ad43e1dd6ff95160cb0f488`; Windows build #2969/run `48029455658`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` passaram. O passo `Run transactional offline tests on Windows` foi concluído SUCCESS no runner Windows; build, ZIP portable e installer também passaram.
- Artefatos Principal: Windows ID `16153799377`, 88,082,268 bytes, SHA-256 `823ebef5a1fc6b4c48416e71fc5fc2ce0718eb0210e9b6d199216b8bbb3f1a0c`; installer ID `16153512672`, 62,600,687 bytes, SHA-256 `208dfe586eef19e0fd09aea42417e5f268180d794004dcf4d4f1c3ceb6177e01`; portable ID `16152688773`, 88,082,426 bytes, SHA-256 `830b3055fa51e1ddf4458cf0bbb38066d3387aa2fd6e6bc41b97f96496fda5ae`.
- Todos os seis artefatos estavam não expirados, com expiração em 2027-03-08. J15 aprovado nas duas variantes; a execução Windows comprovou os mesmos testes transacionais no NTFS, além da execução Ubuntu.
- Nenhum XAML, layout, serviço de produção, player ou timeline foi alterado em J15.

## J16 — pré-registro: cenários adversariais de recuperação transacional
- Meta: ampliar a cobertura de `AtomicRuntimePromotion.RecoverInterruptedPromotion` antes de alterar seu comportamento; exercitar casos de backups múltiplos e pareamento/situação parcial.
- Testes planejados em `tests/Lyravoxen.OfflineTests/Program.cs`, portados para ambas as branches:
  1. sufixos `.rollback-<id>` diferentes entre diretório e manifesto não podem ser combinados; manter os dois intactos;
  2. quando há múltiplos pares, um backup recente inválido deve ser ignorado e um par mais antigo válido deve ser restaurado;
  3. com runtime ativo válido, limpar somente pares completos correspondentes e preservar manifesto órfão sem diretório;
  4. quando todos os pares são inválidos, não apagar runtime ativo, backups nem manifestos.
- Invariantes: nunca inventar par pelo nome; nunca descartar a única cópia íntegra; não alterar código de produção nem layouts neste lote. Se qualquer teste revelar comportamento incorreto, documentar a evidência e planejar a correção mínima como lote separado.
- Gate: OfflineTests Ubuntu e Windows/NTFS, jobs completos nas duas variantes, build Windows e seis artefatos. Sem avanço no score musical (permanece 92/100).

 
## J17 — pré-registro: topologia de caminhos da promoção atômica
- Auditoria read-only de `AtomicRuntimePromotion.Promote`: o código exige que staging e runtime ativo compartilhem o mesmo diretório-pai, mas não verifica explicitamente que `stagingManifestPath` e `activeManifestPath` também estejam no mesmo diretório-pai/volume.
- Meta: impedir que o helper seja reutilizado com manifesto em outro volume, onde `File.Move` pode falhar por movimento entre volumes e a suposição de atomicidade/rollback não é válida.
- Após J16 obter CI SUCCESS nas duas variantes, adicionar validação antecipada de topologia: staging directory, active directory, staging manifest e active manifest precisam compartilhar o mesmo diretório-pai; staging e active não podem ser o mesmo caminho; staging e active manifest não podem referenciar o mesmo caminho.
- Testes offline planejados: manifest staging externo, manifest ativo externo e colisão de caminhos; cada caso deve rejeitar antes de mover/remover qualquer runtime/manifesto. Preservar a promoção válida sob diretório-pai comum.
- Escopo: `AtomicRuntimePromotion.cs` + `tests/Lyravoxen.OfflineTests/Program.cs`; sem alterações de XAML, layout, player ou timeline. Portar seletivamente para Principal e Equipe.
- Gate: OfflineTests Ubuntu e Windows/NTFS, build e artefatos das duas variantes. Não aumentar score musical (92/100).

 
## J16 concluído — recuperação transacional adversarial (08/12/2026)
- Equipe: SHA `9478b0fe246ece2b36e1885e4663e3029590f07b`; Windows build #2970/run `48071437950`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS; OfflineTests passou no Ubuntu e no passo `Run transactional offline tests on Windows`; WPF build, cue timeline, portable e installer passaram.
- Artefatos Equipe: Windows ID `16171154233`, 88,109,572 bytes, SHA-256 `12681d721a388c53843ae27b7d425f3b04e17651c848f7e67daae35cc843ac67`; portable ID `16173530199`, 88,107,233 bytes, SHA-256 `1d452f28d6a42fd6b9f19c0370dde06e1b9b494aee9e2eaecfb23715f0ec6aa4`; installer ID `16173870677`, 62,604,926 bytes, SHA-256 `b8ae356a0ef57f4ddd43f186ec413225ee97ad433783da35e3e31ce56e55ab09`.
- Principal: SHA `21fe6c950ab4005dae52825e681618b3114eb1b2`; Windows build #2971/run `48071449185`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS; OfflineTests passou no Ubuntu e no passo `Run transactional offline tests on Windows`; WPF build, cue timeline, portable e installer passaram.
- Artefatos Principal: Windows ID `16172841323`, 88,082,315 bytes, SHA-256 `3d5ae0db5493a1a04b83601c65c8fa6cf7bf426134f6518db1d1fc9ff2cfaa5d`; portable ID `16172896476`, 88,082,321 bytes, SHA-256 `f0e74b9f085149e7757c834c542aea43303758aa7fa2f5eafc16fc0dfc88cd9b`; installer ID `16173232295`, 62,600,087 bytes, SHA-256 `61caa7f4c466b88726b1fd19c367f46ce987dc899481c50314327917b3f790f3`.
- Os seis artefatos estavam não expirados na consulta; expiração 2027-03-08. J16 acrescentou cenários: sufixos rollback incompatíveis, candidatos múltiplos com mais recente inválido, manifesto órfão com ativo válido e nenhum par válido. Nenhum código de produção ou layout foi alterado.
- J16 não muda score musical (permanece 92/100).

## J17 — iniciado: guard de topologia de caminhos da promoção
- Dependência J16 satisfeita: CI completa e artefatos aprovados nas duas variantes.
- Implementação planejada em `AtomicRuntimePromotion.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`: validar antes de qualquer move que runtime staging/ativo e manifestos staging/ativo compartilhem o mesmo diretório-pai/volume; rejeitar caminhos iguais de staging/ativo e colisão de caminhos de manifesto; demonstrar que a rejeição preserva os arquivos.
- Portar seletivamente em Principal e Equipe; sem UI/XAML/player/timeline. Gates Ubuntu + Windows NTFS + build/artefatos em ambas.

 
## J18 — pré-registro: preservar backups incompletos após promoção
- Auditoria read-only de `AtomicRuntimePromotion.Promote`: após validar e promover novo runtime, a limpeza atual tenta apagar `backupDirectory` e `backupManifest` de forma independente. Se a promoção começou com runtime ativo sem manifesto, pode apagar o diretório antigo sem par; se começou com manifesto sem diretório, pode apagar o manifesto órfão. Se a remoção do diretório falhar, o código ainda tenta excluir o manifesto, rompendo a correlação.
- Meta: preservar qualquer backup sem par correspondente e só limpar o par quando diretório e manifesto estiverem presentes juntos; se uma das remoções falhar, não excluir a outra metade.
- Dependência: J17 deve obter CI SUCCESS nas duas variantes.
- Testes planejados: promoção válida partindo de diretório ativo sem manifesto deve manter o diretório `.rollback-*`; promoção válida partindo de manifesto ativo sem diretório deve manter o manifesto `.rollback-*`; a promoção normal com par completo continua limpando o backup quando sucesso é validado.
- Escopo: `AtomicRuntimePromotion.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`; portagem Principal/Equipe; sem alterações de layout, UI, player ou timeline.
- Gate: OfflineTests Ubuntu e Windows/NTFS, build completo e artefatos de ambas as variantes. Score musical permanece 92/100.

 
## J17 concluído — topologia de caminhos da promoção atômica (08/12/2026)
- Equipe: SHA testado `e8498ef69f07c362c88b778ecacc571b9d4d95da`; Windows build #2973/run `48072881316`: COMPLETED/SUCCESS. Jobs Ubuntu e Windows SUCCESS; OfflineTests no Ubuntu/NTFS, WPF build, timeline e empacotamento passaram.
- Artefatos Equipe: Windows ID `16172293792`, 88,109,839 bytes, SHA-256 `3350ae04a430369225907b2262c73df3c63c5e816b04091bbb7d53810aefc7a5`; portable ID `16172857633`, 88,107,262 bytes, SHA-256 `37bce1d2388b0a0e8206d637134c17f3d910565d440405b6d4dc543b30fd1814`; installer ID `16174195452`, 62,613,384 bytes, SHA-256 `986e72d0010749e94bef62dc78c6f2772c72ec27c89a0907da190aa03e2a6331`.
- Principal: SHA testado `0bc98969b95c3ca162a67bed572fdc49174f65c2`; Windows build #2975/run `48072903839`: COMPLETED/SUCCESS. Jobs Ubuntu e Windows SUCCESS; OfflineTests no Ubuntu/NTFS, WPF build, timeline e empacotamento passaram.
- Artefatos Principal: Windows ID `16172378540`, 88,082,509 bytes, SHA-256 `900ec564b8afecd2f3d666ccee6d0328ab5c1ba461170a0d399d6b4a959c2ce3`; portable ID `16173466405`, 88,082,532 bytes, SHA-256 `e563c6f35448a123f2211fdd79d81d042f2de56eadc648729c45845878ae6021`; installer ID `16173631211`, 62,606,418 bytes, SHA-256 `50207547f6f542b4f80b815fdbeba12b7a776bcb450f76515dc986ce4cf4dee4`.
- Todos os seis artefatos não expirados na consulta. J17 validou, antes de mover qualquer arquivo, que runtime staging/ativo e manifestos staging/ativo compartilham o mesmo diretório-pai; também rejeita colisões de caminhos. Produção/helper foi alterado de forma seletiva; layouts preservados.

## J18 — limpeza segura de backups incompletos (em andamento)
- Dependência J17 satisfeita nas duas variantes.
- Objetivo: após promoção validada, remover backup somente quando diretório e manifesto correspondentes existirem juntos. Preservar diretório rollback sem manifesto e manifesto rollback sem diretório; se a exclusão do diretório falhar, não remover seu manifesto.
- Testes planejados: promoção válida com runtime ativo sem manifesto preserva diretório rollback; promoção válida com manifesto ativo sem runtime preserva manifesto rollback; promoção normal com par completo continua limpando.
- Escopo limitado a `AtomicRuntimePromotion.cs` e `tests/Lyravoxen.OfflineTests/Program.cs`; sem alterações de UI/layout/player/timeline. Executar Ubuntu + NTFS nas duas variantes.


## Lote J20 — contrato de cancelamento e gate do runtime de IA (08/12/2026)
- Auditoria de `TurboLyricsSetupService.PrepareAsync`: chama `RuntimeGate.WaitAsync(cancellationToken)` antes do `try/finally`; se o token for cancelado depois da aquisição, o `finally` pode liberar o gate mesmo sem tê-lo adquirido. O local atual é simples, mas a propriedade do semáforo deve ser explícita para evitar contagem incorreta em futura refatoração.
- Auditoria de `WhisperXSetupService.PrepareAsync`: inicia PowerShell e, ao cancelar, encerra árvore de processos; após sucesso, valida diretórios/manifesto/FFmpeg e só então grava settings atomically. Há testes de cancelamento de worker genérico, mas não há harness de processo para a preparação WhisperX específica.
- `TurboLyricsLocalService.AlignAsync` consulta `RuntimeGate` antes de alinhar, impedindo troca de runtime durante alinhamento. `VerifyAndGetModelSnapshot` recalcula fingerprint do modelo antes do uso.
- Proposta de lote: adicionar teste de aquisição/cancelamento do gate sem acesso a runtime do usuário e helper mínimo para teste determinístico do `SemaphoreSlim`/guard; adicionar casos de fingerprint alterado e path traversal do modelo, se ainda não existentes no helper testável; não alegar que teste sintético substitui instalação real.
- Critérios: cancelar antes de adquirir gate não libera semáforo alheio; operação com gate adquirido libera exatamente uma vez em sucesso/erro/cancelamento; Align aguarda lock; fingerprint adulterado invalida runtime; caminhos de modelo fora de DataRoot são recusados.
- Escopo inicial: contratos de serviço e OfflineTests; sem UI/XAML/layout/player. Score musical continua 92/100 até corpus acústico autorizado, avaliação cega e aceite físico.
- Dependência operacional: não fazer push até run #2985 ficar terminal ou ser cancelado explicitamente; run #2985 continuava bloqueado em Install Playwright Chromium na última consulta. Último SHA de código testado: `e17c65ed855d5f35a8b17ed34eedddc9da30f198`; última CI observada: #2985 / `48079373188`.


## J19 — política conservadora de retenção dos backups (08/12/2026)
- Auditoria encontrou também limpeza destrutiva na rota `RecoverInterruptedPromotion` quando o runtime ativo já era válido: removia diretório rollback e depois manifesto em duas operações independentes.
- Commit `7e63def15d8487c3a71f6d3d7489c72457a4030d`: recovery passa a deixar intactos todos os backups quando ativo é válido; limpeza automática foi retirada dessa rota.
- Commit `d44fce129c936df424ddb695f1646d754402856b`: teste J16 antigo atualizado para garantir que par rollback completo e manifesto órfão continuam íntegros quando ativo já é válido.
- Estratégia atual é fail-safe e preserva dados, com custo de retenção/crescimento de backups. Política separada de expurgo/limite de gerações é pendente e não deve apagar backups antes de validação e retention review.
- Os commits foram enviados enquanto Windows build #2985 estava em progresso; por `cancel-in-progress: true`, a sequência anterior é substituída pela nova CI. O teste Windows/NTFS do run #2985 não conclui esta alteração final; aguardar nova CI terminal.
- J19 só será concluído após Ubuntu + Windows/NTFS + build + timeline + artefatos validarem o HEAD final. Não afirmar que falha simulada durante exclusão está testada: nenhum hook de injeção de falha foi adicionado nesta rodada.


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


## 08/12/2026 — Pré-registro: Estúdio IA conversacional e sincronismo prévio
- Pedido registrado em `docs/PLANO_RECONSTRUCAO_ESTUDIO_IA_E_SYNC_PREVIO_2026-12-08.md`: chat multimodal com áudio/transcrição, geração de imagens/vídeos, workspace amplo, projetos persistentes, motores verificáveis, atualizações seguras, roteamento do botão IA, tremulação em Pedidos e sincronismo prévio nas três entradas.
- Capturas registram Google embutido na Pesquisa; ComfyUI indisponível em 127.0.0.1:8188; Vídeos sem pipeline demonstrado; Projetos vazio; Motores sem prova de execução; Atualizações com SHA-256 ausente/bloqueio de download; botão IA do Ao Vivo com destino inadequado. Tremulação de Pedidos relatada.
- Requisito crítico: não aceitar letra de outra canção/versão. Para playback instrumental, identificar referência cantada correspondente, alinhar letra à voz e transferir cues somente com compatibilidade validada. Sem referência confiável, não inventar sincronização. Padrão de projeção: 3 linhas, configurável, pré-aviso ~1 s.
- Plano define lotes IA-0..3, SYNC-0..4, PED-0, B2 e aceite físico. Implementação ainda não iniciada. Preservar duas branches/layouts; não alterar main, não fazer merge, não tocar Android/APK/DeX.
- CI confirmado: Principal #2996/run 48087894135 SUCCESS, SHA dd2412780f4f813c9d511c7ce34844ceb496a000; Equipe #2998/run 48089131301 SUCCESS, SHA 36ce1a22a0532e1944239c4afc31b1ba969c0edb. Jobs cloud-worker-tests e build concluídos; artefatos Windows x64/portable/installer encontrados nas duas variantes.
- Score oficial 92/100, inalterado. CI não concede 6 pontos de B2 acústico nem 2 pontos de aceite físico Windows/Holyrics.
- Próxima ação: auditoria técnica sem código de IA, sync e Pedidos nas duas branches; depois registrar arquivos e lote mínimo antes de implementar.


## 08/12/2026 — Auditoria técnica inicial do Estúdio IA, sync e Pedidos
- Código Principal (#2996) inspecionado. Pesquisa usa WebView2 e monta pesquisa Google; Projetos é texto placeholder sem persistência; Imagens/Vídeos enviam prompt ao ComfyUI/Wan e mostram prompt_id, sem recuperação integrada da mídia final; Motores é catálogo + alguns health checks; Atualizações baixa para staging e corretamente não ativa artefato.
- Botão IA: OpenAiQuickPanel_Click chama OpenAiStudioWorkspace; se já inicializado, apenas reabre AiWorkspaceTab e mantém o painel interno anterior. Isso explica reabrir Atualizações se esse foi o último painel selecionado.
- Sync: AiPreparationCoordinator.WorkerLoopAsync consulta biblioteca/cache/perfis e LyricsPreviewService; não executa ASR de canto/alinhamento nessa cadeia. PrepareLocalAudioAsync calcula fingerprint e procura perfil exato/semelhante, mas não cria sincronização nova validada. MVocalToolkitClient tem health/align/job, sem transcrição e sem uso no orquestrador. WhisperX é opcional/local e fluxo de perfil exige revisão humana. A automação atual é recuperação de perfis já validados, não pré-sincronismo completo de gravação nova.
- Pedidos: AiPreparation_StatusChanged refresha a janela a cada evento de prioridade Request; RefreshRequestsWindow recria cartões, restaura scroll e foco. Hipótese prioritária para tremulação; reproduzir antes de fixar causa.
- Paridade: integração/coordinator/mVocal/WhisperX/AiSyncProfiles são idênticos nas duas variantes; AiStudioWorkspace, XAML, Requests e NextLyrics divergem e precisam de portagem seletiva. Nunca copiar XAML entre variantes.
- Pesquisa externa registrada em plano: mVocalToolkit MIT (licenças de engines/modelos separadas); TIFA código MIT mas pesos CC BY-NC-SA e sem português nos modelos publicados; MOSS-Music Apache 2.0 8B/CUDA como segunda opinião em GPU; Singhouse lyricsync CTC Fusion MIT separado do app AGPL-3, requer avaliação PT-BR; ELYSY MIT como referência Demucs+WhisperX; Chromaprint para near-duplicate, não para alinhamento de arranjos.
- Hardware da captura: 4 logical CPUs, ~7.9 GB RAM, AVX sem AVX2/FMA; geração local grande é inadequada. Sem API paga obrigatória; detectar incompatibilidade ou conectar runtime em outro computador do usuário.
- Nenhum código de produto alterado na auditoria. Próximo passo: registrar arquivos mínimos; implementar chat/runtime com capacidade real, integração ASR/alinhamento em pipeline, e reproduzir PED-0. Score 92/100.


## 08/12/2026 — Expansão de requisitos: ecossistema multi-IA, intervalos instrumentais e mídia de palco

### Correção de direção confirmada pelo usuário
Não basta recomendar novamente ferramentas. A entrega exigida é integrá-las em uma arquitetura coordenada, com agentes/serviços trocando resultados estruturados, comparando evidências e produzindo uma decisão única. O usuário quer que, ao chegar mídia por Ao Vivo, Próxima Música ou Pedidos, o pipeline inicie automaticamente pesquisa de versão, referência cantada, reconhecimento da letra, alinhamento, detecção de trechos vocais/instrumentais e preparação da projeção. Atalhos manuais devem existir, mas não substituir a automação.

### Orquestração cooperativa (proposta técnica a implementar)
- Criar um **Music Intelligence Orchestrator** com grafo de etapas e estado persistido por mídia: Intake/Metadata → Candidate Discovery → Recording Identity → Vocal Extraction → Singing ASR → Lyric Candidate Verification → Multi-Aligner → Arrangement/Tempo Transfer → Vocal/Instrumental Segmentation → Cue Timeline → Confidence Arbitration → Projection Package.
- Agentes especializados não conversam por texto livre sem contrato: trocam JSON tipado com IDs de mídia/candidato, timestamps, modelo/versão, idioma, confiança, evidência, licença, duração, custo computacional e erro. O orquestrador é a autoridade de estado e impede que uma hipótese seja tratada como fato.
- **Metadata/Discovery Agent:** extrair artista/título/versão/cover/remix/live/acoustic de título, canal, descrição e tags; pesquisar versões cantadas candidatas em fontes permitidas; não assumir que primeira busca é a correta.
- **Identity Agent:** comparar fingerprint Chromaprint/AcoustID quando aplicável, duração, estrutura, embeddings/assinatura acústica e alinhamento de seções. Fingerprint exato identifica a mesma gravação; semelhança não prova que é a mesma versão.
- **Vocal Separation Agent:** executar Demucs/MelBand-RoFormer ou modelo aprovado; manter mix original e stem vocal; medir qualidade/bleed e rejeitar stem degradado.
- **Singing ASR Agent:** avaliar Qwen3-ASR-1.7B como candidato principal para canto e música com BGM (modelo declara 52 idiomas e testes de canto, inclusive benchmarks; verificar idioma português e desempenho com repertório brasileiro). Comparar com mVocalToolkit/HeartTranscriptor/Whisper somente quando disponível. Não tratar ASR de fala como ASR de canto.
- **Lyric Verification Agent:** normalizar sem apagar repetição/ordem; comparar letra oficial/candidata com transcrição cantada em blocos; detectar versos ausentes, refrões duplicados, versão diferente, spoken intro e backing vocals; recusar candidatos conflitantes.
- **Alignment Agents em ensemble:** Qwen3-ForcedAligner (português suportado para pares texto-fala, mas validar canto), lyricsync CTC Fusion, Turbo Lyrics/wav2vec2 PT e/ou mVocalToolkit SOFA/HubertFA/TIFA conforme idioma/licença. Dois ou mais alinhadores independentes devem comparar fronteiras; usar votação/mediana ponderada apenas quando concordarem. Discordância grande, drift ou timestamps impossíveis geram revisão, não projeção.
- **Arrangement Transfer Agent:** quando entrada é playback, nunca tentar reconhecer fonemas inexistentes. Encontrar versão cantada que corresponda à mesma estrutura; obter cues na voz; alinhar introduções, compassos, refrões, cortes e mudanças de andamento entre referência e playback por anchors acústicos/beat tracking/DTW ou mapa temporal piecewise. Só transferir se a correspondência global e local passar gates; caso contrário aguardar validação.
- **Confidence Arbiter:** pontuar identidade da gravação, match da letra, qualidade vocal, alinhamento, estrutura e sincronismo entre agentes. Um LLM pode explicar divergências, mas não substituir métricas acústicas. Gate de aceitação calibrado com dataset PT-BR autorizado; alta confiança só é atribuída após validação real.
- **Human correction loop:** correção manual gera override versionado; não apaga evidências anteriores. Feedback pode melhorar perfil/caches, mas não retreinar modelo automaticamente nem enviar mídia privada.
- Persistência/replay: cada etapa é idempotente, retomável após crash, cacheada por hash/VideoId/versão de modelo; cancelamento e prioridades. Estados e logs visíveis na aba Projetos e Pedidos.

### IA conversacional multimodal — proposta de arquitetura
- Um único **Assistant Orchestrator** conversa com usuário em PT-BR e chama ferramentas/skills especializadas: pesquisa web com fontes, leitura de arquivos, geração de imagem, geração de vídeo, áudio/transcrição, projetos e motores. O chat não deve abrir Google como conteúdo principal.
- O modelo de conversa planeja e seleciona ferramentas; serviços determinísticos executam e retornam artefatos estruturados. A resposta só diz “gerado” após arquivo real persistido e prévia verificada.
- Áudio: captura, VAD/segmentação, transcrição PT-BR, revisão e resposta por texto/voz. Imagem/vídeo: prompts e anexos da conversa viram jobs ComfyUI; seguir WebSocket para progresso, consultar `/history/{prompt_id}`, recuperar arquivos por `/view`, guardar output e associar à mensagem/projeto. Não parar no retorno de prompt_id.
- Pesquisa aprofundada: busca multi-consulta, abrir e cruzar fontes, citações e resumo dentro do chat; separar evidência, inferência e opinião.
- Projetos: cada conversa pode ser projeto; persistir mensagens, anexos, jobs, modelos, outputs, logs, reexecução e exportação. Nunca enviar conteúdo privado ao GitHub.
- Modelo de chat local pequeno se o hardware suportar; adaptador opcional para runtime remoto na rede local do usuário. Nenhum endpoint pago obrigatório/oculto. Mostrar modo local/remoto e dados que saem da máquina.
- Para criação, catálogo de capacidades deve refletir runtime e modelo realmente disponíveis. Se GPU/modelo não atender, informar e oferecer rota para outra máquina do usuário; não renderizar botão falso.

### Intervalos sem voz e controle de palco (novo requisito funcional)
Detectar **vocal ativo**, **instrumental sem vocal**, **silêncio/pausa**, **fala**, **voz de fundo incerta** e **transição** em timeline, não apenas VAD de fala. Usar combinação de stem vocal, probabilidade de vocal/singing, energia vocal, ASR/CTC alinhado e suavização temporal. inaVAMOS pode fornecer rótulos gerais speech/music/other em janelas de 20 ms, mas não é suficiente isoladamente para separar canto de instrumental; inaSpeechSegmenter marca canto como música, logo não deve ser o único detector.

Cada projeto de música terá configuração **Comportamento nos intervalos sem voz** com três modos:
1. **Ocultar letras:** limpar/sair com as letras da tela durante instrumental e retornar no próximo trecho vocal.
2. **Manter fundo:** retirar apenas o texto e manter o fundo atual da projeção.
3. **Mídia de intervalo:** mostrar imagem fixa, sequência de imagens, animação ou vídeo selecionado pelo usuário durante trechos instrumentais; ao detectar a próxima frase, encerrar a mídia e voltar à letra.

Detalhes:
- O usuário pode selecionar uma imagem/vídeo global, por música ou por intervalo; preservar seleção na playlist e no projeto.
- Timeline terá segmentos com tipo, início/fim, confiança e mídia associada. Permitir editar pontos de entrada/saída e configurar fade/transição.
- A retomada da letra respeita a antecipação solicitada de cerca de 1 segundo, calculada a partir do primeiro fonema/ataque vocal validado; não revelar letra cedo durante instrumental.
- Debounce/histerese evita alternância rápida entre letra e fundo em backing vocals ou respirações; margem configurável e override manual.
- Se a classificação for incerta, comportamento seguro configurável (por padrão manter fundo e não exibir mídia errada). Nunca apagar/alterar o texto da letra armazenada.
- Vídeo/imagem de intervalo não pode bloquear o áudio nem a troca de cues; preloading e cache local antes da reprodução.
- Atalhos durante Ao Vivo: pausar automação de intervalo, forçar letra, forçar fundo, forçar mídia, avançar/voltar segmento e restaurar automático.

### Novas tecnologias encontradas nesta rodada (não são ainda dependências aprovadas)
- **Qwen3-ASR:** fonte oficial declara ASR para fala/canto/música com BGM em português, 0.6B e 1.7B; benchmarks de canto incluem M4Singer/MIR-1k/Opencpop/Popcs. O ForcedAligner 0.6B alinha texto-fala em português, mas os resultados publicados são de alinhamento de fala; canto exige teste próprio. Candidato prioritário para transcrição e segundo canal de evidência, não promessa de perfeição.
- **AutoKaraoke (GiacoBot):** pipeline de canto com Qwen3-ASR, Qwen3-ForcedAligner e MMS como segunda opinião; reconcilia divergências e usa envelope vocal para corrigir falhas. Excelente referência de engenharia reversa; licença GPL-3.0 e dependências/pesos precisam ser avaliados antes de incorporar código.
- **Turbo Lyrics:** alinhamento de stem vocal com wav2vec2 e faster-whisper; caminhos distintos para letra conhecida e ASR; possui modelos XLSR listados para português. Avaliar em CPU, modelo/licença e benchmark PT-BR.
- **inaVAMOS:** segmentação speech/music/other com decisão a cada 20 ms. Útil como detector geral auxiliar, mas não distingue por si só canto de instrumental.
- **Demucs:** separação de vocais, bateria, baixo e acompanhamento; útil para gerar stem vocal para ASR/alinhamento. Avaliar qualidade em playback/backs e licenças separadas de pesos.
- **LangGraph:** framework de grafo com estado, execução durável, streaming e human-in-loop; candidato para orquestrar etapas/agents. A implementação pode ser .NET como host principal e workers Python isolados via contratos HTTP/gRPC/JSON, sem obrigar migrar todo o desktop.
- **ComfyUI oficial:** fluxo correto é POST /prompt → acompanhar eventos via /ws → consultar /history/{prompt_id} → baixar arquivo via /view; atual implementação Lyravoxen deve ser completada para recuperar outputs, não apenas prompt_id.
- **OpenWOP/A2A/MCP:** opções de protocolo para workflow, agentes externos e ferramentas; avaliar somente se trouxer interoperabilidade real. Evitar introduzir várias camadas de protocolo sem necessidade.

### Critérios adicionais de aceite
- Os agentes devem deixar rastros de execução, contribuição, confiança e motivos de rejeição; demonstrar que cooperaram no mesmo job.
- Link submetido nos três pontos de entrada gera um único job correlacionado e prepara os metadados/letra/cues antes da projeção, sem bloquear reprodução.
- Teste negativo obrigatório: link A + letra B deve ser rejeitado, não projetado.
- Teste playback: versão vocal referência e playback do mesmo arranjo deve transferir cues; playback de outro arranjo deve ser recusado.
- Teste instrumental: os três modos de intervalo (ocultar letras, manter fundo, mídia selecionada) funcionam e a letra retorna com antecedência de 1 s.
- Teste de mudanças de andamento, introdução longa, solo, refrão repetido, backing vocals, falas, pausas e final instrumental.
- Conversa pode pedir pesquisa aprofundada, transcrição, gerar imagem e gerar vídeo; os resultados precisam ser artefatos reais e aparecer no histórico/projeto.

### Estado
Requisitos ampliados e pesquisa técnica registrados; ainda não há implementação desses novos itens. Score de conclusão permanece 92/100; não adicionar pontos por documentação, repositórios descobertos ou CI.


## 08/12/2026 — Expansão confirmada: agentes cooperativos e intervalos instrumentais
- Usuário reiterou: não quer novas listas de tecnologias, quer fazê-las funcionar integradas, com agentes trocando evidências e arbitrando resultados; sincronismo automático deve iniciar em Ao Vivo, Próxima Música e Pedidos. A IA de chat deve ser multimodal real: pesquisa aprofundada, áudio, imagem e vídeo.
- Novo requisito de palco: detectar trechos sem voz e oferecer três modos: (1) ocultar letras e retornar no canto; (2) manter fundo sem texto; (3) mostrar imagem/animação/vídeo escolhido durante instrumental. Retomar letra aproximadamente 1 s antes do próximo ataque vocal validado. Permitir seleção global/por música/por intervalo, preloading, fades e overrides/hotkeys.
- Arquitetura registrada: Music Intelligence Orchestrator com agentes Intake/Discovery/Identity/Separation/Singing-ASR/Lyric-Verification/Multi-Aligner/Arrangement-Transfer/Vocal-Interval-Segmenter/Confidence-Arbiter/Projection. Evidências tipadas e jobs persistentes; conflito resulta REVIEW/REJECTED, não projeção.
- Pesquisa nova: Qwen3-ASR declara canto + música com BGM e português; benchmark de canto publicado. Qwen3-ForcedAligner português é para texto-fala e precisa validação em canto. AutoKaraoke usa Qwen + MMS como segunda opinião e envelope vocal, mas GPL-3.0. Turbo Lyrics tem XLSR português e fluxo CPU. inaVAMOS classifica speech/music/other a 20ms, mas não distingue sozinho canto/instrumental; inaSpeechSegmenter rotula canto como música. Demucs separa stems. LangGraph opção de orquestração. ComfyUI ciclo completo /prompt → /ws → /history → /view.
- Nenhuma nova dependência aprovada ou código alterado; integração ainda pendente. Score 92/100, sem pontos por pesquisa/documentação.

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


## MEMÓRIA CRONOLÓGICA — 08/12/2026 — Run #3037 e especificação de sincronismo unificado

- Usuário enviou Windows build #3037, run ID `48159650957`, commit `6fcf9389aab707fb5aa0c16211f4cc111626a837`, branch `feature/ai-sync-original-left`. Run completed/success; jobs cloud-worker-tests e build SUCCESS.
- Commit separa fixtures de teste: Turbo-Lyrics com letra sem cabeçalhos de seção; mVocalToolkit com letra sectioned. Não altera algoritmo de produção, não prova precisão acústica.
- Foi explicado ao usuário que Ao Vivo, Próxima Música e Pedidos devem ser três portas de entrada do mesmo pipeline, com identificação exata de mídia, letra, áudio, timeline, cache por hashes/versões, estados e NeedsReview em caso de divergência.
- Fluxo Ao Vivo: carregar mídia, identificar vídeo e gravação, localizar letra, analisar e alinhar, verificar cues e acompanhar relógio real do playback.
- Fluxo Próxima Música: pesquisar YouTube, preparar timeline antecipadamente para o mesmo Video ID/gravação/letra; não reutilizar timeline de outra versão.
- Fluxo Pedidos: receber solicitação, resolver identidade/link/letra, preparar no mesmo motor e controlar estados recebido/identificado/em preparação/validado/precisa revisão/pronto/erro.
- Tecnologias integradas/documentadas: Whisper.NET/Whisper ASR, WhisperX/forced alignment, WordCueAligner e timeline/validação de cues. Testes sintéticos/lexicais já cobrem parte da robustez.
- Candidatos pesquisados mas não declarados integrados: mVocalToolkit (SOFA, HuBERTFA, TIFA, MCFL, mRefiner), MFA, turbo-lyrics/CTC, Demucs, librosa, whisper.cpp e Basic Pitch. Necessitam auditoria de licença e benchmark em canto PT-BR.
- Não fazer média cega de engines. Orquestrador/adaptadores devem preservar proveniência e comparar cobertura, fronteiras, fonemas, refrões, onsets e drift; desacordo mantém NeedsReview.
- Usuário também reafirmou IA híbrida online/offline, chat contextual, geração local de imagens/vídeos e upgrade de modelos/runtime. Estado comprovado: chat local Qwen3-0.6B/llama.cpp testado na Principal no run #3030; run #3035 / 48157631054 / SHA 63af0dd14080f7eeb6b4e2a35cca2f2e17074789 passou inferência com saída externa bloqueada e teste de histórico. Isso não comprova paridade na Equipe, qualidade geral do chat ou geração de imagem/vídeo. Biblioteca offline e WebView2 existentes; runtime visual não comprovado.
- Score musical permanece 92/100. 6 pontos acústicos aguardam 3 gravações autorizadas PT-BR, letras exatas, 2 anotações independentes, adjudicação, 2 execuções e métricas; 2 pontos aguardam teste físico Windows/Holyrics.
- Pedido de pesquisa ampla inclusive Dark Web foi interpretado como desejo por pesquisa técnica rigorosa. Registrar pesquisa apenas em fontes legítimas: repositórios/documentação aberta, papers, benchmarks e APIs autorizadas. Não usar Dark Web, dumps/credenciais/modelos não autorizados ou mecanismos de bypass; não contornar DRM, login, licença, paywall, rate limit ou endpoints privados.
- Atualizado `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md` com commit documental `708af78301acde04627bdc28744c75fde152dd70` e `RETOMADA_ATUAL.md` com commit `514818c21e04ce1eca0cb61238e9d0690625bc59` na branch Principal.
- Próxima ação: auditar SYNC-S3, estado atual de ambas as branches e teste offline estrito na Equipe; depois mapear o fluxo real Ao Vivo/Próxima/Pedidos antes de modificar o código. Não alterar main, não misturar Android/ArteMica/quizzes, não alterar layouts.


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


## 08/12/2026 — N6 sincronização autônoma multi-IA — espelho Principal

O usuário rejeitou sincronização manual como fluxo habitual. A expectativa é um motor autônomo de várias inteligências: cada engine analisa e confronta evidências, solicita reprocessamento/refinamento automaticamente e prepara timeline para projeção. Ajuste manual só pode ser diagnóstico/contingência. Resultado sem evidência suficiente não pode ser fabricado nem marcado como sincronizado.

Principal #3054 / run 48168007266 / SHA 8dcf925f11f7984bcf05213be8b9834dd0d7fbe1 SUCCESS em cloud-worker-tests e build. Equipe #3055 / run 48168097109 / SHA 759eb31871e25151819215dc9b68c74ec3b272c9 SUCCESS em ambos. Ambas geraram Windows x64, portable e installer. N5 #3052/#3053 falhou por igualdade exata de double 50ms; tolerância <0.001 ms foi aprovada em #3054/#3055. Não é prova acústica.

Auditoria da Equipe mostrou LyricEngineShadowRouter explicitamente shadow-only, mantém EffectiveCues originais e NeedsReview=true. VocalAlignmentComparisonService apenas compara timelines existentes; mVocalToolkit/Turbo-Lyrics ainda review-only. Não declarar orquestração/promoção automática implementadas.

A spec docs/AI_AUTONOMOUS_SYNC_N6_SPEC.md foi espelhada nesta branch. Ela formaliza identidade de áudio/letra por SHA-256, DTOs de evidência, jobs multi-engine, retries planejados, refinamento acústico em staging, seleção calibrada, integração Ao Vivo/Próxima Música/Pedidos/Biblioteca e UI sem ajuste manual obrigatório. Lotes N6–N14.

Score musical segue 92/100; oito pontos dependem de corpus acústico cantado PT-BR e aceite físico. Próxima ação: concluir auditoria dos entry points e implementar N6 com testes, após verificar Actions quiescente. Preservar layouts Principal left / Equipe right; não alterar main, não mesclar.


## 08/12/2026 — N6 implementado: contratos de evidência e gate de promoção

Pedido do usuário permanece como requisito de produto: não exigir correção manual de palavras/timestamps para sincronizar. O motor precisa usar várias engines, confrontar sinais, tentar recuperação/refinamento automaticamente e entregar resultado validado; quando a evidência for insuficiente, não declarar sincronismo nem fabricar tempos. Ferramenta manual só contingência/diagnóstico.

Código N6 criado nas duas branches em src/Lyravoxen.Desktop/Services/AutonomousAlignmentContracts.cs. Novos tipos incluem AlignmentEngineCapability, AlignmentCandidateMetric, AlignmentCandidate, AlignmentEvidenceBundle, AlignmentRetryPlan, AlignmentPromotionDecision, AlignmentEvidenceValidator e AutonomousAlignmentPromotionPolicy. Valida SHA-256 de áudio/letra e origem, identidade de versão/modelo/licença, idioma, duração, timeline e métricas finitas. Gate exige calibração/holdout pré-registrados, duas engines independentes e métricas acoustic/temporal/structural calibradas. Não é ainda orquestrador nem liga resultados à projeção.

Harness offline atualizado nas duas variantes com testes sintéticos de integridade, mismatch de áudio/letra, licença/revisão, duração, timeline inválida, NaN, falta de holdout/calibração/diversidade e cenário sintético positivo. Cenário positivo só comprova a lógica pura do gate; não prova qualidade do áudio ou canto PT-BR.

Commits Equipe: contratos c872af030edee9a7247dd3c8e13618163440d5a1; csproj 278d869b419b5d7dfb0debc8c8958248a47294f2; testes 25e9f09e0a13cdf12e1c5acf451cd7066edf890e. Principal: contratos 0a95b53b60101873592ed9d1e765607f6208c87e; csproj b504645282462603d0ba8ff2208885c46fbb256d; testes acc0012dfa6d08f4b234f6fdaaa9d9c41ae5f233.

Equipe CI #3060 / run 48172256783: cloud-worker-tests SUCCESS; build ainda executando Build Windows installer no último checkpoint, com x64 artifact 16220944861 e portable 16224290037; instalador pendente. Principal CI #3061 / run 48172266523 terminou SUCCESS em cloud-worker-tests e build, com artefatos x64 16221304564, portable 16224005351 e installer 16223142764.

Score funcional musical permanece 92/100 (não aumenta por contrato ou testes sintéticos). Próximo: N7 orquestrador idempotente e cancelável, conectando engines locais existentes com shadow + retries; N8 integrar Qwen3-ASR e separador vocal automático licenciado/gerenciado. Não ligar promoção em produção antes de corpus acústico PT-BR e holdout. Preservar ambas geometrias, main untouched, sem merge. Verificar Actions quiescente antes de novos commits.


## 08/12/2026 — N7 orquestrador: intenção e escopo pré-registrados

- Pedido: IA deve sincronizar sem exigir edição manual; engines precisam trabalhar juntas e se corrigir, com fallback/reprocessamento automático e resultado honesto quando não houver evidência.
- N6 foi aprovado nas duas branches no run #3060 (Equipe) e #3061 (Principal), ambos jobs cloud-worker-tests e build SUCCESS, com três artifacts por variante.
- Próximo lote N7 registrado em docs/N7_AUTONOMOUS_ALIGNMENT_ORCHESTRATOR_PLAN.md. Prevê orquestrador local-first, idempotente, adaptadores por capability/licença, concorrência limitada, cancelamento/timeouts, retries locais limitados, cache por SHA-256 e diagnósticos em shadow.
- N7 explicitamente não muda UI, layouts, projeção, fluxo de Pedidos/Biblioteca ou auto-promoção. Turbo-Lyrics ainda depende de vocal stem; seleção manual pelo operador não deve permanecer no fluxo final, então separador automático fica em N8.
- Próximos arquivos de código propostos: AutonomousAlignmentOrchestrator.cs (+ AlignmentRetryPlanner.cs se necessário); adicionar testes e csproj. Testes com fake adapters apenas para orquestração, nunca para afirmar precisão acústica.
- Antes de código N7, pré-registrar caminho e plano no RETOMADA/MEMORIA de ambas variantes e commitar documentos primeiro. Actions deve estar quiescente por cancel-in-progress.


## 08/12/2026 — Hardening da proveniência do N6 antes do N7

- Pedido vinculante: o usuário não quer alinhar/corrigir palavras e timestamps manualmente; a integração deve detectar conflitos e reprocessar automaticamente. Não promover uma métrica declarada pela própria engine sem proveniência verificável.
- Auditoria do N6 identificou risco: AlignmentCandidateMetric.Value e CalibrationId eram inseridos pelo candidato/adaptador, sem prova de quem calculou o score ou qual artefato/relatório sustentou o valor. Um adapter poderia preencher score alto; por isso não conectar N6 a produção.
- Alteração planejada antes do código: acrescentar provenance record por métrica (producer id/version/hash, evidence artifact SHA-256, benchmark manifest SHA-256, evaluation method id/version e calibration id); validator exige provenance coerente com bundle; promoção exige trust provider externo configurado, que confirme o relatório de calibração/holdout. Sem provider confiável, promoção deve continuar BLOCKED. O teste positivo usa fake trust provider somente para testar a função, não prova evidência acústica.
- Arquivos de código planejados: AutonomousAlignmentContracts.cs, tests/Lyravoxen.OfflineTests/Program.cs; csproj só se arquivos auxiliares forem criados. Portar igualdade para Principal/Equipe em um commit consolidado por branch; não tocar UI/layout/player.
- Contexto N7: infraestrutura deve reutilizar EngineExecutorContract, WorkerProcessLifecycle e HardwareCapabilityService; N7 apenas coordena em shadow, sem auto-promoção nem aplicação a projeção. Engines Qwen3-ASR e separador vocal serão adapters posteriores em N8; Turbo-Lyrics não pode depender de seleção manual do stem.
