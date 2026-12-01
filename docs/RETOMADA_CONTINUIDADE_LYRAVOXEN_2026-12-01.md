> Antes de continuar, leia `AGENTS.md` e siga o protocolo de continuidade obrigatório deste repositório.

# Lyravoxen — Retomada de continuidade
**Atualizado em:** 01/12/2026  
**Repositório:** https://github.com/jabesguitar/Lyravoxen  
**Branch de trabalho:** `feature/lyrics-structure-fast-sync`

## Regra obrigatória para qualquer nova conversa ou agente
Antes de alterar código, consultar nesta ordem:
1. Este arquivo (`docs/RETOMADA_CONTINUIDADE_LYRAVOXEN_2026-12-01.md`) — entrada rápida e limites de escopo.
2. `RETOMADA_ATUAL.md` — estado operacional mais recente, CI, pendências e próxima ação.
3. `MEMORIA_CONTINUA.md` — cronologia completa; procurar o último registro datado.
4. O histórico temático indicado abaixo, somente se a tarefa envolver aquela área.
5. Conferir o HEAD real da branch e a CI mais recente. Não confiar somente neste texto se o repositório avançou.

**Não começar do zero, não refazer etapas concluídas e não presumir que uma sugestão foi aprovada.** Diferenciar pedido confirmado do usuário, proposta técnica, implementação, CI e teste físico. Não declarar concluído o que não foi validado.

## Pedido e regra funcional confirmada pelo usuário
Restaurar o comportamento anterior de **Pedidos → preparar próxima → Tocar próxima → Ao Vivo**:
- Ao preparar um pedido, procurar primeiro a sincronização salva do VideoId exato.
- Se não houver, aceitar somente uma ficha sincronizada única e inequívoca por título/intérprete.
- Ao tocar, carregar os tempos e projetar automaticamente, sem obrigar o operador a pesquisar ou confirmar de novo.
- Com sincronização salva ativa, título/intérprete e busca ficam protegidos no computador.
- Se a letra estiver errada, o operador pode desmarcar **Usar sincronização salva**, procurar outra versão e restaurar a anterior enquanto não salvar a substituta.
- Não associar letras quando a correspondência for ambígua, sem tempos ou apenas sugestão externa não salva.
- A ficha original da Biblioteca/arquivo não pode ser alterada pelo reaproveitamento temporário.

## Estado confirmado antes desta etapa
- Commit base: `679bf7abcb996377b3fc52849b6e51703c8ea214`.
- Backup da base: `backup/pre-continuity-remote-help-2026-12-01-679bf7a`.
- Backup anterior: `backup/pre-request-auto-sync-restore-2026-12-01-18ef238`.
- A correção desktop injetou a prévia salva em `_nextLyrics`) na preparação do pedido e atualizou `UpdateLyricsEditorAvailability()` após carregar cues.
- **CI #1414 aprovada** para o commit `679bf7a`: execução `46576391157`; jobs `cloud-worker-tests` e `build` concluídos com sucesso. Isso valida a etapa desktop anterior, não a etapa de Controle remoto descrita abaixo.

## Atualização desta etapa — Controle remoto e documentação
Escopo estritamente limitado a:
- Controle remoto: ao preparar um pedido diretamente no celular, passar a sincronização salva inequívoca para a próxima faixa imediatamente.
- Controle remoto: informar visualmente quando há sincronização salva pronta; nesse caso não exibir o fluxo de confirmação como se fosse uma sugestão ainda não salva.
- Pedidos no celular: sinalizar sincronização pronta antes de preparar.
- Ajuda do celular e Ajuda do computador: explicar que não é preciso Verificar/Confirmar quando o estado indicar sincronização salva pronta.
- Testes estáticos: proteger esses contratos de regressão.
- Atualizar este arquivo, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md`.

Não redesenhar o Controle remoto, não alterar rotas/protocolo HTTP, PIN, QR code, áudio, projeção, comandos Bíblia, biblioteca offline, Worker, formulário público, player YouTube, integração Holyrics ou lógica de fila que não seja necessária à preparação direta do pedido.

## Históricos temáticos de referência
- Pedidos e sincronização: `docs/HISTORICO_ISOLAMENTO_RASCUNHO_PEDIDOS_2026-11-30.md`.
- Cadastro de letras: `docs/HISTORICO_CADASTRO_LETRAS.md`.
- Bíblia: `docs/HISTORICO_BIBLIA.md`.
- Ajustes de blocos/projeção: `docs/HISTORICO_AJUSTE_BLOCOS_PROJECAO_2026-11-30.md`.
- Histórico cronológico legado: `HISTORICO_LYRAVOXEN_8.md`.

## Checklist obrigatório antes de encerrar a etapa
- [ ] CI da revisão atual concluída com sucesso (jobs Worker e build). A execução #1416 (`46577292871`) verifica `d8272b8`; conferir também a execução acionada pelo commit posterior `4325bf1`.
- [ ] Verificar Portable/instalador gerados pela mesma execução da CI atual.
- [ ] Teste no PC: pedido com VideoId igual a uma ficha sincronizada.
- [ ] Teste no PC: outra gravação, mas título/intérprete correspondem a uma única ficha.
- [ ] Teste no PC: duas fichas possíveis não devem projetar automaticamente.
- [ ] Teste no PC: desmarcar sincronização libera a correção sem apagar a ficha original.
- [ ] Teste no celular: preparar pedido com sincronização salva mostra estado pronto e toca/projeta automaticamente.
- [ ] Teste no celular: pedidos ambíguos/sem tempos não são anunciados como sincronizados.
- [ ] Confirmar que Bíblia, Holyrics, player, fila, biblioteca offline e formulário público continuam funcionando.

## Próxima ação
Consultar a CI mais recente da branch, concluir somente os testes relacionados à mudança e atualizar este arquivo, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` com o resultado real. Não fazer refatorações gerais nem reabrir áreas já aprovadas.
