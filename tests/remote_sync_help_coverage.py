"""Quality gate for the mobile sync panel and the Help tutorial."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REMOTE = (ROOT / "src/Lyravoxen.Desktop/Services/RemoteControlServer.cs").read_text(encoding="utf-8")
REMOTE_CODE = (ROOT / "src/Lyravoxen.Desktop/MainWindow.Remote.cs").read_text(encoding="utf-8")
HELP = (ROOT / "src/Lyravoxen.Desktop/MainWindow.Help.cs").read_text(encoding="utf-8")
GUIDE = (ROOT / "docs/REMOTE_CONTROL_TUTORIAL_2026-12-09.md").read_text(encoding="utf-8")

checks = {
    "remote tab is labeled synchronization": "✨ Sincronização" in REMOTE,
    "remote page has sync status refresh": "syncstatus" in REMOTE and "remoteSyncState" in REMOTE,
    "desktop command returns shared status snapshot": 'case "syncstatus"' in REMOTE_CODE,
    "desktop publishes status through a validated contract": "PublishRemoteAiSyncStatus" in REMOTE_CODE,
    "help explains remote sync": "Controle remoto — acesso e sincronização IA" in HELP,
    "help separates general AI from music sync": "IA geral" in HELP and "sincronização musical" in HELP.lower(),
    "tutorial explains PIN and QR": "PIN" in GUIDE and "QR code" in GUIDE,
    "tutorial states real mobile test is pending": "ainda não realizou o primeiro teste funcional" in GUIDE,
    "tutorial states projection gate": "CanProject=true" in GUIDE,
}
failed = [name for name, ok in checks.items() if not ok]
for name, ok in checks.items():
    print(("PASS" if ok else "FAIL") + ": " + name)
if failed:
    raise SystemExit(1)
