# P0-03D — Lote C: RemoveOfflineCopy e coordenação com Media3 — plano de arquitetura/testes

**Status: preparação somente. Não implementar até Lote B ser avaliado e autorização explícita.**

## Código auditado no PR #20 base

- `MainActivity.removeOfflineCopy(copy)` consulta o `MediaController` mantido no estado Compose, bloqueia remoção se o item selecionado está tocando, chama `OfflineRequestStore.remove()` em IO, relê catálogo, remove o item da playlist e atualiza UI.
- `MainActivity.playOfflineCopy(copy)` revalida bytes/SHA com `findAny()`, verifica expiração e adiciona/reutiliza mediaId na playlist do controller.
- `LocalAudioService` mantém o único `ExoPlayer` e a única `MediaSession`; `onDestroy` libera ambos.
- A Activity cria `MediaController.Builder(context, SessionToken(context, LocalAudioService))` e libera o future no `DisposableEffect`. Esse controller atual está associado ao ciclo de vida da Activity.

## Risco arquitetural

Não mover a remoção para o processScope apenas capturando o `MediaController` atual: ele é liberado quando a Activity sai. Não criar um novo ExoPlayer nem uma segunda MediaSession. O serviço de remoção precisa consultar o estado real da mesma sessão antes de apagar o arquivo. O estado Compose não é fonte canônica para saber se a faixa ainda está tocando.

## Alternativas a validar antes do código

1. Criar no Application graph um gateway de controller process-scoped que se conecte ao SessionToken da LocalAudioService existente e publique snapshot de playback; MainActivity passa a observar o mesmo controller/gateway. Não instanciar Player/MediaSession adicional.
2. Se a API Media3 permitir controller compartilhado com lifecycle seguro, manter um único MediaController process-scoped. Provar fechamento/reattach sem interromper reprodução e sem leak.
3. Caso não seja seguro manter controller process-scoped, deixar a decisão de playback no processo UI e fazer o serviço de arquivos aceitar uma confirmação/lease de remoção emitida pela sessão; nunca apagar por suposição quando o controller não está disponível.

## Contrato mínimo de remoção

- Identificar item por `OfflinePlaybackQueuePolicy.mediaId(requestId)`, nunca por índice que pode mudar.
- Se o item estiver tocando, rejeitar com estado claro e preservar bytes.
- Se pausado/parado e presente na playlist, remover item do controller antes de apagar bytes; se controller indisponível, falhar com retry/estado recuperável, não remover cegamente.
- Store remove: catálogo atualizado, readback estrito confirma ausência, só então apagar arquivo privado. Se write/readback falhar, preservar bytes.
- Atualizar snapshot StateFlow apenas após resultado confirmado.
- Idempotência: remover novamente retorna NotFound/AlreadyRemoved sem corromper fila.
- Se o processo morrer entre catálogo commit e deleção do arquivo, startup cleanup detecta órfão e recupera/limpa somente após política segura.
- Nenhum caminho pode apagar arquivo fora de `filesDir/offline-requests`.

## Matriz de testes

| ID | Cenário | Aceite |
|---|---|---|
| OFF-REMOVE-01 | faixa atualmente tocando | remoção bloqueada; bytes e catálogo preservados |
| OFF-REMOVE-02 | faixa pausada na playlist | item removido da playlist e catálogo confirmado antes da deleção |
| OFF-REMOVE-03 | faixa fora da playlist | remover catálogo/arquivo de forma idempotente |
| OFF-REMOVE-04 | controller indisponível/desconectado | falha recuperável; nunca apagar bytes por suposição |
| OFF-REMOVE-05 | Activity recriada durante operação | gateway/controller continua mesma sessão e operação não perde confirmação |
| OFF-REMOVE-06 | processo em background com áudio tocando | mesmo ExoPlayer/MediaSession mantém reprodução; remoção bloqueada |
| OFF-REMOVE-07 | falha de write/readback | áudio permanece para recuperação |
| OFF-REMOVE-08 | arquivo fora da pasta privada no índice | arquivo externo nunca apagado |
| OFF-REMOVE-09 | comando duplicado | sem segunda deleção nem corrupção de playlist |
| OFF-REMOVE-10 | duas remoções concorrentes | serialização e resultado consistente |
| OFF-REMOVE-11 | arquivo com SHA inválido | preservar bytes e warning; não expor como tocável |
| OFF-REMOVE-12 | API23/API35 | compatibilidade Media3 e lifecycle |

## Gates

- Instrumentação com MediaController real contra LocalAudioService, não mocks apenas.
- Provar uma única instância de LocalAudioService/MediaSession/ExoPlayer durante ActivityScenario.recreate.
- Testar playback em andamento durante Activity destroy/recreate.
- Provar que não há controller/Service/Activity leak.
- Toda suíte unitária/instrumentada, XMLs, APK do mesmo SHA, ABIs e SHA-256.
- PR draft independente, empilhado somente após Lote B/A conforme ordem aprovada.

## Dependências

Lote A fornece refresh process-scoped e snapshot. Lote B fornece Save/Import process-scoped. Lote C depende de ambos para manter snapshot consistente após remoção. Esta preparação não autoriza código.
