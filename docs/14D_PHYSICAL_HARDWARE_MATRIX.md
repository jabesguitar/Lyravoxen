# 14D — Matriz física de compatibilidade e desempenho

**Estado:** plano de medição definido; medições físicas pendentes.

Matriz: Windows 10/11 com build registrado; Intel i5 de referência e Xeon do ambiente de igreja (modelo/geração, núcleos/threads, clock, RAM, armazenamento, GPU); perfis AVX/AVX2/FMA presentes/ausentes; CPU-only; GPU somente com runtime suportado/licenciado. Não presumir que todos os i5/Xeon compartilham ISA. Concorrência 1/2/4 apenas quando RAM/CPU permitirem, mantendo player responsivo.

Métricas: inicialização, inferência, duração, real-time factor, CPU média/pico, RAM pico, VRAM, I/O, throttling, cancelamento, timeout, falhas, cobertura e latência shadow. Repetir pelo menos três vezes por condição; registrar mediana/P95 e separar carga fria/aquecida.

Harness deve salvar JSON/CSV com timestamp, hardware, SHA de áudio/modelo/worker, versão e configuração. Engine incompatível = SKIPPED_INCOMPATIBLE e fallback suportado, nunca crash. Não publicar números i5/Xeon sem executar nos dispositivos reais; CI hospedada valida somente build/testes.


## Harness 14D.1 — limites de interpretação (11/12/2026)

- CI Principal #3585 / run 48687238431 / SHA 932d9bf041d5c722a0e53f45f6ee9d30ad2bc462: SUCCESS em todos os seis jobs, incluindo build/publicação Windows e FlaUI.
- O harness captura duração, RTF, delta de CPU do processo Lyravoxen, working set atual/pico do processo, memória gerenciada, hardware e hashes de áudio/modelo/worker; exporta JSON/CSV.
- Correção de manutenção no commit dba26f9386afef84446255b7ca7fa8d5d5058f8e remove import System.IO duplicado. A CI desse commit deve ser confirmada antes de declarar a limpeza validada.
- Limite metodológico explícito: PeakWorkingSet64 é pico desde o início do processo, não pico isolado da inferência. CPU/memória observadas são do processo atual; se a engine executa em worker externo, seus recursos não estão incluídos. ManagedMemoryBytes é leitura instantânea após execução, não pico gerenciado.
- Não apresentar esses campos como métricas por inferência/worker até existir amostragem por intervalo e coleta por PID do processo-alvo. Nenhuma medição física i5/Xeon foi executada nesta etapa.


## 11/12/2026 — Refinamento 14D.1.1
- Principal implementa campos separados para PID/CPU delta/working set atual e PeakWorkingSet do worker, quando o provider opcional retorna um PID vivo. O teste fixture usa o próprio processo dos testes; portanto só prova o contrato da API.
- O PID deve vir do processo efetivo de WhisperX no caller real. Captura antes/depois não é telemetria contínua; PeakWorkingSet64 é pico de vida do processo. A disponibilidade do worker deve permanecer false/null quando não houver PID/Process válido.
- A execução #3613 está validando os asserts worker no OfflineTests e build Windows; #3614 adiciona asserts das colunas CSV. Aguardar SUCCESS terminal antes de marcar validação CI.
- Nenhuma medição física Intel i5/Xeon foi feita. Exigir pelo menos três execuções cold/warm por condição, corpus autorizado e exportação auditável antes de publicar qualquer perfil de desempenho.


## Atualização 14D.1.3 — cancelamento seguro (13/12/2026)

- Commit `1cfc7ee3b5802888f6bb14c65898ddffc0e4f105`; Windows build #3941 / run `49048353648` SUCCESS 6/6.
- `HardwareBenchmarkExecutionService.MeasureAsync` rejeita cancelamento antes de coletar hardware/iniciar o delegate e verifica novamente depois que o delegate retorna, antes de calcular/publicar a telemetria. Isso evita classificar como válida uma execução cancelada cujo delegate ignorou o token e retornou normalmente.
- Testes regressivos 14D.1.3 passaram no Cloud Worker/OfflineTests Linux e no pacote offline Windows. Isso valida o contrato de cancelamento; não é benchmark físico nem prova de desempenho em i5/Xeon.


## Atualização 14D.1.3 — cancelamento durante telemetria (13/12/2026)

- Commit `14945643af0171c5b921b1efda26a312fc30ada0`; Windows build #3942 / run `49049043293`, SUCCESS 6/6.
- Verificação final do token adicionada imediatamente antes do retorno de `HardwareBenchmarkMeasurement<T>`. Isso cobre cancelamento que ocorre durante coleta de PID/CPU/memória, após o delegate e durante a construção do snapshot.
- Terceiro teste regressivo cancela o token na segunda consulta do worker PID; o método lança `OperationCanceledException` em vez de devolver telemetria aparentemente válida. Três cenários de cancelamento passaram em Linux e Windows.
- Evidência é de contrato de cancelamento/CI, não benchmark físico; medições Intel i5 e Xeon continuam pendentes.


## 14D.1.4 — pico de memória amostrado durante a execução (13/12/2026)

O benchmark agora mantém separado o pico de vida do processo (`PeakWorkingSet64`) e o pico amostrado durante a execução. Um sampler periódico coleta o working set do processo principal e do worker estável a cada 50 ms. O snapshot e a exportação JSON/CSV registram os picos, número de amostras e intervalo.

O pico do worker só é exportado quando PID e StartTimeUtc são estáveis antes/depois e correspondem à identidade amostrada; em caso de troca/instabilidade, o campo permanece ausente. Trata-se de amostragem aproximada, não de captura contínua: transientes menores que 50 ms podem não ser observados.

Os testes de contrato 14D.1.4 passaram no Cloud Worker e no Windows OfflineTests; build #3971 (run `49113719022`) concluiu SUCCESS 7/7, incluindo FlaUI. As métricas obtidas em CI são apenas prova do sampler no runner/fixtures. **Não** substituem medições físicas repetidas nos Intel i5 e Xeon. O marco 8/9 continua pendente até esses testes reais.


## 14D.2 — Runner local para benchmark físico

O projeto `tools/Lyravoxen.BenchmarkRunner` fornece um executável Windows self-contained separado. Sem argumentos, abre diálogos para selecionar vocal e instrumental WAV; por argumentos, aceita `--vocal`, `--instrumental`, `--corpus-root` e `--output`.

Antes de executar, compara SHA-256 dos dois WAVs com o corpus local autorizado, exige direitos completos e uma anotação adjudicada, e deriva segmentos de referência da adjudicação. Executa três rodadas sequenciais do produtor cromático local, medindo CPU, working set amostrado, elapsed e RTF. Exporta hardware-runs.json/CSV e summary.json/MD em Documents/Lyravoxen/BenchmarkRuns. Não copia nem envia áudio; não acessa rede/Dropbox; não assina nem promove cues.

O artefato auxiliar foi publicado no build #3976 (run `49115712713`): id `16676862764`, 78.207.757 bytes, SHA-256 `d404551c728e388f4ee8267cdba0203c88a46d4ecf1b99069998270e17310a9e`. O smoke test `--self-test` passou.

**Atualização #3978:** o Runner integra `VocalInstrumentalTransferEvaluator` e calcula coverage, omissões/extras, P50/P95/máximo/drift por minuto contra adjudicação; `alignment-evaluation.csv` resume as execuções e `summary.json` contém os relatórios completos e métricas por ocorrência. Continua diagnóstico: `DiagnosticOnly=true`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`, `IsAcousticAcceptanceEvidence=false`. `HoldoutValidated=false`; ainda não restringe automaticamente a partição Holdout. Executa uma gravação por invocação, três repetições sequenciais.

O build #3976 concluiu SUCCESS 7/7. As falhas transitórias #3972 (entrypoint ausente no commit inicial de scaffolding) e #3975 (import System.IO ausente) foram corrigidas antes do sucesso final.


## 14D.3 — Avaliação adjudicada integrada ao Runner (#3978)

O Runner agora chama `VocalInstrumentalTransferEvaluator.Evaluate` depois de cada produção. Para cada repetição, registra coverage, contagens de ground truth/candidatos/matches/omissões/extras, P50/mediana, P95, máximo e drift por minuto, usando tolerância de match de origem padrão de 0,20s. `alignment-evaluation.csv` contém o resumo tabular por execução; `summary.json` inclui o relatório completo e métricas por ocorrência; `summary.md` resume os resultados.

O avaliador valida o artefato candidato e a anotação adjudicada; os relatórios mantêm `DiagnosticOnly=true`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`, `IsAcousticAcceptanceEvidence=false`. O Runner ainda executa uma gravação por invocação e não restringe automaticamente a partição Holdout (`HoldoutValidated=false`). Portanto, as métricas não promovem 6/9 ou 7/9 sem avaliação formal do holdout, corpus completo e trust legítimo.

Run #3978 SUCCESS 7/7: https://github.com/jabesguitar/Lyravoxen/actions/runs/49117114099. Artefato Runner id `16677696992`, SHA-256 `63d36dc0573d706d7b07cc9266a21e53b2a3606a5c81b7e506e5752c658de3bc`.
