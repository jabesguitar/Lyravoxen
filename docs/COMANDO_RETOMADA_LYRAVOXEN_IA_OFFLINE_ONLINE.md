# COMANDO DE RETOMADA — LYRAVOXEN IA HÍBRIDA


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


## Retomada 08/12/2026 — estado e prioridades
- Baseline builds: Principal 3110863 / run 48145440053 SUCCESS; Equipe ed905ed / run 48145451166 SUCCESS.
- SYNC-S1: identidade de seção/ocorrência adicionada ao LyricOccurrenceIndexer; a primeira CI revelou falha real do parser de cabeçalhos e o parser foi corrigido. Ver SHAs e situação exata em RETOMADA_ATUAL.md.
- Não declarar validação final até build Windows completo no SHA atual de cada branch. Equipe run #3025 estava em build Windows; Principal precisa CI para HEAD 258e111.
- Próximo lote: propagar SectionLabel até o resultado de alinhamento e cobrir refrões repetidos em teste de parser end-to-end.
- Em seguida: smoke test de inferência real do chat local Qwen3, incluindo histórico e execução sem internet após instalação; depois Qwen3-ASR/ForcedAligner e orquestração com mVocalToolkit/Turbo-Lyrics.
- Não alterar main, não fazer merge, não misturar variantes nem alterar geometria. Score musical permanece 92/100 até evidência acústica PT-BR e aceite físico Windows/Holyrics.


## Retomada 08/12/2026 — duas variantes com chat local real
- Principal #3030 / run 48154056945 / SUCCESS: inferência real Qwen3 0.6B, hashes de runtime/modelo confirmados, resposta LYRAVOXEN_LOCAL_OK e histórico recuperado.
- Equipe #3032 / run 48154776947 / SUCCESS: mesmo teste real aprovado e artefatos Windows/portable/installer gerados.
- Turbo-Lyrics Windows CPU model-load SUCCESS nas duas variantes: runs 48152625495 e 48152679925.
- Principal #3033 executa agora o teste de chat com saída externa bloqueada. Repetir na Equipe após a CI da Principal.
- Próximo lote SYNC-S3: propagar identidade de ocorrência até WordCue e comparar por WordIndex/SectionIndex para impedir deslocamento de refrões repetidos; LCS somente como fallback legado; NeedsReview permanece ativo.
- Score musical permanece 92/100 até benchmark acústico PT-BR e aceite físico Windows/Holyrics.


## Correção de retomada — SYNC-S3 e firewall offline
- Completar propagação do contrato existente SectionId/OccurrenceId/Layer na Equipe e portar para Principal.
- LyricOccurrenceIndexer gera IDs estáveis; parsers Turbo/mVocal propagam; comparator usa SectionId+OccurrenceId+Layer+token; router preserva os campos.
- Teste J23: primeira ocorrência repetida ausente, segunda corretamente pareada; Layer divergente rejeitado.
- Principal #3033 falhou apenas na notação de RemoteAddress; #3034 valida CIDR. Repetir na Equipe após aprovação.
- Não marcar operação offline estrita como concluída antes do firewall test passar.
- Score musical permanece 92/100.


## Retomada 08/12/2026 — offline e SYNC-S3
- Principal #3035 / run 48157631054 SUCCESS: bloqueio de saída externa para llama-server.exe/dotnet.exe/pwsh.exe, probe externo bloqueado e inferência local Qwen3 aprovada (LYRAVOXEN_LOCAL_OK).
- Artefatos Principal: Windows 16213847209; portable 16214642850; installer 16213772354.
- Equipe ainda precisa repetir o teste offline estrito.
- SYNC-S3 está em validação na Principal: commit 167307eb, Windows build #3036 e Turbo-Lyrics CPU #26 em andamento. Replicar na Equipe após aprovação.
- Contrato: SectionId/OccurrenceId/Layer; parser mapping por referência; comparator por ocorrência; shadow router preserva campos; NeedsReview permanece obrigatório.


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

 
## Rodada 10/12/2026 — retomada após Windows build #3477
- Entrada: build #3477 / run 48487725881 / commit eacc6f3, correção somente de fixture Vagalume. Não é evidência de sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (run #3347 / 48364368282 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (run #3346 / 48364357971 SUCCESS).
- Estado preservado: N8.3 worker Qwen3-ASR scaffold; N9.1 planner/executor; N9.2 shadow coordinator; N9.3 base benchmark. Não reiniciar.
- Ordem do checkpoint mais recente: N8.4 lock transitivo/hashes/trust manifest; N9.3a regressões WER/CER e erro temporal não-zero; N8.5 harness Windows CPU; N10 holdout/calibração; N8.6/N8.7 bloqueados por licença.
- N8.4 permanece BLOQUEADO: requirements-bootstrap.txt fixa apenas qwen-asr==0.0.6; não há requirements.lock nem hashes transitivos por wheel/plataforma. Não inventar hashes e não habilitar Qwen3-ASR para produção.
- N9.3a acrescenta fixtures sintéticas exclusivamente para provar cálculo/semântica de benchmark; não representam gravação musical nem corpus autorizado. RequiresHumanReview continua obrigatório.
- Testes do manifesto usam arquivos temporários sintéticos apenas para verificar contrato de SHA-256, separação áudio/letra, caminho, idioma e referências de consentimento/direitos. Não declarar corpus PT-BR validado.
- Não alterar engine ativa, WordCue/timeline/projeção de runtime, XAML, player, sync manual/fallback, layouts, main ou Android/APK.
- Score acústico oficial permanece 92/100; teste físico e corpus real autorizado seguem pendentes.

 
## N8.5 — harness de execução do cliente Qwen3-ASR (10/12/2026)
- Adicionado harness controlado de processo para o cliente Qwen3AsrWorkerClient: sucesso JSON vinculado ao SHA de áudio, erro JSON, exit code falho, timeout, cancelamento e digest do manifesto inválido.
- O harness executa o próprio binário de teste em modo worker controlado, sem shell, sem Python, sem pacote Qwen instalado e sem baixar ou carregar pesos. Essa camada valida apenas o contrato de processo/JSON/timeout/cancelamento.
- NÃO é smoke de inferência Qwen3-ASR; não prova instalação, execução CPU, desempenho ou precisão em canto PT-BR.
- Smoke real permanece bloqueado até lock transitivo/hashes (N8.4), manifesto confiável com arquivos reais, e gravação cantada PT-BR autorizada.
- N8.6/N8.7 seguem bloqueados pela licença dos pesos/separador vocal.
- N10 holdout independente e avaliador externo confiável continua pré-condição de promoção.
- Score acústico 92/100, sem alteração.


## Correção N8.5 harness após Actions #3480 (10/12/2026)
- O primeiro ensaio #3480 alcançou e aprovou testes N9.3a, mas falhou na primeira chamada RunAsync porque não encaminhava o argumento de worker-success para o processo filho. O binário iniciou o fluxo normal e o timeout atuou como proteção.
- Corrigida a chamada para encaminhar explicitamente `--offline-test-qwen-worker-success`; removido bloco morto que não afirmava nada.
- Próxima CI deve verificar JSON válido, JSON inválido, exit code 2, timeout, cancelamento e digest malformado.
- Contrato de processo apenas: não prova inferência Qwen, CPU/RAM, nem qualidade de canto.


## Correção N8.5 — respeitar a API pública do cliente (10/12/2026)
- Run #3481 expôs que Qwen3AsrWorkerClient.RunAsync não aceita argumento customizado; apenas EngineExecutorContract recebe arguments. Corrigido o desenho do harness para não injetar assinatura inexistente.
- O harness agora valida saída JSON malformada usando ParseOutput no retorno controlado do processo, exit code falho, timeout e cancelamento no EngineExecutorContract; valida digest inválido e worker ausente diretamente pela API pública RunAsync, antes do launch.
- Nenhum teste afirma que os bytes/worker sintético fazem ASR; os testes permanecem limitados a processo, validação, timeout e cancelamento.


## Estado consolidado da rodada — 10/12/2026 (atualizado após #3479 e #3482)

### Commits enviados
- Equipe N9.3a: `f99e166c2ba735727ad4cd157c85622a91f92870` — benchmark lexical/temporal ligado ao projeto de testes isolado.
- Principal N9.3a: `f84f3daf05f56e5613a1ab357341529f0b83704a` — portagem seletiva, layout independente preservado.
- Equipe N8.5 tentativa inicial: `22082ac3dc404630085719731f04621a57ea6b08` — #3480 falhou por timeout no subcomando fixture.
- Equipe N8.5 tentativa 2: `945f72c9c3850bf59a6af5279d3ea00d1c944be0` — #3481 falhou por argumento inexistente na API pública RunAsync.
- Equipe N8.5 correção atual: `e9ceefe27088386869838e4cc39857d821ff2338` — respeita API pública; ParseOutput recebe JSON controlado; timeout/cancelamento ficam no EngineExecutorContract. Run #3482 já passou cloud-worker-tests e está em build Windows.

### CI e artifacts
- Principal #3479 / run `48575250966` / SHA `f84f3daf05f56e5613a1ab357341529f0b83704a`: **COMPLETED / SUCCESS**. Cloud Worker e build Windows passaram, incluindo testes transacionais, Qwen Chat offline, Restore, build nativo, assets, Test cue timeline, installer e verificação dos três artifacts.
  - Windows x64 artifact `16420660387`, 88,192,105 bytes, SHA-256 `842052da0392bfc5583ee881f983baa42b96da2302d61d5ddb773ebbb271c7a4`.
  - Portable ZIP artifact `16418848185`, 88,189,970 bytes, SHA-256 `777908eceb7b7cfa023ce96326c9f2c83dbc08945328e6b38d3f8940d7f79b99`.
  - Installer artifact `16420655503`, 62,670,950 bytes, SHA-256 `a4d67ecd641ad528892d77a12ea0e3da7933e0dda6d4ec2b205a34675db151fc`.
- Equipe #3482 / run `48576546399` / SHA `e9ceefe27088386869838e4cc39857d821ff2338`: cloud-worker-tests **SUCCESS**; job Windows build **IN_PROGRESS** na última verificação. Sem artifacts ainda.
- Equipe #3478 foi CANCELLED por `cancel-in-progress` ao enviar outra revisão; #3480 e #3481 foram FAILURE diagnosticadas. Não contar como sucesso.

### Lotes e interpretação dos testes
- N9.3a: código implementado nas duas variantes. Logs #3480 mostraram aprovação de substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero e `null` versus zero; build #3479 validou o lado Principal em run terminal SUCCESS. Equipe aguarda build Windows #3482. Fixtures são sintéticas e não demonstram precisão em música.
- N8.5: harness de processo em validação na Equipe; #3482 precisa concluir build Windows e teste OfflineTests para considerar aprovado. Harness é apenas contrato de processo/JSON/timeout/cancelamento — não carrega Qwen, não faz inferência ASR e não mede canto.
- N8.4: BLOQUEADO até lock Python transitivo, hashes por wheel/plataforma e trust manifest real. Não inventar hashes.
- N10: BLOQUEADO até corpus cantado PT-BR autorizado, anotações independentes/adjudicação e avaliador confiável.
- N8.6/N8.7: BLOQUEADOS por licença dos pesos exatos de separação vocal.

### Restrições preservadas e próxima ação
- Nenhuma alteração em `main`, nenhum merge, nenhuma alteração em Android/APK, XAML/layout, player, projeção, cues/timeline ativa, sync manual ou fallback.
- Após término do #3482, portar seletivamente N8.5 para Principal, atualizar docs das duas variantes e executar CI própria da Principal.
- Depois dos gates N8, retomar os lotes musicais 04.1b/04.2: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento de cover/referência vocal para instrumental. Não integrar ao scheduler/projeção antes da evidência.
- Score acústico permanece **92/100**. Faltam corpus real autorizado, inferência cantada efetiva, holdout e ensaios físicos Intel i5/Xeon/Holyrics.


## Checkpoint final da rodada — Equipe (10/12/2026)
- Commit de código N9.3a: f99e166c2ba735727ad4cd157c85622a91f92870. Portagem N9.3a também validada na Principal pelo run #3479.
- N8.5 harness de processo: commit e9ceefe27088386869838e4cc39857d821ff2338, run #3482 / 48576546399 **COMPLETED / SUCCESS** nos jobs cloud-worker-tests e build Windows. A suíte OfflineTests, build, cue timeline, installer e verificação dos 3 artifacts terminaram com sucesso.
- Artefatos Equipe: Windows x64 ID 16420646579 (88,231,448 bytes; sha256 e5bd0c2097a5a6d749709a2485f898965913cd73cd977acda562e208d9cf1550); portable ID 16419997359 (88,229,623 bytes; sha256 f65cdceccdb64f299e3adbc181344d9c326b5d81a23fcaab62544ce134d6d3f2); installer ID 16418279637 (62,696,922 bytes; sha256 c8f3ce4f9e42754b5cba8ee9365ceb1fc349e01251ae99e3db655603ccaac16c).
- N8.5 aqui é somente harness de processo/JSON, timeout, cancelamento e validação prévia. Não instala/carrega Qwen, não faz inferência musical e não mede qualidade de canto.
- N8.4 permanece BLOCKED por ausência de lock transitivo/hash verificável de wheels e trust manifest completo; N10 por falta de corpus cantado autorizado/avaliador independente; N8.6/N8.7 por licença dos pesos exatos de separação.
- N9.3a usa fixtures sintéticas para testar a matemática WER/CER/temporal. Isso não representa acurácia acústica. Score permanece 92/100; ensaios reais i5/Xeon/Holyrics continuam pendentes.
- Preservados main, sem merge, Android/APK, UI/layout/XAML, player, cues runtime, projeção, sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** em Cloud Worker e Windows build. A suíte OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e validação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ZIP ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- Equipe N8.5 e N9.3a: run #3482 / `48576546399` **COMPLETED / SUCCESS**, com Cloud Worker, Windows build, Test cue timeline, installer e verificação dos 3 artifacts aprovados.
- Principal N9.3a: run #3479 / `48575250966` **COMPLETED / SUCCESS**. Resultado e artifacts também permanecem verificados.
- N9.3a está validado em ambos os branches. N8.5 está validado em ambos os branches, limitado ao harness de processo/JSON, timeout, cancelamento, validação de digest e caminhos. Não existe ainda smoke real Qwen3-ASR cantado.
- Falhas intermediárias não apagadas do histórico: Equipe #3478 CANCELLED por cancel-in-progress; #3480 e #3481 falhas de harness diagnosticadas/corrigidas. Principal #3483/#3484/#3485 falhas de contrato/asserção/fonte, corrigidas antes do #3486 verde.
- N8.4 permanece BLOCKED por lock Python transitivo/hash e trust manifest; N10 por corpus cantado PT-BR autorizado e avaliador independente; N8.6/N8.7 pelo licensing dos pesos de separação vocal.
- Score acústico oficial segue **92/100**. Fixtures sintéticas, CI e sucesso de compilação não são prova de sincronismo musical real. Pendente: benchmark cantado autorizado, ensaio físico Intel i5/Xeon, playback instrumental e aceitação Holyrics.
- Escopo preservado: sem main, merge, Android/APK, mudanças de UI/XAML/layout, player, projeção, cues/timeline ativos, sync manual ou fallback.
- Próxima etapa de engenharia: retomar 04.1b/04.2 em Equipe, com negativos difíceis, ranking top-1/top-2, margem e abstenção, depois mapeamento de referência vocal para playback instrumental. Manter somente descoberta/diagnóstico até dados reais e gates legais/qualidade passarem.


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

 
## CHECKPOINT DE CONTINUIDADE — CI #3547 E FLAUI

Antes de alterar código, consultar AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e docs/WINDOWS_LAYOUT_RELEASE_POLICY.md.

- Run #3547 / 48633083802, SHA 1f8502b3ed9af041b773af11dc0cac243706c813: cloud-worker-tests SUCCESS; Windows build SUCCESS; FlaUI smoke FAILURE.
- Test cue timeline passou, confirmando o fixture temporal 14.3B no SHA executado.
- Falha isolada no harness FlaUI: GetMainWindow retornou primeiro o splash WPF `Please wait while the application opens`; MainWindow.xaml declara `Lyravoxen | Estúdio de Letras`. Corrigir harness para enumerar janelas top-level e aguardar a janela principal até 60s; não alterar o produto para satisfazer um teste defeituoso sem evidência.
- Encerrar o processo iniciado de modo confiável no finally; evitar deixar processo órfão no runner.
- Primeiro validar Equipe. Depois portar harness/workflow seletivamente para feature/ai-sync-original-left, preservando o layout Principal. Não alterar main, não fazer merge, não misturar variantes e não alterar Android/APK/DeX.
- Playwright do Controle Remoto mobile e Help coverage passaram no run #3547. Isso não substitui teste físico no celular. Manter paridade Windows ↔ Controle Remoto para toda função aplicável e atualizar Ajuda/tutoriais.
- Workflow usa concurrency.cancel-in-progress=true. Não enviar pushes sucessivos de código na mesma branch; consolidar patch, executar CI, aguardar conclusão e ler logs.

 
## CHECKPOINT — CI #3548 E PRÓXIMA CORREÇÃO

- Run #3548 / 48635953552 / SHA 066b1e0c481163cc0ee8b74b53abc1d73a195dd1: cloud-worker-tests SUCCESS, build SUCCESS, FlaUI job FAILURE.
- Build e três artefatos aprovados: Windows x64 16451580597, portable 16451545669, installer 16450529041. Test cue timeline passou. Playwright mobile remote e Help coverage passaram.
- FlaUI falhou antes de iniciar o aplicativo: CS1061 porque `Application.Process` não existe em FlaUI.Core 5.0.0. Usar `HasExited`, `ExitCode`, `Close(killIfCloseFails:false)`, `Kill()` e `GetAllTopLevelWindows(automation)`.
- Polling da janela principal ainda não foi validado; o splash WPF foi observado em #3547, mas a correção não chegou a executar em #3548.
- O projeto PlaybackReferenceMapper.Tests ainda não executa testes do PlaybackReferenceMapper (csproj não o inclui; Program chama apenas Chroma tests) e não está no workflow. Incluir cobertura dedicada antes de considerar 14.3A validado.
- Próximo lote: corrigir FlaUI; adicionar testes mapper + WAV feature extraction; criar job sync-engine-tests paralelo; separar Playwright do job cloud para paralelismo; mudar concurrency group para branch + SHA e não cancelar runs de commits distintos. Consolidar código em um único push e aguardar CI terminal.
- Equipe primeiro; depois portagem seletiva para Original-left. Não alterar main/merge, XAML/layouts, engines estáveis, player/timeline ativa, nem Android/APK/DeX. Toda função aplicável ao celular deve ter paridade no Controle Remoto e Ajuda atualizada.

 
## CHECKPOINT — CI #3550 PASS / CI #3551 AJUSTE NMS

- #3550 / 48637672937 / SHA ba68f5c5bc85100312fb992d387ea359aa7713a6: SUCCESS completo. FlaUI validou janela principal `Lyravoxen | Estúdio de Letras`, habilitada, versão 1.1.0.0. Playwright remoto/form, cloud tests, Windows build e três artefatos passaram.
- #3551 / 48638639957 / SHA 4003b54c3a2e08a2c90e4faa9fb8fa125cb8f167: cloud e Playwright passaram; sync engine falhou nos dois OS no teste de janelas sobrepostas. Threshold 0.75 deixa passar vizinho com overlap ≈0.746 e runner-up ≈0.755; ajustar para 0.74. Shim AudioContentHash deve ser não nulo.
- Os testes de mapper e WAV ainda não rodaram devido à primeira assertion falhar. Após ajuste, executar Ubuntu 24.04 + Windows e só então considerar a suíte 14.3A/B/C aprovada.
- Não tocar main/merge, layouts, player/timeline ativa ou Android/APK/DeX. Paridade remota e Ajuda seguem obrigatórias.

 
## CHECKPOINT — 14.3A/B/C PASSOU EM UBUNTU + WINDOWS

- #3552 / 48639158067 / SHA 48f021316fcc9f21601c482234819504b2667ec0: cloud SUCCESS; sync-engine-tests Ubuntu 24.04 e Windows SUCCESS; Playwright FAILURE no passo de instalação Chromium; build/FlaUI skipped.
- 14.3A mapper: monotonicidade, seção/ocorrência, reentrada de ocorrência e interpolação vocal→playback com extrapolação proibida passaram.
- 14.3B chroma/WAV: subsequência, transposição, janelas sobrepostas agrupadas, duas ocorrências distintas provocam abstenção, silêncio rejeitado, dimensão inválida e WAV PCM sintético com timestamps monotônicos passaram.
- Não é validação acústica real; falta gravação autorizada vocal+instrumental e holdout.
- Playwright falhou porque `--with-deps` tentou atualizar apt e packages.microsoft.com retornou HTTP 403. Retirar `--with-deps`, usar CLI local para `install chromium`, testar launch.
- Próximo: CI completo verde; depois portagem seletiva para Original-left e lotes 14.3D/E. Sem main/merge/Android/APK/DeX; paridade remota e Ajuda mantidas.

 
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
