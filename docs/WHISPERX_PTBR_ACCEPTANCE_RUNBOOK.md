

## Requisito de usabilidade — execução pelo próprio Lyravoxen (registrado em 2026-12-07)

O roteiro histórico acima contém comandos PowerShell para diagnóstico manual. A solicitação atual do usuário é não depender de terminal/PowerShell. Portanto, a implementação de produto deve substituir o procedimento operacional por um fluxo dentro do Assistente IA, sem apagar o método técnico histórico:

1. Tela “Validação real do sincronismo” com seleção de três gravações autorizadas e respectivos arquivos de letra; não copiar esses arquivos para o repositório.
2. Validar consentimento/origem, duração, formato, conteúdo e hashes; alertar se as gravações parecem cópias/reencodes da mesma música, deixando a independência final sob confirmação humana.
3. Executar duas rodadas por gravação, com progressos e cancelamento reais, chamando o runner existente como biblioteca/processo gerenciado pelo app (não abrir terminal visível).
4. Exportar automaticamente pacote de evidências em ZIP local com manifest, hashes, CSVs previstos, recursos, logs sanitizados e versão do motor; não incluir áudio/letras por padrão.
5. Importar anotações humanas independentes e adjudicadas por CSV/JSON, validar identidade de seção/ocorrência/camada e gerar relatório final com cobertura, omissões, extras, mediana, P95, drift, CPU/RAM/tempo.
6. Manter NeedsReview até aprovação explícita e registrar autor/data/método da adjudicação.
7. Se o fluxo in-app ainda não existir, o status deve dizer “roteiro preparado — execução pendente”; não alegar que a avaliação real foi executada.

**Dependência externa inevitável:** o Lyravoxen precisa receber/abrir três gravações reais autorizadas, letras exatas e duas anotações humanas independentes. Um agente remoto não tem como inventar ou validar esses dados. O teste físico também exige um Windows/saída Holyrics/projeção reais.
# Roteiro de aceite real — WhisperX pt-BR

Status: preparado, ainda NÃO EXECUTADO com gravações reais. Este roteiro não representa medição de precisão.

## Pré-requisitos

- Windows 10/11 x64 e Lyravoxen atualizado.
- Três gravações cantadas em português brasileiro, distintas e autorizadas para teste.
- Letras exatas em UTF-8, revisadas para cada gravação.
- Internet e vários GB livres apenas para a primeira preparação do modelo.
- Não versionar áudio, letras protegidas ou resultados no Git.

## Preparação pelo aplicativo

1. Abrir Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente.
2. Confirmar Python 3.11, FFmpeg, PyTorch CPU, WhisperX e o modelo português.
3. Aguardar o manifesto offline verificado.
4. Confirmar que o resultado permanece NeedsReview. Preparar o modelo não aprova sincronização.

## Preparar os casos

Criar uma pasta local fora do repositório, com três WAVs e três arquivos TXT correspondentes. O conjunto deve cobrir refrão repetido, ad-libs/backing vocals, pausas instrumentais, pronúncia/contrações e mudança de andamento. Não usar três cortes da mesma faixa como três gravações independentes.

Criar manifest.json com caminhos relativos à pasta do manifesto:

```json
{
  "cases": [
    { "id": "faixa_01", "audio": "faixa-01.wav", "lyrics_file": "faixa-01.txt" },
    { "id": "faixa_02", "audio": "faixa-02.wav", "lyrics_file": "faixa-02.txt" },
    { "id": "faixa_03", "audio": "faixa-03.wav", "lyrics_file": "faixa-03.txt" }
  ]
}
```

## Executar duas vezes por gravação

Abra PowerShell e ajuste a pasta do repositório:

```powershell
$root = Join-Path $env:USERPROFILE "Documents\Lyravoxen-AI-Acceptance"
$python = Join-Path $env:LOCALAPPDATA "Lyravoxen\whisperx-env\Scripts\python.exe"
$model = Join-Path $env:LOCALAPPDATA "Lyravoxen\WhisperXModels"
$environment = Join-Path $env:LOCALAPPDATA "Lyravoxen\whisperx-pt-environment.json"
$runner = "C:\CAMINHO\DO\REPOSITORIO\tools\whisperx-aligner\run_validation_batch.py"
if (-not (Test-Path $python)) { throw "Python WhisperX não encontrado." }
if (-not (Test-Path $model)) { throw "Cache do modelo não encontrado." }
if (-not (Test-Path $environment)) { throw "Manifesto offline não encontrado." }
if (-not (Test-Path $runner)) { throw "Ajuste o caminho do runner." }
& $python $runner --manifest (Join-Path $root "manifest.json") --python $python --model-dir $model --environment-manifest $environment --output-dir (Join-Path $root "results") --runs-per-case 2 --timeout-seconds 1200
if ($LASTEXITCODE -ne 0) { throw "Lote WhisperX falhou. Preserve logs e resultados." }
```

O runner exige três casos, confere o manifesto offline/modelo fixado, registra SHA-256 dos áudios e letras e grava predicted_words.csv por repetição. O resumo mede estabilidade entre repetições, não precisão musical.

## Anotação e avaliação independente

Dois passes humanos independentes devem marcar início/fim de cada palavra audível na voz principal. Resolver divergências por adjudicação sem ajustar a referência para coincidir com WhisperX.

CSV de referência e previsão devem conter: word,start,end,section_id,occurrence_id,layer. Os tempos são segundos relativos ao início do áudio. occurrence_id separa refrões repetidos; layer separa lead e backing vocals. O sistema não classifica automaticamente essas camadas.

Converter e avaliar cada faixa:

```powershell
$tools = "C:\CAMINHO\DO\REPOSITORIO\tools\whisperx-aligner"
& $python (Join-Path $tools "annotations_to_json.py") (Join-Path $root "annotations\faixa-01-reference.csv") (Join-Path $root "annotations\faixa-01-predicted.csv") --output (Join-Path $root "annotations\faixa-01-evaluation.json") --tolerance-ms 150 --require-identities
if ($LASTEXITCODE -ne 0) { throw "Conversão de anotações falhou." }
& $python (Join-Path $tools "evaluate_alignment.py") (Join-Path $root "annotations\faixa-01-evaluation.json") --output (Join-Path $root "annotations\faixa-01-report.json") --require-identities
if ($LASTEXITCODE -ne 0) { throw "Avaliação falhou." }
```

Repetir nas três faixas. 150 ms é apenas tolerância descritiva do exemplo; definir os critérios de aprovação antes de examinar os resultados.

## Relatório obrigatório

- Cobertura, omissões e palavras extras/duplicadas.
- Erro absoluto de início, fim e ponto médio: mediana e P95.
- Deslocamento entre ocorrências de refrão e drift por seção/ocorrência/camada.
- CPU, RAM e tempo observados; null significa NÃO MEDIDO.
- Timeout, cancelamento, fallback, estabilidade e versão/hash do modelo.
- Decisão humana fundamentada.

Falta de qualquer métrica significa NÃO TESTADO, nunca erro zero. Não promover perfil automaticamente. Manter NeedsReview até aprovação explícita.

## Aceite físico Windows/Holyrics

Após a avaliação acústica: testar áudio local no PC alvo; pausa/retomada/seek; troca de faixa; projeção local palavra a palavra; Quick Presentation do Holyrics, permissões e fallback por frase. Registrar versões e evidências.

## Estado

Este roteiro foi preparado e versionado. Nenhuma gravação real foi avaliada e nenhum teste físico foi executado nesta sessão. O checklist ponderado permanece 92/100 até coleta e aprovação dessas evidências.

## Hardening do runner de aceite — lote 59

Antes de iniciar o modelo, o runner agora exige caminhos relativos que permaneçam dentro da pasta do manifesto (incluindo resolução de symlinks), rejeita conteúdo de áudio duplicado entre os três casos por SHA-256 e valida cada resposta do worker: protocolo v1, engine WhisperX, idioma pt, modelo português fixado, duração finita, pelo menos duas palavras, intervalos válidos dentro da duração, ordem temporal, score entre 0 e 1 quando presente e métricas de recursos finitas. A comparação de repetibilidade não pareia tokens vazios/pontuação isolada. Esses controles evitam aceitar um lote malformado ou três cópias da mesma gravação; não medem precisão acústica.


Nota de integridade do conjunto: a checagem SHA-256 do runner rejeita duplicatas byte-a-byte, mas hashes diferentes não provam que gravações são musicalmente distintas (por exemplo, reencodificação da mesma faixa). A seleção de três gravações independentes continua exigindo confirmação humana e evidência de origem/autorização.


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


## Lote 61 — instrumentação da amostragem externa (2026-12-06)

- HEAD acompanhado: `6cd507e41a2ad6d541b8566726690d4d15053130`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O commit atual contém ajuste/teste de amostragem periódica de árvore de processos com processo filho de longa duração. O runner separa recursos reportados pelo worker (CPU/RSS no término) dos recursos observados pelo runner (CPU amostrada, RAM máxima observada e duração).
- O teste embarcado verifica uma execução de processo prolongada, retorno JSON, método de amostragem, valor de RAM observado e duração mínima. A suíte também mantém os testes de path traversal, hash duplicado, contrato do worker e saída inválida do Lote 59.
- Limitação explícita: `peak_ram_mb` é o máximo entre amostras de processo/descendentes; picos transitórios entre amostras podem ser perdidos. Isso não é pico absoluto garantido. Ausência de psutil ou falha de amostragem deve ser tratada como NÃO MEDIDO.
- CI Windows #2307 / Run `47724978896`, SHA `6cd507e41a2ad6d541b8566726690d4d15053130`: última consulta em `2026-12-07T00:49:50Z`, estado `in_progress`; setup PowerShell e Restore concluídos, Build em execução; teste cue timeline e empacotamento ainda pendentes. Não declarar CI verde.
- Não houve execução WhisperX em gravação real, nem validação manual independente, nem aceite físico Windows/Holyrics. Pontuação não muda: **92/100**; lote 59 não repetido.
- Próxima ação: confirmar conclusão do CI #2307; se verde, avançar para preparação no PC Windows com três gravações autorizadas, letras exatas e anotação independente; os dois pontos físicos permanecem pendentes até o aceite real.
- Restrições preservadas: sem alterações em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox, `NeedsReview` e aprovação humana mantidos.

## Evidência de build atualizada — Lote 61 (2026-12-06)

- CI #2318 / Run `47725991915`: completed/success. CI #2319 / Run `47726072160`: completed/success. Ambos passaram Test cue timeline e empacotamento Windows (Windows x64, portable e installer).
- A amostragem externa de CPU/RAM é observacional; pico de RAM é o máximo entre amostras. Picos curtos entre amostras podem faltar. Se psutil/amostragem falhar, marcar `not_measured`.
- Esta aprovação não atende aos critérios acústicos: ainda são necessárias três gravações autorizadas distintas cantadas em pt-BR, letras exatas, duas execuções por caso e referências humanas independentes com adjudicação.
- A precisão ponderada não recebe pontos até completar relatório acústico real; aceite físico Windows/Holyrics continua separado.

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
