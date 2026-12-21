"""Deterministic capability selection for the JABESENGINE request dispatcher.
Selection only: does not launch scripts, external services or modify products.
"""
import re,unicodedata,json
from pathlib import Path
def normalize(text):
    return unicodedata.normalize("NFKD",text).encode("ascii","ignore").decode().lower()
# V30: research recommendations are separate from executable capabilities.
# Never treat a catalogue entry, subscription, or installed binary as authorization.
TOOL_CATALOG = [["voicestudio","audio","qualify","https://github.com/debpalash/VoiceStudio","Local features only; inspect license and dependencies; no cloud"],["appflowy","management","defer","https://github.com/AppFlowy-IO/AppFlowy","Duplicates current knowledge workspace"],["openproject","management","defer","https://www.openproject.org/community-edition/","Community self-host only; duplicates issue tracking"],["chatwoot","support","defer","https://www.chatwoot.com/open-source","Community only; Captain excluded"],["cap","desktop","qualify","https://github.com/CapSoftware/Cap","Local evidence only; no upload by default"],["arke","files","defer","https://github.com/Koimsurai/Arke","Assumed Windows explorer; identity ambiguous"],["hindsight","memory","qualify","https://github.com/HindsightAI/hindsight","Local model only; private storage; no external API"],["t3code","agents","qualify","https://t3.codes/","Orchestrator, not inference entitlement"],["freehand","agents","qualify","https://github.com/microsoft/FreeHand","Local or existing authorized entitlement only"],["strata","memory","qualify","https://github.com/kytheros/strata","Assumed MCP memory implementation; local SQLite only"],["magnitude","browser","qualify","https://github.com/magnitudedev/browser-agent","Local verified vision model; browser only"],["sculta","3d","defer","https://github.com/wrong-nebula/sculta","3D modelling unrelated"],["argus","orchestration","qualify","https://github.com/rla-labs/argus","Assumed Argus Agent; self-host and zero-cost model only"],["dsh-go","agents","defer","https://github.com/ccch1mneyyy/dsh-Go","Mobile remote client; no independent compute"],["orca","agents","qualify","https://github.com/stablyai/orca","Existing authorized workers only; no new paid plans"],["audio-separator","audio","qualify","https://github.com/nomadkaraoke/python-audio-separator","Verify individual model licenses, hashes and memory"],["sofa","audio","research","https://github.com/qiuqiao/SOFA","Portuguese singing model not verified"],["tifa","audio","research","https://github.com/openvpi/TIFA","Default pretrained language support excludes Portuguese"],["mvocaltoolkit","audio","research","https://github.com/Megageorgio/mVocalToolkit","Verify model languages and licenses separately"],["pywinauto","desktop","qualify","https://github.com/pywinauto/pywinauto","Windows UI fallback to existing FlaUI"],["dagu","orchestration","qualify","https://github.com/dagucloud/dagu","Local community runner, no paid console"]]
TOOL_CATALOG += [["herk-edit-kit","video","defer","https://github.com/nateherkai/herk-edit-kit","Caption validator ideas; video editing future; no paid agent"],["openfilm","video","defer","https://github.com/openfilm/openfilm","Local editor only; no paid model providers"],["openmontage","video","defer","https://github.com/OpenMontageInc/OpenMontage","Study FFmpeg and subtitle checks; exclude paid APIs"],["hyperframes","video","defer","https://github.com/heygen-com/hyperframes","Local rendering and transcription ideas; no need full editor"],["videocr","video","qualify","https://github.com/timminator/VideOCR","Local PaddleOCR mode only"],["paddleocr","video","qualify","https://github.com/PaddlePaddle/PaddleOCR","Local runtime and model license checks"],["tesseract","video","qualify","https://github.com/tesseract-ocr/tesseract","Local por OCR, explicit ROI, review only"],["subtitleyc","video","qualify","https://github.com/BambooYC123/SubtitleYC","Windows video caption review"],["parakeet-v3","audio","qualify","https://huggingface.co/nvidia/parakeet-tdt-0.6b-v3","Local model only, Portuguese speech not proof of singing"],["ffmpeg","video","qualify","https://ffmpeg.org/","Local media, no access bypass; distribution license audit"]]
TOOL_CATALOG += [["ffmpeg-whisper","audio","qualify","https://ffmpeg.org/ffmpeg-filters.html","Detect actual whisper filter and local verified model; keep existing ASR"],["ffmpeg-skill","video","qualify","https://github.com/kajisho5/ffmpeg-skill","Inspect commands; local ffmpeg/ffprobe, no unreviewed scripts"],["agent-browser","browser","qualify","https://github.com/vercel-labs/agent-browser","Local browser only; no access bypass, no paid cloud browser"],["everything-claude-code","agents","qualify","https://github.com/affaan-m/everything-claude-code","Use reviewed engineering patterns only, no paid model dependency"],["security-audit","security","qualify","https://github.com/cloudflare/security-audit-skill","Review owned code, bounded defensive scope"],["claude-bughunter","security","defer","https://github.com/elementalsouls/Claude-BugHunter","Defensive review only; no external scanning or paid inference"],["impeccable","design","defer","https://github.com/pbakaus/impeccable","Preserve approved Studio; future project audit only"],["taste-skill","design","defer","https://github.com/Leonxlnx/taste-skill","Future projects only, inspect license/dependencies"],["remotion","video","defer","https://www.remotion.dev/pricing","Free eligibility required; no paid fallback"],["skills-audit","security","qualify","https://github.com/incu6us/skills-audit","Static audit candidate; inspect before use"],["semgrep","security","qualify","https://github.com/semgrep/semgrep","Community local rules, no cloud scans"],["whisper-cpp-local","audio","qualify","https://github.com/ggml-org/whisper.cpp","Local model, reuse installed runtime; singing not established"]]
# Normalize explicit user labels without inferring ambiguous project identity.
ALIASES={"wisper ffmpeg":"ffmpeg-whisper","whisper ffmpeg":"ffmpeg-whisper","ffmpeg 8.0":"ffmpeg-whisper","ffmpegskill":"ffmpeg-skill","agentbrowser":"agent-browser","evarything claude code":"everything-claude-code","everything claude code":"everything-claude-code","secury audit":"security-audit","security audit":"security-audit","claude bughunter":"claude-bughunter","inpeccable":"impeccable","taste skill":"taste-skill"}
TOOL_CATALOG += [["music-lyrics-ctc","audio","qualify","https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc","MIT declared; actual Portuguese singing benchmark required"],["ctc-segmentation","audio","research","https://github.com/lumaku/ctc-segmentation","Align known words; reject unsupported forced matches"],["turbo-lyrics","audio","research","https://github.com/LoggeL/turbo-lyrics","Local CPU alignment patterns; verify code and model licenses"]]
TOOL_CATALOG += [["sylla-600m","audio","research","https://huggingface.co/radiant-lyrics/sylla-600m-v1","GPL-3.0 isolated evaluation only; 600M and Lockstep aligner; Portuguese unverified"],["mms-forced-aligner","audio","qualify","https://huggingface.co/MahmoudAshraf/mms-300m-1130-forced-aligner","CC-BY-NC-4.0; noncommercial lab only, Portuguese singing unverified; no automatic distribution"],["parangonar","audio","qualify","https://github.com/sildater/parangonar","Review offline alignment and repeat-aware methods, distinguish score and audio domains"],["matchmaker-score-following","audio","qualify","https://github.com/pymatchmaker/matchmaker","Local score following; test symbolic reference, repeats/skips; not lyric certification"]]
TOOL_CATALOG += [["qwen4","agents","qualify","https://github.com/QwenLM/Qwen4","Operator suggestion; local verified runtime or confirmed free service only"],["qwen3-8-omni","audio","research","https://qwen.ai/blog?id=qwen3.8-omni-flash","Music understanding; verify free access and audio capabilities before use"],["qwen-audio-3-1","audio","research","https://docs.qwencloud.com/changelog/models","Verify free entitlement and musical performance before use"]]
TOOL_CATALOG += [["ui-ux-pro-max","design","qualify","https://github.com/nextlevelbuilder/ui-ux-pro-max-skill","visual audit and future UI; pinned data only, no paid services or unreviewed execution"],["archify","design","qualify","https://github.com/tt-a1i/archify","read-only architecture diagnosis; pinned data only, no paid services or unreviewed execution"],["diagram-design","design","qualify","https://github.com/cathrynlavery/diagram-design","technical diagrams; pinned data only, no paid services or unreviewed execution"],["understand-anything","design","qualify","https://github.com/KnowifyLab/Understand-Anything","read-only codebase knowledge and integration diagnosis; pinned data only, no paid services or unreviewed execution"]]
ALIASES.update({"ui ux pro max":"ui-ux-pro-max","diagram design":"diagram-design","understand anything":"understand-anything","understard anything":"understand-anything"})
PRIORITIES=json.loads(Path(__file__).with_name('tool_priorities.json').read_text(encoding='utf-8'))
def classification(k):
    for tier,ids in PRIORITIES['operator'].items():
        if k in ids:return ('operator',tier)
    if k in PRIORITIES['proactive']['qualification']:return ('proactive','qualification')
    return ('existing','catalogue')
def research_candidates(text, sync=False):
    for label,identifier in ALIASES.items():
        if label in text:text += ' '+identifier
    groups=set()
    if re.search(r"\b(arquitetura|dependencias|diagrama\w*|mapa do codigo|compreender o codigo)\b",text):groups.add("architecture")
    if re.search(r"\b(seguranca|security|auditoria|vulnerabilidade\w*|bughunter)\b",text):groups.add("security")
    if re.search(r"\b(video\w*|legenda\w*|ocr|quadros|youtube)\b",text):groups.add("video")
    if sync or re.search(r"\b(transcri\w*|fonetica|voz|audio)\b",text):groups.add("audio")
    if re.search(r"\b(wpf|executavel|windows|teste\w* (?:visual|pratico|no aplicativo)|captura de tela)\b",text):groups.add("desktop")
    if re.search(r"\b(memoria|contextualiz\w*|continuidade|checkpoint)\b",text):groups.add("memory")
    if re.search(r"\b(agente\w*|harness|paralel\w*)\b",text):groups.add("agents")
    if re.search(r"\b(navegador|browser|automacao web)\b",text):groups.add("browser")
    if re.search(r"\b(fila|orquestr\w*|automacao noturna|executor|agend\w*)\b",text):groups.add("orchestration")
    return [dict(id=k,group=g,disposition=state,url=url,condition=condition,
                 execution_authorized=False,installed=False,paid_fallback=False,origin=classification(k)[0],priority=classification(k)[1])
            for k,g,state,url,condition in TOOL_CATALOG
            if re.search(r"(?<![\w-])"+re.escape(k)+r"(?![\w-])",text) or (g in groups and state!="defer") or ("architecture" in groups and k in {"archify","understand-anything","diagram-design"})]

# V103: keep executable local entry points separate from catalog suggestions.
CAT116=json.loads(Path(__file__).with_name("catalogo116.json").read_text(encoding="utf-8"))
def shortlist116(text,blocked):
    domains={"economia":"economia|tokens|logs","asr":"transcri|vozguia|canto|sincron",
             "memória":"memoria|exportacao","design":"design|layout","áudio":"audio|sincron|ffmpeg"}
    return [dict(**row,automatic_install=False,execution_authorized=False,paid_fallback=False)
            for row in CAT116 if row["estado"]!="identidade_pendente" and
            not (blocked and row["area"]=="design") and
            (re.search(r"(?<!\w)"+re.escape(normalize(row["nome"]))+r"(?!\w)",text)
            or re.search(domains.get(row["area"],r"(?!)"),text))]

LOCAL_TRACKS = {
  "ativacao_local":["ativar motores|ativacao local|tiktoken|o200k_base|praatio|silero vad",["activate119.py","tiktoken","o200k_base","praatio","Silero VAD"],[]],
  "revisao_cega":["revisao cega|marcacao independente|primeira estrofe",["review120.html","v120_review.py"],[]],
  "replica_privada":["replica|duplicar memoria|copia da memoria",["replica120.py"],[]],
  "economia_local":["economia|tokens|logs|headroom",["economy116.py"],[]],
  "memoria_privada":["jabesmemory|memoria|exportacao chatgpt",["ingest116.py","inbox116.py"],[]],
  "asr_controle":["nemotron|vozguia|sincron|canto",[],["Nemotron"]],

  "ptbr_fonemas": [
    "fonem|fonetic|g2p|vozguia|canto em portugues|sincron|pt.br|wav2vec|espeak|caiocrocha|coraa|edresson|jonatasgrosman|lgris",
    [],
    [
      "caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese",
      "Brazilian_Portuguese_Quick_APT",
      "facebook/wav2vec2-lv-60-espeak-cv-ft",
      "Edresson/wav2vec2-large-xlsr-coraa-portuguese",
      "lgris/wav2vec2-large-xlsr-coraa-portuguese-cv8",
      "jonatasgrosman/wav2vec2-xls-r-1b-portuguese",
      "Whisper",
      "eSpeak NG",
      "phonemizer",
      "FalaBrasil G2P",
      "dicts-br",
      "xphoneBR",
      "BRAPA",
      "ctc-segmentation"
    ]
  ],
  "ptbr_alinhamento": [
    "alinhamento|fonetic|ufpalign|\\bmfa\\b|textgrid|vozguia|sincron|portuguese_mfa|portuguese_brazil_mfa",
    [],
    [
      "Montreal Forced Aligner",
      "UFPAlign",
      "EasyAlign",
      "ENIAC 2024",
      "WhisperX",
      "Qwen3-ForcedAligner-0.6B",
      "annotator",
      "kaldi-br",
      "Praat TextGrid"
    ]
  ],
  "ptbr_dados": [
    "corpus|treinamento|datasets|base de fala",
    [],
    [
      "CORAA",
      "Common Voice",
      "CETUC",
      "LaPS Benchmark",
      "VoxForge",
      "Multilingual TEDx",
      "Multilingual LibriSpeech",
      "speech-datasets",
      "text-datasets"
    ]
  ],
  "vozes_cantadas": [
    "canto|musica|playback|vozguia|demucs|ht-demucs",
    [],
    [
      "SOFA",
      "HubertFA",
      "SingAlign",
      "STARS",
      "lyrics-aligner",
      "ALTA / MSTRE-Net",
      "LyricWhiz",
      "mss-alt",
      "Demucs"
    ]
  ],
  "programas_locais": [
    "magnitude|open[ -]?webui|locally[- ]uncensored|inventario local|app local",
    [],
    [
      "Magnitude",
      "Open WebUI",
      "Locally Uncensored"
    ]
  ],

  "letra": [
    "alinhamento de canto|letra|karaoke|lrc\\b",
    [
      "LRCLIB"
    ],
    [
      "Real-Time Lyrics Alignment (KAIST)",
      "winterreise_rt",
      "lyrics-aligner",
      "lyric-align",
      "WhisperX",
      "whisper-timestamped",
      "stable-ts",
      "Montreal Forced Aligner",
      "Wav2Karaoke",
      "wav2vec 2.0",
      "Low-Resource Audio-to-Lyrics Alignment",
      "lrcup",
      "lrclibapi",
      "lrclib-api"
    ]
  ],
  "separacao": [
    "separar voz|separacao vocal",
    [],
    [
      "Spleeter",
      "Demucs (HT-Demucs)"
    ]
  ],
  "partitura": [
    "partitura|tempo real|transposicao|tom musical|playback",
    [
      "DTW",
      "Subsequence DTW",
      "Smith-Waterman",
      "OTI (Optimal Transposition Index)"
    ],
    [
      "Matchmaker",
      "ConcertCue",
      "Online Time Warping (OLTW)",
      "TA-DTW",
      "Intervalgram",
      "Audiveris",
      "librosa",
      "Essentia"
    ]
  ],
  "estrutura": [
    "harmonia|melodia|estrutura musical",
    [],
    [
      "madmom",
      "CREPE",
      "ChordMini",
      "Chord-CNN-LSTM",
      "Deep Chroma Extractor",
      "Sheet Sage",
      "chorder",
      "All-In-One Music Structure Analyzer",
      "Beat-Transformer",
      "Basic Pitch"
    ]
  ],
  "locutor": [
    "locutor|fonetica|diarizacao",
    [
      "faster-whisper",
      "Silero VAD"
    ],
    [
      "pyannote.audio",
      "ECAPA-TDNN",
      "SpeechBrain",
      "Streaming Sortformer",
      "NeMo",
      "Diart",
      "Whisper",
      "Qwen3-ASR"
    ]
  ],
  "simultaneo": [
    "streaming|traducao simultanea|legendas? ao vivo",
    [],
    [
      "wait-k",
      "Monotonic Multihead Attention (MMA)",
      "ITST",
      "fairseq SimulST",
      "Whisper-Streaming (whisper_streaming)",
      "SimulStreaming",
      "AlignAtt",
      "AlignAtt4LLM",
      "WhisperLiveKit",
      "NLLW",
      "NLLB",
      "Voxtral",
      "speech-to-speech (liamdugan)"
    ]
  ],
  "tela": [
    "leitura de tela|ocr\\b|legenda de video",
    [
      "Tesseract"
    ],
    [
      "screenpipe",
      "OmniParser",
      "OmniTool",
      "UI-TARS",
      "autoMate",
      "Qwen-VL",
      "Rewind / Limitless",
      "Microsoft Recall",
      "Windows OCR",
      "OneOCR",
      "PaddleOCR",
      "EasyOCR",
      "RapidOCR",
      "TrOCR",
      "Keras-OCR",
      "doctr",
      "Surya OCR",
      "Umi-OCR",
      "ShareX",
      "Text-Grab",
      "NormCap",
      "tesseract.js",
      "Translumo",
      "RSTGameTranslation",
      "LunaTranslator",
      "Easydict",
      "xrem"
    ]
  ],
  "sincronismo": [
    "legenda|sincron|playback|transcri|acustic|vozguia|instrumental|fonetic|fastsync",
    [
      "FastSync VozGuia",
      "FFmpeg",
      "faster-whisper",
      "ONNX Runtime",
      "UVR-MDX",
      "SciPy",
      "NumPy"
    ],
    [
      "Whisper",
      "whisper.cpp",
      "stable-ts",
      "sherpa-onnx",
      "WhisperX",
      "Demucs"
    ]
  ],
  "documentos": [
    "document|ocr|pdf|digitaliz|memoria|buscar|pesquis|imagem com texto|rag\\b",
    [
      "SQLite FTS5",
      "difflib",
      "Tesseract",
      "pdftotext"
    ],
    [
      "PaddleOCR",
      "docTR",
      "Surya",
      "RapidFuzz",
      "LangChain",
      "LlamaIndex",
      "Haystack"
    ]
  ],
  "audio": [
    "converter audio|normalizar audio|extrair audio|mp3|wma",
    [
      "FFmpeg"
    ],
    []
  ],
  "modelos": [
    "llm|gguf|modelo local|inferencia|chat local",
    [],
    [
      "llama.cpp",
      "Ollama",
      "LM Studio",
      "vLLM",
      "SGLang",
      "MLC-LLM",
      "WebLLM",
      "Transformers.js",
      "Open WebUI"
    ]
  ],
  "fluxos": [
    "agente|orquestr|fluxo|automacao|conector",
    [],
    [
      "LangGraph",
      "CrewAI",
      "AutoGen",
      "OpenAI Agents SDK",
      "MCP",
      "Dify",
      "Flowise",
      "n8n",
      "Langflow"
    ]
  ],
  "narracao": [
    "narracao|sintese de voz|tts",
    [],
    [
      "Piper",
      "Coqui/XTTS",
      "Kokoro"
    ]
  ],
  "visao": [
    "gerar imagem|gerar video|visao computacional|segmentacao|detectar objeto",
    [],
    [
      "ComfyUI",
      "Stable Diffusion WebUI Forge",
      "diffusers",
      "SAM",
      "YOLO",
      "MediaPipe"
    ]
  ],
  "inspecao": [
    "interpretabilidade|pesos|inspecionar modelo|arquitetura de modelo",
    [],
    [
      "TransformerLens",
      "nnsight",
      "SAELens",
      "Neuronpedia",
      "Netron",
      "GGUF viewer",
      "safetensors viewer"
    ]
  ],
  "manual": [
    "interoperabilidade|engenharia reversa|auditar api",
    [],
    [
      "mitmproxy",
      "Burp",
      "HTTP Toolkit",
      "jadx",
      "apktool",
      "Frida",
      "Ghidra",
      "Cutter/Rizin"
    ]
  ],
  "treino": [
    "treinamento|fine.?tuning|lora\\b|curadoria",
    [],
    [
      "Unsloth",
      "Axolotl",
      "LLaMA-Factory",
      "PEFT/LoRA",
      "Hugging Face Hub",
      "Datasets",
      "Spaces",
      "Ray",
      "DeepSpeed",
      "Lightning",
      "Distilabel",
      "Argilla"
    ]
  ],
  "pesquisa": [
    "tendencia|prospectar|novas tecnologias|novas ferramentas",
    [],
    [
      "GitHub Trending","GitHub topic:llm",
      "Hugging Face Trending",
      "arXiv",
      "Daily Papers",
      "Awesome lists",
      "Product Hunt",
      "Show HN"
    ]
  ]
}


OPTIONAL_ADAPTERS = {
  "tela":["Text-Grab"],
  "ptbr_fonemas": [
    "caiocrocha/wav2vec2-large-xlsr-53-phoneme-portuguese",
    "facebook/wav2vec2-lv-60-espeak-cv-ft",
    "Edresson/wav2vec2-large-xlsr-coraa-portuguese",
    "lgris/wav2vec2-large-xlsr-coraa-portuguese-cv8",
    "jonatasgrosman/wav2vec2-xls-r-1b-portuguese",
    "eSpeak NG",
    "phonemizer"
  ],
  "ptbr_alinhamento": [
    "Montreal Forced Aligner",
    "UFPAlign",
    "Qwen3-ForcedAligner-0.6B",
    "Praat TextGrid"
  ],
  "programas_locais": [
    "Open WebUI"
  ]
}


def local_plan(text):
    text=re.sub(r"\btext[ -]?grab\b","text-grab",text)
    result = []
    for topic, (pattern, available, research) in LOCAL_TRACKS.items():
        if not (re.search(pattern, text) or any(
                re.search(r"(?<!\w)"+re.escape(normalize(tool))+r"(?!\w)",text)
                for tool in available+research)):
            continue
        entry = {"ativacao_local":"activate119.py","locutor":"activate119.py",
                 "replica_privada":"replica120.py","revisao_cega":"candidates/v120_review.py",
                 "economia_local":"economy116.py","memoria_privada":"inbox116.py",
                 "asr_controle":"candidates/v116_nemotron.py","ptbr_fonemas":"candidates/v112_ptbr.py",
                 "ptbr_alinhamento":"candidates/v112_forced.py",
                 "programas_locais":"runtime_inventory.py","audio":"local_project.py","documentos":"local_project.py",
                 "sincronismo":"candidates/vozguia_local.py",
                 "partitura":"candidates/v107_chroma.py","tela":"candidates/v111_caption.py",
                 "letra":"candidates/v108_lrc.py"}.get(topic)
        if topic=="tela" and "text-grab" in text:
            entry="textgrab118.py"
        result.append(dict(topic=topic,entry=entry,lab_tools=available,
                           integration_needs_validation=topic in {"tela","asr_controle","ptbr_fonemas","ptbr_alinhamento","programas_locais"},
                           optional_adapters=OPTIONAL_ADAPTERS.get(topic,[]),
                           research_only=[name for name in research if name not in OPTIONAL_ADAPTERS.get(topic,[])],
                           paid_fallback=False,
                           automatic_install=False,automatic_network=False))
    return result


# Creative project routes: activate a task plan automatically, not a third-party
# installer or paid inference. Keep music synthesis outside the live sync engine.
CREATIVE_MODULES = {
    "explainer-video": {
        "source": "https://github.com/doorlessai/explainer-video",
        "alternatives": ["https://motioncanvas.io/", "https://www.manim.community/"],
        "workflow": ["storyboard", "original visual design", "local render", "check duration and captions"],
        "runtime": "reviewed Node/Three.js/Canvas and FFmpeg",
    },
    "game-anything": {
        "source": "https://github.com/HKUDS/Game-Anything",
        "alternatives": ["https://phaser.io/", "https://godotengine.org/"],
        "workflow": ["rules and controls", "playable prototype", "playtest", "verify restart and input"],
        "runtime": "reviewed Node workspace or existing lightweight HTML/Canvas",
    },
    "ace-music": {
        "source": "https://github.com/ACE-Music/ACE-Music-V1-Flash",
        "alternatives": ["https://github.com/ACE-Music/ACE-Step-1.5"],
        "workflow": ["original music brief", "score or plan", "local synthesis if qualified", "verify audio"],
        "runtime": "qualified local ACE runtime; check RAM/VRAM and existing models",
    },
    "freefall": {
        "source": "https://github.com/walidboulanouar/freefall",
        "alternatives": ["existing FlaUI/Playwright", "https://github.com/pywinauto/pywinauto"],
        "workflow": ["select authorized app", "prefer existing deterministic controls", "inspect result"],
        "runtime": "Windows/Linux preview; no screen or voice sharing without explicit consent",
    },
}
def creative_plan(text, project=""):
    text=normalize(text); project=normalize(project)
    action=r"\b(?:cri\w*|faz\w*|fac\w*|desenvolv\w*|ger\w*|mont\w*|produz\w*|produzir|anim\w*|constru\w*|automatiz\w*|control\w*|test\w*|use|usar)\b"
    creating=bool(re.search(action,text))
    sync_project="lyravoxen" in project
    patterns={
        "explainer-video": r"\b(?:video explicativo|videos explicativos|video animado|animacao explicativa|motion graphics|motion design|video educativo)\b",
        "game-anything": r"\b(?:jogos?|games?|joguinho|gameplay|chutar bola)\b",
        "ace-music": r"\b(?:musica original|compor musica|criar musica|gerar musica|trilha sonora|jingle|compor uma musica|crie uma musica|gere uma musica|criar uma musica)\b",
        "freefall": r"\b(?:controlar (?:o |meu )?(?:computador|desktop|pc)|clicar na tela|controle por voz|automacao de desktop|automacao da interface)\b",
    }
    aliases={"explainer-video":r"\bexplainer[ -]video\b","game-anything":r"\bgame[ -]anything\b",
             "ace-music":r"\bace[ -]music\b","freefall":r"\bfree[ -]?fall\b"}
    plans=[]
    for name,config in CREATIVE_MODULES.items():
        if re.search(r"\b(?:nao (?:use|usar|ativar)|sem (?:usar|ativar))\s+(?:o |a )?"+aliases[name],text):
            continue
        explicit=bool(re.search(aliases[name],text))
        inferred=creating and bool(re.search(patterns[name],text))
        if not (explicit or inferred):
            continue
        # Project isolation: even an explicit creative request is a separate lab
        # output, never an active LYRAVOXEN timeline or player modification.
        if sync_project and not explicit and name!="freefall":
            continue
        plans.append(dict(id=name, **config, selected_automatically=True,
                          state="requires_qualified_runtime", scope="isolated_project",
                          execution_authorized=False, installed=False,
                          automatic_install=False, paid_fallback=False,
                          live_music_engine_modified=False))
    return plans

def route(request,project="",functional_accepted=False):
    s=normalize(request);p=normalize(project)
    # Explicit exclusions override lexical matches.
    excluded=bool(re.search(r"\b(?:sem (?:alterar|mudar|mexer n[oa]) (?:o |a )?(?:layout|design|interface)|nao (?:alter\w*|mud\w*|redesenh\w*) (?:o |a )?(?:layout|design|interface)|nao (?:ativar|usar) (?:o |as )?design)\b",s))
    design=bool(re.search(r"\b(design|redesign|redesenh\w*|layout|tipografia|paleta|identidade visual|interface visual|aparencia|visual|site|landing page|frontend|front-end|cartaz|banner|logo|ux|ui)\b",s))
    action=bool(re.search(r"\b(cri\w*|faz\w*|fac\w*|desenvolv\w*|melhor\w*|corrig\w*|correc\w*|mud\w*|alter\w*|redesenh\w*|redesign|audit\w*|refin\w*|ajust\w*|design|projet\w*)\b",s))
    sync=bool(re.search(r"\b(sincron\w*|playback\w*|instrumental\w*|melodia|harmonia|letras|acustic\w*)\b",s))
    capabilities=[]
    if sync:capabilities.append("audio-engine")
    if re.search(r"\b(bug|erro|falha|test\w*|compil\w*|program\w*|codigo|depur\w*)\b",s):capabilities.append("superpowers")
    if re.search(r"\b(agente\w*|harness|subagente\w*)\b",s):capabilities.extend(["deepseek-harness","gemlatch"])
    if re.search(r"\b(transcri\w*|reconhecimento de voz|ditado|fonetica)\b",s):capabilities.extend(["handy","whisper-cpp"])
    if re.search(r"\b(narracao|sintese de voz|text.to.speech|tts)\b",s):capabilities.append("chatterbox")
    if re.search(r"\b(download|baix\w*|extrair audio|importar audio)\b",s):capabilities.append("yt-dlp")
    if re.search(r"\b(navegador|browser|web scraping|automacao web)\b",s):capabilities.append("obscura")
    if re.search(r"\b(servidor|hospedagem|infraestrutura|oracle cloud)\b",s):capabilities.append("oracle-cloud")
    if re.search(r"\b(automacao|noturn\w*|fila|agend\w*)\b",s):capabilities.append("orchestration")
    is_design=design and action and not excluded
    blocked=is_design and "lyravoxen" in p and not functional_accepted
    if is_design and not blocked:capabilities.extend(["hallmark","impeccable","frontend-design"])
    selected=research_candidates(s,sync)
    if is_design and not blocked:
        selected += [x for x in research_candidates("ui-ux-pro-max") if x["id"] not in {y["id"] for y in selected}]
    return {"creative_plan":creative_plan(s,p),"catalog116":shortlist116(s,excluded or ("lyravoxen" in p and not functional_accepted)),"local_plan":local_plan(s),"research_candidates":selected,"capabilities":list(dict.fromkeys(capabilities)),"execution_policy":"local_or_verified_free_only","paid_fallback":False,"automatic_registration":False,"auto_schedule":False,"design_deferred":blocked,"execution_requires_runtime":True,"paid_services":False}
if __name__=="__main__":
    cases=[
      ("Crie um site para minha igreja","novo",False,True),
      ("Faça uma correção de design","novo",False,True),
      ("Melhore o layout do aplicativo","novo",False,True),
      ("Redesenhe a interface visual","Lyravoxen",False,False),
      ("Redesign do Lyravoxen","Lyravoxen",True,True),
      ("Avance no sincronismo dos playbacks sem alterar o layout","Lyravoxen",False,False),
      ("Corrija as letras e não altere o design","Lyravoxen",True,False),
      ("Automação noturna do motor","Lyravoxen",False,False),
      ("Crie um banner","novo",False,True),
      ("Audite a tipografia","novo",False,True),
    ]
    for prompt,project,accepted,expected in cases:
        r=route(prompt,project,accepted)
        assert ("hallmark" in r["capabilities"])==expected,(prompt,r)
        assert not r["paid_services"]
    extra=[
       ("Corrija a falha do programa","superpowers"),("Use agentes de automação","deepseek-harness"),
       ("Transcrição de voz","whisper-cpp"),("Crie uma narração","chatterbox"),
       ("Importar áudio autorizado","yt-dlp"),("Automação web no navegador","obscura"),
       ("Crie um servidor","oracle-cloud")]
    for prompt,expected in extra:
        r=route(prompt,"novo",False)
        assert expected in r["capabilities"],(prompt,r)
        assert not r["paid_fallback"] and not r["automatic_registration"] and not r["auto_schedule"]
    checks=[
      ("sincronismo instrumental",{"voicestudio","audio-separator","sofa","tifa","mvocaltoolkit"}),
      ("teste pratico no aplicativo Windows",{"cap","pywinauto"}),
      ("memoria e continuidade",{"hindsight","strata"}),
      ("agentes paralelos",{"t3code","freehand","orca"}),
      ("automacao web no navegador",{"magnitude"}),
      ("fila de executor",{"argus","dagu"}),
      ("arke sculta dsh-go",{"arke","sculta","dsh-go"}),
      ("appflowy openproject chatwoot",{"appflowy","openproject","chatwoot"}),
      ("sincronismo sem alterar o layout",{"voicestudio"}),
    ]
    for prompt,expected in checks:
        r=route(prompt,"Lyravoxen")
        c=r["research_candidates"]
        assert expected <= {x["id"] for x in c},(prompt,c)
        assert all(not x["execution_authorized"] and not x["installed"] and not x["paid_fallback"] for x in c)
        assert not r["paid_fallback"] and not r["auto_schedule"] and not r["automatic_registration"]
    assert len({x[0] for x in TOOL_CATALOG})==57
    assert not route("olá","Lyravoxen")["research_candidates"]
    assert not set(x[0] for x in TOOL_CATALOG)&set(route("agentes paralelos","Lyravoxen")["capabilities"])
    for prompt,expected in [("extrair letras do video",{"tesseract","ffmpeg","videocr","paddleocr","subtitleyc"}),("herk-edit-kit openfilm openmontage hyperframes",{"herk-edit-kit","openfilm","openmontage","hyperframes"}),("transcricao vocal",{"parakeet-v3"})]:
        r=route(prompt,"Lyravoxen")
        assert expected <= {x["id"] for x in r["research_candidates"]}
        assert all(not x["execution_authorized"] and not x["paid_fallback"] for x in r["research_candidates"])
    for prompt,expected in [("Wisper FFmpeg 8.0 FFmpegSkill",{"ffmpeg-whisper","ffmpeg-skill"}),("AgentBrowser Evarything Claude code",{"agent-browser","everything-claude-code"}),("Inpeccable Taste Skill Remotion",{"impeccable","taste-skill","remotion"}),("Secury audit Claude bughunter",{"security-audit","claude-bughunter","semgrep","skills-audit"})]:
        r=route(prompt,"Lyravoxen")
        assert expected <= {x["id"] for x in r["research_candidates"]},(prompt,r)
        assert all(not x["execution_authorized"] and not x["installed"] and not x["paid_fallback"] for x in r["research_candidates"])
    p=route("Wisper FFmpeg 8.0 Security audit HyperFrames","Lyravoxen")["research_candidates"]
    idx={x["id"]:x for x in p}
    assert idx["ffmpeg-whisper"]["priority"]=="high" and idx["hyperframes"]["priority"]=="future" and idx["security-audit"]["priority"]=="complementary"
    p=route("sincronismo instrumental","Lyravoxen")["research_candidates"]
    assert all(x["origin"]=="proactive" and x["priority"]=="qualification" for x in p if x["id"] in {"music-lyrics-ctc","ctc-segmentation","turbo-lyrics"})
    assert all(not x["execution_authorized"] and not x["paid_fallback"] for x in p)
    assert "anatomy" in PRIORITIES["unresolved"] and all(x[0]!="anatomy" for x in TOOL_CATALOG)
    new=route("sincronismo instrumental","Lyravoxen")["research_candidates"]
    assert {"sylla-600m","mms-forced-aligner","parangonar","matchmaker-score-following"} <= {x["id"] for x in new if x["origin"]=="proactive" and x["priority"]=="qualification" and not x["execution_authorized"]}
    assert classification("qwen4")==("operator","high") and classification("qwen3-8-omni")==("proactive","qualification")
    assert {"archify","understand-anything","diagram-design"} <= {x["id"] for x in route("diagnosticar arquitetura","Lyravoxen")["research_candidates"]}
    assert "ui-ux-pro-max" in {x["id"] for x in route("crie um site com design","novo")["research_candidates"]}
    assert "ui-ux-pro-max" not in {x["id"] for x in route("redesenhe o layout","Lyravoxen")["research_candidates"]}
    assert all(not x["execution_authorized"] for x in route("Ui UX pro Max archify Diagram Design understard anything","Lyravoxen")["research_candidates"])
    print("JABESENGINE_INTENT_ROUTER 45/45 PASS; research only, no execution")
    def creative_ids(prompt, project="novo"):
        return {x["id"] for x in route(prompt,project)["creative_plan"]}
    creative_cases=[
        ("Crie um jogo de futebol para meu filho","novo",{"game-anything"}),
        ("Faça um joguinho de matemática","novo",{"game-anything"}),
        ("Crie um vídeo explicativo","novo",{"explainer-video"}),
        ("Produza uma animação explicativa","novo",{"explainer-video"}),
        ("Gere uma música original","novo",{"ace-music"}),
        ("Crie um jogo com trilha sonora","novo",{"game-anything","ace-music"}),
        ("Automatize o controle por voz","novo",{"freefall"}),
        ("Use Freefall","novo",{"freefall"}),
        ("Sincronizar letras de playback","Lyravoxen",set()),
        ("Gerar música","Lyravoxen",set()),
        ("Use ACE Music","Lyravoxen",{"ace-music"}),
        ("Não usar Freefall","novo",set()),
        ("Explainer Video Game-Anything ACE Music Freefall","novo",set(CREATIVE_MODULES)),
        ("Olá","novo",set()),
    ]
    for prompt,project,expected in creative_cases:
        assert creative_ids(prompt,project)==expected,(prompt,creative_ids(prompt,project))
        assert all(not row["execution_authorized"] and not row["automatic_install"] and
                   not row["paid_fallback"] and not row["live_music_engine_modified"]
                   for row in route(prompt,project)["creative_plan"])
    print("JABESENGINE_CREATIVE_ROUTER 14/14 PASS; automatic selection only")


