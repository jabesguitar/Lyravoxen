# RETOMADA ATUAL — Isolamento de rascunhos e sincronização automática de Pedidos (30/11/2026)

**Repo:** jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Backup:** `backup/pre-live-request-isolation-2026-11-30-609fbaa`  
**Relatório:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Alterações feitas nesta rodada
- O modal de substituir letra foi removido do caminho de busca do Cadastro. Rascunhos não salvos são guardados por VideoId; o Ao Vivo usa somente cues salvos.
- O reconhecimento local agora valida sequência vazia, índices e correspondência cue/linha ao iniciar no meio de uma música.
- Pedidos reutiliza a verificação prévia. Sincronização exata da Biblioteca/arquivo permanente tem prioridade; uma única ficha de Biblioteca com tempos salvos pode ser reaproveitada para outra gravação quando título/intérprete tornam a correspondência inequívoca. A ficha original não é alterada.
- Texto sem tempos, sugestões externas ainda não salvas e correspondências ambíguas não são aplicadas automaticamente.
- O controle remoto ganhou uma aba Ajuda e passou a preservar rascunhos pendentes ao colar/reconstruir letras.
- Testes unitários/estáticos adicionados para os cenários acima.

## Estado de teste
- [ ] CI cloud tests (continuidade, offline, Ajuda, C# estático, Worker, formulário, Playwright mobile).
- [ ] Windows WPF build.
- [ ] Testes de timeline.
- [ ] Portable ZIP.
- [ ] Instalador.
- [ ] Testes manuais no PC: sem modal, rascunho isolado, pedido exato, pedido equivalente único, caso ambíguo e Relatório se IndexOutOfRange reaparecer.

**Não liberar instalador/portable como concluído antes de a CI do commit final passar. Não mesclar em main.**
