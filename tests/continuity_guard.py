#!/usr/bin/env python3
"""Validate that the repository's mandatory continuity instructions stay present."""
from pathlib import Path, PurePosixPath
from copy import deepcopy
import json
import re
import subprocess
import argparse
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = {
    "AGENTS.md": ["primeira leitura obrigatória", "docs/HISTORICO_CADASTRO_LETRAS.md", "não altere a aba", "PROTOCOLO ANTI-ERRO E PROATIVIDADE V2", "LYRAVOXEN_PREFLIGHT_V2", "PROTOCOLO ANTI-ERRO — MONITORAMENTO VERIFICÁVEL"],
    "docs/LYRAVOXEN_CURRENT_STATE.md": ["LYRAVOXEN_PREFLIGHT_V2"],
    ".github/copilot-instructions.md": ["AGENTS.md", "MEMORIA_CONTINUA.md", "RETOMADA_ATUAL.md"],
    "MEMORIA_CONTINUA.md": ["PRIORIDADE ATUAL", "PROTOCOLO obrigatório"],
    "RETOMADA_ATUAL.md": ["Objetivo ativo", "Próxima ação"],
    "docs/HISTORICO_CADASTRO_LETRAS.md": ["Nova ordem do usuário", "CI #1099"],
    "docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md": ["Pedido do usuário", "Áreas protegidas", "Critérios de aceite"],
    "README.md": ["AGENTS.md", "RETOMADA_ATUAL.md"],
}
BRANCH = "feature/ai-sync-original-left"
STATE = "docs/LYRAVOXEN_CURRENT_STATE.md"
RECORD = re.compile(r"<!-- LYRAVOXEN_PREFLIGHT_V2 -->\s*```json\s*(.*?)\s*```\s*<!-- /LYRAVOXEN_PREFLIGHT_V2 -->", re.S)
TERMINAL = {"success", "failure", "cancelled", "timed_out", "action_required", "neutral", "skipped", "stale", "startup_failure"}
ACTIONS = {"reuse", "targeted", "ci-integration", "rerun-failed"}


def present(value):
    return isinstance(value, str) and bool(value.strip())


def sha(value):
    return isinstance(value, str) and bool(re.fullmatch(r"[0-9a-f]{40}", value))


def positive(value):
    return type(value) is int and value > 0


def protected_path(value):
    if not present(value) or "\\" in value:
        return True
    path = PurePosixPath(value)
    if path.is_absolute() or ".." in path.parts or str(path) != value:
        return True
    return bool(re.search(r"(^|[/._-])(android|apk|dex|equipe)([/._-]|$)", value, re.I))


def validate_preflight(record):
    issues = []
    if not isinstance(record, dict):
        return ["preflight: expected JSON object"]
    if record.get("version") != 2 or record.get("branch") != BRANCH:
        issues.append("preflight: wrong protocol version or unauthorized branch")
    if not sha(record.get("source_sha")):
        issues.append("preflight: exact source SHA required")
    run = record.get("run")
    if not isinstance(run, dict):
        run = {}
    if (not positive(run.get("id")) or not positive(run.get("number"))
            or run.get("status") != "completed" or run.get("conclusion") not in TERMINAL):
        issues.append("preflight: terminal source run evidence required")
    green = record.get("last_green")
    if not isinstance(green, dict):
        green = {}
    if not sha(green.get("sha")) or not positive(green.get("run_id")) or not positive(green.get("number")):
        issues.append("preflight: last successful SHA/run required")
    if not present(record.get("objective")) or not present(record.get("cause")):
        issues.append("preflight: objective and cause/evidence required")
    assets = record.get("existing_assets")
    if not isinstance(assets, list) or not assets or not all(present(a) for a in assets):
        issues.append("preflight: existing asset inventory required")
    paths = record.get("planned_paths")
    if not isinstance(paths, list) or not paths:
        issues.append("preflight: missing, invalid or protected planned paths")
    else:
        invalid = [p for p in paths if protected_path(p)]
        if invalid:
            issues.append("preflight: missing, invalid or protected planned paths")
            for path in invalid[:10]:
                # repr prevents multiline paths from forging diagnostic lines.
                issues.append(f"preflight: rejected planned path: {path!r}"[:300])
        elif len(paths) != len(set(paths)):
            issues.append("preflight: duplicate planned paths")
    tests = record.get("tests")
    if not isinstance(tests, list) or not tests:
        return issues + ["preflight: test plan required"]
    names = set()
    for test in tests:
        if not isinstance(test, dict):
            issues.append("preflight: invalid test entry")
            continue
        name, action = test.get("name"), test.get("action")
        if not present(name) or action not in ACTIONS or not present(test.get("reason")) or not present(test.get("evidence")):
            issues.append("preflight: test name, action, justification and evidence required")
            continue
        key = name.strip().casefold()
        if key in names:
            issues.append("preflight: duplicate test scenario")
        names.add(key)
        if action == "rerun-failed" and run.get("conclusion") != "failure":
            issues.append("preflight: failed-job rerun requires failed source run")
    return issues


def self_check(record):
    """Exercise the policy validator without executing product tests again."""
    cases = [
        ("branch", lambda r: r.update(branch="main")),
        ("active CI", lambda r: r["run"].update(status="in_progress")),
        ("missing cause", lambda r: r.update(cause="")),
        ("protected path", lambda r: r["planned_paths"].append("src/Android/file.cs")),
        ("protected path name collision", lambda r: r["planned_paths"].append("docs/REGISTRO_EQUIPE_TEST.md")),
        ("invalid path object", lambda r: r["planned_paths"].append({"path": "src/test.cs"})),
        ("duplicate path", lambda r: r["planned_paths"].append(r["planned_paths"][0])),
        ("duplicate test", lambda r: r["tests"].append(deepcopy(r["tests"][0]))),
        ("missing justification", lambda r: r["tests"][0].update(reason="")),
        ("rerun green", lambda r: (r["run"].update(conclusion="success"), r["tests"][0].update(action="rerun-failed"))),
    ]
    failures = []
    for name, mutate in cases:
        changed = deepcopy(record)
        mutate(changed)
        if not validate_preflight(changed):
            failures.append(f"preflight self-check failed to reject {name}")
    return failures


def check_diff(record, base):
    """Optional local pre-push check; requires both commits in the local repository."""
    if not sha(base):
        return ["preflight: --diff-base must be a full commit SHA"]
    try:
        raw = subprocess.check_output(
            ["git", "diff", "--name-only", "-z", base, "HEAD", "--"], cwd=ROOT
        ).decode("utf-8")
    except (OSError, subprocess.CalledProcessError, UnicodeError):
        return ["preflight: unable to inspect diff; fetch base before publishing"]
    actual = {p for p in raw.split("\0") if p and not p.lower().endswith(".md")}
    planned = {p for p in record["planned_paths"] if not p.lower().endswith(".md")}
    return [f"preflight: unexpected implementation path: {p}" for p in sorted(actual - planned)] + [
        f"preflight: planned implementation path absent: {p}" for p in sorted(planned - actual)
    ]


parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--diff-base", help="Optional exact base SHA for local implementation-scope comparison")
args = parser.parse_args()

errors = []
for relative, snippets in REQUIRED.items():
    path = ROOT / relative
    if not path.is_file():
        errors.append(f"Missing mandatory continuity file: {relative}")
        continue
    content = path.read_text(encoding="utf-8")
    for snippet in snippets:
        if snippet.casefold() not in content.casefold():
            errors.append(f"{relative}: missing required continuity marker: {snippet}")

# Common pointer prevents divergent continuation headers.
common_marker = "LYRAVOXEN_CONTINUITY_V9_YOUTUBE_ONLY"
ledger = ROOT / "docs/CONTINUIDADE_INTEGRADA_V9.md"
if ledger.is_file():
    for name in ("AGENTS.md", "MEMORIA_CONTINUA.md", "RETOMADA_ATUAL.md", STATE):
        header = (ROOT / name).read_text(encoding="utf-8")[:4000]
        if common_marker not in header:
            errors.append(f"{name}: V9 continuity pointer missing near start")
        if "RECUPERACAO_HISTORICO_GO_2026-12-16.md" not in header:
            errors.append(f"{name}: recovered Go history pointer missing near start")
    if not (ROOT / "docs/RECUPERACAO_HISTORICO_GO_2026-12-16.md").is_file():
        errors.append("Recovered Go engineering history missing")
else:
    if any(common_marker in (ROOT / name).read_text(encoding="utf-8")[:4000]
           for name in ("AGENTS.md", "MEMORIA_CONTINUA.md", "RETOMADA_ATUAL.md", STATE)):
        errors.append("V9 continuity ledger missing")

workflow = ROOT / ".github/workflows/windows-build.yml"
if not workflow.is_file() or "tests/continuity_guard.py" not in workflow.read_text(encoding="utf-8"):
    errors.append(".github/workflows/windows-build.yml: continuity guard is not wired into CI")

state_path = ROOT / STATE
if state_path.is_file():
    match = RECORD.search(state_path.read_text(encoding="utf-8"))
    if not match:
        errors.append("preflight: missing structured record in current state")
    else:
        try:
            record = json.loads(match.group(1))
        except json.JSONDecodeError as exc:
            errors.append(f"preflight: invalid JSON: {exc}")
        else:
            problems = validate_preflight(record)
            errors.extend(problems)
            if not problems:
                errors.extend(self_check(record))
                if args.diff_base:
                    errors.extend(check_diff(record, args.diff_base))

# Targeted source regression: the #4039 XAML event caused MC3072.
xaml = ROOT / "src/Lyravoxen.Desktop/MainWindow.xaml"
if xaml.is_file() and 'Selected="AiWorkspaceTab_Selected"' in xaml.read_text(encoding="utf-8"):
    errors.append("R4 regression: unsupported direct Selected event on AI workspace tab")

if errors:
    print("CONTINUITY PROTOCOL CHECK FAILED")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print(f"OK: continuity protocol V2 validated ({len(REQUIRED)} mandatory files + CI wiring + preflight record + 10 negative checks)")
