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

**CI da alteração mais recente:** pendente de execução/conclusão após este commit documental. Nenhum teste/compilação desta rodada deve ser marcado como aprovado antes do resultado do GitHub Actions.

### Validação manual necessária após o build
1. Abrir o novo aplicativo e repetir a troca/busca que antes mostrava “Cadastro de Letras — substituir letra”; confirmar que não aparece modal e que o rascunho volta ao carregar o mesmo VideoId.
2. Enquanto existir rascunho pendente, trocar/preparar uma faixa e verificar que o Ao Vivo usa apenas cues salvos.
3. No controle remoto, tentar colar letra/reconstruir cartões com rascunho pendente e verificar que o rascunho permanece intacto.
4. Preparar em Pedidos um vídeo com sincronização salva pelo VideoId exato e tocar: os cues devem iniciar sem clique de verificar/confirmar.
5. Preparar outra gravação da mesma música, com uma única ficha sincronizada salva por título/intérprete, e confirmar uso automático sem alteração da ficha-fonte.
6. Criar ambiguidade com duas fichas possíveis; confirmar que nenhuma letra é forçada.
7. Reproduzir a situação da exceção. Caso reapareça, copiar o Relatório completo para capturar stack trace e linha exata.

## Próxima ação
Aguardar a CI disparada pelo commit de documentação, corrigir falhas reais de testes/build e repetir até obter resultado final. Só depois liberar o portable/instalador desse commit. Não mesclar em `main` sem validação; manter o backup.
