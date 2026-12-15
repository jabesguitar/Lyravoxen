# Execução local de transcrição musical e benchmark — 15/12/2026

## Escopo

Investigação e execução local gratuita de Spotify Basic Pitch, Sync Toolbox e
alternativas abertas para comparação vocal/instrumental. O trabalho foi feito
na branch `candidate/freebuff-acoustic`, sem merge automático, sem despesa e
sem alterar main, Equipe, Android/APK/DeX, UI, Ajuda, Remoto, player, cues ou
projeção.

**Limite principal:** não há corpus humano PT-BR autorizado neste ambiente. A
evidência abaixo usa uma fixture sintética original e determinística. Ela prova
que a inferência e o benchmark executam, mas não é canto humano, não verifica
direitos e não fecha o marco 6/9.

## Ferramentas entregues

- `tools/acoustic-benchmark/benchmark_musical_features.py`: benchmark puro em
  Python stdlib para notas, melodia, harmonia, tonalidade e ritmo.
- `tools/acoustic-benchmark/note_events.py`: parser estrito do CSV oficial do
  Basic Pitch, compatível com o contrato do adaptador C# existente.
- `tools/acoustic-benchmark/run_basic_pitch.py`: inferência local CPU, modelo
  ONNX, CSV/JSON exclusivos, falha fechada com código 3.
- `tools/acoustic-benchmark/run_synctoolbox.py`: alinhamento local com Sync
  Toolbox, JSON exclusivo, falha fechada com código 3.
- `tools/acoustic-benchmark/generate_fixture.py`: par WAV sintético e notas
  esperadas, com hashes reproduzíveis.
- `tools/acoustic-benchmark/verify_local_dependencies.py` e `licenses.json`:
  verificação de versões e licenças instaladas.
- `tools/acoustic-benchmark/setup_local_free.py`, requirements fixados e README.
- `tests/acoustic_benchmark_tests.py`: 10 testes sintéticos; conectado ao
  harness `tests/corpus_intake_tests.py`.

## Licenças verificadas

| Componente | Versão | Licença | Situação |
|---|---|---|---|
| Spotify Basic Pitch | 0.4.0 | Apache-2.0 (código e modelos da wheel) | Uso local; preservar LICENSE/NOTICE |
| Sync Toolbox | 1.4.2 | MIT (código) | Uso local; dados de exemplo não cobertos e não usados |
| librosa | 0.10.2.post1 | ISC | Dependência |
| mir_eval | 0.8.2 | MIT | Dependência |
| pretty_midi | 0.2.11.post0 | MIT | Dependência |
| onnxruntime | 1.19.2 | MIT | Runtime CPU |
| numpy | 1.26.4 | BSD-3-Clause | Dependência |
| scipy | 1.13.1 | BSD-3-Clause | Dependência |
| soundfile | 0.14.0 | BSD-3-Clause | Dependência |
| soxr | 1.2.0 | LGPL-2.1-or-later | Revisar obrigações antes de redistribuir |
| madmom | 0.16.1 | BSD no código; modelos CC BY-NC-SA 4.0 | Rejeitado para redistribuição |
| Essentia | 2.1-beta5 | AGPL-3.0 | Revisão jurídica obrigatória |
| transcPybe | não fixado | MIT no código; pesos CC BY-NC-SA 4.0 | Rejeitado para redistribuição |
| SheetSage/SheetSage2 | não fixado | MIT no código; pesos/proveniência pendentes | Não empacotar |
| Omnizart | 0.5.1 | MIT no código; pesos não separados | Pendente |

Hashes oficiais verificados:

- Wheel `basic_pitch-0.4.0-py2.py3-none-any.whl`:
  `738adb503aae7fdfc7d1e1511aa0ce35052315f260a19531ef4c356708425db0`.
- Modelo `nmp.onnx` da wheel:
  `2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec`.
- Wheel `synctoolbox-1.4.2-py3-none-any.whl`:
  `af5948492a7741c5b00ab0abf4c4a0114dce328f6279eb81410106e8b6eb39d1`.

## Conflito de dependências

Basic Pitch 0.4.0 em Python 3.11/Windows declara `tensorflow<2.15.1,>=2.4.1`;
TensorFlow 2.15 pede `numpy<2`. Sync Toolbox 1.4.2 pede `numpy>=2.0,<2.5`.
Por isso os dois rodaram em venvs separadas. Para evitar TensorFlow, o perfil
Basic Pitch instalou a wheel oficial com `--no-deps` e usou o modelo ONNX
embutido com `onnxruntime` em `CPUExecutionProvider`.

## Evidência real — Basic Pitch CPU/ONNX

Fixture: `tools/acoustic-benchmark/generate_fixture.py`, 5,25 s, 16 kHz mono,
10 notas (C4, E4, G4 repetidas, final C4). A instrumental é a mesma sequência
transposta +5 semitons, com harmônicos e pulsos de clique.

Áudio vocal SHA-256:
`08efe10f151f85e3298acd11ffae914f19321aa62586c296b4d52a8140797a32`.
Áudio instrumental SHA-256:
`eca952f2a1d1344e1ad9714e069f3186b3488cb2df6fdcc18ca645dd6e9ea093`.

Execução observada:

- Backend: ONNX, `CPUExecutionProvider`, modelo `nmp.onnx` com hash acima.
- Basic Pitch 0.4.0, numpy 1.26.4, scipy 1.13.1, librosa 0.10.2.post1,
  onnxruntime 1.19.2; TensorFlow, TFLite e CoreML ausentes.
- Vocal: 10 notas detectadas; CSV SHA-256
  `8b4b3270fcdb806cb0bfdb657de0196b47d05bdbe9b8f20275c6d778dade5a5c`.
- Instrumental: 11 notas detectadas; CSV SHA-256
  `48e55527059797a8b9c55fcbb4f5914cf80cf562504ec17c1c1ad90c4dc3a2f7`.
- A nota extra instrumental é MIDI 96, velocidade 50, em ~2,99 s; é um
  harmônico/espúrio de baixa velocidade, não uma nota da fixture.
- Tempo de inferência: 22,23 s na primeira execução (inclui carga do modelo) e
  2,27 s na segunda. São tempos locais observados, não benchmark de produção.

Benchmark entre as duas gravações, usando os CSVs reais do Basic Pitch:

| Métrica | Resultado observado |
|---|---|
| Transposição estimada | +5 semitons |
| Similaridade média de croma | 0,99977 |
| Margem contra o segundo shift | 0,62430 |
| Custo DTW normalizado | 0,04999 |
| Notas vocais / instrumentais | 10 / 11 |
| Notas pareadas | 10 |
| Precisão / recall / F1 de notas | 0,9091 / 1,0 / 0,9524 |
| Erro absoluto de onset (p95) | 52,39 ms |
| Erro absoluto de offset (p95) | 11,61 ms |
| Similaridade de croma alinhada (média) | 0,9520 |
| Acerto da classe de altura dominante | 1,0 (20/20 frames) |
| Concordância de acorde heurístico | 1,0 (20/20 frames) |
| Tonalidade vocal / instrumental | C maior / F maior |
| Concordância de tonalidade após transposição | verdadeira |
| BPM vocal / instrumental | 120 / 120 |
| Correlação de envelope de onset | 0,99893 |
| F1 de picos de onset | 1,0 |

Relatórios completos: `docs/acoustic-benchmark-evidence-2026-12-15/`.

## Evidência real — Sync Toolbox

Ambiente separado: Sync Toolbox 1.4.2, numpy 2.4.6, scipy 1.17.1, librosa
0.11.0, numba 0.65.1, soundfile 0.14.0, python 3.11.9 em Windows x64. O
wrapper extrai croma CQT e onset a 50 Hz com librosa, normaliza os vetores e
usa `synctoolbox.dtw.utils.compute_optimal_chroma_shift` para transposição.
O modelo não é neural; Sync Toolbox faz o custo e o DTW.

Resultado observado na mesma fixture sintética:

| Método | Shift vocal→instrumental | Custo normalizado | Comprimento do caminho | Cobertura vocal/instrumental | Tempo local observado |
|---|---|---|---|---|---|
| DTW clássico (`--method classic`) | +5 semitons | 1,01662 | 263 | 1,0 / 1,0 | 108,51 s |
| MrMsDTW (`--method mrmsdtw`) | +5 semitons | não exposto pela API | 263 | 1,0 / 1,0 | 24,95 s |

Os dois métodos retornaram o mesmo caminho (hash SHA-256 do caminho int64
`3fc242231fb7dc2d803bdd5e629132d944caa799d6b3ab815277c553f937a2c7`),
diagonal e com 263 frames. O custo do DTW clássico usa a escala do Sync Toolbox
(distância cosseno entre 1 e 2 mais peso 0,18 de onset); não deve ser comparado
diretamente ao custo 0,04999 do benchmark puro. O shift bruto do Sync Toolbox
é 7 no sentido instrumental→vocal, equivalente a +5 vocal→instrumental.

Os tempos incluem inicialização de Python, importação de bibliotecas, compilação
JIT do numba e cache de fontes do matplotlib; não são medição de desempenho de
produção. O arquivo de dependências registrou status `verified` sem falhas.
Relatórios completos em `docs/acoustic-benchmark-evidence-2026-12-15/`.

## Alternativas avaliadas

- **madmom:** código BSD, mas modelos pré-treinados CC BY-NC-SA 4.0. Não usar
  em produto ou redistribuição comercial.
- **Essentia:** AGPL-3.0; exige revisão jurídica antes de integrar.
- **Omnizart:** código MIT, mas pesos não estão claramente separados/licenciados.
- **CREPE/torchcrepe:** código MIT; conferir termos dos pesos baixados.
- **transcPybe:** código MIT, pesos v2 CC BY-NC-SA 4.0; rejeitado para produto.
- **SheetSage-Infer:** MIT sem pesos embutidos; redistribuição do SheetSage2
  ainda não resolvida.

## Testes executados

- `python -B tests/acoustic_benchmark_tests.py`: 10/10 OK.
- `verify_local_dependencies.py --profile basic-pitch`: status `verified`,
  nenhuma dependência faltante e nenhuma falha de licença.
- `verify_local_dependencies.py --profile synctoolbox`: status `verified`,
  nenhuma dependência faltante e nenhuma falha de licença.
- Execução real do Basic Pitch em CPU/ONNX: exit 0 nos dois áudios.
- Benchmark real com os CSVs do Basic Pitch: exit 0.
- Sync Toolbox clássico e MrMsDTW: exit 0 nos dois métodos.

## Limitações e próximo passo

A fixture é curta, sintética e monofônica; os resultados não medem canto,
voz humana, vibrato, portamento, ruído de estúdio ou repertório PT-BR. O próximo
passo continua sendo obter pares vocal/instrumental humanos autorizados,
anotações independentes e adjudicação. Sem isso, o marco permanece 5/9.
