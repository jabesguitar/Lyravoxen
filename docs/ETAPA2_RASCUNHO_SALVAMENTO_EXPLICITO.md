# Etapa 2 — rascunho isolado e salvamento explícito

**Data:** 28/11/2026  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Base de código inspecionada:** `cb4fbc270b08bb85caf9d8eb5b2270d34b31859a`  
**Transcrição-fonte:** `docs/TRANSCRICAO_AUDIO_2026-11-28.md`

## Requisitos do usuário (confirmados pela transcrição)
- Manter a pesquisa de letras, que foi declarada funcional.
- Simplificar o editor sem remover ações úteis.
- Clicar em um bloco deve projetá-lo no telão/Holyrics.
- Permitir navegação dos blocos por teclado e modo manual que interrompa a projeção automática.
- Ajustes temporais (inclusive mover aproximadamente 1 segundo) não podem travar a música nem persistir sozinhos.
- Salvar definitivamente somente ao clicar em **Salvar cadastro**.

## Etapa 1 — já concluída
Build #994, run `46182276256`, SHA `3900acd80f2a10919d99595de95f27997079320e`: jobs auxiliares e Windows passaram. Artifacts: Windows x64 `15278705209`, portátil `15278019383`, instalador `15278640060`.
- Toggle Projeção automática/manual.
- Clique no cartão projeta pela rota existente `PublishLyric`.
- Setas navegam; Enter/F8 projeta; Space continua marcando; Ctrl+↑/↓ reordena.
- Pesquisa preservada, duplicação removida, ações secundárias agrupadas em Expander.

## Achados da auditoria da Etapa 2
1. `AdjustSelectedLyricsTiming` adicionava ajuste diretamente a `_currentVideo.TimelineAdjustments` e chamava `SaveLyricsEditor_Click`; o Undo também chamava Save.
2. `AdjustSelectedLyricsRate` persistia imediatamente no Apply e no Undo.
3. `ApplyTimelineAdjustmentPreview_Click` afirmava que a prévia foi salva, misturando aplicar ao rascunho e salvar definitivamente.
4. `SearchLyricsCatalog_Click` alterava metadados, letra, cues, seções, ordem e ajustes do vídeo atual e chamava Save automaticamente.
5. `MarkCueAtCurrentTime_Click`, ao terminar a marcação manual, substituía `_cues` e chamava `PersistCurrentCues`.
6. `StopAutoRecognitionAsync(savePartial: true)` anteriormente persistia ou chamava Save. O commit atual começou a retirar essa persistência, mas deixou referências sem implementação.
7. `MusicMetadata_LostFocus` chamava `SaveCurrentVideoMetadata`, persistindo título/intérprete ao sair do campo.
8. `TapFinish(save: true)` chamava Save ao concluir a sequência. Concluir marcação deve concluir o rascunho; somente o botão Salvar grava.
9. O commit `cb4fbc2` introduziu `_manualDraftCuesPendingSave`, `SetLyricsEditorDirty` e `ConfirmDiscardLyricsEditorChanges` sem declarar/implementar tudo. O CI #995 falhou na verificação estática: campo e métodos não encontrados. Build Windows foi ignorado; não há validação de compilação para esse commit.

## Desenho de correção
- Estado editável da tela (texto, metadados, cards, cues temporários, ordem, seções e ajustes de timeline) permanece separado do objeto persistido `_currentVideo` e da coleção `_cues` que governa a projeção em execução.
- `TimelineAdjustmentsDraft` é uma cópia independente do modelo salvo. Apply/Nudge/Rate/Undo alteram somente essa cópia e os cartões.
- Marcação manual, reconhecimento Whisper e importação da pesquisa atualizam o editor/rascunho e podem continuar projetando para ensaio; não chamam `PersistCurrentCues`, `SaveCurrentFullLyrics` nem `SaveLyricsEditor_Click`.
- O botão **Salvar cadastro** é o único ponto que transfere metadata, texto-fonte, seções, sequência de execução, cues e ajustes para o modelo atual e chama persistência.
- Ao salvar durante reprodução, recalcular a frase ativa usando o segundo atual e publicar a frase correta. Não chamar Play/Pause/Stop/Seek e não reiniciar a música.
- Troca para outra música com rascunho mostra Salvar / Descartar / Continuar editando; transição online/offline da mesma gravação preserva o rascunho.
- Testes unitários da classe/modelo de rascunho devem provar: Preview/Apply/Undo alteram apenas rascunho; biblioteca/objeto original fica idêntico até Commit; Commit copia uma vez os dados completos.

## Critérios de aceitação
1. Ajustar +1s, −1s, +/-0,1s/0,5s e ritmo não altera arquivo, biblioteca, arquivo permanente ou player antes do Salvar.
2. Desfazer recupera os valores do rascunho sem persistir.
3. Pesquisa mantém os mesmos resultados, preview, import e escolha de letra; selecionar resultado só preenche o rascunho.
4. Reconhecimento e sincronização manual projetam durante a sessão, mas não gravam até Salvar.
5. Concluir sequência não é sinônimo de salvar.
6. Salvar copia metadados, texto, estrutura, ordem, cues e ajustes; reabrir recupera tudo.
7. Salvar durante uma música em execução não envia comando de transporte ao player; sincroniza a projeção para o segundo atual.
8. Cancelar/descartar rascunho restaura o que estava salvo; trocar de faixa sem decisão do usuário não perde silenciosamente alterações.
9. Build WPF, testes da timeline e testes do modelo de rascunho passam no CI.

## Estratégia de commits e checkpoints
- Checkpoint A: este documento registra diagnóstico e plano antes do código.
- Checkpoint B: modelo isolado de rascunho + testes de mutação/commit.
- Checkpoint C: integração de ajustes, reconhecimento, marcação, importação e metadata com rascunho.
- Checkpoint D: simplificação final e CI verde.
- Não mesclar para `main` sem autorização. Não pedir teste do usuário em build intermediário; entregar uma única versão após CI verde.

## Pendências paralelas
- Teste real de queda/retorno YouTube/offline do build #992 ainda não foi executado pelo usuário.
- Não reverter o modo manual, clique para projetar, navegação por teclado nem a pesquisa funcional da Etapa 1.



## Atualização de progresso — 28/11/2026 após Windows build #1010

**HEAD conferido:** `3193571507f252787ab6ca722bb1933af00cc8d6`.  
**CI:** [#1010](https://github.com/jabesguitar/Lyravoxen/actions/runs/46192287406), ambos os jobs passaram. #1008 e #1009 falharam apenas em C# static checks pelos campos de estado da sessão de toque sem declaração no partial WPF correto; #1010 declarou os dois campos em `src/Lyravoxen.Desktop/MainWindow.TapSync.cs` e removeu o arquivo paralelo fora de `src/Lyravoxen.Desktop`.

### Implementação presente no HEAD
- Modelo isolado `LyricsEditorDraft` e `CommitTo` para metadata, texto, cues, seções, ordem de execução e ajustes.
- Teste automatizado de imutabilidade antes do commit e cópia independente depois do commit.
- Pesquisa/importação do catálogo, correção de metadados, ajustes/ritmo/Undo, marcação manual e reconhecimento incremental encaminhados ao rascunho.
- A ação `SaveLyricsEditor_Click` concentra a gravação; após persistir, recalcula a frase ativa sem comandos de transporte.
- Concluir sequência não grava; Cancelar desfaz as marcações da sessão e restaura flags anteriores.

### Ainda não comprovado
- A compilação não substitui o teste real da interface WPF e da projeção em reprodução.
- Criar testes de cancelamento, descarte, troca de faixa, manutenção de draft durante troca online/offline da mesma música e salvar sem reiniciar/rebuscar o player.
- `AddCue_Click` e `ImportLyrics_Click` na aba separada Controles manuais ainda usam `PersistCurrentCues` diretamente. Decidir se permanecem um fluxo legado separado ou se também serão integrados ao rascunho.
- `SaveFullLyrics_Click` permanece no code-behind sem referência de evento identificada no XAML atual; revisar como código legado.

**Estado:** Etapa 2 implementada em seus caminhos principais e compilada no #1010; auditoria final e testes de integração pendentes. Não fornecer #1010 como pacote final de validação do usuário.


## Auditoria pós-build #1010 — 28/11/2026
- Etapa 1 está implementada/compilada: toggle automático/manual, projeção por clique, teclado e pesquisa preservada. Uso real pendente.
- Etapa 2 tem `LyricsEditorDraft`, testes de isolamento/CommitTo, pesquisa/metadados no draft, timeline/rate/Undo no draft, Save explícito e Continue daqui.
- Linha do tempo abaixo da prévia: mouse, setas 0,1s, Shift+setas 0,5s, Page Up/Down 1s, preview/cancel/apply. Apply muda draft; Save persiste.
- Rate 1% só altera tempos posteriores já marcados; não muda velocidade do áudio nem preenche cartões sem tempo.
- Resultado inicial de catálogo é selecionado e botões são atualizados; letra temporizada permanece indisponível se o resultado não traz cues.
- Pesquisa durante playback não pausa o áudio, mas usa janela modal.
- **P0:** handlers legados AddCue/ImportLyrics ainda persistem diretamente; troca de fonte da mesma gravação pode descartar rascunho; sonda HTTP não detecta todos os casos de buffering.
- Ver auditoria `docs/AUDITORIA_STATUS_LYRAVOXEN_2026-11-28.md`. Não fechar Etapa 2 até corrigir P0 e rodar CI completo.


## Correções P0 concluídas — build #1012 (28/11/2026)
- Os handlers antigos de edição de cues passaram a preparar o draft em vez de chamar persistência direta.
- A rotina remota de colar letra e estimar tempo também respeita o botão de salvar.
- A única chamada a `PersistCurrentCues()` remanescente no fluxo do editor está dentro da ação explícita de Save.
- O editor agora captura seu snapshot completo antes da troca de fonte e preserva cues/estado do draft ao voltar de local para YouTube na mesma gravação.
- A nova classe `YouTubePlaybackHealthMonitor` detecta buffering por 7 s e posição sem avanço por 12 s; estados pausado/encerrado/erro não disparam failover.
- Testes automatizados do monitor adicionados à suíte `Lyravoxen.TimelineTests`.
- CI #1012 passou nos dois jobs. Isso fecha as correções P0 em código/compilação. A validação em apresentação real segue pendente.


## Revisão 29/11/2026 — build #1014
- Diálogo Sim/Não/Cancelar corrigido para substituição de letra; Não descarta e interrompe essa substituição sem navegar para a aba Letras.
- Botão Cancelar edição restaura registro e cues salvos, sem persistência nem transporte de áudio.
- Cartões verticais, source recolhido, modo Manual visível; Auto inicia reconhecimento incremental quando texto existe e tempos faltam.
- Navegação circular por helper testado.
- Controle remoto ganhou aba Letras e pedidos ganharam botão Offline.
- Failover monitor 1s, buffering 3s, posição sem avanço 5s; retorno YouTube exige confirmação de estado playing e posição a <=1.5s do local, tentativas 2/4/8/12s.
- CI #1014 passou nos dois jobs. Testes reais continuam pendentes.
