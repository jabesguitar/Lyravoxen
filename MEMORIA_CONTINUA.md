# MEMORIA CONTINUA — LYRAVOXEN AI LYRICS SYNC ENGINE

Atualizado: 2026-12-06
Fonte: branch exclusiva `feature/ai-lyrics-sync-engine`.

## Identidade e limites deste projeto
Motor IA de preparação e sincronização de letras para Windows Desktop. Não misturar com Android/APK/DeX/PhoneBox. Não alterar `main`; não fazer merge automático. A independência de Holyrics/Rolyrics é projeto separado e não deve ser iniciada nesta frente.

## Decisões e requisitos preservados
- Preservar português brasileiro, letra original e metadados exatamente como cadastrados.
- Processamento local/offline opcional; nunca baixar pesos implicitamente durante alinhamento.
- Resultados experimentais permanecem `NeedsReview`; nenhuma aprovação por similaridade ou confiança acústica sem aprovação humana.
- Não atribuir precisão musical sem referência manual independente e medições reais.
- Checklist ponderada de 100 pontos é fonte única do percentual; não contar commits ou testes sintéticos como progresso funcional.
- Não versionar gravações de canto sem licença/autorização, letras protegidas ou dados pessoais.

## Implementação anteriormente validada
- Coordenador compartilhado com deduplicação, prioridades e workers limitados.
- Políticas Offline/Hybrid/Online e cache persistente com provenance.
- Fingerprint SHA-256 local e candidato temporal DTW, sem aplicação automática por semelhança.
- Perfis Validated com identidade/revisão de letra e aprovação humana.
- Identidade YouTube por ID exato e duração, sem fallback por título/artista.
- WordCue, relógio absoluto e projeção local palavra a palavra.
- Quick Presentation Holyrics com slide por palavra, destaque ciano/negrito, ActionGoToIndex e fallback para frase.
- Worker opcional WhisperX local CPU, protocolo JSON v1, modo offline, timeout/cancelamento, validação fail-closed e integração mantendo NeedsReview.
- Último código funcional antes da documentação de continuidade: `5730e9754f7bc4618997e44f0c16e6207a452988`; CI #1846 / Run `47688160561` completed/success.
- HEAD atual deve sempre ser consultado; na retomada anterior era `7a37953532091884a4243968f0c86fc857a76624`, depois recebeu documentação do Lote 31.

## Estado ponderado
92/100 conforme `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`.
- 6 pontos: validação musical real de WhisperX pt-BR.
- 2 pontos: aceite físico em PC Windows, Holyrics e projeção.
Não conceder pontos sem evidências descritas na checklist.

## Lote 31 concluído — preparação de protocolo e avaliador
- `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md`: protocolo para pelo menos três gravações autorizadas, anotação manual independente e avaliação de refrões repetidos, ad-libs, backing vocals, pausas instrumentais, pronúncia e andamento.
- `tools/whisperx-aligner/evaluate_alignment.py`: comparação JSON ref/pred por LCS e métricas cobertura, omissões/extras, erro temporal mediano/P95 e tolerância descritiva; CPU/RAM/tempo podem ser anotados.
- `tests/fixtures/whisperx-evaluation/README.md`: esquema de entrada e regras para amostras externas privadas.
- Atualizados checklist, progresso, handoff, manual acceptance e histórico.
- Smoke test de lógica sintético passou (2 pareamentos, 1 omissão, 0 extras, mediana 70 ms); não é evidência de desempenho/precisão acústica.
- Restaurado `RETOMADA_ATUAL.md` como entrada rápida de retomada.
- `MEMORIA_CONTINUA.md` não existia na branch; criado agora como memória cronológica compacta.

## Próxima ação obrigatória
Executar protocolo no PC Windows do usuário com ambiente WhisperX real:
1. Instalar Python 3.10/3.11, FFmpeg, PyTorch CPU e WhisperX conforme guia.
2. Preparar explicitamente modelo de alinhamento pt; registrar versão, licença, hash e tamanho.
3. Confirmar inferência offline após o cache.
4. Testar ao menos três gravações pt-BR autorizadas com letra revisada; ao menos duas execuções por faixa.
5. Criar anotação manual independente sem observar saída WhisperX; mapear ocorrências de refrão e camadas vocais.
6. Medir CPU, RAM, duração, omissões, extras, erro de início/fim/ponto médio, mediana e P95.
7. Manter NeedsReview; atualizar pontos apenas com prova.
8. Entregar instalador/build atual para teste físico no Windows/Holyrics e concluir os dois pontos finais só após aceite real.

## Notas de continuidade
No início de toda retomada, consultar HEAD real, CI e: RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, checklist, progress, handoff, spec, quick guide, manual acceptance, setup WhisperX e HISTORICO_LYRAVOXEN_8.md. Não assumir que todos existem: confirmar e recriar/atualizar se necessário.


## Atualização Lote 33 — integração CI do avaliador
- Teste CLI Python integrado à suíte TimelineTests e cópia do script para output de testes.
- Verificações sintéticas de métricas e rejeição de tolerância inválida.
- CI #1880 / Run `47689793580` ainda in_progress na última leitura; conferir conclusão depois.
- Sem avanço ponderado, continua 92/100.


## Última atualização — correção CI #1880

- Build do aplicativo Windows passou; etapa Test cue timeline falhou por namespace ausente `System.Diagnostics` nos novos testes CLI.
- Corrigido import e endurecido avaliador para JSON malformado; casos sintéticos e inválidos passaram localmente.
- Confirmar novo CI Windows antes de dizer que integração está verde. Percentual ponderado permanece 92/100.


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
## Lote 44 — setup automático WhisperX nos pacotes Windows (2026-12-06)

A pedido do usuário, o setup do WhisperX foi integrado ao aplicativo, ao instalador Inno Setup e ao ZIP portable para eliminar comandos manuais no PowerShell. O botão está em Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. O app chama WhisperXSetupService, exibe mensagens e permite cancelar; apenas após instalar e validar o manifesto offline grava a configuração enabled=true.

O script empacotado tenta provisionar Python 3.11 e FFmpeg via WinGet em escopo do usuário, cria venv, instala PyTorch CPU, WhisperX/psutil, baixa o modelo pt e verifica o carregamento offline/hash. A primeira preparação precisa de internet e de vários GB livres. Em Windows sem WinGet/App Installer, a instalação automática para com uma mensagem clara; não declarar suporte universal sem testar esses cenários.

Instalável: runtime em %LOCALAPPDATA%\Lyravoxen, configuração em %APPDATA%\Lyravoxen. Portable: o workflow inclui lyravoxen.portable; runtime/configuração vão para data/ai-runtime se gravável, com fallback de runtime para %LOCALAPPDATA%\Lyravoxen se a pasta do portable for somente leitura. Scripts copiados para ai/whisperx-aligner.

CI de validação e empacotamento disparado após as alterações; confirmar o resultado terminal no HEAD mais recente. Checklist continua 92/100, pois não há gravações pt-BR anotadas nem aceite físico.
Complemento técnico do lote 44: o caminho absoluto do FFmpeg verificado é persistido em ffmpeg.path; o cliente WhisperX injeta seu diretório no PATH do subprocesso. IsPrepared exige Python, modelo, manifesto e FFmpeg existentes.
## Registro de CI e correção — Lote 44

Run #2180 / 47695991895 testou o SHA intermediário 13aa603b9b77fc11aec82b5ed5eff51bdcaa38c6. A sintaxe PowerShell e Restore passaram, mas o Build falhou por referências ambíguas WPF/WinForms a MessageBox e ProgressBar em MainWindow.AiQuickPanel.cs. Corrigido no commit 35bcd4ee391c13d6d217a6b673e673911b26459e com nomes WPF totalmente qualificados.

Após esse run, a implementação recebeu ainda persistência e validação de ffmpeg.exe e PATH do worker. Essas alterações não foram cobertas por #2180. Nenhum CI verde do HEAD atual foi localizado; dotnet não está instalado no ambiente local. Não afirmar compilação nem pacote final até nova execução Windows.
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


## Lote 59 — hardening do runner de validação (2026-12-06)

- run_validation_batch.py agora rejeita caminhos absolutos e path traversal para áudio/letra, incluindo symlinks que escapem da pasta do manifesto.
- Exige três gravações com SHA-256 distintos; não permite cumprir o mínimo de três casos com cópias byte a byte da mesma gravação.
- Valida contrato do worker: JSON object, protocolo v1, engine whisperx, language pt, modelo português fixado, duração positiva/finita, pelo menos duas palavras, tempos finitos/positivos/ordenados/dentro da duração, score opcional em [0,1] e métricas CPU/RAM/elapsed finitas e não negativas.
- lcs_pairs não associa tokens cuja normalização fica vazia (ex.: pontuação isolada), evitando estabilidade artificial.
- Teste de contrato adicionado à suíte Windows para paths fora da pasta, duplicação de hash, duração inválida, intervalos fora do áudio, modelo inesperado, score inválido e tokens vazios. Worker fake foi atualizado para declarar engine/language/model corretamente.
- Commits: runner f2759ea6f57862036c4b6000e2e1eb06e9484c0d; testes 6548700e582782b32f5163c5ed9b66191dd30125; correção de indentação do script Python embutido 9dce8e62acd41b4e21631c647c452938ac5fd71f.
- O CI #2259 (run 47700139313) é anterior ao lote 59; aguardar novo CI do commit atual.
- Pontuação continua 92/100. Não atribuir pontos: são guardas de validade do conjunto e protocolo, não evidência de acurácia musical.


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

## 2026-12-06 — Lote 61 concluído em CI — Lyravoxen AI Sync

- Instrumentação externa periódica do processo/árvore para observar CPU e RAM, mantendo métricas worker-reported separadas de runner-observed. Teste de processo filho prolongado integrado.
- Teste C# com script Python inline simplificado com `string.Join(Environment.NewLine, ...)`; remove raw strings aninhadas que causaram regressões. Import JSON explicitado no script.
- Código validado: `1eb6b099ffc55e1504561d90039ba2e8123fcc2a`.
- CI #2318 / Run `47725991915` completed/success no código. CI #2319 / Run `47726072160` completed/success no HEAD documental. Ambos passaram Build, Test cue timeline e empacotamento Windows.
- Artefatos #2318: Windows `16020075442`, portable `16020055232`, installer `16020205094`; hashes e tamanhos completos em RETOMADA_ATUAL.md e AI_LYRICS_SYNC_ENGINE_PROGRESS.md.
- Artefatos #2319: Windows `16019424476`, portable `16020165251`, installer `16019970849`; hashes e tamanhos completos em RETOMADA_ATUAL.md.
- RAM de `run_validation_batch.py` é máximo observado entre amostras; não é pico absoluto garantido. Sampler sem psutil/falha = `not_measured`.
- Progresso oficial permanece 92/100; 6 pontos dependem de validação acústica real, 2 de aceite físico Windows/Holyrics. Nada concedido por CI ou fixture.
- Ausentes nesta sessão: três gravações pt-BR autorizadas + letras exatas e equipamento físico Windows/Holyrics para aceite. NeedsReview e aprovação humana permanecem.
- Main `af1707305fc6851628fcf070f5a19b26b2471134` não foi alterada; sem merge e sem escopo Android.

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


### Atualização de estado — pacote pronto para teste real (2026-12-06)

- HEAD documental: `19a013c81506198d1687f32cd39d50c1de2b7540`; código: `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- Run #2331 `47728527771`: completed/success; PID sentinel validado após saída normal do pai.
- Run #2332 `47728745464`: completed/success; Restore, Build, validação PowerShell, assets WhisperX, Test cue timeline, portable ZIP, instalador e uploads aprovados.
- Artefatos #2332: installer `16021320963`; Windows x64 `16020557142`; portable ZIP `16020267588`; todos não expirados na última consulta.
- Preparação do WhisperX continua opt-in e requer internet na etapa inicial para ambiente/modelo. Modelo não está dentro do pacote. A verificação offline gera manifesto e é pré-requisito do runner.
- Prontidão de software/compilação: sem pendência conhecida neste HEAD. Validação real ainda não feita: 6 pontos musicais e 2 pontos de aceite físico continuam 0 concedidos.
- Não alegar precisão musical com CI verde. Não modificar main, não fazer merge, não tocar em Android/APK/DeX/PhoneBox; manter NeedsReview e aprovação humana.
