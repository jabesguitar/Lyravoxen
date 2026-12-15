#!/usr/bin/env python3
"""Deterministic tests for WhisperX evaluation score diagnostics and occurrence isolation."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools" / "whisperx-aligner"))
import evaluate_alignment as evaluator  # noqa: E402
import annotations_to_json as converter  # noqa: E402
import run_validation_batch as batch  # noqa: E402
import verify_model as model_verifier  # noqa: E402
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


def test_runtime_model_and_worker_fingerprints():
    with tempfile.TemporaryDirectory() as directory:
        root = Path(directory)
        model = root / "model"
        model.mkdir()
        (model / "config.json").write_text('{"model":"pt"}', encoding="utf-8")
        (model / "weights.bin").write_bytes(b"authorized-model-fixture")
        (model / "Vocab.json").write_text("vocab-fixture", encoding="utf-8")
        worker = root / "align.py"
        worker.write_text("worker-v1", encoding="utf-8")

        first_hash, first_count, first_bytes = model_verifier.directory_fingerprint(model)
        require(len(first_hash) == 64 and first_count == 3 and first_bytes > 0,
                "fingerprint de pesos deve registrar hash, contagem e bytes")
        worker_hash = model_verifier.file_sha256(worker)
        require(len(worker_hash) == 64, "worker deve ter SHA-256 próprio")

        (model / "weights.bin").write_bytes(b"tampered-model-fixture")
        second_hash, second_count, second_bytes = model_verifier.directory_fingerprint(model)
        require(second_hash != first_hash and second_count == first_count and second_bytes != first_bytes,
                "alteração de pesos deve mudar hash e bytes do diretório")

        worker.write_text("worker-v2", encoding="utf-8")
        require(model_verifier.file_sha256(worker) != worker_hash,
                "alteração do worker deve mudar SHA-256")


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




def test_predicted_csv_does_not_invent_layer_or_occurrence():
    with tempfile.TemporaryDirectory() as directory:
        path = Path(directory) / "predicted_words.csv"
        with path.open("w", encoding="utf-8", newline="") as stream:
            writer = csv.DictWriter(
                stream,
                fieldnames=("word", "start", "end", "score", "section_id", "occurrence_id", "layer")
            )
            writer.writeheader()
            # Mirror the batch export contract: identities are pending until annotated.
            writer.writerow({
                "word": "gloria", "start": 0.2, "end": 0.6, "score": 0.88,
                "section_id": "", "occurrence_id": "", "layer": ""
            })

        words = converter.read_words(path, "predicted")
        require(words[0]["word"] == "gloria", "palavra exportada deve ser preservada")
        require(words[0]["start"] == 0.2 and words[0]["end"] == 0.6,
                "timestamps exportados devem ser preservados")
        require(words[0]["score"] == 0.88, "score diagnóstico deve ser preservado")
        require("section_id" not in words[0] and "occurrence_id" not in words[0]
                and "layer" not in words[0],
                "identidades não anotadas devem permanecer ausentes, nunca assumir lead")

        reference = [{
            "word": "gloria", "start": 0.2, "end": 0.6,
            "section_id": "chorus", "occurrence_id": "chorus-1", "layer": "lead"
        }]
        payload = {"reference": reference, "predicted": words, "tolerance_ms": 150}
        input_path = Path(directory) / "evaluation.json"
        input_path.write_text(__import__("json").dumps(payload, ensure_ascii=False), encoding="utf-8")
        evaluator_cli = ROOT / "tools" / "whisperx-aligner" / "evaluate_alignment.py"
        import subprocess
        strict = subprocess.run(
            [sys.executable, str(evaluator_cli), str(input_path), "--require-identities"],
            capture_output=True, text=True, encoding="utf-8", check=False
        )
        require(strict.returncode == 2, "CLI estrito deve rejeitar identidade não anotada com exit code 2")
        require('"status": "invalid_input"' in strict.stderr,
                "CLI estrito deve classificar identidade pendente como invalid_input")
        require("predicted[0] is missing required identity fields" in strict.stderr,
                "CLI estrito deve identificar a palavra prevista que não possui identidade humana")

        annotated_prediction = dict(words[0], section_id="chorus", occurrence_id="chorus-1", layer="lead")
        payload["predicted"] = [annotated_prediction]
        input_path.write_text(__import__("json").dumps(payload, ensure_ascii=False), encoding="utf-8")
        annotated = subprocess.run(
            [sys.executable, str(evaluator_cli), str(input_path), "--require-identities"],
            capture_output=True, text=True, encoding="utf-8", check=False
        )
        require(annotated.returncode == 0, "CLI estrito deve aceitar predição com identidades revisadas")
        require('"status": "measured"' in annotated.stdout or '"status": "no_matches"' in annotated.stdout,
                "CLI estrito deve produzir relatório de avaliação para dados anotados")



def test_elan_eaf_import_requires_explicit_tier_and_converts_milliseconds():
    eaf = """<?xml version="1.0" encoding="UTF-8"?>
<ANNOTATION_DOCUMENT>
  <TIME_ORDER>
    <TIME_SLOT TIME_SLOT_ID="ts1" TIME_VALUE="1250"/>
    <TIME_SLOT TIME_SLOT_ID="ts2" TIME_VALUE="1680"/>
    <TIME_SLOT TIME_SLOT_ID="ts3" TIME_VALUE="2400"/>
    <TIME_SLOT TIME_SLOT_ID="ts4" TIME_VALUE="2780"/>
  </TIME_ORDER>
  <TIER TIER_ID="lead">
    <ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="a1" TIME_SLOT_REF1="ts1" TIME_SLOT_REF2="ts2"><ANNOTATION_VALUE>Glória</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION>
    <ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="a2" TIME_SLOT_REF1="ts3" TIME_SLOT_REF2="ts4"><ANNOTATION_VALUE>ao Senhor</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION>
  </TIER>
  <TIER TIER_ID="backing">
    <ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="b1" TIME_SLOT_REF1="ts1" TIME_SLOT_REF2="ts2"><ANNOTATION_VALUE>Glória</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION>
  </TIER>
</ANNOTATION_DOCUMENT>
"""
    with tempfile.TemporaryDirectory() as directory:
        path = Path(directory) / "annotator_a.eaf"
        path.write_text(eaf, encoding="utf-8")
        try:
            converter.read_words(path, "reference")
        except ValueError as exc:
            require("select exactly one word tier" in str(exc),
                    "EAF com vários tiers deve exigir seleção explícita")
        else:
            raise AssertionError("EAF com vários tiers não pode ser misturado automaticamente")

        words = converter.read_words(path, "reference", tier="lead")
        require(len(words) == 2, "somente palavras do tier escolhido devem ser importadas")
        require(words[0]["word"] == "Glória", "texto do EAF deve ser preservado")
        require(words[0]["start"] == 1.25 and words[0]["end"] == 1.68,
                "TIME_VALUE em milissegundos deve ser convertido para segundos")
        require(words[1]["start"] == 2.4 and words[1]["end"] == 2.78,
                "segundo intervalo EAF deve ser convertido corretamente")
        require("section_id" not in words[0] and "occurrence_id" not in words[0]
                and "layer" not in words[0],
                "tier EAF não pode ser convertido automaticamente em identidade musical")
        try:
            converter.read_words(path, "reference", tier="missing")
        except ValueError:
            pass
        else:
            raise AssertionError("tier inexistente deve ser rejeitado")


def test_elan_eaf_rejects_unresolved_time_and_entity_declarations():
    with tempfile.TemporaryDirectory() as directory:
        root = Path(directory)
        unresolved = root / "unresolved.eaf"
        unresolved.write_text("""<ANNOTATION_DOCUMENT>
<TIME_ORDER><TIME_SLOT TIME_SLOT_ID="ts1"/><TIME_SLOT TIME_SLOT_ID="ts2" TIME_VALUE="1000"/></TIME_ORDER>
<TIER TIER_ID="words"><ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="a1" TIME_SLOT_REF1="ts1" TIME_SLOT_REF2="ts2"><ANNOTATION_VALUE>canta</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION></TIER>
</ANNOTATION_DOCUMENT>""", encoding="utf-8")
        try:
            converter.read_words(unresolved, "reference", tier="words")
        except ValueError as exc:
            require("unresolved time slot" in str(exc), "slot sem tempo deve bloquear importação")
        else:
            raise AssertionError("slot sem TIME_VALUE não pode gerar timestamp")

        hostile = root / "hostile.eaf"
        hostile.write_text("""<!DOCTYPE ANNOTATION_DOCUMENT [<!ENTITY x "canta">]>
<ANNOTATION_DOCUMENT><TIME_ORDER><TIME_SLOT TIME_SLOT_ID="ts1" TIME_VALUE="0"/><TIME_SLOT TIME_SLOT_ID="ts2" TIME_VALUE="500"/></TIME_ORDER>
<TIER TIER_ID="words"><ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="a1" TIME_SLOT_REF1="ts1" TIME_SLOT_REF2="ts2"><ANNOTATION_VALUE>&x;</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION></TIER>
</ANNOTATION_DOCUMENT>""", encoding="utf-8")
        try:
            converter.read_words(hostile, "reference", tier="words")
        except ValueError as exc:
            require("DTD/entity declarations" in str(exc), "DTD/entity deve ser rejeitado explicitamente")
        else:
            raise AssertionError("EAF com DTD/entity não pode ser processado")

        # XML encoding autodetection must not bypass the declaration guard.
        hostile_text = hostile.read_text(encoding="utf-8")
        for encoding in ("utf-16", "utf-16-le", "utf-16-be"):
            hostile_encoded = root / f"hostile-{encoding}.eaf"
            hostile_encoded.write_bytes(hostile_text.encode(encoding))
            try:
                converter.read_words(hostile_encoded, "reference", tier="words")
            except ValueError as exc:
                require("DTD/entity declarations" in str(exc),
                        f"DTD/entity deve ser rejeitado em EAF {encoding}")
            else:
                raise AssertionError(f"EAF {encoding} com DTD/entity não pode ser processado")

        # Valid UTF-16 documents without declarations must remain importable.
        valid_text = """<?xml version="1.0" encoding="UTF-16"?>
<ANNOTATION_DOCUMENT>
<TIME_ORDER><TIME_SLOT TIME_SLOT_ID="s1" TIME_VALUE="0"/><TIME_SLOT TIME_SLOT_ID="s2" TIME_VALUE="500"/></TIME_ORDER>
<TIER TIER_ID="words"><ANNOTATION><ALIGNABLE_ANNOTATION ANNOTATION_ID="a1" TIME_SLOT_REF1="s1" TIME_SLOT_REF2="s2"><ANNOTATION_VALUE>Glória</ANNOTATION_VALUE></ALIGNABLE_ANNOTATION></ANNOTATION></TIER>
</ANNOTATION_DOCUMENT>"""
        for encoding in ("utf-16", "utf-16-le", "utf-16-be"):
            valid_encoded = root / f"valid-{encoding}.eaf"
            valid_encoded.write_bytes(valid_text.encode(encoding))
            imported = converter.read_words(valid_encoded, "reference", tier="words")
            require(len(imported) == 1 and imported[0]["word"] == "Glória",
                    f"EAF válido {encoding} deve continuar importável")


def test_punctuation_cannot_match_or_displace_lexical_words():
    def words(tokens):
        return [{"word": token, "start": i, "end": i + 0.25,
                 "section_id": "chorus", "occurrence_id": "c1", "layer": "lead"}
                for i, token in enumerate(tokens)]

    for left, right, expected in [
        (["…"], ["!"], []),
        (["Glória!", "—"], ["?", "gloria"], [(0, 1)]),
        (["Santo", "…", "santo"], ["santo", "!", "SANTO"], [(0, 0), (2, 2)]),
    ]:
        ref, pred = words(left), words(right)
        pairs, groups = evaluator.grouped_pairs(evaluator.valid(ref, "reference"),
                                                evaluator.valid(pred, "predicted"))
        require(pairs == expected, f"incorrect evaluation matches: {pairs}")
        require(groups[0]["omitted_reference_words"] == len(left) - len(expected),
                "preserve unmatched rows without crediting punctuation as a word")
        require(batch.lcs_pairs(ref, pred) == expected, "repeatability must use lexical matches")
        comparison = batch.compare_repeated_runs(ref, pred)
        require(comparison["matched_words"] == len(expected), "invalid repetition count")
        require(not comparison["stable_word_sequence"], "unmatched tokens cannot prove stability")


def test_repeatability_flags_unequal_repetitions_without_changing_jitter():
    baseline = [{"word": word, "start": i, "end": i + 0.2}
                for i, word in enumerate(("Luz!", "luz", "vem"))]
    for candidate, median in ((baseline[1:], 500), (baseline[::2], 0)):
        for left, right in ((baseline, candidate), (candidate, baseline)):
            comparison = batch.compare_repeated_runs(left, right)
            require(comparison["ambiguous_repetition"], "a missing repetition needs review")
            require(comparison["midpoint_jitter"]["median_ms"] == median,
                    "flag ambiguity without selecting a better timing")
    same = [dict(row, word=row["word"].lower().strip("!")) for row in baseline]
    require(not batch.compare_repeated_runs(baseline, same)["ambiguous_repetition"],
            "same normalized multiplicities are not an omitted repetition")
    unique = baseline[1:]
    require(not batch.compare_repeated_runs(unique, unique[:1])["ambiguous_repetition"],
            "dropping a unique word does not create a repeated word")
    punctuation = [{"word": "!"}, {"word": "luz"}, {"word": "?"}, {"word": "Luz!"}]
    require(batch.lcs_pairs(punctuation, punctuation) == [(1, 1), (3, 3)],
            "identical sequences must skip punctuation and preserve both indices")


def test_pairing_ambiguity_and_work_limit():
    from itertools import combinations, product

    # Enumerate all distinct index pairings, including ties with equal word counts.
    sequences = [seq for n in range(4) for seq in product(("luz", "vem", "!"), repeat=n)]
    for a, b in product(sequences, repeat=2):
        left = [{"word": w, "start": i, "end": i + .2} for i, w in enumerate(a)]
        right = [{"word": w, "start": i, "end": i + .2} for i, w in enumerate(b)]
        pairs = batch.lcs_pairs(left, right)
        require(pairs == evaluator.lcs_pairs(evaluator.valid(left, "a"), evaluator.valid(right, "b")),
                f"changed lexical tie-break for {a}, {b}")
        candidates = sum(
            all(a[i] != "!" and a[i] == b[j] for i, j in zip(ix, iy))
            for ix in combinations(range(len(a)), len(pairs))
            for iy in combinations(range(len(b)), len(pairs))
        )
        result = batch.compare_repeated_runs(left, right)
        require(result["ambiguous_pairing"] == (candidates > 1), f"wrong ambiguity for {a}, {b}")

    long_run = [{"word": "luz"}] * 1500
    require(len(batch.lcs_pairs(long_run, long_run)) == 1500, "linear path must remain available")
    try:
        batch.lcs_pairs(long_run, long_run[:-1])
    except ValueError as exc:
        require("LCS cell limit" in str(exc), "expected explicit comparison limit")
    else:
        raise AssertionError("unbounded comparison accepted")


def test_explicit_paired_events_for_principal():
    import wave
    import hashlib
    import json

    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        vocal, instrumental = root / "vocal.wav", root / "instrumental.wav"
        for path, byte in ((vocal, b"\x01\x00"), (instrumental, b"\x02\x00")):
            with wave.open(str(path), "wb") as audio:
                audio.setparams((1, 2, 8000, 0, "NONE", "not compressed"))
                audio.writeframes(byte * 40000)
        source = root / "pairs.csv"
        output = root / "a.json"
        header = ",".join(converter.PAIR_FIELDS) + "\n"
        rows = ["v1,i1,0,0.1,verse,occ1", "v2,i2,1,1.1,verse,occ1",
                "v3,i3,2,2.1,chorus,occ2", "v4,i4,3,3.1,chorus,occ2"]
        metadata = dict(recordingId="r1", songIdentity="song1", arrangementIdentity="arr1",
                        annotatorId="human-a", annotationRevision="rev1", isAdjudicated=False)
        source.write_text(header + "\n".join(rows), encoding="utf-8")
        result = converter.export_paired_events(source, vocal, instrumental, metadata, output)
        data = json.loads(output.read_text(encoding="utf-8"))
        require(data["schemaVersion"] == 1 and data["isAdjudicated"] is False and
                data["vocalAudioSha256"] == hashlib.sha256(vocal.read_bytes()).hexdigest() and
                data["instrumentalAudioSha256"] == hashlib.sha256(instrumental.read_bytes()).hexdigest() and
                data["eventPairs"][0]["sourceTimeSeconds"] == 0 and
                data["eventPairs"][3]["occurrenceId"] == "occ2" and
                result["sha256"] == hashlib.sha256(output.read_bytes()).hexdigest(),
                "paired JSON must preserve explicit times, identities and actual file hashes")
        original = output.read_bytes()
        try:
            converter.export_paired_events(source, vocal, instrumental, metadata, output)
        except FileExistsError:
            pass
        else:
            raise AssertionError("an existing annotation must never be overwritten")
        require(output.read_bytes() == original, "preserve original annotation")
        invalid = [
            rows[:2],
            rows[:3],
            [rows[0], rows[1], "v3,i3,2,0.2,chorus,occ2", rows[3]],
            [rows[0], rows[1], "v3,i3,2,6,chorus,occ2", rows[3]],
            [rows[0], rows[1], "v3,i3,NaN,2.1,chorus,occ2", rows[3]],
            [rows[0], rows[1], "v1,i3,2,2.1,chorus,occ2", rows[3]],
            [rows[0], rows[1], "v3,i3,2,2.1,chorus,occ1", rows[3]],
            [rows[0], rows[1], rows[2], rows[3], "v5,i5,4,4.1,verse,occ1"],
            [rows[0], rows[1], "v3,i3,2,,chorus,occ2", rows[3]],
        ]
        for index, bad in enumerate(invalid):
            source.write_text(header + "\n".join(bad), encoding="utf-8")
            rejected = root / f"bad-{index}.json"
            try:
                converter.export_paired_events(source, vocal, instrumental, metadata, rejected)
            except ValueError:
                pass
            else:
                raise AssertionError(f"invalid paired annotation {index} accepted")
            require(not rejected.exists(), "invalid input cannot publish an annotation")


def test_worker_rejects_invalid_word_evidence():
    import json
    import os
    import subprocess

    worker = ROOT / "tools" / "whisperx-aligner" / "align.py"
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        (root / "torch.py").write_text(
            "def set_num_threads(n): pass\ndef set_num_interop_threads(n): pass\n")
        (root / "whisperx.py").write_text(
            "import json, os\n"
            "def load_audio(path): return range(16000)\n"
            "def load_align_model(**kwargs): return None, {}\n"
            "def align(*args, **kwargs): return {'word_segments': json.loads(os.environ['ROWS'])}\n")
        request = json.dumps({"protocolVersion": 1, "audioPath": str(root / "torch.py"),
                              "modelDirectory": tmp, "lyricsText": "eu canto", "languageCode": "pt"})
        first = {"word": "eu", "start": .3, "end": .5}
        second = {"word": "canto", "start": .5, "end": 1, "score": .9}
        for change in ({}, {"start": .2}, {"end": 1.2}, {"start": -.1}, {"end": .5},
                       {"score": float("nan")}, {"start": float("inf")}, {"score": 1.1},
                       {"word": None}, {"start": False}, {"score": "unknown"},
                       {"score": True}, {"start": 1.01, "end": 1.02}):
            rows = [first, {"word": "..."}, {**second, **change}]
            result = subprocess.run(
                [sys.executable, "-S", str(worker)], input=request, text=True,
                capture_output=True, timeout=10,
                env=dict(os.environ, PYTHONPATH=tmp, ROWS=json.dumps(rows)))
            response = json.loads(result.stdout)
            if change:
                try:
                    batch.validate_worker_response(dict(valid_response, words=[first, rows[-1]]), "pt", 1)
                except ValueError:
                    pass
                else:
                    raise AssertionError(f"batch accepted invalid evidence {change}")
                require(result.returncode == 2 and response["status"] == "error"
                        and "words" not in response, f"accepted invalid evidence {change}")
            else:
                valid_response = response
                batch.validate_worker_response(valid_response, "pt", 1)
                require(result.returncode == 0 and response["words"] == [first, second],
                        "preserve valid words and skip untimed tokens")


def main():
    test_worker_rejects_invalid_word_evidence()
    test_pairing_ambiguity_and_work_limit()
    test_explicit_paired_events_for_principal()
    test_repeatability_flags_unequal_repetitions_without_changing_jitter()
    test_punctuation_cannot_match_or_displace_lexical_words()
    test_score_validation_and_distribution()
    test_occurrence_and_layer_isolation()
    test_phase_timing_validation()
    test_phase_timing_distribution_summary()
    test_empty_phase_timing_batch_summary()
    test_runtime_model_and_worker_fingerprints()
    test_csv_score_roundtrip()
    test_elan_eaf_import_requires_explicit_tier_and_converts_milliseconds()
    test_elan_eaf_rejects_unresolved_time_and_entity_declarations()
    test_predicted_csv_does_not_invent_layer_or_occurrence()
    print("OK: scores CTC validados, ausências preservadas e ocorrências/camadas isoladas.")


if __name__ == "__main__":
    main()
