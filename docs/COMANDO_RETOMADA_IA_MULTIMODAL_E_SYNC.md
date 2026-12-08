# COMANDO DE RETOMADA — LYRAVOXEN WINDOWS — IA MUSICAL 100% + ASSISTENTE MULTIMÍDIA

CONTINUE EXATAMENTE DO GITHUB E DESTE REGISTRO. NÃO RECOMECE.

## Repositório e branches
- Repo: https://github.com/jabesguitar/Lyravoxen
- Principal: `feature/ai-sync-original-left`
- Equipe: `feature/ai-sync-equipe-right`
- Não alterar `main`, não fazer merge, não fechar PR.
- Não misturar Android/APK/DeX/PhoneBox, ArteMica ou quizzes.
- Não alterar layouts XAML/identidade visual; preservar Principal original-left e Equipe right-sidebar.

## Ler antes de qualquer alteração
Nas duas branches, ler:
- `AGENTS.md`
- `MEMORIA_CONTINUA.md`
- `RETOMADA_ATUAL.md`
- `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`
- `docs/AI_MULTIMODAL_AND_SYNC_QUALITY_ROADMAP.md`
- `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`
- `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`
- `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`

Os documentos e o histórico do GitHub são a fonte de verdade. Não apagar cronologia; acrescentar estado atual no topo.

## HEADs e alterações mais recentes
- Principal último commit de código/teste: `b711480172a0fcd4dbff121e9835500e42ce6e08`.
- Equipe último commit de código/teste: `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- Commits documentais posteriores estão nos HEADs atuais; verificar branches ao retomar.
- Alterações:
  1. Testes do `WordCueAligner`: acentos PT-BR, pontuação, omissões sem timestamps inventados, fuzzy somente para palavras longas, palavras curtas, timestamps inválidos, letra vazia e tokens recebidos fora de ordem.
  2. Correção em `MainWindow.AiSyncProfiles.cs`: engine version alinhada ao pacote Whisper.NET 1.8.1 (antes string incorreta 1.9.1); quando WhisperX é aceito, `SyncProfile.Confidence` recebe a cobertura lexical do resultado WhisperX final, não a média do rascunho ASR anterior; relatório diferencia cobertura de palavras e similaridade lexical.
  3. Guard estático em `tests/csharp_lint.py` protege versão e proveniência das métricas.
  4. Tudo espelhado nas duas branches. NeedsReview continua obrigatório.

## CIs — limite da evidência
- Principal #2689 / run `47899565049`: SUCCESS no SHA anterior `db6bddf757d6adb8578e1e80309e05433a027943`; artefatos IDs `16094843870` Windows, `16095677398` Portable, `16096546692` Installer.
- Equipe #2688 / run `47894211728`: SUCCESS no SHA anterior `5cc30b5a8c0cdfb0ff429ff9fe457234db9396e5`; artefatos IDs `16094440452` Windows, `16091864874` Portable, `16093411703` Installer.
- #2691 e #2692 estão queued, mas apontam para SHAs anteriores aos HEADs finais. #2690 também estava queued em SHA anterior. Não considerar essas execuções validação dos últimos commits.
- PRIMEIRA AÇÃO: consultar Actions e obter runs terminais que testem exatamente os SHAs de código atuais `b711480...` e `5e23bfc...`. Se os runs existentes não cobrirem esses commits, usar um único gatilho controlado por branch depois de verificar o estado dos workflows; não iniciar pushes concorrentes nem cancelar uma CI útil.
- Não distribuir os artefatos de #2689/#2688 como se contivessem a correção de versão/métrica mais recente.

## Progresso musical oficial
- 92/100.
- Restam 6 pontos: evidência acústica real PT-BR com três gravações autorizadas, letras exatas, duas anotações humanas independentes, adjudicação, duas execuções por gravação, cobertura/omissões/extras, mediana/P95, drift por seção/ocorrência, CPU/RAM/duração e decisão humana.
- Restam 2 pontos: aceite físico Windows 10/11, CPU antiga/sem AVX, Holyrics, playback, seek, pause/resume, projeção local palavra a palavra e fallback.
- Não inventar gravações, anotações, métricas ou testes físicos. Manter 92/100 até evidência.
- O runbook tem um requisito novo: o usuário não executará PowerShell. Implementar fluxo in-app para selecionar 3 áudios/letras, executar 2 vezes cada, importar anotações independentes e exportar pacote de evidências. Preservar o método técnico histórico.

## Tecnologias de sincronismo a avaliar sem criar segundo motor
- WhisperX (BSD-2), stable-ts (MIT), MFA (MIT), whisper.cpp (MIT), Demucs (MIT), librosa (ISC), Basic Pitch (Apache-2.0), FFmpeg (licença depende do build).
- whisper-timestamped é AGPL-3.0; não incorporar sem revisão jurídica.
- O atual modelo WhisperX `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese` é Apache-2.0, treinado com Common Voice fala e entrada 16 kHz; não confundir resultados de fala com canto.
- MFA tem modelo acústico Portuguese MFA v2.0.0 e dicionário Brazilian Portuguese MFA v2.0.0, ambos CC BY 4.0. O acústico foi treinado sobretudo em fala lida/baixo ruído; experimentar contra WhisperX em corpus cantado, não substituir sem benchmark.
- Investigar alinhamento fonético PT-BR, variantes de pronúncia, melismas, backing vocals, refrões repetidos, drift por seção, onset/chroma, vocal separation opcional, confiança por palavra e cache por hash de áudio/letra/modelo/parâmetros.
- Não chamar lexical coverage de confiança acústica. Não aplicar sincronismo de outra gravação automaticamente.

## Assistente IA multimídia
- Hoje a aba tem Biblioteca offline e pesquisa WebView2; ainda não gera imagem/vídeo.
- Solicitação: ampliar com geração local de imagem e vídeo de alta qualidade, manter pesquisa e oferecer workflows JSON fáceis por botões Importar/Exportar, sem exigir PowerShell nem edição manual de JSON.
- Arquitetura proposta no roadmap: backend visual isolado, runtime local gerenciado pelo app, GPU/VRAM/RAM/disco detectados, downloads sob demanda, hash e licença, loopback 127.0.0.1, fila/progresso/cancelar/reparar, outputs e histórico.
- ComfyUI Core GPL-3.0; workflow templates MIT. Não empacotar runtime/modelos multi-GB no installer base. A documentação oficial lista Portable NVIDIA/AMD/Intel e alerta que Portable não é recomendado para usuários comuns; runtime deve ser iniciado pelo Lyravoxen, sem console.
- Imagem: Z-Image-Turbo (Apache-2.0, 6B, alvo 16GB VRAM) e FLUX.2 Klein 4B como candidatos; conferir licença do checkpoint exato.
- Vídeo: Wan2.2 TI2V-5B (Apache-2.0, modelo grande) e LongCat-Video (MIT, 13.6B, continuação longa) como candidatos; LTX-2 código Apache-2.0, pesos com licença própria. Não prometer compatibilidade sem benchmark.
- Engenharia reversa permitida apenas em código aberto, docs e APIs públicas; não contornar DRM, autenticação, paywall, licenças, endpoints privados ou proteções.
- Não alterar o pipeline Whisper/WhisperX nem os layouts.

## Qualidade 10/10
Usar scorecard auditável por dimensão: precisão, robustez, desempenho, compatibilidade, UX, segurança, privacidade/offline, recuperação, testabilidade e manutenibilidade. 10/10 só com evidências reais. Não atribuir notas por intenção, commits ou CI verde.

## Lotes obrigatórios
1. Confirmar CI nos SHAs atuais; corrigir falhas reais e espelhar.
2. Corrigir e testar inconsistências do perfil de sincronismo.
3. Continuar B2, C e E: Ao Vivo, Próxima Música, Pedidos, timeline por VideoId, volume/posição, online/offline, pause/resume/seek, troca de música, projeção palavra a palavra, fallback e regressão dos recursos anteriores.
4. Implementar fluxo in-app de aceite real para B2, sem PowerShell para o usuário.
5. Implementar runtime visual gerenciado, workflows JSON seguros, UI Imagem/Vídeo e Ajuda/F1; validar hardware, licenças e custos.
6. Rebuild Principal e Equipe; conferir Installer, Portable e Windows x64 com IDs reais.
7. Atualizar os quatro documentos de continuidade/progresso em ambas as branches após cada etapa.
8. Gerar novo comando de retomada quando houver alteração relevante.

## Regras finais
- Não afirmar que gerou imagem/vídeo se não houver runtime/modelo funcional.
- Não declarar 100% sem os 8 pontos comprovados.
- Não inventar builds, hashes, métricas ou artefatos.
- Não pedir ao usuário para abrir PowerShell.
- Não parar em plano: executar correções possíveis, testar, registrar e entregar o próximo passo real.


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


## Regra permanente atualizada — continuidade sem comando no chat
O usuário não quer mais receber comando de retomada no chat. O próximo início será a mensagem com a última compilação; o agente deverá localizar o run e os parâmetros no GitHub, recuperar as duas variantes e continuar automaticamente. Manter este arquivo e os registros de retomada atualizados. Não solicitar copiar/colar comandos nem gerar comando ao final da conversa.


---

## ADENDO OBRIGATÓRIO — RETOMADA 2026-12-08 — IA HÍBRIDA E SINCRONISMO UNIFICADO

### Última execução recebida e conferida
- Repo: https://github.com/jabesguitar/Lyravoxen
- Último run recebido pelo usuário: Windows build #3037, run ID `48159650957`.
- Branch: `feature/ai-sync-original-left`.
- SHA executado: `6fcf9389aab707fb5aa0c16211f4cc111626a837`.
- Título: `fix(test): separate baseline and sectioned lyric fixtures`.
- Status terminal: `completed/success`.
- Jobs: `cloud-worker-tests` SUCCESS e `build` SUCCESS.
- Diff: separa o fixture simples do Turbo Lyrics do fixture sectioned do mVocalToolkit em `tests/Lyravoxen.OfflineTests/Program.cs`. Isto valida separação dos cenários de teste, não precisão acústica em gravações reais.
- O SHA da branch consultado nessa retomada corresponde ao SHA da execução.
- Não inferir artefatos de release se a listagem da execução não os confirmou. Não usar sucesso desta execução como prova de aceite acústico ou aceite físico.

### Continuidade sem reinício
- Continuar na branch `feature/ai-sync-original-left` para variante original-left e manter a branch de equipe `feature/ai-sync-equipe-right` separada, espelhando somente código funcional equivalente quando aplicável.
- Não alterar `main`, não mesclar, não misturar Android/APK/DeX, ArteMica ou quizzes.
- Preservar layouts: original-left e equipe-right-sidebar; novas funções devem entrar no layout correto, sem redesenho não solicitado.
- Antes de novos pushes, consultar HEADs e Actions de ambas as branches; workflow pode usar cancelamento de execuções concorrentes. Não empilhar pushes que cancelem CI útil.

### Pedido confirmado — motor único para três entradas
Ao Vivo, Próxima Música e Pedidos devem ser portas de entrada independentes para um único pipeline/coordenador de sincronismo. Não implementar três motores divergentes.
Fluxo conceitual:
1. Capturar origem e identidade exata da mídia (Video ID, URL/origem, versão da gravação, duração, metadados permitidos).
2. Obter áudio por meio permitido pela plataforma, arquivo local autorizado ou fonte fornecida pelo usuário; não contornar DRM, paywall, autenticação, restrições técnicas ou termos de serviço.
3. Resolver letra: biblioteca, cadastro manual ou busca/fonte licenciada.
4. Comparar identidade da gravação e letra; título/artista iguais não comprovam mesma versão.
5. Preparar/analisar áudio e executar reconhecimento/alinhamento.
6. Produzir timeline por palavra/frase/seção/ocorrência, com proveniência, versão do motor e hashes.
7. Validar ordenação, timestamps, cobertura, divergências, omissões, duplicações e drift.
8. Estado NeedsReview quando houver divergência ou falta de evidência; não inventar timestamps nem marcar como sincronizado.
9. Armazenar/cachear apenas por hash do áudio + hash da letra + engine/model version + parâmetros; não reutilizar timeline de gravação diferente.
10. Usar timeline validada em projeção e reprodução, com fallback manual/legado explícito.

### Comportamento por entrada
- Ao Vivo: ao carregar link, identificar mídia, localizar letra exata, preparar análise/timeline, exibir progresso/estado e só liberar sincronismo como validado após gates. Durante playback, usar relógio/posição real do player; lidar com pause/resume/seek/troca de mídia e drift.
- Próxima Música: ao pesquisar e selecionar YouTube, obter Video ID, verificar timeline em cache para o mesmo áudio/letra/versões; caso ausente ou inválida, preparar antecipadamente. O botão Preparar não pode fingir que concluiu se análise ainda está pendente. Ao tocar, associar timeline ao mesmo vídeo e à mesma gravação.
- Pedidos: ingerir pedido do formulário público; resolver título/artista/link; confirmar versão; reutilizar biblioteca apenas se identidade corresponder; preparar via o mesmo pipeline; estados mínimos: recebido, identificado, letra localizada, em preparação, validado, precisa revisão, pronto para reprodução, erro/cancelado. Pedido sem link ou identificação ambígua não deve ser anunciado como sincronizado.

### Tecnologias — distinguir integrado, pesquisado e pendente
Integradas/documentadas no fluxo atual:
- Whisper.NET/Whisper (ASR).
- WhisperX / forced alignment no caminho já existente.
- WordCueAligner e timeline de palavras.
- Guardas para timestamps inválidos, omissões sem timestamps inventados, normalização textual e ordem temporal.
- NeedsReview deve continuar obrigatório nos casos não validados.
- Run #3037 acrescentou separação de fixtures baseline e sectioned, não motor novo.

Pesquisa/candidatos já documentados, ainda sem declarar integração:
- mVocalToolkit e alternativas SOFA, HuBERTFA, TIFA, MCFL e mRefiner.
- Montreal Forced Aligner (MFA) e modelos/dicionários brasileiros, exigindo benchmark com canto PT-BR.
- turbo-lyrics / CTC forced alignment, sujeito a teste em canto e auditoria de licenças.
- Demucs para separação vocal; librosa para análise de onset/estrutura; whisper.cpp como alternativa local/CPU; Basic Pitch para tarefas de pitch quando fizer sentido.
- stable-ts somente baseline congelado; não adotar como motor atualizável sem justificativa.
- whisper-timestamped AGPL-3: não incorporar sem avaliação de compatibilidade de licença.
- Qualquer licença de modelo/pesos/dados deve ser verificada separadamente da licença do código.

### Arquitetura de integração
- Criar/validar interface comum `IAlignmentEngine` e adaptadores isolados, com manifesto por engine/modelo: versão imutável, origem oficial, hash, licença SPDX, idiomas, capacidades, hardware mínimo, dependências e parâmetros.
- Um orquestrador roteia a tarefa; não fazer média cega de timestamps. Comparar cobertura, fonemas/fronteiras, drift, repetições, onsets e divergência. Consenso apenas após limiares pré-registrados e calibrados; desacordo => NeedsReview.
- Preservar proveniência de cada cue: engine/modelo, versão, input hash, parâmetros, timestamp, método e status de revisão.
- Diferenciar ASR (reconhecimento) de forced alignment (alinhamento de texto conhecido); não tratar cobertura lexical/similaridade textual como confiança acústica.
- Não assumir que modelo de fala funciona igualmente para canto. Avaliar PT-BR cantado, melismas, backing vocals, vibrato, reverberação, refrões repetidos e diferentes estilos/andamentos.
- Não integrar tecnologias candidatas apenas por novidade; comparar no mesmo corpus e hardware-alvo, com revisão de licença e custos de distribuição.

### Online/offline e compatibilidade de equipamento
- Objetivo do usuário: IA híbrida utilizável com internet e sem internet, com recursos locais quando os modelos/runtime estiverem instalados; recursos remotos somente quando houver conexão e integração válida.
- Offline não significa disponibilidade automática de todos os modelos, nem geração de vídeo em qualquer PC. Detectar CPU, instruções suportadas, RAM, GPU/VRAM, espaço livre, drivers, runtime e compatibilidade.
- Para sincronismo, baixar previamente engines/modelos necessários e manter versão utilizável offline; cache seguro e atualizável.
- Online: pesquisa e recursos externos autorizados; sincronismo pode usar recursos online apenas se configurados e consentidos. Não tornar serviços pagos ou API paga obrigatórios.
- Gerenciador de IA: canais Stable/Beta/Experimental; verificar atualizações; consentimento antes de downloads grandes; SHA-256/assinatura quando disponíveis; staging, smoke-test, instalação atômica, rollback e preservação da versão anterior.
- IA visual isolada do motor musical: atualizar ComfyUI/modelos de imagem/vídeo não pode alterar Whisper/WhisperX ou a timeline musical.

### Assistente IA — estado e metas sem falsa promessa
Estado registrado: Biblioteca offline e pesquisa WebView2 presentes. Geração de imagem/vídeo gerenciada e runtime visual não estavam comprovados no último inventário.
Meta:
- Chat contextual com histórico, memória de trabalho controlável, respostas fundamentadas e sinalização de incerteza.
- Pesquisa online com fontes e modo offline com modelo local previamente instalado.
- Geração local de imagem/vídeo apenas quando runtime, modelo, licença e hardware estiverem instalados/validados.
- Workflows JSON com Importar/Exportar por interface, sem exigir PowerShell ou edição manual.
- Fila, progresso, cancelar, retomar, histórico, armazenamento, logs, reparo e ajuda.
- Não alegar que recurso funciona antes de existir teste ponta a ponta. Precisão não pode ser prometida como absoluta; deve ser medida por benchmark e testes reais.

### Pesquisa técnica — pedido expresso do usuário e limites
- Solicitação do usuário: procurar a solução técnica mais robusta, incluindo alternativas não convencionais, para eliminar falhas recorrentes de sincronismo e IA.
- Executar pesquisa aprofundada em fontes abertas e legais: documentação oficial, repositórios open-source, artigos, benchmarks públicos, issues, papers e APIs públicas autorizadas. Registrar fontes, data, versão, licença do código, pesos, dados e dependências, estado de manutenção, hardware, desempenho e resultados reproduzíveis.
- Não acessar nem utilizar Dark Web/mercados clandestinos, credenciais vazadas, malware, dumps não autorizados, modelos roubados ou conteúdo obtido por quebra de proteção. Esse caminho não é necessário para obter pesquisa técnica avançada e adiciona risco real ao projeto e ao computador.
- Fazer engenharia reversa somente para interoperabilidade legítima em interfaces autorizadas, formatos documentados e código que a licença permita; nunca contornar DRM, autenticação, paywall, licença, rate limit ou endpoint privado.
- Nenhuma ferramenta, ainda que popular ou descrita como “global”, deve ser declarada solução definitiva sem benchmark reproduzível no cenário real do Lyravoxen.

### Gates objetivos para aprovar sincronismo
- Manter pontuação musical oficial em 92/100 até cumprir os gates históricos; run #3037 não acrescenta pontos.
- Três gravações reais autorizadas em PT-BR, com estilos/andamentos distintos e letras exatas.
- Duas anotações humanas independentes por áudio, adjudicação documentada e duas execuções do pipeline com configuração reproduzível.
- Métricas: cobertura, omissões, extras, inserções, substituições, ordem, erro absoluto por palavra e linha (mediana, P95 e máximo), drift por seção/ocorrência, início/fim de palavra, qualidade percebida, CPU/RAM/GPU, duração e estabilidade.
- Registrar os limiares de aprovação antes de avaliar resultados; não ajustar limiar depois para fazer teste passar.
- Validar três entradas: Ao Vivo, Próxima Música e Pedidos; testar carregar, preparar, tocar, pause/resume, seek, troca de vídeo, cache, offline/online, troca de gravação e fallback.
- Aceite físico: Windows 10/11, CPU Intel antiga/sem AVX quando aplicável, playback e projeção Holyrics sincronizados.
- TESTAR REAL só pode ficar habilitado quando build correto, artefatos atuais, testes automatizados, corpus, evidências e instruções estiverem prontos.
- 6 pontos acústicos e 2 pontos de aceite físico continuam pendentes conforme o scorecard existente; não inventar porcentagens ou progresso.

### Lotes propostos para continuidade
S1 auditoria de fluxo e timeline; S2 contratos/adaptadores; S3 harness A/B e comparador; S4 robustez musical (seções, refrões, melismas, backing vocals e drift); B1 Ao Vivo; C1 Próxima Música; E1 Pedidos; O1 online/offline e cache; V1 gerenciador multimídia e runtime visual; T1 avaliação acústica B2 e aceite físico.
Executar em lotes pequenos e verificáveis, preservar o que já passou e espelhar alterações funcionais nas variantes Principal/Equipe. Não marcar lote como concluído só por criar código: registrar testes e evidências.

### Próxima ação exata na retomada
1. Consultar ambas as branches oficiais e localizar o último SHA de código/documentação, comparar com run #3037 e identificar commits posteriores.
2. Ler `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `docs/AI_MULTIMODAL_AND_SYNC_QUALITY_ROADMAP.md`, `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`, `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md` e este comando, verificando existência antes de assumir paths.
3. Inspecionar implementação real de Ao Vivo, Próxima Música e Pedidos; mapear funções, serviços, estados e dependências. Não partir direto para novo motor.
4. Mapear os pontos de extensão para adaptadores e montar harness comparativo sem substituir a engine atual.
5. Priorizar S1/S2 e testes de fluxo compartilhado. Depois implementar os três caminhos pelo pipeline comum.
6. Confirmar compilação e testes em cada branch e atualizar cronologia, estado atual, scorecard e este comando com SHA/run reais.
