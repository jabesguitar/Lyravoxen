# N8 — Qwen3-ASR cantado e separação vocal local

Data da auditoria: 08/12/2026. Estado: especificação técnica e gate de licença; não habilitado no produto.

## Objetivo
Criar uma segunda fonte lexical independente para áudio musical/canto PT-BR e gerar automaticamente um vocal stem local quando existir separador com código, pesos e redistribuição juridicamente aprovados. O resultado inicial será shadow/NeedsReview. Nenhuma timeline, cue ou projeção ativa será substituída.

## Qwen3-ASR — candidato prioritário
Fontes primárias consultadas:
- https://github.com/QwenLM/Qwen3-ASR
- https://github.com/QwenLM/Qwen3-ASR/blob/main/LICENSE
- https://github.com/QwenLM/Qwen3-ASR/blob/main/pyproject.toml

Evidência publicada pelo upstream:
- Qwen3-ASR-0.6B e 1.7B listam Portuguese e tipos de áudio Speech, Singing Voice e Songs with BGM; execução offline e streaming são descritos.
- O pacote `qwen-asr` declara Apache-2.0, versão observada 0.0.6, Python >=3.9 e dependências fixadas em parte (inclui transformers==4.57.6). A versão/commit usados na implementação devem ser pinados, nunca instalar latest em runtime.
- O upstream oferece `Qwen3ASRModel.from_pretrained(...)` e `transcribe(audio=local_path, language=...)`; para CPU, a implementação deve selecionar device_map=cpu e dtype seguro suportado, batch 1 e limites conservadores. Não habilitar vLLM/FlashAttention por padrão, pois são rotas orientadas a GPU e adicionam dependências.
- O modelo deve ser baixado apenas em ação explícita de preparação/atualização, verificado por manifesto/hash e mantido em diretório próprio. Depois de instalado, inferência deve funcionar offline.
- A licença do código/package Apache-2.0 não substitui a verificação individual da licença e termos dos pesos/model cards, tokenizer, dataset e dependências. Registrar todos antes de distribuir.

## Separação vocal — gate de bloqueio
Demucs foi avaliado apenas como candidato, não aprovado para redistribuição:
- Repositório oficial https://github.com/facebookresearch/demucs declara código MIT e permite executar separação com `--two-stems=vocals`.
- O repositório está arquivado desde 01/01/2025, sem manutenção upstream.
- A licença do código não resolve a situação dos pesos pré-treinados. A origem MUSDB18-HQ e suas restrições não comerciais tornam a redistribuição/uso comercial dos checkpoints uma questão não resolvida. Não incluir pesos Demucs no instalador, não baixá-los automaticamente e não marcar engine como trusted até obter licença explícita e documentada para os pesos exatos.
- Alternativas (UVR/MDX/BS-RoFormer/MelBand-RoFormer/pymss) devem passar pelo mesmo gate: licença do código, licença exata dos pesos, origem dos dados, redistribuição, Windows, CPU, memória, hashes e revisão imutável. Nome de projeto ou MIT no código não basta.

## Pipeline pretendido (não conectado ainda)
1. Verificar identidade da gravação, SHA-256 de áudio, duração, canais e sample rate; manter original imutável.
2. Opcionalmente separar stem vocal com engine aprovada; validar WAV PCM, duração, canais, sample rate, SHA-256 e proveniência.
3. Executar Qwen3-ASR-0.6B local em mix e/ou stem como fonte lexical independente. Não converter transcrição livre em WordCue.
4. Comparar transcrição com letra cadastrada por ocorrência/seção, preservando grafia, repetição e ordem; produzir divergências e confiança lexical.
5. Enviar texto conhecido a aligners elegíveis em etapa separada. Qwen3-ForcedAligner-0.6B suporta Portuguese, mas o upstream descreve sua tarefa como speech/text alignment; tratar timestamps como candidato experimental, não como alinhador de canto certificado.
6. Cruzar evidência acústica, fonética e temporal; resultados permanecem shadow/NeedsReview até benchmark PT-BR e calibração independente.

## Compatibilidade e recursos
- Primeiro smoke em Windows 10/11, Python isolado, CPU-only, batch 1, sem AVX2 obrigatório presumido. Medir RAM/CPU/tempo real em i5 e Xeon; GPU opcional.
- Qwen 0.6B pode ser grande para máquinas antigas. Fazer estimativa e medir pico de RSS antes de instalar; não instalar automaticamente se exceder orçamento. Não bloquear fluxo antigo.
- Preparação/atualização online consentida; execução offline após instalação verificada. Sem API paga, chave, endpoint remoto ou nuvem obrigatória.
- Separar o runtime Qwen do runtime WhisperX/Turbo-Lyrics para evitar conflito de versões e preservar engines atuais.

## Lotes N8
- N8.1: pin de package/model revision e manifests de código/pesos/dependências/licenças; worker CPU local com JSON schema estrito, timeout/cancelamento e logs sem letras/áudio.
- N8.2: workflow Windows de instalação isolada, verificação de SHA/manifesto, smoke import/model-load e teste de inferência com fixture autorizada; não usar fala sintética como prova de canto.
- N8.3: adapter C# para o worker via executor de processo existente (sem shell), validação de identidade do áudio e saída, staging privado e shadow-only.
- N8.4: comparar transcrição em corpus PT-BR autorizado, refrões/repetições e músicas com BGM; avaliar CER/WER, omissões/extras e taxa de abstenção.
- N8.5: escolher separador vocal apenas após aprovação legal/técnica; implementar runtime isolado e manifest validator/PCM checks, sem seleção manual de stem.
- N8.6: integrar Qwen-ASR + stem + WhisperX/Turbo-Lyrics/mVocalToolkit ao orquestrador em shadow, nunca substituir rota ativa nesta fase.

## Critérios de aceite
- Package/model revisions e hashes verificáveis; licenças de código, pesos e dependências completas.
- Inferência real offline em Windows, identidade de arquivo preservada e saída JSON validada.
- Cancelamento encerra worker e descendentes; sem rede durante inferência.
- Sem obrigatoriedade de AVX2, GPU ou serviço pago.
- Três gravações cantadas PT-BR autorizadas, duas execuções por faixa, duas anotações independentes e adjudicação; medir cobertura, CER/WER, omissões/extras, latência, CPU e RAM.
- Nenhum resultado fake/sintético recebe crédito de precisão musical. Score oficial permanece 92/100 até os gates acústicos e aceite físico.

## Não alterar
- Engine ativa, manual sync, fallback, cache da biblioteca, histórico, projeção, cues e layouts.
- Main, merge, Android/APK e branches diferentes.
- Demucs weights enquanto a licença exata não estiver resolvida.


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
