# Auditoria de continuidade e estado funcional — Lyravoxen
**Data:** 28/11/2026  
**Repositório:** `jabesguitar/Lyravoxen`  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Último commit de código compilado:** `3193571507f252787ab6ca722bb1933af00cc8d6`  
**CI:** [Windows build #1010](https://github.com/jabesguitar/Lyravoxen/actions/runs/46192287406) — os jobs `cloud-worker-tests` e `build` passaram.

> **Regra de interpretação:** CI verde prova as etapas automatizadas configuradas, não comprova funcionamento real no palco, com Holyrics, áudio ao vivo ou queda de internet.

## 1. Resumo executivo

O projeto não está no início. A Etapa 1 do Cadastro de Letras está implementada e compilada. A Etapa 2, de rascunho e salvamento explícito, tem o modelo e os principais caminhos implementados no código #1010, mas ainda precisa de auditoria final da persistência e validação funcional.

O failover YouTube/offline e a retomada de posição estão implementados no código. Porém, o roteiro manual do repositório ainda marca todos os cenários reais de troca de fonte como **Não testado**. Não declarar o failover resolvido em uso real até executar essa rodada.

## 2. Pedidos e situação constatada

| Pedido | Estado | Evidência / limite |
|---|---|---|
| Simplificar Cadastro de Letras | **Parcial** | Pesquisa duplicada e salvar duplicado removidos; ações secundárias em Expander. Ainda há controles de marcação, sequência, reconhecimento e ajuste avançado. Usabilidade não foi confirmada pelo usuário. |
| Preservar pesquisa funcional | **Implementado no código** | Busca LRCLIB e pesquisa web alternativa permanecem no editor. |
| Clicar no cartão para projetar | **Implementado no código** | No modo manual, clique no corpo do cartão chama `ProjectLyricsEditorCard`, que usa `PublishLyric` para janela interna/Holyrics. O botão Marcar não projeta por acidente. |
| Navegação pelo teclado | **Implementado no código** | Setas navegam; manual projeta ao navegar; Enter projeta; Space marca; Ctrl+setas reordena. Teste real pendente. |
| Modo manual/automático | **Implementado no código** | Toggle `Projeção automática`; desmarcar ativa modo manual e interrompe o reconhecimento ativo sem salvar o rascunho. |
| Ajuste de tempo com propagação | **Implementado no rascunho** | Slider e nudges alteram o cartão âncora e os posteriores; limites evitam ultrapassar a frase anterior. Teste real pendente. |
| Slider com mouse e teclado e prévia | **Implementado no código** | Mouse; setas 0,1 s; Shift+setas 0,5 s; Page Up/Down 1 s; Prévia, Cancelar e Aplicar. Somente cartões já temporizados habilitam o slider. |
| Acelerar/desacelerar letra | **Parcial** | Acelerar/Desacelerar 1% escala os tempos posteriores já marcados. Não altera a velocidade do áudio nem cria tempos para cartões sem marcação. |
| Adicionar letra com música em andamento e continuar dali | **Implementado no código** | Importação prepara rascunho sem comando de transporte; `Continuar daqui` marca o cartão selecionado no segundo atual e prepara a sequência seguinte. Teste real pendente. |
| Salvar somente pelo botão Salvar cadastro | **Parcial** | Novo editor usa `LyricsEditorDraft` e `SaveLyricsEditor_Click` como commit explícito. Mas a aba legada Controles manuais ainda tem handlers com persistência direta. |
| Metadados, letra, estrutura, ordem e cues em rascunho | **Implementado nos caminhos principais** | Classe `LyricsEditorDraft` isola e clona todos esses campos; testes unitários provam isolamento até CommitTo. Caminhos legados ainda precisam ser auditados. |
| Priorizar Brasil/PT-BR | **Parcial** | Ordenação heurística pelo texto. Não é filtro de região/país confiável; letras curtas ou multilíngues podem ser classificadas incorretamente. Versões internacionais continuam elegíveis. |
| Corrigir botões apagados no primeiro resultado | **Correção presente** | O primeiro resultado é selecionado e `RefreshButtons` atualiza os estados dos botões. A ação de letra temporizada fica desabilitada se o resultado não tiver tempos. Precisa de teste visual. |
| Pesquisar letra durante playback | **Implementado no fluxo** | Pesquisa não pausa, para ou busca o player; importação também não o reinicia. A janela usa `ShowDialog`, portanto é modal: o áudio continua, mas a janela principal fica bloqueada enquanto o diálogo está aberto. |
| YouTube → offline preservando ponto e letra | **Implementado, não validado em uso real** | Monitor, duas falhas, matcher, persistência de posição, MediaOpened→seek→Play e recálculo de cue estão no código. O roteiro manual ainda marca os cenários como Não testado. |
| Offline → YouTube no ponto atual | **Implementado, não validado em uso real** | Áudio local continua até player online confirmar reprodução; timeout de 12 s mantém local e tenta novamente. Teste real pendente. |
| Selecionar/reabrir cópia offline sem voltar ao começo | **Implementado no código** | Posição guardada em `LastPlaybackPositionSeconds`; a seleção usa posição salva e espera MediaOpened antes do seek e Play. Teste real pendente. |
| Diagnóstico e Relatório | **Implementados e úteis** | Diagnóstico faz verificações ativas; Relatório copia logs e estado técnico da reprodução/backup. São complementares e devem permanecer. |
| Terceira aba remota de Cadastro de Letras | **Não implementada / não constatada** | A página remota ainda não oferece editor remoto completo. |
| Forced alignment prévio da gravação inteira | **Não implementado / não constatado** | O Whisper atual é incremental durante playback. O parser estrutura texto, mas não faz alinhamento integral prévio nem análise musical a partir do áudio. |

## 3. Problemas concretos encontrados no código

### 3.1 Persistência legada fora do novo editor — P0
- `AddCue_Click` e `ImportLyrics_Click` na aba Controles manuais ainda chamam `PersistCurrentCues` diretamente.
- `SaveFullLyrics_Click` permanece no code-behind e chama a persistência de letra, mas não foi encontrado como handler ligado no XAML atual. Confirmar se é código legado antes de remover.
- Outros handlers antigos de editar/excluir/reordenar também precisam ser revistos em conjunto.
- Corrigir para que o contrato de salvamento explícito seja coerente em todos os caminhos, sem retirar funções úteis silenciosamente.

### 3.2 Rascunho durante failover da mesma música — P0
- `PlayLocalAudio` reconhece que a faixa é a mesma e mantém a flag de alterações pendentes, mas recarrega `_cues` de `video.Cues`, que podem representar apenas a versão salva.
- `CompleteOnlineResumeAsync` troca o modelo de fonte e chama `ReloadLyricsCardsFromCurrentVideo`; essa rotina reinicializa o rascunho a partir do modelo persistido.
- Isso cria risco de perder cues/alterações não salvos ao alternar YouTube → offline → YouTube da mesma gravação.
- Correção necessária: preservar a instância/snapshot completo do rascunho e seus cues durante a troca de fonte; trocar somente a mídia, sem reinicializar o editor nem substituir dados pendentes.

### 3.3 Detecção de buffering/stream parado — P0
- A sonda de conectividade consulta `https://www.youtube.com/generate_204` a cada 2 segundos e exige duas falhas consecutivas.
- Se esse endpoint continuar respondendo, mas o stream/player estiver preso em buffering, a sonda pode não iniciar failover.
- Acrescentar verificação de estado/buffering/timeout do player para diferenciar internet parcialmente funcional de reprodução realmente travada.

### 3.4 Limite do ajuste de ritmo
- Acelerar/desacelerar 1% atua apenas em tempos posteriores que já existem.
- Cartões ainda sem marcação não recebem timestamp por esse ajuste.
- O relógio das letras muda; a velocidade do áudio não.

## 4. O que o CI #1010 comprovou

- #1008 e #1009 falharam em C# static checks porque `_tapSessionPreviousDirty` e `_tapSessionPreviousDraftProjectionActive` não estavam declarados no partial WPF correto; o job de build foi ignorado.
- #1010 declarou os campos em `src/Lyravoxen.Desktop/MainWindow.TapSync.cs` e removeu o arquivo solto fora de `src/Lyravoxen.Desktop`.
- No #1010 passaram `cloud-worker-tests` e `build`: serviço de mídia offline, Help coverage, C# static checks, Worker, formulário público, página remota mobile, build WPF, `Test cue timeline`, ZIP portátil e instalador.
- Artefatos: Windows x64 `15281958960`; portátil `15282103706`; instalador `15282153776`.
- Os testes cobrem funções puras de timeline, ranking heurístico BR, matcher offline e isolamento/CommitTo do draft.
- CI não executou a WPF na máquina do usuário, não projetou no Holyrics real e não simulou a queda física de internet durante o playback.

## 5. Pendências prioritárias

1. **P0:** preservar rascunho/cues temporários na troca de fonte online/offline da mesma gravação.
2. **P0:** unificar o salvamento dos handlers legados `AddCue_Click`, `ImportLyrics_Click` e demais operações antigas com o contrato explícito.
3. **P0:** tratar buffering/stream parado mesmo quando a sonda HTTP ainda responde.
4. **P1:** acrescentar testes de integração para cancelar/descarte, troca de música, preservação de rascunho no failover e salvar durante playback sem Play/Pause/Stop/Seek.
5. **P1:** fechar simplificação visual com base em teste funcional, não removendo ferramentas úteis por suposição.
6. **P1:** validar ranking PT-BR com casos brasileiros, espanhóis e ingleses e manter o rótulo como provável.
7. **P2:** implementar terceira aba de Cadastro de Letras no controle remoto.
8. **P2:** pesquisa/benchmark de alinhamento integral de áudio em português, gratuito e local, com métricas antes de prometer precisão.

## 6. Próxima ação exata
Continuar a partir do código #1010, sem reiniciar a Etapa 1. Corrigir P0, acrescentar testes, rodar CI completo verde e só depois entregar um único pacote final para teste do usuário.

## 7. Áudio do usuário
O áudio de 01:57.493 foi transcrito em `docs/TRANSCRICAO_AUDIO_2026-11-28.md`. Ele reforça: simplificar o editor, manter a pesquisa, cartões clicáveis/projetáveis, teclado, modo manual e eliminar travamento/autosave ao ajustar aproximadamente 1 segundo.


## 28/11/2026 — Reauditoria após correções P0 e build #1012
**Correções de código:** concluídas nos commits `a47057d` e `c4524bb`.  
**Validação:** [Windows build #1012](https://github.com/jabesguitar/Lyravoxen/actions/runs/46200679524) — ambos os jobs SUCCESS.

- Salvamento legado: adicionar/importar/atualizar/excluir/mover, colar letra remota para a faixa atual e estimar tempos remotos agora preparam rascunho. Persistência de cues foi retirada dos handlers antigos; a gravação do editor fica no botão Salvar cadastro.
- Preservação do draft: snapshot de metadados/texto/cues/seções/ordem capturado antes do failover e reutilizado na cópia local e no retorno ao YouTube da mesma gravação.
- Buffering: novo `YouTubePlaybackHealthMonitor` observa os estados do player e a progressão do tempo. Buffering contínuo por 7 s ou ausência de avanço por 12 s dispara a tentativa de failover quando playback online está intencionalmente ativo.
- Static check pós-build: 0 chamadas diretas a PersistCurrentCues no MainWindow.xaml.cs; 1 chamada no MainWindow.LyricsEditor.cs, no fluxo de Save; RemoteLive sem persistência direta de cues nem SaveCurrentFullLyrics.
- Test cue timeline passou com os casos novos de playback health. WPF build, motor native, uBlock Origin Lite, ZIP portátil, pacote Windows e instalador também passaram.
- Artefatos: installer `15285765963`, pacote Windows `15285732252`, portátil `15285339480`.
- **Limite:** nenhum CI consegue certificar a queda real de internet da máquina do usuário, o player WebView2 durante uma apresentação ou a projeção física no Holyrics. Esses testes permanecem pendentes.

A auditoria anterior descrevia esses pontos como P0 abertos; este apêndice a supersede quanto à implementação e CI. O estado atual é: P0 corrigidos e compilados; validação manual real pendente.


## Reauditoria 29/11/2026 — build #1014
**Resultado:** ambos os jobs SUCCESS em https://github.com/jabesguitar/Lyravoxen/actions/runs/46206127793.

- Correção do diálogo de substituição e Cancelar edição.
- Editor vertical mais simples com Auto/Manual; Auto chama Whisper incremental quando há texto e faltam tempos; Manual projeta bloco selecionado.
- Nova navegação circular testada.
- Mobile remote: aba Letras e botão Offline em pedidos. Playwright mobile passou.
- Failover monitor 1s, buffering 3s, sem avanço 5s; retorno YouTube exige confirmação state=1 e posição dentro de 1,5s, backoff 2/4/8/12s.
- Artefatos: installer 15288415291, portable 15288380272, Windows 15288320460.
- Avisos WPF não bloqueantes mantidos; ver log CI.
- Teste real de rede, WebView2, Holyrics, telefone e download continua pendente.
