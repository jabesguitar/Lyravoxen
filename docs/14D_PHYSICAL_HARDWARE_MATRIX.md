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
