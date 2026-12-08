

## Verificação do modelo atualmente usado pelo WhisperX (2026-12-07)
- O worker fixado utiliza `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`. O model card oficial do Hugging Face declara Apache-2.0, fine-tuning para português com Common Voice 6.1 e entrada de áudio a 16 kHz. O benchmark informado pelo autor é fala Common Voice, não canto PT-BR; não usar o WER publicado como prova de sincronismo musical.
- Model card: https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese
- Consequência: o alinhador existente é tecnicamente legítimo e redistribuível sob Apache-2.0 com avisos, mas sua adequação para canto precisa de corpus real. A nova comparação com MFA PT-BR deve ser controlada e usar as mesmas gravações, letra exata, duas anotações humanas e adjudicação.


## Descoberta de modelo PT-BR adicional — MFA (2026-12-07)
- O repositório oficial `MontrealCorpusTools/mfa-models` contém modelo acústico `Portuguese MFA acoustic model v2.0.0` e dicionário separado `Portuguese (Brazil) MFA dictionary v2.0.0`. Isso é mais específico para PT-BR do que o modelo acústico português genérico.
- Model card do acústico: idioma Portuguese, dialeto não especificado, GMM-HMM, MFCC + pitch, treinado em 2022-03-25, licença CC BY 4.0, compatível com MFA 2.0.0. O README declara que foi treinado em fala lida/ambiente de baixo ruído e que condições divergentes podem exigir ajuste de beam; isso é uma limitação importante para canto, reverb, backing vocals e instrumentos.
- Dicionário brasileiro: dialect Brazil, 32.841 palavras, phone set MFA, versão 2.0.0, licença CC BY 4.0. O README orienta acrescentar variantes de pronúncia reduzida, o que pode ser relevante para contrações/canto; novas pronúncias precisam respeitar o phone set.
- URLs: https://github.com/MontrealCorpusTools/mfa-models/tree/main/acoustic/portuguese/mfa/v2.0.0 e https://github.com/MontrealCorpusTools/mfa-models/tree/main/dictionary/portuguese/brazil_mfa/v2.0.0.
- Proposta: harness experimental MFA PT-BR com o dicionário brasileiro, comparado contra WhisperX existente nas mesmas três gravações reais. Não substituir WhisperX nem somar score sem corpus cantado. MFA pode falhar em notas sustentadas, melismas, palavras cantadas fora da pronúncia lexical, ad-libs e sobreposição vocal; manter revisão humana e fallback.
- Compliance: CC BY 4.0 exige atribuição e indicação de alterações; manter LICENSE/README/citação junto do modelo se redistribuído. Preferir download direto pelo app e registrar hash, licença e versão. Não copiar o corpus de treinamento para o Lyravoxen.


## Auditoria de consistência do motor — achado para correção após CI #2689/#2690 (2026-12-07)
- Em `MainWindow.AiSyncProfiles.cs`, a versão persistida como engine para o caminho ASR declara `whisper.net-1.9.1-token-timestamps`, mas o `.csproj` das duas variantes fixa Whisper.NET 1.8.1. Corrigir o identificador para 1.8.1 para que cache/diagnóstico não atribua versão falsa.
- Quando `forcedAlignmentUsed` é true, o perfil substitui os tempos pelos cues WhisperX, mas `SyncProfile.Confidence` continua escolhendo a média de similaridade dos alinhamentos manuais anteriores quando `_manualDraftWordAlignmentCount > 0`. O perfil pode, portanto, salvar métrica textual que não corresponde ao conjunto final de cues. Corrigir para usar `forcedAlignmentResult.LexicalCoverage` quando o WhisperX foi realmente aceito; manter o valor explicitamente descrito como cobertura/similaridade lexical, nunca confiança acústica.
- Melhorar `ReferenceDescription` para distinguir cobertura de quantidade de palavras (`Words.Count / ExpectedWordCount`) de similaridade lexical retornada pelo worker. Não alterar limiares nem promover NeedsReview.
- Adicionar guard estático em `tests/csharp_lint.py` para impedir divergência entre versão do pacote e engine version, e garantir que o caminho forced-alignment use sua própria cobertura lexical.
- Não enviar esta correção enquanto #2689 Principal e #2690 Equipe estiverem em execução, para não cancelar CI. Os dois runs cobrem a bateria nova de testes lexicais adicionada nas branches.


## Correção de verificação do runtime ComfyUI (2026-12-07)
- Correção metodológica: a API de GitHub Releases consultada para `Comfy-Org/ComfyUI_windows_portable` não existe/retorna 404; portanto não manter uma afirmação de que esse repositório publicou uma release/tag/IDs próprios.
- A documentação oficial vigente está em `Comfy-Org/ComfyUI/docs/installation.md` e fornece links de download direto via `https://github.com/Comfy-Org/ComfyUI/releases/latest/download/...` para NVIDIA, AMD, Intel e NVIDIA legacy cu126. A mesma documentação alerta que Portable não é recomendado para usuários comuns e recomenda Comfy Desktop; também descreve Python 3.13/CUDA 13 para o pacote NVIDIA atual e a variante cu126/Python 3.12 para NVIDIA GTX 10 ou mais antiga.
- A documentação diz que o pacote NVIDIA contém `advanced\\run_cpu.bat`; AMD/Intel não têm launcher CPU. O Lyravoxen deve invocar o runtime como processo filho sem abrir console visível, após validar o pacote e o comando correspondente. CPU-only será perfil experimental, não promessa de desempenho.
- Não foi possível confirmar hash SHA-256 e tamanho estáveis a partir da documentação; não afirmar que estão publicados em todos os pacotes. O provisionador deve buscar metadados de release no momento do download, validar SHA-256 se houver digest oficial e, se não houver, usar HTTPS + tamanho máximo + verificação de estrutura + aviso de que a origem não forneceu digest. Nunca usar URL `latest` sem registrar a tag/asset efetivamente resolvidos.
- Link de referência oficial: https://github.com/Comfy-Org/ComfyUI/blob/master/docs/installation.md#-windows-portable
- A decisão de não empacotar runtime/modelos no instalador-base permanece correta.


## Pesquisa complementar de modelos visuais — 2026-12-07

### Imagem
- Adicionar **Tongyi-MAI/Z-Image-Turbo** como candidato prioritário para perfil equilibrado/mais acessível: 6B, Apache-2.0 no model card oficial e indicação de que cabe em GPU de 16 GB; não confundir a latência de H800 com velocidade de GPU doméstica. Fonte oficial: https://huggingface.co/Tongyi-MAI/Z-Image-Turbo e https://github.com/Tongyi-MAI/Z-Image.
- Manter **FLUX.2 Klein 4B** como candidato de qualidade/edição, sujeito à verificação do model card e arquivos de peso exatos. Guias independentes recentes apontam cerca de 13 GB de VRAM, mas isso não é benchmark do Lyravoxen e deve ser medido em hardware real.
- FLUX.2 Klein 9B/FLUX.2 dev e outros checkpoints com licença não comercial não podem ser default de produto sem autorização/licença específica. A licença do código do repositório FLUX não substitui a licença do checkpoint.
- Avaliar HiDream-O1-Image (MIT), GLM-Image (MIT), LongCat-Image (Apache-2.0) e Qwen-Image 2512 (Apache-2.0) somente após validação do model card, encoder/VAE, espaço total, VRAM e compatibilidade ComfyUI. Qwen-Image-2.1 tem licença de pesquisa/não comercial e não deve ser padrão de distribuição comercial.

### Vídeo
- Manter **Wan2.2 TI2V-5B** como perfil local inicial de menor porte dentro da família Wan; o template oficial exige o modelo 5B, UMT5 XXL e VAE. Medir footprint completo e VRAM com offload antes de oferecer.
- Adicionar **LongCat-Video** (https://github.com/meituan-longcat/LongCat-Video) como candidato de alta qualidade/continuação longa: repo e pesos sob MIT segundo o projeto, 13.6B, T2V/I2V/continuação, declara 720p/30fps; requer CUDA e instalação complexa. Não assumir que roda em GPU comum nem que gera em minutos em qualquer máquina.
- **LTX-2.5** permanece candidato para áudio+vídeo nativos, mas código Apache-2.0 não significa que os pesos estejam irrestritos; validar a licença de cada peso/encoder e condições de uso antes de qualquer download/distribuição.
- **MiniMax H3** e **HunyuanVideo** só entram em matriz comparativa após revisão da licença comunitária e restrições territoriais/receita; não são defaults.

### Matriz por hardware (proposta, a confirmar por detecção/benchmark)
- Sem GPU dedicada ou VRAM baixa: oferecer pesquisa e edição simples, não prometer geração local de vídeo. Considerar geração de imagem de baixo consumo/CPU apenas se um modelo e backend realmente suportarem.
- 8–12 GB VRAM: modo experimental/quantizado com offload, resoluções e duração reduzidas; não anunciar 720p ou qualidade máxima sem teste.
- 16 GB VRAM: testar Z-Image-Turbo e FLUX.2 Klein 4B quantizado; vídeo curto em offload só se os requisitos medidos forem atendidos.
- 24 GB VRAM: avaliar Wan2.2 TI2V-5B 720p com offload e maior qualidade de imagem; não prometer velocidade específica.
- 32 GB+ VRAM ou múltiplas GPUs: avaliar LTX-2.5/LongCat e modelos maiores, conforme requisitos oficiais.
- Esta matriz é uma política de detecção a implementar, não garantia de compatibilidade. O aplicativo deve calcular espaço total de pesos, encoder, VAE, cache e temporários antes do download.

### Nota de rigor
As tabelas de VRAM e rankings de blogs servem apenas para descobrir candidatos. O critério final será model card oficial + licença + teste reprodutível em Windows + qualidade de saída avaliada por prompts de referência. Não atribuir 10/10 sem teste cego comparativo e relatório de hardware.
# Lyravoxen — IA multimodal e excelência de sincronismo
## Pesquisa técnica, backlog executável e critérios de qualidade
Data do registro: 2026-12-07
Escopo: Windows Principal `feature/ai-sync-original-left` e Equipe `feature/ai-sync-equipe-right`.

> Este documento registra o que foi pesquisado, o que é proposta e o que ainda precisa ser implementado/validado. Um repositório público ou uma licença permissiva não prova, por si só, qualidade, compatibilidade ou precisão em português brasileiro cantado.

## 1. Regras de continuidade e escopo
- Não alterar `main`, não fazer merge e não fechar PR.
- Não misturar Android/DeX/PhoneBox, ArteMica ou quizzes.
- Não alterar XAMLs, geometria, tema ou identidade visual das duas variantes sem autorização específica.
- Preservar pesquisa musical/geral WebView2, Biblioteca offline, Ao Vivo, Próxima Música, Pedidos, timeline por VideoId, controle remoto, projeção e fallback.
- A IA visual é um subsistema isolado; não pode substituir, atualizar ou contaminar Whisper.NET/WhisperX.
- Toda mudança funcional aplicável deve ser espelhada nas duas branches, mas os layouts permanecem independentes.
- NeedsReview continua sendo revisão humana; jamais promovê-lo automaticamente a Validated.
- Não inventar evidências, builds, testes, percentuais ou medições.
- Não exigir PowerShell, Python manual, terminal ou edição manual de JSON do usuário. Preparação/diagnóstico devem ser feitos pela UI do aplicativo.
- Engenharia reversa somente de código aberto e documentação pública, protocolos documentados e formatos de arquivo autorizados. Não quebrar DRM, autenticação, paywall, licença, proteção de acesso ou APIs privadas.

## 2. Situação comprovada no início deste registro
- D1 Windows CI #2687 Principal e #2688 Equipe: terminal `completed/success`.
- Cada run publicou três artefatos: Windows x64, Portable ZIP e Installer EXE. IDs/tamanhos e SHAs estão registrados em `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md`.
- Motor de sincronismo musical: 92/100. Restam 6 pontos de evidência acústica real e 2 pontos de aceite físico Windows/Holyrics/projeção. Builds verdes não adicionam esses pontos.
- Assistente IA existente: Biblioteca offline e pesquisa online WebView2; não é chatbot geral nem gerador visual. Geração de imagem/vídeo ainda não está implementada.
- Últimos HEADs antes deste documento: Principal `a64526058907426475137f31d6d9367d36875be2`; Equipe `395dbb0e49488c4bc0b544fde060bd24a6a5ffd4`.

## 3. Pesquisa open-source — sincronismo musical
As ferramentas abaixo são candidatas a experimentos/adaptadores; não são automaticamente aprovadas para produção. Não criar um segundo pipeline sem provar ganho mensurável.

| Tecnologia | Uso potencial | Licença verificada no repositório | Decisão |
|---|---|---|---|
| WhisperX — https://github.com/m-bain/whisperX | ASR + alinhamento forçado palavra/segmento e diarização | BSD-2-Clause | Manter como referência e pipeline existente; melhorar PT-BR cantado com avaliação humana |
| stable-ts — https://github.com/jianfch/stable-ts | estabilização de timestamps, regrouping e refinamento | MIT | Adaptador experimental offline para comparar drift; não substituir WhisperX sem benchmark |
| Montreal Forced Aligner — https://github.com/MontrealCorpusTools/Montreal-Forced-Aligner | alinhamento de fonemas com dicionário/modelo acústico | MIT | Experimento separado para PT-BR; exige modelo/dicionário compatível e preparação |
| whisper-timestamped — https://github.com/linto-ai/whisper-timestamped | timestamps por palavra e estimativa de confiança | AGPL-3.0 | Apenas avaliação isolada; não incorporar ao produto sem revisão de obrigações AGPL |
| whisper.cpp — https://github.com/ggml-org/whisper.cpp | inferência local quantizada e CPUs sem AVX/GPUs diversas | MIT | Referência de fallback/benchmark; Whisper.NET atual permanece até prova de compatibilidade e ganho |
| Demucs — https://github.com/facebookresearch/demucs | separação vocal/acompanhamento para melhorar áudio difícil | MIT | Experimento opt-in: comparar alinhamento com vocal isolado e original; custo alto de RAM/CPU/GPU |
| librosa — https://github.com/librosa/librosa | DSP, onset, chroma, energia, análise de áudio | ISC | Ferramentas de diagnóstico/feature extraction, não alinhador por si só |
| Spotify Basic Pitch — https://github.com/spotify/basic-pitch | transcrição de notas/instrumentos polifônicos em MIDI | Apache-2.0 | Complementar para estrutura musical e apoio de beat/bar detection, nunca substituir letra |
| FFmpeg — https://github.com/FFmpeg/FFmpeg | normalização, conversão, resampling, canais e extração de áudio | LGPL/GPL conforme build/opções | Padronizar entrada e documentar build flags/licenças; validar áudio original sem alteração destrutiva |

### Estratégia de sincronismo a atingir
1. Preservar letra original e metadados exatamente como inseridos; nenhuma normalização destrutiva.
2. Detectar idioma, sample rate, canais, clipping, silêncio, ruído, clipping, duração e loudness; registrar o relatório.
3. Separar vocal somente quando a avaliação de qualidade indicar benefício; manter a trilha original como referência de tempo.
4. Rodar ASR para hipótese de letra/transcrição, mas usar a letra cadastrada como ground truth quando o usuário a fornece.
5. Alinhar a letra conhecida com forced alignment PT-BR; quando não houver modelo compatível, usar alinhamento híbrido por fonemas/sílabas + energia/onsets, marcado como baixa confiança.
6. Combinar timestamps de WhisperX, stable-ts e MFA apenas em modo experimental, comparando por erro absoluto e drift; não fazer média cega entre alinhadores.
7. Detectar repetições de refrão, versos duplicados, vocalizações, melismas, backing vocals e palavras não pronunciadas. Não inventar timestamps para trechos ausentes.
8. Refinar fronteiras por energia, espectrograma, fonemas e onsets, respeitando duração mínima/máxima configurável e pausas musicais.
9. Modelar drift por seção e ocorrência: verso, refrão, ponte, intro/outro; detectar saltos de andamento, rubato e mudanças de versão.
10. Exibir confiança por palavra/linha/seção, origem do timestamp, divergência entre motores e justificativa de NeedsReview.
11. Oferecer editor de correção humana com ajuste de palavra, bloco, seção, deslocamento global e comparação A/B; registrar quem/como/quando revisou.
12. Reutilizar timeline por VideoId quando a origem é idêntica; não aplicar automaticamente sincronismo de gravação diferente.
13. Fallback explícito para sincronismo legado e modo manual; manter sincronismo palavra a palavra e projeção.
14. Guardar resultados em cache por hash do áudio + hash da letra + versão do modelo + parâmetros; invalidar quando qualquer elemento mudar.
15. Manter execução reprodutível: seeds/configuração, versão de modelos, CPU/GPU, tempos, memória, logs e checksum.

### Métricas obrigatórias para 6 pontos acústicos
- 3 gravações reais autorizadas em PT-BR, cobrindo pelo menos estilos/andamentos diferentes.
- Letra exata de cada gravação; duas anotações humanas independentes e adjudicação de divergências.
- Duas execuções por gravação com mesmo conjunto de parâmetros e relatório de reprodutibilidade.
- Cobertura de palavras alinhadas; omissões; extras; inserções; substituições; palavras fora de ordem.
- Erro absoluto por palavra/linha: mediana, P95, máximo e distribuição; drift acumulado e por seção/ocorrência.
- Avaliação separada de início/fim de palavra e sincronismo visual percebido.
- CPU, RAM, GPU/VRAM, duração de preparação/alinhamento e estabilidade em hardware alvo.
- Limiares de aprovação devem ser definidos antes de observar resultados; anotar qualquer exceção e justificar.
- NeedsReview só vira Validated após adjudicação humana explícita. Sem dados reais, manter 92/100.

## 4. Pesquisa open-source — imagem e vídeo
| Tecnologia | Função | Licença/observação | Decisão |
|---|---|---|---|
| ComfyUI — https://github.com/Comfy-Org/ComfyUI | grafo de execução, API HTTP/WebSocket e workflows JSON | GPL-3.0 | Runtime separado, baixado pelo app; análise de conformidade GPL antes de redistribuição |
| ComfyUI Windows Portable — https://github.com/Comfy-Org/ComfyUI_windows_portable | pacotes Windows oficiais NVIDIA/AMD/Intel | pacotes multi-GB; releases publicam hashes | Download sob demanda, validar hash/arquitetura e espaço livre; não embutir no installer base |
| ComfyUI workflow_templates — https://github.com/Comfy-Org/workflow_templates | templates oficiais de workflows | MIT | Pode servir de base para presets com aviso de copyright/licença e validação de schema |
| Wan2.2 — https://github.com/Wan-Video/Wan2.2 | texto/imagem para vídeo, incluindo TI2V-5B | Apache-2.0 no repo; pesos e dependências também devem ser verificados | Candidato de vídeo local; alto consumo de VRAM/disco |
| LTX-2 — https://github.com/Lightricks/LTX-2 | vídeo e áudio generativos | código Apache-2.0; pesos podem ter licença separada | Candidato avançado após revisão de pesos e hardware |
| FLUX.1 — https://github.com/black-forest-labs/flux | imagem e edição | licença varia por checkpoint; Schnell Apache-2.0, dev não comercial | Não presumir licença uniforme; selecionar apenas checkpoint permitido |
| FLUX.2 Klein | geração/edição de imagem | verificar model card/licença do peso exato e memória antes da adoção | Candidato, não aprovado como default até confirmar licença/VRAM |
| FFmpeg | mux/demux, codec, thumbnails, áudio e vídeo final | LGPL/GPL conforme build | Utilitário de mídia com configuração de build documentada |

### Regras do Assistente IA multimídia
- Preservar pesquisa WebView2 e Biblioteca offline.
- Criar áreas internas Imagem e Vídeo no painel existente, sem alteração de layout global.
- Separar modo Local e Online. Local usa recursos do PC; Online é opcional, com provedor, credencial, termos e custos claramente apresentados.
- Detectar GPU vendor/model, VRAM, RAM, CPU, AVX e espaço livre antes de oferecer modelo.
- Perfis Econômico/Equilibrado/Alta qualidade só podem aparecer quando suportados pelo hardware detectado.
- Não prometer geração local em CPU/GPUs incompatíveis; não instalar modelos automaticamente sem espaço suficiente e consentimento.
- O app gerencia download, verificação SHA-256, extração segura, instalação, health-check, start/stop, atualização, reparo e logs; nenhum terminal externo.
- O servidor local deve escutar somente loopback (`127.0.0.1`), nunca LAN; usar porta efêmera, token local quando suportado, timeout e encerramento controlado.
- Bloquear caminhos ZIP traversal, symlinks não permitidos, payloads arbitrários, nós customizados desconhecidos e workflows com endpoints externos sem consentimento.
- JSON é formato de workflow; usuário interage com Importar/Exportar/Restaurar padrão. Mostrar nome, descrição, miniatura, versão e requisitos, sem obrigar edição manual.
- Presets incluídos no installer/portable devem ser pequenos; runtime e pesos ficam fora do pacote base, em diretório gerenciado sob AppData/ProgramData.
- Galeria de projetos com prompt, seed, modelo, versão, parâmetros, data, outputs e reexecução; guardar metadados sem alterar outputs.
- Fila com cancelar, progresso real, ETA somente quando calculável, retry, histórico e tratamento de falha.
- Salvar outputs em diretório escolhido; nunca sobrescrever arquivos sem confirmação.
- Licenças de runtime, pesos, templates, nós e dependências devem ser registradas individualmente em `THIRD_PARTY_NOTICES`.

## 5. Melhorias transversais da IA
- Um catálogo de modelos com capabilities, licença, tamanho, hardware mínimo/recomendado, hash, versão e origem.
- Um roteador que seleciona motor pela tarefa (ASR, forced alignment, vocal separation, imagem, vídeo) sem cruzar subsistemas.
- Observabilidade: logs estruturados, correlation ID, etapa, duração, consumo, erro, retries, cache hits e versões.
- Segurança: paths confinados, validação de URL, allowlist de hosts, proteção SSRF, validação de arquivos, limites de tamanho, timeout, cancelamento e sanitização de HTML/logs.
- Offline-first para operações locais; nenhuma chamada de serviço remoto silenciosa.
- Atualizações atômicas com rollback; nunca deixar o app parcialmente instalado.
- Testes de contrato e golden fixtures; não usar testes sintéticos como substitutos de aceite real.
- Diagnóstico exportável em arquivo compactado sem segredos, PINs, tokens, dados pessoais ou conteúdo de letras não autorizado.
- Compatibilidade Windows 10/11 e CPU antiga; feature detection e fallback explícito.

## 6. Critério “10/10” — escala auditável
A escala 1–10 não é uma nota subjetiva. Cada dimensão só pode receber 10/10 quando todos os itens forem comprovados:
1. Precisão: métricas pré-definidas atingidas em corpus representativo e adjudicado.
2. Robustez: casos difíceis, ruído, variação de andamento, repetições e falhas tratados.
3. Desempenho: benchmark reproduzível em hardware mínimo e recomendado.
4. Compatibilidade: Windows 10/11 e máquinas alvo, incluindo sem AVX quando aplicável.
5. UX: fluxo completo, acessível, Ajuda/F1, estados vazios/erro/cancelamento e sem controles fictícios.
6. Segurança: auditoria de inputs, localhost, paths, rede, atualização e dependências.
7. Privacidade/offline: comportamento de rede transparente, dados locais e export seguro.
8. Recuperação: cancelamento, retry, cache, rollback, retomada de tarefas e não corrupção.
9. Testabilidade: testes unitários/contrato/integração e evidência real versionada.
10. Manutenibilidade: documentação, arquitetura isolada, licenças, observabilidade e compatibilidade.

Estado atual de nota: **não atribuído** até que o scorecard por feature seja implementado com evidência. Não afirmar 10/10 por intenção, CI verde ou checklist escrito.

## 7. Lotes e critérios de saída
### Lote S — sincronismo musical (prioridade máxima)
- Auditar implementação existente; comparar sem substituir WhisperX.
- Adicionar benchmark stable-ts/MFA e experimento Demucs somente em harness separado.
- Melhorar relatório de diagnóstico, confidence e cache.
- Validar B2 com três gravações e humanos.
- Corrigir Ao Vivo/Próxima Música/Pedidos/VideoId/timeline/projeção/fallback sem regressão.
- Fechar 6 pontos acústicos e 2 físicos apenas com evidência.

### Lote V — multimídia
- Runtime adapter e manifesto de versões/hashes/licenças.
- Provisionamento ComfyUI oficial gerenciado pelo app.
- Presets seguros de imagem e vídeo.
- UI interna, fila, progresso, cancelamento, outputs e histórico.
- Import/export JSON, validação de schema e allowlist.
- Testar com hardware detectado e modelos realmente instalados; não simular geração.

### Lote Q — qualidade e compatibilidade
- Testes unitários, contratos, static lint, Help/F1, asset integrity, paridade funcional e CI Windows.
- Verificar instalador e portable nas duas variantes.
- Testar regressão de todas as funcionalidades anteriores à IA.
- Teste real no Windows 10 e CPUs antigas, além do hardware alvo.

## 8. Próximas ações e limites externos
1. Implementar S e V em commits pequenos e espelhados; não enviar push enquanto CI correspondente estiver ativa.
2. Construir e validar os pacotes atualizados em ambas as branches.
3. Para os 6 pontos acústicos, são indispensáveis as gravações autorizadas, letras exatas e anotações humanas; nenhum agente pode inventar essa evidência.
4. Para os 2 pontos físicos, é indispensável execução em máquinas/saídas reais Windows/Holyrics/projeção; CI não comprova.
5. Quando houver novos pacotes, entregar os caminhos de Actions e IDs de artefatos; o usuário não executará PowerShell.
6. Atualizar este documento, `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e `docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md` em cada lote.

## 9. Engenharia reversa — limites e método
Permitido: estudar repositórios open source, issues, commits, documentação, licenças, protocolos públicos, formatos JSON, exemplos de workflow e resultados de benchmark. Implementar adaptadores interoperáveis e testes próprios.
Não permitido: descompilar binários proprietários para copiar código, contornar login/assinatura/DRM, extrair chaves, usar endpoints privados, remover limites de serviço ou violar termos/licenças. Se um produto não documenta sua API, não será integrado por engenharia reversa invasiva.

---
Registro de propostas e descobertas; implementação e aceite são acompanhados separadamente.
## Retomada auditada — 2026-12-07 16:31 BRT
- Fonte principal consultada: `docs/COMANDO_RETOMADA_IA_MULTIMODAL_E_SYNC.md`.
- Últimos commits de código/teste registrados: Principal `b711480172a0fcd4dbff121e9835500e42ce6e08`; Equipe `5e23bfc1c5488ec9207cbc782434519a37cfbb7c`.
- HEAD documental conferido: Principal `8f7a505fbd11ed998b3ef2fbdfb86150f9973880`; Equipe `2c284859c39b9b90137f3e3dd4d50b159106eaf8`.
- CI Principal #2691/run `47899693284`: queued no SHA antigo `f30298bdff63a1b25829f4005020550b86d2677d`.
- CI Equipe #2692/run `47899698240`: queued no SHA antigo `5cbc214b170640bef1df32d800c3d9236a00d925`.
- CI Equipe #2693/run `47900524136`: startup_failure no SHA `b3a747aef1369b744748407dd73201c33f85e550`, sem jobs.
- Nenhuma das três CIs valida os commits finais de código/teste. Artefatos #2688/#2689 pertencem a versões anteriores; não distribuir como correção mais recente.
- Motor musical permanece 92/100: 6 pontos aguardam evidência acústica humana em três gravações autorizadas PT-BR; 2 pontos aguardam aceite físico Windows/Holyrics/projeção.
- Assistente IA: WebView2 e Biblioteca offline existem. Geração visual e runtime local gerenciado ainda não demonstrados como implementados; scorecard 10 dimensões sem nota até evidências.
- Próximo lote: investigar filas/runners; validar CI terminal exatamente nos HEADs de código/teste; depois testar Ao Vivo/Próxima Música/Pedidos/projeção e fluxo in-app B2; só então publicar novos Installer/Portable.
- Restrições preservadas: não alterar `main`, não mesclar, não fechar PR, não misturar variantes, não tocar Android/DeX/PhoneBox, ArteMica ou quizzes; não alterar layouts XAML.


## Ampliação técnica — IA atualizável, sincronismo de canto e pesquisa legal (2026-12-07)
### Decisões e descobertas novas
- O usuário solicitou maximizar implementação/testes nesta rodada, engines atualizáveis por opção Upgrade, pesquisa comparativa e engenharia reversa limitada à interoperabilidade legal. Prioridade permanece sincronismo musical. Pedido do indicador visual grande e verde **TESTAR REAL** quando todos os pré-requisitos de teste físico estiverem prontos.
- Pesquisa atual encontrou: mVocalToolkit (API local modular) com opções SOFA, HubertFA, TIFA, WFL-ASR, MCFL e mRefiner; turbo-lyrics (alinhamento CTC de letra conhecida e caminho ASR) como referência experimental; ATLAS como benchmark de canto expressivo; syncalong para LRC por linha. São candidatos para harness/benchmark, não dependências aprovadas. Fontes: https://github.com/Megageorgio/mVocalToolkit ; https://github.com/LoggeL/turbo-lyrics ; https://github.com/agiorgio99/atlas ; https://iainchesworthlabs.github.io/iclforge/karaoke/forced-alignment/ .
- Achado crítico: stable-ts foi arquivado em 2026-05-30 segundo a pesquisa consultada. Manter apenas como baseline congelado; não adotar como motor com upgrade futuro. Não confundir alinhadores de fala com canto. Evidência publicada de outros projetos não é evidência do Lyravoxen nem de PT-BR cantado.
- A avaliação experimental deve comparar WhisperX atual, MFA PT-BR, SOFA, HubertFA, TIFA e mRefiner (refinamento pós-alinhamento) no mesmo corpus, letra exata e anotação de referência. turbo-lyrics/CTC e qualquer fine-tune de canto só entram após verificação de licença de código E pesos. Modelo tuneperfect/tunestudio-aligner e base MMS encontrados em licença CC-BY-NC-4.0: não integrar como default redistribuível sem análise jurídica e aprovação de uso; a prioridade é opção comercialmente redistribuível ou treinamento próprio com dados autorizados. Não incorporar ctc-forced-aligner/modelos CC-BY-NC.
- SOFA/HuBERTFA/TIFA e mRefiner devem ser wrappers isolados atrás de IAlignmentEngine; capacidades, idioma, requisitos e licença declarados por manifesto. Não criar média cega entre motores: roteador seleciona candidato, comparador pontua fronteiras, cobertura, drift e divergência; consenso só quando métricas validadas; desacordo vira NeedsReview.
### Gerenciamento de versões e upgrade (novo requisito de produto)
- Criar catálogo/manifesto versionado de engines, modelos, dicionários, vocabulários, runtime e workflow packs: ID, semver/tag, revisão imutável, URL oficial, SHA-256 (obrigatório quando publicado; caso contrário integridade estrutural + TLS e aviso), tamanho, licença SPDX, origem, dependências, idiomas, capabilities, hardware mínimo/recomendado, versão mínima/máxima do app, changelog, assinatura/autenticidade e status de segurança.
- UI Assistente IA > Gerenciar IA: Verificar atualizações, Atualizar agora, selecionar versão, notas da versão, espaço necessário, compatibilidade, licença e consentimento. Canais Stable/Beta/Experimental separados; padrão Stable. Atualização não silenciosa, não substituir versão em uso durante tarefa; baixar para staging, validar hash/assinatura, instalar atomicamente, smoke-test, manter versão anterior e rollback. Atualizar runtime separadamente dos pesos e dos workflows; pin/reproducibilidade por projeto.
- Atualização automática pode notificar, mas instalação exige consentimento. Bloquear downgrade inseguro, dependências incompatíveis e pacote sem origem verificável. Exportar relatório de versões sem segredos.
- Gerenciador deve manter múltiplas versões quando o espaço permitir, snapshots de config, cache de modelos compartilhado com refcount, limpeza segura de versões não usadas, cancelamento e retomada de download, repair, uninstall e rollback. Mostrar armazenamento e custo; não fazer download de dezenas de GB sem confirmação.
- O motor musical e IA visual permanecem isolados. Atualizar ComfyUI/Python/modelos visuais não pode alterar Whisper.NET/WhisperX, e vice-versa.
### Engenharia reversa / auditoria legal
- Permitido: auditoria de código open-source conforme licença; leitura de documentação, issues, changelogs, formatos, protocolos e APIs públicas; testes de interoperabilidade black-box em interfaces autorizadas; análise de comportamento observável de arquivos próprios; comparação de resultados e reprodução independente de funcionalidades.
- Proibido: contornar DRM, autenticação, licenças, paywalls, rate limits, assinaturas, endpoints privados, proteção técnica ou extrair segredos; copiar código proprietário; usar dumps de modelos/dados sem direitos; violar termos. Guardar fonte, versão, licença, atribuição e alterações em THIRD_PARTY_NOTICES/SBOM. Separar clean-room notes quando a análise exigir.
- Para cada tecnologia candidata, gerar ficha: função, repo/model card oficial, licença do código, licença separada dos pesos/dados, dependências, risco de copyleft/non-commercial, atividade de manutenção, plataforma, benchmarks reproduzíveis, integração possível e decisão (adotar/experimentar/rejeitar).
### Bíblia — apenas registro para projeto futuro, NÃO implementar neste repositório Windows
- Próximo projeto de Bíblias próprias deve nascer com camada canônica independente de UI e sem misturar textos/licenças. Estudar USFM 3.2, USX, USJ/JSON como formatos de import/export; OSIS e API SWORD/JSword para interoperabilidade. Não ler/escrever diretamente o formato interno SWORD; usar API. Versificação, cânon, idioma, edição, revisão, copyright, licença, proveniência, notas, referências cruzadas e variantes devem ser metadados explícitos.
- Não copiar traduções protegidas. Cada texto precisa de licença/permite-uso comprovado e checksum; manter textos próprios do usuário separados. CC0 ou domínio público só após validação da edição/território. Nenhuma feature bíblica será adicionada ao Lyravoxen nesta etapa.
- Fontes: https://docs.usfm.bible/usfm/latest/introduction.html ; https://docs.usfm.bible/usfm/latest/release-notes.html ; https://wiki.crosswire.org/File_Formats ; https://crosswire.org/sword/develop/swordmodule/ .
### Critério de avanço e estado
- Esta atualização é pesquisa e decisão arquitetural documentada; não afirma integração de SOFA/HuBERTFA/TIFA/mRefiner nem runtime multimídia. Arquivos VisualAiRuntimeService.cs e VisualAiWorkflowService.cs não existem nas branches verificadas.
- Progresso musical permanece 92/100. IA multimídia continua sem score funcional. Nenhum ponto é concedido por pesquisa.
- Próximo lote executável: (1) runner/CI: runs #2691/#2692 continuam queued sem jobs disponíveis no endpoint consultado; #2693 startup_failure sem jobs; (2) implementar manifesto e UI de upgrade para motores/modelos já existentes sem alterar XAML global; (3) harness comparativo de alinhadores, primeiro com fixtures sintéticas e depois corpus real; (4) criar fluxo in-app para pacote B2 e exibir **TESTAR REAL** grande, verde e habilitado somente quando build atual, checks automatizados, evidência e instruções estiverem prontos; (5) implementar IA visual em etapas isoladas.
- Não mexer em main, não mesclar, não misturar variantes, não alterar layouts, não executar pushes concorrentes enquanto runner estiver bloqueado. Espelhar decisões nas duas branches.
