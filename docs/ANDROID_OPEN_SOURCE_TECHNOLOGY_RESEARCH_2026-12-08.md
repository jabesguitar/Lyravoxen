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
