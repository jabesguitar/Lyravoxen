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

## Próxima ação
Baixar o portable #1335, testar no Windows afetado a reprodução direta com sincronização salva, conferir os cartões e a leitura dos botões, e validar projeção real/Holyrics. Registrar os resultados físicos antes de qualquer merge em `main`.


## Nova etapa — desmarcar sincronização salva incorreta (30/11/2026)
- Pedido confirmado: link direto e preparação Próxima/Pedidos funcionaram; adicionar apenas opção para suspender uma letra salva incorreta e buscar outra, sem alterar o restante.
- Backup: `backup/pre-live-saved-lyrics-optout-2026-11-30-cb8fd9c`.
- CheckBox “Usar sincronização salva” marcado por padrão quando há tempos. Desmarcar suspende os cues só na sessão atual, limpa projeção própria/Holyrics, permite buscar outra versão e não modifica o cadastro original. Marcar novamente restaura a cópia dos tempos em memória. Resultado de catálogo só substitui após “Salvar cadastro”.
- Rascunho pendente impede reativar a sincronização até salvar/cancelar, preservando a edição.
- CI desta etapa pendente. Teste físico: desmarcar, buscar/usar outra, restaurar a anterior e conferir que a ficha original continua preservada.

## CI #1337 — SUCCESS
- [Execução Windows build #1337](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370), commit `a8c9e0d382805f9df045c3a88e8d13a768a6390b`: ambos os jobs aprovados.
- Portable: [ID 15409959625](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15409959625).
- Windows x64: [ID 15412351109](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412351109).
- Instalador: [ID 15412570454](https://github.com/jabesguitar/Lyravoxen/actions/runs/46489394370/artifacts/15412570454).
- Ajuda recebeu a instrução para desmarcar, pesquisar outra versão e restaurar a sincronização original.
- Hotfix posterior: permitir pesquisa quando a ficha rejeitada também contém texto completo e evitar rascunho automático de intérprete antes da escolha. Aguardar CI #1338.

## Próxima ação
Validar a CI #1338 e testar no PC: desmarcar uma sincronização incorreta, pesquisar/aplicar outra versão, restaurar a anterior e confirmar que a ficha original permanece intacta. Não modificar os fluxos de reprodução aprovados e não mesclar em `main` antes dos testes.
