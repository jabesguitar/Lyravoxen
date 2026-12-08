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


## RETOMADA 2026-12-08 — build #2933 e plano mestre
- Branch de trabalho Equipe: `feature/ai-sync-equipe-right`; HEAD auditado antes da correção: `e1835bb8fb1c18894235029e56df24ae80e4de40`.
- Build #2933/run `47986997002` falhou no commit `d8db7e50b9e0bfa1cfc6695200423490116c78eb`. Cloud-worker-tests SUCCESS; build FAILURE em CS0104 por conflito System.Drawing/System.Windows.Media e WPF/Windows Forms no `MainWindow.AiStudioWorkspace.cs` linhas 27–138.
- Correção aplicada na branch Equipe: aliases explícitos WPF no commit `ee950f379231af9c01bbb954b03b3dc69845f7b3`. CI neste novo SHA ainda precisa ser confirmada. Não declarar sucesso antes de run terminal exato.
- Nova especificação consolidada: `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md`; contém arquitetura única de música, fluxo de 1s, integração Ao Vivo/Próxima Música/Pedidos/Biblioteca, multimídia, catálogo de upgrades e lotes A0–I8.
- Tecnologias confirmadas em fontes primárias nesta auditoria: mVocalToolkit lista WhisperX, SOFA, HubertFA, TIFA, mRefiner, jobs/API e catálogo; Qwen3-ASR declara Portuguese e singing/music; Qwen ForcedAligner descrito como speech; turbo-lyrics usa CTC e vocal stems; ComfyUI GPL-3.0 e recomenda Desktop para usuário normal; Wan2.2 Apache-2.0; LongCat-Video MIT; TUF protege atualizações por metadata e hashes.
- Snapshot visual em `docs/AI_STUDIO_PREVIEW_SPEC.md`; a imagem é conceitual, não screenshot real. A captura antiga original não foi recuperada como arquivo verificável.
- Prioridade imediata: confirmar CI de `ee950f3`; corrigir o próximo erro real; auditar e ligar o motor existente aos quatro entry points sem construir engines duplicadas. Não tocar em main/Android/DeX nem alterar layout global.
- Progresso musical permanece 92/100, sem evidência acústica real ou aceite físico adicional. IA multimídia permanece sem score de conclusão.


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


## Ciclo de retomada após #2950 — lotes J0–J11

### Último checkpoint conhecido (não presumir que ainda seja HEAD)
- Equipe branch `feature/ai-sync-equipe-right`.
- Commit `1ef138fb87edc9ffb5975865c69ba8d89b19437a`; Windows build #2950, run `47998947125`, SUCCESS.
- Artefatos Equipe Windows x64 `16140602747`, Portable `16140327309`, Installer `16140756030`.
- Conferir sempre a última compilação nova informada pelo usuário e localizar a execução real mais recente nas duas branches oficiais antes de editar.

### Instrução de execução obrigatória
Continue do estado real do GitHub, sem recomeçar e sem descartar nenhuma implementação. Leia AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md, docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md, docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md, docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md, docs/AI_STUDIO_PREVIEW_SPEC.md, docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md, docs/WINDOWS_LAYOUT_RELEASE_POLICY.md e este comando. Consulte todos os lotes A–I e J0–J11, identifique concluído/em progresso/pendente por evidência. Descubra a última compilação de Principal e Equipe e verifique SHA, jobs, logs e quatro artefatos padrão.

Execute ações em loops FINITOS, idempotentes e limitados, com timeout/cancelamento, no máximo 2 retries somente para falhas transitórias, detecção do SHA antes de qualquer write e commits sequenciais por branch. Audite várias áreas read-only em paralelo; nunca faça pushes paralelos na mesma branch. Pare diante de CI ativa, falha não diagnosticada, necessidade de mídia/anotação física, consentimento para downloads grandes ou fim do limite da sessão; grave checkpoint e comando.

Preservar absolutamente os layouts: Principal à esquerda e Equipe à direita. Não alterar XAML/identidade/geometria nem recurso funcional que já opere corretamente, salvo mudança explícita ou bug reproduzível com teste. Não tocar main, não mesclar, não misturar Android/APK/DeX/PhoneBox/ArteMica/quizzes.

Toda funcionalidade Windows deve ser avaliada/portada às duas variantes e ao Controle Remoto. Toda mudança deve ser descrita em Ajuda/F1 e na Ajuda do Controle Remoto; Help coverage, testes da página remota, paridade e CI são gates. Mudança apenas documental não dispara o Windows build pois o workflow ignora *.md. Nunca afirmar recurso/teste/build não comprovado.

Prioridade:
1. Fechar J0 (CI/artefatos Principal e Equipe).
2. J1 validar separação lexical, score acústico bruto e confiança acústica calibrada em todo o pipeline.
3. J2 validar catálogo dinâmico mVocalToolkit e modelos/licenças.
4. J3 comparativo em modo sombra (WhisperX, mVocalToolkit e turbo-lyrics quando disponível), NeedsReview sempre em dúvida.
5. J4 relógio da mídia, timeline e prévia visual default 1000 ms sem antecipar áudio.
6. J5 um orquestrador e os quatro fluxos (Ao Vivo, Próxima Música, Pedidos, Biblioteca).
7. J6 Controle Remoto + Ajuda junto de cada recurso.
8. J7 evidência acústica real in-app; não aumentar 92/100 até os critérios reais.
9. J8 upgrade seguro e rollback; J9 multimídia; J10 quatro artefatos; J11 registro final e novo comando.

Ao atingir o limite desta conversa, não aguarde nem prometa trabalho futuro: registre o último SHA, lotes concluídos, falhas e próxima ação. Quando o usuário enviar a última compilação na conversa seguinte, repita a consulta dinâmica do GitHub e continue automaticamente do novo HEAD.


## Arquivos por variante e auditoria da Principal
- O plano mestre `docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md` foi confirmado na Equipe; sua ausência na Principal deve ser tratada como lacuna específica da variante, não como inexistência geral. Ler histórico existente da Principal antes de criar/portar o plano.
- Estado Principal após checkpoint #2950: HEAD `27cc39e828ddf45bfb97270053e9d8a3314cec9a`; Windows build #2951 / run `48000109735` em andamento (cloud-worker-tests); workflow Windows CPU compatibility run `48000109646` em andamento. Nenhum artefato no momento desta auditoria.
- Não fazer push/re-run enquanto esses trabalhos estiverem ativos; workflow Windows tem cancel-in-progress por branch.
- Equipe: #2950/run `47998947125` SUCCESS no SHA `1ef138fb87edc9ffb5975865c69ba8d89b19437a`, três artefatos Equipe listados anteriormente. Documentos J0–J11 registrados em plano mestre, retomada e memória desta variante.


## Regra permanente atualizada — continuidade sem comando no chat
O usuário não quer mais receber comando de retomada no chat. O próximo início será a mensagem com a última compilação; o agente deverá localizar o run e os parâmetros no GitHub, recuperar as duas variantes e continuar automaticamente. Manter este arquivo e os registros de retomada atualizados. Não solicitar copiar/colar comandos nem gerar comando ao final da conversa.
