#!/usr/bin/env python3
"""Deterministic tests for WhisperX evaluation score diagnostics and occurrence isolation."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools" / "whisperx-aligner"))
import evaluate_alignment as evaluator  # noqa: E402
import annotations_to_json as converter  # noqa: E402
import run_validation_batch as batch  # noqa: E402
import tempfile
import csv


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


def test_strict_temporal_order_validation():
    ordered = evaluator.valid([
        {"word": "santo", "start": 0.1, "end": 0.3, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
        {"word": "senhor", "start": 0.31, "end": 0.6, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
        {"word": "gloria", "start": 0.12, "end": 0.4, "section_id": "verse", "occurrence_id": "1", "layer": "backing"},
    ], "reference")
    evaluator.validate_temporal_order(ordered, "reference")
    backwards_start = evaluator.valid([
        {"word": "santo", "start": 0.4, "end": 0.6, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
        {"word": "senhor", "start": 0.2, "end": 0.3, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
    ], "reference")
    try:
        evaluator.validate_temporal_order(backwards_start, "reference")
    except ValueError as exc:
        require("non-monotonic timing" in str(exc), "erro temporal deve identificar ordem regressiva")
    else:
        raise AssertionError("início regressivo na mesma camada deve ser rejeitado")
    backwards_end = evaluator.valid([
        {"word": "santo", "start": 0.1, "end": 0.7, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
        {"word": "senhor", "start": 0.5, "end": 0.6, "section_id": "verse", "occurrence_id": "1", "layer": "lead"},
    ], "predicted")
    try:
        evaluator.validate_temporal_order(backwards_end, "predicted")
    except ValueError as exc:
        require("non-monotonic timing" in str(exc), "fim temporal regressivo deve ser rejeitado")
    else:
        raise AssertionError("fim regressivo na mesma camada deve ser rejeitado")


def test_phase_timing_validation():
    timings = batch.validate_timings({
        "imports_seconds": 1.23456,
        "audio_load_seconds": 0.25,
        "model_load_seconds": 4.0,
        "alignment_seconds": 7.5,
        "postprocess_seconds": 0.02,
        "worker_total_seconds": 13.1,
    }, "fixture")
    require(timings["imports_seconds"] == 1.235, "timing deve ser arredondado de forma determinística")
    require(timings["alignment_seconds"] == 7.5, "tempo de alinhamento deve ser preservado")
    require(batch.validate_timings({}, "fixture") == {
        "imports_seconds": None, "audio_load_seconds": None, "model_load_seconds": None,
        "alignment_seconds": None, "postprocess_seconds": None, "worker_total_seconds": None
    }, "fase não medida deve permanecer null")
    for invalid in (-0.1, float("nan"), float("inf"), "not-a-number"):
        try:
            batch.validate_timings({"alignment_seconds": invalid}, "fixture")
        except ValueError:
            pass
        else:
            raise AssertionError("timing inválido deve ser rejeitado")


def test_phase_timing_distribution_summary():
    results = [
        {"case_id": "song_a", "timings": {"alignment_seconds": 1.0, "worker_total_seconds": 2.0}},
        {"case_id": "song_a", "timings": {"alignment_seconds": 2.0, "worker_total_seconds": 3.0}},
        {"case_id": "song_a", "timings": {"alignment_seconds": 3.0, "worker_total_seconds": None}},
        {"case_id": "song_b", "timings": {"alignment_seconds": 4.0, "worker_total_seconds": 5.0}},
        {"case_id": "song_b", "timings": {"alignment_seconds": 5.0, "worker_total_seconds": 6.0}},
    ]
    summary = batch.summarize_batch_timings(results)
    overall = summary["overall"]["alignment_seconds"]
    require(overall["available_count"] == 5 and overall["missing_count"] == 0,
            "contagem global de tempos disponíveis incorreta")
    require(overall["median_seconds"] == 3.0, "mediana global incorreta")
    require(overall["p95_seconds"] == 4.8, "P95 global incorreto")
    require(overall["max_seconds"] == 5.0, "máximo global incorreto")
    song_a = summary["by_case"]["song_a"]["alignment_seconds"]
    require(song_a["median_seconds"] == 2.0 and song_a["p95_seconds"] == 2.9,
            "resumo por gravação incorreto")
    missing = summary["overall"]["worker_total_seconds"]
    require(missing["available_count"] == 4 and missing["missing_count"] == 1,
            "tempos ausentes devem ser contabilizados, não convertidos em zero")
    require(summary["by_case"]["song_a"]["worker_total_seconds"]["missing_count"] == 1,
            "ausência por caso deve permanecer explícita")
    empty = batch.summarize_timing_values([None, None])
    require(empty["available_count"] == 0 and empty["missing_count"] == 2,
            "fase nunca medida deve permanecer sem valores")


def test_empty_phase_timing_batch_summary():
    summary = batch.summarize_batch_timings([])
    require(summary["by_case"] == {}, "batch vazio não deve inventar gravações")
    require(set(summary["overall"]) == set(batch.TIMING_FIELDS),
            "todas as fases devem aparecer mesmo sem execuções")
    for field in batch.TIMING_FIELDS:
        item = summary["overall"][field]
        require(item["available_count"] == 0 and item["missing_count"] == 0,
                "batch vazio deve distinguir ausência de amostras")
        require(item["median_seconds"] is None and item["p95_seconds"] is None,
                "batch vazio não pode fabricar mediana/P95")


def test_csv_score_roundtrip():
    with tempfile.TemporaryDirectory() as directory:
        path = Path(directory) / "predicted.csv"
        with path.open("w", encoding="utf-8", newline="") as stream:
            writer = csv.DictWriter(stream, fieldnames=("word", "start", "end", "score", "section_id", "occurrence_id", "layer"))
            writer.writeheader()
            writer.writerow({"word": "louva", "start": 0.1, "end": 0.5, "score": 0.87,
                             "section_id": "verse", "occurrence_id": "1", "layer": "lead"})
        words = converter.read_words(path, "predicted")
        require(words[0]["score"] == 0.87, "conversor CSV/JSON deve preservar score acústico")
        require(words[0]["occurrence_id"] == "1", "conversor deve preservar identidade da ocorrência")



def test_converter_requires_identities_in_strict_mode():
    with tempfile.TemporaryDirectory() as directory:
        valid_path = Path(directory) / "valid.csv"
        valid_path.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            "Santo,0.1,0.4,verse,1,lead\n",
            encoding="utf-8"
        )
        words = converter.read_words(valid_path, "reference", require_identities=True)
        require(words[0]["section_id"] == "verse" and words[0]["occurrence_id"] == "1" and
                words[0]["layer"] == "lead",
                "conversor estrito deve preservar a identidade completa")

        missing_header_path = Path(directory) / "missing-header.csv"
        missing_header_path.write_text(
            "word,start,end\nSanto,0.1,0.4\n",
            encoding="utf-8"
        )
        try:
            converter.read_words(missing_header_path, "reference", require_identities=True)
        except ValueError as exc:
            require("missing required identity columns" in str(exc),
                    "erro deve apontar cabeçalho de identidade ausente")
        else:
            raise AssertionError("modo estrito deve rejeitar colunas de identidade ausentes")

        missing_value_path = Path(directory) / "missing-value.csv"
        missing_value_path.write_text(
            "word,start,end,section_id,occurrence_id,layer\n"
            "Santo,0.1,0.4,verse,1,\n",
            encoding="utf-8"
        )
        try:
            converter.read_words(missing_value_path, "predicted", require_identities=True)
        except ValueError as exc:
            require("missing required identity field layer" in str(exc),
                    "erro deve apontar campo de identidade vazio")
        else:
            raise AssertionError("modo estrito deve rejeitar valor de identidade vazio")


def main():
    test_score_validation_and_distribution()
    test_occurrence_and_layer_isolation()
    test_strict_temporal_order_validation()
    test_phase_timing_validation()
    test_phase_timing_distribution_summary()
    test_empty_phase_timing_batch_summary()
    test_csv_score_roundtrip()
    test_converter_requires_identities_in_strict_mode()
    print("OK: scores CTC validados, identidades estritas e ocorrências/camadas isoladas.")


if __name__ == "__main__":
    main()
