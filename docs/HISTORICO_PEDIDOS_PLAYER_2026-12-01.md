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


## 01/12/2026 — Correção definitiva do carregamento automático de letras sincronizadas
- **Evidência nas novas capturas:** ao preparar pedidos e tocar a próxima, a interface exibia `Letra sincronizada no catálogo: ...`, mas o player informava `YouTube tocando. Nenhuma letra sincronizada foi carregada.` e a prévia permanecia em `Aguardando a próxima frase...`.
- **Causa confirmada no código:** `LoadVideoAsync` só convertia resultados `LyricsAvailability.Library` em cues de reprodução. Resultados `LyricsAvailability.Synced` do LRCLIB eram exibidos como sugestão (`UseCatalogLyricsButton`) e não eram copiados para `_currentVideo.Cues` / `_cues`, que é a lista consumida pelo temporizador de projeção. Na carga direta de YouTube, o caminho de carregamento também não chamava o resolvedor do catálogo; a verificação posterior apenas mostrava o resultado.
- **Correção:** o carregamento compartilhado consulta a prévia já preparada para Pedidos/Próxima ou consulta biblioteca/catálogo para link direto. Uma sincronização de catálogo só é aplicada automaticamente se vier temporizada (2+ cues), com título identificado e intérprete/versão confirmados (`ArtistMatches`). Os cues entram no mesmo `_cues` que o timer usa para projetar; não é necessário buscar, confirmar ou importar manualmente outra vez.
- **Todos os caminhos:** Pedidos → Preparar próxima → Tocar a próxima; Próxima música → Preparar → Tocar a próxima; Carregar YouTube diretamente. O controle remoto usa a mesma rotina `LoadVideoAsync` ao mandar tocar uma faixa; o texto de retorno da verificação remota também foi ajustado para indicar quando a sincronização já será aplicada automaticamente.
- **Proteção contra letra errada:** correspondência ambígua, letra sem tempos ou catálogo sem confirmação do intérprete não é aplicada automaticamente. Nesses casos a sugestão continua disponível para conferência. Quando a sincronização do catálogo é carregada, o controle aparece como `Usar sincronização do catálogo`, marcado e protegido; `Conferir / editar esta sincronização` abre o rascunho. Desmarcar para suspender exige entrar na conferência. Salvar cadastro grava explicitamente a revisão; a ficha original não é substituída apenas por carregar o vídeo.
- **Metadados:** intérprete e título existentes não são sobrescritos. Metadados sugeridos do catálogo só preenchem campos vazios.
- **Projeção:** os cues são entregues ao motor antes do player iniciar quando a consulta está pronta; se a busca termina depois do início do vídeo, a mesma rotina adota os cues e alinha a frase à posição atual. Falhas no painel de edição são isoladas e não devem bloquear o motor de projeção.
- **Ajuda:** `MainWindow.Help.cs` atualizada para documentar o comportamento em Carregar YouTube, Pedidos, Próxima música e controle móvel.
- **Regressão:** `tests/csharp_lint.py` agora exige que Carregar YouTube consulte o catálogo, que a prévia preparada entre no motor de cues, que o resultado LRCLIB confirmado seja aplicado e que a UI diferencie catálogo de ficha salva.
- **Backup imediatamente anterior a esta correção:** `backup/pre-auto-catalog-playback-sync-2026-12-01-5fb36e3` (commit `5fb36e3dba70859408a8f0607e4be2485a118bca`). Backup anterior também preservado: `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d` (commit `d057b0df050dd988e9fc206022a834cbd3d9b202`).
- **Commits desta rodada:** implementação principal `c614b755ef8f9d91b431183bee7b89212c67b343`; ajuda `0603e1d48adccdaba79fbc34ef23ac453fdf4010`; isolamento das falhas de UI e retorno do controle remoto `dd96cfa11c056436344348ff83ff55b12a6a49e7`.
- **CI final #1430:** SUCCESS — run `46685071079`, commit `4aa3ce2b470cafbc2e3647899c7ae122eb6e63e7`. Jobs `cloud-worker-tests` e `build` SUCCESS. Continuidade, testes offline, cobertura da Ajuda, C# estático, Worker, formulário público, controle móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador passaram. A falha intermediária #1427 foi apenas o teste de texto da Ajuda; corrigida e validada em #1430.
- **Artefatos #1430 publicados e verificados como não expirados:** Portable ID `15507168825`; Windows x64 ID `15509490138`; Instalador ID `15510030202`. Links: [Portable](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15507168825), [Windows x64](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15509490138), [Instalador](https://github.com/jabesguitar/Lyravoxen/actions/runs/46685071079/artifacts/15510030202).
- **Teste real pendente:** a CI não reproduz a conta/sessão real do YouTube nem o conteúdo dos pedidos do usuário. Após a compilação final, validar uma faixa sincronizada em Pedidos, uma em Próxima música e uma pelo botão Carregar YouTube. O teste é apenas para confirmar a integração no PC; a correção do caminho de código não depende de ação manual de buscar/confirmar letra.
- **Escopo protegido:** não redesenhar Bíblia, Holyrics, biblioteca offline, formulários, layout global ou outras abas. Não alterar a página do controle remoto além da mensagem de status, pois ela já aciona o mesmo caminho de reprodução.
- **Etapa atual:** implementação e CI #1430 concluídas; a versão portátil está publicada. Falta somente o teste operacional no PC com uma faixa de Pedidos, uma da Próxima música e um link direto. Não é necessário buscar ou confirmar a letra manualmente; o teste serve para verificar a projeção real.
