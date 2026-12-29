#!/usr/bin/env python3
"""Unit tests for the proactive CI checkpoint reporter."""
import importlib.util
import io
import unittest
import zipfile
import urllib.error
from email.message import Message
from unittest.mock import patch
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools" / "solution-scout" / "record_ci_checkpoint.py"
SPEC = importlib.util.spec_from_file_location("record_ci_checkpoint", SCRIPT)
SCOUT = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(SCOUT)


class SolutionScoutTests(unittest.TestCase):
    def test_fingerprint_is_stable_and_attempt_sensitive(self):
        failures = [{"job": "build", "step": "Compile"}]
        self.assertEqual(SCOUT.fingerprint(123, 1, "abc", failures),
                         SCOUT.fingerprint("123", 1, "abc", failures))
        self.assertNotEqual(SCOUT.fingerprint(123, 1, "abc", failures),
                            SCOUT.fingerprint(123, 2, "abc", failures))

    def test_redacts_tokens_passwords_bearer_and_signed_urls(self):
        raw = "token=ghp_abcdefghijklmnopqrstuvwxyz123456 password=hunter2 Bearer abc.def https://x.test/p?signature=secret"
        value = SCOUT.redact(raw)
        for secret in ("hunter2", "ghp_", "abc.def", "signature=secret"):
            self.assertNotIn(secret, value)

    def test_redacts_authorization_header_and_quoted_password(self):
        raw = "Authorization: Bearer abc.def\npassword: 'two words secret'"
        value = SCOUT.redact(raw)
        for secret in ("abc.def", "two words secret", "Bearer abc.def"):
            self.assertNotIn(secret, value)
        self.assertIn("[REDACTED]", value)

    def test_redacts_jwt_without_leaking_segments(self):
        raw = "session=eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0.signaturepayload123"
        value = SCOUT.redact(raw)
        self.assertNotIn("eyJhbGci", value)
        self.assertNotIn("signaturepayload123", value)

    def test_compiler_error_precedes_generic_timeout(self):
        kind, actions, confidence = SCOUT.classify_failure(
            ["Build started", "error CS1503: cannot convert", "operation timed out"],
            [{"job": "build", "step": "Compile"}])
        self.assertEqual(kind, "compilation_or_dependency")
        self.assertEqual(confidence, "high")
        self.assertTrue(actions)

    def test_log_extractor_prioritizes_actual_compiler_error(self):
        buffer = io.BytesIO()
        with zipfile.ZipFile(buffer, "w", zipfile.ZIP_DEFLATED) as archive:
            lines = ["Error: generic step output"] * 24
            lines += ["##[error] C:\\agent\\_work\\src\\Example.cs(275,21): error CS0173: Type of conditional expression cannot be determined"]
            lines += ["Test offline media service failed"]
            archive.writestr("job.txt", "\n".join(lines))
        extracted = SCOUT.extract_failure_lines(buffer.getvalue())
        self.assertTrue(extracted)
        self.assertIn("CS0173", extracted[0])
        kind, _, confidence = SCOUT.classify_failure(
            extracted, [{"job": "cloud-worker-tests", "step": "Test offline media service"}])
        self.assertEqual(kind, "compilation_or_dependency")
        self.assertEqual(confidence, "high")

    def test_log_extractor_reports_invalid_archive_instead_of_silent_empty(self):
        self.assertEqual(SCOUT.extract_failure_lines(b"not a zip"), ["log_archive_invalid"])

    def test_job_log_signed_redirect_does_not_forward_github_token(self):
        buffer = io.BytesIO()
        with zipfile.ZipFile(buffer, "w", zipfile.ZIP_DEFLATED) as archive:
            archive.writestr("job.txt", "##[error] error CS0173: conditional type mismatch")
        zip_bytes = buffer.getvalue()
        headers = Message()
        headers["Location"] = "https://signed-storage.example.test/log.zip"

        class FakeOpener:
            def open(self, request, timeout=30):
                self.api_request = request
                raise urllib.error.HTTPError(request.full_url, 302, "Found", headers, None)

        class FakeResponse:
            def __init__(self, payload):
                self.payload = payload
            def __enter__(self):
                return self
            def __exit__(self, *_):
                return False
            def read(self, _limit=-1):
                return self.payload

        fake_opener = FakeOpener()
        signed_requests = []
        def fake_urlopen(request, timeout=30):
            signed_requests.append(request)
            return FakeResponse(zip_bytes)

        client = SCOUT.GitHub("jabesguitar/Lyravoxen", "dummy-token")
        with patch.object(SCOUT.urllib.request, "build_opener", return_value=fake_opener):
            with patch.object(SCOUT.urllib.request, "urlopen", side_effect=fake_urlopen):
                extracted = client.logs(12345)
        self.assertIn("CS0173", extracted[0])
        self.assertIn("Authorization", fake_opener.api_request.headers)
        self.assertNotIn("Authorization", signed_requests[0].headers)

    def test_job_log_signed_url_401_is_distinguished_from_api_401(self):
        headers = Message()
        headers["Location"] = "https://signed-storage.example.test/log.zip"

        class FakeOpener:
            def open(self, request, timeout=30):
                raise urllib.error.HTTPError(request.full_url, 302, "Found", headers, None)

        def fake_urlopen(request, timeout=30):
            raise urllib.error.HTTPError(request.full_url, 401, "Unauthorized", Message(), None)

        client = SCOUT.GitHub("jabesguitar/Lyravoxen", "dummy-token")
        with patch.object(SCOUT.urllib.request, "build_opener", return_value=FakeOpener()):
            with patch.object(SCOUT.urllib.request, "urlopen", side_effect=fake_urlopen):
                self.assertEqual(client.logs(12345), ["log_signed_url_http_401"])
                kind, _, confidence = SCOUT.classify_failure(["log_signed_url_http_401"], [])
                self.assertEqual(kind, "diagnostic_collection_failure")
                self.assertEqual(confidence, "medium")

    def test_log_extractor_is_bounded(self):
        buffer = io.BytesIO()
        with zipfile.ZipFile(buffer, "w", zipfile.ZIP_DEFLATED) as archive:
            archive.writestr("job.txt", "\n".join("Error: line %d" % i for i in range(100)))
        self.assertLessEqual(len(SCOUT.extract_failure_lines(buffer.getvalue())), 40)

    def test_classifies_log_collection_permission_failure(self):
        kind, _, confidence = SCOUT.classify_failure(["log_fetch_http_403"], [])
        self.assertEqual(kind, "permission_or_authentication")
        self.assertEqual(confidence, "high")

    def test_classifies_unavailable_log_archive_as_diagnostic_collection_failure(self):
        kind, _, confidence = SCOUT.classify_failure(["log_archive_invalid"], [])
        self.assertEqual(kind, "diagnostic_collection_failure")
        self.assertEqual(confidence, "medium")

    def test_failure_signature_is_stable_across_runs(self):
        failures = [{"job": "build", "step": "Compile"}]
        lines = ["error CS1503: cannot convert"]
        first = SCOUT.failure_signature("compilation_or_dependency", failures, lines)
        second = SCOUT.failure_signature("compilation_or_dependency", failures, lines)
        self.assertEqual(first, second)
        self.assertEqual(len(first), 20)

    def test_classifies_compilation_regression_network_and_permission(self):
        self.assertEqual(SCOUT.classify_failure(["error CS1503"], [])[0], "compilation_or_dependency")
        self.assertEqual(SCOUT.classify_failure(["AssertionError: expected"], [])[0], "regression_test")
        self.assertEqual(SCOUT.classify_failure(["NU1301 unable to load service index"], [])[0],
                         "network_or_dependency_resolution")
        self.assertEqual(SCOUT.classify_failure(["Resource not accessible"], [])[0],
                         "permission_or_authentication")

    def test_report_records_artifacts_and_excludes_its_own_pending_job(self):
        run = {"id": 7, "run_number": 3958, "run_attempt": 1, "head_sha": "abc123",
               "head_branch": "feature/ai-sync-original-left", "html_url": "https://github.com/run/7",
               "status": "in_progress"}
        jobs = [
            {"id": 1, "name": "Sync Engine Ubuntu", "status": "completed", "conclusion": "success", "steps": []},
            {"id": 2, "name": "Build", "status": "completed", "conclusion": "success", "steps": []},
            {"id": 3, "name": "Problem-solver checkpoint and failure triage (Principal)",
             "status": "in_progress", "conclusion": None, "steps": []},
        ]
        artifacts = [{"id": 9, "name": "Principal x64", "size_in_bytes": 1000, "expired": False}]
        report = SCOUT.build_report(run, jobs, artifacts)
        self.assertEqual(report["upstream_validation_result"], "success")
        self.assertEqual(report["artifacts"][0]["id"], 9)
        self.assertFalse(report["problem_detected"])
        self.assertIn("not acoustic alignment", report["note"])

    def test_failure_report_has_fingerprint_and_actions(self):
        run = {"id": 8, "run_number": 3959, "run_attempt": 1, "head_sha": "def456",
               "head_branch": "feature/ai-sync-original-left", "status": "in_progress"}
        jobs = [{"id": 10, "name": "cloud-worker-tests", "status": "completed", "conclusion": "failure",
                 "steps": [{"name": "Python unit tests", "conclusion": "failure"}]}]
        report = SCOUT.build_report(run, jobs, [], {"10": ["AssertionError: expected true"]})
        self.assertTrue(report["problem_detected"])
        self.assertEqual(report["problem_class"], "regression_test")
        self.assertEqual(report["classification_confidence"], "medium")
        self.assertEqual(len(report["failure_fingerprint"]), 20)
        self.assertEqual(len(report["failure_signature"]), 20)
        self.assertTrue(report["next_actions"])

    def test_terminal_jobs_without_success_do_not_produce_green_checkpoint(self):
        for conclusion, expected in (
            ("success", "success"), ("skipped", "incomplete_validation"),
            ("neutral", "incomplete_validation"), (None, "incomplete_validation"),
            ("action_required", "failure"), ("startup_failure", "failure"),
            ("stale", "failure"), ("failure", "failure"), ("timed_out", "failure"),
            ("cancelled", "cancelled"),
        ):
            with self.subTest(conclusion=conclusion):
                jobs = [
                    {"id": 1, "name": "Sync", "status": "completed", "conclusion": "success"},
                    {"id": 2, "name": "Build", "status": "completed", "conclusion": conclusion},
                    {"id": 3, "name": "Problem-solver checkpoint", "status": "in_progress", "conclusion": None},
                ]
                report = SCOUT.build_report({"id": 7, "run_attempt": 1}, jobs, [])
                self.assertEqual(report["upstream_validation_result"], expected)
                self.assertEqual(report["problem_detected"], expected != "success")
                if expected == "incomplete_validation":
                    self.assertEqual(report["problem_class"], "validation_incomplete")
                    self.assertTrue(report["next_actions"])
        self.assertEqual(SCOUT.classify_upstream([]), "in_progress_at_report_time")
        self.assertEqual(SCOUT.classify_upstream([{"name": "Build", "status": "in_progress"}]),
                         "in_progress_at_report_time")

    def test_artifact_finalization_failure_is_not_compiler_or_generic_timeout(self):
        failure = [{"job": "build", "step": "Upload Windows build"}]
        lines = ["Attempt 4 of 5 failed", "##[error]Failed to FinalizeArtifact: Failed to make request after 5 attempts: Unexpected token '<', <!DOCTYPE"]
        kind, actions, confidence = SCOUT.classify_failure(lines + ["operation timed out"], failure)
        self.assertEqual(kind, "artifact_service_failure")
        self.assertEqual(confidence, "high")
        self.assertIn("same SHA", actions[0])
        self.assertEqual(SCOUT.classify_failure(lines + ["error CS1597"], failure)[0],
                         "compilation_or_dependency")

    def test_issue_marker_is_attempt_specific(self):
        self.assertNotEqual(SCOUT.marker(7, 1), SCOUT.marker(7, 2))
        self.assertIn("lyravoxen-ci-checkpoint:7:2", SCOUT.marker(7, 2))


if __name__ == "__main__":
    unittest.main(verbosity=2)
