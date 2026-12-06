# Fixtures locais de avaliação WhisperX

Os áudios e suas letras integrais não devem ser commitados. Coloque cada conjunto de teste em pasta local fora do repositório e use IDs anonimizados.

Cada arquivo JSON de entrada do avaliador deve conter:
- tolerance_ms: tolerância provisória de análise, não critério de aprovação;
- reference: palavras anotadas manualmente, cada uma com word/start/end;
- predicted: palavras devolvidas pelo WhisperX, no mesmo formato;
- resources: cpu_percent, ram_mb e elapsed_seconds, quando coletados.

Para refrões repetidos, mantenha uma planilha/CSV de auditoria paralela com section_id e occurrence_id. O avaliador usa pareamento sequencial e não consegue identificar semanticamente a ocorrência de duas sequências de palavras idênticas. Não interpretar automaticamente unmatched_predicted_words como ad-libs: classificar manualmente cada ocorrência.

Exemplo sintético de formato (não é dado de avaliação nem evidencia precisão):
{
  "tolerance_ms": 150,
  "reference": [{"word":"exemplo","start":1.0,"end":1.4}],
  "predicted": [{"word":"exemplo","start":1.1,"end":1.5}],
  "resources": {"cpu_percent": 0, "ram_mb": 0, "elapsed_seconds": 0}
}
