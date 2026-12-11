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


## Retomada 08/12/2026 — estado após SYNC-S2
- Principal #3030 / run 48154056945 / SHA ecd2dddea32cd561a63c2ac963a445dd5fa892dc: SUCCESS. Chat local Qwen3 gerou LYRAVOXEN_LOCAL_OK com runtime/modelo SHA verificados e histórico recuperado.
- Equipe #3032 / run 48154776947 / SHA f8579665b2c4e6f21c339794c51bdd7729cfcb29: cloud-worker-tests SUCCESS; confirmar conclusão final do build e artefatos.
- Turbo-Lyrics Windows CPU: Principal run 48152625495 SUCCESS; Equipe run 48152679925 SUCCESS.
- Próximo lote SYNC-S3 pré-registrado: adicionar identidade de ocorrência a WordCue; propagar via Turbo-Lyrics/mVocalToolkit; comparação por WordIndex/SectionIndex e teste de omissão de ocorrência repetida. Não promover automaticamente.
- Próximo teste offline: repetir chat com saída externa bloqueada após download e verificação de runtime/modelo.
- Depois: orquestração real dos motores, Qwen3-ASR/ForcedAligner, separação vocal e pacote de atualização offline com rollback.
- Score musical permanece 92/100 até benchmark acústico PT-BR e aceite físico Windows/Holyrics.


## Correção de retomada — SYNC-S3 e firewall offline
- SYNC-S3 deve portar o contrato existente da Equipe: WordCue.SectionId, OccurrenceId e Layer; LyricOccurrenceIndexer gera IDs determinísticos por SectionLabel/SectionIndex; parsers Turbo/mVocal propagam; comparator usa SectionId+OccurrenceId+Layer+token; router copia os campos.
- Teste obrigatório J23: primeira ocorrência repetida ausente, segunda ocorrência ainda pareada corretamente; divergência de Layer rejeitada.
- Não adicionar um segundo esquema concorrente de IDs numéricos a WordCue. WordIndex/OccurrenceNumber continuam no LyricWordOccurrence.
- Run #3033 falhou na sintaxe de RemoteAddress do firewall (não na inferência); #3034 está testando a correção por CIDR.
- Score musical permanece 92/100; operação offline com rede bloqueada ainda não está comprovada.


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


# CHECKPOINT DE RETOMADA — 09/12/2026 — BUILDS #3160/#3161 FECHADAS

## Compilação final comprovada
- Equipe #3160 / run 48208429054 / SHA compilado defa721235c65c1ae3a64e4e9f64f4509e1e2bf5: cloud-worker-tests SUCCESS; build SUCCESS.
- Principal #3161 / run 48208451736 / SHA compilado 84f707730d5a0f7fe551da9efcc48f3d17e87c47: cloud-worker-tests SUCCESS; build SUCCESS.
- Artefatos confirmados via API, 3/3 por variante:
  - Equipe Windows x64 ID 16239368366, 88,207,695 bytes, SHA256 ea2248281e1dd902b4d6b0c75f568b14475c23c95f6f029ce9420a2965213776.
  - Equipe portable ID 16238553456, 88,204,430 bytes, SHA256 d4c7bba339f28f1c5198df1dd7556cda67f07702240d5a1ee9ab2b5d95ac16b7.
  - Equipe installer ID 16239772237, 62,686,075 bytes, SHA256 c62b907e4e7b7a6e9aaf1f04fc5aef81a5020219bfaa5cdd5cbafc9f535c74d4.
  - Principal Windows x64 ID 16240836454, 88,183,545 bytes, SHA256 18da7d6ee2b7fe96aff0abd853a2e7266d179e5ba4889e0bb2fb3aa0bb05c1dc.
  - Principal portable ID 16240425663, 88,182,740 bytes, SHA256 27dbcb67854f735f245f7438306ba3ef80000e4730dbfa85c927039a30554346.
  - Principal installer ID 16239463380, 62,669,515 bytes, SHA256 c5c0c566083cf6d82aeaaab9cebb45f9b177a3b2592adf0a37f98d602351e598.

## Lotes implementados — não repetir
- N8.3: cliente/worker Qwen3-ASR e guardas base existentes; ainda não equivale a smoke real de canto.
- N9.1: planner/executor de recuperação por janelas existente.
- N9.2: AlignmentRecoveryShadowCoordinator em shadow-only, valida SHA de áudio/letra e identidade recording/candidate/engine/model/language/duração; não escreve WordCue nem timeline ativa.
- N9.3 base: benchmark WER/CER, substituições e P95/máximo temporal; ainda faltam casos não-zero de substituição/omissão/inserção e distinção null/zero.
- Packaging: variante dinâmica Principal/Equipe, nome de installer Principal, upload portable corrigido e verificador final que exige três artefatos.
- CI também passou por OfflineTests, lint C#, IA parity, asset integrity, WhisperX, Qwen manifest, Cloudflare Worker, formulário, controle remoto mobile, Windows build/publish, bundle nativo, extensão Edge e cue timeline.

## Lotes restantes — ordem e dependências
1. N8.4 — lock Python transitive completo, hashes de wheels/modelos, origem/licença e trust manifest verificável. Fail-closed; não inventar hashes.
2. N9.3a — testes WER/CER de substituição, omissão, inserção e drift não-zero; distinguir null de zero; ampliar provenance/corpus sem alegar precisão real.
3. N8.5 — harness Qwen3-ASR Windows CPU offline: SHA, timeout, cancelamento, duração, CPU/RSS e JSON validado. Smoke real exige áudio cantado PT-BR autorizado; Qwen3 Chat não conta.
4. N10 — holdout independente pré-registrado, provider confiável, proveniência, adjudicação e abstenção. Sem promoção automática sem evidência real.
5. N8.6 — auditoria de licença/pesos/runtime do separador vocal. Demucs permanece bloqueado até licença exata e aprovação.
6. N8.7 — geração/validação de stem apenas após N8.6; WAV PCM, duração, canais, sample rate, clipping/silêncio, alinhamento, SHA e staging privado.
7. Testes físicos: Intel i5/Xeon, canto PT-BR real autorizado, sync, Holyrics/projeção, controle remoto, biblioteca e offline/online.
8. Release final após gates reais e aceite. Score acústico segue 92/100; CI sintética não aumenta score.

## Comandos/protocolo de retomada
- Na próxima conversa o usuário enviará apenas a última compilação. Extrair run ID, número, branch e SHA automaticamente; não pedir histórico nem repetir lotes concluídos.
- Consultar HEAD das duas branches; ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, roadmap, os dois comandos de retomada, N8_QWEN3_ASR_AND_VOCAL_SEPARATION_IMPLEMENTATION_GATE.md e AGENTS.md se presente.
- Confirmar Actions ativas antes de push. cancel-in-progress pode cancelar run da mesma branch; commits sequenciais por branch e aguardar terminal.
- Implementar primeiro em uma variante, portar seletivamente para a outra preservando layout Principal/esquerda e Equipe/direita.
- Validar testes .NET offline, lint, IA parity, assets, WhisperX, Qwen manifest, Cloudflare/Playwright, Windows build e inventário 3/3 de artefatos por variante.
- Atualizar cronologia, retomada, memória, roadmap e comandos após cada marco.
- Não tocar main, merge, XAML/layout, player, projeção, timeline/cues ativas, sync manual, fallback, biblioteca ou Android. Não misturar ArteMica/quizzes.
- Não declarar 100% ou aumentar score sem benchmark acústico independente e aceite físico. Sem API paga/nuvem obrigatória; medir compatibilidade CPU, não presumir AVX2/GPU.

## Próxima ação
A compilação e a publicação das duas variantes estão fechadas. Começar o próximo ciclo com N8.4 e N9.3a em lotes independentes; preparar N8.5 harness quando possível. N10 depende de holdout/provider; N8.6/N8.7 bloqueados por licença. Testes físicos continuam pendentes.

 
## Rodada 10/12/2026 — N9.3a / retomada após #3477
- Entrada #3477 / run 48487725881 / eacc6f3 corrige apenas fixture Vagalume e não prova sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (#3347 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (#3346 SUCCESS).
- N9.3a foi implementado primeiro na Equipe no commit f99e166c2ba735727ad4cd157c85622a91f92870; run #3478 / 48575064593 foi disparado e estava IN_PROGRESS na última consulta.
- Esta portagem seletiva acrescenta os mesmos casos de regression ao teste isolado Principal, sem copiar XAML/layout ou alterar funcionalidades em runtime.
- Cobertura: substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero, ausência como null versus medição efetiva zero e contrato do corpus com SHA separado áudio/letra.
- Todas as entradas são sintéticas/temporárias, para testar fórmulas e validação de schema apenas. Não contam como músicas, consentimento ou evidência acústica reais.
- N8.4 continua BLOCKED: requirements-bootstrap.txt fixa somente qwen-asr==0.0.6; lock transitivo com hashes de wheels e cadeia de confiança do manifesto não foram fornecidos/confirmados. Não inventar hashes.
- Qwen3-ASR segue não confiável/shadow-only; smoke Windows CPU com canto PT-BR autorizado permanece pendente.
- Score acústico 92/100, sem alteração. Não alterar main, Android/APK, XAML, layout, player, timeline/cues ativas, projeção, sync manual ou fallback.


## Portagem seletiva N8.5 — rodada 10/12/2026
- Espelhado para Principal o harness de processo controlado da Equipe, com API pública Qwen3AsrWorkerClient e EngineExecutorContract respeitadas.
- Testes de JSON malformado, exit code de falha, timeout, cancelamento, digest inválido e worker ausente. Harness não instala/carrega Qwen, não faz inferência cantada e não conta como teste acústico.
- Portagem aguarda CI própria; usar logs e resultado terminal. A Equipe ainda está validando o commit e9ceefe (#3482).


## Correção portagem N8.5 na Principal após Actions #3483 (10/12/2026)
- O log de #3483 mostrou que EngineExecutorContract retorna Succeeded=false para worker com saída JSON malformada (process exit != 0), conforme contrato fail-closed. O teste tinha a expectativa invertida ao exigir Succeeded=true antes de parse.
- Corrigido: primeiro confirmar abstenção do executor em saída malformada/exit code; em separado invocar Qwen3AsrWorkerClient.ParseOutput com JSON malformado e confirmar InvalidDataException.
- Mantidos os testes de código de saída, timeout, cancelamento, digest inválido e worker ausente. Nenhum relaxamento do gate de integridade.
- Run #3483 FAILURE foi causado exclusivamente por essa asserção do teste em OfflineTests; os demais testes executados antes da asserção passaram. Nova execução é necessária para validar a correção e o restante da build.


## Correção adicional Principal após #3484 (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. A execução ainda falhou na checagem de ExitCode num worker fixture executado via `dotnet` host; a asserção do número exato não é estável nesse bootstrap.
- Ajustada a expectativa para o contrato observável: um worker com status failed precisa retornar `Succeeded=false`, sem exigir que o launcher reflita exatamente o código 2 quando há host intermediário.
- Permanecem testes explícitos para timeout/cancelamento e pré-validação de digest/caminho; não relaxa sucesso nem integridade.
- Run #3484 não validou o harness completo; nova CI necessária.


## Correção adicional Principal após #3484 — diagnóstico consolidado (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. O teste seguinte não preservou exit code esperado do worker fixture via `dotnet` host; ajustada a asserção para `Succeeded=false` sem exigir o inteiro 2.
- Run #3485 falhou antes de executar os testes por texto Markdown anexado indevidamente no fim de `Program.cs`, causando CS8803/CS1024/CS1056. A correção atual remove apenas esse texto intruso do fonte; a explicação permanece somente nestes registros.
- Todos os testes anteriores no log #3485, incluindo N9.3a, passaram; porém o harness N8.5 completo não foi executado nesse run.
- Próxima CI deve confirmar a compilação e então todos os casos de timeout/cancelamento/preflight.


## Checkpoint da rodada — Principal (10/12/2026)
- N9.3a validado em #3479 / 48575250966, commit f84f3daf05f56e5613a1ab357341529f0b83704a, COMPLETED/SUCCESS, três artefatos Windows publicados e verificados.
- Portagem N8.5 harness em andamento: commits 5035a2a (primeira portagem), 80220df (corrige abstenção JSON), 6fcc6fc (não acopla teste ao exit code específico) e 45d89c0 (remove comentário Markdown acidental do Program.cs).
- #3483 falhou pela asserção de saída malformada; #3484 falhou por exigir exit code 2; #3485 falhou por comentário Markdown anexado no fonte C#. Não contar nenhuma como verde.
- #3486 (commit 45d89c0) estava em andamento na última consulta; suíte OfflineTests, N9.3a, checks C#, paridade AI, assets, WhisperX/Qwen guards, Cloudflare Worker e formulário público passaram; teste da página remota móvel estava em execução. Build Windows ainda não iniciou.
- Depois de #3486 terminal: revisar qualquer falha real; se Cloud Worker SUCCESS, aguardar build Windows, Test cue timeline e três artifacts. Não lançar commit de código na branch enquanto Actions estiver ativo por causa de cancel-in-progress.
- N8.5 harness é teste de processo/JSON/timeout/cancelamento, não inferência Qwen nem sincronismo cantado real. N8.4/N10/N8.6/N8.7 continuam bloqueados conforme os gates do projeto. Score acústico 92/100.
- Restrições: sem main/merge/Android/APK, sem alterações de XAML/layout, player, timeline/cues em runtime, projeção ou sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** nos jobs Cloud Worker e Windows. OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e verificação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- N9.3a: Principal run #3479 / `48575250966` COMPLETED/SUCCESS; Equipe #3482 / `48576546399` COMPLETED/SUCCESS.
- N8.5 harness de processo/JSON, timeout, cancelamento, digest/caminho: Principal #3486 COMPLETED/SUCCESS; Equipe #3482 COMPLETED/SUCCESS. Não é inferência real Qwen3-ASR nem prova de sincronismo cantado.
- N8.4 segue BLOCKED por lock Python transitivo/hashes/trust manifest; N10 por corpus PT-BR cantado autorizado e avaliador independente; N8.6/N8.7 por licença dos pesos de separação vocal.
- Falhas intermediárias registradas: #3483/#3484/#3485 foram diagnosticadas e corrigidas antes de #3486 verde.
- Score acústico permanece 92/100. Fixtures sintéticas, CI e compilação não comprovam qualidade musical. Pendente teste real com playback instrumental, corpus autorizado, Intel i5/Xeon e aceitação Holyrics.
- Restrições preservadas: sem `main`, merge, Android/APK, XAML/UI/layout, player, timeline/cues de runtime, projeção, sincronismo manual ou fallback.
- Próxima etapa: retomar lotes 04.1b/04.2 na Equipe: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento referência vocal → instrumental; manter diagnóstico/preview sem liberar projeção até os gates reais.

 
## CHECKPOINT — PORTAGEM PRINCIPAL 14.3A–14.3C

- Branch: feature/ai-sync-original-left. Baseline HEAD: 9dbdd8ab369c43ccce0dbc326935dd5e49bcefa4. CI #3522 / 48619706903 SUCCESS para FIO-4 (commit 4aa72876acfe468a794e1359737e56e771d49628).
- Equipe validada: #3550 SUCCESS completo (FlaUI); #3552 sync-engine-tests SUCCESS em Ubuntu e Windows; #3553 remove apt externo do Playwright e está em andamento.
- Principal ainda não tem ChromaSubsequenceAligner, PlaybackReferenceMapper, test project ou FlaUI. LocalAudioFingerprintService existe, mas sem extração temporal; preservar seu comparador inline e adicionar somente ExtractTemporalChromaFrames.
- Portar serviços diagnósticos e testes de forma aditiva; adicionar sync-engine-tests em Ubuntu 24.04/Windows, separar Playwright do cloud job, adicionar FlaUI no executável Principal `Lyravoxen.exe`. Não tocar XAML/layout, player, cues de runtime, fallback/offline, main, Equipe ou Android/APK/DeX.
- Controle Remoto e Help coverage continuam gates. WAV sintético não valida sincronismo acústico real.

 
## 10/12/2026 — auditoria e atualização de GitHub Actions para Node 24

- CI #3553 passou integralmente; os logs ainda registraram aviso de depreciação Node.js 20 em actions/checkout@v4, actions/download-artifact@v4 e actions/setup-dotnet@v4.
- Auditoria dos releases oficiais e action.yml confirmou runtimes Node 24 nas versões atuais: checkout v7.0.1, setup-dotnet v6.1.0, setup-node v7.2.0, setup-python v7.1.0, cache v6.1.0, upload-artifact v7.0.2 e download-artifact v8.0.2.
- Próximo commit atualizará apenas as referências de actions no workflow; sem mudança de produto, UI, engines ou artefatos. Validar novamente build, cache, upload/download e FlaUI em cada branch.

 
## 10/12/2026 — Principal validada com 14.3A/B/C e FlaUI

- CI #3554 / 48640417149 / SHA 9682f417cf263f0264af4729921b9ce18ed5785e: SUCCESS completo. Cloud, Playwright do Controle Remoto/formulário, sync-engine-tests Ubuntu 24.04 e Windows, build Principal e FlaUI passaram.
- FlaUI iniciou o artefato publicado, localizou `Lyravoxen | Estúdio de Letras`, confirmou janela habilitada e FileVersion 1.1.0.0.
- Artefatos Principal #3554: Windows x64 ID 16453837056 (88,260,194 bytes); portable ID 16452433795 (88,256,305 bytes); installer ID 16452209078 (62,720,099 bytes). Todos não expirados.
- Portagem aditiva 14.3A/B/C concluída sem alteração de XAML/layout ou player: mapper, interpolação sem extrapolação, alinhador cromático, extração temporal WAV e testes em Ubuntu/Windows.
- CI #3556 valida versões Node24 de GitHub Actions; na última consulta, cloud, Playwright, sync tests Ubuntu/Windows passaram e build Windows estava em andamento.
- Próximo sublote 14.3D: serviço que combina segmentos temporais da voz de referência com playback instrumental, gera âncoras monotônicas e produz mapa diagnóstico NeedsReview. Não criar WordCue nem autorizar projeção automática.
- 14.3E ainda depende de gravações autorizadas reais, holdout e métricas acústicas. Depois, integração shadow/preview e paridade do Controle Remoto/Ajuda.
- Preservar layout Principal à esquerda, não tocar main/Equipe/Android/APK/DeX.

 
## 10/12/2026 — diagnóstico FlaUI após upgrade Node 24

- CI #3555 (Equipe) e #3556 (Principal): cloud, Playwright, sync-engine-tests Ubuntu/Windows e build/artefatos SUCCESS. Falha exclusiva no job FlaUI.
- Download Artifact v8 baixou os artefatos corretamente e conferiu SHA-256. Não houve erro de empacotamento nem de runtime da aplicação reportado antes do teste.
- Erro FlaUI: COMException 0x80131505 `Operation timed out` em `Application.GetAllTopLevelWindows`, dentro de UIAutomation `FindAllChildren` global filtrado por PID. O método de enumeração global do desktop é o ponto instável; não é evidência de falha do executável.
- Correção do harness: enumerar HWNDs Win32 com `EnumWindows`, filtrar pelo `Application.ProcessId`, ler título por `GetWindowText`, anexar FlaUI com `automation.FromHandle(hwnd).AsWindow()` e manter retry para COMException transitória. Continuar exigindo título `Estúdio de Letras`, IsEnabled e versão do executável.
- Não alterar o produto, XAML, player ou layout. Reexecutar FlaUI em Equipe e Principal.

 
## 10/12/2026 — sublote 14.3D aprovado na Equipe; portagem Principal

- CI #3557 / 48642374782 na Equipe: sync-engine-tests SUCCESS em Ubuntu 24.04 e Windows, cloud SUCCESS e Playwright SUCCESS. Os seis novos checks 14.3D passaram: alinhamento de seções vocais ao playback, offsets por seção, mapa diagnóstico, abstenção em repetição ambígua, desambiguação por janela explícita e rejeição de segmentos fora de ordem. Build/instalador Equipe ainda finalizando na última consulta.
- Próxima portagem aditiva para Principal: PlaybackReferenceAlignmentService, busca por faixa de tempo no ChromaSubsequenceAligner e testes 14.3D. Preservar método existente de fingerprint, comparador inline, XAML/layout, player, cues e demais áreas.
- O serviço gera somente mapa NeedsReview; não cria WordCue nem autoriza projeção. Testes são cromagramas sintéticos, não evidência de sincronismo acústico real.
- CI #3559/#3561 valida o harness FlaUI baseado em HWND e as actions Node24 na Principal; ainda em execução.


## 10/12/2026 — Continuidade máxima automática por rodada de conversa

Ao receber do usuário uma compilação do GitHub Actions, iniciar imediatamente a continuidade do Lyravoxen sem exigir um comando adicional de “avance”. Verificar run, branch, SHA, jobs, logs e artefatos; consultar os documentos de retomada; identificar o próximo lote pendente real. Não parar após diagnóstico, correção, lote ou CI terminal: executar em sequência as análises, implementações, testes, revisões, correções e validações úteis e seguras que couberem na conversa. Enquanto uma CI estiver ativa, preparar análises e patches que não exijam push; ao terminar, retomar o ciclo e disparar a próxima validação quando seguro. Consolidar commits compatíveis e verificar concorrência para não cancelar nem substituir CI útil. Registrar resultados e próximo passo nos documentos. A rodada termina somente quando não houver outra ação útil e segura possível ou faltar insumo externo indispensável. Limite: não há execução indefinida em segundo plano após o término da resposta; GitHub Actions executa apenas workflows já programados. Manter Principal-first, sem main/merge/Equipe paralela/Android/APK/DeX e sem alterações de áreas protegidas. Sincronismo acústico real exige gravações autorizadas, holdout independente e evidência mensurável; CI sintética/build não basta.

### Evidência mais recente
- CI #3563 / run 48644996474 / commit de código f93cef006e329cf88cba2daf5bbd9e6aee3724e5: COMPLETED / SUCCESS em todos os seis jobs, incluindo Desktop UI smoke test Principal/FlaUI.
- Três artefatos Principal verificados e não expirados: Windows x64 ID 16456051521; portable ID 16455451667; Installer ID 16455628295.
- HEAD Principal observado: 4b54ecc2fdfb31e815960730cf21d3e69e7408d9. Próximo ciclo: revisar 04.4–04.6 integrados e avançar 14A trust/proveniência; 14B–14F dependem de adapters, gravações, hardware e holdout conforme gates.


## 11/12/2026 — comando permanente de aceleração contínua (fila pré-registrada)

- Ao iniciar/retomar, ler AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e docs/ACCELERACAO_CONTINUA_LOTES_14C3_14F1_2026-12-11.md. Consultar HEAD e Actions da branch Principal; não pedir ao usuário que repita histórico ou emita comando de avanço.
- Aplicar a regra de continuidade máxima já registrada: enquanto CI estiver ativa, preparar imediatamente auditorias, revisão de código, testes e patches sem push; após resultado terminal, ler logs e artefatos, corrigir falha raiz ou seguir para o próximo lote elegível; não parar entre lotes enquanto houver ação útil e segura na sessão.
- Fila atual: 14C.3 → 14C.4; preparação paralela sem push 14B.1, 14D.1.1 e 14E.1; 14A.2 fail-closed; 14F.1 após os gates. Não repetir 14C.1/14C.2 já executados; verificar CI #3594 antes de qualquer novo push.
- Principal-first em feature/ai-sync-original-left. Não enviar commits de código enquanto a CI dessa branch estiver ativa; workflow serializa por branch, mas mantém apenas uma execução pendente. Consolidar alterações e verificar concorrência antes do push. Depois do pacote Principal terminal SUCCESS, portar seletivamente para feature/ai-sync-equipe-right e executar CI independente.
- Não tocar main, não fazer merge, não alterar Android/APK/DeX, layouts/XAML, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback sem lote explícito e diff mínimo.
- IA geral offline foi retirada do escopo pelo usuário; não implementar novos modelos/runtimes offline para IA geral. Não confundir isso com apagar testes offline, validadores ou processamento local de arquivos usados pelo sincronismo.
- Não declarar teste acústico real por fixtures, build, harness ou documentação. A validação real depende de áudio PT-BR autorizado, vocal/playback, duas anotações independentes, adjudicação/holdout, trust anchor legítimo, acesso a engines e hardware físico. Manter score 92/100 até prova independente.
- Limite operacional: pré-registro documental preserva a ordem e a retomada, mas Markdown é ignorado pelo gatilho push e não agenda código automaticamente. GitHub Actions executa apenas workflows já configurados; não prometer agente autônomo entre respostas.
