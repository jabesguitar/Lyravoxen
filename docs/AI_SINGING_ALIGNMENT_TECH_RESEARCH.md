# Pesquisa técnica — aperfeiçoamento do alinhamento de canto pt-BR

Data da pesquisa: 07/12/2026. Escopo: motor IA de sincronização musical do Lyravoxen para Windows, com CPU e compatibilidade com máquinas Intel/Xeon. Esta pesquisa não autoriza substituir o motor atual nem creditar pontos de precisão sem avaliação acústica real.

## Estado atual do Lyravoxen

- Worker local WhisperX com alinhador fixado em `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Letra conhecida é enviada como referência ao forced alignment; resultado é validado, permanece NeedsReview e não é aplicado sem revisão/validação.
- O worker retorna `score` CTC por palavra; o cliente C# mantém esse valor separado da similaridade lexical global.
- O protocolo de aceite exige três gravações cantadas pt-BR autorizadas, letras exatas, anotações independentes, repetição e métricas de cobertura, omissões/extras, erro temporal, mediana/P95, drift e recursos.

## Candidato prioritário: turbo-lyrics

Repositório: https://github.com/LoggeL/turbo-lyrics

O projeto apresenta uma pipeline de alinhamento de letras cantadas em stem vocal e saída compatível com WhisperX. A licença do código é MIT; o projeto declara checkpoints CTC permissivamente licenciados Apache-2.0, incluindo a família `jonatasgrosman/wav2vec2-large-xlsr-53-*` para português. O código usa PyTorch, faster-whisper, Transformers, NumPy e soxr.

Técnicas que merecem um benchmark controlado:
1. VAD por energia em janelas curtas para localizar regiões vocais.
2. Empacotamento das regiões cantadas em janelas de inferência, preservando o mapeamento para o relógio original.
3. Uma passagem CTC compartilhada por música, em vez de recalcular emissões por segmento.
4. Alinhamento de referência com curinga entre linhas para absorver introduções, instrumentais, ad-libs e repetições que não constem na letra fornecida.
5. Ajuste dos finais das palavras ao último frame vocal, evitando que uma palavra se estenda por uma pausa instrumental.
6. Gate de qualidade que rejeita alinhamentos forçados ruins em vez de sempre devolver uma resposta aparentemente válida.

Limites da evidência publicada: os benchmarks apresentados pelo autor são de uma música ao vivo em alemão, com medições em Apple M5 Pro e AMD Ryzen 7 8845HS. O projeto relata boa repetibilidade e erro baixo nesse conjunto próprio, mas isso não demonstra qualidade em português brasileiro, em Windows, em Xeon antigo ou em gravações de louvor. A licença do pacote não substitui a licença individual dos pesos.

Decisão: candidato para execução em *shadow mode* após preparar stems vocais e o conjunto pt-BR autorizado. Não substituir WhisperX nem instalar como dependência padrão antes de comparar as mesmas faixas e letras contra referência humana independente.

## Candidato de separação vocal: turbo-roformer / BS-RoFormer

Repositório: https://github.com/LoggeL/turbo-roformer

O código é MIT, mas os pesos do modelo são fornecidos por terceiros e têm termos próprios; o repositório informa que não redistribui os pesos. A implementação anuncia caminho rápido CPU em Linux x86-64 com AVX512-BF16. Em Windows e em CPUs sem esse conjunto de instruções, usa caminho PyTorch FP32 sem benchmark de velocidade publicado. A medição divulgada de 4:12 em CPU Ryzen 7 8845HS não pode ser projetada para Intel mais antigo ou Xeon diferente.

Decisão: não empacotar pesos nem tornar essa separação padrão. Primeiro validar licença dos pesos, compatibilidade Windows, consumo de RAM/tempo e se a separação preserva consoantes e sílabas. Separação pode remover ruído instrumental, mas também pode deformar a voz.

## Arquitetura experimental recomendada

Comparar, por faixa, as seguintes saídas com a mesma referência humana:
- A: WhisperX atual sobre mix original (baseline).
- B: WhisperX atual sobre stem vocal isolado.
- C: turbo-lyrics sobre o mesmo stem vocal.
- D: se houver modelo de separação com licença e Windows compatíveis, comparar a separação alternativa sem mudar o alinhador.

Registrar modelo e hashes, versão do worker, origem do stem, licença, hardware, CPU/RAM/tempo, cobertura, omissões/extras, mediana/P95 de início/fim/ponto médio, drift e estabilidade entre execuções. A avaliação deve isolar section_id, occurrence_id e layer. Não calibrar thresholds olhando somente a própria saída do motor.

## Segurança de aplicação

- WhisperX permanece como fallback até a alternativa superar o baseline no conjunto pt-BR.
- Toda alternativa começa desativada e em modo sombra; não altera cues de reprodução.
- Perfis continuam NeedsReview até revisão humana.
- Não aplicar score CTC como probabilidade calibrada; sua distribuição deve ser comparada empiricamente com erro temporal.
- Não baixar pesos automaticamente sem consentimento, hash, licença e armazenamento identificado.
- Não adicionar gravações, letras protegidas, stems ou dados pessoais ao Git.

## Próxima execução que depende de material real

São necessários três áudios autorizados, distintos musicalmente, com letras revisadas e anotações temporais independentes. Para testar separação vocal, fornecer também stems ou autorizar processamento local de cópias. Sem esses materiais, CI consegue validar o software e os contratos, mas não consegue determinar se a sincronização cantada ficou mais precisa.

## Outros candidatos encontrados nesta rodada

### w2v-bert-2.0-music-lyrics-ctc (MIT)
Model card: https://huggingface.co/mrfakename/w2v-bert-2.0-music-lyrics-ctc

- Modelo CTC treinado em mix completo de música, sem exigir separação vocal, com vocabulário multiescrita e cabeças auxiliares de atividade vocal (VAD) e F0/voicing.
- Pode alinhar texto conhecido e fornecer onsets de palavra/sílaba. O próprio model card alerta que os finais das palavras não são confiáveis e que limites muito precisos exigem um modelo de fronteira adicional.
- Tamanho informado: 0,6B parâmetros em F32. A licença publicada é MIT, mas o custo de memória/CPU e a qualidade em português brasileiro não estão demonstrados.
- Decisão: candidato opcional para detectar atividade vocal e comparar onsets em shadow mode; não usar como fonte única de início/fim nem como padrão para máquinas de pouca RAM.

### Singhouse / lyricsync — fusão acústica CTC
Repositório: https://github.com/singhouse/singhouse
Documento técnico: https://github.com/singhouse/singhouse/blob/main/lyricsync/ALIGNMENT.md

- A arquitetura combina stem vocal, VAD, alinhamento fonético de sequência, estados filler entre palavras e até quatro modelos CTC; usa mediana dos limites e marca palavras quando os votantes divergem.
- O projeto relata resultados próprios em Jamendo e conjuntos multi-voz, com melhora ao combinar CTC. São métricas publicadas pelo próprio projeto e não podem ser extrapoladas para pt-BR.
- O repositório é AGPL-3.0 e os modelos/idiomas de cada votante precisam de auditoria individual. Não copiar código nem dependências sem revisão de compatibilidade da licença e dos modelos com o projeto Lyravoxen.
- Decisão: usar como referência de arquitetura para voto/discordância e estados filler; procurar modelos de voz/canto licenciados para português antes de testar uma fusão equivalente.

### Echora MMS 300M / Echora Kara
Model cards: https://huggingface.co/hcX02/echora-mms-300m-multilingual-lyrics-forced-aligner e https://huggingface.co/hcxlabs/echora-kara-700m-muq

- O MMS 300M documenta inglês, japonês, coreano, espanhol, indonésio, urdu e hindi; não documenta português. O model card restringe o uso a fins pessoais não comerciais.
- Echora Kara 700M MuQ é publicado sob CC-BY-NC-4.0 e depende de encoder musical MuQ; não é candidato para incorporação comercial/distribuição ampla.
- Decisão: não incorporar ao Lyravoxen. A ausência de pt-BR e as restrições de licença eliminam esses pesos da trilha de produção.

## Ordem de prioridade atual

1. turbo-lyrics: primeiro candidato para shadow benchmark pt-BR porque registra alinhador português Apache-2.0 e técnicas específicas para stem vocal.
2. w2v-bert-2.0-music-lyrics-ctc: teste experimental de VAD/onsets em mix completo, condicionado a medição de RAM e precisão pt-BR; não usar finais de palavras como verdade.
3. Arquitetura de fusão CTC do Singhouse: estudar estados filler, mediana dos votantes e sinalização de desacordo; não reutilizar código AGPL sem decisão formal de licença.
4. Echora: não usar no produto enquanto idioma/licença não forem compatíveis.

Todos os candidatos começam em modo sombra. O critério de promoção é melhora reproduzível contra o WhisperX atual nas mesmas gravações pt-BR autorizadas, com erro temporal e consumo medidos em Windows e hardware Intel/Xeon. Nenhum resultado publicado por terceiros substitui essa comparação.

## Auditoria de compatibilidade PT-BR — catálogo mVocalToolkit e alinhadores locais (2026-12-08)
- Catálogo oficial `Megageorgio/mVocalToolkit-catalog`, commit/blob `62833fcc040693d5cd3461ad6b4765f1698817c5`, contém 57 modelos. A inspeção de todos os engines `sofa`, `hubertfa`, `tifa` não encontrou modelo com idioma `pt`. Os itens portugueses (IDs 45–53) são WFL-ASR/MCFL de segmentação fonética, não alinhadores cantados por palavra. Portanto, mVocalToolkit pode estar instalado e anunciar Portuguese para outras tarefas, mas o catálogo público atual não oferece alinhador SOFA/HubertFA/TIFA PT-BR pronto. Não habilitar Align para pt só porque existe modelo de segmentação.
- `falabrasil/ufpalign` é alinhador fonético para Português Brasileiro (Kaldi), MIT, gera TextGrid multinível (fonemas, sílabas, palavras, transcrição fonética e ortográfica), mas o upstream declara Linux-only e requer Kaldi/Praat. É uma referência brasileira relevante e possível serviço isolado futuro; não é drop-in Windows nem default do app.
- `LoggeL/turbo-lyrics` é o candidato mais forte para benchmark sombra: alinhamento de letra conhecida sobre vocal stem, CTC/Viterbi, VAD e gate de qualidade; registra checkpoint Portuguese `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; código MIT e README declara checkpoints CTC registrados Apache-2.0. Fornece palavras com start/end/score, não exige Whisper para referência conhecida, usa CPU e reporta benchmarks de terceiros em Intel/AMD/Apple recentes. Dependências principais: PyTorch >=2.3, Transformers >=4.40, faster-whisper, soxr, NumPy; README declara primeiro download de aproximadamente 2 GB. O projeto classifica Linux/macOS e CI testa Ubuntu/macOS, não Windows; portanto Windows 10/11, CPU AVX2 e Xeon/i5 precisam smoke test dedicado antes de qualquer distribuição. Não assumir performance/precisão PT-BR cantado com base no benchmark alemão.
- `singhouse/lyricsync` tem biblioteca separada dual MIT/AGPL-3.0-only; a implementação documentada usa modelos CTC ingleses (HuBERT/wav2vec2) e não prova suporte PT-BR. Pode-se estudar conceitos de filler states, Viterbi e fusão; não copiar componentes AGPL para o Lyravoxen sem decisão formal. O app Singhouse é AGPL-3.0.
- Plano recomendado: adaptar turbo-lyrics como engine opcional/isolado (venv separado, CPU, cache e cancelamento) e testar primeiro em modo shadow sobre três gravações cantadas PT-BR autorizadas; manter WhisperX como baseline. Comparar erro mediano/P95, cobertura, omissões/extras, repetições, deriva, RTF, RAM e CPU em Windows real. Só promover se passar gate humano e de hardware. mVocalToolkit fica como catálogo multi-engine e alinhador alternativo onde haja modelo compatível; UFPAlign é rota brasileira de laboratório Linux.
- Nenhum resultado externo substitui corpus próprio, não há evidência ainda de desempenho em louvor PT-BR nem de compatibilidade Windows de turbo-lyrics. Score musical permanece 92/100.
Fontes primárias: https://github.com/Megageorgio/mVocalToolkit-catalog/blob/main/catalog.json ; https://github.com/falabrasil/ufpalign ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/singhouse/singhouse/tree/main/lyricsync .


## Lote B2 — runner turbo-lyrics isolado e smoke Windows (2026-12-08)
- Commit de serviço/runner: `cce03748058beff52ab23998567172277008b5cd`. Adicionou `TurboLyricsLocalService.cs`, ambiente venv separado, instalação de turbo-lyrics v0.1.0 por commit upstream imutável, reuso do snapshot WhisperX PT-BR, fingerprint SHA-256 do snapshot, smoke de carregamento FP32 CPU, executor sem shell com timeout/cancelamento e parser de resultado em preview. Adicionou workflow dedicado `.github/workflows/turbo-lyrics-windows-compat.yml`.
- Windows compat run `47996230186` no SHA `cce03748058beff52ab23998567172277008b5cd`: COMPLETED/SUCCESS. Python 3.11.9, PyTorch 2.15.0+cpu, turbo-lyrics 0.1.0, Transformers 4.57.6; baixou checkpoint PT-BR pinned e carregou modelo CTC em CPU com FP32; log contém `WINDOWS_CPU_TURBO_LYRICS_MODEL_LOAD_OK`. Isso comprova instalação e load no Windows, não inferência em canto.
- Build Windows #2944/run `47996230099` falhou antes do build porque OfflineTests compilou a classe real WhisperXSetupService junto com o shim `WhisperXContractTestShims.cs`. Correção commit `481fe4204c8b0811d2371c9f7aaf95f3a9b1e935`: removeu o Compile Include duplicado e ampliou o shim com DataRoot/IsPrepared. CI #2945/run `47996357112`: OfflineTests, C# static checks, AI parity, assets, WhisperX, Worker e formulário público passaram; página remota móvel em execução na última consulta, build ainda pendente.
- Auditoria adicional do upstream `turbo-lyrics/audio.py`: decode usa `subprocess.run(["ffmpeg", ...])` e requer ffmpeg disponível em PATH. O worker atual ainda precisa ler `DataRoot/ffmpeg.path`, validar o executável e prefixar sua pasta ao PATH herdado antes de executar. Não declarar fluxo áudio completo até corrigir e testar decode.
- Próxima etapa: (1) aguardar #2945 terminal; (2) corrigir PATH FFmpeg no worker; (3) fortalecer workflow Windows com teste de criação de venv a partir do Python já em venv e decode WAV via ffmpeg; (4) integrar controles de preparar/selecionar vocal stem/alinhamento/preview na área IA Musical, sem aplicação automática; (5) portar seletivamente para Principal e aguardar CI independente.
- O alinhador requer vocal stem WAV e letra conhecida; checkpoint é treinado em fala Common Voice, não canto. Resultado deve continuar shadow/NeedsReview. Progresso oficial 92/100.
