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
