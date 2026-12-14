#!/usr/bin/env python3
"""Principal CI checkpoint and bounded failure triage. Never modifies application code."""
import argparse, hashlib, io, json, os, re, sys, urllib.error, urllib.parse, urllib.request, zipfile
from pathlib import Path

API = "https://api.github.com"
CODE = re.compile(r"\b(?:CS\d{4}|MSB\d{4}|NU\d{4}|NETSDK\d{4}|TS\d{4})\b", re.I)
ERROR_PRIORITY = re.compile(r"(?i)(?:##\[error\]|\b(?:CS\d{4}|MSB\d{4}|NETSDK\d{4}|NU\d{4})\b|\b(?:Traceback|Exception|AssertionError)\b)")
MAX_LOG_LINES = 40

MAX_LOG_ARCHIVE_BYTES = 25 * 1024 * 1024


class NoRedirectHandler(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


class SignedLogUrlError(Exception):
    pass

SECRET = re.compile(r"""(?i)\b(token|password|secret|api[_-]?key|authorization)(\s*[:=]\s*)(?:"[^"]*"|'[^']*'|[^\s,;]+)""")
AUTH_HEADER = re.compile(r"(?im)(\bauthorization\s*[:=]\s*)(?:bearer\s+|basic\s+)?[^\r\n]+")
BEARER = re.compile(r"(?i)\bBearer\s+\S+")
GH_TOKEN = re.compile(r"\b(?:gh[pousr]_[A-Za-z0-9_]{20,}|github_pat_[A-Za-z0-9_]{20,})\b")
JWT = re.compile(r"\b[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\b")


def redact(value):
    value = AUTH_HEADER.sub(r"\1[REDACTED]", str(value))
    value = BEARER.sub("Bearer [REDACTED]", value)
    value = SECRET.sub(r"\1\2[REDACTED]", value)
    value = GH_TOKEN.sub("[REDACTED_GITHUB_TOKEN]", value)
    value = JWT.sub("[REDACTED_JWT]", value)
    value = re.sub(r"(https?://[^\s?#]+)\?[^\s#]+", r"\1?[REDACTED_QUERY]", value)
    return value.replace("\x00", "")[:1000]

def extract_failure_lines(raw, limit=MAX_LOG_LINES):
    """Extract bounded, redacted diagnostics; prioritize concrete compiler/runtime errors."""
    try:
        with zipfile.ZipFile(io.BytesIO(raw)) as archive:
            priority, ordinary = [], []
            for name in sorted(archive.namelist()):
                if not name.casefold().endswith(".txt"):
                    continue
                try:
                    content = archive.read(name).decode("utf-8", "replace")
                except (OSError, KeyError, RuntimeError):
                    continue
                for line in content.splitlines():
                    lowered = line.casefold()
                    if not any(key in lowered for key in
                               ("error", "failed", "exception", "timeout", "denied", "assert", "oom")):
                        continue
                    value = redact(line.strip())
                    if not value:
                        continue
                    target = priority if ERROR_PRIORITY.search(value) else ordinary
                    if value not in target:
                        target.append(value)
            return (priority + ordinary)[:max(1, min(int(limit), 100))]
    except (zipfile.BadZipFile, OSError, ValueError):
        return ["log_archive_invalid"]



def fingerprint(run_id, attempt, sha, failures):
    identity = {"run_id": str(run_id), "attempt": int(attempt), "sha": str(sha),
                "failures": sorted((x["job"], x["step"]) for x in failures)}
    raw = json.dumps(identity, sort_keys=True, separators=(",", ":")).encode("utf-8")
    return hashlib.sha256(raw).hexdigest()[:20]


def classify_failure(lines, failures):
    text = "\n".join(lines).casefold()
    steps = " ".join(x["step"] for x in failures).casefold()
    # Specific compiler/package codes outrank generic timeout text later in the log.
    if re.search(r"\b(?:CS\d{4}|MSB\d{4}|NETSDK\d{4})\b", text, re.I):
        return "compilation_or_dependency", ["Inspect the first compiler/package error and source line; ignore cascades and verify TFM/references."], "high"
    if re.search(r"\bNU\d{4}\b", text, re.I):
        return "network_or_dependency_resolution", ["Identify the failing package feed and distinguish DNS, TLS, rate-limit and package errors; preserve pinned hashes."], "high"

    if "log_fetch_http_401" in text or "log_fetch_http_403" in text:
        return "permission_or_authentication", ["Verify Actions log read permission and GitHub App/token scope; never bypass branch protection."], "high"
    if "log_fetch_http_429" in text:
        return "network_or_dependency_resolution", ["Respect GitHub API rate limits and retry only after the documented reset window."], "high"
    if "log_signed_url_http_" in text:
        return "diagnostic_collection_failure", ["The signed Actions log download URL failed after GitHub redirected; do not forward the GitHub token. Re-fetch the job log through the API and inspect the redirect expiry/status."], "medium"
    if "log_archive_invalid" in text or "log_fetch_error_" in text or "log_fetch_http_404" in text:
        return "diagnostic_collection_failure", ["The Actions log could not be collected; inspect the job's step summary and preserve the original run before classifying the application failure."], "medium"

    # A successful compiler followed by an artifact service failure is not a build
    # regression. Require evidence from the failed upload step; don't infer from
    # a generic HTML response in unrelated application/network tests.
    upload_step = any("upload" in x.get("step", "").casefold() for x in failures)
    if upload_step and "failed to finalizeartifact" in text:
        return "artifact_upload_failure", ["Inspect GitHub artifact service status and the artifact upload log; preserve the SHA. If confirmed transient, retry only failed jobs at most once; never change product code just to retry."], "high"

    rules = [
        ("permission_or_authentication", ("permission denied", "403 forbidden", "resource not accessible", "401 unauthorized"),
         ["Verify GitHub App installation and repository/token permissions; never bypass branch protection."], "high"),
        ("resource_exhaustion", ("out of memory", "oomkilled", "no space left"),
         ["Inspect process/RSS/disk peaks; prefer bounded streaming without lowering validation thresholds."], "high"),
        ("network_or_dependency_resolution", ("could not resolve host", "nu1301", "connection reset", "connection refused", "unable to load the service index"),
         ["Identify the failing host/feed and distinguish DNS, TLS, rate-limit and package errors; preserve pinned hashes."], "high"),
        ("compilation_or_dependency", ("error cs", "msbuild error", "compilation failed"),
         ["Inspect the first compiler/package error and source line; ignore cascades and verify TFM/references."], "high"),
        ("timeout_or_cancellation", ("timed out", "timeout", "operation cancelled", "operation canceled"),
         ["Separate setup/network from test time, reproduce the step and inspect cooperative cancellation."], "medium"),
        ("regression_test", ("assertionerror", "assert failed", "expected:", "failed test"),
         ["Reproduce the first failing test on the same OS/runtime and fix root cause; do not weaken assertions."], "medium"),
    ]
    for name, needles, actions, confidence in rules:
        if any(x in text for x in needles):
            return name, actions, confidence
    if upload_step:
        return "artifact_upload_failure", ["Read the failed upload step; distinguish service, storage quota, permission and missing output before retrying. Do not infer a compiler regression."], "medium"
    if CODE.search(text) or any(re.match(r"^(?:build|compile|restore)(?:\s|$)", x.get("step", "").casefold()) for x in failures):
        return "compilation_or_dependency", ["Inspect the first compiler/package error; verify TFM, project references and package versions."], "medium"
    if "test" in steps:
        return "regression_test", ["Reproduce the failing test and fix its production root cause without weakening assertions."], "medium"
    return "unclassified_failure", ["Read the full failed job log and reproduce the exact step; classify code, runner, network, permission, dependency or test data."], "low"


def build_report(run, jobs, artifacts, diagnostics=None, related=None):
    diagnostics = diagnostics or {}
    summaries, failures, all_lines = [], [], []
    for job in jobs:
        failed = [{"job": job.get("name", ""), "step": s.get("name", ""), "conclusion": s.get("conclusion")}
                  for s in (job.get("steps") or []) if s.get("conclusion") in ("failure", "cancelled", "timed_out")]
        failures.extend(failed)
        lines = [redact(x) for x in diagnostics.get(str(job.get("id")), [])[:MAX_LOG_LINES]]
        all_lines.extend(lines)
        summaries.append({"id": job.get("id"), "name": job.get("name"), "status": job.get("status"),
                          "conclusion": job.get("conclusion"), "failed_steps": failed, "diagnostic_lines": lines})
    bad = [x for x in summaries if x["conclusion"] in ("failure", "cancelled", "timed_out")]
    problem_class, actions, confidence = classify_failure(all_lines, failures) if bad else ("none", [], "none")
    upstream = [x for x in summaries if not (x.get("name") or "").casefold().startswith("problem-solver checkpoint")]
    conclusions = [x.get("conclusion") for x in upstream]
    if any(x in ("failure", "timed_out") for x in conclusions):
        upstream_result = "failure"
    elif "cancelled" in conclusions:
        upstream_result = "cancelled"
    elif upstream and all(x.get("status") == "completed" for x in upstream):
        # Skipped, neutral, action_required or missing conclusions are not
        # evidence that all upstream validations ran successfully.
        upstream_result = "success" if all(x == "success" for x in conclusions) else "incomplete_validation"
    else:
        upstream_result = "in_progress_at_report_time"
    attempt = int(run.get("run_attempt") or 1)
    sha = str(run.get("head_sha") or "")
    return {
        "schema_version": 1, "run_id": run.get("id"), "run_number": run.get("run_number"),
        "run_attempt": attempt, "workflow": run.get("name"), "event": run.get("event"),
        "branch": run.get("head_branch"), "head_sha": sha, "run_url": run.get("html_url"),
        "workflow_status_at_report_time": run.get("status"), "workflow_conclusion_at_report_time": run.get("conclusion"),
        "upstream_validation_result": upstream_result,
        "failure_fingerprint": fingerprint(run.get("id"), attempt, sha, failures),
        "failure_signature": failure_signature(problem_class, failures, all_lines) if bad else None,
        "classification_confidence": confidence,
        "problem_detected": bool(bad), "problem_class": problem_class, "failed_steps": failures,
        "next_actions": actions, "jobs": summaries,
        "artifacts": [{"id": a.get("id"), "name": a.get("name"), "size_in_bytes": a.get("size_in_bytes"),
                       "expired": a.get("expired"), "created_at": a.get("created_at")} for a in artifacts],
        "related_public_issues": related or [],
        "note": "CI checkpoint only; not acoustic alignment, calibration, physical hardware or Holyrics acceptance."
    }


class GitHub:
    def __init__(self, repo, token, api_url=API):
        self.repo, self.token, self.api_url = repo, token, api_url.rstrip("/")
    def request(self, method, path, payload=None, max_bytes=8 * 1024 * 1024):
        url = path if path.startswith("https://") else self.api_url + path
        headers = {"Accept": "application/vnd.github+json", "Authorization": "Bearer " + self.token,
                   "X-GitHub-Api-Version": "2022-11-28", "User-Agent": "Lyravoxen-Problem-Solver/1.0"}
        data = None if payload is None else json.dumps(payload).encode("utf-8")
        if payload is not None: headers["Content-Type"] = "application/json"
        request = urllib.request.Request(url, data=data, headers=headers, method=method)
        with urllib.request.urlopen(request, timeout=30) as response:
            raw = response.read(max_bytes + 1)
            if len(raw) > max_bytes: raise ValueError("GitHub response exceeds size cap")
            return raw
    def get(self, path): return json.loads(self.request("GET", path).decode("utf-8"))
    def post(self, path, payload):
        raw = self.request("POST", path, payload)
        return json.loads(raw.decode("utf-8")) if raw else {}
    def request_job_log_archive(self, job_id):
        url = f"{self.api_url}/repos/{self.repo}/actions/jobs/{job_id}/logs"
        headers = {
            "Accept": "application/vnd.github+json",
            "Authorization": "Bearer " + self.token,
            "X-GitHub-Api-Version": "2022-11-28",
            "User-Agent": "Lyravoxen-Problem-Solver/1.0",
        }
        request = urllib.request.Request(url, headers=headers, method="GET")
        opener = urllib.request.build_opener(NoRedirectHandler)
        try:
            with opener.open(request, timeout=30) as response:
                raw = response.read(MAX_LOG_ARCHIVE_BYTES + 1)
        except urllib.error.HTTPError as exc:
            if exc.code not in (301, 302, 303, 307, 308):
                raise
            location = exc.headers.get("Location") if exc.headers else None
            parsed = urllib.parse.urlparse(location or "")
            if parsed.scheme != "https" or not parsed.netloc:
                raise ValueError("log_redirect_invalid")
            signed_request = urllib.request.Request(
                location,
                headers={"Accept": "application/zip", "User-Agent": "Lyravoxen-Problem-Solver/1.0"},
                method="GET",
            )
            try:
                with urllib.request.urlopen(signed_request, timeout=30) as response:
                    raw = response.read(MAX_LOG_ARCHIVE_BYTES + 1)
            except urllib.error.HTTPError as signed_exc:
                raise SignedLogUrlError(f"log_signed_url_http_{signed_exc.code}") from signed_exc
        if len(raw) > MAX_LOG_ARCHIVE_BYTES:
            raise ValueError("log_archive_exceeds_size_cap")
        return raw

    def logs(self, job_id):
        try:
            return extract_failure_lines(self.request_job_log_archive(job_id))
        except SignedLogUrlError as exc:
            return [str(exc)]
        except urllib.error.HTTPError as exc:
            return [f"log_fetch_http_{exc.code}"]
        except Exception as exc:
            return [f"log_fetch_error_{type(exc).__name__}"]

    def search_issues(self, lines):
        codes = sorted(set(x.upper() for line in lines for x in CODE.findall(line)))
        matches = []
        for code in codes[:2]:
            query = urllib.parse.urlencode({"q": f'"{code}" is:issue repo:{self.repo}', "per_page": 3})
            try:
                for item in self.get("/search/issues?" + query).get("items", [])[:3]:
                    matches.append({"error_code": code, "title": redact(item.get("title", ""))[:240], "url": item.get("html_url")})
            except Exception: pass
        return matches[:6]


def failure_signature(problem_class, failures, lines):
    """Stable across run IDs/attempts so recurring root failures can be recognized."""
    codes = sorted(set(code.upper() for line in lines for code in CODE.findall(line)))
    # Keep deterministic assertion messages distinct even when they fail in
    # the same CI step. Exclude generic exit codes, timestamps and stack frames.
    messages = set()
    for line in lines:
        clean = re.sub(r"\x1b\[[0-9;]*m", "", line).strip()
        match = re.search(r"(?:AssertionError:\s*|(?:^|\s)FAIL:\s*|System\.Exception:\s*Falha:\s*)(.+)$", clean, re.I)
        if match:
            messages.add(redact(match.group(1)).strip().casefold()[:400])
    identity = {
        "problem_class": problem_class,
        "codes": codes,
        "failures": sorted((x.get("job", ""), x.get("step", "")) for x in failures),
    }
    if messages:
        identity["assertions"] = sorted(messages)[:10]
    raw = json.dumps(identity, sort_keys=True, separators=(",", ":")).encode("utf-8")
    return hashlib.sha256(raw).hexdigest()[:20]


def marker(run_id, attempt):
    return f"<!-- lyravoxen-ci-checkpoint:{run_id}:{attempt} -->"


def render_comment(report):
    lines = ["## Checkpoint automático — Windows build Principal", "",
        f"- Build: #{report['run_number']} (attempt {report['run_attempt']})",
        f"- Branch: {report['branch']}", f"- SHA: {report['head_sha']}", f"- Run: {report['run_url']}",
        f"- Resultado dos jobs anteriores ao checkpoint: {report['upstream_validation_result']}", "", "### Jobs"]
    for job in report["jobs"]:
        suffix = ", falha: " + ", ".join(x["step"] for x in job["failed_steps"]) if job["failed_steps"] else ""
        lines.append(f"- {job['name']} — {job['conclusion'] or job['status']}{suffix}")
    lines.extend(["", "### Artefatos"])
    for item in report["artifacts"]:
        lines.append(f"- {item['name']} id {item['id']}, {item['size_in_bytes'] or 0:,} bytes, expired={item['expired']}")
    if not report["artifacts"]: lines.append("- Nenhum artefato disponível no momento do checkpoint.")
    if report["problem_detected"]:
        lines.extend(["", "### Solucionador de problemas", f"- Classe: {report['problem_class']}",
                      f"- Confiança da classificação: {report['classification_confidence']}",
                      f"- Fingerprint desta execução: {report['failure_fingerprint']}",
                      f"- Assinatura estável da falha: {report['failure_signature']}"])
        for item in report["failed_steps"]: lines.append(f"- Falha: {item['job']} / {item['step']} ({item['conclusion']})")
        for action in report["next_actions"]: lines.append(f"- Próxima ação: {action}")
        for issue in report["related_public_issues"]:
            lines.append(f"- Possível referência {issue['error_code']}: {issue['title']} — {issue['url']}")
    lines.extend(["", "> " + report["note"], "", marker(report["run_id"], report["run_attempt"])])
    return "\n".join(lines)[:14000]


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--repo", required=True)
    parser.add_argument("--run-id", required=True, type=int)
    parser.add_argument("--issue-number", type=int, default=162)
    parser.add_argument("--output", required=True)
    parser.add_argument("--api-url", default=os.environ.get("GITHUB_API_URL", API))
    parser.add_argument("--token", default=os.environ.get("GITHUB_TOKEN", ""))
    args = parser.parse_args(argv)
    if not args.token:
        print("SOLUTION-SCOUT: GITHUB_TOKEN unavailable", file=sys.stderr); return 2
    try:
        api = GitHub(args.repo, args.token, args.api_url)
        run = api.get(f"/repos/{args.repo}/actions/runs/{args.run_id}")
        jobs = api.get(f"/repos/{args.repo}/actions/runs/{args.run_id}/jobs?per_page=100").get("jobs", [])
        artifacts = api.get(f"/repos/{args.repo}/actions/runs/{args.run_id}/artifacts?per_page=100").get("artifacts", [])
        diagnostics = {}
        failed = [j for j in jobs if j.get("conclusion") in ("failure", "cancelled", "timed_out")][:10]
        for job in failed: diagnostics[str(job["id"])] = api.logs(int(job["id"]))
        log_lines = [line for group in diagnostics.values() for line in group]
        related = api.search_issues(log_lines) if failed else []
        report = build_report(run, jobs, artifacts, diagnostics, related)
        output = Path(args.output); output.parent.mkdir(parents=True, exist_ok=True)
        output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        comments = api.get(f"/repos/{args.repo}/issues/{args.issue_number}/comments?per_page=100")
        stamp = marker(report["run_id"], report["run_attempt"])
        already = any(stamp in (item.get("body") or "") for item in comments)
        if not already:
            api.post(f"/repos/{args.repo}/issues/{args.issue_number}/comments", {"body": render_comment(report)})
        report["comment_posted"] = not already
        output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(json.dumps({k: report[k] for k in ("run_number", "head_sha", "upstream_validation_result",
            "problem_detected", "problem_class", "comment_posted")}, ensure_ascii=False))
        return 0
    except Exception as exc:
        print("SOLUTION-SCOUT ERROR: " + type(exc).__name__ + ": " + redact(exc), file=sys.stderr); return 2

if __name__ == "__main__":
    raise SystemExit(main())
