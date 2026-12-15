# Corpus PT-BR autorizado (manifesto C#) — utilitários locais

Este diretório contém dois fluxos **diferentes** (não misturar):

## 1) Manifesto C# (fonte de verdade para 6/9)
- Shape: `AuthorizedSingingCorpusManifestJson` (`schemaVersion`, `recordings`, splits `train|calibration|holdout`).
- Gerar: `python tools/whisperx-aligner/make_authorized_corpus_manifest.py --corpus-root <root> --cases <cases.json> --owner <nome> --output <root>/manifest.json`
- Validar (pré-checagem Python; o C# permanece autoritativo): `python tools/whisperx-aligner/validate_authorized_corpus_manifest.py --manifest <root>/manifest.json --corpus-root <root>`
- Pré-voo (antes de gerar): `python tools/whisperx-aligner/preflight_authorized_corpus.py --cases <cases.json> --corpus-root <root>`
- Exemplo de casos: `cases.csharp-manifest.example.json`.

## 2) Intake Python legado/diagnóstico (`validate_corpus_intake.py`)
- Shape diferente (`schema_version`, `cases`, splits `train|dev|holdout`). Não é o manifesto C#.

## Regras
- Falha fechada (fail-closed). Nunca sobrescreve relatórios ou manifestos existentes; use outro destino. Sem rede. Não copia áudio.
- Saída estrutural/hash/partição apenas: **não é precisão musical, não é trust, não é aceitação 6/9**.
- 6/9 só pode ser avaliado com corpus PT-BR real autorizado + 2 anotações independentes + 1 adjudicação + execução acústica real medida + trust anchor/signer provisionado.
- Nota: `python`/`.NET SDK` podem não estar presentes neste ambiente; neste caso validar em máquina com runtimes (sem instalar nada aqui).

Teste sintético: `python tests/validate_authorized_corpus_manifest_tests.py`. Não fornece evidência humana. O validador C# usa identidade de anotador sem distinção de maiúsculas/minúsculas.
