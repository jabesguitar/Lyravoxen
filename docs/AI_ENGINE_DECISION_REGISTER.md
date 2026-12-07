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
- Principal HEAD de código/testes: `36bb805d706fb0757bdba72d6d40cdbdddbd11f6`. CI #2577 / run 47837322878 terminou com `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47837322878.
- Artefatos não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16066763097 — sha256:805eeddf2f4ddc0c335f68ec4bd08f7ec37f28d30f35ba226161cd3f19cb7185
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068925764 — sha256:c21e6dfec8c634de98d71812b2141d5e2e27b3576d8f52d74cf75333e8e43d1b
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068630605 — sha256:38f58250cf2f648e416c879b2014215ac5b4007bad77409a504c69ef03798272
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
- Branch desta documentação: `feature/ai-sync-original-left`; HEAD de código/testes atual: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- A Principal espelhou o teste adicional de lote vazio para manter os arquivos de teste idênticos. CI #2580 / run 47839545917 está em andamento; não declarar concluído até a suíte e o build terminarem.


## Resultado final da validação estatística e publicação — 2026-12-07
- Branch: `feature/ai-sync-original-left`; HEAD de código/testes: `86952f5c4a9365e818032fb7919516a4946cecd0`.
- CI #2580 / run 47839545917: `cloud-worker-tests=success` e `build=success`. Link: https://github.com/jabesguitar/Lyravoxen/actions/runs/47839545917.
- Os testes incluem validação de tempos por fase, agregação global e por gravação (min/mediana/P95/máximo), contabilização explícita de null e caso de batch vazio sem fabricar valores. Os três arquivos Python comuns (`align.py`, `run_validation_batch.py`, `whisperx_evaluator_tests.py`) possuem blobs idênticos nas duas branches.
- Artefatos publicados e não expirados:
  - Lyravoxen-Principal-Windows-x64 — ID 16067189002 — sha256:62e3c72b5b04b3ad9fbbc00a05e117ddb93d9f1fe4aab6c881a3f2f99e4150f9
  - Lyravoxen-Principal-Windows-x64-portable — ID 16068437066 — sha256:9a23851d879bfe4c982a719401b571e29ea9fdc3d92c3f2f051720d749ca350e
  - Lyravoxen-Principal-Installer-Windows-x64 — ID 16068702325 — sha256:5bbbae3cedcfd564a4422e65cb9cf16e561226e85c99ae8d48e2e8894bb6c664
- Ambos os layouts passaram em cloud CI e build Windows após a cobertura adicional de estatísticas: Principal #2580 e Equipe #2579. Nenhum layout antigo foi reintroduzido; o Assistente IA continua integrado ao workspace atual.
- O setup de preparação de canto permanece integrado no app: Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. Primeira preparação requer internet e espaço em disco; execução de validação posterior exige modelo offline verificado.
- Progresso oficial do motor IA permanece **92/100**. Os 6 pontos acústicos continuam condicionados a três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas. Os 2 pontos finais dependem de aceite físico no Windows/Holyrics. CI/build não substituem esses testes.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Auditoria de regressão com evidências do PC — 2026-12-07

### Relato reproduzível recebido do operador
- Capturas recebidas em 07/12/2026: Ao Vivo, Pedidos recebidos, Assistente IA/Pesquisa, diagnóstico Whisper e exemplos de letras divergentes entre player e projeção.
- O relatório local de 07/12/2026 registra, para a faixa “SÊ EXALTADO — Marilyn”, YouTube em reprodução e zero frases temporizadas carregadas. O relatório registra falha ao inicializar Whisper.NET nativo (WhisperFactory.FromPath) com whisper.dll presente, e AVX disponível / AVX2 ausente. Isso comprova falha do componente Whisper.NET naquele PC, mas não prova que seja o mesmo worker Python WhisperX; diagnosticar os dois runtimes separadamente.
- O mesmo relatório mostra Holyrics API Local 127.0.0.1:8091 recusando conexões às 12:58:49 e respondendo às 13:01:10. Tratar como intermitência da integração Holyrics; não confundir com a seleção da letra ou com o motor de alinhamento.
- O relatório registra uma reutilização por equivalência de sincronização entre os IDs de vídeo M0phH2a8iFw e MPkdHkjIR7g. Investigar a proveniência da ficha e comprovar que a regra de equivalência seja inequívoca no fluxo da sessão; nunca reutilizar sincronização de outra gravação apenas por título/intérprete.

### Causas estruturais confirmadas no código auditado
- AiPreparationCoordinator é o coordenador de descoberta de letra/cache/perfil, não o motor de forced alignment completo. No caminho comum, Ready pode significar que o serviço devolveu LyricsAvailability.Synced/Library; não garante nova execução de alinhamento palavra a palavra.
- tools/whisperx-aligner/align.py executa forced alignment com uma letra de referência fornecida. Esse worker não faz ASR completo de letra desconhecida por si só; separar descoberta/transcrição de letra do alinhamento temporal.
- MainWindow.NextLyrics.cs só informa preparação pronta para sincronização salva ou para catálogo que já possui tempos e metadados aceitáveis. A geração de tempos a partir do áudio cantado continua sendo uma etapa distinta.
- A janela Pedidos é criada dinamicamente em MainWindow.Requests.cs, com ScrollViewer externo contendo StackPanel mutável; RefreshRequestsWindow limpa e recria todos os filhos. Corrigir rolagem/refresh sem alterar ações ou dados dos pedidos; preservar posição lógica e foco após atualização. Confirmar medida/viewport WPF com janela em Grid/altura limitada e CanContentScroll adequado.
- O Assistente IA fica embutido no workspace novo. A pesquisa externa e a preparação de canto devem permanecer separadas; não restaurar janela antiga.

### Política de integração reafirmada
- Na carga direta em Ao Vivo, player inicia sem aguardar IA; submetê-la em paralelo. Preparar Next e Requests em segundo plano e reaproveitar o mesmo job por identidade; não exigir abrir IA nem selecionar resultado manualmente no caso inequívoco.
- Uma sincronização Validated só pode ser aplicada se a identidade da gravação e da letra satisfizer os gates existentes. Fichas de outro VideoId não são intercambiáveis automaticamente por semelhança de título/letra; candidates de transposição/arranjo entram em NeedsReview.
- Preservar cues manuais, perfil Validated e rascunhos do operador. Não fazer overwrite silencioso.
- Distinguir explicitamente: letra pesquisada, gravação identificada, alinhamento de palavra concluído, timeline salva em revisão e sincronização validada. O status Ready não pode ser usado como sinônimo de qualquer uma dessas fases sem qualificação.

### Tecnologias em avaliação — continuam em shadow mode
- turbo-lyrics (MIT; checkpoints de modelo mantêm licença própria): candidato para ASR de vocal cantado e forced alignment por CTC, com gate de rejeição. Benchmark público recuperado em canto de musical alemão e hardware Apple M5 Pro; não extrapolar para português brasileiro ou Xeon/i5 de menor capacidade.
- turbo-roformer (MIT no código; pesos/modelo têm termos próprios): candidato opcional para separação vocal/instrumental. Referência pública mede aproximadamente 2,4 GB de RAM e execução abaixo/ao redor do tempo real em 8-core Ryzen moderno; não habilitar por padrão em PC de 4 núcleos e memória desconhecida.
- WhisperX continua baseline atual. Comparar em shadow mode: (A) WhisperX em mix original; (B) WhisperX em stems vocais, se separação tiver consentimento e hardware; (C) turbo-lyrics em vocal stem. Promover somente com 3 gravações pt-BR autorizadas, verdade-terreno anotada independentemente, cobertura/omissões/extras, median/P95/drift, CPU/RAM/tempo e repetibilidade.
- Não adotar stable-ts como dependência central sem confirmar manutenção atual; não depender de Demucs arquivado; não copiar código AGPL sem avaliação jurídica/licença.

### Próximas correções, sem atribuir percentual antes de validar
1. A1/A2: auditar fonte e ID da gravação, remover o reaproveitamento indevido de outra gravação do fluxo atual, carregar cues salvos por ID exato e verificar fallback para arquivo permanente; preservar equivalência apenas como sugestão NeedsReview.
2. B1/B2: separar diagnóstico Whisper.NET nativo do worker Python; verificar arquitetura/ABI/CRT/ISA da DLL e empacotamento. Não exigir AVX2; prover worker CPU compatível/whisper.cpp baseline sem AVX2 quando aplicável. Implementar ASR da letra desconhecida separado do forced aligner com referência.
3. C1/C2: integrar a timeline única nas rotas Live/Next/Requests e corrigir janela Pedidos dinâmica com scroll/foco estáveis.
4. D1/D2: pesquisa geral no workspace IA (web externo e biblioteca local) sem controlar reprodução; sincronização automática invisível no coordenador; progresso técnico e configuração do motor no espaço próprio, sem layout antigo.
5. E1: executar CI nas duas variantes e teste físico no PC com a mesma gravação em Ao Vivo, Pedido e Próxima; verificar letra/timeline única, pause/seek/resume e projeção Holyrics.

### Limites desta auditoria
- Nenhum código funcional foi alterado neste registro de auditoria. Nenhuma compilação foi iniciada por esta conversa. Nenhum PR foi aberto e nenhum merge/alteração em main foi feito.
- Os CIs #2580 (Principal) e #2579 (Equipe) validam os commits informados na retomada anterior; não demonstram execução do Whisper no PC do operador, transcrição correta de canto pt-BR ou projeção física.
- O percentual oficial permanece 92/100 até que a metodologia existente de validação real conceda os 6 pontos acústicos e os 2 pontos de aceite físico.


## Retomada da auditoria — 2026-12-07 — A1/A2 + controle Windows

Estado consultado pelo conector GitHub na branch `feature/ai-sync-original-left`. Nenhuma implementação funcional foi alterada nesta etapa.

### Evidências atuais
- Branches oficiais: `feature/ai-sync-original-left` (Principal) e `feature/ai-sync-equipe-right` (Equipe); preservar seus layouts sem cópia de XAML entre branches.
- CIs anteriores do HEAD funcional consultado: Principal #2580 / run 47839545917 / SHA 86952f5c4a9365e818032fb7919516a4946cecd0 — sucesso; Equipe #2579 / run 47838503426 / SHA d13bac184779d1de3301e020a303ced18536fa65 — sucesso. Esses CIs são anteriores a esta retomada e não validam as próximas alterações.
- `MainWindow.xaml.cs` tem uma rota que, quando `preparedLyricsPreview.SourceVideoId` difere do `videoId` atual e a disponibilidade é `Library`, seleciona a ficha com cues de outra gravação e chama `CreateEquivalentSavedPlaybackSnapshot`, tornando os cues ativos na reprodução atual. Esse atalho precisa ser bloqueado por padrão. Correspondências de outra gravação devem aparecer somente como candidatas `NeedsReview`; preservar fonte, cues e perfis validados.
- `MainWindow.Requests.cs` nas duas variantes ainda cria janela com `ScrollViewer` externo e `StackPanel` interno. `RefreshRequestsWindow()` limpa e recria todos os filhos sem preservar offset nem foco. A rolagem estrutural existe, mas a estabilidade da posição após refresh não está implementada; comportamento visual físico ainda precisa ser testado.
- O botão `Baixar offline`, associação do caminho/VideoId/formato/expiração, importação para a pasta Pedidos e preparação da próxima faixa continuam presentes. `PrepareRequestAsNext` evita casar uma cópia de outro vídeo só pelo título. Não alterar essas ações/dados durante correção de scroll.
- A reprodução offline já aplica posição explícita/salva e usa o valor de `OfflineVolumeSlider`. O failover YouTube→offline captura `GetPlaybackSeconds()` e chama `PlayLocalAudio(... preserveProjection: true)`; ainda é necessário auditar a volta offline→YouTube e a sincronização do volume entre os dois players. Não declarar essa continuidade validada sem teste em PC.
- O Assistente IA é uma aba embutida em `AiWorkspaceHost`, com pesquisa offline e online; a regra é manter esse workspace. Não restaurar janela/layout antigo.
- `WhisperDiagnostics.CreateFactory` chama `WhisperFactory.FromPath` (Whisper.NET nativo) e o diagnóstico só reporta AVX, ausência de verificação explícita AVX2/ISA e CRT. Isso é distinto do worker Python WhisperX. Próxima auditoria deve mapear pacotes nativos publicados, ISA e fallback CPU compatível sem AVX2 antes de mudar runtime.
- A preparação atual `AiPreparationCoordinator` faz descoberta/cache/perfis por VideoId e não é forced aligner. WhisperX alignment recebe referência textual; ASR cantado precisa continuar etapa separada.

### Plano A1/A2 e lotes seguintes
1. Bloquear herança automática de cues quando `SourceVideoId != videoId`; guardar candidato separado para revisão; preservar exact-ID e cues manuais.
2. Confirmar restauração por VideoId exato da timeline arquivada e uma fonte única de timeline consumida por Ao Vivo, Pedidos e Próxima Música.
3. Corrigir rolagem/foco de Pedidos sem tocar nas rotinas de download/offline/recebimento; adicionar teste de regressão e espelhar a correção nas duas variantes.
4. Auditar transições online/offline nos dois sentidos, persistência de posição/volume, pause/resume/seek e projeção Holyrics; manter o player atual sem interrupção ao preparar a próxima.
5. Diagnosticar Whisper.NET CPU/ISA e WhisperX Python em separado; avaliar fallback sem AVX2; manter turbo-lyrics/turbo-roformer em shadow mode.
6. Incluir controle Windows/controle remoto do aplicativo no escopo dos testes de regressão, sem misturar o APK/DeX.

### Métricas e limitações
- Progresso funcional oficial permanece 92/100. Nenhum ponto novo é concedido nesta atualização documental; os 6 pontos acústicos exigem validação real em três gravações pt-BR autorizadas com anotação independente/adjudicação, e os 2 restantes exigem teste físico Windows/Holyrics.
- Nenhuma build/CI foi iniciada nesta conversa até este registro. Nenhuma sincronização, scroll, failover, controle remoto ou execução física foi declarada aprovada.
- Regras preservadas: `main` não tocada; sem merge; sem Android/APK/DeX/ArteMica/quizzes; layouts Principal/Equipe separados; não liberar instalador como solução concluída até teste físico.

### Próximo passo exato
Continuar A1/A2 no código existente, primeiro removendo aplicação automática da timeline de VideoId diferente e cobrindo-a por teste automatizado; depois tratar scroll Pedidos e auditoria do failover/volume. Antes de qualquer alteração funcional, confirmar os HEADs e atualizar este registro novamente.


## Atualização de implementação A1/A2 e Pedidos — 2026-12-07

- Principal: proteção de identidade implementada em `MainWindow.xaml.cs` no commit inicial `4289336195ca875d797dfa7f162448105cceb20c`; teste de identidade em `tests/Lyravoxen.TimelineTests/Program.cs` no commit `baa6f9fa7b66e0907a5ff8235c2d66b97edd08b1`; estabilização do viewport e foco de Pedidos em `MainWindow.Requests.cs` no commit atual após portagem `90b3af0fe6e89f46f8504947c15905d71403fcac`.
- Equipe: proteção de identidade `e04f025df2301473641a103a5c24bd4db85a1df7`; teste `01db8a4c65a643e691163ab74652822391a8426a`; viewport/foco Pedidos atual `13ac09a01598b544c70623de3d1687fde6bd37ad`.
- A aplicação automática de timeline oriunda de outro `SourceVideoId` foi removida; a origem fica registrada como candidata, a timeline não é copiada para a reprodução ativa e a ficha original permanece intacta. A candidata ainda precisa de fluxo visual de revisão/aprovação apropriado; não considerar A1/A2 concluído.
- Pedidos agora mantém `ScrollViewer` de referência e captura offset/foco antes de reconstruir o conteúdo em prioridade Background. A função de encontrar/restaurar controle tenta localizar a ação de preparar a faixa pelo `RequestId`. Botão Baixar offline, pasta/arquivo, associação de VideoId, data de expiração e PrepareNext continuam presentes no código.
- Testes do código atual: Principal run #2587 / 47867010179 em execução; Equipe run #2588 / 47867022552 pendente. Não afirmar compilação/testes verdes antes do resultado terminal. Runs anteriores #2581/#2583 foram cancelados devido a pushes sequenciais; não contam como validação.
- Não houve execução de interface no PC, gravação cantada real, confirmação física de scroll, teste online/offline ida e volta com volume/posição, nem teste Holyrics nesta etapa. Não declarar nenhuma dessas aprovações.
- Progresso ponderado permanece 92/100. Nenhum ponto acrescido: falta validar automatizada/CI, 6 pts de evidência acústica real independente e 2 pts de aceite físico.
- Whisper.NET ainda chama `WhisperFactory.FromPath`; diagnóstico mostra AVX e existência da DLL mas não diagnostica ISA exigida, AVX2 nem biblioteca alternativa. WhisperX Python segue separado; não alterar ainda os binários sem mapear pacote nativo/CI.
- Próximos lotes: finalizar CI A1/scroll; adicionar apresentação visual NeedsReview sem ativação automática; consolidar cue timeline compartilhada exata por VideoId nas três abas; mapear persistência da posição e volume em cada transição Youtube↔offline; mapear e corrigir Whisper.NET CPU sem AVX2 com testes; confirmar Pesquisa IA embutida; auditar controle remoto/controle do aplicativo Windows; executar a suíte completa e builds em ambas as variantes.



## Continuidade — auditoria A1/A2, Pedidos, failover e controle Windows — 2026-12-07

### Estado exato desta rodada
- Variante: **Principal**.
- Branch: `feature/ai-sync-original-left`.
- HEAD consultado no GitHub: `292526fe89747c0f35dcddcb2de677842f10b4b4`.
- CI associado ao HEAD: #2604 / 47869145023. Última consulta nesta gravação: `in_progress`; não declarar workflow completo nem build Windows verde até resultado terminal.
- Progresso ponderado oficial permanece **92/100**. Nenhum ponto adicional foi atribuído: CI e commits não substituem os critérios de aceitação acústica (6 pts) ou a validação física Windows/Holyrics (2 pts).

### Implementações desta rodada
1. **Identidade A1 — proteção de gravações diferentes.** A busca por metadados continua capaz de localizar uma possível ficha salva, mas deixa de converter automaticamente essa ficha em `LyricsAvailability.Library` quando o `SourceVideoId` é diferente do `VideoId` que está sendo tocado. Não copia cues/timeline de outra gravação para a reprodução. A ficha de origem permanece preservada; a correspondência por ID exato continua elegível para recuperação. A candidata está identificada no log e exige fluxo explícito de revisão; a apresentação/aprovação visual ainda precisa ser concluída.
2. **Pedidos — viewport e foco.** A janela mantém referência ao `ScrollViewer`, captura offset e ação em foco, reconstrói após o refresh, espera o layout (`DispatcherPriority.Loaded`) e restaura posição/foco. Eventos de atualização ocorridos durante o refresh são coalescidos e processados em seguida. Os handlers de baixar offline, importar arquivo, preparar próxima faixa, remover pedido, links, bloqueio e configurações foram preservados.
3. **Offline/online — posição e volume.** O caminho de posição já existente permanece nas duas direções. A Principal recebeu a integração de volume que já existia parcialmente na Equipe: leitura de volume enviado pelo player YouTube, compartilhamento com slider/player local, inicialização do player que retoma online com o volume atual e restauração de volume na confirmação de retorno. Isso é uma implementação no código; não é evidência de teste físico com queda/restauração real de rede.
4. **Controle Windows/Liravox remoto.** O controle remoto já aceita `seek`, volume e mute durante reprodução offline; o seek atualiza `LocalAudioPlayer.Position` e persiste a posição, e volume/mute atualizam slider e estado compartilhado. O caminho remoto YouTube permanece existente.
5. **Workspace IA.** Mantido dentro do layout atual em `AiWorkspaceHost`; pesquisa offline e pesquisa externa continuam separadas. Nenhuma janela ou layout antigo foi reintroduzido.
6. **Whisper.** O projeto já referencia `Whisper.net.Runtime.NoAvx` 1.9.1 junto de `Whisper.net` 1.9.1. Diagnóstico de ISA/runtime e verificação de DLL nativa publicada ainda pendentes. Whisper.NET nativo e WhisperX Python continuam motores distintos; ASR musical e forced alignment ainda devem ser tratados como etapas separadas.

### Verificações CI já observadas
- Em execuções anteriores, ambos os workflows passaram por continuidade, teste offline, Help, C# lint, paridade IA, integridade de assets, diagnóstico WhisperX e Worker; execuções foram canceladas antes dos passos Playwright devido a pushes subsequentes.
- Equipe #2606 falhou por expectativa estática de volume no arquivo errado; a asserção foi corrigida e o HEAD atual está em #2607.
- Principal #2604 passou por continuidade, offline, Help, C# lint, IA parity, asset integrity, WhisperX diagnostics e Worker; estava em instalação Playwright na última consulta.
- Equipe #2607 estava na fase de teste offline ao ser consultada. Aguardar os resultados finais antes de qualquer declaração.
- O build Windows só inicia depois de toda a suíte Linux verde. CI Windows não substitui execução no PC real.

### Pendências obrigatórias / próximo lote
1. Finalizar os CIs atuais #2604 e #2607; corrigir qualquer falha somente depois de ler o log e evitar pushes sequenciais que cancelem workflow.
2. Concluir a visualização/revisão da candidata de sincronização de gravação diferente, mantendo bloqueio de aplicação automática.
3. Confirmar restauração por `VideoId` exato e a timeline compartilhada única no Ao Vivo, Pedidos e Próxima Música.
4. Auditar e executar em PC os cenários offline: download de Pedidos, queda de internet, mesmo segundo e volume, retomada de YouTube, seek, pause/resume, troca de faixa e não interrupção da música atual durante preparação.
5. Testar scroll/foco da janela Pedidos durante chegada/remoção de pedidos, com várias linhas e atualização contínua, sem alterar a função Baixar offline.
6. Testar controle Liravox remoto enquanto toca YouTube e arquivo offline; validar volume, mute, seek e persistência.
7. Fechar diagnóstico Whisper.NET: CPU com AVX sem AVX2; confirmar DLLs nativas empacotadas e seleção Runtime.NoAvx em publish Windows; manter WhisperX Python separado.
8. Auditar ASR cantado, forced alignment, perfis NeedsReview/Validated, turbo-lyrics e turbo-roformer em shadow mode; não validar perfis automaticamente.
9. Executar mesma faixa no Ao Vivo/Pedidos/Próxima Música e verificar projeção Holyrics.
10. Não liberar instalador como solução concluída até validação física no PC.

### Limites de declaração
- Sem evidência de execução física, não afirmar que scroll, failover real, volume ou Holyrics foram aprovados.
- Sem run terminal, não afirmar CI completo.
- Sem três gravações cantadas com anotação independente, manter os 6 pontos acústicos em aberto.
- Sem teste físico Windows/Holyrics, manter os 2 pontos finais em aberto.
- Não tocar `main`, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes.

### Comando exato de retomada
Continuar Lyravoxen Windows a partir do HEAD atual desta branch — **não recomeçar**. Primeiro consultar os resultados dos CIs #2604 (Principal) e #2607 (Equipe) e o conteúdo de AGENTS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e os documentos AI. Corrigir apenas falhas comprovadas, sem pushes em sequência que cancelem os workflows. Prosseguir com o fluxo visual NeedsReview para correspondências entre VideoIds diferentes, timeline única exata por VideoId nas três áreas, auditoria Whisper.NET Runtime.NoAvx vs WhisperX Python, ASR separado de forced alignment, shadow mode turbo-lyrics/turbo-roformer, Pedidos scroll/offline, failover posição+volume e controle remoto Liravox. Espelhar correções nas branches Principal e Equipe mantendo layouts separados. Atualizar documentação antes/depois. Não tocar main, não fazer merge, não misturar Android/APK/DeX/ArteMica/quizzes. Manter 92/100 até critérios ponderados validados e não liberar instalador antes do teste físico PC/Holyrics.


## Atualização de continuidade — baseline pré-IA e pedidos (2026-12-07)
- Diretriz explícita do usuário: todas as funcionalidades existentes antes da integração IA devem permanecer funcionais; a IA é camada adicional. O fluxo de sincronização musical é o único fluxo que se pretende solucionar de modo novo, sem substituir player, pedidos, biblioteca/offline, projeção, controle remoto ou Holyrics.
- A projeção automática deve continuar em blocos configuráveis de 1 a 10 linhas (preferência de uso 3–5), avançando sem repetir linhas antigas. A preparação da próxima faixa deve ocorrer em segundo plano sem interromper a música atual.
- CI #2629 Principal e #2630 Equipe passaram integralmente; hashes e artefatos estão no histórico/retomada. Não há validação física.
- Próximo ajuste de UI é explicitamente limitado à janela Pedidos: 860x680, mínimo 680x500, scroll wheel explícito, foco/offset preservados, sem reduzir fontes ou retirar conteúdo/ações. Layout Principal/Equipe não será redesenhado.


## Registro de decisão — identidade musical A1 (2026-12-07)

- Decisão aplicada: nenhuma timeline sincronizada é autoaplicada por título/intérprete, sem origem ou por equivalência entre gravações.
- Gate automático: `SourceVideoId` deve ser exatamente igual ao VideoId de destino, além dos gates de qualidade existentes.
- Candidatos de catálogo sem SourceVideoId e fichas Library de outro VideoId permanecem NeedsReview. O status também é aplicado ao cache e ao AiPreparationCoordinator.
- Confirmação manual cria uma ficha independente no VideoId de destino; não modifica a ficha de origem nem perfil Validated.
- A mensagem `SyncReviewMessage` é transitória (`JsonIgnore`) e não altera o schema persistido.
- Evidência: Principal #2629 run 47878433491 e Equipe #2630 run 47878459015, ambos SUCCESS; Test cue timeline aprovado nas duas variantes.
- Artefatos Actions publicados; nenhum aceite físico foi declarado.

## Registro de achado — runtime Whisper.NET / Windows 10 (2026-12-07)

- Whisper.NET 1.9.1 documenta Windows 11/Server 2022; risco para requisito Windows 10.
- Whisper.NET 1.8.1 expõe `RuntimeOptions.LoadedLibrary` e a seleção `Cpu` / `CpuNoAvx`; documentação NuGet da versão 1.8.1 indica Visual C++ 2019.
- Próxima avaliação proposta: pacote Whisper.NET 1.8.1, runtime CPU + NoAvx, registrar capacidades AVX/AVX2/FMA/F16C e confirmar DLL efetivamente carregada.
- Estado: achado documentado, alteração de pacote ainda não aplicada. Manter NoAvx como fallback para CPU sem AVX2; validar Windows 10 em PC físico.
