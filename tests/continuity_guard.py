#!/usr/bin/env python3
"""Validate that the repository's mandatory continuity instructions stay present."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = {
    "AGENTS.md": ["primeira leitura obrigatória", "docs/HISTORICO_CADASTRO_LETRAS.md", "não altere a aba"],
    ".github/copilot-instructions.md": ["AGENTS.md", "MEMORIA_CONTINUA.md", "RETOMADA_ATUAL.md"],
    "MEMORIA_CONTINUA.md": ["PRIORIDADE ATUAL", "PROTOCOLO obrigatório"],
    "RETOMADA_ATUAL.md": ["Objetivo ativo", "Próxima ação"],
    "docs/HISTORICO_CADASTRO_LETRAS.md": ["Nova ordem do usuário", "CI #1099"],
    "docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md": ["Pedido do usuário", "Áreas protegidas", "Critérios de aceite"],
    "README.md": ["AGENTS.md", "RETOMADA_ATUAL.md"],
}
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

workflow = ROOT / ".github/workflows/windows-build.yml"
if workflow.is_file() and "tests/continuity_guard.py" not in workflow.read_text(encoding="utf-8"):
    errors.append(".github/workflows/windows-build.yml: continuity guard is not wired into CI")

if errors:
    print("CONTINUITY PROTOCOL CHECK FAILED")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print(f"OK: continuity protocol validated ({len(REQUIRED)} mandatory files + CI wiring)")
