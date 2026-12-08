> **Protocolo obrigatório:** leia [AGENTS.md](../AGENTS.md), [MEMORIA_CONTINUA.md](../MEMORIA_CONTINUA.md), [RETOMADA_ATUAL.md](../RETOMADA_ATUAL.md), [histórico](HISTORICO_CADASTRO_LETRAS.md) e [escopo](ESCOPO_RECONSTRUCAO_CADASTRO_LETRAS.md) antes de agir. Registre a próxima etapa no GitHub antes de modificar código.

# Reconstrução do Estúdio de Letras, operação sem interrupção e Central Bíblica — 29/11/2026

**Estado deste documento:** registro pré-implementação.  
**Branch:** feature/lyrics-structure-fast-sync  
**Base:** 161abad44a5aeb82a63d15f5bcd99f7b15ce0d78  
**Backup:** backup/rebuild-studio-bible-live-2026-11-29, criado a partir da base acima.

## 1. Pedidos do usuário (requisitos, não sugestões)

### Operação ao vivo e letras salvas
- Uma letra já sincronizada/cadastrada para a música deve ser carregada e usada sem modal ou confirmação do Cadastro de Letras.
- O rascunho do editor não pode impedir preparar/tocar a próxima música, pausar/retomar ou executar a operação normal ao vivo.
- Alterações ainda não salvas devem ser preservadas por música sem interromper o operador; não podem ser silenciosamente gravadas nem descartadas.
- Ao preparar um pedido como próxima música, o Lyravoxen deve procurar automaticamente uma letra sincronizada salva na biblioteca/arquivo permanente. Ao iniciar a faixa, a sincronização e a projeção devem começar pelo fluxo normal, sem exigir pesquisa manual.
- Não modificar a cadeia de áudio, saída interna/externa, controles do player ou outras funcionalidades já operacionais.

### Bíblia
- Corrigir o painel de prévia no computador: deve mostrar o texto do versículo selecionado/projetado, em vez de exibir apenas “O Holyrics vai exibir este versículo…”.
- Pesquisa rápida por prefixo/nome do livro: ao digitar, por exemplo, “sa”, Salmos deve ser localizado. Depois, capítulos e versículos devem aparecer como placas/botões selecionáveis.
- Redesenhar a organização visual em painel moderno e padronizado, preferencialmente centralizado; se a composição não couber, adotar outra posição clara.
- Esta correção da Bíblia foi explicitamente solicitada pelo usuário neste pedido e é uma exceção de escopo limitada; não autoriza refazer o restante da Bíblia, o serviço bíblico, a integração compartilhada com Holyrics ou outras abas.

### Cadastro de Letras — reconstrução do zero da interface rejeitada
- A interface atual está rejeitada. Refazer o layout da aba como uma estação de operação, preservando os dados e serviços internos.
- Blocos/cartões devem ocupar quase toda a área principal, grandes e visualmente fáceis de reconhecer.
- Lateral dedicada para pesquisar, editar texto, metadados, organizar blocos/seções e transições/avanço.
- Selecionar um bloco deve projetá-lo imediatamente (um clique/toque), sem duplo clique nem segundo botão.
- Incluir botão claro “Sair da projeção”/limpar saída.
- Incluir atalhos de teclado para navegar, projetar, marcar tempo, salvar e sair/limpar.
- Manter a edição avançada acessível, mas não espalhar dezenas de controles pela tela.
- Criar experiência correspondente na área Letras do Controle Remoto.
- Atualizar a Ajuda.

## 2. Evidências técnicas observadas no código-base

- LoadVideoAsync em MainWindow.xaml.cs chama ConfirmDiscardLyricsEditorChanges("trocar de música") antes de localizar/carregar a letra salva para a faixa seguinte. Esse é o caminho que abre a caixa mostrada na imagem e pode impedir o avanço do áudio.
- O método já localiza ficha da biblioteca, cópia offline válida e arquivo permanente, depois carrega os cues salvos. O plano é desacoplar a vida do player e a edição: preservar o rascunho por ID de música e carregar a ficha/cues da música nova, sem pedir decisão durante a operação ao vivo.
- PrepareNextForRemote arma a URL da próxima e dispara a prévia; LyricsPreviewService e PrecheckRequestLyrics consultam o cache e podem deixar o estado como “verificando”. A implementação deve priorizar correspondência exata na biblioteca/arquivo permanente e preencher o estado de sincronização antes de exigir ações manuais.
- UpdateBiblePreview atualmente escreve um placeholder quando a fonte escolhida é Holyrics; ReloadBibleChapterTextAsync cria itens de versículo sem texto nessa situação, embora a biblioteca local gratuita tenha texto cacheável.
- BibleSearchBox_TextChanged já usa FindBookByPrefix e atualiza livro/capítulos conforme a digitação, mas a interface não oferece o painel moderno/placas que o usuário pediu.
- O Estúdio atual já contém parser/estrutura, sequência de ocorrências, cards, rascunho isolado, importadores, exportadores, timeline, reconhecimento local, projeção, salvar/descartar e atalhos. A nova experiência deve reutilizar essas operações, sem apagar dados ou reimplementar parser/modelo.

## 3. Pesquisa comparativa (padrões de interface; não é autorização para copiar código)

- **FreeShow:** Quick Lyrics aceita texto colado, cabeçalhos de grupo como Verse/Chorus e quebra de slide por linhas vazias; o editor mantém lista de slides e edição contextual. A página oficial de Remote mostra operação de slides pelo telefone. Repositório público indica GPL-3.0. Fontes: https://freeshow.app/docs/show · https://freeshow.app/docs/editing · https://freeshow.app/docs/groups · https://freeshow.app/docs/remote · https://github.com/ChurchApps/FreeShow
- **ProPresenter:** Reflow Editor permite dividir/combinar slides com teclado e visualizar a organização de slides. Produto proprietário; usar somente como referência de fluxo. Fontes: https://support.renewedvision.com/hc/en-us/articles/34513457866899-How-to-Use-Reflow-Editor-in-ProPresenter · https://support.renewedvision.com/hc/en-us/articles/360043917113-ProPresenter-Keyboard-Shortcuts
- **WorshipTools Presenter:** documentação e página oficial mostram editor/preview de slides; a versão desktop é gratuita, enquanto Remote móvel, Stage Display e múltiplas saídas pertencem aos planos pagos. Fontes: https://www.worshiptools.com/pt-br/presenter · https://www.worshiptools.com/pt-br/pricing
- **EasyWorship:** Song Editor separa texto/labels e criação de slides; Ctrl+Enter cria/quebra slides; teclas direcionais navegam itens de apresentação. Software proprietário. Fontes: https://support.easyworship.com/support/solutions/articles/24000020402-adding-and-editing-songs · https://support.easyworship.com/support/solutions/articles/24000020383-shortcut-keys
- **OpenLP:** sequência de músicas distingue texto-fonte/partes (V1/C1 etc.) da ordem de execução; aplicar padrões de seção e repetição é relevante. Código aberto; licença será conferida no repositório oficial antes de qualquer eventual reutilização de código. Fonte funcional: https://manual.openlp.org/songs.html
- **Holyrics:** o usuário forneceu referências visuais da grade bíblica. Os termos oficiais restringem modificação/reengenharia do software; usar somente padrões visuais/funcionais observáveis, sem copiar código. Fontes: https://holyrics.com/termos-de-uso.html · https://holyrics.com/recursos.html
- **CCLI SongSelect:** serviço de catálogo/licenciamento, não editor de palco; o acesso às letras depende de licença aplicável. Fonte: https://songselect.ccli.com/
- **Letras.mus.br:** fonte de busca/conteúdo de letras, não editor de projeção. Não automatizar raspagem nem assumir que acesso público significa licença para reutilizar letras. A colagem manual continua sob responsabilidade do operador.

**Decisão de implementação:** adotar uma grade de blocos grande e selecionável, painel lateral contextual, busca e edição agrupadas e atalhos explícitos; manter código e modelos próprios do Lyravoxen. Nenhum código, imagem de marca, letra ou recurso proprietário será copiado.

## 4. Escopo de arquivos planejado

- src/Lyravoxen.Desktop/MainWindow.xaml: redesenhar somente ManualSyncTab e o conteúdo da BibleWorkspaceTab solicitado (pesquisa, chips e prévia).
- src/Lyravoxen.Desktop/MainWindow.LyricsEditor.cs: projeção automática ao selecionar bloco, botão de sair/limpar, atalhos e edição lateral usando modelos existentes.
- src/Lyravoxen.Desktop/MainWindow.xaml.cs: isolamento de rascunhos por vídeo sem prompt na troca, carregamento de cue salva e texto de prévia bíblica efetivamente selecionado/projetado.
- src/Lyravoxen.Desktop/MainWindow.QuickBible.cs: pesquisa rápida/prefixo e navegação de livro para o novo painel, preservando parser e teclado.
- src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs e/ou MainWindow.RemoteQueue.cs: apenas resolver correspondência sincronizada salva para pedido/próxima; nenhuma mudança de layout/funcionalidade global de Próxima Música além do pedido específico.
- src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs e src/Lyravoxen.Desktop/Services/RemoteControlServer.cs: somente aba p-lyrics do controle, com cards mais visuais, seleção que projeta num toque e limpar projeção.
- src/Lyravoxen.Desktop/MainWindow.Help.cs: explicar novo layout, fluxo, estados, comportamento de letra salva e teclas.
- tests/js/phone.test.mjs e testes C# relevantes para isolamento de rascunho, letra salva no próximo, cards e Bíblia.
- Atualizar memória, retomada, histórico, escopo e status; criar este relatório.

## 5. Áreas protegidas

Não alterar player de áudio geral, cadeia de saída/dispositivos, transportes Play/Pause/Stop/Seek, YouTube/WebView, player interno/externo, Biblioteca Offline, Pedidos além do clique já existente de preparar próxima, temas, projeção compartilhada/integração Holyrics, controle remoto fora de Letras/Bíblia e navegação global. Não refazer NextMusicTab; somente o comportamento de dados descrito acima. Não alterar serviço de áudio. Não mesclar em main.

## 6. Estratégia de teste e aceite

1. Teste de unidade para guardar/restaurar rascunhos distintos por VideoId sem salvar na biblioteca.
2. Teste de integração para preparar pedido com cue salva: a prévia deve reconhecer sincronização, tocar a próxima e disparar projeção automática sem modal.
3. Testes de navegação/atalho: selecionar card projeta uma vez; teclas mudam bloco e projetam; Escape/ação dedicada limpa.
4. Testes de Bíblia: prefixo parcial seleciona livro; capítulo/versículo atualizam preview com texto; fonte Holyrics é identificada claramente e a prévia não finge ser a mesma tradução.
5. Playwright móvel: cartões organizados, toque projeta imediatamente, sair da projeção limpa e busca/colagem continuam.
6. Help coverage, C# static, testes de serviço offline (sem alterações esperadas), build WPF, timeline, artefatos Windows x64/ZIP/installer.
7. Revisar diff e confirmar que arquivos protegidos não foram tocados.
8. Roteiro manual final: carregar música com letra sincronizada, preparar pedido, reproduzir e conferir áudio + letras no telão; trocar de música com rascunho aberto; testar busca Salmos/capítulo/versículo; selecionar card no PC e controle remoto; sair da projeção.

## 7. Estado antes do patch

- **Concluído antes desta etapa:** build anterior CI #1213 (run 46307559756) verde e artefatos Windows publicados.
- **Backup desta etapa:** backup/rebuild-studio-bible-live-2026-11-29.
- **Estado atual:** pedido, diagnóstico, pesquisa e plano registrados; nenhuma alteração de código desta etapa foi realizada ainda.
- **Próxima ação:** implementar as correções pequenas de fluxo ao vivo/Bíblia e então reconstruir a interface ManualSyncTab, testando o Controle e Ajuda.
