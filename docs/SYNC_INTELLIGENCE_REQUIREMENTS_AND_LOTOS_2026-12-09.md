## 10/12/2026 — rodada automática 01: preflight Vagalume (#3475 em execução)

- Branch confirmada: `feature/ai-sync-batch-13c-current-session-guard`. HEAD observado antes deste registro: `ea8327e8734f6f6608ccfaad694847eb0e9e66f7` (checkpoint documental); não foi feita alteração de código nesta rodada.
- Run #3473 / `48473025686` (SHA `a4b85958ea36c483b96050f0ea6fbda7c3f81a38`): cloud-worker-tests SUCCESS; job Windows build FAILURE no step Test cue timeline. #3474 / `48473048191` (SHA `d631ea0904f9d951e88b083edc4c648f2e0fdd03`): mesmo padrão de falha no Windows build; cloud-worker-tests SUCCESS.
- Run #3475 / `48474815296` foi confirmado pela API: commit `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`, título “fix(lyrics): explicitly validate Vagalume edition suffixes”; cloud-worker-tests SUCCESS; job Windows build ainda IN_PROGRESS, step Build em execução na última consulta. A tentativa de obter logs enquanto o job estava ativo retornou BlobNotFound; isso não é evidência de sucesso nem de falha. Aguardar estado terminal e logs.
- O diff de `05e7f3f` limita a validação do Vagalume a título exato ou um sufixo de edição explicitamente conhecido, evitando fuzzy matching. Testes presentes: título exato, nome diferente, Ao Vivo, Acústico e texto adicional após sufixo. Ainda não validados pelo run #3475.
- Workflow Windows confirma `paths-ignore: '*.md', '**/*.md'` e `concurrency.cancel-in-progress: false`; por isso este checkpoint documental não cancela a CI de código em andamento. Nenhuma mudança funcional foi enviada.
- A branch HEAD documental `ea8327e...` está à frente do SHA do run #3475, mas apenas por commits Markdown ignorados pelo workflow. O SHA testado continua sendo exatamente `05e7f3f...`.
- Lotes 14K.3A-3q/3r/3s/3t não foram iniciados nesta rodada para não ultrapassar o gate Vagalume pendente. 14K.4 continua bloqueado por ausência de corpus autorizado e ground truth humano independente. Sincronismo acústico real permanece NÃO MEDIDO; score oficial registrado permanece 92/100.
- Próxima ação obrigatória: aguardar #3475 terminar, ler logs completos do job Windows build e confirmar TimelineTests e artefatos. Se falhar, corrigir apenas a causa comprovada e acrescentar regressão; se passar, retomar 3q e avaliar agrupamento seguro de 3r. Não alterar `main`, não fazer merge, não tocar Android/APK/DeX nem layouts Principal/Equipe.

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

## 10/12/2026 — CI #3414/#3415 verdes; auditoria documental 14K.3A-3o concluída

- CI #3414 / run 48447071659: COMPLETED / SUCCESS no SHA d037ab11dff27bb41c75fbb1b9ab8c02b3809c45.
- CI #3415 / run 48447076943: COMPLETED / SUCCESS no SHA 56085a1322bd11477bb3d3bee96aabd1b1e0362e.
- Os dois runs validaram o contrato de receipt e os testes de status desconhecido/métricas contraditórias. Não são evidência de alinhamento acústico real.
- Auditoria 14K.3A-3o registrada em docs/14K_LOCAL_RUNNER_ADAPTER_CONTRACT.md, commit 22ccdbf70ea91fdcd898f09663f7c84f81bd36c5. O instalador atual instala pip, torch/torchaudio, whisperx e psutil sem pins fechados; pip check/smoke import não garantem reprodutibilidade. O manifesto registra versão declarada Python/Torch/WhisperX e hashes do modelo/worker, mas não snapshot transitivo, hashes de wheels ou inventário de licenças. FFmpeg WinGet também não está versionado/atestado.
- O lock turbo-lyrics-cpu-requirements.lock é específico de outro pipeline e não foi reutilizado. Nenhum pin/hash/licença foi inventado. Sem runner Windows x64 descartável nesta sessão, a resolução/instalação WhisperX não foi executada e nenhum lock foi promovido.
- Nenhum arquivo de produção/runtime/worker/instalador foi alterado; nenhuma engine foi selecionada ou substituída.
- **Pré-registro 14K.3A-3o.1:** executar resolução e instalação em runner Windows x64 descartável, registrar snapshot completo, validar wheels CPython 3.11 CPU, pip check, smoke import e execução offline. Separar a etapa de pacotes da preparação opcional de pesos.
- **Pré-registro 14K.3A-3o.2:** inventariar licenças/notices e hashes de wheels, modelo e FFmpeg, incluindo transitivas; separar build-only de redistribuição.
- **Pré-registro 14K.3A-3o.3:** gerar lock com hashes somente após 3o.1/3o.2 e validar instalação limpa com --require-hashes.
- **14K.3A-3p permanece BLOQUEADO** até lock fechado, licenças verificadas, RuntimeId/attestation e contexto de provenance imutável.
- 14K.4 continua aguardando par WAV autorizado e ground truth humano independente. Métricas acústicas: NÃO MEDIDAS. Score oficial: 92/100, inalterado.
- Proteções: branch feature/ai-sync-batch-13c-current-session-guard; sem main, merge, Android/APK/DeX, alterações Principal/Equipe, player, scheduler, WordCue definitivo, sync manual/fallback ou projeção/Holyrics.

---

## 10/12/2026 — pré-registro 14K.3A-3o: inventário do runtime WhisperX

- Pedido do usuário: “avance mais lotes”; continuidade autorizada na branch exclusiva `feature/ai-sync-batch-13c-current-session-guard`.
- Gate confirmado antes deste lote: CI #3414 / run 48447071659 SUCCESS (SHA d037ab11dff27bb41c75fbb1b9ab8c02b3809c45) e CI #3415 / run 48447076943 SUCCESS (SHA 56085a1322bd11477bb3d3bee96aabd1b1e0362e). Ambos validam testes/contratos; não medem precisão acústica.
- HEAD documental de entrada: 5038a90372fd8d89ea31902c480d34fee7bd5c8c.
- Intenção 3o: auditar o instalador e o worker WhisperX para mapear dependências diretas/transitivas, versões realmente registradas, artefatos por Windows x64/CPython 3.11, licenças/notices, hashes e lacunas de attestation. A auditoria é documental e não altera instalação/runtime.
- Evidência inicial: `prepare_whisperx_pt.ps1` atualiza pip sem versão, instala `torch torchaudio` pelo índice CPU e instala `whisperx psutil` sem pins; executa `pip check` e smoke import. O manifesto atual registra versões de Python/PyTorch/WhisperX e hashes do modelo/worker, mas não congela nem atesta o grafo transitivo. O lock `turbo-lyrics-cpu-requirements.lock` pertence a outro pipeline e não pode ser reutilizado como lock WhisperX.
- Arquivos permitidos nesta etapa: documentação 14K e continuidade. Proibido nesta etapa: modificar `prepare_whisperx_pt.ps1`, `verify_model.py`, `align.py`, `WhisperXSetupService`, `WhisperXForcedAlignmentClient`, runtime já instalado, seleção de engine, fallback, player, scheduler, WordCue, UI/layouts, Android/APK/DeX ou branches Principal/Equipe.
- Testes/validação planejados: inventário do código e do setup; conferência dos metadados de distribuição e licenças; lock candidate apenas se houver resolução completa verificável; instalação/ `pip check` em ambiente Windows descartável e CPU; validação de todos os wheels/hashes. Sem ambiente Windows descartável, não alegar compatibilidade ou promover pins.
- Critério de saída: relatório distingue fato observado, declaração upstream e pendência; não declara LicenseVerified nem RuntimeId imutável sem evidência. Próximo 3p permanece bloqueado até lock e licenças comprovados.
- Métricas acústicas: NÃO MEDIDAS; score oficial 92/100 preservado. Nenhuma mídia/letra privada será enviada ao GitHub.

---

## 09/12/2026 — CI 14B.2-G: primeira correção compilação
- Commit inicial do extrator: `0b191ef90d1c5993d171f6919ad755927989c536`; CI #3302 / run 48326230171: cloud-worker-tests SUCCESS, build FAILURE no `dotnet publish`.
- Causa comprovada nos logs: ausência de `using System.IO;` em `TemporalChromaFeatureExtractor.cs`, gerando CS0103 para `File` e CS0246 para `InvalidDataException`/`IOException`.
- Correção mínima: commit `4c9fc3ea29a1e001af70d32b9cefcf6c1cda23f4`, adiciona somente `using System.IO;`. Nenhuma mudança de algoritmo ou escopo.
- CI #3303 / run 48329161423, SHA `4c9fc3ea29a1e001af70d32b9cefcf6c1cda23f4`: em andamento na última consulta; Cloud worker checks até Qwen3-ASR/WhisperX/Cloudflare SUCCESS, Playwright ainda instalando. Build Windows ainda não começou.
- Próximo gate: conferir compile/publish e os novos testes temporais. Corrigir toda falha comprovada em commit isolado e aguardar nova CI terminal. Não avançar H antes de G verde.
- Observação de revisão pendente para build: verificar a declaração da classe privada de exceção de limite no extrator; confirmar pelo compilador se a forma declarada é aceita pelo C# do projeto. Não presumir sucesso até a etapa Windows.
- Limites: sem integração ao player, sem projeção, sem validação de alinhamento vocal e sem alterar score acústico.

---

# Registro de retomada — Lyravoxen Sync Intelligence (09/12/2026)

> Protocolo: seguir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

## 09/12/2026 — Fechamento 14B.2-F e pré-registro 14B.2-G
> Protocolo obrigatório: ler e cumprir [AGENTS.md](AGENTS.md) antes de qualquer alteração.

### Resultado confirmado — Lote 14B.2-F
- Branch: `feature/ai-sync-batch-13c-current-session-guard`; commit testado: `6e28be86c028068ed4c57284de2cb05f93979878`.
- CI Windows build #3301 / run 48324501921: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS; step `Test cue timeline` SUCCESS.
- Cobertura adicional confirmada: serviço offline, Help coverage, paridade Remote Sync/Help, static checks C#, paridade tecnológica IA/layout, payloads, diagnósticos WhisperX, guards Qwen3-ASR, Cloudflare Worker, formulário público, página remota móvel e compilação Windows.
- Artefatos Equipe publicados: Windows x64 ID 16297122261 (88,251,124 bytes); installer ID 16295796583 (62,715,181 bytes); portable ID 16295212224 (88,249,621 bytes). Não há artefatos Principal nesta execução; a matriz de quatro entregáveis ainda não está completa.
- Alteração funcional/teste: somente fixture de timestamp regressivo em `tests/Lyravoxen.TimelineTests/Program.cs`, agora com 8 frames para alcançar o guard. Nenhum código de produção alterado.
- Limite: CI sintética não comprova sincronismo acústico real, nem teste físico em celular, palco ou projeção.

### Pré-registro — Lote 14B.2-G: auditoria e extração cromática temporal framewise
- Pedido do usuário: “envia lotes”; continuidade autorizada na sequência técnica já registrada.
- Evidência de baseline: `LocalAudioFingerprintService` calcula FFT chroma com janela 4096 e hop 2048, mas agrega os resultados em 12 e 48 segmentos normalizados pela duração. `ArrangementFeatureComparer` compara o vetor 48×12 por DTW limitado e rotação tonal global. Essa representação é adequada para descoberta grosseira de arranjo, mas descarta o relógio framewise necessário para transferir a ocorrência vocal ao playback.
- Intenção: adicionar extrator temporal paralelo, preservando integralmente o fingerprint e comparador existentes. Produzir frames cromáticos com timestamp monotônico explícito, janela/hop documentados, normalização/energia e cancelamento; não alterar identidade de áudio, cache, versão dos hashes nem formato `chroma-features-v1`.
- Arquivos planejados: novo serviço isolado em `src/Lyravoxen.Desktop/Services/`; testes dedicados em `tests/Lyravoxen.TimelineTests/`; documentação de continuidade. Tocar `LocalAudioFingerprintService.cs` apenas se a auditoria provar uma dependência indispensável, e então somente por adapter aditivo sem mudar os resultados atuais.
- Fora do escopo: engines ASR/WhisperX/Qwen/MFA, escolha/prioridade de engines, orquestrador, validação de evidência, SyncProfile, WordCue, scheduler, player, projeção/Holyrics, sync manual, fallback, UI/XAML, controle remoto, layout Principal/Equipe e tema Dark/Light.
- Comportamentos protegidos: fingerprint/cache atuais, candidate discovery, comparer 48×12, qualquer engine/rota existente, operação offline, sync manual, player, cues e layouts. O novo extrator começa shadow-only/candidate-only e não pode escrever ou aplicar timestamps.
- Testes planejados: timestamp monotônico e determinístico; hop/janela e duração; áudio mono/estéreo e sample rates suportados; silêncio/baixa energia; NaN/Inf e clipping; áudio curto; cancelamento; limites de memória/CPU; estabilidade de leitura e cleanup; fixture de tom/acorde com posição temporal conhecida. Teste sintético não será chamado de validação musical.
- Critério de aceite: build/teste Windows e CI SUCCESS no SHA exato; diff confirma que os caminhos atuais não mudaram. Sem alterar score de evidência acústica. A portagem Principal será avaliada seletivamente após validar a variante Equipe, conforme `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`.
- Próximos lotes propostos, ainda não implementados: 14B.2-H robustez de andamento/arranjo/ruído/ambiguidade; 14B.3 associação de ocorrências ao mapa temporal sem copiar timestamps crus; 14B.4 holdout independente; 14E corpus real PT-BR/gospel autorizado e ground truth humano.
- Não registrar percentual de progresso sem evidência funcional. Não iniciar o código do G até este pré-registro estar commitado e a CI do registro estar em estado terminal.

---


## Ponto de partida validado
- Última execução: Windows build #3183, run 48226625394, COMPLETED/SUCCESS.
- Commit: 52c266762bf2979cfc5ce3305f0201610cd0c7c3.
- Branch: feature/ai-sync-equipe-right.
- Jobs: cloud-worker-tests SUCCESS; build SUCCESS.
- Artefatos: Windows x64 Equipe 16248630056; portable 16248455810; installer 16247238623.
- O CI passou por testes de serviços offline, Qwen3 chat, WhisperX evaluator diagnostics, Qwen3 worker manifest guards, Cloudflare Worker, formulário público de pedidos, página remota, cue timeline e publicação dos pacotes. Isso não comprova alinhamento acústico PT-BR nem teste físico.
- Score de evidência acústica: manter 92/100. Não atualizar por CI, fixtures sintéticas ou documentação.

## Requisitos do usuário — decisões explícitas
1. Separar completamente a IA de sincronismo da aba IA geral.
2. Renomear a área independente para “IA geral”; manter chat, geração de imagens e vídeos. Remover a ferramenta de pesquisa musical dessa área.
3. O botão IA na aba Ao Vivo NÃO deve navegar para IA geral. Deve virar indicador/controle de progresso da sincronização musical da sessão.
4. Ao carregar um vídeo/link no Ao Vivo, iniciar análise antecipada. Mostrar progresso real e granular: identificação, letra, referência vocal, alinhamento, validação e fila pronta. Não exibir 100% antes do trabalho terminar.
5. Permitir iniciar/tocar mesmo que o processamento esteja em 10%, 20%, 50% etc. A reprodução não espera o processamento; o motor continua em segundo plano, junta resultados progressivamente e ativa somente blocos já validados. Quando finalizar, troca para estado pronto sem interromper a música.
6. A mesma preparação antecipada vale para Próxima Música e Pedidos: ao pesquisar/adicionar link e ao entrar pedido, localizar letra/referência, identificar composição e preparar blocos em segundo plano.
7. Preservar blocos de 1 a 10 linhas (configuração ativa), ordem/ocorrências, refrões repetidos legítimos e preparar cada bloco aproximadamente 1 segundo antes da entrada vocal, MAS somente quando lead temporal estiver medido. O 1s é alvo, não valor fixo comprovado.
8. A maior prioridade de conteúdo é PT-BR e gospel/evangélico; arquitetura deve ser multilíngue para músicas de qualquer país/idioma.
9. Playback pode ser instrumental e não conter cantor. Portanto, identificar composição/cover/arranjo no instrumental, localizar referência cantada correspondente e alinhar o vocal de referência ao playback. Não exigir voz presente no playback.
10. A janela de Pedidos reportada como trêmula/instável deve ser auditada e corrigida sem destruir layout aprovado.
11. Preservar layouts Principal (botões à esquerda) e Equipe (botões à direita), identidade visual aprovada, sync manual e fallback. Não alterar XAML/layout sem pré-registro específico e autorização no lote.
12. Pesquisa ampla autorizada em fontes públicas e repositórios; engenharia reversa somente interoperabilidade/formats/APIs públicos e uso lícito. Proibidos Dark Web, vazamentos, bypass de DRM/autenticação e incorporação sem licença/proveniência compatível.
13. Nenhum teste físico ou precisão “inerrante/100%” pode ser afirmado sem corpus autorizado, equipamentos e medição. Em dúvida, abster-se de projeção automática e manter fallback manual.

## Proposta técnica para agentes (proposta do assistente; arquitetura a implementar e validar)
- Agente identidade/composição: reusar LocalAudioFingerprintService; chroma/DTW/subsequence, transposição, andamento, variação de intro e ranking top-1/top-2 com margem calibrada.
- Agente pesquisa letra/proveniência: múltiplas fontes públicas permitidas, matching composição/versão, idioma, edição, direitos e origem; não inferir licença.
- Agente referência vocal: localizar versão vocal autorizada e mapear para a mesma composição/arranjo.
- Agente análise musical: andamento, compassos, tonalidade, fraseado, harmonia e eventos; evidência auxiliar, não timestamp de palavra isolado.
- Agente alinhamento cantado: comparar CTC music-specific/CTC, Qwen3-ASR e Turbo-Lyrics nas gravações de referência cantadas; obter onsets e durações por palavra/sílaba, refinamento de fronteira e confiança.
- Agente PT-BR: normalização sem perder acentos/contrações, variações fonéticas, vocabulário gospel, pronúncia e validação lexical.
- Agente de correspondência temporal: alinhar timeline da referência vocal à versão instrumental por subsequência e eventos musicais; não transferir timestamps crus entre gravações.
- Agente QA: falsos positivos, margem entre candidatos, cobertura, drift, ocorrências/refrões, letra/versão divergente, licença e critérios de abstention.
- Orquestrador central: sessão/videoId/revisão de letra/ocorrência, cancelamento em troca de faixa, cache, fila assíncrona, progresso ponderado e resultado incremental.
- Scheduler: consumir somente cues validados; lead-alvo ~1s medido pelo clock do player; telemetria P50/P95/max, cedo/tarde, perdidas/duplicadas e drift.
- Nenhum componente experimental pode projetar diretamente; uma única autoridade de validação libera cues para o scheduler.

## Fluxo de trabalho nos pontos de entrada
- Ao Vivo: carregar URL -> iniciar job assíncrono -> indicador progresso na posição do antigo botão IA -> permitir play enquanto processa -> disponibilizar blocos validados conforme prontos -> não bloquear/reiniciar playback.
- Próxima Música: pesquisa/link/adicionar cria preparação preemptiva; cache por composição/versão e cancelar/inutilizar jobs quando mudar a faixa.
- Pedidos: novo pedido inicia pesquisa/identificação/alinhamento assim que possível; janela instável precisa diagnóstico visual/resize/layout/event loop; exibir status e resultado preparado.
- IA geral: independente, sem pesquisa musical e sem dependência do motor de sincronismo.

## Estado técnico herdado
- Lotes 00–03 foram documentados na issue #159 e no checkpoint docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md; não os recomeçar.
- Lote 04.1 inicial: ArrangementFeatureComparer extraído do serviço existente; rejeita sequência vazia/silêncio; fixtures sintéticas para igualdade, transposição, sequência não relacionada, silêncio e payload inválido. Não existe ainda threshold validado para cover nem liberação de perfil/timing.
- Próximo passo já previsto: negativos difíceis, ranking top-1/top-2, margem e abstention; depois Lote 04.2 com subsequência/duração/intro variáveis e mapeamento referência->instrumental.
- Lote 05: letra + referência vocal com fonte/licença e occurrence map.
- Lote 06: alinhamento de referência vocal, validação PT-BR e associação temporal com instrumental.
- Lote 07/07a: scheduler e lead. Scheduler 07a isolado e não integrado; não promover como função completa.
- Lote 08: integração aditiva nas entradas Ao Vivo/Próxima/Pedidos, depois dos gates 04–07.
- Lote 09: corpus autorizado e testes reais em Intel i5/Xeon e perfis AVX2/sem AVX2.
- Pesquisa: w2v-BERT 2.0 Music Lyrics CTC (MIT, candidato para benchmark; ~587 MB INT8, limitações PT-BR e offsets); Turbo-Lyrics (MIT, depende stem vocal, modelo PT treinado para fala); Qwen3-ASR (Apache-2.0, transcrição/checagem, não relógio de canto); Essentia AGPL/NC excluído de produto sem licença; Sylla GPL excluído; pesos de separação vocal sem licença explícita não distribuir.
- Manter score acústico 92/100 até prova real.

## Sequência dos lotes a partir da execução #3183
### Lote 04.1b — Ranking e negativos difíceis
- Casos: progressões comuns, melodias similares mas diferentes, arranjos diferentes, intro variável, ruído, silêncio, áudio curto, durações distintas.
- Avaliar ranking, margem top1-top2 e abstention; sem autoaceite e sem transferir timing.
### Lote 04.2 — Correspondência de covers/subsequência
- Alinhamento local/subsequence, transposição/tempo tolerantes, intro/outro variável, recortes e mudança de duração.
- Produzir mapa referência->playback e confiança; só descoberta/preview até validação.
### Lote 05 — Recuperação da letra e da referência vocal
- Matching de composição, versão e edição; origem/licença; ocorrências e seções; fallback de revisão humana.
### Lote 06A — Benchmark do alinhador cantado
- Comparar w2v-BERT Music Lyrics CTC, Turbo-Lyrics e Qwen3-ASR como auxiliares; benchmark PT-BR cantado, onsets/coverage/drift; não escolher por marketing.
### Lote 06B — Referência vocal -> playback instrumental
- Transferir alinhamento por mapa de subsequência e eventos musicais; recalibrar onset no instrumental; abster quando mapa não for estável.
### Lote 07B — Scheduler incremental e progresso real
- Sessão assíncrona por fonte, estados reais, porcentagem ponderada por etapas/trabalho concluído, resultados parciais validados, play sem bloqueio e scheduler de lead medido. Não usar percentual fictício.
### Lote 08A — Integração Ao Vivo
- Indicador no antigo botão IA, sem navegação à IA geral; tocar enquanto processa; cancelar por videoId/sessionId; preservar sync manual/fallback/layout.
### Lote 08B — Próxima Música + Pedidos
- Pré-processar pesquisa e pedidos; fila, deduplicação/cache, cancelamento e estado; corrigir janela Pedidos trêmula com teste de resize/estabilidade.
### Lote 08C — IA geral separada
- Rótulo IA geral; remover somente pesquisa musical; manter chat/imagem/vídeo e recursos independentes.
### Lote 09A — QA PT-BR/gospel
- Corpus autorizado, variações de interpretação, repetição de refrão, dicção/arranjos gospel, duas anotações e adjudicação.
### Lote 09B — Compatibilidade/eficiência
- Testar Intel i5/Xeon, AVX2 e fallback sem AVX2, CPU/RAM/latência, cache e concorrência, sem degradar player.
### Lote 09C — Teste de palco
- Playback instrumental, troca de faixa, preparação simultânea, lead observado, projeção, sync manual/fallback e relatório.

## Restrições imutáveis
- Branch de trabalho atual: feature/ai-sync-equipe-right; trabalhar Equipe primeiro.
- Não tocar main, não fazer merge, não alterar Android, não reiniciar etapas concluídas.
- Preservar variante Original Left e Equipe Right; depois da validação Equipe, portagem seletiva para feature/ai-sync-original-left e CI própria.
- Não alterar layout/XAML, player, projeção ativa, manual sync/fallback sem lote explícito e antes de testes de regressão.
- Não declarar progresso percentual ou score acústico sem evidências mensuráveis. CI SUCCESS não é validação musical.
- Não presumir imagens/prints ausentes; usar o registro de aceitação e issue #159 onde as 11 capturas e observações estão referenciadas.

## Próxima ação imediata
Executar Lote 04.1b e 04.2 em commits pequenos, sequenciais, na branch Equipe, com pré-registro de escopo, teste estático, CI terminal SUCCESS e anotação do que os testes não demonstram. O próximo lote de integração não deve iniciar antes da base musical ser minimamente comprovada.


## Retomada de CI — falha #3186 e correção do fixture (09/12/2026)
- Run #3186 / 48228215567, SHA `ff1e3cd00854da01b38de2aa578ffd8164e76163`, branch `feature/ai-sync-equipe-right`: `COMPLETED / FAILURE`.
- Job `cloud-worker-tests`: SUCCESS; job `build`: FAILURE no passo `Test cue timeline`. Build principal do app e testes offline Windows passaram; empacotamento e upload foram pulados por causa da falha no teste de timeline.
- Diagnóstico do fixture: o negativo `Features(7)` era uma transposição uniforme do sinal de referência. Como `ArrangementFeatureComparer` testa as 12 transposições, esse dado não era um negativo independente. O fixture foi substituído por chroma determinístico com classes/intervalos variados por segmento, mantendo o caso de transposição separado no comparador já existente.
- Correção limitada a `ArrangementCandidateRankerTests.cs`; sem alteração de produção, XAML, player, projeção, sincronização manual ou fallback.
- O ambiente local desta sessão não possui .NET SDK; a execução final depende da próxima CI Windows. Não declarar 04.1b concluído antes dela.
- Próxima ação: executar CI no SHA de correção; se passar, registrar o resultado e iniciar 04.2. A falha anterior não foi escondida nem contada como sucesso.


## Retomada — paridade Controle Remoto / Ajuda e novos lotes 10A/10B (09/12/2026)
- **Lote 10A — Remote Control Sync Parity**: branch feature/ai-sync-batch-10a; commit inicial 02cbe49a24beae8e0f0af4a534317a20bffc034b, depois atualização do handler remoto 62f91db011a5410e5996a497f66296d0429e055a e interface/status mobile 2333293c87369ddd738accb8ac48aae9eea58e1d + d44615e3889f8cb8b9c04e90b08cd6ad4c2d79ad. Inclui contrato RemoteAiSyncStatusSnapshot, gate de consistência e teste; comando syncstatus; método PublishRemoteAiSyncStatus para o orquestrador publicar snapshot; aba móvel rotulada Sincronização, substituindo o antigo atalho que abria IA geral. **Limite atual:** ainda falta conectar o produtor real do motor ao método de publicação e validar execução em aparelho móvel. O painel deve exibir “aguardando” até receber estado real.
- **Lote 10B — Help & Remote Tutorial Coverage**: branch feature/ai-sync-batch-10b; commits 9e3ea2603f547a0afb81bbe2c9a5e1ddfff03bd5 e 94d8d00ae654485d84f0bd66b414eaefd2ff9d5f. Atualiza MainWindow.Help.cs para separar IA geral e IA musical, adiciona docs/REMOTE_CONTROL_TUTORIAL_2026-12-09.md e tests/remote_sync_help_coverage.py.
- Regra permanente: cada alteração de desktop com equivalente remoto deve incluir a paridade remota no mesmo lote ou dependência explicitamente aberta; Ajuda e tutorial precisam ser atualizados em todo lote funcional.
- O usuário relata três tentativas anteriores sem funcionamento, mas **não testou o controle remoto**; o primeiro teste real no celular continua pendente. Não contar essas tentativas como teste remoto.
- Snapshot de CI ao abrir esta retomada: #3194 e #3195 terminaram FAILURE por CS2001, referência ausente a ArrangementSubsequenceMatcher.cs no csproj. #3193 ainda estava em execução. #3198/#3199/#3200 estavam em execução. Corrigir dependência compartilhada antes de declarar os lotes concluídos.
- Nenhum CI ou build Windows equivale ao teste de aceite real no celular.


## CI ledger adicional — dependências de teste compartilhadas e Lotes 10A/10B (09/12/2026)
- #3193 / 48230401834 — Lote 04.2, commit de correção 362ebc59: COMPLETED / SUCCESS. Confirma o teste sintético de subsequência corrigido; não comprova alinhamento acústico em gravação real.
- #3194 / 48230405389 — Lote 05: FAILURE CS2001 porque o projeto referenciava ArrangementSubsequenceMatcher.cs ausente naquela branch.
- #3195 / 48230412439 — Lote 06A: FAILURE CS2001 pela mesma dependência compartilhada ausente, além dos arquivos do próprio gate de benchmark não presentes no snapshot daquela execução.
- #3198 / 48230628338, #3199 / 48230635146 e #3200 / 48230642036: FAILURE CS2001 por arquivos compartilhados ausentes (ArrangementSubsequenceMatcher e/ou SingingAlignerBenchmarkGate e seus testes). Correções aplicadas adicionando as dependências aos branches antes de novos runs.
- Correções atuais com CI em andamento: #3201 (05, commit fcbb91cf), #3202 (06A, commit be028853), #3206 (07B, commit b5aec9f0), #3207 (09A, commit cd73208e), #3208 (09B, commit 4d4e3ad3). #3203–#3205 foram canceladas pela política cancel-in-progress após novos pushes; não contam como sucesso.
- Lote 10A: branch feature/ai-sync-batch-10a; commits 02cbe49a, 62f91db0, 2333293c, d44615e3 e ajuste de workflow 464e4528. Status remoto implementado como contrato/ponte: snapshot validado, comando syncstatus, painel mobile Sincronização. Ainda falta o orquestrador real chamar PublishRemoteAiSyncStatus; painel fica em “aguardando” até conexão real. Não marcar como integração completa.
- Lote 10B: branch feature/ai-sync-batch-10b; commits 9e3ea260, 94d8d00a, 914af22d, d5382437, c3e00b91 e workflow 80f77946. Atualiza Ajuda/tutorial, copia painel remoto e contrato do 10A para validação conjunta, corrige o verificador antigo que esperava o atalho IA geral e adiciona o gate tests/remote_sync_help_coverage.py à CI.
- Novas execuções: #3209 / 48231976974 para 10A e #3210 / 48231983978 para 10B. Ambas estavam IN PROGRESS/QUEUED no snapshot; aguardar resultado terminal.
- Não há teste remoto do usuário. O primeiro teste real no celular permanece pendente e é obrigatório antes de declarar a função pronta para uso.


## Checkpoint CI e handoff para próxima conversa — 09/12/2026
#3201 lote 05 SUCCESS; #3202 lote 06A SUCCESS. #3209 lote 10A FAILURE e #3210 lote 10B FAILURE devido a expectativa obsoleta em tests/ai_layout_parity.py (exige act('aiopen') no controle remoto). Os testes específicos remote_sync_help_coverage.py e help_coverage.py passaram em #3210. #3208 lote 09B FAILURE NETSDK1022 por Compile duplicado SingingAlignerBenchmarkGateTests.cs. #3206/#3207 ainda não tinham estado terminal confirmado; #3207 reportava falha em Test cue timeline no job build. #3203–#3205 cancelados.

Correções seguintes: verificar estado terminal 3206/3207; atualizar teste legado para nova aba Sincronização sem restaurar atalho de IA geral; remover Compile duplicado; reexecutar 10A/10B/09B; depois ligar o produtor real do orquestrador ao PublishRemoteAiSyncStatus. Não declarar painel remoto funcional enquanto só houver contrato/ponte sem produtor real.

A próxima sessão deve retomar sem reiniciar, consultando os runs e arquivos desta branch. Lotes seguintes: 06B referência vocal→instrumental; 07B scheduler incremental; 08A Ao Vivo; 08B Próxima/Pedidos; 08C IA geral separada; 09A corpus PT-BR gospel; 09B hardware i5/Xeon; 09C teste palco; 11A integração real do status remoto; 11B sessão/revisão/cancelamento; 11C tutorial estados/recuperação; 11D matriz de paridade. Em cada lote, atualizar Windows/controle remoto/Ajuda conforme aplicável, registrar testes e não usar CI como prova acústica.

O usuário nunca testou o controle remoto: três tentativas anteriores do produto falharam antes de haver teste móvel. Sequência de aceite: Windows funcional primeiro, paridade remota em seguida, teste do usuário no celular por último. Não tocar main, não fazer merge, preservar layouts Original/Equipe, não alterar Android fora do escopo, manter score acústico 92/100 até evidência real.

### Complemento de diagnóstico terminal — #3206 e #3207 (09/12/2026)
Consulta posterior confirmou ambos como COMPLETED / FAILURE:
- #3206 / 48231767442 / 07B / SHA b5aec9f01a6dec7bbb6d54f123fb9e047b62d2c8 — erro NETSDK1022: Compile duplicado SingingAlignerBenchmarkGateTests.cs em Lyravoxen.TimelineTests.csproj.
- #3207 / 48231787808 / 09A / SHA cd73208e202e72e1db789dd29d256306930cbdd0 — mesmo erro NETSDK1022, mesmo arquivo duplicado.
- Portanto, o mesmo defeito de projeto afeta 07B, 09A e 09B (#3206, #3207, #3208). Corrigir o csproj na base compartilhada de testes e portar a correção a cada branch isolada; remover apenas o Compile explícito redundante e conferir demais itens repetidos. Não classificar esses lotes como concluídos até CI nova SUCCESS.


## 09/12/2026 — Pré-registro dos lotes 14A–14E (Equipe primeiro)

> Protocolo obrigatório: ler e cumprir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

### Evidência do checkpoint 13C
- CI #3263 / run 48235308774, SHA `0fbe6d9339e82dba6fc7d84ea3f7681a02a09220`, branch `feature/ai-sync-batch-13c-current-session-guard`: `cloud-worker-tests SUCCESS` e `build SUCCESS`.
- Artefatos Equipe publicados: Windows x64 ID 16251822332 (88,231,650 bytes); portable ID 16250619675 (88,228,929 bytes); installer ID 16252044596 (62,692,217 bytes).
- O diff do SHA corrige a declaração de `isCurrentLocalAudio` antes da guarda de sessão. A CI confirma build/testes do pipeline, não sincronização acústica.

### Baseline técnico inspecionado antes de implementar
- `MainWindow.AiPreparationIntegration.cs` publica o feed de descoberta/preparação; o próprio código declara que esse feed não mede validação acústica final e mapeia Lyrics Ready para `awaiting_validation`.
- `AiPreparationCoordinator` faz descoberta de letra/perfis e procura perfil local exato. Não é, por si, um alinhador acústico de canto.
- `AutonomousAlignmentOrchestrator` está configurado como `ShadowOnly` por padrão e só executa adapters elegíveis e confiáveis; nesta inspeção não foi localizado adapter de produção registrado. Fakes de teste não contam como engine real.
- `AutonomousAlignmentContracts.cs` já define bundle/candidato, hash de áudio/letra, identidade da gravação, idioma, duração, timeline, métricas com proveniência, calibração/holdout e gate de promoção. Isso é contrato/validação de evidência, não prova de que uma engine acústica real tenha produzido os dados.
- `SyncProfileStore` mantém perfis isolados por composição/arranjo/revisão e exige correspondência exata para reutilização. Similaridade de arranjo permanece descoberta, não identidade.
- Não foi localizado neste checkpoint um corpus de gravações autorizadas fornecido pelo usuário nem evidência de execução do alinhador em playback instrumental real.

### Escopo registrado — lotes sequenciais

**14A — Acoustic Evidence → Validation State (Equipe)**
- Objetivo: ligar somente um `AlignmentEvidenceBundle` produzido por engine real, confiável e com proveniência verificável à autoridade de validação.
- Gates: identidade exata do áudio-fonte e letra/revisão; hash SHA-256; idioma; duração; origem vocal; cobertura; timeline válida; métricas acústica/temporal/estrutural calibradas; atestado confiável e holdout pré-registrado.
- Resultado sem gates: `awaiting_validation` ou `needs_review`; nunca `ready`, nunca projeção.
- Não criar adapter fake, resultado sintético ou status de progresso artificial.

**14B — Vocal Reference → Instrumental Playback Transfer (Equipe)**
- Objetivo: mapear ocorrências/segmentos da referência vocal para o playback instrumental por subsequência e eventos musicais; recalibrar início/fim no relógio do playback.
- Preservar refrões repetidos, ordem, seção, camada vocal, intro/interlúdio/outro e diferenças de duração.
- Proibir copiar timestamps crus entre gravações. Sem correspondência inequívoca ou confiança calibrada, abster-se e pedir revisão.

**14C — Layout/Theme Regression (Equipe, depois portagem seletiva)**
- Testar Principal/Equipe e Dark/Light sem alterar geometria, posição de navegação, dimensões, logo, abas ou identidade azul/ciano.
- Primeiro validar Equipe. Só então portar seletivamente os arquivos funcionais comuns para `feature/ai-sync-original-left`, preservando XAML/layout Original e criando CI independente.

**14D — Hardware/Runtime Compatibility**
- Validar perfis reais de CPU/arquitetura/RAM/armazenamento, incluindo Intel i5 e Xeon quando disponíveis, x86/x64/ARM conforme suportado e fallback sem AVX/AVX2.
- Sem exigir instruções indisponíveis; medir CPU/RAM/tempo e garantir que o player não seja bloqueado.
- Não declarar matriz real concluída apenas com detecção de capabilities ou fixtures.

**14E — Authorized Recording Acceptance**
- Executar alinhamento e transferência em gravações PT-BR gospel autorizadas, com playback instrumental e referência vocal correspondente; anotações independentes e adjudicação.
- Medir cobertura, erro temporal, mediana, P95, máximo, drift, cedo/tarde, cues perdidos/duplicados e acerto de ocorrências/refrões.
- Registrar hashes, proveniência/licença, equipamento, versão de engine/modelo, parâmetros e resultados. Sem áudio autorizado acessível, registrar bloqueio e não simular aprovação.

### Proteções e ordem
- Trabalhar exclusivamente na branch Equipe informada até validar o lote 14E; depois portagem seletiva para `feature/ai-sync-original-left`.
- Não alterar `main`, não fazer merge, não alterar Android, não mexer nos layouts/XAML, player, projeção ativa, sync manual ou fallback sem escopo estrito e necessidade demonstrada.
- Cada lote: pré-registro, diff mínimo, testes apropriados, leitura dos logs, CI terminal no SHA exato e atualização de retomada/memória. CI SUCCESS não é aceite acústico.
- Não declarar porcentagem. Manter a referência histórica 92/100 apenas como score legado não revalidado; não apresentar como medição atual.
- Dependência externa explícita: o usuário precisa disponibilizar/autorizar gravações de teste para 14E; nenhuma fonte de áudio/licença será presumida.

### Situação no início do ciclo
- 14A–14E: pré-registrados; nenhum deles declarado implementado/concluído por este registro.
- Próxima ação: localizar e integrar o produtor de alinhamento acústico real já disponível no repositório/runtime. Se não existir, registrar a ausência como bloqueio técnico e não preencher a lacuna com adapter simulado.


## 09/12/2026 — Auditoria do produtor real 14A–14E
- Relatório: `docs/SYNC_BATCH_14A_PRODUCER_AUDIT_2026-12-09.md`.
- CI #3263 logs foram lidos. Cloud e Windows SUCCESS; testes D1 usam WAV/stems sintéticos; N7 usa adapters de teste e permanece shadow-only; N6 usa provider falso e o log explicitamente diz que isso não comprova sincronismo real. N8.4a mantém concordância lexical separada de evidência acústica.
- Avisos não bloqueantes da CI: CS8604 em LyricEngineShadowComparisonService.cs:62; CA2014 em WaveAudioMetadataReader.cs:49,62; depreciações Node/punycode; aviso Inno x64. Nenhum erro fatal no run.
- WhisperX é invocado pelo caminho SaveAiSyncDraftProfileAsync com targetVideo.LocalPath e letra; saída lexical/timeline entra em NeedsReview. Não é a referência vocal separada para playback instrumental.
- mVocalToolkit client e parser existem, mas parser é review-only; não foi encontrada chamada no fluxo auditado de SaveAiSyncDraftProfileAsync nem ligação ao orquestrador/status.
- AutonomousAlignmentOrchestrator default ShadowOnly=true; não foi localizado adapter de produção registrado na integração inspecionada. VocalStemManifestValidator valida arquivos existentes, não executa separação. VocalAlignmentComparisonService compara timelines já geradas, não as cria nem transfere timestamps.
- Decisão: 14A BLOQUEADO para promoção produtiva até existir adapter real + trust provider + evidência calibrada; 14B BLOQUEADO até existir mapa vocal→instrumental; 14C pendente de captura visual; 14D parcial (capability detection sem matriz física); 14E aguarda corpus autorizado e anotações.
- Nenhuma engine, layout, player, projeção, sync manual/fallback, Android ou main foi alterado. Nenhum lote 14 foi declarado concluído.


## Pré-registro 14A.1 — integridade do manifesto WhisperX (09/12/2026)

**Intenção:** tornar verificáveis os hashes do worker local e do diretório de pesos antes de criar qualquer adapter de produção. Este sublote não promove sincronização, não cria trust provider de benchmark e não altera a rota WhisperX existente.

**Baseline que deve permanecer:** preparação WhisperX opcional/offline; worker local recebe áudio + letra; perfil gerado continua NeedsReview; player, sincronismo manual, projeção e fallback permanecem inalterados. Manifestos antigos podem continuar sendo lidos pela rota experimental atual, mas não podem obter a nova atestação sem hashes completos.

**Arquivos planejados:**
- `tools/whisperx-aligner/verify_model.py`: incluir hash SHA-256 do script de worker no manifesto de verificação.
- `tools/whisperx-aligner/prepare_whisperx_pt.ps1`: passar caminho do `align.py` para a verificação offline.
- `src/Lyravoxen.Desktop/Services/WhisperXRuntimeAttestationValidator.cs` (novo): validar hash agregado, quantidade/bytes de pesos, hash do worker, modelo/idioma/device/offline e caminho exato.
- `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` e `Program.cs`: teste de integridade com diretório/script temporários e rejeição após alteração de arquivo.

**Fora do escopo:** `MainWindow.xaml*`, `MainWindow.AiSyncProfiles.cs`, `MVocalToolkitClient`, player, Holyrics, remoto, layouts, controles, SyncProfileStore, cues, motor ativo, `main`, Android e branch Principal.

**Compatibilidade:** método novo e opt-in; não endurecer o leitor de manifesto legado nesta subetapa, não invalidar configuração atual e não substituir WhisperX. A nova atestação só será aceita para manifesto produzido com hashes; ausência/hash divergente => não atestado.

**Aceite:** teste de hash válido passa; alteração de peso/script, contagem/bytes divergentes, modelo/idioma/device/offline incorretos ou hash ausente falham fechados; build Windows e testes offline/linha do tempo passam; diff confirma zero mudança em layouts/fluxos atuais. Mesmo com CI verde, não declarar alinhamento acústico validado. 14A segue incompleto até adapter real, trust provider independente e benchmark calibrado.


## 09/12/2026 — Fechamento CI #3265 / sublote 14A.1

- Branch Equipe: `feature/ai-sync-batch-13c-current-session-guard`.
- Commit funcional: `647cbb0e163e8be586416bfdf8908f587d4ef4fd` — `fix(sync): harden WhisperX manifest fingerprint edge cases`.
- CI #3265 / run 48239365412: COMPLETED / SUCCESS; `cloud-worker-tests` SUCCESS; `build` SUCCESS. CI #3264 / run 48238595967 também SUCCESS.
- Artefatos #3265 publicados e verificados: Windows x64 ID 16254092009, 88,235,500 bytes, SHA-256 `c73acadfeb75a9118e74fd2da8ee23fa8550f739c42e2fa71ada2dc4cf40c6a7`; Portable ID 16253907298, 88,233,452 bytes, SHA-256 `9f60950bfe893258261b8667632a314106dd634f1120f4de1692cb1a420d08f1`; Installer ID 16254107127, 62,706,073 bytes, SHA-256 `0774afdb181899b1218fd1082cab888e23c5514d85e2e23b09b126b8e7e72346`.
- 14A.1 implementado: `WhisperXRuntimeAttestationValidator` valida modelo/idioma/device/offline, caminho exato, SHA-256 agregado dos pesos, quantidade/bytes, SHA-256 do `align.py`; rejeita pesos/worker alterados e diretório vazio. `verify_model.py` grava o hash do worker e o script PowerShell passa `--worker-script` no OfflineVerify. Testes C# e Python passam.
- 14A.1 é integridade local do payload, NÃO assinatura independente, NÃO trust provider de produção, NÃO calibração e NÃO prova de sincronização acústica. O parser/alinhador real ainda não está ligado à autoridade de validação/projeção.
- CI logs mantêm N6 bloqueado sem trust provider configurado; o teste com provider falso explicitamente não comprova sincronismo real. D1 usa WAV/stems sintéticos. N7 usa adapters de teste e permanece shadow-only. Nenhum áudio PT-BR autorizado foi alinhado nesta CI.
- Avisos não bloqueantes: CS8604 em `LyricEngineShadowComparisonService.cs:62` e `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1191,1521,1536,1544,1804,1839`; CS8629 em `MainWindow.LyricsEditor.cs:988`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2977,3274,4708`; CS8604 em `MainWindow.Requests.cs:387`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Não foram corrigidos por estarem fora do escopo desta subetapa.
- O diff funcional da subetapa toca somente validator WhisperX, scripts/manifesto e testes; nenhum XAML/layout, player, projeção, sync manual, fallback, Android ou main foi alterado.
- Reclamações e aceite foram relidos em `docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md` e issue #159. Os três ciclos anteriores de "pronto para teste real" não são aceites como validação. Commit de UI `8487aab` é ancestral do checkpoint #3263; não reiniciar nem descartar o trabalho visual anterior.
- Próxima ação: 14A.2 — implementar trust provider independente com licença/hash/revisão de código e pesos e benchmark/holdout calibrado; somente então registrar adapter de produção. 14B precisa extrator musical de alta resolução e mapa temporal de subsequência vocal→instrumental. 14C requer captura visual/manual; 14D matriz física; 14E aguarda gravações autorizadas e anotações independentes.
- Não declarar percentual. Score histórico 92/100 continua legado não revalidado. Não usar CI/build como aceite musical.



## Pré-registro de continuidade após CI #3266 — sequência 14A.2–14E
> Protocolo obrigatório: ler e cumprir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

## 09/12/2026 — Pré-registro do próximo ciclo após CI #3266 (14A.2 / 14B / 14C)
- Pedido do usuário: avançar com mais lotes após informar que a CI #3266 concluiu com sucesso.
- Confirmação do marco anterior: commit 26c5f40486eb90251022345221b7ee42c88cd635 está na branch feature/ai-sync-original-left; run #3266 / 48240268699 COMPLETED / SUCCESS, com cloud-worker-tests e build SUCCESS. Artefatos ativos: Principal Windows x64 ID 16254103122 (88,188,542 bytes), portable ID 16254113202 (88,186,433 bytes) e installer ID 16254547587 (62,670,844 bytes). A portagem preservou o layout Principal e não mexeu em main.
- Equipe permanece na branch feature/ai-sync-batch-13c-current-session-guard, HEAD observado e6552b48dd8f4b75f96fd88caa78f7f4bb08f87e. Não sincronizar branches por merge/cherry-pick amplo.
- Marco tecnicamente validado: sublote 14A.1 (integridade local do manifesto/pesos/worker WhisperX) validado na Equipe #3265 e na Principal #3266. Isto NÃO é trust provider independente, licença assinada, benchmark calibrado, validação acústica ou sincronismo real.
- Próxima sequência (Equipe primeiro, conforme pré-registro):
  1. 14A.2 — Auditoria/contrato de confiança independente: mapear proveniência e licenças de código/modelo, hashes exatos, revisão aprovada, origem do manifesto e proteção contra autoatestação. Não criar provider de produção que confie em valores informados pelo próprio adapter. Antes de implementar, verificar se existe raiz de confiança verificável (assinatura/manifesto publicado ou allowlist com revisão e hash); sem isso, deixar fail-closed/documentado e não inventar assinaturas.
  2. 14A.3 — Integração opt-in da atestação WhisperX: auditar WhisperXSetupService.IsValidOfflineManifest e seus chamadores; adicionar validação completa apenas ao novo caminho atestado, preservando rota legada/instalação existente e mantendo NeedsReview. Não bloquear nem invalidar automaticamente instalações antigas sem migração compatível.
  3. 14B.1 — Contrato de mapa vocal→instrumental: identidade separada dos dois áudios, anchors/eventos musicais e mapa monotônico de subsequência, com ocorrências/seções, intro/interlúdio/outro e abstention. Não construir timing linear por duração nem copiar timestamps crus.
  4. 14B.2 — Extrator/Matcher de alta resolução: primeiro auditar dependências existentes; implementar somente em paralelo e com licença/runtime compatíveis, testes determinísticos numéricos e sem promover cues.
  5. 14C — Regressão visual Principal/Equipe e Dark/Light: sem alterar geometria, XAMLs ou navegação; automatizar inspeção possível e registrar o que exige captura/teste físico.
  6. 14D/14E permanecem condicionados a hardware e gravações autorizadas com anotações humanas; não fabricar resultados.
- Baseline a preservar: WhisperX atual opcional/offline; setup legado; engines e serviços existentes; perfil NeedsReview; sync manual; fallback; player; cues; projeção; remoto; Dark/Light; Principal à esquerda e Equipe à direita; nada de main, Android, ArteMica ou quizzes.
- Arquivos candidatos para auditoria antes do 14A.2: WhisperXSetupService.cs, WhisperXRuntimeAttestationValidator.cs, TechnologyEngineRegistry.cs, AutonomousAlignmentContracts.cs, AutonomousAlignmentOrchestrator.cs, WhisperXForcedAlignmentClient.cs, scripts verify_model.py/align.py e testes offline correspondentes. Não modificar outros componentes sem dependência demonstrada.
- Fora do escopo: troca de engine ativa, registro de adapter de produção sem trust provider real, promoção de resultado para ready/projeção, XAML/layout/player/Holyrics, sync manual/fallback, main, Android e variantes não-alvo.
- Testes do próximo ciclo: preservar testes existentes e adicionar testes negativos para assinatura/allowlist/hash/licença ausente ou divergente, manifesto antigo, caminho alterado, worker/pesos alterados, migração fail-closed; contratos de mapa monotônico/não-monotônico, gaps, repetição de refrão, intro diferente, áudio de origem divergente e abstention. Sintéticos comprovam apenas contrato/aritmética.
- Estado: 14A.1 validado em Equipe e Principal; 14A produtivo BLOQUEADO até trust provider independente e evidência calibrada; 14B BLOQUEADO para uso musical até mapa e corpus; 14C pendente de captura visual; 14D parcial sem matriz física; 14E bloqueado por falta de gravações autorizadas/anotações.
- Score acústico: não atualizar; 92/100 é legado não revalidado. Nenhum percentual funcional novo foi medido.
- Próxima ação imediata: auditar APIs/artefatos já existentes e histórico de licenças/manifestos; implementar somente o menor sublote com raiz de confiança verificável. Se não houver essa raiz, concluir diagnóstico/contrato e reportar bloqueio em vez de fabricar trust provider.



## 09/12/2026 — 14A.2: política fail-closed independente e CI #3268 pendente
- Pedido: avançar mais lotes após CI #3266 SUCCESS; preservada ordem Equipe primeiro.
- Diagnóstico: TechnologyEngineRegistry permanece metadata-only; não há provider independente de produção no src para IAlignmentEngineTrustProvider/IAlignmentEvidenceTrustProvider. A integridade local 14A.1 não autentica procedência.
- Implementação 14A.2 enviada na branch Equipe feature/ai-sync-batch-13c-current-session-guard:
  - commit b437b563e518f6f924cde63d8ee77c45f2b567b8: adiciona WhisperXTrustPolicy, WhisperXTrustDecision e WhisperXIndependentTrustPolicy.Evaluate no WhisperXRuntimeAttestationValidator.cs.
  - commit 1683e8e09d1620e89a42e6be5f7258194db0794a: adiciona testes OfflineTests para raiz ausente, engine não listada, allowlist coincidente, hash divergente e licença divergente.
  - Política exige trust root externo provisionado e allowlist independente por engine com hashes exatos de código/modelo e par de licenças; sem configuração, falha fechado. Não há allowlist de produção embutida e o adapter não aprova a si próprio.
- CI #3268 / run 48304853610, SHA 1683e8e09d1620e89a42e6be5f7258194db0794a: status QUEUED e cloud-worker-tests depois IN_PROGRESS no último check; job 148306449544. Não há conclusão terminal; logs deram BlobNotFound e não foi possível ler conteúdo. Não declarar 14A.2 concluído.
- Diff de implementação nesta etapa: WhisperXRuntimeAttestationValidator.cs e OfflineTests/Program.cs; sem alteração de engines ativas, setup, player, UI, layouts, manual sync, fallback, projeção, Holyrics, Android ou main.
- Auditoria 14B: LocalAudioFingerprintService gera apenas 12/48 segmentos chroma e declara explicitamente candidate-only; ArrangementFeatureComparer usa DTW com banda limitada em 48 segmentos, também candidate-only. Isso é grosseiro para mapear palavra/sílaba e não constitui mapa vocal→instrumental. Nenhum ArrangementSubsequenceMatcher.cs encontrado nesse branch (fetch 404), portanto não inventar classe existente.
- Próximos passos após CI #3268:
  1. Ler logs completos e status terminal; corrigir somente falhas reais.
  2. Se CI verde, fechar 14A.2 como gate fail-closed de infraestrutura (não como provider de produção nem aceitação de engine).
  3. Implementar 14A.3 opt-in no WhisperXSetupService: integrar atestação ao caminho novo, preservando IsValidOfflineManifest legado e estado NeedsReview; não mudar compatibilidade existente.
  4. 14B.1 criar contratos puros para identidade separada de vocal/playback, anchors, segmentos monotônicos, gaps, ocorrências/seções e abstention; não copiar timestamps crus nem usar proporção linear de duração.
  5. 14B.2 só depois auditar dependências/licenças e implementar extrator de maior resolução em paralelo, sem aplicação de cues.
- Baseline imutável: engines existentes, WhisperX local/offline legado, sync manual, fallback, player, cues e projeção ativos; Principal e Equipe; Dark/Light. Não tocar main, Android ou outros projetos.
- Score acústico permanece sem atualização; 92/100 é legado não revalidado. Nenhum teste sintético é aceite musical.



## 09/12/2026 — Subsequência 14A.3 enviada; aguarda CI combinada
- Após implementação 14A.2, foi adicionado ponto de entrada opt-in em WhisperXSetupService.TryValidateAttestedOfflineManifest, chamando WhisperXRuntimeAttestationValidator.TryValidate. Commit: 6ddd298bd3359fc45b9d7bd6852a38cca5a85922.
- O método legado WhisperXSetupService.IsValidOfflineManifest não foi alterado. IsPrepared, PrepareAsync, settings, player, engine selecionada, perfil NeedsReview, sync manual, fallback e projeção não foram modificados.
- Testes adicionais enviados no commit 7c60e1a93826477d1e3befc668c7f408566c9d0a: manifesto legado continua válido pelo verificador antigo, mas falha no novo gate por fingerprint ausente; manifesto completo com hashes de modelo/worker passa no gate opt-in.
- CIs: #3268 / run 48304853610 foi criada no SHA 1683e8e; cloud-worker-tests IN_PROGRESS no último check. O job chegou ao passo Install Playwright Chromium após todos os gates anteriores SUCCESS; pendiam public request form, mobile remote e post steps. BlobNotFound impediu leitura de logs, não significa falha.
- Os commits 6ddd298 e 7c60e1a foram enviados depois da criação da #3268; portanto #3268 NÃO valida esses commits. É necessário observar eventual workflow cancel-in-progress e executar CI no HEAD final da branch.
- Diff funcional de 14A.2/14A.3: somente WhisperXRuntimeAttestationValidator.cs, WhisperXSetupService.cs e OfflineTests/Program.cs; sem mudanças na rota ativa ou em arquivos de UI/layout.
- 14A.2 status: implementação do gate fail-closed pronta para CI; sem trust root/allowlist provisionados em produção, então nenhuma engine é declarada confiável.
- 14A.3 status: implementação opt-in pronta para CI; compatibilidade legada testada no código, mas ainda não validada por CI terminal.
- Próxima ação: consultar HEAD e workflows; confirmar CI SUCCESS do SHA final ou diagnosticar/corrigir somente logs de falha. Em seguida, seguir para 14B.1 (contrato temporal vocal→instrumental), sem inferir timing por similaridade grosseira.



## 09/12/2026 — Revisão corretiva do 14A.2 e estado CI #3272
- A primeira implementação 14A.2 (commits b437b56 e 1683e8e) adicionou allowlist local fail-closed, mas revisão constatou que não havia raiz externa provisionada nem consumidor operacional no orquestrador. Para não deixar um mecanismo de aparência de confiança sem raiz real, foi removida a política e seus testes.
- Commits de retirada: b853593f8831a2262eb1c932747b922c0f453634 (remove política de trust não conectada); d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b (remove testes correspondentes). A atestação local 14A.1 e a integração opt-in 14A.3 foram preservadas.
- 14A.2 fica BLOQUEADO para provider de produção até que uma raiz criptográfica independente seja provisionada (chave pública/assinatura verificável ou allowlist revisada, externa à configuração do adapter) e integrada ao consumidor real. Não inventar assinatura nem declarar allowlist configurada.
- 14A.3 ainda está no branch HEAD e inclui TryValidateAttestedOfflineManifest opt-in e testes de compatibilidade: manifesto legado passa no validador antigo; manifesto legado sem fingerprints não obtém atestação; manifesto com hashes corretos passa no caminho novo. A CI #3268 foi cancelada porque pushes posteriores acionaram cancel-in-progress; seus jobs cloud/build aparecem CANCELLED, não é falha do código e não valida o HEAD.
- Novo workflow #3272 / run 48305207122 foi criado para SHA d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b. No último check, cloud-worker-tests IN_PROGRESS (job 148307716974); build ainda não havia concluído. Aguardar status terminal e logs. Não declarar 14A.3 concluído até CI SUCCESS no SHA exato.
- O ciclo deve separar três estados: (a) integridade local de payload 14A.1 = implementada Equipe/Principal; (b) integração opt-in 14A.3 = código enviado, aguardando CI; (c) trust provider independente 14A.2 = bloqueado por ausência de raiz externa.
- Baseline não mudou: WhisperX legado opcional/offline, rota ativa, NeedsReview, engines, player, cues, projeção, sync manual, fallback, remoto, Principal/Equipe e Dark/Light intactos. Sem main, sem Android, sem merge.
- Próxima ação: validar #3272; depois 14B.1 contrato de mapa vocal→instrumental com fonte vocal e playback como gravações distintas, anchors musicais e mapa monotônico com gaps/ocorrências e abstention; sem timestamps crus ou alinhamento linear por duração.
- Score acústico permanece sem atualização; 92/100 é legado não revalidado. Nenhuma CI/fixture é validação musical real.



## 09/12/2026 — Correção de CI #3272 e nova validação #3273
- CI #3272 / run 48305207122 (SHA d59d6556a3aed3b8e24577a1d9b3ab8b13b60f1b) terminou FAILURE em Test offline media service; build foi SKIPPED. Logs exatos: Program.cs continha referências residuais a WhisperXIndependentTrustPolicy/WhisperXTrustPolicy (CS0103/CS0246) após a retirada deliberada da proposta de trust policy sem raiz externa. Não foi falha do validador 14A.1 nem da integração opt-in.
- Corrigido somente tests/Lyravoxen.OfflineTests/Program.cs, removendo o bloco residual de 2.346 caracteres. Commit: 4b385b3bd1fa6586aae6180928c2ab21740de319.
- CI #3273 / run 48305478796 foi iniciada no SHA exato 4b385b3. No último check: cloud-worker-tests IN_PROGRESS, job 148308649496, passo Test offline media service IN_PROGRESS; passos anteriores de continuidade e setup .NET SUCCESS. Ainda sem resultado terminal.
- 14A.2 continua BLOQUEADO para provider de produção até haver raiz criptográfica independente provisionada e ligada a consumidor real. A proposta in-code foi removida e não deve ser ressuscitada sem raiz real.
- 14A.3 permanece no branch como método opt-in TryValidateAttestedOfflineManifest em WhisperXSetupService, preservando IsValidOfflineManifest legado. Seus testes cobrem manifesto legado aceito no caminho antigo, legado recusado como atestação e manifesto com hash/model worker completo aceito. Aguardando #3273 para validação.
- 14A.1 (integridade local) continua validada na Equipe #3265 e Principal #3266. Não é autenticidade independente nem prova acústica.
- Diff corretivo: somente OfflineTests/Program.cs. Sem engines, setup legado, player, UI/layout, manual sync, fallback, projeção, remoto, Android ou main.
- Próxima ação: aguardar resultado terminal de #3273; ler log se falhar. Se SUCCESS, encerrar 14A.3 como integração opt-in de infraestrutura e avançar para 14B.1 (contratos de mapa vocal→instrumental) antes de 14B.2.
- Score acústico não atualizado; 92/100 permanece legado não revalidado. CI, testes sintéticos ou build não são aceite acústico.



## Pré-registro — Lote 14B.1: contratos puros de mapa vocal→instrumental (09/12/2026)
> Protocolo obrigatório: ler e cumprir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

- Intenção do usuário: avançar lotes da inteligência de sincronização sem regredir funções existentes.
- Baseline pesquisado: LocalAudioFingerprintService/ArrangementFeatureComparer operam com chroma de 48 segmentos e DTW candidate-only; não entregam resolução para cues por palavra. VocalAlignmentComparisonService só compara timelines prontas e exige revisão humana. WordCue contém SectionId, OccurrenceId e Layer, identidades que devem ser mantidas sem copiar StartSeconds/EndSeconds de uma gravação para outra.
- Objetivo restrito: adicionar contratos puros e validador estrutural para relacionar duas identidades de áudio independentes (referência vocal e playback instrumental) por âncoras musicais observadas e segmentos monotônicos de subsequência.
- Tipos propostos: identidade da gravação (SHA-256, duração, origem/proveniência, função vocal/playback); âncora de referência e de playback (intervalo/evento, SectionId, OccurrenceId, Layer); par de âncoras; segmento de mapeamento com intervalos independentes, status mapped/unmatched e justificativa; bundle com versão, ambas as gravações, parâmetros e fonte da evidência; decisão Valid/Abstain com reason codes.
- Regras: não aceitar hashes iguais como substituto de identidade completa; timestamps precisam estar dentro da duração do áudio correspondente; âncoras e segmentos precisam progredir monotonamente nos dois domínios; permitir gaps explicitamente não mapeados; ocorrências repetidas têm IDs distintos; não atravessar seção/ocorrência/camada; mapa vazio, conflitante, invertido, ambíguo ou sem evidência suficiente resulta em Abstain. Nenhuma regra gera timing de palavra.
- Proibido: mapeamento linear por razão de duração, copiar timestamps crus, inserir/alterar WordCue, promover perfil, modificar engine, orquestrador, player, UI, XAML, projeção, Holyrics, controle remoto, sync manual ou fallback.
- Arquivos planejados: novo Models/VocalToInstrumentalMapContracts.cs; novo Services/VocalToInstrumentalMapValidator.cs; adicionar referências e testes ao TimelineTests csproj/Program.cs. Nenhuma alteração em outros arquivos além dos docs e harness diretamente ligado.
- Testes determinísticos: validade monotônica, gaps explícitos, intro/outro diferentes, repetição de refrão por OccurrenceId, rejeição de regressão source/target, segmentos fora da duração, hashes inválidos, identidade misturada, cross-section/layer e bundle sem segmentos/âncoras. Fixtures provam só contratos/aritmética, não matching musical real.
- Critério de aceite: diff mínimo; TimelineTests/CI Cloud e Windows build SUCCESS no SHA exato; confirmar zero alteração no fluxo ativo. 14B.1 é somente contrato, não implementação de extrator/matcher nem aceite musical.
- Próxima etapa separada: 14B.2 auditar/licenciar modelo/engine e construir extrator de alta resolução em paralelo após o contrato. Permanecem 14E e validação real condicionados a gravações PT-BR autorizadas e anotações humanas.



## 09/12/2026 — Correção de escopo 14A.3 e CI #3273
- Revisão verificou que TryValidateAttestedOfflineManifest era apenas wrapper interno sem consumidor operacional, e os testes pretendidos de integração não estavam presentes na versão efetiva de Program.cs da branch. Para evitar API morta ou declarar compatibilidade não testada, o wrapper foi removido.
- Commit de remoção: 2cce17db332a96914e458a36ca0726fa469beffd (WhisperXSetupService.cs). IsValidOfflineManifest e PrepareAsync continuam intactos. 14A.3 retorna a PENDENTE para integração ponta a ponta, com pré-registro próprio exigido antes de recomeçar.
- A CI #3273 / run 48305478796 foi iniciada no SHA anterior 4b385b3bd1fa6586aae6180928c2ab21740de319; Cloud SUCCESS, inclusive offline tests e mobile remote page. Build Windows estava em teste transacional offline, ainda IN_PROGRESS no último check. O commit 2cce17d foi enviado durante a execução e portanto #3273 não valida o HEAD novo.
- Aguardar estado terminal de #3273; se o push cancelar, tratar CANCELLED e criar uma nova CI para o HEAD final. Não assumir build/artefatos sem confirmação.
- Estados corretos: 14A.1 integridade local de payload validada Equipe #3265 e Principal #3266; 14A.2 provider independente de produção BLOQUEADO por ausência de raiz confiável externa; 14A.3 integração completa PENDENTE; CI #3273 Cloud SUCCESS e build ainda sem conclusão no checkpoint.
- Não alterar IsPrepared, PrepareAsync, manifesto legado, engines, NeedsReview, player, cues, projeção, manual sync, fallback, remoto, UI, layout, Android ou main.
- Próxima ação após CI terminal: escolher entre (a) pré-registrar implementação completa 14A.3 com consumidor real e teste de migração, ou (b) priorizar 14B.1 (contratos de mapa vocal→instrumental) como pré-registrado em 6bd39f3d4c5c3844aae1e1658cd725aba11dfa20. Não reintroduzir wrapper sem integração.
- Sem alteração de score acústico ou percentual. 92/100 segue valor histórico não revalidado.


## 09/12/2026 — Estado do ciclo ao pausar commits concorrentes
- CI #3274 / run 48306056496: head SHA 2cce17db332a96914e458a36ca0726fa469beffd, branch feature/ai-sync-batch-13c-current-session-guard. Job cloud-worker-tests 148310701514 IN_PROGRESS; até último snapshot, passos offline, continuidade, Help/remote parity, static C#, AI technology parity, source assets, WhisperX, Qwen3, Cloudflare, Playwright e formulário público estavam SUCCESS. Test mobile remote page estava IN_PROGRESS; não havia terminal cloud result nem build job/artefatos.
- CI #3273 / run 48305478796: cloud-worker-tests SUCCESS, build CANCELLED devido pushes posteriores; sem artefatos. CI #3272 / run 48305207122: cloud falhou por resíduos de testes 14A.2 com tipos removidos; corrigido em commit 4b385b3.
- Corrigido Program.cs removendo referências residuais a WhisperXIndependentTrustPolicy e WhisperXTrustPolicy no commit 4b385b3.
- A função opt-in 14A.3 foi retirada para evitar API interna sem consumidor operacional: commit 2cce17db332a96914e458a36ca0726fa469beffd. WhisperXSetupService.IsValidOfflineManifest e PrepareAsync não foram alterados. 14A.3 está pendente de projeto/integração ponta a ponta.
- A política experimental 14A.2 foi removida por não existir raiz criptográfica independente de produção. 14A.2 continua bloqueado até provisão externa verificável e integração num consumidor real.
- 14A.1 permanece implementado/validado na Equipe #3265 e na Principal #3266; integridade local não é autenticidade, calibração ou sincronismo musical.
- Não enviar commits enquanto #3274 estiver ativa para não acionar cancel-in-progress. Próxima ação: verificar conclusão da etapa móvel, cloud e build Windows #3274; se terminal SUCCESS, verificar artefatos. Se permanecer indefinida ou cancelada, diagnosticar workflow/runner sem atribuir falha ao código.
- Próximo lote funcional após estabilidade da CI: 14B.1 (contrato puro de mapa temporal referência vocal para playback instrumental), pré-registrado nos docs, mas ainda não implementado. Deve usar gravações distintas, âncoras musicais, monotonicidade, gaps, SectionId/OccurrenceId/Layer e abstenção; não copiar timestamps nem gerar cue.
- Preservar engines, setup legado, perfil NeedsReview, player, cues, projeção, sync manual, fallback, remoto, layout Principal/Equipe e Dark/Light. Sem main, merge, Android ou projetos paralelos.
- Sem score acústico novo, sem percentual inventado; 92/100 é legado não revalidado.

## 09/12/2026 — CI #3274 final SUCCESS / Equipe
- Run #3274 / ID 48306056496 / head funcional SHA 2cce17db332a96914e458a36ca0726fa469beffd / branch feature/ai-sync-batch-13c-current-session-guard. Run COMPLETED / SUCCESS; cloud-worker-tests 148310701514 SUCCESS; build 148311738979 SUCCESS.
- Cloud passou continuidade, testes offline, Help, paridade do remoto, static checks C#, AI technology parity no layout, assets/payload AI, WhisperX, Qwen3, Cloudflare Worker, formulário público e página remota móvel.
- Windows passou geração de ícone/splash, transactional offline tests, inferência real Qwen3 offline, NuGet restore, Rust/Cargo, compilação native adblock, build, verificação de assets/payload, bundle de engine nativa, download/bundle de uBlock Origin Lite Edge, cue timeline, portable ZIP, instalador Inno Setup e verificação dos três artefatos.
- Artefatos publicados e ativos: Windows x64 ID 16286272547, 88,235,598 bytes; portable ZIP ID 16287090289, 88,234,197 bytes; installer ID 16285813165, 62,698,083 bytes. Todos expired=false.
- Warning não significa falha: permanecem depreciações Node/punycode e avisos de análise estática previamente anotados; todos os gates obrigatórios passaram.
- CI #3272 falhou por teste residual de tipos removidos, corrigido; #3273 e a execução de teste associada foram canceladas por pushes concorrentes. #3274 é a validação terminal limpa e bem-sucedida do estado funcional após correção/reversões.
- 14A.1 permanece validado Equipe (#3265) e Principal (#3266). 14A.2 provider independente de produção permanece BLOQUEADO pela ausência de raiz de confiança criptográfica externa. 14A.3 integração do attestation no setup continua PENDENTE, pois wrapper sem consumidor operacional foi retirado.
- Não confundir o SUCCESS geral da CI com aceitação acústica. Não houve gravação vocal + playback instrumental autorizada nem medição acústica nova. Score histórico 92/100 continua legado não revalidado; nenhum percentual novo.
- Próximo lote aprovado para execução conforme pré-registro: 14B.1 — contratos puros de mapa vocal→instrumental em Models/Services e TimelineTests. Separar identidade da referência vocal e do playback; âncoras musicais em ambos; segmentos monotônicos; gaps explícitos; section/occurrence/layer; abstenção fail-closed. Não copiar timestamps nem proporção linear de duração; não integrar a cues, player, engine, UI ou projeção.
- Manter Equipe primeiro; após validação, preparar portagem seletiva para Principal sem alterar seu layout. Sem main, merge, Android ou projetos paralelos.

## Pré-registro — implementação 14B.1 (09/12/2026)
> Antes de continuar, leia AGENTS.md e siga o protocolo obrigatório do repositório.

- Pedido confirmado: avançar os lotes da IA de sincronização.
- Decisão aprovada nesta etapa: implementar somente contratos puros de mapa vocal→instrumental, sem conectar a engines nem alterar fluxo ativo.
- Arquivos de código planejados: src/Lyravoxen.Desktop/Models/VocalToInstrumentalMapContracts.cs, src/Lyravoxen.Desktop/Services/VocalToInstrumentalMapValidator.cs, tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj, tests/Lyravoxen.TimelineTests/Program.cs.
- Contrato: identidade independente de gravação de referência vocal e gravação playback instrumental (SHA-256, duração, papel, origem, proveniência); âncoras musicais com tempo em cada gravação e SectionId/OccurrenceId/Layer; pares de âncoras; segmentos de subsequência com faixas separadas nos dois domínios; gaps explícitos; versão do mapa; resultado Valid/Abstain com reason code.
- Validação: hashes hex SHA-256; durações e tempos finitos/positivos e dentro dos áudios respectivos; âncoras e segmentos com monotonicidade estrita em ambos domínios; bounds e progressão de ocorrência; não permitir atravessar SectionId/OccurrenceId/Layer; aceitar gaps não mapeados explícitos; exigir ao menos dois pares de âncoras correspondentes; conflito/ambiguidade, identidade faltante, domínio invertido, sequência vazia/inconsistente retorna abstention.
- Não é aceito: proporção linear de duração, copiar timestamps do vocal para o instrumental, gerar WordCue, alteração em cues/projeção/player, engine ativa, orchestrator, UI/XAML, controle remoto, sync manual ou fallback.
- Testes: mapa monotônico; gap antes/depois/entre segmentos; repetição de refrão em ocorrências distintas; intro diferente sem linear scaling; rejeitar hash inválido, duração inválida, timestamp fora dos limites, regressão source/target, pares duplicados, segmento invertido/sobreposto, section/layer/occurrence misturados e mapa sem anchors; abster em qualquer ambiguidade.
- Critério: TimelineTests e CI Cloud + Windows build SUCCESS na branch Equipe no SHA exato; revisar diff com arquivos limitados aos 4 planejados. Testes provam apenas estrutura do mapa e aritmética, não alinhamento acústico nem sincronismo musical.
- Depois: 14B.2 é separado e requer auditoria de dependências/licenças e extractor de alta resolução em shadow mode; aceite musical exige corpus autorizado vocal/playback com anotação humana. Em seguida portagem seletiva para Principal, com CI e quatro entregáveis oficiais conforme política de releases.

## 09/12/2026 — 14B.1 implementação enviada, aguardando CI
- Novos contratos em Models/VocalToInstrumentalMapContracts.cs: recording identities separadas VocalReference/InstrumentalPlayback; hash SHA-256, duração, source/provenance; MusicalAnchor; AnchorCorrespondence; segmentos em eixos separados com flag mapped/unmapped + reason; bundle schema v1; status Valid/Abstain.
- Validador Services/VocalToInstrumentalMapValidator.cs verifica independent recording ID/hash, papéis, hashes e durações; anchors com tempo nos limites; monotonicidade estrita nos dois eixos; musical identity SectionId/OccurrenceId/Layer/EventKind; evidência/matching method; segmentos dentro dos dois domínios sem overlap/regressão; motivo obrigatório para gaps; exige dois anchors; mudanças de section/occurrence/layer requerem separação por gap. É validação estrutural, não reconhecimento acústico.
- TimelineTests csproj inclui os dois arquivos novos; Program.cs tem testes para mapa monotônico/gap, intro/outro diferentes sem ratio linear, repeated chorus occurrences, regression em vocal e playback, overlap, hash inválido, mesmo audio identity, anchor fora de bounds, musical identity mismatch, gaps sem reason, anchors ausentes, null map e transição de occurrence sem gap.
- Commits funcionais: a87b1f188cfb46bf42dde4fae72de027dcf1f8a6 (contracts), b75910a1b821779c75bec37a9b445e865ba91659 (validator), 55d397bcd04bcdd1503769b1c9545009beaab874 (csproj), 60b074a9a30433dbb74472c5832f10e14c8ddd91 (tests), 99c6b41c5103cb3385caf228ab7e4a17b75da62a (require segment identity transition separation), 5a54d9365626f42ebc549b37d49566173e750f3d (negative transition test).
- Compare desde baseline pós-14A SHA 2cce17db: 9 arquivos totais, dos quais 4 de código/harness planejados e 5 docs de continuidade/trigger de CI. Nenhum XAML/UI/player/engine/orchestrator/cue generation/projection/manual sync/fallback foi alterado.
- HEAD da branch Equipe no último check: 5a54d9365626f42ebc549b37d49566173e750f3d. Próxima ação: iniciar e validar CI # de push, verificar Cloud + Windows build e TimelineTests; corrigir somente falhas reais. Ainda não validado por CI neste registro.
- 14B.1 é apenas contrato estrutural; não significa que há extractor/matcher musical. 14B.2 permanece pendente; gravações autorizadas e anotação humana seguem necessárias para aceite acústico. Não atualizar score 92/100 nem percentual.
- Próximos passos após Equipe green: revisão independente e portagem seletiva para feature/ai-sync-original-left, mantendo layout Principal à esquerda e gerando 2 artefatos Principal além dos 2 Equipe; nada de main/merge.

## 09/12/2026 — 14B.1 hardening: finite anchor times
- Após revisão do validador, adicionada proteção para tempos NaN/infinito antes da comparação monotônica de âncoras (commit 25da718476c8ab70f89443f21bffeed10305e204). Tempos não finitos resultam em reason code anchor_time_invalid e não contaminam o estado de ordenação.
- CI #3280 / run 48307787908 iniciou em SHA 5a54d9365626f42ebc549b37d49566173e750f3d; cloud-worker-tests job 148316643320. No último check: Test public request form SUCCESS; Test mobile remote page IN_PROGRESS; passos prévios todos SUCCESS. Esse workflow NÃO contém commit 25da718; o novo SHA precisa CI separado.
- Não enviar mais commits até terminar/cancelar #3280 para não acionar cancel-in-progress; após resultado terminal, disparar CI no HEAD 25da718 ou posterior.
- 14B.1 ainda não aprovado por CI. Não declarar validação até executar TimelineTests e build no SHA corrigido.

## Atualização de continuidade — falha #3283 / correção fixture 14B.1 (09/12/2026)
- #3283 / 48309996227 / SHA 4c05f66193b278933c61368b1bb498b8c76fbbd9: cloud-worker-tests SUCCESS; Windows falhou exclusivamente no passo `Test cue timeline`, assertion `14B.1 representa intro e outro diferentes com gaps, sem escala linear por duração`. Build da aplicação e offline tests passaram; artefatos foram ignorados.
- O commit só corrigiu o nome do fixture repetido (`repeatedChorusMap`). O primeiro teste subsequente revelou um problema separado: `introAndOutroDifferent` forma uma transição entre identidades musicais sem gaps positivos coerentes em vocal e playback. O validador atual deve ser preservado; ajustar fixture, não afrouxar validação.
- Próxima execução: alterar exclusivamente `tests/Lyravoxen.TimelineTests/Program.cs`; registrar lacunas explícitas entre ocorrências em ambos os eixos, manter negative test para transição sem gap; executar timeline tests + CI completa.
- Não declarar 14B.1, sincronismo vocal->instrumental ou lote 13C completo com base nesta correção. O aceite acústico continua dependente de corpus licenciado, playback instrumental real, mediana/P95/máximo/drift, holdout independente e teste físico.


## CI #3284 — fixture intro/chorus 14B.1 (09/12/2026)
- Commit `baef71412102d8fc173dcc07c0b482ab9d4fffab`: somente `tests/Lyravoxen.TimelineTests/Program.cs`; o segmento vocal de entrada do chorus foi deslocado de 38s para 40s para criar separação estrita após a seção anterior não mapeada. O validador de produção não foi alterado.
- Run #3284 / `48311800931`, branch `feature/ai-sync-batch-13c-current-session-guard`, iniciou em 09/12/2026 e estava IN_PROGRESS na consulta. Aguardar resultado terminal e ler logs; não contabilizar como verde.
- Avanço de lote depende de CI verde e inspeção de artefatos; sincronismo musical real depende ainda de teste acústico independente em playback instrumental.


## CI #3284 — diagnóstico causal após segunda falha 14B.1 (09/12/2026)
- Run #3284 / `48311800931` em SHA `baef71412102d8fc173dcc07c0b482ab9d4fffab`: cloud SUCCESS, build SUCCESS, assets/payload SUCCESS; Test cue timeline falhou novamente em 14B.1 e bloqueou os artefatos.
- Causa raiz: em `ValidateSegments`, os cursores `previousVocalEnd` e `previousPlaybackEnd` eram atualizados para o segmento atual antes da comparação que verifica separação de nova identidade. Assim a expressão start atual <= end atual sempre é verdadeira, tornando impossível validar troca de SectionId/OccurrenceId/Layer, mesmo se houver gap positivo com o segmento anterior.
- Próxima correção deve ser no validador de produção: comparar novos starts contra ends anteriores preservados; transição exige gap positivo em ambos eixos; depois atualizar estado anterior. Não afrouxar regras e manter o teste negativo zero-gap. Fixture permanece 40s/50s para chorus.
- Sem sincronismo acústico validado ou artefatos. Score 92/100 inalterado.


## Atualização pós-CI #3284 — patch do bug de transição 14B.1
- #3284 / 48311800931: cloud SUCCESS (23 steps), Windows Build SUCCESS, assets/payload SUCCESS; `Test cue timeline` FAIL na assertion de intro/outro; sem artefatos.
- Causa raiz: `ValidateSegments` alterava `previousVocalEnd`/`previousPlaybackEnd` antes de avaliar transição de identidade; comparação usava os ends do próprio segmento e tornava impossível aceitar qualquer ocorrência/section diferente mesmo com gaps reais.
- Patch no arquivo correto `src/Lyravoxen.Desktop/Services/VocalToInstrumentalMapValidator.cs`: captura ends anteriores, faz monotonicidade/overlap e gap identity contra prior ends, exige start estritamente maior em vocal e playback para transição e atualiza cursor depois. Teste negativo sem gap preservado.
- Manter/verificar as regras `mapped_segment_has_unmatched_reason` e `unmatched_segment_reason_missing`; não relaxar o gate. Próxima etapa é revisar diff e CI do SHA corrigido.
- Não afirmar sync acústico ou elevar 92/100; teste estrutural não é playback real.


## CI #3287 — falha no caso anchor bounds
- Run 48312976961 / SHA a13e325: Cloud SUCCESS (23 steps), Build SUCCESS, assets/payload SUCCESS; timeline falhou em `14B.1 rejeita âncora além da duração da gravação correspondente`. Todos os casos anteriores, inclusive gaps/occurrences e rejeição sem gap, passaram.
- Causa: `vocalMapVocal.DurationSeconds`=180 e teste usa 175 para simular valor fora dos limites; 175 está dentro. Corrigir o fixture para 185, sem mudar ValidateAnchor. `ValidateAnchor` verifica `TimeSeconds >= DurationSeconds` corretamente.
- SHA de teste não incluía restauração das regras mapped/unmapped em bacb9d0. Revalidar tudo no HEAD novo.


## CI #3288 — fixture cross-occurrence inválido (09/12/2026)
- Run 48314266288 / SHA fc6c1b5: cloud SUCCESS, Windows Build SUCCESS, payload SUCCESS; `Test cue timeline` passou gaps, occurrences de refrão, zero-gap rejection, monotonicidade, hashes, recording independence e bounds; falhou no caso de mismatch de ocorrência.
- Causa: helper Pair usa a mesma ocorrência no vocalAnchor e playbackAnchor; fixture só tinha dois pares coerentes com ocorrências diferentes, não um par cruzado. `SameMusicalIdentity` já valida OccurrenceId corretamente.
- Correção: criar helper/overload com `vocalOccurrence` e `playbackOccurrence` separados e gerar par cross-occurrence real. Não tocar no validador.


## CI #3288 e correção do fixture de identidade cruzada
- Run 48314266288 / SHA fc6c1b5: cloud, Windows build e assets SUCCESS; timeline falhou apenas em cross-occurrence depois de todos os anteriores passarem. O helper antigo construía as duas âncoras com o mesmo occurrenceId e o caso não testava cross-pair.
- Alteração de teste `PairWithIdentity` no commit 1430d242f5413608e14602c2c4aead22e56cb50c permite parâmetros vocal/playback separados e exercita mismatch real. Validador SameMusicalIdentity inalterado.
- Nova CI necessária antes de seguir 14B.2.


## CI #3289 — 14B.1 aprovado estruturalmente / pré-registro 14B.2 (09/12/2026)
- Run `48315522471` / CI #3289 / COMPLETED SUCCESS no SHA `1430d242f5413608e14602c2c4aead22e56cb50c`; cloud 23/23 e Windows build 32/32; timeline SUCCESS; payload/assets SUCCESS.
- Artefatos Equipe publicados: Windows x64 16290814414 (88,243,475 bytes), portable 16290214633 (88,239,176 bytes), installer 16292121517 (62,711,090 bytes).
- 14B.1 fechado só como contrato estrutural vocal→instrumental. Não há evidência acústica PT-BR nem geração de mapa por áudio real.
- 14B.2 audit: LocalAudioFingerprintService extrai chroma por FFT 4096/hop 2048 e agrega 12 segmentos (hash) e 48 segmentos (features); ArrangementFeatureComparer compara sequências completas com DTW de banda 12 e não expõe caminho/subsequence endpoints. Candidate ranking é somente sugestão.
- 14B.2 scope: novo extrator temporal framewise em paralelo e matcher de subsequência, shadow-only, sem aplicação de cues. Preferir código C# puro usando NAudio já existente; não incorporar Essentia/AGPLv3 ou novos runtimes sem aprovação de licença e impacto de hardware.
- Testes exigidos: determinismo, mesma versão/mesma gravação, trecho vocal contido dentro de playback maior, diferentes intros/outros, mudança global de tom, tempo diferente dentro de limites, padrão repetido ambíguo, silêncio/ruído/NaN/clip/áudio curto, limites de memória e cancelamento. Abster em margem baixa ou repetição ambígua.
- O score acústico continua histórico 92/100 e não será alterado por CI estrutural.

## 09/12/2026 — CI #3289 terminal SUCCESS
- Run 48315522471, SHA 1430d242f5413608e14602c2c4aead22e56cb50c. State terminal COMPLETED/SUCCESS.
- cloud-worker-tests: 23/23 successful; Windows build: 32/32 successful.
- `Test cue timeline` SUCCESS; published assets/payload verification SUCCESS; `Verify three published release artifacts` SUCCESS.
- Artifacts: Windows x64 ID 16290814414 (88,243,475 bytes); portable ZIP ID 16290214633 (88,239,176 bytes); Windows installer ID 16292121517 (62,711,090 bytes). All non-expired.
- 14B.1 is structurally validated only; musical matching/acoustic transfer still pending.

## 14B.2 — implementação inicial do matcher shadow-only
- Pré-registro anterior ao código: novo serviço `ArrangementSubsequenceMatcher.cs`, tests e csproj. A entrada é uma sequência temporal cromática já calculada, sem assumir dependência de engine/modelo.
- Subsequence DTW semi-global: permitir intro/outro no playback, cobrir toda a referência, uma transposição global, path monotônico com limites de custo; resultado candidato com score/margin/offsets/path/reason code.
- Não tocar serviço de fingerprint atual/cache nem comparer global; não gravar cues. Sintéticos não são aceite acústico.


## CI #3296 — compilação falha de fixture 14B.2
- Cloud SUCCESS; Windows Build/assets SUCCESS; TimelineTests compilação abortada com CS0019 por `.Count` em array. Nenhuma asserção do matcher executada.
- Ajustar duas referências `subsequenceReference.Count` para `.Length`; start time esperado em frame index 16 porque quatro entradas prefixadas são expandidas em quatro frames por chord.
- Não marcar 14B.2 concluído.


## CI #3297 — teste repetição ambígua revelou limitação do matcher
- O matcher compilou e os testes de subsequência / transposição passaram. Falhou `abstém diante de ocorrências repetidas` porque AlignForShift só retornava uma candidata por transposição, então a ocorrência alternativa não entrava na margem. Corrigir multi-peak spatial candidate retention. Sem pacotes.


## 14B.2 — correção de multi-peak/margem espacial
- #3297 executou o matcher; local subsequence e transposição passaram, repetition ambiguity falhou. O algoritmo agora mantém local peaks múltiplos por shift e agrupa offsets equivalentes entre shifts antes de margem. Commits c359c4f / a2d08d6. Revalidar via CI.


## CI #3299 — timestamp fixture assertion
- Multi-peak corrigiu ambiguidade; repeated occurrence passou. Falhou assertion de timestamps, que usa sequence inválida como referência. Reason code esperado: `reference_timestamps_invalid_or_not_strict`; atualizar teste para comparar exato.


## 09/12/2026 — Diagnóstico CI #3296–#3300 e pré-registro do próximo bloco 14B.2
- Branch consultada: `feature/ai-sync-batch-13c-current-session-guard`; HEAD confirmado: `8d1912e1dcc571c63e549f0aba27f1b0d84b03ea` (CI #3300 / run 48321570159).
- Runs revisados: #3296/48317893104 FAILED; #3297/48319095964 FAILED; #3298/48320338625 CANCELLED; #3299/48320402033 FAILED; #3300/48321570159 FAILED. Nos jobs retornados, cloud-worker-tests SUCCESS; build Windows chegou a compilar a aplicação e falhou no step Test cue timeline; artefatos foram SKIPPED.
- #3296: regressão no algoritmo após remoção do cursor antigo de subsequência. #3297: CS0019 por .Count aplicado a array em TimelineTests; corrigido para Length e corrigida expectativa de frame inicial. #3298 CANCELLED, não contar como falha terminal. #3299 e #3300: matcher passou busca de subsequência, transposição global, repetição ambígua, silêncio e cromas não finitos; falhou somente assertion de timestamp regressivo.
- Log #3300 confirma exceção na assertion “14B.2 rejeita timestamps regressivos” em Program.cs linha 1579. A implementação TryNormalize rejeita null, timestamp não finito ou timestamp <= priorTime e retorna o código final reference_timestamps_invalid_or_not_strict. O fixture mostrado usa 1.0s seguido de 0.0s, portanto deveria retornar esse motivo. Investigar retorno efetivo/fixture/caminho da chamada antes de modificar produção; não enfraquecer o guard.
- ArrangementSubsequenceMatcher permanece candidate-only/shadow-only: não grava WordCue, SyncProfile, player, cues ou projeção. Multi-peak retention e margem espacial foram adicionados para separar ocorrências reais e o teste sintético de repetição ambígua passou.
- Próximo bloco proposto: 14B.2-F fechar timestamp/limites/cancelamento; 14B.2-G auditar/validar extração cromática framewise, timestamps, janela/hop e normalização; 14B.2-H robustez diante de andamento, arranjo, silêncio/ruído e ambiguidades; 14B.3 associar evidência ao mapa 14B.1 sem copiar timestamps; 14B.4 avaliar transferência em corpus separado; 14E fazer validação acústica PT-BR com áudios autorizados e ground truth humano.
- Tecnologias a preservar/auditar: NAudio/.NET + C# próprio preferidos; Whisper/WhisperX, Qwen3-ASR, stable-ts, MFA PT-BR e mVocalToolkit em seus papéis documentados, sem confundir ASR/alinhamento de fala com alinhamento de canto; chroma temporal/FFT/DTW/subsequence matcher; Essentia/AGPLv3 não incluir sem análise e aprovação explícita de licença.
- Preservar engines existentes, setup legado, NeedsReview, sync manual, fallback, player, cues, projeção/Holyrics, controles remotos, layouts Principal/Equipe e Dark/Light. Não alterar main, não fazer merge, não misturar Android ou outros projetos. A pesquisa Dark Web é distinta de tema visual e permanece limitada a fontes públicas/lícitas; não usar conteúdo vazado, bypass ou material ilícito.
- Aceite acústico exige gravações PT-BR/gospel autorizadas, anotação humana independente, mediana/P95/máximo/drift e holdout. Score histórico 92/100 não foi revalidado; não inventar percentual.
- A contextualização adicional do usuário ainda será recebida. Aguardar essa contextualização antes de implementação funcional. Próxima ação após ela: investigar isoladamente a assertion #3300, executar TimelineTests/CI no SHA exato e somente com CI SUCCESS avançar aos sublotes G/H.


## 09/12/2026 — Pré-registro Lote 14B.2-F: fixture temporal regressivo
> Protocolo: seguir AGENTS.md; este é um ajuste de teste isolado, não uma alteração de comportamento do produto.
- Pedido do usuário: “segue com lotes”; autorizado continuar a sequência técnica já registrada.
- Diagnóstico confirmado por leitura do matcher e da assertion #3300: o fixture `regressiveFrames` tem apenas 2 frames, enquanto `Options.MinimumPathFrames` default é 8. Match() retorna `sequence_too_short` antes de chamar TryNormalize; por isso a assertion espera o reason de timestamp, mas nunca alcança o guard.
- Intenção do lote: substituir somente o fixture em `tests/Lyravoxen.TimelineTests/Program.cs` por pelo menos 8 frames válidos de chroma, com timestamps estritamente crescentes até o penúltimo e regressão no último; manter a assertion exata `reference_timestamps_invalid_or_not_strict`.
- Fora do escopo: ArrangementSubsequenceMatcher.cs, engines/ASR/WhisperX/Qwen, orquestrador, cues, player, projeção, UI/XAML, controle remoto, layouts, fallback, sync manual e configurações de produto. Nenhum threshold ou guard será alterado.
- Teste esperado: TimelineTests executa e confirma que a sequência passa pelos pré-requisitos e é rejeitada pelo guard de timestamp. Depois CI terminal SUCCESS no SHA exato. Se a execução falhar, ler o log e não empilhar sublote G.
- Depois da validação Equipe, portar seletivamente o mesmo ajuste de harness para `feature/ai-sync-original-left`, preservando os arquivos de layout; validar também a Principal conforme docs/WINDOWS_LAYOUT_RELEASE_POLICY.md.
- Próximo lote somente após CI: 14B.2-G auditoria do extrator framewise. Matcher continua shadow-only/candidate-only; nenhum aceite acústico ou alteração de score.


## 09/12/2026 — 14B.2-G concluído e pré-registro 14B.2-H

> Protocolo obrigatório: seguir AGENTS.md; preservar engines, fallback, sync manual, player, cues, projeção, layouts e demais comportamentos existentes.

### Resultado verificado — 14B.2-G
- CI #3303 / run 48329161423 terminou COMPLETED / SUCCESS no SHA de código `4c9fc3ea29a1e001af70d32b9cefcf6c1cda23f4`; cloud-worker-tests e build SUCCESS.
- Testes Windows de timeline concluídos e três artefatos Equipe publicados: Windows x64 ID 16297854271 (88,256,088 bytes); portable ZIP ID 16298236479 (88,253,679 bytes); installer ID 16297754171 (62,717,359 bytes). Artefatos não expirados.
- O build confirmou a compilação do extrator temporal e a suíte de timeline; isso é validação estrutural/sintética, não sincronismo musical real.
- Branch HEAD antes deste pré-registro: `3e40e27bf142bc5a972ad6617d4632ee35fb52fa` (commit documental posterior ao SHA de código testado).
- Entrega parcial: somente variante Equipe foi gerada nesta CI. A matriz Principal+Equipe e instalável+portable continua pendente; não declarar release completa.

### Pré-registro — 14B.2-H: robustez de alinhamento temporal
- Pedido do usuário: enviar os lotes preparados em sequência, sem exigir comandos manuais entre cada lote; correções necessárias estão autorizadas.
- Intenção: expandir os testes determinísticos do matcher candidate-only para investigar robustez a variações locais de andamento, compressão/expansão temporal, ruído/contaminação cromática, trechos silenciosos, transposição global, padrões repetidos e falsos positivos.
- Baseline protegido: `ArrangementSubsequenceMatcher` mantém uma rotação tonal global fixa, DTW/subsequence local com limite de custo, path monotônico e decisão Ambiguous/Abstain; `TemporalChromaFeatureExtractor` produz frames timestamped em paralelo. Ambos continuam shadow-only/candidate-only.
- Arquivos previstos: `tests/Lyravoxen.TimelineTests/Program.cs` e, somente se os novos testes demonstrarem defeito reproduzível, alteração mínima e isolada em `src/Lyravoxen.Desktop/Services/ArrangementSubsequenceMatcher.cs`. Documentação de continuidade após o resultado.
- Fora do escopo: engines ASR/WhisperX/Qwen/MFA, seleção/prioridade de engines, orquestrador, fingerprints/cache existentes, SyncProfile, WordCue, player, cues, projeção/Holyrics, sincronismo manual, fallback, UI/XAML, controle remoto, layouts e configurações de produto.
- Testes planejados: referência comprimida/expandida em playback com timestamps irregulares mas crescentes; pequenas variações de tempo locais dentro do limite; ruído de bins cromáticos e frames de baixa confiança (sem inventar normalização); silêncio interno e inicial/final; transposição global; mudança tonal local que deve abster ou pontuar abaixo; repetição ambígua; playback sem o trecho; áudio aleatório/negativo para false-positive; timestamps inválidos; limites de custo e cancelamento. Fixar sementes e expectativas determinísticas.
- Não afrouxar thresholds para forçar aprovação. Se o algoritmo falhar, registrar o caso mínimo, corrigir somente a lógica necessária e manter teste de regressão. Se não for possível diferenciar uma ocorrência, retornar Ambiguous/Abstain.
- Gate: TimelineTests e CI completa SUCCESS no SHA exato. Depois revisar diff e confirmar que não houve alteração dos caminhos estáveis.
- Próximos lotes após H: 14B.3 associação de ocorrências ao mapa vocal→instrumental sem copiar timestamps crus; 14B.4 avaliação em holdout separado; 14E corpus real PT-BR/gospel autorizado com ground truth humano e métricas mediana/P95/máximo/drift.
- Sem percentuais inventados. Não elevar o score acústico histórico 92/100 sem revalidação. Nenhum teste sintético será apresentado como validação acústica real.


## REGRA PERMANENTE — EXECUÇÃO CONTÍNUA E MÁXIMO AVANÇO SEGURO POR SOLICITAÇÃO (09/12/2026)

Quando o usuário solicitar execução, continuidade, avanço ou envio de lotes do Lyravoxen, essa solicitação autoriza o agente a executar continuamente, no GitHub e na branch de trabalho autorizada, o maior número possível de lotes, sublotes, testes, verificações e correções tecnicamente seguros, sem exigir novo comando manual do usuário entre cada etapa.

### Política obrigatória de execução
1. **Avanço automático:** não parar após apresentar plano ou preparar lotes. Implementar, testar, commitar e enviar efetivamente ao GitHub tudo o que estiver autorizado e puder avançar com segurança. Continuar para a próxima etapa sem perguntar novamente, enquanto a solicitação original permanecer em execução e houver trabalho seguro disponível.
2. **Agrupar o máximo compatível:** enviar juntos, preferencialmente em um único commit/CI, vários lotes ou testes independentes, desde que tenham escopo compatível, pré-registro, revisão de dependências e critérios de aceite claros. Não criar commits/execuções separados desnecessários para testes que podem ser validados em conjunto.
3. **Respeitar dependências:** testes e lotes dependentes só podem ser implementados/enviados quando os contratos e pré-requisitos dos quais dependem estiverem comprovados. Lotes independentes podem avançar em paralelo ou ser agrupados sem aguardar gates sem relação de dependência.
4. **Correção imediata:** se um teste ou CI falhar, consultar logs e identificar a causa exata; corrigir o defeito ou fixture no menor escopo possível, adicionar/regredir o teste necessário, enviar a correção e reexecutar a validação. Não esconder falhas, enfraquecer assertions, afrouxar thresholds ou declarar sucesso sem evidência.
5. **Regras do GitHub antes de cada envio:** verificar branch e HEAD, workflows aplicáveis, filtros de paths/paths-ignore, dependências entre jobs, regras de concorrência (concurrency, cancel-in-progress), proteção de branch, estado da CI e possibilidade de cancelamento. Nunca empilhar commits se isso cancelar uma execução necessária; agrupar antes do envio ou aguardar apenas o gate realmente obrigatório.
6. **CI ativa:** se um novo commit de código cancelar a CI ativa, não enviá-lo durante essa execução. Enquanto aguarda, adiantar análise, revisão, desenho de testes e preparação dos lotes independentes; após o gate, enviar o maior grupo compatível possível. Atualizações somente Markdown podem ser feitas durante a CI quando os filtros do workflow comprovadamente as ignorarem e não alterarem o código testado.
7. **Pré-registro e continuidade:** cumprir o protocolo de AGENTS.md, registrar intenção, arquivos, comportamento protegido, dependências, testes e próxima ação nos documentos de continuidade antes de mudanças de código; após cada marco, registrar commits, runs, logs, resultados, artefatos, falhas, correções e pendências reais.
8. **Limites de autorização:** esta regra autoriza execução contínua dentro do escopo técnico já aprovado. Não autoriza alterar main, fazer merge, mudar branch sem necessidade documentada, substituir/remover engines ou funcionalidades existentes, alterar layouts/UI fora do escopo, mudar licenças/provedores, expor dados/segredos ou executar ações externas não autorizadas. Preservar fallback, modo offline, sincronismo manual, player, cues, projeção, controles remotos e variantes Principal/Equipe.
9. **Qualidade acima de volume:** “máximo de lotes” significa máximo de trabalho compatível e seguro, não commits em massa sem validação. Um gate obrigatório continua obrigatório. Se o workflow cancelar runs anteriores, respeitar isso. Se uma falha demonstrar que um lote subsequente depende da correção, bloquear apenas esse lote dependente; continuar os lotes independentes que não sejam afetados.
10. **Sem alegações indevidas:** diferenciar testes sintéticos/estruturais de validação acústica real; não inventar percentuais, resultados, artefatos ou conclusão. Para sincronismo musical real, exigir corpus autorizado, ground truth humano e métricas definidas.
11. **Limite de execução da conversa:** continuar enquanto a sessão/execução estiver ativa e as ferramentas permitirem. Não afirmar que continuará trabalhando em segundo plano depois que a sessão terminar; deixar checkpoint e próximo passo verificáveis no GitHub para retomada imediata.

### Comando operacional padrão
Ao receber “execute”, “continue”, “envie os lotes”, “avance” ou pedido equivalente, interpretar como: “Consulte os registros e as regras atuais do repositório; execute automaticamente o máximo de lotes/testes independentes compatíveis; respeite gates dos dependentes; corrija falhas comprovadas; verifique as regras do GitHub antes de cada push; atualize os registros e continue sem solicitar comandos manuais intermediários.”


## 09/12/2026 — Pré-registro 14B.3: associação temporal candidate-only ao mapa vocal→instrumental
- Pedido do usuário: enviar nova sequência de lotes; aplicar autorização permanente de execução contínua e máximo avanço seguro.
- Baseline verificado: branch `feature/ai-sync-batch-13c-current-session-guard`, HEAD documental `c866b9228bf1c4f4fc9eba23c597c9d65a7752f6`; CI #3304 / run 48331233192 COMPLETED/SUCCESS no SHA de código `b64f35d0fcd6d7216aa265e77f2acf6c552c83fa`. Jobs cloud-worker-tests e build SUCCESS. Artefatos Equipe: Windows x64 ID 16298692452 (88,256,121 bytes), portable ZIP ID 16300341192 (88,253,691 bytes), installer ID 16300700948 (62,716,110 bytes). Execução Equipe apenas; Principal não validada.
- Intenção 14B.3: associar path de subsequência já encontrado a uma única ocorrência/segmento já existente no VocalToInstrumentalMapBundle, usando índices de frames e identidades validadas. Não transferir/copiar timestamps crus da gravação vocal para playback.
- Arquivos previstos: novo `src/Lyravoxen.Desktop/Services/VocalToInstrumentalOccurrenceAssociator.cs`; `tests/Lyravoxen.TimelineTests/Program.cs`; `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`; registros de continuidade.
- Baseline protegido: matcher/extrator continuam candidate-only; VocalToInstrumentalMapValidator permanece gate estrutural. Não alterar ASR/WhisperX/Qwen/MFA, seleção de engines, orquestrador, fingerprints/cache, SyncProfile, WordCue, player, cues, projeção/Holyrics, sync manual, fallback, UI/XAML, controle remoto ou layouts Principal/Equipe.
- Contrato: aceitar somente MatchStatus.Matched, mapa estruturalmente válido, path não vazio/estritamente monotônico, tempos de frames dentro dos limites e associação integral a exatamente um segmento mapeado com mesma SectionId/OccurrenceId/Layer nos dois eixos. Se path atravessar ocorrências, cair em gap/segmento não mapeado, tiver identidade cruzada, bounds inválidos ou evidência incompleta, retornar Ambiguous/Abstain. Saída somente IDs/identidades, índices do path e EvidenceSetId; não cria/persiste anchors, segmentos, cues ou timestamps derivados.
- Testes: ocorrência única; refrão repetido com IDs distintos; path cruzando limite; gap/segmento não mapeado; identidade divergente; frames fora de bounds; path regressivo/duplicado; matcher Ambiguous/Abstain; mapa inválido; entrada nula/curta.
- CI #3304 terminal; workflow tem concurrency por branch com cancel-in-progress=true e ignora Markdown no push. Pré-registro documental primeiro; agrupar implementação/testes em um commit de código para uma CI.
- Próximos gates: 14B.4 holdout separado/calibração sem leakage; 14E corpus real PT-BR/gospel autorizado, ground truth humano e métricas mediana/P95/máximo/drift. Sintéticos não comprovam sincronismo acústico real.


## 09/12/2026 — CI #3305: correção imediata do harness 14B.3
- Run 48333214328 no SHA 136de42d916d47e676eb1b213bb2db687c403a76 terminou FAILURE. cloud-worker-tests SUCCESS; build falhou antes de executar TimelineTests: MSB4067 em `Lyravoxen.TimelineTests.csproj(59,5)`, pois o novo `<Compile>` foi inserido diretamente sob `<Project>`, fora de `<ItemGroup>`.
- Revisão do fixture também encontrou expectativa incorreta: segmento IsMapped=false com UnmatchedReason válido é estruturalmente válido; o associador deve rejeitar o path por `path_crosses_gap_or_unmapped_segment`, não por `map_not_valid`.
- Correção mínima: mover o Compile para o ItemGroup existente e corrigir a assertion para o reason code efetivo. Nenhum threshold/guard de produção alterado.
- Próximo gate: nova CI no commit corretivo; verificar TimelineTests executar e validar os cenários 14B.3. Não avançar 14B.4 antes de 14B.3 verde.


## Pré-registro da sequência posterior — 14B.4 e 14E (09/12/2026)

### 14B.4 — holdout independente e calibração sem leakage (bloqueado até 14B.3 SUCCESS)
- Objetivo: criar um protocolo de avaliação que separa grupos inteiros de gravação/música/arranjo, nunca frames ou janelas da mesma gravação entre treino/calibração/holdout.
- Chave de agrupamento primária: identidade do par de gravações e identidade musical/arranjo; qualquer repetição, remix, versão vocal/instrumental derivada ou take correlacionado deve permanecer no mesmo split. Split determinístico por hash de identificador estável + seed/versionamento do protocolo.
- Calibração pode escolher threshold/limiar; holdout fica congelado, inacessível ao ajuste. Exigir validação de disjunção de grupos, ausência de IDs duplicados e proveniência completa antes de calcular métricas. Se a amostra for insuficiente ou houver grupos correlacionados sem classificação, abster e não emitir score.
- Relatório: cobertura, taxa de abstenção, falsos positivos/negativos, mediana, P95, máximo absoluto de erro e drift temporal; métricas agregadas por gravação/par e não por frame independente. Publicar contagem e intervalo/limite de amostra, sem ocultar resultados negativos.
- Testes sintéticos podem validar somente o particionador, determinismo, detecção de leakage e cálculo das métricas em fixtures; não contam como evidência acústica. Não calibrar e avaliar no mesmo corpus/arranjo.
- Arquivos previstos após gate 14B.3: utilitário isolado de split/manifesto e testes de avaliação em TimelineTests, com manifesto versionado e documentação. Não ligar ao player, cues, SyncProfile, WordCue, UI, engines ou fluxo de produção.

### 14E — corpus real autorizado PT-BR/gospel (depende de áudio e ground truth humano)
- Preparar protocolo de coleta somente de gravações autorizadas, com proveniência/licença/consentimento, hash SHA-256, metadados de música/arranjo, papel vocal/instrumental e identificação de takes relacionados.
- Ground truth deve ser anotado/revisado por pessoa com timestamps/âncoras musicais de referência e política explícita de desacordo. Anotação deve separar referência vocal e playback instrumental; não copiar automaticamente timestamps entre elas.
- Métricas obrigatórias: mediana, P95, máximo absoluto, drift acumulado, falsos positivos/negativos, cobertura e taxa de abstenção; resultados por música/arranjo, com holdout independente 14B.4.
- Nenhum corpus real será fabricado, baixado de fonte não autorizada ou tratado como disponível sem o usuário fornecer/autorizar as gravações e os direitos necessários. Até então, 14E permanece bloqueado por dependência externa; o sistema pode apenas preparar esquema de anotação e validador de manifesto sem áudio.
- Critério de aceite acústico: avaliação em holdout real, ground truth humano independente e métricas reportadas; CI verde ou testes sintéticos sozinhos não equivalem a validação acústica.

### Regra de sequência
14B.4 pode ser pré-analisado enquanto 14B.3 está em CI, mas nenhuma implementação dependente será enviada antes de 14B.3 terminal SUCCESS. 14E pode avançar apenas em infraestrutura de manifesto/anotação sem áudio; avaliação acústica fica bloqueada até existir corpus autorizado.


## Revisão técnica adicional 14B.3 — itens obrigatórios antes do aceite (09/12/2026)
- Revisão estática do contrato DTW encontrou dois pontos que precisam ser fechados após a CI #3306, antes de declarar 14B.3 concluído:
  1. O path de `ArrangementSubsequenceMatcher` permite passos horizontais/verticais, portanto um índice pode repetir enquanto o outro avança. O associador não pode exigir incremento estrito em ambos os eixos; deve exigir índices não decrescentes, rejeitar apenas o par duplicado/regressivo, e aceitar timestamps repetidos quando o mesmo frame é reutilizado. Adicionar regressão para path com playback repetido e path com referência repetida.
  2. A API atual recebe arrays de frames sem identidade de gravação. Antes de associar, deve exigir frame sets com RecordingId e AudioSha256 e comparar exatamente com as identidades vocal/playback do mapa; mismatch deve abster. Adicionar testes para ID/hash trocados e identidade correta.
- Verificar também que a identidade SectionId/OccurrenceId/Layer do segmento selecionado possui correspondência explícita no conjunto de anchors/evidências do mapa, não somente que o mapa passa validação estrutural global.
- Esses pontos não mudam o escopo: associador candidate-only, sem timestamp transferido, cue, SyncProfile, player ou projeção. Não alterar matcher/extrator nem thresholds; corrigir somente o contrato do associador e seus testes.
- CI #3306 (run 48335745861, SHA de código 8005d991e0aa75172d48326b45fb47f927bd4f3a) permanece o gate em execução para correção do projeto e primeiros cenários. O aceite 14B.3 exigirá também o sublote de robustez/proveniência descrito acima e uma CI verde final.


## 09/12/2026 — CI #3306: correção do harness 14B.3 aprovada
- Run 48335745861 / SHA de código 8005d991e0aa75172d48326b45fb47f927bd4f3a terminou COMPLETED / SUCCESS. Jobs cloud-worker-tests e build SUCCESS; TimelineTests executou com sucesso.
- Artefatos da variante Equipe: Windows x64 ID 16301961717 (88,259,095 bytes); portable ZIP ID 16302246598 (88,256,323 bytes); installer ID 16302575124 (62,711,361 bytes). Esta execução não valida a variante Principal.
- O gate de compilação/testes iniciais 14B.3 está verde. Antes de fechar 14B.3, executar o sublote de revisão técnica: DTW path com eixo repetido permitido, provenance RecordingId+SHA nos frame sets e correspondência explícita entre segmento selecionado e anchors. Esses requisitos foram pré-registrados acima.


## 09/12/2026 — Continuidade após CI #3307: próxima sequência e escopo global
- Branch mantida: `feature/ai-sync-batch-13c-current-session-guard`; HEAD de origem verificado: `6bc85429582137ed61409a1c37a456c452f14cbf`.
- CI #3307 / run `48337346917` terminou COMPLETED / SUCCESS no SHA exato. `cloud-worker-tests` e `build` SUCCESS; `Test cue timeline` e smoke test de inferência Qwen3 local executados. Artefatos Equipe: Windows x64 ID `16301342705`, portable ID `16302118887`, installer ID `16302806166`. Somente Equipe; Principal segue pendente.
- CI #3306 / run `48335745861` também COMPLETED / SUCCESS no SHA `8005d991e0aa75172d48326b45fb47f927bd4f3a`; entregáveis Equipe anteriores ID `16301961717`, `16302246598`, `16302575124`.
- A CI valida testes determinísticos, compilação e empacotamento; NÃO valida alinhamento PT-BR real, precisão do sincronismo em playback instrumental, uso em palco/Holyrics ou variante Principal.
- Mudança #3307 comprovada no associador 14B.3: permite passos DTW horizontal/vertical com índices não decrescentes; exige RecordingId + SHA-256 de cada frame set coerentes com o mapa; exige âncora de evidência da SectionId/OccurrenceId/Layer. Saída continua candidate-only sem timestamps/cues.

### Reclamações e requisitos do usuário reiterados nesta retomada
- Projeto já foi tentado três vezes sem atingir a entrega funcional. A prioridade é terminar sincronismo IA real de louvor em playback instrumental, usando referência vocal correspondente; não prometer infalibilidade nem confundir build verde com função pronta.
- Separar IA de sincronismo da IA geral. IA geral deve manter chat e criação de imagens/vídeos com qualidade elevada; pesquisar tecnologia/modelos de alto nível com licença e execução reais, sem apagar a experiência atual nem criar APIs pagas obrigatórias.
- Preferência: PT-BR/gospel primeiro, arquitetura multilíngue; CPU Intel i5/Xeon e fallback sem AVX2; sem PowerShell/configuração manual para usuário final; modelos e dependências devem ser instalados/validados no app.
- Preservar o layout novo aprovado (Principal à esquerda, Equipe à direita), todas as telas/controles, sync manual, fallback, offline, player, projeção/Holyrics e engines atuais. Não retornar ao layout antigo. Não misturar projetos.
- Engenharia reversa somente por documentação, formatos e APIs públicos/lícitos; open source somente com licença compatível e atribuições; não usar Dark Web, vazamentos, burlar DRM/autenticação ou redistribuir pesos sem licença.

### Diagnóstico técnico confirmado
- `ArrangementSubsequenceMatcher` ainda usa um pitch shift global fixo por caminho e requer cobertura de toda a sequência de referência. Segue candidate-only e não decide sincronismo de letra.
- `TemporalChromaFeatureExtractor` extrai frames cromáticos WAV/NAudio em 11.025 Hz, FFT 4096, hop 1024, com timestamps; é feature musical grosseira e sensível a harmonia/instrumentação, não separa stem ou identifica letra.
- `VocalToInstrumentalOccurrenceAssociator` exige mapa válido e proveniência de áudio, restringe caminho a um segmento/ocorrência e não cria cues. Ainda não há evidência de pipeline ponta-a-ponta vocal ref -> playback -> validação -> scheduler -> projeção.
- `LocalChatRuntimeService` instala llama.cpp CPU x64 e Qwen3-0.6B GGUF com SHA pinado, roda apenas localhost e tem smoke test real na CI. Chat local existe em capacidade limitada; isso não demonstra geração de imagem ou vídeo.
- `windows-build.yml` roda apenas variante Equipe nas branches `feature/ai-sync-batch-*`; `feature/ai-sync-original-left` é branch distinta. Os 3 artefatos de #3307 não satisfazem a matriz oficial de quatro artefatos (Principal instalável/portable + Equipe instalável/portable). Não alterar `main` nem fazer merge.

### Próximos lotes — agrupamento máximo compatível
- **14B.4A — avaliação/holdout sem leakage (próximo lote independente)**: manifesto versionado para recording/group/music/arrangement/derivation, split determinístico por grupo inteiro, calibração e holdout separados, detecção de IDs duplicados/relacionados entre splits, métricas median/P95/max/drift/coverage/abstention e FPR/FNR. Fixtures sintéticas validam apenas o protocolo.
- **14E.0 — manifesto e protocolo de corpus autorizado (paralelo independente)**: esquema para SHA, licença/consentimento, source URL/owner, composição/arranjo, vocal/playback, takes correlacionados, anotadores/ground-truth e proveniência; sem áudio real até o usuário fornecer/autorização.
- **14B.4B — teste de ambiguidade adversarial**: covers/refrões repetidos, progressões comuns, transposição local, andamento variável, introdução/bridge ausentes, ruído, silêncio e candidatos competidores. Não alterar thresholds sem dados.
- **14B.5 — contratos de extração versionados**: validar identidade do extrator/config/hash, sample rate, FFT/hop, duração e sequência; impedir frames com mesma gravação mas pipeline/configuração incompatíveis. Continuar shadow-only.
- **14C — benchmark de alinhadores cantados**: comparar CTC music-specific (ex. w2v-BERT 2.0 music lyrics), WhisperX/stable-ts/Qwen3-ASR como apoio lexical, e opções de separação vocal licenciadas; aferir PT-BR cantado real, sílaba/palavra, acentos, contrações, falsos textos e drift. Não eleger modelo por marketing; Qwen ASR não é relógio de canto.
- **14D — referência vocal -> playback instrumental**: combinar map musical occurrence-aware, eventos de onset/harmonia/fraseado e alinhamento local; timestamps da referência nunca são copiados diretamente. Abstain em desacordo e manter revisão humana.
- **14F — orquestração incremental**: sessão/VideoId/revision/cancellation, preparação em segundo plano, estados e progresso derivados de trabalho concluído, tocar sem aguardar 100%, publicar apenas blocos validados; depende dos gates de extração/alinhamento/mapa.
- **14G — integração Ao Vivo / Próxima Música / Pedidos / remoto**: apenas após 14C–14F; adaptação sem reescrever layout e com regressões de Principal/Equipe.
- **14H — IA geral: auditoria e expansão controlada**: separar chat/imagem/vídeo, medir capacidade/qualidade/VRAM/RAM/CPU; comparar modelos locais e remotos opcionais, licenças de código/pesos/dataset e geração por workflow; nenhuma remoção ou substituição sem aprovação. Image/video backend requer spike técnico e smoke tests de arquivo real.
- **14I — portagem e release Principal**: aplicar seletivamente código funcional aprovado à `feature/ai-sync-original-left`; verificar layouts, CI e os dois artefatos Principal sem copiar XAML nem fazer merge.

### Regras para execução desta sequência
- Branches de código permanecem isoladas; `main` intocada e sem merge. Antes de novo push, conferir HEAD e run ativa. Workflow tem `concurrency group: lyravoxen-${github.ref}` e `cancel-in-progress: true`; qualquer push na branch cancela a execução anterior. `paths-ignore` ignora Markdown, permitindo pré-registro documental enquanto não mexer no código.
- Agrupar 14B.4A + 14E.0 + harness de 14B.4B/14B.5 apenas se os arquivos/tests forem realmente independentes; um único commit funcional e uma CI para esse grupo. Não misturar geração de imagem/vídeo com pipeline musical no mesmo lote.
- Atualizar `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` antes de cada mudança funcional e registrar resultados depois; nenhum percentual de progresso ou score acústico sem holdout real.
- Não promover 14B.3 a sincronismo real; não ligar matcher/associador ao player/cues/projeção ainda.
- Estado ao encerrar esta rodada: 14B.3 hardening compilado/testado em Equipe; 14B.4/14E aguardam implementação na sessão seguinte; Principal, áudio autorizado e avaliação física seguem pendentes.

## 09/12/2026 — Pré-registro da execução agrupada 14B.4A + 14E.0 + 14B.5
- Pedido do usuário: usar a última compilação e enviar o máximo de lotes compatíveis, mantendo todos os comandos de retomada/continuidade registrados no GitHub.
- Base confirmada: branch feature/ai-sync-batch-13c-current-session-guard; último HEAD documental antes desta etapa d5e6e70dc20416ea4291e49964afe392513fb6f9; último código validado 6bc85429582137ed61409a1c37a456c452f14cbf; CI #3307 run 48337346917 SUCCESS.
- Pré-registro: adicionar contrato independente de proveniência da extração cromática, com algoritmo/schema versionado, sample rate, FFT/hop, bandas de frequência, limite de frames e fingerprint determinístico da configuração; validar parâmetros inválidos, fingerprint divergente e incompatibilidade de versão. Não alterar algoritmo/valores padrão do extrator nem conectar ao player/cues.
- Em paralelo, adicionar esquema/validador de manifesto de corpus autorizado com identidade da obra/arranjo/grupo de gravação, papéis vocal/playback, SHA-256, origem/licença/consentimento e proveniência de anotação; split determinístico por grupo para impedir vazamento entre takes/arranjos correlacionados. Fixtures sintéticas só validam contrato, nunca qualidade acústica.
- Arquivos planejados: novo contrato/validador em Services; testes em TimelineTests; inclusão do arquivo no csproj; atualização deste plano e dos registros de continuidade. Fora do escopo: engines existentes, thresholds DTW, layouts, Principal/Equipe, UI, player, cue timeline, projeção/Holyrics, sincronismo manual, offline e main.
- Estratégia GitHub: workflow windows-build.yml usa concurrency group lyravoxen-${{ github.ref }} com cancel-in-progress=true; paths-ignore ignora Markdown. Fazer pré-registro documental antes; agrupar todas as alterações de código/testes num único commit/push para uma CI única.
- Critério de aceite: contratos fail-closed, split sem group leakage, testes determinísticos cobrindo casos válidos/inválidos, build e TimelineTests verdes. Não alegar sincronismo real; Principal permanece pendente porque branch atual compila Equipe.
- Estado: PRÉ-REGISTRADO; implementação ainda não executada nesta anotação.


## 09/12/2026 — Pré-registro sequencial solicitado: 14B.4A → 14E.0 → 14B.4B

### Ordem de execução aprovada pelo usuário
Executar os três lotes nesta ordem, sem solicitar confirmação intermediária. Após estes, a próxima sequência solicitada é 14C → 14D → 14F → 14G. A ordem não autoriza ignorar gates de dependência, CI, regressão ou licenças.

### 14B.4A — protocolo de avaliação e holdout sem leakage
- Criar contrato versionado de unidades de avaliação: recording/take, recording group, composição, arranjo e derivação/parent recording.
- Split determinístico por recording group inteiro, com proporções configuráveis e seed explícita; nenhuma composição/take correlacionado pode atravessar treino/calibração/holdout quando compartilhar group lineage.
- Validador fail-closed para IDs ausentes/duplicados, grupo/linhagem inconsistente, split inválido e vazamento entre partições.
- Contrato de métricas para mediana, P95, máximo, drift, coverage, abstention, FPR e FNR; sem preencher valores sem execução em corpus com ground truth.
- Testes sintéticos só verificam determinismo, integridade e vazamento estrutural.

### 14E.0 — manifesto de corpus autorizado
- Esquema versionado para identidade da obra, versão de arranjo, recording/take, recording group, papel vocal/playback, SHA-256, duração/formato, source URI, proprietário/origem, licença, consentimento e escopo permitido.
- Registrar proveniência do ground truth: anotador/revisor, método, versão de ferramenta, unidade (palavra/frase/seção), precisão/intervalo e revisão humana.
- Recusar por padrão manifestos sem origem/licença/consentimento verificáveis, hashes malformados, assets duplicados com identidades conflitantes ou uso fora do escopo autorizado.
- Não baixar, distribuir ou incluir áudio protegido nas fixtures. Nenhum corpus real presumido disponível.

### 14B.4B — bateria adversarial de ambiguidade
- Casos: refrão/verso repetido; progressão harmônica comum; cover/transposição global; mudança tonal local; andamento variável; intro/outro e bridge ausentes; ruído; silêncio interno; playback truncado; candidatos concorrentes e sequências não relacionadas.
- Critério: resultado ambíguo/abstenção quando evidência não separa ocorrências; nenhuma alteração de thresholds ou engine estável neste lote.
- Confirmar que matcher continua candidate-only, sem produzir cues/timestamps de projeção nem alterar player.

### Gate da sequência
- Run #3308 (48341714481) do commit 64d53ba279b4e67bf57c03913c466c5c36d88fec estava ativa no momento do pré-registro; workflow usa cancel-in-progress=true. Nenhum push de código deve interrompê-la.
- Após o término, enviar 14B.4A, 14E.0 e 14B.4B em ordem lógica num único commit agrupado e uma CI, pois compartilham contratos/testes e a CI cancela execuções anteriores em pushes sucessivos. Não criar três pushes que se cancelem mutuamente.
- Não tocar main, engines atuais, thresholds, UI, player, cues, projeção, layouts ou sync manual. Branch atual produz variante Equipe; Principal segue gate separado.
- Situação deste registro: pré-registro concluído; implementação pendente de gate #3308.


## 09/12/2026 — Envio efetivo da sequência 14B.4A → 14E.0 → 14B.4B
- A CI #3308 / run 48341714481 / SHA 64d53ba279b4e67bf57c03913c466c5c36d88fec terminou COMPLETED / SUCCESS. cloud-worker-tests SUCCESS; build Windows SUCCESS; Test cue timeline SUCCESS; três artefatos Equipe publicados: Windows x64 ID 16305295224 (88,261,884 bytes), portable ZIP ID 16304575936 (88,258,255 bytes), installer ID 16304143609 (62,715,702 bytes). A execução valida somente variante Equipe.
- Após o gate verde, sequência enviada em três commits consecutivos, com um único avanço de branch e uma única CI para evitar cancelamento por concurrency/cancel-in-progress:
  1. 14B.4A — 0605d838e2cebd1a7faf28a1bdbb3bd4cec26087: EvaluationHoldoutPlanner; split determinístico por grupo/linhagem/composição/arranjo; valida IDs duplicados, lineage quebrada e consistência de partição; testes de determinismo e vazamento.
  2. 14E.0 — 196ff50c3bc815ce675de9665b3a8c1e471b337e: AuthorizedCorpusManifest; esquema de ativos vocal/playback, SHA-256, origem, titular, licença verificada, consentimento, uso permitido, metadados de áudio e proveniência de ground truth; testes de rejeição fail-closed.
  3. 14B.4B — 88dfc092437ec757fb63fc7a01611adb812e008f: testes adversariais para progressões concorrentes e refrões repetidos; sem ajuste de thresholds ou conexão a cues/player.
- HEAD atual de código: 88dfc092437ec757fb63fc7a01611adb812e008f. CI #3309 / run 48343045165 foi criada por push e estava IN_PROGRESS na atualização deste registro.
- Não alegar que 14B.4A/14E.0/14B.4B estão validados até CI #3309 terminar verde. Nenhum áudio real foi incluído; fixtures são apenas sintéticas/estruturais. Nenhuma engine, UI, layout, player, cue, projeção, sync manual ou main foi alterada.
- Próxima sequência solicitada pelo usuário: 14C → 14D → 14F → 14G, após o gate da #3309. Verificar logs, corrigir falhas reais e respeitar cancel-in-progress antes do próximo push.


## 09/12/2026 — Correção registrada após falha da CI #3309
- CI #3309 / run 48343045165 no SHA 88dfc092437ec757fb63fc7a01611adb812e008f: cloud-worker-tests SUCCESS; build principal SUCCESS, mas `Test cue timeline` falhou por colisão de identificador local `repeatedChorusResult` no Program.cs (já usado pelo teste do scheduler) e erros de tipagem em cascata.
- Correção mínima pré-registrada: renomear somente a variável do novo teste 14B.4B para nome exclusivo; manter matcher, assertions, thresholds e testes anteriores intactos. Não alterar workflow nem suprimir teste.
- Após correção, enviar novo commit e reexecutar CI completa. Lotes 14B.4A/14E.0/14B.4B permanecem enviados, mas aguardam CI verde para validação.


## 09/12/2026 — Correção 14B.4B enviada e reteste iniciado
- Causa confirmada nos logs Windows da #3309: `repeatedChorusResult` já existia no mesmo escopo (teste ProjectionSchedule), gerando CS0128 e dois CS0266/CS1061 em cascata no teste novo.
- Correção mínima enviada no commit `80125e05fc28a124c48281d1b09b05c33c055d64`: renomeado somente o identificador do novo teste para `adversarialRepeatedChorusMatch`; nenhuma assertion, threshold, serviço ou comportamento foi removido/alterado.
- CI #3310 / run `48344239786` criada para o novo SHA e está IN_PROGRESS. Aguardando TimelineTests e build Windows completos antes de prosseguir para 14C.


## 09/12/2026 — Segunda correção registrada para o teste 14B.4B
- CI #3310 / run 48344239786 repetiu CS0128/CS0266/CS1061: a primeira correção usou ReplaceAll e também renomeou o identificador preexistente do teste de scheduler; o novo identificador colidiu com ele.
- Correção mínima pré-registrada: preservar o identificador antigo do scheduler (`repeatedChorusResult`) ou renomeá-lo isoladamente para `repeatedChorusScheduleResult`; dar ao teste adversarial um terceiro nome exclusivo (`repeatedChorusAdversarialMatch`). Alterar somente os identificadores dos dois blocos delimitados, sem mexer em asserts.
- Não houve falha de build do app nem dos testes cloud; a falha está confinada ao compile do TimelineTests. Reexecutar CI após correção.


## 09/12/2026 — Gate final verde da sequência 14B.4A → 14E.0 → 14B.4B
- CI #3311 / run `48345509236` / SHA `e3abfe579a12ffaea37d19f4ed4342deb1c3df8b`: COMPLETED / SUCCESS. `cloud-worker-tests` SUCCESS e `build` SUCCESS. `Test cue timeline` SUCCESS após correção dos nomes de variáveis; artefatos Equipe publicados:
  - Windows x64 ID `16304638811` — 88,276,362 bytes.
  - Portable ZIP ID `16304588703` — 88,271,383 bytes.
  - Installer ID `16305641556` — 62,722,385 bytes.
- Correção final: commit `e3abfe579a12ffaea37d19f4ed4342deb1c3df8b` separa `repeatedChorusScheduleResult` do `repeatedChorusAdversarialMatch`; teste existente preservado e teste novo continua ativo.
- Sequência 14B.4A (`0605d838`), 14E.0 (`196ff50`), 14B.4B (`88dfc09`) agora tem CI verde no commit de correção. A CI confirma compilação/testes sintéticos/estruturais e empacotamento Equipe; não comprova sincronismo musical real, qualidade acústica em playback nem variante Principal.
- Nenhum áudio real foi presumido/embutido; corpus autorizado continua dependendo de arquivos e evidências de licença/consentimento fornecidos. Não conectar matcher a cues/player/projeção neste estágio.
- Próxima sequência indicada pelo usuário: 14C → 14D → 14F → 14G. Próximo passo: pré-registrar os lotes, pesquisar e comparar alinhadores de canto com licenças e runtimes verificáveis; respeitar o gate e não eleger tecnologia sem benchmark PT-BR cantado real.


## 09/12/2026 — Pré-registro da sequência solicitada 14C → 14D → 14F → 14G

### Pedido e autorização
- Pedido do usuário: avançar agora na sequência 14C, 14D, 14F e 14G, sem interromper entre lotes que possam avançar com segurança.
- Branch de trabalho autorizada: `feature/ai-sync-batch-13c-current-session-guard`. Não alterar `main`, não fazer merge e não misturar trilhas Android/IA geral.
- Preservar engines atuais, WhisperX/Qwen/serviços existentes, sync manual, fallback/offline, abas, layouts Principal/Equipe, player, cues, scheduler e projeção. Toda implementação nova deve ser aditiva, isolada e candidate/shadow-only até cumprir os gates.

### 14C — benchmark de alinhadores de canto e contrato de avaliação
- Comparar separadamente: (1) CTC music-specific para letra conhecida/alinhamento; (2) ASR geral como apoio lexical; (3) separação vocal como pré-processamento opcional; (4) alinhamento musical de estrutura/onsets. Não tratar ASR de fala como alinhador de canto nem forced alignment de voz como sincronizador de playback instrumental.
- Candidato prioritário para spike, não aprovado para produção: `mrfakename/w2v-bert-2.0-music-lyrics-ctc`, modelo character-level CTC para full mixes, declarado MIT, com uso anunciado para lyrics transcription e forced alignment de letra conhecida. Verificar disponibilidade, revisão imutável, hashes, runtime, dependências, tamanho, CPU/AVX2 fallback, consumo de RAM, janela máxima e licença do modelo/base antes de baixar ou integrar.
- Limitações registradas do model card: treino em janelas de até 30 s; inferência longa exige janelas sobrepostas; saídas CTC dão onsets mais úteis que offsets; não há evidência de avaliação publicada de onset PT-BR cantado nem de corpus de treino completamente documentado. Não presumir qualidade PT-BR.
- Comparadores auxiliares: WhisperX/stable-ts/Qwen3-ASR apenas para hipóteses lexicais e diagnóstico; mVocalToolkit/SOFA/HubertFA/TIFA e separadores vocais devem passar auditoria independente de licença, suporte a canto, idiomas e runtime. Não adotar pesos com licença NC/restritiva no produto sem autorização compatível.
- Entregáveis do lote: matriz de modelos/licenças/runtime; contrato versionado de benchmark; normalização PT-BR conservadora (acentos, contrações, pontuação e repetições preservadas); métricas onset lexical, erro de fronteira, cobertura, abstenção, falsos alinhamentos, mediana/P95/máximo/drift; fixtures sintéticas apenas para contratos; harness para corpus autorizado futuro.
- Gate: nenhum modelo torna-se engine padrão nem substitui serviço atual. Sem ground truth PT-BR autorizado, reportar benchmark de integração/contrato apenas, nunca precisão acústica real.

### 14D — referência vocal correspondente para playback instrumental
- Depende do contrato/saídas de 14C e dos mapas occurrence-aware de 14B.
- Usar áudio vocal de referência correspondente ao mesmo arranjo/obra, mas recalcular posição no playback instrumental via eventos musicais locais (onsets, chroma/harmonia, fraseado e ocorrências), alinhamento monotônico e evidência independente.
- Nunca copiar timestamps da gravação vocal diretamente para o playback. Lidar com repetição de refrão, cortes, introduções/bridges ausentes, transposição, mudança de andamento e takes diferentes.
- Saída apenas candidata com confiança lexical e acústica separadas, provenance/hash, intervalo temporal e explicação; abster quando ocorrências concorrentes ou desacordo entre sinais. Sem publicar cues ao scheduler/player/projeção nesta etapa.
- Gate: validação com pares vocal/playback autorizados e ground truth revisado; holdout por grupo sem leakage; mediana/P95/max/drift/coverage/abstention/FPR/FNR. Na ausência de corpus real, somente contratos e testes sintéticos estruturais.

### 14F — orquestração incremental e cancelável
- Depende de contratos 14C/14D e da compatibilidade dos mapas/frames versionados.
- Implementar sessão imutável por RecordingId/PlaybackId/VideoId, revision, cancellation token, estado por estágio, progresso derivado de trabalho concluído, idempotência, deduplicação e descarte de resultados obsoletos.
- Preparar/alinha em background sem bloquear o início do playback; publicar somente blocos/candidatos validados e manter fallback estável. Nenhum progresso percentual estimado sem unidades de trabalho concluídas.
- Testar concorrência, cancelamento, retomada, alteração de faixa durante processamento, sessão duplicada, ordem fora de sequência, falha de worker e preservação da rota atual. Não mudar UI neste lote.

### 14G — integração nas abas e controle remoto
- Dependente dos gates 14C, 14D e 14F; não antecipar integração funcional enquanto os pré-requisitos estiverem pendentes.
- Mapear os pontos mínimos de integração nas abas Assistente IA/Ao Vivo/Próxima Música/Pedidos e área equivalente do controle remoto; não redesenhar telas nem copiar XAML entre layouts.
- Integração inicial por feature flag/shadow mode, revisão humana e publicação explícita; manter sync manual e fallback.
- Testes de regressão para Principal e Equipe, Help coverage, remote parity, fluxo sem rede e interrupção/cancelamento. O workflow atual `windows-build.yml` para branches `feature/ai-sync-batch-*` constrói apenas Equipe; a variante Principal deve ser validada separadamente em `feature/ai-sync-original-left`, sem merge automático.
- Gate de conclusão: CI de cada variante, artefatos correspondentes, diff de layout preservado e teste manual de palco/Holyrics ainda identificado separadamente.

### Dependências e estratégia de envio
- 14C é o primeiro lote executável. 14D só pode fechar após contrato e evidência do 14C; 14F só após contratos 14C/14D; 14G só após 14F.
- Pode-se pré-registrar/documentar os quatro lotes juntos, mas não declarar lotes dependentes concluídos por compilação isolada.
- O workflow usa `concurrency: lyravoxen-${{ github.ref }}` com `cancel-in-progress: true`; qualquer push de código na mesma branch cancela execução anterior. `paths-ignore` exclui Markdown. Pré-registro documental pode ser enviado sem cancelar build; código deve ser agrupado em push único por gate.
- Estado inicial desta sequência: PRÉ-REGISTRADA; 14C aguardando spike/benchmark e implementação isolada; 14D/14F/14G aguardam seus gates. Nenhum áudio real ou percentual de precisão presumido.


## 09/12/2026 — Evidência de pesquisa 14C e implementação preparada 14D/14F

### Pesquisa técnica 14C (fontes públicas consultadas)
- `mrfakename/w2v-bert-2.0-music-lyrics-ctc`: model card declara CTC em nível de caractere para mix musical completo (voz + banda), suporte a transcrição e forced alignment de letra conhecida, entrada mono 16 kHz e janela treinada de até 30 s. O checkpoint listado tem 0.6B parâmetros em F32. O model card declara onsets de palavras/sílabas utilizáveis, mas offsets não confiáveis e ausência de avaliação publicada de erro temporal de onset. A avaliação reportada é CER de transcrição, não precisão de sincronismo. Licença declarada MIT; dados de treinamento não estão totalmente documentados.
- Export `redbaty/ytm-lyrics-aligner`: ONNX com variante int8 para CPU e MIT declarado. O grafo recebe features SeamlessM4T `[1,T,160]` e devolve log-probs CTC a 50 Hz (20 ms). Janela de 30 s com 2 s de contexto e concatenação dos 26 s centrais. Export inclui SHA256SUMS e revisão de origem `1be91455793f86de803ac0707303a0998e423ce1`. O export não inclui as cabeças auxiliares VAD/F0 do modelo original; o frontend SeamlessM4T precisa ser reproduzido e validado.
- `mVocalToolkit` tem código MIT e oferece integrações SOFA, HubertFA e TIFA; o README descreve TIFA como alinhador de fala/canto multilíngue. Cada pacote de modelo/pesos precisa de verificação própria de licença, idioma e runtime; licença do toolkit não licencia automaticamente os pesos.
- O worker atual WhisperX usa `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`, um alinhador de fala em português. Preservar o worker atual como rota auxiliar lexical; não tratá-lo como modelo music-specific nem como prova de canto sincronizado.
- Fontes: https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc ; https://huggingface.co/redbaty/ytm-lyrics-aligner ; https://github.com/Megageorgio/mVocalToolkit .

### Resultado de implementação desta rodada (ainda aguardando CI)
- 14C: adicionado `SingingAlignmentBenchmarkContract` e testes. Perfil exige revisão imutável, SHA-256, runtime/licença verificados, 16 kHz e capacidades de mix completo/letra conhecida para CTC musical. Saída registra onsets (não offsets), confiança lexical/acústica separada e candidate-only; métricas incluem cobertura, FPR/FNR, mediana/P95/máximo. Acentos PT-BR são preservados.
- 14D preparado em branch de staging: `VocalPlaybackWordOnsetMapper` interpola os onsets vocais pelo caminho DTW e pelo mapa occurrence-aware, convertendo para o relógio instrumental; valida identidade/hash, âncoras, ocorrência e cobertura. Não copia timestamps vocais nem publica cues.
- 14F preparado em staging: `AiSyncIncrementalSessionContract` define estados, revisão, progresso real com denominador estável, início de playback antes do fim da preparação e publicação apenas de blocos validados da revisão/faixa atual. Cancelamento bloqueia publicação.
- Nenhum modelo ONNX foi baixado/integrado, nenhum áudio real foi usado e nenhum score acústico foi medido. Os testes são contratos/fixtures sintéticas. A CI #3313 precisa validar 14C antes de liberar a sequência seguinte.


## 09/12/2026 — Gate 14C aprovado e preparação do envio 14D + 14F
- CI #3313 / run `48348640533` / SHA `dd4586523015628b554416fffb06d16e57a5b9fb`: COMPLETED / SUCCESS. `cloud-worker-tests` e `build` SUCCESS; `Test cue timeline` SUCCESS; Qwen3 offline smoke, app build e verificação de assets SUCCESS.
- Artefatos Equipe #3313:
  - Windows x64 ID `16308636262` — 88,284,731 bytes.
  - Installer ID `16308556651` — 62,731,736 bytes.
  - Portable ZIP ID `16308511444` — 88,281,699 bytes.
- O gate valida o contrato 14C e seus testes sintéticos, não o runtime ONNX do CTC, nem timing acústico PT-BR real. Não foi baixado modelo nem usado áudio real.
- 14D preparado: novo `VocalPlaybackWordOnsetMapper` e testes; usa o resultado de 14C + caminho DTW + `VocalToInstrumentalOccurrenceAssociator` para interpolar onsets no relógio do playback. Exige hash/identidade, mapa/âncoras/ocorrência válidos e abstém fora do trecho; candidate-only, sem publicação de cues.
- 14F preparado: `AiSyncIncrementalSessionContract` e testes; valida estados Queued→ExtractingAudio→AligningVocal→MappingPlayback→Ready, terminais Abstained/Cancelled/Failed, revisão, faixa, progresso por unidades com denominador estável, início de playback durante preparação e publicação apenas de bloco validado da revisão atual. Não substitui nem altera `LiveAudioSegmentQueue`.
- Enviar 14D + 14F agrupados num único avanço da branch para uma única CI, pois o workflow cancela execuções anteriores por ref. Gate seguinte: TimelineTests, build Windows, parity/worker tests e três artefatos Equipe. 14G continua condicionado à aprovação de 14D/14F e à validação Principal/Equipe.


## 09/12/2026 — Acompanhamento da CI 14D/14F e auditoria preparatória 14G
- A promoção dos contratos 14D+14F para a branch ativa gerou CI #3314 / run `48350285134` no SHA `774e5d3b9ef792e5a188b1eb408894b57b19c40b`; um teste adicional de revisão obsoleta entrou logo depois no SHA `355df4afc6f3a3e35e684218b39c6bbac1407524`, e a política `cancel-in-progress` cancelou #3314. Não contar #3314 como validação.
- CI vigente: #3315 / run `48350332631` / SHA `355df4afc6f3a3e35e684218b39c6bbac1407524`, em andamento no último acompanhamento. Não enviar mais código até conclusão.
- Auditoria preparatória 14G: `MainWindow.AiPreparationIntegration.cs` prepara/leva letras ao fluxo existente, mas mapeia `AiPreparationStage.Ready` para `awaiting_validation` e `CanProject=false`; isso é correto e deve continuar. Não confundir “letra encontrada/pronta” com sincronismo acústico validado.
- `MainWindow.Remote.cs` publica `RemoteAiSyncStatusSnapshot` e a rota `syncstatus` no controle remoto. A integração 14G deverá receber estado/progresso do novo pipeline 14F, preservar `CanProject=false` até validação explícita e nunca usar o status antigo de preparação de letras como evidência de sincronismo.
- `MainWindow.AiStudioWorkspace.cs` contém o workspace atual “Assistente IA” e o painel musical. A integração futura deve ser aditiva nesse workspace e no controle remoto, preservando o layout azul da variante Equipe e a variante Principal separada; não redesenhar abas nem substituir a preparação de letras atual.



## 09/12/2026 — Pré-registro de 14G após CI #3315 verde

- Pedido do usuário nesta retomada: continuar os lotes sem omitir etapas, validar testes/execuções e não repetir lotes já concluídos.
- Checkpoint: branch `feature/ai-sync-batch-13c-current-session-guard`; CI #3315 / run `48350332631` no SHA `355df4afc6f3a3e35e684218b39c6bbac1407524` COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS. Artefatos Equipe: Windows x64 `16308267308`, portable `16308498708`, Installer `16306484304`.
- Sequência já encerrada: 14B.4A + 14E.0 + 14B.4B aprovados no gate #3311; 14C aprovado em #3313; implementação 14D + 14F promovida e testada em #3315. Não repetir esses lotes.
- O run #3314 foi cancelado por `cancel-in-progress` quando o commit de guarda de revisão foi enviado; #3315 é o gate vigente e verde do código.
- Auditoria 14G: `AiSyncIncrementalSessionContract` e `VocalPlaybackWordOnsetMapper` estão em Services com testes; `MainWindow.AiStudioWorkspace.cs` não consome ainda a sessão incremental; `MainWindow.Remote.cs` serializa `RemoteAiSyncStatusSnapshot`; `MainWindow.AiPreparationIntegration.cs` continua alimentando o status via preparação, mapeando Ready para awaiting_validation/CanProject=false.
- Conflito a resolver antes da integração: `RemoteAiSyncStatusContract.IsValid` exige `Stage == ready` => progresso 100/100 e `CanProject=true`; 14G precisa expor sessão/candidato concluído para revisão sem liberar projeção. Não reutilizar ready para candidato nem enfraquecer o guard atual. Introduzir estado candidate/shadow compatível e aditivo, com testes explícitos de `CanProject=false`.
- Escopo candidato 14G.0: novo adapter isolado de sessão incremental para status UI/remoto, telemetria shadow no painel IA e status remoto; sem publicar cues, sem alterar scheduler/player/integrações atuais, sem autorizar projeção e sem alterar geometria/layouts. Antes de implementar, confirmar compatibilidade JSON com consumidor phone e branch Principal.
- Arquivos candidatos: novo serviço em `src/Lyravoxen.Desktop/Services/`; teste em `tests/Lyravoxen.TimelineTests/`; eventual adição mínima a `MainWindow.AiStudioWorkspace.cs` e `MainWindow.Remote.cs` somente após contrato e paridade móvel; atualizar `tests/Lyravoxen.TimelineTests/Program.cs`. Fora do escopo: engines/weights, providers, player, cues, scheduler, projeção/Holyrics, sync manual, biblioteca, abas não IA, Dark/Light e geometria Principal/Equipe.
- Proteções e testes: preservar status atual e offline; sessão/faixa/revision errada, cancelada, failed ou abstained nunca sobrepõem faixa atual; Candidate/Ready shadow sempre `CanProject=false`; JSON remoto retrocompatível; remote parity, regressão de UI e build. Nenhum áudio real nem precisão acústica presumida.
- Workflow usa concurrency `lyravoxen-${{ github.ref }}` com `cancel-in-progress: true`; paths-ignore Markdown. Pré-registro documental não dispara Windows build; código futuro deve ser agrupado em um único push por gate.
- Estado: 14G.0 PRÉ-REGISTRADO, implementação ainda não iniciada. Próximo gate: especificar/testar estado candidate/shadow retrocompatível antes de conectá-lo ao workspace/controle remoto.



## 09/12/2026 — Execução sequencial dos sublotes 14G.1, 14G.2 e 14G.3

- Pedido confirmado: após o pré-registro 14G.0, enviar 14G.1, 14G.2 e 14G.3 em sequência, encerrando e validando cada etapa antes da seguinte.
- Base atual: `feature/ai-sync-batch-13c-current-session-guard`, HEAD `e6c2f3dd541838591ff2dbee667d40c790dff9fd`. Não alterar `main`, não fazer merge.
- 14G.1 (primeiro gate): implementar adaptador puro e isolado que traduza `AiSyncIncrementalSessionContract.Session` em status de candidato/revisão, exigindo correspondência exata de SessionId, PlaybackId e Revision; Ready significa apenas candidato para revisão humana, nunca autorização de projeção. Testes para estados, identidade divergente, revisão obsoleta, cancelamento/falha/abstenção, progresso desconhecido e invariantes CanProject=false. Não tocar UI, player, cues, scheduler ou engines.
- 14G.2 (dependente de 14G.1): ampliar aditivamente o snapshot remoto com metadados opcionais de candidato, preservar JSON antigo e a regra Ready real/CanProject=true; testar desserialização/contrato antigo e novo, Candidate com 100% mas CanProject=false, e rejeição de qualquer combinação insegura. Atualizar página mobile somente para exibir candidato opcional sem mudar a navegação/estrutura; testar phone.test.mjs e remote_sync_help_coverage.py.
- 14G.3 (dependente de 14G.2): integrar a fonte real de sessão incremental ao painel Assistente IA e ao status remoto, sem criar sessão artificial. Antes de código, comprovar que o pipeline ativo realmente instancia/atualiza Session e identificar eventos de publicação; se ainda não houver produtor, registrar bloqueio técnico e não simular integração. Fazer paridade seletiva nas branches oficiais Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`; não copiar XAML nem fazer merge entre branches divergentes. Manter geometria, botões e layout aprovados.
- Proteções comuns: status de preparação de letras continua separado; não confundir lyrics-ready com sync-ready; Candidate/NeedsReview/Failed/Cancelled/Abstained nunca projetam; nenhuma publicação de cue, alteração de player/scheduler/Holyrics, mudança de engine/provider, layout ou modo offline.
- Gate entre sublotes: CI completa do SHA exato antes de iniciar dependente, devido a `cancel-in-progress: true`. Não empilhar commits de código durante CI ativa; agrupar arquivos de cada lote num único commit/push.
- Estado no início: 14G.0 pré-registrado documentalmente; 14G.1 aguardando implementação. 14G.2 e 14G.3 pré-planejados, não implementados.



## 09/12/2026 — 14G.1 enviado; CI #3316 em andamento
- Implementação enviada no commit `bed18dfe6d16338e8e6abeea204ac45a0db09a30` (mensagem: `feat(sync): add review-only incremental candidate adapter (14G.1)`).
- Arquivos: `AiSyncCandidateStatusAdapter.cs`, `AiSyncCandidateStatusAdapterTests.cs`, `TimelineTests/Program.cs`, `TimelineTests.csproj`.
- O adaptador exige SessionId, PlaybackId e Revision exatos; Ready incremental gera somente `candidate_review`, `IsCandidateForReview=true`, `CanProject=false`; estados pendentes/terminais não projetam; progresso não medido permanece null.
- CI #3316 / run `48353211689`, SHA exato `bed18dfe6d16338e8e6abeea204ac45a0db09a30`: em andamento no último poll. Job `cloud-worker-tests` ativo no teste offline media; etapas anteriores de setup e continuity guard passaram. Ainda sem resultado final e sem build Windows iniciado.
- Não iniciar 14G.2 antes do gate completo #3316. Se aprovado, 14G.2 amplia o snapshot remoto e o painel mobile de modo aditivo; se falhar, buscar logs, corrigir causa e gerar novo gate.


## 09/12/2026 — 14G.1 aprovado; pré-registro executável do 14G.2
- CI #3316 / run `48353211689`, SHA de código `bed18dfe6d16338e8e6abeea204ac45a0db09a30`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` e `build` concluídos com sucesso; mobile remote, testes offline e build Windows passaram.
- Artefatos Equipe: Windows x64 `16309446266`; portable ZIP `16309601182`; Installer `16309736223`. Tamanhos reportados: 88,291,617 bytes; 88,288,075 bytes; 62,737,688 bytes, respectivamente.
- 14G.1 está aprovado pelo gate CI #3316. O HEAD atual da branch contém apenas atualizações documentais posteriores, sem código adicional entre o SHA testado e o checkpoint.
- 14G.2 AUTORIZADO para implementação: estender aditivamente `RemoteAiSyncStatusSnapshot` com `IsCandidateForReview` e `PlaybackId` opcionais; permitir `candidate_review` apenas quando candidato explicitamente marcado, IDs de sessão/playback/revisão presentes, progresso 100/100 e `CanProject=false`, status code `candidate_requires_human_review`. Manter o contrato `ready` original estrito (100/100 + `CanProject=true`) e rejeitar todas as combinações inseguras.
- Compatibilidade: JSON legado sem os novos campos continua válido; serialização inclui campos aditivos; nenhum candidato pode habilitar projeção. O cliente mobile apresenta candidato como aguardando revisão humana, sem alterar navegação ou estrutura do layout. Não reinterpretar `awaiting_validation` da preparação de letra como candidato.
- Arquivos previstos: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `RemoteControlServer.cs` (renderização mobile embutida), `tests/js/phone.test.mjs`, e runner de testes se necessário. Rodar gates cloud/mobile e Windows antes do 14G.3.
- Regra de concorrência: manter somente um push de código por vez na branch atual devido a `cancel-in-progress: true`; documentação pode ser preparada em paralelo, mas o próximo lote de código só será enviado após gate completo.
- 14G.3 permanece dependente de 14G.2 e de prova de produtor real de sessão incremental; se inexistente, registrar bloqueio sem criar sessão artificial.


## 09/12/2026 — 14G.2 enviado; CI #3317 em execução
- 14G.1 gate aprovado: CI #3316 / run `48353211689` COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos Equipe: Windows `16309446266`, portable `16309601182`, Installer `16309736223`.
- 14G.2 commit único enviado: `44359ed5fcc0f6584eaf5c0e78d75fd681f97af6`, mensagem `feat(sync): expose review-only candidate status remotely (14G.2)`.
- Arquivos: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `RemoteControlServer.cs` e `tests/js/phone.test.mjs`.
- Contrato remoto aditivo: `IsCandidateForReview` e `PlaybackId` opcionais; `candidate_review` exige marcador, IDs Session/Playback/Revision, 100/100, status `candidate_requires_human_review` e `CanProject=false`. `ready` preserva o contrato anterior e continua exigindo `CanProject=true`. JSON legado sem os campos permanece desserializável.
- Painel mobile agora mostra candidato para revisão humana e bloqueio explícito de projeção; renderer aceita JSON PascalCase e camelCase, mantendo fallback de status legado. Testes cobrem candidato, campos faltantes/inseguros, round-trip JSON e apresentação mobile.
- CI #3317 / run `48355845991`, SHA `44359ed5fcc0f6584eaf5c0e78d75fd681f97af6`: IN_PROGRESS no último poll. Não iniciar lote de código dependente até conclusão.
- 14G.3: aproveitar execução do gate para auditar produtor real de sessão incremental; nenhuma integração será simulada.


## 09/12/2026 — Correção do gate 14G.2
- Diagnóstico CI #3317 / run `48355845991`: falha no step `Validate AI technology parity in current layout` (job cloud-worker-tests); causa exata: `tests/ai_layout_parity.py` ainda exige a implementação inline antiga `$('remoteSyncState').textContent=s.stage==='not_started'`, removida pela extração do renderer. Os testes de layout anteriores passaram; build foi skipped. Correção autorizada: atualizar o guard estrutural para exigir `renderRemoteSyncStatus(s)`, branch `candidate_review`, mensagem de revisão humana, bloqueio explícito de projeção e chamada pelo comando syncstatus; manter as demais verificações e não reduzir cobertura.
- Auditoria preliminar 14G.3: `MainWindow.AiStudioWorkspace.cs` não instancia sessão incremental; `AiPreparationCoordinator.cs` e `AutonomousAlignmentOrchestrator.cs` também não instanciam nem publicam `AiSyncIncrementalSessionContract.Session`. `MainWindow.AiPreparationIntegration.cs` publica somente snapshots do contrato remoto de preparação de letra. Indício atual: não há produtor real integrado; confirmar por busca completa no branch antes de declarar bloqueio definitivo.


## 09/12/2026 — Correção 14G.2 enviada / CI #3318
- Correção aplicada em commit `6f3e2d1cc4ff1e590c9a066c3ff2707b4c95d074`: `tests/ai_layout_parity.py` agora exige renderer `renderRemoteSyncStatus`, status candidate_review, revisão humana e projeção bloqueada, em vez de depender da implementação inline antiga. CI #3318 / run `48356268598` em andamento.
- Auditoria de 14G.3: arquivos ativos inspecionados (`MainWindow.AiStudioWorkspace.cs`, `MainWindow.AiPreparationIntegration.cs`, `AiPreparationCoordinator.cs`, `AutonomousAlignmentOrchestrator.cs`). Nenhum produtor que instancia/atualiza `AiSyncIncrementalSessionContract.Session` foi encontrado; os usos do contrato são apenas suas validações e o adapter/testes. A integração 14G.3 permanece bloqueada até surgir produtor real; não simular sessão.


## 09/12/2026 — Ajuste da assertion mobile 14G.2
- CI #3318 / run `48356268598` passou pelo guard AI layout após a correção, mas falhou no mobile Playwright: 220 testes passaram e 1 assertion estática falhou porque exigia o literal `candidate_requires_human_review` dentro do HTML; esse código vem do snapshot C# e o renderer mobile exibe a descrição textual, sem hardcode de status. Correção mínima: validar no HTML `candidate_review` e `Candidato pronto para revisão humana`, mantendo os testes runtime que injetam status code, playback ID e CanProject=false.


## 09/12/2026 — Correção mobile enviada / CI #3319
- Correção enviada em commit `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`: assertion mobile agora valida `candidate_review` e texto `Candidato pronto para revisão humana`, enquanto o teste runtime continua injetando status code e metadados reais. CI #3319 / run `48356894551` enfileirada para SHA 3168013d.


## 09/12/2026 — CI #3319 verde; 14G.3 autorizado com guardas reais
- CI #3319 / run `48356894551`, SHA `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`: COMPLETED / SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS. O job mobile passou após a correção (221 verificações totais, 0 falhas); o build Windows e a verificação dos três artefatos concluíram.
- Artefatos Equipe: Windows x64 `16311846624` (88,292,351 bytes), portable ZIP `16311951496` (88,288,519 bytes), Installer `16311956607` (62,737,693 bytes).
- 14G.2 aprovado pelo gate #3319. 14G.3 autorizado para auditoria e integração somente de eventos reais: o workspace possui jobs mVocalToolkit (AlignAsync/GetJobAsync) e Turbo-Lyrics (AlignReferenceAsync), mas não usa atualmente `AiSyncIncrementalSessionContract.Session` nem o mapper vocal→playback. Não transformar conclusão do alinhamento vocal em Ready/candidato. Exigir identidade real do playback instrumental e etapa efetiva do mapper antes de publicar candidate_review. Se essa fonte não existir no fluxo atual, expor apenas progresso real da etapa vocal, manter CanProject=false e registrar o bloqueio da etapa de mapeamento; não inventar PlaybackId nem sessão artificial.
- 14G.3 não altera scheduler/player/cues/projeção; não altera layout/estrutura da UI. Paridade seletiva Principal/Equipe permanece obrigatória para integração funcional.


## 09/12/2026 — 14G.2 aprovado em CI #3319
- 14G.2 final aprovado pela CI #3319 / run `48356894551`, SHA `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`: SUCCESS nos jobs cloud-worker-tests e build. Playwright mobile passou (221 verificações, 0 falhas). Artefatos Equipe: Windows `16311846624` (88,292,351 bytes), portable `16311951496` (88,288,519 bytes), Installer `16311956607` (62,737,693 bytes).
- Antes de avançar 14G.3, realizar portagem seletiva do contrato remoto e renderer mobile às branches oficiais Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`; comparar arquivos individualmente, sem copiar XAML ou fazer merge. Executar CI dos dois destinos se aplicável.


## 09/12/2026 — Rodada de portagem 14G.2 Principal/Equipe — checkpoint da sessão
- Pedido do usuário: continuar lotes após a CI #3319 verde e executar o máximo compatível nesta rodada.
- CI de referência 14G.2: #3319 / run `48356894551`, SHA validado `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`, SUCCESS em cloud-worker-tests e build; Playwright mobile 221/221. Artefatos Equipe: Windows x64 `16311846624`, portable `16311951496`, installer `16311956607`. O HEAD da branch de lotes avançou depois somente com documentação até `1ed909e37b15619dd491b44dd23dbb4249610188`.
- Portagem seletiva 14G.2 enviada para as branches oficiais, preservando XAML/layouts: Principal `feature/ai-sync-original-left`, SHA funcional atual no momento deste checkpoint `d6bcf7d29c617b74e5f8e76038c81f143bdbd4dc`; Equipe `feature/ai-sync-equipe-right`, SHA funcional `8929120a6908a5f76a5858b96f4235065d6e54a8`.
- Foram incluídos contrato remoto e testes C#, runner/projeto de testes, handler desktop `syncstatus`, painel móvel de revisão de candidato, renderer, testes mobile e guard estrutural. A resposta manual de refresh precisa ser desserializada/renderizada; corrigida via `act('syncstatus')` nas duas variantes.
- Primeiro gate Principal #3334 / run `48360591941` e Equipe #3335 / run `48360606839` falharam somente na assertion de paridade que ainda exigia o botão legado `act('aiopen')` depois que o painel havia sido convertido para sincronização. Logs lidos; builds foram skipped por dependência. A assertion foi ajustada para exigir o novo painel/renderer/syncstatus e preservar os checks de bloqueio.
- Execuções intermediárias #3336, #3337, #3338 e #3339 foram canceladas por novos commits em refs com `cancel-in-progress: true`; não contam como validação. O commit sequencial de correção do renderer gerou os gates vigentes Principal #3340 / run `48361083591` (SHA `d6bcf7d...`) e Equipe #3341 / run `48361097209` (SHA `8929120...`). Ambos estavam com `cloud-worker-tests` em andamento na última consulta; nenhum build nem artefato das variantes deve ser declarado até estado terminal.
- A correção funcional mínima da UI não altera geometria/layout, player, cues, scheduler, projeção/Holyrics, engines, fallback offline ou sincronismo manual. Não houve alteração planejada nos arquivos XAML.
- Auditoria 14G.3: `MainWindow.AiStudioWorkspace.cs` contém tarefas mVocalToolkit (`AlignAsync`/ `GetJobAsync`) e Turbo-Lyrics (`AlignReferenceAsync`), mas não instancia/atualiza `AiSyncIncrementalSessionContract.Session` nem chama `VocalPlaybackWordOnsetMapper`. Não criar sessão/PlaybackId artificial. Candidato completo só quando playback instrumental identificado e mapper executado com dados reais; manter CanProject=false até revisão/validação.
- Resultado desta rodada até este checkpoint: 1 lote funcional 14G.2 de portagem, em validação nas duas variantes; 14G.3 não elegível para implementação real sem pré-requisito. Não inventar percentuais e não marcar 14G.2 como concluído nas variantes.
- Próxima ação: aguardar #3340/#3341; em caso de falha, ler log e fazer uma única correção agrupada na branch afetada. Se ambos aprovarem, confirmar três artefatos por variante e comparar diff protegendo geometria; depois atualizar este checkpoint com os SHAs/run/artifact IDs reais.


## 09/12/2026 — Portagem 14G.2: falha de compilação identificada e correção enviada
- CIs de portagem Principal #3344 / run `48361660716` e Equipe #3345 / run `48361677331`: `cloud-worker-tests` SUCCESS em ambas; build Windows FAILURE em ambas.
- Causa idêntica confirmada nos logs: `NETSDK1022 Duplicate Compile items`, porque `RemoteAiSyncStatusContractTests.cs` é incluído automaticamente pelo SDK e também estava listado explicitamente no `Lyravoxen.TimelineTests.csproj`.
- Correção mínima enviada, sem remover o link explícito do contrato compartilhado: remover somente `<Compile Include="RemoteAiSyncStatusContractTests.cs" />` do csproj em cada branch. Principal commit `7fbce85b3cf1eb247fdcd9a976153d53fb733211`; Equipe commit `71e19a66b6e1df79f8ed80b055e8d445b6b2073c`.
- Novos gates: Principal #3346 / run `48364357971`; Equipe #3347 / run `48364368282`. Ambos IN_PROGRESS na última consulta; aguardar build Windows e artefatos. Não contar #3344/#3345 como sucesso.
- O pedido do usuário é execução sequencial contínua de lotes; não parar após cada resposta. Próxima ação: acompanhar #3346/#3347; se ambos verdes, confirmar artefatos e seguir imediatamente para próximo lote elegível. Se falhar, corrigir causa comprovada e reexecutar.
- 14G.3: auditoria atual continua sem produtor real de `AiSyncIncrementalSessionContract.Session` e sem chamada efetiva ao `VocalPlaybackWordOnsetMapper` a partir do workspace ativo. Portanto, não há integração funcional segura a enviar sem pré-requisito real. Concluir auditoria/documentação candidate-only e identificar o ponto exato de produção de sessão como tarefa seguinte, sem fabricar PlaybackId/sessão.


## 09/12/2026 — Auditoria 14G.3: produtor real ainda não integrado

- Auditoria de código feita no checkpoint da branch `feature/ai-sync-batch-13c-current-session-guard` após 14G.2. Evidência confirmada nos arquivos ativos consultados:
  - `MainWindow.AiStudioWorkspace.cs`: fluxo mVocalToolkit executa `AlignAsync` / `GetJobAsync`; fluxo Turbo-Lyrics executa `AlignReferenceAsync`. Esses resultados são alinhamentos de gravação vocal/letra e não criam por si só uma sessão incremental ligada ao playback instrumental.
  - `MainWindow.AiPreparationIntegration.cs`: publica `RemoteAiSyncStatusSnapshot` a partir do status de preparação de letras, com comentário explícito de que Lyrics Ready não representa validação acústica final. Não instancia `AiSyncIncrementalSessionContract.Session`.
  - `AiPreparationCoordinator.cs`: não há instanciação/publicação da sessão incremental no conteúdo consultado.
  - `AutonomousAlignmentOrchestrator.cs`: coleta candidatos de engines de alinhamento de gravação; não é produtor de sessão incremental nem prova de mapeamento para o playback ativo.
  - `VocalPlaybackWordOnsetMapper.Map` exige alinhamento vocal, match musical, mapa de ocorrências e frame sequences de vocal e playback; seu resultado é explicitamente candidate-only e não publica no scheduler. Nenhum chamador real foi encontrado nos arquivos de integração auditados.
- Resultado: 14G.3 **BLOQUEADO PARA INTEGRAÇÃO FUNCIONAL**. Não criar SessionId/PlaybackId/revision artificiais; não converter job ID em playback ID; não promover alinhamento vocal isolado a alinhamento instrumental; não publicar cues nem liberar projeção.
- Critério objetivo para desbloqueio: identificar o ponto real que inicia/identifica o playback instrumental ativo, obter IDs estáveis de sessão/playback e revisão, produzir frames/proveniência do playback, executar mapper com dados reais e ligar atualizações/cancelamento/falha à sessão; então testar stale revision, troca de faixa, cancelamento, ausência de mapa e candidate-only. Até lá, manter `CanProject=false`.
- Nenhuma alteração de código, XAML, geometria, player, scheduler, cues, engines ou layout foi feita nesta auditoria. O próximo trabalho seguro é localizar/definir a origem real de playback/frame data e documentar o contrato de integração, sem simular dados.
- CIs de portagem 14G.2: Equipe #3347 / run `48364368282`, SHA `71e19a66b6e1df79f8ed80b055e8d445b6b2073c`, build SUCCESS e três artefatos publicados (Windows x64, portable ZIP, installer). Principal #3346 / run `48364357971`, SHA `7fbce85b3cf1eb247fdcd9a976153d53fb733211`: cloud-worker-tests SUCCESS; build publicou os três artefatos e estava na verificação final no último poll; aguardar conclusão terminal antes de marcar gate completo.


## 09/12/2026 — Complemento da auditoria 14G.3: identidade real do player encontrada

- A inspeção recursiva da árvore e dos pontos de entrada do player refinou a conclusão anterior: **existe identidade real de ciclo de player**, embora ainda não exista produtor integrado de sessão incremental com evidência acústica suficiente.
- Em `MainWindow.xaml.cs`, `_playerSessionId` é gerado com `Guid.NewGuid().ToString("N")` a cada carregamento de mídia; `Player_WebMessageReceived` rejeita mensagens com session antiga, recebe o `videoId` efetivamente reportado pelo IFrame Player e atualiza posição/duração/estado reais. `YouTubePlayerPage.cs` transmite session, videoId, seconds, duration e state. `MainWindow.PlayerIdentity.cs` acompanha troca efetiva da faixa.
- Isso fornece candidatos legítimos para identidade do ciclo (`SessionId = _playerSessionId`) e faixa ativa (`PlaybackId` derivado da identidade de mídia, com validação de session), mas não fornece sozinho revisão de sincronismo nem dados de chroma do playback.
- `LiveAudioTranscriptionService.cs` captura mix WASAPI em segmentos e timestamps de reprodução para transcrição ao vivo; não emite `VocalToInstrumentalOccurrenceAssociator.FrameSequence` nem frames de chroma com proveniência. `AudioMonitorService.cs` também captura mix, mas não expõe sequência de frames musicais para o mapper. `LocalAudioFingerprintService.cs` gera fingerprint/features de arranjo para arquivo local; as rotinas de chroma são internas e o resultado é candidato de descoberta, não uma sequência temporal ao vivo pronta para o mapper.
- `VocalPlaybackWordOnsetMapper.Map` e `VocalToInstrumentalOccurrenceAssociator.Associate` exigem sequências de frames vocais e de playback, mapa validado de ocorrências e match musical. Não foi encontrado produtor no pipeline de UI/player que construa e forneça esses objetos a partir do playback ativo.
- **Conclusão revisada:** 14G.3 não está bloqueado por ausência de identidade do player; está bloqueado na fronteira de evidência: falta um produtor de frames/chroma temporal do playback ativo com RecordingId/proveniência, além do caminho de revisão/versionamento que conecte esses frames ao vocal stem e ao mapa de ocorrências. Não instanciar uma sessão pronta/candidate apenas com o videoId e o timestamp do player. Não declarar sync-ready com transcrição do mix, fingerprint agregado ou alinhamento vocal isolado.
- Próxima implementação segura dentro do escopo 14G.3: projetar e testar um extrator de frames temporais do áudio real capturado do playback, com identidade por sessão/faixa, timestamps monotônicos, hash/proveniência e cancelamento/troca de faixa; só depois conectar o resultado ao associador/mapper e publicar candidate_review. A captura/transcrição existente deve permanecer inalterada até existir teste de regressão e confirmação de custo/impacto.
- CI Principal #3346 / run `48364357971`, SHA `7fbce85b3cf1eb247fdcd9a976153d53fb733211`: jobs cloud-worker-tests e build COMPLETED/SUCCESS; artefatos Windows x64 `16313098191`, portable ZIP `16314302562`, installer `16314267932`. CI Equipe #3347 / run `48364368282`, SHA `71e19a66b6e1df79f8ed80b055e8d445b6b2073c`: jobs cloud-worker-tests e build COMPLETED/SUCCESS; artefatos Windows x64 `16314898976`, portable ZIP `16314769174`, installer `16313563714`.


## 09/12/2026 — 14G.3 sublote A enviado: fábrica de frames cromáticos com proveniência real

- Implementado `PlaybackChromaFrameSequenceFactory` na branch de trabalho, sem ativar captura nova nem alterar player/UI. A factory recebe uma identidade `InstrumentalPlayback` já existente e arquivo de áudio de captura; não fabrica RecordingId, PlaybackId ou SessionId.
- Valida campos obrigatórios da identidade, hash SHA-256 antes e depois da extração (proteção contra arquivo alterado), papel InstrumentalPlayback, duração declarada versus duração decodificada (tolerância 50 ms), timestamps estritamente crescentes, limites de duração/frames e 12 classes cromáticas não negativas com energia. Reutiliza `TemporalChromaFeatureExtractor` e anexa `ChromaExtractionProvenance` validada.
- Resultado é somente `VocalToInstrumentalOccurrenceAssociator.FrameSequence` candidate-only. Não instancia sessão incremental, não cria mapa de ocorrências, não chama mapper, não cria/publica cues, não altera scheduler/projeção/player/engine/layout. A factory não deve ser chamada pelo app até a fonte real de arquivo/identidade de playback estar conectada e validada.
- Testes adicionados: fixture WAV sintética (somente teste), sucesso e proveniência, rejeição de papel vocal, hash incorreto, duração divergente, identidade ausente e arquivo ausente. O teste sintético não é evidência de validação musical nem substitui captura real.
- Arquivos do sublote: novo serviço, novo teste, runner e csproj. Teste fica na inclusão implícita do SDK; somente o serviço é linkado explicitamente, evitando NETSDK1022.
- Gate único enviado para evitar cancelamento concorrente; aguardar CI completa do SHA exato antes de qualquer próximo push de código. Próxima tarefa após gate: teste de integração do produtor real de arquivo de captura/identidade no player sem tocar UI, ou registrar bloqueio caso não haja fonte persistente e independente.


## 09/12/2026 — Retomada 14G.3A: falha #3348, correções e gate vigente #3351

- Última compilação recebida: Windows build #3348 / run `48367402754`, commit `550d86b4d861fadb7c2333ba6479c9fc6786a1e5`, branch `feature/ai-sync-batch-13c-current-session-guard`. Resultado: `cloud-worker-tests` SUCCESS; job `build` FAILURE. A compilação do motor Rust/adblock passou; a falha C# ocorreu ao publicar Desktop.
- Causa comprovada pelos logs do job Windows #3348: `src/Lyravoxen.Desktop/Services/PlaybackChromaFrameSequenceFactory.cs` não importava `System.IO`; símbolos `File`, `FileStream`, `FileMode`, `FileAccess`, `FileShare` e `IOException` não eram resolvidos. Havia também aviso de nulabilidade para `audioPath`.
- Correções enviadas, em sequência, na branch de trabalho:
  1. `406f81f868139bfa2c4a8b8fb0b90640196894fd` — adiciona `using System.IO`; execução #3349 / run `48368546714` foi CANCELLED pelo próximo push antes de validar.
  2. `d0dfad50f08c2801514fe39aeddee8f6917f9fdb` — valida/guarda o caminho não nulo imediatamente após `File.Exists`; execução #3350 / run `48368594402` foi CANCELLED pelo próximo push.
  3. `3604d81257e15deaaf4fc593a8f48ad5964cfeea` — usa `validatedAudioPath` também no hash posterior à extração, fechando a mesma identidade de caminho; HEAD confirmado no momento do checkpoint.
- Não contabilizar #3349 ou #3350 como verde; ambos foram cancelados por `concurrency: cancel-in-progress: true`. Gate vigente #3351 / run `48368636674`, SHA `3604d81257e15deaaf4fc593a8f48ad5964cfeea`: estava IN_PROGRESS na última consulta. `cloud-worker-tests` ID `148534453116` tinha 17 passos concluídos com sucesso e estava em `Install Playwright Chromium`; ainda não havia job Windows build listado. Consultar resultado terminal antes de novo push de código.
- Nenhum artefato de release novo foi publicado a partir de #3348; seus passos de empacotamento/upload foram skipped após a falha de compilação. Só atribuir artefatos a #3351 depois de confirmar job build, upload e verificação final dos três pacotes.
- Limites técnicos reafirmados: 14G.3A fabrica sequência cromática candidate-only a partir de arquivo/identidade instrumental fornecidos; usa hash SHA-256 antes/depois, duração e frames temporais. Seus testes usam WAV sintético e não provam captura musical real. Não cria sessão incremental, não executa mapper, não cria cues e não autoriza projeção.
- Auditoria da origem de áudio: `LiveAudioTranscriptionService` captura mix WASAPI em blocos de 5 s e alimenta a fila/Whisper; não conserva frame sequence cromática nem identidade de gravação por arquivo. `AudioMonitorService` captura loopback para transmissão remota em PCM 24 kHz/100 ms, mas não fornece frames/proveniência. Ambas são funcionalidades existentes protegidas; não reaproveitar nem alterar essas rotas neste sublote.
- Há identidade de ciclo do player (`_playerSessionId`, session reportada pelo IFrame e `videoId` ativo), mas isso não prova identidade independente da gravação instrumental. O áudio de loopback pode conter o mix vocal+instrumental; não rotular esse mix como `InstrumentalPlayback`, não declarar RecordingId/PlaybackId baseado apenas em videoId e não chamar `VocalPlaybackWordOnsetMapper.Map` sem duas gravações independentes, SHA/duração validados, mapa/anchors e sequências de frames reais.
- Próxima etapa segura após o gate #3351: (a) confirmar compilação e três artefatos; (b) se verde, pré-registrar e construir prova isolada de fonte/captura de playback (sem alterar captura Whisper atual), com testes para início/parada, cancelamento, troca de faixa/sessão, timestamps monotônicos, hash/proveniência, limites e descarte de dados obsoletos; (c) demonstrar que a origem não é um mix inadequado antes de classificá-la como instrumental. Se não houver fonte independente, registrar bloqueio técnico e preservar `CanProject=false`. Não integrar UI/Remote/Player ainda.
- Proteções mantidas: não tocar `main`, não fazer merge, não alterar branches Principal/Equipe oficiais nem geometria/UI/player/cues/scheduler/Holyrics/engines/offline/sync manual; esta branch de lotes compila variante Equipe e não substitui validação Principal.
- Percentuais de progresso não atualizados: esta rodada corrigiu compilação e aguarda CI; não existe nova validação acústica real que justifique aumentar percentual funcional.


## 09/12/2026 — Gate aprovado 14G.3A: CI #3351 SUCESSO

- Run `#3351` / `48368636674` terminou `COMPLETED / SUCCESS` no SHA de código `3604d81257e15deaaf4fc593a8f48ad5964cfeea`, branch `feature/ai-sync-batch-13c-current-session-guard`.
- Jobs: `cloud-worker-tests` ID `148534453116` SUCCESS; `build` ID `148536028408` SUCCESS. Nenhuma etapa falhou.
- Validações Windows concluídas com sucesso: testes transacionais offline; inferência real Qwen3 offline; restore NuGet; setup/toolchain e compilação Rust; `dotnet publish`; verificação dos assets/payload de IA; empacotamento nativo e uBlock Origin Lite com digest/license pin; TimelineTests (incluindo PlaybackChromaFrameSequenceFactoryTests); ZIP portátil; instalador Inno Setup; uploads e etapa `Verify three published release artifacts`.
- Três artefatos Equipe publicados e verificados:
  1. Windows x64 — ID `16316202021`, 88.295.052 bytes, SHA-256 do ZIP de artifact `f9096e7cf762d950d7e5587884567beb5921226bd75d4ac08312d25705f0d2e1`.
  2. Portable ZIP — ID `16316366883`, 88.290.744 bytes, SHA-256 `73591f929b090d970f94204b0cd6b3754a83ad16377be0e9de1afe352a96893b`.
  3. Installer — ID `16315044584`, 62.739.321 bytes, SHA-256 `4a5677c55e1b68ee5b55f31f74f75fe6b2c3a60562baa2cb1807446441715c50`.
- Os artefatos expiravam em `2027-03-09T18:00:49Z`. São artefatos de Actions da variante Equipe na branch de lote; não representam publicação de release/tag, validação Principal ou teste acústico em palco.
- A falha de compilação #3348 foi corrigida por commits `406f81f`, `d0dfad5` e `3604d81`. As CIs intermediárias #3349 e #3350 foram CANCELLED pela concorrência e não contam como validação. #3351 é o gate verde que valida o HEAD de código `3604d81`.
- Docs de continuidade já receberam checkpoint do diagnóstico e plano no commit documental `d7fe78f248c1c7a022706b7f21bed15a3803615b`; este complemento registra o gate terminal e IDs reais dos três artefatos.
- Estado funcional 14G.3A: aprovado em compilação/testes estruturais, ainda candidate-only. Não declarar sincronismo instrumental ponta-a-ponta, precisão acústica PT-BR ou projeção automática. A captura atual WASAPI de mix/Whisper não é por si só uma fonte independente de instrumental playback; não alterar captura existente nem criar RecordingId/PlaybackId/SessionId artificial.
- Próxima ação autorizada: avançar para o sublote técnico seguinte de produtor/captura independente de playback, inicialmente em spike isolado e testes; provar primeiro se a origem contém apenas instrumental sem mic/vocal misturado. Preservar Player/Whisper/AudioMonitor existentes, manter shadow/candidate/CanProject=false, e só integrar mapper/session depois de identidade/hash/duração/mapa/frames reais. Se não houver fonte independente, registrar bloqueio e continuar frentes independentes de teste/corpus/harness em lote único.
- Concorrência: #3351 concluída; agora é seguro preparar próximo push agrupado após pré-registro. Continua obrigatório usar um push de código por gate; documentação Markdown não aciona o workflow conforme paths-ignore.
- Percentual funcional não foi aumentado: build verde não mede precisão musical em reprodução real.

## 09/12/2026 — Pré-registro do próximo ciclo após gate 14G.3A verde

- Pedido do usuário: executar o máximo de lotes/sub-lotes seguros em sequência, sem paradas desnecessárias. Decisão operacional: continuar automaticamente dentro da branch de trabalho, respeitando um push de código por CI e todos os gates.
- Estado aprovado: 14G.3A compilou e passou no gate #3351 (run `48368636674`, SHA de código `3604d81257e15deaaf4fc593a8f48ad5964cfeea`); artefatos Equipe: Windows x64 `16316202021`, portable `16316366883`, installer `16315044584`.
- Próximo sublote pré-registrado: 14G.3B — hardening isolado da fábrica de frames cromáticos e harness de captura, sem conexão ao player nem alteração da captura WASAPI atual.
- Arquivos previstos: `PlaybackChromaFrameSequenceFactory.cs`, `PlaybackChromaFrameSequenceFactoryTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs`; manter `TemporalChromaFeatureExtractor` inalterado e factory candidate-only.
- Testes planejados: fixture explicitamente sintética; cancelamento pre-cancelado e durante leitura/extração; identidade inválida; hash inválido; arquivo indisponível; arquivo alterado entre hashes com seam controlável; duração inválida; limites/frames; nenhum resultado em erro. Testes determinísticos sem dependência de timing real.
- Proteções: não alterar `LiveAudioTranscriptionService`, `AudioMonitorService`, `MainWindow.xaml.cs`, `MainWindow.PlayerIdentity.cs`, `MainWindow.AiStudioWorkspace.cs`, `MainWindow.AiPreparationIntegration.cs`, `MainWindow.Remote.cs`, scheduler, cues, Holyrics, UI, geometria, engines, modo offline ou sync manual. Não criar sessão incremental artificial.
- Bloqueio técnico: as rotas WASAPI atuais capturam loopback/mix e não comprovam instrumental isolado. Player session + YouTube videoId identificam ciclo/faixa, não uma gravação independente. Não criar `InstrumentalPlayback` a partir de mix vocal+instrumental ou só do videoId. Mapper e `AiSyncIncrementalSessionContract.Session` aguardam fonte instrumental independente, RecordingId/SHA/duração/proveniência reais e mapa vocal→playback validado.
- Gate exigido para o lote: TimelineTests, cloud worker/mobile parity, Windows Equipe build e três artefatos. Nenhum teste sintético será tratado como validação acústica; percentual funcional não será elevado.
- CI #3351 está SUCCESS. Workflow usa concurrency group `lyravoxen-${{ github.ref }}` com `cancel-in-progress: true`; `.md` está em `paths-ignore`. Antes do push único, confirmar HEAD e ausência de run ativa. `main` intocada, sem merge.


## 09/12/2026 — 14G.3B validado: CI #3356 SUCCESS e três artefatos

- Run #3356 / 48373067290 = completed/success, SHA 1c894a4646651c918c4991ca903aa7d63a94e2ef. Jobs cloud-worker-tests 148550288967 SUCCESS (23 passos) e build 148553501088 SUCCESS (32 passos), sem falhas.
- Correções desta rodada: 282c44d primeiro seam/testes; 6656450 rename parcial; 3a82423 corrige chamada residual; daf8c23 método ExtractFrames + delegate override; 1c894a4 corrige atribuições dos testes para ExtractOverrideForTests.
- Runs intermediários não aprovados: #3352 48370811759 lint; #3353 48371178166 referência residual; #3354 48371444906 lint com delegate property; #3355 48371840037 harness atribuía ao método. #3356 é o gate verde final.
- Gates aprovados: offline transac tests, Qwen3 offline inference, NuGet restore, Rust native, dotnet publish, assets/payload, uBlock Lite pinned integrity, TimelineTests incluindo factory e cancelamento, ZIP portátil, instalador, uploads e Verify three published release artifacts.
- Artefatos Equipe: Windows x64 ID 16320076064, 88295466 bytes, SHA-256 24eb41b2d064fb5de35b600f555e78a7a4aaa8c08bb6d09981c768a4946a61a5; Portable ZIP ID 16320021118, 88290752 bytes, SHA-256 32cd933e25824df5aeee90c877e0147106c705befe3fabb8ffcb4559891e4e03a; Installer ID 16317589073, 62736439 bytes, SHA-256 82774d82945b5a0d64d4e0769b78dfe0a12157818fc90ffbb1172d601592b22c.
- 14G.3B acrescentou método interno ExtractFrames com delegate opcional ExtractOverrideForTests. Produção usa o extractor real por padrão; testes simulam cancelamento antes e durante a extração e restauram delegate em finally. Fixtures são sintéticas. TemporalChromaFeatureExtractor, LiveAudioTranscriptionService, AudioMonitorService, player, UI, mapper, cues e scheduler ficaram inalterados.
- Limite funcional: 14G.3A/3B valida factory/harness candidate-only com WAV sintético; não prova captura instrumental real, alinhamento ponta a ponta, precisão PT-BR ou projeção. Loopback pode conter mix vocal+instrumental. Não fabricar InstrumentalPlayback de loopback nem videoId/player session. CanProject=false continua.
- Próxima ação proposta: 14G.3C avaliar uma fonte instrumental independente e contrato de rejeição de fonte/mix inadequado, sem alterar captura atual; sem fonte independente, registrar blocker e trabalhar corpus/harness de duas gravações separadas. Não integrar player/mapper sem RecordingId, SHA, duração, mapa/anchors e frames independentes reais.
- Percentual funcional não aumenta: compilação e fixtures não equivalem a medição acústica real. Artefatos são Equipe nesta branch, não Principal, release/tag ou teste de palco. main intocada, sem merge.
- CI #3356 concluída; antes de próximo código, pré-registrar 14G.3C e conferir HEAD e ausência de run ativa.


## 09/12/2026 — Pré-registro 14G.3C: separação e prova de origem do áudio

- Pedido do usuário continua sendo execução sequencial máxima de lotes seguros. 14G.3B foi aprovado no run #3356 / 48373067290 (SUCCESS), código 1c894a4; três artefatos Equipe disponíveis. O checkpoint terminal anterior registra artefatos/IDs e histórico de falhas corrigidas.
- Próximo sublote 14G.3C, somente contratos/tests/docs: provar separação entre `SystemPlaybackMix` (loopback WASAPI potencialmente misto) e `InstrumentalPlayback` (gravação instrumental independente). Não implementar captura de loopback adicional nem alterar `LiveAudioTranscriptionService` ou `AudioMonitorService`.
- Evidência de repositório: `LiveAudioTranscriptionService` usa `WasapiLoopbackCapture` e descreve explicitamente `playback mix`; `AudioMonitorService` usa `WasapiLoopbackCapture` para transmitir o som do PC; não há neste branch fonte/serviço de capture instrumental isolado. Player fornece `videoId`/player session, não identidade de gravação independente. O arquivo de captura não pode ser marcado `InstrumentalPlayback` apenas por essas origens.
- Adicionar contrato versionado de origem de gravação (ex.: `SystemPlaybackMix`, `InstrumentalStemFile`, `DedicatedInstrumentalCapture`, `Unknown`) com regra fail-closed: apenas fontes independentes com provenance explícita podem satisfazer InstrumentalPlayback; loopback mix sempre rejeitado pelo mapper/factory. `Unknown` abstém. Contrato não cria hardware/capture API nem altera captura atual.
- Adicionar TimelineTests: loopback mix rejeitado como instrumental; unknown rejeitado; stem instrumental selecionado/importado com hash real pode avançar a uma candidate factory somente se identidade satisfaz role/source/provenance; trocar videoId/player session não é evidência de RecordingId; null/whitespace provenance abstém. Test data synthetic explicitamente labeled; não alegar teste acústico.
- Preservar `PlaybackChromaFrameSequenceFactory` candidate-only, `ExtractFrames`/override, extractor, Whisper capture, remote audio monitor, Player identity, AI workspace, orchestration, session, map/associator/mapper, cues/scheduler/projection, UI/layout, offline/manual sync. `CanProject=false`; não chamar mapper até haver duas gravações reais independentes + anchors/mapa + IDs/hash/duração.
- Gate exigido: C# lint/cloud/mobile, TimelineTests, Windows Equipe compile/build + 3 artefatos; sem percentual funcional maior porque não mede sync em áudio real. Main intocada, sem merge.
- Antes de qualquer novo push, verificar branch head e ausência de run ativa; workflow tem cancel-in-progress=true. Docs Markdown ignoradas pelo CI.

## 09/12/2026 — 14G.3C validado: CI #3357 SUCCESS e três artefatos

- Run #3357 / 48375423794 terminou completed/success, SHA 22b239bab1cbceeb348ced4563ee3587bb6899d6. Jobs cloud-worker-tests ID 148558701375 SUCCESS (23 passos) e build ID 148560417909 SUCCESS (32 passos); nenhum passo falhou.
- Novo contrato RecordingSourceProvenance.cs e testes RecordingSourceProvenanceTests.cs: enum Unknown, SystemPlaybackMix, InstrumentalStemFile, DedicatedInstrumentalCapture. Loopback mix é rejeitado como InstrumentalPlayback; unknown, ID/provenance ausentes, target role inválido e fonte não independente também são rejeitados. Stem/captura dedicada passam apenas na classificação com provenance explícita e independent=true. O descriptor classifica origem, não realiza capture. Fixtures são sintéticas, sem dispositivos reais.
- Wiring TimelineTests inclui o contrato e chama a suíte. Cloud C# static checks passou; TimelineTests, dotnet publish, Rust, assets, uBlock digest, ZIP, Windows x64, installer e Verify three artifacts passaram.
- Artefatos Equipe: Windows x64 ID 16322240878, 88.297.776 bytes, SHA-256 769f29cf7eb352ddad707134a2c7eeeb2b22fce6f8700c8eaa90c792ea36e919; Portable ZIP ID 16322346282, 88.292.242 bytes, SHA-256 244e193c7c547221410a49c162c70bf49c6001b33f6292ce41da351d34742e44; Installer ID 16322116392, 62.733.450 bytes, SHA-256 a24a48aae8379b9061926286c78a0b4e941690d002f66bc94ce1ab438b473b1a.
- Artefatos expiram 2027-03-09T18:34:16Z. São artifacts Actions da variante Equipe na branch de lotes; não release/tag, não Principal, não teste de palco.
- 14G.3C impede falso positivo de loopback mix como playback instrumental; não existe produtor instrumental independente implementado. LiveAudioTranscriptionService e AudioMonitorService permanecem loopback mix e foram preservados. Player session/videoId não provam RecordingId/proveniência acústica. Mapper/associator ainda não foram integrados. CanProject=false.
- Próximo passo: inspecionar proveniência existente de stem importado/selecionado no Assistente IA e definir adapter somente para seleção explícita de arquivo instrumental com hash/duração reais, sem derivar origem da captura WASAPI. Não liberar mapper sem fonte independente, hash, duração, map anchors, duas sequências reais e identidade de reprodução. Não assumir tipo do arquivo pelo nome/extensão.
- Não incrementar percentual funcional: CI verde valida estrutura/testes, não sincronismo acústico real/PT-BR. main intocada, sem merge. Antes de novo push, pré-registrar 14G.3D e consultar run ativa.

## 09/12/2026 — Pré-registro 14G.3D: proveniência explícita de instrumental em arquivo local

- Pedido contínuo do usuário: executar lotes seguros sequencialmente, sem esperar autorização adicional para ações no escopo previamente estabelecido.
- 14G.3C aprovado no run #3357 / 48375423794, SHA de código 22b239bab1cbceeb348ced4563ee3587bb6899d6. O checkpoint anterior detalha os artefatos e os testes. CI atual concluída; sem run ativa conhecida na leitura mais recente.
- Auditoria real da UI: `MainWindow.AiStudioWorkspace.cs` oferece seleção e confirmação explícita de vocal stem WAV, calcula SHA-256 para os motores mVocalToolkit/Turbo-Lyrics e preserva modo sombra. Não existe ainda controle equivalente de seleção de instrumental. `LocalAudioFingerprintService.CreateAsync` calcula fingerprints/chroma, não serve para comprovar que um arquivo é instrumental.
- 14G.3D: adicionar adapter de arquivo local explicitamente selecionado pelo usuário para candidato `InstrumentalPlayback`, com confirmação de conteúdo separado (o arquivo contém somente instrumental/sem vocal de referência), identidade de origem `InstrumentalStemFile`, SHA-256 exato, duração extraída de NAudio, estabilidade do arquivo entre leituras, RecordingId novo e não derivado de videoId/player session. A seleção não deve inferir categoria por nome/extensão/metadados.
- UI limitada à área do Assistente IA/Workspace experimental existente, com etiqueta 'candidate / NeedsReview / sem projeção'; não alterar o comportamento dos motores mVocalToolkit/Turbo-Lyrics nem misturar o caminho de vocal stem com instrumental. O arquivo escolhido pelo usuário é o único source de evidência; não capturar WASAPI loopback.
- Antes de criar `PlaybackChromaFrameSequenceFactory` candidate, validar `RecordingSourceProvenance` para `InstrumentalPlayback`, calcular SHA/duração reais e confirmar que o hash permanece igual após extração. Se confirmação do usuário não existir, descriptor inválido ou fonte for mix/unknown, abstain. Não automatizar a seleção/importação nem marcar como gravação de palco real.
- Testes: contrato de adapter com fixture WAV sintética; rejeitar falta de confirmação, fonte SystemPlaybackMix/Unknown, hash divergente, duração inválida, ID vazio, arquivo mudado; confirmar apenas descriptor explicitamente rotulado como stem independente. Testar que nenhum candidate é criado em falha. Todos os fixtures anotados como sintéticos.
- Proteções: não alterar Whisper `LiveAudioTranscriptionService`, `AudioMonitorService`, player, videoId/session, mappers, associator, map builder, scheduler, cues, UI Principal/Equipe fora do Workspace experimental, Holyrics, offline/manual sync ou engine existente. Nada é aplicado à timeline/projeção; CanProject=false.
- Gate: C# lint/cloud/mobile, Windows TimelineTests, build Equipe e 3 artefatos. Não aumentar percentual funcional: o contrato de seleção/hashes é validado estruturalmente e por fixtures, não por benchmark acústico PT-BR nem gravação de palco.
- Workflow utiliza cancel-in-progress=true; um único push de código por gate. Consultar HEAD e ausência de execução ativa antes do envio.

## 09/12/2026 — Pré-registro e correção agrupada 14G.3D + 14G.3E/3F/3G

- CI #3358: cloud-worker-tests SUCCESS; Windows build falhou somente em TimelineTests por erros no teste 14G.3D: variável identity duplicada/definite assignment e ExtractionResult sem SampleRate/FftSize/HopSize. Corrigir teste sem enfraquecer assertions.
- 14G.3E: pipeline candidate-only encadeia confirmação explícita, provenance independente, SHA/duração e PlaybackChromaFrameSequenceFactory; só retorna sequência íntegra NeedsReview.
- 14G.3F: regressões para hash/arquivo alterado e identidade obsoleta, sem emitir sequência em falha.
- 14G.3G: VocalInstrumentalEvidenceGate valida fonte instrumental independente, mapa estrutural, RecordingIds/SHA independentes, sequências e match fornecido via associator existente. Saída NeedsReview/Abstain; CanProject=false; não cria anchors/mapa, não transfere timestamps nem projeta.
- Fixtures sintéticas não comprovam captura instrumental real, precisão acústica PT-BR nem sincronismo ponta-a-ponta; não elevar percentual funcional.
- Fora do escopo: Whisper/WhisperX, WASAPI, AudioMonitor, Player, engines, vocal stem, Principal/Equipe UI, offline/manual sync, scheduler, cues e projeção.
- Após a #3358 terminal, agrupar correção e três lotes em um commit/push e uma CI. Branch exclusiva; main intocada, sem merge.


## 09/12/2026 — Pré-registro 14G.4–14G.6: integração matcher → mapa → gate, somente candidate/shadow

- Pedido do usuário: continuar enviando o máximo de lotes possíveis em sequência, corrigindo falhas comprovadas e sem solicitar comandos intermediários; respeitar CI e não perder execuções por concorrência.
- Baseline: branch `feature/ai-sync-batch-13c-current-session-guard`, HEAD `08c69da50aa8663946381b1772588ebead073f35`; CI #3359 / run 48382556210 COMPLETED/SUCCESS, jobs `cloud-worker-tests` e `build` SUCCESS. Workflow `.github/workflows/windows-build.yml` usa concurrency group por ref com `cancel-in-progress: true`, mas ignora arquivos Markdown via paths-ignore. Nenhuma execução ativa foi encontrada antes deste pré-registro.
- 14G.4: expandir os testes de `InstrumentalPlaybackCandidatePipelineTests` para exercitar um caso positivo completo de duas sequências independentes (RecordingId e SHA distintos), source descriptor `InstrumentalStemFile`, mapa estrutural com âncoras manuais e path válido. Aceite apenas `NeedsReview`, associação candidate-only e `CanProject=false`.
- 14G.5: integrar nos testes a saída real de `ArrangementSubsequenceMatcher.Match` com o gate/associator, usando duas sequências cromáticas sintéticas distintas, padrão conhecido com intro/outro diferentes e timestamps relativos coerentes com o mapa. Confirmar índices de path e identidade da ocorrência; nunca copiar timestamps para cues.
- 14G.6: adicionar regressões integradas fail-closed para path que cruza gap/unmapped segment, match ambíguo/não matched, RecordingId/hash repetido ou divergente, origem loopback/unknown e ocorrência musical incompatível. Preservar abstenção e ausência de projeção.
- Escopo de código: somente `tests/Lyravoxen.TimelineTests/InstrumentalPlaybackCandidatePipelineTests.cs` (já incluído no harness pelo `Program.cs`). Não alterar serviços de produção, contratos, matcher, mapper, engines, Whisper/WhisperX, WASAPI, AudioMonitor, player, scheduler, cues, projeção/Holyrics, UI, layouts Principal/Equipe, controle remoto, offline ou sync manual.
- Comportamento protegido: 14G.3E/F/G candidate-only; `VocalInstrumentalEvidenceGate.CanProject=false`; saída NeedsReview/Abstain; RecordingId/SHA independentes; mapa e âncoras previamente fornecidos; nenhum timestamp/cue é produzido. O novo teste não cria mapa automaticamente nem confere verdade musical aos dados sintéticos.
- Testes/gates: TimelineTests no Windows build, C# static checks, cloud-worker-tests, build Windows e artefatos conforme workflow. Não declarar sincronismo acústico real, captura de palco ou precisão PT-BR com fixtures sintéticas; não elevar score/percentual funcional.
- Dependências: 14G.4 e 14G.5 dependem do gate 14G.3 verde (já validado pela #3359). 14G.6 é regressão do mesmo contrato e pode ser agrupado no mesmo push. Após CI terminal, corrigir somente falhas demonstradas antes de qualquer próximo lote.
- GitHub: trabalhar somente nesta branch de lotes; não alterar `main`, não fazer merge, não alterar branches/layouts Principal/Equipe nesta etapa. Um único push de código para evitar cancelamento de CI.


## 09/12/2026 — Pré-registro 14G.7: vincular proveniência do mapa à fonte instrumental validada

- Auditoria durante a execução #3360: `VocalInstrumentalEvidenceGate.Evaluate` valida `RecordingAudioSourceDescriptor` e `VocalToInstrumentalMapBundle` separadamente, mas não compara `playbackSource.SourceId` com `map.PlaybackRecording.Provenance`. Assim, o gate pode aceitar um descriptor independente que não corresponde à linhagem declarada na identidade de playback do mapa.
- 14G.7 (correção aditiva e fail-closed): exigir igualdade ordinal exata entre o SourceId do descriptor de instrumental e o campo Provenance da gravação Playback do mapa; retornar reason code estável `playback_source_provenance_mismatch` em divergência. Preservar o contrato atual de 14G.3D, no qual a identidade gerada a partir do arquivo selecionado grava o mesmo SourceId em Provenance.
- Testes: caso positivo com SourceId/Provenance iguais; caso negativo com SourceId diferente; confirmar que não há associação/candidate nem projeção no caso divergente. Atualizar os fixtures 14G.4–14G.6 para declarar o mesmo SourceId na identidade de playback e no descriptor.
- Escopo: somente `VocalInstrumentalEvidenceGate.cs` e `InstrumentalPlaybackCandidatePipelineTests.cs`, mais estes documentos. Não alterar o formato do mapa, engines, matcher, associator, captura WASAPI, player, scheduler, cues, projeção, UI/layout, Principal/Equipe, offline ou sync manual.
- Dependência: implementar após a CI #3360 (SHA `fca3da5343a8e86d19b93656cb917358ec775134`) ficar terminal; se falhar, corrigir primeiro a causa comprovada. O pré-registro Markdown é ignorado pelo workflow (`paths-ignore: *.md, **/*.md`) e não altera o código em teste.
- Limite: valida consistência de proveniência entre contratos; não comprova origem física do sinal nem sincronismo acústico real. `CanProject=false` e NeedsReview/Abstain permanecem obrigatórios.


## 09/12/2026 — 14G.4–14G.6 validados: CI #3360 SUCCESS

- Código: `fca3da5343a8e86d19b93656cb917358ec775134`; run #3360 / `48384668511`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` ID `148591758857` SUCCESS (23 passos) e `build` ID `148593128407` SUCCESS (32 passos); nenhum passo falhou.
- Testes adicionados em `InstrumentalPlaybackCandidatePipelineTests.cs`: caso positivo de duas gravações com RecordingIds/SHA distintos e mapa/âncoras; integração do resultado real do `ArrangementSubsequenceMatcher.Match` ao gate; negativos para IDs/hash compartilhados, match ambíguo, gap não mapeado, cruzamento de ocorrência e loopback mix.
- Resultado funcional dos testes: gate retorna apenas `NeedsReview`/candidate e associação de índices; `CanProject=false`; nenhum timestamp é transferido e nenhum cue é produzido. Todos os dados de áudio/chroma deste lote são fixtures sintéticas, não gravações reais.
- Artefatos Equipe do run #3360 (expiram 2027-03-09T19:20:18Z): instalador ID `16326787099` (62,746,456 bytes); portable ID `16325257678` (88,299,977 bytes); Windows x64 ID `16323728872` (88,303,356 bytes). Entrega desta branch é Equipe; não equivale a pacote Principal nem a release/teste físico.
- Auditoria subsequente identificou o próximo hardening pré-registrado em 14G.7: comparar o `SourceId` do descriptor instrumental com `Provenance` da identidade playback no mapa. A CI #3360 não incluiu essa verificação, portanto ela continua pendente.
- Próxima ação: implementar 14G.7 em `VocalInstrumentalEvidenceGate.cs` + teste de divergência, após este registro. Preservar engines, captura, player, layouts, scheduler, cues e projeção; CanProject permanece false.


## 09/12/2026 — Pré-registro 14G.8–14G.9: sequência cromática da referência vocal selecionada e par independente

- Auditoria da UI atual: `MainWindow.AiStudioWorkspace.cs` possui fluxo Turbo-Lyrics com botão `Selecionar vocal stem WAV`, filtro WAV e confirmação explícita de que o arquivo contém voz isolada (vocal stem), não a mixagem completa. Esse caminho calcula SHA-256 do arquivo e mantém resultado em modo sombra. O seletor genérico do mVocalToolkit não será tratado como prova de vocal-only.
- 14G.8: adicionar contrato de origem `VocalReferenceStemFile` e endurecer `RecordingSourceProvenance.Validate` para aceitar VocalReference somente quando a origem for explicitamente vocal stem, rejeitando Unknown, mix de playback e stem instrumental. Criar serviço candidate-only para arquivo vocal local explicitamente selecionado/confirmado, com RecordingId novo, SHA-256 real, duração NAudio, verificação de estabilidade do arquivo e Provenance/SourceId ligados. Criar factory candidate-only de frames cromáticos para identidade VocalReference, com validação de hash/duração/frames, cancelamento e ChromaExtractionProvenance.
- 14G.9: adicionar teste/adapter de par independente vocal→instrumental: duas sequências com roles, RecordingIds, hashes e SourceIds próprios, sem aceitar o mesmo arquivo ou proveniência cruzada. Reusar matcher, map validator, associator e gate existentes; o resultado continua NeedsReview/Abstain, sem produzir cues, timestamps transferidos ou projeção.
- Escopo inicial: contratos e serviços novos + testes TimelineTests. Não alterar a UI existente neste bloco; o fluxo Turbo-Lyrics de seleção/confirmação já existente será apenas referência de proveniência para uma futura integração seletiva. Não alterar mVocalToolkit, Turbo-Lyrics, Whisper/WhisperX, WASAPI, AudioMonitor, player, scheduler, cues, projeção, layout Principal/Equipe, controle remoto, offline ou sync manual.
- Comportamento protegido: engines existentes e seus resultados em sombra; vocal stem selecionado continua sendo input do Turbo-Lyrics; captura WASAPI continua mix e não se torna fonte instrumental; 14G.3–14G.7 permanecem candidate-only; CanProject=false.
- Testes: WAV sintético rotulado; confirmação vocal ausente, Unknown/SystemPlaybackMix/InstrumentalStemFile rejeitados como VocalReference; hash/duração/arquivo alterado rejeitados; sequência vocal com identidade correta; duas gravações com SHA/RecordingId distintos; cross-source provenance rejeitada; cancelamento e frames inválidos. CI Windows TimelineTests + cloud-worker-tests + build/artefatos.
- Limites: nenhum áudio real/PT-BR, letra, separação vocal, alinhamento de palavras, map builder ou sincronismo ponta-a-ponta será alegado como concluído. Não aumentar score/percentual funcional com fixtures sintéticas.
- Dependência: só iniciar código após CI #3361 / SHA `bfddae31f0c67d99dccef6e4028838450dfc05ee` ficar terminal. Se houver falha, corrigir primeiro a causa comprovada; não empilhar push enquanto CI ativa.


## 09/12/2026 — 14G.7 validado: CI #3361 SUCCESS

- Commit: `bfddae31f0c67d99dccef6e4028838450dfc05ee`; run #3361 / `48386157278`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` ID `148597106641` SUCCESS (23 passos) e `build` ID `148598320972` SUCCESS (32 passos); nenhum passo falhou.
- `VocalInstrumentalEvidenceGate` agora compara `map.PlaybackRecording.Provenance` com `playbackSource.SourceId` usando comparação ordinal exata. Divergência retorna `playback_source_provenance_mismatch`; o teste positivo mantém o SourceId igual ao Provenance. O gate continua candidate-only e `CanProject=false`.
- Artefatos Equipe do run #3361 (expiram 2027-03-09T19:27:44Z): Windows x64 ID `16327052851` (88,303,430 bytes); portable ID `16326343302` (88,299,876 bytes); installer ID `16326093733` (62,740,037 bytes).
- Próximo pré-registro: 14G.8–14G.9, já registrado em `7be2a8c559f140454fee5513bca9e720300b6241`. Produzir candidate de referência vocal apenas a partir do vocal stem explicitamente selecionado/confirmado no fluxo Turbo-Lyrics; validar hash/duração/SourceId e criar sequência cromática. Depois exigir os dois descriptors (vocal e playback) e ligar ambas as proveniências ao mapa antes do matcher/associator.
- Limites: não alterar UI nem engine de alinhamento nesta etapa; fixtures sintéticas não provam áudio real, separação vocal, precisão PT-BR ou sincronismo. Nenhum score/percentual funcional será aumentado.


## 09/12/2026 — Pré-registro 14G.10: propagar descriptor instrumental pelo pipeline candidato

- Auditoria de composição 14G.9: `InstrumentalPlaybackCandidatePipeline.Create` já chama `InstrumentalFileCandidateService.Create` e recebe `candidate.Source`, mas seu `Result` descarta o descriptor. Isso obriga consumidores a reconstruir manualmente o descriptor e pode perder o SourceId que deve corresponder ao `PlaybackRecording.Provenance` do mapa.
- 14G.10: adicionar `RecordingAudioSourceDescriptor? Source` ao resultado do pipeline instrumental; em sucesso, devolver exatamente o descriptor produzido pelo serviço de arquivo; em falha, Source=null. Não criar ou reclassificar provenance no pipeline.
- Testes: afirmar que `Result.Source.SourceId == Result.Identity.Provenance`, kind é `InstrumentalStemFile`, valida como InstrumentalPlayback e é o mesmo objeto lógico usado no gate. Atualizar 14G.9 para usar `playbackCandidate.Source`, sem reconstruir descriptor manualmente.
- Escopo: `InstrumentalPlaybackCandidatePipeline.cs` + testes de integração. Sem mudança de UI, Player, WASAPI, Whisper/WhisperX, engines, scheduler, cues, projeção, layouts ou branches Principal/Equipe.
- Dependência: após CI #3362 do commit `af198a6bdf406718d134c9a95ec61c47794904c5` ficar terminal; qualquer falha será corrigida antes de novo push. Este pré-registro Markdown é ignorado pelo workflow.
- Limite: melhora a integridade da passagem de provenance, não comprova áudio real nem sincronismo acústico. Candidate-only e `CanProject=false` permanecem.


## 09/12/2026 — Diagnóstico CI #3362: fixture de ambiguidade sem descriptor vocal

- Commit sob teste: `af198a6bdf406718d134c9a95ec61c47794904c5`; run #3362 / `48388317750`: cloud-worker-tests SUCCESS (23 passos); build falhou em `Test cue timeline`.
- TimelineTests confirmaram PASS em 14G.3C, 14G.3D, 14G.3E/F/G, 14G.4, 14G.5 e parte de 14G.6, incluindo as novas validações de proveniência vocal.
- Falha exata: o caso 14G.6 de match ambíguo chamou `VocalInstrumentalEvidenceGate.Evaluate` sem o sexto argumento `vocalSource`. Como o gate agora exige proveniência para as duas gravações, retornou o bloqueio de source vocal ausente antes de avaliar o estado Ambiguous; a assertion esperava `occurrence_match_not_confident`.
- Diagnóstico: erro isolado de fixture/teste, não evidência de falha no gate. Correção: passar `VocalSource()` válido nesse cenário, mantendo o match Ambiguous e a assertion de abstention. Não remover nem relaxar o requisito de descriptor vocal.
- Os novos testes de extração vocal e par independente 14G.8/14G.9 ainda não foram alcançados porque o harness abortou nessa assertion. Necessário reexecutar toda a CI após a correção.
- Próxima ação: patch isolado no teste 14G.6 e novo push único; aguardar CI terminal antes de 14G.10. Nenhum artefato/release deve ser considerado publicado pelo run falho.


## 09/12/2026 — 14G.8–14G.9 validados: CI #3363 SUCCESS

- Commit: `acd7225670fd999a6bfa196915e715197296c046`; run #3363 / `48389641119`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` ID `148609568742` SUCCESS (23 passos) e `build` ID `148611191844` SUCCESS (32 passos); nenhum passo falhou.
- 14G.8: enum `VocalReferenceStemFile`; provenance para role VocalReference aceita apenas vocal stem explicitamente classificado, rejeita Unknown/SystemPlaybackMix/InstrumentalStemFile; `VocalReferenceFileCandidateService` cria RecordingId, SHA-256, duração NAudio, verifica estabilidade e exige confirmação vocal-only; `VocalReferenceChromaFrameSequenceFactory` valida role, SourceId/Provenance, hash antes/depois, duração, frames e fingerprint do extrator.
- 14G.9: `VocalInstrumentalEvidenceGate` agora exige e vincula descriptors de vocal e playback às proveniências do mapa. Teste pareado usa dois WAVs sintéticos distintos com IDs/hashes distintos, matcher cromático e mapa/âncoras sintéticos; resultado NeedsReview/abstain, sem projeção.
- CI #3362 falhou por fixture ambígua sem `vocalSource`; correção aplicada no commit `acd7225` passando descriptor válido ao caso ambíguo. Gate de produção não foi relaxado. CI #3363 confirmou os testes completos.
- Artefatos Equipe do run #3363 (expiram 2027-03-09T19:45:24Z): installer ID `16327821679` (62,752,436 bytes); portable ID `16328091923` (88,302,611 bytes); Windows x64 ID `16328423318` (88,308,355 bytes).
- Próxima ação 14G.10 (pré-registrada em `b33efb22950616a37ec230238e1084f7274e590d`): propagar exatamente `candidate.Source` no `InstrumentalPlaybackCandidatePipeline.Result`, sem reconstruir descriptor, e atualizar 14G.9 para usar esse valor. Aguardará CI terminal antes de outro lote.
- Limites: o par de áudio é sintético, com mesmo padrão tonal e escala diferente, não uma gravação de palco nem uma validação acústica real. O serviço vocal ainda não foi ligado à UI Turbo-Lyrics; a UI existente não foi modificada. Nenhum percentual funcional foi elevado.


---

## 09/12/2026 — Pré-registro 14G.10 + transição para integração operacional real

- Pedido do usuário nesta retomada: contextualizar a CI #3363, identificar lotes restantes e executar o maior número possível, corrigindo a falha recorrente entre testes estruturais e uso real. A reclamação recorrente é que a implementação aparenta estar desenhada/compilada, mas o fluxo real não entrega a sincronização musical esperada.
- Baseline verificado: branch `feature/ai-sync-batch-13c-current-session-guard`; HEAD `acd7225670fd999a6bfa196915e715197296c046`; CI #3363 / run `48389641119` COMPLETED/SUCCESS. Jobs cloud-worker-tests e build SUCCESS; TimelineTests, build/publicação Windows x64, portable ZIP, installer e verificação dos três artefatos SUCCESS.
- Artefatos existentes somente da variante Equipe: Windows x64 ID `16328423318`; portable ID `16328091923`; installer ID `16327821679`. A existência dos três artefatos comprova empacotamento, não funcionamento acústico real nem artefatos Principal.
- Regra operacional verificada em `.github/workflows/windows-build.yml`: concurrency group `lyravoxen-${{ github.ref }}`, `cancel-in-progress: true`; arquivos Markdown em paths-ignore. Portanto, pré-registros Markdown podem preceder o próximo commit de código sem cancelar CI de código ativa; não enviar novo commit de código durante run ativo.
- 14G.10 continua a próxima correção mínima já pré-registrada: adicionar `RecordingAudioSourceDescriptor? Source` ao resultado de `InstrumentalPlaybackCandidatePipeline`; sucesso retorna exatamente `candidate.Source`, falha Source=null; testes verificam igualdade SourceId/Identity.Provenance, kind e uso direto pelo gate. Não reconstruir proveniência.
- Auditoria da implementação: `InstrumentalPlaybackCandidatePipeline`, `InstrumentalFileCandidateService`, `PlaybackChromaFrameSequenceFactory`, `VocalReferenceFileCandidateService` e `VocalReferenceChromaFrameSequenceFactory` são pipelines de arquivos selecionados pelo usuário. Não capturam playback atual; não localizam uma referência vocal automaticamente.
- `VocalInstrumentalEvidenceGate` permanece estritamente candidate-only: saída NeedsReview/Abstain, propriedade `CanProject => false`; ainda não produz WordCue, timeline transferida ou autorização de projeção. A sequência 14G.3–14G.9 não é integração real no player.
- Tecnologia/UI confirmadas em `MainWindow.AiStudioWorkspace.cs`: Turbo-Lyrics exige stem vocal selecionado; mensagem declara que o checkpoint português é modelo de fala, não treinado em canto; resultado NeedsReview e não altera projeção. WhisperX Forced Alignment executa worker local opt-in e seu próprio contrato também mantém NeedsReview. Não confundir Qwen3 chat smoke com Qwen3-ASR de áudio/canto.
- Próxima sequência proposta, com execução incremental e diffs isolados:
  1. 14G.10 — propagar descriptor instrumental (micro-lote já autorizado e pré-registrado).
  2. 14H.1 — contrato de sessão candidate/shadow que amarra source IDs, videoId/track identity, lyric revision, cancellation token, sequence provenance e status incremental; usar contratos existentes em vez de duplicar sessão.
  3. 14H.2 — producer de playback real a partir da fonte de áudio efetivamente suportada pelo player. Primeiro provar o que o player expõe (arquivo local/arquivo de reprodução/loopback); não rotular mix WASAPI como stem instrumental nem inferir provenance.
  4. 14H.3 — conectar produtores de referência vocal e playback ao matcher e map validator, preservando mapa/âncoras independentes e bloqueando qualquer associação sem evidência.
  5. 14H.4 — construir adapter de saída para WordCue draft/NeedsReview, sem aplicação à biblioteca ou projeção.
  6. 14H.5 — executar processo end-to-end offline com WAVs reais autorizados, métricas e rastreio de IDs; manter status não aprovado até benchmark.
  7. 14I — descoberta automatizada de vocal reference e separação vocal local apenas após auditoria de licença, pesos, integridade e testes de execução CPU.
  8. 14J — integrar adapters reais Qwen3-ASR / CTC music-specific / WhisperX / mVocalToolkit; auditar que cada motor foi realmente iniciado e produziu output, não só que o pacote/manifesto existe.
  9. 14E — corpus PT-BR gospel autorizado, letras exatas e ground truth por dois anotadores independentes + adjudicação; medir cobertura, CER/WER, omissões/extras, início/fim de palavra, mediana/P95, drift, estabilidade, CPU/RAM/latência e abstenção em casos ambíguos.
  10. 14K — somente depois dos gates de corpus/calibração, conexão do WordCue validado ao scheduler/clock de player e Holyrics; teste físico completo em PC/áudio/projeção.
- Plano de testes contra repetição da falha: cada engine deverá ter execution receipt contendo engine/version/model hash, input audio SHA, lyrics revision SHA, invocation start/end, exit status, output SHA, word count, resources e reason code; worker output deve ser consumido por adapter real. Testes de UI/API verificam acionamento do handler; integração verifica processo iniciado; E2E verifica saída real. Build e fixtures não contam como prova de execução.
- Gates independentes: contrato/unit/offline; process smoke com modelo real; E2E com áudio cantado autorizado; benchmark humano; teste físico player/Holyrics. Nenhum gate poderá ser substituído por outro.
- Restrições: não alterar `main`, sem merge, sem trocar branch, engines existentes, prioridades, layouts Principal/Equipe, manual sync, fallback, player, cues ou projeção ativa sem autorização específica e gate. Novos fluxos candidate/shadow são aditivos. Não baixar modelos automaticamente, sem API paga, sem chave/serviço clandestino.
- Progresso oficial permanece 92/100: os 6 pontos acústicos exigem validação real PT-BR e os 2 pontos finais dependem de aceite físico; não creditar fixtures sintéticas ou CI.
- Próximo passo imediato: terminar 14G.10 somente depois do pre-registro desta etapa; não empilhar novos lotes de código se o commit cancelar CI ativa. Continuar análise e preparar independentes em paralelo.


---

## 09/12/2026 — Pré-registro imediato do lote 14G.10

- Pedido do usuário: continuar o máximo de lotes possível e garantir que o recurso chegue à execução real, evitando mais uma repetição de compilar/fixture sem uso real.
- Intenção deste lote: propagar exatamente `candidate.Source` por `InstrumentalPlaybackCandidatePipeline.Result`, sem recriar SourceId ou Provenance.
- Baseline: branch `feature/ai-sync-batch-13c-current-session-guard`, HEAD antes deste registro `8b4b46dd122a34b75993b57b6aa8fd7edb9374c7`; CI #3363 terminal SUCCESS.
- Comportamento protegido: pipeline candidate-only; confirmação instrumental obrigatória; hash/duração/frame sequence; gate de proveniência; NeedsReview/Abstain; CanProject=false; sem timestamps/cues/projeção.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/InstrumentalPlaybackCandidatePipeline.cs`, `tests/Lyravoxen.TimelineTests/InstrumentalPlaybackCandidatePipelineTests.cs` e documentação de continuidade.
- Testes: Source não nulo no sucesso; Source.SourceId == Identity.Provenance; Kind InstrumentalStemFile; gate usa o descriptor diretamente; falha retorna Source=null; todos os testes 14G existentes permanecem intactos.
- Fora do escopo: Player/WASAPI, engines, UI, scheduler, cues, layouts, sync manual/fallback e projeção.
- Este lote só corrige propagação de proveniência. Não declara integração de playback real nem validação acústica.

## 09/12/2026 — Pré-registro 14H.1: binding de sessão incremental candidate/shadow
- Baseline de código: CI #3365 / run 48393011832 COMPLETED/SUCCESS no SHA `99a022310aeaccba8f8d17ed005fd76770227ea7`; jobs `cloud-worker-tests` e `build` SUCCESS. Artefatos Equipe publicados: Windows x64 `16328714571`, portable `16328284636`, installer `16330172883`.
- Auditoria: `AiSyncIncrementalSessionContract.Session` já controla SessionId/PlaybackId/revision/progresso/estado, mas não vincula source IDs vocal/playback, track/video identity, revisão da letra, ID de cancelamento ou provenance da sequência. `AiSyncCandidateStatusAdapter` permanece review-only e `CanProject=false`.
- Intenção: acrescentar binding opcional/versionável à sessão existente, sem quebrar construtores/consumidores atuais; validar explicitamente o binding completo antes de permitir que um resultado candidate seja associado à sessão. O ID de cancelamento será um identificador de geração/cancelamento correlacionável; o `CancellationToken` .NET continua sendo mecanismo runtime e nunca será serializado no contrato.
- Arquivos permitidos: `src/Lyravoxen.Desktop/Services/AiSyncIncrementalSessionContract.cs` e `tests/Lyravoxen.TimelineTests/AiSyncIncrementalSessionContractTests.cs`. Documentação de continuidade. Não tocar em adapter de UI, engines, player, captura, matcher, map validator, scheduler, cues, projeção, XAML, layouts, controle remoto, sync manual ou fallback.
- Comportamento protegido: construtores e transições v1 existentes; progresso medido; cancelamento terminal; status candidate/shadow; `CanProject=false`; nenhuma publicação de cue ou alteração de playback.
- Testes: compatibilidade de sessões legadas; binding completo válido; rejeição de source ID ausente/igual indevidamente, track/video identity vazia, lyric revision ausente, cancellation generation ausente, sequence provenance ausente/divergente; rejeição de binding com SessionId/PlaybackId/revision incompatíveis; sessão cancelada não pode publicar candidate.
- Limite: contrato de identidade/coerência de sessão, não conecta ainda player real nem cria mapa musical. Não é execução real de engine, benchmark ou validação acústica.
- Próxima etapa dependente: 14H.2 auditar produtor de áudio efetivamente exposto pelo player, sem reclassificar loopback como stem instrumental.

## 09/12/2026 — CI #3365 SUCCESS e avanço 14H.1 em validação
- CI #3365 / run 48393011832, SHA 99a022310aeaccba8f8d17ed005fd76770227ea7: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS. Artefatos Equipe: Windows x64 16328714571 (88,308,500 bytes), portable 16328284636 (88,302,669 bytes), installer 16330172883 (62,751,556 bytes). 14G.10 confirmado em CI; a mudança propaga candidate.Source e mantém a proveniência; teste usa WAV sintético. Não prova sincronismo real.
- 14H.1 pré-registrado antes do código. Commit do contrato 2a680437cec106b27724e93bfa83828cf54fad9d; commit de testes addc2f6dcca18eefee4d7b33f0e3a5578c676799.
- A CI #3366 / run 48395863650 (SHA 2a680437cec106b27724e93bfa83828cf54fad9d) foi CANCELLED quando o commit de testes entrou, devido à configuração existente de concorrência. A CI #3367 / run 48395905743 está validando o HEAD com código + testes; não enviar novo código até estado terminal. Isso confirma a necessidade de rever com segurança o fluxo de concorrência antes de habilitar o orquestrador.
- Auditoria do player para 14H.2: YouTube é reproduzido por YouTube IFrame API/WebView2 e reporta videoId/estado/posição, não fornece PCM ao app. AudioMonitorService usa WasapiLoopbackCapture e captura mix do sistema; nunca pode ser classificado como stem instrumental independente. Reprodução offline usa LocalAudioPlayer.Source = new Uri(video.LocalPath) e evento MediaOpened, portanto há caminho local observável com URI, identidade do item e estado de reprodução. Esse arquivo só pode ser aceito como instrumental após confirmação explícita do usuário e verificação de que é exatamente a fonte atualmente carregada.
- Pré-registro 14H.2: serviço isolado para produzir candidato somente do arquivo local efetivamente carregado no LocalAudioPlayer, verificando player ativo, item offline atual, URI/path canônico idêntico, existência/estabilidade/hash e confirmação explícita instrumental-only. YouTube IFrame sem PCM e WASAPI loopback mix devem ser rejeitados com reason codes claros. Reusar InstrumentalPlaybackCandidatePipeline; sem alteração do player, UI, engines, scheduler, cues, projeção ou layouts neste sublote. Testes para fonte local correspondente, URI/path divergente, player inativo, arquivo ausente, confirmação ausente, YouTube/loopback rejeitados, cancelamento e proveniência.
- Critério: 14H.2 só cria candidate NeedsReview; CanProject=false; sem cue/timestamp. A integração no handler real e automação de sessão serão avaliadas em sublote separado após CI e testes. O caminho YouTube continua não oferecendo PCM próprio, limitação documentada.

## 09/12/2026 — Correção comprovada da CI #3367 / 14H.1
- CI #3367 / run 48395905743, SHA addc2f6dcca18eefee4d7b33f0e3a5578c676799: COMPLETED/FAILURE. cloud-worker-tests SUCCESS; build Windows falhou no passo Test cue timeline.
- Log exato: AiSyncIncrementalSessionContractTests.cs linhas 104–165 com erros de sintaxe/member declaration. A causa foi a inserção dos asserts 14H.1 depois do fechamento do método Run, deixando variáveis e chamadas Check no escopo da classe.
- Correção mínima: mover o bloco de asserts para dentro do método Run, sem remover, relaxar ou alterar nenhuma assertion. Commit 55369256f9322872acff5242b27949ea6ef2c632.
- Verificação por leitura do arquivo: bloco bound agora aparece antes do fechamento do método Run; método Check fica após o fechamento correto da execução de testes.
- Nova CI #3368 / run 48396853037, SHA 55369256f9322872acff5242b27949ea6ef2c632, está IN_PROGRESS na última consulta. Aguardar terminal antes de qualquer novo commit de código.
- A falha foi estrutural no arquivo de teste; não há evidência de regressão em engine/player/UI. Não contar 14H.1 concluído até CI #3368 SUCCESS.

## 09/12/2026 — Auditoria preliminar de licenças para 14I/14J (somente pesquisa, sem adoção)
- Qwen3-ASR oficial: repositório QwenLM/Qwen3-ASR declara Apache-2.0; README oficial lista Portuguese (pt) e tipos de áudio Speech, Singing Voice e Songs with BGM. Model card Qwen/Qwen3-ASR-0.6B no Hugging Face declara licença apache-2.0 e arquivo model.safetensors de 1.88 GB. É candidato real para benchmark de transcrição cantada, mas não se presume qualidade PT-BR/gospel nem execução viável em Xeon/i5; 0.6B é pesado para distribuição leve. Nenhum peso foi baixado.
  Fontes: https://github.com/QwenLM/Qwen3-ASR ; https://huggingface.co/Qwen/Qwen3-ASR-0.6B
- Qwen3-ForcedAligner: documentação oficial lista português entre idiomas, mas descreve alinhamento texto-áudio de fala. Não tratar como alinhador musical/canto sem benchmark independente.
- Demucs: código upstream MIT; licenciamento dos pesos é uma questão separada e não está claramente concedido. Não usar nem distribuir pesos Demucs até licença explícita e proveniência suficiente.
  Fontes: https://github.com/facebookresearch/demucs ; https://demucs.net/licensing
- MelBand RoFormer Kim: model card original KimberleyJSN/melbandroformer declara MIT; implementação de referência ZFTurbo/Music-Source-Separation-Training declara MIT. É candidato para separação vocal local; a documentação pública consultada não descreve claramente os dados de treinamento. Manter como candidato condicionado a revisão de proveniência, hash fixo, licença/NOTICE e benchmark CPU. Export ONNX fp16 de terceiros (~464 MB) é orientado a GPU e não deve ser assumido adequado ao Xeon/i5.
  Fontes: https://huggingface.co/KimberleyJSN/melbandroformer ; https://github.com/ZFTurbo/Music-Source-Separation-Training ; https://huggingface.co/audiojs/mel-roformer
- Decisão: não alterar engine ativa, não baixar modelos automaticamente, não adicionar peso ao instalador, não contratar API. Próxima avaliação de 14I deve comparar checkpoint MIT com hash/revisão imutáveis, formato CPU/INT8, RAM/tempo em i5/Xeon, qualidade vocal e integridade de stem; nenhuma escolha vira padrão sem resultados reais.

## 09/12/2026 — 14H.1 validado: CI #3368 SUCCESS
- CI #3368 / run 48396853037, SHA 55369256f9322872acff5242b27949ea6ef2c632: COMPLETED/SUCCESS. Jobs cloud-worker-tests e build SUCCESS; Test cue timeline passou. Artefatos Equipe: Windows x64 16332136566 (88,310,508 bytes), portable 16333201137 (88,304,224 bytes), installer 16331491810 (62,751,938 bytes).
- 14H.1: AiSyncIncrementalSessionContract agora inclui SourceBinding opcional e compatível com sessões legadas; valida fontes vocal/playback independentes, track identity, lyric revision, cancellation generation e proveniências de sequência independentes. CanPublishBoundCandidate exige igualdade exata de todas as identidades e estado não terminal válido; não concede projeção.
- CI #3367 falhou apenas por asserts inseridos fora do método Run; correção estrutural no commit 55369256 e CI #3368 validou a correção. Nenhuma assertion foi removida ou enfraquecida.
- 14H.2 iniciado após preregistro: novo producer candidate-only para a fonte local realmente carregada no player offline, comparando URI do player com LibraryVideo.LocalPath, exigindo reprodução ativa, item offline e confirmação explícita instrumental-only. YouTube IFrame (sem PCM) e WASAPI loopback (mix do sistema) são rejeitados. Nenhuma alteração no player/UI neste sublote.

## 09/12/2026 — 14H.2 implementation enviada para CI #3371
- Código 14H.2: novo serviço CurrentPlaybackInstrumentalCandidateProducer, teste dedicado CurrentPlaybackInstrumentalCandidateProducerTests e registro no harness Program.cs.
- O producer aceita apenas OfflineLocalFilePlayer com playback ativo, item offline, URI file do player apontando exatamente para LibraryVideo.LocalPath, identidade de faixa/revisão de letra e confirmação explícita instrumental-only. Reusa InstrumentalPlaybackCandidatePipeline e exige SourceId == Identity.Provenance. Resultado continua candidate_needs_review e CanProject=false.
- Rejeições explícitas: YouTube IFrame sem PCM, SystemLoopbackMix/WASAPI, transporte desconhecido, player inativo, item não offline, confirmação ausente, caminho divergente/ausente, URI não local e identidade/revisão ausentes. Cancelamento é propagado.
- Commits: serviço 9ff0d938e5204e5bafa55489989790d3f301ebd1; teste 22f0938640ff2e161a8a9f2e87f01cfa88497776; harness b9d773e6bcfdb86b0ae899a24cfdea9a3b127191.
- CI #3369 (run 48398225728) e #3370 (run 48398259039) foram CANCELLED pela configuração concurrency/cancel-in-progress=true ao entrar commits subsequentes. CI #3371 / run 48398278135 está IN_PROGRESS no SHA final b9d773e6bcfdb86b0ae899a24cfdea9a3b127191; esta é a execução que contém serviço + testes + registro. Não enviar novo código até resultado terminal.
- Limite: serviço está isolado e pronto para ser chamado com snapshot real do player; não foi conectado ao handler/UI neste lote. YouTube não fornece PCM pela IFrame API e WASAPI loopback permanece mix do sistema. Não declarar sincronismo real.

## 09/12/2026 — Pré-registro 14H.3: pipeline de evidência vocal→instrumental e mapeamento candidate
- Dependência: 14H.2 deve passar CI #3371 no SHA b9d773e6bcfdb86b0ae899a24cfdea9a3b127191 antes de qualquer commit de código 14H.3.
- Intenção: criar pipeline de composição que consome sessão bound 14H.1, candidate de playback 14H.2, vocal reference candidate existente, duas sequências cromáticas com proveniência e configuração de extração, mapa validado, matcher e alinhamento de canto candidate. Aplicar primeiro VocalInstrumentalEvidenceGate e depois VocalPlaybackWordOnsetMapper.
- SequenceProvenanceId será um identificador composto derivado de RecordingId + AudioSha256 + ChromaExtractionProvenance.Fingerprint, não apenas o fingerprint do extrator: a mesma configuração pode produzir duas gravações independentes e deve manter IDs de sequência distintos.
- Arquivos planejados: serviço novo isolado em Services + teste dedicado + registro no Program.cs. Nenhuma alteração ao mapper existente, matcher, gate, map validator, engines, player, captura, scheduler, cues, projeção, UI/layout ou sync manual/fallback.
- Aceite: session identity exata (track, lyric revision, cancellation generation, source IDs e sequence provenance); fontes/RecordingIds/SHA independentes; mapa e âncoras válidos; matcher Matched; mapper retorna candidate shadow; nenhuma saída publicada ao scheduler; CanProject=false. Rejeitar source/map mismatch, provenance/config mismatch, sessão obsoleta/cancelada, match ambiguous, gap/unmapped segment, path cross-occurrence e alinhamento abstained.
- Testes 14H.3 usarão WAV/chroma sintéticos para contrato e fluxo, explicitamente não serão chamados de validação acústica real. E2E com áudio real autorizado permanece 14H.5 e benchmark 14E.

## 09/12/2026 — Diagnóstico CI #3371 e correção de inclusão no harness
- CI #3371 / run 48398278135, SHA b9d773e6bcfdb86b0ae899a24cfdea9a3b127191: cloud-worker-tests SUCCESS; build falhou em Test cue timeline. Erros CS0246/CS0103 indicaram que CurrentPlaybackInstrumentalCandidateProducer, CurrentPlaybackAudioObservation e CurrentPlaybackAudioTransport não estavam visíveis ao projeto de testes.
- Causa comprovada: TimelineTests.csproj usa lista explícita de Compile Include; arquivos de serviço novos não são incluídos automaticamente. O projeto principal compilou o serviço, mas o harness isolado não o linkou.
- Correção mínima: adicionar somente Compile Include para CurrentPlaybackInstrumentalCandidateProducer.cs em tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj. Commit 372f3fa69085cf02ac1180e802bc9f05ba537237.
- CI #3372 / run 48399281944, SHA 372f3fa69085cf02ac1180e802bc9f05ba537237, IN_PROGRESS na última consulta. Não enviar outro commit de código até terminal.
- Nenhuma assertion foi removida. A falha foi do harness de compilação, não de qualidade do pipeline de áudio.

## 09/12/2026 — 14H.2 validado: CI #3372 SUCCESS
- CI #3372 / run 48399281944, SHA 372f3fa69085cf02ac1180e802bc9f05ba537237: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS; Test cue timeline SUCCESS.
- Artefatos Equipe: Windows x64 16331463255 (88,313,283 bytes); portable 16332412523 (88,307,656 bytes); installer 16333263999 (62,754,355 bytes).
- Producer CurrentPlaybackInstrumentalCandidateProducer validado por testes de contrato: arquivo local offline do player ativo, URI do player idêntica ao LibraryVideo.LocalPath, confirmação instrumental-only, track identity e lyric revision. Rejeita YouTube IFrame (sem PCM), WASAPI loopback mix, player inativo, URI divergente e arquivo ausente. Candidate NeedsReview; CanProject=false.
- Limite mantido: serviço isolado; ainda não conectado ao evento/fluxo UI do player. O teste sintético valida contrato e origem do arquivo, não sincronismo acústico real.
- Próximo lote elegível: 14H.3, pré-registrado acima; integrar gate de proveniência, sessão 14H.1, sequências cromáticas independentes, mapa e mapper em pipeline candidate/shadow, sem scheduler/cues/projeção.

## 09/12/2026 — 14H.3 implementação atômica enviada à CI #3373
- Commit único 26571693ff41ad4dddc481324cccd113ae8742dc inclui serviço VocalInstrumentalCandidateMappingPipeline, testes dedicados e atualização do harness/csproj em um único push, evitando múltiplas execuções canceladas.
- Pipeline valida sessão bound 14H.1, descriptors de origem, fingerprints de extração iguais, IDs de sequência compostos por RecordingId + AudioSha256 + fingerprint, EvidenceGate, mapper de onsets e binding final de sessão. Resultado apenas NeedsReview/candidate-shadow, PublishedToScheduler=false e CanProject=false.
- Testes incluem mapeamento de onsets em fixtures sintéticas, source/map mismatch, track identity divergente, profile mismatch, sessão obsoleta/cancelada, match ambíguo, alinhamento abstained e CancellationToken runtime.
- CI #3373 / run 48400644399, SHA 26571693ff41ad4dddc481324cccd113ae8742dc, IN_PROGRESS na última consulta. Aguardar resultado terminal antes de novo commit de código.

## 09/12/2026 — Pré-registro 14H.4: adapter de onsets para WordCue draft NeedsReview
- Dependência: CI #3373 / 14H.3 precisa ficar terminal SUCCESS.
- Intenção: adaptar resultado candidate-only 14H.3 para um DTO WordCueDraftCandidate que preserve token, onset playback, confiança lexical/acústica, section/occurrence/layer, recording IDs, evidence set e provenance/session revision. EndSeconds será nullable porque o alinhador atual fornece somente onsets; não inventar duração nem preencher fim com onset seguinte sem modelo/ground truth.
- Saída terá RequiresHumanReview=true, CandidateOnly=true, PublishedToScheduler=false, CanProject=false. Não criar/alterar WordCue definitivo, cues persistidos, scheduler, clock, player ou projeção.
- Arquivos previstos: adapter/service novo, testes dedicados e inclusão explícita no TimelineTests.csproj/Program.cs, tudo em um commit atômico.
- Testes: mapping NeedsReview converte todos os onsets sem perder confidence/occurrence; end permanece null; resultado abstained/failed não produz drafts; revisão/track/session mismatch rejeitados; nenhuma publicação.
- Limite: preparação de revisão humana; não é WordCue pronto para scheduler, nem validação acústica real.

## 09/12/2026 — Pré-registro AUTO.1: impedir cancelamento de CI ativa na branch de lotes
- Auditoria observada nas CIs #3366, #3369 e #3370: workflow windows-build.yml usa concurrency group por ref com cancel-in-progress=true; commits sucessivos cancelaram execuções que ainda estavam ativas ou pendentes.
- Intenção: mudar cancel-in-progress para false no workflow da branch autorizada, preservando o group por ref. O orquestrador continuará obrigado a aguardar o run terminal antes do próximo push; não enviará múltiplos commits de código durante a mesma CI. Isso impede cancelamento do run em execução, mas GitHub mantém limite de uma execução pendente por grupo, portanto a fila deve ser serializada.
- Escopo: somente .github/workflows/windows-build.yml e documentação. Não alterar triggers, jobs, steps, paths-ignore, variantes, artefatos, build ou testes.
- Teste: revisar diff; executar CI terminal após mudança; comprovar que push subsequente não cancela o run ativo. Nenhuma mudança em main.
- Pode ser agrupado atomicamente com 14H.4 após CI #3373 terminal, sem cancelar essa execução.

## 09/12/2026 — 14H.3 validado: CI #3373 SUCCESS
- CI #3373 / run 48400644399, SHA 26571693ff41ad4dddc481324cccd113ae8742dc: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS; Test cue timeline SUCCESS.
- Artefatos Equipe: Windows x64 16333701616 (88,314,536 bytes); portable 16334051419 (88,309,289 bytes); installer 16333715709 (62,750,225 bytes).
- Pipeline VocalInstrumentalCandidateMappingPipeline validado: session binding, source descriptors, extraction profile fingerprints, sequence provenance IDs por gravação+hash+perfil, EvidenceGate, occurrence associator e VocalPlaybackWordOnsetMapper. Teste confirma onsets playback candidate-only, sem scheduler/cues/projeção.
- Limites: testes usam frames/map/alignment sintéticos. Não há engine real invocada nem áudio cantado autorizado; não comprova precisão musical PT-BR.
- Próxima etapa 14H.4 (pré-registrada): adaptar onsets para WordCueDraftCandidate com EndSeconds=null e revisão humana obrigatória; não criar WordCue definitivo.
- AUTO.1 (pré-registrado): workflow concurrency cancel-in-progress=false; preservar grupo por ref e serializar pushes após CI terminal. Implementar atomicamente com 14H.4 em um único commit/push.

## 09/12/2026 — 14H.4 + AUTO.1 enviados atomicamente à CI #3374
- Commit único 0de0e60ac7fb88775c515da6c2891d0953307423 inclui WordCueDraftCandidateAdapter, testes dedicados, registro no harness, Compile Include no csproj e mudança de concurrency.
- 14H.4: adapter cria DTO draft NeedsReview preservando token/onset/confiança lexical/acústica/section/occurrence/layer/recording IDs/evidence set/track identity/lyrics revision. EndSeconds permanece null pois alinhador fornece somente onsets. RequiresHumanReview=true, CandidateOnly=true, PublishedToScheduler=false, CanProject=false. Não cria WordCue definitivo.
- AUTO.1: windows-build.yml mantém concurrency group por ref e agora cancel-in-progress=false. O orquestrador deverá aguardar CI terminal antes do próximo push; o limite do GitHub de uma execução pendente por grupo continua documentado.
- CI #3374 / run 48402249946, SHA 0de0e60ac7fb88775c515da6c2891d0953307423, IN_PROGRESS na última consulta. Não enviar novo commit de código até terminal.

## 09/12/2026 — Refinamento da auditoria 14I: candidato CPU quantizado com hash fixo
- Avaliado model card redbaty/ytm-vocal-separator (revisão main observada em 2026-12-09): declara MIT e identifica explicitamente os pesos ALL como conversão sem treinamento de KimberleyJSN/MelBandRoFormer revision ac9b0614ab3cd7f77219e18ba494dfd93956c348, SHA-256 upstream 87201f4d31afb5bc79993230fc49446918425574db48c01c405e44f365c7559e. Código MSST/ZFTurbo também MIT.
- Artefato sep-all-int8.onnx: 236 MB; SHA-256 e9570dac2ae14382c99357a547a6739777a029ad7f2b5f6e6bc22e9b0e7b2580. Modelo usa ONNX Runtime, input stereo 44.1 kHz, janelas de 8 s, passo 4 s/overlap-add. Métrica publicada no card em MUSDB18: CPU INT8 vocals SDR 11.92 dB / accompaniment 15.86 dB (50 previews); não é benchmark PT-BR gospel.
- Limitação crítica explicitada pelo autor: INT8 é exato em CPUs AVX512-VNNI/AVX-VNNI; x86 antigo sem VNNI pode saturar em kernels u8s8, não medido. Portanto não ativar como padrão para Xeon/i5 antigo sem benchmark por CPU/ISA. Comparar com quantização reduce_range ou outro fallback AVX2, validar SNR/SDR, clipping, artefatos, CPU/RAM/latência e stems.
- Decisão 14I: candidato elegível para experimento opcional sob demanda, sem bundle automático, sem download até o usuário acionar e sem distribuição do modelo como padrão. Manter hash, revision e MIT notices pinados. Nenhuma alteração de engine ativa.
- Fonte primária: https://huggingface.co/redbaty/ytm-vocal-separator ; files/size: https://huggingface.co/redbaty/ytm-vocal-separator/tree/main ; SHA256SUMS: https://huggingface.co/redbaty/ytm-vocal-separator/blob/main/SHA256SUMS


## 09/12/2026 — 14J.7 validado por CI; pré-registro 14K.1
- CI #3392 / run 48421093214, SHA `f73e23d53828e33c81f8ebd720dfd46df75fd235`, branch `feature/ai-sync-batch-13c-current-session-guard`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS; no build, `Verify real offline Qwen3 chat inference`, `Test cue timeline`, empacotamento portable, installer e verificação dos três artefatos SUCCESS.
- 14J.7 validado no gate de CI. O SHA f73e23d integra a validação fail-closed de attestation ao caminho de execução do `WhisperXForcedAlignmentClient.AlignAsync`, antes de iniciar o processo Python. Ausência/divergência do manifesto offline, diretório de modelo ou worker bloqueia a execução. Timeout, cancelamento, política offline e estado NeedsReview/shadow-only foram preservados.
- Limite de evidência: o smoke test é Qwen3 Chat offline, não inferência Qwen3-ASR de canto nem alinhamento acústico real. A CI confirma compilação/testes presentes e integração compilável; permanece desejável um teste direto dedicado do caminho de integração, se o harness puder isolar o cliente sem puxar dependências não relacionadas. Nenhuma gravação cantada real foi validada.
- Pedido do usuário: continuar os lotes. Pré-registro do próximo lote autorizado: **14K.1 — endurecimento do manifesto de corpus autorizado e governança do benchmark PT-BR**.
- Baseline inspecionado: `AuthorizedCorpusManifest.Validate` já exige licença verificada, consentimento verificado, uso permitido, metadados de áudio, proveniência de ground truth revisada por humano e consistência de linhagem/hash; `EvaluationHoldoutPlanner` já agrupa gravações relacionadas por RecordingGroupId, CompositionId, ArrangementFamilyId e derivação antes de particionar. As suites `AuthorizedCorpusManifestTests` e `EvaluationHoldoutPlannerTests` já estão registradas no `Program.cs` e os serviços já estão incluídos no csproj do harness.
- Risco concreto para auditoria 14K.1: os tipos C# são declarados non-nullable, mas payloads desserializados/adversariais podem fornecer null em campos obrigatórios; há dereferências como `a.Sha256.Length` e uso de `a.SourceUri` sem validação explícita prévia. Inspecionar todos os campos aninhados e produzir reason codes estáveis, sem exceções inesperadas nem aceitação permissiva.
- Intenção: endurecer validação fail-closed de manifesto e ampliar testes negativos para campos null/vazios/malformados, anotações, lista de usos e metadados; confirmar que consentimento/licença/uso específico continuam obrigatórios. Preservar o formato schema v1 e compatibilidade de manifests válidos existentes, salvo necessidade documentada e versionada.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/AuthorizedCorpusManifest.cs`; `tests/Lyravoxen.TimelineTests/AuthorizedCorpusManifestTests.cs`; somente se necessário, `Program.cs` e `Lyravoxen.TimelineTests.csproj` (ambos já registram/compilam a suíte/serviço, portanto evitar diff sem necessidade); `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/SYNC_INTELLIGENCE_REQUIREMENTS_AND_LOTOS_2026-12-09.md`.
- Comportamentos protegidos: não alterar WhisperX/Qwen3-ASR/MFA, seleção/prioridade de engines, workers/modelos/runtime, player, scheduler, WordCue/cues, projeção/Holyrics, sincronismo manual, fallback, UI/XAML, controle remoto, geometrias Principal/Equipe, Android/APK/DeX, outras branches, `main` ou merges. Nenhum áudio, letra protegida ou dado pessoal será incluído no repositório; manifesto mantém somente metadados e referências de autorização.
- Testes planejados: cada campo obrigatório nulo/ausente; asset/annotation/permitted-use null; SHA/source URI/rights holder/license/consent inválidos; duração/sample rate inválidos; ground truth sem revisão; hash duplicado com linhagem conflitante; manifesto válido aceito. Testar que entradas inválidas retornam reason code e nunca NullReferenceException. Rodar TimelineTests e gates completos da CI no SHA exato.
- Aceite: cloud-worker-tests, build Windows e Test cue timeline SUCCESS; revisar diff e confirmar que apenas serviço de manifesto/testes/documentação foram tocados. Fixtures sintéticas provam somente validação de contrato, não direitos reais, qualidade acústica ou precisão musical.
- Dependência seguinte: 14K.2 — protocolo/relatório de avaliação com mediana, P95, máximo, drift, cobertura, omissões e extras — somente após 14K.1 CI verde. Execução acústica real exige gravações cantadas PT-BR autorizadas, letras exatas e ground truth temporal independente; sem isso, métricas reais ficam NÃO MEDIDAS.
- Score funcional/acústico oficial permanece **92/100**. CI #3392 não concede pontos de precisão acústica. Não tocar `main`, não fazer merge e não iniciar 14K.1 antes deste pré-registro estar commitado.


## 09/12/2026 — 14K.1 concluído no gate CI; pré-registro 14K.2
- CI #3393 / run 48422853577, SHA `842c7b3bc61b091ed45c7194062f6dfe3ff3d5e3`, branch `feature/ai-sync-batch-13c-current-session-guard`: COMPLETED / SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS.
- 14K.1 implementado em `AuthorizedCorpusManifest.cs` e `AuthorizedCorpusManifestTests.cs`: validação fail-closed de uso requerido, SHA-256 e URI nulos/vazios, titular/licença/consentimento ausentes, listas de uso nulas/vazias/com elementos nulos, asset nulo e anotador nulo. Testes preservam reason codes e verificam que os casos adversariais não causam NullReferenceException.
- Resultado validado por CI para o SHA exato. O teste verifica robustez do contrato de autorização; não comprova direitos legais reais, autorização de gravações específicas nem precisão acústica.
- Pré-registro do próximo lote autorizado: **14K.2 — contrato de avaliação acústica auditável e agregação de métricas**.
- Intenção: inspecionar o contrato de benchmark existente e acrescentar uma camada determinística de avaliação/relato para erro temporal, mediana, P95, máximo, drift, cobertura, omissões e palavras extras; separar medições reais de resultados ausentes; exigir proveniência de áudio, engine/modelo, parâmetros, versão de alinhador e ground truth humano independente; rejeitar resultados sem amostra válida ou com valores não finitos/negativos. Não produzir métricas inventadas nem considerar fixtures sintéticas como desempenho musical real.
- Arquivos inicialmente planejados após inspeção do contrato: `src/Lyravoxen.Desktop/Services/SingingAlignmentBenchmarkContract.cs`, `tests/Lyravoxen.TimelineTests/SingingAlignmentBenchmarkContractTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs` (somente se necessário; evitar mudança se a suíte já estiver registrada), `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj` (somente se novo serviço exigir inclusão), e os três documentos de continuidade/roteiro. Ajustar lista de arquivos após inspeção e registrar antes do código.
- Critério: métricas agregadas matematicamente corretas e determinísticas; distinguir erro absoluto de drift/deriva; cobertura calculada sobre denominador explícito; omissões/extras contados por referência independente; sem dados de áudio/letras protegidos no repo. Casos sem ground truth autorizado ou sem observações suficientes retornam status NÃO MEDIDO/INSUFICIENTE, nunca zero.
- Testes: vazio, valores nulos/não finitos/negativos, amostra única, percentil P95, máximo, drift acumulado, denominador zero, contagens de omissões/extras, provenance incompleta e consistência de fingerprint; executar suíte timeline e CI Windows.
- Limites: não alterar workers WhisperX/Qwen3-ASR/MFA, engines, seleção/prioridade, player, scheduler, WordCue, projeção/Holyrics, sincronismo manual, fallback, UI/XAML, layouts Principal/Equipe, controle remoto, Android/APK/DeX, outras branches, `main` ou merges. Nenhuma gravação ou letra protegida será incluída.
- Dependência: 14K.1 está verde (#3393), portanto 14K.2 pode iniciar após este pré-registro. A avaliação com dados reais continua dependente de gravações cantadas PT-BR autorizadas e ground truth temporal independente; até lá, resultados reais permanecem NÃO MEDIDOS.
- Score oficial permanece **92/100**. CI verde não concede pontos de precisão acústica.


## 09/12/2026 — 14K.2 implementação inicial enviada; CI pendente
- 14K.1 confirmado: CI #3393 / run 48422853577, SHA `842c7b3bc61b091ed45c7194062f6dfe3ff3d5e3`: COMPLETED / SUCCESS (`cloud-worker-tests`, `build`).
- 14K.2 implementação inicial: commit `85b0387bbd00d37fc2220bd2ecc1791dc75e37d9`; teste adicional commit `509c6cd44b1d82d5cf4b19849c3db6ffd5615710`. Arquivos: `SingingAlignmentBenchmarkContract.cs` e `SingingAlignmentBenchmarkContractTests.cs`.
- Métrica nova `EndToEndDriftSeconds`: diferença entre o offset temporal assinado do último e do primeiro par lexicalmente alinhado. Offset assinado é candidato menos ground truth; drift fica nulo com menos de duas correspondências e quando não há alinhamento mensurável. Não confundir esta métrica endpoint com ajuste de regressão temporal completo.
- Testes cobrem drift conhecido de 0,02 s e ausência de drift calculável com uma única correspondência; mantidas mediana, P95, máximo, cobertura, omissões e extras existentes. Os dados de teste são fixtures sintéticas e não medem qualidade musical real.
- CI observada: #3394 / run 48424462222 para SHA `85b0387...` em andamento; #3395 / run 48424508630 para SHA `509c6cd...` pendente no momento do registro. Não declarar 14K.2 validado até o run do SHA final `509c6cd...` terminar verde.
- Limitação remanescente conhecida do contrato legado: pareamento de tokens por índice, não alinhamento dinâmico de sequências; métricas atuais são úteis para o contrato de avaliação simples, mas não devem ser tratadas como benchmark definitivo com inserções/deleções intercaladas. Avaliar evolução separada depois do gate, sem alterar engine de produção neste lote.
- Score oficial permanece **92/100**; nenhuma medição acústica real autorizada foi fornecida nesta etapa.


## 09/12/2026 — 14K.2 validado por CI; pré-registro 14K.2B
- CI #3395 / run 48424508630, SHA `509c6cd44b1d82d5cf4b19849c3db6ffd5615710`: COMPLETED / SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS. No build passaram `Verify real offline Qwen3 chat inference`, `Test cue timeline`, empacotamento portable, installer e verificação dos três artefatos.
- CI #3394 / run 48424462222, SHA `85b0387bbd00d37fc2220bd2ecc1791dc75e37d9`: COMPLETED / SUCCESS; jobs `cloud-worker-tests` e `build` SUCCESS. A execução do SHA final #3395 é o gate prioritário e está verde.
- 14K.2 validado no gate de integração para o SHA final. A métrica `EndToEndDriftSeconds` mede a diferença entre o offset assinado do último e do primeiro token alinhado; ela não é regressão linear nem avaliação acústica completa. Fixtures sintéticas validam o contrato matemático, não desempenho de canto.
- Limitação remanescente confirmada no código: `Evaluate` pareia tokens por índice. Inserções/deleções antes de uma palavra correta deslocam o restante da sequência e podem produzir contagens/erros inadequados. Não usar esse pareamento legado como benchmark definitivo de canto.
- **Pré-registro 14K.2B — alinhamento sequencial auditável para avaliação (candidate/evaluation-only).** Intenção: substituir somente o pareamento por índice dentro do contrato de benchmark por alinhamento global determinístico de sequências de tokens normalizados, com custos explícitos de match exato, omissão e extra; divergência lexical não pode ser contada como onset correto. Preservar tokens repetidos, acentos PT-BR, ordem temporal e resultado determinístico. Calcular mediana/P95/máximo/drift somente sobre pares exatos alinhados; contagens de omissões/extras devem refletir inserções/deleções intercaladas sem deslocar toda a sequência.
- Arquivos planejados: `src/Lyravoxen.Desktop/Services/SingingAlignmentBenchmarkContract.cs`; `tests/Lyravoxen.TimelineTests/SingingAlignmentBenchmarkContractTests.cs`; e os três documentos de continuidade/roteiro. `Program.cs` e `Lyravoxen.TimelineTests.csproj` só se a inspeção provar necessidade; as suites/serviços já estão registrados.
- Algoritmo proposto para este lote: programação dinâmica de alinhamento global por edição, match exato normalizado com custo 0, omissão e extra com custo 1 cada; substituição lexical terá custo equivalente a omissão+extra (2), sem pareamento temporal falso. Desempate estável e documentado para repetições; sem correspondência aproximada/fuzzy nem inferência de palavras ausentes. Complexidade O(n*m); impor limite explícito de tamanho ou fallback seguro para impedir consumo excessivo de memória/CPU, com status insuficiente em entradas acima do limite, sem truncar silenciosamente.
- Testes planejados: inserção no início/meio/fim; omissão no início/meio/fim; inserção e omissão intercaladas; substituição; refrão com tokens repetidos; caixa e acentos PT-BR; timestamps monotônicos; sequência vazia; limites de tamanho; métricas calculadas apenas sobre matches exatos; determinismo em chamadas repetidas. Manter os testes existentes de mediana, P95, máximo, cobertura e drift, atualizando expectativas apenas quando a semântica correta de alinhamento sequencial exigir.
- Comportamentos protegidos: nenhuma mudança em engines/seleção/prioridade, WhisperX, Qwen3-ASR, MFA, workers/modelos/runtime, player, scheduler, WordCue/cues, projeção/Holyrics, sincronismo manual, fallback, UI/XAML, layouts Principal/Equipe, controle remoto, Android/APK/DeX, outras branches, `main` ou merges. Mudança exclusivamente no benchmark de avaliação, sem ligação ao caminho de produção e sem publicação de cues.
- Gate: revisão do diff; TimelineTests; CI completa no SHA exato com `cloud-worker-tests`, `build` e `Test cue timeline` SUCCESS. Se o workflow cancelar execuções anteriores, aguardar terminal antes de novo push. Não enfraquecer assertions.
- Limite de evidência: 14K.2B é avaliação estrutural com fixtures. Áudio cantado PT-BR autorizado, letras exatas e ground truth temporal independente continuam necessários para resultados acústicos reais. Até então: NÃO MEDIDO. Score oficial permanece **92/100**.
- Próxima dependência após 14K.2B: preparar execução auditável com corpus real autorizado e ground truth independente; se não houver gravações autorizadas anexadas/identificadas, registrar a falta e não fabricar medições.


## 09/12/2026 — 14K.2B implementação enviada; CI em fila
- Pré-registro 14K.2B foi commitado nos três documentos antes da implementação: RETOMADA `c17642af851b337aa6017f8759173a8a2c74cdb3`, MEMORIA `7aec7be96e5e44283c176ba16bece81f768c9bbc`, roteiro `564acc413186fd1e7a89769bc39bf75b6619fcdd`.
- Implementação atômica de código/testes: commit `12fbbaaea43d891ad09eb54d07f378301e7260f9` (14K.2B). Arquivos alterados exclusivamente: `src/Lyravoxen.Desktop/Services/SingingAlignmentBenchmarkContract.cs` e `tests/Lyravoxen.TimelineTests/SingingAlignmentBenchmarkContractTests.cs`. Revisão da comparação confirma exatamente esses dois arquivos, sem UI, engines, workers ou fluxos de produção.
- O contrato agora faz alinhamento global por programação dinâmica, com match lexical exato, omissão/extra unitários e substituição equivalente a omissão+extra; tokens são normalizados por caixa/Unicode sem remover acentos. Desempate determinístico favorece consumir o token esperado primeiro; métricas temporais são calculadas somente sobre pares exatos. Limite de 4.000.000 células; acima dele retorna EvaluationStatus `insufficient` e reason `sequence_alignment_limit_exceeded`, sem truncar silenciosamente.
- Testes adicionados: inserções no início/meio/fim; omissão interna; substituição; refrão com palavras repetidas e determinismo; limite de tamanho; mediana/cobertura/omissões/extras sobre os pares exatos. O projeto de testes já usa ImplicitUsings e já inclui o serviço explicitamente no csproj; nenhum ajuste de harness foi necessário.
- Commit de gatilho da CI: `34724bc14fd1496a66ac8c27315f46c0d55629f1` (comentário de rastreio no teste, sem alteração de lógica). CI #3396 / run 48427979308, SHA do commit de implementação `12fbbaaea43d891ad09eb54d07f378301e7260f9`: IN_PROGRESS no job cloud-worker-tests na última consulta. CI #3397 / run 48428008954, SHA final `34724bc14fd1496a66ac8c27315f46c0d55629f1`: PENDING, aguardando a fila.
- Workflow verificado: `cancel-in-progress: false`; portanto #3396 não foi cancelada e #3397 aguarda. Não enviar outro commit de código até a execução final terminar. Se #3396 falhar, ler logs; #3397 valida o SHA final com o mesmo conteúdo funcional mais o comentário de rastreio.
- Status 14K.2B: IMPLEMENTADO / CI PENDENTE; não declarar concluído. Nenhuma métrica acústica real foi medida. Score oficial permanece **92/100**.


## 09/12/2026 — Pré-registro 14K.3: protocolo E2E candidate-only e recibo de execução real

- Contexto: CI #3397 / run 48428008954, commit `34724bc14fd1496a66ac8c27315f46c0d55629f1`, branch `feature/ai-sync-batch-13c-current-session-guard`: COMPLETED/SUCCESS. Jobs `cloud-worker-tests` e `build` SUCCESS. Três artefatos Equipe publicados (Windows x64, portable, installer). Isso valida integração/contratos, não sincronismo acústico real.
- Auditoria do HEAD: `WhisperXForcedAlignmentClient.AlignAsync` inicia processo local, valida attestation de worker/modelo e retorna alinhamento; `VocalReferenceFileCandidateService`, `VocalReferenceChromaFrameSequenceFactory`, `CurrentPlaybackInstrumentalCandidateProducer`, `VocalInstrumentalCandidateMappingPipeline` e `WordCueDraftCandidateAdapter` existem. O pipeline e o adapter terminam em `NeedsReview`, `CandidateOnly=true`, `PublishedToScheduler=false`, `CanProject=false`.
- Lacuna: os serviços estão separados; não há evidência nesta auditoria de orquestrador E2E que receba duas fontes independentes, invoque o alinhador configurado, conecte o playback atual, propague um recibo de execução e gere relatório benchmark com IDs/hashes do mesmo ensaio. A CI #3397 não executa essa cadeia contra música cantada.
- Intenção 14K.3: criar um orquestrador de avaliação offline/candidate-only e recibo imutável por execução. O fluxo deve exigir seleção explícita de WAV vocal-only e WAV instrumental-only independentes; confirmar uso autorizado; verificar SHA-256, tamanho, duração e estabilidade antes/depois; extrair cromas temporais de ambas as fontes sob o mesmo perfil; invocar alinhador local explicitamente configurado para a referência vocal com letra PT-BR fornecida; validar saída/engine/model/runtime/attestation; executar associação/mapeamento apenas quando mapa de ocorrências aprovado e proveniência forem válidos; chamar benchmark 14K.2B somente com ground truth humano independente. Se qualquer pré-requisito faltar, retornar `NotMeasured`/reason code, sem zero artificial, sem publicar cues.
- Recibo mínimo: RunId, timestamp UTC, recording IDs/roles, hashes SHA-256, duração/sample rate, lyrics revision/hash, engine/model ID+revision+hash, runtime e worker hash, extraction profile fingerprint, versões dos serviços, início/fim/exit code, cancelamento/timeout, word counts, status/abstention/reason code, hash do resultado e referência ao manifest/ground-truth. Não incluir áudio, letras protegidas ou dados pessoais no GitHub; salvar recibo local/exportável sem conteúdo de mídia.
- Arquivos planejados após inspeção: serviço novo `SingingAlignmentEvaluationOrchestrator.cs`; DTO `SingingAlignmentExecutionReceipt.cs` (ou nomes equivalentes, sem sobreposição); suíte dedicada; inclusão explícita no `Lyravoxen.TimelineTests.csproj` e `Program.cs` apenas quando necessária; documentação RETOMADA/MEMORIA/roteiro. Verificar tipos exatos antes de editar.
- Testes: sucesso da cadeia com adapters controlados por injeção; ausência de áudio autorizado; vocal/playback ausente ou mesmo hash; WAV adulterado durante leitura; perfil/attestation ausente; runtime não configurado; saída WhisperX inválida; ground truth ausente; mapa ausente/ambíguo; sessão obsoleta/cancelada; candidate permanece NeedsReview e não projetável; recibo determinístico quanto a provenance e completo quanto aos estágios executados. Fixtures continuam sendo apenas teste do contrato do orquestrador.
- Proteções: sem alterar engine/prioridade/worker/runtime já ativo, player, UI, scheduler, WordCue definitivo, cues persistidos, projeção/Holyrics, sync manual/fallback, layout Principal/Equipe, controles remotos, Dark/Light, Android/APK/DeX, branches `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`, `main` ou merges. Branch de trabalho permanece a atual autorizada.
- Gate: registrar este pré-registro antes do código; revisar allowlist/diff; TimelineTests; CI completa no SHA final (cloud-worker-tests, build, Test cue timeline e artefatos Equipe). Respeitar concurrency `cancel-in-progress: false` e não empilhar commit enquanto CI obrigatória estiver ativa.
- Entrada no teste acústico real: precisa de pelo menos uma gravação vocal PT-BR autorizada, sua letra/revisão exata e ground truth de onset por anotadores humanos independentes, além de um playback instrumental correspondente, independente e autorizado, mais mapa vocal→instrumental da mesma versão/arranjo. Sem esses insumos, a execução real fica bloqueada e as métricas permanecem NÃO MEDIDAS.
- Próximo marco após 14K.3: 14K.4 teste process/E2E com arquivos de áudio autorizados fora do GitHub e geração de recibo; em seguida 14E benchmark multi-gravação/holdout humano. Teste físico de player/projeção permanece bloqueado até gate acústico e autorização própria.
- Score funcional/acústico oficial permanece 92/100 até medição auditável; não alterar percentual com CI sintética.


## 09/12/2026 — 14K.3 auditoria refinada: lacunas do E2E/harness

- CI #3397 (#48428008954) foi confirmada COMPLETED/SUCCESS em cloud-worker-tests e build, com três artefatos Equipe. Commit final do gate: 34724bc14fd1496a66ac8c27315f46c0d55629f1.
- A leitura do harness atual mostra que Program.cs já invoca os testes 14H.2, 14H.3, 14H.4, 14I.1/14I.2, e o csproj inclui explicitamente os serviços 14G–14H.4. Porém não inclui WhisperXForcedAlignmentClient.cs nem invoca testes de integração de execução de processo do alinhador. O receipt ainda não existe nos contratos consultados.
- Ajuste do escopo 14K.3: implementar recibo de execução independente + orquestrador com dependências injetáveis e fluxo determinístico candidate/evaluation-only. O orquestrador não tentará fabricar sessão/mapa nem inferir confirmação instrumental; receberá contratos previamente validados e delegará a execução local a um adapter. O adapter real WhisperX só será chamado se configuração local estiver explicitamente habilitada e attestation passar.
- Registrar no receipt hashes e IDs de origem, versão/revisão/hash do modelo, versão do worker/runtime, fingerprint de chroma, lyric revision/hash, tempos de execução, status/abstenção/reason e hash da saída. Redação do receipt não pode guardar texto da letra nem caminhos locais absolutos; somente hashes/IDs opacos e metadados necessários.
- Harness: adicionar testes dedicados e links de Compile Include necessários somente após verificar dependências de compilação. Testes com fake adapters provam orquestração e fail-closed, não provam que o processo WhisperX real é executado.
- Fora do escopo: alterar engine WhisperX, setup/model files, player, interface de seleção, worker Python, scheduler, WordCue definitivo, projeção/Holyrics, sync manual/fallback, layouts, Android/APK, branches Principal/Equipe, main e merges.
- Próxima ação: criar serviço de receipt + orquestrador isolado, testes de ausência de recursos/entrada e invariantes candidate-only, incluir no harness e enviar um único commit de código após esse pre-registro documental.

## 09/12/2026 — 14K.3 bloqueado por ausência de pré-requisitos de execução verificáveis

- Auditoria final do harness e contratos: TimelineTests chama serviços 14H.2/14H.3/14H.4, manifesto 14I e holdout 14I, mas não inclui WhisperXForcedAlignmentClient no csproj e não possui teste de execução real do processo alinhador. O serviço WordCue draft e pipeline candidate mapping existem; ambos permanecem shadow/candidate-only e não publicados.
- O workflow windows-build.yml executa OfflineTests + TimelineTests + build Windows, e publica três artefatos por variante. Não executa corpus acústico PT-BR nem teste E2E com WAV de usuário.
- 14K.3 não será implementado às cegas em adapter especulativo: faltam fontes reais autorizadas/identificadas, ground truth independente e manifesto concreto. O orquestrador não pode criar mapa musical verdadeiro nem inferir que um WAV é vocal/instrumental por declaração automatizada. Esses elementos são pré-requisitos do teste acústico, não algo que fixtures provem como real.
- Próximo passo útil no código: 14K.3A contrato de pacote de execução/reporte fail-closed com validação de insumos e recibo sem conteúdo de áudio/letra, somente se for possível validar sem introduzir integrações fictícias. Alternativamente avançar 14K.4 quando os arquivos autorizados existirem. Estado acústico permanece NÃO MEDIDO.
- CI #3397 concluída em SUCCESS; não existe uma CI de implementação 14K.3 ativa neste checkpoint.
- Pendências para destravar áudio real: (1) WAV vocal isolado autorizado; (2) WAV instrumental correspondente, independente e autorizado; (3) letra exata e revisão/hash; (4) autorização/manifesto de ambos para synchronization-evaluation; (5) anotação humana independente de onsets, idealmente dois anotadores e adjudicação; (6) mapa de âncoras vocal-instrumental aprovado para o mesmo arranjo/ocorrência; (7) runtime local WhisperX/modelo/worker atestado e habilitado, ou outro engine aprovado; (8) ambiente de playback alvo para teste físico após o benchmark.
- Quando 1–7 estiverem disponíveis, executar teste controlado candidate-only e guardar recibo/hashes/medidas localmente. Só depois analisar limites e autorizar teste físico de projeção. Preservar main, sem merge, Android/APK/DeX, layouts Principal/Equipe, player ativo, scheduler, WordCue definitivo e projeção nesta etapa.
## 09/12/2026 — Avanço 14K.3A e pré-registro da sequência

- Criado docs/14K3A_EXECUTION_PACKAGE_AND_RECEIPT_CONTRACT.md (commit 3b8f52b9c9aae8571022bac73f228b1a15e72eca). Define pacote mínimo de avaliação, receipt v1, status fail-closed, privacidade, testes negativos, proteções e critérios de saída.
- Próximos lotes pré-registrados em ordem: 14K.3A-1 DTO imutável de receipt + validação; 14K.3A-2 orquestrador por dependências injetadas; 14K.3A-3 testes determinísticos fail-closed; 14K.3A-4 wiring do harness e CI; 14K.4 execução real local com par vocal/instrumental autorizado, letra exata, mapa aprovado, ground truth independente e attestation local.
- Dependência externa do 14K.4: arquivos e evidências autorizados. Sem eles, não afirmar acurácia acústica nem avançar para teste físico de projeção.
- Todos os lotes continuam na branch atual autorizada; um lote de código por vez, respeitando CI serial, cancel-in-progress=false e revisão de diff. Sem main, merge, Android/APK/DeX, layouts Principal/Equipe, player/scheduler/WordCue/projeção ou branches protegidas.
- Estado: 14K.2B CI #3397 SUCCESS; 14K.3A contrato documental concluído; implementação 14K.3A-1 ainda pendente. Métricas acústicas: NÃO MEDIDAS.
## 09/12/2026 — 14K.3A-1 implementado e CI enfileirada

- Commit de código: 230b73a6cf7a13035171a84e7d47c9f571aae475 — adiciona SingingAlignmentExecutionReceipt v1, metadados de duas fontes independentes, hash/identidade de letra/modelo/worker/attestation/perfil, estágios, estados fail-closed, métricas anuláveis e invariantes CandidateOnly=true/PublishedToScheduler=false/CanProject=false.
- Testes adicionados ao TimelineTests: NotMeasured preserva métricas null; rejeita métricas fabricadas em NotMeasured, fonte repetida, cronologia inválida e hash inválido; verifica que o receipt nunca libera scheduler/projeção. csproj e Program.cs atualizados explicitamente.
- CI push associada: run 48431151988, status QUEUED no momento do registro. Ainda não é sucesso até os jobs terminarem.
- 14K.3A-1 está implementado aguardando CI; 14K.3A-2 próximo: orquestrador candidate-only por interfaces injetáveis, com verificação de integridade de arquivos antes/depois, validação de sessão/mapa/manifesto e runner local opt-in, sem integrar player nem publicar cues.
- Sequência pré-registrada: 14K.3A-2 orquestração; 14K.3A-3 testes de abstention/cancelamento/arquivo alterado/attestation ausente/mapa inválido; 14K.3A-4 harness e CI; 14K.4 áudio real autorizado + ground truth independente.
- Não empilhar alterações de código enquanto a CI obrigatória estiver ativa. Se falhar, corrigir primeiro. Métricas acústicas continuam NÃO MEDIDAS; não inferir acurácia de teste de contrato.

## 09/12/2026 — 14K.3A-2 implementado; CI #3400 pendente

- 14K.3A-1 CI #3398 / run 48431151988: COMPLETED/SUCCESS. Jobs cloud-worker-tests e build passaram; três artefatos Equipe publicados. Isso valida a CI/compilação, não sincronização acústica real.
- 14K.3A-2 código criado em `src/Lyravoxen.Desktop/Services/SingingAlignmentEvaluationOrchestrator.cs`. Commits: implementação inicial `24201f979e00f10039dc20c27027b794a43839c0`; correção de binding `a25b2e98e11b4025dad4528f27596f468d42baa0`.
- O orquestrador usa dependências injetadas para verificação de integridade WAV, runner local opt-in e avaliação de mapeamento. Faz preflight fail-closed de sessão vinculada, manifesto autorizado, par vocal/instrumental independente, URI local, mapa estrutural, revisão/hash da letra e perfil chroma; verifica hashes/metadados antes e depois do processamento; valida proveniência do runner e do candidato; emite receipt somente candidate-only, sem mídia/letra/caminhos absolutos.
- Ajuste importante: IDs dos assets no manifesto são recebidos separadamente dos SourceIds da sessão; não se presume que sejam a mesma identidade. PlaybackId também é validado separadamente do TrackIdentity.
- O runner real continua dependência explícita injetada e deve permanecer desabilitado/abster-se sem configuração e attestation válidas. Não foi criado adaptador fictício nem alegado alinhamento acústico real. Mapeamento também é injetado e não cria âncoras.
- CI do commit final `a25b2e98e11b4025dad4528f27596f468d42baa0`: run `48432424789`, Windows build #3400, status PENDING no momento do registro. Aguardar resultado antes de outro commit de código.
- Próximo lote pré-registrado: 14K.3A-3 — testes determinísticos de abstention, cancelamento, mutação de arquivo, manifesto/URI/hash divergente, mapa inválido, runner desabilitado/attestation ausente e invariantes candidate-only. Depois 14K.3A-4 fará wiring explícito do harness e validação CI completa.
- Métricas acústicas continuam **NÃO MEDIDAS**. Nenhum resultado de fixture, build ou adapter simulado será tratado como sincronização funcional.
- Proteções mantidas: branch `feature/ai-sync-batch-13c-current-session-guard`; sem main, merge, Android/APK/DeX, Principal/Equipe UI, player, scheduler, WordCue definitivo ou projeção/Holyrics.


## 09/12/2026 — diagnóstico CI #3400 e correção de compilação

- CI #3400 / run 48432424789, commit a25b2e98e11b4025dad4528f27596f468d42baa0: cloud-worker-tests SUCCESS; job build FAILED na compilação desktop. Logs apontaram exclusivamente símbolos de I/O sem namespace importado em SingingAlignmentEvaluationOrchestrator.cs: Path, FileInfo, FileStream, FileMode, FileAccess, FileShare, FileNotFoundException e InvalidDataException (CS0103/CS0246). Não foram apontados erros adicionais no compilador.
- Correção mínima aplicada no commit 933b785c2acb94bb2a62732d0117668508d758df: inclusão explícita de `using System.IO;` no novo arquivo do lote 14K.3A-2. Nenhum arquivo funcional pré-existente foi alterado.
- CI de verificação da correção: run 48433820900, Windows build #3401, status IN_PROGRESS no registro. Aguardar conclusão; não iniciar 14K.3A-3 antes do resultado. Se falhar, diagnosticar e corrigir primeiro.
- 14K.3A-2 permanece implementado, porém ainda não validado pela CI. 14K.3A-3 continua pré-registrado, sem código iniciado.
- Métricas acústicas: NÃO MEDIDAS. Build/testes de contrato não comprovam sincronização real.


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


## 10/12/2026 — execução acelerada por lotes (14K.3A-3d/3e)

- CI #3409 / run 48442524701, commit `8b00c0a407af1b60c96443ba3414cd9cfa3cb0d8`: SUCCESS nos dois jobs. O lote 14K.3A-3d adicionou cancelamento determinístico durante execução ativa do runner, com TCS de sinalização, cancelamento real do token, verificação de zero chamadas ao mapeador e invariantes CandidateOnly.
- CI #3410 / run 48442565179, commit `56e7ba30484ffb558d6fd34fa0c1fb3878cd4c55`: cloud-worker-tests SUCCESS; build FAILED em TimelineTests por ordem de declaração no teste 14K.3A-3e (fixtures vocalSnapshot/playbackSnapshot/vocalHash referenciadas antes da declaração). Falha localizada no novo teste, não em produção.
- Correção mínima enviada em `549aac3a448692d561ebf823e144f0f756a95290`: mover a asserção CandidateReady para depois da inicialização das fixtures. Aguardar CI deste SHA antes de considerar 14K.3A-3e validado.
- Política permanente de avanço quando o usuário disser “avance”: priorizar o máximo de lotes independentes tecnicamente seguros por ciclo; agrupar alterações compatíveis em commits coesos; pré-registrar os próximos lotes nos arquivos de continuidade; usar a fila do GitHub Actions em sequência. A configuração do workflow usa `cancel-in-progress: false`, portanto execuções da mesma branch podem aguardar na fila sem cancelar a anterior. Não iniciar alterações conflitantes enquanto uma CI está rodando; não afirmar que vários lotes estão simultaneamente executando se estiverem apenas enfileirados.
- O fluxo deve maximizar paralelismo interno que não conflite (jobs/etapas independentes), mas manter commits e validações em ordem determinística. Se um lote falhar, ler logs e corrigir a causa comprovada antes de promover dependentes.
- Próximos lotes pré-registrados: 14K.3A-3f — rejeitar receipt EvaluationComplete sem ground truth/métricas/hash; 3g — abstention explícita do runner; 3h — rejeição do mapeamento; 3i — mutação do WAV instrumental após runner; 3j — auditoria dos estados/receipts e documentação do pacote de ensaio real. Cada lote deve preservar CandidateOnly e nunca projetar/publicar.
- Rota para teste real continua prioritária: runner local efetivamente implementado/atestado + par WAV autorizado independente + letra/revisão exatas + mapa humano auditado + ground truth independente. Fixtures não contam como prova. Métricas acústicas permanecem NÃO MEDIDAS; score oficial permanece 92/100.
- Limites: somente `feature/ai-sync-batch-13c-current-session-guard`; sem `main`, merge, Android/APK/DeX, mudanças em Principal/Equipe, player, scheduler, WordCue definitivo ou projeção/Holyrics.


## 10/12/2026 — correção 14K.3A-3e e lotes 3f–3i enfileirados

- Correção da ordem das fixtures e do helper CandidateOnly em `549aac3a448692d561ebf823e144f0f756a95290`: CandidateReady deve manter CandidateOnly=true, PublishedToScheduler=false e CanProject=false, mas pode conter receipt válido; rejeições/abstenções continuam exigindo receipt nulo. CI #3411 / run 48444087994 está IN_PROGRESS, no job cloud-worker-tests, etapa Install Playwright Chromium quando consultada.
- CI #3412 / run 48444193778, commit `ea302929632cd594c5c7571e995ecdb9f2befcd2`, está PENDING na fila. Commit reúne os testes 14K.3A-3f, 3h e 3i: rejeição de EvaluationComplete sem ground truth; rejeição de mapeamento independente; detecção de mutação do WAV instrumental após avaliação. O caso 3g (runner abstém) já existe na suíte.
- CI #3410 / run 48442565179 falhou por referências às fixtures antes da declaração no teste recém-adicionado. A causa foi identificada no log e corrigida em #3411. #3409 / run 48442524701 passou nos dois jobs.
- Importante: #3411 e #3412 não são duas execuções simultâneas. #3411 executa e #3412 aguarda a fila. Workflow configurado com `cancel-in-progress: false`; commits de código podem ser enfileirados, mas devem ser coesos e dependentes só de contratos já inspecionados. Atualizar documentação (.md) não dispara build por `paths-ignore`.
- Política “avance”: em cada solicitação, verificar CI/HEAD, executar o maior conjunto seguro de lotes independentes que caiba em um commit coeso, registrar o próximo conjunto pré-planejado e deixar a fila Actions avançar sem cancelamentos. Nunca afirmar que a fila equivale a execução paralela; nunca sacrificar a qualidade para inflar contagem de lotes.
- Próximos lotes após #3412 SUCCESS: 14K.3A-3j — revisar receipt e matriz de estados CandidateReady/NotMeasured/Rejected/Cancelled; 3k — preparar checklist executável para corpus local real e validar os requisitos de proveniência/consentimento. Em paralelo à revisão, localizar e inspecionar o runner concreto (não apenas a interface) e registrar se existe implementação funcional ou se continua ausente.
- Próxima transição para teste real: não gastar mais lotes apenas com fixtures quando os contratos estiverem cobertos. A prioridade passa a ser ligar/validar um runner local real e rodar o par WAV autorizado, com letra/revisão exatas, mapa humano auditado e ground truth independente. Até lá, métricas acústicas seguem NÃO MEDIDAS e score 92/100 não muda.
- Histórico corrigido: no lote 14K.3A-3c, a expectativa correta para gravações não independentes é `manifest_sources_not_independent`, não `manifest_recording_lineage_missing`. CI #3407 falhou pela expectativa incorreta; #3408 passou após correção.


## 10/12/2026 — retomada 14K.3A-3j/3k e auditoria do runner local

> Protocolo obrigatório: seguir AGENTS.md e preservar todas as rotas funcionais; esta atualização pré-registra os próximos lotes antes de alterar testes/código.

- Pedido do usuário: “avance mais lotes”. Branch confirmada: `feature/ai-sync-batch-13c-current-session-guard`; HEAD documental consultado antes desta atualização: `1f2b32f5eb4caaaf126b6c0b6a85f2c513e6e7c2`.
- CI #3411 / run `48444087994`, commit `549aac3a448692d561ebf823e144f0f756a95290`: `cloud-worker-tests` SUCCESS; `build` FAILURE em `TimelineTests`. Log comprova que o teste CandidateReady chamou o helper `CheckCandidateOnly`, que exige receipt nulo. O estado CandidateReady correto contém receipt; a falha foi corrigida no commit subsequente `ea302929632cd594c5c7571e995ecdb9f2befcd2`, que usa `CheckCandidateOnlyWithReceipt`.
- CI #3412 / run `48444193778`, commit `ea302929632cd594c5c7571e995ecdb9f2befcd2`: SUCCESS em `cloud-worker-tests` e `build`, incluindo `Test cue timeline` e publicação/verificação dos artefatos Equipe. Essa execução valida os testes/compilação, não precisão acústica.
- Auditoria do runner: existe execução concreta de processo local em `WhisperXForcedAlignmentClient.AlignAsync`, que inicia Python/WhisperX offline e valida attestation do modelo/worker. Porém, na árvore e arquivos consultados, não foi encontrada implementação concreta de `ISingingAlignmentLocalRunner` que adapte esse cliente ao `SingingAlignmentEvaluationOrchestrator`. Portanto, o motor WhisperX existe como cliente de processo, mas o caminho novo 14K ainda não está ligado a ele; não afirmar que a orquestração executa o motor real.
- A auditoria também mostra que o worker devolve alinhamento lexical/temporal e recursos; isso não é ground truth nem confiança acústica calibrada. O perfil exige dados de revisão/licença/runtime que não podem ser inventados. Antes do adapter, devem ser mapeados os campos de provenance/consentimento e a compatibilidade entre WordCue e CandidateResult, sem mexer na rota WhisperX existente.

### Pré-registro antes de implementação
- **14K.3A-3j:** ampliar testes do contrato de receipt para a matriz de estados (NotMeasured, CandidateReady, EvaluationComplete e estados de encerramento), com métricas nulas quando não medidas e exigência de métricas/hash/ground truth para EvaluationComplete; verificar CandidateOnly=true, PublishedToScheduler=false e CanProject=false em todos os receipts válidos. Não criar recibos artificiais no fluxo de produção.
- **14K.3A-3k:** acrescentar checklist executável/documental para o corpus local real: par vocal/instrumental independente, autorização e uso permitido, IDs opacos, WAV PCM/float, hashes, letra/revisão exatas, mapa auditado, ground truth humano independente/adjudicação, holdout, attestation e armazenamento local protegido. Nenhum áudio/letra de usuário será commitado.
- **14K.3A-3l (pré-planejado, ainda não aprovado para codificação):** especificar adapter aditivo `ISingingAlignmentLocalRunner` para o cliente WhisperX existente. Antes de implementar, resolver explicitamente RecordingId/AudioSha256, modelo/revisão/licença verificada, runtime ID, worker/model attestation, tradução de palavras/confianças e cancelamento/timeouts. Não alterar cliente/worker existente, seleção de engine, fallback, player, scheduler, WordCue definitivo ou projeção. Se o contrato não puder ser satisfeito sem fabricar campos, manter NotMeasured e documentar bloqueio.
- **14K.4:** teste real local candidate-only somente após arquivos autorizados e evidências independentes. O usuário ainda não forneceu os WAVs/ground truth neste contexto; não enviar mídia ao GitHub.
- Próximo gate: executar 3j/3k em um commit coeso de testes + checklist documental; depois revisar o adapter 3l antes de qualquer wiring. Se a CI falhar, diagnosticar o log e corrigir apenas a causa comprovada.
- Métricas acústicas permanecem **NÃO MEDIDAS**; score oficial permanece 92/100. Não alterar percentual com base em fixtures, CI ou compilação.
- Proteções: somente `feature/ai-sync-batch-13c-current-session-guard`; sem `main`, merge, Android/APK/DeX, alterações nas variantes/layouts Principal/Equipe, player, scheduler, WordCue definitivo, sync manual/fallback ou projeção/Holyrics.

---



## 10/12/2026 — CI #3413 verde e pré-registro 14K.3A-3m

> Seguir AGENTS.md antes de qualquer implementação; preservar engines, fallback, player, scheduler, layouts e projeção.

- CI #3413 / run 48445901426, commit 58b35559126554e0940e5330756cf6310e8d1da5: cloud-worker-tests SUCCESS e build SUCCESS. A matriz de receipt 14K.3A-3j passou; trata-se de validação estrutural/CI, não de precisão acústica.
- Branch exclusiva: feature/ai-sync-batch-13c-current-session-guard; HEAD consultado: 37495704d87bcbf251b15b61d93f0649a48865cc.
- Auditoria adicional do contrato SingingAlignmentExecutionReceipt.Validate: atualmente valida NotMeasured com métricas nulas e EvaluationComplete com métricas/hash, mas não rejeita enumeração de status desconhecida nem métricas de medição em estados não conclusivos (CandidateReady/Rejected/Cancelled/Failed). Isso permite receipt semanticamente contraditório se construído fora do orquestrador.
- **Pré-registro 14K.3A-3m:** fortalecer validação do receipt para aceitar apenas status definidos; exigir métricas de erro nulas para todo status diferente de EvaluationComplete; preservar o requisito de ResultSha256/mediana/P95/ExpectedWords para EvaluationComplete; testar CandidateReady e estados terminais com métricas fabricadas e status desconhecido. Não alterar o orquestrador nem criar dados de ground truth.
- **14K.3A-3l continua bloqueado para wiring:** o processo WhisperX local existe, mas o ISingingAlignmentLocalRunner recebe apenas caminho e letra, não recebe o RecordingId autorizado nem contexto de provenance; o setup instala dependências sem versões fixadas e não há prova da licença/revisão imutável exigidas pelo EngineProfile. Não inventar esses campos nem ligar o runner até contrato/contexto e licenças/runtime serem comprovados. Próximo lote deve preparar especificação aditiva de contexto e pinning/licença, sem alterar o caminho WhisperX existente.
- **14K.4** permanece condicionado a par WAV autorizado e ground truth humano independente. Checklist local já criado em docs/14K4_LOCAL_AUTHORIZED_CORPUS_CHECKLIST.md.
- Métricas acústicas: **NÃO MEDIDAS**. Score oficial: 92/100, sem alteração.
- Proteções: somente feature/ai-sync-batch-13c-current-session-guard; sem main, merge, Android/APK/DeX, Principal/Equipe, player, scheduler, WordCue definitivo, sincronismo manual/fallback ou projeção/Holyrics.

---


## 10/12/2026 — 14K.3A-3m implementado; 3n/3o pré-planejados

- CI #3413 / run 48445901426, SHA 58b35559126554e0940e5330756cf6310e8d1da5: SUCCESS nos dois jobs.
- Lote 14K.3A-3m implementado em `d037ab11dff27bb41c75fbb1b9ab8c02b3809c45` e `56085a1322bd11477bb3d3bee96aabd1b1e0362e`: `SingingAlignmentExecutionReceipt.Validate` rejeita status desconhecido e exige métricas de erro nulas para qualquer status diferente de EvaluationComplete; testes cobrem CandidateReady/Rejected/Cancelled/Failed com métricas contraditórias.
- CI #3414 / run 48447071659 valida o commit do validador e está IN_PROGRESS no job cloud-worker-tests. CI #3415 / run 48447076943 valida o commit de testes e está PENDING na fila. Não afirmar que o segundo SHA já foi validado pela CI. Workflow `cancel-in-progress=false`; fila sequencial preservada.
- Lote 14K.3A-3n: criado `docs/14K_LOCAL_RUNNER_ADAPTER_CONTRACT.md` com os campos de contexto que faltam para ligar o runner sem inventar RecordingId/proveniência.
- Auditoria de licença: WhisperX declara BSD-2-Clause e a versão atual da branch principal consultada é 3.8.7rc1; PyPI apresenta 3.8.6 como release publicado. O model card do alinhador português declara Apache-2.0. As dependências transitivas ainda exigem inventário e lock fechado. Referências oficiais: https://github.com/m-bain/whisperX, https://github.com/m-bain/whisperX/blob/main/pyproject.toml, https://pypi.org/project/whisperx/ e https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese.
- **Pré-registro 14K.3A-3o:** inventariar dependências/versões e licenças transitivas; propor lock reproduzível para Windows CPU/Python 3.11, validar em ambiente descartável e `pip check`; não modificar runtime local existente nem promover versão sem CI limpa e revisão de compatibilidade.
- **Pré-registro 14K.3A-3p:** adapter runner só depois de 3n/3o, com contexto de proveniência, licença verificável, runtime lockado, attestation vinculada e saída lexical sem atribuir confiança acústica não calibrada.
- Checklist 14K.4: `docs/14K4_LOCAL_AUTHORIZED_CORPUS_CHECKLIST.md`; aguardando par WAV autorizado e ground truth humano independente. Métricas acústicas continuam NÃO MEDIDAS; score oficial 92/100.
- Proteções inalteradas: somente `feature/ai-sync-batch-13c-current-session-guard`; sem `main`, merge, Android/APK/DeX, Principal/Equipe, player, scheduler, WordCue definitivo, sincronismo manual/fallback ou projeção/Holyrics.

---


## 10/12/2026 — retomada após CI #3415: sequência 14K.3o → 14K.6 pré-registrada

- Pedido do usuário: contextualizar a última compilação, encadear o máximo de lotes sem novos comandos e estimar o restante até testes reais.
- Evidência consultada diretamente no GitHub: run #3415 / 48447076943, COMPLETED / SUCCESS, commit 56085a1322bd11477bb3d3bee96aabd1b1e0362e, branch feature/ai-sync-batch-13c-current-session-guard. O workflow passou; seus testes cobrem estado inválido de receipt e métricas contraditórias. Não mede precisão acústica.
- Documentos lidos: AGENTS.md, RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/SYNC_INTELLIGENCE_REQUIREMENTS_AND_LOTOS_2026-12-09.md, docs/14K_LOCAL_RUNNER_ADAPTER_CONTRACT.md e docs/14K4_LOCAL_AUTHORIZED_CORPUS_CHECKLIST.md.
- Auditoria documental 14K.3A-3o concluída: o setup atual não fixa transitivas, hashes de wheels, inventário completo de licenças nem FFmpeg; o lock Turbo-Lyrics não se aplica. Não existe lock WhisperX reproduzível aprovado. A sessão/conector não disponibiliza runner Windows x64 descartável, portanto resolução/instalação offline e pip check reais seguem pendentes.
- Contrato 14K confirma: WhisperXForcedAlignmentClient.AlignAsync executa worker local; falta adapter concreto ISingingAlignmentLocalRunner conectado ao SingingAlignmentEvaluationOrchestrator. Não declarar wiring concluído.
- Pré-registro sequencial:
  1. 14K.3A-3o.1 — resolução/instalação Windows x64 CPython 3.11 CPU em runner descartável, captura de snapshot/wheels, pip check, smoke import/offline.
  2. 14K.3A-3o.2 — inventário transitivo de licenças/notices, hashes de wheels/modelo/FFmpeg, segregação build-only/redistribuição.
  3. 14K.3A-3o.3 — lock fechado com hashes e validação limpa --require-hashes. Não gerar pins/hashes por inferência.
  4. 14K.3A-3o.4 — runtime offline e attestation, versão/hash de Python, PyTorch, WhisperX, worker, modelo e FFmpeg.
  5. 14K.3A-3p.1 — contexto imutável de execução: RecordingId, AudioSha256, LyricRevisionId/SHA, modelo/revisão, RuntimeId, LicenseId/evidência e worker attestation.
  6. 14K.3A-3p.2 — adapter ISingingAlignmentLocalRunner aditivo, sem alterar cliente estável ou seleção de engine.
  7. 14K.3A-3p.3 — timeout/cancelamento, encerramento de árvore de processos e falhas/abstenção explícitas.
  8. 14K.3A-3p.4 — validação criptográfica de provenance e runtime; confidence lexical/acústica não calibrada permanece null.
  9. 14K.3A-3p.5 — integração no orquestrador em CandidateOnly; sem scheduler/player/cues/projeção.
  10. 14K.3A-3p.6 — regressão da rota WhisperX estável, fallback, offline, engines, builds e layouts.
  11. 14K.4.1 — verificar corpus autorizado vocal + instrumental independente e letra PT-BR autorizada.
  12. 14K.4.2 — ground truth humano independente, adjudicação, holdout e hash.
  13. 14K.4.3 — execução acústica real local WhisperX e comparação lexical/temporal.
  14. 14K.4.4 — mediana/P95/máximo, cobertura, omissões/extras e drift por seção/ocorrência.
  15. 14K.4.5 — avaliação holdout sem ajuste contaminado.
  16. 14K.5.1 — identidade da composição/versão/arranjo no playback instrumental.
  17. 14K.5.2 — mapa vocal→instrumental com âncoras e proveniência de ambas as gravações.
  18. 14K.5.3 — correspondência de ocorrências, refrões repetidos, intro e variações.
  19. 14K.5.4 — transferência temporal para o relógio do instrumental; nunca copiar timestamps crus.
  20. 14K.5.5 — teste independente da transferência e drift.
  21. 14K.6.1 — progresso observável por etapas reais, sem percentuais fictícios.
  22. 14K.6.2 — preparação antecipada em Ao Vivo, Próxima Música e Pedidos, respeitando cancelamento por sessão.
  23. 14K.6.3 — scheduler somente consome blocos validados.
  24. 14K.6.4 — reprodução não bloqueante e processamento incremental com fallback.
  25. 14K.6.5 — aceite operacional Principal/Equipe, builds e roteiro de teste físico/Holyrics.
- Dependências/gates: 3o.1→3o.2→3o.3→3o.4; 3p só após estes gates e contexto provenance; 14K.4 exige corpus autorizado e ground truth; 14K.5 exige 14K.4 e mapeamento de gravações; 14K.6 exige 14K.5 validado. Lotes de documentação/testes independentes podem ser agrupados, mas não bypassar gates.
- Restrições: apenas branch feature/ai-sync-batch-13c-current-session-guard; nunca main/merge; não tocar Android/APK/DeX, Principal/Equipe layouts, seleção/ordem de engines, worker/setup estável, player, scheduler, WordCue definitivo, sync manual/fallback, Holyrics/projeção. Implementações novas aditivas/candidate-only. Nenhum WAV ou letra privada no GitHub.
- Critério real para prática: não é CI verde nem compilação; é runtime reproduzível atestado + adapter concreto executado + par autorizado + ground truth humano + holdout + transferência vocal→instrumental medida. Até isso, acústica = NÃO MEDIDA e score oficial permanece 92/100.
- Estimativa de distância: 25 sublotes registrados (incluindo validações); não converter isso em percentual concluído. O primeiro teste de integração real do runner pode começar após 3o.1–3o.4 e 3p.1–3p.5; o teste de sincronização vocal→instrumental requer também 14K.4 e 14K.5. Pendência externa crítica: ambiente Windows x64 descartável e corpus autorizado/ground truth.
- Limite de execução desta sessão: as ferramentas GitHub disponíveis permitem ler/gravar conteúdo e acionar algumas operações GitHub, mas não executam um runner Windows descartável nem mantêm sequência de ações após o término da resposta. Portanto, os lotes acima ficam PRÉ-REGISTRADOS, não são falsamente marcados como executando/CI queued.


## 10/12/2026 — 14K.3A-3o.1 iniciado em runner Windows x64

- Para acelerar o primeiro gate real, foi criado um workflow isolado `.github/workflows/whisperx-runtime-audit.yml` e script `tools/whisperx-runtime-audit.ps1`. O workflow usa runner descartável Windows x64 / CPython 3.11, resolve PyTorch CPU + WhisperX + psutil, executa pip check, coleta snapshot de distribuições, pip freeze, inventário de licenças e smoke import. Não altera instalador/runtime do aplicativo nem cria lock automaticamente.
- Commit do script: 168b4ad5b295bfe51fdee855391ef2de2683cb06.
- Commit do workflow: 719d647ec66e1ee7a07af560c9ce4aefc91fac5e.
- Execução de auditoria: run 48449753482, workflow "WhisperX Windows Runtime Audit", status IN_PROGRESS; job resolve-windows-cpu-runtime iniciado. Ainda não há resultado de resolução, pip check, licenças ou import; não marcar 3o.1 concluído.
- CI de produto #3416 / run 48449747562 no commit 168b4ad5b295bfe51fdee855391ef2de2683cb06: IN_PROGRESS no job cloud-worker-tests.
- CI de produto para commit 719d647ec66e1ee7a07af560c9ce4aefc91fac5e: run 48449753367, PENDING.
- Próximo: acompanhar run 48449753482 e corrigir apenas falhas comprovadas; depois revisar o inventário e construir 3o.2/3o.3 sem inventar versões, licenças ou hashes. 3p permanece bloqueado até lock e attestation verificáveis.
- A alteração é aditiva e isolada; sem alteração do cliente WhisperX estável, seleção de engine, player, scheduler, WordCue, sync manual/fallback, layouts, Android/APK/DeX ou main.


## 10/12/2026 — correção do workflow de auditoria WhisperX e nova execução

- Primeira tentativa 14K.3A-3o.1: run 48449753482 FAILURE antes da instalação. Causa comprovada nos logs: `actions/setup-python@v5` com `cache: pip` exige requirements.txt/pyproject.toml, inexistentes na raiz; nenhum pacote WhisperX foi instalado e nenhum teste de runtime ocorreu.
- Correção mínima: removido apenas `cache: pip` do workflow. Commit: eb8de66daf95f5493f72b1e08f74cc56d81f55f8.
- Nova execução: WhisperX Windows Runtime Audit run 48449834158, job resolve-windows-cpu-runtime IN_PROGRESS. Etapas de setup Python e resolução ainda não concluídas na última consulta.
- CI Windows de produto #3418 / run 48449834141 no mesmo SHA: PENDING. Build #3416 / run 48449747562 continua separado; não inferir resultado.
- 3o.1 continua EM EXECUÇÃO, não concluído. Próxima ação é ler o resultado do run 48449834158; se houver falha, corrigir apenas a causa registrada. Não avançar para lock ou adapter sem inventário real.


## Continuidade 14K.3A-3o.1 — execução Windows real e correção (10/12/2026)

- Execução audit #2: https://github.com/jabesguitar/Lyravoxen/actions/runs/48449834158 — CPython 3.11 x64 instalado; WhisperX 3.8.6 e dependências instalados; `pip check` passou; a auditoria falhou no inventário de licenças porque o script chamou `python -m pip-licenses`, embora o pacote exponha o comando `pip-licenses`. O artifact de diagnóstico foi preservado (ID 16356910524).
- A inspeção também mostrou que a resolução de WhisperX substituiu PyTorch CPU por wheels sem sufixo `+cpu`. Isso não foi aceito como runtime CPU.
- Correção commitada: `3ef055d71a05a9a1c22a845e7a3bcc6d4c333cb3` — executar a resolução WhisperX primeiro; reinstalar depois as wheels CPU versionadas Torch 2.8.0+cpu, torchaudio 2.8.0+cpu e torchvision 0.23.0+cpu; executar `pip-licenses` pela CLI; exigir sufixo +cpu e CUDA indisponível no smoke test.
- Nova auditoria #3: run 48451511972, em execução no Windows x64. Build Windows #3419: run 48451511984, em execução. Não declarar sucesso até conclusão e leitura dos logs/artifact.
- Próximo gate: concluir 3o.1 com instalação limpa, pip check, imports e CPU assertions; então revisar o inventário transitivo/licenças em 3o.2. Não gerar lock/hashes antes de fixar e revisar a árvore completa. Adapter 3p continua bloqueado.
- Build #3418/run 48449834141: sucesso nos jobs cloud-worker-tests e Windows build; três artefatos de Equipe gerados. Isso valida o build, não o alinhamento acústico.
- Métricas acústicas permanecem NÃO MEDIDAS; nenhum áudio autorizado/ground truth foi processado. Não alterar o score histórico 92/100.


## Checkpoint 14K.3A-3o.1 concluído; 3o.2/3o.3 em execução (10/12/2026)

- Auditoria Windows x64 run #3: https://github.com/jabesguitar/Lyravoxen/actions/runs/48451511972 — SUCCESS. Python 3.11.9 x64; WhisperX 3.8.6; torch 2.8.0+cpu, torchaudio 2.8.0+cpu, torchvision 0.23.0+cpu; CUDA False; pip check sem dependências quebradas; smoke import concluído. Artifact ID 16357451145, SHA-256 do ZIP 79070af65aa4d40e7f49192d17f99c7e78923082de4d1ae7eb39e4c06f053325.
- Build Windows #3419/run 48451511984: SUCCESS nos jobs cloud-worker-tests e build; não é prova de alinhamento acústico.
- Análise do artifact: 107 distribuições instaladas, 102 registros em licenses.json. Foram encontrados 6 pacotes com licença UNKNOWN (pyannote-core 6.1.0, pyannote-database 6.3.0, pyannote-metrics 4.3.0, pyannote-pipeline 4.1.0, pyannoteai-sdk 0.4.0, torchcodec 0.7.0) e 5 distribuições sem entrada correspondente (pip 26.3, pip-licenses 5.5.5, prettytable 3.19.0, setuptools 65.5.0, wcwidth 0.9.6). Isso é bloqueio para aprovação de licença/redistribuição; não inferir licenças.
- Novo script candidate: tools/whisperx-lock-candidate.ps1 (commit 5e4130c74e082c664ebee2baf7628741a08434ae). Faz download apenas de wheels para o conjunto exato resolvido, gera hashes SHA-256 e lock candidato Windows/Python 3.11, registra manifest do wheelhouse e lista de licenças pendentes; instala em venv limpa usando --no-index/--find-links/--require-hashes, roda pip check e smoke CPU. Não promove o lock.
- Workflow atualizado para executar o candidato após 3o.1 e publicar artifact: commit ef54472aa001861f1ae7883a6bcc8475f53175c8. Audit run #4: 48452504170 (em execução). Build Windows #3421: 48452504163 (pendente no último registro).
- Gate 3o.2: inventário coletado, revisão de licenças ainda BLOQUEADA pelos 11 itens acima. Gate 3o.3: lock candidato não aprovado até validação hash em ambiente limpo e fechamento da revisão de licenças/modelo/FFmpeg. Não usar candidate lock no instalador.
- Próximo após audit #4: inspecionar wheelhouse, lock, validação --require-hashes e lista de pendências; corrigir somente falhas comprovadas. Adapter 3p segue bloqueado até runtime/lock/attestation/provenance aprovados.
- Métricas acústicas seguem NÃO MEDIDAS; sem corpus autorizado e ground truth humano processados. Score histórico 92/100 permanece sem alteração.


## Atualização de execução 14K.3A-3o (10/12/2026 — checkpoint desta rodada)

- Lote 14K.3A-3o.1: PASSOU em Windows x64/Python 3.11.9 no run 48451511972. O runtime efetivamente instalado foi WhisperX 3.8.6 + torch/torchaudio/torchvision CPU 2.8.0/2.8.0/0.23.0 com sufixo +cpu; CUDA False; pip check e smoke imports passaram.
- Lote 14K.3A-3o.2: evidência upstream preliminar registrada em docs/14K_WHISPERX_LICENSE_REVIEW.md (commit cfbf190d545d6f92cc680e79dcf4a4452e32baec). O primeiro inventário omitiu pacotes de sistema; script atualizado para --with-system em f407fcc6823434b600305aec302dded17c6b5493. Ainda falta confirmar o novo artifact e revisão de modelo/FFmpeg/artefatos exatos; não marcar licença aprovada.
- Lote 14K.3A-3o.3: gerador de wheelhouse/lock candidato com hashes SHA-256 e teste de instalação offline --require-hashes criado em tools/whisperx-lock-candidate.ps1 (commit 5e4130c74e082c664ebee2baf7628741a08434ae), adicionado ao workflow em ef54472aa001861f1ae7883a6bcc8475f53175c8. O candidato ainda não foi validado: run #4 48452504170 permanece in_progress na etapa 3o.1, e etapa de lock está pending. Run #5 48452638656 está pending para repetir a auditoria já com --with-system. Não afirmar lock aprovado.
- Windows build #3419/run 48451511984: SUCCESS. Windows build #3421/run 48452504163: CANCELLED; não é falha de código. Windows build #3422/run 48452638657: pending no último checkpoint.
- Não foram alterados main, merge, Android/APK/DeX, instalador de produção, player, scheduler, projeção ou layouts. Tudo permanece na branch feature/ai-sync-batch-13c-current-session-guard.
- Métricas acústicas continuam NÃO MEDIDAS; não houve processamento de gravação autorizada/ground truth. O score histórico 92/100 permanece intacto.


## 10/12/2026 — pré-registro da próxima rodada 14K (auditoria de wheels e attestation)

- Pedido do usuário nesta rodada: avançar o máximo possível de lotes, respeitando gates e preservando a rota WhisperX existente.
- Evidência confirmada: auditoria Windows run 48452504170 SUCCESS; job 148832022107 passou em CPython 3.11 x64, WhisperX 3.8.6, PyTorch CPU 2.8.0+cpu, torchaudio 2.8.0+cpu, torchvision 0.23.0+cpu, pip check e smoke import. O script de lock informou `LOCK_CANDIDATE_OK packages=107 wheels=107 unresolved_licenses=11`; isso valida a instalação offline com hashes do candidato, mas não aprova licenças nem redistribuição. Artifact 16357916485, SHA-256 ZIP 47b654588c17bb534ec71a75fe497f9d8c8c41727a4f747bb273f196ec051a96.
- Auditoria run 48452638656 está IN_PROGRESS no passo de lock candidato; o passo de resolução/inventário já terminou. Aguardar conclusão e artifact antes de afirmar que `--with-system` fechou as cinco entradas ausentes.
- Build #3422 / run 48452638657 SUCCESS nos jobs cloud-worker-tests e Windows build; artefatos Equipe Installer, portable e ZIP publicados. Build não mede alinhamento acústico.
- Próximo lote independente a preparar após o registro: **14K.3A-3o.2b — auditoria de metadados de licença por wheel**: ler diretamente METADATA/License-File de cada wheel, vincular ao SHA-256 do wheelhouse-manifest, separar declarações ausentes/UNKNOWN e produzir relatório JSON/Markdown sem marcar licença como aprovada. O script será apenas diagnóstico, sem alterar instalador/runtime.
- **14K.3A-3o.4a — contrato de attestation do runtime**: especificar e testar a composição de RuntimeId a partir do hash do lock aprovado, snapshot de distribuições, versão Python/PyTorch/WhisperX, arquitetura e modo CPU; manter estado CANDIDATE enquanto licença/modelo/FFmpeg não estiverem aprovados. Não integrar no runner ainda.
- **14K.3A-3p permanece bloqueado** até runtime, lock, licenças, modelo/FFmpeg e attestation verificáveis. A implementação do adapter não será antecipada por conveniência.
- Baseline protegido: WhisperXForcedAlignmentClient, worker/setup estável, seleção/ordem de engines, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics e layouts Principal/Equipe sem alterações. Apenas branch `feature/ai-sync-batch-13c-current-session-guard`; sem main/merge/Android/APK/DeX.
- Métricas acústicas continuam **NÃO MEDIDAS**; não há par WAV autorizado + ground truth humano processado. Score oficial 92/100 permanece inalterado.


## 10/12/2026 — resultado da auditoria #5 e correção do lote de metadados de wheels

- Auditoria WhisperX #5: run 48452638656 — **SUCCESS**; job 148835100406 concluiu resolução, inventário, lock candidato e upload.
- A chamada corrigida `pip-licenses --with-system` incluiu as distribuições de sistema no inventário. Resultado confirmado no log: `LOCK_CANDIDATE_OK packages=107 wheels=107 unresolved_licenses=6`. O inventário anterior tinha 11 itens pendentes; os cinco pacotes de sistema ausentes foram incluídos. Permanecem seis pacotes com licença UNKNOWN: pyannote-core 6.1.0, pyannote-database 6.3.0, pyannote-metrics 4.3.0, pyannote-pipeline 4.1.0, pyannoteai-sdk 0.4.0 e torchcodec 0.7.0.
- O teste de lock offline com `--no-index`, `--find-links`, `--require-hashes`, `pip check` e smoke CPU passou no runner Windows x64. **3o.3: candidato técnico validado; não promovido** porque 3o.2/licenças ainda está aberto e FFmpeg/modelo precisam de revisão exata.
- Artifact #5: 16358401998, SHA-256 ZIP `ae43be96923be94a9be93e793d0fc994b788a3d4e33ccacf2f4dc6357ecb7d47`. O artifact antigo contém wheelhouse e venv de validação (cerca de 1,84 GB); o workflow foi ajustado para publicar apenas relatórios/lock/manifest/evidências, sem wheelhouse/venv, depois que o auditor de licenças ler as wheels no runner.
- Build Windows #3422 / run 48452638657: SUCCESS em cloud-worker-tests e build; artefatos Equipe instalável, portable e ZIP. Não é validação acústica.
- Lote 14K.3A-3o.2b: criado `tools/whisperx-wheel-license-audit.py` para ler METADATA, License-Expression, License-File e arquivos LICENSE/NOTICE/COPYING diretamente de cada wheel, vinculando os achados ao SHA-256 do wheelhouse manifest. Testes cobrem licença declarada, arquivo de licença, metadado UNKNOWN e hash incorreto. O status produzido é sempre evidência para revisão humana, nunca aprovação legal.
- Falhas de integração do workflow: runs #6 (48454314991), #7 (48454361911) e #8 (48454369807) falharam antes de criar jobs porque o YAML recebeu sequências literais `\\n` em vez de quebras de linha. Causa identificada e corrigida no commit `6c0fb5ec7cf7987efb13cedb9a39b6f07ed1e373`; também foi corrigida a lista de paths e limitada a publicação do artifact para evitar upload de 1,8 GB. Esses três runs não validam o auditor.
- Próximo gate: executar a auditoria limpa no SHA final, verificar testes unitários e relatório `wheel-license-evidence.json`; confirmar que os seis UNKNOWN continuam explicitamente pendentes. Depois avançar 3o.4a para especificação de RuntimeId/attestation candidate-only, sem ligar adapter.
- 3p continua bloqueado por licença/runtime/modelo/FFmpeg e proveniência. Não tocar WhisperXForcedAlignmentClient, worker/setup estável, engines, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics ou layouts Principal/Equipe.
- Branch exclusiva: `feature/ai-sync-batch-13c-current-session-guard`; sem main, merge, Android/APK/DeX.
- Métricas acústicas: **NÃO MEDIDAS**. Sem WAV autorizado + ground truth humano processado. Score oficial 92/100 preservado.


## Checkpoint final desta rodada — 10/12/2026

- HEAD da branch no momento do registro: `9c6edb23107a9eb1842a97bcd52b59e82167aa62`.
- Resultado confirmado: audit #4/run 48452504170 SUCCESS; audit #5/run 48452638656 SUCCESS. O runtime CPython 3.11 x64/WhisperX 3.8.6 com PyTorch CPU passou pip check, smoke import e instalação offline com `--require-hashes`; lock candidato cobre 107/107 wheels e reporta 6 licenças UNKNOWN. 3o.3 candidato validado, 3o.2 ainda bloqueado.
- Novo auditor de metadados por wheel + testes unitários está commitado. Workflow corrigido para YAML válido, inclui teste do parser e auditoria do wheelhouse, e publica apenas os relatórios/lock/manifest, excluindo wheelhouse e venv de 1,8 GB. Commit funcional: `6c0fb5ec7cf7987efb13cedb9a39b6f07ed1e373`; commit de acionamento: `9c6edb23107a9eb1842a97bcd52b59e82167aa62`.
- Runs #6/#7/#8 (48454314991, 48454361911, 48454369807) falharam sem jobs por YAML inválido; correção registrada. Não contam como validação.
- Auditoria #9/run 48454718227 está IN_PROGRESS no step de resolução; auditoria #10/run 48454855292 está PENDING para o mesmo SHA final. Aguardando teste unitário, relatório wheel-license-evidence.json e artifact compacto.
- Windows build #3422/run 48452638657 SUCCESS. Build #3423/run 48454303751 ainda IN_PROGRESS (cloud-worker-tests SUCCESS; build em execução). Builds #3427 e #3428 foram CANCELLED; não são falhas de código. Build #3429/run 48454855386 está PENDING no SHA final.
- Próxima ação na retomada: acompanhar audit #9 e build #3423; depois audit #10/build #3429 se necessário. Se o auditor identificar UNKNOWN, revisar os seis pacotes com os arquivos exatos do wheel e tags upstream; não declarar licença aprovada automaticamente.
- 14K.3A-3o.4a (RuntimeId/attestation candidate-only) permanece pré-registrado e ainda não implementado. 14K.3p adapter continua bloqueado até fechamento de licença, FFmpeg, modelo, runtime e proveniência. Não alterar o runner estável nem integrar candidate output ao scheduler/player/projeção.
- Proteções mantidas: apenas `feature/ai-sync-batch-13c-current-session-guard`; sem main/merge/Android/APK/DeX; sem alterações em engines existentes, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics ou layouts Principal/Equipe.
- Métricas acústicas **NÃO MEDIDAS**; nenhum áudio autorizado/ground truth foi processado. Score oficial permanece 92/100.


## 10/12/2026 — lote 14K.3A-3o.4a e correção da auditoria por wheel

- Builds Windows #3423/run 48454303751 e #3429/run 48454855386: **SUCCESS**; cloud-worker-tests e build completo passaram, com os três artefatos da variante Equipe em cada execução. Isso valida os builds e testes incluídos, não a sincronização acústica.
- Auditorias #9/run 48454718227 e #10/run 48454855292 falharam apenas no passo de importação do teste do auditor de wheels. A causa foi identificada: arquivo chama-se `whisperx-wheel-license-audit.py` (hífen), enquanto o teste tentava importar um módulo underscore inexistente. Nos dois runs, resolução WhisperX, lock offline e `LOCK_CANDIDATE_OK packages=107 wheels=107 unresolved_licenses=6` passaram. O auditor de conteúdo das wheels foi pulado, portanto 6 pendências seguem abertas.
- Corrigido no commit `07b39c8b334581e39b74847cf3ae85cd4daf799d`: teste carrega explicitamente o script pelo caminho com `importlib.util.spec_from_file_location`. Auditoria #11/run 48456111277 está em execução para validar essa correção; não declarar sucesso antes do log final.
- Lote **14K.3A-3o.4a** implementado em commit `ea8b87b57f6e45edadcae13e5d74967d2d049213`: novo `WhisperXRuntimeIdentityCandidateFactory` e testes C# determinísticos. RuntimeId candidato é SHA-256 canônico de versões Python/WhisperX/PyTorch CPU, arquitetura x64, lock hash, snapshot de pacotes, worker hash, model ID/revisão/hash e hash da evidência de licença. Rejeita arquitetura/device incompatíveis, hashes ausentes/inválidos e revisão mutável.
- Proteção crítica do 3o.4a: o objeto sempre retorna `CandidateOnly=true` e `EligibleForRunner=false`, mesmo com fingerprint consistente. O hash não é assinatura, licença aprovada, atestação de confiança ou autorização de execução. Não foi ligado ao runner, não modifica engine selection e não altera o caminho estável.
- Windows build #3431/run 48456296399 está PENDING para compilar e executar os novos testes C# do RuntimeIdentityCandidateFactory. A validação do novo teste Python está em #11.
- Próximos sublotes: 3o.4b — comparar inventário instalado, lock e wheel manifest e emitir snapshot hash determinístico; 3o.4c — model revision imutável + FFmpeg version/build/hash e notices; 3o.4d — teste de coerência cruzada entre runtime manifest, attestation existente e RuntimeId candidato. O 3p adapter segue bloqueado até licença, modelo, FFmpeg, proveniência e gates externos fechados.
- Branch exclusiva `feature/ai-sync-batch-13c-current-session-guard`; sem main/merge/Android/APK/DeX. Preservados engine existente, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics e layouts Principal/Equipe.
- Métricas acústicas **NÃO MEDIDAS**; não existe par de WAV autorizado + ground truth humano processado nesta etapa. Score oficial 92/100 permanece inalterado.


## Checkpoint adicional — 10/12/2026 (3o.4a/3o.4b)

- Builds #3423/run 48454303751 e #3429/run 48454855386 confirmados SUCCESS com os jobs cloud-worker-tests e build, incluindo os três artefatos da variante Equipe.
- Auditorias #9/run 48454718227 e #10/run 48454855292: lock offline e CPU runtime passaram; teste de import falhou porque o teste importava underscore, mas o arquivo do auditor tem hífen. A correção por importlib está no commit 07b39c8b334581e39b74847cf3ae85cd4daf799d. Run #11 (48456111277) segue em execução na fase de resolução/lock; ainda não confirmou o parser.
- O run #12 (48456541738) não criou jobs devido a YAML com escapes literais \\n introduzidos no workflow ao adicionar 3o.4b. Causa corrigida em abfc33602c461127f3bdc52ec10bc7f620210f4d; run #13 (48456603382) está PENDING no SHA corrigido.
- Lote 14K.3A-3o.4a: WhisperXRuntimeIdentityCandidateFactory implementado com fingerprint determinístico ligado a lock, snapshot, worker, modelo e evidência de licença. Testes C# incluídos em TimelineTests. Resultado é sempre CandidateOnly=true / EligibleForRunner=false; não constitui atestação assinada ou liberação do runner.
- Lote 14K.3A-3o.4b: whisperx-runtime-snapshot-audit.py e testes adicionados. Compara conjunto e versões entre pip-freeze, lock hash, distributions.json e wheelhouse-manifest; valida CPU torch/torchaudio/torchvision, CPython x64, calcula snapshot SHA-256 e emite JSON candidate-only. Testes incluem consistência determinística, wheel ausente, hash divergente e pacote sem sufixo CPU.
- Workflow audit agora roda o teste do snapshot, gera runtime-snapshot-candidate.json, testa parser de licença e audita METADATA/LICENSE dentro das wheels; artifact permanece limitado aos relatórios, sem wheelhouse/venv. Execução de ponta a ponta no Windows aguarda run #13.
- Build #3430 (run 48456111270) em execução; build #3433 (run 48456603342) na fila para validar o código C# 3o.4a e testes. Builds #3431 e #3432 foram cancelados pela concorrência, não são falhas de compilação.
- Ainda permanecem seis declarações UNKNOWN de licença; a auditoria de conteúdo ainda não foi concluída. Não aprovar licença por metadado apenas.
- Próximos sublotes 3o.4c/4d: fixar modelo por revisão imutável + hash real, FFmpeg version/build/hash/notices, e coerência cruzada de manifesto/attestation/RuntimeId. Adapter 3p segue bloqueado.
- Métricas acústicas continuam NÃO MEDIDAS; sem WAV autorizado e ground truth humano processado. Score oficial 92/100 preservado. Sem main/merge/Android/APK/DeX e sem alterações nos componentes estáveis protegidos.


## 10/12/2026 — lote 14K.3A-3o.4c e estado das filas

- 14K.3A-3o.4c criado: auditor candidate-only de modelo pt e FFmpeg. Coleta fingerprint do diretório, tenta identificar uma única revisão imutável do modelo no layout Hugging Face snapshots/<commit>, verifica o hash real do worker contra o manifesto e coleta versão + SHA-256 do binário FFmpeg. Rejeita manifesto online/não verificado, divergência de hash/model identity, worker sem hash e falha no probe do FFmpeg. Nunca promove para runner.
- Arquivos adicionados: tools/whisperx-aligner/audit_model_ffmpeg_candidate.py e tests/tools/test_whisperx_model_ffmpeg_candidate.py. Testes cobrem revisão identificável, revisão ausente sem inventar, hash do modelo divergente e manifesto online. A validação do parser está pendente no CI; fixture de FFmpeg usa runner simulado, portanto não é teste de FFmpeg real.
- Workflow WhisperX atualizado para executar testes do coletor de modelo/FFmpeg, snapshot runtime e auditor de licenças; os três scripts só geram evidência candidate-only. Último commit de código desta sequência: afb4a1ae5bca7658cd1c875565cb86597cd81b7e.
- A concorrência de GitHub Actions substituiu execuções pendentes antigas: auditorias #13–#17 foram CANCELLED antes de executar o job, ao serem substituídas por pushes posteriores; não são falhas de teste. Auditoria #11 (48456111277) segue em execução no checkpoint anterior; auditoria #18 (48457067712) é a fila atual no SHA mais recente.
- Windows #3433 (48456603342) segue em execução; Windows #3438 (48457067767) está pendente para o SHA mais recente. Builds #3423 e #3429 permanecem SUCCESS. Não declarar os novos lotes aprovados antes dos respectivos resultados.
- 3o.4a e 3o.4b estão implementados candidate-only, aguardando CI. 3o.4c está implementado como coletor de evidências, aguardando CI e dados reais do modelo/FFmpeg. 3o.2 licença ainda aberto: seis distribuições UNKNOWN; 3p adapter segue bloqueado.
- Métricas acústicas NÃO MEDIDAS; não há WAV autorizado + ground truth humano processado. Score 92/100 preservado. Branch exclusiva feature/ai-sync-batch-13c-current-session-guard; sem main/merge/Android/APK/DeX e sem alterações nas engines estáveis, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics ou layouts.


## Checkpoint 10/12/2026 — auditoria por wheel, snapshot e coletor de modelo/FFmpeg

- Auditoria #11/run 48456111277: **SUCCESS**. Lock candidato passou: 107 pacotes/107 wheels, instalação offline com --require-hashes, pip check e smoke CPU. Teste do parser de licença: 3 testes passaram. Auditoria dos metadados de licença leu as 107 wheels e gerou artifact compacto 16358414017 (SHA-256 f9db02b3bd7753bdc56a46f3b329c127ac803bd74559064545b726628d948831).
- Resultado do auditor de wheels: 107 examinadas; 17 distribuições têm arquivo LICENSE/NOTICE/COPYING no wheel, mas sem campo de licença no METADATA; 2 têm METADATA UNKNOWN (primePy 1.3 e pytorch-metric-learning 2.9.0); 1 não tem metadados nem arquivo identificado (tokenizers 0.22.2). Portanto 20 exigem revisão manual, mas não são 20 sem evidência: 17 têm documentos de licença dentro do wheel. O artefato atual inclui hash desses arquivos, ainda sem texto; o auditor foi ampliado para incluir excertos textuais de até 12.000 caracteres e teste correspondente.
- Os seis pacotes que antes apareciam UNKNOWN no pip-licenses (quatro pyannote + pyannoteai-sdk + torchcodec) têm arquivos LICENSE dentro das wheels. Isso é evidência concreta, mas a revisão das cláusulas/avisos e compatibilidade de redistribuição continua pendente.
- Lote 14K.3A-3o.4a: RuntimeIdentityCandidateFactory e testes adicionados. Lote 3o.4b: snapshot auditor compara pip-freeze, lock, distributions e wheel manifest, vincula hashes e exige CPython 3.11 x64 + wheels CPU. Lote 3o.4c: coletor candidate-only de revisão imutável do modelo, hash do worker e versão/hash FFmpeg.
- Build #3430/run 48456111270: SUCCESS, mas seu SHA é anterior ao RuntimeIdentityCandidateFactory; não valida esse novo código. Build #3433/run 48456603342: FAILURE por XML inválido no TimelineTests.csproj (escape literal de quebra de linha introduzido ao adicionar Compile Include); corrigido em b41492212da2864083be2ff46aec71d7c09b6164 e também removida quebra literal de Program.cs em 4f3c825057c1c79f525a97bca11fd19ea149ae7d. Build #3443/run 48457628947 aguarda validação dos arquivos corrigidos e novos testes.
- Auditoria #18/run 48457067712 continua IN_PROGRESS em resolução do ambiente; auditoria #21/run 48457447084 está PENDING no SHA e2903749d31008d5bf99c18d76a7a52284602199. Runs #19/#20 foram cancelados por pushes mais recentes antes de executar jobs; não são falhas de teste.
- Código de evidência mais recente: auditor de licença com excertos no commit 6e3bc8b5c460f99fb6ae43591272414673c86718; testes adicionais no commit aa9cb24e0a59b9d087a47f9d2d86b206169fcb39; auditoria snapshot exige Python 3.11 e worker/model candidate foi reforçado no commit e2903749d31008d5bf99c18d76a7a52284602199. Corrigidos csproj/Program após build #3433.
- Não integrar 3p ainda: licença, revisão real de modelo, FFmpeg e attestation externa permanecem gates. Métricas acústicas NÃO MEDIDAS; sem WAV autorizado + ground truth humano processado. Score oficial 92/100. Branch exclusiva; sem main/merge/Android/APK/DeX, sem alterações nas engines, player, scheduler, WordCue, sync manual/fallback, projeção/Holyrics ou layouts.


## Checkpoint complementar 10/12/2026 — lote 14K.3A-3o.4d

- 14K.3A-3o.4d implementado: WhisperXRuntimeIdentityCandidateValidator compara RuntimeId candidato recalculado com o candidato recebido e cruza model ID, hash do diretório de pesos e hash do worker com a attestation local já verificada. Falha fechada se attestation ausente, hash/modelo divergente, fingerprint stale ou candidate indevidamente marcado como elegível. Sempre mantém candidato não promovido.
- Arquivos: WhisperXRuntimeIdentityCandidateValidator.cs e WhisperXRuntimeIdentityCandidateValidatorTests.cs; TimelineTests.csproj e Program.cs atualizados. Commit 0cd6e303047b3769ea4e52231fc365ec2c1ed36a. A validação de build deste commit está na execução #3444 (48457907105), atualmente PENDING.
- Build #3433 (48456603342) falhou por literal \\n no XML do csproj. Correções aplicadas em b41492212da2864083be2ff46aec71d7c09b6164 (csproj) e 4f3c825057c1c79f525a97bca11fd19ea149ae7d (Program.cs). Build #3443 foi cancelado por push subsequente; #3444 valida o conjunto corrigido.
- Build #3430 (48456111270) SUCCESS mas anterior à implementação de 3o.4a. Build #3441 (48457446662) em execução com SHA anterior às correções de csproj/Program; #3444 é a validação atual do código final.
- Auditoria #11 SUCCESS (48456111277), 3 testes do parser passaram e as 107 wheels foram lidas. Artifact 16358414017 revela 17 LICENSE file-only, 2 UNKNOWN e 1 sem metadados/arquivo identificado. Os seis pacotes pyannote/pyannoteai/torchcodec anteriormente UNKNOWN pelo pip-licenses têm LICENSE nos wheels, mas ainda precisam de revisão humana.
- Auditoria #18 (48457067712) está em execução: resolução do runtime passou e lock candidato está sendo validado; em seguida executará testes do coletor modelo/FFmpeg, snapshot e auditor de licença. Auditoria #21 (48457447084) aguarda na fila com o snapshot Python 3.11 atualizado. Runs #19/#20 foram cancelados antes de iniciar por pushes subsequentes; não são falhas de código.
- Último código de evidência do auditor com texto LICENSE limitado a 12.000 caracteres por arquivo: commits 6e3bc8b5c460f99fb6ae43591272414673c86718 e aa9cb24e0a59b9d087a47f9d2d86b206169fcb39. O run #21 inclui essa revisão; artifact anterior não contém texto dos arquivos.
- Próximos sublotes continuam: revisão textual das licenças, confirmação da revisão imutável real do modelo, FFmpeg real e gates externos. 3p adapter permanece bloqueado. Métricas acústicas NÃO MEDIDAS; score 92/100 preservado. Branch exclusiva e proteções de main/merge/Android/APK/DeX/componentes estáveis mantidas.


## Atualização de CI — 10/12/2026 (coletor de modelo/FFmpeg e correções finais)

- Audit #18/run 48457067712: resolução WhisperX e lock candidate passaram; quatro testes do coletor modelo/FFmpeg passaram. Falhou no passo do snapshot auditor por importação: o script chama-se whisperx-runtime-snapshot-audit.py (hífen), mas o teste importava módulo underscore. Correção por importlib.spec_from_file_location no commit d6235be51ba96d837fce3ba1f4f8eb7e435a9606. Os passos de snapshot generation e licença foram skipped no run #18, portanto não foi produzido snapshot nem novo artifact com excertos.
- Audit #21/run 48457447084 (SHA e290374...) está em execução; esse SHA ainda contém o teste antigo de import e pode repetir o erro. Audit #22/run 48458120376 está PENDING no commit d6235be51ba96d837fce3ba1f4f8eb7e435a9606 e é a validação atual da correção.
- Teste do coletor modelo/FFmpeg passou em #18: 4 testes, incluindo revisão imutável encontrada, revisão ausente sem inventar, hash de modelo divergente e manifesto online. O runner FFmpeg do teste é simulado; não representa binário real do usuário.
- Build #3441/run 48457446662 falhou por csproj/Program do SHA e290374... anterior à correção; log confirma MSB4067 por texto literal dentro do ItemGroup. Correções em b414922... e 4f3c825... já estão na branch. Builds #3442–#3444 foram cancelados por pushes subsequentes antes da conclusão. Build #3445/run 48458120380 está QUEUED no SHA mais recente, incluindo csproj/Program corrigidos e 3o.4d.
- 3o.4d implementado em 0cd6e303... e coberto por TimelineTests: cruza fingerprint RuntimeId, model ID, model-directory hash e worker hash com a attestation existente; rejeita promoção prematura. Ainda não integrado ao runner. Build #3445 valida esse conjunto.
- Auditoria #11 permanece SUCCESS e comprovou 107 wheels + 3 testes do parser + inspeção de licenças. 17 LICENSE file-only, 2 UNKNOWN e 1 sem evidência no wheel; auditor atualizado para incluir excertos no próximo artifact.
- Próxima ação: acompanhar #22 e #3445; corrigir apenas erros reais do CI. Não contar cancelamentos ou builds antigos com SHA anterior às correções como validação do código atual.
- Adapter 3p permanece bloqueado por revisão legal/modelo/FFmpeg e gates de runtime. Métricas acústicas NÃO MEDIDAS; sem áudio autorizado + ground truth humano. Score 92/100 preservado; proteções de branch/layouts/componentes mantidas.


## 10/12/2026 — diagnóstico de Windows build #3445 e correção de sintaxe nos fixtures TimelineTests

- Pedido do usuário: contextualizar a compilação mais recente e avançar o máximo de lotes seguros nesta rodada.
- Branch permitida e confirmada: `feature/ai-sync-batch-13c-current-session-guard`; HEAD anterior ao registro: `9a8ef2a41bddec98ea42eee6fb5414e78d6bd155`. Nenhum trabalho em `main`, merge, Android/APK/DeX, layouts Principal/Equipe ou rotas protegidas.
- Windows build #3445 / run `48458120380`, SHA executado `d6235be51ba96d837fce3ba1f4f8eb7e435a9606`: `cloud-worker-tests` SUCCESS; job `build` FAILURE apenas em `Test cue timeline`. Build/publish, assets e motores nativos passaram até esse passo; empacotamento e uploads foram corretamente skipped após falha no teste.
- Causa comprovada pelo log: erros C# `CS1010 Newline in constant` e erros sintáticos derivados em `tests/Lyravoxen.TimelineTests/Program.cs`, linhas 1170–1515 (e o mesmo padrão em outros trechos). O teste do auditor de snapshot que motivou o commit d6235be é alteração separada; o #3445 não falhou no import do auditor.
- A auditoria #22 / run `48458120376` continuava `in_progress` na consulta, no job Windows CPU runtime; não sobrescrever nem interromper este gate com push de código. Seu SHA é d6235be... e não inclui as correções deste lote.
- Implementação planejada para esta correção isolada: converter apenas literais de teste C# que continham quebras de linha dentro de aspas comuns para raw string literal `"""`; converter `string.Join` para separador explícito `\\n`; manter intactos o texto das fixtures, asserts e semântica. Arquivo permitido: `tests/Lyravoxen.TimelineTests/Program.cs`. Fora do escopo: runtime/engines, services, worker, setup/installer, player, scheduler, cues ativos, layouts, UI, sync manual/fallback, projeção/Holyrics e Android.
- Gate: validar a sintaxe/CI Windows no SHA final; inspecionar diff e confirmar somente fixtures de teste alteradas. Não empilhar lotes dependentes enquanto a auditoria #22 ou uma CI necessária estiver ativa caso concorrência da branch cancele a execução.
- Próximos lotes independentes ainda elegíveis após gate: 14K.3A-3o.4e auditoria de consistência final de evidências runtime/licenças (sem promoção); revisar os 20 artefatos LICENSE/NOTICE pendentes e evidência FFmpeg real quando runner e arquivo estiverem disponíveis. 14K.3p adapter continua bloqueado por licença/revisão de modelo/FFmpeg/proveniência/attestation; 14K.4 precisa WAV autorizado e ground truth humano.
- Métricas acústicas continuam NÃO MEDIDAS; score oficial 92/100. CI estrutural não é sincronismo real.


## 10/12/2026 — Windows build #3445: causa raiz e saneamento isolado dos fixtures

- Pedido do usuário: contextualizar o último run e avançar o máximo de lotes seguros na rodada.
- Branch restrita: `feature/ai-sync-batch-13c-current-session-guard`; HEAD antes do commit funcional desta etapa: `0e447d038a7b81f370dfa6275a9825877267dd4e`. Sem escrita em `main`, sem merge e sem alterações Android/APK/DeX, Principal/Equipe, engines/runtimes/workers, player/scheduler/cues ativos, sync manual/fallback, layouts ou projeção/Holyrics.
- Windows build #3445 / run `48458120380`, SHA `d6235be51ba96d837fce3ba1f4f8eb7e435a9606`: cloud-worker-tests SUCCESS; build FAILURE exclusivamente em `Test cue timeline`. Build, publish, assets e engines nativas passaram antes do teste; criação/upload de pacotes foi skipped em consequência da falha.
- Log exato: `CS1010 Newline in constant` e erros C# sintáticos em cascata em `tests/Lyravoxen.TimelineTests/Program.cs`. A origem são strings de fixture com quebras de linha literais dentro de aspas comuns. Não é o import do auditor snapshot, que foi alterado no commit d6235be.
- Correção deste lote: strings multilinha de fixtures convertidas para raw string literals C#; separador de `string.Join` e entrada TXT passaram a explicitar `\\n`. Texto esperado e assertions permanecem inalterados. Único arquivo de código: `tests/Lyravoxen.TimelineTests/Program.cs`.
- Auditoria #22 / run `48458120376` estava `in_progress` no job de resolução WhisperX em Windows CPU e usa SHA d6235be; não é validação desta correção. Acompanhar seus logs separadamente.
- Critério de saída: CI Windows no SHA deste commit, TimelineTests, build e artefatos reais; revisar diff para confirmar que apenas fixtures foram alteradas. Nenhuma CI verde será interpretada como medição acústica.
- Próximos lotes: 14K.3A-3o.4e (reconciliação candidate-only de lock/snapshot/attestation); revisão humana de notices/licenças pendentes; avaliação real FFmpeg/model revision com evidências de runner. 14K.3p segue bloqueado até licenças, modelo imutável, FFmpeg e provenance/attestation estarem comprovados. 14K.4 requer WAV autorizado e ground truth humano.
- Métricas acústicas: NÃO MEDIDAS. Score funcional/acústico oficial 92/100, sem alteração.


## 10/12/2026 — Windows build #3446: segunda falha do lote de fixtures e correção de delimitadores

- Run #3446 `48459530633`, SHA `cb5510977ead77090c4df853c596da62bbcf8ffc`: `cloud-worker-tests` SUCCESS; Windows build FAILURE apenas em `Test cue timeline`. Os gates offline Windows e inferência real offline Qwen3 passaram; restore NuGet, setup Rust e cache Cargo também passaram.
- Causa comprovada no log: a conversão anterior usou raw string literal C# com delimitadores `"""` no mesmo alinhamento do conteúdo, gerando `CS8997 Unterminated raw string literal` e erros sintáticos em cascata (primeiro erro em Program.cs linha 1149). Portanto, a correção cb55109 não foi suficiente e não pode ser considerada aprovada.
- Correção proposta nesta etapa: substituir os 22 pares de delimitadores multilinha por strings verbatim C# `@"..."`, cuja sintaxe permite quebras de linha literais e preserva o texto. Manter o separador `string.Join("\\n", ...)` e a entrada TXT escapada. Escopo continua limitado a fixtures de `tests/Lyravoxen.TimelineTests/Program.cs`.
- Branch exclusiva `feature/ai-sync-batch-13c-current-session-guard`; sem tocar em main/merge, Android/APK/DeX, layouts Principal/Equipe, runtime, engines, player, scheduler, WordCue, sync manual/fallback ou projeção.
- Próxima validação obrigatória: Windows build no novo SHA e teste TimelineTests; não avançar lotes dependentes até este gate. CI estrutural não comprova sincronismo acústico. Métricas acústicas NÃO MEDIDAS; score oficial 92/100 sem alteração.
- Auditoria WhisperX #22 / run `48458120376` segue SUCCESS no SHA d6235be; ela não cobre a correção de TimelineTests.


## 10/12/2026 — Windows build #3447: diagnóstico e correção pontual da fixture JSON

- Run #3447 / `48460353893`, SHA `83f0fef7ed4307e92877bf96a606faa3779cc5f7`: `cloud-worker-tests` SUCCESS; job Windows FAILURE no step `Test cue timeline`. Build, publish, assets e motores nativos passaram; empacotamento/uploads foram skipped após a falha.
- Causa comprovada no log: erros `CS1003` em `tests/Lyravoxen.TimelineTests/Program.cs:1658`. A string verbatim C# `@"..."` continha JSON com aspas internas não duplicadas. A conversão anterior para verbatim resolveu as quebras multilinha, mas deixou este literal JSON inválido.
- Correção pontual: trocar somente a fixture JSON inline para string C# comum com aspas internas escapadas; preservar o conteúdo JSON e os asserts. Sem alteração de runtime, engine, worker, UI, layout ou comportamento de produção.
- Próximo gate: nova CI Windows deve executar `Test cue timeline` com sucesso no SHA corrigido. Não considerar o lote concluído antes desse resultado.
- Auditoria WhisperX #22 separada; não valida esta correção. Métricas acústicas: NÃO MEDIDAS; score oficial 92/100 sem alteração. CI estrutural não comprova sincronismo acústico.


## 10/12/2026 — Windows build #3448: correção da fixture JSON multilinha

- Run #3448 / `48461163173`, SHA `28d2b0de228adf9bbc8ac13a3cfb4b9f24b305a3`: `cloud-worker-tests` SUCCESS; Windows build FAILURE no `Test cue timeline`.
- Causa comprovada no log: a fixture `publicDomainJson` permanecia como string verbatim `@"..."` com aspas JSON não duplicadas e quebra de linha no literal. O ajuste anterior corrigiu a fixture CC0 inline, mas não essa fixture de catálogo.
- Correção deste lote: representar o catálogo JSON como uma string C# comum de uma linha, com aspas escapadas e `\\n` preservado como escape JSON no texto. Conteúdo semântico e asserts permanecem os mesmos. Alteração somente em `tests/Lyravoxen.TimelineTests/Program.cs`.
- Próximo gate obrigatório: CI Windows no novo SHA, especialmente `Test cue timeline`; não avançar para alterações dependentes até confirmar sucesso.
- Sem alterações em runtime, engines, worker, player, scheduler, WordCue, UI, layouts, Android/APK/DeX ou `main`. Métricas acústicas NÃO MEDIDAS; score oficial 92/100 sem alteração.


## 10/12/2026 — Pré-registro da correção da fixture OpenLyrics após CI #3449

- Pedido do usuário: avançar o máximo de lotes possível nesta rodada.
- Evidência: CI #3449 / run `48461872553`, SHA `798df91707dcc9dbda1de7b8d6edab60ef8b6820`: `cloud-worker-tests` SUCCESS; Windows build FAILURE em `Test cue timeline`.
- Diagnóstico: `tests/Lyravoxen.TimelineTests/Program.cs:1424-1436` contém fixture XML OpenLyrics declarada como string verbatim C# `@"..."`, mas atributos XML usam aspas duplas não duplicadas. Erros CS1002/CS1001/CS1003 são consequência dessa fixture.
- Intenção do próximo commit de implementação: alterar somente a representação da fixture para `string.Join("\\n", new[] { ... })` com strings C# comuns e aspas XML escapadas; preservar o XML lógico e asserts. Revisar todas as outras fixtures verbatim do arquivo para confirmar se possuem aspas internas que exigem escape.
- Arquivos planejados: somente `tests/Lyravoxen.TimelineTests/Program.cs` para implementação; depois atualizar esta retomada, memória contínua e plano de lotes com SHA/CI real.
- Proteções: nenhuma alteração em runtime, engine, worker, player, scheduler, WordCue, UI, layouts Principal/Equipe, Android/APK/DeX ou `main`. Não iniciar lotes dependentes até o gate de compilação passar.
- Estado: correção planejada, ainda não implementada neste pré-registro. Métricas acústicas NÃO MEDIDAS; score oficial 92/100 inalterado.


## 10/12/2026 — Correção implementada da fixture OpenLyrics após CI #3449

- Pré-registro realizado antes do código no commit `29dcc6871fed1189fb2be033183523b4e07df216`.
- Implementação: commit desta etapa substitui a string verbatim XML por `string.Join("\\n", new[] { ... })`, com aspas XML escapadas. O conteúdo XML e os asserts de importação permanecem semanticamente iguais.
- Revisão das demais fixtures verbatim de `Program.cs`: as outras strings multilinha verificadas não contêm atributos/aspas duplas não escapadas; mantidas sem alteração para reduzir diff.
- Escopo de código: somente `tests/Lyravoxen.TimelineTests/Program.cs`. Nenhuma alteração de produção.
- Próximo gate: Windows build completo e execução de `Test cue timeline` no novo SHA. Não considerar corrigido até CI SUCCESS.
- Métricas acústicas NÃO MEDIDAS; score oficial 92/100 inalterado.


## 10/12/2026 — rodada de consolidação das fixtures Windows #3445–#3454 (em validação)

- **Pedido do usuário:** contextualizar as seis falhas #3445–#3450 e avançar o máximo de lotes seguros por ação.
- **Branch exclusiva:** `feature/ai-sync-batch-13c-current-session-guard`; nenhum write em `main`, merge ou alteração Android/APK/DeX, layouts Principal/Equipe, runtime/engine/worker, player, scheduler, WordCue definitivo, sync manual/fallback ou projeção/Holyrics.
- **Diagnóstico dos seis runs fornecidos:** #3445–#3450 executaram com sucesso os jobs `cloud-worker-tests`; o job Windows completou restore, build/publish e verificação de assets/engines, falhando somente no step `Test cue timeline` por sintaxe de fixtures no arquivo `tests/Lyravoxen.TimelineTests/Program.cs`. O log #3450 registra CS1003/CS1026/CS1009/CS1010 em linhas 978–990; as tentativas anteriores mostraram os mesmos problemas de representação de multiline C#, JSON com aspas/quebras e XML com atributos.
- **Implementação enviada em quatro commits, apenas em Program.cs:** `92daf90a7bfbc4dcf714b6121a1f4136ee0982d0` (normalização de fixtures multilinha); `9e76c7668b6d063040d5aac3a60d05481b5d18a0` (ajuste de separadores/literais); `9e216a56944d71160fffdf2f3d66a7c992d9d50c` (escapes de newline em fixtures JSON); `e1b46e29fdf952949471d557cf96a3cc919f59e0` (codificação do texto dinâmico no payload JSON via JsonSerializer). As alterações de sequência são corretivas e não intencionam mudar o comportamento de produção.
- **Estado de CI na gravação deste registro:** #3451 / run 48463753803 / SHA 92daf90 está IN_PROGRESS; #3452 / run 48463797102 e #3453 / run 48463841838 foram CANCELLED por pushes subsequentes; #3454 / run 48463875846 / SHA e1b46e2 está PENDING. Não declarar qualquer um desses SHAs aprovado. Não enviar novo código enquanto esses gates estiverem ativos, pois a concorrência da branch executa os runs em sequência.
- O workflow `.github/workflows/windows-build.yml` usa `cancel-in-progress: false` e `paths-ignore: '*.md' '**/*.md'`. Portanto, atualizações estritamente Markdown podem documentar esta rodada sem acionar novo build nem cancelar os runs atuais; qualquer alteração fora de Markdown deve aguardar CI terminal.
- **Próxima ação:** aguardar #3451 e #3454 terminarem; revisar logs do `Test cue timeline` no SHA exato. Se falhar, corrigir somente a primeira causa de compilador demonstrada em commit único, depois aguardar novo SHA terminal. Se passar, executar revisão completa do diff/artefatos das duas variantes antes de avançar lotes funcionais.
- **Lotes técnicos pré-registrados mas bloqueados:** 14K.3A-3o.4e (reconciliação candidate-only do lock/snapshot/RuntimeId/attestation) pode avançar somente após CI de fixtures terminar; revisão humana de LICENSE/NOTICE continua pendente; 14K.3p adapter continua bloqueado por revisão de licenças/modelo/FFmpeg/runtime/provenance; 14K.4 depende de WAV vocal + instrumental autorizado e ground truth humano independente.
- Métricas acústicas: **NÃO MEDIDAS**. Score oficial permanece **92/100**. Testes/fixtures/CI estrutural não provam sincronização acústica real.


## 10/12/2026 — atualização do gate Windows #3451 (status parcial)

- Run #3451 / 48463753803 / SHA `92daf90a7bfbc4dcf714b6121a1f4136ee0982d0`: `cloud-worker-tests` terminou SUCCESS. No job Windows `build`, passaram: testes transacionais offline, verificação de inferência Qwen3 offline, NuGet restore e setup/cache do toolchain Rust. O step atual na última consulta foi `Build native adblock engine`; `Test cue timeline` ainda não havia começado. Run ainda IN_PROGRESS, sem conclusão final.
- Run #3454 / 48463875846 / SHA `e1b46e29fdf952949471d557cf96a3cc919f59e0`: continua PENDING atrás do #3451.
- Nenhum lote funcional ou alteração de produção iniciada enquanto os gates de fixtures não terminarem. Métricas acústicas NÃO MEDIDAS; score 92/100 inalterado.


## 10/12/2026 — atualização do run #3451 durante Build Windows

- Run #3451 / 48463753803 / SHA `92daf90a7bfbc4dcf714b6121a1f4136ee0982d0`: concluídos SUCCESS os testes transacionais offline, Qwen3 offline, NuGet restore, toolchain Rust, cache e Build nativo. Também passou o Build do aplicativo Windows. Na última consulta, o job estava na etapa de download/empacotamento da extensão oficial uBlock Origin Lite, sem falhas registradas; `Test cue timeline` ainda não havia começado.
- Run #3454 / 48463875846 / SHA `e1b46e29fdf952949471d557cf96a3cc919f59e0`: pendente, aguardando a execução #3451 pela fila de concorrência.
- Sem alteração de código desde o SHA e1b46e2; a branch recebeu apenas commits Markdown de continuidade, ignorados pelo workflow conforme `paths-ignore`. Não lançar novo commit de código até término dos runs ativos.
- Métricas acústicas NÃO MEDIDAS; score 92/100 preservado.


## 10/12/2026 — CI #3451 e fila #3454–#3456: resultado e correções do parser C#

- #3451 / run `48463753803` / SHA `92daf90a7bfbc4dcf714b6121a1f4136ee0982d0`: `cloud-worker-tests` SUCCESS e build principal do produto SUCCESS; testes transacionais offline, inferência Qwen3 offline, build do motor nativo e verificação de assets passaram. O único failure foi `Test cue timeline`.
- Diagnóstico detalhado do log #3451: ainda havia fixtures C# multilinha comuns em linhas 828–912 (clipboard, catálogo JSON, LRC, SplitStanzas, FullLyrics), além de delimitadores incorretos de raw strings em Vagalume e OpenLyrics. O compilador apontou CS1003/CS1026/CS1010 e CS9000 no arquivo `Program.cs`. São erros de sintaxe de fixtures; não houve failure no produto/engine.
- #3454 / run `48463875846` / SHA `e1b46e29fdf952949471d557cf96a3cc919f59e0`: `cloud-worker-tests` SUCCESS; build Windows está em execução na última consulta. O gate `Test cue timeline` ainda não tem resultado terminal.
- #3455 / run `48464463866` / SHA `854134e312b78628b8836048e49fe61dbe0786be`: CANCELLED por chegada de correção subsequente; não contar como sucesso/falha.
- #3456 / run `48464587809` / SHA `e2159c8ffa29f8c1c8bfba609355597cb7b09dda`: PENDING na última consulta; contém reparo consolidado das fixtures e escapes, somente em `tests/Lyravoxen.TimelineTests/Program.cs`.
- Mudanças do lote em andamento: reduziram strings multilinha C# frágeis para `string.Join("\\n", ...)`, JSON estruturado via `JsonSerializer.Serialize`, e XML de OpenLyrics formado em linhas com aspas corretamente escapadas. Assertions/semântica pretendidas preservadas; aguarda validação compilador/teste real.
- Branch recebeu commits docs-only de continuidade `bdee9c6`, `75bc3e9` e `564f23f`, ignorados pelo workflow por `paths-ignore`. HEAD de código do reparo corrente é `e2159c8`; nenhuma alteração em produção.
- **Próximo gate:** concluir #3454 e #3456 no SHA exato; revisar o primeiro erro de compilador, se existir. Não iniciar 14K.3p ou 14K.4 antes dos gates técnicos/legais e corpus autorizado.
- Métricas acústicas **NÃO MEDIDAS**; score oficial **92/100** preservado. Build/fixture green não significa alinhamento musical real.


## 10/12/2026 — atualização de fixtures / runs #3454–#3459

- #3454 (run `48463875846`, SHA `e1b46e29fdf952949471d557cf96a3cc919f59e0`) finalizou com FAILURE somente no step `Test cue timeline`; `cloud-worker-tests` SUCCESS. O compilador ainda apontou fechamento duplicado após fixture WhatsApp (cascata CS1022/CS1010 etc.) e literal Vagalume declarado como `const string` com inicializador `string.Join` (não constante), além de raw string em outra fixture.
- #3455 (`48464463866`, SHA `854134e`) CANCELLED; #3457 (`48465044610`, SHA `e8c4f45`) CANCELLED; #3458 (`48465061562`, SHA `67444f1`) CANCELLED por pushes de correção subsequentes. Cancelled não representa falha funcional nem aprovação.
- #3456 (run `48464587809`, SHA `e2159c8ffa29f8c1c8bfba609355597cb7b09dda`) está IN_PROGRESS; `cloud-worker-tests` SUCCESS. Última consulta: build Windows está em `Build native adblock engine`, 13 etapas anteriores SUCCESS e nenhuma falha; `Test cue timeline` ainda PENDING.
- #3459 (run `48465255105`, SHA `6e6fe204e98603e1d96fda14114f6dbdf4859974`) PENDING na última consulta. Commit removeu de forma verificada exatamente um `});` duplicado imediatamente antes de `var chat = SongRequestStore.MessagesToJson(android);` e substituiu `const string lyricsBody = string.Join(...)` por `var lyricsBody = string.Join(...)`. O arquivo foi relido após o commit; não afirmar aprovação antes do CI.
- Os commits de código de fixtures continuam limitados a `tests/Lyravoxen.TimelineTests/Program.cs`; nenhum arquivo de produção, Android/APK/DeX, layouts Principal/Equipe ou `main` foi alterado. As correções anteriores nem sempre foram completas; preservar este histórico de tentativa/erro.
- **Próximo passo imediato:** esperar #3456 (em andamento) e #3459 (pendente) terminar; conferir logs do step `Test cue timeline` no SHA exato. Se #3459 falhar, corrigir primeiro erro demonstrado em um único commit, validar que a alteração ficou na branch e aguardar o workflow. Não enviar novos lotes de código durante o gate.
- Próximos lotes funcionais continuam bloqueados até testes Windows passarem: 14K.3A-3o.4e candidate-only audit; depois revisão humana das licenças/NOTICE; depois 14K.3p adapter local somente após licença, modelo, FFmpeg e runtime/provenance; 14K.4 requer WAV vocal+instrumental autorizados e ground truth humano independente.
- Métricas acústicas: **NÃO MEDIDAS**. Score oficial: **92/100**. Build verde não prova sincronização musical real.


## 10/12/2026 — resultados #3456 e novo gate #3459–#3463

- #3456 / run `48464587809` / SHA `e2159c8ffa29f8c1c8bfba609355597cb7b09dda`: `cloud-worker-tests` SUCCESS; job Windows falhou somente no step `Test cue timeline`. Erros identificados em torno de 790–804: fixtures manuais por toque com strings comuns contendo quebras físicas de linha; corrigidas para `string.Join("\\n", ...)`.
- #3457 (run `48465044610`) e #3458 (run `48465061562`) CANCELLED quando correções subsequentes foram submetidas; não são resultados de teste.
- #3459 / run `48465255105` / SHA `6e6fe204e98603e1d96fda14114f6dbdf4859974`: `cloud-worker-tests` SUCCESS (23/23); job Windows atualmente in_progress; aguardando início/execução do build.
- #3460 (run `48465617831`) e #3461 (run `48465651175`) CANCELLED pelas correções seguintes.
- #3462 / run `48465699175` / SHA `2581da4af73a02f7cef7e2ade30e78b628104fe4`: CANCELLED por novo push.
- #3463 / run `48465756087` / SHA `4d585507abd254f012506d9226e99c22cf4b9e34`: PENDING; contém reparos adicionais detectados em auditoria estática de fixtures multilinha nas regiões 501–507 e 639–646.
- Auditoria textual estática após #3463 não detectou outros inícios de strings C# comuns multilinha nos padrões pesquisados; literais `@"..."` restantes são verbatim multilinha deliberados e não foram alterados. A auditoria é auxiliar, não substitui compilação C#.
- Próxima ação: não enviar outro commit de código até o job Windows #3459 terminar e #3463 ser validado; ler logs do step `Test cue timeline` e aplicar correção mínima comprovada por diagnóstico.
- Código limitado a `tests/Lyravoxen.TimelineTests/Program.cs`; nada de produção/Android/DeX/layouts foi alterado. Nenhum merge/main.
- Os lotes 14K.3A-3o.4e/14K.3p/14K.4 continuam na sequência de gates já definida; não foram executados nesta janela por causa da falha dos testes.
- Métricas acústicas NÃO MEDIDAS; score oficial preservado em 92/100.

## 10/12/2026 — estado final da rodada de fixtures / #3464 e HEAD c6ef418

- #3464 / run `48466378082` / SHA testado `6d5a876eae24f88dc6a9fd3b827c3f9874d2369b`: `cloud-worker-tests` SUCCESS (23/23), incluindo C# static checks, worker payload, auditorias WhisperX/Qwen3 e Playwright (formulário público 25 OK/0 falhas; página mobile 221 OK/0 falhas). Build Windows passou pelo motor nativo, Build do app e assets; falhou exclusivamente em `Test cue timeline` com `CS1514 { expected` na linha 805 do `Program.cs`.
- Diagnóstico: a falha era uma construção sintática do bloco de fixture Android/WhatsApp logo após as fixtures de toque. O trecho foi reescrito por limites exatos `var android` → `var chat`, sem alterar as assertions. Novo commit `c6ef418ecd9f100e17426a571fda2d1c9fc0b612`; leitura direta do SHA confirmou bloco completo com fechamento `});` e continuação `var chat`.
- Estado de CI: até a última consulta, Actions listava #3464 como run mais recente (falha) e não apresentava run associado ao SHA `c6ef418`. Branch HEAD confirmado em `c6ef418`; **gatilho de CI ainda sem confirmação**. Não declarar correção compilada ou aprovada até execução Windows em SHA c6ef418 terminar.
- Correções anteriores deixaram resíduos em tentativas intermediárias; conservar a trilha de commits e as falhas/cancelamentos como histórico, sem contar cancelled como aprovação. Commits de código exclusivamente em `tests/Lyravoxen.TimelineTests/Program.cs`; sem produção, Android/APK/DeX, layouts Principal/Equipe, `main` ou merge.
- Próxima ação: verificar o workflow associado ao SHA `c6ef418` ou, se o trigger não ocorrer, conferir o motivo antes de iniciar novo run. Depois, revisar o `Test cue timeline`; se ainda falhar, corrigir somente o erro demonstrado. Não abrir lote 14K.3p/14K.4 sem passar o gate.
- Lotes seguintes permanecem: 14K.3A-3o.4e candidate-only lock/snapshot/runtime identity/attestation; revisão humana de LICENSE/NOTICE; 14K.3p adapter local apenas após licenças/modelo/FFmpeg/provenance; 14K.4 com gravações autorizadas vocal+instrumental e ground truth humano independente.
- Métricas acústicas **NÃO MEDIDAS**; score oficial **92/100**. CI estrutural e fixtures não provam sincronização musical real.

## 10/12/2026 — pré-execução rodada automática 02: corrigir fixture JSON do Vagalume

- Pedido: retomar somente nesta branch, resolver o gate Vagalume antes dos lotes 14K.3A-3q/3r/3s/3t; preservar main, Android/APK/DeX e layouts Principal/Equipe.
- Estado real: HEAD `498b062fafdf7bfc94679d661277b423e9511dba`; #3473 (`48473025686`), #3474 (`48473048191`) e #3475 (`48474815296`) todos FAILURE. #3475 testou SHA `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`.
- Logs completos do job Windows `148908535394` confirmam que Restore/Build/assets/native bundle passaram; `Test cue timeline` falhou na linha 998 em `vagalume: aceita versão ao vivo do mesmo nome`. A bateria anterior passou até a rejeição de música aproximada com outro nome.
- Causa concreta identificada no teste: os casos aproximados constroem JSON concatenando `lyricsBody` diretamente entre aspas, mas a letra contém quebras de linha reais. O JSON fica inválido. O caso exato usa `JsonSerializer.Serialize` e passa. A falha é da fixture, não evidência de defeito na regra de sufixo do parser.
- Plano desta execução: registrar esta pré-execução; alterar somente os fixtures aproximados em `tests/Lyravoxen.TimelineTests/Program.cs` para serializar objetos com `JsonSerializer.Serialize`; preservar os casos positivo/negativos; aguardar CI no SHA resultante. Nenhum teste local está disponível nesta execução; CI será a validação.
- Lotes seguintes continuam bloqueados até CI Windows terminal SUCCESS. 14K.4 continua sem corpus autorizado/ground truth humano; sincronismo acústico real NÃO MEDIDO; score oficial 92/100 não muda.


## 10/12/2026 — rodada automática 02: correção das fixtures Vagalume enviada

- Preflight confirmou HEAD anterior `498b062fafdf7bfc94679d661277b423e9511dba` e a branch autorizada. Os runs #3473 (`48473025686`), #3474 (`48473048191`) e #3475 (`48474815296`) existem e terminaram FAILURE.
- Logs completos de #3475: job Windows `148908535394`; Build, validação de assets e bundle nativo SUCCESS; `Test cue timeline` FAILURE na assertion Ao Vivo (Program.cs:998); packaging/ZIP/installer/artifacts foram skipped. O restante da bateria anterior à assertion falhou? Não: casos exato, inexistente, nome aproximado diferente passaram.
- Diagnóstico preciso: a fixture de respostas `aprox` concatenava `lyricsBody` contendo quebras de linha literais dentro de uma string JSON, produzindo JSON inválido. O caso `exact` já usa `JsonSerializer.Serialize` e passa. A evidência aponta para defeito no teste, não para o parser de produção.
- Pré-registro feito antes do código em quatro arquivos, commits: `cc566446ad1b775065d1fcba2cd00ae4ab4bb866` (retomada), `3c6b7b445fb0530383e7bc32a856c28f8fa03c8a` (memória), `7be0d69da5761cc2564ff2db1168532731ddbda3` (requisitos/lotes), `3b85a3febf81be3c638be75953d7b873255d4594` (fila).
- Correção isolada enviada em `e38384517a2b4bc0721e399d55549ed2f4ab9425`: somente `tests/Lyravoxen.TimelineTests/Program.cs`; fixtures aproximadas agora serializam objetos com `JsonSerializer.Serialize`, incluindo casos negativo, Ao Vivo, Acústico, texto extra e sufixo inválido. `VagalumeLyricsService.cs` não foi alterado.
- CI #3476 / run `48482635254` confirmou push no SHA `e38384517a2b4bc0721e399d55549ed2f4ab9425` e estava QUEUED na consulta. Nenhum novo commit de código será empilhado antes do resultado terminal e leitura dos logs.
- Lotes 14K.3A-3q/3r/3s/3t permanecem aguardando recuperação do gate Vagalume. 14K.4 bloqueado por ausência de gravações autorizadas e ground truth humano independente. Métricas acústicas reais NÃO MEDIDAS; score oficial 92/100 inalterado.
- Restrições preservadas: somente esta branch; sem main/merge/Android/APK/DeX; layouts Principal/Equipe e motor de sincronismo preservados; IA geral online-only sem remover dependências compartilhadas.


## 10/12/2026 — pré-execução rodada 03: remover fixture Vagalume JSON manual remanescente

- Pedido atual: continuar somente na branch `feature/ai-sync-batch-13c-current-session-guard`, resolver gate Vagalume, avançar lotes sequenciais sem empilhar commits sobre CI ativa e registrar cada marco.
- Preflight confirmado: branch autorizada; HEAD documental observado `5ecc8578ed636aabc56fd6e182bd339efadd8059`. CI #3476 / run `48482635254`, SHA `e38384517a2b4bc0721e399d55549ed2f4ab9425`, terminou FAILURE. Jobs: `cloud-worker-tests` SUCCESS; `build` FAILURE. Restore, Build, assets, bundle nativo e testes anteriores passaram; falhou somente a etapa `Test cue timeline`.
- Logs completos do job Windows `148934507782` demonstram que os testes Vagalume novos passaram: resposta exata, música inexistente, rejeição de outro nome, Ao Vivo, Acústico e rejeição de texto extra após sufixo. A falha mudou para a assertion antiga `vagalume: aceita o mesmo nome com sufixo`, em `tests/Lyravoxen.TimelineTests/Program.cs:1006`.
- Causa concreta: ainda existe um teste legado que constrói JSON por concatenação e injeta `lyricsBody` com quebras de linha literais; o helper novo `VagalumeApproxPayload` já serializa corretamente. Plano: substituir somente esse caso legado por chamada ao helper, preservando sua intenção e nome de teste; não alterar o parser de produção.
- Arquivo de código planejado: `tests/Lyravoxen.TimelineTests/Program.cs`. Após o commit de pré-registro, alterar apenas essa linha, conferir diff, enviar um único commit e aguardar CI terminal no SHA exato antes de avançar.
- Sem alterações em `main`, merge, Android/APK/DeX, layouts Principal/Equipe, player, scheduler, cues, timeline ativa ou projeção/Holyrics. IA geral online-only; não remover dependências compartilhadas do motor musical.
- 14K.3A-3q continua aguardando gate Windows SUCCESS; 3r/3s/3t permanecem na fila. 14K.4 segue bloqueado sem gravações autorizadas e ground truth humano independente. Métricas acústicas reais NÃO MEDIDAS; score 92/100 não muda.


## 10/12/2026 — comando operacional noturno atualizado

- Ordem expressa do usuário: manter progresso do Lyravoxen sem depender de novos comandos dele durante a madrugada/manhã.
- Automação existente atualizada com sucesso: **Lyravoxen — avanço noturno**, ID `6b1a2f25434c81919dc9b6ea595d6aca`, ativa em `America/Maceio`, oito execuções horárias programadas de 04:00 a 11:00 inclusive, iniciando em 11/12/2026 às 04:00.
- Prompt persistente atualizado: cada rodada deve executar trabalho concreto, não apenas preflight; se CI bloquear mudanças no gate ativo, deve avançar auditorias e documentação independentes sem tocar nos arquivos/contratos em validação; seguir 14K.3A-3q, 3r, 3s, 3t e 14K.4 condicionado a corpus autorizado/ground truth; registrar cada marco e preparar a retomada sem depender de nova mensagem.
- Limite técnico não removido: automações têm frequência máxima de uma execução por hora e não permanecem em execução entre rodadas. Portanto, há oito oportunidades automáticas na janela, não um processo contínuo nem garantia de que cada rodada concluirá build ou todos os lotes. Não prometer execução ininterrupta.
- Gate de código vigente no momento deste registro: CI #3477 / run `48487725881`, SHA `eacc6f3b4574c9d1bb9d3c2623902d39f118b19f`, ainda em andamento na última consulta. Não empilhar commits de código sobre ele.
- Restrições mantidas: branch `feature/ai-sync-batch-13c-current-session-guard` apenas; sem main/merge/Android/APK/DeX; preservar Principal/Equipe e funções aprovadas; IA geral online-only, motor musical sem remoção de dependências compartilhadas; sincronismo acústico real não medido, score oficial 92/100.
