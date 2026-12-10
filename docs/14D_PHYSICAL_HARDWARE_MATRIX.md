# 14D — Matriz física de compatibilidade e desempenho

**Estado:** plano de medição definido; medições físicas pendentes.

Matriz: Windows 10/11 com build registrado; Intel i5 de referência e Xeon do ambiente de igreja (modelo/geração, núcleos/threads, clock, RAM, armazenamento, GPU); perfis AVX/AVX2/FMA presentes/ausentes; CPU-only; GPU somente com runtime suportado/licenciado. Não presumir que todos os i5/Xeon compartilham ISA. Concorrência 1/2/4 apenas quando RAM/CPU permitirem, mantendo player responsivo.

Métricas: inicialização, inferência, duração, real-time factor, CPU média/pico, RAM pico, VRAM, I/O, throttling, cancelamento, timeout, falhas, cobertura e latência shadow. Repetir pelo menos três vezes por condição; registrar mediana/P95 e separar carga fria/aquecida.

Harness deve salvar JSON/CSV com timestamp, hardware, SHA de áudio/modelo/worker, versão e configuração. Engine incompatível = SKIPPED_INCOMPATIBLE e fallback suportado, nunca crash. Não publicar números i5/Xeon sem executar nos dispositivos reais; CI hospedada valida somente build/testes.
