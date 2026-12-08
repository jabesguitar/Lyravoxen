# Lyravoxen — migração e reparo de paridade do motor IA

Atualizado: 2026-12-07  
Repositório: https://github.com/jabesguitar/Lyravoxen

## Branches de trabalho

- Principal: `feature/ai-sync-original-left`
- Equipe: `feature/ai-sync-equipe-right`
- `feature/ai-lyrics-sync-engine`: branch histórica de referência do motor. Não usar como layout de trabalho; a implementação ativa foi migrada para as duas branches acima.

Regras mantidas: `main` intocada, sem merge automático, sem substituir os layouts atuais por XAML antigo e sem misturar outros projetos.

## Progresso ponderado oficial do motor IA

**92/100 pontos (92%)** conforme `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`. Esse percentual mede somente o escopo do motor de sincronização IA, não o aplicativo Lyravoxen inteiro.

| Pacote | Peso | Pontos |
|---|---:|---:|
| Coordenador, deduplicação, fila de prioridade e workers | 14 | 14 |
| Política Offline/Híbrido/Online e descoberta local primeiro | 7 | 7 |
| Cache persistente e proveniência | 7 | 7 |
| Feed de status e superfícies Windows | 7 | 7 |
| Fingerprint de áudio local | 11 | 11 |
| Aplicação segura de perfis Validated | 9 | 9 |
| Alinhamento de palavras cantadas | 19 | 13 |
| Ciclo de vida do modelo Whisper | 6 | 6 |
| Rotas, pedidos, fila, histórico, biblioteca e remoto | 6 | 6 |
| Relógio, projeção e Holyrics | 4 | 4 |
| Build Windows, automação e aceite | 10 | 8 |
| **Total** | **100** | **92** |

Os 8 pontos restantes não podem ser ganhos por commits ou testes sintéticos:
- **6 pontos:** avaliação acústica com pelo menos três gravações reais autorizadas de canto pt-BR, letras exatas, anotações independentes e relatório de cobertura/omissões/extras/erro temporal.
- **2 pontos:** aceite físico no Windows com áudio real, pause/seek/troca, projeção palavra a palavra e Holyrics.

## Auditoria de paridade dos layouts

- Os 22 arquivos de serviço/modelo do motor encontrados na branch histórica estão presentes nas duas branches novas.
- Os arquivos de integração compartilhada `MainWindow.AiPreparationIntegration.cs`, `MainWindow.AiSyncProfiles.cs`, `Services/LyricsPreviewService.cs` e `tests/ai_layout_parity.py` foram alinhados entre Principal e Equipe.
- `Services/SyncProfileStore.cs` foi normalizado entre as duas variantes; as regras de identidade e cobertura são as mesmas.
- Os XAMLs continuam diferentes somente onde os layouts Principal e Equipe precisam ser diferentes. Nenhum XAML do layout antigo foi copiado para substituir o novo.
- A preparação IA mantém os modos Offline/Híbrido/Online, fila por prioridade, cache, fingerprint, Whisper/WhisperX local, perfis NeedsReview/Validated, revisão humana e projeção por palavra.

## Correções de confiabilidade incorporadas em 2026-12-07

### 1. Drenagem da fila de áudio

Foi identificado que o encerramento antigo cancelava o worker imediatamente, podendo descartar segmentos que já tinham sido capturados e ainda aguardavam transcrição.

Correção:
- Criada `LiveAudioSegmentQueue`, com conclusão explícita e drenagem de todos os itens enfileirados.
- A captura WASAPI é encerrada antes do flush final.
- O último bloco parcial é enfileirado.
- `Complete()` acorda o worker e ele processa todos os segmentos antes de o modelo ser liberado.
- `StopAsync` aguarda o worker terminar.

### 2. Entrega dos eventos finais à interface

Também foi identificado que a janela removia o handler de transcrição e desativava o reconhecimento antes de o serviço drenar a fila. Isso podia descartar os resultados finais mesmo depois de corrigir a fila.

Correção:
- A janela mantém o serviço, o handler e o estado ativo durante a drenagem.
- Os eventos de transcrição são entregues sincronamente ao Dispatcher, para que o processamento de cada resultado termine antes de o worker avançar.
- Somente depois da drenagem os handlers são removidos, a sessão é encerrada e o perfil NeedsReview é salvo.

### 3. Identidade e status

- A reutilização de rascunhos por origem YouTube exige duração de origem positiva e conhecida, além do ID e da revisão exatos.
- O status de preparação é exibido também nos controles de status do layout novo.
- Status do fingerprint local Offline não é descartado quando o modo geral selecionado é Híbrido ou Online.
- Atualizações de pedidos renovam a janela/fila de pedidos.

### 4. Testes adicionados

- Fila com múltiplos segmentos: todos os segmentos são drenados na ordem correta.
- Bloco final já capturado: permanece disponível para leitura após `Complete()`.
- Fila vazia concluída: termina sem bloquear.
- Teste estrutural de paridade verifica que o encerramento mantém eventos ativos até a drenagem, e que o perfil só é salvo depois da entrega final.

## CI e artefatos — 2026-12-07

### Principal

- Run: `47753620010`
- Commit: `9910de3a5043d58224125aae61da57f3d134ca38`
- Resultado: **completed / success** nos jobs `cloud-worker-tests` e `build`.
- Artefatos:
  - `Lyravoxen-Principal-Windows-x64` — ID `16031760579`, SHA-256 `cc08d420500c9e39fc2201665a046c155988c697a26058a37138acf69a91eaee`
  - `Lyravoxen-Principal-Windows-x64-portable` — ID `16031037674`, SHA-256 `2935a9021328cbb9fb3f762da8ac36ba9912a4b100170b87a941a7ab8d8d6fcd`
  - `Lyravoxen-Principal-Installer-Windows-x64` — ID `16030628182`, SHA-256 `0271ec83acd10f8ef14e9c87d13b4a11780fc639b500f60a05b09edadcca4e8e`

### Equipe

- Run: `47753633993`
- Commit: `d0691083cc323e2a8e0ad0e8350c9f685b899552`
- Resultado: **completed / success** nos jobs `cloud-worker-tests` e `build`.
- Artefatos:
  - `Lyravoxen-Equipe-Windows-x64` — ID `16031188501`, SHA-256 `4513c233d6d1a9d799d84f2b02c4d6dc208920b71ff65f6a533a3388f0135cf4`
  - `Lyravoxen-Equipe-Windows-x64-portable` — ID `16031671190`, SHA-256 `9664b033149889b4beaab763174f2f27cde5bfd16d9f6520208dad2e6674b767`
  - `Lyravoxen-Equipe-Installer-Windows-x64` — ID `16030784867`, SHA-256 `dd3c1cd866d19d99d382da82c1ee7d7cab2c4cd340052a3b5819a6b80b0c9f08`

Ambos os CIs passaram em C# static checks, validação de paridade IA, teste de timeline, testes do Worker, formulário de pedidos, página remota móvel, build Windows, portable e instalador.

## Estado atual e próximas ações

Concluído:
- Integração do motor IA nos dois layouts novos.
- Paridade dos serviços e da lógica compartilhada.
- Correção de perda de segmentos e de eventos finais no encerramento do reconhecimento.
- Build e CI completos nas duas variantes.
- Seis artefatos publicados: executável, portable e instalador para cada variante.

Pendente:
1. Teste real do reconhecimento em gravações cantadas pt-BR autorizadas e anotadas independentemente.
2. Teste físico de reprodução, pausa, seek, troca, projeção palavra a palavra e Holyrics.
3. Exclusão da branch histórica `feature/ai-lyrics-sync-engine` após a migração. Ela está sem proteção e não possui PR aberto, mas a ação GitHub conectada nesta sessão não disponibiliza exclusão de branch; portanto, **não foi excluída**. Não afirmar que foi removida.

## Regra de continuidade

Trabalhar somente nas branches Principal e Equipe. Ler este arquivo, `AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`, `AI_LYRICS_SYNC_ENGINE_PROGRESS.md`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` antes de alterar o projeto. Não alterar `main`, não fazer merge automático e não declarar 100% sem as duas validações externas restantes.


## Auditoria de interface e lotes — 2026-12-07 (HEAD Equipe bf25f77)

### Evidência automatizada mais recente
- Equipe: run #2512 / `47754466323`, SHA `bf25f77a3c15605b5ede2d5cff032595a017d8af`, completed/success. Jobs cloud-worker-tests e build passaram; foram publicados Windows x64 (artifact `16031731953`), portable (artifact `16031613939`) e installer (artifact `16031498131`).
- Principal: run #2507 / `47753620010`, SHA `9910de3a5043d58224125aae61da57f3d134ca38`, completed/success; três artefatos Principal publicados.
- A etapa `Validate AI technology parity in current layout` passou, assim como C# static checks, Test cue timeline, Worker, formulário e Playwright mobile. Isso comprova os checks estruturais e automatizados definidos no workflow, não a inspeção visual humana.

### Achado que impede declarar layout IA visualmente concluído
- `MainWindow.xaml` apresenta o botão `✨ IA` no layout Equipe e liga-o a `OpenAiQuickPanel_Click`.
- `MainWindow.AiQuickPanel.cs` cria uma janela auxiliar independente (820x640) com tema azul-escuro e controles dinâmicos. O teste `tests/ai_layout_parity.py` confirma o botão e os serviços, mas não verifica que a experiência do painel esteja incorporada à linguagem visual verde do layout novo.
- Portanto, a integração funcional de entrada existe, mas a paridade visual final permanece **não comprovada**. Não substituir XAML aprovado nem copiar layout antigo. Definir a menor adaptação visual autorizada e aplicá-la em Principal e Equipe, preservando as respectivas geometrias.

### Limites dos lotes
- O commit `bf25f77` é documental em relação ao pai `d0691083cc323e2a8e0ad0e8350c9f685b899552`; não mudou código/XAML.
- Nenhum teste local novo, gravação WhisperX real ou teste físico foi executado nesta auditoria.
- Pontuação do motor: **92/100**. Permanecem 6 pontos acústicos e 2 pontos de aceite físico; não atribuir pontos por CI/fixtures.
- Próxima ação: resolver a apresentação visual do painel IA sem redesenhar os layouts; registrar decisão e executar CI nas duas variantes. Em paralelo, preparar o conjunto autorizado de três gravações para avaliação musical e o aceite físico.

## 2026-12-07 — IA incorporada ao layout atual, controle remoto e métricas acústicas

- Branch desta variante: `feature/ai-sync-equipe-right`. Não alterar `main`, não fazer merge automático e não misturar projetos.
- Decisão visual confirmada pelo usuário: somente o layout novo; nenhum painel ou janela independente do layout antigo.
- Assistente IA convertido de janela auxiliar para área persistente dentro de WorkspaceTabs, com AiWorkspaceTab/AiWorkspaceHost. A preparação WhisperX e sua barra/status/cancelamento agora aparecem dentro da própria área IA; não há new Window no arquivo MainWindow.AiQuickPanel.cs.
- Equipe: navegação lateral direita preservada; botão IA Musical adicionado na barra existente e seleciona a aba IA.
- O painel usa recursos do tema atual (Accent, TextMuted, Brush_071A3B, Brush_020A18 e Brush_245B88) com fallback seguro. Geometrias-base e organização das outras abas foram preservadas.
- Controle remoto: a aba IA do celular envia aiopen; o desktop seleciona o espaço IA integrado. A página informa que o assistente abre dentro do layout atual. O teste Playwright verifica a aba e o envio do comando.
- Revisão acústica: o score CTC por palavra agora é preservado pelo runner CSV e pelo conversor JSON. O avaliador reporta distribuição global/por ocorrência e a tela de revisão exibe CTC por palavra, mediana e scores ausentes/baixos. O CTC é diagnóstico não calibrado; não é gate automático.
- Testes adicionados: assets/ícone ICO/PNG/splash/worker WhisperX; validação do publish Windows; scores CTC, valores ausentes, faixa [0,1], isolamento de occurrence_id/layer; proibição de janela IA separada; teste de abertura pelo celular.
- Pesquisa de tecnologias registrada em docs/AI_SINGING_ALIGNMENT_TECH_RESEARCH.md: turbo-lyrics como primeiro candidato de shadow benchmark pt-BR; w2v-bert-2.0-music-lyrics-ctc como auxiliar experimental de VAD/onsets; Singhouse como referência de fusão CTC; modelos Echora excluídos por idioma/licença. Nenhum candidato externo foi ativado como padrão.
- CIs #2558/#2560: todos os testes de nuvem passaram, mas o publish Windows falhou por falta de ponto e vírgula no retorno de aiopen. Correção aplicada no código e proteção adicionada ao teste de paridade.
- CIs de correção: Equipe run #2562 / 47758658604; Principal run #2564 / 47758669346. No registro deste lote, a validação de nuvem está em execução; build Windows/artefatos ainda aguardam conclusão. Não declarar sucesso antes do status final.
- Pontuação oficial do motor IA permanece 92/100 (92%). Não atribuir pontos acústicos sem três gravações pt-BR autorizadas com referência independente, nem pontos físicos sem teste Windows/Holyrics.
- Próximas ações: concluir os dois CIs, corrigir falhas concretas, conferir os seis artefatos e hashes, depois executar benchmark com áudio real e aceite físico. Sem áudio autorizado e acesso ao PC/Holyrics, esses gates continuam pendentes.
## 2026-12-07 — correção de namespace WPF e CI de confirmação (feature/ai-sync-equipe-right)
- Alias explícito adicionado: `using Brush = System.Windows.Media.Brush;` no painel IA, evitando ambiguidade com `System.Drawing.Brush`. Código: `5af13660acb5edea1722e99fd734c6bfecbbec6c`.
- Proteção de paridade exige esse alias e verifica o retorno completo do comando remoto `aiopen`. Commit de teste/HEAD de código: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- CI 2567 / 47759046166: jobs de nuvem em execução na última consulta. C# static checks, paridade IA, integridade de assets e testes do avaliador passaram; Playwright mobile ainda estava em execução. Build Windows e artefatos ainda não confirmados.
- O CI anterior #2562 identificou a ambiguidade Brush depois da correção do ponto e vírgula; esta alteração é a correção correspondente. Não considerar os pacotes anteriores como aprovados.
- Progresso oficial permanece 92/100. A avaliação acústica pt-BR e o aceite físico continuam sem evidência.

## 2026-12-07 — CI #2567 concluído e artefatos Windows publicados
- Branch: `feature/ai-sync-equipe-right` (Equipe — navegação à direita).
- Run GitHub Actions: 47759046166 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47759046166
- HEAD de código validado: `f3e15cca8be38746e54ab2069296c31d5ce0c088`.
- Resultado final: jobs `cloud-worker-tests` e `build` concluídos com `success`.
- Testes de nuvem concluídos: protocolo de continuidade, testes offline, Help coverage, C# static checks, paridade do layout IA, integridade de assets/worker, testes do avaliador WhisperX/CTC, Cloudflare Worker, formulário público e teste mobile remoto.
- Build concluído: geração de ícone/splash, restore, compilação .NET e motor nativo, verificação dos recursos publicados e payload do worker IA, cue timeline, ZIP portable e instalador Inno Setup. Os três uploads foram concluídos.
- Artefatos publicados (não expirados na consulta de 2026-12-07; expiração indicada pelo GitHub: 2027-03-07):
- Lyravoxen-Equipe-Windows-x64 — artifact ID 16033756037 — sha256:e868d0f87745467c735ce51bb0fc5389c4f6599daaca2dfce8457d1f6dd5f207
- Lyravoxen-Equipe-Installer-Windows-x64 — artifact ID 16033722173 — sha256:3858999ccffd709c5bda760d59d27fec79b720d21812ea59d9b9012b6125eae8
- Lyravoxen-Equipe-Windows-x64-portable — artifact ID 16033970465 — sha256:02c71cb81fbb82f81edd9fbf0cc44a79e68512b5d7b7f3f79cc90a70b733a1b7
- Escopo visual mantido: somente o workspace IA embutido no layout atual; nenhuma janela Assistente IA separada. Principal conserva navegação à esquerda; Equipe conserva navegação à direita.
- Histórico de correções que levou ao verde: (1) ponto e vírgula no retorno remoto `aiopen`; (2) alias `using Brush = System.Windows.Media.Brush;` para eliminar ambiguidade WPF/System.Drawing. Os testes de paridade impedem regressão para a janela antiga.
- **Limite da validação:** CI e artefatos aprovados não equivalem a precisão acústica validada em gravações reais nem a aceite físico no Windows/Holyrics. Progresso oficial do motor permanece **92/100**. Os 6 pontos acústicos dependem de pelo menos três gravações pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; os 2 pontos finais dependem do teste físico com áudio real, pausa/retomada/seek, troca de faixa, projeção palavra a palavra e integração/contingência Holyrics.
- Próxima etapa: obter os três conjuntos de áudio/letra/anotação, executar benchmark reprodutível e comparar WhisperX com candidatos em shadow mode (sem trocar o padrão de produção); em seguida fazer aceite físico no PC Windows/Holyrics. Não ativar turbo-lyrics ou qualquer modelo externo como padrão sem validação pt-BR, recursos e licenças.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR criado por este lote.


## 2026-12-07 — lote de telemetria por fase WhisperX (CI #2574)
- Branch: `feature/ai-sync-equipe-right`; HEAD de código do lote completo: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Alterações espelhadas nas duas variantes: `align.py` mede importação, carregamento de áudio, carregamento do modelo, alinhamento e pós-processamento; `worker_total_seconds` preserva o tempo total. `run_validation_batch.py` valida tempos finitos/não negativos e registra os tempos no resumo por execução. Campos ausentes permanecem null, nunca zero.
- Testes determinísticos ampliados para arredondamento, preservação, ausência e rejeição de valores negativos/NaN/infinito/não numéricos. Os arquivos Python compartilhados possuem os mesmos blobs nas duas branches.
- CI cloud: run 47790617774 (#2574) — job `cloud-worker-tests` concluído com `success`, incluindo C# static, paridade IA, assets/worker, teste WhisperX evaluator/CTC (com os novos testes), Cloudflare Worker, formulário e página remota mobile. Job `build` está em andamento; Build, verificação de assets/worker, cue timeline e ZIP portable passaram; upload Windows x64 e portable passaram; Inno Setup instalado; compilação do instalador está em andamento e upload do instalador ainda pendente. Artefatos já publicados: Windows x64 ID 16045684616 SHA-256 23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3; portable ID 16047181991 SHA-256 6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae. Não declarar job completo até upload do instalador e status terminal do run.
- Os commits de código/teste não alteram o layout: Principal continua com navegação à esquerda; Equipe continua com navegação à direita. Assistente IA permanece embutido no workspace novo, sem janela antiga separada.
- O progresso ponderado permanece **92/100**. Instrumentação de desempenho e CI não comprovam precisão musical. Permanecem 6 pontos condicionados a três gravações cantadas pt-BR autorizadas, letras exatas e anotações humanas independentes/adjudicadas; e 2 pontos condicionados ao aceite físico Windows/Holyrics.
- Próxima ação: concluir os runs finais, registrar os três artefatos e hashes por variante, depois executar o lote offline com três áudios reais e as duas repetições por faixa. Manter resultados/áudios/letras fora do Git.
- Nenhuma alteração em `main`, nenhum merge e nenhum PR automático.


## Complemento — CI #2574 Equipe finalizado (2026-12-07)
- Run 47790617774: `cloud-worker-tests` e `build` completed/success. HEAD de código validado: `3ce680fca4e8c281ebce2893ee597fe8a95faceb`.
- Todos os passos do build passaram: Restore, Build native adblock engine, Build, Verify published assets and AI worker payload, cue timeline, portable ZIP, upload Windows x64, upload portable, instalação Inno Setup, build installer e upload installer.
- Artefatos publicados, não expirados na consulta:
  - Lyravoxen-Equipe-Windows-x64 — ID 16045684616 — sha256:23c1b4d27335babcc4d2085594b76fd0a1c57cedaa72f74a006d6e6607c43aa3
  - Lyravoxen-Equipe-Windows-x64-portable — ID 16047181991 — sha256:6f93bf8404fa91af80b15d7853a0e92cd263ab421a5e657bdc655f5a479baeae
  - Lyravoxen-Equipe-Installer-Windows-x64 — ID 16045934141 — sha256:6457d34b4117b2d55a09ee4ea1c551ee435102d396fc0e6ce4de694f6226dc1d
- O novo lote de telemetria por fase foi incluído nesse build. A validação de nuvem confirmou os testes de diagnóstico WhisperX/CTC e os testes novos de tempos por fase.
- Limite inalterado: build aprovado não valida precisão em canto real nem aceite físico Windows/Holyrics. Motor segue 92/100 até fechar os gates acústico e físico.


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


## Fechamento A1 — paridade funcional Principal/Equipe (2026-12-07)

- Principal `feature/ai-sync-original-left`, HEAD funcional `581966e8688f1c30808b7a48a6586d570bd16786`, CI #2629 run 47878433491 SUCCESS.
- Equipe `feature/ai-sync-equipe-right`, HEAD funcional `ff74ad9bd45267dea7b9cec069e1cddf4169e449`, CI #2630 run 47878459015 SUCCESS.
- Correções espelhadas: identidade exata, NeedsReview, bloqueio de autoSync sem VideoId exato, confirmação manual independente e status do AiPreparationCoordinator.
- Layouts permanecem separados; nenhum XAML foi copiado entre variantes.
- Testes cloud, build Windows, asset integrity, timeline, mobile remote, portable e installer passaram em ambas.
- Artefatos Equipe: Windows 16085193620; portable 16084998993; installer 16084854911.
- Artefatos Principal: Windows 16086252264; portable 16086118512; installer 16085818084.
- Não houve teste físico Windows/Holyrics; progresso permanece 92/100.

### Próximo lote
- A2: validar a mesma faixa e timeline exata em Ao Vivo/Pedidos/Próxima Música.
- B1: resolver compatibilidade Whisper.NET/Windows 10 e confirmar DLL carregada.
- C1 mantém a janela Pedidos 860x680, mínimo 680x500, sem reduzir fontes ou remover ações.
