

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



## Nova frente — Assistente IA visual (2026-12-07)
- Requisito solicitado: adicionar geração de imagem e vídeo à aba IA que hoje pesquisa/navega. Opção de workflows JSON com fluxo simples e amigável, sem edição manual. Preparação de runtime pelo app.
- Não implementado ainda. Preservar motor musical, navegação WebView2 e layouts. Modelos candidatos: FLUX.1 Schnell, Wan2.2 TI2V-5B e LTX-2.5; avaliar qualidade, VRAM, licenças e distribuição. ComfyUI tem API documentada mas GPL-3.0.
- Nenhum ponto somado ao 92/100 da engine musical.
## Novo escopo multimídia registrado — separado da conclusão musical (2026-12-07)
- Nova solicitação: o Assistente IA também deverá oferecer criação de imagens e vídeos, além de pesquisa; o operador quer a opção JSON e não quer abrir PowerShell.
- A tab atual é pesquisa WebView2 + biblioteca offline; não há geração visual ainda. A implementação deve ser um painel interno novo, sem alterar as abas superiores/identidade visual, com motor visual independente de Whisper/WhisperX.
- Arquitetura preliminar a avaliar: adaptador de runtime local iniciado/parado pelo próprio Lyravoxen; preparação e downloads guiados; detecção de VRAM; workflows JSON seguros/import-export; presets iniciais incluídos no pacote; diretório de modelos fora do installer base; fallback online só opcional e após configuração/consentimento.
- Modelos candidatos e licenças estão em seção de pesquisa acima. Nenhuma tecnologia foi integrada até este registro.
- Não adicionar a multimídia ao percentual funcional 92/100 do motor musical. Criar métricas próprias quando houver implementação verificável.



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


## CI #2687/#2688 — validações auxiliares observadas
- Principal e Equipe passaram C# static checks, AI layout parity, source asset integrity, WhisperX evaluator diagnostics, Cloudflare Worker e formulário público. Teste mobile remoto estava in_progress na última consulta.
- Não declarar os runs terminais nem atribuir artefatos enquanto os jobs estiverem em execução. Build Windows e quatro pacotes ainda pendentes de confirmação.
- Percentual ponderado continua 92/100.


## Atualização dos testes de CI de recuperação (2026-12-07)
- A falha inicial #2677 foi no continuity guard: os cabeçalhos obrigatórios da memória tinham sido deslocados no checkout daquele run; o build foi ignorado. Os marcadores de raiz foram restaurados nas duas branches.
- Equipe #2678: Build e validação de assets terminaram SUCCESS, mas o workflow foi cancelado durante Test cue timeline por push subsequente. Sem artefatos; run não é aprovação terminal.
- Principal #2679 e Equipe #2680: a adição do teste estático gerou primeiro TypeError de path, depois NameError de Path. A auditoria do log revelou ainda que o bloco estava posicionado após sys.exit. O bloco foi reposicionado antes da saída e alterado para usar ROOT_DIR.
- Estado corrente: Principal #2685 run 47893995107 SHA `e241aee180746c1696f760a0336a1958a195fc7d`; Equipe #2686 run 47894005898 SHA `8d27ab4f4c2c3e50b16ea241593f758c68cdaebf`. As duas estavam queued/pending na última leitura. Não considerar aprovadas nem afirmar artefatos antes da conclusão.
- Progresso ponderado permanece 92/100.
# AI Lyrics Sync Engine — Progress Record

Updated: 2026-12-06
Repository: https://github.com/jabesguitar/Lyravoxen
Working branch: `feature/ai-lyrics-sync-engine`
Base: `main` (read-only)

## User-approved scope

- Windows desktop only.
- Android/APK project must not be modified.
- Add the feature without changing or removing existing working behavior.
- Recognize transposed versions (including one/two semitones and a full tone lower/higher).
- Recognize shortened arrangements and removed/repeated sections.
- Produce word-level timing, save a reusable sync file/profile immediately after successful analysis, preferably before playback.
- Apply the same engine to all Windows routes that can load, prepare, queue, or play a song.
- Update contextual Help/F1 whenever the feature is introduced.

## UI placement approved

Main AI Sync Studio: new `✨ Assistente IA` tab inside the existing right-side `SyncTabs` on `▶ Ao vivo`.
Compact status: Ao Vivo link/load area and player status.
Preparation status: `＋ Próxima música`.
Per-item status: Windows `📥 Pedidos` cards.
Remote status/actions: Windows-hosted remote-control UI only, not the Android APK.

## Verified routes from current Windows source

- Ao Vivo link: `LoadYoutube_Click` -> `LoadVideoAsync`.
- Prepared next song: `PrepareNext_Click` -> `PlayNextPrepared_Click` -> `LoadVideoAsync`.
- Requests window: `PrepareRequestAsNext` sets next song; actual play uses `PlayNextPrepared_Click`.
- Remote requests: `RequestPickForRemote` -> `PrepareNextForRemote`.
- Remote library: `LibraryPickForRemote` -> `PrepareNextForRemote`; immediate play calls `PlayNextPrepared_Click`.
- Remote pasted YouTube link: `SetNextFromUrlForRemote` -> `PrepareNextForRemote`.
- Remote queue: `QueueAddForRemote`; `PromoteQueue` promotes next; `MaybeAutoAdvance` plays automatically.
- History: `HistoryList_SelectionChanged` -> `LoadVideoAsync`.
- Library YouTube item: `LibrarySong_SelectionChanged` -> `LoadVideoAsync`.
- Offline library audio: `LibrarySong_SelectionChanged` -> `PlayLocalAudio`; must be included in profile lookup and playback-clock integration.
- Requests `OpenRequest` opens the URL but is not itself a player route.

## Online/offline search and compact panel added

The user approved an offline-capable AI and a compact panel that opens on click. The following UI foundation is now committed:

- Added the top-toolbar `✨ IA` button to open the compact assistant without navigating away from the current screen.
- Added the `✨ Assistente IA` subtab inside the existing `SyncTabs` area.
- Added `MainWindow.AiQuickPanel.cs`: compact floating window with two separate actions:
  - `Buscar offline`: searches existing local library entries by title, artist, and saved lyric text, and can load the selected local audio or YouTube library item.
  - `Buscar online`: opens Google results inside an embedded WebView2 within the compact panel; requires internet.
- Exposed `LiveAudioTranscriptionService.IsModelInstalled` and display of the existing local Whisper model readiness in the AI studio.
- Updated contextual F1 help and the architecture spec.

Offline capability distinction:
- Local library search works without internet immediately, using only data already stored on the computer.
- Existing live audio transcription uses Whisper.net locally and stores `ggml-base.bin` under `%LOCALAPPDATA%\\Lyravoxen\\Models`; its first model download requires internet, and later inference runs locally without uploading captured audio.
- This Whisper transcription is not yet the requested sung-lyrics forced word aligner. Word-level forced alignment, pitch/tempo normalization, shortened-version matching, and instrumental-to-vocal reference transfer are still pending.
- The current compact panel is a UI foundation, not a finished AI music search engine. Online search is browser-based Google search; lyric/provider integrations and result import are future work.
- No progress/cancel/retry UI for model downloads has been added yet. This remains a required follow-up before presenting first-time model setup as polished.

## Changes made on working branch

1. Added `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md` (approved architecture, UI placement, matching requirements, candidate technologies, persistence, non-regression and validation plan).
2. Added `Models/WordCue.cs` (word start/end timing model; legacy `LyricCue` retained).
3. Added `Models/SyncProfile.cs` (arrangement-specific profile, confidence and Prepared/NeedsReview/Validated status).
4. Added `Models/MusicFingerprint.cs` (metadata and audio fingerprint fields).
5. Added `Services/SyncProfileStore.cs` (atomic JSON profile persistence with temp-file promotion and validation).
6. Expanded the spec with history/library/offline audio, remote, queue promotion and auto-advance routes.\n7. Added the compact online/offline search panel, AI Studio subtab, local model readiness indicator, and contextual help.

## Latest branch commits

- `94c5b8d7953e52f839341edf8bf91c8ee8176d30` — initial architecture specification.
- `4ca485dd3863b1d6cd769524ca52896cc89a0350` — WordCue model.
- `0d2892b8dd5e050a67da6c502938c9acf366ff79` — SyncProfile model.
- `00841c878e5222271983ac1412b0ba5627600576` — MusicFingerprint model.
- `9f74be5ee19d191342996f40d04fa10436d1105d` — atomic SyncProfileStore.
- `b75511438f1f95595b2c4d5ce4725bd53ffe3700` — expanded route map.\n- `bd5193ac431b1a9a950227dc651d3ce2728326ef` — toolbar entry point.\n- `c494b346dc9bd301ebebb208ec5b2c50bdc74a58` — compact online/offline search panel.\n- `54cd65624e6457dbfdade168c80f0444a35bb4c9` — local model readiness property.\n- `dea611126a815200d34a4a0a061d0cc3add3bd50` — Assistente IA subtab.\n- `8f767c249e905858006210fc6ab9674eb714bee6` — show model readiness.\n- `0f6ed01f8ea55f50e7a48aa6155c6e6e4106e527` — local result detail display.\n- `7e7144a40ae99997d887bf62e97af3ee7cc1497a` and `7730ff4659ce1a8cd3ee32918f5b2ea64b697cd8` — contextual help.\n- `f6d80591bad3c51d03ff00d132a4de8bf887896f` — offline/online/hybrid architecture.

## Current stage and pending work

Stage: foundation models/persistence and first online/offline search UI added; complete AI engine orchestration and actual lyric alignment are not yet integrated.

Next:
1. Inspect project test structure and current persistence conventions.
2. Add unit tests for word cue normalization, profile identity, atomic save/load and malformed files.
3. Implement a single idempotent Windows engine coordinator and profile lookup.
4. Integrate preparation into all verified entry routes without duplicate jobs.
5. Add compact panel progress/cancel/retry for first model download and add actual online lyric/reference provider adapters.
6. Integrate word-level timeline with existing phrase cue projection, seek/pause/resume and Holyrics.
7. Add pitch/tempo/shortened-arrangement alignment pipeline and evaluate models/licenses/CPU fallbacks.
8. Update F1 Help and test every route listed above.
9. Run Windows build and test workflows on this branch; record actual results.

## Validation status for this turn

- Confirmed the Windows workflow `.github/workflows/windows-build.yml` runs on pushes to `main`, pull requests targeting `main`, or manual dispatch. It does not automatically run for pushes to this feature branch.
- Queried workflow runs for the latest commit; none were associated with the feature branch commit.
- The current execution environment does not have the .NET SDK, so a local Windows build/test could not be run here.
- No pull request was opened and no merge was performed, to preserve the no-merge workflow. Build validation remains pending in the Windows GitHub Actions environment.
- XAML/C# source was updated through GitHub file commits; do not label this build-verified until the Windows workflow succeeds.

## Safety / integrity

- No direct changes to `main`.
- No Android/APK paths or workflows changed.
- No merges performed.
- No claim that the new engine is functional or tested yet; only the foundation files and specification have been committed.


## User direction captured — automatic event workflow (2026-12-06)

The operator clarified that the separate AI search assistant is not the mechanism that should prepare songs. The normal playback workflow must be automated independently, with no mandatory manual search/result selection.

Approved target behavior: Ao Vivo starts player loading immediately and identifies the song, reuses a saved profile, finds lyrics, and prepares sync in parallel; Próxima música starts preparation as soon as the existing Prepare action is used while the current song keeps playing; Pedidos starts background preparation when a request is received; Biblioteca, Histórico, queue, auto-advance, and Windows remote-control routes reuse the same idempotent coordinator. No AI step may delay playback/projection. If analysis is unfinished, playback proceeds and analysis continues. Ask only for genuine ambiguity or low confidence. Preserve validated/manual profiles and save arrangement-specific profiles. Keep assistant search separate from automatic preparation.

### Implementation status clarification

This conversation reviewed the actual branch specification, progress log, main window XAML/code-behind, and Requests route. The current implementation still does not contain the shared automatic preparation coordinator or word-level sung-lyrics alignment. The compact assistant offline search currently filters local library entries; online search currently opens Google in WebView2. The request import path already calls PrecheckRequestLyrics(), but this is not evidence that the new AI sync coordinator is integrated. Do not describe end-to-end automation as implemented until route-level code, engine, tests, and a Windows build verify it.

### Bible AI proposal captured (not implemented)

Proposed separate contextual assistant in the existing Bible workspace: search passages by reference/topic/phrase and show exact references/version; cross-reference passages while separating Bible quotations from generated explanation; draft study/sermon/devotional outlines and reading sequences with references; summarize chapter context with distinction between text and interpretation; build projection-ready verse sequences while preserving current Bible controls; suggest connections between service theme, readings, and songs in the library; work offline with installed/local Bible text and use online research only by opt-in; respect Holyrics/local Bible source licensing and never invent verses or silently change versions. Proposal only; no Bible AI controls or behavior have been implemented.

### Visual walkthrough supplied

Two conceptual UI illustrations were generated to explain placement and operator flow. They are mockups, not screenshots of a running build and not evidence of completed functionality. One shows the live workspace with background preparation and a separate assistant panel; the other illustrates preparation across Live/Next/Requests/Remote and a proposed Bible assistant.

### Next implementation batch

1. Inspect/map actual Windows source files for every route and existing lyric precheck.
2. Implement an idempotent AiPreparationCoordinator with in-flight job deduplication, reference-counted cancellation, priorities, observable stages, session guards, and CPU-aware concurrency.
3. Add profile identity lookup and cache-first resolution (validated profile → local lyrics/cache → permitted online provider → needs-review fallback).
4. Integrate Ao Vivo and Próxima Música first; prove playback starts immediately and Prepare starts work before Play Next.
5. Integrate request arrival/precheck and per-card statuses; reuse work when promoted to next.
6. Integrate library/history/remote/queue/auto-advance/local audio without duplicate analysis.
7. Implement lyric-provider adapters and forced word alignment for sung lyrics; do not mistake Whisper speech transcription for this capability.
8. Add Bible assistant as a separate optional panel, preserving current Bible version/source behavior.
9. Test dedupe, cancellation, stale-session suppression, profile protection, offline no-network behavior, priority scheduling, and route reuse.
10. Run Windows build and functional event-flow tests; record actual CI evidence before marking complete.

No code for the shared coordinator or Bible assistant was added in this conversation; this entry records clarified product direction and the implementation plan accurately.


## Implementation batch — shared pre-play lyric lookup (2026-12-06)

### Code committed

- Added `Services/AiPreparationCoordinator.cs`: a Windows-side single-flight coordinator keyed by YouTube video ID. Concurrent requests for the same ID reuse the same in-flight lookup; a two-slot semaphore bounds concurrent catalog lookups; completed jobs are released from the in-flight registry so long event sessions do not retain every song indefinitely.
- Integrated the coordinator into `LoadVideoAsync`: the live player route starts lyric discovery in the background after URL validation and does not await the AI lookup before initializing playback.
- Integrated `RefreshNextLyricsPreview`: preparing a next track now uses the same coordinator, so a lookup started by the live route can be reused by the next-track preview and vice versa.
- Integrated request prechecks (`QueueLyricsCheck`) with the same coordinator. Existing request arrival/import logic already invokes `PrecheckRequestLyrics`, so incoming requests now share/deduplicate the same lookup work.
- Updated F1 help to explain the background lookup and explicitly distinguish lyric discovery from the not-yet-implemented sung-word alignment.

### Batch commits

- `96c40a6537e44e13707a189a22de7af05d3a0da8` — shared coordinator foundation.
- `24c733a8169660095127da5aaa99da9b2b4552e0` — start lookup on live player load.
- `b0b9c3a9f2a1f354363aae36b7c6b0ea2f76eea8` — reuse coordinator for next track and requests.
- `ba65c7ceb1c2d3a4662ac32951cc616140b17d1b` — release completed jobs from in-flight registry.
- `1612bdefee90da8712d279cd4465c3cb027dc960` — contextual help update.

### Exact current capability boundary

This batch automates and deduplicates **lyrics discovery/precheck**, not the complete AI sync requested. The current `LyricsPreviewService` may find an already synchronized library/catalog result or plain lyrics, but no new forced word-level alignment of sung audio is generated by this coordinator. It also does not yet update all remote/queue/local-audio routes or expose per-item progress states. Do not label the music fully synchronized merely because this precheck completed.

### Validation

- Source paths and existing route implementations were inspected from the working feature branch before changes.
- `LoadVideoAsync` starts the coordinator without awaiting it, preserving the playback path.
- Next-track preview and request precheck call the same service keyed by video ID.
- A real .NET build and runtime test were not run in this environment. Do not claim compilation or live-event validation. CI remains to be run on the Windows workflow.

### Next batch

1. Add explicit preparation states and progress UI for Ao Vivo, Próxima música, and each Pedidos card.
2. Promote next-track jobs above background request jobs; keep the current live track highest priority.
3. Add profile/cache lookup before online lyric lookup, including `SyncProfileStore` persistence lookup.
4. Integrate queue/remote/history/library routes and local media identity.
5. Build actual forced alignment for sung lyrics and transfer validated timings to phrase/word projection.
6. Add tests for single-flight deduplication, retry after transient errors, stale session suppression, and offline network prohibition.


### Follow-up UI batch — shared preparation status

- Added `AiPreparationStatusText` to the Assistente IA studio so the operator can see which entry point is currently checking lyrics.
- Ao Vivo updates the shared status when its background lookup starts and completes.
- Próxima música updates the same status while the preview is prepared.
- Pedidos updates the status when a request precheck runs.
- This is a single latest-activity indicator, not yet independent per-request progress cards or a multi-stage forced-alignment progress bar.

Commit: `46b1118345177238c1b26bdf244b5794d4fecfdc` — status display; `f6f4935a02307aef967123aff55e8c0fa2e97a79` — status updates from entry points.


### Live workspace status strip

Added `LiveAiPreparationStatusText` immediately below the YouTube/control toolbar. When Ao Vivo starts a background lyrics lookup, the operator sees the activity on the live workspace itself; when the result returns, it displays the lookup outcome only if that video is still the current player item. This avoids a late result from a previous track overwriting the current live status. The AI Studio also retains the latest activity from Ao Vivo, Próxima música, and Pedidos.

Commits: `faa3e2eec0d90fcdfa46a74deda33d603689a0e7` (live status label); `3a87460caa9e61655bb33ab137774ddbc532efb6` (status updates and current-video guard).


### Error-state handling

The live/next/request status indicator now changes to an explicit unavailable message when a lookup throws, instead of leaving a stale "searching" message visible. Commit: `6759a4325822b786dc96043183db898204a498f4` (newline correction after status error handling commit `450f56b73eb37fb4b5ce63d51f1639a05eb117c4`).


## Lote 2 — prioridade real, snapshots e descoberta de perfis (2026-12-06)

### Implementação

- Reescrito `AiPreparationCoordinator` como fila de prioridade com até dois workers.
- Prioridades explícitas: `CurrentPlayback` (máxima), `NextTrack`, `Request` e `Background`.
- Uma solicitação duplicada entra no mesmo trabalho. Se ainda estiver aguardando, pode ser promovida sem criar uma segunda análise. Se já estiver em execução, não é duplicada.
- Cada trabalho recebe uma cópia isolada dos dados relevantes da biblioteca para evitar leitura concorrente de objetos WPF mutáveis.
- A música atual é enviada com prioridade máxima depois que seus metadados são resolvidos.
- Próxima música e controle remoto usam a prioridade de próxima faixa.
- Todos os pedidos são enfileirados, sem o antigo limitador serial local; a fila global decide a ordem e mantém o limite de workers.
- O coordenador procura primeiro candidatos de perfis de sincronização locais. A busca de perfis é best-effort: falha de leitura não impede a pesquisa normal de letras.
- `SyncProfileStore` ganhou descoberta de candidatos por composição e busca estrita por impressão digital do arranjo + revisão da letra. A busca estrita não devolve perfil de outra gravação.
- A interface sinaliza quando há perfis candidatos locais, mas não aplica tempos automaticamente sem identidade de arranjo confirmada.

### Testes adicionados (ainda não executados)

- Teste determinístico do agendador com worker único e tarefa bloqueadora: verifica a ordem Música atual → Próxima promovida → Próxima faixa → Pedidos → Background.
- Verifica que a promoção de um job já enfileirado não gera execução duplicada.
- Verifica que chamadas duplicadas compartilham o mesmo resultado.
- Testa descoberta de perfis mesmo com um arquivo JSON danificado na pasta.
- Testa que a consulta estrita exige fingerprint de arranjo e revisão de letra correspondentes.
- Testa normalização de identidade com acentos e pontuação.

Arquivos de teste: `tests/Lyravoxen.TimelineTests/Program.cs` e `Lyravoxen.TimelineTests.csproj`.

### Correção de integridade nesta rodada

A revisão encontrou literais de string multilinha inválidos em `MainWindow.NextLyrics.cs`; eles foram convertidos para escapes C# válidos (`\n`). O arquivo foi conferido novamente para garantir que não restassem quebras físicas dentro de literais comuns.

### Commits principais do lote

- `4f39b1edb7396eaf42460370a77c75f33786c9f7` — scheduler com prioridades e snapshots.
- `c042b2fa04c72ca833645ea92f0c6cb48841cb6a` — proteção contra job duplicado durante promoção.
- `8c9ab9cc2adf07bff2653edc5f22ea9ddc883675` — prioridades por tipo de entrada.
- `cb6f082081515062fd8885b146dcf2553d55ee4c` — pedidos enviados à fila global.
- `2f18be2fe779a26b419e8fef9f3ce285e123f032` — descoberta segura de perfis locais.
- `1e793d4872f1f7143c3b7bf2b7816b3d44eda7d1` — testes de perfis.
- `253b1ea96bb837c4b5a6805f699a17e825a1d709` — falha de leitura de perfis não bloqueia a descoberta de letras.
- `5049758b22fcbd242f3f138afeb52f9a22d36d8b` — correção dos literais multilinha C#.
- `56d6a4fc9f79c82d56fe15d0cd5a475595bc5338` e `570514f2238fcc145259f26baf1379b24b0b160a` — indicadores de perfis candidatos.

### Limites e validação

- O mecanismo de prioridade organiza consultas de descoberta de letras, não executa ainda alinhamento forçado de áudio cantado.
- Perfis locais são encontrados e apresentados como candidatos; aplicação automática exige fingerprint real do arranjo, ainda não gerado pelo motor de áudio.
- Não foi executado `dotnet build` nem o projeto de testes nesta sessão. A compilação real e os testes continuam pendentes; não marcar este lote como validado em runtime.
- Não houve execução de workflow CI nesta branch. Nenhuma alteração foi feita em `main` ou nos caminhos Android.

### Próximo lote

1. Integrar identidade e estado de preparação nas rotas de fila e controle remoto, incluindo promoção sem reconsulta.
2. Implementar estado por item de pedido (aguardando, identificando, letra encontrada, perfil candidato, pronto, revisão, falha).
3. Criar persistência do resultado de preparação e política de cache local/online/offline explícita.
4. Definir a representação de perfil por composição + arranjo + revisão da letra e proteger perfis validados.
5. Começar o adaptador de alinhamento word-level, mantendo compatibilidade com `LyricCue`.


### Follow-up corrections and documentation

- Live preparation now waits until the current track metadata is resolved and includes that transient current-track record in the local profile candidate lookup, even when the track was not previously saved in the library (`4cd0093354bd3686f6bc9b52b81d96cf5aaac1cf`, `9d9fc0683bae050827b0098aae14333bc49670df`).
- Request cards and remote next-song feedback also show when local profile candidates exist (`570514f2238fcc145259f26baf1379b24b0b160a`).
- F1 help distinguishes the compact panel's local library search from the automatic coordinator's saved-profile candidate lookup (`7e396c0560ca8913ab0f8e23109cccde2ff7d759`).
- An edit briefly landed on a duplicate legacy source path outside the approved Windows Desktop folder; it was immediately reverted in `c8b515e59f19f6045eeb6c55a9d7075730efc3c8`. No lasting change remains on that path. The approved implementation is in `src/Lyravoxen.Desktop`.
- Static delimiter/string checks: balanced braces and no physical newlines inside normal C# string literals in the modified desktop sources. The console test file's only multiline raw-string cases are existing JSON fixtures.
- Runtime status: `dotnet` is unavailable in the current execution environment, so neither the Windows build nor the console tests were executed. Workflow supports manual dispatch, but no workflow-dispatch action is available in this session; no CI run is claimed.


## Lote 3 — estado individual e busca offline para áudio local (2026-12-06)

- O coordenador agora expõe o estado de cada vídeo: aguardando na fila ou em execução, com a prioridade efetiva.
- Cada cartão de pedido mostra se a música está aguardando ou sendo preparada, em vez de exibir apenas uma mensagem genérica.
- A fila remota também recebe o estado individual de preparação para cada item.
- A reprodução de MP3/WAV local inicia uma busca offline de perfis salvos pela identidade da composição. O resultado só atualiza a interface se o mesmo áudio continuar selecionado, evitando estado atrasado de outra faixa.
- Perfis encontrados permanecem candidatos até que a identidade do arranjo seja confirmada; nenhum tempo de gravação diferente é aplicado automaticamente.
- F1 atualizado para explicar a busca offline em áudio local.

Commits:
- `947f74ed4bcc3d0d5aa71b2eb2a059ea62039759` — estado por vídeo no coordenador.
- `9a2394eff3ef2f837b10601add74b9651c0ee966` — estado por pedido.
- `8010b088e9d8ffcae58c2a8da17cf58e180d9861` — estado por item na fila remota.
- `4b5e15692f85773bb0bf81fe0184f53e8752b6e4` — testes do estado da fila.
- `6ad53ccd172286e89978dfba1054c2056794f1fb` e `2cd91c0939803a9dd3567db5c410faa2006ccb41` — descoberta offline de perfis no áudio local.
- `4309cef7dc99d7b13abbcf61562a849564d2f365` — ajuda atualizada.

Validação: revisão estática de delimitadores e strings nos arquivos de implementação; build/testes ainda não executados porque `dotnet` não está instalado no ambiente. A fila de prioridade e os testes foram adicionados, mas aguardam execução no Windows CI.


## Lote 4 — modos explícitos Offline / Híbrido / Online (2026-12-06)

- Adicionado seletor persistente na subaba Assistente IA.
- Offline executa somente consulta local de biblioteca/cache e perfis salvos; o coordenador não chama o lookup HTTP. A opção continua sem rede mesmo ao usar Verificar/forçar atualização.
- Híbrido utiliza o caminho local-primeiro já existente e só recorre ao catálogo externo quando não encontra dados locais.
- Online utiliza uma nova rotina de consulta externa direta, sem retornar antecipadamente apenas por encontrar uma letra local/cache. Perfis locais ainda são inspecionados como candidatos, sem aplicar sincronização de arranjo não verificada.
- O modo é salvo em `%LOCALAPPDATA%\\Lyravoxen\\ai-preparation-mode.json` com gravação temporária + substituição atômica.
- A identidade do job inclui o modo, impedindo que uma solicitação Offline se junte a um job Online/Híbrido já enfileirado e acabe fazendo rede.
- Corrigido o cache: um resultado `OfflineNotFound` não bloqueia uma futura busca Híbrida; o modo Híbrido pode tentar a rede depois de uma ausência local.
- Testes adicionados para garantir que Offline não invoca nenhum delegate de rede, inclusive com force refresh, e que Híbrido/Online usam seus caminhos distintos.

Commits principais:
- `d340a1e664a5c3383e12e38cc239e47d1a91d7d1` — enum e política de modo no coordenador.
- `7ddaa52feb2e5e10a8acf6e01c98a76cf0d72533` — busca local sem rede.
- `082d939c9a3d9607adad87e862bf170e231ae9f2` — persistência de modo.
- `a543bc33b064c24bca03e924606146a35584d342` — carregar modo salvo.
- `28655150876ff773f4408d042eddca444f00458b` — seletor e persistência da escolha.
- `eb780f7a5c0bf2fccf404542c2ab865206bcd272` — UI do seletor.
- `4d50eabb3d2070be9adab70dd86c4798dd5155f1` — force refresh respeita Offline.
- `9e553f621e551e59e36358ba967e4718c558da59` e `81d74ca712be9bf4a39531dc15fa5558a45674d6` — separar jobs por modo.
- `0d0742d83b7e4e84d1905eb0088d317cb2c3edb0` e `61d83e4b95792d8e1ba458bd25f5f80ca39ccd1f` — busca online direta.
- `3b36841d499bb7b27d72d2cd6400bf8e7245f821` — testes dos três modos.
- `d76148a906dcd3a84a378760075c51217644755a` — cache offline não bloqueia fallback híbrido.

Validação: conferência estática dos arquivos e XAML; build e execução dos testes seguem pendentes por ausência do SDK .NET no ambiente atual.


### Modo de preparação — revisão de integridade

- O modo agora também é aplicado ao botão Verificar letra e às consultas iniciadas pelo controle remoto.
- A identidade da fila combina modo + ID do vídeo. Assim, trabalhos Offline não se juntam a trabalhos Híbridos/Online, mesmo que a mesma faixa seja solicitada em paralelo.
- O Online usa um método dedicado que consulta metadados e catálogo externo diretamente; o Híbrido usa a rotina local-primeiro; o Offline usa somente cache/biblioteca local.
- A revisão final detectou que a remoção de jobs concluídos ainda usava a chave antiga (somente ID). Corrigido para remover pela chave composta modo+vídeo (`07207eed20701edacf7f88bea998d472ffb4cb39`), evitando retenção de jobs após a conclusão.


### Offline manual lookup and cache refinements

- The manual `Buscar letra` action now searches saved local lyrics when Offline is selected; it does not invoke online catalog APIs.
- Remote next-song name lookup also stays local in Offline mode.
- Added local title/artist search over saved library lyrics and regression tests for hit/miss behavior.
- Explicit user-triggered actions labeled online (such as the compact panel's `Buscar online` and external-source lookup) remain online actions; the Offline selector governs automatic preparation and the `Buscar letra` path, not an explicit opt-in to external browsing.
- Offline misses expire after 15 seconds so newly saved lyrics can become visible without restarting the app. Hybrid ignores OfflineNotFound cache entries and can still fall back to online sources.
- Persisted mode values are validated; corrupt/unknown values safely fall back to Hybrid.

Commits: `233b36c9184de2ca584fa61c4df061b6e0da37dc` (offline title/artist search), `0bcaafbb8eac434b1ed760d632d37ce421da9ced` (manual search offline path), `fb44d85e98454ddaea1bd37ed3226d36529c43da` (remote name lookup), `6c403779cb0d498aa8e21e5802572007f3868dbb` (offline search tests), `130aaeadcb14692589bfb81b586e2908cc661929` (help clarification), `44389079d0a1870180f65183bf313dc91414ad1e` (offline cache expiry), `38bd3c686da774e9ead5ab622035d0f9d90b0cee` (mode enum validation).


### Proteção do reconhecimento local em Offline

O serviço Whisper existente baixa o modelo na primeira execução. Para respeitar a escolha Offline, `StartAutoRecognitionAsync` agora bloqueia esse início se o modelo não estiver instalado e informa como instalá-lo uma única vez usando temporariamente Híbrido/Online com internet. Assim, selecionar Offline não dispara download implícito do modelo. O gerenciamento com consentimento explícito, barra de progresso, cancelamento e verificação de integridade ainda é pendente.

Commit: `78e1710ac69726ad294ed214af783b4b731f8572`.


## Lote 5 — proteção de sincronizações validadas

- `SyncProfileStore` agora oferece sobrecargas que usam a pasta padrão `%LOCALAPPDATA%\\Lyravoxen\\SyncProfiles`.
- Antes de substituir um perfil existente, carrega o estado atual. Um perfil `Validated` não pode ser substituído por um candidato `Prepared`, `NeedsReview` ou por outro `Validated` com confiança inferior.
- A escrita continua usando arquivo temporário e substituição atômica.
- Testes cobrem rejeição de downgrade e preservação do perfil validado original.

Commits: `c408a86029102ed3dd2686ee06e7cb7172165173` (proteção e overloads), `969833473fbf4b47ea695526bbc723c76f7dcabd` (testes).

Limite: a proteção atua no armazenamento. A geração automática de fingerprints de arranjo e o alinhamento word-level ainda não alimentam o store.


## Lote 6 — adaptador de palavra para projeção legada

- Criado `WordCueProjectionAdapter` para converter timestamps de palavras válidos em `LyricCue` compatíveis com o projetor atual.
- Agrupa por limite de palavras, pontuação terminal e pausas entre palavras.
- Cada frase recebe o tempo real de início da primeira palavra do grupo; o adaptador não estima nem inventa tempos.
- Testes adicionados para agrupamento, pausa, pontuação e descarte de timestamp inválido.

Commits: `52853acf23052adcb3942424afae1510c4040345` (adaptador), `6b949d322760f4bdd45d40a2ba8e293f5172f11a` (inclusão na suíte), `6bd13fd5fc0b13e6009276fa7dbad5aa2a5b1b85` (testes).

Limite: o adaptador só transforma WordCue já existentes; ainda falta produzir esses tempos por alinhamento real de áudio cantado e aplicar perfis após confirmação de fingerprint.


### Consentimento do modelo Whisper

- Antes do primeiro download do modelo Whisper, o Lyravoxen agora informa que é um download único e pede confirmação explícita.
- Se o operador recusar, o reconhecimento não começa e a reprodução permanece disponível.
- Quando o download termina com sucesso, o indicador de prontidão do modelo é atualizado sem reiniciar o aplicativo.
- Em Offline, a proteção anterior continua impedindo qualquer download automático.

Commits: `80dfc7b24a93c5585831950c5b4134b933f7dbfa` (consentimento), `c30c43cb7a798bd44ae9c9f61b36be4c96b47f34` (atualização do status).

Pendente: progresso percentual real, botão de cancelar/retry dedicado e verificação de integridade/hash do arquivo baixado.


### Correspondência estrita de perfis

A consulta de fingerprint exato agora exige `Validated` por padrão. Um perfil com arranjo e revisão correspondentes, mas ainda `Prepared` ou `NeedsReview`, não será devolvido como candidato automaticamente aplicável. Existe opção explícita para recuperar candidatos não validados em fluxos de revisão.

Commit: `e0d4cadca089468f6ac1a81c7d2f90a38088e2c7`.


## Handoff and current checkpoint

Created `docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md` with the current implemented scope, test coverage added, exact validation limitations, non-regression rules, and next execution batches.

Handoff commit: `16efd567e1e791a981bd36a575b50c0d3e15454a`.


## Lote 7 — estados granulares, cache persistente e proveniência (2026-12-06)

Commits:
- `82d017a202999633aeb31e595b7880b127500757` — feed de estado, cache persistente e testes de isolamento.
- `4ee2f75ef9abae3afb96526f9ed700acbdc82b56` — integração do cache e do feed ao coordenador.

Implementado:
- `AiPreparationStatusFeed`: snapshot thread-safe e evento `Changed` para comunicar a etapa, chave do trabalho, vídeo, modo, prioridade, horário e mensagem.
- O coordenador publica `Queued`, `Identifying`, `FindingLyrics`, `Ready`, `NeedsReview` e `Failed` nos pontos que realmente executa. As fases `LookingUpProfile`, `Aligning` e `Saving` estão modeladas, mas não são publicadas como concluídas porque o motor ainda não realiza alinhamento cantado nem grava perfil WordCue.
- `PreparationResultCache` salva resultados positivos em JSON atômico no LocalAppData, com SHA-256 como chave, vídeo, modo, origem, versão do mecanismo, timestamps e expiração padrão de 30 dias.
- Cache separa Offline, Hybrid e Online e rejeita versão/schema/identidade divergentes ou entrada expirada.
- Resultados transitórios `NotFound`/`Error` não são persistidos, evitando que uma ausência temporária bloqueie novas descobertas.
- Cache é consultada antes de perfis/letras quando não há force refresh. Resultado recuperado continua anexando candidatos de perfis locais.
- Testes de regressão adicionados para recuperação de texto/tempos, isolamento do modo Offline e invalidação por versão do mecanismo.

Limites e cuidados:
- O campo de proveniência `Source` diferencia local-library, hybrid-lookup e online-catalog, mas os resultados disponíveis ainda vêm do atual LyricsPreviewService; isso não é reconhecimento de gravação nem alinhamento musical.
- O cache não armazena nem marca perfil como Validated.
- O evento é disparado de worker thread; UI deve usar Dispatcher antes de tocar controles WPF.
- Ainda falta conectar o feed a uma lista visual por música/cartão. O estado atual é uma API interna reutilizável.
- Não foi executado `dotnet build`, teste console ou teste Windows nesta sessão. Não declarar compilação validada.


## Lote 8 — UI de estados por faixa + identidade de áudio local (2026-12-06)

Commit: `58be143841f1da672bab5a9869f46048b89e148c`

- O feed de estados agora alimenta as superfícies Windows de Ao Vivo, Próxima Música e Pedidos.
- A UI converte cada estágio real em texto claro e consulta o último estado por vídeo/modo, incluindo estados finais.
- O coordenador publica também consulta de perfil e persistência do resultado em cache.
- Adicionado fingerprint SHA-256 do áudio local decodificado via NAudio, normalizado por ganho e sem serviço externo.
- O hash é guardado no item da biblioteca para evitar decodificação repetida.
- Testes foram adicionados para identidade de áudio, ganho, duração e transições do feed.
- Limitação explícita: fingerprint atual identifica conteúdo de áudio local, não é invariável a transposição/andamento e não substitui Chromaprint nem fingerprint de arranjo.

## Lote 9 — revisão da letra e aplicação segura de perfil Validated (2026-12-06)

Commit: `096bdb7ebe2fbe14e9118d04b254c7d2e8ae2c09`

- Adicionado hash determinístico de revisão de letra, normalizando finais de linha.
- Reprodução MP3/WAV calcula e persiste fingerprint quando ainda não existe.
- O fluxo procura perfil Validated com composição, fingerprint de áudio e revisão de letra exatos.
- O perfil só é convertido e aplicado ao relógio local quando não há cues existentes, preservando sincronização manual/salva.
- A aplicação exige confiança mínima 0.90; perfil não exato ou NeedsReview não é aplicado.
- Testes adicionados para rejeitar gravação diferente, revisão divergente e perfil que exige revisão.

## Painel percentual ponderado — 2026-12-06

A checklist oficial está em `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`. Pesos somam 100 pontos. Estado atual: **60% de implementação ponderada; 40% restante**. Isso não significa 60% validado em execução: o bloco Windows build/test permanece 0/10 porque o ambiente não tem .NET SDK e não existe execução CI no novo HEAD.


## Lote 10 — timestamps experimentais por token e rascunho WordCue (2026-12-06)

Commit: `ee94fee34c13e3d9d6041ef3dee460222ef922d9`

- Whisper.net 1.9.1 agora usa `WithTokenTimestamps()` durante o reconhecimento local.
- Cada segmento de transcrição expõe palavras com início/fim derivados dos timestamps dos tokens, convertidos para o relógio absoluto da reprodução.
- `WordCueAligner` faz alinhamento ordenado por LCS entre palavras reconhecidas e a linha de letra fornecida; palavras ausentes não recebem tempos inventados.
- Quando a confiança por linha é >= 0.55, as palavras alinhadas entram no rascunho.
- Ao parar/concluir o reconhecimento, o aplicativo salva um perfil `NeedsReview` com revisão da letra, tempos de palavra e nota de que o fingerprint de arranjo ainda está pendente.
- Perfil de rascunho nunca é aplicado automaticamente e não pode passar pelo gate de fingerprint exato.
- Testes adicionados para alinhamento completo e parcial, preservação dos tempos e ausência de invenção de timestamps.

Limite técnico: Whisper token timestamps são experimentais e correspondem a ASR, não a forced alignment de uma letra de referência. A precisão em canto, coral, instrumentos altos e backing vocals precisa ser medida em Windows com áudios reais. O engine não marca o resultado como Validated.

A checklist ponderada atualiza a cobertura de implementação para **66%**, com **34% restantes**. Build/teste real continuam sem execução.


## Lote 11 — gerenciador Whisper com progresso, cancelamento, retry e integridade (2026-12-06)

Commit: `a9ecb44debd478f57c0ee83f654902690047c3f0`

- Criado `WhisperModelManager` com URL oficial versionada v4 do modelo base utilizado por Whisper.net 1.9.1.
- Download em streaming com progresso percentual e contagem de MB.
- Cancelamento real durante requisição e cópia; arquivo temporário incompleto é descartado.
- Botões Windows para cancelar e tentar novamente; o consentimento aceito é preservado durante retries da mesma sessão.
- Validação do tamanho oficial (147.951.465 bytes) e SHA-256 oficial antes da promoção atômica do arquivo.
- Modelo existente é verificado por SHA-256 antes de ser reutilizado; arquivo inválido é isolado e exige nova instalação.
- Workflow Windows passou a executar também em push para `feature/ai-lyrics-sync-engine`, sem tocar no workflow Android.
- GitHub Actions Windows build #1660 foi iniciado para o commit; resultado ainda estava em andamento na última consulta.

Fonte do tamanho/hash: manifesto do modelo Whisper.net v4 no Hugging Face; detalhes registrados no checklist.


## Lotes 12–14 — integridade do fingerprint, precedência Offline e cancelamento compartilhado (2026-12-06)

Commits:
- `dec3d4dea296a55ef1f5609734e26b45decc53e6` — invalidação do fingerprint quando o arquivo muda; build/test/portable/installer green.
- `c7627cd76df656269022642109aa8139fce5a5a0` — letras atuais da biblioteca, inclusive itens offline, prevalecem sobre cache antigo.
- `85ac179e5bd79accb1358b8be57acfe0664b8be0` — teste de cancelamento do último solicitante.
- `17ff204432e17559afeb3107a1b94788833a21d5` — serialização de jobs pesados de fingerprint.

Implementado:
- Fingerprint salvo na biblioteca é invalidado se tamanho ou LastWriteTimeUtc do áudio mudar.
- Fingerprint jobs são serializados por um semáforo global para evitar decodificação simultânea pesada em PCs antigos.
- Letra atual salva na biblioteca tem precedência sobre cache remoto antigo, inclusive em item marcado Offline.
- Consulta de perfil considera também mídia offline.
- Coordenador mantém contagem de solicitantes: cancelar um solicitante não cancela tarefa compartilhada; quando o último solicitante sai antes do início, a tarefa é removida da fila e recebe estado Cancelled.
- Feed limita retenção a 200 estados recentes.

## Lote 26 — auditoria de isolamento Offline/Híbrido (2026-12-06)

A revisão das rotas da interface encontrou caminhos de consulta por nome e prévia de URL que chamavam diretamente o catálogo, fora do coordenador/modo selecionado. Isso podia permitir tráfego externo inesperado enquanto o operador estava em Offline e ignorava a prioridade local do modo Híbrido.

Correções feitas na branch:
- A política de busca por nome agora recebe biblioteca e modo explicitamente: Offline consulta somente a biblioteca local; Híbrido procura local primeiro e só usa fallback externo se não houver resultado; Online consulta diretamente o catálogo.
- A dica automática do campo de URL passou a usar o coordenador compartilhado e o modo persistido, em vez de chamar `CheckAsync` diretamente.
- A busca de letra da música atual e a verificação de nome da próxima música passaram a respeitar a mesma política.
- A resolução de ordem artista/título e o fallback automático Vagalume foram bloqueados em Offline; ações online explícitas do operador continuam separadas.
- Testes determinísticos cobrem Offline hit/miss sem chamada de rede, Híbrido local-primeiro/fallback e Online direto.

Commits deste lote: `d524237cdf32a028f616b6714ced1d238410e830`, `4435b0e13a3daf4c34ae113cca6775c8b93ec2f4`, `a00861a11b18e2801bd9a9c34f67b05c8eb3300e`, `9219ff34b41c249c4aa618569fa1432503f7f122`, `2f4fd07623847ee0c087e8c9a441162cf962cbd0` e `bfb0f57fd3ee773e360103b04a3e4842280a207b`.

Validação: CI Windows dos commits funcionais está em execução no momento do registro; não declarar build/teste aprovado até conferir o resultado terminal do último run. Percentual permanece **87/100**: correção de isolamento e testes de regressão não preenchem os itens de alinhamento acústico/arranjo restantes.
- Testes adicionais para invalidar fingerprint alterado, prioridade de letra Offline e cancelamento de tarefa sem solicitantes.

Validação:
- CI #1676 completou build, testes, pacote portátil e instalador com sucesso.
- CI #1678 concluiu build e testes após o lote de cancelamento; empacotamento em andamento na última consulta.
- CI #1679 verifica o commit mais recente que serializa fingerprint jobs.
- Cobertura ponderada: **82% implementado; 18% restante**. Dois pontos da checklist ficam reservados para teste manual em PC Windows real e aceite do operador.


## Validação Windows e checklist atualizada (2026-12-06)

- CI #1676: build, testes, pacote portátil e instalador concluídos com sucesso.
- CI #1678: build e testes concluídos com sucesso após os testes de cancelamento do último solicitante; empacotamento também avançou.
- CI #1679: build concluído e bateria de testes em execução para o último commit de serialização do fingerprint.
- O ambiente desta conversa não possui .NET SDK; todas as validações de compilação citadas vêm do runner Windows do GitHub Actions.
- Checklist ponderada: **82% implementado, 18% restante**. Os dois pontos finais de validação estão reservados para teste manual em PC Windows real, captura de áudio e projeção/Holyrics.

## Correção/expansão dos estados publicados (2026-12-06)

O feed agora publica explicitamente:
- `LookingUpProfile`: antes de procurar perfis locais.
- `Saving`: somente enquanto persiste resultado de descoberta no cache local.
- `Aligning`: enquanto compara palavras reconhecidas por Whisper com a linha de letra.
- `SavingProfile`: enquanto grava o perfil WordCue como `NeedsReview`.
- `NeedsReview`: após salvar o rascunho; não significa sincronização validada.

`Aligning` é um alinhamento ASR assistido e experimental, não forced alignment musical. O perfil continua sem fingerprint de arranjo quando não há identidade local exata e nunca é promovido automaticamente para Validated.


## Correção matemática do percentual (2026-12-06)

A auditoria encontrou que a versão anterior da checklist somava 108 pontos, não 100. O valor de 82% foi supersedido e não deve ser reutilizado. A nova checklist `AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md` redistribui os pesos para exatamente 100 e registra **76% concluído / 24% restante**. O ajuste não representa perda de código; corrige somente o cálculo.

## Lotes adicionais — perfil local revisável e reprodução palavra a palavra (2026-12-06)

Implementado:
- Rascunho WordCue recebe fingerprint SHA-256 do áudio local quando existe arquivo local; o hash e metadados são garantidos pelo helper `EnsureFingerprintAsync`, que detecta alteração do arquivo durante o cálculo.
- O rascunho continua `NeedsReview`; nunca é validado automaticamente.
- Aba de sincronização manual ganhou ação explícita "Validar perfil revisado".
- A aprovação exige composição exata, fingerprint local exato, revisão de letra não vazia e exata, confiança mínima de 90% e ao menos uma palavra válida.
- A ação mostra uma amostra com timestamps das primeiras 12 palavras e exige confirmação explícita. Recusar mantém `NeedsReview`.
- Proteção contra conclusão atrasada: a aprovação não altera a música atual se a faixa mudar durante operações assíncronas.
- A busca de perfil exato falha fechada quando não há revisão de letra.
- `WordCuePlaybackClock` seleciona palavra ativa por tempo absoluto; ProjectionWindow destaca a palavra atual em perfis locais exatos e validados. Pause/seek para trás e para frente não dependem de ponteiro incremental.
- Holyrics continua recebendo cues por frase; destaque palavra a palavra no Holyrics ainda falta.

Validação:
- CI #1691 passou build/testes e empacotamento para o relógio/destaque local e fingerprint.
- CI #1695 passou build/testes da aprovação manual e limite de confiança.
- CI #1697 passou build/testes após proteção contra faixa obsoleta.
- CI #1698 passou build/testes e pacote portátil com amostra temporizada; instalador estava em andamento.
- CI #1699 valida bloqueio quando a revisão da letra não existe.

Checklist oficial: **79% concluído; 21% restante**.


## Lote 15 — teste de integridade do modelo local (2026-12-06)

Foi ampliada a regressão do `WhisperModelManager`: além de verificar tamanho e cálculo de progresso, o teste cria um arquivo esparso com o tamanho nominal correto, mas conteúdo/hash incorreto. A chamada de instalação deve rejeitá-lo, isolá-lo com sufixo `.corrupt.*` e não tratá-lo como modelo válido. O teste não baixa o modelo nem depende de rede.

O teste foi adicionado à suíte console. A execução será registrada pelo workflow Windows #1702. Não há aumento de percentual funcional por este teste isolado: a checklist ponderada permanece em 79% / 21% restante.

## Lotes de áudio local — fingerprint em streaming e coordenador unificado (2026-12-06)

- O fingerprint local foi refeito para decodificar e gravar amostras normalizadas em spool temporário, calcular SHA-256 incrementalmente e manter uso de memória constante em relação à duração da faixa.
- A versão do fingerprint passou a `sha256:v2:`; caches antigos são invalidados e recalculados.
- O cálculo continua serializado por semáforo e verifica tamanho/data antes e depois para detectar alteração do arquivo durante a leitura.
- `AiPreparationCoordinator.PrepareLocalAudioAsync` agora concentra fingerprint, candidatos de composição, revisão da letra e busca de perfil Validated exato.
- O fluxo local MP3/WAV consome o resultado do coordenador e mantém proteção contra conclusão atrasada de faixa anterior.
- Testes adicionados para recuperação de perfil local exato e limpeza do spool após áudio inválido.

Validação:
- CI #1707 passou compilação, testes e pacote portátil; instalador Windows estava em execução.
- A bateria inclui o teste de coordenador local, checksum do modelo Whisper e falha fechada sem revisão da letra.

Checklist atual: **81% concluído / 19% restante**.


## Atualização de validação — CI #1706 e #1707 (2026-12-06)

- CI #1706 concluiu com sucesso: build/publish Windows, suíte completa de regressão, pacote portátil, geração do instalador Inno Setup e upload dos artefatos.
- CI #1707 passou build, testes completos (incluindo limpeza do spool em áudio silencioso) e pacote portátil; instalador e upload estavam em andamento na última consulta.
- Checklist: **81% concluído / 19% restante**. Os dois pontos finais de aceite manual continuam reservados para reprodução em PC real, captura física e projeção/Holyrics.


## Resultado final CI #1707 (2026-12-06)

CI #1707 concluiu com sucesso todas as etapas: build/publish Windows, testes console, pacote portátil, geração do instalador Inno Setup e upload dos artefatos. A regressão de áudio silencioso confirmou que o spool temporário é removido mesmo quando o fingerprint falha. Checklist permanece em 81% concluído / 19% restante; os pontos restantes de validação exigem PC e equipamentos reais.


## Lotes 18–19 — assinatura harmônica transposta e confiança individual por palavra (2026-12-06)

Implementado:
- Fingerprint local calcula um perfil de energia por classe de altura via FFT janelada, normaliza e canonicaliza rotações de 12 semitons. O resultado `chroma-v1` é salvo em `LibraryVideo.ArrangementHash` e copiado no snapshot do coordenador.
- Rascunhos WordCue passam a guardar `ArrangementSignature`; o fluxo local consulta perfis da mesma composição com assinatura harmônica correspondente, mas fingerprint exato diferente, e mostra esses perfis como candidatos de possível outra tonalidade.
- A assinatura harmônica é apenas filtro de candidatos. Ela não substitui o SHA-256 exato, não comprova sequência temporal/andamento e nunca autoriza aplicação automática. A aplicação continua exigindo gravação exata, letra exata e perfil Validated.
- Testes usam acordes sintéticos transpostos (C maior/G maior) para confirmar assinatura comum, e C menor para confirmar distinção. Outra regressão confirma que uma assinatura harmônica semelhante não ultrapassa a trava de fingerprint exato.
- `WordCue.Confidence` é mantida em cada palavra. A aprovação de perfil exige confiança global mínima de 90% e nenhuma palavra válida abaixo de 82%; a prévia de confirmação mostra a confiança individual.

Validação:
- CI #1709 e #1710 passaram build e regressões da confiança individual.
- CI #1711 passou build, testes, pacote portátil e instalador com assinatura chroma v1.
- CI #1716 passou build e testes para candidatos de arranjo e revisão da assinatura; geração do pacote portátil estava em andamento.
- CI #1717 passou build e testes, incluindo a trava de fingerprint exato para candidatos transpostos; empacotamento estava em andamento.
- CI #1712–#1715 identificaram erros de tipo/contagem em array durante integração; corrigidos usando `Length` e revalidados em #1716/#1717.

Checklist ponderada recalculada: **83% concluído; 17% restante**.


## Lote 20 — seleção e aplicação automática somente de correspondências seguras (2026-12-06)

Implementado:
- `LyricsPreviewService` calcula score de correspondência de título/intérprete, margem para o segundo candidato comparável e quantidade de candidatos.
- A política `IsSafeAutomaticMatch` só aceita letra sincronizada, intérprete compatível, score mínimo 6, candidato único ou margem mínima 1, ao menos duas frases e texto suficiente.
- Score/margem/quantidade são persistidos na cache (schema 2; engine version 3) para que um resultado recuperado mantenha as mesmas travas.
- Ao Vivo aplica e salva automaticamente apenas quando a música atual ainda é o mesmo objeto/sessão e não existe letra/cue manual. Próxima música e Pedidos salvam apenas correspondências seguras. Resultados ambíguos, plain text ou artista divergente não são aplicados automaticamente.
- Proteção de métricas ausentes/NaN: candidato count precisa ser >0; score e margem precisam ser finitos. Testes específicos foram adicionados.

Correções de CI:
- #1718/#1719 apontaram métricas não preenchidas no caminho `Pick` e escopo de margem no caminho `PickByNames`. Ambos os caminhos agora calculam score, margem e quantidade.
- #1720 passou build e testes para os caminhos de correspondência forte, ambígua e texto sem tempos.
- #1721 está validando também os testes fail-closed para métricas ausentes ou não finitas.

A checklist sobe de 83% para **84%** (rotas automáticas 5/6). Restam 16 pontos, principalmente forced alignment real, matching temporal/andamento de arranjo, integração palavra-a-palavra no Holyrics e aceite físico em Windows.


## Lote 21 — auditoria final das rotas e semântica correta da confiança (2026-12-06)

Auditoria de rotas concluída:
- Ao Vivo: `LoadVideoAsync` chama `QueueAiLyricsPreparation` com prioridade CurrentPlayback.
- Próxima música: `RefreshNextLyricsPreview` chama o coordenador com NextTrack.
- Pedidos: `PrecheckRequestLyrics/QueueLyricsCheck` usam o coordenador com Request.
- Controle remoto/fila: adicionar `req`, `lib` ou `url` chama `QueueLyricsCheckIfNeeded`, que usa o mesmo coordenador.
- Histórico: `HistoryList_SelectionChanged` chama `LoadVideoAsync`, entrando no mesmo fluxo do Ao Vivo.
- Biblioteca MP3/WAV: seleção local chama `QueueLocalProfileDiscovery` e `PrepareLocalAudioAsync`.
As seis rotas estão conectadas; os testes físicos de ponta a ponta permanecem na etapa de aceite manual.

Precisão terminológica adicionada:
- O valor de `WordCue.Confidence` produzido por `WordCueAligner` mede similaridade textual entre a letra fornecida e os tokens reconhecidos. Não mede confiança acústica do Whisper nem precisão temporal.
- A propriedade de compatibilidade `Confidence` foi preservada para não quebrar consumidores; o alinhador expõe também `LexicalSimilarity`.
- Interface e documentação passam a dizer "compatibilidade/similaridade textual" para não induzir interpretação probabilística.
- O limite de 82% por palavra e 90% médio é um filtro lexical conservador; continua faltando forced alignment acústico real.

Checklist: **85% concluído / 15% restante**.


## Lote 22 — assinatura temporal de progressão harmônica (2026-12-06)

O fingerprint local evoluiu de histograma harmônico global para uma sequência temporal de 12 segmentos:
- Cada janela FFT contribui para o segmento relativo à posição na duração total.
- Cada segmento guarda energia das 12 classes de altura.
- A sequência é normalizada e canonicalizada por uma única rotação global de semitons, preservando a ordem relativa dos acordes.
- O prefixo mudou para `chroma-temporal-v2:`; assinaturas `chroma-v1` são invalidadas e recalculadas.
- A assinatura segue sendo candidata, não identidade exata. Não substitui SHA-256 e nunca permite aplicar perfil automaticamente.
- Testes sintéticos confirmam C→F e G→C como progressões transpostas equivalentes, distinguem F→C (ordem invertida) e aceitam mudança uniforme da duração por acorde (6s para 7s). Mudanças locais de andamento, cortes/repetições de seção e identidade completa do arranjo continuam pendentes.

CI #1723 passou build e testes de sequência temporal/transposição; CI #1724 passou build, testes incluindo mudança uniforme de duração e pacote portátil; instalador estava em execução na última consulta.

Checklist ponderada: **86% concluído; 14% restante**.


## Lote 23 — integridade temporal fail-closed para WordCue (2026-12-06)

Implementado `WordCueTimelineValidator`:
- Rejeita palavras sem intervalo positivo (StartSeconds deve ser estritamente menor que EndSeconds).
- Rejeita sequências fora de ordem e sobreposição superior a 80 ms.
- Permite pequena sobreposição de até 80 ms para tolerar bordas de token do ASR.
- `SyncProfileStore.CanValidateDraft` e `ValidatedSyncProfileApplicator` aplicam a mesma validação antes de marcar/aplicar perfil.
- Entradas inválidas não são silenciosamente descartadas: o store preserva as palavras para que a validação falhe fechada.

Testes cobrem zero duração, fim anterior ao início, intervalo positivo, pequena sobreposição permitida, sobreposição excessiva rejeitada e perfil com palavra inválida não descartada.

CI #1727 passou build, suíte completa, pacote portátil e instalador. CI #1728 passou build e suíte completa; empacotamento estava em andamento.

Checklist: **87% concluído / 13% restante**.


## Lote 24 — retenção limitada do feed de status e diagnóstico CI (2026-12-06)

- Diagnóstico dos runs #1735–#1738: Restore e Windows publish/build passaram; todos falharam na etapa `Test cue timeline`, impedindo criação dos ZIP/installer.
- #1735 falhou em regressão de conversão WordCue→LyricCue; o teste expõe que as frases retornadas não correspondem à segmentação esperada.
- #1736 e #1737 falharam por declaração local duplicada `boundedStatusFeed` no Programa de testes (CS0128); a falha ocorreu durante compilação do projeto de teste, depois do publish da aplicação.
- #1738 compilou e falhou na asserção de retenção do status feed. A lista de testes já esperava limite de 200 itens, enquanto o feed mantinha 250; alinhado `MaxRetainedStatuses` a 200 e removida constante antiga não utilizada.
- Commit corretivo: `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`.
- Próximo passo obrigatório: Windows CI deve confirmar a regressão de 200 itens e executar toda a suíte. Não declarar sucesso até o workflow terminar.
- Percentual ponderado permanece **87/100**. Correção de teste/limite não acrescenta capacidade funcional; os 13 pontos restantes continuam dependentes de forced alignment musical verdadeiro, identidade completa de arranjo, aplicação segura para fontes externas/YouTube, projeção palavra-a-palavra no Holyrics e aceite físico no Windows.


## Prioridade de idioma — decisão de produto registrada (2026-12-06)

Português brasileiro (`pt-BR`) é o idioma prioritário para descoberta e seleção de letras no AI Lyrics Sync Engine. Ranking deve favorecer versões brasileiras que correspondam à gravação e tenham sincronismo confiável. Preservar texto original; não traduzir automaticamente; rotular idioma/versão; permitir seleção manual e não reduzir precisão temporal ou identidade de gravação apenas para satisfazer a preferência linguística.

Roadmap futuro registrado em `AI_LYRICS_SYNC_ENGINE_HANDOFF.md`: independência do Holyrics/Rolyrics; catálogo bíblico modular com validação de licenças; Utilitários (imagens, vídeos, slides e sorteios); Temas independentes para letras/Bíblia/sorteio com fundos estáticos e animados; importação/exportação celular-PC; acervo próprio de letras e pesquisa prévia de bibliotecas/repositórios open source. Nada disso é declarado implementado nesta frente atual.

Após correção do limite de retenção: build #1738 ainda falhou na asserção; correção publicada em `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`. Aguardar CI antes de marcar a regressão como resolvida.


## CI #1739 — resultado parcial verificado (2026-12-06)

Run `47684066288` / commit corretivo `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`: Restore, Windows Build, Test cue timeline e Package portable ZIP passaram. Upload Windows build e upload ZIP também concluíram. Inno Setup instalou; Build Windows installer continuava em execução no último polling. Não há confirmação de conclusão/artefato do instalador neste registro. Checklist segue **87%**.


## Resultado final — Windows CI #1739 (2026-12-06)

- Run ID: `47684066288`; estado final: **completed / success**.
- Windows restore e publish/build: passaram.
- `Test cue timeline`: passou integralmente, incluindo retenção de 200 estados e demais regressões da timeline.
- Pacote portátil ZIP: gerado e enviado.
- Executável Windows: upload concluído.
- Inno Setup: instalação, compilação do instalador e upload concluídos.
- Percentual ponderado permanece **87/100**, pois este lote corrigiu regressão e recuperou a validação/empacotamento; não implementou novo item de capacidade da checklist.
- Próxima etapa: avançar nos pontos funcionais restantes com os testes protegendo o estado estável. O aceite físico do PC/projeção ainda requer validação do usuário.


## Lote 25 — avaliação técnica para forced alignment musical (2026-12-06)

Pesquisa de referências open source para os pontos restantes do alinhamento:
- WhisperX (`m-bain/whisperX`, BSD-2-Clause conforme documentação/repositório): alinhamento fonético por dynamic programming e timestamps de palavras. Bom candidato de backend opcional; requer runtime Python/PyTorch/modelos, tem custo de instalação/armazenamento e precisa ser medido em CPU Windows antes de adoção. Não resolve sozinho as repetições/estrutura de canto; exige segmentação e validação.
- ELYSY (`gabrielxcom/elysy`, MIT): aplicação de referência que combina separação vocal Demucs, WhisperX, correspondência da letra e refinamento manual/tap. O repositório declara suporte a português, mas a atividade e maturidade aparentes são pequenas (5 commits e 11 stars no resultado consultado); usar como estudo de fluxo e não como dependência central sem auditoria e teste.
- Ax-Easy Lyricist Sync Desktop: fluxo relevante para canto: Demucs → detecção/reconhecimento de linhas → alinhamento MMS_FA → verificação por atividade vocal e timestamps Whisper. Precisa auditar licença, modelos, suporte a pt-BR e compatibilidade de empacotamento antes de reutilizar.
- Lyrics-to-Audio-Alignment (Rupak Vignesh): pesquisa de alinhamento de voz cantada monofônica por segmentação estrutural + HMM, mas depende de ferramentas/modelos antigos; referência acadêmica, não integração direta.
- Xingyu Lyrics Aligner: referência local-first para alinhamento de letra confiável com WhisperX CTC e worker CPU, mas a descrição é orientada a CJK; não assumir qualidade pt-BR.

Decisão provisória: não substituir o WordCueAligner nem afirmar forced alignment real com base nesses projetos. Próxima implementação deve criar um backend opcional e isolado, contrato JSON versionado, execução cancelável e timeout, gestão de modelo sob consentimento, limite de memória/CPU, fallback ao fluxo atual NeedsReview e validação temporal fail-closed. Prototipar com amostras pt-BR autorizadas e instrumental/vocal antes de conceder pontos. Nenhum modelo grande deve ser obrigatório no instalador base.

Fontes consultadas: https://github.com/m-bain/whisperX ; https://github.com/gabrielxcom/elysy ; https://github.com/Ax-Easy/Ax-Easy-Lyricist-Sync-Desktop ; https://github.com/rupakvignesh/Lyrics-to-Audio-Alignment ; https://github.com/wangjiqing/xingyu-lyrics-aligner .

Progresso permanece **87/100**: esta etapa é pesquisa/arquitetura, não capacidade entregue ou CI validada.


## Lote 27 — fingerprint temporal fino com DTW (2026-12-06)

Implementado e integrado:
- LibraryVideo.ArrangementFeatures e MusicFingerprint.ArrangementFeatures persistem a sequência cromática fina de 48 segmentos, mantendo ArrangementHash v2 para compatibilidade.
- Extração continua em streaming e memória constante por duração; cada janela FFT alimenta a assinatura coarse existente e o vetor fino.
- CompareArrangementFeatures aplica DTW com banda limitada e rotação global de pitch class. O score é apenas uma sugestão de semelhança; não é confiança acústica nem prova de identidade.
- AiPreparationCoordinator consulta perfis da mesma composição e mostra candidatos com score >= 0.75, desde que o SHA-256 exato seja diferente. Perfis legados ainda são considerados quando a assinatura antiga coincide exatamente.
- WordCue drafts passam a guardar ArrangementFeatures; snapshots do coordenador copiam a nova propriedade.

Testes Windows no run #1785 (47686193761) e workflow completo passaram: Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads terminaram com success. Os testes incluem transposição global, mudança local de andamento, remoção de uma seção intermediária e rejeição de progressão invertida. O run #1786 também passou Restore, Build e Test cue timeline, incluindo a regressão de cópia de ArrangementFeatures no snapshot do coordenador; empacotamento/instalador ainda estava em execução na última consulta.

Commits principais: e756ec19630501a31754419a76687603334dc28d, 3f4ac4d3478f991375f46082b333c5c741d4ca27, c45f665ced69dde7470f361854eb14fd308ecfa5, f3220fb2a6dc4b42f6f35431027830eff9662643, 3557547700635e6af7d5244406b19be995883446, ae38a0bdbc1babd5f408f32345970ce80ee5af95, 275e9b538c00332c81740df86ddbb80a1ddd1173, 0c1a59618caf5320478067b073526a34e925cc29.

Checklist ponderada atualizada para **88/100**. Os 12 pontos restantes continuam principalmente em forced alignment musical real, identidade segura de gravações YouTube/alternativas, projeção palavra-a-palavra no Holyrics e aceite físico no Windows.



## Lote 28 — protótipo opcional de forced alignment WhisperX (2026-12-06)

Foi criado um backend opcional e isolado para alinhamento forçado em áudio local:
- Cliente C# executa Python como processo filho, usa protocolo JSON v1, timeout configurável, prioridade baixa, limite de threads e encerramento da árvore de processos em cancelamento/timeout.
- Worker Python WhisperX usa CPU e define HF_HUB_OFFLINE/TRANSFORMERS_OFFLINE; não baixa modelo nem acessa rede durante execução.
- Configuração explícita em %APPDATA%/Lyravoxen/whisperx-alignment.json; Python e pesos são instalados separadamente e não entram no instalador base.
- Integração no fluxo de StopAutoRecognition somente quando existe arquivo local e letra de referência; resultados continuam NeedsReview e nunca são aplicados automaticamente.
- WordCue mantém AlignmentScore acústico separado de Confidence/cobertura lexical.
- Parser rejeita protocolo desconhecido, quantidade de palavras fora dos limites, tempos inválidos, sobreposição acima de 80 ms e timeline inválida.
- Guia de configuração criado em docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md.

Falha encontrada: CI #1794–#1800 acusou CS0246 para InvalidDataException por falta de using System.IO no cliente. Correção aplicada no commit 8dd2e0c2f539cffdfae1013edb36ac7eeaf5b409. O run #1809 (47686919441) concluiu com success, incluindo Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads; validou também o cancelamento do worker ao fechar o app ou abandonar a tarefa. O run #1806 passou Build e Test cue timeline, mas o #1809 é a validação completa mais recente desse protótipo.

Após o run #1809 (47686919441) concluir success em Restore, Build, Test cue timeline, ZIP, instalador e uploads, a infraestrutura WhisperX recebeu +2 pontos: 1 para worker/protocolo offline com timeout/cancelamento; 1 para integração no fluxo local, validação fail-closed, score acústico separado e status NeedsReview. A categoria Sung-word alignment passa a 13/19. Ainda não houve execução com modelo instalado e gravação real de canto pt-BR; os 6 pontos restantes dependem de validação acústica/musical real.


## Lote 29 — identidade exata de origem YouTube (2026-12-06)

Foi criado um caminho separado de identidade para perfis de sincronização quando o vídeo YouTube não possui arquivo local:
- SyncProfile grava SourceVideoId e SourceDurationSeconds.
- Aprovação exige o mesmo ID YouTube, duração dentro de 0,5 segundo, composition key exata, lyrics revision exata, confiança lexical média >=90%, cada palavra >=82%, timeline válida e confirmação explícita do operador.
- O caminho YouTube só aceita perfis sem ArrangementFingerprint local; o caminho SHA-256 local continua sendo autoridade para arquivos locais.
- Reutilização automática só ocorre para o mesmo ID, mesma duração e mesma revisão da letra; não usa título, artista, semelhança de arranjo ou outro ID.
- O ID é identificador estável de origem, não hash criptográfico do áudio; alteração do conteúdo sob o mesmo ID e mesma duração não é detectada.

Testes cobrem ID diferente, duração diferente, revisão diferente, lookup exato e bloqueio de aplicação em outro ID. CI #1821 (47687330074) passou Restore, Build e Test cue timeline; ZIP/installer ainda estava em execução na última consulta. Runs #1816 e #1818 também passaram Build/Test para a integração.

O pacote Safe Validated profile application passa a 9/9. Total ponderado: **89/100**, restam **11 pontos**.


## Lote 30 — projeção palavra-a-palavra no Holyrics (2026-12-06)

Implementado:
- HolyricsWordSlideBuilder gera um slide Quick Presentation por palavra, mantendo a frase e destacando a palavra ativa em ciano/negrito com StyledText.
- HolyricsClient envia a sequência de slides e usa ActionGoToIndex para navegar.
- MainWindow atualiza o índice com os timestamps do player YouTube e do áudio local, sem substituir a projeção de frase enquanto a sequência estiver ativa.
- A permissão ActionGoToIndex é opcional; Holyrics API Server Local v2.23+ é necessário para o formato de slides. Ausência de permissão, versão incompatível ou falha de navegação faz fallback para projeção por frase.
- A sequência só é montada a partir de WordCue já Validated; não cria timestamps. Playback end fecha a Quick Presentation; projeção manual pode sobrescrever a sequência.

Testes cobrem slide por palavra, mapeamento de índices, StyledText, escape de texto e rejeição de cues fora de ordem. CI #1846 (47688160561) concluiu completed/success com Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads. CI #1838 e #1835 também concluíram success.

A categoria Playback clock, seek/pause, projection and Holyrics integration passa a 4/4. Total ponderado: **90/100**. Restam 10 pontos: 8 para alinhamento forçado musical com modelo e gravação pt-BR real; 2 para testes físicos no PC/Holyrics/projeção.


## Atualização de ponderação — infraestrutura WhisperX validada por CI

Com o run #1809 completo e verde, a checklist credita 2 pontos de infraestrutura: worker/protocolo local offline com timeout/cancelamento e integração/fallback/validação fail-closed. A categoria Sung-word alignment passa de 11/19 para 13/19. A precisão musical real permanece sem crédito até execução com modelo e gravação de canto pt-BR. Total ponderado: **92/100**; restam **8 pontos** (6 alinhamento musical real + 2 aceite físico).


Comando de retomada pronto para a próxima conversa: arquivo raiz `COMANDO_RETOMADA_LYRAVOXEN_IA.md`. Ele preserva branch, regras, documentos obrigatórios, estado 92/100, CI #1846 e as próximas validações pendentes.


## Lote 31 — protocolo reproduzível para validação musical (2026-12-06)

- Preparado `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md` com protocolo de pelo menos três gravações autorizadas, anotação manual independente, classificação de refrões por ocorrência, camadas de backing vocals, ad-libs, pausas instrumentais, pronúncia e andamento.
- Preparado `tools/whisperx-aligner/evaluate_alignment.py` para comparar referência e resultado por sequência, calcular cobertura, omissões, extras, erro de início/fim/ponto médio, mediana e P95, tolerância descritiva e métricas de recurso informadas pelo operador.
- Preparado `tests/fixtures/whisperx-evaluation/README.md` com esquema de entrada e orientação para não versionar áudio, letra protegida ou dados pessoais.
- Teste local sintético da lógica de pareamento: PASS (2 correspondências, 1 omissão, 0 extras; mediana de erro de ponto médio 70 ms). É teste de cálculo sintético, não validação acústica/musical.
- Observação: o avaliador por LCS sequencial não desambigua ocorrências idênticas de refrão; o protocolo exige section_id/occurrence_id em registro auxiliar e revisão manual. Resultado sem evidência recebe NÃO TESTADO.
- Nenhuma gravação real ou modelo foi executado nesta sessão. Não há CPU/RAM/duração ou erro musical real medidos. A pontuação continua 92/100; os 6 pontos de avaliação musical e 2 pontos de aceite físico permanecem pendentes.


## Lote 32 — endurecimento do avaliador (2026-12-06)

- `evaluate_alignment.py` agora valida itens de palavra como objetos, timestamps numéricos, `resources` como objeto e tolerância finita/não negativa.
- Nenhuma mudança na checklist ponderada; o lote é qualidade da ferramenta e não acrescenta pontos funcionais.
- O smoke test de cálculo permanece sintético. A execução real do script e CI após este commit ainda precisam de confirmação.


## Lote 33 — avaliação executável integrada à suíte de CI (2026-12-06)

- A suíte `Lyravoxen.TimelineTests` copia `tools/whisperx-aligner/evaluate_alignment.py` para sua pasta de saída e executa o CLI com fixture sintética.
- O teste verifica as contagens (2 pareadas, 1 omitida, 0 extras), mediana sintética 70 ms e rejeição das tolerâncias inválidas -1, NaN e Infinity.
- A fixture é artificial; valida o avaliador e sua integração, não qualidade do modelo, não precisão musical.
- Run Windows #1880, Run ID `47689793580`, commit `c94da7310136efde64d1d2127f90d1db2eb2b3b7`: no último acompanhamento estava in_progress, aguardando setup/restore/build/testes/empacotamento. Confirmar resultado terminal antes de declarar CI verde.
- O push documental posterior avançou HEAD para `024a3cf420fe2c6bb11cf5b77a3a0b50f15ba67d`; esse commit não tem run associado no instante do registro. Se #1880 passar, ele valida a árvore de código-testes; docs posteriores não alteram binários.
- Checklist permanece 92/100: 6 pontos dependem de áudio autorizado real, referência independente e medição; 2 pontos dependem do teste físico do usuário.


## Correção CI #1880 e lote 33 — 2026-12-06

- CI #1880 (Run `47689793580`, commit `c94da7310136efde64d1d2127f90d1db2eb2b3b7`) compilou o app Windows com sucesso, mas falhou em `Test cue timeline`: os novos testes CLI usavam `ProcessStartInfo`/ `Process` sem `using System.Diagnostics;`.
- Corrigido o import em `tests/Lyravoxen.TimelineTests/Program.cs`.
- Corrigido `tools/whisperx-aligner/evaluate_alignment.py` para checar tipo de item antes de acessá-lo e exigir raiz JSON objeto; evita AttributeError com fixture malformada.
- Acrescentados casos CI para raiz array, item null e timestamp textual não numérico; devem retornar exit code 2.
- Execução local independente do script Python com fixture sintética e três tolerâncias inválidas + três payloads malformados: PASS. Fixture artificial: 2 pareamentos, 1 omissão, 0 extras, mediana do erro de ponto médio 70 ms, P95 74,5 ms. Esses valores são sintéticos e não medem WhisperX nem canto.
- Aguardar o novo CI para confirmar build/testes Windows. Checklist funcional permanece 92/100; sem áudio autorizado/ref manual, os 6 pontos musicais continuam pendentes; sem máquina/Holyrics físico, 2 pontos finais pendentes.


## CI #1889 — integração do avaliador concluída em teste Windows (2026-12-06)

- Run `47689995404`, commit testado `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`.
- Restore, Build do aplicativo, Test cue timeline (inclui CLI de avaliação com fixture sintética e rejeição de payloads/tolerâncias inválidos), ZIP portátil, upload do build e ZIP, Inno Setup, Build Windows installer e upload do instalador foram observados concluídos com success.
- Corrigida a falha do run #1880: import `System.Diagnostics` ausente nos testes. O avaliador também rejeita JSON malformado antes de acessar campos.
- Este CI valida compilação/testes/empacotamento e a ferramenta de análise com entradas sintéticas. Não executa WhisperX nem mede áudio cantado.
- A checklist permanece em **92/100**; os 6 pontos musicais dependem de gravações autorizadas e referência independente; os 2 pontos finais dependem de aceite físico Windows/Holyrics/projeção.


## Correção CI #1891 e verificação pendente #1905 (2026-12-06)

- CI #1891 / Run `47690075697` falhou em `Test cue timeline` porque o bloco para JSON malformado referenciava variável fora de escopo `evaluatorScript` em vez de `pythonScript`.
- Corrigido em `90a927826a9df790265a814a376bd3c95395657b`. Casos continuam verificando item nulo, raiz array e tempo textual não numérico com exit code 2.
- CI #1905 / Run `47690228901` foi iniciado para o commit corrigido; no momento do registro estava em checkout. Não afirmar sucesso até terminar Restore, Build, Test cue timeline, ZIP e instalador.
- CI #1889 / Run `47689995404` é evidência verde completa para o commit anterior `a89fbc9...`, com todos os passos inclusive installer upload e três artifacts disponíveis.
- Peso permanece 92/100. Não houve áudio real de canto pt-BR nem aceite físico nesta sessão.

## Verificação local do avaliador e preparação de modelo pt (2026-12-06)

- `tools/whisperx-aligner/evaluate_alignment.py` foi executado localmente com fixture sintética: PASS; 2 pareadas, 1 omitida, 0 extras, mediana 70 ms e P95 74,5 ms. Esses valores são artificiais e não medem música nem WhisperX.
- Foram rejeitadas seis entradas inválidas com exit code 2: tolerâncias -1/NaN/Infinity, raiz JSON array, elemento null e timestamp não numérico.
- O guia `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` detalha Python 3.11, PyTorch CPU, WhisperX, FFmpeg, cache explícito do modelo `pt` e execução offline. O hook WhisperX é para áudio local; streams YouTube sem arquivo local continuam no caminho ASR/marcação.
- CI #1905 / Run `47690228901` passou Build e estava em Test cue timeline na última consulta; confirmar resultado terminal.
- A checklist continua em 92/100: 6 pontos musicais dependem de gravações autorizadas e referência manual independente; 2 pontos dependem de aceite físico.

## HEAD corrigido e CI #1919 (2026-12-06)

- O log #1905 referia-se a commit `90a9278...` anterior ao import de Diagnostics; foi verificado que a árvore posterior continha código com ordem de commits incorreta.
- Corrigido diretamente no HEAD atual `5385db378c033bd4ca79472ead1b321d9576ed20`: `using System.Diagnostics;` no topo e uso de `pythonScript` em todos os casos malformados.
- CI #1919 / Run `47690435999` foi iniciado especificamente no SHA `5385db3...`; confirmar estado final e logs dessa execução.
- CI #1889 / Run `47689995404` permanece concluído com sucesso e artefatos; valida o código/teste anterior à extensão dos casos malformados.
- Percentual ponderado permanece 92/100. Testes sintéticos não contam como validação musical e não concedem pontos.


## Run Windows #1919 — validação do HEAD de código corrigido (2026-12-06)

- Run ID: `47690435999`
- SHA de código testado: `5385db378c033bd4ca79472ead1b321d9576ed20`
- Build Windows: success.
- Test cue timeline: success, incluindo execução do avaliador Python com fixture sintética e validação de tolerâncias inválidas e estruturas JSON malformadas.
- ZIP portátil: success.
- Upload Windows x64: success; artifact ID `16005410631`.
- Upload ZIP portátil: success; artifact ID `16004816769`.
- Inno Setup: success; build do instalador estava em execução na última consulta. Confirmar upload/resultado final para declarar o workflow inteiro success.
- O CI #1919 valida a árvore de código-testes, não executa WhisperX nem avalia canto. Checklist permanece 92/100.

## CI #1919 — concluído com sucesso e artefatos completos (2026-12-06)

- Run ID `47690435999`, run #1919, SHA de código `5385db378c033bd4ca79472ead1b321d9576ed20`.
- Todas as etapas concluídas com success: Restore, Build, Test cue timeline, ZIP portátil, upload Windows x64, upload ZIP, instalação Inno Setup, Build Windows installer e upload do instalador.
- Artefato app x64: ID `16005410631`, 75,76 MB, SHA256 `5c37fb9e2e7b07f3adfdeb73a3e6e969b7b6274412d761d818c9eb6d0989b174`.
- Artefato ZIP portátil: ID `16004816769`, 75,80 MB, SHA256 `75b7f6ca7e70cfb739b75ae16c369ca5af351805f8b3bdcf59710d3671c8b9f5`.
- Artefato instalador: ID `16004882335`, 53,28 MB, SHA256 `30f0d82de48987e7164547a41428797a5e6287d9e3e7f13fb62a94e17d0cc5b5`.
- Esse CI valida a árvore de código/testes e pacote Windows. O teste do avaliador usa dados sintéticos e não executa WhisperX nem mede alinhamento acústico real.
- Checklist ponderada permanece 92/100. Próximos 6 pontos precisam de pelo menos três gravações autorizadas pt-BR com anotação independente; 2 pontos finais dependem de teste físico Windows/Holyrics/projeção.


## Lote 35 — correção do registro CI #1919 (2026-12-06)

Confirmação terminal do Run #1919 / `47690435999`, SHA testado `5385db378c033bd4ca79472ead1b321d9576ed20`: `completed / success`. Todas as etapas passaram, inclusive installer build/upload. IDs: app x64 `16005410631`; ZIP portátil `16004816769`; instalador `16004882335`. Corrige a nota intermediária que dizia para ainda confirmar o installer. O CI testa build e fixtures sintéticas, não execução WhisperX real nem áudio cantado.

## Lotes 36–40 — expansão da validação e preparação WhisperX (2026-12-06)

- Avaliador `tools/whisperx-aligner/evaluate_alignment.py` ampliado para parear por `section_id + occurrence_id + layer`, isolando refrões repetidos e camadas vocais; grupos que só aparecem na previsão também são reportados como extras.
- Métricas separadas para erro absoluto de início, fim e ponto médio, com mediana e P95; validação de recursos CPU/RAM/duração e identidades.
- Adicionado `tools/whisperx-aligner/verify_model.py` para preparar/carregar alinhador `pt` em CPU e verificar modo offline.
- Adicionado `tools/whisperx-aligner/prepare_whisperx_pt.ps1` com instalação opt-in de venv, PyTorch CPU e WhisperX, preparação explícita do modelo e verificação offline. O script não habilita o backend do app.
- README de fixtures e protocolo atualizados com IDs de seção/ocorrência/camada.
- Testes C# adicionados para refrão repetido e separação lead/backing, além de verificar cópia/CLI do helper de modelo.
- CI #1950–#1957 falharam em commits intermediários por assertion antiga que esperava o campo `median_absolute_midpoint_error_ms`; schema novo usa `metrics.midpoint.median_absolute_error_ms`. Corrigido no commit `c775c675306ec2b6608397dc27c2e7b5a62f7ccc`.
- CI #1961 / Run `47691882283` está validando o commit com assertion atualizada. Consultar resultado terminal antes de declarar camada verde.
- Nenhum áudio real foi processado; não houve mudança de pontuação ponderada. Checklist permanece 92/100 até evidência com três gravações autorizadas e aceite físico.


## Lotes 41–43 — telemetria de execução e contrato C# (2026-12-06)

- Worker WhisperX agora mede duração de parede e calcula CPU média do processo e RSS RAM após alinhamento via `psutil`; se indisponível, CPU/RAM ficam null. RAM não é pico.
- Script de setup instala `psutil` junto com WhisperX.
- Contrato C# adiciona `WhisperXAlignmentResources` e preserva CPU/RAM/elapsed em `WhisperXAlignmentResult.Resources`; parser rejeita estrutura errada, números negativos ou não finitos.
- Testes C# cobrem valores de telemetria e rejeição de CPU negativa.
- O CI ainda está executando as revisões mais recentes; acompanhar run #1973 / `47692071078` e #1969 / `47691986429` (o segundo cobre o avaliador occurrence-aware, sem telemetria).
- Não foram processadas gravações reais; 92/100 permanece inalterado.

## Lotes 44–45 — telemetria ligada ao perfil persistente (2026-12-06)

- Confirmada a chamada real do WhisperX em `MainWindow.xaml.cs`; o resultado estava sendo usado para palavras, mas os recursos retornados não eram persistidos.
- Adicionados campos opcionais `AlignmentCpuPercent`, `AlignmentRamMb`, `AlignmentElapsedSeconds` ao `SyncProfile`, sem invalidar perfis antigos (campos opcionais/aditivos).
- MainWindow transfere os recursos do resultado WhisperX para o perfil `NeedsReview` e escreve resumo no log local.
- Teste de persistência salva e recarrega perfil com CPU/RSS/duração e compara valores.
- CI #1988 / Run `47692337700` valida esse teste; aguardar conclusão. Outros runs anteriores validaram camadas parciais: #1969 passou avaliador occurrence-aware; #1973/#1974 passaram Build/Test com telemetria C# antes do teste final de persistência.
- Sem gravações reais, a checklist permanece 92/100.

## CI #1988 — validação completa da telemetria persistente (2026-12-06)

- Run `47692337700`, SHA testado `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP e installer upload.
- Testes passaram para parser de recursos, persistência round-trip de CPU/RSS/duração em SyncProfile, e toda a suíte de regressão.
- Artefatos: app x64 ID `16004858215` (75.761.780 bytes, SHA256 `5c44b0eba3fa54d620674e186fa24db7bdbc7b6b816c6460b79a6e898d13333e`); ZIP ID `16004703680` (75.796.841 bytes, SHA256 `bb4f36ce9a1cfa4b0d6e9cb68f85056ea9e64ff730f0a66c8b1d47c3958792e5`); instalador ID `16005222717` (53.287.705 bytes, SHA256 `609ae72b2999d427e2ff409f709a95f8bd143abe232171a399c101b9b9ea8402`).
- O run #1988 valida o commit de telemetria persistente; alterações subsequentes de docs e conversor CSV continuam a exigir CI próprio.
- Sem gravações musicais reais; checklist permanece 92/100.

## CI #2000 — regressão de recursos e build Windows completo

- Run `47692490019`, SHA `b5f7ddf9dfabc07473658b50370b2707057718e4`: completed/success, incluindo build, Test cue timeline, ZIP e instalador.
- Testes incluem rejeição de métricas de recursos inválidas no avaliador (RAM negativa), além de persistência de recursos no perfil.
- Artefatos: app x64 ID `16005364522`, ZIP ID `16005617799`, installer ID `16005961159`. Hashes SHA256: app `94d86e1f6ce1c7c52293809d720345ad2ed834ea4dc1286f1c69178b656a75e7`; ZIP `79296e8886b30c593d38028e9a8ee621d0ab26bbc1d8f679654ae36b178b0672`; installer `f0fc2fb7b7daca56e9542ac7826c6cfcb29887b9b7bdb54bdf645ef65293e60d`.
- CI #2004 / Run `47692604985`, SHA `1a1d6cfd66d1090a27eef53f493ce8caecc1a415`: Build e Test cue timeline passaram, incluindo conversão CSV -> JSON -> avaliador com refrão repetido e camada backing. ZIP e uploads passaram; Inno Setup estava em execução na última leitura.
- CI #2012 / Run `47692711113` valida ajuste do script PowerShell que limpa flags offline herdadas somente durante preparação explícita do modelo pt; aguardar resultado.
- Nenhum áudio real processado. Checklist permanece 92/100.

## Lotes 46–50 — preparação reproduzível e execução em lote (2026-12-06)

- Modelo de alinhamento pt fixado explicitamente em worker e verificador: `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; não depende mais apenas do mapeamento padrão do WhisperX.
- `verify_model.py` agora grava manifesto de ambiente com data UTC, Python, PyTorch, WhisperX, modelo, caminho e idioma; opção `--hash-model-files` calcula SHA-256 consolidado da pasta, quantidade de arquivos e bytes.
- PowerShell `prepare_whisperx_pt.ps1` grava o manifesto durante `-OfflineVerify` e aceita `-HashModelFiles`; `-PreparePortugueseModel` remove temporariamente flags offline herdadas para permitir o download explícito e restaura as flags ao terminar.
- Novo `run_validation_batch.py`: exige pelo menos três gravações autorizadas, roda cada faixa de 1 a 5 vezes, usa worker offline, salva resposta bruta/CSV e summary; registra SHA-256 de áudio e letra, duração, recursos e detecta alteração de arquivos entre repetições.
- CSV de previsão fica com layer=lead inicial; anotador humano deve preencher section_id/occurrence_id e separar backing/ad-libs. Nenhuma classificação automática é inferida.
- Testes C# usam worker Python simulado para executar o batch runner com três casos e duas repetições, sem alegar validação acústica.
- CI #2030 / Run `47693066041` completed/success: build, Test cue timeline (inclui batch runner com worker fake), ZIP e installer upload.
- CI #2037 / Run `47693291416`: Build/Test cue timeline passaram com regra de três gravações; instalador/upload estava em andamento na última consulta.
- CI #2038 / `47693326691`, #2039 / `47693331343` e #2041 / `47693349412`: Build/Test cue timeline passaram com modelo pt fixado; empacotamento/installer em andamento.
- CI #2050 / `47693476928` valida a última atualização de CLI do manifesto do modelo; confirmar conclusão.
- O avaliador sintético, o worker fake e o CI não substituem gravações autorizadas. Pontuação ponderada permanece 92/100.

## Lote 51 — identidade do modelo preservada por perfil (2026-12-06)

- Worker inclui `alignment_model` no protocolo com o ID exato `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Cliente C# lê o ID e rejeita um modelo não aprovado; respostas antigas sem o campo continuam compatíveis com string vazia, mas não são consideradas evidência de modelo fixado.
- `SyncProfile.AlignmentModel` persiste o identificador exato junto de CPU/RSS/duração e palavras; MainWindow preenche ao salvar NeedsReview e registra no log.
- Testes verificam parse do ID, rejeição de modelo inesperado e persistência round-trip no perfil.
- CI #2069 / Run `47693779897` foi iniciado para o commit de validação do modelo; aguardar Build/Test cue timeline e installer.
- Sem execução de áudio cantado real; checklist continua 92/100.

## Lote 52 — vínculo entre batch e manifesto offline (2026-12-06)

- `run_validation_batch.py` agora exige manifesto de ambiente gerado por `verify_model.py -offline`; valida `status=verified_offline`, `offline=true`, idioma pt, CPU, ID exato do modelo e correspondência do caminho do modelo com o diretório efetivamente usado.
- Summary inclui o manifesto do ambiente; lote não inicia se o cache usado não for o mesmo cache que foi verificado offline.
- O teste com worker simulado foi atualizado para criar manifesto e diretório de modelo de fixture. CI #2080 / Run `47693946232` passou Build e Test cue timeline; #2083 / `47694000932` está validando a versão com vínculo de diretório e ainda está em Build.
- O perfil NeedsReview agora também persiste `AlignmentModel`; o cliente rejeita IDs não aprovados e o teste cobre parse/persistência e rejeição.
- Sem áudio real; pontuação continua 92/100.

## Correção de fixtures do gate de manifesto — CI #2080–#2084

- #2080 / `47693946232` falhou porque o fake runner não passava `--environment-manifest`, que passou a ser obrigatório.
- #2083 / `47694000932` falhou porque o manifesto sintético não incluía `device=cpu` nem `model_directory`, campos agora exigidos para garantir que o diretório realmente usado seja o mesmo verificado offline.
- Atualizados o fixture C# e o manifesto sintético com o caminho real do diretório temporário e CPU. Não foi falha do worker nem do motor; foram testes de contrato que revelaram fixtures desatualizadas.
- #2084 / `47694024147`: Build e Test cue timeline passaram; ZIP e uploads app/ZIP concluídos; instalador estava em compilação na última consulta.
- O runner agora valida status verified_offline, offline=true, idioma pt, device cpu, ID do modelo e caminho exato do cache.
- Sem áudio cantado real; 92/100 permanece.

## CI #2084 — SUCCESS completo com gate de manifesto offline

- Run `47694024147`, SHA testado `864de56c3bb6ac0035b800aa163a7f93612d3cdc`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP, app upload, Inno Setup, installer build e installer upload.
- A suíte passou com manifesto fake contendo `verified_offline`, `offline=true`, idioma pt, device cpu, modelo fixado e caminho do model directory correspondente.
- Artefatos: app x64 ID `16005853467` (75.762.200 bytes, SHA256 `40f0f4e95a8ab7d964a0fe5997f69808776ffdb488490926deaa5293f98473ee`); ZIP portátil ID `16005874832` (75.797.372 bytes, SHA256 `d3b5257f14402a0dbd458e1319fa25a831910373460acd571e9720fb276da051`); instalador ID `16006615593` (53.286.682 bytes, SHA256 `53a019d146eb96688714e913799b78bd1a3e7346f38dad436de1f7d6cc117608`).
- Este CI valida software, runner e fixtures. Não baixa modelo real nem executa canto pt-BR. Checklist permanece 92/100.

## Lotes 53–54 — repetibilidade e tendência de drift

- `run_validation_batch.py` compara cada repetição com a primeira: estabilidade da sequência, omissões/extras e jitter absoluto de início/fim/ponto médio (mediana, P95 e máximo).
- `evaluate_alignment.py` calcula drift linear assinado do erro de ponto médio em ms/min, global e por seção/ocorrência/camada; null quando não há duas palavras pareadas.
- Teste com worker fake executa três casos e duas repetições idênticas, verifica sequência estável e jitter 0.
- CI #2107 / Run `47694372578`: Build e Test cue timeline passaram; ZIP estava sendo gerado na última leitura.
- A métrica de drift foi adicionada depois do run #2107 e aguarda a execução CI subsequente; consultar a lista atual de Actions para o ID e resultado exatos.
- Repetibilidade não é precisão. Sem gravações autorizadas/referência independente, os 6 pontos musicais continuam pendentes; total 92/100.

## Correção de grupos sem pareamentos no drift — CI #2110–#2128

- CI #2110–#2115 falharam após adicionar drift por grupo: um grupo presente somente na previsão (backing vocal extra) não tinha as chaves `reference_midpoints` e `signed_midpoint` no dicionário padrão, gerando KeyError.
- Corrigido em `801853ab059d848566e6ed19fc91817964143f27`: grupos sem palavras pareadas agora recebem arrays vazios e métricas null, mantendo extras visíveis sem interromper o relatório.
- O cenário de regressão é o teste do refrão repetido com backing-only group; CI #2128 / Run `47694615848` valida a correção, ainda em preparação/checkout na última leitura.
- Nenhuma gravação real processada; 92/100.

## CI #2128 — drift por grupo corrigido e validado

- Run `47694615848`, SHA `801853ab059d848566e6ed19fc91817964143f27`: Build e Test cue timeline passaram, incluindo grupo backing-only sem correspondência e cálculo de drift null para grupos vazios.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup estava sendo instalado na última consulta.
- Artefatos parciais: app x64 ID `16006233132`, ZIP portátil ID `16006447318`; installer ainda não havia sido gerado nessa leitura.
- CI #2135 / Run `47694689019` está validando a atualização de fingerprint exato dos bytes da letra e alterações documentais subsequentes.
- Nenhuma gravação real foi processada; checklist permanece 92/100.

## CI #2135 — batch runner com fingerprint exato e repetibilidade

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: Build e Test cue timeline passaram, incluindo runner em lote com três casos, duas execuções, manifesto offline, worker fake, SHA-256 do áudio e dos bytes exatos da letra, e comparação de sequência/jitter.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup passou; instalador estava em compilação na última consulta.
- Artefatos parciais: app ID `16006786222`, ZIP ID `16007190349`.
- O run também inclui correção do avaliador para drift por grupo vazio.
- Sem áudio WhisperX real; 92/100.

## CI #2135 — SUCCESS completo e artefatos finais

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP, app, Inno Setup, instalador e uploads.
- App x64: ID `16006786222`, 75.762.176 bytes, SHA256 `2c2ef7f3f541d13a336f58d12491b3052ada008e09540d8ca7b9a1c278dfc4ef`.
- ZIP portátil: ID `16007190349`, 75.797.385 bytes, SHA256 `412c8efa8498fd330e8f15888f399706ba8e6b4ac476a1e03018ca1d40b706f3`.
- Instalador: ID `16007245199`, 53.280.258 bytes, SHA256 `8fba6dd522c24bc0554c97ceb0042998b805ff3faf258993b83915971bbc0e47`.
- O CI valida repetibilidade com worker fake, hashes de entrada e métricas de drift com fixtures; não executa o modelo WhisperX real nem gravações cantadas. Checklist permanece 92/100.

## Bloqueio externo para os 6 pontos musicais — confirmado

A busca da Library e dos anexos desta conversa não encontrou gravações de áudio pt-BR disponíveis. O código, avaliador, conversor CSV, batch runner, modelo fixado, manifesto offline e testes sintéticos estão preparados, mas não se pode executar/validar alinhamento musical real sem pelo menos três gravações autorizadas e respectivas letras/referências. Não gerar áudio sintético para substituir canto real. O usuário deverá executar o batch runner no Windows com os arquivos locais e compartilhar os relatórios/CSVs para análise. Os 2 pontos físicos finais exigem teste no PC/Holyrics/projeção reais.
## 2026-12-06 — Windows package setup automation (Batch 44)

- Added in-app WhisperX setup service and UI action. The operator no longer needs to open PowerShell or paste commands.
- The setup script now attempts user-scoped Python 3.11 and FFmpeg installation through WinGet, then installs the CPU Python environment, WhisperX and psutil, prepares the Portuguese alignment model, and verifies offline loading.
- App output now bundles the worker, setup script and model verifier. Installer inherits these files through its existing output wildcard.
- Portable ZIP receives a marker to isolate runtime/config under data/ai-runtime; normal installer uses per-user application data.
- CI includes PowerShell parser validation and packaged asset checks.
- First-time setup remains opt-in and requires network, several GB free, and a functioning WinGet/App Installer for missing prerequisites. No model weights are redistributed in the packages.
- This is setup UX/packaging work only. It does not validate singing accuracy or physical Holyrics projection; weighted completion remains 92/100 pending external evidence.
## CI status — Batch 44 correction

Windows CI #2180 / Run 47695991895: PowerShell syntax validation and NuGet Restore passed; Build failed due to WPF/WinForms ambiguous MessageBox and ProgressBar references in the new setup UI. Fixed in commit 35bcd4ee391c13d6d217a6b673e673911b26459e. Later FFmpeg path persistence changes are newer than the failed run. No successful build/test/package run for current HEAD is verified yet; do not mark packaging complete.


## Retomada acelerada — CI #2208/#2209 e estado do setup (2026-12-06)

- HEAD verificado da branch `feature/ai-lyrics-sync-engine`: `0d0b04c119f55c832ae2154c26d384d086a433e0`; branch está em 0 commits à frente do SHA de entrada anterior, mas é HEAD real, `main` não foi alterada nesta operação.
- CI #2208 / Run `47696351411` / SHA `7936c4cb316cf2d56ef811f74be810766d0b81a4`: completed/success. Job `build` e suas 15 etapas passaram: parser do setup, Restore, Build, verificação dos três assets WhisperX, Test cue timeline, portable ZIP, app upload, portable upload, Inno Setup, installer build e upload. Artefatos: app `16006854592`, ZIP `16007551270`, instalador `16006752917`.
- CI #2209 / Run `47696371174` / SHA `0d0b04c119f55c832ae2154c26d384d086a433e0`: completed/success. Job `build` e as mesmas 15 etapas passaram. Artefatos: app `16007506487`, ZIP `16007073814`, instalador `16006599630`.
- #2208 registrou WinGet `Gyan.FFmpeg` sem `--scope` explícito, e #2209 esclareceu na UI a distinção entre Whisper de transcrição e WhisperX de alinhamento musical. A comparação entre os commits mostra que #2209 alterou somente `src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs` (2 adições/2 remoções); #2208 foi uma alteração documental em `COMANDO_RETOMADA_LYRAVOXEN_IA.md`.
- A build confirma compilação/testes automatizados/empacotamento dos artefatos, não execução real de instalação WinGet, preparação de modelo em hardware do usuário, precisão de canto pt-BR nem aceite físico.
- Checklist oficial continua 92/100: 6 pontos dependem de três gravações pt-BR autorizadas com anotações independentes; 2 pontos dependem do teste real em PC Windows/Holyrics/projeção. Não alterar esses pontos por CI sintético.
- Implementação de bootstrap foi inspecionada: `WhisperXSetupService.cs` inicia o PowerShell, encaminha logs, permite cancelamento com kill da árvore de processos, valida Python/modelo/manifesto/FFmpeg e grava configurações via arquivo temporário/rename. `prepare_whisperx_pt.ps1` provisiona Python 3.11/FFmpeg pelo WinGet, instala PyTorch CPU/WhisperX/psutil sem pins de versão, prepara modelo pt e verifica offline. O CI valida sintaxe PowerShell e presença dos três assets, mas não executa bootstrap em Windows limpo.
- Observação de robustez para próximo lote: o script atualmente usa ambiente virtual persistente e instala dependências sem lock/pins; uma falha pode deixar o venv parcialmente atualizado. Avaliar reexecução/idempotência/recuperação, registro de versões e propagação de progresso. Não quebrar compatibilidade com o contrato de manifesto exigido por `run_validation_batch.py`.
- Próxima execução: adicionar testes automatizados do bootstrap com mocks/fixtures, testar reexecução e falhas de dependência/modelo, verificar SettingsPath/portable fallback, revisar preservação de variáveis de ambiente nulas e evitar declarar Setup Ready somente por existência dos arquivos: validar JSON do manifesto, ID do modelo, offline=true, language=pt, device=cpu, model_directory correspondente e existência/execução de ffmpeg.exe.
- Estado de bloqueio: nenhum áudio cantado foi fornecido nesta conversa; sem dados reais não medir nem conceder os 6 pontos acústicos. Os 2 pontos físicos permanecem dependentes do PC real do usuário.


## Continuidade acelerada — lote 56/57 (2026-12-06)

- Branch: `feature/ai-lyrics-sync-engine`; manter `main` somente leitura. Escopo Windows Desktop; não misturar Android.
- CI do lote 55: Windows build #2216, run `47698518892`, commit `d7df949d269a13ec6cdb4550b05e139adc3870a7`, completed/success. Todas as etapas passaram: validação PowerShell, Restore, Build, assets, Test cue timeline, portable ZIP, installer e uploads.
- Lote 56: extraída a validação do manifesto para `WhisperXSetupService.IsValidOfflineManifest`, agora testável isoladamente. `IsPrepared` usa essa validação e falha fechado para JSON ausente/malformado, status incorreto, offline=false, idioma/device/modelo diferentes ou diretório de cache divergente.
- Lote 56: `PrepareAsync` revalida `IsPrepared` antes de escrever `enabled=true`, evitando ativar backend por mero exit code zero/arquivos presentes.
- Lote 56: adicionada matriz automatizada para manifesto válido e inválidos (offline false, idioma errado, device errado, modelo errado, diretório diferente, JSON malformado e arquivo ausente).
- Lote 57: `prepare_whisperx_pt.ps1` agora executa `pip check` e smoke import de torch/whisperx/psutil, exigindo PyTorch CPU (`torch.version.cuda is None`) antes de continuar para preparar/verificar o modelo. O script mantém reexecução de pip como recuperação de venv parcial.
- Lote 57: teste de contrato confirma que o bootstrap contém `pip check`, import smoke e validação de PyTorch CPU.
- Commits recentes: `9846c19c793c839602e1dac4a9399ab4043d771c` (gate activation), `77a6a7662e5c74df63c77087e91fa09d85dc1cc3` (manifest validator), `ebaf7a79e01a89c947d289af708a5e15d41cfa08` (matrix tests), `14b863a5798e5108befee519f9b7377b41cafdcc` (bootstrap smoke), `7d5c470238a5dd6a8910302b80bd4048fc0be097` (bootstrap test). Confirmar HEAD e CI mais recente antes de novas alterações.
- Nota histórica substituída: CI #2222 `47699284267` no SHA `7d5c470...` concluiu completed/success integral, inclusive instalador e upload.
- Percentual ponderado oficial continua 92/100. Não atribuir pontos por testes sintéticos de contrato. Restam 6 pontos de alinhamento musical que exigem ao menos três gravações pt-BR autorizadas e referências manuais independentes; 2 pontos exigem teste real em PC Windows com áudio/projeção/Holyrics.
- Bloqueio para 100% de aceitação: nesta sessão não há gravações cantadas reais nem acesso ao PC/Holyrics do usuário. CI verde não mede precisão acústica nem substitui teste físico.
- Próxima ação: consultar run #2220 e o run associado ao último SHA; corrigir qualquer falha; depois preparar uma execução guiada local de avaliação com 3 arquivos autorizados do usuário, usando `run_validation_batch.py`, `annotations_to_json.py` e `evaluate_alignment.py`. Após isso realizar smoke test real no PC/projeção.


## Atualização de evidências — lote 56/57 e CI #2222 (2026-12-06)

- Run #2216 `47698518892`, SHA `d7df949d269a13ec6cdb4550b05e139adc3870a7`: completed/success integral. Validou lote 55.
- Lotes seguintes: `WhisperXSetupService.IsValidOfflineManifest` tornou-se função isolada e testável; a matriz testa manifesto correto e seis classes de falha. `PrepareAsync` só grava `enabled=true` após `IsPrepared` validar manifesto offline/modelo/cache/FFmpeg.
- O setup PowerShell agora verifica `pip check` e faz smoke import de `torch`, `whisperx` e `psutil`, exigindo `torch.version.cuda is None` antes de prosseguir.
- O CI #2222 `47699284267`, SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`, concluiu completed/success integral: Restore, Build, assets, Test cue timeline, portable, app, Inno Setup, instalador e uploads.
- Artefatos #2222: app `16009075064`; portable `16007913787`; instalador `16008712324`.
- Criado `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, roteiro operacional para 3 gravações pt-BR autorizadas, repetição duas vezes, anotação independente por seção/ocorrência/camada, avaliação mediana/P95/drift e aceite físico Windows/Holyrics. Roteiro não é evidência de execução.
- Atualizado `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` para deixar o fluxo integrado no app como procedimento recomendado; os comandos manuais históricos ficam apenas como referência.
- Progresso ponderado oficial permanece 92/100. Nenhum ponto novo atribuído: 6 dependem de gravações reais pt-BR com referência independente; 2 dependem de PC físico/projeção/Holyrics. Não confundir CI/fixtures com precisão acústica.
- HEAD após commits documentais/runbook deve ser consultado antes de prosseguir; `main` permanece intocada.


## CI #2222 — conclusão integral (2026-12-06)

- Run `47699284267`, SHA testado `7d5c470238a5dd6a8910302b80bd4048fc0be097`, branch `feature/ai-lyrics-sync-engine`: completed/success.
- Passaram: PowerShell parser, Restore, Windows Build, verificação dos assets, Test cue timeline (incluindo a matriz de manifesto e smoke-check do setup), portable ZIP, upload do app, upload do portable, Inno Setup, geração e upload do instalador.
- Artefatos: Windows x64 `16009075064` (75,772,104 bytes); portable ZIP `16007913787` (75,806,707 bytes); instalador `16008712324` (53,298,777 bytes).
- Run #2216 `47698518892` também permanece completed/success, validando o primeiro lote de readiness fail-closed.
- CI #2222 não executou o modelo WhisperX real com canto pt-BR; os testes de áudio usam fixtures/worker fake para validar protocolo, fluxo e métricas determinísticas. Não equivale a precisão acústica.
- Checklist ponderado permanece 92/100. Não aumentar a pontuação por estabilidade de build ou testes sintéticos. Restam os 6 pontos de validação com 3 gravações reais e referência independente, e 2 pontos de aceite físico no PC/Holyrics/projeção.
- Próxima ação para fechar os 8 pontos: usuário executar o roteiro `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md` com três gravações autorizadas e fornecer relatórios anonimizados; depois realizar teste físico no PC/projeção. Se algum critério falhar, corrigir motor e repetir lote antes de aprovar.


## Verificação final de continuidade — HEAD documental (2026-12-06)

- HEAD da branch `feature/ai-lyrics-sync-engine`: `78fe21bd6a272dd868509ee4306500176c0e4057`.
- HEAD de `main` observado: `af1707305fc6851628fcf070f5a19b26b2471134`; não foi alterado por esta sessão.
- CI #2222 `47699284267` completed/success no SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`; app, portable e instalador publicados.
- Checklist ponderado permanece 92/100. A conclusão dos 8 pontos exige evidência externa: 3 gravações reais autorizadas com referência independente (6 pontos) e teste físico Windows/Holyrics/projeção (2 pontos). Não há como substituir essas evidências por commits, testes fake ou CI.
- Roteiro: `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`.


## Lote 58 — identidade obrigatória no aceite final (2026-12-06)

- Reauditoria do avaliador encontrou que section_id, occurrence_id e layer eram aceitos como opcionais por compatibilidade histórica.
- Isso permitia executar avaliação final sem separar explicitamente refrões repetidos e camadas vocais.
- Adicionado modo fail-closed --require-identities: exige os três campos em toda palavra da referência e da previsão e rejeita previsão vazia.
- Teste Windows integrado: pipeline CSV→JSON→avaliador usa modo estrito; fixture incompleta precisa terminar com exit code 2.
- Runbook e protocolo atualizados para exigir o modo estrito na aceitação musical.
- Não altera pesos nem percentual: permanece 92/100. É hardening do aceite, não evidência de precisão acústica.
- Próxima ação: validar o commit no Windows CI; depois executar as três gravações autorizadas e o aceite físico.


## Estado de execução do lote 58 — correção e CI (2026-12-06)

- Primeiro CI do lote 58: Windows build #2250, run 47699987263, falhou em Test cue timeline por erro de sintaxe Python no novo modo --require-identities (f-string incompleta). Build do aplicativo havia passado; empacotamento foi pulado após falha nos testes.
- Correção aplicada em evaluate_alignment.py no commit ffb9a034ddb640c38d9f3e543e482a8962048f32; a mensagem de erro agora é montada por concatenação segura.
- Teste integrado ajustado no commit c5e12be21c51ac87e1851312fa6f70506b159f73 para confirmar exit code 2, saída padrão vazia e diagnóstico occurrence_id na saída de erro.
- CI #2258 / run 47700130813 valida o commit da correção; CI #2259 / run 47700139313 valida a correção mais o teste final. Ambos estavam in_progress na última consulta; não declarar o lote verde até resultado terminal.
- HEAD de código conhecido: c5e12be21c51ac87e1851312fa6f70506b159f73. HEAD documental anterior ao registro desta atualização: cbc54994e7922ab97825265787a1bbe88d2285a9.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.
- Progresso ponderado permanece 92/100. O hardening não atribui pontos de precisão musical nem aceite físico.


## Fechamento do lote 58 — CI #2259 aprovado (2026-12-06)

- Correção do avaliador e teste final integrados no commit de código c5e12be21c51ac87e1851312fa6f70506b159f73.
- CI Windows #2259, run 47700139313: completed/success. Passaram PowerShell setup validation, Restore, Build, verificação de assets WhisperX, Test cue timeline, portable ZIP, upload Windows x64, upload portable, Inno Setup, geração e upload do instalador.
- Artefatos #2259: Windows x64 16008399864 (75,772,104 bytes; SHA-256 46a63c7dfdba217a1eee4955d47b6c412eb7bf3a441d4145fcfac7aeb9fdd44d); portable ZIP 16008523189 (75,806,641 bytes; SHA-256 f80ff0b604f15c2577b7bc75d1e4997138f5a0da1722b047b210a0296000d89d); instalador 16009275522 (53,293,101 bytes; SHA-256 d5fffc401c051d445fd281b086de3b8846fc533dd0c2c677097b2cc1bdceb5e4).
- CI #2258, run 47700130813, também completed/success no commit de correção ffb9a034ddb640c38d9f3e543e482a8962048f32.
- CI #2250, run 47699987263, permanece registrado como falha inicial corrigida: erro de sintaxe Python no primeiro rascunho do modo estrito. Não contar como CI aprovado.
- O teste final verifica caminho CSV→JSON→avaliador com --require-identities e rejeita identidade incompleta (exit code 2, stdout vazio e diagnóstico em stderr).
- Progresso ponderado oficial permanece 92/100. Não atribuir pontos adicionais por hardening/CI: faltam 6 pontos de avaliação acústica em três gravações cantadas pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção.
- Artefatos não executam o modelo WhisperX em gravações reais; a suíte usa fixtures/worker fake. A validação acústica e o aceite físico continuam NÃO TESTADOS.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.


## Lote 59 — hardening do runner de validação (2026-12-06)

- run_validation_batch.py agora rejeita caminhos absolutos e path traversal para áudio/letra, incluindo symlinks que escapem da pasta do manifesto.
- Exige três gravações com SHA-256 distintos; não permite cumprir o mínimo de três casos com cópias byte a byte da mesma gravação.
- Valida contrato do worker: JSON object, protocolo v1, engine whisperx, language pt, modelo português fixado, duração positiva/finita, pelo menos duas palavras, tempos finitos/positivos/ordenados/dentro da duração, score opcional em [0,1] e métricas CPU/RAM/elapsed finitas e não negativas.
- lcs_pairs não associa tokens cuja normalização fica vazia (ex.: pontuação isolada), evitando estabilidade artificial.
- Teste de contrato adicionado à suíte Windows para paths fora da pasta, duplicação de hash, duração inválida, intervalos fora do áudio, modelo inesperado, score inválido e tokens vazios. Worker fake foi atualizado para declarar engine/language/model corretamente.
- Commits: runner f2759ea6f57862036c4b6000e2e1eb06e9484c0d; testes 6548700e582782b32f5163c5ed9b66191dd30125; correção de indentação do script Python embutido 9dce8e62acd41b4e21631c647c452938ac5fd71f.
- O CI #2259 (run 47700139313) é anterior ao lote 59; aguardar novo CI do commit atual.
- Pontuação continua 92/100. Não atribuir pontos: são guardas de validade do conjunto e protocolo, não evidência de acurácia musical.


## Fechamento do lote 59 — CI #2280 aprovado (2026-12-06)

- Commit validado: a809c82407d5593856d1a27cd67c5aac7c9ccccd.
- CI Windows #2280 / Run 47701274348: completed/success. Restore, Build, verificação dos assets WhisperX, Test cue timeline, ZIP portable, uploads, Inno Setup, geração e upload do instalador passaram.
- Artefatos: Windows x64 16008763986 (75,772,105 bytes; SHA-256 59b4bbd3af7c0a8569cfe0eb2431d62e9e403fc159f1f91e709b1f65f25b8e96); portable ZIP 16009447275 (75,806,478 bytes; SHA-256 a49fb64b20fcdb054594c9ddcd047608a8fbc905d84c822f120b5ff4b7f16463); instalador 16009183775 (53,295,580 bytes; SHA-256 da1c2658c3bfb6ee7e6cf5f212bcfba4074a59a624b5e5244689d7c689610c17).
- CI #2272 / Run 47701128694 falhou em Test cue timeline por indentação do script Python embutido; correção do delimitador raw string no commit a809c824...; CI #2280 confirmou a correção e todos os passos finais.
- O CI #2280 comprova build, contrato e testes automatizados; não executou WhisperX com canto real pt-BR. As 6 pontuações de precisão musical e 2 de aceite físico continuam pendentes.
- O teste de hashes impede arquivos byte-a-byte idênticos; hashes diferentes não garantem por si só gravações musicalmente distintas (ex.: mesma faixa reencodificada). A distinção musical/independência dos casos continua sujeita a confirmação humana.
- Progresso ponderado permanece 92/100. Não atribuir pontos por hardening/CI.
- main observada e não alterada: af1707305fc6851628fcf070f5a19b26b2471134.


Lote 60 — validação estática de prontidão do pipeline (2026-12-06)

- Auditoria em HEAD inicial `50e9ab7fa2e1da7d737686e18999aafa4fb8d17a`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O pipeline existente já contém `run_validation_batch.py`, `annotations_to_json.py`, `evaluate_alignment.py --require-identities`, worker WhisperX, modelo pt fixado e roteiro de aceite. Não foi criado segundo motor nem repetido o Lote 59.
- Batch runner exige pelo menos três casos, manifesto offline verificado, modelo pt fixado, execução CPU, caminhos contidos, hashes distintos e contrato do worker; duas execuções por caso no padrão documentado.
- Batch runner produz CSV previsto com section_id/occurrence_id vazios intencionalmente; a anotação humana deve atribuir seção, ocorrência e camada antes da avaliação estrita. Não preencher identidades automaticamente.
- O conversor `annotations_to_json.py` exige colunas word/start/end, valida intervalos e aceita identidades; avaliador estrito exige identidades completas.
- Runbook exige três gravações cantadas pt-BR, autorizadas, letras exatas, duas anotações independentes e adjudicação, relatório de cobertura/omissões/extras/mediana/P95/drift/CPU/RAM/tempo e aceite Windows/Holyrics.
- Não há áudio autorizado, letras/referências independentes nem PC/Holyrics físico fornecidos nesta sessão. Nenhuma inferência WhisperX real foi executada. Não conceder os 8 pontos.
- CI #2280 / run 47701274348 continua sendo a evidência terminal para o último código validado `a809c82407d5593856d1a27cd67c5aac7c9ccccd`; confirma build/testes/artefatos e não precisão acústica.
- Progresso ponderado oficial permanece 92/100. Necessário: execução externa no PC autorizado com 3 gravações reais e depois teste físico de playback/projeção.
- Limite metodológico: dois passes independentes feitos pelo mesmo operador não equivalem necessariamente a dois anotadores independentes; registrar identidade de anotadores anonimizadas e adjudicação.


## Lote 61 — tentativa de qualificar telemetria de recursos (2026-12-06)

- Auditoria encontrou divergência: o worker `align.py` declara RSS ao final, mas o protocolo exige CPU/RAM pico.
- Iniciada extensão do `run_validation_batch.py` para separar `worker_reported` de `runner_observed` e medir recursos externamente sem alterar protocolo worker v1.
- Estado em revisão: o runner atualmente contém tentativa de amostragem em processo filho; a amostragem e a drenagem de stdout/stderr ainda precisam de testes reais no Windows e validação CI. Não declarar RAM de pico comprovada.
- Não alterar progresso ponderado: 92/100. Esta telemetria é melhoria metodológica, não substitui a validação acústica com três gravações nem aceite físico.
- Próxima ação: corrigir e testar robustez de subprocesso, amostragem de árvore de processos, timeout e fallback sem psutil; atualizar docs somente após CI verde.

## Lote 61 — instrumentação da amostragem externa (2026-12-06)

- HEAD acompanhado: `6cd507e41a2ad6d541b8566726690d4d15053130`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O commit atual contém ajuste/teste de amostragem periódica de árvore de processos com processo filho de longa duração. O runner separa recursos reportados pelo worker (CPU/RSS no término) dos recursos observados pelo runner (CPU amostrada, RAM máxima observada e duração).
- O teste embarcado verifica uma execução de processo prolongada, retorno JSON, método de amostragem, valor de RAM observado e duração mínima. A suíte também mantém os testes de path traversal, hash duplicado, contrato do worker e saída inválida do Lote 59.
- Limitação explícita: `peak_ram_mb` é o máximo entre amostras de processo/descendentes; picos transitórios entre amostras podem ser perdidos. Isso não é pico absoluto garantido. Ausência de psutil ou falha de amostragem deve ser tratada como NÃO MEDIDO.
- CI Windows #2307 / Run `47724978896`, SHA `6cd507e41a2ad6d541b8566726690d4d15053130`: última consulta em `2026-12-07T00:49:50Z`, estado `in_progress`; setup PowerShell e Restore concluídos, Build em execução; teste cue timeline e empacotamento ainda pendentes. Não declarar CI verde.
- Não houve execução WhisperX em gravação real, nem validação manual independente, nem aceite físico Windows/Holyrics. Pontuação não muda: **92/100**; lote 59 não repetido.
- Próxima ação: confirmar conclusão do CI #2307; se verde, avançar para preparação no PC Windows com três gravações autorizadas, letras exatas e anotação independente; os dois pontos físicos permanecem pendentes até o aceite real.
- Restrições preservadas: sem alterações em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox, `NeedsReview` e aprovação humana mantidos.


## Lote 61 — simplificação do teste Python embutido (2026-12-06)

- A sequência de tentativas CI #2307–#2317 identificou regressões no teste integrado em `tests/Lyravoxen.TimelineTests/Program.cs`: primeiro delimitadores raw C# aninhados e, após a correção estrutural, um `NameError: json is not defined` no código Python inline.
- O teste foi simplificado para montar o script Python por `string.Join(Environment.NewLine, new[] { ... })`, removendo raw strings C# aninhadas. O bloco importa `json` explicitamente e preserva checks de path traversal, duplicata hash, contrato inválido e amostragem com processo filho de longa duração.
- Commit atual deste ajuste: `1eb6b099ffc55e1504561d90039ba2e8123fcc2a`. HEAD da branch deve ser consultado novamente; não assumir SHA fixo se commits subsequentes forem aplicados.
- CI #2318 / Run `47725991915` para o commit acima: última consulta mostrou Restore em execução; Build, teste cue timeline e empacotamentos ainda sem resultado. Logs do job não disponíveis no endpoint no momento da atualização. Não declarar CI aprovado.
- Tentativas #2307–#2317 anteriores falharam em diferentes estados do teste integrado e não são evidência verde do lote. Preservar seus resultados no histórico.
- Progresso ponderado permanece **92/100**. Esta é instrumentação e hardening do pipeline; não soma os seis pontos acústicos nem os dois pontos físicos.
- Próximos passos: aguardar resultado terminal #2318; corrigir apenas o erro concreto remanescente. Depois adicionar cenários específicos de timeout e ausência/falha de psutil, sempre com saída explícita `not_measured`. Executar três gravações autorizadas pt-BR com letras exatas e anotações humanas independentes; finalmente concluir aceite físico no PC Windows/Holyrics/projeção.
- main observada: `af1707305fc6851628fcf070f5a19b26b2471134`; não alterada. Sem merge; sem Android/APK/DeX/PhoneBox; NeedsReview/aprovação humana preservados.

## Fechamento do Lote 61 — telemetria e execução Windows (2026-12-06)

- Código de teste/runner validado: `1eb6b099ffc55e1504561d90039ba2e8123fcc2a`.
- CI #2318 / Run `47725991915`: **completed / success**. CI #2319 / Run `47726072160`: **completed / success** no HEAD documental posterior. Ambas as execuções passaram Restore, Build, assets WhisperX, Test cue timeline, ZIP portable, Windows x64, Inno Setup e installer upload.
- Artefatos #2318: Windows x64 `16020075442`, 75,772,102 bytes, SHA-256 `85199977e762eb59bcc920c74e2bde1c1ab615289e5d3e49b038be42013f7f6e`; portable `16020055232`, 75,806,558 bytes, SHA-256 `69a444cb96254eee95d3d4e552bd1c1001944b65d4b806c177dd66c645b7f0b2`; installer `16020205094`, 53,296,612 bytes, SHA-256 `d5ec93e39007620201c32266d34e0388aaef7a2bfa414e89f9c841eddf4877c3`.
- Artefatos #2319: Windows x64 `16019424476`, 75,772,103 bytes, SHA-256 `d55461fce4b0822978504c13e7e842aa645e0cb938522fb03722effafd23fd6d`; portable `16020165251`, 75,806,684 bytes, SHA-256 `7efb941ed08e9cc9e396bf6f2c1e71b7c72de74cb0841f8740c95d6131fb7717`; installer `16019970849`, 53,293,067 bytes, SHA-256 `d9f1e42b52fbe09c52df193a490991f5d5ac89ff3a25785d2c1605757162e387`.
- Telemetria do runner: RAM máxima por amostragem da árvore; pode perder pico curto entre amostras. Reportar intervalo e limitação. Ausência/falha de sampler = `not_measured`.
- Testes automatizados e empacotamento passaram, mas não houve inferência WhisperX em áudio cantado pt-BR real nem aceite físico nesta sessão.
- Progresso ponderado continua **92/100**; 6 pts exigem as 3 gravações autorizadas e anotação independente/adjudicação; 2 pts exigem teste PC Windows/Holyrics/projeção com evidências.
- Lote 59 não repetido. `NeedsReview` mantido.

## Lote 62 — robustez de telemetria parcial / fallback (2026-12-06)

- O runner passou a validar cada leitura de processo antes de agregar RSS/CPU. Processos filhos que desaparecem ou ficam inacessíveis são ignorados na amostra parcial, com erro registrado; a execução do worker continua.
- Campos explícitos: `cpu_metrics_status`, `peak_metrics_status`, `sampling_error_count`; quando psutil está ausente, CPU/RAM ficam `not_measured` e `null`, nunca zero artificial.
- Testes integrados adicionados: ausência de psutil (fallback); processo filho que desaparece entre enumeração e leitura; amostra parcial ainda mensurável com processo raiz; worker continua normalmente.
- Código runner: `c0129960d87626353658a27923e2476cc76e957d`. Teste fallback: `d279beb246d5b0c74909cb08198543940bc6c7bd`. Ajuste do mock para compartilhar a classe de erro do psutil: `d71989a4d98f0da8eb004a1a419b69b0eccf45df`.
- CI #2321 / Run `47726542853` (runner), #2322 / Run `47726566191` (fallback/filho inacessível), e #2324 / Run `47726911885` (mock combinado corrigido): todos **completed / success**. O CI #2323 falhou por mock de teste com hierarquia de exceção divergente; corrigido em `d71989a4...` e confirmado por #2324.
- CI #2324 artefatos: Windows x64 `16019722501` (75,772,094 bytes; SHA-256 `dcd3122a7d53d5bb41d2cfd1fa2739830961eb532ddb447a938efebd399f33d9`); portable ZIP `16018779453` (75,806,562 bytes; SHA-256 `128c544bfc83a61c2e1480a50e7a2f16f8cf88d6c58a35d39e3398153ff77308`); instalador `16019712405` (53,294,335 bytes; SHA-256 `5e1b6fc4fb16e092d9c0867eb334833116d4801a48ccc8f5af9dd5159a89e037`).
- Limite metodológico: a RAM máxima é o máximo observado entre amostras; picos entre amostras podem escapar. Filhos inacessíveis são excluídos da soma e contados em `sampling_error_count`, não estimados por suposição.
- Progresso ponderado segue **92/100**. Lote 62 é robustez de telemetria e testes automatizados; não concede os 6 pontos de validação acústica real nem os 2 pontos de aceite físico Windows/Holyrics.
- Próximo lote recomendado: endurecer timeout/cancelamento e garantir encerramento/recolha de worker e descendentes, drenagem stdout/stderr sem deadlock e tratamento de BrokenPipe/worker que fecha stdin; depois executar três gravações reais autorizadas pt-BR e aceite físico.
- Sem alteração em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox. `NeedsReview` e aprovação humana preservados.

## Lote 63 — encerramento de worker e descendentes (2026-12-06)

- Código: `df9f96f311119ee7d0daed8c64dc507254dee0c2` adicionou `terminate_worker_tree` e drenagem de stdout/stderr com tempo limite; `ccb174a826711e90495e83c6f30af7a7fec67372` registra stdin fechado; `d2d8452a78e4d8bf0794f448048ddab4c87e29dc` tenta terminar descendentes mesmo se o pai já saiu.
- Testes: timeout com filho herdando pipes e worker que fecha stdin com descendente vivo em `08b14e993ab384e5abbb956102f6f8bb224a6018`; scripts filhos simplificados em `6e9673eccc78db29d7f3bd2b84439dcadf270aca`; teste PID sentinel após saída normal do pai em `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2330 / Run `47727419637` em `6e9673e...`: completed/success. Restore, Build, Test cue timeline, portable, Windows x64 e installer passaram. Artefatos: Windows `16020051844` SHA-256 `297681894a2b78a5a0380a9705b12c4565cba8bea2725a3e06b3d4835cef7f14`; portable `16019249586` SHA-256 `9603e3e83bdcf42838080877f6bff5159e238c80962d6f296b71853877bc710d`; installer `16019939029` SHA-256 `710bf60675ebdcf74fa96181eb861833ef66d0a4f2818c9e08d1b0be6e2afd50`.
- CI #2331 / Run `47728527771` testa o PID sentinel após saída normal do pai; status na última consulta: in_progress, Restore/Build concluídos e Test cue timeline em execução. Confirmar estado terminal antes de encerrar o lote.
- Lote 63 (timeout com pipes herdados) passou Test cue timeline em #2330. O teste PID sentinel está no #2331 e é o check adicional do cenário de pai saindo antes do filho.
- Não pontuar esse lote; progresso permanece 92/100. Os 6 pontos acústicos exigem três gravações pt-BR reais autorizadas, letras exatas e anotações humanas independentes. Os 2 pontos restantes exigem PC Windows/Holyrics e projeção real.
- Pendências para próxima sessão: obter 3 gravações autorizadas distintas musicalmente e letras exatas; rodar duas vezes cada no WhisperX CPU/offline português; coletar referências independentes com seção/ocorrência/camada; avaliar cobertura/omissões/extras/mediana/P95/drift/estabilidade/CPU/RAM/duração; depois aceite físico no Windows com áudio local, pause/resume/seek/troca, projeção palavra a palavra e Holyrics QuickPresentation/permissões/fallback.
- Restrições: main intocada, sem merge; não misturar Android/APK/DeX/PhoneBox; NeedsReview e aprovação humana mantidos.


## Estado atualizado — pronto para validação no PC (2026-12-06)

- Percentual ponderado oficial: **92/100**; não alterado por CI/documentação.
- Código `0a33b0218f3e26391e6d9f3a22ff84543575fef3`; HEAD documental `19a013c81506198d1687f32cd39d50c1de2b7540`.
- Run #2331 `47728527771`: success. Run #2332 `47728745464`: success, incluindo Restore, Build, Test cue timeline, validação setup PowerShell, assets do worker, portable, installer e uploads.
- Build disponível: installer `16021320963`; Windows x64 `16020557142`; portable `16020267588`.
- Estado: pacote de software pronto; teste acústico real e aceite físico permanecem aguardando áudio autorizado, referência humana e PC/Holyrics. Não contabilizar esses itens antes de prova.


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


## Pré-registro — correção dos CIs Windows Principal/Equipe #2604/#2607 (2026-12-07)
- Logs dos runs 47869145023 e 47869768944 confirmam cloud-worker-tests success e build failure nas duas variantes.
- Erros de compilação idênticos: CS0103 `Keyboard` em `MainWindow.Requests.cs`; CS1061 propriedade `LibraryVideo.SyncReviewMessage` ausente em `MainWindow.xaml.cs`.
- Lote corretivo planejado: qualificar a referência de Keyboard e acrescentar propriedade transitória não serializada para a mensagem NeedsReview em LibraryVideo. Aplicação seletiva nas duas branches, sem alterar XAML/layout, fichas originais, cues ou perfis Validated.
- Nenhum código alterado neste pré-registro; progresso ponderado permanece 92/100. Build, testes e aceitação física ainda pendentes.


## 2026-12-07 — Pré-registro estabilização teste remoto CI #2609
- Run `47871135864` no HEAD corretivo Principal: etapas cloud-worker até mobile test passaram; `tests/js/phone.test.mjs` falhou em 454 ao clicar `#t-live` porque o botão ficou invisível após o fluxo de abertura da aba IA. O log prova timeout de visibilidade, não falha de compilação C#.
- A mesma etapa no CI Equipe `47871157403` passou; o teste remoto das branches diverge. O teste Principal altera o PIN durante cenários anteriores e não reafirma estado autenticado imediatamente antes do caso de troca de PIN após abrir IA. Correção planejada restrita ao harness de teste: reafirmar `pin='1234'`, localStorage e `show()` antes da navegação para Ao Vivo, então alterar servidor para `7777` e validar que a resposta 401 volta a pedir PIN.
- Nenhum código de produto ou layout será alterado por este lote. A compilação Principal ficou skipped porque cloud-worker-tests falhou; Equipe concluiu cloud-worker-tests success e está em build Windows.
- Sem percentual adicional: não é item funcional ponderado concluído.

## Pré-registro Lote A1 — NeedsReview por identidade de gravação (2026-12-07)
- Auditoria confirmou que `LyricsPreviewService.FromLibrary` preserva `SourceVideoId` da ficha original; `LoadVideoAsync` já evita copiar cues quando a origem difere do VideoId de destino. A mensagem `SyncReviewMessage` é preenchida, mas não é apresentada visualmente.
- Falhas de fluxo identificadas: `NextLyricsWarning` não sinaliza `SourceVideoId` divergente; `BuildLiveJson` considera qualquer preview Library com cues como `autoSync=true`; o JSON dos pedidos também pode marcar cache Library equivalente como sincronizado; o fluxo de pedidos prepara uma candidata de outra gravação e a UI anuncia sincronização pronta.
- Correção planejada: helper de identidade exata/foreign timeline; NeedsReview visível no Ao Vivo/Próxima Música/controle remoto; `autoSync` somente quando `SourceVideoId == VideoId`; manter a candidata identificada sem aplicar seus cues; preservar fichas originais e perfis Validated. Incluir teste automatizado da correspondência exata versus candidata de outro VideoId.
- Escopo: apenas fluxo de identidade e apresentação. Não alterar layouts Principal/Equipe, player, motor ASR, assets ou áreas não relacionadas.
- Nenhum código deste lote alterado ainda; progresso ponderado permanece 92/100.


## 2026-12-07 — Resultado CI Principal #2612 após correção mínima
- Run `47871921676`, commit de código `d9fbf97744c169c65a04a60c5024d982e7faa298`: cloud-worker-tests SUCCESS e build SUCCESS.
- A estabilização restrita de `tests/js/phone.test.mjs` removeu a falha de visibilidade após abrir IA; teste mobile remote passou.
- Etapas comprovadas: C# static checks, paridade de layout IA, asset integrity, WhisperX evaluator diagnostics, Cloudflare Worker, formulário de pedidos, mobile remote, dotnet publish Windows x64, verificação de assets publicados, teste CueTimeline, portable ZIP, Windows build e instalador: SUCCESS.
- Artifacts: `Lyravoxen-Principal-Windows-x64` (ID 16083607941), `Lyravoxen-Principal-Windows-x64-portable` (ID 16082789933), `Lyravoxen-Principal-Installer-Windows-x64` (ID 16081954800). ZIP do instalador inspecionado e contém `Lyravoxen-Setup-Windows-x64.exe` (62.439.718 bytes).
- Não houve teste físico Windows/Holyrics/projeção. Artefatos são candidatos para teste local, não liberação final. Progresso oficial permanece 92/100.


### A1 — ampliação confirmada após auditoria (2026-12-07)
- Foi encontrado outro caminho de aplicação automática: resultados LRCLIB `LyricsAvailability.Synced` não carregam `SourceVideoId`, mas `IsSafeAutomaticMatch`, `TryAutoApplyLiveLyrics` e `TryApplyCatalogSynchronizedLyrics` permitem salvar/aplicar seus cues no VideoId atual com base em título/intérprete. Isso não comprova identidade da gravação.
- A1 também passará a tratar resultados sincronizados externos sem SourceVideoId como NeedsReview: manter a prévia, oferecer revisão manual e impedir autoaplicação/autoSync. Só permitir automático quando a origem declarar exatamente o VideoId de destino e os demais gates de qualidade forem atendidos.
- Em Pedidos, a confirmação manual criará uma ficha separada para o VideoId solicitado e preservará a ficha de origem e perfis Validated. Sem aprovação explícita, não copiar cues.


## A1 — validação inicial (2026-12-07)
- Implementação de identidade exata e NeedsReview enviada às duas branches.
- Principal #2613 / run 47874261798: falha somente na etapa de checks estáticos \`csharp_lint.py\`; build ignorado.
- Equipe #2614 / run 47874661183: falha somente na etapa de checks estáticos \`csharp_lint.py\`; build ignorado.
- Correção registrada: alinhar lint à arquitetura de identidade centralizada; exibir NeedsReview no status existente do Ao Vivo; ocultar confirmação remota quando a timeline já tem identidade exata; atualizar Ajuda e testar o controle móvel.
- Progresso funcional ponderado continua **92/100**. A1 não está concluído.


## A1 — regressão de CI e Pedidos (2026-12-07)
- Equipe #2624: cloud-worker-tests SUCCESS; build falhou com CS1912: \`CueCount\` inicializado duas vezes em cada fixture de catálogo. Correção planejada: remover apenas as duas linhas extras no início dos objetos, mantendo a inicialização original.
- Principal #2626: workflow com job cloud-worker-tests em andamento; não declarar compilação/build até confirmar job Windows.
- Janela Pedidos: usa ScrollViewer vertical e refresh assíncrono que recria os controles, preservando offset/foco. Solicitação do usuário: corrigir a rolagem que travou e reduzir ligeiramente a janela, mantendo fonte, conteúdo e ações. Testar chegada de pedidos, pré-checagem IA, atualização de bloqueios e foco.
- Nova diretriz de aceitação: regressão de qualquer funcionalidade pré-IA bloqueia conclusão; IA não substitui nem altera fluxos já aprovados.
- Progresso ponderado oficial: 92/100, sem alteração.


## Validação de referência Windows — CI #2629/#2630 (2026-12-07)
- Principal #2629 / run \`47878433491\`, HEAD \`581966e8688f1c30808b7a48a6586d570bd16786\`: cloud-worker-tests SUCCESS e build SUCCESS.
- Equipe #2630 / run \`47878459015\`, HEAD \`ff74ad9bd45267dea7b9cec069e1cddf4169e449\`: cloud-worker-tests SUCCESS e build SUCCESS.
- Ambas as variantes publicaram três artefatos Windows (app, portable, installer); IDs e SHA-256 estão no histórico desta branch. Cues/timeline, mobile remote, offline media, Help coverage e AI parity passaram.
- Próxima alteração aprovada pelo usuário: janela Pedidos ligeiramente menor (sem reduzir fonte), rolagem confiável e foco preservado; manter as funções Baixar offline, Preparar próxima, Abrir, Descartar, IP blocklist, link local/online e WhatsApp.
- Teste físico da janela Pedidos e Holyrics ainda pendente. Progresso funcional 92/100.


## A1 — fechamento automatizado nas duas variantes (2026-12-07)

- Principal #2629 / run `47878433491` / HEAD `581966e8688f1c30808b7a48a6586d570bd16786`: SUCCESS.
- Equipe #2630 / run `47878459015` / HEAD `ff74ad9bd45267dea7b9cec069e1cddf4169e449`: SUCCESS.
- Ambos passaram cloud-worker-tests, build, asset verification, timeline tests e empacotamento Windows.
- A1: automação somente por VideoId exato; catalog candidate sem SourceVideoId e saved cues de outro VideoId ficam NeedsReview; confirmação manual cria ficha independente.
- `AiPreparationCoordinator` agora define SourceVideoId em preview local exato e classifica resultados de cache/final como NeedsReview quando a identidade não é exata.
- As fichas originais e perfis Validated são preservados.
- Artefatos Actions: Principal Windows 16086252264, portable 16086118512, installer 16085818084; Equipe Windows 16085193620, portable 16084998993, installer 16084854911.
- A1 está validado por CI, não por teste físico.
- Progresso ponderado permanece **92/100**; os 6 pontos acústicos e 2 pontos físicos permanecem em aberto.

### B1 — achado de compatibilidade pendente
- Whisper.NET 1.9.1 documenta Windows 11/Server 2022; isso não atende com segurança o requisito do produto Windows 10/11.
- Whisper.NET 1.8.1 documenta dependência do Visual C++ 2019 e contém `RuntimeOptions.LoadedLibrary`; o loader possui `Cpu` e `CpuNoAvx`.
- Próximo teste: avaliar pacote 1.8.1 com runtime CPU e NoAvx, log de AVX/AVX2/FMA/F16C, caminho da DLL carregada e smoke test nativo. Ainda não alterar versão até preparar e executar os dois CIs.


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


## 2026-12-07 — Recuperação D1 e pesquisa de IA multimídia

### Resultado dos runs D1
- Principal #2675 / run `47891231119` / HEAD `4f476845e307707911b04904618f8725dba94371`: `cloud-worker-tests` SUCCESS; `build` falhou em `MainWindow.AiQuickPanel.cs(109,39)`, CS0104, `ComboBox` ambíguo entre WPF e Windows Forms. Sem artefatos; packaging, Portable e Installer foram skipped.
- Equipe #2676 / run `47891242744` / HEAD `f5b6144d22612aa0535d89228eeca4b995aaab60`: mesma falha, mesmo estado de artefatos.
- Correção mínima aplicada às duas: `System.Windows.Controls.ComboBox`. Principal commit `e6a32cf2803fbf2e45d0fbcdb96d7dc0cf5fdcba`; Equipe commit `fc8ff456920ac6db5997c801b6d545c83152b2ea`. Os arquivos corrigidos têm o mesmo blob SHA `bc30fa85f3e991ba987b37ffee265affa5fe7e76`; nenhum XAML/layout foi modificado.
- Principal #2677 / run `47892754098` / SHA `e6a32cf2803fbf2e45d0fbcdb96d7dc0cf5fdcba`: não chegou ao build; o gate de continuidade falhou porque a memória ainda não tinha os cabeçalhos obrigatórios no momento daquele checkout. Build skipped; sem artefatos.
- A memória foi corrigida e os marcadores agora estão no início de ambas as branches. Equipe #2678 / run `47892772163` / SHA `fc8ff456920ac6db5997c801b6d545c83152b2ea`: cloud-worker-tests SUCCESS e job Windows build ainda in_progress na última consulta. Não atribuir sucesso nem afirmar existência de artifacts até o resultado terminal. Como workflows ignoram pushes contendo só Markdown, os commits documentais não iniciaram uma nova execução.

### Estado funcional do Assistente IA
- A aba atual oferece biblioteca/pesquisa offline, pesquisa web via WebView2, escopo Música e letras/Pesquisa geral e navegação web integrada. Isso é pesquisa e navegador, não chat geral com IA conversacional nem geração de imagem/vídeo.
- O modo Offline/Híbrido/Online de preparação da IA musical continua separado do escopo de pesquisa. Preservar esse contrato.

### Pesquisa de tecnologias multimídia — pré-seleção, ainda não integrada
- **Orquestração local:** ComfyUI (https://github.com/Comfy-Org/ComfyUI) expõe APIs HTTP/WebSocket documentadas para fila de prompts, progresso, histórico, interrupção e arquivos. Sua licença é GPL-3.0; qualquer distribuição/integração que o empacote requer revisão de obrigações de copyleft. Fontes: https://docs.comfy.org/development/comfyui-server/comms_routes e https://github.com/Comfy-Org/ComfyUI.
- **Imagem inicial:** FLUX.1 Schnell (https://huggingface.co/black-forest-labs/FLUX.1-schnell) é um modelo 12B de texto-para-imagem, com licença Apache-2.0 declarada para os pesos e geração destilada em 1–4 passos. Os pesos são grandes e a qualidade/velocidade dependem de VRAM, RAM e precisão; não presumir viabilidade em toda máquina. Fontes: https://huggingface.co/black-forest-labs/FLUX.1-schnell e https://github.com/black-forest-labs/flux.
- **Vídeo inicial:** Wan2.2 TI2V-5B (https://github.com/Wan-Video/Wan2.2; https://huggingface.co/Wan-AI/Wan2.2-TI2V-5B) suporta texto-para-vídeo e imagem-para-vídeo, com até 720p/24fps; a execução 720p documentada requer GPU de pelo menos 24 GB VRAM. O model card declara Apache-2.0. Isso exclui, na prática, computadores de baixa capacidade da geração local 720p. Fonte: https://huggingface.co/Wan-AI/Wan2.2-TI2V-5B.
- **Alternativa vídeo avançada:** LTX-2.5 é o modelo recomendado no repositório LTX-2; o código do repositório é Apache-2.0, mas os pesos usam licença LTX-2.x Community License e exigem análise separada. Fonte: https://github.com/Lightricks/LTX-2 e https://huggingface.co/Lightricks/LTX-2.5-Pre-Trained.
- **Decisão arquitetural recomendada para avaliação:** manter o WPF como interface e introduzir um adaptador multimídia isolado, com backend local gerenciado pelo próprio app, APIs documentadas, verificação de integridade, controle de versão/licença, detecção de GPU/VRAM e armazenamento de modelos no perfil de usuário/diretório portable gravável. Não incorporar modelos de vários GB no pacote-base; instalador/portable devem iniciar o assistente integrado de preparação e mostrar progresso/cancelamento. Sem GPU compatível, informar claramente o limite e oferecer apenas uma rota remota opcional quando houver provedor/configuração aprovada; não fingir que gerou localmente.
- **JSON para o operador:** fornecer modelos de workflow incluídos no pacote e botões simples Importar fluxo / Exportar fluxo (JSON). O usuário não precisa abrir ou editar o conteúdo. O formato JSON é a configuração estruturada do fluxo de nós/parâmetros; validar estrutura, versão, caminhos e nós permitidos antes da execução, mostrar um resumo simples e preservar os arquivos originais. Manter workflows de imagem e vídeo versionados e acompanhados de licença/origem.
- **Engenharia reversa:** limitar-se à análise de código aberto e APIs públicas/documentadas e a interoperabilidade legítima. Não contornar DRM, autenticação, licenças, APIs privadas ou mecanismos de acesso de serviços proprietários.

### Pendências e estado de conclusão
- D1 ainda não está liberado: confirmar o estado terminal do #2678 e executar build na Principal em commit posterior ao ajuste do guard.
- Próxima etapa técnica multimídia: inventariar dependências/instalação, formatos de workflow, runtime Windows e licença; desenhar as telas internas sem alterar layout externo; implementar primeiro health-check/runtime discovery + import/export JSON + uma geração de imagem end-to-end, depois vídeo por perfil de hardware.
- Progresso funcional ponderado do **motor musical** permanece **92/100**. Pesquisa e planejamento multimídia não dão pontos acústicos nem físicos. Permanecem 6 pontos de precisão acústica nas três gravações reais com anotação humana independente e 2 pontos de aceite físico Windows/Holyrics/projeção.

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


### Precisão do escopo dos testes C7b
- Os asserts BrokenPipe exercitam a fixture de processo: confirmam que um processo filho encerrado fecha o pipe, a escrita do processo pai gera IOException e WorkerProcessLifecycle conclui o cleanup. O catch IOException do AlignAsync está integrado e compilado, mas não foi exercitado por um teste end-to-end chamando AlignAsync com worker falso.
- Não descrever esse teste como benchmark WhisperX, teste com áudio, ou prova de precisão acústica.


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


## Lote D2-D / E1-B / S1-B / V1-B — código e testes em validação CI (2026-12-08)
- Serviços implementados nas duas branches: `PhoneticEvidenceContract.cs` (schema PT-BR ligado a WordIndex/OccurrenceNumber/grafia original; IPA, evidência por fonema, tempos/confiança opcionais; NeedsReview obrigatório e estado Unknown explícito); `EngineExecutorContract.cs` (ProcessStartInfo sem shell, ArgumentList, diretório de trabalho absoluto, timeout/cancelamento, stdout/stderr limitados, encerramento da árvore via WorkerProcessLifecycle); `PersistentTechnologyEngineRegistry.cs` (JSON local versionado, revisão, histórico, escrita temporária/atômica, rollback de manifesto); `BenchmarkCorpusManifest.cs` (exatamente três gravações PT-BR, consentimento/direitos, paths relativos confinados, sem reparse point e SHA-256 físico).
- Testes do OfflineTests adicionados: evidência Unknown e Available; rejeição de idioma/NeedsReview/mismatch de ocorrência; persistência entre instâncias e rollback de manifesto; manifesto de três itens com hash e rejeição de dois itens; executor de processo fixture sem shell.
- Correção durante revisão estática: marca de truncamento de saída do executor escapada como `\n` literal C#; fixture de processo duplicada/removida e teste de execução garantido. Arquivos de serviço e csproj confirmados idênticos nas duas branches; Program.cs também alinhado byte-a-byte antes dessa última correção e novamente verificado após portagem.
- Commits de implementação foram registrados no histórico da branch (ver commits recentes da branch); a CI ainda precisa confirmar compilação e execução. Não alegar aprovação local: este ambiente não dispõe de dotnet.
- Limite explícito: executor cria processo filho, mas não é sandbox OS; CPU/RAM/job object e ACL/low-integrity/AppContainer ainda requerem hardening Windows. Não conecta automaticamente outro engine nem integra fallback em produção. Contrato fonético não prova que o modelo gera evidência fonética confiável. V1 rollback restaura somente manifesto, não executáveis/pesos. S1-B valida o pacote, não gera rótulos nem métricas.
- Score permanece 92/100. Faltam três gravações autorizadas, seis execuções (duas por arquivo), duas anotações independentes e adjudicação por gravação, benchmark humano/acústico, e ensaio físico Windows/Holyrics.
- Próximo passo: validar CI exata de cada SHA. Corrigir somente falhas reais. Depois integrar E1 com o WhisperX atual e a UI de revisão sem mudar layout; implementar limites nativos Windows e restauração/rollback de payload; completar D2-D apenas com backend que emita fronteiras fonéticas validadas.


## Correção de confiabilidade do teste remoto — pré-registro (2026-12-08)
A CI Equipe #2826 reportou 217 checks aprovados e uma falha na assertion de status de sincronização exata. O teste verifica primeiro `confirmbox.style.display === 'none'`, mas esse elemento já nasce oculto; portanto, a condição não sincroniza com a atualização assíncrona do estado remoto. A alteração proposta é esperar o conteúdo de `#nstatus` refletir `Sincronização salva pronta` antes de validar o estado. É uma correção do sincronismo do teste Playwright, não alteração do fluxo funcional nem dos layouts. A CI Principal #2824 já passou no SHA `718671c4f63bc66c40380d2deea559f886eef933`.


## CI #2827 — Principal: suíte e build aprovados (2026-12-08)
- SHA `ef4d30a5cf8edbcd46fb25a3b006de5c1fd82e19`; run `47977281557` COMPLETED/SUCCESS.
- Offline tests, Help coverage, C# static checks, AI technology parity, assets/worker, WhisperX diagnostics, Cloudflare Worker, formulário público e página remota móvel passaram. Build Windows, cue timeline, portable e installer passaram.
- Artefatos: Windows x64 `16131895342` (88,001,274 bytes); portable `16130833757` (88,001,683 bytes); installer `16131770147` (62,543,737 bytes).
- Correção foi exclusivamente no sincronismo assíncrono do teste remoto; nenhum fluxo do produto ou layout foi alterado.
- Pendente decidir a tela de abertura Windows: workflow ainda gera `LyravoxenSplash_Compact.png`; o projeto também tem `LyravoxenSplash_Windows_1920x1080.png` e `Lyravoxen_SplashScreen_Logo_Oficial_1080x1920.png`. Não marcar visual final até confirmar o asset aprovado.
- Score permanece 92/100; CI não mede precisão acústica real.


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


## Pré-registro N4 — tornar o smoke de inferência Qwen3 robusto à variação textual (08/12/2026)

### Falha observada
Na CI Equipe #3043 (run `48162691833`, SHA `f948bee57ba3b04dcbf6271f1816ce6d6f2119b6`), os OfflineTests e C# static checks passaram, mas o passo `Verify real offline Qwen3 chat inference` falhou porque o smoke exigia a sequência literal `LYRAVOXEN_LOCAL_OK`; a inferência real respondeu `LYRAVOXEN OK.`. Isso indica variação de obediência ao formato exato, não ausência de inferência. O smoke foi bloqueado antes do Restore/Build e não publicou artefatos.

### Correção planejada
- Simplificar o prompt para solicitar a palavra-sentinela `LYRAVOXEN`.
- Validar resposta não vazia, tamanho limitado e presença do identificador estável `LYRAVOXEN`, sem exigir sublinhados ou ausência de pontuação.
- Aplicar a mesma validação ao histórico persistido para confirmar que a resposta real foi gravada.
- Não relaxar as verificações de runtime/modelo SHA-256, servidor ativo, histórico user/assistant ou teste offline com saída de rede bloqueada.
- Espelhar nas duas variantes e rerodar somente após os workflows atuais ficarem terminais.

### Arquivo
`tests/Lyravoxen.OfflineTests/Program.cs` em Principal e Equipe. Sem alteração no runtime do chat, modelo, UI, layout ou motor musical.

### Critério
Offline chat smoke passa em ambas as variantes; o build Windows prossegue e os quatro artefatos são verificados. A aprovação prova inferência local não vazia e persistência de histórico, não precisão geral de respostas. Score musical permanece 92/100.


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
