---
name: ci-failure-triage
description: Diagnose GitHub Actions failures and safely accelerate build/test cycles without cancelling useful runs or hiding regressions. Use after any failed, queued, cancelled, or stalled CI.
---

# CI Failure Triage

## Required context
Read `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, the latest command/roadmap, and inspect the exact run, SHA, jobs, steps, and logs.

## Workflow
1. Identify branch, commit SHA, run ID, event, status, conclusion, jobs, and artifacts.
2. Fetch failed job logs and find the first causal error, not only the final exit code.
3. Classify as source/test failure, dependency/build failure, runner/startup failure, network/upstream failure, cancellation/concurrency, or artifact failure.
4. Compare against the previous known-good SHA and determine whether the failure predates the current commit.
5. Do not repeat a run unchanged unless the failure is demonstrably transient.
6. Inspect workflow concurrency. If `cancel-in-progress: true`, never push multiple sequential commits while an earlier useful run is active; each push may cancel it.
7. Group independent documentation/skill changes into one commit; group code changes into a focused commit. Do not mix unrelated branch/layout changes.
8. Run narrow tests first, then full CI. Never weaken/remove an assertion to obtain green status without a proven incorrect test.
9. Confirm exact SHA tested, terminal status, all required jobs, and artifacts.
10. Update continuity records with root cause, correction, validation, and next action.

## Acceptance
- Root cause tied to log evidence.
- Corrective change is minimal and tested.
- No false success claims or stale artifacts.
- No unnecessary cancellation or duplicate builds.

## Prohibited
- Treating skipped packaging as a successful release.
- Treating build success as acoustic validation.
- Pushing repeatedly into a cancel-in-progress workflow without checking active runs.
