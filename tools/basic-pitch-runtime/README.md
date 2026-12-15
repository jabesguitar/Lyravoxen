# Basic Pitch Runtime (inferência musical local, custo zero)

Runtime local opcional que executa **inferência neural real** do Basic Pitch
(Spotify, Apache-2.0) sobre um áudio e devolve evidência de notas no formato
CSV consumido por `BasicPitchNoteEvidenceAdapter` (motor de sincronismo
existente). Sem serviço contratado, sem rede, sem download de modelo e sem
custo: o modelo é embarcado no pacote pip e a execução é totalmente offline.

## Contrato de versão e modelo fixados

| Item | Valor |
| --- | --- |
| Pacote | `basic-pitch==0.4.0` |
| Backend | ONNX (`onnxruntime`), sem TensorFlow |
| Modelo | `saved_models/icassp_2022/nmp.onnx` (embarcado no pacote) |
| SHA-256 do modelo | `2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec` |
| Licença | Apache-2.0 (Basic Pitch) |

`infer_notes.py` recalcula o SHA-256 do modelo **antes de cada inferência** e
recusa executar se o hash divergir do valor fixado. `verify_model.py` faz a
mesma verificação isoladamente:

```bash
python3 tools/basic-pitch-runtime/verify_model.py            # localiza o modelo no pacote
python3 tools/basic-pitch-runtime/verify_model.py <caminho>  # verifica arquivo específico
```

## Uso

```bash
pip install --no-deps -r tools/basic-pitch-runtime/requirements-bootstrap.txt
echo '{"protocolVersion":1,"audioPath":"/caminho/audio.wav"}' \
  | python3 tools/basic-pitch-runtime/infer_notes.py
```

Requisito (stdin, um único documento JSON): `protocolVersion` (1),
`audioPath`; opcionais `onsetThreshold`, `frameThreshold` (0,01–0,99) e
`minimumNoteLengthMs` (1–5000). Membros duplicados são rejeitados.

Resposta (stdout, um único documento JSON): `csv` no formato exato
`start_time_s,end_time_s,pitch_midi,velocity,pitch_bend` do adaptador C#,
`durationSeconds`, `noteCount`, `engineVersion`, `modelSha256`, `audioSha256`
e `audioBytes`. Falhas retornam `{"error":"code"}` com exit 1 (ex.:
`audio_file_missing`, `model_sha256_mismatch`, `engine_version_unpinned`,
`no_notes_detected`, `inference_failed`).

## Integração com o motor existente

- O cliente C# `BasicPitchNoteRuntimeClient` (opt-in, espelho do contrato
  WhisperX) executa o worker, valida o protocolo (versão, engine, versão e
  hash do modelo fixados, CSV com cabeçalho exato, tempos finitos, contagem
  de notas) e devolve `BasicPitchNoteRuntimeResult`.
- A evidência entra no motor **existente** por
  `BasicPitchNoteEvidenceAdapter.Parse` / `Align` / `AlignSections` — nada de
  novo motor, limiares, projeção ou decisão de trust aqui. Reconhecimento de
  melodias, polifonia, transposição e alinhamento por seções continuam sendo
  responsabilidade do matcher cromático aprovado.

## Limites (anti-erro)

- Requer áudio local legível (WAV/MP3/FLAC via librosa/soundfile), ≤ 500 MB,
  duração ≤ 1800 s, até 50.000 notas.
- Não altera cues, projeção, UI, Ajuda/Controle Remoto, trust nem critérios
  de aceitação acústica. Saída permanece diagnóstica e sujeita a revisão
  humana; não constitui prova acústica do marco 6/9.
- Testes: `python3 tools/basic-pitch-runtime/test_basic_pitch_runtime.py` —
  contratos de request/CSV rodam só com stdlib; o smoke de inferência real
  executa automaticamente quando o runtime fixado está instalado e é
  ignorado caso contrário.
