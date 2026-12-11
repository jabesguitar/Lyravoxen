# Lyravoxen — protocolo OpenHands, continuidade e aceleração noturna

> Protocolo obrigatório: leia `AGENTS.md` antes de qualquer execução ou alteração. Este documento complementa — não substitui — `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e `docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md`.

## 1. Objetivo aprovado pelo usuário
Manter um executor OpenHands na nuvem para avançar o máximo de micro-lotes seguros do Lyravoxen entre 01:00 e 10:30 (America/Maceio), sem depender de comandos humanos entre execuções. Ao receber uma compilação do usuário em uma conversa futura, o assistente deve identificar o último estado real e continuar sem repetição.

## 2. Regras de execução
- Repositório: `jabesguitar/Lyravoxen`.
- Branch principal de trabalho: `feature/ai-sync-original-left`.
- Branch Equipe: `feature/ai-sync-equipe-right`, somente portagem seletiva após validação Principal.
- Proibido: `main`, merge, mistura de layouts, Android/APK/DeX, player, scheduler, timeline/cues ativos, projeção/Holyrics, sync manual e fallback.
- Ler antes de trabalhar: `AGENTS.md`, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/PLANO_CONCLUSAO_ACELERADO_5_6H.md` e documentos apontados pela retomada.
- Preservar os ativos certificados, principalmente sampler Lotes 61–63 e CI #3615. Não repetir testes verdes sem motivo técnico documentado.
- Não inventar lotes, percentuais, evidências, áudio autorizado, anotações, hardware ou resultados.
- Score acústico permanece 92/100 até validação adjudicada real.

## 3. Janela de aceleração
- Fuso: `America/Maceio`.
- Cron: `0,8,16,24,32,40,48,56 1-10 * * *`.
- Oportunidades a cada 8 minutos, das 01:00 às 10:56. A janela autorizada para editar termina às 10:30.
- A execução iniciada às 10:24 deve terminar ou reverter seu patch antes de 10:30.
- Execuções às 10:32, 10:40, 10:48 e 10:56: somente leitura/no-op e relatório.
- Timeout de cada execução: 360 segundos (6 minutos).
- Cada sessão pode concluir no máximo um micro-lote. As 76 ocorrências são oportunidades, não garantia de 76 commits ou builds.
- Sessões são novas a cada disparo: recuperar estado do GitHub, não confiar em memória volátil.
- Não permitir concorrência na mesma branch; não empilhar commits enquanto CI serializada estiver ativa.

## 4. Comando de aceleração — instrução ao agente
1. Confirmar hora local, janela, branch, HEAD, árvore limpa e runs ativos.
2. Ler os documentos obrigatórios e identificar a próxima pendência real ainda aberta.
3. Priorizar 14F.1: integrar o fluxo existente do AI Studio/caller/worker com vocal stem + referência instrumental, extração temporal de chroma existente, identidade de sessão e proveniência; resultado candidate-only/NeedsReview.
4. Fazer o menor patch aditivo e reversível possível, sem criar motor/serviço duplicado.
5. Executar somente gates impactados que caibam no timeout; nunca declarar validação sem execução real.
6. Registrar intenção e arquivos planejados antes de implementação; atualizar memória/retomada antes do commit funcional.
7. Depois de um micro-lote concluído e validado, retomar imediatamente a próxima pendência independente já documentada, sem esperar comando do usuário.
8. Se bloqueado por insumo externo, registrar motivo e avançar outra pendência independente; não simular áudio, anotação, trust anchor ou hardware.
9. Encerrar cada run com resumo de lote, commit/SHA, testes, CI, resultado, bloqueios e próxima ação.
10. Se o tempo acabar ou a validação não couber, reverter patch incompleto ou deixar explicitamente não concluído; não publicar código parcial como funcionalmente validado.

## 5. Prioridade técnica e reutilização
Reutilizar, após auditar call sites: `VocalPlaybackIncrementalSessionOrchestrator`, `PlaybackReferenceAlignmentService`, `ChromaSubsequenceAligner`, `AutonomousAlignmentOrchestrator`, `MVocalToolkitTrustedHostComposition`, `WhisperXForcedAlignmentClient`, `TurboLyricsLocalService`, `LocalAudioFingerprintService.ExtractTemporalChromaFrames`, WhisperX, mVocalToolkit, Whisper.NET, Qwen3-ASR, FFmpeg, librosa, chroma/DTW e vocal separation.

Comparar tokens, limites, confiança lexical/acústica, cobertura, drift, mediana/P95/máximo e proveniência. Não fazer média cega de timestamps. Sem gravações reais autorizadas, duas anotações independentes e holdout, manter NOT VALIDATED/NeedsReview e não gerar cues ou projeção automática.

## 6. Continuidade para a conversa seguinte
Quando o usuário enviar uma compilação:
- Consultar o GitHub para encontrar o run mais recente e o HEAD atual das branches.
- Confirmar SHA, run ID, jobs, artefatos e logs.
- Comparar com este documento, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.
- Identificar exatamente o último lote validado e a próxima pendência aberta.
- Não repetir fases, testes ou decisões já documentadas.
- Atualizar os documentos no GitHub com os novos resultados reais antes de afirmar que o checkpoint foi preservado.

## 7. Estado e limitações da automação
- O arquivo corrigido de importação deve se chamar `openhands-lyravoxen-nightly-10h30-corrigida.automation.json`.
- A configuração antiga deve ser desativada antes de ativar a nova; não manter duas automações concorrentes.
- Importação do JSON não prova ativação. Estado Active não prova que um run iniciou. `Automation dispatched` não prova commit/CI. Confirmar histórico de runs do Canvas e commits/Actions no GitHub.
- Em 11/12/2026, a captura do usuário mostrou `Disconnected (check URL or network)` na conversa do Canvas. Diagnosticar backend/URL/rede e consultar logs do serviço. Não confundir falha de chat com prova de falha ou sucesso do agendador.
- O arquivo JSON corrigido ainda precisa ser importado/ativado e uma execução real precisa ser observada. Não afirmar que foi aplicado até confirmação.

## 8. Registro cronológico
A solicitação, configuração-alvo, evidências e próxima ação desta etapa também estão registradas em `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md`, com data de 11/12/2026.


### Diagnóstico adicional do backend OpenHands — 11/12/2026
- Railway confirma a variável `LOCAL_BACKEND_API_KEY` definida no serviço (o valor foi mantido oculto e não deve ser exposto em chat/Markdown).
- Logs do deployment `1989c814-3d93-40ae-8d92-c281d72b187a` mostram `Application startup complete`, Automation Server pronto na porta 18001, frontend/proxy na porta 8000 e `GET /health` com HTTP 200.
- O mesmo log registra: bind host `::` não é loopback; o launcher recusou injetar a session API key no HTML e informou que a UI usará a tela de entrada de API key. Isso é compatível com a mensagem `Disconnected` se a chave do backend ainda não tiver sido informada/validada no Canvas.
- A chave de backend é diferente da chave de provedor LLM e de `OH_SECRET_KEY`. Para conectar, usar o valor de `LOCAL_BACKEND_API_KEY` em Railway > serviço OpenHands > Variables, na tela de API-key do Canvas ou em suas configurações de conexão de backend. Nunca colar a chave no GitHub, neste documento ou na conversa.
- Requisições do navegador para os arquivos estáticos e páginas `/canvas` e `/canvas/automations` retornaram HTTP 200; isso comprova entrega do frontend, não autenticação funcional do backend nem execução de agente.
- Referência oficial consultada: documentação OpenHands Agent Canvas, seção “Session Keys And The API-Key Prompt” e modo public/self-hosted. A UI exige a chave do backend quando o launcher não pode injetá-la com segurança.
- Próximo passo: o usuário deve autenticar o backend no Canvas usando a variável já existente. Depois, validar o indicador Connected, abrir Automate, conferir que somente a nova automação está ativa e confirmar um run real. Não criar/rotacionar chaves sem necessidade.
