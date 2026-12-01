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


## 01/12/2026 — Revisão do relatório de execução e capturas
- Revisado o arquivo `Texto colado(10).txt` e as três capturas fornecidas pelo usuário.
- Relatório detalhado: `docs/REVISAO_RELATORIO_EXECUCAO_2026-12-01.md`.
- Achados: timeout Holyrics de 8 s; duas ocorrências de `No presentation available`; consultas de capítulos repetidas; faixa `- Videoletra — Tua presença` sem cues e sem cópia offline correspondente no momento do diagnóstico; possível metadado extraído incorretamente a confirmar; ToolTip do rodapé do Cadastro de letras aparece estreito na captura e precisa ser reavaliado sem hover.
- Comportamentos corretos: validação do capítulo 100 para 1 Timóteo (limite 1–6), inicialização, controle remoto, backups e projeções bíblicas bem-sucedidas. A prévia Almeida 1911 versus saída ARC está explicitamente identificada e não foi classificada como bug.
- **Nenhum código alterado** nesta revisão. Pendentes reprodução dos problemas e teste manual com Holyrics e a faixa mencionada.
- Build correspondente: Windows build #1418 SUCCESS no HEAD `c77cc57dfe026043be18845a98c531752167e873`; jobs Worker e build SUCCESS; Portable/Windows x64/instalador publicados.

## 01/12/2026 — Pré-registro: erro ao tocar pedido preparado e sincronização salva
- **Pedido do usuário:** após clicar em “Preparar para a próxima” em Pedidos e depois “Tocar a próxima”, o aplicativo mostra abaixo do player `Erro ao carregar o player: Index was outside the bounds of the array.`. O usuário solicita backup antes de qualquer alteração, preservação de todas as funções boas, atualização da Ajuda quando houver mudança significativa e revisão do Controle remoto somente se necessário.
- **Prioridade funcional confirmada:** quando o pedido tiver sincronização salva válida, o clique em “Tocar a próxima” deve iniciar o vídeo e a letra sincronizada em conjunto, automaticamente, sem busca, confirmação ou marcação manual. Correspondência deve ser pelo VideoId exato; se for outra gravação, somente ficha única e inequívoca por título/intérprete. Ambiguidade nunca aplica letra.
- **Checkbox:** o usuário reporta que “Usar sincronização salva” aparece desmarcado/ativo quando esperava a sincronização marcada por padrão. Deseja estado padrão marcado e uma ação explícita de conferência que permita abrir edição quando necessário, sem apagar nem modificar a ficha original. O desenho final desta segunda ação deve manter a reprodução salva segura; validar a UX atual antes de implementar.
- **Evidência:** captura do usuário `image(20261201-045451).png`, resolução 1366×768. Player mostra miniatura “Tua presença”; campos exibem intérprete `3AM` e título `3AM, Cry - Su Contacto (Videoletra)`; mensagem inferior literal `Erro ao carregar o player: Index was outside the bounds of the array.`; status superior informa letra sincronizada preparada com 69 frases, ainda pedindo “Confira e clique em Salvar cadastro”.
- **Backup criado antes do código:** branch `backup/pre-request-player-index-sync-fix-2026-12-01-d057b0d`, apontando para `d057b0df050dd988e9fc206022a834cbd3d9b202`.
- **Auditoria inicial:** fluxo relevante em `MainWindow.Requests.cs` (`PrepareRequestAsNext`), `MainWindow.NextLyrics.cs` (`PrepareNextForRemote`/`GetPreparedLyricsPreviewForPlaybackAsync`), `MainWindow.xaml.cs` (`LoadVideoAsync`), `MainWindow.LinkLyrics.cs` (checkbox `SavedLyricsEnabledBox`) e `MainWindow.LyricsEditor.cs` (montagem de cartões). O código tenta injetar uma prévia de ficha salva ao preparar o pedido e depois copiar cues para um snapshot temporário, mas a reprodução falha durante `LoadVideoAsync` com uma exceção sem stack trace exibida.
- **Limite diagnóstico:** o catch atual em `LoadVideoAsync` mostra apenas `ex.Message`; sem stack trace não é possível atribuir com segurança o IndexOutOfRange a um método específico. Não inventar causa. Próxima implementação deverá registrar a exceção completa e a etapa exata, e isolar falha secundária de atualização do editor para que ela não impeça a abertura do player.
- **Escopo planejado (mínimo):** corrigir e testar somente preparação/tocar próxima e aplicação da ficha sincronizada; estado/UX da opção de conferência; logging/isolamento do erro durante carregamento; atualizar Ajuda e testes diretamente ligados. Controle remoto só será alterado se a auditoria mostrar que usa o mesmo caminho defeituoso ou se a mesma regra funcional precisar ser refletida no celular.
- **Proteções:** não alterar Bíblia, Holyrics, layout global, player fora do caminho necessário, biblioteca offline, formulário público, outras abas ou recursos aprovados. Não mesclar em `main`. A ficha fonte não pode ser modificada pelo snapshot de reprodução.
- **Etapa:** diagnóstico e backup concluídos; pré-registro feito antes do código. Implementação e testes ainda não iniciados. Não declarar o erro resolvido até build e teste real com pedido sincronizado.
