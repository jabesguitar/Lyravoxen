# Roteiro de testes — build #1010 (histórico)

O roteiro abaixo foi preservado como referência da versão #1010. **Não use como roteiro atual.**

Roteiro atual: [ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md](ROTEIRO_TESTES_CADASTRO_LETRAS_BUILD_1012.md)  
Registro da execução: [EXECUCAO_CORRECOES_P0_2026-11-28.md](EXECUCAO_CORRECOES_P0_2026-11-28.md)

---

## Conteúdo histórico do build #1010

# Roteiro atualizado de testes — Cadastro de Letras e sincronização
**Branch:** `feature/lyrics-structure-fast-sync`  
**Código de referência:** `3193571507f252787ab6ca722bb1933af00cc8d6`  
**Build #1010:** [workflow](https://github.com/jabesguitar/Lyravoxen/actions/runs/46192287406) — aprovado.  
**Artefatos #1010:** Windows x64 `15281958960`; portátil `15282103706`; instalador `15282153776`.

> O #1010 comprova compilação e os testes automatizados configurados. A Etapa 2 ainda tem correções P0 descritas em `docs/AUDITORIA_STATUS_LYRAVOXEN_2026-11-28.md`. A rodada final de teste em apresentação deve ser feita depois dessas correções e de um CI completo verde. Não usar um build intermediário como versão final.

## 1. Preparação
1. Depois que as pendências P0 estiverem corrigidas e o CI final estiver verde, baixe um dos artefatos do workflow final.
2. Feche versões anteriores antes de abrir o aplicativo.
3. Escolha uma faixa do YouTube com várias frases sincronizadas e uma cópia MP3/WAV válida, vinculada à mesma gravação.
4. Abra Diagnóstico. Antes de testar failover, confirme **Cópia offline correspondente: SIM**.

## 2. Cartões, projeção e teclado
1. Carregue uma música e abra Cadastro de Letras.
2. Desmarque **Projeção automática**.
3. Clique no corpo do cartão, não no botão Marcar. O texto deve aparecer na projeção local e no Holyrics.
4. Use ↑/↓ e ←/→ para navegar. Em modo manual, o cartão selecionado deve ser projetado.
5. Pressione Enter para projetar; Space deve continuar marcando; Ctrl+↑/↓ deve reordenar.
6. Ative novamente Projeção automática e confira se o acompanhamento temporizado retoma a frase atual.

## 3. Pesquisa durante reprodução
1. Deixe uma música tocando.
2. Sem pausar, abra Cadastro de Letras e pesquise título/intérprete.
3. Confira a seleção do primeiro resultado e os botões correspondentes.
4. Confirme se resultados com sinais de PT-BR aparecem primeiro; o selo é heurístico e não comprova país da gravação.
5. Importe texto ou letra temporizada. O áudio deve continuar sem reiniciar.
6. Como a janela de pesquisa é modal, confira se fechar o diálogo devolve o controle da janela principal.
7. Se a letra chegou depois do início, selecione o cartão que corresponde ao verso atual e clique **Continuar daqui**; a sequência deve marcar dali em diante.

## 4. Linha do tempo: mouse, setas e prévia
> O slider só habilita para cartões que já têm tempo.
1. Selecione um cartão temporizado. O slider abaixo da prévia deve posicionar no segundo salvo.
2. Arraste o marcador para frente e para trás. A leitura deve mostrar tempo original → simulado e o próximo tempo marcado.
3. Teste ←/→ (0,1 s), Shift+←/→ (0,5 s) e Page Up/Page Down (1 s).
4. Clique **Cancelar prévia**. O cartão e o rascunho devem permanecer inalterados.
5. Mova novamente e clique **Aplicar ajuste**. O cartão selecionado e os posteriores marcados devem mudar no rascunho. O áudio não pode pausar, parar, buscar ou reiniciar.
6. Confira que o status indica rascunho. Somente **Salvar cadastro** deve persistir.
7. Teste Desfazer e confira restauração dos horários.
8. Aplique novamente, salve e reabra; confirme que os tempos foram preservados.

## 5. Ajuste progressivo de ritmo
1. Selecione um cartão marcado que tenha pelo menos duas frases posteriores já marcadas.
2. Anote os tempos; clique **Acelerar 1%** e confirme que só os intervalos posteriores diminuem.
3. Use Desfazer.
4. Clique **Desacelerar 1%** e confirme que os intervalos posteriores aumentam.
5. Confirme que o áudio não muda de velocidade.
6. Desfaça e teste salvar/reabrir.
**Limite:** o ajuste atua apenas sobre tempos posteriores já marcados; não cria timestamps para cartões sem marcação.

## 6. Salvamento explícito e descarte
1. Mude título/intérprete, importe letra, marque cartões ou ajuste tempo.
2. Confirme a indicação **ALTERAÇÕES NÃO SALVAS**.
3. Antes de Save, confira que a biblioteca mantém a versão anterior.
4. Clique **Salvar cadastro**; reabra e confira título, intérprete, texto, estrutura, ordem, cues e ajustes.
5. Em outro ensaio, altere dados e escolha **Descartar** na confirmação; a versão persistida deve ser restaurada.
6. Faça a troca de música com draft pendente e confira Salvar/Descartar/Continuar editando.
7. Repita com a mesma gravação passando online → offline → online; o draft não pode ser perdido (este caso depende da correção P0).

## 7. Failover YouTube → offline → YouTube
1. Com Diagnóstico indicando backup correspondente SIM, toque YouTube por 30–60 segundos.
2. Anote segundo e frase projetada.
3. Desconecte a internet sem pausar.
4. Confirme que o arquivo local começa no segundo aproximado e a frase correta continua projetada.
5. Restaure a internet sem parar o áudio local.
6. Confirme que o YouTube só assume depois de estar tocando no segundo atual.
7. Repita com rede lenta/buffering. Se o stream travar enquanto o endpoint da sonda ainda responde, registre Relatório.
8. Sem arquivo local válido, o aplicativo deve informar ausência de reserva, sem selecionar uma gravação aleatória.

## 8. Biblioteca Offline / retomada
1. Toque uma faixa offline até aproximadamente 00:30.
2. Pause ou feche normalmente.
3. Reabra e selecione a mesma música. Deve retomar próximo do segundo salvo e publicar a frase correspondente.
4. Durante YouTube da mesma gravação, selecione a cópia offline: deve vincular como reserva sem reiniciar a faixa.
5. Selecione outra música offline com ponto salvo e confira retomada.
6. Ao terminar normalmente ou encerrar explicitamente, o ponto deve zerar para que a próxima reprodução intencional comece do início.

## 9. Diagnóstico e Relatório
- **Diagnóstico:** executar antes do failover e após uma falha. Verifica Holyrics, microfone, modelo/carga Whisper, monitores, LRCLIB, sonda do YouTube, posição, cues e backup.
- **Relatório:** executar logo após falha. Copia logs, faixa, fonte, posição, estado do player, sonda, caminho e validade do backup.
- Manter os dois botões: Diagnóstico investiga; Relatório registra.

## 10. Registrar resultados
Para cada passo, marcar **Passou / Falhou / Não testado**; registrar nome da faixa, segundo, frase projetada e texto do Relatório. Não considerar validado apenas por CI verde.
