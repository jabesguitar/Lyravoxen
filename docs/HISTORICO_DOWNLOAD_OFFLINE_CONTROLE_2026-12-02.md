# Histórico — confirmação de download offline no controle remoto


## 02/12/2026 — Confirmação de download offline no controle remoto

- **Pedido:** após o usuário escolher 5/7/14/30 dias no celular, o controle deve mostrar a mesma confirmação que o computador apresenta quando a cópia está pronta, incluindo a data de validade. Não mexer no que já funciona.
- **Diagnóstico:** o celular recebia somente a resposta imediata “Download iniciado”; a página não apresentava o resultado final retornado pela rotina de importação. O estado do pedido já era atualizado no PC e consultado pelo controle a cada 3 segundos.
- **Implementação mínima:** o PC mantém o resultado da rotina remota por ID do pedido; o JSON de Ao Vivo/Pedidos agora informa se há download em andamento, cópia local existente e válida, validade formatada em dd/MM/yyyy ou falha/expiração. O controle mostra essa informação no cartão do pedido e altera o botão para “⏳ Baixando” enquanto aguarda ou “✓ Offline” após confirmação.
- **Confirmação verdadeira:** “✓ CÓPIA OFFLINE PRONTA · válida até DD/MM/AAAA” só é publicado quando o arquivo local existe e a validade ainda está ativa; a rotina ImportOfflineForRequestAsync continua sendo a única rotina de download e salvamento. A gravação na Biblioteca continua sendo confirmada por SaveLibrary antes da mensagem de sucesso.
- **Preservação:** não alterados endpoint/comando reqdownload, seleção de dias, autorização/fallback, motor de download, botão desktop, modelo de biblioteca, player/áudio, sincronização, Bíblia, fila, nem layout geral. Ajuda atualizada. A mesma alteração foi aplicada às branches Principal e Equipe.
- **Arquivos alterados:** MainWindow.Remote.cs; MainWindow.NextLyrics.cs; Services/RemoteControlServer.cs; MainWindow.Help.cs; tests/js/phone.test.mjs.
- **Testes acrescentados:** verificam que o controle mostra a mensagem final de validade recebida do PC, que o botão fica concluído/desabilitado e que o estado de download é exibido enquanto pendente.
- **CI:** execução da Principal e da Equipe iniciada; aguardar resultado do job cloud-worker-tests e build Windows. Não distribuir instalador/ZIP antes de CI verde.
- **Teste real pendente:** concluir download de um pedido no PC com celular conectado e confirmar que o cartão atualiza sozinho para “CÓPIA OFFLINE PRONTA · válida até …”; conferir falha/cancelamento sem mensagem de sucesso.


### Correção de teste após CI — 02/12/2026

- A execução #1637 falhou no passo **Test mobile remote page**, linha 208 de `tests/js/phone.test.mjs`: `TypeError: live is not a function`. Os passos anteriores, incluindo verificações C# e serviço offline, passaram; não foi falha de compilação do aplicativo.
- Causa: a função auxiliar `live()` pertence ao contexto Node.js do teste e foi chamada incorretamente dentro de `page.evaluate`, que executa no contexto do navegador.
- Correção isolada: calcular `const finalOfflineState = live()` no Node e passar esse objeto serializável para `page.evaluate(state => render(state), finalOfflineState)`. Nenhuma lógica do aplicativo, fluxo de download, layout ou funcionalidade foi modificada por essa correção.
- Commits de correção do teste: Principal `dad77c3`; Equipe `5d26213`. Aguardar novas execuções CI antes de declarar aprovado.
