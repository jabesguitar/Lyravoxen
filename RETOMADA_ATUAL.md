# RETOMADA ATUAL — Lyravoxen: projeção automática e identificação de Pedidos (30/11/2026)

## Objetivo ativo
Fazer qualquer vídeo tocar com a sincronização já salva, sem exigir preparação prévia pela aba Pedidos/Próxima música, e separar título/intérprete do remetente em Pedidos.

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Ponto de partida:** `3a41b18e263f21ad3f10fb961cb2777218278fed`  
**Backup prévio:** `backup/pre-auto-sync-requests-metadata-2026-11-30-3a41b18`  
**Histórico detalhado:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Mudanças desta etapa
- Carregamento direto consulta metadados do vídeo mesmo quando não houve preparação prévia.
- Procura uma única ficha com cues temporizados na Biblioteca/arquivo permanente, com título e intérprete compatíveis.
- Usa snapshot de reprodução; ficha salva original não é alterada.
- Correspondência ambígua ou metadados não confiáveis não forçam letra.
- Pedidos separa o intérprete (`Artist`) do grupo/remetente (`Group`).
- Preserva o nome enviado pelo formulário em `SubmittedName`; usa título limpo derivado do vídeo só quando confiável.
- O workspace respeita edições manuais de título/intérprete.
- Interface distingue INTÉRPRETE e PEDIDO POR.
- Botões têm contraste reforçado em hover, pressionado, foco e desabilitado.

## Validação desta etapa
- [ ] C# static checks.
- [ ] Timeline tests com título contendo playback/legendado/ao vivo/tom abaixo.
- [ ] Build WPF / Windows x64.
- [ ] ZIP portable e instalador.
- [ ] Teste físico: iniciar música diretamente em Ao Vivo sem preparar em Pedidos; confirmar projeção por sincronização salva.
- [ ] Testar gravação diferente da mesma música com ficha única salva.
- [ ] Testar duas fichas possíveis; nenhuma deve ser usada se houver ambiguidade.
- [ ] Pedidos: conferir título/intérprete separados do remetente e título original preservado.
- [ ] Conferir rótulos dos botões pressionados/desabilitados.
- [ ] Testar integração física com Holyrics/projetor.

A CI valida código/build, mas não substitui teste de reprodução e projeção física.

## Próxima ação
Executar os verificadores e a compilação no Actions; depois abrir o artefato da execução atual no computador e validar os cenários físicos acima. Não mesclar em `main` antes dessas confirmações.
