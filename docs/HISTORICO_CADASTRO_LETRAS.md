> Protocolo: ver `AGENTS.md`.

## Cadastro de Letras v1.1 — reconstrução do layout (30/11/2026)
- **Pedido do usuário:** refazer a aba do zero, sem herdar o visual anterior; usar todo o espaço; nome "Cadastro de letras"; logotipo/nome apenas como relevo; atalhos de projeção rápida; histórico MD, Ajuda e versão.
- **Feito:** novo layout em `MainWindow.xaml` (aba `ManualSyncTab`): barra superior única (título, intérprete, buscar, estado); grade de blocos ocupando a área principal (cartões 272×170, fonte 19) com marca d'água ♫ + nome em relevo; painel direito com 4 abas (Projetar, Letra, Buscar, Sincronizar); rodapé compacto.
- **Atalhos novos** (`LyricsEditorNavigation_PreviewKeyDown`): 1–9 saltam ao bloco, Home/End, PageUp/PageDown, B limpa a projeção (além de F6/F7/F8/F9, setas, Espaço, Ctrl+S).
- **Renomeado** para "Cadastro de Letras" (aba, cabeçalho, Ajuda, mensagens). Ajuda atualizada. Versão 1.1.0 (csproj, instalador, título do controle remoto).
- **Preservado:** todos os `x:Name` e handlers originais (verificado por script), lógica de projeção, salvamento, sincronização, player, Bíblia, Holyrics e demais abas.
- **Verificação:** XAML é XML válido; nomes/eventos conferidos. **Build WPF e CI NÃO foram executados nesta etapa** (sem .NET no ambiente) — aguardam o CI do GitHub. Testes físicos (monitor/Holyrics) pendentes.

---

## FECHAMENTO DA ETAPA — Estúdio de Letras, proteção Ao Vivo e Bíblia (29/11/2026)

**Resultado do CI: aprovado.** Workflow [Windows build #1255](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456), commit final `444baad3c1bea6d884239fc42705b0efb01174ad`, conclusão `success`. O workflow concluiu ambos os jobs: `cloud-worker-tests` e `build`.

### O que foi implementado nesta etapa
- Rascunhos do Estúdio voltam a ser carregados somente para a chave exata do vídeo/arquivo. Foi removida a exceção aproximada por título/intérprete (`AreSameRecording`) que podia manter o draft anterior aberto numa gravação diferente.
- Removido o método legado `ConfirmDiscardLyricsEditorChanges` que continha o texto do modal da captura. **Auditoria importante:** no HEAD examinado antes da alteração não existia nenhum chamador desse método nos arquivos `MainWindow*.cs`; logo, não afirmar que essa rotina era o caminho ativo da captura no código analisado. O teste no aplicativo instalado deve confirmar que o modal não aparece mais.
- Criada proteção `CurrentVideoHasSavedSynchronization()`, baseada em cues válidas do vídeo atual e em recuperação por VideoId exato na Biblioteca/arquivo permanente. Quando há sincronização salva, edição, busca/importação, correção de nomes, reconstrução, marcação de tempos, reordenação, salvar e cancelar edição ficam protegidos. O Ao Vivo continua usando as cues salvas.
- Palco do Estúdio aumentado: coluna principal mais larga, grade em duas colunas, cartões mais altos e texto maior. Preservados seleção/projeção de um clique e atalhos existentes F6/F7/F8/F9, setas, Espaço e Ctrl+S; foram mantidos os comandos existentes de sair/limpar a projeção.
- Central Bíblica reorganizada: livros em placas, capítulos/versículos maiores, instrução de pesquisa parcial e área de prévia ampliada. A busca por prefixo (`sa` → Salmos) já existia e foi preservada. A prévia local e a saída Holyrics são distintas; não rotular a versão local como ARC SBB 2009.
- Controle remoto recebe o estado `synchronized`: numa faixa com sync salva, o celular desativa pesquisa, colagem, edição, marcação, reordenação e salvar/descartar; mantém cartões clicáveis para projetar e botão para sair/limpar projeção.
- Ajuda atualizada para explicar o fluxo de sincronização salva e o modo somente projeção do celular.
- Teste de regressão do controle remoto adicionado. O primeiro run #1253 acusou uma asserção falsa porque o mock registra cada comando em dois arrays; a expectativa foi corrigida para verificar existência do comando, e o run final #1255 passou.

### Validação automática concluída
- Protocolo de continuidade, cobertura da Ajuda, verificações estáticas de C#, testes do serviço offline, Worker Cloudflare, formulário público de Pedidos e página de controle remoto: sucesso.
- Compilação Windows/WPF: sucesso.
- Testes da timeline de cues: sucesso.
- ZIP portátil, build Windows e instalador Windows: gerados e enviados com sucesso.
- Artefatos do run #1255:
  - `Lyravoxen-Installer-Windows-x64` — ID `15342595709` (61.859.117 bytes).
  - `Lyravoxen-Windows-x64-portable` — ID `15341912223` (86.723.759 bytes).
  - `Lyravoxen-Windows-x64` — ID `15341418107` (86.729.720 bytes).
- Comparação com a base `479d5b0`: 16 commits à frente; 11 arquivos alterados nesta branch. A branch de backup `backup/pre-live-bible-studio-2026-11-29-479d5b0` continua apontando para a base de segurança.

### Pedidos: decisão e situação
Nenhuma mudança foi feita na lista, JSON, fila ou painel de Pedidos. A inspeção confirmou que `PrepareNextForRemote` já procura letra sincronizada na Biblioteca e no arquivo permanente pelo VideoId exato, e o carregamento da faixa recupera as cues salvas. Mantida essa implementação para evitar regressão. **Ainda é necessário testar fisicamente um pedido real que já tenha sincronização salva e confirmar que, ao preparar/tocar como próxima, a letra rola automaticamente sem busca manual.** Não declarar esse teste real concluído pelo simples fato de o código possuir o caminho.

### Testes manuais que continuam pendentes
1. No PC, abrir uma música com letra sincronizada salva, trocar por outra gravação de nome parecido e confirmar que nunca aparece o rascunho antigo nem diálogo de confirmação; voltar à primeira e verificar cues originais.
2. Preparar um pedido real com sincronização salva por VideoId e tocar como próxima; conferir que a letra acompanha automaticamente a música sem abrir Cadastro.
3. No projetor/Holyrics real, conferir um clique nos cartões, F6/F7/F8/F9, saída/limpeza, e confirmar que nenhum comando de edição altera a música em execução.
4. Na Bíblia, digitar `sa`, conferir seleção de Salmos, escolher capítulo/versículo e confirmar que a prévia local aparece no PC e que a saída Holyrics é identificada separadamente.
5. Conferir o tamanho dos cartões e a usabilidade da sidebar em resolução/tamanho da janela usados no computador da igreja; validar no telefone o modo somente projeção.
6. Confirmar o comportamento do áudio/saída externa durante o culto. Áudio/player/roteamento não foram alterados nesta etapa, mas o hardware real não foi testado pelo CI.

### Proteção do projeto / próxima etapa
- Branch de trabalho: `feature/lyrics-structure-fast-sync`.
- Base funcional/backup: `479d5b0` e branch `backup/pre-live-bible-studio-2026-11-29-479d5b0`.
- CI final: [run #1255 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456).
- Não houve merge em `main`; aguardar testes manuais e autorização do usuário.
- Próxima ação: baixar/instalar o artefato de teste, executar a lista acima e registrar resultados reais, erros e evidências antes de qualquer nova alteração.

---

## 29/11/2026 — continuidade solicitada pelo usuário — Isolamento ao vivo, Estúdio de Letras, Bíblia e preparação de Pedidos

- **Pedido do usuário:** continuar do commit funcional `479d5b0` sem reiniciar o projeto; manter o histórico e fazer backup; garantir que rascunhos do Estúdio não interrompam Ao Vivo; se a música tiver letra sincronizada salva, usá-la automaticamente e não abrir diálogo de edição; editar somente quando não houver sincronização salva. Ao preparar música em Pedidos, usar automaticamente letra sincronizada já existente. Melhorar a prévia bíblica no PC e a pesquisa rápida por prefixo (ex.: “sa” → Salmos), com seleção de capítulo/versículo em uma tela central moderna. Reconstruir a experiência visual do Estúdio com cartões grandes inspirados no FreeShow, lateral de pesquisa/edição/transições, seleção de um clique projetando de imediato, comando para limpar/sair da projeção e atalhos; oferecer equivalentes no controle remoto e atualizar Ajuda.
- **Imagens recebidas e analisadas:** referência FreeShow com cartões lado a lado e controle remoto; referência Holyrics com mosaico de livros/capítulos/versículos; captura do Lyravoxen mostrando a mensagem de alterações pendentes do Cadastro; captura da Bíblia mostrando mensagem-placeholder no lugar do conteúdo da prévia.
- **Base real:** branch `feature/lyrics-structure-fast-sync`, HEAD `479d5b023282e14eb82824e73d11a09cc7d458a4`; CI Windows build #1239 (run `46337310236`) SUCCESS. Backup criado antes de código: `backup/pre-live-bible-studio-2026-11-29-479d5b0`, apontando para o mesmo SHA.
- **Auditoria confirmada:** `LoadVideoAsync` recupera dados por VideoId de Biblioteca, arquivo permanente e cópia offline válida; sessões de rascunho já têm chave por faixa. `StageLyricsCatalogResult` ainda consulta o estado global de alterações não salvas e exibe diálogo ao aplicar resultados do catálogo — ponto que pode cruzar o fluxo de edição com uso ao vivo. `PrepareNextForRemote` já procura cue salva na Biblioteca e depois no arquivo permanente por ID exato; o carregamento de próxima também recupera o arquivo pelo ID. Não reescrever esse fluxo sem reproduzir falha.
- **Bíblia:** a busca por prefixo já existe em `MainWindow.QuickBible.cs`; o leitor tenta preencher uma prévia local mesmo quando a saída é Holyrics. A captura com texto-placeholder exige verificar o estado real de carregamento/seleção da prévia e deixar explícita a diferença entre a tradução local de conferência e a versão ARC efetivamente enviada ao Holyrics. Não declarar que o texto local é a ARC SBB 2009.
- **Decisão aprovada pelo pedido:** nenhuma janela/modal de rascunho pode impedir tocar ou preparar uma faixa com letra sincronizada salva; os rascunhos devem permanecer isolados por VideoId e não serem salvos/descartados silenciosamente. Seleção de cartão no Estúdio deve projetar em um clique. Preservar Áudio/Player, transporte geral, rotas de saída, lista principal/Biblioteca, Histórico, fila e integrações compartilhadas fora do mínimo estritamente necessário.
- **Sugestões técnicas ainda sujeitas à validação:** usar seleção automática do cartão como ação de projeção com foco/teclas; agrupar as ferramentas de edição em sidebar contextual; manter grade de cartões responsiva e maior; centralizar seletor bíblico em uma superfície única, com placas de livro/capítulo/versículo; espelhar no controle móvel só os comandos úteis ao toque. Essas escolhas visuais serão validadas pelo diff e pelos testes, não implicam cópia de código proprietário.
- **Arquivos previstos para auditoria/alteração mínima:** `src/Lyravoxen.Desktop/MainWindow.xaml` (somente ManualSyncTab e BibleWorkspaceTab); `MainWindow.LyricsEditor.cs`; `MainWindow.QuickBible.cs`; `MainWindow.xaml.cs` (somente prévia bíblica, se necessário); `MainWindow.NextLyrics.cs` e `MainWindow.Requests.cs` somente se um teste comprovar que a preparação por pedido não usa cue salva; `MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente na área Letras; `MainWindow.Help.cs` somente Cadastro de Letras/Bíblia; testes focados C#/mobile e documentos de continuidade.
- **Proteções:** não alterar player/áudio/roteamento, WebView/YouTube geral, Biblioteca Offline, histórico, fila/modelo/JSON de Pedidos, temas, outras abas, integração compartilhada Holyrics ou `main`. Para Pedidos, preservar a lista e o pedido; não reimplementar funções já entregues.
- **Validação exigida:** testes de isolamento de rascunho e recuperação automática por VideoId; navegação e prévia bíblica (texto local identificado e saída separada); testes de clique/atalhos/limpar projeção; área Letras móvel; Ajuda coverage; build WPF/Windows, testes de timeline/Worker/mobile e geração dos três artefatos. Rever o diff contra o backup. A CI não substitui o teste físico do projetor/Holyrics.
- **Próxima ação:** finalizar a auditoria das rotinas e implementar o menor patch que isole Ao Vivo do rascunho, refaça a disposição do Estúdio/Bíblia e prove a preparação automática de letras já sincronizadas; registrar resultados reais após CI.

---

# MARCO DE CONTINUIDADE — 29/11/2026

## Nova ordem do usuário
Além de reconstruir somente Cadastro de Letras com referências documentadas, auditar como o Lyravoxen funciona hoje, conferir integração com as funções novas, atualizar a Ajuda e a área Letras do controle quando necessário, preservar o que já funciona, manter histórico cronológico em Markdown no GitHub e apresentar aqui a lista do que foi pedido/implementado.

## CI #1099
A compilação WPF passou; os testes falharam no importador OpenSong por marcadores de seção numerados. A correção foi concluída e validada no CI #1103.

> **Protocolo obrigatório:** antes de qualquer trabalho, leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md). Registre o próximo passo no GitHub antes de implementar.

# Histórico de alterações — cadastro de letras Lyravoxen

Este arquivo registra decisões, código, testes e limitações por etapa. Não substitui os commits; complementa-os para retomada.

## 27/11/2026 — Especificação e pesquisa
- Requisitos confirmados: sincronização automática e manual; identificar estrofes/coro; preservar repetições na ordem cantada; salvamento permanente; aba equivalente no controle remoto; rapidez ao vivo; preservar layout moderno e funções úteis; remover apenas botões sem função.
- Pesquisa: Librosa recurrence/novelty para recorrência e fronteiras; WhisperX com modelo português para forced alignment; sherpa-onnx (modelo português de forced alignment não confirmado); Essentia (AGPLv3/comercial, revisar licença); keytool como referência estrutural; hookfinder não reutilizável devido à licença source-available.
- Criada branch isolada `feature/lyrics-structure-fast-sync` a partir de `feature/offline-library-on-redesign`.

## 27/11/2026 — Protótipo de estrutura textual
- Novo arquivo: `src/Lyravoxen.Desktop/Models/LyricsStructureAnalyzer.cs`.
- Parser de cabeçalhos de estrofe/verso, coro/refrão, ponte, intro e final; marcador de repetição `2x`/`x2`.
- Blocos textualmente idênticos compartilham identidade; execução preserva ocorrências separadas e ordem.
- Partes sem evidência permanecem incertas e exigem revisão.
- Testes adicionados a `tests/Lyravoxen.TimelineTests/Program.cs`; arquivo incluído no projeto de testes.
- Workflow atualizado para disparar na branch.
- **Não validado:** .NET SDK ausente no ambiente desta sessão; nenhuma execução Actions foi observada. Não declarar compilação ou testes aprovados.

## Próxima etapa
Executar build/testes no GitHub; corrigir falhas; então prototipar análise de áudio preparatória para encontrar seções musicais recorrentes e alinhar a letra em português. Depois integrar somente na aba Cadastro de letras e nos serviços mínimos, mantendo XAML/tema/layout moderno e recursos existentes fora do escopo.


## 27/11/2026 — Modelo e arquivo permanente
- `LibraryVideo` recebeu `Sections` e `ExecutionOrder`, com compatibilidade aditiva para registros antigos via inicializadores padrão.
- `PermanentLyricsArchive` agora clona e persiste esses dados; também permite salvar quando há ocorrências estruturais mesmo sem cues temporais.
- Teste de persistência acrescentado: salvar registro com estrofes/coro e reabrir, verificando que as ocorrências de coro continuam separadas.
- **CI pendente:** execuções Actions foram canceladas por concorrência de commits. O teste foi escrito, mas não executado/aprovado ainda.
- Nenhuma alteração visual foi feita; a interface moderna permanece intacta.


## 27/11/2026 — Correção do teste de contagem
- Log real do Actions identificou falha na asserção de `Program.cs:263`, que esperava 6 ocorrências.
- Caso contém 3 estrofes + 1 coro + 1 coro + coro final 2x = 7 ocorrências. O valor esperado no teste estava incorreto.
- Corrigida a expectativa para 7, sem alterar o algoritmo de produção.
- Aguardando CI completo para validar a correção.


## 27/11/2026 — Protocolo de continuidade e execução
- Usuário pediu continuidade sem interrupções por perguntas rotineiras: avançar até entregar versão testável; perguntar somente quando uma mudança puder afetar estrutura ou funções já funcionais.
- Acordado manter dois registros no GitHub: `MEMORIA_CONTINUA.md` (histórico cronológico) e `RETOMADA_ATUAL.md` (estado compacto para retomar).
- Ao iniciar nova conversa, consultar registros, branch, commits e Actions antes de agir.
- Ao concluir marcos, atualizar os arquivos e registrar testes/resultados reais. Se o GitHub não estiver acessível, preparar Markdown na conversa e informar que não foi publicado.
- Nenhuma autorização para merge na main, remover recursos funcionais ou modificar arquitetura fora do escopo foi concedida.


## 27/11/2026 — Liberdade de remodelagem da aba
- Usuário esclareceu que não considera úteis os comandos atuais da aba Cadastro de Letras, pois não funcionaram no uso esperado.
- Autorizou explicitamente remodelar a área, substituir controles e fluxo, criar uma experiência moderna e funcional e remover comandos antigos que não tenham utilidade comprovada.
- A preservação passa a priorizar o resultado do produto e os dados existentes, não a manutenção de botões antigos. Nenhuma função fora da aba Cadastro de Letras deve ser alterada sem necessidade e justificativa.
- Direção de produto: dois fluxos claros — Automático (análise/alinhamento do áudio real com confiança e revisão) e Manual (blocos/cartões grandes, marcação durante playback, navegação, desfazer, reordenação e repetição de ocorrências sem duplicar texto-fonte).
- Persistência obrigatória por música, com recuperação da letra, estrutura, ordem de execução e tempos. O acesso pelo controle remoto será desenvolvido após auditoria do protocolo atual, sem quebrar Ao Vivo/Bíblia.
- O usuário autorizou pesquisa técnica e execução de comandos disponíveis para trazer a solução integrada e pronta; não quer ser chamado para testar etapas intermediárias.
- Estado: decisão aprovada; implementação e validação ainda pendentes. Não declarar a aba pronta antes de build e testes.


## 27/11/2026 — CI Windows #931 concluído
- Run do GitHub Actions: `46067616951`, associado ao commit `6350d2819950907e7490422353cd1b6d52c7322f` na branch `feature/lyrics-structure-fast-sync`.
- Jobs `build` e `cloud-worker-tests`: ambos `completed/success`.
- O job Windows concluiu Restore, Build, `Test cue timeline`, pacote portátil, instalador Inno Setup e upload dos artefatos.
- O job cloud concluiu testes do serviço de mídia offline, Help coverage, verificações C#, Cloudflare Worker e página remota/mobile.
- Artefatos: `Lyravoxen-Windows-x64` (ID `15231637109`), `Lyravoxen-Windows-x64-portable` (ID `15231617268`), `Lyravoxen-Installer-Windows-x64` (ID `15230839460`). Integridade dos ZIPs baixados verificada.
- Resultado limitado ao código do commit acima e às verificações configuradas; não valida alinhamento de áudio cantado, a UI remodelada ou cadastro pelo controle remoto.


## 27/11/2026 — Auditoria funcional inicial do fluxo atual

### Interface WPF existente
- A aba atual ainda é composta por trilho de ferramentas, editor de texto completo e prévia.
- Os comandos expostos incluem limpeza/consulta de letra, estimativa, cadastro rápido, salvar/sincronizar, reconhecimento e marcação por toque.
- O texto orienta separar frases por linha e estrofes por linha em branco; isso ainda exige organização manual da letra.

### Reconhecimento e marcação
- `StartAutoRecognitionAsync` cria `LiveAudioTranscriptionService` associado ao instante de reprodução e recebe transcrições progressivas enquanto a música toca. O fluxo observado é reconhecimento incremental ao vivo; não é ainda forced alignment completo de toda a gravação nem análise estrutural preparatória do áudio.
- `MainWindow.TapSync.cs` usa `TapSyncPlanner.SplitStanzas`: um toque marca o início de uma estrofe. A prévia usa `BuildCues` e a constante `TapSecondsPerLineForLast = 3.0` para estimar a duração das linhas finais. Não há cartões individuais por frase/linha, nem navegação/reordenação individual de ocorrências nessa tela.
- A estrutura nova (`LyricsStructureAnalyzer`) tem testes no projeto de timeline, mas a classe principal `MainWindow.xaml.cs` não a chama. Portanto, o parser validado ainda não alimenta a experiência WPF.

### Persistência e recuperação
- `PermanentLyricsArchive` clona e persiste `Sections` e `ExecutionOrder`.
- Porém, `PersistCurrentCues` cria/atualiza os itens da pasta "Músicas sincronizadas" copiando metadados, `FullLyrics` e `Cues`, sem copiar `Sections` e `ExecutionOrder`. Essa integração precisa ser corrigida antes de depender do novo modelo na interface.
- A chave do arquivo permanente prioriza o ID do vídeo; para outros itens, usa URL e, como fallback, metadados. O fluxo de reabertura precisa ser validado para manter a identidade exata da gravação.

### Controle remoto
- A página HTML atual expõe somente duas abas: Bíblia e Ao Vivo.
- O servidor atende comandos pela rota `/api` autenticada por PIN; o dispatcher remoto já conhece comandos de Ao Vivo, Bíblia e marcação por toque, mas ainda não há editor remoto de cadastro de letras.
- A nova aba deverá usar o mesmo modelo/serviço do Windows. O contrato atual e a leitura do corpo HTTP ainda precisam ser auditados antes de decidir se a edição de letras usará novos comandos ou uma operação POST dedicada. Não quebrar as rotas já usadas por Ao Vivo/Bíblia.

### Próxima ação técnica
Corrigir e testar a sincronização entre modelo estrutural, biblioteca e arquivo permanente; em seguida terminar auditoria de endpoints/protocolo e decidir o transporte seguro para texto longo. Só então implementar a interface automática/manual e a aba remota.


## 27/11/2026 — Auditoria técnica aprofundada

- **Motor atual:** `LiveAudioTranscriptionService` captura o mix de saída do Windows via WASAPI loopback, acumula blocos de 5 segundos, converte para mono 16 kHz e transcreve com Whisper GGML Base local em português. É reconhecimento progressivo durante reprodução; não oferece forced alignment da gravação inteira, voice separation ou mapa de estrutura musical.
- **Parser atual:** usa parágrafos delimitados por linhas em branco e fingerprints textuais exatos. Repetição textual idêntica pode sugerir coro, mas variações pequenas não são agrupadas; repetição também não é prova musical por si só. A ocorrência ainda não armazena tempo/confiança.
- **Modelo de ocorrência:** `LyricsExecutionOccurrence` guarda ID da seção, rótulo/tipo, índice e origem; campos temporais e confiança ainda precisam ser adicionados no desenho do alinhador.
- **Controle remoto:** `RemoteControlServer.HandleAsync` aceita apenas GET; buffer de requisição de 65.536 bytes; `/api` verifica PIN e encaminha `c` (comando) e `a` (argumento). A página atual tem apenas Bíblia/Ao Vivo. Para texto extenso, a proposta é adicionar rota POST autenticada separada, sem mudar os comandos GET existentes.
- **Preservação de compatibilidade:** nenhuma rota existente foi alterada nesta etapa. A nova rota POST é uma extensão aditiva planejada para o editor remoto, mantendo Ao Vivo/Bíblia sob o mesmo contrato atual.


## 28/11/2026 — Remodelagem da grade, compatibilidade e prioridade online/offline

### Pedido do usuário
- A antiga aba de letras não estava funcional para o fluxo pretendido. O usuário apresentou capturas do Holyrics como referência de pesquisa integrada e edição por grade de slides/cartões: selecionar cada bloco visual, acompanhar a prévia, marcar o instante na música e salvar.
- O usuário também esclareceu que o arquivo baixado offline deve ser cópia de segurança: com internet, a reprodução deve usar o vídeo original do YouTube para que a imagem apareça; sem internet, utilizar o arquivo local.
- O usuário forneceu logs de compilação com ambiguidades WPF/Windows Forms e nomes de controles TapSync removidos.

### Implementações e correções
- Criada a interface “Cadastro de letras / Estúdio de Letras”: pesquisa LRCLIB, pesquisa web alternativa, texto-fonte integral, cartões por slide de projeção, prévia, repetição de bloco, reordenação, marcação manual sequencial, desfazer, salvar e cancelar.
- A busca LRCLIB foi documentada com os campos reais de pesquisa (título/intérprete/álbum); “Pesquisar na web” fica separado para busca alternativa.
- O Whisper local incremental passou a comparar com a sequência expandida de cartões e mapear detecções para o slide; detecções estimadas/baixa confiança ficam sinalizadas.
- `CueTimeline.Normalize` passou a preservar origem, ocorrência, confiança, necessidade de revisão e tipo de marcação.
- `LyricsExecutionOccurrence.LineOrder` armazena a ordem personalizada dos slides; arquivo permanente e clones preservam o campo.
- Corrigidos tipos WPF/WinForms ambíguos em `MainWindow.LyricsEditor.cs`; `KeyEventArgs` é explicitamente WPF.
- `MainWindow.TapSync.cs` foi convertido da marcação por estrofe para cartão/slide e referências antigas a controles removidos foram eliminadas.
- `MainWindow.RemoteLive.cs` calcula estado da marcação a partir de cartões e preserva o comando remoto `tapundo`; `TapUndo()` wrapper mantém atalho de voz.
- Player online-primeiro: fila e seleção na Biblioteca tentam YouTube quando existe vídeo original; a cópia local permanece como reserva até `state == 1`. `playerError` recorre a arquivo local válido.
- A validade do arquivo local agora limita somente o fallback; se o arquivo expirou, o vídeo original ainda pode tocar online.

### Builds e testes confirmados
- **#974**, commit `91a7bc1`, run `46105291580`: sucesso nos jobs `cloud-worker-tests` e `build`.
- **#975**, commit `26c70d1`, run `46105922703`: sucesso nos dois jobs; validou prioridade online e fallback local.
- **#976**, commit `b2a0dfa`, run `46106316394`: sucesso nos dois jobs; suíte auxiliar 17/17; Windows build e `Test cue timeline` aprovados. Artefatos: Windows x64 `15247444367`, portátil `15248120574`, instalador `15248205075`.
- ZIP do portátil (artefato #976) verificado: ZIP externo e interno íntegros (`testzip() == None`), arquivo interno inclui `Lyravoxen.exe` (1.438 entradas). ZIP do instalador íntegro; executável extraído possui cabeçalho `MZ`.

### Limitações e próximo passo
- A sincronização automática ainda é reconhecimento Whisper incremental durante a reprodução, não forced alignment completo anterior ao playback.
- A terceira aba remota dedicada ao cadastro de letras ainda não foi construída; compatibilidade dos comandos de marcação existentes foi mantida.
- Ainda não há teste manual real em música cantada. Próxima ação é a rodada manual controlada do usuário com vídeo online/offline, backup expirado e marcação por cartões, registrando resultados sem assumir sucesso antes da verificação.


## 28/11/2026 — Correções solicitadas após captura do Estúdio de Letras

- Implementado ajuste manual persistente de tempo por cartão e propagação para os cartões posteriores, com passos de 0,1 s e 0,5 s e ação de desfazer.
- Implementado “Continuar daqui”, para quando a música já está em andamento ou a letra é adicionada depois do início.
- Priorização heurística de PT-BR no catálogo, com rótulo explícito de probabilidade.
- Corrigidos os botões desabilitados na primeira seleção do catálogo; a pesquisa permanece independente do player.
- Criado mecanismo inicial de failover YouTube/arquivo local e retorno ao YouTube preservando posição. O monitor é executado em intervalos de 2 s, exige duas falhas consecutivas para evitar falsos positivos e continua ativo durante buffering.
- CI #980 falhou por cobertura da Ajuda; #981 falhou por namespaces ausentes na classe parcial; ambas as causas foram corrigidas.
- CI #982 aprovado integralmente, com artefatos Windows, portátil e instalador.
- CI #983 estava em andamento para validar o último ajuste de detecção em buffering.
- Teste manual de perda/retorno real de internet ainda pendente; CI não substitui esse teste.


## 28/11/2026 — Linha do tempo visual, prévia e controles de ritmo

- Usuário pediu uma linha do tempo sob a prévia da projeção, arrastável com mouse e controlável pelas setas, para revisar o adiantamento/atraso antes de confirmar.
- Implementado slider em escala de segundos da música. As setas movem 0,1 s; Shift + setas, 0,5 s; Page Up/Page Down, 1 s.
- A leitura temporária mostra a alteração prevista para a frase selecionada e a próxima frase marcada. Arrastar não grava nada; Aplicar salva o deslocamento na frase selecionada e nas posteriores; Cancelar restaura o tempo; Desfazer reverte o ajuste aplicado.
- A prévia usa a função pura PreviewShiftAfterAnchor, com teste para garantir que a lista original não é alterada antes de aplicar e que a frase não ultrapassa a anterior.
- Os controles “Acelerar 1%” e “Desacelerar 1%” foram adicionados antes desta etapa e aprovados no build #984.
- Build #985 revelou ambiguidade do tipo KeyEventArgs entre WPF e Windows Forms; corrigido no commit 899ed86.
- Build #986 aprovado: ambos os jobs, compilação WPF, teste de timeline e demais testes auxiliares concluídos com sucesso.
- Artefatos #986: Windows x64 15273631141; portátil 15273516795; instalador 15273197863.
- Teste manual no computador do usuário ainda pendente; roteiro criado em docs/ROTEIRO_TESTES_CADASTRO_LETRAS.md. CI não comprova arraste real do mouse nem queda/retorno de rede no WebView2.


## 28/11/2026 — Failover online/offline e retomada pelo ponto salvo

- Usuário relatou parada de áudio e letra quando a internet caiu, e reprodução offline começando do zero. Screenshot da música “Trio R3 — Te ver” e relatório técnico foram analisados.
- Causa identificada: a sonda YouTube podia lançar exceção em queda de rede; o timer a ignorava sem incrementar o contador de falhas.
- Causa identificada: a reserva offline era procurada apenas por VideoId, mas MP3/WAV importados diretamente não têm necessariamente esse ID.
- Causa identificada: o MediaElement recebia Play antes de MediaOpened/seek, o que permitia iniciar em zero; a posição também não era persistida na ficha offline.
- Correções: probe do YouTube usa método que converte timeout/HTTP exceptions em indisponibilidade; duas falhas consecutivas disparam failover.
- Matcher tenta ID exato e, sem ID, utiliza TrackTitleParser/LyricsPreviewService para limpar nomes completos, separar intérprete/título, retirar sufixos e aceitar apenas correspondência única e válida.
- Arquivos expirados, inexistentes ou correspondências ambíguas não são usados.
- MediaElement espera MediaOpened, posiciona, só então inicia. Os cues em memória são transferidos à cópia offline e a projeção não é limpa durante a troca.
- Posição persistida em LastPlaybackPositionSeconds na biblioteca; salva durante playback, pause e fechamento. Reabrir offline usa o último ponto; selecionar a mesma faixa em execução não reinicia.
- Retorno online mantém áudio local até o YouTube confirmar a reprodução no segundo corrente.
- Diagnóstico/Relatório ampliados para testar YouTube e Whisper nativo e mostrar associação/estado da reserva offline.
- Build #988 falhou por falta de System.IO; corrigido.
- Build #989 aprovado com failover principal.
- Build #990 falhou na análise estática por método legado de normalização redundante; removido.
- Build #991 cancelado por atualização subsequente.
- **Build #992 aprovado**: ambos os jobs, WPF, Test cue timeline, parser de nome de arquivo e diagnóstico Whisper.
- Artefatos #992: Windows x64 15275724729, ZIP portátil 15276283376, instalador 15276926788.
- Teste manual de queda/retorno de internet e retomada no Windows ainda pendente. Roteiro em docs/ROTEIRO_TESTES_FAILOVER_OFFLINE.md.


## 28/11/2026 — Novo áudio de WhatsApp recebido; conteúdo ainda não transcrito

### Solicitação do usuário
O usuário anexou o áudio `WhatsApp Ptt 2026-11-28 at 15.38.00.ogg` e pediu para ouvi-lo, identificar se contém informações sobre o projeto Lyravoxen e, como regra de trabalho, salvar cada etapa antes de avançar. Também pediu eficiência, criatividade e continuidade de desenvolvimento.

### Verificação efetivamente realizada
- Arquivo acessível no ambiente da conversa.
- Duração confirmada: **01:57.493**.
- Formato: **OGG / Opus**, mono, 48 kHz.
- Áudio foi aberto e dividido em trechos sequenciais para inspeção.
- **Não existe transcrição textual confiável disponível neste ambiente neste momento.** Não atribuir ao áudio funcionalidades, requisitos, decisões ou aprovações sem recuperar as palavras com segurança.
- Foi pesquisada uma integração que pode exportar transcrições: **Descript**. O estado consultado informa que ainda não está conectado/instalado; nenhuma conexão foi feita e nenhum dado foi enviado ao serviço.
- Nenhuma ideia ou decisão do conteúdo do áudio foi inferida ou aprovada.

### Estado da etapa
- **Concluído:** recebimento, abertura e identificação técnica do arquivo.
- **Pendente:** transcrever integralmente os 1m57s e separar trechos que mencionam o Lyravoxen de conversas paralelas.
- **Pendente após transcrição:** extrair requisitos, ideias, decisões explícitas, dúvidas e ações; classificar em solicitação do usuário, proposta, aprovada, rejeitada ou pendente; só então planejar implementação.

### Próxima ação
Obter uma transcrição fiel do áudio. O Descript foi sugerido como opção de transcrição, mas depende de conexão/autorização do usuário; alternativamente, o usuário pode fornecer uma transcrição exportada. Depois, revisar o texto completo e registrar cada decisão antes de implementar qualquer mudança.

### Regra de continuidade solicitada
A partir desta etapa, em trabalhos do Lyravoxen: salvar um checkpoint cronológico nos arquivos de memória/histórico antes de avançar para a próxima etapa, registrar alterações e resultados reais, não tratar sugestões como decisões aprovadas e atualizar o registro compacto de retomada. Não afirmar que uma etapa foi salva sem confirmar a atualização do GitHub.


## 28/11/2026 — Áudio WhatsApp transcrito e requisitos do Cadastro de Letras
- Transcrição integral, com marcações de tempo, salva em `docs/TRANSCRICAO_AUDIO_2026-11-28.md`.
- Usuário considera a pesquisa de letras funcional; preservar esse fluxo.
- Solicita menos botões, blocos que projetam ao clicar, navegação por teclado, modo manual que desative a projeção automática, correção do travamento ao deslocar cerca de um segundo e salvamento exclusivamente pelo botão Salvar.
- A combinação exata de teclas ainda não foi definida; setas para navegar e Enter/Espaço para projetar é proposta, não decisão aprovada.
- Nenhum código foi alterado. Próxima etapa: mapear o fluxo atual e criar testes de regressão antes da implementação.


## 28/11/2026 — Diagnóstico técnico do Cadastro de Letras
# Diagnóstico técnico — Cadastro de Letras (28/11/2026)

**Branch:** `feature/lyrics-structure-fast-sync`  
**Base inspecionada:** HEAD anterior a esta documentação. Nenhum arquivo de código foi alterado nesta etapa.  
**Origem dos requisitos:** `docs/TRANSCRICAO_AUDIO_2026-11-28.md`.

## Achados confirmados no código

### A. Blocos não projetam ao clicar
Arquivo: `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs`.
- `LyricsLineCardsList_SelectionChanged` apenas atualiza `ProjectionPreviewText`, `NextProjectionPreviewText`, `ManualCurrentLineText` e o slider de tempo.
- Não chama `PublishLyric` nem `QueueHolyricsUpdate`.
- O botão dentro de cada cartão (`MarkLyricsLine_Click`) marca a frase no instante atual; não projeta o cartão.
- `PublishLyric(string)` já é a rota comum de publicação: atualiza a janela interna e enfileira a atualização no Holyrics. É preferível reutilizar a rota existente.
- A lista atual trata Space como marcação e Ctrl+↑/↓ como reordenação; não tem Enter para projetar nem navegação contextual de blocos.
- F6/F7/F8/F9 globais navegam/projetam `CueList` (cues salvos), não os cartões do editor.

### B. Já existe um estado manual de projeção reutilizável
Arquivo: `MainWindow.xaml.cs`.
- `_manualProjectionMode` suspende o avanço automático baseado nos tempos em `ProcessAudioCue` e no evento de estado do player.
- `ProjectSelectedCue_Click` ativa manual; `ResumeAutomaticProjection_Click` volta ao automático alinhado ao tempo atual.
- O editor de cartões não possui um controle próprio para ativar esse modo.
- A rota de reconhecimento cantado usa `_automaticLyricsActive` separadamente. Ao entrar em modo manual, deve-se interromper a emissão automática do reconhecedor de forma controlada, sem persistir o rascunho.

### C. Autosave confirmado nos ajustes de sincronização
Arquivo: `MainWindow.LyricsEditor.cs`.
- `AdjustSelectedLyricsTiming` adiciona o ajuste diretamente a `_currentVideo.TimelineAdjustments`, altera os cartões e chama `SaveLyricsEditor_Click` imediatamente.
- O callback de Desfazer também chama `SaveLyricsEditor_Click`.
- `AdjustSelectedLyricsRate` também chama `SaveLyricsEditor_Click` imediatamente e no Desfazer.
- `ApplyTimelineAdjustmentPreview_Click` anuncia “Ajuste aplicado e salvo”, apesar de o usuário querer uma confirmação separada pelo botão Salvar.
- `SaveLyricsEditor_Click` é a rota explícita de commit e chama `PersistCurrentCues`.
- `CueTimeline.PreviewShiftAfterAnchor` é não destrutivo e retorna uma nova lista; a prévia do slider não altera por si só o áudio nem a lista original. O caminho mutável/persistido está no Apply/Adjust acima.

### D. Outros autosaves no fluxo do Cadastro de Letras
Arquivo: `MainWindow.xaml.cs`.
- `StartAutoRecognitionAsync` grava `FullLyrics`, `ExecutionOrder` e `Sections`, e chama `SaveCurrentFullLyrics` antes de iniciar o reconhecimento.
- `StopAutoRecognitionAsync(savePartial: true)` chama `SaveLyricsEditor_Click` ou persiste `_manualDraftCues` diretamente.
- A sincronização manual ao vivo, ao marcar a última linha em `MarkCueAtCurrentTime_Click`, chama `PersistCurrentCues` automaticamente.
Esses caminhos precisam virar rascunho e aguardar **Salvar cadastro**, para cumprir o pedido de “só salvar quando eu aplicar no botão Salvar”. A gravação ao vivo ainda deve projetar as linhas para ensaio; apenas a persistência na biblioteca deve esperar o clique.

### E. Excesso de controles visíveis
Arquivo: `MainWindow.xaml`, aba `ManualSyncTab`.
- A pesquisa aparece no cabeçalho e novamente dentro do expansor de texto-fonte.
- Há controles visíveis para desfazer, repetir, reordenar, marcar, iniciar/continuar/finalizar/cancelar sequência, quatro nudges, acelerar/desacelerar, reconhecimento, slider, aplicar/cancelar prévia e duas chamadas para o mesmo handler de salvar.
- O cabeçalho mostra “AUTOSAVE APÓS SALVAR”, rótulo confuso para o comportamento desejado.
- Há dois botões com `SaveLyricsEditor_Click`: “Salvar cadastro” e “Concluir e salvar”.

## Travamento relatado: o que está provado e o que falta provar
- Está provado que o ajuste de tempo/ritmo salva automaticamente e regrava a lista de cues enquanto a reprodução pode estar em andamento.
- O salvamento substitui `_cues` via `Clear/AddRange/RefreshCueList`; o índice `_lastAutomaticCue` precisa ser reavaliado após a atualização para que a próxima projeção não fique com estado antigo.
- Ainda não há evidência suficiente para afirmar que o player de áudio em si recebeu Pause/Stop/Seek. Os métodos de ajuste que foram inspecionados não chamam esses comandos diretamente.
- A correção deve provar por teste que ajustar +/-1s mexe apenas no rascunho da letra e que o áudio segue tocando. No commit do usuário, a projeção automática deve ser realinhada ao segundo corrente, sem reiniciar a mídia.

## Plano de implementação, em etapas

### Etapa 1 — Usabilidade e projeção manual dos blocos
1. Preservar integralmente a pesquisa de letras e sua rota atual.
2. Adicionar controle visível “Projeção automática”. Desmarcado = modo manual.
3. No manual, clicar em um cartão projeta o texto integral do cartão via `PublishLyric`, incluindo Holyrics.
4. Teclas no foco da lista: ↑/↓ selecionam bloco anterior/próximo; Enter projeta o bloco selecionado. Space mantém a função de marcação já existente; Ctrl+↑/↓ mantém reordenação.
5. Sincronizar o toggle com os atalhos globais de projeção manual/automática.

### Etapa 2 — Rascunho e salvamento explícito
1. Copiar `TimelineAdjustments` do vídeo para uma lista draft isolada quando o editor carregar.
2. Preview, Apply, Nudge, Rate, Repeat, Move e Undo alteram somente o estado draft/cartões; nunca chamam persistência.
3. Somente `SaveLyricsEditor_Click` copia cues, seções, ordem e ajustes do draft para `_currentVideo` e chama `PersistCurrentCues`.
4. Reconhecimento cantado e sincronização manual continuam projetando durante a sessão, mas mantêm as marcações em draft até o clique Salvar.
5. Adicionar indicação “Alterações não salvas” e confirmação ao trocar de música/recriar cartões se houver alterações pendentes; Cancelar descarta sem gravar.

### Etapa 3 — Simplificação visual
1. Deixar um único botão Salvar.
2. Remover o botão de pesquisa duplicado, sem alterar a busca principal.
3. Mover nudges, ritmo, reordenação, repetição e controles menos usados para um Expander “Ferramentas avançadas”.
4. Manter visíveis modo automático/manual, cartões, ação de marcar necessária e reconhecimento, sem perder funcionalidades.

### Etapa 4 — Testes e validação
- Selecionar/clicar cartão no manual publica texto na janela e no Holyrics.
- Clique no botão interno “Marcar agora” não deve projetar por acidente.
- Setas mudam seleção; Enter projeta; Space ainda marca; Ctrl+↑/↓ reordena.
- Automático desmarcado não permite que timer/voz sobrescreva o bloco manual.
- Ajustar +1s/−1s não altera `_currentVideo`, biblioteca nem player até Salvar.
- Desfazer restaura o draft sem persistência.
- Salvar aplica todos os ajustes e recalcula a projeção pelo segundo atual; não reinicia/pausa música.
- Fechar/trocar de música com draft oferece Salvar/Descartar/Continuar editando.
- Testar reconhecimento automático e sincronização manual com o novo commit explícito.

## Limites e decisão
- Pesquisa está confirmada pelo usuário como funcional: preservar.
- As setas/Enter são a proposta concreta de mapeamento de teclado; o usuário pediu teclado, mas não nomeou teclas. A implementação seguirá esse padrão simples e manterá Space/Ctrl+setas existentes.
- “RollLyrics” será tratado como referência ao modo de projeção automática do Lyravoxen, sem remover componente externo até confirmar a identificação no código.
- Nenhum código foi alterado neste checkpoint; próxima fase começa com a Etapa 1.

## 28/11/2026 — Etapa 1 do editor implementada e validada em compilação
- Commit funcional: `f10663a`; correção estrutural XAML: `3900acd80f2a10919d99595de95f27997079320e`.
- Adicionado controle Projeção automática no Cadastro de Letras; desmarcado ativa modo manual. Clique em cartão publica o texto pela rota existente `PublishLyric`, usada para janela interna/Holyrics.
- Teclas: setas ↑/↓ e ←/→ mudam cartão; Enter/F8 projeta; F6/F7 navegam contexto do editor; Space continua marcando; Ctrl+↑/↓ reordena.
- Sincronização da opção com o modo manual/automático global. Entrar em modo manual encerra reconhecimento cantado sem salvar rascunho.
- Reduzidos controles sempre visíveis; ações menos usadas em Expander recolhido; removida pesquisa de catálogo duplicada e botão Salvar duplicado. Pesquisa principal preservada.
- Build #994, run 46182276256, SHA `3900acd80f2a10919d99595de95f27997079320e`: job auxiliar passou; Build WPF e Test cue timeline passaram. No momento do checkpoint, uploads de artefatos ainda estavam em andamento; verificar conclusão depois.
- Próxima etapa: isolar ajustes em rascunho e remover autosaves de ajuste/ritmo/reconhecimento/sincronização manual; persistir somente no botão Salvar.


## 28/11/2026 — Checkpoint Etapa 2: rascunho e salvamento explícito

- Fonte do usuário: áudio WhatsApp de 01:57.493; transcrição integral correspondente em docs/TRANSCRICAO_AUDIO_2026-11-28.md.
- Etapa 1 de projeção manual dos blocos e navegação por teclado foi implementada e validada no build #994 (SHA 3900acd80f2a10919d99595de95f27997079320e); ambos os jobs passaram. Artefatos: Windows 15278705209, portátil 15278019383, instalador 15278640060.
- HEAD atual cb4fbc270b08bb85caf9d8eb5b2270d34b31859a contém início da etapa de salvamento explícito, mas o CI #995 (run 46183688898) falhou em C# static checks: _manualDraftCuesPendingSave, SetLyricsEditorDirty e ConfirmDiscardLyricsEditorChanges sem declaração/definição. Build WPF foi ignorado.
- Auditoria identificou autosaves remanescentes: ajuste/ritmo/Undo; pesquisa integrada LRCLIB; fim da marcação manual; perda de foco dos metadados; conclusão da marcação por toque.
- Decisão funcional registrada: todos esses caminhos devem alterar somente o rascunho e continuar projetando normalmente; apenas Salvar cadastro grava permanentemente.
- Testes planejados: preview/apply/undo sem mutar modelo persistido; pesquisa só preencher rascunho; cues Whisper e marcação manual não persistirem até Save; Save copiar campos/ordem/seções/cues/ajustes e realinhar projeção sem comandar transporte.
- Documento técnico completo: docs/ETAPA2_RASCUNHO_SALVAMENTO_EXPLICITO.md. Main continua intocada. Etapa do failover offline (#992) permanece separada.




## 28/11/2026 — 19:40 (America/Maceio) — Build #1010 aprovado; implementação de rascunho conferida
- Branch `feature/lyrics-structure-fast-sync`, HEAD `3193571507f252787ab6ca722bb1933af00cc8d6`.
- #1008 e #1009 falharam na etapa `C# static checks` porque `_tapSessionPreviousDirty` e `_tapSessionPreviousDraftProjectionActive` não estavam declarados no partial WPF incluído no projeto; o job de build foi ignorado.
- #1010 moveu as declarações para `src/Lyravoxen.Desktop/MainWindow.TapSync.cs`, excluiu o arquivo solto no diretório `src/Lyravoxen` e passou nos jobs `cloud-worker-tests` e `build`.
- Testes automatizados do modelo `LyricsEditorDraft` conferem que a edição de metadados, letra, cues, seções, ordem e ajustes não altera `LibraryVideo` antes de `CommitTo`; commit transfere uma cópia completa. O step `Test cue timeline` passou no #1010.
- Artefatos #1010: Windows x64 `15281958960`; portátil `15282103706`; instalador `15282153776`.
- Revisão de código confirma que o novo Cadastro direciona pesquisa, marcação, ajustes e reconhecimento ao rascunho e que **Salvar cadastro** é a rota explícita de persistência.
- Pendências: testar/automatizar cancelamento e troca de faixa; revisar os handlers legados `AddCue_Click` e `ImportLyrics_Click` da aba Controles manuais, que ainda persistem diretamente; confirmar código legado `SaveFullLyrics_Click` sem handler XAML. Não declarar Etapa 2 funcionalmente concluída só pela compilação.
- Sem alteração de código neste checkpoint; apenas documentação e atualização de continuidade. Main não mesclada.


## 28/11/2026 — Auditoria pós-build #1010
- Reouvido/transcrito áudio de 01:57.493: editor com botões demais; pesquisa está boa; blocos devem projetar no clique; teclado e modo manual; ajuste de aproximadamente 1 segundo não pode travar nem salvar sozinho.
- Conferido código #1010: toggle de projeção, cards clicáveis no manual, teclado, linha do tempo com mouse/setas/preview, rate 1%, Continue daqui, busca durante playback, ranking heurístico BR e draft/save explícito.
- A pesquisa usa janela modal: música continua, mas janela principal fica bloqueada até fechar.
- Diagnóstico e Relatório são úteis e devem permanecer.
- Encontrados handlers legados `AddCue_Click` e `ImportLyrics_Click` que ainda chamam persistência diretamente.
- Encontrado risco de rascunho não salvo ser sobrescrito durante troca online/offline da mesma gravação.
- A sonda HTTP do YouTube não cobre todos os casos de buffering/stream parado.
- Failover e retomada ainda não foram testados manualmente; o roteiro marca os cenários como Não testado.
- Terceira aba remota completa e forced alignment prévio não foram encontrados no código.
- Relatório detalhado: `docs/AUDITORIA_STATUS_LYRAVOXEN_2026-11-28.md`; roteiro atualizado: `docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1010.md`.


## 28/11/2026 — Correções P0 e build #1012
- Centralizadas as operações legadas de adicionar/importar/editar/excluir/mover frases no rascunho; removeram-se persistências diretas desses handlers.
- Controle remoto da música atual: colar letra e estimar tempos agora preparam draft, sem persistir direto.
- Snapshot completo do rascunho (metadados, texto, cues, seções e ordem) é capturado antes das trocas de fonte e reutilizado nas transições YouTube/offline/YouTube da mesma gravação.
- Novo monitor verifica estado de buffering e ausência de avanço de tempo, com testes puros para pausa, recuperação e travamento; failover usa o ponto atual.
- CI #1011 falhou pelo helper antigo ainda chamado no RemoteLive; corrigido em `c4524bb`.
- CI #1012 (`46200679524`) passou nos dois jobs, incluindo WPF, Test cue timeline, pacote portátil e instalador.
- Artefatos: installer `15285765963`; Windows `15285732252`; portable `15285339480`.
- Testes reais de queda de internet, retorno e projeção Holyrics ainda precisam ser feitos no Windows. Ver `docs/ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md`.


## 29/11/2026 — Revisão de UX e build #1014
- Dialog de letra encontrada: Sim salva e segue; Não descarta e cancela a substituição mantendo tela; Cancelar mantém draft.
- Botão Cancelar edição restaura a última versão salva sem gravar as alterações.
- UI simplificada com texto-fonte recolhido, cartões verticais full-width, modos Auto/Manual explícitos.
- Auto usa cues existentes ou inicia Whisper incremental quando há texto e faltam tempos; Manual projeta cartão selecionado.
- Navegação circular implementada e testada.
- Controle remoto com aba Letras e comandos de projeção; botão Offline adicionado aos pedidos móveis.
- Failover 1s/3s/5s; retorno online só após confirmação do estado/posição, backoff 2/4/8/12s.
- CI #1014 (run 46206127793) passou nos dois jobs; WPF, Test cue timeline e Playwright mobile passaram.
- Artefatos: installer 15288415291, portable 15288380272, Windows package 15288320460.
- Teste manual real em Holyrics, celular, download e internet continua pendente.


## 28/11/2026 — Erros #1093, reconstrução visual integral e auditoria de controles

- Usuário reportou warning CS0105: `System.Windows.Controls` duplicado em `MainWindow.LyricsEditor.cs`.
- Usuário reportou error CS0246: `HttpClient` não encontrado em `LyricsCloudSyncService.cs`.
- Correção #1: adicionado `using System.Net.Http;` no cliente cloud.
- Correção #2: removida a segunda diretiva `using System.Windows.Controls;`.
- A composição XAML integral de `ManualSyncTab` foi substituída. Estrutura nova: cabeçalho/sincronização; metadados; faixa de ferramentas; área principal com roteiro à esquerda e controle/prévia/timeline à direita.
- Texto-fonte passou a ficar recolhido por padrão; ações secundárias foram agrupadas em expansores e a busca web foi centralizada.
- Auditoria automatizada: zero nomes de controle ausentes, zero nomes duplicados, zero eventos antigos ausentes.
- Ajuda contextual foi atualizada para descrever a nova organização.

### CI
- #1093 (run `46215371701`) falhou com CS0246/CS0105.
- #1097 (run `46217059906`): job auxiliar passou integralmente, incluindo Help, C# static, Worker, formulários e Playwright mobile. Windows estava no passo `Build native adblock engine` quando consultado; WPF ainda pendente.
- Próximo CI após atualização documental deve confirmar build Windows e timeline; não declarar artefato aprovado antes dos dois jobs verdes.

### Limite de sincronização
A implementação atual sincroniza letras cadastradas em vídeos do YouTube. Música MP3/WAV exclusivamente local ainda não sincroniza. Não afirmar que essa função está pronta. Não envia áudio, caminhos locais ou rascunhos.

### Próximos testes
WPF publish, timeline tests, Windows package, portable ZIP, installer, Holyrics/projetor real e sync entre dois PCs.


## 28/11/2026 — Diagnóstico completo da falha Windows #1097

- Job auxiliar de #1097 passou por completo.
- Job Windows passou Restore e compilação nativa Rust/adblock, mas falhou no primeiro `dotnet publish`.
- Causas:
  1. `LyricsInterchangeService.cs` sem `System.IO`: ausentes `Path`, `StringReader`, `InvalidDataException`; erros de switch/string derivaram do `Path` não resolvido.
  2. `LyricsCloudSyncService.cs` sem `System.IO`: ausentes `Path`, `File`, `Directory`.
  3. `MainWindow.LyricsInterchange.cs` usava `OpenFileDialog` e `SaveFileDialog` sem qualificação em projeto que referencia WPF e WinForms.
- Patch em andamento: imports explícitos e aliases `OpenFileDialog = Microsoft.Win32.OpenFileDialog`, `SaveFileDialog = Microsoft.Win32.SaveFileDialog`.
- Warning nullable em `MainWindow.LyricsEditor.cs(656,84)` permanece não bloqueante e deve ser avaliado separadamente, sem misturar com os erros de build.
- Nova compilação obrigatória antes de fechar esta etapa.


## 28/11/2026 — Nova ordem do usuário: reconstruir o Cadastro de Letras do zero

### Pedido do usuário (não é sugestão do agente)
- O usuário rejeitou a experiência atual de Cadastro de Letras por ser complexa, difícil de entender e disfuncional.
- Determinou começar do zero **a aba Cadastro de Letras**, usando como referências FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics.
- Pediu pesquisa comparativa, inclusive de opções open source, para extrair padrões úteis de um ou mais produtos, respeitando licenças e direitos.
- Pediu que qualquer novidade pertinente ao operador também seja implementada na área Letras do controle remoto e que a Ajuda seja atualizada em cada mudança.
- Determinou preservar o que funciona e alterar somente a área explicitamente autorizada.
- Exigiu registro prévio de cada etapa em Markdown no GitHub e instruções persistentes para agentes lerem o histórico antes de agir.
- A frase “projeto pronto na aba próxima música” foi interpretada à luz da ordem de preservar áreas não solicitadas: a aba Próxima Música não deve ser modificada; a entrega pretendida é a nova aba Cadastro de Letras, em build Windows testada.

### Decisão de escopo registrada
- Reconstruir a experiência inteira de Cadastro de Letras, não o aplicativo inteiro.
- Preservar Próxima Música, player geral, Offline, Pedidos, Bíblia, temas, navegação global e integração compartilhada Holyrics.
- Controle remoto: atualizar somente área Letras.
- Ajuda: atualizar seção Cadastro de Letras.
- Não mesclar na main sem autorização.

### Sugestões do agente (ainda não aprovadas)
- Fluxo guiado Encontrar → Organizar → Sincronizar → Revisar/Salvar.
- Separação visual entre texto original, estrutura e ordem de execução.
- Ocultar ferramentas avançadas até serem necessárias.
- Tela móvel simplificada com ações essenciais.
Essas ideias serão avaliadas após pesquisa; não são decisões aprovadas.

### Protocolo de agente registrado
- Novo `AGENTS.md` na raiz; `.github/copilot-instructions.md`; `docs/ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`.
- `README.md` aponta para o protocolo.
- Script `tests/continuity_guard.py` confere presença e referências dos registros obrigatórios; workflow roda o script.
- Agentes devem ler memória, retomada, histórico e escopo antes de qualquer pesquisa ou edição e registrar a intenção no GitHub antes de implementar.

### Auditoria do CI #1099 (run 46217526691)
- Job auxiliar `cloud-worker-tests`: SUCCESS.
- Windows `dotnet publish`: passou; os erros prévios de namespaces IO e diálogos foram superados.
- Testes do modelo/editor: diversos checks passaram, incluindo rascunho isolado, navegação, failover, OpenLyrics round-trip, LRC e TXT.
- Falha restante: `OpenSong: importa títulos, autoria e seções`, em `tests/Lyravoxen.TimelineTests/Program.cs:656`. O workflow parou antes de empacotar ZIP/installer.
- Não considerar a build completa aprovada; investigar e corrigir o teste/importador OpenSong.

### Estado inicial da nova etapa
- Pesquisa de FreeShow/OpenLP/ProPresenter/EasyWorship/WorshipTools/CCLI/Letras.mus.br/Holyrics ainda não concluída.
- Nova implementação visual/funcional ainda não começou.
- O layout anterior não é considerado aprovado pelo usuário; seus commits permanecem no histórico.


## 28/11/2026 — Pesquisa comparativa e diagnóstico definitivo OpenSong

- Pesquisa oficial das oito referências concluída e salva em docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md.
- FreeShow (GPL-3.0) e OpenLP (GPL-3.0-or-later): referências open source; não copiar código sem compatibilidade formal. Lyravoxen não declara licença na raiz.
- ProPresenter: Reflow texto + miniaturas, arranjos e prévia SongSelect. EasyWorship: rótulo por slide, Ctrl+Enter e salvar na programação ou biblioteca. WorshipTools: desktop e remoto com limites por plano, operação offline. Holyrics: letra independente da ordem, repetição sem duplicação e controle remoto. SongSelect: conteúdo licenciado. Letras.mus.br: não fazer scraping nem extração automatizada.
- CI #1099 e #1100: build WPF passou; testes OpenLyrics, LRC, TXT e modelo passaram; falha permaneceu em OpenSong [V1]. Diagnóstico: parser não reconhece prefixo com número; o código cai no fallback [v1].
- Próximo patch pré-design está limitado ao serviço LyricsInterchangeService.cs e Program.cs, com testes de V1, C1, B1, P1, I1 e T1; preservar casos de uma letra só.
- Nova interface não iniciada; a proposta do agente segue não aprovada. Próxima Música continua protegida.


## 28/11/2026 — CI #1103 verde, auditoria técnica e arquitetura registrada

- #1103 (run 46218829199), commit b614ad860e0c5c94036ffdf9149e31970f7aa707: job auxiliar SUCCESS; WPF publish SUCCESS; motor Rust SUCCESS; Test cue timeline SUCCESS; portable ZIP e package Windows gerados; installer gerado e enviado.
- Artefatos: installer 15293450018; Windows x64 15293192480; portable ZIP 15293162504.
- OpenSong com marcadores V2/C1/B1/P1/I1/T1 foi corrigido e passou.
- Auditoria: draft e Save explícito são preserváveis; mover atual desloca cartão individual; Remote Letras não salva/descarta draft no telefone.
- Arquitetura em docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md antes do primeiro commit de UI.
- Próxima fase: reconstruir somente ManualSyncTab, mover ocorrências inteiras, atualizar somente p-lyrics e RegisterHelp, adicionar testes. Próxima Música e demais áreas seguem protegidas.


## 28/11/2026 — Registro prévio: completar Help coverage após o novo Estúdio
- CI #1106 (run 46220139688) parou em Help coverage; faltam menções a quatro controles existentes: “Usar letra + tempos”, “Usar texto para revisar”, `{Binding MarkButtonText}` e “🧪 Testar chave”.
- Intenção da próxima alteração: modificar somente `src/Lyravoxen/MainWindow.Help.cs` (seção `RegisterHelp`), sem alterar código de UI, handlers ou outras abas. Acrescentar explicações contextuais para os quatro controles, preservando o fluxo simplificado.
- Depois executar `tests/help_coverage.py` pelo CI e verificar se o job avança para C# static, Worker, mobile e Windows.


## 29/11/2026 — Auditoria e correção do CI #1113 (antes do patch)
- **Pedido do usuário:** preservar os últimos erros de compilação; auditar o histórico GitHub da reconstrução do Cadastro de Letras e as referências FreeShow, OpenLP, ProPresenter, EasyWorship, WorshipTools Presenter, CCLI SongSelect, Letras.mus.br e Holyrics; conferir compatibilidade com o funcionamento atual do Lyravoxen; atualizar a Ajuda e a área Letras do controle remoto quando necessário; preservar as demais áreas funcionais; registrar tudo em Markdown aqui e no GitHub.
- **Evidência confirmada:** CI #1113 (e8c8f5c, run 46220868857) passou o job auxiliar: protocolo de continuidade, mídia offline, Help coverage, verificações C# estáticas, Worker, formulário e Playwright móvel. O job Windows falhou ao compilar MainWindow.Help.cs(222,245) com CS1003, pois falta uma vírgula após o HelpItem “🧪 Testar chave”.
- **Outras falhas em sequência:** #1105/#1106/#1107 pararam em Help coverage, inicialmente por quatro controles sem documentação; #1108 incluiu os textos da Ajuda, mas omitiu a vírgula final do item “🧪 Testar chave”; #1108/#1110 pararam no Playwright por seletor textual ambíguo (“Projetar”) e depois porque o teste tentou mover o primeiro bloco para cima, ação corretamente desabilitada; #1112 falhou no guard de continuidade por falta dos marcadores requeridos.
- **Dano documental identificado:** a atualização do commit 997e354 substituiu o conteúdo de MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md e docs/HISTORICO_CADASTRO_LETRAS.md por pequenos trechos iniciados com a palavra undefined. A íntegra anterior foi recuperada da versão Git no commit 7a958db e será restaurada, preservando a cronologia.
- **Intenção desta etapa:** restaurar integralmente os três documentos de continuidade a partir do commit histórico 7a958db, acrescentar os marcadores exigidos pelo guard e registrar a sequência de CI #1105–#1113. Em seguida, corrigir somente a vírgula em src/Lyravoxen.Desktop/MainWindow.Help.cs; não alterar XAML, handlers, player, Próxima Música, biblioteca offline, Pedidos, Bíblia, projeção ou outras áreas.
- **Arquivos planejados:** MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md (restauração documental); depois, em commit separado, apenas src/Lyravoxen.Desktop/MainWindow.Help.cs.
- **Próxima validação:** repetir workflow completo na branch; exigir job auxiliar e build Windows verdes, revisar diff e registrar os resultados reais. Não declarar entrega final nem merge em main antes desses resultados.

## Resultado desta etapa de continuidade
A versão íntegra dos documentos foi recuperada do commit 7a958db. O patch de código seguinte permanece deliberadamente limitado a uma vírgula em RegisterHelp; a compilação só será considerada corrigida depois de um novo CI Windows verde.


## 29/11/2026 — Registro prévio: relatório de estado funcional da nova aba
- **Objetivo desta documentação:** consolidar em um arquivo curto o que está realmente implementado, o que foi pedido pelo usuário, as melhorias ainda pendentes e os limites verificados no código, para evitar que próximos agentes retomem uma etapa antiga ou confundam propostas com entregas.
- **Arquivo planejado:** docs/STATUS_ATUAL_CADASTRO_LETRAS.md.
- **Escopo:** apenas documentação; referenciar modelos/serviços/handlers já existentes, histórico dos commits #1105–#1117, referências/licenças e áreas protegidas. Nenhum código funcional será alterado nesta etapa.


## 29/11/2026 — Registro prévio: nova reconstrução funcional após rejeição do Estúdio
- **Pedido do usuário:** rejeitou a primeira bancada de três etapas porque continua difícil de operar; ordenou nova remodelagem do zero, com pesquisa de referências/aplicativos e projetos open source, execução e correção de erros; preservar pesquisa já funcional, criar versão remota, atualizar Ajuda, não alterar o que funciona e manter apenas Título + Intérprete na busca. Pediu cópia de segurança antes de mexer.
- **Backup confirmado:** branch backup/pre-cadastro-rebuild-2026-11-29 criada no SHA b0b1d25582753c13bac8ff884c1e50014fe6a7d0.
- **CI-base:** #1118 (run 46222241004) SUCCESS nos jobs auxiliares e Windows. Artefatos: Windows 15294024787; portátil 15294621451; instalador 15293958390.
- **Auditoria do campo extra:** commit cffb6ccfcffa744b4c0f17074d10ec1f3f9b5d38, em 16/11/2026, adicionou Autor/Compositor à área de sincronização. MusicComposerBox também alimenta metadados internos/histórico/exportação. Plano: ocultar o campo da interface, manter seu valor interno e metadados antigos/importados.
- **Pesquisa renovada:** FreeShow Quick Lyrics, ProPresenter Reflow, OpenLP Song Editor/Verse Order, Quelea Song Sequence, Holyrics, EasyWorship, WorshipTools Presenter e SongSelect comparados; fontes e licenças registradas em docs/PLANO_REMODELAGEM_CADASTRO_LETRAS_2026-11-29.md.
- **Intenção antes do código:** substituir somente a composição da ManualSyncTab por uma bancada de uma página com identificação/pesquisa por título+intérprete, texto original, sequência, prévia e controles de projeção simultâneos; recolher ferramentas avançadas sem removê-las; atualizar somente área Letras remota e RegisterHelp; preservar todas as áreas proibidas no AGENTS.md.
- **Arquivos planejados:** MainWindow.xaml, MainWindow.LyricsEditor.cs (somente se necessário para pesquisa/estado), MainWindow.Help.cs, MainWindow.RemoteLive.cs, RemoteControlServer.cs, testes diretamente ligados e documentos.
- **Próxima validação:** build Windows completo, timeline, Help coverage, C# static, Worker, Playwright e artefatos Windows; revisar diff e registrar testes manuais pendentes com Holyrics.



## 29/11/2026 — Segunda reconstrução: bancada única e marcação no Remote
- A UI de três etapas foi rejeitada pelo usuário; a nova `ManualSyncTab` agora é uma bancada única com letra-fonte, sequência, prévia, Auto/Manual e salvar/cancelar no mesmo contexto.
- Campos visíveis na Ao Vivo e no Cadastro: Título e Intérprete. O modelo Composer continua preservado internamente e em importações; controles correspondentes estão ocultos.
- A busca principal usa `SearchLyricsForCurrentTrack_Click` para limpar a query alternativa e chamar o fluxo LRCLIB existente, que combina MusicTrackBox + MusicArtistBox.
- Remote `p-lyrics` recebeu comando `lyricsmark` para marcar a ocorrência selecionada; habilitado apenas quando a música toca e há seleção. A marcação fica em rascunho.
- Ajuda `RegisterHelp` refeita para os controles novos e atalhos. Teste `phone.test.mjs` cobre ação e habilitação/desabilitação de Marcar início.
- Arquivos de código nesta etapa: `MainWindow.xaml`, `MainWindow.LyricsEditor.cs`, `MainWindow.Help.cs`, `MainWindow.Remote.cs`, `MainWindow.RemoteLive.cs`, `Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`.
- Documentos atualizados: pesquisa (inclui Quelea/licença GPLv3 e atalhos), arquitetura, escopo e plano de remodelagem.
- CI da nova versão ainda pendente. Teste real de palco/Holyrics permanece pendente do usuário.



## 29/11/2026 — Correção de continuidade: restauração integral de RETOMADA_ATUAL
- A revisão 354d65f tinha reduzido RETOMADA_ATUAL.md ao resumo compacto, removendo o corpo cronológico de 3.672 linhas.
- A versão anterior íntegra foi recuperada do commit bcd3f7afc351e03385eb7b98bfea367a76f8989e.
- O resumo do topo foi atualizado para a bancada única, e o histórico integral anterior foi mantido após o marcador de protocolo.
- Nenhuma informação histórica foi descartada por intenção; a nova revisão preserva o conteúdo antigo.


## 29/11/2026 — CI #1148 aprovado: bancada única e Remote Letras
## CI #1148 — validação concluída
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46225101430
- Commit validado: 71c9add2e0b60a4ada9ced01d49d760e37332220.
- Jobs cloud-worker-tests e build: SUCCESS.
- Continuidade: SUCCESS; serviço de mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok, 0 falhas; formulário público: 25 ok, 0 falhas; Playwright mobile: 124 ok, 0 falhas.
- Windows: motor nativo Rust, Build WPF, Test cue timeline, ZIP portátil, upload Windows x64, upload portable, criação e upload do instalador: SUCCESS.
- Artefatos: Windows x64 15296001299 (86,692,378 bytes); portable 15296225365 (86,686,360 bytes); installer 15295762465 (61,828,824 bytes).
- O primeiro Playwright da rodada #1147 teve uma única falha por manter uma expectativa antiga de exibir Autor/Compositor no telefone. A asserção foi corrigida para exigir somente intérprete e a reexecução #1148 passou com 124/124.
- Corrigida no commit 71c9add a expectativa antiga do teste móvel que ainda exigia exibir Autor/Compositor; a interface remota passou a validar somente intérprete. O Playwright final passou 124/124.
- Revisão de escopo: alterações de código limitadas ao Cadastro de Letras, metadados ocultos de Ao Vivo, área p-lyrics/dispatcher, Ajuda e teste mobile. Áreas protegidas não foram alteradas.
- Teste manual real com projetor/Holyrics permanece pendente do usuário em 30/11/2026.


## 29/11/2026 — Terceira rodada: tornar blocos visíveis e operação imediata
- **Pedido do usuário:** na captura real da bancada única, a lista de blocos para selecionar não aparece; as setas esquerda/direita e o mouse não permitem percorrer a sequência de modo confiável; o espaço da prévia está excessivamente horizontal e pequeno; deseja prévia mais próxima de um quadrado e controles laterais. Pediu execução completa, Ajuda atualizada, equivalente remoto quando pertinente e proteção de todas as áreas funcionais.
- **Evidência da captura:** a letra está preenchida e a prévia mostra texto, mas o espaço esperado para os cartões não está visível. O expansor Mais controles de sincronização está aberto e ocupa grande parte da área útil. O problema não deve ser atribuído à ausência de texto-fonte.
- **Auditoria de código:** `InitializeLyricsEditor()` define `LyricsLineCardsList.ItemsSource` para a coleção observável `_lyricsEditorCards`; `BuildLyricsCards_Click` popula a coleção e atualiza o índice selecionado. O `ListBox` está em uma linha `1.2*`, enquanto a prévia e o painel de controles são linhas Auto; expandir controles consome a altura e pode comprimir a lista. O `GroupStyle` adiciona uma camada de agrupamento à lista.
- **Navegação existente:** `LyricsLineCardsList_KeyDown` já trata setas, Enter e Espaço, mas somente quando o `ListBox` tem foco. Os handlers de mouse não devolvem explicitamente o foco ao `ListBox`; depois de editar o texto ou clicar em controles, as setas deixam de navegar.
- **Backup criado antes desta rodada:** `backup/pre-block-navigation-preview-2026-11-29`, SHA `cef9e90ab9739a465afbf421d334a28d599c02dc`.
- **Direção proposta para implementação:** três zonas no mesmo painel: texto-fonte, lista de cartões permanentemente visível e prévia em proporção 4:3/quase quadrada com Anterior/Próximo em coluna lateral. Remover agrupamento visual do `ListBox` e exibir seção/ocorrência dentro do cartão. Limitar a altura e tornar rolável o painel avançado para que nunca esconda os cartões.
- **Teclado/mouse:** ao clicar num cartão, selecionar e devolver foco à lista; setas esquerda/direita e cima/baixo devem navegar; em modo Manual, a seleção projeta sem comandar o transporte. Enter projeta o cartão selecionado; Espaço marca o início quando aplicável; Ctrl+S salva o rascunho rapidamente fora dos campos de texto. Não interceptar setas enquanto o usuário digita na letra ou ajusta controles.
- **Remote:** manter a lista de blocos, estado selecionado, anterior/próximo, marcação e salvar/descartar; acrescentar somente indicação clara de posição/total se a nova experiência desktop exigir.
- **Arquivos planejados:** `MainWindow.xaml` somente em `ManualSyncTab`; `MainWindow.LyricsEditor.cs`; `MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente se necessário para estado da área Letras; `MainWindow.Help.cs` somente `RegisterHelp`; `tests/Lyravoxen.TimelineTests/Program.cs` e/ou `tests/js/phone.test.mjs`; `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, histórico, plano e status.
- **Proteção de escopo:** não alterar player/transporte, Próxima Música, biblioteca offline, Pedidos, Bíblia, temas, navegação geral, projeção/integração Holyrics compartilhada ou outras abas. Nenhum merge em `main`.
- **Status inicial:** backup pronto; auditoria da tela/código concluída; implementação ainda não começou. CI anterior #1148 e #1153 aprovados para a rodada anterior; esta rodada exigirá CI próprio.


## Complemento do pedido — controle remoto com pesquisa LRCLIB e operação do bloco (29/11/2026)
- O usuário pediu que a mesma entrega de visibilidade/navegação dos cartões também inclua no controle remoto pesquisa online gratuita de letras, usando campos Título + Intérprete, prévia de resultados e importação da versão escolhida para o rascunho.
- No telefone, precisa ser possível selecionar um cartão (a seleção projeta no telão), marcar o início do cartão selecionado enquanto a música está tocando e salvar/descartar o rascunho. A operação deve ser clara: pesquisar → escolher versão → importar → cartão selecionado/projetado → marcar início → salvar.
- A pesquisa remota reutiliza LRCLIB (`/api/search`) já usado pela bancada desktop; não exige API paga nem uma chave externa. A lista temporária de resultados fica no computador que hospeda o Lyravoxen; o telefone envia apenas índice da versão escolhida e modo de importação.
- Arquivos previstos para completar esta parte: `MainWindow.LyricsEditor.cs` (reutilizar catálogo/estagiar resultado), `MainWindow.Remote.cs` (comandos assíncronos restritos à área Letras), `MainWindow.RemoteLive.cs` se necessário (estado/seleção), `Services/RemoteControlServer.cs` (UI mobile), `tests/js/phone.test.mjs`, `MainWindow.Help.cs` (RegisterHelp) e documentos de continuidade.
- Não criar endpoint/fluxo de busca dentro da área Próxima Música; não tocar em player/transportes. Selecionar/projetar e marcar são comandos da área `p-lyrics` do controle.
- Estado ao registrar: busca desktop LRCLIB já funciona; Remote já tinha lista, seleção/projeção, marcação, salvar/descartar. Falta adicionar busca e importação LRCLIB pelo celular e cobrir ponta a ponta nos testes.

## CI #1183 — conclusão final da terceira rodada (29/11/2026)
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46266596045
- Commit validado: `949fd92d4882a90d45f34f8bb3e53e4865d93754` na branch `feature/lyrics-structure-fast-sync`.
- Ambos os jobs `cloud-worker-tests` e `build`: SUCCESS.
- Continuidade: SUCCESS; mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok/0 falhas; formulário: 25 ok/0 falhas; Playwright mobile: 132 ok/0 falhas.
- Windows: Restore, toolchain Rust, motor nativo, Build WPF, timeline, pacote portátil, Windows x64, instalador e uploads: SUCCESS.
- Artefatos: Windows x64 `15311903148` (86,701,857 bytes); portable `15312037926` (86,696,077 bytes); installer `15311883375` (61,834,501 bytes).
- CI intermediário #1178 encontrou ausência de `LyricsEditorStatus` no XAML novo e ambiguidade do tipo `ComboBox`; ambos foram corrigidos e a execução #1180 passou no build WPF/timeline/pacotes. Em #1183 a versão final com preservação de metadados e busca por Enter repetiu tudo com sucesso.
- Diff contra o backup `backup/pre-block-navigation-preview-2026-11-29` (`cef9e90ab9739a465afbf421d334a28d599c02dc`): 11 arquivos alterados, todos do Cadastro de Letras, Remote Letras, Ajuda, testes e continuidade; nenhum arquivo/área protegida foi alterado.
- A branch `feature/lyrics-structure-fast-sync` não foi mesclada em `main`.
- **Pendente exclusivamente teste manual do usuário:** abrir a versão no computador de uso, carregar uma faixa real, verificar cartões, mouse/setas, prévia, Ctrl+S, pesquisa remota, importação, marcação e projeção no telão/Holyrics. CI não substitui esse teste físico.

## Terceira rodada — o que foi aplicado no desktop e no Remote
- XAML da `ManualSyncTab` refeito em três zonas, com lista de cartões permanente e prévia lateral quase quadrada.
- `InitializeLyricsEditor` removeu agrupamento visual que ocultava cartões; `BuildLyricsCards_Click` agora constrói ordem de fallback para seções analisadas sem ordem persistida.
- Foco e navegação: mouse restaura foco na lista; setas navegam; Enter projeta; Espaço marca; Ctrl+S salva sem capturar setas de campos/slider.
- Remote `p-lyrics`: pesquisa LRCLIB usando título/intérprete, render de resultados/prévia, importar texto ou tempos; selecionar cartão projeta; marcar início só quando música toca; salvar/descartar; contador de posição. Enter em qualquer campo de pesquisa envia a consulta.
- Metadados: importação do telefone respeita título/intérprete digitados e só usa intérprete do LRCLIB quando o campo foi deixado em branco.
- Ajuda e Playwright mobile atualizados; 132 verificações remotas passaram.
- Arquivos de código alterados: `MainWindow.xaml`, `MainWindow.LyricsEditor.cs`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs`. Nenhuma área protegida alterada.
- Backup: `backup/pre-block-navigation-preview-2026-11-29`.
- Pendente: usuário testar em hardware/projetor real, inclusive Holyrics; não afirmar esse teste como concluído.


## 29/11/2026 — Quarta rodada: cartões não aparecem após colar a letra
- **Novo pedido do usuário:** rejeitou de novo a tela porque, mesmo com a letra-fonte carregada, o painel central está completamente vazio; o cabeçalho da letra tem botão parcialmente espremido/oculto; o usuário quer solução funcional baseada nos aplicativos de referência, cópia de segurança no GitHub, Ajuda e controle atualizados, sem tocar no que funciona.
- **Captura real anexada:** `image(20261129-192446).png`. Mostra quatro blocos de texto separados por linhas em branco; painel '2. BLOCOS PARA SELECIONAR' vazio, prévia 'Aguardando uma frase sincronizada...' e ação 'Montar blocos' parcialmente comprimida no cabeçalho da primeira coluna.
- **Diagnóstico confirmado por leitura do código:** `ManualLyricsBox_TextChanged` apenas chama `SetLyricsEditorDirty`; não solicita a montagem da sequência. `BuildLyricsCards_Click` só é executado no clique de 'Montar blocos', no carregamento da música ou quando o Remote chama `EnsureRemoteLyricsCards`. Logo, colar/digitar na caixa pode deixar a lista vazia indefinidamente até o operador encontrar e conseguir acionar o botão.
- **Defeito visual confirmado no XAML:** o cabeçalho da letra usa `DockPanel` com `LastChildFill=True` (padrão); o último `StackPanel` com ações é preenchido pelo DockPanel em vez de manter largura natural. Na captura o botão de montagem está comprimido/encoberto. A ação manual não é clara nem confiável.
- **Parser atual conferido:** `LyricsStructureAnalyzer.Analyze` separa por linhas em branco e cabeçalhos [Verso]/[Refrão]/[Ponte], constrói Sections e ExecutionOrder. O exemplo da captura tem estrofes com linhas em branco; não exige uma nova sintaxe nem substituição do parser.
- **Backup antes da nova rodada:** branch `backup/cadastro-letras-empty-cards-2026-11-29`, criada do HEAD `f394996454a5ba7f37cb632e67a581e0fde22667`. Esta branch preserva exatamente a versão que gerou a captura.
- **Plano de correção:** (1) acrescentar um builder puro/testável de cartões a partir de LyricsStructureAnalysis, preservando ordem/ocorrências/linhas por slide e garantindo fallback para seções sem ordem salva/inválida; (2) gerar/atualizar cartões automaticamente após colar/digitar e pequena pausa (debounce), sem depender de encontrar botão; (3) manter botão manual 'Montar/atualizar blocos' sempre visível em Grid, não DockPanel LastChildFill; (4) exibir empty-state com instrução e botão de recuperação, nunca painel central sem explicação; (5) sincronizar contador/prévia/seleção; (6) atualizar Help e teste mobile para refletir geração automática e possibilidade de regenerar a partir do telefone.
- **Referências técnicas a aplicar:** FreeShow Quick Lyrics (colagem única, grupos e linhas em branco), Quelea (lista de seções e sequência separadas, setas/atalhos), OpenLP (blocos de verso/coro distintos de ordem) e EasyWorship/ProPresenter (edição e quebra manual de slides com ação explícita). Não copiar código de terceiros.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/MainWindow.xaml` (somente ManualSyncTab); `MainWindow.LyricsEditor.cs`; novo `Models/LyricsCardSequenceBuilder.cs`; `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`; `tests/Lyravoxen.TimelineTests/Program.cs`; `MainWindow.Remote.cs`/`MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente na área `p-lyrics` se precisar do comando de regenerar; `MainWindow.Help.cs` somente RegisterHelp; documentos de continuidade e novo relatório MD.
- **Proteção de escopo:** não alterar Próxima Música, player geral, biblioteca offline, Pedidos, Bíblia, temas, navegação global, projeção compartilhada ou integração Holyrics compartilhada. Não fazer merge em `main`.
- **Critério de aceite:** usando o texto exato da captura, pausar após colar deve gerar cartões visíveis sem clicar; cartões têm conteúdo/ocorrências corretas; o cabeçalho não corta os botões; o empty-state explica como recuperar; mouse/setas/Enter/Espaço continuam; celular consegue ver/gerar/selecionar/projetar/marcar/salvar; Ajuda cobre rótulos; build/tests/Help/Playwright e artefatos verdes.


## 29/11/2026 — Quarta rodada encerrada: cartões automáticos e CI #1206
- **Pedido preservado:** a captura do usuário mostrava letra-fonte completa, lista vazia e botão de montar comprimido. Solicitou reconstrução funcional, cópia de segurança, Ajuda e Remote atualizados, sem tocar nas áreas em funcionamento.
- **Cópia de segurança antes do código:** `backup/cadastro-letras-empty-cards-2026-11-29`, SHA `f394996454a5ba7f37cb632e67a581e0fde22667`.
- **Causa comprovada:** `ManualLyricsBox_TextChanged` só marcava o rascunho como alterado; não chamava a geração de cartões. O método `BuildLyricsCards_Click` só era chamado por botão, carregamento de cadastro ou solicitação lazy no Remote. O cabeçalho usava `DockPanel LastChildFill=True`, que comprimia as ações.
- **Implementação:** novo `LyricsCardSequenceBuilder` puro/testável converte análise em cartões, mantém ocorrência separada de texto-fonte e recupera seções ausentes em ordem salva parcial/desatualizada/índices inválidos.
- **Geração automática:** após colar/editar, DispatcherTimer com debounce de 650 ms constrói os cartões; ao limpar texto, reseta lista/preview/estado vazio.
- **Ação manual corrigida:** o cabeçalho passou de DockPanel para Grid + WrapPanel; botão visível `↻ Atualizar blocos` tem largura natural. Lista vazia mostra instrução e botão `Gerar cartões agora`, em vez de painel preto sem explicação.
- **Proteção ao salvar:** se o texto atual não for igual ao texto-fonte da última montagem, `Salvar cadastro` força a reconstrução antes de gravar. Não salva uma nova letra com os cartões antigos.
- **Remote Letras:** botão `↻ Gerar/atualizar cartões` envia `lyricsbuild` ao computador, com bloqueio quando não há texto-fonte. Seleção/projeção, marcação durante reprodução e salvar/descartar permanecem; Playwright cobre regeneração pelo telefone.
- **Ajuda:** novos rótulos dos botões locais e remotos adicionados em RegisterHelp; Help coverage passou.
- **Teste real da captura:** texto da captura foi convertido por teste em 4 blocos-fonte, 4 ocorrências e 5 cartões com no máximo 3 linhas; validou texto do primeiro cartão, inexistência de cartões vazios, recuperação de ordem salva parcial e índices inválidos.
- **CI:** #1206, run https://github.com/jabesguitar/Lyravoxen/actions/runs/46302040247; commit `5915d55a5ae769513df391da156611c8605ae8e3`; jobs `cloud-worker-tests` e `build`: SUCCESS.
- **Resultados auxiliares:** Help coverage OK; C# static OK; offline OK; Worker 54/54; formulário 25/25; Playwright mobile 134/134.
- **Windows:** Restore, motor nativo, Build WPF, timeline, ZIP portable, upload Windows x64, upload portable, geração e upload do instalador: SUCCESS.
- **Artefatos:** instalador `15326806218` (61,835,461 bytes); Windows x64 `15326795506` (86,706,684 bytes); portable `15325774464` (86,700,288 bytes).
- **Diff contra o backup:** 16 arquivos, todos em Cadastro de Letras, builder de cartões, área `p-lyrics`, Ajuda, testes e documentação. `MainWindow.Remote.cs` recebeu apenas a rota `lyricsbuild`; nenhum comando de outra aba foi alterado. Próxima Música, player geral, Offline, Pedidos, Bíblia, temas e projeção compartilhada não aparecem no diff.
- **Não foi feito merge em `main`.**
- **Limite honesto:** build, parser/builder e controles passaram nos testes automatizados; não houve execução visual do WPF no computador do usuário nem teste real de projetor/Holyrics nesta sessão. Essa conferência física permanece pendente.


## 29/11/2026 — Controle remoto: pesquisa externa e colagem direta para gerar cartões (pré-implementação)
- **Pedido do usuário:** no Controle, pesquisar letras em fontes externas, copiar/colar o texto em um espaço da área Letras e gerar blocos para projetar na TV.
- **Auditoria do estado anterior:** `p-lyrics` já tinha LRCLIB `lyricssearch`/`lyricsuse`. O botão genérico de colagem do Controle usava `openPaste('now')` e enviava `lyricsnow`, fluxo legado de Ao Vivo; não apresentava uma ação inequívoca para entregar o texto ao rascunho do Estúdio estrutural.
- **Reuso identificado:** `StageLyricsCatalogResult` no desktop já preserva o modelo, grava texto no rascunho, analisa a estrutura, chama `BuildLyricsCards_Click` e atualiza cartões/prévia. A implementação deve reutilizar esse caminho, não criar parser paralelo.
- **Backup anterior ao código:** `backup/remote-lyrics-paste-2026-11-29`, base `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`.
- **Plano:** manter LRCLIB; abrir pesquisa externa no navegador móvel com título/intérprete; disponibilizar textarea em `p-lyrics`; enviar via novo comando `lyricspaste`; importar no rascunho, gerar cartões e exigir conferência + **Salvar cadastro**. Preservar dados não salvos e não efetuar scraping.
- **Arquivos previstos:** `MainWindow.Remote.cs`, `MainWindow.LyricsEditor.cs`, `Services/RemoteControlServer.cs`, `MainWindow.Help.cs`, `tests/js/phone.test.mjs` e documento específico do fluxo.
- **Estado deste registro:** pedido e plano registrados; nenhuma alteração de código realizada ainda. CI #1213 estava verde na base; a nova alteração exige CI próprio.


## 29/11/2026 — Pesquisa externa e colagem remota integradas à geração automática de blocos (IMPLEMENTADO)
- **Solicitação do usuário:** disponibilizar no Controle uma forma de pesquisar letra externamente, copiar/colar em um campo da aba Letras e gerar blocos para projeção na TV, sem montar cartão por cartão.
- **Implementação:** commit [`9e6062b`](https://github.com/jabesguitar/Lyravoxen/commit/9e6062b4c0a76a45fb0c1836f12340cc45a893e1) na branch `feature/lyrics-structure-fast-sync`.
- **Pesquisa externa:** botão na aba Letras abre uma pesquisa no navegador móvel usando Título + Intérprete + “letra”. A cópia é feita manualmente pelo operador; não há scraping/extração automática.
- **Colagem dedicada:** novo campo de texto na aba Letras, com validação entre 20 e 20.000 caracteres, ação para limpar e botão “Gerar blocos no editor”.
- **Integração:** novo comando remoto `lyricspaste` encaminha o texto à janela principal; reaproveita `StageLyricsCatalogResult`, `LyricsStructureAnalyzer` e `BuildLyricsCards_Click` do Estúdio existente. O conteúdo é preparado como rascunho e abre a bancada de letras no computador.
- **Proteção:** rejeita operação sem música carregada, recusa substituição com alterações não salvas, mantém o fluxo LRCLIB e a colagem legada da aba Ao Vivo, não salva na biblioteca automaticamente.
- **Ajuda e testes:** Ajuda atualizada; Playwright móvel cobre pesquisa externa, texto curto recusado, preservação das quebras de linha, geração e habilitação do salvamento após conferência.
- **Arquivos alterados pelo commit de código:** `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs`, `src/Lyravoxen.Desktop/MainWindow.Remote.cs`, `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs`, `src/Lyravoxen.Desktop/MainWindow.Help.cs`, `tests/js/phone.test.mjs`.
- **CI:** [workflow #46307559756](https://github.com/jabesguitar/Lyravoxen/actions/runs/46307559756) — conclusão SUCCESS; jobs `cloud-worker-tests` e `build`: SUCCESS.
- **Resultados:** controle móvel 140/140; Worker 54/54; formulário de pedidos 25/25; offline, Help coverage e C# static: SUCCESS; build WPF, motor Rust nativo, timeline, ZIP portátil, pacote Windows x64 e instalador: SUCCESS.
- **Artefatos publicados:** `Lyravoxen-Windows-x64` (ID `15329001716`, 86.7 MB); `Lyravoxen-Windows-x64-portable` (ID `15329085611`, 86.7 MB); `Lyravoxen-Installer-Windows-x64` (ID `15328602315`, 61.8 MB).
- **Backup pré-código:** `backup/remote-lyrics-paste-2026-11-29`, apontando para `4aafc4f8ae2ccf95f17dde17e8b40872b0741105`.
- **Fora do que foi validado:** ainda não ocorreu teste físico do Controle no celular real nem conferência do telão/Holyrics na máquina do usuário. O teste de CI não substitui essa validação prática.
- **Próxima ação:** instalar/abrir o build recém-publicado, conectar o celular ao Controle, selecionar uma música, pesquisar externamente, colar, gerar cartões, revisar, salvar e testar a projeção real. Não fazer merge em `main` sem autorização expressa.



## 29/11/2026 — Nova experiência do Cadastro de Letras + operação ao vivo sem modal + Central Bíblica (pré-implementação)
- **Usuário rejeitou novamente** o layout da bancada anterior e forneceu imagens de FreeShow (grade de slides com painel lateral), Holyrics (placas de livro/capítulo/versículo) e os dois erros do Lyravoxen.
- **Requisitos:** cards grandes; sidebar edit/search/transições; clique/seleção projeta; sair da projeção; atalhos; espelho mobile na aba Letras.
- **Regra de palco:** rascunho do editor não bloqueia Tocar próxima nem troca de vídeo; drafts separados por vídeo e preservados sem persistir/descarte automático. Cue sincronizada na biblioteca/arquivo permanente deve carregar e acompanhar a música.
- **Bíblia:** remover placeholder, exibir texto real em prévia local com tradução claramente identificada (não declarar que é idêntica à ARC do Holyrics); modernizar busca por prefixo e chips.
- **Causas encontradas:** guard de alterações pendentes em LoadVideoAsync executa antes do lookup de cues; UpdateBiblePreview escreve placeholder para source Holyrics; modo Holyrics carrega apenas números; busca por prefixo já existe parcialmente.
- **Pesquisa:** FreeShow Quick Lyrics/slide grid, ProPresenter Reflow, WorshipTools Presenter, EasyWorship editor/shortcuts, OpenLP ordem de versos, Holyrics Bible, CCLI SongSelect e Letras.mus.br; sem copiar código ou conteúdo protegido. Relatório específico inclui fontes.
- **Backup:** backup/rebuild-studio-bible-live-2026-11-29, base 161abad44a5aeb82a63d15f5bcd99f7b15ce0d78.
- **Estado:** registro pré-código e pesquisa concluídos; implementar após este commit documental.


## 30/11/2026 — Nova etapa: letras dentro de Pedidos (registro pré-código)
- **Pedido do usuário:** para pedidos sem letra sincronizada, criar prévia e busca de letra dentro da janela Pedidos; permitir escolher versão correta e vincular ao vídeo do pedido; se só houver texto, oferecer sincronização simples sem passar pelo cadastro complexo. Não sair de Pedidos, não alterar a lista de músicas, não sobrescrever sincronização existente, não interromper a música atual. Atualizar Ajuda; Controle móvel somente se necessário.
- **Auditoria:** os cartões já mostram estado resumido por RequestLyricsLine, mas não permitem procurar/selecionar candidatos. SearchByNamesAsync escolhe um único melhor resultado; PermanentLyricsArchive já guarda letra independente por youtube:videoId, e LoadVideoAsync recupera esse arquivo sem inserir a música na Biblioteca. TapSyncPlanner já distribui linhas entre marcações por estrofe.
- **Pesquisa externa:** LRCLIB API (busca pública sem chave; User-Agent/rate limit); LRCGET (cliente LRCLIB, MIT); LRC Editor (MIT, marcação por tecla); LRC Tap (MIT, marcação e desfazer); ELYSY (MIT, Demucs/WhisperX/modelos locais, não adequado como dependência leve nesta etapa). Links, achados e limites no relatório docs/PEDIDOS_LETRAS_PREVIA_E_SINCRONIZACAO_2026-11-30.md.
- **Arquitetura proposta:** múltiplos candidatos LRCLIB com escolha humana; associar ao arquivo permanente pelo ID exato, sem alterar _library, _history, pedidos JSON ou fila. Para resultados texto-only, uma marcação por estrofe com o vídeo exato carregado e usando apenas o tempo já observado pelo player; sem controlar áudio.
- **Backup:** backup/request-lyrics-workspace-2026-11-30, base 03c3eac551847f466fcaed6021dea03619dbcc11 (CI #1225 aprovado).
- **Arquivos planejados:** LyricsPreviewService.cs, MainWindow.Requests.cs, MainWindow.NextLyrics.cs (status/resumo), MainWindow.Help.cs, tests/Lyravoxen.TimelineTests/Program.cs e documentos.
- **Proteção:** player/áudio/volume/roteamento, NextMusicTab, Bíblia, Estúdio, Biblioteca/lista, histórico, Worker/formulário, modelo JSON de pedido, Remote mobile e integração compartilhada Holyrics permanecem fora do escopo. A ação Preparar próxima atual continua intacta.
- **Estado:** pesquisa, auditoria, backup e registro pré-código concluídos; código ainda não alterado. Próxima ação: implementar o painel independente no cartão Pedidos e os testes.


## 30/11/2026 — Implementação concluída: prévia e sincronização de letras dentro de Pedidos
- **Estado:** implementado e validado por CI completo. Código final: [5ef1292](https://github.com/jabesguitar/Lyravoxen/commit/5ef1292436fe723408b5f3e50754f20610db851f). CI #1237: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46336568751), ambos os jobs verdes.
- **Painel por pedido:** cada cartão tem Expander “Buscar ou preparar letra”, título/intérprete editáveis, busca LRCLIB, lista de candidatos com prévia e identificação separada de SINCRONIZADA ou SOMENTE TEXTO, além de colagem manual.
- **Associação sincronizada:** salva letra e cues no arquivo permanente usando o ID exato do YouTube. Não insere faixa em _library, não grava _history, não altera SongRequestStore/pedidos.json/fila nem remove pedido. O resumo RequestLyricsLine/Precheck reconhece biblioteca e arquivo permanente.
- **Proteção de versão:** candidatos sem correspondência clara do intérprete pedem confirmação; uma sincronização já existente na Biblioteca ou no arquivo permanente não é substituída pelas ações novas. Texto existente só é substituído com confirmação.
- **Texto-only:** pode ser salvo sem tempos; o cartão restaura essa etapa ao reabrir. Preparar como próxima é ação independente que mantém o pedido e não troca uma próxima diferente já preparada. A marcação é habilitada somente quando o mesmo VideoId está tocando; marca início de cada estrofe, desfaz a última e conclui via TapSyncPlanner. Tempos intermediários são estimados e sinalizados para revisão. Ao concluir, cues são persistidas no arquivo permanente e copiadas para a timeline em memória da faixa atual; a projeção volta ao modo automático.
- **Catálogo responsável:** busca serializada com _lyricsGate, User-Agent do projeto, até 4 consultas/20 resultados, 750 ms entre consultas e uma tentativa limitada que respeita Retry-After para resposta 429. Nenhum scraping ou código externo foi copiado.
- **Ajuda:** LiveHelp/Pedidos explica o novo painel e os estados. Controle remoto/mobile permaneceu intocado porque este recurso pertence à janela desktop Pedidos.
- **Testes CI #1237:** offline media SUCCESS; Help coverage SUCCESS; C# static SUCCESS; Worker 54/54; formulário de pedidos SUCCESS; Playwright mobile 143/143; native engine SUCCESS; WPF Build SUCCESS; cue timeline SUCCESS; ZIP portátil, Windows x64 e instalador publicados. Nenhum job falhou.
- **Artefatos publicados:** Windows x64 (15341135100), ZIP portátil (15340756328), instalador (15340711334). Disponíveis em Actions > Artifacts no link do CI.
- **Diff revisado:** 11 arquivos, somente documentos, MainWindow.Requests.cs, MainWindow.NextLyrics.cs, LyricsPreviewService.cs, MainWindow.Help.cs e testes. MainWindow.xaml, Biblioteca/lista principal, histórico, modelo SongRequest/pedidos.json, Worker/formulário, player/serviço de áudio/roteamento, NextMusicTab, Bíblia, Estúdio, RemoteControlServer/mobile e integração compartilhada Holyrics ficaram fora do diff.
- **Limitações e pendências manuais:** o CI usa resultados sintéticos e não prova a disponibilidade real do LRCLIB na rede do operador. Confirmar no PC uma busca, uma associação LRC, um texto-only com marcações e a reprodução/projeção do vídeo correto; revisar os tempos aproximados. Links não-YouTube não têm ID exato para esta associação. Não foi realizado teste físico do projetor/Holyrics nesta sessão.

## NOVO INCIDENTE — erro ao iniciar o pacote portátil Windows #1255 (30/11/2026)

### Relato do usuário / evidência
- **Relato do usuário:** baixou o pacote portátil de Windows, extraiu/abriu e, ao executar, aparece uma janela de aviso do Lyravoxen.
- **Captura recebida:** 30/11/2026, aproximadamente 23:46 (relógio do Windows na imagem). A mensagem visível é: `Ocorreu um erro inesperado, mas o programa continua aberto. Exception has been thrown by the target of an invocation.` O aviso orienta usar 📋 Relatório. Ao fundo aparece a tela compacta de inicialização/splash, não a interface principal claramente carregada.
- **Fato confirmado:** essa frase é apenas a mensagem externa de uma `TargetInvocationException`; não revela a causa original. O `App.xaml.cs` registra `args.Exception` completo em `AppLog.Error("Erro inesperado", args.Exception)`. `Exception.ToString()` preserva InnerException e stack trace no arquivo de log.
- **Local do log no PC:** `%LOCALAPPDATA%\Lyravoxen\logs\lyravoxen-20261130.log` (ou o arquivo de data mais recente). A pasta é criada pelo AppLog quando o aplicativo inicia. O botão 📋 Relatório só fica acessível se a janela principal tiver aberto; se continuar apenas no splash, buscar o arquivo pelo caminho acima usando Win+R/Explorador.
- **Inspeção do artefato #1255:** o arquivo baixado do artifact ID `15341912223` foi aberto e a ZIP interna `Lyravoxen-Windows-x64-portable.zip` foi inspecionada. Foram confirmados `Lyravoxen.exe`, `Lyravoxen.dll`, `Lyravoxen.deps.json`, `Lyravoxen.runtimeconfig.json`, assemblies .NET/WPF, assemblies .NET WebView2, `WebView2Loader.dll` e `lyravoxen_adblock.dll`. Isso confirma que os arquivos principais estão presentes no pacote; não confirma a disponibilidade do WebView2 Runtime compartilhado do Windows nem a causa da exceção.
- **Workflow base:** [Windows build #1255 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46340662456), commit de código `444baad3c1bea6d884239fc42705b0efb01174ad`. A aprovação automatizada não detecta dependências ou dados específicos do PC do usuário.
- **Backup criado antes de investigar:** branch `backup/portable-startup-failure-2026-11-30-444baad`, baseada exatamente no commit `444baad`. Backup anterior `backup/pre-live-bible-studio-2026-11-29-479d5b0` permanece intacto.
 
### Diagnóstico técnico preservado (sem hipótese tratada como causa)
- O handler de exceção global está em `src/Lyravoxen.Desktop/App.xaml.cs`, linhas 95–102; grava a exceção completa e mostra somente `args.Exception.Message`.
- O relatório usa `AppLog.BuildReport()`, que lê os dois logs mais recentes, até 300 linhas, e adiciona diagnóstico de reprodução.
- A criação da janela começa pelo `StartupUri="MainWindow.xaml"`. O construtor `MainWindow()` chama `InitializeComponent()`, inicializa componentes e lê as configurações/biblioteca local antes da interface abrir. A falha pode estar na construção XAML, em inicializador, em arquivo de dados/configuração do PC ou numa dependência; só o InnerException/stack trace identifica.
- O WebView2 foi identificado como dependência instalada no PC: o ZIP contém os assemblies de integração e o loader, mas não empacota o runtime Evergreen compartilhado do Windows. É uma possibilidade a verificar no relatório, não causa confirmada.
- Não há evidência suficiente para culpar o redesign do Estúdio/Bíblia, as cues, o motor nativo, nem o WebView2. Não fazer correção aleatória.

### Próxima ação obrigatória antes de alterar código
1. Obter o log `%LOCALAPPDATA%\Lyravoxen\logs\lyravoxen-20261130.log` do computador afetado, de preferência anexado como arquivo ou colado integralmente. Se a interface abrir depois de clicar OK, usar 📋 Relatório e colar Ctrl+V; caso contrário, abrir a pasta acima, abrir o log mais recente no Bloco de Notas e copiar as últimas linhas, incluindo a entrada `Erro inesperado`.
2. Identificar a InnerException, stack trace e primeiro frame do Lyravoxen. Separar erro de inicialização de ambiente do Windows, dados antigos em AppData ou regressão de código.
3. Reproduzir e criar correção mínima na branch de trabalho, mantendo as duas branches de backup. Acrescentar teste/diagnóstico que valide o cenário.
4. Rodar CI completo e gerar novo pacote portátil/instalador; só então pedir novo teste físico.

### Estado desta investigação
- [x] Captura examinada e mensagem exata identificada.
- [x] Código do handler global e local de gravação do log confirmados.
- [x] ZIP portátil #1255 inspecionado: executável e dependências distribuídas estão presentes.
- [x] Backup `backup/portable-startup-failure-2026-11-30-444baad` criado.
- [ ] Receber log de erro/InnerException do PC.
- [ ] Confirmar se a interface principal abre após fechar o aviso e se WebView2 Runtime está instalado.
- [ ] Corrigir causa real, testar e gerar pacote corrigido.
- **Nenhum código do aplicativo foi alterado nesta investigação até receber a evidência do log.**

---

## ADENDO — causa exata e correção do bloqueio no portable (30/11/2026)

### Evidência enviada pelo usuário
- Arquivo de diagnóstico recebido: `lyravoxen-20261130.log`.
- O log registra repetidamente `System.Reflection.TargetInvocationException` com `System.NullReferenceException` interna.
- Primeiro frame da aplicação: `Lyravoxen.MainWindow.LyricsProjectionMode_Checked(...)` em `MainWindow.LyricsEditor.cs:578`.
- A cadeia mostra que isso acontece durante `MainWindow.InitializeComponent()`, enquanto o WPF carrega `MainWindow.xaml`, antes do construtor avançar para a inicialização do editor.
- Acesso que causou a exceção: `ManualLyricsBox.Text` dentro de `LyricsProjectionMode_Checked`.
- Causa confirmada: `AutoLyricsProjectionToggle` tinha `IsChecked="True"` declarado diretamente no XAML. A mudança da propriedade dispara o evento `Checked` ainda durante a construção da árvore XAML, antes do elemento `ManualLyricsBox` (declarado mais abaixo) existir. Não é falha do WebView2 Runtime nem falta de DLL no ZIP.
- Arquivo do usuário foi anexado à conversa como log de diagnóstico (30/11/2026).

### Correção aplicada na branch
- Commit `78320b78d2307d74f3bc3aed8a4fea15a9b99dec` em `MainWindow.LyricsEditor.cs`: campo `_lyricsProjectionUiReady`; só fica `true` no fim de `InitializeLyricsEditor()`, após `InitializeComponent()` ter construído os controles; eventos `LyricsProjectionMode_Checked` e `LyricsProjectionMode_Unchecked` agora retornam enquanto a UI não estiver pronta ou durante a sincronização programática do toggle.
- Commit `082122cf307309e5fa00c33175b12f5cddfe1ca5` em `MainWindow.xaml`: removido `IsChecked="True"` do `AutoLyricsProjectionToggle`. O valor inicial automático passa a ser aplicado por `SyncLyricsProjectionModeControl()` depois que os elementos existem, protegido por `_updatingLyricsProjectionToggle`.
- Commit `cb8c923019ceb23598ca342697b698d5f0c57036` em `tests/csharp_lint.py`: regressão estática verifica declaração/atribuição de pronto, guard nos dois eventos, ausência de `IsChecked="True"` e ordem `InitializeComponent()` antes de `InitializeLyricsEditor()`.
- O C# static check passou no workflow #1266; protocolo de continuidade, testes offline, Help coverage, Worker, formulário de Pedidos e controle remoto também passaram.
- CI #1266: [Windows build](https://github.com/jabesguitar/Lyravoxen/actions/runs/46346820364), commit `cb8c923`. O job Linux terminou SUCCESS e o job Windows começou; a última leitura vista estava em `Build native adblock engine` (em andamento), ainda antes de `dotnet publish`, testes de timeline e empacotamento.
- **Não há novo portátil corrigido disponível ainda.** O ZIP anterior #1255 é o que falha e não deve ser reutilizado.
- Backups continuam preservados: `backup/portable-startup-failure-2026-11-30-444baad` (base #1255) e `backup/pre-live-bible-studio-2026-11-29-479d5b0`.

### Próximo passo
- Concluir o build Windows do commit corrigido; se falhar, corrigir o erro do CI antes de liberar.
- Após sucesso completo, conferir os artefatos #1266 (ou run subsequente do mesmo HEAD), obter o ZIP portátil e só então instruir o usuário a testar.
- Ao abrir, confirmar que a interface principal aparece sem a exceção. A CI compila o WPF, mas a execução física na máquina do usuário continua necessária.

---


## 30/11/2026 — Auditoria #1270: diferenças entre requisitos e implementação atual

- HEAD auditado: `d1332ee8dc8daa282bbc239dab4ca06a5ecdb4f6`, branch `feature/lyrics-structure-fast-sync`; CI #1270 SUCCESS, artefatos Windows/portable/installer publicados.
- Portable: exceção XAML corrigida; build não comprova teste físico. Log também registrou Whisper sem AVX2 e uma faixa com zero cues temporizadas.
- Bíblia: parser, busca por prefixo/referência, placas e prévia já existem; usuário autorizou redesenho amplo. A implementação atual ainda não satisfaz visual/ergonomia pedidas. Preservar reader/parser/projeção e reconstruir UI com prefixos/abreviações e seleção de capítulo/versículo clara.
- Estúdio: XAML ainda usa UniformGrid de duas colunas e cartões com altura mínima 196; usuário quer mais cartões visíveis, mais espaço útil, menos rolagem e ferramentas laterais minimalistas. Refazer UI sem perder análise de letra, ocorrências, ordem, marcação, desfazer, projeção e persistência.
- Persistência manual: SaveLyricsEditor_Click comita campos e cues e chama PersistCurrentCues, mas a guarda CurrentVideoHasSavedSynchronization bloqueia alterações quando já há cues salvas. Investigar relato do cadastro manual que não reaparece; criar teste de ida e volta por VideoId antes de alterar a proteção.
- Ao Vivo: CurrentVideoHasSavedSynchronization verifica cues locais/biblioteca/arquivo permanente por VideoId; StageLyricsCatalogResult ainda mostra modal para rascunho sujo. Mapear chamadores e garantir troca/execução ao vivo sem confirmação, preservando drafts por VideoId sem salvar/descartar silenciosamente.
- Pedidos: funcionalidade de busca LRCLIB e associação por ID exato registrada em #1237; pendente comprovar ponta a ponta pedido como próxima → tocar → cues automáticas sem verificar/confirmar.
- Controle remoto já possui comandos de letras e Bíblia. Preservar protocolo e atualizar apenas painéis/estados afetados; teste mobile obrigatório.
- Ajuda, memória e retomada atualizadas para refletir a auditoria; não afirmar pendências como concluídas.
- Relatório detalhado: `docs/RELATORIO_AUDITORIA_E_REQUISITOS_CLAUDE_2026-11-30.md`.
- Nenhuma alteração funcional de player, Bíblia, Estúdio, Pedidos ou controle foi feita nesta etapa documental.


### Adendo — Ajuda alinhada ao estado real (30/11/2026)
- Commit [b3d7c21](https://github.com/jabesguitar/Lyravoxen/commit/b3d7c214b6524933f2fdaf2ca33f45d670f87e5f) atualizou `MainWindow.Help.cs` nas páginas Ao Vivo, Estúdio e Bíblia.
- Os textos agora explicam o que existe e identificam como pendentes o redesenho de múltiplos cartões, a reconstrução visual bíblica e a validação ponta a ponta de pedidos sincronizados. Nenhum comportamento futuro é anunciado como concluído.


## 30/11/2026 — Execução funcional e validação CI #1292
- **Branch:** `feature/lyrics-structure-fast-sync`; backup anterior ao código: `backup/pre-execution-2026-11-30-15d2d6d`.
- **CI #1292:** [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46354921225), commit `6e3cc8233d15bff32949b859618f4506cd7785c5`. Jobs cloud-worker-tests e build Windows passaram. Testes: offline media, Help coverage, C# static, Worker, formulário público, mobile remote, WPF publish, native adblock engine e cue timeline. O teste mobile passou completo.
- **Estúdio:** MainWindow.xaml trocou a grade fixa de duas colunas por WrapPanel com itens 238×158, margem 5 e cartão com altura mínima 148; a coluna principal ganhou proporção maior (3.25*:0.82*) e a lateral ficou mais compacta. A grade quebra automaticamente conforme a largura. MainWindow.Help.cs descreve o layout atual. Build WPF passou; conferência visual na resolução do PC do usuário continua pendente.
- **Bíblia:** BibleReferenceParser agora oferece FindBookByPrefix, reutilizado pela tela QuickBible. Pesquisa por prefixos e abreviações preserva o restante da referência e não projeta automaticamente. Testes aprovados: sa→Salmos, Sl 23, 1 Co 13:4-7, Jo 3:16 e Jó 1:1; o primeiro ensaio revelou colisão Jo/Jó e a correção passou na rodada #1292. Layout da Bíblia foi reequilibrado para ampliar a prévia e dar mais área às placas. Controle remoto já passa pelo mesmo fluxo compartilhado de referência; nenhuma alteração desnecessária no protocolo remoto.
- **Persistência:** TimelineTests ganhou round-trip real de LyricsEditorDraft → LibraryVideo → PermanentLyricsArchive → Find por VideoId, validando título do YouTube preservado, metadados digitados, letra, cues manuais, seções, ordem e ajustes de tempo; também confirma que outro VideoId não herda a sincronização. Todos esses testes passaram em #1292.
- **Ao Vivo:** C# static check agora exige que LoadVideoAsync preserve o rascunho anterior, restaure o rascunho do VideoId atual, recupere cues salvas e não abra MessageBox de confirmação na troca. O caminho já fazia isso no HEAD auditado; a alteração foi proteger por teste de regressão, sem tocar player/áudio.
- **Pedidos:** a auditoria de código confirmou que PrepareNextForRemote consulta LibraryMatch e arquivo permanente por VideoId, e LoadVideoAsync recupera o arquivo permanente ao tocar. Ainda falta teste manual ponta a ponta com um pedido real, música e projeção; não alterar fila nem Worker sem falha reproduzida.
- **Artefatos #1292:** Windows x64 ID `15348445933`; portable ID `15347986813`; instalador ID `15347608037`. Disponíveis em Actions > Artifacts no run #1292. A CI confirma build/empacotamento, não execução física no PC do usuário.
- **Pendências físicas:** abrir o novo portable no computador afetado; conferir layout Bíblia/Estúdio em tela real; testar um pedido com sincronização salva e projetar no monitor/Holyrics; testar áudio/Whisper no hardware (o log anterior reportou falta de AVX2 para Whisper). Não declarar essas tarefas concluídas sem evidência.


## 30/11/2026 — Confirmação final da branch/documentação no CI #1294
- Commit de documentação final: b820d48f7871dc3262d023927cd1e01a4f45c307.
- CI #1294: [SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46355620052). A rodada validou continuidade, offline media, Help coverage, C# static, Worker, formulário, Playwright mobile, WPF build, native engine, cue timeline, ZIP portátil, Windows x64 e instalador.
- Os arquivos de código funcional permanecem exatamente os do commit #1292 6e3cc8233d15bff32949b859618f4506cd7785c5; #1294 revalidou a branch após os registros documentais.
- Artefatos #1294: Windows x64 15348547155; portable 15347778955; instalador 15348043290. Disponíveis em Actions > Artifacts.


## 30/11/2026 — Cartões do Estúdio exibem o texto integral
- Diagnóstico: a divisão lógica já usava `_maxProjectionLines`; o `TextBlock` de 19px dentro de cartão com altura fixa podia ultrapassar a área e esconder trechos visuais no topo/rodapé.
- Ajuste único em `MainWindow.xaml`: o texto do cartão foi envolvido em Viewbox `Stretch=Uniform`, `StretchDirection=DownOnly` e largura interna de 242px. Cartões pequenos conservam o tamanho; cartões com texto longo reduzem proporcionalmente e mostram o conteúdo inteiro.
- O texto/fonte, `card.Text`, enviado ao Holyrics, a prévia, cues, sincronização, player e controle remoto não foram modificados.
- Teste estático adicionado para impedir regressão do ajuste. CI pendente de execução nesta alteração.
- Registro detalhado: `docs/HISTORICO_AJUSTE_BLOCOS_PROJECAO_2026-11-30.md`.


## 30/11/2026 — Isolamento do Cadastro, sincronização automática de Pedidos e proteção do reconhecimento
- Backup prévio: `backup/pre-live-request-isolation-2026-11-30-609fbaa`.
- Removido o modal de substituição de letra em `StageLyricsCatalogResult`: rascunhos pendentes são preservados por VideoId; não são salvos, descartados ou substituídos silenciosamente.
- Ao Vivo usa cues temporizados salvos; rascunho não salvo não inicia reconhecimento nem interfere na projeção. Colagem/reconstrução pelo controle móvel preserva rascunho pendente.
- Reconhecimento local: adicionado mapeamento compartilhado de cue→linha-fonte para saltos no meio da música, com validação de sequência vazia, índices e quantidade de cues.
- Pedidos/Próxima: consulta preparada é reutilizada ao tocar. Prioridade ao VideoId exato; uma ficha equivalente só é aceita quando a Biblioteca contém tempos salvos e título/intérprete determinam uma única faixa. A ficha original fica intacta; sugestões LRCLIB não salvas, texto sem tempos e correspondências ambíguas não são aplicadas.
- Controle remoto: nova aba Ajuda; colagem de letra/reconstrução não substitui rascunho pendente. Ajuda desktop também foi atualizada.
- Testes adicionados: salto de reconhecimento com/sem âncora, índices inválidos, correspondência única/ambígua e proteção estática de rascunho/ajuda.
- **CI/build desta rodada:** pendente de conclusão. Não liberar artefato como validado antes da CI do commit final.
- Stack trace exata da mensagem IndexOutOfRange não estava na captura; o guard cobre o caminho de associação de índices identificado. Se ocorrer de novo, capturar Relatório completo para confirmar o ponto exato.
- Histórico detalhado: `docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md`.


## 30/11/2026 — CI #1330 concluída com sucesso e artefatos publicados
- **Run final:** [Windows build #1330 — SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724).
- **Commit de código compilado:** `7303f9054610deeee0dc364bce2b1bfaa86676d2` (`test(remote): cover Help tab and use scoped Bible projection button locator`).
- **Branch:** `feature/lyrics-structure-fast-sync`; o HEAD auditado para a compilação era exatamente o commit acima.
- **Resultado dos jobs:** `cloud-worker-tests — success`; `build — success`.
- **Testes cloud aprovados:** protocolo de continuidade, serviço de mídia offline, cobertura da Ajuda, C# static, Cloudflare Worker, formulário público e Playwright do controle móvel (incluindo aba Ajuda e navegação da Bíblia).
- **Build Windows aprovado:** restore .NET, toolchain Rust, motor nativo, compilação WPF, bundle do motor e da extensão oficial uBlock Origin Lite, timeline, ZIP portable, Windows x64 e instalador Inno Setup.
- **Artefatos publicados (não expirados no momento da consulta):**
  - Portable: `Lyravoxen-Windows-x64-portable`, ID `15402423267`, 86.730.489 bytes — [abrir artefato](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402423267).
  - Windows x64: `Lyravoxen-Windows-x64`, ID `15402448117`, 86.737.705 bytes — [abrir artefato](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402448117).
  - Instalador: `Lyravoxen-Installer-Windows-x64`, ID `15404185167`, 61.865.021 bytes — [abrir artefato](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15404185167).
- **Interpretação do histórico:** as execuções #1316–#1329 que aparecem antes no Actions foram tentativas intermediárias, falhas em verificadores/documentação ou canceladas durante as correções. Elas não invalidam a execução final #1330, na qual os dois jobs terminaram SUCCESS e os três artefatos foram enviados.
- **Limite restante:** a CI comprova os testes automatizados, a compilação e o empacotamento; ela não executa o portable no PC do usuário nem testa a projeção física/integração real com Holyrics. Esse teste manual continua pendente.
- **Não houve merge em `main` nesta rodada.** A branch de trabalho e o backup `backup/pre-live-request-isolation-2026-11-30-609fbaa` foram preservados.


## 02/12/2026 — Grade do Estúdio implementada; CI pendente
- `LyricsLineCardsList` agora usa WrapPanel 244×150 e margens/padding menores para caber três cartões por linha na largura útil. O cartão mostra somente “Bloco N” e o texto da letra.
- Dados internos de seção, ocorrência, tempo, confiança, revisão e estado continuam preservados na classe `LyricsEditorCard`; apenas a apresentação foi simplificada. Eventos, ordem dos controles, clique/projeção e sincronização não foram alterados.
- Verificador estático atualizado para as novas dimensões e largura interna. Build/CI ainda pendentes.


## FECHAMENTO — Implementação e CI #1522 aprovadas (02/12/2026)
- **Commit de código validado:** `00070a46cd64902da81e6fc3e5e80aaaaa659bca` na branch `feature/lyrics-structure-fast-sync`.
- **Workflow:** [#1522 — success](https://github.com/jabesguitar/Lyravoxen/actions/runs/46926044802). Jobs `cloud-worker-tests` e `build` concluídos com sucesso.
- **Validações:** protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 verificações), Playwright móvel (incluindo seletores bíblicos, ausência de projeção automática, ordem/altura da prévia e QR), build WPF, engine nativa, bundle, uBlock Origin Lite, cue timeline, ZIP e instalador.
- **Correção intermediária identificada:** o primeiro build falhou por falta de `using Lyravoxen.Models;` em `MainWindow.Remote.cs`; corrigido no commit acima. A rodada final compilou e empacotou com sucesso.
- **Artefatos gerados (não expirados):** `Lyravoxen-Windows-x64-portable` ID `15632495688` (86.777.135 bytes); `Lyravoxen-Windows-x64` ID `15632440648` (86.783.901 bytes); `Lyravoxen-Installer-Windows-x64` ID `15632221052` (61.881.779 bytes).
- **Escopo concluído:** Estúdio desktop com grade compacta 244×150 e três colunas; cartões exibem apenas “Bloco N” e letra, mantendo metadados internos e lógica de sincronização. Bíblia móvel com seletores Livro/Capítulo/Versículo que atualizam seleção/prévia sem projetar; botão Projetar confirma. QR reposicionado entre ações e prévia, sem alterar tamanho/classe; prévia intermediária em 155–175 px.
- **Preservação:** sem alteração da ordem dos controles da aba Cadastro de Letras, nem dos comandos antigos de busca/navegação/projeção, player/áudio, fila, pedidos, biblioteca, sincronização ou integração Holyrics.
- **Limite da validação:** Playwright e build Windows passaram. Falta teste físico no computador/celular do usuário, inclusive seleção de livro/capítulo/versículo com catálogo real e projeção no Holyrics. Nenhum merge em `main` foi realizado.
- **Próxima ação:** baixar o instalador ou ZIP do run #1522, instalar/testar e relatar qualquer diferença visual ou funcional concreta. Não refazer etapas automáticas já aprovadas sem evidência de regressão.


## 02/12/2026 — Investigação: desbloqueio do Cadastro de Letras no controle remoto após fim da música

- **Pedido do usuário:** manter o bloqueio remoto enquanto a faixa com sincronização salva está em execução; ao terminar a música, liberar automaticamente pesquisa, título, intérprete e colagem/geração de blocos. Atualizar a página não pode ser necessário para corrigir o estado. Preservar o botão desktop existente de “Conferir / editar esta sincronização” para corrigir sincronizações incorretas.
- **Diagnóstico confirmado no código:** `EndPlayback()` define `_playbackEnded = true`, limpa a projeção e encerra a reprodução, mas `BuildRemoteLyricsStateJson()` envia `synchronized = CurrentVideoHasSavedSynchronization()` sem considerar `_playbackEnded`. No celular, `renderLyricsState()` usa diretamente `s.synchronized` para desativar pesquisa, campos e colagem. Portanto, o bloqueio persiste mesmo depois do fim e após atualizar a página.
- **Correção planejada:** derivar o estado de bloqueio remoto da sincronização salva **e** da reprodução ainda não encerrada; quando `_playbackEnded` for verdadeiro, enviar `synchronized=false` para liberar o Cadastro no controle. Não apagar nem modificar cues, não alterar a proteção desktop, não liberar enquanto a música estiver apenas pausada.
- **Arquivos planejados:** `MainWindow.RemoteLive.cs` (estado JSON do controle), teste estático/regressão do contrato remoto, Ajuda do Cadastro se necessário, `RemoteControlServer.cs` somente se a auditoria mostrar necessidade; documentação de continuidade.
- **Preservações:** botão desktop de conferência/edição, sincronização salva, projeção, player/áudio, fila, Pedidos e demais áreas do controle remoto.
- **Estado antes do código:** diagnóstico feito; pré-registro concluído. Build/CI e teste físico ainda pendentes.

## Implementação registrada — desbloqueio remoto após fim da faixa (02/12/2026)
- Diagnóstico confirmado: `BuildRemoteLyricsStateJson()` marcava `synchronized` apenas pela existência de sincronização salva, mesmo depois de `EndPlayback()` definir `_playbackEnded=true`.
- Correção: o estado remoto agora considera `CurrentVideoHasSavedSynchronization() && !_playbackEnded`. A proteção continua ativa durante execução e pausa; quando a faixa termina/é encerrada, o controle recebe estado liberado. A ficha/cues salvas não são apagadas.
- Mantido sem alteração o botão desktop “Conferir / editar esta sincronização”.
- Controle remoto HTML não precisou de alteração: ele já atualiza os campos conforme o booleano `synchronized` recebido do computador.
- Teste de regressão acrescentado em `tests/js/phone.test.mjs`, verificando que o contrato C# inclui a condição `!_playbackEnded`. O fluxo de interface existente já verifica bloqueio sincronizado e desbloqueio quando o estado remoto passa a falso.
- Ajuda Cadastro atualizada para explicar o bloqueio durante reprodução/pausa e a liberação após encerramento.
- Commits: implementação `d78ea69`; teste `f704b0e`; Ajuda `9aca7cc`.
- CI #1592 foi disparada no HEAD de Ajuda e estava em andamento na última consulta; ainda não há build/testes completos confirmados. Aguardar a execução mais recente depois deste registro documental.


## FastSync V94 — pré-registro técnico de portagem (17/12/2026)
> Protocolo: `AGENTS.md`.
Portar exclusivamente os dois blobs V88/V89 aprovados em laboratório para o bundle FastSync da Equipe, atualizar o inventário Git blob SHA-1 e sourceCommit; demais 17 arquivos do inventário permanecem idênticos. Origem laboratório `cadc13ebc31ea0c692d9952fd8172ff757f68624`, CI `50162992981` (8/8 cache), `50163436225` (4/4 e transferência controlada), `50163436288` (preflight). Base Equipe #4196 `3f8242d32c22c24c8404ad3658b80a4c80748042`. Não alterar C#, XAML, player, sincronismo salvo, modos de projeção, Ajuda/controle remoto ou Principal; nenhuma alteração de fluxo do operador. A portagem preserva revisão obrigatória. Próxima ação: commit isolado, CI Windows Equipe, conferência de inventário e artefatos. V92/V93 diagnósticos ainda ativos; 5/9, sem aprovação acústica ou automática.
