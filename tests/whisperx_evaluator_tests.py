#!/usr/bin/env python3
"""Deterministic tests for WhisperX evaluation score diagnostics and occurrence isolation."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools" / "whisperx-aligner"))
import evaluate_alignment as evaluator  # noqa: E402


def require(condition, message):
    if not condition:
        raise AssertionError(message)


def test_score_validation_and_distribution():
    predicted = evaluator.valid([
        {"word": "canta", "start": 0.1, "end": 0.4, "score": 0.91},
        {"word": "comigo", "start": 0.5, "end": 0.9, "score": 0.22},
        {"word": "Senhor", "start": 1.0, "end": 1.4},
    ], "predicted")
    require(predicted[0]["score"] == 0.91, "score acústico deve ser preservado")
    require(predicted[2]["score"] is None, "score ausente deve permanecer NÃO MEDIDO")
    summary = evaluator.summarize_scores([item["score"] for item in predicted], len(predicted))
    require(summary["available_count"] == 2, "contagem de scores disponíveis incorreta")
    require(summary["missing_count"] == 1, "score ausente não pode virar zero")
    require(summary["below_0_3_count"] == 1, "faixa baixa de score deve ser contada")
    require(summary["median"] == 0.565, "mediana de score incorreta")
    try:
        evaluator.valid([{"word": "erro", "start": 0, "end": 1, "score": 1.2}], "predicted")
    except ValueError:
        pass
    else:
        raise AssertionError("score acima de 1 deve ser rejeitado")


def test_occurrence_and_layer_isolation():
    reference = evaluator.valid([
        {"word": "gloria", "start": 1.0, "end": 1.3, "section_id": "chorus", "occurrence_id": "1", "layer": "lead"},
        {"word": "gloria", "start": 8.0, "end": 8.3, "section_id": "chorus", "occurrence_id": "2", "layer": "lead"},
        {"word": "gloria", "start": 1.1, "end": 1.4, "section_id": "chorus", "occurrence_id": "1", "layer": "backing"},
    ], "reference")
    predicted = evaluator.valid([
        {"word": "gloria", "start": 1.02, "end": 1.32, "score": 0.95, "section_id": "chorus", "occurrence_id": "1", "layer": "lead"},
        {"word": "gloria", "start": 8.02, "end": 8.32, "score": 0.88, "section_id": "chorus", "occurrence_id": "2", "layer": "lead"},
        {"word": "gloria", "start": 1.12, "end": 1.42, "score": 0.77, "section_id": "chorus", "occurrence_id": "1", "layer": "backing"},
    ], "predicted")
    pairs, groups = evaluator.grouped_pairs(reference, predicted)
    require(len(pairs) == 3, "refrões/camadas iguais devem parear somente dentro da identidade")
    require(len(groups) == 3, "ocorrências e camadas devem permanecer isoladas")


def main():
    test_score_validation_and_distribution()
    test_occurrence_and_layer_isolation()
    print("OK: scores CTC validados, ausências preservadas e ocorrências/camadas isoladas.")


if __name__ == "__main__":
    main()
