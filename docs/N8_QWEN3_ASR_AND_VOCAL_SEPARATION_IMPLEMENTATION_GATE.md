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
