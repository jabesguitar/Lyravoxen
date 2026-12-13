#!/usr/bin/env python3
"""Source-contract tests for the user-controlled Gemini auto-sync setting."""
from pathlib import Path
root = Path(__file__).resolve().parents[1]
main = (root / "src/Lyravoxen.Desktop/MainWindow.xaml.cs").read_text(encoding="utf-8")
help_text = (root / "src/Lyravoxen.Desktop/MainWindow.Help.cs").read_text(encoding="utf-8")
workflow = (root / ".github/workflows/windows-build.yml").read_text(encoding="utf-8")

def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)

require("private bool _geminiAutoSyncEnabled = true;" in main,
        "legacy behavior must remain enabled by default")
require("preferences.GeminiAutoSyncEnabled ?? true" in main,
        "missing legacy preference must preserve prior automatic behavior")
require("public bool? GeminiAutoSyncEnabled { get; set; } = true;" in main,
        "the setting must be persisted in the existing preferences document")
require("SaveGeminiAutoSyncPreference(true);" in main and
        "SaveGeminiAutoSyncPreference(false);" in main,
        "both enabled and disabled states must be saved")
require("shouldAutoRunGemini && _geminiAutoSyncEnabled" in main,
        "automatic Gemini execution must honor the user's toggle")
require("autoSync.Unchecked" in main and "SaveGeminiAutoSyncPreference(false);" in main,
        "turning off auto-sync must persist the preference without disabling manual execution")
require("IA · Sincronizar playback continua disponível" in main,
        "manual sync must remain available when auto-sync is disabled")
require("Sincronizar automaticamente no Ao Vivo" in help_text,
        "the setting must be documented in Help")
require("python tests/gemini_auto_sync_toggle_contract_tests.py" in workflow,
        "the contract test must run in CI")
print("gemini_auto_sync_toggle_contract_tests: PASS")
