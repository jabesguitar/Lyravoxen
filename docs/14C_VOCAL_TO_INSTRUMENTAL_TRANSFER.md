# 14C — Transferência de referência vocal para playback instrumental

**Estado:** especificação pronta; sem transferência acústica real validada.

Pipeline: (1) identificar playback por hash exato e fingerprint de arranjo, sem confundir fingerprint aproximado com identidade; (2) extrair eventos independentes da letra (onsets, mudanças harmônicas/timbrais e seções); (3) associar passagens vocais ao playback preservando ocorrências repetidas, intro/outro, cortes e transposições; (4) estimar mapa temporal monotônico apenas com âncoras acústicas independentes; (5) calcular offset, drift, cobertura, incerteza e erro contra referência humana; (6) abster em passagens ambíguas, baixa cobertura, arranjo incompatível, âncoras cruzadas ou extrapolação.

Evidência: par vocal/playback licenciado, hashes, versões, alinhamento humano adjudicado e holdout; métricas por seção/ocorrência: acerto de associação, cobertura, falso match, erro mediano/P95/máximo e drift. Testar playback real, seek/restart e projeção controlada com aceite humano.

O mapa 04.5 é contrato matemático condicionado a âncoras; não extrai eventos nem cria âncoras. Chroma/DTW sozinho não prova identidade nem transferência. Não copiar timestamps WordCue diretamente. Resultado: bloqueado por 14A, adapter acústico e corpus autorizado.


## 10/12/2026 — 14C.1 implementação do mapeador (parcial)
- Implementado `VocalToInstrumentalAnchorMapper` em `src/Lyravoxen.Desktop/Services/VocalToInstrumentalAnchorMapper.cs`.
- Entrada exige pelo menos três pares de eventos acústicos independentemente extraídos, identificadores únicos, fingerprint SHA-256, similaridade e margem de desambiguação mínimas.
- Exige monotonicidade temporal e escala local limitada; mapeia cues por interpolação linear por trechos; bloqueia extrapolação fora do intervalo de âncoras.
- Preserva texto, seção, ocorrência e camada. A saída é sempre `MappedForReview`, `RequiresHumanReview=true`, `CanApplyAutomatically=false`.
- Testes OfflineTests cobrem mapeamento, âncoras cruzadas, baixa margem e extrapolação proibida. Esses testes validam o algoritmo com âncoras sintéticas; não provam extração acústica nem transferência real.
- Pendente: extrator e matcher de eventos diretamente de áudio autorizado, avaliação contra anotações independentes e holdout.
