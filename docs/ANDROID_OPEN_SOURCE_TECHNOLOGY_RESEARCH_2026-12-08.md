# Pesquisa tecnológica Android/DeX — 08/12/2026

## Objetivo

Selecionar tecnologias de sincronização musical local, inferência IA no dispositivo e desktop externo que respeitem: Android minSdk 23, dispositivos antigos, operação offline, baixo consumo, ausência de APIs pagas, ausência de root/Shizuku obrigatório e licenças compatíveis.

## 1. Reconhecimento/transcrição local — candidato prioritário

### whisper.cpp — MIT
- Repositório upstream: https://github.com/ggml-org/whisper.cpp
- README: https://github.com/ggml-org/whisper.cpp/blob/master/README.md
- Licença de software: MIT — https://github.com/ggml-org/whisper.cpp/blob/master/LICENSE
- O projeto declara suporte a Android, C/C++, CPU-only, ARM/NEON, quantização e API C.
- Decisão técnica: candidato para ASR/transcrição offline em Android via NDK/JNI, com modelos opcionais baixados pelo usuário e verificados por SHA-256. Não confundir ASR com forced alignment; whisper.cpp não resolve sozinho a marcação de tempo de cada palavra da letra já conhecida.
- Não embutir modelos grandes no APK. Criar perfis de modelo tiny/base quantizados e selecionar dinamicamente por RAM/CPU/armazenamento.

### Integração Android de referência
- https://github.com/ishizuki-tech/WhispersCpp-Android — exemplo Compose + JNI + CMake/NDK, licença MIT declarada pelo projeto.
- Usar apenas como referência de integração e testes; preferir upstream ggml-org/whisper.cpp como dependência principal para evitar fork abandonado.

## 2. Forced alignment PT-BR — candidato experimental, não aprovado

### wav2vec2-large-xlsr-53-portuguese
- Model card: https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese
- Licença declarada: Apache-2.0.
- Fine-tuning descrito com Common Voice 6.1 em português e áudio a 16 kHz; a revisão do repositório consultada contém pesos de aproximadamente 1,26 GB (e a pasta opcional de language model é ainda maior).
- É modelo de ASR de fala, não um alinhador treinado/validado para canto. Pode ser avaliado como fonte de emissões CTC para Viterbi, mas não deve ser considerado preciso em voz cantada sem corpus real, teste de refrões, backing vocals, ad-libs e anotações independentes.
- Decisão: não incluir no APK base. Manter como pacote opcional/experimental, quantificar modelo e validar consumo antes de recomendar em Moto G32 e aparelhos mais antigos.

### ONNX Runtime Mobile / NNAPI / XNNPACK
- Guia mobile: https://onnxruntime.ai/docs/tutorials/mobile/
- NNAPI: https://onnxruntime.ai/docs/execution-providers/NNAPI-ExecutionProvider
- Build Android: https://onnxruntime.ai/docs/build/android.html
- Documentação oficial descreve CPU como padrão, XNNPACK e NNAPI em Android; o ganho de NNAPI depende do modelo, operador e hardware. A documentação recomenda medir tamanho do binário/modelo, latência e consumo de energia, e avaliar quantização.
- Decisão: candidato para executar um modelo CTC convertido para ONNX, desde que a conversão preserve equivalência numérica e os operadores sejam suportados. Iniciar em CPU/XNNPACK; habilitar NNAPI como otimização opcional com fallback CPU. Não prometer aceleração em todo OEM.
- A NNAPI EP documenta Android 8.1+; isso não substitui testes em Android API 23 e nos aparelhos reais.

### Modelo de forced alignment que não será embarcado
- Modelo oficial convertido: https://huggingface.co/MahmoudAshraf/mms-300m-1130-forced-aligner — 300M parâmetros, 158 idiomas, licença CC-BY-NC-4.0; pesos publicados em torno de 1,26 GB.
- Export ONNX: https://huggingface.co/Project42/mms-300m-align — fp16 em torno de 632 MB, também CC-BY-NC-4.0. A própria ficha informa que os pesos derivam do modelo anterior.
- O código upstream ctc-forced-aligner (https://github.com/MahmoudAshraf97/ctc-forced-aligner) tem licença de código BSD, mas o checkpoint padrão MMS_FA é CC-BY-NC-4.0. O fork Deskpai (https://github.com/deskpai/ctc_forced_aligner) adiciona código sob DOSL-1.0; não incorporar esse fork.
- Decisão: não distribuir o modelo MMS_FA em produto comercial sem autorização específica do titular. O ONNX não remove a restrição da licença dos pesos. Não usar conversão/quantização como tentativa de contornar a licença.

## 3. DeX / monitor externo / multi-display

### APIs oficiais Android
- Presentation: https://developer.android.com/reference/android/app/Presentation
- DisplayManager: https://developer.android.com/reference/android/hardware/display/DisplayManager
- AOSP multi-window: https://source.android.com/docs/core/display/multi-window
- AOSP desktop windowing: https://source.android.com/docs/core/display/desktop-windowing
- Presentation existe desde API 17 e está disponível no minSdk 23 do projeto. É a base compatível para conteúdo em display secundário; DisplayManager permite descobrir displays de apresentação.
- Desktop windowing nativo evolui por versão e configuração OEM; não é garantido em todos os telefones, especialmente os mais antigos. Portanto, manter o shell DesktopWorkspace/DeX próprio e Presentation como fallback. Usar recursos nativos de desktop windowing quando detectados, sem depender deles para inicialização.
- Preservar mouse/teclado, hotplug, display removido, retomada, estado por display e layout adaptativo.

### Projetos comunitários avaliados
- Dextop: https://github.com/NarYuki/Dextop — GPL-3.0-or-later; Android 13+, e a própria documentação informa que a maioria dos dispositivos exige Android 14+ para desktop utilizável. Desde 1.5 inclui runtime de acesso privilegiado integrado, sem app/serviço externo obrigatório; root/Stellar/Shizuku são opções compatíveis, não requisitos universais. Ainda depende de APIs ocultas e comportamento OEM. Usar como referência de UX/diagnóstico, não como dependência nem fonte de código: licença GPL-3.0 e cobertura Android 13+ não atendem à base API 23.
- MagicDesk: https://github.com/mekhontsev/magicdesk — GPL-3.0; ARM64 Android 14+, managed Desktop Android 15+ e desktop nativo gerenciado usa Shizuku/provedor compatível/root. O console User/Linux pode funcionar sem esses privilégios, mas não é a base de shell DeX do Lyravoxen. Não incorporar código GPL-3.0 nem depender desses requisitos.
- XDesk: https://github.com/n2ray/xdesk — GPL-3.0; não exige root e explora fluxo phone-first/monitor externo, mas a documentação alerta que vídeo/áudio/input via Wi-Fi não são criptografados. Referência de UX apenas; não incorporar código GPL-3.0.
- FranCastLauncher: https://github.com/wochgn/FranCastLauncher — exige Shizuku para operações de lançamento cross-display. Pode servir de referência de UX, mas não como dependência de produção.
- Decisão: não importar launcher/desktop completo de terceiros. Reaproveitar conceitos públicos e APIs oficiais; manter o DeX do Lyravoxen independente.

## 4. Regras de seleção e medição

1. Todo engine/modelo tem versão, origem, licença, SHA-256, runtime, ABI e manifestos separados.
2. Download de modelo é opcional, explícito, retomável e validado; nunca bloquear o app sem modelo IA.
3. Separar ASR (transcrição) de forced alignment (temporização da letra conhecida).
4. Resultados acústicos começam em NeedsReview; nenhuma aprovação automática.
5. Medir APK/AAB, peso do modelo, pico de RAM, CPU, bateria, latência por minuto de áudio, taxa de falha e estabilidade térmica.
6. Executar baseline em CPU; avaliar NNAPI/XNNPACK por modelo/OEM e manter fallback.
7. Usar áudio autorizado e letra exata; não subir gravações/letras protegidas para GitHub.
8. Pesquisar e comparar implementações públicas antes de portar código; cumprir licenças e não copiar código proprietário.

## 5. Próximas provas de conceito

- POC-A: whisper.cpp Android JNI com modelo tiny/base quantizado opcional; transcrição local e benchmark em ARM64, com fallback de baixa memória.
- POC-B: converter modelo CTC PT-BR Apache-2.0 para ONNX e testar ONNX Runtime CPU/XNNPACK/NNAPI; confirmar igualdade de logits e latência.
- POC-C: Viterbi forced alignment com texto conhecido; testar áudio falado e cantado separadamente, mantendo NeedsReview.
- POC-D: hotplug USB-C/HDMI, mouse/teclado e múltiplos displays usando Presentation/DisplayManager em API 23–35; usar desktop windowing nativo somente quando o dispositivo oferecer suporte.
- Não promover qualquer POC a produção sem teste em aparelhos físicos e métricas reproduzíveis.


## Correção de fonte — verificação de licença do forced aligner
A referência correta é MahmoudAshraf/mms-300m-1130-forced-aligner, e não um pacote CoreML. O model card declara CC-BY-NC-4.0; o export ONNX Project42/mms-300m-align também declara CC-BY-NC-4.0 e ~632 MB. Ambos ficam fora da distribuição comercial sem permissão. Fontes verificadas em 08/12/2026:
- https://huggingface.co/MahmoudAshraf/mms-300m-1130-forced-aligner
- https://huggingface.co/Project42/mms-300m-align
- https://github.com/deskpai/ctc_forced_aligner


## Correção de compatibilidade de projetos DeX
A leitura atual dos READMEs mostrou que Dextop 1.5+ possui runtime privilegiado embutido e não exige necessariamente Shizuku/root, ao contrário da anotação preliminar. Ainda assim, requer Android 13+ (a maioria dos aparelhos Android 14+) e usa APIs ocultas/OEM, além de GPL-3.0-or-later. Portanto é referência de arquitetura/UX e diagnóstico, não dependência/código para a base Android API 23. MagicDesk e XDesk também são GPL-3.0; MagicDesk managed Desktop exige Android 15+ e acesso privilegiado, enquanto XDesk alerta que transporte Wi-Fi não é criptografado. Fontes verificadas:
- https://github.com/NarYuki/Dextop
- https://github.com/mekhontsev/magicdesk
- https://github.com/n2ray/xdesk
- https://github.com/wochgn/FranCastLauncher


## 6. Auditoria de motores de canto e alinhamento — novas fontes

### turbo-lyrics — referência principal para letra conhecida
- Repositório: https://github.com/LoggeL/turbo-lyrics
- Código MIT: https://github.com/LoggeL/turbo-lyrics/blob/main/LICENSE
- O projeto separa o caminho de referência (letra conhecida → CTC forced alignment direto, sem ASR) do caminho ASR (faster-whisper → CTC alignment). Isso corresponde ao fluxo mais importante do Lyravoxen: quando a letra já existe, medir quando cada palavra foi cantada, sem deixar o ASR reescrever a letra.
- O alinhador usa emissões CTC em 20 ms e Viterbi; token STAR absorve introduções, ad-libs, trechos instrumentais e repetições que não estão na letra. O score de retenção usa max(blank, token), para não penalizar vogais sustentadas em canto. As extremidades são aparadas pela última região vocal +80 ms e o gate rejeita alinhamentos ruins.
- Registro de modelos do projeto inclui PT-BR: jonatasgrosman/wav2vec2-large-xlsr-53-portuguese (Apache-2.0), mas o checkpoint é grande (aprox. 1,26 GB na revisão consultada) e treinado para fala; a precisão em canto PT-BR precisa ser medida.
- Benchmark publicado: 4:12 de musical ao vivo em alemão, vocal stem BS-RoFormer, Apple M5 Pro; caminho de referência 13,8 s / RTF 0,055. Não é benchmark Android nem PT-BR, portanto não usar como promessa de desempenho.
- O código de referência usa backpointers booleanos de T×N (15.000×3.000 ≈45 MB). A implementação Android deve preservar o algoritmo e bit-pack os backpointers (1 bit/célula, ≈5,6 MB), além de limitar frames/tokens e permitir cancelamento.
- Decisão: adotar o algoritmo/contrato como primeira POC de alinhamento com letra conhecida; reimplementar Kotlin/C++ e inferência ONNX, mantendo STAR, métricas e gate. Não embarcar Python/Torch/NumPy no APK base.

### mVocalToolkit — matriz de engines auditada
- Repositório MIT: https://github.com/Megageorgio/mVocalToolkit
- O toolkit é modular e declara licenças separadas por engine e por modelo. O catálogo deve ser tratado como fonte de metadados, nunca assumir que a licença MIT do toolkit cobre pesos.
- TIFA: engine MIT, alinhador treinado para fala e canto, escolha de pronúncia e self-check; runtime Python/Torch ~800 MB CPU-only no manifesto de engine. O catálogo atual lista modelos para zh/yue/ja/en e russo, sem PT-BR. É candidato de pesquisa/treino futuro, não dependência Android imediata.
- HubertFA: engine MIT, inferência ONNX, fonemas não lexicais/breath e alinhamento multilíngue; engine declara ~60 MB CPU-only de runtime, mas o modelo do catálogo zh/ja/en tem ~245 MB. Não foi encontrado modelo PT-BR no catálogo consultado. É candidato técnico se houver pacote PT-BR compatível.
- SOFA: engine MIT, singing-oriented, mas usa Torch; runtime ~700 MB CPU-only. O catálogo consultado não contém modelo PT-BR; manter como candidato de referência/treino, não base de aparelhos antigos.
- WhisperX: código BSD-2-Clause e runtime Python/Torch pesado; manter como referência Windows/qualidade, não copiar stack Python para Android.
- mRefinerModel: refinador de fronteiras pequeno, mas catálogo consultado só tem modelo russo de 7 MB. Pode ser etapa posterior se houver modelo PT-BR validado.
- MCFL: ONNX pequeno (~60 MB CPU runtime), segmenta fonemas sem letra; não substitui forced alignment da letra conhecida.
- Separation/audio-separator: engine MIT; pesos variam ~50–900 MB. A própria toolkit só separa quando explicitamente solicitado, pois separação pode piorar áudio limpo. No Android, considerar MDX rápido (~65 MB) como pacote opcional e nunca executar por padrão.

### Decisão técnica consolidada para Android
1. Letra conhecida: priorizar CTC Viterbi reference alignment inspirado em turbo-lyrics, com modelo PT-BR opcional e gate humano.
2. Letra desconhecida: ASR local separado (whisper.cpp NDK) para sugerir texto; usuário corrige antes de alinhar.
3. Canto difícil/duetos: pesquisar TIFA/SOFA/HuBERTFA e modelos PT-BR próprios; não prometer suporte enquanto não houver pesos/licença/benchmark.
4. Vocal separation: opcional e sob demanda; manter caminho direto quando stem vocal já existe.
5. Refinamento: etapa posterior, apenas depois de alinhamento confiável e modelo PT-BR licenciado.
6. Todas as saídas continuam NeedsReview até validação humana; os gates devem avaliar palavras faltantes, score baixo, proporção de tempo vocal coberta, offset de linha e drift.


### MCFL / WFL-ASR — apoio leve à segmentação vocal/fonética
- MCFL: https://github.com/Megageorgio/MCFL — engine MIT, ONNX, phoneme segmentation sem texto; catálogo mVocalToolkit lista modelos multi14 com português, incluindo tamanhos publicados de 0,8 MB, 6,4 MB e 13,9 MB. Pode ajudar a localizar fonemas/atividade vocal em aparelhos fracos, mas não substitui CTC forced alignment da letra conhecida. O catálogo consultado não declara licença individual para todos os pesos; confirmar antes de distribuição.
- WFL-ASR: https://github.com/MLo7Ghinsan/WFL-ASR — segmentação frame-level BIO sobre Whisper/WavLM, inclui português no pacote multi14, mas o engine usa Torch/Transformers e runtime estimado ~2,5 GB; não é adequado ao APK leve.
- Decisão: avaliar MCFL multi14 como pré-segmentador opcional de baixa memória somente após licença dos pesos e benchmark de canto PT-BR. Não usar WFL-ASR no caminho base de Android antigo.


## 7. Runtime ONNX / ASR Android — revisão oficial adicional (08/12/2026)

### ONNX Runtime Mobile
- Pacote oficial Kotlin/Java: `com.microsoft.onnxruntime:onnxruntime-android`, distribuído pelo Maven Central. Fonte: https://onnxruntime.ai/docs/install/
- O runtime Android oferece CPU como caminho padrão e pode usar XNNPACK ou NNAPI como Execution Providers. A documentação recomenda começar por CPU em modelos quantizados; para modelos não quantizados, experimentar XNNPACK; NNAPI só depois de benchmark por dispositivo/modelo. Fonte: https://onnxruntime.ai/docs/tutorials/mobile/
- NNAPI requer Android 8.1/API 27 ou superior; API 23–26 não pode depender de NNAPI e precisa manter CPU/XNNPACK fallback. A documentação alerta que partições não suportadas podem piorar o desempenho. Fonte: https://onnxruntime.ai/docs/execution-providers/NNAPI-ExecutionProvider
- O pacote Android pré-compilado inclui NNAPI; o provider precisa ser explicitamente registrado. XNNPACK também precisa ser registrado. Fontes: https://onnxruntime.ai/docs/build/eps.html e https://onnxruntime.ai/docs/execution-providers/Xnnpack-ExecutionProvider.html
- Decisão: não adicionar ainda a dependência ONNX Runtime ao APK base. Primeiro medir o tamanho AAB/APK por ABI e testar o modelo escolhido. Começar CPU e só habilitar XNNPACK/NNAPI em aparelhos onde os testes demonstrarem ganho sem regressão de precisão/temperatura.

### whisper.cpp — ASR local separado
- Repositório: https://github.com/ggml-org/whisper.cpp
- Exemplo Android C++ atual: https://github.com/ggml-org/whisper.cpp/tree/master/examples/whisper.android; o módulo nativo do exemplo declara minSdk 26. O exemplo Java legado declara minSdk 21: https://github.com/ggml-org/whisper.cpp/tree/master/examples/whisper.android.java. Não copiar minSdk/NDK de exemplos cegamente; o Lyravoxen permanece minSdk 23.
- Tamanhos oficiais dos modelos multilingual: tiny 75 MiB; base 142 MiB; small 466 MiB; medium 1,5 GiB; large 2,9 GiB. O exemplo oficial recomenda tiny/base para Android. Fonte: https://github.com/ggml-org/whisper.cpp/blob/master/models/README.md
- A página oficial de modelos quantizados lista tiny Q5_1 ~31 MB e base Q5_1 ~57 MB; são candidatos para download opcional, não ativos embutidos. Fonte: https://github.com/ggml-org/whisper.cpp/blob/master/examples/whisper.wasm/index-tmpl.html
- Decisão: whisper.cpp fica em módulo NDK opcional, apenas para sugerir transcrição quando a letra é desconhecida. Não é forced aligner e não deve substituir a letra fornecida pelo usuário. Toda transcrição segue NeedsReview. Verificar licença de cada modelo/peso e SHA-256 do arquivo exato antes de permitir download/uso.

### Gate de qualidade e distribuição
- Não existe modelo de canto PT-BR aprovado nesta revisão. O CTC Viterbi implementado é o algoritmo de alinhamento, não um modelo acústico.
- Catálogo de produção Android permanece vazio até existir: licença redistribuível explícita para os pesos, cobertura PT-BR, benchmark de canto (voz solo, backing vocal, dueto, ao vivo, instrumental), sample rate/frame step confirmados, SHA-256, requisito de RAM e validação humana.
- Não empacotar pesos no APK universal. Fazer download opcional para armazenamento privado, por ABI/variante quando aplicável, com manifest, hash, tamanho, TTL e rollback.
- Não incluir pesos CC-BY-NC, GPL ou com licença desconhecida. Conversão ONNX/quantização não altera a licença original dos pesos.



## 8. Busca adicional de modelos PT-BR CTC e singing — 08/12/2026

### jvscribe — candidato técnico de ASR, bloqueado por licença
- Model card: https://huggingface.co/paulohenriquevn/jvscribe
- Zipformer-CTC PT-BR dedicado, 64M parâmetros, INT8, ONNX, CPU; modelo oficial `model.int8.onnx` ~68 MB, vocabulário BPE de 500 tokens e arquivo `model_card.json` com SHA/fingerprint. Entrada fbank 80-bin/16 kHz. Fonte: https://huggingface.co/paulohenriquevn/jvscribe
- Resultado declarado: WER 15,99%, CER 7,30%, RTFx 40× em Intel i7 12-core/FLEURS PT-BR; não é benchmark Android e não é canto. O modelo é não-causal, portanto streaming exige janela deslizante e reprocessamento.
- Bloqueio crítico: licença `inherited-from-training-corpora`; o próprio autor informa que os termos de redistribuição não foram formalmente apurados e proíbe redistribuição/uso comercial até revisar os corpora. Não baixar para produção, não embarcar e não converter como contorno.
- Decisão: manter apenas como referência técnica/benchmark offline se a licença for resolvida. Não está aprovado para APK comercial.

### SingAlign — qualidade de canto, mas pesos não redistribuíveis comercialmente
- Model card: https://huggingface.co/pymaster/SingAlign
- Ferramenta de forced alignment específica para canto, com checkpoints HubertFA em torno de 54 MB; os checkpoints publicados consultados são mandarim e inglês, sem PT-BR.
- Os pesos são CC-BY-NC-SA-4.0 por causa de GTSinger e outros corpora; não podem ser usados/distribuídos em produto comercial. A licença do código do toolkit é separada da licença dos pesos.
- Decisão: estudar algoritmo, métricas, pipeline de validação e engenharia do modelo; não embarcar/copiar pesos. Fonte: https://huggingface.co/pymaster/SingAlign

### QuartzNet PT-BR CTC — licença permissiva, mas vocabulário incompleto
- Model card: https://huggingface.co/ottema/stt_pt_quartznet15x5_ctc_small
- Apache-2.0, fine-tune PT-BR com ~253 h CORAA; export ONNX disponível. O cartão reporta WER 29,47% em Common Voice PT e 36,63% em CORAA; o vocabulário tem somente 36 caracteres e não suporta `â`, `ô`, `ú`, `à`.
- O preprocessor de áudio ainda é separado do ONNX e o benchmark publicado é x86_64, não Android nem canto.
- Decisão: não usar para letra final ou alinhamento PT-BR com acentuação completa; pode servir como baseline acadêmico, não como modelo de produção.

### Parakeet TDT pt-BR — qualidade de fala, custo alto para Android antigo
- Model card ONNX: https://huggingface.co/alefiury/parakeet-tdt-v3-ptBR-30s-onnx
- CC-BY-4.0, fine-tune PT-BR sobre Parakeet TDT 0.6B. A versão int8 declarada soma ~0,67 GB; fp32 ~2,5 GB. Benchmarks publicados são fala (preparada/conversacional) em Xeon, não canto nem celular.
- Decisão: não incluir na variante leve nem usar como aligner; considerar apenas como candidato ASR avançado em dispositivo de alta memória depois de licença/ABI/RAM/temperatura validadas.

### Decisão consolidada de modelos
1. Para letra conhecida, manter o CTC Viterbi com token STAR e procurar um encoder acústico PT-BR treinado/validado em canto. Nenhum peso encontrado passou todos os gates.
2. Para letra desconhecida, jvscribe é tecnicamente interessante (68 MB/64M), mas está bloqueado por licença de corpora. Não usar até liberação documental.
3. SingAlign confirma que singing alignment é tecnicamente viável com modelos pequenos (~54 MB), mas seus pesos publicados são NC-SA e não PT-BR; usar como referência de métricas/arquitetura, não de peso.
4. QuartzNet tem Apache-2.0 mas vocabulário PT-BR incompleto; Parakeet é grande e treinado para fala.
5. O catálogo de produção continua vazio. Não mudar esse estado por causa de métricas de fala, benchmarks x86 ou nomes de licença incompletos.

