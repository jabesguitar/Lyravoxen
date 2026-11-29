> **Protocolo obrigatório:** leia [`AGENTS.md`](../AGENTS.md), [`MEMORIA_CONTINUA.md`](../MEMORIA_CONTINUA.md), [`RETOMADA_ATUAL.md`](../RETOMADA_ATUAL.md), [`HISTORICO_CADASTRO_LETRAS.md`](HISTORICO_CADASTRO_LETRAS.md) e [`ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md`](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de qualquer novo passo.

# Auditoria — cartões vazios no Cadastro de Letras

**Data:** 29/11/2026  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`  
**Backup do estado anterior:** `backup/cadastro-letras-empty-cards-2026-11-29`  
**SHA preservado:** `f394996454a5ba7f37cb632e67a581e0fde22667`

## 1. Evidência do usuário
A imagem `image(20261129-192446).png` mostra letra completa colada, com estrofes separadas por linhas em branco. Apesar disso, a coluna 'BLOCOS PARA SELECIONAR' está vazia e a prévia informa que aguarda uma frase sincronizada. O botão 'Montar blocos' está comprimido junto ao cabeçalho da coluna de texto.

## 2. Causa identificada no código
- `ManualLyricsBox_TextChanged` apenas marca o rascunho como não salvo; não chama nem agenda o builder.
- `BuildLyricsCards_Click` é o único ponto do editor que analisa a letra e preenche `_lyricsEditorCards`; portanto, a colagem sozinha não gera cartões.
- `ReloadLyricsCardsFromCurrentVideo` constrói cartões quando carrega um cadastro salvo, e o Remote usa `EnsureRemoteLyricsCards`; porém o caminho de colar/editar dentro do Estúdio não faz isso.
- O cabeçalho de ações usa `DockPanel` com último filho `StackPanel` e `LastChildFill=True`; o último painel pode receber toda a área residual, comprimindo os botões.
- `LyricsStructureAnalyzer` já reconhece parágrafos separados por linhas vazias e cabeçalhos de seção; não é necessário trocar a sintaxe da letra nem copiar código de outra aplicação.

## 3. Nova solução aprovada pelo pedido
- Gerar os cartões automaticamente com debounce depois que a pessoa colar/digitar e parar de editar.
- Manter ação explícita 'Montar/atualizar blocos' em layout Grid com largura natural e sem corte.
- Substituir a lista preta vazia por um estado vazio explicativo com ação de recuperação.
- Extrair a composição da sequência para um builder puro, testável sem WPF, que nunca perca seções por ordem salva ausente/desatualizada/inválida.
- Atualizar o Remote Letras para explicar a geração automática e permitir regenerar manualmente, além de selecionar/projetar/marcar/salvar.
- Atualizar RegisterHelp para refletir os controles exatos.

## 4. Referências comparadas
- FreeShow Quick Lyrics: colagem única, grupos com `[Verse]`/`[Chorus]`, quebra por linhas vazias e limite de linhas por slide. <https://freeshow.app/docs/show>
- FreeShow Editing: texto colado atualiza os slides ao perder foco; slides separados por linhas vazias; editor permite dividir/juntar. <https://freeshow.app/docs/editing>
- Quelea: separa letras-fonte da sequência; arrastar/duplo clique/setas e Espaço envia o item ao vivo. <https://quelea-projection.github.io/docs/Song_sequences.html> e <https://quelea-projection.github.io/docs/Shortcuts_and_other_things_that_are_good_to_know.html>
- OpenLP: blocos V1/C1 etc. e ordem de versos separada; alerta para seções que não entram na sequência. <https://manual.openlp.org/songs.html>
- EasyWorship: edição nas abas Words/Slides, rótulo e texto por slide, Ctrl+Enter divide slide. <https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs>
- ProPresenter Reflow: dividir, combinar e revisar quebras com prévia. <https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter>
- As referências são usadas como padrão de comportamento. Nenhum código, ícone ou texto protegido será copiado.

## 5. Escopo protegido
Somente ManualSyncTab, lógica de cartões, área `p-lyrics` no controle, RegisterHelp, testes diretamente ligados e documentação. Próxima Música, player, Offline, Pedidos, Bíblia, temas, navegação e integração Holyrics compartilhada permanecem fora do diff.

## 6. Status da implementação
**Planejada/Em andamento.** O backup está criado; a causa foi confirmada. Só declarar concluído depois de build Windows, testes do builder com a letra da captura, Playwright remoto, Help coverage, diff e artefatos.