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


## Implementação — início assíncrono do download Offline pelo Controle remoto (02/12/2026)
- **Comportamento corrigido:** o comando `reqdownload` do celular não espera mais a conclusão do arquivo na requisição HTTP. Depois de validar pedido e prazo, inicia no computador anfitrião a rotina `ImportOfflineForRequestAsync` em segundo plano e responde imediatamente que o download foi iniciado.
- **Proteção:** conjunto local impede dois downloads simultâneos do mesmo pedido quando há toques repetidos no celular; a trava é liberada ao terminar a rotina.
- **Reutilização:** o desktop continua chamando diretamente a mesma rotina e não teve seu fluxo alterado. Permanecem intactos consentimento/autorização, download direto MP3/WAV, fallback para arquivo local, pasta Pedidos recebidos, associação ao pedido, prazo de expiração e gravação da Biblioteca.
- **Ajuda:** esclarece que o telefone apenas comanda; o PC executa e eventuais confirmações/seleção de arquivo ocorrem no PC.
- **Arquivos:** `MainWindow.Remote.cs`, `tests/js/phone.test.mjs`, `MainWindow.Help.cs`.
- **Commits:** implementação `45c9876`; teste `221e271`; Ajuda `f9f7407`.
- **Testes:** novas asserções estáticas verificam disparo sem aguardar a transferência, proteção contra duplicação, reutilização da rotina desktop e confirmação de início. Ainda não há CI verde nem teste real de download; não declarar a funcionalidade validada até confirmar ambos.
- **Escopo preservado:** nenhum ajuste na rotina de download compartilhada, botão desktop, player, fila, sincronização, Bíblia ou demais abas.

## Roteiro de teste manual após CI verde
1. No PC, deixar o Lyravoxen aberto e conectado à internet, com um pedido válido na janela Pedidos.
2. No celular, abrir Controle remoto → Ao Vivo → Pedidos → ⬇ Offline e selecionar 30 dias.
3. Confirmar que o celular recebe “Download iniciado no computador” sem esperar a transferência terminar.
4. No PC, confirmar eventual autorização do conteúdo ou escolher arquivo local se o fallback for solicitado.
5. Verificar em Biblioteca Offline → Pedidos recebidos que o áudio foi gravado, associado ao pedido e com expiração de 30 dias.
6. Durante o download, tocar novamente no botão e confirmar que não inicia uma segunda transferência.

**Não testado nesta etapa:** execução real de rede/YouTube/MP3 no PC e verificação física do arquivo final. A CI deve ser consultada antes de instalar.
