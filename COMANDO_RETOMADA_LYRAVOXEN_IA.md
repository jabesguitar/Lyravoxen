# COMANDO DE RETOMADA — LYRAVOXEN IA DE SINCRONIZAÇÃO

Copie o bloco abaixo para iniciar a próxima conversa. Este comando continua o trabalho existente; não autoriza recomeçar nem substituir decisões anteriores.

---

CONTINUE O PROJETO LYRAVOXEN — MOTOR IA DE SINCRONIZAÇÃO DE LETRAS. NÃO RECOMECE.

Repositório: https://github.com/jabesguitar/Lyravoxen  
Branch exclusiva: `feature/ai-lyrics-sync-engine`  
Escopo desta frente: Windows Desktop / motor IA de letras e sincronização.

## Regras obrigatórias

1. Antes de alterar código, leia os documentos listados abaixo e consulte o histórico da branch.
2. O GitHub é a fonte da verdade. Confira HEAD real, commits, status da branch, CI e artefatos antes de qualquer ação.
3. Não alterar `main`; não fazer merge automático; não misturar com Android/APK/DeX/PhoneBox.
4. Não iniciar a independência do Holyrics/Rolyrics nesta frente. Existe um comando separado em `COMANDO_INICIO_INDEPENDENCIA_HOLYRICS.md`; só iniciar quando o usuário usar esse comando.
5. Não recomeçar, não remover implementações, não repetir etapas concluídas e não considerar sugestões aprovadas sem confirmação.
6. Trabalhar em lotes grandes e coerentes, preservando qualidade, testes, logs e compatibilidade. Não remover testes nem enfraquecer gates para fazer CI passar.
7. Não inventar percentuais. O único cálculo oficial é a checklist ponderada, com pesos somando 100.
8. Ao concluir cada lote, atualizar checklist, progresso, handoff e histórico Markdown no GitHub. Registrar erros, causa, correção, testes e CI.
9. Responder em português brasileiro. Priorizar pt-BR sem traduzir letras silenciosamente; preservar original, idioma, versão e metadados.
10. Não declarar 100% antes de evidência funcional e aceite real.

## Documentos para leitura obrigatória

- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`
- `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`
- `docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md`
- `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md`
- `docs/AI_AUTOMATIC_PREPARATION_QUICK_GUIDE.md`
- `docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md`
- `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`
- `HISTORICO_LYRAVOXEN_8.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md` (se existir nesta branch)

Se algum caminho não existir, registre e localize o documento equivalente; não invente conteúdo.

## Estado funcional registrado nesta retomada (2026-12-06)

**92/100** O percentual é baseado na checklist ponderada, não em estimativa livre.

Último código validado integralmente:
- Commit de código: `5730e9754f7bc4618997e44f0c16e6207a452988`
- CI Windows #1846 — Run ID `47688160561` — completed / success.
- Restore, Build, Test cue timeline, ZIP portátil, instalador Windows e uploads concluídos.
- O HEAD da branch pode ter commits de documentação posteriores. Sempre consultar o HEAD real antes de trabalhar.

### Capacidades concluídas e preservadas

- Coordenador compartilhado, deduplicação, fila/prioridade e workers limitados.
- Políticas Offline/Hybrid/Online e descoberta local-first.
- Cache persistente, proveniência, status por faixa e integração das rotas de entrada.
- Fingerprint SHA-256 local; assinatura cromática e DTW servem apenas para candidatos, nunca para aplicação automática.
- Perfis locais exigem identidade exata, revisão de letra, confiança, timeline válida e aprovação humana.
- Perfil YouTube sem arquivo local usa caminho separado: mesmo ID, duração dentro de 0,5 s, composição e revisão exatas, gates 90%/82% e aprovação manual. Não há fallback por título/artista ou outro ID. ID+duração não é hash criptográfico do áudio.
- WordCue, relógio absoluto e destaque de palavra em projeção local.
- Holyrics: Quick Presentation com um slide por palavra, frase preservada e palavra ativa em StyledText ciano/negrito; ActionGoToIndex atualiza por timestamps de áudio local e YouTube. Exige Holyrics API Server Local v2.23+ para slides; ActionGoToIndex é permissão opcional; fallback para projeção por frase se não houver suporte.
- Backend opcional WhisperX: worker Python/CPU, protocolo JSON v1, offline em runtime, sem download automático, timeout/cancelamento, integração para áudio local, score acústico separado da cobertura lexical, falha segura e resultado sempre NeedsReview.
- Guia de setup WhisperX: `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md`.

### Pontos ainda não concluídos

- 6 pontos de alinhamento musical real: instalar/configurar modelo WhisperX pt e executar em gravações autorizadas de canto pt-BR; comparar timestamps palavra a palavra com referência manual independente; avaliar refrões repetidos, ad-libs, backing vocals, pausas instrumentais, pronúncia e mudanças de andamento. Não alegar precisão sem esse teste.
- 2 pontos de aceite físico: testar artefato Windows em PC real, Holyrics, projeção, pause/seek/retomada e desempenho. O usuário fará esse aceite em seu equipamento.
- Portanto, 8 pontos permanecem. A checklist atual pode mudar após novas validações; sempre reler o arquivo e recalcular.


## Lotes recentes registrados nesta conversa

- Lote 31: protocolo independente para validar WhisperX pt-BR; script `tools/whisperx-aligner/evaluate_alignment.py`; README de fixtures locais não versionadas.
- Lote 32: validação defensiva do avaliador, rejeitando JSON raiz inválido, item não objeto, tempos não numéricos/não finitos, resources inválido e tolerância inválida.
- Lote 33: CLI sintético integrado a `tests/Lyravoxen.TimelineTests`, com script copiado para a pasta de saída e casos para métricas e entradas inválidas.
- Corrigido CI #1880 (namespace `System.Diagnostics` ausente). O CI #1889 / Run `47689995404` completou Build, testes, ZIP, installer e uploads: SUCCESS. Artifacts: Windows x64, ZIP portátil e Installer. Essa versão validou as verificações sintéticas até então.
- CI #1891 apresentou escopo de variável incorreto em teste de JSON inválido; CI #1905 verificou um commit intermediário que ainda não continha o import `System.Diagnostics`. Ambos são falhas de commits intermediários.
- HEAD de código corrigido: `5385db378c033bd4ca79472ead1b321d9576ed20`. CI #1919 / Run `47690435999` foi iniciado especificamente para esse SHA; confirmar resultado terminal antes de tratar como validação completa.
- O último HEAD real precisa ser consultado: os commits de documentação posteriores podem ter avançado a branch.
- CLI local com fixture sintética passou e rejeitou seis entradas inválidas; métricas de exemplo (2 pareadas, 1 omissão, 0 extras, mediana 70 ms/P95 74,5 ms) são sintéticas, não medição acústica.
- Documentos restaurados se estavam ausentes: `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`.
- Adicionados: `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md`, `tools/whisperx-aligner/evaluate_alignment.py`, `tests/fixtures/whisperx-evaluation/README.md`.

## Setup WhisperX e limites de execução

O guia `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` já define Python 3.10/3.11 64-bit, PyTorch CPU, WhisperX e FFmpeg, além de cache explícito do alinhador pt por `whisperx.load_align_model(language_code='pt', device='cpu', model_dir=...)`. Depois de preparar modelo, confirmar offline. O hook do app executa WhisperX somente com arquivo de áudio local; uma URL YouTube sem arquivo local continua no caminho ASR/tap-sync.
  
## Próxima execução

1. Conferir HEAD atual de `feature/ai-lyrics-sync-engine`, último CI, artefatos e se há regressões após o commit de código validado.
2. Conferir que os documentos de continuidade refletem 92/100, CI #1846 histórico e CI #1919 mais recente com completed/success.
3. Avançar primeiro no teste real do backend WhisperX com modelo pt local e áudio autorizado. Se o ambiente/modelo ou a gravação não estiverem disponíveis, não simular validação: preparar roteiro, harness e pedir somente o insumo essencial ao usuário.
4. Medir erro absoluto mediano/P95, palavras omitidas/duplicadas, deslocamento entre refrões, CPU/RAM e duração. Definir limiar de aceite com evidência, sem inventar.
5. Corrigir os problemas encontrados sem substituir timestamps bons por alinhamento ruim; manter fallback ASR e NeedsReview.
6. Atualizar checklist somente pelos subitens comprovadamente implementados e testados.
7. Quando o motor atingir 100% de implementação validada, entregar o artefato Windows e a lista curta de testes físicos restantes. Não marcar os 2 pontos físicos sem o usuário testar.

Ao final da próxima conversa, atualizar novamente os arquivos de continuidade e gerar o próximo comando de retomada.

---

FIM DO COMANDO.


## Atualização de estado para a próxima retomada

- Lote 31 criou protocolo de validação musical, CLI avaliador e README de fixtures privadas.
- Lote 32 endureceu validação de JSON/timestamps/tolerâncias.
- Lote 33 integrou avaliador à suíte TimelineTests. CI #1919 / Run `47690435999`, SHA `5385db378c033bd4ca79472ead1b321d9576ed20`: Build e Test cue timeline success, ZIP portátil success, app x64 artifact `16005410631`, ZIP artifact `16004816769`; Inno Setup success e instalador pendente de conclusão na última consulta.
- Checklist permanece 92/100, nenhum progresso musical falso. Próximo passo real: preparar modelo local `pt` com WhisperX, pelo menos três gravações autorizadas e referência manual independente. Depois, aceite físico no Windows/Holyrics.

## CI #1919 atualizado — validação completa da árvore de código

- Run #1919 / `47690435999` completed/success para SHA `5385db378c033bd4ca79472ead1b321d9576ed20`, todos passos Windows e uploads concluídos.
- Artefatos: app x64 `16005410631`, ZIP portátil `16004816769`, instalador `16004882335`; hashes estão em RETOMADA_ATUAL / HANDOFF / checklist.
- Percentual oficial segue 92/100. Não marcar pontos restantes sem execução local com gravações autorizadas e aceite físico.


## Retificação CI #1919

Run #1919 / `47690435999` terminou `completed / success` em todas as etapas, inclusive installer upload. Artefatos: app `16005410631`, ZIP `16004816769`, installer `16004882335`. Não há precisão musical real comprovada; checklist fica 92/100.

## Continuação dos Lotes 36–40
O avaliador agora agrupa por section_id/occurrence_id/layer, calcula mediana/P95 de erro absoluto de início/fim/ponto médio e identifica grupos extras. Scripts `tools/whisperx-aligner/prepare_whisperx_pt.ps1` e `verify_model.py` automatizam setup CPU e verificação offline. Testes incluem refrão repetido e backing vocal. CI #1961 / Run `47691882283` no commit `c775c675306ec2b6608397dc27c2e7b5a62f7ccc` precisa de confirmação terminal. Pontuação permanece 92/100; não simular áudio real ou aceite físico.

## Atualização Lotes 41–43
Worker inclui CPU média estimada, RSS RAM final e elapsed_seconds; psutil instalado pelo setup. C# preserva em WhisperXAlignmentResult.Resources e valida. Testes sintéticos cobrem contrato. RAM não é pico. Verificar CI #1973 / `47692071078`. Sem gravações reais, checklist segue 92/100.

## Lotes 44–45
Telemetria do worker agora persiste em SyncProfile (CPU média, RSS RAM final, elapsed). MainWindow preenche campos ao salvar NeedsReview e escreve resumo no AppLog. Teste round-trip adicionado; CI #1988 / `47692337700` pendente de resultado. RAM não é pico. Progresso oficial continua 92/100.

## Evidência CI e ferramentas novas
CI #1988 / `47692337700` completed/success para SHA `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`, incluindo teste de persistência CPU/RAM/duração e três artefatos Windows (app `16004858215`, ZIP `16004703680`, installer `16005222717`). Ferramentas atuais: `evaluate_alignment.py`, `annotations_to_json.py`, `verify_model.py`, `prepare_whisperx_pt.ps1`, `align.py`. Conversor CSV e teste de integração mais recente aguardam CI #2003+. Não aumentar 92/100 sem áudio autorizado e aceite físico.

## CI e conversor CSV
CI #2000 / `47692490019` completed/success com artefatos app `16005364522`, ZIP `16005617799`, installer `16005961159`. CI #2004 / `47692604985` passou Build/Test cue timeline com CSV->JSON->avaliador e separação de refrão/backing. CI #2012 / `47692711113` testa ajuste final do setup PowerShell. Checklist segue 92/100 até gravações reais e teste físico.

## Lotes 46–50
Modelo alinhamento pt fixado em `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`. `verify_model.py` cria manifesto de ambiente e hash opcional do cache; PowerShell prepara, baixa explicitamente e verifica offline. `run_validation_batch.py` exige 3 gravações autorizadas, roda repetidamente, grava CSV/JSON, hashes áudio/letra e métricas, e detecta alterações. Testes com fake worker em 3 casos; CI #2030 completed/success, #2037–#2041 Build/Test passed, #2050 em andamento. Sem áudio real, 92/100.

## Lote 51
O worker informa `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; cliente C# valida ID, SyncProfile persiste `AlignmentModel`, MainWindow grava e loga. Testes cobrem modelo correto, rejeição de modelo inesperado e round-trip. CI #2069 / `47693779897` em andamento. Sem áudio real, 92/100.

## Lote 52
O runner em lote exige manifesto offline verificado e valida que idioma=pt, device=cpu, modelo fixado e caminho do cache correspondam ao usado. SyncProfile também guarda AlignmentModel. CI #2080 passou Build/Test; #2083 valida caminho do modelo. Sem áudio real, 92/100.

## Gate de manifesto offline — CI #2084
As falhas #2080 e #2083 eram fixtures de teste desatualizadas (manifesto obrigatório ausente e depois campos device/model_directory ausentes). Corrigidas. CI #2084 `47694024147` passou Build/Test cue timeline e ZIP/uploads app/ZIP; installer em andamento. O batch runner exige manifesto verified_offline, pt/CPU, ID do modelo e diretório exato.

## CI #2084 — sucesso completo
Run `47694024147` / SHA `864de56c3bb6ac0035b800aa163a7f93612d3cdc` completed/success, incluindo installer. Artefatos app `16005853467`, ZIP `16005874832`, installer `16006615593`. Gate offline/batch testado com fixtures sintéticas, não com áudio real. 92/100.

## Lotes 53–54
Batch runner compara repetibilidade (sequência e jitter start/end/midpoint mediana/P95/máximo). Avaliador calcula drift assinado ms/min global e por grupo. CI #2107 `47694372578` passou Build/Test; pacote em andamento. Próximo CI valida drift. 92/100 sem áudio real.

## Correção mais recente do avaliador
O drift por grupo foi corrigido para tratar grupos previstos sem referência (backing/ad-lib extra) sem KeyError. SHA `801853ab059d848566e6ed19fc91817964143f27`; CI #2128 / `47694615848` em andamento. 92/100 até áudio real.

## CI #2128
Drift por grupo validado no run `47694615848`: Build/Test passaram, app `16006233132`, ZIP `16006447318`; installer pendente na última consulta. #2135 valida batch runner com fingerprint exato de letra. 92/100.

## CI #2135
Run `47694689019` SHA `dea3099dcb647e3dcd579c1709fc42747c8b048b`: Build/Test passaram com batch runner, manifesto offline, 3 casos/2 runs, hash áudio/letra e jitter; app `16006786222`, ZIP `16007190349`; installer em construção. Sem áudio real, 92/100.

## CI #2135 — Windows success
Run `47694689019` completed/success em todas as etapas. Artefatos app `16006786222`, ZIP `16007190349`, instalador `16007245199`; hashes registrados em RETOMADA_ATUAL. Worker fake e métricas sintéticas apenas; 92/100.

## Bloqueio real restante
Não há gravações anexadas nesta conversa nem encontradas na Library. Para os 6 pontos musicais, o usuário precisa executar `run_validation_batch.py` no Windows com pelo menos três gravações autorizadas pt-BR e letras; compartilhar batch_summary.json, worker_response.json, predicted_words.csv e referências manuais. Os 2 pontos finais exigem PC/Holyrics/projeção reais. Não declarar 100% sem esses dados.

## Templates de entrada para a validação real
Criados `tests/fixtures/whisperx-evaluation/manifest.example.json` (3 faixas) e `annotations.example.csv` (colunas de palavra/tempo/seção/ocorrência/camada). Copiar para pasta local, preencher caminhos e anotações; manter áudios e resultados fora do Git.
## Continuidade — setup WhisperX embutido no instalável e portable (2026-12-06)

Branch exclusiva: feature/ai-lyrics-sync-engine. Não alterar main, não fazer merge e não tocar em Android/APK/DeX/PhoneBox.

O pedido do usuário foi eliminar a execução manual de comandos PowerShell para preparar WhisperX. Foi criado o fluxo Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente, com confirmação, status, cancelamento e habilitação do worker somente após verificação offline.

Arquivos novos/alterados principais:
- src/Lyravoxen.Desktop/Services/WhisperXSetupService.cs
- src/Lyravoxen.Desktop/Services/WhisperXForcedAlignmentClient.cs
- src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs
- src/Lyravoxen.Desktop/Lyravoxen.Desktop.csproj
- tools/whisperx-aligner/prepare_whisperx_pt.ps1
- .github/workflows/windows-build.yml

Portable recebe lyravoxen.portable no estágio do ZIP e usa data/ai-runtime se gravável; instalável usa %LOCALAPPDATA%\Lyravoxen e %APPDATA%\Lyravoxen. O script usa WinGet para provisionar Python 3.11 e FFmpeg ausentes. Primeira instalação requer internet, espaço em disco e consentimento. Não alegar que o modelo está incluído no pacote.

Próxima ação: confirmar CI terminal do HEAD mais recente, corrigir qualquer falha de compilação/testes/empacotamento e verificar os assets no instalador e no ZIP. Depois fazer teste real em Windows com e sem WinGet, testar cancelamento e reinstalação. Checklist ponderado continua 92/100; sem gravações pt-BR/referência manual e sem aceite físico não subir percentual.
## Estado CI do setup automático

CI #2180 / Run 47695991895 passou parser PowerShell e Restore, mas falhou no Build por ambiguidade de MessageBox/ProgressBar WPF versus WinForms. Corrigido no SHA 35bcd4ee391c13d6d217a6b673e673911b26459e. Commits seguintes adicionaram handoff de FFmpeg e ainda precisam de build. O HEAD atual não possui CI verde confirmado. Ambiente atual sem dotnet; retomar pela verificação do CI Windows e não declarar o instalável/portable concluído até todos os jobs passarem.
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


## Estado da retomada — CI #2208/#2209
Use este estado como ponto de partida na próxima sessão, sem repetir a inspeção já concluída. Consulte o HEAD real antes de qualquer alteração.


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
