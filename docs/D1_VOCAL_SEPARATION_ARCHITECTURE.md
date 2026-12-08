<!-- Read AGENTS.md before modifying this project. It is the continuity and safety source of truth. -->
# D1 — Separação vocal / stems

## Objetivo
Preparar separação vocal local e intercambiável para melhorar a análise de canto, sem substituir o áudio original nem o WhisperX. A primeira entrega é somente um contrato de integridade; nenhum modelo neural é provisionado ou chamado.

## Estado
- Contrato de manifesto: `VocalSeparationManifest`.
- Validador independente: `VocalStemManifestValidator`.
- Testes sintéticos de contrato em `tests/Lyravoxen.OfflineTests`.
- Sem UI, XAML, alteração de player/roteador, integração ao alinhador ou download de pesos.
- Resultados de separação ainda não são consumidos pelo fluxo de sincronismo.

## Contrato
Cada execução futura deverá fixar:
- schema version, engine ID/version e model ID/revision;
- SPDX separado para código e pesos;
- SHA-256 do modelo e do áudio original;
- duração, sample rate e canais da origem;
- cada stem com tipo, caminho relativo confinado, SHA-256, tamanho, duração, sample rate, canais e encoding.

O validador rejeita: versão desconhecida, metadados incompletos, hash malformado, hash da origem divergente, arquivos ausentes, path traversal, stem duplicado, duração divergente em mais de 50 ms, sample rate diferente, canais inválidos e formatos fora da allowlist WAV/FLAC. Duração e timeline da origem são preservadas; não há resampling ou ajuste silencioso.

## Política de stems
- Obrigatórios para o primeiro adaptador: vocals + instrumental.
- Stems opcionais futuros: drums, bass e other; cada engine declara capacidades.
- Todos os stems precisam ter a mesma duração de origem (tolerância técnica de 50 ms, sem truncar/pad automaticamente).
- A timeline original não muda; timestamps de análise são relativos ao áudio original.
- Separação é uma fonte alternativa de análise, nunca substituição destrutiva do áudio.
- Comparar alinhamento sobre mistura original e vocal stem. Divergência material, clipping, perda de palavras ou instabilidade mantém NeedsReview.

## Tecnologias e licença
### Demucs
Código: MIT no repositório oficial. Isso não autoriza automaticamente redistribuir pesos. A licença/proveniência dos pesos deve ser aprovada por checkpoint; a relação com MUSDB18-HQ requer análise legal. Sem inclusão automática nos instaladores.
- Windows é suportado em 64 bits; GPU NVIDIA exige PyTorch CUDA e VRAM. CPU é fallback, potencialmente lento.
- Demucs documenta que CPU pode levar aproximadamente 1,5x duração do áudio para uma faixa de 4 minutos, estimativa do upstream, não benchmark Lyravoxen.
- Múltiplos jobs podem multiplicar a RAM: manter concorrência 1 por padrão.

### UVR / MDX-Net
Candidato para investigação inicial: os modelos treinados pela equipe UVR têm declaração pública de uso por terceiros sob MIT com crédito. A validação ainda deve ser feita checkpoint por checkpoint, guardando a URL oficial, licença do arquivo de pesos, revisão/hash e avisos. Não generalizar essa declaração a modelos de terceiros distribuídos pela GUI.

### BS-RoFormer / MelBand RoFormer
A arquitetura/código pode usar licença MIT, mas isso não determina a licença de pesos. Checkpoints sem licença explícita e proveniência ficam BLOCKED; não baixar nem redistribuir.

## Recursos e compatibilidade
Não há requisito de GPU para o contrato nem para a aplicação-base.
- CPU: perfil conservador, um worker de cada vez, limites de threads e memória monitorados.
- NVIDIA CUDA: habilitar só quando a GPU e VRAM forem detectadas e combinação runtime/modelo for suportada.
- AMD/Intel GPU: sem suporte presumido; fallback CPU até adapter/runtime validado.
- x64 Windows 10/11: validação alvo; não afirmar suporte físico antes de CI e ensaio em máquinas reais.
- RAM/VRAM/armazenamento: calcular a partir do manifesto exato do checkpoint e runtime; não usar estimativas genéricas como gate de instalação.
- Não baixar modelos grandes antes de exibir tamanho, espaço livre, licença, dispositivo, versão e consentimento.

## Fluxo de execução futuro
1. Validar entrada local e origem autorizada.
2. Criar pasta temporária exclusiva e manifesto imutável.
3. Iniciar worker isolado, sem shell, com timeout/cancelamento e árvore de processo monitorada.
4. Desligar rede por padrão após provisionamento do runtime/modelo.
5. Gerar vocals + instrumental (e stems declarados).
6. Validar arquivo, hash, duração, sample rate, canais, encoding, clipping e ausência de NaN/Inf.
7. Comparar áudio original e stems; salvar saída sem sobrescrever.
8. Expor relatório de qualidade/recursos e estado NeedsReview.
9. Passar o stem para o alinhador apenas em experimento explícito e comparável; preservar o resultado original.

## Critérios de testes seguintes
- WAV sintético válido e WAV com duração divergente.
- Hash alterado/truncado e arquivos ausentes.
- FLAC/WAV aceitos; MP3 comprimido rejeitado como stem de produção inicial.
- Path traversal, symlink/junction, reparse point e nomes duplicados.
- Canal/sample rate/duração incompatíveis.
- silêncio inesperado, clipping, NaN/Inf e áudio vazio.
- cancelamento, timeout, worker pendurado, BrokenPipe e limpeza.
- original nunca sobrescrito; outputs nunca substituídos sem consentimento.
- comparação original vs stem com métricas de alinhamento e detecção de regressão.
- benchmark por hardware real: CPU/RAM/VRAM/pico observado/tempo/tamanho do output.

## Decisões e pendências
- Mantido o WhisperX atual como baseline; nenhum motor foi substituído.
- Demucs permanece experimental enquanto pesos e licenças não forem aprovados.
- UVR/MDX é candidato de pesquisa, sem integração aprovada.
- BS-RoFormer com weights sem licença é bloqueado.
- Não existe evidência acústica PT-BR nem aceite Windows/Holyrics gerada por este lote.
- Próximas etapas: D1b worker/fixtures de áudio, D1c comparação controlada original vs vocals, D2 fonemas/refrões/repetições/drift, E1 router e NeedsReview.


## D1b — parser físico WAV PCM implementado; validação em curso (07/12/2026)
- Implementação Principal commit `c8a746f77284a5f536af2c9d4be16c45df5e5e58`.
- Arquivos: novo `src/Lyravoxen.Desktop/Services/WaveAudioMetadataReader.cs`; atualizado `VocalStemManifestValidator.cs`; adicionado ao OfflineTests csproj; Program.cs ampliado com fixtures WAV.
- O leitor streaming valida RIFF/WAVE, tamanho físico do RIFF, limites/padding de chunks, fmt/data únicos, PCM inteiro 8/16/24/32, 1–8 canais, 8–192 kHz, byteRate, blockAlign, frames completos e duração. Não carrega payload de áudio inteiro.
- O validador cruza origem e stems com metadados físicos, exige vocals+instrumental e bloqueia reparse points em segmentos intermediários. FLAC temporariamente bloqueado até parser STREAMINFO independente. Nenhum separador/modelo executado/baixado; WhisperX intacto.
- Testes offline no run #2725 (`47927745669`) passaram; C# static checks passaram; 15 checks cloud concluídos, incluindo Chromium, formulário e página remota móvel. Job cloud-worker-tests terminou SUCCESS. Build Windows dependente `147008454426` está em execução; não declarar CI completa nem artefatos antes do resultado final.
- O ambiente local desta sessão não possui `dotnet`; não foi possível executar a suíte fora do GitHub Actions.
- Não altera XAML/layout, player, Holyrics, engine de alinhamento nem integração do separador. Pontuação continua 92/100; não atribuir pontos por testes sintéticos.
- Próximo passo: aguardar build Windows do #2725. Se SUCCESS, registrar artefatos, espelhar exatamente o código/testes D1b na Equipe e iniciar sua CI. Se falhar, corrigir a causa exata somente na Principal antes de espelhar.


## D1b — CI Principal concluída (07/12/2026)
- Run #2725 / ID `47927745669`: COMPLETED / SUCCESS no SHA de código `c8a746f77284a5f536af2c9d4be16c45df5e5e58`.
- `cloud-worker-tests` e `build` concluídos com sucesso. Testes offline D1b, C# static checks, layout parity, assets, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel passaram. Build Windows Rust, .NET/WPF, asset payload, bundle nativo, uBlock, cue timeline, portable, Windows x64 e installer passaram.
- Artefatos Principal D1b: `Lyravoxen-Principal-Windows-x64` ID `16109081638` (87.953.364 bytes); `Lyravoxen-Principal-Windows-x64-portable` ID `16108331661` (87.954.500 bytes); `Lyravoxen-Principal-Installer-Windows-x64` ID `16109385322` (62.506.145 bytes). Não expirados.
- Próxima ação: espelhar apenas o delta D1b na Equipe, sem substituir seus arquivos/estrutura divergentes, e validar a Equipe antes de avançar D1c.


## D1c — comparador de timelines original versus vocal
- Implementado em `src/Lyravoxen.Desktop/Services/VocalAlignmentComparisonService.cs` no commit `233fae2c8402974c7c0edfc3c08c69b4a2e00887` (Principal).
- Compara listas de `WordCue` com LCS de tokens normalizados e preservação de ordem/ocorrências repetidas. Reporta matched, missing, extra, deltas absolutos de início/fim (mediana/P95/máximo), offsets inicial/final e drift cumulativo.
- Entrada vazia, timeline inválida/desordenada, cue não-palavra ou acima do limite de segurança torna a comparação não comparável. Nunca modifica cues, perfil ou timeline original. `RequiresHumanReview` permanece true em todos os relatórios.
- Testes sintéticos foram adicionados para acentos, deslocamento temporal, estatísticas, palavras ausentes/extras, repetição de refrão e timeline inválida.
- CI #2727 / run `47930421114` está em andamento no SHA exato; OfflineTests e C# static checks já passaram na última consulta, Chromium Playwright ainda em execução. Build Windows/artefatos ainda pendentes.
- O comparador é um instrumento diagnóstico; não mede qualidade do separador e não substitui referência humana. Nenhum áudio real ou engine neural executados.


## D1c — Principal CI/build Windows concluídos (07/12/2026)
- Commit de código: `233fae2c8402974c7c0edfc3c08c69b4a2e00887`. Run #2727 / `47930421114`: COMPLETED / SUCCESS. Cloud tests e build Windows aprovados.
- Cloud: OfflineTests com comparator D1c, C# static checks, Help, AI layout parity, asset integrity, WhisperX evaluator, Cloudflare Worker, formulário público e controle remoto móvel aprovados.
- Windows: Rust native engine, .NET/WPF build, payload IA, bundle nativo, uBlock Lite, cue timeline, Portable, Windows x64 e Installer aprovados.
- Artefatos Principal D1c: Windows x64 ID `16109898009` (87.959.577 bytes); Portable ID `16109947922` (87.958.741 bytes); Installer ID `16109459736` (62.515.199 bytes). Não expirados.
- Próxima ação: portar seletivamente o serviço/testes D1c para Equipe e validar CI/build Windows. Não repetir Principal.
- D1c é comparação sintética de timelines; não prova qualidade de separação nem precisão acústica. NeedsReview permanece. Score continua 92/100.


## D1d — análise streaming de qualidade do sinal PCM (implementação Principal em CI)
- Novo `src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs` no commit `4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5`. Lê o payload PCM WAV em streaming, sem carregar o áudio inteiro.
- Métricas: peak, RMS, DC offset, fração de amostras clipped e near-silent; flags `clipping`, `dc_offset`, `mostly_silent`. Nenhuma flag bloqueia o stem ou aprova sincronismo automaticamente.
- Decode PCM inteiro 8/16/24/32 bits; usa os metadados validados pelo `WaveAudioMetadataReader`. WAVE float, FLAC e codecs comprimidos continuam bloqueados. Como o suporte atual é PCM inteiro, não declarar detecção de NaN/Inf.
- Heurísticas são diagnósticas/calibráveis, não critérios finais: clipping |sample|>=0.999 e fração >0.1%; near-silence |sample|<=0.001; DC offset abs>0.02; mostly-silent near-silence>=98% e RMS<=0.003.
- Fixtures sintéticas adicionadas: sinal saudável, silêncio e clipping/DC offset.
- CI #2729 / run `47933265198` no SHA acima: OfflineTests e C# static checks já passaram na última consulta; Chromium e gates cloud seguintes ainda estão em execução. Build Windows e artefatos pendentes.
- Nenhum modelo/engine neural executado, nenhum áudio real usado. Score permanece 92/100; NeedsReview permanece obrigatório.


## D2-A — índice de ocorrências lexicais PT-BR (07/12/2026)
- Implementado src/Lyravoxen.Desktop/Services/LyricOccurrenceIndexer.cs, commit 95cd1e7a91bdd4d09d005f3e95322f6ce9eebbc8.
- O serviço tokeniza palavras Unicode, preserva a grafia original e spans de caracteres, atribui índice sequencial e contador de ocorrência por palavra normalizada, removendo diacríticos para comparar formas como Graça/graça. Não atribui timestamps, não identifica fonemas, refrões/estrofes e não estima confiança acústica.
- Projeto OfflineTests compila o novo serviço: commit 3de6e189a50b0f142220e2cb1723ceb093eca97b.
- Testes adicionados para ocorrências repetidas, acentos PT-BR, spans originais e entrada vazia: commit 8d25fee2b71cb4308fea5bb4a79438c587a6b240.
- CI #2738 / run 47938481265 foi observada QUEUED no SHA 3de6e189a50b0f142220e2cb1723ceb093eca97b. Ainda não há aprovação; verificar conclusão e logs antes de continuar.
- O D2-A é somente indexação lexical; não alegar alinhamento fonético nem prontidão acústica. Progresso oficial permanece 92/100.
- A portagem para feature/ai-sync-equipe-right está bloqueada até resolver CI #2736, que permanecia IN_PROGRESS sem atualização desde 22:44:14Z. Não enviar push nessa branch durante a execução.

## D2-A — checkpoint CI #2739 (07/12/2026)
- Run 47938500960, workflow #2739, SHA 8d25fee2b71cb4308fea5bb4a79438c587a6b240, branch feature/ai-sync-original-left.
- Offline media tests SUCCESS, incluindo as assertions novas do LyricOccurrenceIndexer; Help coverage SUCCESS; C# static checks SUCCESS; AI layout parity SUCCESS; asset integrity SUCCESS; WhisperX evaluator SUCCESS; Cloudflare Worker SUCCESS.
- Última consulta: Install Playwright Chromium IN_PROGRESS; Test public request form e Test mobile remote page PENDING; job Windows build ainda não iniciou; nenhum artefato publicado.
- Runs #2737 (SHA 95cd1e7) e #2738 (SHA 3de6e18) foram CANCELLED por commits subsequentes na mesma branch, não representam falhas do código. #2739 contém o SHA final com os testes adicionados.
- D2-A implementado no Principal como indexador lexical de ocorrências, não como fonética/forced alignment. A aprovação completa da CI ainda depende de Playwright e Windows build.
- D1d Equipe run #2736 / 47937188019 continua IN_PROGRESS sem mudança de updated_at desde 22:44:14Z; não fazer push Equipe até status terminal.

## Pré-registro D2-B / D2-C / E1 / S1 / V1 — 07/12/2026

Protocolo obrigatório: seguir `AGENTS.md` e `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`. Escopo Windows exclusivo; Principal e Equipe permanecem em branches separadas; não alterar `main`, não mesclar automaticamente, não mexer nos layouts/XAMLs, não baixar pesos/engines sem aprovação técnica e não declarar precisão acústica sem corpus real.

### Pedido do usuário e intenção desta etapa
- Pedido: avançar o máximo possível nos lotes D2, E1, S1 e V1, após D2-A, mantendo CI sem concorrência e registrando evidências reais.
- Estado de CI observado nesta sessão: D1d Equipe #2736 / run `47937188019` no SHA `cf05a63620b5bbc1a65cc93a7412b088f4f73392` continua `in_progress`; job cloud-worker-tests, sem artefatos. D2-A Principal #2739 / run `47938500960` no SHA `8d25fee2b71cb4308fea5bb4a79438c587a6b240`: cloud-worker-tests SUCCESS e build Windows ainda `in_progress` na etapa Restore; sem artefatos no instante da leitura. Não empilhar novos pushes enquanto esses runs estiverem ativos.
- HEADs documentais consultados: Principal `57cf41e1f1b33cd6a172ac566f31cfbd9c4b5f89`; Equipe `9008fa0088b39b13412b23d99e751835dfda3768`.

### Implementações verificadas
- D2-A Principal: `LyricOccurrenceIndexer.cs` está incluído nos OfflineTests; implementa índice sequencial, contagem de ocorrência por token normalizado, grafia original e offsets de caracteres. CI #2739 é a validação pendente desse SHA.
- Equipe: `LyricOccurrenceIndexer.cs` ainda não existe e o OfflineTests csproj não o inclui; a paridade D2-A permanece incompleta até portagem seletiva e CI Equipe.
- D1c comparator existe nas duas variantes; compara timelines já temporizadas usando LCS lexical e ocorrências ordenadas, mas não executa alinhamento fonético. `RequiresHumanReview` é sempre true.
- D1d Equipe tem fixture self-contained no SHA `cf05a63620b5bbc1a65cc93a7412b088f4f73392`; a CI #2736 ainda não concluiu.
- D2-A não prova fonemas PT-BR, precisão acústica ou timestamps corretos; normalização lexical atual remove diacríticos e reduz a ASCII.

### Lotes planejados (propostas técnicas, não decisão aprovada de comportamento/UI)
- D2-B: introduzir identidade de ocorrência estável por documento/seção/linha/token e preservar mapeamento em refrões repetidos; comparar sequências com LCS determinístico e testes extensos de estrofes repetidas, sem timestamps inferidos.
- D2-C: relatório de omissões/extras, drift inicial/final e por trecho, métricas robustas e estado NeedsReview sempre obrigatório; distinguir medidas de texto/tempo de confiança fonética.
- D2-D: contrato de evidência fonética PT-BR e harness para avaliação por fonema; declarar engine/cobertura apenas após implementação e evidência humana/acústica.
- E1: router de engines em modo sombra: manter resultado original imutável, executar candidatos explicitamente selecionados, comparar resultados, marcar divergências e forçar NeedsReview; nenhuma promoção automática ou substituição silenciosa.
- S1: harness de benchmark reproduzível para corpus autorizado, duas anotações humanas independentes, adjudicação, duas execuções por gravação, mediana/P95/máximo, drift, omissões/extras, precisão/cobertura e regressões. Sem corpus e anotações, relatar “não executado”; não preencher dados sintéticos como benchmark acústico.
- V1: manifesto/registro local de tecnologias e engines com versão, licença, hashes, runtime/compatibilidade, origem e política de atualização/rollback; comparação antes de substituição; downloads de pesos permanecem bloqueados por aprovação técnica.

### Documentos e arquivos previstos
- Alterações planejadas inicialmente em serviços isolados sob `src/Lyravoxen.Desktop/Services/`, testes OfflineTests e estes quatro documentos. Nenhum XAML/layout, player, worker remoto ou integração Holyrics está no escopo.
- A política de release estabelece artefatos por ambas as variantes; workflow atual usa `cancel-in-progress: true`. Primeiro aguardar as CIs já ativas; depois portar/validar uma variante por vez.
- Documentação futura: manter este pré-registro append-only e acrescentar commits, testes, falhas e próximos passos depois de cada lote, sem sobrescrever o histórico.

### Progresso
- Pontuação funcional oficial permanece 92/100. Não subir sem checklist ponderado e evidência acústica humana/física. As pendências acústicas continuam sendo três gravações PT-BR autorizadas, duas anotações independentes por gravação, duas execuções por gravação, adjudicação, métricas e teste físico Windows/Holyrics/projeção.


## Pré-registro E1-A — contrato do roteador em modo sombra (07/12/2026)
Protocolo: ler e cumprir `AGENTS.md` e `docs/WINDOWS_LAYOUT_RELEASE_POLICY.md`. Escopo Windows, serviços/testes sem UI. Não alterar layouts/XAML, `main`, player ou integração Holyrics. Não iniciar push em branch com CI ativa.

Pedido do usuário: avançar os lotes E1/S1/V1 mantendo o resultado original, preservando engines e exigindo revisão humana.

Intenção técnica desta etapa: formalizar e testar um roteador *shadow-mode* sem promover nem substituir timelines. O contrato proposto exige:
- Cada execução recebe uma referência de job, texto de referência e snapshot imutável do resultado original.
- Cada candidato tem ID e versão; erro/timeout/resultado inválido permanece como diagnóstico individual e não apaga o original.
- A comparação registra correspondência, omissões, extras, métricas de tempo apenas quando ambos os resultados possuem timestamps válidos e alinhados.
- Divergência lexical, divergência temporal, engine indisponível, timeout ou dado incompleto define `NeedsReview=true`.
- O resultado selecionado para consumo permanece sempre a origem original enquanto não houver adjudicação humana explícita.
- Nenhuma promoção automática, nenhuma mutação do resultado original, nenhum download de pesos e nenhuma confiança fonética inventada.

Proposta de arquivos isolados:
- Novo serviço `src/Lyravoxen.Desktop/Services/LyricEngineShadowRouter.cs`.
- Inclusão explícita no `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj`.
- Testes de isolamento no `tests/Lyravoxen.OfflineTests/Program.cs`: uma engine; duas engines concordantes; engines divergentes; exceção; lista vazia; timeout/resultado inválido; preservação byte-a-byte/lógica do original; NeedsReview obrigatório; sem promoção.
- A API do roteador será síncrona sobre resultados já produzidos nesta fase, sem gerenciar processo, rede ou instalação. Integração real com processos será fase separada depois de definir contratos de runtime e cancelamento.
- O nome “confidence” não será usado para similarity lexical. Métricas acústicas serão explicitamente não disponíveis até fonte acústica calibrada.

Critérios de aceite previstos:
1. Resultado original é preservado exatamente e retornado como resultado efetivo.
2. Cada engine candidata gera uma observação independente; falhas de uma engine não interrompem as demais.
3. Inconsistência torna NeedsReview obrigatório.
4. Não existe operação de autoaprovação/promote/apply.
5. Testes OfflineTests, C# lint, cloud CI e build Windows devem passar em cada variante.
6. Paridade funcional Principal/Equipe deve ser verificada sem alterar XAML/layout.

Status desta etapa: apenas pré-registro; sem implementação e sem CI própria.

## E1-A — roteador shadow-mode implementado na Principal (07/12/2026)
- Serviço criado: `src/Lyravoxen.Desktop/Services/LyricEngineShadowRouter.cs`.
- Compile Include adicionado ao projeto OfflineTests.
- Testes adicionados a `tests/Lyravoxen.OfflineTests/Program.cs` para acordo sem promoção, preservação/cópia isolada da timeline original, divergência lexical, falha/timeout de candidato e ausência de engines alternativas.
- Commits funcionais: router `3b26aa084ebd0fe4fbdba3a29b4a2290d483e450`; inclusão no csproj `854eecc72b1b29b061ec1a7b77c396d5063cab5d`; testes `36e2a8f42dc2aa3a36c51b10738b92e851e0a1fb`. Blob final de Program.cs: `a1f1eb0952fad5f4b867ab9c71db2609a22fa9df`.
- O serviço não executa engines, não baixa modelos, não promove resultados nem modifica o original. Cada candidato é observado isoladamente e NeedsReview é sempre true.
- Limitação: consome resultados já produzidos; ainda não está integrado à execução de processos reais nem à UI.
- Nenhum build local .NET foi possível nesta sessão; CI D2-A #2739 já estava ativa durante a edição. Não declarar E1-A validado até CI específica após conclusão segura da rodada.

## E1-A — hardening de limite computacional (07/12/2026)
- Revisão estática do novo roteador identificou que o comparador LCS subjacente aloca matriz O(n*m). Para evitar que um resultado candidato muito grande provoque alocação excessiva, foi adicionado limite prévio de 4.000.000 células antes de chamar o comparador.
- Commit: `454b65df3a8994ab1bcc75e0999f3b2439290e47`; arquivo `LyricEngineShadowRouter.cs`.
- Quando o limite é excedido, o candidato recebe observação não utilizável, falha diagnóstica e NeedsReview permanece true; o original continua efetivo.
- Revisão do diff/compilação ainda pendente; não há CI E1-A específica e não atribuir aprovação.

## D2-B — identidade de ocorrências por linha/estrofe (07/12/2026)
- `LyricOccurrenceIndexer.cs` agora acrescenta `LineIndex` e `StanzaIndex` às ocorrências, mantendo os campos anteriores e offsets originais de caracteres. Identidade global de cada token continua sequencial; `OccurrenceNumber` continua contando repetições do mesmo token normalizado ao longo da letra, inclusive refrões repetidos.
- A divisão de estrofes é inferida apenas por linhas em branco; não infere rótulos de seção como [Refrão] ou [Ponte]. Os campos `SectionIndex`/`SectionLabel` permanecem reservados e não são preenchidos, para evitar semântica inventada.
- Testes adicionados: repetição entre estrofes, índice de linha, índice de estrofe, grafia/offsets, LF e CRLF. Testes são lexicais/sintéticos, não evidência fonética ou acústica.
- Commits: indexer `c6d067263343eef98b570830f21450cd57037d33`; teste D2-B `7bad83a574b513140010d39b39065fd8351cb98b`. O comentário do contrato foi posteriormente clarificado em commit separado.
- Ainda precisa de revisão de limite de CRLF, execução dotnet/CI e portagem Equipe. Não declarar D2-B concluído até validação nas duas variantes.

## Fechamento desta rodada — D2-B / E1-A parciais, CI ainda ativa (07/12/2026)
- Não houve merge, alteração de main, XAML ou layout.
- Principal contém E1-A shadow-router e testes, incluindo limite de alocação antes do comparador quadrático. Implementação e testes estão registrados, mas sem build/CI posterior ao conjunto final de commits.
- Principal contém D2-B com LineIndex/StanzaIndex e testes LF/CRLF, repetição em estrofes e offsets. O índice segue lexical; SectionIndex/SectionLabel não são inferidos. Não declarar D2-B aprovado.
- D2-C, D2-D, S1 e V1 não foram implementados nesta rodada. Foram pré-registrados como escopos propostos e exigem trabalho próprio. S1 não pode gerar métricas até receber corpus autorizado e anotações humanas.
- Equipe ainda não contém LyricOccurrenceIndexer.cs nem LyricEngineShadowRouter.cs; OfflineTests.csproj e Program.cs da Equipe não contêm testes desses lotes. Paridade D2-A/D2-B/E1 segue pendente.
- CIs na última checagem: Equipe #2736/run 47937188019 em andamento no SHA cf05a63620b5bbc1a65cc93a7412b088f4f73392; Principal #2739/run 47938500960 em andamento no SHA 8d25fee2b71cb4308fea5bb4a79438c587a6b240. Nenhum artefato dessas execuções foi listado. Não disparar pushes/re-runs por cancel-in-progress true.
- Progress score permanece 92/100. Nenhum incremento autorizado: checklist de validação ponderada, evidências acústicas e aceite físico continuam pendentes.
- Próxima sequência operacional: reconsultar #2736 e #2739; corrigir somente falhas concretas dos logs; quando ambas estiverem terminais, espelhar D2-A/D2-B/E1-A seletivamente na Equipe; validar cada branch sem concorrência; avançar D2-C; criar S1 runner mantendo métricas ausentes até corpus real; implementar V1 registry local sem downloads; definir contrato fonético D2-D sem alegar cobertura não medida.
- Não confundir commits de implementação da Principal com SHAs efetivamente validados pelas CIs pendentes.

## E1-A — validação da timeline original antes dos candidatos (07/12/2026)
- Revisão adicional encontrou cenário em que uma timeline original inválida ainda permitia tentar comparar candidatos. O roteador agora bloqueia a comparação de todos os candidatos quando a origem está inválida, registra cada observação como não utilizável e preserva NeedsReview.
- Commit: 12d6d123fe655f48009b690d28c8e9c52947b071.
- Esta é uma correção baseada em inspeção estática; ainda requer testes de regressão e CI. Não declarar E1-A validado.

## Pré-registro desta continuação — correção D2-B e diagnóstico D2-C (07/12/2026)
Pedido do usuário: avançar mais lotes nesta conversa, preservar o histórico no GitHub e preparar comando de retomada. Sugestão técnica desta etapa: corrigir o cálculo de estrofes para reconhecer linhas vazias LF/CRLF e criar relatório D2-C derivado das comparações já existentes, com omissões/extras por janela e drift temporal observado. Decisão aprovada: manter escopo Windows, sem layouts/XAML, sem main/merge, sem promoção automática, sem métricas acústicas inventadas.
Arquivos planejados na Principal: `LyricOccurrenceIndexer.cs`, novo serviço `VocalAlignmentDiagnosticsService.cs`, `Lyravoxen.OfflineTests.csproj`, `Program.cs`. Após validação estática, portar seletivamente para Equipe sem sobrescrever fixtures próprias. Os relatórios são diagnósticos de timelines previamente temporizadas; não são medição de qualidade acústica.

## Pré-registro V1-A — manifesto local de engines sem download (07/12/2026)
Pedido: avançar o gerenciador de tecnologias V1. Proposta técnica: criar catálogo local declarativo com identidade, versão, origem, licença, SHA-256, runtimes suportados, estado habilitado/desabilitado e metadados de rollback. O componente não instala, baixa, executa ou substitui engines; upgrades são apenas comparações de manifestos e exigem aprovação humana explícita. Arquivos previstos: `TechnologyEngineRegistry.cs`, inclusão no OfflineTests csproj, testes de validação/hash/compatibilidade/comparação/rollback e documentação. Sem alterações de UI, layouts, XAML ou workflow.

## Pré-registro S1-A — avaliador de benchmark com gate humano (07/12/2026)
Pedido: avançar benchmark S1 sem inventar corpus ou resultados. Proposta técnica: criar avaliador puro que só calcula métricas quando recebe, por gravação, duas anotações independentes e adjudicação humana explícita, além de pelo menos duas execuções do motor. Métricas: latência mediana/P95/máxima, omissões/extras, precisão/cobertura lexical e drift temporal comparado à referência adjudicada. O avaliador não cria gravações, não simula resultados de produção, não afirma qualidade acústica. Arquivos planejados: `LyricSyncBenchmarkService.cs`, OfflineTests csproj/Program.cs e portagem Equipe. Testes sintéticos cobrem apenas aritmética/guardas, não benchmark acústico real.

## Avanço D2-B fix / D2-C / S1-A / V1-A — 07/12/2026
- D2-B: corrigido cálculo de `StanzaIndex`. A implementação anterior verificava a linha atual (que contém o token) e não contava a linha vazia anterior; agora conta as linhas vazias cruzadas ao avançar para a próxima linha e colapsa sequências de linhas vazias em uma única fronteira de estrofe. Compatível com LF/CRLF. Commit Principal/Equipe do indexer: blob final `212c697e3f6df6ab2016e84a463d9af86b84f0ad`.
- D2-C: novo `VocalAlignmentDiagnosticsService.cs` gera janelas determinísticas por número de palavras, matched/missing/extra, offset inicial/final e drift observado por trecho. Tokens extras são atribuídos a uma única janela (após a ocorrência correspondente anterior), sem duplicação. NeedsReview permanece true; só compara timelines já temporizadas e não mede fonemas/precisão acústica.
- S1-A: novo `LyricSyncBenchmarkService.cs` exige duas anotações humanas independentes (não adjudicadas), exatamente uma referência adjudicada e ao menos duas execuções da mesma versão de engine para cada gravação. Calcula latência mediana/P95/máxima, precisão/cobertura lexical, omissões/extras e mediana do drift. Sem os insumos humanos reais, não produz métricas.
- V1-A: novo `TechnologyEngineRegistry.cs` valida manifesto local (ID/nome/versão/origem HTTPS ou file/licença/SHA-256/runtimes/data), verifica hash de payload e compara versões/compatibilidade, guardando o manifesto atual como rollback. Não baixa, instala, executa ou promove engines.
- Testes sintéticos adicionados ao OfflineTests para D2-C, S1 e V1; a cobertura de D1d e os casos anteriores D2-B/E1 foram preservados. Inspeção estática confirmou inclusões no csproj, marcadores de testes e delimitadores equilibrados; nenhum `dotnet`/CI foi executado após esses commits nesta rodada.
- Paridade de implementação/testes preparada nas branches Principal e Equipe; exige CI completa em cada SHA antes de aprovação. Não alterar layouts/XAML, main ou fazer merge. Progresso oficial permanece 92/100.
- Pendências: revisão compilada/CI, validar edge cases do comparador/benchmark, integrar router a executores reais apenas após contratos de runtime, D2-D contrato fonético, corpus autorizado de três gravações PT-BR com duas anotações independentes cada, adjudicação, seis execuções e teste físico Windows/Holyrics/projeção.


## Auditoria e marco D2-B/D2-C/S1-A/V1-A — CI #2794/#2795 aprovada (2026-12-07)

### Pedido e decisões
- Pedido do usuário: avançar o máximo possível em lotes Windows, evitar repetir CI/testes aprovados, preparar os testes reais acústicos e preservar toda a continuidade no GitHub.
- Decisões aprovadas mantidas: somente branches `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); não alterar `main`, não fazer merge automático, preservar layouts/XAML, manter WhisperX como baseline sem substituição sem benchmark.
- Proposta técnica do agente nesta etapa: fechar primeiro contratos de evidência fonética, execução shadow isolada e persistência do registro, mantendo aprovação humana explícita. Esta proposta não autoriza troca de engine nem mudança visual.

### Auditoria CI — resultados reais
- Principal: HEAD funcional `632ef8179edb396cca395eee71e07a8a6d23dd51`; Actions #2794 / run `47948916131`; jobs `cloud-worker-tests` (147081530506) e `build` (147082388936) COMPLETED/SUCCESS.
- Equipe: HEAD funcional `dcc68f7bae081d299b204dbbf438a79a1b49fa40`; Actions #2795 / run `47948996510`; jobs `cloud-worker-tests` (147081797086) e `build` (147082674516) COMPLETED/SUCCESS.
- Cloud CI validou Test offline media service, Help coverage, C# static checks, AI technology parity, asset/worker payload integrity, WhisperX evaluator diagnostics, Cloudflare Worker, Playwright Chromium, formulário público e página remota móvel. Na Principal os logs reportam formulário 25 ok/0 falhas e celular 160 ok/0 falhas; as etapas equivalentes da Equipe terminaram success.
- Build Windows dos dois runs terminou SUCCESS.
- Artefatos Principal: Windows x64 ID 16118690381 (87,981,618 bytes); portable ID 16116953058 (87,982,477 bytes); installer ID 16115834900 (62,536,415 bytes).
- Artefatos Equipe: Windows x64 ID 16116144377 (88,008,801 bytes); portable ID 16118865178 (88,008,286 bytes); installer ID 16118920184 (62,544,619 bytes).
- Todos não expirados na consulta; expiração 2027-03-07. SHA-256 de ZIP/EXE ainda não calculado. Não alegar hashes.
- Observados avisos não bloqueantes de depreciação Node 20 em actions/* e depreciação do módulo punycode; registrar backlog de atualização de actions/runtime, sem tratar como falha deste run.

### Limites funcionais constatados por leitura dos serviços
- D2-B: indexador lexical fornece identidade global, ocorrência repetida, linha/estrofe, grafia e offsets de origem, inclusive LF/CRLF. Não reconhece fonemas, nem rótulos semânticos de seção.
- D2-C: diagnóstico segmentado contabiliza matches/omissões/extras, offsets e drift observado em timelines já existentes. Não estima qualidade acústica.
- E1-A: shadow router preserva timeline original, mede divergência lexical/temporal, trata falha/timeout relatados, NeedsReview obrigatório e limita comparações LCS a 4.000.000 células. Ainda recebe resultados já produzidos; não cria processos, não executa engine, não gerencia timeout real, isolamento ou fallback real.
- S1-A: avaliador exige duas anotações humanas independentes, uma referência adjudicada e pelo menos duas execuções por gravação/versão; calcula métricas lexicais e latência. Não coleta nem cria corpus e não fornece métricas quando os gates não são atendidos.
- V1-A: registry valida manifestos, versão, licença, origem, SHA-256, runtimes e avaliação de upgrade/rollback de manifesto. Ainda não é persistente, não instala/atualiza engine e não faz rollback de payload.

### Estado e score
- Score funcional oficial permanece 92/100. CI verde e testes sintéticos não equivalem a precisão acústica nem aceite em culto/projeção.
- Não afirmar D2 completo: D2-D (evidência fonética/avaliação por fonema) não está integrado a alinhador acústico calibrado.
- Não afirmar E1 completo: executores reais, isolamento, timeout/cancelamento, fallback e UI/revisão humana ainda pendentes.
- Não afirmar S1 benchmark definitivo: faltam três gravações autorizadas cantadas PT-BR, duas anotações independentes por gravação, adjudicação, duas execuções por gravação (seis), métricas reais e pacote de auditoria.
- Não afirmar V1 completo: faltam persistência, histórico imutável, instalação/upgrade controlados, validação de assinatura/proveniência, rollback de runtime e testes de recuperação.
- Falta teste físico Windows 10/11 em máquina real, Holyrics, troca de música, projeção e estabilidade de sessão.

### Próxima implementação planejada (não declarar concluída até commit/CI)
- D2-D: contrato versionado de evidência fonética PT-BR, com token/ocorrência, IPA ou sequência de fonemas, origem da transcrição, confiança por fonema separada de score lexical, alinhamentos/intervalos, convenções para vogais nasais, encontros consonantais, clíticos e repetições; UNKNOWN permitido e NeedsReview por padrão; nenhuma confiança acústica inventada. Contrato não alegará avaliação fonética sem backend suportado.
- E1-B: interface de executor com processo filho isolado, argumentos sem shell, diretório de trabalho exclusivo, timeout wall-clock, cancelamento, limites de memória/CPU, captura stdout/stderr, validação de saída, path sandbox/reparse guard e fallback seguro; retorno shadow sempre separado do timeline original.
- V1-B: armazenamento JSON versionado/atômico do registry, histórico append-only, migração de schema, validação de arquivo/hash, restauração transacional de manifesto e rollback controlado, sem download automático nesta etapa.
- S1-B: manifesto e estrutura de pacote de corpus anonimizado/autorizado, formato de anotação e adjudicação, checklist de consentimento/licença e gerador de relatório que recusa conjunto incompleto. Sem gravações reais ainda, nenhuma métrica de produção.
- Portar por commit seletivo para as duas branches e validar CI de cada SHA, sem tocar XAML/layout.
- Não empilhar push se workflow concurrency cancel-in-progress estiver ativo; fazer uma branch por vez e confirmar runs/artifacts por SHA.

### Próxima ação do usuário para testes reais
- Selecionar três gravações cantadas PT-BR para as quais tenha autorização de uso e disponibilizá-las, com letra exata de cada gravação. O fluxo exige duas anotações independentes por gravação e uma adjudicação humana por gravação; as duas execuções do engine são feitas sobre cada gravação. Não usar dados sintéticos para score.
- Separadamente, executar artefatos em Windows 10/11 e verificar abrir app, Assistente IA, sincronizar letra, avançar/voltar, saída de projeção/Holyrics, desconectar/reconectar e estabilidade prolongada.

### Regra de continuidade
- Antes de cada lote: AGENTS.md e os documentos centrais de continuidade/política; pré-registro no histórico e retomada antes de editar implementação. Depois de cada marco: atualizar os quatro documentos. Preserve todo o histórico anterior, acrescente esta seção e não reescreva o passado.


## Lote D2-D / E1-B / S1-B / V1-B — código e testes em validação CI (2026-12-08)
- Serviços implementados nas duas branches: `PhoneticEvidenceContract.cs` (schema PT-BR ligado a WordIndex/OccurrenceNumber/grafia original; IPA, evidência por fonema, tempos/confiança opcionais; NeedsReview obrigatório e estado Unknown explícito); `EngineExecutorContract.cs` (ProcessStartInfo sem shell, ArgumentList, diretório de trabalho absoluto, timeout/cancelamento, stdout/stderr limitados, encerramento da árvore via WorkerProcessLifecycle); `PersistentTechnologyEngineRegistry.cs` (JSON local versionado, revisão, histórico, escrita temporária/atômica, rollback de manifesto); `BenchmarkCorpusManifest.cs` (exatamente três gravações PT-BR, consentimento/direitos, paths relativos confinados, sem reparse point e SHA-256 físico).
- Testes do OfflineTests adicionados: evidência Unknown e Available; rejeição de idioma/NeedsReview/mismatch de ocorrência; persistência entre instâncias e rollback de manifesto; manifesto de três itens com hash e rejeição de dois itens; executor de processo fixture sem shell.
- Correção durante revisão estática: marca de truncamento de saída do executor escapada como `\n` literal C#; fixture de processo duplicada/removida e teste de execução garantido. Arquivos de serviço e csproj confirmados idênticos nas duas branches; Program.cs também alinhado byte-a-byte antes dessa última correção e novamente verificado após portagem.
- Commits de implementação foram registrados no histórico da branch (ver commits recentes da branch); a CI ainda precisa confirmar compilação e execução. Não alegar aprovação local: este ambiente não dispõe de dotnet.
- Limite explícito: executor cria processo filho, mas não é sandbox OS; CPU/RAM/job object e ACL/low-integrity/AppContainer ainda requerem hardening Windows. Não conecta automaticamente outro engine nem integra fallback em produção. Contrato fonético não prova que o modelo gera evidência fonética confiável. V1 rollback restaura somente manifesto, não executáveis/pesos. S1-B valida o pacote, não gera rótulos nem métricas.
- Score permanece 92/100. Faltam três gravações autorizadas, seis execuções (duas por arquivo), duas anotações independentes e adjudicação por gravação, benchmark humano/acústico, e ensaio físico Windows/Holyrics.
- Próximo passo: validar CI exata de cada SHA. Corrigir somente falhas reais. Depois integrar E1 com o WhisperX atual e a UI de revisão sem mudar layout; implementar limites nativos Windows e restauração/rollback de payload; completar D2-D apenas com backend que emita fronteiras fonéticas validadas.


## Registro de CI — teste remoto móvel assíncrono (2026-12-08)
- Principal #2824: cloud-worker-tests e build SUCCESS; artefatos gerados.
- Equipe #2826: falha isolada em `tests/js/phone.test.mjs`, assertion de sincronização exata (217 ok, 1 falha); build não executado por dependência.
- A investigação aponta condição de corrida no teste: o estado inicial oculto de `confirmbox` satisfaz a espera antes de `pollLive()` renderizar o status. Pré-registrado aguardar o texto do status no DOM. Não altera separação vocal, alinhador, runtime, launch ou layout.
- Score permanece 92/100; testes UI não substituem benchmark acústico.


## Validação Windows Principal — CI #2827 (2026-12-08)
- Run `47977281557`, SHA `ef4d30a5cf8edbcd46fb25a3b006de5c1fd82e19`: `cloud-worker-tests` e `build` COMPLETED/SUCCESS.
- Testes remotos móveis passaram após corrigir a espera assíncrona no Playwright; build Windows e três artefatos publicados: x64 ID `16131895342`, portable ID `16130833757`, installer ID `16131770147`.
- Nenhuma mudança em separação vocal, engine, XAML ou geometria. O ajuste é somente de sincronização do teste.
- A tela de abertura precisa de confirmação: o workflow continua gerando splash compacto, enquanto existem assets Windows 1920x1080 e oficial 1080x1920 não referenciados. Não tratar como entrega visual final até resolver.
- Métricas acústicas e teste físico permanecem pendentes.


## NOVA DIRETRIZ APROVADA — Identidade musical, sincronização sem erro e Estúdio IA (2026-12-08)
- Usuário esclareceu falha crítica: vídeo em reprodução e letra exibida eram músicas completamente diferentes, não simples drift temporal. Hipótese a investigar: associação indevida por equivalência/cache; causa raiz ainda não comprovada.
- Regra fail-closed: identidade da gravação e letra devem ser verificadas antes do alinhamento/projeção. Sem certeza, bloquear nova letra e preservar última projeção válida. Nunca projetar letra de outra música.
- Um único estado/timeline deve alimentar player, prévia e projeção. Cache por video ID + fingerprint do áudio analisado + hash da letra + versão de modelos/pipeline; não reutilizar equivalência aproximada sem prova.
- Preparação automática aprovada em Ao Vivo, Próxima Música e Pedidos; botão IA no Ao Vivo passa a diagnosticar/corrigir sessão atual, não navegar para a aba IA.
- Projeção por buffer de 3/4/5 linhas, sem duplicar ocorrência, respeitando repetições reais da música. Holyrics exige ACK/confirmação real de envio/encerramento.
- Pesquisa técnica registrada em docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md: Chromaprint/AcoustID como fingerprint auxiliar; turbo-lyrics, Singhouse/lyricsync, UltraStarKaraokeMaker e WhisperX/wav2vec2 como candidatos a benchmark PT-BR; MelBand-RoFormer/BS-Roformer e pymss para separação opcional; MOSS-Music como segunda opinião experimental pesada; ComfyUI e Wan2.1 como candidatos ao Estúdio IA.
- Estúdio IA aprovado: área central ampla de pesquisa/criação/visualização e navegação lateral para Música, Pesquisa, Imagens, Vídeos/Animação, Projetos e Motores/Atualizações. Pesquisa não pode ser apenas navegador externo.
- Compatibilidade: diagnóstico AVX/AVX2, memória/GPU, dependências Whisper DLL; perfil CPU sem AVX2 e fallback. Não presumir que presença de DLL significa carregamento válido.
- Testes bloqueantes: caso de letra de outra música deve ser rejeitado; três gravações PT-BR autorizadas, seis execuções, duas anotações independentes/adjudicação e ensaio físico Windows/Holyrics.
- Score continua 92/100. Pesquisa não significa implementação; tecnologias devem passar auditoria de licença, hardware e benchmark.
- Preservar Principal/Equipe, não alterar main, não fazer merge, não tocar Android/APK. Detalhes, URLs, licenças, critérios e ordem de lotes estão no documento técnico.

Consulte também `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md` para o pipeline, pesquisa, critérios e lotes detalhados.


## Hotfix fail-closed — bloqueio de letra de gravação não verificada (2026-12-08)
- Inspeção do código encontrou uma rota de risco concreta em `LyricsPreviewService.CheckAsync`: `FindEquivalentSavedVideo` podia retornar a ficha/cues de outro VideoId como `Availability.Library`, com base em título/canal, e armazenar esse resultado sob o VideoId consultado. Isso é compatível com o sintoma relatado (músicas diferentes), embora o log fornecido não prove sozinho que essa rota específica foi a causa da letra exibida.
- Alteração aplicada nesta branch: equivalência de outra gravação permanece somente como candidata/log para revisão; não retorna mais a ficha salva como letra do destino.
- Alteração aplicada em `MainWindow.xaml.cs`: cues sincronizados do catálogo LRCLIB não são enviados automaticamente à projeção enquanto `SourceVideoId` não comprovar identidade exata com o vídeo atual. O resultado permanece candidato; a projeção automática é bloqueada.
- Comportamento intencional temporário: pode tocar vídeo sem letra automática quando a gravação não está validada. É preferível não projetar do que projetar letra de música diferente. A próxima implementação deve substituir este bloqueio por validação acústica forte e não por fuzzy title matching.
- Principal: serviço commit `4bbdd54c1c74b34b38a24ee2a06f0a366db224b7`; MainWindow commit `e316f94ddd9474a96a4bedcf30eafc214f777d59`.
- Equipe: serviço commit `d8f85da671bf1a0b8ad386e863f4b3eec343e623`; MainWindow commit `3a95a7bc66fe7227f57d722484156ee159b3cd8a`.
- CI e compilação destas alterações ainda pendentes de confirmação. Não considerar hotfix validado até CI verde e teste de regressão de letra de outra música.
- Não alterados: layouts, XAML, main, merge, Android/APK. Score oficial permanece 92/100.
