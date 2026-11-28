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


## Resultado da Etapa 1 — implementação (28/11/2026)


## 28/11/2026 — Etapa 1 do editor implementada e validada em compilação
- Commit funcional: `f10663a`; correção estrutural XAML: `3900acd80f2a10919d99595de95f27997079320e`.
- Adicionado controle Projeção automática no Cadastro de Letras; desmarcado ativa modo manual. Clique em cartão publica o texto pela rota existente `PublishLyric`, usada para janela interna/Holyrics.
- Teclas: setas ↑/↓ e ←/→ mudam cartão; Enter/F8 projeta; F6/F7 navegam contexto do editor; Space continua marcando; Ctrl+↑/↓ reordena.
- Sincronização da opção com o modo manual/automático global. Entrar em modo manual encerra reconhecimento cantado sem salvar rascunho.
- Reduzidos controles sempre visíveis; ações menos usadas em Expander recolhido; removida pesquisa de catálogo duplicada e botão Salvar duplicado. Pesquisa principal preservada.
- Build #994, run 46182276256, SHA `3900acd80f2a10919d99595de95f27997079320e`: job auxiliar passou; Build WPF e Test cue timeline passaram. No momento do checkpoint, uploads de artefatos ainda estavam em andamento; verificar conclusão depois.
- Próxima etapa: isolar ajustes em rascunho e remover autosaves de ajuste/ritmo/reconhecimento/sincronização manual; persistir somente no botão Salvar.
