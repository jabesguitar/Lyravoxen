> Protocolo de continuidade: leia e siga [AGENTS.md](../AGENTS.md) antes de continuar.

# Histórico técnico — Central Bíblica Lyravoxen

## 30/11/2026 — Etapa autorizada: reconstrução a partir da referência Holyrics

### Pedido do usuário
- Recriar a experiência da Bíblia dentro do Lyravoxen para não depender da abertura externa do Holyrics/Rolimix durante a seleção.
- Usar como referência visual principal a primeira captura recebida: versículos lidos em painel lateral, livros em cartões, capítulos e versículos em grades; aproveitar toda a área da aba, sem cabeçalho de marca ocupando espaço.
- Pesquisa incremental: ao digitar o prefixo, a grade restringe os livros. Exemplo: `OS` deve selecionar Oseias; prefixos ainda ambíguos devem mostrar as opções correspondentes.
- Selecionar livro deve preencher capítulos e versículos automaticamente, com controles separados para capítulo e versículo.
- Paleta azul do logotipo Lyravoxen, variando tons conforme grupos/gêneros dos livros, capítulos e versículos.
- Atualizar Ajuda e aplicar melhoria equivalente no Controle remoto, caso já exista uma aba bíblica.

### Referência analisada
- Captura principal: Holyrics com lista textual de versículos à esquerda; versões bíblicas acima; mosaico de livros no painel superior direito; capítulos e versículos numerados no painel inferior direito; Favoritos/Histórico no topo.
- Segunda captura: janela branca intermediária com “Livro / Capítulo / Versículo”; não será reproduzida, pois não corresponde ao painel operacional solicitado.

### Estado verificado no commit de partida
- Branch `feature/lyrics-structure-fast-sync`, HEAD `6d7f241c4bca363359f3cd4c25c750bc4a41dd11`, Windows build #1339 `success`.
- Backup criado antes de editar código: `backup/pre-bible-workspace-rebuild-2026-11-30-6d7f241`.
- `BibleWorkspaceTab` atual ainda mostra cabeçalho “Central Bíblica”, descrição, toolbar alta, quatro colunas e prévia à direita; não replica a referência principal.
- `BibleReferenceParser` contém os 66 livros, aliases, capítulos e parser de referência. A função atual `FindBookByPrefix` retorna apenas o primeiro livro; é necessário expor também a lista de coincidências para filtrar a grade.
- `BibleReaderService` lê catálogo/capítulos com cache local. O mapa local não é necessariamente a mesma tradução selecionada no Holyrics.
- `BibleSourceBox` separa fontes Holyrics e fontes locais. A ARC deve usar versão instalada/licenciada do Holyrics; a prévia local permanece identificada como tradução local.
- O controle móvel já contém a aba Bíblia e mantém os comandos de referência, navegação, projeção e limpeza. A melhoria autorizada é de sugestões de livros no input, sem mudar a API dos comandos.

### Decisões de implementação
- Preservar o motor de leitura, catálogo de 66 livros, parser, cache, fontes, integração Holyrics, projeção própria, atalhos e reconhecimento por voz.
- Alterar somente os controles/layout de `BibleWorkspaceTab`, o filtro incremental e a seleção sincronizada dos painéis.
- Agrupar cartões por gênero/seção bíblica com tons de azul; usar estados separados para selecionado/hover.
- Coluna esquerda exibirá o texto integral do capítulo com seleção de versículo; as placas da direita serão o seletor de livro/capítulo/versículo.
- Adicionar Favoritos/Histórico como atalhos locais de referências, se a implementação permanecer isolada e simples.
- Controle móvel recebe lista de sugestões via HTML datalist; comandos existentes permanecem intocados.
- Ajuda deve explicar claramente diferença entre prévia local, fonte Holyrics e projeção própria.

### Arquivos autorizados nesta etapa
- `src/Lyravoxen.Desktop/MainWindow.xaml` — apenas `BibleWorkspaceTab`.
- `src/Lyravoxen.Desktop/MainWindow.xaml.cs` — somente fluxo da Bíblia.
- `src/Lyravoxen.Desktop/MainWindow.QuickBible.cs` — filtro/autocomplete.
- `src/Lyravoxen.Desktop/Models/BibleReferenceParser.cs` — gêneros/abreviações e busca por múltiplos prefixos.
- `src/Lyravoxen.Desktop/MainWindow.Help.cs` — página Bíblia.
- `src/Lyravoxen.Desktop/Services/RemoteControlServer.cs` — apenas HTML do campo bíblico móvel.
- `tests/Lyravoxen.TimelineTests/Program.cs`, `tests/csharp_lint.py` e verificações específicas diretamente ligadas à Bíblia.
- `MEMORIA_CONTINUA.md`, `RETOMADA_ATUAL.md` e este histórico independente.

### Proteções
Não editar player, áudio, integração de letras, Estúdio, Pedidos, fila, biblioteca offline, abas Próxima música/Ao vivo/Letras, modelo de Pedidos ou comandos de controle não relacionados. Não mesclar em `main` sem autorização.

### Validação exigida
- Testes de prefixo único/ambíguo e preservação de referência completa.
- Teste de sincronização de seleção entre painel textual e cartões de versículo.
- Help coverage, C# static, testes de controle móvel, build Windows/WPF e três artefatos.
- Revisão do diff e confirmação dos arquivos fora do escopo sem alterações.
- Testes físicos no PC, Holyrics e celular continuam pendentes até que o usuário os execute.

### Situação antes do primeiro patch
**Somente a auditoria e este registro foram concluídos.** Nenhum arquivo funcional foi modificado até este ponto.

---


## 30/11/2026 — Implementação concluída e CI #1346 SUCCESS

### Commits funcionais e correções
- `d02a147fa8a89a4957d64cb9b048256379cae116`: reconstrução isolada de `BibleWorkspaceTab`, seleção sincronizada, pesquisa incremental, parser de múltiplos prefixos, favoritos/histórico, sugestões móveis, Help e testes.
- `2e6753ec05d71880ea4829c0661cb045a79757b2`: completou rótulos da Ajuda exigidos pelo Help coverage e substituiu cores fixas por recursos dinâmicos do tema.
- `f58ff45fc1aab3b75daa1e0e74389f7a6c6ed396`: qualificou `System.Windows.Controls.ListBox` na assinatura do sincronizador de seleção.
- `7896bb51478ff528ac1688f202da7e0b8005fca5`: qualificou `System.Windows.Controls.ListBox` no handler de duplo clique dos atalhos.

### Correções encontradas durante CI
- #1343: Help coverage exigia menção literal a “Localizar”, “✔ Projetar (Enter)” e “✖ Descartar (Esc)”. Ajuda ampliada com esses rótulos.
- #1344: primeiro build detectou ambiguidade entre WinForms e WPF na assinatura do sincronizador. Corrigido explicitamente.
- #1345: build revelou segunda ambiguidade no pattern matching do handler de Favoritos/Histórico. Corrigido explicitamente.
- #1346: **SUCCESS nos dois jobs**. Job Linux aprovou protocolo de continuidade, serviço offline, Help coverage, C# static, Worker, Playwright do formulário e da página do controle móvel. Job Windows aprovou ícone/splash, Restore, toolchain/engine nativa, Build WPF, bundle da engine/extensão, teste de timeline, Portable ZIP, Windows x64 e instalador.

### Artefatos #1346
| Artefato | ID | Tamanho |
|---|---:|---:|
| Lyravoxen-Installer-Windows-x64 | 15419962402 | 61.9 MB |
| Lyravoxen-Windows-x64-portable | 15419911753 | 86.7 MB |
| Lyravoxen-Windows-x64 | 15419212030 | 86.7 MB |

[Execução e downloads na seção Artifacts](https://github.com/jabesguitar/Lyravoxen/actions/runs/46502107181).

### Estado do produto e limites
- O layout e os seletores da Bíblia estão agora dentro do Lyravoxen, sem abrir a página bíblica externa para escolher livro/capítulo/versículo.
- A versão Holyrics/licenciada continua separada da prévia local. A fonte local não é rotulada como ARC SBB 2009 quando não é a mesma edição; a projeção Holyrics usa a versão selecionada/instalada.
- Não houve merge em `main`; backup pré-código mantido na branch `backup/pre-bible-workspace-rebuild-2026-11-30-6d7f241`.
- Testes físicos no computador, Holyrics/telão e celular permanecem pendentes. Não afirmar que o layout já foi visualmente aceito apenas com base na CI.

### Próxima etapa
O usuário deve abrir o Portable ou instalar o artefato #1346 e conferir visualmente o layout na resolução real, testar `O`/ `OS`/ `Ob`, referências completas, persistência de Favoritos/Histórico e saída da versão ARC no telão.


## 30/11/2026 — Ajuste solicitado após validação da build #1349

### Pedido e referência visual
O usuário considerou a Central Bíblica próxima do resultado desejado, mas solicitou remover a barra de pesquisa permanente e pesquisar diretamente pelo teclado, como na terceira captura do Holyrics. Pediu controles reorganizados no topo da área de livros, painel de livros mais baixo e mais espaço para leitura, capítulos e versículos. A aparência deve continuar alinhada à identidade azul já aprovada.

### Relatório de erros analisado
- 17:45:18–17:48:26: `ResourceReferenceKeyNotFoundException`, recurso `BibleVerseListPanel` ausente.
- 17:45:22–17:48:26: `InvalidCastException` em `ApplyBibleVerseLayout(Boolean)`, linha 586, tentativa de converter `MS.Internal.NamedObject` para `ItemsPanelTemplate`.
- O restante do arquivo registra falhas distintas (Whisper nativo, conexão Holyrics recusada e exceção antiga do editor de letras). Não atribuir esses erros à mudança visual da Bíblia nem modificar seus módulos nesta etapa.

### Escopo e proteção
Somente layout/teclado/leitura da Central Bíblica, testes específicos e Ajuda/controle remoto se necessário. Preservar integração Holyrics, versões, parser, seleção, favoritos/histórico, microfone e módulos de música. Não mesclar em `main`.

### Backup e ponto de partida
Backup: `backup/pre-bible-keyboard-layout-fix-2026-11-30-c67e6db`. Branch: `feature/lyrics-structure-fast-sync`. HEAD: `c67e6db2dbb6b7e9f5837e36d08091a63d0c39f9` (CI #1349 SUCCESS).

### Próxima ação
Registrar a retomada e então implementar o modo de digitação direta, eliminar referências a recursos WPF ausentes e ajustar as proporções dos painéis. Executar CI e revisar que nenhuma aba não relacionada foi alterada.


## Implementação da pesquisa por teclado e correção WPF — commit 8e8531d
- `MainWindow.xaml`: removido o campo visual e botão Localizar da barra fixa. Mantido `BibleSearchBox` invisível, com os mesmos eventos, para reaproveitar a lógica de parser e permitir que `MainWindow_PreviewTextInput` encaminhe as teclas para o campo interno. Mantidos seletor de versão, botão de atualização Holyrics e microfone.
- `MainWindow.xaml`: compactada a barra superior; reduzida a proporção vertical da grade de livros e ampliada a área de capítulos/versículos. Favoritos/Histórico continuam acima do mosaico.
- `MainWindow.xaml.cs`: `ApplyBibleVerseLayout` não tenta mais resolver `BibleVerseListPanel`/`BibleVerseGridPanel` nem converter `NamedObject`; a grade e seu DataTemplate já são declarados diretamente no XAML.
- `MainWindow.Help.cs`: Ajuda explica digitação direta pelo teclado e Enter para projetar referência completa.
- Não alterados: parser, tabela dos 66 livros, leitor/cache, HolyricsClient, projeção, favoritos/histórico, microfone, controle remoto, player, letras, Pedidos e biblioteca offline.
- CI #1352 foi disparada antes do commit de código, no HEAD documental `eb1f883`; não é evidência de validação da implementação. Aguardar execução em `8e8531d` ou posterior.
- Próximos testes: build WPF, static/help, teste de referência O/OS/Ob e completa, confirmar ausência das exceções WPF, revisar diff e realizar teste manual no Holyrics.


## 30/11/2026 — Navegação bíblica por setas (implementação enviada à CI)
- Pedido do usuário: navegação completa pela seta do teclado, como no Holyrics, com cópia disponível na compilação do GitHub.
- Implementação: ←/→ navega versículo anterior/próximo e projeta; ↑/↓ navega capítulo anterior/próximo e projeta o primeiro/último versículo; Ctrl+←/→ e PageUp/PageDown navegam capítulos; Ctrl+Shift+setas navegam livros. Limites de primeiro/último livro/capítulo geram status explicativo.
- Captura no PreviewKeyDown da janela, antes do TextBox interno invisível consumir as setas. O ComboBox de versão mantém navegação nativa e a prioridade de confirmação por voz/toque é preservada.
- Ao navegar, o filtro temporário e o texto interno de pesquisa são limpos; foco permanece na Central Bíblica. Ajuda Bíblia atualizada. Controle remoto não alterado.
- Próximo: validar CI e testes, depois disponibilizar Portable/instalador como artefato da execução aprovada.


## 30/11/2026 — Resultado final da navegação por setas: CI #1358 SUCCESS
- Commit compilado: `7fb27c5074d02695bdec5ea6c79dfab1aff922d3` na branch `feature/lyrics-structure-fast-sync`.
- CI #1358 concluída com SUCCESS nos dois jobs: `cloud-worker-tests` e `build`. Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/46512668922.
- Artefatos publicados e disponíveis até 28/02/2027: `Lyravoxen-Windows-x64` (86.750.821 bytes), `Lyravoxen-Windows-x64-portable` (86.745.369 bytes) e `Lyravoxen-Installer-Windows-x64` (61.878.522 bytes).
- O ZIP Portable e o instalador foram gerados a partir do commit 7fb27c5 que contém a navegação por teclado. Download pelo link da execução, seção Artifacts.
- Testes automatizados passaram; ainda falta teste manual no computador com Holyrics aberto para confirmar o comportamento visual/teclas no ambiente do usuário.


## 30/11/2026 — Nova etapa autorizada: espaço da Bíblia, prefixo inválido e histórico funcional
- **Pedido do usuário:** retirar a barra superior alta da Central Bíblica e ampliar o mosaico dos livros até o topo; mover a escolha de versão para ficar somente acima da área de leitura dos versículos; remover o botão/controles visíveis “Segure para falar”, que não funcionam; corrigir busca por abreviações para limpar automaticamente um prefixo sem correspondência e permitir nova digitação; tornar Histórico realmente visível, gravar as referências recentes e reabri-las; finalizar a aba, atualizar Ajuda e preservar o restante do aplicativo.
- **Evidência analisada:** captura do Lyravoxen em 30/11/2026 e relatório técnico Texto colado(9).txt (gerado 18:21:41; build compilada 21:14). O relatório mostra prefixos sem correspondência permanecendo acumulados (gd, ffttru), enquanto O, OS, Ob, Rute e Filipenses geram sugestões/seleção. Também contém erros antigos WPF (BibleVerseListPanel ausente e cast de NamedObject para ItemsPanelTemplate, 17:45–17:50); no código atual ApplyBibleVerseLayout já está vazio e não busca esses recursos. O trecho mais recente do relatório mostra leitura/projeção de Gênesis funcionando; não reabrir a regressão antiga sem nova evidência.
- **Diagnóstico visual:** o seletor de versão/microfone ocupa uma barra em largura total antes dos livros. O painel Favoritos/Histórico foi colocado num TabControl dentro de uma linha fixa de 42 px, altura insuficiente para mostrar conteúdo; isso explica a impressão de que o Histórico não grava/abre referências, embora a persistência local já exista em bible-shortcuts.json.
- **Plano autorizado:** remover a barra global; colocar versão e atualização Holyrics no cabeçalho da leitura à esquerda, imediatamente acima do texto dos versículos; iniciar o mosaico dos 66 livros no topo direito; deslocar Favoritos/Histórico para uma faixa visível e navegável na coluna de leitura; aumentar a altura útil dos livros/capítulos/versículos. Ocultar a faixa de microfone e confirmação por voz e desativar o atalho F4 na Bíblia, mantendo os serviços compartilhados sem remoção ampla.
- **Busca:** aproveitar BibleReferenceParser.FindBooksByPrefix e os 66 aliases existentes. Quando o prefixo não corresponder a livro algum, limpar o campo, restaurar todos os cartões e deixar a digitação pronta para recomeçar. Preservar 1, 2 e 3 como prefixos numéricos incompletos para permitir 1 Samuel, 2 Reis, 3 João etc. Prefixos ambíguos continuam visíveis; não limpar O, E, S e outros que tenham opções.
- **Histórico:** corrigir o espaço de apresentação das abas, exibir as referências recentes numa faixa com rolagem horizontal, persistir gravação com escrita atômica, e registrar também após projeção bem-sucedida. Duplo clique deve reabrir a referência sem projetar automaticamente. Favoritos permanecem separados e funcionais.
- **Ajuda:** atualizar a página Bíblia com posição do seletor, regra de limpeza automática, histórico/favoritos e remoção da voz por botão/F4. Não alterar o contrato do Controle remoto; revisar se há ação equivalente necessária antes de encerrar.
- **Proteção:** branch de trabalho feature/lyrics-structure-fast-sync; HEAD de partida d1fb3e037731a4b76917a18845aafdb376e9f2eb; backup integral criado antes do código em backup/pre-bible-layout-history-search-2026-11-30-d1fb3e0. Não mesclar em main.
- **Arquivos planejados:** MainWindow.xaml (somente BibleWorkspaceTab), MainWindow.QuickBible.cs, MainWindow.xaml.cs (somente persistência/registro da Bíblia e projeção), MainWindow.Voice.cs/handler global apenas para desativar F4 sem apagar serviço, MainWindow.Help.cs, testes de regressão e documentação de continuidade. Controle móvel somente se a revisão comprovar que a mesma experiência precisa ser atualizada.
- **Critério de aceite:** build WPF; O e E mostram opções; OS→Oseias, Ob→Obadias; prefixo inválido limpa o campo; 1 permite completar livro numerado; histórico mostra as últimas referências, persiste após reiniciar e duplo clique reabre; fonte Holyrics continua selecionável e projetando; nenhuma aba não relacionada é alterada. Teste manual no Holyrics ainda é obrigatório.


## 30/11/2026 — Implementação da etapa de layout, busca e histórico enviada à CI
- Commits de implementação: 1b7045c81f480265dcb52ba03deab902d3b95d1c (layout, histórico, limpeza de prefixo, Ajuda, testes); 461b418683c770f899e65162b059c3792abab9ef e 942ccf0aa64abbbeb2da2cf36471f25674a9a79f (preservação e identificação de prefixos numéricos 1/2/3 no parser).
- XAML: a barra superior de versão/microfone foi removida da área global. Seletor de versão e atualização Holyrics estão agora no cabeçalho do painel de leitura, imediatamente acima dos versículos. Mosaico dos livros inicia no topo da área direita. Favoritos/Histórico foram movidos para faixa visível no painel esquerdo, com altura útil e rolagem horizontal. Capítulos e versículos ficam abaixo dos livros.
- Voz: botão/medidor/seletor de microfone e painel de confirmação foram retirados da interface visível, mantendo os elementos internos colapsados para não quebrar referências existentes; o atalho F4 deixou de iniciar captura na Bíblia. Serviço de voz compartilhado não foi removido.
- Pesquisa: prefixo sem correspondência limpa o campo, restaura os 66 livros e mantém foco pronto para nova tentativa. Prefixos ambíguos continuam aparecendo. Parser agora retorna sugestões quando a digitação contém somente 1, 2 ou 3, permitindo completar livros numerados.
- Histórico: gravação de favoritos/histórico passou a usar arquivo temporário + substituição atômica; referências projetadas com sucesso também são registradas. A reabertura por duplo clique continua sem projetar automaticamente.
- Ajuda Bíblia revisada com a nova posição do seletor, pesquisa que se limpa quando não encontra livro, rolagem de Favoritos/Histórico e remoção da opção de voz.
- Controle móvel: não alterado nesta etapa porque sua Bíblia é um campo de referência com datalist e comandos próprios, sem a barra visual/grade/favoritos/histórico do desktop; os comandos e sugestões existentes permanecem intactos.
- Testes adicionados: prefixos ambíguos O, abreviações OS/Ob e prefixos numéricos 1/2/3; verificações estáticas para layout, limpeza de busca, persistência atômica e histórico após projeção.
- **Status:** implementação enviada à CI; ainda não declarar aprovada. Aguardar Help coverage, C# static, parser/timeline, build Windows/WPF e os três artefatos. Teste manual de persistência após reiniciar e projeção Holyrics continua pendente.

## 30/11/2026 — CI #1366 SUCCESS: Central Bíblica compactada e Histórico revisado
- [Windows build #1366](https://github.com/jabesguitar/Lyravoxen/actions/runs/46518075857), HEAD 13ab39b4e4ac0888b8f5c2ceea203711c9e39ce5: SUCCESS nos dois jobs (cloud-worker-tests e build).
- Job cloud-worker-tests aprovou protocolo de continuidade, testes do serviço offline, cobertura da Ajuda, verificações estáticas C#, Worker Cloudflare, formulário público e controle remoto móvel.
- Job build aprovou Restore, engine nativa, publicação WPF Windows x64, teste de timeline, Portable ZIP, upload dos artefatos, instalador e upload do instalador.
- Artefatos disponíveis até 28/02/2027:
  - Lyravoxen-Windows-x64-portable — ID 15426705703 (86.745.280 bytes).
  - Lyravoxen-Windows-x64 — ID 15426406372 (86.750.487 bytes).
  - Lyravoxen-Installer-Windows-x64 — ID 15425464615 (61.863.928 bytes).
- Comparação com o HEAD anterior d1fb3e0: alterações limitadas a MainWindow.xaml (BibleWorkspaceTab), MainWindow.QuickBible.cs, parser bíblico, persistência/projeção da Bíblia em MainWindow.xaml.cs, desativação do F4 em MainWindow.Voice.cs, Ajuda, testes estáticos/timeline e os três registros de continuidade. Nenhuma alteração em player, letras, Pedidos, biblioteca offline ou comandos do Controle remoto.
- Backup de segurança preservado: backup/pre-bible-layout-history-search-2026-11-30-d1fb3e0.
- Limite da validação: CI e build aprovadas; ainda é necessário teste manual no PC com o Holyrics aberto e reiniciar o Lyravoxen para confirmar visualização e persistência real do Histórico. Não marcar teste físico como concluído.
## 30/11/2026 — Correção adicional: janelas rápidas do Holyrics acumuladas
- **Evidência do usuário:** captura mostra seis ou mais janelas independentes com título “Apresentação Rápida” abertas simultaneamente após navegar entre versículos. Isso confirma que a API estava criando popups sem encerrar os anteriores.
- **Causa no código:** `HolyricsClient.ShowBibleVerseAsync` enviava `ShowVerse` com `quick_presentation=true` a cada mudança, sem consultar/encerrar a apresentação rápida ativa.
- **Base oficial da API:** `ShowVerse.quick_presentation=true` abre popup; `GetCurrentQuickPresentation` informa a apresentação rápida atual; `CloseCurrentQuickPresentation` encerra-a. Referência: https://github.com/holyrics/API-Server/blob/main/README.md (seção ShowVerse e Quick Presentation).
- **Correção implementada:** serializar chamadas bíblicas com SemaphoreSlim; antes de cada novo ShowVerse, consultar o popup atual e fechar sucessivamente os popups encontrados (máximo 24, com limite de segurança); só então abrir a referência atual. A apresentação principal do Holyrics não é encerrada.
- **Compatibilidade:** se o token antigo não permitir GetCurrentQuickPresentation, fecha ao menos a janela rápida atual, registra aviso e mantém projeção disponível. Recomenda-se habilitar também GetCurrentQuickPresentation no token para drenar janelas acumuladas; CloseCurrentQuickPresentation já era exigida.
- **Ajuda:** documentada a prevenção e as permissões do token. Teste estático incluído para serialização, consulta, fechamento, limite de segurança e Ajuda.
- **Backup:** `backup/pre-holyrics-quick-presentation-cleanup-2026-11-30-09e44bf` (HEAD anterior `09e44bf6fcccedab7b73ddf1aac26b0b55773b67`).
- **Status:** commit de código enviado; aguardar CI #1367 ou superior. Não afirmar correção aprovada antes do build. Teste manual com Holyrics aberto deve navegar por pelo menos 20 versículos e confirmar que a barra de tarefas mantém no máximo uma janela rápida.
## 30/11/2026 — CI #1369 SUCCESS: limpeza de janelas rápidas do Holyrics
- [Windows build #1369](https://github.com/jabesguitar/Lyravoxen/actions/runs/46519737004), commit `50afdbda39bd43d33bb678e9dd5f6bff67ff3424`: SUCCESS nos jobs cloud-worker-tests e build.
- Testes automatizados aprovados: protocolo de continuidade, serviço offline, cobertura da Ajuda, C# static checks (incluindo serialização/consulta/fechamento de popups), Worker Cloudflare, formulário público, Controle remoto móvel, publicação WPF, testes de timeline, Portable ZIP e instalador.
- Artefatos da correção:
  - `Lyravoxen-Windows-x64-portable` — ID `15426741559` (86.746.529 bytes).
  - `Lyravoxen-Windows-x64` — ID `15427061337` (86.752.905 bytes).
  - `Lyravoxen-Installer-Windows-x64` — ID `15426468274` (61.872.445 bytes).
- Backup preservado antes da alteração: `backup/pre-holyrics-quick-presentation-cleanup-2026-11-30-09e44bf`.
- Permissão: para limpar toda a pilha de popups antigos, o token do Holyrics deve permitir `GetCurrentQuickPresentation` e `CloseCurrentQuickPresentation`. Se a consulta for negada, a aplicação mantém compatibilidade e fecha pelo menos o popup atual, registrando aviso. Habilitar `GetCurrentQuickPresentation` para a limpeza completa.
- **Limite da validação:** build e CI aprovadas; teste manual no PC ainda pendente. Com o Holyrics aberto, navegar por 20+ versículos, conferir que a barra de tarefas não acumula janelas e que a apresentação principal do culto permanece aberta.
## 30/11/2026 — Etapa autorizada: pesquisa por iniciais e localização rápida Livro/Capítulo/Versículo
- **Feedback do teste visual:** o usuário aprovou a distribuição atual da Central Bíblica (livros à direita, leitura à esquerda, capítulos e versículos em painéis amplos). Não redesenhar esse layout.
- **Pedido novo:** além das siglas/abreviações, aceitar iniciais e prefixos progressivos (ex.: `SAM`/`S A M` para Samuel); apresentar opções enquanto digita. Permitir iniciar digitação em qualquer área não editável da aba Bíblia, sem clicar antes na grade/campo invisível.
- **Referência de interação:** segunda captura anexada do Holyrics mostra a localização rápida em primeiro plano com os campos/etapas Livro, Capítulo e Versículo. Reproduzir esse fluxo no Lyravoxen, sem copiar a janela do Holyrics nem alterar a projeção principal: digitar livro, escolher entre opções ambíguas, digitar capítulo, digitar versículo e confirmar/projetar.
- **Escopo previsto:** `BibleReferenceParser.cs`, `MainWindow.QuickBible.cs`, roteamento de teclado em `MainWindow.xaml.cs`, overlay de localização rápida na seção `BibleWorkspaceTab` de `MainWindow.xaml`, seção Bíblia de `MainWindow.Help.cs`, testes do parser e verificações estáticas. Não alterar leitor/serviço de versões, layout base dos livros/capítulos/versículos, projeção Holyrics, histórico/favoritos, controle remoto, Ao Vivo, Estúdio, Pedidos, player ou biblioteca offline.
- **Comportamento a preservar:** digitação/filtragem nunca projeta automaticamente; somente confirmação final projeta. Escape fecha primeiro o painel de localização rápida; fora dele, conserva o comportamento atual de limpar o telão. Campos editáveis e seletor de versão mantêm a edição/seleção normal.
- **Critérios de aceite:** `SAM` retorna 1 e 2 Samuel; `S A M` e `1SM` também são reconhecidos; prefixos ambíguos ficam visíveis e selecionáveis; nomes completos e siglas existentes continuam funcionando; fluxo teclado Livro → Capítulo → Versículo projeta apenas na confirmação; digitação pode começar com foco em livros/capítulos/versículos/leitura e fundo da aba.
- **Backup antes do código:** `backup/pre-bible-quick-entry-initials-2026-11-30-7f7e716` (HEAD `7f7e7162175079951c56d6e3669fa1fcbfb9b733`).
- **Status inicial:** análise de imagens e arquivos concluída; backup criado; implementação e CI pendentes.
## 30/11/2026 — Correção de compilação: nome de tupla no parser de iniciais
- CI #1373 (`a00f6f83271b8752caed1462b2cc67c2ecb9e0f1`) teve cloud-worker-tests SUCCESS e build FAILURE exclusivamente em `BibleReferenceParser.cs(125,40)`: `CS8126 Tuple element name 'Rest' is disallowed at any position`.
- Correção mínima commitada: renomear o elemento de tupla `Rest` para `Tail` e atualizar o acesso `split.Tail`; nenhuma mudança na lógica de pesquisa ou interface.
- Commit da correção: `6daea64cf0c8f59e560585eac2c4538edd691b66`. Nova CI ainda pendente de execução/resultado.
- Ajuda ajustada para apresentar uma única instrução de Esc: fecha o painel rápido quando aberto; fora dele, limpa o telão.
- Não baixar nem distribuir artefato da etapa anterior: a compilação #1373 falhou e não publicou Portable/instalador.
## 30/11/2026 — Regressão de busca Jo/Jó identificada e corrigida
- CI #1375 confirmou que a correção da tupla compilou e que os testes de `SAM`, `S A M`, `1SM` e `1 S M` passaram. O teste de timeline encontrou uma regressão: o prefixo sem acento `Jo` retornava Jó em vez de João.
- Causa: a nova comparação de chaves normalizadas considerou `Jó` e `Jo` equivalentes antes de respeitar a abreviação convencional `Jo` = João.
- Correção: tratar explicitamente `Jo` como João e `Jó` (com acento) como Jó, com duas regressões diretas no parser. O restante da busca por iniciais permanece inalterado.
- Próxima validação: CI #1376 ou posterior deve aprovar a suíte completa, publicação Windows e empacotamento. A CI #1375 não publicou artefatos devido à regressão.
## 30/11/2026 — CI #1376 SUCCESS: pesquisa por iniciais e localização rápida Livro/Capítulo/Versículo
- [Windows build #1376](https://github.com/jabesguitar/Lyravoxen/actions/runs/46526575060), commit `d5b5f4e83e93d7a9e9dc1af77ab9ff4ec8045558`: SUCCESS nos dois jobs (`cloud-worker-tests` e `build`).
- `cloud-worker-tests`: protocolo de continuidade, serviço offline, Help coverage, C# static checks, Worker Cloudflare, formulário público e controle remoto móvel aprovados.
- `build`: Restore, engine nativa, publicação WPF Windows x64, testes de timeline/parser, Portable ZIP, pacote Windows e instalador aprovados.
- Regressões aprovadas: `SAM` e `S A M` exibem 1/2 Samuel; `1SM` e `1 S M` identificam 1 Samuel; `1SM 2:4` é reconhecida; `Jo` permanece João e `Jó` permanece Jó; abreviações e referências existentes continuam funcionando.
- Artefatos Windows disponíveis até 28/02/2027:
  - `Lyravoxen-Windows-x64-portable` — ID `15429283707` (86.753.361 bytes).
  - `Lyravoxen-Windows-x64` — ID `15429612835` (86.758.904 bytes).
  - `Lyravoxen-Installer-Windows-x64` — ID `15430157779` (61.877.139 bytes).
- Ajuda atualizada com painel rápido, iniciais, sequência de entrada e atalhos. Controle remoto não alterado porque o contrato móvel existente não precisou de mudanças.
- Layout base aprovado preservado: mosaico dos livros, painel amplo de capítulos/versículos e leitura não foram redesenhados. Overlay é uma camada temporária em primeiro plano; a entrada de teclado fica restrita à aba Bíblia e a áreas não editáveis.
- Backup pré-código: `backup/pre-bible-quick-entry-initials-2026-11-30-7f7e716`.
- **Validação manual ainda pendente:** no Portable, clicar em diferentes áreas da aba Bíblia e digitar; testar `SAM`, `S A M`, escolher 1/2 Samuel com ↑/↓; Enter para livro, capítulo e versículo; confirmar que a projeção ocorre somente no último Enter e que Escape fecha o painel. Confirmar também que outras abas e campos editáveis continuam normais.
## 30/11/2026 — Correção fechada: janelas rápidas acumuladas e projeção com um clique
- **Evidência visual:** captura enviada mostra várias janelas 'Apresentação Rápida' do Holyrics simultâneas na barra de tarefas; a janela principal do Holyrics permanece aberta.
- **Causa no código anterior:** a limpeza dependia da API `GetCurrentQuickPresentation`/`CloseCurrentQuickPresentation`; quando a API/token não listava todos os popups, janelas anteriores permaneciam. `ShowVerse(quick_presentation=true)` cria nova janela a cada referência.
- **Correção commitada:** `25322306737d0c616d87ccb35f8d0cb702a3b1be`. `NativeWindows` enumera janelas visíveis e envia `WM_CLOSE` apenas às que têm título 'Apresentação Rápida' ou 'Quick Presentation'; a janela principal não é alvo. `HolyricsClient` combina API + limpeza nativa, espera e verifica as janelas restantes antes de abrir outra apresentação. Se persistirem, bloqueia a nova abertura para evitar acumular popups.
- **Projeção com um clique:** clique único em versículo na grade ou no texto de leitura seleciona e projeta automaticamente após 110 ms de estabilização. Eventos rápidos de seleção são agrupados; apenas o estado final é enviado. Seleções programáticas durante carregamento continuam protegidas por `_bibleUiUpdating`.
- **Duplo clique removido:** removidos handler e vínculo XAML de `BibleVersesList_MouseDoubleClick`. Enter continua como alternativa.
- **Ajuda atualizada:** documenta um clique = selecionar/projetar e limpeza das janelas rápidas pelo Windows + API.
- **Layout visual:** manter exatamente a distribuição aprovada da Central Bíblica.
- **Backup pré-alteração:** `backup/bible-single-click-window-cleanup-2026-11-30-0894e07`.
- **CI:** pendente após commit `2532230`; teste manual pendente.
## 30/11/2026 — Ajustes do verificador CI após a correção de um clique
- A CI #1379 encontrou apenas duas verificações estáticas desatualizadas: o XAML ainda tinha um vínculo de duplo clique duplicado (removido por completo) e a Ajuda precisava citar nominalmente `GetCurrentQuickPresentation`/`CloseCurrentQuickPresentation` para documentar o fluxo API + limpeza nativa.
- Correção: remover todas as ocorrências restantes do vínculo antigo no XAML e manter os nomes das duas ações API na explicação da Ajuda.
- Nenhuma alteração adicional na lógica funcional da projeção ou na limpeza de janelas.
## 30/11/2026 — CI #1380 SUCCESS: limpeza de popups e projeção bíblica com um clique
- [Windows build #1380](https://github.com/jabesguitar/Lyravoxen/actions/runs/46528934660), commit `3003c16014578cd9d4688cf054df2f9629a26688`: SUCCESS nos jobs `cloud-worker-tests` e `build`.
- `cloud-worker-tests`: todos os testes de serviços offline, cobertura da Ajuda, verificações C# estáticas, Workers/formulário e controle remoto aprovados.
- `build`: publicação Windows x64, testes de timeline/parser, Portable ZIP, pacote e instalador aprovados.
- Artefatos finais da CI #1380: Portable `15431210840` (86.754.668 bytes); Windows x64 `15430489873` (86.760.174 bytes); instalador `15431765872` (61.873.927 bytes).
- Mudanças entregues: limpeza combinada pela API do Holyrics e `WM_CLOSE` nativo de todas as janelas visíveis com título 'Apresentação Rápida'/'Quick Presentation'; verificação de janelas restantes antes de abrir a próxima; projeção imediata com clique único em versículo na grade ou no painel de leitura; remoção do vínculo de duplo clique; debounce de 110 ms para enviar apenas a seleção final.
- O CI #1379 falhou apenas em duas verificações estáticas desatualizadas; corrigidas no commit `3003c16`. A CI #1380 confirmou a suíte completa.
- **Teste manual ainda pendente:** usuário deve abrir o Portable, selecionar um versículo com um clique e verificar projeção imediata; selecionar outro e confirmar que o popup anterior fecha e apenas a janela atual permanece. Confirmar que a janela principal do Holyrics permanece aberta. Não redesenhar o layout aprovado.
- Backup pré-correção: `backup/bible-single-click-window-cleanup-2026-11-30-0894e07`.

## 30/11/2026 — Ajuste aprovado em análise: localização bíblica sem Enter entre Livro e Capítulo
- Base confirmada: branch `feature/lyrics-structure-fast-sync`, HEAD `ae14e0e66889aa30033e47de5edbb9088157f0e6`; o commit/CI #1381 é documental e a última compilação de código aprovada segue sendo a #1380 (`3003c16`).
- Evidência do usuário: a janela LOCALIZAÇÃO RÁPIDA mostra `Gênesis 10:1` e informa versículo inválido. A tela anterior da Central Bíblica deve continuar mostrando o mosaico dos 66 livros e as grades de capítulos/versículos; não redesenhar a distribuição.
- Diagnóstico no código: o fluxo atual exige Enter para confirmar Livro e novamente para Capítulo. A validação final consulta apenas `BibleVersesList.Items`, que é alimentada assincronamente pelo catálogo local; isso pode recusar um número válido enquanto a prévia local ainda carrega, mesmo quando a saída selecionada é o Holyrics.
- Próxima implementação: resultado único de livro seleciona automaticamente e avança para Capítulo após breve pausa de digitação; resultados ambíguos (ex.: 1/2 Samuel) continuam visíveis e exigem ↑/↓ + Enter; o número do Capítulo avança automaticamente para Versículo após breve pausa; Versículo mantém Enter como confirmação final da projeção. Backspace e Esc permanecem disponíveis.
- Ao usar uma versão Holyrics, a aplicação não deve rejeitar a referência por falta/atraso da lista local: a validação final cabe à API/versão Holyrics. Em fonte local, manter validação exata pelo número de versículos efetivamente carregado e aguardar a tarefa de catálogo quando necessário.
- Escopo: `MainWindow.QuickBible.cs`, atribuição/espera da tarefa de carregamento bíblico em `MainWindow.xaml.cs`, texto de Ajuda Bíblia e verificações em `tests/csharp_lint.py`. Não modificar o layout aprovado, projeção de um clique, limpeza dos popups do Holyrics, parser de 66 livros, Controle remoto ou qualquer outra aba.
- Backup criado antes do código: `backup/pre-bible-quick-entry-autoadvance-2026-11-30-ae14e0e` (base `ae14e0e`).
- Estado no registro: análise concluída; documentação pré-implementação registrada; código e CI ainda pendentes. Não declarar concluído antes de CI completa e teste manual.


## 30/11/2026 — IMPLEMENTAÇÃO CONCLUÍDA: localização bíblica automática Livro → Capítulo → Versículo
- **Solicitação do usuário:** ao abrir a aba Bíblia, manter a composição atual com os 66 livros, capítulos e versículos disponíveis; operar a localização rápida sem selecionar cada campo com o mouse. Livro único deve ser escolhido automaticamente; capítulo digitado deve levar automaticamente ao versículo; livros ambíguos precisam continuar oferecendo escolha segura.
- **Diagnóstico confirmado:** o fluxo anterior exigia Enter para confirmar Livro e Capítulo. Na etapa Versículo, a validação consultava somente `BibleVersesList.Items`, uma lista alimentada assincronamente pela prévia local. Quando a saída era o Holyrics e a prévia local ainda não estava carregada (ou tinha contagem/edição diferente), um versículo que existia no Holyrics podia ser recusado. Esse era o caminho que podia produzir a mensagem da captura `Gênesis 10:1` inválido.
- **Implementação no código:**
  - `src/Lyravoxen.Desktop/MainWindow.QuickBible.cs` — commit `7dd81365bb3d7215cea2cda079b9d9fe1ae44b6d`: avanço automático após pausa de 450 ms; livro com resultado único é selecionado e passa a Capítulo; resultados múltiplos mantêm as setas ↑/↓ e Enter para escolha; capítulo numérico válido passa a Versículo; Enter final confirma a referência e projeta. Enter/Tab continuam como avanço imediato opcional. Backspace corrige e Esc fecha. O temporizador é cancelado quando a digitação continua, evitando avançar com prefixo incompleto.
  - `src/Lyravoxen.Desktop/MainWindow.xaml.cs` — commit `7c32640848225653c3e7dd4184e1cefdc86165cb`: a tarefa de carregamento do catálogo local passa a ser guardada para que a entrada pela versão local possa aguardá-la.
  - `src/Lyravoxen.Desktop/MainWindow.Help.cs` — commit `10ce53fe9911909e18249fbbe504277c1d889b54`: Ajuda atualizada para explicar livro único automático, ambiguidades, capítulo automático e confirmação final.
  - `src/Lyravoxen.Desktop/MainWindow.xaml` — commit `408ae0149efdba94a6d051e94f25e76187513f8e`: texto de orientação do painel alinhado ao novo fluxo.
  - `tests/csharp_lint.py` — commit `842f9b76d16559aa596f34932dccc58d099f33ed`: verificações para avanço automático, prontidão do catálogo local e validação independente da saída Holyrics.
- **Validação por fonte:** quando uma versão Holyrics está selecionada, a contagem da prévia local não bloqueia a projeção; a versão selecionada no Holyrics valida o versículo. Quando uma versão local está selecionada, o aplicativo aguarda o catálogo e confere o número real de versículos carregados.
- **Preservação do que já funcionava:** layout da Central Bíblica não foi redesenhado; os livros/capítulos e a abertura padrão em Gênesis 1 foram mantidos; parser de 66 livros, abreviações/iniciais, favoritos/histórico, projeção por clique único e limpeza das janelas rápidas do Holyrics não foram alterados por esta etapa. Outras abas e o Controle remoto não foram modificados; não houve necessidade de atualizar sua versão.
- **Backup anterior ao código:** branch `backup/pre-bible-quick-entry-autoadvance-2026-11-30-ae14e0e`, baseada no commit `ae14e0e66889aa30033e47de5edbb9088157f0e6`.
- **CI #1389 — SUCCESS nos dois jobs:** [execução 46561656199](https://github.com/jabesguitar/Lyravoxen/actions/runs/46561656199), commit `842f9b76d16559aa596f34932dccc58d099f33ed`. `cloud-worker-tests` e `build` concluíram com sucesso. Foram aprovados continuidade, serviço offline, cobertura da Ajuda, verificações C# estáticas, Worker, formulário público, página do Controle móvel, publicação Windows, mecanismo nativo, teste de timeline e geração dos pacotes.
- **Artefatos da CI #1389 (não usar os arquivos antigos da #1380):**
  - Portable ZIP — ID `15446265917`, 86.756.054 bytes.
  - Windows x64 — ID `15445738200`, 86.761.661 bytes.
  - Instalador — ID `15446965056`, 61.879.472 bytes.
  - Download: abra [a execução #1389](https://github.com/jabesguitar/Lyravoxen/actions/runs/46561656199) e, em Artifacts, selecione `Lyravoxen-Windows-x64-portable` para o Portable.
- **Teste manual ainda pendente no computador do usuário:** abrir o Portable da #1389 com o Holyrics ativo; na aba Bíblia digitar `Gn` ou `Gênesis`, aguardar a seleção única e conferir o foco lógico em Capítulo; digitar `10`, aguardar Versículo; digitar `1` e pressionar Enter uma vez para projetar Gênesis 10:1. Conferir que não aparece mais a falsa mensagem de versículo inválido. Testar também `SAM`/`S A M` com ↑/↓ e Enter, `1SM`, Backspace, Esc e uma fonte local. A confirmação real de projeção com a instalação/licença do Holyrics depende desse teste manual.
- **Estado atual:** implementação e CI concluídas; aguardando somente validação prática do usuário no Portable. Não reabrir o layout nem alterar outros módulos sem evidência de falha.

## Próxima ação
Testar o Portable da CI #1389 com o Holyrics aberto usando primeiro `Gênesis 10:1`, depois os casos ambíguos `SAM` e `S A M`. Registrar o resultado observado antes de qualquer nova alteração.


## 01/12/2026 — NOVA ETAPA PLANEJADA: telas exclusivas Favoritos/Histórico e acabamento visual do Cadastro de Letras
- **Base verificada:** branch `feature/lyrics-structure-fast-sync`, HEAD antes da etapa `90c0145cabd6f729d9fea5ee8c66312ca7899b42`. Última etapa de código é a localização rápida Livro → Capítulo → Versículo; CI #1389 passou e os artefatos daquela compilação não incluem as mudanças visuais desta etapa.
- **Backup criado antes de qualquer alteração de código:** `backup/bible-shortcuts-lyrics-layout-2026-12-01-90c0145`, apontando para `90c0145cabd6f729d9fea5ee8c66312ca7899b42`.
- **Solicitação atual — Bíblia:** Favoritos e Histórico deixam de ser duas listas horizontais pequenas dentro da área de leitura. Devem abrir como duas visualizações exclusivas, ocupando toda a área de trabalho da aba Bíblia, com ação clara de voltar à Central Bíblica. Selecionar uma referência deve reutilizar a navegação já existente e não alterar parser, fonte, seleção de livro/capítulo/versículo, projeção nem persistência.
- **Solicitação atual — Cadastro de Letras:** somente reorganização XAML/layout. Compactar cabeçalho de metadados; dar à grade de blocos a altura restante da aba; manter painel direito com prévia e ferramentas/tabs Letra, Buscar e Sincronizar; mover Cancelar edição/Salvar cadastro para a base do painel direito; remover a barra inferior larga. Corrigir o estilo de seleção/hover/foco de `SubTabItemStyle` no modo escuro para usar azul/ciano claro legível, sem texto branco sobre fundo branco.
- **Restrições obrigatórias:** não alterar lógica C#, eventos de busca, importação, geração de blocos, sincronização, atalhos, projeção, salvamento, rascunhos, biblioteca, integração Holyrics ou Controle remoto. Preservar nomes de controles e handlers. Não atualizar versão do Controle; não é escopo desta etapa. Ajuda só será atualizada se a navegação das novas telas exigir orientação.
- **Estado:** plano e backup registrados; implementação, testes estáticos, CI e nova compilação Windows ainda pendentes. Não declarar concluído até CI completa e teste visual/manual.

## Próxima ação
Implementar as duas mudanças exclusivamente na composição visual da aba Bíblia e do Cadastro de Letras, mantendo os controles existentes e seus eventos. Adicionar regressões estáticas para exigir as visualizações exclusivas e garantir que o fluxo funcional do Cadastro permaneça intacto.


## 01/12/2026 — IMPLEMENTAÇÃO VISUAL ENTREGUE À CI: Favoritos/Histórico exclusivos e Cadastro de Letras ampliado
- **Base/backup:** branch `feature/lyrics-structure-fast-sync`; backup pré-alteração `backup/bible-shortcuts-lyrics-layout-2026-12-01-90c0145` (HEAD `90c0145cabd6f729d9fea5ee8c66312ca7899b42`).
- **Bíblia — código:** `MainWindow.xaml` commit `97070a623e722674e175fe62ec53f158fecf029b`; `MainWindow.xaml.cs` commit `4345d7e4778dd7f84893e0032eef5e4ee79312e7`.
  - Os botões Favoritos e Histórico abrem uma tela ampla sobre a área principal da Central Bíblica, ocultando visualmente os painéis de livros/capítulos/versículos. A tela tem abas Favoritos/Histórico e botão Voltar à Bíblia.
  - Os nomes `BibleFavoritesList` e `BibleHistoryList`, a persistência JSON, o evento existente `BibleShortcutList_MouseDoubleClick` e a chamada `LocateBibleReferenceAsync(project: false)` foram preservados. A seleção no histórico/favoritos localiza a referência sem disparar projeção automática.
- **Cadastro de Letras — apenas XAML:** cabeçalho de metadados compactado; removido o rodapé externo largo para a grade de blocos usar a altura restante; estado do rascunho e ações Cancelar/Salvar foram movidos para a base do painel direito, abaixo das ferramentas e prévia. Busca, geração, cartões, sincronização, projeção, salvamento e atalhos C# não foram alterados.
- **Tema:** estilo selecionado/hover das abas internas ajustado para azul/ciano claro (`#8DEBFF`, fundo azul) no modo escuro, evitando branco sobre branco.
- **Verificações adicionadas:** `tests/csharp_lint.py`, commit `9767081c79a29fcbc8f6b98a01580da60c0a552a`, exige os eventos da visualização exclusiva, preservação dos controles de salvar/cancelar e cor de seleção clara.
- **Escopo preservado:** não houve alteração em Controle remoto, versão do Controle, motores de letra, sincronização, projeção, biblioteca ou integração Holyrics. Ajuda não foi alterada porque os botões e o retorno são autoexplicativos; pode ser atualizada se o teste revelar necessidade.
- **Histórico de edição:** uma tentativa intermediária de edição do XAML produziu um arquivo truncado; ela foi imediatamente revertida usando a cópia integral do backup, antes da aplicação final. O arquivo atual voltou ao tamanho íntegro (~98 KB) e os contadores estruturais de Grid/TabControl/TabItem/StackPanel estão equilibrados. A compilação/CI é a validação definitiva restante.
- **CI:** commit de código/lint `9767081c79a29fcbc8f6b98a01580da60c0a552a`; execução associada [#1397](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565039902), inicialmente em fila. Execuções intermediárias #1392–#1396 foram canceladas/substituídas durante a sequência de commits; não usar artefatos dessas execuções como versão final.
- **Estado:** alterações enviadas, aguardando CI completa e validação visual no Portable novo. Não declarar concluído até build Windows e teste manual das duas áreas.

## Próxima ação
Acompanhar a CI #1397. Se passar, baixar o Portable recém-gerado e testar: (1) Favoritos e Histórico ocupam a área toda e retornam à Bíblia; (2) duplo clique em referência localiza sem projetar automaticamente; (3) Cadastro de Letras mantém busca, blocos, prévia, salvar/cancelar e sincronização; (4) abas internas ficam azul claro selecionadas no modo escuro.


### Correção da Ajuda e resultado de CI intermediária (01/12/2026)
- A CI #1398 [falhou na etapa Check Help coverage](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565044221), exclusivamente porque o novo botão `← Voltar à Bíblia` ainda não estava documentado. Os testes offline passaram; o job Windows foi corretamente ignorado pelo bloqueio de cobertura.
- Correção aplicada em `MainWindow.Help.cs`, commit `a5be84c8e661828b2b13e6eb9f4dade0dbc38bf7`: nova seção explica como abrir Favoritos/Histórico em tela ampla, localizar por duplo clique sem projetar automaticamente e retornar à Bíblia.
- Próxima CI após a atualização da Ajuda: #1400 (46565134116), estado inicial `pending`. Ainda não há Portable novo desta etapa.


### Ajustes adicionais após CI #1398 (01/12/2026)
- A Ajuda foi corrigida para documentar o botão literal `← Voltar à Bíblia` (commit `a5be84c8e661828b2b13e6eb9f4dade0dbc38bf7`), resolvendo a única falha de cobertura da CI #1398.
- O estilo `SubTabItemStyle` também recebeu gatilhos próprios para `IsSelected` e `IsMouseOver`, com texto ciano claro e fundo azul (commit `c78b864839338c86dd8cd264c44154e00efff8bc`). Isso é necessário porque o estilo explícito das abas internas não herda os gatilhos do estilo implícito global.
- Foi criada e removida uma cópia XAML em caminho incorreto durante o ajuste; o arquivo duplicado foi removido no commit `deebc319dbb79de37d9f1db711d552b48c75067b`. O arquivo correto permanece `src/Lyravoxen.Desktop/MainWindow.xaml`.
- CI mais recente para o XAML corrigido: [#1404](https://github.com/jabesguitar/Lyravoxen/actions/runs/46565238020), commit `c78b864839338c86dd8cd264c44154e00efff8bc`, em execução. Não baixar nem testar artefatos de runs anteriores cancelados.


### Comportamento final da seleção de Favoritos/Histórico
- Ao dar duplo clique em uma referência, o painel exclusivo agora fecha automaticamente, a Central Bíblica volta a aparecer e a referência é localizada com `LocateBibleReferenceAsync(project: false)`. A projeção continua manual/segura, sem disparo acidental. Código: commit `072102301e1eca8021e8efadda7b98e1f76054d3`.
- A Ajuda descreve o retorno automático e o botão Voltar à Bíblia: commit `5f790000438ed335294551d35f48017e2de81b1b`.
- CI #1407 (execução `46565434172`) foi iniciada para essa revisão; no momento deste registro ainda estava em execução, sem artefatos novos.


## 01/12/2026 — Revisão visual guiada pelas imagens do usuário: três sub-abas Bíblicas e editor em duas colunas
- **Pedido confirmado pelo usuário:** na Bíblia, usar sub-abas reais `Bíblia | Favoritos | Histórico` no mesmo espaço. Bíblia contém os versículos; Favoritos e Histórico substituem a área de leitura, sem faixa vazia de 84/86 px. Trocar sub-aba não pode alterar busca, livro, capítulo nem seleção. Duplo clique em referência guardada retorna à sub-aba Bíblia, localiza a referência e não projeta automaticamente.
- **Cadastro de Letras:** a coluna esquerda (área marcada em vermelho) deve ocupar toda a altura e largura disponível para a grade de blocos. A coluna direita (verde) reúne no topo título/intérprete e busca/fontes/estado; abaixo ficam as abas Projetar/Letra/Buscar/Sincronizar e prévia; no rodapé da direita ficam o aviso de rascunho e os botões Cancelar/Salvar. O rótulo redundante “CADASTRO DE LETRAS” junto aos campos foi removido. Botões compactados sem alterar seus eventos.
- **Contraste:** estilo de abas internas recebe estado selecionado azul-ciano claro (`#8DEBFF`) e fundo azul escuro, em especial Projetar/Letra/Buscar/Sincronizar no modo escuro.
- **Preservação funcional:** não alterar serviços, armazenamento JSON de Favoritos/Histórico, parser de referências, carregamento da Bíblia, projeção Holyrics, busca, geração de blocos, sincronização, atalhos, autosave, edição, catálogo, biblioteca offline ou Controle remoto. A mudança bíblica só reorganiza os três ListBoxes já existentes dentro de um único TabControl. A mudança de cadastro é XAML/layout; eventos e nomes dos controles são preservados.
- **Ajuda:** atualizada para explicar as três sub-abas e o retorno automático após duplo clique.
- **Testes estáticos:** `tests/csharp_lint.py` atualizado para exigir as três sub-abas, a leitura dentro da sub-aba Bíblia, ausência da faixa fixa vazia, retorno após seleção e contraste ciano.
- **Validação pendente:** build Windows/Portable e teste visual real. Não considerar finalizado antes da CI e do teste no Portable. Controle remoto não precisa de alteração; seus recursos não fazem parte deste ajuste.


### Preservação adicional de controle do Cadastro de Letras
- Na reorganização da coluna direita, o texto de estado `ManualSyncProgressText` foi mantido no rodapé junto de Cancelar/Salvar, pois o código de sincronização manual atualiza esse controle. Nenhum handler ou serviço de sincronização foi alterado.
- O teste estático passou a exigir que esse controle continue no XAML.


### CI e cobertura da Ajuda — correção dos rótulos após reorganização visual
- A execução #1409 [falhou apenas na cobertura da Ajuda](https://github.com/jabesguitar/Lyravoxen/actions/runs/46568231841): a interface passou a exibir o rótulo compacto `▣ Salvar · Ctrl+S` e o botão existente `☆ Favoritar`, mas a Ajuda não continha essas duas legendas literais.
- A Ajuda foi atualizada com os dois rótulos e com a explicação das três sub-abas reais `Bíblia | Favoritos | Histórico`. A falha era de documentação/coverage, não dos testes de mídia offline.
- O status de sincronização manual `ManualSyncProgressText` também foi mantido no rodapé da coluna direita, preservando todas as referências usadas pelo código existente.


## 01/12/2026 — Correção efetiva do layout no XAML (não apenas documentação)
- **Falha identificada:** a revisão anterior atualizou textos da Ajuda e registros, mas o XAML da branch ainda mantinha o TabControl de Favoritos/Histórico com Height=84 e o BibleReadingList fora dele. O editor ainda tinha cabeçalho horizontal com “CADASTRO DE LETRAS” e rodapé atravessando a tela. Portanto, a mudança visual anterior não estava implementada como o usuário pediu.
- **Correção aplicada diretamente ao arquivo que compila a janela:** `src/Lyravoxen.Desktop/MainWindow.xaml`.
- **Bíblia:** a única área de leitura agora é um TabControl chamado `BibleSubTabs`, com três abas reais: `Bíblia` (contém o BibleReadingList), `Favoritos` e `Histórico`. A faixa fixa de 84/86 px e a linha separada dos versículos foram removidas. O duplo clique em Favoritos/Histórico seleciona primeiro a aba Bíblia e localiza a referência sem projetar.
- **Cadastro de Letras:** o Grid raiz agora tem duas colunas. A esquerda preserva integralmente o painel/grade de blocos existente e ocupa toda a altura. A direita tem três linhas: metadados e busca no topo; painel de prévia/abas no centro; aviso de rascunho, estado da sincronização manual e botões originais Cancelar/Salvar no rodapé. O rótulo redundante “CADASTRO DE LETRAS” junto aos campos foi removido.
- **Contraste:** estilo das sub-abas selecionadas usa texto ciano claro `#8DEBFF` sobre azul escuro; o estilo geral de TabItem também deixa de usar texto branco no estado selecionado.
- **Preservação:** os ListBoxes existentes, bindings dos metadados, Click handlers, preview, abas internas, controles de sincronização manual, Cancelar/Salvar, serviços bíblicos, Holyrics, armazenamento e Controle remoto não foram reescritos. O ajuste é de composição visual e retorno de navegação.
- **Ajuda:** os textos de Ajuda que descrevem Bíblia/Favoritos/Histórico e salvar/favoritar permanecem alinhados com as legendas reais dos botões. O Controle remoto não requer alteração para este layout de desktop.
- **Validação obrigatória:** CI Windows precisa concluir build, pacote Portable e instalador. Só considerar a mudança entregue depois de confirmar os artefatos da execução desta revisão.


## FECHAMENTO — Implementação e CI #1522 aprovadas (02/12/2026)
- **Commit de código validado:** `00070a46cd64902da81e6fc3e5e80aaaaa659bca` na branch `feature/lyrics-structure-fast-sync`.
- **Workflow:** [#1522 — success](https://github.com/jabesguitar/Lyravoxen/actions/runs/46926044802). Jobs `cloud-worker-tests` e `build` concluídos com sucesso.
- **Validações:** protocolo de continuidade, serviço offline, Help coverage, C# static checks, Cloudflare Worker, formulário público (25 verificações), Playwright móvel (incluindo seletores bíblicos, ausência de projeção automática, ordem/altura da prévia e QR), build WPF, engine nativa, bundle, uBlock Origin Lite, cue timeline, ZIP e instalador.
- **Correção intermediária identificada:** o primeiro build falhou por falta de `using Lyravoxen.Models;` em `MainWindow.Remote.cs`; corrigido no commit acima. A rodada final compilou e empacotou com sucesso.
- **Artefatos gerados (não expirados):** `Lyravoxen-Windows-x64-portable` ID `15632495688` (86.777.135 bytes); `Lyravoxen-Windows-x64` ID `15632440648` (86.783.901 bytes); `Lyravoxen-Installer-Windows-x64` ID `15632221052` (61.881.779 bytes).
- **Escopo concluído:** Estúdio desktop com grade compacta 244×150 e três colunas; cartões exibem apenas “Bloco N” e letra, mantendo metadados internos e lógica de sincronização. Bíblia móvel com seletores Livro/Capítulo/Versículo que atualizam seleção/prévia sem projetar; botão Projetar confirma. QR reposicionado entre ações e prévia, sem alterar tamanho/classe; prévia intermediária em 155–175 px.
- **Preservação:** sem alteração da ordem dos controles da aba Cadastro de Letras, nem dos comandos antigos de busca/navegação/projeção, player/áudio, fila, pedidos, biblioteca, sincronização ou integração Holyrics.
- **Limite da validação:** Playwright e build Windows passaram. Falta teste físico no computador/celular do usuário, inclusive seleção de livro/capítulo/versículo com catálogo real e projeção no Holyrics. Nenhum merge em `main` foi realizado.
- **Próxima ação:** baixar o instalador ou ZIP do run #1522, instalar/testar e relatar qualquer diferença visual ou funcional concreta. Não refazer etapas automáticas já aprovadas sem evidência de regressão.


## 02/12/2026 — Nova etapa autorizada: limites de versículo e failover automático
- Pedido: limitar capítulo e versículo ao máximo real da fonte bíblica selecionada; valores excedentes devem corrigir para o último válido (ex.: Habacuque 3:20/21/201 → 3:19, se essa for a contagem da versão). Corrigir YouTube→offline→YouTube para manter posição, volume e letra, retorno sem clique e investigar atraso relatado de aproximadamente 4 s.
- Evidências: capturas image(20261202-194405).png, image(20261202-195446).png e image(20261202-195556).png. Bíblia mostra Habacuque 3 com entrada 201; no failover o usuário relata que offline começou do início e com volume diferente, e o YouTube só voltou após clicar Play.
- Auditoria: MainWindow.QuickBible.cs já limita capítulo; o campo de versículo acumula até três dígitos e a confirmação valida genericamente 1–176, rejeitando em vez de limitar ao máximo do capítulo. A contagem deve vir da versão/catalogo correto, não ser inventada nem misturada com outra tradução. MainWindow.MediaFailover.cs captura GetPlaybackSeconds(), passa posição para PlayLocalAudio e busca após MediaOpened; PlayLocalAudio aplica OfflineVolumeSlider.Value. Retorno depende de timer de 1 s, sonda HTTP e confirmação do player; investigar por que o autoplay não foi confirmado no teste físico.
- Escopo autorizado: localização rápida da Bíblia e fonte de contagem; failover, posição, volume e monitor; testes diretamente relacionados; Ajuda; Controle remoto apenas se necessário comprovado. Não alterar Cadastro, Pedidos, fila, outras abas, layout global ou integração compartilhada sem necessidade mínima. Não mesclar em main.
- Critérios: capítulo acima do total volta ao último; versículo acima do total do capítulo volta ao último e projeta referência válida; fonte respeitada; áudio offline inicia na posição capturada e mantém volume; YouTube reassume automaticamente após confirmação de PLAYING/alinhamento; sem áudio duplicado, perda de cues ou alteração de rascunho.
- Backup criado: backup/pre-bible-clamp-failover-resume-2026-12-02-2679701 a partir do HEAD 2679701e34a8a1e2dc10317795b87eeaec95f594. CI #1576 anterior cancelada; #1575 foi sucesso apenas documental, não valida failover.
- Estado: pré-registro e backup concluídos; código ainda não alterado. Próxima ação: obter contagem real da fonte selecionada e rastrear estado/posição/volume no exato momento da troca; implementar, testar e atualizar documentação.


## 02/12/2026 — Implementação da Bíblia e do failover enviada à validação
- Commits de código: 16a5d12c49c5aabf749999f52d197e9378705507 (volume YouTube→offline, volume offline→YouTube, autoplay silenciado até confirmar PLAYING, monitor 1,5 s); f4e079ae568e4d4e93cc297b65c5aa0767bca0b8 (seek offline reaplicado e conferido após MediaOpened; testes dos limiares; Ajuda Ao Vivo); 0232a418cf69a3bbf6dc3e1864fb9013a5b25d7d (função de clamp e testes 20/21/201→19); fce3b46a2cf612166086ab61b3193dfe8f2ff1cf (saída Holyrics não aguarda catálogo local; Ajuda Bíblia).
- Bíblia: máximo de versículos vem da lista real carregada para o capítulo na prévia local. Ao digitar um valor excedente, o campo é limitado e a confirmação usa o máximo. Se a saída for Holyrics e a prévia local ainda não estiver disponível, a localização não bloqueia o Holyrics; a validação é delegada à própria saída. A contagem local e a tradução Holyrics continuam explicitamente distintas.
- Failover: o player envia o volume atual no heartbeat de 200 ms; o volume é aplicado ao arquivo local e transferido de volta ao YouTube. A retomada online usa autoplay inicialmente mudo e restaura o volume quando o estado PLAYING chega. O seek local é reaplicado e a posição efetiva é medida antes de declarar alinhamento. Limiares do monitor passaram para 1,5 s; a sondagem de rede segue como sinal secundário.
- Ajuda do Ao Vivo e da Bíblia atualizada. Controle remoto não alterado: não há controle móvel relacionado a esses dois comportamentos que precise mudar.
- CI: #1579 (commit 16a5d12) e #1580 (f4e079a) falharam no C# static checks porque a versão inicial aguardava a prévia local antes de prosseguir com a saída Holyrics. Correção aplicada em fce3b46. #1581 (0232a41) foi interrompida por push posterior. Execução #1582 (fce3b46) estava em andamento na hora deste registro; confirmar o resultado final e artefatos antes de instalar.
- Validação ainda pendente: build WPF/Windows, testes Timeline, geração de Portable/instalador e teste físico de queda/retorno da internet, conferência do volume e do ponto real. O CI não substitui o teste no computador do usuário.
