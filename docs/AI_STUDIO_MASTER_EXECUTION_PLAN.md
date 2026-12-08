# Plano mestre local — Estúdio IA e sincronização musical Lyravoxen

Leia primeiro [AGENTS.md](../AGENTS.md) e cumpra o protocolo de continuidade antes de qualquer alteração.

- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch desta variante: `feature/ai-sync-original-left` (Principal, navegação à esquerda).
- Plano complementar de lotes J0–J11: https://github.com/jabesguitar/Lyravoxen/blob/feature/ai-sync-equipe-right/docs/AI_STUDIO_MASTER_EXECUTION_PLAN.md
- Não copiar XAML da Equipe; paridade funcional exige preservar a navegação à esquerda e a geometria aprovada da Principal.
- Score musical permanece 92/100 até evidência acústica PT-BR real e aceite físico Windows/Holyrics.

## Estado de validação confirmado em 08/12/2026
- HEAD de código: `27cc39e828ddf45bfb97270053e9d8a3314cec9a`.
- Windows build #2951 / run `48000109735`: COMPLETED/SUCCESS; cloud-worker-tests e build aprovados.
- CPU compatibility #5 / run `48000109646`: COMPLETED/SUCCESS; checkpoint CTC PT-BR carregado em Windows CPU, FFmpeg/WAV decode e silêncio rejeitado.
- Artefatos #2951: Windows x64 `16141033141`; portable `16141720170`; installer `16141500904`.
- TurboLyricsLocalService e MVocalToolkitResultParser têm blobs idênticos aos da Equipe; preservar diferenças de UI, Help, parser/testes quando justificadas pelo layout e histórico.
- Teste CPU e CI não provam qualidade em canto PT-BR; falta corpus autorizado e validação física.

## Lote J12 pré-registrado — runtime transacional
- Substituir a criação destrutiva de venv final por ambiente staging exclusivo.
- Executar instalação, pip check, smoke-test do modelo e fingerprint antes de promoção.
- Fazer promoção com backup/rollback e manifesto transacional.
- Serializar upgrade/preparação e alinhamento para impedir substituição de ambiente em uso.
- Cobrir sucesso, staging inválido, falha de manifesto, rollback e cancelamento em testes offline.
- Arquivos planejados: TurboLyricsLocalService.cs, helper transacional, OfflineTests csproj/Program.cs. Ajuda apenas se estado/UX mudar.
- Não alterar XAML, layout, player ou timeline ao vivo.


## Lote J13 — dependências reproduzíveis e proveniência do runtime
- Usar os logs das execuções CPU compatibility Windows #6 e #7 como evidência de resolução real; extrair versões efetivamente instaladas, sem inferir versão apenas da faixa de dependência.
- Substituir faixas flutuantes por conjunto versionado e reproduzível para Python 3.11/Windows CPU; considerar dependências transitivas relevantes e compatibilidade do checkpoint.
- Gerar snapshot de dependências instalado (ex.: `pip freeze --all`) durante o staging e registrar SHA-256, versões, versão do Python, arquitetura, versão turbo-lyrics, commit upstream e revisão/hash do modelo no manifesto.
- Validar o snapshot antes da promoção; detectar runtime alterado/incompleto e oferecer reparar em staging sem apagar o motor ativo.
- Testar versões incompatíveis, dependência ausente, manifesto adulterado, upgrade com rollback e execução offline após instalação.
- Não elevar score musical: pinning/reprodutibilidade não demonstra precisão de canto.


## Lote J14 — recuperação após interrupção durante promoção
- Recuperar runtime/manifesto se o processo ou Windows for interrompido entre renomeações da promoção J12.
- Correlacionar diretório e manifesto `.rollback-<id>`; só restaurar pares completos e validar hashes/manifesto antes de marcar runtime preparado.
- Se o ativo estiver válido, preservar ativo e limpar backups órfãos somente após confirmação; se estiver incompleto, restaurar backup íntegro e mover restos para quarentena, sem apagar automaticamente.
- Não restaurar um diretório sem o manifesto correspondente; não escolher backup por nome apenas; nunca apagar a única cópia íntegra.
- Executar recuperação sob o mesmo gate que protege preparação e alinhamento; testes simulam interrupções antes/depois da troca do diretório, antes/depois do manifesto e durante limpeza.
- J14 depende de J12 aprovado nas duas variantes. Não alterar UI/layout nem timeline ao vivo.


## Evidência concreta para J13 — Windows CPU compatibility #6/#7
Ambas as execuções (#6 Equipe e #7 Principal) usaram Python 3.11.9 x64 e pip 26.3, resolveram o mesmo conjunto:
- torch 2.15.0+cpu; numpy 1.26.4; soxr 1.2.0
- faster-whisper 1.2.1; transformers 4.57.6; turbo-lyrics 0.1.0
- ctranslate2 4.9.2; onnxruntime 1.32.0; av 18.1.1
- huggingface-hub 0.36.2; tokenizers 0.22.2; safetensors 0.8.0
- protobuf 7.36.2; flatbuffers 25.12.19; fsspec 2026.9.0
- MarkupSafe 3.0.4; Jinja2 3.1.6; filelock 4.3.3; setuptools 84.2.1
- certifi 2026.11.20; charset-normalizer 3.5.3; colorama 0.4.6; idna 3.21; requests 2.34.2; urllib3 2.8.0
- mpmath 1.3.0; networkx 3.6.1; sympy 1.14.0; packaging 26.4; PyYAML 6.0.4; regex 2026.12.6; tqdm 4.70.1
Esta lista é o conjunto observado nos logs dos dois runners, não uma alegação de hash/wheel lock ainda. J13 deve materializar lock exato, verificar disponibilidade dos wheels e capturar `pip freeze --all`/SHA no manifesto.


## J12 concluído — CI e artefatos aprovados (08/12/2026)
- Código J12 Principal: `eb2c33356795b44776b48341b41412a585949a94`.
- Windows build #2957 / run `48002560845`: COMPLETED/SUCCESS; `cloud-worker-tests` e `build` SUCCESS. OfflineTests, C# static checks, Help coverage, parity, source assets, evaluator, Worker, formulário público e página remota móvel passaram.
- Artefatos Principal #2957:
  - Windows x64 ID `16142226537`, 88,077,696 bytes, SHA-256 `3d4a7e41313efa832d40b8a7a6ac0e35515809a0cc574259f2f65f3d87cdeacf`.
  - Portable ID `16141618192`, 88,075,769 bytes, SHA-256 `a382c5daaba03212057f05a6fe0ac4641ef2d169fc2f326fab193d0ae2075474`.
  - Installer ID `16142755793`, 62,600,897 bytes, SHA-256 `593dc48cef9cb94bfeb6abb427a66a201d7fe513ced45b4fd4c7f743963a058e`.
- CPU compatibility Principal #7 / run `48001586006`: COMPLETED/SUCCESS; modelo CTC PT-BR carregado, FFmpeg/WAV decode e silêncio rejeitado.
- J12: ambiente staging, smoke test antes da promoção, backup/rollback, manifesto transacional e gate compartilhado entre preparação/alinhamento implementados; fixture de testes corrigido; imports explícitos corrigidos. CI não substitui teste físico de atualização/rollback em PC real.
- Score musical permanece 92/100; não há corpus cantado autorizado nem benchmark adjudicado.
- Próximo: iniciar J13 (lock de dependências e proveniência) somente com versões observadas em #6/#7, sem atualizar versões por inferência.



## J13 — implementação enviada e validação lock-specific em andamento (08/12/2026)
- Código J13 Principal: `49caa80a11acdfeb595ae4a3412f803fb77b3ff6`; adiciona lock Windows CPU exato, recurso embarcado, validação de versões, snapshot `pip freeze --all`, SHA-256 no manifesto schema 2 e detecção de lock/snapshot adulterados.
- Windows build #2959 / run `48005732269`: COMPLETED/SUCCESS, ambos os jobs aprovados. Artefatos:
  - Windows x64 ID `16143042932`, 88,080,607 bytes, SHA-256 `933e758415e9a302ae2e4b17d94c7f8a452b30a98389999c08c2fdd3db88b4c9`.
  - Portable ID `16143950553`, 88,078,642 bytes, SHA-256 `d8618e5bcad43a24a29ee91c97982417cc9840edcb6e320787a34527948d946a`.
  - Installer ID `16142654130`, 62,601,250 bytes, SHA-256 `be542663dfef5a89a46e8e3f86dc2c89ead471e80e8564e9260657d57e164ee0`.
- CPU compatibility #9 / run `48005732171`: SUCCESS, porém ainda executou o workflow antigo (dependências por faixa no Python global), portanto não valida o novo lock.
- Workflow CPU atualizado para consumir o lock no venv aninhado, validar todas as versões e carregar o modelo nesse mesmo ambiente. Commit de workflow: `99f990ecb43f941eed6251e6eef51f20a1ed40df`.
- Execuções lock-specific atuais: Windows build #2961 / `48006545967` e CPU compatibility #11 / `48006545930`, ambas IN_PROGRESS na última consulta. Não marcar J13 concluído até ambas terminarem com sucesso e artefatos serem inspecionados.


## J13 — dependência ausente identificada no lock-specific Windows CPU #10
- CPU compatibility Equipe #10 / run `48006521582` falhou ao carregar CTC porque o lock não continha `typing-extensions==4.16.0`; logs mostram que huggingface-hub 0.36.2 e torch 2.15.0+cpu exigem esse pacote.
- A etapa de validação de versões imprimiu sucesso porque o lock omisso não era detectado; `pip check` imprimiu a dependência ausente, mas o PowerShell não propagou o código de saída do processo nativo antes de seguir para o modelo.
- Correção pré-registrada: incluir `typing-extensions==4.16.0` no lock, validar o pacote na lista e fazer cada chamada pip do workflow verificar `$LASTEXITCODE` imediatamente. Não confiar apenas em `$ErrorActionPreference` para comandos nativos.
- CPU compatibility Principal #11 / `48006545930` ainda estava em execução na última consulta; acompanhar seu resultado. Build Windows #2960 / `48006521577` também estava em andamento; não fazer novo push até terminar, pois a concorrência de build cancela execuções anteriores.
- J13 não está aprovado até lock + `pip check` + carga de modelo em venv aninhado passarem nas duas variantes.


## J13 — lock específico validado em Windows CPU (08/12/2026)
- CPU compatibility Equipe #12 / run `48007390931`: COMPLETED/SUCCESS usando venv aninhado e lock do repositório. Logs confirmam pip 26.3, todas as versões do lock incluindo `typing-extensions==4.16.0`, `WINDOWS_CPU_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`.
- CPU compatibility Principal #13 / run `48007473291`: COMPLETED/SUCCESS com os mesmos sinais de validação e mesmas versões.
- O PowerShell agora verifica `$LASTEXITCODE` após cada instalação e `pip check`; o teste offline também confirma que o lock contém `typing-extensions==4.16.0`.
- Gates CPU/lock J13 passaram nas duas variantes. Windows builds lock-specific #2962 / `48007390581` e #2963 / `48007473252` ainda estavam em execução na última consulta; aguardar sucesso e inspecionar os seis artefatos antes de fechar J13.


## J13 concluído — lock de dependências e proveniência validados (08/12/2026)
- Código final Principal: `4a80e120fb9554bb08ec48e421d0bcaebd1136df`.
- CPU compatibility #13 / run `48007473291`: COMPLETED/SUCCESS no venv aninhado, com lock versionado, pip 26.3, `typing-extensions==4.16.0`, validação de todas as versões, pip check, carregamento CTC PT-BR, FFmpeg/WAV e rejeição de silêncio.
- Windows build #2963 / run `48007473252`: COMPLETED/SUCCESS; cloud-worker-tests e build SUCCESS.
- Artefatos Principal #2963:
  - Windows x64 ID `16144066887`, 88,080,633 bytes, SHA-256 `ab0a4f585f08dd9f16ee33e5219f85df4279747945817c10a3a89c5b2226dc35`.
  - Portable ID `16143587938`, 88,078,628 bytes, SHA-256 `1839e5e8808061a0052a18850d4cb55deaae2ae4bc838f92636d14eeb5f15db4`.
  - Installer ID `16142699877`, 62,600,725 bytes, SHA-256 `6ae2d3293fe97c46a0d9b3f7fd3c5b5de27a5e7221d3e1a7b66008815513f749`.
- Manifest schema 2 registra SHA-256 do lock e snapshot `pip freeze --all`, além do perfil CPython 3.11 / Windows x64 / pip 26.3. `IsPrepared` recusa lock/snapshot ausentes ou alterados.
- O workflow de compatibilidade foi atualizado para usar o mesmo venv aninhado do aplicativo, lock versionado e checagem explícita de exit codes.
- J13 aprovado nas gates CI/CPU; não representa prova de precisão acústica em canto real. Score permanece 92/100.
- Próximo lote: J14 recuperação após interrupção no meio da promoção transacional; pré-registrado, ainda não implementado.



## J14 — correção de compilação pré-registrada (08/12/2026)
- Windows build #2964 / run `48008826211` na Equipe falhou no OfflineTests antes do build Windows: `TurboLyricsRuntimeManifest` expõe a propriedade `Version`, não `EngineVersion`. O novo método `IsRecoverableRuntimePair` usou o nome incorreto.
- Correção limitada: comparar `manifest.Version == EngineVersion`; manter a validação de source commit, modelo, Python, lock e snapshot.
- CPU compatibility Principal #15 / run `48008917352` permanece em execução e não compila o C# helper; acompanhar separadamente.
- Não declarar J14 aprovado até testes offline e Windows build passarem nas duas branches, além de verificar cenários de recuperação.


## J20 — resultado da primeira CI e correção do harness (08/12/2026)
- Run Windows #2991 / `48082992706`, SHA `956aef212cbca6fea7047877f7f031b879afcb7a`: falhou no primeiro passo `dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release`, erro CS1529 em `Program.cs(1273,1)`. Causa exata: diretiva `using Lyravoxen.Services;` duplicada inserida após declarações locais; o arquivo já importa o namespace no início. O job Windows build foi skipped por dependência do job cloud.
- Correção mínima preparada: remover apenas a diretiva redundante; os novos testes e os dois helpers permanecem. Nenhuma mudança em UI, player, timeline ou algoritmo de sincronização.
- Turbo-Lyrics Windows CPU Compatibility #18 / run `48082992711` no mesmo SHA permanece independente e em andamento; workflow declara `cancel-in-progress: false`, portanto a correção do harness não interrompe essa prova de compatibilidade.
- J20 permanece em validação: aguardar a CI seguinte com OfflineTests, C# static checks, AI parity, build Windows, cue timeline e artefatos. Não atribuir sucesso ao run #2991.
- Score musical continua 92/100; a alteração é confiabilidade de runtime/test harness, não evidência acústica.


## J20 — CI corrigida e estado intermediário (08/12/2026)
- Correção do harness commitada em `77aa986c4a10759b577bd813dcadbf1d0d60a88a`: removida a diretiva using duplicada de `Program.cs`; o namespace já estava importado no topo. O erro CS1529 do run #2991 foi endereçado sem mudar lógica funcional.
- Turbo-Lyrics Windows CPU Compatibility #18 / run `48082992711` terminou COMPLETED/SUCCESS no SHA `956aef212cbca6fea7047877f7f031b879afcb7a`. Log confirma `TURBO_LYRICS_DEPENDENCY_LOCK_OK`, `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`, `WINDOWS_FFMPEG_WAV_DECODE_OK` e `WINDOWS_SILENCE_NEGATIVE_CONTROL_REJECTED`; compatibilidade básica Windows CPU aprovada, sem prova de precisão em canto real.
- Windows build #2992 / run `48083482671`, SHA `77aa986c4a10759b577bd813dcadbf1d0d60a88a`, continua IN_PROGRESS. Já passaram: OfflineTests (incluindo J20), Help coverage, C# static checks, AI layout parity, source assets/worker payload, WhisperX evaluator diagnostics e Cloudflare Worker. Na última consulta, `Install Playwright Chromium` estava em andamento; formulário público e controle remoto móvel ainda pendentes; job Windows build ainda não iniciou. Nenhum artefato deste SHA confirmado.
- Não fazer novo push de código na Principal enquanto #2992 estiver ativo; workflow usa cancel-in-progress=true. Atualização documental não aciona Windows build por paths-ignore de Markdown.
- J20 permanece parcialmente validado: helpers de lease/path e testes offline passaram no Ubuntu; aguardar Chromium, job Windows/NTFS, build, timeline e três artefatos antes de fechar.
- Próxima portagem: depois da validação Principal, integrar J19 fail-safe + J20 nas duas branches oficiais com portagem seletiva; a Equipe ainda está em J18 e não contém o J19/J20 atualizados.
- Prioridade mantida: sincronização automática IA letra-vídeo e aba IA; botão Atualizar acervo é backlog complementar documentado, não substitui nem reordena as prioridades. Score musical 92/100.


## Pré-registro J21 — integridade do corpus acústico e caminho local (08/12/2026)
- Prioridade do usuário reafirmada: sincronização automática IA letra-vídeo e aba IA são o trabalho central; Atualizar acervo é melhoria complementar.
- J20 / Windows build #2992 / run 48083482671, SHA 77aa986c4a10759b577bd813dcadbf1d0d60a88a: job Ubuntu concluiu SUCCESS, incluindo OfflineTests, C# lint, paridade IA Principal, assets, evaluator, Cloudflare Worker, Playwright Chromium, formulário público e controle remoto móvel. Job Windows passou nos OfflineTests transacionais/NTFS; no último poll, Build native adblock engine estava em andamento. Aguardar build, cue timeline, ZIP, installer e uploads. Não iniciar push de código enquanto run ativa (cancel-in-progress=true).
- Auditoria adicional identificou lacuna no BenchmarkCorpusManifestValidator: os testes S1-B usam o mesmo SHA-256 e o mesmo arquivo para as três gravações, e o validador aceita o corpus. Isso contradiz o requisito de três gravações distintas.
- J21 (próximo lote de código após #2992 terminal): exigir três SHA-256 distintos e caminhos distintos; rejeitar caminhos relativos vazios, rooted/traversal e escapes; validar reparse points/symlinks em cada diretório intermediário e no root; usar comparação de caminho sensível ao sistema operacional; tratar entradas nulas/malformadas sem NullReferenceException. Atualizar fixture para três WAVs distintos com hashes calculados.
- Testes J21: corpus válido com três WAVs distintos; duplicata exata de hash; caminho repetido; traversal ../; diretório intermediário symlink/reparse point apontando para fora; root reparse point; manifesto/recordings nulos ou vazios; hash adulterado.
- Não alterar a origem dos arquivos, não commitar áudio ou letras protegidas. Hashes distintos só rejeitam duplicatas byte a byte; reencodes da mesma gravação ainda exigem confirmação humana de independência musical e autorização.
- J22 proposto: fluxo de aceite real dentro da aba IA, sem terminal visível, para selecionar três gravações autorizadas e letras exatas, executar duas rodadas por gravação, exportar pacote de evidências local e importar anotações independentes/adjudicadas. Preservar dados no computador do usuário; nenhum áudio/letra deve ser enviado ao GitHub.
- Pontuação permanece 92/100: 6 pontos de avaliação acústica real e 2 pontos de aceite físico Windows/Holyrics ainda não concedidos. O runner/benchmark e testes sintéticos não substituem gravações autorizadas, anotações independentes e projeção física.
