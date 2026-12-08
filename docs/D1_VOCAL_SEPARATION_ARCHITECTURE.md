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


## D1c — implementação Principal em validação; portagem Equipe pendente
- Principal: commit `233fae2c8402974c7c0edfc3c08c69b4a2e00887`; CI #2727 `47930421114` em andamento. Não copiar código para Equipe antes da CI Principal terminar com sucesso.
- Após aprovação, portar seletivamente `VocalAlignmentComparisonService.cs`, include no OfflineTests csproj e testes D1c para Equipe. Preservar arquivos/layout próprios. Não afirmar D1c concluído nas duas variantes até CI #2728 (ou próximo run real) e artefatos.


## D1c — Principal aprovada; portagem Equipe iniciada (07/12/2026)
- Principal D1c commit `233fae2c8402974c7c0edfc3c08c69b4a2e00887`, run #2727 / `47930421114` COMPLETED/SUCCESS, com três artefatos Windows registrados na Principal.
- Próxima implementação Equipe: portar somente `VocalAlignmentComparisonService.cs`, adicionar seu Compile Include ao OfflineTests csproj e inserir as assertions D1c no Program.cs da Equipe. Não substituir arquivos inteiros; preservar o delta já feito em D1b e diferenças preexistentes.
- Exigir CI Equipe com cloud tests, build Windows e três artefatos. Não marcar D1c concluído nas duas variantes antes desse run.
- O comparador nunca aprova automaticamente; relatório sempre `RequiresHumanReview=true`. Sem áudio real/engine neural. Score permanece 92/100.


## Pré-registro de retomada D1d → D2 → E1 (07/12/2026)

Pedido do usuário: continuar exclusivamente Lyravoxen Windows nas branches feature/ai-sync-original-left (Principal) e feature/ai-sync-equipe-right (Equipe), preservar layouts aprovados, não alterar main, não mesclar automaticamente e avançar o máximo possível com evidências reais.

Auditoria confirmada nesta sessão:
- Principal D1d: SHA de código 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729 / run 47933265198 COMPLETED/SUCCESS.
- A CI publicou três artefatos: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes). Todos não expirados na consulta.
- Branch principal avançou depois por commit documental 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir HEAD documental com SHA testado.
- D1d não está espelhada na Equipe: WaveAudioSignalAnalyzer.cs retorna 404 na branch feature/ai-sync-equipe-right. Head da Equipe consultado: 125fb5611208fe2b0d897f6db7d128c40b0249ac (documental/pré-registro D1d).
- O workflow .github/workflows/windows-build.yml consultado na Equipe inclui Equipe mas não Principal no filtro push e job build; tem workflow_dispatch. Não presumir execução automática para Principal via push nesse workflow. concurrency usa cancel-in-progress: true; não empilhar pushes na mesma branch.
- A análise de sinal PCM cobre peak, RMS, DC offset, clipping fraction, near-silence fraction; suporte PCM inteiro 8/16/24/32; flags apenas diagnósticas. WAVE float, FLAC e codecs comprimidos seguem fora do escopo.
- A regra de layout em docs/WINDOWS_LAYOUT_RELEASE_POLICY.md foi lida: sempre manter Principal + Equipe, preservar XAML/layouts, validar CI completa e artefatos; quatro pacotes mínimos (instalável + portable nas duas variantes).
- O AGENTS.md foi lido; exige registros antes de implementar, sem reescrever história. As leituras das quatro docs centrais em Equipe foram bem-sucedidas. Alguns arquivos auxiliares solicitados não foram encontrados na branch, registrar lacuna se necessário.
- WordCueAligner atual é alinhador ASR/lexical sequencial, normaliza com regex ASCII após remoção de diacríticos; não é alinhador fonético PT-BR nem medidor de confiança acústica. Nenhum arquivo de fonemas encontrado pelo code search (o code search retornou vazio, evidência não conclusiva).
- Pontuação musical oficial permanece 92/100. Sem áudio real PT-BR, sem dupla anotação humana, sem seis execuções B2, sem aceite físico Windows/Holyrics nesta sessão.
- Próximos arquivos planejados: portar D1d seletivamente para Equipe após pré-registro; criar testes D2 de ocorrências/refrões/ordem/drift sem inventar timestamps; projetar E1 como roteador que nunca substitui o original e força NeedsReview em divergências. D2/E1 precisam de arquitetura e testes específicos, não prometer precisão fonética sem motor comprovado.
- Não alterar MainWindow.xaml, geometrias, worker, layouts ou main. Não implementar engine fonética externa nem baixar modelos até licença/runtime/compatibilidade e comparação controlada validados.


## Pré-registro de continuidade D1d → D2 → E1 — 07/12/2026
Protocolo: seguir AGENTS.md e docs/WINDOWS_LAYOUT_RELEASE_POLICY.md antes de qualquer implementação. Pedido do usuário: Lyravoxen Windows apenas; manter branches Principal/Equipe separadas; preservar layouts; não alterar main nem realizar merge; não repetir builds aprovados.

Auditoria GitHub:
- D1d Principal código SHA 4dfd38bbec46a9a661b13d1b8ae77d0f69d657f5; CI #2729/run 47933265198 COMPLETED/SUCCESS.
- Artefatos dessa CI: Windows x64 ID 16111896468 (87,963,457 bytes); Portable ID 16112340420 (87,961,945 bytes); Installer ID 16110217942 (62,515,198 bytes); todos não expirados na consulta.
- HEAD documental posterior da Principal: 06d1a1c41fb8765ab5970c56b2d2aa28ae6c66a9. Não confundir SHA documental com SHA validado pela CI.
- Equipe ainda não contém src/Lyravoxen.Desktop/Services/WaveAudioSignalAnalyzer.cs (consulta 404). HEAD documental consultado da Equipe antes dos novos registros: 125fb5611208fe2b0d897f6db7d128c40b0249ac.
- Quatro documentos centrais foram lidos na Equipe e atualizados em commits separados antes de qualquer implementação: MEMORIA_CONTINUA, RETOMADA_ATUAL, AI_LYRICS_SYNC_ENGINE_PROGRESS e D1_VOCAL_SEPARATION_ARCHITECTURE.
- Workflow .github/workflows/windows-build.yml lido na Equipe: evento push inclui Equipe, não Principal; job build também não inclui Principal em push. workflow_dispatch está habilitado. concurrency group por ref tem cancel-in-progress=true. Não empilhar pushes; Principal precisa de disparo por workflow_dispatch seguro para validação futura.
- AGENTS.md e WINDOWS_LAYOUT_RELEASE_POLICY.md lidos. Preservar os dois XAML e as geometrias; artefatos de ambas as variantes necessários.
- D1d analisa WAV PCM inteiro 8/16/24/32 em streaming e calcula peak, RMS, DC offset, clipping e near-silence. Flags apenas diagnósticas; WAV float, FLAC e comprimidos seguem fora do parser.
- WordCueAligner existente é lexical/ASR e normaliza para ASCII após remover diacríticos; não é alinhador fonético PT-BR nem confiança acústica calibrada.
- B2 ainda sem corpus real: faltam 3 gravações cantadas PT-BR autorizadas, 2 anotações independentes por gravação, 2 execuções por gravação (6 execuções), adjudicação e medições comparativas; falta aceite físico Windows/Holyrics/projeção.
- Progresso funcional permanece 92/100. Não acrescentar pontos por CI sintética.
- Próximas etapas: D1d Equipe seletiva após confirmar os mesmos testes e referências locais; D2 com ocorrências/refrões/ordem/drift e contrato explícito sem inventar tempo; E1 router com comparação, preservação do original e NeedsReview obrigatório. Não reivindicar fonemas PT-BR até existir um motor implementado e avaliado. Não baixar modelos/weights antes de licença, hash, runtime e compatibilidade.


## D1d — portagem de código e regressão Equipe (07/12/2026)
- Pré-registro documental desta etapa está nos quatro documentos da Equipe, com commits prévios 340e1fae (memória), 15bb365c (retomada), 0bc55e90 (progresso) e 93d36cd1 (arquitetura).
- Portado somente WaveAudioSignalAnalyzer.cs da implementação Principal (blob de origem 4c51c11d) para Equipe: commit 6713ba1821cb09cf0d16bee5befb9b00c988fc7f.
- Adicionado Compile Include ao OfflineTests: commit 6a426a050f3e8060086ee3c6facde0d883f8d869.
- Adicionadas assertions independentes para PCM saudável, silencioso e clipping: commit be6c46215d0f0af1153a87ac0e5bc770bf32364c.
- A CI completa ainda não foi acionada/verificada. Não declarar D1d Equipe concluída até confirmar cloud tests, build Windows e artefatos desta execução.
- Próxima ação: revisar arquivo/testes e atualizar os quatro documentos com resultado; depois disparar validação apenas da Equipe, evitando concorrência. O workflow atual possui cancel-in-progress=true.

## D1d Equipe — correção baseada em falha comprovada (07/12/2026)
- CI #2732/run 47936829219 no commit be6c46215d0f0af1153a87ac0e5bc770bf32364c falhou exclusivamente no job cloud-worker-tests, etapa Test offline media service; job Windows foi skipped e nenhum artefato foi gerado.
- Log exato: CS0103 em Program.cs linhas 585, 595 e 601; CreatePcmWave não existia no Program.cs da Equipe.
- Comparação com a Principal demonstrou helper existente MakePcmWav(short[]). Corrigidos somente os testes D1d para reutilizar esse helper existente, preservando serviço e produção.
- Correção commit f40834fa2636b73b168b6c36a4645939b0fadbf0. Necessária nova CI para confirmar a correção.
- As execuções intermediárias #2730 (serviço) e #2731 (csproj) foram canceladas por pushes subsequentes no mesmo grupo de concurrency; não usar como validação.
- Workflow ainda precisa incluir Principal nos eventos push e no job build. A inclusão seletiva de Principal+Equipe foi registrada em workflow commit 56029b0a48bf255f077039b7d858d9c55f731b39, mas nenhuma CI foi acionada após essa alteração nesta anotação.

## D1d Equipe — segunda correção baseada no log CI (07/12/2026)
- CI #2734/run 47936971144, SHA f40834fa2636b73b168b6c36a4645939b0fadbf0, falhou em Test offline media service por símbolos/escopo não existentes no arquivo Equipe: sourceDir e MakePcmWav (CS0103); build Windows não iniciou e não houve artefatos.
- A versão Principal demonstrou o helper MakePcmWav dentro do escopo local do teste, não acessível pelo ponto de inserção usado na Equipe. A correção anterior usou referências inválidas por inferência de outra variante.
- Testes D1d foram reescritos na Equipe usando o root temporário e MakeWav helper local já existente nessa branch. Commit: a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc.
- Necessária nova CI. Não atribuir D1d Equipe aprovado e não reutilizar artefatos anteriores. Revisar próxima falha pelo log exato antes de editar.
- Commits de documentação imediatamente anteriores mantêm o detalhe histórico da primeira falha e correção.

## D1d Equipe — terceira correção de fixture (07/12/2026)
- CI #2735/run 47937078195 no SHA a202a23b5ca4a9f55e734a42de13c47ef9b8f3fc falhou em cloud-worker-tests/Test offline media service, sem execução de build Windows e sem artefatos.
- Erro exato: CS0103 MakePcmWav não existe no escopo no ponto onde os testes D1d foram inseridos. A helper existente na Principal é escopada dentro de outro bloco e não pode ser presumida acessível na Equipe.
- Correção: D1d agora usa um helper local BuildD1dPcmWav, definido no próprio bloco de teste, para construir fixture WAV PCM 16-bit mono; arquivos de fixture ficam no root temporário existente. Commit cf05a63620b5bbc1a65cc93a7412b088f4f73392.
- A próxima CI deve confirmar compilação e execução das assertions; D1d Equipe continua pendente até SUCCESS e artefatos.

## Observação de runner CI #2736 (07/12/2026)
- Run 47937188019, SHA cf05a63620b5bbc1a65cc93a7412b088f4f73392: no último estado consultado, job cloud-worker-tests permanece in_progress; steps 7–13 SUCCESS; step 14 Install Playwright Chromium in_progress; Test public request form e Test mobile remote page ainda pending; build Windows depende do job cloud e ainda não iniciou; nenhum artefato disponível na consulta.
- A consulta via API repetida não avançou o updated_at após 22:44:14Z, mas isso não é evidência suficiente para cancelar/reiniciar o run. Não fazer push concorrente nem declarar CI pendente permanentemente. Próxima sessão deve verificar run #2736 antes de qualquer novo push.
## Portagem seletiva D2-A/D2-B/E1-A para Equipe — 07/12/2026
- Serviços adicionados sem tocar em layouts/XAML: `LyricOccurrenceIndexer.cs` (commit 2cfc5c7c49d5b005469bb2148ee468d6cb0089a9) e `LyricEngineShadowRouter.cs` (commit e37002981d13ed58a02f59d18ddf4c308ba3e6f9).
- OfflineTests csproj atualizado para compilar ambos: commit 9537642719a498a1b75d7d5722f30737bfae74f0.
- Casos de teste D2-B e E1-A portados seletivamente ao Program.cs da Equipe: commit a1db4b3ea3237a8e392c7a8462b57663c7eceda3. A portagem preservou os testes D1d locais já existentes, incluindo o helper BuildD1dPcmWav.
- Não houve substituição integral de Program.cs ou csproj; os deltas foram acrescentados aos arquivos próprios da Equipe.
- CI ainda não disparada para estes commits. A CI D1d #2736 continuava ativa na última leitura, então não empilhar push na branch Equipe antes de encerrar o run.
- Paridade de código/testes proposta concluída no working tree Git, mas aceitação depende de CI e inspeção de diff; não declarar D2-B/E1-A concluídos/validados.

## D2-B/E1-A na Equipe — preservação dos testes D1d (07/12/2026)
- Portagem seletiva inicial dos serviços e testes D2-B/E1-A executada nos commits já registrados nesta seção.
- Revisão comparativa identificou que a cópia de blocos de teste não incluía as assertions de sinal PCM D1d específicas da Equipe. Para não regredir D1d, foram restauradas as três assertions (sinal saudável, silêncio e clipping) com helper self-contained `BuildD1dPcmWav` local ao bloco novo, preservando também as fixtures e helper existentes da Equipe.
- Commit corretivo de testes: `73402237d1ffc7c8f905a307a0cfab1e7294fa7b`.
- Inspeção estática pós-edição: delimitadores de bloco equilibrados; testes D1d, D2-B e E1-A presentes; helper auto-contido presente. Isso não substitui compilação.
- CI #2736 ainda estava em andamento na última observação; não iniciar novo push/re-run até terminar por causa de cancel-in-progress.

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


## Validação Windows Equipe — CI #2828 (2026-12-08)
- Run `47977289282`, SHA `77e75e4c1364e5e2ff93fbb93efc2aee85dcaaa9`: `cloud-worker-tests` e `build` COMPLETED/SUCCESS.
- Testes remotos móveis passaram após corrigir a espera assíncrona no Playwright; build Windows e três artefatos publicados: x64 ID `16131695872`, portable ID `16131277285`, installer ID `16131720834`.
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
