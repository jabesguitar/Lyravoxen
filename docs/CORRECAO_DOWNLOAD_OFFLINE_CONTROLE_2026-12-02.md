> Protocolo obrigatório: leia e siga `AGENTS.md` antes de qualquer alteração.

# Correção — Download offline iniciado pelo Controle remoto

**Data:** 02/12/2026  
**Branch:** `feature/lyrics-structure-fast-sync`  
**Estado:** pré-registro; implementação ainda não iniciada.

## Pedido do usuário
Ao escolher Baixar offline no celular e selecionar 5, 7, 14 ou 30 dias, o controle remoto deve enviar o comando ao computador anfitrião e o computador deve executar o mesmo fluxo que já funciona no botão Pedidos do desktop. O arquivo fica no PC, na Biblioteca Offline, associado ao pedido e com a validade escolhida.

## Auditoria inicial
- O navegador móvel envia `reqdownload` com `requestId` e `days`.
- O desktop valida os campos e chama `ImportOfflineForRequestAsync(request, days)`, a mesma rotina usada pelo desktop.
- Essa rotina pode abrir confirmação de autorização do YouTube e, em fallback, seletor de arquivo no computador.
- O servidor HTTP atualmente aguarda o handler e possui timeout de 45 segundos.
- O teste atual comprova prompt, payload e chamada do método, mas não comprova que o trabalho continue independentemente da resposta HTTP nem que o estado final seja persistido.

## Escopo
Alterar apenas a forma como o comando remoto inicia e acompanha a rotina existente, com proteção contra solicitações duplicadas e teste correspondente. Não reimplementar download, não alterar o fluxo do botão desktop, autorização, fallback, pasta, validade, vínculo do pedido ou outras áreas do aplicativo.

## Critérios de aceite
1. Escolher 30 dias no celular inicia o download no computador anfitrião.
2. A resposta do controle confirma que o trabalho começou, sem manter a requisição HTTP aberta durante todo o download.
3. Repetir o comando para o mesmo pedido enquanto está em andamento não inicia outra cópia concorrente.
4. O fluxo existente conclui a gravação na Biblioteca Offline e associa a validade escolhida.
5. Testes e CI executados; teste real no PC/celular continua obrigatório.

## Próxima ação
Implementar o início assíncrono do trabalho remoto reaproveitando `ImportOfflineForRequestAsync`, sem mexer na implementação do download em si.
