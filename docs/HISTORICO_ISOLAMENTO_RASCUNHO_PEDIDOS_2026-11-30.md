# Histórico — isolamento de rascunhos, sincronização automática de Pedidos e proteção de índices

**Data:** 30/11/2026  
**Projeto:** Lyravoxen  
**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Base funcional auditada:** `609fbaa88f178c18b0ec24aae3799189fda62c74`  
**Backup antes das alterações:** `backup/pre-live-request-isolation-2026-11-30-609fbaa`

## Solicitação do usuário

1. Corrigir a exceção exibida no Ao Vivo: `Index was outside the bounds of the array.`
2. Impedir que a aba Cadastro de Letras interfira no Ao Vivo. Edições pendentes devem ficar suspensas como rascunho, isoladas por VideoId; troca/busca/preparação não pode solicitar salvar, descartar ou substituir.
3. Em Pedidos, quando a música preparada tiver sincronização já salva, Tocar próxima deve carregar os tempos automaticamente, sem verificação/confirmação manual. Para gravações distintas, só aceitar associação se título/intérprete identificarem uma única música salva; nunca reaproveitar uma letra incerta.
4. Registrar o trabalho em Markdown e atualizar a Ajuda do desktop e do controle remoto.

## Diagnóstico técnico

### Modal do Cadastro durante o Ao Vivo
O método `StageLyricsCatalogResult` abria um `MessageBox` quando `_lyricsEditorHasUnsavedChanges` era verdadeiro. Essa era a origem do diálogo “Cadastro de Letras — substituir letra” observado na captura. O comportamento foi substituído por preservação do rascunho na sessão do VideoId, sem salvar/descarregar ou interromper a reprodução.

### Separação entre rascunho e projeção
O editor já possuía sessões identificadas pelo VideoId. A alteração reforça o limite:
- Ao Vivo publica apenas os cues carregados da ficha salva.
- Se já existem cues salvos, o modo automático segue esses tempos em vez de iniciar reconhecimento para reconstruir uma sincronização que já existe.
- Se existe rascunho não salvo, o reconhecimento automático não o consome; a edição precisa ser salva explicitamente antes de virar sincronização do Ao Vivo.
- A colagem de letra da música atual e a reconstrução de cartões pelo controle remoto não substituem um rascunho pendente.

### Exceção de índice no reconhecimento
O reconhecimento local converte a sequência de cartões em linhas de origem e pode começar no meio da música. Quando a transcrição salta muitas linhas sem existir um tempo anterior, `AutoSyncPlanner` cria cue somente para a linha efetivamente reconhecida, sem inventar tempos para todo o trecho anterior. O consumidor precisava usar a mesma regra ao relacionar cada cue à linha/cartão e validar os índices antes de acessar a lista.

Foi adicionada a função testável `AutoSyncPlanner.FirstTimedSourceLineIndex`, além de guardas para:
- sequência de cartões vazia;
- quantidade divergente entre cartões e linhas;
- índice retornado fora dos limites;
- plano de cues incompatível com o intervalo de linhas;
- acesso à linha-fonte fora dos limites.

**Limite do diagnóstico:** a captura do usuário mostra apenas a mensagem da exceção, sem stack trace. O log consultado no histórico contém uma exceção anterior diferente (NullReferenceException em outro caminho), não a stack trace exata desta captura. Portanto a proteção do caminho de reconhecimento é uma correção fundamentada no fluxo de índices, mas a origem exata da ocorrência da imagem só fica confirmada com o relatório gerado no momento da falha. A Ajuda do controle orienta usar Relatório se a exceção reaparecer.

### Pedidos — reutilização automática de sincronização salva
Foi identificado que a prévia da próxima música já podia reconhecer uma música da Biblioteca salva em outro vídeo pelo nome da faixa, mas a reprodução carregava apenas a ficha do VideoId exato. Assim, a interface podia indicar que a letra existia e, ao tocar, a nova gravação ficava sem cues.

Mudanças:
- `LyricsPreview` agora identifica o `SourceVideoId` da ficha que forneceu a sincronização.
- `FindEquivalentSavedVideo` procura apenas fichas da Biblioteca que tenham cues temporizados.
- Uma candidata única por título pode ser usada; se houver várias fichas com o mesmo nome, título/canal/intérprete precisam distinguir uma única artista. Se a escolha continuar ambígua, não há associação automática.
- A verificação que começou ao preparar a próxima é preservada como tarefa; Tocar próxima aguarda essa verificação em vez de iniciar uma segunda busca.
- `LoadVideoAsync` mantém prioridade para a sincronização exata da Biblioteca/arquivo permanente. Para uma gravação diferente, se o resultado for `LyricsAvailability.Library`, tiver cues e identificar a ficha-fonte exata, é criado um snapshot em memória para a reprodução atual com os tempos salvos.
- O snapshot de reprodução recebe o VideoId/URL do vídeo preparado; a ficha original da Biblioteca/arquivo permanente não é editada nem sobrescrita.
- Resultado LRCLIB ainda não salvo, texto sem tempos, erro de busca, ou título/intérprete ambíguos não são usados automaticamente. A música toca sem associar letra duvidosa.

### Ajuda do controle remoto
A página móvel não tinha uma aba Ajuda. Foi acrescentada a aba `❔ Ajuda`, com explicações de Ao Vivo, projeção, rascunhos por vídeo, sincronização salva, Pedidos, correspondência inequívoca e uso do Relatório. As áreas atuais Bíblia/Ao Vivo/Letras continuam com os mesmos comandos.

## Arquivos funcionais alterados

- `src/Lyravoxen.Desktop/MainWindow.xaml.cs` — validação da sequência de reconhecimento, associação de cues/linhas e carregamento de sincronização equivalente para a reprodução.
- `src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs` — remove diálogo de substituição por busca; isola o rascunho e mantém os tempos salvos como origem do Ao Vivo.
- `src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs` — não permite que colagem/reconstrução pelo celular substitua um rascunho atual pendente.
- `src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs` — preserva e reutiliza a tarefa de verificação iniciada ao preparar a próxima música.
- `src/Lyravoxen.Desktop/Models/AutoSyncPlanner.cs` — regra compartilhada para mapear linhas temporizadas quando a música começa no meio.
- `src/Lyravoxen.Desktop/Services/LyricsPreviewService.cs` — identifica a ficha-fonte e só faz correspondência automática com fichas salvas contendo cues.
- `src/Lyravoxen.Desktop/MainWindow.Help.cs` — explica isolamento de rascunho, política de correspondência e uso do controle.
- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — nova aba Ajuda no celular.
- `tests/Lyravoxen.TimelineTests/Program.cs` — testes do planejador e do casamento seguro entre pedido e ficha salva.
- `tests/csharp_lint.py` — regressões estáticas de isolamento, índice, Ajuda e página móvel.

Não foram alterados o player do YouTube, motor de áudio, protocolo de projeção Holyrics, fila/Worker de Pedidos, estrutura das abas principais ou persistência das fichas originais. O novo snapshot equivalente só é criado em memória para reproduzir a gravação preparada.

## Testes introduzidos

- Salto de reconhecimento com início no meio e sem âncora: somente a linha reconhecida recebe cue.
- Salto curto sem âncora: mantém linhas estimadas iniciais.
- Salto com âncora existente: mantém o alinhamento das linhas/tempos.
- Índice anterior/inválido é rejeitado.
- Uma ficha única sincronizada por título/intérprete pode ser reconhecida.
- SourceVideoId da ficha salva é preservado.
- Duas fichas com título igual sem intérprete conclusivo são rejeitadas como ambíguas.
- Intérprete no título resolve uma única candidata.
- Música diferente não herda tempos.
- Teste estático impede modal de substituição, garante isolamento do rascunho e valida a Ajuda móvel.
- Teste estático garante que o controle móvel não substitua edição pendente.

## Estado de validação

**CI final:** [#1330 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724), commit de código `7303f9054610deeee0dc364bce2b1bfaa86676d2`. Ambos os jobs (`cloud-worker-tests` e `build`) concluíram com sucesso. Foram aprovados os testes offline, Help coverage, C# static, Worker, formulário público, Playwright mobile, WPF build, engine nativo, timeline, portable ZIP, Windows x64 e instalador.

### Validação manual necessária após o build
1. Abrir o novo aplicativo e repetir a troca/busca que antes mostrava “Cadastro de Letras — substituir letra”; confirmar que não aparece modal e que o rascunho volta ao carregar o mesmo VideoId.
2. Enquanto existir rascunho pendente, trocar/preparar uma faixa e verificar que o Ao Vivo usa apenas cues salvos.
3. No controle remoto, tentar colar letra/reconstruir cartões com rascunho pendente e verificar que o rascunho permanece intacto.
4. Preparar em Pedidos um vídeo com sincronização salva pelo VideoId exato e tocar: os cues devem iniciar sem clique de verificar/confirmar.
5. Preparar outra gravação da mesma música, com uma única ficha sincronizada salva por título/intérprete, e confirmar uso automático sem alteração da ficha-fonte.
6. Criar ambiguidade com duas fichas possíveis; confirmar que nenhuma letra é forçada.
7. Reproduzir a situação da exceção. Caso reapareça, copiar o Relatório completo para capturar stack trace e linha exata.

## Próxima ação
A CI #1330 já terminou SUCCESS e os artefatos estão publicados: portable ID `15402423267`, Windows x64 ID `15402448117`, instalador ID `15404185167`. Próxima ação: baixar o portable #1330, executar no computador afetado e validar abertura sem exceção, isolamento de rascunho, sincronização automática em Pedidos e projeção/Holyrics. Se o erro IndexOutOfRange reaparecer, gerar Relatório completo para obter a stack trace. Não mesclar em `main` sem validação física; manter o backup.


## Resultado final da CI #1330 — 30/11/2026
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724
- Commit: `7303f9054610deeee0dc364bce2b1bfaa86676d2`
- Resultado: SUCCESS; `cloud-worker-tests` e `build` concluídos.
- Portable: ID `15402423267` — https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402423267
- Windows x64: ID `15402448117` — https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402448117
- Instalador: ID `15404185167` — https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15404185167
- A CI passou pelos testes do controle móvel, inclusive a nova aba Ajuda; compilou WPF/Rust e passou timeline e todos os pacotes.
- As falhas/cancelamentos #1316–#1329 foram tentativas intermediárias de correção; #1330 é a execução final aprovada.
- Continua pendente o teste presencial no PC do usuário, inclusive abertura do portable, comportamento real de Pedidos e integração de projeção/Holyrics. A CI não substitui esse teste.


## 30/11/2026 — Projeção automática sem preparação e separação de metadados em Pedidos
- **Ponto de partida:** commit `3a41b18e263f21ad3f10fb961cb2777218278fed` (Windows build #1331 SUCCESS). Backup criado antes das alterações: `backup/pre-auto-sync-requests-metadata-2026-11-30-3a41b18`.
- **Problema confirmado:** a procura por ficha equivalente com sincronização salva só ocorria em `isPreparedNext`; o carregamento direto podia ignorar uma letra salva para outra gravação da mesma música.
- **Projeção:** carregamento direto consulta metadados do YouTube e procura uma única ficha com cues temporizados na Biblioteca ou no arquivo permanente. A reprodução usa snapshot em memória; a ficha original não é alterada. Ambiguidade não é aceita.
- **Pedidos:** o grupo recebido do formulário permanece como remetente (`Group`/“Pedido por”). Intérprete (`Artist`) vira campo próprio; título limpo (`Name`) é extraído do link quando a separação é confiável. O nome originalmente enviado fica em `SubmittedName`; edições manuais no workspace não são sobrescritas.
- **Metadados:** resolução/cache de oEmbed por VideoId e confirmação da ordem intérprete/título pelo catálogo gratuito quando necessário. Sem evidência suficiente, os nomes existentes são preservados.
- **Interface:** cartões distinguem INTÉRPRETE e PEDIDO POR. Botões ganharam contraste maior em hover, pressionado, foco e desabilitado.
- **Testes:** exemplos determinísticos para remover playback, legendas, ao vivo, parênteses e indicação de tom; verificações estáticas para carregamento direto, separação remetente/intérprete e contraste.
- **Arquivos funcionais alterados:** MainWindow.xaml.cs, MainWindow.Requests.cs, MainWindow.NextLyrics.cs, SongRequestStore.cs, LyricsPreviewService.cs, PermanentLyricsArchive.cs e MainWindow.xaml.
- **Estado:** submetido ao verificador e à CI do Actions. Teste físico da projeção/Holyrics continua pendente.


## 30/11/2026 — CI #1333 concluída com sucesso
- **Run:** [Windows build #1333 SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46481720581).
- **Commit com código funcional validado:** `295605fa6cc5c395b272c336c4201017be7e1185` (renomeação semântica do membro de tupla após falso positivo do verificador estático; contém as alterações funcionais do commit `fc25dea`).
- Jobs `cloud-worker-tests` e `build`: SUCCESS. Passaram continuidade, testes offline, Help coverage, C# static, Worker, formulário público, Playwright mobile, motor Rust, WPF, extensão uBlock Origin Lite, cue timeline, portable ZIP, Windows x64 e instalador.
- Artefatos publicados e não expirados: portable ID `15408916136`; Windows x64 ID `15408826281`; instalador ID `15407986384`.
- Esta CI valida compilação e empacotamento, não a projeção em projetor físico/Holyrics. Teste no computador do usuário continua pendente.

## 30/11/2026 — Refinamento de nomes de tom e preservação visível do título enviado
- `LyricsPreviewService.CleanTitle` passa a retirar também “tom alto/alta” e “tom baixo/baixa”.
- A resolução de metadados copia a lista de intérpretes conhecidos antes do primeiro `await`, evitando enumerar listas de UI após a continuação assíncrona.
- Cartão de Pedidos exibe “TÍTULO INFORMADO” quando o texto original submetido difere do título identificado no vídeo; o valor original continua persistido em `SubmittedName`.
- Testes timeline ampliados para “tom alto” e “um tom acima”. Aguardar CI #1334 para validar este refinamento.


## 30/11/2026 — Refinamento aprovado pela CI #1335
- **Run final:** [Windows build #1335 — SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243).
- **Commit testado:** `52c0264435a2bb6a9dda315d75a89f73f39d9fb1`; inclui o refinamento de código de `3b42a5480ebb4988d2f1bd65a96019a8e958177c` e restaura o marcador obrigatório de continuidade.
- Jobs `cloud-worker-tests` e `build`: SUCCESS. Passaram continuidade, offline media, Help coverage, C# static, Worker, formulário público, Playwright mobile (153 verificações sem falhas), Rust, WPF, extensão uBlock Origin Lite, cue timeline, portable ZIP, Windows x64 e instalador.
- **Artefatos da versão final #1335:**
  - Portable: ID `15407832576` — [baixar no GitHub Actions](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407832576).
  - Windows x64: ID `15408563395` — [baixar no GitHub Actions](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15408563395).
  - Instalador: ID `15407344339` — [baixar no GitHub Actions](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407344339).
- **Tentativa intermediária #1334:** falhou somente porque `RETOMADA_ATUAL.md` não continha o cabeçalho literal `Próxima ação` exigido por `continuity_guard.py`. O cabeçalho foi restaurado no commit testado #1335; os testes de código seguiram aprovados.
- **Limite restante:** CI confirma testes, compilação e empacotamento. Ainda falta abrir o pacote no computador afetado e confirmar reprodução direta com letra salva e projeção real/Holyrics. Não houve merge em `main`.


## 30/11/2026 — Opção reversível para rejeitar uma sincronização salva incorreta no Ao Vivo
- **Pedido do usuário após teste físico:** o carregamento direto do link e a preparação de Próxima/Pedidos funcionaram. A única ressalva foi permitir desmarcar a sincronização salva quando ela estiver errada, buscar a letra correta e não mexer no restante do que já funciona.
- **Backup antes da mudança:** `backup/pre-live-saved-lyrics-optout-2026-11-30-cb8fd9c` (HEAD anterior `cb8fd9cd0ee9a7ef5de88b26061de20b6066f126`).
- **Implementação:** o painel Ao Vivo recebe um CheckBox “Usar sincronização salva”, marcado por padrão quando há frases salvas. Ao desmarcar, o Lyravoxen guarda uma cópia dos tempos em memória, limpa a projeção própria/Holyrics e suspende o uso desses tempos apenas no VideoId atual. A busca no catálogo fica livre e não reoferece imediatamente a mesma ficha local rejeitada.
- **Reversibilidade:** marcar novamente restaura os tempos guardados. A opção não remove nem altera a ficha da Biblioteca/arquivo. Se houver rascunho não salvo, a reativação fica bloqueada até salvar ou descartar o rascunho, para não perder a edição.
- **Salvar uma alternativa:** os resultados continuam entrando como rascunho; somente “Salvar cadastro” grava a versão corrigida. Ao salvar, o opt-out temporário é removido e a nova sincronização torna-se a versão ativa.
- **Preservação dos fluxos:** a busca automática permanece igual quando a opção está marcada; a preparação pela aba Pedidos/Próxima e a projeção de faixas não rejeitadas continuam no mesmo caminho.
- **Arquivos alterados nesta etapa:** MainWindow.xaml, MainWindow.xaml.cs, MainWindow.LinkLyrics.cs, MainWindow.LyricsEditor.cs, MainWindow.Help.cs e tests/csharp_lint.py.
- **Estado:** aguardando CI. Depois da CI, testar no PC: desmarcar sincronização errada, buscar/usar outra, restaurar a anterior e confirmar que nenhuma ficha original foi apagada antes do salvamento explícito.


## 30/11/2026 — CI #1337 aprovada e hotfix de busca alternativa
- **CI:** [Windows build #1337 — SUCCESS](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370), commit `a8c9e0d382805f9df045c3a88e8d13a768a6390b`. Os jobs `cloud-worker-tests` e `build` concluíram com sucesso.
- Verificações aprovadas: continuity guard, offline media, Help coverage, C# static checks, Worker, formulário público, Playwright mobile, motor Rust, WPF, extensão uBlock Origin Lite, timeline, portable, Windows x64 e instalador.
- Artefatos #1337: portable ID `15409959625`; Windows x64 ID `15412351109`; instalador ID `15412570454`.
- A Ajuda inclui a seção `Usar sincronização salva` explicando como desmarcar, pesquisar outra e restaurar a versão guardada.
- Revisão posterior identificou e corrigiu uma condição de borda: ao rejeitar uma sincronização, o texto completo antigo não deve impedir a consulta ao catálogo. Durante a prévia alternativa, o intérprete sugerido também não deve criar um rascunho sujo antes da escolha do operador.
- **Backup antes desse hotfix:** `backup/pre-saved-sync-optout-hotfix-2026-11-30-a8c9e0d`.
- **Commit com o hotfix:** `0a35759b33f785a49809b81ec8e08619487f1595`; CI #1338 em execução no momento deste registro.

## 01/12/2026 — Pré-registro: erro ao tocar pedido preparado e sincronização salva
- **Pedido do usuário:** após clicar em “Preparar para a próxima” em Pedidos e depois “Tocar a próxima”, o aplicativo mostra abaixo do player `Erro ao carregar o player: Index was outside the bounds of the array.`. O usuário solicita backup antes de qualquer alteração, preservação de todas as funções boas, atualização da Ajuda quando houver mudança significativa e revisão do Controle remoto somente se necessário.
- **Prioridade funcional confirmada:** quando o pedido tiver sincronização salva válida, o clique em “Tocar a próxima” deve iniciar o vídeo e a letra sincronizada em conjunto, automaticamente, sem busca, confirmação ou marcação manual. Correspondência deve ser pelo VideoId exato; se for outra gravação, somente ficha única e inequívoca por título/intérprete. Ambiguidade nunca aplica letra.
- **Checkbox:** o usuário reporta que “Usar sincronização salva” aparece desmarcado/ativo quando esperava a sincronização marcada por padrão. Deseja estado padrão marcado e uma ação explícita de conferência que permita abrir edição quando necessário, sem apagar nem modificar a ficha original. O desenho final desta segunda ação deve manter a reprodução salva segura; validar a UX atual antes de implementar.
- **Evidência:** captura do usuário `image(20261201-045451).png`, resolução 1366×768. Player mostra miniatura “Tua presença”; campos exibem intérprete `3AM` e título `3AM, Cry - Su Contacto (Videoletra)`; mensagem inferior literal `Erro ao carregar o player: Index was outside the bounds of the array.`; status superior informa letra sincronizada preparada com 69 frases, ainda pedindo “Confira e clique em Salvar cadastro”.
- **Backup criado antes do código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, apontando para `d057b0df050dd988e9fc206022a834cbd3d9b202`.
- **Auditoria inicial:** fluxo relevante em `MainWindow.Requests.cs` (`PrepareRequestAsNext`), `MainWindow.NextLyrics.cs` (`PrepareNextForRemote`/`GetPreparedLyricsPreviewForPlaybackAsync`), `MainWindow.xaml.cs` (`LoadVideoAsync`), `MainWindow.LinkLyrics.cs` (checkbox `SavedLyricsEnabledBox`) e `MainWindow.LyricsEditor.cs` (montagem de cartões). O código tenta injetar uma prévia de ficha salva ao preparar o pedido e depois copiar cues para um snapshot temporário, mas a reprodução falha durante `LoadVideoAsync` com uma exceção sem stack trace exibida.
- **Limite diagnóstico:** o catch atual em `LoadVideoAsync` mostra apenas `ex.Message`; sem stack trace não é possível atribuir com segurança o IndexOutOfRange a um método específico. Não inventar causa. Próxima implementação deverá registrar a exceção completa e a etapa exata, e isolar falha secundária de atualização do editor para que ela não impeça a abertura do player.
- **Escopo planejado (mínimo):** corrigir e testar somente preparação/tocar próxima e aplicação da ficha sincronizada; estado/UX da opção de conferência; logging/isolamento do erro durante carregamento; atualizar Ajuda e testes diretamente ligados. Controle remoto só será alterado se a auditoria mostrar que usa o mesmo caminho defeituoso ou se a mesma regra funcional precisar ser refletida no celular.
- **Proteções:** não alterar Bíblia, Holyrics, layout global, player fora do caminho necessário, biblioteca offline, formulário público, outras abas ou recursos aprovados. Não mesclar em `main`. A ficha fonte não pode ser modificada pelo snapshot de reprodução.
- **Etapa:** diagnóstico e backup concluídos; pré-registro feito antes do código. Implementação e testes ainda não iniciados. Não declarar o erro resolvido até build e teste real com pedido sincronizado.

## 01/12/2026 — Correção do fluxo Pedidos → Tocar a próxima e conferência da sincronização
- **Backup anterior ao código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, commit-base `d057b0df050dd988e9fc206022a834cbd3d9b202`. Backup verificado e preservado.
- **Pré-registro antes da implementação:** commit `a854e757ddb4df0065f272653327f40c5efabfbe` em `feature/lyrics-structure-fast-sync` e atualização de `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` e histórico de Pedidos.
- **Implementação principal:** `f0fcba25e562c2fc819ddd646e1bb1d5e6a96b54`; correção da Ajuda e metadados: `0fc49c2f1f4c640b971a5f1f045f145d29439b74`; proteção final do estado desabilitado e correção do escopo `reviewMode`: `18d72c003e8c6fd1ca2dba4e60a01056fff3fd15` e `16ea5a140cc0536b118ad966c39018b75cfaac83`.
- **Tocar a próxima:** `LoadVideoAsync` ganhou parâmetro opcional `autoplay`; o botão principal de tocar próxima e o caminho de fallback online chamam com `autoplay: true`. O HTML do player recebe `autoplay` e executa `playVideo()` quando o YouTube sinaliza `onReady`. Carregamento manual por link e histórico mantêm o comportamento anterior (sem autoplay).
- **Pedidos e correspondência:** ao preparar um pedido, as fichas equivalentes da Biblioteca e do arquivo permanente agora são consideradas em conjunto, deduplicadas por VideoId; somente uma correspondência única é aplicada. Mais de uma ficha distinta é registrada como ambígua e não recebe tempos automaticamente.
- **Metadados:** quando uma ficha salva equivalente é reutilizada, título, intérprete e compositor da ficha salva prevalecem sobre o título bruto do vídeo do YouTube, evitando substituir os metadados cadastrados pelo usuário.
- **Falha IndexOutOfRange:** o carregamento registra etapa e exceção completa via `AppLog.Error`. Atualização visual do editor e atualização do histórico foram isoladas para que falhas secundárias não impeçam o player de receber o vídeo e os cues já carregados. A chamada redundante de atualização de direitos antes do carregamento de cues foi removida. **A origem exata da exceção vista na captura ainda não está confirmada**; se persistir, o relatório agora deve conter stack trace e etapa.
- **Sincronização salva / conferência:** `Usar sincronização salva` fica marcada e desabilitada enquanto a sincronização está ativa e protegida. A nova caixa `Conferir / editar esta sincronização` libera o editor em rascunho sem suspender os cues do Ao Vivo. As alterações só substituem a ficha após Salvar cadastro; Cancelar restaura a versão salva. Durante um rascunho não salvo, a sincronização não pode ser suspensa acidentalmente.
- **Sugestões de catálogo:** o status agora diz explicitamente `Sugestão sincronizada do catálogo ... Ainda não está salva`, distinguindo sugestão externa de ficha sincronizada salva.
- **Ajuda:** `MainWindow.Help.cs` atualizada com o fluxo de reprodução automática, proteção da sincronização salva e modo Conferir/editar.
- **Controle remoto:** nenhum código do controle móvel foi alterado porque o caminho corrigido é o `LoadVideoAsync` acionado pelo botão desktop; os testes existentes do controle remoto continuaram aprovados na CI.
- **CI final:** Windows build #1425 — SUCCESS, run `46581842309`, commit `16ea5a140cc0536b118ad966c39018b75cfaac83`. Jobs `cloud-worker-tests` e `build` SUCCESS. Verificações estáticas C#, cobertura da Ajuda, serviço offline, Worker, formulário público, página móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador concluídos.
- **Artefatos publicados (não expirados na verificação):** Portable ID `15455437697`; Windows x64 ID `15455018487`; Instalador ID `15455990012`. Links no run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309.
- **Tentativa intermediária:** run #1422 falhou somente no teste estático da Ajuda por uma frase de orientação que deixou de conter a expressão exigida; texto corrigido em `0fc49c2f1f4c640b971a5f1f045f145d29439b74`. Run #1424 foi cancelado durante a atualização seguinte; run #1425 é a validação final aprovada.
- **Teste manual ainda pendente:** no PC do usuário, selecionar em Pedidos uma música cujo VideoId exato tenha sincronização salva; clicar Preparar para a próxima e depois Tocar a próxima. Confirmar que vídeo e letra iniciam juntos, que a caixa Usar sincronização salva aparece marcada/desabilitada e que Conferir/editar abre o rascunho sem interromper a reprodução. Repetir com uma gravação diferente que tenha uma única ficha equivalente e com caso ambíguo.
- **Se o erro IndexOutOfRange reaparecer:** gerar o Relatório/Diagnóstico depois da falha e enviar o log completo; agora a etapa e o stack trace devem identificar o método. Não adivinhar a causa nem alterar outras abas.
- **Escopo preservado:** Bíblia, integração Holyrics, biblioteca offline, formulário público, layout global e outras abas não foram redesenhados. Não houve merge em `main`.
- **Etapa atual:** implementação e CI concluídas; aguarda validação manual do usuário com um pedido real sincronizado. Não declarar o fluxo validado em ambiente real até esse teste.
