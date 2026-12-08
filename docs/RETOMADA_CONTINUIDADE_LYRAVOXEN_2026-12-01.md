> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

# Lyravoxen — Retomada de continuidade
**Atualizado em:** 01/12/2026  
**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`

## Regra obrigatória para qualquer nova conversa ou agente
Antes de alterar código, consultar nesta ordem:
1. Este arquivo (`docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md`) — entrada rápida e limites de escopo.
2. `RETOMADA_ATUAL.md` — estado operacional mais recente, CI, pendências e próxima ação.
3. `MEMORIA_CONTINUA.md` — cronologia completa; procurar o último registro datado.
4. O histórico temático indicado abaixo, somente se a tarefa envolver aquela área.
5. Conferir o HEAD real da branch e a CI mais recente. Não confiar somente neste texto se o repositório avançou.

**Não começar do zero, não refazer etapas concluídas e não presumir que uma sugestão foi aprovada.** Diferenciar pedido confirmado do usuário, proposta técnica, implementação, CI e teste físico. Não declarar concluído o que não foi validado.

## Pedido e regra funcional confirmada pelo usuário
Restaurar o comportamento anterior de **Pedidos → preparar próxima → Tocar próxima → Ao Vivo**:
- Ao preparar um pedido, procurar primeiro a sincronização salva do VideoId exato.
- Se não houver, aceitar somente uma ficha sincronizada única e inequívoca por título/intérprete.
- Ao tocar, carregar os tempos e projetar automaticamente, sem obrigar o operador a pesquisar ou confirmar de novo.
- Com sincronização salva ativa, título/intérprete e busca ficam protegidos no computador.
- Se a letra estiver errada, o operador pode desmarcar **Usar sincronização salva**, procurar outra versão e restaurar a anterior enquanto não salvar a substituta.
- Não associar letras quando a correspondência for ambígua, sem tempos ou apenas sugestão externa não salva.
- A ficha original da Biblioteca/arquivo não pode ser alterada pelo reaproveitamento temporário.

## Estado confirmado antes desta etapa
- Commit base: `679bf7abcb996377b3fc52849b6e51703c8ea214`.
- Backup da base: `backup/pre-continuity-remote-help-2026-12-01-679bf7a`.
- Backup anterior: `backup/pre-request-auto-sync-restore-2026-12-01-18ef238`.
- A correção desktop injetou a prévia salva em `_nextLyrics`) na preparação do pedido e atualizou `UpdateLyricsEditorAvailability()` após carregar cues.
- **CI #1414 aprovada** para o commit `679bf7a`: execução `46576391157`; jobs `cloud-worker-tests` e `build` concluídos com sucesso. Isso valida a etapa desktop anterior, não a etapa de Controle remoto descrita abaixo.

## Atualização desta etapa — Controle remoto e documentação
Escopo estritamente limitado a:
- Controle remoto: ao preparar um pedido diretamente no celular, passar a sincronização salva inequívoca para a próxima faixa imediatamente.
- Controle remoto: informar visualmente quando há sincronização salva pronta; nesse caso não exibir o fluxo de confirmação como se fosse uma sugestão ainda não salva.
- Pedidos no celular: sinalizar sincronização pronta antes de preparar.
- Ajuda do celular e Ajuda do computador: explicar que não é preciso Verificar/Confirmar quando o estado indicar sincronização salva pronta.
- Testes estáticos: proteger esses contratos de regressão.
- Atualizar este arquivo, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.

Não redesenhar o Controle remoto, não alterar rotas/protocolo HTTP, PIN, QR code, áudio, projeção, comandos Bíblia, biblioteca offline, Worker, formulário público, player YouTube, integração Holyrics ou lógica de fila que não seja necessária à preparação direta do pedido.

## Históricos temáticos de referência
- Pedidos e sincronização: `docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md`.
- Cadastro de letras: `docs/HISTORICO_CADASTRO_LETRAS.md`.
- Bíblia: `docs/HISTORICO_BIBLIA.md`.
- Ajustes de blocos/projeção: `docs/HISTORICO_AJUSTE_BLOCOS_PROJECAO_2026-11-30.md`.
- Histórico cronológico legado: `HISTORICO_LYRAVOXEN_8.md`.

## Checklist obrigatório antes de encerrar a etapa
- [ ] CI da revisão atual concluída com sucesso (jobs Worker e build). A execução #1416 (`46577292871`) verifica `d8272b8`; conferir também a execução acionada pelo commit posterior `4325bf1`.
- [ ] Verificar Portable/instalador gerados pela mesma execução da CI atual.
- [ ] Teste no PC: pedido com VideoId igual a uma ficha sincronizada.
- [ ] Teste no PC: outra gravação, mas título/intérprete correspondem a uma única ficha.
- [ ] Teste no PC: duas fichas possíveis não devem projetar automaticamente.
- [ ] Teste no PC: desmarcar sincronização libera a correção sem apagar a ficha original.
- [ ] Teste no celular: preparar pedido com sincronização salva mostra estado pronto e toca/projeta automaticamente.
- [ ] Teste no celular: pedidos ambíguos/sem tempos não são anunciados como sincronizados.
- [ ] Confirmar que Bíblia, Holyrics, player, fila, biblioteca offline e formulário público continuam funcionando.

## Próxima ação
Consultar a CI mais recente da branch, concluir somente os testes relacionados à mudança e atualizar este arquivo, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` com o resultado real. Não fazer refatorações gerais nem reabrir áreas já aprovadas.


## 01/12/2026 — Revisão do relatório de execução e capturas
- Revisado o arquivo `Texto colado(10).txt` e as três capturas fornecidas pelo usuário.
- Relatório detalhado: `docs/REVISAO_RELATORIO_EXECUCAO_2026-12-01.md`.
- Achados: timeout Holyrics de 8 s; duas ocorrências de `No presentation available`; consultas de capítulos repetidas; faixa `- Videoletra — Tua presença` sem cues e sem cópia offline correspondente no momento do diagnóstico; possível metadado extraído incorretamente a confirmar; ToolTip do rodapé do Cadastro de letras aparece estreito na captura e precisa ser reavaliado sem hover.
- Comportamentos corretos: validação do capítulo 100 para 1 Timóteo (limite 1–6), inicialização, controle remoto, backups e projeções bíblicas bem-sucedidas. A prévia Almeida 1911 versus saída ARC está explicitamente identificada e não foi classificada como bug.
- **Nenhum código alterado** nesta revisão. Pendentes reprodução dos problemas e teste manual com Holyrics e a faixa mencionada.
- Build correspondente: Windows build #1418 SUCCESS no HEAD `c77cc57dfe026043be18845a98c531752167e873`; jobs Worker e build SUCCESS; Portable/Windows x64/instalador publicados.

## 01/12/2026 — Pré-registro: erro ao tocar pedido preparado e sincronização salva
- **Pedido do usuário:** após clicar em “Preparar para a próxima” em Pedidos e depois “Tocar a próxima”, o aplicativo mostra abaixo do player `Erro ao carregar o player: Index was outside the bounds of the array.`. O usuário solicita backup antes de qualquer alteração, preservação de todas as funções boas, atualização da Ajuda quando houver mudança significativa e revisão do Controle remoto somente se necessário.
- **Prioridade funcional confirmada:** quando o pedido tiver sincronização salva válida, o clique em “Tocar a próxima” deve iniciar o vídeo e a letra sincronizada em conjunto, automaticamente, sem busca, confirmação ou marcação manual. Correspondência deve ser pelo VideoId exato; se for outra gravação, somente ficha única e inequívoca por título/intérprete. Ambiguidade nunca aplica letra.
- **Checkbox:** o usuário reporta que “Usar sincronização salva” aparece desmarcado/ativo quando esperava a sincronização marcada por padrão. Deseja estado padrão marcado e uma ação explícita de conferência que permita abrir edição quando necessário, sem apagar nem modificar a ficha original. O desenho final desta segunda ação deve manter a reprodução salva segura; validar a UX atual antes de implementar.
- **Evidência:** captura do usuário `image(20261201-045451).png`, resolução 1366×768. Player mostra miniatura “Tua presença”; campos exibem intérprete `3AM` e título `3AM, Cry - Su Contacto (Videoletra)`; mensagem inferior literal `Erro ao carregar o player: Index was outside the bounds of the array.`; status superior informa letra sincronizada preparada com 69 frases, ainda pedindo “Confira e clique em Salvar cadastro”.
- **Backup criado antes do código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, apontando para `d057b0df050dd988e9fc206022a834cbd3d9b202`.
- **Auditoria inicial:** fluxo relevante em `MainWindow.Requests.cs` (`PrepareRequestAsNext`), `MainWindow.NextLyrics.cs` (`PrepareNextForRemote`/`GetPreparedLyricsPreviewForPlaybackAsync`), `MainWindow.xaml.cs` (`LoadVideoAsync`), `MainWindow.LinkLyrics.cs` (checkbox `SavedLyricsEnabledBox`) e `MainWindow.LyricsEditor.cs` (montagem de cartões). O código tenta injetar uma prévia de ficha salva ao preparar o pedido e depois copiar cues para um snapshot temporário, mas a reprodução falha durante `LoadVideoAsync` com uma exceção sem stack trace exibida.
- **Limite diagnóstico:** o catch atual em `LoadVideoAsync` mostra apenas `ex.Message`; sem stack trace não é possível atribuir com segurança o IndexOutOfRange a um método específico. Não inventar causa. Próxima implementação deverá registrar a exceção completa e a etapa exata, e isolar falha secundária de atualização do editor para que ela não impeça a abertura do player.
- **Escopo planejado (mínimo):** corrigir e testar somente preparação/tocar próxima e aplicação da ficha sincronizada; estado/UX da opção de conferência; logging/isolamento do erro durante carregamento; atualizar Ajuda e testes diretamente ligados. Controle remoto só será alterado se a auditoria mostrar que usa o mesmo caminho defeituoso ou se a mesma regra funcional precisar ser refletida no celular.
- **Proteções:** não alterar Bíblia, Holyrics, layout global, player fora do caminho necessário, biblioteca offline, formulário público, outras abas ou recursos aprovados. Não mesclar em `main`. A ficha fonte não pode ser modificada pelo snapshot de reprodução.
- **Etapa:** diagnóstico e backup concluídos; pré-registro feito antes do código. Implementação e testes ainda não iniciados. Não declarar o erro resolvido até build e teste real com pedido sincronizado.

## 01/12/2026 — Correção do fluxo Pedidos → Tocar a próxima e conferência da sincronização
- **Backup anterior ao código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, commit-base `d057b0df050dd988e9fc206022a834cbd3d9b202`. Backup verificado e preservado.
- **Pré-registro antes da implementação:** commit `a854e757ddb4df0065f272653327f40c5efabfbe` em `feature/lyrics-structure-fast-sync` e atualização de `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, `docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md` e histórico de Pedidos.
- **Implementação principal:** `f0fcba25e562c2fc819ddd646e1bb1d5e6a96b54`; correção da Ajuda e metadados: `0fc49c2f1f4c640b971a5f1f045f145d29439b74`; proteção final do estado desabilitado e correção do escopo `reviewMode`: `18d72c003e8c6fd1ca2dba4e60a01056fff3fd15` e `16ea5a140cc0536b118ad966c39018b75cfaac83`.
- **Tocar a próxima:** `LoadVideoAsync` ganhou parâmetro opcional `autoplay`; o botão principal de tocar próxima e o caminho de fallback online chamam com `autoplay: true`. O HTML do player recebe `autoplay` e executa `playVideo()` quando o YouTube sinaliza `onReady`. Carregamento manual por link e histórico mantêm o comportamento anterior (sem autoplay).
- **Pedidos e correspondência:** ao preparar um pedido, as fichas equivalentes da Biblioteca e do arquivo permanente agora são consideradas em conjunto, deduplicadas por VideoId; somente uma correspondência única é aplicada. Mais de uma ficha distinta é registrada como ambígua e não recebe tempos automaticamente.
- **Metadados:** quando uma ficha salva equivalente é reutilizada, título, intérprete e compositor da ficha salva prevalecem sobre o título bruto do vídeo do YouTube, evitando substituir os metadados cadastrados pelo usuário.
- **Falha IndexOutOfRange:** o carregamento registra etapa e exceção completa via `AppLog.Error`. Atualização visual do editor e atualização do histórico foram isoladas para que falhas secundárias não impeçam o player de receber o vídeo e os cues já carregados. A chamada redundante de atualização de direitos antes do carregamento de cues foi removida. **A origem exata da exceção vista na captura ainda não está confirmada**; se persistir, o relatório agora deve conter stack trace e etapa.
- **Sincronização salva / conferência:** `Usar sincronização salva` fica marcada e desabilitada enquanto a sincronização está ativa e protegida. A nova caixa `Conferir / editar esta sincronização` libera o editor em rascunho sem suspender os cues do Ao Vivo. As alterações só substituem a ficha após Salvar cadastro; Cancelar restaura a versão salva. Durante um rascunho não salvo, a sincronização não pode ser suspensa acidentalmente.
- **Sugestões de catálogo:** o status agora diz explicitamente `Sugestão sincronizada do catálogo ... Ainda não está salva`, distinguindo sugestão externa de ficha sincronizada salva.
- **Ajuda:** `MainWindow.Help.cs` atualizada com o fluxo de reprodução automática, proteção da sincronização salva e modo Conferir/editar.
- **Controle remoto:** nenhum código do controle móvel foi alterado porque o caminho corrigido é o `LoadVideoAsync` acionado pelo botão desktop; os testes existentes do controle remoto continuaram aprovados na CI.
- **CI final:** Windows build #1425 — SUCCESS, run `46581842309`, commit `16ea5a140cc0536b118ad966c39018b75cfaac83`. Jobs `cloud-worker-tests` e `build` SUCCESS. Verificações estáticas C#, cobertura da Ajuda, serviço offline, Worker, formulário público, página móvel, compilação WPF, motor nativo, timeline, portable, Windows x64 e instalador concluídos.
- **Artefatos publicados (não expirados na verificação):** Portable ID `15455437697`; Windows x64 ID `15455018487`; Instalador ID `15455990012`. Links no run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46581842309.
- **Tentativa intermediária:** run #1422 falhou somente no teste estático da Ajuda por uma frase de orientação que deixou de conter a expressão exigida; texto corrigido em `0fc49c2f1f4c640b971a5f1f045f145d29439b74`. Run #1424 foi cancelado durante a atualização seguinte; run #1425 é a validação final aprovada.
- **Teste manual ainda pendente:** no PC do usuário, selecionar em Pedidos uma música cujo VideoId exato tenha sincronização salva; clicar Preparar para a próxima e depois Tocar a próxima. Confirmar que vídeo e letra iniciam juntos, que a caixa Usar sincronização salva aparece marcada/desabilitada e que Conferir/editar abre o rascunho sem interromper a reprodução. Repetir com uma gravação diferente que tenha uma única ficha equivalente e com caso ambíguo.
- **Se o erro IndexOutOfRange reaparecer:** gerar o Relatório/Diagnóstico depois da falha e enviar o log completo; agora a etapa e o stack trace devem identificar o método. Não adivinhar a causa nem alterar outras abas.
- **Escopo preservado:** Bíblia, integração Holyrics, biblioteca offline, formulário público, layout global e outras abas não foram redesenhados. Não houve merge em `main`.
- **Etapa atual:** implementação e CI concluídas; aguarda validação manual do usuário com um pedido real sincronizado. Não declarar o fluxo validado em ambiente real até esse teste.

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

## 01/12/2026 — Auditoria da compilação #1431
## 01/12/2026 — Estado após auditoria da CI #1431
- **HEAD:** `5ba79906a17b5a3ddd602b445bff48e3fe813a44`; CI #1431 SUCCESS nos jobs `cloud-worker-tests` e `build`. A alteração funcional entrou na #1430 (`4aa3ce2`); #1431 registra continuidade e recompila o mesmo código.
- **Evidência antiga:** capturas 12:36/12:38 e relatório 12:43:42 foram produzidos antes da #1430 (12:56:10–13:01:03); o relatório informa executável compilado às 05:28. Portanto, mostram falha da versão antiga, não teste da correção #1430/#1431.
- **Portable #1431:** artefato ID `15509735916`. Windows x64 ID `15510310817`; instalador ID `15510195970`. [Execução #1431](https://github.com/jabesguitar/Lyravoxen/actions/runs/46686243055).
- **Auditoria do código:** Pedidos/Próxima entregam a sincronização salva ao caminho comum; Carregar YouTube consulta o resolvedor; cues confirmados alimentam `_cues`; associação ambígua ou versão sem intérprete confirmado não é aplicada. Ajuda PC/celular já documenta o fluxo.
- **Pendência única:** teste físico no Portable #1431 com uma faixa de Pedidos, uma de Próxima música e um link direto. Apenas tocar/rolar; não usar Buscar letra/Confirmar letra/Salvar para fazer a sincronização funcionar. Conferir se as frases avançam no painel/telão.
- **Suspeita não confirmada:** nas capturas, artes/vídeos “Sinceridade” e “Eu sonhei” aparecem junto de metadados “Paulo e Silas” e “Calmaria”. Sem URL/VideoId não é possível provar associação errada.
- **Se falhar:** enviar o Relatório produzido na #1431, o VideoId/link exato e o caminho utilizado. Até então: CI aprovada; validação física pendente. Nenhum código nem área protegida foi alterado nesta auditoria.

## 01/12/2026 — Etapa visual após sincronização automática aprovada
## 01/12/2026 — Ajustes compactos de layout (em validação)
- Usuário confirmou sucesso dos três caminhos de sincronização automática. Não alterar lógica funcional.
- Mudança somente em MainWindow.xaml: remover cabeçalhos redundantes de Ao vivo, Biblioteca Offline e navegador de Próxima música; elevar comandos; ampliar botões; usar área inferior da Próxima música para prévia ligada aos elementos atuais; Biblioteca primeiro e Histórico segundo; caminho de armazenamento abaixo do botão em fonte pequena.
- Nomes de controles e eventos preservados. Ajuda/controle remoto sem mudança funcional necessária.
- Status: aguardar CI antes de distribuir. Próxima ação: validar aparência no Windows.

## 01/12/2026 — Execução do layout aprovado
## 01/12/2026 — Layout aprovado, execução em validação
- Prévia visual aprovada pelo usuário.
- Aplicado somente ajuste XAML: Ao vivo sem tab fantasma e prévia ampliada/mais alta; Próxima música sem faixa sob o navegador, com prévia transferida para o espaço inferior da coluna esquerda; Biblioteca Offline com espaçamento vertical reduzido e caminho da pasta compacto.
- Lógica funcional e handlers mantidos. Não alterar player, sincronização, pedidos, navegador, biblioteca persistida, Bíblia, Holyrics ou controle remoto.
- Status: aguardando CI Windows. Próximo passo: verificar CI e depois solicitar conferência visual do usuário.
## 01/12/2026 — Implementação inicial da navegação lateral compacta (aguardando CI e teste visual)
- **Ponto de partida:** Windows build #1434, commit-base `9822ed930cba3b2c7bb9914ded4c62d301eae6ec`, branch `feature/lyrics-structure-fast-sync`.
- **Backup pré-layout criado:** `backup/pre-unified-layout-2026-12-01-9822ed9`, apontando para o commit-base #1434.
- **Pedido confirmado pelo usuário:** aplicar layout sem alterar funcionalidades; preservar as áreas grandes de reprodução, pesquisa/navegador, grade de blocos, prévias e projeção. Navegação das abas deve ficar na lateral esquerda, em botões menores, sem uma segunda barra de navegação acima/abaixo. Manter identidade azul-marinho/ciano. Na aba Próxima Música, manter YouTube/Google/Letras na lateral esquerda junto aos controles, mantendo navegador grande e prévia abaixo. Na aba Ao Vivo, retirar visualmente Escolher fundo e Abrir projeção própria, por não estarem em uso.
- **Arquivos alterados nesta etapa:** `src/Lyravoxen.Desktop/MainWindow.xaml` e `src/Lyravoxen.Desktop/MainWindow.Help.cs`. Nenhum arquivo de lógica C#, serviço, player, sincronizador, banco, API, protocolo remoto ou Worker foi alterado.
- **Navegação:** WorkspaceTabs mudou de TabStripPlacement Top para Left; largura de faixa lateral definida em 142 px; altura mínima dos botões 43 px; cantos reduzidos e fonte do estilo compactada. Ícones dos cabeçalhos foram reduzidos de 29 para 22 px. A faixa lateral reduz a largura total disponível em 142 px; as áreas internas de conteúdo existentes foram mantidas sem alteração de proporção/estrutura, e a aba Próxima Música continua com coluna do navegador em estrela ocupando o restante.
- **Ao Vivo:** botão Escolher fundo removido do XAML. Botão Abrir projeção própria ficou Visibility=Collapsed para preservar referência/event handler existente sem exibi-lo. A rotina de projeção e os comandos de sair/encerrar música não foram alterados. Rótulo vazio PROJEÇÃO retirado da barra. URL, carregar YouTube, tocar próxima, Holyrics, controle celular, diagnóstico, backup, pedidos, fixar e relatório mantidos.
- **Próxima Música:** atalhos existentes YouTube/Google/Letras permanecem na coluna lateral onde já estavam; somente estilo visual foi ajustado com cores de marca (YouTube vermelho, Google branco, Letras azul/amarelo). Navegador WebView2, BrowserTabs, busca, proteção, preparar/confirmar/verificar, prévia e handlers mantidos. Não foi feita alteração estrutural da grade ou do tamanho relativo das colunas.
- **Cadastro de Letras, Bíblia e Biblioteca Offline:** nenhum conteúdo funcional ou grade interna foi alterado nesta primeira passagem. A grade de blocos mantém o mesmo Grid 2.6*:1 e WrapPanel de cartões; a mudança de tabstrip lateral libera a navegação do topo e muda a área útil externa, que precisa ser validada visualmente em monitor real.
- **Tema e marca:** botão de tema reposicionado para canto inferior esquerdo, dentro da faixa da navegação; ícone do aplicativo reposicionado e reduzido para 38 px na região inferior da lateral. Confirmar visualmente que não sobrepõe abas nem a barra de reprodução offline.
- **Ajuda:** `MainWindow.Help.cs` atualizada para explicar navegação lateral, ausência visual dos comandos de projeção própria/fundo e preservação da área de pesquisa/prévia.
- **Preservação:** handlers e nomes x:Name existentes foram mantidos; o botão oculto de projeção própria não foi removido do code-behind porque a rotina de atualização ainda o referencia. Nenhum comportamento de reprodução, sincronização automática, projeção Holyrics, Bíblia, biblioteca offline, Pedidos ou controle remoto foi intencionalmente modificado.
- **Commits desta implementação:** navegação/ocultação dos comandos `236834676a3356930fa455ef3cd9fb26a4aabaae`; atalhos de sites `06d472897d7b74164e892403e613ec92c50eef6f`; remoção do rótulo de projeção `ef0bbbf440663a3ddb6c31e05a84809fc2f11aac`; Ajuda `f62b97d71f6019c1f73f78527ed740a4a395f2ed`; faixa lateral estreitada `398366cb7bfa308c4bd887e8d459e06510755253`.
- **Status honesto:** alterações registradas no GitHub; ainda não há confirmação de compilação nem de CI. Não distribuir nem declarar preservação funcional comprovada até Windows build/testes passarem. Após CI, validar visualmente especialmente Próxima Música (largura útil do navegador), Cadastro (área da grade), Ao Vivo (player/prévia), botão de tema e barra de reprodução offline.
- **Próxima ação:** conferir execução de CI disparada pelos commits; corrigir somente problemas de layout/compilação relacionados a esta etapa. Depois pedir ao usuário teste de abrir abas, tocar faixa, avançar letra, preparar próxima música, pesquisar nos três sites, abrir Bíblia/Biblioteca e confirmar que nada funcional regrediu.
## 01/12/2026 — Nova rodada de revisão visual com capturas reais (aguardando aprovação das prévias)
- **Capturas recebidas e analisadas:** Cadastro de Letras, Próxima Música, Bíblia e Biblioteca Offline (todas 1366×768). As capturas foram comparadas com o XAML atual da branch.
- **Regra reiterada pelo usuário:** trabalho exclusivamente estético. Não alterar reprodução, sincronização, projeção, seleção bíblica, armazenamento offline, pedidos, navegação do navegador, controle remoto, eventos, serviços ou APIs.
- **Cadastro de Letras:** preservar a área da grade (`Grid.ColumnDefinitions 2.6*:1*`, coluna lateral com `MinWidth=350`) e o `WrapPanel ItemWidth=272 / ItemHeight=170`; proposta é reduzir somente margens/intervalos excedentes no painel de comandos, mantendo a prévia e todos os controles.
- **Próxima Música:** preservar a coluna lateral atual (220 px) com preparação, busca, proteção, navegação, atalhos YouTube/Google/Letras e prévia inferior. Preservar a coluna `*` do navegador WebView2 como área dominante; não mover atalhos para a barra principal nem reduzir o navegador.
- **Bíblia:** manter proporções atuais de leitura, livros, capítulos e versículos; ajustar somente margens e preenchimento para evitar vazios sem reduzir áreas de leitura ou seleção.
- **Biblioteca Offline — problema identificado na captura e no XAML:** o seletor de pasta está em uma linha `Auto` acima do TabControl interno; isso empurra as abas Biblioteca/Histórico para baixo e cria desalinhamento em relação ao topo da navegação principal. Proposta pendente de aprovação: colocar seletor de armazenamento e abas internas na mesma faixa superior, com abas à esquerda e seletor à direita; conteúdo começa logo abaixo, ganhando altura útil. Manter os mesmos `TabItem`, controles, nomes e handlers.
- **Ao Vivo:** manter player, painel de sincronização e prévia em destaque; remover somente espaços vazios de WrapPanel e manter todos os comandos ativos. Os dois comandos já ocultados/retirados na etapa anterior continuam fora da interface conforme pedido.
- **Prévia atual:** foram produzidas imagens anotadas baseadas nas capturas reais, com regiões preservadas e áreas propostas para ajuste. São propostas visuais, não alteração de código. Arquivos entregues ao usuário como `Lyravoxen_previas_correcao_layout.zip` e imagens individuais.
- **Estado do código:** nenhuma alteração de XAML/C# nesta rodada de revisão; aguardando aprovação explícita das prévias antes de implementar a próxima correção.
- **Próxima ação:** receber aprovação/correções do usuário. Depois implementar somente XAML/layout, criar backup/commit, atualizar Ajuda, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e registro cronológico, e aguardar CI antes de recomendar instalação.
