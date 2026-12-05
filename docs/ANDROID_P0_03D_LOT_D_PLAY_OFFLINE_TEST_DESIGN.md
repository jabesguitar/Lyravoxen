# P0-03D — Lote D: PlayOfflineCopy com Media3 process-scoped — plano test-first

**Status: preparação somente; depende de A/B/C e autorização explícita.**

## Código auditado

`MainActivity.playOfflineCopy(copy)` atualmente:
1. chama `OfflineRequestStore.findAny(requestId)` em Dispatchers.IO para revalidar existência/tamanho/SHA-256;
2. rejeita cópia expirada;
3. consulta o MediaController da Activity;
4. cria MediaItem com `OfflinePlaybackQueuePolicy.mediaId(requestId)`, URI local e título;
5. reutiliza o índice existente ou adiciona à playlist;
6. faz seek, prepare e play na MediaSession existente.

`LocalAudioService` possui o único ExoPlayer e MediaSession. A Activity libera o MediaController no dispose. Não duplicar player nem sessão.

## Objetivo

Mover verificação/decisão de domínio para o processo e delegar comandos de playback ao gateway da mesma MediaSession. A UI apenas solicita playback e observa estado; o processo não retém Activity.

## Contratos

- Validar arquivo, expiração e SHA-256 em IO antes de construir/encaminhar MediaItem.
- MediaId determinístico e idempotente; não inserir cópia duplicada se já estiver na fila.
- Não limpar playlist nem substituir filas locais preexistentes.
- Preservar a política de targetIndex e estado de auto-advance/repeat já existente.
- Se arquivo inválido/expirado/ausente, não iniciar playback; publicar warning e manter bytes recuperáveis quando houver falha de integridade.
- Player e MediaSession são os já pertencentes a LocalAudioService. Gateway/controller process-scoped deve ser o mesmo usado pela Activity; não criar segundo ExoPlayer/MediaSession.
- Se MediaController não estiver conectado, aguardar/retry ou falhar explicitamente; não fingir que reproduziu.
- Não abrir caminho para baixar YouTube ou contornar anúncios; esta função reproduz apenas arquivo local que o usuário salvou/importou legitimamente.

## Matriz de testes

| ID | Cenário | Aceite |
|---|---|---|
| OFF-PLAY-01 | cópia íntegra e não expirada | MediaItem local é inserido uma vez e reproduzido |
| OFF-PLAY-02 | requestId já existe na fila | reutiliza item/índice, sem duplicar |
| OFF-PLAY-03 | cópia expirada | não inicia playback e informa expiração |
| OFF-PLAY-04 | arquivo ausente | não inicia playback; snapshot/warning consistente |
| OFF-PLAY-05 | SHA divergente | não toca; bytes preservados para recuperação |
| OFF-PLAY-06 | catálogo corrompido | erro recuperável; nenhuma lista vazia falsa |
| OFF-PLAY-07 | controller desconectado | não declara sucesso; retry ou erro claro |
| OFF-PLAY-08 | Activity recriada durante playback | mesma sessão continua; UI reconecta ao mesmo estado |
| OFF-PLAY-09 | Activity encerrada com playback ativo | serviço de áudio continua, sem Activity leak |
| OFF-PLAY-10 | chamadas simultâneas para o mesmo request | idempotência, uma entrada de fila |
| OFF-PLAY-11 | playlist local existente | itens e ordem anteriores preservados |
| OFF-PLAY-12 | API23/API35 | compatibilidade e sem APIs novas obrigatórias |

## Gates

- Testes instrumentados com LocalAudioService/MediaController real.
- Provar uma única MediaSession e um único ExoPlayer.
- Testar transição entre Activity destroy/recreate sem interrupção indevida.
- Testar idempotência, fila, repeat e auto-advance.
- Toda suíte, APK do mesmo SHA, ABIs, tamanho, SHA-256 e XMLs.
- PR draft independente; sem merge automático.

## Dependências

A cria snapshot process-scoped. B move Save/Import. C define gateway de playback/remoção e ownership seguro da sessão. D depende de C para não manter controller Activity-scoped. Sem implementação até aprovação.
