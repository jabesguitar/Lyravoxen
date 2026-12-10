---
name: tool-and-model-audit
description: Audit external repositories, agent skills, AI models, audio engines, test frameworks, and runtime dependencies before adoption or upgrade.
---

# Tool and Model Audit

## Required context
Read the project toolchain catalog, architecture, dependency manifests, security/licensing rules, and current baseline versions.

## Workflow
1. Confirm upstream canonical repository, owner, release history, maintenance status, open security issues, and supported platforms.
2. Inspect exact version/tag/commit, license for code, model weights, datasets, and runtime separately.
3. Check transitive dependencies, Python/.NET/Rust compatibility, CPU ISA, GPU/VRAM, memory, network needs, download size, and offline behavior.
4. Determine whether the candidate solves a measured gap not already handled by the current stack.
5. Build an isolated benchmark or adapter; do not modify active engine selection.
6. Pin exact versions and hashes. Verify downloads and provenance; reject mutable/untrusted artifacts.
7. Compare baseline and candidate on the same authorized holdout data, hardware, and settings.
8. Estimate user cost, CI minutes, storage, data transfer, and maintenance burden.
9. Document rollback, fallback, feature gate, known limitations, and migration plan.
10. Recommend adopt / trial / defer / reject with evidence. Install only when compatible and beneficial.

## Acceptance
- License and model-weight terms understood.
- Reproducible benchmark demonstrates measurable benefit.
- Dependency and security review completed.
- Rollback and stable fallback documented.

## Prohibited
- Blindly installing every popular repository or skill.
- Assuming a model's code license also covers its weights/data.
- Adopting archived/unmaintained software as a new critical dependency without an explicit exception.
- Enabling paid API/cloud usage without approval.
