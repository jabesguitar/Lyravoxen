# FastSync VozGuia | leitura antecipada e busca da referência

## Resultado para o operador

Laboratório em lab/kaggle-bootstrap-v1. A prévia é um dado experimental para revisão. Player, layout, projeção oficial e branch principal continuam intactos. Nenhum serviço pago, cadastro ou agendamento criado.

## Medições de áudio real

- [V105](https://github.com/jabesguitar/Lyravoxen/actions/runs/50196734114) e [revisão V107](https://github.com/jabesguitar/Lyravoxen/actions/runs/50197024994) usaram o mesmo MKV de teste de 201,24 s com imagem preta e áudio instrumental do MEC. Havia duas referências locais, uma correta e outra invertida. O classificador escolheu a versão cantada correta em ambas as execuções com 6 de 8 pontos, o controle teve zero. Decodificação a 679× e 514×. Leitura e seleção juntas a 163× e 132×. Esses fatores excluem a preparação do vídeo, download, inferência e exibição. A análise completa do ensaio demorou 56,90 s e 48,42 s. O reconhecimento usou quatro janelas sobrepostas de 30 s por condição, cobrindo os segundos 16 a 55. Não se mediu transcrição integral a essas velocidades.
- Smith-Waterman identificou um trecho parcial adicional da primeira frase. A frase 4 teve três correspondências exatas. A nova regra recuperou o consenso da quarta frase sem aceitar o trecho incompleto como letra. Nenhuma falsa correspondência no instrumental. Sem âncora local aprovada na frase exata, zero prévias liberadas no MEC. A referência temporal independente ainda falta.
- [LRCLIB V108](https://github.com/jabesguitar/Lyravoxen/actions/runs/50197092522) consultou três títulos com o artista Harpa Cristã. Uma resposta para Plena Paz, nenhuma combinação exata de título e artista para os três. Nenhum tempo importado. LRCLIB não fornece a gravação cantada.

## Ensaios controlados

- 24 sequências curtas sintetizadas em quatro alternativas, com alterações de tom de −2 a +2 semitons e variações de duração. DTW integral 0/24 nesse desenho com início e fim ausentes. Subsequence DTW 5/24. OTI com DTW integral 0/24. OTI com Subsequence DTW 24/24, ganho de 19 sobre subsequência sem transposição. Recusou 24 controles não relacionados e 24 pares duplicados. Os métodos desta comparação foram escritos em NumPy e SciPy. Não se atribui o resultado ao pacote librosa nem se extrapola a covers reais.
- O teste local da sequência completa usou arquivos de áudio gerados, FFmpeg e reconhecimento simulado. Transferiu uma frase de 18,000 s para 18,500 s com prévia em 17,500 s e bloqueou baixa confiança e falso positivo no controle. Sem teste de tela WPF neste lote.

## Uso e limites do módulo

Em tools/jabesengine/candidates, executar com Python, NumPy, SciPy, FFmpeg no PATH, faster-whisper com modelo local já verificado. A pasta de referências deve conter 2 a 12 músicas de 54 a 300 segundos e arquivo .txt homônimo de cada letra verificada, uma linha por frase. A leitura é limitada aos primeiros 300 segundos e usa o relógio original. A saída JSON progressiva substitui a prévia anterior. Sem busca automática em plataformas de vídeo. O caminho por semelhança harmônica só sugere a música. O módulo local não inclui a etapa UVR do ensaio de Harpa nem acessa a internet por padrão.

```
python vozguia_local.py playback.mp4 referencias modelo-local
python -m unittest test_vozguia
python test_v107_chroma.py
```

A prova com quatro janelas do MEC, a prova de Harpa e a entrada local progressiva são testes diferentes. Um teste não certifica o outro. O motor local preserva o corte de 0,55 por palavra, rejeita linha repetida sem ocorrência resolvida e não autoriza a projeção. A seleção de soluções no roteador é automática quando consultado. Os componentes de pesquisa não são instalados, não iniciam captura de tela e não são executados autonomamente.

## A prova gospel com Plena Paz

[V106](https://github.com/jabesguitar/Lyravoxen/actions/runs/50196779274) obteve os arquivos no segundo executor após falha inicial da fonte. A versão cantada correta foi selecionada entre Chuva de Graça, Plena Paz e O Exilado. O vídeo do teste MEC era MKV. Aqui foi usado o playback MP3 de 187,51 s. Leitura em 0,0746 s, seleção com as três referências em 1,415 s, equivalente a 132,55× a duração do playback. O marcador de execução deste teste exclui o preparo do ambiente e o download e inclui verificações adicionais. Acertos por faixa 8, 0, 0. As duas pistas da Harpa 3 foram verificadas por SHA-256.

A análise de voz usou seis janelas de 30 s para cada uma de três condições, cobrindo os primeiros 90 segundos, com sobreposição. A sequência com busca e essas análises levou 188,41 s. Na voz bruta o texto coincidiu com 0/6 linhas. Na voz isolada com UVR-MDX, houve 1/6 linha exata em um único recorte, com menor probabilidade de palavra de 0,388. Abaixo de 0,55 e sem repetição em outro recorte. Playback negativo sem acertos. Em comparação à V100 o número de recortes com essa frase caiu de dois para um. Não liberar projeção.

## Classificação das 90 entradas fornecidas

São entradas da lista, com sobreposições, bibliotecas, serviços, técnicas e bases de dados. Os 90 nomes foram cobertos pelo teste de seleção. Seis participaram dos ensaios atuais de música e metadados. Tesseract foi testado em vídeo controlado neste lote. Os outros 83 ficaram separados desta rodada de execução, inclusive ferramentas avaliadas anteriormente. Sem ganho atribuído sem comparação. O catálogo é acionado por assunto ou nome e não equivale a uma instalação.

| Área | Usados agora ou já conectados | Outros itens em pesquisa ou reserva |
|---|---|---|
| letra | LRCLIB | Real-Time Lyrics Alignment (KAIST), winterreise_rt, lyrics-aligner, lyric-align, WhisperX, whisper-timestamped, stable-ts, Montreal Forced Aligner, Wav2Karaoke, wav2vec 2.0, Low-Resource Audio-to-Lyrics Alignment, lrcup, lrclibapi, lrclib-api |
| separacao | — | Spleeter, Demucs (HT-Demucs) |
| partitura | DTW, Subsequence DTW, Smith-Waterman, OTI (Optimal Transposition Index) | Matchmaker, ConcertCue, Online Time Warping (OLTW), TA-DTW, Intervalgram, Audiveris, librosa, Essentia |
| estrutura | — | madmom, CREPE, ChordMini, Chord-CNN-LSTM, Deep Chroma Extractor, Sheet Sage, chorder, All-In-One Music Structure Analyzer, Beat-Transformer, Basic Pitch |
| locutor | faster-whisper | pyannote.audio, ECAPA-TDNN, SpeechBrain, Streaming Sortformer, NeMo, Diart, Silero VAD, Whisper, Qwen3-ASR |
| simultaneo | — | wait-k, Monotonic Multihead Attention (MMA), ITST, fairseq SimulST, Whisper-Streaming (whisper_streaming), SimulStreaming, AlignAtt, AlignAtt4LLM, WhisperLiveKit, NLLW, NLLB, Voxtral, speech-to-speech (liamdugan) |
| tela | Tesseract | screenpipe, OmniParser, OmniTool, UI-TARS, autoMate, Qwen-VL, Rewind / Limitless, Microsoft Recall, Windows OCR, OneOCR, PaddleOCR, EasyOCR, RapidOCR, TrOCR, Keras-OCR, doctr, Surya OCR, Umi-OCR, ShareX, Text-Grab, NormCap, tesseract.js, Translumo, RSTGameTranslation, LunaTranslator, Easydict, xrem |

## Recomendação de engenharia

1. Avaliar [Qwen3-ForcedAligner-0.6B](https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B) em português contra letras corretas e incorretas do mesmo comprimento, sem medir reconhecimento independente por texto forçado. [SOFA](https://github.com/qiuqiao/SOFA) tem foco em canto e requer verificar a compatibilidade fonética em português.
2. Reservar [Matchmaker](https://github.com/pymatchmaker/matchmaker) para acompanhamento progressivo de execuções que mudam de andamento. Considerar [o sistema do KAIST](https://github.com/laurenceyoon/real-time-lyrics-alignment) como referência de integração de cromas e fonética. [winterreise_rt](https://github.com/laurenceyoon/winterreise_rt) é uma base de teste. Não equivale a uma prova no gospel brasileiro.
3. O [LRCLIB](https://lrclib.net/docs) já tem API direta. Clientes alternativos não acrescentam catálogos. Consulta externa somente com título e artista públicos. [RapidOCR](https://github.com/RapidAI/RapidOCR) é opção para avaliar legendas visíveis em vídeo futuramente. Nenhuma captura de tela foi ligada. NLLW e xrem foram mantidos sem inferir pacote ou repositório.

[Implementação local](https://github.com/jabesguitar/Lyravoxen/commit/346154b645cb6cc74a10896fda85f3033a7d12ae) · [Roteador](https://github.com/jabesguitar/Lyravoxen/actions/runs/50197403498) · [Inventário](https://github.com/jabesguitar/Lyravoxen/actions/runs/50197403468).

## Teste adicional V110 e OCR V111

[V110](https://github.com/jabesguitar/Lyravoxen/actions/runs/50197617674) tentou validar a subtração com ajuste local e máscara espectral na Harpa 3. As duas execuções encerraram por timeout na obtenção das fontes. Não houve inferência nem ganho contabilizado. Esta execução é separada da V106 aprovada.

V111 usa FFmpeg a dois quadros/s no terço inferior da imagem, identifica mudanças e usa Tesseract para comparar o texto com uma lista local. Em vídeo sintético de 8 s, 4/4 títulos lidos nas trocas em 0, 2, 4 e 6 s, 4 chamadas de OCR para 16 quadros, zero resultado com lista incorreta. Fundo estático e texto limpo sem acentos, modelo eng. A chamada padrão requer por instalado. O resultado mede visibilidade, não entrada vocal. Não captura desktop. Para inspecionar um arquivo local usar python v111_caption.py video.mp4 letra.txt na pasta candidates. Não se mede economia de CPU total pela redução das chamadas.

Resultado funcional geral 5/9. A validação ao vivo e o controle independente dos tempos de frases seguem em aberto.
