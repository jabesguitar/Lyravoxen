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
