# Lyravoxen • inventário de engenharia V112

17/12/2026, Fortaleza. JABESENGINE e FastSync VozGuia. Esta revisão não executou testes, instalações, downloads de modelos, assinaturas nem pesquisa recorrente. O marco funcional permanece em 5/9.

## Como ler as 199 entradas

São 73, 90 e 36 menções nas três mensagens, com repetições. O agrupamento segue as famílias apresentadas pelo operador. Por exemplo, PEFT/LoRA e Coqui/XTTS contam uma vez cada. As listas Awesome foram agrupadas e os dois formatos de visualizador foram separados. A consulta topic:llm e as fontes de tendências são entradas de pesquisa. Não é uma contagem de pacotes instalados.

- **Uso anterior** indica evidência histórica e não uma execução nesta revisão. Ganhos compartilhados não devem ser somados.
- **Adaptador novo** indica código escrito, sem prova de disponibilidade local, compatibilidade ou precisão. Nenhum dos ganhos desses adaptadores foi medido.
- **Intercâmbio** aceita arquivos convertidos ou exportados. Não instala o programa de origem.
- **Pesquisa** registra uma fonte ou referência indireta e uma decisão. **Dados** identifica acervo, não treino. **Família** evita atribuição dupla.
- **Reserva** registra triagem de finalidade, sem afirmar que houve pesquisa individual ou uso. As reservas entram na seleção por assunto do [roteador](../tools/jabesengine/capability_router.py). Não ativam downloads, automações ou serviços.

## Leitura rápida

O processamento PT-BR recebeu cinco opções de reconhecimento CTC, duas opções de pronúncia com backend comum e dois caminhos de alinhamento forçado da lista nova. Um adaptador adicional para Qwen3-ForcedAligner foi incluído fora dessa contagem. Somente um modelo CTC por vez. As quatro opções alternativas ao APT precisam de exportação local compatível. A disponibilidade de um modelo no Hugging Face não significa que a pasta publicada já esteja nesse formato.

[Guia técnico da nova integração](VOZGUIA_PTBR_V112.md) · [Evidências V104](FASTSYNC_VOZGUIA_V104.md) · [Evidências V111](FASTSYNC_VOZGUIA_V111.md)

## Três programas consultados à parte

| Programa | Antes da V112 | Código novo | Operação confirmada |
|---|---|---|---|
| [Magnitude](https://github.com/magnitudedev/browser-agent) | Candidato de navegador | Identificação local de pacotes npm no projeto indicado | Não |
| [Open WebUI](https://docs.openwebui.com/) | Reserva no catálogo | Detecção e consulta local explícita de IDs de modelos, sem inferência | Não |
| [Locally Uncensored](https://github.com/PurpleDoubleD/locally-uncensored) | Sem referência encontrada no motor consultado | Registro e detecção de arquivo ou executável configurado | Não |

O inventário não inspeciona o Windows do operador remotamente. A presença de um executável não certifica versão, configuração, serviço ou modelo. Nenhum desses três é responsável pelo alinhamento vocal.

## Lista 1 • Execução local e engenharia geral (73)

| Nº | Entrada | Área | Estado | Evidência ou decisão |
|---|---|---|---|---|
| 1 | [llama.cpp](https://github.com/ggml-org/llama.cpp) | Execução local | Pesquisa | Modelo de texto local, sem autoridade sobre marcações. |
| 2 | Ollama | Execução local | Reserva | Detecção de binário, servidor não iniciado. |
| 3 | LM Studio | Execução local | Reserva | Detecção do CLI lms, sem iniciar inferência. |
| 4 | vLLM | Execução local | Reserva | Uso futuro por assunto. Ganho não medido. |
| 5 | SGLang | Execução local | Reserva | Uso futuro por assunto. Ganho não medido. |
| 6 | MLC-LLM | Execução local | Reserva | Uso futuro por assunto. Ganho não medido. |
| 7 | WebLLM | Execução local | Reserva | Uso futuro por assunto. Ganho não medido. |
| 8 | [Transformers.js](https://github.com/huggingface/transformers.js) | Execução local | Pesquisa | Navegador. |
| 9 | [ONNX Runtime](https://onnxruntime.ai/docs/performance/model-optimizations/quantization.html) | Execução local | Uso anterior | Execução do separador UVR. Sem ganho isolado do runtime. |
| 10 | LangChain | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 11 | LlamaIndex | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 12 | Haystack | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 13 | LangGraph | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 14 | CrewAI | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 15 | AutoGen | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 16 | OpenAI Agents SDK | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 17 | MCP | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 18 | Dify | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 19 | Flowise | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 20 | n8n | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 21 | Langflow | Apps e agentes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 22 | [Open WebUI](https://docs.openwebui.com/) | Apps e agentes | Adaptador novo | Consulta opcional de IDs de modelos por GET local. Sem execução, instalação ou confirmação de inferência local. [Código](../tools/jabesengine/runtime_inventory.py) |
| 23 | [Whisper](https://github.com/openai/whisper) | Mídia e OCR | Família | Whisper foi empregado via faster-whisper. Sem segundo ganho atribuído ao pacote original. [Código](../tools/jabesengine/candidates/vozguia_local.py) |
| 24 | [faster-whisper](https://github.com/SYSTRAN/faster-whisper) | Mídia e OCR | Uso anterior | V106, 0/6 linhas no bruto, 1/6 após UVR em um recorte. Zero aprovadas. Sem medição isolada do reconhecedor. [Código](../tools/jabesengine/candidates/vozguia_local.py) |
| 25 | [whisper.cpp](https://github.com/ggml-org/whisper.cpp) | Mídia e OCR | Pesquisa | Avaliar para CPU. |
| 26 | Piper | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 27 | Coqui/XTTS | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 28 | Kokoro | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 29 | ComfyUI | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 30 | Stable Diffusion WebUI Forge | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 31 | diffusers | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 32 | [Tesseract](https://tesseract-ocr.github.io/tessdoc/ImproveQuality.html) | Mídia e OCR | Uso anterior | V111, 4/4 trocas em vídeo gerado. 4 chamadas em 16 quadros. Redução de 75% das chamadas por comparação de imagens. [Código](../tools/jabesengine/candidates/v111_caption.py) |
| 33 | PaddleOCR | Mídia e OCR | Reserva | Alternativa para texto difícil. |
| 34 | docTR | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 35 | Surya | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 36 | SAM | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 37 | YOLO | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 38 | MediaPipe | Mídia e OCR | Reserva | Uso futuro por assunto. Ganho não medido. |
| 39 | TransformerLens | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 40 | nnsight | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 41 | SAELens | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 42 | Neuronpedia | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 43 | Netron | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 44 | GGUF viewer | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 45 | safetensors viewer | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 46 | mitmproxy | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 47 | Burp | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 48 | HTTP Toolkit | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 49 | jadx | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 50 | apktool | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 51 | Frida | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 52 | Ghidra | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 53 | Cutter/Rizin | Inspeção | Reserva | Uso futuro por assunto. Ganho não medido. |
| 54 | Unsloth | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 55 | Axolotl | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 56 | LLaMA-Factory | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 57 | PEFT/LoRA | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 58 | Hugging Face Hub | Adaptação | Reserva | O código opcional de preparação do APT usa snapshot_download com revisão fixa. Download pendente. |
| 59 | Datasets | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 60 | Spaces | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 61 | Ray | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 62 | DeepSpeed | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 63 | Lightning | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 64 | Distilabel | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 65 | Argilla | Adaptação | Reserva | Uso futuro por assunto. Ganho não medido. |
| 66 | GitHub Trending | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 67 | GitHub topic:llm | Fontes | Reserva | Consulta de pesquisa guardada, sem varredura recorrente. |
| 68 | Hugging Face Trending | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 69 | arXiv | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 70 | Daily Papers | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 71 | Awesome lists | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 72 | Product Hunt | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |
| 73 | Show HN | Fontes | Reserva | Uso futuro por assunto. Ganho não medido. |

## Lista 2 • Música, vídeo, OCR e alinhamento (90)

| Nº | Entrada | Área | Estado | Evidência ou decisão |
|---|---|---|---|---|
| 1 | [LRCLIB](https://lrclib.net/docs) | letra | Uso anterior | V108, 0/3 combinações exatas de título e artista. Não transfere áudio. [Código](../tools/jabesengine/candidates/v108_lrc.py) |
| 2 | [Real-Time Lyrics Alignment (KAIST)](https://github.com/laurenceyoon/real-time-lyrics-alignment) | letra | Pesquisa | Método de fusão cromática e fonética. |
| 3 | [winterreise_rt](https://github.com/laurenceyoon/winterreise_rt) | letra | Pesquisa | Base para avaliação, não é motor. |
| 4 | [lyrics-aligner](https://github.com/schufo/lyrics-aligner/blob/main/README.md) | letra | Pesquisa | Pesquisa para letra cantada, sem qualificação PT-BR. |
| 5 | lyric-align | letra | Reserva | Repositório específico a confirmar. |
| 6 | [WhisperX](https://github.com/m-bain/whisperX) | letra | Uso anterior | V85, 11/11 palavras forçadas e só 1/11 acima do corte. Negativo 2/10. Sem aprovação. |
| 7 | whisper-timestamped | letra | Reserva | Uso futuro por assunto. Ganho não medido. |
| 8 | [stable-ts](https://github.com/jianfch/stable-ts) | letra | Pesquisa | Ajuste de tempos. |
| 9 | [Montreal Forced Aligner](https://montreal-forced-aligner.readthedocs.io/en/latest/user_guide/workflows/alignment.html) | letra | Adaptador novo | Comando align_one para pacotes locais compatíveis com essa interface. Modelo acústico português e dicionário brasileiro são componentes diferentes. [Código](../tools/jabesengine/candidates/v112_forced.py) |
| 10 | Wav2Karaoke | letra | Reserva | Nome exato a confirmar antes de executar. |
| 11 | [wav2vec 2.0](https://huggingface.co/caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese/blob/main/README.md) | letra | Adaptador novo | Família dos cinco adaptadores CTC, sem ganho adicional contabilizado. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 12 | Low-Resource Audio-to-Lyrics Alignment | letra | Reserva | Linha de pesquisa, sem implementação específica identificada. |
| 13 | lrcup | letra | Reserva | Outro cliente não amplia a base consultada. |
| 14 | lrclibapi | letra | Reserva | Mesma fonte LRCLIB, sem ganho adicional demonstrado. |
| 15 | lrclib-api | letra | Reserva | Mantido como alternativa à consulta direta. |
| 16 | Spleeter | separacao | Reserva | Separador alternativo a UVR e Demucs, comparar somente com o mesmo controle. |
| 17 | [Demucs (HT-Demucs)](https://github.com/facebookresearch/demucs/blob/main/README.md?plain=1) | separacao | Uso anterior | Histórico V70, MUSDB recuperou 4 de 28 casos adicionais no conjunto avaliado. Não representa acerto de letras gospel. |
| 18 | [DTW](https://librosa.org/doc-playground/latest/generated/librosa.sequence.dtw.html) | partitura | Uso anterior | 0/24 com faixas recortadas. Ensaio sintético V107, implementação NumPy e SciPy. [Código](../tools/jabesengine/candidates/v107_chroma.py) |
| 19 | [Subsequence DTW](https://librosa.org/doc-playground/latest/generated/librosa.sequence.dtw.html) | partitura | Uso anterior | 5/24 sem compensar o tom. Ensaio sintético V107, implementação NumPy e SciPy. [Código](../tools/jabesengine/candidates/v107_chroma.py) |
| 20 | Smith-Waterman | partitura | Uso anterior | MEC, um trecho adicional parcial. Sem frase exata adicional sobre a referência anterior. [Código](../tools/jabesengine/candidates/v105_follow.py) |
| 21 | [OTI (Optimal Transposition Index)](https://librosa.org/doc-playground/latest/generated/librosa.sequence.dtw.html) | partitura | Uso anterior | 24/24 com Subsequence DTW, +19. OTI com DTW integral sozinho permaneceu 0/24. Ensaio sintético V107, implementação NumPy e SciPy. [Código](../tools/jabesengine/candidates/v107_chroma.py) |
| 22 | [Matchmaker](https://github.com/pymatchmaker/matchmaker) | partitura | Pesquisa | Acompanhamento em tempo real. |
| 23 | ConcertCue | partitura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 24 | [Online Time Warping (OLTW)](https://github.com/pymatchmaker/matchmaker) | partitura | Pesquisa | Correção temporal progressiva. |
| 25 | TA-DTW | partitura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 26 | Intervalgram | partitura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 27 | Audiveris | partitura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 28 | [librosa](https://librosa.org/doc-playground/latest/generated/librosa.sequence.dtw.html) | partitura | Pesquisa | DTW de referência. Medição local usa implementação própria. |
| 29 | Essentia | partitura | Reserva | Dependência declarada em laboratório V56. Sem contribuição isolada. |
| 30 | madmom | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 31 | CREPE | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 32 | ChordMini | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 33 | Chord-CNN-LSTM | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 34 | Deep Chroma Extractor | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 35 | Sheet Sage | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 36 | chorder | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 37 | All-In-One Music Structure Analyzer | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 38 | Beat-Transformer | estrutura | Reserva | Uso futuro por assunto. Ganho não medido. |
| 39 | [Basic Pitch](https://github.com/spotify/basic-pitch) | estrutura | Uso anterior | Há execução anterior de CI. Nenhum ganho de frases atribuído ao detector de notas. |
| 40 | [faster-whisper](https://github.com/SYSTRAN/faster-whisper) | locutor | Uso anterior | V106, 0/6 linhas no bruto, 1/6 após UVR em um recorte. Zero aprovadas. Sem medição isolada do reconhecedor. [Código](../tools/jabesengine/candidates/vozguia_local.py) |
| 41 | pyannote.audio | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 42 | ECAPA-TDNN | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 43 | SpeechBrain | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 44 | Streaming Sortformer | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 45 | NeMo | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 46 | Diart | locutor | Reserva | Uso futuro por assunto. Ganho não medido. |
| 47 | Silero VAD | locutor | Reserva | Possível economia em trechos sem voz. Não remover pausas do relógio original. |
| 48 | [Whisper](https://github.com/openai/whisper) | locutor | Família | Whisper foi empregado via faster-whisper. Sem segundo ganho atribuído ao pacote original. [Código](../tools/jabesengine/candidates/vozguia_local.py) |
| 49 | [Qwen3-ASR](https://github.com/QwenLM/Qwen3-ASR) | locutor | Pesquisa | Separar ASR do adaptador Qwen3-ForcedAligner. |
| 50 | wait-k | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 51 | Monotonic Multihead Attention (MMA) | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 52 | ITST | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 53 | fairseq SimulST | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 54 | [Whisper-Streaming (whisper_streaming)](https://github.com/ufal/whisper_streaming) | simultaneo | Pesquisa | Consenso em fluxo. |
| 55 | SimulStreaming | simultaneo | Reserva | Streaming de fala após validar frases em canto. |
| 56 | AlignAtt | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 57 | AlignAtt4LLM | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 58 | WhisperLiveKit | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 59 | NLLW | simultaneo | Reserva | Nome sem identificação segura. Não instalar por aproximação. |
| 60 | NLLB | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 61 | Voxtral | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 62 | speech-to-speech (liamdugan) | simultaneo | Reserva | Uso futuro por assunto. Ganho não medido. |
| 63 | [Tesseract](https://tesseract-ocr.github.io/tessdoc/ImproveQuality.html) | tela | Uso anterior | V111, 4/4 trocas em vídeo gerado. 4 chamadas em 16 quadros. Redução de 75% das chamadas por comparação de imagens. [Código](../tools/jabesengine/candidates/v111_caption.py) |
| 64 | screenpipe | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 65 | OmniParser | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 66 | OmniTool | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 67 | UI-TARS | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 68 | autoMate | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 69 | Qwen-VL | tela | Reserva | Visão local depende de modelo e memória. |
| 70 | Rewind / Limitless | tela | Reserva | Sem captura de tela em segundo plano. |
| 71 | Microsoft Recall | tela | Reserva | Sem coleta de atividade do usuário. |
| 72 | Windows OCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 73 | OneOCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 74 | PaddleOCR | tela | Reserva | Alternativa para texto difícil. |
| 75 | EasyOCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 76 | [RapidOCR](https://github.com/rapidai/rapidocr) | tela | Pesquisa | OCR local alternativo. |
| 77 | TrOCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 78 | Keras-OCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 79 | doctr | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 80 | Surya OCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 81 | Umi-OCR | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 82 | ShareX | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 83 | Text-Grab | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 84 | NormCap | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 85 | tesseract.js | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 86 | Translumo | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 87 | RSTGameTranslation | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 88 | LunaTranslator | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 89 | Easydict | tela | Reserva | Uso futuro por assunto. Ganho não medido. |
| 90 | xrem | tela | Reserva | Grafia preservada sem inferir software. |

## Lista 3 • Fonética do português e canto (36)

| Nº | Entrada | Área | Estado | Evidência ou decisão |
|---|---|---|---|---|
| 1 | [caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese](https://huggingface.co/caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese/blob/main/README.md) | Fonemas e texto | Adaptador novo | Primeira opção PT-BR. IPA sem confundir dígrafos com letras. Revisão e SHA-256 fixados. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 2 | [Brazilian_Portuguese_Quick_APT](https://huggingface.co/caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese/blob/main/README.md) | Fonemas e texto | Pesquisa | Scripts e dados referenciados pelo autor. Não contar como segundo modelo. Repositório direto indisponível nesta consulta. |
| 3 | [facebook/wav2vec2-lv-60-espeak-cv-ft](https://huggingface.co/facebook/wav2vec2-lv-60-espeak-cv-ft/blob/main/tokenizer_config.json) | Fonemas e texto | Adaptador novo | Alternativa multilíngue. Exige G2P pt-br explicitamente, vocabulário local compatível e pesos verificados. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 4 | [Edresson/wav2vec2-large-xlsr-coraa-portuguese](https://huggingface.co/Edresson/wav2vec2-large-xlsr-coraa-portuguese/blob/main/README.md) | Fonemas e texto | Adaptador novo | Primeira alternativa ortográfica brasileira. CTC de letras, não de fonemas. Requer pacote local compatível.  [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 5 | [lgris/wav2vec2-large-xlsr-coraa-portuguese-cv8](https://huggingface.co/lgris/wav2vec2-large-xlsr-coraa-portuguese-cv8) | Fonemas e texto | Adaptador novo | Comparativo com a variante CV8. CTC de letras, não de fonemas. Requer pacote local compatível.  [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 6 | [jonatasgrosman/wav2vec2-xls-r-1b-portuguese](https://huggingface.co/jonatasgrosman/wav2vec2-xls-r-1b-portuguese) | Fonemas e texto | Adaptador novo | Modelo maior, adiar em CPU modesta. CTC de letras, não de fonemas. Requer pacote local compatível.  [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 7 | [Whisper](https://github.com/openai/whisper) | Fonemas e texto | Família | Whisper foi empregado via faster-whisper. Sem segundo ganho atribuído ao pacote original. [Código](../tools/jabesengine/candidates/vozguia_local.py) |
| 8 | [Montreal Forced Aligner](https://montreal-forced-aligner.readthedocs.io/en/latest/user_guide/workflows/alignment.html) | Alinhamento PT-BR | Adaptador novo | Comando align_one para pacotes locais compatíveis com essa interface. Modelo acústico português e dicionário brasileiro são componentes diferentes. [Código](../tools/jabesengine/candidates/v112_forced.py) |
| 9 | [UFPAlign](https://github.com/falabrasil/ufpalign/blob/main/README.en.md) | Alinhamento PT-BR | Adaptador novo | CLI Kaldi e leitura de TextGrid. Necessita instalação Linux preparada e caminho de saída confirmado. [Código](../tools/jabesengine/candidates/v112_forced.py) |
| 10 | [EasyAlign](https://archive-ouverte.unige.ch/unige%3A18188) | Alinhamento PT-BR | Intercâmbio | Importação de TextGrid existente. EasyAlign não é executado pelo adaptador. [Código](../tools/jabesengine/candidates/v112_forced.py) |
| 11 | [ENIAC 2024](https://sol.sbc.org.br/index.php/eniac/article/download/33802/33593/#page=1) | Alinhamento PT-BR | Pesquisa | Artigo sobre segmentação com representação acústica e alinhamento. Não é um pacote instalado. |
| 12 | [WhisperX](https://github.com/m-bain/whisperX) | Alinhamento PT-BR | Uso anterior | V85, 11/11 palavras forçadas e só 1/11 acima do corte. Negativo 2/10. Sem aprovação. |
| 13 | [FalaBrasil G2P](https://github.com/falabrasil) | Pronúncia | Intercâmbio | Conversão G2P estudada. Exige IPA revisado em TSV, sem importação automática de alfabeto incompatível. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 14 | [dicts-br](https://github.com/falabrasil/dicts-br) | Pronúncia | Intercâmbio | Dicionário revisado, formato palavra TAB IPA. Sem ingestão bruta do repositório. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 15 | [annotator](https://github.com/falabrasil) | Pronúncia | Pesquisa | Anotação para referência humana futura. |
| 16 | [kaldi-br](X6) | Pronúncia | Pesquisa | Receitas de treino. UFPAlign demanda Kaldi, o que não significa que o kaldi-br tenha sido treinado. |
| 17 | [eSpeak NG](https://manpages.debian.org/unstable/espeak-ng/speak-ng.1.en.html) | Pronúncia | Adaptador novo | Conversão local de palavra pt-br em IPA, com preservação de acentos, cache e rejeição de símbolos desconhecidos. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 18 | [phonemizer](https://github.com/bootphon/phonemizer/blob/master/README.md) | Pronúncia | Adaptador novo | Interface Python alternativa para eSpeak, não conta como segunda opinião acústica. [Código](../tools/jabesengine/candidates/v112_ptbr.py) |
| 19 | [CORAA](https://arxiv.org/abs/2110.15731) | Dados | Dados | Fala brasileira espontânea e preparada. Sem download ou treinamento. |
| 20 | [Common Voice](https://commonvoice.mozilla.org/about) | Dados | Dados | Fala, conferir versão e termos de cada recorte. Sem download ou treinamento. |
| 21 | [CETUC](https://github.com/falabrasil/speech-datasets/blob/main/README.md) | Dados | Dados | A cessão ao LaPS foi descrita para pesquisa. Sem ingestão no aplicativo. Sem download ou treinamento. |
| 22 | [LaPS Benchmark](https://github.com/falabrasil/speech-datasets/blob/main/README.md) | Dados | Dados | Avaliação separada de dados de treino. Sem download ou treinamento. |
| 23 | [VoxForge](https://github.com/falabrasil/speech-datasets/blob/main/README.md) | Dados | Dados | Catálogo de fala, sem prova em canto. Sem download ou treinamento. |
| 24 | [Multilingual TEDx](https://www.openslr.org/100/) | Dados | Dados | Palestras multilíngues. Sem download ou treinamento. |
| 25 | [Multilingual LibriSpeech](https://www.openslr.org/94) | Dados | Dados | Audiolivros multilíngues. Sem download ou treinamento. |
| 26 | [speech-datasets](https://github.com/falabrasil/speech-datasets) | Dados | Dados | Índice de fontes de fala do FalaBrasil. Sem download ou treinamento. |
| 27 | [text-datasets](https://github.com/falabrasil/text-datasets) | Dados | Dados | Texto para vocabulário e normalização. Sem download ou treinamento. |
| 28 | [SOFA](https://github.com/qiuqiao/SOFA/blob/main/README.MD) | Canto | Pesquisa | Foco em canto, precisa de modelo e conjunto fonético compatíveis com PT-BR. |
| 29 | [HubertFA](https://github.com/wolfgitpr/HubertFA) | Canto | Pesquisa | Comparar HuBERT somente depois da linha de base local. |
| 30 | [SingAlign](https://github.com/zhengmidon/singaligner) | Canto | Pesquisa | Identidade exata pendente. singaligner é uma alternativa, não a confirmação do nome. |
| 31 | [STARS](https://github.com/BurAndBY/STARS) | Canto | Pesquisa | Referência para transcrição e anotação de canto. |
| 32 | [lyrics-aligner](https://github.com/schufo/lyrics-aligner/blob/main/README.md) | Canto | Pesquisa | Pesquisa para letra cantada, sem qualificação PT-BR. |
| 33 | [ALTA / MSTRE-Net](https://github.com/emirdemirel/ALTA/blob/master/README.md) | Canto | Pesquisa | ALTA localizado. Não atribuir resultado separado ao MSTRE-Net. |
| 34 | [LyricWhiz](https://github.com/zhuole1025/LyricWhiz) | Canto | Pesquisa | Combina reconhecedor e modelo de linguagem. Sem serviço pago e sem completar versos por suposição. |
| 35 | [mss-alt](https://github.com/jaza-syed/mss-alt) | Canto | Pesquisa | Repositório arquivado. Manter separação e reconhecimento já presentes. |
| 36 | [Demucs](https://github.com/facebookresearch/demucs/blob/main/README.md?plain=1) | Canto | Uso anterior | Histórico V70, MUSDB recuperou 4 de 28 casos adicionais no conjunto avaliado. Não representa acerto de letras gospel. |
