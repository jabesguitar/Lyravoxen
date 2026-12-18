# JABESENGINE e FastSync VozGuia | 17/12/2026

VozGuia é o módulo experimental de FastSync que estima a relação de tempo entre uma referência cantada e um playback. A ausência de voz no playback não é um erro. Não autoriza projeção. O produto e o player original permanecem intactos.

## Seleção e economia

A função route em capability_router.py produz local_plan. O catálogo reconheceu 85 nomes distintos em 11 áreas, incluindo ferramentas existentes, métodos e fontes de pesquisa. Cada entrada separa código de laboratório e opções para estudo. Não há instalação automática, conta, agendamento ou fallback pago. Para outros projetos, o comando local escolhe o extrator por formato quando recebe a pasta. Não há monitoramento de diretórios. O índice é temporário e separado por pasta.

No diretório tools/jabesengine, usar Python 3.11 ou superior. Exemplos de uso local com caminhos do próprio projeto

```
python local_project.py ./acervo "titulo do documento"
python local_project.py ./audio.mp3 ./novo.wav
python local_project.py --pair ./cantada.mp3 ./playback.mp3
python -m unittest test_local_project
python bench_local.py /usr/share/fonts/truetype/dejavu/DejaVuSans.ttf
python candidates/test_v102_pairs.py
```

O extrator precisa dos binários disponíveis no PATH e do SQLite com FTS5. O teste de documentos usa Pillow e reportlab. A consulta considera texto UTF-8, PDF com camada de texto até 50 páginas e imagens, até 20 MB por arquivo. Tesseract tenta por e usa eng se necessário. PDF digitalizado sem camada de texto fica sinalizado como vazio. Áudio limitado a dez minutos na conversão. A análise local por par usa NumPy, SciPy, FFmpeg e até 100 s. Mede o relógio, sem gerar palavras. A inferência com Faster-Whisper small e UVR-MDX via ONNX fica no ensaio V102, que requer acesso às fontes verificadas. Não há modelo instalado no Windows do operador por esta entrega.

## Medições locais reproduzíveis

- Oito imagens artificiais de títulos limpos sem acento, Tesseract eng e busca 8/8. Três PDFs de texto pesquisáveis com pdftotext 3/3.
- Busca literal 0/6 para consultas com mudanças de ordem ou acento, normalização e FTS5 6/6. Outros seis casos com erros de digitação passaram de 0/6 para 5/6 com difflib e para 6/6 com desempate contextual. Quatro negativos sem retorno. Dados pequenos de desenvolvimento.
- FFmpeg converteu WAV, FLAC, OGG, WMA e MP3 gerados para PCM mono de 16 kHz, 5/5. Deslocamento de 500 ms recuperado e par diferente rejeitado.
- Em 24 misturas sintéticas com âncoras fornecidas e quantizadas, a mediana SI-SDR foi −3,593 dB na entrada, −6,475 dB na subtração sem alinhar, 6,890 dB após alinhar e subtrair, 1,588 dB com máscara espectral alinhada e 6,867 dB com subtração alinhada e ganho ajustado. O ajuste de ganho não melhorou a mediana. A métrica mede separação, não reconhecimento de letras. Não extrapolar para hinos reais.
- Não há ganho individual isolado para ONNX Runtime ou para o modelo de transcrição, usados como infraestrutura comum.

## Triagem de ferramentas

| Área | Decisão |
|---|---|
| LLM local | llama.cpp reservado para texto local em máquina com modelo verificado. Ollama e LM Studio seriam camadas adicionais. vLLM e SGLang ficam para demanda de servidor. WebLLM, MLC e Transformers.js só para navegador ou celular. |
| Documentos | FTS5 e difflib cobrem a busca inicial. RapidFuzz para avaliar em coleções maiores. Tesseract primeiro. PaddleOCR, docTR e Surya aguardam exemplos difíceis. |
| Áudio | Manter Faster-Whisper, UVR-MDX, ONNX Runtime e FFmpeg no ensaio. Comparar whisper.cpp, sherpa-onnx e stable-ts antes de adotar. |
| Integração | MCP e fluxos visuais ficam em pesquisa. Sem nova camada de agentes ou serviço de hospedagem para uma consulta local. |
| Outros projetos | Síntese de voz, imagem, visão, interpretabilidade e treinamento foram separados por finalidade no catálogo. Inspeção de aplicativos é manual. Fontes de tendências são sugestões sem coleta recorrente. |

Fontes técnicas consultadas: [SQLite](https://sqlite.org/fts5.html), [Tesseract](https://tesseract-ocr.github.io/tessdoc/ImproveQuality.html), [ONNX Runtime](https://onnxruntime.ai/docs/performance/model-optimizations/quantization.html), [whisper.cpp](https://github.com/ggml-org/whisper.cpp), [sherpa-onnx](https://github.com/k2-fsa/sherpa-onnx), [stable-ts](https://github.com/jianfch/stable-ts), [RapidFuzz](https://github.com/rapidfuzz/RapidFuzz).

## Provas com gravações reais

[V102 Harpa 3](https://github.com/jabesguitar/Lyravoxen/actions/runs/50194814522) falhou antes da inferência. Duas execuções, quatro timeouts de 45 s no host das gravações. A V100 anterior permanece a referência gospel. O [inventário V103](https://github.com/jabesguitar/Lyravoxen/actions/runs/50195358748) passou. O [primeiro controle MEC](https://github.com/jabesguitar/Lyravoxen/actions/runs/50195563969) detectou deriva instável. O [segundo controle MEC](https://github.com/jabesguitar/Lyravoxen/actions/runs/50195727651) manteve o bloqueio do relógio e executou reconhecimento sem fornecer a letra ao modelo. Quatro recortes sobrepostos de 30 s, sempre com o mesmo Faster-Whisper small em CPU.

| Método | Frases exatas em consenso | Recortes com acerto |
|---|---|---|
| Original | 0/4 | 0/4 |
| Subtração com atraso da introdução | 1/4 | 3/4 |
| Máscara espectral a 65% | 0/4 | 0/4 |
| Máscara espectral integral | 1/4 | 2/4 |
| Instrumental negativo | 0 falsas | 0/4 |

Ambas as rotas positivas localizaram apenas a quarta frase com início mediano estimado em 42,46 s. Zero frase adicional sobre V99. Não validar o tempo por concordância do mesmo modelo. Recomendação de economia: manter subtração como primeira experiência quando a introdução for compatível. Não executar as duas máscaras por padrão. O ganho temporal sintético não valida o relógio real. Estado 5/9. Sem nova janela programada.

## Inventário por finalidade

Cada opção em estudo tem ganho não medido neste lote. O roteador mantém essas opções separadas das ferramentas exercitadas. “Laboratório” inclui bibliotecas de apoio, sem atribuir ganho individual quando duas tecnologias operaram juntas.

| Finalidade | Laboratório | Em estudo ou uso manual |
|---|---|---|
| sincronismo | FastSync VozGuia, FFmpeg, faster-whisper, ONNX Runtime, UVR-MDX, SciPy, NumPy | Whisper, whisper.cpp, stable-ts, sherpa-onnx, WhisperX, Demucs |
| documentos | SQLite FTS5, difflib, Tesseract, pdftotext | PaddleOCR, docTR, Surya, RapidFuzz, LangChain, LlamaIndex, Haystack |
| audio | FFmpeg | — |
| modelos | — | llama.cpp, Ollama, LM Studio, vLLM, SGLang, MLC-LLM, WebLLM, Transformers.js, Open WebUI |
| fluxos | — | LangGraph, CrewAI, AutoGen, OpenAI Agents SDK, MCP, Dify, Flowise, n8n, Langflow |
| narracao | — | Piper, Coqui/XTTS, Kokoro |
| visao | — | ComfyUI, Stable Diffusion WebUI Forge, diffusers, SAM, YOLO, MediaPipe |
| inspecao | — | TransformerLens, nnsight, SAELens, Neuronpedia, Netron, GGUF viewer, safetensors viewer |
| manual | — | mitmproxy, Burp, HTTP Toolkit, jadx, apktool, Frida, Ghidra, Cutter/Rizin |
| treino | — | Unsloth, Axolotl, LLaMA-Factory, PEFT/LoRA, Hugging Face Hub, Datasets, Spaces, Ray, DeepSpeed, Lightning, Distilabel, Argilla |
| pesquisa | — | GitHub Trending, Hugging Face Trending, arXiv, Daily Papers, Awesome lists, Product Hunt, Show HN |
