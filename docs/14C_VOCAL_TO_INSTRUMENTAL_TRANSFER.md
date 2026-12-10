# 14C — Transferência de referência vocal para playback instrumental

**Estado:** especificação pronta; sem transferência acústica real validada.

Pipeline: (1) identificar playback por hash exato e fingerprint de arranjo, sem confundir fingerprint aproximado com identidade; (2) extrair eventos independentes da letra (onsets, mudanças harmônicas/timbrais e seções); (3) associar passagens vocais ao playback preservando ocorrências repetidas, intro/outro, cortes e transposições; (4) estimar mapa temporal monotônico apenas com âncoras acústicas independentes; (5) calcular offset, drift, cobertura, incerteza e erro contra referência humana; (6) abster em passagens ambíguas, baixa cobertura, arranjo incompatível, âncoras cruzadas ou extrapolação.

Evidência: par vocal/playback licenciado, hashes, versões, alinhamento humano adjudicado e holdout; métricas por seção/ocorrência: acerto de associação, cobertura, falso match, erro mediano/P95/máximo e drift. Testar playback real, seek/restart e projeção controlada com aceite humano.

O mapa 04.5 é contrato matemático condicionado a âncoras; não extrai eventos nem cria âncoras. Chroma/DTW sozinho não prova identidade nem transferência. Não copiar timestamps WordCue diretamente. Resultado: bloqueado por 14A, adapter acústico e corpus autorizado.
