> Protocolo obrigatório: leia e siga AGENTS.md antes de continuar qualquer trabalho neste repositório.

# Bíblia — limites de capítulo/versículo e failover automático

Data: 02/12/2026
Branch: feature/lyrics-structure-fast-sync
Base: 2679701e34a8a1e2dc10317795b87eeaec95f594
Backup: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701

## Pedido
1. Na localização rápida, capítulo e versículo devem ser limitados ao máximo real do livro/capítulo; entrada acima do máximo volta ao último válido (exemplo relatado: Habacuque 3:20/21/201 → 3:19).
2. No failover YouTube→Biblioteca Offline→YouTube, retomar posição, manter volume, letra sincronizada e retorno automático sem clique. Atraso observado pelo usuário: cerca de quatro segundos.
3. Preservar as outras funções; atualizar Ajuda/Controle remoto apenas se necessário; salvar registros MD no GitHub.

## Evidências
Captura da Bíblia mostra Habacuque capítulo 3 e entrada 201. Duas capturas do failover: status de retomada offline em 00:53, mas o usuário relata reinício do áudio do começo e volume diferente; no retorno precisou clicar Play.

## Auditoria inicial
- MainWindow.QuickBible.cs: ClampBibleQuickChapter já limita capítulo. Versículo é acumulado até três dígitos e a confirmação usa limite genérico 1–176; a validação local rejeita número inexistente em vez de limitar ao máximo. A contagem deve corresponder à fonte bíblica selecionada.
- BibleReferenceParser.cs: contém os 66 livros e número de capítulos, mas não a contagem de versículos por capítulo.
- MainWindow.MediaFailover.cs: captura GetPlaybackSeconds(), persiste e passa a posição para PlayLocalAudio; seek local aguarda MediaOpened. PlayLocalAudio aplica OfflineVolumeSlider.Value. É necessário rastrear posição efetiva, sincronização do volume e eventos/estado do player.
- Retorno usa timer de 1 s, sonda HTTP, player autoplay e confirmação de PLAYING/alinhamento. Investigar por que o clique manual resolveu no teste.

## Escopo e critérios
Alterar somente localização rápida e fonte de contagem; failover/volume/posição/monitor; testes; Ajuda; Controle remoto apenas se necessidade comprovada. Não alterar Cadastro, Pedidos, fila, biblioteca fora do necessário, layout global ou integração compartilhada. Não mesclar em main.
- Capítulo acima do limite corrige para o último.
- Versículo acima do limite corrige para o último e projeta a referência válida.
- Contagem respeita a fonte selecionada.
- Offline inicia no ponto capturado e mantém volume equivalente.
- YouTube reassume automaticamente depois de confirmar reprodução/alinhamento.
- Sem áudio duplicado, perda de letra ou alteração de rascunho.

## Estado
Backup e pré-registro concluídos. Implementação, testes, CI e validação física pendentes. Não declarar concluído antes do build verde e teste real de queda/retorno.


## Implementação enviada à CI
- Commits: 16a5d12 (volume e autoplay), f4e079a (seek verificado, limiares e Ajuda Ao Vivo), 0232a41 (helper de clamp e testes), fce3b46 (não bloquear Holyrics pela prévia local e Ajuda Bíblia).
- A saída Holyrics não aguarda o catálogo local; se a contagem local já estiver disponível, o campo é limitado por essa prévia, caso contrário a validação é delegada ao Holyrics.
- Primeiras CI #1579 e #1580 falharam no C# static checks por aguardar o catálogo local mesmo com saída Holyrics. A causa foi corrigida em fce3b46. CI #1582 estava em andamento no momento deste registro. O build e o teste físico permanecem pendentes.


## Correção da CI #1583 — prioridade do buffering (02/12/2026)
- Diagnóstico confirmado no log: o teste falhou em `player health: buffering below 1.5 seconds is tolerated` (Program.cs linha 815). O monitor aplicava o relógio de ausência de progresso mesmo enquanto o estado do player era BUFFERING, causando failover antes do fim da tolerância de buffering.
- Correção em `YouTubePlaybackHealthMonitor.IsStalled`: quando existe buffering ativo, somente o cronômetro de buffering decide; o relógio de ausência de progresso volta a valer após sair do buffering.
- A bateria de testes já cobre a tolerância de buffering, disparo após o limite, retomada de progresso, ausência de progresso, pausa e seek para trás.
- A CI #1583 falhou apenas na etapa `Test cue timeline`; `cloud-worker-tests` passou e os testes de limites bíblicos passaram antes da falha. A compilação/artefatos ainda não foram validados.
- Próxima etapa: confirmar o novo run completo e corrigir qualquer falha adicional antes de distribuir o Portable.
