# RETOMADA ATUAL — LYRAVOXEN AI LYRICS SYNC ENGINE

Atualizado: 2026-12-06
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: `feature/ai-lyrics-sync-engine`
Escopo: Windows Desktop do motor IA de sincronização de letras. Não alterar `main`; não fazer merge; não tocar em Android/APK/DeX/PhoneBox. Independência de Holyrics/Rolyrics continua separada.

## Estado confirmado — atualização 2026-12-06

- Branch exclusiva: feature/ai-lyrics-sync-engine; escopo Windows Desktop. Não alterar main, não fazer merge e não tocar em Android/APK/DeX/PhoneBox.
- Progresso ponderado oficial: **92/100**. A checklist ponderada é a fonte única.
- Último código validado: a809c82407d5593856d1a27cd67c5aac7c9ccccd, CI Windows #2280 / Run 47701274348, completed/success.
- Lote 59 concluído: runner de aceite reforçado contra caminhos absolutos/path traversal (incluindo symlinks), duplicatas byte-a-byte de áudio, resposta worker inválida, duração/tempos/score/recursos inválidos e falso pareamento de tokens sem conteúdo normalizado.
- Teste CI confirmou contrato de worker e guardas de entrada/saída; Build, Test cue timeline, portable ZIP, Windows x64, Inno Setup e instalador passaram.
- Artefatos CI #2280: Windows x64 16008763986; portable ZIP 16009447275; instalador 16009183775.
- HEAD documental: consultar a branch atual antes de novas alterações; não presumir SHA fixo entre atualizações.
- main observada e não alterada: af1707305fc6851628fcf070f5a19b26b2471134.
- Não aumentar pontuação pelo lote 59. Permanecem 6 pontos de validação acústica em três gravações reais distintas pt-BR, autorizadas e anotadas independentemente, e 2 pontos de aceite físico Windows/Holyrics/projeção.
- Hashes SHA-256 distintos rejeitam duplicatas byte-a-byte, mas não provam independência musical (uma gravação reencodificada pode ter hash diferente); exigir conferência humana.
- A execução com áudio real e o aceite físico ainda não foram realizados. Não versionar áudio, letras protegidas ou dados pessoais.

## Arquivos centrais
- `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`
- `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`
- `docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md`
- `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md`
- `docs/AI_AUTOMATIC_PREPARATION_QUICK_GUIDE.md`
- `docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md`
- `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`
- `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md`
- `tools/whisperx-aligner/align.py`
- `tools/whisperx-aligner/evaluate_alignment.py`

## Próximo lote — execução de validação musical
1. No Windows autorizado, instalar ambiente Python 3.10/3.11, FFmpeg, PyTorch CPU e WhisperX seguindo o guia.
2. Cachear explicitamente modelo de alinhamento language_code=pt; documentar versão, licença, hash e tamanho. Depois testar execução sem rede.
3. Usar pelo menos três gravações autorizadas de canto pt-BR com letras revisadas.
4. Obter anotação manual independente, sem usar timestamps do WhisperX como referência. Identificar refrões por occurrence_id/section_id e separar backing vocals/ad-libs.
5. Rodar pelo menos duas execuções por faixa. Recolher CPU, RAM e duração. Comparar predição com referência usando o avaliador.
6. Investigar omissões, duplicações, deslocamentos de refrões, pausas instrumentais, pronúncia e andamento. Manter NeedsReview; não alegar precisão sem dados.
7. Atualizar checklist apenas com evidência verificável.
8. Entregar build Windows para aceite físico; usuário valida PC real, Holyrics API/version/permissão e projeção palavra-a-palavra/fallback. Só então avaliar os 2 pontos finais.

## Restrições e honestidade
- Não versionar gravações, letras protegidas nem dados pessoais.
- Não traduzir nem alterar letra original/metadados.
- O avaliador LCS não distingue sozinho refrões idênticos; exige auditoria de occurrence_id/section_id.
- Nenhuma gravação/modelo foi executada na sessão anterior; métricas acústicas e CPU/RAM/duração reais estão pendentes.
- Não recomeçar o motor e não repetir implementação existente.


## Atualização Lote 33 — integração CI do avaliador
- Teste CLI Python integrado à suíte TimelineTests e cópia do script para output de testes.
- Verificações sintéticas de métricas e rejeição de tolerância inválida.
- CI #1880 / Run `47689793580` ainda in_progress na última leitura; conferir conclusão depois.
- Sem avanço ponderado, continua 92/100.


## Última atualização — correção CI #1880

- Build do aplicativo Windows passou; etapa Test cue timeline falhou por namespace ausente `System.Diagnostics` nos novos testes CLI.
- Corrigido import e endurecido avaliador para JSON malformado; casos sintéticos e inválidos passaram localmente.
- Confirmar novo CI Windows antes de dizer que integração está verde. Percentual ponderado permanece 92/100.


## Evidência CI após correção de testes — atualização 2026-12-06

- CI #1888 — Run `47689984510` — commit `fde0bc95a023dedfb58e0916aa78950df47279b0`: Restore, Build, Test cue timeline, ZIP portátil, upload do build e ZIP concluídos com sucesso; no último acompanhamento, etapa Install Inno Setup estava em andamento.
- CI #1889 — Run `47689995404` — commit `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`: Restore, Build, Test cue timeline, ZIP/artefatos e Install Inno Setup concluídos; no último acompanhamento, Build Windows installer estava em andamento.
- Ambos confirmam que a falha por ausência de System.Diagnostics foi corrigida e que os novos casos executados até então passaram. A confirmação terminal de instalador precisa de atualização posterior.
- O HEAD de documentação mais novo deve ser consultado na retomada; não usar estes SHAs intermediários como HEAD atual.


## Confirmação final do CI de regressão do avaliador

- CI #1889, Run `47689995404`, commit `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`: todas as etapas de build, Test cue timeline, empacotamento ZIP, installer e uploads foram concluídas com sucesso.
- O CI valida apenas ferramenta/testes sintéticos; não há medição real do WhisperX canto pt-BR.
- Checklist segue 92/100. Próxima etapa: executar modelo pt local com três gravações autorizadas e referência independente, depois teste físico no PC/Holyrics.


## CI #1905 — correção mais recente do teste CLI

Commit `90a927826a9df790265a814a376bd3c95395657b` corrige a variável no bloco que testa JSON malformado. Run #1905 / `47690228901` iniciado; confirmar resultado final em nova consulta. Não substituir a evidência verde #1889, que valida o commit anterior sem o bloco de JSON inválido adicional.

## Verificação local do avaliador e preparação de modelo pt (2026-12-06)

- `tools/whisperx-aligner/evaluate_alignment.py` foi executado localmente com fixture sintética: PASS; 2 pareadas, 1 omitida, 0 extras, mediana 70 ms e P95 74,5 ms. Esses valores são artificiais e não medem música nem WhisperX.
- Foram rejeitadas seis entradas inválidas com exit code 2: tolerâncias -1/NaN/Infinity, raiz JSON array, elemento null e timestamp não numérico.
- O guia `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` detalha Python 3.11, PyTorch CPU, WhisperX, FFmpeg, cache explícito do modelo `pt` e execução offline. O hook WhisperX é para áudio local; streams YouTube sem arquivo local continuam no caminho ASR/marcação.
- CI #1905 / Run `47690228901` passou Build e estava em Test cue timeline na última consulta; confirmar resultado terminal.
- A checklist continua em 92/100: 6 pontos musicais dependem de gravações autorizadas e referência manual independente; 2 pontos dependem de aceite físico.

## HEAD corrigido e CI #1919 (2026-12-06)

- O log #1905 referia-se a commit `90a9278...` anterior ao import de Diagnostics; foi verificado que a árvore posterior continha código com ordem de commits incorreta.
- Corrigido diretamente no HEAD atual `5385db378c033bd4ca79472ead1b321d9576ed20`: `using System.Diagnostics;` no topo e uso de `pythonScript` em todos os casos malformados.
- CI #1919 / Run `47690435999` foi iniciado especificamente no SHA `5385db3...`; confirmar estado final e logs dessa execução.
- CI #1889 / Run `47689995404` permanece concluído com sucesso e artefatos; valida o código/teste anterior à extensão dos casos malformados.
- Percentual ponderado permanece 92/100. Testes sintéticos não contam como validação musical e não concedem pontos.


## CI #1919 — estado mais recente

- Run `47690435999`, SHA de código `5385db378c033bd4ca79472ead1b321d9576ed20`.
- Build Windows e Test cue timeline passaram; o teste integrado cobre CLI avaliador e payloads inválidos sintéticos.
- ZIP portátil e upload do executável x64 concluídos; artifact IDs `16005410631` (app) e `16004816769` (ZIP). Inno Setup passou; confirmar o instalador final no run.
- Não representa teste de WhisperX com áudio real. Percentual oficial continua 92/100.

## CI terminal #1919 confirmado

- Run `47690435999` / #1919 / SHA `5385db378c033bd4ca79472ead1b321d9576ed20`: completed/success em todas as etapas, incluindo installer upload.
- Artifacts: Windows x64 ID `16005410631`, portable ZIP ID `16004816769`, installer ID `16004882335`.
- Hashes: app `5c37fb9e2e7b07f3adfdeb73a3e6e969b7b6274412d761d818c9eb6d0989b174`; ZIP `75b7f6ca7e70cfb739b75ae16c369ca5af351805f8b3bdcf59710d3671c8b9f5`; installer `30f0d82de48987e7164547a41428797a5e6287d9e3e7f13fb62a94e17d0cc5b5`.
- Não representa validação musical: sem execução real WhisperX / gravações. Mantém 92/100.


## Run #1919 — confirmação terminal

O registro provisório de que o instalador ainda estava em execução está superado. Run `47690435999` / #1919 está `completed / success`, incluindo build e upload do instalador. Artefatos: app `16005410631`, portable `16004816769`, installer `16004882335`. Ainda 92/100; sem gravações reais.

## Lotes 36–40 — expansão da validação e preparação WhisperX (2026-12-06)

- Avaliador `tools/whisperx-aligner/evaluate_alignment.py` ampliado para parear por `section_id + occurrence_id + layer`, isolando refrões repetidos e camadas vocais; grupos que só aparecem na previsão também são reportados como extras.
- Métricas separadas para erro absoluto de início, fim e ponto médio, com mediana e P95; validação de recursos CPU/RAM/duração e identidades.
- Adicionado `tools/whisperx-aligner/verify_model.py` para preparar/carregar alinhador `pt` em CPU e verificar modo offline.
- Adicionado `tools/whisperx-aligner/prepare_whisperx_pt.ps1` com instalação opt-in de venv, PyTorch CPU e WhisperX, preparação explícita do modelo e verificação offline. O script não habilita o backend do app.
- README de fixtures e protocolo atualizados com IDs de seção/ocorrência/camada.
- Testes C# adicionados para refrão repetido e separação lead/backing, além de verificar cópia/CLI do helper de modelo.
- CI #1950–#1957 falharam em commits intermediários por assertion antiga que esperava o campo `median_absolute_midpoint_error_ms`; schema novo usa `metrics.midpoint.median_absolute_error_ms`. Corrigido no commit `c775c675306ec2b6608397dc27c2e7b5a62f7ccc`.
- CI #1961 / Run `47691882283` está validando o commit com assertion atualizada. Consultar resultado terminal antes de declarar camada verde.
- Nenhum áudio real foi processado; não houve mudança de pontuação ponderada. Checklist permanece 92/100 até evidência com três gravações autorizadas e aceite físico.


## Lotes 41–43 — telemetria de execução e contrato C# (2026-12-06)

- Worker WhisperX agora mede duração de parede e calcula CPU média do processo e RSS RAM após alinhamento via `psutil`; se indisponível, CPU/RAM ficam null. RAM não é pico.
- Script de setup instala `psutil` junto com WhisperX.
- Contrato C# adiciona `WhisperXAlignmentResources` e preserva CPU/RAM/elapsed em `WhisperXAlignmentResult.Resources`; parser rejeita estrutura errada, números negativos ou não finitos.
- Testes C# cobrem valores de telemetria e rejeição de CPU negativa.
- O CI ainda está executando as revisões mais recentes; acompanhar run #1973 / `47692071078` e #1969 / `47691986429` (o segundo cobre o avaliador occurrence-aware, sem telemetria).
- Não foram processadas gravações reais; 92/100 permanece inalterado.

## Lotes 44–45 — telemetria ligada ao perfil persistente (2026-12-06)

- Confirmada a chamada real do WhisperX em `MainWindow.xaml.cs`; o resultado estava sendo usado para palavras, mas os recursos retornados não eram persistidos.
- Adicionados campos opcionais `AlignmentCpuPercent`, `AlignmentRamMb`, `AlignmentElapsedSeconds` ao `SyncProfile`, sem invalidar perfis antigos (campos opcionais/aditivos).
- MainWindow transfere os recursos do resultado WhisperX para o perfil `NeedsReview` e escreve resumo no log local.
- Teste de persistência salva e recarrega perfil com CPU/RSS/duração e compara valores.
- CI #1988 / Run `47692337700` valida esse teste; aguardar conclusão. Outros runs anteriores validaram camadas parciais: #1969 passou avaliador occurrence-aware; #1973/#1974 passaram Build/Test com telemetria C# antes do teste final de persistência.
- Sem gravações reais, a checklist permanece 92/100.

## CI #1988 terminal
Run `47692337700` completed/success em todas as etapas. SHA testado `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`. Artefatos: app `16004858215`, ZIP `16004703680`, instalador `16005222717`. Testes incluem persistência de métricas CPU/RAM/duração no perfil. Código posterior do conversor CSV ainda aguarda CI #2003+. Pontuação oficial segue 92/100.

## Evidência CI atualizada — #2000 e #2004
- #2000 / `47692490019` completed/success no SHA `b5f7ddf9dfabc07473658b50370b2707057718e4`; app `16005364522`, ZIP `16005617799`, installer `16005961159`.
- #2004 / `47692604985` passou Build e Test cue timeline com integração CSV->JSON->avaliador, ocorrência de refrão e backing vocal; etapa installer estava em andamento.
- #2012 / `47692711113` valida o último ajuste do script de setup; conferir conclusão.
- Percentual ponderado segue 92/100, sem teste acústico real.

## Lotes 46–50 — nova camada de preparação
- Modelo pt explícito: `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- `verify_model.py` gera manifesto com versões e opção de hash SHA-256 do diretório do modelo; PS1 salva manifesto no OfflineVerify.
- `run_validation_batch.py` exige pelo menos três gravações, permite repetição, gera CSV/JSON, registra hashes áudio/letra e recursos, e detecta alterações entre runs.
- CI #2030 / `47693066041` completed/success; #2037/#2038/#2039/#2041 passaram Build/Test cue timeline; #2050 em validação final.
- Não foram executadas gravações reais. Checklist segue 92/100.

## Lote 51 — identidade do modelo preservada por perfil (2026-12-06)

- Worker inclui `alignment_model` no protocolo com o ID exato `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Cliente C# lê o ID e rejeita um modelo não aprovado; respostas antigas sem o campo continuam compatíveis com string vazia, mas não são consideradas evidência de modelo fixado.
- `SyncProfile.AlignmentModel` persiste o identificador exato junto de CPU/RSS/duração e palavras; MainWindow preenche ao salvar NeedsReview e registra no log.
- Testes verificam parse do ID, rejeição de modelo inesperado e persistência round-trip no perfil.
- CI #2069 / Run `47693779897` foi iniciado para o commit de validação do modelo; aguardar Build/Test cue timeline e installer.
- Sem execução de áudio cantado real; checklist continua 92/100.

## Lote 52 — vínculo entre batch e manifesto offline (2026-12-06)

- `run_validation_batch.py` agora exige manifesto de ambiente gerado por `verify_model.py -offline`; valida `status=verified_offline`, `offline=true`, idioma pt, CPU, ID exato do modelo e correspondência do caminho do modelo com o diretório efetivamente usado.
- Summary inclui o manifesto do ambiente; lote não inicia se o cache usado não for o mesmo cache que foi verificado offline.
- O teste com worker simulado foi atualizado para criar manifesto e diretório de modelo de fixture. CI #2080 / Run `47693946232` passou Build e Test cue timeline; #2083 / `47694000932` está validando a versão com vínculo de diretório e ainda está em Build.
- O perfil NeedsReview agora também persiste `AlignmentModel`; o cliente rejeita IDs não aprovados e o teste cobre parse/persistência e rejeição.
- Sem áudio real; pontuação continua 92/100.

## Correção de fixtures do gate de manifesto — CI #2080–#2084

- #2080 / `47693946232` falhou porque o fake runner não passava `--environment-manifest`, que passou a ser obrigatório.
- #2083 / `47694000932` falhou porque o manifesto sintético não incluía `device=cpu` nem `model_directory`, campos agora exigidos para garantir que o diretório realmente usado seja o mesmo verificado offline.
- Atualizados o fixture C# e o manifesto sintético com o caminho real do diretório temporário e CPU. Não foi falha do worker nem do motor; foram testes de contrato que revelaram fixtures desatualizadas.
- #2084 / `47694024147`: Build e Test cue timeline passaram; ZIP e uploads app/ZIP concluídos; instalador estava em compilação na última consulta.
- O runner agora valida status verified_offline, offline=true, idioma pt, device cpu, ID do modelo e caminho exato do cache.
- Sem áudio cantado real; 92/100 permanece.

## CI #2084 terminal — SUCCESS
Run `47694024147`, SHA `864de56c3bb6ac0035b800aa163a7f93612d3cdc`: completed/success em build, testes, ZIP e installer upload. Artefatos app `16005853467`, ZIP `16005874832`, instalador `16006615593`. O gate de manifesto offline passou com fixture sintética; sem áudio real, 92/100.

## Lotes 53–54 — repetibilidade e tendência de drift

- `run_validation_batch.py` compara cada repetição com a primeira: estabilidade da sequência, omissões/extras e jitter absoluto de início/fim/ponto médio (mediana, P95 e máximo).
- `evaluate_alignment.py` calcula drift linear assinado do erro de ponto médio em ms/min, global e por seção/ocorrência/camada; null quando não há duas palavras pareadas.
- Teste com worker fake executa três casos e duas repetições idênticas, verifica sequência estável e jitter 0.
- CI #2107 / Run `47694372578`: Build e Test cue timeline passaram; ZIP estava sendo gerado na última leitura.
- A métrica de drift foi adicionada depois do run #2107 e aguarda a execução CI subsequente; consultar a lista atual de Actions para o ID e resultado exatos.
- Repetibilidade não é precisão. Sem gravações autorizadas/referência independente, os 6 pontos musicais continuam pendentes; total 92/100.

## Correção de grupos sem pareamentos no drift — CI #2110–#2128

- CI #2110–#2115 falharam após adicionar drift por grupo: um grupo presente somente na previsão (backing vocal extra) não tinha as chaves `reference_midpoints` e `signed_midpoint` no dicionário padrão, gerando KeyError.
- Corrigido em `801853ab059d848566e6ed19fc91817964143f27`: grupos sem palavras pareadas agora recebem arrays vazios e métricas null, mantendo extras visíveis sem interromper o relatório.
- O cenário de regressão é o teste do refrão repetido com backing-only group; CI #2128 / Run `47694615848` valida a correção, ainda em preparação/checkout na última leitura.
- Nenhuma gravação real processada; 92/100.

## CI #2128 — drift por grupo corrigido e validado

- Run `47694615848`, SHA `801853ab059d848566e6ed19fc91817964143f27`: Build e Test cue timeline passaram, incluindo grupo backing-only sem correspondência e cálculo de drift null para grupos vazios.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup estava sendo instalado na última consulta.
- Artefatos parciais: app x64 ID `16006233132`, ZIP portátil ID `16006447318`; installer ainda não havia sido gerado nessa leitura.
- CI #2135 / Run `47694689019` está validando a atualização de fingerprint exato dos bytes da letra e alterações documentais subsequentes.
- Nenhuma gravação real foi processada; checklist permanece 92/100.

## CI #2135 — batch runner com fingerprint exato e repetibilidade

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: Build e Test cue timeline passaram, incluindo runner em lote com três casos, duas execuções, manifesto offline, worker fake, SHA-256 do áudio e dos bytes exatos da letra, e comparação de sequência/jitter.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup passou; instalador estava em compilação na última consulta.
- Artefatos parciais: app ID `16006786222`, ZIP ID `16007190349`.
- O run também inclui correção do avaliador para drift por grupo vazio.
- Sem áudio WhisperX real; 92/100.

## CI #2135 — SUCCESS completo e artefatos finais

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP, app, Inno Setup, instalador e uploads.
- App x64: ID `16006786222`, 75.762.176 bytes, SHA256 `2c2ef7f3f541d13a336f58d12491b3052ada008e09540d8ca7b9a1c278dfc4ef`.
- ZIP portátil: ID `16007190349`, 75.797.385 bytes, SHA256 `412c8efa8498fd330e8f15888f399706ba8e6b4ac476a1e03018ca1d40b706f3`.
- Instalador: ID `16007245199`, 53.280.258 bytes, SHA256 `8fba6dd522c24bc0554c97ceb0042998b805ff3faf258993b83915971bbc0e47`.
- O CI valida repetibilidade com worker fake, hashes de entrada e métricas de drift com fixtures; não executa o modelo WhisperX real nem gravações cantadas. Checklist permanece 92/100.

## Bloqueio externo para os 6 pontos musicais — confirmado

A busca da Library e dos anexos desta conversa não encontrou gravações de áudio pt-BR disponíveis. O código, avaliador, conversor CSV, batch runner, modelo fixado, manifesto offline e testes sintéticos estão preparados, mas não se pode executar/validar alinhamento musical real sem pelo menos três gravações autorizadas e respectivas letras/referências. Não gerar áudio sintético para substituir canto real. O usuário deverá executar o batch runner no Windows com os arquivos locais e compartilhar os relatórios/CSVs para análise. Os 2 pontos físicos finais exigem teste no PC/Holyrics/projeção reais.

## Templates de entrada para a validação real
Criados `tests/fixtures/whisperx-evaluation/manifest.example.json` (3 faixas) e `annotations.example.csv` (colunas de palavra/tempo/seção/ocorrência/camada). Copiar para pasta local, preencher caminhos e anotações; manter áudios e resultados fora do Git.
## Lote 44 — preparação WhisperX integrada ao instalável e portable (2026-12-06)

- Criado Services/WhisperXSetupService.cs: o próprio aplicativo inicia o assistente PowerShell empacotado, transmite mensagens para a interface, permite cancelamento e só grava whisperx-alignment.json habilitado depois de confirmar ambiente, modelo e manifesto offline.
- A aba Biblioteca offline do Assistente IA agora oferece Preparar IA de canto automaticamente; não é necessário abrir terminal nem copiar comandos.
- O script prepare_whisperx_pt.ps1 tenta instalar Python 3.11 e FFmpeg em escopo do usuário via WinGet quando não os encontra; instala PyTorch CPU, WhisperX/psutil, prepara o modelo português e executa verificação offline com hash.
- Lyravoxen.Desktop.csproj copia align.py, prepare_whisperx_pt.ps1 e verify_model.py para ai/whisperx-aligner no output publicado. O Inno Setup inclui os assets por seu wildcard existente.
- O portable recebe lyravoxen.portable durante o empacotamento; seu runtime fica em data/ai-runtime quando a pasta for gravável. Instalável usa %LOCALAPPDATA%\Lyravoxen; configuração portátil fica junto dos dados portáteis.
- Workflow agora valida sintaxe do PowerShell e confirma os três arquivos no output de publicação antes de empacotar.
- CI #2180 iniciou no commit 0ce76ab38b424edcd70d18e5a701d0d24bafe56; commits posteriores do lote criaram nova execução. Conferir CI do HEAD atual antes de declarar sucesso.
- Limite honesto: primeira preparação exige internet, espaço em disco e confirmação; usa WinGet para pré-requisitos, então Windows sem App Installer/WinGet ainda exigirá que esse componente do Windows seja disponibilizado. O modelo não é embutido/reempacotado. A preparação automatizada não prova precisão musical.
- Checklist funcional permanece 92/100. Não conceder pontos de precisão nem aceite físico com base nessa automação.
- Complemento do lote 44: o script grava o caminho absoluto de ffmpeg.exe em ffmpeg.path; WhisperXSetupService exige esse arquivo para marcar o ambiente como preparado e WhisperXForcedAlignmentClient injeta o diretório no PATH do processo worker. Assim o FFmpeg instalado via WinGet também é encontrado pelo Python iniciado pelo app.
## CI #2180 — falha identificada e correção aplicada

- Run 47695991895, checkout no SHA intermediário 13aa603b9b77fc11aec82b5ed5eff51bdcaa38c6, passou validação de sintaxe PowerShell e Restore.
- Build falhou por dois nomes WPF/WinForms ambíguos em MainWindow.AiQuickPanel.cs: MessageBox e ProgressBar.
- Correção aplicada no commit 35bcd4ee391c13d6d217a6b673e673911b26459e: MessageBox, MessageBoxButton, MessageBoxImage e ProgressBar foram qualificados explicitamente para WPF.
- Depois foram adicionadas verificações de caminho absoluto do FFmpeg e injeção no PATH do worker (commits 11dac2..., b51b3f..., 4b5cde..., 6186d6..., e30a27...). O CI #2180 não contém essas últimas mudanças.
- Não existe ainda CI terminal verde no HEAD atual; o ambiente local não possui dotnet. Não declarar build/teste/instalador concluídos. Próxima ação: executar CI Windows no HEAD atual e corrigir eventuais erros.
Ajuste do provisionamento FFmpeg: usar o pacote WinGet Gyan.FFmpeg (sem --scope explícito), cujo manifesto cria o alias de comando ffmpeg. O pacote Gyan.FFmpeg.Shared não é mais usado. A instalação segue via WinGet com validação do executável localizado.


## Retomada acelerada — CI #2208/#2209 e estado do setup (2026-12-06)

- HEAD verificado da branch `feature/ai-lyrics-sync-engine`: `0d0b04c119f55c832ae2154c26d384d086a433e0`; branch está em 0 commits à frente do SHA de entrada anterior, mas é HEAD real, `main` não foi alterada nesta operação.
- CI #2208 / Run `47696351411` / SHA `7936c4cb316cf2d56ef811f74be810766d0b81a4`: completed/success. Job `build` e suas 15 etapas passaram: parser do setup, Restore, Build, verificação dos três assets WhisperX, Test cue timeline, portable ZIP, app upload, portable upload, Inno Setup, installer build e upload. Artefatos: app `16006854592`, ZIP `16007551270`, instalador `16006752917`.
- CI #2209 / Run `47696371174` / SHA `0d0b04c119f55c832ae2154c26d384d086a433e0`: completed/success. Job `build` e as mesmas 15 etapas passaram. Artefatos: app `16007506487`, ZIP `16007073814`, instalador `16006599630`.
- #2208 registrou WinGet `Gyan.FFmpeg` sem `--scope` explícito, e #2209 esclareceu na UI a distinção entre Whisper de transcrição e WhisperX de alinhamento musical. A comparação entre os commits mostra que #2209 alterou somente `src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs` (2 adições/2 remoções); #2208 foi uma alteração documental em `COMANDO_RETOMADA_LYRAVOXEN_IA.md`.
- A build confirma compilação/testes automatizados/empacotamento dos artefatos, não execução real de instalação WinGet, preparação de modelo em hardware do usuário, precisão de canto pt-BR nem aceite físico.
- Checklist oficial continua 92/100: 6 pontos dependem de três gravações pt-BR autorizadas com anotações independentes; 2 pontos dependem do teste real em PC Windows/Holyrics/projeção. Não alterar esses pontos por CI sintético.
- Implementação de bootstrap foi inspecionada: `WhisperXSetupService.cs` inicia o PowerShell, encaminha logs, permite cancelamento com kill da árvore de processos, valida Python/modelo/manifesto/FFmpeg e grava configurações via arquivo temporário/rename. `prepare_whisperx_pt.ps1` provisiona Python 3.11/FFmpeg pelo WinGet, instala PyTorch CPU/WhisperX/psutil sem pins de versão, prepara modelo pt e verifica offline. O CI valida sintaxe PowerShell e presença dos três assets, mas não executa bootstrap em Windows limpo.
- Observação de robustez para próximo lote: o script atualmente usa ambiente virtual persistente e instala dependências sem lock/pins; uma falha pode deixar o venv parcialmente atualizado. Avaliar reexecução/idempotência/recuperação, registro de versões e propagação de progresso. Não quebrar compatibilidade com o contrato de manifesto exigido por `run_validation_batch.py`.
- Próxima execução: adicionar testes automatizados do bootstrap com mocks/fixtures, testar reexecução e falhas de dependência/modelo, verificar SettingsPath/portable fallback, revisar preservação de variáveis de ambiente nulas e evitar declarar Setup Ready somente por existência dos arquivos: validar JSON do manifesto, ID do modelo, offline=true, language=pt, device=cpu, model_directory correspondente e existência/execução de ffmpeg.exe.
- Estado de bloqueio: nenhum áudio cantado foi fornecido nesta conversa; sem dados reais não medir nem conceder os 6 pontos acústicos. Os 2 pontos físicos permanecem dependentes do PC real do usuário.


## Continuidade acelerada — lote 56/57 (2026-12-06)

- Branch: `feature/ai-lyrics-sync-engine`; manter `main` somente leitura. Escopo Windows Desktop; não misturar Android.
- CI do lote 55: Windows build #2216, run `47698518892`, commit `d7df949d269a13ec6cdb4550b05e139adc3870a7`, completed/success. Todas as etapas passaram: validação PowerShell, Restore, Build, assets, Test cue timeline, portable ZIP, installer e uploads.
- Lote 56: extraída a validação do manifesto para `WhisperXSetupService.IsValidOfflineManifest`, agora testável isoladamente. `IsPrepared` usa essa validação e falha fechado para JSON ausente/malformado, status incorreto, offline=false, idioma/device/modelo diferentes ou diretório de cache divergente.
- Lote 56: `PrepareAsync` revalida `IsPrepared` antes de escrever `enabled=true`, evitando ativar backend por mero exit code zero/arquivos presentes.
- Lote 56: adicionada matriz automatizada para manifesto válido e inválidos (offline false, idioma errado, device errado, modelo errado, diretório diferente, JSON malformado e arquivo ausente).
- Lote 57: `prepare_whisperx_pt.ps1` agora executa `pip check` e smoke import de torch/whisperx/psutil, exigindo PyTorch CPU (`torch.version.cuda is None`) antes de continuar para preparar/verificar o modelo. O script mantém reexecução de pip como recuperação de venv parcial.
- Lote 57: teste de contrato confirma que o bootstrap contém `pip check`, import smoke e validação de PyTorch CPU.
- Commits recentes: `9846c19c793c839602e1dac4a9399ab4043d771c` (gate activation), `77a6a7662e5c74df63c77087e91fa09d85dc1cc3` (manifest validator), `ebaf7a79e01a89c947d289af708a5e15d41cfa08` (matrix tests), `14b863a5798e5108befee519f9b7377b41cafdcc` (bootstrap smoke), `7d5c470238a5dd6a8910302b80bd4048fc0be097` (bootstrap test). Confirmar HEAD e CI mais recente antes de novas alterações.
- Nota histórica substituída: CI #2222 `47699284267` no SHA `7d5c470...` concluiu completed/success integral, inclusive instalador e upload.
- Percentual ponderado oficial continua 92/100. Não atribuir pontos por testes sintéticos de contrato. Restam 6 pontos de alinhamento musical que exigem ao menos três gravações pt-BR autorizadas e referências manuais independentes; 2 pontos exigem teste real em PC Windows com áudio/projeção/Holyrics.
- Bloqueio para 100% de aceitação: nesta sessão não há gravações cantadas reais nem acesso ao PC/Holyrics do usuário. CI verde não mede precisão acústica nem substitui teste físico.
- Próxima ação: consultar run #2220 e o run associado ao último SHA; corrigir qualquer falha; depois preparar uma execução guiada local de avaliação com 3 arquivos autorizados do usuário, usando `run_validation_batch.py`, `annotations_to_json.py` e `evaluate_alignment.py`. Após isso realizar smoke test real no PC/projeção.


## Atualização de evidências — lote 56/57 e CI #2222 (2026-12-06)

- Run #2216 `47698518892`, SHA `d7df949d269a13ec6cdb4550b05e139adc3870a7`: completed/success integral. Validou lote 55.
- Lotes seguintes: `WhisperXSetupService.IsValidOfflineManifest` tornou-se função isolada e testável; a matriz testa manifesto correto e seis classes de falha. `PrepareAsync` só grava `enabled=true` após `IsPrepared` validar manifesto offline/modelo/cache/FFmpeg.
- O setup PowerShell agora verifica `pip check` e faz smoke import de `torch`, `whisperx` e `psutil`, exigindo `torch.version.cuda is None` antes de prosseguir.
- O CI #2222 `47699284267`, SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`, concluiu completed/success integral: Restore, Build, assets, Test cue timeline, portable, app, Inno Setup, instalador e uploads.
- Artefatos #2222: app `16009075064`; portable `16007913787`; instalador `16008712324`.
- Criado `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, roteiro operacional para 3 gravações pt-BR autorizadas, repetição duas vezes, anotação independente por seção/ocorrência/camada, avaliação mediana/P95/drift e aceite físico Windows/Holyrics. Roteiro não é evidência de execução.
- Atualizado `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` para deixar o fluxo integrado no app como procedimento recomendado; os comandos manuais históricos ficam apenas como referência.
- Progresso ponderado oficial permanece 92/100. Nenhum ponto novo atribuído: 6 dependem de gravações reais pt-BR com referência independente; 2 dependem de PC físico/projeção/Holyrics. Não confundir CI/fixtures com precisão acústica.
- HEAD após commits documentais/runbook deve ser consultado antes de prosseguir; `main` permanece intocada.


## CI #2222 — conclusão integral (2026-12-06)

- Run `47699284267`, SHA testado `7d5c470238a5dd6a8910302b80bd4048fc0be097`, branch `feature/ai-lyrics-sync-engine`: completed/success.
- Passaram: PowerShell parser, Restore, Windows Build, verificação dos assets, Test cue timeline (incluindo a matriz de manifesto e smoke-check do setup), portable ZIP, upload do app, upload do portable, Inno Setup, geração e upload do instalador.
- Artefatos: Windows x64 `16009075064` (75,772,104 bytes); portable ZIP `16007913787` (75,806,707 bytes); instalador `16008712324` (53,298,777 bytes).
- Run #2216 `47698518892` também permanece completed/success, validando o primeiro lote de readiness fail-closed.
- CI #2222 não executou o modelo WhisperX real com canto pt-BR; os testes de áudio usam fixtures/worker fake para validar protocolo, fluxo e métricas determinísticas. Não equivale a precisão acústica.
- Checklist ponderado permanece 92/100. Não aumentar a pontuação por estabilidade de build ou testes sintéticos. Restam os 6 pontos de validação com 3 gravações reais e referência independente, e 2 pontos de aceite físico no PC/Holyrics/projeção.
- Próxima ação para fechar os 8 pontos: usuário executar o roteiro `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md` com três gravações autorizadas e fornecer relatórios anonimizados; depois realizar teste físico no PC/projeção. Se algum critério falhar, corrigir motor e repetir lote antes de aprovar.


## Verificação final de continuidade — HEAD documental (2026-12-06)

- HEAD da branch `feature/ai-lyrics-sync-engine`: `78fe21bd6a272dd868509ee4306500176c0e4057`.
- HEAD de `main` observado: `af1707305fc6851628fcf070f5a19b26b2471134`; não foi alterado por esta sessão.
- CI #2222 `47699284267` completed/success no SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`; app, portable e instalador publicados.
- Checklist ponderado permanece 92/100. A conclusão dos 8 pontos exige evidência externa: 3 gravações reais autorizadas com referência independente (6 pontos) e teste físico Windows/Holyrics/projeção (2 pontos). Não há como substituir essas evidências por commits, testes fake ou CI.
- Roteiro: `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`.


## Lote 58 — identidade obrigatória no aceite final (2026-12-06)

- Reauditoria do avaliador encontrou que section_id, occurrence_id e layer eram aceitos como opcionais por compatibilidade histórica.
- Isso permitia executar avaliação final sem separar explicitamente refrões repetidos e camadas vocais.
- Adicionado modo fail-closed --require-identities: exige os três campos em toda palavra da referência e da previsão e rejeita previsão vazia.
- Teste Windows integrado: pipeline CSV→JSON→avaliador usa modo estrito; fixture incompleta precisa terminar com exit code 2.
- Runbook e protocolo atualizados para exigir o modo estrito na aceitação musical.
- Não altera pesos nem percentual: permanece 92/100. É hardening do aceite, não evidência de precisão acústica.
- Próxima ação: validar o commit no Windows CI; depois executar as três gravações autorizadas e o aceite físico.


## Estado de execução do lote 58 — correção e CI (2026-12-06)

- Primeiro CI do lote 58: Windows build #2250, run 47699987263, falhou em Test cue timeline por erro de sintaxe Python no novo modo --require-identities (f-string incompleta). Build do aplicativo havia passado; empacotamento foi pulado após falha nos testes.
- Correção aplicada em evaluate_alignment.py no commit ffb9a034ddb640c38d9f3e543e482a8962048f32; a mensagem de erro agora é montada por concatenação segura.
- Teste integrado ajustado no commit c5e12be21c51ac87e1851312fa6f70506b159f73 para confirmar exit code 2, saída padrão vazia e diagnóstico occurrence_id na saída de erro.
- CI #2258 / run 47700130813 valida o commit da correção; CI #2259 / run 47700139313 valida a correção mais o teste final. Ambos estavam in_progress na última consulta; não declarar o lote verde até resultado terminal.
- HEAD de código conhecido: c5e12be21c51ac87e1851312fa6f70506b159f73. HEAD documental anterior ao registro desta atualização: cbc54994e7922ab97825265787a1bbe88d2285a9.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.
- Progresso ponderado permanece 92/100. O hardening não atribui pontos de precisão musical nem aceite físico.


## Fechamento do lote 58 — CI #2259 aprovado (2026-12-06)

- Correção do avaliador e teste final integrados no commit de código c5e12be21c51ac87e1851312fa6f70506b159f73.
- CI Windows #2259, run 47700139313: completed/success. Passaram PowerShell setup validation, Restore, Build, verificação de assets WhisperX, Test cue timeline, portable ZIP, upload Windows x64, upload portable, Inno Setup, geração e upload do instalador.
- Artefatos #2259: Windows x64 16008399864 (75,772,104 bytes; SHA-256 46a63c7dfdba217a1eee4955d47b6c412eb7bf3a441d4145fcfac7aeb9fdd44d); portable ZIP 16008523189 (75,806,641 bytes; SHA-256 f80ff0b604f15c2577b7bc75d1e4997138f5a0da1722b047b210a0296000d89d); instalador 16009275522 (53,293,101 bytes; SHA-256 d5fffc401c051d445fd281b086de3b8846fc533dd0c2c677097b2cc1bdceb5e4).
- CI #2258, run 47700130813, também completed/success no commit de correção ffb9a034ddb640c38d9f3e543e482a8962048f32.
- CI #2250, run 47699987263, permanece registrado como falha inicial corrigida: erro de sintaxe Python no primeiro rascunho do modo estrito. Não contar como CI aprovado.
- O teste final verifica caminho CSV→JSON→avaliador com --require-identities e rejeita identidade incompleta (exit code 2, stdout vazio e diagnóstico em stderr).
- Progresso ponderado oficial permanece 92/100. Não atribuir pontos adicionais por hardening/CI: faltam 6 pontos de avaliação acústica em três gravações cantadas pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção.
- Artefatos não executam o modelo WhisperX em gravações reais; a suíte usa fixtures/worker fake. A validação acústica e o aceite físico continuam NÃO TESTADOS.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.


## Fechamento do lote 59 — CI #2280 aprovado (2026-12-06)

- Commit validado: a809c82407d5593856d1a27cd67c5aac7c9ccccd.
- CI Windows #2280 / Run 47701274348: completed/success. Restore, Build, verificação dos assets WhisperX, Test cue timeline, ZIP portable, uploads, Inno Setup, geração e upload do instalador passaram.
- Artefatos: Windows x64 16008763986 (75,772,105 bytes; SHA-256 59b4bbd3af7c0a8569cfe0eb2431d62e9e403fc159f1f91e709b1f65f25b8e96); portable ZIP 16009447275 (75,806,478 bytes; SHA-256 a49fb64b20fcdb054594c9ddcd047608a8fbc905d84c822f120b5ff4b7f16463); instalador 16009183775 (53,295,580 bytes; SHA-256 da1c2658c3bfb6ee7e6cf5f212bcfba4074a59a624b5e5244689d7c689610c17).
- CI #2272 / Run 47701128694 falhou em Test cue timeline por indentação do script Python embutido; correção do delimitador raw string no commit a809c824...; CI #2280 confirmou a correção e todos os passos finais.
- O CI #2280 comprova build, contrato e testes automatizados; não executou WhisperX com canto real pt-BR. As 6 pontuações de precisão musical e 2 de aceite físico continuam pendentes.
- O teste de hashes impede arquivos byte-a-byte idênticos; hashes diferentes não garantem por si só gravações musicalmente distintas (ex.: mesma faixa reencodificada). A distinção musical/independência dos casos continua sujeita a confirmação humana.
- Progresso ponderado permanece 92/100. Não atribuir pontos por hardening/CI.
- main observada e não alterada: af1707305fc6851628fcf070f5a19b26b2471134.


Lote 60 — validação estática de prontidão do pipeline (2026-12-06)

- Auditoria em HEAD inicial `50e9ab7fa2e1da7d737686e18999aafa4fb8d17a`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O pipeline existente já contém `run_validation_batch.py`, `annotations_to_json.py`, `evaluate_alignment.py --require-identities`, worker WhisperX, modelo pt fixado e roteiro de aceite. Não foi criado segundo motor nem repetido o Lote 59.
- Batch runner exige pelo menos três casos, manifesto offline verificado, modelo pt fixado, execução CPU, caminhos contidos, hashes distintos e contrato do worker; duas execuções por caso no padrão documentado.
- Batch runner produz CSV previsto com section_id/occurrence_id vazios intencionalmente; a anotação humana deve atribuir seção, ocorrência e camada antes da avaliação estrita. Não preencher identidades automaticamente.
- O conversor `annotations_to_json.py` exige colunas word/start/end, valida intervalos e aceita identidades; avaliador estrito exige identidades completas.
- Runbook exige três gravações cantadas pt-BR, autorizadas, letras exatas, duas anotações independentes e adjudicação, relatório de cobertura/omissões/extras/mediana/P95/drift/CPU/RAM/tempo e aceite Windows/Holyrics.
- Não há áudio autorizado, letras/referências independentes nem PC/Holyrics físico fornecidos nesta sessão. Nenhuma inferência WhisperX real foi executada. Não conceder os 8 pontos.
- CI #2280 / run 47701274348 continua sendo a evidência terminal para o último código validado `a809c82407d5593856d1a27cd67c5aac7c9ccccd`; confirma build/testes/artefatos e não precisão acústica.
- Progresso ponderado oficial permanece 92/100. Necessário: execução externa no PC autorizado com 3 gravações reais e depois teste físico de playback/projeção.
- Limite metodológico: dois passes independentes feitos pelo mesmo operador não equivalem necessariamente a dois anotadores independentes; registrar identidade de anotadores anonimizadas e adjudicação.


## Lote 61 — telemetria de recursos em revisão (2026-12-06)

- Auditoria identificou que `align.py` informa RSS ao final, embora o protocolo peça RAM pico. Não interpretar RSS final como pico.
- Iniciada alteração em `tools/whisperx-aligner/run_validation_batch.py` para diferenciar métricas do worker e medições externas do runner.
- A implementação requer validação adicional: sampling process tree, stdout/stderr, encerramento por timeout e ausência de psutil. Não marcar lote concluído nem aceitar os campos de pico antes de testes Windows/CI.
- Progresso oficial permanece 92/100. Os 6 pontos acústicos e 2 físicos continuam bloqueados por evidência real.
- Branch exclusiva `feature/ai-lyrics-sync-engine`; `main` não alterada.
## Atualização de continuidade — Lote 61 aprovado / CI #2318 e #2319 (2026-12-06)

- Projeto: motor IA de sincronização musical Windows; branch exclusiva `feature/ai-lyrics-sync-engine`.
- Código validado: `1eb6b099ffc55e1504561d90039ba2e8123fcc2a`. HEAD documental antes desta atualização: `e9eef2111abb1bfcd510f2135e8fffaa229f96c4`.
- Lote 61: amostragem externa periódica de CPU/RAM da árvore de processos, com teste de worker filho de longa duração. O teste Python embutido foi refatorado para construir linhas com `string.Join(Environment.NewLine, ...)`, eliminando raw strings C# aninhadas.
- CI Windows #2318 / Run `47725991915`: completed/success no commit de código. Restore, Build, assets WhisperX, Test cue timeline, portable ZIP, upload Windows x64, upload portable, Inno Setup, build/upload installer e cleanup passaram.
- CI Windows #2319 / Run `47726072160`: completed/success no HEAD documental `e9eef211...`; Build, Test cue timeline e os três pacotes também passaram.
- Artefatos #2318: Windows x64 `16020075442` (75,772,102 bytes; SHA-256 `85199977e762eb59bcc920c74e2bde1c1ab615289e5d3e49b038be42013f7f6e`); portable ZIP `16020055232` (75,806,558 bytes; SHA-256 `69a444cb96254eee95d3d4e552bd1c1001944b65d4b806c177dd66c645b7f0b2`); instalador `16020205094` (53,296,612 bytes; SHA-256 `d5ec93e39007620201c32266d34e0388aaef7a2bfa414e89f9c841eddf4877c3`).
- Artefatos #2319: Windows x64 `16019424476` (75,772,103 bytes; SHA-256 `d55461fce4b0822978504c13e7e842aa645e0cb938522fb03722effafd23fd6d`); portable ZIP `16020165251` (75,806,684 bytes; SHA-256 `7efb941ed08e9cc9e396bf6f2c1e71b7c72de74cb0841f8740c95d6131fb7717`); instalador `16019970849` (53,293,067 bytes; SHA-256 `d9f1e42b52fbe09c52df193a490991f5d5ac89ff3a25785d2c1605757162e387`).
- Limite metodológico: `peak_ram_mb` é máximo entre amostras da árvore de processos, não pico absoluto garantido; picos entre amostras podem escapar. Ausência/falha de psutil/amostragem deve ser `not_measured`, nunca zero.
- Progresso ponderado oficial continua **92/100**. CI e fixtures não concedem os seis pontos de precisão musical nem os dois pontos de aceite físico.
- Pendência A (6 pts): três gravações autorizadas, distintas musicalmente, cantadas pt-BR, letras exatas; WhisperX CPU/offline/modelo português; duas execuções por faixa; anotações humanas independentes com seção/ocorrência/camada e adjudicação; métricas cobertura, omissões, extras, mediana, P95, drift, estabilidade, CPU, RAM e duração.
- Pendência B (2 pts): PC Windows físico, áudio local, pause/resume/seek/troca, projeção palavra a palavra, Holyrics QuickPresentation/permissões/fallback e evidências/versões.
- Nenhum áudio real nem PC/Holyrics físico foi validado nesta sessão. Não declarar 100%.
- `NeedsReview` e aprovação humana continuam preservados. Sem alteração em `main`, sem merge, sem Android/APK/DeX/PhoneBox. Main observada: `af1707305fc6851628fcf070f5a19b26b2471134`.

## Lote 62 — robustez de telemetria parcial / fallback (2026-12-06)

- O runner passou a validar cada leitura de processo antes de agregar RSS/CPU. Processos filhos que desaparecem ou ficam inacessíveis são ignorados na amostra parcial, com erro registrado; a execução do worker continua.
- Campos explícitos: `cpu_metrics_status`, `peak_metrics_status`, `sampling_error_count`; quando psutil está ausente, CPU/RAM ficam `not_measured` e `null`, nunca zero artificial.
- Testes integrados adicionados: ausência de psutil (fallback); processo filho que desaparece entre enumeração e leitura; amostra parcial ainda mensurável com processo raiz; worker continua normalmente.
- Código runner: `c0129960d87626353658a27923e2476cc76e957d`. Teste fallback: `d279beb246d5b0c74909cb08198543940bc6c7bd`. Ajuste do mock para compartilhar a classe de erro do psutil: `d71989a4d98f0da8eb004a1a419b69b0eccf45df`.
- CI #2321 / Run `47726542853` (runner), #2322 / Run `47726566191` (fallback/filho inacessível), e #2324 / Run `47726911885` (mock combinado corrigido): todos **completed / success**. O CI #2323 falhou por mock de teste com hierarquia de exceção divergente; corrigido em `d71989a4...` e confirmado por #2324.
- CI #2324 artefatos: Windows x64 `16019722501` (75,772,094 bytes; SHA-256 `dcd3122a7d53d5bb41d2cfd1fa2739830961eb532ddb447a938efebd399f33d9`); portable ZIP `16018779453` (75,806,562 bytes; SHA-256 `128c544bfc83a61c2e1480a50e7a2f16f8cf88d6c58a35d39e3398153ff77308`); instalador `16019712405` (53,294,335 bytes; SHA-256 `5e1b6fc4fb16e092d9c0867eb334833116d4801a48ccc8f5af9dd5159a89e037`).
- Limite metodológico: a RAM máxima é o máximo observado entre amostras; picos entre amostras podem escapar. Filhos inacessíveis são excluídos da soma e contados em `sampling_error_count`, não estimados por suposição.
- Progresso ponderado segue **92/100**. Lote 62 é robustez de telemetria e testes automatizados; não concede os 6 pontos de validação acústica real nem os 2 pontos de aceite físico Windows/Holyrics.
- Próximo lote recomendado: endurecer timeout/cancelamento e garantir encerramento/recolha de worker e descendentes, drenagem stdout/stderr sem deadlock e tratamento de BrokenPipe/worker que fecha stdin; depois executar três gravações reais autorizadas pt-BR e aceite físico.
- Sem alteração em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox. `NeedsReview` e aprovação humana preservados.

## Lote 63 — encerramento de worker e descendentes (2026-12-06)

- Código: `df9f96f311119ee7d0daed8c64dc507254dee0c2` adicionou `terminate_worker_tree` e drenagem de stdout/stderr com tempo limite; `ccb174a826711e90495e83c6f30af7a7fec67372` registra stdin fechado; `d2d8452a78e4d8bf0794f448048ddab4c87e29dc` tenta terminar descendentes mesmo se o pai já saiu.
- Testes: timeout com filho herdando pipes e worker que fecha stdin com descendente vivo em `08b14e993ab384e5abbb956102f6f8bb224a6018`; scripts filhos simplificados em `6e9673eccc78db29d7f3bd2b84439dcadf270aca`; teste PID sentinel após saída normal do pai em `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2330 / Run `47727419637` em `6e9673e...`: completed/success. Restore, Build, Test cue timeline, portable, Windows x64 e installer passaram. Artefatos: Windows `16020051844` SHA-256 `297681894a2b78a5a0380a9705b12c4565cba8bea2725a3e06b3d4835cef7f14`; portable `16019249586` SHA-256 `9603e3e83bdcf42838080877f6bff5159e238c80962d6f296b71853877bc710d`; installer `16019939029` SHA-256 `710bf60675ebdcf74fa96181eb861833ef66d0a4f2818c9e08d1b0be6e2afd50`.
- CI #2331 / Run `47728527771` testa o PID sentinel após saída normal do pai; status na última consulta: in_progress, Restore/Build concluídos e Test cue timeline em execução. Confirmar estado terminal antes de encerrar o lote.
- Lote 63 (timeout com pipes herdados) passou Test cue timeline em #2330. O teste PID sentinel está no #2331 e é o check adicional do cenário de pai saindo antes do filho.
- Não pontuar esse lote; progresso permanece 92/100. Os 6 pontos acústicos exigem três gravações pt-BR reais autorizadas, letras exatas e anotações humanas independentes. Os 2 pontos restantes exigem PC Windows/Holyrics e projeção real.
- Pendências para próxima sessão: obter 3 gravações autorizadas distintas musicalmente e letras exatas; rodar duas vezes cada no WhisperX CPU/offline português; coletar referências independentes com seção/ocorrência/camada; avaliar cobertura/omissões/extras/mediana/P95/drift/estabilidade/CPU/RAM/duração; depois aceite físico no Windows com áudio local, pause/resume/seek/troca, projeção palavra a palavra e Holyrics QuickPresentation/permissões/fallback.
- Restrições: main intocada, sem merge; não misturar Android/APK/DeX/PhoneBox; NeedsReview e aprovação humana mantidos.


### Atualização de prontidão para teste real — 2026-12-06

- HEAD documental confirmado: `19a013c81506198d1687f32cd39d50c1de2b7540`; último código funcional: `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2331 / Run `47728527771`: `completed / success` no SHA do código; teste PID sentinel após saída normal do pai aprovado.
- CI #2332 / Run `47728745464`: `completed / success` no HEAD documental. Jobs/steps aprovados: Restore, Build, validação sintática do setup PowerShell, verificação dos assets WhisperX empacotados, Test cue timeline, ZIP portátil, instalador Inno Setup e uploads.
- Artefatos do Run #2332, não expirados na consulta: instalador `16021320963` (53,290,439 bytes); Windows x64 `16020557142` (75,772,114 bytes); portable ZIP `16020267588` (75,806,655 bytes). Usar o instalador como primeira opção de teste.
- O pacote está compilado e pronto para instalação. O provisionamento WhisperX/modelo pt é opt-in e ocorre na primeira preparação com internet; o modelo não está embutido no instalador. Após preparar, exigir OfflineVerify antes de executar o lote.
- Não há pendência conhecida de compilação/CI neste HEAD. Permanecem exclusivamente as evidências que dependem do ambiente externo: 3 gravações autorizadas pt-BR + letras revisadas/anotação independente para os 6 pontos acústicos; PC Windows real + Holyrics/projeção para os 2 pontos físicos.
- Não conceder pontos antes dessas evidências. Não commitar áudio/letras protegidas/dados pessoais. NeedsReview permanece obrigatório.
