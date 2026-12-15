# Benchmark acústico local — notas, melodia, harmonia, tonalidade e ritmo

Ferramentas diagnósticas gratuitas para comparar uma gravação vocal com uma
instrumental. O benchmark principal usa somente a biblioteca padrão do Python.
Spotify Basic Pitch e Sync Toolbox são opcionais e rodam em ambientes separados.

**Limite:** os resultados deste diretório são diagnósticos. Fixtures sintéticas
não são canto humano, não verificam direitos e não fecham o marco 6/9. Nenhum
relatório promove cues, projeção ou evidência de confiança.

## Arquivos

| Arquivo | Função |
|---|---|
| `benchmark_musical_features.py` | Benchmark puro: transposição, DTW, notas via CSV, melodia, harmonia, tonalidade e ritmo. |
| `note_events.py` | Parser/formatador estrito do CSV oficial do Basic Pitch. |
| `run_basic_pitch.py` | Inferência local CPU com Basic Pitch; CSV e JSON exclusivos; código 3 se faltar dependência. |
| `run_synctoolbox.py` | Alinhamento local com Sync Toolbox; JSON exclusivo; código 3 se faltar dependência. |
| `generate_fixture.py` | Par WAV sintético determinístico + notas esperadas; não é áudio humano. |
| `verify_local_dependencies.py` | Confere versões e licenças instaladas contra `licenses.json`; falha fechado. |
| `licenses.json` | Catálogo técnico de licenças, versões, hashes e restrições. |
| `setup_local_free.py` | Cria venv local e instala versões fixadas; sem compra ou serviço pago. |
| `requirements-basic-pitch-onnx.txt` | Dependências fixadas do perfil Basic Pitch CPU/ONNX. |
| `requirements-synctoolbox.txt` | Dependências fixadas do perfil Sync Toolbox. |

## Instalação gratuita em ambientes separados

Basic Pitch 0.4.0 em Python 3.11 pede TensorFlow 2.15 e `numpy<2`. Sync Toolbox
1.4.2 pede `numpy>=2`. Não instale os dois no mesmo ambiente. O perfil Basic
Pitch usa o modelo ONNX oficial já incluído na wheel e `onnxruntime` em CPU,
sem TensorFlow.

```bash
python tools/acoustic-benchmark/setup_local_free.py \
  --profile basic-pitch --venv C:/temp/lyravoxen-bp \
  --wheel C:/temp/basic_pitch-0.4.0-py2.py3-none-any.whl

python tools/acoustic-benchmark/setup_local_free.py \
  --profile synctoolbox --venv C:/temp/lyravoxen-st
```

Wheel oficial verificada: `basic_pitch-0.4.0-py2.py3-none-any.whl`, SHA-256
`738adb503aae7fdfc7d1e1511aa0ce35052315f260a19531ef4c356708425db0`.
Modelo ONNX `nmp.onnx`, SHA-256
`2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec`.

## Reproduzir a evidência sintética

```bash
python tools/acoustic-benchmark/generate_fixture.py --output-dir C:/temp/lyravoxen-fixture

C:/temp/lyravoxen-bp/Scripts/python.exe tools/acoustic-benchmark/run_basic_pitch.py \
  --audio C:/temp/lyravoxen-fixture/synthetic-vocal.wav \
  --output-csv C:/temp/lyravoxen-evidence/vocal-basic-pitch.csv \
  --report C:/temp/lyravoxen-evidence/vocal-basic-pitch.json

C:/temp/lyravoxen-bp/Scripts/python.exe tools/acoustic-benchmark/run_basic_pitch.py \
  --audio C:/temp/lyravoxen-fixture/synthetic-instrumental.wav \
  --output-csv C:/temp/lyravoxen-evidence/instrumental-basic-pitch.csv \
  --report C:/temp/lyravoxen-evidence/instrumental-basic-pitch.json

python tools/acoustic-benchmark/benchmark_musical_features.py \
  --vocal C:/temp/lyravoxen-fixture/synthetic-vocal.wav \
  --instrumental C:/temp/lyravoxen-fixture/synthetic-instrumental.wav \
  --vocal-notes C:/temp/lyravoxen-evidence/vocal-basic-pitch.csv \
  --instrumental-notes C:/temp/lyravoxen-evidence/instrumental-basic-pitch.csv \
  --scope synthetic \
  --rights-evidence "deterministic synthetic fixture; no third-party audio" \
  --output C:/temp/lyravoxen-evidence/benchmark-basic-pitch.json
```

Sync Toolbox:

```bash
C:/temp/lyravoxen-st/Scripts/python.exe tools/acoustic-benchmark/run_synctoolbox.py \
  --vocal C:/temp/lyravoxen-fixture/synthetic-vocal.wav \
  --instrumental C:/temp/lyravoxen-fixture/synthetic-instrumental.wav \
  --method classic \
  --output C:/temp/lyravoxen-evidence/synctoolbox-classic.json
```

Verificação de dependências e licenças:

```bash
C:/temp/lyravoxen-bp/Scripts/python.exe tools/acoustic-benchmark/verify_local_dependencies.py \
  --profile basic-pitch --output C:/temp/lyravoxen-evidence/basic-pitch-dependencies.json
```

## Testes

```bash
python -B tests/acoustic_benchmark_tests.py
```

Os testes usam apenas sinais sintéticos e mocks. Eles verificam parser CSV,
transposição, DTW, métricas, criação exclusiva, falha fechada sem dependência e
o catálogo de licenças. O harness `tests/corpus_intake_tests.py` também chama
esses testes.

## Licenças resumidas

- Spotify Basic Pitch 0.4.0: Apache-2.0, incluindo os modelos oficiais da wheel;
  preservar `LICENSE` e `NOTICE`.
- Sync Toolbox 1.4.2: MIT para o código. Dados de exemplo não são cobertos e
  não são usados aqui.
- librosa: ISC; mir_eval: MIT; pretty_midi: MIT; onnxruntime: MIT; numpy/scipy:
  BSD-3-Clause; soundfile: BSD-3-Clause; soxr: LGPL-2.1-or-later (revisar
  redistribuição).
- madmom: código BSD, modelos CC BY-NC-SA 4.0 — rejeitado para redistribuição.
- Essentia: AGPL-3.0 — revisão jurídica obrigatória.
- transcPybe: código MIT, pesos CC BY-NC-SA 4.0 — rejeitado para redistribuição.
- SheetSage/SheetSage2 e Omnizart: pesos/proveniência pendentes; não empacotar.

O catálogo completo e as versões exatas estão em `licenses.json`. Isso é
registro técnico, não parecer jurídico.

## Limitações

- Não há corpus humano PT-BR autorizado neste ambiente.
- A fixture tem 5,25 s, 10 notas e timbre sintético; é curta e fácil.
- Basic Pitch pode gerar notas espúrias de baixa velocidade em harmônicos.
- Harmonia e tonalidade usam heurísticas de croma; não são anotação humana.
- Sync Toolbox não corrige letra nem valida canto; só alinha features.
