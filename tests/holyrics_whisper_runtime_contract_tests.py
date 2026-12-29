#!/usr/bin/env python3
"""Source-contract tests for protected Holyrics settings and Whisper failure diagnostics."""
from pathlib import Path
root = Path(__file__).resolve().parents[1]
holyrics = (root / "src/Lyravoxen.Desktop/Integration/HolyricsClient.cs").read_text(encoding="utf-8")
whisper = (root / "src/Lyravoxen.Desktop/Services/WhisperDiagnostics.cs").read_text(encoding="utf-8")
diag = (root / "src/Lyravoxen.Desktop/MainWindow.Diagnostics.cs").read_text(encoding="utf-8")
workflow = (root / ".github/workflows/windows-build.yml").read_text(encoding="utf-8")

def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)

require("ProtectedData.Unprotect(stored, null, DataProtectionScope.CurrentUser)" in holyrics,
        "Holyrics must read the original DPAPI-protected configuration")
require("ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser)" in holyrics,
        "Holyrics credentials must be saved protected for the current Windows user")
require("catch (CryptographicException)" in holyrics and "Save(settings);" in holyrics,
        "plain JSON from interim builds must migrate to DPAPI after successful parsing")
require("File.Move(temp, _settingsPath, true)" in holyrics,
        "protected settings must be promoted atomically")
require("Configuração Holyrics carregada, mas a migração para DPAPI não pôde ser concluída" in holyrics,
        "migration failure must not prevent using a valid legacy configuration")
require("AppLog.Info(\"Diagnóstico do runtime Whisper após falha:\"" in whisper,
        "Whisper load failures must log the selected runtime and native DLL inventory")
require("WhisperDiagnostics.DescribeRuntime()" in diag,
        "the UI diagnostic report must include runtime details when Whisper fails")
require("python tests/holyrics_whisper_runtime_contract_tests.py" in workflow,
        "the contract test must run in CI")
require("bool allowStatusOk = false" in holyrics and
        'allowStatusOk && string.Equals(ok.GetString(), "ok", StringComparison.OrdinalIgnoreCase)' in holyrics,
        "only explicitly acknowledged Holyrics operations may accept status ok")
require("EnsureApiSuccess(body);" in holyrics and "EnsureApiSuccess(responseBody);" in holyrics,
        "do not treat an empty status ok as validated read data")
require("EnsureApiSuccess(responseBody, allowStatusOk: true);" in holyrics,
        "command call sites must handle the observed acknowledgement")
permission_check = holyrics.split("private async Task<List<string>> CheckPermissionAsync(", 1)[1].split(
    "public async Task<string> DiagnoseAsync(", 1)[0]
require("EnsureApiSuccess(responseBody, allowStatusOk: true);" in permission_check,
        "CheckPermissions status ok is a valid permission acknowledgement")
# Bible uses standard ShowVerse; music retains its existing quick presentation.
bible_send = holyrics.split("public async Task ShowBibleVerseAsync(", 1)[1].split(
    "private sealed record QuickPresentationCleanupResult", 1)[0]
require("quick_presentation = false" in bible_send and "quick_presentation = true" not in bible_send,
        "Bible must not recreate a quick popup for each verse")
require('BuildUrl(settings, "ShowVerse")' in bible_send and
        "CloseAllQuickPresentationsAsync(settings)" in bible_send and
        "QuickPresentationGate.Release()" in bible_send,
        "preserve Bible acknowledgement, residual cleanup and serialization")
require('new[] { "CloseCurrentQuickPresentation", "CloseCurrentPresentation" }' in holyrics,
        "explicit projection clear must retain both presentation modes")
require('BuildUrl(settings, "ShowQuickPresentation")' in holyrics,
        "music quick presentation path must remain available")
main = (root / "src/Lyravoxen.Desktop/MainWindow.xaml.cs").read_text(encoding="utf-8")
after_send = main.split("await _holyrics.ShowBibleVerseAsync(referenceText, source.Id);", 1)[1].split("catch (Exception", 1)[0]
require("BringToFrontAsync" not in after_send and "Activate()" not in after_send,
        "Bible projection must not steal operator focus")
print("holyrics_whisper_runtime_contract_tests: PASS")
