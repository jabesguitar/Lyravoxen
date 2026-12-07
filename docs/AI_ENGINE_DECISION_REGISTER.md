# Lyravoxen — Registro de decisões, propostas e continuidade do motor IA

Atualizado em: 2026-12-07  
Escopo: Lyravoxen Windows Desktop e motor de sincronização musical de letras.  
Fonte de verdade: commits e documentação desta branch. Este registro organiza o histórico; não substitui os documentos técnicos nem transforma propostas em decisões aprovadas.

## 1. Regras de governança e continuidade — aprovadas pelo usuário

- Continuar o projeto existente; não reiniciar nem descartar trabalho concluído.
- GitHub é a fonte de verdade. Registrar marcos em `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e documentos técnicos.
- Não alterar `main`, não fazer merge automático e não abrir PR sem autorização.
- Manter duas variantes Windows:
  - Principal: `feature/ai-sync-original-left`, navegação à esquerda.
  - Equipe: `feature/ai-sync-equipe-right`, navegação à direita.
- Replicar correções funcionais nas duas variantes sem destruir a geometria ou identidade de cada layout.
- Somente o layout novo. O Assistente IA fica embutido no workspace atual; não restaurar janela flutuante/destacada antiga.
- Não declarar build, teste, artefato, hash, aceite ou percentual sem evidência.
- Não misturar este escopo com Android/APK/DeX, ArteMica ou quizzes.
- Não tratar proposta do assistente como decisão aprovada sem confirmação explícita do usuário.

## 2. Requisitos funcionais históricos do Windows — preservar

Pedidos e critérios já registrados no histórico do projeto:
- Sincronização em blocos configuráveis de 1 a 10 linhas; linhas do bloco entram/saem juntas.
- Limpar a projeção ao fim da apresentação.
- Prévia de projeção editável e legível, inclusive em telas/TV.
- Salvar letras sem depender de vídeo; preservar título, autor, composição/intérprete e metadados informados.
- Busca de letras/hinos, preenchimento de metadados e cadastro manual quando a busca não encontrar a música.
- Fluxo para colar letras manualmente e sincronizá-las quando o reconhecimento automático falhar.
- Encerrar a projeção do Lyravoxen/Holyrics sem obrigar o usuário a pressionar ESC manualmente, mantendo controles de saída seguros.
- Evitar botões duplicados, controles inúteis e elementos fora da tela.
- Preservar o que já funciona; não quebrar reprodução ao vivo para executar preparação de IA.
- Ao Vivo, Pedidos e demais áreas devem permanecer separadas por responsabilidade. A Bíblia foi temporariamente retirada/excluída do escopo funcional em uma decisão anterior; não reintroduzir Bíblia ou microfone bíblico sem autorização explícita.

## 3. Motor de sincronização — arquitetura e decisões aprovadas

- O motor deve operar localmente, priorizando CPU e modo offline depois de os recursos/modelos serem preparados.
- WhisperX é o baseline/fallback de produção atual, com idioma `pt` e modelo fixado `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Não baixar modelo implicitamente durante uma execução offline.
- A reprodução/projeção ao vivo não pode aguardar o alinhamento. Preparação ocorre em segundo plano.
- Reutilizar o mesmo coordenador para Ao Vivo, Próxima Música, Pedidos, Biblioteca, Histórico, fila, auto-advance e controle remoto; deduplicar trabalhos.
- Perfil novo fica `NeedsReview` por padrão. Somente perfil `Validated`, com identidade e aprovação humana correspondentes, pode ser aplicado automaticamente.
- Preservar letra e metadados originais; não alterar silenciosamente conteúdo fornecido pelo usuário.
- Não inventar palavras durante instrumental nem preencher silêncio com conteúdo lexical.
- Separar refrões repetidos por `section_id` e `occurrence_id`; separar lead, backing vocals e ad-libs por `layer`.
- Score CTC é diagnóstico não calibrado; não é probabilidade de confiança nem critério automático de aprovação.
- Em baixa certeza, divergência ou falha do worker, usar fallback seguro e revisão humana.

## 4. Fingerprint e identidade musical — implementado/decidido

- SHA-256 do áudio local é identidade exata do arquivo.
- Fingerprint cromática temporal de 48 segmentos e DTW pode sugerir candidatos de arranjo.
- Comparação de arranjo pode detectar transposição, variação local de andamento e remoção/repetição de seções.
- Similaridade de arranjo não substitui identidade exata nem aprovação humana.
- Não aplicar perfil de outra gravação apenas porque o título ou a letra coincidem.

## 5. Layout IA — correção aprovada e implementada

- Workspace IA integrado no TabControl/área de trabalho atual.
- Principal preserva navegação à esquerda.
- Equipe preserva navegação à direita.
- Preparação, progresso, cancelamento e estado aparecem dentro do workspace.
- A ação remota `aiopen` abre o workspace embutido.
- Testes de paridade impedem regressão para `new Window`, janela destacada ou painel antigo.
- Não recriar layout antigo nem deslocar as áreas existentes.

## 6. Pesquisa de motores alternativos — propostas experimentais, não aprovadas para produção

- `turbo-lyrics`: candidato inicial para comparação em shadow mode. Não substituir WhisperX sem benchmark em gravações pt-BR autorizadas, medição CPU/RAM/tempo e revisão de licença.
- `w2v-bert-2.0-music-lyrics-ctc`: candidato experimental para VAD/onsets; modelo grande e offsets de palavra precisam de validação. Não ativar como padrão.
- `Singhouse/lyricsync`: referência arquitetural para fusão CTC, filler states, mediana e sinalização de desacordo. Código AGPL-3.0; não reutilizar sem revisão de licença.
- `Echora`: não selecionado devido a limitações de idioma e termos/licenças.
- Nenhum candidato externo foi aprovado como padrão de produção. WhisperX continua baseline/fallback.

## 7. Propostas separadas ou não aprovadas — não implementar por inferência

- Assistente contextual de Bíblia: proposta separada, ainda não implementada e não aprovada. A decisão anterior de excluir temporariamente a Bíblia permanece válida.
- Qualquer reintrodução de Bíblia, microfone bíblico ou fluxo independente requer confirmação explícita do usuário.
- Não confundir assistente geral, pesquisa de letras, preparação automática e motor de alinhamento.
- Não restaurar a antiga janela flutuante do Assistente IA.
- Não portar alterações deste escopo para Android/DeX ou outros projetos sem solicitação específica.

## 8. Validação real obrigatória para 100%

### 6 pontos acústicos pendentes
- Pelo menos três gravações pt-BR autorizadas, musicalmente distintas e com conteúdo de áudio diferente.
- Letras exatas revisadas e duas anotações temporais humanas independentes por gravação, com adjudicação.
- Identidades `section_id`, `occurrence_id` e `layer` preservadas.
- Cobertura, omissões, extras, erros absolutos de início/fim/ponto médio, mediana, P95, drift e repetibilidade.
- CPU, RAM, tempo por fase, timeout, cancelamento, fallback e NeedsReview.
- Saídas com letras/áudios protegidos ficam fora do Git.

### 2 pontos de aceite físico
- Teste no PC Windows real com áudio, pausa/retomada, seek, troca de faixa, sincronização palavra a palavra e projeção.
- Testar integração Holyrics Quick Presentation, permissões, comunicação e fallback.
- Não declarar aceite físico sem execução observada.

## 9. Lote técnico mais recente — telemetria e distribuição de tempos

Arquivos compartilhados idênticos nas duas branches:
- `tools/whisperx-aligner/align.py`
- `tools/whisperx-aligner/run_validation_batch.py`
- `tests/whisperx_evaluator_tests.py`

Tempos por fase:
- `imports_seconds`
- `audio_load_seconds`
- `model_load_seconds`
- `alignment_seconds`
- `postprocess_seconds`
- `worker_total_seconds`

O relatório agregado calcula mínimo, mediana, P95 e máximo globalmente e por gravação. Campos não medidos continuam null e são contabilizados como ausentes, nunca como zero. Os números são descritivos do hardware/ambiente daquela execução, não uma comparação entre máquinas.

## 10. Estado de progresso e próximos passos

Pontuação ponderada oficial do motor: **92/100**.
- 6 pontos: benchmark acústico real com as gravações, letras e anotações humanas.
- 2 pontos: aceite físico Windows/Holyrics.
- CI, build, métricas sintéticas e testes de código não concedem esses pontos.

Próximas ações:
1. Concluir CI/build de cada branch para o último código compartilhado.
2. Confirmar os artefatos e hashes dos HEADs correspondentes.
3. Receber/selecionar três gravações autorizadas e letras exatas.
4. Preparar ambiente WhisperX offline verificado.
5. Executar pelo menos duas vezes cada gravação e produzir anotações humanas independentes.
6. Avaliar, corrigir somente falhas demonstradas e repetir a avaliação.
7. Executar aceite físico Windows/Holyrics.
8. Atualizar checklist ponderada e os registros de continuidade nas duas branches.

## 11. Regra final

Este registro distingue:
- **Aprovado/implementado:** decisão explícita e evidência no código/testes.
- **Proposta experimental:** ideia preservada, mas sem aprovação para produção.
- **Pendente:** depende de dados reais ou aceite do usuário.
- **Não reintroduzir:** funcionalidade retirada ou explicitamente excluída até nova autorização.

Em caso de conflito, preservar a decisão mais recente e explícita do usuário, mantendo o histórico anterior como referência e sem apagar a proveniência.


## Atualização 2026-12-07 — telemetria estatística WhisperX e CIs recentes
- Os arquivos compartilhados `tools/whisperx-aligner/run_validation_batch.py`, `tests/whisperx_evaluator_tests.py` e `tools/whisperx-aligner/align.py` foram conferidos nas duas branches e possuem blobs idênticos. O runner agora agrega min/mediana/P95/máximo de cada fase globalmente e por gravação; campos null são contados como ausentes, nunca como zero. O resumo vazio não inventa gravações nem estatísticas.
- Testes determinísticos cobrem distribuição global/por caso, P95, ausências e lote vazio.
- Equipe HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`. CI #2578 / run 47837330656 terminou com cloud e build em `success`; link https://github.com/jabesguitar/Lyravoxen/actions/runs/47837330656.
- Artefatos não expirados do #2578:
  - Lyravoxen-Equipe-Windows-x64 — ID 16066828047 — sha256:c3b3d670096ddcc80b06daca724b92545d36a0b83a79acc5e461401a67c3b102
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16066768071 — sha256:9aa51c90c94d9e9f2a1a4c5b3ccdefb7ae17beb400d8de5a338f7f9e3ca8cac6
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068720418 — sha256:a1185e199d27483a22ecbaa2dbe87a7377dc3b0bccc77583e33a4aaf0667cc12
- CI #2579 / run 47838503426 foi iniciado após o teste adicional de lote vazio. Cloud-worker-tests passou em todos os passos (incluindo mobile remoto); job build está em andamento. Não declarar #2579 completo até build e três uploads terminarem.
- O CI #2577 Principal e #2578 Equipe já verificaram o código de telemetria e compilaram as duas variantes. A alteração mais recente do teste de lote vazio na Equipe está sob validação adicional no #2579.
- Progresso do motor permanece **92/100**. Métricas de tempo, testes sintéticos e CI não provam precisão acústica em canto real. Permanecem os 6 pontos dependentes de três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas, e os 2 pontos de aceite físico Windows/Holyrics.
- O setup de IA de canto já está integrado no aplicativo: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. A preparação inicial requer internet e espaço em disco; depois o modelo deve ser verificado offline. O teste acústico ainda depende dos arquivos reais autorizados.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Fechamento do lote de telemetria estatística — 2026-12-07
- Os três arquivos comuns do worker/testes estão com blobs idênticos nas duas variantes: `align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`.
- O resumo estatístico global e por caso calcula mínimo, mediana, P95 e máximo; ausências ficam null e são contadas explicitamente. O teste adicional de lote vazio confirma que não são inventados casos nem valores estatísticos.
- A suíte de nuvem e o build validaram a telemetria por fase, agregação de distribuição, casos ausentes e lote vazio na Equipe #2579 e na Principal #2577; a Principal recebeu a mesma cobertura de teste no commit de espelhamento e está em novo CI #2580.
- Motor IA permanece 92/100; CI, build e dados sintéticos não substituem a validação de canto real nem o aceite físico Windows/Holyrics.
- O registro de decisões `docs/AI_ENGINE_DECISION_REGISTER.md` consolida decisões aprovadas, requisitos antigos do Windows, ideias experimentais, propostas não aprovadas e itens que não devem ser reintroduzidos sem autorização.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.

### CI Principal #2577 — run 47837322878 — sucesso
- HEAD validado: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
- Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
- Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272

### CI Equipe #2579 — run 47838503426 — sucesso
- HEAD validado: `d13bac184779d1de3301e020a303ced18536fa65`. Jobs cloud-worker-tests e build: success.
- Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
- Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
- Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33

### HEAD atual e CI adicional
- Branch desta documentação: `feature/ai-sync-equipe-right`; HEAD de código/testes atual: `d13bac184779d1de3301e020a303ced18536fa65`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-equipe-right`; HEAD de código/testes: `d13bac184779d1de3301e020a303ced18536fa65`.
- CI #2579 / run 47838503426: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47838503426.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Equipe-Windows-x64 — ID 16067979486 — sha256:56d9c2d990c1a1bdd8214466688bef06c49983a0dbf944dd7a5ba6e55173127a
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16067198908 — sha256:1c85b006abd4990b36cadccf03f51dcabe403fc82a4108a21442e93638312a49
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16068781282 — sha256:c291864a98da49cf8cdb40cfed7a868dac32ef63dc8e10355206e1e9e00dbb33
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.
