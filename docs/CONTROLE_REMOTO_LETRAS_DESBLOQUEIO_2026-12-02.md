> Protocolo obrigatório: leia [AGENTS.md](../AGENTS.md) antes de continuar qualquer trabalho neste repositório.

# Controle remoto — liberar Cadastro de Letras após fim da música (02/12/2026)

## Pedido
Manter o bloqueio de pesquisa/edição no celular enquanto a faixa sincronizada está tocando ou pausada; liberar automaticamente após o fim/encerramento. Preservar o botão desktop de conferência/edição para corrigir sincronizações incorretas.

## Causa
O computador envia `synchronized` em `BuildRemoteLyricsStateJson()`. Antes da correção, o valor dependia apenas de `CurrentVideoHasSavedSynchronization()`. O método `EndPlayback()` já definia `_playbackEnded=true`, mas essa informação não era considerada no JSON. O HTML do celular estava funcionando conforme o contrato recebido: quando `synchronized=true`, desativava os campos e botões de pesquisa/colagem. Atualizar a página não resolvia porque o computador continuava enviando `true`.

## Correção aplicada
O estado enviado agora é:
```csharp
synchronized = CurrentVideoHasSavedSynchronization() && !_playbackEnded
```
Assim, sincronização salva + música ativa mantém proteção. Quando `EndPlayback()` encerra a faixa, `synchronized` passa a falso e a área Preparar volta a habilitar os campos sem precisar atualizar a página. A sincronização original permanece salva.

## Preservações
- O botão desktop “Conferir / editar esta sincronização” não foi removido nem alterado.
- Pausar não equivale a terminar: o bloqueio permanece.
- Não foram alterados player, cues, salvamento, fila, Pedidos, Biblioteca Offline, outras abas ou comandos HTML/API do controle.
- A área remota HTML já reage ao estado enviado e não precisou de mudança.

## Arquivos alterados
- `src/Lyravoxen.Desktop/MainWindow.RemoteLive.cs`
- `tests/js/phone.test.mjs`
- `src/Lyravoxen.Desktop/MainWindow.Help.cs`
- Arquivos de continuidade.

## Commits de implementação
- `d78ea69005a55f0c52866f56014d264e799e140e` — correção do estado remoto.
- `f704b0ee53bc0cde98105f01782080782db5071a` — teste estático de regressão.
- `9aca7cc702ca350c5e6bdfd8f4af0fd06e9f4b8f` — Ajuda atualizada.

## Validação e pendências
- Inspeção de código confirmou a flag `_playbackEnded` definida por `EndPlayback()` no fim natural do YouTube, no fim do áudio offline e no encerramento manual.
- A condição remota e a asserção de regressão foram conferidas nos arquivos do GitHub.
- CI #1592 estava em andamento na última consulta. Não declarar build/testes aprovados até a conclusão do run mais recente.
- Teste físico pendente: tocar uma música com sincronização salva, confirmar bloqueio durante execução e pausa; deixar terminar e confirmar liberação automática no celular sem refresh; repetir com encerramento manual e áudio offline. Confirmar também que a sincronização salva permanece intacta e que o botão desktop de conferência continua funcionando.

## Próxima ação
Aguardar CI verde e executar o teste físico descrito antes de instalar como versão de culto.
