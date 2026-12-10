## 10/12/2026 — nova falha Vagalume e correção isolada #3475

- CI #3473 / run 48473025686 (SHA a4b85958ea36c483b96050f0ea6fbda7c3f81a38): cloud-worker-tests SUCCESS; Windows build FAILURE em TimelineTests, assertion `vagalume: aceita versão ao vivo do mesmo nome` (Program.cs:998).
- CI #3474 / run 48473048191 (SHA d631ea0904f9d951e88b083edc4c648f2e0fdd03): mesmo resultado e mesma assertion. Os testes novos de Acústico/texto extra ainda não foram alcançados porque o teste Ao Vivo falha primeiro.
- Causa localizada no parser: a regra compartilhada `LyricsPreviewService.NameMatch` não está se comportando conforme o contrato do Vagalume neste caso. Não considerar a tentativa anterior validada.
- Correção seguinte enviada em `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`: parser Vagalume compara título normalizado exato ou sufixo de edição conhecido completo por lista explícita; rejeita qualquer outro complemento. Não altera os demais componentes.
- CI #3475 / run 48474815296 para SHA 05e7f3f está QUEUED na última consulta. Aguardar resultado terminal; não enviar outro código até ler os logs do #3475.
- Fila 14K.3A-3q/3r/3s/3t/14K.4 permanece conforme docs/14K_BATCH_QUEUE_2026-12-10.md. O lote 3q não está concluído até a associação/abstenção e a pipeline inteira passarem. 14K.4 exige gravações autorizadas e ground truth humano.
- IA geral somente online; motor musical preserva caminhos local/offline/online. Sem alteração de main, merge, Android/APK/DeX ou layouts. Score oficial 92/100; sincronismo acústico real NÃO MEDIDO.
- Automação noturna criada: verificações recorrentes de hora em hora, 12 execuções programadas a partir de 19:00 America/Maceio. Ela retoma o prompt da fila e pode avançar apenas enquanto os gates e permissões permitirem; não é execução contínua ininterrupta e não garante compilação aprovada.

## 10/12/2026 — correção Vagalume e próxima fila 14K

- Diagnóstico confirmado: #3472 falhou somente em `Test cue timeline`, assertion de versão Ao Vivo; `cloud-worker-tests` SUCCESS e Build/asset validation passaram. Artefatos finais não foram publicados porque os passos seguintes foram skipped.
- Commit `a4b85958ea36c483b96050f0ea6fbda7c3f81a38`: Vagalume reutiliza `LyricsPreviewService.NameMatch` para reconhecer sufixos de edição sem duplicar normalização.
- Commit `d631ea0904f9d951e88b083edc4c648f2e0fdd03`: testes adicionais para Acústico e rejeição de texto extra; casos anteriores de Ao Vivo e nome não relacionado foram mantidos.
- Documentação de continuidade atualizada em commits `dd6b9810c1161d43de6b953a056d1f3e2bb63fdc` (retomada) e `942d041b894fece3ce91edb7335e39ce6c5639cb` (memória).
- Sequência solicitada: completar 14K.3A-3q; depois 3r (gates de mapeamento/evidência); 3s (identidade/metadados Próxima Música); 3t (inventário WhisperX); 14K.4 (gravações autorizadas e anotação humana independente). Respeitar CI terminal e dependências; não afirmar execução em cadeia após o fim da sessão.
- Decisão do usuário: IA geral somente online; motor de sincronismo preserva online/local/offline; nenhuma remoção de componentes compartilhados sem auditoria. Botão de atualização tecnológica online segue pendente.
- Score 92/100 inalterado; sincronismo acústico real NÃO MEDIDO; 14K.4 bloqueado até corpus autorizado e ground truth humano.

## 10/12/2026 — retomada 14K.3A-3q, falha #3472 e decisão IA geral online

- Entrada fornecida pelo usuário: Windows build #3472 / run 48471806422 / commit 8b9d70365d197576346c2efd08521ded34f08461, branch `feature/ai-sync-batch-13c-current-session-guard`.
- Resultado confirmado via API: `cloud-worker-tests` SUCCESS; job `build` FAILURE. Etapas de Restore, Build, verificação de assets e bundle nativo passaram. O step `Test cue timeline` falhou na assertion `vagalume: aceita versão ao vivo do mesmo nome`, Program.cs linha 998. Portable ZIP, uploads Windows/portable, instalador e verificação de três artifacts foram skipped; run não publicou artifacts.
- Diagnóstico: `VagalumeLyricsService.Parse` usa `Normalize(typedTrack)` e compara `returnedName == requestedName + " " + suffix`; o contrato também pode aceitar sufixos por `LyricsPreviewService.NameMatch`. O diff do commit 8b9d703 adiciona guards do associador vocal→instrumental e não altera Vagalume, mas o run testa HEAD completo e encontra a regressão Vagalume já presente. Não atribuir a falha aos guards 14K.3A-3q sem evidência.
- #3471 / run 48471561838 também terminou FAILURE pela mesma família de assertion Vagalume; não reexecutar cegamente nem marcar 3q como aprovado.
- Escopo corretivo autorizado nesta rodada: somente investigação/correção mínima do contrato Vagalume e regressões diretamente ligadas em `src/Lyravoxen.Desktop/Services/VagalumeLyricsService.cs` e `tests/Lyravoxen.TimelineTests/Program.cs`; preservar a aceitação estrita de sufixos conhecidos e a rejeição de nomes arbitrários. Não editar Próxima Música operacional, UI, player, scheduler, timeline/cues, projeção/Holyrics, engines de sincronismo ou layouts.
- Próxima sequência solicitada: 14K.3A-3q concluir testes de associação/abstenção; 14K.3A-3r fortalecer gates de mapeamento/evidência; 14K.3A-3s proteger identidade/metadados de Próxima Música; 14K.3A-3t avançar inventário tecnológico WhisperX; então 14K.4 com gravações autorizadas e referências humanas. Fazer preflight de arquivos e dependências em cada sublote, agrupar somente itens realmente independentes e esperar CI terminal antes de empilhar commits que afetem o mesmo workflow/branch.
- 14K.4 continua bloqueado até corpus autorizado (par vocal/instrumental), letra exata, hashes/proveniência e ground truth humano independente; não inventar ou enviar mídia protegida ao GitHub. Métricas acústicas reais NÃO MEDIDAS. Score oficial permanece 92/100.
- Decisão expressa do usuário: a aba IA geral será somente online; não exigir instalação offline de modelos/LLMs para chat/imagem/vídeo dessa aba. A decisão não muda o sincronismo musical, que preserva rotas locais/offline e online úteis. Não remover dependências/runtime/cache/modelos compartilhados sem auditoria de consumidores e prova de exclusividade da IA geral. O botão de atualização tecnológica online, com fonte oficial, versão, integridade/licença, staging e rollback, segue solicitado e ainda não implementado.
- Economia de engenharia: retirada do requisito offline é restrita à IA geral e simplifica distribuição/configuração/testes dessa aba; não há percentual medido. O ganho exato depende de inventariar dependências compartilhadas e não deve ser estimado por suposição.
- Proteções de continuidade: sem escrever em `main`, sem merge, sem Android/APK/DeX, sem troca/mistura de layouts Principal/Equipe. O usuário pediu avanço máximo seguro dos lotes; política de autonomia registra que fila automática persistente ainda não está ativada. Não afirmar que lotes executam em cadeia depois do fim desta sessão. Próxima ação deve ocorrer nesta branch com verificação de HEAD/CI e revisão do diff.

## DECISÃO EXPLÍCITA DO USUÁRIO — IA GERAL SOMENTE ONLINE (10/12/2026)

- **Pedido aprovado pelo usuário:** retirar a exigência de funcionamento offline exclusivamente da aba **IA geral** (chat, geração de imagens/vídeos e recursos próprios dessa aba). A IA geral poderá depender de internet e de serviços/motores online. Não exigir instalação local de LLMs/pesos para essa aba.
- **Não se aplica ao sincronismo musical:** o motor de sincronização permanece independente e deve funcionar pelo conjunto mais amplo de caminhos tecnicamente viáveis (online e local/offline quando suportado), para áudio com voz e playback instrumental. Não remover WhisperX, Qwen3-ASR, separação vocal, aligners, caches, runtimes, referências ou capacidades offline do motor de sincronização por causa desta decisão.
- **Atualização solicitada:** botão na IA geral, por exemplo “Verificar e atualizar tecnologias”. Ao clicar, consultar manifesto/release oficial versionado; exibir componentes e versões disponíveis; validar origem, assinatura quando disponível, SHA-256, licença, compatibilidade e dependências; baixar para staging, validar e aplicar de forma transacional com rollback. Não executar código remoto arbitrário nem atualizar silenciosamente. O botão e o updater ainda precisam ser implementados e testados; esta decisão não significa que já existam.
- **Limites:** internet é necessária para usar a IA geral e para consultar/baixar atualizações. Falha de conexão deve informar indisponibilidade sem corromper histórico/configuração. Preservar conversas, arquivos e dados do usuário. Não desinstalar runtimes/modelos existentes nesta etapa; primeiro auditar consumidores e remover apenas dependências exclusivas da IA geral em lote próprio, sem tocar no sync.
- **Proteções:** não alterar layout Principal/Equipe, player, Ao Vivo, Próxima Música, Pedidos, Biblioteca, sincronismo manual/fallback, scheduler, cues, projeção/Holyrics, Android/APK/DeX ou main. Não misturar IA geral com o motor de sincronização.
- **Registro de processo:** esta decisão foi documentada após a correção de teste Vagalume enviada no commit 5cc9447b718658ce6ec410bedaa4c96683075472; a sequência não observou a exigência documental prévia de AGENTS.md, então este registro passa a ser o checkpoint formal antes do próximo lote funcional.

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


## 10/12/2026 — 14K.3A-3c enviado; CI #3407 em fila

- Checkpoint de entrada: CI #3406 / run 48439039712 / commit 64bfc0918e1efc1ca15f650c853ec254af2c1780 COMPLETED/SUCCESS nos jobs `cloud-worker-tests` e `build`. TimelineTests, build Windows e verificação dos três artefatos passaram. Essa CI não executou teste acústico real.
- O sublote 14K.3A-3c foi enviado no commit `a61efa3cdd6f55e48e0290db9bef9446e0cc4803`. Diff restrito ao arquivo `tests/Lyravoxen.TimelineTests/SingingAlignmentEvaluationOrchestratorTests.cs`.
- Novos casos: consentimento não verificado (`manifest_consent_not_verified`); uso diferente de `synchronization-evaluation` (`manifest_requested_use_not_permitted`); gravações duplicadas com linhagem conflitante (`manifest_recording_lineage_missing`); revisão de sessão obsoleta (`session_binding_stale_or_mismatched`). Todos exigem rejeição e invariantes CandidateOnly=true / PublishedToScheduler=false / CanProject=false.
- Revisão do diff feita; serviço de produção, engines, runtime, worker, player, scheduler, WordCue, projeção, sincronismo manual/fallback, UI/layouts e Android não foram alterados.
- CI #3407 / run 48440178445 para SHA `a61efa3cdd6f55e48e0290db9bef9446e0cc4803`: QUEUED. Não declarar 14K.3A-3c concluído até conclusão de `cloud-worker-tests` e `build`, incluindo TimelineTests e artefatos.
- Próximo lote pré-planejado após CI #3407 SUCCESS: 14K.3A-3d, ampliar testes de cancelamento durante uma dependência em execução e validação de receipt CandidateReady sem ground truth, mantendo candidate-only. Se a CI falhar, diagnosticar logs e corrigir somente a causa demonstrada antes de continuar.
- 14K.4 permanece bloqueado até existir par WAV vocal/instrumental autorizado e independente, letra PT-BR exata/revisão, mapa humano auditado, ground truth humano independente e engine/runtime/worker atestado no ambiente local. Não enviar mídia ao GitHub.
- Métricas acústicas: NÃO MEDIDAS. Score oficial permanece 92/100; não alterar com base em testes sintéticos ou build.
- Branch permitida: `feature/ai-sync-batch-13c-current-session-guard`. Sem `main`, merge, Android/APK/DeX ou alterações nas branches Principal/Equipe.
