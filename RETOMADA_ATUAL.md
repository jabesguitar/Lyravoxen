# RETOMADA ATUAL — Isolamento do Cadastro, pedidos e sincronização automática (30/11/2026)

## Objetivo ativo
Corrigir a exceção de índice no reconhecimento, manter rascunhos do Cadastro de Letras isolados do Ao Vivo e fazer Pedidos tocar automaticamente sincronizações já salvas, sem alterar o cadastro original nem aplicar correspondências ambíguas.

**Repo:** jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Backup:** `backup/pre-live-request-isolation-2026-11-30-609fbaa`  
**Relatório:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Mudanças nesta etapa
- Modal de substituir letra removido do caminho de busca: rascunho pendente é preservado por VideoId, sem salvar/descartar automaticamente.
- Ao Vivo usa somente cues salvos; rascunhos pendentes não entram no reconhecimento automático.
- Controle móvel também não substitui rascunhos ao colar letra da música atual ou reconstruir cartões.
- Reconhecimento local valida sequência vazia, índices e mapeamento entre cues e linhas quando inicia no meio da música.
- Pedidos reutiliza a verificação prévia. Sincronização exata tem prioridade; uma ficha equivalente só é aceita quando a Biblioteca tem tempos salvos e título/intérprete indicam uma única faixa.
- Snapshot equivalente existe apenas na sessão de reprodução; ficha original não é gravada ou sobrescrita.
- Texto sem tempos, sugestões externas não salvas e correspondências ambíguas não são aplicadas automaticamente.
- Controle remoto ganhou aba Ajuda; Ajuda desktop explica rascunhos, equivalência segura e Relatório.

## Estado de validação
- [ ] CI cloud tests e C# static.
- [ ] Build Windows/WPF.
- [ ] Timeline tests.
- [ ] Portable ZIP e instalador.
- [ ] Teste manual no computador: sem modal; rascunho preservado; pedido sincronizado pelo ID exato; pedido equivalente único; ambiguidade rejeitada; conferir Relatório se erro de índice reaparecer.

## Próxima ação
Corrigir os avisos/falhas apontados pela CI e aguardar uma rodada completa SUCCESS do commit final. Depois abrir o portable no PC e executar os cenários manuais acima. Não mesclar em `main` nem liberar pacote desta rodada antes da compilação final.

---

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
