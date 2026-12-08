# Lote N6 — Arquitetura de sincronização musical autônoma e multi-IA

> Protocolo obrigatório: leia e cumpra `AGENTS.md` antes de qualquer alteração neste repositório.

**Data:** 08/12/2026  
**Branch de registro:** `feature/ai-sync-equipe-right`  
**Escopo:** Windows Principal + Equipe; prioridade absoluta para sincronização musical automática.  
**Natureza deste registro:** decisão de produto solicitada pelo usuário + especificação executável proposta. Não declara integração de novos engines nem promoção automática já implementadas.

## Pedido do usuário — requisito vinculante
O usuário rejeitou a correção manual de timestamps como parte do fluxo normal. A finalidade do Lyravoxen é funcionar como uma máquina de inteligências integradas: cada tecnologia analisa evidências, compara, detecta erros das demais, solicita reprocessamento automático e entrega uma timeline validada sem exigir que o operador sincronize palavra por palavra.

Correção manual só pode permanecer como ferramenta excepcional de diagnóstico/contingência, não como mecanismo obrigatório de conclusão. Não esconder incerteza: se a evidência for insuficiente, não fabricar timestamps nem declarar qualidade validada.

## Baseline verificada
- Equipe: Windows build #3055, run `48168097109`, SHA `759eb31871e25151819215dc9b68c74ec3b272c9`, jobs `cloud-worker-tests` e `build` SUCCESS. Artefatos x64/portable/installer presentes.
- Principal: Windows build #3054, run `48168007266`, SHA `8dcf925f11f7984bcf05213be8b9834dd0d7fbe1`, jobs `cloud-worker-tests` e `build` SUCCESS. Artefatos x64/portable/installer presentes.
- A falha #3053 Equipe e #3052 Principal foi do teste N5 de comparação de limites: igualdade exata de ponto flutuante em 50 ms. A tolerância `abs(valor - 50) < 0.001` corrigiu o teste em ambas as branches. A implementação de medição permaneceu; não tratar o teste sintético como prova acústica real.
- Último commit Equipe #3055 altera somente `tests/Lyravoxen.OfflineTests/Program.cs` para tolerar deltas numéricos.
- No código Equipe, `LyricEngineShadowRouter` devolve sempre os cues originais, `NeedsReview=true`, e explicitamente não contém operação de promoção/aplicação. `VocalAlignmentComparisonService` mede diferenças de timelines sem alinhar áudio, alterar cues ou aprovar resultados.
- Parsers mVocalToolkit e Turbo-Lyrics são review-only/diagnósticos. A comparação pareada N3 requer fingerprints idênticos de áudio e letra, mas ainda não encaminha o vencedor para a timeline/projeção.
- Score oficial de sincronismo musical permanece **92/100**. Os oito pontos restantes continuam dependentes de evidência acústica cantada PT-BR e aceite físico Windows/Holyrics. Não aumentar score por CI/testes sintéticos.

## Decisão de produto do usuário
- Não exigir alinhamento manual da letra por parte do operador.
- Uma entrada uniforme deve preparar automaticamente a música e servir Ao Vivo, Próxima Música, Pedidos e Biblioteca offline.
- As IAs devem cooperar; uma pode refutar, refinar ou solicitar nova análise do resultado da outra.
- Online e offline devem usar a mesma arquitetura lógica; conexão apenas habilita engines/recursos adicionais.
- Preservar letra e metadados originais do usuário exatamente.
- Preservar os layouts Windows Principal (lateral esquerda) e Equipe (lateral direita). Não alterar XAML/estilo/posições.

## Arquitetura proposta: Autonomic Singing Alignment Orchestrator
### 1. Entrada e identidade
Cada pedido deve carregar:
- SHA-256 do áudio e da letra exatos; duração, sample rate, canais e fingerprint acústico.
- Identidade de versão/arranjo da gravação (VideoId/provedor quando houver, mas nunca depender somente de URL).
- letra de referência preservada, idioma/região PT-BR, ocorrências/seções e metadados.
- versões imutáveis de engine/modelo/dicionário/configuração e capacidades.

Qualquer divergência de áudio/letra invalida cache e comparação anterior. Nunca aplicar timings de gravação diferente.

### 2. Adaptadores e engines candidatos
- Qwen3-ASR: transcrição/hipótese lexical de canto e música com BGM; o upstream declara Portuguese e singing voice. Não substitui letra confirmada.
- WhisperX atual: ASR/word timestamps e baseline.
- mVocalToolkit: adaptadores/capacidades de SOFA, HubertFA, TIFA e mRefiner conforme modelo/idioma/licença informado em runtime.
- Turbo-Lyrics/CTC: hipótese de alinhamento por letra de referência, em runner isolado.
- Vocal separation (Demucs/RoFormer ou alternativa ativa) somente quando análise indicar provável ganho; manter áudio original e relógio temporal de origem.
- MFA PT-BR e Qwen3 ForcedAligner apenas em experiência comparativa até provar precisão em canto.
- Stable-ts: baseline congelada/legada, não motor preferido para upgrades.
Não integrar código/pesos cuja licença ou procedência não permita o uso pretendido. Singhouse pode ser estudado como arquitetura; aplicativo é AGPL-3.0-only e não pode ser copiado/integrado inadvertidamente.

### 3. Ciclo automático de cooperação
1. Pré-analisar áudio e letra uma vez, criando job idempotente por fingerprint + revisão da letra + conjunto de engines.
2. Executar em paralelo engines compatíveis respeitando limites reais de hardware/CPU/RAM/VRAM; aplicar timeout/cancelamento.
3. Converter resultados para DTO canônico por palavra/fonema/ocorrência/camada, mantendo proveniência e qualidade de cada cue.
4. Comparar ocorrência lexical, alinhamento fonético, início/fim, energia/onset, monotonicidade, silêncio, drift por seção, sobreposição e identidade do áudio.
5. Quando detectar conflito, planejar automaticamente novo passe: original mix vs vocal stem, outro alinhador, janela local ampliada, fonética alternativa PT-BR, análise por seção/ocorrência ou refinador.
6. Encerrar tentativas pelo orçamento de execução/recursos; escolher candidato apenas com critérios calibrados por corpus. Nunca fazer média simples/cega entre timestamps.
7. Produzir relatório de consenso e rationale auditável, separar confiança lexical, acústica, estrutural e identidade de gravação.
8. Validar timeline contra letra original, duração, ocorrência e regras de projeção.
9. Promover automaticamente apenas quando a política calibrada passar; armazenar versão/hash e permitir rollback. Resultado não aprovado é retido como diagnóstico, não apresentado como sincronizado.
10. A UI mostra progresso e estado; o operador não manipula timestamps.

### 4. Política de confiança e promoção
- Criar métricas separadas: lexical coverage/WER, fonética, acústica calibrada, identidade de gravação, concordância entre engines e estabilidade entre execuções.
- Concordância entre motores é evidência, não verdade: motores podem partilhar dados/modelos/viés. Exigir diversidade de arquitetura e evidência acústica local.
- Calibrar thresholds antes de testar conjunto holdout; nunca escolher thresholds depois de observar o resultado final.
- Promoção automática exige conjunto de engines elegíveis, áudio/letra idênticos, timelines válidas, cobertura mínima, ausência de omissões/extras não explicadas, desvio de fronteira e drift dentro de limites medidos, identificação correta de seção/ocorrência, e teste de repetibilidade.
- Corrigir automaticamente divergências locais quando outro engine/refiner melhora a evidência e passa todos os gates.
- Quando não há áudio recuperável (silêncio, clipping severo, versão desconhecida, coro sobreposto), informar status bloqueado/baixa evidência; não inventar.
- A revisão manual é ferramenta extraordinária, nunca etapa normal.

### 5. Projeção automática
- Uma timeline canônica compartilhada alimenta Ao Vivo, Próxima Música, Pedidos e Biblioteca.
- Preparar/preload antes da reprodução e armazenar por identidade exata do áudio.
- Sincronizar pelo relógio de mídia real; play/pause/resume/seek/speed/buffering/troca de música devem invalidar/recalibrar posições corretamente.
- Mostrar grupo de letras aproximadamente 1.000 ms antes do início cantado, configurável sem adiantar o áudio.
- Preservar controle de 1–10 linhas (típico 3–5) e não duplicar/omitir grupo em repetição.
- Testar saída local e fluxo Holyrics suportado; não depender de endpoints privados nem assumir integração não documentada.

## Lotes executáveis N6–N14
### N6 — Contrato canônico de evidências e políticas
- Criar DTOs `AlignmentEvidenceBundle`, `AlignmentEngineCapability`, `AlignmentCandidate`, `AlignmentConsensusReport`, `AlignmentRetryPlan`, `AlignmentPromotionDecision`.
- Cada candidate identifica hashes, engine/model/version/licença, configuração, recursos, timestamp, cues e métricas separadas.
- Testes: hash mismatch, versão ausente, modelo incompatível, cue sem ocorrência, NaN/Infinity, timeline fora de duração, resultado timeout, prova não independente.
- Não alterar ainda a política de NeedsReview nem a projeção em produção.

### N7 — Motor orquestrador de jobs
- Implementar `AutonomicSingingAlignmentOrchestrator` usando os clientes existentes, sem recriar modelos/engines.
- Fila idempotente, paralelismo limitado, cache, cancelamento, timeout, retries determinísticos e telemetria sem mídia/letra em claro.
- Primeira integração apenas em modo shadow; comparar saídas e gerar relatório, sem projeção.

### N8 — Adaptadores ASR/canto e alinhadores
- Qwen3-ASR local real, WhisperX já existente, mVocalToolkit capabilities dinâmicas, Turbo-Lyrics CTC isolado.
- MFA/Qwen ForcedAligner como candidatos experimentais; executar apenas onde compatíveis.
- Relatório de compatibilidade/engine availability e licenças para CPU antiga, Intel, Xeon e GPUs suportadas.

### N9 — Refinamento acústico autônomo
- Vocal separation condicional; análise FFT/mel/spectrograma/energy/onset, fonemas G2P PT-BR, melisma, sustentações, backing/adlib e intervalos instrumentais.
- Refiner altera apenas candidato em staging; nunca áudio original/ground truth.

### N10 — Seleção calibrada e promoção
- Criar corpus de treino/calibração/holdout e métricas por palavra, linha, seção e música.
- Selecionar candidato por score calibrado e evidências diversificadas, não média cega.
- Habilitar promoção automática só depois de aceite do benchmark acústico; até lá, shadow.
- Política explícita de fallback e rollback.

### N11 — Integração única aos fluxos
- Ligar MusicPreparationOrchestrator aos pontos de entrada Ao Vivo/Próxima Música/Pedidos/Biblioteca offline.
- Mesma identidade produz mesma timeline; nova versão de áudio/letra invalida cache.
- Preparação automática de próxima música sem travar player atual.

### N12 — UI operacional não-manual
- Mostrar progresso, motores ativos, status, motivo de reprocessamento, qualidade e resultado final.
- Não exigir usuário ajustar palavra/timestamp. Editor manual fica recolhido como diagnóstico avançado/contingência.
- Ajuda/F1 e remoto devem descrever o fluxo automatizado sem redesenhar o layout.

### N13 — Evidência acústica e compatibilidade
- Harness in-app de corpus: 3 músicas licenciadas/autorizadas PT-BR, letra exata, duas anotações independentes e adjudicação de referência.
- Duas execuções por música, métricas de fronteiras median/P95/max, WER/CER/cobertura, omissões/extras, drift, CPU/RAM/VRAM/tempo e projeção.
- Testar Xeon/Intel i5 e Windows 10/11; CPU-only e sem AVX com fallback compatível.
- Usuário não precisa usar PowerShell; evidência é coletada/exportada pela UI.

### N14 — Espelhamento e release
- Portar lógica/testes a Principal e Equipe de forma seletiva.
- Preservar cada XAML/geometria.
- CI exata por SHA e artifacts Windows x64/portable/installer por variante.
- Testes físicos de playback, seek e projeção Holyrics.
- Só aumentar score acima de 92/100 com medições acústicas e aceite físico.

## Critério de conclusão
A experiência de uso pretendida é: escolher música/letra → aguardar preparação automática → receber sincronismo pronto e confiável para projeção. Nenhuma etapa exige sincronizar manualmente palavras/linhas. A etapa extraordinária de diagnóstico nunca deve mascarar falhas, inventar métricas ou comprometer a reprodução.

## Próxima ação técnica
1. Fazer auditoria de pontos de entrada/serviços existentes (B1) e estrutura de testes antes de criar novos arquivos.
2. Identificar quais clientes reais já podem ser orquestrados e os contratos incompletos.
3. Implementar N6 como novo contrato e testes, em shadow; manter N5 verde.
4. Atualizar Principal e Equipe antes de conectar projeção.
5. Não enviar commits em paralelo enquanto Actions estiver ativo; confirmar que os workflows estão quiescentes antes do próximo commit.


## Aditamento de auditoria — 08/12/2026 (antes do código N6)

### Pontos de entrada e dados existentes confirmados
- Ao Vivo / Cadastro: `MainWindow.xaml.cs` chama `BeginAutomaticSyncAfterSaveAsync`, inicia `LiveAudioTranscriptionService` (WASAPI loopback, janelas de 5 s) e usa `LiveLyricsMatcher`/match de linhas para projetar; ao terminar, chama `SaveAiSyncDraftProfileAsync`. O fluxo é reconhecimento progressivo e cria tempos aproximados para linhas puladas, não um alinhamento completo validado.
- Perfil IA: `MainWindow.AiSyncProfiles.cs` agrega cues Whisper live; opcionalmente usa `WhisperXForcedAlignmentClient.TryAlignConfiguredAsync` no arquivo local; salva `NeedsReview`. `ValidateAiSyncProfile_Click` requer confirmação manual e aplica a timeline; este comportamento não satisfaz o fluxo final solicitado.
- Engines já existentes: `WhisperXForcedAlignmentClient`; `MVocalToolkitClient` com check/capabilities, Align, GetJob e Cancel; `TurboLyricsLocalService.AlignReferenceAsync` (requer WAV vocal isolado); parsers dos dois engines são review-only. `LyricEngineShadowComparisonService` compara saídas pareadas com SHA-256 do mesmo áudio e letra.
- Audio identity: `LocalAudioFingerprintService.EnsureFingerprintAsync` fornece hash de conteúdo + features de arranjo; `SyncProfileStore.ComputeLyricsRevision` registra revisão do texto; `WordCueTimelineValidator` valida intervalos.
- Separação vocal: `VocalStemManifestValidator` valida manifesto e stems já gerados; comentário confirma que não executa separador. Ainda não foi localizado serviço gerenciador que gere vocal stem. Painel IA pede ao operador selecionar manualmente WAV vocal stem para Turbo-Lyrics. O runtime de separação automática é uma dependência real antes de colocar Turbo em orquestração normal.
- Pedidos: `MainWindow.Requests.cs` hoje permite salvar texto e sincronizar por estrofes mediante marcações humanas, com tempos intermediários estimados (`TapSyncPlanner`). Preparação offline cria `LibraryVideo` e preserva letra existente. O fluxo alvo deve substituir a marcação por estrofe por preparação automática via serviço único, mas sem sobrescrever timelines existentes validadas.
- Próxima música é manipulada na lógica parcial da janela e no caminho remoto `PrepareRequestAsNextIfAvailable`; arquivo isolado `MainWindow.NextMusic.cs` não existe. `MainWindow.Live.cs` também não existe: os métodos centrais estão em `MainWindow.xaml.cs`. Não assumir caminhos de arquivo parciais não existentes.
- WASAPI loopback captura playback mix do Windows e alimenta ASR local, mas não produz stem isolado nem garante arquivo completo da faixa. O relógio de reprodução e o buffer segmentado precisam ficar associados ao mesmo player/videoId.

### Arquivos previstos para N6 (contrato/política pura, sem UI)
- Novo `src/Lyravoxen.Desktop/Services/AutonomousAlignmentContracts.cs` com DTOs imutáveis, enums e validation do evidence bundle.
- Novo `src/Lyravoxen.Desktop/Services/AutonomousAlignmentPromotionPolicy.cs` como função pura que retorna decisão explicada; inicialmente sempre bloqueia promoção se não houver política calibrada/benchmark holdout e engines elegíveis.
- Atualizar `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` para compilar os dois arquivos novos.
- Atualizar `tests/Lyravoxen.OfflineTests/Program.cs` com testes determinísticos para identidade (audio/lyrics hash), engine/model/licença ausentes, capacidade/idioma incompatíveis, metadados não finitos, intervalos fora de ordem/duração, timeout, diversidade independente e ausência de benchmark calibrado.
- Atualizar `docs/AI_AUTONOMOUS_SYNC_N6_SPEC.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` com resultados reais após CI.
- Não alterar neste N6 `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.AiSyncProfiles.cs`, fluxo remoto, parser existente ou timeline de palco. Isso fica para N7/N11 após contrato aprovado.
- Portar arquivos novos e testes idênticos para Principal e Equipe; qualquer alteração ao csproj/test harness deve manter paridade.

### Gates explícitos
- N6 só entrega evidência contratual/política, nenhuma engine é promovida e nenhuma timeline atual é aplicada automaticamente nesta fase.
- N7 deve orquestrar primeiro em modo shadow, com jobs canceláveis e orçamento de recursos.
- N8/N9 precisam de Qwen3-ASR integrado e separação vocal automática licenciada/gerenciada; Turbo-Lyrics não pode depender de seleção manual de vocal stem.
- N10 só habilita auto-promoção após corpus de canto PT-BR, anotações independentes, holdout pré-selecionado, métricas por palavra/seção e teste repetível em hardware real. Sem isso, sem promoção.
- N11 conecta Ao Vivo, Próxima, Pedidos e Biblioteca ao único serviço. A projeção parcial de ASR não pode ser confundida com timeline final validada.


## Hardening de proveniência das métricas — escopo obrigatório antes de N7 runtime

N6 atual aceita métricas declaradas no candidato e calibration id, mas a métrica em si ainda não está vinculada à prova do avaliador. Antes de qualquer runtime que possa consumir o gate:
- Adicionar AlignmentMetricProvenance com producer ID/version e SHA-256 do payload do produtor, evidence artifact e benchmark manifest; evaluation method ID/version; calibration ID e report SHA-256.
- AlignmentEvidenceValidator rejeita métricas sem provenance completo, hash inválido ou calibration mismatch.
- AutonomousAlignmentPromotionPolicy exige um trust provider externo/atestado local previamente configurado para confirmar calibration report e holdout manifest; sem provider, sempre BLOCKED. Um boolean do adapter ou um score não é prova.
- Testes usam fake trust provider exclusivamente para verificar o contrato. O resultado synthetic não eleva progresso nem score.
- Até o provider real/harness de corpus existir, nenhum resultado é aplicado à projeção.


## Implementação do hardening (08/12/2026)

Foi adicionado provenance obrigatório por métrica e interface IAlignmentEvidenceTrustProvider. O provider de runtime não existe ainda; por isso chamadas sem provider retornam BLOCKED. Teste unitário com fake provider demonstra somente o fluxo de decisão e nunca eleva score acústico.


## 08/12/2026 — N6 provenance hardening e regressão J16 resolvida

N6 exige provenance por métrica e IAlignmentEvidenceTrustProvider; sem provider confiável o gate fica BLOCKED. J16 foi corrigido mediante alinhamento da implementação AtomicRuntimePromotion segura entre Principal/Equipe e expectativa de teste que preserva backups quando ativo está válido. Runs finais #3066/48175843475 COMPLETED SUCCESS. Score continua 92/100; nenhum resultado acústico real foi medido neste lote.
