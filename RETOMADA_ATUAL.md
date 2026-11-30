## 30/11/2026 — RETOMADA PRIORITÁRIA: reconstrução da Central Bíblica

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**HEAD de partida:** `6d7f241c4bca363359f3cd4c25c750bc4a41dd11` — Windows build #1339 SUCCESS (documentação/continuidade; não inclui a nova Bíblia).  
**Backup pré-código:** `backup/pre-bible-workspace-rebuild-2026-11-30-6d7f241`.

### Pedido aprovado nesta etapa
Reconstruir a Central Bíblica dentro do Lyravoxen, começando a interface do zero a partir das capturas do Holyrics: usar toda a área útil, sem cabeçalho/logo que comprima a tela; leitura/versículos em coluna à esquerda; livros em cartões coloridos e capítulos/versículos em grades à direita; pesquisa incremental por prefixo que restrinja os livros enquanto digita (ex.: `OS` → Oseias; prefixos ambíguos exibem as opções); capítulo e versículo devem ficar disponíveis imediatamente ao escolher o livro. Aplicar a identidade azul do Lyravoxen, do tom claro ao escuro conforme os grupos bíblicos. Atualizar a Ajuda e, existindo a versão móvel, melhorar a pesquisa bíblica do Controle sem quebrar os comandos atuais.

### Auditoria do estado real antes da implementação
- O usuário forneceu duas capturas do Holyrics; a primeira é a referência principal: leitura em coluna lateral, mosaico de livros, capítulos e versículos, com seletor de versão. A segunda mostra um painel intermediário inadequado que não deve ser reproduzido.
- A branch atual tem Central Bíblica com parser de 66 livros, seleção de capítulos/versículos, prévia, projeção Holyrics e projeção própria. O layout atual ainda é comprimido por título/descrição e organiza 4 colunas independentes, distante da captura.
- `BibleReferenceParser` e `BibleReaderService` já existem. Preservar parser, tabela de capítulos, cache local e tratamento de referências completas. Adicionar apenas o que for necessário para lista de sugestões e filtro incremental.
- A fonte real ARC/versões do Holyrics é acessada por `HolyricsClient`; a prévia local pode ser de outra tradução. Nunca rotular texto local como ARC SBB 2009 se não for exatamente essa edição. A projeção da versão Holyrics continua usando o identificador selecionado/licenciado no próprio Holyrics.
- O Controle móvel já tem a aba Bíblia e os comandos `ref`, `prev`, `next`, `chprev`, `chnext`, `project` e `clear`. Preservar esses contratos; melhoria móvel prevista: sugestões de nomes de livros no campo de referência, mantendo a digitação livre.

### Escopo de alteração autorizado
- Desktop: somente `MainWindow.xaml` na seção `BibleWorkspaceTab`, lógica de seleção/pesquisa/leitura bíblica em `MainWindow.xaml.cs`, `MainWindow.QuickBible.cs`, propriedades de apresentação/filtragem no `BibleReferenceParser.cs`, e a seção Bíblia em `MainWindow.Help.cs`.
- Controle móvel: somente o campo e as sugestões da seção `p-bible` em `Services/RemoteControlServer.cs`; sem modificar reprodução, áudio, fila, Pedidos ou abas Letras/Ao vivo.
- Testes: regressões do parser e verificações estáticas de layout/Ajuda/controle bíblico.
- Não alterar player, áudio, sincronização de letras, Estúdio, Pedidos, biblioteca offline, projeção de letras, fluxo geral de navegação, nem mesclar em `main`.

### Plano visual/funcional
1. Remover o título/descrição interno redundante e usar o espaço integral da aba.
2. Construir toolbar compacta com versão Holyrics/local, atualizar Holyrics, busca, localizar e controles de voz existentes.
3. Coluna de leitura à esquerda com referência, tradução/prévia identificada e lista de versículos selecionáveis.
4. Área direita com livros em mosaico; grupos por gênero bíblico em uma paleta de azuis; abaixo, placas grandes de capítulos e versículos. Seleção de livro carrega imediatamente o capítulo 1; ao digitar prefixo único, seleciona o livro e preenche capítulos/versículos automaticamente.
5. Reaproveitar projeção, anterior/próximo, atalhos, reconhecimento de voz e seleção de versão existentes.
6. Incluir favoritos/histórico de referências como atalhos rápidos, sem interferir no fluxo de leitura.
7. Controle móvel: datalist/sugestões de livros no input existente; os botões e comandos continuam idênticos.
8. Atualizar Ajuda e registrar resultados/testes em cada marco.

### Testes de aceite
- `O` mostra mais de uma opção; `OS` restringe a Oseias; `Ob` restringe a Obadias; `Jo 3:16`, `Sl 23` e `1 Co 13:4-7` preservam referência e intervalo.
- Seleção de livro preenche capítulos; seleção de capítulo preenche versículos; seleção no painel de leitura e no mosaico mantém o mesmo versículo selecionado.
- Favorito/histórico reabre uma referência sem projetar automaticamente; Projetar/Enter envia apenas quando solicitado.
- A seleção ARC/versões Holyrics e a saída própria/local continuam distinguíveis; nenhum texto local é anunciado como tradução Holyrics.
- Controle móvel sugere os 66 livros e mantém os comandos atuais.
- Executar testes C# de parser/timeline, C# static, Help coverage, testes mobile/Worker, build WPF/Windows, publicação Portable/Windows/Instalador e revisar diff contra o backup.
- Teste físico final continua necessário para conferir layout em resolução real, ARC instalada, seleção/projeção no Holyrics e controle por celular.

### Status
- [x] Leitura dos arquivos normativos e estado anterior concluída.
- [x] CI #1339 confirmada SUCCESS.
- [x] Backup de branch criado antes do código.
- [x] Registro pré-implementação preparado antes de editar o código.
- [ ] Implementação e testes.
- [ ] CI completa e artefatos.
- [ ] Teste manual no computador/Holyrics/celular.

**Próxima ação:** finalizar a implementação isolada da Central Bíblica e atualizar Help/controle; não tocar nas partes funcionais fora do escopo acima.

---

# RETOMADA ATUAL — Lyravoxen: projeção automática e metadados de Pedidos (30/11/2026)

## Objetivo ativo
Fazer qualquer vídeo tocar com a sincronização salva, sem exigir preparação prévia pela aba Pedidos/Próxima música, e distinguir título/intérprete de quem enviou o pedido.

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Commit de código:** `3b42a5480ebb4988d2f1bd65a96019a8e958177c`  
**HEAD validado pela CI #1335:** `52c0264435a2bb6a9dda315d75a89f73f39d9fb1`  
**Backup anterior às alterações:** `backup/pre-auto-sync-requests-metadata-2026-11-30-3a41b18`  
**Histórico detalhado:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Alterações concluídas
- Carregamento direto consulta o vídeo mesmo sem preparação prévia e tenta encontrar uma única ficha já sincronizada por título/intérprete.
- Reutiliza cues temporizados por snapshot da reprodução atual; a ficha de origem permanece intacta.
- Correspondências ambíguas não projetam uma letra possivelmente errada.
- Pedidos separa intérprete (`Artist`) do grupo/remetente (`Group`), preserva o título original (`SubmittedName`) e mostra “TÍTULO INFORMADO” quando difere do título identificado.
- Identificação pelo oEmbed é cacheada por VideoId; intérpretes conhecidos são copiados antes do await para evitar enumerar coleções da UI em continuação assíncrona.
- Limpeza de títulos remove playback, legendado, ao vivo, parênteses e indicações de tom abaixo/acima/alto/baixo.
- Estados hover, pressionado, foco e desabilitado dos botões mantêm rótulos legíveis.

## CI #1335 — SUCCESS
- [Execução Windows build #1335](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243) — os dois jobs concluíram com sucesso.
- Testes incluíram continuidade, offline media, C# static, formulário, controle remoto Playwright (153 ok/0 falhas), Rust, WPF, timeline e empacotamento.
- Portable: [ID 15407832576](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407832576).
- Windows x64: [ID 15408563395](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15408563395).
- Instalador: [ID 15407344339](https://github.com/jabesguitar/Lyravoxen/actions/runs/46482892243/artifacts/15407344339).

## Validação física pendente
- [ ] Abrir portable/instalador no computador afetado.
- [ ] Iniciar diretamente uma faixa com sincronização salva sem preparar em Pedidos e conferir projeção automática.
- [ ] Testar gravação diferente da mesma música com ficha única salva e caso ambíguo.
- [ ] Conferir título, intérprete, pedido por e título original em Pedidos.
- [ ] Verificar leitura dos rótulos dos botões pressionados/desabilitados.
- [ ] Confirmar apresentação no telão e integração real com Holyrics.

A CI confirma testes e empacotamento, não o comportamento físico do player/projetor.


## Nova etapa — desmarcar sincronização salva incorreta (30/11/2026)
- Pedido confirmado: link direto e preparação Próxima/Pedidos funcionaram; adicionar apenas opção para suspender uma letra salva incorreta e buscar outra, sem alterar o restante.
- Backups: `backup/pre-live-saved-lyrics-optout-2026-11-30-cb8fd9c` e `backup/pre-saved-sync-optout-hotfix-2026-11-30-a8c9e0d`.
- CheckBox “Usar sincronização salva” marcado por padrão quando há tempos. Desmarcar suspende os cues só na sessão atual, limpa projeção própria/Holyrics, permite buscar outra versão e não modifica o cadastro original. Marcar novamente restaura a cópia dos tempos em memória. Resultado de catálogo só substitui após “Salvar cadastro”.
- Rascunho pendente impede reativar a sincronização até salvar/cancelar, preservando a edição.
- CI #1337 aprovou a opção de desmarcar; o hotfix de busca posterior está em validação pela #1338. Teste físico: desmarcar, buscar/usar outra, restaurar a anterior e conferir que a ficha original continua preservada.

## CI #1337 — SUCCESS
- [Execução Windows build #1337](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370), commit `a8c9e0d382805f9df045c3a88e8d13a768a6390b`: ambos os jobs aprovados.
- Portable: [ID 15409959625](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15409959625).
- Windows x64: [ID 15412351109](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412351109).
- Instalador: [ID 15412570454](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412570454).
- Ajuda recebeu a instrução para desmarcar, pesquisar outra versão e restaurar a sincronização original.
- Hotfix posterior: permitir pesquisa quando a ficha rejeitada também contém texto completo e evitar rascunho automático de intérprete antes da escolha. Aguardar CI #1338.

## Próxima ação
Validar a CI #1338 e testar no PC: desmarcar uma sincronização incorreta, pesquisar/aplicar outra versão, restaurar a anterior e confirmar que a ficha original permanece intacta. Não modificar os fluxos de reprodução aprovados e não mesclar em `main` antes dos testes.
