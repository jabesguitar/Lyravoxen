# Roteiro mestre — aceleração de testes, sincronismo e skills

> Protocolo obrigatório: leia primeiro [AGENTS.md](../AGENTS.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md) e [comando de retomada](COMANDO_RETOMADA_LYRAVOXEN_IA_OFFLINE_ONLINE.md). Este plano registra propostas aprovadas pelo usuário, mas cada integração técnica continua sujeita aos gates de compatibilidade, licença, custo e qualidade.

## Objetivo
Acelerar o desenvolvimento sem regressões, acrescentando automação em múltiplos ambientes, skills versionadas para agentes e avaliação comparativa de tecnologias de áudio. Preservar o trabalho existente e provar ganhos antes de substituir qualquer motor.

## Decisões do usuário
- Usar plataformas de testes em vários aparelhos/ambientes quando forem viáveis e acelerarem o projeto.
- Implementar tecnologias e skills de sincronismo quando forem excelentes para a arquitetura e apresentarem ganho comprovado.
- Implementar skills de agente de IA úteis para testes, diagnóstico e avaliação.
- Registrar roteiro, comandos, propostas, decisões, resultados e pendências no GitHub para que a última compilação/retomada recupere a continuidade.

## Guardrails
- Não alterar `main`, não fazer merge e não misturar Principal/Equipe.
- Não alterar Android/APK/DeX neste ciclo.
- Não redesenhar layouts, não alterar UI/XAML, player, cues, timeline ativa ou comportamento estável sem autorização específica.
- Não substituir engines/modelos atuais por conveniência. Novos motores começam em benchmark isolado ou shadow mode.
- Não contratar/ativar serviços pagos nem consumir créditos cloud sem aprovação explícita.
- Não enviar gravações, letras ou dados privados a serviços de terceiros sem autorização.
- Diferenciar testes de compilação, sintéticos, UI, hardware físico e acústica real.
- Não atribuir percentuais funcionais sem evidência correspondente.

## Mapa de execução

### Lote A — Fechar o bloqueador 14.3B (imediato)
1. Inspecionar `ChromaSubsequenceAligner` e `ChromaSubsequenceAlignerTests`.
2. Reproduzir os dois casos: múltiplas janelas/transposições da mesma ocorrência e duas ocorrências temporais distintas com scores iguais.
3. Definir identidade temporal de ocorrência e agrupamento/deduplicação sem eliminar alternativas reais.
4. Calcular margem top-1/top-2 entre grupos de ocorrências independentes.
5. Manter abstention/NeedsReview quando duas ocorrências independentes forem indistinguíveis.
6. Rodar TimelineTests e CI Windows; registrar log e SHA. Não aceitar apenas compilação.

### Lote B — Skills versionadas para agentes
Criar skills locais em `.agents/skills/`:
- `audio-sync-evaluation`: benchmark acústico, métricas, corpus autorizado, abstenção e comparação de engines.
- `device-farm-testing`: matriz de aparelhos/OS, automação, coleta de evidências, privacidade e custo.
- `ci-failure-triage`: localizar primeiro erro causal, separar falha de código/runner/rede, impedir pushes que cancelem jobs úteis.
- `tool-and-model-audit`: manutenção, licença, hashes, dependências, segurança, custo, benchmark e rollback.
Cada skill terá SKILL.md com gatilhos, entradas, passos, saídas, critérios de aceitação e proibições. São instruções de agente; não alegar que são modelos instalados.

### Lote C — Automação desktop/web
- Playwright já existe no workflow para formulário público e página remota mobile; manter e ampliar regressões de navegação/fluxos sem confundir página web mobile com app Android nativo.
- Avaliar FlaUI para o aplicativo WPF .NET 8 no runner Windows. Começar com smoke tests não destrutivos: iniciar app, verificar janela, navegação principal, ausência de crash e encerramento limpo.
- Job Windows UI separado/opt-in para evitar alongar ou fragilizar o build de release. Capturar screenshot/log e versionar os resultados.
- WinAppDriver apenas se FlaUI não cobrir requisito real; verificar manutenção antes.

### Lote D — Dispositivos reais e matriz de hardware
- Mobile: Appium/Maestro e farms somente se houver pacote Android/iOS ativo e autorizado. Não adicionar Detox (React Native) à stack WPF.
- Desktop: matriz de Windows 10/11, resoluções, escala DPI, CPU Intel i5 e Xeon, RAM e áudio; automatizar o que for possível e manter teste físico para áudio/latência.
- POC opcional: AWS Device Farm ou BrowserStack, comparar custo, aparelhos disponíveis, integração CI, logs e privacidade. Nenhuma assinatura/compra sem consentimento.
- Se não houver build instalável compatível, não criar integração vazia; registrar bloqueio.

### Lote E — Benchmark de tecnologias de sincronismo
- Baseline: motores atuais WhisperX/mVocalToolkit/Turbo-Lyrics e contratos existentes, preservados.
- Candidatos: MFA, librosa, madmom, DTW (DTAIDistance/tslearn), mir_eval, Qwen3-ASR/ForcedAligner já registrados no comando, e separação vocal licenciada.
- Essentia só após revisão da licença AGPL-3.0; stable-ts não como dependência central (arquivado); Demucs upstream arquivado/sem manutenção ativa, auditar forks e pesos.
- Corpus: gravações PT-BR cantadas autorizadas, voz solo, banda, backing vocals, ao vivo, refrões repetidos, transposição, andamento alterado, intro/outro e instrumental sem voz.
- Métricas: WER/CER, erro temporal mediano/P95/máximo, drift, cobertura, top-1/top-2, margem, precisão de ocorrência, taxa de abstenção e custo/tempo/RAM/CPU.
- Promover somente candidato que melhore baseline em holdout, com licença compatível, proveniência verificável e fallback. Nenhum timestamp fake ou sintético conta como prova acústica.

### Lote F — Integração gradual e portabilidade
1. Equipe primeiro; validar CI e evidências.
2. Comparar diffs e portar seletivamente para Principal/Original-left, preservando diferenças próprias.
3. Confirmar CI e artefatos de cada variante.
4. Atualizar RETOMADA_ATUAL, MEMORIA_CONTINUA e comando de retomada após cada marco.

## Critérios de conclusão
- 14.3B: dois cenários opostos passam (deduplicação da mesma ocorrência; abstenção para ocorrências distintas equivalentes).
- Skills: arquivos versionados, instruções acionáveis e teste/revisão por agente; não confundir com engines.
- UI desktop: smoke test FlaUI real em runner Windows com evidências; não apenas build.
- Device farm: POC executada com dispositivo/build real, custo e evidências; ou bloqueio claramente documentado.
- Sincronismo: benchmark holdout com áudio cantado autorizado e relatório reproduzível.
- Integração: CI verde, diff restrito, fallback preservado, nenhum layout ou função estável regredida.

## Estado inicial deste roteiro — 10/12/2026
- #3540 e #3541 falharam no mesmo teste 14.3B de ambiguidade; detalhes em [catálogo de toolchain](TESTING_E_AI_TOOLCHAIN_CATALOG_2026-12-10.md).
- Playwright já está instalado no job cloud para testes do formulário e página remota.
- App Windows é WPF `net8.0-windows`; FlaUI é o candidato coerente para desktop.
- Nenhum farm externo está contratado/integrado; nenhum custo foi autorizado.
- Nenhum motor novo foi promovido; baseline deve ser preservado.
- Skills locais ainda serão criadas após este registro de plano.

## Regra operacional de aceleração
Em cada pedido de avanço, executar o maior número possível de lotes independentes e seguros. Paralelizar somente tarefas sem conflito de arquivos, branches, dependências ou recursos. Não fazer commits simultâneos na mesma branch quando workflow usa `cancel-in-progress: true`; concluir/inspecionar uma execução antes de enviar o próximo push útil. Nunca pular a leitura dos logs nem declarar conclusão sem evidência.


## Atualização de execução — 10/12/2026
- Quatro skills locais foram criadas em .agents/skills/ (audio-sync-evaluation, device-farm-testing, ci-failure-triage, tool-and-model-audit).
- FlaUI 5.0.0 foi integrado ao projeto de smoke test WPF .NET 8 e ao job isolado pós-build Equipe. Ainda aguarda CI verde; três execuções iniciais (#3542–#3544) foram canceladas por pushes subsequentes. #3545 executava SHA anterior à correção do fixture 14.3B.
- O fixture 14.3B foi corrigido para deslocar a segunda cópia temporal, preservando monotonicidade; commit 74481503353c7d03c8d3f6f93feb0aff6c69448f, validação CI pendente.
- Não ativar farm comercial ainda. Primeiro provar FlaUI e ampliar matriz Windows local/CI; Device Farm/BrowserStack seguem como POC sujeita a consentimento de custo e dados.


## CI status checkpoint
- #3545 and #3546 were cancelled by subsequent commits before validating the new harness.
- #3547 / run 48633083802 is the first active candidate containing the FlaUI smoke test and corrected monotonic ambiguity fixture, SHA 1f8502b3ed9af041b773af11dc0cac243706c813. Await terminal results. Do not push further commits while it runs because the workflow cancels in-progress runs on the same branch.

 
## Atualização 10/12/2026 — execução paralela e sincronismo 14.3A/B/C

- Pipeline Equipe agora executa em paralelo: cloud-worker-tests, Playwright do Controle Remoto/formulário e sync-engine-tests (Ubuntu 24.04 + Windows). O build Windows aguarda os três gates. Desktop UI smoke FlaUI é job isolado após o build.
- Concorrência identificada por branch + SHA, `cancel-in-progress: false`; commits diferentes não cancelam uma validação ativa.
- CI #3550 (48637672937) SUCCESS completo, incluindo FlaUI com janela Principal do app, versão 1.1.0.0, e três artefatos.
- CI #3552 (48639158067): sync-engine-tests SUCCESS em Ubuntu e Windows; cloud SUCCESS; Playwright instalação Chromium falhou por HTTP 403 no repositório apt da Microsoft; build skipped.
- 14.3A/B/C: mapper de referência, identidade de ocorrência/seção, interpolação sem extrapolação, chroma subsequence com NMS de janelas sobrepostas, transposição, abstenção em repetição distinta, extração WAV PCM sintético. Todos os testes passaram nos dois OS.
- 14.3D pendente: corpus autorizado vocal + instrumental, avaliação holdout, mediana/P95/máximo/drift e confiança lexical/acústica separadas.
- 14.3E pendente: integração shadow/preview e paridade do Controle Remoto/Ajuda, sem promover cues ou projeção automática antes da validação real.

 
## 10/12/2026 — Equipe e Principal validadas; próximo sublote 14.3D

- CI #3553 / 48639551234 / SHA e6b3e2635e8e9c793860eeffb534850445b08171: SUCCESS completo. Cloud, Playwright do Controle Remoto/formulário, sync-engine-tests Ubuntu 24.04 e Windows, build Windows e FlaUI Equipe passaram.
- CI #3554 / 48640417149 / SHA 9682f417cf263f0264af4729921b9ce18ed5785e: SUCCESS completo na branch Principal. Cloud, Playwright, sync-engine-tests Ubuntu/Windows, build e FlaUI Principal passaram. Janela `Lyravoxen | Estúdio de Letras`, versão 1.1.0.0.
- Artefatos Principal #3554: Windows x64 ID 16453837056 (88,260,194 bytes); portable ID 16452433795 (88,256,305 bytes); installer ID 16452209078 (62,720,099 bytes). Não expirados.
- CI #3555 (Equipe) e #3556 (Principal) validam upgrades de GitHub Actions para Node24; em andamento na última consulta. Todos os gates de teste e build passaram até agora; FlaUI Equipe e o build/instalador Principal estão em andamento.
- 14.3A/B/C já está testado nos dois OS e nas duas linhas. Próximo sublote 14.3D: PlaybackReferenceAlignmentService para transformar segmentos temporais da gravação vocal em âncoras do playback instrumental, usando busca cromática por segmento, janelas de busca opcionais e restrição monotônica entre segmentos. Resultado permanece NeedsReview e não cria WordCue/projeção.
- Testes 14.3D previstos: dois segmentos únicos com offsets diferentes; repetição ambígua deve abster; janela de busca explícita deve desambiguar; playback fora de ordem deve rejeitar; interpolação sem extrapolação.
- Ainda falta 14.3E: avaliação com gravações autorizadas reais, holdout e métricas median/P95/max/drift/confiança; depois integração shadow/preview e paridade de controles no Controle Remoto + Ajuda. WAV sintético não prova sincronismo real.
- Preservar layouts, não alterar main, não fazer merge, não alterar Android/APK/DeX.
