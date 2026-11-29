> **Protocolo de continuidade:** leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de continuar.

# Plano de remodelagem funcional — 29/11/2026

## 1. Pedido atual do usuário
- A captura da nova aba Estúdio de Letras foi rejeitada: continua confusa e difícil de operar, semelhante à versão anterior.
- Reconstruir a experiência de Cadastro de Letras novamente, do zero na camada visual/fluxo, usando as opções e referências anteriormente indicadas e novas comparações com projetos open source.
- Continuar a pesquisa de letras que o usuário já havia considerado funcional; não regredir nem substituir essa integração sem necessidade.
- Fazer os blocos funcionarem claramente para seleção e projeção; manter modo manual/automático e atalhos.
- Fazer a versão equivalente no controle remoto.
- Atualizar a Ajuda com os novos nomes e procedimentos.
- Preservar todas as áreas que já funcionam e não foram autorizadas para mudança.
- Gerar uma cópia/backup antes de alterar o que já foi feito.
- Na tela Ao vivo, manter somente os campos **Título da música** e **Intérprete**. O campo Autor/Compositor, acrescentado em commit anterior, não deve ser exigido nem aparecer na interface de pesquisa.

## 2. Auditoria da captura e do histórico
- A captura de 29/11 mostra o Estúdio com três sub-etapas navegáveis, metadados em três colunas, campo de busca separado, grande editor vazio e várias funções fora da área inicial. Mesmo com a intenção de simplificar, a experiência ainda exige que o operador entenda muitas áreas e troque de etapa.
- A aba Ao vivo na branch atual mostra os campos Intérprete, Autor/Compositor e Título da música.
- O commit cffb6ccfcffa744b4c0f17074d10ec1f3f9b5d38 (Separate composer, performer and song title fields in lyric editor, 16/11/2026) introduziu Autor/Compositor em MainWindow.xaml, acima dos campos Intérprete/Título.
- O código usa MusicComposerBox para manter metadados em LyricsEditorDraft, LibraryVideo, histórico e importação/exportação. A decisão de implementação é esconder/remover o campo da interface de operação, não apagar esse dado do modelo nem descartar autores trazidos por arquivos/catálogos.
- A busca LRCLIB já faz fallback para MusicTrackBox + MusicArtistBox quando o campo secundário de consulta está vazio. Portanto, a interface pode pesquisar diretamente com Título + Intérprete, sem exigir Autor/Compositor.
- Backup de código criado antes desta etapa: branch backup/pre-cadastro-rebuild-2026-11-29, SHA b0b1d25582753c13bac8ff884c1e50014fe6a7d0.
- CI #1118 (run 46222241004) concluiu success nos dois jobs. Artefatos: Windows x64 15294024787, portátil 15294621451, instalador 15293958390.

## 3. Pesquisa comparativa renovada
### Padrões que serão adaptados
- FreeShow Quick Lyrics: um campo de texto para colar a letra; rótulos [Verse], [Chorus] e outros criam grupos; opção de atribuição automática; máximo de linhas por slide. Lição: entrada em texto único e organização sem preencher cartão por cartão. Não copiar código GPL-3.0.
- ProPresenter Reflow Editor: editar texto linear e dividir/juntar slides por tecla/ação; ajustar quebras enquanto se vê a prévia. Lição: texto e resultado de projeção precisam estar próximos. Produto proprietário; somente padrão de uso.
- OpenLP: conteúdo de versos/refrão fica separado da ordem de exibição (ex.: V1 C1 V2 C1). Lição: repetir uma ocorrência por referência, sem copiar novamente a letra. Código GPL-3.0-or-later; não copiar sem compatibilidade formal.
- Quelea: editor de sequência permite adicionar/remover/reordenar seções por arrastar, duplo clique ou setas e conserva uma única definição por seção. Lição: sequência visual simples e reordenável. Projeto GPLv3; não importar código.
- Holyrics: biblioteca, descrição de slides, ordenação da sequência sem duplicar o texto e controle móvel; comentários podem ficar restritos à tela de retorno. Lição: operação em culto precisa ser direta e a ordem não deve obrigar a reescrever a letra.
- EasyWorship: modos Words/Slides, Ctrl+Enter para dividir slides, distinção entre salvar a cópia do roteiro e a biblioteca. Lição: divisão simples e salvamento explícito.
- WorshipTools Presenter: desktop preparado localmente continua funcionando sem internet; a versão móvel tem funções/níveis de acesso próprios. Lição: controle remoto precisa ser enxuto e a apresentação não pode depender de rede.
- SongSelect/CCLI: pesquisa e importação de letras sujeitas à licença; preservar número CCLI/copyright quando vierem na fonte. Não contornar autenticação ou direitos.
- Letras.mus.br: usar como referência de pesquisa manual; não fazer scraping ou extração automatizada proibida pelos termos.

### Fontes verificadas em 29/11/2026
- FreeShow Quick Lyrics: https://freeshow.app/docs/show
- FreeShow edição de texto/slides: https://freeshow.app/docs/editing
- FreeShow licenciamento: https://github.com/ChurchApps/FreeShow
- ProPresenter Reflow: https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter
- OpenLP Song Editor e ordem: https://manual.openlp.org/songs.html
- OpenLP licença: https://gitlab.com/openlp/openlp/-/blob/master/LICENSE
- Quelea sequência de músicas: https://quelea-projection.github.io/docs/Song_sequences.html
- Quelea repositório: https://github.com/quelea-projection/Quelea
- Holyrics recursos: https://holyrics.com.br/tips/features.html
- Holyrics tutoriais: https://holyrics.com.br/tutorial.php
- EasyWorship edição: https://help.easyworship.com/EditaSong.html
- WorshipTools Presenter: https://www.worshiptools.com/pt-br/presenter

## 4. Direção funcional desta implementação
Uma única bancada de trabalho, sem as três sub-etapas/telas internas navegáveis. Identificação e pesquisa, letra original, sequência, prévia e projeção devem ficar visíveis no mesmo contexto.
1. Identificação e pesquisa: apenas Título da música e Intérprete visíveis; um botão de busca LRCLIB usa esses dois campos. Preservar a pesquisa existente, resultados, prévia e as escolhas Usar letra + tempos e Usar texto para revisar.
2. Letra original: um campo amplo para colar/editar o texto. Uma ação primária Montar sequência divide o texto por parágrafos e reconhece rótulos explícitos. Ferramentas de fonte/arquivo ficam em Mais opções.
3. Sequência: lista visível ao lado da letra/prévia, agrupada por seção/ocorrência; selecionar um bloco deixa sua prévia evidente. Mover/repetir deve atuar sobre a ocorrência inteira, preservando seus slides.
4. Projeção: prévia grande e controles diretos Auto/Manual, anterior/próximo, projetar selecionado e marcar início. O clique em bloco no modo manual continua projetando pelo mecanismo existente.
5. Salvar: Salvar e Cancelar sempre visíveis; nenhuma alteração temporal pode persistir sem Salvar.
6. Avançado: Whisper local, timeline/nudges/ritmo, importação/exportação, fontes externas e sincronização entre computadores em painéis recolhidos. Não remover essas funções.
7. Controle remoto: manter apenas a área Letras; prioridade a prévia, Auto/Manual, anterior/próximo, projeção, salvar/descartar e operações de sequência úteis no telefone.
8. Ajuda: explicar a nova tela, busca por Título + Intérprete, seleção/projeção, sequência, marcação, atalhos, salvar/cancelar e controles no celular.

## 5. Proteção de escopo
Não alterar Próxima Música, player/transporte global, Biblioteca Offline, Pedidos, Bíblia, temas, navegação global, janela de projeção compartilhada ou integração Holyrics compartilhada. O campo interno de compositor permanece preservado em dados existentes/importados, embora não apareça como input na pesquisa.

## 6. Arquivos planejados
- src/Lyravoxen.Desktop/MainWindow.xaml: remodelar somente ManualSyncTab; na área Ao vivo, retirar a apresentação visual do campo Autor/Compositor, conservando o controle interno oculto para compatibilidade.
- src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs: só ajustar a origem da pesquisa, sincronização de estado ou seleção/projeção se a nova tela exigir; evitar reescrever parser/serviços sem teste de necessidade.
- src/Lyravoxen.Desktop/MainWindow.Help.cs: atualizar somente RegisterHelp.
- src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs e src/Lyravoxen.Desktop/Services/RemoteControlServer.cs: só área/HTML/estado p-lyrics.
- tests/Lyravoxen.TimelineTests/Program.cs, tests/js/phone.test.mjs, tests/help_coverage.py: testes diretamente relacionados.
- docs/ARQUITETURA_NOVO_CADASTRO_LETRAS.md, docs/PESQUISA_REFERENCIAS_CADASTRO_LETRAS.md, docs/STATUS_ATUAL_CADASTRO_LETRAS.md, MEMORIA_CONTINUA.md, RETOMADA_ATUAL.md, docs/HISTORICO_CADASTRO_LETRAS.md.

## 7. Critérios de aceite
- Um operador entende a ação seguinte sem trocar entre três abas internas.
- Só aparecem Título e Intérprete como campos de busca/identificação.
- A pesquisa conhecida como funcional continua disponível e continua aplicando letra sincronizada ou texto para revisar.
- Texto-fonte e sequência ficam acessíveis em uma mesma tela.
- Seleção em manual projeta o bloco; lista/atalhos mantêm sequência previsível.
- Repetir/mover preserva a ocorrência inteira.
- Edição de tempo continua não destrutiva até Salvar.
- Cancelar restaura o último cadastro sem comandar o player.
- As funções avançadas continuam acessíveis, mas recolhidas.
- Área Letras remota e Ajuda correspondem ao comportamento novo.
- CI Windows, timeline, Help coverage, C# static, Worker, Playwright e três artefatos completam com sucesso.
- Diff comprova que todas as áreas protegidas permaneceram intactas.
- Testes manuais com música/projetor/Holyrics permanecem identificados como pendentes até execução real.

## 8. Classificação das decisões
- Pedido do usuário: reconstruir do zero a experiência do Cadastro de Letras; pesquisa deve continuar funcional; controle remoto e Ajuda; preservar o que funciona; somente Título e Intérprete visíveis na pesquisa.
- Decisão do usuário: ocultar Autor/Compositor na interface da área Ao vivo/pesquisa.
- Decisão técnica de preservação: manter o valor de compositor em dados importados/salvos, sem input visível, para não apagar metadados antigos.
- Direção técnica executável: bancada de uma página, texto-fonte + sequência + prévia simultâneos e recursos avançados recolhidos. Esta composição implementa o pedido amplo de remodelagem, mas detalhes visuais continuam sujeitos à validação do usuário.
## Resultado da implementação inicial — 29/11/2026

- Backup backup/pre-cadastro-rebuild-2026-11-29 preserva o estado anterior.
- ManualSyncTab foi substituída por uma bancada de uma página; não há mais três sub-abas internas.
- Campos visíveis na bancada e na aba Ao Vivo ficaram restritos a Título e Intérprete. Autor/Compositor permanece em controles ocultos para preservar metadados antigos/importados.
- A busca principal foi ligada ao fallback LRCLIB por Título + Intérprete; a pesquisa alternativa continua em Mais opções.
- RegisterHelp foi reescrita para refletir a nova bancada.
- Remote Letras: a marcação de início do bloco selecionado foi adicionada como ação explícita; o comando exige bloco selecionado e música em reprodução, e a marcação fica no rascunho.
- Testes adicionados/atualizados para cobrir marcação remota; CI ainda pendente nesta etapa.

## Estado compacto desta implementação
Ver [STATUS_ATUAL_CADASTRO_LETRAS.md](STATUS_ATUAL_CADASTRO_LETRAS.md). Código alterado, novo CI pendente e teste manual com Holyrics/projetor a ser feito pelo usuário.


## Validação CI #1148
## CI #1148 — validação concluída
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46225101430
- Commit validado: 71c9add2e0b60a4ada9ced01d49d760e37332220.
- Jobs cloud-worker-tests e build: SUCCESS.
- Continuidade: SUCCESS; serviço de mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok, 0 falhas; formulário público: 25 ok, 0 falhas; Playwright mobile: 124 ok, 0 falhas.
- Windows: motor nativo Rust, Build WPF, Test cue timeline, ZIP portátil, upload Windows x64, upload portable, criação e upload do instalador: SUCCESS.
- Artefatos: Windows x64 15296001299 (86,692,378 bytes); portable 15296225365 (86,686,360 bytes); installer 15295762465 (61,828,824 bytes).
- O primeiro Playwright da rodada #1147 teve uma única falha por manter uma expectativa antiga de exibir Autor/Compositor no telefone. A asserção foi corrigida para exigir somente intérprete e a reexecução #1148 passou com 124/124.
O teste manual com música real/projetor/Holyrics continua pendente para 30/11/2026.


## 29/11/2026 — Terceira rodada: tornar blocos visíveis e operação imediata
- **Pedido do usuário:** na captura real da bancada única, a lista de blocos para selecionar não aparece; as setas esquerda/direita e o mouse não permitem percorrer a sequência de modo confiável; o espaço da prévia está excessivamente horizontal e pequeno; deseja prévia mais próxima de um quadrado e controles laterais. Pediu execução completa, Ajuda atualizada, equivalente remoto quando pertinente e proteção de todas as áreas funcionais.
- **Evidência da captura:** a letra está preenchida e a prévia mostra texto, mas o espaço esperado para os cartões não está visível. O expansor Mais controles de sincronização está aberto e ocupa grande parte da área útil. O problema não deve ser atribuído à ausência de texto-fonte.
- **Auditoria de código:** `InitializeLyricsEditor()` define `LyricsLineCardsList.ItemsSource` para a coleção observável `_lyricsEditorCards`; `BuildLyricsCards_Click` popula a coleção e atualiza o índice selecionado. O `ListBox` está em uma linha `1.2*`, enquanto a prévia e o painel de controles são linhas Auto; expandir controles consome a altura e pode comprimir a lista. O `GroupStyle` adiciona uma camada de agrupamento à lista.
- **Navegação existente:** `LyricsLineCardsList_KeyDown` já trata setas, Enter e Espaço, mas somente quando o `ListBox` tem foco. Os handlers de mouse não devolvem explicitamente o foco ao `ListBox`; depois de editar o texto ou clicar em controles, as setas deixam de navegar.
- **Backup criado antes desta rodada:** `backup/pre-block-navigation-preview-2026-11-29`, SHA `cef9e90ab9739a465afbf421d334a28d599c02dc`.
- **Direção proposta para implementação:** três zonas no mesmo painel: texto-fonte, lista de cartões permanentemente visível e prévia em proporção 4:3/quase quadrada com Anterior/Próximo em coluna lateral. Remover agrupamento visual do `ListBox` e exibir seção/ocorrência dentro do cartão. Limitar a altura e tornar rolável o painel avançado para que nunca esconda os cartões.
- **Teclado/mouse:** ao clicar num cartão, selecionar e devolver foco à lista; setas esquerda/direita e cima/baixo devem navegar; em modo Manual, a seleção projeta sem comandar o transporte. Enter projeta o cartão selecionado; Espaço marca o início quando aplicável; Ctrl+S salva o rascunho rapidamente fora dos campos de texto. Não interceptar setas enquanto o usuário digita na letra ou ajusta controles.
- **Remote:** manter a lista de blocos, estado selecionado, anterior/próximo, marcação e salvar/descartar; acrescentar somente indicação clara de posição/total se a nova experiência desktop exigir.
- **Arquivos planejados:** `MainWindow.xaml` somente em `ManualSyncTab`; `MainWindow.LyricsEditor.cs`; `MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente se necessário para estado da área Letras; `MainWindow.Help.cs` somente `RegisterHelp`; `tests/Lyravoxen.TimelineTests/Program.cs` e/ou `tests/js/phone.test.mjs`; `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md`, histórico, plano e status.
- **Proteção de escopo:** não alterar player/transporte, Próxima Música, biblioteca offline, Pedidos, Bíblia, temas, navegação geral, projeção/integração Holyrics compartilhada ou outras abas. Nenhum merge em `main`.
- **Status inicial:** backup pronto; auditoria da tela/código concluída; implementação ainda não começou. CI anterior #1148 e #1153 aprovados para a rodada anterior; esta rodada exigirá CI próprio.


## Complemento do pedido — controle remoto com pesquisa LRCLIB e operação do bloco (29/11/2026)
- O usuário pediu que a mesma entrega de visibilidade/navegação dos cartões também inclua no controle remoto pesquisa online gratuita de letras, usando campos Título + Intérprete, prévia de resultados e importação da versão escolhida para o rascunho.
- No telefone, precisa ser possível selecionar um cartão (a seleção projeta no telão), marcar o início do cartão selecionado enquanto a música está tocando e salvar/descartar o rascunho. A operação deve ser clara: pesquisar → escolher versão → importar → cartão selecionado/projetado → marcar início → salvar.
- A pesquisa remota reutiliza LRCLIB (`/api/search`) já usado pela bancada desktop; não exige API paga nem uma chave externa. A lista temporária de resultados fica no computador que hospeda o Lyravoxen; o telefone envia apenas índice da versão escolhida e modo de importação.
- Arquivos previstos para completar esta parte: `MainWindow.LyricsEditor.cs` (reutilizar catálogo/estagiar resultado), `MainWindow.Remote.cs` (comandos assíncronos restritos à área Letras), `MainWindow.RemoteLive.cs` se necessário (estado/seleção), `Services/RemoteControlServer.cs` (UI mobile), `tests/js/phone.test.mjs`, `MainWindow.Help.cs` (RegisterHelp) e documentos de continuidade.
- Não criar endpoint/fluxo de busca dentro da área Próxima Música; não tocar em player/transportes. Selecionar/projetar e marcar são comandos da área `p-lyrics` do controle.
- Estado ao registrar: busca desktop LRCLIB já funciona; Remote já tinha lista, seleção/projeção, marcação, salvar/descartar. Falta adicionar busca e importação LRCLIB pelo celular e cobrir ponta a ponta nos testes.

## Fechamento e CI #1183
## CI #1183 — conclusão final da terceira rodada (29/11/2026)
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/46266596045
- Commit validado: `949fd92d4882a90d45f34f8bb3e53e4865d93754` na branch `feature/lyrics-structure-fast-sync`.
- Ambos os jobs `cloud-worker-tests` e `build`: SUCCESS.
- Continuidade: SUCCESS; mídia offline: SUCCESS; Help coverage: SUCCESS (Ajuda cobre todos os botões); C# static: SUCCESS; Worker: 54 ok/0 falhas; formulário: 25 ok/0 falhas; Playwright mobile: 132 ok/0 falhas.
- Windows: Restore, toolchain Rust, motor nativo, Build WPF, timeline, pacote portátil, Windows x64, instalador e uploads: SUCCESS.
- Artefatos: Windows x64 `15311903148` (86,701,857 bytes); portable `15312037926` (86,696,077 bytes); installer `15311883375` (61,834,501 bytes).
- CI intermediário #1178 encontrou ausência de `LyricsEditorStatus` no XAML novo e ambiguidade do tipo `ComboBox`; ambos foram corrigidos e a execução #1180 passou no build WPF/timeline/pacotes. Em #1183 a versão final com preservação de metadados e busca por Enter repetiu tudo com sucesso.
- Diff contra o backup `backup/pre-block-navigation-preview-2026-11-29` (`cef9e90ab9739a465afbf421d334a28d599c02dc`): 11 arquivos alterados, todos do Cadastro de Letras, Remote Letras, Ajuda, testes e continuidade; nenhum arquivo/área protegida foi alterado.
- A branch `feature/lyrics-structure-fast-sync` não foi mesclada em `main`.
- **Pendente exclusivamente teste manual do usuário:** abrir a versão no computador de uso, carregar uma faixa real, verificar cartões, mouse/setas, prévia, Ctrl+S, pesquisa remota, importação, marcação e projeção no telão/Holyrics. CI não substitui esse teste físico.
- A pesquisa online no Remote reutiliza LRCLIB gratuito; não exige chave/API paga.
- O teste real com música e projetor permanece pendente do usuário.


## 29/11/2026 — Quarta rodada: cartões não aparecem após colar a letra
- **Novo pedido do usuário:** rejeitou de novo a tela porque, mesmo com a letra-fonte carregada, o painel central está completamente vazio; o cabeçalho da letra tem botão parcialmente espremido/oculto; o usuário quer solução funcional baseada nos aplicativos de referência, cópia de segurança no GitHub, Ajuda e controle atualizados, sem tocar no que funciona.
- **Captura real anexada:** `image(20261129-192446).png`. Mostra quatro blocos de texto separados por linhas em branco; painel '2. BLOCOS PARA SELECIONAR' vazio, prévia 'Aguardando uma frase sincronizada...' e ação 'Montar blocos' parcialmente comprimida no cabeçalho da primeira coluna.
- **Diagnóstico confirmado por leitura do código:** `ManualLyricsBox_TextChanged` apenas chama `SetLyricsEditorDirty`; não solicita a montagem da sequência. `BuildLyricsCards_Click` só é executado no clique de 'Montar blocos', no carregamento da música ou quando o Remote chama `EnsureRemoteLyricsCards`. Logo, colar/digitar na caixa pode deixar a lista vazia indefinidamente até o operador encontrar e conseguir acionar o botão.
- **Defeito visual confirmado no XAML:** o cabeçalho da letra usa `DockPanel` com `LastChildFill=True` (padrão); o último `StackPanel` com ações é preenchido pelo DockPanel em vez de manter largura natural. Na captura o botão de montagem está comprimido/encoberto. A ação manual não é clara nem confiável.
- **Parser atual conferido:** `LyricsStructureAnalyzer.Analyze` separa por linhas em branco e cabeçalhos [Verso]/[Refrão]/[Ponte], constrói Sections e ExecutionOrder. O exemplo da captura tem estrofes com linhas em branco; não exige uma nova sintaxe nem substituição do parser.
- **Backup antes da nova rodada:** branch `backup/cadastro-letras-empty-cards-2026-11-29`, criada do HEAD `f394996454a5ba7f37cb632e67a581e0fde22667`. Esta branch preserva exatamente a versão que gerou a captura.
- **Plano de correção:** (1) acrescentar um builder puro/testável de cartões a partir de LyricsStructureAnalysis, preservando ordem/ocorrências/linhas por slide e garantindo fallback para seções sem ordem salva/inválida; (2) gerar/atualizar cartões automaticamente após colar/digitar e pequena pausa (debounce), sem depender de encontrar botão; (3) manter botão manual 'Montar/atualizar blocos' sempre visível em Grid, não DockPanel LastChildFill; (4) exibir empty-state com instrução e botão de recuperação, nunca painel central sem explicação; (5) sincronizar contador/prévia/seleção; (6) atualizar Help e teste mobile para refletir geração automática e possibilidade de regenerar a partir do telefone.
- **Referências técnicas a aplicar:** FreeShow Quick Lyrics (colagem única, grupos e linhas em branco), Quelea (lista de seções e sequência separadas, setas/atalhos), OpenLP (blocos de verso/coro distintos de ordem) e EasyWorship/ProPresenter (edição e quebra manual de slides com ação explícita). Não copiar código de terceiros.
- **Arquivos planejados:** `src/Lyravoxen.Desktop/MainWindow.xaml` (somente ManualSyncTab); `MainWindow.LyricsEditor.cs`; novo `Models/LyricsCardSequenceBuilder.cs`; `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`; `tests/Lyravoxen.TimelineTests/Program.cs`; `MainWindow.Remote.cs`/`MainWindow.RemoteLive.cs` e `Services/RemoteControlServer.cs` somente na área `p-lyrics` se precisar do comando de regenerar; `MainWindow.Help.cs` somente RegisterHelp; documentos de continuidade e novo relatório MD.
- **Proteção de escopo:** não alterar Próxima Música, player geral, biblioteca offline, Pedidos, Bíblia, temas, navegação global, projeção compartilhada ou integração Holyrics compartilhada. Não fazer merge em `main`.
- **Critério de aceite:** usando o texto exato da captura, pausar após colar deve gerar cartões visíveis sem clicar; cartões têm conteúdo/ocorrências corretas; o cabeçalho não corta os botões; o empty-state explica como recuperar; mouse/setas/Enter/Espaço continuam; celular consegue ver/gerar/selecionar/projetar/marcar/salvar; Ajuda cobre rótulos; build/tests/Help/Playwright e artefatos verdes.


## Implementação/CI #1206 — conclusão técnica da quarta rodada
## 29/11/2026 — Quarta rodada encerrada: cartões automáticos e CI #1206
- **Pedido preservado:** a captura do usuário mostrava letra-fonte completa, lista vazia e botão de montar comprimido. Solicitou reconstrução funcional, cópia de segurança, Ajuda e Remote atualizados, sem tocar nas áreas em funcionamento.
- **Cópia de segurança antes do código:** `backup/cadastro-letras-empty-cards-2026-11-29`, SHA `f394996454a5ba7f37cb632e67a581e0fde22667`.
- **Causa comprovada:** `ManualLyricsBox_TextChanged` só marcava o rascunho como alterado; não chamava a geração de cartões. O método `BuildLyricsCards_Click` só era chamado por botão, carregamento de cadastro ou solicitação lazy no Remote. O cabeçalho usava `DockPanel LastChildFill=True`, que comprimia as ações.
- **Implementação:** novo `LyricsCardSequenceBuilder` puro/testável converte análise em cartões, mantém ocorrência separada de texto-fonte e recupera seções ausentes em ordem salva parcial/desatualizada/índices inválidos.
- **Geração automática:** após colar/editar, DispatcherTimer com debounce de 650 ms constrói os cartões; ao limpar texto, reseta lista/preview/estado vazio.
- **Ação manual corrigida:** o cabeçalho passou de DockPanel para Grid + WrapPanel; botão visível `↻ Atualizar blocos` tem largura natural. Lista vazia mostra instrução e botão `Gerar cartões agora`, em vez de painel preto sem explicação.
- **Proteção ao salvar:** se o texto atual não for igual ao texto-fonte da última montagem, `Salvar cadastro` força a reconstrução antes de gravar. Não salva uma nova letra com os cartões antigos.
- **Remote Letras:** botão `↻ Gerar/atualizar cartões` envia `lyricsbuild` ao computador, com bloqueio quando não há texto-fonte. Seleção/projeção, marcação durante reprodução e salvar/descartar permanecem; Playwright cobre regeneração pelo telefone.
- **Ajuda:** novos rótulos dos botões locais e remotos adicionados em RegisterHelp; Help coverage passou.
- **Teste real da captura:** texto da captura foi convertido por teste em 4 blocos-fonte, 4 ocorrências e 5 cartões com no máximo 3 linhas; validou texto do primeiro cartão, inexistência de cartões vazios, recuperação de ordem salva parcial e índices inválidos.
- **CI:** #1206, run https://github.com/jabesguitar/Lyravoxen/actions/runs/46302040247; commit `5915d55a5ae769513df391da156611c8605ae8e3`; jobs `cloud-worker-tests` e `build`: SUCCESS.
- **Resultados auxiliares:** Help coverage OK; C# static OK; offline OK; Worker 54/54; formulário 25/25; Playwright mobile 134/134.
- **Windows:** Restore, motor nativo, Build WPF, timeline, ZIP portable, upload Windows x64, upload portable, geração e upload do instalador: SUCCESS.
- **Artefatos:** instalador `15326806218` (61,835,461 bytes); Windows x64 `15326795506` (86,706,684 bytes); portable `15325774464` (86,700,288 bytes).
- **Diff contra o backup:** 16 arquivos, todos em Cadastro de Letras, builder de cartões, área `p-lyrics`, Ajuda, testes e documentação. `MainWindow.Remote.cs` recebeu apenas a rota `lyricsbuild`; nenhum comando de outra aba foi alterado. Próxima Música, player geral, Offline, Pedidos, Bíblia, temas e projeção compartilhada não aparecem no diff.
- **Não foi feito merge em `main`.**
- **Limite honesto:** build, parser/builder e controles passaram nos testes automatizados; não houve execução visual do WPF no computador do usuário nem teste real de projetor/Holyrics nesta sessão. Essa conferência física permanece pendente.
