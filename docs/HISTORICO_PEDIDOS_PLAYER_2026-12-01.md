# Histórico — Pedidos, próxima música e sincronização salva (01/12/2026)

## Evidência inicial
- Captura do usuário: `image(20261201-045451).png`.
- Ao preparar um pedido e clicar em Tocar a próxima, o rodapé do player mostrou `Erro ao carregar o player: Index was outside the bounds of the array.`.
- A miniatura ainda mostrava `Tua presença`, enquanto os campos mostravam intérprete `3AM` e título `3AM, Cry - Su Contacto (Videoletra)`.
- A interface também mostrava `Letra sincronizada preparada (69 frases). Confira e clique em Salvar cadastro.`. A frase era produzida por `UseCatalogLyrics_Click`: tratava-se de sugestão sincronizada de catálogo em rascunho, não prova de sincronização salva. A redação foi corrigida para deixar isso explícito.

## Decisões do usuário
- Prioridade: se o pedido tem sincronização salva válida, tocar próxima deve iniciar vídeo e letra juntos, automaticamente, sem ação manual.
- Preservar o que já funciona; não redesenhar outras abas; criar backup antes de alterar.
- Sincronização salva deve ficar marcada e protegida; conferência deve abrir edição apenas em rascunho.
- Atualizar a Ajuda em mudanças significativas; alterar o controle remoto apenas se necessário.

## Implementação
1. Backup criado em `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d` antes das alterações de código.
2. `LoadVideoAsync` aceita `autoplay`; botão Tocar a próxima chama com `autoplay: true`, enquanto abrir link manual e histórico preservam o comportamento anterior.
3. O preparo do pedido compara Biblioteca e arquivo permanente juntos; só usa equivalência se houver uma única ficha distinta por VideoId.
4. Snapshot de reprodução preserva TrackName, Artist e Composer da ficha salva, sem substituí-los pelo título do YouTube.
5. Editor e histórico foram isolados do caminho crítico do player; exceções são registradas com etapa e stack trace.
6. Checkbox `Usar sincronização salva` fica marcado e desabilitado quando a sincronização está ativa. `Conferir / editar esta sincronização` libera rascunho sem interromper a reprodução. Salvar aplica alterações; Cancelar descarta.
7. Sugestões sincronizadas de catálogo são identificadas como não salvas. Ajuda atualizada.

## CI e artefatos
- Run #1425: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309 — SUCCESS.
- Commit final da implementação: `16ea5a140cc0536b118ad966c39018b75cfaac83`.
- Jobs `cloud-worker-tests` e `build`: SUCCESS.
- Portable: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309/artifacts/15455437697
- Windows x64: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309/artifacts/15455018487
- Instalador: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309/artifacts/15455990012

## Limites e próximos testes
- A origem exata do `IndexOutOfRangeException` da captura não foi provada. Se persistir, o novo log deve trazer etapa e stack trace.
- A CI não executa o player real do YouTube nem a sincronização real com os pedidos e dados locais do usuário.
- Testar no PC: pedido com VideoId exato sincronizado; gravação diferente com única ficha equivalente; caso ambíguo; autoplay e avanço automático dos cues; checkbox protegido; conferência/edição em rascunho; salvar e cancelar.
- Não alterar outras áreas enquanto não houver evidência de falha.

