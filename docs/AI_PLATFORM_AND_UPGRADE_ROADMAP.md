# Lyravoxen — Plataforma IA Modular e Atualizável

Data: 2026-12-08
Status: implementação inicial iniciada nas branches Windows Principal e Equipe
Escopo exclusivo: Windows x64; Android e main não fazem parte desta etapa.

## Objetivo de produto

Transformar o Lyravoxen em um estúdio modular de IA com foco em:
1. identificação de gravações e sincronização de letras cantadas com segurança de palco;
2. pesquisa e descoberta em português brasileiro;
3. criação de imagens, vídeos e animações;
4. motores locais e híbridos, substituíveis/atualizáveis sem reinstalar o aplicativo;
5. catálogo de motores com compatibilidade, licença, proveniência, hash, versão, logs e rollback.

Não existe IA absolutamente infalível. A garantia operacional é fail-closed: identidade ambígua, alinhamento ruim ou integridade não verificada não pode substituir a projeção válida.

## Continuidade e preservação

- Branch Principal: `feature/ai-sync-original-left`.
- Branch Equipe: `feature/ai-sync-equipe-right`.
- Manter ambas as branches funcionais e testar ambas.
- Não alterar `main`, não fazer merge, não tocar Android/APK.
- Preservar os layouts e o posicionamento dos controles principais em cada variante.
- A aba IA é um workspace independente dentro do Lyravoxen, com rail lateral e área central ampla.
- A referência visual recuperada em conversas anteriores não contém screenshot original verificável. A imagem de preview apresentada em 2026-12-08 é um conceito visual, não captura da build nem aprovação pixel-perfect. A aba antiga identificada no código era `MainWindow.AiQuickPanel.cs`, painel com pesquisa local, navegador WebView2 e preparação WhisperX.

## Arquitetura alvo

### Camadas
- `IA Studio Shell`: navegação, painéis, prompt, preview, fila, projetos e status.
- `AI Engine Catalog`: catálogo curado de upstreams, versões, release, changelog, licença, runtime e requisitos.
- `Engine Adapter`: contrato por tipo de motor; não assumir que qualquer release GitHub é instalador.
- `Model Runtime Manager`: instalação isolada por versão, cache, ativação, health check e rollback.
- `Secure Update Client`: metadados assinados (TUF), verificação SHA-256, assinatura/proveniência Sigstore quando publicada, download staging, extração segura, validação e promoção atômica.
- `Hardware Capability Probe`: CPU, AVX/AVX2, RAM, GPU, VRAM, driver, arquitetura, disco e runtime.
- `Job Queue`: tarefas longas canceláveis, prioridade, progresso, log e retomada.
- `Telemetry Local`: métricas de execução e erros, sem enviar conteúdo do usuário.

### Regra de upgrade
O botão “Pesquisar atualizações” consulta upstreams. O botão “Baixar e verificar” só pode aparecer se houver release/artefato permitido e digest SHA-256 verificável. O instalador de motor só pode ativar depois de:
1. confirmar origem HTTPS permitida e metadados confiáveis;
2. verificar digest e, quando aplicável, assinatura;
3. validar licença, arquitetura, versão e dependências;
4. instalar em pasta isolada e testar health check;
5. executar benchmark de fumaça e teste de regressão;
6. promover por troca atômica e manter a versão anterior;
7. permitir rollback sem reinstalar o Lyravoxen.
Nunca executar scripts arbitrários de README, custom nodes ou pacotes baixados. Releases de código-fonte/commits não são automaticamente instaláveis.

## Motores priorizados e função

### A. Identidade musical e sincronização — prioridade máxima
1. `Chromaprint/AcoustID` — fingerprint de gravações quase idênticas e duplicatas. Auxiliar, não identifica covers com segurança por si só.
   - https://github.com/acoustid/chromaprint
   - https://acoustid.org/
2. `Singhouse / lyricsync` — benchmark de alinhamento CTC Fusion multi-modelo; código MIT/AGPL por componentes, revisar licença exata.
   - https://github.com/singhouse/singhouse
3. `turbo-lyrics` — alinhamento de letra conhecida sobre stem vocal com faster-whisper + wav2vec2 CTC e gate de qualidade; MIT no código, pesos com licenças próprias.
   - https://github.com/LoggeL/turbo-lyrics
4. `MMS forced alignment` (`MahmoudAshraf/mms-300m-1130-forced-aligner`) — candidato para alinhamento com português, revisar licença do modelo e corpus.
5. `WhisperX + wav2vec2 PT-BR` — manter como motor atual/compatibilidade, não fonte única.
6. `Qwen3-ASR + MMS_FA` (estudo via utasub) — candidato para ASR de canto, forced alignment e medleys; validar pesos e licença.
   - https://github.com/nnyj/utasub
7. `UltraStarKaraokeMaker / UltrastarCreatorTool` — pipeline de referência e decisões sobre forced alignment; avaliar dependências e licenças.
   - https://github.com/walterfr/UltraStarKaraokeMaker
   - https://github.com/retotito/UltrastarCreatorTool
8. `MOSS-Music` — segunda opinião para letra cantada, estrutura, BPM, acordes e QA musical; 8B é pesado e métricas públicas de WER mostram que não deve ser autoridade única.
   - https://github.com/OpenMOSS/MOSS-Music

### B. ASR/runtime compatível com Intel e offline
1. `whisper.cpp` — fallback local CPU com quantização.
   - https://github.com/ggml-org/whisper.cpp
2. `faster-whisper` — transcrição em lote, com variantes e quantização quando compatível.
   - https://github.com/SYSTRAN/faster-whisper
3. `sherpa-onnx` — runtime ONNX multi-plataforma, C#/.NET, Windows, offline, VAD, ASR e forced alignment; avaliar modelos PT-BR disponíveis.
   - https://github.com/k2-fsa/sherpa-onnx
4. `ONNX Runtime` — execução CPU e providers acelerados conforme máquina.
   - https://github.com/microsoft/onnxruntime
5. `OpenVINO` — avaliar aceleração em Intel compatível, sem tornar obrigatório.
   - https://github.com/openvinotoolkit/openvino
6. `Silero VAD` — detecção de regiões vocais/silêncio como pré-processamento, nunca para inferir a letra.
   - https://github.com/snakers4/silero-vad

### C. Separação vocal
1. `MelBand-RoFormer` / `BS-RoFormer` para separação de voz/instrumental em preparação prévia.
   - https://github.com/openmirlab/melband-roformer-infer
   - https://github.com/Anjok07/ultimatevocalremovergui
2. `Demucs` como fallback de separação e comparação.
   - https://github.com/facebookresearch/demucs
3. `sherpa-onnx source separation` para avaliar modelos leves.
   - https://github.com/k2-fsa/sherpa-onnx
Não executar separação pesada durante a troca de slide. Cachear stems por fingerprint + hash + versão de modelo.

### D. Música, imagem, vídeo e criação
1. `ComfyUI` como backend modular de imagem/workflows; integração via API local, com allowlist de workflows.
   - https://github.com/Comfy-Org/ComfyUI
2. `Wan 2.1` como candidato de geração de vídeo/animação, sujeito a GPU/VRAM, licença e perfil de modelo.
   - https://github.com/Wan-Video/Wan2.1
3. `MOSS-Music` para análise de estrutura musical, descrição, BPM, tonalidade, acordes e conteúdo.
4. `FFmpeg` para renderização/transcodificação e exportação local.
5. Avaliar modelos leves de imagem (SDXL Turbo/Lightning e sucessores) somente após validar licença, qualidade, VRAM e execução local.

## Pesquisa técnica adicional
- O benchmark público de Singhouse (20 músicas Jamendo) declara mediana de 41 ms, 95,5% em 0,2 s e 1,4% acima de 1 s. Tratar como resultado do autor em corpus específico; reproduzir com corpus PT-BR e anotação independente.
- turbo-lyrics reporta tempo em Apple M5 Pro; não extrapolar para Intel sem AVX2.
- MOSS-Music divulga WER médio 15,88% nos seus três benchmarks, ainda alto demais para ser autoridade exclusiva de projeção.
- Chromaprint é otimizado para áudio quase idêntico e declara não ser fingerprint genérico.
- sherpa-onnx tem runtime C# e Windows, além de CPU e várias arquiteturas; seleção de modelo português precisa de validação.
- TUF é o padrão para robustez contra ataques à cadeia de atualização; Sigstore/Cosign é referência para verificar assinaturas/proveniência de artefatos.

## Estúdio IA — UX aprovada
Navegação lateral:
- IA Musical
- Pesquisa
- Imagens
- Vídeos
- Projetos
- Motores
- Atualizações

Área central:
- prompt/consulta com português brasileiro;
- seletor de motor e perfil (Leve, Equilibrado, Alta qualidade);
- prévia, waveform, timeline ou canvas de criação;
- fila com progresso, pausa, cancelar, logs e repetir;
- histórico e projetos;
- painel de diagnóstico/compatibilidade.
Topo: estado IA local, motores verificados, estado de atualização.
Rodapé: versão do app, modo offline/online, Holyrics, CPU/RAM/GPU.
A imagem criada em 2026-12-08 é uma visão conceitual, não screenshot da aplicação. A primeira implementação de shell está em `MainWindow.AiStudioWorkspace.cs`.

## Lotes de implementação (execução incremental; não declarar concluído sem CI/teste)

### Fundação e segurança
- S0: substituir painel rápido antigo por workspace lateral/central.
- S1: catálogo de motores com upstream, função, licença, estado e requisitos.
- S2: consulta de releases/commits com changelog e data.
- S3: download staging com limite, allowlist HTTPS e SHA-256.
- S4: metadados TUF, assinatura/proveniência Sigstore, anti-rollback e política de chaves.
- S5: instalação isolada, health checks, ativação atômica e rollback.
- S6: hardware probe (AVX/AVX2, RAM, GPU, VRAM, drivers, espaço).
- S7: perfil leve/equilibrado/qualidade e seleção automática por capability.
### Música
- M1: Chromaprint local e fingerprint persistente da gravação.
- M2: segundo fingerprint/embedding musical para covers e versões; threshold calibrado.
- M3: ASR de canto com WhisperX/faster-whisper e alternativa Qwen3-ASR/MOSS em laboratório.
- M4: comparar turbo-lyrics, Singhouse CTC Fusion, MMS_FA e wav2vec2 PT-BR.
- M5: separação vocal RoFormer/Demucs em cache e fallback CPU.
- M6: gate lexical/acústico independente e detector de música errada.
- M7: alinhamento palavra/sílaba, ocorrências, repetições, medley e mudanças de andamento.
- M8: teste adversarial com letra de outra música, cover, versão ao vivo, medley e áudio substituído.
- M9: timeline única e buffer 3/4/5 linhas.
### Criação
- C1: adaptador ComfyUI local, health check e API.
- C2: workflows oficiais allowlisted para imagem.
- C3: importação/edição e histórico de imagens.
- C4: adaptador Wan e detecção de VRAM.
- C5: fila de vídeo com cancelamento, progresso e renderização FFmpeg.
- C6: análise musical com MOSS e motores leves complementares.
### Pesquisa e operação
- P1: pesquisa web com resultados, fonte, resumo em PT-BR e salvamento em projeto.
- P2: pesquisa offline na biblioteca e nos arquivos locais.
- P3: histórico, fila persistente e logs exportáveis.
- P4: localização/idioma PT-BR para prompts, status, erros, guias e comandos.
### Validação
- V1: testes unitários de catalog/update/hash.
- V2: testes de hardware x64, AVX2 e sem AVX2.
- V3: benchmark de canto PT-BR com pelo menos 30 gravações diversas e duas anotações independentes.
- V4: testes de regressão com letras incompatíveis e vídeos com áudio trocado.
- V5: ensaio Windows/Holyrics ao vivo simulado e teste físico supervisionado.
- V6: CI/build Principal e Equipe; recalcular score apenas a partir de checklist ponderado e evidências.

## Estado desta rodada (2026-12-08)
- Implementado: novo shell IA com navegação lateral e painéis IA Musical, Pesquisa, Imagens, Vídeos, Projetos, Motores e Atualizações.
- Implementado: serviço que consulta releases GitHub e fallback para último commit dos nove repositórios curados.
- Implementado: download de asset de release somente se a origem for HTTPS permitida e o publisher fornecer digest SHA-256; baixa em staging, verifica hash e descarta se não conferir.
- Ainda NÃO implementado: ativação automática de qualquer motor, TUF metadata/assinatura, rollback, adapters reais ComfyUI/Wan, geração de imagem/vídeo, integração dos motores de alinhamento no pipeline de produção.
- Não declarar que o botão atual instala upgrades: por enquanto pesquisa versões; download verificado existe no serviço, mas UI ainda precisa apresentar/operar seleção de artefato e etapa de ativação isolada.
- CI/build e regressão da nova UI ainda pendentes na hora deste registro.
- Score funcional oficial permanece 92/100 até validar implementação e testes reais.

## Critérios de aceite
- Nenhum resultado de release/commit pode ser executado como código.
- Nenhum pacote sem SHA-256 e licença verificada é instalado.
- Upgrade não altera o binário principal do Lyravoxen.
- Falha de atualização não remove o motor ativo.
- Rollback restaura o motor anterior.
- Letra incompatível nunca é projetada automaticamente.
- Pesquisa, status e erros são apresentados em português brasileiro.
- A versão Principal e a Equipe apresentam os mesmos recursos sem trocar posições dos controles principais.


## Pesquisa brasileira adicional — incorporada ao catálogo de avaliação (2026-12-08)
1. **mVocalToolkit — Megageorgio/mVocalToolkit**: candidato de maior prioridade para adaptador de alinhamento cantado e arquitetura modular. Repositório MIT com API local e jobs canceláveis/progresso; oferece WhisperX, SOFA, HubertFA, TIFA (inclui fala/canto e verificação interna de pronúncia), WFL-ASR/MCFL, refinamento mRefinerModel, separação, catálogo de modelos recarregado em cada início e seleção de engines/modelos por idioma. Não significa que cada modelo já tenha português brasileiro nem que os pesos sejam MIT; validar catálogo e licenças de cada engine/peso. https://github.com/Megageorgio/mVocalToolkit
2. **UltraStarKaraokeMaker — walterfr/UltraStarKaraokeMaker**: projeto feito no Brasil (Fortaleza-CE), Windows 10/11 e Linux, pipeline local de forced alignment com letra conhecida, Demucs, WhisperX, pitch/BPM e editor de waveform. Código MIT; o alinhador padrão MMS_FA tem pesos CC-BY-NC 4.0, portanto não distribuir esse peso em produto comercial sem autorização; o upstream oferece alternativa Whisper para uso comercial. Avaliar e reaproveitar conceitos/código MIT, não importar automaticamente o peso NC. https://github.com/walterfr/UltraStarKaraokeMaker
3. **UFPAlign / FalaBrasil (UFPA)**: projeto brasileiro de alinhamento fonético forçado em PT-BR, produz TextGrid de fonemas, sílabas e palavras; código MIT, porém documentação upstream indica suporte apenas Linux e dependência Kaldi/Praat. Usar como referência linguística/fonética e fonte de validação; portar para Windows só com build e testes próprios. https://github.com/falabrasil/ufpalign
4. **FalaBrasil / kaldi-br / speech-datasets / annotator**: recursos de processamento, corpus e anotação em português brasileiro da Universidade Federal do Pará. Avaliar licença e condições de uso de cada dataset antes de treinar ou distribuir. https://github.com/falabrasil
5. **Team-BRAPA / BRAPA-DiffSinger**: fonemas PT-BR e adaptação de DiffSinger. É voltado a síntese vocal/canto, não sincronização de letras; fica como candidato para futura criação de voz/canto, com licenças de modelos/vozes verificadas separadamente. https://github.com/Team-BRAPA/BRAPA-DiffSinger
6. **mVocalToolkit API** é especialmente relevante para o requisito de upgrade: catálogo de modelos é consultado novamente ao iniciar e aceita fontes/catalogs próprios. O Lyravoxen deve manter catálogo próprio assinado/curado e adaptar a API local, nunca executar automaticamente qualquer URL de catálogo externo.


## Descoberta prioritária adicional — Qwen3-ASR (2026-12-08)
- Repositório oficial: https://github.com/QwenLM/Qwen3-ASR (Apache-2.0 no código, conferir pesos individualmente).
- A família declara ASR multilíngue para fala, música e canto, com detecção de idioma; Portuguese está na lista de idiomas. O Qwen3-ForcedAligner-0.6B alinha pares texto-áudio e fornece timestamps por palavra/caractere em 11 idiomas, incluindo Portuguese. O model card do aligner indica pesos Apache-2.0 e aproximadamente 1,84 GB.
- Isso o torna um candidato prioritário para benchmark de PT-BR cantado e alinhamento, em especial como alternativa ao WhisperX. Ainda não é garantia de precisão em louvor ao vivo: o próprio README descreve alinhamento texto-fala; comportamento com canto, reverberação, backing track, sotaques brasileiros, medleys e coros precisa ser medido no corpus Lyravoxen.
- Streaming ASR no upstream usa backend vLLM e não fornece timestamps nessa modalidade; para preparação de música usar fluxo offline/batch e ForcedAligner, sem depender do streaming.
- O catálogo de atualizações nas duas branches agora inclui QwenLM/Qwen3-ASR.
- Fontes primárias: https://github.com/QwenLM/Qwen3-ASR ; https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B


## Implementação adicional — diagnóstico local de geração (2026-12-08)
- Criado `Services/ComfyUiLocalService.cs`: verifica somente ComfyUI em loopback `127.0.0.1:8188/system_stats`, coleta Python/PyTorch/dispositivo/VRAM e, para Wan, inspeciona `/object_info` em busca de nós Wan/HunyuanVideo. Não chama workflows nem executa nodes.
- Painéis Imagens e Vídeos agora executam diagnóstico real do backend local. Geração permanece bloqueada até workflow allowlisted, modelo, compatibilidade, licença e execução real serem integrados.
- Painel Atualizações permite selecionar release e baixar artefato apenas quando existe digest SHA-256 publicado, para pasta EngineStaging. O download usa timeout de até 30 minutos e não ativa/executa o arquivo. Instalação/rollback/TUF continuam pendentes.
- Os lotes S0, S1, S2 e parte de S3 estão em implementação; build/CI das últimas alterações ainda pendentes.


## Integração de geração de imagem via ComfyUI (2026-12-08)
- `ComfyUiLocalService` agora consulta a API local em loopback, lista checkpoints instalados e cria workflow controlado com nós padrão (CheckpointLoaderSimple, CLIPTextEncode, EmptyLatentImage, KSampler, VAEDecode, SaveImage), enviando a solicitação a `POST /prompt` e devolvendo o prompt_id.
- Painel Imagens usa a integração real: verifica ComfyUI, lista checkpoints e envia prompt para fila local. Não executa custom nodes/workflows arbitrários. O resultado é gravado na pasta de saída configurada no ComfyUI; o painel informa o ID da tarefa.
- Painel Vídeos faz diagnóstico ComfyUI e procura nós Wan/HunyuanVideo; a geração Wan permanece bloqueada até workflow validado e modelos compatíveis.
- A execução depende de ComfyUI instalado/ativo, checkpoint instalado, GPU/VRAM suficiente e modelos/licenças aceitos pelo usuário. Nenhum modelo é instalado silenciosamente.
- Este é um avanço funcional inicial do Estúdio IA; atualização de motores, adapters Qwen/mVocalToolkit e geração Wan seguem nos próximos lotes.


## Atualização do catálogo — Hugging Face (2026-12-08)
- O botão Atualizações agora consulta também metadados de snapshots no Hugging Face para Qwen3-ASR 0.6B, Qwen3-ForcedAligner 0.6B, MOSS-Music 8B Instruct e wav2vec2 XLSR português, além dos releases/commits GitHub.
- Exibe SHA curto, data, número de arquivos e licença do model card quando disponível. Ainda não baixa esses pesos: o próximo lote deve verificar LFS SHA-256 por arquivo, tamanho, licença, arquitetura e runtime antes de permitir staging/ativação.


## Geração de vídeo Wan 2.1 conectada (2026-12-08)
- Painel Vídeos agora envia workflow nativo Wan 2.1 1.3B para ComfyUI local, com prompt PT-BR, modelo UNET `wan2.1_t2v_1.3B_fp16.safetensors`, text encoder UMT5 e VAE oficial; resolução inicial 832x480, 33 frames a 16 FPS (clipe curto). Requer nós core do ComfyUI e os três modelos já instalados.
- Serviço valida presença dos nós e dos arquivos de modelo antes de enviar `POST /prompt`; não instala pesos automaticamente nem executa custom nodes. Falhas de hardware/modelo são apresentadas sem declarar geração concluída.
- Painel Imagens já envia workflow padrão de texto para imagem via ComfyUI com checkpoint selecionado.
- Catálogo agora acompanha também `Comfy-Org/workflow_templates` e o snapshot `Comfy-Org/Wan_2.1_ComfyUI_repackaged` no Hugging Face para acompanhar atualizações de workflow/modelo.
- Fontes oficiais: workflow Wan 2.1 T2V do ComfyUI (https://comfy.org/workflows/text_to_video_wan/), templates (https://github.com/Comfy-Org/workflow_templates), modelos (https://huggingface.co/Comfy-Org/Wan_2.1_ComfyUI_repackaged).


## Correção de origem de modelo (2026-12-08)
- MOSS-Music 8B Instruct usa o ID oficial Hugging Face `OpenMOSS-Team/MOSS-Music-8B-Instruct` (não `OpenMOSS/...`). Model card declara Apache-2.0 e o snapshot é cerca de 18,1 GB; exigir hardware dedicado/VRAM e não selecionar como motor padrão para PCs Intel antigos.
- Fonte primária: https://huggingface.co/OpenMOSS-Team/MOSS-Music-8B-Instruct


## Diagnóstico de hardware no Estúdio IA (2026-12-08)
- Criado `HardwareCapabilityService`: arquitetura, identificador de CPU, processadores lógicos, memória disponível ao runtime e flags AVX/AVX2/FMA. Painel Motores mostra perfil indicativo Leve/Equilibrado e ajuda a evitar selecionar engine incompatível com CPUs antigas.
- GPU/VRAM é consultada separadamente no diagnóstico ComfyUI; a recomendação de CPU não substitui benchmark nem medição de VRAM.


## mVocalToolkit API local integrada (2026-12-08)
- Criado `Services/MVocalToolkitClient.cs`: cliente HTTP restrito a loopback `127.0.0.1:8765`, consulta `/health` e `/languages?task=align`, identifica modelos anunciados para Portuguese, e implementa contratos de envio `POST /align`, consulta `GET /jobs/{id}` e cancelamento `POST /jobs/{id}/cancel`.
- Painel Motores ganhou botão para verificar o serviço local, versão, GPU e modelos de Portuguese. O adaptador não inicia alinhamento sem áudio local, letra e model ID explícitos.
- Próximo lote: integração do resultado de alinhamento com cues do Lyravoxen, conversão TextGrid/JSON para timeline e gate de confiança. Só usar se o catálogo tiver modelo compatível com PT-BR e o benchmark de canto passar.
- O mVocalToolkit upstream instala via `uv tool install git+https://github.com/Megageorgio/mVocalToolkit`, serve em 127.0.0.1:8765 e oferece jobs com progresso/cancelamento. Para controle do Lyravoxen, iniciar com `mvt serve --no-update` ou `MVT_NO_UPDATE=1` para evitar atualização autônoma não supervisionada; atualizações passam pelo catálogo do app. Código MIT, engines/modelos com licenças próprias.
- API primária: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md


## Paridade visual Principal/Equipe do Estúdio IA (2026-12-08)
- Principal mantém rail de ferramentas IA à esquerda; Equipe mantém rail à direita, alinhado à navegação principal da variante. Workspace central permanece amplo em ambas; não trocar posição dos botões principais.


## Bancada de teste mVocalToolkit no Estúdio IA (2026-12-08)
- Aba IA Musical recebeu bancada isolada: consultar modelos Portuguese, selecionar áudio local, colar letra, escolher modelo, solicitar alinhamento, consultar estado do job e cancelar.
- Primeiro uso de modelo não instalado exige confirmação, pois o mVocalToolkit pode baixar pesos sob demanda. O cliente só usa loopback local.
- Resultado do mVocalToolkit NÃO é importado automaticamente para a projeção; permanece teste isolado até parser/conversor de saída, validação lexical/acústica, revisão e testes PT-BR. Não conectar ao Ao Vivo antes disso.


## Precisão de escopo Qwen3 (correção técnica 2026-12-08)
- Qwen3-ASR-0.6B/1.7B é candidato forte para transcrição de voz cantada e músicas com acompanhamento; upstream declara Portuguese entre 52 idiomas/dialetos e apresenta benchmarks de canto (M4Singer, MIR-1k-vocal, Opencpop, Popcs). Isso não comprova acurácia em louvor PT-BR; precisa benchmark brasileiro.
- Qwen3-ForcedAligner-0.6B alinha pares texto-fala em 11 idiomas incluindo Portuguese. O upstream o descreve como forced alignment de speech, não como alinhador comprovado de canto. Portanto, não presumir que ele fornece timestamps precisos para música; avaliar em bancada e preferir alinhadores treinados para canto (TIFA/HubertFA/SOFA/turbo-lyrics/Singhouse) para a etapa temporal.
- O catálogo HF agora acompanha os checkpoints Transformers atuais `Qwen/Qwen3-ASR-0.6B-hf` e `Qwen/Qwen3-ForcedAligner-0.6B-hf`.
- Fontes: https://github.com/QwenLM/Qwen3-ASR e https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B-hf.


## ESTADO DE RETOMADA — Estúdio IA modular, motores e bancada de alinhamento (2026-12-08)
- Branch Principal: `feature/ai-sync-original-left`; Equipe: `feature/ai-sync-equipe-right`. main/Android/APK intocados; sem merge.
- Novo workspace `MainWindow.AiStudioWorkspace.cs`: rail lateral, pesquisa integrada, IA Musical, Imagens, Vídeos, Projetos, Motores e Atualizações. Principal rail à esquerda; Equipe rail à direita.
- Pesquisa: WebView2, busca geral/música-letras/Bíblia, endereço, voltar/avançar/atualizar.
- IA Musical: modos Offline/Híbrido/Online preservados; preparação WhisperX preservada; pesquisa local; bancada experimental mVocalToolkit com seleção de áudio, letra, modelo Portuguese, envio POST /align, consulta/cancelamento de job. O resultado mVocalToolkit NÃO entra na projeção ao vivo ainda.
- Motores: HardwareCapabilityService (AVX/AVX2/FMA, arquitetura, processadores lógicos e memória); ComfyUI local; mVocalToolkit local.
- Imagens: ComfyUI local, lista checkpoint e envia workflow texto-para-imagem via /prompt.
- Vídeos: workflow Wan 2.1 1.3B nativo no ComfyUI, 832x480, 33 quadros/16 FPS; verifica nós e arquivos de modelo antes de enviar. Requer os pesos já instalados. Animações avançadas ainda pendentes.
- Atualizações: catálogo GitHub (releases/commits) + Hugging Face (snapshots de modelos); cache de 15 min; download staging de release GitHub somente com HTTPS permitido + SHA-256 publicado; não executa/ativa arquivo. Download HF, TUF/Sigstore, ativação atômica e rollback continuam pendentes.
- Tecnologias pesquisadas e registradas: mVocalToolkit, Qwen3-ASR (ASR de canto; não confundir com Qwen3 ForcedAligner, que é alinhador de speech), Singhouse/lyricsync, turbo-lyrics, WhisperX/wav2vec2, sherpa-onnx, whisper.cpp, UFPAlign/FalaBrasil, UltraStarKaraokeMaker, Chromaprint, RoFormer, Demucs, MOSS-Music, ComfyUI, Wan 2.1, TUF e Sigstore.
- Código recente Principal: mVocalToolkit workbench `ab7af9a6e17c3ed89a50420a1bb4454bbc83f344`; Qwen HF catalog `4d8e811b294048c8a4a7e447404f4b4a6381d029`; mVocalToolkit cancel overload `78906caf0d73ce2652041e1c9d5215b647e265ed`.
- Código recente Equipe: mVocalToolkit workbench `41afef22cf725d7620d9504d0aa3e26fe6eadeff`; Qwen HF catalog `a37da9ec7c6a6c56fc4d5430378a5925f2fedf1b`; mVocalToolkit cancel overload `83506af50755cd34b56dc8fd4369cb9b37595e4b`.
- CI atual Principal #2924 Run 47986666223; Equipe #2925 Run 47986674333. Ambos em execução/na fila na última consulta. CIs anteriores foram canceladas por novos commits; não declarar build validado.
- Docs: `docs/AI_PLATFORM_AND_UPGRADE_ROADMAP.md`, `docs/AI_RELIABILITY_AND_STUDIO_ROADMAP.md`, `docs/AI_STUDIO_PREVIEW_SPEC.md`, `docs/D1_VOCAL_SEPARATION_ARCHITECTURE.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` atualizados nas duas branches.
- Score funcional oficial permanece 92/100; não recalcular sem checklist ponderado e testes.

### Próximas ações obrigatórias
1. Aguardar e auditar CI #2924/#2925; corrigir build/compilação e help/layout parity se falhar.
2. Validar ComfyUI imagem e Wan 2.1 em máquina com modelos reais; verificar fila, outputs, erros e prévia.
3. Verificar se mVocalToolkit anuncia modelos Portuguese; testar canto PT-BR e converter TextGrid/JSON/labels para cues com confiança, sem ativar projeção.
4. Integrar Qwen3-ASR como transcrição/segunda opinião para canto; avaliar Qwen ForcedAligner apenas como speech até benchmark de canto provar o contrário.
5. Implementar fingerprint acústico e gate de identidade antes da letra; manter fail-closed.
6. Implementar TUF/Sigstore, download HF snapshot com hash por arquivo, instalação isolada, health-check, promoção e rollback.
7. Persistir fila/projetos, preview real de imagem/vídeo e workflows de animação.
8. Testar CPU AVX2 e sem AVX2, Intel i5/Xeon, RAM/GPU e Windows 10/11.


## Correção e ampliação do contrato mVocalToolkit (2026-12-08)
- O cliente foi ajustado conforme a API oficial: `POST /align` recebe `input.items`, `model`, `language` e `output.formats=[htk,textgrid,json]` com `return_labels=true`; jobs terminam com estado `done` (além de failed/cancelled), não `completed`.
- Consulta de job usa long-poll curto `GET /jobs/{id}?wait=1` e expõe etapa/progresso no Estúdio IA. Cancelamento usa `POST /jobs/{id}/cancel`.
- Fonte de contrato consultada: https://github.com/Megageorgio/mVocalToolkit/blob/main/docs/API.md (base 127.0.0.1:8765; idiomas/modelos, payload, formatos, jobs e estados documentados).


## Auditoria de compatibilidade PT-BR — catálogo mVocalToolkit e alinhadores locais (2026-12-08)
- Catálogo oficial `Megageorgio/mVocalToolkit-catalog`, commit/blob `62833fcc040693d5cd3461ad6b4765f1698817c5`, contém 57 modelos. A inspeção de todos os engines `sofa`, `hubertfa`, `tifa` não encontrou modelo com idioma `pt`. Os itens portugueses (IDs 45–53) são WFL-ASR/MCFL de segmentação fonética, não alinhadores cantados por palavra. Portanto, mVocalToolkit pode estar instalado e anunciar Portuguese para outras tarefas, mas o catálogo público atual não oferece alinhador SOFA/HubertFA/TIFA PT-BR pronto. Não habilitar Align para pt só porque existe modelo de segmentação.
- `falabrasil/ufpalign` é alinhador fonético para Português Brasileiro (Kaldi), MIT, gera TextGrid multinível (fonemas, sílabas, palavras, transcrição fonética e ortográfica), mas o upstream declara Linux-only e requer Kaldi/Praat. É uma referência brasileira relevante e possível serviço isolado futuro; não é drop-in Windows nem default do app.
- `LoggeL/turbo-lyrics` é o candidato mais forte para benchmark sombra: alinhamento de letra conhecida sobre vocal stem, CTC/Viterbi, VAD e gate de qualidade; registra checkpoint Portuguese `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; código MIT e README declara checkpoints CTC registrados Apache-2.0. Fornece palavras com start/end/score, não exige Whisper para referência conhecida, usa CPU e reporta benchmarks de terceiros em Intel/AMD/Apple recentes. Dependências principais: PyTorch >=2.3, Transformers >=4.40, faster-whisper, soxr, NumPy; README declara primeiro download de aproximadamente 2 GB. O projeto classifica Linux/macOS e CI testa Ubuntu/macOS, não Windows; portanto Windows 10/11, CPU AVX2 e Xeon/i5 precisam smoke test dedicado antes de qualquer distribuição. Não assumir performance/precisão PT-BR cantado com base no benchmark alemão.
- `singhouse/lyricsync` tem biblioteca separada dual MIT/AGPL-3.0-only; a implementação documentada usa modelos CTC ingleses (HuBERT/wav2vec2) e não prova suporte PT-BR. Pode-se estudar conceitos de filler states, Viterbi e fusão; não copiar componentes AGPL para o Lyravoxen sem decisão formal. O app Singhouse é AGPL-3.0.
- Plano recomendado: adaptar turbo-lyrics como engine opcional/isolado (venv separado, CPU, cache e cancelamento) e testar primeiro em modo shadow sobre três gravações cantadas PT-BR autorizadas; manter WhisperX como baseline. Comparar erro mediano/P95, cobertura, omissões/extras, repetições, deriva, RTF, RAM e CPU em Windows real. Só promover se passar gate humano e de hardware. mVocalToolkit fica como catálogo multi-engine e alinhador alternativo onde haja modelo compatível; UFPAlign é rota brasileira de laboratório Linux.
- Nenhum resultado externo substitui corpus próprio, não há evidência ainda de desempenho em louvor PT-BR nem de compatibilidade Windows de turbo-lyrics. Score musical permanece 92/100.
Fontes primárias: https://github.com/Megageorgio/mVocalToolkit-catalog/blob/main/catalog.json ; https://github.com/falabrasil/ufpalign ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse/tree/main/lyricsync .

## Continuidade 11/12/2026
- A execução do sistema de atualização está detalhada em docs/AI_UPDATE_SYSTEM_BATCH_PLAN.md (U1–U8). O catálogo existente consulta e prepara staging verificado; não instala automaticamente. Consultar o plano antes de cada lote.
