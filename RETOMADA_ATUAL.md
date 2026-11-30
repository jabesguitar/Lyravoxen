# RETOMADA ATUAL — Lyravoxen: rascunhos isolados e sincronização automática de Pedidos

## Objetivo ativo
Validar no computador afetado o build Windows #1330, que passou pela CI. As correções de código desta rodada estão compiladas e empacotadas: isolamento do Cadastro, proteção do reconhecimento de índices, sincronização salva automática em Pedidos e Ajuda no controle móvel.

**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Commit compilado:** `7303f9054610deeee0dc364bce2b1bfaa86676d2`  
**Backup:** `backup/pre-live-request-isolation-2026-11-30-609fbaa`  
**Histórico detalhado:** [docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md](docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md)

## Implementado nesta etapa
- Busca/troca de faixa não abre modal de substituir letra quando existe rascunho não salvo; o rascunho é preservado por VideoId.
- Ao Vivo utiliza cues salvos; o rascunho suspenso não conduz reconhecimento nem altera a projeção.
- O controle móvel não substitui um rascunho pendente ao colar letra ou reconstruir cartões.
- O reconhecimento valida sequência, índices e correspondência cue/linha quando a música começa no meio.
- Pedidos reutiliza a verificação iniciada na preparação; prioriza o VideoId exato e só reaproveita ficha equivalente com cues salvos quando título/intérprete dão uma correspondência única. A ficha original não é modificada.
- Controle remoto ganhou aba Ajuda.

## Resultado da CI #1330
<badge color="success">SUCCESS — dois jobs</badge>

- [Execução Windows build #1330](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724)
- `cloud-worker-tests`: success.
- `build`: success.
- Passaram continuidade, offline media, Help coverage, C# static, Worker, formulário público, Playwright mobile, WPF, Rust, timeline, ZIP portable, Windows x64 e instalador.
- As execuções #1316–#1329 foram tentativas intermediárias falhas/canceladas; a compilação final é #1330.

## Artefatos #1330
- **Portable:** [Lyravoxen-Windows-x64-portable — ID 15402423267](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402423267)
- **Windows x64:** [Lyravoxen-Windows-x64 — ID 15402448117](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15402448117)
- **Instalador:** [Lyravoxen-Installer-Windows-x64 — ID 15404185167](https://github.com/jabesguitar/Lyravoxen/actions/runs/46469836724/artifacts/15404185167)

Os três artefatos foram confirmados como existentes e não expirados na última consulta.

## Pendências de validação física
- [ ] Baixar e abrir o portable #1330 no computador afetado; confirmar que o aplicativo abre sem exceção.
- [ ] Com um rascunho não salvo no Cadastro, trocar/preparar outra faixa; confirmar que não aparece modal e que o rascunho volta ao mesmo VideoId.
- [ ] Confirmar que o Ao Vivo projeta apenas a sincronização salva.
- [ ] Preparar em Pedidos uma música com sincronização exata salva e tocar sem perguntar Verificar/Confirmar.
- [ ] Preparar uma gravação diferente de música com uma única ficha equivalente salva; confirmar associação automática sem alterar a ficha original.
- [ ] Testar caso ambíguo; nenhuma letra deve ser associada automaticamente.
- [ ] Conferir a projeção física/Holyrics.
- [ ] Se IndexOutOfRange reaparecer, enviar o Relatório completo para identificar a stack trace exata.

## Próxima ação
Executar os testes físicos acima com o portable #1330. Não voltar para artefatos das execuções intermediárias #1316–#1329 e não mesclar em `main` antes da validação real no computador.
