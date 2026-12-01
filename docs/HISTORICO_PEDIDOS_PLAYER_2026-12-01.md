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

## 01/12/2026 — Auditoria das capturas contra a compilação #1431
- **Capturas analisadas:** a primeira mostra a arte/vídeo “Sinceridade” com os campos “Paulo e Silas — Alisson e Neide”; a segunda mostra “Eu sonhei” com os campos “Calmaria — Canção & Louvor”. Nas duas, o status abaixo do player diz “YouTube tocando. Nenhuma letra sincronizada foi carregada.” e a prévia fica em “Aguardando a próxima frase...”.
- **Cronologia verificada:** as capturas são de 12:36 e 12:38. O relatório anexado foi gerado às 12:43:42 e informa que o executável instalado havia sido compilado às 05:28. A CI #1430, que contém a correção automática, começou às 12:56:10 e terminou às 13:01:03. Logo, as capturas e o relatório são da versão anterior e não exercitaram o código corrigido.
- **Implementação de código na #1430:** commits `c614b755ef8f9d91b431183bee7b89212c67b343`, `0603e1d48adccdaba79fbc34ef23ac453fdf4010` e `dd96cfa11c056436344348ff83ff55b12a6a49e7`; HEAD validado `4aa3ce2b470cafbc2e3647899c7ae122eb6e63e7`. Jobs `cloud-worker-tests` e `build` concluídos SUCCESS.
- **CI #1431:** SUCCESS nos dois jobs, HEAD `5ba79906a17b5a3ddd602b445bff48e3fe813a44`, filho direto da #1430. O commit #1431 é documental; não contém alteração funcional adicional do player, mas recompila e empacota o código aprovado em #1430.
- **Artefatos #1431 conferidos como não expirados:** Portable ID `15509735916`; Windows x64 ID `15510310817`; instalador ID `15510195970`. Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/46686243055.
- **Auditoria do caminho atual:** `PrepareRequestAsNext` e `PrepareNextForRemote` entregam a prévia de letra salva à próxima faixa, priorizando VideoId exato e aceitando somente uma ficha equivalente inequívoca. `LoadVideoAsync` reutiliza a prévia preparada; no carregamento direto consulta Biblioteca/catálogo. Cues confirmados são inseridos em `_cues`, usado pelo motor temporal do Ao Vivo. A ficha original é preservada; correspondência ambígua, texto sem tempos e versão sem intérprete confirmado não são aplicados automaticamente.
- **Ajuda/controle remoto:** a Ajuda desktop já descreve Carregar YouTube, Pedidos, Próxima música e Conferir/editar. O controle remoto encaminha a faixa ao mesmo caminho comum de reprodução; nesta auditoria não apareceu necessidade de alterar protocolo, PIN, QR, fila ou layout remoto.
- **Alerta de metadados das capturas:** a arte/vídeo e os campos não parecem descrever o mesmo louvor nas duas imagens. Porém, não há URL/VideoId nem metadados completos visíveis para provar troca de faixa ou associação incorreta. Registrar como ponto a conferir, não como causa confirmada.
- **Leitura do relatório antigo:** para Calmaria, ele registra zero frases temporizadas, player state 2 e reprodução pretendida false. Isso confirma a ausência de sincronização naquele retrato da versão antiga; não prova falha da versão #1431.
- **Próximo passo obrigatório:** abrir o Portable #1431 e testar, sem buscar/confirmar/salvar letras novamente, (1) pedido preparado em Pedidos, (2) música preparada em Próxima música e (3) link direto pelo botão Carregar YouTube. Iniciar/rolar o vídeo e verificar avanço das frases no painel/telão. Usar Conferir/editar apenas se a letra associada for realmente a versão errada.
- **Evidência em caso de falha:** gerar Relatório já no Portable #1431, conferir se o build indicado é o atual, anexar o VideoId/link exato e dizer qual dos três caminhos foi usado. Sem esse teste, status permanece “CI aprovada; validação física pendente”.
- **Escopo preservado:** nenhuma alteração de código foi feita nesta auditoria; player, timeline, Holyrics, Bíblia, biblioteca offline, Worker, formulários, layout e comandos do controle remoto ficaram intactos. Não houve merge em `main`.

## 01/12/2026 — Ajustes estéticos compactos após sincronização aprovada
- Usuário confirmou que Pedidos, Próxima música e Carregar YouTube sincronizam e projetam automaticamente. Esta etapa não reabre a lógica funcional.
- **Ao vivo:** removidos os textos redundantes PAINEL AO VIVO, Reprodução, sincronização e projeção e CADASTRO DE LETRAS • WINDOWS. A barra de comandos sobe para imediatamente abaixo das abas principais; conteúdo e status ocupam a área liberada.
- **Biblioteca Offline:** removidos os títulos BIBLIOTECA OFFLINE e Histórico de vídeos e coleções de músicas em um só lugar. O botão de pasta permanece e o caminho aparece abaixo dele em fonte pequena. Subabas reordenadas: Biblioteca primeiro, Histórico de vídeos segundo. Controles, listas e handlers preservados.
- **Próxima música:** removido o título Navegador e prévia de pesquisa. Botões compactos ampliados. A área inferior do navegador agora exibe a prévia ao vivo vinculada a ProjectionPreviewText e NextProjectionPreviewText, sem duplicar o motor de projeção.
- **Escopo protegido:** nenhuma alteração no player, WebView2, sincronizador, fila, pedidos, dados persistidos, Bíblia, Holyrics ou controle remoto. Os nomes x:Name e handlers foram mantidos. Ajuda não alterada porque não houve mudança funcional.
- **Status:** XAML atualizado; aguardar CI. Após CI, usuário deve conferir visualmente os três espaços e reportar eventual controle oculto ou sobreposição.

## 01/12/2026 — Execução do layout aprovado pelo usuário
- Usuário aprovou a prévia composta das três abas. Escopo limitado a layout; não alterar funcionalidades.
- **Ao vivo:** removidos dois elementos vazios residuais ao fim do TabControl interno que causavam a aba fantasma “>>”. Prévia ampliada (MinHeight 350) e cabeçalho aproximado ao topo para reduzir espaço vazio, mantendo a mesma coluna/largura efetiva do player. Player e nomes ProjectionPreviewText/NextProjectionPreviewText preservados.
- **Próxima música:** removida a faixa de prévia que ficava abaixo do navegador. A prévia foi reposicionada na área inferior vazia da coluna esquerda, abaixo dos comandos, usando bindings existentes ProjectionPreviewText e NextProjectionPreviewText. BrowserTabs/WebView2 e todos os handlers de pesquisa/preparação/confirmar/verificar/proteção preservados.
- **Biblioteca Offline:** margens verticais e faixa de escolha da pasta compactadas para aproximar subabas do topo, mantendo caminho em fonte pequena abaixo do botão. Biblioteca e Histórico de vídeos, listas e eventos preservados.
- **Escopo protegido:** nenhuma alteração em player, sincronizador, fila, Pedidos, biblioteca persistida, Bíblia, Holyrics, projeção própria ou controle remoto. Apenas MainWindow.xaml e documentação.
- **Status:** alterações aplicadas; aguardar compilação Windows e validação de estrutura antes de distribuir. Após CI, usuário deve conferir as três abas.
