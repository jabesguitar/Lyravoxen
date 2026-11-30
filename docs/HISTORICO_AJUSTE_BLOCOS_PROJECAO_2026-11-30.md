# Histórico — ajuste de correspondência visual entre cartões e projeção

**Data:** 30/11/2026  
**Projeto:** Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Commit-base:** `0641f3e535eab20c23690a58a273e5e3217689ef` (build #1296)  
**Escopo autorizado:** um único ajuste visual nos cartões da aba Cadastro de Letras.

## Pedido do usuário
O conteúdo que aparece no bloco selecionado deve servir de referência confiável para o que é enviado à projeção. Na captura, o painel de prévia/projeção mostrava o texto completo enquanto o cartão parecia perder trechos no começo e no fim. O usuário pediu somente esse ajuste, mantendo todo o restante da interface e do aplicativo sem alterações.

## Diagnóstico do código
- `BuildLyricsCards_Click` já envia `_maxProjectionLines` para `LyricsCardSequenceBuilder.Build`; portanto, a divisão lógica dos cartões já respeita a configuração de “Linhas na projeção”.
- `ProjectLyricsEditorCard` envia `card.Text` sem editar, cortar ou substituir o conteúdo; `PublishLyric` alimenta a prévia e a saída do Holyrics com esse mesmo texto.
- O problema observado estava no modelo visual do cartão: um `TextBlock` com fonte fixa de 19, texto quebrado e alinhamento vertical central dentro de uma célula de altura fixa. Quando o texto quebra em mais linhas visuais do que a área comporta, partes superior/inferior ficam fora da área visível. A projeção e os dados do cartão não tinham o mesmo corte.

## Única mudança funcional
- Envolver somente o texto principal do cartão em um `Viewbox` com `Stretch="Uniform"` e `StretchDirection="DownOnly"`.
- Fixar a largura interna do texto em 242 px para permitir a quebra de linha dentro da largura útil do cartão e reduzir a fonte proporcionalmente somente quando o texto ultrapassar a altura disponível.
- O texto original, quebras de linha, número configurado de linhas, metadados, tempos, ordem, seleção, envio ao Holyrics e dados do controle remoto permanecem inalterados.
- Não foram alterados player, áudio, sincronização, biblioteca, Bíblia, fila de pedidos, layout geral, painel lateral ou protocolo remoto.

## Teste acrescentado
- Verificação estática garante que o texto dos cartões esteja dentro de um Viewbox com redução somente para baixo e largura definida, evitando que o template volte a cortar o texto por excesso de altura.
- A CI deve também executar a análise estática e a compilação WPF; os resultados serão anotados após a execução.

## Critérios de aceitação visual
1. Cartão curto permanece no tamanho normal.
2. Cartão com linhas longas reduz a tipografia proporcionalmente, sem esconder a primeira ou última linha.
3. O texto integral no cartão continua sendo o mesmo valor `card.Text` enviado ao projetor.
4. Nenhuma mudança em controles, atalhos, sincronização ou funções não relacionadas.

## Controle remoto e Ajuda
Nenhuma alteração necessária: o texto/protocolo enviado pelo controle remoto continua sendo `card.Text`; não foi adicionada nova ação ou comando. A Ajuda também não precisa de alteração, pois o comportamento funcional e os comandos permanecem os mesmos.
